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
                if (depth < 76 && Mathf.Abs(x - 42f - depth * 0.35f) < 22f - depth * 0.1f) plank = Color.Lerp(plank, C(1f, 0.90f, 0.66f), 0.24f);   // soleil de la fenêtre
                float lamp = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, y * 1.8f), new Vector2(160f, 150f * 1.8f)) / 100f);
                plank = Color.Lerp(plank, C(1f, 0.90f, 0.62f), lamp * 0.16f);
                return Color.Lerp(plank, Darker(plank, 0.7f), wall * 0.6f);
            }, 0.9f, 0.8f);

            // Murs de côté et bas de la pièce.
            Color wallEdge = C(0.38f, 0.26f, 0.17f);
            cv.Piece(Union(Box(-1, -1, 9, Height + 1), Box(Width - 9, -1, Width + 1, Height + 1)), wallEdge, 2f,
                (x, y, c) => x == 8 || x == Width - 9 ? Darker(c, 1.3f) : c);
            cv.Piece(Union(Box(-1, Height - 5, 128, Height + 1), Box(192, Height - 5, Width + 1, Height + 1)), wallEdge, 2f,
                (x, y, c) => y == Height - 4 ? Darker(c, 1.3f) : c);

            // ---------- Fenêtre sur la mer, à gauche (sa tache de soleil est peinte sur le parquet) ----------
            RoomKit.SeaWindow(cv, 22, 14, 62, 46, WoodDark);
            cv.Piece(Capsule(42f, 2f, 42f, 8f, 0.6f), Rope, 0.6f);
            cv.Piece(Ellipse(42f, 9f, 3.5f, 3.5f), Red, 3f, (x, y, c) => y < 8 ? White : c);   // flotteur pendu au linteau

            // ---------- Étagères d'appâts ----------
            Shelf(cv, 74, 128, 28, 3);
            Shelf(cv, 74, 128, 52, 7);

            // ---------- Panneau des trophées au centre ----------
            cv.Piece(Box(136, 12, 184, 50), WoodDark, 3f);
            cv.Piece(Box(139, 15, 181, 47), C(0.86f, 0.70f, 0.46f), 2f, (x, y, c) => (x * 5 + y) % 23 == 0 ? Darker(c, 0.9f) : c);
            Fish(cv, 160f, 24f, 15f, C(0.30f, 0.68f, 0.66f));
            Fish(cv, 160f, 38f, 11f, C(1f, 0.60f, 0.26f));
            cv.Piece(Ellipse(160f, 10f, 3f, 3f), Gold, 2f); // clou de laiton
            foreach (float sx in new[] { 128f, 192f })
            {
                cv.Piece(Union(Ellipse(sx, 12f, 3f, 2.4f), Capsule(sx, 12f, sx + (sx < 160f ? 5f : -5f), 17f, 1.4f)), Brass, 2f);   // spots sur le panneau
            }

            // ---------- Râtelier de cannes ----------
            cv.Piece(Box(196, 58, 262, 64), WoodDark, 2f);                                  // support du bas
            cv.Piece(Box(196, 14, 262, 19), WoodDark, 2f);                                  // support du haut
            Color[] reels = { C(0.84f, 0.26f, 0.24f), C(0.20f, 0.52f, 0.66f), C(0.95f, 0.76f, 0.26f), C(0.36f, 0.62f, 0.32f) };
            for (int k = 0; k < 4; k++)
            {
                float rx = 205f + k * 16f;
                cv.Piece(Capsule(rx, 61f, rx + 3f, 6f, 1.1f), k % 2 == 0 ? WoodDark : C(0.30f, 0.22f, 0.16f), 1f);   // canne
                cv.Piece(Capsule(rx - 0.5f, 61f, rx, 50f, 1.8f), C(0.26f, 0.20f, 0.16f), 1.5f);                       // poignée
                cv.Piece(Ellipse(rx + 3f, 46f, 3f, 3f), reels[k], 2f);                                               // moulinet
            }

            // ---------- Bouée et guirlande de flotteurs, à droite ----------
            cv.Piece((x, y) => Ellipse(288f, 24f, 11f, 11f)(x, y) && !Ellipse(288f, 24f, 5f, 5f)(x, y), White, 4f,
                (x, y, c) => Mathf.Abs(Mathf.Atan2(y - 24f, x - 288f)) % (Mathf.PI / 2f) < Mathf.PI / 4f ? Red : c);
            cv.Piece(Union(Capsule(277f, 20f, 299f, 20f, 0.6f), Capsule(277f, 28f, 299f, 28f, 0.6f)), Rope, 0.6f);
            cv.Piece((x, y) => x > 268 && x < 308 && Mathf.Abs(y - (44f + Mathf.Sin((x - 268f) / 40f * Mathf.PI) * 8f)) < 0.8f, Rope, 0.5f);
            foreach ((float bx, Color bc) in new[] { (274f, Red), (284f, C(0.98f, 0.82f, 0.26f)), (294f, Red), (303f, White) })
            {
                float by = 44f + Mathf.Sin((bx - 268f) / 40f * Mathf.PI) * 8f + 4f;
                cv.Piece(Ellipse(bx, by, 3f, 3.6f), bc, 3f);
            }

            // ---------- Suspensions ----------
            RoomKit.PendantLamp(cv, 104f, 4f, Teal);
            RoomKit.PendantLamp(cv, 216f, 4f, Teal);

            // ---------- Coins du fond : plante à gauche, tonneau d'épuisettes à droite ----------
            RoomKit.PottedPlant(cv, 30f, 102f, 16f, C(0.80f, 0.44f, 0.30f), 1);
            cv.Piece(Box(280, 74, 306, 102), Wood, 7f, (x, y, c) => y == 80 || y == 96 ? C(0.24f, 0.24f, 0.26f) : x % 5 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(293f, 74f, 13f, 3.5f), Darker(Wood, 0.7f), 1f);
            cv.Piece(Capsule(288f, 74f, 284f, 52f, 1f), WoodDark, 1f);
            cv.Piece(Capsule(297f, 74f, 302f, 56f, 1f), WoodDark, 1f);
            foreach ((float nx, float ny) in new[] { (283f, 50f), (303f, 54f) })
            {
                cv.Piece((x, y) => Ellipse(nx, ny, 6f, 5f)(x, y) && (((int)x + (int)y) % 3 == 0 || ((int)x - (int)y + 300) % 3 == 0), Rope, 1.5f);
            }

            // ---------- Tapis devant le comptoir ----------
            RoomKit.RectRug(cv, 104f, 140f, 216f, 172f, C(0.22f, 0.52f, 0.56f), Red, C(0.95f, 0.86f, 0.56f));

            // ---------- Devant à gauche : vivier d'appâts sur son pied (crevettes et bulles : Animation) ----------
            cv.Piece(Union(Box(24, 176, 30, 206), Box(78, 176, 84, 206)), WoodDark, 2f);
            cv.Piece(Box(22, 176, 86, 184), Wood, 2.5f, (x, y, c) => x % 12 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(30, 196, 78, 200), WoodDark, 1.5f);
            cv.Piece(Box(24, 146, 84, 178), C(0.28f, 0.58f, 0.56f), 2f,
                (x, y, c) =>
                {
                    if (y > 170) return (x * 3 + y) % 4 == 0 ? C(0.52f, 0.50f, 0.46f) : C(0.66f, 0.62f, 0.54f);   // gravier
                    Color water = Color.Lerp(C(0.50f, 0.80f, 0.78f), C(0.22f, 0.50f, 0.50f), (y - 146f) / 26f);
                    return (x - y + 400) % 19 == 0 ? Color.Lerp(water, Color.white, 0.3f) : water;
                }, 0.8f);
            cv.Piece(Union(Box(23, 146, 25, 178), Box(83, 146, 85, 178)), C(0.72f, 0.86f, 0.90f), 1f);
            cv.Piece(Box(22, 143, 86, 147), C(0.24f, 0.26f, 0.30f), 1.5f);
            cv.Piece(Capsule(72f, 143f, 72f, 172f, 1f), C(0.80f, 0.82f, 0.84f), 1f);   // tuyau du bulleur
            cv.Piece(Box(36, 186, 72, 194), White, 1.5f, (x, y, c) => (x - 36) % 6 == 2 && y == 190 ? C(0.30f, 0.30f, 0.34f) : c);   // étiquette « appâts vivants »

            // ---------- Devant à droite : table de matériel (boîte à leurres ouverte, glacière, épuisette) ----------
            cv.Piece(Union(Box(238, 182, 243, 206), Box(293, 182, 298, 206)), WoodDark, 2f);
            cv.Piece(Box(234, 174, 302, 184), WoodLight, 3f, (x, y, c) => (x - 234) % 17 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(240, 160, 268, 176), C(0.24f, 0.50f, 0.36f), 3f, (x, y, c) => y < 164 ? Darker(c, 1.1f) : c);   // boîte à leurres
            cv.Piece(Box(242, 150, 266, 162), C(0.30f, 0.58f, 0.42f), 2f,
                (x, y, c) => (x - 242) % 6 == 0 || y == 156 ? Darker(c, 0.7f) : ((x / 6 + y / 6) % 3 == 0 ? Red : (x / 6 + y / 6) % 3 == 1 ? Gold : C(0.40f, 0.70f, 0.96f)));
            cv.Piece(Box(274, 156, 298, 176), White, 4f, (x, y, c) => y < 163 ? Red : c);   // glacière
            cv.Piece(Capsule(278f, 158f, 294f, 158f, 1f), C(0.86f, 0.86f, 0.84f), 1f);
            cv.Piece(Capsule(304f, 200f, 296f, 150f, 1f), WoodDark, 1f);   // épuisette appuyée
            cv.Piece((x, y) => Ellipse(295f, 144f, 7f, 6f)(x, y) && (((int)x + (int)y) % 3 == 0 || ((int)x - (int)y + 300) % 3 == 0), Rope, 1.2f);

            // Paillasson de sortie.
            cv.Piece(Box(134, 206, 186, 220), Red, 2.5f, (x, y, c) => x < 138 || x > 182 || y < 209 || y > 217 ? Darker(c, 0.75f) : (x + y) % 3 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Box(146, 210, 174, 216), C(0.98f, 0.62f, 0.32f), 1.5f);

            return cv.Finish(C(0.20f, 0.13f, 0.09f), 0.4f);
        }

        /// <summary>Images de l'animation du vivier (crevettes et vairons qui nagent, bulles du bulleur) et durée de chacune.</summary>
        public const int AnimationFrames = 8;
        public const float AnimationFrameTime = 0.2f;

        /// <summary>Calque animé de la pièce (même taille, transparent ailleurs) : la vie du vivier d'appâts.</summary>
        public static Color[,] Animation(int frame)
        {
            var cv = new VolumeCanvas(Width, Height);
            float phase = frame * Mathf.PI * 2f / AnimationFrames;
            foreach ((float cx, float cy, float range, float offset) in new[] { (46f, 156f, 12f, 0f), (54f, 164f, 10f, 2.5f), (40f, 166f, 8f, 4.4f) })
            {
                float x = cx + Mathf.Sin(phase + offset) * range;
                float dir = Mathf.Cos(phase + offset) >= 0f ? 1f : -1f;
                float y = cy + Mathf.Sin(phase * 2f + offset) * 1f;
                cv.Piece(Union(Ellipse(x, y, 3.4f, 1.6f),
                        (px, py) => (px - x) * -dir > 2.4f && (px - x) * -dir < 5.4f && Mathf.Abs(py - y) < ((px - x) * -dir - 2.4f) * 0.7f),
                    C(0.74f, 0.80f, 0.84f), 1.5f, (px, py, c) => py < y ? Darker(c, 0.8f) : c, 0.3f);   // vairon argenté
                cv.Dot(Mathf.RoundToInt(x + dir * 2f), Mathf.RoundToInt(y - 0.5f), C(0.08f, 0.06f, 0.08f));
            }

            // Crevette qui sautille sur le gravier.
            float hop = Mathf.Abs(Mathf.Sin(phase * 1.5f)) * 3f, sx = 34f + (frame % 4) * 2f;
            cv.Piece(Union(Ellipse(sx, 169f - hop, 3.2f, 1.6f), Capsule(sx - 3f, 169f - hop, sx - 6f, 166f - hop, 0.5f)), C(0.96f, 0.56f, 0.46f), 1.5f, null, 0.3f);

            for (int k = 0; k < 3; k++)
            {
                float t = ((frame + k * 2.7f) % AnimationFrames) / AnimationFrames;
                float bx = 72f + Mathf.Sin(t * 9f + k) * 1.5f, by = 170f - t * 24f;
                cv.Piece(Ellipse(bx, by, 1.2f + t * 0.5f, 1.2f + t * 0.5f), C(0.86f, 0.96f, 1f), 1f, (px, py, c) => px < bx ? Color.white : c, 0f);
            }

            return cv.Finish(C(0.10f, 0.22f, 0.24f), 0.35f);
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
