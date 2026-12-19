using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage de la baie d'Ha Long en grande vitre : on part de la vasière des palétuviers (talus de vase où se posent les
    /// périophtalmes, pneumatophores), on passe sous le village flottant (dessous des radeaux, bidons, cordes, une cage
    /// d'élevage en filet), on longe le pied d'un piton calcaire percé d'une arche, et on finit au large, sur un herbier où
    /// repose la vieille ancre d'une jonque. On ne voit que l'eau, émeraude. 32 px par case.
    /// </summary>
    public static class AquariumPanoramaHaLongArt
    {
        private const float Surface = 76f;

        /// <summary>Hauteur de nage la plus haute, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        private const float MudEnd = 420f, VillageEnd = 1000f, KarstEnd = 1440f;
        private const float PillarLeft = 1040f, PillarRight = 1330f, ArchLeft = 1130f, ArchRight = 1240f, ArchTop = 176f;

        // ---------- Relief ----------

        private static float Ground(float x)
        {
            if (x < MudEnd) return Mathf.Lerp(172f, 264f, Smooth(40f, 360f, x)) + Mathf.Sin(x * 0.06f) * 2f;   // le talus de vase
            if (x < KarstEnd) return 266f + Mathf.Sin(x * 0.03f) * 2f;
            return 268f + Mathf.Sin(x * 0.02f) * 3f;
        }

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells)
        {
            float x = cells * PixelsPerUnit;
            return Mathf.Max(0f, (WaterBottom - Mathf.Min(Ground(x), Anchor(x))) / PixelsPerUnit);
        }

        /// <summary>Le haut du talus, où se posent les périophtalmes : en cases depuis le bord gauche et le bas de l'eau.</summary>
        public static Vector2 BankSpot => new Vector2(110f / PixelsPerUnit, (WaterBottom - Ground(110f)) / PixelsPerUnit);

        // ---------- Eau ----------

        public static Color WaterTint(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.36f, 0.48f, 0.34f), C(0.20f, 0.52f, 0.46f), Smooth(360f, 520f, x)),
            C(0.18f, 0.54f, 0.50f), Smooth(960f, 1100f, x)), C(0.12f, 0.40f, 0.46f), Smooth(1400f, 1560f, x));

        public static Color Light(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.66f, 0.74f, 0.50f), C(0.46f, 0.86f, 0.74f), Smooth(360f, 520f, x)),
            C(0.44f, 0.88f, 0.80f), Smooth(960f, 1100f, x)), C(0.36f, 0.70f, 0.78f), Smooth(1400f, 1560f, x));

        private static Color WaterAt(float x, float y)
        {
            float t = Mathf.Clamp01((y - Surface) / (WaterBottom - Surface));
            Color mud = Color.Lerp(C(0.60f, 0.66f, 0.46f), C(0.28f, 0.32f, 0.22f), t);
            Color bay = Color.Lerp(C(0.44f, 0.84f, 0.70f), C(0.12f, 0.42f, 0.40f), t);
            Color open = Color.Lerp(C(0.36f, 0.76f, 0.74f), C(0.06f, 0.26f, 0.34f), t);
            Color c = Color.Lerp(mud, bay, Smooth(360f, 520f, x));
            return Color.Lerp(c, open, Smooth(1400f, 1560f, x));
        }

        private static Color Water(int x, int y)
        {
            float t = (y - Surface) / (WaterBottom - Surface);
            Color c = Color.Lerp(WaterAt(x, Surface), WaterAt(x, WaterBottom), Step(t, 16, x, y));
            if (y < Surface + 3f) c = Color.Lerp(c, C(0.90f, 1f, 0.92f), (Surface + 3f - y) / 4f);
            if (x < MudEnd && Hash(x, y, 101) > 0.985f) c = Color.Lerp(c, C(0.66f, 0.62f, 0.44f), 0.4f);
            else if (Hash(x, y, 102) > 0.993f) c = Color.Lerp(c, Color.white, 0.3f);
            return c;
        }

        // ---------- Fonds ----------

        private static Color Mud(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.50f, 0.42f, 0.30f), C(0.28f, 0.22f, 0.16f), Step(depth / 26f, 6, x, y));
            if (depth < 2f) c = C(0.58f, 0.50f, 0.36f);
            if (Hash(x / 3, y / 2, 103) > 0.93f) c = Darker(c, 0.75f);                       // terriers de crabes
            return Color.Lerp(c, WaterAt(x, y), 0.12f);
        }

        private static Color Sand(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.84f, 0.80f, 0.62f), C(0.54f, 0.50f, 0.40f), Step(depth / 18f, 6, x, y));
            if (Hash(x, y, 104) > 0.95f) c = Darker(c, 0.85f);
            if (depth < 3f && x > KarstEnd && Hash(x / 2, 0, 105) > 0.4f) c = C(0.30f, 0.56f, 0.34f);   // herbier
            return Color.Lerp(c, WaterAt(x, y), 0.12f + Smooth(1440f, 1700f, x) * 0.15f);
        }

        // ---------- Le piton calcaire ----------

        private static bool PillarAt(int x, int y, out Color c)
        {
            c = default;
            float notch = 14f * Mathf.Exp(-Mathf.Pow((y - 100f) / 18f, 2f));                     // encoche creusée par les vagues
            float left = PillarLeft + notch + Mathf.Sin(y * 0.09f) * 5f + Mathf.Sin(y * 0.031f) * 10f;
            float right = PillarRight - notch + Mathf.Sin(y * 0.07f + 1f) * 6f - Mathf.Sin(y * 0.027f) * 8f;
            if (x < left || x > right) return false;
            float archH = ArchTop + Mathf.Pow((x - (ArchLeft + ArchRight) / 2f) / ((ArchRight - ArchLeft) / 2f), 2f) * 50f;
            if (x > ArchLeft && x < ArchRight && y > archH) return false;                      // l'arche
            float edge = Mathf.Min(x - left, right - x, x > ArchLeft - 10f && x < ArchRight + 10f ? Mathf.Abs(y - archH) : 99f);
            Color rock = Color.Lerp(C(0.64f, 0.62f, 0.54f), C(0.34f, 0.34f, 0.32f), Step(Mathf.Clamp01((y - Surface) / 200f + (x - left) / 600f), 6, x, y));
            if (Mathf.PerlinNoise(x * 0.04f, y * 0.012f) > 0.62f) rock = Darker(rock, 0.78f);   // coulures sombres
            if (edge < 3f) rock = Darker(rock, 1.18f);
            if (y > 200f && Hash(x / 2, y / 2, 106) > 0.96f) rock = Hash(x, y, 107) > 0.5f ? C(0.74f, 0.70f, 0.60f) : C(0.30f, 0.28f, 0.24f);   // huîtres
            if (y > 200f && Mathf.PerlinNoise(x * 0.08f + 3f, y * 0.08f) > 0.76f) rock = Hash(x / 4, y / 4, 108) > 0.5f ? C(0.90f, 0.56f, 0.56f) : C(0.86f, 0.70f, 0.36f);   // coraux mous
            c = Color.Lerp(rock, WaterAt(x, y), 0.14f);
            return true;
        }

        // ---------- L'ancre de la jonque ----------

        private const float AnchorX = 1780f;

        private static float Anchor(float x) => Mathf.Abs(x - AnchorX + 4f) < 36f ? Ground(x) - 6f : 999f;

        // ---------- Le tableau ----------

        public static Color[,] HaLong()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                float ground = Ground(x);
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y, Light(x));
                    else if (y < Surface - 1f) c = Water(x, (int)Surface);
                    else if (PillarAt(x, y, out Color rock)) c = rock;
                    else if (y > ground) c = x < MudEnd + Hash(x / 3, y / 3, 109) * 50f ? Mud(x, y, y - ground) : Sand(x, y, y - ground);
                    else c = Water(x, y);
                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Mangrove(p);
            Village(p);
            Bay(p);
            return Frame(p, Light);
        }

        private static void Set(Color[,] p, float x, float y, Color c)
        {
            int px = Mathf.RoundToInt(x), top = Mathf.RoundToInt(y);
            if (px >= 0 && px < Width && top >= Surface - 1 && top < WaterBottom) p[px, Height - 1 - top] = Opaque(c);
        }

        private static void Box(Color[,] p, float x0, float y0, float x1, float y1, Color c, float blend = 0.12f)
        {
            for (float x = x0; x <= x1; x++)
            for (float y = y0; y <= y1; y++)
                Set(p, x, y, Color.Lerp(c, WaterAt(x, y), blend));
        }

        private static void Line(Color[,] p, Vector2 a, Vector2 b, float w, Color light, Color dark)
        {
            Vector2 d = b - a, n = d.sqrMagnitude > 0f ? new Vector2(-d.y, d.x).normalized : Vector2.up;
            float len = Mathf.Max(1f, d.magnitude);
            for (float t = 0f; t <= 1f; t += 0.5f / len)
                for (float k = -w; k <= w; k += 0.5f)
                {
                    Vector2 q = Vector2.Lerp(a, b, t) + n * k;
                    Set(p, q.x, q.y, Color.Lerp(k < 0f ? light : dark, WaterAt(q.x, q.y), 0.15f));
                }
        }

        /// <summary>Vasière : racines arquées des palétuviers depuis la surface, pneumatophores qui pointent hors de la vase.</summary>
        private static void Mangrove(Color[,] p)
        {
            for (int i = 0; i < 7; i++)
            {
                float top = 20f + i * 54f + Hash(i, 0, 110) * 20f, foot = top + 30f + Hash(i, 1, 110) * 30f;
                float bottom = Ground(foot) + 3f, w = 3f + Hash(i, 2, 110) * 1.5f;
                for (float t = 0f; t <= 1f; t += 0.003f)
                {
                    float x = Mathf.Lerp(top, foot, t) - Mathf.Sin(t * Mathf.PI) * 14f, y = Mathf.Lerp(Surface - 2f, bottom, t);
                    for (float k = -w; k <= w; k += 0.5f)
                    {
                        Color c = k < -w * 0.4f ? C(0.46f, 0.36f, 0.26f) : k > w * 0.4f ? C(0.22f, 0.16f, 0.12f) : C(0.34f, 0.26f, 0.18f);
                        if (y > 140f && Hash((int)(x + k), (int)y, 111) > 0.85f) c = C(0.70f, 0.66f, 0.56f);   // balanes
                        Set(p, x + k, y, Color.Lerp(c, WaterAt(x, y), 0.15f));
                    }
                }
            }

            for (int i = 0; i < 26; i++)
            {
                float x = 30f + i * 14f + Hash(i, 3, 110) * 8f, foot = Ground(x) + 1f, h = 6f + Hash(i, 4, 110) * 9f;
                for (float u = 0f; u < h; u++)
                    for (float k = 0f; k < 2f; k++)
                        Set(p, x + k, foot - u, Color.Lerp(k < 1f ? C(0.42f, 0.36f, 0.26f) : C(0.26f, 0.20f, 0.14f), WaterAt(x, foot), 0.12f));
            }
        }

        /// <summary>Village flottant : planchers des radeaux, bidons bleus, cordes, une cage d'élevage en filet.</summary>
        private static void Village(Color[,] p)
        {
            foreach ((float x0, float x1) in new[] { (440f, 610f), (650f, 900f), (930f, 1000f) })
            {
                Box(p, x0, Surface - 1f, x1, Surface + 6f, C(0.30f, 0.22f, 0.14f), 0.06f);         // plancher vu de dessous
                for (float x = x0; x <= x1; x += 12f) Box(p, x, Surface - 1f, x + 1f, Surface + 6f, C(0.18f, 0.12f, 0.08f), 0.06f);
                for (float x = x0 + 14f; x < x1 - 10f; x += 46f)                                     // bidons
                {
                    for (float dx = -12f; dx <= 12f; dx++)
                    for (float dy = 0f; dy <= 16f; dy++)
                    {
                        float q = dx * dx / 144f + (dy - 6f) * (dy - 6f) / 100f;
                        if (q < 1f) Set(p, x + dx, Surface + 6f + dy, Color.Lerp(dx < -4f ? C(0.36f, 0.56f, 0.86f) : dx > 6f ? C(0.12f, 0.24f, 0.50f) : C(0.22f, 0.40f, 0.72f), WaterAt(x, Surface + 10f), 0.1f));
                    }
                }

                for (float y = Surface + 6f; y < Surface + 60f; y++)                                  // cordes d'amarrage
                    Set(p, x0 + 6f + Mathf.Sin(y * 0.1f) * 1.5f, y, Color.Lerp(C(0.62f, 0.56f, 0.40f), WaterAt(x0, y), 0.2f + (y - Surface) / 120f));
            }

            // La cage d'élevage : un filet tendu entre le radeau et un lest, mailles en losange.
            const float cl = 680f, cr = 860f, ct = 96f, cb = 222f;
            for (float x = cl; x <= cr; x++)
            for (float y = ct; y <= cb; y++)
            {
                bool frame = x < cl + 2f || x > cr - 2f || y > cb - 2f;
                bool mesh = Mathf.Repeat(x - cl + y, 10f) < 1f || Mathf.Repeat(x - cl - y, 10f) < 1f;
                if (frame) Set(p, x, y, Color.Lerp(C(0.20f, 0.20f, 0.18f), WaterAt(x, y), 0.15f));
                else if (mesh) Set(p, x, y, Color.Lerp(Color.Lerp(p[Mathf.RoundToInt(x), Height - 1 - Mathf.RoundToInt(y)], C(0.12f, 0.16f, 0.14f), 0.55f), WaterAt(x, y), 0.1f));
            }

            for (float y = cb; y < Ground(770f); y++) Set(p, 770f, y, Color.Lerp(C(0.62f, 0.56f, 0.40f), WaterAt(770f, y), 0.3f));   // le lest
            Box(p, 760f, Ground(770f) - 8f, 780f, Ground(770f), C(0.40f, 0.40f, 0.38f));
        }

        /// <summary>Le large : herbier qui ondule, coquillages, la vieille ancre de bois et de pierre d'une jonque.</summary>
        private static void Bay(Color[,] p)
        {
            for (int i = 0; i < 60; i++)
            {
                float x = 1450f + i * 7.8f + Hash(i, 0, 112) * 5f;
                if (Mathf.Abs(x - AnchorX) < 46f) continue;
                float h = 10f + Hash(i, 1, 112) * 18f, foot = Ground(x) + 2f;
                Color c = Hash(i, 2, 112) > 0.5f ? C(0.30f, 0.58f, 0.32f) : C(0.22f, 0.44f, 0.26f);
                for (float u = 0f; u < h; u += 0.5f)
                    Set(p, x + Mathf.Sin(u * 0.14f + i) * 2f * u / h, foot - u, Color.Lerp(c, WaterAt(x, foot - u), 0.15f));
            }

            // L'ancre : une verge de bois couchée en biais, un jas de pierre en travers, deux pattes recourbées.
            float g = Ground(AnchorX);
            Vector2 crown = new Vector2(AnchorX - 34f, g - 3f), head = new Vector2(AnchorX + 30f, g - 48f);
            Line(p, crown, head, 3f, C(0.48f, 0.32f, 0.18f), C(0.26f, 0.16f, 0.08f));
            Vector2 along = (head - crown).normalized, across = new Vector2(-along.y, along.x);
            Vector2 stock = Vector2.Lerp(crown, head, 0.78f);
            Line(p, stock - across * 20f, stock + across * 20f, 4f, C(0.62f, 0.60f, 0.54f), C(0.34f, 0.32f, 0.30f));
            Line(p, crown, crown + new Vector2(-14f, -18f), 2.5f, C(0.48f, 0.32f, 0.18f), C(0.26f, 0.16f, 0.08f));
            Line(p, crown + new Vector2(-14f, -18f), crown + new Vector2(-8f, -26f), 2f, C(0.48f, 0.32f, 0.18f), C(0.26f, 0.16f, 0.08f));
            Line(p, crown, crown + new Vector2(16f, 2f), 2.5f, C(0.48f, 0.32f, 0.18f), C(0.26f, 0.16f, 0.08f));
            for (float k = 0f; k < 8f; k++) Line(p, head + along * (2f + k), head + along * (2f + k), 2f - k * 0.2f, C(0.40f, 0.28f, 0.16f), C(0.40f, 0.28f, 0.16f));   // l'anneau usé

            foreach (float x in new[] { 1520f, 1640f, 1900f })                                   // coquillages
                Box(p, x, Ground(x) - 3f, x + 5f, Ground(x), C(0.94f, 0.86f, 0.74f), 0.2f);
        }
    }
}
