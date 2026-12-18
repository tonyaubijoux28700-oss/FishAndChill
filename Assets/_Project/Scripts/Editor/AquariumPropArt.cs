using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Mobilier des salles de l'aquarium (pixel art provisoire, pied en bas au milieu), propre à chaque salle :
    /// lac (barque exposée, bancs en rondins, sapins en pot), Amazonie (pirogue, monstera et palmier en pot, tronc moussu),
    /// Japon (bonsaï sur sa table basse, bancs de pierre, rochers du jardin zen).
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

        // ---------- Salle du lac ----------

        /// <summary>Vieille barque en bois exposée sur deux tréteaux, avec ses deux rames croisées.</summary>
        public static Color[,] RowboatDisplay()
        {
            var p = new Color[76, 42];
            Color wood = C(0.56f, 0.34f, 0.18f);
            Color paint = C(0.24f, 0.44f, 0.56f);
            Color trestle = C(0.40f, 0.28f, 0.16f);
            foreach (int tx in new[] { 18, 56 })
            {
                CreatureArt.Limb(p, tx - 6, 2, tx, 16, 1.2f, trestle);
                CreatureArt.Limb(p, tx + 6, 2, tx, 16, 1.2f, trestle);
                PixelArt.Rect(p, tx - 7, 15, tx + 7, 17, S(trestle, 1.1f));
            }

            // Coque vue de côté : bordé peint en bleu en haut, bois en dessous, étrave relevée.
            for (int x = 4; x <= 72; x++)
            {
                float t = (x - 4) / 68f;
                float bottom = 18f + Mathf.Pow(Mathf.Abs(t - 0.5f) * 2f, 2.2f) * 10f;
                float top = 32f + (t > 0.85f ? (t - 0.85f) * 30f : 0f) + (t < 0.1f ? (0.1f - t) * 20f : 0f);
                for (int y = Mathf.RoundToInt(bottom); y <= Mathf.RoundToInt(top); y++)
                {
                    bool plankSeam = (y - Mathf.RoundToInt(bottom)) % 4 == 3;
                    Color c = y > top - 4 ? paint : wood;
                    if (plankSeam) c = S(c, 0.75f);
                    if (y >= top - 1) c = S(c, 1.25f);
                    p[x, y] = c;
                }
            }

            // Rames croisées posées dessus.
            CreatureArt.Limb(p, 14, 40, 60, 30, 0.9f, C(0.74f, 0.58f, 0.36f));
            CreatureArt.Limb(p, 60, 40, 14, 30, 0.9f, C(0.70f, 0.54f, 0.32f));
            CreatureArt.Blob(p, 62, 29, 4f, 1.6f, C(0.74f, 0.58f, 0.36f), -0.2f);
            CreatureArt.Blob(p, 12, 29, 4f, 1.6f, C(0.70f, 0.54f, 0.32f), 0.2f);
            return Finish(p, C(0.14f, 0.08f, 0.04f), 38f, 34f, 3f);
        }

        /// <summary>Banc taillé dans un rondin : écorce, bouts sciés aux cernes, deux petits pieds.</summary>
        public static Color[,] LogBench()
        {
            var p = new Color[58, 22];
            Color bark = C(0.38f, 0.24f, 0.14f);
            PixelArt.Rect(p, 9, 2, 13, 9, S(bark, 0.8f));
            PixelArt.Rect(p, 44, 2, 48, 9, S(bark, 0.8f));
            for (int x = 4; x <= 53; x++)
            {
                for (int y = 8; y <= 19; y++)
                {
                    float v = (y - 13.5f) / 6f;
                    Color c = Noise(x / 3, y, 4) > 0.75f ? S(bark, 0.8f) : bark;
                    c = S(c, 1.05f + v * 0.25f);
                    if (y == 19) c = C(0.70f, 0.54f, 0.32f); // assise rabotée
                    p[x, y] = c;
                }
            }

            foreach (int ex in new[] { 4, 53 })
            {
                for (int y = 8; y <= 18; y++)
                {
                    float d = Mathf.Abs(y - 13f);
                    p[ex, y] = d % 3 < 1 ? C(0.62f, 0.44f, 0.24f) : C(0.80f, 0.64f, 0.40f); // cernes
                }
            }

            return Finish(p, C(0.12f, 0.07f, 0.04f), 29f, 26f, 2.5f);
        }

        /// <summary>Petit sapin dans un bac en bois cerclé.</summary>
        public static Color[,] PottedFir()
        {
            var p = new Color[26, 44];
            Color tub = C(0.48f, 0.32f, 0.18f);
            PixelArt.Rect(p, 6, 1, 19, 10, tub);
            PixelArt.Rect(p, 6, 3, 19, 3, C(0.30f, 0.30f, 0.32f));
            PixelArt.Rect(p, 6, 8, 19, 8, C(0.30f, 0.30f, 0.32f));
            PixelArt.Rect(p, 12, 10, 13, 14, C(0.36f, 0.24f, 0.14f));
            Color needles = C(0.14f, 0.38f, 0.24f);
            for (int tier = 0; tier < 4; tier++)
            {
                int baseY = 13 + tier * 7;
                float half = 10f - tier * 2.2f;
                for (int y = baseY; y < baseY + 9 && y < 44; y++)
                {
                    float w = half * (1f - (y - baseY) / 9f) + 0.5f;
                    for (int x = 0; x < 26; x++)
                    {
                        float dx = x + 0.5f - 13f;
                        if (Mathf.Abs(dx) <= w) p[x, y] = S(needles, 1.05f - dx / Mathf.Max(1f, w) * 0.22f);
                    }
                }
            }

            return Finish(p, C(0.04f, 0.10f, 0.06f), 13f, 9f, 2f);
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
