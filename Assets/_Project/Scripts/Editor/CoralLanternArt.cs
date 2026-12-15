using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Lanterne de corail ». Rannamaari : une lanterne de corail violet-noir à cornes ; l'oeil d'or brûle dedans, d'autres s'ouvrent autour.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class CoralLanternArt
    {
        public const int Fragments = 4;

        public static Color[,] Lantern()
        {
            var cv = new VolumeCanvas(W, H);
            Color coral = C(0.36f, 0.22f, 0.54f), deep = C(0.17f, 0.11f, 0.27f);
            Loop(cv, 24f, 5.5f, coral);
            foreach (float s in new[] { -1f, 1f })
                cv.Piece(Tube(Curve(V(24f + s * 8f, 15f), V(24f + s * 22f, 16f), V(24f + s * 20f, 2f), 14), 3.4f, 0.7f), deep, 2.6f, null, 0.9f, 0.6f);
            cv.Piece(Ellipse(24f, 33f, 15f, 17f), C(0.10f, 0.06f, 0.17f), 3f);
            Eye(cv, 24f, 33f, 9.5f, 8f, Gold, Ember, C(0.30f, 0.12f, 0.16f), 1.9f);

            // Les barreaux tordus, le chapeau, le pied.
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Tube(Curve(V(24f + s * 7f, 14f), V(24f + s * 24f, 33f), V(24f + s * 8f, 53f), 18), 2.3f, 2.3f), coral, 2f, Speckled(deep, 0.6f), 0.9f, 0.5f);
                cv.Piece(Capsule(24f + s * 15.5f, 27f, 24f + s * 20.5f, 22f, 1.4f), coral, 1.4f, null, 0.9f, 0.5f);
                cv.Piece(Capsule(24f + s * 15.5f, 41f, 24f + s * 21f, 38f, 1.4f), coral, 1.4f, null, 0.9f, 0.5f);
            }

            cv.Piece(Ellipse(24f, 13.5f, 11f, 4.6f), coral, 3f, Speckled(deep, 0.6f));
            cv.Piece(Union(Ellipse(24f, 53f, 13f, 4.5f), Box(9f, 54f, 39f, 61f)), coral, 3f, Speckled(deep, 0.6f));
            foreach ((float x, float y) in new[] { (24f, 14f), (14f, 57f), (24f, 57f), (34f, 57f) })
            {
                cv.Piece(Ellipse(x, y, 3f, 2f), Gold, 1f, (px, py, c) => px == Mathf.FloorToInt(x) ? Night : c, 0.8f, 0.9f);
            }

            Color[,] p = cv.Finish(C(0.05f, 0.02f, 0.10f), 0.65f);
            Glow(p, 24f, 33f, 19, Gold, 10f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 20f, 48f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(Lantern(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Lantern());
    }
}
