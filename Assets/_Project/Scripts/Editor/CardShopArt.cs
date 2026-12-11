using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le magasin de cartes, en haut de l'île, dans le style en volume (<see cref="VolumeCanvas"/>, 32 px par case) :
    /// façade bleu nuit à filets dorés, toit d'ardoise prune, enseigne en éventail de trois cartes, vitrines où sont
    /// épinglées des cartes, porte à fenêtre en forme de carte ; intérieur 11×8 cases (mur de cartes encadrées, rayon de
    /// classeurs, table de jeu) ; comptoir vitré en sprite à part (présentoir de boosters) pour passer devant le joueur.
    /// Disposition calée sur les obstacles de <see cref="World.CardShopBuilding"/>. y compté depuis le haut.
    /// </summary>
    public static class CardShopArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Night = C(0.20f, 0.26f, 0.46f);
        private static readonly Color NightDark = C(0.12f, 0.15f, 0.30f);
        private static readonly Color Plum = C(0.46f, 0.26f, 0.46f);
        private static readonly Color Gold = C(0.94f, 0.76f, 0.30f);
        private static readonly Color Paper = C(0.97f, 0.94f, 0.84f);
        private static readonly Color Wood = C(0.60f, 0.40f, 0.24f);
        private static readonly Color WoodDark = C(0.38f, 0.24f, 0.14f);
        private static readonly Color Glass = C(0.66f, 0.86f, 0.92f);
        private static readonly Color Red = C(0.88f, 0.30f, 0.30f);
        private static readonly Color Green = C(0.38f, 0.74f, 0.44f);
        private static readonly Color Blue = C(0.36f, 0.60f, 0.94f);
        private static readonly Color Violet = C(0.66f, 0.42f, 0.90f);

        private static readonly Color[] CardColors = { C(0.80f, 0.82f, 0.86f), Green, Blue, Violet, Gold, Red };

        /// <summary>Une petite carte debout (dos ou face), pour les décors : cadre de couleur, fenêtre d'eau, petit poisson.</summary>
        private static void MiniCard(VolumeCanvas cv, float x0, float y0, float w, float h, Color frame, bool back = false)
        {
            cv.Piece(Box(x0, y0, x0 + w, y0 + h), frame, 1.5f);
            if (back)
            {
                cv.Piece(Box(x0 + 2, y0 + 2, x0 + w - 2, y0 + h - 2), NightDark, 1f,
                    (x, y, c) => (x + y) % 4 == 0 ? Gold : c);
                return;
            }

            float ix0 = x0 + 2, iy0 = y0 + 3, ix1 = x0 + w - 2, iy1 = y0 + h * 0.62f;
            cv.Piece(Box(ix0, iy0, ix1, iy1), C(0.52f, 0.78f, 0.92f), 1f, (x, y, c) => Color.Lerp(c, C(0.22f, 0.44f, 0.74f), (y - iy0) / Mathf.Max(1f, iy1 - iy0)));
            float fx = (ix0 + ix1) * 0.5f, fy = (iy0 + iy1) * 0.5f, fr = Mathf.Max(1.5f, (ix1 - ix0) * 0.28f);
            cv.Piece(Union(Ellipse(fx, fy, fr, fr * 0.55f), (x, y) => x > fx + fr * 0.8f && x < fx + fr * 1.6f && Mathf.Abs(y - fy) < (x - fx - fr * 0.8f) * 0.8f),
                Color.Lerp(frame, Color.white, 0.25f), 1f);
            cv.Piece(Box(ix0, iy1 + 1.5f, ix1, y0 + h - 2), Paper, 0.8f, (x, y, c) => (y - (int)iy1) % 3 == 0 ? Darker(c, 0.82f) : c);
        }

        // ---------- Façade ----------

        public const int ExteriorWidth = 160;
        public const int ExteriorHeight = 150;

        /// <summary>Pied de la façade (la porte).</summary>
        public static readonly Vector2 ExteriorPivot = new Vector2(0.5f, 6f / ExteriorHeight);

        public static Color[,] Exterior()
        {
            var cv = new VolumeCanvas(ExteriorWidth, ExteriorHeight);

            // Murs bleu nuit en planches verticales, filets dorés, soubassement de pierre.
            cv.Piece(Box(8, 64, 152, 140), Night, 2.5f,
                (x, y, c) => x % 9 == 0 ? Darker(c, 0.8f) : (x * 5 + y * 3) % 37 == 0 ? Darker(c, 0.92f) : c);
            cv.Piece(Box(6, 130, 154, 144), C(0.58f, 0.56f, 0.54f), 2.5f,
                (x, y, c) => (x + (y / 5 % 2) * 6) % 12 == 0 || y % 5 == 0 ? Darker(c, 0.78f) : c);
            cv.Piece(Union(Box(6, 64, 12, 142), Box(148, 64, 154, 142)), Gold, 2f);
            cv.Piece(Box(8, 76, 152, 79), Gold, 1.5f);

            // Vitrines : des cartes épinglées en rangées, une carte rouge (légende) au centre de celle de gauche.
            for (int w = 0; w < 2; w++)
            {
                int x0 = w == 0 ? 16 : 102, x1 = x0 + 42;
                cv.Piece(Box(x0 - 3, 85, x1 + 3, 126), WoodDark, 2f);
                cv.Piece(Box(x0, 88, x1, 123), C(0.30f, 0.24f, 0.34f), 1.5f);
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        int k = (i + j * 3 + w * 2) % CardColors.Length;
                        if (w == 0 && i == 1 && j == 0) k = 5;
                        MiniCard(cv, x0 + 3 + i * 13, 91 + j * 16, 10, 14, CardColors[k]);
                    }
                }

                cv.Piece((x, y) => x > x0 && x < x1 && y > 88 && y < 123 && ((int)x - x0 - ((int)y - 88)) is int d && d > 6 && d < 9,
                    C(0.92f, 0.98f, 1f, 1f), 0.5f);
            }

            // Auvents prune et or au-dessus des vitrines.
            foreach ((int x0, int x1) in new[] { (12, 62), (98, 148) })
            {
                cv.Piece((x, y) => x > x0 && x < x1 && y > 78 && y < 85 + (((int)x - x0) % 10 < 5 ? 2 : 0), Plum, 2.5f,
                    (x, y, c) => ((x - x0) / 5) % 2 == 0 ? c : Gold);
            }

            // Porte bleu nuit, fenêtre en forme de carte (cadre doré, losange), poignée.
            cv.Piece(Box(62, 84, 98, 142), WoodDark, 2f);
            cv.Piece(Box(65, 87, 95, 142), C(0.30f, 0.36f, 0.62f), 3f, (x, y, c) => x == 80 && y > 116 ? Darker(c, 0.75f) : c);
            cv.Piece(Box(71, 92, 89, 114), Gold, 2f);
            cv.Piece(Box(73, 94, 87, 112), Glass, 2f, (x, y, c) => Mathf.Abs(x - 80f) + Mathf.Abs(y - 103f) < 5f ? Red : x + y < 172 ? C(0.92f, 0.98f, 1f) : c);
            cv.Piece(Ellipse(90f, 124f, 1.8f, 1.8f), Gold, 1.5f);

            // Toit d'ardoise prune, ardoises en écailles arrondies.
            cv.Piece((x, y) => y > 36 && y < 66 && Mathf.Abs(x - 80f) < 78f - (66f - y) * 0.9f, Plum, 5f,
                (x, y, c) =>
                {
                    int row = y / 5;
                    int col = (x + (row % 2) * 4) % 8;
                    if (y % 5 == 4) return Darker(c, 0.70f);
                    return col == 0 ? Darker(c, 0.80f) : y % 5 < 1 ? Darker(c, 1.12f) : c;
                });
            cv.Piece(Box(14, 62, 146, 68), Gold, 2f, (x, y, c) => x % 6 == 0 ? Darker(c, 0.8f) : c);

            // Enseigne : trois grandes cartes en éventail sur le faîte (verte, rouge au centre, bleue).
            float[] angles = { -0.38f, 0f, 0.38f };
            Color[] fan = { Green, Red, Blue };
            for (int i = 0; i < 3; i++)
            {
                float a = angles[i], ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                float pivotX = 80f, pivotY = 58f;
                bool Inside(float x, float y, float inset)
                {
                    float dx = x - pivotX, dy = y - pivotY;
                    float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;   // repère de la carte (v vers le bas)
                    return Mathf.Abs(u) < 11f - inset && v > -40f + inset && v < -6f - inset;
                }

                cv.Piece((x, y) => Inside(x, y, 0f), Paper, 2f);
                cv.Piece((x, y) => Inside(x, y, 2f), fan[i], 2f,
                    (x, y, c) =>
                    {
                        float dx = x - pivotX, dy = y - pivotY;
                        float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                        if (v > -34f && v < -20f && Mathf.Abs(u) < 7f)
                        {
                            bool fish = (u * u) / 20f + ((v + 27f) * (v + 27f)) / 9f < 1f || (u > 3.5f && u < 7f && Mathf.Abs(v + 27f) < (u - 3.5f) * 0.9f);
                            return fish ? Paper : Color.Lerp(c, Color.white, 0.18f);
                        }

                        return v > -16f && v < -9f && Mathf.Abs(u) < 6f && ((int)v % 3 == 0) ? Paper : c;
                    });
            }

            cv.Piece(Ellipse(80f, 58f, 4f, 4f), Gold, 3f);

            // Panneau chevalet devant la vitrine de droite : un booster dessiné à la craie, et une lanterne.
            cv.Piece(Union(Capsule(126f, 128f, 120f, 146f, 1.2f), Capsule(138f, 128f, 144f, 146f, 1.2f)), Wood, 1.5f);
            cv.Piece(Box(118, 118, 146, 142), C(0.18f, 0.22f, 0.20f), 1.5f,
                (x, y, c) =>
                {
                    bool pack = x > 126 && x < 138 && y > 122 && y < 138 && (x == 127 || x == 137 || y == 123 || y == 137 || (y == 125 && x % 2 == 0) || (y == 135 && x % 2 == 0));
                    bool three = (x == 141 && y > 125 && y < 133) || ((y == 125 || y == 129 || y == 132) && x > 138 && x < 142);
                    return pack || three ? C(0.94f, 0.94f, 0.90f) : c;
                });
            cv.Piece(Box(116, 116, 148, 119), Wood, 1.5f);

            // Bacs à fleurs violettes sous les vitrines.
            foreach (int bx in new[] { 37 })
            {
                cv.Piece(Box(bx - 20, 126, bx + 20, 134), Wood, 2.5f);
                for (int i = 0; i < 6; i++)
                {
                    float fx = bx - 16 + i * 6.4f;
                    cv.Piece(Ellipse(fx, 125f, 3f, 2.5f), C(0.36f, 0.64f, 0.32f), 2f);
                    cv.Piece(Ellipse(fx + 1f, 123.5f, 1.4f, 1.4f), i % 2 == 0 ? Violet : Gold, 1.2f);
                }
            }

            // Deux guirlandes de fanions aux couleurs des raretés sous l'avant-toit.
            float Garland(float x) => 69f + 5f * Mathf.Sin((x < 80f ? x - 14f : x - 100f) / 46f * Mathf.PI);
            cv.Piece((x, y) => x > 14 && x < 146 && (x < 60 || x > 100) && Mathf.Abs(y - Garland(x)) < 0.6f, WoodDark, 0.5f, null, 0.4f);
            for (int i = 0; i < 12; i++)
            {
                float fx = 19f + i * 11f, fy = Garland(fx);
                if (fx > 60 && fx < 100) continue;
                Color flag = CardColors[(i + 1) % CardColors.Length];
                cv.Piece((x, y) => y > fy && y < fy + 7f && Mathf.Abs(x - fx) < (fy + 7f - y) * 0.45f, flag, 1.2f);
            }

            // Étoiles dorées autour des cartes de l'enseigne.
            foreach ((float sx, float sy, float r) in new[] { (48f, 30f, 7f), (114f, 26f, 6f), (56f, 10f, 5f), (106f, 8f, 4.5f) })
            {
                cv.Piece((x, y) => Mathf.Pow(Mathf.Abs(x - sx) / r, 0.5f) + Mathf.Pow(Mathf.Abs(y - sy) / r, 0.5f) < 1f, C(1f, 0.88f, 0.42f), 1.5f);
            }

            // Pot de lavande à droite de la porte.
            cv.Piece((x, y) => y > 132 && y < 143 && Mathf.Abs(x - 106f) < 5.5f - (y - 132f) * 0.12f, Plum, 2.5f, (x, y, c) => y == 134 ? Gold : c);
            cv.Piece(Ellipse(106f, 128f, 6f, 6f), C(0.36f, 0.64f, 0.32f), 3f, (x, y, c) => (x + y) % 3 == 0 ? Violet : c);

            Color[,] p = cv.Finish(C(0.10f, 0.08f, 0.14f));

            // Ombre au sol et paillasson prune sous la porte (y depuis le bas).
            for (int x = 2; x < ExteriorWidth - 2; x++)
            {
                for (int y = 0; y < 6; y++)
                {
                    if (p[x, y].a < 0.01f) p[x, y] = C(0.05f, 0.15f, 0.08f, 0.3f);
                }
            }

            for (int x = 64; x <= 96; x++)
            {
                for (int y = 0; y <= 4; y++)
                {
                    p[x, y] = y == 0 || y == 4 ? Darker(Plum, 0.7f) : (x + y) % 4 == 0 ? Gold : Plum;
                }
            }

            return p;
        }

        // ---------- Intérieur (352×256 = 11×8 cases) ----------

        public const int InteriorWidth = 352;
        public const int InteriorHeight = 256;
        private const int WallBottom = 96;

        public static Color[,] Interior()
        {
            var cv = new VolumeCanvas(InteriorWidth, InteriorHeight);

            // Papier peint bleu nuit semé d'étoiles dorées, lambris prune en bas du mur.
            RoomKit.BackWall(cv, InteriorWidth, WallBottom, C(0.26f, 0.30f, 0.50f),
                (x, y, c) =>
                {
                    if (y > 64)
                    {
                        // Lambris prune à panneaux moulurés.
                        int px = x % 32;
                        bool frame = (px == 4 || px == 28) && y > 69 && y < 87 || (y == 69 || y == 87) && px > 4 && px < 28;
                        Color p = frame ? Darker(Plum, 1.2f) : (px == 5 || y == 70) && y > 69 && y < 87 && px > 4 && px < 28 ? Darker(Plum, 0.75f) : Plum;
                        return px == 0 ? Darker(Plum, 0.7f) : p;
                    }

                    if (y > 60) return y == 61 ? Darker(Gold, 1.1f) : Darker(Gold, 0.8f);   // cimaise dorée
                    int cx = x % 20, cy = (y + (x / 20 % 2) * 10) % 20;
                    bool star = (cx == 10 && cy > 7 && cy < 13) || (cy == 10 && cx > 7 && cx < 13);
                    if (star) return Darker(Gold, 0.85f);
                    return (x / 20 + y / 20) % 2 == 0 ? c : Darker(c, 0.94f);
                }, WoodDark);

            // Parquet en damier de chêne clair et foncé ; flaques de lumière sous les spots et la lampe de la table.
            RoomKit.Floor(cv, InteriorWidth, InteriorHeight, WallBottom, C(0.76f, 0.56f, 0.36f), RoomKit.Checker(WallBottom, C(0.60f, 0.42f, 0.26f)), 0f, 0f,
                new RoomKit.Light(176f, 170f, 96f, C(1f, 0.88f, 0.62f), 0.18f),
                new RoomKit.Light(292f, 186f, 70f, C(1f, 0.84f, 0.50f), 0.2f),
                new RoomKit.Light(56f, 216f, 60f, C(0.70f, 0.80f, 1f), 0.16f));

            Color edge = C(0.30f, 0.26f, 0.32f);
            cv.Piece(Union(Box(-1, -1, 7, InteriorHeight + 1), Box(InteriorWidth - 7, -1, InteriorWidth + 1, InteriorHeight + 1)), edge, 2f,
                (x, y, c) => x == 6 || x == InteriorWidth - 7 ? Darker(c, 1.3f) : c);
            cv.Piece(Box(-1, InteriorHeight - 5, InteriorWidth + 1, InteriorHeight + 1), edge, 2f, (x, y, c) => y == InteriorHeight - 4 ? Darker(c, 1.3f) : c);
            cv.Piece(Box(158, InteriorHeight - 13, 194, InteriorHeight - 4), Plum, 2.5f, (x, y, c) => (x + y) % 4 == 0 ? Gold : c);

            // ---------- Rayon de classeurs, à gauche ----------
            cv.Piece(Box(12, 12, 104, 128), WoodDark, 2.5f);
            cv.Piece(Box(16, 16, 100, 124), C(0.50f, 0.32f, 0.20f), 1.5f);
            Color[] binders = { Red, Blue, Green, Gold, Violet, C(0.30f, 0.70f, 0.72f) };
            for (int shelf = 0; shelf < 3; shelf++)
            {
                int top = 16 + shelf * 36;
                cv.Piece(Box(14, top + 30, 102, top + 35), Wood, 1.5f);
                for (int j = 0; j < 7; j++)
                {
                    float bx = 22f + j * 11.5f;
                    Color b = binders[(j * 2 + shelf) % binders.Length];
                    int tall = (j + shelf) % 3 == 0 ? 4 : 0;
                    cv.Piece(Box(bx - 5, top + 6 + tall, bx + 5, top + 30), b, 2f,
                        (x, y, c) => y == top + 12 + tall || y == top + 24 ? Gold : Mathf.Abs(x - bx) < 1f && y > top + 15 + tall && y < top + 21 ? Paper : c);
                }
            }

            // ---------- Mur de cartes encadrées, au fond au centre ----------
            cv.Piece(Box(126, 8, 226, 62), Gold, 2f);
            cv.Piece(Box(129, 11, 223, 59), C(0.16f, 0.12f, 0.20f), 1.5f);
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    int k = (i + j) % CardColors.Length;
                    if (i == 2 && j == 0) k = 5;
                    MiniCard(cv, 132 + i * 15, 14 + j * 22, 12, 19, CardColors[k], i == 5 && j == 1);
                }
            }

            // Lampe-suspension au-dessus du mur.
            cv.Piece(Capsule(176f, 0f, 176f, 4f, 0.8f), WoodDark, 1f);

            // ---------- Table de jeu ronde à droite, deux tabourets, cartes étalées ----------
            cv.Piece(Ellipse(292f, 176f, 40f, 20f), C(0.26f, 0.52f, 0.40f), 4f, (x, y, c) => (x * 3 + y) % 23 == 0 ? Darker(c, 0.9f) : c);   // tapis vert
            cv.Piece(Ellipse(292f, 182f, 42f, 21f), WoodDark, 3f, (x, y, c) => y < 186 ? Color.clear : c);
            MiniCard(cv, 272, 166, 10, 14, CardColors[2]);
            MiniCard(cv, 286, 170, 10, 14, CardColors[3]);
            MiniCard(cv, 300, 164, 10, 14, CardColors[0], true);
            MiniCard(cv, 312, 172, 10, 14, CardColors[4]);
            foreach (float sx in new[] { 244f, 340f })
            {
                cv.Piece(Ellipse(sx, 196f, 9f, 5f), Red, 3f);
                cv.Piece(Box(sx - 2, 199, sx + 2, 212), WoodDark, 1.5f);
            }

            // ---------- Affiche d'un booster géant, à droite du mur ----------
            cv.Piece(Box(256, 12, 300, 66), Paper, 1.5f);
            cv.Piece(Box(262, 18, 294, 60), Blue, 2.5f,
                (x, y, c) =>
                {
                    bool crimp = y < 22 || y > 56;
                    if (crimp) return x % 3 == 0 ? Darker(c, 0.7f) : Color.Lerp(c, Color.white, 0.3f);
                    bool fish = ((x - 278f) * (x - 278f)) / 64f + ((y - 38f) * (y - 38f)) / 25f < 1f || (x > 285 && x < 291 && Mathf.Abs(y - 38f) < (x - 285f) * 0.9f);
                    return fish ? Gold : Color.Lerp(c, NightDark, (y - 18f) / 50f);
                });
            cv.Piece(Box(304, 30, 344, 34), WoodDark, 1.5f);   // petite étagère : dés et figurines
            cv.Piece(Box(308, 22, 316, 30), Paper, 2f, (x, y, c) => (x == 310 || x == 314) && (y == 24 || y == 28) ? NightDark : c);
            cv.Piece(Ellipse(328f, 24f, 5f, 6f), Gold, 3f);
            cv.Piece(Box(336, 20, 342, 30), Red, 2f);

            // Deux spots de laiton qui éclairent le mur de cartes.
            foreach (float sx in new[] { 132f, 220f })
            {
                cv.Piece(Union(Ellipse(sx, 4f, 3.5f, 2.6f), Capsule(sx, 4f, sx + (sx < 176f ? 6f : -6f), 9f, 1.6f)), Gold, 2f);
            }

            // Guirlande d'ampoules tendue devant le haut du mur (les ampoules qui clignotent : Animation).
            cv.Piece((x, y) => x > 8 && x < InteriorWidth - 8 && Mathf.Abs(y - GarlandY(x)) < 0.7f, C(0.16f, 0.16f, 0.18f), 0.5f, null, 0.5f);

            // Tapis prune à bordure dorée devant le comptoir.
            RoomKit.RectRug(cv, 120f, 176f, 232f, 214f, Plum, NightDark, Gold);

            // ---------- Présentoir à boosters, à droite du comptoir ----------
            cv.Piece(Box(250, 76, 296, 126), C(0.84f, 0.70f, 0.48f), 2.5f, (x, y, c) => (x + y * 3) % 17 == 0 ? Darker(c, 0.9f) : c);   // carton
            for (int row = 0; row < 3; row++)
            {
                int top = 80 + row * 15;
                cv.Piece(Box(250, top + 12, 296, top + 15), C(0.62f, 0.48f, 0.30f), 1.5f);
                for (int j = 0; j < 4; j++)
                {
                    float bx = 256f + j * 11f;
                    Color pack = CardColors[(j + row * 2 + 1) % CardColors.Length];
                    cv.Piece(Box(bx - 4, top, bx + 4, top + 12), pack, 2f,
                        (x, y, c) => y < top + 2 || y > top + 10 ? (x % 2 == 0 ? Darker(c, 0.75f) : Color.Lerp(c, Color.white, 0.3f)) : Mathf.Abs(x - bx) < 1.5f && Mathf.Abs(y - top - 6) < 2 ? Paper : c);
                }
            }

            cv.Piece(Box(246, 66, 300, 78), Red, 3f, (x, y, c) => (x / 5 + y / 5) % 2 == 0 ? Gold : c);   // fronton

            // ---------- Plante dans le coin droit ----------
            RoomKit.PottedPlant(cv, 326f, 126f, 16f, C(0.50f, 0.40f, 0.70f), 2);

            // ---------- Vitrine des cartes rares, devant à gauche ----------
            cv.Piece(Box(16, 212, 96, 238), WoodDark, 3f, (x, y, c) => y == 224 ? Darker(c, 0.75f) : c);
            cv.Piece(Union(Ellipse(40f, 230f, 1.6f, 1.6f), Ellipse(72f, 230f, 1.6f, 1.6f)), Gold, 1f);
            cv.Piece(Box(18, 182, 94, 213), C(0.22f, 0.20f, 0.30f), 1.5f, (x, y, c) => y > 206 ? Darker(Plum, 0.9f) : c);   // fond velours
            MiniCard(cv, 24, 188, 12, 17, CardColors[5]);
            MiniCard(cv, 40, 186, 12, 17, CardColors[4]);
            MiniCard(cv, 74, 188, 12, 17, CardColors[3]);
            cv.Piece(Union(Ellipse(62f, 194f, 6f, 5f), Box(60, 198, 64, 204), Box(56, 203, 68, 207)), Gold, 3f);   // coupe du tournoi
            cv.Piece(Union(Capsule(55f, 192f, 52f, 196f, 1f), Capsule(69f, 192f, 72f, 196f, 1f)), Gold, 1f);
            cv.Piece(Box(16, 178, 96, 184), WoodDark, 2f);
            cv.Piece(Box(18, 182, 94, 184), C(0.90f, 0.96f, 1f), 0.5f, null, 0f);   // bord de la vitre

            return cv.Finish(C(0.12f, 0.10f, 0.14f), 0.4f);
        }

        /// <summary>Hauteur de la guirlande d'ampoules à l'abscisse <paramref name="x"/> (trois festons sous le plafond).</summary>
        private static float GarlandY(float x) => 3f + Mathf.Abs(Mathf.Sin((x - 8f) / (InteriorWidth - 16f) * Mathf.PI * 3f)) * 7f;

        /// <summary>Images de l'animation (ampoules qui clignotent, éclat sur les cartes brillantes) et durée de chacune.</summary>
        public const int AnimationFrames = 6;
        public const float AnimationFrameTime = 0.28f;

        /// <summary>Calque animé de la pièce (même taille, transparent ailleurs) : guirlande et éclats des cartes rares.</summary>
        public static Color[,] Animation(int frame)
        {
            var cv = new VolumeCanvas(InteriorWidth, InteriorHeight);
            Color[] bulbs = { C(1f, 0.86f, 0.40f), C(0.98f, 0.46f, 0.46f), C(0.52f, 0.86f, 0.98f), C(0.66f, 0.96f, 0.56f) };
            int i = 0;
            for (float bx = 18f; bx < InteriorWidth - 12; bx += 14f, i++)
            {
                bool lit = (i + frame) % 3 != 0;
                Color bulb = bulbs[i % bulbs.Length];
                cv.Piece(Ellipse(bx, GarlandY(bx) + 3f, 2f, 2.6f), lit ? Color.Lerp(bulb, Color.white, 0.35f) : Darker(bulb, 0.6f), 1.5f, null, 0f, lit ? 1f : 0.42f);
            }

            // Éclat qui balaie la carte brillante du mur et celle de la vitrine.
            foreach ((float x0, float y0, float w, float h, int delay) in new[] { (162f, 14f, 12f, 19f, 0), (24f, 188f, 12f, 17f, 3) })
            {
                int f = (frame + delay) % AnimationFrames;
                if (f > 3) continue;
                float sx = x0 + 1f + f * (w - 2f) / 3f, sy = y0 + h - 2f - f * (h - 4f) / 3f;
                cv.Piece((x, y) => (Mathf.Abs(x - sx) < 0.6f && Mathf.Abs(y - sy) < 3f) || (Mathf.Abs(y - sy) < 0.6f && Mathf.Abs(x - sx) < 3f), Color.white, 0.5f, null, 0f, 1f);
            }

            return cv.Finish(C(0.12f, 0.10f, 0.14f), 0.25f);
        }

        // ---------- Comptoir vitré ----------

        public const int CounterWidth = 128;
        public const int CounterHeight = 72;
        public static readonly Vector2 CounterPivot = new Vector2(0.5f, 2f / CounterHeight);

        /// <summary>Comptoir vitré : boosters alignés derrière la vitre, présentoir de boosters et caisse dessus.</summary>
        public static Color[,] Counter()
        {
            var cv = new VolumeCanvas(CounterWidth, CounterHeight);
            cv.Piece(Box(6, 38, 122, 70), WoodDark, 2.5f);
            cv.Piece(Box(10, 42, 118, 64), Glass, 1.5f,
                (x, y, c) =>
                {
                    int slot = (x - 12) / 12;
                    int lx = (x - 12) % 12;
                    if (x > 12 && x < 116 && lx > 1 && lx < 10 && y > 46 && y < 62)
                    {
                        Color pack = new[] { Blue, Red, Green, Violet }[slot % 4];
                        return y < 48 || y > 60 ? Color.Lerp(pack, Color.white, 0.35f) : pack;
                    }

                    return (x - y) % 14 == 0 ? C(0.92f, 0.98f, 1f) : Color.Lerp(c, C(0.22f, 0.24f, 0.34f), 0.55f);
                });
            cv.Piece(Box(2, 30, 126, 40), Gold, 3f, (x, y, c) => (x * 3 + y) % 17 == 0 ? Darker(c, 0.85f) : c);   // plateau doré

            // Caisse à gauche.
            cv.Piece(Box(12, 12, 40, 32), Plum, 3f);
            cv.Piece(Box(16, 6, 36, 14), C(0.24f, 0.26f, 0.34f), 2f, (x, y, c) => y > 9 && x > 18 && x < 34 ? C(0.60f, 0.90f, 0.66f) : c);

            // Présentoir de boosters en gradins, à droite.
            cv.Piece(Box(76, 20, 120, 32), Wood, 2f, (x, y, c) => y == 26 ? Darker(c, 0.7f) : c);
            for (int i = 0; i < 4; i++)
            {
                float bx = 82f + i * 10f;
                Color pack = new[] { Blue, Red, Green, Violet }[i];
                cv.Piece(Box(bx - 4, 8 + (i % 2) * 4, bx + 4, 26), pack, 2f,
                    (x, y, c) => y < 11 + (i % 2) * 4 ? Color.Lerp(c, Color.white, 0.4f) : Mathf.Abs(x - bx) < 2f && y > 15 + (i % 2) * 4 && y < 20 + (i % 2) * 4 ? Gold : c);
            }

            // Une carte posée à plat devant la caisse.
            MiniCard(cv, 50, 18, 10, 13, CardColors[4]);

            return cv.Finish(C(0.12f, 0.10f, 0.14f));
        }

        // ---------- Icône de la carte du monde ----------

        public static Color[,] Icon()
        {
            var cv = new VolumeCanvas(32, 32);
            cv.Piece(Box(6, 8, 20, 28), Paper, 1.5f);
            cv.Piece(Box(8, 10, 18, 26), Green, 1.5f);
            cv.Piece(Box(12, 4, 26, 24), Paper, 1.5f);
            cv.Piece(Box(14, 6, 24, 22), Red, 1.5f, (x, y, c) => Mathf.Abs(x - 19f) + Mathf.Abs(y - 14f) < 4f ? Gold : c);
            return cv.Finish(C(0.10f, 0.08f, 0.14f));
        }
    }
}
