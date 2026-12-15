using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce que partagent les artefacts des légendes : un objet simple, l'oeil du boss au milieu, un ou deux traits de lui autour (48×64).
    /// Couleurs, oeil serti, crocs, anneau, lueur, et la coupe en quatre fragments. y depuis le haut en dessinant.
    /// </summary>
    public static class RelicShapes
    {
        public const int W = LegendArt.IdolWidth, H = LegendArt.IdolHeight;

        public static Color C(float r, float g, float b) => new Color(r, g, b, 1f);
        public static Vector2 V(float x, float y) => new Vector2(x, y);

        public static readonly Color Gold = C(1f, 0.76f, 0.30f);
        public static readonly Color Ember = C(0.80f, 0.34f, 0.10f);
        public static readonly Color Ice = C(0.56f, 0.94f, 1f);
        public static readonly Color DeepIce = C(0.12f, 0.44f, 0.66f);
        public static readonly Color Ivory = C(0.94f, 0.88f, 0.72f);
        public static readonly Color Bronze = C(0.66f, 0.46f, 0.22f);
        public static readonly Color Verdigris = C(0.30f, 0.60f, 0.50f);
        public static readonly Color Night = C(0.04f, 0.03f, 0.07f);
        public static readonly Color Ink = C(0.05f, 0.04f, 0.08f);

        // ---------- Morceaux communs ----------

        /// <summary>Un oeil serti : cerclage, iris qui fonce vers le bord, pupille en fente, reflet.</summary>
        public static void Eye(VolumeCanvas cv, float cx, float cy, float rx, float ry, Color iris, Color rim, Color setting, float slit = 1.3f)
        {
            cv.Piece(Ellipse(cx, cy, rx + 2f, ry + 2f), setting, 1.8f, null, 0.8f, 0.5f);
            cv.Piece(Ellipse(cx, cy, rx, ry), iris, 2f, (x, y, c) =>
            {
                float u = (x + 0.5f - cx) / rx, v = (y + 0.5f - cy) / ry, d = Mathf.Sqrt(u * u + v * v);
                if (Mathf.Abs(x + 0.5f - cx) < slit * (1f - v * v) && Mathf.Abs(v) < 0.92f) return Night;
                return Color.Lerp(c, rim, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1f, d)));
            }, 1f, 0.85f);
            cv.Dot(Mathf.RoundToInt(cx - rx * 0.5f), Mathf.RoundToInt(cy - ry * 0.5f), Color.white);
            if (rx > 4f) cv.Dot(Mathf.RoundToInt(cx - rx * 0.5f) + 1, Mathf.RoundToInt(cy - ry * 0.5f), Color.white);
        }

        public static void Fang(VolumeCanvas cv, float x, float root, float length, float half) =>
            cv.Piece(Poly(V(x - half, root), V(x + half, root), V(x, root + length)), Ivory, 1.2f, null, 0.8f, 0.7f);

        public static Func<int, int, Color, Color> Speckled(Color spot, float above, float size = 3f) => (x, y, c) =>
        {
            float n = Noise(x / size, y / size);
            return n > above ? Color.Lerp(c, spot, Mathf.Clamp01((n - above) * 5f)) : c;
        };

        public static void Loop(VolumeCanvas cv, float x, float y, Color metal) => cv.Piece(Ring(x, y, 4.2f, 4.2f, 1.7f), metal, 1.4f, null, 1f, 0.5f);

        public static void Glow(Color[,] p, float x, float y, int reach, Color c, float from) => Halo(p, Mathf.RoundToInt(x), H - 1 - Mathf.RoundToInt(y), reach, c, from);

        /// <summary>
        /// Numéro du fragment d'un pixel (y depuis le bas), pareil pour tous les artefacts à oeil : le haut (0), les deux moitiés de
        /// l'oeil (1 et 2), le bas (3), le long de cassures dentelées. <paramref name="top"/> et <paramref name="bottom"/> depuis le haut.
        /// </summary>
        public static int PieceAround(int x, int y, float top, float bottom)
        {
            float down = H - 1 - y + (Mathf.PingPong(x * 0.9f, 3f) - 1.5f);
            if (down < top) return 0;
            if (down > bottom) return 3;
            return x + (Mathf.PingPong(y * 0.9f, 3f) - 1.5f) < W / 2f ? 1 : 2;
        }
    }
}
