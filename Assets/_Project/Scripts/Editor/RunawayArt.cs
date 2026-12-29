using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les cachettes des trois animaux en fuite (quête « Visite de l'île ») : le tonneau à pattes de chat, la girouette de
    /// Mamie Rose, le rocher à l'étoile de mer, l'oeuf et le ver. 32 px par case, posés par <see cref="PetHuntSetup"/>.
    /// </summary>
    public static class RunawayArt
    {
        public const int BarrelFrames = 4;
        private const int BarrelWide = 52;
        private const int BarrelHigh = 48;

        private static readonly Color Ink = new Color(0.13f, 0.10f, 0.12f);
        private static readonly Color FurInk = new Color(0.23f, 0.10f, 0.03f);
        private static readonly Color Fur = new Color(0.85f, 0.52f, 0.17f);
        private static readonly Color FurDark = new Color(0.62f, 0.32f, 0.10f);
        private static readonly Color Paw = new Color(0.96f, 0.90f, 0.80f);
        private static readonly Color Iron = new Color(0.28f, 0.29f, 0.34f);
        private static readonly Color Gold = new Color(0.94f, 0.74f, 0.28f);

        /// <summary>Le tonneau seul, posé à côté.</summary>
        public static Color[,] EmptyBarrel() => Compose(false, 0, false);

        /// <summary>Le tonneau qui marche : quatre pattes rousses, la queue qui dépasse à gauche.</summary>
        public static Color[,] WalkingBarrel(int frame) => Compose(true, frame, true);

        /// <summary>Le tonneau figé : seule la queue le trahit.</summary>
        public static Color[,] StillBarrel(int frame) => Compose(false, frame * 2, true);

        /// <summary>L'image a l'origine en bas, comme les dessins finis de <see cref="VolumeCanvas"/>.</summary>
        private static Color[,] Compose(bool walking, int frame, bool cat)
        {
            var p = new Color[BarrelWide, BarrelHigh];
            Color[,] barrel = VolumeDecorArt.Barrel();
            int left = (BarrelWide - barrel.GetLength(0)) / 2;
            int up = walking ? 7 + (frame % 2) * 2 : 0;
            for (int x = 0; x < BarrelWide; x++)
            {
                for (int y = 0; y < 7; y++)
                {
                    float dx = (x - BarrelWide * 0.5f + 0.5f) / 15f, dy = (y - 3f) / 3.4f;
                    if (dx * dx + dy * dy < 1f) p[x, y] = new Color(0.04f, 0.08f, 0.06f, 0.28f);
                }
            }

            void Block(int x, int y, int w, int h, Color color)
            {
                for (int i = x; i < x + w; i++) for (int j = y; j < y + h; j++) if (i >= 0 && j >= 0 && i < BarrelWide && j < BarrelHigh) p[i, j] = color;
            }

            if (walking)
            {
                for (int leg = 0; leg < 4; leg++)
                {
                    int lift = (leg + frame) % 2 == 0 ? 2 : 0;
                    int x = left + 4 + leg * 6 - (frame / 2 % 2);
                    Block(x - 1, 1 + lift, 6, 11, FurInk);
                    Block(x, 2 + lift, 4, 9, Fur);
                    Block(x, 6 + lift, 4, 2, FurDark);
                    Block(x, 2 + lift, 4, 2, Paw);
                }
            }

            if (cat)
            {
                int sway = new[] { 0, 1, 2, 1 }[frame % 4];
                (int x, int y)[] tail = { (left + 1, up + 9), (left - 2, up + 9), (left - 5, up + 10), (left - 7, up + 13), (left - 8 + sway / 2, up + 16), (left - 8 + sway, up + 19), (left - 7 + sway, up + 22) };
                foreach ((int x, int y) in tail) Block(x - 3, y - 3, 7, 7, FurInk);
                for (int i = 0; i < tail.Length; i++) Block(tail[i].x - 2, tail[i].y - 2, 5, 5, i == tail.Length - 1 ? Paw : i % 2 == 0 ? Fur : FurDark);
            }

            for (int x = 0; x < barrel.GetLength(0); x++)
            {
                for (int y = 0; y < barrel.GetLength(1); y++)
                {
                    Color c = barrel[x, y];
                    int ty = y + up + 1;
                    if (c.a > 0.5f && ty < BarrelHigh) p[left + x, ty] = c;
                }
            }

            return p;
        }

        public static Color[,] Mast()
        {
            var cv = new VolumeCanvas(8, 26);
            cv.Piece(VolumeCanvas.Box(2.5f, 2f, 5.5f, 26f), Iron, 1.5f);
            cv.Piece(VolumeCanvas.Ellipse(4f, 18f, 3f, 3f), Gold, 3f);
            return cv.Finish(Ink);
        }

        public static Color[,] Arrow()
        {
            var cv = new VolumeCanvas(40, 14);
            cv.Piece(VolumeCanvas.Box(5f, 6f, 32f, 8.6f), Iron, 1.2f);
            cv.Piece((x, y) => x > 29f && x < 39f && Mathf.Abs(y - 7.2f) < (39f - x) * 0.6f, Gold, 2f);
            cv.Piece((x, y) => x > 1f && x < 10f && Mathf.Abs(y - 7.2f) < 5.5f - (x - 1f) * 0.3f && Mathf.Abs(y - 7.2f) > (4f - x) * 0.9f, Gold, 2f);
            return cv.Finish(Ink);
        }

        public static Color[,] Egg()
        {
            var cv = new VolumeCanvas(12, 14);
            cv.Piece(VolumeCanvas.Ellipse(6f, 7.5f, 4.2f, 5.2f), new Color(0.96f, 0.90f, 0.80f), 5f);
            return cv.Finish(Ink);
        }

        public static Color[,] Worm()
        {
            var cv = new VolumeCanvas(16, 10);
            cv.Piece((x, y) => x > 1.5f && x < 14.5f && Mathf.Abs(y - 5f - Mathf.Sin(x * 0.75f) * 1.6f) < 1.9f, new Color(0.88f, 0.52f, 0.48f), 2f,
                (x, y, c) => x % 3 == 0 ? VolumeCanvas.Darker(c, 0.84f) : c);
            return cv.Finish(Ink);
        }

        /// <summary>Un rocher de la plage, mais une étoile de mer s'y est posée.</summary>
        public static Color[,] Rock()
        {
            Color[,] p = VolumeIslandArt.Rock(0);
            Color red = new Color(0.54f, 0.18f, 0.08f), orange = new Color(0.94f, 0.48f, 0.24f), light = new Color(1f, 0.68f, 0.40f);
            const int cx = 10, cy = 15;
            foreach ((int x, int y) in new[] { (0, 0), (1, 0), (2, 0), (3, 0), (-1, 0), (-2, 0), (-3, 0), (0, 1), (0, 2), (0, 3), (1, -1), (2, -2), (-1, -1), (-2, -2), (1, 1), (-1, 1) })
            {
                for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if (p[cx + x + i, cy + y + j].a > 0.5f && p[cx + x + i, cy + y + j] != orange) p[cx + x + i, cy + y + j] = red;
            }

            foreach ((int x, int y) in new[] { (0, 0), (1, 0), (2, 0), (3, 0), (-1, 0), (-2, 0), (-3, 0), (0, 1), (0, 2), (0, 3), (1, -1), (2, -2), (-1, -1), (-2, -2), (1, 1), (-1, 1) })
            {
                p[cx + x, cy + y] = x == 0 && y >= 0 ? light : orange;
            }

            return p;
        }
    }
}
