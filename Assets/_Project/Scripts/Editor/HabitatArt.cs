using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les milieux naturels où l'on observe les bêtes préhistoriques relâchées, en plein écran (960×540, style en volume).
    /// Un milieu sert à plusieurs espèces : une nouvelle espèce n'a qu'à choisir le sien. Et la longue-vue sous-marine de la
    /// nurserie, d'où on les regarde. y compté depuis le haut.
    /// </summary>
    public static class HabitatArt
    {
        public const int Width = 960;
        public const int Height = 540;

        private static readonly Color Ink = C(0.05f, 0.08f, 0.11f);

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        /// <summary>L'eau en dégradé tramé, la surface qui brille et les rayons du soleil.</summary>
        private static void Water(VolumeCanvas cv, Color shallow, Color deep, Color sun, float surface, float rays)
        {
            cv.Piece(Box(-1, surface, Width + 1, Height + 1), shallow, 1f, (x, y, c) =>
            {
                float t = Mathf.Clamp01((y - surface) / (Height - surface));
                Color water = Color.Lerp(c, deep, Mathf.Round(Mathf.Pow(t, 0.85f) * 18f + (x + y) % 2 * 0.5f) / 18.5f);
                float slant = x + y * 0.5f, ray = Mathf.Sin(slant * 0.019f) + Mathf.Sin(slant * 0.043f + 1.4f);
                if (ray > 0.9f) water = Color.Lerp(water, sun, (ray > 1.45f ? 0.34f : 0.18f) * rays * (1f - t));
                float glitter = y - surface - 10f - Mathf.Sin(x * 0.05f) * 4f;
                return Mathf.Abs(glitter) < 1f || Mathf.Abs(glitter - 9f) < 0.6f && Mathf.Sin(x * 0.09f) > 0f ? Color.Lerp(water, Color.white, 0.4f) : water;
            }, 0.95f, 0.9f);
        }

        /// <summary>Un relief lointain, noyé dans la couleur de l'eau.</summary>
        private static void Ridge(VolumeCanvas cv, float top, float tall, float wide, float seed, Color color)
        {
            cv.Piece((x, y) => y > top + (1f - Noise(x / wide, seed)) * tall, color, 9f,
                (x, y, c) => Noise(x / 11f, y / 7f) < 0.3f ? Darker(c, 0.88f) : c, 1f, 0.7f);
        }

        private static void Ground(VolumeCanvas cv, float top, Color color)
        {
            cv.Piece((x, y) => y > top + Mathf.Sin(x * 0.009f) * 10f + Mathf.Sin(x * 0.027f + 1f) * 4f, color, 4f, (x, y, c) =>
            {
                float n = Hash(x, y);
                if (n > 0.95f) return Darker(c, 0.7f);
                if (n > 0.92f) return Color.Lerp(c, Color.white, 0.35f);
                return Mathf.Sin(x * 0.06f + y * 0.45f + Mathf.Sin(x * 0.012f) * 4f) > 0.88f ? Darker(c, 0.87f) : c;
            }, 0.9f);
        }

        private static void Pebbles(VolumeCanvas cv, float top, int count, Color color)
        {
            for (int k = 0; k < count; k++)
            {
                float size = 6f + Hash(k, 9) * 15f;
                cv.Piece(Ellipse(Hash(k, 21) * Width, top + Hash(k, 5) * (Height - top), size, size * 0.6f), Darker(color, 0.85f + Hash(k, 2) * 0.3f), size * 0.4f,
                    (x, y, c) => Noise(x / 5f, y / 4f) < 0.3f ? Darker(c, 0.84f) : c);
            }
        }

        /// <summary>Une algue à feuilles, seule (pied au milieu du bas).</summary>
        private static Color[,] Weed(float tall, float seed, Color color, float width)
        {
            const float foot = 32f;
            float bottom = tall;
            var cv = new VolumeCanvas(64, Mathf.CeilToInt(tall));
            float Middle(float y) => foot + Mathf.Sin(y * 0.026f + seed * 1.7f) * 12f;
            cv.Piece((x, y) => y > bottom - tall && y < bottom
                    && Mathf.Abs(x - Middle(y)) < width * (4f + 8f * Mathf.Abs(Mathf.Sin(y * 0.075f + seed))) * Mathf.Clamp01((y - bottom + tall) / 40f + 0.12f),
                color, 4f, (x, y, c) => Mathf.Abs(x - Middle(y)) < 1.2f ? Darker(c, 1.3f) : Mathf.Repeat(y + Mathf.Abs(x - Middle(y)), 9f) < 1f ? Darker(c, 0.84f) : c);
            return cv.Finish(Ink, 0.4f);
        }

        // ---------- Ce qui bouge ----------

        /// <summary>Une plante posée par son pied (pixels depuis le haut à gauche du décor).</summary>
        public readonly struct Plant
        {
            public readonly Color[,] Art;
            public readonly Vector2 Foot;

            public Plant(Color[,] art, float x, float y)
            {
                Art = art;
                Foot = new Vector2(x, y);
            }
        }

        /// <summary>Un lys de mer : tige articulée, couronne de bras.</summary>
        private static Color[,] Crinoid(float tall, float size, bool pink)
        {
            Color crown = pink ? C(0.90f, 0.42f, 0.48f) : C(0.96f, 0.74f, 0.34f);
            int width = 2 * Mathf.CeilToInt(16f + 54f * size);
            float foot = width * 0.5f, above = 46f * size, bottom = above + tall;
            var cv = new VolumeCanvas(width, Mathf.CeilToInt(bottom));
            var top = new Vector2(foot + 14f, above);
            cv.Piece(Tube(Curve(new Vector2(foot, bottom), new Vector2(foot - 14f, above + tall * 0.5f), top), 3.4f * size, 2.4f * size), Darker(crown, 0.74f), 3f, (x, y, c) => y % 7 < 2 ? Darker(c, 0.7f) : c);
            for (int a = -5; a <= 5; a++)
            {
                float reach = a * 9f * size, up = (44f - Mathf.Abs(a) * 4.5f) * size;
                cv.Piece(Tube(Curve(top, top + new Vector2(reach * 1.15f, -up * 0.3f), top + new Vector2(reach, -up)), 2.6f * size, 1.4f), crown, 2f, (x, y, c) => y % 4 == 0 ? Darker(c, 0.82f) : c);
            }

            cv.Piece(Ellipse(top.x, top.y, 7f * size, 6f * size), Darker(crown, 0.9f), 4f);
            return cv.Finish(Ink, 0.4f);
        }

        /// <summary>Une plume de mer, souple.</summary>
        private static Color[,] SeaPen(float tall, float seed)
        {
            const float middle = 44f;
            var cv = new VolumeCanvas(88, Mathf.CeilToInt(tall));
            float Middle(float y) => middle + (Mathf.Sin((tall - y) * 0.012f + seed) - Mathf.Sin(seed)) * 16f;
            cv.Piece((x, y) =>
            {
                float up = (tall - y) / tall;
                return up > 0.22f && up < 1f && Mathf.Abs(x - Middle(y)) < 24f * Mathf.Sin(Mathf.Clamp01((up - 0.2f) / 0.8f) * 3.1f) + 1f;
            }, C(0.80f, 0.44f, 0.52f), 4f, (x, y, c) => Mathf.Repeat(y + Mathf.Abs(x - Middle(y)) * 0.8f, 8f) < 2.5f ? Darker(c, 0.6f) : c);
            cv.Piece((x, y) => y > tall * 0.02f && Mathf.Abs(x - Middle(y)) < 2.6f, C(0.94f, 0.76f, 0.66f), 2f);
            return cv.Finish(Ink, 0.4f);
        }

        /// <summary>Les plantes d'un milieu, de la plus lointaine à la plus proche.</summary>
        public static Plant[] Plants(string habitat)
        {
            Color river = C(0.42f, 0.50f, 0.18f), green = C(0.30f, 0.60f, 0.34f);
            switch (habitat)
            {
                case "fleuve":
                    return new[]
                    {
                        new Plant(Weed(130, 1, river, 0.8f), 232, 462), new Plant(Weed(96, 2, river, 0.8f), 262, 462), new Plant(Weed(84, 3, river, 0.8f), 520, 462),
                        new Plant(Weed(150, 4, river, 0.8f), 800, 462), new Plant(Weed(104, 5, river, 0.8f), 776, 462),
                    };
                case "aube":
                    return new[]
                    {
                        new Plant(SeaPen(168, 1), 236, 444), new Plant(SeaPen(112, 2), 276, 444), new Plant(SeaPen(146, 3), 690, 444), new Plant(SeaPen(92, 4), 744, 444),
                    };
                case "coquillages":
                    return new[]
                    {
                        new Plant(Crinoid(240, 1.7f, true), 640, 450), new Plant(Crinoid(170, 1.4f, false), 716, 450), new Plant(Crinoid(282, 1.9f, true), 806, 450),
                        new Plant(Crinoid(198, 1.5f, false), 884, 450), new Plant(Crinoid(140, 1.2f, false), 250, 450),
                        new Plant(Weed(150, 2, green, 0.9f), 196, 454), new Plant(Weed(210, 3, green, 0.9f), 168, 454), new Plant(Weed(170, 4, green, 0.9f), 930, 454),
                    };
                case "froide":
                    return new[]
                    {
                        new Plant(Weed(230, 6, C(0.46f, 0.36f, 0.16f), 1.5f), 168, 462), new Plant(Weed(170, 7, C(0.52f, 0.42f, 0.18f), 1.4f), 206, 462),
                        new Plant(Weed(250, 8, C(0.46f, 0.36f, 0.16f), 1.5f), 776, 462), new Plant(Weed(150, 9, C(0.52f, 0.42f, 0.18f), 1.3f), 738, 462),
                    };
                case "lagune":
                    return new[]
                    {
                        new Plant(Weed(74, 1, C(0.42f, 0.66f, 0.34f), 0.6f), 300, 446), new Plant(Weed(52, 2, C(0.42f, 0.66f, 0.34f), 0.6f), 320, 446),
                        new Plant(Weed(84, 3, C(0.42f, 0.66f, 0.34f), 0.6f), 700, 446),
                    };
                default: return new Plant[0];
            }
        }

        /// <summary>Un banc de petits poissons argentés, la tête à droite.</summary>
        public static Color[,] School()
        {
            var cv = new VolumeCanvas(300, 160);
            for (int k = 0; k < 90; k++)
            {
                float a = Hash(k, 3) * 6.28f, r = Mathf.Sqrt(Hash(k, 7));
                float x = 150f + Mathf.Cos(a) * r * 130f, y = 80f + Mathf.Sin(a) * r * 50f + Mathf.Cos(a) * r * 20f, s = 5f + Hash(k, 11) * 3f;
                Color silver = Color.Lerp(C(0.16f, 0.44f, 0.60f), C(0.70f, 0.88f, 0.92f), Hash(k, 13));
                cv.Piece(Union(Ellipse(x, y, s, s * 0.36f), Poly(new Vector2(x - s * 0.7f, y), new Vector2(x - s * 1.6f, y - s * 0.5f), new Vector2(x - s * 1.6f, y + s * 0.5f))), silver, 1.5f);
            }

            return cv.Finish(Ink, 0.35f);
        }

        /// <summary>Une bulle.</summary>
        public static Color[,] Bubble()
        {
            var cv = new VolumeCanvas(12, 12);
            cv.Piece(Ellipse(6f, 6f, 5f, 5f), C(0.84f, 0.97f, 0.98f), 5f, null, 1f);
            return cv.Finish(Ink, 0.3f);
        }

        // ---------- Haute mer ----------

        /// <summary>Le grand bleu : rayons, banc de poissons au loin, le haut d'un mont sous-marin dans l'ombre.</summary>
        public static Color[,] OpenSea()
        {
            var cv = new VolumeCanvas(Width, Height);
            Water(cv, C(0.22f, 0.62f, 0.78f), C(0.02f, 0.08f, 0.22f), C(0.82f, 0.98f, 0.98f), -1f, 1.2f);
            Ridge(cv, 380f, 190f, 170f, 2f, C(0.06f, 0.20f, 0.36f));
            Ridge(cv, 430f, 170f, 120f, 8f, C(0.04f, 0.14f, 0.27f));

            // Pente du mont au premier plan, avec ses gorgones.
            cv.Piece((x, y) => y > 560f - x * 0.02f - 150f * Mathf.Exp(-(x - 930f) * (x - 930f) / 26000f) - Noise(x / 24f, 5f) * 30f, C(0.10f, 0.20f, 0.28f), 12f,
                (x, y, c) => Noise(x / 8f, y / 6f) < 0.32f ? Darker(c, 0.74f) : c);
            for (int g = 0; g < 4; g++)
            {
                var foot = new Vector2(812f + g * 40f, 476f - g * 20f);
                for (int b = -3; b <= 3; b++)
                {
                    cv.Piece(Tube(Curve(foot, foot + new Vector2(b * 4f, -24f), foot + new Vector2(b * 10f, -48f - (3 - Mathf.Abs(b)) * 7f)), 2.6f, 1.2f),
                        g % 2 == 0 ? C(0.62f, 0.24f, 0.34f) : C(0.64f, 0.42f, 0.24f), 1.5f);
                }
            }

            return cv.Finish(Ink, 0.35f);
        }

        // ---------- Rivière ----------

        /// <summary>Grand fleuve chaud : ciel et jungle au-dessus, eau thé, racines de palétuviers et bois mort.</summary>
        public static Color[,] River()
        {
            const float surface = 118f, bed = 446f;
            var cv = new VolumeCanvas(Width, Height);
            cv.Piece(Box(-1, -1, Width + 1, surface + 4f), C(0.94f, 0.84f, 0.60f), 1f, (x, y, c) => Color.Lerp(C(0.98f, 0.70f, 0.42f), c, Mathf.Round(y / surface * 12f + (x + y) % 2 * 0.5f) / 12f), 1f, 0.9f);
            for (int plan = 0; plan < 3; plan++)
            {
                int p = plan;
                Color leaf = Color.Lerp(C(0.62f, 0.62f, 0.42f), C(0.14f, 0.30f, 0.17f), plan / 2f);
                cv.Piece((x, y) => y < surface + 3f && y > 26f + p * 22f + Noise(x / (34f - p * 6f), p * 5f + 1f) * 42f, leaf, 6f,
                    (x, y, c) => Noise(x / 5f, y / 4f) < 0.36f ? Darker(c, 0.74f) : Noise(x / 4f, y / 3f + 40f) > 0.74f ? Darker(c, 1.25f) : c, 0.9f);
            }

            Water(cv, C(0.62f, 0.52f, 0.24f), C(0.13f, 0.13f, 0.09f), C(1f, 0.90f, 0.56f), surface, 1.1f);
            cv.Piece(Box(-1, surface - 2f, Width + 1, surface + 3f), C(0.98f, 0.92f, 0.70f), 1f, (x, y, c) => Mathf.Sin(x * 0.07f) > 0.4f ? Darker(c, 0.8f) : c, 0f, 1f);
            Ridge(cv, 330f, 130f, 140f, 4f, C(0.30f, 0.28f, 0.15f));
            Ground(cv, bed, C(0.60f, 0.46f, 0.28f));

            // Troncs de la forêt inondée.
            for (int k = 0; k < 8; k++)
            {
                bool left = k < 5;
                float x0 = left ? 8f + k * 34f : 856f + (k - 5) * 40f, lean = (Hash(k, 4) - 0.3f) * 70f * (left ? 1f : -1f);
                cv.Piece(Tube(Curve(new Vector2(x0, -12f), new Vector2(x0 + lean * 1.3f, 240f), new Vector2(x0 + lean, bed + 14f)), 8f + Hash(k, 8) * 5f, 4f), C(0.36f, 0.25f, 0.16f), 5f,
                    (x, y, c) => Noise(x / 3f, y / 14f) < 0.34f ? Darker(c, 0.74f) : y > 300 && Noise(x / 5f, y / 5f) > 0.7f ? C(0.36f, 0.42f, 0.18f) : c);
            }

            // Tronc couché dans la vase.
            cv.Piece(Tube(Curve(new Vector2(560f, bed + 38f), new Vector2(700f, bed + 6f), new Vector2(846f, bed + 24f)), 20f, 14f), C(0.40f, 0.28f, 0.18f), 9f,
                (x, y, c) => Mathf.Sin(y * 0.9f + Mathf.Sin(x * 0.04f) * 3f) > 0.72f ? Darker(c, 0.72f) : Noise(x / 9f, y / 6f) > 0.74f ? C(0.38f, 0.46f, 0.20f) : c);

            // Nénuphars vus d'en dessous, tiges tombantes.
            foreach (Vector2 n in new[] { new Vector2(330, 46), new Vector2(424, 34), new Vector2(700, 52) })
            {
                cv.Piece(Tube(Curve(new Vector2(n.x, surface + 4f), new Vector2(n.x + 16f, 280f), new Vector2(n.x - 8f, bed + 6f)), 2f, 2f), C(0.44f, 0.40f, 0.20f), 1.2f);
                cv.Piece(Ellipse(n.x, surface + 2f, n.y, 6f), C(0.36f, 0.50f, 0.20f), 3f);
            }

            Pebbles(cv, bed + 26f, 16, C(0.44f, 0.36f, 0.26f));
            return cv.Finish(Ink, 0.4f);
        }

        // ---------- Fond cambrien ----------

        /// <summary>L'aube de la vie : eau verte et trouble, éponges en vase, tapis de microbes, plumes de mer.</summary>
        public static Color[,] DawnSea()
        {
            const float bed = 420f;
            var cv = new VolumeCanvas(Width, Height);
            Water(cv, C(0.40f, 0.74f, 0.62f), C(0.06f, 0.20f, 0.26f), C(0.94f, 1f, 0.80f), -1f, 0.9f);
            Ridge(cv, 290f, 150f, 150f, 6f, C(0.16f, 0.40f, 0.42f));
            Ridge(cv, 350f, 120f, 100f, 1f, C(0.12f, 0.32f, 0.36f));
            Ground(cv, bed, C(0.62f, 0.56f, 0.46f));

            // Tapis de microbes, en plaques bombées.
            for (int k = 0; k < 9; k++)
            {
                float mx = 40f + k * 112f, wide = 34f + Hash(k, 6) * 30f;
                cv.Piece(Ellipse(mx, bed + 30f + Hash(k, 3) * 56f, wide, wide * 0.28f), k % 2 == 0 ? C(0.46f, 0.34f, 0.50f) : C(0.34f, 0.50f, 0.42f), 5f,
                    (x, y, c) => Mathf.Repeat(Mathf.Abs(x - mx) * 0.3f + y * 0.9f, 5f) < 1f ? Darker(c, 0.8f) : c);
            }

            // Éponges en vase, à mailles.
            foreach (Vector4 s in new[] { new Vector4(84, 150, 30, 0), new Vector4(140, 96, 21, 1), new Vector4(36, 84, 18, 1), new Vector4(822, 128, 26, 1), new Vector4(878, 184, 34, 0), new Vector4(930, 92, 20, 1), new Vector4(330, 52, 13, 0) })
            {
                Vector4 q = s;
                float foot = bed + 22f;
                Color color = q.w < 0.5f ? C(0.90f, 0.54f, 0.36f) : C(0.92f, 0.74f, 0.44f);
                cv.Piece((x, y) => y < foot && y > foot - q.y && Mathf.Abs(x - q.x) < q.z * (0.42f + 0.58f * Mathf.Pow((foot - y) / q.y, 0.6f)), color, q.z * 0.6f, (x, y, c) =>
                {
                    bool net = Mathf.Repeat(x + y * 0.7f, 9f) < 1.6f || Mathf.Repeat(x - y * 0.7f, 9f) < 1.6f;
                    return net ? Darker(c, 1.14f) : Darker(c, 0.78f);
                });
                cv.Piece(Ellipse(q.x, foot - q.y, q.z, q.z * 0.3f), Darker(color, 0.45f), 2f);
                cv.Piece(Ring(q.x, foot - q.y, q.z, q.z * 0.3f, 3f), Darker(color, 1.1f), 2f);
            }

            Pebbles(cv, bed + 36f, 18, C(0.48f, 0.48f, 0.48f));
            return cv.Finish(Ink, 0.4f);
        }

        // ---------- Plateau à ammonites ----------

        /// <summary>Mer chaude du Jurassique : lys de mer, coquilles géantes couchées, rochers moussus.</summary>
        public static Color[,] Shelf()
        {
            const float bed = 430f;
            var cv = new VolumeCanvas(Width, Height);
            Water(cv, C(0.36f, 0.78f, 0.80f), C(0.05f, 0.24f, 0.40f), C(1f, 0.98f, 0.80f), -1f, 1.1f);
            Ridge(cv, 300f, 160f, 130f, 3f, C(0.14f, 0.44f, 0.56f));
            Ridge(cv, 366f, 120f, 90f, 9f, C(0.10f, 0.34f, 0.47f));

            // Rocher moussu à gauche.
            cv.Piece((x, y) => y < bed + 30f && Ellipse(86f, bed + 34f, 168f + Noise(x / 13f, y / 13f) * 22f, 176f + Noise(x / 17f, 2f) * 28f)(x, y), C(0.46f, 0.46f, 0.44f), 22f, (x, y, c) =>
            {
                if (Noise(x / 12f, y / 12f) + (bed - y) / 420f > 0.78f) return Color.Lerp(c, C(0.40f, 0.62f, 0.34f), 0.75f);
                return Mathf.Repeat(y + Noise(x / 26f, 2f) * 20f, 27f) < 3f ? Darker(c, 0.74f) : Noise(x / 7f, y / 5f) < 0.3f ? Darker(c, 0.82f) : c;
            });
            Ground(cv, bed, C(0.92f, 0.81f, 0.58f));

            foreach (Vector3 s in new[] { new Vector3(520, bed + 26f, 44), new Vector3(438, bed + 52f, 20), new Vector3(760, bed + 60f, 26) })
            {
                Vector3 q = s;
                cv.Piece(Ellipse(q.x, q.y, q.z, q.z * 0.9f), C(0.88f, 0.70f, 0.50f), q.z * 0.35f, (x, y, c) =>
                {
                    float dx = x - q.x, dy = y - q.y, d = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx), step = q.z * 0.32f;
                    if (Mathf.Repeat(d - a * step / (2f * Mathf.PI), step) < 2.2f) return C(0.46f, 0.28f, 0.20f);
                    return Mathf.Repeat(a * 5f + d * 0.05f, 1f) < 0.28f ? Darker(c, 0.82f) : c;
                });
            }

            Pebbles(cv, bed + 40f, 12, C(0.58f, 0.56f, 0.52f));
            return cv.Finish(Ink, 0.4f);
        }

        // ---------- Mer froide ----------

        /// <summary>Eau sombre et claire sous la glace : plafond blanc bleuté, trou de lumière, laminaires, rochers à anémones.</summary>
        public static Color[,] ColdSea()
        {
            const float bed = 436f;
            var cv = new VolumeCanvas(Width, Height);
            Water(cv, C(0.40f, 0.66f, 0.74f), C(0.05f, 0.14f, 0.24f), C(0.92f, 1f, 1f), -1f, 0.8f);
            Ridge(cv, 290f, 170f, 150f, 12f, C(0.18f, 0.36f, 0.46f));
            Ridge(cv, 360f, 130f, 100f, 5f, C(0.12f, 0.27f, 0.37f));

            // La banquise vue d'en dessous, fendue au milieu, et ses colonnes de glace.
            float Under(float x) => 44f + Noise(x / 60f, 3f) * 46f + Noise(x / 14f, 8f) * 10f - 90f * Mathf.Exp(-(x - 590f) * (x - 590f) / 5200f);
            cv.Piece((x, y) => y < Under(x), C(0.84f, 0.94f, 0.98f), 16f, (x, y, c) =>
            {
                float n = Noise(x / 18f, y / 9f);
                return Mathf.Abs(n - 0.5f) < 0.025f ? Darker(c, 0.78f) : n < 0.3f ? Color.Lerp(c, C(0.52f, 0.76f, 0.88f), 0.55f) : c;
            });
            foreach (Vector3 i in new[] { new Vector3(120, 108, 13), new Vector3(168, 74, 9), new Vector3(388, 92, 11), new Vector3(800, 124, 14), new Vector3(846, 82, 9) })
            {
                Vector3 q = i;
                cv.Piece(Poly(new Vector2(q.x - q.z, Under(q.x) - 14f), new Vector2(q.x + q.z, Under(q.x) - 14f), new Vector2(q.x + 2f, Under(q.x) + q.y * 0.6f), new Vector2(q.x - 2f, Under(q.x) + q.y * 0.6f)),
                    C(0.74f, 0.90f, 0.96f), 6f, (x, y, c) => Mathf.Repeat(y + x * 0.4f, 13f) < 2f ? Darker(c, 0.86f) : c);
            }

            Ground(cv, bed, C(0.46f, 0.50f, 0.52f));
            foreach (Vector3 r in new[] { new Vector3(60, 110, 110), new Vector3(892, 130, 84), new Vector3(330, 54, 30) })
            {
                Vector3 q = r;
                cv.Piece((x, y) => y < bed + 34f && Ellipse(q.x, bed + 34f, q.y + Noise(x / 11f, y / 11f) * 14f, q.z + 34f + Noise(x / 13f, q.x) * 18f)(x, y), C(0.34f, 0.37f, 0.42f), 16f, (x, y, c) =>
                    Mathf.Repeat(y + Noise(x / 20f, 2f) * 16f, 23f) < 3f ? Darker(c, 0.74f) : Noise(x / 7f, y / 5f) < 0.3f ? Darker(c, 0.82f) : c);
            }

            // Anémones en touffes sur les rochers et le fond.
            foreach (Vector3 a in new[] { new Vector3(96, bed - 78f, 0), new Vector3(40, bed - 88f, 1), new Vector3(880, bed - 64f, 1), new Vector3(336, bed - 28f, 0), new Vector3(700, bed + 18f, 1), new Vector3(470, bed + 22f, 0) })
            {
                Color color = a.z < 0.5f ? C(0.94f, 0.90f, 0.84f) : C(0.90f, 0.46f, 0.34f);
                cv.Piece(Box(a.x - 9f, a.y - 8f, a.x + 9f, a.y + 14f), Darker(color, 0.8f), 5f, (x, y, c) => x % 4 == 0 ? Darker(c, 0.84f) : c);
                for (int k = -5; k <= 5; k++)
                {
                    cv.Piece(Tube(Curve(new Vector2(a.x + k * 1.5f, a.y - 6f), new Vector2(a.x + k * 3.2f, a.y - 18f), new Vector2(a.x + k * 4.4f, a.y - 24f + Mathf.Abs(k) * 2.2f)), 2.2f, 1.4f), color, 1.5f);
                }
            }

            // Étoiles de mer.
            foreach (Vector3 s in new[] { new Vector3(582, bed + 34f, 13), new Vector3(250, bed + 48f, 11), new Vector3(780, bed + 46f, 10) })
            {
                for (int k = 0; k < 5; k++)
                {
                    float angle = k * 1.2566f + s.x;
                    cv.Piece(Tube(new[] { new Vector2(s.x, s.y), new Vector2(s.x + Mathf.Cos(angle) * s.z, s.y + Mathf.Sin(angle) * s.z * 0.6f) }, 4f, 1.6f), C(0.90f, 0.44f, 0.28f), 2f);
                }
            }

            Pebbles(cv, bed + 36f, 16, C(0.40f, 0.43f, 0.47f));
            return cv.Finish(Ink, 0.4f);
        }

        // ---------- Lagune ----------

        /// <summary>Lagune salée et peu profonde : ciel brûlant, dunes, eau turquoise, stromatolites et croûtes de sel.</summary>
        public static Color[,] Lagoon()
        {
            const float surface = 132f, bed = 420f;
            var cv = new VolumeCanvas(Width, Height);
            cv.Piece(Box(-1, -1, Width + 1, surface + 4f), C(0.99f, 0.86f, 0.62f), 1f, (x, y, c) =>
            {
                float dx = x - 720f, dy = y - 44f;
                if (dx * dx + dy * dy < 26f * 26f) return C(1f, 0.98f, 0.86f);
                return Color.Lerp(C(0.96f, 0.60f, 0.46f), c, Mathf.Round(y / surface * 12f + (x + y) % 2 * 0.5f) / 12f);
            }, 1f, 0.9f);
            for (int plan = 0; plan < 2; plan++)
            {
                int p = plan;
                cv.Piece((x, y) => y < surface + 3f && y > 72f + p * 24f + Mathf.Sin(x * (0.008f + p * 0.005f) + p * 2f) * 16f, Color.Lerp(C(0.92f, 0.66f, 0.50f), C(0.80f, 0.50f, 0.36f), p), 7f,
                    (x, y, c) => Mathf.Repeat(y * 1.6f + x * 0.12f + Noise(x / 30f, 2f) * 14f, 13f) < 2f ? Darker(c, 0.9f) : c, 0.9f);
            }

            Water(cv, C(0.48f, 0.90f, 0.84f), C(0.10f, 0.50f, 0.58f), C(1f, 1f, 0.88f), surface, 1.3f);
            cv.Piece(Box(-1, surface - 2f, Width + 1, surface + 3f), C(0.96f, 1f, 0.94f), 1f, (x, y, c) => Mathf.Sin(x * 0.06f) > 0.3f ? Darker(c, 0.84f) : c, 0f, 1f);
            Ridge(cv, 320f, 100f, 170f, 14f, C(0.28f, 0.68f, 0.70f));
            Ground(cv, bed, C(0.97f, 0.91f, 0.76f));

            // Stromatolites : piliers de calcaire en couches, coiffés de vert.
            foreach (Vector3 s in new[] { new Vector3(70, 150, 46), new Vector3(150, 92, 34), new Vector3(226, 46, 26), new Vector3(760, 70, 32), new Vector3(836, 138, 44), new Vector3(918, 196, 50) })
            {
                Vector3 q = s;
                float foot = bed + 24f;
                cv.Piece((x, y) => y < foot && (Ellipse(q.x, foot - q.y, q.z, q.z * 0.62f)(x, y) || y > foot - q.y && Mathf.Abs(x - q.x) < q.z * (0.72f + 0.12f * Mathf.Sin(y * 0.06f + q.x))), C(0.74f, 0.62f, 0.50f), q.z * 0.5f, (x, y, c) =>
                {
                    float dx = (x - q.x) / q.z, layer = y + dx * dx * 16f;
                    if (y < foot - q.y - q.z * 0.18f) return Color.Lerp(c, C(0.40f, 0.60f, 0.36f), 0.7f);
                    return Mathf.Repeat(layer, 11f) < 2.5f ? Darker(c, 0.7f) : Mathf.Repeat(layer, 11f) < 5f ? Darker(c, 1.14f) : Noise(x / 5f, y / 4f) < 0.3f ? Darker(c, 0.86f) : c;
                });
            }

            // Cristaux de sel posés sur le fond.
            foreach (Vector3 k in new[] { new Vector3(360, bed + 34f, 15), new Vector3(388, bed + 40f, 10), new Vector3(640, bed + 30f, 13), new Vector3(540, bed + 60f, 9), new Vector3(666, bed + 38f, 8) })
            {
                cv.Piece(Poly(new Vector2(k.x - k.z, k.y), new Vector2(k.x, k.y - k.z), new Vector2(k.x + k.z, k.y), new Vector2(k.x, k.y + k.z * 0.6f)), C(0.96f, 0.94f, 0.98f), 4f,
                    (x, y, c) => x > k.x ? Darker(c, 0.82f) : c);
            }

            Pebbles(cv, bed + 40f, 9, C(0.80f, 0.72f, 0.60f));
            return cv.Finish(Ink, 0.4f);
        }

        // ---------- Poste d'observation ----------

        /// <summary>La longue-vue sous-marine : colonne de cuivre qui plonge dans le sol, oculaires et grand hublot allumé.</summary>
        public static Color[,] Scope()
        {
            Color copper = C(0.76f, 0.46f, 0.27f), brass = C(0.90f, 0.70f, 0.32f);
            var cv = new VolumeCanvas(80, 112);
            cv.Piece(Ellipse(40f, 101f, 34f, 9f), C(0.40f, 0.42f, 0.46f), 5f);
            cv.Piece(Ellipse(40f, 98f, 24f, 6f), brass, 3f, (x, y, c) => x % 9 == 0 ? Darker(c, 0.6f) : c);
            cv.Piece(Box(30, 52, 50, 98), copper, 7f, (x, y, c) => y % 15 < 2 ? Darker(brass, 0.9f) : c);
            cv.Piece(Ellipse(40f, 34f, 33f, 32f), brass, 7f, (x, y, c) => (int)(Mathf.Atan2(y - 34f, x - 40f) * 3.2f + 20f) % 2 == 0 && Mathf.Sqrt((x - 40f) * (x - 40f) + (y - 34f) * (y - 34f)) > 29.5f ? Darker(c, 0.7f) : c);
            cv.Piece(Ellipse(40f, 34f, 25f, 24f), C(0.30f, 0.72f, 0.80f), 2f, (x, y, c) =>
            {
                Color water = Color.Lerp(c, C(0.06f, 0.26f, 0.42f), Mathf.Clamp01((y - 12f) / 46f));
                return Mathf.Repeat(x + y * 0.5f, 22f) < 5f ? Color.Lerp(water, Color.white, 0.28f) : water;
            }, 0.4f, 0.9f);
            cv.Piece(Union(Ellipse(38f, 37f, 11f, 4.5f), Poly(new Vector2(29, 37), new Vector2(21, 31), new Vector2(21, 43)), Poly(new Vector2(36, 34), new Vector2(40, 27), new Vector2(43, 34))), C(0.06f, 0.18f, 0.28f), 1f);
            foreach (int side in new[] { -1, 1 })
            {
                cv.Piece(Capsule(40f + side * 12f, 70f, 40f + side * 31f, 66f, 3.5f), Darker(copper, 0.8f), 3f);
                cv.Piece(Ellipse(40f + side * 32f, 66f, 5f, 6f), C(0.30f, 0.18f, 0.14f), 3f);
            }

            cv.Piece(Ellipse(40f, 78f, 7f, 7f), C(0.94f, 0.92f, 0.82f), 2f, (x, y, c) => Mathf.Abs(x - 40f - (78f - y) * 0.6f) < 1f && y < 79 ? C(0.80f, 0.20f, 0.16f) : c);
            return cv.Finish(C(0.10f, 0.08f, 0.10f), 0.5f);
        }
    }
}
