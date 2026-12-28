using System;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Dessins du carnet de licences et de la carte du monde : un tampon encré par zone (72 × 72, cadre et emblème à lui,
    /// encre un peu usée), le carnet de cuir ouvert, l'emplacement vide, les cadenas et la brume des zones trop lointaines.
    /// </summary>
    public static class LicenceArt
    {
        public const int StampSize = 72;
        public const int BookWidth = 400;
        public const int BookHeight = 154;

        private static bool[,] _ink;

        /// <summary>Le tampon d'une zone ; l'origine des emblèmes est au centre, y vers le haut.</summary>
        public static Color[,] Stamp(string zoneId)
        {
            switch (zoneId)
            {
                case "IleMahana": return Print(0, 0, new Color(0.12f, 0.48f, 0.42f), Palm);
                case "LacAnnecy": return Print(1, 2, new Color(0.18f, 0.37f, 0.63f), AlpineLake);
                case "FleuveAmazone": return Print(2, 3, new Color(0.29f, 0.48f, 0.16f), Piranha);
                case "BaieJaponaise": return Print(3, 0, new Color(0.69f, 0.23f, 0.20f), Torii);
                case "Maldives": return Print(4, 5, new Color(0.17f, 0.42f, 0.69f), Manta);
                case "GrandeBarriere": return Print(5, 3, new Color(0.11f, 0.54f, 0.54f), Turtle);
                case "CoteDesSquelettes": return Print(6, 4, new Color(0.54f, 0.35f, 0.16f), Bones);
                case "FjordsNorvege": return Print(7, 2, new Color(0.23f, 0.29f, 0.54f), Rorbu);
                case "BaieHaLong": return Print(8, 1, new Color(0.63f, 0.32f, 0.18f), Junk);
                case "Banquise": return Print(9, 4, new Color(0.25f, 0.50f, 0.62f), Iceberg);
                default: return Print(10, 0, new Color(0.35f, 0.35f, 0.35f), () => Oval(0, 0, 8, 8, true));
            }
        }

        private static Color[,] Print(int seed, int frame, Color ink, Action emblem)
        {
            _ink = new bool[StampSize, StampSize];
            Fill((x, y) => { float r = Frame(frame, x, y); return (r <= 34.5f && r >= 32f) || (r <= 30f && r >= 29f); }, true);
            bool[,] border = _ink;
            _ink = new bool[StampSize, StampSize];
            emblem();
            var pixels = new Color[StampSize, StampSize];
            var random = new System.Random(seed + 3);
            for (int x = 0; x < StampSize; x++)
            {
                for (int y = 0; y < StampSize; y++)
                {
                    bool on = border[x, y] || (_ink[x, y] && Frame(frame, x + 0.5f - StampSize / 2f, y + 0.5f - StampSize / 2f) < 27.5f);
                    // Encre usée par plaques, avec un peu de grain.
                    float wear = Mathf.PerlinNoise(x * 0.16f + seed * 7, y * 0.16f) * 0.7f + (float)random.NextDouble() * 0.3f;
                    pixels[x, y] = on ? new Color(ink.r, ink.g, ink.b, wear < 0.2f ? 0.35f : wear < 0.3f ? 0.7f : 0.95f) : Color.clear;
                }
            }

            _ink = null;
            return pixels;
        }

        /// <summary>Distance au centre selon la forme du cadre : rond, carré, hexagone, festonné, octogone, ovale.</summary>
        private static float Frame(int shape, float x, float y)
        {
            float r = Mathf.Sqrt(x * x + y * y);
            switch (shape)
            {
                case 0: return r;
                case 1: return Mathf.Max(Mathf.Abs(x), Mathf.Abs(y) * 1.12f);
                case 2: return Mathf.Max(Mathf.Abs(x) * 0.98f, Mathf.Abs(x) * 0.5f + Mathf.Abs(y) * 0.94f);
                case 3: return r * (1f + 0.035f * Mathf.Cos(Mathf.Atan2(y, x) * 16));
                case 4: return Mathf.Max(Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)), (Mathf.Abs(x) + Mathf.Abs(y)) * 0.72f);
                default: return Mathf.Sqrt(x * x + y * y * 1.35f);
            }
        }

        // ---------- Emblèmes ----------

        private static void Palm()
        {
            Bow(-2, -15, -5, -2, 3, 9, 1.5f);
            Bow(3, 10, -8, 17, -15, 7, 1.4f);
            Bow(3, 10, 13, 17, 18, 6, 1.4f);
            Bow(3, 10, -3, 20, -9, 18, 1.4f);
            Bow(3, 10, 9, 21, 15, 16, 1.4f);
            Bow(3, 10, -3, 10, -9, 1, 1.4f);
            Bow(3, 10, 9, 9, 12, 0, 1.4f);
            Oval(1, 7, 1.8f, 1.8f, true);
            Oval(6, 7, 1.8f, 1.8f, true);
            Shape(true, -17, -17, -10, -13, 0, -12, 10, -13, 17, -17);
            Wave(19, -20);
            Oval(-14, -3, 3.2f, 3.2f, true);
        }

        private static void AlpineLake()
        {
            Shape(true, -24, -5, -8, 20, 1, 5, 8, 14, 24, -5);
            Shape(false, -13.5f, 8, -8, 16.5f, -2.5f, 8, -5.5f, 10, -8, 6, -10.5f, 10);
            Shape(false, 4, 6, 8, 11, 13, 5, 10, 6.5f, 8, 3, 6, 6);
            Fill((x, y) => y < -1 && y > -5 && Mathf.Abs(x) < 24, false);
            foreach (float at in new[] { -17f, -11f, 12f, 18f }) Shape(true, at - 3.5f, -6, at, 2.5f, at + 3.5f, -6);
            Line(-21, -6, 21, -6, 0.8f);
            Wave(18, -11);
            Wave(14, -16);
            Wave(8, -21);
        }

        private static void Piranha()
        {
            Oval(-3, 0, 15, 11, true);
            Shape(true, 9, 0, 20, 10, 17, 0, 20, -10);
            Shape(true, -8, 9, 0, 17, 7, 8);
            Shape(true, -4, -9, 2, -16, 6, -8);
            Oval(-10, 4, 2.8f, 2.8f, false);
            Oval(-10, 4, 1.2f, 1.2f, true);
            Shape(false, -20, -1, -14, -3, -12, -1, -10, -4, -8, -2, -6, -5, -8, -6, -10, -5, -12, -7, -14, -5, -20, -6);
            for (int k = 0; k < 3; k++) Line(-1 + k * 4, 3, 1 + k * 4, -3, 0.6f, false);
        }

        private static void Torii()
        {
            Fill((x, y) => y > 9.5f && y < 13.5f + Mathf.Abs(x) * 0.12f && Mathf.Abs(x) < 20, true);
            Fill((x, y) => y > 2 && y < 5 && Mathf.Abs(x) < 16, true);
            Line(-10, 10, -12, -14, 1.8f);
            Line(10, 10, 12, -14, 1.8f);
            Line(0, 10, 0, 4, 1.4f);
            Wave(20, -17);
            Wave(14, -21);
        }

        private static void Manta()
        {
            Shape(true, 0, 10, -6, 9, -14, 5, -23, -2, -13, -3, -5, -8, 0, -10, 5, -8, 13, -3, 23, -2, 14, 5, 6, 9);
            Line(-4, 9, -5, 14, 1.4f);
            Line(4, 9, 5, 14, 1.4f);
            Bow(0, -9, 1, -16, 6, -20, 0.9f);
            Oval(-6, 7, 1, 1, false);
            Oval(6, 7, 1, 1, false);
            for (int k = 0; k < 3; k++)
            {
                Line(-6 + k, 2 - k * 3, -3 + k, 1 - k * 3, 0.5f, false);
                Line(6 - k, 2 - k * 3, 3 - k, 1 - k * 3, 0.5f, false);
            }
        }

        private static void Turtle()
        {
            Oval(0, -1, 11, 14, true);
            Oval(0, 16, 4, 5, true);
            foreach (int s in new[] { -1, 1 })
            {
                Shape(true, s * 7, 8, s * 20, 14, s * 22, 3, s * 10, 3);
                Shape(true, s * 7, -9, s * 16, -15, s * 13, -19, s * 4, -13);
                Oval(s * 1.8f, 17, 0.8f, 0.8f, false);
            }

            Shape(false, 0, 8, -5, 4, -5, -3, 0, -7, 5, -3, 5, 4);
            Shape(true, 0, 6, -3.6f, 3, -3.6f, -2, 0, -5, 3.6f, -2, 3.6f, 3);
            foreach (int s in new[] { -1, 1 })
            {
                Line(s * 5, 4, s * 10, 7, 0.6f, false);
                Line(s * 5, -3, s * 10, -6, 0.6f, false);
            }

            Line(0, 8, 0, 13, 0.6f, false);
            Line(0, -7, 0, -15, 0.6f, false);
        }

        private static void Bones()
        {
            Shape(true, -22, 8, -18, 14, -9, 13, -7, 6, -10, 0, -18, 0);
            Oval(-14, 8, 2.4f, 2.4f, false);
            Shape(false, -23, 5, -16, 4, -16, 2.5f, -23, 2);
            Line(-8, 6, 16, 6, 1.3f);
            for (int k = 0; k < 5; k++)
            {
                float h = 7 - k * 1.1f;
                Bow(-3 + k * 4, 6, -1 + k * 4, 6 + h * 0.6f, k * 4, 6 + h, 1);
                Bow(-3 + k * 4, 6, -1 + k * 4, 6 - h * 0.6f, k * 4, 6 - h, 1);
            }

            Shape(true, 14, 6, 22, 14, 20, 6, 22, -2);
            Fill((x, y) => Mathf.Abs(y + 10.5f - Mathf.Sin(x * 0.16f + 1) * 3) < 1.5f && Mathf.Abs(x) < 22, true);
            Fill((x, y) => Mathf.Abs(y + 16f - Mathf.Sin(x * 0.2f + 3) * 2) < 1f && Mathf.Abs(x) < 17, true);
        }

        private static void Rorbu()
        {
            Shape(true, -26, -7, -26, 12, -19, 20, -13, 10, -10, -7);
            Shape(true, 26, -7, 26, 14, 20, 18, 14, 8, 9, -7);
            Shape(false, -22.5f, 13, -19, 17, -15.5f, 11, -18, 12, -20, 9);
            Shape(false, 16.5f, 10, 20, 15.5f, 23.5f, 12, 21, 11.5f, 19, 8);
            Shape(true, -7, 1, 0, 8, 7, 1, 7, -1, -7, -1);
            Fill((x, y) => Mathf.Abs(x) < 5.4f && y > -7 && y <= 0, true);
            Fill((x, y) => Mathf.Abs(x) < 1.5f && y > -7 && y < -2, false);
            Fill((x, y) => Mathf.Abs(x) < 1.4f && Mathf.Abs(y - 3) < 1.2f, false);
            Line(-22, -8, 22, -8, 0.9f);
            foreach (float at in new[] { -5f, 0f, 5f }) Line(at, -8, at, -12, 0.7f);
            Wave(20, -14);
            Wave(13, -19);
        }

        private static void Junk()
        {
            Shape(true, -19, -9, -14, -15, 12, -15, 20, -7, 12, -9);
            Sail(-9, 14, 8);
            Sail(3, 20, 10);
            Sail(14, 9, 6);
            Wave(20, -19);
        }

        private static void Sail(float x, float top, float width)
        {
            Shape(true, x - width * 0.45f, -6, x - width * 0.7f, top * 0.5f, x, top, x + width * 0.55f, top * 0.55f, x + width * 0.5f, -6);
            for (int k = 1; k < 4; k++) Line(x - width, -6 + k * (top + 6) / 4.5f, x + width, -5 + k * (top + 6) / 4.5f, 0.55f, false);
        }

        private static void Iceberg()
        {
            Shape(true, -14, 0, -10, 10, -5, 12, 1, 20, 7, 11, 12, 8, 15, 0);
            Line(1, 19, -2, 9, 0.6f, false);
            Line(-2, 9, 2, 1, 0.6f, false);
            Line(7, 11, 6, 2, 0.6f, false);
            Fill((x, y) => Mathf.Abs(y + 1.5f) < 1.2f && Mathf.Abs(x) < 21, true);
            Shape(true, -17, -4, -11, -13, -5, -17, 1, -22, 8, -15, 14, -11, 18, -4);
            Fill((x, y) => y < -4.5f && (int)(x + y + 200) % 4 < 2 && Distance(x, y, 0, -9, 2, -11) < 8, false);
        }

        // ---------- Traits ----------

        private static void Fill(Func<float, float, bool> inside, bool on)
        {
            for (int i = 0; i < StampSize; i++)
            {
                for (int j = 0; j < StampSize; j++)
                {
                    if (inside(i + 0.5f - StampSize / 2f, j + 0.5f - StampSize / 2f)) _ink[i, j] = on;
                }
            }
        }

        private static float Distance(float x, float y, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax;
            float dy = by - ay;
            float t = Mathf.Clamp01(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy + 1e-5f));
            return Mathf.Sqrt((x - ax - t * dx) * (x - ax - t * dx) + (y - ay - t * dy) * (y - ay - t * dy));
        }

        private static void Line(float ax, float ay, float bx, float by, float r, bool on = true) => Fill((x, y) => Distance(x, y, ax, ay, bx, by) <= r, on);

        private static void Oval(float cx, float cy, float rx, float ry, bool on)
            => Fill((x, y) => (x - cx) * (x - cx) / (rx * rx) + (y - cy) * (y - cy) / (ry * ry) <= 1, on);

        /// <summary>Un trait courbe (Bézier) de A à B, tiré vers M.</summary>
        private static void Bow(float ax, float ay, float mx, float my, float bx, float by, float r)
        {
            var from = new Vector2(ax, ay);
            for (int k = 1; k <= 10; k++)
            {
                float t = k / 10f;
                Vector2 to = (1 - t) * (1 - t) * new Vector2(ax, ay) + 2 * t * (1 - t) * new Vector2(mx, my) + t * t * new Vector2(bx, by);
                Line(from.x, from.y, to.x, to.y, r);
                from = to;
            }
        }

        private static void Wave(float half, float at) => Fill((x, y) => Mathf.Abs(x) <= half && Mathf.Abs(y - at - Mathf.Sin(x * 0.75f) * 1.2f) <= 0.9f, true);

        /// <summary>Un polygone plein (points x, y à la suite).</summary>
        private static void Shape(bool on, params float[] p)
        {
            int n = p.Length / 2;
            Fill((x, y) =>
            {
                bool inside = false;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    if ((p[2 * i + 1] > y) != (p[2 * j + 1] > y) && x < (p[2 * j] - p[2 * i]) * (y - p[2 * i + 1]) / (p[2 * j + 1] - p[2 * i + 1]) + p[2 * i]) inside = !inside;
                }

                return inside;
            }, on);
        }

        // ---------- Carnet, cadenas et brume ----------

        /// <summary>Le carnet ouvert : cuir bordeaux à filet d'or, deux pages crème lignées, pliure ombrée.</summary>
        public static Color[,] Book()
        {
            var pixels = new Color[BookWidth, BookHeight];
            var random = new System.Random(5);
            for (int x = 0; x < BookWidth; x++)
            {
                for (int y = 0; y < BookHeight; y++)
                {
                    int edge = Mathf.Min(Mathf.Min(x, BookWidth - 1 - x), Mathf.Min(y, BookHeight - 1 - y));
                    int corner = Mathf.Min(x, BookWidth - 1 - x) + Mathf.Min(y, BookHeight - 1 - y);
                    if (corner < 3) continue;
                    Color c;
                    if (edge >= 6)
                    {
                        float fold = Mathf.Abs(x + 0.5f - BookWidth / 2f);
                        c = new Color(0.94f, 0.89f, 0.77f);
                        if (y % 8 == 3) c = Color.Lerp(c, new Color(0.78f, 0.68f, 0.48f), 0.35f);
                        if (random.NextDouble() < 0.02) c = Color.Lerp(c, new Color(0.70f, 0.58f, 0.40f), 0.25f);
                        if (fold < 16) c = Color.Lerp(c, new Color(0.48f, 0.36f, 0.21f), Mathf.Round((1f - fold / 16f) * 5f) / 5f * 0.55f);
                        if (edge < 8) c = Color.Lerp(c, new Color(0.48f, 0.36f, 0.21f), 0.25f);
                        if (fold < 1f) c = new Color(0.36f, 0.26f, 0.16f);
                    }
                    else if (edge == 3) c = new Color(0.84f, 0.67f, 0.32f);
                    else
                    {
                        c = new Color(0.40f, 0.15f, 0.20f);
                        if (edge == 0 || corner < 4) c = new Color(0.16f, 0.06f, 0.08f);
                        else if (y >= BookHeight - 3) c = new Color(0.54f, 0.24f, 0.29f);
                        else if (random.NextDouble() < 0.15) c = new Color(0.35f, 0.12f, 0.17f);
                    }

                    pixels[x, y] = c;
                }
            }

            return pixels;
        }

        /// <summary>L'emplacement d'un tampon : un cercle en tirets, à l'encre pâle.</summary>
        public static Color[,] EmptyStamp()
        {
            var pixels = new Color[StampSize, StampSize];
            for (int x = 0; x < StampSize; x++)
            {
                for (int y = 0; y < StampSize; y++)
                {
                    float dx = x + 0.5f - StampSize / 2f;
                    float dy = y + 0.5f - StampSize / 2f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    bool dash = Mathf.Repeat(Mathf.Atan2(dy, dx) / (2f * Mathf.PI) * 20f, 1f) < 0.6f;
                    if (r < 31f && r > 29f && dash) pixels[x, y] = new Color(0.68f, 0.58f, 0.40f);
                }
            }

            return pixels;
        }

        /// <summary>Un cadenas de 12 × 14 : doré si la licence est à vendre, gris si la zone est trop loin.</summary>
        public static Color[,] Lock(bool open)
        {
            var pixels = new Color[12, 14];
            var ink = new Color(0.10f, 0.07f, 0.04f);
            var steel = new Color(0.79f, 0.82f, 0.86f);
            Color body = open ? new Color(0.94f, 0.73f, 0.23f) : new Color(0.47f, 0.51f, 0.56f);
            PixelArt.Rect(pixels, 2, 7, 9, 13, ink);
            PixelArt.Rect(pixels, 3, 7, 8, 12, steel);
            PixelArt.Rect(pixels, 4, 7, 7, 11, ink);
            PixelArt.Rect(pixels, 5, 7, 6, 10, Color.clear);
            PixelArt.Rect(pixels, 0, 0, 11, 7, ink);
            PixelArt.Rect(pixels, 1, 1, 10, 6, body);
            PixelArt.Rect(pixels, 1, 6, 10, 6, Color.Lerp(body, Color.white, 0.45f));
            PixelArt.Rect(pixels, 1, 1, 10, 1, Color.Lerp(body, Color.black, 0.25f));
            PixelArt.Rect(pixels, 5, 2, 6, 4, ink);
            return pixels;
        }

        /// <summary>Un banc de brume, posé sur les zones où le voilier ne peut pas encore aller.</summary>
        public static Color[,] Mist()
        {
            var pixels = new Color[40, 20];
            for (int x = 0; x < 40; x++)
            {
                for (int y = 0; y < 20; y++)
                {
                    float a = 0f;
                    foreach (Vector3 puff in new[] { new Vector3(11, 9, 9), new Vector3(21, 12, 9), new Vector3(30, 8, 8) })
                    {
                        a = Mathf.Max(a, 1.25f - Mathf.Sqrt((x - puff.x) * (x - puff.x) + (y - puff.y) * (y - puff.y) * 1.56f) / puff.z);
                    }

                    pixels[x, y] = new Color(0.80f, 0.86f, 0.90f, Mathf.Min(3f, Mathf.Round(Mathf.Max(0f, a) * 3f)) / 3f * 0.62f);
                }
            }

            return pixels;
        }
    }
}
