using UnityEngine;
using static FishAndChill.Editor.DetailedFish;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Poissons de la banquise (style détaillé de <see cref="DetailedFish"/>, profil tête à droite, d'après les vraies
    /// espèces) : morue polaire, capelan, chaboisseau, cisco arctique, ombre arctique et sa dorsale en voile, omble arctique
    /// au ventre rouge, navaga, loup tacheté, touladi, inconnu, flétan du Groenland, esturgeon de Sibérie et requin dormeur.
    /// </summary>
    public static class ArcticFishArt
    {
        private static Color C(float r, float g, float b) => new Color(r, g, b);

        private static Vector2[] V(params (int x, float h)[] points)
        {
            var result = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++) result[i] = new Vector2(points[i].x, points[i].h);
            return result;
        }

        private static Color Darker(Color c, float k) => C(c.r * k, c.g * k, c.b * k);
        private static Color Lighter(Color c, float k) => C(Mathf.Min(1f, c.r * k), Mathf.Min(1f, c.g * k), Mathf.Min(1f, c.b * k));

        private static Fin F(FinSide side, int rear, int front, float hRear, float hFront, Color fin, FinShape shape = FinShape.Rounded, bool spiny = false)
            => new Fin { Side = side, XRear = rear, XFront = front, HeightRear = hRear, HeightFront = hFront, Shape = shape, Base = fin, Ray = Darker(fin, 0.7f), Edge = Lighter(fin, 1.35f), Spiny = spiny };

        private static Pectoral P(int x, float dy, int length, float width, float slope, Color fin)
            => new Pectoral { BaseX = x, BaseYOffset = dy, Length = length, Width = width, Slope = slope, Base = fin, Ray = Darker(fin, 0.7f), Edge = Lighter(fin, 1.3f) };

        private static Tail T(TailShape shape, int tip, int baseX, float span, Color fin)
            => new Tail { Shape = shape, XTip = tip, XBase = baseX, Span = span, Base = fin, Ray = Darker(fin, 0.7f), Edge = Lighter(fin, 1.3f) };

        /// <summary>Points ronds semés sur le corps (hors ventre).</summary>
        private static System.Action<DetailedFish, Color[,]> Dots(int seed, int count, int xMin, int xMax, float tMax, Color color, int size = 1)
        {
            return (f, p) =>
            {
                var rng = new System.Random(seed);
                for (int i = 0; i < count; i++)
                {
                    int x = rng.Next(xMin, xMax);
                    float top = f.CenterY + f.UpperAt(x), bottom = f.CenterY - f.LowerAt(x);
                    int y = Mathf.RoundToInt(Mathf.Lerp(top, bottom, (float)rng.NextDouble() * tMax));
                    for (int dx = 0; dx < size; dx++)
                    {
                        for (int dy = 0; dy < size; dy++)
                        {
                            if (f.InBody(x + dx, y - dy)) p[x + dx, y - dy] = color;
                        }
                    }
                }
            };
        }

        /// <summary>Petit barbillon sous le menton.</summary>
        private static System.Action<DetailedFish, Color[,]> Barbel(int x, Color color, int length = 3)
        {
            return (f, p) =>
            {
                int y = Mathf.RoundToInt(f.CenterY - f.LowerAt(x));
                for (int k = 1; k <= length; k++) PixelArt.Set(p, x - k / 2, y - k, color);
            };
        }

        public static bool TryGet(string speciesId, out DetailedFish fish)
        {
            switch (speciesId)
            {
                case "boreogadus-saida": fish = PolarCod(); return true;
                case "mallotus-villosus": fish = Capelin(); return true;
                case "myoxocephalus-scorpius": fish = Sculpin(); return true;
                case "coregonus-autumnalis": fish = Cisco(); return true;
                case "thymallus-arcticus": fish = Grayling(); return true;
                case "salvelinus-alpinus": fish = ArcticChar(); return true;
                case "eleginus-nawaga": fish = Navaga(); return true;
                case "anarhichas-minor": fish = SpottedWolffish(); return true;
                case "salvelinus-namaycush": fish = LakeTrout(); return true;
                case "stenodus-leucichthys": fish = Inconnu(); return true;
                case "reinhardtius-hippoglossoides": fish = GreenlandHalibut(); return true;
                case "acipenser-baerii": fish = Sturgeon(); return true;
                case "somniosus-pacificus":
                    // Cousin du requin du Groenland : même silhouette lourde, peau gris brun plus chaude.
                    if (!SharkArt.TryGet("somniosus-microcephalus", out fish)) return false;
                    fish.Back = C(0.26f, 0.24f, 0.22f);
                    fish.Flank = C(0.38f, 0.35f, 0.32f);
                    fish.Belly = C(0.54f, 0.50f, 0.46f);
                    fish.Iris = C(0.62f, 0.76f, 0.80f);
                    return true;
                default: fish = null; return false;
            }
        }

        /// <summary>Morue polaire : fine et allongée, dos brun piqué de points sombres, flancs argentés, grand œil, trois dorsales, petit barbillon.</summary>
        private static DetailedFish PolarCod()
        {
            var fin = C(0.46f, 0.40f, 0.30f);
            var fish = new DetailedFish
            {
                Width = 104, Height = 36, CenterY = 17f,
                Upper = V((14, 2f), (20, 3f), (32, 5.5f), (48, 7.5f), (64, 8.5f), (78, 8.5f), (88, 7.5f), (95, 5.5f), (100, 3f), (102, 0.5f)),
                Lower = V((14, 2f), (20, 3f), (32, 5f), (48, 7f), (64, 8f), (78, 8f), (88, 7f), (95, 5.5f), (100, 3.5f), (102, 2f)),
                Back = C(0.44f, 0.38f, 0.26f), Flank = C(0.72f, 0.72f, 0.68f), Belly = C(0.93f, 0.93f, 0.90f),
                Caudal = T(TailShape.Forked, 2, 14, 9f, fin),
                EyeX = 94, EyeYOffset = 2.5f, EyeRadius = 3, Iris = C(0.80f, 0.80f, 0.70f),
                GillX = 86, MouthXStart = 96, MouthXEnd = 102, MouthYOffset = -1f, Seed = 901,
            };
            fish.Fins.Add(F(FinSide.Up, 72, 82, 2f, 6f, fin));
            fish.Fins.Add(F(FinSide.Up, 50, 68, 2f, 5f, fin));
            fish.Fins.Add(F(FinSide.Up, 26, 46, 2f, 4.5f, fin));
            fish.Fins.Add(F(FinSide.Down, 50, 70, 2f, 4f, fin));
            fish.Fins.Add(F(FinSide.Down, 26, 46, 2f, 4f, fin));
            fish.PectoralFins.Add(P(84, -1f, 7, 2.5f, 0.2f, fin));
            fish.Details.Add(Dots(9011, 55, 20, 92, 0.45f, C(0.24f, 0.20f, 0.14f)));
            fish.Overlays.Add(Barbel(97, C(0.50f, 0.44f, 0.32f), 2));
            return fish;
        }

        /// <summary>Capelan : petit fuseau très fin, dos vert olive, flancs d'argent, petite adipeuse, longue anale, queue fourchue.</summary>
        private static DetailedFish Capelin()
        {
            var fin = C(0.56f, 0.64f, 0.58f);
            var fish = new DetailedFish
            {
                Width = 96, Height = 28, CenterY = 13f,
                Upper = V((14, 1.5f), (20, 2.5f), (32, 4.2f), (48, 5.5f), (64, 6f), (76, 5.5f), (86, 4f), (92, 2f), (94, 0.5f)),
                Lower = V((14, 1.5f), (20, 2.5f), (32, 4f), (48, 5f), (64, 5.5f), (76, 5f), (86, 3.5f), (92, 2f), (95, 1f)),
                Back = C(0.26f, 0.40f, 0.32f), Flank = C(0.76f, 0.82f, 0.84f), Belly = C(0.95f, 0.96f, 0.96f), FlankStart = 0.36f,
                Caudal = T(TailShape.Forked, 2, 14, 8f, fin),
                EyeX = 87, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.84f, 0.86f, 0.80f),
                GillX = 80, MouthXStart = 88, MouthXEnd = 95, MouthYOffset = -0.5f, Seed = 902,
            };
            fish.Fins.Add(F(FinSide.Up, 50, 60, 2f, 5f, fin, FinShape.Linear));
            fish.Fins.Add(F(FinSide.Up, 24, 27, 1f, 2f, fin));   // adipeuse
            fish.Fins.Add(F(FinSide.Down, 24, 44, 3f, 3f, fin));
            fish.PectoralFins.Add(P(78, -1f, 7, 2f, 0.2f, fin));
            // Ligne verte entre dos et argent.
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.3f && t < 0.38f && x > 20 && x < 84 ? Color.Lerp(c, C(0.40f, 0.62f, 0.52f), 0.6f) : c);
            return fish;
        }

        /// <summary>Chaboisseau à épines courtes : grosse tête épineuse, corps qui s'effile, marbré brun rouge et crème, pectorales en grand éventail.</summary>
        private static DetailedFish Sculpin()
        {
            var fin = C(0.58f, 0.36f, 0.24f);
            var fish = new DetailedFish
            {
                Width = 96, Height = 52, CenterY = 24f,
                Upper = V((12, 2f), (20, 3f), (32, 5f), (46, 8f), (60, 11f), (72, 13.5f), (82, 14f), (88, 12f), (92, 8f), (94, 4f), (95, 1f)),
                Lower = V((12, 2f), (20, 3f), (32, 5f), (46, 7f), (60, 9f), (72, 10.5f), (82, 11f), (88, 9.5f), (92, 7f), (95, 3f)),
                Back = C(0.42f, 0.24f, 0.16f), Flank = C(0.62f, 0.38f, 0.24f), Belly = C(0.92f, 0.82f, 0.56f), ScaleTexture = false,
                Caudal = T(TailShape.Round, 1, 12, 9f, fin),
                EyeX = 84, EyeYOffset = 8f, EyeRadius = 3, Iris = C(0.86f, 0.64f, 0.24f),
                GillX = 74, MouthXStart = 84, MouthXEnd = 95, MouthYOffset = -2f, MouthSlope = 0.1f, Seed = 903,
            };
            fish.Fins.Add(F(FinSide.Up, 58, 70, 5f, 7f, fin, FinShape.Rounded, true));
            fish.Fins.Add(F(FinSide.Up, 18, 56, 6f, 6f, fin));
            fish.Fins.Add(F(FinSide.Down, 18, 46, 5f, 5f, fin));
            fish.PectoralFins.Add(P(72, -2f, 16, 7f, 0.35f, C(0.70f, 0.46f, 0.30f)));
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float n = Mathf.PerlinNoise(x * 0.16f + 2f, y * 0.16f);
                if (t < 0.75f && n > 0.62f) return Color.Lerp(c, C(0.94f, 0.86f, 0.66f), 0.55f);   // marbrures crème
                if (t < 0.75f && n < 0.34f) return Color.Lerp(c, C(0.24f, 0.12f, 0.08f), 0.5f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Épines de la tête et du préopercule.
                foreach (int x in new[] { 76, 80, 86 })
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x));
                    PixelArt.Set(p, x, y + 1, C(0.36f, 0.20f, 0.14f));
                    PixelArt.Set(p, x - 1, y + 2, C(0.36f, 0.20f, 0.14f));
                }

                int gy = Mathf.RoundToInt(f.CenterY);
                for (int k = 0; k < 3; k++) PixelArt.Set(p, 73 - k, gy + 2 + k, C(0.30f, 0.18f, 0.12f));
            });
            return fish;
        }

        /// <summary>Cisco arctique : corégone argenté au dos gris bleu, petite tête, adipeuse, queue fourchue.</summary>
        private static DetailedFish Cisco()
        {
            var fin = C(0.64f, 0.68f, 0.72f);
            var fish = new DetailedFish
            {
                Width = 104, Height = 40, CenterY = 19f,
                Upper = V((16, 2f), (22, 3.5f), (34, 7f), (50, 9.5f), (66, 10.5f), (80, 9.5f), (90, 7.5f), (96, 5f), (100, 2.5f), (102, 0.5f)),
                Lower = V((16, 2f), (22, 3.5f), (34, 6.5f), (50, 8.5f), (66, 9f), (80, 8.5f), (90, 7f), (96, 5f), (100, 3f), (102, 1.5f)),
                Back = C(0.38f, 0.46f, 0.52f), Flank = C(0.80f, 0.84f, 0.88f), Belly = C(0.96f, 0.96f, 0.97f),
                Caudal = T(TailShape.Forked, 2, 16, 11f, fin),
                EyeX = 95, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.88f, 0.88f, 0.82f),
                GillX = 87, MouthXStart = 96, MouthXEnd = 102, MouthYOffset = -0.5f, MouthSlope = -0.1f, Seed = 904,
            };
            fish.Fins.Add(F(FinSide.Up, 56, 68, 2f, 8f, fin, FinShape.Linear));
            fish.Fins.Add(F(FinSide.Up, 26, 30, 1f, 2.5f, fin));
            fish.Fins.Add(F(FinSide.Down, 28, 40, 2f, 5f, fin, FinShape.Linear));
            fish.Fins.Add(F(FinSide.Down, 52, 58, 1f, 4f, fin));
            fish.PectoralFins.Add(P(84, -2f, 8, 2.5f, 0.2f, fin));
            return fish;
        }

        /// <summary>Ombre arctique : corps gris violet piqué de points sombres, immense dorsale en voile à points bleus et roses, adipeuse.</summary>
        private static DetailedFish Grayling()
        {
            var fin = C(0.46f, 0.38f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 108, Height = 52, CenterY = 22f,
                Upper = V((16, 2f), (22, 3.5f), (34, 6f), (50, 8.5f), (66, 9.5f), (80, 9f), (90, 7f), (96, 5f), (100, 2.5f), (102, 0.5f)),
                Lower = V((16, 2f), (22, 3.5f), (34, 6f), (50, 8f), (66, 8.5f), (80, 8f), (90, 6.5f), (96, 5f), (100, 3f), (102, 1.5f)),
                Back = C(0.36f, 0.34f, 0.44f), Flank = C(0.64f, 0.62f, 0.70f), Belly = C(0.90f, 0.88f, 0.90f),
                Caudal = T(TailShape.Forked, 2, 16, 11f, fin),
                EyeX = 95, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.86f, 0.74f, 0.50f),
                GillX = 87, MouthXStart = 96, MouthXEnd = 102, MouthYOffset = -1f, Seed = 905,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 40, XFront = 80, HeightRear = 16f, HeightFront = 8f, Shape = FinShape.Rounded, Base = C(0.40f, 0.30f, 0.46f), Ray = C(0.26f, 0.18f, 0.30f), Edge = C(0.90f, 0.40f, 0.56f) });
            fish.Fins.Add(F(FinSide.Up, 24, 28, 1f, 2.5f, fin));
            fish.Fins.Add(F(FinSide.Down, 28, 40, 2f, 5f, fin));
            fish.Fins.Add(F(FinSide.Down, 54, 62, 1f, 5f, C(0.58f, 0.40f, 0.52f)));
            fish.PectoralFins.Add(P(84, -2f, 8, 2.5f, 0.2f, fin));
            fish.Details.Add(Dots(9051, 40, 60, 92, 0.5f, C(0.16f, 0.14f, 0.20f)));
            fish.Overlays.Add((f, p) =>
            {
                // Points bleu turquoise et roses sur la voile.
                var rng = new System.Random(9052);
                for (int i = 0; i < 40; i++)
                {
                    int x = rng.Next(42, 79);
                    int top = Mathf.RoundToInt(f.CenterY + f.UpperAt(x));
                    int y = top + 2 + rng.Next(0, Mathf.Max(1, (int)Mathf.Lerp(14f, 6f, (x - 40f) / 40f)));
                    if (p[x, y].a > 0f) p[x, y] = rng.Next(3) == 0 ? C(0.96f, 0.56f, 0.70f) : C(0.40f, 0.82f, 0.90f);
                }
            });
            return fish;
        }

        /// <summary>Omble arctique en livrée de frai : dos vert olive sombre, points pâles, ventre rouge flamboyant, nageoires rouges bordées de blanc.</summary>
        private static DetailedFish ArcticChar()
        {
            var red = C(0.84f, 0.26f, 0.16f);
            var fish = new DetailedFish
            {
                Width = 108, Height = 44, CenterY = 21f,
                Upper = V((16, 2.5f), (22, 4f), (34, 7.5f), (50, 10f), (66, 11f), (80, 10.5f), (90, 8.5f), (97, 6f), (102, 3f), (104, 0.5f)),
                Lower = V((16, 2.5f), (22, 4f), (34, 7f), (50, 9.5f), (66, 10.5f), (80, 10f), (90, 8.5f), (97, 6f), (102, 3.5f), (104, 1.5f)),
                Back = C(0.20f, 0.28f, 0.22f), Flank = C(0.40f, 0.44f, 0.32f), Belly = C(0.92f, 0.36f, 0.16f), FlankStart = 0.3f, BellyStart = 0.6f,
                Caudal = T(TailShape.Truncate, 2, 16, 11f, C(0.30f, 0.32f, 0.26f)),
                EyeX = 96, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.86f, 0.70f, 0.40f),
                GillX = 88, MouthXStart = 96, MouthXEnd = 104, MouthYOffset = -1.5f, Seed = 906,
            };
            Fin Red(FinSide side, int rear, int front, float hr, float hf) => new Fin { Side = side, XRear = rear, XFront = front, HeightRear = hr, HeightFront = hf, Shape = FinShape.Rounded, Base = red, Ray = Darker(red, 0.7f), Edge = C(0.98f, 0.98f, 0.96f) };
            fish.Fins.Add(F(FinSide.Up, 56, 70, 2f, 8f, C(0.28f, 0.32f, 0.24f)));
            fish.Fins.Add(F(FinSide.Up, 26, 30, 1f, 2.5f, C(0.28f, 0.32f, 0.24f)));
            fish.Fins.Add(Red(FinSide.Down, 28, 40, 2f, 5f));
            fish.Fins.Add(Red(FinSide.Down, 54, 62, 1f, 6f));
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = -3f, Length = 9, Width = 3f, Slope = 0.3f, Base = red, Ray = Darker(red, 0.7f), Edge = C(0.98f, 0.98f, 0.96f) });
            fish.Details.Add(Dots(9061, 45, 22, 88, 0.6f, C(0.96f, 0.80f, 0.70f)));
            return fish;
        }

        /// <summary>Navaga : petite morue brune marbrée, ventre jaunâtre, trois dorsales, barbillon.</summary>
        private static DetailedFish Navaga()
        {
            var fin = C(0.44f, 0.38f, 0.26f);
            var fish = new DetailedFish
            {
                Width = 104, Height = 40, CenterY = 19f,
                Upper = V((14, 2.5f), (20, 3.5f), (32, 6.5f), (48, 9f), (64, 10f), (78, 9.5f), (88, 8f), (95, 5.5f), (100, 3f), (102, 0.5f)),
                Lower = V((14, 2.5f), (20, 3.5f), (32, 6f), (48, 8.5f), (64, 9.5f), (78, 9f), (88, 8f), (95, 6f), (100, 4f), (102, 2.5f)),
                Back = C(0.36f, 0.30f, 0.20f), Flank = C(0.58f, 0.52f, 0.36f), Belly = C(0.90f, 0.84f, 0.62f),
                Caudal = T(TailShape.Truncate, 2, 14, 10f, fin),
                EyeX = 93, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.80f, 0.74f, 0.50f),
                GillX = 85, MouthXStart = 94, MouthXEnd = 102, MouthYOffset = -1f, Seed = 907,
            };
            fish.Fins.Add(F(FinSide.Up, 72, 82, 2f, 6f, fin));
            fish.Fins.Add(F(FinSide.Up, 50, 68, 2f, 5f, fin));
            fish.Fins.Add(F(FinSide.Up, 26, 46, 2f, 4.5f, fin));
            fish.Fins.Add(F(FinSide.Down, 50, 70, 2f, 4f, fin));
            fish.Fins.Add(F(FinSide.Down, 26, 46, 2f, 4f, fin));
            fish.PectoralFins.Add(P(83, -1f, 7, 2.5f, 0.2f, fin));
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.6f && Mathf.PerlinNoise(x * 0.18f + 5f, y * 0.2f) > 0.6f ? Color.Lerp(c, C(0.22f, 0.18f, 0.10f), 0.45f) : c);
            fish.Overlays.Add(Barbel(96, C(0.62f, 0.56f, 0.40f), 3));
            return fish;
        }

        /// <summary>Loup tacheté : long corps de loup de mer, brun olive couvert de taches sombres rondes, grosse tête aux crocs.</summary>
        private static DetailedFish SpottedWolffish()
        {
            var fin = C(0.44f, 0.42f, 0.34f);
            var fish = new DetailedFish
            {
                Width = 124, Height = 44, CenterY = 21f,
                Upper = V((6, 2f), (14, 3.5f), (30, 6f), (50, 8.5f), (70, 10f), (88, 11f), (100, 11f), (108, 9.5f), (114, 7f), (118, 4f), (120, 1.5f), (121, 0f)),
                Lower = V((6, 2f), (14, 3.5f), (30, 6f), (50, 8f), (70, 9f), (88, 9.5f), (100, 9.5f), (108, 8.5f), (114, 7f), (118, 5f), (121, 3f)),
                Back = C(0.46f, 0.42f, 0.30f), Flank = C(0.60f, 0.56f, 0.42f), Belly = C(0.80f, 0.78f, 0.68f), ScaleTexture = false,
                Caudal = T(TailShape.Round, 1, 8, 6f, fin),
                EyeX = 112, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.70f, 0.66f, 0.50f),
                GillX = 102, MouthXStart = 112, MouthXEnd = 121, MouthYOffset = -1f, Seed = 908,
            };
            fish.Fins.Add(F(FinSide.Up, 8, 104, 4f, 4f, fin));
            fish.Fins.Add(F(FinSide.Down, 8, 60, 4f, 3f, fin));
            fish.PectoralFins.Add(P(102, -3f, 9, 4f, 0.2f, fin));
            fish.Details.Add(Dots(9081, 70, 10, 108, 0.75f, C(0.18f, 0.16f, 0.12f), 2));
            fish.Overlays.Add((f, p) =>
            {
                int y = Mathf.RoundToInt(f.CenterY - 1f);
                foreach (int x in new[] { 117, 119, 121 })
                {
                    PixelArt.Set(p, x, y + 1, C(0.96f, 0.94f, 0.86f));
                    PixelArt.Set(p, x - 1, y - 1, C(0.96f, 0.94f, 0.86f));
                }
            });
            return fish;
        }

        /// <summary>Touladi : grande truite gris vert couverte de vermiculures pâles, queue profondément fourchue, nageoires du bas orangées bordées de blanc.</summary>
        private static DetailedFish LakeTrout()
        {
            var fin = C(0.30f, 0.36f, 0.30f);
            var orange = C(0.78f, 0.50f, 0.28f);
            var fish = new DetailedFish
            {
                Width = 118, Height = 46, CenterY = 22f,
                Upper = V((18, 2.5f), (24, 4f), (36, 8f), (54, 11f), (72, 12f), (86, 11.5f), (98, 9.5f), (106, 6.5f), (111, 3f), (113, 0.5f)),
                Lower = V((18, 2.5f), (24, 4f), (36, 7.5f), (54, 10f), (72, 11f), (86, 10.5f), (98, 9f), (106, 6.5f), (111, 3.5f), (113, 1.5f)),
                Back = C(0.22f, 0.28f, 0.24f), Flank = C(0.44f, 0.50f, 0.44f), Belly = C(0.90f, 0.88f, 0.80f),
                Caudal = T(TailShape.Forked, 1, 18, 14f, fin),
                EyeX = 105, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.82f, 0.72f, 0.42f),
                GillX = 96, MouthXStart = 104, MouthXEnd = 113, MouthYOffset = -1.5f, Seed = 909,
            };
            fish.Fins.Add(F(FinSide.Up, 62, 76, 2f, 8f, fin));
            fish.Fins.Add(F(FinSide.Up, 28, 32, 1f, 2.5f, fin));
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 42, HeightRear = 2f, HeightFront = 6f, Shape = FinShape.Rounded, Base = orange, Ray = Darker(orange, 0.7f), Edge = C(0.98f, 0.98f, 0.96f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 58, XFront = 66, HeightRear = 1f, HeightFront = 6f, Shape = FinShape.Rounded, Base = orange, Ray = Darker(orange, 0.7f), Edge = C(0.98f, 0.98f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 94, BaseYOffset = -3f, Length = 10, Width = 3f, Slope = 0.3f, Base = orange, Ray = Darker(orange, 0.7f), Edge = C(0.98f, 0.98f, 0.96f) });
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.72f && Mathf.PerlinNoise(x * 0.32f, y * 0.32f + 4f) > 0.62f ? Color.Lerp(c, C(0.86f, 0.88f, 0.76f), 0.7f) : c);
            return fish;
        }

        /// <summary>Inconnu : grand corégone argenté à grosse tête et mâchoire du bas en avant, adipeuse, queue fourchue.</summary>
        private static DetailedFish Inconnu()
        {
            var fin = C(0.60f, 0.64f, 0.68f);
            var fish = new DetailedFish
            {
                Width = 120, Height = 44, CenterY = 21f,
                Upper = V((18, 2.5f), (24, 4f), (36, 7.5f), (54, 10.5f), (72, 11.5f), (88, 11f), (100, 9.5f), (108, 7f), (114, 4f), (117, 1.5f)),
                Lower = V((18, 2.5f), (24, 4f), (36, 7f), (54, 9.5f), (72, 10.5f), (88, 10f), (100, 9f), (108, 7.5f), (114, 5f), (118, 2.5f)),
                Back = C(0.34f, 0.42f, 0.44f), Flank = C(0.80f, 0.84f, 0.86f), Belly = C(0.96f, 0.96f, 0.97f),
                Caudal = T(TailShape.Forked, 1, 18, 13f, fin),
                EyeX = 106, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.86f, 0.84f, 0.70f),
                GillX = 96, MouthXStart = 104, MouthXEnd = 118, MouthYOffset = -0.5f, MouthSlope = -0.18f, Seed = 910,
            };
            fish.Fins.Add(F(FinSide.Up, 64, 78, 2f, 9f, fin, FinShape.Linear));
            fish.Fins.Add(F(FinSide.Up, 28, 32, 1f, 2.5f, fin));
            fish.Fins.Add(F(FinSide.Down, 30, 44, 2f, 6f, fin, FinShape.Linear));
            fish.Fins.Add(F(FinSide.Down, 58, 66, 1f, 5f, fin));
            fish.PectoralFins.Add(P(94, -3f, 9, 3f, 0.25f, fin));
            return fish;
        }

        /// <summary>Flétan du Groenland : poisson plat allongé, sombre des deux côtés, œil du dessus visible sur le bord du dos.</summary>
        private static DetailedFish GreenlandHalibut()
        {
            var skin = C(0.26f, 0.26f, 0.28f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 46, CenterY = 22f,
                Upper = V((16, 3f), (22, 5f), (34, 10f), (50, 13f), (66, 13.5f), (80, 12f), (92, 9f), (100, 6f), (105, 3f), (107, 0.5f)),
                Lower = V((16, 3f), (22, 5f), (34, 9.5f), (50, 12f), (66, 12.5f), (80, 11f), (92, 8.5f), (100, 5.5f), (105, 3f), (107, 1.5f)),
                Back = C(0.20f, 0.20f, 0.22f), Flank = skin, Belly = C(0.34f, 0.34f, 0.36f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 16, Span = 13f, Base = skin, Ray = C(0.16f, 0.16f, 0.18f), Edge = C(0.40f, 0.40f, 0.42f) },
                EyeX = 97, EyeYOffset = 5f, EyeRadius = 2, Iris = C(0.80f, 0.76f, 0.56f),
                GillX = 0, MouthXStart = 96, MouthXEnd = 107, MouthYOffset = -2f, MouthSlope = 0.05f, Seed = 911,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 90, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = skin, Ray = C(0.16f, 0.16f, 0.18f), Edge = C(0.40f, 0.40f, 0.42f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 84, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = skin, Ray = C(0.16f, 0.16f, 0.18f), Edge = C(0.40f, 0.40f, 0.42f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = 0f, Length = 8, Width = 2.5f, Slope = 0.1f, Base = skin, Ray = C(0.16f, 0.16f, 0.18f), Edge = C(0.40f, 0.40f, 0.42f) });
            fish.Overlays.Add((f, p) =>
            {
                // Le second œil, posé sur le bord du dos (il nage presque debout).
                int x = 95, y = Mathf.RoundToInt(f.CenterY + f.UpperAt(95)) - 1;
                PixelArt.Set(p, x, y, C(0.06f, 0.06f, 0.08f));
                PixelArt.Set(p, x + 1, y, C(0.80f, 0.76f, 0.56f));
                PixelArt.Set(p, x, y + 1, C(0.80f, 0.76f, 0.56f));
            });
            return fish;
        }

        /// <summary>Esturgeon de Sibérie : long corps cuirassé de rangées de plaques osseuses pâles, museau pointu à quatre barbillons, queue au lobe du haut allongé.</summary>
        private static DetailedFish Sturgeon()
        {
            var fin = C(0.40f, 0.38f, 0.34f);
            var fish = new DetailedFish
            {
                Width = 132, Height = 40, CenterY = 20f,
                Upper = V((16, 2f), (24, 3.5f), (40, 6.5f), (60, 8.5f), (80, 9f), (98, 8.5f), (110, 7f), (118, 5f), (124, 3f), (128, 1.5f), (130, 0.5f)),
                Lower = V((16, 2f), (24, 3.5f), (40, 6f), (60, 7.5f), (80, 8f), (98, 7.5f), (110, 6f), (118, 4f), (124, 2.5f), (128, 1f)),
                Back = C(0.30f, 0.30f, 0.26f), Flank = C(0.48f, 0.46f, 0.40f), Belly = C(0.86f, 0.84f, 0.78f), ScaleTexture = false,
                Caudal = T(TailShape.Forked, 1, 16, 10f, fin),
                EyeX = 115, EyeYOffset = 2.5f, EyeRadius = 1, Iris = C(0.70f, 0.66f, 0.50f),
                GillX = 104, MouthXStart = 112, MouthXEnd = 118, MouthYOffset = -5f, Seed = 912,
            };
            fish.Fins.Add(F(FinSide.Up, 26, 36, 3f, 7f, fin));
            fish.Fins.Add(F(FinSide.Down, 28, 36, 2f, 5f, fin));
            fish.Fins.Add(F(FinSide.Down, 50, 56, 1f, 4f, fin));
            fish.PectoralFins.Add(P(100, -3f, 10, 3f, 0.4f, fin));
            fish.Overlays.Add((f, p) =>
            {
                Color plate = C(0.86f, 0.84f, 0.74f), shade = C(0.50f, 0.48f, 0.40f);
                // Trois rangées de plaques osseuses : sur le dos, au milieu du flanc, en bas du flanc.
                for (int x = 22; x <= 108; x += 6)
                {
                    float top = f.CenterY + f.UpperAt(x), bottom = f.CenterY - f.LowerAt(x);
                    foreach (float t in new[] { 0.02f, 0.42f, 0.78f })
                    {
                        int y = Mathf.RoundToInt(Mathf.Lerp(top, bottom, t));
                        PixelArt.Set(p, x, y + 1, plate);
                        PixelArt.Set(p, x - 1, y, plate);
                        PixelArt.Set(p, x + 1, y, shade);
                        PixelArt.Set(p, x, y - 1, shade);
                    }
                }

                // Lobe du haut de la queue, plus long (queue d'esturgeon).
                int ty = Mathf.RoundToInt(f.CenterY + 2f);
                for (int k = 0; k < 10; k++) PixelArt.Set(p, 15 - k, ty + k / 2, fin);
                // Quatre barbillons sous le museau.
                int my = Mathf.RoundToInt(f.CenterY - f.LowerAt(122));
                foreach (int x in new[] { 120, 122, 124, 126 }) for (int k = 1; k <= 3; k++) PixelArt.Set(p, x, my - k, C(0.70f, 0.66f, 0.56f));
            });
            return fish;
        }
    }
}
