using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La maison bleue sur pilotis du fleuve Amazone (modèle <see cref="Stilt"/>) : murs de planches peintes en bleu, plancher
    /// aux fentes qui laissent voir le fleuve, fourneau à bois et grande poêle à farine de manioc, fenêtre sur le fleuve où saute
    /// un dauphin rose, boutures d'Iara sur le rebord, hamac de Seu Raimundo, son arc et une écaille de pirarucu au mur, les
    /// dessins de colibris de Cauã et sa pirogue en bois, le perroquet sur son perchoir.
    /// </summary>
    public static partial class HomeArt
    {
        /// <summary>Maison bleue d'Iara, Seu Raimundo et Cauã.</summary>
        public const int Stilt = 8;

        private static readonly Color StiltBlue = C(0.38f, 0.66f, 0.70f);
        private static readonly Color Copper = C(0.80f, 0.46f, 0.24f);
        private static readonly Color Farinha = C(0.96f, 0.84f, 0.50f);

        /// <summary>Les braises sous la poêle, la farine qui grille et fume (calque rapide).</summary>
        private static void StiltFire(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / FastFrames;
            cv.Piece(Box(22, 96, 50, 108), C(0.14f, 0.07f, 0.06f), 1f, (x, y, c) =>
            {
                float top = 102f - 3f * Mathf.Sin(x * 0.7f + turn) - 2f * Mathf.Sin(x * 1.5f - turn);
                return y < top ? c : y > top + 3.5f ? C(1f, 0.84f, 0.40f) : C(0.96f, 0.46f, 0.16f);
            }, 0.5f);
            // La farine, remuée : ses grains se déplacent dans la poêle.
            cv.Piece(Ellipse(44f, 80f, 26f, 4.4f), Farinha, 1f, (x, y, c) => (x * 3 + y * 7 + frame * 5) % 11 == 0 ? Darker(c, 0.84f) : (x + frame * 2) % 13 == 0 ? Darker(c, 1.08f) : c);
            for (int k = 0; k < 3; k++)
            {
                float t = ((k + frame / (float)FastFrames) % 3f) / 3f, r = 1.6f + t * 2f;
                if (t < 0.9f) cv.Piece(Ellipse(30f + k * 13f + Mathf.Sin(t * 5f + k) * 2f, 72f - t * 18f, r, r * 0.8f), Color.Lerp(C(0.97f, 0.96f, 0.92f), C(0.70f, 0.74f, 0.72f), t), 2f);
            }
        }

        /// <summary>Le dauphin rose qui saute dans la fenêtre, et le perroquet qui hoche la tête (calque lent).</summary>
        private static void StiltSlow(VolumeCanvas cv, int frame)
        {
            Color pink = C(0.94f, 0.62f, 0.66f);
            if (frame >= 1 && frame <= 4)
            {
                float u = (frame - 1) / 3f;                                    // 0 : il sort de l'eau, 1 : il replonge
                float dx = 108f + u * 34f, dy = 45f - Mathf.Sin(u * Mathf.PI) * 9f, tilt = (u - 0.5f) * 1.4f;
                System.Func<float, float, bool> inWindow = (x, y) => x > 95 && x < 157 && y > 29 && y < 47.5f && Mathf.Abs(x - 126f) > 1f && Mathf.Abs(y - 46f) > 1f;
                cv.Piece((x, y) => inWindow(x, y) && Ellipse(dx, dy, 7f, 2.6f)(x + 0f, y - (x - dx) * tilt * 0.5f), pink, 2f);
                cv.Piece((x, y) => inWindow(x, y) && Capsule(dx + 6f, dy + 3f * tilt, dx + 10f, dy + 5f * tilt, 0.9f)(x, y), pink, 1f);   // le long bec
                cv.Piece((x, y) => inWindow(x, y) && Ellipse(dx - 2f, dy - 2.4f, 1.6f, 1.6f)(x, y), Darker(pink, 0.86f), 1f);
                if (frame == 1 || frame == 4) cv.Piece((x, y) => inWindow(x, y) && Ellipse(frame == 1 ? 104f : 146f, 45.5f, 5f, 1.4f)(x, y), C(0.86f, 0.94f, 0.96f), 1f);
            }

            // Le perroquet : tête basse une image sur trois.
            bool down = frame % 3 == 1;
            Color green = C(0.24f, 0.62f, 0.26f);
            float hx = 268f, hy = down ? 129f : 127f;
            cv.Piece(Union(Ellipse(266f, 136f, 4.2f, 6f), Capsule(265f, 140f, 262f, 152f, 1.6f)), green, 2.4f, (x, y, c) => y > 145 ? C(0.20f, 0.36f, 0.80f) : y > 139 && x > 266 ? C(0.92f, 0.82f, 0.20f) : c);
            cv.Piece(Ellipse(hx, hy, 3.6f, 3.4f), green, 2f, (x, y, c) => x > hx + 1 && y > hy ? C(0.96f, 0.84f, 0.24f) : c);
            cv.Piece(Capsule(hx + 3f, hy + 0.5f, hx + 5f, hy + 2.5f, 1f), C(0.20f, 0.18f, 0.18f), 0.8f);
            cv.Dot(Mathf.RoundToInt(hx + 1f), Mathf.RoundToInt(hy - 1f), C(0.06f, 0.05f, 0.05f));
        }

        private static void StiltHome(VolumeCanvas cv)
        {
            Color red = C(0.86f, 0.24f, 0.20f), yellow = C(0.98f, 0.78f, 0.26f), green = C(0.30f, 0.62f, 0.32f), straw = C(0.86f, 0.74f, 0.48f);
            BackWall(cv, StiltBlue, (x, y, c) =>
            {
                int plank = x / 14;
                if (x % 14 == 0) return Darker(c, 0.66f);
                Color k = x % 14 == 1 ? Darker(c, 1.12f) : plank % 3 == 2 ? Darker(c, 0.94f) : c;
                // La peinture s'écaille par endroits : le bois apparaît.
                bool chip = (x * 13 + y * 7 + plank * 31) % 97 < 2 || ((x + plank * 5) % 23 < 3 && (y + plank * 11) % 41 < 2);
                return chip ? C(0.64f, 0.48f, 0.30f) : k;
            }, WoodDark);
            // Plancher sur pilotis : entre les lames, de fines fentes où brille le fleuve.
            Floor(cv, C(0.62f, 0.46f, 0.30f), (x, y, c) =>
            {
                Color p = Planks(C(0.74f, 0.58f, 0.40f), 14)(x, y, c);
                return (y - WallBottom) % 14 == 0 && (x * 5 + y) % 37 < 9 ? C(0.36f, 0.30f, 0.20f) : p;
            }, 124f, 32f, new Vector2(36f, 110f), 56f);

            // Poutre du toit et feuilles de palmier qui dépassent entre les chevrons.
            cv.Piece(Box(-1, -1, Width + 1, 7), WoodDark, 2.5f, (x, y, c) => x % 41 < 2 ? Darker(c, 0.6f) : c);
            for (int i = 0; i < 9; i++) cv.Piece(Capsule(14f + i * 33f, 6f, 22f + i * 33f, 11f + (i % 3), 1.4f), straw, 1.5f);

            // ---------- La cuisine : fourneau à bois, grande poêle à farine, étagère, régime de bananes ----------
            cv.Piece(Box(12, 50, 76, 54), Wood, 1.6f);
            for (int i = 0; i < 4; i++)
            {
                float jx = 17f + i * 14f;
                cv.Piece(Box(jx, 36f, jx + 10f, 50f), C(0.82f, 0.90f, 0.92f, 0.85f), 2.4f, (x, y, c) => y > 41 ? (i % 2 == 0 ? Farinha : C(0.62f, 0.32f, 0.20f)) : c);
                cv.Piece(Box(jx - 0.5f, 33f, jx + 10.5f, 36f), i % 2 == 0 ? red : green, 1f);
            }

            cv.Piece(Capsule(70f, 6f, 70f, 20f, 0.5f), WoodDark, 0.5f);
            for (int k = 0; k < 9; k++)
            {
                float a = k * 0.7f, bx = 70f + Mathf.Cos(a) * (3f + k * 0.4f), by = 22f + k * 2.2f;
                cv.Piece(Capsule(bx - 3f, by, bx + 3f, by + 3f, 1.6f), k < 4 ? yellow : C(0.78f, 0.80f, 0.30f), 1.8f);
            }

            // Le fourneau de briques, sa bouche à bois, la grande poêle de cuivre et la pelle en bois.
            cv.Piece(Box(10, 82, 80, 114), C(0.74f, 0.40f, 0.28f), 3f, (x, y, c) => (y - 82) % 7 == 0 || (x + (y - 82) / 7 * 9) % 16 == 0 ? Darker(c, 0.72f) : c);
            cv.Piece(Box(8, 79, 82, 85), Darker(C(0.74f, 0.40f, 0.28f), 1.15f), 2.5f);
            cv.Piece(Box(20, 94, 52, 110), C(0.12f, 0.08f, 0.07f), 1.5f);
            cv.Piece(Ellipse(44f, 80f, 30f, 6.4f), Copper, 2.5f, (x, y, c) => y < 78 ? Darker(c, 1.2f) : c);
            StiltFire(cv, 0);
            cv.Piece(Union(Capsule(58f, 74f, 72f, 60f, 1.3f), Ellipse(57f, 76f, 4f, 2.4f)), Wood, 1.5f);
            foreach (float lx in new[] { 56f, 68f }) cv.Piece(Capsule(lx, 108f, lx + 10f, 104f, 2f), C(0.50f, 0.34f, 0.20f), 2f, (x, y, c) => x == (int)lx + 1 ? C(0.86f, 0.76f, 0.56f) : c);

            // Sacs de farine contre le fourneau.
            foreach ((float sx, float sy) in new[] { (88f, 102f), (96f, 108f) })
            {
                cv.Piece(Union(Ellipse(sx, sy, 7f, 8f), Capsule(sx - 3f, sy - 8f, sx + 3f, sy - 9f, 1.4f)), C(0.90f, 0.86f, 0.74f), 3f, (x, y, c) => Mathf.Abs(y - sy) < 2f ? C(0.72f, 0.30f, 0.24f) : c);
            }

            // ---------- La fenêtre sur le fleuve, les volets bleus, les boutures d'Iara sur le rebord ----------
            cv.Piece(Box(94, 28, 158, 64), WoodDark, 1.5f);
            cv.Piece(Box(96, 30, 156, 62), C(0.62f, 0.82f, 0.90f), 0.4f, (x, y, c) =>
            {
                if (Mathf.Abs(x - 126f) <= 1f || Mathf.Abs(y - 46f) <= 1f) return WoodDark;
                if (y < 44 - (x % 29 < 14 ? 2 : 0) && y > 36 + Mathf.Sin(x * 0.3f) * 2f) return (x * 3 + y) % 5 == 0 ? C(0.18f, 0.40f, 0.20f) : C(0.24f, 0.50f, 0.26f);   // la forêt en face
                if (y >= 44) return (x + y * 3) % 17 == 0 ? C(0.82f, 0.70f, 0.48f) : C(0.66f, 0.52f, 0.34f);                                                 // l'eau brune du fleuve
                return Color.Lerp(C(0.86f, 0.94f, 0.96f), c, (y - 30f) / 10f);
            }, 0.2f);
            foreach (float sx in new[] { 82f, 160f })
            {
                cv.Piece(Box(sx, 26f, sx + 11f, 66f), Darker(StiltBlue, 0.86f), 1.8f, (x, y, c) => y % 5 == 0 ? Darker(c, 0.74f) : c);
            }

            cv.Piece(Box(90, 64, 162, 69), Wood, 1.6f);
            for (int i = 0; i < 5; i++)
            {
                float px = 99f + i * 14f;
                cv.Piece(Box(px - 4f, 56f, px + 4f, 64f), C(0.72f, 0.74f, 0.76f), 2f, (x, y, c) => y == 59 ? (i % 2 == 0 ? red : yellow) : c);   // vieilles boîtes de conserve
                float grow = 3f + (i % 3) * 2f;
                cv.Piece(Union(Capsule(px, 56f, px, 56f - grow, 0.6f), Ellipse(px - 2.5f, 54f - grow, 2.6f, 1.6f), Ellipse(px + 2.5f, 55f - grow, 2.6f, 1.6f)), green, 1.5f);
            }

            // ---------- Le mur de Seu Raimundo : arc et flèches, écaille de pirarucu, vieux filet ----------
            cv.Piece(Union(Capsule(176f, 22f, 182f, 44f, 1.2f), Capsule(182f, 44f, 176f, 66f, 1.2f)), C(0.46f, 0.26f, 0.14f), 1.6f);
            cv.Piece(Capsule(176f, 22f, 176f, 66f, 0.4f), Cream, 0.4f);
            foreach (float ax in new[] { 186f, 190f })
            {
                cv.Piece(Capsule(ax, 20f, ax + 2f, 68f, 0.5f), C(0.70f, 0.56f, 0.34f), 0.5f);
                cv.Piece(Union(Capsule(ax + 2f, 66f, ax, 70f, 0.8f), Capsule(ax + 2f, 66f, ax + 4f, 70f, 0.8f)), red, 0.8f);
            }

            // L'écaille géante, bordée de rouge, accrochée comme un trophée.
            cv.Piece(Ellipse(208f, 38f, 10f, 13f), C(0.90f, 0.86f, 0.78f), 2.4f, (x, y, c) =>
            {
                float d = new Vector2((x - 208f) / 10f, (y - 38f) / 13f).magnitude;
                if (d > 0.78f && y > 36) return C(0.76f, 0.24f, 0.20f);
                return (int)(d * 9f) % 2 == 0 ? c : Darker(c, 0.9f);
            });
            cv.Piece(Capsule(208f, 22f, 208f, 25f, 0.5f), WoodDark, 0.5f);

            cv.Piece((x, y) => x > 222 && x < 262 && y > 14 && y < 58 && ((x + y) % 7 == 0 || (x - y + 70) % 7 == 0) && y < 58 - Mathf.Abs(x - 242) * 0.4f, C(0.86f, 0.80f, 0.62f), 0.6f);
            cv.Piece(Capsule(222f, 14f, 262f, 14f, 1.2f), WoodDark, 1f);
            foreach (float fx in new[] { 230f, 244f, 254f }) cv.Piece(Ellipse(fx, 40f + (fx % 3) * 3f, 2.4f, 2.4f), C(0.96f, 0.62f, 0.24f), 2f);

            // ---------- Les dessins de colibris de Cauã, épinglés au mur ----------
            for (int i = 0; i < 3; i++)
            {
                float dx = 196f + i * 22f, dy = 64f + (i % 2) * 3f;
                cv.Piece(Box(dx, dy, dx + 16f, dy + 12f), Cream, 0.8f);
                cv.Dot(Mathf.RoundToInt(dx + 8f), Mathf.RoundToInt(dy + 1f), red);
                cv.Piece(Union(Ellipse(dx + 7f, dy + 7f, 3.4f, 2f), Capsule(dx + 10f, dy + 6f, dx + 14f, dy + 5f, 0.4f)), i == 1 ? C(0.80f, 0.30f, 0.60f) : C(0.20f, 0.62f, 0.44f), 0.6f);
                cv.Piece(Ellipse(dx + 6f, dy + 4f, 1.6f, 2.4f), C(0.60f, 0.78f, 0.86f), 0.4f);
            }

            // ---------- Le hamac rayé de Seu Raimundo, entre deux poteaux ----------
            foreach (float px in new[] { 202f, 282f }) cv.Piece(Capsule(px, 8f, px, 116f, 2.6f), WoodDark, 2f, (x, y, c) => y % 23 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece((x, y) =>
            {
                float u = (x - 242f) / 37f;
                if (Mathf.Abs(u) > 1f) return false;
                float low = 84f + 20f * (1f - u * u);
                return y < low && y > low - 3f - 9f * (1f - u * u);
            }, C(0.94f, 0.86f, 0.62f), 4f, (x, y, c) => x % 12 < 3 ? red : x % 12 < 5 ? yellow : x % 12 < 7 ? green : c);
            foreach (float s in new[] { -1f, 1f })
            {
                for (int k = 0; k < 3; k++) cv.Piece(Capsule(242f + s * 39f, 82f, 242f + s * (37f - k * 2f), 84f + k * 2f, 0.4f), Cream, 0.4f);
            }

            cv.Piece(Ellipse(222f, 88f, 6f, 3.4f), Cream, 2.4f);   // son oreiller
            cv.Piece(Box(252, 70, 266, 74), C(0.88f, 0.86f, 0.80f), 1.4f);   // un chapeau de paille posé dessus
            cv.Piece(Ellipse(259f, 70f, 5f, 3.5f), straw, 2f);

            // Le perchoir du perroquet (lui, il est dans le calque lent).
            cv.Piece(Union(Capsule(266f, 152f, 266f, 196f, 1.4f), Capsule(256f, 152f, 274f, 152f, 1.2f), Capsule(258f, 196f, 274f, 196f, 1.6f)), WoodDark, 1.4f);
            StiltSlow(cv, 0);

            // ---------- Au sol : panier de fruits, pirogue en bois de Cauã, caisses de boutures, arrosoir ----------
            cv.Piece(Union(Ellipse(36f, 182f, 22f, 8f), Box(14, 168, 58, 182)), straw, 2.5f, (x, y, c) => (x / 3 + y / 2) % 2 == 0 ? Darker(c, 0.86f) : c);
            for (int k = 0; k < 7; k++) cv.Piece(Ellipse(20f + k * 6f, 166f - (k % 2) * 3f, 3.4f, 3f), k % 3 == 0 ? C(0.36f, 0.20f, 0.40f) : k % 3 == 1 ? C(0.62f, 0.44f, 0.24f) : C(0.98f, 0.62f, 0.20f), 2.2f);

            cv.Piece((x, y) => Ellipse(84f, 198f, 18f, 4.6f)(x, y) && y > 194f, C(0.52f, 0.32f, 0.18f), 2.5f, (x, y, c) => y < 197 ? C(0.70f, 0.50f, 0.30f) : c);
            cv.Piece(Capsule(76f, 192f, 94f, 199f, 0.7f), C(0.80f, 0.64f, 0.40f), 0.8f);   // la pagaie

            for (int i = 0; i < 2; i++)
            {
                float bx = 212f + i * 30f;
                cv.Piece(Box(bx, 182, bx + 26f, 200), Wood, 1.6f, (x, y, c) => y == 188 || y == 194 ? Darker(c, 0.6f) : c);
                for (int k = 0; k < 4; k++)
                {
                    float px = bx + 4f + k * 6f;
                    cv.Piece(Union(Capsule(px, 182f, px, 175f - (k % 2) * 2f, 0.6f), Ellipse(px - 2f, 175f - (k % 2) * 2f, 2.2f, 1.4f), Ellipse(px + 2f, 176f - (k % 2) * 2f, 2.2f, 1.4f)), green, 1.4f);
                }
            }

            cv.Piece(Union(Box(188, 188, 202, 200), Capsule(202f, 192f, 210f, 186f, 1.2f), Capsule(188f, 188f, 184f, 184f, 1f)), C(0.36f, 0.58f, 0.70f), 2.2f);
        }
    }
}
