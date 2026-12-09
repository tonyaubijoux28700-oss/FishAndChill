using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Décor de l'île dans le style en volume (<see cref="VolumeCanvas"/>, 32 px par case) : mêmes tailles à l'écran et
    /// mêmes pieds que les anciens dessins à 16 px (<see cref="DecorArt"/>), deux fois plus fins. Haies, buissons, massif
    /// de fleurs, lampadaire, tonneau, caisses et panneau indicateur. y compté depuis le haut pendant le dessin.
    /// </summary>
    public static class VolumeDecorArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Leaf = C(0.30f, 0.62f, 0.30f);
        private static readonly Color LeafDark = C(0.18f, 0.44f, 0.24f);
        private static readonly Color Wood = C(0.62f, 0.42f, 0.24f);
        private static readonly Color WoodDark = C(0.40f, 0.26f, 0.15f);
        private static readonly Color Iron = C(0.16f, 0.20f, 0.22f);
        private static readonly Color Brass = C(0.88f, 0.70f, 0.32f);
        private static readonly Color Stone = C(0.68f, 0.66f, 0.62f);
        private static readonly Color Glow = C(1f, 0.88f, 0.52f);
        private static readonly Color[] Blooms =
        {
            C(0.96f, 0.36f, 0.48f), C(1f, 0.84f, 0.30f), C(0.98f, 0.96f, 0.94f), C(0.66f, 0.46f, 0.92f), C(1f, 0.56f, 0.30f),
        };

        /// <summary>Feuillage : petites touffes de feuilles, plus claires sur le dessus.</summary>
        private static Color Foliage(int x, int y, Color c, int seed)
        {
            int h = (x * 7 + y * 13 + seed * 31) % 17;
            if (h < 3) return Darker(c, 0.80f);
            if (h == 5 || h == 11) return Darker(c, 1.14f);
            return (x + y * 2 + seed) % 6 == 0 ? Darker(c, 0.9f) : c;
        }

        private static void Blossoms(VolumeCanvas cv, System.Func<float, float, bool> area, int seed, int count, Color bloom)
        {
            var random = new System.Random(seed);
            for (int i = 0, tries = 0; i < count && tries < 400; tries++)
            {
                float x = random.Next(2, cv.Width - 2), y = random.Next(2, cv.Height - 2);
                if (!area(x, y)) continue;
                cv.Piece(Ellipse(x, y, 1.9f, 1.7f), bloom, 1.2f, (px, py, c) => px == (int)x && py == (int)y ? C(1f, 0.92f, 0.50f) : c, 0.92f);
                i++;
            }
        }

        // ======================================================================

        /// <summary>Haie 32×40 en touffes arrondies, avec des fleurs si <paramref name="flowers"/>.</summary>
        public static Color[,] Hedge(bool flowers, int seed)
        {
            var cv = new VolumeCanvas(32, 40);
            var shape = Union(Ellipse(9.5f, 27f, 8.5f, 11.5f), Ellipse(22.5f, 27f, 8.5f, 11.5f), Ellipse(16f, 31f, 13.5f, 8f), Ellipse(16f, 18f, 9.5f, 9.5f), Ellipse(8.5f, 17f, 6.5f, 6.5f), Ellipse(23.5f, 16f, 6.5f, 7f));
            // Touffes de l'arrière vers l'avant : on voit chacune se détacher.
            (float x, float y, float rx, float ry, float tone)[] tufts =
            {
                (16f, 15f, 8.5f, 8f, 0.92f), (8.5f, 18f, 7f, 7f, 0.96f), (23.5f, 17f, 7f, 7.5f, 0.96f),
                (9.5f, 28f, 8.5f, 10f, 1f), (22.5f, 28.5f, 8.5f, 9.5f, 1f), (16f, 31f, 9f, 8f, 1f),
            };
            for (int i = 0; i < tufts.Length; i++)
            {
                var t = tufts[i];
                int s = seed + i * 5;
                cv.Piece(Ellipse(t.x, t.y, t.rx, t.ry), Darker(Leaf, t.tone), 5f, (x, y, c) => y > 35 ? Darker(Foliage(x, y, c, s), 0.8f) : Foliage(x, y, c, s));
            }
            if (flowers)
            {
                Blossoms(cv, (x, y) => shape(x, y) && y < 32 && x > 3 && x < 29, seed, 8, Blooms[seed % Blooms.Length]);
            }

            return Finish(cv);
        }

        /// <summary>Buisson rond 32×28 en trois touffes, en fleurs si <paramref name="variant"/> &gt; 0.</summary>
        public static Color[,] Bush(int variant)
        {
            var cv = new VolumeCanvas(32, 28);
            cv.Piece(Ellipse(10f, 17f, 9.5f, 9f), Darker(Leaf, 0.92f), 5f, (x, y, c) => Foliage(x, y, c, 30 + variant));
            cv.Piece(Ellipse(22f, 16.5f, 9.5f, 9.5f), Leaf, 5f, (x, y, c) => Foliage(x, y, c, 40 + variant));
            cv.Piece(Ellipse(15.5f, 11f, 9f, 8.5f), Leaf, 5f, (x, y, c) => Foliage(x, y, c, 50 + variant));
            if (variant > 0)
            {
                Blossoms(cv, (x, y) => Union(Ellipse(10f, 17f, 8f, 7f), Ellipse(22f, 16.5f, 8f, 8f), Ellipse(15.5f, 11f, 7.5f, 7f))(x, y), 60 + variant, 6,
                    Blooms[variant % Blooms.Length]);
            }

            return Finish(cv);
        }

        /// <summary>Massif de fleurs ovale 64×44 : bordure de pierres rondes, terre, touffes de fleurs, une plante haute au centre.</summary>
        public static Color[,] FlowerBed(int seed)
        {
            var cv = new VolumeCanvas(64, 44);
            for (int i = 0; i < 22; i++)
            {
                float a = i / 22f * Mathf.PI * 2f;
                float sx = 32f + Mathf.Cos(a) * 28.5f, sy = 26f + Mathf.Sin(a) * 14f;
                cv.Piece(Ellipse(sx, sy, 3.8f, 3f), i % 3 == 0 ? Darker(Stone, 0.92f) : Stone, 2.5f);
            }

            cv.Piece(Ellipse(32f, 25.5f, 26f, 12f), C(0.42f, 0.28f, 0.18f), 3f, (x, y, c) => (x * 3 + y * 7) % 9 == 0 ? Darker(c, 0.82f) : c);
            var random = new System.Random(seed);
            for (int i = 0; i < 18; i++)
            {
                float a = (float)(random.NextDouble() * Mathf.PI * 2), r = Mathf.Sqrt((float)random.NextDouble());
                float x = 32f + Mathf.Cos(a) * r * 21f, y = 25f + Mathf.Sin(a) * r * 8.5f;
                Color bloom = Blooms[random.Next(Blooms.Length)];
                cv.Piece(Ellipse(x, y, 3.6f, 2.8f), Leaf, 2.5f, (px, py, c) => Foliage(px, py, c, i));
                cv.Piece(Union(Ellipse(x - 1.3f, y - 2f, 1.7f, 1.6f), Ellipse(x + 1.5f, y - 1.2f, 1.7f, 1.6f)), bloom, 1.2f, null, 0.92f);
            }

            cv.Piece(Ellipse(32f, 19f, 8f, 7f), Leaf, 4f, (x, y, c) => Foliage(x, y, c, seed));
            Blossoms(cv, Ellipse(32f, 18f, 6.5f, 5.5f), seed + 7, 5, Blooms[seed % Blooms.Length]);
            return Finish(cv);
        }

        /// <summary>Lampadaire 32×80 en fonte verte : socle à degrés, fût cannelé, bague de laiton, lanterne vitrée allumée (centre à 14 px du haut), toit et fleuron.</summary>
        public static Color[,] Lamp()
        {
            var cv = new VolumeCanvas(32, 80);
            Color green = C(0.16f, 0.26f, 0.24f);
            cv.Piece(Union(Box(9, 72, 23, 79), Box(11, 66, 21, 73)), green, 3f, (x, y, c) => y == 72 ? Darker(c, 0.7f) : c);
            cv.Piece(Box(13.5f, 26, 18.5f, 67), green, 2.5f, (x, y, c) => x == 15 || x == 17 ? Darker(c, 1.25f) : c);
            cv.Piece(Union(Box(12, 44, 20, 47), Box(12.5f, 26, 19.5f, 29)), Brass, 2f);
            cv.Piece(Union(Capsule(16f, 30f, 8f, 24f, 0.9f), Capsule(16f, 30f, 24f, 24f, 0.9f)), green, 1f);

            // Lanterne : cadre, verre lumineux, croisillon.
            cv.Piece(Box(8, 22, 24, 25), green, 2f);
            cv.Piece((x, y) => y > 6 && y < 23 && Mathf.Abs(x - 16f) < 6f + (y - 6f) * 0.08f, Glow, 3f,
                (x, y, c) => x == 16 || y == 14 ? Darker(green, 1.3f) : Color.Lerp(c, C(1f, 0.99f, 0.86f), 1f - Mathf.Abs(y - 14f) / 9f), 0.8f, 0.9f);
            cv.Piece(Union(Box(9.5f, 6, 11, 23), Box(21, 6, 22.5f, 23)), green, 1f);
            cv.Piece((x, y) => y > 1 && y < 7 && Mathf.Abs(x - 16f) < 9f - (7f - y) * 1.2f, green, 3f);
            cv.Piece(Ellipse(16f, 1.8f, 1.8f, 1.8f), Brass, 1.5f);
            return Finish(cv);
        }

        /// <summary>Tonneau 28×36 : douelles, cercles de fer, couvercle vu d'un peu au-dessus.</summary>
        public static Color[,] Barrel()
        {
            var cv = new VolumeCanvas(28, 36);
            cv.Piece((x, y) => y > 4 && y < 35 && Mathf.Abs(x - 14f) < 11f + Mathf.Sin((y - 4f) / 31f * Mathf.PI) * 1.8f, Wood, 8f,
                (x, y, c) => y == 10 || y == 11 || y == 28 || y == 29 ? Iron : x % 4 == 0 ? Darker(c, 0.78f) : (x * 5 + y * 3) % 13 == 0 ? Darker(c, 1.1f) : c);
            cv.Piece(Ellipse(14f, 5f, 11f, 3.5f), Darker(Wood, 1.12f), 2f, (x, y, c) => x % 4 == 0 ? Darker(c, 0.85f) : c);
            return Finish(cv);
        }

        /// <summary>Caisses de bois empilées 32×36 : planches, renforts en croix, clous, un poisson au pochoir.</summary>
        public static Color[,] Crates()
        {
            var cv = new VolumeCanvas(32, 36);
            Color pale = C(0.82f, 0.64f, 0.40f);
            void Crate(float x0, float y0, float size)
            {
                cv.Piece(Box(x0, y0, x0 + size, y0 + size), pale, 3f, (x, y, c) =>
                {
                    float u = x - x0, v = y - y0;
                    if (u < 2 || v < 2 || u > size - 2 || v > size - 2) return Darker(Wood, 0.9f);
                    if (Mathf.Abs(u - v) < 1.2f) return Wood;
                    return (int)v % 5 == 0 ? Darker(c, 0.82f) : c;
                });
                foreach ((float nx, float ny) in new[] { (x0 + 1, y0 + 1), (x0 + size - 2, y0 + 1), (x0 + 1, y0 + size - 2), (x0 + size - 2, y0 + size - 2) })
                {
                    cv.Dot((int)nx, (int)ny, Iron);
                }
            }

            Crate(0, 16, 19);
            Crate(16, 19, 16);
            Crate(6, 1, 16);
            cv.Piece(Union(Ellipse(9f, 26f, 4f, 2.2f), (x, y) => x > 12 && x < 15.5f && Mathf.Abs(y - 26f) < (x - 12f) * 0.9f), C(0.24f, 0.40f, 0.56f), 0.5f);
            return Finish(cv);
        }

        /// <summary>Panneau indicateur 40×60 : poteau à chapeau, flèche bleue au poisson vers l'aquarium (en haut), rouge à la pièce vers la boutique.</summary>
        public static Color[,] Signpost(bool aquariumToTheRight)
        {
            var cv = new VolumeCanvas(40, 60);
            cv.Piece(Box(18, 4, 22, 59), Wood, 2f, (x, y, c) => y % 7 == 0 ? Darker(c, 0.85f) : c);
            cv.Piece((x, y) => y > 0 && y < 6 && Mathf.Abs(x - 20f) < 5f - (6f - y) * 0.6f + 1f, WoodDark, 2f);

            void Arrow(float y0, bool right, Color board, bool coin)
            {
                float tip = right ? 38f : 2f, back = right ? 3f : 37f;
                cv.Piece((x, y) =>
                {
                    if (y < y0 || y > y0 + 12) return false;
                    float fromTip = right ? tip - x : x - tip;
                    float fromBack = right ? x - back : back - x;
                    return fromBack > 0 && fromTip > Mathf.Abs(y - (y0 + 6f)) * 0.8f;
                }, board, 2.5f, (x, y, c) => (int)(y - y0) == 11 ? Darker(c, 0.75f) : (x * 3 + y) % 11 == 0 ? Darker(c, 0.92f) : c);
                float ix = right ? 16f : 24f, iy = y0 + 6f;
                if (coin)
                {
                    cv.Piece(Ellipse(ix, iy, 3.8f, 3.8f), C(1f, 0.82f, 0.25f), 2f, (x, y, c) => Mathf.Abs(x - ix) < 0.6f && Mathf.Abs(y - iy) < 2.2f ? Darker(c, 0.8f) : c);
                }
                else
                {
                    float dir = right ? 1f : -1f;
                    cv.Piece(Union(Ellipse(ix, iy, 4.5f, 2.6f), (x, y) => dir * (ix - x) > 3.5f && dir * (ix - x) < 7f && Mathf.Abs(y - iy) < (dir * (ix - x) - 3.5f) * 0.9f),
                        C(1f, 0.62f, 0.25f), 1.5f);
                }

                cv.Dot((int)(right ? 6f : 33f), (int)iy, Iron);
            }

            Arrow(8f, aquariumToTheRight, C(0.20f, 0.52f, 0.62f), false);
            Arrow(24f, !aquariumToTheRight, C(0.80f, 0.28f, 0.24f), true);
            cv.Piece(Union(Ellipse(15f, 57f, 4f, 2f), Ellipse(25f, 57.5f, 3.5f, 1.8f)), LeafDark, 1.5f);
            return Finish(cv);
        }

        private static Color[,] Finish(VolumeCanvas cv) => cv.Finish(C(0.08f, 0.12f, 0.08f));
    }
}
