using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le lac d'Annecy dans le style en volume (32 px par case, même taille à l'écran que les anciens dessins à 16 px).
    /// Tuiles de sol (tableaux 32×32, y depuis le bas, périodiques) : eau calme animée, hauts-fonds sur galets, galets de
    /// la rive, pré alpin (gentianes, marguerites), terre battue, falaise et cascade. Objets (y depuis le haut pendant le
    /// dessin) : sapin, hêtre, bouleau, roseaux, nénuphars, herbes hautes, touffes de fleurs, passerelle.
    /// </summary>
    public static class VolumeLakeArt
    {
        public const int Size = 32;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static Color Shade(Color c, float k) => new Color(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k), c.a);

        private static int Wrap(int v) => ((v % Size) + Size) % Size;

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }

        /// <summary>Pose une couleur transparente (ombre, eau) là où le dessin est vide ; forme en coordonnées y depuis le haut.</summary>
        internal static Color[,] Glaze(Color[,] p, System.Func<float, float, bool> shape, Color color)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (p[x, y].a <= 0f && shape(x + 0.5f, h - 1 - y + 0.5f)) p[x, y] = color;
                }
            }

            return p;
        }

        private static readonly Color Stone = C(0.58f, 0.57f, 0.55f);
        private static readonly Color StoneDark = C(0.38f, 0.37f, 0.37f);
        private static readonly Color StoneLight = C(0.74f, 0.72f, 0.68f);
        private static readonly Color Moss = C(0.34f, 0.52f, 0.26f);

        // ======================================================================
        // Eau
        // ======================================================================

        /// <summary>
        /// Eau du lac, image <paramref name="frame"/> (0 à 3) : bleu-vert profond et calme, plaques plus claires (reflet
        /// du ciel et des montagnes), risées en tirets clairs qui glissent de 8 px par image, reflet qui scintille.
        /// </summary>
        public static Color[,] Water(int variant, int frame)
        {
            Color deep = C(0.13f, 0.40f, 0.48f), mid = C(0.16f, 0.46f, 0.53f), sky = C(0.22f, 0.54f, 0.60f);
            Color ripple = C(0.40f, 0.70f, 0.74f), dark = C(0.11f, 0.35f, 0.43f), sparkle = C(0.90f, 0.98f, 1f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 11 + variant * 3);
                    p[x, y] = n < -0.4f ? deep : n > 0.5f ? sky : mid;
                }
            }

            // Risées : tirets horizontaux clairs avec une ombre dessous, en quinconce, qui glissent vers la droite.
            for (int r = 0; r < 6; r++)
            {
                int y = (r * 11 + variant * 5) % Size;
                int x0 = (r * 13 + variant * 7 + frame * 8 + (r % 2) * 4) % Size;
                int len = 4 + (r * 3 + variant) % 4;
                for (int k = 0; k < len; k++)
                {
                    p[Wrap(x0 + k), y] = k == 0 || k == len - 1 ? Color.Lerp(ripple, mid, 0.5f) : ripple;
                    p[Wrap(x0 + k + 1), Wrap(y - 1)] = dark;
                }
            }

            int sx = (frame * 8 + 5 + variant * 11) % Size, sy = (20 + variant * 9) % Size;
            if (frame % 2 == 0)
            {
                p[sx, sy] = sparkle;
                p[Wrap(sx + 1), sy] = ripple;
                p[Wrap(sx - 1), sy] = ripple;
            }

            return p;
        }

        /// <summary>Hauts-fonds : eau claire bleu-vert sur un fond de galets deviné, reflets ondulés.</summary>
        public static Color[,] Shallow(int variant)
        {
            Color water = C(0.28f, 0.60f, 0.60f), pebble = C(0.40f, 0.62f, 0.56f), pebbleDark = C(0.22f, 0.50f, 0.52f);
            Color caustic = C(0.50f, 0.78f, 0.74f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++) p[x, y] = VolumeGroundArt.Patches(x, y, 17 + variant) > 0.45f ? Color.Lerp(water, pebble, 0.4f) : water;
            }

            var random = new System.Random(300 + variant);
            for (int k = 0; k < 9; k++)
            {
                float cx = random.Next(Size), cy = random.Next(Size), rx = 2f + (float)random.NextDouble() * 2.5f;
                for (int x = -5; x <= 5; x++)
                {
                    for (int y = -4; y <= 4; y++)
                    {
                        float u = x / rx, v = y / (rx * 0.75f);
                        if (u * u + v * v > 1f) continue;
                        p[Wrap((int)cx + x), Wrap((int)cy + y)] = u * u + v * v > 0.6f && (x + y) > 0 ? pebbleDark : pebble;
                    }
                }
            }

            float a = Mathf.PI * 2f / Size;
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float w = Mathf.Sin((x + variant * 5) * a * 2f + Mathf.Sin(y * a) * 1.5f) + Mathf.Sin((y + variant * 9) * a * 2f + Mathf.Cos(x * a) * 1.5f);
                    if (Mathf.Abs(w) < 0.14f) p[x, y] = Color.Lerp(p[x, y], caustic, 0.4f);
                }
            }

            return p;
        }

        // ======================================================================
        // Rive, pré, chemin
        // ======================================================================

        /// <summary>Galets de la rive : cailloux ronds serrés de gris et de beige, éclairés, joints sombres ; 1 = gros galet, 2 = mousse.</summary>
        public static Color[,] Gravel(int variant)
        {
            Color gap = C(0.34f, 0.33f, 0.32f);
            Color[] tones = { C(0.66f, 0.65f, 0.62f), C(0.74f, 0.71f, 0.66f), C(0.58f, 0.58f, 0.58f), C(0.70f, 0.66f, 0.58f), C(0.62f, 0.62f, 0.66f) };
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++) p[x, y] = Hash(x, y, 5) < 0.3f ? Shade(gap, 1.15f) : gap;
            }

            // Galets en grille irrégulière (périodique), chacun bombé avec son ombre.
            for (int gx = 0; gx < 5; gx++)
            {
                for (int gy = 0; gy < 6; gy++)
                {
                    float cx = gx * 6.4f + (gy % 2) * 3.2f + (Hash(gx, gy, 1) - 0.5f) * 2f;
                    float cy = gy * 5.33f + (Hash(gx, gy, 2) - 0.5f) * 1.5f;
                    float rx = 2.4f + Hash(gx, gy, 3) * 1.1f, ry = 1.8f + Hash(gx, gy, 4) * 0.8f;
                    VolumeGroundArt.Ball(p, cx, cy, rx, ry, tones[(gx * 3 + gy * 2) % tones.Length]);
                }
            }

            if (variant == 1)
            {
                VolumeGroundArt.Ball(p, 15f, 15f, 6f, 4.5f, C(0.68f, 0.67f, 0.64f));
                p[13, 18] = StoneLight;
                p[17, 13] = Shade(Stone, 0.85f);
            }
            else if (variant == 2)
            {
                foreach ((int mx, int my) in new[] { (8, 22), (10, 23), (9, 21), (22, 8), (23, 10), (21, 9), (24, 9) })
                {
                    VolumeGroundArt.Ball(p, mx, my, 1.4f, 1.2f, Moss, false);
                }
            }

            return p;
        }

        /// <summary>Pré d'altitude : l'herbe en volume de l'île, plus froide ; 1 = gentianes bleues, 2 = marguerites.</summary>
        public static Color[,] Meadow(int variant)
        {
            Color[,] p = LakeArt.Meadow(VolumeGroundArt.Grass(0));
            if (variant == 1)
            {
                foreach ((int x, int y) in new[] { (7, 9), (22, 6), (15, 21), (27, 26), (4, 28) })
                {
                    VolumeGroundArt.Ball(p, x, y - 2, 0.8f, 1.6f, C(0.30f, 0.50f, 0.26f), false);    // tige
                    VolumeGroundArt.Ball(p, x, y, 1.8f, 2.2f, C(0.20f, 0.32f, 0.86f));                 // clochette
                    p[x, y + 1] = C(0.46f, 0.56f, 0.98f);
                }
            }
            else if (variant == 2)
            {
                foreach ((int x, int y) in new[] { (9, 11), (24, 20), (14, 27), (27, 5) })
                {
                    VolumeGroundArt.Flower(p, x, y, C(0.98f, 0.98f, 0.96f), C(1f, 0.80f, 0.22f));
                }
            }

            return p;
        }

        /// <summary>Terre battue du chemin : plaques brunes, petits cailloux éclairés, traces ; 1 = flaque séchée et brins.</summary>
        public static Color[,] Dirt(int variant)
        {
            Color dirt = C(0.62f, 0.48f, 0.32f), dark = C(0.52f, 0.39f, 0.25f), light = C(0.72f, 0.58f, 0.40f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 23 + variant * 2) + (Hash(x, y, 9 + variant) - 0.5f) * 0.4f;
                    p[x, y] = n < -0.4f ? dark : n > 0.45f ? light : dirt;
                }
            }

            var random = new System.Random(500 + variant);
            for (int k = 0; k < 7; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.2f + (float)random.NextDouble(), 1f, k % 2 == 0 ? StoneLight : Stone);
            }

            if (variant == 1)
            {
                for (int x = 9; x < 21; x++)
                {
                    for (int y = 12; y < 18; y++)
                    {
                        float u = (x - 15f) / 6f, v = (y - 15f) / 3f;
                        if (u * u + v * v <= 1f) p[x, y] = u * u + v * v > 0.7f ? Shade(dark, 0.9f) : Color.Lerp(dark, light, 0.25f);
                    }
                }
            }

            return p;
        }

        // ======================================================================
        // Falaise et cascade
        // ======================================================================

        /// <summary>Bord du plateau : pré en haut, lèvre de pierre moussue sur les 7 px du bas.</summary>
        public static Color[,] CliffTop()
        {
            Color[,] p = Meadow(0);
            for (int x = 0; x < Size; x++)
            {
                int lip = 6 + (Hash(x / 3, 0, 5) < 0.4f ? 2 : 0);
                for (int y = 0; y < lip; y++)
                {
                    p[x, y] = y >= lip - 2 ? (Hash(x, y, 8) < 0.5f ? Moss : Shade(Moss, 1.15f)) : y == 0 ? StoneDark : y <= 2 ? Stone : StoneLight;
                }
            }

            return p;
        }

        /// <summary>Haut de la paroi : blocs de pierre bombés en strates décalées, fissures, mousse sous la lèvre.</summary>
        public static Color[,] CliffFace(int variant) => Rock(variant, false);

        /// <summary>Bas de la paroi : blocs plus sombres, éboulis au pied.</summary>
        public static Color[,] CliffBase(int variant) => Rock(variant, true);

        private static Color[,] Rock(int variant, bool bottom)
        {
            // Blocs naturels : chaque rangée est coupée à des endroits irréguliers (périodiques sur 32 px), chaque bloc
            // a ses coins arrondis, son arête haute et gauche éclairée, son bas à l'ombre, sa teinte et ses taches.
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++) p[x, y] = StoneDark;
            }

            int[] heights = { 9, 6, 10, 7 };
            int y0 = 0;
            for (int row = 0; row < 4; row++)
            {
                int h = heights[(row + variant) % 4];
                var cuts = new System.Collections.Generic.List<int>();
                int cx = (int)(Hash(row, variant, 50) * 8f);
                while (cx < Size + cuts.Count * 0)
                {
                    cuts.Add(cx);
                    cx += 7 + (int)(Hash(cx, row + variant * 7, 51) * 8f);
                    if (cuts.Count > 6) break;
                }

                for (int b = 0; b < cuts.Count; b++)
                {
                    int left = cuts[b], right = b + 1 < cuts.Count ? cuts[b + 1] - 1 : cuts[0] + Size - 1;
                    float tone = Mathf.Lerp(0.88f, 1.08f, Hash(b + row * 5, variant, 31));
                    Color stone = Hash(b, row + variant, 33) < 0.25f ? Color.Lerp(Stone, C(0.62f, 0.58f, 0.50f), 0.5f) : Stone;
                    for (int x = left; x < right; x++)
                    {
                        int lx = x - left, bw = right - left;
                        for (int ly = 1; ly < h; ly++)
                        {
                            int y = y0 + ly;
                            if (y >= Size) break;
                            bool corner = (lx == 0 || lx == bw - 1) && (ly == 1 || ly == h - 1);
                            if (corner) continue;
                            float k = ly == h - 1 || lx == 0 ? 1.2f : ly == 1 || lx == bw - 1 ? 0.8f : ly == h - 2 ? 1.08f : 1f;
                            Color c = Shade(stone, Mathf.Round(k * tone * 10f) / 10f);
                            if (Hash(x, y, 40 + variant) < 0.07f) c = Shade(c, 0.86f);
                            if (bottom) c = Shade(c, 0.88f);
                            p[Wrap(x), y] = c;
                        }
                    }
                }

                y0 += h;
            }

            if (!bottom)
            {
                for (int x = 0; x < Size; x++)
                {
                    for (int y = Size - 4; y < Size; y++)
                    {
                        if (Hash(x / 2, y, 7 + variant) < 0.55f - (Size - 1 - y) * 0.12f) p[x, y] = Hash(x, y, 3) < 0.5f ? Moss : Shade(Moss, 0.82f);
                    }
                }
            }
            else
            {
                for (int x = 0; x < Size; x++) p[x, 0] = Shade(StoneDark, 0.8f);
                foreach (int bx in new[] { 4 + variant * 2, 15, 25 - variant })
                {
                    VolumeGroundArt.Ball(p, bx, 3f, 2.6f, 2f, StoneLight);
                    VolumeGroundArt.Ball(p, bx + 3, 2f, 1.6f, 1.3f, Stone);
                }
            }

            return p;
        }

        /// <summary>
        /// Cascade, <paramref name="row"/> 0 = pied (écume), 1 = milieu, 2 = sommet ; <paramref name="column"/> 0 à 2 ;
        /// <paramref name="frame"/> 0 à 3 : filets d'eau qui descendent de 8 px par image, rochers sur les bords.
        /// </summary>
        public static Color[,] Waterfall(int column, int row, int frame)
        {
            Color light = C(0.82f, 0.95f, 0.98f), mid = C(0.50f, 0.78f, 0.88f), dark = C(0.28f, 0.55f, 0.72f), foam = C(0.96f, 0.99f, 1f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                int gx = column * Size + x;
                for (int y = 0; y < Size; y++)
                {
                    int gy = row * Size + y;
                    float streak = Mathf.Repeat(gy + frame * 8 + (gx % 7) * 6 + Mathf.Sin(gx * 0.9f) * 3f, 24f);
                    Color c = streak < 3f ? light : streak < 11f ? mid : dark;
                    if (gx % 9 == 4 && streak < 14f) c = Color.Lerp(c, light, 0.5f); // filets plus clairs
                    if (row == 2 && y > Size - 6) c = Color.Lerp(c, mid, 0.5f);
                    p[x, y] = c;
                }
            }

            // Bords rocheux.
            bool left = column == 0, right = column == 2;
            if (left || right)
            {
                for (int y = 0; y < Size; y++)
                {
                    int edge = 4 + (int)(Mathf.Sin((row * Size + y) * 0.4f) * 1.5f);
                    for (int k = 0; k < edge; k++)
                    {
                        int x = left ? k : Size - 1 - k;
                        p[x, y] = k == edge - 1 ? StoneDark : k < 2 ? Stone : StoneLight;
                    }
                }
            }

            if (row == 0)
            {
                // Écume au pied : bulles rondes qui changent à chaque image.
                for (int k = 0; k < 14; k++)
                {
                    float fx = Hash(k, frame, 77 + column) * Size, fy = Hash(k, frame, 88 + column) * 12f;
                    VolumeGroundArt.Ball(p, fx, fy, 2.4f - fy * 0.1f, 1.8f, k % 3 == 0 ? light : foam, false);
                }
            }

            return p;
        }

        // ======================================================================
        // Arbres (64×80, pied au centre de la case)
        // ======================================================================

        public const int TreeWidth = 64;
        public const int TreeHeight = 80;
        public static readonly Vector2 TreePivot = new Vector2(0.5f, 10f / TreeHeight);

        /// <summary>Sapin : ombre au sol, tronc court, cinq étages de branches tombantes éclairées à gauche, pointe fine.</summary>
        public static Color[,] Pine()
        {
            var cv = new VolumeCanvas(TreeWidth, TreeHeight);
            cv.Piece(Capsule(32f, 72f, 32f, 58f, 3f), C(0.40f, 0.26f, 0.16f), 2f, (x, y, c) => y % 4 == 0 ? Darker(c, 0.8f) : c);
            Color needle = C(0.16f, 0.42f, 0.28f);
            for (int tier = 0; tier < 5; tier++)
            {
                float top = 4f + tier * 11f, bottom = top + 18f, half = 9f + tier * 4.2f;
                float t = top, b = bottom, hw = half;
                cv.Piece((x, y) =>
                {
                    if (y < t || y > b) return false;
                    float k = (y - t) / (b - t);
                    float w = hw * k;
                    float droop = Mathf.Abs(x - 32f) / hw;
                    return Mathf.Abs(x - 32f) <= w && y <= b - droop * droop * 3f + Mathf.Sin(x * 0.9f) * 1.2f;
                }, Darker(needle, 0.9f + tier * 0.04f), 4f,
                    (x, y, c) => (x * 3 + y * 5) % 11 == 0 ? Darker(c, 1.18f) : (x + y * 2) % 13 == 0 ? Darker(c, 0.82f) : c, 0.7f);
            }

            return Glaze(cv.Finish(C(0.06f, 0.16f, 0.12f), 0.4f), Ellipse(34f, 72f, 15f, 4.5f), C(0.02f, 0.06f, 0.04f, 0.3f));
        }

        /// <summary>Feuillu : 0 = hêtre (tronc gris lisse, couronne ronde et dense), 1 = bouleau (tronc blanc tacheté, feuillage léger).</summary>
        public static Color[,] Broadleaf(int variant)
        {
            var cv = new VolumeCanvas(TreeWidth, TreeHeight);
            bool birch = variant == 1;
            Color bark = birch ? C(0.92f, 0.90f, 0.86f) : C(0.52f, 0.50f, 0.48f);
            cv.Piece(Union(Capsule(32f, 72f, birch ? 33f : 32f, 34f, birch ? 2.6f : 3.6f), Capsule(32f, 48f, birch ? 40f : 42f, 36f, 1.6f)), bark, 2f,
                (x, y, c) => birch && (y * 3 + x) % 7 == 0 ? C(0.16f, 0.14f, 0.14f) : c);
            Color leaf = birch ? C(0.50f, 0.70f, 0.28f) : C(0.28f, 0.54f, 0.24f);
            var blobs = birch
                ? new[] { Ellipse(32f, 26f, 13f, 14f), Ellipse(22f, 34f, 9f, 8f), Ellipse(42f, 32f, 9f, 9f), Ellipse(30f, 12f, 8f, 7f) }
                : new[] { Ellipse(32f, 28f, 22f, 18f), Ellipse(16f, 36f, 11f, 9f), Ellipse(48f, 36f, 11f, 9f), Ellipse(32f, 12f, 14f, 9f), Ellipse(22f, 18f, 10f, 8f), Ellipse(43f, 19f, 10f, 8f) };
            cv.Piece(Union(blobs), leaf, birch ? 6f : 9f, (x, y, c) =>
            {
                float n = Hash(x / 3, y / 3, variant + 60);
                return n < 0.16f ? Darker(c, 0.80f) : n > 0.86f ? Darker(c, 1.18f) : c;
            });
            return Glaze(cv.Finish(C(0.08f, 0.16f, 0.08f), 0.45f), Ellipse(34f, 72f, birch ? 12f : 18f, 4.5f), C(0.02f, 0.06f, 0.04f, 0.3f));
        }

        // ======================================================================
        // Petite végétation
        // ======================================================================

        /// <summary>Roseaux 32×48 (pied dans l'eau) : tiges fines qui ondulent, feuilles en lame, massettes brunes.</summary>
        public static Color[,] Reeds(int variant)
        {
            var cv = new VolumeCanvas(32, 48);
            Color stem = C(0.42f, 0.60f, 0.28f);
            for (int k = 0; k < 7; k++)
            {
                float x0 = 6f + k * 3.4f + (k + variant) % 2;
                float top = 6f + ((k * 7 + variant * 3) % 5) * 3f;
                float lean = ((k + variant) % 3 - 1) * 3f;
                cv.Piece(Union(Capsule(x0, 42f, x0 + lean * 0.5f, (42f + top) / 2f, 0.9f), Capsule(x0 + lean * 0.5f, (42f + top) / 2f, x0 + lean, top, 0.7f)),
                    k % 2 == 0 ? stem : Darker(stem, 0.85f), 1f);
                if ((k + variant) % 3 == 0)
                {
                    cv.Piece(Capsule(x0 + lean * 0.9f, top + 1f, x0 + lean * 0.85f, top + 7f, 1.8f), C(0.46f, 0.28f, 0.16f), 2f); // massette
                }
            }

            cv.Piece(Union(Capsule(10f, 42f, 3f, 28f, 1.2f), Capsule(22f, 42f, 29f, 30f, 1.2f)), C(0.50f, 0.68f, 0.32f), 1f);   // feuilles en lame
            return Glaze(cv.Finish(C(0.12f, 0.20f, 0.08f), 0.45f), (x, y) => Ellipse(16f, 43f, 12f, 3f)(x, y) && !Ellipse(16f, 43f, 10f, 2f)(x, y), C(0.80f, 0.94f, 0.96f, 0.55f)); // rond dans l'eau
        }

        /// <summary>Nénuphars 32×32 : feuilles rondes fendues, nervures ; 1 = fleur blanche, 2 = fleur rose.</summary>
        public static Color[,] Lily(int variant)
        {
            var cv = new VolumeCanvas(32, 32);
            Color pad = C(0.30f, 0.56f, 0.26f);
            (float x, float y, float r)[] pads = variant == 0 ? new[] { (13f, 14f, 10f), (25f, 24f, 5.5f) } : new[] { (15f, 16f, 9f), (6f, 25f, 4f), (26f, 8f, 4f) };
            foreach ((float px, float py, float r) in pads)
            {
                float a0 = Hash((int)px, (int)py, 5) * Mathf.PI * 2f;
                cv.Piece((x, y) =>
                {
                    float dx = x - px, dy = y - py;
                    if (dx * dx + dy * dy > r * r) return false;
                    float a = Mathf.DeltaAngle(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, a0 * Mathf.Rad2Deg);
                    return Mathf.Abs(a) > 14f;
                }, pad, 1.5f, (x, y, c) =>
                {
                    float a = Mathf.Atan2(y - py, x - px) * 4f;
                    return Mathf.Abs(Mathf.Sin(a)) < 0.12f ? Darker(c, 1.15f) : c;
                }, 0.8f);
            }

            if (variant > 0)
            {
                Color petal = variant == 1 ? C(0.98f, 0.97f, 0.94f) : C(0.98f, 0.66f, 0.78f);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI / 4f;
                    cv.Piece(Ellipse(15f + Mathf.Cos(a) * 3f, 15f + Mathf.Sin(a) * 3f, 2.4f, 2.4f), petal, 2f);
                }

                cv.Piece(Ellipse(15f, 15f, 2f, 2f), C(1f, 0.82f, 0.30f), 1.5f);
            }

            return cv.Finish(C(0.10f, 0.22f, 0.10f), 0.4f);
        }

        /// <summary>Herbes hautes 32×32 (pied à 2 px du bas) : touffe de longs brins qui se croisent, épis clairs.</summary>
        public static Color[,] TallGrass(int variant)
        {
            var cv = new VolumeCanvas(32, 32);
            Color blade = LakeArt.Meadow(C(0.40f, 0.68f, 0.30f));
            for (int k = 0; k < 9; k++)
            {
                float x0 = 9f + k * 1.8f;
                float tipX = x0 + (k - 4) * 2.2f + (variant == 1 ? 2f : 0f);
                float tipY = 4f + ((k * 5 + variant) % 4) * 3f;
                cv.Piece(Union(Capsule(x0, 30f, (x0 + tipX) / 2f, (30f + tipY) / 2f + 2f, 0.9f), Capsule((x0 + tipX) / 2f, (30f + tipY) / 2f + 2f, tipX, tipY, 0.6f)),
                    k % 3 == 0 ? Darker(blade, 0.82f) : blade, 1f);
                if (k % 3 == 1) cv.Piece(Ellipse(tipX, tipY + 1f, 1f, 2.2f), C(0.86f, 0.80f, 0.52f), 1f);
            }

            return cv.Finish(C(0.10f, 0.20f, 0.08f), 0.4f);
        }

        /// <summary>Touffe de fleurs 32×32 (pied à 2 px du bas) : 0 = gentianes, 1 = marguerites, 2 = boutons d'or.</summary>
        public static Color[,] FlowerClump(int variant)
        {
            var cv = new VolumeCanvas(32, 32);
            Color leaf = LakeArt.Meadow(C(0.36f, 0.64f, 0.30f));
            cv.Piece(Union(Ellipse(16f, 27f, 10f, 3.5f), Ellipse(10f, 25f, 5f, 3f), Ellipse(22f, 25f, 5f, 3f)), leaf, 2.5f);
            (float x, float y)[] heads = { (9f, 14f), (16f, 9f), (23f, 15f), (13f, 20f), (20f, 21f) };
            foreach ((float hx, float hy) in heads) cv.Piece(Capsule(16f + (hx - 16f) * 0.4f, 27f, hx, hy, 0.6f), Darker(leaf, 0.85f), 0.5f);
            foreach ((float hx, float hy) in heads)
            {
                if (variant == 0)
                {
                    cv.Piece(Union(Ellipse(hx, hy, 2.4f, 3f), Box(hx - 2.4f, hy - 3.5f, hx + 2.4f, hy)), C(0.20f, 0.32f, 0.86f), 2f);
                }
                else
                {
                    Color petal = variant == 1 ? C(0.98f, 0.98f, 0.96f) : C(1f, 0.86f, 0.18f);
                    int count = variant == 1 ? 8 : 5;
                    for (int i = 0; i < count; i++)
                    {
                        float a = i * Mathf.PI * 2f / count;
                        cv.Piece(Ellipse(hx + Mathf.Cos(a) * 2f, hy + Mathf.Sin(a) * 2f, 1.6f, 1.6f), petal, 1.5f);
                    }

                    cv.Piece(Ellipse(hx, hy, 1.2f, 1.2f), variant == 1 ? C(1f, 0.80f, 0.22f) : C(0.86f, 0.58f, 0.10f), 1f);
                }
            }

            return cv.Finish(C(0.10f, 0.18f, 0.10f), 0.4f);
        }

        // ======================================================================
        // Passerelle
        // ======================================================================

        /// <summary>
        /// Passerelle de planches sur le torrent, <paramref name="cells"/> cases de long et <paramref name="rows"/> de large :
        /// planches en travers, longerons, garde-corps sur poteaux, ombre sur l'eau. Largeur cells×32, hauteur rows×32 + 8.
        /// </summary>
        public static Color[,] Bridge(int cells, int rows)
        {
            int w = cells * Size, h = rows * Size + 8;
            var cv = new VolumeCanvas(w, h);
            Color wood = C(0.56f, 0.36f, 0.20f), dark = C(0.36f, 0.22f, 0.12f), light = C(0.70f, 0.48f, 0.28f);
            cv.Piece(Box(-1, 6, w + 1, h - 6), wood, 2f, (x, y, c) =>
            {
                int plank = x / 6;
                if (x % 6 == 5) return dark;
                Color k = plank % 3 == 0 ? light : plank % 3 == 1 ? c : Darker(c, 0.92f);
                return k;
            }, 0.6f);
            foreach (float ry in new[] { 4f, h - 7f })
            {
                cv.Piece(Box(-1, ry - 1.5f, w + 1, ry + 1.5f), light, 2f);
                for (int px = 6; px < w; px += 24) cv.Piece(Ellipse(px, ry, 2.6f, 2.6f), dark, 2f);
            }

            return Glaze(cv.Finish(C(0.18f, 0.10f, 0.06f), 0.4f), Box(-1, h - 5, w + 1, h + 1), C(0.04f, 0.12f, 0.18f, 0.35f));
        }
    }
}
