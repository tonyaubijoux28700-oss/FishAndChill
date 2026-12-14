using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La légende de la Côte des Squelettes, en pièces animées : un requin scie mort depuis longtemps, qui s'est rebâti un corps avec
    /// les épaves. De profil, tête à droite : crâne et scie d'os, coque de planches pourries trouée d'où sort un feu follet vert,
    /// voiles déchirées pour nageoires, ancre qui traîne, et une lanterne pendue devant lui pour attirer les navires.
    /// </summary>
    public static class WreckSharkArt
    {
        public const int Width = 470;
        public const int Height = 290;

        private static readonly Color Wood = C(84, 70, 58);
        private static readonly Color Grey = C(128, 116, 98);
        private static readonly Color Rot = C(30, 25, 27);
        private static readonly Color Moss = C(62, 82, 52);
        private static readonly Color Bone = C(212, 200, 166);
        private static readonly Color OldBone = C(120, 104, 82);
        private static readonly Color Cloth = C(146, 138, 120);
        private static readonly Color Stain = C(62, 58, 60);
        private static readonly Color Rust = C(134, 66, 36);
        private static readonly Color Ghost = C(104, 255, 168);
        private static readonly Color Abyss = C(8, 20, 20);
        private static readonly Color Ink = C(8, 8, 12);

        private const float Open = 34f;
        private const float JawHeading = -20f;
        private static readonly Vector2 Hinge = N(282, 112);
        private static readonly Vector2 EyeAt = N(308, 164);
        private static readonly Vector2 Fire = N(196, 138);
        private static readonly Vector2 Hook = N(384, 232);

        private static float Top(float x) => Curve(x, 64f, 150f, 100f, 157f, 140f, 171f, 190f, 189f, 230f, 198f, 262f, 201f, 290f, 198f, 312f, 188f, 332f, 173f, 352f, 163f);
        private static float Low(float x) => x > Hinge.x ? Lip(x) : Curve(x, 64f, 134f, 100f, 122f, 140f, 104f, 190f, 86f, 230f, 78f, 258f, 82f, 282f, 98f);
        private static float Lip(float x) => Curve(x, 282f, 114f, 306f, 121f, 330f, 130f, 352f, 142f);
        private static float SkullEdge(float y) => Curve(y, 78f, 272f, 100f, 264f, 130f, 256f, 160f, 258f, 184f, 264f, 204f, 276f);
        private static float SawMiddle(float x) => 152f + (x - 345f) * 0.05f;
        private static float SawHalf(float x) => Curve(x, 338f, 12f, 352f, 10.5f, 390f, 8.5f, 430f, 7f, 450f, 5.5f, 460f, 2f);

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            var p = new Color[Width, Height];

            // Le côté du fond, la queue et la dorsale.
            Sail(p, new[] { N(290, 96), N(296, 60), N(282, 22), N(262, 10), N(256, 42), N(252, 90) }, 0.5f, 3);
            Spar(p, N(288, 100), N(276, 8), 4f, 0.55f);
            Swing(p, "Voile du fond", N(286, 98), 12f, 90f, 0.6f, 0.7f, 0.9f);
            Sail(p, new[] { N(80, 146), N(58, 190), N(32, 252), N(10, 226), N(26, 180), N(40, 144) }, 0.95f, 5);
            Sail(p, new[] { N(78, 140), N(44, 138), N(20, 92), N(26, 52), N(52, 98) }, 0.86f, 7);
            Spar(p, N(84, 142), N(28, 260), 4.6f, 1f);
            Spar(p, N(84, 142), N(22, 44), 4f, 0.94f);
            Swing(p, "Queue", N(84, 142), 12f, 120f, 0.8f, 0.9f, 1.5f);
            Sail(p, new[] { N(214, 190), N(200, 236), N(186, 272), N(150, 250), N(116, 208), N(126, 176), N(170, 184) }, 1f, 9);
            Spar(p, N(212, 186), N(184, 284), 5f, 1f);
            Spar(p, N(196, 238), N(110, 206), 3.4f, 0.92f);
            Swing(p, "Grand-voile", N(204, 190), 5f, 90f, 0.9f, 0.9f, 0.5f);
            Sail(p, new[] { N(186, 90), N(176, 58), N(156, 38), N(150, 64), N(154, 98) }, 0.84f, 11);
            Spar(p, N(184, 94), N(152, 32), 3.2f, 0.86f);
            Swing(p, "Petite voile", N(176, 92), 8f, 60f, 0.8f, 0.8f, 2.2f);

            // La gueule : le fond et les dents du fond suivent la mâchoire (palais séparé, voir IpupiaraArt).
            Throat(p, true);
            Still(p, "Palais");
            Throat(p, false);
            for (int i = 0; i < 5; i++) Tooth(p, JawAt(N(16 + i * 10, 1)), JawWay(92f), 9f, 2.4f, 0.6f);
            JawMoves(p, "Gueule");

            for (int i = 0; i < 11; i++)
            {
                // Les dents de la scie, inégales, une ou deux cassées.
                float x = 352f + i * 9.8f, half = SawHalf(x), length = (i == 3 || i == 8 ? 0.45f : 1f) * (13f + 7f * Hash(i, 1, 951) - i * 0.5f);
                Tooth(p, N(x, SawMiddle(x) + half - 2f), N(0.3f, 1f), length, 3.4f, 1f);
                Tooth(p, N(x + 4f, SawMiddle(x) - half + 2f), N(0.3f, -1f), (i == 5 ? 0.4f : 1f) * (12f + 8f * Hash(i, 2, 951) - i * 0.5f), 3.4f, 0.82f);
            }

            for (int i = 0; i < 7; i++) Tooth(p, N(292 + i * 8.6f, Lip(292 + i * 8.6f) + 2f), N(0.1f, -1f), i == 2 ? 17f : 9f + 6f * Hash(i, 3, 951), 3f, 1f);
            for (int i = 0; i < 17; i++) Tooth(p, N(96 + i * 10.4f, Top(96 + i * 10.4f) - 3f), N(-0.55f, 1f), 9f + 6f * Hash(i, 4, 951), 3.2f, 0.86f);
            Hull(p);
            Saw(p);
            Skull(p);
            Ribs(p);
            Chain(p, N(106, 158), N(124, 116), 4f);
            Chain(p, N(118, 161), N(136, 110), 4f);
            Still(p, "Coque");
            Wisps(p);
            Eye(p);

            Anchor(p);
            for (int i = 0; i < 6; i++) Tooth(p, JawAt(N(12 + i * 9, 1)), JawWay(95f), i == 4 ? 17f : 9f + 5f * Hash(i, 5, 951), 3f, 1f);
            LowerJaw(p);
            JawMoves(p, "Mâchoire");

            Sail(p, new[] { N(252, 98), N(252, 62), N(232, 24), N(206, 8), N(202, 36), N(206, 66), N(216, 96) }, 1.06f, 13);
            Spar(p, N(250, 102), N(212, 2), 4.8f, 1.06f);
            Spar(p, N(236, 100), N(200, 48), 3f, 1f);
            Swing(p, "Voile", N(242, 100), 14f, 96f, 0.6f, 0.7f, 0f);

            Lantern(p);
            PrehistoricArt.Body(p, 300f, 13f, 3f, 2.2f, 2f, Ink, 0.62f);
            PixelArt.SelectiveOutline(p, Ink, 0.62f);
            return p;
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }

        // =====================================================================
        // La coque
        // =====================================================================

        /// <summary>Bois pourri : veines en long, noeuds, mousse et taches. <paramref name="along"/> suit le fil.</summary>
        private static Color Plank(float along, float across, float x, float y, float light, int seed)
        {
            float grain = Mathf.PerlinNoise(along * 0.06f + seed * 3f, across * 0.9f + seed) - 0.5f, fine = Mathf.PerlinNoise(along * 0.2f, across * 2.2f + seed * 5f) - 0.5f;
            Color c = Color.Lerp(Wood, Hash(seed, 1, 953) > 0.5f ? Grey : Rot, 0.12f + 0.4f * Hash(seed, 2, 953));
            light += grain * 0.6f + fine * 0.4f;
            if (Mathf.Abs(fine) < 0.03f) light -= 0.24f;
            float moss = Mathf.PerlinNoise(x * 0.06f + 40f, y * 0.07f + 8f);
            if (moss > 0.6f) c = Color.Lerp(c, Moss, Mathf.InverseLerp(0.6f, 0.78f, moss) * 0.75f);
            float wet = Mathf.PerlinNoise(x * 0.08f + 4f, y * 0.02f + 60f);
            if (wet < 0.36f) c = Color.Lerp(c, Rot, Mathf.InverseLerp(0.36f, 0.2f, wet) * 0.7f);
            return Shade(c, Mathf.Max(0.16f, light));
        }

        private static bool Hole(float x, float y, float v, out float rim)
        {
            // Deux grandes brèches aux bords cassés, et des planches manquantes.
            float jag = 5f * (Hash(Mathf.FloorToInt(y / 4f), 3, 955) - 0.5f) * 2f;
            float big = Mathf.Sqrt(Mathf.Pow((x + jag - 190f) / 38f, 2f) + Mathf.Pow((y - 136f) / 25f, 2f)), small = Mathf.Sqrt(Mathf.Pow((x + jag - 122f) / 15f, 2f) + Mathf.Pow((y - 142f) / 9f, 2f));
            rim = Mathf.Min(big, small + 0.02f) - 1f;
            return rim < 0f;
        }

        private static void Hull(Color[,] p)
        {
            const float strakes = 9f;
            for (int x = 64; x <= 284; x++)
            {
                float top = Top(x), low = x > Hinge.x ? 98f : Low(x);
                for (int y = Mathf.CeilToInt(low); y <= top; y++)
                {
                    if (x > SkullEdge(y) + 6f) continue;
                    float v = (y - low) / Mathf.Max(1f, top - low), at = v * strakes, across = Mathf.Repeat(at, 1f);
                    int row = Mathf.FloorToInt(at), joint = Mathf.FloorToInt((x + row * 29f) / 58f);
                    float along = Mathf.Repeat(x + row * 29f, 58f), light = 0.6f + 0.5f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.66f);
                    if (Hole(x, y, v, out float rim))
                    {
                        p[x, y] = Solid(Inside(x, y, v));
                        continue;
                    }

                    // Chaque planche déborde un peu sur la suivante : arête claire en haut, ombre dessous.
                    if (across > 0.82f) light += 0.28f; else if (across < 0.16f) light -= 0.45f;
                    if (along < 1.6f) light -= 0.5f;
                    Color c = Plank(x + row * 40f, across, x, y, light, row * 13 + joint);
                    bool nail = (Mathf.Abs(along - 5f) < 1.2f || Mathf.Abs(along - 53f) < 1.2f) && Mathf.Abs(across - 0.5f) < 0.16f;
                    if (nail) c = across > 0.5f ? Shade(Rust, 1.4f) : Shade(Rust, 0.6f);
                    if (rim < 0.07f) c = Color.Lerp(c, Grey, 0.6f);
                    // Le feu du dedans éclaire le tour de la brèche et filtre entre les planches.
                    if (rim < 0.3f) c = Color.Lerp(c, Ghost, 0.22f * Mathf.InverseLerp(0.3f, 0f, rim));
                    if (across < 0.12f && x > 150f && x < 246f) c = Color.Lerp(c, Ghost, 0.34f * Mathf.PerlinNoise(x * 0.12f, row * 4f));
                    if (Mathf.Abs(top - y) < 1.6f) c = Shade(c, 1.2f);
                    p[x, y] = Solid(c);
                }
            }

            // Bernacles.
            for (int i = 0; i < 20; i++)
            {
                float x = 88f + 160f * Hash(i, 1, 957), v = Hash(i, 2, 957), y = Mathf.Lerp(Low(x), Top(x), v * v * 0.8f + 0.04f), r = 1.4f + 2f * Hash(i, 3, 957);
                if (Hole(x, y, 0f, out _)) continue;
                Disc(p, x, y, r + 0.9f, Ink);
                Disc(p, x, y, r, C(168, 162, 142));
                Disc(p, x, y, r * 0.4f, Ink);
            }
        }

        /// <summary>Le dedans de la coque : noir, l'échine et les côtes du requin mort, et le feu follet.</summary>
        private static Color Inside(float x, float y, float v)
        {
            float far = Vector2.Distance(new Vector2(x * 0.8f, y), new Vector2(Fire.x * 0.8f, Fire.y)), shine = Mathf.Clamp01(1f - far / 40f), smoke = Mathf.PerlinNoise(x * 0.09f, y * 0.06f + 14f);
            Color c = Color.Lerp(Abyss, Shade(Ghost, 0.5f), shine * shine * (0.5f + smoke * 0.8f));
            float rib = Mathf.Repeat((x + 20f * Mathf.Sin(v * 2.6f)) / 13f, 1f);
            if (rib < 0.26f && v < 0.57f) c = Shade(Color.Lerp(OldBone, Ghost, shine * 0.5f), rib < 0.08f ? 1.3f : 0.8f);
            float spine = Mathf.Abs(v - 0.59f);
            if (spine < 0.05f) c = Shade(Color.Lerp(Bone, Ghost, shine * 0.4f), Mathf.Repeat(x / 8f, 1f) < 0.2f ? 0.35f : 0.9f - spine * 6f);
            float flame = Mathf.Abs(x - Fire.x + 3f * Mathf.Sin(y * 0.3f)) / Mathf.Max(0.5f, Curve(y, 116f, 1f, 122f, 7f, 132f, 9f, 144f, 5f, 160f, 0.5f));
            if (y > 115f && y < 160f && flame < 1f) c = Color.Lerp(C(236, 255, 240), Ghost, flame);
            return c;
        }

        /// <summary>Les côtes du requin, refermées comme des agrafes par-dessus la coque.</summary>
        private static void Ribs(Color[,] p)
        {
            for (int i = 0; i < 5; i++)
            {
                float x0 = 148f + i * 25f;
                for (float k = 0f; k <= 1f; k += 0.003f)
                {
                    if (i % 2 == 1 && k > 0.5f && k < 0.62f) continue;   // côte cassée
                    float x = x0 + 13f * Mathf.Sin(k * 2.8f) - 6f * k, v = 1f - k * (0.72f + 0.16f * Hash(i, 1, 959)), y = Mathf.Lerp(Low(x), Top(x), v), r = Mathf.Lerp(3.6f, 0.8f, k * k);
                    for (float s = -r - 1f; s <= r + 1f; s += 0.5f)
                        Dot(p, N(x + s, y), Mathf.Abs(s) > r ? Ink : Solid(Shade(Color.Lerp(Bone, OldBone, k * 0.6f + Mathf.PerlinNoise(k * 12f, i) * 0.3f), 1f - 0.26f * s / r)));
                }
            }
        }

        private static void Wisps(Color[,] p)
        {
            for (int tongue = 0; tongue < 2; tongue++)
            {
                for (int i = 0; i < 4 - tongue; i++)
                for (float k = 0f; k <= 1f; k += 0.01f)
                {
                    float high = 34f + 20f * Hash(i, tongue, 961), x = 162f + i * 18f + tongue * 9f - 7f * k * k + 2.2f * k * Mathf.Sin(k * 7f + i * 2f), r = 6f * Mathf.Pow(1f - k, 0.8f) * Mathf.Sin(Mathf.Clamp01(k * 2.6f) * Mathf.PI * 0.5f), y = 130f + 12f * Hash(i, tongue, 965) + k * high;
                    for (float s = -r; s <= r; s += 0.5f) Dot(p, N(x + s, y), Solid(Color.Lerp(C(220, 255, 232), Shade(Ghost, 0.8f), Mathf.Abs(s) / Mathf.Max(0.5f, r) * 0.6f + k * 0.5f)));
                }

                BeastCutter.Active?.Cut(p, new BeastPart { Name = "Feu follet " + (tongue + 1), Move = BeastMove.Spark, Pivot = Fire, Phase = tongue * 3.1f, Flex = 0.8f, Rate = 1f });
            }
        }

        // =====================================================================
        // Le crâne et la scie
        // =====================================================================

        private static Color BoneSkin(float x, float y, float light, float old)
        {
            float cloud = Mathf.PerlinNoise(x * 0.07f + 11f, y * 0.08f + 3f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.3f, y * 0.3f + 50f) - 0.5f;
            Color c = Color.Lerp(Bone, OldBone, Mathf.Clamp01(old + cloud * 1.1f));
            if (cloud > 0.14f) c = Color.Lerp(c, Moss, 0.3f);
            if (Hash((int)x / 2, (int)y / 2, 963) < 0.05f) light -= 0.28f;
            float crack = Mathf.Abs(Mathf.PerlinNoise(x * 0.06f + grain * 0.4f + 70f, y * 0.07f + x * 0.011f + 21.3f) - 0.42f);
            if (crack < 0.008f) light *= 0.36f; else if (crack < 0.018f) light += 0.12f;
            return Shade(c, Mathf.Max(0.16f, light + grain * 0.22f));
        }

        private static void Skull(Color[,] p)
        {
            for (int x = 254; x <= 352; x++)
            for (int y = 78; y <= 204; y++)
            {
                float low = x > Hinge.x ? Lip(x) : Curve(x, 254f, 120f, 270f, 104f, 282f, 98f), top = Top(x), back = x - SkullEdge(y) - 3f * Mathf.Sin(y * 0.4f);
                if (y < low || y > top || back < 0f) continue;
                float v = (y - low) / Mathf.Max(1f, top - low), light = 0.66f + 0.46f * Mathf.Sin(v * Mathf.PI * 0.68f);
                if (back < 2.4f) light += 0.34f;
                if (top - y < 2.5f) light += 0.16f;
                // Orbite, fosse de la joue, arête de la pommette.
                float socket = Vector2.Distance(N(x, y), EyeAt);
                float cheek = Mathf.Sqrt(Mathf.Pow((x - 284f) / 11f, 2f) + Mathf.Pow((y - 142f - (x - 284f) * 0.3f) / 14f, 2f));
                if (socket < 27f) light -= 0.5f * Mathf.InverseLerp(27f, 18f, socket);
                Color c = BoneSkin(x, y, light, 0.3f);
                if (cheek < 1f) c = Color.Lerp(Abyss, Shade(Ghost, 0.45f), Mathf.Clamp01(1f - cheek) * 0.6f);
                else if (cheek < 1.2f) c = Shade(c, y > 142f ? 0.6f : 1.25f);
                float nose = Mathf.Sqrt(Mathf.Pow((x - 338f) / 5f, 2f) + Mathf.Pow((y - 156f) / 2.6f, 2f));
                if (nose < 1f) c = Abyss;
                // Gencive sèche et racines des dents.
                if (x > Hinge.x + 4f && y - low < 7f) c = Shade(c, Mathf.Repeat((x - 292f) / 8.6f + 0.5f, 1f) < 0.3f ? 0.55f : y - low < 2f ? 0.7f : 1.08f);
                p[x, y] = Solid(c);
            }
        }

        private static void Saw(Color[,] p)
        {
            for (int x = 338; x <= 460; x++)
            {
                float half = SawHalf(x), middle = SawMiddle(x);
                // Le bout est cassé net, en biais.
                for (int y = Mathf.CeilToInt(middle - half); y <= middle + half; y++)
                {
                    if (x > 454f + (y - middle) * 0.9f) continue;
                    float f = (y - middle) / half, light = 0.86f + 0.26f * f;
                    if (Mathf.Abs(f) < 0.14f) light += f > 0f ? -0.34f : 0.2f;   // la gouttière du milieu
                    if (Mathf.Abs(f) > 0.8f) light += f > 0f ? 0.2f : -0.24f;
                    Color c = BoneSkin(x, y, light, 0.2f + 0.3f * Mathf.InverseLerp(380f, 340f, x));
                    // Encoches et vieux sang brun vers le bout.
                    float stain = Mathf.PerlinNoise(x * 0.07f + 5f, y * 0.12f) + Mathf.InverseLerp(390f, 455f, x) * 0.24f;
                    if (stain > 0.7f) c = Color.Lerp(c, C(88, 30, 24), 0.65f);
                    p[x, y] = Solid(c);
                }
            }
        }

        private static void Tooth(Color[,] p, Vector2 root, Vector2 way, float length, float wide, float dim)
        {
            way = way.normalized;
            var side = new Vector2(-way.y, way.x);
            for (int pass = 0; pass < 2; pass++)
            for (float k = -0.1f; k <= 1f; k += 0.4f / length)
            {
                float r = wide * Mathf.Pow(1f - Mathf.Max(0f, k), 0.8f) + (pass == 0 ? 1f : 0f);
                for (float s = -r; s <= r; s += 0.4f)
                {
                    float f = s * (side.x < 0f ? -1f : 1f) / Mathf.Max(0.5f, r);
                    Dot(p, root + way * (k * length) + side * s, pass == 0 ? Ink : Solid(Shade(Color.Lerp(OldBone, Bone, 0.3f + k), dim * (0.98f - 0.26f * f))));
                }
            }
        }

        // =====================================================================
        // La mâchoire, dessinée ouverte
        // =====================================================================

        private static Vector2 JawWay(float degrees) => N(Mathf.Cos((JawHeading + degrees) * Mathf.Deg2Rad), Mathf.Sin((JawHeading + degrees) * Mathf.Deg2Rad));
        private static Vector2 JawAt(Vector2 q) => Hinge + JawWay(0f) * q.x + JawWay(90f) * q.y;

        private static void JawMoves(Color[,] p, string name) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = name, Move = BeastMove.Jaw, Pivot = Hinge, Amount = -Open - 4f, Rest = Open, Flex = 1f });

        private static float JawTop(float u) => Curve(u, -16f, 8f, -6f, 8f, 4f, 1f, 40f, 1f, 58f, 3f, 68f, 8f);
        private static float JawLow(float u) => Curve(u, -16f, -4f, -8f, -14f, 6f, -17f, 30f, -14f, 50f, -11f, 62f, -6f, 68f, 4f);

        private static void LowerJaw(Color[,] p)
        {
            for (float u = -16f; u <= 68f; u += 0.5f)
            for (float w = JawLow(u); w <= JawTop(u); w += 0.5f)
            {
                // Une fente entre les deux os, à l'arrière.
                float gap = Mathf.Sqrt(Mathf.Pow((u - 10f) / 11f, 2f) + Mathf.Pow((w + 7f) / 3.6f, 2f));
                Vector2 at = JawAt(N(u, w));
                float v = (w - JawLow(u)) / Mathf.Max(1f, JawTop(u) - JawLow(u)), light = 0.62f + 0.46f * v;
                if (gap < 1.4f) light -= 0.2f;
                if (u > 6f && JawTop(u) - w < 5f && Mathf.Repeat((u - 12f) / 9f + 0.5f, 1f) < 0.3f) light -= 0.3f;
                Dot(p, at, gap < 1f ? Abyss : Solid(BoneSkin(Mathf.Round(at.x), Mathf.Round(at.y), light, 0.34f)));
            }
        }

        private static void Throat(Color[,] p, bool palate)
        {
            const float seam = Open * 0.46f;
            for (float u = 0f; u <= 64f; u += 0.5f)
            for (float a = palate ? seam - 4f : 0f; a <= (palate ? Open + 4f : seam); a += 0.4f)
            {
                float middle = Mathf.Abs(a / Open - 0.46f) * 2f, reach = Mathf.Lerp(32f, 62f, Mathf.Pow(Mathf.Min(1f, middle), 2.4f));
                if (u > reach) continue;
                float shine = Mathf.Clamp01(1f - u / 40f), smoke = Mathf.PerlinNoise(a * 0.2f, u * 0.1f);
                Dot(p, Hinge + JawWay(a) * u, Solid(Color.Lerp(Abyss, Shade(Ghost, 0.75f), shine * shine * (0.4f + smoke * 0.7f))));
            }
        }

        // =====================================================================
        // Les voiles, les espars, la chaîne
        // =====================================================================

        /// <summary>Une voile en loques : laizes cousues, plis, taches, rapiéçages, trous et bord effiloché.</summary>
        private static void Sail(Color[,] p, Vector2[] outline, float dim, int seed)
        {
            var shape = new List<Vector2>();
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Length], out2 = new Vector2(b.y - a.y, a.x - b.x).normalized;
                for (float k = 0f; k < 1f; k += 0.125f) shape.Add(Vector2.Lerp(a, b, k) + (k > 0f ? out2 * ((Hash(i, (int)(k * 8f), 971 + seed) - 0.5f) * 8f) : Vector2.zero));
            }

            shape.Add(shape[0]);
            Vector2 root = outline[0], way = (outline[2] - root).normalized, side = new Vector2(-way.y, way.x);
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                var q = new Vector2(x, y);
                float edge = AquiNearest(shape, q, out _), far = Vector2.Distance(q, root), along = Vector2.Dot(q - root, way), across = Vector2.Dot(q - root, side);
                float hole = Mathf.PerlinNoise(x * 0.085f + seed * 5f, y * 0.085f + seed) + Mathf.Clamp01(1f - edge / 9f) * 0.1f;
                if (hole > 0.77f && far > 26f) continue;
                float rag = Mathf.PerlinNoise(across * 0.5f + seed, along * 0.04f);
                if (far > 40f && edge < 7f * (rag - 0.35f)) continue;

                // Les plis partent de l'attache.
                float fold = Mathf.Sin(Mathf.Atan2(y - root.y, x - root.x) * 17f + seed + Mathf.PerlinNoise(x * 0.03f, y * 0.03f) * 3f);
                float cloud = Mathf.PerlinNoise(x * 0.05f + seed, y * 0.05f + 9f), weave = Hash(x, y, 973) - 0.5f, light = 0.82f + 0.24f * fold + weave * 0.12f;
                Color c = Color.Lerp(Cloth, Stain, Mathf.Clamp01((cloud - 0.3f) * 1.5f + (far > 60f ? 0.12f : 0f)));
                float seamAt = Mathf.Repeat(along / 19f, 1f);
                if (seamAt < 0.06f) light -= 0.34f; else if (seamAt < 0.13f && Mathf.Repeat(across / 4f, 1f) < 0.5f) light += 0.24f;
                // Rapiéçages cousus à gros points.
                int px = Mathf.FloorToInt(along / 23f), py = Mathf.FloorToInt(across / 21f);
                if (Hash(px, py, 975 + seed) > 0.78f)
                {
                    float fx = Mathf.Repeat(along, 23f), fy = Mathf.Repeat(across, 21f);
                    if (fx > 4f && fx < 19f && fy > 4f && fy < 17f)
                    {
                        c = Color.Lerp(c, C(98, 60, 48), 0.6f);
                        if ((fx < 5.4f || fx > 17.6f || fy < 5.4f || fy > 15.6f) && Mathf.Repeat(fx + fy, 4f) < 2f) light += 0.5f;
                    }
                }

                if (Mathf.PerlinNoise(x * 0.06f + 33f, y * 0.06f + seed) > 0.66f) c = Color.Lerp(c, Moss, 0.4f);
                if (edge < 1.4f || hole > 0.735f && far > 26f) light -= 0.36f;
                p[x, y] = Solid(Shade(c, Mathf.Max(0.2f, light * dim)));
            }
        }

        /// <summary>Un espar : un bout de mât cassé, cerclé de cordage.</summary>
        private static void Spar(Color[,] p, Vector2 a, Vector2 b, float wide, float dim)
        {
            Vector2 way = (b - a).normalized, side = new Vector2(-way.y, way.x);
            if (side.y < 0f) side = -side;
            float length = Vector2.Distance(a, b);
            for (int pass = 0; pass < 2; pass++)
            for (float k = 0f; k <= length; k += 0.4f)
            {
                float t = k / length, r = Mathf.Lerp(wide, wide * 0.55f, t);
                bool rope = Mathf.Repeat(k + 9f, 34f) < 6f;
                if (rope) r += 1f;
                float outer = r + (pass == 0 ? 1f : 0f);
                for (float s = -outer; s <= outer; s += 0.4f)
                {
                    // Le bout est cassé en éclisses.
                    if (length - k < 9f * Hash(Mathf.FloorToInt(s + 20f), (int)wide, 977)) continue;
                    Vector2 at = a + way * k + side * s;
                    float f = s / Mathf.Max(0.5f, r), light = 0.86f + 0.4f * f;
                    Color c = rope ? Shade(C(146, 120, 80), light * (Mathf.Repeat(k + s * 0.8f, 2.6f) < 1f ? 0.6f : 1.1f)) : Plank(k, f, at.x, at.y, light, 7);
                    Dot(p, at, pass == 0 ? Ink : Solid(Shade(c, dim)));
                }
            }
        }

        private static void Chain(Color[,] p, Vector2 a, Vector2 b, float size)
        {
            float length = Vector2.Distance(a, b);
            Vector2 way = (b - a) / length, side = new Vector2(-way.y, way.x);
            int links = Mathf.RoundToInt(length / (size * 1.5f));
            for (int i = 0; i < links; i++)
            {
                Vector2 c = a + way * ((i + 0.5f) * length / links);
                bool flat = i % 2 == 0;
                for (float u = -size - 1f; u <= size + 1f; u += 0.5f)
                for (float w = -size; w <= size; w += 0.5f)
                {
                    float wide = flat ? size * 0.74f : size * 0.34f, r = Mathf.Sqrt(u * u / (size * size) + w * w / (wide * wide));
                    if (r > 1.28f || flat && r < 0.5f) continue;
                    Vector2 at = c + way * u + side * w;
                    Dot(p, at, r > 1f || flat && r < 0.62f ? Ink : Solid(Shade(Color.Lerp(Rust, C(98, 92, 92), Mathf.PerlinNoise(at.x * 0.3f, at.y * 0.3f)), 0.9f + 0.4f * w / wide)));
                }
            }
        }

        private static void Anchor(Color[,] p)
        {
            Vector2 hook = N(130, 110), ring = N(122, 74);
            Chain(p, hook, ring, 3.6f);
            void Bar(Vector2 a, Vector2 b, float r0, float r1)
            {
                for (int pass = 0; pass < 2; pass++)
                for (float k = 0f; k <= 1f; k += 0.01f)
                {
                    float r = Mathf.Lerp(r0, r1, k) + (pass == 0 ? 1f : 0f);
                    Vector2 at = Vector2.Lerp(a, b, k);
                    for (float x = -r; x <= r; x += 0.5f)
                    for (float y = -r; y <= r; y += 0.5f)
                        if (x * x + y * y <= r * r) Dot(p, at + N(x, y), pass == 0 ? Ink : Solid(Shade(Color.Lerp(Rust, C(92, 88, 92), Mathf.PerlinNoise((at.x + x) * 0.2f, (at.y + y) * 0.2f + 8f)), 0.85f + 0.3f * (y - x) / r)));
                }
            }

            Vector2 foot = N(114, 30), side = N(0.98f, -0.18f);
            Bar(ring, foot, 2.4f, 3f);
            Bar(N(119, 66) - side * 11f, N(119, 66) + side * 11f, 1.8f, 1.8f);
            foreach (float way in new[] { -1f, 1f })
            {
                Vector2 elbow = foot + side * (way * 13f) + N(0, 5), tip = foot + side * (way * 19f) + N(0, 17);
                Bar(foot, elbow, 3f, 2.6f);
                Bar(elbow, tip, 2.6f, 1f);
                Bar(tip + N(-way * 6f, -3f), tip, 2.2f, 0.8f);
            }

            Swing(p, "Ancre", hook, 11f, 84f, 0.3f, 0.5f, 2.6f);
        }

        // =====================================================================
        // L'oeil et la lanterne
        // =====================================================================

        private static void Eye(Color[,] p)
        {
            for (int x = -18; x <= 18; x++)
            for (int y = -18; y <= 18; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y * 1.15f) * (1f + 0.06f * Mathf.Sin(Mathf.Atan2(y, x) * 5f + 1f));
                if (r > 16.6f) continue;
                float smoke = Mathf.PerlinNoise(x * 0.2f + 9f, y * 0.14f + 3f), shine = Mathf.Clamp01(1f - r / 14f);
                Color c = Color.Lerp(Abyss, Shade(Ghost, 0.6f), shine * (0.5f + smoke));
                // La flamme qui lui sert d'oeil.
                float flame = Mathf.Sqrt(x * x * 1.1f + (y + 1f) * (y + 1f) * (y > 0 ? 0.6f : 1.3f));
                if (flame < 8.4f) c = Color.Lerp(C(228, 255, 236), Ghost, Mathf.InverseLerp(1f, 8f, flame));
                Dot(p, EyeAt + N(x, y), Solid(c));
            }

            Still(p, "Oeil");
            for (float y = -5.5f; y <= 6.5f; y += 0.5f)
            {
                float half = 2f * (1f - y * y / 44f);
                for (float x = -half; x <= half; x += 0.5f) Dot(p, EyeAt + N(x, y), Abyss);
            }

            EyeMoves(p, EyeAt, 15f, 14f, Abyss);

            // L'arcade d'os, en visière.
            List<Vector2> brow = AquiSmooth(new[] { N(286, 180), N(300, 188), N(320, 182), N(336, 166), N(322, 171), N(304, 176), N(286, 180) });
            for (int x = 282; x < 340; x++)
            for (int y = 160; y < 192; y++)
                if (AquiInside(brow, x, y)) p[x, y] = AquiNearest(brow, N(x, y), out _) < 1f ? Ink : Solid(BoneSkin(x, y, 0.8f + 0.4f * Mathf.InverseLerp(170f, 186f, y), 0.2f));
            Still(p, "Arcade");
        }

        /// <summary>La lanterne de naufrageur, pendue à un espar planté dans le crâne.</summary>
        private static void Lantern(Color[,] p)
        {
            Spar(p, N(290, 192), N(336, 226), 4.4f, 1f);
            Spar(p, N(332, 224), N(394, 235), 3.2f, 1f);
            Still(p, "Potence");
            for (float k = 0f; k <= 14f; k += 0.5f) Dot(p, Hook + N(0.8f * Mathf.Sin(k), -k), C(146, 120, 80));
            Vector2 c = Hook + N(0, -29);
            for (int x = -12; x <= 12; x++)
            for (int y = -17; y <= 18; y++)
            {
                float half = y > 10 ? Mathf.Lerp(9f, 1.5f, (y - 10f) / 7f) : y < -12 ? 10f : 7.4f + 1.4f * Mathf.Cos(y * 0.12f);
                if (Mathf.Abs(x) > half + 1f || y < -16 || y > 17) continue;
                Color q;
                if (Mathf.Abs(x) > half || y == -16 || y == 17) q = Ink;
                else if (y > 8 || y < -11) q = Shade(Color.Lerp(Rust, C(86, 92, 84), Mathf.PerlinNoise(x * 0.3f + 5f, y * 0.3f)), 1f - 0.04f * x);
                else if (Mathf.Abs(Mathf.Abs(x) - 5.5f) < 0.8f || y == 8 || y == -11) q = C(48, 40, 38);
                else
                {
                    float flame = Mathf.Sqrt(x * x * 1.6f + (y + 3f) * (y + 3f) * (y > -3 ? 0.4f : 1.4f));
                    q = Color.Lerp(C(236, 255, 240), Color.Lerp(Ghost, Shade(Ghost, 0.45f), Mathf.InverseLerp(5f, 12f, flame)), Mathf.InverseLerp(1f, 5f, flame));
                }

                Dot(p, c + N(x, y), Solid(q));
            }

            Swing(p, "Lanterne", Hook, 13f, 46f, 0.1f, 0.3f, 1.2f);
        }
    }
}
