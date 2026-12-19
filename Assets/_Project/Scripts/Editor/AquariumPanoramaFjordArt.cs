using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage des fjords de Norvège en grande vitre : on part du quai du village (pilotis couverts de moules et d'anémones
    /// blanches, casier à homards pendu à sa corde), on traverse la forêt de laminaires (oursins verts, étoiles de mer), on
    /// longe la paroi du fjord et son récif de coraux d'eau froide (une crevasse où se cache le loup de mer), et on finit
    /// au grand fond, dans la neige marine, sur un champ de plumes de mer. On ne voit que l'eau. 32 px par case.
    /// </summary>
    public static class AquariumPanoramaFjordArt
    {
        private const float Surface = 76f;

        /// <summary>Hauteur de nage la plus haute, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        private const float QuayEnd = 460f, KelpEnd = 1080f, WallEnd = 1480f;

        /// <summary>La crevasse du loup de mer, en pixels.</summary>
        private const float CreviceX = 1400f, CreviceY = 196f;

        /// <summary>La crevasse, en cases depuis le bord gauche et le bas de l'eau : le loup de mer y sort la tête.</summary>
        public static Vector2 HoleSpot => new Vector2(CreviceX / PixelsPerUnit, (WaterBottom - CreviceY) / PixelsPerUnit);

        // ---------- Relief ----------

        private static float Ground(float x)
        {
            if (x < QuayEnd) return 264f + Mathf.Sin(x * 0.04f) * 2f;
            if (x < KelpEnd) return 258f - 10f * Mathf.Sin((x - QuayEnd) / (KelpEnd - QuayEnd) * Mathf.PI) + Mathf.Sin(x * 0.07f) * 3f;
            if (x < WallEnd) return Mathf.Lerp(262f, 276f, Smooth(KelpEnd, WallEnd, x)) + Mathf.Sin(x * 0.05f) * 3f;
            return 280f + Mathf.Sin(x * 0.02f) * 2f;
        }

        /// <summary>Gros blocs dans les laminaires et au pied de la paroi.</summary>
        private static float Boulders(float x)
        {
            float y = 999f;
            foreach ((float cx, float w, float h) in new[] { (540f, 40f, 26f), (700f, 56f, 34f), (880f, 44f, 22f), (1010f, 60f, 30f), (1250f, 70f, 46f), (1360f, 50f, 30f) })
            {
                float d = (x - cx) / w;
                if (Mathf.Abs(d) < 1f) y = Mathf.Min(y, Ground(cx) + 2f - h * Mathf.Sqrt(1f - d * d));
            }

            return y;
        }

        private static float Foot(float x) => Mathf.Min(Ground(x), Boulders(x));

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells)
        {
            float x = cells * PixelsPerUnit;
            return Mathf.Max(0f, (WaterBottom - Foot(x)) / PixelsPerUnit);
        }

        // ---------- Eau ----------

        public static Color WaterTint(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.22f, 0.42f, 0.40f), C(0.18f, 0.40f, 0.36f), Smooth(400f, 540f, x)),
            C(0.12f, 0.30f, 0.36f), Smooth(1040f, 1180f, x)), C(0.04f, 0.12f, 0.22f), Smooth(1440f, 1600f, x));

        public static Color Light(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.48f, 0.76f, 0.72f), C(0.44f, 0.74f, 0.60f), Smooth(400f, 540f, x)),
            C(0.34f, 0.60f, 0.70f), Smooth(1040f, 1180f, x)), C(0.24f, 0.36f, 0.58f), Smooth(1440f, 1600f, x));

        private static Color WaterAt(float x, float y)
        {
            float t = Mathf.Clamp01((y - Surface) / (WaterBottom - Surface));
            Color quay = Color.Lerp(C(0.42f, 0.70f, 0.66f), C(0.12f, 0.30f, 0.32f), t);
            Color kelp = Color.Lerp(C(0.40f, 0.66f, 0.56f), C(0.10f, 0.26f, 0.24f), t);
            Color wall = Color.Lerp(C(0.30f, 0.54f, 0.62f), C(0.06f, 0.16f, 0.24f), t);
            Color deep = Color.Lerp(C(0.12f, 0.28f, 0.44f), C(0.01f, 0.04f, 0.10f), Mathf.Pow(t, 0.8f));
            Color c = Color.Lerp(quay, kelp, Smooth(400f, 540f, x));
            c = Color.Lerp(c, wall, Smooth(1040f, 1180f, x));
            return Color.Lerp(c, deep, Smooth(1440f, 1600f, x));
        }

        private static Color Water(int x, int y)
        {
            float t = (y - Surface) / (WaterBottom - Surface);
            Color c = Color.Lerp(WaterAt(x, Surface), WaterAt(x, WaterBottom), Step(t, 16, x, y));
            if (y < Surface + 3f) c = Color.Lerp(c, C(0.86f, 0.98f, 0.96f), (Surface + 3f - y) / 4f);
            float snow = Mathf.Lerp(0.994f, 0.982f, Smooth(1400f, 1700f, x));                           // neige marine
            if (Hash(x, y, 121) > snow) c = Color.Lerp(c, C(0.90f, 0.94f, 0.90f), 0.35f);
            return c;
        }

        // ---------- Fonds ----------

        private static Color Gravel(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.60f, 0.58f, 0.52f), C(0.30f, 0.30f, 0.30f), Step(depth / 20f, 6, x, y));
            if (Hash(x / 2, y / 2, 122) > 0.8f) c = Hash(x, y, 123) > 0.5f ? Darker(c, 0.7f) : Darker(c, 1.15f);
            if (depth < 2f && Hash(x / 3, 0, 124) > 0.85f) c = C(0.92f, 0.90f, 0.84f);            // coquilles
            return Color.Lerp(c, WaterAt(x, y), 0.14f);
        }

        private static Color Silt(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.36f, 0.34f, 0.30f), C(0.16f, 0.16f, 0.16f), Step(depth / 16f, 6, x, y));
            if (Hash(x / 2, y / 2, 125) > 0.92f) c = Darker(c, 0.8f);
            return Color.Lerp(c, WaterAt(x, y), 0.35f);
        }

        private static Color Rock(int x, int y, float top)
        {
            float d = y - top;
            Color c = Color.Lerp(C(0.46f, 0.46f, 0.48f), C(0.20f, 0.20f, 0.24f), Step(d / 40f, 6, x, y));
            float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
            if (n > 0.7f) c = Color.Lerp(c, C(0.84f, 0.46f, 0.54f), 0.6f);                        // algues calcaires roses
            if (d < 2f) c = Darker(c, 1.2f);
            return Color.Lerp(c, WaterAt(x, y), 0.14f);
        }

        // ---------- La paroi du fjord ----------

        private static float WallTop(float x) => 96f + 30f * Mathf.Sin(x * 0.011f) + 12f * Mathf.Sin(x * 0.037f);

        private static bool WallAt(int x, int y, out Color c)
        {
            c = default;
            float fade = Smooth(1040f, 1130f, x) * (1f - Smooth(1460f, 1540f, x));
            if (fade <= 0.05f || y < WallTop(x)) return false;
            float ledge = Mathf.Repeat(y + Mathf.Sin(x * 0.05f) * 6f, 46f);
            Color rock = Color.Lerp(C(0.24f, 0.26f, 0.30f), C(0.12f, 0.14f, 0.18f), Mathf.PerlinNoise(x * 0.03f, y * 0.06f));
            if (ledge < 2f) rock = Darker(rock, 1.2f);                                               // corniches
            else if (ledge < 5f) rock = Darker(rock, 0.82f);
            float crevice = new Vector2((x - CreviceX) / 22f, (y - CreviceY) / 9f).magnitude;
            if (crevice < 1f) rock = C(0.02f, 0.03f, 0.05f);
            else if (crevice < 1.25f) rock = Darker(rock, 0.6f);
            c = Color.Lerp(WaterAt(x, y), rock, 0.8f * fade);
            return true;
        }

        // ---------- Le tableau ----------

        public static Color[,] Fjord()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                float ground = Ground(x), boulder = Boulders(x);
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y, Light(x));
                    else if (y < Surface - 1f) c = Water(x, (int)Surface);
                    else if (y > boulder) c = Rock(x, y, boulder);
                    else if (y > ground) c = x < 1420f + Hash(x / 3, y / 3, 126) * 60f ? Gravel(x, y, y - ground) : Silt(x, y, y - ground);
                    else if (WallAt(x, y, out Color wall)) c = wall;
                    else c = Water(x, y);
                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Quay(p);
            Kelp(p);
            ColdCorals(p);
            Deep(p);
            return Frame(p, Light);
        }

        private static void Set(Color[,] p, float x, float y, Color c)
        {
            int px = Mathf.RoundToInt(x), top = Mathf.RoundToInt(y);
            if (px >= 0 && px < Width && top >= Surface - 1 && top < WaterBottom) p[px, Height - 1 - top] = Opaque(c);
        }

        private static void Disc(Color[,] p, float cx, float cy, float r, Color c, float blend = 0.12f)
        {
            for (float dx = -r; dx <= r; dx++)
            for (float dy = -r; dy <= r; dy++)
                if (dx * dx + dy * dy <= r * r) Set(p, cx + dx, cy + dy, Color.Lerp(dy < -r * 0.3f ? Darker(c, 1.2f) : dy > r * 0.4f ? Darker(c, 0.75f) : c, WaterAt(cx, cy), blend));
        }

        /// <summary>Le quai : pilotis couverts de moules en bas, d'anémones blanches plus haut ; un casier à homards.</summary>
        private static void Quay(Color[,] p)
        {
            foreach (float px in new[] { 50f, 150f, 250f, 350f, 440f })
            {
                float foot = Ground(px) + 3f;
                for (float y = Surface - 1f; y < foot; y++)
                for (float k = 0f; k < 12f; k++)
                {
                    Color wood = k < 3f ? C(0.44f, 0.36f, 0.26f) : k > 9f ? C(0.18f, 0.14f, 0.10f) : C(0.30f, 0.24f, 0.18f);
                    if (y > 170f && Hash((int)(px + k) / 2, (int)y / 3, 127) > 0.35f) wood = Hash((int)(px + k), (int)y, 128) > 0.3f ? C(0.12f, 0.14f, 0.22f) : C(0.30f, 0.36f, 0.50f);   // moules
                    else if (y > 120f && y < 170f && Hash((int)(px + k) / 4, (int)y / 4, 129) > 0.88f) wood = C(0.94f, 0.92f, 0.86f);   // anémones blanches
                    Set(p, px + k, y, Color.Lerp(wood, WaterAt(px, y), 0.12f + (y - Surface) / 900f));
                }
            }

            // Casier à homards pendu entre deux pieux.
            for (float y = Surface; y < 150f; y++) Set(p, 200f, y, Color.Lerp(C(0.80f, 0.70f, 0.40f), WaterAt(200f, y), 0.2f));
            for (float x = 176f; x <= 224f; x++)
            {
                float q = (x - 200f) / 24f, top = 158f - 8f * (1f - q * q);
                for (float y = top; y <= 182f; y++)
                {
                    bool frame = y < top + 1.5f || y > 180f || x < 178f || x > 222f;
                    bool mesh = Mathf.Repeat(x + y, 6f) < 1f || Mathf.Repeat(x - y, 6f) < 1f;
                    if (frame) Set(p, x, y, Color.Lerp(C(0.30f, 0.22f, 0.14f), WaterAt(x, y), 0.15f));
                    else if (mesh) Set(p, x, y, Color.Lerp(C(0.10f, 0.40f, 0.26f), WaterAt(x, y), 0.3f));
                }
            }

            // Une étoile de mer et des oursins sur les galets.
            foreach (float x in new[] { 110f, 300f, 400f }) Disc(p, x, Ground(x) - 3f, 4f, C(0.36f, 0.56f, 0.30f));
        }

        /// <summary>Forêt de laminaires : stipe raide, grande lame qui flotte au bout ; oursins verts, étoiles de mer.</summary>
        private static void Kelp(Color[,] p)
        {
            for (int i = 0; i < 22; i++)
            {
                float x = QuayEnd + 20f + i * 27f + Hash(i, 0, 130) * 14f, foot = Foot(x) + 2f, h = 70f + Hash(i, 1, 130) * 90f;
                float lean = (Hash(i, 2, 130) - 0.5f) * 30f;
                Color stipe = C(0.50f, 0.40f, 0.20f), blade = Hash(i, 3, 130) > 0.5f ? C(0.56f, 0.46f, 0.18f) : C(0.44f, 0.38f, 0.16f);
                for (float u = 0f; u < h; u++)
                {
                    float t = u / h, x0 = x + lean * t * t;
                    float y = foot - u;
                    if (t < 0.55f) { Set(p, x0, y, Color.Lerp(stipe, WaterAt(x0, y), 0.15f)); Set(p, x0 + 1f, y, Color.Lerp(Darker(stipe, 0.8f), WaterAt(x0, y), 0.15f)); }
                    else
                    {
                        float w = 9f * Mathf.Sin((t - 0.55f) / 0.45f * Mathf.PI) + 2f;
                        for (float k = -w; k <= w; k++)
                        {
                            float sway = Mathf.Sin(u * 0.08f + i) * 4f;
                            Color c = Mathf.Abs(Mathf.Repeat(k + u * 0.3f, 7f)) < 1f ? Darker(blade, 0.75f) : k < 0f ? Darker(blade, 1.12f) : blade;   // lanières
                            Set(p, x0 + k + sway, y, Color.Lerp(c, WaterAt(x0, y), 0.15f + (1f - t) * 0.1f));
                        }
                    }
                }
            }

            foreach (float x in new[] { 520f, 610f, 760f, 830f, 950f, 1040f }) Disc(p, x, Foot(x) - 3f, 4f, C(0.40f, 0.60f, 0.30f));   // oursins
            foreach (float x in new[] { 580f, 900f, 1150f })                                                                   // étoiles de mer
            {
                float g = Foot(x) - 1f;
                for (int a = 0; a < 5; a++)
                    for (float u = 0f; u < 7f; u++)
                    {
                        float ang = a * Mathf.PI * 0.4f - Mathf.PI / 2f;
                        Set(p, x + Mathf.Cos(ang) * u, g + Mathf.Sin(ang) * u * 0.4f, Color.Lerp(C(0.96f, 0.50f, 0.22f), WaterAt(x, g), 0.12f));
                    }
            }
        }

        /// <summary>Récif de coraux d'eau froide sur les corniches de la paroi : buissons blancs et orangés, gorgones rouges.</summary>
        private static void ColdCorals(Color[,] p)
        {
            for (int i = 0; i < 22; i++)
            {
                float x = 1110f + i * 16f + Hash(i, 0, 131) * 10f;
                float y = Mathf.Max(WallTop(x) + 20f, 140f + Mathf.Floor(Hash(i, 1, 131) * 3f) * 46f - Mathf.Sin(x * 0.05f) * 6f);
                if (i % 4 == 3) y = Foot(x) + 1f;
                Color c = Hash(i, 2, 131) > 0.45f ? C(0.96f, 0.94f, 0.88f) : C(1f, 0.62f, 0.36f);
                Bush(p, x, y, 16f + Hash(i, 3, 131) * 14f, c, i);
            }

            foreach (float x in new[] { 1180f, 1420f })                                                                           // gorgones rouges
            {
                float foot = Foot(x) + 1f;
                for (int b = 0; b < 9; b++)
                {
                    float a = -Mathf.PI / 2f + (b - 4) * 0.16f;
                    for (float u = 0f; u < 34f; u++) Set(p, x + Mathf.Cos(a) * u * 0.9f, foot + Mathf.Sin(a) * u, Color.Lerp(C(0.82f, 0.18f, 0.20f), WaterAt(x, foot - u), 0.25f));
                }
            }
        }

        private static void Bush(Color[,] p, float x, float foot, float h, Color c, int seed)
        {
            for (int b = 0; b < 6; b++)
            {
                float a = -Mathf.PI / 2f + (Hash(seed, b, 132) - 0.5f) * 1.6f, len = h * (0.6f + Hash(seed, b + 7, 132) * 0.4f);
                float bx = x, by = foot;
                for (float u = 0f; u < len; u++)
                {
                    a += (Hash(seed, (int)u + b * 31, 133) - 0.5f) * 0.3f;
                    bx += Mathf.Cos(a); by += Mathf.Sin(a);
                    Set(p, bx, by, Color.Lerp(u < 2f ? Darker(c, 0.8f) : c, WaterAt(bx, by), 0.2f));
                    if ((int)u % 3 == 2) Set(p, bx + 1f, by, Color.Lerp(Darker(c, 1.1f), WaterAt(bx, by), 0.2f));
                }
            }
        }

        /// <summary>Le grand fond : plumes de mer dressées dans la vase, ophiures, blocs tombés de la paroi.</summary>
        private static void Deep(Color[,] p)
        {
            for (int i = 0; i < 14; i++)
            {
                float x = 1500f + i * 29f + Hash(i, 0, 134) * 16f, foot = Ground(x) + 2f, h = 24f + Hash(i, 1, 134) * 22f;
                Color c = Hash(i, 2, 134) > 0.5f ? C(0.98f, 0.66f, 0.40f) : C(0.92f, 0.88f, 0.80f);
                for (float u = 0f; u < h; u++)
                {
                    Set(p, x, foot - u, Color.Lerp(Darker(c, 0.8f), WaterAt(x, foot - u), 0.3f));
                    if (u > 6f && (int)u % 2 == 0)
                    {
                        float w = 5f * Mathf.Sin((u - 6f) / (h - 6f) * Mathf.PI);
                        for (float k = 1f; k <= w; k++) { Set(p, x - k, foot - u - k * 0.5f, Color.Lerp(c, WaterAt(x, foot - u), 0.3f)); Set(p, x + k, foot - u - k * 0.5f, Color.Lerp(c, WaterAt(x, foot - u), 0.3f)); }
                    }
                }
            }

            foreach (float x in new[] { 1560f, 1700f, 1840f })                                                                    // ophiures
            {
                float g = Ground(x) - 1f;
                for (int a = 0; a < 5; a++)
                    for (float u = 0f; u < 9f; u++)
                    {
                        float ang = a * Mathf.PI * 0.4f + Mathf.Sin(u * 0.5f) * 0.3f;
                        Set(p, x + Mathf.Cos(ang) * u, g + Mathf.Sin(ang) * u * 0.3f, Color.Lerp(C(0.70f, 0.58f, 0.62f), WaterAt(x, g), 0.3f));
                    }
            }

            foreach ((float bx, float r) in new[] { (1620f, 14f), (1900f, 22f) })                                               // blocs tombés
            {
                float foot = Ground(bx) + 3f;
                for (float dx = -r * 1.2f; dx <= r * 1.2f; dx++)
                for (float dy = -r; dy <= 0f; dy++)
                    if (dx * dx / (r * r * 1.44f) + dy * dy / (r * r) < 1f)
                        Set(p, bx + dx, foot + dy, Color.Lerp(dy < -r * 0.5f ? C(0.30f, 0.32f, 0.36f) : C(0.16f, 0.18f, 0.22f), WaterAt(bx, foot), 0.4f));
            }
        }
    }
}
