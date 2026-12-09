using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vie des fjords dans le style en volume (32 px par case, même taille à l'écran que <see cref="FjordLifeArt"/>) :
    /// phoque qui nage sous l'eau, macareux moine sur les galets, pygargue à queue blanche en vol et son ombre.
    /// Tête vers la droite, y depuis le haut.
    /// </summary>
    public static class VolumeFjordLifeArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        /// <summary>
        /// Phoque veau-marin 44×24 vu de dessus sous l'eau : corps fuselé tacheté, tête ronde, nageoires ; vu à travers
        /// l'eau (teinté et transparent). 2 images (les nageoires battent).
        /// </summary>
        public static Color[,] Seal(int frame)
        {
            var cv = new VolumeCanvas(44, 24);
            Color fur = C(0.40f, 0.40f, 0.38f);
            float sweep = frame == 0 ? 2.5f : -2.5f;
            cv.Piece(Union(Capsule(8f, 12f, 1.5f, 12f + sweep, 1.6f), Capsule(8f, 12f, 1.5f, 12f - sweep * 0.4f + 3f, 1.4f)), Darker(fur, 0.8f), 1.5f); // nageoires arrière
            foreach (float s in new[] { -1f, 1f }) cv.Piece(Capsule(27f, 12f + s * 4f, 29f - sweep * 0.6f, 12f + s * 9f, 1.5f), Darker(fur, 0.85f), 1.5f);
            cv.Piece(Ellipse(20f, 12f, 13f, 5.5f), fur, 4f, (x, y, c) => Hash((int)x / 2, (int)y / 2) < 0.18f ? Darker(c, 0.7f) : c);         // corps tacheté
            cv.Piece(Ellipse(35f, 12f, 4.6f, 4.2f), Darker(fur, 1.06f), 3.5f);                                                                 // tête
            cv.Dot(37, 10, C(0.04f, 0.04f, 0.04f));
            cv.Dot(37, 13, C(0.04f, 0.04f, 0.04f));
            Color[,] p = cv.Finish(C(0.06f, 0.08f, 0.08f), 0.45f);
            Color water = C(0.14f, 0.30f, 0.32f);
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

        private static float Hash(int x, int y)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + 77 * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }

        /// <summary>Macareux moine 20×24 sur les galets : dos noir, ventre blanc, joue grise, gros bec rouge et jaune, pattes orange. 2 images (il se dandine).</summary>
        public static Color[,] Puffin(int frame)
        {
            var cv = new VolumeCanvas(20, 24);
            Color black = C(0.08f, 0.08f, 0.10f), orange = C(0.96f, 0.50f, 0.16f);
            float lean = frame == 0 ? 0f : 1.2f;
            cv.Piece(Union(Capsule(frame == 0 ? 7f : 8f, 19f, frame == 0 ? 6f : 7.5f, 23f, 1f), Capsule(frame == 0 ? 12f : 10.5f, 19f, frame == 0 ? 13f : 11f, 23f, 1f)), orange, 1f); // pattes
            cv.Piece(Ellipse(9f + lean, 14f, 5.6f, 7f), black, 4f);                                                     // corps
            cv.Piece(Ellipse(10.6f + lean, 15f, 3.6f, 5.2f), C(0.94f, 0.94f, 0.92f), 3f);                              // ventre
            cv.Piece(Ellipse(10f + lean, 5.5f, 4.4f, 4f), black, 3f);                                                  // tête
            cv.Piece(Ellipse(10.8f + lean, 5.5f, 2.8f, 2.6f), C(0.82f, 0.84f, 0.86f), 2f);                             // joue
            cv.Piece(Union(Ellipse(15f + lean, 6f, 2.4f, 2.6f), Capsule(15f + lean, 6f, 18.5f + lean, 6.6f, 1f)), C(0.90f, 0.30f, 0.16f), 2f,
                (x, y, c) => x < 14.5f + lean ? C(0.96f, 0.76f, 0.20f) : c);                                         // gros bec
            cv.Dot((int)(11f + lean), 5, C(0.04f, 0.04f, 0.04f));
            return cv.Finish(C(0.04f, 0.04f, 0.06f), 0.45f);
        }

        /// <summary>
        /// Pygargue à queue blanche 68×48 vu de dessous en vol : immenses ailes brunes en planche, rémiges sombres
        /// digitées, tête claire, bec jaune, queue blanche en coin. 2 images (ailes déployées, rabattues).
        /// </summary>
        public static Color[,] Eagle(int frame)
        {
            var cv = new VolumeCanvas(68, 48);
            Color wing = C(0.36f, 0.26f, 0.18f), tip = C(0.12f, 0.09f, 0.07f);
            const float mid = 24f;
            float reach = frame == 0 ? 22f : 16f;
            foreach (float s in new[] { -1f, 1f })
            {
                float side = s;
                cv.Piece((x, y) =>
                {
                    float u = (y - mid) * side;
                    if (u < 1f || u > reach) return false;
                    float t = u / reach;
                    if (t > 0.82f && ((int)x % 4) < 1) return false;   // rémiges écartées comme des doigts
                    return x > 17f + t * 3f && x < 40f - t * t * 4f + Mathf.Sin(t * Mathf.PI) * 2f;
                }, wing, 2.5f, (x, y, c) =>
                {
                    float t = Mathf.Abs(y - mid) / reach;
                    if (t > 0.72f || x < 20f + t * 3f + 2f) return tip;
                    return ((int)x + (int)y) % 5 == 0 ? Darker(c, 0.85f) : c;
                });
            }

            cv.Piece((x, y) => x > 7f && x < 20f && Mathf.Abs(y - mid) < (20f - x) * 0.3f + 2f, C(0.94f, 0.92f, 0.88f), 2f); // queue blanche en coin
            cv.Piece(Ellipse(29f, mid, 10f, 5f), wing, 4f);                                                               // corps
            cv.Piece(Ellipse(42f, mid, 4f, 3.4f), C(0.80f, 0.72f, 0.56f), 3f);                                            // tête claire
            cv.Piece(Union(Ellipse(46.5f, mid, 2.2f, 1.8f), Capsule(46f, mid, 49f, mid + 1f, 0.9f)), C(0.96f, 0.80f, 0.20f), 1.5f); // bec jaune
            return cv.Finish(C(0.08f, 0.06f, 0.04f), 0.35f);
        }

        /// <summary>Ombre au sol du pygargue : silhouette transparente.</summary>
        public static Color[,] EagleShadow()
        {
            Color[,] bird = Eagle(0);
            for (int x = 0; x < bird.GetLength(0); x++)
            {
                for (int y = 0; y < bird.GetLength(1); y++)
                {
                    bird[x, y] = bird[x, y].a > 0.01f ? C(0f, 0f, 0f, 0.22f) : C(0f, 0f, 0f, 0f);
                }
            }

            return bird;
        }
    }
}
