using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le sac ouvert, vu de dessus, de la page « Mes poissons » : un bord propre à chaque sac (sacoche de cuir cousue,
    /// besace de toile à sangles, glacière bleue, grande glacière rouge, malle du capitaine) autour d'un lit de glace pilée ; et le petit tas de
    /// glaçons qui recouvre le bas de chaque poisson. 1 pixel = 4 unités, comme la charte.
    /// </summary>
    public static class OpenBagArt
    {
        public const int Width = 220;
        public const int Height = 148;
        private const float Rim = 11f;

        private static Color C(float r, float g, float b) => new Color(r, g, b, 1f);

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }

        private static System.Func<float, float, bool> Round(float x0, float y0, float x1, float y1, float r) => (x, y) =>
        {
            float dx = Mathf.Max(x0 + r - x, x - (x1 - r), 0f), dy = Mathf.Max(y0 + r - y, y - (y1 - r), 0f);
            return dx * dx + dy * dy <= r * r;
        };

        /// <summary>Glace pilée : éclats irréguliers à facettes, clairs en haut à gauche, bleutés dans les creux.</summary>
        private static Color Ice(int x, int y, int size, int seed)
        {
            float best = 99f, second = 99f;
            Vector2 center = Vector2.zero;
            int gx = Mathf.FloorToInt((float)x / size), gy = Mathf.FloorToInt((float)y / size), id = 0;
            for (int i = gx - 1; i <= gx + 1; i++)
            {
                for (int j = gy - 1; j <= gy + 1; j++)
                {
                    var p = new Vector2((i + 0.15f + 0.7f * Hash(i, j, seed)) * size, (j + 0.15f + 0.7f * Hash(i, j, seed + 1)) * size);
                    float d = Vector2.Distance(p, new Vector2(x, y));
                    if (d < best) { second = best; best = d; center = p; id = i * 31 + j * 17; }
                    else if (d < second) second = d;
                }
            }

            float facet = ((center.x - x) + (center.y - y)) / size;
            float light = 0.90f + 0.07f * Hash(id, 3, seed) + (facet > 0.12f ? 0.05f : facet < -0.35f ? -0.05f : 0f);
            Color ice = C(0.74f, 0.88f, 0.96f) * light;
            if (second - best < 1.1f) ice = C(0.60f, 0.77f, 0.88f);
            else if (best < 1.1f && Hash(id, 5, seed) > 0.88f) ice = Color.white;
            ice.a = 1f;
            return ice;
        }

        /// <summary>L'intérieur du sac de ce niveau (0 : sacoche, 1 : besace, 2 : glacière, 3 : grande glacière, 4 : malle du capitaine).</summary>
        public static Color[,] Bag(int level)
        {
            var cv = new VolumeCanvas(Width, Height);
            Color[] rims = { C(0.52f, 0.31f, 0.17f), C(0.45f, 0.50f, 0.30f), C(0.20f, 0.48f, 0.74f), C(0.78f, 0.22f, 0.20f), C(0.36f, 0.24f, 0.34f) };
            Color rim = rims[level], leather = C(0.46f, 0.27f, 0.14f), brass = C(0.90f, 0.70f, 0.30f), white = C(0.92f, 0.94f, 0.95f);
            bool cloth = level < 2;
            cv.Piece(Round(1f, 1f, Width - 2f, Height - 2f, cloth ? 16f : 9f), rim, 5f, (x, y, c) =>
            {
                if (level == 1) return (x + y) % 2 == 0 ? Darker(c, 0.93f) : c;                                        // toile
                if (level == 0) return Hash(x, y, 2) > 0.92f ? Darker(c, 0.86f) : c;                                   // grain du cuir
                if (level == 4) return Mathf.Repeat(Mathf.Min(Mathf.Min(x, Width - x), Mathf.Min(y, Height - y)), 5f) < 1f ? Darker(c, 0.72f) : c;   // planches
                return c;
            });

            if (level == 4)
            {
                // Liseré et gros coins de laiton.
                cv.Piece(Round(7f, 7f, Width - 8f, Height - 8f, 7f), brass, 2f);
                foreach (float x in new[] { 1f, Width - 21f })
                {
                    foreach (float y in new[] { 1f, Height - 21f })
                    {
                        cv.Piece(Round(x, y, x + 19f, y + 19f, 6f), brass, 3f, (px, py, c) => (px - (int)x) % 13 == 3 && (py - (int)y) % 13 == 3 ? Darker(c, 0.5f) : c);
                    }
                }
            }
            else if (cloth)
            {
                // Couture qui fait tout le tour.
                Color thread = C(0.90f, 0.78f, 0.52f);
                System.Func<float, float, bool> outer = Round(5f, 5f, Width - 6f, Height - 6f, 12f), inner = Round(6f, 6f, Width - 7f, Height - 7f, 11f);
                cv.Piece((x, y) => outer(x, y) && !inner(x, y) && Mathf.Repeat(x + y, 6f) < 3.5f, thread, 0.5f);
            }
            else
            {
                // Joint blanc de la glacière.
                cv.Piece(Round(6f, 6f, Width - 7f, Height - 7f, 7f), white, 2f);
            }

            cv.Piece(Round(Rim - 1f, Rim - 1f, Width - Rim, Height - Rim, 8f), C(0.16f, 0.22f, 0.30f), 0.5f);
            foreach (float cx in new[] { 48f, Width - 49f })
            {
                if (cloth)
                {
                    // Sangles et boucles.
                    cv.Piece(Box(cx - 6f, 0f, cx + 6f, 11f), leather, 2f);
                    cv.Piece(Union(Box(cx - 8f, 2f, cx + 8f, 4f), Box(cx - 8f, 7f, cx + 8f, 9f), Box(cx - 8f, 2f, cx - 6f, 9f), Box(cx + 6f, 2f, cx + 8f, 9f)), brass, 1f);
                }
                else
                {
                    // Charnières, et loquets en bas.
                    cv.Piece(Box(cx - 9f, 1f, cx + 9f, 7f), level == 4 ? brass : white, 1.5f, (x, y, c) => x == (int)cx - 5 || x == (int)cx + 5 ? Darker(c, 0.6f) : c);
                    cv.Piece(Box(cx - 6f, Height - 9f, cx + 6f, Height - 2f), level >= 3 ? brass : white, 1.5f);
                }
            }

            Color[,] art = cv.Finish(C(0.12f, 0.08f, 0.07f), 0.5f);
            System.Func<float, float, bool> bed = Round(Rim, Rim, Width - Rim - 1f, Height - Rim - 1f, 7f);
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (!bed(x, y)) continue;
                    // Ombre du bord sur la glace, surtout en haut et à gauche.
                    float shade = Mathf.Min(1f, 0.55f + Mathf.Min(x - Rim, y - Rim) * 0.07f);
                    Color ice = Ice(x, y, 12, 4) * shade;
                    ice.a = 1f;
                    art[x, Height - 1 - y] = ice;
                }
            }

            return art;
        }

        public const int CubesWidth = 44;
        public const int CubesHeight = 12;

        /// <summary>Éclats de glace posés sur le bas d'un poisson : il a l'air enfoncé dedans.</summary>
        public static Color[,] Cubes(int seed)
        {
            var cv = new VolumeCanvas(CubesWidth, CubesHeight);
            for (int k = 0; k < 9; k++)
            {
                float x = 4f + k * 4.8f, r = 2.2f + 2f * Hash(k, 1, seed), y = CubesHeight - 2f - r * 0.7f - 2.5f * Hash(k, 2, seed) * Mathf.Sin(k / 8f * Mathf.PI);
                cv.Piece(CreatureShapes.Poly(new Vector2(x - r, y + r * 0.6f), new Vector2(x - r * 0.5f, y - r * 0.8f), new Vector2(x + r * 0.8f, y - r * 0.6f), new Vector2(x + r, y + r * 0.7f)),
                    Hash(k, 3, seed) > 0.5f ? C(0.80f, 0.92f, 0.98f) : C(0.68f, 0.84f, 0.94f), 1.5f);
            }

            return cv.Finish(C(0.42f, 0.62f, 0.78f), 0.4f);
        }

        /// <summary>Enregistre les sacs ouverts, les glaçons et l'empreinte, et les branche sur l'inventaire.</summary>
        public static void Wire(UnityEditor.SerializedObject hud)
        {
            const string folder = "Assets/_Project/Art/UI/SacOuvert";
            PixelArt.EnsureFolder(folder);
            Sprite Save(string file, Color[,] pixels) =>
                PixelArt.Save($"{folder}/{file}.png", pixels, UiSkinArt.PixelsPerUnit, new Vector2(0.5f, 0.5f), Vector4.zero, FilterMode.Point);

            string[] names = { "Sacoche", "Besace", "Glaciere", "Grande_Glaciere", "Malle" };
            UnityEditor.SerializedProperty bags = hud.FindProperty("_openBags");
            bags.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++) bags.GetArrayElementAtIndex(i).objectReferenceValue = Save(names[i], Bag(i));
            UnityEditor.SerializedProperty cubes = hud.FindProperty("_iceCubes");
            cubes.arraySize = 2;
            for (int i = 0; i < 2; i++) cubes.GetArrayElementAtIndex(i).objectReferenceValue = Save($"Glacons_{i}", Cubes(1 + i * 4));
            hud.FindProperty("_fishDent").objectReferenceValue = Save("Empreinte", FishDent());
        }

        /// <summary>Silhouette blanche d'un poisson, teintée en jeu : le creux d'une place libre.</summary>
        private static Color[,] FishDent()
        {
            const int w = 38, h = 20;
            var pixels = new Color[w, h];
            System.Func<float, float, bool> shape = Union(Ellipse(22f, 10f, 14f, 7f), CreatureShapes.Poly(new Vector2(11f, 10f), new Vector2(1f, 2f), new Vector2(4f, 10f), new Vector2(1f, 18f)));
            for (int x = 0; x < w; x++)
                for (int y = 0; y < h; y++)
                    pixels[x, y] = shape(x, y) ? Color.white : Color.clear;
            return pixels;
        }
    }
}
