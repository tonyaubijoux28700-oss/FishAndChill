using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Dessins de l'observation en mer du haut du phare (y depuis le bas, affichés à 4 pixels d'écran par pixel) :
    /// le large vu de la galerie (960×270, jour / soir / nuit), la balustrade et la longue-vue au premier plan
    /// (480×270), la mer vue dans la longue-vue (480×270, se répète en largeur), le cercle de la lunette, et les
    /// baleines à bosse (dos, souffle, queue, saut, gerbe). La longue-vue grossit quatre fois : les petites baleines
    /// du large sont les mêmes dessins réduits.
    /// </summary>
    public static class LookoutArt
    {
        public const int ViewWidth = 480;
        public const int ViewHeight = 270;
        public const int PanoramaWidth = 960;
        public const int Horizon = 150;
        public const int ScopeHorizon = 228;
        public const int ScopeRadius = 124;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Foam = C(0.96f, 0.98f, 1f);
        private static readonly Color FoamShade = C(0.74f, 0.84f, 0.92f);

        // ---------- Ciel et mer ----------

        private struct Palette
        {
            public Color SkyTop, SkyLow, Haze, SeaFar, SeaNear, Wave, Glint, Cloud, CloudShade;
        }

        private static Palette PaletteOf(int light) => light switch
        {
            1 => new Palette
            {
                SkyTop = C(0.30f, 0.30f, 0.56f), SkyLow = C(0.98f, 0.62f, 0.40f), Haze = C(1f, 0.82f, 0.56f),
                SeaFar = C(0.62f, 0.46f, 0.52f), SeaNear = C(0.18f, 0.20f, 0.36f), Wave = C(0.40f, 0.32f, 0.48f),
                Glint = C(1f, 0.80f, 0.46f), Cloud = C(0.98f, 0.70f, 0.58f), CloudShade = C(0.66f, 0.42f, 0.52f),
            },
            2 => new Palette
            {
                SkyTop = C(0.03f, 0.05f, 0.14f), SkyLow = C(0.10f, 0.16f, 0.32f), Haze = C(0.18f, 0.24f, 0.40f),
                SeaFar = C(0.10f, 0.16f, 0.30f), SeaNear = C(0.03f, 0.06f, 0.14f), Wave = C(0.12f, 0.20f, 0.34f),
                Glint = C(0.80f, 0.86f, 0.96f), Cloud = C(0.20f, 0.24f, 0.38f), CloudShade = C(0.12f, 0.15f, 0.27f),
            },
            _ => new Palette
            {
                SkyTop = C(0.30f, 0.58f, 0.90f), SkyLow = C(0.70f, 0.86f, 0.98f), Haze = C(0.86f, 0.94f, 1f),
                SeaFar = C(0.40f, 0.68f, 0.82f), SeaNear = C(0.08f, 0.34f, 0.56f), Wave = C(0.22f, 0.50f, 0.70f),
                Glint = C(0.96f, 1f, 1f), Cloud = C(1f, 1f, 1f), CloudShade = C(0.78f, 0.86f, 0.94f),
            },
        };

        private static Color Band(Color a, Color b, float t, int steps) => Color.Lerp(a, b, Mathf.Round(Mathf.Clamp01(t) * steps) / steps);

        /// <summary>Le large vu de la galerie : 0 jour, 1 soir, 2 nuit.</summary>
        public static Color[,] Panorama(int light, int frame = 0)
        {
            Palette pal = PaletteOf(light);
            var sea = new System.Random(900 + light * 10 + frame);   // vagues et reflets : changent d'une image à l'autre
            var p = new Color[PanoramaWidth, ViewHeight];
            var rng = new System.Random(410 + light);
            for (int x = 0; x < PanoramaWidth; x++)
            {
                for (int y = Horizon; y < ViewHeight; y++)
                {
                    float t = (y - Horizon) / (float)(ViewHeight - Horizon);
                    p[x, y] = t < 0.12f ? Band(pal.Haze, pal.SkyLow, t / 0.12f, 2) : Band(pal.SkyLow, pal.SkyTop, (t - 0.12f) / 0.88f, 7);
                }
            }

            // Astre : soleil haut le jour, soleil couchant posé sur l'horizon le soir, lune et étoiles la nuit.
            if (light == 2)
            {
                for (int i = 0; i < 260; i++)
                {
                    int sx = rng.Next(PanoramaWidth), sy = rng.Next(Horizon + 18, ViewHeight);
                    p[sx, sy] = rng.Next(5) == 0 ? C(1f, 1f, 0.90f) : C(0.60f, 0.66f, 0.82f);
                }
            }

            Vector2 star = light == 0 ? new Vector2(700f, 232f) : light == 1 ? new Vector2(560f, Horizon + 8f) : new Vector2(300f, 222f);
            float radius = light == 1 ? 22f : 13f;
            for (int x = (int)(star.x - radius - 30); x <= star.x + radius + 30; x++)
            {
                for (int y = Horizon; y < ViewHeight; y++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), star);
                    if (x < 0 || x >= PanoramaWidth) continue;
                    if (d < radius)
                    {
                        Color disc = light == 0 ? C(1f, 0.98f, 0.84f) : light == 1 ? C(1f, 0.70f, 0.34f) : C(0.94f, 0.94f, 0.86f);
                        if (light == 2 && (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) > 0.62f)) disc = C(0.78f, 0.80f, 0.78f);
                        p[x, y] = disc;
                    }
                    else if (d < radius + 30 && light != 2)
                    {
                        p[x, y] = Color.Lerp(p[x, y], light == 0 ? C(1f, 1f, 0.94f) : C(1f, 0.76f, 0.46f), Mathf.Round((1f - (d - radius) / 30f) * 3f) / 3f * 0.45f);
                    }
                }
            }

            // Nuages en boules, ombrés par en dessous.
            for (int i = 0; i < 9; i++)
            {
                float cx = 50 + i * 104 + rng.Next(-20, 20), cy = Horizon + 40 + rng.Next(0, 70);
                int puffs = 4 + rng.Next(4);
                for (int k = 0; k < puffs; k++)
                {
                    float px = cx + (k - puffs * 0.5f) * 11f + rng.Next(-3, 4), py = cy + rng.Next(0, 7) - Mathf.Abs(k - puffs * 0.5f) * 2f, r = 8f + rng.Next(0, 6);
                    for (int x = (int)(px - r); x <= px + r; x++)
                    {
                        for (int y = (int)(cy - 8); y <= py + r; y++)
                        {
                            if (x < 0 || x >= PanoramaWidth || y <= Horizon + 6 || y >= ViewHeight) continue;
                            float dx = (x - px) / r, dy = (y - py) / r;
                            if (dx * dx + dy * dy > 1f || y < cy - 6) continue;
                            p[x, y] = y < cy - 1 + dx * 2f ? pal.CloudShade : pal.Cloud;
                        }
                    }
                }
            }

            // La mer : brume claire à l'horizon, vagues en traits qui grandissent vers le bas.
            for (int x = 0; x < PanoramaWidth; x++)
            {
                for (int y = 0; y < Horizon; y++)
                {
                    float t = 1f - y / (float)Horizon;
                    p[x, y] = y > Horizon - 3 ? pal.Haze : Band(pal.SeaFar, pal.SeaNear, Mathf.Pow(t, 0.7f), 6);
                }
            }

            for (int y = 2; y < Horizon - 3; y++)
            {
                float t = 1f - y / (float)Horizon;
                float gap = Mathf.Lerp(3f, 11f, t);
                if (Mathf.Repeat(y, Mathf.Max(2f, gap * 0.6f)) >= 1f) continue;
                int len = Mathf.RoundToInt(Mathf.Lerp(3f, 16f, t));
                int shift = (y % 2 == 0 ? 1 : -1) * frame * Mathf.Max(1, len / 4);   // les vagues glissent d'une image à l'autre
                for (int x = rng.Next(len * 3); x < PanoramaWidth; x += len * 3 + rng.Next(len * 4))
                {
                    for (int k = 0; k < len; k++) p[(int)Mathf.Repeat(x + k + shift, PanoramaWidth), y] = pal.Wave;
                }
            }

            // Chemin de lumière de l'astre sur l'eau.
            for (int y = 0; y < Horizon - 2; y++)
            {
                float t = 1f - y / (float)Horizon;
                float half = Mathf.Lerp(radius * 0.7f, radius * 3.5f, t);
                for (int x = (int)(star.x - half); x <= star.x + half; x++)
                {
                    if (x < 0 || x >= PanoramaWidth) continue;
                    if (sea.NextDouble() < 0.10 * (1f - Mathf.Abs(x - star.x) / half) && Mathf.Repeat(y, 3f) < 1f)
                    {
                        for (int k = 0; k < 2 + (int)(t * 4) && x + k < PanoramaWidth; k++) p[x + k, y] = pal.Glint;
                    }
                }
            }

            return p;
        }

        /// <summary>La mer vue dans la longue-vue (grossie quatre fois), raccordée en largeur pour défiler sans fin.</summary>
        public static Color[,] ScopeSea(int light, int frame = 0)
        {
            Palette pal = PaletteOf(light);
            var p = new Color[ViewWidth, ViewHeight];
            var rng = new System.Random(520 + light);
            for (int x = 0; x < ViewWidth; x++)
            {
                for (int y = 0; y < ViewHeight; y++)
                {
                    if (y >= ScopeHorizon)
                    {
                        p[x, y] = Band(pal.Haze, pal.SkyLow, (y - ScopeHorizon) / 30f, 3);
                    }
                    else
                    {
                        float t = 1f - y / (float)ScopeHorizon;
                        p[x, y] = y > ScopeHorizon - 4 ? pal.Haze : Band(pal.SeaFar, pal.SeaNear, Mathf.Pow(t, 0.5f) * 0.75f, 5);
                    }
                }
            }

            // Vagues : crêtes ondulées (périodiques sur la largeur) avec un liseré clair.
            for (int row = 0; row < 26; row++)
            {
                float baseY = ScopeHorizon - 6 - row * row * 0.34f - row * 2f;
                if (baseY < 2) break;
                float amp = 0.8f + row * 0.18f;
                int phase = rng.Next(ViewWidth);
                int waves = 6 + rng.Next(5);
                for (int x = 0; x < ViewWidth; x++)
                {
                    float s = Mathf.Sin((x + phase) * Mathf.PI * 2f * waves / ViewWidth + frame * Mathf.PI * 0.5f * (row % 2 == 0 ? 1f : -1f));
                    float bob = Mathf.Sin(frame * Mathf.PI * 0.5f + row) * 0.6f;
                    if (s < 0.25f) continue;
                    int y = Mathf.RoundToInt(baseY + s * amp + bob);
                    if (y < 0 || y >= ScopeHorizon) continue;
                    p[x, y] = s > 0.85f ? pal.Glint : pal.Wave;
                    if (y - 1 >= 0) p[x, y - 1] = Color.Lerp(p[x, y - 1], pal.SeaNear, 0.3f);
                }
            }

            return p;
        }

        /// <summary>Le cercle de la longue-vue : noir autour, bague de laiton, bord intérieur assombri.</summary>
        public static Color[,] ScopeMask()
        {
            var p = new Color[ViewWidth, ViewHeight];
            var center = new Vector2(ViewWidth * 0.5f, ViewHeight * 0.5f);
            for (int x = 0; x < ViewWidth; x++)
            {
                for (int y = 0; y < ViewHeight; y++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                    if (d > ScopeRadius + 7) p[x, y] = C(0.03f, 0.03f, 0.04f);
                    else if (d > ScopeRadius)
                    {
                        float a = Mathf.Atan2(y - center.y, x - center.x);
                        float lit = Mathf.Cos(a - 2.2f);
                        p[x, y] = d > ScopeRadius + 5 ? C(0.32f, 0.20f, 0.08f) : lit > 0.4f ? C(0.98f, 0.82f, 0.40f) : lit > -0.3f ? C(0.80f, 0.60f, 0.24f) : C(0.52f, 0.36f, 0.14f);
                    }
                    else if (d > ScopeRadius - 8) p[x, y] = C(0f, 0f, 0.02f, Mathf.Round((d - (ScopeRadius - 8)) / 8f * 3f) / 3f * 0.55f);
                }
            }

            return p;
        }

        /// <summary>Premier plan de la galerie : plancher de fonte, balustrade à barreaux et longue-vue de laiton sur trépied.</summary>
        public static Color[,] Gallery()
        {
            var p = new Color[ViewWidth, ViewHeight];
            Color iron = C(0.20f, 0.21f, 0.24f), ironLit = C(0.36f, 0.37f, 0.42f), ironDark = C(0.10f, 0.10f, 0.13f);
            Color paint = C(0.76f, 0.18f, 0.18f), paintLit = C(0.92f, 0.36f, 0.32f);

            for (int x = 0; x < ViewWidth; x++)
            {
                for (int y = 0; y < 22; y++)
                {
                    Color c = y > 18 ? ironLit : y < 3 ? ironDark : iron;
                    if (x % 60 == 0) c = ironDark;
                    if (y == 11 && x % 60 == 6) c = ironLit;
                    p[x, y] = c;
                }
            }

            for (int x = 4; x < ViewWidth; x += 12)
            {
                bool post = x % 96 == 4;
                int w = post ? 5 : 2;
                for (int k = 0; k < w; k++)
                {
                    for (int y = 22; y < 74; y++) p[Mathf.Min(ViewWidth - 1, x + k), y] = k == 0 ? ironLit : k == w - 1 ? ironDark : iron;
                }
            }

            for (int x = 0; x < ViewWidth; x++)
            {
                for (int y = 22; y < 26; y++) p[x, y] = y == 25 ? ironLit : iron;
                for (int y = 72; y < 80; y++) p[x, y] = y >= 78 ? paintLit : y <= 73 ? C(0.46f, 0.10f, 0.10f) : paint;
            }

            // Longue-vue de laiton sur trépied, à droite.
            Color brass = C(0.80f, 0.60f, 0.24f), brassLit = C(0.98f, 0.84f, 0.44f), brassDark = C(0.48f, 0.32f, 0.12f), wood = C(0.40f, 0.26f, 0.16f);
            var pivot = new Vector2(404f, 96f);
            foreach (float dx in new[] { -26f, 0f, 24f })
            {
                Line(p, pivot, new Vector2(pivot.x + dx, 14f), 3, wood, C(0.56f, 0.38f, 0.24f));
            }

            var dir = new Vector2(-0.94f, 0.34f).normalized;
            var normal = new Vector2(-dir.y, dir.x);
            for (float s = -22f; s <= 46f; s += 0.5f)
            {
                float r = s < -14f ? 5.5f : s < 18f ? 4.5f : s < 40f ? 3.6f : 4.4f;
                for (float n = -r; n <= r; n += 0.5f)
                {
                    Vector2 q = pivot + dir * s + normal * n;
                    int x = Mathf.RoundToInt(q.x), y = Mathf.RoundToInt(q.y);
                    if (x < 0 || x >= ViewWidth || y < 0 || y >= ViewHeight) continue;
                    float u = n / r;
                    Color c = u > 0.45f ? brassLit : u < -0.5f ? brassDark : brass;
                    if (Mathf.Abs(s + 14f) < 0.6f || Mathf.Abs(s - 18f) < 0.6f || Mathf.Abs(s - 40f) < 0.6f) c = brassDark;
                    p[x, y] = c;
                }
            }

            PixelArt.Set(p, (int)pivot.x, (int)pivot.y, brassDark);
            return p;
        }

        private static void Line(Color[,] p, Vector2 a, Vector2 b, int width, Color c, Color lit)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 2f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 q = Vector2.Lerp(a, b, i / (float)steps);
                for (int k = 0; k < width; k++) PixelArt.Set(p, Mathf.RoundToInt(q.x) + k, Mathf.RoundToInt(q.y), k == 0 ? lit : c);
            }
        }

        // ---------- Baleines à bosse ----------

        // Quatre tons de peau, trois de ventre : ombrage en paliers, comme les poissons du jeu.
        private static readonly Color[] SkinTones = { C(0.08f, 0.09f, 0.13f), C(0.15f, 0.17f, 0.23f), C(0.25f, 0.28f, 0.36f), C(0.40f, 0.44f, 0.53f) };
        private static readonly Color[] BellyTones = { C(0.56f, 0.60f, 0.68f), C(0.80f, 0.83f, 0.88f), C(0.96f, 0.97f, 0.98f) };
        private static readonly Color Ink = C(0.04f, 0.05f, 0.08f);

        private static Color Tone(Color[] tones, float light) => tones[Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp01(light) * tones.Length), 0, tones.Length - 1)];

        /// <summary>
        /// Une baleine à bosse le long d'un axe (queue vers tête) : corps trapu, dos qui s'aplatit sur la tête, gorge
        /// bombée et plissée blanche, bosses sur le rostre, petite dorsale, longue pectorale blanche à bord bosselé,
        /// nageoire caudale au bout. Ombrage en paliers, lumière du haut. Rien n'est dessiné sous <paramref name="water"/>.
        /// </summary>
        private static void DrawWhale(Color[,] p, Vector2 tail, Vector2 head, float girth, float bellySide, float pectoral, float fluke, int water)
        {
            Vector2 axis = (head - tail).normalized;
            Vector2 normal = new Vector2(-axis.y, axis.x) * bellySide;   // côté ventre
            float length = Vector2.Distance(tail, head);
            int w = p.GetLength(0), h = p.GetLength(1);
            float upOfBelly = Vector2.Dot(normal, Vector2.up);           // le ventre regarde-t-il le ciel ?

            if (fluke > 0f) Fluke(p, tail, -axis, normal, girth * fluke, water, bellySide > 0f);

            for (int x = 0; x < w; x++)
            {
                for (int y = Mathf.Max(0, water); y < h; y++)
                {
                    Vector2 q = new Vector2(x + 0.5f, y + 0.5f) - tail;
                    float along = Vector2.Dot(q, axis) / length;
                    if (along < 0f || along > 1f) continue;
                    float side = Vector2.Dot(q, normal);
                    // Dos : monte jusqu'au tiers avant puis s'aplatit en long rostre. Ventre : gorge pleine jusqu'à la mâchoire.
                    float body = along < 0.5f ? Mathf.Lerp(0.12f, 1f, Mathf.SmoothStep(0f, 1f, along / 0.5f)) : 1f;
                    float back = girth * body * (along < 0.55f ? 1f : Mathf.Lerp(1f, 0.05f, Mathf.Pow((along - 0.55f) / 0.45f, 1.6f)));
                    float belly = girth * body * (along < 0.6f ? 1f : Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((along - 0.6f) / 0.40f, 2f))) * 1.05f);
                    if (side < -back || side > belly) continue;
                    float u = side < 0f ? side / back : side / belly;   // -1 dos, +1 ventre
                    float round = Mathf.Sqrt(Mathf.Max(0f, 1f - u * u));
                    float light = round * 0.7f + 0.15f - u * upOfBelly * 0.35f;
                    bool white = u > 0.3f && along > 0.58f;
                    Color c = white ? Tone(BellyTones, light + 0.2f) : Tone(SkinTones, light);
                    if (white && Mathf.Repeat(u * belly, 2.4f) < 0.8f) c = BellyTones[0];                     // plis de la gorge
                    if (u < -0.15f && along > 0.78f && Mathf.PerlinNoise(x * 0.55f, y * 0.55f) > 0.64f) c = SkinTones[3];   // bosses du rostre
                    p[x, y] = c;
                }
            }

            // Ligne de la bouche, de la pointe vers l'œil.
            for (float s = 0.74f; s <= 0.99f; s += 0.01f)
            {
                Vector2 m = Vector2.Lerp(tail, head, s) + normal * girth * Mathf.Lerp(0.05f, -0.15f, (s - 0.74f) / 0.25f);
                if (m.y >= water) PixelArt.Set(p, Mathf.RoundToInt(m.x), Mathf.RoundToInt(m.y), Ink);
            }

            Vector2 eye = Vector2.Lerp(tail, head, 0.72f) + normal * girth * 0.05f;
            if (eye.y >= water) PixelArt.Set(p, Mathf.RoundToInt(eye.x), Mathf.RoundToInt(eye.y), Ink);

            // Petite dorsale sur le dos, au tiers arrière.
            Vector2 dorsal = Vector2.Lerp(tail, head, 0.32f) - normal * girth * 0.62f;
            for (int k = 0; k < Mathf.CeilToInt(girth * 0.35f); k++)
            {
                Vector2 d = dorsal - normal * k - axis * k * 0.6f;
                float half = Mathf.Max(0.5f, (girth * 0.35f - k) * 0.4f);
                for (float s = -half; s <= half; s += 0.5f)
                {
                    Vector2 q = d + axis * s;
                    if (q.y >= water) PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), SkinTones[1]);
                }
            }

            // Longue pectorale blanche (un tiers du corps), bord d'attaque bosselé.
            if (pectoral > 0f)
            {
                Vector2 root = Vector2.Lerp(tail, head, 0.64f) + normal * girth * 0.55f;
                Vector2 dirFin = (normal * 0.8f - axis * 0.6f + axis * pectoral * 0.7f).normalized;
                Vector2 fn = new Vector2(-dirFin.y, dirFin.x);
                if (Vector2.Dot(fn, axis) < 0f) fn = -fn;                // bord d'attaque vers la tête
                float finLength = length * 0.33f;
                for (float s = 0f; s <= 1f; s += 0.01f)
                {
                    Vector2 q = root + dirFin * finLength * s;
                    float r = girth * Mathf.Lerp(0.26f, 0.07f, s * s);
                    for (float k = -r; k <= r; k += 0.5f)
                    {
                        Vector2 pt = q + fn * k;
                        if (pt.y < water) continue;
                        float u = k / r;
                        Color c = Tone(BellyTones, 0.55f + u * 0.4f);
                        if (u > 0.7f && Mathf.Repeat(s * 22f, 2f) < 0.8f) c = BellyTones[0];   // tubercules
                        if (s > 0.92f) c = SkinTones[2];
                        PixelArt.Set(p, Mathf.RoundToInt(pt.x), Mathf.RoundToInt(pt.y), c);
                    }
                }
            }
        }

        /// <summary>Nageoire caudale vue de face : deux lobes en flèche, bord de fuite dentelé, dessous blanc taché.</summary>
        private static void Fluke(Color[,] p, Vector2 root, Vector2 outward, Vector2 across, float span, int water, bool showUnderside)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            for (int x = 0; x < w; x++)
            {
                for (int y = Mathf.Max(0, water); y < h; y++)
                {
                    Vector2 q = new Vector2(x + 0.5f, y + 0.5f) - root;
                    float u = Vector2.Dot(q, across) / span, v = Vector2.Dot(q, outward) / span;
                    float a = Mathf.Abs(u);
                    if (a > 1f) continue;
                    float lead = -0.10f + 0.55f * Mathf.Pow(a, 1.6f);
                    float trail = 0.38f + 0.26f * Mathf.Pow(a, 1.2f) - 0.18f * Mathf.Exp(-a * a * 70f);
                    if (Mathf.Sin(a * 30f) > 0.5f) trail -= 0.04f;
                    if (a > 0.85f) trail = Mathf.Lerp(trail, lead, (a - 0.85f) / 0.15f);
                    if (v < lead || v > trail) continue;
                    float mid = (v - lead) / Mathf.Max(0.01f, trail - lead);
                    Color c = showUnderside
                        ? (Mathf.PerlinNoise(x * 0.4f, y * 0.4f) > 0.62f ? SkinTones[1] : Tone(BellyTones, 0.4f + mid * 0.6f))
                        : Tone(SkinTones, 0.2f + mid * 0.5f);
                    if (a < 0.06f && v > 0.12f) c = SkinTones[0];
                    p[x, y] = c;
                }
            }
        }

        /// <summary>Écume au ras de l'eau, plus haute au milieu, de <paramref name="x0"/> à <paramref name="x1"/>.</summary>
        private static void FoamLine(Color[,] p, int x0, int x1, int y, int seed, int height = 3)
        {
            var rng = new System.Random(seed);
            for (int x = x0; x <= x1; x++)
            {
                float t = (x - x0) / (float)Mathf.Max(1, x1 - x0);
                int hgt = 1 + Mathf.RoundToInt(Mathf.Sin(t * Mathf.PI) * height * (0.5f + (float)rng.NextDouble() * 0.5f));
                for (int k = 0; k < hgt; k++) PixelArt.Set(p, x, y + k, k == hgt - 1 ? Foam : FoamShade);
            }
        }

        /// <summary>Gouttes au bord d'une forme (l'eau qui ruisselle).</summary>
        private static void Drips(Color[,] p, int count, int seed, int yMin)
        {
            var rng = new System.Random(seed);
            int w = p.GetLength(0), h = p.GetLength(1);
            for (int i = 0; i < count; i++)
            {
                int x = rng.Next(1, w - 1), y = rng.Next(Mathf.Max(1, yMin), h - 1);
                if (p[x, y].a > 0f) continue;
                if (p[x - 1, y].a > 0f && p[x - 1, y] != Foam || p[x + 1, y].a > 0f && p[x + 1, y] != Foam) p[x, y] = Foam;
            }
        }

        private static void Finish(Color[,] p) => PixelArt.SelectiveOutline(p, Ink, 0.5f);

        private static void Disc(Color[,] p, Vector2 c, float r, Color color, int water)
        {
            for (int x = Mathf.FloorToInt(c.x - r); x <= c.x + r; x++)
            {
                for (int y = Mathf.FloorToInt(c.y - r); y <= c.y + r; y++)
                {
                    if (y < water) continue;
                    float dx = x + 0.5f - c.x, dy = y + 0.5f - c.y;
                    if (dx * dx + dy * dy <= r * r) PixelArt.Set(p, x, y, color);
                }
            }
        }

        /// <summary>
        /// Le dos qui affleure, avec la petite dorsale (6 images) : 0 à 2 il monte, 3 il s'arrondit, 4 et 5 il roule
        /// vers l'avant et s'enfonce.
        /// </summary>
        public static Color[,] Back(int frame)
        {
            var p = new Color[76, 22];
            float[] rises = { 3f, 7f, 10f, 13f, 10f, 5f };
            float[] tilts = { 0f, 0f, 0f, 2f, 3f, 3f };
            float rise = rises[Mathf.Clamp(frame, 0, 5)], tilt = tilts[Mathf.Clamp(frame, 0, 5)];
            float finX = 22f - tilt * 2f;
            for (int x = 6; x < 70; x++)
            {
                float u = (x - 38f) / 32f;
                float top = 3f + rise * (1f - u * u) - u * tilt;
                if (top < 3.5f) continue;
                for (int y = 3; y <= top; y++)
                {
                    float v = (top - y) / Mathf.Max(1f, top - 3f);   // 0 au sommet
                    p[x, y] = Tone(SkinTones, 0.95f - v * 0.85f);
                }

                float dx = x - finX;
                if (dx > -4f && dx < 2f && rise > 5f)
                {
                    int fin = Mathf.RoundToInt(dx < 0 ? (4f + dx) * 0.9f : 3f - dx * 1.5f);
                    for (int k = 1; k <= fin; k++) PixelArt.Set(p, x, Mathf.RoundToInt(top) + k, SkinTones[1]);   // dorsale
                }
            }

            Finish(p);
            FoamLine(p, 2, 73, 1, 7 + frame, frame >= 4 ? 3 : 2);
            return p;
        }

        /// <summary>Le souffle (4 images) : jet serré qui monte, s'ouvre en bouquet, puis se disperse.</summary>
        public static Color[,] Spout(int frame)
        {
            var p = new Color[28, 44];
            var rng = new System.Random(30 + frame);
            float[] heights = { 12f, 24f, 36f, 40f };
            float[] spreads = { 1.5f, 3.5f, 8f, 12f };
            frame = Mathf.Clamp(frame, 0, 3);
            for (int i = 0; i < 520; i++)
            {
                float t = (float)rng.NextDouble();
                float y = 2 + t * heights[frame];
                float w = Mathf.Lerp(1.5f, spreads[frame], Mathf.Pow(t, 1.6f));
                float x = 14 + (float)(rng.NextDouble() * 2 - 1) * w;
                if (frame == 3 && t < 0.5f && rng.Next(3) > 0) continue;   // le pied se dissipe
                Color c = rng.Next(4) == 0 ? FoamShade : Foam;
                if (frame == 3) c.a = 0.7f;
                PixelArt.Set(p, Mathf.RoundToInt(x), Mathf.RoundToInt(y), c);
            }

            return p;
        }

        /// <summary>
        /// La queue (8 images) : elle sort de l'eau et se dresse (0 à 4), reste en l'air en ruisselant (5), puis
        /// glisse dans l'eau tout droit (6 et 7). Elle ne bouge pas de côté.
        /// </summary>
        public static Color[,] Tail(int frame)
        {
            var p = new Color[50, 46];
            float[] roots = { -9f, -3f, 4f, 11f, 17f, 19f, 9f, -2f };
            float[] spans = { 15f, 17f, 19f, 20f, 21f, 21f, 21f, 20f };
            frame = Mathf.Clamp(frame, 0, 7);
            var root = new Vector2(25f, roots[frame]);
            Fluke(p, root, Vector2.up, Vector2.right, spans[frame], 2, true);
            for (int y = 2; y < root.y + 2; y++)
            {
                float half = 3f + (root.y - y) * 0.12f;
                for (int x = Mathf.RoundToInt(25 - half); x <= 25 + half; x++)
                {
                    float u = (x - 25f) / half;
                    PixelArt.Set(p, x, y, Tone(SkinTones, 0.75f - u * 0.4f - Mathf.Abs(u) * 0.3f));   // pédoncule
                }
            }

            Finish(p);
            if (frame == 4 || frame == 5 || frame == 6)
            {
                // Filets d'eau qui tombent du bord de la queue.
                var rng = new System.Random(5 + frame);
                for (int i = 0; i < 12; i++)
                {
                    int x = 6 + rng.Next(38);
                    for (int y = 6 + (int)root.y + rng.Next(8); y > 2; y -= 2)
                    {
                        if (y < 46 && p[x, y].a == 0f) p[x, y] = rng.Next(3) == 0 ? FoamShade : Foam;
                    }
                }
            }

            FoamLine(p, frame == 7 ? 4 : 10, frame == 7 ? 46 : 40, 0, 11 + frame, frame == 7 ? 6 : 3);
            return p;
        }

        private struct Pose
        {
            public Vector2 Tail, Head;
            public float Pectoral, Fluke;
        }

        private static readonly Pose[] BreachKeys =
        {
            new Pose { Tail = new Vector2(44f, -40f), Head = new Vector2(48f, 34f), Pectoral = 0.2f, Fluke = 0f },
            new Pose { Tail = new Vector2(42f, -18f), Head = new Vector2(50f, 66f), Pectoral = 0.3f, Fluke = 0f },
            new Pose { Tail = new Vector2(38f, -2f), Head = new Vector2(54f, 80f), Pectoral = 0.7f, Fluke = 0.6f },
            new Pose { Tail = new Vector2(34f, 10f), Head = new Vector2(58f, 90f), Pectoral = 1f, Fluke = 1.2f },
            new Pose { Tail = new Vector2(24f, 20f), Head = new Vector2(74f, 76f), Pectoral = 0.9f, Fluke = 1.2f },
            new Pose { Tail = new Vector2(16f, 22f), Head = new Vector2(86f, 48f), Pectoral = 0.8f, Fluke = 1.2f },
        };

        /// <summary>
        /// Le saut (6 images) : la tête perce l'eau, le corps jaillit, monte presque droit pectorales ouvertes, puis
        /// bascule et retombe sur le dos.
        /// </summary>
        public static Color[,] Breach(int frame)
        {
            var p = new Color[96, 96];
            Pose k = BreachKeys[Mathf.Clamp(frame, 0, BreachKeys.Length - 1)];
            DrawWhale(p, k.Tail, k.Head, 13f, frame >= 4 ? -1f : 1f, k.Pectoral, k.Fluke, 3);
            Finish(p);
            Drips(p, 900, 60 + frame, 4);
            float left = Mathf.Min(k.Tail.x, k.Head.x) - 14f, right = Mathf.Max(k.Tail.x, k.Head.x) + 14f;
            FoamLine(p, Mathf.Max(2, (int)left), Mathf.Min(93, (int)right), 1, 70 + frame, frame == 0 ? 8 : 5);
            return p;
        }

        /// <summary>La gerbe de la retombée (4 images) : elle jaillit, monte en colonne, retombe, puis s'étale en cercle.</summary>
        public static Color[,] Splash(int frame)
        {
            var p = new Color[96, 56];
            var rng = new System.Random(80 + frame);
            float[] heights = { 26f, 50f, 38f, 16f };
            float[] widths = { 22f, 30f, 42f, 46f };
            frame = Mathf.Clamp(frame, 0, 3);
            for (int i = 0; i < 1400; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI;
                float r = (float)rng.NextDouble();
                float x = 48 + Mathf.Cos(a) * r * widths[frame];
                float y = 3 + Mathf.Sin(a) * r * heights[frame] * (1f - Mathf.Abs(Mathf.Cos(a)) * 0.3f);
                if (frame >= 2 && r < 0.45f && y > 10) continue;   // le cœur retombe en premier
                Color c = rng.Next(5) == 0 ? FoamShade : Foam;
                if (frame == 3) c.a = 0.8f;
                PixelArt.Set(p, Mathf.RoundToInt(x), Mathf.RoundToInt(y), c);
            }

            FoamLine(p, 4, 92, 0, 90 + frame, 4);
            return p;
        }

        /// <summary>
        /// Une mouette de profil (3 images de vol : ailes hautes, à plat, basses), tournée vers la droite.
        /// <paramref name="big"/> : la même, vue à la longue-vue (deux fois et demie plus grande).
        /// </summary>
        public static Color[,] Gull(int frame, bool big)
        {
            float s = big ? 2.5f : 1f;
            int w = Mathf.RoundToInt(18 * s), h = Mathf.RoundToInt(14 * s);
            var p = new Color[w, h];
            Color white = C(0.97f, 0.97f, 0.96f), grey = C(0.66f, 0.70f, 0.76f), black = C(0.12f, 0.12f, 0.14f), beak = C(0.98f, 0.76f, 0.20f);
            float cy = h * 0.5f;
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float u = (x + 0.5f - 9f * s) / (6.5f * s), v = (y + 0.5f - cy) / (2.2f * s);
                    if (u * u + v * v <= 1f) p[x, y] = v < -0.2f ? C(0.86f, 0.88f, 0.90f) : white;
                }
            }

            Disc(p, new Vector2(14.5f * s, cy + 1f * s), 2.2f * s, white, 0);
            PixelArt.Set(p, Mathf.RoundToInt(15.5f * s), Mathf.RoundToInt(cy + 1.5f * s), black);
            for (int k = 0; k < Mathf.RoundToInt(2.5f * s); k++) PixelArt.Set(p, Mathf.RoundToInt(16.5f * s) + k, Mathf.RoundToInt(cy + 0.5f * s), beak);

            // Aile : de l'épaule vers le bout, levée, à plat ou baissée ; bout noir.
            float[] lifts = { 5.5f, 0.5f, -4.5f };
            float lift = lifts[Mathf.Clamp(frame, 0, 2)] * s;
            var shoulder = new Vector2(9.5f * s, cy + 0.5f * s);
            Vector2 tip = shoulder + new Vector2(-4f * s, lift);
            Vector2 elbow = Vector2.Lerp(shoulder, tip, 0.5f) + new Vector2(0f, lift > 0f ? 1.2f * s : -0.8f * s);
            for (float t = 0f; t <= 1f; t += 0.02f)
            {
                Vector2 q = t < 0.5f ? Vector2.Lerp(shoulder, elbow, t * 2f) : Vector2.Lerp(elbow, tip, (t - 0.5f) * 2f);
                Disc(p, q, Mathf.Lerp(1.6f * s, 0.6f * s, t), t > 0.78f ? black : grey, -100);
            }

            PixelArt.SelectiveOutline(p, C(0.24f, 0.26f, 0.30f), 0.5f);
            return p;
        }

        /// <summary>Une rafale : trait d'air pâle et courbe qui s'efface aux deux bouts (48×5).</summary>
        public static Color[,] Wind()
        {
            var p = new Color[48, 5];
            for (int x = 0; x < 48; x++)
            {
                float t = x / 47f;
                int y = Mathf.RoundToInt(2f + Mathf.Sin(t * Mathf.PI * 1.5f) * 1.6f);
                float a = Mathf.Sin(t * Mathf.PI) * 0.7f;
                p[x, y] = C(1f, 1f, 1f, Mathf.Round(a * 4f) / 4f);
            }

            return p;
        }

        /// <summary>Goutte de pluie en biais (3×10), plus claire en bas.</summary>
        public static Color[,] RainDrop()
        {
            var p = new Color[3, 10];
            for (int y = 0; y < 10; y++) p[y < 3 ? 2 : y < 7 ? 1 : 0, 9 - y] = C(1f, 1f, 1f, y < 3 ? 1f : 0.7f);
            return p;
        }

        /// <summary>Version vue du large : le même dessin réduit quatre fois.</summary>
        public static Color[,] Far(Color[,] near) => PixelArt.Downscale(near, 4, 0.3f);

        public const int LegendShadowFrames = 4;

        /// <summary>
        /// La première légende vue de nuit à la longue-vue (Tuna, murène géante) : seulement un long dos sombre qui ondule
        /// juste sous la surface, 240×44, pivot au milieu en bas (4 images d'ondulation). Ni tête ni queue : le corps se
        /// perd dans le noir aux deux bouts. Crête de la longue dorsale, marbrures, reflets de lune sur l'eau qu'il soulève.
        /// </summary>
        public static Color[,] LegendShadow(int frame)
        {
            const int w = 300, h = 56;
            var p = new Color[w, h];
            float phase = frame * Mathf.PI * 0.5f;
            Color black = C(0.00f, 0.01f, 0.02f), body = C(0.01f, 0.03f, 0.06f), mottle = C(0.05f, 0.09f, 0.14f), fin = C(0.01f, 0.02f, 0.04f);
            Color swell = C(0.20f, 0.30f, 0.48f), moon = C(0.78f, 0.86f, 0.98f), moonDim = C(0.46f, 0.56f, 0.74f);
            for (int x = 0; x < w; x++)
            {
                // Le corps se perd dans le noir aux deux bouts, en pointillé (on ne voit pas tout le poisson).
                float fade = Mathf.Clamp01(Mathf.Min(x, w - 1 - x) / 80f);
                float center = 24f + 7f * Mathf.Sin(x * 2f * Mathf.PI / 140f - phase);
                float half = 9f + 1.5f * Mathf.Sin(x * 0.045f + 1.3f);
                for (int y = 0; y < h; y++)
                {
                    float noise = ((x * 73 + y * 151 + frame * 37) % 97) / 97f;
                    if (noise > fade) continue;
                    float d = y + 0.5f - center;
                    Color c = Color.clear;
                    if (Mathf.Abs(d) <= half)
                    {
                        bool rim = Mathf.Abs(d) > half - 2f;
                        bool spot = !rim && ((x * 7 + y * 13 + x / 9 * 5) % 17 == 0 || (x * 3 + y * 11) % 23 == 0);
                        c = rim ? black : spot ? mottle : body;
                        c.a = rim ? 0.8f : 0.92f;
                    }
                    else if (d > half && d <= half + 3f && (x + frame) % 3 != 0)
                    {
                        c = fin;   // la longue dorsale, en crête dentelée sur tout le dos
                        c.a = 0.85f;
                    }
                    else if (d > half + 3f && d <= half + 4.5f)
                    {
                        c = swell;   // l'eau qu'il soulève, plus claire, épouse son dos
                        c.a = 0.55f;
                    }
                    else if (d < -half && d >= -half - 1.5f)
                    {
                        c = swell;
                        c.a = 0.3f;
                    }

                    if (d > half + 4.5f && d <= half + 6f && (x * 7 + frame * 13) % 11 < 2)
                    {
                        c = (x + y) % 2 == 0 ? moon : moonDim;   // reflets de lune sur la vague
                        c.a = 0.9f;
                    }

                    if (c.a > 0f) p[x, y] = c;
                }
            }

            return p;
        }
    }
}
