using System;
using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Grand hall de l'aquarium en grande vitre, l'île Mahana : on part du lagon du village (sable blanc ridé, herbier,
    /// holothuries, porcelaines), on passe sous le ponton des voyages (pieux couverts d'éponges et de coraux mous, corps-mort
    /// et sa chaîne), on traverse les patates de corail, puis on arrive au tombant de la passe, ses grandes gorgones et le
    /// bleu du large. On ne voit que l'eau. 32 px par case.
    /// </summary>
    public static class AquariumPanoramaMahanaArt
    {
        private const float Surface = 76f;

        /// <summary>Hauteur de nage la plus haute, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        private const float LagoonEnd = 520f, PierEnd = 1000f, ReefEnd = 1460f;

        // ---------- Relief ----------

        private static float Ground(float x)
        {
            if (x < LagoonEnd) return 266f + Mathf.Sin(x * 0.03f) * 2f;
            if (x < PierEnd) return 268f + Mathf.Sin(x * 0.02f) * 2f;
            if (x < ReefEnd) return 270f + Mathf.Sin(x * 0.05f) * 2f;
            return Mathf.Lerp(272f, 286f, Smooth(ReefEnd, ReefEnd + 160f, x));
        }

        /// <summary>Patates de corail (dômes de roche) et l'éperon du tombant au bout.</summary>
        private static float Bommies(float x)
        {
            float y = 999f;
            foreach ((float cx, float w, float h) in new[] { (50f, 60f, 34f), (470f, 46f, 24f), (1060f, 60f, 40f), (1200f, 80f, 64f), (1340f, 64f, 46f), (1440f, 40f, 26f), (1890f, 90f, 70f) })
            {
                float d = (x - cx) / w;
                if (Mathf.Abs(d) < 1f) y = Mathf.Min(y, Ground(cx) + 2f - h * Mathf.Pow(1f - d * d, 0.6f) - Mathf.Sin(x * 0.2f) * 1.5f);
            }

            return y;
        }

        private static float Foot(float x) => Mathf.Min(Bommies(x), Ground(x)) + 3f;

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells)
        {
            float x = cells * PixelsPerUnit;
            return Mathf.Max(0f, (WaterBottom - Mathf.Min(Bommies(x), Ground(x))) / PixelsPerUnit);
        }

        // ---------- Eau ----------

        public static Color WaterTint(float x) => Color.Lerp(Color.Lerp(C(0.20f, 0.70f, 0.70f), C(0.14f, 0.58f, 0.68f), Smooth(480f, 640f, x)),
            C(0.06f, 0.30f, 0.56f), Smooth(1440f, 1640f, x));

        public static Color Light(float x) => Color.Lerp(Color.Lerp(C(0.56f, 0.96f, 0.90f), C(0.44f, 0.88f, 0.92f), Smooth(480f, 640f, x)),
            C(0.32f, 0.62f, 0.94f), Smooth(1440f, 1640f, x));

        private static Color WaterAt(float x, float y)
        {
            float t = Mathf.Clamp01((y - Surface) / (WaterBottom - Surface));
            Color lagoon = Color.Lerp(C(0.46f, 0.90f, 0.86f), C(0.20f, 0.66f, 0.70f), t);
            Color reef = Color.Lerp(C(0.36f, 0.80f, 0.86f), C(0.10f, 0.42f, 0.58f), t);
            Color open = Color.Lerp(C(0.16f, 0.50f, 0.80f), C(0.03f, 0.14f, 0.36f), t);
            return Color.Lerp(Color.Lerp(lagoon, reef, Smooth(480f, 640f, x)), open, Smooth(1440f, 1640f, x));
        }

        private static Color Water(int x, int y)
        {
            float t = (y - Surface) / (WaterBottom - Surface);
            Color c = Color.Lerp(WaterAt(x, Surface), WaterAt(x, WaterBottom), Step(t, 16, x, y));
            if (y < Surface + 3f) c = Color.Lerp(c, C(0.90f, 1f, 0.98f), (Surface + 3f - y) / 4f);
            return c;
        }

        // ---------- Fonds ----------

        private static Color Sand(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.98f, 0.94f, 0.80f), C(0.78f, 0.72f, 0.58f), Step(depth / 18f, 6, x, y));
            if (depth < 4f && Mathf.Repeat(x + Mathf.Sin(x * 0.07f) * 6f, 14f) < 3f) c = Darker(c, 0.9f);   // rides
            if (Hash(x, y, 141) > 0.94f) c = Darker(c, 0.85f);
            if (depth < 2f && Hash(x / 3, 0, 142) > 0.9f) c = C(1f, 0.98f, 0.92f);
            return Color.Lerp(c, WaterAt(x, y), 0.12f + Smooth(1460f, 1700f, x) * 0.35f);
        }

        private static Color Rock(int x, int y, float top)
        {
            float d = y - top;
            Color c = Color.Lerp(C(0.62f, 0.56f, 0.52f), C(0.30f, 0.28f, 0.30f), Step(d / 50f, 6, x, y));
            float n = Mathf.PerlinNoise(x * 0.16f, y * 0.16f);
            if (n > 0.72f) c = Color.Lerp(c, C(0.90f, 0.50f, 0.58f), 0.45f);
            else if (n < 0.22f) c = Color.Lerp(c, C(0.56f, 0.66f, 0.46f), 0.25f);
            if (Hash(x / 2, y / 2, 146) > 0.9f) c = Darker(c, 0.8f);
            if (d < 2f) c = Darker(c, 1.2f);
            return Color.Lerp(c, WaterAt(x, y), 0.12f + Smooth(1460f, 1700f, x) * 0.25f);
        }

        // ---------- Le tableau ----------

        public static Color[,] Mahana()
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
                    else if (y > bommie) c = Rock(x, y, bommie);
                    else if (y > ground) c = Sand(x, y, y - ground);
                    else c = Water(x, y);
                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Lagoon(p);
            Pier(p);
            Corals(p);
            return Frame(p, Light);
        }

        private static void Set(Color[,] p, float x, float y, Color c)
        {
            int px = Mathf.RoundToInt(x), top = Mathf.RoundToInt(y);
            if (px >= 0 && px < Width && top >= Surface - 1 && top < WaterBottom) p[px, Height - 1 - top] = Opaque(c);
        }

        /// <summary>Le lagon : herbier en touffes, holothuries noires, porcelaines, une étoile de mer bleue.</summary>
        private static void Lagoon(Color[,] p)
        {
            for (int i = 0; i < 70; i++)
            {
                float x = 10f + i * 9f + Hash(i, 0, 143) * 6f;
                if (x > 700f || x < 100f || (x > 180f && x < 250f) || (x > 420f && x < 520f)) continue;
                float foot = Foot(x) - 1f, h = 18f + Hash(i, 1, 143) * 30f;
                Color g = Hash(i, 2, 143) > 0.5f ? C(0.40f, 0.70f, 0.32f) : C(0.30f, 0.58f, 0.28f);
                for (float u = 0f; u < h; u++) { float bx = x + Mathf.Sin(u * 0.12f + i) * 3f * u / h; Set(p, bx, foot - u, Color.Lerp(g, WaterAt(x, foot - u), 0.12f)); Set(p, bx + 1f, foot - u, Color.Lerp(Darker(g, 0.8f), WaterAt(x, foot - u), 0.12f)); }
            }

            foreach (float x in new[] { 150f, 330f, 560f })                                                                      // holothuries
                for (float dx = -16f; dx <= 16f; dx++)
                for (float dy = -6f; dy <= 0f; dy++)
                    if (dx * dx / 256f + dy * dy / 36f < 1f) Set(p, x + dx, Ground(x) + 2f + dy, Hash((int)dx, (int)dy, 144) > 0.85f ? C(0.30f, 0.28f, 0.26f) : C(0.10f, 0.09f, 0.09f));

            foreach (float x in new[] { 210f, 400f, 620f })                                                                      // porcelaines
                for (float dx = -3f; dx <= 3f; dx++)
                for (float dy = -3f; dy <= 0f; dy++)
                    if (dx * dx / 9f + dy * dy / 9f < 1f) Set(p, x + dx, Ground(x) + 1f + dy, dy < -2f ? C(1f, 0.96f, 0.80f) : C(0.94f, 0.84f, 0.46f));

            float sx = 250f, sy = Ground(sx) + 1f;                                                                             // étoile de mer bleue
            for (int a = 0; a < 5; a++)
                for (float u = 0f; u < 9f; u++)
                {
                    float ang = a * Mathf.PI * 0.4f - Mathf.PI / 2f;
                    for (float w = -1f; w <= 1f; w++) Set(p, sx + Mathf.Cos(ang) * u + w * 0.5f, sy + Mathf.Sin(ang) * u * 0.4f, C(0.26f, 0.48f, 0.96f));
                }
        }

        /// <summary>Le ponton des voyages : pieux couverts d'éponges et de coraux mous, corps-mort, chaîne et bouée.</summary>
        private static void Pier(Color[,] p)
        {
            foreach (float px in new[] { 560f, 700f, 840f, 980f })
            {
                float foot = Ground(px) + 3f;
                for (float y = Surface - 1f; y < foot; y++)
                for (float k = 0f; k < 14f; k++)
                {
                    Color wood = k < 3f ? C(0.62f, 0.50f, 0.36f) : k > 11f ? C(0.26f, 0.20f, 0.16f) : C(0.44f, 0.34f, 0.24f);
                    Set(p, px + k, y, Color.Lerp(wood, WaterAt(px, y), 0.12f + (y - Surface) / 1000f));
                }
            }

            // Éponges en boules accrochées aux pieux.
            Color[] sponge = { C(1f, 0.56f, 0.30f), C(0.70f, 0.40f, 0.80f), C(0.96f, 0.84f, 0.40f), C(0.96f, 0.46f, 0.56f) };
            int s = 0;
            foreach (float px in new[] { 560f, 700f, 840f, 980f })
                for (int i = 0; i < 5; i++, s++)
                {
                    float cy = 140f + Hash(s, 0, 147) * 110f, cx = px + (Hash(s, 1, 147) > 0.5f ? 0f : 14f), r = 3f + Hash(s, 2, 147) * 3f;
                    Color c = sponge[(int)(Hash(s, 3, 147) * 3.99f)];
                    for (float dx = -r; dx <= r; dx++)
                    for (float dy = -r; dy <= r; dy++)
                        if (dx * dx + dy * dy <= r * r) Set(p, cx + dx, cy + dy, Color.Lerp(dy < -r * 0.3f ? Darker(c, 1.15f) : dy > r * 0.4f ? Darker(c, 0.75f) : c, WaterAt(cx, cy), 0.12f));
                }

            // Coraux mous au pied des pieux.
            Flower(p, 567f, C(0.98f, 0.66f, 0.82f), 0.8f); Tubes(p, 707f, 0.6f, Orange); Flower(p, 847f, Yellow, 0.7f); Fan(p, 987f, 20f, Purple);

            // Corps-mort (bloc de béton), sa chaîne et la bouée à la surface.
            float bx = 770f, top = Ground(bx) - 16f;
            for (float x = bx - 22f; x <= bx + 22f; x++)
            for (float y = top; y <= Ground(bx) + 2f; y++)
                Set(p, x, y, Color.Lerp(y < top + 2f ? C(0.70f, 0.70f, 0.66f) : x > bx + 16f ? C(0.36f, 0.36f, 0.36f) : C(0.52f, 0.52f, 0.50f), WaterAt(x, y), 0.15f));
            for (float y = Surface + 12f; y < top; y++)
            {
                float x = bx + Mathf.Sin((y - Surface) * 0.03f) * 18f;
                if ((int)y % 6 < 4) { Set(p, x, y, C(0.36f, 0.24f, 0.16f)); Set(p, x + 1f, y, C(0.52f, 0.36f, 0.22f)); }
                else Set(p, x + 2f, y, C(0.36f, 0.24f, 0.16f));
            }

            for (float dx = -10f; dx <= 10f; dx++)
            for (float dy = -8f; dy <= 8f; dy++)
                if (dx * dx + dy * dy < 81f) Set(p, bx + Mathf.Sin(12f * 0.03f) * 18f + dx, Surface + 4f + dy, dy < -2f ? C(1f, 0.44f, 0.22f) : C(0.86f, 0.30f, 0.16f));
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
                p[px, py] = Opaque(Color.Lerp(s[x, y], C(0.06f, 0.36f, 0.62f), blue));
            }
        }

        private static void Branch(Color[,] p, float x, float h, Color c, float blue = 0.04f) => Stamp(p, h * 1.4f, h * 1.25f, x, Foot(x), blue, cv => VolumeAquariumTankArt.Branching(cv, h * 0.7f, h * 1.2f, h, c));
        private static void Dome(Color[,] p, float x, float r, Color c, float blue = 0.04f) => Stamp(p, r * 2.6f, r * 1.8f, x, Foot(x) + 1f, blue, cv => VolumeAquariumTankArt.Brain(cv, r * 1.3f, r * 1.2f, r, c));
        private static void Fan(Color[,] p, float x, float r, Color c, float blue = 0.04f) => Stamp(p, r * 2.4f, r * 2.3f, x, Foot(x), blue, cv => VolumeAquariumTankArt.SeaFan(cv, r * 1.2f, r * 2.2f, r, c));
        private static void Tubes(Color[,] p, float x, float k, Color c, float blue = 0.04f) => Stamp(p, 44f * k, 48f * k, x, Foot(x), blue, cv => VolumeAquariumTankArt.Sponges(cv, 22f * k, 45f * k, c, k));
        private static void Plate(Color[,] p, float x, float w, Color c, float blue = 0.04f) => Stamp(p, w * 2.2f, 26f, x, Foot(x), blue, cv => VolumeAquariumTankArt.Table(cv, w * 1.1f, 24f, w, c));
        private static void Flower(Color[,] p, float x, Color c, float k = 1f) => Stamp(p, 56f * k, 36f * k, x, Foot(x), 0.03f, cv => VolumeAquariumTankArt.Anemone(cv, 28f * k, 34f * k, c));

        /// <summary>Les patates de corail, puis les grandes gorgones du tombant et l'éperon du bout.</summary>
        private static void Corals(Color[,] p)
        {
            // Deux rochers du lagon, couverts de corail.
            Branch(p, 20f, 24f, Mint); Dome(p, 54f, 12f, Yellow); Plate(p, 86f, 24f, Pink); Flower(p, 112f, C(0.98f, 0.66f, 0.82f), 0.7f);
            Dome(p, 454f, 10f, Orange); Branch(p, 482f, 20f, Purple);

            Branch(p, 1030f, 26f, Yellow); Dome(p, 1062f, 12f, Mint); Plate(p, 1100f, 30f, Purple);
            Branch(p, 1150f, 30f, Blue); Fan(p, 1190f, 26f, Red); Dome(p, 1226f, 14f, Orange); Tubes(p, 1258f, 0.7f, Pink);
            Plate(p, 1300f, 34f, Mint); Branch(p, 1340f, 28f, Pink); Flower(p, 1376f, Yellow, 0.8f); Dome(p, 1420f, 10f, Purple);

            // Le tombant : coraux de plus en plus bleuis, grandes gorgones, l'éperon couvert de corail.
            Fan(p, 1500f, 30f, Orange, 0.2f); Branch(p, 1560f, 22f, Mint, 0.28f); Fan(p, 1640f, 40f, Red, 0.34f);
            Tubes(p, 1720f, 0.6f, Yellow, 0.38f); Fan(p, 1790f, 36f, Purple, 0.38f);
            Plate(p, 1850f, 30f, Blue, 0.34f); Fan(p, 1890f, 32f, Orange, 0.34f); Branch(p, 1910f, 22f, Pink, 0.34f);
        }
    }
}
