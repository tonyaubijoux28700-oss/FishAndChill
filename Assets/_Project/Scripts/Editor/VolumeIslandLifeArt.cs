using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vie de l'Île Mahana dans le style en volume (32 px par case, même taille à l'écran que <see cref="MahanaLifeArt"/>) :
    /// raie pastenague vue à travers l'eau du lagon, poisson volant, papillon tropical, bernard-l'ermite et frégate.
    /// Tête vers la droite, y compté depuis le haut pendant le dessin.
    /// </summary>
    public static class VolumeIslandLifeArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        /// <summary>
        /// Raie 56×44 vue de dessus sous l'eau : disque en losange aux ailes qui ondulent, dos tacheté, longue queue fine
        /// à dard. Teintée par l'eau et transparente (on la voit à travers le lagon). 2 images.
        /// </summary>
        public static Color[,] Ray(int frame)
        {
            var cv = new VolumeCanvas(56, 44);
            float flap = frame == 0 ? 1f : 0.82f;
            Color back = C(0.20f, 0.36f, 0.40f);
            cv.Piece((x, y) => x > 1f && x < 22f && Mathf.Abs(y - 22f) < 1.2f - (22f - x) * 0.04f, back, 0.5f); // queue
            cv.Piece(Ellipse(4f, 22f, 2f, 1.2f), Darker(back, 0.8f), 0.5f);                                          // dard
            cv.Piece((x, y) =>
            {
                float dx = (x - 34f) / 17f, dy = (y - 22f) / (19f * flap);
                return Mathf.Pow(Mathf.Abs(dx), 1.4f) + Mathf.Pow(Mathf.Abs(dy), 1.2f) <= 1f;
            }, back, 5f, (x, y, c) =>
            {
                if (((int)(x * 0.5f) * 7 + (int)(y * 0.5f) * 13) % 17 == 0) return Color.Lerp(c, C(0.62f, 0.78f, 0.76f), 0.45f); // taches claires
                return x > 44f && Mathf.Abs(y - 22f) < 4f ? Darker(c, 1.1f) : c;                                                  // museau
            });
            foreach (float ey in new[] { 19f, 25f }) cv.Dot(46, (int)ey, C(0.06f, 0.12f, 0.14f));                                 // yeux

            Color[,] p = cv.Finish(C(0.05f, 0.16f, 0.20f), 0.5f);
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < p.GetLength(1); y++)
                {
                    if (p[x, y].a <= 0f) continue;
                    Color c = Color.Lerp(p[x, y], C(0.06f, 0.30f, 0.36f), 0.45f); // vue à travers l'eau
                    c.a = 0.62f;
                    p[x, y] = c;
                }
            }

            return p;
        }

        /// <summary>
        /// Poisson volant 36×24, 3 images (sortie, plané les « ailes » ouvertes, plongeon) : dos bleu nuit, flanc argenté,
        /// grandes pectorales translucides à rayons, queue fourchue au lobe bas plus long.
        /// </summary>
        public static Color[,] FlyingFish(int frame)
        {
            var cv = new VolumeCanvas(36, 24);
            float angle = frame == 0 ? -0.35f : frame == 1 ? 0f : 0.35f; // y vers le bas : négatif = nez en l'air
            float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            System.Func<float, float, bool> Local(System.Func<float, float, bool> shape) => (x, y) =>
            {
                float dx = x - 18f, dy = y - 12f;
                return shape(18f + dx * cos + dy * sin, 12f - dx * sin + dy * cos);
            };

            Color back = C(0.16f, 0.30f, 0.58f), belly = C(0.86f, 0.90f, 0.94f), wing = C(0.62f, 0.82f, 0.96f);
            if (frame == 1)
            {
                cv.Piece(Local((x, y) => Ellipse(19f, 5f, 9f, 3.6f)(x, y) && y < 9f), wing, 1.5f,
                    (x, y, c) => (int)(x - y * 0.5f) % 3 == 0 ? Darker(c, 0.85f) : c, 0.3f);
            }

            cv.Piece(Local(Union((x, y) => x > 2f && x < 8f && Mathf.Abs(y - 12f + (x - 8f) * 0.35f) < (8f - x) * 0.5f + 0.5f,
                (x, y) => x > 2f && x < 8f && Mathf.Abs(y - 12f - (x - 8f) * 0.55f) < (8f - x) * 0.45f + 0.5f)), back, 1f); // queue
            cv.Piece(Local(Ellipse(18f, 12f, 12f, 3.6f)), back, 3f, (x, y, c) =>
            {
                float ly = 12f - (x - 18f) * Mathf.Sin(angle) + (y - 12f) * Mathf.Cos(angle) - 12f;
                return ly > 0.5f ? belly : ly > -0.5f ? Color.Lerp(back, belly, 0.5f) : c;
            });
            if (frame == 1)
            {
                cv.Piece(Local((x, y) => Ellipse(19f, 19f, 8f, 3f)(x, y) && y > 15f), Darker(wing, 0.88f), 1.5f,
                    (x, y, c) => (int)(x + y * 0.5f) % 3 == 0 ? Darker(c, 0.85f) : c);
            }

            Vector2 eye = new Vector2(18f + 8f * cos, 12f - 8f * sin - 0.5f);
            cv.Dot((int)eye.x, (int)eye.y, C(0.05f, 0.06f, 0.10f));
            return cv.Finish(C(0.06f, 0.10f, 0.22f));
        }

        /// <summary>Papillon tropical 26×22 vu de dessus : ailes orange vif à nervures, bordées de noir à points blancs. 2 images.</summary>
        public static Color[,] Butterfly(int frame)
        {
            var cv = new VolumeCanvas(26, 22);
            float open = frame == 0 ? 1f : 0.35f;
            Color fore = C(0.98f, 0.58f, 0.14f), hind = C(0.92f, 0.44f, 0.10f), black = C(0.10f, 0.08f, 0.08f);
            foreach (float side in new[] { -1f, 1f })
            {
                float s = side;
                cv.Piece((x, y) => { float u = (x - 13f) * s / open; return u > 0.8f && Ellipse(4.5f, 14f, 4f, 4.5f)(u, y); }, hind, 1f,
                    (x, y, c) => y > 17.5f ? black : c, 0.7f);
                cv.Piece((x, y) => { float u = (x - 13f) * s / open; return u > 0.8f && y < 13f && y > 1.5f && u < 1f + (13f - y) * 0.85f && u < 11.5f; }, fore, 1f,
                    (x, y, c) =>
                    {
                        float u = (x - 13f) * s / open;
                        if (u > (13f - y) * 0.85f - 0.4f || y < 2.6f) return (u > 8f && y < 6f && ((int)x + (int)y) % 3 == 0) ? C(1f, 1f, 1f) : black;
                        return ((int)(u * 0.7f + y * 0.4f)) % 4 == 0 ? Darker(c, 0.85f) : c; // nervures
                    }, 0.7f);
            }

            cv.Piece(Capsule(13f, 4f, 13f, 17f, 1.3f), black, 1f);
            cv.Piece(Capsule(12.5f, 4f, 10f, 0.5f, 0.4f), black, 0.3f); // antennes
            cv.Piece(Capsule(13.5f, 4f, 16f, 0.5f, 0.4f), black, 0.3f);
            return cv.Finish(C(0.10f, 0.06f, 0.04f), 0.3f);
        }

        /// <summary>
        /// Bernard-l'ermite 28×20 : coquille de murex beige spiralée et rayée, pattes rouge orangé qui alternent, grosse
        /// pince devant, yeux sur pédoncules. 2 images.
        /// </summary>
        public static Color[,] HermitCrab(int frame)
        {
            var cv = new VolumeCanvas(28, 20);
            Color shell = C(0.88f, 0.76f, 0.58f), crab = C(0.86f, 0.36f, 0.20f);
            for (int k = 0; k < 3; k++)
            {
                float x = 15f + k * 3.2f;
                float lift = (k + frame) % 2 == 0 ? 0f : 1.6f;
                cv.Piece(Union(Capsule(x, 13f, x + 1.8f, 16.5f - lift, 0.9f), Capsule(x + 1.8f, 16.5f - lift, x + 2.6f, 19f - lift, 0.7f)), crab, 1f);
            }

            cv.Piece(Union(Capsule(21f, 9f, 24f, 4f, 0.5f), Capsule(22f, 9f, 26f, 5f, 0.5f)), crab, 0.5f);                  // pédoncules
            cv.Piece(Union(Ellipse(24f, 4f, 1.2f, 1.2f), Ellipse(26f, 5f, 1.2f, 1.2f)), C(0.08f, 0.06f, 0.06f), 0.5f);
            cv.Piece(Union(Ellipse(23f, 11.5f, 4f, 3.2f), Ellipse(26f, 10f, 1.8f, 1.6f)), crab, 3f,
                (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 1.15f) : c);                                                         // pince
            cv.Piece(Union(Ellipse(11f, 10f, 9.5f, 7.5f), Ellipse(3.5f, 12f, 3f, 2.5f)), shell, 5f, (x, y, c) =>
            {
                float dx = x - 12.5f, dy = y - 9f;
                float spiral = Mathf.Repeat(Mathf.Atan2(dy, dx) / (Mathf.PI * 2f) * 4f + Mathf.Sqrt(dx * dx + dy * dy) * 0.42f, 1f);
                if (spiral < 0.14f) return Darker(c, 0.66f);
                return spiral < 0.45f ? Color.Lerp(c, C(0.74f, 0.48f, 0.34f), 0.35f) : c;
            });
            cv.Piece(Ellipse(12.5f, 9f, 1.4f, 1.4f), Darker(shell, 1.15f), 1f); // apex
            return cv.Finish(C(0.24f, 0.14f, 0.08f));
        }

        /// <summary>
        /// Frégate 60×28 vue de dessous en vol : longues ailes coudées noires à reflets bleutés, gorge rouge, bec crochu,
        /// longue queue fourchue. 2 images (battement).
        /// </summary>
        public static Color[,] Frigatebird(int frame)
        {
            var cv = new VolumeCanvas(60, 28);
            Color black = C(0.12f, 0.12f, 0.16f);
            float elbow = frame == 0 ? 7f : 12f, tip = frame == 0 ? 17f : 15f; // ailes en « M » puis presque à plat
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Union(Capsule(30f, 14f, 30f + s * 13f, elbow, 2.4f), Capsule(30f + s * 13f, elbow, 30f + s * 28f, tip, 1.5f),
                        Capsule(30f + s * 13f, elbow + 1f, 30f + s * 24f, tip - 0.5f, 1.5f)), black, 1.2f,
                    (x, y, c) => (int)(x * 0.7f + y) % 4 == 0 ? Color.Lerp(c, C(0.30f, 0.34f, 0.46f), 0.5f) : c);
            }

            cv.Piece(Union(Capsule(20f, 14f, 13f, 9f, 0.8f), Capsule(20f, 14f, 13f, 19f, 0.8f)), black, 0.8f); // queue fourchue
            cv.Piece(Ellipse(29f, 14f, 8f, 3f), black, 2.5f);
            cv.Piece(Ellipse(35f, 15f, 2.5f, 2f), C(0.86f, 0.22f, 0.20f), 2f);                                   // gorge rouge
            cv.Piece(Union(Capsule(36f, 14f, 42f, 14f, 0.9f), Ellipse(42f, 15f, 1f, 1f)), C(0.52f, 0.54f, 0.58f), 1f); // bec crochu
            return cv.Finish(C(0.04f, 0.04f, 0.06f), 0.3f);
        }

        /// <summary>Ombre au sol de la frégate : silhouette transparente.</summary>
        public static Color[,] FrigatebirdShadow()
        {
            Color[,] bird = Frigatebird(0);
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
