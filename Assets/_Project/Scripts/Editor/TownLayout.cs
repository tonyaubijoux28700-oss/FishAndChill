using System.Collections.Generic;
using System.Linq;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Aménagement autour des bâtiments, pour qu'ils ne soient pas juste « posés » sur l'herbe, et de façon
    /// ordonnée : parvis symétrique devant l'aquarium, ouvert sur une grande rue d'est en ouest ; allée centrale dans
    /// l'axe de la porte, jusqu'à la rue du port devant la boutique ; chaque maison raccordée tout droit. Rues de 3 cases
    /// de large qui ne se longent jamais, lampadaires réguliers, décor en miroir de part et d'autre de la porte.
    /// Toutes les positions sont en cases de la grille de l'île.
    /// </summary>
    public static class TownLayout
    {
        public enum DecorKind { Hedge, HedgeFlowers, Bush, BushFlowers, FlowerBed, Lamp, Barrel, Crates, Rock, Signpost }

        public readonly struct Placement
        {
            public readonly Vector2Int Cell;
            public readonly DecorKind Kind;

            /// <summary>Variante de dessin imposée (pour un décor en miroir) ; -1 = au hasard de la case.</summary>
            public readonly int Variant;

            public Placement(Vector2Int cell, DecorKind kind, int variant = -1)
            {
                Cell = cell;
                Kind = kind;
                Variant = variant;
            }
        }

        public sealed class Result
        {
            /// <summary>Cases pavées (parvis, allée et chemins).</summary>
            public bool[,] Paved;

            /// <summary>Cases à laisser libres (bâtiments, abords des chemins, décor) : pas de cocotier dessus.</summary>
            public bool[,] Reserved;

            public readonly List<Placement> Decor = new List<Placement>();

            /// <summary>L'aquarium est-il à droite du panneau indicateur ?</summary>
            public bool AquariumToTheRightOfSign;
        }

        private const int PlazaHalfWidth = 7;
        private const int PlazaDepth = 4;
        private const int BeachRoadLength = 7;

        /// <summary>
        /// Zone infranchissable d'un élément de décor : seulement son pied (on passe derrière un lampadaire, pas à
        /// travers). <paramref name="center"/> = centre de sa case, en coordonnées du monde.
        /// </summary>
        public static Rect Footprint(DecorKind kind, Vector2 center)
        {
            switch (kind)
            {
                case DecorKind.Hedge:
                case DecorKind.HedgeFlowers:
                    return new Rect(center.x - 0.5f, center.y + 0.1f, 1f, 0.4f);      // collée au mur derrière
                case DecorKind.Barrel:
                    return new Rect(center.x - 0.4f, center.y + 0.1f, 0.8f, 0.45f);
                case DecorKind.Crates:
                    return new Rect(center.x - 0.5f, center.y + 0.1f, 1f, 0.5f);
                case DecorKind.FlowerBed:
                    return new Rect(center.x - 0.95f, center.y - 0.55f, 1.9f, 0.85f);
                case DecorKind.Lamp:
                case DecorKind.Signpost:
                    return new Rect(center.x - 0.18f, center.y - 0.42f, 0.36f, 0.3f);
                default:                                                              // buissons, rochers
                    return new Rect(center.x - 0.45f, center.y - 0.45f, 0.9f, 0.45f);
            }
        }

        /// <summary>Pied du tronc d'un cocotier (le feuillage, lui, reste traversable).</summary>
        public static Rect PalmFootprint(Vector2 center) => new Rect(center.x - 0.2f, center.y - 0.35f, 0.4f, 0.3f);

        /// <summary>Centre de gravité des cases de terre : le « milieu de l'île ».</summary>
        public static Vector2Int LandCentroid(TerrainType[,] terrain)
        {
            long sx = 0, sy = 0, count = 0;
            for (int x = 0; x < terrain.GetLength(0); x++)
            {
                for (int y = 0; y < terrain.GetLength(1); y++)
                {
                    if (terrain[x, y] != TerrainType.Water)
                    {
                        sx += x;
                        sy += y;
                        count++;
                    }
                }
            }

            return count == 0 ? new Vector2Int(terrain.GetLength(0) / 2, terrain.GetLength(1) / 2)
                : new Vector2Int((int)(sx / count), (int)(sy / count));
        }

        public static Result Build(TerrainType[,] terrain, Vector2Int shop, Vector2Int aquarium, Vector2Int house, Vector2Int lab, Vector2Int petShop, Vector2Int cardShop, Vector2Int clothes, IReadOnlyList<Vector2Int> villagers, int seed)
        {
            var layout = new Layout(terrain, shop, aquarium, house, lab, petShop, cardShop, clothes, villagers);
            layout.PavePlazas();
            layout.PavePaths();
            layout.ReserveAroundPaving(2);
            layout.DecorateAquarium();
            layout.DecorateShop();
            layout.DecorateHouse();
            layout.DecorateLab();
            layout.DecoratePetShop();
            layout.DecorateCardShop();
            layout.DecorateClothesShop();
            layout.DecorateVillagers();
            layout.LightStreets();
            layout.PlaceSignpost();
            layout.ScatterNature(seed);
            return layout.Result;
        }

        /// <summary>État de construction de l'aménagement.</summary>
        private sealed class Layout
        {
            private readonly TerrainType[,] _terrain;
            private readonly int _width;
            private readonly int _height;
            private readonly bool[,] _blocked;
            private readonly Vector2Int _shop;
            private readonly Vector2Int _aquarium;
            private readonly Vector2Int _house;
            private readonly Vector2Int _lab;
            private readonly Vector2Int _petShop;
            private readonly Vector2Int _cardShop;
            private readonly Vector2Int _clothes;
            private readonly IReadOnlyList<Vector2Int> _villagers;

            public readonly Result Result;

            public Layout(TerrainType[,] terrain, Vector2Int shop, Vector2Int aquarium, Vector2Int house, Vector2Int lab, Vector2Int petShop, Vector2Int cardShop, Vector2Int clothes, IReadOnlyList<Vector2Int> villagers)
            {
                _house = house;
                _lab = lab;
                _petShop = petShop;
                _cardShop = cardShop;
                _clothes = clothes;
                _villagers = villagers ?? new List<Vector2Int>();
                _terrain = terrain;
                _width = terrain.GetLength(0);
                _height = terrain.GetLength(1);
                _shop = shop;
                _aquarium = aquarium;
                _blocked = new bool[_width, _height];
                Result = new Result { Paved = new bool[_width, _height], Reserved = new bool[_width, _height] };

                // Emprise des bâtiments (et du dôme de l'aquarium, qui recouvre ce qu'il y a derrière).
                Block(aquarium.x - 6, aquarium.y, aquarium.x + 6, aquarium.y + 10);
                Block(shop.x - 3, shop.y, shop.x + 3, shop.y + 3);
                Block(house.x - 3, house.y, house.x + 2, house.y + 4);   // la route de l'ouest passe juste à droite
                Block(lab.x - 6, lab.y, lab.x + 6, lab.y + 4);   // nurserie à gauche, bâtiment principal, aile des spécimens à droite
                Block(petShop.x - 3, petShop.y, petShop.x + 3, petShop.y + 4);
                Block(cardShop.x - 3, cardShop.y, cardShop.x + 3, cardShop.y + 4);
                Block(clothes.x - 3, clothes.y, clothes.x + 3, clothes.y + 4);
                foreach (Vector2Int home in _villagers)
                {
                    Block(home.x - 2, home.y, home.x + 2, home.y + 4);
                }
            }

            // Grande rue (3 cases) juste sous le parvis ; rue du port juste sous la porte de la boutique.
            private int StreetTop => _aquarium.y - PlazaDepth - 1;
            private int StreetBottom => StreetTop - 2;
            private int PortTop => _shop.y - 1;
            private int PortBottom => PortTop - 2;

            // Milieu des routes du nord : à l'ouest dans l'axe de la maison d'habitant, à l'est entre le parvis et le laboratoire.
            private int WestRoad => NorthWest.HasValue ? NorthWest.Value.x : _house.x + 4;
            private int EastRoad => _aquarium.x + 13;

            private Vector2Int? NorthWest => Home(h => h.x < _aquarium.x && h.y > _aquarium.y);
            private Vector2Int? NorthEast => Home(h => h.x > _aquarium.x && h.y > _aquarium.y);
            private Vector2Int? SouthEast => Home(h => h.x > _aquarium.x && h.y < _aquarium.y);

            private Vector2Int? Home(System.Func<Vector2Int, bool> where)
            {
                foreach (Vector2Int home in _villagers)
                {
                    if (where(home)) return home;
                }

                return null;
            }

            private bool Inside(int x, int y) => x >= 0 && y >= 0 && x < _width && y < _height;
            private bool Land(int x, int y) => Inside(x, y) && _terrain[x, y] != TerrainType.Water;
            private bool Grass(int x, int y) => Inside(x, y) && _terrain[x, y] == TerrainType.Grass;

            private void Block(int x0, int y0, int x1, int y1)
            {
                for (int x = x0; x <= x1; x++)
                {
                    for (int y = y0; y <= y1; y++)
                    {
                        if (Inside(x, y))
                        {
                            _blocked[x, y] = true;
                            Result.Reserved[x, y] = true;
                        }
                    }
                }
            }

            private void Pave(int x, int y, bool grassOnly)
            {
                if (Land(x, y) && !_blocked[x, y] && (!grassOnly || Grass(x, y)))
                {
                    Result.Paved[x, y] = true;
                    Result.Reserved[x, y] = true;
                }
            }

            private void PaveRect(int x0, int y0, int x1, int y1, bool grassOnly = true)
            {
                for (int x = Mathf.Min(x0, x1); x <= Mathf.Max(x0, x1); x++)
                {
                    for (int y = Mathf.Min(y0, y1); y <= Mathf.Max(y0, y1); y++) Pave(x, y, grassOnly);
                }
            }

            /// <summary>Petite cour de 5 × 2 cases devant une porte.</summary>
            private void Yard(Vector2Int door) => PaveRect(door.x - 2, door.y - 2, door.x + 2, door.y - 1, grassOnly: false);

            /// <summary>Le parvis symétrique de l'aquarium (il s'ouvre sur la grande rue), celui de la boutique et les cours des maisons.</summary>
            public void PavePlazas()
            {
                PaveRect(_aquarium.x - PlazaHalfWidth, StreetTop + 1, _aquarium.x + PlazaHalfWidth, _aquarium.y - 1, grassOnly: false);
                PaveRect(_shop.x - 4, PortBottom, _shop.x + 4, PortTop, grassOnly: false);
                foreach (Vector2Int door in new[] { _house, _lab, _petShop, _cardShop, _clothes }.Concat(_villagers)) Yard(door);
            }

            /// <summary>
            /// Les rues, toutes droites et larges de 3 cases : la grande rue devant l'aquarium, l'allée centrale dans l'axe de sa
            /// porte, la rue du port devant la boutique, puis un raccord direct pour chaque maison. Deux rues ne se longent
            /// jamais : pas de bande d'herbe coincée entre elles.
            /// </summary>
            public void PavePaths()
            {
                // Grande rue, de la route de l'ouest au laboratoire.
                PaveRect(WestRoad - 1, StreetBottom, _lab.x + 1, StreetTop);
                PaveRect(_lab.x - 1, StreetTop + 1, _lab.x + 1, _lab.y - 3);

                // Route de l'ouest : elle longe la cour de la maison et monte à la maison du nord-ouest.
                PaveRect(WestRoad - 1, StreetTop + 1, WestRoad + 1, NorthWest.HasValue ? NorthWest.Value.y - 3 : _house.y - 1);
                PaveRect(_house.x - 2, _house.y - 2, WestRoad, _house.y - 1);

                // Route de l'est : une traverse au nord dessert le magasin de cartes et la maison voisine.
                int crossTop = NorthEast.HasValue ? NorthEast.Value.y - 3 : _cardShop.y - 6;
                PaveRect(EastRoad - 1, StreetTop + 1, EastRoad + 1, crossTop);
                PaveRect(_cardShop.x - 1, crossTop - 2, NorthEast.HasValue ? NorthEast.Value.x + 2 : EastRoad + 1, crossTop);
                PaveRect(_cardShop.x - 1, crossTop + 1, _cardShop.x + 1, _cardShop.y - 3);

                // Allée centrale, rue du port, et le chemin de la plage en face de la boutique.
                PaveRect(_aquarium.x - 1, PortTop, _aquarium.x + 1, StreetBottom - 1);
                PaveRect(_petShop.x - 2, PortBottom, SouthEast.HasValue ? SouthEast.Value.x + 1 : _shop.x + 4, PortTop);
                PaveRect(_petShop.x - 2, PortTop + 1, _petShop.x + 2, _petShop.y - 3);
                if (SouthEast.HasValue) PaveRect(SouthEast.Value.x - 1, PortTop + 1, SouthEast.Value.x + 1, SouthEast.Value.y - 3);
                PaveRect(_shop.x - 1, PortBottom - BeachRoadLength, _shop.x + 1, PortBottom - 1);
            }

            /// <summary>Les abords des pavés restent dégagés (pas de cocotier ni de buisson au ras du chemin).</summary>
            public void ReserveAroundPaving(int margin)
            {
                var paved = Result.Paved;
                for (int x = 0; x < _width; x++)
                {
                    for (int y = 0; y < _height; y++)
                    {
                        if (!paved[x, y])
                        {
                            continue;
                        }

                        for (int dx = -margin; dx <= margin; dx++)
                        {
                            for (int dy = -margin; dy <= margin; dy++)
                            {
                                if (Inside(x + dx, y + dy))
                                {
                                    Result.Reserved[x + dx, y + dy] = true;
                                }
                            }
                        }
                    }
                }
            }

            private void Put(int x, int y, DecorKind kind, int variant = -1, bool allowOnPaving = false)
            {
                if (!Land(x, y) || _blocked[x, y] || (!allowOnPaving && Result.Paved[x, y]))
                {
                    return;
                }

                foreach (Placement other in Result.Decor)
                {
                    if (other.Cell.x == x && other.Cell.y == y)
                    {
                        return;
                    }

                    // Pas deux lampadaires serrés : au moins 4 cases entre eux (une paire de part et d'autre de l'allée).
                    bool bothLamps = kind == DecorKind.Lamp && other.Kind == DecorKind.Lamp;
                    if (bothLamps && Mathf.Abs(other.Cell.x - x) < 4 && Mathf.Abs(other.Cell.y - y) < 4)
                    {
                        return;
                    }
                }

                Result.Decor.Add(new Placement(new Vector2Int(x, y), kind, variant));
                Result.Reserved[x, y] = true;
            }

            /// <summary>Pose la même chose des deux côtés de l'axe de la porte (cases ax - k et ax + k).</summary>
            private void Mirror(int k, int y, DecorKind kind, int variant = -1, bool allowOnPaving = false)
            {
                Put(_aquarium.x - k, y, kind, variant, allowOnPaving);
                Put(_aquarium.x + k, y, kind, variant, allowOnPaving);
            }

            /// <summary>Décor de l'aquarium, en miroir : haies, massifs, lampadaires du parvis et de l'allée, buissons.</summary>
            public void DecorateAquarium()
            {
                int ay = _aquarium.y;
                for (int k = 3; k <= 5; k++)
                {
                    Mirror(k, ay - 1, k % 2 == 0 ? DecorKind.HedgeFlowers : DecorKind.Hedge, (k / 2) % 2, allowOnPaving: true);
                }

                Mirror(4, ay - 3, DecorKind.FlowerBed, 0, allowOnPaving: true);

                // Lampadaires aux deux coins avant du parvis, puis en paires aux deux bouts de l'allée.
                Mirror(PlazaHalfWidth + 1, StreetTop + 1, DecorKind.Lamp);
                Mirror(2, StreetBottom - 2, DecorKind.Lamp);
                Mirror(2, PortTop + 2, DecorKind.Lamp);

                // Buissons et rochers sur les côtés du bâtiment, identiques à gauche et à droite.
                Mirror(PlazaHalfWidth + 1, ay + 2, DecorKind.BushFlowers, 1);
                Mirror(PlazaHalfWidth + 1, ay + 5, DecorKind.Bush, 0);
                Mirror(PlazaHalfWidth, ay + 8, DecorKind.BushFlowers, 2);
                Mirror(PlazaHalfWidth, ay + 10, DecorKind.Rock, 1);
            }

            /// <summary>Boutique : tonneaux et caisses contre la façade, lampadaires aux coins du parvis, buissons.</summary>
            public void DecorateShop()
            {
                int sx = _shop.x;
                int sy = _shop.y;
                Put(sx + 3, sy - 1, DecorKind.Barrel, allowOnPaving: true);
                Put(sx + 4, sy - 1, DecorKind.Barrel, allowOnPaving: true);
                Put(sx - 4, sy - 1, DecorKind.Crates, allowOnPaving: true);
                // Deux lampadaires de part et d'autre du chemin qui part du parvis (comme ceux de l'allée).
                Put(sx - 2, sy - 5, DecorKind.Lamp);
                Put(sx + 2, sy - 5, DecorKind.Lamp);
                Put(sx - 5, sy + 1, DecorKind.BushFlowers, 1);
                Put(sx + 5, sy + 1, DecorKind.BushFlowers, 1);
            }

            /// <summary>Maison : massifs fleuris de part et d'autre (la route de l'ouest passe à sa droite).</summary>
            public void DecorateHouse()
            {
                int hx = _house.x;
                int hy = _house.y;
                Put(hx - 4, hy + 1, DecorKind.BushFlowers, 0);
                Put(hx - 4, hy + 4, DecorKind.Bush, 0);
            }

            /// <summary>Laboratoire : des rochers et un buisson sur les côtés.</summary>
            public void DecorateLab()
            {
                int lx = _lab.x;
                int ly = _lab.y;
                Put(lx - 7, ly + 1, DecorKind.Bush, 1);
                Put(lx + 7, ly + 1, DecorKind.Crates, allowOnPaving: true);
                Put(lx + 7, ly + 4, DecorKind.Rock, 0);
            }

            /// <summary>Animalerie : massifs fleuris de part et d'autre, un buisson derrière.</summary>
            public void DecoratePetShop()
            {
                int px = _petShop.x;
                int py = _petShop.y;
                Put(px - 4, py + 1, DecorKind.BushFlowers, 2);
                Put(px + 4, py + 1, DecorKind.BushFlowers, 0);
                Put(px - 4, py + 4, DecorKind.Bush, 1);
            }

            /// <summary>Magasin de cartes : deux massifs fleuris, un lampadaire de chaque côté de la cour, un rocher derrière.</summary>
            public void DecorateCardShop()
            {
                int cx = _cardShop.x;
                int cy = _cardShop.y;
                Put(cx - 4, cy + 1, DecorKind.BushFlowers, 1);
                Put(cx + 4, cy + 1, DecorKind.BushFlowers, 2);
                Put(cx - 3, cy - 3, DecorKind.Lamp);
                Put(cx + 3, cy - 3, DecorKind.Lamp);
                Put(cx + 4, cy + 4, DecorKind.Rock, 1);
            }

            /// <summary>Boutique de vêtements (sa cour touche la rue du port) : un lampadaire de chaque côté de la cour, deux massifs fleuris.</summary>
            public void DecorateClothesShop()
            {
                int cx = _clothes.x;
                int cy = _clothes.y;
                Put(cx - 3, cy - 2, DecorKind.Lamp);
                Put(cx + 3, cy - 2, DecorKind.Lamp);
                Put(cx - 4, cy + 2, DecorKind.BushFlowers, 0);
                Put(cx + 4, cy + 2, DecorKind.BushFlowers, 1);
            }

            /// <summary>Maisons des habitants : un massif fleuri ou un buisson à côté de chacune, en alternant les côtés.</summary>
            public void DecorateVillagers()
            {
                for (int i = 0; i < _villagers.Count; i++)
                {
                    Vector2Int home = _villagers[i];
                    int side = i % 2 == 0 ? -3 : 3;
                    Put(home.x + side, home.y + 1, i % 3 == 0 ? DecorKind.Bush : DecorKind.BushFlowers, i % 3);
                }
            }

            /// <summary>Lampadaires réguliers le long des rues, au bord de l'herbe.</summary>
            public void LightStreets()
            {
                Put(WestRoad + 4, StreetTop + 1, DecorKind.Lamp);
                Put(WestRoad + 2, _aquarium.y + 4, DecorKind.Lamp);
                Put(WestRoad + 2, _aquarium.y + 11, DecorKind.Lamp);
                Put(EastRoad + 3, StreetTop + 1, DecorKind.Lamp);
                Put(EastRoad - 2, _aquarium.y + 4, DecorKind.Lamp);
                Put(EastRoad + 2, _aquarium.y + 10, DecorKind.Lamp);
                Put(_aquarium.x - 8, PortTop + 1, DecorKind.Lamp);
                Put(_shop.x + 6, PortTop + 1, DecorKind.Lamp);
            }

            /// <summary>Panneau indicateur là où le chemin de la plage atteint l'herbe, du côté de l'aquarium.</summary>
            public void PlaceSignpost()
            {
                int x = _shop.x + (_aquarium.x < _shop.x ? -2 : 2);
                for (int y = PortBottom - BeachRoadLength; y < PortBottom; y++)
                {
                    if (!Result.Paved[_shop.x, y] || !Grass(x, y + 1)) continue;
                    Put(x, y + 1, DecorKind.Signpost);
                    Result.AquariumToTheRightOfSign = _aquarium.x > x;
                    return;
                }
            }

            /// <summary>Un peu de nature ailleurs : buissons (parfois fleuris) et rochers, loin des chemins.</summary>
            public void ScatterNature(int seed)
            {
                for (int x = 1; x < _width - 1; x++)
                {
                    for (int y = 1; y < _height - 1; y++)
                    {
                        if (!Grass(x, y) || Result.Reserved[x, y])
                        {
                            continue;
                        }

                        float hash = IslandGenerator.CellHash(x, y, seed + 9);
                        DecorKind? kind = hash < 0.012f ? DecorKind.Bush : hash < 0.018f ? DecorKind.BushFlowers : hash < 0.023f ? DecorKind.Rock : (DecorKind?)null;
                        if (kind.HasValue)
                        {
                            Put(x, y, kind.Value);
                        }
                    }
                }
            }
        }
    }
}
