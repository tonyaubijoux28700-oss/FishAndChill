using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Médaillon des palafittes ». Bramafan : un anneau de bronze fait de deux pinces qui se referment sur une ambre.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class MedallionArt
    {
        public const int Fragments = 4;

        public static Color[,] Medallion()
        {
            var cv = new VolumeCanvas(W, H);
            Color shell = C(0.62f, 0.24f, 0.14f), moss = C(0.34f, 0.36f, 0.16f);
            Loop(cv, 24f, 5.5f, Bronze);
            foreach (float s in new[] { -1f, 1f })
            {
                float X(float x) => 24f + s * x;
                // Le bras remonte du bas ; la pince, ouverte, se referme au-dessus de l'ambre.
                cv.Piece(Tube(Curve(V(X(3f), 59f), V(X(21f), 57f), V(X(17.5f), 34f), 14), 2.6f, 4.6f), shell, 3f, Speckled(moss, 0.62f));
                cv.Piece(Tube(Curve(V(X(12f), 29f), V(X(13f), 22f), V(X(5f), 21f), 12), 3.2f, 0.8f), shell, 2.2f, null, 0.9f, 0.5f);
                cv.Piece(Tube(Curve(V(X(17f), 32f), V(X(23f), 11f), V(X(3f), 12.5f), 16), 6f, 1f), shell, 3.6f, Speckled(moss, 0.66f), 0.9f, 0.5f);
                foreach ((float x, float y) in new[] { (12f, 19.2f), (9f, 17.2f), (6f, 16f) }) cv.Piece(Ellipse(X(x), y, 1.2f, 1.2f), Ivory, 1f, null, 1f, 0.8f);
            }

            cv.Piece(Ellipse(24f, 11.5f, 4f, 2.6f), Bronze, 2f);
            cv.Piece(Ellipse(24f, 42f, 14f, 14f), Bronze, 3f, (x, y, c) =>
            {
                float a = Mathf.Atan2(y + 0.5f - 42f, x + 0.5f - 24f) / Mathf.PI * 8f, d = Vector2.Distance(V(x + 0.5f, y + 0.5f), V(24f, 42f));
                return d > 10.5f && Mathf.Repeat(a, 1f) < 0.3f ? Darker(c, 0.6f) : Speckled(Verdigris, 0.55f)(x, y, c);
            });
            Eye(cv, 24f, 42f, 7.5f, 7.5f, Gold, Ember, C(0.34f, 0.18f, 0.10f), 1.6f);
            Color[,] p = cv.Finish(C(0.12f, 0.05f, 0.04f), 0.65f);
            Glow(p, 24f, 42f, 15, Gold, 9f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 27f, 50f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(Medallion(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Medallion());
    }
}
