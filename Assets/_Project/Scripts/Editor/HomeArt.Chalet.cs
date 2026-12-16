using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le chalet du lac d'Annecy (modèle <see cref="Chalet"/>) : murs de madriers, poêle de faïence verte, meules qui s'affinent sur
    /// leurs étagères, chaudron de cuivre, cloches sous la poutre, échelle de meunier vers la chambre de Camille, ses tableaux
    /// partout, table de la fondue, panier de Flocon.
    /// </summary>
    public static partial class HomeArt
    {
        /// <summary>Chalet de Josette et Émile, où Camille loue la chambre du haut.</summary>
        public const int Chalet = 5;

        /// <summary>Le panier de Flocon (là où il se couche), en cases depuis le coin bas-gauche de la pièce.</summary>
        public static readonly Vector2 DogBasket = new Vector2(1.25f, 2.1f);

        /// <summary>Le feu du poêle de faïence, la vapeur de la bouilloire et la fondue qui mijote (animés).</summary>
        private static void ChaletFire(VolumeCanvas cv, int frame, bool steam = true)
        {
            cv.Piece(Box(23, 73, 45, 95), C(0.16f, 0.08f, 0.06f), 1f, (x, y, c) =>
            {
                float top = 87f - 5f * Mathf.Sin(x * 0.6f + frame * 1.57f) - 3f * Mathf.Sin(x * 1.4f - frame * 3.14f);
                return y < top ? c : y > top + 8f ? C(1f, 0.90f, 0.46f) : y > top + 3f ? C(1f, 0.64f, 0.22f) : C(0.92f, 0.38f, 0.14f);
            }, 0.5f);
            if (!steam) return;
            for (int k = 0; k < 3; k++)
            {
                float t = (k + frame / (float)FastFrames) / 3f, r = 1.4f + t * 1.4f;
                if (t < 0.9f) cv.Piece(Ellipse(31f + Mathf.Sin(t * 5f) * 1.5f, 20f - t * 13f, r, r * 0.8f), Color.Lerp(C(0.96f, 0.95f, 0.92f), C(0.84f, 0.74f, 0.64f), t), 2f);
            }

            for (int k = 0; k < 3; k++) cv.Piece(Ellipse(215f + (k * 5 + frame * 3) % 13, 144.5f, 1f + (k + frame) % 2 * 0.5f, 0.9f), C(1f, 0.95f, 0.70f), 0.8f);
        }

        private static void SavoyChalet(VolumeCanvas cv)
        {
            Color log = C(0.70f, 0.47f, 0.28f), copper = C(0.86f, 0.50f, 0.28f), metal = C(0.28f, 0.28f, 0.30f);
            BackWall(cv, log, (x, y, c) =>
            {
                int v = y % 13;
                Color k = v == 0 ? Darker(c, 0.58f) : v < 3 ? Darker(c, 1.12f) : v > 10 ? Darker(c, 0.8f) : c;
                return (x * 2 + (y / 13) * 31) % 71 < 5 && (v == 5 || v == 7) ? Darker(k, 0.86f) : (x + (y / 13) * 47) % 97 < 3 && v > 4 && v < 8 ? Darker(k, 0.66f) : k;
            }, WoodDark);
            Floor(cv, C(0.62f, 0.42f, 0.25f), Planks(C(0.74f, 0.54f, 0.34f), 14), 82f, 20f, new Vector2(34f, 112f), 80f);

            // Poutre, et les cloches des vaches à leurs courroies.
            cv.Piece(Box(-1, -1, Width + 1, 8), WoodDark, 2f, (x, y, c) => x % 58 == 0 ? Darker(c, 0.7f) : c);
            for (int i = 0; i < 4; i++)
            {
                float bx = 186f + i * 12f, r = 5f - i * 0.6f;
                cv.Piece(Box(bx - 1.5f, 6f, bx + 1.5f, 13f), i % 2 == 0 ? C(0.78f, 0.18f, 0.16f) : C(0.22f, 0.34f, 0.60f), 1f);
                cv.Piece((x, y) => y > 12f && y < 13f + r * 1.7f && Mathf.Abs(x - bx) < r * 0.6f + (y - 12f) * 0.26f, C(0.92f, 0.72f, 0.28f), 2.5f);
                cv.Piece(Ellipse(bx, 13.5f + r * 1.7f, 1.2f, 1.2f), C(0.46f, 0.32f, 0.14f), 1f);
            }

            // Fenêtre sur le lac et la montagne enneigée, rideaux à carreaux.
            ViewWindow(cv, 66, 18, 102, 50, WoodDark, false);
            cv.Piece((x, y) => Box(66, 18, 102, 35)(x, y) && Mathf.Abs(x - 84f) > 1 && Mathf.Abs(y - 34f) > 1 && y > Mathf.Min(22f + Mathf.Abs(x - 76f) * 0.9f, 25f + Mathf.Abs(x - 93f) * 0.8f),
                C(0.52f, 0.56f, 0.68f), 0.6f, (x, y, c) => y < Mathf.Min(22f + Mathf.Abs(x - 76f) * 0.9f, 25f + Mathf.Abs(x - 93f) * 0.8f) + 4f ? Color.white : c);
            foreach (float cx in new[] { 63f, 105f })
            {
                cv.Piece(Box(cx - 5f, 10f, cx + 5f, 54f), Cream, 2.5f, (x, y, c) => (x / 3 + y / 3) % 2 == 0 ? C(0.82f, 0.24f, 0.22f) : c);
            }

            cv.Piece(Box(54, 8, 114, 11), WoodDark, 1.5f);

            // Poêle de faïence verte et son tuyau ; la bouilloire dessus, les bûches au pied.
            Color tile = C(0.26f, 0.54f, 0.44f);
            cv.Piece(Box(30, -1, 38, 30), metal, 3f, (x, y, c) => y == 14 ? Darker(c, 1.4f) : c);
            cv.Piece(Box(12, 38, 56, 112), tile, 3f, (x, y, c) =>
            {
                int u = (x - 12) % 11, v = (y - 38) % 12;
                if (u == 0 || v == 0) return Darker(c, 0.62f);
                return Mathf.Abs(u - 5.5f) + Mathf.Abs(v - 6f) < 2.6f ? C(0.62f, 0.80f, 0.62f) : u == 1 || v == 1 ? Darker(c, 1.16f) : c;
            });
            cv.Piece(Box(8, 32, 60, 40), Darker(tile, 1.12f), 2.5f);
            cv.Piece(Box(8, 108, 60, 116), C(0.50f, 0.47f, 0.44f), 2.5f);
            cv.Piece(Box(20, 70, 48, 98), metal, 2f);
            ChaletFire(cv, 0, false);
            cv.Piece(Ellipse(46f, 84f, 1.6f, 1.6f), Brass, 1.5f);
            cv.Piece(Union(Ellipse(20f, 27f, 7f, 6f), Capsule(26f, 26f, 30f, 22f, 1.3f)), C(0.80f, 0.26f, 0.22f), 3.5f);
            foreach ((float lx, float ly) in new[] { (66f, 110f), (74f, 110f), (70f, 103f) })
            {
                cv.Piece(Ellipse(lx, ly, 4.6f, 4.2f), C(0.46f, 0.30f, 0.18f), 2f, (x, y, c) => Ellipse(lx, ly, 3f, 2.7f)(x, y) ? C(0.84f, 0.66f, 0.42f) : c);
            }

            // Chaudron de cuivre où caille le lait, et son brassoir.
            cv.Piece(Capsule(101f, 70f, 96f, 92f, 1.2f), Wood, 1f);
            cv.Piece((x, y) => Ellipse(94f, 96f, 14f, 16f)(x, y) && y > 92, copper, 5f, (x, y, c) => (x * 3 + y * 5) % 17 == 0 ? Darker(c, 1.15f) : c);
            cv.Piece(Ellipse(94f, 92f, 14f, 4.5f), Darker(copper, 1.1f), 1.5f);
            cv.Piece(Ellipse(94f, 92f, 11.5f, 3.2f), C(0.99f, 0.97f, 0.90f), 1f);
            cv.Piece(Capsule(98f, 84f, 96f, 92f, 1.2f), Wood, 1f);

            // Les étagères d'affinage : des meules, des reblochons, une place vide.
            cv.Piece(Box(120, 14, 178, 106), Darker(WoodDark, 0.72f), 1.5f);
            for (int s = 0; s < 4; s++)
            {
                float top = 34f + s * 23f;
                for (int k = 0; k < 4; k++)
                {
                    if (s == 2 && k == 2) continue;
                    float wx = 129f + k * 13.4f;
                    Color rind = s % 2 == 0 ? C(0.74f, 0.65f, 0.49f) : C(0.95f, 0.70f, 0.36f);
                    for (int h = 0; h < (s % 2 == 0 ? 2 : 3); h++)
                    {
                        float wy = top - 3f - h * (s % 2 == 0 ? 6f : 4.2f), tall = s % 2 == 0 ? 2.6f : 1.8f;
                        cv.Piece(Union(Box(wx - 6f, wy - tall, wx + 6f, wy + tall), Ellipse(wx, wy - tall, 6f, 1.5f)), Darker(rind, 1f - 0.05f * ((k + h) % 3)), 1.8f);
                    }
                }

                cv.Piece(Box(118, top, 180, top + 4f), Wood, 1.6f);
            }

            cv.Piece(Union(Box(117, 12, 121, 112), Box(177, 12, 181, 112)), WoodDark, 1.6f);

            // Les tableaux de Camille : le loyer.
            void Picture(int x0, int y0, int w, int h, int scene)
            {
                cv.Piece(Box(x0 - 2, y0 - 2, x0 + w + 2, y0 + h + 2), scene == 1 ? WoodDark : Brass, 1.5f);
                cv.Piece(Box(x0, y0, x0 + w, y0 + h), Cream, 0.6f, (x, y, c) =>
                {
                    float u = (x - x0) / (float)w, v = (y - y0) / (float)h;
                    if (scene == 0) return v > 0.6f ? C(0.36f, 0.62f, 0.34f) : Ellipse(x0 + w * 0.5f, y0 + h * 0.55f, w * 0.28f, h * 0.2f)(x, y) ? C(0.76f, 0.48f, 0.25f) : C(0.70f, 0.86f, 0.94f);   // une vache
                    if (scene == 1) return v > 0.55f ? C(0.22f, 0.42f, 0.60f) : v > 0.75f - Mathf.Abs(u - 0.5f) * -0.9f - 0.45f ? C(0.46f, 0.40f, 0.60f) : C(0.98f, 0.70f, 0.48f);   // coucher de soleil
                    return Ellipse(x0 + w * 0.5f, y0 + h * 0.6f, w * 0.34f, h * 0.24f)(x, y) ? C(0.95f, 0.70f, 0.36f) : v > 0.7f ? C(0.80f, 0.30f, 0.28f) : C(0.40f, 0.50f, 0.46f);   // un reblochon
                });
            }

            Picture(188, 30, 20, 15, 0);
            Picture(190, 54, 15, 18, 1);
            Picture(213, 34, 14, 12, 2);

            // Échelle de meunier vers la chambre du haut, la trappe ouverte ; les pots et pinceaux de Camille dessous.
            cv.Piece(Box(242, 8, 283, 16), C(0.09f, 0.07f, 0.07f), 1f);
            cv.Piece(Capsule(220f, 112f, 262f, 10f, 2f), WoodDark, 1.6f);
            for (int s = 0; s < 9; s++)
            {
                float t = (s + 0.5f) / 9f, sx = Mathf.Lerp(222f, 262f, t), sy = Mathf.Lerp(108f, 14f, t);
                cv.Piece(Box(sx - 1f, sy - 1.8f, sx + 18f, sy + 1.8f), Wood, 1.5f);
            }

            cv.Piece(Capsule(238f, 112f, 280f, 10f, 2.2f), WoodDark, 1.8f);
            cv.Piece(Union(Box(258, 96, 268, 110), Ellipse(263f, 96f, 5f, 1.8f)), C(0.80f, 0.82f, 0.84f), 2.5f);
            foreach ((float dx, Color tip) in new[] { (-3f, C(0.80f, 0.20f, 0.22f)), (0f, C(0.20f, 0.50f, 0.72f)), (3f, C(0.94f, 0.76f, 0.26f)) })
            {
                cv.Piece(Capsule(263f + dx * 0.5f, 94f, 263f + dx * 1.6f, 84f, 0.8f), Wood, 0.8f);
                cv.Piece(Ellipse(263f + dx * 1.6f, 82f, 1.3f, 2.2f), tip, 1f);
            }

            cv.Piece(Box(271, 86, 282, 110), Cream, 1f);   // toiles retournées contre le mur
            cv.Piece(Box(274, 90, 284, 112), Wood, 1f, (x, y, c) => x > 275 && y > 91 && y < 110 ? Darker(Cream, 0.86f) : c);

            // Tapis, panier de Flocon avec son coussin et son os.
            Rug(cv, 120f, 160f, 44f, 18f, C(0.66f, 0.24f, 0.24f), C(0.93f, 0.88f, 0.76f));
            cv.Piece(Ellipse(40f, 152f, 25f, 14f), C(0.72f, 0.54f, 0.30f), 3f, (x, y, c) => (x + y * 2) % 5 == 0 ? Darker(c, 0.75f) : y % 4 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Ellipse(40f, 149f, 19f, 9f), C(0.34f, 0.46f, 0.62f), 5f, (x, y, c) => (x / 4 + y / 4) % 2 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece(Union(Capsule(36f, 150f, 45f, 147f, 1.3f), Ellipse(35f, 149f, 1.8f, 1.6f), Ellipse(36f, 152f, 1.8f, 1.6f), Ellipse(45f, 145.6f, 1.8f, 1.6f), Ellipse(46.5f, 148f, 1.8f, 1.6f)), Cream, 1.2f);

            // Table de la fondue : caquelon sur son réchaud, pain, bols ; un banc devant, un tabouret.
            foreach (float tx in new[] { 188f, 254f }) cv.Piece(Capsule(tx, 160f, tx, 178f, 2.6f), WoodDark, 2f);
            cv.Piece(Box(180, 138, 262, 164), Wood, 3f, (x, y, c) => (y - 138) % 8 == 0 ? Darker(c, 0.76f) : (x * 3 + y * 7) % 31 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Box(206, 139, 236, 163), Cream, 1f, (x, y, c) => x == 209 || x == 232 ? C(0.80f, 0.22f, 0.22f) : c);
            cv.Piece(Ellipse(221f, 155f, 8f, 3f), metal, 2f);
            cv.Piece((x, y) => Ellipse(221f, 148f, 10f, 7f)(x, y) && y > 144, C(0.80f, 0.24f, 0.20f), 3.5f);
            cv.Piece(Capsule(230f, 148f, 238f, 146f, 1.5f), C(0.80f, 0.24f, 0.20f), 1.4f);
            cv.Piece(Ellipse(221f, 144.5f, 9.5f, 3f), C(1f, 0.86f, 0.46f), 1.2f, (x, y, c) => (x * 3 + y * 5) % 11 == 0 ? C(1f, 0.95f, 0.70f) : c);
            foreach (float fx in new[] { 216f, 225f }) cv.Piece(Capsule(fx, 144f, fx + (fx < 221f ? -5f : 5f), 134f, 0.7f), C(0.80f, 0.82f, 0.86f), 0.7f);
            cv.Piece(Ellipse(193f, 149f, 8f, 4.5f), C(0.82f, 0.56f, 0.28f), 3.5f, (x, y, c) => (x - 186) % 4 == 0 ? Darker(c, 1.25f) : c);
            cv.Piece(Ellipse(250f, 150f, 5.5f, 3.2f), C(0.50f, 0.66f, 0.84f), 2f, (x, y, c) => Ellipse(250f, 149.5f, 3.8f, 1.8f)(x, y) ? Cream : c);
            foreach (float bx in new[] { 196f, 246f }) cv.Piece(Capsule(bx, 184f, bx, 194f, 2f), WoodDark, 1.6f);
            cv.Piece(Box(186, 178, 256, 187), Darker(Wood, 0.92f), 2.5f);
        }
    }
}
