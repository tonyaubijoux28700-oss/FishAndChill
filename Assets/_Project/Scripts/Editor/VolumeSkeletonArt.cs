using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La Côte des Squelettes dans le style en volume (32 px par case). Tuiles de sol (32×32, y depuis le bas,
    /// périodiques) : Atlantique froid, eau laiteuse, sable pâle, plaine de graviers ocre, lit de rivière à sec craquelé,
    /// piste à deux ornières. Objets (y depuis le haut) : touffes d'herbe sèche, os blanchis. Repères, arbres morts,
    /// rochers et welwitschia sont déjà en volume (<see cref="SkeletonLandmarkArt"/>, <see cref="SkeletonTerrainArt"/>).
    /// </summary>
    public static class VolumeSkeletonArt
    {
        public const int Size = 32;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static int Wrap(int v) => ((v % Size) + Size) % Size;

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }

        private static readonly Color Bone = C(0.92f, 0.88f, 0.78f);

        // ---------- Eau et sols ----------

        /// <summary>Atlantique froid gris-vert, image <paramref name="frame"/> (0 à 3) : la houle de l'île.</summary>
        public static Color[,] Ocean(int variant, int frame) => SkeletonArt.Ocean(VolumeGroundArt.DeepWater(variant, frame));

        /// <summary>Eau peu profonde laiteuse : le lagon de l'île, éteint.</summary>
        public static Color[,] Shallow(int variant) => SkeletonArt.Shallow(VolumeGroundArt.Lagoon(variant));

        /// <summary>Sable pâle et terne à rides ; 1 = coquillage, 2 = étoile de mer.</summary>
        public static Color[,] Sand(int variant) => SkeletonArt.Sand(VolumeGroundArt.Sand(variant));

        /// <summary>Plaine de graviers ocre du désert : fond tassé, cailloux en relief rouille et gris, lichen orange par endroits.</summary>
        public static Color[,] Gravel(int variant)
        {
            Color baseC = C(0.60f, 0.51f, 0.40f), dark = C(0.52f, 0.44f, 0.34f), light = C(0.68f, 0.59f, 0.47f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 61 + variant) + (Hash(x, y, 60 + variant) - 0.5f) * 0.5f;
                    p[x, y] = n < -0.45f ? dark : n > 0.45f ? light : baseC;
                }
            }

            var random = new System.Random(410 + variant);
            Color[] stones = { C(0.52f, 0.36f, 0.26f), C(0.60f, 0.58f, 0.54f), C(0.44f, 0.30f, 0.22f), C(0.78f, 0.70f, 0.58f) };
            for (int k = 0; k < 12; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.2f + (float)random.NextDouble() * 1.2f, 1f, stones[k % stones.Length]);
            }

            if (variant == 1) VolumeGroundArt.Ball(p, 22f, 9f, 2.6f, 2f, C(0.86f, 0.56f, 0.20f), false);   // lichen orange
            return p;
        }

        /// <summary>Lit de rivière à sec : vase grise craquelée en plaques bombées qui se relèvent aux bords.</summary>
        public static Color[,] Riverbed(int variant)
        {
            // Plaques irrégulières : cellules de Voronoï périodiques (un germe par case de 8 px, décalé au hasard).
            const int cell = 8, n = Size / cell;
            var seeds = new Vector2[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    seeds[i, j] = new Vector2(i * cell + 1.5f + Hash(i, j, 92 + variant) * 5f, j * cell + 1.5f + Hash(j, i, 93 + variant) * 5f);
                }
            }

            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float d1 = float.MaxValue, d2 = float.MaxValue;
                    Vector2 near = Vector2.zero;
                    int id = 0;
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < n; j++)
                        {
                            Vector2 s = seeds[i, j];
                            float dx = Mathf.Repeat(x + 0.5f - s.x + Size / 2f, Size) - Size / 2f;
                            float dy = Mathf.Repeat(y + 0.5f - s.y + Size / 2f, Size) - Size / 2f;
                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            if (d < d1) { d2 = d1; d1 = d; near = new Vector2(dx, dy); id = i * n + j; }
                            else if (d < d2) d2 = d;
                        }
                    }

                    float edge = d2 - d1;
                    Color mud = Color.Lerp(C(0.64f, 0.62f, 0.57f), C(0.72f, 0.70f, 0.65f), Hash(id, 0, 91 + variant));
                    Color c;
                    if (edge < 1.1f) c = C(0.34f, 0.32f, 0.30f);                              // fente
                    else if (edge < 2.4f) c = near.y > 0f ? Darker(mud, 1.1f) : Darker(mud, 0.86f); // bord relevé : éclairé en haut, ombré en bas
                    else c = Hash(x, y, 90 + variant) < 0.07f ? Darker(mud, 0.93f) : mud;
                    p[x, y] = c;
                }
            }

            return p;
        }

        /// <summary>Piste de sable gris-brun à deux ornières tassées, cailloux ; 1 = trace de pneu marquée.</summary>
        public static Color[,] Track(int variant)
        {
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 81 + variant) + (Hash(x, y, 80 + variant) - 0.5f) * 0.4f;
                    Color c = n < -0.45f ? C(0.46f, 0.41f, 0.35f) : n > 0.45f ? C(0.60f, 0.55f, 0.47f) : C(0.53f, 0.48f, 0.41f);
                    int rut = (x + 32 - 6) % 16;
                    if (rut < 4) c = Darker(c, 0.88f);         // ornière tassée
                    else if (rut == 4) c = Darker(c, 1.1f);
                    if (variant == 1 && rut < 4 && y % 4 == 0) c = Darker(c, 0.8f);   // sculptures du pneu
                    p[x, y] = c;
                }
            }

            var random = new System.Random(420 + variant);
            for (int k = 0; k < 4; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.2f, 1f, C(0.70f, 0.66f, 0.58f));
            }

            return p;
        }

        // ---------- Décor ----------

        /// <summary>Touffe d'herbe sèche 32×32 : brins fins en éventail, dorés (0) ou gris-vert (1), ombre au pied.</summary>
        public static Color[,] Tuft(int variant)
        {
            var cv = new VolumeCanvas(Size, Size);
            Color blade = variant == 0 ? C(0.76f, 0.66f, 0.40f) : C(0.60f, 0.58f, 0.48f);
            for (int i = 0; i < 13; i++)
            {
                float a = Mathf.Lerp(-1.1f, 1.1f, i / 12f) + Mathf.Sin(i * 2.3f) * 0.12f;
                float len = 12f + (i * 5 % 7) * 1.6f;
                cv.Piece(Capsule(16f + a * 2f, 27f, 16f + Mathf.Sin(a) * len, 27f - Mathf.Cos(a) * len, 0.7f), i % 2 == 0 ? blade : Darker(blade, 0.82f), 0.8f,
                    (x, y, c) => y < 27f - Mathf.Cos(a) * len * 0.8f ? Darker(c, 1.15f) : c);
            }

            return VolumeLakeArt.Glaze(cv.Finish(C(0.22f, 0.16f, 0.08f), 0.4f), Ellipse(16f, 28f, 9f, 2f), C(0.20f, 0.16f, 0.10f, 0.3f));
        }

        /// <summary>Os blanchis sur le sable 32×32 : 0 crâne d'otarie (orbites, dents), 1 côtes et vertèbres éparses.</summary>
        public static Color[,] Bones(int variant)
        {
            var cv = new VolumeCanvas(Size, Size);
            Color dark = C(0.20f, 0.18f, 0.16f);
            if (variant == 0)
            {
                cv.Piece(Union(Ellipse(13f, 16f, 6.5f, 5f), Capsule(15f, 17f, 26f, 18f, 2.6f)), Bone, 3f, (x, y, c) => x > 24f && y > 19f && (int)x % 2 == 0 ? Darker(c, 0.85f) : c);
                cv.Piece(Ellipse(17f, 14.5f, 2f, 1.8f), dark, 1f);                    // orbite
                cv.Piece(Ellipse(25.5f, 17f, 1f, 0.8f), dark, 0.6f);                  // narine
                cv.Piece(Capsule(10f, 20f, 7f, 23f, 1f), Darker(Bone, 0.9f), 1f);     // mâchoire
            }
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    float bx = 7f + i * 5.5f;
                    cv.Piece(Capsule(bx, 10f, bx + 2.5f, 22f, 1.1f), Bone, 1.5f);      // côtes
                }

                cv.Piece(Union(Ellipse(9f, 25f, 2.2f, 1.6f), Ellipse(14f, 26f, 2.2f, 1.6f), Ellipse(19f, 25.5f, 2.2f, 1.6f)), Darker(Bone, 0.95f), 2f); // vertèbres
            }

            return VolumeLakeArt.Glaze(cv.Finish(C(0.36f, 0.30f, 0.24f), 0.4f), Ellipse(16f, 25f, 12f, 4f), C(0.40f, 0.36f, 0.30f, 0.35f));
        }
    }
}
