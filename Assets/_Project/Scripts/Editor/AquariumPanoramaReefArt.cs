using System;
using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage Grande Barrière en grande vitre : on part de la mangrove (racines-échasses qui plongent dans l'eau, vase,
    /// herbier), on traverse un jardin de corail serré (anémone du poisson-clown, coraux branchus, tables, gorgones), puis
    /// la passe de sable blanc, et on finit sur l'épave d'un hydravion couverte de coraux, posée sur un fond sombre. On ne
    /// voit que l'eau : le haut du dessin est coupé par <see cref="AquariumPanoramaArt.Frame"/>. 32 px par case.
    /// </summary>
    public static class AquariumPanoramaReefArt
    {
        private const float Surface = 76f;

        /// <summary>Hauteur de nage la plus haute, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        private const float MangroveEnd = 470f, ReefEnd = 1190f, PassEnd = 1480f;

        /// <summary>L'anémone du poisson-clown : son pied, en pixels.</summary>
        private const float AnemoneX = 700f;

        /// <summary>Le centre de l'anémone, en cases depuis le bord gauche et le bas de l'eau : les poissons-clowns s'y posent.</summary>
        public static Vector2 AnemoneSpot => new Vector2(AnemoneX / PixelsPerUnit, (WaterBottom - (Foot(AnemoneX) - 16f)) / PixelsPerUnit);

        // ---------- Relief ----------

        private static float Ground(float x)
        {
            if (x < MangroveEnd) return 258f + Mathf.Sin(x * 0.04f) * 3f + 6f * Smooth(300f, 460f, x);
            if (x < ReefEnd) return 266f + Mathf.Sin(x * 0.03f) * 2f;
            if (x < PassEnd) return 270f + Mathf.Sin(x * 0.017f) * 3f;
            return 270f + 12f * Smooth(PassEnd, PassEnd + 120f, x);
        }

        /// <summary>Pâtés de corail : le relief sous le jardin.</summary>
        private static float Bommies(float x)
        {
            float y = 999f;
            foreach ((float cx, float w, float h) in new[] { (540f, 60f, 40f), (640f, 50f, 26f), (790f, 80f, 58f), (900f, 46f, 30f), (1020f, 90f, 66f), (1130f, 54f, 34f) })
            {
                float d = (x - cx) / w;
                if (Mathf.Abs(d) < 1f) y = Mathf.Min(y, 266f - h * Mathf.Sqrt(1f - d * d) - Mathf.Sin(x * 0.3f) * 1.5f);
            }

            return y;
        }

        private static float Foot(float x) => Mathf.Min(Bommies(x), Ground(x)) + 3f;

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells)
        {
            float x = cells * PixelsPerUnit;
            return Mathf.Max(0f, (WaterBottom - Mathf.Min(Ground(x), Bommies(x), Plane(x))) / PixelsPerUnit);
        }

        // ---------- Eau ----------

        /// <summary>Couleur de l'eau, vers laquelle tirent les poissons éloignés.</summary>
        public static Color WaterTint(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.32f, 0.46f, 0.36f), C(0.16f, 0.62f, 0.70f), Smooth(420f, 560f, x)),
            C(0.12f, 0.48f, 0.72f), Smooth(1150f, 1300f, x)), C(0.06f, 0.20f, 0.40f), Smooth(1460f, 1600f, x));

        /// <summary>Lumière que le bassin jette sur le parquet.</summary>
        public static Color Light(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.62f, 0.74f, 0.48f), C(0.40f, 0.90f, 0.90f), Smooth(420f, 560f, x)),
            C(0.36f, 0.72f, 0.96f), Smooth(1150f, 1300f, x)), C(0.26f, 0.40f, 0.76f), Smooth(1460f, 1600f, x));

        private static Color WaterAt(float x, float y)
        {
            float t = Mathf.Clamp01((y - Surface) / (WaterBottom - Surface));
            Color mangrove = Color.Lerp(C(0.56f, 0.66f, 0.46f), C(0.24f, 0.30f, 0.20f), t);
            Color reef = Color.Lerp(C(0.40f, 0.86f, 0.88f), C(0.10f, 0.50f, 0.62f), t);
            Color pass = Color.Lerp(C(0.34f, 0.74f, 0.92f), C(0.08f, 0.38f, 0.66f), t);
            Color deep = Color.Lerp(C(0.14f, 0.36f, 0.62f), C(0.02f, 0.08f, 0.20f), Mathf.Pow(t, 0.8f));
            Color c = Color.Lerp(mangrove, reef, Smooth(420f, 560f, x));
            c = Color.Lerp(c, pass, Smooth(1150f, 1300f, x));
            return Color.Lerp(c, deep, Smooth(1460f, 1600f, x));
        }

        private static Color Water(int x, int y)
        {
            float t = (y - Surface) / (WaterBottom - Surface);
            Color c = Color.Lerp(WaterAt(x, Surface), WaterAt(x, WaterBottom), Step(t, 16, x, y));
            if (y < Surface + 3f) c = Color.Lerp(c, C(0.90f, 0.98f, 0.96f), (Surface + 3f - y) / 4f);
            if (x < MangroveEnd && Hash(x, y, 71) > 0.985f) c = Color.Lerp(c, C(0.70f, 0.66f, 0.50f), 0.4f);   // particules de vase
            else if (Hash(x, y, 72) > 0.994f) c = Color.Lerp(c, Color.white, 0.3f);
            return c;
        }

        // ---------- Fonds ----------

        private static Color Mud(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.46f, 0.38f, 0.26f), C(0.26f, 0.20f, 0.14f), Step(depth / 24f, 6, x, y));
            if (Hash(x / 2, y / 2, 73) > 0.9f) c = Darker(c, 0.82f);
            return Color.Lerp(c, WaterAt(x, y), 0.15f);
        }

        private static Color Sand(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.98f, 0.94f, 0.82f), C(0.72f, 0.66f, 0.56f), Step(depth / 18f, 6, x, y));
            if (depth < 4f && Mathf.Sin(x * 0.16f + Mathf.Sin(x * 0.02f) * 3f) > 0.86f) c = Darker(c, 0.9f);
            if (Hash(x, y, 74) > 0.95f) c = Hash(x, y, 75) > 0.5f ? C(0.96f, 0.70f, 0.72f) : Darker(c, 0.85f);   // débris de corail rose
            return Color.Lerp(c, WaterAt(x, y), 0.12f + Smooth(1460f, 1640f, x) * 0.55f);
        }

        private static Color Rock(int x, int y, float top)
        {
            float d = y - top;
            Color c = Color.Lerp(C(0.70f, 0.56f, 0.52f), C(0.36f, 0.28f, 0.30f), Step(d / 50f, 6, x, y));
            float n = Mathf.PerlinNoise(x * 0.09f, y * 0.09f);
            float m = Mathf.PerlinNoise(x * 0.03f + 5f, y * 0.03f);
            if (n > 0.74f) c = Color.Lerp(c, C(0.84f, 0.52f, 0.62f), 0.7f);           // corail encroûtant rose
            else if (n < 0.2f) c = Color.Lerp(c, C(0.56f, 0.46f, 0.62f), 0.7f);       // et mauve
            if (m < 0.32f) c = Darker(c, 0.7f);                                       // creux et surplombs
            else if (m > 0.7f) c = Darker(c, 1.12f);
            if (d < 2f) c = Darker(c, 1.2f);
            return Color.Lerp(c, WaterAt(x, y), 0.1f);
        }

        // ---------- L'hydravion ----------

        private const float PlaneLeft = 1570f, PlaneRight = 1860f, PlaneBelly = 266f, PlaneTop = 224f;

        private static float Plane(float x)
        {
            if (x < PlaneLeft || x > PlaneRight) return 999f;
            float t = (x - PlaneLeft) / (PlaneRight - PlaneLeft);
            float h = (PlaneBelly - PlaneTop) * Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow((t - 0.4f) / 0.6f, 2f))) * (t > 0.75f ? Mathf.Lerp(1f, 0.45f, (t - 0.75f) / 0.25f) : 1f);
            return PlaneBelly - h;
        }

        private static bool PlaneAt(int x, int y, out Color c)
        {
            c = default;
            float top = Plane(x);
            bool body = y >= top && y <= PlaneBelly;
            bool fin = x > 1810f && x < 1850f && y > 186f + (1850f - x) * 0.6f && y < top + 2f;                  // dérive
            bool pylon = x > 1680f && x < 1700f && y > 192f && y < top + 2f;                                      // mât de l'aile
            bool wing = x > 1620f && x < 1780f && y > 184f && y < 194f;                                           // aile vue de profil
            bool engine = x > 1648f && x < 1678f && y > 174f && y < 188f;                                         // moteur et hélice tordue
            bool blade = Mathf.Abs(x - 1646f - (y - 168f) * 0.4f) < 1.4f && y > 160f && y < 196f;
            if (!(body || fin || pylon || wing || engine || blade)) return false;

            float v = body ? Mathf.Clamp01((y - top) / Mathf.Max(1f, PlaneBelly - top)) : 0.4f;
            Color metal = Color.Lerp(C(0.70f, 0.72f, 0.66f), C(0.26f, 0.28f, 0.30f), Step(v, 5, x, y));
            bool edge = body && (y < top + 1.5f || y > PlaneBelly - 1.5f || Plane(x - 2) > y || Plane(x + 2) > y);
            if (edge || (wing && (y < 185f || y > 192f)) || (fin && x > 1847f)) metal = C(0.12f, 0.14f, 0.16f);
            if (blade) metal = C(0.24f, 0.24f, 0.24f);
            if (body && Mathf.Abs(y - (top + 10f)) < 3f && Mathf.Repeat(x, 18f) < 7f && x > 1600f && x < 1760f) metal = C(0.06f, 0.10f, 0.14f);   // hublots
            if (body && x < 1600f && y < top + 9f) metal = C(0.10f, 0.20f, 0.26f);                                // le cockpit
            float n = Mathf.PerlinNoise(x * 0.12f, y * 0.12f);
            if (n > 0.62f) metal = Color.Lerp(metal, C(0.56f, 0.36f, 0.22f), 0.6f);                               // rouille
            if (Hash(x / 2, y / 2, 76) > 0.93f) metal = Hash(x, y, 77) > 0.5f ? C(0.98f, 0.56f, 0.40f) : C(0.80f, 0.40f, 0.86f);   // coraux qui l'ont colonisé
            c = Color.Lerp(metal, WaterAt(x, y), 0.28f);
            return true;
        }

        // ---------- Le tableau ----------

        public static Color[,] Reef()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                float ground = Ground(x), bommie = Bommies(x);
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y, Light(x));
                    else if (y < Surface - 1f) c = Water(x, (int)Surface);
                    else if (PlaneAt(x, y, out Color plane)) c = plane;
                    else if (y > bommie) c = Rock(x, y, bommie);
                    else if (y > ground) c = x + Hash(x / 3, y / 3, 80) * 60f < MangroveEnd - 10f ? Mud(x, y, y - ground) : Sand(x, y, y - ground);
                    else c = Water(x, y);
                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Mangrove(p);
            Corals(p);
            return Frame(p, Light);
        }

        private static void Set(Color[,] p, float x, float y, Color c)
        {
            int px = Mathf.RoundToInt(x), top = Mathf.RoundToInt(y);
            if (px >= 0 && px < Width && top >= Surface - 1 && top < WaterBottom) p[px, Height - 1 - top] = Opaque(c);
        }

        /// <summary>Racines-échasses des palétuviers qui plongent de la surface dans la vase, huîtres collées dessus ; herbier.</summary>
        private static void Mangrove(Color[,] p)
        {
            for (int i = 0; i < 10; i++)
            {
                float top = 20f + i * 38f + Hash(i, 0, 78) * 16f, foot = top + (i % 3 == 0 ? -1f : 1f) * (30f + Hash(i, 1, 78) * 40f);
                float bend = (8f + Hash(i, 2, 78) * 14f) * (i % 3 == 0 ? -1f : 1f), w = 3.4f + Hash(i, 3, 78) * 1.8f;
                float bottom = Ground(foot) + 4f;
                for (float t = 0f; t <= 1f; t += 0.002f)
                {
                    float x = Mathf.Lerp(top, foot, t) + Mathf.Sin(t * Mathf.PI) * bend;
                    float y = Mathf.Lerp(Surface - 2f, bottom, t);
                    for (float k = -w; k <= w; k += 0.5f)
                    {
                        Color c = k < -w * 0.4f ? C(0.42f, 0.32f, 0.22f) : k > w * 0.4f ? C(0.20f, 0.14f, 0.10f) : C(0.32f, 0.24f, 0.16f);
                        if (y > 180f && y < 250f && Hash((int)(x + k), (int)y, 79) > 0.82f) c = C(0.78f, 0.74f, 0.66f);   // huîtres
                        Set(p, x + k, y, Color.Lerp(c, WaterAt(x, y), 0.15f + (y - Surface) / 700f));
                    }
                }
            }

            // Herbier : longues feuilles vertes qui ondulent, là où la vase devient sable.
            for (int i = 0; i < 46; i++)
            {
                float x = 150f + i * 7.3f + Hash(i, 4, 78) * 5f, h = 14f + Hash(i, 5, 78) * 26f, foot = Ground(x) + 2f;
                for (float u = 0f; u < h; u += 0.5f)
                {
                    Color c = Hash(i, 6, 78) > 0.5f ? C(0.36f, 0.62f, 0.26f) : C(0.26f, 0.48f, 0.20f);
                    Set(p, x + Mathf.Sin(u * 0.12f + i) * 2.5f * u / h, foot - u, Color.Lerp(c, WaterAt(x, foot - u), 0.15f));
                    Set(p, x + 1f + Mathf.Sin(u * 0.12f + i) * 2.5f * u / h, foot - u, Color.Lerp(Darker(c, 0.8f), WaterAt(x, foot - u), 0.15f));
                }
            }
        }

        private static readonly Color Pink = C(0.98f, 0.50f, 0.62f), Orange = C(1f, 0.60f, 0.26f), Purple = C(0.66f, 0.44f, 0.88f), Yellow = C(1f, 0.84f, 0.36f),
            Mint = C(0.50f, 0.84f, 0.70f), Red = C(0.90f, 0.28f, 0.28f), Blue = C(0.40f, 0.62f, 0.96f);

        private static void Stamp(Color[,] p, float w, float h, float cx, float foot, float blue, Action<VolumeCanvas> draw)
        {
            var cv = new VolumeCanvas(Mathf.CeilToInt(w), Mathf.CeilToInt(h));
            draw(cv);
            Color[,] s = cv.Finish(C(0.06f, 0.14f, 0.22f), 0.5f);
            int x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Height - 1 - Mathf.RoundToInt(foot);
            for (int x = 0; x < s.GetLength(0); x++)
            for (int y = 0; y < s.GetLength(1); y++)
            {
                int px = x0 + x, py = y0 + y, yTop = Height - 1 - py;
                if (s[x, y].a < 0.5f || px < 0 || px >= Width || yTop < Surface || yTop >= WaterBottom) continue;
                p[px, py] = Opaque(Color.Lerp(s[x, y], C(0.06f, 0.36f, 0.52f), blue));
            }
        }

        private static void Branch(Color[,] p, float x, float h, Color c, float blue = 0.04f) => Stamp(p, h * 1.4f, h * 1.25f, x, Foot(x), blue, cv => VolumeAquariumTankArt.Branching(cv, h * 0.7f, h * 1.2f, h, c));
        private static void Dome(Color[,] p, float x, float r, Color c, float blue = 0.04f) => Stamp(p, r * 2.6f, r * 1.8f, x, Foot(x) + 1f, blue, cv => VolumeAquariumTankArt.Brain(cv, r * 1.3f, r * 1.2f, r, c));
        private static void Fan(Color[,] p, float x, float r, Color c, float blue = 0.04f) => Stamp(p, r * 2.4f, r * 2.3f, x, Foot(x), blue, cv => VolumeAquariumTankArt.SeaFan(cv, r * 1.2f, r * 2.2f, r, c));
        private static void Tubes(Color[,] p, float x, float k, Color c, float blue = 0.04f) => Stamp(p, 44f * k, 48f * k, x, Foot(x), blue, cv => VolumeAquariumTankArt.Sponges(cv, 22f * k, 45f * k, c, k));
        private static void Plate(Color[,] p, float x, float w, Color c, float blue = 0.04f) => Stamp(p, w * 2.2f, 26f, x, Foot(x), blue, cv => VolumeAquariumTankArt.Table(cv, w * 1.1f, 24f, w, c));
        private static void Flower(Color[,] p, float x, Color c, float k = 1f) => Stamp(p, 56f * k, 36f * k, x, Foot(x), 0.03f, cv => VolumeAquariumTankArt.Anemone(cv, 28f * k, 34f * k, c));

        private static void Corals(Color[,] p)
        {
            // Bord du récif, encore dans les herbiers.
            Dome(p, 500f, 12f, Mint); Branch(p, 528f, 26f, Yellow); Fan(p, 560f, 22f, Purple);

            // Le jardin de corail : serré, de toutes les couleurs, l'anémone au milieu.
            Plate(p, 600f, 34f, Mint); Branch(p, 640f, 34f, Blue); Dome(p, 668f, 14f, Orange);
            Flower(p, AnemoneX, C(0.98f, 0.66f, 0.82f), 1.4f);
            Branch(p, 742f, 30f, Pink); Fan(p, 776f, 30f, Red); Tubes(p, 808f, 0.8f, Yellow); Plate(p, 840f, 40f, Purple);
            Dome(p, 880f, 16f, Mint); Branch(p, 912f, 36f, Orange); Flower(p, 944f, Yellow);
            Fan(p, 980f, 34f, Purple); Branch(p, 1010f, 28f, Blue); Dome(p, 1044f, 18f, Pink); Plate(p, 1078f, 36f, Orange);
            Tubes(p, 1110f, 0.9f, Red); Branch(p, 1140f, 30f, Mint); Fan(p, 1170f, 24f, Pink);

            // Sur la passe : quelques têtes de corail isolées.
            Dome(p, 1260f, 10f, Yellow, 0.1f); Branch(p, 1380f, 22f, Purple, 0.14f);

            // L'hydravion : gorgones et éponges qui ont poussé autour, fouets de mer.
            Fan(p, 1540f, 28f, Orange, 0.34f); Tubes(p, 1600f, 0.7f, Yellow, 0.34f); Fan(p, 1880f, 34f, Red, 0.38f); Tubes(p, 1904f, 0.6f, Purple, 0.4f);
            foreach (float x in new[] { 1700f, 1740f, 1790f })
            {
                float foot = Plane(x);
                for (float u = 0f; u < 30f; u++) Set(p, x + Mathf.Sin(u * 0.15f) * 3f, foot - u, Color.Lerp(C(0.98f, 0.80f, 0.30f), WaterAt(x, foot - u), 0.35f));
            }
        }
    }
}
