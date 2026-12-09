using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vie de la baie dans le style en volume (32 px par case, même taille à l'écran que <see cref="JapanLifeArt"/>) :
    /// canard mandarin qui nage, grue du Japon qui traverse le ciel (et son ombre), pétale de cerisier qui tourne.
    /// Tête vers la droite, y depuis le haut.
    /// </summary>
    public static class VolumeJapanLifeArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Wake = C(0.86f, 0.94f, 0.98f, 0.55f);

        /// <summary>
        /// Canard mandarin 32×24 vu de 3/4 sur l'eau : flancs roux, voiles orange dressées sur le dos, poitrail violet,
        /// tête verte et cuivrée à large sourcil blanc, crête, bec rouge ; sillage. 2 images (le sillage bouge).
        /// </summary>
        public static Color[,] MandarinDuck(int frame)
        {
            var cv = new VolumeCanvas(32, 24);
            Color rust = C(0.80f, 0.54f, 0.30f), orange = C(0.96f, 0.58f, 0.16f), purple = C(0.36f, 0.24f, 0.40f);
            Color green = C(0.20f, 0.36f, 0.30f), copper = C(0.86f, 0.50f, 0.22f), white = C(0.98f, 0.98f, 0.96f);
            cv.Piece(Union(Ellipse(14f, 16f, 11f, 5f), (x, y) => x > 1f && x < 6f && Mathf.Abs(y - 14.5f) < (6f - x) * 0.5f + 1f), rust, 3.5f,
                (x, y, c) => y < 15 && (x + y) % 4 == 0 ? Darker(c, 0.9f) : y > 18 ? Darker(c, 0.88f) : c);              // corps et queue
            cv.Piece(Ellipse(21f, 15f, 3.6f, 4.2f), purple, 2.5f, (x, y, c) => x > 22 && y < 15 && (y % 2 == 0) ? white : c);   // poitrail rayé
            cv.Piece(Union(Ellipse(10f, 10.5f, 3f, 2.6f), Ellipse(14f, 10f, 2.6f, 2.4f)), orange, 2.5f,
                (x, y, c) => y < 9.5f ? Darker(c, 1.15f) : c);                                                           // voiles orange
            cv.Piece(Ellipse(24f, 8f, 4.4f, 4f), green, 3f, (x, y, c) => y > 9 ? copper : c);                         // tête
            cv.Piece(Union(Ellipse(21f, 5f, 3.2f, 1.6f), Capsule(19f, 5f, 16f, 6.5f, 1f)), copper, 1.5f);             // crête
            cv.Piece(Capsule(22f, 6.8f, 27f, 6.4f, 1f), white, 1f);                                                    // sourcil blanc
            cv.Piece(Capsule(28f, 9f, 31f, 9.5f, 1.1f), C(0.90f, 0.20f, 0.18f), 1.2f);                               // bec rouge
            cv.Dot(26, 8, C(0.06f, 0.06f, 0.06f));                                                                     // oeil
            int shift = frame == 0 ? 0 : 2;
            return VolumeLakeArt.Glaze(cv.Finish(C(0.16f, 0.10f, 0.08f), 0.45f),
                (x, y) => y > 20f && y < 22.5f && x < 26f && ((int)x + shift) % 4 < 2, Wake);
        }

        /// <summary>
        /// Grue du Japon 64×48 vue de dessous en vol : grandes ailes blanches aux rémiges noires, cou noir tendu, calotte
        /// rouge, bec pâle, pattes tendues en arrière. 2 images (ailes hautes, ailes basses).
        /// </summary>
        public static Color[,] Crane(int frame)
        {
            var cv = new VolumeCanvas(64, 48);
            Color white = C(0.96f, 0.96f, 0.94f), black = C(0.10f, 0.10f, 0.12f);
            const float mid = 24f;
            float reach = frame == 0 ? 22f : 15f;   // ailes déployées loin du corps, ou rabattues
            foreach (float s in new[] { -1f, 1f })
            {
                float side = s;
                cv.Piece((x, y) =>
                {
                    float u = (y - mid) * side;          // distance au corps, de chaque côté
                    if (u < 1f || u > reach) return false;
                    float t = u / reach;
                    float front = 35f - t * t * 4f, back = 18f + t * 7f;
                    return x > back && x < front;
                }, white, 2.5f, (x, y, c) =>
                {
                    float u = Mathf.Abs(y - mid), t = u / reach;
                    float back = 18f + t * 7f;
                    if (x < back + 4.5f && t > 0.2f && t < 0.85f) return black;   // rémiges noires au bord de fuite
                    if (t > 0.85f && ((int)x + (int)y) % 3 == 0) return Darker(c, 0.9f); // pointes digitées
                    return (int)x % 4 == 0 && u > 3f ? Darker(c, 0.94f) : c;
                });
            }

            cv.Piece(Ellipse(27f, mid, 10f, 3.8f), white, 3f);                                                         // corps
            cv.Piece(Union(Capsule(8f, mid - 1f, 18f, mid - 0.8f, 0.8f), Capsule(8f, mid + 1f, 18f, mid + 0.8f, 0.8f)), C(0.20f, 0.20f, 0.22f), 1f); // pattes en arrière
            cv.Piece(Capsule(35f, mid, 49f, mid, 1.4f), black, 1.5f);                                                   // long cou noir
            cv.Piece(Ellipse(51f, mid, 2.8f, 2.4f), white, 2f, (x, y, c) => x > 50.5f && y < mid ? C(0.86f, 0.12f, 0.12f) : c); // tête, calotte rouge
            cv.Piece(Capsule(53f, mid, 60f, mid + 0.4f, 0.8f), C(0.76f, 0.72f, 0.46f), 1f);                           // bec
            return cv.Finish(C(0.20f, 0.20f, 0.24f), 0.3f);
        }

        /// <summary>Ombre au sol de la grue : silhouette transparente.</summary>
        public static Color[,] CraneShadow()
        {
            Color[,] bird = Crane(0);
            for (int x = 0; x < bird.GetLength(0); x++)
            {
                for (int y = 0; y < bird.GetLength(1); y++)
                {
                    if (bird[x, y].a > 0.01f) bird[x, y] = C(0.02f, 0.06f, 0.08f, 0.22f);
                }
            }

            return bird;
        }

        /// <summary>Pétale de cerisier 14×14 qui tourne dans le vent : de face (en coeur, encoche au bout), puis de profil. 2 images.</summary>
        public static Color[,] Petal(int frame)
        {
            var cv = new VolumeCanvas(14, 14);
            Color pink = C(0.98f, 0.76f, 0.84f);
            if (frame == 0)
            {
                cv.Piece((x, y) => Ellipse(7f, 7f, 5f, 3.6f)(x, y) && !(x > 10.5f && Mathf.Abs(y - 7f) < 1f), pink, 2f,
                    (x, y, c) => x < 5 ? Darker(c, 0.9f) : y < 6 ? Darker(c, 1.08f) : c);
            }
            else
            {
                cv.Piece(Capsule(3f, 10f, 11f, 4f, 1.4f), pink, 1.2f);
            }

            return cv.Finish(C(0.62f, 0.34f, 0.44f), 0.35f);
        }
    }
}
