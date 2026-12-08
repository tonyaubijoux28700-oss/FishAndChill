using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Icône 16×16 du phare pour la minimap (la façade est dans VolumeTownArt.Lighthouse).
    /// </summary>
    public static class LighthouseArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Red = C(0.86f, 0.22f, 0.22f);
        private static readonly Color White = C(0.97f, 0.96f, 0.93f);

        public static Color[,] Icon()
        {
            var p = new Color[16, 16];
            for (int y = 1; y <= 10; y++)
            {
                int half = y < 5 ? 3 : 2;
                PixelArt.Rect(p, 8 - half, y, 7 + half, y, (y / 3) % 2 == 0 ? Red : White);
            }

            PixelArt.Rect(p, 5, 11, 10, 13, C(1f, 0.90f, 0.50f));
            PixelArt.Rect(p, 6, 14, 9, 14, Red);
            PixelArt.Outline(p, C(0.12f, 0.08f, 0.09f));
            return p;
        }
    }
}
