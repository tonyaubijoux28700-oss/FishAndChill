using UnityEngine;
using static FishAndChill.Editor.DetailedFish;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Trente nouvelles espèces, poissons étonnants et géants rares (les requins sont dans <see cref="SharkArt"/>, la raie
    /// arctique dans <see cref="StingrayArt"/>) : dessins détaillés (<see cref="DetailedFish"/>), profil tête à droite,
    /// originaux, d'après l'anatomie et la livrée des vraies espèces.
    /// </summary>
    public static class WonderFishArt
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
                case "antennarius-commerson": fish = Frogfish(); return true;
                case "taenianotus-triacanthus": fish = LeafScorpion(); return true;
                case "istiophorus-platypterus": fish = Sailfish(); return true;
                case "platax-teira": fish = Batfish(); return true;
                case "cymbacephalus-beauforti": fish = Crocodilefish(); return true;
                case "gymnosarda-unicolor": fish = DogtoothTuna(); return true;
                case "solenostomus-paradoxus": fish = GhostPipefish(); return true;
                case "oxymonacanthus-longirostris": fish = Filefish(); return true;
                case "monocentris-japonica": fish = Pineconefish(); return true;
                case "inimicus-japonicus": fish = DevilStinger(); return true;
                case "saurida-undosquamis": fish = Lizardfish(); return true;
                case "lactoria-cornuta": fish = Cowfish(); return true;
                case "megalops-cyprinoides": fish = Tarpon(); return true;
                case "eumicrotremus-spinosus": fish = SpinyLumpsucker(); return true;
                case "hucho-taimen": fish = Taimen(); return true;
                case "zeus-faber": fish = JohnDory(); return true;
                case "xiphias-gladius": fish = Swordfish(); return true;
                case "chelidonichthys-cuculus": fish = Gurnard(); return true;
                case "labrus-bergylta": fish = Wrasse(); return true;
                case "apteronotus-albifrons": fish = Knifefish(); return true;
                case "anableps-anableps": fish = FourEyes(); return true;
                case "brachyplatystoma-filamentosum": fish = Piraiba(); return true;
                case "rhodeus-amarus": fish = Bitterling(); return true;
                case "lepomis-gibbosus": fish = Pumpkinseed(); return true;
                case "sander-lucioperca": fish = Zander(); return true;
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

        /// <summary>Points posés sur les nageoires déjà peintes (hors du corps), en quinconce.</summary>
        private static void FinDots(DetailedFish f, Color[,] p, int xMin, int xMax, int period, Color color, bool above = true, bool below = true)
        {
            for (int x = Mathf.Max(0, xMin); x <= Mathf.Min(f.Width - 1, xMax); x++)
            {
                for (int y = 0; y < f.Height; y++)
                {
                    if (!PixelArt.IsFilled(p, x, y) || f.InBody(x, y)) continue;
                    bool isAbove = y > f.CenterY;
                    if ((isAbove && !above) || (!isAbove && !below)) continue;
                    if ((x + (y / period % 2) * (period / 2)) % period == 0 && y % period == 0) p[x, y] = color;
                }
            }
        }

        private static void Disc(Color[,] p, float cx, float cy, float r, Color color)
        {
            for (int x = Mathf.FloorToInt(cx - r); x <= Mathf.CeilToInt(cx + r); x++)
            {
                for (int y = Mathf.FloorToInt(cy - r); y <= Mathf.CeilToInt(cy + r); y++)
                {
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r) PixelArt.Set(p, x, y, color);
                }
            }
        }

        // ---------- Île Mahana ----------

        /// <summary>Poisson-grenouille géant : boule jaune d'ocre couverte de verrues, grande bouche tournée vers le haut, pectorales en pattes, leurre au bout d'une canne sur le front.</summary>
        private static DetailedFish Frogfish()
        {
            var fin = C(0.80f, 0.60f, 0.22f);
            var ray = C(0.60f, 0.42f, 0.14f);
            var edge = C(0.92f, 0.76f, 0.36f);
            var fish = new DetailedFish
            {
                Width = 78, Height = 56, CenterY = 26f,
                Upper = V((12, 2f), (18, 6f), (26, 13f), (36, 18f), (46, 19f), (54, 17f), (60, 13f), (64, 8f), (67, 3f)),
                Lower = V((12, 2f), (18, 6f), (26, 12f), (36, 16f), (46, 17f), (54, 15f), (60, 11f), (64, 6f), (67, 2f)),
                Back = C(0.74f, 0.52f, 0.16f), Flank = C(0.88f, 0.66f, 0.24f), Belly = C(0.94f, 0.80f, 0.44f), FlankStart = 0.3f, BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 13, Span = 9f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 57, EyeYOffset = 9f, EyeRadius = 2, Iris = C(0.86f, 0.70f, 0.24f),
                GillX = 0, MouthXStart = 56, MouthXEnd = 67, MouthYOffset = 3f, MouthSlope = -0.45f, Seed = 2001,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 16, XFront = 44, HeightRear = 4f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 16, XFront = 30, HeightRear = 4f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            // Les pectorales en « bras » coudés, appuyés au sol.
            fish.PectoralFins.Add(new Pectoral { BaseX = 44, BaseYOffset = -9f, Length = 10, Width = 3.5f, Slope = 0.8f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.25f, y * 0.25f) > 0.66f ? Color.Lerp(c, C(0.56f, 0.36f, 0.10f), 0.4f) : c);
            fish.Details.Add(Spots(70, 14, 64, 0.05f, 0.95f, C(0.98f, 0.86f, 0.52f), C(0.50f, 0.32f, 0.08f), 2011, 0.4f));
            fish.Overlays.Add((f, p) =>
            {
                // La canne (illicium) qui part du museau, et son leurre rose en houppette.
                float baseY = f.CenterY + f.UpperAt(64f) - 1f;
                Line(p, new Vector2(64f, baseY), new Vector2(72f, baseY + 8f), C(0.60f, 0.44f, 0.18f));
                Disc(p, 73f, baseY + 9f, 1.6f, C(0.96f, 0.56f, 0.62f));
                PixelArt.Set(p, 74, Mathf.RoundToInt(baseY + 10f), C(1f, 0.82f, 0.84f));
            });
            return fish;
        }

        /// <summary>Rascasse feuille : petite, plate et haute, grande dorsale en voile qui commence sur la tête, jaune pâle tavelé de brun, bouche tournée vers le haut.</summary>
        private static DetailedFish LeafScorpion()
        {
            var fin = C(0.90f, 0.78f, 0.40f);
            var ray = C(0.62f, 0.46f, 0.20f);
            var edge = C(0.98f, 0.92f, 0.66f);
            var fish = new DetailedFish
            {
                Width = 62, Height = 58, CenterY = 24f,
                Upper = V((10, 2f), (16, 6f), (24, 10f), (34, 12.5f), (44, 13f), (50, 11f), (55, 7f), (58, 3f)),
                Lower = V((10, 2f), (16, 5f), (24, 8f), (34, 10f), (44, 10f), (50, 9f), (55, 6f), (58, 3f)),
                Back = C(0.82f, 0.66f, 0.30f), Flank = C(0.92f, 0.80f, 0.44f), Belly = C(0.96f, 0.90f, 0.66f), FlankStart = 0.3f, BellyStart = 0.7f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 11, Span = 8f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 50, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.78f, 0.56f, 0.22f),
                GillX = 44, GillStrength = 0.3f, MouthXStart = 54, MouthXEnd = 59, MouthYOffset = -1f, MouthSlope = -0.4f, Seed = 2002,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 13, XFront = 54, HeightRear = 9f, HeightFront = 17f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 14, XFront = 26, HeightRear = 6f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 44, BaseYOffset = -3f, Length = 9, Width = 3.5f, Slope = 0.4f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.3f + 4f, y * 0.3f) > 0.62f ? Color.Lerp(c, C(0.54f, 0.36f, 0.16f), 0.5f) : c);
            fish.Overlays.Add((f, p) => FinDots(f, p, 10, 56, 4, C(0.58f, 0.38f, 0.16f)));
            return fish;
        }

        /// <summary>Voilier : long et fin, bleu nuit et argent barré de points bleus, immense voile dorsale bleue tachée de noir, rostre fin, longues pelviennes, queue en croissant.</summary>
        private static DetailedFish Sailfish()
        {
            var fin = C(0.12f, 0.22f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 132, Height = 62, CenterY = 22f,
                Upper = V((16, 1.6f), (24, 3.2f), (40, 6.5f), (58, 8f), (76, 8f), (92, 6.5f), (102, 4.5f), (108, 2.6f), (111, 1.2f)),
                Lower = V((16, 1.6f), (24, 3f), (40, 6f), (58, 7.5f), (76, 7.5f), (92, 6.2f), (102, 4.4f), (108, 2.6f), (111, 1.2f)),
                Back = C(0.08f, 0.16f, 0.36f), Flank = C(0.30f, 0.42f, 0.62f), Belly = C(0.88f, 0.90f, 0.94f),
                FlankStart = 0.3f, BellyStart = 0.56f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 17, Span = 18f, Base = fin, Ray = C(0.20f, 0.30f, 0.52f), Edge = C(0.30f, 0.44f, 0.66f) },
                EyeX = 103, EyeYOffset = 1.5f, EyeRadius = 1, Iris = C(0.30f, 0.36f, 0.46f),
                GillX = 97, MouthXStart = 108, MouthXEnd = 111, MouthYOffset = -0.5f, Seed = 2003,
            };
            // La voile : haute sur presque toute la longueur du dos.
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 36, XFront = 98, HeightRear = 8f, HeightFront = 22f, Shape = FinShape.Rounded, Base = C(0.16f, 0.30f, 0.66f), Ray = C(0.10f, 0.18f, 0.44f), Edge = C(0.36f, 0.56f, 0.92f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 24, HeightRear = 2f, HeightFront = 3f, Base = fin, Ray = fin, Edge = C(0.30f, 0.44f, 0.70f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 36, HeightRear = 2f, HeightFront = 6f, Shape = FinShape.Falcate, Base = fin, Ray = C(0.24f, 0.36f, 0.62f), Edge = C(0.36f, 0.52f, 0.80f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 84, XFront = 88, HeightRear = 14f, HeightFront = 2f, Base = fin, Ray = fin, Edge = C(0.30f, 0.44f, 0.70f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 95, BaseYOffset = -2f, Length = 12, Width = 2f, Slope = 0.5f, Base = fin, Ray = C(0.24f, 0.34f, 0.56f), Edge = C(0.36f, 0.50f, 0.76f) });
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.2f && t < 0.55f && x > 30 && x < 94 && x % 6 == 0 && y % 3 == 0 ? C(0.56f, 0.78f, 0.98f) : c);
            fish.Overlays.Add((f, p) =>
            {
                FinDots(f, p, 38, 96, 5, C(0.06f, 0.10f, 0.24f), true, false);
                float y = f.CenterY + 0.5f;
                for (int x = 110; x < f.Width; x++)
                {
                    float k = (x - 110f) / (f.Width - 110f);
                    PixelArt.Set(p, x, Mathf.RoundToInt(y), C(0.12f, 0.18f, 0.30f));
                    if (k < 0.5f) PixelArt.Set(p, x, Mathf.RoundToInt(y) + 1, C(0.30f, 0.40f, 0.58f));
                }
            });
            return fish;
        }

        // ---------- Grande Barrière ----------

        /// <summary>Poisson-chauve-souris : disque très haut et plat, argent, grandes dorsale et anale en faux, deux bandes sombres en travers (l'une sur l'œil), pelviennes noires.</summary>
        private static DetailedFish Batfish()
        {
            var fin = C(0.70f, 0.70f, 0.64f);
            var ray = C(0.46f, 0.46f, 0.42f);
            var edge = C(0.30f, 0.30f, 0.28f);
            var fish = new DetailedFish
            {
                Width = 70, Height = 82, CenterY = 40f,
                Upper = V((10, 2f), (16, 6f), (24, 13f), (34, 18f), (44, 19f), (52, 17f), (58, 13f), (62, 7f), (65, 3f)),
                Lower = V((10, 2f), (16, 6f), (24, 12f), (34, 17f), (44, 18f), (52, 16f), (58, 11f), (62, 6f), (65, 2f)),
                Back = C(0.58f, 0.58f, 0.52f), Flank = C(0.78f, 0.78f, 0.72f), Belly = C(0.90f, 0.90f, 0.86f), FlankStart = 0.3f, BellyStart = 0.7f, ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 11, Span = 10f, Base = fin, Ray = ray, Edge = C(0.86f, 0.86f, 0.80f) },
                EyeX = 58, EyeYOffset = 5f, EyeRadius = 2, Iris = C(0.86f, 0.80f, 0.50f),
                GillX = 52, GillStrength = 0.3f, MouthXStart = 62, MouthXEnd = 65, MouthYOffset = 1f, MouthSlope = 0f, Seed = 2004,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 16, XFront = 46, HeightRear = 6f, HeightFront = 19f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 16, XFront = 44, HeightRear = 6f, HeightFront = 17f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 48, XFront = 52, HeightRear = 13f, HeightFront = 4f, Base = C(0.16f, 0.16f, 0.16f), Ray = C(0.10f, 0.10f, 0.10f), Edge = C(0.24f, 0.24f, 0.24f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 50, BaseYOffset = -2f, Length = 8, Width = 3f, Slope = 0.3f, Base = fin, Ray = ray, Edge = C(0.88f, 0.88f, 0.82f) });
            fish.BodyPatterns.Add(VerticalBars(new[] { 59, 45 }, 5, C(0.20f, 0.20f, 0.18f), 1f, 0.05f));
            return fish;
        }

        /// <summary>Poisson-crocodile : long et bas, énorme tête plate, marbré vert-gris de selles sombres, grande pectorale en éventail, œil couvert d'une dentelle de peau.</summary>
        private static DetailedFish Crocodilefish()
        {
            var fin = C(0.50f, 0.54f, 0.42f);
            var ray = C(0.28f, 0.30f, 0.22f);
            var edge = C(0.70f, 0.72f, 0.60f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 32, CenterY = 14f,
                Upper = V((14, 1.5f), (24, 3f), (40, 4.5f), (60, 5.5f), (78, 6f), (90, 5.8f), (100, 4.4f), (106, 2.4f), (109, 0.8f)),
                Lower = V((14, 1.5f), (24, 2.5f), (40, 3.5f), (60, 4f), (78, 4f), (90, 3.6f), (100, 2.6f), (106, 1.6f), (109, 0.8f)),
                Back = C(0.40f, 0.44f, 0.34f), Flank = C(0.56f, 0.58f, 0.46f), Belly = C(0.86f, 0.86f, 0.76f), FlankStart = 0.35f, BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 15, Span = 6f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 93, EyeYOffset = 4.5f, EyeRadius = 2, Iris = C(0.56f, 0.58f, 0.40f),
                GillX = 84, GillStrength = 0.3f, MouthXStart = 98, MouthXEnd = 109, MouthYOffset = -1.5f, MouthSlope = 0.05f, Seed = 2005,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 64, XFront = 76, HeightRear = 3f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 60, HeightRear = 3f, HeightFront = 3.5f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 56, HeightRear = 3f, HeightFront = 3f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 80, BaseYOffset = -2f, Length = 13, Width = 5f, Slope = 0.25f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t < 0.7f && Mathf.Sin(x * 0.22f) > 0.55f) c = Color.Lerp(c, C(0.20f, 0.22f, 0.16f), 0.5f);
                if (Mathf.PerlinNoise(x * 0.3f, y * 0.3f + 9f) > 0.66f) c = Color.Lerp(c, C(0.80f, 0.80f, 0.66f), 0.35f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                BandFinsLike(f, p, 14, 92, 5, C(0.20f, 0.22f, 0.16f));
                // Arêtes osseuses sur la tête plate.
                for (int x = 86; x < 104; x += 3)
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) - 1;
                    if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.86f, 0.86f, 0.74f), 0.5f);
                }
            });
            return fish;
        }

        private static void BandFinsLike(DetailedFish f, Color[,] p, int xMin, int xMax, int period, Color band)
        {
            for (int x = Mathf.Max(0, xMin); x <= Mathf.Min(f.Width - 1, xMax); x++)
            {
                for (int y = 0; y < f.Height; y++)
                {
                    if (!PixelArt.IsFilled(p, x, y) || f.InBody(x, y)) continue;
                    if (((x + y / 2) % period) < period / 2) p[x, y] = Color.Lerp(p[x, y], band, 0.45f);
                }
            }
        }

        /// <summary>Thon à dents de chien : corps de thon bleu-gris sans taches, lèvres épaisses et dents coniques visibles, pointes blanches à la seconde dorsale et à l'anale, ligne latérale ondulée.</summary>
        private static DetailedFish DogtoothTuna()
        {
            var fin = C(0.20f, 0.26f, 0.38f);
            var fish = new DetailedFish
            {
                Width = 110, Height = 46, CenterY = 21f,
                Upper = V((14, 1.5f), (20, 3f), (34, 8f), (52, 11f), (70, 11.5f), (86, 9.5f), (96, 6.5f), (102, 3.5f), (105, 1.5f)),
                Lower = V((14, 1.5f), (20, 3f), (34, 7f), (52, 9.5f), (70, 10f), (86, 8.5f), (96, 6f), (102, 3.5f), (105, 1.8f)),
                Back = C(0.16f, 0.22f, 0.34f), Flank = C(0.46f, 0.54f, 0.64f), Belly = C(0.88f, 0.90f, 0.92f), FlankStart = 0.3f, BellyStart = 0.62f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 15, Span = 18f, Base = fin, Ray = C(0.14f, 0.18f, 0.28f), Edge = C(0.30f, 0.38f, 0.52f) },
                EyeX = 96, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.70f, 0.70f, 0.56f),
                GillX = 88, MouthXStart = 97, MouthXEnd = 105, MouthYOffset = -2f, Seed = 2006,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 62, XFront = 86, HeightRear = 2f, HeightFront = 8f, Shape = FinShape.Falcate, Base = fin, Ray = C(0.14f, 0.18f, 0.28f), Edge = C(0.34f, 0.42f, 0.56f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 46, XFront = 56, HeightRear = 2f, HeightFront = 8f, Shape = FinShape.Falcate, Base = fin, Ray = C(0.14f, 0.18f, 0.28f), Edge = C(0.96f, 0.96f, 0.94f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 44, XFront = 54, HeightRear = 2f, HeightFront = 7f, Shape = FinShape.Falcate, Base = fin, Ray = C(0.14f, 0.18f, 0.28f), Edge = C(0.96f, 0.96f, 0.94f) });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 44, HeightRear = 1.5f, HeightFront = 1.5f, Base = C(0.50f, 0.56f, 0.40f), Ray = C(0.40f, 0.44f, 0.30f), Edge = C(0.66f, 0.70f, 0.50f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 42, HeightRear = 1.5f, HeightFront = 1.5f, Base = C(0.50f, 0.56f, 0.40f), Ray = C(0.40f, 0.44f, 0.30f), Edge = C(0.66f, 0.70f, 0.50f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 88, BaseYOffset = -1f, Length = 11, Width = 2.2f, Slope = 0.3f, Base = fin, Ray = C(0.14f, 0.18f, 0.28f), Edge = C(0.34f, 0.42f, 0.56f) });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.Abs(t - (0.3f + Mathf.Sin(x * 0.12f) * 0.04f)) < 0.03f && x > 24 && x < 92 ? Color.Lerp(c, C(0.80f, 0.84f, 0.90f), 0.45f) : c);
            fish.Overlays.Add((f, p) =>
            {
                // Les dents coniques qui dépassent des lèvres.
                int y = Mathf.RoundToInt(f.CenterY - 2f);
                for (int x = 98; x <= 104; x += 2)
                {
                    PixelArt.Set(p, x, y - 1, C(0.96f, 0.94f, 0.88f));
                    PixelArt.Set(p, x + 1, y + 1, C(0.96f, 0.94f, 0.88f));
                }
            });
            return fish;
        }

        // ---------- Maldives ----------

        /// <summary>Poisson-fantôme arlequin : petit, museau en long tube, grandes nageoires en éventail (dorsale et pelviennes) rouges semées de blanc et de jaune, bordées de noir, petites franges de peau.</summary>
        private static DetailedFish GhostPipefish()
        {
            var fin = C(0.84f, 0.26f, 0.20f);
            var ray = C(0.60f, 0.12f, 0.10f);
            var edge = C(0.12f, 0.08f, 0.08f);
            var fish = new DetailedFish
            {
                Width = 82, Height = 48, CenterY = 24f,
                Upper = V((12, 1f), (18, 2.5f), (28, 4f), (40, 5f), (50, 4.5f), (56, 3f), (60, 2f), (62, 1.4f), (76, 1f), (79, 0.6f)),
                Lower = V((12, 1f), (18, 2f), (28, 3.5f), (40, 5f), (50, 4.5f), (56, 3f), (60, 2f), (62, 1.2f), (76, 0.8f), (79, 0.6f)),
                Back = C(0.80f, 0.22f, 0.18f), Flank = C(0.92f, 0.40f, 0.30f), Belly = C(0.98f, 0.80f, 0.56f), FlankStart = 0.3f, BellyStart = 0.7f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 13, Span = 10f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 58, EyeYOffset = 1f, EyeRadius = 1, Iris = C(0.96f, 0.80f, 0.30f),
                GillX = 0, MouthXStart = 77, MouthXEnd = 79, MouthYOffset = 0f, Seed = 2007,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 50, HeightRear = 8f, HeightFront = 12f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 32, XFront = 50, HeightRear = 13f, HeightFront = 9f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => (x / 3 + y / 2) % 4 == 0 ? Color.Lerp(c, C(0.98f, 0.94f, 0.86f), 0.7f) : (x / 4) % 5 == 0 ? Color.Lerp(c, C(0.14f, 0.08f, 0.08f), 0.5f) : c);
            fish.Overlays.Add((f, p) =>
            {
                FinDots(f, p, 2, 52, 3, C(0.98f, 0.94f, 0.86f));
                FinDots(f, p, 3, 51, 5, C(0.98f, 0.84f, 0.24f));
                // Franges de peau qui pendent sous le tube du museau.
                for (int x = 62; x <= 74; x += 4)
                {
                    int y = Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1;
                    PixelArt.Set(p, x, y, C(0.96f, 0.86f, 0.70f));
                    PixelArt.Set(p, x, y - 1, C(0.84f, 0.26f, 0.20f));
                }
            });
            return fish;
        }

        /// <summary>Poisson-lime à taches orange : petit, haut et plat, turquoise semé de grosses taches orange en rangées, long museau orange, épine dressée sur la tête.</summary>
        private static DetailedFish Filefish()
        {
            var fin = C(0.40f, 0.76f, 0.66f);
            var ray = C(0.26f, 0.56f, 0.48f);
            var edge = C(0.70f, 0.92f, 0.84f);
            var fish = new DetailedFish
            {
                Width = 68, Height = 42, CenterY = 20f,
                Upper = V((10, 1.5f), (14, 4f), (22, 8f), (32, 10f), (42, 10f), (50, 7.5f), (54, 4.5f), (58, 2.5f), (62, 1.6f), (65, 1f)),
                Lower = V((10, 1.5f), (14, 4f), (22, 8f), (32, 11f), (40, 11f), (48, 8f), (52, 5f), (56, 3f), (62, 1.6f), (65, 1f)),
                Back = C(0.14f, 0.52f, 0.48f), Flank = C(0.24f, 0.64f, 0.58f), Belly = C(0.36f, 0.72f, 0.62f), FlankStart = 0.3f, BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 11, Span = 6f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 51, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.96f, 0.56f, 0.16f),
                GillX = 0, MouthXStart = 62, MouthXEnd = 65, MouthYOffset = 0f, Seed = 2008,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 14, XFront = 30, HeightRear = 3f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 14, XFront = 30, HeightRear = 3f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => x > 56 ? Color.Lerp(c, C(0.96f, 0.56f, 0.16f), 0.75f) : c);
            fish.Details.Add(Spots(60, 12, 54, 0.04f, 0.96f, C(0.98f, 0.58f, 0.14f), C(0.86f, 0.40f, 0.08f), 2081, 0.9f));
            fish.Overlays.Add((f, p) =>
            {
                float top = f.CenterY + f.UpperAt(47f);
                Line(p, new Vector2(47f, top), new Vector2(45f, top + 6f), C(0.20f, 0.48f, 0.44f));
                PixelArt.Set(p, 45, Mathf.RoundToInt(top + 6f), C(0.96f, 0.56f, 0.16f));
            });
            return fish;
        }

        // ---------- Baie japonaise ----------

        /// <summary>Poisson-pomme de pin : ovale, cuirassé de grosses écailles en plaques jaune vif bordées de noir, épines fortes, gros œil, petite lanterne rouge au coin de la mâchoire.</summary>
        private static DetailedFish Pineconefish()
        {
            var fin = C(0.90f, 0.76f, 0.26f);
            var ray = C(0.30f, 0.22f, 0.06f);
            var edge = C(0.98f, 0.90f, 0.56f);
            var fish = new DetailedFish
            {
                Width = 58, Height = 42, CenterY = 20f,
                Upper = V((10, 2f), (14, 5f), (20, 10f), (30, 13f), (40, 13f), (46, 11f), (50, 8f), (53, 4f), (55, 2f)),
                Lower = V((10, 2f), (14, 5f), (20, 9f), (30, 12f), (40, 12f), (46, 10f), (50, 7f), (53, 4f), (55, 2f)),
                Back = C(0.86f, 0.66f, 0.14f), Flank = C(0.96f, 0.80f, 0.22f), Belly = C(0.98f, 0.90f, 0.50f), FlankStart = 0.3f, BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 3, XBase = 11, Span = 6f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 44, EyeYOffset = 2.5f, EyeRadius = 3, Iris = C(0.90f, 0.80f, 0.40f),
                GillX = 38, GillStrength = 0.4f, MouthXStart = 49, MouthXEnd = 55, MouthYOffset = -5f, MouthSlope = -0.1f, Seed = 2009,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 28, XFront = 40, HeightRear = 3f, HeightFront = 6f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 15, XFront = 24, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 15, XFront = 24, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 36, XFront = 40, HeightRear = 6f, HeightFront = 2f, Base = fin, Ray = ray, Edge = C(0.98f, 0.96f, 0.80f), Spiny = true });
            // Les plaques : un treillis en losanges noirs.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 38) return c;
                bool line = ((x + y) % 6 == 0) || ((x - y + 600) % 6 == 0);
                return line ? Color.Lerp(c, C(0.12f, 0.08f, 0.02f), 0.75f) : c;
            });
            fish.Overlays.Add((f, p) =>
            {
                int y = Mathf.RoundToInt(f.CenterY - 6f);
                PixelArt.Set(p, 50, y, C(0.96f, 0.30f, 0.22f));
                PixelArt.Set(p, 51, y, C(1f, 0.56f, 0.40f));
            });
            return fish;
        }

        /// <summary>Poisson-démon : tête difforme et bosselée, yeux en tourelles sur le dessus, bouche tournée vers le ciel, marbré brun-rouge, grandes pectorales rouge orangé barrées de noir et doigts libres pour marcher.</summary>
        private static DetailedFish DevilStinger()
        {
            var fin = C(0.56f, 0.36f, 0.24f);
            var ray = C(0.30f, 0.18f, 0.12f);
            var edge = C(0.80f, 0.64f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 86, Height = 46, CenterY = 19f,
                Upper = V((12, 1.5f), (20, 3f), (32, 5f), (46, 7f), (58, 8f), (66, 8.5f), (72, 8f), (76, 6f), (80, 3.5f), (83, 1.5f)),
                Lower = V((12, 1.5f), (20, 2.5f), (32, 4f), (46, 5f), (58, 6f), (66, 6f), (72, 5f), (76, 4f), (80, 2.5f), (83, 1.5f)),
                Back = C(0.40f, 0.28f, 0.20f), Flank = C(0.58f, 0.42f, 0.30f), Belly = C(0.82f, 0.70f, 0.58f), FlankStart = 0.3f, BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 13, Span = 7f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 73, EyeYOffset = 8.5f, EyeRadius = 2, Iris = C(0.86f, 0.34f, 0.20f),
                GillX = 64, GillStrength = 0.4f, MouthXStart = 76, MouthXEnd = 84, MouthYOffset = 1f, MouthSlope = -0.6f, Seed = 2010,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 72, HeightRear = 5f, HeightFront = 8f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 38, HeightRear = 4f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 62, BaseYOffset = -2f, Length = 17, Width = 7f, Slope = 0.35f, Base = C(0.92f, 0.48f, 0.22f), Ray = C(0.16f, 0.08f, 0.06f), Edge = C(0.98f, 0.82f, 0.44f) });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.22f, y * 0.28f + 3f) > 0.6f ? Color.Lerp(c, C(0.22f, 0.14f, 0.10f), 0.5f) : c);
            fish.Details.Add(Spots(50, 18, 80, 0.0f, 0.8f, C(0.86f, 0.72f, 0.60f), null, 2101, 0.2f));
            fish.Overlays.Add((f, p) =>
            {
                BandFinsLike(f, p, 10, 74, 5, C(0.16f, 0.10f, 0.06f));
                // Les doigts libres sous la pectorale, posés au fond.
                int y0 = Mathf.RoundToInt(f.CenterY - f.LowerAt(62f));
                for (int i = 0; i < 2; i++)
                {
                    Line(p, new Vector2(62f - i * 3f, y0), new Vector2(60f - i * 3f, y0 - 6f), C(0.66f, 0.46f, 0.32f));
                }
            });
            return fish;
        }

        // ---------- Baie d'Ha Long ----------

        /// <summary>Poisson-lézard : allongé et rond, tête de lézard à grande bouche, beige semé de taches brunes le long du flanc, petite adipeuse, queue fourchue.</summary>
        private static DetailedFish Lizardfish()
        {
            var fin = C(0.72f, 0.64f, 0.48f);
            var ray = C(0.48f, 0.40f, 0.28f);
            var edge = C(0.88f, 0.84f, 0.70f);
            var fish = new DetailedFish
            {
                Width = 100, Height = 32, CenterY = 15f,
                Upper = V((14, 1.5f), (20, 2.5f), (34, 4.5f), (54, 5.5f), (72, 5.5f), (84, 5f), (92, 4f), (96, 2.5f), (98, 1f)),
                Lower = V((14, 1.5f), (20, 2.5f), (34, 4f), (54, 5f), (72, 5f), (84, 4.5f), (92, 3.5f), (96, 2.5f), (98, 1.2f)),
                Back = C(0.54f, 0.46f, 0.32f), Flank = C(0.74f, 0.66f, 0.50f), Belly = C(0.94f, 0.92f, 0.84f), FlankStart = 0.3f, BellyStart = 0.62f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 8f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 90, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.64f, 0.60f, 0.40f),
                GillX = 82, MouthXStart = 84, MouthXEnd = 98, MouthYOffset = -1f, MouthSlope = 0f, Seed = 2011,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 56, XFront = 66, HeightRear = 2f, HeightFront = 6f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 29, HeightRear = 1.5f, HeightFront = 1.5f, Base = fin, Ray = fin, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 34, HeightRear = 2f, HeightFront = 3f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 60, XFront = 66, HeightRear = 4f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 80, BaseYOffset = -1f, Length = 7, Width = 2f, Slope = 0.3f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => x > 18 && x < 84 && (x % 10) < 4 && Mathf.Abs(t - 0.42f) < 0.12f ? Color.Lerp(c, C(0.34f, 0.26f, 0.16f), 0.65f) : c);
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.35f && Mathf.PerlinNoise(x * 0.3f, y * 0.4f) > 0.64f ? Color.Lerp(c, C(0.40f, 0.32f, 0.20f), 0.4f) : c);
            return fish;
        }

        /// <summary>Poisson-vache à cornes : boîte jaune cuirassée de plaques, semée de points bleus, deux longues cornes sur le front et deux sous la queue, longue nageoire caudale arrondie, bouche en cul-de-poule.</summary>
        private static DetailedFish Cowfish()
        {
            var fin = C(0.92f, 0.82f, 0.36f);
            var ray = C(0.70f, 0.58f, 0.20f);
            var edge = C(0.98f, 0.94f, 0.66f);
            var fish = new DetailedFish
            {
                Width = 86, Height = 42, CenterY = 21f,
                Upper = V((24, 2f), (28, 6f), (34, 8f), (46, 9f), (56, 9f), (62, 8f), (66, 6f), (68, 4f), (70, 2f)),
                Lower = V((24, 2f), (28, 6f), (34, 8f), (46, 9f), (56, 9f), (62, 8f), (66, 6f), (68, 3.5f), (70, 1.5f)),
                Back = C(0.84f, 0.70f, 0.18f), Flank = C(0.94f, 0.82f, 0.26f), Belly = C(0.98f, 0.92f, 0.56f), FlankStart = 0.3f, BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 25, Span = 9f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 60, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.40f, 0.62f, 0.86f),
                GillX = 0, MouthXStart = 68, MouthXEnd = 70, MouthYOffset = -3f, Seed = 2012,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 36, HeightRear = 2f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 36, HeightRear = 2f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 54, BaseYOffset = -1f, Length = 5, Width = 2f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => ((x + (y / 4 % 2) * 3) % 6 == 0 || y % 4 == 0) ? Color.Lerp(c, C(0.60f, 0.48f, 0.10f), 0.3f) : c);
            fish.Details.Add(Spots(40, 26, 66, 0.05f, 0.9f, C(0.36f, 0.58f, 0.90f), null, 2121, 0.1f));
            fish.Overlays.Add((f, p) =>
            {
                Color horn = C(0.86f, 0.74f, 0.30f), hornLight = C(0.98f, 0.92f, 0.62f);
                float top = f.CenterY + f.UpperAt(64f);
                Line(p, new Vector2(64f, top - 1f), new Vector2(82f, top + 4f), horn);
                Line(p, new Vector2(64f, top), new Vector2(81f, top + 5f), hornLight);
                float bottom = f.CenterY - f.LowerAt(30f);
                Line(p, new Vector2(32f, bottom + 1f), new Vector2(16f, bottom - 4f), horn);
                Line(p, new Vector2(32f, bottom), new Vector2(17f, bottom - 5f), C(0.70f, 0.58f, 0.20f));
                // Les lèvres en cul-de-poule.
                PixelArt.Set(p, 71, Mathf.RoundToInt(f.CenterY - 3f), C(0.96f, 0.62f, 0.40f));
            });
            return fish;
        }

        /// <summary>Tarpon indo-pacifique : argenté, grosses écailles en miroir, bouche tournée vers le haut, dernier rayon de la dorsale en long filament, queue profondément fourchue.</summary>
        private static DetailedFish Tarpon()
        {
            var fin = C(0.62f, 0.68f, 0.70f);
            var ray = C(0.44f, 0.50f, 0.52f);
            var edge = C(0.86f, 0.90f, 0.92f);
            var fish = new DetailedFish
            {
                Width = 100, Height = 42, CenterY = 20f,
                Upper = V((14, 1.5f), (20, 3f), (34, 7f), (52, 9f), (68, 9.5f), (80, 8.5f), (88, 6.5f), (94, 4f), (97, 2f)),
                Lower = V((14, 1.5f), (20, 3f), (34, 6.5f), (52, 8.5f), (68, 9f), (80, 8f), (88, 6f), (94, 4f), (97, 2.5f)),
                Back = C(0.36f, 0.46f, 0.50f), Flank = C(0.80f, 0.84f, 0.86f), Belly = C(0.95f, 0.96f, 0.96f), FlankStart = 0.25f, BellyStart = 0.6f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 12f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 88, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.80f, 0.78f, 0.60f),
                GillX = 80, GillStrength = 0.4f, MouthXStart = 90, MouthXEnd = 98, MouthYOffset = -1f, MouthSlope = -0.35f, Seed = 2013,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 50, XFront = 60, HeightRear = 3f, HeightFront = 7f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 42, HeightRear = 2f, HeightFront = 5f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 56, XFront = 60, HeightRear = 4f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 80, BaseYOffset = -4f, Length = 8, Width = 2f, Slope = 0.4f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                bool edgeLine = (x + (y / 4 % 2) * 3) % 6 == 0 && y % 2 == 0;
                return edgeLine ? Color.Lerp(c, C(0.40f, 0.48f, 0.52f), 0.35f) : (x + y) % 6 == 1 ? Color.Lerp(c, Color.white, 0.25f) : c;
            });
            fish.Overlays.Add((f, p) =>
            {
                float top = f.CenterY + f.UpperAt(50f) + 3f;
                Line(p, new Vector2(50f, top), new Vector2(40f, top + 3f), C(0.70f, 0.76f, 0.78f));
                Line(p, new Vector2(40f, top + 3f), new Vector2(32f, top + 2f), C(0.70f, 0.76f, 0.78f));
            });
            return fish;
        }

        // ---------- Banquise ----------

        /// <summary>Petite lompe épineuse : petite boule vert olive hérissée de cônes clairs, ventouse sous le ventre, petites nageoires rondes.</summary>
        private static DetailedFish SpinyLumpsucker()
        {
            var fin = C(0.54f, 0.60f, 0.34f);
            var ray = C(0.36f, 0.40f, 0.20f);
            var edge = C(0.74f, 0.80f, 0.54f);
            var fish = new DetailedFish
            {
                Width = 56, Height = 46, CenterY = 22f,
                Upper = V((10, 2f), (14, 7f), (20, 13f), (28, 16f), (36, 16f), (42, 14f), (46, 10f), (49, 5f), (51, 2f)),
                Lower = V((10, 2f), (14, 6f), (20, 12f), (28, 15f), (36, 15f), (42, 13f), (46, 9f), (49, 5f), (51, 2f)),
                Back = C(0.36f, 0.44f, 0.22f), Flank = C(0.50f, 0.58f, 0.32f), Belly = C(0.78f, 0.80f, 0.56f), FlankStart = 0.3f, BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 3, XBase = 11, Span = 5f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 43, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.80f, 0.70f, 0.30f),
                GillX = 0, MouthXStart = 48, MouthXEnd = 51, MouthYOffset = -1f, Seed = 2014,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 14, XFront = 20, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 36, BaseYOffset = -3f, Length = 7, Width = 3f, Slope = 0.3f, Base = fin, Ray = ray, Edge = edge });
            fish.Details.Add((f, p) =>
            {
                // Les cônes : une bosse claire éclairée sur une ombre, en rangées décalées.
                for (int y = 4; y < f.Height - 2; y += 5)
                {
                    for (int x = 12 + (y / 5 % 2) * 2; x < 48; x += 5)
                    {
                        if (!f.InBody(x, y) || !f.InBody(x, y - 1)) continue;
                        if (Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) < 4f) continue;
                        p[x, y] = C(0.86f, 0.88f, 0.66f);
                        p[x, y - 1] = C(0.24f, 0.30f, 0.14f);
                    }
                }
            });
            fish.Overlays.Add((f, p) =>
            {
                // Pointes des cônes qui dépassent du contour, sur le dos.
                for (int x = 14; x < 48; x += 4)
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1;
                    PixelArt.Set(p, x, y, C(0.62f, 0.68f, 0.42f));
                }

                // La ventouse sous le ventre.
                int by = Mathf.RoundToInt(f.CenterY - f.LowerAt(32f));
                for (int x = 28; x <= 36; x++) PixelArt.Set(p, x, by - 1, x == 28 || x == 36 ? C(0.60f, 0.62f, 0.44f) : C(0.86f, 0.84f, 0.66f));
            });
            return fish;
        }

        /// <summary>Taimen : grand saumon allongé à la tête large, dos brun, flancs cuivrés semés de petites croix noires, nageoires du bas et queue rouges.</summary>
        private static DetailedFish Taimen()
        {
            var red = C(0.72f, 0.28f, 0.20f);
            var redRay = C(0.50f, 0.16f, 0.12f);
            var redEdge = C(0.88f, 0.48f, 0.34f);
            var fin = C(0.42f, 0.36f, 0.28f);
            var fish = new DetailedFish
            {
                Width = 120, Height = 40, CenterY = 18f,
                Upper = V((14, 2f), (22, 3.5f), (38, 7f), (58, 9.5f), (76, 10f), (92, 8.5f), (104, 6f), (112, 3.5f), (116, 1.5f)),
                Lower = V((14, 2f), (22, 3.5f), (38, 6.5f), (58, 8.5f), (76, 9f), (92, 8f), (104, 6f), (112, 4f), (116, 2f)),
                Back = C(0.32f, 0.28f, 0.22f), Flank = C(0.66f, 0.50f, 0.38f), Belly = C(0.90f, 0.84f, 0.76f), FlankStart = 0.3f, BellyStart = 0.68f,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 15, Span = 10f, Base = red, Ray = redRay, Edge = redEdge },
                EyeX = 106, EyeYOffset = 2f, EyeRadius = 1, Iris = C(0.78f, 0.62f, 0.32f),
                GillX = 98, GillStrength = 0.4f, MouthXStart = 104, MouthXEnd = 117, MouthYOffset = -1.5f, Seed = 2015,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 66, XFront = 80, HeightRear = 2f, HeightFront = 6f, Base = fin, Ray = C(0.26f, 0.22f, 0.16f), Edge = C(0.60f, 0.52f, 0.40f) });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 28, XFront = 31, HeightRear = 2.5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = red, Ray = red, Edge = redEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 32, XFront = 42, HeightRear = 2f, HeightFront = 5f, Base = red, Ray = redRay, Edge = redEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 56, XFront = 62, HeightRear = 4f, HeightFront = 2f, Base = red, Ray = redRay, Edge = redEdge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 96, BaseYOffset = -4f, Length = 9, Width = 2.5f, Slope = 0.4f, Base = red, Ray = redRay, Edge = redEdge });
            fish.Details.Add((f, p) =>
            {
                // Petites croix noires sur le dos et les flancs.
                var random = new System.Random(2151);
                for (int i = 0; i < 260; i++)
                {
                    int x = random.Next(22, 110), y = random.Next(1, f.Height - 1);
                    if (!f.InBody(x, y) || f.BodyT(x, y) > 0.55f || (x + y) % 3 != 0) continue;
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) < 3f) continue;
                    Color dark = C(0.12f, 0.10f, 0.08f);
                    p[x, y] = dark;
                    if (f.InBody(x + 1, y + 1)) p[x + 1, y + 1] = dark;
                    if (f.InBody(x - 1, y + 1)) p[x - 1, y + 1] = dark;
                }
            });
            return fish;
        }

        // ---------- Côte des Squelettes ----------

        /// <summary>Saint-Pierre : très haut et plat, olive doré, grosse tache noire cerclée de jaune au milieu du flanc, longues épines dorsales à filaments, bouche oblique en tube.</summary>
        private static DetailedFish JohnDory()
        {
            var fin = C(0.60f, 0.56f, 0.40f);
            var ray = C(0.36f, 0.32f, 0.22f);
            var edge = C(0.80f, 0.76f, 0.58f);
            var fish = new DetailedFish
            {
                Width = 80, Height = 66, CenterY = 30f,
                Upper = V((12, 2f), (18, 8f), (28, 15f), (40, 19f), (52, 19f), (60, 16f), (66, 12f), (70, 8f), (72, 4f), (73, 2f)),
                Lower = V((12, 2f), (18, 7f), (28, 13f), (40, 17f), (52, 17f), (60, 15f), (66, 11f), (70, 7f), (72, 4f), (73, 2f)),
                Back = C(0.52f, 0.48f, 0.32f), Flank = C(0.72f, 0.66f, 0.48f), Belly = C(0.86f, 0.82f, 0.68f), FlankStart = 0.3f, BellyStart = 0.72f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 3, XBase = 13, Span = 8f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 62, EyeYOffset = 6f, EyeRadius = 2, Iris = C(0.86f, 0.74f, 0.36f),
                GillX = 56, GillStrength = 0.35f, MouthXStart = 65, MouthXEnd = 74, MouthYOffset = -3f, MouthSlope = -0.5f, Seed = 2016,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 44, XFront = 62, HeightRear = 9f, HeightFront = 15f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 16, XFront = 42, HeightRear = 5f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 16, XFront = 40, HeightRear = 5f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 54, XFront = 58, HeightRear = 12f, HeightFront = 3f, Base = C(0.30f, 0.28f, 0.22f), Ray = C(0.18f, 0.16f, 0.12f), Edge = C(0.40f, 0.38f, 0.30f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 54, BaseYOffset = -1f, Length = 8, Width = 2.5f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.12f, y * 0.12f) > 0.6f ? Color.Lerp(c, C(0.84f, 0.80f, 0.60f), 0.25f) : c);
            fish.Details.Add((f, p) =>
            {
                float cx = 42f, cy = f.CenterY + 1f;
                for (int x = 32; x <= 52; x++)
                {
                    for (int y = Mathf.RoundToInt(cy - 8f); y <= Mathf.RoundToInt(cy + 8f); y++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                        if (!f.InBody(x, y)) continue;
                        if (d <= 4.6f) p[x, y] = C(0.08f, 0.07f, 0.06f);
                        else if (d <= 6f) p[x, y] = C(0.96f, 0.88f, 0.54f);
                    }
                }
            });
            fish.Overlays.Add((f, p) =>
            {
                // Les filaments au bout des épines de la dorsale, qui flottent vers l'arrière.
                for (int x = 46; x <= 60; x += 3)
                {
                    float top = f.CenterY + f.UpperAt(x) + Mathf.Lerp(9f, 15f, (x - 44f) / 18f);
                    Line(p, new Vector2(x, top), new Vector2(x - 6f, top + 5f), C(0.50f, 0.46f, 0.32f));
                }
            });
            return fish;
        }

        /// <summary>Espadon : long, brun violacé dessus et argent dessous, sans écailles ni pelviennes, haute dorsale en faux, grosse carène, grande queue en croissant, épée longue et plate, gros œil bleu.</summary>
        private static DetailedFish Swordfish()
        {
            var fin = C(0.20f, 0.16f, 0.24f);
            var fish = new DetailedFish
            {
                Width = 138, Height = 50, CenterY = 20f,
                Upper = V((16, 1.5f), (24, 3.5f), (40, 7.5f), (58, 9.5f), (76, 9.5f), (90, 8f), (100, 6f), (106, 3.5f), (109, 1.6f)),
                Lower = V((16, 1.5f), (24, 3f), (40, 6.5f), (58, 8.5f), (76, 8.5f), (90, 7.5f), (100, 5.5f), (106, 3.5f), (109, 1.6f)),
                Back = C(0.20f, 0.16f, 0.24f), Flank = C(0.40f, 0.36f, 0.42f), Belly = C(0.80f, 0.78f, 0.78f), FlankStart = 0.3f, BellyStart = 0.6f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 17, Span = 20f, Base = fin, Ray = C(0.14f, 0.10f, 0.16f), Edge = C(0.32f, 0.28f, 0.36f) },
                EyeX = 101, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.34f, 0.46f, 0.70f),
                GillX = 94, MouthXStart = 104, MouthXEnd = 109, MouthYOffset = -1.5f, Seed = 2017,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 80, XFront = 96, HeightRear = 2f, HeightFront = 17f, Shape = FinShape.Falcate, Base = fin, Ray = C(0.14f, 0.10f, 0.16f), Edge = C(0.34f, 0.30f, 0.38f) });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 25, HeightRear = 2f, HeightFront = 3f, Base = fin, Ray = fin, Edge = C(0.34f, 0.30f, 0.38f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 72, XFront = 82, HeightRear = 2f, HeightFront = 7f, Shape = FinShape.Falcate, Base = fin, Ray = C(0.14f, 0.10f, 0.16f), Edge = C(0.34f, 0.30f, 0.38f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 25, HeightRear = 2f, HeightFront = 2f, Base = fin, Ray = fin, Edge = C(0.34f, 0.30f, 0.38f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 94, BaseYOffset = -4f, Length = 14, Width = 2f, Slope = 0.6f, Base = fin, Ray = C(0.14f, 0.10f, 0.16f), Edge = C(0.34f, 0.30f, 0.38f) });
            fish.Overlays.Add((f, p) =>
            {
                // La carène sur le côté du pédoncule.
                for (int x = 17; x <= 26; x++) PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY), C(0.12f, 0.10f, 0.14f));
                // L'épée : large et plate, plus claire au-dessus, qui s'affine jusqu'à la pointe.
                float y = f.CenterY + 1f;
                for (int x = 106; x < f.Width; x++)
                {
                    float k = (x - 106f) / (f.Width - 106f);
                    int half = k < 0.7f ? 1 : 0;
                    for (int dy = -half; dy <= half; dy++)
                    {
                        Color c = dy > 0 ? C(0.48f, 0.44f, 0.50f) : dy < 0 ? C(0.16f, 0.14f, 0.18f) : C(0.30f, 0.28f, 0.34f);
                        PixelArt.Set(p, x, Mathf.RoundToInt(y) + dy, c);
                    }
                }
            });
            return fish;
        }

        // ---------- Fjords de Norvège ----------

        /// <summary>Grondin rouge : rouge vif, grosse tête osseuse à front raide, ligne latérale en petites plaques, grande pectorale rosée et trois doigts libres pour marcher au fond.</summary>
        private static DetailedFish Gurnard()
        {
            var fin = C(0.86f, 0.46f, 0.40f);
            var ray = C(0.62f, 0.24f, 0.20f);
            var edge = C(0.96f, 0.72f, 0.64f);
            var fish = new DetailedFish
            {
                Width = 96, Height = 42, CenterY = 19f,
                Upper = V((14, 1.5f), (20, 3f), (34, 6f), (50, 8f), (64, 9f), (74, 9.5f), (82, 8.5f), (88, 6f), (92, 3f), (94, 1f)),
                Lower = V((14, 1.5f), (20, 2.5f), (34, 4.5f), (50, 6f), (64, 6.5f), (74, 7f), (82, 6.5f), (88, 5f), (92, 3f), (94, 1.5f)),
                Back = C(0.70f, 0.22f, 0.18f), Flank = C(0.86f, 0.40f, 0.32f), Belly = C(0.96f, 0.86f, 0.80f), FlankStart = 0.3f, BellyStart = 0.68f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 15, Span = 8f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 83, EyeYOffset = 4.5f, EyeRadius = 2, Iris = C(0.90f, 0.70f, 0.36f),
                GillX = 76, GillStrength = 0.4f, MouthXStart = 88, MouthXEnd = 94, MouthYOffset = -2.5f, Seed = 2018,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 64, XFront = 78, HeightRear = 3f, HeightFront = 7f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 60, HeightRear = 3f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 58, HeightRear = 3f, HeightFront = 3f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 72, BaseYOffset = -2f, Length = 17, Width = 6f, Slope = 0.2f, Base = C(0.94f, 0.58f, 0.52f), Ray = C(0.70f, 0.30f, 0.26f), Edge = C(0.40f, 0.56f, 0.80f) });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.Abs(t - 0.3f) < 0.04f && x > 18 && x < 78 ? (x % 2 == 0 ? C(0.98f, 0.82f, 0.74f) : Color.Lerp(c, C(0.40f, 0.10f, 0.08f), 0.4f)) : c);
            fish.BodyPatterns.Add((x, y, t, c) => x > 78 && Mathf.PerlinNoise(x * 0.4f, y * 0.4f) > 0.6f ? Color.Lerp(c, C(0.50f, 0.12f, 0.10f), 0.4f) : c);
            fish.Overlays.Add((f, p) =>
            {
                int y0 = Mathf.RoundToInt(f.CenterY - f.LowerAt(74f));
                for (int i = 0; i < 3; i++) Line(p, new Vector2(76f - i * 2f, y0), new Vector2(78f - i * 2f, y0 - 6f), C(0.92f, 0.58f, 0.50f));
            });
            return fish;
        }

        /// <summary>Vieille commune : trapue, grosses lèvres claires, robe vert sombre semée d'un réseau de taches pâles, longue dorsale, queue arrondie.</summary>
        private static DetailedFish Wrasse()
        {
            var fin = C(0.36f, 0.48f, 0.30f);
            var ray = C(0.20f, 0.30f, 0.16f);
            var edge = C(0.70f, 0.74f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 94, Height = 42, CenterY = 20f,
                Upper = V((14, 2f), (20, 4f), (32, 8f), (48, 10f), (62, 10.5f), (74, 9.5f), (82, 7.5f), (88, 4.5f), (91, 2f)),
                Lower = V((14, 2f), (20, 3.5f), (32, 7f), (48, 9f), (62, 9.5f), (74, 9f), (82, 7f), (88, 4.5f), (91, 2.5f)),
                Back = C(0.20f, 0.34f, 0.22f), Flank = C(0.38f, 0.52f, 0.30f), Belly = C(0.72f, 0.70f, 0.46f), FlankStart = 0.3f, BellyStart = 0.72f,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 15, Span = 9f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 82, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.90f, 0.52f, 0.20f),
                GillX = 74, GillStrength = 0.35f, MouthXStart = 86, MouthXEnd = 92, MouthYOffset = -2f, Seed = 2019,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 46, XFront = 76, HeightRear = 4f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 46, HeightRear = 5f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 38, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 72, BaseYOffset = -2f, Length = 9, Width = 3.5f, Slope = 0.3f, Base = fin, Ray = ray, Edge = edge });
            fish.Details.Add(Spots(140, 18, 84, 0.0f, 0.85f, C(0.86f, 0.82f, 0.56f), null, 2191, 0.3f));
            fish.Overlays.Add((f, p) =>
            {
                FinDots(f, p, 14, 78, 4, C(0.86f, 0.82f, 0.56f));
                // Les grosses lèvres.
                int y = Mathf.RoundToInt(f.CenterY - 2f);
                for (int x = 87; x <= 92; x++)
                {
                    PixelArt.Set(p, x, y + 1, C(0.90f, 0.78f, 0.64f));
                    PixelArt.Set(p, x, y - 1, C(0.84f, 0.70f, 0.56f));
                }
            });
            return fish;
        }

        // ---------- Fleuve Amazone ----------

        /// <summary>Poisson-couteau fantôme noir : noir de jais en forme de lame, sans dorsale, longue anale ondulée sous le ventre, tache blanche sur le museau, deux anneaux blancs sur la queue.</summary>
        private static DetailedFish Knifefish()
        {
            var fin = C(0.12f, 0.12f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 110, Height = 32, CenterY = 19f,
                Upper = V((6, 0.8f), (14, 1.4f), (30, 3f), (50, 5f), (70, 6.5f), (86, 7f), (96, 6f), (102, 4f), (106, 2f), (108, 0.8f)),
                Lower = V((6, 0.8f), (14, 1.5f), (30, 4f), (50, 6.5f), (70, 8f), (86, 8f), (96, 6.5f), (102, 4.5f), (106, 2.5f), (108, 1f)),
                Back = C(0.06f, 0.06f, 0.08f), Flank = C(0.12f, 0.12f, 0.14f), Belly = C(0.16f, 0.16f, 0.18f), FlankStart = 0.3f, BellyStart = 0.7f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 7, Span = 3f, Base = fin, Ray = fin, Edge = C(0.24f, 0.24f, 0.26f) },
                EyeX = 101, EyeYOffset = 1.5f, EyeRadius = 1, Iris = C(0.50f, 0.50f, 0.54f),
                GillX = 94, GillStrength = 0.2f, MouthXStart = 104, MouthXEnd = 108, MouthYOffset = -1f, Seed = 2020,
                OutlineColor = C(0.02f, 0.02f, 0.03f),
            };
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 12, XFront = 90, HeightRear = 2f, HeightFront = 5f, Base = fin, Ray = C(0.20f, 0.20f, 0.22f), Edge = C(0.28f, 0.28f, 0.30f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 98 && t < 0.45f) return C(0.94f, 0.94f, 0.92f);
                if ((x >= 10 && x <= 12) || (x >= 18 && x <= 20)) return C(0.90f, 0.90f, 0.88f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Bord de l'anale qui ondule.
                for (int x = 12; x <= 90; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY - f.LowerAt(x) - Mathf.Lerp(2f, 5f, (x - 12f) / 78f) + Mathf.Sin(x * 0.4f) * 0.8f);
                    PixelArt.Set(p, x, y, C(0.30f, 0.30f, 0.34f));
                }
            });
            return fish;
        }

        /// <summary>Quatre-yeux : allongé, dos plat, gris olive rayé de fines lignes sombres, gros yeux en bulle sur le dessus de la tête, chacun coupé en deux par une bande de peau.</summary>
        private static DetailedFish FourEyes()
        {
            var fin = C(0.60f, 0.60f, 0.46f);
            var ray = C(0.40f, 0.40f, 0.30f);
            var edge = C(0.82f, 0.82f, 0.70f);
            var fish = new DetailedFish
            {
                Width = 92, Height = 36, CenterY = 15f,
                Upper = V((14, 1.5f), (20, 2.5f), (34, 4f), (50, 5f), (66, 5.5f), (72, 6f), (76, 8.5f), (82, 8.5f), (85, 5f), (88, 2f), (89, 1f)),
                Lower = V((14, 1.5f), (20, 2.5f), (34, 4.5f), (50, 6.5f), (66, 7f), (76, 6f), (82, 5f), (86, 3.5f), (89, 2f)),
                Back = C(0.48f, 0.48f, 0.36f), Flank = C(0.70f, 0.70f, 0.58f), Belly = C(0.92f, 0.90f, 0.82f), FlankStart = 0.3f, BellyStart = 0.65f,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 15, Span = 6f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 79, EyeYOffset = 5f, EyeRadius = 0, Iris = C(0.04f, 0.04f, 0.05f),
                GillX = 72, GillStrength = 0.3f, MouthXStart = 85, MouthXEnd = 89, MouthYOffset = 0f, Seed = 2021,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 32, HeightRear = 2f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 34, XFront = 46, HeightRear = 3f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 70, BaseYOffset = -2f, Length = 7, Width = 2.5f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add(Lines(new[] { 0.3f, 0.45f, 0.6f }, C(0.30f, 0.30f, 0.22f), 0.55f, 16, 74));
            fish.Overlays.Add((f, p) =>
            {
                // L'œil en bulle : moitié du haut pour l'air, moitié du bas pour l'eau, coupées par une bande de peau.
                float cx = f.EyeX, cy = f.CenterY + f.EyeYOffset;
                for (int x = Mathf.RoundToInt(cx - 3f); x <= Mathf.RoundToInt(cx + 3f); x++)
                {
                    for (int y = Mathf.RoundToInt(cy - 3f); y <= Mathf.RoundToInt(cy + 3f); y++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                        if (d > 3.2f) continue;
                        Color c = d > 2.3f ? C(0.30f, 0.30f, 0.22f) : Mathf.RoundToInt(y - cy) == 0 ? C(0.70f, 0.70f, 0.58f) : y > cy ? C(0.70f, 0.66f, 0.40f) : C(0.56f, 0.52f, 0.30f);
                        PixelArt.Set(p, x, y, c);
                    }
                }

                PixelArt.Set(p, Mathf.RoundToInt(cx) + 1, Mathf.RoundToInt(cy) - 1, C(0.04f, 0.04f, 0.05f));
                PixelArt.Set(p, Mathf.RoundToInt(cx) - 1, Mathf.RoundToInt(cy) + 2, C(0.96f, 0.96f, 0.92f));
            });
            return fish;
        }

        /// <summary>Piraiba : énorme poisson-chat au corps puissant, dos gris ardoise, ventre blanc, tête large et plate, très longs barbillons, queue fourchue au lobe du haut prolongé d'un filament.</summary>
        private static DetailedFish Piraiba()
        {
            var fin = C(0.34f, 0.36f, 0.40f);
            var ray = C(0.22f, 0.24f, 0.26f);
            var edge = C(0.56f, 0.58f, 0.62f);
            var fish = new DetailedFish
            {
                Width = 126, Height = 46, CenterY = 22f,
                Upper = V((14, 2f), (22, 3.5f), (40, 7f), (60, 9f), (80, 9.5f), (96, 8.5f), (108, 6f), (116, 3.5f), (120, 1.5f)),
                Lower = V((14, 2f), (22, 3.5f), (40, 6.5f), (60, 8.5f), (80, 9f), (96, 8.5f), (108, 7f), (116, 5f), (120, 3f)),
                Back = C(0.28f, 0.30f, 0.34f), Flank = C(0.46f, 0.48f, 0.52f), Belly = C(0.92f, 0.92f, 0.90f), FlankStart = 0.3f, BellyStart = 0.55f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 13f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 111, EyeYOffset = 3f, EyeRadius = 1, Iris = C(0.66f, 0.64f, 0.50f),
                GillX = 100, GillStrength = 0.3f, MouthXStart = 108, MouthXEnd = 121, MouthYOffset = -2f, Seed = 2022,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 80, XFront = 90, HeightRear = 2f, HeightFront = 8f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 34, XFront = 52, HeightRear = 2.5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = fin, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 42, HeightRear = 3f, HeightFront = 5f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 64, XFront = 70, HeightRear = 4f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 98, BaseYOffset = -4f, Length = 12, Width = 2.5f, Slope = 0.4f, Base = fin, Ray = ray, Edge = edge });
            fish.Overlays.Add((f, p) =>
            {
                // Le filament du lobe du haut de la queue.
                Line(p, new Vector2(3f, f.CenterY + 12f), new Vector2(0f, f.CenterY + 16f), C(0.30f, 0.32f, 0.36f));
                // Les barbillons : deux très longs depuis la lèvre du haut, deux courts sous le menton.
                Color barbel = C(0.20f, 0.22f, 0.24f);
                Vector2 a = new Vector2(119f, f.CenterY - 1f);
                Line(p, a, new Vector2(108f, f.CenterY - 9f), barbel);
                Line(p, new Vector2(108f, f.CenterY - 9f), new Vector2(84f, f.CenterY - 17f), barbel);
                Line(p, new Vector2(118f, f.CenterY - 2f), new Vector2(104f, f.CenterY - 13f), C(0.30f, 0.32f, 0.34f));
                Line(p, new Vector2(104f, f.CenterY - 13f), new Vector2(92f, f.CenterY - 20f), C(0.30f, 0.32f, 0.34f));
                Line(p, new Vector2(114f, f.CenterY - 5f), new Vector2(110f, f.CenterY - 10f), C(0.80f, 0.80f, 0.78f));
                Line(p, new Vector2(112f, f.CenterY - 5f), new Vector2(107f, f.CenterY - 9f), C(0.80f, 0.80f, 0.78f));
            });
            return fish;
        }

        // ---------- Lac d'Annecy ----------

        /// <summary>Bouvière (mâle au printemps) : petite et haute, argent rosé à reflets violets, bande bleu-vert brillante sur l'arrière du flanc, nageoires du bas et œil rouges.</summary>
        private static DetailedFish Bitterling()
        {
            var fin = C(0.80f, 0.50f, 0.50f);
            var ray = C(0.58f, 0.30f, 0.32f);
            var edge = C(0.94f, 0.40f, 0.34f);
            var fish = new DetailedFish
            {
                Width = 60, Height = 34, CenterY = 16f,
                Upper = V((10, 1.5f), (14, 3.5f), (22, 7f), (32, 9f), (40, 9f), (46, 7.5f), (51, 5f), (54, 2.5f), (55, 1f)),
                Lower = V((10, 1.5f), (14, 3f), (22, 6f), (32, 8f), (40, 8f), (46, 6.5f), (51, 4.5f), (54, 2.5f), (55, 1f)),
                Back = C(0.42f, 0.44f, 0.52f), Flank = C(0.76f, 0.68f, 0.80f), Belly = C(0.96f, 0.80f, 0.78f), FlankStart = 0.3f, BellyStart = 0.68f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 11, Span = 7f, Base = C(0.70f, 0.66f, 0.70f), Ray = C(0.50f, 0.46f, 0.52f), Edge = C(0.86f, 0.82f, 0.86f) },
                EyeX = 47, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.90f, 0.22f, 0.20f),
                GillX = 41, GillStrength = 0.3f, MouthXStart = 52, MouthXEnd = 55, MouthYOffset = 0f, Seed = 2023,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 36, HeightRear = 3f, HeightFront = 5f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 30, HeightRear = 3f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 34, XFront = 38, HeightRear = 3f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 40, BaseYOffset = -3f, Length = 5, Width = 2f, Slope = 0.3f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add(Lines(new[] { 0.5f }, C(0.26f, 0.80f, 0.74f), 0.85f, 11, 34));
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.55f && t < 0.8f && x > 18 && x < 42 ? Color.Lerp(c, C(0.88f, 0.42f, 0.46f), 0.35f) : c);
            return fish;
        }

        /// <summary>Perche-soleil : haute et ronde, dos vert olive, flancs semés de taches orange, ventre orange vif, lignes bleues ondulées sur la joue, tache noire à bord rouge au coin de l'ouïe.</summary>
        private static DetailedFish Pumpkinseed()
        {
            var fin = C(0.56f, 0.58f, 0.40f);
            var ray = C(0.36f, 0.38f, 0.24f);
            var edge = C(0.80f, 0.80f, 0.60f);
            var fish = new DetailedFish
            {
                Width = 64, Height = 46, CenterY = 22f,
                Upper = V((10, 1.5f), (14, 4f), (22, 9f), (32, 12f), (42, 12f), (50, 10f), (55, 7f), (58, 4f), (60, 1.5f)),
                Lower = V((10, 1.5f), (14, 4f), (22, 8.5f), (32, 11f), (42, 11f), (50, 9f), (55, 6f), (58, 3f), (60, 1.5f)),
                Back = C(0.34f, 0.44f, 0.28f), Flank = C(0.54f, 0.62f, 0.42f), Belly = C(0.96f, 0.60f, 0.20f), FlankStart = 0.3f, BellyStart = 0.62f,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 11, Span = 7f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 53, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.86f, 0.28f, 0.18f),
                GillX = 46, GillStrength = 0.3f, MouthXStart = 56, MouthXEnd = 60, MouthYOffset = -1f, Seed = 2024,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 32, XFront = 46, HeightRear = 5f, HeightFront = 5f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 16, XFront = 32, HeightRear = 5f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 16, XFront = 28, HeightRear = 5f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 44, BaseYOffset = -2f, Length = 8, Width = 3f, Slope = 0.2f, Base = C(0.80f, 0.72f, 0.46f), Ray = ray, Edge = edge });
            fish.Details.Add(Spots(60, 14, 46, 0.1f, 0.7f, C(0.96f, 0.56f, 0.18f), null, 2241, 0.5f));
            fish.BodyPatterns.Add((x, y, t, c) => x > 47 && t > 0.3f && Mathf.Sin(y * 0.9f + x * 0.4f) > 0.8f ? C(0.30f, 0.62f, 0.90f) : c);
            fish.Details.Add((f, p) =>
            {
                // La tache de l'ouïe : noire, bordée de rouge au bout.
                int cy = Mathf.RoundToInt(f.CenterY + 2f);
                for (int x = 45; x <= 48; x++)
                {
                    for (int y = cy - 1; y <= cy + 1; y++) if (f.InBody(x, y)) p[x, y] = C(0.08f, 0.06f, 0.06f);
                }

                for (int y = cy - 1; y <= cy + 1; y++) if (f.InBody(44, y)) p[44, y] = C(0.90f, 0.20f, 0.18f);
            });
            return fish;
        }

        /// <summary>Sandre : allongé, gris-vert barré de bandes sombres, deux dorsales séparées tachetées de noir, grands yeux vitreux, crocs à l'avant de la gueule.</summary>
        private static DetailedFish Zander()
        {
            var fin = C(0.62f, 0.64f, 0.56f);
            var ray = C(0.40f, 0.42f, 0.36f);
            var edge = C(0.82f, 0.84f, 0.76f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 38, CenterY = 17f,
                Upper = V((14, 1.5f), (20, 3f), (34, 6f), (52, 8f), (70, 8.5f), (86, 7.5f), (96, 5.5f), (102, 3.5f), (106, 1.5f)),
                Lower = V((14, 1.5f), (20, 3f), (34, 5.5f), (52, 7f), (70, 7.5f), (86, 7f), (96, 5.5f), (102, 3.5f), (106, 2f)),
                Back = C(0.32f, 0.36f, 0.28f), Flank = C(0.58f, 0.62f, 0.52f), Belly = C(0.90f, 0.90f, 0.86f), FlankStart = 0.3f, BellyStart = 0.65f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 10f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 97, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.86f, 0.86f, 0.78f),
                GillX = 88, GillStrength = 0.35f, MouthXStart = 96, MouthXEnd = 106, MouthYOffset = -1.5f, Seed = 2025,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 62, XFront = 86, HeightRear = 4f, HeightFront = 7f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 32, XFront = 58, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 44, HeightRear = 3f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 74, XFront = 80, HeightRear = 4f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = -2f, Length = 8, Width = 2.5f, Slope = 0.3f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add(VerticalBars(new[] { 36, 46, 56, 66, 76, 86 }, 3, C(0.22f, 0.26f, 0.20f), 0.6f, 0.1f));
            fish.Overlays.Add((f, p) =>
            {
                FinDots(f, p, 30, 88, 3, C(0.14f, 0.16f, 0.12f), true, false);
                // Les crocs à l'avant de la gueule.
                int y = Mathf.RoundToInt(f.CenterY - 1.5f);
                PixelArt.Set(p, 103, y - 1, C(0.96f, 0.94f, 0.90f));
                PixelArt.Set(p, 100, y - 1, C(0.96f, 0.94f, 0.90f));
            });
            return fish;
        }
    }
}
