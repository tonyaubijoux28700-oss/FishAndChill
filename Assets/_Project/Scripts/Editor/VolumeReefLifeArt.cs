using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vie de la Grande Barrière dans le style en volume (32 px par case, même taille à l'écran que <see cref="ReefLifeArt"/>) :
    /// tortue de mer sous l'eau, kangourou qui bondit, pélican australien en vol et son ombre. Tête vers la droite, y depuis le haut.
    /// </summary>
    public static class VolumeReefLifeArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        /// <summary>
        /// Tortue de mer 48×40 vue de dessus sous l'eau : carapace à écailles, nageoires en pagaie, tête ; le tout vu à
        /// travers l'eau (teinté et transparent). 2 images (les nageoires battent).
        /// </summary>
        public static Color[,] SeaTurtle(int frame)
        {
            var cv = new VolumeCanvas(48, 40);
            Color shell = C(0.36f, 0.32f, 0.18f), skin = C(0.46f, 0.50f, 0.36f);
            float sweep = frame == 0 ? 1f : -1f;
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Capsule(28f, 20f + s * 7f, 36f - sweep * 4f, 20f + s * 18f, 2.6f), skin, 2f);   // nageoires avant
                cv.Piece(Capsule(12f, 20f + s * 7f, 7f, 20f + s * (11f + sweep * s * 2f), 2f), skin, 1.5f); // nageoires arrière
            }

            cv.Piece(Union(Ellipse(40f, 20f, 4.4f, 3.6f), Capsule(33f, 20f, 38f, 20f, 2.6f)), skin, 3f, (x, y, c) => (x + y) % 5 == 0 ? Darker(c, 0.85f) : c); // tête
            cv.Piece(Ellipse(21f, 20f, 14f, 11f), shell, 5f, (x, y, c) =>
            {
                // Écailles : une centrale et un anneau découpé en plaques.
                float dx = (x - 21f) / 14f, dy = (y - 20f) / 11f, d = dx * dx + dy * dy;
                if (d > 0.82f) return Darker(c, 0.8f);
                if (Mathf.Abs(d - 0.3f) < 0.05f || (d > 0.3f && Mathf.Abs(Mathf.Repeat(Mathf.Atan2(dy, dx) * 5f / Mathf.PI, 1f) - 0.5f) < 0.06f)) return Darker(c, 0.7f);
                return (int)(x / 3 + y / 3) % 2 == 0 ? Darker(c, 1.1f) : c;
            });
            Color[,] p = cv.Finish(C(0.06f, 0.12f, 0.10f), 0.45f);
            Color water = C(0.20f, 0.56f, 0.66f);
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < p.GetLength(1); y++)
                {
                    if (p[x, y].a < 0.01f) continue;
                    Color c = Color.Lerp(p[x, y], water, 0.4f);
                    c.a = 0.7f;
                    p[x, y] = c;
                }
            }

            return p;
        }

        /// <summary>Kangourou roux de profil 36×44 : 2 images (posé sur sa queue, en plein bond).</summary>
        public static Color[,] Kangaroo(int frame)
        {
            var cv = new VolumeCanvas(36, 44);
            Color fur = C(0.70f, 0.44f, 0.26f), belly = C(0.90f, 0.78f, 0.62f), dark = C(0.46f, 0.28f, 0.16f);
            float lift = frame == 0 ? 0f : -3f;
            bool jump = frame == 1;
            cv.Piece(Capsule(12f, 30f + lift, jump ? 1f : 2f, jump ? 30f + lift : 40f, 2.2f), Darker(fur, 0.92f), 2f, (x, y, c) => x < 5 ? dark : c); // queue
            cv.Piece(Union(Capsule(14f, 30f + lift, jump ? 26f : 22f, jump ? 36f + lift : 41f, 2f), Capsule(jump ? 26f : 22f, jump ? 36f + lift : 41f, jump ? 32f : 27f, jump ? 37f + lift : 41f, 1.3f)),
                Darker(fur, 0.9f), 2f);                                                                                          // grande patte
            cv.Piece(Union(Ellipse(16f, 26f + lift, 7f, 9f), Capsule(18f, 20f + lift, 22f, 13f + lift, 3f)), fur, 4f);        // corps et cou
            cv.Piece(Ellipse(19f, 26f + lift, 3.5f, 6.5f), belly, 2.5f);
            cv.Piece(Capsule(21f, 22f + lift, 25f, 25f + lift, 1f), fur, 1f);                                                   // petits bras
            cv.Piece(Union(Ellipse(23f, 12f + lift, 4.4f, 3.8f), Capsule(23f, 13f + lift, 29f, 14f + lift, 2f)), fur, 3f);     // tête et museau
            cv.Piece(Union(Capsule(21f, 10f + lift, 19f, 3f + lift, 1.3f), Capsule(23.5f, 10f + lift, 23f, 3f + lift, 1.3f)), fur, 1.5f, (x, y, c) => y < 6 + lift ? dark : c); // oreilles
            cv.Dot(25, 11 + (int)lift, C(0.08f, 0.06f, 0.05f));
            cv.Dot(30, 14 + (int)lift, C(0.10f, 0.06f, 0.05f));
            Color[,] p = cv.Finish(C(0.24f, 0.14f, 0.08f), 0.45f);
            if (!jump) return p;
            // En plein bond : petite ombre au sol, détachée des pattes.
            return VolumeLakeArt.Glaze(p, Ellipse(18f, 42f, 10f, 1.6f), C(0.10f, 0.08f, 0.04f, 0.3f));
        }

        /// <summary>
        /// Pélican australien 64×48 vu de dessous en vol : grandes ailes blanches aux rémiges noires, long bec rose,
        /// courte queue noire. 2 images (ailes déployées, rabattues).
        /// </summary>
        public static Color[,] Pelican(int frame)
        {
            var cv = new VolumeCanvas(64, 48);
            Color white = C(0.96f, 0.96f, 0.94f), black = C(0.12f, 0.12f, 0.14f);
            const float mid = 24f;
            float reach = frame == 0 ? 22f : 15f;
            foreach (float s in new[] { -1f, 1f })
            {
                float side = s;
                cv.Piece((x, y) =>
                {
                    float u = (y - mid) * side;
                    if (u < 1f || u > reach) return false;
                    float t = u / reach;
                    return x > 16f + t * 6f && x < 34f - t * t * 5f;
                }, white, 2.5f, (x, y, c) =>
                {
                    float t = Mathf.Abs(y - mid) / reach;
                    if (t > 0.78f || (x < 16f + t * 6f + 3f && t > 0.25f)) return black;   // pointes et bord de fuite noirs
                    return (int)x % 4 == 0 ? Darker(c, 0.94f) : c;
                });
            }

            cv.Piece(Ellipse(12f, mid, 4f, 3f), black, 2f);                                                    // queue
            cv.Piece(Ellipse(25f, mid, 11f, 5f), white, 4f);                                                   // corps
            cv.Piece(Ellipse(40f, mid, 3.4f, 3f), white, 2.5f);                                                // tête
            cv.Piece(Union(Capsule(42f, mid, 58f, mid, 1.6f), Ellipse(49f, mid + 1.5f, 6f, 2f)), C(0.94f, 0.70f, 0.66f), 1.5f); // long bec et sa poche
            cv.Dot(41, (int)mid - 1, C(0.06f, 0.06f, 0.06f));
            return cv.Finish(C(0.20f, 0.20f, 0.24f), 0.3f);
        }

        /// <summary>Ombre au sol du pélican : silhouette transparente.</summary>
        public static Color[,] PelicanShadow()
        {
            Color[,] bird = Pelican(0);
            for (int x = 0; x < bird.GetLength(0); x++)
            {
                for (int y = 0; y < bird.GetLength(1); y++)
                {
                    if (bird[x, y].a > 0.01f) bird[x, y] = C(0.02f, 0.08f, 0.10f, 0.22f);
                }
            }

            return bird;
        }
    }
}
