using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La Grande Barrière dans le style en volume (32 px par case). Tuiles de sol (32×32, y depuis le bas, périodiques) :
    /// mer de corail, eau claire du récif, sable blanc de silice, herbe sèche de la brousse, piste de terre rouge.
    /// Objets (y depuis le haut) : coraux vus à travers l'eau, passerelle de planches, fleurs de la brousse, laisse de mer.
    /// </summary>
    public static class VolumeReefArt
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

        // ---------- Sols et eau ----------

        /// <summary>Mer de corail, image <paramref name="frame"/> (0 à 3) : la houle de l'île, bleu soutenu.</summary>
        public static Color[,] Water(int variant, int frame) => ReefArt.Water(VolumeGroundArt.DeepWater(variant, frame));

        /// <summary>Eau claire du récif : le lagon de l'île, réseau de reflets.</summary>
        public static Color[,] Shallow(int variant) => ReefArt.Water(VolumeGroundArt.Lagoon(variant));

        /// <summary>Sable blanc de silice à rides ; 1 = coquillage, 2 = étoile de mer.</summary>
        public static Color[,] Sand(int variant) => ReefArt.Sand(VolumeGroundArt.Sand(variant));

        /// <summary>Herbe sèche de la brousse, vert olive tirant sur le jaune, quelques brins secs dorés.</summary>
        public static Color[,] Bush(int variant)
        {
            Color[,] p = ReefArt.Bush(VolumeGroundArt.Grass(0));
            Color straw = C(0.78f, 0.70f, 0.40f);
            foreach ((int x, int y) in new[] { (6, 9), (20, 4), (25, 20), (11, 25) })
            {
                int bx = Wrap(x + variant * 7);
                for (int k = 0; k < 3; k++)
                {
                    p[Wrap(bx + k - 1), Wrap(y + k)] = straw;
                    p[Wrap(bx + 2 - k), Wrap(y + k)] = Darker(straw, 0.85f);
                }
            }

            return p;
        }

        /// <summary>Piste de terre rouge (latérite) : plaques, tôle ondulée en travers, cailloux clairs ; 1 = traces de pneus.</summary>
        public static Color[,] Track(int variant)
        {
            Color red = C(0.70f, 0.34f, 0.18f), dark = C(0.58f, 0.27f, 0.14f), light = C(0.80f, 0.44f, 0.25f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 41 + variant) + (Hash(x, y, 40 + variant) - 0.5f) * 0.45f;
                    Color c = n < -0.45f ? dark : n > 0.45f ? light : red;
                    if (y % 8 == 0) c = Darker(c, 0.9f);        // tôle ondulée de la piste
                    else if (y % 8 == 1) c = Darker(c, 1.06f);
                    p[x, y] = c;
                }
            }

            var random = new System.Random(500 + variant);
            for (int k = 0; k < 5; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.2f + (float)random.NextDouble(), 1f, C(0.88f, 0.66f, 0.48f));
            }

            if (variant == 1)
            {
                for (int y = 0; y < Size; y++)
                {
                    foreach (int tx in new[] { 8, 23 })
                    {
                        p[tx, y] = Darker(p[tx, y], 0.82f);
                        p[tx + 1, y] = Darker(p[tx + 1, y], 0.88f);
                    }
                }
            }

            return p;
        }

        // ---------- Coraux ----------

        /// <summary>
        /// Corail vu à travers l'eau claire, 32×32, un peu transparent : 0 cerveau rose à sillons, 1 corne de cerf orange,
        /// 2 gorgone rouge en éventail, 3 corail table turquoise.
        /// </summary>
        public static Color[,] Coral(int variant)
        {
            var cv = new VolumeCanvas(Size, Size);
            switch (variant)
            {
                case 0:
                    cv.Piece(Ellipse(16f, 18f, 13f, 10f), C(0.92f, 0.56f, 0.66f), 5f,
                        (x, y, c) => Mathf.Sin(x * 0.65f + Mathf.Sin(y * 0.45f) * 2f) > 0.55f ? Darker(c, 0.75f) : c);
                    break;
                case 1:
                {
                    Color orange = C(0.96f, 0.60f, 0.26f);
                    var parts = new System.Collections.Generic.List<System.Func<float, float, bool>>();
                    foreach ((float x0, float y0, float x1, float y1) in new[] { (16f, 29f, 8f, 8f), (16f, 29f, 24f, 6f), (16f, 29f, 16f, 4f), (12f, 19f, 4f, 13f), (20f, 17f, 28f, 13f), (10f, 13f, 12f, 5f) })
                    {
                        parts.Add(Capsule(x0, y0, x1, y1, 1.8f));
                        parts.Add(Ellipse(x1, y1, 2.2f, 2.2f));
                    }

                    cv.Piece(Union(parts.ToArray()), orange, 2f, (x, y, c) => (x + y) % 5 == 0 ? Darker(c, 1.15f) : c);
                    break;
                }
                case 2:
                {
                    Color red = C(0.86f, 0.24f, 0.30f);
                    cv.Piece((x, y) =>
                    {
                        float dx = (x - 16f) / 14f, dy = (28f - y) / 25f;
                        if (dy < 0f || dx * dx + dy * dy > 1f) return false;
                        return ((int)x + (int)y) % 4 == 0 || ((int)x - (int)y + 64) % 4 == 0 || dx * dx + dy * dy > 0.85f;
                    }, red, 1f, (x, y, c) => Darker(c, 1.1f - (28f - y) / 25f * 0.3f));
                    cv.Piece(Capsule(16f, 31f, 16f, 25f, 1.4f), Darker(red, 0.7f), 1f);
                    break;
                }
                default:
                {
                    Color teal = C(0.36f, 0.76f, 0.70f);
                    cv.Piece(Capsule(16f, 30f, 16f, 18f, 2f), Darker(teal, 0.7f), 1.5f);
                    cv.Piece(Ellipse(16f, 15f, 14f, 6f), teal, 3f, (x, y, c) => Mathf.Repeat(Mathf.Atan2(y - 15f, x - 16f) * 6f, 1f) < 0.15f ? Darker(c, 0.85f) : c);
                    break;
                }
            }

            Color[,] p = cv.Finish(C(0.10f, 0.26f, 0.36f), 0.45f);
            Color water = C(0.26f, 0.66f, 0.74f);
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    if (p[x, y].a < 0.01f) continue;
                    Color c = Color.Lerp(p[x, y], water, 0.18f);   // vu à travers l'eau : adouci vers le bleu, transparent
                    c.a = 0.82f;
                    p[x, y] = c;
                }
            }

            return p;
        }

        // ---------- Passerelle ----------

        /// <summary>
        /// Passerelle de planches sur pilotis, <paramref name="cells"/> cases sur <paramref name="rows"/> : planches en
        /// travers du sens de la marche, poutres de rive cloutées, chant avant, pilotis et leur ombre dans l'eau.
        /// Largeur cells×32, hauteur rows×32 + 12 (le chant et les pilotis dépassent de 12 px en bas).
        /// </summary>
        public static Color[,] Boardwalk(int cells, int rows)
        {
            int w = cells * Size, h = rows * Size + 12;
            bool across = cells >= rows;
            var cv = new VolumeCanvas(w, h);
            Color plank = C(0.66f, 0.48f, 0.30f), gap = C(0.36f, 0.24f, 0.14f), light = C(0.76f, 0.58f, 0.38f), rim = C(0.46f, 0.32f, 0.20f);
            int deckH = rows * Size;
            cv.Piece(Box(-1, -1, w + 1, deckH), plank, 1.5f, (x, y, c) =>
            {
                int along = across ? x : y;
                int side = across ? y : x;
                int sideMax = across ? deckH : w;
                if (side < 3 || side > sideMax - 4) return (along % 8 == 2 && (side == 1 || side == sideMax - 2)) ? C(0.30f, 0.28f, 0.26f) : rim;
                if (along % 8 == 7) return gap;
                if (along % 8 == 0) return light;
                return (along / 8 * 7 + side / 18) % 5 == 0 ? Darker(c, 0.9f) : c;
            }, 0.6f);
            cv.Piece(Box(-1, deckH - 1, w + 1, deckH + 5), Darker(rim, 0.8f), 1.5f);      // chant avant
            for (int px = 5; px < w; px += 32)
            {
                foreach (int x in new[] { px, Mathf.Min(w - 5, px + 22) })
                {
                    cv.Piece(Box(x - 2.5f, deckH + 4, x + 2.5f, h - 3), C(0.30f, 0.20f, 0.12f), 1.5f); // pilotis
                }
            }

            Color[,] p = cv.Finish(C(0.16f, 0.10f, 0.06f), 0.4f);
            return VolumeLakeArt.Glaze(p, (x, y) => y > deckH + 4 && y < h, C(0.04f, 0.18f, 0.24f, 0.35f));
        }

        // ---------- Décor ----------

        /// <summary>Touffe de fleurs de la brousse 32×32 : 0 immortelles roses et blanches, 1 pattes-de-kangourou rouges.</summary>
        public static Color[,] Flowers(int variant)
        {
            var cv = new VolumeCanvas(Size, Size);
            Color leaf = C(0.36f, 0.50f, 0.24f);
            if (variant == 0)
            {
                cv.Piece(Union(Ellipse(10f, 24f, 5f, 3f), Ellipse(22f, 25f, 5f, 3f), Ellipse(16f, 22f, 4f, 3f)), leaf, 2f);
                foreach ((float fx, float fy, bool pink) in new[] { (10f, 17f, true), (22f, 15f, false), (16f, 20f, true), (25f, 22f, true) })
                {
                    Color petal = pink ? C(0.96f, 0.62f, 0.74f) : C(1f, 0.98f, 0.94f);
                    float cx = fx, cy = fy;
                    cv.Piece(Union(Ellipse(cx - 2f, cy, 1.8f, 1.6f), Ellipse(cx + 2f, cy, 1.8f, 1.6f), Ellipse(cx, cy - 2f, 1.6f, 1.8f), Ellipse(cx, cy + 2f, 1.6f, 1.8f)), petal, 1.5f);
                    cv.Piece(Ellipse(cx, cy, 1.4f, 1.4f), C(0.98f, 0.78f, 0.20f), 1.2f);
                }
            }
            else
            {
                cv.Piece(Union(Capsule(10f, 29f, 6f, 20f, 1.2f), Capsule(16f, 29f, 16f, 18f, 1.2f), Capsule(22f, 29f, 26f, 21f, 1.2f)), leaf, 1.2f);
                Color red = C(0.88f, 0.16f, 0.14f);
                foreach ((float sx, float top, float bend) in new[] { (12f, 8f, -1f), (20f, 5f, 1f) })
                {
                    cv.Piece(Capsule(sx, 29f, sx, top + 6f, 0.8f), C(0.30f, 0.40f, 0.20f), 0.8f);
                    for (int k = 0; k < 3; k++)
                    {
                        float fx = sx + bend * k * 2f, fy = top + 6f - k * 2.5f;
                        cv.Piece(Capsule(fx, fy, fx + bend * 3f, fy - 3f, 1.3f), red, 1.2f, (x, y, c) => Mathf.Abs(x - (fx + bend * 3f)) < 1f && y < fy - 2f ? C(0.40f, 0.62f, 0.26f) : c);
                    }
                }
            }

            return cv.Finish(C(0.10f, 0.14f, 0.06f), 0.45f);
        }

        /// <summary>Laisse de mer 32×32 : 0 porcelaine et conque, 1 branche de corail blanchi et petit coquillage ; ombre douce.</summary>
        public static Color[,] Shells(int variant)
        {
            var cv = new VolumeCanvas(Size, Size);
            if (variant == 0)
            {
                cv.Piece(Ellipse(10f, 19f, 4.5f, 3f), C(0.86f, 0.70f, 0.52f), 2.5f, (x, y, c) => Mathf.Abs(y - 19f) < 0.6f ? C(0.62f, 0.44f, 0.30f) : (x + y) % 4 == 0 ? C(0.98f, 0.92f, 0.82f) : c);
                cv.Piece(Union(Ellipse(21f, 12f, 4f, 3f), Capsule(21f, 12f, 27f, 13f, 1.4f)), C(0.98f, 0.84f, 0.80f), 2.5f,
                    (x, y, c) => Mathf.Repeat(x * 0.8f + y * 0.3f, 3f) < 0.7f ? C(0.92f, 0.62f, 0.60f) : c);
            }
            else
            {
                cv.Piece(Union(Capsule(8f, 22f, 16f, 14f, 1.4f), Capsule(12f, 18f, 10f, 11f, 1.2f), Capsule(16f, 14f, 22f, 12f, 1.2f), Capsule(16f, 14f, 18f, 8f, 1.1f)), C(0.98f, 0.96f, 0.92f), 1.5f);
                cv.Piece(Ellipse(24f, 22f, 2.6f, 2f), C(0.90f, 0.78f, 0.62f), 1.5f);
            }

            Color[,] p = cv.Finish(C(0.40f, 0.34f, 0.28f), 0.4f);
            return p;
        }
    }
}
