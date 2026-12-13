using System;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'appât du labo (Dr Hina Teva) : le bocal de son bureau, qui se remplit d'une gelée lumineuse à mesure qu'on lui
    /// rapporte des bestioles en double, et l'appât qu'elle en tire.
    /// </summary>
    public static class LabBaitArt
    {
        public const int JarWidth = 22;
        public const int JarHeight = 32;

        private static readonly Color Ink = C(0.07f, 0.10f, 0.14f);
        private static readonly Color Jelly = C(0.20f, 0.82f, 0.76f);
        private static readonly Color Glow = C(0.66f, 1f, 0.90f);
        private static readonly Color Cork = C(0.74f, 0.54f, 0.34f);

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        /// <summary>Le bocal, rempli de <paramref name="fill"/> (0 vide, 1 plein).</summary>
        public static Color[,] Jar(float fill)
        {
            var cv = new VolumeCanvas(JarWidth, JarHeight);
            const float inTop = 11f, inBottom = 28f;
            float level = Mathf.Lerp(inBottom, inTop, Mathf.Clamp01(fill));
            Func<float, float, bool> body = VolumeCanvas.Union(VolumeCanvas.Box(3, 11, 19, 27),
                VolumeCanvas.Ellipse(11f, 11f, 8f, 3.5f), VolumeCanvas.Ellipse(11f, 27f, 8f, 3f));
            Color empty = C(0.50f, 0.64f, 0.72f);
            cv.Piece(body, empty, 4f, (x, y, c) =>
            {
                if (fill <= 0f || y < level || x < 4 || x > 17) return c;
                if (y < level + 1.6f) return Glow;                                        // surface qui brille
                if ((x * 5 + y * 3) % 23 == 0) return Glow;                              // bulles
                return Color.Lerp(Jelly, VolumeCanvas.Darker(Jelly, 0.72f), (y - level) / 18f);
            });
            // Étiquette de papier, avec une petite coquille dessinée.
            cv.Piece(VolumeCanvas.Box(7, 18, 15, 24), C(0.96f, 0.93f, 0.82f), 0.6f);
            cv.Piece(VolumeCanvas.Ellipse(11f, 21f, 2.1f, 1.7f), C(0.86f, 0.46f, 0.36f), 1f, (x, y, c) => x % 2 == 0 ? VolumeCanvas.Darker(c, 0.8f) : c, 1f);
            // Goulot et bouchon de liège, ficelle autour.
            cv.Piece(VolumeCanvas.Box(5, 7, 17, 10), C(0.72f, 0.84f, 0.90f), 1.2f);
            cv.Piece(VolumeCanvas.Box(6, 2, 16, 7), Cork, 2f, (x, y, c) => (x * 3 + y * 5) % 11 == 0 ? VolumeCanvas.Darker(c, 0.78f) : c);
            for (int y = 12; y < 26; y++) cv.Dot(4, y, y < 18 ? Color.white : C(0.80f, 0.94f, 1f));   // reflet du verre
            return cv.Finish(Ink, 0.55f);
        }

        /// <summary>L'appât : une bille de gelée lumineuse piquée sur un hameçon, une petite crevette prise dedans.</summary>
        public static Color[,] Bait(int width, int height)
        {
            var cv = new VolumeCanvas(width, height);
            float cx = width * 0.5f, cy = height * 0.56f, r = Mathf.Min(width, height) * 0.30f;
            Color steel = C(0.72f, 0.74f, 0.78f);
            cv.Piece(VolumeCanvas.Capsule(cx + 1f, 3f, cx + 1f, cy, 0.9f), steel, 0.8f);
            cv.Piece(VolumeCanvas.Union(VolumeCanvas.Capsule(cx + 1f, cy + r * 0.8f, cx - r * 0.6f, cy + r * 1.3f, 0.9f),
                VolumeCanvas.Capsule(cx - r * 0.6f, cy + r * 1.3f, cx - r * 1.25f, cy + r * 0.6f, 0.9f)), steel, 0.8f);
            cv.Piece(VolumeCanvas.Ellipse(cx, cy, r, r * 0.94f), Jelly, r * 0.8f, (x, y, c) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx + r * 0.25f, cy + r * 0.3f)) / r;
                return Color.Lerp(Glow, c, Mathf.Clamp01(d * 1.1f));
            });
            // La crevette en transparence : un arc rosé, segmenté.
            for (int i = 0; i <= 12; i++)
            {
                float a = Mathf.Lerp(-2.6f, 0.9f, i / 12f);
                float w = Mathf.Lerp(1.8f, 0.7f, i / 12f);
                cv.Piece(VolumeCanvas.Ellipse(cx + Mathf.Cos(a) * r * 0.46f, cy + Mathf.Sin(a) * r * 0.46f, w, w),
                    i % 3 == 0 ? C(0.86f, 0.40f, 0.36f) : C(1f, 0.62f, 0.50f), 1.2f, null, 1f);
            }

            cv.Piece(VolumeCanvas.Ellipse(cx - r * 0.5f, cy - r * 0.55f, r * 0.2f, r * 0.13f), Color.white, 0.5f, null, 1f);
            return cv.Finish(Ink, 0.5f);
        }
    }
}
