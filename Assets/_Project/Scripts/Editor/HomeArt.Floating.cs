using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La maison flottante verte de la baie d'Ha Long (modèle <see cref="Floating"/>) : murs de planches vertes, cuisine au charbon de
    /// bois, fenêtre sur les pitons, guirlande de lanternes, hamacs de Nam et Linh, cerf-volant en chantier, table basse du dîner,
    /// et la trappe ouverte sur la mer avec les poissons sous le plancher.
    /// </summary>
    public static partial class HomeArt
    {
        /// <summary>Maison flottante de Nam et Linh.</summary>
        public const int Floating = 6;

        /// <summary>Les braises, la vapeur de la soupe, l'eau et les poissons dans la trappe (animés).</summary>
        private static void FloatingLife(VolumeCanvas cv, int frame, bool steam = true)
        {
            float turn = frame * Mathf.PI * 2f / FastFrames;
            cv.Piece(Box(23, 94, 43, 107), C(0.14f, 0.07f, 0.06f), 1f, (x, y, c) =>
            {
                float top = 101f - 3f * Mathf.Sin(x * 0.7f + turn) - 2f * Mathf.Sin(x * 1.6f - turn);
                return y < top ? c : y > top + 4f ? C(1f, 0.84f, 0.40f) : C(0.96f, 0.46f, 0.16f);
            }, 0.5f);
            for (int k = 0; steam && k < 3; k++)
            {
                float t = (k + frame / (float)FastFrames) / 3f, r = 1.6f + t * 1.8f;
                if (t < 0.9f) cv.Piece(Ellipse(33f + Mathf.Sin(t * 5f) * 2f, 60f - t * 14f, r, r * 0.8f), Color.Lerp(C(0.97f, 0.97f, 0.95f), C(0.62f, 0.76f, 0.60f), t), 2f);
            }

            // La trappe : l'eau verte de la baie, ses reflets, trois poissons qui tournent.
            cv.Piece(Box(40, 137, 88, 167), C(0.10f, 0.42f, 0.42f), 0.5f, (x, y, c) =>
            {
                if (y < 141) return Darker(c, 0.6f);
                float wave = Mathf.Sin(x * 0.32f + turn) + Mathf.Sin(y * 0.8f - x * 0.1f + turn);
                return wave > 1.45f ? C(0.50f, 0.82f, 0.74f) : wave < -1.2f ? Darker(c, 0.86f) : c;
            });
            void Fish(float x, float y, float way, Color skin)
            {
                cv.Piece(Union(Ellipse(x, y, 5.5f, 2.6f), Capsule(x - way * 5f, y, x - way * 8f, y - 2f, 1f), Capsule(x - way * 5f, y, x - way * 8f, y + 2f, 1f)), skin, 1.8f);
                cv.Dot(Mathf.RoundToInt(x + way * 3f), Mathf.RoundToInt(y - 1f), C(0.10f, 0.08f, 0.10f));
            }

            float sway = Mathf.Sin(turn) * 2f;
            Fish(54f + sway, 148f, 1f, C(0.96f, 0.56f, 0.24f));
            Fish(74f - sway, 154f, -1f, C(0.94f, 0.80f, 0.40f));
            Fish(57f + sway * 0.5f, 161f, 1f, C(0.80f, 0.86f, 0.90f));
        }

        private static void FloatingHome(VolumeCanvas cv)
        {
            Color wall = C(0.50f, 0.68f, 0.48f), bamboo = C(0.80f, 0.70f, 0.40f), clay = C(0.74f, 0.42f, 0.28f), red = C(0.86f, 0.22f, 0.17f);
            Color blue = C(0.24f, 0.48f, 0.72f), metal = C(0.30f, 0.31f, 0.34f), straw = C(0.90f, 0.80f, 0.54f);
            BackWall(cv, wall, (x, y, c) =>
            {
                int plank = x / 12;
                if (x % 12 == 0) return Darker(c, 0.62f);
                Color k = x % 12 == 1 ? Darker(c, 1.14f) : plank % 3 == 1 ? Darker(c, 0.94f) : c;
                return (x * 7 + y * 3 + plank * 19) % 61 == 0 ? Darker(k, 0.78f) : (y + plank * 23) % 67 < 2 ? Darker(k, 0.84f) : k;
            }, WoodDark);
            Floor(cv, C(0.60f, 0.44f, 0.29f), Planks(C(0.72f, 0.56f, 0.38f), 13), 118f, 34f, new Vector2(33f, 112f), 60f);

            // Poutre de bambou et guirlande de petites lanternes.
            cv.Piece(Box(-1, -1, Width + 1, 7), bamboo, 2.5f, (x, y, c) => x % 37 < 2 ? Darker(c, 0.62f) : c);
            for (int i = 0; i < 6; i++)
            {
                float lx = 76f + i * 20f, ly = 13f + Mathf.Abs(i - 2.5f) * -0.8f + 2f;
                cv.Piece(Capsule(lx, 6f, lx, ly - 3f, 0.5f), WoodDark, 0.5f);
                cv.Piece(Ellipse(lx, ly, 4.2f, 3.8f), i % 2 == 0 ? red : C(0.98f, 0.70f, 0.26f), 2.8f, (x, y, c) => x == (int)lx ? Darker(c, 0.82f) : c);
                cv.Piece(Capsule(lx, ly + 4f, lx, ly + 7f, 0.6f), Brass, 0.6f);
            }

            // Grande fenêtre sur la baie : pitons, jonque, volets jaunes.
            ViewWindow(cv, 94, 28, 158, 64, WoodDark, false);
            bool Peak(float x, float y) =>
                y < 48f && (Mathf.Abs(x - 106f) < 3f + (y - 33f) * 0.30f && y > 33f || Mathf.Abs(x - 115f) < 4f + (y - 39f) * 0.4f && y > 39f || Mathf.Abs(x - 149f) < 4f + (y - 35f) * 0.34f && y > 35f);
            cv.Piece((x, y) => Box(94, 28, 158, 64)(x, y) && Mathf.Abs(x - 126f) > 1 && Mathf.Abs(y - 46f) > 1 && Peak(x, y), C(0.56f, 0.60f, 0.58f), 1.4f,
                (x, y, c) => (x * 3 + y * 5) % 7 < 3 && y < 45 ? C(0.36f, 0.58f, 0.32f) : c);
            cv.Piece((x, y) => y > 49f && y < 57f && (x > 133f && x < 138f || x > 139f && x < 143f && y > 51f), red, 1f, (x, y, c) => y % 3 == 0 ? Darker(c, 0.72f) : c);
            cv.Piece(Capsule(131f, 58.5f, 145f, 58.5f, 1.5f), WoodDark, 1f);
            foreach (float sx in new[] { 81f, 161f })
            {
                cv.Piece(Box(sx, 25f, sx + 10f, 67f), C(0.90f, 0.74f, 0.32f), 1.8f, (x, y, c) => y % 5 == 0 ? Darker(c, 0.74f) : c);
            }

            // Cuisine : étagère de bols et de bocaux, piments et poissons qui sèchent.
            cv.Piece(Box(10, 36, 68, 40), Wood, 1.6f);
            for (int i = 0; i < 3; i++) cv.Piece((x, y) => Ellipse(19f + i * 11f, 31f, 5f, 5f)(x, y) && y > 30f, Cream, 2f, (x, y, c) => y == 32 ? blue : c);
            for (int i = 0; i < 2; i++)
            {
                cv.Piece(Box(48f + i * 9f, 25f, 55f + i * 9f, 36f), i == 0 ? C(0.64f, 0.34f, 0.20f) : C(0.70f, 0.80f, 0.36f), 2.4f);
                cv.Piece(Box(48f + i * 9f, 22f, 55f + i * 9f, 25f), metal, 1f);
            }

            for (int i = 0; i < 4; i++)
            {
                float fx = 17f + i * 12f;
                cv.Piece(Capsule(fx, 40f, fx, 44f, 0.5f), WoodDark, 0.5f);
                if (i == 1) for (int k = 0; k < 4; k++) cv.Piece(Capsule(fx + (k % 2 == 0 ? -1.5f : 1.5f), 44f + k * 2f, fx + (k % 2 == 0 ? -2.5f : 2.5f), 48f + k * 2f, 1f), red, 1f);
                else cv.Piece(Union(Ellipse(fx, 49f, 2.3f, 5f), Capsule(fx, 54f, fx - 2f, 57f, 0.9f), Capsule(fx, 54f, fx + 2f, 57f, 0.9f)), C(0.76f, 0.70f, 0.58f), 1.6f);
            }

            // Le fourneau de terre, la marmite de soupe, la planche et les herbes.
            cv.Piece(Box(10, 80, 76, 114), clay, 3f, (x, y, c) => (y - 80) % 8 == 0 || (x + (y - 80) / 8 * 7) % 15 == 0 ? Darker(c, 0.74f) : c);
            cv.Piece(Box(8, 76, 78, 83), Darker(clay, 1.2f), 2.5f);
            cv.Piece(Box(20, 91, 46, 110), metal, 2f);
            cv.Piece(Box(19, 62, 47, 78), metal, 5f, (x, y, c) => y == 66 ? Darker(c, 1.5f) : c);
            cv.Piece(Union(Capsule(16f, 67f, 19f, 67f, 1.4f), Capsule(47f, 67f, 50f, 67f, 1.4f)), metal, 1.2f);
            cv.Piece(Ellipse(33f, 62f, 14f, 3.6f), C(0.86f, 0.62f, 0.30f), 1.2f, (x, y, c) => (x * 3 + y * 5) % 9 == 0 ? C(0.44f, 0.70f, 0.32f) : c);
            cv.Piece(Box(54, 73, 75, 78), Wood, 1.2f);
            cv.Piece(Union(Ellipse(60f, 72f, 4f, 2.4f), Ellipse(65f, 71f, 3.4f, 2.6f)), Leaf, 1.8f);
            cv.Piece(Ellipse(71f, 72f, 2.2f, 2f), C(0.62f, 0.82f, 0.32f), 1.5f);

            // L'étagère des anciens : un bâton d'encens, deux mangues, une photo.
            cv.Piece(Box(178, 50, 204, 54), WoodDark, 1.5f);
            cv.Piece(Box(181, 32, 193, 49), Brass, 1.2f, (x, y, c) => x > 182 && x < 191 && y > 33 && y < 47 ? Ellipse(187f, 39f, 2.6f, 3f)(x, y) ? C(0.80f, 0.62f, 0.48f) : y > 42 ? C(0.36f, 0.32f, 0.34f) : Cream : c);
            cv.Piece(Union(Ellipse(197f, 47.5f, 2.4f, 2f), Ellipse(201f, 47.5f, 2.4f, 2f)), C(0.98f, 0.70f, 0.24f), 1.6f);
            cv.Piece(Capsule(199f, 45f, 199f, 36f, 0.5f), red, 0.5f);
            cv.Dot(199, 35, C(1f, 0.70f, 0.30f));

            // Les hamacs, l'un au-dessus de l'autre, entre deux poteaux de bambou.
            foreach (float px in new[] { 212f, 279f }) cv.Piece(Capsule(px, 8f, px, 114f, 2.4f), bamboo, 2f, (x, y, c) => y % 19 == 0 ? Darker(c, 0.6f) : c);
            void Hammock(float y0, Color cloth, Color stripe, Color blanket)
            {
                cv.Piece((x, y) =>
                {
                    float u = (x - 245.5f) / 32f;
                    if (Mathf.Abs(u) > 1f) return false;
                    float low = y0 + 17f * (1f - u * u);
                    return y < low && y > low - 2.5f - 10f * (1f - u * u);
                }, cloth, 4f, (x, y, c) => x % 9 < 3 ? stripe : c);
                cv.Piece(Ellipse(232f, y0 + 4f, 6f, 3.4f), Cream, 2.4f);
                cv.Piece((x, y) => x > 244f && x < 264f && y > y0 + 3f + Mathf.Abs(x - 250f) * -0.1f && y < y0 + 18f - (x - 246f) * (x - 246f) * 0.012f, blanket, 2.5f);
            }

            Hammock(34f, C(0.94f, 0.86f, 0.62f), blue, red);
            Hammock(74f, C(0.94f, 0.86f, 0.62f), C(0.84f, 0.40f, 0.46f), C(0.98f, 0.76f, 0.28f));

            // Sous les hamacs : les caisses de fruits laissées par Mai.
            foreach (float bx in new[] { 222f, 248f })
            {
                for (int k = 0; k < 4; k++) cv.Piece(Ellipse(bx + 3f + k * 5.2f, 102f, 3.2f, 3f), bx < 230f ? C(0.98f, 0.70f, 0.24f) : C(0.90f, 0.28f, 0.48f), 2.2f);
                cv.Piece(Box(bx, 102, bx + 22f, 115), Wood, 1.5f, (x, y, c) => y == 106 || y == 110 ? Darker(c, 0.56f) : c);
            }

            // Le prochain cerf-volant, encore en chantier contre le mur : papier d'un côté, baguettes de l'autre, pots de couleur.
            cv.Piece((x, y) => Mathf.Abs(x - 187f) / 15f + Mathf.Abs(y - 90f) / 19f < 1f, Cream, 1.2f, (x, y, c) =>
                Mathf.Abs(x - 187f) < 1f || Mathf.Abs(y - 90f) < 1f ? WoodDark : x < 187 ? (x + y) % 9 < 5 ? red : C(0.98f, 0.72f, 0.28f) : c);
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Ellipse(187f + s * 5f, 84f, 3f, 3f), Color.white, 1f);
                cv.Piece(Ellipse(187f + s * 5f, 85f, 1.2f, 1.4f), C(0.10f, 0.08f, 0.10f), 0.6f);
            }

            for (int i = 0; i < 3; i++)
            {
                Color paint = i == 0 ? red : i == 1 ? blue : C(0.98f, 0.76f, 0.28f);
                cv.Piece(Box(166f + i * 8f, 109f, 172f + i * 8f, 116f), Cream, 1.6f);
                cv.Piece(Ellipse(169f + i * 8f, 109f, 3f, 1.4f), paint, 0.8f);
            }

            // La trappe et son cadre, le panneau relevé, le seau et la corde.
            cv.Piece(Box(34, 131, 94, 173), WoodDark, 2.5f, (x, y, c) => x % 15 == 0 && (y < 137 || y > 167) ? Darker(c, 0.7f) : c);
            FloatingLife(cv, 0, false);
            cv.Piece(Box(36, 121, 92, 134), Wood, 2f, (x, y, c) => (x - 36) % 11 == 0 ? Darker(c, 0.68f) : y == 127 ? Darker(c, 0.8f) : c);
            cv.Piece((x, y) => y > 150f && y < 167f && Mathf.Abs(x - 22f) < 8f - (y - 150f) * 0.15f, blue, 4f);
            cv.Piece(Ellipse(22f, 150f, 8f, 2.8f), C(0.60f, 0.84f, 0.90f), 1f);
            cv.Piece((x, y) => Ellipse(22f, 178f, 9f, 5f)(x, y) && !Ellipse(22f, 177.5f, 3.6f, 1.6f)(x, y), straw, 2.4f, (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 0.74f) : c);

            // Le dîner : une natte, la table basse, des bols de riz, une théière, des tabourets de plastique.
            cv.Piece(Box(182, 134, 270, 194), straw, 0.8f, (x, y, c) => x < 186 || x > 265 ? red : (x / 4 + y / 3) % 2 == 0 ? Darker(c, 0.92f) : c);
            foreach ((float x, float y, Color tint) in new[] { (194f, 148f, red), (258f, 150f, blue), (204f, 184f, C(0.98f, 0.72f, 0.28f)) })
            {
                foreach (float leg in new[] { -4.5f, 0f, 4.5f }) cv.Piece(Capsule(x + leg, y + 1f, x + leg * 1.35f, y + 9f - Mathf.Abs(leg) * 0.3f, 1.2f), Darker(tint, 0.74f), 1f);
                cv.Piece(Ellipse(x, y, 6.4f, 3f), tint, 1.4f);
            }

            foreach (float tx in new[] { 210f, 242f }) cv.Piece(Capsule(tx, 166f, tx, 176f, 1.8f), WoodDark, 1.6f);
            cv.Piece(Ellipse(226f, 162f, 25f, 11.5f), Wood, 3f, (x, y, c) => Mathf.Abs((x - 226f) / 25f) < 0.98f && y % 5 == 0 ? Darker(c, 0.84f) : c);
            foreach ((float x, float y) in new[] { (212f, 159f), (238f, 157f), (219f, 168f) })
            {
                cv.Piece((px, py) => Ellipse(x, y, 5f, 4.4f)(px, py) && py > y - 1f, Cream, 2f, (px, py, c) => py == (int)y + 1 ? blue : c);
                cv.Piece(Ellipse(x, y - 1f, 4.4f, 2f), Color.white, 1.4f);
            }

            cv.Piece(Union(Ellipse(228f, 157f, 5f, 4.4f), Capsule(232f, 157f, 236f, 153f, 1f), Ellipse(228f, 152f, 1.4f, 1.2f)), C(0.34f, 0.56f, 0.50f), 2.8f);
            cv.Piece(Ellipse(239f, 167f, 6.5f, 2.8f), Cream, 1f);
            cv.Piece(Union(Ellipse(239f, 166f, 4.2f, 1.6f), Capsule(242f, 166f, 245f, 164.5f, 0.8f)), C(0.80f, 0.52f, 0.26f), 1.2f);
        }
    }
}
