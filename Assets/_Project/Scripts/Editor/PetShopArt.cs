using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'animalerie, dans le style en volume (<see cref="VolumeCanvas"/>, 32 px par case ; la façade est dans
    /// PetShopFacadeArt) : intérieur 11×8 cases (papier peint à pattes, parquet, rayon de croquettes, cage à perroquet, colliers et laisses,
    /// arbre à chat, clapier, panier du chien) ; comptoir en sprite à part (caisse, bocal de friandises, chat endormi)
    /// pour passer devant le joueur. Disposition calée sur les obstacles de <see cref="World.PetShopBuilding"/>.
    /// y compté depuis le haut.
    /// </summary>
    public static class PetShopArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Cream = C(0.97f, 0.91f, 0.76f);
        private static readonly Color Coral = C(0.90f, 0.46f, 0.36f);
        private static readonly Color Mint = C(0.46f, 0.78f, 0.68f);
        private static readonly Color MintDark = C(0.26f, 0.54f, 0.48f);
        private static readonly Color Wood = C(0.62f, 0.42f, 0.24f);
        private static readonly Color WoodDark = C(0.40f, 0.26f, 0.14f);
        private static readonly Color Glass = C(0.66f, 0.86f, 0.92f);
        private static readonly Color Brass = C(0.88f, 0.70f, 0.32f);
        private static readonly Color Puppy = C(0.80f, 0.58f, 0.34f);
        private static readonly Color PuppyDark = C(0.50f, 0.32f, 0.18f);
        private static readonly Color Ginger = C(0.98f, 0.62f, 0.26f);
        private static readonly Color Grey = C(0.62f, 0.64f, 0.70f);
        private static readonly Color Eye = C(0.08f, 0.06f, 0.08f);

        // ---------- Intérieur (352×256 = 11×8 cases) ----------

        public const int InteriorWidth = 352;
        public const int InteriorHeight = 256;
        private const int WallBottom = 96;   // limite mur / parquet (5 cases au-dessus du bas)

        public static Color[,] Interior()
        {
            var cv = new VolumeCanvas(InteriorWidth, InteriorHeight);
            Color paper = C(0.86f, 0.94f, 0.88f);

            // Papier peint vert d'eau semé de petites pattes, cimaise blanche, lambris de lames à rainures.
            RoomKit.BackWall(cv, InteriorWidth, WallBottom, paper,
                (x, y, c) =>
                {
                    if (y > 62)
                    {
                        Color board = (x / 10) % 2 == 0 ? C(0.66f, 0.46f, 0.28f) : C(0.62f, 0.43f, 0.26f);
                        return x % 10 == 0 ? Darker(board, 0.7f) : x % 10 == 1 ? Darker(board, 1.15f) : (x * 3 + y * 7) % 31 == 0 ? Darker(board, 0.88f) : board;
                    }

                    if (y > 57) return y == 58 ? C(1f, 0.98f, 0.94f) : C(0.92f, 0.90f, 0.84f);
                    int cx = x % 24, cy = (y + (x / 24 % 2) * 12) % 24;
                    bool pad = (cx - 12) * (cx - 12) + (cy - 13) * (cy - 13) <= 4;
                    bool toe = cy == 9 && (cx == 9 || cx == 12 || cx == 15);
                    if (pad || toe) return C(0.70f, 0.86f, 0.78f);
                    return (x / 6) % 2 == 0 ? c : Darker(c, 0.97f);   // fines rayures
                }, WoodDark);

            // Parquet miel ; halos des lampes et lueur bleue de l'aquarium.
            RoomKit.Floor(cv, InteriorWidth, InteriorHeight, WallBottom, C(0.80f, 0.58f, 0.35f), RoomKit.Planks(WallBottom, C(0.92f, 0.74f, 0.48f)), 0f, 0f,
                new RoomKit.Light(176f, 172f, 90f, C(1f, 0.90f, 0.62f), 0.2f),
                new RoomKit.Light(60f, 150f, 60f, C(1f, 0.88f, 0.60f), 0.14f),
                new RoomKit.Light(306f, 222f, 62f, C(0.50f, 0.86f, 0.96f), 0.22f));

            // Murs de côté et bas de la pièce, paillasson vert d'eau à patte.
            Color edge = C(0.36f, 0.30f, 0.26f);
            cv.Piece(Union(Box(-1, -1, 7, InteriorHeight + 1), Box(InteriorWidth - 7, -1, InteriorWidth + 1, InteriorHeight + 1)), edge, 2f,
                (x, y, c) => x == 6 || x == InteriorWidth - 7 ? Darker(c, 1.3f) : c);
            cv.Piece(Box(-1, InteriorHeight - 5, InteriorWidth + 1, InteriorHeight + 1), edge, 2f, (x, y, c) => y == InteriorHeight - 4 ? Darker(c, 1.3f) : c);
            cv.Piece(Box(158, InteriorHeight - 13, 194, InteriorHeight - 4), Mint, 2.5f,
                (x, y, c) => (x - 176) * (x - 176) + (y - (InteriorHeight - 8)) * (y - (InteriorHeight - 8)) * 3 <= 6 ? Cream : (x + y) % 3 == 0 ? Darker(c, 0.85f) : c);

            // Petite étagère au-dessus du clapier : bocal du poisson rouge, photo du chien, plante.
            cv.Piece(Box(296, 44, 344, 48), WoodDark, 1.5f);
            cv.Piece(Union(Box(300, 48, 303, 53), Box(337, 48, 340, 53)), WoodDark, 1f);
            cv.Piece(Ellipse(311f, 34f, 9f, 9f), Glass, 2f,
                (x, y, c) => y < 29 ? Color.Lerp(c, Color.white, 0.35f) : y > 40 ? C(0.86f, 0.74f, 0.50f) : (x + y) % 9 == 0 ? Color.Lerp(c, Color.white, 0.5f) : c, 0.7f);
            cv.Piece(Union(Ellipse(310f, 35f, 3.5f, 2.4f), (x, y) => x > 312.5f && x < 316f && Mathf.Abs(y - 35f) < (x - 312.5f) * 0.8f), Ginger, 2f);
            cv.Dot(308, 34, Eye);
            cv.Piece(Box(323, 26, 335, 44), Brass, 1.5f);
            cv.Piece(Box(325, 28, 333, 42), C(0.70f, 0.86f, 0.96f), 1f, (x, y, c) => y > 34 ? C(0.56f, 0.76f, 0.42f) : c);
            cv.Piece(Ellipse(329f, 35f, 3f, 2.5f), Puppy, 1.5f);
            RoomKit.Clock(cv, 318f, 14f, 8f, Coral);

            // ---------- Rayon de croquettes, à gauche : sacs, boîtes et pelotes ----------
            cv.Piece(Box(12, 12, 104, 128), WoodDark, 2.5f);
            cv.Piece(Box(16, 16, 100, 124), C(0.56f, 0.38f, 0.22f), 1.5f);
            Color[] bags = { C(0.92f, 0.36f, 0.30f), C(0.30f, 0.56f, 0.86f), C(0.98f, 0.80f, 0.30f), C(0.50f, 0.76f, 0.44f) };
            for (int shelf = 0; shelf < 3; shelf++)
            {
                int top = 16 + shelf * 36;
                cv.Piece(Box(14, top + 30, 102, top + 35), Wood, 1.5f);
                for (int j = 0; j < 4; j++)
                {
                    float bx = 26f + j * 20f;
                    Color bag = bags[(j + shelf) % bags.Length];
                    if (shelf == 2 && j % 2 == 1)
                    {
                        // Boîtes de pâtée empilées.
                        cv.Piece(Box(bx - 7, top + 18, bx + 7, top + 30), Color.Lerp(bag, Color.white, 0.2f), 2f, (x, y, c) => y == top + 24 ? Darker(c, 0.75f) : c);
                        continue;
                    }

                    cv.Piece(Box(bx - 8, top + 8, bx + 8, top + 30), bag, 3f,
                        (x, y, c) => Mathf.Abs(x - bx) < 4f && y > top + 15 && y < top + 23 ? C(0.98f, 0.96f, 0.90f) : y < top + 11 ? Darker(c, 0.85f) : c);
                    cv.Piece(Ellipse(bx, top + 19f, 2f, 1.6f), bag, 1f);   // patte sur l'étiquette
                }
            }

            // ---------- Cage à perroquet suspendue ----------
            cv.Piece(Capsule(132f, 0f, 132f, 14f, 0.8f), Brass, 1f);
            for (int bx = 116; bx <= 148; bx += 4)
            {
                float half = 18f * Mathf.Sqrt(Mathf.Max(0f, 1f - ((bx - 132f) / 18.5f) * ((bx - 132f) / 18.5f)));
                cv.Piece(Capsule(bx, 40f - half * 1.1f + 2f, bx, 62f, 0.6f), Brass, 0.8f);
            }

            cv.Piece(Box(112, 60, 152, 66), Brass, 2f);
            cv.Piece(Capsule(122f, 46f, 142f, 46f, 0.9f), WoodDark, 1f);   // perchoir
            // Le perroquet : Animals, animé.
            // ---------- Tableau de colliers et laisses ----------
            cv.Piece(Box(166, 14, 226, 56), C(0.82f, 0.68f, 0.50f), 1.5f, (x, y, c) => (x - 166) % 6 == 3 && (y - 14) % 6 == 3 ? Darker(c, 0.6f) : c);
            cv.Piece(Box(164, 12, 228, 15), WoodDark, 1.5f);
            Color[] collars = { C(0.92f, 0.30f, 0.30f), C(0.30f, 0.56f, 0.90f), C(0.98f, 0.76f, 0.24f), C(0.62f, 0.40f, 0.80f) };
            for (int i = 0; i < 4; i++)
            {
                float lx = 174f + i * 14f;
                cv.Piece(Capsule(lx, 20f, lx, 46f - (i % 2) * 6f, 1.2f), collars[i], 1.2f);
                cv.Piece(Ellipse(lx, 20f, 3f, 3f), collars[(i + 1) % 4], 1.5f, (x, y, c) => Mathf.Abs(x - lx) < 1.5f && Mathf.Abs(y - 20f) < 1.5f ? Color.clear : c);
            }

            // ---------- Arbre à chat, avec un chat gris tout en haut ----------
            cv.Piece(Box(240, 128, 290, 138), C(0.80f, 0.72f, 0.60f), 3f);                    // socle moquette
            cv.Piece(Capsule(264f, 30f, 264f, 132f, 5f), C(0.84f, 0.74f, 0.56f), 4f, (x, y, c) => y % 4 == 0 ? Darker(c, 0.8f) : c);   // poteau en corde
            cv.Piece(Box(242, 74, 286, 82), C(0.80f, 0.72f, 0.60f), 3f);
            cv.Piece(Box(250, 26, 282, 34), C(0.80f, 0.72f, 0.60f), 3f);
            cv.Piece(Ellipse(276f, 84f, 2f, 2f), C(0.92f, 0.30f, 0.30f), 1.5f);   // pompon (le chat gris : Animals, animé)
            cv.Piece(Capsule(276f, 82f, 276f, 90f, 0.4f), C(0.95f, 0.95f, 0.90f), 0.4f);

            // ---------- Clapier, à droite : un lapin blanc, du foin ----------
            cv.Piece(Box(296, 54, 344, 128), WoodDark, 2.5f);
            cv.Piece(Box(300, 58, 340, 98), C(0.40f, 0.30f, 0.20f), 1.5f);
            cv.Piece(Box(300, 86, 340, 98), C(0.92f, 0.82f, 0.40f), 2f, (x, y, c) => (x * 3 + y) % 5 == 0 ? Darker(c, 0.8f) : c);   // foin
            // Le lapin : Animals, animé (le grillage est repeint par-dessus).
            for (int gx = 302; gx < 340; gx += 5)
            {
                cv.Piece(Box(gx, 58, gx + 1, 98), C(0.70f, 0.72f, 0.76f), 0.5f);   // grillage
            }

            cv.Piece(Box(298, 100, 342, 126), Wood, 3f, (x, y, c) => y == 113 ? Darker(c, 0.7f) : c);   // meuble dessous
            cv.Piece(Ellipse(320f, 108f, 2.5f, 1.5f), Brass, 1.5f);

            // ---------- Panier du chien, au sol à gauche, avec un chiot endormi ----------
            cv.Piece(Ellipse(56f, 196f, 34f, 18f), C(0.68f, 0.46f, 0.28f), 5f, (x, y, c) => (x + y * 2) % 7 == 0 ? Darker(c, 0.82f) : c);
            cv.Piece(Ellipse(56f, 198f, 27f, 12f), C(0.92f, 0.46f, 0.44f), 3f, (x, y, c) => (x / 4 + y / 4) % 2 == 0 ? c : C(0.98f, 0.94f, 0.88f));
            // Le chiot : Animals, animé.

            // Tapis rond tressé devant le comptoir, jouets qui traînent.
            RoomKit.Rug(cv, 176f, 200f, 60f, 24f, Mint, Cream);
            cv.Piece(Ellipse(226f, 214f, 4.5f, 4.5f), C(0.92f, 0.30f, 0.30f), 4f, (x, y, c) => Mathf.Abs(y - 214f) < 1f ? Cream : c);   // balle
            cv.Piece(Union(Capsule(124f, 226f, 136f, 224f, 1.8f), Ellipse(123f, 224f, 2.4f, 2.4f), Ellipse(123f, 228f, 2.4f, 2.4f),
                Ellipse(137f, 222f, 2.4f, 2.4f), Ellipse(137f, 226f, 2.4f, 2.4f)), Cream, 2f);   // os en caoutchouc
            cv.Piece(Ellipse(204f, 186f, 4f, 2.6f), Grey, 2.5f);   // souris en peluche
            cv.Piece(Capsule(200f, 186f, 194f, 183f, 0.5f), C(0.86f, 0.60f, 0.64f), 0.5f);
            cv.Dot(207, 185, Eye);

            // Gamelles d'eau et de croquettes au pied de l'arbre à chat.
            cv.Piece(Ellipse(246f, 152f, 9f, 4f), C(0.30f, 0.56f, 0.86f), 2.5f, (x, y, c) => y < 152 ? C(0.66f, 0.86f, 0.96f) : c);
            cv.Piece(Ellipse(268f, 152f, 9f, 4f), C(0.92f, 0.36f, 0.30f), 2.5f, (x, y, c) => y < 152 ? C(0.62f, 0.40f, 0.22f) : c);

            // Gros sacs de croquettes et panier de jouets, entre le rayon et le panier du chien.
            cv.Piece(Union(Box(14, 140, 34, 172), Ellipse(24f, 140f, 10f, 4f)), C(0.30f, 0.56f, 0.86f), 4f,
                (x, y, c) => y > 150 && y < 162 && Mathf.Abs(x - 24) < 6 ? C(0.98f, 0.96f, 0.90f) : c);
            cv.Piece(Union(Box(30, 146, 50, 173), Ellipse(40f, 146f, 10f, 4f)), C(0.98f, 0.80f, 0.30f), 4f,
                (x, y, c) => y > 155 && y < 166 && Mathf.Abs(x - 40) < 6 ? C(0.98f, 0.96f, 0.90f) : c);
            cv.Piece(Ellipse(40f, 160f, 2f, 1.6f), C(0.92f, 0.36f, 0.30f), 1f);
            cv.Piece(Ellipse(24f, 156f, 2f, 1.6f), C(0.92f, 0.36f, 0.30f), 1f);
            foreach ((float bx, float by, Color bc) in new[] { (64f, 152f, C(0.92f, 0.30f, 0.30f)), (74f, 150f, C(0.40f, 0.70f, 0.40f)), (84f, 153f, C(0.30f, 0.56f, 0.86f)), (70f, 156f, C(0.98f, 0.80f, 0.30f)) })
            {
                cv.Piece(Ellipse(bx, by, 4.5f, 4.5f), bc, 3.5f);
            }

            cv.Piece((x, y) => y > 154 && y < 172 && Mathf.Abs(x - 74f) < 16f - (y - 154f) * 0.15f, C(0.80f, 0.62f, 0.38f), 3f,
                (x, y, c) => (x + y * 2) % 6 < 2 ? Darker(c, 0.8f) : c);   // panier en osier
            cv.Piece(Box(57, 153, 91, 157), C(0.66f, 0.48f, 0.28f), 2f);

            // ---------- Aquarium sur son meuble, devant à droite (les poissons et les bulles : Animation) ----------
            cv.Piece(Box(270, 196, 342, 238), Wood, 3f, (x, y, c) => x == 306 || y == 216 ? Darker(c, 0.7f) : c);
            cv.Piece(Union(Ellipse(300f, 206f, 1.6f, 1.6f), Ellipse(312f, 206f, 1.6f, 1.6f)), Brass, 1f);
            cv.Piece(Box(268, 236, 344, 241), WoodDark, 1.5f);
            cv.Piece(Box(272, 150, 340, 198), C(0.30f, 0.66f, 0.80f), 2f,
                (x, y, c) =>
                {
                    if (y > 188) return (x * 3 + y) % 4 == 0 ? C(0.78f, 0.66f, 0.46f) : C(0.88f, 0.78f, 0.56f);   // sable
                    Color water = Color.Lerp(C(0.52f, 0.86f, 0.94f), C(0.22f, 0.56f, 0.74f), (y - 150f) / 40f);
                    return (x - y + 400) % 23 == 0 ? Color.Lerp(water, Color.white, 0.35f) : water;   // reflets
                }, 0.8f);
            foreach ((float px, float h, float sway) in new[] { (280f, 30f, 3f), (288f, 22f, -2f), (330f, 34f, -3f), (322f, 18f, 2f) })
            {
                cv.Piece(Capsule(px, 192f, px + sway, 192f - h, 2.2f), C(0.24f, 0.62f, 0.32f), 1.5f, (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 1.15f) : c);
            }

            cv.Piece(Union(Ellipse(304f, 190f, 8f, 5f), Ellipse(313f, 192f, 5f, 3.5f)), C(0.56f, 0.54f, 0.52f), 3f);   // rochers
            cv.Piece(Box(270, 146, 342, 151), C(0.24f, 0.26f, 0.30f), 2f);   // couvercle
            cv.Piece(Box(296, 142, 316, 147), C(0.24f, 0.26f, 0.30f), 1.5f);
            cv.Piece(Union(Box(271, 150, 273, 198), Box(339, 150, 341, 198)), C(0.72f, 0.86f, 0.92f), 1f);   // montants de verre

            return cv.Finish(C(0.16f, 0.12f, 0.10f), 0.4f);
        }

        /// <summary>Images de l'animation des animaux de la salle et durée de chacune.</summary>
        public const int AnimalFrames = 12;
        public const float AnimalFrameTime = 0.3f;

        /// <summary>
        /// Calque des animaux (même taille que la pièce, transparent ailleurs) : le perroquet hoche la tête et bat des ailes,
        /// le chat gris balance sa queue dans le vide, le lapin remue le nez et une oreille, le chiot respire en dormant et
        /// remue le bout de la queue.
        /// </summary>
        public static Color[,] Animals(int frame)
        {
            var cv = new VolumeCanvas(InteriorWidth, InteriorHeight);
            float phase = frame * Mathf.PI * 2f / AnimalFrames;
            float breath = Mathf.Sin(phase);

            // ---------- Perroquet ----------
            Color green = C(0.22f, 0.70f, 0.36f);
            float bob = frame % 6 == 1 || frame % 6 == 2 ? 1.5f : 0f;
            float tilt = frame >= 3 && frame <= 5 ? 1.2f : 0f;
            bool flap = frame == 8 || frame == 9;
            if (flap)
            {
                cv.Piece(Union(Ellipse(124f, 33f, 6f, 3f), Ellipse(140f, 33f, 6f, 3f)), green, 2.5f, (x, y, c) => Mathf.Abs(x - 132f) > 10f ? C(0.20f, 0.46f, 0.80f) : c);
            }

            cv.Piece(Capsule(131f, 45f, 129f + (flap ? -1f : 0f), 53f, 1.3f), C(0.20f, 0.46f, 0.80f), 1f);   // queue
            cv.Piece(Ellipse(132f, 38f, 5f, 8f), green, 3f, (x, y, c) => y > 41 ? C(0.96f, 0.80f, 0.24f) : c);
            float hx = 132f + tilt, hy = 29f + bob;
            cv.Piece(Ellipse(hx, hy, 4f, 4f), C(0.92f, 0.26f, 0.24f), 3f);
            cv.Piece((x, y) => x > hx + 2f && x < hx + 6f && y > hy && y < hy + 4f && x - hx - 2f < hy + 4f - y, C(0.98f, 0.86f, 0.40f), 1f);
            cv.Dot(Mathf.RoundToInt(hx + 1f), Mathf.RoundToInt(hy - 1f), Eye);

            // ---------- Chat gris en haut de l'arbre ----------
            cv.Piece(Ellipse(266f, 18f - breath * 0.4f, 11f, 8f + breath * 0.5f), Grey, 4f, (x, y, c) => x > 272 ? Darker(c, 0.85f) : c);
            cv.Piece(Ellipse(258f, 16f, 6f, 5.5f), Grey, 4f);
            bool twitch = frame == 7;
            cv.Piece(Union((x, y) => y > 7 && y < 13 && Mathf.Abs(x - 255f) < (y - 7f) * 0.6f,
                (x, y) => y > (twitch ? 8 : 7) && y < 13 && Mathf.Abs(x - (twitch ? 262f : 261f)) < (y - (twitch ? 8f : 7f)) * 0.6f), Grey, 2f);
            float swing = Mathf.Sin(phase) * 4f;
            cv.Piece(Union(Capsule(276f, 22f, 279f + swing * 0.4f, 30f, 1.4f), Capsule(279f + swing * 0.4f, 30f, 280f + swing, 38f, 1.4f)), Grey, 1.5f);   // queue qui pend
            cv.Piece(Capsule(254f, 16f, 256f, 16f, 0.5f), Eye, 0.5f);    // yeux mi-clos
            cv.Piece(Capsule(260f, 16f, 262f, 16f, 0.5f), Eye, 0.5f);

            // ---------- Lapin dans le clapier ----------
            Color white = C(0.98f, 0.98f, 0.96f);
            cv.Piece(Ellipse(316f, 86f - breath * 0.3f, 8f, 6f + breath * 0.3f), white, 4f);
            cv.Piece(Ellipse(324f, 80f, 5f, 4.5f), white, 4f);
            float ear = frame >= 4 && frame <= 6 ? 3f : 0f;   // l'oreille de devant se couche un instant
            cv.Piece(Union(Ellipse(322f, 70f, 1.8f, 5f), Capsule(327f, 75f, 327f + ear, 66f + ear * 0.6f, 1.8f)), C(0.98f, 0.96f, 0.94f), 2f,
                (x, y, c) => y > 68 && y < 74 && Mathf.Abs(x - 322f) < 0.8f ? C(0.96f, 0.70f, 0.76f) : c);
            cv.Dot(326, 79, Eye);
            cv.Dot(328, 81 - (frame % 2), C(0.96f, 0.60f, 0.66f));   // le nez qui frémit
            for (int gx = 302; gx < 340; gx += 5)
            {
                if (gx > 304 && gx < 334) cv.Piece(Box(gx, 62, gx + 1, 94), C(0.70f, 0.72f, 0.76f), 0.5f, null, 0f);   // grillage par-dessus
            }

            // ---------- Chiot endormi dans son panier ----------
            float wag = Mathf.Sin(phase * 2f) * 2.5f;
            cv.Piece(Capsule(68f, 196f, 72f + wag * 0.3f, 191f + wag * 0.6f, 1.8f), PuppyDark, 1.5f);   // bout de queue qui remue
            cv.Piece(Ellipse(56f, 197f - breath * 0.5f, 14f, 8f + breath * 0.7f), Puppy, 4f);
            cv.Piece(Ellipse(44f, 195f, 7f, 6f), Puppy, 4f);
            cv.Piece(Ellipse(42f, frame == 10 ? 189f : 190f, 3f, 5f), PuppyDark, 2f);
            cv.Piece(Capsule(40f, 195f, 44f, 195f, 0.4f), Eye, 0.4f);   // oeil fermé
            cv.Piece(Ellipse(37.5f, 197f, 1.4f, 1.1f), Eye, 0.8f);

            return cv.Finish(C(0.16f, 0.12f, 0.10f), 0.4f);
        }

        /// <summary>Images de l'animation de l'aquarium (poissons qui vont et viennent, bulles) et durée de chacune.</summary>
        public const int AnimationFrames = 8;
        public const float AnimationFrameTime = 0.22f;

        /// <summary>Calque animé de la pièce (même taille, transparent ailleurs) : poissons de l'aquarium et bulles.</summary>
        public static Color[,] Animation(int frame)
        {
            var cv = new VolumeCanvas(InteriorWidth, InteriorHeight);
            float phase = frame * Mathf.PI * 2f / AnimationFrames;
            (float cx, float cy, float range, float offset, Color color, float size)[] fish =
            {
                (300f, 164f, 18f, 0f, C(0.98f, 0.56f, 0.20f), 4.5f),
                (312f, 176f, 16f, 2.2f, C(0.30f, 0.50f, 0.92f), 3.6f),
                (296f, 182f, 12f, 4.1f, C(0.98f, 0.86f, 0.30f), 3f),
            };
            foreach ((float cx, float cy, float range, float offset, Color color, float size) in fish)
            {
                float x = cx + Mathf.Sin(phase + offset) * range;
                float dir = Mathf.Cos(phase + offset) >= 0f ? 1f : -1f;   // nage vers la droite ou la gauche
                float y = cy + Mathf.Sin(phase * 2f + offset) * 1.2f;
                cv.Piece(Union(Ellipse(x, y, size, size * 0.6f),
                        (px, py) => (px - x) * -dir > size - 1f && (px - x) * -dir < size + size * 0.8f && Mathf.Abs(py - y) < ((px - x) * -dir - size + 1f) * 0.8f),
                    color, 2f, (px, py, c) => py > y + 1f ? Color.Lerp(c, Color.white, 0.3f) : c, 0.3f);
                cv.Dot(Mathf.RoundToInt(x + dir * size * 0.5f), Mathf.RoundToInt(y - 1f), Eye);
            }

            for (int k = 0; k < 3; k++)
            {
                float t = ((frame + k * 2.7f) % AnimationFrames) / AnimationFrames;
                float bx = 306f + k * 4f + Mathf.Sin(t * 9f + k) * 1.5f, by = 188f - t * 36f;
                cv.Piece(Ellipse(bx, by, 1.4f + t * 0.6f, 1.4f + t * 0.6f), C(0.86f, 0.96f, 1f), 1f, (px, py, c) => px < bx ? Color.white : c, 0f);
            }

            return cv.Finish(C(0.10f, 0.20f, 0.30f), 0.35f);
        }

        // ---------- Comptoir ----------

        public const int CounterWidth = 128;
        public const int CounterHeight = 72;
        public static readonly Vector2 CounterPivot = new Vector2(0.5f, 2f / CounterHeight);

        /// <summary>Comptoir en bois vert d'eau : caisse, bocal de friandises en os, chat roux endormi en boule.</summary>
        public static Color[,] Counter() => Counter(0);

        /// <summary>Images du comptoir animé (le chat roux respire, remue la queue et ouvre un oeil) et durée de chacune.</summary>
        public const int CounterFrames = 8;
        public const float CounterFrameTime = 0.4f;

        /// <summary>Comptoir, image <paramref name="frame"/> de l'animation du chat roux.</summary>
        public static Color[,] Counter(int frame)
        {
            var cv = new VolumeCanvas(CounterWidth, CounterHeight);
            cv.Piece(Box(6, 40, 122, 70), MintDark, 2.5f, (x, y, c) => (x - 6) % 16 == 0 ? Darker(c, 0.8f) : c);   // façade
            cv.Piece(Ellipse(64f, 55f, 8f, 7f), Cream, 3f);                                                        // patte peinte
            foreach ((float tx, float ty) in new[] { (56f, 48f), (61f, 45f), (67f, 45f), (72f, 48f) })
            {
                cv.Piece(Ellipse(tx, ty, 2f, 2.2f), Cream, 1.5f);
            }

            cv.Piece(Box(2, 28, 126, 42), Wood, 4f, (x, y, c) => (x * 3 + y) % 19 == 0 ? Darker(c, 0.85f) : c);   // plateau

            // Caisse enregistreuse à gauche.
            cv.Piece(Box(12, 12, 40, 32), C(0.86f, 0.30f, 0.30f), 3f);
            cv.Piece(Box(16, 6, 36, 14), C(0.30f, 0.34f, 0.40f), 2f, (x, y, c) => y > 9 && x > 18 && x < 34 ? C(0.60f, 0.90f, 0.66f) : c);
            for (int k = 0; k < 6; k++)
            {
                cv.Piece(Box(16 + (k % 3) * 7, 18 + (k / 3) * 5, 21 + (k % 3) * 7, 21 + (k / 3) * 5), C(0.96f, 0.94f, 0.88f), 1f);
            }

            // Bocal de friandises en os.
            cv.Piece(Box(50, 12, 66, 32), Color.Lerp(Glass, Color.white, 0.3f), 3f, (x, y, c) => x < 54 ? C(0.96f, 0.99f, 1f) : c);
            cv.Piece(Box(49, 8, 67, 13), C(0.86f, 0.30f, 0.30f), 2f);
            foreach ((float ox, float oy) in new[] { (58f, 18f), (56f, 24f), (60f, 28f) })
            {
                cv.Piece(Union(Capsule(ox - 3f, oy, ox + 3f, oy, 1f), Ellipse(ox - 3.5f, oy - 1f, 1.3f, 1.3f), Ellipse(ox - 3.5f, oy + 1f, 1.3f, 1.3f),
                    Ellipse(ox + 3.5f, oy - 1f, 1.3f, 1.3f), Ellipse(ox + 3.5f, oy + 1f, 1.3f, 1.3f)), C(0.90f, 0.76f, 0.52f), 1f);
            }

            // Chat roux endormi en boule, à droite : il respire, le bout de sa queue bat, il ouvre un oeil à l'image 5.
            float phase = frame * Mathf.PI * 2f / CounterFrames, breath = Mathf.Sin(phase);
            cv.Piece(Ellipse(98f, 24f - breath * 0.5f, 16f, 9f + breath * 0.7f), Ginger, 5f, (x, y, c) => (x / 3 + y / 2) % 4 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(86f, 24f, 7f, 6f), Ginger, 4f);
            cv.Piece(Union((x, y) => y > 15 && y < 21 && Mathf.Abs(x - 82f) < (y - 15f) * 0.6f, (x, y) => y > 15 && y < 21 && Mathf.Abs(x - 89f) < (y - 15f) * 0.6f), Ginger, 2f);
            cv.Piece(Capsule(82f, 24f, 84f, 24f, 0.4f), Eye, 0.4f);
            if (frame == 5)
            {
                cv.Piece(Ellipse(88f, 24f, 1.6f, 1.4f), C(0.56f, 0.80f, 0.32f), 0.8f);   // un oeil vert entrouvert
                cv.Dot(88, 24, Eye);
            }
            else
            {
                cv.Piece(Capsule(87f, 24f, 89f, 24f, 0.4f), Eye, 0.4f);
            }

            float tip = Mathf.Sin(phase * 2f) * 3f;
            cv.Piece(Union(Capsule(110f, 30f, 96f, 31f, 1.6f), Capsule(96f, 31f, 86f + tip, 30f - Mathf.Abs(tip) * 0.6f, 1.6f)), Ginger, 1.5f);   // queue enroulée devant
            cv.Piece(Ellipse(86f + tip, 30f - Mathf.Abs(tip) * 0.6f, 2f, 1.7f), Cream, 1.2f);
            return cv.Finish(C(0.16f, 0.11f, 0.08f));
        }

        // ---------- Icône de l'inventaire ----------

        public const int PawSize = 20;

        /// <summary>Empreinte de patte crème (coussinet et quatre doigts), pour l'emplacement de l'animal dans l'inventaire.</summary>
        public static Color[,] PawIcon()
        {
            var p = new Color[PawSize, PawSize];
            Color fill = C(0.97f, 0.91f, 0.76f), shade = C(0.80f, 0.70f, 0.54f), ink = C(0.20f, 0.14f, 0.10f);
            void Blob(float cx, float cy, float rx, float ry)
            {
                for (int x = 0; x < PawSize; x++)
                {
                    for (int y = 0; y < PawSize; y++)
                    {
                        float u = (x + 0.5f - cx) / rx, v = (y + 0.5f - cy) / ry;
                        float d = u * u + v * v;
                        if (d <= 1f) p[x, y] = d > 0.55f && v < 0f ? shade : fill;
                    }
                }
            }

            // y depuis le bas : coussinet en bas, doigts au-dessus.
            Blob(10f, 6.5f, 5.2f, 4.4f);
            Blob(3.6f, 11.5f, 2f, 2.4f);
            Blob(7.6f, 15f, 2f, 2.5f);
            Blob(12.4f, 15f, 2f, 2.5f);
            Blob(16.4f, 11.5f, 2f, 2.4f);
            PixelArt.SelectiveOutline(p, ink, 0.6f);
            return p;
        }

        /// <summary>Icône de la minimap (16×16) : petite boutique crème au toit corail, porte vert d'eau, enseigne ronde.</summary>
        public static Color[,] Icon()
        {
            var p = new Color[16, 16];
            PixelArt.Rect(p, 2, 1, 13, 8, Cream);
            PixelArt.Rect(p, 1, 9, 14, 11, Coral);
            PixelArt.Rect(p, 3, 12, 12, 12, Coral);
            PixelArt.Rect(p, 6, 1, 9, 6, Mint);
            PixelArt.Rect(p, 3, 4, 4, 6, Glass);
            PixelArt.Rect(p, 11, 4, 12, 6, Glass);
            PixelArt.Rect(p, 6, 13, 9, 14, Mint);
            PixelArt.Set(p, 7, 13, Cream);
            PixelArt.Outline(p, C(0.16f, 0.11f, 0.08f));
            return p;
        }
    }
}
