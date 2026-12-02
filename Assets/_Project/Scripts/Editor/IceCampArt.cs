using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le camp de pêche et les lieux de la banquise, dans le style en volume (32 px par case, y depuis le haut) : séchoir à
    /// poissons, feu de camp, caisse, tonneau, traîneau et ses chiens couchés, épave prise dans la glace, passerelle de
    /// planches sur la crevasse, et la tuile des traces dans la neige (16 px).
    /// </summary>
    public static class IceCampArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Wood = C(0.52f, 0.36f, 0.22f);
        private static readonly Color Snow = C(0.96f, 0.97f, 1f);
        private static readonly Color Shadow = C(0.30f, 0.40f, 0.52f, 0.35f);

        public static readonly Vector2 RackPivot = new Vector2(0.5f, 6f / 72f);

        /// <summary>Séchoir à poissons : deux poteaux, une perche, des poissons pendus par la queue (96×72).</summary>
        public static Color[,] Rack()
        {
            var cv = new VolumeCanvas(96, 72);
            cv.Piece(Ellipse(48, 66, 42, 5), Shadow, 0f, null, 0f);
            cv.Piece(Capsule(10, 14, 10, 66, 2.4f), Wood, 2f);
            cv.Piece(Capsule(86, 14, 86, 66, 2.4f), Wood, 2f);
            cv.Piece(Capsule(6, 16, 90, 16, 2f), Darker(Wood, 1.1f), 2f);
            for (int i = 0; i < 7; i++)
            {
                float x = 18 + i * 10.5f;
                float len = 22 + (i * 7 % 5) * 2;
                Color fish = i % 2 == 0 ? C(0.62f, 0.52f, 0.40f) : C(0.72f, 0.40f, 0.30f);
                cv.Piece(Capsule(x, 20, x, 20 + len, 3.4f), fish, 2.5f, (px, py, c) => px < x - 1 ? Darker(c, 0.8f) : c);
                cv.Piece(Union(Ellipse(x - 2, 18, 2.5f, 3f), Ellipse(x + 2, 18, 2.5f, 3f)), Darker(fish, 0.8f), 1f);   // queue
            }

            cv.Piece(Box(6, 12, 90, 15), Snow, 1f);
            return cv.Finish(C(0.16f, 0.12f, 0.10f), 0.45f);
        }

        public static readonly Vector2 FirePivot = new Vector2(0.5f, 6f / 48f);

        /// <summary>Feu de camp dans un cercle de pierres, bûches croisées, flammes (48×48).</summary>
        public static Color[,] Fire()
        {
            var cv = new VolumeCanvas(48, 48);
            cv.Piece(Ellipse(24, 40, 20, 6), C(0.20f, 0.20f, 0.24f, 0.4f), 0f, null, 0f);
            for (int i = 0; i < 9; i++)
            {
                float a = i / 9f * Mathf.PI * 2f;
                cv.Piece(Ellipse(24 + Mathf.Cos(a) * 15f, 36 + Mathf.Sin(a) * 5f, 4f, 3f), i % 2 == 0 ? C(0.50f, 0.50f, 0.54f) : C(0.40f, 0.40f, 0.44f), 3f);
            }

            cv.Piece(Capsule(13, 38, 35, 32, 2.4f), C(0.36f, 0.24f, 0.14f), 2f);
            cv.Piece(Capsule(13, 32, 35, 38, 2.4f), C(0.42f, 0.28f, 0.16f), 2f);
            cv.Piece((x, y) => y > 10 && y < 36 && Mathf.Abs(x - 24f) < (36f - y) * 0.42f * (0.8f + 0.2f * Mathf.Sin(y * 0.9f)), C(1f, 0.56f, 0.14f), 2f,
                (x, y, c) => y > 28 ? C(1f, 0.84f, 0.30f) : y < 18 ? C(0.96f, 0.30f, 0.10f) : c);
            return cv.Finish(C(0.20f, 0.12f, 0.08f), 0.4f);
        }

        public static readonly Vector2 CratePivot = new Vector2(0.5f, 4f / 40f);

        /// <summary>Caisse de bois cerclée, coiffée de neige (36×40).</summary>
        public static Color[,] Crate()
        {
            var cv = new VolumeCanvas(36, 40);
            cv.Piece(Ellipse(18, 36, 16, 4), Shadow, 0f, null, 0f);
            cv.Piece(Box(4, 10, 32, 36), C(0.66f, 0.46f, 0.26f), 3f, (x, y, c) => x == 18 || y == 23 ? Darker(c, 0.7f) : (x + y * 3) % 13 == 0 ? Darker(c, 0.85f) : c);
            cv.Piece(Box(3, 7, 33, 12), Snow, 2f);
            return cv.Finish(C(0.18f, 0.12f, 0.08f), 0.45f);
        }

        public static readonly Vector2 BarrelPivot = new Vector2(0.5f, 4f / 40f);

        /// <summary>Tonneau de pétrole cerclé de fer, neige sur le couvercle (32×40).</summary>
        public static Color[,] Barrel()
        {
            var cv = new VolumeCanvas(32, 40);
            cv.Piece(Ellipse(16, 36, 14, 4), Shadow, 0f, null, 0f);
            cv.Piece(Union(Box(4, 10, 28, 34), Ellipse(16, 34, 12, 3)), C(0.30f, 0.44f, 0.36f), 5f, (x, y, c) => y == 16 || y == 28 ? C(0.24f, 0.24f, 0.26f) : c);
            cv.Piece(Ellipse(16, 10, 12, 4), Snow, 2f);
            return cv.Finish(C(0.12f, 0.14f, 0.14f), 0.45f);
        }

        public static readonly Vector2 DogSledPivot = new Vector2(0.5f, 6f / 64f);

        /// <summary>Traîneau chargé et trois chiens de traîneau couchés dans la neige devant lui (128×64).</summary>
        public static Color[,] DogSled()
        {
            var cv = new VolumeCanvas(128, 64);
            cv.Piece(Ellipse(64, 58, 60, 6), Shadow, 0f, null, 0f);
            // Traîneau à droite.
            cv.Piece(Box(78, 50, 124, 54), C(0.36f, 0.24f, 0.14f), 1.5f);
            cv.Piece(Capsule(120, 48, 126, 38, 1.8f), C(0.36f, 0.24f, 0.14f), 1.5f);
            cv.Piece(Box(80, 40, 120, 50), C(0.66f, 0.46f, 0.28f), 2f, (x, y, c) => x % 8 == 0 ? Darker(c, 0.75f) : c);
            cv.Piece(Box(84, 26, 110, 40), C(0.70f, 0.20f, 0.18f), 3f, (x, y, c) => x == 97 ? Darker(c, 0.7f) : c);   // bâche rouge
            // Trait qui relie les chiens.
            cv.Piece(Box(14, 47, 80, 48), C(0.30f, 0.22f, 0.16f), 0.5f);
            // Chiens couchés, roulés en boule : pelage gris et blanc, oreilles pointues, masque sombre.
            foreach ((float x, bool dark) in new[] { (22f, true), (44f, false), (64f, true) })
            {
                Color fur = dark ? C(0.46f, 0.46f, 0.50f) : C(0.84f, 0.80f, 0.74f);
                cv.Piece(Ellipse(x, 46, 11, 7), fur, 5f, (px, py, c) => py > 47 ? Color.Lerp(c, Snow, 0.6f) : c);
                cv.Piece(Ellipse(x - 9, 42, 5.5f, 5f), fur, 4f);
                cv.Piece(Union(Ellipse(x - 12, 36, 1.6f, 3f), Ellipse(x - 7, 36, 1.6f, 3f)), Darker(fur, 0.7f), 1f);   // oreilles
                cv.Piece(Ellipse(x - 13, 44, 2.4f, 1.6f), C(0.20f, 0.18f, 0.18f), 1f);   // museau
                cv.Dot((int)(x - 10), 41, C(0.10f, 0.10f, 0.12f));
                cv.Piece(Capsule(x + 9, 44, x + 4, 38, 2.4f), Color.Lerp(fur, Snow, 0.4f), 2f);   // queue en panache
            }

            return cv.Finish(C(0.16f, 0.14f, 0.14f), 0.45f);
        }

        public static readonly Vector2 WreckPivot = new Vector2(0.5f, 14f / 128f);

        /// <summary>
        /// Épave prise dans la glace : vieux voilier de bois couché sur le flanc, coque fendue, mât brisé, givre et neige
        /// sur le pont, glace soulevée tout autour (192×128).
        /// </summary>
        public static Color[,] Wreck()
        {
            var cv = new VolumeCanvas(192, 128);
            Color hull = C(0.34f, 0.24f, 0.18f), plank = C(0.44f, 0.32f, 0.22f), frost = C(0.86f, 0.92f, 0.98f);
            cv.Piece(Ellipse(96, 112, 90, 14), C(0.56f, 0.70f, 0.84f), 2f);   // glace soulevée autour
            // Coque penchée : un grand ellipsoïde coupé par la glace en bas.
            cv.Piece((x, y) =>
            {
                float u = (x - 96f) / 84f, v = (y - 84f + (x - 96f) * 0.18f) / 34f;
                return u * u + v * v <= 1f && y < 112f - Mathf.Abs(x - 96f) * 0.05f;
            }, hull, 8f, (x, y, c) =>
            {
                int row = (y + (int)((x - 96) * 0.18f)) / 6;
                Color col = row % 2 == 0 ? hull : plank;
                if ((y + (int)((x - 96) * 0.18f)) % 6 == 0) col = Darker(col, 0.65f);
                if (x > 110 && x < 124 && y > 76 && y < 98) col = C(0.08f, 0.06f, 0.06f);   // brèche dans la coque
                return Mathf.Sin(x * 0.4f) + Mathf.Sin(y * 0.7f) > 1.4f ? Color.Lerp(col, frost, 0.6f) : col;
            });
            // Pont enneigé (le haut de la coque) et bastingage.
            cv.Piece((x, y) =>
            {
                float u = (x - 96f) / 80f;
                float top = 52f + (x - 96f) * 0.18f;
                return Mathf.Abs(u) < 1f && y > top - 6f * (1f - u * u) && y < top + 6f;
            }, Snow, 3f, (x, y, c) => (x + y) % 9 == 0 ? frost : c);
            // Mât brisé, couché vers la droite, et lambeau de voile.
            cv.Piece(Capsule(80, 52, 150, 16, 3.2f), C(0.40f, 0.30f, 0.20f), 2.5f, (x, y, c) => (x + y) % 11 == 0 ? frost : c);
            cv.Piece((x, y) => x > 112 && x < 150 && y > 18 + (x - 112) * 0.2f && y < 40 - (x - 112) * 0.3f, C(0.78f, 0.74f, 0.64f), 1.5f,
                (x, y, c) => (x * 3 + y) % 7 == 0 ? Darker(c, 0.8f) : c);
            // Glaçons pendus au bord de la coque.
            for (int i = 0; i < 9; i++) cv.Piece(Capsule(30 + i * 15, 106 - i * 2.4f, 30 + i * 15, 112 - i * 2.4f + (i % 3) * 2, 1.4f), C(0.84f, 0.94f, 1f), 1f);
            return cv.Finish(C(0.14f, 0.12f, 0.12f), 0.45f);
        }

        /// <summary>Passerelle de planches qui franchit la crevasse du sud au nord (64 px de large, <paramref name="cells"/> cases de long).</summary>
        public static Color[,] Bridge(int cells)
        {
            int h = cells * 32;
            var cv = new VolumeCanvas(64, h);
            cv.Piece(Box(0, 0, 64, h), C(0.06f, 0.10f, 0.16f, 0.35f), 0f, null, 0f);   // ombre sur l'eau
            cv.Piece(Box(6, 0, 58, h), C(0.60f, 0.44f, 0.28f), 2f, (x, y, c) => y % 10 == 0 ? Darker(c, 0.65f) : (x * 7 + y / 10 * 13) % 23 == 0 ? Darker(c, 0.85f) : c);
            cv.Piece(Box(4, 0, 8, h), C(0.40f, 0.28f, 0.18f), 1.5f);
            cv.Piece(Box(56, 0, 60, h), C(0.40f, 0.28f, 0.18f), 1.5f);
            for (int y = 4; y < h; y += 23) cv.Piece(Box(12 + (y % 3) * 10, y, 22 + (y % 3) * 10, y + 3), Snow, 1f);   // plaques de neige
            return cv.Finish(C(0.18f, 0.12f, 0.08f), 0.4f);
        }

        /// <summary>Traces tassées dans la neige (16 px, périodique) : neige grise piquée d'empreintes de pas et de patins.</summary>
        public static Color[,] TrackFill(int variant)
        {
            var p = new Color[16, 16];
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    float h = Mathf.Sin((x + variant * 5) * 12.99f + y * 78.23f) * 43758.55f;
                    h -= Mathf.Floor(h);
                    Color c = C(0.80f, 0.84f, 0.90f);
                    if ((x == 4 || x == 11) && h > 0.3f) c = C(0.70f, 0.76f, 0.84f);   // patins du traîneau
                    if (h > 0.93f) c = C(0.66f, 0.72f, 0.80f);                       // empreintes
                    p[x, y] = c;
                }
            }

            return p;
        }
    }
}
