using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Miroir des marées ». Isonade : un miroir rond cornu, rayé de rouge comme son masque, dont le manche finit en hameçon.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class TideMirrorArt
    {
        public const int Fragments = 4;

        public static Color[,] Mirror()
        {
            var cv = new VolumeCanvas(W, H);
            Color iron = C(0.46f, 0.36f, 0.32f), horn = C(0.30f, 0.21f, 0.27f), silk = C(0.76f, 0.12f, 0.12f), mask = C(0.74f, 0.66f, 0.56f);
            // L'hameçon.
            cv.Piece(Tube(Curve(V(24f, 46f), V(24f, 54f), V(24f, 55f), 6), 2f, 2f), iron, 1.8f, null, 0.9f, 0.5f);
            cv.Piece(Tube(Curve(V(24f, 54f), V(26f, 65f), V(35f, 60f), 12), 2f, 1.8f), iron, 1.8f, null, 0.9f, 0.5f);
            cv.Piece(Tube(Curve(V(35f, 60f), V(38f, 57f), V(37f, 51f), 8), 1.9f, 0.6f), iron, 1.6f, null, 0.9f, 0.5f);
            cv.Piece(Poly(V(37f, 51f), V(33.5f, 56f), V(37f, 56f)), iron, 1f);
            foreach (float s in new[] { -1f, 1f })
                cv.Piece(Tube(Curve(V(24f + s * 10f, 16f), V(24f + s * 22f, 15f), V(24f + s * 18f, 1.5f), 14), 4.2f, 0.7f), horn, 3f, (x, y, c) => y % 3 == 0 ? Darker(c, 0.65f) : c, 0.9f, 0.5f);

            // Le cadre blanc rayé de rouge, l'oeil d'or qui dort dans le miroir noir.
            cv.Piece(Ellipse(24f, 29f, 17.5f, 17.5f), mask, 3f, (x, y, c) =>
            {
                // Trois flammes rouges par joue, pointues vers le dehors, comme le maquillage de son masque.
                float u = Mathf.Abs(x + 0.5f - 24f), v = y + 0.5f - 29f, d = Mathf.Sqrt(u * u + v * v), a = Mathf.Atan2(v, u);
                float wide = Mathf.Lerp(0.24f, 0.03f, Mathf.InverseLerp(12f, 18f, d));
                foreach (float at in new[] { -0.35f, 0.3f, 0.95f }) if (Mathf.Abs(a - at + (d - 12f) * 0.04f) < wide) return silk;
                return d > 16.4f || d < 13.4f ? Darker(c, 0.62f) : c;
            });
            cv.Piece(Ellipse(24f, 29f, 12.5f, 12.5f), C(0.16f, 0.12f, 0.20f), 2f, (x, y, c) => Mathf.Abs(x + y - 42) < 2 || x + y == 46 ? C(0.38f, 0.34f, 0.48f) : c);
            Eye(cv, 24f, 29f, 9f, 7.4f, Gold, Ember, C(0.10f, 0.05f, 0.08f), 1.6f);
            cv.Piece(Box(20.5f, 45f, 27.5f, 52f), silk, 2f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.65f) : c);
            cv.Piece(Tube(Curve(V(21f, 50f), V(14f, 52f), V(13f, 60f), 8), 1.4f, 1.8f), silk, 1.4f);
            Color[,] p = cv.Finish(C(0.10f, 0.03f, 0.06f), 0.65f);
            Glow(p, 24f, 29.5f, 13, Gold, 8f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 18f, 44f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(Mirror(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Mirror());
    }
}
