using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vie du fleuve dans le style en volume (32 px par case, même taille à l'écran que <see cref="AmazonLifeArt"/>) :
    /// dauphin rose qui fait surface, caïman qui dérive, morpho bleu, ara rouge. Tête vers la droite, y depuis le haut.
    /// </summary>
    public static class VolumeAmazonLifeArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Wake = C(0.80f, 0.74f, 0.56f, 0.55f);

        /// <summary>
        /// Dauphin rose (boto) 56×24 vu de dessus en train de faire surface : dos rose bosselé sans vraie dorsale, front
        /// rond, long rostre fin, évent, sillage clair. 2 images (dos plus ou moins sorti).
        /// </summary>
        public static Color[,] RiverDolphin(int frame)
        {
            var cv = new VolumeCanvas(56, 24);
            float out1 = frame == 0 ? 1f : 0.8f;
            Color pink = C(0.94f, 0.62f, 0.66f);
            cv.Piece(Union(Ellipse(10f, 12f, 4f, 2.2f * out1), (x, y) => x > 2f && x < 8f && Mathf.Abs(y - 12f) < (8f - x) * 0.9f + 0.5f), Darker(pink, 0.85f), 1.5f); // queue
            cv.Piece(Ellipse(26f, 12f, 16f, 5.5f * out1), pink, 5f, (x, y, c) =>
            {
                if (y < 10 && (x / 5) % 2 == 0) return Darker(c, 0.92f);   // dos bosselé
                return (x * 3 + y * 7) % 19 == 0 ? Darker(c, 1.1f) : c;
            });
            cv.Piece(Ellipse(40f, 12f, 5f, 4.6f * out1), Darker(pink, 1.06f), 4f);                                  // melon
            cv.Piece(Capsule(44f, 12f, 54f, 12.5f, 1.3f), Darker(pink, 0.92f), 1.5f);                                // rostre
            cv.Dot(37, 9, C(0.30f, 0.16f, 0.20f));                                                                    // évent
            cv.Dot(43, 10, C(0.12f, 0.08f, 0.08f));
            return VolumeLakeArt.Glaze(cv.Finish(C(0.40f, 0.20f, 0.24f), 0.45f),
                (x, y) => (Ellipse(24f, 12f, 21f, 8f)(x, y) && !Ellipse(24f, 12f, 19f, 6.5f)(x, y)) && ((int)x + frame * 2) % 3 != 0, Wake);
        }

        /// <summary>
        /// Caïman 52×20 qui dérive à la surface : seuls le museau, les yeux et la crête du dos dépassent, écailles en
        /// rangées, le reste deviné sous l'eau (transparent). 2 images (la queue ondule).
        /// </summary>
        public static Color[,] Caiman(int frame)
        {
            var cv = new VolumeCanvas(52, 20);
            Color hide = C(0.30f, 0.32f, 0.20f);
            float sway = frame == 0 ? 2f : -2f;
            cv.Piece((x, y) => x > 2f && x < 20f && Mathf.Abs(y - 10f - sway * (20f - x) / 18f) < 1.2f + (x - 2f) * 0.12f, hide, 1.5f);   // queue
            cv.Piece(Ellipse(28f, 10f, 11f, 4.5f), hide, 3f, (x, y, c) => (x % 3 == 0 && Mathf.Abs(y - 10) < 3) ? Darker(c, 1.25f) : c); // dos et écailles
            cv.Piece(Union(Capsule(38f, 10f, 49f, 10f, 2.6f), Ellipse(39f, 10f, 3.6f, 3.6f)), Darker(hide, 1.05f), 2.5f);                // tête et museau
            cv.Piece(Union(Ellipse(40f, 7.5f, 1.6f, 1.4f), Ellipse(40f, 12.5f, 1.6f, 1.4f)), C(0.80f, 0.70f, 0.24f), 1.5f);              // yeux
            cv.Dot(40, 7, C(0.05f, 0.05f, 0.04f));
            cv.Dot(40, 12, C(0.05f, 0.05f, 0.04f));
            cv.Piece(Ellipse(48.5f, 10f, 1.4f, 1.6f), Darker(hide, 0.8f), 1f);                                                            // narines
            Color[,] p = cv.Finish(C(0.10f, 0.12f, 0.08f), 0.45f);
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < p.GetLength(1); y++)
                {
                    if (p[x, y].a <= 0f) continue;
                    bool above = x >= 37 || (x > 18 && x < 40 && Mathf.Abs(y - 10) < 2); // tête et crête hors de l'eau
                    if (!above)
                    {
                        Color c = Color.Lerp(p[x, y], C(0.40f, 0.36f, 0.22f), 0.35f);
                        c.a = 0.6f;
                        p[x, y] = c;
                    }
                }
            }

            return p;
        }

        /// <summary>Morpho 26×22 vu de dessus : ailes bleu électrique à reflets, bord noir à points blancs, corps fin. 2 images.</summary>
        public static Color[,] Morpho(int frame)
        {
            var cv = new VolumeCanvas(26, 22);
            float open = frame == 0 ? 1f : 0.35f;
            Color blue = C(0.18f, 0.52f, 0.98f), black = C(0.06f, 0.06f, 0.10f);
            foreach (float s in new[] { -1f, 1f })
            {
                float side = s;
                cv.Piece((x, y) => { float u = (x - 13f) * side / open; return u > 0.8f && Ellipse(6.5f, 8.5f, 6.5f, 7f)(u, y); }, blue, 2f, (x, y, c) =>
                {
                    float u = (x - 13f) * side / open;
                    float d = ((u - 6.5f) / 6.5f) * ((u - 6.5f) / 6.5f) + ((y - 8.5f) / 7f) * ((y - 8.5f) / 7f);
                    if (d > 0.72f) return (u > 6f && y < 6 && (x + y) % 3 == 0) ? C(0.96f, 0.96f, 0.98f) : black;
                    return d < 0.2f ? Darker(c, 1.25f) : c;
                });
                cv.Piece((x, y) => { float u = (x - 13f) * side / open; return u > 0.8f && Ellipse(5f, 16.5f, 4.6f, 4.5f)(u, y); }, Darker(blue, 0.85f), 1.5f,
                    (x, y, c) => y > 18 ? black : c);
            }

            cv.Piece(Capsule(13f, 4f, 13f, 18f, 1f), black, 1f);
            cv.Piece(Union(Capsule(12.5f, 4f, 10.5f, 0.5f, 0.4f), Capsule(13.5f, 4f, 15.5f, 0.5f, 0.4f)), black, 0.3f);
            return cv.Finish(C(0.04f, 0.06f, 0.16f), 0.3f);
        }

        /// <summary>Ara rouge 56×32 vu de dessous en vol : ailes rouges, bande jaune, pointes bleues, longue queue. 2 images.</summary>
        public static Color[,] Macaw(int frame)
        {
            var cv = new VolumeCanvas(56, 32);
            Color red = C(0.88f, 0.16f, 0.14f), yellow = C(0.98f, 0.80f, 0.20f), blue = C(0.16f, 0.40f, 0.86f);
            float elbow = frame == 0 ? 8f : 14f, tip = frame == 0 ? 16f : 17f;
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Union(Capsule(28f, 14f, 28f + s * 12f, elbow, 3f), Capsule(28f + s * 12f, elbow, 28f + s * 25f, tip, 2.2f),
                        Capsule(28f + s * 10f, elbow + 2f, 28f + s * 21f, tip + 1f, 2f)), red, 1.5f, (x, y, c) =>
                {
                    float d = Mathf.Abs(x - 28f);
                    if (d > 18f) return blue;
                    return d > 11f && d < 15f ? yellow : (x + y) % 4 == 0 ? Darker(c, 0.88f) : c;
                });
            }

            cv.Piece(Union(Capsule(20f, 14f, 6f, 12f, 1.6f), Capsule(20f, 15f, 5f, 17f, 1.4f)), red, 1.2f, (x, y, c) => x < 10 ? blue : c); // longue queue
            cv.Piece(Ellipse(27f, 14.5f, 8f, 3.6f), red, 3f);
            cv.Piece(Ellipse(35f, 14.5f, 3.4f, 3f), red, 2.5f, (x, y, c) => x > 35 && y < 15 ? C(0.96f, 0.94f, 0.90f) : c);                  // tête, joue blanche
            cv.Piece(Union(Ellipse(39f, 15f, 2.2f, 2f), Capsule(39f, 15f, 41f, 17f, 0.8f)), C(0.90f, 0.86f, 0.78f), 1.5f);                    // gros bec crochu
            return cv.Finish(C(0.20f, 0.04f, 0.04f), 0.35f);
        }

        /// <summary>Ombre au sol de l'ara : silhouette transparente.</summary>
        public static Color[,] MacawShadow()
        {
            Color[,] bird = Macaw(0);
            for (int x = 0; x < bird.GetLength(0); x++)
            {
                for (int y = 0; y < bird.GetLength(1); y++)
                {
                    if (bird[x, y].a > 0.01f) bird[x, y] = C(0.02f, 0.08f, 0.03f, 0.22f);
                }
            }

            return bird;
        }
    }
}
