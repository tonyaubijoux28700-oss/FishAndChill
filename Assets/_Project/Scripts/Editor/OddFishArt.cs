using UnityEngine;
using static FishAndChill.Editor.DetailedFish;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Poissons étonnants ajoutés aux zones les moins remplies, dans le style détaillé des autres (<see cref="DetailedFish"/>) :
    /// Banquise (chaboisseau à quatre cornes, poisson-alligator arctique, liparis des glaces, lycode polaire, grenadier de roche),
    /// baie d'Ha Long (périophtalme, plotose rayé, poisson-pierre, pégase dragon), lac d'Annecy (chabot, épinoche, loche franche),
    /// fjords (chimère commune) et Amazonie (poisson-feuille, poisson-hachette). Profil tête à droite, dessins originaux d'après
    /// l'anatomie des vraies espèces.
    /// </summary>
    public static class OddFishArt
    {
        private static Color C(float r, float g, float b) => new Color(r, g, b);

        private static Vector2[] V(params (int x, float h)[] points)
        {
            var result = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++) result[i] = new Vector2(points[i].x, points[i].h);
            return result;
        }

        public static bool TryGet(string speciesId, out DetailedFish fish)
        {
            switch (speciesId)
            {
                case "myoxocephalus-quadricornis": fish = FourhornSculpin(); return true;
                case "aspidophoroides-olrikii": fish = Alligatorfish(); return true;
                case "liparis-tunicatus": fish = Snailfish(); return true;
                case "lycodes-polaris": fish = Eelpout(); return true;
                case "coryphaenoides-rupestris": fish = Grenadier(); return true;
                case "boleophthalmus-boddarti": fish = Mudskipper(); return true;
                case "plotosus-lineatus": fish = EelCatfish(); return true;
                case "synanceia-verrucosa": fish = Stonefish(); return true;
                case "eurypegasus-draconis": fish = SeaMoth(); return true;
                case "cottus-gobio": fish = Bullhead(); return true;
                case "gasterosteus-aculeatus": fish = Stickleback(); return true;
                case "barbatula-barbatula": fish = StoneLoach(); return true;
                case "chimaera-monstrosa": fish = Chimaera(); return true;
                case "monocirrhus-polyacanthus": fish = Leaffish(); return true;
                case "carnegiella-strigata": fish = Hatchetfish(); return true;
                default: fish = null; return false;
            }
        }

        // ---------- Outils ----------

        private static void Line(Color[,] p, Vector2 a, Vector2 b, Color color)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 1.5f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 q = Vector2.Lerp(a, b, i / (float)Mathf.Max(1, steps));
                PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), color);
            }
        }

        /// <summary>Taches posées au hasard dans le corps, espacées, loin de l'œil (taille 1, ou 2 sur 2 avec un centre).</summary>
        private static System.Action<DetailedFish, Color[,]> Spots(int seed, int tries, float spacing2, Color color, Color? center = null, float tMin = 0f, float tMax = 1f, int xMin = 0, int xMax = 999)
        {
            return (f, p) =>
            {
                var random = new System.Random(seed);
                var placed = new System.Collections.Generic.List<Vector2>();
                for (int i = 0; i < tries; i++)
                {
                    int x = random.Next(0, f.Width), y = random.Next(0, f.Height);
                    if (x < xMin || x > xMax) continue;
                    if (!f.InBody(x, y) || !f.InBody(x + 1, y + 1) || !f.InBody(x - 1, y - 1)) continue;
                    float t = f.BodyT(x, y);
                    if (t < tMin || t > tMax) continue;
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) < f.EyeRadius + 2.5f) continue;
                    bool crowded = false;
                    foreach (Vector2 q in placed) if ((q - new Vector2(x, y)).sqrMagnitude < spacing2) { crowded = true; break; }
                    if (crowded) continue;
                    placed.Add(new Vector2(x, y));
                    p[x, y] = color;
                    if (center.HasValue)
                    {
                        PixelArt.Set(p, x + 1, y, color);
                        PixelArt.Set(p, x, y + 1, color);
                        PixelArt.Set(p, x + 1, y + 1, center.Value);
                    }
                }
            };
        }

        /// <summary>Bandes sombres en travers sur les nageoires déjà peintes (hors du corps), pour les poissons de fond.</summary>
        private static void BandFins(DetailedFish f, Color[,] p, int xMin, int xMax, int period, Color band, float strength)
        {
            for (int x = Mathf.Max(0, xMin); x <= Mathf.Min(f.Width - 1, xMax); x++)
            {
                for (int y = 0; y < f.Height; y++)
                {
                    if (!PixelArt.IsFilled(p, x, y) || f.InBody(x, y)) continue;
                    if (((x + y / 2) % period) < period / 2) p[x, y] = Color.Lerp(p[x, y], band, strength);
                }
            }
        }

        // ---------- Banquise ----------

        /// <summary>Chaboisseau à quatre cornes : grosse tête large et plate, quatre bosses osseuses sur le crâne (deux paires, devant et derrière les yeux), corps qui s'effile, deux dorsales, grande pectorale en éventail barrée, dos olive taché de selles sombres, ventre jaune.</summary>
        private static DetailedFish FourhornSculpin()
        {
            var fin = C(0.50f, 0.46f, 0.30f);
            var ray = C(0.26f, 0.24f, 0.14f);
            var edge = C(0.74f, 0.70f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 102, Height = 46, CenterY = 20f,
                Upper = V((12, 2f), (18, 3f), (30, 5f), (44, 7.5f), (58, 10f), (70, 11.5f), (80, 12f), (88, 11f), (94, 8.5f), (98, 5f), (100, 2f), (100, 0f)),
                Lower = V((12, 2f), (18, 3f), (30, 4.5f), (44, 6f), (58, 7.5f), (70, 8.5f), (80, 9f), (88, 8.5f), (94, 7f), (98, 4.5f), (100, 2.5f)),
                Back = C(0.36f, 0.34f, 0.20f), Flank = C(0.54f, 0.50f, 0.32f), Belly = C(0.92f, 0.84f, 0.50f), BellyStart = 0.70f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 12, Span = 8f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 89, EyeYOffset = 6.5f, EyeRadius = 2, Iris = C(0.86f, 0.74f, 0.30f),
                GillX = 80, GillStrength = 0.3f, MouthXStart = 93, MouthXEnd = 100, MouthYOffset = -2f, MouthSlope = -0.1f, Seed = 901,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 62, XFront = 74, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 58, HeightRear = 5f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 52, HeightRear = 4f, HeightFront = 4f, Shape = FinShape.Rounded, Base = C(0.78f, 0.72f, 0.46f), Ray = C(0.56f, 0.50f, 0.28f), Edge = C(0.92f, 0.86f, 0.60f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 76, BaseYOffset = -3f, Length = 15, Width = 6f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            // Selles sombres en travers du dos et marbrures.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                bool saddle = t < 0.62f && Mathf.Sin(x * 0.27f) > 0.45f && x < 84;
                if (saddle) c = Color.Lerp(c, C(0.16f, 0.14f, 0.08f), 0.55f);
                if (t < 0.7f && Mathf.PerlinNoise(x * 0.2f + 1f, y * 0.25f + 7f) > 0.64f) c = Color.Lerp(c, C(0.20f, 0.18f, 0.10f), 0.4f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                BandFins(f, p, 14, 76, 6, C(0.18f, 0.16f, 0.08f), 0.45f);
                // Les quatre « cornes » : deux bosses osseuses devant les yeux, deux plus grosses derrière.
                Color bone = C(0.82f, 0.76f, 0.56f), boneShade = C(0.44f, 0.40f, 0.26f);
                foreach (var (bx, h) in new[] { (93, 2), (84, 3) })
                {
                    int top = Mathf.RoundToInt(f.CenterY + f.UpperAt(bx));
                    for (int k = 1; k <= h; k++)
                    {
                        PixelArt.Set(p, bx, top + k, bone);
                        PixelArt.Set(p, bx - 1, top + k - 1, boneShade);
                        if (k < h) PixelArt.Set(p, bx + 1, top + k, C(0.64f, 0.58f, 0.40f));
                    }
                }

                // Épines de l'opercule.
                foreach (int dy in new[] { 1, -2 })
                {
                    Line(p, new Vector2(80, f.CenterY + dy), new Vector2(76, f.CenterY + dy + 1), C(0.30f, 0.28f, 0.16f));
                }
            });
            return fish;
        }

        /// <summary>Poisson-alligator arctique : corps très fin et allongé entièrement cuirassé de plaques osseuses (anneaux et crêtes), tête pointue, une seule petite dorsale au milieu, grande pectorale, brun sable barré de bandes sombres.</summary>
        private static DetailedFish Alligatorfish()
        {
            var fin = C(0.62f, 0.54f, 0.42f);
            var ray = C(0.34f, 0.28f, 0.20f);
            var edge = C(0.84f, 0.78f, 0.66f);
            var fish = new DetailedFish
            {
                Width = 118, Height = 26, CenterY = 12f,
                Upper = V((14, 1f), (20, 1.5f), (40, 2.5f), (60, 3.5f), (80, 4.5f), (94, 5f), (104, 4.5f), (110, 3f), (114, 1.5f), (116, 0f)),
                Lower = V((14, 1f), (20, 1.5f), (40, 2.5f), (60, 3.5f), (80, 4.5f), (94, 4.5f), (104, 4f), (110, 2.5f), (114, 1.5f), (116, 0.5f)),
                Back = C(0.40f, 0.32f, 0.24f), Flank = C(0.60f, 0.52f, 0.40f), Belly = C(0.88f, 0.84f, 0.74f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 3, XBase = 14, Span = 5f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 106, EyeYOffset = 1.5f, EyeRadius = 1, Iris = C(0.84f, 0.72f, 0.40f),
                GillX = 98, GillStrength = 0.25f, MouthXStart = 111, MouthXEnd = 116, MouthYOffset = -1f, Seed = 902,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 50, XFront = 60, HeightRear = 2f, HeightFront = 3.5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 46, XFront = 58, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 96, BaseYOffset = -1f, Length = 10, Width = 3.5f, Slope = 0.15f, Base = fin, Ray = ray, Edge = edge });
            // Larges bandes sombres en travers.
            fish.BodyPatterns.Add((x, y, t, c) => x < 100 && Mathf.Sin(x * 0.22f + 1f) > 0.55f && t < 0.8f ? Color.Lerp(c, C(0.20f, 0.14f, 0.10f), 0.55f) : c);
            fish.Overlays.Add((f, p) =>
            {
                // Plaques osseuses : jointures en travers tous les 4 pixels et deux crêtes claires le long du corps.
                for (int x = 15; x < 100; x++)
                {
                    float top = f.CenterY + f.UpperAt(x), bottom = f.CenterY - f.LowerAt(x);
                    for (int y = Mathf.CeilToInt(bottom); y <= Mathf.FloorToInt(top); y++)
                    {
                        if (!f.InBody(x, y)) continue;
                        float t = f.BodyT(x, y);
                        if (x % 4 == 0) p[x, y] = Color.Lerp(p[x, y], C(0.16f, 0.12f, 0.08f), 0.35f);
                        else if (Mathf.Abs(t - 0.3f) < 0.07f || Mathf.Abs(t - 0.72f) < 0.07f) p[x, y] = Color.Lerp(p[x, y], C(0.96f, 0.92f, 0.82f), 0.3f);
                    }
                }

                // Petites épines sur le museau.
                PixelArt.Set(p, 112, Mathf.RoundToInt(f.CenterY + f.UpperAt(112)) + 1, C(0.52f, 0.44f, 0.32f));
            });
            return fish;
        }

        /// <summary>Liparis des glaces : corps de têtard mou et gélatineux, grosse tête ronde, peau sans écailles rose brun translucide, longues dorsale et anale qui rejoignent la queue, ventouse ronde sous le ventre.</summary>
        private static DetailedFish Snailfish()
        {
            var fin = C(0.72f, 0.56f, 0.52f);
            var ray = C(0.54f, 0.38f, 0.36f);
            var edge = C(0.92f, 0.80f, 0.76f);
            var fish = new DetailedFish
            {
                Width = 94, Height = 40, CenterY = 19f,
                Upper = V((8, 1f), (14, 2f), (24, 4f), (36, 6.5f), (50, 9f), (62, 11f), (72, 12f), (80, 11.5f), (86, 9.5f), (89, 6.5f), (91, 3f), (91, 0f)),
                Lower = V((8, 1f), (14, 2f), (24, 4f), (36, 6.5f), (50, 8.5f), (62, 10f), (72, 10.5f), (80, 10f), (86, 8f), (89, 5f), (91, 3f)),
                Back = C(0.56f, 0.38f, 0.36f), Flank = C(0.78f, 0.60f, 0.56f), Belly = C(0.94f, 0.84f, 0.80f), FlankStart = 0.3f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 9, Span = 5f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 83, EyeYOffset = 3.5f, EyeRadius = 1, Iris = C(0.40f, 0.36f, 0.50f),
                GillX = 74, GillStrength = 0.18f, MouthXStart = 87, MouthXEnd = 91, MouthYOffset = -1.5f, Seed = 903,
                OutlineColor = C(0.30f, 0.14f, 0.16f),
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 8, XFront = 66, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 8, XFront = 56, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 72, BaseYOffset = -4f, Length = 9, Width = 4.5f, Slope = 0.3f, Base = fin, Ray = ray, Edge = edge });
            // Peau gélatineuse : marbrures douces et petits points clairs.
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.12f + 4f, y * 0.16f + 2f) > 0.6f ? Color.Lerp(c, C(0.44f, 0.28f, 0.28f), 0.3f) : c);
            fish.Details.Add(Spots(9031, 600, 14f, C(0.98f, 0.90f, 0.88f), null, 0.1f, 0.8f));
            fish.Overlays.Add((f, p) =>
            {
                // La ventouse sous le ventre : un disque clair cerclé, vu par la tranche.
                for (int x = 64; x <= 76; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1;
                    PixelArt.Set(p, x, y, x == 64 || x == 76 ? C(0.62f, 0.44f, 0.42f) : C(0.96f, 0.88f, 0.84f));
                    if (x > 65 && x < 75) PixelArt.Set(p, x, y - 1, C(0.70f, 0.52f, 0.50f));
                }
            });
            return fish;
        }

        /// <summary>Lycode polaire : long corps d'anguille brun, grosse tête aux lèvres charnues, dorsale et anale qui font le tour de la queue pointue, barré de bandes claires sur le dos, petite pectorale ronde.</summary>
        private static DetailedFish Eelpout()
        {
            var fin = C(0.40f, 0.30f, 0.20f);
            var ray = C(0.22f, 0.16f, 0.10f);
            var edge = C(0.62f, 0.52f, 0.38f);
            var fish = new DetailedFish
            {
                Width = 126, Height = 26, CenterY = 12f,
                Upper = V((2, 0.5f), (10, 1.5f), (30, 3f), (55, 4.5f), (80, 5.5f), (98, 6f), (108, 6f), (115, 5f), (120, 3f), (122, 1.5f), (123, 0f)),
                Lower = V((2, 0.5f), (10, 1.5f), (30, 3f), (55, 4.5f), (80, 5.5f), (98, 5.5f), (108, 5.5f), (115, 5f), (120, 3.5f), (122, 2.5f), (123, 1.5f)),
                Back = C(0.32f, 0.24f, 0.16f), Flank = C(0.50f, 0.40f, 0.28f), Belly = C(0.86f, 0.80f, 0.66f), ScaleTexture = false,
                EyeX = 116, EyeYOffset = 2f, EyeRadius = 1, Iris = C(0.78f, 0.66f, 0.40f),
                GillX = 104, GillStrength = 0.3f, MouthXStart = 117, MouthXEnd = 123, MouthYOffset = -1.5f, Seed = 904,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 0, XFront = 100, HeightRear = 2.5f, HeightFront = 2.5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 0, XFront = 82, HeightRear = 2.5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 103, BaseYOffset = -1.5f, Length = 6, Width = 3f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            // Bandes claires qui descendent du dos (et passent sur la dorsale), plus nettes vers l'avant.
            fish.BodyPatterns.Add((x, y, t, c) => x > 8 && x < 104 && t < 0.7f && (x % 11) < 3 ? Color.Lerp(c, C(0.86f, 0.80f, 0.64f), 0.6f * (1f - t)) : c);
            fish.Overlays.Add((f, p) =>
            {
                for (int x = 9; x < 104; x++)
                {
                    if ((x % 11) >= 3) continue;
                    for (int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1; y < f.Height; y++)
                    {
                        if (PixelArt.IsFilled(p, x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.80f, 0.74f, 0.58f), 0.5f);
                    }
                }

                // Lèvres charnues : un bourrelet clair au-dessus et au-dessous de la bouche.
                for (int x = 117; x <= 123; x++)
                {
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - 0.5f), Color.Lerp(p[x, Mathf.RoundToInt(f.CenterY - 0.5f)], C(0.84f, 0.72f, 0.60f), 0.6f));
                }
            });
            return fish;
        }

        /// <summary>Grenadier de roche : énorme œil bleu argent, museau arrondi qui avance au-dessus d'une bouche placée dessous, corps qui s'effile en une longue queue de rat sans nageoire caudale, haute première dorsale épineuse, longues nageoires basses jusqu'à la pointe, gris brun rugueux.</summary>
        private static DetailedFish Grenadier()
        {
            var fin = C(0.30f, 0.28f, 0.30f);
            var ray = C(0.16f, 0.14f, 0.16f);
            var edge = C(0.54f, 0.52f, 0.54f);
            var fish = new DetailedFish
            {
                Width = 128, Height = 46, CenterY = 22f,
                Upper = V((1, 0.4f), (14, 1.2f), (30, 2.5f), (50, 4.5f), (70, 7f), (86, 10f), (98, 12f), (108, 12.5f), (116, 11f), (122, 8f), (125, 5f), (126, 2.5f), (126, 0f)),
                Lower = V((1, 0.4f), (14, 1.2f), (30, 2.5f), (50, 4.5f), (70, 6.5f), (86, 8.5f), (98, 10f), (108, 10.5f), (116, 9.5f), (122, 7f), (125, 4f), (126, 2f)),
                Back = C(0.36f, 0.34f, 0.34f), Flank = C(0.58f, 0.56f, 0.54f), Belly = C(0.40f, 0.40f, 0.46f), BellyStart = 0.78f,
                EyeX = 112, EyeYOffset = 3f, EyeRadius = 3, Iris = C(0.62f, 0.78f, 0.86f),
                GillX = 100, GillStrength = 0.35f, MouthXStart = 1, MouthXEnd = 0, Seed = 905,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 92, XFront = 99, HeightRear = 2f, HeightFront = 10f, Shape = FinShape.Linear, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 0, XFront = 86, HeightRear = 1f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 0, XFront = 88, HeightRear = 1.5f, HeightFront = 3f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 98, BaseYOffset = -1f, Length = 10, Width = 3f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Bouche sous le museau, petite ventrale effilée et barbillon au menton.
                for (int x = 110; x <= 119; x++)
                {
                    int y = Mathf.RoundToInt(cy - f.LowerAt(x)) + 1;
                    PixelArt.Set(p, x, y, C(0.10f, 0.08f, 0.10f));
                    PixelArt.Set(p, x, y + 1, C(0.70f, 0.68f, 0.70f));
                }

                Line(p, new Vector2(112, cy - f.LowerAt(112) - 1), new Vector2(113, cy - f.LowerAt(112) - 3), C(0.62f, 0.60f, 0.62f));
                Line(p, new Vector2(96, cy - f.LowerAt(96) - 1), new Vector2(88, cy - f.LowerAt(96) - 4), C(0.30f, 0.28f, 0.30f));
                // Crête osseuse sous l'œil, jusqu'au bout du museau.
                for (int x = 106; x <= 125; x++) PixelArt.Set(p, x, Mathf.RoundToInt(cy - 2f + (x - 106) * 0.05f), Color.Lerp(p[x, Mathf.RoundToInt(cy - 2f)], C(0.86f, 0.84f, 0.80f), 0.4f));
                // Écailles rugueuses : petites pointes claires.
                var random = new System.Random(9051);
                for (int i = 0; i < 260; i++)
                {
                    int x = random.Next(10, 98), y = random.Next(0, f.Height);
                    if (f.InBody(x, y) && f.InBody(x, y + 1) && f.InBody(x, y - 1)) p[x, y] = Color.Lerp(p[x, y], C(0.80f, 0.78f, 0.74f), 0.35f);
                }
            });
            return fish;
        }

        // ---------- Baie d'Ha Long ----------

        /// <summary>Périophtalme : corps allongé, tête ronde et massive, gros yeux saillants tout en haut de la tête, haute première dorsale aux rayons libres, longue deuxième dorsale, pectorales musclées comme des bras pour marcher sur la vase, gris olive semé de points bleu vif.</summary>
        private static DetailedFish Mudskipper()
        {
            var fin = C(0.46f, 0.46f, 0.40f);
            var ray = C(0.24f, 0.24f, 0.20f);
            var edge = C(0.70f, 0.70f, 0.64f);
            var fish = new DetailedFish
            {
                Width = 100, Height = 40, CenterY = 15f,
                Upper = V((12, 2f), (18, 3f), (30, 4.5f), (50, 6f), (70, 7f), (82, 7.5f), (88, 8.5f), (91, 10.5f), (94, 10f), (96, 8f), (98, 5.5f), (99, 3f), (99, 0f)),
                Lower = V((12, 2f), (18, 3f), (30, 4.5f), (50, 5.5f), (70, 6.5f), (82, 7f), (90, 7f), (95, 6f), (98, 4f), (99, 2f)),
                Back = C(0.38f, 0.38f, 0.32f), Flank = C(0.56f, 0.56f, 0.48f), Belly = C(0.86f, 0.86f, 0.78f),
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 12, Span = 7f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 92, EyeYOffset = 9f, EyeRadius = 2, Iris = C(0.80f, 0.72f, 0.46f),
                GillX = 84, GillStrength = 0.3f, MouthXStart = 94, MouthXEnd = 99, MouthYOffset = -2f, Seed = 906,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 68, XFront = 80, HeightRear = 6f, HeightFront = 10f, Shape = FinShape.Linear, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 16, XFront = 62, HeightRear = 4f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = C(0.40f, 0.64f, 0.90f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 54, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 82, BaseYOffset = -4f, Length = 8, Width = 3.5f, Slope = 0.6f, Base = C(0.60f, 0.58f, 0.48f), Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.6f && Mathf.PerlinNoise(x * 0.2f + 3f, y * 0.3f) > 0.62f ? Color.Lerp(c, C(0.18f, 0.18f, 0.14f), 0.4f) : c);
            fish.Details.Add(Spots(9061, 1400, 10f, C(0.34f, 0.66f, 0.96f), null, 0.05f, 0.75f));
            fish.Overlays.Add((f, p) =>
            {
                // Points bleus aussi sur la longue dorsale.
                var random = new System.Random(9062);
                for (int i = 0; i < 300; i++)
                {
                    int x = random.Next(18, 76), y = random.Next(0, f.Height);
                    if (y > f.CenterY + f.UpperAt(x) + 1 && PixelArt.IsFilled(p, x, y) && PixelArt.IsFilled(p, x, y + 1) && i % 3 == 0) p[x, y] = C(0.40f, 0.72f, 1f);
                }

                // Le dessous de l'œil saillant, ombré sur la tête.
                for (int x = 90; x <= 94; x++) PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + 6f), Color.Lerp(p[x, Mathf.RoundToInt(f.CenterY + 6f)], Color.black, 0.3f));
            });
            return fish;
        }

        /// <summary>Plotose rayé : poisson-chat brun foncé à deux bandes blanches du museau à la queue, queue d'anguille où la deuxième dorsale, la caudale et l'anale ne font qu'une, petite première dorsale épineuse, quatre paires de barbillons.</summary>
        private static DetailedFish EelCatfish()
        {
            var fin = C(0.30f, 0.24f, 0.18f);
            var ray = C(0.16f, 0.12f, 0.08f);
            var edge = C(0.56f, 0.50f, 0.42f);
            var fish = new DetailedFish
            {
                Width = 120, Height = 32, CenterY = 15f,
                Upper = V((4, 0.5f), (14, 2f), (30, 4f), (50, 5.5f), (70, 6.5f), (86, 7.5f), (98, 7.5f), (106, 6.5f), (112, 4.5f), (115, 2.5f), (116, 0f)),
                Lower = V((4, 0.5f), (14, 2f), (30, 4f), (50, 5.5f), (70, 6.5f), (86, 7f), (98, 7f), (106, 6f), (112, 4.5f), (115, 3f), (116, 1.5f)),
                Back = C(0.22f, 0.16f, 0.12f), Flank = C(0.34f, 0.26f, 0.18f), Belly = C(0.88f, 0.84f, 0.76f), BellyStart = 0.74f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 0, XBase = 6, Span = 4f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 108, EyeYOffset = 2f, EyeRadius = 1, Iris = C(0.80f, 0.70f, 0.40f),
                GillX = 98, GillStrength = 0.3f, MouthXStart = 111, MouthXEnd = 116, MouthYOffset = -1.5f, Seed = 907,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 88, XFront = 95, HeightRear = 1f, HeightFront = 6f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 1, XFront = 66, HeightRear = 3.5f, HeightFront = 1.5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 1, XFront = 62, HeightRear = 3.5f, HeightFront = 1.5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 98, BaseYOffset = -3f, Length = 7, Width = 2.5f, Slope = 0.25f, Base = fin, Ray = ray, Edge = edge });
            // Les deux bandes blanc crème.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 113) return c;
                if ((t >= 0.20f && t <= 0.29f) || (t >= 0.50f && t <= 0.59f)) return C(0.94f, 0.92f, 0.84f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                Color barbel = C(0.74f, 0.66f, 0.54f);
                // Quatre paires de barbillons : narine, coin de la bouche, et deux sous le menton.
                Line(p, new Vector2(113, cy + 2f), new Vector2(117, cy + 4f), barbel);
                Line(p, new Vector2(112, cy - 1.5f), new Vector2(118, cy - 3f), barbel);
                Line(p, new Vector2(111, cy - 4f), new Vector2(116, cy - 7f), barbel);
                Line(p, new Vector2(108, cy - 5f), new Vector2(111, cy - 8f), barbel);
            });
            return fish;
        }

        /// <summary>Poisson-pierre : gros bloc trapu couvert de verrues, gueule immense tournée vers le haut, petits yeux tout en haut de la tête, larges pectorales en éventail, épines dorsales cachées dans la peau, marbré de gris, brun, rouille et vert algue : on le prend pour un caillou.</summary>
        private static DetailedFish Stonefish()
        {
            var fin = C(0.50f, 0.40f, 0.34f);
            var ray = C(0.28f, 0.22f, 0.18f);
            var edge = C(0.70f, 0.58f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 94, Height = 54, CenterY = 22f,
                Upper = V((12, 3f), (18, 5f), (28, 9f), (40, 14f), (52, 18f), (62, 20f), (72, 20f), (80, 18f), (86, 15f), (89, 12f), (91, 9f), (91, 6f)),
                Lower = V((12, 3f), (18, 5f), (28, 8f), (40, 11f), (52, 13f), (62, 14f), (72, 14f), (80, 13f), (86, 11f), (89, 8f), (91, 5f)),
                Back = C(0.40f, 0.34f, 0.30f), Flank = C(0.56f, 0.46f, 0.40f), Belly = C(0.74f, 0.62f, 0.56f), BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 12, Span = 9f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 76, EyeYOffset = 16f, EyeRadius = 1, Iris = C(0.86f, 0.40f, 0.26f),
                GillX = 0, MouthXStart = 1, MouthXEnd = 0, Seed = 908,
                OutlineColor = C(0.16f, 0.12f, 0.10f),
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 66, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 34, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 66, BaseYOffset = -5f, Length = 14, Width = 7f, Slope = 0.45f, Base = fin, Ray = ray, Edge = edge });
            // Marbrures de caillou : taches rouille, vert algue et sombres.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float a = Mathf.PerlinNoise(x * 0.13f + 5f, y * 0.13f + 1f), b = Mathf.PerlinNoise(x * 0.17f + 11f, y * 0.17f + 9f);
                if (a > 0.66f) c = Color.Lerp(c, C(0.72f, 0.40f, 0.28f), 0.55f);
                else if (b > 0.68f) c = Color.Lerp(c, C(0.46f, 0.54f, 0.34f), 0.5f);
                else if (a < 0.3f) c = Color.Lerp(c, C(0.18f, 0.14f, 0.12f), 0.45f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Verrues : petits boutons clairs à ombre sombre, partout sur le corps.
                var random = new System.Random(9081);
                for (int i = 0; i < 900; i++)
                {
                    int x = random.Next(14, 90), y = random.Next(0, f.Height);
                    if (!f.InBody(x, y) || !f.InBody(x, y - 1) || i % 4 != 0) continue;
                    p[x, y] = Color.Lerp(p[x, y], C(0.90f, 0.82f, 0.74f), 0.4f);
                    p[x, y - 1] = Color.Lerp(p[x, y - 1], Color.black, 0.3f);
                }

                // Bosses de peau le long du dos (franges).
                for (int x = 30; x <= 86; x += 5)
                {
                    int top = Mathf.RoundToInt(cy + f.UpperAt(x));
                    PixelArt.Set(p, x, top + 1, C(0.62f, 0.50f, 0.42f));
                    PixelArt.Set(p, x + 1, top + 1, C(0.42f, 0.34f, 0.28f));
                }

                // Gueule tournée vers le haut : fente presque verticale à l'avant de la tête, lèvre claire frangée.
                Vector2 a = new Vector2(91, cy + 9f), b = new Vector2(83, cy + 16f);
                Line(p, a, b, C(0.10f, 0.06f, 0.06f));
                Line(p, a + new Vector2(-1, -1), b + new Vector2(-1, -1), C(0.30f, 0.14f, 0.12f));
                Line(p, a + new Vector2(0, 1), b + new Vector2(0, 1), C(0.86f, 0.74f, 0.64f));
                for (int k = 0; k < 5; k++) PixelArt.Set(p, 90 - k * 2, Mathf.RoundToInt(cy + 11f + k * 1.8f), C(0.80f, 0.66f, 0.56f));
                // Bosse sombre sous l'œil (l'œil est logé dans un creux).
                PixelArt.Set(p, 75, Mathf.RoundToInt(cy + 14f), C(0.20f, 0.14f, 0.12f));
                PixelArt.Set(p, 77, Mathf.RoundToInt(cy + 14f), C(0.20f, 0.14f, 0.12f));
            });
            return fish;
        }

        /// <summary>Pégase dragon : petit tronc cuirassé large, queue faite d'anneaux osseux, long museau en tube devant, immenses pectorales en ailes de papillon déployées, nageoires ventrales en petites pattes, brun sable piqueté de blanc, ailes bordées de clair.</summary>
        private static DetailedFish SeaMoth()
        {
            var wing = C(0.62f, 0.50f, 0.36f);
            var wingRay = C(0.36f, 0.26f, 0.18f);
            var wingEdge = C(0.96f, 0.92f, 0.84f);
            var fish = new DetailedFish
            {
                Width = 92, Height = 42, CenterY = 19f,
                Upper = V((4, 1f), (12, 1.5f), (24, 2f), (34, 2.5f), (42, 4f), (52, 7f), (62, 8.5f), (70, 8f), (76, 6f), (80, 3.5f), (82, 2f), (82, 0f)),
                Lower = V((4, 1f), (12, 1.5f), (24, 2f), (34, 2.5f), (42, 4f), (52, 6f), (62, 7f), (70, 6.5f), (76, 4.5f), (80, 2.5f), (82, 1.5f)),
                Back = C(0.46f, 0.36f, 0.26f), Flank = C(0.68f, 0.56f, 0.42f), Belly = C(0.90f, 0.84f, 0.72f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 5, Span = 3f, Base = wing, Ray = wingRay, Edge = wingEdge },
                EyeX = 73, EyeYOffset = 3f, EyeRadius = 1, Iris = C(0.84f, 0.70f, 0.40f),
                GillX = 0, MouthXStart = 1, MouthXEnd = 0, Seed = 909,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 37, HeightRear = 2.5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = wing, Ray = wingRay, Edge = wingEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 37, HeightRear = 2.5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = wing, Ray = wingRay, Edge = wingEdge });
            // Les « ailes » : grandes pectorales en éventail, rabattues vers l'arrière.
            fish.PectoralFins.Add(new Pectoral { BaseX = 64, BaseYOffset = 1f, Length = 26, Width = 9f, Slope = -0.05f, Base = wing, Ray = wingRay, Edge = wingEdge });
            fish.Details.Add(Spots(9091, 600, 8f, C(0.96f, 0.94f, 0.88f), null));
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Anneaux osseux de la queue.
                for (int x = 6; x <= 44; x += 3)
                {
                    float top = cy + f.UpperAt(x), bottom = cy - f.LowerAt(x);
                    for (int y = Mathf.CeilToInt(bottom); y <= Mathf.FloorToInt(top); y++) if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.20f, 0.14f, 0.10f), 0.6f);
                    PixelArt.Set(p, x, Mathf.RoundToInt(top) + 1, C(0.62f, 0.50f, 0.38f));
                }

                // Bandes sombres sur les ailes.
                for (int x = 38; x <= 62; x++)
                {
                    for (int y = 0; y < f.Height; y++)
                    {
                        if (!PixelArt.IsFilled(p, x, y) || f.InBody(x, y)) continue;
                        if (x % 7 < 2) p[x, y] = Color.Lerp(p[x, y], C(0.24f, 0.16f, 0.10f), 0.5f);
                    }
                }

                // Le museau en tube, plat et légèrement relevé, terminé par une petite bouche dessous.
                Color snout = C(0.62f, 0.50f, 0.36f);
                for (int x = 82; x <= 90; x++)
                {
                    int y = Mathf.RoundToInt(cy + (x - 82) * 0.15f);
                    PixelArt.Set(p, x, y, snout);
                    PixelArt.Set(p, x, y + 1, Color.Lerp(snout, Color.white, 0.25f));
                    if (x % 2 == 0) PixelArt.Set(p, x, y + 1, C(0.36f, 0.26f, 0.18f));
                }

                PixelArt.Set(p, 84, Mathf.RoundToInt(cy - 1f), C(0.20f, 0.12f, 0.10f));
                // Les ventrales en petites pattes sous le tronc.
                Color leg = C(0.82f, 0.74f, 0.60f);
                Line(p, new Vector2(60, cy - f.LowerAt(60)), new Vector2(57, cy - f.LowerAt(60) - 4f), leg);
                Line(p, new Vector2(56, cy - f.LowerAt(56)), new Vector2(53, cy - f.LowerAt(56) - 4f), leg);
            });
            return fish;
        }

        // ---------- Lac d'Annecy ----------

        /// <summary>Chabot : grosse tête large et aplatie aux yeux sur le dessus, bouche large, corps sans écailles qui s'effile, deux dorsales arrondies, très grandes pectorales en éventail, brun moucheté de selles sombres, nageoires barrées.</summary>
        private static DetailedFish Bullhead()
        {
            var fin = C(0.56f, 0.46f, 0.32f);
            var ray = C(0.30f, 0.22f, 0.14f);
            var edge = C(0.78f, 0.70f, 0.54f);
            var fish = new DetailedFish
            {
                Width = 86, Height = 36, CenterY = 16f,
                Upper = V((10, 2f), (16, 2.5f), (28, 4f), (42, 5.5f), (54, 7f), (64, 8f), (72, 8f), (78, 7f), (82, 4.5f), (84, 2f), (84, 0f)),
                Lower = V((10, 2f), (16, 2.5f), (28, 3.5f), (42, 4.5f), (54, 5.5f), (64, 6.5f), (72, 7f), (78, 6.5f), (82, 4f), (84, 2.5f)),
                Back = C(0.36f, 0.28f, 0.18f), Flank = C(0.58f, 0.48f, 0.34f), Belly = C(0.90f, 0.86f, 0.76f), BellyStart = 0.74f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 10, Span = 6f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 76, EyeYOffset = 4.5f, EyeRadius = 1, Iris = C(0.86f, 0.70f, 0.36f),
                GillX = 68, GillStrength = 0.3f, MouthXStart = 78, MouthXEnd = 84, MouthYOffset = -1f, Seed = 910,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 52, XFront = 60, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 16, XFront = 50, HeightRear = 4f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 16, XFront = 46, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = C(0.80f, 0.74f, 0.60f), Ray = C(0.58f, 0.50f, 0.38f), Edge = C(0.92f, 0.88f, 0.78f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 66, BaseYOffset = -2f, Length = 12, Width = 5f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t < 0.68f && Mathf.Sin(x * 0.3f + 2f) > 0.5f && x < 70) c = Color.Lerp(c, C(0.16f, 0.12f, 0.08f), 0.5f);
                if (t < 0.72f && Mathf.PerlinNoise(x * 0.25f + 8f, y * 0.3f + 2f) > 0.62f) c = Color.Lerp(c, C(0.20f, 0.16f, 0.10f), 0.4f);
                return c;
            });
            fish.Overlays.Add((f, p) => BandFins(f, p, 1, 66, 5, C(0.20f, 0.14f, 0.08f), 0.5f));
            return fish;
        }

        /// <summary>Épinoche (mâle en parure) : petit corps fuselé au pédoncule très fin, trois épines libres devant la dorsale, épine ventrale, plaques osseuses sur le flanc, dos vert, gorge et ventre rouge vif, œil bleu.</summary>
        private static DetailedFish Stickleback()
        {
            var fin = C(0.64f, 0.70f, 0.66f);
            var ray = C(0.40f, 0.48f, 0.44f);
            var edge = C(0.86f, 0.90f, 0.88f);
            var fish = new DetailedFish
            {
                Width = 74, Height = 34, CenterY = 15f,
                Upper = V((10, 1f), (14, 1.5f), (20, 3f), (30, 5.5f), (40, 7f), (50, 7.5f), (58, 7f), (64, 5.5f), (68, 3.5f), (71, 1.5f), (71, 0f)),
                Lower = V((10, 1f), (14, 1.5f), (20, 3f), (30, 5.5f), (40, 7f), (50, 7.5f), (58, 7f), (64, 5.5f), (68, 3.5f), (71, 2f)),
                Back = C(0.24f, 0.40f, 0.30f), Flank = C(0.62f, 0.68f, 0.62f), Belly = C(0.92f, 0.32f, 0.22f), FlankStart = 0.32f, BellyStart = 0.62f,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 1, XBase = 10, Span = 6f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 63, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.34f, 0.74f, 0.96f),
                GillX = 57, GillStrength = 0.3f, GillTint = C(0.92f, 0.30f, 0.20f), MouthXStart = 67, MouthXEnd = 71, MouthYOffset = -1f, MouthSlope = -0.2f, Seed = 911,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 14, XFront = 30, HeightRear = 3f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 14, XFront = 28, HeightRear = 3f, HeightFront = 3.5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 55, BaseYOffset = -1f, Length = 7, Width = 2.5f, Slope = 0.1f, Base = fin, Ray = ray, Edge = edge });
            // Ventre blanc argenté derrière, rouge vif sous la gorge et le devant du ventre.
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.58f && x < 36 ? Color.Lerp(c, C(0.90f, 0.90f, 0.88f), Mathf.InverseLerp(36f, 26f, x)) : c);
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Plaques osseuses du flanc.
                for (int x = 32; x <= 56; x += 3)
                {
                    float top = cy + f.UpperAt(x), bottom = cy - f.LowerAt(x);
                    for (int y = Mathf.RoundToInt(Mathf.Lerp(bottom, top, 0.38f)); y <= Mathf.RoundToInt(Mathf.Lerp(bottom, top, 0.72f)); y++)
                    {
                        if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.92f, 0.96f, 0.94f), 0.35f);
                    }
                }

                // Trois épines dorsales libres : deux grandes, une petite devant la dorsale molle.
                Color spine = C(0.86f, 0.88f, 0.80f), spineShade = C(0.30f, 0.36f, 0.30f);
                foreach (var (sx, h) in new[] { (52, 6), (43, 6), (34, 2) })
                {
                    int top = Mathf.RoundToInt(cy + f.UpperAt(sx));
                    for (int k = 1; k <= h; k++)
                    {
                        PixelArt.Set(p, sx - k / 3, top + k, k == h ? spine : Color.Lerp(spine, spineShade, 0.3f));
                    }

                    PixelArt.Set(p, sx + 1, top + 1, spineShade);
                }

                // L'épine ventrale, couchée vers l'arrière.
                Line(p, new Vector2(48, cy - f.LowerAt(48)), new Vector2(42, cy - f.LowerAt(48) - 3f), spine);
            });
            return fish;
        }

        /// <summary>Loche franche : petit corps cylindrique allongé, tête basse à six barbillons autour de la bouche placée dessous, dorsale arrondie au milieu du dos, queue presque droite, brun olive marbré de taches sombres.</summary>
        private static DetailedFish StoneLoach()
        {
            var fin = C(0.58f, 0.54f, 0.38f);
            var ray = C(0.34f, 0.30f, 0.20f);
            var edge = C(0.80f, 0.76f, 0.60f);
            var fish = new DetailedFish
            {
                Width = 94, Height = 26, CenterY = 12f,
                Upper = V((12, 2f), (18, 2.5f), (30, 3.5f), (50, 4.5f), (66, 5f), (78, 5f), (86, 4f), (90, 2.5f), (91, 1f), (91, 0f)),
                Lower = V((12, 2f), (18, 2.5f), (30, 3.5f), (50, 4.5f), (66, 5f), (78, 4.5f), (86, 3.5f), (90, 2f), (91, 1f)),
                Back = C(0.40f, 0.36f, 0.22f), Flank = C(0.62f, 0.58f, 0.40f), Belly = C(0.88f, 0.86f, 0.74f), BellyStart = 0.72f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 1, XBase = 12, Span = 6f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 84, EyeYOffset = 1.5f, EyeRadius = 1, Iris = C(0.80f, 0.70f, 0.40f),
                GillX = 76, GillStrength = 0.25f, MouthXStart = 87, MouthXEnd = 90, MouthYOffset = -2f, Seed = 912,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 46, XFront = 56, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 32, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 48, XFront = 53, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 76, BaseYOffset = -2.5f, Length = 7, Width = 2.5f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.75f && Mathf.PerlinNoise(x * 0.22f + 6f, y * 0.35f + 1f) > 0.55f ? Color.Lerp(c, C(0.22f, 0.20f, 0.12f), 0.55f) : c);
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                BandFins(f, p, 1, 56, 4, C(0.24f, 0.20f, 0.12f), 0.35f);
                // Six barbillons, trois visibles de ce côté, tombant de la lèvre du haut.
                Color barbel = C(0.82f, 0.76f, 0.60f);
                Line(p, new Vector2(91, cy - 1f), new Vector2(93, cy - 3f), barbel);
                Line(p, new Vector2(89, cy - 2f), new Vector2(90, cy - 5f), barbel);
                Line(p, new Vector2(87, cy - 2f), new Vector2(86, cy - 5f), barbel);
            });
            return fish;
        }

        // ---------- Fjords ----------

        /// <summary>Chimère commune : grosse tête au museau arrondi de lapin, immense œil vert, haute première dorsale à épine venimeuse, longue deuxième dorsale basse, corps qui s'effile en long fouet, grandes pectorales en ailes, peau lisse brun argenté veinée de brun.</summary>
        private static DetailedFish Chimaera()
        {
            var fin = C(0.44f, 0.36f, 0.30f);
            var ray = C(0.26f, 0.20f, 0.16f);
            var edge = C(0.70f, 0.62f, 0.56f);
            var fish = new DetailedFish
            {
                Width = 128, Height = 50, CenterY = 22f,
                Upper = V((8, 0.4f), (16, 1f), (30, 2.5f), (50, 5f), (70, 8.5f), (86, 12f), (98, 13.5f), (108, 13f), (116, 11f), (121, 8f), (124, 5f), (125, 2f), (125, 0f)),
                Lower = V((8, 0.4f), (16, 1f), (30, 2.5f), (50, 4.5f), (70, 7f), (86, 9f), (98, 10f), (108, 9.5f), (116, 8f), (121, 6f), (124, 3.5f), (125, 2f)),
                Back = C(0.44f, 0.36f, 0.28f), Flank = C(0.72f, 0.66f, 0.58f), Belly = C(0.88f, 0.86f, 0.82f), BellyStart = 0.74f, ScaleTexture = false,
                EyeX = 112, EyeYOffset = 3f, EyeRadius = 3, Iris = C(0.34f, 0.80f, 0.52f),
                GillX = 100, GillStrength = 0.2f, MouthXStart = 1, MouthXEnd = 0, Seed = 913,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 90, XFront = 100, HeightRear = 3f, HeightFront = 13f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 10, XFront = 86, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 8, XFront = 34, HeightRear = 2.5f, HeightFront = 1.5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 70, XFront = 76, HeightRear = 1f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 100, BaseYOffset = -5f, Length = 22, Width = 6f, Slope = 0.3f, Base = fin, Ray = ray, Edge = edge });
            // Veinures brunes sur la peau argentée.
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.2f && t < 0.75f && Mathf.Abs(Mathf.PerlinNoise(x * 0.08f + 2f, y * 0.2f + 6f) - 0.5f) < 0.04f ? Color.Lerp(c, C(0.36f, 0.26f, 0.18f), 0.6f) : c);
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Le fouet de la queue.
                for (int x = 0; x <= 8; x++) PixelArt.Set(p, x, Mathf.RoundToInt(cy), C(0.50f, 0.42f, 0.36f));
                // Canaux sensoriels sur la tête (lignes sombres ondulées) et la ligne latérale.
                for (int x = 104; x <= 124; x++)
                {
                    int y = Mathf.RoundToInt(cy - 2f + Mathf.Sin(x * 0.6f) * 0.6f);
                    if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.30f, 0.22f, 0.16f), 0.6f);
                }

                for (int x = 12; x <= 100; x++)
                {
                    int y = Mathf.RoundToInt(cy + 1f + Mathf.Sin(x * 0.5f) * 0.7f);
                    if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.34f, 0.26f, 0.20f), 0.45f);
                }

                // Petite bouche de lapin sous le museau, avec ses dents en plaques.
                for (int x = 118; x <= 122; x++) PixelArt.Set(p, x, Mathf.RoundToInt(cy - f.LowerAt(x)) + 1, C(0.18f, 0.12f, 0.10f));
                PixelArt.Set(p, 121, Mathf.RoundToInt(cy - f.LowerAt(121)) + 2, C(0.94f, 0.92f, 0.86f));
            });
            return fish;
        }

        // ---------- Amazonie ----------

        /// <summary>Poisson-feuille : corps haut et plat en forme de feuille morte, museau pointu à grande bouche et petit barbillon au menton, nervure sombre de l'œil au dos, nageoires de l'arrière transparentes, brun jaune marbré.</summary>
        private static DetailedFish Leaffish()
        {
            var clear = C(0.84f, 0.80f, 0.68f);
            var clearRay = C(0.66f, 0.58f, 0.44f);
            var fin = C(0.56f, 0.42f, 0.24f);
            var fish = new DetailedFish
            {
                Width = 80, Height = 46, CenterY = 22f,
                Upper = V((14, 2f), (18, 4f), (26, 10f), (36, 14f), (46, 15f), (56, 13f), (64, 9.5f), (70, 6f), (74, 3f), (77, 1f), (77, 0f)),
                Lower = V((14, 2f), (18, 4f), (26, 10f), (36, 14f), (46, 14.5f), (56, 12f), (64, 8.5f), (70, 5f), (74, 2.5f), (77, 1f)),
                Back = C(0.46f, 0.34f, 0.18f), Flank = C(0.66f, 0.52f, 0.28f), Belly = C(0.76f, 0.62f, 0.38f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 3, XBase = 14, Span = 7f, Base = clear, Ray = clearRay, Edge = C(0.94f, 0.92f, 0.86f) },
                EyeX = 66, EyeYOffset = 2f, EyeRadius = 1, Iris = C(0.70f, 0.52f, 0.26f),
                GillX = 58, GillStrength = 0.2f, MouthXStart = 70, MouthXEnd = 77, MouthYOffset = -0.5f, MouthSlope = 0.15f, Seed = 914,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 36, XFront = 58, HeightRear = 4f, HeightFront = 3f, Base = fin, Ray = C(0.30f, 0.22f, 0.12f), Edge = C(0.74f, 0.60f, 0.36f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 16, XFront = 36, HeightRear = 6f, HeightFront = 4f, Shape = FinShape.Rounded, Base = clear, Ray = clearRay, Edge = C(0.94f, 0.92f, 0.86f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 16, XFront = 40, HeightRear = 6f, HeightFront = 4f, Shape = FinShape.Rounded, Base = clear, Ray = clearRay, Edge = C(0.94f, 0.92f, 0.86f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 58, BaseYOffset = -2f, Length = 5, Width = 2f, Slope = 0.2f, Base = clear, Ray = clearRay, Edge = C(0.94f, 0.92f, 0.86f) });
            // Taches de feuille morte.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float n = Mathf.PerlinNoise(x * 0.14f + 3f, y * 0.14f + 8f);
                if (n > 0.64f) return Color.Lerp(c, C(0.28f, 0.18f, 0.08f), 0.5f);
                if (n < 0.3f) return Color.Lerp(c, C(0.86f, 0.74f, 0.42f), 0.35f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Nervures : une ligne sombre du museau à travers l'œil jusqu'à la dorsale, deux plus fines vers le dos et la queue.
                Line(p, new Vector2(75, cy - 0.5f), new Vector2(46, cy + 13f), C(0.26f, 0.16f, 0.08f));
                Line(p, new Vector2(64, cy - 2f), new Vector2(30, cy - 10f), Color.Lerp(C(0.26f, 0.16f, 0.08f), C(0.6f, 0.46f, 0.24f), 0.4f));
                Line(p, new Vector2(60, cy), new Vector2(18, cy + 1f), Color.Lerp(C(0.26f, 0.16f, 0.08f), C(0.6f, 0.46f, 0.24f), 0.4f));
                // Le barbillon du menton, comme une queue de feuille.
                Line(p, new Vector2(73, cy - f.LowerAt(73)), new Vector2(74, cy - f.LowerAt(73) - 4f), C(0.62f, 0.48f, 0.26f));
            });
            return fish;
        }

        /// <summary>Poisson-hachette marbré : dos tout droit, ventre en quille très profonde comme une lame de hachette, longues pectorales en ailes, dorsale tout à l'arrière, petite bouche tournée vers le haut, argenté et marbré de lignes noires en zigzag.</summary>
        private static DetailedFish Hatchetfish()
        {
            var fin = C(0.82f, 0.82f, 0.76f);
            var ray = C(0.56f, 0.56f, 0.50f);
            var edge = C(0.96f, 0.96f, 0.92f);
            var fish = new DetailedFish
            {
                Width = 68, Height = 42, CenterY = 30f,
                Upper = V((10, 1f), (14, 1.5f), (24, 2.5f), (36, 3f), (48, 3f), (56, 3f), (60, 2.5f), (63, 1.5f), (65, 0f)),
                Lower = V((10, 1f), (14, 2f), (20, 5f), (26, 10f), (32, 17f), (38, 22f), (44, 24f), (50, 22f), (56, 15f), (60, 8f), (63, 4f), (65, 2f)),
                Back = C(0.38f, 0.38f, 0.28f), Flank = C(0.80f, 0.80f, 0.72f), Belly = C(0.92f, 0.90f, 0.84f), FlankStart = 0.15f, BellyStart = 0.5f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 10, Span = 7f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 59, EyeYOffset = -1f, EyeRadius = 2, Iris = C(0.80f, 0.80f, 0.76f),
                GillX = 52, GillStrength = 0.25f, MouthXStart = 62, MouthXEnd = 65, MouthYOffset = 1f, MouthSlope = -0.4f, Seed = 915,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 15, XFront = 20, HeightRear = 2f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 12, XFront = 24, HeightRear = 3f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            // Les longues pectorales en ailes, rabattues vers l'arrière le long du dos.
            fish.PectoralFins.Add(new Pectoral { BaseX = 54, BaseYOffset = 0f, Length = 22, Width = 2.5f, Slope = -0.05f, Base = fin, Ray = ray, Edge = edge });
            // Ligne sombre le long du flanc et marbrures noires en zigzag sur la lame du ventre.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t > 0.08f && t < 0.16f) return C(0.16f, 0.16f, 0.12f);
                if (t > 0.25f && Mathf.Abs(Mathf.Sin(x * 0.35f + y * 0.6f + Mathf.Sin(y * 0.4f) * 2f)) < 0.14f) return Color.Lerp(c, C(0.10f, 0.10f, 0.08f), 0.8f);
                return c;
            });
            return fish;
        }
    }
}
