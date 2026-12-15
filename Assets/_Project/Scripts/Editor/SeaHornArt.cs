using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;
using static FishAndChill.Editor.RelicShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact « Corne des marins ». Le Kraken : une corne d'appel vue de face, l'oeil d'or au fond du pavillon, serrée par des tentacules rouges.
    /// Coupé en 4 fragments. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class SeaHornArt
    {
        public const int Fragments = 4;

        public static Color[,] HornArt()
        {
            var cv = new VolumeCanvas(W, H);
            Color bone = C(0.60f, 0.47f, 0.32f), old = C(0.30f, 0.20f, 0.14f), red = C(0.62f, 0.14f, 0.13f), sucker = C(0.94f, 0.70f, 0.58f), silver = C(0.70f, 0.73f, 0.78f);

            void Arm(float r0, float r1, Vector2 a, Vector2 b, Vector2 c)
            {
                var path = Curve(a, b, c, 14);
                cv.Piece(Tube(path, r0, r1), red, 2.6f, null, 0.75f, 0.5f);
                for (int i = 2; i < 13; i += 2) cv.Piece(Ellipse(path[i].x, path[i].y, 1.2f, 1.1f), sucker, 1f, null, 1f, 0.8f);
            }

            // Les bras qui pendent dessous, les pointes retroussées.
            Arm(3.4f, 0.9f, V(14f, 44f), V(10f, 66f), V(2.5f, 53f));
            Arm(3.4f, 0.9f, V(34f, 44f), V(38f, 66f), V(45.5f, 53f));
            Arm(3.2f, 0.9f, V(21f, 48f), V(21f, 64f), V(14f, 61f));
            Arm(3.2f, 0.9f, V(27f, 48f), V(27f, 64f), V(34f, 61f));

            // La corne remonte derrière, cerclée d'argent.
            var axis = Curve(V(22f, 32f), V(8f, 5f), V(41f, 3.5f), 22);
            cv.Piece(Tube(axis, 13f, 1.4f), bone, 6f, (x, y, c) => (x * 2 + y) % 7 == 0 ? Darker(c, 0.75f) : Noise(x / 3f, y / 3f) < 0.32f ? Color.Lerp(c, old, 0.5f) : c, 0.85f, 0.45f);
            foreach (int i in new[] { 11, 16, 21 })
            {
                Vector2 n = (axis[i + 1] - axis[i - 1]).normalized;
                n = V(-n.y, n.x) * (Mathf.Lerp(13f, 1.4f, i / 22f) + 0.6f);
                cv.Piece(Capsule(axis[i].x - n.x, axis[i].y - n.y, axis[i].x + n.x, axis[i].y + n.y, 1.3f), silver, 1.3f, null, 0.8f, 0.5f);
            }

            cv.Piece(Ellipse(24f, 35f, 17f, 16f), silver, 2.6f, Speckled(old, 0.62f));
            cv.Piece(Ellipse(24f, 35f, 13.8f, 12.8f), C(0.12f, 0.04f, 0.06f), 2f);
            Eye(cv, 24f, 35f, 9.6f, 8.2f, Gold, Ember, C(0.40f, 0.08f, 0.09f), 1.9f);

            // Deux bras s'agrippent au bord.
            Arm(3.2f, 1.2f, V(5f, 40f), V(6f, 25f), V(16f, 25f));
            Arm(3.2f, 1.2f, V(43f, 40f), V(42f, 25f), V(32f, 25f));
            Color[,] p = cv.Finish(C(0.12f, 0.04f, 0.04f), 0.65f);
            Glow(p, 24f, 35f, 17, Gold, 11f);
            return p;
        }

        public static int PieceOf(int x, int y) => PieceAround(x, y, 22f, 48f);

        public static Color[,] Piece(int piece) => LegendArt.Cut(HornArt(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(HornArt());
    }
}
