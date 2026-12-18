using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage de l'aquarium en une seule grande vitre vue de face : elle prend presque toute la hauteur de l'écran
    /// et défile quand on la longe ; le milieu change en marchant, chaque espèce reste dans le sien. Maldives : récif peu
    /// profond, tombant, grand bleu. 32 px par case, y compté depuis le haut pendant le dessin.
    /// </summary>
    public static class AquariumPanoramaArt
    {
        public const int Width = 1920;
        public const int Height = 360;
        internal const int WaterTop = 12, WaterBottom = 288;

        /// <summary>
        /// Les décors se dessinent de WaterTop à WaterBottom, puis la vitre n'en montre que le bas : l'eau, jamais le ciel.
        /// Le haut du dessin (Lift pixels) est coupé, et le sol devant la vitre gagne d'autant.
        /// </summary>
        internal const int Lift = 60;

        /// <summary>Bas de la vitre dans le tableau final : en dessous, le rebord et le parquet.</summary>
        internal const int GlassBottom = WaterBottom - Lift;

        /// <summary>Hauteur d'eau visible derrière la vitre, en cases.</summary>
        public const float WindowWater = (GlassBottom - WaterTop) / (float)PixelsPerUnit;

        /// <summary>Hauteur du parquet et du rebord sous la vitre, en cases.</summary>
        public const float WindowBase = (Height - GlassBottom) / (float)PixelsPerUnit;

        /// <summary>Coupe le haut d'un décor dessiné de WaterTop à WaterBottom et l'encadre : cadre en haut, rebord et parquet en bas.</summary>
        internal static Color[,] Frame(Color[,] drawn, Func<float, Color> light)
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    p[x, Height - 1 - y] = y < WaterTop || y >= GlassBottom ? Opaque(Room(x, y, light(x))) : drawn[x, Height - 1 - (y + Lift)];
                }
            }

            return p;
        }

        internal static Color C(float r, float g, float b) => new Color(r, g, b, 1f);
        internal static Color Opaque(Color c) => new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), 1f);

        internal static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 73856093 ^ y * 19349663 ^ seed * 83492791;
                h = (h << 13) ^ h;
                return ((h * (h * h * 15731 + 789221) + 1376312589) & 0x7fffffff) / 2147483647f;
            }
        }

        private static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
        internal static float Dither(int x, int y) => (Bayer[(x & 3) + (y & 3) * 4] + 0.5f) / 16f;

        internal static float Step(float t, int steps, int x, int y)
        {
            float level = Mathf.Clamp01(t) * steps;
            return (Mathf.Floor(level) + (level - Mathf.Floor(level) > Dither(x, y) ? 1f : 0f)) / steps;
        }

        internal static float Smooth(float a, float b, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, x));

        // ---------- Relief ----------

        /// <summary>Le fond du lagon, puis le tombant qui plonge sous le bord de la vitre.</summary>
        private static float Ground(float x)
        {
            float sand = 250f - Mathf.Sin(x * 0.017f) * 7f - Mathf.Sin(x * 0.051f + 1f) * 2.5f;
            float shelf = 34f * Mathf.Exp(-Mathf.Pow((x - 690f) / 95f, 2f));
            float drop = 150f * Smooth(740f, 1080f, x) + 9f * Mathf.Sin(x * 0.06f) * Smooth(700f, 800f, x);
            return sand - shelf + drop;
        }

        /// <summary>Hauteur du relief à cette distance du bord gauche, en cases au-dessus du bas de l'eau (0 : le fond plonge hors de la vitre).</summary>
        public static float GroundHeight(float cells) => Mathf.Max(0f, (WaterBottom - Ground(cells * PixelsPerUnit)) / PixelsPerUnit);

        /// <summary>Pâtés de corail posés sur le sable.</summary>
        private static float Bommies(float x)
        {
            float y = 999f;
            foreach ((float cx, float w, float h) in new[] { (84f, 92f, 78f), (196f, 46f, 34f), (418f, 78f, 62f), (500f, 40f, 30f) })
            {
                float u = (x - cx) / w;
                if (Mathf.Abs(u) < 1f) y = Mathf.Min(y, 262f - h * Mathf.Pow(1f - u * u, 0.6f) + Mathf.Sin(x * 0.19f + cx) * 2.4f);
            }

            return y;
        }

        private static bool IsRock(float x, float y, out float top)
        {
            top = Bommies(x);
            if (y > top && y < Ground(x) + 1f + Mathf.Sin(x * 0.4f)) return true;   // le sable monte sur le pied des pâtés
            top = Ground(x) + Mathf.Sin(x * 0.23f) * 1.6f;
            return x > 590f && y > top + Mathf.Max(0f, (676f - x) * 0.62f + Mathf.Sin(x * 0.31f) * 2f);   // le sable s'amincit, la roche affleure
        }

        // ---------- Eau ----------

        private static Color Water(int x, int y)
        {
            float blue = Smooth(560f, 1240f, x);
            float t = (y - WaterTop) / (float)(WaterBottom - WaterTop);
            float s = Step(t, 16, x, y);
            Color shallow = s < 0.5f ? Color.Lerp(C(0.56f, 0.93f, 0.93f), C(0.28f, 0.78f, 0.86f), s * 2f) : Color.Lerp(C(0.28f, 0.78f, 0.86f), C(0.14f, 0.58f, 0.76f), s * 2f - 1f);
            Color deep = s < 0.45f ? Color.Lerp(C(0.24f, 0.68f, 0.86f), C(0.06f, 0.34f, 0.64f), s / 0.45f) : Color.Lerp(C(0.06f, 0.34f, 0.64f), C(0.02f, 0.08f, 0.24f), (s - 0.45f) / 0.55f);
            Color water = Color.Lerp(shallow, deep, Step(blue, 24, x, y + 1));

            // Lointains : pâtés de corail noyés dans la brume bleue, derrière le récif.
            float far = 222f - 26f * Mathf.Exp(-Mathf.Pow((x - 290f) / 60f, 2f)) - 34f * Mathf.Exp(-Mathf.Pow((x - 590f) / 80f, 2f)) - 5f * Mathf.Sin(x * 0.05f) + 120f * Smooth(660f, 900f, x);
            if (y > far) water = Color.Lerp(water, C(0.12f, 0.50f, 0.70f), Hash(x / 3, y / 3, 41) > 0.9f ? 0.3f : 0.5f);

            // Rayons obliques, plus longs dans le grand bleu.
            float band = Mathf.Repeat(x + y * 0.46f, 168f), width = 24f + (int)(x / 168f) % 3 * 10f;
            if (band < width)
            {
                float strength = Mathf.Clamp01(Mathf.Min(band, width - band) / 8f) * (1f - t * Mathf.Lerp(1.15f, 0.92f, blue)) * 0.30f;
                if (strength > Dither(x, y) * 0.22f) water = Color.Lerp(water, C(0.90f, 1f, 1f), strength);
            }

            // Au loin dans le bleu, un grand banc en spirale.
            if (x > 1250 && x < 1620)
            {
                for (int i = 0; i < 64; i++)
                {
                    float a = i * 0.71f, r = 22f + (i % 11) * 6.4f;
                    float fx = 1430f + Mathf.Cos(a) * r * 1.8f, fy = 128f + Mathf.Sin(a) * r * 0.66f;
                    float dx = (x - fx) * (Mathf.Sin(a) > 0f ? 1f : -1f), dy = y - fy;
                    if (dx * dx / 16f + dy * dy / 2.6f < 1f || (dx > 3f && dx < 6f && Mathf.Abs(dy) < (dx - 2.5f) * 0.7f)) return Color.Lerp(water, C(0.04f, 0.20f, 0.44f), 0.5f);
                }
            }

            // La surface, vue d'en dessous.
            float ripple = WaterTop + 5f + Mathf.Sin(x * 0.09f) * 1.6f + Mathf.Sin(x * 0.037f) * 2f;
            if (y < ripple) return Color.Lerp(water, Color.white, 0.55f);
            return y < ripple + 2.5f ? Color.Lerp(water, Color.white, 0.25f) : water;
        }

        private static Color Sand(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.98f, 0.95f, 0.84f), C(0.84f, 0.84f, 0.74f), Step(depth / 40f, 6, x, y));
            if (depth < 1.6f) return Color.Lerp(c, Color.white, 0.5f);
            if (Mathf.Repeat(depth + Mathf.Sin(x * 0.06f) * 2.2f, 8f) < 1.1f) c = Darker(c, 0.90f);
            float h = Hash(x, y, 9);
            return h > 0.965f ? Darker(c, 0.82f) : h < 0.02f ? C(1f, 1f, 0.97f) : c;
        }

        /// <summary>Roche vivante : blocs bombés, encroûtés de couleurs sur le dessus, de plus en plus bleus en descendant.</summary>
        private static Color Rock(int x, int y, float top)
        {
            const float cell = 21f;
            int gx0 = Mathf.FloorToInt(x / cell), gy0 = Mathf.FloorToInt(y / cell), id = 0;
            float d1 = 999f, d2 = 999f, sx = 0f, sy = 0f;
            for (int gx = gx0 - 1; gx <= gx0 + 1; gx++)
            {
                for (int gy = gy0 - 1; gy <= gy0 + 1; gy++)
                {
                    float px = (gx + 0.1f + Hash(gx, gy, 31) * 0.8f) * cell, py = (gy + 0.1f + Hash(gx, gy, 32) * 0.8f) * cell;
                    float d = Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py) * 1.3f);
                    if (d < d1) { d2 = d1; d1 = d; sx = px; sy = py; id = gx * 7919 + gy; }
                    else if (d < d2) d2 = d;
                }
            }

            float tone = Hash(id, 0, 33);
            Color c = tone < 0.2f ? C(0.52f, 0.47f, 0.56f) : tone < 0.4f ? C(0.43f, 0.52f, 0.54f) : tone < 0.5f ? C(0.56f, 0.51f, 0.50f) : C(0.46f, 0.49f, 0.57f);
            float side = ((x - sx) + (y - sy) * 1.3f) / cell + d1 / cell * 0.4f;
            c = Darker(c, side < -0.35f ? 1.22f : side < 0f ? 1.08f : side > 0.6f ? 0.72f : side > 0.3f ? 0.86f : 1f);
            if (d2 - d1 < 1.2f) c = Darker(c, 0.82f);
            float depth = y - top;
            if (depth < 4f + Hash(x / 4, 0, 11) * 4f) c = Hash(x / 9, 1, 12) < 0.4f ? C(0.92f, 0.54f, 0.64f) : Hash(x / 9, 1, 12) < 0.75f ? C(0.50f, 0.76f, 0.56f) : C(0.96f, 0.72f, 0.40f);
            if (depth < 1.5f) c = Color.Lerp(c, Color.white, 0.25f);
            if (Hash(x / 2, y / 2, 35) > 0.965f) c = Darker(c, 0.62f);
            float sink = Mathf.Clamp01((y - 190f) / 110f) * Smooth(700f, 1000f, x) * 0.75f + Smooth(660f, 1060f, x) * 0.22f;
            return Color.Lerp(c, C(0.04f, 0.17f, 0.38f), Step(sink, 10, x, y));
        }

        // ---------- Salle ----------

        private static Color AtollLight(float x) => Color.Lerp(C(0.36f, 0.86f, 0.90f), C(0.12f, 0.46f, 0.80f), Smooth(560f, 1240f, x));

        private static Color Room(int x, int y) => Room(x, y, AtollLight(x));

        /// <summary>Le cadre et le parquet, éclairés par la couleur du bassin à cet endroit.</summary>
        internal static Color Room(int x, int y, Color light)
        {
            if (y < WaterTop) return y >= WaterTop - 3 ? C(0.78f, 0.60f, 0.28f) : y >= WaterTop - 5 ? C(0.34f, 0.24f, 0.10f) : C(0.09f, 0.11f, 0.17f);
            if (y < GlassBottom + 3) return C(0.96f, 0.80f, 0.44f);
            if (y < GlassBottom + 5) return C(0.36f, 0.25f, 0.10f);
            if (y < GlassBottom + 18)
            {
                // Rebord de bois sombre où courent des vagues de laiton.
                Color wood = Color.Lerp(C(0.24f, 0.17f, 0.15f), light, 0.10f);
                float wave = Mathf.Abs(y - (GlassBottom + 11f) - Mathf.Sin(x * 0.13f) * 2.4f);
                return wave < 0.9f ? C(0.82f, 0.64f, 0.32f) : y == GlassBottom + 5 ? Color.Lerp(wood, Color.white, 0.25f) : wood;
            }

            // Parquet de teck ciré qui reflète la lumière du bassin.
            int v = y - GlassBottom - 18;
            if (v < 2) return C(0.07f, 0.06f, 0.08f);
            int row = v / 11, along = x + row * 47;
            Color c = Color.Lerp(C(0.25f, 0.17f, 0.14f), C(0.32f, 0.22f, 0.17f), Hash(along / 96, row, 5));
            if (v % 11 == 0 || along % 96 == 0) c = C(0.15f, 0.10f, 0.09f);
            else if (Mathf.PerlinNoise(x * 0.05f, y * 0.9f) > 0.64f) c = Darker(c, 0.88f);
            float glow = Step(Mathf.Pow(Mathf.Clamp01(1f - v / 62f), 1.1f), 8, x, y);
            c = Color.Lerp(c, light, glow * 0.50f);
            float shimmer = Mathf.Sin(x * 0.05f + Mathf.Sin(y * 0.4f + x * 0.013f) * 2.4f);
            return shimmer > 0.84f ? Color.Lerp(c, Color.Lerp(light, Color.white, 0.5f), 0.34f * glow + 0.05f) : c;
        }

        public static Color[,] Atoll()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y);
                    else if (IsRock(x, y, out float top)) c = Rock(x, y, top);
                    else if (y > Ground(x) && x < 690f) c = Sand(x, y, y - Ground(x));
                    else c = Water(x, y);
                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Corals(p);
            return Frame(p, AtollLight);
        }

        // ---------- Coraux ----------

        private static readonly Color Pink = C(0.98f, 0.50f, 0.62f), Orange = C(1f, 0.60f, 0.26f), Purple = C(0.66f, 0.44f, 0.88f), Yellow = C(1f, 0.84f, 0.36f), Mint = C(0.50f, 0.84f, 0.70f), Red = C(0.90f, 0.28f, 0.28f);

        private static void Stamp(Color[,] p, float w, float h, float cx, float foot, float blue, Action<VolumeCanvas> draw)
        {
            var cv = new VolumeCanvas(Mathf.CeilToInt(w), Mathf.CeilToInt(h));
            draw(cv);
            Color[,] s = cv.Finish(C(0.06f, 0.14f, 0.22f), 0.5f);
            int x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Height - 1 - Mathf.RoundToInt(foot);
            for (int x = 0; x < s.GetLength(0); x++)
            {
                for (int y = 0; y < s.GetLength(1); y++)
                {
                    int px = x0 + x, py = y0 + y, yTop = Height - 1 - py;
                    if (s[x, y].a < 0.5f || px < 0 || px >= Width || yTop < WaterTop || yTop >= WaterBottom) continue;
                    p[px, py] = Opaque(Color.Lerp(s[x, y], C(0.06f, 0.28f, 0.52f), blue));
                }
            }
        }

        private static float Foot(float x) => Mathf.Min(Bommies(x), Ground(x)) + 4f;
        private static void Branch(Color[,] p, float x, float h, Color c, float blue = 0.05f) => Stamp(p, h * 1.4f, h * 1.25f, x, Foot(x), blue, cv => VolumeAquariumTankArt.Branching(cv, h * 0.7f, h * 1.2f, h, c));
        private static void Dome(Color[,] p, float x, float r, Color c, float blue = 0.05f) => Stamp(p, r * 2.6f, r * 1.8f, x, Foot(x) + 1f, blue, cv => VolumeAquariumTankArt.Brain(cv, r * 1.3f, r * 1.2f, r, c));
        private static void Fan(Color[,] p, float x, float r, Color c, float blue = 0.05f) => Stamp(p, r * 2.4f, r * 2.3f, x, Foot(x), blue, cv => VolumeAquariumTankArt.SeaFan(cv, r * 1.2f, r * 2.2f, r, c));
        private static void Tubes(Color[,] p, float x, float k, Color c, float blue = 0.05f) => Stamp(p, 44f * k, 48f * k, x, Foot(x), blue, cv => VolumeAquariumTankArt.Sponges(cv, 22f * k, 45f * k, c, k));
        private static void Plate(Color[,] p, float x, float w, Color c, float blue = 0.05f) => Stamp(p, w * 2.2f, 26f, x, Foot(x), blue, cv => VolumeAquariumTankArt.Table(cv, w * 1.1f, 24f, w, c));
        private static void Flower(Color[,] p, float x, Color c) => Stamp(p, 56f, 36f, x, Foot(x), 0.04f, cv => VolumeAquariumTankArt.Anemone(cv, 28f, 34f, c));

        private static void Corals(Color[,] p)
        {
            // Le jardin de corail.
            Plate(p, 52f, 36f, Mint); Branch(p, 96f, 40f, Pink); Dome(p, 138f, 15f, Orange); Fan(p, 20f, 22f, Purple);
            Branch(p, 188f, 28f, Yellow); Dome(p, 222f, 11f, Purple); Tubes(p, 168f, 0.7f, Red);
            Flower(p, 262f, C(1f, 0.70f, 0.40f)); Dome(p, 318f, 13f, Mint);
            Branch(p, 384f, 34f, Orange); Plate(p, 430f, 40f, Pink); Fan(p, 470f, 26f, Red); Tubes(p, 352f, 0.8f, Yellow);
            Dome(p, 506f, 15f, Yellow); Branch(p, 546f, 24f, Purple); Flower(p, 584f, Pink);

            // Le haut du tombant, puis ses gorgones qui bleuissent.
            Branch(p, 634f, 42f, Pink, 0.06f); Plate(p, 684f, 42f, Mint, 0.08f); Dome(p, 722f, 16f, Orange, 0.10f);
            Fan(p, 752f, 32f, Purple, 0.12f); Tubes(p, 786f, 0.9f, Yellow, 0.16f); Branch(p, 812f, 30f, Orange, 0.22f);
            Fan(p, 846f, 28f, Red, 0.28f); Dome(p, 872f, 13f, Pink, 0.34f); Fan(p, 898f, 24f, Purple, 0.42f);

            // Trou de la murène dans la roche du tombant.
            for (int x = 716; x < 760; x++)
            {
                for (int y = 238; y < 264; y++)
                {
                    float d = Mathf.Pow((x - 738f) / 20f, 2f) + Mathf.Pow((y - 251f) / 11f, 2f);
                    if (d < 1f) p[x, Height - 1 - y] = d > 0.8f ? C(0.10f, 0.17f, 0.26f) : C(0.03f, 0.06f, 0.11f);
                }
            }
        }

        // ---------- Géants et vitre ----------

        /// <summary>Double un dessin en gardant des contours nets (Scale2x) : pour les géants du grand bleu.</summary>
        public static Color[,] Double(Color[,] s)
        {
            int w = s.GetLength(0), h = s.GetLength(1);
            Color At(int x, int y) => x < 0 || y < 0 || x >= w || y >= h ? Color.clear : s[x, y];
            bool Same(Color a, Color b) => a.a < 0.5f && b.a < 0.5f || (a.a >= 0.5f && b.a >= 0.5f && Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 0.10f);
            var r = new Color[w * 2, h * 2];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    Color e = At(x, y), up = At(x, y + 1), down = At(x, y - 1), left = At(x - 1, y), right = At(x + 1, y);
                    bool open = !Same(up, down) && !Same(left, right);
                    r[x * 2, y * 2 + 1] = open && Same(left, up) ? left : e;
                    r[x * 2 + 1, y * 2 + 1] = open && Same(up, right) ? right : e;
                    r[x * 2, y * 2] = open && Same(left, down) ? left : e;
                    r[x * 2 + 1, y * 2] = open && Same(down, right) ? right : e;
                }
            }

            return r;
        }

        /// <summary>
        /// Ce qui passe devant les poissons, sur fond transparent : reflets obliques très légers, montants de laiton, cadre du
        /// haut et rebord du bas.
        /// </summary>
        public static Color[,] Glass(Func<float, Color> light = null)
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < GlassBottom + 18; y++)
                {
                    Color c = Color.clear;
                    if (y < WaterTop || y >= GlassBottom) c = Opaque(light != null ? Room(x, y, light(x)) : Room(x, y));
                    else
                    {
                        float r = Mathf.Repeat(x + y * 0.8f + 60f, 480f);
                        int m = x % 480;
                        if (m < 6) c = m == 0 || m == 5 ? C(0.30f, 0.20f, 0.09f) : m < 3 ? C(0.90f, 0.72f, 0.36f) : C(0.66f, 0.49f, 0.22f);
                        else if (r < 24f || (r > 33f && r < 38f)) c = new Color(1f, 1f, 1f, 0.07f);
                    }

                    p[x, Height - 1 - y] = c;
                }
            }

            return p;
        }

        /// <summary>Rayon de lumière oblique, de la surface au fond, qui s'éteint en descendant (glisse lentement en jeu).</summary>
        public static Color[,] Ray(int h = 204)
        {
            const int w = 168;
            var p = new Color[w, h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float across = Mathf.Abs(x - 26f - y * 0.44f);
                    float alpha = across < 7f ? 0.20f : across < 13f ? 0.12f : across < 18f ? 0.05f : 0f;
                    if (alpha > 0f) p[x, y] = new Color(0.88f, 1f, 1f, alpha * Step(Mathf.Pow(y / (float)h, 1.2f), 8, x, y));
                }
            }

            return p;
        }
    }
}
