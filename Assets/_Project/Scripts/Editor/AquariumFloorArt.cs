using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Sols des salles de l'aquarium (en bas de chaque image de salle, 416 px de large, jusqu'au meuble du bassin) :
    /// parquet en vannerie de chêne et tapis rond tressé (lac), ponton de planches usées, mousse et feuilles (Amazonie),
    /// jardin zen de gravier ratissé, pas japonais et engawa de bois devant le bassin (Japon).
    /// </summary>
    public static class AquariumFloorArt
    {
        public const int StandBottom = 166;
        private const int Room = 32;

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

        /// <summary>Lueur du bassin qui monte vers le fond de la salle.</summary>
        private static Color Glow(Color c, int y, Color tint, float strength)
        {
            float glow = Mathf.InverseLerp(100f, StandBottom, y);
            return Color.Lerp(c, tint, Mathf.Round(glow * 4f) / 4f * strength);
        }

        // ---------- Amazonie : ponton de planches ----------

        public static void Amazon(Color[,] p)
        {
            int w = p.GetLength(0);
            Color teak = C(0.52f, 0.36f, 0.22f);
            Color moss = C(0.30f, 0.50f, 0.20f);
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < StandBottom; y++)
                {
                    int row = y / 7;
                    int end = (x + row * 23) % 56;
                    int plank = (x + row * 23) / 56;
                    Color c = S(teak, 0.9f + Noise(plank, row, 3) * 0.22f);
                    if (Noise(x / 5, y, 4) > 0.86f) c = S(c, 0.84f);          // fil du bois
                    if (y % 7 == 0) c = C(0.10f, 0.07f, 0.05f);              // jour entre deux planches
                    else if (end == 0) c = C(0.16f, 0.10f, 0.06f);           // bout de planche
                    else if ((end == 2 || end == 53) && y % 7 == 3) c = C(0.30f, 0.30f, 0.32f); // clous
                    else if (Noise(x, y, 9) > 0.996f) c = C(0.30f, 0.18f, 0.10f); // nœud

                    // Mousse vers le bas et le long des murs.
                    float edge = Mathf.Min(y, Mathf.Min(x - Room - 10, w - 10 - x));
                    if (edge < 14 && Noise(x / 3, y / 3, 7) > 0.35f + edge / 20f) c = S(moss, 0.9f + Noise(x, y, 8) * 0.25f);
                    p[x, y] = Glow(c, y, C(0.86f, 0.62f, 0.30f), 0.22f);
                }
            }

            // Feuilles mortes tombées sur le ponton.
            var random = new System.Random(71);
            Color[] leaves = { C(0.74f, 0.40f, 0.16f), C(0.62f, 0.50f, 0.20f), C(0.50f, 0.28f, 0.12f) };
            for (int i = 0; i < 40; i++)
            {
                int x = random.Next(Room + 12, w - 12);
                int y = random.Next(4, StandBottom - 6);
                Color leaf = leaves[i % leaves.Length];
                PixelArt.Set(p, x, y, leaf);
                PixelArt.Set(p, x + 1, y, S(leaf, 1.15f));
                PixelArt.Set(p, x + 1, y + 1, S(leaf, 0.85f));
            }
        }
    }
}
