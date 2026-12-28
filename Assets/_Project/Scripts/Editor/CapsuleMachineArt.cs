using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La machine à capsules de la boutique de vêtements, en volume : la grande (<see cref="Machine"/>, pour l'écran du tirage), la
    /// petite de la pièce (<see cref="Small"/>), et une capsule, fermée ou en deux moitiés. y compté depuis le haut.
    /// </summary>
    public static class CapsuleMachineArt
    {
        public const int Width = 112;
        public const int Height = 176;

        /// <summary>Images d'un tour de manivelle.</summary>
        public const int Turns = 8;

        /// <summary>Centre de la trappe et taille d'une capsule, sur la grande machine.</summary>
        public static readonly Vector2 Chute = new Vector2(56f, 150f);
        public const int CapsuleSize = 32;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Red = C(0.92f, 0.34f, 0.46f);
        private static readonly Color Plum = C(0.44f, 0.26f, 0.50f);
        private static readonly Color Brass = C(0.94f, 0.76f, 0.34f);
        private static readonly Color White = C(0.98f, 0.96f, 0.93f);
        private static readonly Color Ink = C(0.16f, 0.10f, 0.18f);

        /// <summary>Couleur du bas des capsules, de la plus commune à la plus rare.</summary>
        public static readonly Color[] Colors =
        {
            C(0.78f, 0.80f, 0.84f), C(0.36f, 0.78f, 0.42f), C(0.32f, 0.60f, 0.96f), C(0.70f, 0.42f, 0.94f), C(1f, 0.78f, 0.22f),
        };

        /// <summary>Grande machine : la manivelle au cran <paramref name="turn"/>, les capsules secouées dans le globe.</summary>
        public static Color[,] Machine(int turn, bool shaking, int blink = 0)
        {
            var cv = new VolumeCanvas(Width, Height);
            Draw(cv, 1f, turn, shaking ? turn : blink, shaking);
            return cv.Finish(Ink, 0.5f);
        }

        public const int SmallWidth = 58;
        public const int SmallHeight = 90;
        public const int SmallFrames = 8;

        /// <summary>Petite machine de la pièce : les ampoules du chapeau clignotent.</summary>
        public static Color[,] Small(int frame)
        {
            var cv = new VolumeCanvas(SmallWidth, SmallHeight);
            Draw(cv, 0.51f, 0, frame, false);
            return cv.Finish(Ink, 0.5f);
        }

        private static void Draw(VolumeCanvas cv, float s, int turn, int blink, bool shaking)
        {
            float cx = 56f * s;
            bool fine = s > 0.8f;
            System.Func<float, float, float, float, System.Func<float, float, bool>> box = (x0, y0, x1, y1) => Box(x0 * s, y0 * s, x1 * s, y1 * s);
            System.Func<float, float, float, float, System.Func<float, float, bool>> round = (x, y, rx, ry) => Ellipse(x * s, y * s, rx * s, ry * s);

            // Pieds, corps rose à filets dorés.
            cv.Piece(Union(box(20, 162, 36, 174), box(76, 162, 92, 174)), Brass, 3f * s);
            cv.Piece(box(14, 92, 98, 166), Red, 7f * s, (x, y, c) => fine && (x == 20 || x == 91) ? Darker(c, 0.78f) : c);
            cv.Piece(Union(box(12, 90, 100, 98), box(12, 160, 100, 168)), Brass, 3f * s);

            // Globe de verre : fond, capsules, reflet.
            cv.Piece(round(56, 56, 43, 41), C(0.56f, 0.76f, 0.88f), 3f * s, (x, y, c) => Color.Lerp(C(0.78f, 0.90f, 0.96f), c, y / (90f * s)));
            var random = new System.Random(5);
            for (int i = 0; i < 24; i++)
            {
                int row = i < 6 ? 0 : i < 13 ? 1 : i < 19 ? 2 : 3;
                int inRow = row == 0 ? i : row == 1 ? i - 6 : row == 2 ? i - 13 : i - 19;
                int count = row == 0 ? 6 : row == 1 ? 7 : row == 2 ? 6 : 5;
                float px = 56f + (inRow - (count - 1) * 0.5f) * 11.4f, py = 87f - row * 10f;
                if (shaking)
                {
                    px += Mathf.Sin((turn + i * 1.7f) * 2.1f) * 2.2f;
                    py -= Mathf.Abs(Mathf.Sin((turn + i) * 1.3f)) * (3f + row * 3f);
                }

                float dx = (px - 56f) / 37f, dy = (py - 56f) / 35f;
                float far = Mathf.Sqrt(dx * dx + dy * dy);
                if (far > 1f) { px = 56f + (px - 56f) / far; py = 56f + (py - 56f) / far; }
                Color color = Colors[i % 11 == 7 ? 4 : i % 7 == 3 ? 3 : random.Next(3)];
                float mid = py * s, tilt = (float)random.NextDouble() - 0.5f, at = px * s;
                cv.Piece(round(px, py, 6.2f, 6.2f), color, 3.5f * s, (x, y, c) =>
                {
                    float d = y - mid + (x - at) * tilt;
                    return d < -0.8f ? Color.Lerp(White, color, 0.12f) : fine && d < 0.6f ? Darker(color, 0.7f) : c;
                });
            }

            cv.Piece(Union(Capsule(24f * s, 48f * s, 30f * s, 32f * s, 2.6f * s), round(35, 25, 2.6f, 2.4f)), Color.white, 0.8f);

            // Chapeau doré et ses ampoules, bouton rose au sommet.
            cv.Piece((x, y) => y > 11f * s && y < 24f * s && Mathf.Abs(x - cx) < (26f + (y / s - 11f) * 0.9f) * s, Plum, 4f * s);
            cv.Piece(box(18, 22, 94, 28), Brass, 2f * s);
            for (int i = 0; i < 6; i++)
            {
                bool lit = (i + blink) % 2 == 0;
                cv.Piece(round(26 + i * 12, 25, fine ? 2.4f : 3f, fine ? 2.4f : 3f), lit ? C(1f, 0.98f, 0.74f) : C(0.82f, 0.46f, 0.24f), 1f);
            }

            cv.Piece(round(56, 8, 7, 7), Red, 3f * s);
            if (fine) foreach (int o in new[] { -2, 2 }) { cv.Dot(56 + o, 7, Ink); cv.Dot(56 + o, 9, Ink); }

            // Fente à pièces, manivelle, trappe.
            cv.Piece(box(74, 104, 90, 126), Brass, 2.5f * s);
            cv.Piece(box(80, 108, 84, 122), Ink, 0.6f);
            cv.Piece(round(46, 116, 16, 16), White, 3f * s);
            cv.Piece(round(46, 116, 12, 12), C(0.72f, 0.74f, 0.80f), 3f * s);
            float a = turn * Mathf.PI * 2f / Turns, ux = Mathf.Cos(a), uy = Mathf.Sin(a);
            cv.Piece(Capsule((46f - ux * 11f) * s, (116f - uy * 11f) * s, (46f + ux * 11f) * s, (116f + uy * 11f) * s, 3.6f * s), Brass, 3f * s);
            cv.Piece(round(46f + ux * 11f, 116f + uy * 11f, 4.2f, 4.2f), Plum, 2.5f * s);
            cv.Piece(box(36, 136, 76, 160), Brass, 3f * s);
            cv.Piece((x, y) => box(39, 139, 73, 160)(x, y) && (y > 148f * s || round(56, 150, 17, 11)(x, y)), C(0.20f, 0.12f, 0.24f), 1f);
        }

        /// <summary>Capsule : 0 fermée, 1 couvercle transparent, 2 moitié du bas (la couleur de la rareté).</summary>
        public static Color[,] CapsuleArt(int rarity, int part)
        {
            var cv = new VolumeCanvas(CapsuleSize, CapsuleSize);
            Color color = Colors[rarity];
            if (part != 1) cv.Piece((x, y) => y >= 13f && Ellipse(16f, 16f, 13f, 13.5f)(x, y), color, 7f, (x, y, c) => (x + y) % 9 == 0 && y > 19 ? Darker(c, 1.14f) : c);

            // Couvercle transparent : on devine un vêtement plié et son noeud, reflet à gauche.
            if (part == 0)
            {
                cv.Piece(Ellipse(16f, 11.5f, 8.5f, 5f), Darker(color, 0.86f), 3f);
                cv.Piece(Union(Ellipse(12.8f, 7.6f, 3f, 2f), Ellipse(19.2f, 7.6f, 3f, 2f)), White, 1.5f);
            }

            Color glass = C(0.72f, 0.90f, 0.98f);
            if (part != 2) cv.Piece((x, y) => y < 15f && Ellipse(16f, 16f, 13.5f, 14f)(x, y) && (part == 1 || y < 4.5f || !Ellipse(16f, 16f, 11.5f, 12f)(x, y)), glass, 3f);
            if (part != 2) cv.Piece(Capsule(7.5f, 11f, 10f, 6.5f, 1f), Color.white, 0.6f);
            cv.Piece(part == 1 ? Box(1.5f, 12f, 30.5f, 15f) : Box(1.5f, 13f, 30.5f, 17f), part == 1 ? Darker(glass, 0.86f) : Darker(color, 0.78f), 1.5f);
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Douze rayons blancs autour du centre (teintés selon la rareté à l'écran).</summary>
        public static Color[,] Rays() => Mask(310, (dx, dy) => Mathf.Abs(Mathf.Repeat(Mathf.Atan2(dy, dx) * 6f / Mathf.PI, 1f) - 0.5f) < 0.15f);

        /// <summary>Disque blanc, teinté à l'écran.</summary>
        public static Color[,] Glow() => Mask(64, (dx, dy) => dx * dx + dy * dy < 31f * 31f);

        /// <summary>Anneau blanc autour de la manivelle : il se remplit quand on tourne.</summary>
        public static Color[,] Ring() => Mask(50, (dx, dy) => dx * dx + dy * dy < 24f * 24f && dx * dx + dy * dy > 21.5f * 21.5f);

        private static Color[,] Mask(int size, System.Func<float, float, bool> inside)
        {
            var p = new Color[size, size];
            for (int x = 0; x < size; x++) for (int y = 0; y < size; y++) if (inside(x + 0.5f - size * 0.5f, y + 0.5f - size * 0.5f)) p[x, y] = Color.white;
            return p;
        }

        /// <summary>Le ticket d'un doublon : carton crème, liseré doré, un bouton imprimé.</summary>
        public static Color[,] Ticket()
        {
            var cv = new VolumeCanvas(28, 18);
            cv.Piece((x, y) => x > 1 && x < 27 && y > 2 && y < 16 && !Ellipse(1f, 9f, 2.6f, 2.6f)(x, y) && !Ellipse(27f, 9f, 2.6f, 2.6f)(x, y), C(1f, 0.92f, 0.70f), 2f,
                (x, y, c) => y == 4 || y == 13 ? Brass : x == 20 && y % 2 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece(Ellipse(12f, 9f, 4f, 3.6f), Red, 1.5f);
            cv.Dot(11, 9, Ink);
            cv.Dot(13, 9, Ink);
            return cv.Finish(Ink, 0.5f);
        }
    }
}
