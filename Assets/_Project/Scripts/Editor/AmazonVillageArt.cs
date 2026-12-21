using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure la famille du fleuve Amazone, en volume (32 px par case) : le potager flottant d'Iara, un radeau de
    /// troncs amarré au bord, qui se remplit commande après commande (<see cref="Garden"/> : rien, manioc, piments, fleurs et
    /// fruit de la passion, papayer), et les colibris qui le visitent une fois fini. Y depuis le haut.
    /// </summary>
    public static class AmazonVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.14f, 0.10f, 0.06f);
        private static readonly Color Log = C(0.56f, 0.40f, 0.24f);
        private static readonly Color Plank = C(0.66f, 0.48f, 0.28f);
        private static readonly Color Soil = C(0.30f, 0.19f, 0.12f);
        private static readonly Color Leaf = C(0.30f, 0.62f, 0.26f);
        private static readonly Color LeafDark = C(0.18f, 0.44f, 0.20f);

        /// <summary>Étapes du potager : 0 = radeau nu, 4 = fini.</summary>
        public const int Stages = 5;

        public const int GardenWidth = 112;
        public const int GardenHeight = 112;

        /// <summary>Le pied du radeau, au ras de l'eau.</summary>
        public static readonly Vector2 GardenPivot = new Vector2(0.5f, 10f / GardenHeight);

        /// <summary>
        /// Le radeau-potager 112×112 à l'étape <paramref name="stage"/> ; <paramref name="frame"/> (0 à 3) balance doucement
        /// les plantes au vent.
        /// </summary>
        public static Color[,] Garden(int stage, int frame)
        {
            var cv = new VolumeCanvas(GardenWidth, GardenHeight);
            float sway = Mathf.Sin(frame * Mathf.PI * 0.5f) * 1.2f;

            // Le radeau : sept troncs de buriti liés par trois cordes, la tranche des troncs devant.
            for (int i = 0; i < 7; i++)
            {
                float y = 62f + i * 5.6f;
                cv.Piece(Capsule(6f, y, 106f, y, 3.2f), Darker(Log, 0.92f + (i % 2) * 0.1f), 3f,
                    (x, py, c) => (x * 3 + i * 7) % 23 == 0 ? Darker(c, 0.8f) : c);
            }

            foreach (float x in new[] { 16f, 56f, 96f })
            {
                cv.Piece(Box(x - 2f, 58f, x + 2f, 101f), C(0.80f, 0.70f, 0.46f), 1.5f, (px, py, c) => py % 3 == 0 ? Darker(c, 0.75f) : c);
            }

            // Deux bacs de terre en planches.
            void Bed(float x0, float x1)
            {
                cv.Piece(Box(x0, 60f, x1, 88f), Plank, 2f, (x, y, c) => (int)(y - 60f) % 7 == 0 ? Darker(c, 0.8f) : c);
                cv.Piece(Box(x0 + 3f, 63f, x1 - 3f, 84f), Soil, 1.5f, (x, y, c) => (int)(y - 63f) % 5 == 0 ? Darker(c, 0.78f) : (x * 7 + y * 5) % 17 == 0 ? Darker(c, 1.2f) : c);
            }

            Bed(8f, 52f);
            Bed(60f, 104f);

            if (stage == 0)
            {
                // Un arrosoir et un sac de graines : tout reste à faire.
                cv.Piece(Union(Ellipse(92f, 94f, 6f, 5f), Capsule(97f, 92f, 103f, 87f, 1.3f)), C(0.40f, 0.58f, 0.62f), 4f);
                cv.Piece(Capsule(88f, 89f, 95f, 89f, 1f), C(0.30f, 0.44f, 0.48f), 1f);
                cv.Piece(Ellipse(22f, 94f, 5f, 5.5f), C(0.84f, 0.74f, 0.52f), 4f, (x, y, c) => y < 91 ? Darker(c, 0.86f) : c);
                return cv.Finish(Ink, 0.5f);
            }

            // Manioc : tiges rouges, bouquets de feuilles palmées en étoile, à des hauteurs variées.
            float grow = stage == 1 ? 0.4f : stage == 2 ? 0.75f : 1f;
            void Palm(float cx, float cy, float len, float w)
            {
                for (int f = 0; f < 7; f++)
                {
                    float a = f / 7f * Mathf.PI * 2f + 0.3f;
                    cv.Piece(Capsule(cx, cy, cx + Mathf.Cos(a) * len, cy + Mathf.Sin(a) * len * 0.6f, w), f % 2 == 0 ? Leaf : LeafDark, 1.4f);
                }
            }

            foreach ((float x, float h) in new[] { (14f, 20f), (24f, 26f), (34f, 18f), (44f, 24f) })
            {
                float top = 76f - h * grow;
                float s = sway * grow;
                cv.Piece(Capsule(x, 77f, x + s, top, 0.9f), C(0.64f, 0.24f, 0.20f), 0.9f);
                if (stage == 1)
                {
                    Palm(x + s, top, 3.2f, 0.9f);
                    continue;
                }

                cv.Piece(Capsule(x + s * 0.6f, top + h * grow * 0.45f, x + s * 0.6f + 4f, top + h * grow * 0.3f, 0.7f), C(0.64f, 0.24f, 0.20f), 0.7f);
                Palm(x + s * 0.6f + 4.5f, top + h * grow * 0.3f, 4.5f, 1.2f);
                Palm(x + s, top, 6f, 1.4f);
            }

            if (stage >= 2)
            {
                // Piments : petits buissons chargés de rouges et de jaunes.
                foreach ((float x, float y) in new[] { (70f, 72f), (84f, 70f), (97f, 73f) })
                {
                    cv.Piece(Ellipse(x + sway * 0.5f, y, 7f, 6f), LeafDark, 4f, (px, py, c) => (px + py) % 4 == 0 ? Leaf : c);
                    int n = 0;
                    foreach ((float dx, float dy) in new[] { (-4f, -2f), (3f, -3f), (-1f, 2f), (4f, 2f), (0f, -5f) })
                    {
                        cv.Piece(Capsule(x + dx + sway * 0.5f, y + dy, x + dx + 0.5f + sway * 0.5f, y + dy + 3f, 1.1f), n++ % 2 == 0 ? C(0.88f, 0.16f, 0.12f) : C(0.98f, 0.78f, 0.18f), 1f);
                    }
                }
            }

            if (stage >= 3)
            {
                // Treille de bambou et fruit de la passion, fleurs dans des pots au bord.
                cv.Piece(Union(Capsule(64f, 86f, 64f, 40f, 1.2f), Capsule(100f, 86f, 100f, 40f, 1.2f), Capsule(63f, 42f, 101f, 42f, 1.2f)),
                    C(0.78f, 0.70f, 0.36f), 1.2f);
                for (int i = 0; i < 9; i++)
                {
                    float x = 66f + i * 4.2f, y = 43f + Mathf.Sin(i * 1.7f) * 2f + sway * 0.4f;
                    cv.Piece(Ellipse(x, y, 3.2f, 2.4f), i % 2 == 0 ? Leaf : LeafDark, 2f);
                }

                foreach (float x in new[] { 70f, 86f, 95f })
                {
                    cv.Piece(Ellipse(x, 48f, 2.6f, 3f), C(0.46f, 0.20f, 0.42f), 2.5f);   // fruits violets
                }

                foreach ((float x, Color petal) in new[] { (77f, C(0.96f, 0.96f, 0.98f)), (91f, C(0.96f, 0.96f, 0.98f)) })
                {
                    cv.Piece(Ellipse(x, 44f, 3f, 2.2f), petal, 1.5f);
                    cv.Dot((int)x, 44, C(0.50f, 0.26f, 0.60f));
                }

                foreach ((float x, Color petal) in new[] { (28f, C(0.98f, 0.56f, 0.12f)), (40f, C(0.94f, 0.40f, 0.58f)), (100f, C(0.98f, 0.56f, 0.12f)) })
                {
                    cv.Piece(Box(x - 4f, 88f, x + 4f, 97f), C(0.74f, 0.38f, 0.24f), 2.5f);
                    for (int k = 0; k < 4; k++)
                    {
                        float a = k * Mathf.PI * 0.5f + frame * 0.1f;
                        cv.Piece(Ellipse(x + Mathf.Cos(a) * 2.4f + sway * 0.3f, 85f + Mathf.Sin(a) * 1.8f, 2.2f, 1.8f), petal, 1.5f);
                    }

                    cv.Dot((int)(x + sway * 0.3f), 85, C(0.98f, 0.86f, 0.30f));
                }
            }

            if (stage >= 4)
            {
                // Papayer dans un tonneau, au milieu : tronc fin, papayes en grappe, couronne de grandes feuilles.
                float tx = 56f + sway;
                cv.Piece(Box(50f, 74f, 62f, 92f), C(0.54f, 0.34f, 0.18f), 3f, (x, y, c) => (int)(y - 74f) % 6 == 0 ? Darker(c, 0.7f) : c);
                cv.Piece(Capsule(56f, 78f, tx, 26f, 2.2f), C(0.66f, 0.60f, 0.44f), 2f, (x, y, c) => y % 5 == 0 ? Darker(c, 0.82f) : c);
                foreach ((float dx, float dy, Color fruit) in new[] { (-3f, 32f, C(0.40f, 0.62f, 0.24f)), (3f, 33f, C(0.96f, 0.62f, 0.18f)), (0f, 37f, C(0.54f, 0.68f, 0.22f)) })
                {
                    cv.Piece(Ellipse(tx + dx, dy, 2.6f, 3.6f), fruit, 2.5f);
                }

                for (int k = 0; k < 7; k++)
                {
                    float a = Mathf.PI * (-0.05f + 1.1f * k / 6f);
                    float ex = tx - Mathf.Cos(a) * 20f, ey = 22f - Mathf.Sin(a) * 9f + (k == 0 || k == 6 ? 7f : 0f);
                    cv.Piece(Capsule(tx, 25f, ex, ey, 1f), C(0.52f, 0.62f, 0.30f), 1f);
                    cv.Piece(Ellipse(ex, ey, 7f, 3.6f), k % 2 == 0 ? Leaf : LeafDark, 3f, (x, y, c) => Mathf.Abs(x - ex) < 0.6f ? Darker(c, 1.25f) : c);
                }
            }

            return Ripple(cv.Finish(Ink, 0.5f), frame);
        }

        /// <summary>Rides claires en pointillés autour du pied du radeau, qui tournent d'une image à l'autre.</summary>
        private static Color[,] Ripple(Color[,] p, int frame)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            for (int i = 0; i < 160; i++)
            {
                if (((i + frame * 2) / 4) % 2 == 0) continue;
                float a = i / 160f * Mathf.PI * 2f;
                int x = Mathf.RoundToInt(56f + Mathf.Cos(a) * 56f), yTop = Mathf.RoundToInt(98f + Mathf.Sin(a) * 9f);
                if (Mathf.Sin(a) < 0.15f || x < 0 || x >= w) continue;
                int y = h - 1 - yTop;
                if (y >= 0 && y < h && p[x, y].a < 0.1f) p[x, y] = new Color(0.90f, 0.86f, 0.70f, 0.55f);
            }

            return p;
        }

        /// <summary>Colibri 24×20 de profil, bec vers la droite : 4 images d'ailes qui battent.</summary>
        public static Color[,] Hummingbird(int frame)
        {
            var cv = new VolumeCanvas(24, 20);
            Color body = C(0.20f, 0.66f, 0.46f), throat = C(0.92f, 0.20f, 0.40f), wing = C(0.80f, 0.92f, 0.88f, 0.75f);
            float up = frame % 2 == 0 ? -6f : 2f;
            cv.Piece(Capsule(10f, 11f, 4f, 15f, 1.6f), Darker(body, 0.7f), 1.2f);   // queue
            cv.Piece(Ellipse(11f, 11f, 4.4f, 3f), body, 2.5f);
            cv.Piece(Ellipse(15f, 9f, 2.6f, 2.4f), body, 2f);
            cv.Piece(Ellipse(14.6f, 11.4f, 1.8f, 1.2f), throat, 1f);
            cv.Piece(Capsule(17f, 9f, 23f, 10f, 0.4f), C(0.12f, 0.10f, 0.10f), 0.4f);
            cv.Dot(16, 8, C(0.05f, 0.04f, 0.04f));
            cv.Piece(Ellipse(10f, 10f + up * 0.6f, 2.4f, 4.6f), wing, 1f, null, 0f);
            return cv.Finish(Ink, 0.4f);
        }

        public static readonly Vector2 HummingbirdPivot = new Vector2(0.5f, 0.5f);
    }
}
