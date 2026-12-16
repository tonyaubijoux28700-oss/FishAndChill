using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure les habitants du lac d'Annecy, en volume (32 px par case) : vaches tarines du berger, son patou,
    /// chevalet de la peintre, étal et bidon à lait de la fromagère. Animaux de profil, tête vers la droite, y depuis le haut.
    /// </summary>
    public static class LakeVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color GroundShadow = C(0.05f, 0.10f, 0.06f, 0.26f);

        public static readonly Vector2 CowPivot = new Vector2(0.5f, 4f / 48f);
        public static readonly Vector2 DogPivot = new Vector2(0.5f, 3f / 46f);
        public static readonly Vector2 EaselPivot = new Vector2(0.5f, 3f / 52f);
        public static readonly Vector2 StallPivot = new Vector2(0.5f, 4f / 48f);

        /// <summary>
        /// Vache tarine 72×48 : robe fauve, mufle sombre cerclé de clair, cornes en lyre, cloche au collier rouge.
        /// 0 = debout, 1 = elle broute, 2 et 3 = pas de marche.
        /// </summary>
        public static Color[,] Cow(int pose)
        {
            var cv = new VolumeCanvas(72, 48);
            Color fur = C(0.76f, 0.48f, 0.25f), dark = C(0.22f, 0.15f, 0.13f), cream = C(0.95f, 0.87f, 0.74f), horn = C(0.93f, 0.89f, 0.78f);
            bool graze = pose == 1;
            float step = pose == 2 ? 2.5f : pose == 3 ? -2.5f : 0f;

            void Leg(float x, float swing, float light) =>
                cv.Piece(Capsule(x, 27f, x + swing, 42f, 2.1f), Darker(fur, light), 2f, (px, py, c) => py >= 41 ? dark : c);

            Leg(19f, -step, 0.74f);
            Leg(43f, step, 0.74f);
            cv.Piece(Union(Capsule(10f, 16f, 6f, 22f, 1.2f), Capsule(6f, 22f, 6f, 30f, 1.1f)), Darker(fur, 0.85f), 1f);          // queue
            cv.Piece(Ellipse(6f, 32.5f, 1.9f, 3.4f), dark, 1.5f);
            cv.Piece(Ellipse(21f, 31f, 4.4f, 3f), C(0.93f, 0.68f, 0.62f), 2f);                                                    // pis
            cv.Piece(Union(Capsule(18f, 21f, 42f, 21.5f, 9.4f), Ellipse(16f, 19.5f, 7f, 7.6f)), fur, 7f, (x, y, c) =>
                y > 27 ? Color.Lerp(c, cream, 0.35f) : (x * 7 + y * 11) % 23 == 0 ? Darker(c, 0.92f) : c);
            Leg(14f, step, 0.97f);
            Leg(47f, -step, 0.97f);

            float hx = graze ? 57f : 56f, hy = graze ? 35f : 13f;   // tête
            cv.Piece(graze ? Capsule(47f, 20f, 54f, 31f, 5f) : Capsule(46f, 19f, 53f, 14f, 5.4f), fur, 4.5f);
            cv.Piece(graze ? Capsule(47.5f, 28.5f, 55.5f, 24.5f, 1.2f) : Capsule(47.5f, 12f, 53.5f, 21f, 1.2f), C(0.78f, 0.18f, 0.16f), 1f);   // collier
            cv.Piece(graze ? Ellipse(49f, 32f, 2.8f, 3f) : Ellipse(53.5f, 24f, 2.9f, 3.1f), C(0.96f, 0.76f, 0.26f), 2.2f);       // cloche
            cv.Piece(Capsule(hx - 2f, hy - 3f, hx - 8f, hy - 2f, 1.6f), Darker(fur, 0.8f), 1.4f);                                 // oreille
            cv.Piece(Union(Ellipse(hx, hy, 5f, 4.8f), Capsule(hx + 1f, hy + 1f, hx + 6f, hy + 3.5f, 3.3f)), fur, 4f);
            cv.Piece(Ellipse(hx + 6.2f, hy + 3.7f, 3.5f, 3.2f), cream, 2f);
            cv.Piece(Ellipse(hx + 7.4f, hy + 4f, 2.4f, 2.5f), dark, 1.6f);                                                        // mufle
            cv.Piece(Capsule(hx + 2f, hy - 4f, hx + 3f, hy - 9f, 1f), Darker(horn, 0.75f), 1f);                                   // corne du fond
            cv.Piece(Union(Capsule(hx - 1f, hy - 4f, hx - 1.5f, hy - 8f, 1.2f), Capsule(hx - 1.5f, hy - 8f, hx + 1f, hy - 11f, 0.9f)), horn, 1.2f,
                (x, y, c) => y < hy - 9.5f ? dark : c);
            int ex = (int)hx + 1, ey = (int)hy - 1;
            for (int x = -1; x <= 1; x++) for (int y = 0; y <= 1; y++) cv.Dot(ex + x, ey + y, dark);                                // oeil cerclé de noir
            cv.Dot(ex, ey, C(0.98f, 0.96f, 0.92f));
            return VolumeLakeArt.Glaze(cv.Finish(C(0.20f, 0.11f, 0.07f), 0.5f), Ellipse(31f, 43.5f, 23f, 2.6f), GroundShadow);
        }

        /// <summary>Le patou roulé en boule dans son panier, 64×46 : 0 et 1 = il respire.</summary>
        private static Color[,] SleepingDog(int breath)
        {
            var cv = new VolumeCanvas(64, 46);
            Color fur = C(0.97f, 0.95f, 0.90f), cream = C(0.86f, 0.72f, 0.54f), ink = C(0.10f, 0.08f, 0.08f);
            Color Locks(int x, int y, Color c) => (x * 3 + y * 5) % 13 == 0 || (x * 3 + y * 5) % 13 == 5 ? Darker(c, 0.9f) : c;
            cv.Piece(Ellipse(31f, 32f - breath * 0.5f, 18f, 9.5f + breath * 0.5f), fur, 6f, Locks);
            cv.Piece(Union(Capsule(15f, 35f, 24f, 41f, 3f), Capsule(24f, 41f, 33f, 41f, 2.6f)), fur, 2.6f, Locks);                  // la queue ramenée devant
            cv.Piece(Union(Ellipse(43f, 33f, 6.6f, 5.6f), Capsule(44f, 36f, 50f, 38f, 3f)), fur, 4.5f);
            cv.Piece(Ellipse(39f, 34f, 2.5f, 4.6f), cream, 1.8f);
            cv.Piece(Ellipse(52f, 36.6f, 1.6f, 1.4f), ink, 1f);
            for (int x = 44; x <= 46; x++) cv.Dot(x, 33, C(0.34f, 0.26f, 0.24f));                                                  // oeil fermé
            return cv.Finish(C(0.30f, 0.27f, 0.28f), 0.5f);
        }

        /// <summary>Patou 64×46, le grand chien blanc des troupeaux, poil épais : 0 = debout, 1 = queue levée, 2 et 3 = pas de marche, 4 et 5 = couché.</summary>
        public static Color[,] SheepDog(int pose)
        {
            if (pose >= 4) return SleepingDog(pose - 4);
            var cv = new VolumeCanvas(64, 46);
            Color fur = C(0.97f, 0.95f, 0.90f), cream = C(0.86f, 0.72f, 0.54f), ink = C(0.10f, 0.08f, 0.08f);
            float step = pose == 2 ? 2.5f : pose == 3 ? -2.5f : 0f;
            void Leg(float x, float swing, float light) => cv.Piece(Capsule(x, 28f, x + swing, 40f, 2.8f), Darker(fur, light), 2.5f);

            // Bord ébouriffé : la forme avance et recule d'un pixel, en mèches.
            System.Func<float, float, bool> Shaggy(float cx, float cy, float rx, float ry) => (x, y) =>
            {
                float u = (x - cx) / rx, v = (y - cy) / ry;
                return Mathf.Sqrt(u * u + v * v) <= 1f + 0.07f * Mathf.Sin(Mathf.Atan2(v, u) * 17f);
            };
            Color Locks(int x, int y, Color c) => (x * 3 + y * 5) % 13 == 0 || (x * 3 + y * 5) % 13 == 5 ? Darker(c, 0.9f) : c;

            Leg(22f, -step, 0.8f);
            Leg(38f, step, 0.8f);
            float wag = pose == 1 ? -4f : 0f;
            cv.Piece(Union(Capsule(13f, 22f, 6f, 22f + wag, 3.2f), Capsule(6f, 22f + wag, 4f, 29f + wag * 2f, 2.8f)), fur, 2.8f, Locks);   // queue en panache
            cv.Piece(Union(Shaggy(24f, 23f, 14f, 9.4f), Shaggy(38f, 22.5f, 9.5f, 10.5f)), fur, 6f, Locks);
            Leg(16f, step, 1f);
            Leg(42f, -step, 1f);
            cv.Piece(Shaggy(43f, 18f, 7f, 8f), fur, 4f, Locks);                                                                   // collerette
            cv.Piece(Union(Ellipse(48f, 11f, 6.6f, 6.2f), Capsule(50f, 13.5f, 56.5f, 14.5f, 3.2f)), fur, 5f);
            cv.Piece(Union(Ellipse(44f, 11.5f, 2.5f, 4.8f), Ellipse(45f, 8f, 2.4f, 2f)), cream, 1.8f);                            // oreille tombante
            cv.Piece(Ellipse(58.6f, 13f, 1.8f, 1.5f), ink, 1f);
            for (int y = 10; y <= 11; y++) for (int x = 50; x <= 51; x++) cv.Dot(x, y, ink);
            for (int x = 54; x <= 57; x++) cv.Dot(x, 16, C(0.42f, 0.30f, 0.27f));
            return VolumeLakeArt.Glaze(cv.Finish(C(0.30f, 0.27f, 0.28f), 0.5f), Ellipse(30f, 42f, 20f, 2.4f), GroundShadow);
        }

        /// <summary>Étapes du tableau : 0 esquisse au crayon, 1 ciel et montagnes, 2 le lac, 3 l'îlot (un coin encore blanc), 4 fini.</summary>
        public const int PaintingStages = 5;

        /// <summary>Un point du tableau « Le lac au matin », 30×24, y depuis le haut.</summary>
        private static Color Painting(int x, int y, int stage)
        {
            Color canvas = C(0.97f, 0.95f, 0.89f), pencil = C(0.66f, 0.64f, 0.62f);
            float peak = Mathf.Min(Mathf.Abs(x - 9f) * 1.1f + 4f, Mathf.Abs(x - 19f) * 0.9f + 6f);
            bool fir = y < 18 && y >= 11 && Mathf.Abs(x - 14f) < (y - 10) * 0.5f;
            if (stage < 4 && (x < 2 || x > 27 || y < 2 || y > 21)) return canvas;
            if (stage == 3 && x > 22 && y > 11 + x % 3) return canvas;
            bool painted = stage >= (y < 12 ? 1 : 2);
            if (fir && stage >= 3) return C(0.14f, 0.36f, 0.26f);
            if (!painted)
            {
                bool line = (y < 12 && Mathf.Abs(y - peak) < 0.6f) || y == 12 || (fir && (y == 17 || Mathf.Abs(x - 14f) > (y - 11) * 0.5f));
                return line ? pencil : canvas;
            }

            if (y < peak && y < 12) return y < 5 ? C(0.60f, 0.80f, 0.94f) : C(0.76f, 0.88f, 0.94f);
            if (y < 12) return y < peak + 2.5f ? C(0.97f, 0.97f, 0.98f) : C(0.50f, 0.54f, 0.66f);
            if (y < 14) return C(0.27f, 0.54f, 0.30f);
            if (stage == 4 && ((y == 18 && x >= 21 && x <= 24) || (y == 17 && x == 24) || (y == 16 && x == 24))) return Color.white;   // un cygne
            return (x + y * 3) % 7 < 2 ? C(0.46f, 0.74f, 0.78f) : C(0.20f, 0.50f, 0.62f);
        }

        /// <summary>Chevalet 40×52, avec le tableau à l'étape <paramref name="stage"/>.</summary>
        public static Color[,] Easel(int stage)
        {
            var cv = new VolumeCanvas(40, 52);
            Color wood = C(0.66f, 0.44f, 0.24f);
            cv.Piece(Capsule(20f, 4f, 20f, 44f, 1.2f), Darker(wood, 0.7f), 1f);
            cv.Piece(Capsule(17f, 5f, 8f, 48f, 1.4f), wood, 1.2f);
            cv.Piece(Capsule(23f, 5f, 32f, 48f, 1.4f), wood, 1.2f);
            cv.Piece(Box(4f, 33f, 36f, 36f), wood, 1.2f);
            cv.Piece(Box(5f, 9f, 35f, 33f), Color.white, 1f, (x, y, c) => Painting(x - 5, y - 9, stage));
            return VolumeLakeArt.Glaze(cv.Finish(C(0.20f, 0.12f, 0.07f), 0.5f), Ellipse(20f, 48.5f, 14f, 1.8f), GroundShadow);
        }

        /// <summary>Le tableau fini dans son cadre doré, 36×30 : offert au pêcheur, au mur de sa maison.</summary>
        public static Color[,] FramedPainting()
        {
            var cv = new VolumeCanvas(36, 30);
            cv.Piece(Box(0.5f, 0.5f, 35.5f, 29.5f), C(0.86f, 0.66f, 0.30f), 2f);
            cv.Piece(Box(3f, 3f, 33f, 27f), Color.white, 0.6f, (x, y, c) => Painting(x - 3, y - 3, 4));
            return cv.Finish(C(0.26f, 0.16f, 0.07f), 0.5f);
        }

        /// <summary>Étal de la fromagère 80×48 : nappe à carreaux, meules de tomme, reblochon entamé, bidon à lait.</summary>
        public static Color[,] CheeseStall()
        {
            var cv = new VolumeCanvas(80, 48);
            Color wood = C(0.60f, 0.40f, 0.22f), red = C(0.80f, 0.20f, 0.20f), white = C(0.97f, 0.95f, 0.91f);
            foreach (float x in new[] { 9f, 53f }) cv.Piece(Capsule(x, 26f, x, 42f, 1.9f), wood, 1.6f);
            cv.Piece(Box(4f, 17f, 58f, 35f), white, 1.2f, (x, y, c) =>
            {
                if (y > 32 && (x / 3 + y) % 2 == 0) return red;                                                                     // frange
                bool a = x / 4 % 2 == 0, b = y / 4 % 2 == 0;
                Color k = a && b ? red : a || b ? Color.Lerp(white, red, 0.45f) : white;
                return y > 24 ? Darker(k, 0.86f) : k;
            });

            void Wheel(float x, float y, float r, Color rind)
            {
                cv.Piece(Union(Ellipse(x, y, r, r * 0.5f), Box(x - r, y, x + r, y + 3.5f), Ellipse(x, y + 3.5f, r, r * 0.5f)), Darker(rind, 0.82f), 1.5f);
                cv.Piece(Ellipse(x, y, r, r * 0.5f), rind, 1f, (px, py, c) => (px * 5 + py * 7) % 9 == 0 ? Darker(c, 0.9f) : c);
            }

            Color tomme = C(0.72f, 0.64f, 0.50f), reblochon = C(0.95f, 0.70f, 0.36f), paste = C(0.99f, 0.92f, 0.66f);
            Wheel(15f, 17f, 8f, tomme);
            Wheel(15f, 11.5f, 8f, tomme);
            Wheel(15.5f, 6.5f, 7f, Darker(tomme, 1.08f));
            Wheel(33f, 18f, 7f, reblochon);
            Wheel(33f, 13f, 7f, reblochon);
            Wheel(49f, 19f, 7f, reblochon);
            cv.Piece((x, y) => y > 19f && y < 26f && x - 49f > (y - 19f) * 0.2f && x < 56f - (y - 19f) * 0.25f, paste, 1f, (x, y, c) => (x * 3 + y * 5) % 11 == 0 ? Darker(c, 0.8f) : c);

            Color metal = C(0.74f, 0.79f, 0.84f);
            cv.Piece(Union(Box(63f, 27f, 75f, 43f), Ellipse(69f, 27f, 6f, 3.4f), Ellipse(69f, 43f, 6f, 1.8f)), metal, 5f, (x, y, c) => y == 30 || y == 39 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(65.5f, 20f, 72.5f, 26f), metal, 2.5f);
            cv.Piece(Ellipse(69f, 19.5f, 5f, 2.3f), Darker(metal, 1.08f), 1.5f);
            return VolumeLakeArt.Glaze(cv.Finish(C(0.20f, 0.12f, 0.09f), 0.5f), Union(Ellipse(31f, 43f, 27f, 2.4f), Ellipse(69f, 44.5f, 8f, 1.8f)), GroundShadow);
        }
    }
}
