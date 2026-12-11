using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La baie d'Ha Long dans le style en volume (32 px par case). Tuiles de sol (32×32, y depuis le bas, périodiques) :
    /// eau émeraude de la baie, eau claire du bord, sable doré, végétation profonde, chemin de terre rouge. Objets (y
    /// depuis le haut) : bougainvillier et fleurs de frangipanier. Arbres, bambous et bananier viennent du fleuve et du
    /// Japon dessinés deux fois plus fins ; passerelle et animaux viennent du récif et de l'île.
    /// </summary>
    public static class VolumeHaLongArt
    {
        public const int Size = 32;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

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

        /// <summary>Eau émeraude de la baie, image <paramref name="frame"/> (0 à 3) : la houle de l'île, verdie.</summary>
        public static Color[,] Bay(int variant, int frame) => HaLongArt.Bay(VolumeGroundArt.DeepWater(variant, frame));

        /// <summary>Eau claire du bord, vert jade.</summary>
        public static Color[,] Shallow(int variant) => HaLongArt.Shallow(VolumeGroundArt.Lagoon(variant));

        /// <summary>Sable doré ; 1 = coquillage, 2 = étoile de mer.</summary>
        public static Color[,] Sand(int variant) => HaLongArt.Sand(VolumeGroundArt.Sand(variant));

        /// <summary>Végétation profonde, vert sombre.</summary>
        public static Color[,] Green(int variant) => HaLongArt.Green(VolumeGroundArt.Grass(variant));

        /// <summary>Chemin de terre rouge tassée (latérite) : plaques plus sombres, cailloux clairs, quelques flaques sèches.</summary>
        public static Color[,] Path(int variant)
        {
            Color earth = C(0.66f, 0.38f, 0.26f), dark = C(0.56f, 0.30f, 0.20f), light = C(0.74f, 0.47f, 0.33f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 131 + variant) + (Hash(x, y, 130 + variant) - 0.5f) * 0.4f;
                    p[x, y] = n < -0.45f ? dark : n > 0.45f ? light : earth;
                }
            }

            var random = new System.Random(900 + variant);
            for (int k = 0; k < 6; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.1f + (float)random.NextDouble() * 0.8f, 1f,
                    k % 3 == 0 ? C(0.80f, 0.72f, 0.62f) : C(0.70f, 0.56f, 0.46f));
            }

            if (variant == 1)
            {
                // Une ornière plus sombre en travers.
                for (int x = 0; x < Size; x++)
                {
                    int y = Mathf.RoundToInt(12f + Mathf.Sin(x * 0.2f) * 2f);
                    p[x, y] = dark;
                    p[x, (y + 1) % Size] = Darker(dark, 0.9f);
                }
            }

            return p;
        }

        // ---------- Décor ----------

        /// <summary>Fleurs 32×32 : 0 touffe de bougainvillier magenta, 1 fleurs de frangipanier blanc et jaune tombées dans l'herbe.</summary>
        public static Color[,] Flowers(int variant)
        {
            var cv = new VolumeCanvas(Size, Size);
            Color leaf = C(0.18f, 0.42f, 0.20f);
            if (variant == 0)
            {
                cv.Piece(Union(Ellipse(10f, 21f, 7f, 5f), Ellipse(22f, 20f, 7f, 5f), Ellipse(16f, 25f, 8f, 4f)), leaf, 3f,
                    (x, y, c) => ((int)x * 3 + (int)y) % 7 == 0 ? Darker(c, 0.8f) : c);
                // Grappes de bractées magenta en petits triangles serrés.
                foreach ((float cx, float cy) in new[] { (8f, 17f), (14f, 14f), (21f, 15f), (25f, 19f), (17f, 20f), (11f, 22f) })
                {
                    cv.Piece(Union(Ellipse(cx - 1.4f, cy, 1.8f, 1.6f), Ellipse(cx + 1.4f, cy, 1.8f, 1.6f), Ellipse(cx, cy - 1.4f, 1.8f, 1.6f)),
                        C(0.86f, 0.18f, 0.54f), 1.4f, (x, y, c) => Mathf.Abs(x - cx) < 0.8f && Mathf.Abs(y - cy) < 0.8f ? C(1f, 0.94f, 0.80f) : c);
                }
            }
            else
            {
                cv.Piece(Union(Ellipse(9f, 22f, 4f, 2f), Ellipse(23f, 24f, 4.5f, 2f)), Darker(leaf, 1.1f), 1.5f);
                foreach ((float cx, float cy, float turn) in new[] { (10f, 14f, 0.2f), (21f, 11f, 1.1f), (17f, 21f, 0.6f), (26f, 19f, 1.6f) })
                {
                    var petals = new System.Func<float, float, bool>[5];
                    for (int k = 0; k < 5; k++)
                    {
                        float a = turn + k * Mathf.PI * 2f / 5f;
                        petals[k] = Ellipse(cx + Mathf.Cos(a) * 2.2f, cy + Mathf.Sin(a) * 2.2f, 1.9f, 1.9f);
                    }

                    cv.Piece(Union(petals), C(0.98f, 0.96f, 0.90f), 1.8f,
                        (x, y, c) => (x - cx) * (x - cx) + (y - cy) * (y - cy) < 3.2f ? C(1f, 0.82f, 0.30f) : c);
                }
            }

            return cv.Finish(C(0.06f, 0.14f, 0.06f), 0.45f);
        }
    }
}
