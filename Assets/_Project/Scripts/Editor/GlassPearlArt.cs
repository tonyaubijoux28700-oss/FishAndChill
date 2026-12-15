using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact de la Guêpe de mer (Grande Barrière) : la Perle de verre, une grosse bille de verre bleuté où dort un oeil de méduse
    /// cerclé d'or, des volutes violettes autour. Une griffe d'argent terni la tient par le haut, des filaments de verre perlés
    /// pendent dessous. Même cadre que l'Idole de corail (48×64), coupée en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class GlassPearlArt
    {
        public const int Width = LegendArt.IdolWidth;
        public const int Height = LegendArt.IdolHeight;
        public const int Fragments = 4;

        private const float Cx = 24f, Cy = 29f, R = 16f;   // y depuis le haut

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Glass = C(0.30f, 0.56f, 0.70f);
        private static readonly Color Deep = C(0.07f, 0.13f, 0.26f);
        private static readonly Color Violet = C(0.58f, 0.34f, 0.80f);
        private static readonly Color Gold = C(1f, 0.78f, 0.34f);
        private static readonly Color Ember = C(0.80f, 0.36f, 0.12f);
        private static readonly Color Silver = C(0.60f, 0.64f, 0.70f);

        /// <summary>L'intérieur de la perle : volutes violettes, oeil à demi endormi, verre plus clair au bord.</summary>
        private static Color Inside(int x, int y, Color c)
        {
            float dx = x + 0.5f - Cx, dy = y + 0.5f - Cy, d = Mathf.Sqrt(dx * dx + dy * dy) / R;
            float swirl = Mathf.Sin(Mathf.Atan2(dy, dx) * 3f + d * 7f + Noise(x / 4f, y / 4f) * 2f);
            Color inner = Color.Lerp(Deep, Violet, Mathf.Clamp01(swirl) * 0.75f * Mathf.InverseLerp(0.35f, 0.6f, d));
            Color k = Color.Lerp(inner, Glass, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.62f, 1f, d)));

            // L'oeil : iris d'or, pupille noire, paupière de verre à demi baissée.
            float eye = Mathf.Sqrt(dx * dx + dy * dy);
            if (eye < 8f) k = C(0.03f, 0.04f, 0.09f);
            if (eye < 7f)
            {
                k = eye < 3.2f ? C(0.02f, 0.02f, 0.05f) : Color.Lerp(Gold, Ember, (eye - 3.2f) / 4f);
                if (dy < -2.4f + dx * dx * 0.05f) k = Color.Lerp(Violet, Deep, dy > -3.8f + dx * dx * 0.05f ? 0.15f : 0.5f);
            }

            // Le reflet de la lumière sur le verre.
            if (d > 0.7f && d < 0.84f && dx < -3f && dy < -3f) k = C(0.86f, 0.97f, 1f);
            return k;
        }

        public static Color[,] Pearl()
        {
            var cv = new VolumeCanvas(Width, Height);

            // Les filaments de verre, chacun fini par une perle.
            (float X, float Sway, float End)[] strands = { (14f, -4f, 54f), (20f, -2f, 60f), (28f, 2f, 61f), (34f, 4f, 55f) };
            foreach ((float x, float sway, float end) in strands)
            {
                List<Vector2> path = Curve(new Vector2(x, Cy + 10f), new Vector2(x + sway * 1.6f, (Cy + end) * 0.5f + 5f), new Vector2(x + sway * 0.4f, end), 12);
                cv.Piece(Tube(path, 1.5f, 1f), Glass, 1f, (px, py, c) => py % 4 == 0 ? Color.Lerp(Violet, Color.white, 0.35f) : c, 0.95f, 0.6f);
                cv.Piece(Ellipse(x + sway * 0.4f, end, 2.2f, 2.2f), Violet, 1.6f, null, 1f, 0.6f);
            }

            cv.Piece(Ellipse(Cx, Cy, R, R), Glass, 6f, Inside, 1f, 0.75f);

            // L'anneau et la griffe d'argent à quatre doigts.
            cv.Piece(Ring(Cx, 5.5f, 4.4f, 4.4f, 1.8f), Silver, 1.4f, null, 1f, 0.5f);
            foreach (float side in new[] { -1f, 1f })
            {
                cv.Piece(Tube(Curve(new Vector2(Cx, 11f), new Vector2(Cx + side * 14f, 11f), new Vector2(Cx + side * 15.5f, 25f), 14), 2f, 0.9f), Silver, 1.6f, (x, y, c) => Hash(x, y) < 0.12f ? Darker(c, 0.7f) : c, 1f, 0.5f);
                cv.Piece(Tube(Curve(new Vector2(Cx, 11f), new Vector2(Cx + side * 6f, 12f), new Vector2(Cx + side * 6.5f, 18.5f), 10), 1.5f, 0.8f), Silver, 1.4f, null, 1f, 0.5f);
            }

            cv.Piece(Ellipse(Cx, 11.5f, 5f, 2.6f), Silver, 2f, (x, y, c) => x % 3 == 0 ? Darker(c, 0.7f) : c, 1f, 0.5f);
            return cv.Finish(C(0.04f, 0.06f, 0.14f), 0.65f);
        }

        /// <summary>Numéro du fragment d'un pixel (y depuis le bas) : la griffe, deux moitiés de la perle, les filaments ; cassures dentelées.</summary>
        public static int PieceOf(int x, int y)
        {
            float down = Height - 1 - y + (Mathf.PingPong(x * 0.9f, 3f) - 1.5f);
            if (down < 19f) return 0;
            if (down > 42f) return 3;
            return x + (Mathf.PingPong(y * 0.9f, 3f) - 1.5f) < Cx ? 1 : 2;
        }

        public static Color[,] Piece(int piece) => LegendArt.Cut(Pearl(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Pearl());
    }
}
