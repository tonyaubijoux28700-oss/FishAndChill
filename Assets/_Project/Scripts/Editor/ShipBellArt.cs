using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Cloche de l'épave ». Le Naufrageur : une cloche verdie, l'oeil du spectre au milieu, des dents tout autour de la lèvre.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class ShipBellArt
    {
        public const int Fragments = 4;

        public static Color[,] Bell()
        {
            var cv = new VolumeCanvas(W, H);
            Color rope = C(0.56f, 0.45f, 0.28f), ghost = C(0.45f, 1f, 0.66f), bone = C(0.78f, 0.72f, 0.56f);
            cv.Piece(Ring(24f, 7f, 5f, 5.5f, 2f), rope, 1.5f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.65f) : c, 0.9f, 0.5f);
            cv.Piece(Capsule(24f, 48f, 24f, 57f, 1.4f), Bronze, 1.4f);
            cv.Piece(Ellipse(24f, 59f, 3.4f, 3.4f), ghost, 2.4f, null, 1f, 0.7f);
            for (int i = 0; i < 7; i++) Fang(cv, 8.4f + i * 5.2f, 49f, i % 2 == 0 ? 8f : 6f, 2.3f);
            cv.Piece((x, y) =>
            {
                if (y < 11f || y > 46f) return false;
                float k = (y - 11f) / 35f;
                return Mathf.Abs(x - 24f) < 15f * Mathf.Sqrt(Mathf.Clamp01(k * 3.2f)) + 3.5f * k * k;
            }, Bronze, 7f, (x, y, c) => Speckled(Verdigris, 0.48f, 4f)(x, y, y == 17 || y == 18 ? Darker(c, 0.65f) : c));
            cv.Piece(Box(3.5f, 44f, 44.5f, 50f), Bronze, 2.6f, Speckled(Verdigris, 0.55f));

            Eye(cv, 24f, 30f, 9.5f, 8.6f, ghost, C(0.05f, 0.34f, 0.26f), bone, 1.8f);
            Color[,] p = cv.Finish(C(0.06f, 0.07f, 0.05f), 0.65f);
            Glow(p, 24f, 30f, 17, ghost, 11f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 18f, 43f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(Bell(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Bell());
    }
}
