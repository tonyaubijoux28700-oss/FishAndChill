using UnityEditor;
using FishAndChill.UI;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Onglet « Outils » de l'inventaire, dans le style en volume : le mur à outils (planches de bois de bateau, crochets
    /// forgés), l'épuisette de Chiyo et la pelle du cartographe en grand, et la silhouette peinte de chaque outil sur le
    /// mur (visible tant que l'outil n'est pas reçu). y compté depuis le haut.
    /// </summary>
    public static class ToolRackArt
    {
        public const int BoardWidth = 256;
        public const int BoardHeight = 140;
        public const int ToolWidth = 64;
        public const int ToolHeight = 128;

        /// <summary>Centre de chaque emplacement sur le mur (pixels depuis le haut à gauche), crochet en haut.</summary>
        public static readonly Vector2[] Slots = { new Vector2(36f, 73f), new Vector2(86f, 73f), new Vector2(131f, 73f), new Vector2(174f, 73f), new Vector2(220f, 73f) };

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.14f, 0.09f, 0.06f);
        private static readonly Color Iron = C(0.34f, 0.34f, 0.36f);
        private static readonly Color Bamboo = C(0.78f, 0.64f, 0.38f);
        private static readonly Color Wood = C(0.58f, 0.38f, 0.22f);

        private static float Hash(int x, int y, int seed)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2246822519);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        /// <summary>
        /// Le mur : planches verticales de bois délavé (joints, nœuds, clous), cadre de bois sombre, et un crochet forgé
        /// au-dessus de chaque emplacement.
        /// </summary>
        public static Color[,] Board()
        {
            var cv = new VolumeCanvas(BoardWidth, BoardHeight);
            Color plank = C(0.62f, 0.46f, 0.30f);
            cv.Piece(Box(-1, -1, BoardWidth + 1, BoardHeight + 1), plank, 0.6f, (x, y, c) =>
            {
                int board = x / 19;
                Color b = Darker(c, 0.9f + Hash(board, 0, 4) * 0.2f);
                int lx = x % 19;
                if (lx == 0) return Darker(b, 0.55f);
                if (lx == 1) return Darker(b, 1.12f);
                // Veinage qui ondule, quelques nœuds, clous en haut et en bas de chaque planche.
                // Veinage : longues fibres verticales qui ondulent doucement.
                float fiber = lx + Mathf.Sin(y * 0.06f + board * 1.7f) * 1.6f;
                if (Mathf.Abs(Mathf.Repeat(fiber + Hash(board, 3, 9) * 5f, 5.3f) - 2.6f) < 0.35f && Hash(x, y / 6, 5) > 0.25f) b = Darker(b, 0.9f);
                Vector2 knot = new Vector2(board * 19 + 5 + Hash(board, 1, 7) * 9f, 20f + Hash(board, 2, 7) * 110f);
                float dk = Vector2.Distance(new Vector2(x, y), knot);
                if (dk < 2.2f) return Darker(b, 0.62f);
                if (dk < 3.4f) return Darker(b, 0.8f);
                if ((y == 9 || y == BoardHeight - 10) && (lx == 5 || lx == 14)) return C(0.30f, 0.30f, 0.32f);
                return b;
            });

            // Cadre.
            Color frame = C(0.36f, 0.22f, 0.12f);
            cv.Piece(Union(Box(-1, -1, BoardWidth + 1, 6), Box(-1, BoardHeight - 6, BoardWidth + 1, BoardHeight + 1)), frame, 2f);
            cv.Piece(Union(Box(-1, -1, 6, BoardHeight + 1), Box(BoardWidth - 6, -1, BoardWidth + 1, BoardHeight + 1)), frame, 2f);

            // Crochets forgés : une platine vissée et un crochet en J.
            foreach (Vector2 s in Slots)
            {
                float hx = s.x, hy = s.y - ToolHeight * 0.5f + 4f;
                cv.Piece(Box(hx - 4f, hy - 6f, hx + 4f, hy + 1f), Iron, 1.5f, (x, y, c) => (x == (int)hx - 2 || x == (int)hx + 1) && y == (int)hy - 3 ? Darker(c, 0.6f) : c);
                cv.Piece(Capsule(hx, hy, hx, hy + 5f, 1.2f), Iron, 1.2f);
                cv.Piece((x, y) => Ring(hx - 2f, hy + 5f, 2.6f, 2.6f, 1.3f)(x, y) && y > hy + 5f, Iron, 1.2f);
            }

            return cv.Finish(Ink, 0.4f);
        }

        /// <summary>
        /// La silhouette peinte d'un outil sur le mur (comme dans un atelier) : sa forme élargie d'un pixel, en peinture
        /// crème un peu passée ; le grain du bois passe au travers.
        /// </summary>
        public static Color[,] Outline(Color[,] tool)
        {
            int w = tool.GetLength(0), h = tool.GetLength(1);
            var p = new Color[w, h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    bool on = false;
                    for (int dx = -1; dx <= 1 && !on; dx++)
                    for (int dy = -1; dy <= 1 && !on; dy++)
                    {
                        int sx = x + dx, sy = y + dy;
                        on = sx >= 0 && sy >= 0 && sx < w && sy < h && tool[sx, sy].a > 0.3f;
                    }

                    if (on) p[x, y] = Hash(x, y, 11) > 0.9f ? C(0.86f, 0.80f, 0.66f, 0.55f) : C(0.94f, 0.90f, 0.78f, 0.78f);
                }
            }

            return p;
        }

        /// <summary>
        /// L'épuisette de Chiyo pendue au mur : cerceau de métal sombre vu de face en haut, poche de filet à larges mailles
        /// qui pend sous le cerceau, à côté du long manche de bambou à nœuds, lanière de cuir au bout.
        /// <paramref name="mesh"/> faux : sans le filet (pour la silhouette peinte).
        /// </summary>
        public static Color[,] Net(bool mesh = true)
        {
            var cv = new VolumeCanvas(ToolWidth, ToolHeight);
            float cx = 34f, cy = 24f, r = 19f;
            Color metal = C(0.28f, 0.33f, 0.31f);

            // Manche de bambou, de la fourche jusqu'en bas ; nœuds réguliers.
            cv.Piece(Capsule(cx, cy + r + 4f, cx, ToolHeight - 6f, 2.6f), Bamboo, 1.6f, (x, y, c) => y % 14 == 0 ? Darker(c, 0.66f) : y % 14 == 1 ? Darker(c, 1.1f) : c);
            cv.Piece(Ring(cx + 3f, ToolHeight - 6f, 3.5f, 4.5f, 1.2f), C(0.42f, 0.24f, 0.12f), 1f);
            cv.Piece(Capsule(cx - r * 0.55f, cy + r * 0.8f, cx, cy + r + 5f, 1.2f), metal, 1f);
            cv.Piece(Capsule(cx + r * 0.55f, cy + r * 0.8f, cx, cy + r + 5f, 1.2f), metal, 1f);
            cv.Piece(Box(cx - 3.2f, cy + r + 3f, cx + 3.2f, cy + r + 8f), metal, 1.5f);
            cv.Piece(Ring(cx, cy, r, r, 2f), metal, 1.2f);
            Color[,] p = cv.Finish(C(0.10f, 0.12f, 0.11f), 0.5f);
            if (!mesh) return p;

            // La poche : elle part de tout le bas du cerceau et pend vers la gauche du manche, en goutte, jusqu'à mi-hauteur.
            // Dans le cerceau on voit le fond de la poche (mailles plus sombres derrière, plus claires devant).
            Color thread = C(0.93f, 0.91f, 0.82f);
            Vector2 tip = new Vector2(cx - 15f, cy + r + 52f);
            bool InPocket(float px, float py)
            {
                if (py < cy) return false;
                float t = Mathf.Clamp01((py - cy) / (tip.y - cy));
                float center = Mathf.Lerp(cx, tip.x, t * t);
                float half = r * Mathf.Sqrt(Mathf.Max(0f, 1f - t)) * (1f - t * 0.25f);
                return Mathf.Abs(px - center) < half;
            }

            for (int x = 0; x < ToolWidth; x++)
            {
                for (int yTop = 0; yTop < ToolHeight; yTop++)
                {
                    float px = x + 0.5f, py = yTop + 0.5f;
                    int yb = ToolHeight - 1 - yTop;
                    bool inHoop = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy)) < r - 1.8f;
                    bool inPocket = !inHoop && InPocket(px, py);
                    if (!inHoop && !inPocket) continue;
                    if (inPocket && p[x, yb].a > 0.5f) continue;   // le manche et la fourche passent devant la poche
                    // Mailles en losange qui se resserrent vers le fond de la poche.
                    float t = inPocket ? Mathf.Clamp01((py - cy - r) / (tip.y - cy - r)) : 0f;
                    var q = new Vector2(px - cx, py - cy) * (1f + t * 0.7f);
                    int u = Mathf.FloorToInt(q.x + q.y + 400f), w = Mathf.FloorToInt(q.x - q.y + 400f);
                    bool a = u % 7 == 0, b = w % 7 == 0;
                    // Le bord de la poche : un fil plus marqué.
                    bool edge = inPocket && !InPocket(px - 1.5f, py) | !InPocket(px + 1.5f, py) | !InPocket(px, py + 1.5f);
                    if (edge) { p[x, yb] = Darker(thread, 0.7f); continue; }
                    if (!a && !b)
                    {
                        if (inPocket) p[x, yb] = new Color(0.10f, 0.08f, 0.06f, 0.10f + t * 0.2f);   // l'ombre du fond de la poche
                        continue;
                    }

                    Color c = Darker(thread, inHoop ? 1f : 0.86f - t * 0.15f);
                    if (a && b) c = Darker(c, 1.12f);   // les nœuds
                    c.a = inHoop ? 0.9f : 0.95f;
                    p[x, yb] = c;
                }
            }

            return p;
        }

        /// <summary>
        /// La pelle du cartographe pendue au mur : poignée en T, long manche de bois patiné, douille de fer rivetée, lame
        /// usée et piquée de rouille, un reste de terre sèche au bout.
        /// </summary>
        public static Color[,] Shovel()
        {
            var cv = new VolumeCanvas(ToolWidth, ToolHeight);
            float cx = 32f;
            // Poignée en T.
            cv.Piece(Capsule(cx - 11f, 8f, cx + 11f, 8f, 3f), Wood, 1.8f, (x, y, c) => Hash(x, y, 3) > 0.9f ? Darker(c, 0.85f) : c);
            cv.Piece(Box(cx - 3f, 9f, cx + 3f, 16f), Iron, 1.5f);
            // Manche, patiné là où on le tient.
            cv.Piece(Capsule(cx, 12f, cx, 82f, 2.8f), Wood, 1.6f, (x, y, c) =>
            {
                Color k = Mathf.Repeat(y * 0.31f + x * 0.9f, 4f) < 0.7f ? Darker(c, 0.86f) : c;
                return y > 46f && y < 58f ? Darker(k, 0.85f) : k;
            });
            // Douille rivetée.
            cv.Piece(Union(Box(cx - 4.2f, 78f, cx + 4.2f, 92f), Poly(new Vector2(cx - 4.2f, 91f), new Vector2(cx + 4.2f, 91f), new Vector2(cx + 9f, 97f), new Vector2(cx - 9f, 97f))),
                Iron, 1.6f, (x, y, c) => (y == 82 || y == 88) && (x == (int)cx - 2 || x == (int)cx + 1) ? Darker(c, 1.3f) : c);
            // Lame : épaules droites, bords bombés, pointe arrondie ; rouille et terre au bout.
            cv.Piece((x, y) =>
            {
                if (y < 95f || y > 124f) return false;
                float t = (y - 95f) / 29f;
                float half = 15f - Mathf.Pow(t, 3f) * 13f;
                return Mathf.Abs(x - cx) < half;
            }, C(0.58f, 0.60f, 0.62f), 3f, (x, y, c) =>
            {
                if (y > 116f && Hash(x, y, 6) > 0.45f) return C(0.40f, 0.28f, 0.18f);   // terre sèche
                if (Hash(x / 2, y / 2, 2) > 0.86f) return C(0.56f, 0.34f, 0.20f);       // rouille
                if (Mathf.Abs(x - cx) < 1.2f && y < 112f) return Darker(c, 0.82f);      // nervure
                return c;
            });
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>
        /// Le marteau de géologue de Marco, pendu par la tête : tout d'une pièce en acier, long pic effilé d'un côté, face
        /// carrée de l'autre, poignée de caoutchouc bleu à petits creux (d'après photo, sans marque).
        /// </summary>
        public static Color[,] Hammer()
        {
            var cv = new VolumeCanvas(ToolWidth, ToolHeight);
            float cx = 34f;
            Color steel = C(0.56f, 0.57f, 0.59f), grip = C(0.13f, 0.36f, 0.66f);
            Color Worn(int x, int y, Color c) => Hash(x, y, 4) > 0.9f ? Darker(c, 0.82f) : Hash(x, y, 6) > 0.95f ? Darker(c, 1.15f) : c;
            // Tige d'acier, d'une seule pièce avec la tête : évasée en haut, pincée, puis plus large vers la poignée.
            cv.Piece(Poly(new Vector2(cx - 9f, 12f), new Vector2(cx + 8f, 12f), new Vector2(cx + 4f, 20f), new Vector2(cx + 3f, 34f), new Vector2(cx + 4.5f, 54f),
                new Vector2(cx - 4.5f, 54f), new Vector2(cx - 3f, 34f), new Vector2(cx - 4f, 20f)), steel, 2f, Worn);
            // Tête : long pic effilé à gauche, qui plonge un peu ; marteau carré à droite.
            cv.Piece(Union(
                    Poly(new Vector2(3f, 16f), new Vector2(14f, 10.5f), new Vector2(cx - 6f, 6f), new Vector2(cx + 8f, 6f), new Vector2(cx + 16f, 8f), new Vector2(cx + 16f, 14f),
                        new Vector2(cx + 6f, 16f), new Vector2(cx, 18f), new Vector2(cx - 8f, 16f), new Vector2(15f, 15.5f)),
                    Box(cx + 15f, 5f, cx + 25f, 17f)),
                steel, 2.6f, (x, y, c) => x > cx + 22f ? Darker(c, 1.15f) : x == (int)cx + 15 ? Darker(c, 0.72f) : Worn(x, y, c));
            // Poignée de caoutchouc bleu : rangées de petits creux, évasée au bout, trou pour la pendre.
            cv.Piece(Poly(new Vector2(cx - 5.5f, 52f), new Vector2(cx + 5.5f, 52f), new Vector2(cx + 6f, 60f), new Vector2(cx + 5f, 82f), new Vector2(cx + 7.5f, 108f), new Vector2(cx + 5f, 111f),
                new Vector2(cx - 5f, 111f), new Vector2(cx - 7.5f, 108f), new Vector2(cx - 5f, 82f), new Vector2(cx - 6f, 60f)), grip, 3f, (x, y, c) =>
            {
                if (y > 55 && y < 92 && y % 5 < 2 && Mathf.Repeat(x - cx + (y / 5 % 2) * 2f, 4f) < 2f) return Darker(c, 0.66f);
                return y == 54 || y == 94 ? Darker(c, 0.75f) : c;
            });
            cv.Piece(Ellipse(cx, 105f, 1.6f, 1.6f), C(0.06f, 0.08f, 0.14f), 0.5f);
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>
        /// Le pinceau de fouille pendu par sa cordelette : manche de bois laqué rouge, virole de laiton, large touffe de
        /// soies claires, un peu de poussière de roche au bout.
        /// </summary>
        public static Color[,] Brush()
        {
            var cv = new VolumeCanvas(ToolWidth, ToolHeight);
            float cx = 32f;
            // Cordelette accrochée au crochet.
            cv.Piece(Ring(cx - 1f, 12f, 3.5f, 6f, 1.1f), C(0.70f, 0.56f, 0.36f), 1f);
            // Manche.
            cv.Piece(Union(Capsule(cx, 18f, cx, 62f, 2.8f), Ellipse(cx, 20f, 3.6f, 4f)), C(0.66f, 0.18f, 0.14f), 1.8f);
            // Virole de laiton.
            cv.Piece(Poly(new Vector2(cx - 3.4f, 60f), new Vector2(cx + 3.4f, 60f), new Vector2(cx + 6f, 74f), new Vector2(cx - 6f, 74f)), C(0.86f, 0.66f, 0.30f), 2f,
                (x, y, c) => y == 66 ? Darker(c, 0.7f) : c);
            // Soies, qui s'évasent.
            cv.Piece((x, y) => y > 73f && y < 98f && Mathf.Abs(x - cx) < 6f + (y - 73f) * 0.16f - Mathf.Max(0f, y - 95f) * 0.6f,
                C(0.90f, 0.82f, 0.62f), 1.2f, (x, y, c) =>
                {
                    Color k = x % 2 == 0 ? Darker(c, 0.86f) : c;
                    return y > 91 && Hash(x, y, 8) > 0.5f ? C(0.62f, 0.56f, 0.48f) : k;   // poussière de roche
                });
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Enregistre le mur, les outils et leurs silhouettes (1 pixel = 4 unités, comme la charte) et les branche sur le sac.</summary>
        public static void Wire(SerializedObject hud)
        {
            const string folder = "Assets/_Project/Art/UI/Outils";
            PixelArt.EnsureFolder(folder);
            Sprite Save(string file, Color[,] pixels) =>
                PixelArt.Save($"{folder}/{file}.png", pixels, UiSkinArt.PixelsPerUnit, new Vector2(0.5f, 0.5f), Vector4.zero, FilterMode.Point);

            (string file, Color[,] picture, Color[,] shape)[] tools =
            {
                ("Epuisette", Net(), Net(false)),
                ("Pelle", Shovel(), null),
                ("Marteau", Hammer(), null),
                ("Pinceau", Brush(), null),
                ("Lanterne", FireflyLanternArt.Hanging(), null),
            };
            hud.FindProperty("_toolBoard").objectReferenceValue = Save("Mur", Board());
            SerializedProperty pictures = hud.FindProperty("_toolPictures");
            SerializedProperty shapes = hud.FindProperty("_toolShapes");
            SerializedProperty slots = hud.FindProperty("_toolSlots");
            pictures.arraySize = tools.Length;
            shapes.arraySize = tools.Length;
            slots.arraySize = tools.Length;
            for (int i = 0; i < tools.Length; i++)
            {
                pictures.GetArrayElementAtIndex(i).objectReferenceValue = Save(tools[i].file, tools[i].picture);
                shapes.GetArrayElementAtIndex(i).objectReferenceValue = Save($"{tools[i].file}_Silhouette", Outline(tools[i].shape ?? tools[i].picture));
                slots.GetArrayElementAtIndex(i).vector2Value = Slots[i];
            }
        }
    }
}
