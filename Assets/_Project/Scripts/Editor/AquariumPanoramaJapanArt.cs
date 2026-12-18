using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage Japon en grande vitre : d'abord le bassin d'un jardin (galets, lanterne de pierre, dessous des nénuphars),
    /// fermé par un mur de pierres sèches ; puis la côte rocheuse (kombu, oursins, un torii vermillon planté dans l'eau,
    /// le trou de la murène), le large, et les abysses au bout (falaise noire, calmars lucioles qui brillent). On ne voit
    /// que l'eau : le haut du dessin est coupé par <see cref="AquariumPanoramaArt.Frame"/>. 32 px par case, y depuis le haut.
    /// </summary>
    public static class AquariumPanoramaJapanArt
    {
        /// <summary>La surface, juste sous le cadre de la vitre.</summary>
        private const float Surface = 76f;

        /// <summary>Hauteur de nage la plus haute, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        private const float WallLeft = 382f, WallRight = 424f, ToriiX = 880f, CliffX = 1820f;

        /// <summary>Trou de la murène, dans le gros rocher de la côte.</summary>
        private static readonly Vector2 HoleCenter = new Vector2(1040f, 234f), HoleRadius = new Vector2(16f, 10f);

        /// <summary>Où la murène sort la tête de son trou, en cases depuis le bord gauche et le bas de l'eau.</summary>
        public static Vector2 HoleSpot => new Vector2((HoleCenter.x + HoleRadius.x * 0.4f) / PixelsPerUnit, (WaterBottom - HoleCenter.y) / PixelsPerUnit);

        // ---------- Relief ----------

        private static float Rocks(float x)
        {
            if (x < WallRight || x > 1170f) return 999f;
            float boulders = 244f - 18f * Mathf.Abs(Mathf.Sin(x * 0.021f)) - 7f * Mathf.Sin(x * 0.057f + 1f);
            float big = 46f * Mathf.Exp(-Mathf.Pow((x - 1042f) / 52f, 2f)) + 30f * Mathf.Exp(-Mathf.Pow((x - 540f) / 60f, 2f));
            float clear = 34f * Mathf.Exp(-Mathf.Pow((x - ToriiX) / 70f, 2f));   // le sable dégagé au pied du torii
            return boulders - big + clear;
        }

        private static float Ground(float x)
        {
            if (x < WallLeft) return 262f + Mathf.Sin(x * 0.05f) * 2f;                       // fond du bassin
            if (x < WallRight) return Surface;                                                  // le mur
            float sand = 262f + 16f * Smooth(1150f, 1500f, x) + Mathf.Sin(x * 0.03f) * 2f;
            float cliff = 170f * Smooth(CliffX - 40f, CliffX + 60f, x);                          // la falaise des abysses
            return Mathf.Min(sand - cliff, Rocks(x));
        }

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells) => Mathf.Max(0f, (WaterBottom - Ground(cells * PixelsPerUnit)) / PixelsPerUnit);

        // ---------- Eau ----------

        /// <summary>Couleur de l'eau, vers laquelle tirent les poissons éloignés.</summary>
        public static Color WaterTint(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.30f, 0.44f, 0.30f), C(0.18f, 0.40f, 0.44f), Smooth(380f, 440f, x)),
            C(0.12f, 0.30f, 0.50f), Smooth(1150f, 1350f, x)), C(0.03f, 0.06f, 0.16f), Smooth(1450f, 1650f, x));

        /// <summary>Lumière que le bassin jette sur le parquet.</summary>
        public static Color Light(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.56f, 0.76f, 0.44f), C(0.40f, 0.74f, 0.74f), Smooth(380f, 440f, x)),
            C(0.30f, 0.56f, 0.86f), Smooth(1150f, 1350f, x)), C(0.20f, 0.26f, 0.56f), Smooth(1450f, 1650f, x));

        private static Color WaterAt(float x, float y)
        {
            float t = Mathf.Clamp01((y - Surface) / (WaterBottom - Surface));
            Color pond = Color.Lerp(C(0.52f, 0.68f, 0.44f), C(0.20f, 0.30f, 0.18f), t);
            Color coast = Color.Lerp(C(0.40f, 0.70f, 0.70f), C(0.10f, 0.28f, 0.32f), t);
            Color open = Color.Lerp(C(0.30f, 0.58f, 0.82f), C(0.06f, 0.18f, 0.40f), t);
            Color abyss = Color.Lerp(C(0.08f, 0.16f, 0.34f), C(0.01f, 0.02f, 0.06f), Mathf.Pow(t, 0.6f));
            Color c = Color.Lerp(pond, coast, Smooth(380f, 440f, x));
            c = Color.Lerp(c, open, Smooth(1150f, 1350f, x));
            return Color.Lerp(c, abyss, Smooth(1450f, 1650f, x));
        }

        private static Color Water(int x, int y)
        {
            float t = (y - Surface) / (WaterBottom - Surface);
            Color c = Color.Lerp(WaterAt(x, Surface), WaterAt(x, WaterBottom), Step(t, 16, x, y));
            if (y < Surface + 3f) c = Color.Lerp(c, C(0.86f, 0.96f, 0.96f), (Surface + 3f - y) / 4f * (1f - Smooth(1450f, 1650f, x) * 0.7f));   // le miroir de la surface
            if (Hash(x, y, 51) > 0.993f) c = Color.Lerp(c, C(0.86f, 0.92f, 0.96f), 0.3f);   // neige marine

            // Les calmars lucioles : des points bleus qui brillent dans les abysses.
            float deep = Smooth(1480f, 1700f, x);
            if (deep > 0f)
            {
                float h = Hash(x / 3, y / 3, 52);
                if (h > 1f - 0.006f * deep) c = C(0.50f, 0.86f, 1f);
                else if (Hash((x + 1) / 3, (y + 1) / 3, 52) > 1f - 0.006f * deep) c = Color.Lerp(c, C(0.30f, 0.60f, 1f), 0.4f);
            }

            return c;
        }

        // ---------- Fond ----------

        private static Color Pebbles(int x, int y)
        {
            float cell = 8f;
            int gx = Mathf.FloorToInt(x / cell), gy = Mathf.FloorToInt((y + (gx % 2) * 4) / cell);
            float h = Hash(gx, gy, 53);
            Color c = h > 0.7f ? C(0.62f, 0.58f, 0.50f) : h > 0.4f ? C(0.40f, 0.40f, 0.38f) : C(0.26f, 0.26f, 0.24f);
            float fx = Mathf.Repeat(x, cell) - cell * 0.5f, fy = Mathf.Repeat(y + (gx % 2) * 4, cell) - cell * 0.5f;
            if (fx * fx + fy * fy > 15f) c = Darker(c, 0.6f);
            else if (fx + fy < -3f) c = Darker(c, 1.2f);
            return Color.Lerp(c, WaterAt(x, y), 0.15f);
        }

        /// <summary>Mur de pierres sèches (ishigaki) : gros blocs de granite aux joints sombres, mousse en haut.</summary>
        private static Color Wall(int x, int y)
        {
            int row = (y - 70) / 22, shift = (row % 2) * 13;
            float u = Mathf.Repeat(x + shift, 26f), v = Mathf.Repeat(y - 70, 22f);
            Color c = Color.Lerp(C(0.56f, 0.54f, 0.50f), C(0.40f, 0.40f, 0.38f), Hash((x + shift) / 26, row, 54));
            if (u < 1.5f || v < 1.5f) c = C(0.14f, 0.14f, 0.14f);
            else if (u < 4f || v < 4f) c = Darker(c, 1.15f);
            else if (u > 22f || v > 18f) c = Darker(c, 0.8f);
            if (y < Surface + 18f && Hash(x, y / 2, 55) > 0.4f) c = Color.Lerp(c, C(0.30f, 0.46f, 0.20f), 0.6f);   // mousse
            return Color.Lerp(c, WaterAt(x, y), 0.12f);
        }

        private static Color Rock(int x, int y, float top)
        {
            float d = y - top;
            Color c = Color.Lerp(C(0.40f, 0.36f, 0.34f), C(0.16f, 0.15f, 0.16f), Step(d / 40f, 6, x, y));
            float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
            if (n > 0.66f) c = Darker(c, 1.15f);
            else if (n < 0.3f) c = Darker(c, 0.8f);
            if (d < 3f) c = Hash(x / 3, 0, 56) > 0.5f ? C(0.70f, 0.40f, 0.46f) : C(0.50f, 0.56f, 0.30f);   // algues encroûtantes
            return Color.Lerp(c, WaterAt(x, y), 0.15f);
        }

        private static Color Sand(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.82f, 0.76f, 0.60f), C(0.48f, 0.44f, 0.38f), Step(depth / 22f, 6, x, y));
            if (Mathf.Sin(x * 0.18f + Mathf.Sin(x * 0.02f) * 3f) > 0.9f && depth < 4f) c = Darker(c, 0.88f);   // rides
            if (Hash(x, y, 57) > 0.96f) c = Darker(c, 0.8f);
            return Color.Lerp(c, WaterAt(x, y), 0.15f + Smooth(1200f, 1700f, x) * 0.6f);
        }

        /// <summary>La falaise des abysses : roche presque noire, éclairée par endroits par les lucioles.</summary>
        private static Color Cliff(int x, int y)
        {
            Color c = Color.Lerp(C(0.10f, 0.12f, 0.18f), C(0.03f, 0.04f, 0.07f), Mathf.PerlinNoise(x * 0.05f, y * 0.05f));
            if (Mathf.PerlinNoise(x * 0.11f + 3f, y * 0.11f) > 0.7f) c = C(0.16f, 0.20f, 0.30f);
            if (Hash(x / 2, y / 2, 58) > 0.995f) c = C(0.50f, 0.86f, 1f);
            return c;
        }

        // ---------- Le tableau ----------

        public static Color[,] Japan()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                float ground = Ground(x), rocks = Rocks(x);
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y, Light(x));
                    else if (y < Surface - 1f) c = Water(x, (int)Surface);
                    else if (x >= WallLeft && x < WallRight) c = Wall(x, y);
                    else if (y > ground)
                    {
                        if (x < WallLeft) c = Pebbles(x, y);
                        else if (y > rocks) c = Rock(x, y, rocks);
                        else if (x > CliffX - 60f && ground < 250f) c = Cliff(x, y);
                        else c = Sand(x, y, y - ground);
                    }
                    else c = Water(x, y);
                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Details(p);
            return Frame(p, Light);
        }

        private static void Set(Color[,] p, float x, float y, Color c)
        {
            int px = Mathf.RoundToInt(x), top = Mathf.RoundToInt(y);
            if (px >= 0 && px < Width && top >= WaterTop && top < WaterBottom) p[px, Height - 1 - top] = Opaque(c);
        }

        private static void Box(Color[,] p, float x0, float y0, float x1, float y1, Color c)
        {
            for (float x = x0; x <= x1; x++) for (float y = y0; y <= y1; y++) Set(p, x, y, c);
        }

        private static void Details(Color[,] p)
        {
            // Bassin : dessous des nénuphars (disques sombres fendus) et leurs tiges, lanterne de pierre, herbes.
            foreach ((float cx, float r) in new[] { (46f, 22f), (128f, 16f), (214f, 26f), (318f, 18f) })
            {
                for (float x = cx - r; x <= cx + r; x++)
                for (float y = Surface; y < Surface + 5f; y++)
                    if (Mathf.Abs(x - cx - r * 0.3f) > 1.5f || y < Surface + 1f) Set(p, x, y, y < Surface + 2f ? C(0.20f, 0.34f, 0.14f) : C(0.30f, 0.46f, 0.20f));
                for (float y = Surface + 5f; y < 262f; y++) Set(p, cx + Mathf.Sin(y * 0.05f + cx) * 3f, y, Color.Lerp(C(0.34f, 0.48f, 0.22f), WaterAt(cx, y), 0.3f));
            }

            Set(p, 214f, Surface - 1f, C(0.98f, 0.70f, 0.80f));   // une fleur de lotus à peine vue d'en dessous
            float lx = 286f, foot = 262f;
            Color stone = C(0.62f, 0.60f, 0.54f), dark = C(0.36f, 0.35f, 0.32f);
            Box(p, lx - 16f, foot - 6f, lx + 16f, foot, dark);                        // socle
            Box(p, lx - 5f, foot - 40f, lx + 5f, foot - 6f, stone);                    // fût
            Box(p, lx - 14f, foot - 50f, lx + 14f, foot - 40f, stone);                 // plateau
            Box(p, lx - 10f, foot - 68f, lx + 10f, foot - 50f, stone);                 // foyer
            Box(p, lx - 5f, foot - 64f, lx + 5f, foot - 54f, C(0.98f, 0.82f, 0.46f));  // la lumière du foyer
            for (int k = 0; k < 10; k++) Box(p, lx - 22f + k * 1.2f, foot - 74f + k, lx + 22f - k * 1.2f, foot - 74f + k, k < 2 ? dark : stone);   // toit
            Box(p, lx - 3f, foot - 82f, lx + 3f, foot - 74f, stone);                    // bouton
            for (int i = 0; i < 9; i++)
            {
                float gx = 20f + i * 39f + Hash(i, 0, 59) * 12f, h = 16f + Hash(i, 1, 59) * 22f;
                for (float u = 0f; u < h; u++) Set(p, gx + Mathf.Sin(u * 0.2f + i) * 2f * u / h, 262f - u, C(0.30f, 0.50f, 0.22f));
            }

            // Côte : kombu (longues lanières brunes) accroché aux rochers, oursins, étoiles.
            foreach (float x in new[] { 452f, 478f, 512f, 566f, 598f, 640f, 688f, 724f, 1092f, 1130f })
            {
                float foot0 = Mathf.Min(Rocks(x), Ground(x)), h = foot0 - Surface - 8f - Hash((int)x, 2, 60) * 50f;
                for (float u = 0f; u < h; u += 0.5f)
                {
                    float bx = x + Mathf.Sin(u * 0.045f + x) * 8f * u / h, w = u < 8f ? 0.8f : 3.2f;
                    for (float k = -w; k <= w; k += 0.5f) Set(p, bx + k, foot0 - u, Color.Lerp(k < -1f ? C(0.56f, 0.46f, 0.20f) : C(0.40f, 0.32f, 0.14f), WaterAt(x, foot0 - u), 0.25f));
                }
            }

            foreach (float x in new[] { 470f, 530f, 610f, 760f, 990f, 1110f, 1150f })
            {
                float y = Mathf.Min(Rocks(x), Ground(x)) - 3f;
                for (int a = 0; a < 16; a++) { float ang = a * 0.3927f, r = 7f; for (float s = 0f; s < r; s += 0.5f) Set(p, x + Mathf.Cos(ang) * s, y - Mathf.Abs(Mathf.Sin(ang)) * s * 0.8f, C(0.30f, 0.10f, 0.26f)); }
                Box(p, x - 3f, y - 3f, x + 3f, y + 1f, C(0.46f, 0.16f, 0.40f));
            }

            // Le torii vermillon planté dans l'eau : deux piliers, le linteau, coquillages en bas.
            Color red = C(0.86f, 0.24f, 0.14f), redDark = C(0.58f, 0.14f, 0.08f), black = C(0.10f, 0.08f, 0.08f);
            foreach (float px in new[] { ToriiX - 70f, ToriiX + 70f })
            {
                for (float y = Surface; y < 266f; y++)
                for (float k = -8f; k <= 8f; k++)
                {
                    Color c = y > 250f ? black : k < -4f ? Darker(red, 1.15f) : k > 4f ? redDark : red;
                    if (y > 200f && y < 250f && Hash((int)(px + k), (int)y, 61) > 0.7f) c = Color.Lerp(c, C(0.80f, 0.78f, 0.70f), 0.6f);   // bernacles
                    Set(p, px + k, y, Color.Lerp(c, WaterAt(px, y), 0.10f + (y - Surface) / 900f));
                }

                Box(p, px - 14f, 262f, px + 14f, 268f, C(0.50f, 0.48f, 0.44f));   // pierre d'assise
            }

            for (float x = ToriiX - 92f; x <= ToriiX + 92f; x++)
            for (float y = 118f; y < 130f; y++)
                Set(p, x, y, Color.Lerp(y < 121f ? Darker(red, 1.15f) : y > 127f ? redDark : red, WaterAt(x, y), 0.12f));
            Box(p, ToriiX - 6f, 96f, ToriiX + 6f, 118f, Color.Lerp(redDark, WaterAt(ToriiX, 104f), 0.12f));   // la plaque centrale
            Box(p, ToriiX - 4f, 100f, ToriiX + 4f, 114f, Color.Lerp(black, WaterAt(ToriiX, 104f), 0.12f));

            // Trou de la murène dans le gros rocher.
            for (float x = HoleCenter.x - HoleRadius.x; x <= HoleCenter.x + HoleRadius.x; x++)
            for (float y = HoleCenter.y - HoleRadius.y; y <= HoleCenter.y + HoleRadius.y; y++)
            {
                float d = Mathf.Pow((x - HoleCenter.x) / HoleRadius.x, 2f) + Mathf.Pow((y - HoleCenter.y) / HoleRadius.y, 2f);
                if (d < 1f) Set(p, x, y, d > 0.75f ? C(0.12f, 0.12f, 0.14f) : C(0.03f, 0.04f, 0.06f));
            }

            // Abysses : quelques éponges pâles et gorgones sur la falaise, une carcasse de calmar luminescent.
            foreach ((float x, float h) in new[] { (1560f, 30f), (1640f, 22f), (1700f, 38f), (1860f, 26f), (1900f, 34f) })
            {
                float y0 = Ground(x);
                for (float u = 0f; u < h; u++)
                {
                    float spread = u / h * 10f;
                    for (int b = -2; b <= 2; b++) Set(p, x + b * spread * 0.5f + Mathf.Sin(u * 0.3f + b) * 1.5f, y0 - u, Color.Lerp(C(0.70f, 0.40f, 0.30f), WaterAt(x, y0 - u), 0.45f));
                }
            }
        }
    }
}
