using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Intérieur de la boutique dans le style en volume (<see cref="VolumeCanvas"/>, 32 px par case) : pièce 320×224
    /// (10×7 cases, mêmes limites que <see cref="World.ShopBuilding"/> : mur du fond sur les 2,5 cases du haut) et
    /// comptoir 160×44 (5 cases, pied au même endroit). Mur en planches et lambris, poutre, deux étagères d'appâts
    /// (bocaux, boîtes, pelotes de fil), panneau des trophées, râtelier de cannes, filet aux flotteurs, lampe suspendue,
    /// tonneau d'épuisettes et plante dans les coins, parquet, tapis tressé, paillasson. y compté depuis le haut.
    /// </summary>
    public static class VolumeShopArt
    {
        public const int Width = 320;
        public const int Height = 224;
        private const int WallBottom = 80; // 4,5 cases de sol sous le mur, comme l'ancien dessin

        public const int CounterWidth = 160;
        public const int CounterHeight = 44;
        public static readonly Vector2 CounterPivot = new Vector2(0.5f, 0f);

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Wood = C(0.70f, 0.50f, 0.30f);
        private static readonly Color WoodDark = C(0.42f, 0.27f, 0.15f);
        private static readonly Color WoodLight = C(0.84f, 0.66f, 0.42f);
        private static readonly Color Teal = C(0.18f, 0.56f, 0.60f);
        private static readonly Color Gold = C(1f, 0.82f, 0.28f);
        private static readonly Color Brass = C(0.86f, 0.68f, 0.30f);
        private static readonly Color Leaf = C(0.32f, 0.62f, 0.30f);
        private static readonly Color White = C(0.97f, 0.96f, 0.92f);
        private static readonly Color Red = C(0.84f, 0.26f, 0.24f);
        private static readonly Color Rope = C(0.84f, 0.72f, 0.48f);

        public static Color[,] Interior()
        {
            var cv = new VolumeCanvas(Width, Height);

            // ---------- Mur du fond : planches verticales, poutre, lambris, plinthe ----------
            cv.Piece(Box(-1, -1, Width + 1, WallBottom - 20), C(0.88f, 0.76f, 0.54f), 1.5f, (x, y, c) =>
            {
                Color plank = (x / 16) % 2 == 0 ? c : Darker(c, 0.95f);
                if (x % 16 == 0) plank = Darker(c, 0.74f);
                if ((x * 7 + y * 3) % 37 == 0) plank = Darker(plank, 0.9f); // nœuds
                return Color.Lerp(plank, Darker(plank, 0.78f), Mathf.Clamp01((14 - y) / 14f)); // ombre sous le plafond
            });
            cv.Piece(Box(-1, -1, Width + 1, 6), WoodDark, 2f, (x, y, c) => x % 48 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece(Box(-1, WallBottom - 20, Width + 1, WallBottom), C(0.55f, 0.38f, 0.24f), 1.5f,
                (x, y, c) => x % 20 == 0 ? Darker(c, 0.72f) : x % 20 == 1 ? Darker(c, 1.12f) : c);
            cv.Piece(Box(-1, WallBottom - 22, Width + 1, WallBottom - 18), WoodLight, 2f);   // cimaise
            cv.Piece(Box(-1, WallBottom - 3, Width + 1, WallBottom + 1), WoodDark, 1.5f);    // plinthe

            // ---------- Parquet : lames, veinage, ombre le long des murs, lumière de la porte ----------
            cv.Piece(Box(-1, WallBottom, Width + 1, Height + 1), Wood, 1.2f, (x, y, c) =>
            {
                int row = (y - WallBottom) / 12;
                if ((y - WallBottom) % 12 == 0) return Darker(c, 0.70f);
                if ((x + row * 41) % 72 == 0) return Darker(c, 0.72f);
                Color plank = row % 2 == 0 ? c : Color.Lerp(c, WoodLight, 0.3f);
                plank = (x * 3 + y * 11 + row * 5) % 31 == 0 ? Darker(plank, 0.88f) : plank;
                float depth = y - WallBottom;
                float wall = Mathf.Max(Mathf.Clamp01((10f - depth) / 10f), Mathf.Clamp01((16f - Mathf.Min(x, Width - x)) / 16f));
                float door = Mathf.Clamp01(1f - Mathf.Abs(x - 160f) / 40f) * Mathf.Clamp01((y - 170f) / 50f);
                plank = Color.Lerp(plank, C(1f, 0.88f, 0.64f), door * 0.25f);
                return Color.Lerp(plank, Darker(plank, 0.7f), wall * 0.6f);
            }, 0.9f, 0.8f);

            // Murs de côté et bas de la pièce.
            Color wallEdge = C(0.38f, 0.26f, 0.17f);
            cv.Piece(Union(Box(-1, -1, 9, Height + 1), Box(Width - 9, -1, Width + 1, Height + 1)), wallEdge, 2f,
                (x, y, c) => x == 8 || x == Width - 9 ? Darker(c, 1.3f) : c);
            cv.Piece(Union(Box(-1, Height - 5, 128, Height + 1), Box(192, Height - 5, Width + 1, Height + 1)), wallEdge, 2f,
                (x, y, c) => y == Height - 4 ? Darker(c, 1.3f) : c);

            // ---------- Étagères d'appâts à gauche ----------
            Shelf(cv, 18, 120, 30, 3);
            Shelf(cv, 18, 120, 54, 7);

            // ---------- Panneau des trophées au centre ----------
            cv.Piece(Box(136, 12, 184, 50), WoodDark, 3f);
            cv.Piece(Box(139, 15, 181, 47), C(0.86f, 0.70f, 0.46f), 2f, (x, y, c) => (x * 5 + y) % 23 == 0 ? Darker(c, 0.9f) : c);
            Fish(cv, 160f, 24f, 15f, C(0.30f, 0.68f, 0.66f));
            Fish(cv, 160f, 38f, 11f, C(1f, 0.60f, 0.26f));
            cv.Piece(Ellipse(160f, 10f, 3f, 3f), Gold, 2f); // clou de laiton

            // ---------- Râtelier de cannes à droite ----------
            cv.Piece(Box(204, 58, 276, 64), WoodDark, 2f);                                  // support du bas
            cv.Piece(Box(204, 14, 276, 19), WoodDark, 2f);                                  // support du haut
            Color[] reels = { C(0.84f, 0.26f, 0.24f), C(0.20f, 0.52f, 0.66f), C(0.95f, 0.76f, 0.26f), C(0.36f, 0.62f, 0.32f) };
            for (int k = 0; k < 4; k++)
            {
                float rx = 214f + k * 17f;
                cv.Piece(Capsule(rx, 61f, rx + 3f, 6f, 1.1f), k % 2 == 0 ? WoodDark : C(0.30f, 0.22f, 0.16f), 1f);   // canne
                cv.Piece(Capsule(rx - 0.5f, 61f, rx, 50f, 1.8f), C(0.26f, 0.20f, 0.16f), 1.5f);                       // poignée
                cv.Piece(Ellipse(rx + 3f, 46f, 3f, 3f), reels[k], 2f);                                               // moulinet
            }

            // Filet aux flotteurs, accroché en guirlande au-dessus du râtelier et jusqu'au coin.
            for (int k = 0; k < 9; k++)
            {
                float fx = 284f + (k % 3) * 8f, fy = 14f + (k / 3) * 11f;
                cv.Piece((x, y) => Ellipse(fx, fy, 6f, 6f)(x, y) && (((int)x + (int)y) % 3 == 0 || ((int)x - (int)y + 300) % 3 == 0), Rope, 1f);
            }

            foreach ((float bx, float by, Color bc) in new[] { (282f, 22f, Red), (298f, 34f, White), (288f, 44f, Red) })
            {
                cv.Piece(Ellipse(bx, by, 3.5f, 3.5f), bc, 3f);
            }

            // ---------- Lampe suspendue ----------
            cv.Piece(Union(Ellipse(100f, 10f, 9f, 4f), Box(91, 6, 109, 10)), Teal, 4f);
            cv.Piece(Capsule(100f, 0f, 100f, 6f, 0.7f), WoodDark, 0.5f);
            cv.Piece(Ellipse(100f, 13f, 4f, 2.5f), C(1f, 0.92f, 0.62f), 2f, null, 0f, 1f);

            // ---------- Coins : tonneau d'épuisettes à gauche, plante à droite ----------
            cv.Piece(Box(14, 72, 40, 100), Wood, 7f, (x, y, c) => y == 78 || y == 94 ? C(0.24f, 0.24f, 0.26f) : x % 5 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(27f, 72f, 13f, 3.5f), Darker(Wood, 0.7f), 1f);
            cv.Piece(Capsule(22f, 72f, 18f, 46f, 1f), WoodDark, 1f);
            cv.Piece(Capsule(31f, 72f, 36f, 50f, 1f), WoodDark, 1f);
            foreach ((float nx, float ny) in new[] { (17f, 42f), (37f, 46f) })
            {
                cv.Piece((x, y) => Ellipse(nx, ny, 6f, 5f)(x, y) && (((int)x + (int)y) % 3 == 0 || ((int)x - (int)y + 300) % 3 == 0), Rope, 1.5f);
            }

            cv.Piece(Union(Box(284, 80, 306, 100), Ellipse(295f, 80f, 12f, 3f)), C(0.80f, 0.44f, 0.30f), 4f, (x, y, c) => y == 86 ? Darker(c, 0.8f) : c);
            for (int k = 0; k < 8; k++)
            {
                float a = Mathf.Lerp(200f, 340f, k / 7f) * Mathf.Deg2Rad;
                float len = 16f + (k % 3) * 4f;
                cv.Piece(Capsule(295f, 78f, 295f + Mathf.Cos(a) * len, 78f + Mathf.Sin(a) * len, 3f - (k % 2)), k % 2 == 0 ? Leaf : Darker(Leaf, 0.85f), 2.5f,
                    (x, y, c) => (x + y) % 5 == 0 ? Darker(c, 1.12f) : c, 0.85f);
            }

            // ---------- Tapis tressé devant le comptoir ----------
            cv.Piece(Box(92, 132, 228, 164), C(0.22f, 0.52f, 0.56f), 2.5f, (x, y, c) =>
            {
                float u = Mathf.Abs(x - 160f) / 68f, v = Mathf.Abs(y - 148f) / 16f;
                if (u > 0.94f || v > 0.8f) return C(0.95f, 0.86f, 0.56f);
                if (u > 0.88f || v > 0.62f) return C(0.84f, 0.30f, 0.26f);
                Color braid = ((x / 4) + (y / 4)) % 2 == 0 ? c : Darker(c, 0.86f);
                return (int)(x - 92) % 14 == 7 && Mathf.Abs(y - 148f) < 3f ? C(0.95f, 0.86f, 0.56f) : braid;
            }, 0.95f);

            // Paillasson de sortie.
            cv.Piece(Box(134, 206, 186, 220), Red, 2.5f, (x, y, c) => x < 138 || x > 182 || y < 209 || y > 217 ? Darker(c, 0.75f) : (x + y) % 3 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Box(146, 210, 174, 216), C(0.98f, 0.62f, 0.32f), 1.5f);

            return cv.Finish(C(0.20f, 0.13f, 0.09f), 0.4f);
        }

        /// <summary>Étagère : planche à consoles, bocaux d'appâts colorés, boîtes et pelotes de fil.</summary>
        private static void Shelf(VolumeCanvas cv, int x0, int x1, int y, int seed)
        {
            var random = new System.Random(seed);
            Color[] jars = { C(0.95f, 0.75f, 0.35f), C(0.55f, 0.85f, 0.55f), C(0.85f, 0.45f, 0.40f), C(0.55f, 0.70f, 0.95f), C(0.90f, 0.88f, 0.80f) };
            for (int x = x0 + 3; x < x1 - 8;)
            {
                int kind = random.Next(3);
                Color jar = jars[random.Next(jars.Length)];
                if (kind == 0)
                {
                    int h = 11 + random.Next(5);
                    cv.Piece(Union(Box(x, y - h, x + 9, y), Ellipse(x + 4.5f, y - h, 4.5f, 1.5f)), jar, 4f,
                        (px, py, c) => py < y - h + 3 ? Color.Lerp(c, White, 0.25f) : (px == x + 2 && py < y - 2) ? Darker(c, 1.3f) : c, 0.6f); // bocal
                    cv.Piece(Box(x + 1, y - h - 3, x + 8, y - h), Brass, 2f);                                                                // couvercle
                    x += 12;
                }
                else if (kind == 1)
                {
                    cv.Piece(Box(x, y - 9, x + 13, y), Darker(jar, 0.9f), 2.5f, (px, py, c) => py == y - 6 ? Darker(c, 0.75f) : c);       // boîte
                    x += 16;
                }
                else
                {
                    cv.Piece(Ellipse(x + 4f, y - 4f, 4f, 4f), jar, 4f, (px, py, c) => (px + py) % 2 == 0 ? Darker(c, 0.85f) : c);       // pelote de fil
                    x += 10;
                }
            }

            cv.Piece(Box(x0, y, x1, y + 4), WoodDark, 2f);
            cv.Piece(Union(Box(x0 + 6, y + 4, x0 + 9, y + 10), Box(x1 - 9, y + 4, x1 - 6, y + 10)), WoodDark, 1.5f); // consoles
        }

        /// <summary>Poisson monté sur le panneau des trophées, la tête à gauche.</summary>
        private static void Fish(VolumeCanvas cv, float cx, float cy, float half, Color color)
        {
            cv.Piece(Union(Ellipse(cx, cy, half, half * 0.42f),
                    (x, y) => x > cx + half - 2f && x < cx + half + half * 0.5f && Mathf.Abs(y - cy) < (x - cx - half + 2f) * 0.8f),
                color, 3f, (x, y, c) => y > cy + 1f ? Color.Lerp(c, White, 0.4f) : (x + y) % 5 == 0 ? Darker(c, 0.85f) : c);
            cv.Dot((int)(cx - half * 0.65f), (int)(cy - 1f), C(0.08f, 0.06f, 0.08f));
        }

        // ---------- Comptoir ----------

        /// <summary>Comptoir 160×44 : façade en planches à liseré bleu canard, plateau, caisse enregistreuse, pièces, poisson emballé, sonnette.</summary>
        public static Color[,] Counter()
        {
            var cv = new VolumeCanvas(CounterWidth, CounterHeight);
            cv.Piece(Box(3, 16, 157, 44), Wood, 3f, (x, y, c) => (x - 3) % 12 == 0 ? Darker(c, 0.72f) : (x * 5 + y * 3) % 29 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece(Box(3, 38, 157, 44), WoodDark, 2f);                                       // socle
            cv.Piece(Box(3, 20, 157, 23), Teal, 2f);                                           // liseré
            cv.Piece(Box(0, 10, 160, 17), WoodLight, 3f, (x, y, c) => y == 10 ? Darker(c, 1.12f) : c);   // plateau

            // Caisse enregistreuse.
            cv.Piece(Union(Box(108, 0, 136, 11), Box(104, 6, 140, 12)), C(0.30f, 0.32f, 0.36f), 3f);
            cv.Piece(Box(112, 2, 132, 6), C(0.55f, 0.86f, 0.60f), 1f);
            for (int k = 0; k < 4; k++) cv.Dot(113 + k * 5, 9, C(0.86f, 0.86f, 0.84f));

            // Pièces, poisson emballé dans du papier, sonnette.
            foreach ((float px, float py) in new[] { (34f, 9f), (42f, 8f), (38f, 6f) })
            {
                cv.Piece(Ellipse(px, py, 3.5f, 2.5f), Gold, 2f, (x, y, c) => x == (int)px && y == (int)py ? Darker(c, 0.8f) : c);
            }

            cv.Piece(Box(60, 3, 92, 11), C(0.94f, 0.90f, 0.80f), 3f, (x, y, c) => x == 68 || x == 84 ? Darker(c, 0.85f) : c);
            cv.Piece(Union(Ellipse(76f, 6f, 9f, 3f), (x, y) => x > 83 && x < 90 && Mathf.Abs(y - 6f) < (x - 83) * 0.7f), C(0.70f, 0.80f, 0.84f), 2.5f);
            cv.Piece(Union(Ellipse(18f, 7f, 5f, 4f), Box(13, 7, 23, 10)), Brass, 4f);
            cv.Piece(Ellipse(18f, 2.5f, 1.2f, 1.2f), Brass, 1f);
            return cv.Finish(C(0.20f, 0.13f, 0.09f));
        }
    }
}
