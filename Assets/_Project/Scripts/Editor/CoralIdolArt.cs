using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Idole de corail ». Tuna : un bloc de corail couronné de branches, l'oeil bleu au milieu, les crocs de l'anguille et ses éclairs.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class CoralIdolArt
    {
        public const int Fragments = 4;

        public static Color[,] Idol()
        {
            var cv = new VolumeCanvas(W, H);
            Color coral = C(0.80f, 0.27f, 0.26f), pale = C(0.98f, 0.60f, 0.48f), dark = C(0.46f, 0.15f, 0.20f);
            Func<int, int, Color, Color> grain = Speckled(pale, 0.62f, 2.4f);
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Tube(Curve(V(24f + s * 12f, 20f), V(24f + s * 20f, 14f), V(24f + s * 19f, 4f), 10), 2.6f, 1.6f), coral, 2f, grain);
                cv.Piece(Capsule(24f + s * 18f, 13f, 24f + s * 12.5f, 7f, 1.5f), coral, 1.5f);
                cv.Piece(Capsule(24f + s * 5f, 15f, 24f + s * 6f, 5f, 1.9f), coral, 1.8f, grain);
            }

            cv.Piece(Capsule(24f, 15f, 24f, 2.8f, 2.3f), coral, 2f, grain);
            cv.Piece(Union(Box(7f, 55f, 41f, 62f), Ellipse(24f, 55f, 17f, 3f)), dark, 2.6f, (x, y, c) => y == 58 ? Darker(c, 0.65f) : c);
            cv.Piece(Union(Ellipse(24f, 30f, 18.5f, 18f), Box(11f, 40f, 37f, 56f)), coral, 6f, grain);

            // La gueule sous l'oeil.
            cv.Piece(Ellipse(24f, 48.5f, 12f, 5f), C(0.20f, 0.03f, 0.08f), 1.2f);
            foreach (float s in new[] { -1f, 1f })
            {
                Fang(cv, 24f + s * 8f, 44.5f, 9f, 2.1f);
                Fang(cv, 24f + s * 2.6f, 44f, 5f, 1.8f);
                cv.Piece(Poly(V(24f + s * 5.2f - 1.6f, 53f), V(24f + s * 5.2f + 1.6f, 53f), V(24f + s * 5.2f, 48f)), Ivory, 1.2f, null, 1f, 0.7f);
            }

            Eye(cv, 24f, 29.5f, 9f, 8.4f, Ice, DeepIce, dark, 1.8f);
            foreach (float s in new[] { -1f, 1f })
                cv.Piece(Poly(V(24f + s * 16.5f, 20f), V(24f + s * 12f, 28f), V(24f + s * 15f, 28.5f), V(24f + s * 12.5f, 37f), V(24f + s * 18f, 26.5f), V(24f + s * 15f, 26f)), Ice, 1f, null, 1f, 0.95f);
            Color[,] p = cv.Finish(C(0.20f, 0.04f, 0.10f), 0.65f);
            Glow(p, 24f, 29.5f, 17, Ice, 11f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 18f, 42f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(Idol(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Idol());
    }
}
