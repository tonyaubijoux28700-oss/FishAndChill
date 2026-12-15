using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La légende de la Grande Barrière, en pièces animées : la Guêpe de mer, une méduse-boîte (cuboméduse) colossale, la bête la
    /// plus venimeuse des mers d'Australie. Elle nage cloche en avant, vers la droite : cloche carrée de verre bleuté où l'on voit
    /// par transparence l'estomac et les gonades violettes qui luisent, verrues claires de cellules urticantes, deux grappes d'yeux
    /// dans leurs niches (un grand oeil doré et de petits yeux), une palette à chaque coin d'où traînent des tentacules annelés.
    /// </summary>
    public static class SeaWaspArt
    {
        public const int Width = 470;
        public const int Height = 290;

        private static readonly Color Glass = C(90, 164, 194);
        private static readonly Color Light = C(214, 246, 255);
        private static readonly Color Deep = C(12, 30, 48);
        private static readonly Color Violet = C(150, 92, 210);
        private static readonly Color Pink = C(226, 118, 176);
        private static readonly Color Gold = C(255, 206, 104);
        private static readonly Color Band = C(196, 140, 232);
        private static readonly Color Ink = C(4, 10, 18);

        private const float Margin = 290f, Apex = 452f, Middle = 150f, Ridge = 158f;
        private static readonly Vector2 EyeAt = N(320, 196);
        private static readonly Vector2 SmallEyeAt = N(320, 112);
        private static readonly Vector2[] Corners = { N(296, 228), N(294, 158), N(296, 72) };

        /// <summary>Dans la cloche : une boîte aux coins arrondis (0 au bord, plus au milieu).</summary>
        private static float Bell(float x, float y)
        {
            // En dôme vers l'avant, carrée à l'ouverture, un peu évasée aux coins.
            float u = (x - (Margin + Apex) * 0.5f) / ((Apex - Margin) * 0.5f), v = (y - Middle) / (78f + (u < 0f ? 6f * u * u : -4f * u));
            float k = u < 0f ? 9f : 2.4f;
            return 1f - Mathf.Pow(Mathf.Pow(Mathf.Abs(u), k) + Mathf.Pow(Mathf.Abs(v), k), 1f / k);
        }

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            var p = new Color[Width, Height];

            // Les tentacules traînent derrière : chaque coin a sa palette et sa gerbe.
            for (int corner = 2; corner >= 0; corner--)
            {
                string where = corner == 0 ? "du haut" : corner == 1 ? "du milieu" : "du bas";
                for (int group = 0; group < 2; group++)
                {
                    Tentacles(p, corner, group);
                    Swing(p, $"Tentacules {where} {group + 1}", Corners[corner], 7f, 290f, 0.8f, 2.6f, corner * 1.9f + group * 2.3f);
                }

                Paddle(p, corner);
                Swing(p, "Palette " + where, Corners[corner], 7f, 290f, 0.8f, 2.6f, corner * 1.9f);
            }

            Velarium(p);
            Still(p, "Voile");
            BellBody(p);
            Still(p, "Cloche");
            Glow(p);
            BeastCutter.Active?.Cut(p, new BeastPart { Name = "Lueur", Move = BeastMove.Spark, Pivot = N(380, 158), Flex = 0.55f, Rate = 1f });
            Eyes(p);

            PrehistoricArt.Body(p, 390f, 7f, 1f, 2.4f, 0f, Ink, 0.5f);
            if (BeastCutter.Active != null)
            {
                BodyWave wave = BeastCutter.Active.Wave;
                wave.Pulse = 0.17f;
                wave.Mouth = Margin;
                wave.Axis = Middle;
                BeastCutter.Active.Wave = wave;
            }

            PixelArt.SelectiveOutline(p, Ink, 0.62f);
            return p;
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }

        // =====================================================================
        // La cloche
        // =====================================================================

        /// <summary>Ce qu'on voit au travers du verre : l'eau sombre, l'estomac, les gonades, les canaux.</summary>
        private static Color Inside(float x, float y, out float organ)
        {
            organ = 0f;
            Color c = Color.Lerp(Deep, C(30, 70, 96), Mathf.PerlinNoise(x * 0.03f, y * 0.04f) * 0.6f);
            // Quatre gonades en feuilles : deux devant, bien nettes, deux au fond, plus sombres.
            (Vector2 At, float Dim)[] leaves = { (N(382, 120), 0.55f), (N(382, 180), 0.55f), (N(376, 196), 1f), (N(376, 116), 1f) };
            foreach ((Vector2 at, float dim) in leaves)
            {
                float u = (x - at.x) / 50f, v = (y - at.y) / (13f * (1f - u * u) * (0.7f + 0.5f * Mathf.PerlinNoise(x * 0.5f, at.y + y * 0.1f)));
                if (Mathf.Abs(u) >= 1f || Mathf.Abs(v) >= 1f) continue;
                float vein = Mathf.Abs(Mathf.Repeat(u * 7f + Mathf.Abs(v) * 1.4f, 1f) - 0.5f);
                c = Shade(Color.Lerp(Violet, Pink, Mathf.Abs(v) * 0.6f), dim * (vein < 0.1f ? 1.3f : 0.75f + 0.25f * (1f - Mathf.Abs(v))));
                organ = dim;
            }

            // L'estomac : un tube le long de l'axe, aux lèvres frisées près de la bouche.
            float half = Mathf.Lerp(3f, 9f, Mathf.Pow(Mathf.InverseLerp(430f, 304f, x), 2f)) + (x < 326f ? 4f * Mathf.Sin(y * 0.7f + x * 0.6f) : 0f), axis = Middle + 3f * Mathf.Sin(x * 0.05f);
            if (x > 300f && x < 432f && Mathf.Abs(y - axis) < half)
            {
                float f = (y - axis) / half;
                c = Shade(Color.Lerp(Pink, Light, 0.2f), 0.55f + 0.5f * (1f - f * f) + (x < 322f && Hash((int)x, (int)y, 1011) > 0.7f ? 0.2f : 0f));
                organ = 1f;
            }

            // Les canaux, fins.
            if (Mathf.Abs(y - Ridge - (x - 440f) * 0.32f) < 0.6f || Mathf.Abs(y - Ridge + (x - 440f) * 0.32f) < 0.6f) c = Color.Lerp(c, Light, 0.12f);
            return c;
        }

        private static void BellBody(Color[,] p)
        {
            for (int x = (int)Margin - 2; x <= Apex; x++)
            for (int y = 60; y <= 240; y++)
            {
                float inside = Bell(x, y);
                if (inside < 0f) continue;
                Color under = Inside(x, y, out float organ);
                // Le verre : presque clair au bord (on le voit de biais), plus transparent au milieu ; la face du haut prend la lumière.
                bool upper = y > Ridge + (x - Margin) * 0.04f;
                float rim = Mathf.Clamp01(1f - inside / 0.16f), cover = 0.2f + 0.62f * rim * rim - organ * 0.08f;
                Color glass = Shade(Glass, upper ? 1f : 0.7f);
                Color c = Color.Lerp(under, glass, cover);
                if (inside < 0.022f) c = Shade(Light, upper ? 1f : 0.8f);
                // L'arête entre les deux faces, et le reflet de la lumière sur le dessus.
                float ridge = Mathf.Abs(y - Ridge - (x - Margin) * 0.04f);
                if (ridge < 1.2f) c = Color.Lerp(c, Light, organ > 0.9f ? 0.15f : 0.4f);
                else if (ridge < 2.4f && !upper) c = Shade(c, 0.7f);
                if (upper && inside > 0.04f && inside < 0.1f && y > 200f) c = Color.Lerp(c, Light, 0.45f);
                // Les verrues de cellules urticantes.
                if (Hash(x / 3, y / 3, 1013) > 0.93f && x % 3 == 1 && y % 3 == 1) c = Color.Lerp(c, Light, 0.8f);
                p[x, y] = Solid(c);
            }

            // Les niches des yeux, creusées dans le verre.
            foreach (Vector2 at in new[] { EyeAt, SmallEyeAt })
            for (float x = -13f; x <= 13f; x += 0.5f)
            for (float y = -12f; y <= 12f; y += 0.5f)
            {
                float d = Mathf.Sqrt(x * x * 0.8f + y * y);
                if (d > 11.5f || d < 9.5f || x < -6f) continue;
                Dot(p, at + N(x, y), Solid(y > 0 ? Shade(Light, 0.9f) : Shade(Glass, 0.5f)));
            }
        }

        /// <summary>La lueur qui bat dans les gonades (<see cref="BeastMove.Spark"/>).</summary>
        private static void Glow(Color[,] p)
        {
            foreach (Vector2 at in new[] { N(376, 196), N(376, 116) })
            for (float x = -40f; x <= 40f; x += 0.5f)
            for (float y = -8f; y <= 8f; y += 0.5f)
            {
                float u = x / 40f, v = y / (8f * (1f - u * u));
                if (Mathf.Abs(u) >= 1f || Mathf.Abs(v) >= 1f) continue;
                Dot(p, at + N(x, y), Solid(Color.Lerp(C(255, 210, 246), Pink, Mathf.Abs(v) + Mathf.Abs(u) * 0.5f)));
            }
        }

        // =====================================================================
        // Les yeux
        // =====================================================================

        private static void EyeCluster(Color[,] p, Vector2 at, float r)
        {
            // La tige, puis la grappe : un grand oeil, un petit au-dessus, des points sombres autour.
            for (float k = 0f; k <= 8f; k += 0.5f) Disc(p, at.x - 8f + k, at.y, 1.6f, Solid(Shade(Glass, 0.9f)));
            Disc(p, at.x, at.y, r + 3.4f, Ink);
            Disc(p, at.x, at.y, r + 2.4f, Solid(Shade(Glass, 0.55f)));
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad;
                Disc(p, at.x + Mathf.Cos(a) * (r + 1.6f), at.y + Mathf.Sin(a) * (r + 1.6f), 1f, Ink);
            }

            for (float x = -r; x <= r; x += 0.5f)
            for (float y = -r; y <= r; y += 0.5f)
            {
                float d = Mathf.Sqrt(x * x + y * y) / r;
                if (d > 1f) continue;
                Dot(p, at + N(x, y), Solid(Color.Lerp(Gold, C(200, 90, 30), (d - 0.4f) * 1.7f)));
            }

            for (int i = 0; i < 4; i++)
            {
                Vector2 q = at + N(-r - 4f, (i - 1.5f) * 4f);
                Disc(p, q.x, q.y, 1.9f, Ink);
                Dot(p, q, Solid(Gold));
            }
        }

        private static void Eyes(Color[,] p)
        {
            EyeCluster(p, SmallEyeAt, 6f);
            Disc(p, SmallEyeAt.x, SmallEyeAt.y, 3.6f, Ink);
            Still(p, "Petit oeil");
            EyeCluster(p, EyeAt, 7.4f);
            Still(p, "Oeil");
            Disc(p, EyeAt.x, EyeAt.y, 4.4f, Ink);
            Dot(p, EyeAt + N(-2f, 2f), Solid(Color.white));
            EyeMoves(p, EyeAt, 7f, 7f, Shade(Glass, 0.55f));
        }

        // =====================================================================
        // Le voile, les palettes, les tentacules
        // =====================================================================

        /// <summary>Le vélarium : une collerette fine qui se resserre sur l'ouverture de la cloche.</summary>
        private static void Velarium(Color[,] p)
        {
            for (float y = 74f; y <= 226f; y += 0.5f)
            for (float x = Margin - 7f; x <= Margin + 2f; x += 0.5f)
            {
                float f = (y - Middle) / 76f, lip = Margin - 5f + 4f * f * f + 1.5f * Mathf.Sin(y * 0.45f);
                if (x < lip) continue;
                Dot(p, N(x, y), Solid(Color.Lerp(Shade(Glass, 0.75f), Light, Mathf.InverseLerp(Margin, lip, x) * 0.5f)));
            }
        }

        private static float Lean(int corner) => corner == 0 ? 0.32f : corner == 1 ? 0f : -0.3f;

        private static void Tentacles(Color[,] p, int corner, int group)
        {
            Vector2 root = Corners[corner];
            float lean = Lean(corner);

            // Une longue fibre annelée, de la palette jusqu'au bout effilé.
            for (int i = group; i < 6; i += 2)
            {
                float length = 220f + 90f * Hash(i, corner, 1015), wave = 7f + 8f * Hash(i, corner, 1017), phase = Hash(i, corner, 1019) * 6f;
                Vector2 from = root + N(-30f - i * 1.2f, lean * 36f + (i - 2.5f) * 2.6f);
                for (int pass = 0; pass < 2; pass++)
                for (float k = 0f; k <= 1f; k += 0.6f / length)
                {
                    Vector2 at = from + N(-length * k, (lean * 46f + (i - 2.5f) * 7f) * k * (2f - k) + Mathf.Sin(k * 9f + phase) * wave * k);
                    if (at.x < 1f || at.y < 1f || at.y > Height - 2f) continue;
                    float r = Mathf.Lerp(2.2f, 0.6f, k), ring = Mathf.Repeat(k * length / 8f, 1f);
                    bool bead = ring < 0.22f;
                    if (bead) r += 0.7f * (1f - k);
                    if (pass == 0)
                    {
                        Disc(p, at.x, at.y, r + 0.9f, Ink);
                        continue;
                    }

                    Color c = bead ? Color.Lerp(Band, Light, ring * 2.5f) : Shade(Glass, 0.45f + 0.3f * (1f - k));
                    Disc(p, at.x, at.y, r, Solid(c));
                    if (r > 1.2f) Dot(p, at + N(0, r * 0.5f), Solid(Color.Lerp(c, Light, 0.5f)));
                }
            }

        }

        /// <summary>La palette d'un coin : une lame plate et nervurée, d'où partent les tentacules.</summary>
        private static void Paddle(Color[,] p, int corner)
        {
            Vector2 root = Corners[corner];
            float lean = Lean(corner);
            Vector2 tip = root + N(-34f, lean * 40f);
            for (int pass = 0; pass < 2; pass++)
            for (float k = 0f; k <= 1f; k += 0.01f)
            {
                Vector2 at = Vector2.Lerp(root, tip, k);
                float r = Mathf.Lerp(6f, 8f, Mathf.Sin(k * Mathf.PI * 0.8f)) * (1f - k * 0.35f) + (pass == 0 ? 1f : 0f);
                for (float s = -r; s <= r; s += 0.5f)
                {
                    float f = s / r;
                    Color c = Mathf.Repeat(k * 6f, 1f) < 0.12f ? Shade(Glass, 0.6f) : Color.Lerp(Shade(Glass, 0.8f + 0.3f * f), Light, Mathf.Abs(f) > 0.8f ? 0.5f : 0f);
                    Dot(p, at + N(-lean * s * 0.6f, s), pass == 0 ? Ink : Solid(c));
                }
            }
        }
    }
}
