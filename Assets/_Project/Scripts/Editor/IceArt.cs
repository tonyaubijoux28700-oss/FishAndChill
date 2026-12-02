using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Banquise du Grand Nord. Tuiles (16 px par case) : recoloration de celles de l'île (eau libre bleu nuit, eau froide
    /// au bord de la glace, glace bleu pâle, neige blanche). Repères dans le style en volume (32 px par case) : cabane du
    /// pêcheur en rondins au toit enneigé, cabane de pêche rouge sur la glace, traîneau, inukshuk, crêtes de pression,
    /// icebergs, rochers et arbustes sous la neige.
    /// </summary>
    public static class IceArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static float Value(Color c)
        {
            Color.RGBToHSV(c, out _, out _, out float v);
            return v;
        }

        public static Color Deep(Color c) => LakeArt.Tint(c, 0.04f, 0.70f, 0.42f);
        public static Color Shallow(Color c) => LakeArt.Tint(c, 0.06f, 0.75f, 0.62f);

        /// <summary>Glace : bleu pâle, plus clair où la tuile d'origine est claire.</summary>
        public static Color Ice(Color c) => Color.Lerp(C(0.52f, 0.70f, 0.86f), C(0.76f, 0.88f, 0.97f), Mathf.Clamp01((Value(c) - 0.6f) * 3f));

        /// <summary>Neige : blanc à peine bleuté.</summary>
        public static Color Snow(Color c) => Color.Lerp(C(0.80f, 0.85f, 0.92f), C(0.99f, 0.99f, 1f), Mathf.Clamp01((Value(c) - 0.45f) * 2.4f));

        public static Color[,] Map(Color[,] p, System.Func<Color, Color> f)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            var r = new Color[w, h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    Color c = f(p[x, y]);
                    c.a = p[x, y].a;
                    r[x, y] = c;
                }
            }

            return r;
        }

        /// <summary>Glace avec fines fissures et reflets (variante 0 à 2).</summary>
        public static Color[,] IceTile(Color[,] sand, int variant)
        {
            Color[,] p = Map(sand, Ice);
            var rng = new System.Random(300 + variant);
            if (variant > 0)
            {
                int x = rng.Next(16), y = rng.Next(16);
                for (int k = 0; k < 9; k++)
                {
                    if (x >= 0 && x < 16 && y >= 0 && y < 16) p[x, y] = C(0.50f, 0.64f, 0.76f);
                    x += rng.Next(3) - 1;
                    y += 1;
                }
            }

            p[rng.Next(16), rng.Next(16)] = C(1f, 1f, 1f);
            return p;
        }

        // ---------- Repères (style en volume, y depuis le haut) ----------

        private static readonly Color Log = C(0.50f, 0.34f, 0.22f);
        private static readonly Color SnowCap = C(0.96f, 0.97f, 1f);

        public static readonly Vector2 CabinPivot = new Vector2(0.5f, 6f / 120f);

        /// <summary>Cabane du pêcheur en rondins, toit couvert de neige, cheminée qui fume un peu, fenêtre éclairée (160×120).</summary>
        public static Color[,] Cabin()
        {
            var cv = new VolumeCanvas(160, 120);
            cv.Piece(Ellipse(80, 112, 74, 8), C(0.30f, 0.36f, 0.46f, 0.35f), 0f, null, 0f);
            cv.Piece(Box(18, 52, 142, 114), Log, 3f, (x, y, c) => (y - 52) % 9 < 2 ? Darker(c, 0.7f) : (y - 52) % 9 == 2 ? Darker(c, 1.15f) : c);
            cv.Piece(Box(68, 78, 92, 114), C(0.34f, 0.22f, 0.14f), 2f, (x, y, c) => x == 80 ? Darker(c, 0.7f) : c);   // porte
            cv.Piece(Box(102, 70, 126, 92), C(1f, 0.82f, 0.42f), 1.5f, (x, y, c) => x == 114 || y == 81 ? C(0.30f, 0.20f, 0.12f) : c);
            cv.Piece(Box(110, 8, 124, 40), C(0.46f, 0.42f, 0.40f), 2f, (x, y, c) => (x + y) % 7 == 0 ? Darker(c, 0.8f) : c);   // cheminée
            cv.Piece((x, y) => y > 14 && y < 60 && Mathf.Abs(x - 80f) < 74f - (60f - y) * 1.5f + 30f && y > 60f - (74f - Mathf.Abs(x - 80f)) * 0.62f,
                SnowCap, 4f, (x, y, c) => y > 54 ? C(0.82f, 0.86f, 0.94f) : c);
            for (int i = 0; i < 5; i++) cv.Piece(Capsule(28 + i * 26, 60, 28 + i * 26, 64 + (i % 2) * 3, 2f), C(0.86f, 0.94f, 1f), 1f);   // glaçons
            return cv.Finish(C(0.16f, 0.12f, 0.10f), 0.45f);
        }

        public static readonly Vector2 ShackPivot = new Vector2(0.5f, 6f / 84f);

        /// <summary>Petite cabane de pêche rouge posée sur la glace, avec son trou fumant à côté (80×84).</summary>
        public static Color[,] Shack(int color = 0)
        {
            var cv = new VolumeCanvas(80, 84);
            Color wall = color == 1 ? C(0.20f, 0.44f, 0.74f) : color == 2 ? C(0.92f, 0.72f, 0.16f) : C(0.78f, 0.18f, 0.16f);
            cv.Piece(Ellipse(40, 78, 36, 6), C(0.30f, 0.40f, 0.52f, 0.35f), 0f, null, 0f);
            cv.Piece(Box(12, 34, 68, 80), wall, 3f, (x, y, c) => (x - 12) % 8 == 0 ? Darker(c, 0.75f) : c);
            cv.Piece(Box(32, 52, 48, 80), Darker(wall, 0.5f), 2f);
            cv.Piece(Box(52, 44, 62, 54), C(1f, 0.84f, 0.46f), 1f);
            cv.Piece((x, y) => y > 14 && y < 38 && Mathf.Abs(x - 40f) < 34f - (38f - y) * 0.9f, SnowCap, 3f);
            cv.Piece(Box(54, 4, 60, 22), C(0.40f, 0.40f, 0.42f), 1.5f);   // tuyau du poêle
            return cv.Finish(C(0.14f, 0.08f, 0.08f), 0.45f);
        }

        public static readonly Vector2 SledPivot = new Vector2(0.5f, 6f / 40f);

        /// <summary>Traîneau de bois chargé d'une caisse et d'une tarière (72×40).</summary>
        public static Color[,] Sled()
        {
            var cv = new VolumeCanvas(72, 40);
            cv.Piece(Box(6, 30, 66, 34), C(0.36f, 0.24f, 0.14f), 1.5f);
            cv.Piece(Capsule(60, 26, 68, 18, 2f), C(0.36f, 0.24f, 0.14f), 1.5f);
            cv.Piece(Box(10, 22, 62, 30), C(0.66f, 0.46f, 0.28f), 2f, (x, y, c) => x % 9 == 0 ? Darker(c, 0.75f) : c);
            cv.Piece(Box(16, 8, 38, 22), C(0.56f, 0.40f, 0.24f), 2.5f);
            cv.Piece(Capsule(44, 6, 52, 22, 1.6f), C(0.60f, 0.62f, 0.66f), 1.5f);   // tarière
            return cv.Finish(C(0.14f, 0.10f, 0.08f), 0.45f);
        }

        public static readonly Vector2 InukshukPivot = new Vector2(0.5f, 4f / 72f);

        /// <summary>Inukshuk : silhouette de pierres empilées, bras écartés (48×72).</summary>
        public static Color[,] Inukshuk()
        {
            var cv = new VolumeCanvas(48, 72);
            Color stone = C(0.52f, 0.52f, 0.56f);
            cv.Piece(Ellipse(24, 68, 18, 4), C(0.30f, 0.36f, 0.46f, 0.35f), 0f, null, 0f);
            cv.Piece(Box(12, 46, 20, 68), stone, 2f);
            cv.Piece(Box(28, 46, 36, 68), Darker(stone, 0.95f), 2f);
            cv.Piece(Box(10, 36, 38, 46), Darker(stone, 1.05f), 2.5f);
            cv.Piece(Box(2, 28, 46, 36), stone, 2.5f);
            cv.Piece(Box(14, 14, 34, 28), Darker(stone, 0.92f), 2.5f);
            cv.Piece(Box(17, 4, 31, 14), stone, 2f);
            cv.Piece(Box(2, 26, 46, 29), SnowCap, 1f);
            cv.Piece(Box(17, 3, 31, 6), SnowCap, 1f);
            return cv.Finish(C(0.16f, 0.16f, 0.20f), 0.45f);
        }

        public static readonly Vector2 RidgePivot = new Vector2(0.5f, 6f / 48f);

        /// <summary>Bloc d'une crête de pression : plaques de glace soulevées et cassées (56×48, 3 variantes).</summary>
        public static Color[,] Ridge(int variant)
        {
            var cv = new VolumeCanvas(56, 48);
            var rng = new System.Random(500 + variant);
            cv.Piece(Ellipse(28, 43, 26, 5), C(0.30f, 0.40f, 0.52f, 0.3f), 0f, null, 0f);
            for (int i = 0; i < 4; i++)
            {
                float cx = 10 + i * 12 + rng.Next(-3, 4), top = 6 + rng.Next(0, 14);
                float lean = rng.Next(-6, 7);
                cv.Piece((x, y) => y > top && y < 44 && Mathf.Abs(x - cx - (44 - y) * lean / 40f) < 7f - (y - top) * 0.02f,
                    i % 2 == 0 ? C(0.78f, 0.88f, 0.96f) : C(0.66f, 0.80f, 0.92f), 3f,
                    (x, y, c) => y < top + 3 ? C(0.97f, 0.99f, 1f) : (x + y * 2) % 11 == 0 ? C(0.52f, 0.68f, 0.84f) : c);
            }

            return cv.Finish(C(0.24f, 0.36f, 0.50f), 0.45f);
        }

        public static readonly Vector2 IcebergPivot = new Vector2(0.5f, 14f / 96f);

        /// <summary>Iceberg qui flotte : sommet blanc découpé, faces bleues, partie immergée turquoise sous l'eau (112×96, 3 variantes).</summary>
        public static Color[,] Iceberg(int variant)
        {
            var cv = new VolumeCanvas(112, 96);
            var rng = new System.Random(700 + variant);
            float water = 82f;
            cv.Piece(Ellipse(56, water + 4, 50, 10), C(0.40f, 0.78f, 0.84f, 0.55f), 0f, null, 0f);   // la glace sous l'eau
            float[] peaks = { 20f + rng.Next(0, 16), 8f + rng.Next(0, 10), 26f + rng.Next(0, 18) };
            cv.Piece((x, y) =>
            {
                if (y > water || x < 10 || x > 102) return false;
                float u = (x - 10f) / 92f;
                float peak = u < 0.33f ? Mathf.Lerp(water - 12f, peaks[0], u / 0.33f) : u < 0.6f ? Mathf.Lerp(peaks[0], peaks[1], (u - 0.33f) / 0.27f) : Mathf.Lerp(peaks[1], peaks[2] + 30f, (u - 0.6f) / 0.4f);
                return y > peak;
            }, C(0.86f, 0.94f, 1f), 6f, (x, y, c) => x > 64 && y > 40 ? C(0.60f, 0.78f, 0.94f) : y > water - 6 ? C(0.70f, 0.86f, 0.96f) : c);
            cv.Piece(Box(4, water - 1, 108, water + 2), C(0.92f, 0.97f, 1f), 0.5f);   // écume
            return cv.Finish(C(0.26f, 0.42f, 0.60f), 0.4f);
        }

        /// <summary>Trou dans la glace (48×32, 4 images) : glace entaillée, à moitié percée, ouvert sur l'eau noire, en train de regeler.</summary>
        public static Color[,] Hole(int frame)
        {
            var cv = new VolumeCanvas(48, 32);
            Color chips = C(0.90f, 0.96f, 1f), rim = C(0.56f, 0.72f, 0.86f), water = C(0.04f, 0.10f, 0.20f);
            var rng = new System.Random(40 + frame);
            for (int i = 0; i < (frame == 0 ? 8 : 16); i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f, r = 13f + (float)rng.NextDouble() * 8f;
                cv.Piece(Ellipse(24 + Mathf.Cos(a) * r, 16 + Mathf.Sin(a) * r * 0.6f, 1.6f, 1.2f), chips, 1f);   // copeaux de glace
            }

            float open = frame == 0 ? 0f : frame == 1 ? 0.5f : 1f;
            cv.Piece(Ellipse(24, 16, 13, 8), rim, 2f);
            if (open > 0f)
            {
                cv.Piece(Ellipse(24, 16, 11 * open, 6.5f * open), water, 1f, (x, y, c) => frame == 3 && (x + y) % 3 != 0 ? C(0.70f, 0.82f, 0.92f) : (x * 3 + y) % 13 == 0 ? C(0.14f, 0.26f, 0.40f) : c, 0f);
            }
            else
            {
                cv.Piece(Ellipse(24, 16, 9, 5), C(0.66f, 0.80f, 0.92f), 1f, (x, y, c) => (x + y * 2) % 5 == 0 ? rim : c);
            }

            return cv.Finish(C(0.20f, 0.32f, 0.46f), 0.4f);
        }

        public static readonly Vector2 RockPivot = new Vector2(0.5f, 4f / 32f);

        /// <summary>Rocher sombre coiffé de neige (40×32, 2 variantes).</summary>
        public static Color[,] Rock(int variant)
        {
            var cv = new VolumeCanvas(40, 32);
            cv.Piece(Ellipse(20, 29, 17, 3), C(0.30f, 0.36f, 0.46f, 0.3f), 0f, null, 0f);
            cv.Piece(Ellipse(20, 20 - variant * 2, 16 - variant * 3, 11 + variant), C(0.40f, 0.40f, 0.44f), 5f);
            cv.Piece((x, y) => Ellipse(20, 20 - variant * 2, 16 - variant * 3, 11 + variant)(x, y) && y < 15 - variant * 2 + Mathf.Sin(x * 0.7f) * 1.5f, SnowCap, 3f);
            return cv.Finish(C(0.16f, 0.16f, 0.20f), 0.45f);
        }

        public static readonly Vector2 ShrubPivot = new Vector2(0.5f, 3f / 24f);

        /// <summary>Arbuste nain de la toundra qui dépasse de la neige (28×24, 2 variantes).</summary>
        public static Color[,] Shrub(int variant)
        {
            var cv = new VolumeCanvas(28, 24);
            Color twig = variant == 0 ? C(0.46f, 0.30f, 0.22f) : C(0.56f, 0.24f, 0.18f);
            for (int i = 0; i < 5; i++)
            {
                float a = -1.0f + i * 0.5f;
                cv.Piece(Capsule(14, 21, 14 + Mathf.Sin(a) * 10f, 21 - Mathf.Cos(a) * 14f, 1.2f), twig, 1f);
            }

            cv.Piece(Ellipse(14, 21, 12, 3), SnowCap, 2f);
            return cv.Finish(C(0.18f, 0.12f, 0.10f), 0.45f);
        }
    }
}
