using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La légende de la banquise : un requin dormeur géant fait de glace, en pièces animées. De profil, tête à droite : un bloc de
    /// glace bleu nuit taillé à facettes, où l'on devine son squelette, des poissons avalés et un coeur qui luit ; dos hérissé de
    /// cristaux et couvert de givre, stalactites sous le ventre, dents en glaçons, oeil pâle.
    /// </summary>
    public static class IceSharkArt
    {
        public const int Width = 470;
        public const int Height = 290;

        private static readonly Color Frost = C(226, 244, 250);
        private static readonly Color Pale = C(146, 202, 222);
        private static readonly Color Blue = C(60, 122, 162);
        private static readonly Color Deep = C(24, 56, 96);
        private static readonly Color Night = C(10, 22, 48);
        private static readonly Color Glow = C(120, 255, 244);
        private static readonly Color Ink = C(6, 12, 28);

        private const float Open = 36f;
        private const float JawHeading = -22f;
        private static readonly Vector2 Hinge = N(350, 112);
        private static readonly Vector2 EyeAt = N(384, 168);
        private static readonly Vector2 Heart = N(286, 136);

        private static float Top(float x) => Curve(x, 66f, 158f, 100f, 162f, 150f, 178f, 200f, 197f, 250f, 211f, 300f, 217f, 346f, 214f, 384f, 204f, 414f, 190f, 434f, 174f, 446f, 154f);
        private static float Low(float x) => x > Hinge.x ? Lip(x) : Curve(x, 66f, 138f, 100f, 126f, 150f, 106f, 200f, 88f, 250f, 78f, 296f, 78f, 330f, 88f, 350f, 100f);
        private static float Lip(float x) => Curve(x, 350f, 112f, 372f, 120f, 400f, 127f, 424f, 133f, 438f, 140f, 446f, 152f);

        private static readonly Vector2[] Tail = { N(90, 152), N(74, 170), N(54, 204), N(32, 236), N(12, 254), N(16, 226), N(28, 194), N(40, 164), N(34, 144), N(20, 120), N(6, 98), N(34, 108), N(62, 126), N(90, 140) };
        private static readonly Vector2[] Dorsal = { N(254, 204), N(236, 230), N(212, 254), N(196, 262), N(198, 234), N(200, 192) };
        private static readonly Vector2[] SecondDorsal = { N(152, 172), N(138, 194), N(118, 212), N(110, 212), N(114, 190), N(120, 162) };
        private static readonly Vector2[] Pelvic = { N(186, 98), N(172, 70), N(150, 48), N(136, 42), N(138, 70), N(148, 110) };
        private static readonly Vector2[] NearFin = { N(324, 106), N(318, 76), N(298, 42), N(266, 16), N(240, 6), N(246, 32), N(256, 60), N(262, 88), N(276, 108) };
        private static readonly Vector2[] FarFin = { N(350, 100), N(360, 70), N(356, 40), N(340, 14), N(326, 28), N(316, 58), N(314, 92) };

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            var p = new Color[Width, Height];

            Blade(p, FarFin, N(332, 96), 0.55f, 3);
            Swing(p, "Nageoire du fond", N(332, 96), 12f, 84f, 0.6f, 0.7f, 0.9f);
            Blade(p, Tail, N(90, 146), 1f, 5);
            Swing(p, "Queue", N(86, 147), 12f, 110f, 0.8f, 0.9f, 1.5f);
            Blade(p, Dorsal, N(226, 196), 0.94f, 7);
            Blade(p, SecondDorsal, N(136, 164), 0.94f, 9);
            for (int i = 0; i < 15; i++)
            {
                float x = 160f + i * 14.5f, lean = -1f + 0.8f * Hash(i, 1, 911);
                float length = (i % 3 == 1 ? 34f + 22f * Hash(i, 2, 911) : 12f + 12f * Hash(i, 2, 911)) * (x > 190f && x < 262f ? 0.5f : 1f);
                Shard(p, N(x, Top(x) - 5f), N(lean, 1f), length, 4f + length * 0.12f, 0.96f);
            }

            Blade(p, Pelvic, N(168, 104), 0.9f, 11);
            for (int i = 0; i < 17; i++)
            {
                float x = 112f + i * 13.6f;
                Icicle(p, N(x, Low(x) + 3f), N(-0.06f, -1f), 10f + 24f * Hash(i, 4, 913), 3.6f, 0.9f);
            }

            Throat(p, true);
            Still(p, "Palais");
            Throat(p, false);
            for (int i = 0; i < 6; i++) Icicle(p, JawAt(N(20 + i * 10, 1)), JawWay(92f), 12f - i % 2 * 4f, 2.6f, 0.6f);
            JawMoves(p, "Gueule");

            for (int i = 0; i < 7; i++) Icicle(p, N(366 + i * 11, Lip(366 + i * 11) + 2f), N(0f, -1f), 12f + i % 3 * 3f, 2.8f, 0.6f);
            for (int i = 0; i < 8; i++) Icicle(p, N(361 + i * 10.4f, Lip(361 + i * 10.4f) + 2f), N(0.08f, -1f), i == 5 ? 27f : i == 2 ? 23f : 12f + 6f * Hash(i, 6, 915), 3.4f, 1f);
            Flesh(p);
            Still(p, "Corps");
            Beat(p);
            Eye(p);

            for (int i = 0; i < 7; i++) Icicle(p, JawAt(N(12 + i * 10.4f, 1)), JawWay(94f), i == 4 ? 25f : i == 1 ? 18f : 10f + 6f * Hash(i, 8, 915), 3.4f, 1f);
            for (int i = 0; i < 5; i++) Icicle(p, JawAt(N(12 + i * 14f, JawLow(12 + i * 14f) + 2f)), N(0f, -1f), 10f + 15f * Hash(i, 9, 915), 3.4f, 0.9f);
            LowerJaw(p);
            JawMoves(p, "Mâchoire");

            Blade(p, NearFin, N(302, 104), 1.08f, 13);
            Swing(p, "Nageoire", N(302, 102), 14f, 104f, 0.6f, 0.7f, 0f);

            PrehistoricArt.Body(p, 330f, 13f, 3f, 2.2f, 3f, Ink, 0.6f);
            PixelArt.SelectiveOutline(p, Ink, 0.6f);
            return p;
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }

        // =====================================================================
        // La glace
        // =====================================================================

        /// <summary>
        /// La glace en un point. <paramref name="depth"/> : 0 au bord, mince et claire, 1 au coeur du bloc, profonde et sombre.
        /// <paramref name="inside"/> : ce qu'on voit au travers (alpha = force).
        /// </summary>
        private static Color Ice(float x, float y, float depth, float light, int seed, float cell, Color inside = default)
        {
            // Les facettes : chaque éclat a sa pente, donc sa lumière, et une arête blanche.
            float first = float.MaxValue, second = float.MaxValue;
            var center = Vector2.zero;
            int id = 0, cx = Mathf.FloorToInt(x / cell), cy = Mathf.FloorToInt(y / cell);
            for (int i = cx - 1; i <= cx + 1; i++)
            for (int j = cy - 1; j <= cy + 1; j++)
            {
                var q = new Vector2((i + 0.1f + 0.8f * Hash(i, j, 921 + seed)) * cell, (j + 0.1f + 0.8f * Hash(i, j, 923 + seed)) * cell);
                // Distance en losange penché : des éclats allongés aux coins vifs, plutôt que des écailles rondes.
                float dx = q.x - x, dy = q.y - y, a = dx * 0.5f + dy * 1.15f, b = dx * 0.95f - dy * 0.55f, d = Mathf.Max(Mathf.Abs(a), Mathf.Abs(b)) + 0.35f * Mathf.Abs(a + b);
                if (d < first)
                {
                    second = first;
                    first = d;
                    center = q;
                    id = i * 57 + j;
                }
                else if (d < second) second = d;
            }

            float tilt = Hash(id, seed, 925) * Mathf.PI * 2f, slope = ((x - center.x) * Mathf.Cos(tilt) + (y - center.y) * Mathf.Sin(tilt)) / cell;
            float facet = (Hash(id, seed, 927) - 0.5f) * 0.62f + slope * 0.6f, grain = Mathf.PerlinNoise(x * 0.3f, y * 0.3f + seed) - 0.5f;
            float thick = Mathf.Clamp01(depth + (Mathf.PerlinNoise(x * 0.035f + seed, y * 0.05f + 12f) - 0.5f) * 0.5f);
            Color c = thick < 0.4f ? Color.Lerp(Pale, Blue, thick / 0.4f) : Color.Lerp(Blue, Deep, (thick - 0.4f) / 0.6f);
            if (inside.a > 0f) c = Color.Lerp(c, new Color(inside.r, inside.g, inside.b), inside.a);
            c = Shade(c, Mathf.Max(0.2f, light + facet + grain * 0.1f));

            float ridge = second - first;
            // L'arête ne brille que sur certains éclats : sinon tout serait cerné.
            if (ridge < cell * 0.06f && Hash(id, seed, 937) > 0.55f) c = Color.Lerp(c, Frost, 0.5f * Mathf.Clamp01(light));

            // Fêlures blanches, bulles d'air prises dedans, éclats de lumière.
            float crack = Mathf.Abs(Mathf.PerlinNoise(x * 0.045f + seed * 7f + grain * 0.3f, y * 0.06f + x * 0.013f + 33.4f) - 0.41f);
            if (crack < 0.006f) c = Color.Lerp(c, Frost, 0.7f);
            float bubble = Hash(Mathf.FloorToInt(x / 3f), Mathf.FloorToInt(y / 3f), 929 + seed);
            if (bubble > 0.993f) c = Color.Lerp(c, Frost, Mathf.Repeat(x, 3f) < 1f && Mathf.Repeat(y, 3f) >= 1f ? 0.7f : 0.2f);
            if (Hash((int)x, (int)y, 931) > 0.9985f) c = Color.white;
            return Solid(c);
        }

        private static List<Vector2> Closed(Vector2[] outline)
        {
            // Les coins restent vifs : c'est de la glace.
            var shape = new List<Vector2>();
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Length];
                for (float k = 0f; k < 1f; k += 0.25f) shape.Add(Vector2.Lerp(a, b, k) + (k > 0f ? new Vector2(Hash(i, (int)(k * 4f), 933) - 0.5f, Hash(i, (int)(k * 4f), 935) - 0.5f) * 7f : Vector2.zero));
            }

            shape.Add(shape[0]);
            return shape;
        }

        /// <summary>Une nageoire : une lame de glace, mince et claire au bord, givrée à la pointe.</summary>
        private static void Blade(Color[,] p, Vector2[] outline, Vector2 root, float dim, int seed)
        {
            List<Vector2> shape = Closed(outline);
            float reach = 1f;
            foreach (Vector2 q in shape) reach = Mathf.Max(reach, Vector2.Distance(q, root));
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                var q = new Vector2(x, y);
                float edge = AquiNearest(shape, q, out _), t = Vector2.Distance(q, root) / reach;
                // De longues nervures claires partent de la racine.
                float ray = Mathf.Repeat(Mathf.Atan2(y - root.y, x - root.x) * 11f + seed, 1f), light = 0.86f + (ray < 0.14f ? 0.26f : ray > 0.86f ? -0.18f : 0f);
                Color c = Ice(x, y, Mathf.Clamp01(edge / 17f) * Mathf.Lerp(1f, 0.6f, t), light * dim, seed, 17f);
                float frost = Mathf.PerlinNoise(x * 0.16f + seed, y * 0.16f) + t * 0.7f - edge * 0.05f;
                if (frost > 1.02f) c = Color.Lerp(c, Shade(Frost, dim), 0.6f);
                if (edge < 1.5f) c = Color.Lerp(c, Shade(Frost, dim), 0.62f);
                p[x, y] = Solid(c);
            }
        }

        /// <summary>Un cristal planté dans le dos : deux faces, une claire et une sombre, et l'arête entre les deux.</summary>
        private static void Shard(Color[,] p, Vector2 root, Vector2 way, float length, float wide, float dim)
        {
            way = way.normalized;
            var side = new Vector2(-way.y, way.x);
            for (float k = 0f; k <= 1f; k += 0.4f / length)
            {
                float r = k < 0.68f ? wide * (0.8f + 0.3f * k) : wide * 1.004f * (1f - k) / 0.32f;
                for (float s = -r - 1f; s <= r + 1f; s += 0.4f)
                {
                    Vector2 at = root + way * (k * length) + side * s;
                    if (Mathf.Abs(s) > r)
                    {
                        Dot(p, at, Ink);
                        continue;
                    }

                    float ridge = s - r * 0.2f;
                    Color c = ridge > 0f ? Color.Lerp(Pale, Frost, k * 0.6f) : Color.Lerp(Deep, Blue, k);
                    if (Mathf.Abs(ridge) < 0.7f) c = Frost;
                    Dot(p, at, Solid(Shade(c, dim * (0.8f + 0.25f * k))));
                }
            }
        }

        /// <summary>Un glaçon : dent ou stalactite.</summary>
        private static void Icicle(Color[,] p, Vector2 root, Vector2 way, float length, float wide, float dim)
        {
            way = way.normalized;
            var side = new Vector2(-way.y, way.x);
            for (int pass = 0; pass < 2; pass++)
            for (float k = -0.1f; k <= 1f; k += 0.4f / length)
            {
                float r = wide * Mathf.Pow(1f - Mathf.Max(0f, k), 0.75f) * (1f + 0.14f * Mathf.Sin(k * 14f + root.x)) + (pass == 0 ? 1f : 0f);
                for (float s = -r; s <= r; s += 0.4f)
                {
                    float f = s * (side.x < 0f ? -1f : 1f) / Mathf.Max(0.5f, r);
                    Color c = f < -0.25f ? Frost : f < 0.3f ? Pale : Blue;
                    Dot(p, root + way * (k * length) + side * s, pass == 0 ? Ink : Solid(Shade(Color.Lerp(c, Frost, Mathf.Clamp01(k) * 0.4f), dim)));
                }
            }
        }

        // =====================================================================
        // Le corps
        // =====================================================================

        private static float Middle(float x) => Curve(x, 66f, 148f, 110f, 148f, 180f, 154f, 250f, 160f, 320f, 162f, 370f, 160f);

        /// <summary>Ce qu'on devine dans la glace : l'échine et les côtes, deux poissons avalés, et le coeur qui luit.</summary>
        private static Color Inside(float x, float y)
        {
            var q = new Vector2(x, y);
            float beat = Vector2.Distance(q, Heart), shine = Mathf.Clamp01(1f - beat / 46f);
            var c = new Color(Night.r, Night.g, Night.b, 0f);

            float spine = Mathf.Abs(y - Middle(x)), bone = Mathf.Repeat(x / 9f, 1f);
            if (x > 70f && x < 356f && spine < (bone < 0.7f ? 5.4f : 2.4f) * Mathf.InverseLerp(50f, 150f, x)) c.a = 0.62f;
            if (x > 168f && x < 330f && y < Middle(x) - 4f && y > Low(x) + 15f)
            {
                float down = Middle(x) - y, rib = Mathf.Repeat((x + down * 0.34f + down * down * 0.004f) / 15f, 1f);
                if (rib < 0.2f) c.a = 0.5f;
            }

            foreach (Vector3 fish in new[] { new Vector3(212f, 112f, 17f), new Vector3(246f, 104f, 12f) })
            {
                float u = (x - fish.x) / fish.z, v = (y - fish.y - 2f * Mathf.Sin(u * 2f)) / (fish.z * 0.36f);
                bool body = u * u + v * v < 1f, tail = u < -0.8f && u > -1.5f && Mathf.Abs(v) < (-u - 0.7f) * 1.5f;
                if (body || tail) c = new Color(0.42f, 0.3f, 0.3f, 0.72f);
                if (body && (u - 0.62f) * (u - 0.62f) * 3f + v * v < 0.05f) c = new Color(0.75f, 0.85f, 0.8f, 0.8f);
            }

            if (shine > 0f)
            {
                float hx = x - Heart.x, hy = y - Heart.y, core = (Mathf.Abs(hx) * 1.25f + Mathf.Abs(hy) * 0.8f) / 13f;
                Color lit = Color.Lerp(c.a > 0f ? c : Glow, Glow, shine);
                if (core < 1f)
                {
                    float cut = hx < -2f ? (hy > 0f ? 1f : 0.45f) : hx > 3f ? (hy > 0f ? 0.6f : 0.15f) : 0.85f;
                    Color face = Color.Lerp(Glow, Color.white, cut * 0.8f);
                    return new Color(face.r, face.g, face.b, 0.98f);
                }

                return new Color(lit.r, lit.g, lit.b, Mathf.Max(c.a, shine * shine * 0.8f));
            }

            return c;
        }

        private static void Flesh(Color[,] p)
        {
            for (int x = 66; x <= 446; x++)
            {
                float top = Top(x), low = Low(x);
                for (int y = Mathf.CeilToInt(low); y <= top; y++)
                {
                    float v = (y - low) / Mathf.Max(1f, top - low), edge = Mathf.Min(top - y, y - low), depth = Mathf.Clamp01(Mathf.Min(edge / 30f, (450f - x) / 40f));
                    float light = 0.62f + 0.46f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.66f);
                    Color c = Ice(x, y, depth, light, 0, 25f, Inside(x, y));

                    // Les cinq fentes des ouïes.
                    for (int i = 0; i < 5; i++)
                    {
                        float slit = x - (312f + i * 8f - 6f * Mathf.Sin(Mathf.InverseLerp(112f, 172f, y) * Mathf.PI));
                        if (y < 114f + i * 2f || y > 170f - i * 3f) continue;
                        if (Mathf.Abs(slit) < 1.3f) c = Night; else if (slit > 0f && slit < 3.4f) c = Color.Lerp(c, Frost, 0.6f);
                    }

                    // Lèvre givrée, narine, museau ridé de fêlures.
                    if (x > Hinge.x + 2f && y - low < 4f) c = Color.Lerp(c, Frost, y - low < 2f ? 0.75f : 0.35f);
                    if (Vector2.Distance(N(x, y), N(429, 152)) < 3.4f) c = Night;
                    float socket = Vector2.Distance(N(x, y), EyeAt);
                    if (socket < 22f) c = Shade(c, 1f - 0.5f * Mathf.InverseLerp(22f, 12f, socket));

                    // Le givre, épais sur le dos, qui coule entre les facettes.
                    float snow = (top - y) - 9f * Mathf.PerlinNoise(x * 0.09f, 5f) - 12f * Mathf.Max(0f, Mathf.PerlinNoise(x * 0.23f, 18f) - 0.5f) * 2f;
                    if (snow < 0f) c = Shade(Frost, 0.86f + 0.2f * Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - (snow > -1.6f ? 0.24f : 0f));
                    if (y - low < 1.6f) c = Color.Lerp(c, Pale, 0.4f);
                    p[x, y] = Solid(c);
                }
            }
        }

        /// <summary>Le battement du coeur : deux coups de lumière rapprochés (<see cref="BeastMove.Spark"/>) dans le cristal et la glace autour.</summary>
        private static void Beat(Color[,] p)
        {
            for (int x = -34; x <= 34; x++)
            for (int y = -34; y <= 34; y++)
            {
                float core = (Mathf.Abs(x) * 1.25f + Mathf.Abs(y) * 0.8f) / 16f, r = Mathf.Sqrt(x * x + y * y);
                int px = (int)Heart.x + x, py = (int)Heart.y + y;
                if (py < Low(px) + 2f) continue;
                if (core < 1f) p[px, py] = x < -2 ? Color.white : x > 4 && y < 0 ? Glow : C(206, 255, 250);
                // Les rayons, en grains de plus en plus rares.
                else if (Hash(x, y, 941) > 0.35f + r / 34f * 0.75f) p[px, py] = Solid(Color.Lerp(p[px, py], Glow, 0.75f - r / 60f));
            }

            BeastCutter.Active?.Cut(p, new BeastPart { Name = "Battement", Move = BeastMove.Spark, Pivot = Heart, Flex = 0.42f, Rate = 1f });
        }

        // =====================================================================
        // La gueule, dessinée ouverte
        // =====================================================================

        private static Vector2 JawWay(float degrees) => N(Mathf.Cos((JawHeading + degrees) * Mathf.Deg2Rad), Mathf.Sin((JawHeading + degrees) * Mathf.Deg2Rad));
        private static Vector2 JawAt(Vector2 q) => Hinge + JawWay(0f) * q.x + JawWay(90f) * q.y;

        private static void JawMoves(Color[,] p, string name) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = name, Move = BeastMove.Jaw, Pivot = Hinge, Amount = -Open - 4f, Rest = Open, Flex = 1f });

        private static float JawTop(float u) => Curve(u, -14f, -2f, -6f, 4f, 8f, 1f, 50f, 1f, 74f, 3f, 86f, 8f);
        private static float JawLow(float u) => Curve(u, -14f, -10f, -6f, -23f, 10f, -27f, 36f, -24f, 62f, -18f, 78f, -9f, 86f, 4f);

        private static void LowerJaw(Color[,] p)
        {
            for (float u = -14f; u <= 86f; u += 0.5f)
            for (float w = JawLow(u); w <= JawTop(u); w += 0.5f)
            {
                Vector2 at = JawAt(N(u, w));
                float v = (w - JawLow(u)) / Mathf.Max(1f, JawTop(u) - JawLow(u)), lip = JawTop(u) - w, edge = Mathf.Min(lip, w - JawLow(u));
                Color c = Ice(Mathf.Round(at.x), Mathf.Round(at.y), Mathf.Clamp01(edge / 15f), 0.62f + 0.4f * v, 15, 19f);
                if (u > 2f && lip < 3.6f) c = Color.Lerp(c, Frost, lip < 1.8f ? 0.75f : 0.35f);
                Dot(p, at, Solid(c));
            }
        }

        /// <summary>Le fond de la gueule, bleu nuit, où remonte la lueur du coeur ; palais et plancher séparés (voir <see cref="IpupiaraArt"/>).</summary>
        private static void Throat(Color[,] p, bool palate)
        {
            const float seam = Open * 0.46f;
            for (float u = 0f; u <= 84f; u += 0.5f)
            for (float a = palate ? seam - 4f : 0f; a <= (palate ? Open + 3f : seam); a += 0.35f)
            {
                float middle = Mathf.Abs(a / Open - 0.46f) * 2f, reach = Mathf.Lerp(44f, 82f, Mathf.Pow(Mathf.Min(1f, middle), 2.4f));
                if (u > reach) continue;
                float shine = Mathf.Clamp01(1f - u / 40f), fold = Mathf.PerlinNoise(a * 0.3f, u * 0.08f) - 0.5f;
                Dot(p, Hinge + JawWay(a) * u, Solid(Shade(Color.Lerp(Color.Lerp(Night, Deep, u / 84f), Glow, shine * shine * 0.75f), 0.9f + fold * 0.7f)));
            }
        }

        // =====================================================================
        // L'oeil
        // =====================================================================

        private static void Eye(Color[,] p)
        {
            for (int x = -13; x <= 13; x++)
            for (int y = -13; y <= 13; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y);
                if (r > 12.4f) continue;
                Color c = Ink;
                if (r < 11f)
                {
                    float ray = Mathf.PerlinNoise(Mathf.Atan2(y, x) * 4f + 20f, 2f) - 0.5f;
                    c = Color.Lerp(Color.white, Glow, Mathf.InverseLerp(2f, 6f, r + ray * 3f));
                    c = Color.Lerp(c, C(22, 92, 128), Mathf.InverseLerp(6f, 11f, r));
                    if (y > 5) c = Darker(c, 0.6f);
                }

                Dot(p, EyeAt + N(x, y), Solid(c));
            }

            Still(p, "Oeil");
            Disc(p, EyeAt.x, EyeAt.y, 2.4f, Ink);
            EyeMoves(p, EyeAt, 12f, 12f, Deep);

            // L'arcade : deux éclats épais, inclinés vers le museau, qui coupent le haut de l'oeil.
            Shard(p, N(364, 189), N(1f, -0.34f), 48f, 6.6f, 0.96f);
            Shard(p, N(362, 196), N(1f, -0.2f), 32f, 5f, 0.86f);
            Still(p, "Arcade");
        }
    }
}
