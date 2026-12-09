using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Sol et mer de l'île principale dans le style en volume (32 px par case, comme <see cref="VolumeCanvas"/>) : herbe, sable,
    /// pavés, lagon et mer du large animée. Tableaux [x, y], y = 0 en bas ; tous les motifs sont périodiques sur 32 pixels pour que les tuiles
    /// se raccordent sans couture (les touffes, fleurs et coquillages qui débordent reviennent de l'autre côté).
    /// Les autres zones gardent leurs tuiles à 16 px (<see cref="TileArt"/>).
    /// </summary>
    public static class VolumeGroundArt
    {
        public const int Size = 32;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static Color Shade(Color c, float k) => new Color(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k), c.a);

        private static int Wrap(int v) => ((v % Size) + Size) % Size;

        private static void Set(Color[,] p, int x, int y, Color c) => p[Wrap(x), Wrap(y)] = c;

        /// <summary>Bruit doux périodique sur 32 px (entre -1 et 1), pour des plaques de teinte.</summary>
        internal static float Patches(int x, int y, int seed)
        {
            float a = Mathf.PI * 2f / Size;
            return (Mathf.Sin((x + seed * 3) * a) * Mathf.Cos((y - seed) * a)
                + 0.6f * Mathf.Sin((x + y + seed * 7) * a * 2f) + 0.4f * Mathf.Cos((x * 2 - y + seed) * a)) / 2f;
        }

        /// <summary>Petite boule éclairée d'en haut à gauche (fleur, galet, coquillage), avec une ombre portée au sol.</summary>
        internal static void Ball(Color[,] p, float cx, float cy, float rx, float ry, Color color, bool shadow = true)
        {
            if (shadow)
            {
                for (int x = Mathf.FloorToInt(cx - rx); x <= Mathf.CeilToInt(cx + rx + 1); x++)
                {
                    for (int y = Mathf.FloorToInt(cy - ry - 1); y <= Mathf.CeilToInt(cy + ry); y++)
                    {
                        float u = (x + 0.5f - cx - 1f) / rx, v = (y + 0.5f - cy + 1f) / ry;
                        if (u * u + v * v <= 1f)
                        {
                            Color under = p[Wrap(x), Wrap(y)];
                            Set(p, x, y, Shade(under, 0.78f));
                        }
                    }
                }
            }

            for (int x = Mathf.FloorToInt(cx - rx); x <= Mathf.CeilToInt(cx + rx); x++)
            {
                for (int y = Mathf.FloorToInt(cy - ry); y <= Mathf.CeilToInt(cy + ry); y++)
                {
                    float u = (x + 0.5f - cx) / rx, v = (y + 0.5f - cy) / ry;
                    float d = u * u + v * v;
                    if (d > 1f) continue;
                    float light = 1f + (-u * 0.45f + v * 0.55f) * 0.35f - d * 0.12f;
                    light = Mathf.Round(light * 6f) / 6f;
                    Set(p, x, y, Shade(color, light));
                }
            }
        }

        // ---------- Herbe ----------

        /// <summary>Herbe : plaques de teinte douces, touffes de brins éclairées ; variante 1 = hibiscus, 2 = frangipanier.</summary>
        public static Color[,] Grass(int variant)
        {
            Color baseColor = C(0.33f, 0.65f, 0.31f);
            Color dark = C(0.26f, 0.55f, 0.27f);
            Color light = C(0.42f, 0.73f, 0.35f);
            Color tip = C(0.56f, 0.82f, 0.40f);
            var p = new Color[Size, Size];
            var random = new System.Random(900 + variant);

            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = Patches(x, y, 2) + (float)(random.NextDouble() - 0.5) * 0.5f;
                    p[x, y] = n < -0.45f ? dark : n > 0.5f ? light : baseColor;
                }
            }

            // Touffes : ombre au pied, brins sombres à la base, pointes claires.
            (int x, int y)[] tufts = { (4, 5), (21, 3), (13, 14), (27, 17), (6, 25), (19, 27) };
            foreach ((int tx0, int ty) in tufts)
            {
                int tx = tx0 + variant * 5;
                Set(p, tx, ty - 1, Shade(dark, 0.9f));
                Set(p, tx + 1, ty - 1, Shade(dark, 0.9f));

                int[] heights = (tx0 + ty) % 3 == 0 ? new[] { 2, 4, 3, 5, 2 } : (tx0 + ty) % 3 == 1 ? new[] { 3, 5, 2 } : new[] { 2, 3, 4, 2 };
                for (int b = 0; b < heights.Length; b++)
                {
                    int bx = tx - 2 + b + (b > 2 ? 1 : 0);
                    for (int h = 0; h < heights[b]; h++)
                    {
                        int lean = b < 2 && h > 1 ? -1 : b > 2 && h > 1 ? 1 : 0;
                        Color c = h == heights[b] - 1 ? tip : h == 0 ? dark : light;
                        Set(p, bx + lean, ty + h, c);
                    }
                }
            }

            if (variant == 1)
            {
                Flower(p, 21, 10, C(0.90f, 0.20f, 0.26f), C(1f, 0.82f, 0.30f)); // hibiscus
                Flower(p, 7, 28, C(0.90f, 0.20f, 0.26f), C(1f, 0.82f, 0.30f));
            }
            else if (variant == 2)
            {
                Flower(p, 12, 8, C(0.98f, 0.96f, 0.90f), C(1f, 0.78f, 0.28f)); // frangipanier
                Flower(p, 27, 23, C(0.98f, 0.96f, 0.90f), C(1f, 0.78f, 0.28f));
            }

            return p;
        }

        /// <summary>Fleur à cinq pétales ronds éclairés, cœur coloré.</summary>
        internal static void Flower(Color[,] p, int x, int y, Color petal, Color heart)
        {
            for (int i = 0; i < 5; i++)
            {
                float a = Mathf.PI / 2f + i * Mathf.PI * 2f / 5f;
                Ball(p, x + Mathf.Cos(a) * 2.2f, y + Mathf.Sin(a) * 2.2f, 1.7f, 1.7f, petal, shadow: i >= 2 && i <= 3);
            }

            Ball(p, x, y, 1.1f, 1.1f, heart, shadow: false);
        }

        // ---------- Sable ----------

        /// <summary>Sable : rides obliques ondulées (creux à l'ombre, crête claire), grains ; variante 1 = coquillage, 2 = étoile de mer.</summary>
        public static Color[,] Sand(int variant)
        {
            Color baseColor = C(0.95f, 0.87f, 0.66f);
            Color shade = C(0.88f, 0.78f, 0.56f);
            Color light = C(0.99f, 0.94f, 0.79f);
            var p = new Color[Size, Size];
            var random = new System.Random(700 + variant);

            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float wave = Mathf.Sin(x * Mathf.PI * 2f / Size) * 2f;
                    float ripple = Mathf.Repeat(y * 2 + x + wave, 16f);
                    Color c = ripple < 1.5f ? shade : ripple < 3f ? light : baseColor;
                    if (Patches(x, y, 5) > 0.6f && c == baseColor)
                    {
                        c = Color.Lerp(baseColor, light, 0.5f);
                    }

                    double roll = random.NextDouble();
                    if (roll < 0.04) c = shade;
                    else if (roll < 0.07) c = light;
                    p[x, y] = c;
                }
            }

            if (variant == 1)
            {
                // Coquillage Saint-Jacques rose nacré : éventail côtelé.
                Color shell = C(0.98f, 0.78f, 0.74f);
                for (int x = -4; x <= 4; x++)
                {
                    for (int y = 0; y <= 5; y++)
                    {
                        if (x * x / 20f + y * y / 30f > 1f) continue;
                        float k = 1.12f - y * 0.02f - (x + 4) * 0.025f;
                        if (Mathf.Abs(x) % 2 == 1) k -= 0.12f; // côtes
                        Set(p, 15 + x, 13 + y, Shade(shell, k));
                    }
                }

                for (int x = -4; x <= 4; x++) Set(p, 15 + x + 1, 12, Shade(shade, 0.85f)); // ombre
                Ball(p, 15f, 12.5f, 1.5f, 1f, Shade(shell, 0.92f), shadow: false);
            }
            else if (variant == 2)
            {
                // Étoile de mer orange : cinq bras en boules, points clairs.
                Color star = C(0.95f, 0.50f, 0.25f);
                for (int i = 0; i < 5; i++)
                {
                    float a = Mathf.PI / 2f + i * Mathf.PI * 2f / 5f;
                    for (float r = 0.8f; r <= 4.5f; r += 1.2f)
                    {
                        Ball(p, 18 + Mathf.Cos(a) * r, 18 + Mathf.Sin(a) * r, 1.7f - r * 0.18f, 1.7f - r * 0.18f, star, shadow: r < 1f);
                    }
                }

                Ball(p, 18f, 18f, 2f, 2f, star, shadow: false);
                Set(p, 18, 21, C(1f, 0.80f, 0.55f));
                Set(p, 15, 18, C(1f, 0.80f, 0.55f));
            }

            return p;
        }

        // ---------- Pavés ----------

        /// <summary>
        /// Pavés de pierre bombés, en rangées décalées de 8 px : arête du haut et de gauche éclairée, bas à l'ombre,
        /// coins arrondis, quelques taches ; variante 1 = brins d'herbe dans les joints.
        /// </summary>
        public static Color[,] Paving(int variant)
        {
            Color grout = C(0.50f, 0.47f, 0.42f);
            Color[] stones = { C(0.82f, 0.78f, 0.70f), C(0.76f, 0.72f, 0.65f), C(0.86f, 0.83f, 0.76f), C(0.79f, 0.75f, 0.69f) };
            var p = new Color[Size, Size];
            int[][] rows = { new[] { 12, 10, 10 }, new[] { 9, 12, 11 }, new[] { 11, 11, 10 }, new[] { 10, 9, 13 } };
            int[] offsets = { 0, 6, 3, 9 };
            const int rowHeight = 8;

            for (int r = 0; r < 4; r++)
            {
                int start = offsets[r];
                for (int s = 0; s < rows[r].Length; s++)
                {
                    int width = rows[r][s];
                    Color stone = stones[(r * 3 + s) % stones.Length];
                    for (int lx = 0; lx < width; lx++)
                    {
                        for (int ly = 0; ly < rowHeight; ly++)
                        {
                            int x = start + lx, y = r * rowHeight + ly;
                            bool joint = lx == width - 1 || ly == 0;
                            bool corner = (lx == 0 || lx == width - 2) && (ly == 1 || ly == rowHeight - 1);
                            if (joint || corner)
                            {
                                Set(p, x, y, joint && ly == 0 && lx < width - 1 ? Shade(grout, 0.88f) : grout);
                                continue;
                            }

                            // Bombé : lumière d'en haut à gauche.
                            float k = 1f;
                            if (ly == rowHeight - 1 || lx == 0) k = 1.12f;
                            else if (ly == 1 || lx == width - 2) k = 0.86f;
                            else if (ly == rowHeight - 2 && lx < width / 2) k = 1.05f;
                            if ((x * 7 + y * 13 + r) % 23 == 0) k -= 0.08f; // tache
                            Set(p, x, y, Shade(stone, Mathf.Round(k * 12f) / 12f));
                        }
                    }

                    start += width;
                }
            }

            if (variant == 1)
            {
                Color leaf = C(0.36f, 0.62f, 0.30f);
                foreach ((int x, int y) in new[] { (11, 8), (21, 16), (7, 24) })
                {
                    Set(p, x, y, Shade(leaf, 0.85f));
                    Set(p, x, y + 1, leaf);
                    Set(p, x - 1, y + 2, C(0.52f, 0.78f, 0.38f));
                    Set(p, x + 1, y + 1, C(0.52f, 0.78f, 0.38f));
                }
            }

            return p;
        }

        /// <summary>Eau intermédiaire entre le lagon et le large : la texture du lagon tirée vers le bleu du large.</summary>
        public static Color[,] MidWater()
        {
            Color[,] p = Lagoon(0);
            Color open = C(0.15f, 0.55f, 0.68f);
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    p[x, y] = Color.Lerp(p[x, y], open, 0.35f);
                }
            }

            return p;
        }

        // ---------- Mer du large ----------

        /// <summary>
        /// Mer du large, image <paramref name="frame"/> (0 à 3) : houle en bandes ondulées (deux par case) qui avancent de
        /// 4 px par image ; creux sombre, pente éclairée, crête claire coupée par endroits, ombre juste derrière la crête ;
        /// plaques de teinte et reflets qui s'allument tour à tour. Périodique sur 32 px et sur 4 images.
        /// </summary>
        public static Color[,] DeepWater(int variant, int frame)
        {
            Color trough = C(0.11f, 0.46f, 0.61f);
            Color deep = C(0.13f, 0.51f, 0.65f);
            Color slope = C(0.17f, 0.58f, 0.70f);
            Color lit = C(0.27f, 0.68f, 0.78f);
            Color crest = C(0.56f, 0.86f, 0.90f);
            Color sparkle = C(0.94f, 0.99f, 1f);
            var p = new Color[Size, Size];
            int phase = variant * 9;
            float a = Mathf.PI * 2f / Size;

            for (int x = 0; x < Size; x++)
            {
                // Houle identique sur toutes les variantes : les bandes se raccordent d'une case à l'autre.
                float wave = Mathf.Sin(x * a) * 1.8f + Mathf.Sin(x * 2 * a + 1f) * 0.7f;
                for (int y = 0; y < Size; y++)
                {
                    float band = Mathf.Repeat(y + wave - frame * 4, 16f);
                    Color c;
                    if (band < 1.5f) c = Shade(trough, 0.9f);     // ombre derrière la crête
                    else if (band < 7f) c = trough;
                    else if (band < 10f) c = deep;
                    else if (band < 12.5f) c = slope;
                    else if (band < 14f) c = lit;
                    else
                    {
                        bool broken = Mathf.Repeat(x + phase + frame * 4 + (y / 16) * 7, 16f) >= 11f;
                        c = broken ? lit : crest;
                    }

                    if (Patches(x, y, 3 + variant) > 0.72f && band < 12.5f)
                    {
                        c = Color.Lerp(c, slope, 0.5f); // plaques plus claires, comme un fond qui remonte
                    }

                    p[x, y] = c;
                }
            }

            // Reflets qui s'allument tour à tour (une petite croix sur la crête).
            int sx = frame % 2 == 0 ? (6 + phase) % Size : (22 + phase) % Size;
            int sy = frame % 2 == 0 ? (24 + variant * 3) % Size : (9 + variant * 5) % Size;
            Set(p, sx, sy, sparkle);
            Set(p, sx - 1, sy, Color.Lerp(sparkle, lit, 0.5f));
            Set(p, sx + 1, sy, Color.Lerp(sparkle, lit, 0.5f));
            Set(p, sx, sy + 1, Color.Lerp(sparkle, lit, 0.5f));
            return p;
        }

        // ---------- Lagon ----------

        /// <summary>Lagon peu profond : turquoise, fond de sable deviné, réseau de reflets (caustiques), quelques moutons d'écume.</summary>
        public static Color[,] Lagoon(int variant)
        {
            Color baseColor = C(0.30f, 0.76f, 0.79f);
            Color deep = C(0.26f, 0.70f, 0.76f);
            Color sandy = C(0.48f, 0.83f, 0.79f);
            Color caustic = C(0.58f, 0.90f, 0.88f);
            Color foam = C(0.94f, 0.99f, 0.99f);
            var p = new Color[Size, Size];
            float a = Mathf.PI * 2f / Size;

            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = Patches(x, y, 9 + variant * 4);
                    Color c = n < -0.35f ? deep : n > 0.45f ? sandy : baseColor;
                    // Caustiques : là où deux ondes se croisent presque à zéro.
                    float w = Mathf.Sin((x + variant * 7) * a * 2f + Mathf.Sin(y * a) * 1.6f) + Mathf.Sin((y + variant * 3) * a * 2f + Mathf.Cos(x * a) * 1.6f);
                    if (Mathf.Abs(w) < 0.16f)
                    {
                        c = caustic;
                    }

                    p[x, y] = c;
                }
            }

            var random = new System.Random(500 + variant);
            for (int i = 0; i < 2 + variant; i++)
            {
                int fx = random.Next(Size), fy = random.Next(Size);
                Set(p, fx, fy, foam);
                Set(p, fx + 1, fy, foam);
                Set(p, fx + 2, fy, Color.Lerp(foam, caustic, 0.5f));
                Set(p, fx + 1, fy - 1, Color.Lerp(baseColor, deep, 0.6f));
            }

            return p;
        }
    }
}
