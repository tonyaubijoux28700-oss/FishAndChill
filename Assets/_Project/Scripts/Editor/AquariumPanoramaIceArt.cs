using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage Banquise en grande vitre, vu sous la glace : on part de l'estuaire gelé (rivière sous une glace mince, un trou
    /// de pêche et son drapeau), on passe sous la banquise épaisse (crête de pression, fissure où tombe la lumière, algues
    /// de glace), puis on arrive au grand fond, sous la quille d'un iceberg. Au-dessus de la glace : nuit polaire, étoiles
    /// et aurore boréale, que la vitre coupe (<see cref="AquariumPanoramaArt.Frame"/>) : on ne voit que l'eau et le dessous
    /// de la glace. 32 px par case, y depuis le haut.
    /// </summary>
    public static class AquariumPanoramaIceArt
    {
        /// <summary>Plus haut où l'on nage, juste sous la glace.</summary>
        private const float Surface = 86f;

        /// <summary>Hauteur de nage la plus haute, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        private const float HoleX = 330f, CrackX = 1012f;

        // ---------- Relief ----------

        private static float Ground(float x)
        {
            float gravel = 256f + Mathf.Sin(x * 0.04f) * 2f;
            float bank = 210f * Smooth(130f, 20f, x);                                      // la berge de la rivière, à gauche
            float slope = 22f * Smooth(560f, 900f, x) + 6f * Mathf.Sin(x * 0.013f);         // la vase descend vers le large
            return Mathf.Min(282f, gravel - bank + slope);
        }

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells) => Mathf.Max(0f, (WaterBottom - Ground(cells * PixelsPerUnit)) / PixelsPerUnit);

        // ---------- Glace ----------

        private static float IceTop(float x) => 50f - 4f * Smooth(560f, 700f, x) + Mathf.Sin(x * 0.05f) * 1.2f;

        private static float IceBottom(float x)
        {
            float b = Mathf.Lerp(70f, 84f, Smooth(560f, 700f, x)) + Mathf.Sin(x * 0.09f) * 1.5f + Hash((int)x / 6, 0, 31) * 2f;
            float ridge = 36f * Mathf.Max(0f, 1f - Mathf.Abs(x - 780f) / 70f) * (0.7f + Hash((int)x / 9, 1, 32) * 0.5f);   // crête de pression
            return b + ridge;
        }

        private static bool InHole(float x) => Mathf.Abs(x - HoleX) < 8f;

        private static bool InCrack(float x, float y) => Mathf.Abs(x - CrackX - Mathf.Sin(y * 0.3f) * 3f - (y - 50f) * 0.12f) < 1.6f;

        private static bool Iceberg(float x, float y, out float u)
        {
            u = 0f;
            float peak = Mathf.Min(18f + Mathf.Abs(x - 1572f) * 0.55f, 34f + Mathf.Abs(x - 1712f) * 0.62f) + Hash((int)x / 5, 2, 33) * 3f;
            if (x < 1450f || x > 1850f || y < peak || y > IceTop(x) + 2f) return false;
            u = Mathf.Sign(x - 1572f) * (x > 1650f ? Mathf.Sign(x - 1712f) : 1f);
            return true;
        }

        private static float KeelBottom(float x)
        {
            if (x < 1420f || x > 1880f) return -1f;
            float t = (x - 1420f) / 460f;
            return IceBottom(x) + Mathf.Sin(t * Mathf.PI) * 150f + Mathf.Sin(t * 19f) * 7f + Hash((int)x / 7, 3, 34) * 5f;
        }

        private static Color IceColor(float x, float y, float top, float bottom)
        {
            float v = (y - top) / Mathf.Max(1f, bottom - top);
            Color c = Color.Lerp(C(0.84f, 0.94f, 0.98f), C(0.42f, 0.70f, 0.84f), Step(v, 6, (int)x, (int)y));
            if (Mathf.Repeat(y + Mathf.Sin(x * 0.02f) * 3f, 9f) < 1f) c = Darker(c, 1.08f);                         // couches de glace
            if (Hash((int)x, (int)y, 35) > 0.985f) c = C(0.96f, 1f, 1f);                                             // bulles prises
            float crackLine = Mathf.Abs(Mathf.Repeat(x * 0.6f + y * 1.3f, 140f) - 70f);
            if (crackLine < 0.8f && Hash((int)x / 20, 0, 36) > 0.5f) c = C(0.96f, 1f, 1f);
            return c;
        }

        // ---------- Au-dessus de la glace ----------

        private static Color Sky(int x, int y)
        {
            float t = (y - WaterTop) / 40f;
            Color c = Color.Lerp(C(0.05f, 0.07f, 0.18f), C(0.14f, 0.20f, 0.34f), Step(t, 6, x, y));
            if (Hash(x, y, 37) > 0.994f) c = C(0.90f, 0.94f, 1f);                                                   // étoiles
            // Aurore boréale : des rideaux verts qui ondulent, frangés de violet.
            float band = 24f + Mathf.Sin(x * 0.006f) * 7f + Mathf.Sin(x * 0.021f + 1f) * 3f;
            float d = y - band, curtain = 0.5f + 0.5f * Mathf.Sin(x * 0.09f + Mathf.Sin(x * 0.013f) * 4f);
            if (d > -10f && d < 12f)
            {
                float k = (d < 0f ? 1f + d / 10f : 1f - d / 12f) * (0.45f + curtain * 0.55f) * (0.6f + 0.4f * Mathf.Sin(x * 0.004f + 2f));
                Color aurora = d < -5f ? C(0.62f, 0.40f, 0.86f) : C(0.40f, 1f, 0.62f);
                if (k > Dither(x, y) * 0.6f) c = Color.Lerp(c, aurora, Mathf.Clamp01(k) * 0.65f);
            }

            return c;
        }

        /// <summary>La berge à gauche : neige et épicéas noirs.</summary>
        private static bool Bank(int x, int y, out Color color)
        {
            color = default;
            float snow = 36f + (x - 20f) * 0.12f + Mathf.Sin(x * 0.2f) * 1.5f;
            if (x < 150 && y > snow && y < IceTop(x) + 4f) { color = y < snow + 2f ? C(0.96f, 0.98f, 1f) : C(0.80f, 0.86f, 0.94f); return x < 120 + (y - snow) * 1.5f; }
            foreach (float tx in new[] { 28f, 62f, 96f })
            {
                float base0 = 36f + (tx - 20f) * 0.12f, h = 30f + Hash((int)tx, 0, 38) * 8f, up = base0 - y;
                if (up < 0f || up > h) continue;
                float half = (h - up) * 0.32f * (0.8f + 0.2f * Mathf.Abs(Mathf.Sin(up * 0.7f)));
                if (Mathf.Abs(x - tx) < half + 0.5f) { color = Mathf.Repeat(up, 6f) < 1.2f && x < tx ? C(0.86f, 0.92f, 0.98f) : C(0.07f, 0.13f, 0.12f); return true; }
            }

            return false;
        }

        // ---------- Eau ----------

        /// <summary>Couleur de l'eau, vers laquelle tirent les poissons éloignés.</summary>
        public static Color WaterTint(float x) => Color.Lerp(Color.Lerp(C(0.22f, 0.36f, 0.36f), C(0.16f, 0.30f, 0.40f), Smooth(560f, 760f, x)), C(0.08f, 0.16f, 0.28f), Smooth(1240f, 1420f, x));

        /// <summary>Lumière que le bassin jette sur le parquet.</summary>
        public static Color Light(float x) => Color.Lerp(Color.Lerp(C(0.46f, 0.70f, 0.70f), C(0.44f, 0.68f, 0.86f), Smooth(560f, 760f, x)), C(0.30f, 0.46f, 0.74f), Smooth(1240f, 1420f, x));

        private static Color WaterAt(float x, float y)
        {
            float t = Mathf.Clamp01((y - 70f) / (WaterBottom - 70f));
            Color river = Color.Lerp(C(0.40f, 0.58f, 0.56f), C(0.10f, 0.20f, 0.20f), t);
            Color sheet = Color.Lerp(C(0.32f, 0.52f, 0.64f), C(0.06f, 0.14f, 0.24f), t);
            Color deep = Color.Lerp(C(0.20f, 0.36f, 0.54f), C(0.02f, 0.05f, 0.12f), Mathf.Pow(t, 0.8f));
            return Color.Lerp(Color.Lerp(river, sheet, Smooth(560f, 760f, x)), deep, Smooth(1240f, 1420f, x));
        }

        private static Color Water(int x, int y)
        {
            float t = (y - 70f) / (WaterBottom - 70f);
            Color water = Color.Lerp(WaterAt(x, 70f), WaterAt(x, WaterBottom), Step(t, 16, x, y));
            if (Hash(x, y, 39) > 0.993f) water = Color.Lerp(water, C(0.86f, 0.92f, 0.96f), 0.35f);                   // neige marine

            // Lumière sous le trou de pêche et sous la fissure : deux cônes pâles.
            foreach ((float cx, float spread, float power) in new[] { (HoleX, 0.35f, 0.30f), (CrackX + 6f, 0.55f, 0.36f) })
            {
                float dy = y - IceBottom(cx), half = 6f + dy * spread;
                float k = dy > 0f ? Mathf.Clamp01(1f - Mathf.Abs(x - cx - dy * 0.05f) / half) * Mathf.Clamp01(1f - dy / 170f) * power : 0f;
                if (k > Dither(x, y) * 0.15f) water = Color.Lerp(water, C(0.82f, 0.96f, 1f), k);
            }

            return water;
        }

        private static Color Bed(int x, int y, float depth)
        {
            Color c;
            if (x < 620)
            {
                // Gravier de rivière : galets ronds de toutes les couleurs.
                float cell = 7f;
                int gx = Mathf.FloorToInt(x / cell), gy = Mathf.FloorToInt((y + (gx % 2) * 3) / cell);
                float h = Hash(gx, gy, 40);
                c = h > 0.66f ? C(0.56f, 0.52f, 0.46f) : h > 0.33f ? C(0.44f, 0.46f, 0.48f) : C(0.62f, 0.48f, 0.38f);
                float fx = Mathf.Repeat(x, cell) - cell * 0.5f, fy = Mathf.Repeat(y + (gx % 2) * 3, cell) - cell * 0.5f;
                if (fx * fx + fy * fy > 11f) c = Darker(c, 0.62f);
                else if (fx + fy < -2f) c = Darker(c, 1.18f);
                if (x < 130 && y < 200f) c = Color.Lerp(C(0.42f, 0.34f, 0.28f), C(0.30f, 0.24f, 0.20f), Step(depth / 40f, 5, x, y));   // la berge
            }
            else
            {
                c = Color.Lerp(C(0.46f, 0.44f, 0.40f), C(0.20f, 0.20f, 0.22f), Step(depth / 24f, 6, x, y));
                if (Hash(x, y, 41) > 0.97f) c = Darker(c, 0.8f);
            }

            if (depth < 1.6f) c = Color.Lerp(c, Color.white, 0.18f);
            return Color.Lerp(c, WaterAt(x, y), 0.18f + Smooth(1240f, 1500f, x) * 0.35f);
        }

        // ---------- Le tableau ----------

        public static Color[,] Ice()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                float top = IceTop(x), bottom = IceBottom(x), keel = KeelBottom(x);
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y, Light(x));
                    else if (y > Ground(x)) c = Bed(x, y, y - Ground(x));
                    else if (Bank(x, y, out Color bank)) c = bank;
                    else if (Iceberg(x, y, out float side))
                    {
                        c = side < 0f ? C(0.96f, 0.99f, 1f) : C(0.66f, 0.82f, 0.94f);
                        if (Mathf.Repeat(y * 1.7f + x * 0.3f, 23f) < 1.2f) c = Darker(c, 0.9f);
                    }
                    else if (y < top - 5f) c = Sky(x, y);
                    else if (y < bottom)
                    {
                        if (InHole(x)) c = y < top ? Sky(x, y) : Color.Lerp(C(0.10f, 0.20f, 0.28f), C(0.24f, 0.40f, 0.48f), Hash(x / 2, y / 2, 42));   // le trou, eau noire et gadoue
                        else if (y < top) c = Mathf.Abs(x - HoleX) < 14f && y > top - 3f ? C(0.70f, 0.78f, 0.90f) : y < top - 3f ? C(0.98f, 0.99f, 1f) : C(0.82f, 0.88f, 0.96f);   // neige
                        else if (InCrack(x, y)) c = C(0.96f, 1f, 1f);
                        else c = IceColor(x, y, top, bottom);
                        if (y > bottom - 4f && !InHole(x) && Hash(x / 2, y, 43) > 0.4f) c = Color.Lerp(c, C(0.56f, 0.44f, 0.26f), 0.55f);   // algues de glace dessous
                    }
                    else if (keel > 0f && y < keel)
                    {
                        // La quille de l'iceberg : une falaise de glace turquoise qui plonge.
                        float v = (y - bottom) / Mathf.Max(1f, keel - bottom);
                        c = Color.Lerp(C(0.50f, 0.80f, 0.88f), C(0.16f, 0.40f, 0.56f), Step(v, 7, x, y));
                        if (Mathf.Repeat(x + Mathf.Sin(y * 0.05f) * 6f, 29f) < 2f) c = Darker(c, 1.15f);
                        if (y > keel - 3f) c = Darker(c, 0.7f);
                        c = Color.Lerp(c, WaterAt(x, y), 0.25f);
                    }
                    else
                    {
                        c = Water(x, y);
                        // Glaçons sous la banquise : des stalactites de saumure.
                        float drip = Hash((int)x / 3, 4, 44);
                        if (drip > 0.86f && y < bottom + (drip - 0.86f) * 160f && Mathf.Repeat(x, 3f) < 2f - (y - bottom) * 0.05f) c = C(0.78f, 0.92f, 0.98f);
                    }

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

        private static void Details(Color[,] p)
        {
            // Le drapeau du trou de pêche (une croix de bois, un fanion orange) et sa ligne qui descend.
            float top = IceTop(HoleX);
            for (float y = top - 22f; y < top; y++) Set(p, HoleX + 12f, y, C(0.44f, 0.30f, 0.18f));
            for (float x = HoleX + 2f; x < HoleX + 22f; x++) Set(p, x, top - 3f, C(0.44f, 0.30f, 0.18f));
            for (int i = 0; i < 8; i++) for (int j = 0; j < 6 - i * 0.7f; j++) Set(p, HoleX + 13f + i, top - 22f + j + i * 0.3f, i < 2 ? C(0.80f, 0.24f, 0.10f) : C(0.98f, 0.46f, 0.16f));
            for (float y = top - 3f; y < 196f; y++) Set(p, HoleX + 2f + Mathf.Sin(y * 0.04f) * 0.8f, y, y < IceBottom(HoleX) ? C(0.20f, 0.20f, 0.20f) : Color.Lerp(C(0.86f, 0.90f, 0.90f), WaterAt(HoleX, y), 0.35f));
            for (int k = 0; k < 6; k++) Set(p, HoleX + 2f + (k < 3 ? 0f : k - 3f), 196f + (k < 3 ? k : 3f - (k - 3) * 0.6f), C(0.72f, 0.74f, 0.76f));   // l'hameçon
            for (int k = -2; k <= 2; k++) for (int j = -2; j <= 2; j++) if (k * k + j * j < 5) Set(p, HoleX + 4f + k, 201f + j, C(0.86f, 0.40f, 0.34f));   // l'appât

            // Laminaires arctiques sur le plateau, étoiles de mer, concombres de mer orange, ophiures.
            foreach (float x in new[] { 660f, 690f, 872f, 920f, 1110f, 1150f })
            {
                float foot = Ground(x), h = 60f + Hash((int)x, 5, 45) * 50f;
                for (float u = 0f; u < h; u += 0.5f)
                {
                    float bx = x + Mathf.Sin(u * 0.06f + x) * 5f * u / h, w = u < 10f ? 0.8f : 2.6f * Mathf.Sin(Mathf.Min(1f, (u - 10f) / (h - 10f) + 0.15f) * Mathf.PI);
                    for (float k = -w; k <= w; k += 0.5f) Set(p, bx + k, foot - u, Color.Lerp(k < 0f ? C(0.50f, 0.42f, 0.20f) : C(0.34f, 0.28f, 0.14f), WaterAt(x, foot - u), 0.3f));
                }
            }

            foreach ((float x, int kind) in new[] { (640f, 0), (712f, 1), (760f, 2), (835f, 0), (900f, 1), (980f, 2), (1040f, 0), (1090f, 1), (1200f, 2), (1280f, 0), (1330f, 2) })
            {
                float y = Ground(x) - 2f;
                if (kind == 0)
                {
                    for (int a = 0; a < 5; a++) for (float r = 0f; r < 7f; r += 0.5f) { float ang = a * 1.2566f - 1.57f; Set(p, x + Mathf.Cos(ang) * r, y + Mathf.Sin(ang) * r * 0.5f, r < 2f ? C(0.86f, 0.48f, 0.30f) : C(0.92f, 0.60f, 0.40f)); }
                }
                else if (kind == 1)
                {
                    for (int k = -6; k <= 6; k++) for (int j = -3; j <= 0; j++) if (k * k / 36f + j * j / 9f < 1f) Set(p, x + k, y + j, j < -1 ? C(0.96f, 0.56f, 0.24f) : C(0.80f, 0.40f, 0.18f));
                    for (int k = -3; k <= 3; k++) Set(p, x - 7f + Mathf.Sin(k) , y - 4f + k * 0.4f, C(0.98f, 0.80f, 0.60f));   // panache
                }
                else
                {
                    for (int a = 0; a < 5; a++) for (float r = 0f; r < 9f; r += 0.5f) { float ang = a * 1.2566f + Mathf.Sin(r * 0.5f) * 0.4f; Set(p, x + Mathf.Cos(ang) * r, y + Mathf.Sin(ang) * r * 0.4f, C(0.70f, 0.56f, 0.66f)); }
                }
            }
        }
    }
}
