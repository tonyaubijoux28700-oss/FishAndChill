using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Gouffre, sous le laboratoire : une grotte marine fermée par une baie vitrée géante. Les légendes vaincues y nagent en
    /// taille réelle, une à la fois, celle dont on approche l'artefact. Trois couches : l'eau du fond, la roche et le sol (la baie est
    /// un trou), les socles. y compté depuis le haut.
    /// </summary>
    public static class LegendChasmArt
    {
        public const int Width = 960, Height = 448;
        /// <summary>Milieu et demi-taille de la baie vitrée.</summary>
        public const float GlassX = 480f, GlassY = 156f, GlassHalfX = 446f, GlassHalfY = 138f;
        private const float FloorTop = 302f;

        private static readonly Color Ink = C(0.02f, 0.03f, 0.06f);
        private static readonly Color Rock = C(0.25f, 0.27f, 0.33f);
        private static readonly Color Brass = C(0.50f, 0.38f, 0.22f);

        private static Color C(float r, float g, float b) => new Color(r, g, b, 1f);

        /// <summary>0 au milieu de la baie, 1 à son bord (rectangle aux coins très ronds, un peu irrégulier).</summary>
        private static float Edge(float x, float y, float grow)
        {
            float u = Mathf.Abs(x - GlassX) / (GlassHalfX + grow), v = Mathf.Abs(y - GlassY) / (GlassHalfY + grow);
            return Mathf.Pow(Mathf.Pow(u, 5f) + Mathf.Pow(v, 5f), 0.2f);
        }

        // ---------- L'eau du fond ----------

        public static Color[,] Water()
        {
            var cv = new VolumeCanvas(Width, Height);
            cv.Piece(Box(-1, -1, Width + 1, Height + 1), C(0.10f, 0.40f, 0.48f), 1f, (x, y, c) =>
            {
                float t = Mathf.Clamp01(y / 300f);
                Color water = Color.Lerp(c, C(0.02f, 0.07f, 0.14f), Mathf.Round(Mathf.Pow(t, 0.7f) * 18f + (x + y) % 2 * 0.5f) / 18.5f);
                float slant = x + y * 0.45f, ray = Mathf.Sin(slant * 0.017f) + Mathf.Sin(slant * 0.039f + 1.4f);
                return ray > 0.9f ? Color.Lerp(water, C(0.50f, 0.92f, 0.90f), (ray > 1.45f ? 0.26f : 0.13f) * (1f - t)) : water;
            }, 1f, 0.9f);

            // Les falaises du gouffre, de plus en plus proches, percées d'une trouée au milieu.
            foreach ((float seed, float wide, float gap, Color color) in new[] { (3f, 60f, 300f, C(0.06f, 0.24f, 0.31f)), (11f, 44f, 390f, C(0.04f, 0.16f, 0.23f)) })
                cv.Piece((x, y) => Mathf.Abs(x - GlassX) > gap - y * 0.35f + (Noise(y / wide, seed) - 0.5f) * 110f + (Noise(y / 13f, seed + 4f) - 0.5f) * 22f, color, 8f,
                    (x, y, c) => Noise(x / 12f, y / 7f) < 0.3f ? Darker(c, 0.84f) : c, 1f, 0.66f);

            // Les restes d'un temple englouti, au loin.
            Color ruin = C(0.08f, 0.26f, 0.31f);
            foreach ((float x, float top) in new[] { (352f, 168f), (404f, 150f), (456f, 196f), (552f, 154f), (604f, 178f) })
            {
                cv.Piece(Box(x - 11f, top, x + 11f, 300f), ruin, 5f, (px, py, c) => (px - (int)x + 40) % 5 == 0 ? Darker(c, 0.78f) : c, 1f, 0.6f);
                cv.Piece(Box(x - 15f, top - 5f, x + 15f, top + 4f), ruin, 2.5f, null, 1f, 0.6f);
            }

            cv.Piece(Poly(new Vector2(334, 140), new Vector2(424, 132), new Vector2(424, 146), new Vector2(334, 154)), ruin, 3f, null, 1f, 0.6f);

            // Le fond et ses éboulis.
            cv.Piece((x, y) => y > 258f + Mathf.Sin(x * 0.011f) * 9f + Noise(x / 26f, 5f) * 12f, C(0.09f, 0.20f, 0.25f), 5f,
                (x, y, c) => Hash(x, y) > 0.94f ? Darker(c, 1.5f) : Mathf.Sin(x * 0.07f + y * 0.5f) > 0.85f ? Darker(c, 0.8f) : c, 1f, 0.6f);
            for (int k = 0; k < 26; k++)
            {
                float size = 7f + Hash(k, 9) * 17f;
                cv.Piece(Ellipse(40f + Hash(k, 21) * 880f, 276f + Hash(k, 5) * 24f, size, size * 0.62f), C(0.10f, 0.19f, 0.25f), size * 0.4f, (x, y, c) => Noise(x / 5f, y / 4f) < 0.3f ? Darker(c, 0.8f) : c, 0.9f, 0.5f);
            }

            return cv.Finish(Ink, 0.2f);
        }

        // ---------- La roche, la baie, le sol ----------

        public static Color[,] Cave()
        {
            var cv = new VolumeCanvas(Width, Height);
            cv.Piece((x, y) => y < FloorTop && Edge(x, y, 0f) > 1f, Rock, 7f, (x, y, c) =>
            {
                float n = Noise(x / 17f, y / 10f) + Noise(x / 6f, y / 5f) * 0.4f;
                Color k = n < 0.5f ? Darker(c, 0.72f) : n > 1f ? Darker(c, 1.22f) : c;
                return Noise(x / 9f + 40f, y / 9f) > 0.78f ? Color.Lerp(k, C(0.20f, 0.40f, 0.32f), 0.5f) : k;
            });

            // Le sol de pierre mouillée : la lumière de l'eau s'y étale devant la baie.
            cv.Piece(Box(-1, FloorTop, Width + 1, Height + 1), C(0.22f, 0.25f, 0.30f), 1f, (x, y, c) =>
            {
                float down = (y - FloorTop) / (Height - FloorTop), row = Mathf.Floor(Mathf.Pow(down, 0.8f) * 5f);
                float slab = Mathf.Repeat(x + row * 37f + (Noise(row, 3f) - 0.5f) * 30f, 74f), line = Mathf.Repeat(Mathf.Pow(down, 0.8f) * 5f, 1f);
                Color k = Darker(c, 0.86f + 0.28f * Noise(Mathf.Floor((x + row * 37f) / 74f) * 3f, row * 5f));
                if (slab < 1.5f || line < 0.06f) return Darker(c, 0.55f);
                if (Noise(x / 7f, y / 4f) < 0.22f) k = Darker(k, 0.85f);
                float ripple = Mathf.Sin(x * 0.05f + Mathf.Sin(y * 0.22f) * 2.4f) + Mathf.Sin(x * 0.021f - y * 0.11f);
                k = Color.Lerp(k, C(0.16f, 0.56f, 0.60f), Mathf.Clamp01(1f - down * 1.25f) * (ripple > 0.9f ? 0.5f : 0.24f));
                return k;
            }, 0.9f, 0.8f);

            // Le cadre de laiton riveté, posé dans la roche, et ses quatre nervures qui se courbent.
            cv.Piece((x, y) => Edge(x, y, 9f) < 1f && Edge(x, y, 0f) > 1f, Brass, 4f, (x, y, c) =>
            {
                if (Edge(x, y, 4.5f) is > 0.9965f and < 1.0035f && (x / 2 + y / 2) % 10 == 0) return Darker(c, 1.6f);
                return Noise(x / 16f, y / 12f) > 0.66f ? Color.Lerp(c, C(0.22f, 0.42f, 0.38f), 0.6f) : c;
            });
            foreach (float s in new[] { -1f, 1f })
                cv.Piece((x, y) => Edge(x, y, 2f) < 1f && Mathf.Abs(x - GlassX - s * (206f + 26f * Mathf.Cos((y - GlassY) / GlassHalfY * 1.5f))) < 3.4f, Brass, 3f,
                    (x, y, c) => y % 46 < 4 ? Darker(c, 1.35f) : Noise(x / 8f, y / 18f) > 0.66f ? Color.Lerp(c, C(0.22f, 0.42f, 0.38f), 0.6f) : c);

            // L'appui de pierre sous la vitre, stalactites, grosses pierres de chaque côté.
            cv.Piece((x, y) => y > 292f && y < 308f && x > 22f && x < 938f, Darker(Rock, 1.15f), 4f, (x, y, c) => x % 58 < 2 ? Darker(c, 0.6f) : Noise(x / 8f, y / 4f) < 0.3f ? Darker(c, 0.84f) : c);
            for (int k = 0; k < 17; k++)
            {
                float x = 24f + k * 57f + (Hash(k, 3) - 0.5f) * 30f, len = 14f + Hash(k, 7) * 34f, half = 5f + Hash(k, 11) * 6f;
                cv.Piece(Poly(new Vector2(x - half, 10), new Vector2(x + half, 10), new Vector2(x + half * 0.3f, 10 + len * 0.7f), new Vector2(x, 12 + len)), Darker(Rock, 0.9f), 4f, (px, py, c) => py % 7 == 0 ? Darker(c, 0.8f) : c);
            }

            foreach ((float x, float y, float r) in new[] { (14f, 318f, 30f), (48f, 330f, 17f), (944f, 316f, 32f), (908f, 331f, 16f), (4f, 372f, 22f), (956f, 366f, 22f) })
                cv.Piece(Ellipse(x, y, r, r * 0.72f), Rock, r * 0.3f, (px, py, c) => Noise(px / 6f, py / 5f) < 0.35f ? Darker(c, 0.78f) : c, 0.7f);
            // La trappe par où l'on remonte au laboratoire, au milieu du bas.
            cv.Piece(Box(446, 424, 514, 449), Brass, 2.5f, (x, y, c) => Noise(x / 8f, y / 6f) > 0.66f ? Color.Lerp(c, C(0.22f, 0.42f, 0.38f), 0.6f) : c);
            cv.Piece(Box(451, 429, 509, 449), C(0.06f, 0.07f, 0.10f), 1f, (x, y, c) => y % 7 < 3 ? Color.Lerp(C(0.98f, 0.80f, 0.46f), c, (y - 429) / 24f) : c, 1f, 0.9f);
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Les reflets de l'eau sur le sol, transparents, qui glissent doucement.</summary>
        public static Color[,] Ripples()
        {
            var p = new Color[Width, Height];
            for (int x = 30; x < Width - 30; x++)
            for (int y = (int)FloorTop + 8; y < 400; y++)
            {
                float wave = Mathf.Sin(x * 0.047f + Mathf.Sin(y * 0.2f) * 2.2f) + Mathf.Sin(x * 0.023f - y * 0.16f + 2f);
                if (wave > 1.15f) p[x, Height - 1 - y] = new Color(0.40f, 0.92f, 0.92f, (wave > 1.5f ? 0.32f : 0.18f) * Mathf.InverseLerp(400f, FloorTop, y));
            }

            return p;
        }

        /// <summary>La lueur dorée derrière un artefact allumé (transparente).</summary>
        public static Color[,] Glow()
        {
            const int size = 104;
            var p = new Color[size, size];
            for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), Vector2.one * size * 0.5f) / (size * 0.5f);
                if (d < 1f) p[x, y] = new Color(1f, 0.82f, 0.45f, 0.6f * Mathf.Round((1f - d) * 10f) / 10f);
            }

            return p;
        }

        // ---------- Un socle ----------

        public const int PlinthWidth = 56, PlinthHeight = 34;

        public static Color[,] Plinth()
        {
            var cv = new VolumeCanvas(PlinthWidth, PlinthHeight);
            cv.Piece(Box(5, 9, 51, 33), Darker(Rock, 1.1f), 3f, (x, y, c) => Noise(x / 5f, y / 4f) < 0.3f ? Darker(c, 0.82f) : c);
            cv.Piece(Union(Box(2, 4, 54, 12), Ellipse(28f, 5f, 26f, 4f)), Darker(Rock, 1.4f), 3f);
            cv.Piece(Ellipse(28f, 5f, 19f, 2.4f), C(0.10f, 0.12f, 0.16f), 1f);
            cv.Piece(Box(17, 17, 39, 26), Brass, 1.6f, (x, y, c) => y is 20 or 23 && x > 20 && x < 36 ? Darker(c, 0.6f) : c);
            return cv.Finish(Ink, 0.6f);
        }
    }
}
