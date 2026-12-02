using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Légende de la banquise : le Dunkleosteus des glaces, poisson cuirassé du Dévonien prisonnier de la banquise depuis
    /// des centaines de millions d'années et réveillé quand la glace a craqué. De profil, tête à droite, 256×144, y depuis
    /// le haut. Énorme tête blindée de plaques d'os sombres aux sutures qui luisent d'un bleu glacé, mâchoire en cisailles
    /// d'os (pas de dents : des lames), gros œil cerclé d'os qui luit ; corps de requin qui s'effile vers une queue au lobe
    /// du haut allongé ; croûte de glace et givre sur la cuirasse, glaçons qui pendent de la mâchoire. Sombre et détaillé.
    /// </summary>
    public static class DunkleosteusArt
    {
        public const int Width = 256;
        public const int Height = 144;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Bone = C(0.22f, 0.24f, 0.28f);
        private static readonly Color BoneLight = C(0.38f, 0.42f, 0.48f);
        private static readonly Color Skin = C(0.08f, 0.14f, 0.24f);
        private static readonly Color Belly = C(0.52f, 0.66f, 0.78f);
        private static readonly Color Ice = C(0.66f, 0.84f, 0.96f);
        private static readonly Color Frost = C(0.90f, 0.96f, 1f);
        private static readonly Color Glow = C(0.46f, 0.88f, 1f);

        private static float Hash(int x, int y, int seed)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2246822519);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        /// <summary>Ligne du dos (y depuis le haut) : fine à la queue, montée régulière, dôme de la tête qui retombe sur le museau.</summary>
        private static float Top(float x)
        {
            float body = Mathf.Lerp(68f, 42f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(x / 160f)));
            if (x < 160f) return body;
            float u = (x - 160f) / 86f;   // 0 à la nuque, 1 au bout du museau
            return 42f - Mathf.Sin(u * Mathf.PI * 0.7f) * 7f + Mathf.Pow(u, 3f) * 46f;
        }

        /// <summary>Ligne du ventre (y depuis le haut) : fine à la queue, ventre lourd, gorge qui remonte vers la mâchoire.</summary>
        private static float Bottom(float x)
        {
            float body = Mathf.Lerp(78f, 106f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(x / 150f)));
            if (x < 170f) return body;
            float u = (x - 170f) / 76f;
            return 106f - Mathf.Pow(u, 1.6f) * 14f;
        }

        /// <summary>Lèvre de la lame du haut et de celle du bas (y depuis le haut), de la commissure (x 192) au museau.</summary>
        private static float UpperLip(float x) => 84f + Mathf.Sin(Mathf.Clamp01((x - 192f) / 54f) * Mathf.PI) * 2f;

        private static float LowerLip(float x) => 88f + Mathf.Clamp01((x - 192f) / 54f) * 6f;

        private static readonly Color Fin = C(0.12f, 0.22f, 0.34f, 0.92f);
        private static readonly Color Plate = C(0.30f, 0.44f, 0.58f);
        private static readonly Color PlateLight = C(0.50f, 0.66f, 0.80f);
        private static readonly Color Deep = C(0.06f, 0.12f, 0.22f);

        /// <summary>Nageoire organique : membrane bleu nuit translucide tendue entre des rayons clairs.</summary>
        private static void FinShape(VolumeCanvas cv, Vector2 root0, Vector2 root1, Vector2 tip, float bulge)
        {
            cv.Piece((x, y) =>
            {
                var p = new Vector2(x, y);
                float d0 = Cross(root1 - root0, p - root0), d1 = Cross(tip - root1, p - root1), d2 = Cross(root0 - tip, p - tip);
                bool inside = (d0 >= 0 && d1 >= 0 && d2 >= 0) || (d0 <= 0 && d1 <= 0 && d2 <= 0);
                if (!inside) return false;
                // Bord de fuite légèrement creusé.
                Vector2 mid = (root1 + tip) * 0.5f + (root0 - (root1 + tip) * 0.5f) * 0.12f;
                return Cross(tip - root1, p - root1) * Cross(tip - root1, root0 - root1) >= 0f || (p - mid).sqrMagnitude > 4f;
            }, Fin, bulge, (x, y, c) =>
            {
                Vector2 p = new Vector2(x, y) - root0;
                Vector2 spread = tip - root0;
                float angle = Mathf.Atan2(p.y, p.x) - Mathf.Atan2(spread.y, spread.x);
                return Mathf.Repeat(angle * 22f, 1f) < 0.22f ? C(0.36f, 0.54f, 0.70f) : c;   // rayons
            });
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        public static Color[,] Draw()
        {
            var cv = new VolumeCanvas(Width, Height);

            // Queue : lobe du haut long et effilé (le corps y monte), lobe du bas court ; nageoires du corps.
            FinShape(cv, new Vector2(30f, 64f), new Vector2(22f, 70f), new Vector2(2f, 26f), 4f);
            FinShape(cv, new Vector2(28f, 72f), new Vector2(20f, 74f), new Vector2(10f, 102f), 3f);
            FinShape(cv, new Vector2(98f, 52f), new Vector2(136f, 46f), new Vector2(112f, 18f), 4f);    // dorsale
            FinShape(cv, new Vector2(70f, 96f), new Vector2(92f, 100f), new Vector2(66f, 116f), 3f);    // anale
            FinShape(cv, new Vector2(150f, 100f), new Vector2(176f, 100f), new Vector2(150f, 130f), 4f); // pectorale

            // Le corps : bleu nuit sur le dos, bleu glacier sur les flancs, ventre pâle ; givre en plaques sur le dos.
            cv.Piece((x, y) => x >= 22f && x < 196f && y > Top(x) && y < Bottom(x), Skin, 18f, (x, y, c) =>
            {
                float t = (y - Top(x)) / (Bottom(x) - Top(x));
                Color col = Color.Lerp(Deep, C(0.20f, 0.36f, 0.50f), Mathf.Clamp01(t * 1.6f));
                col = Color.Lerp(col, Belly, Mathf.Clamp01((t - 0.6f) * 2.5f));
                if (Mathf.PerlinNoise(x * 0.09f, y * 0.12f) > 0.66f) col = Darker(col, 0.82f);                       // marbrures
                if (t < 0.3f && Mathf.PerlinNoise(x * 0.07f + 4f, y * 0.18f) > 0.6f) col = Color.Lerp(col, Frost, 0.5f); // givre
                if (Mathf.Abs(t - 0.48f) < 0.015f) col = Darker(col, 0.8f);                                             // ligne latérale
                return col;
            });

            // La tête cuirassée : grandes plaques d'os bombées, bord rugueux et piqué, jointures creusées en courbe.
            cv.Piece((x, y) => x >= 150f + Mathf.Pow(Mathf.Abs(y - 66f) / 26f, 2f) * 16f && x < 247f && y > Top(x) && y < UpperLip(Mathf.Max(x, 192f)) + (x < 192f ? (192f - x) * 0.5f : 0f),
                Plate, 20f, (x, y, c) =>
                {
                    // Jointures : deux courbes douces qui découpent la cuirasse en plaques (nuque, joue, museau).
                    float seam1 = x - (178f + Mathf.Sin(y * 0.11f) * 4f + (y - 60f) * 0.2f);
                    float seam2 = x - (210f + Mathf.Sin(y * 0.15f + 1f) * 3f - (y - 66f) * 0.3f);
                    if (Mathf.Abs(seam1) < 1.1f || Mathf.Abs(seam2) < 1.1f) return Deep;
                    if (Mathf.Abs(seam1) < 2.2f || Mathf.Abs(seam2) < 2.2f) return Darker(c, 0.75f);
                    float n = Mathf.PerlinNoise(x * 0.14f, y * 0.14f);
                    Color col = n > 0.58f ? PlateLight : n < 0.32f ? Darker(c, 0.85f) : c;
                    if (Hash(x, y, 6) > 0.94f) col = Darker(col, 0.7f);                                  // piqûres de l'os
                    if (y < Top(x) + 5f + Mathf.Sin(x * 0.45f) * 1.5f) col = Color.Lerp(col, Frost, 0.7f); // croûte de givre
                    return col;
                });

            // Plaques de glace collées au corps et à la cuirasse : éclats taillés en facettes, plus nombreux sur le dos.
            var plates = new (float x, float t, float w, float h, float tilt)[]
            {
                (50f, 0.10f, 13f, 6f, 0.15f), (76f, 0.06f, 16f, 7f, -0.1f), (102f, 0.12f, 14f, 6f, 0.2f), (128f, 0.07f, 17f, 7f, -0.15f),
                (150f, 0.10f, 14f, 6f, 0.1f), (64f, 0.40f, 11f, 5f, -0.25f), (112f, 0.38f, 14f, 6f, 0.15f), (142f, 0.50f, 12f, 5f, -0.1f),
                (88f, 0.62f, 10f, 4f, 0.2f), (172f, 0.16f, 16f, 7f, -0.2f), (198f, 0.08f, 16f, 6f, 0.15f), (186f, 0.42f, 13f, 6f, -0.2f),
                (216f, 0.30f, 10f, 5f, 0.3f), (162f, 0.64f, 12f, 5f, 0.1f), (34f, 0.30f, 10f, 4f, -0.15f),
            };
            for (int i = 0; i < plates.Length; i++)
            {
                (float px, float t, float w, float h, float tilt) = plates[i];
                float py = Mathf.Lerp(Top(px), Mathf.Min(Bottom(px), px > 188f ? UpperLip(px) : Bottom(px)), t);
                int seed = i;
                cv.Piece((x, y) =>
                {
                    float dx = x - px, dy = y - py;
                    float u = dx * Mathf.Cos(tilt) + dy * Mathf.Sin(tilt), v = -dx * Mathf.Sin(tilt) + dy * Mathf.Cos(tilt);
                    // Plaque taillée : un hexagone aplati, coins coupés net, un coin cassé selon la plaque.
                    if (Mathf.Abs(v) > h || Mathf.Abs(u) > w) return false;
                    if (Mathf.Abs(u) / w + Mathf.Abs(v) / h * 0.55f > 1f) return false;
                    return !(seed % 3 == 0 && u > w * 0.4f && v < -h * 0.2f);
                }, Ice, 4f, (x, y, c) =>
                {
                    float dx = x - px, dy = y - py;
                    float u = dx * Mathf.Cos(tilt) + dy * Mathf.Sin(tilt), v = -dx * Mathf.Sin(tilt) + dy * Mathf.Cos(tilt);
                    if (Mathf.Abs(v + h * 0.15f) < 0.6f) return C(0.92f, 0.98f, 1f, 0.95f);            // arête
                    Color col = v < -h * 0.15f ? C(0.70f, 0.88f, 0.98f, 0.88f) : C(0.42f, 0.66f, 0.86f, 0.85f);   // dessus éclairé, tranche bleue
                    return Mathf.Abs(u - v * 1.5f - seed) % 9f < 0.8f ? C(0.88f, 0.96f, 1f, 0.9f) : col;          // reflets en biais
                }, 0.7f);
            }

            // La bouche entrouverte, puis les lames de la mâchoire, courbes, chacune terminée par un croc.
            cv.Piece((x, y) => x > 194f && x < 242f && y >= UpperLip(x) && y <= LowerLip(x), C(0.02f, 0.03f, 0.06f), 2f);
            cv.Piece((x, y) =>
            {
                if (x < 188f || x > 247f) return false;
                bool blade = y > UpperLip(x) - 4f && y < UpperLip(x) + 1f;
                bool fang = x > 236f && y >= UpperLip(x) && y < UpperLip(x) + 9f - (x - 236f) * 0.8f - Mathf.Abs(x - 241f) * 0.6f;
                return blade || fang;
            }, PlateLight, 6f, (x, y, c) => x > 236f ? Color.Lerp(c, Frost, 0.6f) : c);
            cv.Piece((x, y) =>
            {
                if (x < 184f || x > 244f) return false;
                float lip = LowerLip(x);
                bool jaw = y > lip && y < lip + 7f - Mathf.Clamp01((x - 230f) / 14f) * 3f;
                bool fang = x > 230f && x < 240f && y <= lip && y > lip - 7f + Mathf.Abs(x - 235f) * 1.2f;
                return jaw || fang;
            }, Plate, 8f, (x, y, c) => x > 228f && y < LowerLip(x) + 2f ? Color.Lerp(c, Frost, 0.6f) : Mathf.PerlinNoise(x * 0.2f, y * 0.2f) > 0.6f ? PlateLight : c);

            // Glaçons qui pendent sous la mâchoire, de longueurs inégales.
            for (int i = 0; i < 5; i++)
            {
                float ix = 192f + i * 10f;
                float top = LowerLip(ix) + 6f;
                cv.Piece(Capsule(ix, top, ix + 0.6f, top + 5f + (i * 7) % 6, 1.2f), Ice, 1f);
            }

            // L'œil, haut et en avant, dans une orbite d'os ; c'est la seule chose qui luit.
            float ex = 224f, ey = Top(224f) + 12f;
            cv.Piece(Ellipse(ex, ey, 8.5f, 7.5f), Darker(Plate, 0.7f), 6f);
            cv.Piece(Ellipse(ex, ey, 5f, 4.5f), C(0.02f, 0.05f, 0.08f), 2f);
            cv.Piece(Ellipse(ex + 1f, ey, 2.8f, 2.5f), Glow, 2f);
            cv.Dot((int)ex + 2, (int)ey - 1, C(1f, 1f, 1f));

            Color[,] p = cv.Finish(C(0.01f, 0.03f, 0.06f), 0.6f);

            // Halo glacé autour de l'œil (y depuis le bas).
            int eyeY = Height - 1 - Mathf.RoundToInt(ey);
            for (int x = (int)ex - 14; x <= ex + 14; x++)
            {
                for (int y = eyeY - 12; y <= eyeY + 12; y++)
                {
                    if (x < 0 || y < 0 || x >= Width || y >= Height || p[x, y].a > 0f) continue;
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(ex, eyeY));
                    if (d < 13f) p[x, y] = C(Glow.r, Glow.g, Glow.b, Mathf.Round((1f - d / 13f) * 3f) / 3f * 0.35f);
                }
            }

            return p;
        }
    }

    /// <summary>
    /// Artefact du Dunkleosteus des glaces : le Cristal du dégel, une gerbe de cristaux de glace bleutés où dort une lame de
    /// mâchoire fossile, avec un cœur qui luit (48×64, comme les autres artefacts), en 4 fragments taillés en pointe.
    /// </summary>
    public static class IceCrystalArt
    {
        public const int Width = LegendArt.IdolWidth;
        public const int Height = LegendArt.IdolHeight;
        public const int Fragments = 4;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly (Vector2 Base, Vector2 Tip, float Width)[] Shards =
        {
            (new Vector2(24f, 58f), new Vector2(24f, 6f), 9f),
            (new Vector2(20f, 58f), new Vector2(8f, 22f), 6f),
            (new Vector2(28f, 58f), new Vector2(41f, 18f), 6.5f),
            (new Vector2(24f, 60f), new Vector2(32f, 34f), 5f),
        };

        public static Color[,] Crystal()
        {
            var cv = new VolumeCanvas(Width, Height);
            cv.Piece(Ellipse(24f, 60f, 16f, 4f), C(0.30f, 0.40f, 0.52f), 2f);   // socle de glace
            for (int i = Shards.Length - 1; i >= 0; i--)
            {
                (Vector2 b, Vector2 t, float w) = Shards[i];
                Vector2 axis = (t - b).normalized, n = new Vector2(-axis.y, axis.x);
                float len = Vector2.Distance(b, t);
                cv.Piece((x, y) =>
                {
                    var q = new Vector2(x, y) - b;
                    float along = Vector2.Dot(q, axis) / len, side = Vector2.Dot(q, n);
                    if (along < 0f || along > 1f) return false;
                    float half = along < 0.75f ? w : w * (1f - (along - 0.75f) / 0.25f);   // pointe taillée
                    return Mathf.Abs(side) < half;
                }, i == 0 ? C(0.60f, 0.82f, 0.96f) : C(0.54f, 0.76f, 0.92f), 5f, (x, y, c) =>
                {
                    var q = new Vector2(x, y) - b;
                    float side = Vector2.Dot(q, n);
                    Color col = side > 0f ? Color.Lerp(c, C(0.88f, 0.96f, 1f), 0.35f) : c;   // facette éclairée
                    if (Mathf.Abs(side) < 0.6f) col = C(0.92f, 0.98f, 1f);                  // arête
                    return col;
                });
            }

            // La lame de mâchoire fossile prise dans le grand cristal, et le cœur qui luit.
            cv.Piece((x, y) => x > 18f && x < 30f && y > 30f && y < 44f && y > 30f + (x - 18f) * 0.6f, C(0.30f, 0.28f, 0.26f), 2f,
                (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 0.7f) : c);
            Color[,] p = cv.Finish(C(0.10f, 0.20f, 0.32f), 0.6f);
            int cy = Height - 1 - 24;
            for (int x = 14; x <= 34; x++)
            {
                for (int y = cy - 10; y <= cy + 10; y++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(24f, cy));
                    if (d < 3f && p[x, y].a > 0f) p[x, y] = C(0.80f, 1f, 1f);
                    else if (d < 10f && p[x, y].a == 0f) p[x, y] = C(0.46f, 0.88f, 1f, Mathf.Round((1f - d / 10f) * 3f) / 3f * 0.4f);
                }
            }

            return p;
        }

        /// <summary>Numéro du fragment d'un pixel (y depuis le bas) : chaque cristal est un fragment (le plus proche de son axe).</summary>
        public static int PieceOf(int x, int y)
        {
            var p = new Vector2(x + 0.5f, Height - 1 - y + 0.5f);
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < Shards.Length; i++)
            {
                (Vector2 b, Vector2 t, _) = Shards[i];
                Vector2 ab = t - b;
                float k = Mathf.Clamp01(Vector2.Dot(p - b, ab) / ab.sqrMagnitude);
                float d = (b + ab * k - p).sqrMagnitude;
                if (d < bestDistance) { bestDistance = d; best = i; }
            }

            return best;
        }

        public static Color[,] Piece(int piece) => LegendArt.Cut(Crystal(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Crystal());
    }
}
