using System.Collections.Generic;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les dalles de l'île Mahana : carrés et rectangles de tailles mélangées, emboîtés, qui ne se répètent que toutes les
    /// <see cref="Phases"/> cases, avec une bordure de pierres le long de l'herbe et une petite ombre à son pied.
    /// Images [x, y], y = 0 en bas, 32 px par case. Le dessin dépend du masque des 4 coins (<see cref="SmoothTerrain"/>)
    /// et de la place de la case dans le motif ; les bords se raccordent d'une case à l'autre.
    /// </summary>
    public static class SlabPavingArt
    {
        public const int Size = 32;
        public const int Phases = 4;

        private const int Period = Size * Phases;
        private const int Module = 16;
        private const float KerbWidth = 6.5f;
        private const int KerbStone = 16;

        private static readonly Color Joint = new Color(0.64f, 0.58f, 0.47f);
        private static readonly Color Moss = new Color(0.47f, 0.62f, 0.33f);
        private static readonly Color Kerb = new Color(0.76f, 0.71f, 0.62f);
        private static readonly Color[] Stones =
        {
            new Color(0.84f, 0.78f, 0.67f), new Color(0.80f, 0.74f, 0.63f), new Color(0.87f, 0.82f, 0.72f),
            new Color(0.78f, 0.73f, 0.64f), new Color(0.83f, 0.75f, 0.63f), new Color(0.81f, 0.77f, 0.69f),
        };

        private static int Wrap(int v, int n) => ((v % n) + n) % n;

        private static Color Shade(Color c, float k) => new Color(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k), 1f);

        private static float Noise(int x, int y)
        {
            float a = Mathf.PI * 2f / Period;
            return (Mathf.Sin(x * a + 1f) * Mathf.Cos(y * a * 2f) + Mathf.Sin((x + y) * a * 2f + 2f) * 0.6f + Mathf.Cos((2 * x - y) * a + 0.5f) * 0.5f) / 2.1f;
        }

        /// <summary>Le motif entier (Phases × Phases cases), qui se raccorde à lui-même.</summary>
        public static Color[,] Pattern()
        {
            const int n = Period / Module;
            var taken = new bool[n, n];
            var random = new System.Random(11);
            (int w, int h, double chance)[] sizes = { (2, 2, 0.26), (3, 2, 0.14), (2, 1, 0.24), (1, 2, 0.22), (2, 3, 0.08), (1, 1, 0.06) };
            var slabs = new List<RectInt>();
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    if (taken[x, y]) continue;
                    int w = 1, h = 1;
                    for (int attempt = 0; attempt < 40; attempt++)
                    {
                        double roll = random.NextDouble(), sum = 0;
                        int i = 0;
                        for (; i < sizes.Length - 1; i++)
                        {
                            sum += sizes[i].chance;
                            if (roll < sum) break;
                        }

                        bool free = true;
                        for (int a = 0; a < sizes[i].w; a++)
                        {
                            for (int b = 0; b < sizes[i].h; b++) free &= !taken[Wrap(x + a, n), Wrap(y + b, n)];
                        }

                        if (!free) continue;
                        w = sizes[i].w;
                        h = sizes[i].h;
                        break;
                    }

                    for (int a = 0; a < w; a++)
                    {
                        for (int b = 0; b < h; b++) taken[Wrap(x + a, n), Wrap(y + b, n)] = true;
                    }

                    slabs.Add(new RectInt(x * Module, y * Module, w * Module, h * Module));
                }
            }

            // Dessiné de haut en bas (j = 0 en haut de la dalle), puis rangé avec y = 0 en bas.
            var p = new Color[Period, Period];
            for (int q = 1; q <= slabs.Count; q++)
            {
                RectInt r = slabs[q - 1];
                Color stone = Stones[random.Next(Stones.Length)];
                int right = r.width - 2, bottom = r.height - 2;
                for (int i = 0; i < r.width; i++)
                {
                    for (int j = 0; j < r.height; j++)
                    {
                        int x = Wrap(r.x + i, Period), y = Wrap(r.y + j, Period);
                        bool corner = (i == 0 || i == right) && (j == 0 || j == bottom);
                        Color c;
                        if (i > right || j > bottom || corner)
                        {
                            c = Noise(x + q * 7, y) > 0.45f ? Color.Lerp(Joint, Moss, 0.6f) : Joint;
                        }
                        else
                        {
                            // Arête du haut et de gauche éclairée, bas et droite à l'ombre.
                            float k = j == 0 || i == 0 ? 1.07f : j == bottom || i == right ? 0.90f : 1f;
                            c = Shade(stone, k + Noise(x * 2 + q * 31, y * 2) * 0.025f);
                            if ((x * 31 + y * 17 + q * 5) % 61 == 0) c = Shade(c, 0.93f);
                        }

                        p[x, Period - 1 - y] = c;
                    }
                }

                // Petite fissure sur quelques grandes dalles.
                if (r.width * r.height < 512 || random.NextDouble() >= 0.4) continue;
                int cx = r.x + 5 + random.Next(r.width - 12);
                for (int k = 0; k < 7; k++)
                {
                    p[Wrap(cx, Period), Period - 1 - Wrap(r.y + 3 + k, Period)] = Shade(stone, 0.84f);
                    if (random.Next(2) == 0) cx += random.Next(3) - 1;
                }
            }

            return p;
        }

        /// <summary>Une tuile de la double grille : le motif à la place (phaseX, phaseY), découpé selon le masque, avec sa bordure.</summary>
        public static Color[,] Tile(Color[,] pattern, int mask, int phaseX, int phaseY)
        {
            SmoothTerrain.MaskCorners(mask, out float bl, out float br, out float tl, out float tr);
            float Field(int x, int y) => SmoothTerrain.Field(bl, br, tl, tr, (x + 0.5f) / Size, (y + 0.5f) / Size);
            bool Inside(int x, int y) => Field(x, y) > SmoothTerrain.Threshold;

            var p = new Color[Size, Size];
            int reach = Mathf.CeilToInt(KerbWidth);
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    if (!Inside(x, y))
                    {
                        p[x, y] = Inside(x, y + 1) || Inside(x, y + 2) ? new Color(0.08f, 0.10f, 0.05f, 0.28f) : Color.clear;   // ombre au pied
                        continue;
                    }

                    int wx = phaseX * Size + x, wy = phaseY * Size + y;
                    p[x, y] = pattern[wx, wy];
                    if (mask == 15) continue;

                    float distance = float.MaxValue;
                    int ox = 0, oy = 0;
                    for (int a = -reach; a <= reach; a++)
                    {
                        for (int b = -reach; b <= reach; b++)
                        {
                            float d = Mathf.Sqrt(a * a + b * b);
                            if (d >= distance || Inside(x + a, y + b)) continue;
                            distance = d;
                            ox = a;
                            oy = b;
                        }
                    }

                    if (distance <= KerbWidth) p[x, y] = KerbPixel(wx, wy, distance, ox, oy, Field(x + 2, y) - Field(x - 2, y), Field(x, y + 2) - Field(x, y - 2));
                }
            }

            return p;
        }

        /// <summary>Un point de la bordure : pierres mises bout à bout le long du bord, bombées, joint côté dalles.</summary>
        private static Color KerbPixel(int x, int y, float distance, int ox, int oy, float gx, float gy)
        {
            int along = Mathf.Abs(gx) > Mathf.Abs(gy) * 1.6f ? y
                : Mathf.Abs(gy) > Mathf.Abs(gx) * 1.6f ? x
                : (int)((x - Mathf.Sign(gx * gy) * y) / 1.42f + 2000f);
            int k = along % KerbStone, stone = along / KerbStone;
            if (distance > 5.4f || k == KerbStone - 1) return Shade(Joint, 0.9f);

            float light = (-ox * 0.5f + oy * 0.85f) / Mathf.Max(1f, distance);
            float shade = distance < 1.3f ? 1f + light * 0.13f : distance > 4.2f ? 1f - light * 0.08f : 1f;
            if (k == 0) shade *= 1.05f;
            else if (k == KerbStone - 2) shade *= 0.93f;
            return Shade(Kerb, shade * (0.97f + stone * 5 % 4 * 0.025f));
        }
    }
}
