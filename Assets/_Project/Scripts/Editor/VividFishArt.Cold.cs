using UnityEngine;
using static FishAndChill.Editor.DetailedFish;

namespace FishAndChill.Editor
{
    /// <summary>Suite des vingt poissons vedettes : Banquise, Côte des Squelettes, Fjords, Amazonie et Annecy.</summary>
    public static partial class VividFishArt
    {
        // ---------- Banquise ----------

        /// <summary>Saumon rouge (mâle qui remonte frayer) : corps rouge vif, tête vert olive, dos bossu, mâchoires crochues à dents visibles, adipeuse.</summary>
        private static DetailedFish SockeyeSalmon()
        {
            var fin = C(0.66f, 0.12f, 0.12f);
            var ray = C(0.42f, 0.06f, 0.08f);
            var edge = C(0.86f, 0.30f, 0.24f);
            var olive = C(0.30f, 0.42f, 0.22f);
            var fish = new DetailedFish
            {
                Width = 116, Height = 46, CenterY = 20f,
                Upper = V((15, 3.4f), (24, 4.5f), (40, 8.5f), (58, 13f), (72, 14.5f), (84, 11.5f), (94, 7.5f), (104, 4f), (111, 2f), (113, 0.8f)),
                Lower = V((15, 3.4f), (24, 4.3f), (40, 7.5f), (58, 9.5f), (72, 10f), (84, 8.8f), (94, 6.8f), (103, 5f), (109, 4f), (111, 2.4f)),
                Back = C(0.64f, 0.08f, 0.10f), Flank = C(0.88f, 0.17f, 0.13f), Belly = C(0.92f, 0.38f, 0.28f), ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 1, XBase = 16, Span = 12f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 97, EyeYOffset = 3f, EyeRadius = 1, Iris = C(0.90f, 0.78f, 0.36f),
                GillX = 87, GillStrength = 0.35f, MouthXStart = 97, MouthXEnd = 113, MouthYOffset = -2f, MouthSlope = -0.08f, Seed = 3011,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 48, XFront = 64, HeightRear = 4f, HeightFront = 9f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 30, HeightRear = 4f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = fin, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 25, XFront = 39, HeightRear = 4f, HeightFront = 8f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 52, XFront = 59, HeightRear = 7f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = -5f, Length = 11, Width = 2.6f, Slope = 0.3f, Base = C(0.40f, 0.30f, 0.20f), Ray = C(0.26f, 0.18f, 0.14f), Edge = C(0.62f, 0.50f, 0.34f) });
            // Tête olive, gorge claire.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float limit = 87f + (y - 20f) * (y - 20f) * 0.04f;
                if (x < limit) return c;
                return t > 0.78f ? C(0.82f, 0.82f, 0.68f) : Color.Lerp(C(0.20f, 0.30f, 0.16f), olive, t * 1.6f);
            });
            fish.Overlays.Add((f, p) =>
            {
                // Le bec crochu : la mâchoire du haut retombe, la base du bas remonte ; dents blanches.
                var jaw = C(0.24f, 0.34f, 0.18f);
                int y = Mathf.RoundToInt(f.CenterY);
                PixelArt.Set(p, 113, y, jaw);
                PixelArt.Set(p, 114, y - 1, jaw);
                PixelArt.Set(p, 114, y - 2, jaw);
                PixelArt.Set(p, 111, y - 3, C(0.60f, 0.64f, 0.44f));
                PixelArt.Set(p, 112, y - 4, C(0.60f, 0.64f, 0.44f));
                for (int x = 101; x <= 110; x += 3) PixelArt.Set(p, x, y - 2, C(0.97f, 0.95f, 0.86f));
            });
            return fish;
        }

        /// <summary>Lompénie tachetée : petit corps d'anguille crème à selles et taches brun-roux, longue dorsale épineuse, queue ovale rayée.</summary>
        private static DetailedFish DaubedShanny()
        {
            var fin = C(0.88f, 0.80f, 0.58f);
            var ray = C(0.62f, 0.48f, 0.28f);
            var edge = C(0.96f, 0.90f, 0.72f);
            var brown = C(0.50f, 0.32f, 0.16f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 28, CenterY = 13f,
                Upper = V((12, 1.6f), (24, 3f), (44, 4f), (66, 4.6f), (84, 5f), (94, 4.8f), (102, 3.4f), (107, 1.4f)),
                Lower = V((12, 1.6f), (24, 2.8f), (44, 3.8f), (66, 4.6f), (84, 4.8f), (94, 4f), (102, 3f), (107, 1.6f)),
                Back = C(0.78f, 0.66f, 0.42f), Flank = C(0.90f, 0.82f, 0.62f), Belly = C(0.98f, 0.95f, 0.84f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 13, Span = 5f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 99, EyeYOffset = 2f, EyeRadius = 1, Iris = C(0.80f, 0.70f, 0.40f),
                GillX = 88, GillStrength = 0.25f, MouthXStart = 102, MouthXEnd = 107, MouthYOffset = -1f, Seed = 3012,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 14, XFront = 86, HeightRear = 3f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 14, XFront = 60, HeightRear = 2f, HeightFront = 2.5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 87, BaseYOffset = -2f, Length = 10, Width = 3f, Slope = 0.35f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float saddle = Mathf.Sin(x * 0.36f);
                if (t < 0.38f && saddle > 0.35f) return Color.Lerp(c, brown, 0.8f);
                if (t > 0.45f && t < 0.72f && Mathf.Sin(x * 0.36f + 2.2f) > 0.6f) return Color.Lerp(c, brown, 0.65f);
                return t < 0.75f && Mathf.PerlinNoise(x * 0.5f, y * 0.5f + 5f) > 0.68f ? Color.Lerp(c, brown, 0.4f) : c;
            });
            fish.Overlays.Add((f, p) => TintFins(f, p, (x, y, c) => (x + (int)Mathf.Abs(y - f.CenterY)) % (x < 13 ? 4 : 9) < (x < 13 ? 1 : 3) ? Color.Lerp(c, brown, 0.6f) : c));
            return fish;
        }

        // ---------- Côte des Squelettes ----------

        /// <summary>Sar zèbre : dorade haute argent et or, cinq larges bandes noires en travers, grosses lèvres, dents d'incisives.</summary>
        private static DetailedFish ZebraSeabream()
        {
            var fin = C(0.42f, 0.40f, 0.38f);
            var ray = C(0.24f, 0.22f, 0.22f);
            var edge = C(0.58f, 0.56f, 0.52f);
            var fish = new DetailedFish
            {
                Width = 96, Height = 58, CenterY = 26f,
                Upper = V((16, 3f), (23, 5f), (34, 11.5f), (48, 16.5f), (60, 17.5f), (71, 16f), (80, 12f), (86, 7f), (90, 3f), (91, 1.4f)),
                Lower = V((16, 3f), (23, 5f), (34, 10f), (48, 13.5f), (60, 13.5f), (71, 12f), (80, 9.6f), (86, 7f), (90, 4.6f), (91, 2.6f)),
                Back = C(0.66f, 0.62f, 0.44f), Flank = C(0.86f, 0.84f, 0.70f), Belly = C(0.95f, 0.95f, 0.92f), ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 17, Span = 13f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 78, EyeYOffset = 4.5f, EyeRadius = 2, Iris = C(0.92f, 0.78f, 0.30f),
                GillX = 69, GillStrength = 0.3f, MouthXStart = 86, MouthXEnd = 91, MouthYOffset = -1.5f, Seed = 3013,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 66, HeightRear = 4f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 25, XFront = 43, HeightRear = 3f, HeightFront = 6f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 56, XFront = 63, HeightRear = 9f, HeightFront = 3f, Base = C(0.22f, 0.20f, 0.20f), Ray = C(0.12f, 0.11f, 0.12f), Edge = C(0.40f, 0.38f, 0.36f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 67, BaseYOffset = -3f, Length = 13, Width = 2.4f, Slope = 0.15f, Base = C(0.80f, 0.74f, 0.54f), Ray = C(0.54f, 0.48f, 0.34f), Edge = C(0.94f, 0.90f, 0.72f) });
            fish.BodyPatterns.Add(VerticalBars(new[] { 20, 32, 44, 56, 68 }, 6, C(0.15f, 0.13f, 0.12f), 0.94f, 0.06f));
            fish.BodyPatterns.Add((x, y, t, c) => x >= 77 && x <= 81 && t > 0.1f && t < 0.75f ? Color.Lerp(c, C(0.20f, 0.17f, 0.15f), 0.75f) : x >= 87 ? Color.Lerp(c, C(0.84f, 0.74f, 0.66f), 0.6f) : c);
            fish.Overlays.Add((f, p) =>
            {
                PixelArt.Set(p, 90, Mathf.RoundToInt(f.CenterY - 2f), C(0.98f, 0.97f, 0.92f));
                PixelArt.Set(p, 89, Mathf.RoundToInt(f.CenterY - 2f), C(0.98f, 0.97f, 0.92f));
            });
            return fish;
        }

        /// <summary>Abadèche du Cap (kingklip) : grosse anguille rose orangé marbrée de brun, nageoire unique qui fait le tour de la queue pointue, filaments sous le menton.</summary>
        private static DetailedFish Kingklip()
        {
            var fin = C(0.88f, 0.60f, 0.46f);
            var ray = C(0.62f, 0.34f, 0.26f);
            var edge = C(0.98f, 0.82f, 0.70f);
            var brown = C(0.46f, 0.24f, 0.18f);
            var fish = new DetailedFish
            {
                Width = 128, Height = 40, CenterY = 19f,
                Upper = V((3, 0.4f), (12, 1.8f), (30, 4.5f), (54, 7.5f), (78, 9.5f), (94, 10f), (106, 9f), (115, 6.5f), (121, 3.6f), (124, 1.2f)),
                Lower = V((3, 0.4f), (12, 1.8f), (30, 4.3f), (54, 7.5f), (78, 10f), (94, 10f), (106, 8.5f), (115, 6.4f), (121, 4f), (123, 2f)),
                Back = C(0.80f, 0.44f, 0.34f), Flank = C(0.94f, 0.66f, 0.52f), Belly = C(0.98f, 0.88f, 0.80f), ScaleTexture = false,
                EyeX = 110, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.86f, 0.76f, 0.60f),
                GillX = 95, GillStrength = 0.3f, MouthXStart = 110, MouthXEnd = 124, MouthYOffset = -1.5f, MouthSlope = 0.02f, Seed = 3014,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 3, XFront = 88, HeightRear = 3f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 3, XFront = 66, HeightRear = 3f, HeightFront = 3.5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 93, BaseYOffset = -1f, Length = 11, Width = 3.6f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t > 0.78f) return c;
                float n = Mathf.PerlinNoise(x * 0.14f + 1f, y * 0.22f + 7f);
                if (n > 0.60f) return Color.Lerp(c, brown, 0.72f);
                return n > 0.54f ? Color.Lerp(c, brown, 0.35f) : c;
            });
            fish.Overlays.Add((f, p) =>
            {
                TintFins(f, p, (x, y, c) => Mathf.PerlinNoise(x * 0.2f, y * 0.1f + 3f) > 0.58f ? Color.Lerp(c, brown, 0.55f) : c);
                // Les pelviennes réduites à deux filaments sous la gorge.
                float y0 = f.CenterY - f.LowerAt(113f);
                Line(p, new Vector2(113f, y0), new Vector2(105f, y0 - 6f), C(0.96f, 0.80f, 0.68f));
                Line(p, new Vector2(115f, y0 + 1f), new Vector2(110f, y0 - 7f), C(0.86f, 0.62f, 0.50f));
            });
            return fish;
        }

        // ---------- Fjords ----------

        /// <summary>Coquette mâle : labre fuselé orange vif, tête et dos à traits et flammes bleu électrique, longue dorsale orange bordée de bleu.</summary>
        private static DetailedFish CuckooWrasse()
        {
            var orange = C(0.98f, 0.56f, 0.14f);
            var blue = C(0.08f, 0.34f, 0.84f);
            var bright = C(0.20f, 0.60f, 0.98f);
            var ray = C(0.80f, 0.34f, 0.06f);
            var fish = new DetailedFish
            {
                Width = 108, Height = 42, CenterY = 19f,
                Upper = V((15, 4f), (24, 5f), (40, 8f), (58, 9.8f), (74, 10f), (86, 8.4f), (95, 5.4f), (101, 2.8f), (104, 1f)),
                Lower = V((15, 4f), (24, 4.8f), (40, 7.5f), (58, 9f), (74, 8.8f), (86, 7.2f), (95, 5f), (101, 3f), (104, 1.4f)),
                Back = C(0.90f, 0.42f, 0.10f), Flank = orange, Belly = C(1f, 0.78f, 0.40f), ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 16, Span = 9f, Base = orange, Ray = ray, Edge = blue },
                EyeX = 91, EyeYOffset = 3f, EyeRadius = 1, Iris = C(0.96f, 0.46f, 0.16f),
                GillX = 80, GillStrength = 0.3f, MouthXStart = 98, MouthXEnd = 104, MouthYOffset = -0.5f, MouthColor = C(0.04f, 0.12f, 0.36f), Seed = 3015,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 21, XFront = 79, HeightRear = 6f, HeightFront = 5f, Shape = FinShape.Rounded, Base = orange, Ray = ray, Edge = bright, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 21, XFront = 46, HeightRear = 5f, HeightFront = 5f, Shape = FinShape.Rounded, Base = orange, Ray = ray, Edge = bright });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 65, XFront = 72, HeightRear = 6f, HeightFront = 2f, Base = orange, Ray = ray, Edge = bright });
            fish.PectoralFins.Add(new Pectoral { BaseX = 78, BaseYOffset = -2f, Length = 9, Width = 3f, Slope = 0.1f, Base = C(1f, 0.70f, 0.28f), Ray = ray, Edge = C(1f, 0.86f, 0.52f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 76)
                {
                    // Tête bleu nuit veinée de bleu vif.
                    float k = Mathf.InverseLerp(76f, 84f, x);
                    Color face = Mathf.Sin(x * 0.45f - y * 0.9f) > 0.35f ? bright : C(0.06f, 0.20f, 0.56f);
                    return Color.Lerp(c, face, t > 0.85f ? k * 0.5f : k);
                }

                // Deux flammes bleues qui filent vers la queue.
                float a = 0.22f + Mathf.Sin(x * 0.20f) * 0.05f;
                float b = 0.48f + Mathf.Sin(x * 0.24f + 1f) * 0.05f;
                bool upper = Mathf.Abs(t - a) < 0.075f && Mathf.Sin(x * 0.5f) > -0.75f;
                bool lower = x > 34 && Mathf.Abs(t - b) < 0.055f && Mathf.Sin(x * 0.42f + 2f) > -0.5f;
                return upper || lower ? Color.Lerp(blue, bright, Mathf.PerlinNoise(x * 0.3f, 2f)) : c;
            });
            fish.Overlays.Add((f, p) => TintFins(f, p, (x, y, c) => x >= 62 && y > f.CenterY && y - f.CenterY - f.UpperAt(x) < 3.5f ? Color.Lerp(c, blue, 0.8f) : x < 7 ? Color.Lerp(c, blue, 0.55f) : c));
            return fish;
        }

        /// <summary>Orphie : aiguille vert émeraude et argent, long bec fin aux petites dents, dorsale et anale loin en arrière, queue fourchue. Ses os sont verts.</summary>
        private static DetailedFish Garfish()
        {
            var fin = C(0.36f, 0.54f, 0.46f);
            var ray = C(0.20f, 0.34f, 0.30f);
            var edge = C(0.60f, 0.76f, 0.66f);
            var fish = new DetailedFish
            {
                Width = 140, Height = 28, CenterY = 13f,
                Upper = V((14, 1.3f), (24, 2.2f), (40, 3.8f), (66, 4.6f), (88, 4.6f), (102, 4f), (110, 2.8f), (115, 1.5f), (119, 0.9f)),
                Lower = V((14, 1.3f), (24, 2.2f), (40, 4f), (66, 5f), (88, 5f), (102, 4.2f), (110, 2.8f), (115, 1.5f), (119, 0.9f)),
                Back = C(0.06f, 0.36f, 0.30f), Flank = C(0.68f, 0.84f, 0.78f), Belly = C(0.97f, 0.98f, 0.95f), FlankStart = 0.45f, BellyStart = 0.62f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 9f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 107, EyeYOffset = 1f, EyeRadius = 1, Iris = C(0.88f, 0.90f, 0.72f),
                GillX = 98, GillStrength = 0.3f, MouthXStart = 111, MouthXEnd = 119, MouthYOffset = 0f, Seed = 3016,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 42, HeightRear = 1.5f, HeightFront = 6f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 45, HeightRear = 1.5f, HeightFront = 6f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 62, XFront = 66, HeightRear = 3f, HeightFront = 1f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 96, BaseYOffset = 0f, Length = 8, Width = 1.8f, Slope = 0.1f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.Abs(t - 0.40f) < 0.06f && x > 20 && x < 100 ? Color.Lerp(c, C(0.20f, 0.74f, 0.60f), 0.75f) : c);
            fish.Overlays.Add((f, p) =>
            {
                // Le bec : deux mâchoires fines, celle du bas un peu plus longue, petites dents.
                int y = Mathf.RoundToInt(f.CenterY);
                for (int x = 117; x <= 138; x++)
                {
                    if (x <= 135) PixelArt.Set(p, x, y + 1, C(0.10f, 0.40f, 0.34f));
                    PixelArt.Set(p, x, y - 1, C(0.62f, 0.78f, 0.70f));
                    if (x <= 134 && x % 3 == 0) PixelArt.Set(p, x, y, C(0.96f, 0.96f, 0.90f));
                    else if (x <= 135) PixelArt.Set(p, x, y, C(0.10f, 0.14f, 0.13f));
                }
            });
            return fish;
        }

        // ---------- Amazonie ----------

        /// <summary>Scalaire : triangle d'argent aussi haut que long, dorsale et anale en voiles effilées, pelviennes en longs filaments, trois bandes noires, œil rouge.</summary>
        private static DetailedFish Angelfish()
        {
            var fin = C(0.78f, 0.80f, 0.78f);
            var ray = C(0.48f, 0.50f, 0.50f);
            var edge = C(0.92f, 0.94f, 0.92f);
            var black = C(0.11f, 0.10f, 0.12f);
            var fish = new DetailedFish
            {
                Width = 80, Height = 100, CenterY = 50f,
                Upper = V((17, 4f), (23, 7f), (32, 14f), (42, 18f), (50, 17f), (58, 12.5f), (66, 7f), (72, 3f), (75, 1f)),
                Lower = V((17, 4f), (23, 7f), (32, 14f), (42, 18f), (50, 17f), (58, 12f), (66, 7f), (72, 3.6f), (75, 1.6f)),
                Back = C(0.62f, 0.62f, 0.48f), Flank = C(0.86f, 0.88f, 0.86f), Belly = C(0.96f, 0.97f, 0.96f), ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 18, Span = 12f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 65, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.90f, 0.22f, 0.14f),
                GillX = 57, GillStrength = 0.22f, MouthXStart = 72, MouthXEnd = 75, MouthYOffset = 0f, MouthSlope = -0.3f, Seed = 3017,
            };
            fish.PectoralFins.Add(new Pectoral { BaseX = 55, BaseYOffset = -2f, Length = 9, Width = 2.6f, Slope = -0.1f, Base = C(0.88f, 0.90f, 0.90f), Ray = C(0.70f, 0.72f, 0.72f), Edge = C(0.97f, 0.98f, 0.98f) });
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.34f && x > 54 ? Color.Lerp(c, C(0.80f, 0.62f, 0.24f), 0.4f) : c);
            fish.BodyPatterns.Add((x, y, t, c) => x >= 64 && x <= 66 || x >= 43 && x <= 48 || x >= 22 && x <= 26 ? black : c);
            fish.Overlays.Add((f, p) =>
            {
                // Voiles de la dorsale et de l'anale : larges au corps, pointes tirées vers l'arrière.
                Sail(f, p, 1, fin, ray, edge, black);
                Sail(f, p, -1, fin, ray, edge, black);
                // Pelviennes : deux longs filaments blancs.
                float y0 = f.CenterY - f.LowerAt(53f);
                for (int i = 0; i <= 30; i++)
                {
                    float u = i / 30f;
                    PixelArt.Set(p, Mathf.RoundToInt(53f - u * u * 14f), Mathf.RoundToInt(y0 - u * 29f), C(0.92f, 0.95f, 0.98f));
                    if (u < 0.7f) PixelArt.Set(p, Mathf.RoundToInt(55f - u * u * 9f), Mathf.RoundToInt(y0 + 1f - u * 26f), C(0.70f, 0.78f, 0.84f));
                }
            });
            return fish;
        }

        private static void Sail(DetailedFish f, Color[,] p, int direction, Color fin, Color ray, Color edge, Color black)
        {
            const float reach = 29f;
            for (int x = 8; x <= 46; x++)
            {
                for (int y = 0; y < f.Height; y++)
                {
                    if (f.InBody(x, y)) continue;
                    float h = (y - f.CenterY) * direction;
                    float body = direction > 0 ? f.UpperAt(x) : f.LowerAt(x);
                    if (h < Mathf.Max(body, 4f)) continue;
                    float u = (h - 15f) / reach;
                    // Bord d'attaque (devant) et bord de fuite (derrière) de la voile, qui se rejoignent à la pointe.
                    float front = 46f - Mathf.Max(0f, u) * 30f - Mathf.Max(0f, u) * u * 4f;
                    float rear = u < 0f ? 19f - u * 4f : Mathf.Lerp(19f, 11f, Mathf.Pow(u, 0.7f));
                    if (u > 1f || x > front || x < rear || (u < 0f && x > 34f)) continue;
                    bool rim = x > front - 1.3f || x < rear + 1f || u > 0.97f;
                    float lean = x + Mathf.Max(0f, u) * 16f;
                    Color c = Mathf.RoundToInt(lean) % 4 == 0 ? Color.Lerp(fin, ray, 0.8f) : fin;
                    if (lean >= 37f && lean <= 43f) c = Color.Lerp(c, black, 0.85f);
                    if (rim) c = Color.Lerp(c, edge, 0.8f);
                    PixelArt.Set(p, x, y, Shade(c, direction > 0 ? 1.05f : 0.88f));
                }
            }
        }

        /// <summary>Corydoras panda : petit, dos bombé et ventre plat, rose crème cuirassé de plaques, taches noires de panda sur l'œil, la dorsale et le pédoncule, moustaches.</summary>
        private static DetailedFish PandaCorydoras()
        {
            var fin = C(0.94f, 0.86f, 0.78f);
            var ray = C(0.74f, 0.62f, 0.54f);
            var edge = C(0.99f, 0.95f, 0.90f);
            var black = C(0.12f, 0.11f, 0.13f);
            var fish = new DetailedFish
            {
                Width = 78, Height = 46, CenterY = 18f,
                Upper = V((14, 3.5f), (22, 5f), (34, 9.5f), (46, 13.5f), (54, 13.5f), (62, 10f), (68, 5.5f), (72, 1.6f)),
                Lower = V((14, 3.5f), (22, 4.5f), (34, 6f), (46, 7f), (54, 7f), (62, 6.6f), (68, 5.4f), (72, 3f)),
                Back = C(0.84f, 0.70f, 0.58f), Flank = C(0.95f, 0.84f, 0.72f), Belly = C(0.99f, 0.94f, 0.88f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 11f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 61, EyeYOffset = 4.5f, EyeRadius = 2, Iris = C(0.70f, 0.56f, 0.36f),
                GillX = 54, GillStrength = 0.25f, MouthXStart = 68, MouthXEnd = 72, MouthYOffset = -2.5f, Seed = 3018,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 37, XFront = 50, HeightRear = 3f, HeightFront = 12f, Base = C(0.17f, 0.15f, 0.17f), Ray = C(0.08f, 0.07f, 0.09f), Edge = C(0.36f, 0.33f, 0.35f) });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 21, XFront = 25, HeightRear = 4f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 23, XFront = 30, HeightRear = 5f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 40, XFront = 46, HeightRear = 5f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 54, BaseYOffset = -5f, Length = 9, Width = 2.4f, Slope = 0.35f, Base = fin, Ray = ray, Edge = edge });
            // Deux rangées de plaques en chevrons.
            fish.BodyPatterns.Add((x, y, t, c) => x < 53 && ((x + Mathf.RoundToInt(Mathf.Abs(t - 0.5f) * 8f)) % 4 == 0 || Mathf.Abs(t - 0.5f) < 0.04f) ? Color.Lerp(c, C(0.62f, 0.46f, 0.38f), 0.45f) : c);
            fish.BodyPatterns.Add(Blotches(fish, black, 0.95f, (61f, 0.32f, 4.6f), (61f, 0.52f, 3.2f), (19f, 0.5f, 5f), (44f, 0.02f, 4.2f), (48f, 0.03f, 3.4f)));
            fish.Overlays.Add((f, p) =>
            {
                var whisker = C(0.98f, 0.84f, 0.74f);
                float y0 = f.CenterY - 3.5f;
                Line(p, new Vector2(71f, y0), new Vector2(75f, y0 - 4f), whisker);
                Line(p, new Vector2(69f, y0 - 1f), new Vector2(71f, y0 - 6f), whisker);
            });
            return fish;
        }

        // ---------- Lac d'Annecy ----------

        /// <summary>Goujon : petit cylindre gris sable, ligne de taches bleu-noir sur le flanc, un barbillon au coin de la bouche, nageoires pointillées.</summary>
        private static DetailedFish Gudgeon()
        {
            var fin = C(0.80f, 0.74f, 0.56f);
            var ray = C(0.56f, 0.48f, 0.32f);
            var edge = C(0.92f, 0.88f, 0.72f);
            var dark = C(0.24f, 0.26f, 0.34f);
            var fish = new DetailedFish
            {
                Width = 96, Height = 34, CenterY = 15f,
                Upper = V((15, 2.4f), (24, 3.4f), (40, 6f), (56, 7.6f), (68, 7.6f), (80, 6f), (87, 3.6f), (91, 1.4f)),
                Lower = V((15, 2.4f), (24, 3.2f), (40, 5.2f), (56, 6f), (68, 5.8f), (80, 4.8f), (87, 3.6f), (91, 2f)),
                Back = C(0.46f, 0.42f, 0.30f), Flank = C(0.78f, 0.74f, 0.60f), Belly = C(0.96f, 0.94f, 0.88f), ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 16, Span = 9.5f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 81, EyeYOffset = 2.5f, EyeRadius = 1, Iris = C(0.90f, 0.74f, 0.34f),
                GillX = 72, GillStrength = 0.3f, MouthXStart = 86, MouthXEnd = 91, MouthYOffset = -1.5f, Seed = 3019,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 47, XFront = 59, HeightRear = 3f, HeightFront = 8f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 28, XFront = 36, HeightRear = 2f, HeightFront = 5f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 49, XFront = 56, HeightRear = 5f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 70, BaseYOffset = -3f, Length = 9, Width = 2.4f, Slope = 0.3f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add(Blotches(fish, dark, 0.75f, (20f, 0.45f, 1.5f), (28f, 0.45f, 1.8f), (36f, 0.45f, 2f), (44f, 0.45f, 2.2f), (52f, 0.45f, 2.2f), (60f, 0.45f, 2.1f), (68f, 0.46f, 1.9f)));
            fish.Details.Add(Spots(26, 18, 80, 0.02f, 0.3f, C(0.26f, 0.22f, 0.16f), null, 3029, 0.5f));
            fish.Overlays.Add((f, p) =>
            {
                TintFins(f, p, (x, y, c) => (x + y * 2) % 5 == 0 && (x < 14 || y > f.CenterY) ? Color.Lerp(c, C(0.30f, 0.24f, 0.18f), 0.8f) : c);
                Line(p, new Vector2(87f, f.CenterY - 4f), new Vector2(84f, f.CenterY - 7f), C(0.90f, 0.80f, 0.62f));
            });
            return fish;
        }

        /// <summary>Black-bass à grande bouche : vert bronze, bande noire dentelée le long du flanc, mâchoire fendue jusque derrière l'œil, dorsale en deux parties.</summary>
        private static DetailedFish LargemouthBass()
        {
            var fin = C(0.42f, 0.50f, 0.30f);
            var ray = C(0.24f, 0.30f, 0.16f);
            var edge = C(0.62f, 0.70f, 0.44f);
            var fish = new DetailedFish
            {
                Width = 110, Height = 48, CenterY = 21f,
                Upper = V((16, 3.6f), (25, 5f), (40, 9.5f), (56, 12.5f), (70, 13f), (82, 11.5f), (93, 8.5f), (101, 5f), (105, 2.2f)),
                Lower = V((16, 3.6f), (25, 5f), (40, 9f), (56, 11.5f), (70, 11.5f), (82, 10.8f), (93, 9.6f), (101, 7.6f), (106, 4.6f), (108, 1.6f)),
                Back = C(0.20f, 0.30f, 0.14f), Flank = C(0.52f, 0.62f, 0.34f), Belly = C(0.94f, 0.94f, 0.84f), FlankStart = 0.4f, BellyStart = 0.62f, ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 17, Span = 12.5f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 92, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.82f, 0.60f, 0.24f),
                GillX = 79, GillStrength = 0.35f, MouthXStart = 86, MouthXEnd = 108, MouthYOffset = -5f, MouthSlope = -0.2f, Seed = 3020,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 52, XFront = 72, HeightRear = 3f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 29, XFront = 50, HeightRear = 5f, HeightFront = 8f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 28, XFront = 43, HeightRear = 5f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 66, XFront = 73, HeightRear = 7f, HeightFront = 2f, Base = C(0.78f, 0.80f, 0.62f), Ray = C(0.54f, 0.58f, 0.40f), Edge = C(0.92f, 0.94f, 0.80f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 77, BaseYOffset = -3f, Length = 10, Width = 3f, Slope = 0.15f, Base = C(0.70f, 0.74f, 0.50f), Ray = C(0.46f, 0.50f, 0.30f), Edge = C(0.86f, 0.90f, 0.68f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float wide = 0.07f + 0.05f * Mathf.Abs(Mathf.Sin(x * 0.33f)) + 0.03f * Mathf.PerlinNoise(x * 0.8f, y * 0.8f);
                if (x < 88 && Mathf.Abs(t - 0.46f) < wide) return Color.Lerp(c, C(0.10f, 0.14f, 0.08f), 0.82f);
                return t < 0.34f && Mathf.PerlinNoise(x * 0.35f, y * 0.35f + 2f) > 0.62f ? Color.Lerp(c, C(0.12f, 0.18f, 0.08f), 0.5f) : c;
            });
            fish.Details.Add(Spots(30, 22, 78, 0.6f, 0.8f, C(0.34f, 0.40f, 0.22f), null, 3030, 0.2f));
            return fish;
        }
    }
}
