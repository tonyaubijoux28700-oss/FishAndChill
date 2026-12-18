using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Mobilier des salles de l'aquarium (pixel art provisoire, pied en bas au milieu) : il ne reste que la bouée de la salle des fjords.
    /// </summary>
    public static class AquariumPropArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);
        private static Color S(Color c, float light) => DetailedFish.Shade(c, light);

        private static float Noise(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 73856093 ^ y * 19349663 ^ seed * 83492791;
                h = (h << 13) ^ h;
                return ((h * (h * h * 15731 + 789221) + 1376312589) & 0x7fffffff) / 2147483647f;
            }
        }

        /// <summary>Ombre douce au sol sous un meuble, posée après le contour.</summary>
        private static void GroundShadow(Color[,] p, float cx, float rx, float ry)
        {
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < Mathf.CeilToInt(ry * 2f) + 1 && y < p.GetLength(1); y++)
                {
                    float dx = (x + 0.5f - cx) / rx;
                    float dy = (y + 0.5f - ry) / ry;
                    if (dx * dx + dy * dy <= 1f && p[x, y].a < 0.01f) p[x, y] = C(0f, 0f, 0f, 0.28f);
                }
            }
        }

        private static Color[,] Finish(Color[,] p, Color outline, float cx, float rx, float ry)
        {
            PixelArt.SelectiveOutline(p, outline, 0.5f);
            GroundShadow(p, cx, rx, ry);
            return p;
        }

        // ---------- Bouée (salle des fjords) ----------

        /// <summary>Bouée de sauvetage rouge et blanche accrochée à un poteau de bois.</summary>
        public static Color[,] Lifebuoy()
        {
            var p = new Color[22, 38];
            PixelArt.Rect(p, 10, 1, 12, 34, C(0.62f, 0.46f, 0.30f));
            for (int x = 0; x < 22; x++)
            {
                for (int y = 0; y < 38; y++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(11f, 24f));
                    if (d > 8f || d < 4.2f) continue;
                    float a = Mathf.Atan2(y + 0.5f - 24f, x + 0.5f - 11f);
                    bool red = Mathf.Repeat(a / (Mathf.PI * 0.5f), 1f) < 0.5f;
                    p[x, y] = S(red ? C(0.90f, 0.20f, 0.16f) : C(0.96f, 0.96f, 0.94f), 1.05f - (y - 24f) / 8f * -0.1f);
                }
            }

            return Finish(p, C(0.16f, 0.10f, 0.08f), 11f, 6f, 2f);
        }
    }
}
