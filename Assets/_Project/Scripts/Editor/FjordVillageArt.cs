using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure les habitants des fjords, en volume (32 px par case) : le chantier où Ingrid rebâtit la barque de son père
    /// sur la rive, commande après commande (<see cref="Boatyard"/> : quille seule, membrures, premiers bordages, coque fermée,
    /// barque peinte, puis tréteaux vides quand elle navigue), et la barque finie sous sa voile carrée (<see cref="Sailing"/>).
    /// Y depuis le haut.
    /// </summary>
    public static class FjordVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.12f, 0.10f, 0.09f);
        private static readonly Color Pine = C(0.84f, 0.68f, 0.44f);
        private static readonly Color Oak = C(0.52f, 0.36f, 0.22f);
        private static readonly Color Tar = C(0.30f, 0.21f, 0.15f);
        private static readonly Color Paint = C(0.94f, 0.92f, 0.86f);
        private static readonly Color Red = C(0.78f, 0.20f, 0.18f);
        private static readonly Color Iron = C(0.24f, 0.24f, 0.27f);

        /// <summary>Étapes : 0 = quille seule, 4 = barque peinte, 5 = tréteaux vides (elle est sur le fjord).</summary>
        public const int Stages = 6;

        public const int YardWidth = 160;
        public const int YardHeight = 104;

        /// <summary>Le pied des tréteaux, au sol.</summary>
        public static readonly Vector2 YardPivot = new Vector2(0.5f, 6f / YardHeight);

        // La coque vue de côté : bord supérieur qui remonte vers les deux bouts, fond arrondi.
        private static float U(float x, float mid, float half) => (x - mid) / half;
        private static float Top(float u, float y0, float rise) => y0 - rise * u * u;
        private static float Bottom(float u, float y0, float lift) => y0 - lift * u * u * u * u;

        private static void Hull(VolumeCanvas cv, float mid, float half, float top, float rise, float bottom, float lift, float from, Color wood, bool painted, float waterline = 999f)
        {
            cv.Piece((x, y) =>
            {
                float u = U(x, mid, half);
                if (Mathf.Abs(u) >= 1f || y >= waterline) return false;
                float t = Top(u, top, rise), b = Bottom(u, bottom, lift);
                return y > t && y < b && (y - t) / (b - t) >= from;
            }, wood, 2.6f, (x, y, c) =>
            {
                float u = U(x, mid, half), t = Top(u, top, rise), b = Bottom(u, bottom, lift);
                float s = (y - t) / Mathf.Max(1f, b - t), strake = s * 5f, f = strake - Mathf.Floor(strake);
                if (painted && s < 0.2f) c = Paint;
                if (painted && s >= 0.2f && s < 0.27f) c = Red;
                if (f < 0.14f) return Darker(c, 0.66f);                // le bord du bordage du dessus, qui recouvre
                if (f > 0.86f) return Darker(c, 1.12f);
                return (x * 7 + (int)strake * 13) % 31 == 0 ? Darker(c, 0.86f) : c;
            });
        }

        /// <summary>
        /// Le chantier 160×104 à l'étape <paramref name="stage"/> ; <paramref name="frame"/> (0 à 3) fait fumer le pot de goudron.
        /// </summary>
        public static Color[,] Boatyard(int stage, int frame)
        {
            var cv = new VolumeCanvas(YardWidth, YardHeight);
            const float mid = 80f, half = 60f, top = 47f, rise = 17f, bottom = 75f, lift = 36f;

            // Copeaux au sol.
            for (int k = 0; k < 14; k++) cv.Piece(Ellipse(30f + (k * 37) % 100, 95f + (k % 3), 2.4f, 0.9f), Darker(Pine, 1.1f), 0.6f, null, 0f);

            // Les tréteaux.
            foreach (float tx in new[] { 48f, 112f })
            {
                cv.Piece(Union(Capsule(tx - 9f, 98f, tx - 2f, 78f, 1.6f), Capsule(tx + 9f, 98f, tx + 2f, 78f, 1.6f)), Oak, 1.6f);
                cv.Piece(Box(tx - 11f, 75f, tx + 11f, 80f), Darker(Oak, 1.1f), 1.8f);
            }

            bool boat = stage < 5;
            if (boat)
            {
                // Quille et étraves hautes aux deux bouts.
                Color keel = stage >= 4 ? Tar : Oak;
                cv.Piece((x, y) =>
                {
                    float u = U(x, mid, half);
                    if (Mathf.Abs(u) >= 0.97f) return false;
                    float b = Bottom(u, bottom, lift);
                    return y >= b - 1f && y < b + 3.5f;
                }, keel, 1.8f);
                foreach (float s in new[] { -1f, 1f })
                {
                    float ex = mid + s * half;
                    cv.Piece(Union(Capsule(ex - s * 3f, Bottom(0.97f, bottom, lift) + 1f, ex + s * 1f, 36f, 2.2f), Capsule(ex + s * 1f, 36f, ex - s * 1f, 22f, 2.2f)), keel, 2f);
                }
            }

            // Les membrures, visibles tant que la coque n'est pas fermée.
            if (boat && stage >= 1 && stage <= 2)
            {
                for (int k = 0; k < 7; k++)
                {
                    float rx = 32f + k * 16f, u = U(rx, mid, half);
                    cv.Piece(Union(Capsule(rx, Bottom(u, bottom, lift) - 1f, rx - 2f, (Top(u, top, rise) + Bottom(u, bottom, lift)) * 0.5f, 1.5f),
                        Capsule(rx - 2f, (Top(u, top, rise) + Bottom(u, bottom, lift)) * 0.5f, rx, Top(u, top, rise) - 1f, 1.5f)), Oak, 1.5f);
                }
            }

            if (boat && stage >= 2) Hull(cv, mid, half, top, rise, bottom, lift, stage == 2 ? 0.48f : 0f, stage >= 4 ? Tar : Pine, stage >= 4);

            // Barque finie : les rames posées en travers, et le petit drapeau à la poupe.
            if (stage == 4)
            {
                cv.Piece(Union(Capsule(54f, 40f, 104f, 33f, 1.2f), Capsule(60f, 43f, 112f, 37f, 1.2f)), C(0.78f, 0.62f, 0.40f), 1.2f);
                cv.Piece(Union(Ellipse(105f, 33f, 4f, 2f), Ellipse(113f, 37f, 4f, 2f)), C(0.78f, 0.62f, 0.40f), 1.4f);
                cv.Piece(Capsule(140f, 22f, 140f, 8f, 0.6f), WoodDark(), 0.6f);
                cv.Piece(Box(141f, 8f, 153f, 16f), Red, 1f, (x, y, c) => x == 145 || y == 12 ? C(0.20f, 0.26f, 0.56f) : x == 144 || x == 146 || y == 11 || y == 13 ? Paint : c);
            }

            // Le tas de planches et la hache plantée dans la souche, au début ; le pot de goudron sur son feu, pendant les travaux.
            if (stage <= 2)
            {
                for (int k = 0; k < 4; k++) cv.Piece(Box(2f, 90f - k * 3f, 30f - k * 2f, 93f - k * 3f), Darker(Pine, 1f - k * 0.04f), 1.4f, (x, y, c) => x % 9 == 0 ? Darker(c, 0.8f) : c);
            }

            if (stage == 0 || stage == 5)
            {
                // La souche et la hache plantée dedans.
                cv.Piece(Union(Ellipse(146f, 95f, 11f, 3.5f), Box(135f, 84f, 157f, 95f)), Oak, 2f, (x, y, c) => (x + y / 3) % 6 == 0 ? Darker(c, 0.8f) : c);
                cv.Piece(Ellipse(146f, 84f, 11f, 3.4f), C(0.84f, 0.70f, 0.48f), 1.2f,
                    (x, y, c) => ((int)new Vector2(x - 146f, (y - 84f) * 3f).magnitude) % 4 == 0 ? Darker(c, 0.82f) : c);
                cv.Piece(Capsule(143f, 80f, 128f, 64f, 1.3f), C(0.70f, 0.52f, 0.30f), 1.3f);
                cv.Piece((x, y) => x > 139f && x < 151f && y > 75f && y < 84f && y > 75f + (x - 139f) * 0.2f, Iron, 1.4f, (x, y, c) => x > 148 ? C(0.70f, 0.72f, 0.76f) : c);
            }

            if (stage >= 1 && stage <= 3)
            {
                cv.Piece(Union(Capsule(136f, 98f, 146f, 72f, 0.8f), Capsule(156f, 98f, 146f, 72f, 0.8f)), WoodDark(), 0.8f);
                for (int k = 0; k < 3; k++)
                {
                    float fx = 142f + k * 4f, fh = 4f + ((k + frame) % 3) * 1.5f;
                    cv.Piece(Ellipse(fx, 96f - fh * 0.5f, 1.8f, fh * 0.6f), (k + frame) % 2 == 0 ? C(1f, 0.58f, 0.18f) : C(1f, 0.80f, 0.32f), 1f, null, 0f);
                }

                cv.Piece(Union(Box(139f, 80f, 153f, 90f), Ellipse(146f, 80f, 7f, 2f)), Iron, 2.4f);
                cv.Piece(Ellipse(146f, 80f, 5.4f, 1.3f), C(0.08f, 0.06f, 0.05f), 0.6f);
                for (int k = 0; k < 3; k++)
                {
                    float t = ((k + frame / 4f) % 3f) / 3f, r = 1.8f + t * 2.4f;
                    if (t < 0.9f) cv.Piece(Ellipse(146f + Mathf.Sin(t * 5f + k) * 2.5f + t * 4f, 75f - t * 22f, r, r * 0.8f), Color.Lerp(C(0.58f, 0.56f, 0.56f), C(0.82f, 0.82f, 0.82f), t), 2f, null, 0f);
                }
            }

            // Tréteaux vides : un pot de peinture et le pinceau, la barque est partie naviguer.
            if (stage == 5)
            {
                cv.Piece(Box(72f, 86f, 82f, 97f), Paint, 1.6f, (x, y, c) => y < 89 ? Red : c);
                cv.Piece(Capsule(80f, 86f, 86f, 78f, 0.8f), C(0.66f, 0.50f, 0.30f), 0.8f);
            }

            return cv.Finish(Ink, 0.4f);
        }

        private static Color WoodDark() => C(0.36f, 0.24f, 0.14f);

        public const int SailWidth = 112;
        public const int SailHeight = 112;

        /// <summary>Le pied de la barque, à la ligne de flottaison.</summary>
        public static readonly Vector2 SailPivot = new Vector2(0.5f, 16f / SailHeight);

        /// <summary>La barque finie sous sa voile carrée rayée, de côté, proue à droite ; <paramref name="frame"/> (0 à 3) gonfle la voile et fait clapoter l'eau.</summary>
        public static Color[,] Sailing(int frame)
        {
            var cv = new VolumeCanvas(SailWidth, SailHeight);
            const float mid = 56f, half = 44f, top = 82f, rise = 12f, bottom = 102f, lift = 26f, water = 96f;
            float puff = Mathf.Sin(frame * Mathf.PI * 0.5f) * 1.5f;

            // Mât, vergue, voile rayée qui se gonfle.
            cv.Piece(Capsule(56f, 84f, 56f, 10f, 1.2f), WoodDark(), 1.2f);
            cv.Piece(Capsule(30f, 16f, 82f, 16f, 1.1f), WoodDark(), 1f);
            cv.Piece((x, y) =>
            {
                if (y < 17f || y > 64f) return false;
                float v = (y - 17f) / 47f, belly = (5f + puff) * Mathf.Sin(v * Mathf.PI);
                return x > 32f + belly * 0.4f - v * 2f && x < 80f + belly + v * 2f;
            }, Paint, 3f, (x, y, c) => ((x - 32) / 8) % 2 == 1 ? Red : c);
            cv.Piece(Union(Capsule(34f, 64f, 18f, 80f, 0.4f), Capsule(80f, 64f, 94f, 80f, 0.4f)), WoodDark(), 0.4f);

            // Le pêcheur à la barre, à la poupe.
            cv.Piece(Ellipse(24f, 76f, 3.4f, 4f), C(0.30f, 0.36f, 0.48f), 2f);
            cv.Piece(Ellipse(24f, 70f, 2.6f, 2.6f), C(0.96f, 0.80f, 0.66f), 1.6f);
            cv.Piece(Ellipse(24f, 68f, 2.8f, 1.6f), C(0.32f, 0.34f, 0.38f), 1.4f);

            Hull(cv, mid, half, top, rise, bottom, lift, 0f, Tar, true, water);
            foreach (float s in new[] { -1f, 1f })
            {
                float ex = mid + s * half;
                cv.Piece(Capsule(ex - s * 1f, 94f, ex + s * 1f, 64f, 1.8f), Tar, 1.8f);
            }

            // Clapotis et sillage à la ligne de flottaison.
            for (int k = 0; k < 6; k++)
            {
                float wx = 14f + k * 16f + (frame * 4 + k * 3) % 8;
                cv.Piece(Capsule(wx, water + 1f + (k % 2), wx + 6f, water + 1f + (k % 2), 0.8f), C(0.86f, 0.94f, 0.96f, 0.9f), 0.6f, null, 0f);
            }

            return cv.Finish(Ink, 0.4f);
        }
    }
}
