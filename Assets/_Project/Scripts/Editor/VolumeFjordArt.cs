using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les fjords de Norvège dans le style en volume (32 px par case). Tuiles de sol (32×32, y depuis le bas,
    /// périodiques) : eau profonde du fjord, eau froide peu profonde, rive de galets gris, toundra, gravier du chemin.
    /// Repères, arbres, rochers, bruyère et neige sont déjà en volume (<see cref="FjordLandmarkArt"/>, <see cref="FjordTerrainArt"/>).
    /// </summary>
    public static class VolumeFjordArt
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

        /// <summary>Eau profonde du fjord, image <paramref name="frame"/> (0 à 3) : la houle de l'île, bleu-vert très sombre.</summary>
        public static Color[,] Deep(int variant, int frame) => FjordArt.Deep(VolumeGroundArt.DeepWater(variant, frame));

        /// <summary>Eau froide peu profonde : le lagon de l'île, éteint et refroidi, galets devinés au fond.</summary>
        public static Color[,] Shallow(int variant)
        {
            Color[,] p = FjordArt.Shallow(VolumeGroundArt.Lagoon(variant));
            var random = new System.Random(300 + variant);
            for (int k = 0; k < 4; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 2f + (float)random.NextDouble(), 1.6f, C(0.30f, 0.38f, 0.40f), false);
            }

            return p;
        }

        /// <summary>
        /// Rive de galets gris : cailloux ronds bombés (éclairés en haut, ombre portée en bas), gravier entre eux ;
        /// 1 = algue brune échouée, 2 = coquille de moule.
        /// </summary>
        public static Color[,] Pebbles(int variant)
        {
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float h = Hash(x, y, 20 + variant);
                    p[x, y] = h < 0.2f ? C(0.42f, 0.42f, 0.42f) : h > 0.85f ? C(0.62f, 0.62f, 0.60f) : C(0.52f, 0.52f, 0.50f);
                }
            }

            var random = new System.Random(310);
            Color[] tones = { C(0.62f, 0.62f, 0.60f), C(0.56f, 0.54f, 0.52f), C(0.70f, 0.68f, 0.64f), C(0.48f, 0.50f, 0.52f) };
            for (int k = 0; k < 11; k++)
            {
                float r = 2f + (float)random.NextDouble() * 2.2f;
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), r, r * 0.75f, tones[k % tones.Length]);
            }

            if (variant == 1)
            {
                Color kelp = C(0.36f, 0.30f, 0.14f);
                for (int k = 0; k < 16; k++)
                {
                    int x = 6 + k, y = 14 + (int)(Mathf.Sin(k * 0.6f) * 2.5f);
                    p[x, y] = kelp;
                    p[x, y + 1] = Darker(kelp, 1.25f);
                }
            }
            else if (variant == 2)
            {
                VolumeGroundArt.Ball(p, 20f, 10f, 3f, 1.8f, C(0.16f, 0.18f, 0.30f));
                p[19, 10] = C(0.40f, 0.44f, 0.62f);
            }

            return p;
        }

        /// <summary>Toundra : l'herbe de l'île en vert mousse éteint, lichen pâle et baies de camarine.</summary>
        public static Color[,] Tundra(int variant)
        {
            Color[,] p = FjordArt.Tundra(VolumeGroundArt.Grass(0));
            foreach ((int x, int y) in new[] { (7, 6), (24, 18), (13, 26) })
            {
                VolumeGroundArt.Ball(p, Wrap(x + variant * 9), y, 2.4f, 1.8f, C(0.74f, 0.76f, 0.62f));   // lichen
            }

            foreach ((int x, int y) in new[] { (19, 9), (4, 21), (28, 28) })
            {
                p[Wrap(x + variant * 5), y] = C(0.14f, 0.12f, 0.20f);   // camarine noire
                p[Wrap(x + variant * 5 + 1), y] = C(0.36f, 0.34f, 0.46f);
            }

            return p;
        }

        /// <summary>Gravier du chemin du village : fond gris-brun, petits cailloux en relief clairs et sombres ; 1 = flaque.</summary>
        public static Color[,] Path(int variant)
        {
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 95 + variant) + (Hash(x, y, 90 + variant) - 0.5f) * 0.5f;
                    p[x, y] = n < -0.45f ? C(0.44f, 0.42f, 0.39f) : n > 0.45f ? C(0.60f, 0.58f, 0.54f) : C(0.53f, 0.51f, 0.47f);
                }
            }

            var random = new System.Random(320 + variant);
            for (int k = 0; k < 9; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.2f + (float)random.NextDouble() * 0.8f, 1f,
                    k % 3 == 0 ? C(0.36f, 0.35f, 0.33f) : C(0.74f, 0.74f, 0.72f));
            }

            if (variant == 1)
            {
                for (int x = 0; x < Size; x++)
                {
                    for (int y = 0; y < Size; y++)
                    {
                        float dx = (x + 0.5f - 18f) / 7f, dy = (y + 0.5f - 13f) / 3.5f;
                        float d = dx * dx + dy * dy;
                        if (d <= 1f) p[x, y] = d > 0.7f ? C(0.40f, 0.44f, 0.46f) : dy > 0.3f && dx < 0f ? C(0.66f, 0.72f, 0.76f) : C(0.48f, 0.54f, 0.58f);
                    }
                }
            }

            return p;
        }
    }
}
