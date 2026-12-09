using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'atoll des Maldives dans le style en volume (32 px par case). Tuiles de sol (32×32, y depuis le bas,
    /// périodiques) : océan, lagon turquoise, sable de corail, végétation, chemin de sable corallien. Objets (y depuis le
    /// haut) : hibiscus et ipomée, torche de bambou. Coraux, laisse de mer, passerelle et tortue viennent du récif
    /// (<see cref="VolumeReefArt"/>, <see cref="VolumeReefLifeArt"/>).
    /// </summary>
    public static class VolumeAtollArt
    {
        public const int Size = 32;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }

        // ---------- Sols et eau ----------

        /// <summary>Océan autour de l'atoll, image <paramref name="frame"/> (0 à 3) : la houle de l'île, bleu intense.</summary>
        public static Color[,] Ocean(int variant, int frame) => AtollArt.Ocean(VolumeGroundArt.DeepWater(variant, frame));

        /// <summary>Lagon turquoise très clair, réseau de reflets.</summary>
        public static Color[,] Lagoon(int variant) => AtollArt.Lagoon(VolumeGroundArt.Lagoon(variant));

        /// <summary>Sable de corail presque blanc ; 1 = coquillage, 2 = étoile de mer.</summary>
        public static Color[,] Sand(int variant) => AtollArt.Sand(VolumeGroundArt.Sand(variant));

        /// <summary>Végétation basse, vert vif.</summary>
        public static Color[,] Green(int variant) => AtollArt.Green(VolumeGroundArt.Grass(0));

        /// <summary>Sable corallien tassé du chemin : crème, plaques douces, éclats de corail rose et petits coquillages en relief.</summary>
        public static Color[,] Path(int variant)
        {
            Color cream = C(0.94f, 0.91f, 0.82f), shade = C(0.86f, 0.82f, 0.72f), light = C(0.98f, 0.96f, 0.90f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 91 + variant) + (Hash(x, y, 90 + variant) - 0.5f) * 0.4f;
                    p[x, y] = n < -0.45f ? shade : n > 0.5f ? light : cream;
                }
            }

            var random = new System.Random(600 + variant);
            for (int k = 0; k < 5; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.3f, 1f, k % 2 == 0 ? C(0.96f, 0.76f, 0.74f) : C(1f, 1f, 0.97f));
            }

            if (variant == 1)
            {
                VolumeGroundArt.Ball(p, 20f, 12f, 2.6f, 2f, C(0.98f, 0.84f, 0.80f));
                p[20, 12] = C(0.88f, 0.62f, 0.60f);
            }

            return p;
        }

        // ---------- Décor ----------

        /// <summary>Fleurs 32×32 : 0 hibiscus rouges sur leurs feuilles, 1 ipomée rose rampante.</summary>
        public static Color[,] Flowers(int variant)
        {
            var cv = new VolumeCanvas(Size, Size);
            Color leaf = C(0.20f, 0.48f, 0.20f);
            if (variant == 0)
            {
                cv.Piece(Union(Ellipse(10f, 20f, 6f, 4f), Ellipse(22f, 17f, 6f, 4f), Ellipse(16f, 25f, 7f, 3.5f)), leaf, 3f,
                    (x, y, c) => ((int)x + (int)y * 2) % 7 == 0 ? Darker(c, 0.8f) : c);
                foreach ((float cx, float cy) in new[] { (11f, 16f), (22f, 12f) })
                {
                    var petals = new System.Func<float, float, bool>[5];
                    for (int k = 0; k < 5; k++)
                    {
                        float a = k * Mathf.PI * 2f / 5f - Mathf.PI / 2f;
                        petals[k] = Ellipse(cx + Mathf.Cos(a) * 2.6f, cy + Mathf.Sin(a) * 2.4f, 2.4f, 2.2f);
                    }

                    cv.Piece(Union(petals), C(0.90f, 0.16f, 0.18f), 2f, (x, y, c) => Mathf.Abs(x - cx) + Mathf.Abs(y - cy) < 1.6f ? Darker(c, 0.7f) : c);
                    cv.Piece(Capsule(cx, cy, cx + 3f, cy - 3f, 0.6f), C(1f, 0.86f, 0.30f), 0.8f);   // pistil
                }
            }
            else
            {
                cv.Piece((x, y) => Mathf.Abs(y - (18f + Mathf.Sin(x * 0.35f) * 3f)) < 1f && x > 2f && x < 30f, leaf, 1f);
                foreach ((float lx, float ly) in new[] { (6f, 14f), (14f, 21f), (22f, 15f), (27f, 20f) })
                {
                    cv.Piece(Ellipse(lx, ly, 2.6f, 2f), Darker(leaf, 1.15f), 1.5f);
                }

                foreach ((float cx, float cy) in new[] { (8f, 21f), (18f, 13f), (25f, 23f) })
                {
                    cv.Piece(Ellipse(cx, cy, 3f, 2.6f), C(0.88f, 0.46f, 0.76f), 2f, (x, y, c) => Mathf.Abs(x - cx) < 1f && Mathf.Abs(y - cy) < 1f ? C(0.98f, 0.86f, 0.96f) : c);
                }
            }

            return cv.Finish(C(0.06f, 0.16f, 0.06f), 0.45f);
        }

        public const int TorchWidth = 16;
        public const int TorchHeight = 32;
        public static readonly Vector2 TorchPivot = new Vector2(0.5f, 2f / TorchHeight);

        /// <summary>
        /// Torche de bambou (dessinée sur 16×32, rendue à <paramref name="scale"/> fois) : tige à nœuds, coupelle de fibres,
        /// flamme orange (son nom contient « Lampadaire » : elle s'allume la nuit).
        /// </summary>
        public static Color[,] Torch(int scale = 2)
        {
            var cv = new VolumeCanvas(TorchWidth, TorchHeight, scale);
            Color bamboo = C(0.78f, 0.68f, 0.40f), node = C(0.54f, 0.44f, 0.24f);
            cv.Piece(Box(6.6f, 9f, 9.4f, 30f), bamboo, 1.2f, (x, y, c) => (int)y % 6 == 0 ? node : c);
            cv.Piece(Union(Ellipse(8f, 9.5f, 3.2f, 1.6f), Box(5f, 8.5f, 11f, 11f)), C(0.40f, 0.30f, 0.18f), 1.2f, (x, y, c) => ((int)x + (int)y) % 2 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Ellipse(8f, 6.5f, 2.6f, 2.6f), Capsule(8f, 6f, 7.4f, 1.5f, 0.9f)), C(1f, 0.56f, 0.16f), 1.5f,
                (x, y, c) => Mathf.Abs(x - 8f) < 1.2f && y > 4f ? C(1f, 0.86f, 0.36f) : c);
            Color[,] p = cv.Finish(C(0.20f, 0.14f, 0.08f), 0.4f);
            return VolumeLakeArt.Glaze(p, (x, y) => Ellipse(8f, 30.5f, 4f, 1.2f)(x / scale, y / scale), C(0.30f, 0.26f, 0.18f, 0.3f));
        }
    }
}
