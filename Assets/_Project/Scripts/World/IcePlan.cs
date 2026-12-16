using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Plan dessiné de la banquise du Grand Nord (64×46 cases, y vers le haut) : au sud, la côte de toundra enneigée
    /// (cabane du pêcheur en rondins, inukshuk, rochers) ; au centre, le camp de pêche sur la glace (cabanes colorées,
    /// séchoir à poissons, feu de camp, caisses et tonneaux, traîneau et chiens) et une polynie ; une crevasse d'eau
    /// libre traverse la banquise d'ouest en est, franchie par une passerelle de planches ; au nord de la crevasse, une
    /// épave prise dans la glace et le ponton où accoste le bateau ; au-delà, l'eau libre et ses icebergs. Des traces dans
    /// la neige relient les lieux. Sur la glace on ne lance pas : on perce un trou (<c>World/IceHoles</c>). Terrain :
    /// <see cref="TerrainType.Sand"/> = glace, <see cref="TerrainType.Grass"/> = neige. Logique pure ; dessiné par
    /// <c>MapSetup.BuildIce</c>.
    /// </summary>
    public sealed class IcePlan
    {
        public const int Width = 64;
        public const int Height = 46;

        /// <summary>Colonne de gauche de la passerelle (deux cases de large) qui franchit la crevasse.</summary>
        public const int BridgeX = 30;

        public TerrainType[,] Terrain = new TerrainType[Width, Height];

        /// <summary>Traces dans la neige et sur la glace (chemins tassés entre les lieux).</summary>
        public bool[,] Tracks = new bool[Width, Height];

        public enum Prop { Rock, Ridge, Iceberg, Shrub, Crate, Barrel }

        /// <summary>Décor (case, sorte, variante) : rochers, crêtes, caisses et tonneaux sont solides, icebergs posés dans l'eau.</summary>
        public readonly List<(Vector2Int Cell, Prop Kind, int Variant)> Props = new List<(Vector2Int, Prop, int)>();

        /// <summary>Cabanes de pêche du camp (pied, couleur 0 rouge, 1 bleue, 2 jaune).</summary>
        public readonly List<(Vector2Int Foot, int Color)> Shacks = new List<(Vector2Int, int)>();

        public Vector2Int Cabin;       // cabane du pêcheur, sur la côte
        public Vector2Int Inukshuk;    // cairn de pierres, sur la côte
        public Vector2Int Rack;        // séchoir à poissons du camp
        public Vector2Int Fire;        // feu de camp
        public Vector2Int Wreck;       // épave prise dans la glace
        public Vector2Int DockFoot;    // case du bord de la glace d'où part le ponton, vers le nord

        /// <summary>Passerelle : de la première à la dernière rangée d'eau de la crevasse, colonnes <see cref="BridgeX"/> et +1.</summary>
        public int BridgeBottom, BridgeTop;

        /// <summary>Le circuit du traîneau à chiens, entre la crevasse et la polynie, et où il se range (en x).</summary>
        public static readonly Rect SledTrack = new Rect(33.4f, 21.3f, 21.2f, 2.6f);
        public const float SledPark = 39.5f;

        /// <summary>Pied de l'igloo de Nuka, à l'ouest du camp.</summary>
        public static readonly Vector2 Igloo = new Vector2(18f, 19.2f);

        public static readonly Vector2 Polynya = new Vector2(49f, 18f);
        public const float PolynyaRadius = 3f;

        public static IcePlan Build()
        {
            var plan = new IcePlan();
            plan.Paint();
            return plan;
        }

        private static float Hash(int x, int y, int seed) => IslandGenerator.CellHash(x, y, seed);

        /// <summary>Bord nord de la banquise (au-delà : l'eau libre).</summary>
        public static float NorthEdge(float x) => 37f + Mathf.Sin(x * 0.17f) * 1.6f + Mathf.Sin(x * 0.43f + 1f) * 0.8f;

        /// <summary>Bord est de la banquise (au-delà : le chenal d'eau libre).</summary>
        public static float EastEdge(float y) => 58f + Mathf.Sin(y * 0.23f) * 1.4f;

        /// <summary>Haut de la côte enneigée au sud.</summary>
        public static float SnowLine(float x) => 7f + Mathf.Sin(x * 0.19f + 2f) * 1.3f + (x < 8f ? (8f - x) * 0.8f : 0f);

        /// <summary>Milieu de la crevasse à la colonne <paramref name="x"/>.</summary>
        public static float CrevasseAt(float x) => 27f + Mathf.Sin(x * 0.15f) * 1.5f + Mathf.Sin(x * 0.37f + 0.6f) * 0.6f;

        public const float CrevasseHalfWidth = 1.1f;

        public static bool IsOpenWater(float x, float y)
        {
            if (y >= NorthEdge(x) || x >= EastEdge(y)) return true;
            if (Mathf.Abs(y - CrevasseAt(x)) < CrevasseHalfWidth) return true;
            float dx = x - Polynya.x, dy = (y - Polynya.y) * 1.2f;
            return dx * dx + dy * dy < PolynyaRadius * PolynyaRadius;
        }

        private void Paint()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    float cx = x + 0.5f, cy = y + 0.5f;
                    bool snow = cy < SnowLine(cx) && cx < EastEdge(cy) - 2f;
                    Terrain[x, y] = snow ? TerrainType.Grass : IsOpenWater(cx, cy) ? TerrainType.Water : TerrainType.Sand;
                }
            }

            // Passerelle sur la crevasse.
            BridgeBottom = -1;
            for (int y = 10; y < 36; y++)
            {
                if (Terrain[BridgeX, y] != TerrainType.Water && Terrain[BridgeX + 1, y] != TerrainType.Water) continue;
                if (BridgeBottom < 0) BridgeBottom = y;
                BridgeTop = y;
            }

            // Le ponton part du bord nord de la banquise, vers l'eau libre (le bateau accoste à la glace).
            for (int y = Height - 1; y > 0; y--)
            {
                if (Terrain[44, y] != TerrainType.Water)
                {
                    DockFoot = new Vector2Int(44, y);
                    break;
                }
            }

            Cabin = new Vector2Int(12, 3);
            Inukshuk = new Vector2Int(50, 4);
            Wreck = new Vector2Int(15, 31);
            Shacks.Add((new Vector2Int(24, 17), 0));
            Shacks.Add((new Vector2Int(30, 20), 1));
            Shacks.Add((new Vector2Int(37, 16), 2));
            Rack = new Vector2Int(26, 12);
            Fire = new Vector2Int(31, 14);
            Props.Add((new Vector2Int(34, 12), Prop.Crate, 0));
            Props.Add((new Vector2Int(35, 12), Prop.Barrel, 0));
            Props.Add((new Vector2Int(21, 13), Prop.Barrel, 1));
            Props.Add((new Vector2Int(20, 14), Prop.Crate, 1));

            // Traces : de la cabane au camp, du camp à la passerelle, puis vers le ponton et vers l'épave.
            Track(new Vector2(12.5f, 5f), new Vector2(22f, 10f), new Vector2(30.5f, 13f));
            Track(new Vector2(30.5f, 13f), new Vector2(31f, 22f), new Vector2(31f, BridgeBottom - 0.5f));
            Track(new Vector2(31f, BridgeTop + 1.5f), new Vector2(38f, 32f), new Vector2(44.5f, DockFoot.y + 0.5f));
            Track(new Vector2(31f, BridgeTop + 1.5f), new Vector2(22f, 31f), new Vector2(17f, 30f));
            Track(new Vector2(30.5f, 13f), new Vector2(40f, 14f), new Vector2(46f, 17f));

            // Crêtes de pression courtes, loin des traces et des lieux.
            foreach ((Vector2 a, Vector2 b) in new[] { (new Vector2(6f, 15f), new Vector2(14f, 20f)), (new Vector2(46f, 30f), new Vector2(55f, 33f)), (new Vector2(5f, 33f), new Vector2(9f, 35f)) })
            {
                int steps = Mathf.CeilToInt(Vector2.Distance(a, b) / 1.6f);
                for (int i = 0; i <= steps; i++)
                {
                    Vector2 p = Vector2.Lerp(a, b, i / (float)steps);
                    var cell = new Vector2Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));
                    if (Terrain[cell.x, cell.y] == TerrainType.Sand && !Tracks[cell.x, cell.y]) Props.Add((cell, Prop.Ridge, i % 3));
                }
            }

            // Rochers et arbustes sur la côte, icebergs au large.
            for (int x = 1; x < Width - 1; x++)
            {
                for (int y = 1; y < Height - 1; y++)
                {
                    float h = Hash(x, y, 913);
                    var cell = new Vector2Int(x, y);
                    if (Tracks[x, y] || (cell - Cabin).sqrMagnitude < 16 || (cell - Inukshuk).sqrMagnitude < 9) continue;
                    if (Terrain[x, y] == TerrainType.Grass)
                    {
                        if (h < 0.04f) Props.Add((cell, Prop.Rock, (int)(h * 400f) % 2));
                        else if (h > 0.96f) Props.Add((cell, Prop.Shrub, (int)(h * 400f) % 2));
                    }
                    else if (Terrain[x, y] == TerrainType.Water && (y > NorthEdge(x) + 3f || x > EastEdge(y) + 2f) && h < 0.03f)
                    {
                        Props.Add((cell, Prop.Iceberg, (int)(h * 1000f) % 3));
                    }
                }
            }
        }

        /// <summary>Trace en courbe (deux segments) d'une case et demie de large, sur la neige et la glace seulement.</summary>
        private void Track(Vector2 a, Vector2 b, Vector2 c)
        {
            for (float t = 0f; t <= 1f; t += 0.01f)
            {
                Vector2 p = Vector2.Lerp(Vector2.Lerp(a, b, t), Vector2.Lerp(b, c, t), t);
                for (int dx = -1; dx <= 0; dx++)
                {
                    int x = Mathf.FloorToInt(p.x) + dx, y = Mathf.FloorToInt(p.y);
                    if (x >= 0 && y >= 0 && x < Width && y < Height && Terrain[x, y] != TerrainType.Water) Tracks[x, y] = true;
                }
            }
        }
    }
}
