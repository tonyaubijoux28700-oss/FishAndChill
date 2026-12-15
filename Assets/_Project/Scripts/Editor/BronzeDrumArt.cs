using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Tambour de bronze ». Long Vuong : un tambour d'écailles de jade cerclé de bronze, des bois de dragon pour anses, l'oeil de perle au milieu.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class BronzeDrumArt
    {
        public const int Fragments = 4;

        public static Color[,] DrumArt()
        {
            var cv = new VolumeCanvas(W, H);
            Color jade = C(0.12f, 0.42f, 0.32f), antler = C(0.64f, 0.57f, 0.48f), gold = C(0.80f, 0.56f, 0.22f), pearl = C(0.66f, 1f, 0.88f);
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Tube(Curve(V(24f + s * 11f, 24f), V(24f + s * 21f, 18f), V(24f + s * 17f, 3f), 12), 2.6f, 1f), antler, 2f, null, 0.9f, 0.5f);
                cv.Piece(Capsule(24f + s * 17.5f, 14f, 24f + s * 22f, 8f, 1.3f), antler, 1.3f, null, 0.9f, 0.5f);
                cv.Piece(Capsule(24f + s * 16f, 18f, 24f + s * 10f, 9f, 1.3f), antler, 1.3f, null, 0.9f, 0.5f);
            }

            // Les griffes qui servent de pieds.
            foreach (float x in new[] { 9f, 24f, 39f }) cv.Piece(Poly(V(x - 3f, 56f), V(x + 3f, 56f), V(x, 63.5f)), Ivory, 1.6f, null, 0.9f, 0.6f);
            cv.Piece((x, y) => y > 25f && y < 58f && Mathf.Abs(x - 24f) < 17f + 3.5f * Mathf.Sin((y - 25f) / 33f * Mathf.PI), jade, 8f, (x, y, c) =>
            {
                int row = y / 4;
                float u = Mathf.Repeat(x + (row % 2) * 3f, 6f) - 3f, v = y % 4;
                return u * u * 0.32f + v > 3.1f ? Darker(c, 0.6f) : v < 1f ? Darker(c, 1.22f) : c;
            });
            foreach (float y in new[] { 27f, 55f }) cv.Piece(Box(5.5f, y - 2.6f, 42.5f, y + 2.6f), gold, 2.2f, (px, py, c) => px % 4 == 0 ? Darker(c, 0.7f) : c);

            // La perle dans son étoile de bronze.
            cv.Piece((x, y) =>
            {
                float a = Mathf.Atan2(y - 41f, x - 24f), d = Vector2.Distance(V(x, y), V(24f, 41f));
                return d < 10.6f + 2.6f * Mathf.Cos(a * 8f);
            }, gold, 2.6f, null, 0.75f, 0.5f);
            Eye(cv, 24f, 41f, 7.4f, 7.4f, pearl, C(0.06f, 0.42f, 0.36f), C(0.42f, 0.27f, 0.10f), 1.5f);
            Color[,] p = cv.Finish(C(0.03f, 0.09f, 0.08f), 0.65f);
            Glow(p, 24f, 41f, 17, pearl, 7f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 30f, 51f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(DrumArt(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(DrumArt());
    }
}
