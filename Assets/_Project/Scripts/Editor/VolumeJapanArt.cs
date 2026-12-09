using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La baie japonaise dans le style en volume (32 px par case). Tuiles de sol (32×32, y depuis le bas, périodiques) :
    /// mer froide, eau peu profonde, sable volcanique gris, mousse (pétales de cerisier), dalles de pierre de l'allée,
    /// terre claire du chemin côtier. Objet : pont rouge (y depuis le haut). Les arbres et le décor de
    /// <see cref="JapanTerrainArt"/> sont rendus à 32 px par leur paramètre d'échelle.
    /// </summary>
    public static class VolumeJapanArt
    {
        public const int Size = 32;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static int Wrap(int v) => ((v % Size) + Size) % Size;

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }

        // ---------- Eau ----------

        /// <summary>Mer de la baie, image <paramref name="frame"/> (0 à 3) : la houle de l'île, en bleu plus profond et plus froid.</summary>
        public static Color[,] Water(int variant, int frame) => JapanArt.Water(VolumeGroundArt.DeepWater(variant, frame));

        /// <summary>Eau peu profonde : le lagon de l'île refroidi, quelques galets sombres devinés au fond.</summary>
        public static Color[,] Shallow(int variant)
        {
            Color[,] p = JapanArt.Water(VolumeGroundArt.Lagoon(variant));
            var random = new System.Random(900 + variant);
            for (int k = 0; k < 3; k++)
            {
                int x = random.Next(Size), y = random.Next(Size);
                VolumeGroundArt.Ball(p, x, y, 2f + (float)random.NextDouble(), 1.5f, C(0.20f, 0.42f, 0.48f), false);
            }

            return p;
        }

        // ---------- Sols ----------

        /// <summary>Sable volcanique gris-beige à rides ; 1 = galets noirs, 2 = brin d'algue séchée.</summary>
        public static Color[,] Sand(int variant)
        {
            Color[,] p = JapanArt.Sand(VolumeGroundArt.Sand(0));
            if (variant == 1)
            {
                foreach ((float x, float y, float r) in new[] { (9f, 11f, 2.4f), (12f, 8f, 1.6f), (23f, 22f, 2f) })
                {
                    VolumeGroundArt.Ball(p, x, y, r, r * 0.8f, C(0.26f, 0.26f, 0.28f));
                }
            }
            else if (variant == 2)
            {
                Color kelp = C(0.28f, 0.30f, 0.16f);
                for (int k = 0; k < 14; k++)
                {
                    int x = 8 + k, y = 16 + (int)(Mathf.Sin(k * 0.7f) * 2f);
                    p[x, y] = kelp;
                    p[x, y + 1] = Darker(kelp, 1.3f);
                }
            }

            return p;
        }

        /// <summary>Mousse et herbe douces ; 1 et 2 = pétales de cerisier tombés (plus ou moins nombreux).</summary>
        public static Color[,] Moss(int variant)
        {
            Color[,] p = JapanArt.Moss(VolumeGroundArt.Grass(0));
            if (variant == 0) return p;
            var random = new System.Random(1700 + variant);
            int count = variant == 1 ? 5 : 9;
            for (int i = 0; i < count; i++)
            {
                int x = random.Next(Size), y = random.Next(Size);
                Color petal = i % 2 == 0 ? C(0.98f, 0.78f, 0.86f) : C(0.96f, 0.66f, 0.76f);
                p[x, y] = petal;
                p[Wrap(x + 1), y] = petal;
                p[x, Wrap(y + 1)] = C(1f, 0.90f, 0.94f);
                p[Wrap(x + 1), Wrap(y - 1)] = C(0.70f, 0.44f, 0.52f); // ombre du pétale
            }

            return p;
        }

        /// <summary>
        /// Dalles de pierre grise de l'allée : deux rangs de 16 px décalés, chaque dalle bombée (arête haute claire, basse
        /// sombre), joints sombres où pousse la mousse.
        /// </summary>
        public static Color[,] Stone(int variant)
        {
            var p = new Color[Size, Size];
            Color joint = C(0.38f, 0.38f, 0.38f), moss = C(0.32f, 0.46f, 0.26f);
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    int row = y / 16;
                    int sx = Wrap(x + row * 8 + variant * 4) % 16, sy = y % 16;
                    int slab = Wrap(x + row * 8 + variant * 4) / 16 + row * 2;
                    Color stone = Color.Lerp(C(0.60f, 0.60f, 0.58f), C(0.70f, 0.70f, 0.66f), Hash(slab, row, 61 + variant));
                    float h = Hash(x, y, 60 + variant);
                    Color c;
                    if (sx == 0 || sy == 0) c = h < 0.35f ? moss : joint;
                    else if (sy == 15 || sx == 1) c = Darker(stone, 1.12f);    // arête éclairée
                    else if (sy == 1 || sx == 15) c = Darker(stone, 0.86f);    // arête à l'ombre
                    else c = h < 0.08f ? Darker(stone, 0.92f) : h > 0.95f ? Darker(stone, 1.06f) : stone;
                    p[x, y] = c;
                }
            }

            if (variant == 1)
            {
                // Une dalle fendue, mousse dans la fente.
                for (int k = 0; k < 9; k++) p[20 + k / 2, 3 + k] = k % 3 == 0 ? moss : joint;
            }

            return p;
        }

        /// <summary>Terre claire tassée du chemin côtier : plaques douces, graviers en relief ; 1 = aiguilles de pin.</summary>
        public static Color[,] Earth(int variant)
        {
            Color earth = C(0.70f, 0.62f, 0.50f), dark = C(0.60f, 0.52f, 0.40f), light = C(0.78f, 0.71f, 0.58f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 71 + variant) + (Hash(x, y, 70 + variant) - 0.5f) * 0.4f;
                    p[x, y] = n < -0.45f ? dark : n > 0.45f ? light : earth;
                }
            }

            var random = new System.Random(700 + variant);
            for (int k = 0; k < 6; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.2f + (float)random.NextDouble(), 1f, C(0.82f, 0.78f, 0.70f));
            }

            if (variant == 1)
            {
                Color needle = C(0.46f, 0.34f, 0.22f);
                foreach ((int nx, int ny, int dx) in new[] { (6, 22, 1), (17, 9, -1), (24, 25, 1) })
                {
                    for (int k = 0; k < 5; k++) p[Wrap(nx + k * dx), Wrap(ny + k / 2)] = needle;
                    for (int k = 0; k < 4; k++) p[Wrap(nx + k * dx), Wrap(ny - k / 2)] = needle;
                }
            }

            return p;
        }

        // ---------- Pont rouge ----------

        /// <summary>
        /// Pont rouge sur le ruisseau, <paramref name="cells"/> cases de long et <paramref name="rows"/> de large : tablier
        /// de planches, garde-corps vermillon sur poteaux coiffés de laiton, ombre sur l'eau. Largeur cells×32 + 12,
        /// hauteur rows×32 + 16 (le pont dépasse de 6 px de chaque côté et de 8 px en bas).
        /// </summary>
        public static Color[,] RedBridge(int cells, int rows)
        {
            int w = cells * Size + 12, h = rows * Size + 16;
            var cv = new VolumeCanvas(w, h);
            Color wood = C(0.58f, 0.42f, 0.28f), dark = C(0.40f, 0.28f, 0.18f), light = C(0.68f, 0.52f, 0.36f);
            Color red = C(0.84f, 0.22f, 0.14f), brass = C(0.88f, 0.72f, 0.30f);
            cv.Piece(Box(-1, 7, w + 1, h - 8), wood, 2f, (x, y, c) =>
            {
                if (x % 6 == 5) return dark;
                int plank = x / 6;
                return plank % 3 == 0 ? light : plank % 3 == 1 ? c : Darker(c, 0.92f);
            }, 0.6f);
            foreach (float ry in new[] { 6f, h - 10f })
            {
                cv.Piece(Box(-1, ry - 2f, w + 1, ry + 1.5f), red, 2f);
                for (float px = 4f; px < w; px += 24f)
                {
                    float post = Mathf.Min(px, w - 4f);
                    cv.Piece(Box(post - 2.2f, ry - 5f, post + 2.2f, ry + 3f), Darker(red, 0.92f), 2f);
                    cv.Piece(Ellipse(post, ry - 5.5f, 2.4f, 2f), brass, 2f);
                }
            }

            return VolumeLakeArt.Glaze(cv.Finish(C(0.24f, 0.06f, 0.04f), 0.4f), Box(-1, h - 5, w + 1, h + 1), C(0.04f, 0.12f, 0.18f, 0.35f));
        }
    }
}
