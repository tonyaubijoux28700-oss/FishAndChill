using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vie du lac dans le style en volume (32 px par case, même taille à l'écran que <see cref="LakeLifeArt"/>) :
    /// cygne tuberculé, canard colvert, libellule et poisson qui saute. Tête vers la droite, y depuis le haut.
    /// </summary>
    public static class VolumeLakeLifeArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Wake = C(0.70f, 0.90f, 0.92f, 0.55f);

        /// <summary>Cygne 56×44 : corps blanc en goutte, ailes relevées en plumes, cou en S, bec orange à tubercule noir. 2 images (sillage).</summary>
        public static Color[,] Swan(int frame)
        {
            var cv = new VolumeCanvas(56, 44);
            Color white = C(0.97f, 0.97f, 0.95f);
            cv.Piece(Union(Ellipse(22f, 29f, 17f, 8f), (x, y) => x > 3f && x < 12f && y > 18f && y < 32f && y > 30f - (12f - x) * 1.4f), white, 6f,
                (x, y, c) => y < 26f && (int)(x * 0.5f + y) % 5 == 0 ? Darker(c, 0.88f) : c);                                    // corps et queue relevée
            cv.Piece(Union(Ellipse(20f, 24f, 11f, 5f), Ellipse(12f, 21f, 6f, 4f)), white, 5f,
                (x, y, c) => (int)(x - y * 0.6f) % 4 == 0 ? Darker(c, 0.86f) : c);                                                  // aile
            cv.Piece(Union(Capsule(34f, 26f, 39f, 18f, 3f), Capsule(39f, 18f, 37f, 9f, 2.4f), Capsule(37f, 9f, 41f, 5f, 2.6f)), white, 3f); // cou en S
            cv.Piece(Union(Capsule(43f, 5f, 49f, 7f, 1.4f)), C(0.96f, 0.50f, 0.16f), 1.5f);                                        // bec
            cv.Piece(Ellipse(43.5f, 4.5f, 1.5f, 1.5f), C(0.10f, 0.08f, 0.08f), 1f);                                                 // tubercule
            cv.Dot(41, 5, C(0.08f, 0.06f, 0.06f));
            return VolumeLakeArt.Glaze(cv.Finish(C(0.30f, 0.34f, 0.40f), 0.45f), (x, y) => Ellipse(22f, 36f, 19f, 3.2f)(x, y) && ((int)x + (frame == 0 ? 0 : 2)) % 4 != 0, Wake); // sillage
        }

        /// <summary>Canard colvert mâle 36×28 : tête vert bouteille irisée, collier blanc, poitrine brune, dos gris, miroir bleu. 2 images.</summary>
        public static Color[,] Duck(int frame)
        {
            var cv = new VolumeCanvas(36, 28);
            cv.Piece(Union(Ellipse(15f, 18f, 12f, 5.5f), (x, y) => x > 2f && x < 7f && y > 12f && y < 18f && y > 16f - (7f - x) * 0.9f), C(0.72f, 0.72f, 0.70f), 4f,
                (x, y, c) => x > 20f ? C(0.50f, 0.30f, 0.20f) : x < 6f ? C(0.18f, 0.18f, 0.20f) : (int)(x + y) % 4 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece(Ellipse(13f, 15f, 6f, 2.6f), C(0.56f, 0.52f, 0.46f), 3f, (x, y, c) => x > 13f && x < 17f ? C(0.22f, 0.36f, 0.80f) : c); // aile et miroir
            cv.Piece(Capsule(24f, 14f, 26f, 9f, 2.2f), C(0.96f, 0.96f, 0.94f), 2f);                                                 // collier
            cv.Piece(Ellipse(27f, 7f, 4.6f, 4f), C(0.10f, 0.42f, 0.22f), 4f, (x, y, c) => y < 6f && x < 27f ? Darker(c, 1.35f) : c);   // tête irisée
            cv.Piece(Capsule(31f, 8f, 34.5f, 8.5f, 1.3f), C(0.96f, 0.84f, 0.26f), 1.5f);                                             // bec
            cv.Dot(28, 6, C(0.05f, 0.05f, 0.05f));
            return VolumeLakeArt.Glaze(cv.Finish(C(0.14f, 0.14f, 0.16f), 0.45f), (x, y) => Ellipse(15f, 23f, 13f, 2.4f)(x, y) && ((int)x + (frame == 0 ? 0 : 2)) % 4 != 0, Wake);
        }

        /// <summary>Libellule 32×28 vue de dessus : abdomen bleu métallique annelé, gros yeux, quatre ailes veinées transparentes. 2 images.</summary>
        public static Color[,] Dragonfly(int frame)
        {
            var cv = new VolumeCanvas(32, 28);
            Color wing = C(0.86f, 0.94f, 1f, 0.55f);
            float spread = frame == 0 ? 1f : 0.55f;
            foreach (float s in new[] { -1f, 1f })
            {
                float side = s;
                cv.Piece(Ellipse(20f, 14f + side * 6f * spread, 3f, 6f * spread), wing, 0.8f, (x, y, c) => (x + y) % 3 == 0 ? C(0.60f, 0.72f, 0.80f, 0.7f) : c, 0f, 1f);
                cv.Piece(Ellipse(15f, 14f + side * 6f * spread, 2.6f, 5.4f * spread), wing, 0.8f, (x, y, c) => (x - y) % 3 == 0 ? C(0.60f, 0.72f, 0.80f, 0.7f) : c, 0f, 1f);
            }

            cv.Piece(Capsule(2f, 14f, 17f, 14f, 1.4f), C(0.18f, 0.42f, 0.82f), 2f, (x, y, c) => x % 3 == 0 ? Darker(c, 0.65f) : c); // abdomen annelé
            cv.Piece(Ellipse(19f, 14f, 3f, 2.4f), C(0.16f, 0.50f, 0.56f), 2.5f);                                                    // thorax
            cv.Piece(Union(Ellipse(23f, 12.5f, 2f, 2f), Ellipse(23f, 15.5f, 2f, 2f)), C(0.30f, 0.70f, 0.62f), 2f);                 // yeux
            return cv.Finish(C(0.06f, 0.10f, 0.20f), 0.3f);
        }

        /// <summary>Petit poisson argenté qui saute 32×20, 3 images : sortie (nez en haut), sommet courbé, plongeon.</summary>
        public static Color[,] JumpingFish(int frame)
        {
            var cv = new VolumeCanvas(32, 20);
            float angle = frame == 0 ? -0.45f : frame == 1 ? 0f : 0.45f;
            float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            System.Func<float, float, bool> Local(System.Func<float, float, bool> shape) => (x, y) =>
            {
                float dx = x - 16f, dy = y - 10f;
                return shape(16f + dx * cos + dy * sin, 10f - dx * sin + dy * cos);
            };

            float bend = frame == 1 ? 1.5f : 0f;
            Color back = C(0.30f, 0.44f, 0.50f), belly = C(0.90f, 0.92f, 0.94f);
            cv.Piece(Local((x, y) => x > 3f && x < 9f && Mathf.Abs(y - 10f - bend) < (9f - x) * 0.7f + 0.6f), back, 1f);      // queue fourchue
            cv.Piece(Local((x, y) => Ellipse(17f, 10f + bend * (17f - x) / 10f, 10f, 3.6f)(x, y)), back, 3f, (x, y, c) =>
            {
                float ly = 10f - (x - 16f) * sin + (y - 10f) * cos - 10f;
                return ly > 0.6f ? belly : ly > -0.6f ? Color.Lerp(back, belly, 0.6f) : c;
            });
            cv.Piece(Local((x, y) => x > 14f && x < 20f && y < 7f && y > 7f - (x - 14f) * 0.5f), back, 1f);                   // dorsale
            cv.Dot((int)(16f + 7.5f * cos), (int)(10f - 7.5f * sin - 0.5f), C(0.05f, 0.06f, 0.08f));
            return cv.Finish(C(0.10f, 0.16f, 0.20f), 0.45f);
        }
    }
}
