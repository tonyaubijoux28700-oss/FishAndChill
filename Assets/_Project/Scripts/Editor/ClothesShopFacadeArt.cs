using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Façade de la boutique de vêtements « Le Fil à l'eau » en volume (160×144, 32 px par case, y depuis le haut), porte à
    /// x = 80 : murs lavande, toit d'ardoise bleue, mannequins en vitrine, bobine et bouton géants, linge qui sèche.
    /// </summary>
    public static class ClothesShopFacadeArt
    {
        public const int Width = 160;
        public const int Height = 144;

        /// <summary>Images du linge et de l'enseigne dans le vent.</summary>
        public const int Frames = 4;

        public static readonly Vector2 Pivot = new Vector2(0.5f, 6f / Height);

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Wall = C(0.80f, 0.72f, 0.90f);
        private static readonly Color Plum = C(0.44f, 0.26f, 0.50f);
        private static readonly Color Slate = C(0.32f, 0.44f, 0.64f);
        private static readonly Color Rose = C(0.94f, 0.46f, 0.60f);
        private static readonly Color White = C(0.98f, 0.96f, 0.93f);
        private static readonly Color Wood = C(0.66f, 0.45f, 0.27f);
        private static readonly Color WoodDark = C(0.36f, 0.23f, 0.18f);
        private static readonly Color Brass = C(0.92f, 0.74f, 0.34f);
        private static readonly Color Glass = C(0.66f, 0.86f, 0.92f);
        private static readonly Color Ink = C(0.15f, 0.14f, 0.18f);
        private static readonly Color Leaf = C(0.32f, 0.62f, 0.36f);

        public static Color[,] Exterior(int frame = 0)
        {
            var cv = new VolumeCanvas(Width, Height);
            float wind = Mathf.Sin(frame * Mathf.PI * 2f / Frames);

            // Murs lavande à colombages clairs, soubassement prune.
            cv.Piece(Box(10, 60, 150, 134), Wall, 2.5f, (x, y, c) => (x * 5 + y * 11) % 37 == 0 ? Darker(c, 0.92f) : (x * 3 + y * 7) % 41 == 0 ? Darker(c, 1.06f) : c);
            cv.Piece(Box(6, 126, 154, 138), Plum, 2.5f, (x, y, c) => (x + (y > 131 ? 7 : 0)) % 14 == 0 || y == 131 ? Darker(c, 0.78f) : c);
            cv.Piece(Union(Box(6, 60, 13, 136), Box(147, 60, 154, 136)), White, 2f, (x, y, c) => y % 16 == 0 ? Darker(c, 0.8f) : c);

            // Vitrines : un ciré jaune à gauche, un manteau de pirate et son tricorne à droite.
            Window(cv, 18, 90, 60, 124);
            Window(cv, 100, 90, 142, 124);
            Mannequin(cv, 31f, C(0.99f, 0.80f, 0.16f), 1);
            Mannequin(cv, 48f, C(0.80f, 0.20f, 0.20f), 2);
            Mannequin(cv, 113f, C(0.68f, 0.14f, 0.18f), 3);
            Mannequin(cv, 130f, C(0.42f, 0.54f, 0.66f), 4);

            // Auvents rayés rose et blanc, bord festonné.
            cv.Piece((x, y) => (x > 12 && x < 65 || x > 95 && x < 148) && y > 76 && y < 88 + 2.4f * Mathf.Abs(Mathf.Sin(x * Mathf.PI / 8f)), Rose, 5f,
                (x, y, c) => x / 8 % 2 == 0 ? c : White);

            // Porte prune à carreaux, poignée en bouton, couronne de tissu.
            cv.Piece(Union(Box(61, 88, 99, 136), Ellipse(80f, 88f, 19f, 9f)), White, 2f);
            cv.Piece(Union(Box(65, 90, 95, 136), Ellipse(80f, 90f, 15f, 7f)), Plum, 3f, (x, y, c) => x == 80 ? Darker(c, 0.7f) : c);
            foreach (int gx in new[] { 68, 83 })
            {
                cv.Piece(Box(gx, 92, gx + 9, 112), Glass, 1.5f, (x, y, c) => x - gx + y - 92 > 8 && x - gx + y - 92 < 13 ? C(0.94f, 0.99f, 1f) : (y - 92) % 10 == 9 ? Plum : Color.Lerp(c, C(1f, 0.90f, 0.70f), 0.45f));
                cv.Piece(Box(gx, 117, gx + 9, 131), Darker(Plum, 1.18f), 2f);
            }

            Button(cv, 91f, 115f, 2.4f, Brass);

            // Toit d'ardoise à deux pans, faîtière claire, lucarne ronde en forme de bouton.
            cv.Piece((x, y) => y > 14 && y < 66 && Mathf.Abs(x - 80f) < 48f + (y - 14f) * 32f / 52f, Slate, 7f, Slates);
            cv.Piece(Capsule(33f, 14f, 127f, 14f, 3.5f), Darker(Slate, 1.25f), 3f, (x, y, c) => x % 9 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(8, 61, 152, 66), White, 2f, (x, y, c) => x % 18 == 0 ? Darker(c, 0.82f) : c);

            // Le bouton géant, cousu au toit de deux gros fils.
            Button(cv, 80f, 38f, 18f, Rose);

            // Bobine de fil et aiguille sur la cheminée ; ciseaux au mur.
            Spool(cv, 124f, 10f, C(0.30f, 0.72f, 0.70f));
            cv.Piece(Capsule(136f, 3f, 114f, 27f, 0.8f), C(0.86f, 0.88f, 0.92f), 0.8f);

            // Enseigne suspendue : un cintre et une petite robe, qui se balance.
            float sway = wind * 1.6f;
            cv.Piece(Union(Capsule(80f, 64f, 80f + sway * 0.3f, 70f, 0.6f), Capsule(80f + sway * 0.3f, 70f, 72f + sway, 74f, 0.7f), Capsule(80f + sway * 0.3f, 70f, 88f + sway, 74f, 0.7f)), Brass, 0.7f);
            cv.Piece((x, y) =>
            {
                float px = x - 80f - sway;
                if (y < 73f || y > 87f) return false;
                float half = y < 78f ? 5.5f - (y - 73f) * 0.5f : 3f + (y - 78f) * 0.75f;
                return Mathf.Abs(px) < half && !(y < 75f && Mathf.Abs(px) < 1.8f);
            }, C(0.30f, 0.72f, 0.70f), 3f, (x, y, c) => (int)y == 78 ? White : y > 84 ? Darker(c, 0.85f) : (x + y) % 5 == 0 && y > 79 ? White : c);

            // Fil à linge tendu entre deux poteaux au-dessus de l'auvent droit : pull, chaussette, short.
            cv.Piece(Capsule(98f, 69f, 146f, 69f, 0.4f), WoodDark, 0.4f);
            Laundry(cv, 104f, C(0.86f, 0.24f, 0.24f), 0, wind);
            Laundry(cv, 119f, C(0.98f, 0.80f, 0.24f), 1, -wind);
            Laundry(cv, 134f, C(0.30f, 0.52f, 0.86f), 2, wind);

            // Bacs de lavande, portant à vêtements et panier de pelotes.
            foreach (int bx in new[] { 40, 120 })
            {
                cv.Piece(Box(bx - 19, 124, bx + 19, 131), Wood, 2.5f);
                for (int i = 0; i < 7; i++)
                {
                    float fx = bx - 16 + i * 5.4f, tip = 115f + (i % 3) * 1.5f;
                    cv.Piece(Capsule(fx, 124f, fx + wind * 0.8f, tip + 3f, 0.8f), Leaf, 0.8f);
                    cv.Piece(Ellipse(fx + wind, tip, 1.6f, 3f), i % 2 == 0 ? C(0.62f, 0.42f, 0.86f) : C(0.76f, 0.56f, 0.94f), 1.5f);
                }
            }

            cv.Piece(Ellipse(147f, 135f, 8f, 5f), Wood, 3f, (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 0.78f) : c);
            Yarn(cv, 143f, 129f, Rose);
            Yarn(cv, 150f, 129.5f, C(0.30f, 0.72f, 0.70f));
            Yarn(cv, 147f, 125.5f, C(1f, 0.82f, 0.32f));
            Spool(cv, 12f, 129f, Rose);

            Color[,] p = cv.Finish(C(0.16f, 0.10f, 0.16f));
            for (int x = 2; x < Width - 2; x++)
                for (int y = 0; y < 6; y++)
                    if (p[x, y].a < 0.01f) p[x, y] = C(0.05f, 0.15f, 0.08f, 0.3f);
            for (int x = 64; x <= 96; x++)
                for (int y = 0; y <= 4; y++)
                    p[x, y] = y == 0 || y == 4 ? Plum : x % 8 == 0 ? White : Darker(Rose, 0.9f);
            return p;
        }

        private static Color Slates(int x, int y, Color c)
        {
            int row = y / 6, col = (x + row % 2 * 5) % 10;
            if (y % 6 == 5) return Darker(c, 0.7f);
            return col == 0 ? Darker(c, 0.8f) : (x / 10 * 7 + row * 5) % 6 == 0 ? Darker(c, 1.16f) : y % 6 < 2 ? Darker(c, 1.08f) : c;
        }

        private static void Window(VolumeCanvas cv, int x0, int y0, int x1, int y1)
        {
            cv.Piece(Box(x0 - 3, y0 - 3, x1 + 3, y1 + 3), White, 2f);
            cv.Piece(Box(x0, y0, x1, y1), Glass, 1.5f, (x, y, c) => Color.Lerp(C(1f, 0.90f, 0.70f), C(0.72f, 0.54f, 0.72f), (y - y0) / (float)(y1 - y0)));
        }

        /// <summary>Mannequin de couturière sur pied : 1 ciré, 2 pull rayé, 3 pirate, 4 requin.</summary>
        private static void Mannequin(VolumeCanvas cv, float cx, Color cloth, int kind)
        {
            cv.Piece(Union(Capsule(cx, 112f, cx, 122f, 0.8f), Capsule(cx - 4f, 122f, cx + 4f, 122f, 0.9f)), WoodDark, 0.8f);
            cv.Piece(Ellipse(cx, 98f, 3f, 3.4f), C(0.92f, 0.80f, 0.64f), 2.5f);
            cv.Piece((x, y) => y > 101 && y < (kind == 2 ? 114 : 118) && Mathf.Abs(x - cx) < (y < 104 ? 3f + (y - 101f) * 1.2f : 6f + (kind == 2 ? 0f : (y - 104f) * 0.1f)), cloth, 4f, (x, y, c) =>
            {
                float dx = x - cx;
                if (kind == 1) return Mathf.Abs(dx) < 0.8f ? Darker(c, 0.75f) : Mathf.Abs(dx + 2f) < 0.7f && y % 4 == 0 ? White : c;
                if (kind == 2) return y % 4 < 2 ? White : c;
                if (kind == 3) return Mathf.Abs(dx) < 2f ? (y > 109 && y < 112 ? Ink : White) : Mathf.Abs(dx) < 3f ? Brass : c;
                return Mathf.Abs(dx) < 3.2f && y > 104 ? White : c;
            });
            if (kind == 1) cv.Piece(Union((x, y) => y < 97 && Ellipse(cx, 97f, 4.4f, 4.6f)(x, y), Capsule(cx - 6f, 97f, cx + 6f, 97f, 1f)), cloth, 2.5f);
            if (kind == 2) { cv.Piece((x, y) => y < 97 && Ellipse(cx, 96.5f, 4f, 4f)(x, y), cloth, 2f); cv.Piece(Ellipse(cx, 92f, 1.7f, 1.6f), White, 1.5f); }
            if (kind == 3) { cv.Piece((x, y) => y > 90 && y < 97.5f && Mathf.Abs(x - cx) < 2.5f + (y - 90f) * 0.8f, Ink, 2f, (x, y, c) => y > 95.5f ? Brass : c); cv.Dot((int)cx, 94, White); }
            if (kind == 4)
            {
                cv.Piece((x, y) => Ellipse(cx, 97.5f, 5.2f, 5.6f)(x, y) && !(y > 97 && Mathf.Abs(x - cx) < 2.6f), cloth, 3f, (x, y, c) => y == 96 && Mathf.Abs(x - cx) < 4f ? (x % 2 == 0 ? White : C(0.52f, 0.12f, 0.18f)) : c);
                cv.Piece((x, y) => y > 87.5f && y < 93f && x > cx - 2.5f && x < cx - 2.5f + (y - 87.5f) * 1.1f, cloth, 1.5f);
                cv.Dot((int)cx - 3, 94, Ink);
                cv.Dot((int)cx + 3, 94, Ink);
            }
        }

        private static void Button(VolumeCanvas cv, float cx, float cy, float r, Color color)
        {
            cv.Piece(Ellipse(cx, cy, r, r), Darker(color, 0.8f), r * 0.4f);
            cv.Piece(Ellipse(cx, cy, r * 0.8f, r * 0.8f), color, r * 0.25f);
            if (r < 4f) return;
            foreach ((float dx, float dy) in new[] { (-1f, -1f), (1f, -1f), (-1f, 1f), (1f, 1f) }) cv.Piece(Ellipse(cx + dx * r * 0.26f, cy + dy * r * 0.26f, r * 0.13f, r * 0.13f), Ink, 1f);
            cv.Piece(Union(Capsule(cx - r * 0.26f, cy - r * 0.26f, cx + r * 0.26f, cy + r * 0.26f, 1.1f), Capsule(cx + r * 0.26f, cy - r * 0.26f, cx - r * 0.26f, cy + r * 0.26f, 1.1f)), White, 1f);
        }

        private static void Spool(VolumeCanvas cv, float cx, float top, Color thread)
        {
            cv.Piece(Box(cx - 5f, top, cx + 5f, top + 9f), thread, 4f, (x, y, c) => y % 2 == 0 ? Darker(c, 0.82f) : c);
            cv.Piece(Box(cx - 7f, top - 3f, cx + 7f, top), Wood, 1.5f);
            cv.Piece(Box(cx - 7f, top + 9f, cx + 7f, top + 12f), Wood, 1.5f);
        }

        private static void Yarn(VolumeCanvas cv, float cx, float cy, Color color) =>
            cv.Piece(Ellipse(cx, cy, 4.2f, 4f), color, 3f, (x, y, c) => (x + y * 2) % 4 == 0 ? Darker(c, 0.78f) : (x * 2 - y + 40) % 6 == 0 ? Darker(c, 1.15f) : c);

        private static void Laundry(VolumeCanvas cv, float cx, Color color, int kind, float wind)
        {
            float Lean(float y) => (y - 69f) * wind * 0.14f;
            if (kind == 0) cv.Piece((x, y) => y > 68 && y < 79 && Mathf.Abs(x - cx - Lean(y)) < (y < 72.5f ? 6.5f : 4f), color, 2f, (x, y, c) => y == 74 || y == 76 ? White : c);
            else if (kind == 1) cv.Piece((x, y) => y > 68 && y < 80 && x > cx - 2.5f + Lean(y) && x < cx + (y > 76 ? 5.5f : 2f) + Lean(y), color, 1.8f, (x, y, c) => y < 71 || y % 4 == 0 ? White : c);
            else cv.Piece((x, y) => y > 68 && y < 78 && Mathf.Abs(x - cx - Lean(y)) < 5.5f && !(y > 73 && Mathf.Abs(x - cx - Lean(y)) < 0.8f), color, 2f, (x, y, c) => y == 69 ? White : c);
            cv.Dot((int)cx - 2, 68, Wood);
            cv.Dot((int)cx + 2, 68, Wood);
        }
    }
}
