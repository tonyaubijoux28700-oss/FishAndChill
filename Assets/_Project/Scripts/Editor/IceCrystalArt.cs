using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Cristal du dégel ». Skalugsuak : une dent de requin taillée dans la glace, l'oeil turquoise pris au milieu, des stalactites à la gencive.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class IceCrystalArt
    {
        public const int Fragments = 4;

        public static Color[,] Crystal()
        {
            var cv = new VolumeCanvas(W, H);
            Color ice = C(0.42f, 0.70f, 0.90f), deep = C(0.14f, 0.32f, 0.54f), frost = C(0.86f, 0.96f, 1f), heart = C(0.66f, 1f, 0.96f);
            foreach ((float x, float y, float tx, float ty, float w) in new[] { (15f, 20f, 8f, 4f, 4f), (33f, 20f, 40f, 4f, 4f), (24f, 18f, 24f, 1f, 5f) })
                cv.Piece(Poly(V(x - w, y), V(x + w, y), V(tx + w * 0.6f, ty + 6f), V(tx, ty), V(tx - w * 0.6f, ty + 6f)), ice, 2.4f, (px, py, c) => px < tx ? Darker(c, 1.2f) : Darker(c, 0.8f), 0.9f, 0.55f);

            // La grande dent : deux faces, l'une claire, l'autre dans l'ombre.
            cv.Piece((x, y) =>
            {
                if (y < 20f || y > 62f) return false;
                float k = (y - 20f) / 42f;
                return Mathf.Abs(x - 24f) < 17.5f * Mathf.Pow(1f - k, 0.62f);
            }, ice, 5f, (x, y, c) =>
            {
                if (x == 23) return frost;
                if (Mathf.Abs(x * 0.8f + y - 64f) < 0.9f || Mathf.Abs(x * 1.5f - y + 6f) < 0.8f) return Color.Lerp(c, frost, 0.6f);
                return Color.Lerp(x < 24 ? Darker(c, 1.15f) : Color.Lerp(c, deep, 0.5f), deep, Mathf.Clamp01(Noise(x / 5f, y / 5f) - 0.5f));
            });

            // La gencive de givre et ses stalactites.
            foreach ((float x, float l) in new[] { (7.5f, 13f), (13f, 8f), (35f, 8f), (40.5f, 13f) }) cv.Piece(Poly(V(x - 2.4f, 23f), V(x + 2.4f, 23f), V(x, 23f + l)), frost, 1.6f, null, 0.9f, 0.6f);
            cv.Piece(Union(Capsule(8f, 21f, 40f, 21f, 4f), Ellipse(16f, 19f, 6f, 5f), Ellipse(31f, 18.5f, 7f, 5f)), C(0.72f, 0.88f, 0.98f), 3f, Speckled(Color.white, 0.6f));
            Eye(cv, 24f, 33f, 8f, 7.6f, heart, C(0.04f, 0.36f, 0.56f), C(0.10f, 0.22f, 0.40f), 1.6f);
            Color[,] p = cv.Finish(C(0.05f, 0.12f, 0.26f), 0.65f);
            Glow(p, 24f, 33f, 16, heart, 10f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 23f, 44f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(Crystal(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Crystal());
    }
}
