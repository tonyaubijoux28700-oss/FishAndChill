using FishAndChill.Player;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Intérieur de la boutique de vêtements « Le Fil à l'eau » en volume (11×8 cases, 32 px par case, y depuis le haut), calé sur les
    /// obstacles de <see cref="World.ClothesShopBuilding"/> : portant, étagères à chapeaux et à tissus, miroir, cabine d'essayage,
    /// mannequins, table à couture ; calque animé (rideau, machine à coudre), comptoir et couturière.
    /// </summary>
    public static class ClothesShopArt
    {
        public const int InteriorWidth = 352;
        public const int InteriorHeight = 256;
        private const int WallBottom = 96;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Plum = C(0.44f, 0.26f, 0.50f);
        private static readonly Color Rose = C(0.94f, 0.46f, 0.60f);
        private static readonly Color Teal = C(0.30f, 0.72f, 0.70f);
        private static readonly Color Honey = C(1f, 0.82f, 0.32f);
        private static readonly Color White = C(0.98f, 0.96f, 0.93f);
        private static readonly Color Wood = C(0.66f, 0.45f, 0.27f);
        private static readonly Color WoodDark = C(0.36f, 0.23f, 0.18f);
        private static readonly Color Brass = C(0.92f, 0.74f, 0.34f);
        private static readonly Color Steel = C(0.80f, 0.82f, 0.88f);
        private static readonly Color Ink = C(0.15f, 0.14f, 0.18f);
        private static readonly Color Skinny = C(0.92f, 0.80f, 0.64f);
        private static readonly Color[] Cloths = { Rose, Teal, Honey, C(0.44f, 0.56f, 0.90f), C(0.86f, 0.28f, 0.26f), C(0.56f, 0.76f, 0.44f), C(0.68f, 0.48f, 0.86f), White };

        public static Color[,] Interior()
        {
            var cv = new VolumeCanvas(InteriorWidth, InteriorHeight);

            // Papier peint lavande à rayures et petits boutons, lambris blanc.
            RoomKit.BackWall(cv, InteriorWidth, WallBottom, C(0.84f, 0.76f, 0.92f), (x, y, c) =>
            {
                if (y > 66) return x % 14 == 0 ? C(0.74f, 0.70f, 0.78f) : x % 14 == 1 ? Color.white : C(0.93f, 0.91f, 0.94f);
                if (y > 61) return y == 62 ? White : C(0.62f, 0.44f, 0.68f);
                int cx = x % 28 - 14, cy = (y + x / 28 % 2 * 14) % 28 - 14, d = cx * cx + cy * cy;
                if (d <= 9) return d <= 1 ? c : C(0.94f, 0.62f, 0.74f);
                return x / 14 % 2 == 0 ? c : Darker(c, 0.96f);
            }, Plum);

            RoomKit.Floor(cv, InteriorWidth, InteriorHeight, WallBottom, C(0.84f, 0.66f, 0.46f), RoomKit.Planks(WallBottom, C(0.94f, 0.78f, 0.56f)), 0f, 0f,
                new RoomKit.Light(176f, 176f, 92f, C(1f, 0.90f, 0.68f), 0.2f),
                new RoomKit.Light(56f, 160f, 60f, C(1f, 0.88f, 0.66f), 0.14f),
                new RoomKit.Light(298f, 196f, 58f, C(1f, 0.86f, 0.60f), 0.2f));

            Color edge = C(0.34f, 0.24f, 0.36f);
            cv.Piece(Union(Box(-1, -1, 7, InteriorHeight + 1), Box(InteriorWidth - 7, -1, InteriorWidth + 1, InteriorHeight + 1)), edge, 2f,
                (x, y, c) => x == 6 || x == InteriorWidth - 7 ? Darker(c, 1.4f) : c);
            cv.Piece(Box(-1, InteriorHeight - 5, InteriorWidth + 1, InteriorHeight + 1), edge, 2f, (x, y, c) => y == InteriorHeight - 4 ? Darker(c, 1.4f) : c);
            cv.Piece(Box(158, InteriorHeight - 13, 194, InteriorHeight - 4), Rose, 2.5f, (x, y, c) => x % 6 < 2 ? White : c);

            Fabrics(cv);
            HatShelf(cv);
            Rack(cv);
            Mirror(cv, 247f);
            Cabin(cv);
            RoomKit.Bunting(cv, 108f, 244f, 5f, 7f, new[] { Rose, White, Teal, Honey });

            // Grand tapis rond en forme de bouton, sous les pieds du client.
            RoomKit.Rug(cv, 176f, 200f, 58f, 25f, Rose, White);
            foreach ((float bx, float by) in new[] { (166f, 196f), (186f, 196f), (166f, 204f), (186f, 204f) }) cv.Piece(Ellipse(bx, by, 4f, 2.4f), Plum, 1f);

            // Mannequins habillés, à gauche ; table à couture, à droite.
            Mannequin(cv, 34f, 200f, C(0.42f, 0.54f, 0.66f), 0);
            Mannequin(cv, 74f, 200f, C(0.68f, 0.14f, 0.18f), 1);
            SewingTable(cv);

            // Plante, carton à chapeaux et rouleaux posés dans un panier.
            RoomKit.PottedPlant(cv, 28f, 240f, 16f, Teal, 3);
            cv.Piece(Box(64, 222, 94, 240), Honey, 4f, (x, y, c) => x % 8 < 2 ? White : c);
            cv.Piece(Box(61, 217, 97, 224), Rose, 3f);
            cv.Piece(Union(Ellipse(75f, 215f, 5f, 2.6f), Ellipse(84f, 215f, 5f, 2.6f)), White, 2f);
            foreach ((float rx, Color color) in new[] { (318f, Teal), (326f, Rose), (333f, Honey) }) cv.Piece(Capsule(rx, 212f, rx + (rx - 326f) * 0.5f, 240f, 3.4f), color, 3f, (x, y, c) => (x + y) % 6 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece((x, y) => y > 228 && y < 246 && Mathf.Abs(x - 326f) < 15f - (y - 228f) * 0.15f, Wood, 3f, (x, y, c) => (x + y * 2) % 6 < 2 ? Darker(c, 0.8f) : c);

            // Une pelote de laine oubliée par terre.
            cv.Piece(Ellipse(152f, 229f, 5.6f, 5.4f), Rose, 4f, (x, y, c) => (x + y * 2) % 5 == 0 ? Darker(c, 0.76f) : (x * 2 - y + 400) % 7 == 0 ? Darker(c, 1.16f) : c);
            cv.Piece(Union(Capsule(156f, 233f, 170f, 236f, 0.6f), Capsule(170f, 236f, 180f, 232f, 0.6f)), Rose, 0.6f);

            return cv.Finish(C(0.18f, 0.12f, 0.18f), 0.4f);
        }

        /// <summary>Casier de rouleaux de tissu, au mur derrière la couturière.</summary>
        private static void Fabrics(VolumeCanvas cv)
        {
            cv.Piece(Box(118, 14, 234, 60), WoodDark, 2.5f);
            for (int row = 0; row < 2; row++)
            {
                int top = 17 + row * 21;
                cv.Piece(Box(121, top, 231, top + 19), C(0.26f, 0.16f, 0.16f), 1f);
                for (int i = 0; i < 9; i++)
                {
                    float cx = 127.5f + i * 12.2f;
                    Color color = Cloths[(i * 3 + row * 4) % Cloths.Length];
                    int motif = (i + row) % 3;
                    cv.Piece(Capsule(cx, top + 6f, cx, top + 17f, 5f), color, 4f,
                        (x, y, c) => motif == 0 && y % 5 == 0 ? White : motif == 1 && (x + y) % 5 == 0 ? Darker(c, 0.78f) : c);
                    cv.Piece(Ellipse(cx, top + 4f, 4f, 2.4f), Darker(color, 1.15f), 1f);
                    cv.Piece(Ellipse(cx, top + 4f, 1.6f, 1f), Skinny, 0.8f);
                }

                cv.Piece(Box(118, top + 18, 234, top + 22), Wood, 1.5f);
            }
        }

        private static void HatShelf(VolumeCanvas cv)
        {
            cv.Piece(Box(12, 40, 108, 45), Wood, 2f);
            cv.Piece(Union(Box(20, 45, 23, 51), Box(97, 45, 100, 51)), WoodDark, 1f);

            // Chapeau de paille, haut-de-forme, casquette de capitaine, tricorne.
            cv.Piece(Ellipse(25f, 38f, 12f, 3f), C(0.94f, 0.80f, 0.48f), 2f);
            cv.Piece((x, y) => y < 38 && Ellipse(25f, 37f, 7f, 9f)(x, y), C(0.94f, 0.80f, 0.48f), 3f, (x, y, c) => y > 33 ? C(0.86f, 0.28f, 0.26f) : (x + y) % 3 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece(Box(43, 20, 56, 38), Ink, 3f, (x, y, c) => y > 32 && y < 36 ? C(0.84f, 0.18f, 0.26f) : c);
            cv.Piece(Ellipse(49.5f, 38f, 10f, 2.4f), Ink, 1.5f);
            cv.Piece(Ellipse(73f, 29f, 10f, 5f), White, 3f);
            cv.Piece(Box(66, 32, 80, 37), C(0.17f, 0.24f, 0.46f), 2f, (x, y, c) => Mathf.Abs(x - 73) < 2 ? Brass : c);
            cv.Piece(Ellipse(73f, 38f, 8f, 2f), Ink, 1.5f);
            cv.Piece((x, y) => y > 26 && y < 39 && Mathf.Abs(x - 95f) < 3f + (y - 26f) * 0.8f && y < 40 - Mathf.Abs(x - 95f) * 0.2f, Ink, 3f, (x, y, c) => y > 35 ? Brass : c);
            cv.Piece(Ellipse(95f, 32f, 1.8f, 1.8f), White, 1f);
        }

        /// <summary>Portant : cinq vêtements sur cintres, du ciré au yukata.</summary>
        private static void Rack(VolumeCanvas cv)
        {
            cv.Piece(Union(Capsule(16f, 60f, 104f, 60f, 1.3f), Capsule(17f, 60f, 17f, 126f, 1.4f), Capsule(103f, 60f, 103f, 126f, 1.4f),
                Capsule(12f, 127f, 23f, 127f, 1.6f), Capsule(97f, 127f, 108f, 127f, 1.6f), Capsule(17f, 118f, 103f, 118f, 1f)), Brass, 1.5f);
            (Color color, int kind)[] items = { (Honey, 0), (C(0.80f, 0.20f, 0.20f), 1), (C(0.22f, 0.30f, 0.62f), 2), (C(1f, 0.52f, 0.12f), 3), (C(0.17f, 0.24f, 0.46f), 4) };
            for (int i = 0; i < items.Length; i++)
            {
                float cx = 28f + i * 16f;
                int kind = items[i].kind;
                cv.Piece(Union(Capsule(cx, 59f, cx, 64f, 0.7f), Capsule(cx, 64f, cx - 6f, 68f, 0.8f), Capsule(cx, 64f, cx + 6f, 68f, 0.8f)), Steel, 0.8f);
                float bottom = kind == 1 ? 96f : kind == 4 ? 100f : 112f;
                cv.Piece((x, y) => y > 66 && y < bottom && Mathf.Abs(x - cx) < (y < 70 ? 4f + (y - 66f) * 0.9f : 7.4f), items[i].color, 4f, (x, y, c) =>
                {
                    float dx = x - cx;
                    switch (kind)
                    {
                        case 0: return Mathf.Abs(dx) < 0.8f ? Darker(c, 0.75f) : Mathf.Abs(dx + 2f) < 0.8f && y % 8 == 0 ? White : c;
                        case 1: return y > 78 && y < 83 ? ((x + y) % 2 == 0 ? White : c) : c;
                        case 2: return y > 86 && y < 92 ? C(0.90f, 0.30f, 0.26f) : (x + y * 2) % 9 == 0 ? White : c;
                        case 3: return y > 76 && y < 82 || y > 94 && y < 100 ? White : y == 76 || y == 82 || y == 94 || y == 100 ? Ink : c;
                        default: return Mathf.Abs(dx) < 1.6f && y < 76 ? White : Mathf.Abs(Mathf.Abs(dx) - 3f) < 0.8f && y % 7 == 0 ? Brass : c;
                    }
                });
            }
        }

        private static void Mirror(VolumeCanvas cv, float cx)
        {
            cv.Piece(Ellipse(cx, 84f, 11f, 28f), Brass, 3f);
            cv.Piece(Ellipse(cx, 84f, 8.6f, 25f), C(0.70f, 0.86f, 0.94f), 1.5f, (x, y, c) => { int d = x + y / 2 - (int)cx - 38; return d > 0 && d < 3 || d == 5 ? Color.white : Color.Lerp(c, C(0.90f, 0.82f, 0.94f), (y - 60f) / 60f); });
            cv.Piece(Union(Capsule(cx, 111f, cx - 8f, 120f, 1.5f), Capsule(cx, 111f, cx + 8f, 120f, 1.5f)), Brass, 1.5f);
        }

        /// <summary>Cabine d'essayage : cadre de bois, fond sombre, tabouret ; le rideau est dans <see cref="Life"/>.</summary>
        private static void Cabin(VolumeCanvas cv)
        {
            cv.Piece(Box(260, 14, 342, 130), Wood, 3f, (x, y, c) => (x * 3 + y) % 23 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece(Box(267, 28, 335, 128), C(0.30f, 0.20f, 0.34f), 1.5f, (x, y, c) => x % 12 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(255, 9, 347, 17), Darker(Wood, 1.15f), 2.5f);
            cv.Piece(Box(282, 12, 320, 24), White, 2f);
            cv.Piece(Union(Capsule(301f, 14f, 301f, 17f, 0.6f), Capsule(301f, 17f, 293f, 21f, 0.7f), Capsule(301f, 17f, 309f, 21f, 0.7f), Capsule(293f, 21f, 309f, 21f, 0.7f)), Plum, 0.8f);
            cv.Piece(Capsule(266f, 31f, 336f, 31f, 1.4f), Brass, 1.5f);
        }

        private static void Mannequin(VolumeCanvas cv, float cx, float ground, Color cloth, int kind)
        {
            float top = ground - 58f;
            cv.Piece(Union(Capsule(cx, ground - 20f, cx, ground - 3f, 1.6f), Capsule(cx - 9f, ground - 2f, cx + 9f, ground - 2f, 1.8f)), WoodDark, 1.5f);
            cv.Piece(Ellipse(cx, top + 8f, 5.4f, 6.4f), Skinny, 4f);
            cv.Piece((x, y) => y > top + 14 && y < ground - 14 && Mathf.Abs(x - cx) < (y < top + 20 ? 6f + (y - top - 14f) : 11f - Mathf.Abs(y - top - 30f) * 0.10f), cloth, 6f, (x, y, c) =>
            {
                float dx = Mathf.Abs(x - cx);
                if (kind == 0) return dx < 6f && y > top + 18 ? White : c;
                return y > top + 32 && y < top + 36 && dx < 8f ? (dx < 1.6f ? Brass : Ink) : dx < 3.4f && y <= top + 32 ? White : dx < 4.8f || y > ground - 17 ? Brass : c;
            });
            foreach (int side in new[] { -1, 1 }) cv.Piece(Capsule(cx + side * 11f, top + 20f, cx + side * 13f, top + 36f, 3f), cloth, 3f);
            if (kind == 0)
            {
                cv.Piece((x, y) => Ellipse(cx, top + 8f, 10f, 11f)(x, y) && !Ellipse(cx, top + 11f, 5f, 5f)(x, y), cloth, 4f,
                    (x, y, c) => y > top + 4 && y < top + 8 && Mathf.Abs(x - cx) < 6f ? (x % 3 == 0 ? White : C(0.52f, 0.12f, 0.18f)) : c);
                cv.Piece((x, y) => y > top - 11f && y < top + 1f && x > cx - 5f && x < cx - 5f + (y - top + 11f) * 0.95f, cloth, 2.5f);
                cv.Piece(Union(Ellipse(cx - 5.5f, top + 1.5f, 1.5f, 1.7f), Ellipse(cx + 5.5f, top + 1.5f, 1.5f, 1.7f)), Ink, 1f);
            }
            else
            {
                cv.Piece((x, y) => y > top - 7f && y < top + 6f && Mathf.Abs(x - cx) < 5f + (y - top + 7f) * 0.85f, Ink, 4f, (x, y, c) => y > top + 3f ? Brass : c);
                cv.Piece(Ellipse(cx, top - 1f, 2.4f, 2.2f), White, 1.5f);
            }
        }

        private static void SewingTable(VolumeCanvas cv)
        {
            cv.Piece(Union(Box(264, 200, 269, 228), Box(328, 200, 333, 228), Box(266, 216, 330, 219)), WoodDark, 1.5f);
            cv.Piece(Box(258, 184, 338, 202), Wood, 4f, (x, y, c) => y > 197 ? Darker(c, 0.8f) : (x * 3 + y * 5) % 27 == 0 ? Darker(c, 0.88f) : c);

            // Machine à coudre noire à filets dorés ; le volant et l'aiguille bougent dans Life.
            cv.Piece(Box(280, 180, 316, 187), Ink, 2f, (x, y, c) => y == 181 ? Brass : c);
            cv.Piece(Union(Box(304, 162, 313, 182), Box(283, 160, 312, 168), Box(283, 160, 289, 175)), Ink, 3f, (x, y, c) => y == 164 && x > 291 && x < 304 ? Brass : c);
            cv.Piece(Box(296, 154, 300, 160), Rose, 1.5f);

            // Bobines, ciseaux et lampe.
            foreach ((float bx, Color color) in new[] { (322f, Teal), (330f, Rose), (263f, Honey) })
            {
                cv.Piece(Box(bx - 2.5f, 178f, bx + 2.5f, 186f), color, 2f, (x, y, c) => y % 2 == 0 ? Darker(c, 0.84f) : c);
                cv.Piece(Union(Box(bx - 3.5f, 176f, bx + 3.5f, 178f), Box(bx - 3.5f, 186f, bx + 3.5f, 188f)), Skinny, 1f);
            }
        }

        // ---------- Calque animé ----------

        public const int LifeFrames = 12;
        public const float LifeFrameTime = 0.16f;

        /// <summary>Rideau de la cabine qui ondule, machine à coudre qui pique (12 images en boucle).</summary>
        public static Color[,] Life(int frame)
        {
            var cv = new VolumeCanvas(InteriorWidth, InteriorHeight);
            float phase = frame * Mathf.PI * 2f / LifeFrames;

            // Rideau prune à plis, tiré à moitié.
            float open = 318f + Mathf.Sin(phase) * 1.5f;
            cv.Piece((x, y) => x > 267 && y > 31 && y < 124 + Mathf.Sin(x * 0.5f + phase) * 1.2f && x < open + Mathf.Sin(y * 0.06f + phase) * (y - 31f) * 0.035f, Rose, 3f,
                (x, y, c) =>
                {
                    float fold = Mathf.Sin(x * 0.75f + Mathf.Sin(y * 0.05f + phase) * 0.8f);
                    Color cloth = y > 116 && y < 120 ? White : c;
                    return fold > 0.45f ? Darker(cloth, 1.12f) : fold < -0.5f ? Darker(cloth, 0.76f) : cloth;
                });
            for (int x = 270; x < 318; x += 8) cv.Piece(Ellipse(x, 31f, 2f, 2.4f), Brass, 1f);

            // La machine : volant qui tourne, aiguille, tissu qui avance.
            cv.Piece(Ellipse(316f, 167f, 4.5f, 6f), C(0.30f, 0.30f, 0.36f), 2f, (x, y, c) => Mathf.Abs(Mathf.Sin(Mathf.Atan2(y - 167f, x - 316f) - phase * 2f)) < 0.25f ? Brass : c);
            float needle = frame % 2 * 3f;
            cv.Piece(Capsule(286f, 173f, 286f, 177f + needle, 0.6f), Steel, 0.6f);
            cv.Piece((x, y) => x > 262 && x < 303 && y > 180 + Mathf.Sin(x * 0.35f + phase) * 0.8f && y < 189 + Mathf.Sin(x * 0.3f - phase) * 1.4f, Teal, 2f, (x, y, c) => (x + frame * 2) % 8 < 2 ? White : c);

            return cv.Finish(C(0.18f, 0.12f, 0.18f), 0.4f);
        }

        // ---------- Comptoir ----------

        public const int CounterWidth = 128;
        public const int CounterHeight = 72;
        public static readonly Vector2 CounterPivot = new Vector2(0.5f, 2f / CounterHeight);

        /// <summary>Comptoir prune au gros bouton : caisse, pelote à épingles, mètre ruban, coupon de tissu plié.</summary>
        public static Color[,] Counter()
        {
            var cv = new VolumeCanvas(CounterWidth, CounterHeight);
            cv.Piece(Box(6, 40, 122, 70), Plum, 2.5f, (x, y, c) => (x - 6) % 29 == 0 ? Darker(c, 0.72f) : (x - 6) % 29 == 1 ? Darker(c, 1.25f) : y > 65 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(64f, 55f, 10f, 10f), Darker(Rose, 0.8f), 3f);
            cv.Piece(Ellipse(64f, 55f, 8f, 8f), Rose, 2f);
            foreach ((float x, float y) in new[] { (61.5f, 52.5f), (66.5f, 52.5f), (61.5f, 57.5f), (66.5f, 57.5f) }) cv.Piece(Ellipse(x, y, 1.2f, 1.2f), Ink, 0.8f);
            cv.Piece(Box(2, 28, 126, 42), Wood, 4f, (x, y, c) => (x * 3 + y) % 19 == 0 ? Darker(c, 0.85f) : c);

            cv.Piece(Box(10, 14, 36, 32), Teal, 3f);
            cv.Piece(Box(14, 7, 32, 16), Ink, 2f, (x, y, c) => y > 9 && y < 14 && x > 16 && x < 30 ? C(1f, 0.90f, 0.56f) : c);
            for (int k = 0; k < 6; k++) cv.Piece(Box(14 + k % 3 * 7, 20 + k / 3 * 5, 19 + k % 3 * 7, 23 + k / 3 * 5), White, 1f);

            // Mètre ruban déroulé au bord du comptoir.
            cv.Piece(Capsule(58f, 35f, 86f, 37f, 1.8f), Honey, 1.2f, (x, y, c) => x % 4 == 0 ? Ink : c);
            cv.Piece(Ellipse(57f, 34f, 5f, 4f), Honey, 2.5f, (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 0.72f) : c);

            // Pelote à épingles, coupons pliés.
            cv.Piece(Ellipse(44f, 27f, 6.4f, 5f), C(0.86f, 0.24f, 0.26f), 4f);
            foreach ((float x, float y, Color color) in new[] { (40f, 18f, White), (44f, 16f, Honey), (48f, 18f, Teal) })
            {
                cv.Piece(Capsule(x, y, 44f + (x - 44f) * 0.5f, 25f, 0.4f), Steel, 0.4f);
                cv.Piece(Ellipse(x, y, 1.5f, 1.5f), color, 1f);
            }

            for (int i = 0; i < 4; i++)
            {
                Color color = Cloths[(i * 3 + 1) % Cloths.Length];
                cv.Piece(Box(88 + i, 27 - i * 5, 118 - i, 33 - i * 5), color, 2.5f, (x, y, c) => x % 6 == 0 ? Darker(c, 0.82f) : c);
            }

            return cv.Finish(C(0.16f, 0.10f, 0.16f));
        }

        // ---------- La couturière ----------

        public const int KeeperFrames = 10;
        public const float KeeperFrameTime = 0.45f;

        /// <summary>La couturière : chignon rose, lunettes, robe violette, tablier crème, mètre ruban autour du cou ; elle regarde autour d'elle.</summary>
        public static Color[,] Keeper(int frame)
        {
            var look = new CharacterLook { Skin = 2, HairStyle = 5, HairColor = 6, Hat = 0, Top = 1, TopColor = 5 };
            var extras = new NpcExtras { Skirt = C(0.42f, 0.26f, 0.60f), Apron = C(0.98f, 0.93f, 0.82f), Glasses = true };
            Color[,] p = frame == 3 || frame == 4 ? CharacterPainter.Idle(look, extras, CharacterPainter.IdleLookLeft)
                : frame == 7 || frame == 8 ? CharacterPainter.Idle(look, extras, CharacterPainter.IdleLookRight)
                : CharacterPainter.Front(look, extras, 0, false);
            for (int y = 13; y <= 18; y++)
            {
                Color tape = y % 2 == 0 ? Darker(Honey, 0.72f) : Honey;
                p[5, CharacterPainter.Height - 1 - y] = tape;
                if (y <= 17) p[10, CharacterPainter.Height - 1 - y] = tape;
            }

            return p;
        }

        /// <summary>Icône de la minimap (16×16) : façade lavande, toit bleu, bouton rose.</summary>
        public static Color[,] Icon()
        {
            var p = new Color[16, 16];
            PixelArt.Rect(p, 2, 1, 13, 7, C(0.80f, 0.72f, 0.90f));
            PixelArt.Rect(p, 1, 8, 14, 10, C(0.32f, 0.44f, 0.64f));
            PixelArt.Rect(p, 3, 11, 12, 13, C(0.32f, 0.44f, 0.64f));
            PixelArt.Rect(p, 6, 9, 9, 12, Rose);
            PixelArt.Set(p, 7, 10, White);
            PixelArt.Set(p, 8, 11, White);
            PixelArt.Rect(p, 6, 1, 9, 5, Plum);
            PixelArt.Rect(p, 3, 3, 4, 5, Honey);
            PixelArt.Rect(p, 11, 3, 12, 5, C(0.86f, 0.28f, 0.26f));
            PixelArt.Outline(p, C(0.16f, 0.10f, 0.16f));
            return p;
        }
    }
}
