using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure les habitants de la Banquise, en volume (32 px par case) : huskies, traîneau de la musheuse, coin de pêche au
    /// trou, renard polaire chapardeur et igloo qui monte bloc par bloc. Profils tête vers la droite, y depuis le haut.
    /// </summary>
    public static class IceVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color IceShadow = C(0.20f, 0.34f, 0.54f, 0.30f);
        private static readonly Color Snow = C(0.94f, 0.97f, 1f);
        private static readonly Color Wood = C(0.60f, 0.42f, 0.26f);
        private static readonly Color Ink = C(0.10f, 0.10f, 0.14f);

        public static readonly Vector2 HuskyPivot = new Vector2(0.5f, 4f / 46f);
        public static readonly Vector2 SledPivot = new Vector2(0.5f, 6f / 60f);
        public static readonly Vector2 FoxPivot = new Vector2(0.5f, 3f / 34f);
        public static readonly Vector2 FishingSpotPivot = new Vector2(0.5f, 8f / 60f);
        public static readonly Vector2 IglooPivot = new Vector2(0.5f, 10f / 112f);

        /// <summary>Husky de traîneau 64×46 : 0 = debout, 1 = assis, 2 et 3 = au galop, 4 et 5 = couché en boule. <paramref name="coat"/> 0 gris, 1 noir, 2 roux.</summary>
        public static Color[,] Husky(int pose, int coat)
        {
            var cv = new VolumeCanvas(64, 46);
            Color fur = coat == 0 ? C(0.54f, 0.57f, 0.64f) : coat == 1 ? C(0.25f, 0.26f, 0.32f) : C(0.72f, 0.45f, 0.28f);
            Color harness = C(0.84f, 0.22f, 0.20f);
            if (pose >= 4) return Curled(cv, fur, pose - 4);
            Color Coat(float belly, int y, Color c) => y > belly ? Color.Lerp(Snow, c, 0.12f) : c;
            void Leg(float x0, float y0, float x1, float y1, float light) => cv.Piece(Capsule(x0, y0, x1, y1, 2.2f), Darker(Snow, light), 2f);

            if (pose == 1)
            {
                cv.Piece(Union(Capsule(17f, 37f, 9f, 35f, 3f), Capsule(9f, 35f, 7f, 30f, 2.4f)), fur, 2.6f);
                cv.Piece(Ellipse(24f, 33f, 9f, 8f), fur, 5f, (x, y, c) => Coat(37f, y, c));
                cv.Piece(Capsule(26f, 31f, 35f, 19f, 7f), fur, 5f, (x, y, c) => x > 34 + (y - 20) * -0.2f ? Snow : c);
                Leg(35f, 26f, 37f, 40f, 0.86f);
                Leg(32f, 27f, 33f, 40f, 1f);
                cv.Piece(Capsule(20f, 39f, 28f, 40f, 2.4f), Snow, 2f);
                Head(38f, 12f);
            }
            else
            {
                bool run = pose >= 2;
                float f = pose == 2 ? 1f : -1f, lift = run ? -2f : 0f;
                cv.Piece(Union(Capsule(12f, 20f + lift, 6f, 14f + lift, 3f), Capsule(6f, 14f + lift, 11f, 9f + lift, 2.8f), Capsule(11f, 9f + lift, 15f, 12f + lift, 2f)), fur, 2.6f,
                    (x, y, c) => x > 9 && y < 12 + lift ? Snow : c);   // queue en panache, relevée sur le dos
                if (run)
                {
                    Leg(17f, 26f, 15f - f * 7f, 38f, 0.82f);
                    Leg(40f, 26f, 42f + f * 7f, 38f, 0.82f);
                }
                else
                {
                    Leg(19f, 27f, 19f, 40f, 0.82f);
                    Leg(39f, 27f, 39f, 40f, 0.82f);
                }

                cv.Piece(Union(Ellipse(17f, 22f + lift, 8f, 7.4f), Capsule(17f, 22f + lift, 40f, 21f + lift, 6.6f), Ellipse(40f, 21f + lift, 7.6f, 8f)), fur, 6f,
                    (x, y, c) => (x * 3 + y * 5) % 11 == 0 && y < 24 ? Darker(c, 0.88f) : Coat(25f + lift, y, c));
                if (run)
                {
                    Leg(14f, 26f, 14f + f * 6f, 38f, 1f);
                    Leg(43f, 26f, 44f - f * 6f, 38f, 1f);
                }
                else
                {
                    Leg(14f, 27f, 14f, 40f, 1f);
                    Leg(44f, 27f, 44f, 40f, 1f);
                }

                cv.Piece(Union(Capsule(35f, 14.5f + lift, 37f, 28f + lift, 1.2f), Capsule(18f, 18f + lift, 36f, 17f + lift, 1f)), harness, 1f);
                Head(47f, 12f + lift);
            }

            void Head(float hx, float hy)
            {
                cv.Piece(Capsule(hx - 6f, hy + 8f, hx - 1f, hy + 2f, 5.2f), fur, 4f, (x, y, c) => x > hx - 2f && y > hy + 4f ? Snow : c);
                cv.Piece((x, y) => y > hy - 9.5f && y < hy - 1f && Mathf.Abs(x - hx + 4f) < (y - hy + 9.5f) * 0.42f, Darker(fur, 0.72f), 1.4f);
                cv.Piece(Union(Ellipse(hx, hy, 6f, 5.6f), Capsule(hx + 2f, hy + 2f, hx + 8f, hy + 3f, 2.8f)), fur, 4.5f, (x, y, c) => y > hy + 0.5f || x > hx + 4f ? Snow : c);
                cv.Piece((x, y) => y > hy - 10.5f && y < hy - 2f && Mathf.Abs(x - hx - 0.5f) < (y - hy + 10.5f) * 0.42f, fur, 1.6f);
                cv.Piece(Ellipse(hx + 10.4f, hy + 1.6f, 1.6f, 1.4f), Ink, 1f);
                cv.Dot(Mathf.RoundToInt(hx + 3f), Mathf.RoundToInt(hy - 1f), C(0.36f, 0.72f, 0.96f));   // yeux bleus
                cv.Dot(Mathf.RoundToInt(hx + 4f), Mathf.RoundToInt(hy - 1f), Ink);
                if (pose >= 2) cv.Piece(Capsule(hx + 7f, hy + 5.6f, hx + 5f, hy + 8f, 1.1f), C(0.94f, 0.50f, 0.54f), 0.8f);   // la langue au vent
            }

            return VolumeLakeArt.Glaze(cv.Finish(C(0.12f, 0.13f, 0.18f), 0.5f), Ellipse(29f, 42f, 20f, 2.2f), IceShadow);
        }

        /// <summary>Husky roulé en boule, la queue sur le museau ; <paramref name="breath"/> : le flanc monte et descend.</summary>
        private static Color[,] Curled(VolumeCanvas cv, Color fur, int breath)
        {
            cv.Piece(Ellipse(30f, 33f - breath * 0.5f, 17f, 9f + breath * 0.5f), fur, 7f, (x, y, c) => (x * 3 + y * 5) % 11 == 0 ? Darker(c, 0.88f) : y > 38 ? Color.Lerp(Snow, c, 0.2f) : c);
            foreach (float ex in new[] { 38f, 44f })
            {
                cv.Piece((x, y) => y > 20f && y < 29f && Mathf.Abs(x - ex) < (y - 20f) * 0.42f, ex < 40f ? Darker(fur, 0.72f) : fur, 1.4f);
            }

            cv.Piece(Ellipse(42f, 32f, 6.4f, 5.4f), fur, 4.5f, (x, y, c) => y > 32 ? Snow : c);
            for (int x = 43; x <= 46; x++) cv.Dot(x, 31, Ink);   // yeux fermés
            cv.Piece(Union(Capsule(16f, 37f, 30f, 41f, 3.2f), Capsule(30f, 41f, 45f, 38f, 3.4f)), fur, 3f, (x, y, c) => x > 37 ? Snow : c);
            return VolumeLakeArt.Glaze(cv.Finish(C(0.12f, 0.13f, 0.18f), 0.5f), Ellipse(30f, 42f, 19f, 2.4f), IceShadow);
        }

        /// <summary>Le traîneau 96×60 : patins recourbés, chargement sous sa toile bleue, guidon à l'arrière (à gauche), où se tient Siku.</summary>
        public static Color[,] Sled()
        {
            var cv = new VolumeCanvas(96, 60);
            Color dark = Darker(Wood, 0.66f);
            cv.Piece(Union(Capsule(8f, 51f, 78f, 51f, 1.5f), Capsule(78f, 51f, 88f, 46f, 1.5f), Capsule(88f, 46f, 89f, 38f, 1.4f)), dark, 1.4f);
            foreach (float x in new[] { 22f, 40f, 58f, 74f }) cv.Piece(Capsule(x, 51f, x + 1f, 42f, 1.2f), Wood, 1f);
            cv.Piece(Union(Capsule(20f, 42f, 14f, 18f, 1.4f), Capsule(14f, 18f, 8f, 17f, 1.6f)), Wood, 1.2f);
            cv.Piece(Box(16f, 38f, 82f, 43f), Wood, 2f, (x, y, c) => x % 9 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece(Capsule(82f, 40f, 89f, 38f, 1.4f), Wood, 1.2f);
            cv.Piece(Union(Ellipse(40f, 32f, 17f, 10f), Ellipse(62f, 33f, 14f, 8.5f), Box(26f, 32f, 74f, 39f)), C(0.22f, 0.42f, 0.66f), 6f,
                (x, y, c) => (x - 24) % 16 < 2 ? C(0.88f, 0.78f, 0.50f) : (x * 2 + y * 5) % 23 == 0 ? Darker(c, 0.84f) : c);
            cv.Piece(Union(Ellipse(52f, 22f, 8f, 3.4f), Ellipse(52f, 22f, 3f, 1.4f)), C(0.80f, 0.34f, 0.24f), 2.4f, (x, y, c) => x % 5 == 0 ? Cream : c);   // couverture roulée
            return VolumeLakeArt.Glaze(cv.Finish(C(0.14f, 0.11f, 0.12f), 0.5f), Ellipse(46f, 54f, 40f, 2.6f), IceShadow);
        }

        private static readonly Color Cream = C(0.97f, 0.93f, 0.82f);

        /// <summary>Renard polaire 52×34 : 0 = debout, 1 = assis, l'oeil sur le séchoir, 2 et 3 = il détale, un poisson dans la gueule, 4 et 5 = il trotte.</summary>
        public static Color[,] Fox(int pose)
        {
            var cv = new VolumeCanvas(52, 34);
            Color fur = C(0.97f, 0.97f, 0.99f), dim = C(0.80f, 0.84f, 0.92f);
            bool run = pose >= 2, sit = pose == 1;
            float f = pose % 2 == 0 ? 1f : -1f, hx = sit ? 31f : 37f, hy = sit ? 10f : 14f;
            void Leg(float x0, float x1, Color c) => cv.Piece(Capsule(x0, 22f, x1, 29f, 1.5f), c, 1.3f);
            if (sit)
            {
                cv.Piece(Capsule(19f, 28f, 9f, 27f, 3.4f), fur, 3f);
                cv.Piece(Capsule(21f, 24f, 28f, 16f, 5.6f), fur, 4.5f);
                Leg(28f, 29f, dim);
                Leg(26f, 26f, fur);
            }
            else
            {
                Leg(18f, run ? 17f - f * 5f : 18f, dim);
                Leg(32f, run ? 33f + f * 5f : 32f, dim);
                cv.Piece(Union(Capsule(14f, 19f, 5f, run ? 17f : 22f, 3.6f), Ellipse(4f, run ? 17f : 22f, 3f, 2.6f)), fur, 3f);
                cv.Piece(Capsule(17f, 19f, 31f, 18.5f, 5f), fur, 4.5f);
                Leg(15f, run ? 15f + f * 5f : 15f, fur);
                Leg(34f, run ? 35f - f * 5f : 34f, fur);
            }

            foreach (float ex in new[] { hx - 3.5f, hx + 1f })
            {
                cv.Piece((x, y) => y > hy - 8f && y < hy - 1.5f && Mathf.Abs(x - ex) < (y - hy + 8f) * 0.46f, ex < hx ? dim : fur, 1.2f);
            }

            cv.Piece(Union(Ellipse(hx, hy, 4.8f, 4.2f), Capsule(hx + 2f, hy + 1f, hx + 7f, hy + 2f, 1.8f)), fur, 3.4f);
            cv.Piece(Ellipse(hx + 8.6f, hy + 1.4f, 1.2f, 1.1f), Ink, 0.8f);
            cv.Dot(Mathf.RoundToInt(hx + 2f), Mathf.RoundToInt(hy - 1f), Ink);
            if (pose == 2 || pose == 3)
            {
                cv.Piece(Union(Ellipse(hx + 6f, hy + 5f, 2.2f, 4.4f), Capsule(hx + 6f, hy + 9f, hx + 4f, hy + 12f, 1f), Capsule(hx + 6f, hy + 9f, hx + 8f, hy + 12f, 1f)), C(0.74f, 0.42f, 0.32f), 1.8f);
            }

            return VolumeLakeArt.Glaze(cv.Finish(C(0.34f, 0.42f, 0.58f), 0.5f), Ellipse(24f, 31f, 15f, 1.8f), IceShadow);
        }

        /// <summary>Le coin d'Anik 112×60 : le trou dans la glace, la canne courte sur son chevalet et son fanion, le seau, la thermos, le tabouret.</summary>
        public static Color[,] FishingSpot()
        {
            var cv = new VolumeCanvas(112, 60);
            Color chips = C(0.92f, 0.97f, 1f), rim = C(0.58f, 0.74f, 0.88f);
            for (int i = 0; i < 14; i++)
            {
                float a = i * 2.4f;
                cv.Piece(Ellipse(30f + Mathf.Cos(a) * (17f + i % 3 * 3f), 46f + Mathf.Sin(a) * 8.5f, 1.8f, 1.2f), chips, 1f);
            }

            cv.Piece(Ellipse(30f, 46f, 15f, 7.4f), rim, 2f);
            cv.Piece(Ellipse(30f, 46.6f, 12f, 5.4f), C(0.05f, 0.12f, 0.22f), 1f, (x, y, c) => (x * 3 + y) % 17 == 0 ? C(0.16f, 0.30f, 0.44f) : c, 0.1f);
            cv.Piece(Union(Capsule(48f, 52f, 53f, 38f, 1.2f), Capsule(58f, 52f, 53f, 38f, 1.2f)), Wood, 1f);
            cv.Piece(Capsule(64f, 42f, 33f, 27f, 1.1f), Darker(Wood, 0.8f), 1f);
            cv.Piece(Capsule(33f, 27f, 31f, 46f, 0.35f), C(0.90f, 0.93f, 0.96f), 0.4f);
            cv.Piece(Capsule(53f, 38f, 53f, 18f, 0.8f), Wood, 0.8f);
            cv.Piece((x, y) => x > 53f && x < 63f && Mathf.Abs(y - 21.5f) < 4.2f - (x - 53f) * 0.4f, C(0.92f, 0.28f, 0.22f), 1f);
            cv.Piece(Union(Capsule(86f, 40f, 84f, 52f, 1.4f), Capsule(100f, 40f, 102f, 52f, 1.4f), Capsule(93f, 41f, 93f, 53f, 1.4f)), Darker(Wood, 0.7f), 1.2f);
            cv.Piece(Ellipse(93f, 39f, 11f, 4f), C(0.80f, 0.72f, 0.60f), 2.6f, (x, y, c) => (x * 5 + y * 3) % 7 == 0 ? Darker(c, 0.84f) : c);
            foreach ((float fx, float tilt) in new[] { (68f, -3f), (73f, 2f) })
            {
                cv.Piece(Union(Capsule(fx, 40f, fx + tilt, 31f, 1.8f), Capsule(fx + tilt, 31f, fx + tilt - 2.5f, 27f, 1f), Capsule(fx + tilt, 31f, fx + tilt + 2.5f, 27f, 1f)), C(0.62f, 0.72f, 0.74f), 1.6f);
            }

            cv.Piece((x, y) => y > 39f && y < 53f && Mathf.Abs(x - 70.5f) < 7.4f - (y - 39f) * 0.14f, C(0.66f, 0.70f, 0.76f), 4f, (x, y, c) => y == 43 || y == 49 ? Darker(c, 0.78f) : c);
            cv.Piece(Box(104f, 44f, 109f, 54f), C(0.22f, 0.48f, 0.42f), 2.2f, (x, y, c) => y < 47 ? C(0.80f, 0.82f, 0.84f) : c);
            return VolumeLakeArt.Glaze(cv.Finish(C(0.14f, 0.18f, 0.26f), 0.5f), Union(Ellipse(93f, 54f, 13f, 2f), Ellipse(71f, 53.5f, 9f, 1.6f)), IceShadow);
        }

        /// <summary>Étapes de l'igloo : 0 = le cercle tracé et le premier rang, puis il monte, 4 = fini.</summary>
        public const int IglooStages = 5;

        /// <summary>L'igloo 176×112, bloc par bloc ; <paramref name="lit"/> : fini, la lumière passe entre les blocs.</summary>
        public static Color[,] Igloo(int stage, bool lit = false)
        {
            var cv = new VolumeCanvas(176, 112);
            const float cx = 92f, floor = 98f, rx = 60f, ry = 76f;
            Color block = lit ? C(0.74f, 0.82f, 0.96f) : C(0.88f, 0.94f, 1f), warm = C(1f, 0.74f, 0.38f);
            float cut = stage >= 4 ? -1f : floor - 13f - stage * 14f;
            float Half(float y) => rx * Mathf.Sqrt(Mathf.Max(0f, 1f - (floor - y) * (floor - y) / (ry * ry)));
            Color Blocks(int x, int y, Color c)
            {
                // Les rangs suivent la rondeur : joints décalés, plus serrés vers les bords.
                float bow = (1f - Mathf.Pow((x - cx) / rx, 2f)) * 5f;
                float v = floor + 5f - bow - y, half = Mathf.Max(6f, Half(y));
                int row = Mathf.FloorToInt(v / 13f);
                float u = Mathf.Asin(Mathf.Clamp((x - cx) / half, -1f, 1f)) / Mathf.PI * (14f - row * 1.4f) + row * 0.5f;
                float within = v - row * 13f, along = u - Mathf.Floor(u);
                bool joint = within < 1.1f || along < 0.07f;
                if (joint) return lit ? warm : C(0.56f, 0.72f, 0.90f);
                int seed = Mathf.FloorToInt(u) * 7 + row * 13;
                return Darker(c, 0.93f + Mathf.Abs(seed % 4) * 0.035f);
            }

            if (stage < 4)
            {
                // Le dedans, vu par-dessus le mur, puis le mur du devant et son bord d'épaisseur.
                float w = Half(cut);
                cv.Piece((x, y) => Ellipse(cx, cut, w, w * 0.24f)(x, y), C(0.62f, 0.76f, 0.92f), 1f, (x, y, c) => y > cut + w * 0.04f ? C(0.44f, 0.60f, 0.82f) : (x + 200) % 15 < 1 ? Darker(c, 0.84f) : c);
                cv.Piece((x, y) => y < floor + 5f * (1f - Mathf.Pow((x - cx) / rx, 2f)) && Mathf.Abs(x - cx) < Half(Mathf.Min(y, floor)) && y > cut && !Ellipse(cx, cut, w - 4f, w * 0.24f - 1.5f)(x, y), block, 10f, Blocks);
                cv.Piece((x, y) => Ellipse(cx, cut, w, w * 0.24f)(x, y) && !Ellipse(cx, cut + 0.5f, w - 5f, w * 0.24f - 2.5f)(x, y), Snow, 1.4f);
            }
            else
            {
                cv.Piece((x, y) => y < floor + 5f * (1f - Mathf.Pow((x - cx) / rx, 2f)) && Mathf.Abs(x - cx) < Half(Mathf.Min(y, floor)), block, 16f, Blocks);
            }

            // L'entrée : un petit tunnel voûté devant.
            if (stage >= 1)
            {
                float top = stage == 1 ? 84f : 70f;
                cv.Piece((x, y) => y > top && y < 106f && (y > 84f ? Mathf.Abs(x - cx) < 19f : Ellipse(cx, 84f, 19f, 15f)(x, y)), Darker(block, 1.04f), 6f,
                    (x, y, c) => (y - 70) % 11 == 0 || (x + (y / 11) * 6) % 13 == 0 ? (lit ? warm : C(0.60f, 0.75f, 0.92f)) : c);
                cv.Piece((x, y) => y > top + 4f && y < 106f && (y > 88f ? Mathf.Abs(x - cx) < 11f : Ellipse(cx, 88f, 11f, 12f)(x, y)), lit ? C(1f, 0.80f, 0.42f) : C(0.16f, 0.24f, 0.40f), 1f,
                    (x, y, c) => lit ? Color.Lerp(C(1f, 0.92f, 0.60f), C(0.92f, 0.50f, 0.22f), Mathf.Abs(x - cx) / 11f) : c, lit ? 0.9f : 0.3f);
            }

            // Les blocs qui attendent, et la scie à neige.
            if (stage < 4)
            {
                foreach ((float bx, float by) in new[] { (12f, 96f), (28f, 98f), (19f, 87f) })
                {
                    cv.Piece(Box(bx - 8f, by - 5f, bx + 8f, by + 5f), C(0.86f, 0.93f, 1f), 2.4f);
                    cv.Piece(Box(bx - 7f, by - 7f, bx + 8f, by - 4f), Snow, 1.2f);
                }

                cv.Piece(Union(Capsule(160f, 104f, 165f, 88f, 1.5f), Box(163f, 78f, 168f, 89f)), Wood, 1.4f);
            }

            return VolumeLakeArt.Glaze(cv.Finish(lit ? C(0.14f, 0.20f, 0.40f) : C(0.28f, 0.42f, 0.64f), 0.45f), Ellipse(cx, 103f, rx + 8f, 6f), IceShadow);
        }
    }
}
