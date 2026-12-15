using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Grenouille de jade ». Ipupiara : la grenouille de jade aux longs crocs de payara ; l'oeil rouge s'ouvre dans son ventre.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class JadeFrogArt
    {
        public const int Fragments = 4;

        public static Color[,] Frog()
        {
            var cv = new VolumeCanvas(W, H);
            Color jade = C(0.24f, 0.54f, 0.38f), light = C(0.46f, 0.76f, 0.54f), red = C(1f, 0.22f, 0.16f), dark = C(0.40f, 0.02f, 0.06f);
            Func<int, int, Color, Color> stone = Speckled(light, 0.6f, 4f);
            Loop(cv, 24f, 9.5f, C(0.56f, 0.12f, 0.14f));
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Ellipse(24f + s * 14.5f, 50f, 7.6f, 9f), jade, 5f, stone);
                cv.Piece(Capsule(24f + s * 9f, 59.5f, 24f + s * 19f, 59.5f, 2.4f), jade, 2f, stone);
            }

            cv.Piece(Ellipse(24f, 41f, 16f, 18f), jade, 7f, stone);
            Eye(cv, 24f, 38f, 9.5f, 8.8f, red, dark, Gold, 1.8f);

            // La tête se penche au-dessus, les crocs encadrent l'oeil, les pattes le serrent.
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Ellipse(24f + s * 11f, 13.5f, 5.6f, 5.4f), jade, 3.4f, stone);
                cv.Piece(Capsule(24f + s * 14f, 13f, 24f + s * 8.5f, 15.2f, 1.1f), Night, 0.8f);
            }

            cv.Piece(Ellipse(24f, 20f, 17.5f, 7.6f), jade, 5f, stone);
            cv.Piece((x, y) => Mathf.Abs(y - 24f + (x - 24f) * (x - 24f) * 0.014f) < 1.3f && Mathf.Abs(x - 24f) < 14.5f, dark, 1f);
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Dot(24 + (s < 0 ? -3 : 2), 17, dark);
                Fang(cv, 24f + s * 11f, 23f, 16f, 2.4f);
                Fang(cv, 24f + s * 5.5f, 24f, 4f, 1.5f);
                cv.Piece(Tube(Curve(V(24f + s * 15.5f, 36f), V(24f + s * 19f, 50f), V(24f + s * 7f, 50.5f), 12), 3f, 2.2f), jade, 2.4f, stone);
            }

            Color[,] p = cv.Finish(C(0.03f, 0.13f, 0.10f), 0.65f);
            Glow(p, 24f, 38f, 16, red, 11f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 26f, 49f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(Frog(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Frog());
    }
}
