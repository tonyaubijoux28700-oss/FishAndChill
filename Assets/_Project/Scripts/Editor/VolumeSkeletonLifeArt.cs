using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vie de la Côte des Squelettes dans le style en volume (32 px par case, même taille à l'écran que
    /// <see cref="SkeletonLifeArt"/>) : otarie qui se dandine sur la plage, otarie qui nage sous l'eau, vautour oricou en
    /// vol et son ombre. Tête vers la droite, y depuis le haut.
    /// </summary>
    public static class VolumeSkeletonLifeArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Fur = C(0.36f, 0.30f, 0.24f);

        /// <summary>Otarie à fourrure de profil 44×28 sur la plage : 2 images (dressée sur ses nageoires, affalée).</summary>
        public static Color[,] Seal(int frame)
        {
            var cv = new VolumeCanvas(44, 28);
            Color light = C(0.52f, 0.44f, 0.34f);
            float lift = frame == 0 ? -4f : 0f;
            cv.Piece(Union(Capsule(6f, 23f, 1.5f, 25f - lift * 0.3f, 1.6f), Capsule(6f, 23f, 3f, 27f, 1.4f)), Darker(Fur, 0.85f), 1.5f);   // nageoires arrière
            cv.Piece(Ellipse(17f, 19.5f, 14f, 6.5f), Fur, 5f, (x, y, c) => y > 20f && x > 12f ? light : c);                                 // corps, ventre clair
            cv.Piece(Capsule(24f, 18f, 32f, 12f + lift, 5.5f), Fur, 4.5f, (x, y, c) => x > 28f && y > 13f + lift ? light : c);              // cou dressé
            cv.Piece(Ellipse(29f, 25.5f, 4f, 1.6f), Darker(Fur, 0.85f), 1.5f);                                                         // nageoire avant
            cv.Piece(Ellipse(34f, 10f + lift, 4.6f, 3.8f), Fur, 3.5f);                                                                    // tête
            cv.Piece(Capsule(36f, 11f + lift, 41f, 12f + lift, 1.8f), Darker(Fur, 0.9f), 2f);                                            // museau
            cv.Piece(Capsule(32f, 7f + lift, 31f, 5.5f + lift, 0.6f), Darker(Fur, 0.8f), 0.6f);                                          // petite oreille
            cv.Dot(36, 9 + (int)lift, C(0.04f, 0.04f, 0.04f));
            cv.Dot(41, 12 + (int)lift, C(0.10f, 0.06f, 0.05f));
            return VolumeLakeArt.Glaze(cv.Finish(C(0.14f, 0.10f, 0.08f), 0.45f), Ellipse(18f, 26f, 15f, 2f), C(0.20f, 0.16f, 0.10f, 0.3f));
        }

        /// <summary>
        /// Otarie 44×24 vue de dessus sous l'eau : corps fuselé brun, longues nageoires avant en ailes (elle nage avec),
        /// tête pointue ; vue à travers l'eau (teintée et transparente). 2 images (les nageoires battent).
        /// </summary>
        public static Color[,] SealSwimming(int frame)
        {
            var cv = new VolumeCanvas(44, 24);
            float sweep = frame == 0 ? 3f : -3f;
            cv.Piece(Union(Capsule(8f, 12f, 1.5f, 10f, 1.4f), Capsule(8f, 12f, 1.5f, 14f, 1.4f)), Darker(Fur, 0.8f), 1.5f);              // nageoires arrière
            foreach (float s in new[] { -1f, 1f }) cv.Piece(Capsule(26f, 12f + s * 4f, 22f - sweep, 12f + s * 11f, 1.8f), Darker(Fur, 0.85f), 1.5f); // nageoires avant
            cv.Piece(Ellipse(20f, 12f, 13f, 5f), Fur, 4f);
            cv.Piece(Union(Ellipse(35f, 12f, 4f, 3.6f), Capsule(36f, 12f, 41f, 12f, 1.6f)), Darker(Fur, 1.08f), 3f);                      // tête pointue
            Color[,] p = cv.Finish(C(0.08f, 0.06f, 0.05f), 0.45f);
            Color water = C(0.16f, 0.28f, 0.28f);
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < p.GetLength(1); y++)
                {
                    if (p[x, y].a < 0.01f) continue;
                    Color c = Color.Lerp(p[x, y], water, 0.45f);
                    c.a = 0.7f;
                    p[x, y] = c;
                }
            }

            return p;
        }

        /// <summary>
        /// Vautour oricou 64×48 vu de dessous en vol : grandes ailes sombres aux rémiges digitées, bande claire sous l'aile,
        /// cuisses blanches, tête nue rosée. 2 images (ailes déployées, rabattues).
        /// </summary>
        public static Color[,] Vulture(int frame)
        {
            var cv = new VolumeCanvas(64, 48);
            Color wing = C(0.22f, 0.18f, 0.16f), tip = C(0.10f, 0.08f, 0.08f);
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
                    if (t > 0.8f && ((int)x % 4) < 1) return false;   // rémiges écartées
                    return x > 16f + t * 3f && x < 37f - t * t * 4f + Mathf.Sin(t * Mathf.PI) * 2f;
                }, wing, 2.5f, (x, y, c) =>
                {
                    float t = Mathf.Abs(y - mid) / reach;
                    if (t > 0.72f || x < 19f + t * 3f + 2f) return tip;
                    if (x > 31f - t * 3f && x < 34f - t * 3f && t > 0.15f) return C(0.70f, 0.64f, 0.56f);   // bande claire sous l'aile
                    return ((int)x + (int)y) % 5 == 0 ? Darker(c, 0.85f) : c;
                });
            }

            cv.Piece((x, y) => x > 8f && x < 18f && Mathf.Abs(y - mid) < (18f - x) * 0.25f + 2f, tip, 2f);            // queue courte
            cv.Piece(Ellipse(26f, mid, 9.5f, 4.6f), wing, 4f);                                                            // corps
            cv.Piece(Ellipse(30f, mid, 4f, 2.6f), C(0.74f, 0.70f, 0.64f), 2f);                                            // jabot clair
            cv.Piece(Capsule(34f, mid, 39f, mid, 1.8f), C(0.80f, 0.52f, 0.50f), 2f);                                      // cou nu
            cv.Piece(Ellipse(41f, mid, 3.2f, 2.8f), C(0.84f, 0.56f, 0.54f), 2.5f);                                        // tête nue rosée
            cv.Piece(Capsule(43f, mid, 46.5f, mid + 0.8f, 1.2f), C(0.30f, 0.28f, 0.26f), 1.5f);                           // bec
            return cv.Finish(C(0.06f, 0.05f, 0.04f), 0.35f);
        }

        /// <summary>Ombre au sol du vautour : silhouette transparente.</summary>
        public static Color[,] VultureShadow()
        {
            Color[,] bird = Vulture(0);
            for (int x = 0; x < bird.GetLength(0); x++)
            {
                for (int y = 0; y < bird.GetLength(1); y++)
                {
                    bird[x, y] = bird[x, y].a > 0.01f ? C(0.05f, 0.05f, 0.06f, 0.28f) : C(0f, 0f, 0f, 0f);
                }
            }

            return bird;
        }
    }
}
