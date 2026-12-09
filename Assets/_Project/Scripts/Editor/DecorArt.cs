using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Décor qui « incruste » les bâtiments dans l'île (16 px par case, même style que les personnages :
    /// formes rondes éclairées par paliers et contour sélectif) : pavés des parvis et chemins, et le petit rocher des
    /// lacs. Haies, buissons, massifs, lampadaires, tonneaux, caisses et panneau sont passés en volume (<see cref="VolumeDecorArt"/>).
    /// </summary>
    public static class DecorArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Outline = C(0.08f, 0.10f, 0.08f);
        private static readonly Color Leaf = C(0.27f, 0.60f, 0.28f);
        private static readonly Color LeafDark = C(0.17f, 0.42f, 0.22f);
        private static readonly Color StoneGrey = C(0.66f, 0.66f, 0.64f);

        /// <summary>Lumière d'en haut à gauche, comme les personnages.</summary>
        private static readonly Vector3 LightDirection = new Vector3(-0.45f, 0.70f, 0.55f).normalized;

        private static float Step(float value) => Mathf.Round(value * 6f) / 6f;

        /// <summary>Boule éclairée (ellipse) de couleur <paramref name="color"/>, avec un grain optionnel.</summary>
        private static void Blob(Color[,] p, float cx, float cy, float rx, float ry, Color color, int grainSeed = -1)
        {
            var random = grainSeed >= 0 ? new System.Random(grainSeed) : null;
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < p.GetLength(1); y++)
                {
                    float u = (x + 0.5f - cx) / rx;
                    float v = (y + 0.5f - cy) / ry;
                    float d = u * u + v * v;
                    if (d > 1f)
                    {
                        continue;
                    }

                    var normal = new Vector3(u, v, Mathf.Sqrt(1f - d)).normalized;
                    float light = 0.55f + 0.7f * Mathf.Max(0f, Vector3.Dot(normal, LightDirection));
                    if (random != null && random.NextDouble() < 0.18)
                    {
                        light -= 0.15f; // feuillage : petites ombres entre les feuilles
                    }

                    p[x, y] = DetailedFish.Shade(color, Step(light));
                }
            }
        }

        private static Color[,] Finish(Color[,] p)
        {
            PixelArt.SelectiveOutline(p, Outline, 0.55f);
            return p;
        }

        // ---------- Pavés ----------

        /// <summary>Pavés irréguliers beige-gris (16×16, périodique) ; variante 1 avec quelques brins d'herbe.</summary>
        public static Color[,] Paving(int variant)
        {
            var p = new Color[16, 16];
            Color grout = C(0.55f, 0.52f, 0.46f);
            Color[] stones = { C(0.82f, 0.78f, 0.70f), C(0.77f, 0.73f, 0.66f), C(0.86f, 0.83f, 0.76f) };

            // Rangées de pavés de 8×5 environ, décalées d'une rangée à l'autre.
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    int row = y / 4;
                    int shifted = (x + (row % 2) * 4) % 16;
                    int column = shifted / 8;
                    int lx = shifted % 8;
                    int ly = y % 4;
                    bool joint = lx == 7 || ly == 3;
                    if (joint)
                    {
                        p[x, y] = grout;
                        continue;
                    }

                    Color stone = stones[(row * 3 + column + variant) % stones.Length];
                    float light = ly == 2 || lx == 0 ? 1.12f : ly == 0 || lx == 6 ? 0.88f : 1f; // arêtes éclairées
                    p[x, y] = DetailedFish.Shade(stone, light);
                }
            }

            if (variant == 1)
            {
                PixelArt.Set(p, 7, 3, Leaf);
                PixelArt.Set(p, 8, 4, LeafDark);
                PixelArt.Set(p, 3, 11, Leaf);
            }

            return p;
        }

        /// <summary>Rocher moussu 16×12.</summary>
        public static Color[,] Rock(int variant)
        {
            var p = new Color[16, 12];
            Blob(p, 7.5f, 4.5f, 7f, 4.8f, StoneGrey);
            if (variant == 1)
            {
                Blob(p, 12f, 3.5f, 3.5f, 3f, C(0.60f, 0.60f, 0.58f));
            }

            for (int x = 3; x <= 9; x++)
            {
                PixelArt.Set(p, x, 8 + (x % 2), Color.Lerp(StoneGrey, Leaf, 0.6f)); // mousse sur le dessus
            }

            return Finish(p);
        }
    }
}
