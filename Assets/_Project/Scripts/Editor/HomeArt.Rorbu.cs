using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le rorbu rouge d'Ingrid et Sander, dans les fjords (modèle <see cref="RorbuHome"/>) : murs de pin clair, poêle en fonte et
    /// cafetière, table aux gaufres en coeur, fenêtre sur le fjord où plane un aigle, lits clos superposés, ciré et suroît aux
    /// patères, flotteurs de verre dans un filet, maquette de la barque et photo du père, dessin de dragon de Sander, chaise à
    /// bascule et son tricot, coffre peint de fleurs.
    /// </summary>
    public static partial class HomeArt
    {
        /// <summary>Rorbu d'Ingrid et Sander.</summary>
        public const int RorbuHome = 9;

        private static readonly Color RorbuPine = C(0.86f, 0.74f, 0.54f);
        private static readonly Color CastIron = C(0.18f, 0.18f, 0.20f);

        /// <summary>Le feu derrière la porte du poêle, la vapeur de la cafetière, la bougie de la table (calque rapide).</summary>
        private static void RorbuFire(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / FastFrames;
            cv.Piece(Box(24, 84, 46, 98), C(0.12f, 0.07f, 0.06f), 1f, (x, y, c) =>
            {
                float top = 92f - 3f * Mathf.Sin(x * 0.8f + turn) - 1.5f * Mathf.Sin(x * 1.7f - turn);
                return y < top ? c : y > top + 3f ? C(1f, 0.86f, 0.44f) : C(0.96f, 0.48f, 0.16f);
            }, 0.5f);
            for (int k = 0; k < 3; k++)
            {
                float t = ((k + frame / (float)FastFrames) % 3f) / 3f, r = 1.4f + t * 1.6f;
                if (t < 0.9f) cv.Piece(Ellipse(44f + Mathf.Sin(t * 5f + k) * 1.5f + t * 3f, 50f - t * 16f, r, r * 0.8f), Color.Lerp(C(0.97f, 0.97f, 0.95f), C(0.80f, 0.82f, 0.84f), t), 2f, null, 0f);
            }

            float s = Mathf.Sin(frame * 2.2f);
            cv.Piece(Ellipse(150f + s * 0.4f, 84f - s * 0.3f, 1.3f, 2.3f + s * 0.4f), C(1f, 0.78f, 0.30f), 1f, (x, y, c) => y > 84 ? C(1f, 0.95f, 0.70f) : c);
        }

        /// <summary>L'aigle de mer qui plane devant la fenêtre (calque lent).</summary>
        private static void RorbuSlow(VolumeCanvas cv, int frame)
        {
            float u = frame / (float)SlowFrames, ex = 100f + u * 52f, ey = 38f + Mathf.Sin(u * Mathf.PI * 2f) * 2f;
            System.Func<float, float, bool> inWindow = (x, y) => x > 95 && x < 157 && y > 29 && y < 63 && Mathf.Abs(x - 126f) > 1f && Mathf.Abs(y - 46f) > 1f;
            Color brown = C(0.30f, 0.22f, 0.16f);
            cv.Piece((x, y) => inWindow(x, y) && (Ellipse(ex, ey, 3f, 1.4f)(x, y) || (Mathf.Abs(x - ex) < 9f && y > ey - 1.6f + Mathf.Abs(x - ex) * -0.25f && y < ey + 0.6f - Mathf.Abs(x - ex) * 0.25f)), brown, 1f, null, 0f);
            cv.Piece((x, y) => inWindow(x, y) && Ellipse(ex + 3f, ey - 0.6f, 1.4f, 1.1f)(x, y), Cream, 0.6f, null, 0f);
            cv.Piece((x, y) => inWindow(x, y) && Ellipse(ex - 3.5f, ey + 0.2f, 1.6f, 0.9f)(x, y), Cream, 0.6f, null, 0f);
        }

        private static void RorbuInside(VolumeCanvas cv)
        {
            Color red = C(0.78f, 0.20f, 0.18f), blue = C(0.24f, 0.40f, 0.66f), green = C(0.30f, 0.56f, 0.36f), yellow = C(0.96f, 0.78f, 0.24f);
            BackWall(cv, RorbuPine, (x, y, c) =>
            {
                int plank = x / 11;
                if (x % 11 == 0) return Darker(c, 0.70f);
                Color k = plank % 4 == 1 ? Darker(c, 0.95f) : plank % 4 == 3 ? Darker(c, 1.04f) : c;
                return (x * 5 + y * 3 + plank * 17) % 71 == 0 ? Darker(k, 0.72f) : ((y + plank * 29) % 53 < 2 && x % 11 > 3 && x % 11 < 7) ? Darker(k, 0.8f) : k;   // noeuds du bois
            }, C(0.50f, 0.30f, 0.20f));
            Floor(cv, C(0.56f, 0.40f, 0.26f), Planks(C(0.66f, 0.50f, 0.34f), 12), 126f, 32f, new Vector2(35f, 100f), 50f);

            // Poutre du plafond, et le poisson séché qui y pend.
            cv.Piece(Box(-1, -1, Width + 1, 7), C(0.46f, 0.30f, 0.18f), 2.5f, (x, y, c) => x % 47 < 2 ? Darker(c, 0.6f) : c);
            for (int k = 0; k < 3; k++)
            {
                float fx = 70f + k * 7f;
                cv.Piece(Capsule(fx, 6f, fx, 10f, 0.4f), WoodDark, 0.4f);
                cv.Piece(Union(Ellipse(fx, 17f, 2.4f, 7f), Capsule(fx, 23f, fx - 2f, 27f, 0.8f), Capsule(fx, 23f, fx + 2f, 27f, 0.8f)), C(0.80f, 0.72f, 0.56f), 1.4f);
            }

            // ---------- Le poêle en fonte, son tuyau, la cafetière, le panier de bûches de bouleau ----------
            cv.Piece(Box(32, 6, 38, 58), CastIron, 1.6f, (x, y, c) => y % 14 == 0 ? Darker(c, 1.4f) : c);
            cv.Piece(Union(Box(16, 58, 56, 108), Ellipse(36f, 58f, 20f, 3f)), CastIron, 3f, (x, y, c) => y == 70 || y == 100 ? Darker(c, 1.5f) : c);
            cv.Piece(Box(14, 106, 58, 112), Darker(CastIron, 1.3f), 2f);
            cv.Piece(Box(22, 82, 48, 100), Darker(CastIron, 1.5f), 1.2f);
            RorbuFire(cv, 0);
            cv.Piece(Union(Box(38, 46, 50, 58), Ellipse(44f, 46f, 6f, 2f), Capsule(50f, 50f, 54f, 46f, 1f), Capsule(36f, 49f, 36f, 55f, 1.2f)), C(0.70f, 0.72f, 0.76f), 2.4f);
            cv.Piece(Union(Box(60, 92, 82, 112), Ellipse(71f, 112f, 11f, 2.4f)), C(0.62f, 0.48f, 0.30f), 2f, (x, y, c) => (x + y) % 5 == 0 ? Darker(c, 0.8f) : c);
            for (int k = 0; k < 4; k++) cv.Piece(Ellipse(64f + k * 5f, 90f - (k % 2) * 3f, 3.4f, 3f), Cream, 2f, (x, y, c) => (x * 3 + y) % 5 == 0 ? C(0.20f, 0.18f, 0.18f) : c);

            // ---------- La fenêtre sur le fjord : falaises, neige, eau sombre ; rideaux à carreaux ----------
            cv.Piece(Box(94, 28, 158, 64), Cream, 1.5f);
            cv.Piece(Box(96, 30, 156, 62), C(0.72f, 0.84f, 0.92f), 0.4f, (x, y, c) =>
            {
                if (Mathf.Abs(x - 126f) <= 1f || Mathf.Abs(y - 46f) <= 1f) return Cream;
                float ridge = 44f - Mathf.Abs(((x * 0.9f) % 26f) - 13f) * 1.1f;
                if (y > 50f) return (x + y * 3) % 13 == 0 ? C(0.40f, 0.56f, 0.62f) : C(0.24f, 0.38f, 0.46f);
                if (y > ridge) return y < ridge + 3f ? C(0.94f, 0.96f, 0.98f) : (x * 3 + y) % 7 == 0 ? C(0.30f, 0.34f, 0.38f) : C(0.40f, 0.44f, 0.48f);
                return Color.Lerp(C(0.92f, 0.96f, 0.98f), c, (y - 30f) / 14f);
            }, 0.2f);
            foreach (float cx in new[] { 88f, 158f })
            {
                cv.Piece((x, y) => y > 24f && y < 70f && x > cx && x < cx + 10f - (y - 24f) * 0.04f, red, 2f, (x, y, c) => (x / 3 + y / 3) % 2 == 0 ? Cream : c);
            }

            cv.Piece(Capsule(84f, 24f, 172f, 24f, 1.2f), WoodDark, 1f);

            // La table aux gaufres en coeur, au fromage brun, au café ; la bougie (son feu dans le calque rapide).
            cv.Piece(Box(98, 92, 162, 98), C(0.70f, 0.52f, 0.32f), 2f);
            cv.Piece(Box(96, 86, 164, 93), Cream, 1.2f, (x, y, c) => (x / 4 + y / 4) % 2 == 0 ? C(0.92f, 0.86f, 0.80f) : c);
            foreach (float lx in new[] { 102f, 156f }) cv.Piece(Box(lx - 2f, 98f, lx + 2f, 120f), C(0.62f, 0.44f, 0.26f), 1.5f);
            cv.Piece(Ellipse(116f, 86f, 9f, 2.6f), Cream, 1.4f);
            for (int k = 0; k < 3; k++)
            {
                float wx = 112f + k * 4f;
                cv.Piece(Union(Ellipse(wx - 1.5f, 83f, 2.2f, 2f), Ellipse(wx + 1.5f, 83f, 2.2f, 2f), (x, y) => y > 83f && y < 87f && Mathf.Abs(x - wx) < 3.6f - (y - 83f)), C(0.90f, 0.70f, 0.36f), 1.4f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.82f) : c);
            }

            cv.Piece(Box(130, 80, 138, 86), C(0.62f, 0.36f, 0.20f), 1.6f);   // le fromage brun
            cv.Piece(Union(Box(141, 78, 147, 86), Capsule(147f, 80f, 149f, 83f, 0.8f)), blue, 1.6f, (x, y, c) => y == 80 ? Cream : c);
            cv.Piece(Box(148, 82, 152, 88), Cream, 1f);

            // ---------- Le mur d'Ingrid : photo du père et sa barque, maquette de Sander, ciré et suroît aux patères ----------
            cv.Piece(Box(170, 46, 206, 50), WoodDark, 1.4f);
            cv.Piece(Box(174, 22, 192, 44), C(0.60f, 0.44f, 0.24f), 1.4f, (x, y, c) =>
            {
                if (x < 176 || x > 189 || y < 24 || y > 41) return c;
                if (y > 35) return C(0.44f, 0.40f, 0.34f);
                if (Ellipse(182f, 30f, 2.6f, 3f)(x, y)) return C(0.74f, 0.66f, 0.54f);
                return C(0.82f, 0.78f, 0.66f);
            });
            cv.Piece((x, y) => Mathf.Abs(x - 199f) < 6f - (y - 40f) * 0.8f && y > 40f && y < 46f, Tar(), 1.6f);
            cv.Piece(Capsule(199f, 40f, 199f, 30f, 0.5f), WoodDark, 0.5f);
            cv.Piece((x, y) => y > 30f && y < 39f && x > 194f && x < 204f - (y - 30f) * 0.3f, Cream, 1f, (x, y, c) => (x - 194) % 4 == 0 ? red : c);

            cv.Piece(Box(170, 56, 208, 60), WoodDark, 1f);
            cv.Piece(Union(Box(174, 60, 190, 98), Ellipse(182f, 62f, 8f, 4f), Capsule(176f, 64f, 172f, 90f, 2.6f), Capsule(188f, 64f, 192f, 90f, 2.6f)), yellow, 3f, (x, y, c) => x == 182 && y > 64 ? Darker(c, 0.7f) : c);
            cv.Piece(Union(Ellipse(200f, 66f, 7f, 3f), Ellipse(200f, 63f, 4.4f, 4f)), yellow, 2.4f);

            // ---------- Les flotteurs de verre dans leur filet ----------
            cv.Piece((x, y) => x > 214 && x < 280 && y > 12 && y < 36 && ((x + y) % 5 == 0 || (x - y + 100) % 5 == 0), C(0.62f, 0.56f, 0.44f), 0.5f);
            foreach ((float gx, float gy, Color glass) in new[] { (224f, 24f, C(0.36f, 0.66f, 0.52f, 0.92f)), (240f, 22f, C(0.40f, 0.60f, 0.80f, 0.92f)), (256f, 25f, C(0.50f, 0.74f, 0.46f, 0.92f)), (271f, 22f, C(0.70f, 0.52f, 0.28f, 0.92f)) })
            {
                cv.Piece(Ellipse(gx, gy, 6f, 6f), glass, 4f, (x, y, c) => x < gx - 2 && y < gy - 2 ? Color.Lerp(c, Color.white, 0.5f) : c);
            }

            // ---------- Les lits clos superposés, rideaux à fleurs, dessin de dragon de Sander ----------
            cv.Piece(Box(214, 40, 284, 116), C(0.60f, 0.42f, 0.24f), 2.5f, (x, y, c) => (x - 214) % 14 == 0 ? Darker(c, 0.78f) : c);
            foreach ((float y0, Color blanket) in new[] { (46f, blue), (82f, red) })
            {
                cv.Piece(Box(220, y0, 278, y0 + 26f), C(0.20f, 0.14f, 0.10f), 0.8f);
                cv.Piece(Box(220, y0 + 14f, 278, y0 + 26f), blanket, 2.6f, (x, y, c) => (x / 5 + y / 5) % 2 == 0 ? Darker(c, 0.88f) : c);
                cv.Piece(Ellipse(232f, y0 + 14f, 7f, 3.4f), Cream, 2.2f);
                cv.Piece((x, y) => y > y0 - 2f && y < y0 + 24f && x > 218f && x < 228f - (y - y0) * 0.2f, Cream, 1.6f, (x, y, c) => (x * 3 + y * 5) % 11 == 0 ? red : (x * 5 + y) % 13 == 0 ? green : c);
            }

            cv.Piece(Box(216, 76, 282, 80), C(0.52f, 0.36f, 0.20f), 1.6f);
            cv.Piece(Box(242, 50, 262, 64), Cream, 0.8f);
            cv.Piece(Union(Ellipse(250f, 59f, 6f, 2f), Capsule(256f, 58f, 259f, 53f, 1f), Ellipse(259.5f, 52.5f, 2f, 1.6f)), green, 0.6f);
            cv.Piece(Union(Capsule(246f, 59f, 243f, 55f, 0.6f), Capsule(252f, 57f, 251f, 54f, 0.6f)), red, 0.4f);

            // ---------- Au sol : tapis tissé, chaise à bascule et tricot, coffre peint de fleurs ----------
            cv.Piece(Box(104, 140, 186, 176), Cream, 0.8f, (x, y, c) => ((y - 140) / 5) % 3 == 0 ? blue : ((y - 140) / 5) % 3 == 1 ? red : (x + y) % 4 == 0 ? Darker(c, 0.9f) : c);

            cv.Piece(Union(Capsule(22f, 196f, 62f, 198f, 1.6f), Capsule(24f, 190f, 58f, 194f, 1.2f)), C(0.52f, 0.34f, 0.20f), 1.6f);   // les patins
            cv.Piece(Union(Box(26, 158, 56, 186), Box(26, 138, 32, 186), Box(50, 172, 56, 194), Box(26, 172, 32, 194)), C(0.62f, 0.44f, 0.26f), 2f);
            cv.Piece(Box(28, 164, 56, 182), red, 2.6f, (x, y, c) => (x / 3 + y / 3) % 2 == 0 ? Cream : c);   // la couverture tricotée
            cv.Piece(Union(Ellipse(72f, 186f, 9f, 6f), Box(63, 180, 81, 186)), C(0.74f, 0.62f, 0.40f), 2f, (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Ellipse(69f, 180f, 3.4f, 3f), Ellipse(76f, 179f, 3f, 3f)), blue, 2f);
            cv.Piece(Union(Capsule(70f, 176f, 80f, 166f, 0.5f), Capsule(74f, 176f, 68f, 166f, 0.5f)), C(0.80f, 0.80f, 0.82f), 0.5f);

            cv.Piece(Box(212, 170, 270, 200), C(0.22f, 0.36f, 0.52f), 2.4f, (x, y, c) =>
            {
                if (y < 176) return Darker(c, 1.15f);
                // Peinture de fleurs à la norvégienne : une tige qui ondule, trois fleurs rouges à coeur jaune, des feuilles.
                float stem = 189f + Mathf.Sin((x - 214f) * 0.28f) * 3f;
                foreach (float fx in new[] { 222f, 241f, 260f })
                {
                    float fy = 188f + Mathf.Sin((fx - 214f) * 0.28f) * 3f;
                    if (Ellipse(fx, fy, 1.6f, 1.6f)(x, y)) return yellow;
                    if (Ellipse(fx, fy, 4.2f, 4f)(x, y)) return red;
                    if (Ellipse(fx + 6f, fy + 2.5f, 2.6f, 1.3f)(x, y) || Ellipse(fx - 6f, fy - 2.5f, 2.6f, 1.3f)(x, y)) return green;
                }

                return Mathf.Abs(y - stem) < 0.8f && x > 216 && x < 266 ? green : c;
            });
            cv.Piece(Box(238, 176, 244, 180), Brass, 1f);
        }

        private static Color Tar() => C(0.30f, 0.21f, 0.15f);
    }
}
