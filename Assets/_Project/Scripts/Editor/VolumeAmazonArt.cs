using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le fleuve Amazone dans le style en volume (32 px par case). Tuiles de sol (32×32, y depuis le bas, périodiques) :
    /// eau limoneuse qui coule, hauts-fonds, vase, sol de jungle (héliconias, orchidées), terre rouge, sable pâle du banc.
    /// Objets (y depuis le haut) : nénuphar géant, fougère. Les arbres et plantes de <see cref="AmazonTerrainArt"/> sont
    /// rendus à 32 px par leur paramètre d'échelle.
    /// </summary>
    public static class VolumeAmazonArt
    {
        public const int Size = 32;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static Color Shade(Color c, float k) => new Color(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k), c.a);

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

        // ---------- Eau ----------

        /// <summary>
        /// Eau du fleuve, image <paramref name="frame"/> (0 à 3) : limon brun-vert, veines du courant qui filent vers la
        /// droite (8 px par image), remous plus sombres, débris de feuille, éclat de lumière.
        /// </summary>
        public static Color[,] Water(int variant, int frame)
        {
            Color deep = C(0.36f, 0.32f, 0.18f), mid = C(0.42f, 0.37f, 0.21f), light = C(0.50f, 0.44f, 0.26f);
            Color vein = C(0.60f, 0.54f, 0.34f), eddy = C(0.31f, 0.27f, 0.15f), sparkle = C(0.92f, 0.88f, 0.70f);
            var p = new Color[Size, Size];
            float a = Mathf.PI * 2f / Size;
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x - frame * 8, y, 13 + variant * 2);
                    Color c = n < -0.45f ? deep : n > 0.5f ? light : mid;
                    // Veines du courant : lignes fines et longues, légèrement ondulées, qui glissent avec l'eau.
                    float line = Mathf.Repeat(y + Mathf.Sin((x - frame * 8) * a + variant) * 1.5f, 8f);
                    if (line < 0.9f && Mathf.Repeat(x - frame * 8 + y * 5 + variant * 9, 32f) < 13f) c = vein;
                    else if (line < 1.8f && line >= 0.9f && Mathf.Repeat(x - frame * 8 + y * 5 + variant * 9, 32f) < 13f) c = Color.Lerp(c, eddy, 0.5f);
                    p[x, y] = c;
                }
            }

            // Débris : une feuille morte qui dérive avec le courant.
            int lx = Wrap(7 + variant * 13 + frame * 8), ly = (11 + variant * 9) % Size;
            VolumeGroundArt.Ball(p, lx, ly, 2f, 1.2f, C(0.52f, 0.36f, 0.16f), false);
            p[Wrap(lx - 2), ly] = C(0.40f, 0.28f, 0.12f);
            if (frame % 2 == 1)
            {
                int sx = Wrap(22 + variant * 5 + frame * 8), sy = (25 + variant * 3) % Size;
                p[sx, sy] = sparkle;
                p[Wrap(sx + 1), sy] = vein;
            }

            return p;
        }

        /// <summary>Hauts-fonds : eau plus claire et plus jaune, fond de sable deviné, veines de courant.</summary>
        public static Color[,] Shallow(int variant)
        {
            Color water = C(0.56f, 0.50f, 0.30f), sand = C(0.64f, 0.58f, 0.38f), vein = C(0.70f, 0.64f, 0.44f), dark = C(0.48f, 0.42f, 0.24f);
            var p = new Color[Size, Size];
            float a = Mathf.PI * 2f / Size;
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 19 + variant * 3);
                    Color c = n > 0.4f ? sand : n < -0.5f ? dark : water;
                    float ripple = Mathf.Repeat(y * 2 + x + Mathf.Sin(x * a) * 2f + variant * 5, 12f);
                    if (ripple < 1f) c = Color.Lerp(c, vein, 0.6f);
                    p[x, y] = c;
                }
            }

            return p;
        }

        // ---------- Sols ----------

        /// <summary>Vase des rives : brun sombre et luisant, flaques, traces de pas d'oiseau, brindilles ; 1 = coquille d'escargot.</summary>
        public static Color[,] Mud(int variant)
        {
            Color mud = C(0.36f, 0.26f, 0.16f), dark = C(0.28f, 0.20f, 0.12f), wet = C(0.44f, 0.34f, 0.22f), gloss = C(0.62f, 0.54f, 0.40f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 29 + variant) + (Hash(x, y, 3 + variant) - 0.5f) * 0.4f;
                    Color c = n < -0.4f ? dark : n > 0.45f ? wet : mud;
                    if (n > 0.62f && Hash(x / 2, y, 8) < 0.25f) c = gloss; // reflets mouillés
                    p[x, y] = c;
                }
            }

            // Empreintes d'oiseau en patte de trois doigts.
            foreach ((int fx, int fy) in new[] { (8, 9), (13, 15), (18, 21) })
            {
                int bx = Wrap(fx + variant * 7), by = Wrap(fy + variant * 4);
                p[bx, by] = dark;
                p[Wrap(bx - 1), Wrap(by + 1)] = dark;
                p[bx, Wrap(by + 2)] = dark;
                p[Wrap(bx + 1), Wrap(by + 1)] = dark;
            }

            if (variant == 1)
            {
                VolumeGroundArt.Ball(p, 22f, 8f, 3f, 2.6f, C(0.82f, 0.72f, 0.56f));
                p[22, 8] = C(0.56f, 0.40f, 0.26f);
                p[23, 9] = C(0.56f, 0.40f, 0.26f);
            }

            return p;
        }

        /// <summary>Sol de la jungle : l'herbe en volume, plus sombre et plus humide ; 1 = héliconias, 2 = orchidées roses.</summary>
        public static Color[,] Jungle(int variant)
        {
            Color[,] p = AmazonArt.Jungle(VolumeGroundArt.Grass(0));
            // Feuilles mortes éparses.
            foreach ((int x, int y) in new[] { (5, 18), (26, 9), (15, 4) })
            {
                VolumeGroundArt.Ball(p, x, y, 2f, 1.2f, C(0.46f, 0.36f, 0.16f));
            }

            if (variant == 1)
            {
                foreach ((int hx, int hy) in new[] { (9, 10), (23, 22) })
                {
                    for (int k = 0; k < 4; k++)
                    {
                        float bx = hx + (k % 2 == 0 ? 1f : -1f);
                        VolumeGroundArt.Ball(p, bx, hy + k * 2.4f, 1.6f, 1.2f, C(0.92f, 0.20f, 0.16f));
                        p[Wrap((int)bx + (k % 2 == 0 ? 1 : -1)), Wrap(hy + (int)(k * 2.4f))] = C(0.98f, 0.84f, 0.24f);
                    }
                }
            }
            else if (variant == 2)
            {
                foreach ((int x, int y) in new[] { (8, 22), (24, 11) })
                {
                    VolumeGroundArt.Flower(p, x, y, C(0.94f, 0.52f, 0.82f), C(0.98f, 0.92f, 0.60f));
                }
            }

            return p;
        }

        /// <summary>Terre rouge (latérite) du chemin : plaques, cailloux clairs, fissures sèches ; 1 = racine qui affleure.</summary>
        public static Color[,] Dirt(int variant)
        {
            Color laterite = C(0.68f, 0.34f, 0.20f), dark = C(0.56f, 0.26f, 0.15f), light = C(0.78f, 0.45f, 0.27f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float n = VolumeGroundArt.Patches(x, y, 37 + variant) + (Hash(x, y, 31 + variant) - 0.5f) * 0.45f;
                    p[x, y] = n < -0.45f ? dark : n > 0.45f ? light : laterite;
                }
            }

            var random = new System.Random(800 + variant);
            for (int k = 0; k < 6; k++)
            {
                VolumeGroundArt.Ball(p, random.Next(Size), random.Next(Size), 1.3f + (float)random.NextDouble(), 1.1f, C(0.86f, 0.62f, 0.44f));
            }

            // Fissure sèche.
            int cx = 6 + variant * 9, cy = 20 - variant * 6;
            for (int k = 0; k < 9; k++) p[Wrap(cx + k), Wrap(cy + (int)(Mathf.Sin(k * 0.9f) * 1.5f))] = Shade(dark, 0.85f);
            if (variant == 1)
            {
                for (int x = 0; x < Size; x++)
                {
                    int y = 8 + (int)(Mathf.Sin(x * 0.25f) * 2f);
                    p[x, y] = C(0.48f, 0.34f, 0.22f);
                    p[x, y + 1] = C(0.62f, 0.48f, 0.34f);
                    p[x, y - 1] = Shade(dark, 0.8f);
                }
            }

            return p;
        }

        /// <summary>Sable pâle du banc : rides laissées par le courant, grains, brindille.</summary>
        public static Color[,] Beach(int variant)
        {
            Color pale = C(0.90f, 0.82f, 0.62f), shade = C(0.80f, 0.70f, 0.50f), light = C(0.96f, 0.90f, 0.74f);
            var p = new Color[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    float ripple = Mathf.Repeat(y * 2 + Mathf.Sin((x + variant * 8) * Mathf.PI * 2f / Size) * 3f, 12f);
                    Color c = ripple < 1.5f ? shade : ripple < 3f ? light : pale;
                    float h = Hash(x, y, 51 + variant);
                    if (h < 0.04f) c = shade;
                    else if (h > 0.96f) c = light;
                    p[x, y] = c;
                }
            }

            if (variant == 1)
            {
                for (int k = 0; k < 10; k++) p[10 + k, 14 + k / 3] = C(0.52f, 0.38f, 0.24f);
                p[14, 16] = C(0.52f, 0.38f, 0.24f);
            }

            return p;
        }

        // ---------- Plantes d'eau ----------

        /// <summary>
        /// Nénuphar géant 32×32 : grande feuille ronde au bord relevé rouge, nervures en étoile, eau dans le creux ;
        /// 0 = fleur blanche, 1 = fleur rose, 2 = deux feuilles.
        /// </summary>
        public static Color[,] GiantLily(int variant)
        {
            var cv = new VolumeCanvas(Size, Size);
            Color leaf = C(0.30f, 0.52f, 0.20f), rim = C(0.62f, 0.24f, 0.18f);
            void Pad(float cx, float cy, float r)
            {
                cv.Piece(Ellipse(cx, cy, r, r * 0.92f), rim, 2.5f);
                cv.Piece(Ellipse(cx, cy, r - 2.2f, (r - 2.2f) * 0.92f), leaf, 1f, (x, y, c) =>
                {
                    float angle = Mathf.Atan2(y - cy, x - cx) * Mathf.Rad2Deg;
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    if (d > 2f && Mathf.Abs(Mathf.DeltaAngle(angle, Mathf.Round(angle / 30f) * 30f)) < 3.5f) return Darker(c, 0.8f);
                    return Mathf.Abs(Mathf.Repeat(d, 5f)) < 0.7f ? Darker(c, 0.9f) : c;
                }, 0.9f, 0.6f);
            }

            if (variant == 2)
            {
                Pad(11f, 19f, 10f);
                Pad(24f, 9f, 7f);
            }
            else
            {
                Pad(15f, 16f, 14.5f);
                Color petal = variant == 0 ? C(0.98f, 0.97f, 0.92f) : C(0.94f, 0.56f, 0.70f);
                for (int i = 0; i < 10; i++)
                {
                    float an = i * Mathf.PI * 2f / 10f;
                    cv.Piece(Ellipse(21f + Mathf.Cos(an) * 3f, 10f + Mathf.Sin(an) * 2.6f, 2.2f, 1.8f), petal, 1.5f);
                }

                cv.Piece(Ellipse(21f, 10f, 1.8f, 1.6f), C(0.98f, 0.80f, 0.30f), 1.2f);
            }

            return cv.Finish(C(0.10f, 0.18f, 0.08f), 0.5f);
        }

        /// <summary>Fougère des rives 32×40 (pied à 2 px du bas) : frondes arquées à folioles en peigne.</summary>
        public static Color[,] Fern(int variant)
        {
            var cv = new VolumeCanvas(32, 40);
            Color frond = variant == 0 ? C(0.26f, 0.56f, 0.20f) : C(0.34f, 0.60f, 0.18f);
            int count = 6 + variant;
            for (int i = 0; i < count; i++)
            {
                float angle = Mathf.Lerp(0.35f, Mathf.PI - 0.35f, i / (float)(count - 1));
                float length = 18f + (i % 2) * 5f;
                Vector2 Point(float t) => new Vector2(16f + Mathf.Cos(angle) * length * t, 38f - Mathf.Sin(angle) * length * t + t * t * 8f * Mathf.Abs(Mathf.Cos(angle)));
                Color tone = i % 2 == 0 ? frond : Darker(frond, 0.88f);
                var parts = new System.Collections.Generic.List<System.Func<float, float, bool>>();
                for (int k = 0; k < 8; k++)
                {
                    Vector2 a = Point(k / 8f), b = Point((k + 1) / 8f);
                    parts.Add(Capsule(a.x, a.y, b.x, b.y, 0.6f));
                    if (k >= 1)
                    {
                        Vector2 dir = (b - a).normalized, side = new Vector2(-dir.y, dir.x);
                        float leaflet = Mathf.Lerp(3.4f, 1.2f, k / 8f);
                        parts.Add(Capsule(a.x, a.y, a.x + side.x * leaflet + dir.x, a.y + side.y * leaflet + dir.y, 0.8f));
                        parts.Add(Capsule(a.x, a.y, a.x - side.x * leaflet + dir.x, a.y - side.y * leaflet + dir.y, 0.8f));
                    }
                }

                cv.Piece(Union(parts.ToArray()), tone, 1f);
            }

            return VolumeLakeArt.Glaze(cv.Finish(C(0.06f, 0.16f, 0.06f), 0.45f), Ellipse(16f, 38f, 9f, 2.2f), C(0.02f, 0.08f, 0.03f, 0.35f));
        }
    }
}
