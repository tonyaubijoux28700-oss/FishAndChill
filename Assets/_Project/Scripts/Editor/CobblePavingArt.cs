using System.Collections.Generic;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les petits pavés ronds de l'île Mahana : des pierres bombées de formes libres, qui ne se répètent que toutes les
    /// <see cref="Phases"/> cases, avec une bordure de pierres le long de l'herbe et une petite ombre à son pied.
    /// Images [x, y], y = 0 en bas, 32 px par case. Le dessin dépend du masque des 4 coins (<see cref="SmoothTerrain"/>)
    /// et de la place de la case dans le motif ; les bords se raccordent d'une case à l'autre.
    /// </summary>
    public static class CobblePavingArt
    {
        public const int Size = 32;
        public const int Phases = 4;

        private const int Period = Size * Phases;
        private const int StonesPerSide = 9;   // pierres par côté du motif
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

        /// <summary>Le motif entier (Phases × Phases cases), qui se raccorde à lui-même : des cellules autour de points en quinconce, un peu décalés.</summary>
        public static Color[,] Pattern()
        {
            const double spacing = (double)Period / StonesPerSide;
            var random = new System.Random(5);
            var stones = new List<(double x, double y, Color color)>();
            for (int j = 0; j < StonesPerSide; j++)
            {
                for (int i = 0; i < StonesPerSide; i++)
                {
                    double x = (i + 0.5 + (j % 2 == 0 ? 0.25 : -0.25) + (random.NextDouble() - 0.5) * 0.5) * spacing;
                    double y = (j + 0.5 + (random.NextDouble() - 0.5) * 0.5) * spacing;
                    Color stone = Stones[random.Next(Stones.Length)];
                    stones.Add((x, y, Shade(stone, 0.98f + (float)random.NextDouble() * 0.05f)));
                }
            }

            double Near(double d) => d - Period * System.Math.Round(d / Period);   // le motif se répète : on prend le voisin le plus proche

            // Calculé de haut en bas, puis rangé avec y = 0 en bas.
            var p = new Color[Period, Period];
            for (int y = 0; y < Period; y++)
            {
                for (int x = 0; x < Period; x++)
                {
                    int own = 0;
                    double best = double.MaxValue, dx = 0, dy = 0;
                    for (int s = 0; s < stones.Count; s++)
                    {
                        double a = Near(x + 0.5 - stones[s].x), b = Near(y + 0.5 - stones[s].y);
                        if (a * a + b * b >= best) continue;
                        best = a * a + b * b;
                        own = s;
                        dx = a;
                        dy = b;
                    }

                    // Distance au bord de la pierre : la limite avec la voisine la plus proche, ou l'arrondi.
                    double limit = double.MaxValue, ex = 0, ey = 0;
                    for (int s = 0; s < stones.Count; s++)
                    {
                        if (s == own) continue;
                        double a = Near(x + 0.5 - stones[s].x), b = Near(y + 0.5 - stones[s].y);
                        double nx = dx - a, ny = dy - b, length = System.Math.Sqrt(nx * nx + ny * ny);
                        double d = (a * a + b * b - best) / (2 * length);
                        if (d >= limit) continue;
                        limit = d;
                        ex = nx / length;
                        ey = ny / length;
                    }

                    double radius = System.Math.Sqrt(best), round = spacing * 0.64 - radius;
                    limit -= 0.75;   // moitié du joint
                    double edge = System.Math.Min(limit, round);
                    Color c;
                    if (edge < 0)
                    {
                        c = Noise(x, y) > 0.5f ? Color.Lerp(Joint, Moss, 0.55f) : Shade(Joint, 0.97f);
                    }
                    else
                    {
                        // Bombé : le bord tourné vers le haut et la gauche est éclairé, l'autre à l'ombre.
                        double lx = round < limit ? dx / radius : ex, ly = round < limit ? dy / radius : ey;
                        float light = -(float)(lx * 0.5 + ly * 0.85);
                        float k = edge < 1.15 ? 1f + light * 0.12f : edge < 2.3 ? 1f + light * 0.04f : 1f;
                        c = Shade(stones[own].color, k + Noise(x * 3, y * 3) * 0.015f);
                        if ((x * 29 + y * 13) % 71 == 0) c = Shade(c, 0.93f);
                    }

                    p[x, Period - 1 - y] = c;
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

        /// <summary>Un point de la bordure : pierres mises bout à bout le long du bord, bombées, joint côté pavés.</summary>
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
