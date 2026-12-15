using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Rannamaari, le démon de la mer des Maldives, en pièces animées. Dans la légende, il montait de l'horizon les nuits de pleine
    /// lune « comme un navire couvert de lumières » : ici, ces lumières sont des yeux. De profil, tête à droite : long corps noir
    /// aux reflets violets, deux rangées d'yeux dorés le long des flancs (ils clignent chacun à leur tour), gueule de poisson-vipère
    /// aux crocs de verre trop longs pour se fermer, cornes noires recourbées, crête en lambeaux aux pointes qui luisent, barbillon
    /// portant un appât, queue en ruban.
    /// </summary>
    public static class RannamaariDemonArt
    {
        public const int Width = 470;
        public const int Height = 290;

        private static readonly Color Skin = C(24, 21, 36);
        private static readonly Color Sheen = C(78, 58, 120);
        private static readonly Color Rim = C(126, 140, 200);
        private static readonly Color Belly = C(12, 10, 18);
        private static readonly Color Gold = C(255, 200, 86);
        private static readonly Color Ember = C(240, 128, 40);
        private static readonly Color Pale = C(255, 244, 200);
        private static readonly Color Glass = C(214, 224, 236);
        private static readonly Color Horn = C(40, 34, 46);
        private static readonly Color HornTip = C(196, 182, 160);
        private static readonly Color Abyss = C(10, 4, 10);
        private static readonly Color Ink = C(6, 5, 10);

        private const float Open = 34f;
        private const float JawHeading = -29f;
        private static readonly Vector2 Hinge = N(326, 140);
        private static readonly Vector2 EyeAt = N(394, 170);

        private static float Mid(float x) => Curve(x, 0f, 130f, 60f, 124f, 140f, 136f, 220f, 150f, 290f, 156f, 340f, 153f, 400f, 149f, 456f, 148f);
        private static float Half(float x) => Curve(x, 0f, 2f, 40f, 6f, 110f, 18f, 190f, 32f, 260f, 42f, 310f, 46f, 350f, 45f, 392f, 37f, 430f, 25f, 456f, 10f);
        private static float Top(float x) => Mid(x) + Half(x);
        private static float Low(float x) => Mid(x) - Half(x) * 0.9f;
        private static float Lip(float x) => Curve(x, 326f, 140f, 380f, 142f, 430f, 145f, 456f, 148f);

        /// <summary>Les yeux des flancs : centre, taille, et le groupe qui cligne ensemble.</summary>
        private static readonly List<(Vector2 At, float R, int Group)> Eyes = FlankEyes();

        private static List<(Vector2, float, int)> FlankEyes()
        {
            var eyes = new List<(Vector2, float, int)>();
            int n = 0;
            for (float x = 112f; x <= 292f; x += 22.5f)
            {
                eyes.Add((N(x, Mid(x) + Half(x) * 0.36f), Mathf.Clamp(Half(x) * 0.2f, 3f, 8.4f), n++ % 3));
                float lowX = x + 12f;
                if (lowX < 290f) eyes.Add((N(lowX, Mid(lowX) - Half(lowX) * 0.4f), Mathf.Clamp(Half(lowX) * 0.17f, 3f, 7.4f), n++ % 3));
            }

            return eyes;
        }

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            var p = new Color[Width, Height];

            // Derrière : la crête, la queue en ruban.
            Crest(p, 152f, 238f, 7);
            Swing(p, "Crête du fond", N(196, Top(196)), 7f, 70f, 0.8f, 0.8f, 1.4f);
            Crest(p, 236f, 330f, 3);
            Swing(p, "Crête", N(284, Top(284)), 6f, 70f, 0.7f, 0.8f, 0.6f);
            Fan(p, N(70, 126), 124f, 236f, 9, k => 78f - 22f * Mathf.Sin(k * Mathf.PI), 18f, 11, 0.95f);
            Swing(p, "Queue", N(96, 126), 14f, 100f, 0.9f, 0.9f, 1.8f);

            // La gueule : le fond et les dents du fond suivent la mâchoire (palais séparé).
            Throat(p, true);
            Still(p, "Palais");
            Throat(p, false);
            for (int i = 0; i < 6; i++) Tooth(p, JawAt(N(18 + i * 10, 1)), JawWay(94f), 8f, 2.2f, 0.55f);
            JawMoves(p, "Gueule");

            // Les crocs du haut, plantés sous la lèvre.
            for (int i = 0; i < 12; i++)
            {
                float x = 338f + i * 9.6f, length = i == 3 ? 36f : i == 10 ? 30f : i == 7 ? 22f : 9f + 6f * Hash(i, 1, 981);
                Tooth(p, N(x, Lip(x) + 3f), N(-0.16f, -1f), length, i == 3 || i == 10 ? 3.6f : 2.6f, 1f);
            }

            Hide(p);
            Horns(p);
            Still(p, "Corps");

            for (int group = 0; group < 3; group++)
            {
                foreach ((Vector2 at, float r, int g) in Eyes)
                    if (g == group) OpenEye(p, at, r, 0.8f);
                BeastCutter.Active?.Cut(p, new BeastPart { Name = "Yeux " + (group + 1), Move = BeastMove.Spark, Pivot = N(210, 150), Phase = group * 2.1f, Flex = 0.9f, Rate = 0.5f });
            }

            Eye(p);
            Fin(p);

            Barbel(p);
            for (int i = 0; i < 8; i++)
            {
                float u = 22f + i * 12f, length = i == 6 ? 42f : i == 7 ? 34f : i == 4 ? 20f : 8f + 5f * Hash(i, 2, 981);
                Tooth(p, JawAt(N(u, JawTop(u) - 2f)), JawWay(98f + i), length, i >= 6 ? 3.6f : 2.4f, 1f);
            }

            LowerJaw(p);
            JawMoves(p, "Mâchoire");

            PrehistoricArt.Body(p, 330f, 16f, 3f, 2.2f, 2f, Ink, 0.62f);
            PixelArt.SelectiveOutline(p, Ink, 0.62f);
            return p;
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }

        // =====================================================================
        // La peau
        // =====================================================================

        /// <summary>Peau noire : reflets violets qui ondulent, petites écailles, lueur dorée autour des yeux.</summary>
        private static Color SkinAt(float x, float y, float v)
        {
            float light = 0.34f + 1.05f * Mathf.Pow(v, 1.4f), sheen = Mathf.PerlinNoise(x * 0.03f + 3f, y * 0.05f + x * 0.01f);
            Color c = Color.Lerp(Belly, Skin, Mathf.Clamp01(v * 1.6f));
            c = Color.Lerp(c, Sheen, Mathf.Clamp01((sheen - 0.48f) * 2.2f) * (0.3f + 0.5f * v));

            // Écailles en écailles de poisson : un arc sombre en bas de chacune.
            int row = Mathf.FloorToInt(y / 6f);
            float across = Mathf.Repeat(x / 7f + row * 0.5f, 1f) - 0.5f, down = Mathf.Repeat(y / 6f, 1f) - across * across * 1.4f;
            if (down < 0.18f) light -= 0.22f; else if (down > 0.78f) light += 0.12f;
            if (Mathf.PerlinNoise(x * 0.08f + 20f, y * 0.08f) > 0.66f) light -= 0.12f;   // marbrures
            if (Mathf.Abs(v - 0.47f) < 0.012f + 0f && Mathf.Repeat(x / 5f, 1f) < 0.6f && x < 300f) { c = Color.Lerp(c, Rim, 0.5f); light += 0.2f; }   // ligne latérale
            if (v > 0.74f && v < 0.84f) c = Color.Lerp(c, Sheen, 0.35f);   // reflet sur le dos
            if (v > 0.9f) c = Color.Lerp(c, Rim, (v - 0.9f) * 6f);

            float glow = 0f;
            foreach ((Vector2 at, float r, _) in Eyes) glow = Mathf.Max(glow, 1f - Vector2.Distance(at, N(x, y)) / (r * 2.6f));
            float eye = 1f - Vector2.Distance(EyeAt, N(x, y)) / 40f;
            glow = Mathf.Max(glow, eye);
            if (glow > 0f) c = Color.Lerp(c, Ember, Mathf.Clamp01(Mathf.Round(glow * glow * 6f + ((int)x + (int)y) % 2 * 0.5f - 0.25f) / 6f) * 0.36f);
            return Shade(c, Mathf.Max(0.2f, light));
        }

        private static void Hide(Color[,] p)
        {
            for (int x = 0; x <= 456; x++)
            {
                float top = Top(x), low = x > Hinge.x ? Lip(x) : Low(x);
                for (int y = Mathf.CeilToInt(low); y <= top; y++)
                {
                    float v = (y - Low(x)) / Mathf.Max(1f, top - Low(x));
                    Color c = SkinAt(x, y, Mathf.Clamp01(v));
                    // L'arcade, la joue et la lèvre.
                    float cheek = Mathf.Sqrt(Mathf.Pow((x - 352f) / 24f, 2f) + Mathf.Pow((y - 160f) / 18f, 2f));
                    if (cheek > 0.92f && cheek < 1.04f && y < 168f && x > 336f) c = Shade(c, 0.6f);
                    // Trois ouïes, et la chair rouge au fond.
                    for (int g = 0; g < 3; g++)
                    {
                        float gx = 310f + g * 7f + (y - Mid(x)) * -0.12f * (y - Mid(x)) / 30f;
                        if (Mathf.Abs(x - gx) < 1.6f && Mathf.Abs(y - Mid(x) + 2f) < 22f - g * 3f) c = Mathf.Abs(x - gx) < 0.7f ? C(90, 20, 34) : Abyss;
                        else if (x - gx > 1.5f && x - gx < 3f && Mathf.Abs(y - Mid(x) + 2f) < 21f - g * 3f) c = Shade(c, 1.4f);
                    }

                    if (x > Hinge.x && y - low < 3f) c = Shade(c, 1.35f);
                    float nostril = Mathf.Sqrt(Mathf.Pow((x - 436f) / 4f, 2f) + Mathf.Pow((y - 154f) / 2f, 2f));
                    if (nostril < 1f) c = Abyss;
                    p[x, y] = Solid(c);
                }
            }

            // Les yeux fermés : une fente qui luit à peine, sous une paupière bombée.
            foreach ((Vector2 at, float r, _) in Eyes)
            for (float x = -r; x <= r; x += 0.5f)
            for (float y = -r; y <= r; y += 0.5f)
            {
                float lens = r * 0.62f * (1f - x * x / (r * r));
                if (Mathf.Abs(y) > lens + 1f) continue;
                Color c = Mathf.Abs(y) < 0.6f ? Shade(Ember, 0.7f) : Mathf.Abs(y) > lens ? Abyss : Shade(Color.Lerp(Skin, Sheen, 0.5f), 0.8f + 0.5f * y / r);
                Dot(p, at + N(x, y), Solid(c));
            }
        }

        private static void OpenEye(Color[,] p, Vector2 at, float r, float slit)
        {
            for (float x = -r - 1f; x <= r + 1f; x += 0.5f)
            for (float y = -r; y <= r; y += 0.5f)
            {
                float lens = r * 0.66f * (1f - x * x / (r * r));
                if (Mathf.Abs(y) > lens + 1f || Mathf.Abs(x) > r) continue;
                float d = Mathf.Sqrt(x * x + y * y * 1.6f) / r;
                Color c = Mathf.Abs(y) > lens ? Abyss : Color.Lerp(Pale, Color.Lerp(Gold, Ember, Mathf.Clamp01(d * 1.2f - 0.2f)), Mathf.Clamp01(d * 2.4f));
                if (Mathf.Abs(x) < slit * Mathf.Max(0.6f, r * 0.14f) * (1f - Mathf.Abs(y) / (lens + 0.5f)) + 0.3f && Mathf.Abs(y) <= lens - 0.5f) c = Abyss;
                Dot(p, at + N(x, y), Solid(c));
            }

            Dot(p, at + N(-r * 0.4f, r * 0.2f), Solid(Color.white));
        }

        // =====================================================================
        // La tête : l'oeil, les cornes
        // =====================================================================

        private static void Eye(Color[,] p)
        {
            const float r = 15f;
            for (float x = -r - 2f; x <= r + 2f; x += 0.5f)
            for (float y = -r; y <= r; y += 0.5f)
            {
                float lens = r * 0.7f * (1f - x * x / (r * r)) + 1.5f;
                if (Mathf.Abs(y) > lens + 1.5f || Mathf.Abs(x) > r + 1f) continue;
                float d = Mathf.Sqrt(x * x + y * y * 1.5f) / r;
                Color c = Mathf.Abs(y) > lens ? Abyss : Color.Lerp(Pale, Color.Lerp(Gold, Ember, Mathf.Clamp01(d * 1.3f - 0.3f)), Mathf.Clamp01(d * 2f));
                float ray = Mathf.Repeat(Mathf.Atan2(y, x) * 6f / Mathf.PI, 1f);
                if (d > 0.4f && ray < 0.18f && Mathf.Abs(y) <= lens) c = Shade(c, 0.8f);
                Dot(p, EyeAt + N(x, y), Solid(c));
            }

            Still(p, "Oeil");
            for (float y = -9f; y <= 9f; y += 0.5f)
            {
                float half = 2.4f * (1f - y * y / 90f);
                for (float x = -half; x <= half; x += 0.5f) Dot(p, EyeAt + N(x, y), Abyss);
            }

            Dot(p, EyeAt + N(-5f, 4f), Solid(Color.white));
            Dot(p, EyeAt + N(-4f, 4f), Solid(Color.white));
            EyeMoves(p, EyeAt, 17f, 12f, Skin);

            // L'arcade, en visière sur l'oeil.
            List<Vector2> brow = AquiSmooth(new[] { N(372, 180), N(390, 190), N(410, 186), N(422, 172), N(408, 178), N(390, 182), N(372, 180) });
            for (int x = 368; x < 426; x++)
            for (int y = 166; y < 194; y++)
                if (AquiInside(brow, x, y)) p[x, y] = AquiNearest(brow, N(x, y), out _) < 1f ? Ink : Solid(Shade(Color.Lerp(Skin, Rim, 0.3f), 0.8f + 0.5f * Mathf.InverseLerp(176f, 190f, y)));
            Still(p, "Arcade");
        }

        private static Vector2 Bezier(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
        {
            float u = 1f - t;
            return a * (u * u * u) + b * (3f * u * u * t) + c * (3f * u * t * t) + d * (t * t * t);
        }

        private static void Horns(Color[,] p)
        {
            void One(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float wide, float dim)
            {
                for (int pass = 0; pass < 2; pass++)
                for (float t = 0f; t <= 1f; t += 0.002f)
                {
                    Vector2 at = Bezier(a, b, c, d, t), way = (Bezier(a, b, c, d, Mathf.Min(1f, t + 0.01f)) - Bezier(a, b, c, d, Mathf.Max(0f, t - 0.01f))).normalized, side = new Vector2(-way.y, way.x);
                    if (side.y < 0f) side = -side;
                    float r = wide * Mathf.Pow(1f - t, 0.75f) + 0.6f + (pass == 0 ? 1f : 0f);
                    bool ring = Mathf.Repeat(t * 22f, 1f) < 0.22f && t < 0.8f;
                    for (float s = -r; s <= r; s += 0.4f)
                    {
                        float f = s / Mathf.Max(0.5f, r), light = 0.8f + 0.55f * f;
                        Color c0 = Color.Lerp(Horn, HornTip, Mathf.InverseLerp(0.62f, 1f, t));
                        if (ring) light -= 0.3f;
                        Dot(p, at + side * s, pass == 0 ? Ink : Solid(Shade(c0, light * dim)));
                    }
                }
            }

            One(N(350, 194), N(330, 236), N(286, 246), N(262, 274), 8f, 0.72f);
            One(N(374, 186), N(360, 240), N(304, 262), N(282, 286), 10f, 1f);
        }

        // =====================================================================
        // Les nageoires, le barbillon
        // =====================================================================

        /// <summary>La crête : une rangée de rayons penchés vers l'arrière le long du dos, aux pointes qui luisent.</summary>
        private static void Crest(Color[,] p, float from, float to, int seed)
        {
            var bases = new List<Vector2>();
            var tips = new List<Vector2>();
            for (float x = from; x <= to + 0.1f; x += 11f)
            {
                float k = Mathf.InverseLerp(from, to, x), height = (30f + 26f * Mathf.Sin(k * Mathf.PI)) * (0.82f + 0.36f * Hash((int)x, seed, 983));
                bases.Add(N(x, Top(x) - 4f));
                tips.Add(N(x - height * 0.5f, Top(x) + height * 0.9f));
            }

            Rays(p, bases, tips, seed, 1f, true);
        }

        /// <summary>
        /// Des rayons (de chaque base à sa pointe) et la membrane tendue entre eux : son bord se creuse entre deux rayons et se
        /// déchire, elle est trouée par endroits. <paramref name="glow"/> : les pointes portent une petite lumière.
        /// </summary>
        private static void Rays(Color[,] p, List<Vector2> bases, List<Vector2> tips, int seed, float dim, bool glow)
        {
            for (int i = 0; i + 1 < bases.Count; i++)
            {
                Vector2 b0 = bases[i], t0 = tips[i], b1 = bases[i + 1], t1 = tips[i + 1];
                Vector2 dip = Vector2.Lerp(Vector2.Lerp(t0, t1, 0.5f), Vector2.Lerp(b0, b1, 0.5f), 0.22f + 0.2f * Hash(i, seed, 985));
                var shape = new List<Vector2> { b0, t0, Vector2.Lerp(t0, dip, 0.6f) + N(0, 1), dip, Vector2.Lerp(t1, dip, 0.6f), t1, b1, b0 };
                float xMin = Mathf.Min(Mathf.Min(b0.x, b1.x), Mathf.Min(t0.x, t1.x)), xMax = Mathf.Max(Mathf.Max(b0.x, b1.x), Mathf.Max(t0.x, t1.x));
                float yMin = Mathf.Min(Mathf.Min(b0.y, b1.y), Mathf.Min(t0.y, t1.y)), yMax = Mathf.Max(Mathf.Max(b0.y, b1.y), Mathf.Max(t0.y, t1.y));
                for (int x = (int)xMin; x <= xMax; x++)
                for (int y = (int)yMin; y <= yMax; y++)
                {
                    if (x < 0 || y < 0 || x >= Width || y >= Height || !AquiInside(shape, x, y)) continue;
                    float edge = AquiNearest(shape, N(x, y), out _), far = Mathf.InverseLerp(0f, Vector2.Distance(b0, t0), Vector2.Distance(N(x, y), Vector2.Lerp(b0, b1, 0.5f)));
                    if (far > 0.4f && Mathf.PerlinNoise(x * 0.11f + seed * 3f, y * 0.11f) > 0.79f) continue;
                    if (far > 0.5f && edge < 4f * (Mathf.PerlinNoise(x * 0.3f, y * 0.3f + seed) - 0.35f)) continue;
                    Color c = Color.Lerp(Sheen, C(150, 100, 170), 0.2f * far);
                    float light = 0.78f + 0.4f * Mathf.PerlinNoise(x * 0.06f, y * 0.2f + seed) - 0.2f * (1f - far);
                    if (edge < 1.2f && far > 0.6f) c = Color.Lerp(c, Ember, 0.4f);
                    p[x, y] = Solid(Shade(c, light * dim));
                }
            }

            for (int i = 0; i < bases.Count; i++)
            {
                Vector2 a = bases[i], b = tips[i];
                for (int pass = 0; pass < 2; pass++)
                for (float k = 0f; k <= 1f; k += 0.006f)
                {
                    float r = Mathf.Lerp(1.6f, 0.5f, k) + (pass == 0 ? 0.9f : 0f);
                    Vector2 at = Vector2.Lerp(a, b, k) + N(0f, 1.5f * Mathf.Sin(k * Mathf.PI));
                    for (float s = -r; s <= r; s += 0.5f)
                        Dot(p, at + N(s * 0.7f, s * 0.7f), pass == 0 ? Ink : Solid(Shade(Color.Lerp(Skin, Rim, 0.35f), (s < 0f ? 1.3f : 0.8f) * dim)));
                }

                if (!glow) continue;
                Disc(p, b.x, b.y, 3.2f, Ink);
                Disc(p, b.x, b.y, 2.3f, Solid(Gold));
                Dot(p, b + N(-0.6f, 0.6f), Solid(Pale));
            }
        }

        /// <summary>Un éventail de rayons partis de <paramref name="root"/>, de l'angle <paramref name="from"/> à <paramref name="to"/> (degrés).</summary>
        private static void Fan(Color[,] p, Vector2 root, float from, float to, int count, System.Func<float, float> length, float spread, int seed, float dim)
        {
            var bases = new List<Vector2>();
            var tips = new List<Vector2>();
            for (int i = 0; i < count; i++)
            {
                float k = i / (count - 1f), a = Mathf.Lerp(from, to, k) * Mathf.Deg2Rad;
                var way = N(Mathf.Cos(a), Mathf.Sin(a));
                bases.Add(root + N(-way.y, way.x) * ((k - 0.5f) * spread));
                tips.Add(root + way * (length(k) * (0.9f + 0.2f * Hash(i, seed, 987))));
            }

            Rays(p, bases, tips, seed, dim, false);
        }

        private static void Fin(Color[,] p)
        {
            Fan(p, N(322, 124), 194f, 240f, 7, k => Mathf.Lerp(118f, 74f, k), 16f, 17, 1.12f);
            Swing(p, "Pectorale", N(320, 122), 12f, 110f, 0.8f, 0.8f, 0.4f);
        }

        /// <summary>Le barbillon du menton et son appât, dessinés avec la mâchoire.</summary>
        private static void Barbel(Color[,] p)
        {
            Vector2 from = JawAt(N(70, -20));
            Vector2 at = from;
            Vector2 Along(float k) => from + N(-34f * k + 10f * Mathf.Sin(k * 5f), -78f * k + 18f * k * k);
            for (float k = 0f; k <= 1f; k += 0.004f) Disc(p, Along(k).x, Along(k).y, 2f - k * 0.6f, Ink);
            for (float k = 0f; k <= 1f; k += 0.004f)
            {
                at = Along(k);
                Dot(p, at, Solid(Shade(Color.Lerp(Sheen, Gold, k * k * 0.7f), 1.2f + 0.5f * k)));
                Dot(p, at + N(1, 0), Solid(Shade(Color.Lerp(Sheen, Gold, k * k * 0.7f), 0.8f + 0.4f * k)));
            }

            Disc(p, at.x, at.y - 3f, 6.4f, Ink);
            Disc(p, at.x, at.y - 3f, 5.4f, Solid(Gold));
            Disc(p, at.x - 1f, at.y - 2f, 3f, Solid(Pale));
        }

        // =====================================================================
        // La mâchoire, dessinée ouverte
        // =====================================================================

        private static Vector2 JawWay(float degrees) => N(Mathf.Cos((JawHeading + degrees) * Mathf.Deg2Rad), Mathf.Sin((JawHeading + degrees) * Mathf.Deg2Rad));
        private static Vector2 JawAt(Vector2 q) => Hinge + JawWay(0f) * q.x + JawWay(90f) * q.y;

        private static void JawMoves(Color[,] p, string name) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = name, Move = BeastMove.Jaw, Pivot = Hinge, Amount = -Open - 4f, Rest = Open, Flex = 1f });

        private static float JawTop(float u) => Curve(u, -14f, 10f, 0f, 4f, 40f, 1f, 100f, 1f, 118f, 4f, 128f, 10f);
        private static float JawLow(float u) => Curve(u, -14f, -6f, -4f, -22f, 20f, -26f, 70f, -20f, 110f, -14f, 124f, -6f, 130f, 6f);

        private static void LowerJaw(Color[,] p)
        {
            for (float u = -14f; u <= 130f; u += 0.5f)
            for (float w = JawLow(u); w <= JawTop(u); w += 0.5f)
            {
                Vector2 at = JawAt(N(u, w));
                float v = (w - JawLow(u)) / Mathf.Max(1f, JawTop(u) - JawLow(u));
                Color c = SkinAt(Mathf.Round(at.x), Mathf.Round(at.y), 0.15f + 0.6f * v);
                if (JawTop(u) - w < 2.5f) c = Shade(c, 1.4f);
                Dot(p, at, Solid(c));
            }
        }

        private static void Throat(Color[,] p, bool palate)
        {
            const float seam = Open * 0.46f;
            for (float u = 0f; u <= 128f; u += 0.5f)
            for (float a = palate ? seam - 4f : 0f; a <= (palate ? Open + 4f : seam); a += 0.3f)
            {
                float middle = Mathf.Abs(a / Open - 0.46f) * 2f, reach = Mathf.Lerp(60f, 126f, Mathf.Pow(Mathf.Min(1f, middle), 2.4f));
                if (u > reach) continue;
                float shine = Mathf.Clamp01(1f - u / 70f), ridge = Mathf.Repeat(u / 9f, 1f) < 0.2f ? 0.7f : 1f;
                Dot(p, Hinge + JawWay(a) * u, Solid(Shade(Color.Lerp(C(46, 10, 22), Shade(Ember, 0.9f), shine * shine * 0.8f), ridge)));
            }
        }

        private static void Tooth(Color[,] p, Vector2 root, Vector2 way, float length, float wide, float dim)
        {
            way = way.normalized;
            var side = new Vector2(-way.y, way.x);
            for (int pass = 0; pass < 2; pass++)
            for (float k = -0.1f; k <= 1f; k += 0.4f / length)
            {
                float r = wide * Mathf.Pow(1f - Mathf.Max(0f, k), 0.9f) + (pass == 0 ? 1f : 0f);
                for (float s = -r; s <= r; s += 0.4f)
                {
                    float f = s * (side.x < 0f ? -1f : 1f) / Mathf.Max(0.5f, r);
                    // Des crocs de verre : on voit l'eau sombre au travers, un trait de lumière sur le bord.
                    Color c = f < -0.4f ? Pale : Color.Lerp(Glass, C(90, 100, 130), Mathf.Clamp01(f * 0.8f + k * 0.4f));
                    Dot(p, root + way * (k * length) + side * s, pass == 0 ? Ink : Solid(Shade(c, dim)));
                }
            }
        }
    }
}
