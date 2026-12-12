using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Intérieur des bassins des étages de l'aquarium dans le style en volume (32 px par case), comme le grand hall
    /// (<see cref="VolumeAquariumHallArt"/>). Chaque salle garde son dessin à 16 px (murs, sol, cadre du bassin), agrandi
    /// deux fois, et reçoit par-dessus un bassin redessiné : eau en dégradé tramé, rayons, lointains propres à la zone,
    /// sable, roches en blocs arrondis, plantes et décor. Mêmes limites que l'ancien bassin (salles de 416×288 à 16 px,
    /// eau de x 57 à 390 et de y 185 à 277) : les poissons nagent au même endroit. y compté depuis le haut.
    /// </summary>
    public static class VolumeAquariumTankArt
    {
        public const int Width = 832;
        public const int Height = 576;

        // L'eau (et l'air au-dessus de la ligne d'eau) en pixels à 32 px, y depuis le haut.
        private const int Left = 114;
        private const int Right = 782;
        private const int Top = 20;
        private const int WaterLine = 30;
        private const int Bottom = 206;
        private const float Floor = Bottom - 16f;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 73856093 ^ y * 19349663 ^ seed * 83492791;
                h = (h << 13) ^ h;
                return ((h * (h * h * 15731 + 789221) + 1376312589) & 0x7fffffff) / 2147483647f;
            }
        }

        private static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

        private static float Dither(int x, int y) => (Bayer[(x & 3) + (y & 3) * 4] + 0.5f) / 16f;

        // ======================================================================
        // Montage : salle à 16 px agrandie + bassin à 32 px
        // ======================================================================

        /// <summary>Agrandit deux fois un dessin à 16 px (vitre, salle) pour le poser à 32 px par case.</summary>
        public static Color[,] Upscale(Color[,] p)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            var r = new Color[w * 2, h * 2];
            for (int x = 0; x < w * 2; x++)
            {
                for (int y = 0; y < h * 2; y++)
                {
                    r[x, y] = p[x / 2, y / 2];
                }
            }

            return r;
        }

        private static Color[,] Compose(Color[,] room16, Action<VolumeCanvas> draw)
        {
            Color[,] room = Upscale(room16);
            var cv = new VolumeCanvas(Width, Height);
            draw(cv);
            Color[,] tank = cv.Finish(C(0.04f, 0.07f, 0.10f), 0.4f);
            for (int x = Left; x < Right; x++)
            {
                for (int y = Top; y < Bottom; y++)
                {
                    int py = Height - 1 - y;
                    Color c = tank[x, py];
                    if (c.a > 0.01f) room[x, py] = Color.Lerp(room[x, py], new Color(c.r, c.g, c.b, 1f), c.a);
                }
            }

            return room;
        }

        private static bool InWater(float x, float y) => x > Left && x < Right && y > Top && y < Bottom;

        // ======================================================================
        // Eau, sable, roche
        // ======================================================================

        private sealed class Water
        {
            public Color Shallow, Deep, Far, Near, Air = C(0.20f, 0.28f, 0.32f);
            public float FarBase = 112f, NearBase = 146f, Rays = 0.16f;
            public Func<int, int, Color, Color> Backdrop;
        }

        private static float FarRidge(Water w, float x) => w.FarBase + Mathf.Sin(x * 0.014f) * 14f + Mathf.Sin(x * 0.041f + 1f) * 6f + Mathf.Sin(x * 0.12f) * 2f;
        private static float NearRidge(Water w, float x) => w.NearBase + Mathf.Sin(x * 0.021f + 2f) * 11f + Mathf.Sin(x * 0.067f) * 5f + Mathf.Sin(x * 0.17f + 3f) * 2f;

        private static void DrawWater(VolumeCanvas cv, Water w)
        {
            cv.Piece(InWater, w.Deep, 0f,
                (x, y, c) =>
                {
                    if (y < WaterLine) return w.Air;
                    float threshold = Dither(x, y);
                    float t = (y - WaterLine) / (float)(Bottom - WaterLine);
                    float level = t * 14f;
                    float step = Mathf.Floor(level) + (level - Mathf.Floor(level) > threshold ? 1f : 0f);
                    Color water = Color.Lerp(w.Shallow, w.Deep, step / 14f);
                    if (y <= WaterLine + 1) return Color.Lerp(water, Color.white, (x / 6) % 3 == 0 ? 0.6f : 0.32f);
                    if (y == WaterLine + 2 && (x / 6) % 3 == 0) return Color.Lerp(water, Color.white, 0.25f);

                    float band = Mathf.Repeat(x + (y - WaterLine) * 0.42f, 190f);
                    float rayWidth = 26f + (int)(x / 190f) % 3 * 8f;
                    if (band < rayWidth)
                    {
                        float strength = Mathf.Clamp01(Mathf.Min(band, rayWidth - band) / 6f) * (1f - t) * w.Rays;
                        if (strength > threshold * w.Rays) water = Color.Lerp(water, C(0.88f, 1f, 1f), strength);
                    }

                    if (y > FarRidge(w, x)) water = Color.Lerp(water, w.Far, Hash(x / 3, y / 3, 41) > 0.93f ? 0.25f : 0.45f);
                    if (w.Backdrop != null) water = w.Backdrop(x, y, water);
                    if (y > NearRidge(w, x)) water = Color.Lerp(water, w.Near, Hash(x / 2, y / 2, 43) > 0.9f ? 0.35f : 0.6f);
                    return water;
                }, 0f, 1f);
        }

        private static float SandTop(float x) => Floor - 3f - Mathf.Sin(x * 0.03f) * 4f - Mathf.Sin(x * 0.09f + 1f) * 1.5f;

        /// <summary>Fond : sable (rides, grains) ou gravier (petits galets serrés).</summary>
        private static void DrawSand(VolumeCanvas cv, Color sand, bool gravel = false, Color? speck = null)
        {
            cv.Piece((x, y) => InWater(x, y) && y > SandTop(x), sand, 2f,
                (x, y, c) =>
                {
                    if (y < SandTop(x) + 2f) return Color.Lerp(c, Color.white, 0.25f);
                    if (gravel)
                    {
                        float g = Hash(x / 3 + (y / 3) % 2, y / 3, 8);
                        Color t = g < 0.3f ? Darker(c, 0.82f) : g > 0.75f ? Color.Lerp(c, Color.white, 0.18f) : c;
                        return (x % 3 == 0 && y % 3 == 0) ? Darker(c, 0.7f) : t;
                    }

                    if (Mathf.Sin(x * 0.18f + Mathf.Sin(y * 0.5f) * 1.5f + y * 0.9f) > 0.82f) return Darker(c, 0.88f);
                    float h = Hash(x, y, 9);
                    if (speck.HasValue && h > 0.93f) return speck.Value;
                    return h > 0.96f ? Darker(c, 0.78f) : h < 0.03f ? Color.Lerp(c, Color.white, 0.4f) : c;
                }, 0f);
        }

        /// <summary>Sommet d'un relief en dôme (pic arrondi), en y depuis le haut ; MaxValue hors du relief.</summary>
        private static float Peak(float x, float cx, float halfWidth, float peakY, float roughness = 1f)
        {
            float u = (x - cx) / halfWidth;
            if (Mathf.Abs(u) >= 1f) return float.MaxValue;
            float shape = Mathf.Pow(1f - u * u, 0.65f);
            return Floor + 6f - (Floor + 6f - peakY) * shape + (Mathf.Sin(x * 0.21f + cx) * 2.5f + Mathf.Sin(x * 0.07f) * 3f) * roughness;
        }

        /// <summary>
        /// Roche en blocs arrondis soudés : teintes voisines, chaque bloc bombé (lumière en haut à gauche), joints sombres
        /// par endroits, plus sombre au pied ; sommet encroûté (deux couleurs) si on en donne.
        /// </summary>
        private static Func<int, int, Color, Color> RockTexture(Func<float, float> topOf, Color? crustA, Color? crustB, float cell = 24f,
            Color? warm = null, Color? cool = null, bool pores = false) => (x, y, c) =>
        {
            float depth = y - topOf(x);
            if (crustA.HasValue)
            {
                if (depth < 3f) return Hash(x / 3, y, 11) > 0.6f ? crustA.Value : crustB ?? crustA.Value;
                if (depth < 7f && Hash(x / 3, y / 2, 12) > 0.55f) return crustB ?? crustA.Value;
            }

            int gx0 = Mathf.FloorToInt(x / cell), gy0 = Mathf.FloorToInt(y / cell);
            float d1 = float.MaxValue, d2 = float.MaxValue, sx = 0f, sy = 0f;
            int id = 0;
            for (int gx = gx0 - 1; gx <= gx0 + 1; gx++)
            {
                for (int gy = gy0 - 1; gy <= gy0 + 1; gy++)
                {
                    float px = (gx + 0.2f + Hash(gx, gy, 31) * 0.6f) * cell, py = (gy + 0.2f + Hash(gx, gy, 32) * 0.6f) * cell;
                    float d = Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py) * 1.4f);
                    if (d < d1) { d2 = d1; d1 = d; sx = px; sy = py; id = gx * 7919 + gy; }
                    else if (d < d2) d2 = d;
                }
            }

            float tone = Hash(id, 0, 33);
            Color t = tone < 0.3f ? Color.Lerp(c, cool ?? C(0.38f, 0.46f, 0.52f), 0.5f) : tone > 0.75f ? Color.Lerp(c, warm ?? C(0.62f, 0.56f, 0.50f), 0.45f) : c;
            float side = ((x - sx) + (y - sy)) / cell + d1 / cell * 0.5f;
            if (side < -0.25f) t = Color.Lerp(t, Color.white, side < -0.55f ? 0.16f : 0.08f);
            else if (side > 0.6f) t = Darker(t, side > 0.95f ? 0.78f : 0.88f);
            if (d2 - d1 < 1.3f && Hash(id, (int)(d2 * 3f), 34) > 0.25f) t = Darker(c, 0.70f);
            if (pores && Hash(x / 2, y / 2, 35) > 0.93f) t = Darker(c, 0.55f);
            if (Hash(x, y, 16) > 0.996f) t = Darker(c, 0.6f);
            return Darker(t, Mathf.Lerp(1f, 0.82f, Mathf.Clamp01((y - (Floor - 40f)) / 46f)));
        };

        private static void Massif(VolumeCanvas cv, Func<float, float> topOf, Color rock, Color? crustA, Color? crustB, float cell = 24f,
            Color? warm = null, Color? cool = null, bool pores = false, Func<float, float, bool> hole = null)
        {
            cv.Piece((x, y) => InWater(x, y) && y > topOf(x) && y < Floor + 6f && (hole == null || !hole(x, y)), rock, 8f,
                RockTexture(topOf, crustA, crustB, cell, warm, cool, pores), 0.7f);
        }

        private static void Boulder(VolumeCanvas cv, float cx, float rw, float rh, Color rock, Color? crustA = null, Color? crustB = null,
            float cell = 14f, bool pores = false)
        {
            float TopOf(float x) => Floor + 4f - rh * Mathf.Sqrt(Mathf.Max(0f, 1f - (x - cx) * (x - cx) / (rw * rw)));
            cv.Piece((x, y) => InWater(x, y) && Ellipse(cx, Floor + 4f, rw, rh)(x, y) && y < Floor + 5f, rock, 6f,
                RockTexture(TopOf, crustA, crustB, cell, null, null, pores), 0.7f);
        }

        // ======================================================================
        // Vie et décor
        // ======================================================================

        /// <summary>Ellipse tournée de <paramref name="angle"/> radians.</summary>
        private static Func<float, float, bool> Rotated(float cx, float cy, float rx, float ry, float angle)
        {
            float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            return (x, y) =>
            {
                float dx = x - cx, dy = y - cy;
                float u = dx * cos + dy * sin, v = -dx * sin + dy * cos;
                return u * u / (rx * rx) + v * v / (ry * ry) <= 1f;
            };
        }

        private static void Branching(VolumeCanvas cv, float bx, float by, float h, Color col)
        {
            for (int b = -2; b <= 2; b++)
            {
                float mx = bx + b * h * 0.16f, my = by - h * 0.5f;
                float tx = bx + b * h * 0.34f, ty = by - h * (1f - Mathf.Abs(b) * 0.16f);
                cv.Piece(Capsule(bx + b * 1.5f, by, mx, my, 2.8f), col, 2.5f);
                cv.Piece(Capsule(mx, my, tx, ty, 2.4f), col, 2.5f);
                cv.Piece(Capsule(mx, my, mx + (b <= 0 ? -1f : 1f) * h * 0.14f, my - h * 0.24f, 2f), col, 2.5f);
                cv.Piece(Ellipse(tx, ty, 2.6f, 2.6f), Color.Lerp(col, Color.white, 0.45f), 1.5f);
            }
        }

        private static void Table(VolumeCanvas cv, float tx, float ty, float w, Color col)
        {
            cv.Piece(Capsule(tx, ty, tx, ty - 10f, 3f), Darker(col, 0.8f), 2f);
            cv.Piece((x, y) => Ellipse(tx, ty - 13f, w, 5f)(x, y) && y < ty - 9f, col, 3f,
                (x, y, c) => ((int)Mathf.Abs(x - tx) % 5 == 0) ? Darker(c, 0.82f) : y < ty - 15f ? Color.Lerp(c, Color.white, 0.2f) : c);
        }

        private static void Sponges(VolumeCanvas cv, float sx, float sy, Color col, float scale = 1f)
        {
            foreach ((float ox, float h, float r) in new[] { (-7f, 22f, 4.5f), (0f, 32f, 5.5f), (7f, 18f, 4f) })
            {
                cv.Piece(Capsule(sx + ox * scale, sy, sx + ox * 1.3f * scale, sy - h * scale, r * scale), col, 4f, (x, y, c) => Hash(x, y, 17) > 0.9f ? Darker(c, 0.8f) : c);
                cv.Piece(Ellipse(sx + ox * 1.3f * scale, sy - h * scale - r * 0.3f * scale, r * 0.6f * scale, r * 0.35f * scale), Darker(col, 0.45f), 1f, null, 0f);
            }
        }

        private static void Anemone(VolumeCanvas cv, float ax, float ay, Color col, Color? tip = null)
        {
            cv.Piece(Ellipse(ax, ay - 4f, 9f, 6f), Darker(col, 0.7f), 3f);
            for (int k = 0; k < 11; k++)
            {
                float a = Mathf.Lerp(-1.25f, 1.25f, k / 10f);
                float len = 13f + (k % 3) * 3f;
                float ex = ax + Mathf.Sin(a) * len, ey = ay - 7f - Mathf.Cos(a) * len;
                cv.Piece(Capsule(ax + Mathf.Sin(a) * 4f, ay - 7f, ex, ey, 1.8f), col, 1.5f, null, 0.3f);
                cv.Piece(Ellipse(ex, ey, 1.8f, 1.8f), tip ?? C(1f, 0.92f, 0.94f), 1f, null, 0f);
            }
        }

        private static void SeaFan(VolumeCanvas cv, float gx, float gy, float r, Color col)
        {
            cv.Piece((x, y) => y < gy - 4f && Ellipse(gx, gy - r, r, r)(x, y) && Mathf.Abs(x - gx) < (gy - y) * 0.9f, col, 1.5f,
                (x, y, c) =>
                {
                    float ang = Mathf.Atan2(x - gx, gy - y);
                    float rad = Mathf.Sqrt((x - gx) * (x - gx) + (gy - y) * (gy - y));
                    bool rib = Mathf.Abs(Mathf.Repeat(ang * 9f, 1f) - 0.5f) > 0.38f;
                    bool ring = Mathf.Repeat(rad, 5f) < 1.1f;
                    return rib || ring ? c : Color.clear;
                }, 0.5f);
            cv.Piece(Capsule(gx, gy, gx, gy - 6f, 2f), Darker(col, 0.7f), 1.5f);
        }

        private static void Brain(VolumeCanvas cv, float bx, float by, float r, Color col) =>
            cv.Piece((x, y) => Ellipse(bx, by, r, r * 0.75f)(x, y) && y < by + 2f, col, 6f,
                (x, y, c) => Mathf.Sin((x - bx) * 0.8f + Mathf.Sin((y - by) * 0.6f) * 2.2f) > 0.45f ? Darker(c, 0.76f) : c);

        private static void Star(VolumeCanvas cv, float sx, float sy, float r, Color col) =>
            cv.Piece((x, y) =>
            {
                float dx = x - sx, dy = (y - sy) * 1.6f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Atan2(dy, dx) + 0.3f;
                return d < r * (0.38f + 0.62f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2.5f)), 2.2f));
            }, col, 2f, (x, y, c) => Hash(x, y, 23) > 0.82f ? Color.Lerp(c, Color.white, 0.4f) : c);

        private static void Urchin(VolumeCanvas cv, float ux, float uy, Color col, float size = 1f)
        {
            for (int k = 0; k < 12; k++)
            {
                float a = k / 12f * Mathf.PI;
                cv.Piece(Capsule(ux, uy - 3f, ux + Mathf.Cos(a) * 10f * size, uy - 3f - Mathf.Sin(a) * 9f * size, 0.8f), Darker(col, 0.6f), 0.5f, null, 0f);
            }

            cv.Piece((x, y) => Ellipse(ux, uy - 2f, 6f * size, 5f * size)(x, y) && y < uy, col, 4f);
        }

        private static void Shell(VolumeCanvas cv, float sx, Color col) =>
            cv.Piece((x, y) => Ellipse(sx, Floor + 4f, 5f, 3.6f)(x, y) && y < Floor + 5f, col, 2.5f,
                (x, y, c) => (int)Mathf.Abs(x - sx) % 2 == 1 ? Darker(c, 0.85f) : c);

        private static void Pebbles(VolumeCanvas cv, float x0, float x1, int count, int seed, params Color[] colors)
        {
            for (int i = 0; i < count; i++)
            {
                float px = Mathf.Lerp(x0, x1, Hash(i, seed, 51));
                float r = 3f + Hash(i, seed, 52) * 5f;
                Color col = colors[(int)(Hash(i, seed, 53) * colors.Length) % colors.Length];
                cv.Piece((x, y) => InWater(x, y) && Ellipse(px, Floor + 4f - r * 0.3f, r, r * 0.7f)(x, y), col, 4f,
                    (x, y, c) => Hash(x, y, 54) > 0.9f ? Darker(c, 0.85f) : c, 0.6f);
            }
        }

        private static void Tuft(VolumeCanvas cv, float hx, float height, Color col, Color colDark, int blades = 5)
        {
            for (int b = -blades / 2; b <= blades / 2; b++)
            {
                float hh = height * (0.6f + Hash((int)hx, b, 3) * 0.5f);
                cv.Piece(Capsule(hx + b * 3f, Floor + 1f, hx + b * 5f + Mathf.Sin(hx + b) * 3f, Floor - hh, 1.6f),
                    b % 2 == 0 ? col : colDark, 1.5f, null, 0.4f);
            }
        }

        /// <summary>Algue à feuilles : tige qui ondule et feuilles allongées de part et d'autre.</summary>
        private static void Kelp(VolumeCanvas cv, float kx, float height, Color col, float leaf = 9f, float stem = 1.8f)
        {
            int parts = Mathf.Max(3, (int)(height / 14f));
            for (int k = 0; k < parts; k++)
            {
                float y0 = Floor - k * height / parts, y1 = Floor - (k + 1) * height / parts;
                float s0 = Mathf.Sin(k * 0.8f + kx) * 4f, s1 = Mathf.Sin((k + 1) * 0.8f + kx) * 4f;
                cv.Piece(Capsule(kx + s0, y0, kx + s1, y1, stem), Darker(col, 0.8f), 1.5f, null, 0.3f);
                if (k > 0)
                {
                    float side = k % 2 == 0 ? 1f : -1f;
                    cv.Piece(Rotated(kx + s1 + side * leaf * 0.7f, y1 + 2f, leaf, 2.8f, side * -0.6f), col, 1.5f,
                        (x, y, c) => Hash(x, y, 61) > 0.9f ? Color.Lerp(c, Color.white, 0.2f) : c, 0.3f);
                }
            }
        }

        /// <summary>Laminaire : tige raide et grande lame ondulée en ruban.</summary>
        private static void Laminaria(VolumeCanvas cv, float lx, float height, Color col)
        {
            // Tige courte et raide, puis un long ruban qui ondule, aux bords froncés, nervure claire au milieu.
            float baseY = Floor - height * 0.3f, topY = Floor - height;
            cv.Piece(Capsule(lx, Floor + 2f, lx + 2f, baseY, 2.2f), Darker(col, 0.72f), 1.5f);
            float Mid(float y) => lx + 2f + Mathf.Sin((baseY - y) * 0.06f + lx) * 9f * Mathf.Clamp01((baseY - y) / 30f);
            cv.Piece((x, y) =>
            {
                if (y < topY || y > baseY + 2f) return false;
                float t = (baseY - y) / (baseY - topY);
                float half = 3f + Mathf.Sin(Mathf.Min(1f, t * 1.3f) * Mathf.PI * 0.75f) * 6f + Mathf.Sin(y * 0.9f) * 0.9f;
                if (t > 0.9f) half *= (1f - t) / 0.1f;
                return Mathf.Abs(x - Mid(y)) < half;
            }, col, 2f, (x, y, c) =>
            {
                float d = x - Mid(y);
                if (Mathf.Abs(d) < 0.8f) return Color.Lerp(c, C(0.86f, 0.78f, 0.46f), 0.35f);
                if (Mathf.Sin(y * 0.9f + d * 0.4f) > 0.86f) return Darker(c, 0.82f);
                return Hash(x, y, 62) > 0.94f ? Color.Lerp(c, Color.white, 0.2f) : c;
            }, 0.4f);
        }

        /// <summary>Racine ou branche : suite de segments qui s'amincissent, écorce striée.</summary>
        private static void Branch(VolumeCanvas cv, Color col, float r0, float r1, params Vector2[] points)
        {
            for (int i = 0; i < points.Length - 1; i++)
            {
                float r = Mathf.Lerp(r0, r1, i / (float)Mathf.Max(1, points.Length - 2));
                Vector2 a = points[i], b = points[i + 1];
                cv.Piece((x, y) => InWater(x, y) && Capsule(a.x, a.y, b.x, b.y, r)(x, y), col, r * 0.9f,
                    (x, y, c) => (x + y * 3) % 7 == 0 ? Darker(c, 0.8f) : (x * 3 + y) % 11 == 0 ? Color.Lerp(c, Color.white, 0.12f) : c, 0.6f);
            }
        }

        private static void DeadLeaf(VolumeCanvas cv, float lx, float ly, float angle, Color col) =>
            cv.Piece(Rotated(lx, ly, 8f, 3.4f, angle), col, 1.5f, (x, y, c) => Mathf.Abs(y - ly) < 0.6f ? Darker(c, 0.75f) : c, 0.3f);

        // ======================================================================
        // Les salles
        // ======================================================================

        /// <summary>Lac : eau verte et claire, nénuphars vus d'en dessous, gravier, galets, souche aux racines, rochers moussus, herbiers, moules.</summary>
        public static Color[,] Lake(Color[,] room16) => Compose(room16, cv =>
        {
            Color rock = C(0.50f, 0.50f, 0.46f), moss = C(0.38f, 0.58f, 0.28f), mossDark = C(0.28f, 0.44f, 0.22f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.54f, 0.80f, 0.66f), Deep = C(0.14f, 0.34f, 0.28f), Far = C(0.18f, 0.40f, 0.32f), Near = C(0.14f, 0.32f, 0.26f),
                Backdrop = (x, y, c) =>
                {
                    // Herbes hautes au loin, qui ondulent.
                    float kx = Mathf.Repeat(x + Mathf.Sin(y * 0.06f + x / 23) * 5f, 23f);
                    return kx < 2f && y > 96f + Hash(x / 23, 0, 71) * 30f && Hash(x / 23, 1, 72) > 0.35f ? Color.Lerp(c, C(0.18f, 0.40f, 0.28f), 0.3f) : c;
                },
            });

            // Nénuphars vus d'en dessous : feuilles sombres contre la surface, longues tiges.
            foreach ((float px, float pw) in new[] { (170f, 24f), (226f, 16f), (520f, 26f), (690f, 20f) })
            {
                float sway = Mathf.Sin(px) * 12f;
                for (int k = 0; k < 5; k++)
                {
                    float y0 = WaterLine + 5f + (Floor - WaterLine - 5f) * k / 5f, y1 = WaterLine + 5f + (Floor - WaterLine - 5f) * (k + 1) / 5f;
                    cv.Piece(Capsule(px + Mathf.Sin(k * 0.7f) * sway, y0, px + Mathf.Sin((k + 1) * 0.7f) * sway, y1, 1.1f), C(0.40f, 0.58f, 0.30f), 1f, null, 0f);
                }
                cv.Piece((x, y) => Ellipse(px, WaterLine + 3f, pw, 3.6f)(x, y) && y >= WaterLine + 1f && !(Mathf.Abs(x - px - pw * 0.5f) < 3f && y < WaterLine + 5f),
                    C(0.22f, 0.40f, 0.20f), 1.5f, (x, y, c) => (int)(x - px) % 6 == 0 ? Darker(c, 0.85f) : c, 0.4f);
            }

            DrawSand(cv, C(0.62f, 0.56f, 0.44f), true);

            // Rochers moussus, souche aux racines.
            Massif(cv, x => Peak(x, 170f, 70f, 132f), rock, moss, mossDark, 20f);
            Boulder(cv, 262f, 26f, 20f, rock, moss, mossDark);
            Massif(cv, x => Mathf.Min(Peak(x, 720f, 64f, 124f), Peak(x, 650f, 34f, 160f)), rock, moss, mossDark, 20f);

            Color bark = C(0.42f, 0.30f, 0.20f);
            cv.Piece((x, y) => InWater(x, y) && y > Floor - 64f && y < Floor + 4f && Mathf.Abs(x - 470f) < 20f + Mathf.Max(0f, y - (Floor - 18f)) * 0.9f, bark, 5f,
                (x, y, c) => (x * 2 + y / 5) % 7 == 0 ? Darker(c, 0.72f) : Hash(x / 2, y / 3, 73) > 0.85f ? Color.Lerp(c, C(0.56f, 0.44f, 0.30f), 0.5f) : c, 0.7f);
            cv.Piece(Ellipse(470f, Floor - 64f, 20f, 5f), C(0.66f, 0.52f, 0.34f), 2f, (x, y, c) => Mathf.Repeat(Mathf.Sqrt((x - 470f) * (x - 470f) + (y - Floor + 64f) * (y - Floor + 64f) * 16f), 5f) < 1.2f ? Darker(c, 0.8f) : c);   // cernes
            Branch(cv, bark, 4.5f, 2f, new Vector2(452f, Floor - 6f), new Vector2(430f, Floor + 1f), new Vector2(404f, Floor + 3f));
            Branch(cv, bark, 4.5f, 2f, new Vector2(488f, Floor - 6f), new Vector2(512f, Floor), new Vector2(540f, Floor + 4f));
            Branch(cv, bark, 3f, 1.6f, new Vector2(486f, Floor - 40f), new Vector2(504f, Floor - 56f), new Vector2(512f, Floor - 72f));
            cv.Piece(Ellipse(476f, Floor - 30f, 7f, 4f), moss, 1.5f);

            foreach ((float ex, float h) in new[] { (300f, 70f), (350f, 52f), (602f, 80f), (770f, 60f) }) Kelp(cv, ex, h, C(0.36f, 0.62f, 0.30f), 6f, 1.3f);   // élodées
            foreach (float tx in new[] { 128f, 330f, 360f, 590f, 610f, 760f }) Tuft(cv, tx, 22f, C(0.34f, 0.62f, 0.32f), C(0.24f, 0.48f, 0.26f));
            Pebbles(cv, 300f, 420f, 9, 1, C(0.60f, 0.56f, 0.50f), C(0.72f, 0.62f, 0.46f), C(0.46f, 0.48f, 0.50f), C(0.70f, 0.48f, 0.36f));
            Pebbles(cv, 540f, 640f, 7, 2, C(0.60f, 0.56f, 0.50f), C(0.72f, 0.62f, 0.46f), C(0.46f, 0.48f, 0.50f));
            foreach (float mx in new[] { 236f, 566f, 584f })
            {
                cv.Piece(Rotated(mx, Floor + 1f, 6f, 3f, -0.4f), C(0.16f, 0.18f, 0.26f), 2.5f, (x, y, c) => (int)(x - mx) % 3 == 0 ? C(0.26f, 0.32f, 0.44f) : c);   // moules
            }
        });

        /// <summary>Amazonie : eau noire couleur thé, racines et branches qui plongent, tronc couché, plantes épées, feuilles mortes.</summary>
        public static Color[,] Amazon(Color[,] room16) => Compose(room16, cv =>
        {
            Color bark = C(0.32f, 0.22f, 0.14f), barkLight = C(0.46f, 0.32f, 0.20f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.70f, 0.52f, 0.24f), Deep = C(0.16f, 0.08f, 0.04f), Far = C(0.30f, 0.17f, 0.08f), Near = C(0.20f, 0.11f, 0.05f), Rays = 0.18f,
                Air = C(0.16f, 0.14f, 0.10f),
                Backdrop = (x, y, c) =>
                {
                    // Racines lointaines qui pendent de la berge.
                    float rx = Mathf.Repeat(x + Mathf.Sin(y * 0.04f + x / 61) * 10f, 61f);
                    float rootEnd = 70f + Hash(x / 61, 0, 81) * 60f;
                    return rx < 6f - (y - WaterLine) * 0.04f && y < rootEnd && y > WaterLine + 2 ? Color.Lerp(c, C(0.18f, 0.11f, 0.06f), 0.4f) : c;
                },
            });

            // Feuilles flottantes vues d'en dessous.
            foreach ((float fx, float fw) in new[] { (150f, 12f), (300f, 18f), (318f, 10f), (610f, 14f), (740f, 16f) })
            {
                cv.Piece((x, y) => Ellipse(fx, WaterLine + 2f, fw, 2.6f)(x, y) && y >= WaterLine + 1f, C(0.24f, 0.34f, 0.14f), 1f, null, 0.3f);
            }

            DrawSand(cv, C(0.80f, 0.70f, 0.50f));
            for (int i = 0; i < 40; i++)
            {
                float lx = Mathf.Lerp(Left + 10, Right - 10, Hash(i, 1, 82)), ly = SandTop(lx) + 3f + Hash(i, 2, 83) * 9f;
                Color col = Hash(i, 3, 84) > 0.5f ? C(0.62f, 0.34f, 0.14f) : Hash(i, 4, 85) > 0.5f ? C(0.48f, 0.26f, 0.12f) : C(0.74f, 0.52f, 0.22f);
                DeadLeaf(cv, lx, ly, (Hash(i, 5, 86) - 0.5f) * 2.4f, col);
            }

            // Grandes racines qui plongent depuis la surface jusqu'au fond.
            Branch(cv, bark, 9f, 4f, new Vector2(150f, WaterLine), new Vector2(170f, 70f), new Vector2(196f, 120f), new Vector2(214f, 160f), new Vector2(240f, Floor + 4f));
            Branch(cv, bark, 6f, 3f, new Vector2(184f, 96f), new Vector2(160f, 140f), new Vector2(146f, Floor + 4f));
            Branch(cv, bark, 4f, 2f, new Vector2(204f, 140f), new Vector2(228f, 152f), new Vector2(262f, Floor + 2f));
            Branch(cv, barkLight, 7f, 3f, new Vector2(700f, WaterLine), new Vector2(684f, 80f), new Vector2(690f, 130f), new Vector2(660f, Floor + 4f));
            Branch(cv, bark, 5f, 2.5f, new Vector2(690f, 110f), new Vector2(724f, 150f), new Vector2(744f, Floor + 4f));
            Branch(cv, bark, 3f, 1.5f, new Vector2(760f, WaterLine), new Vector2(752f, 90f), new Vector2(770f, 140f));

            // Tronc couché en travers, moussu.
            cv.Piece((x, y) => InWater(x, y) && Capsule(330f, Floor - 6f, 560f, Floor - 14f, 11f)(x, y), bark, 8f,
                (x, y, c) => (x / 3 + y) % 6 == 0 ? Darker(c, 0.75f) : y < Floor - 20f + (x - 330f) * -0.035f && Hash(x / 2, y, 87) > 0.4f ? C(0.36f, 0.48f, 0.20f) : c, 0.7f);
            cv.Piece(Ellipse(560f, Floor - 14f, 5f, 10f), C(0.62f, 0.46f, 0.28f), 2f, (x, y, c) => Mathf.Repeat(Mathf.Abs(y - Floor + 14f) + Mathf.Abs(x - 560f) * 2f, 4f) < 1f ? Darker(c, 0.8f) : c);

            // Plantes épées en rosette.
            foreach ((float sx, float h) in new[] { (270f, 46f), (430f, 34f), (600f, 52f), (300f, 28f) })
            {
                for (int b = -3; b <= 3; b++)
                {
                    float a = b * 0.28f;
                    float ex = sx + Mathf.Sin(a) * h, ey = Floor - Mathf.Cos(a) * h * (1f - Mathf.Abs(b) * 0.08f);
                    cv.Piece(Rotated((sx + ex) / 2f, (Floor + ey) / 2f, h * 0.5f, 3.6f, Mathf.Atan2(ey - Floor, ex - sx)), b % 2 == 0 ? C(0.32f, 0.58f, 0.22f) : C(0.24f, 0.46f, 0.18f), 2f,
                        (x, y, c) => Hash(x, y, 88) > 0.92f ? Color.Lerp(c, Color.white, 0.2f) : c, 0.4f);
                }
            }

            Pebbles(cv, 460f, 560f, 5, 3, C(0.56f, 0.48f, 0.38f), C(0.40f, 0.34f, 0.28f));
        });

        /// <summary>Japon : mer bleu profond, sable gris semé de noir, rochers volcaniques poreux, sargasses brunes, lanterne de pierre engloutie.</summary>
        public static Color[,] Japan(Color[,] room16) => Compose(room16, cv =>
        {
            Color basalt = C(0.30f, 0.30f, 0.34f), coralline = C(0.70f, 0.42f, 0.58f), algae = C(0.40f, 0.52f, 0.30f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.40f, 0.66f, 0.82f), Deep = C(0.06f, 0.18f, 0.36f), Far = C(0.10f, 0.24f, 0.42f), Near = C(0.08f, 0.18f, 0.32f),
            });
            DrawSand(cv, C(0.62f, 0.62f, 0.62f), false, C(0.18f, 0.18f, 0.20f));

            Massif(cv, x => Mathf.Min(Peak(x, 180f, 72f, 100f), Peak(x, 250f, 40f, 146f)), basalt, coralline, algae, 18f, C(0.42f, 0.38f, 0.40f), C(0.22f, 0.24f, 0.30f), true);
            Massif(cv, x => Peak(x, 690f, 96f, 110f), basalt, coralline, algae, 18f, C(0.42f, 0.38f, 0.40f), C(0.22f, 0.24f, 0.30f), true,
                Ellipse(700f, Floor + 2f, 22f, 26f));
            Boulder(cv, 420f, 22f, 16f, basalt, coralline, algae, 12f, true);

            // Sargasses : tiges brunes, petits flotteurs ronds, feuilles.
            Color sarg = C(0.60f, 0.46f, 0.18f);
            foreach ((float sx, float h) in new[] { (140f, 80f), (300f, 70f), (560f, 90f), (610f, 64f), (760f, 76f) })
            {
                Kelp(cv, sx, h, sarg, 7f, 1.4f);
                for (int k = 1; k < 6; k++)
                {
                    float by = Floor - h * k / 6f, bx = sx + Mathf.Sin(k * 1.7f + sx) * 9f;
                    cv.Piece(Ellipse(bx, by, 2.4f, 2.4f), C(0.76f, 0.62f, 0.26f), 1.5f, null, 0.2f);
                }
            }

            // Lanterne de pierre engloutie, un peu penchée dans le sable.
            Color stone = C(0.64f, 0.64f, 0.60f);
            Func<int, int, Color, Color> lichen = (x, y, c) => Hash(x / 2, y / 2, 91) > 0.86f ? C(0.48f, 0.56f, 0.40f) : Hash(x, y, 92) > 0.95f ? Darker(c, 0.75f) : c;
            cv.Piece(Box(470, Floor - 8f, 510, Floor + 4f), stone, 3f, lichen);
            cv.Piece(Box(482, Floor - 34f, 498, Floor - 8f), stone, 3f, lichen);
            cv.Piece(Box(468, Floor - 40f, 512, Floor - 33f), stone, 3f, lichen);
            cv.Piece(Box(474, Floor - 58f, 506, Floor - 40f), stone, 3f, (x, y, c) => x > 484 && x < 496 && y > Floor - 54f && y < Floor - 44f ? C(0.10f, 0.14f, 0.22f) : lichen(x, y, c));
            cv.Piece((x, y) => y > Floor - 72f && y < Floor - 57f && Mathf.Abs(x - 490f) < 30f - (Floor - 57f - y) * 1.6f, stone, 3f, lichen);
            cv.Piece(Ellipse(490f, Floor - 74f, 4f, 4f), stone, 2f, lichen);

            Urchin(cv, 380f, Floor + 3f, C(0.20f, 0.12f, 0.24f));
            Urchin(cv, 586f, Floor + 3f, C(0.20f, 0.12f, 0.24f), 0.8f);
            Star(cv, 540f, Floor + 4f, 10f, C(0.92f, 0.46f, 0.22f));
            Anemone(cv, 690f, 114f, C(0.92f, 0.70f, 0.40f));
            Shell(cv, 446f, C(0.92f, 0.86f, 0.80f));
            Shell(cv, 620f, C(0.86f, 0.72f, 0.66f));
        });

        /// <summary>Grande Barrière : turquoise lumineux, sable blanc, jardin de coraux serré, bénitier géant, anémone.</summary>
        public static Color[,] Reef(Color[,] room16) => Compose(room16, cv =>
        {
            Color rock = C(0.62f, 0.58f, 0.56f), pinkCrust = C(0.90f, 0.56f, 0.62f), greenCrust = C(0.52f, 0.72f, 0.46f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.52f, 0.90f, 0.90f), Deep = C(0.12f, 0.52f, 0.66f), Far = C(0.18f, 0.56f, 0.68f), Near = C(0.14f, 0.46f, 0.60f), Rays = 0.2f,
            });
            DrawSand(cv, C(0.96f, 0.92f, 0.80f));

            float LeftTop(float x) => Mathf.Min(Peak(x, 180f, 70f, 118f), Peak(x, 260f, 34f, 150f));
            float RightTop(float x) => Mathf.Min(Peak(x, 700f, 82f, 112f), Peak(x, 600f, 36f, 156f));
            Massif(cv, LeftTop, rock, pinkCrust, greenCrust, 18f);
            Massif(cv, RightTop, rock, pinkCrust, greenCrust, 18f);
            Boulder(cv, 430f, 30f, 22f, rock, pinkCrust, greenCrust);

            Color pink = C(0.98f, 0.50f, 0.62f), orange = C(1f, 0.62f, 0.26f), purple = C(0.66f, 0.42f, 0.88f);
            Color yellow = C(1f, 0.84f, 0.34f), mint = C(0.40f, 0.82f, 0.68f), blue = C(0.40f, 0.62f, 0.96f), red = C(0.90f, 0.30f, 0.36f);
            Branching(cv, 136f, LeftTop(136f) + 3f, 28f, blue);
            Table(cv, 178f, LeftTop(178f) + 4f, 22f, mint);
            Branching(cv, 216f, LeftTop(216f) + 3f, 22f, pink);
            Sponges(cv, 254f, LeftTop(254f) + 4f, purple, 0.8f);
            Brain(cv, 150f, Floor - 1f, 12f, yellow);
            SeaFan(cv, 296f, Floor - 2f, 22f, red);
            Anemone(cv, 430f, 168f, C(0.96f, 0.56f, 0.40f));
            Branching(cv, 370f, Floor + 2f, 26f, orange);
            Brain(cv, 488f, Floor - 1f, 10f, C(0.70f, 0.86f, 0.52f));
            Branching(cv, 528f, Floor + 2f, 20f, purple);
            SeaFan(cv, 600f, RightTop(600f) + 3f, 18f, C(0.96f, 0.66f, 0.30f));
            Branching(cv, 652f, RightTop(652f) + 3f, 28f, yellow);
            Table(cv, 704f, RightTop(704f) + 4f, 26f, C(0.66f, 0.56f, 0.86f));
            Branching(cv, 752f, RightTop(752f) + 3f, 22f, pink);
            Sponges(cv, 680f, Floor + 3f, orange);
            Brain(cv, 744f, Floor - 1f, 12f, blue);

            // Bénitier géant : coquille ondulée, manteau bleu tacheté.
            cv.Piece((x, y) => Ellipse(456f, Floor - 2f, 20f, 9f)(x, y) && y < Floor + 4f, C(0.86f, 0.84f, 0.76f), 4f,
                (x, y, c) => Mathf.Sin((x - 456f) * 0.7f) > 0.5f ? Darker(c, 0.82f) : c);
            cv.Piece((x, y) => Ellipse(456f, Floor - 8f, 15f, 3f)(x, y), C(0.26f, 0.48f, 0.86f), 1.5f,
                (x, y, c) => Hash(x, y, 93) > 0.75f ? C(0.50f, 0.92f, 0.90f) : c);

            Star(cv, 330f, Floor + 4f, 10f, C(0.30f, 0.52f, 0.96f));
            Shell(cv, 560f, C(0.98f, 0.86f, 0.80f));
            Shell(cv, 400f, C(0.96f, 0.76f, 0.70f));
        });

        /// <summary>Maldives : grand bleu (turquoise en haut, nuit en bas), requin et banc de poissons au loin, sable blanc, pâté de corail, anguilles jardinières.</summary>
        public static Color[,] Atoll(Color[,] room16) => Compose(room16, cv =>
        {
            Color rock = C(0.60f, 0.58f, 0.60f), pinkCrust = C(0.88f, 0.56f, 0.64f), greenCrust = C(0.48f, 0.70f, 0.52f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.42f, 0.86f, 0.92f), Deep = C(0.04f, 0.12f, 0.32f), Far = C(0.06f, 0.18f, 0.38f), Near = C(0.06f, 0.16f, 0.34f), Rays = 0.22f,
                FarBase = 150f, NearBase = 170f,
                Backdrop = (x, y, c) =>
                {
                    // Au loin, un requin de récif vu de profil (nage vers la gauche) et un banc de petits poissons.
                    Color shadow = C(0.08f, 0.22f, 0.40f);
                    float dx = x - 330f, dy = y - 84f;
                    if (dx > -46f && dx < 40f)
                    {
                        float u = (dx + 46f) / 86f;                                    // 0 au museau, 1 à la queue
                        float half = 8.5f * Mathf.Pow(Mathf.Sin(Mathf.Min(1f, u * 1.15f) * Mathf.PI * 0.92f), 0.8f) + 0.8f;
                        if (Mathf.Abs(dy - u * 2f) < half) return Color.Lerp(c, shadow, 0.5f);
                    }

                    if (dx >= 36f && dx < 54f && Mathf.Abs(dy - 2f) < 1.5f + (dx - 36f) * 0.9f && Mathf.Abs(dy - 2f) > (dx - 36f) * 0.35f - 1f) return Color.Lerp(c, shadow, 0.5f);   // queue fourchue
                    if (dx > -12f && dx < 6f && dy < -6f && dy > -20f + (dx + 12f) * 0.75f && dy > -6f - (6f - dx) * 1.1f) return Color.Lerp(c, shadow, 0.5f);                      // dorsale
                    if (dx > -16f && dx < -2f && dy > 6f && dy < 6f + (dx + 16f) * 0.7f && dy < 18f) return Color.Lerp(c, shadow, 0.45f);                                          // pectorale
                    for (int i = 0; i < 14; i++)
                    {
                        float fx = 520f + Hash(i, 0, 121) * 120f + Mathf.Sin(i) * 6f, fy = 60f + Hash(i, 1, 122) * 34f;
                        float fdx = x - fx, fdy = y - fy;
                        if ((fdx * fdx) / 16f + fdy * fdy / 2.2f < 1f || (fdx > 3f && fdx < 6.5f && Mathf.Abs(fdy) < (fdx - 3f) * 0.7f)) return Color.Lerp(c, shadow, 0.4f);
                    }

                    return c;
                },
            });
            DrawSand(cv, C(0.96f, 0.94f, 0.86f));

            float Bommie(float x) => Mathf.Min(Peak(x, 560f, 110f, 112f), Peak(x, 650f, 50f, 140f));
            Massif(cv, Bommie, rock, pinkCrust, greenCrust, 18f);
            Boulder(cv, 190f, 34f, 22f, rock, pinkCrust, greenCrust);

            Color pink = C(0.98f, 0.52f, 0.64f), orange = C(1f, 0.62f, 0.28f), purple = C(0.66f, 0.44f, 0.88f), yellow = C(1f, 0.84f, 0.36f);
            Table(cv, 500f, Bommie(500f) + 4f, 28f, C(0.58f, 0.80f, 0.70f));
            Branching(cv, 548f, Bommie(548f) + 3f, 30f, pink);
            SeaFan(cv, 598f, Bommie(598f) + 3f, 24f, purple);
            Anemone(cv, 648f, Bommie(648f) + 3f, C(1f, 0.70f, 0.40f));
            Sponges(cv, 470f, Floor + 3f, yellow, 0.9f);
            Brain(cv, 700f, Floor - 1f, 12f, orange);
            Branching(cv, 190f, 170f, 22f, orange);
            Brain(cv, 230f, Floor - 1f, 9f, purple);

            // Anguilles jardinières qui sortent du sable.
            foreach ((float ex, float h, float lean) in new[] { (290f, 34f, 0.2f), (306f, 26f, 0.1f), (322f, 40f, 0.3f), (346f, 22f, 0.05f), (370f, 32f, 0.25f), (392f, 28f, 0.15f) })
            {
                float tx = ex + lean * h, ty = Floor - h;
                cv.Piece(Union(Capsule(ex, Floor + 2f, ex + lean * h * 0.4f, Floor - h * 0.6f, 2f), Capsule(ex + lean * h * 0.4f, Floor - h * 0.6f, tx, ty, 2f)),
                    C(0.90f, 0.88f, 0.76f), 1.5f, (x, y, c) => Hash(x, y, 94) > 0.8f ? C(0.30f, 0.30f, 0.30f) : c, 0.3f);
                cv.Piece(Ellipse(tx + 2f, ty, 3f, 2.2f), C(0.92f, 0.90f, 0.80f), 1.5f, (x, y, c) => x == (int)(tx + 3f) && y == (int)ty ? C(0.05f, 0.05f, 0.05f) : c, 0f);
                cv.Piece(Ellipse(ex, Floor + 3f, 3.5f, 1.4f), C(0.70f, 0.66f, 0.56f), 1f, null, 0f);   // trou
            }

            Star(cv, 430f, Floor + 4f, 9f, C(0.96f, 0.40f, 0.30f));
            Shell(cv, 250f, C(0.98f, 0.86f, 0.82f));
            Shell(cv, 740f, C(0.94f, 0.80f, 0.90f));
        });

        /// <summary>Côte des Squelettes : Atlantique froid vert-de-gris, forêt de kelp et proue d'épave au loin, sable gris, ossements de baleine.</summary>
        public static Color[,] Skeleton(Color[,] room16) => Compose(room16, cv =>
        {
            Color rock = C(0.40f, 0.42f, 0.40f), bone = C(0.88f, 0.84f, 0.72f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.48f, 0.64f, 0.56f), Deep = C(0.08f, 0.18f, 0.18f), Far = C(0.12f, 0.24f, 0.22f), Near = C(0.08f, 0.18f, 0.18f), Rays = 0.12f,
                Backdrop = (x, y, c) =>
                {
                    // Forêt de kelp au loin.
                    float kx = Mathf.Repeat(x + Mathf.Sin(y * 0.05f + x / 34) * 6f, 34f);
                    if (kx < 2.5f && y > 50f + Hash(x / 34, 0, 95) * 30f) c = Color.Lerp(c, C(0.14f, 0.26f, 0.18f), 0.4f);

                    // Proue d'épave posée au fond, pointée vers la gauche : coque, hublots, mât cassé penché.
                    Color wreck = C(0.08f, 0.17f, 0.17f);
                    if (x > 540f && x < 790f)
                    {
                        float deck = 96f + (x - 540f) * 0.12f;
                        float depth = Mathf.Min(1f, (x - 540f) / 90f) * 80f;
                        if (y > deck && y < deck + depth)
                        {
                            bool porthole = Mathf.Abs(y - deck - 16f) < 2.5f && Mathf.Repeat(x - 600f, 22f) < 5f && x > 600f;
                            bool plank = Mathf.Repeat(y - deck, 9f) < 1f;
                            return Color.Lerp(c, wreck, porthole ? 0.3f : plank ? 0.62f : 0.55f);
                        }
                    }

                    if (Mathf.Abs((x - 660f) + (y - 108f) * 0.5f) < 1.8f && y > 44f && y < 108f) return Color.Lerp(c, wreck, 0.5f);   // mât
                    if (Mathf.Abs(y - 62f + (x - 678f) * 0.1f) < 1.2f && x > 664f && x < 700f) return Color.Lerp(c, wreck, 0.45f);    // vergue
                    return c;
                },
            });
            DrawSand(cv, C(0.60f, 0.60f, 0.56f), false, C(0.36f, 0.36f, 0.34f));

            Massif(cv, x => Peak(x, 170f, 66f, 120f), rock, C(0.42f, 0.56f, 0.40f), C(0.56f, 0.52f, 0.36f), 18f);
            Boulder(cv, 740f, 32f, 24f, rock, C(0.42f, 0.56f, 0.40f), C(0.56f, 0.52f, 0.36f));

            // Cage thoracique de baleine : colonne à demi enfouie et côtes qui montent en se courbant vers l'arrière.
            cv.Piece((x, y) => InWater(x, y) && Capsule(320f, Floor - 2f, 520f, Floor - 6f, 5f)(x, y), bone, 3f,
                (x, y, c) => Mathf.Repeat(x, 14f) < 2f ? Darker(c, 0.75f) : c);
            for (int i = 0; i < 6; i++)
            {
                float bx = 340f + i * 32f, h = 62f - Mathf.Abs(i - 2.5f) * 10f, reach = 26f - i * 1.5f;
                var pts = new Vector2[8];
                for (int k = 0; k < 8; k++)
                {
                    float t = k / 7f;
                    pts[k] = new Vector2(bx - (1f - Mathf.Cos(t * Mathf.PI * 0.5f)) * reach, Floor - 4f - Mathf.Sin(t * Mathf.PI * 0.5f) * h);
                }

                Branch(cv, bone, 4f, 1.8f, pts);
            }

            // Vertèbres (corps rond, apophyses) et crâne à demi enfoui.
            foreach ((float vx, float vy) in new[] { (300f, Floor - 4f), (512f, Floor - 2f), (548f, Floor) })
            {
                cv.Piece(Union(Ellipse(vx, vy, 9f, 7f), Capsule(vx, vy - 4f, vx - 2f, vy - 18f, 2.4f), Capsule(vx - 8f, vy, vx - 18f, vy - 4f, 2f), Capsule(vx + 8f, vy, vx + 18f, vy - 4f, 2f)),
                    bone, 3f, (x, y, c) => Hash(x, y, 96) > 0.9f ? Darker(c, 0.82f) : c);
            }

            cv.Piece((x, y) => Ellipse(610f, Floor + 2f, 30f, 13f)(x, y) && y < Floor + 4f, bone, 6f,
                (x, y, c) => Ellipse(600f, Floor - 4f, 5f, 3.5f)(x, y) ? C(0.12f, 0.12f, 0.12f) : Hash(x, y, 97) > 0.9f ? Darker(c, 0.82f) : c);

            Kelp(cv, 140f, 120f, C(0.48f, 0.44f, 0.20f), 10f);
            Kelp(cv, 236f, 90f, C(0.42f, 0.40f, 0.18f), 9f);
            Kelp(cv, 690f, 110f, C(0.48f, 0.44f, 0.20f), 10f);
            Star(cv, 470f, Floor + 4f, 9f, C(0.90f, 0.52f, 0.30f));
            Anemone(cv, 170f, 124f, C(0.90f, 0.86f, 0.80f), C(0.96f, 0.60f, 0.66f));
        });

        /// <summary>Fjords : eau froide bleu-vert sombre, rochers aux algues roses, laminaires, oursins, étoiles de mer, moules.</summary>
        public static Color[,] Fjord(Color[,] room16) => Compose(room16, cv =>
        {
            Color rock = C(0.42f, 0.46f, 0.50f), pinkCrust = C(0.86f, 0.52f, 0.60f), darkPink = C(0.70f, 0.38f, 0.48f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.38f, 0.60f, 0.64f), Deep = C(0.05f, 0.14f, 0.20f), Far = C(0.10f, 0.22f, 0.28f), Near = C(0.06f, 0.16f, 0.22f), Rays = 0.12f,
                FarBase = 96f, NearBase = 132f,
            });
            DrawSand(cv, C(0.46f, 0.48f, 0.48f), true);

            float LeftTop(float x) => Mathf.Min(Peak(x, 170f, 80f, 84f, 1.6f), Peak(x, 268f, 40f, 140f, 1.6f));
            float RightTop(float x) => Mathf.Min(Peak(x, 700f, 84f, 96f, 1.6f), Peak(x, 600f, 40f, 150f, 1.6f));
            Massif(cv, LeftTop, rock, pinkCrust, darkPink, 22f, C(0.52f, 0.52f, 0.54f), C(0.30f, 0.38f, 0.46f));
            Massif(cv, RightTop, rock, pinkCrust, darkPink, 22f, C(0.52f, 0.52f, 0.54f), C(0.30f, 0.38f, 0.46f));
            Boulder(cv, 430f, 26f, 18f, rock, pinkCrust, darkPink);

            Color lam = C(0.56f, 0.44f, 0.18f);
            Laminaria(cv, 150f, 130f, lam);
            Laminaria(cv, 330f, 110f, C(0.50f, 0.40f, 0.16f));
            Laminaria(cv, 372f, 90f, lam);
            Laminaria(cv, 520f, 120f, C(0.50f, 0.40f, 0.16f));
            Laminaria(cv, 740f, 126f, lam);

            Urchin(cv, 230f, 152f, C(0.66f, 0.20f, 0.30f));
            Urchin(cv, 470f, Floor + 3f, C(0.48f, 0.20f, 0.46f));
            Urchin(cv, 640f, 156f, C(0.66f, 0.20f, 0.30f), 0.8f);
            Star(cv, 400f, Floor + 4f, 11f, C(0.92f, 0.40f, 0.22f));
            Star(cv, 700f, 104f, 9f, C(0.74f, 0.32f, 0.58f));
            foreach (float mx in new[] { 290f, 300f, 312f, 560f, 572f })
            {
                cv.Piece(Rotated(mx, Floor + 1f, 6f, 3f, -0.5f), C(0.12f, 0.14f, 0.24f), 2.5f, (x, y, c) => (int)(x - mx) % 3 == 0 ? C(0.24f, 0.30f, 0.46f) : c);
            }

            Anemone(cv, 168f, 88f, C(0.94f, 0.88f, 0.80f), C(1f, 0.70f, 0.40f));
        });

        /// <summary>Baie d'Ha Long : eau émeraude, pitons calcaires au loin et dans le bassin, herbiers, bambous d'eau, sable clair.</summary>
        public static Color[,] HaLong(Color[,] room16) => Compose(room16, cv =>
        {
            Color lime = C(0.66f, 0.68f, 0.64f), green = C(0.40f, 0.62f, 0.30f), greenDark = C(0.28f, 0.48f, 0.24f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.48f, 0.82f, 0.68f), Deep = C(0.08f, 0.34f, 0.32f), Far = C(0.12f, 0.40f, 0.36f), Near = C(0.10f, 0.32f, 0.30f), Rays = 0.18f,
                FarBase = 160f,
                Backdrop = (x, y, c) =>
                {
                    // Pitons lointains, hauts et arrondis.
                    foreach ((float px, float pw, float top) in new[] { (190f, 22f, 70f), (250f, 16f, 96f), (470f, 26f, 60f), (530f, 14f, 104f), (700f, 20f, 80f) })
                    {
                        float u = (x - px) / pw;
                        if (Mathf.Abs(u) < 1f && y > top + u * u * 26f) return Color.Lerp(c, C(0.14f, 0.40f, 0.36f), 0.42f);
                    }

                    return c;
                },
            });
            DrawSand(cv, C(0.90f, 0.86f, 0.70f));

            // Petits pitons calcaires : tours arrondies, sillons verticaux, sommets verdoyants.
            // Pitons de karst : flancs bombés et irréguliers, encoche rongée au pied, sommet arrondi couvert de verdure,
            // touffes sur les corniches, sillons verticaux.
            foreach ((float px, float pw, float top, float lean) in new[] { (170f, 30f, 80f, 10f), (234f, 18f, 128f, -6f), (604f, 22f, 112f, 8f), (690f, 36f, 72f, -12f), (756f, 17f, 138f, 5f) })
            {
                float Half(float y)
                {
                    float t = (y - top) / (Floor + 6f - top);
                    if (t < 0f || t > 1f) return -1f;
                    float hw = pw * (0.62f + 0.38f * Mathf.Sin(Mathf.Min(1f, t * 1.4f) * Mathf.PI * 0.6f));
                    if (t < 0.14f) hw *= Mathf.Sqrt(t / 0.14f);
                    if (t > 0.8f) hw *= 0.8f + Mathf.Abs(t - 0.9f) * 2f;
                    return hw + Mathf.Sin(y * 0.33f + px) * 1.8f + (Hash((int)y / 3, (int)px, 105) - 0.5f) * 2.4f;
                }

                float Center(float y) => px + (y - top) / (Floor - top) * lean;
                bool Inside(float x, float y) => InWater(x, y) && y < Floor + 6f && Mathf.Abs(x - Center(y)) < Half(y);

                cv.Piece(Inside, lime, 9f,
                    (x, y, c) =>
                    {
                        float t = (y - top) / (Floor - top);
                        float dx = x - Center(y);
                        if (t < 0.12f + Hash(x / 3, 0, 101) * 0.06f) return Hash(x / 2, y / 2, 101) > 0.4f ? green : greenDark;
                        bool ledge = Mathf.Sin(y * 0.11f + px) > 0.9f && dx < -Half(y) + 7f;
                        if (ledge && Hash(x / 2, y / 2, 106) > 0.3f) return Hash(x, y, 107) > 0.5f ? green : greenDark;
                        float groove = Mathf.Sin(dx * 0.5f + Mathf.Sin(y * 0.08f + px) * 1.6f);
                        if (groove > 0.82f) return Darker(c, 0.78f);
                        if (groove < -0.88f) return Color.Lerp(c, Color.white, 0.15f);
                        if (t > 0.8f && Mathf.Abs(dx) > Half(y) - 4f) return Darker(c, 0.8f);
                        return Hash(x / 3, y / 4, 103) > 0.9f ? Darker(c, 0.86f) : c;
                    }, 0.7f);
            }

            // Herbiers et bambous d'eau.
            foreach (float tx in new[] { 290f, 320f, 350f, 400f, 430f, 470f, 520f, 548f, 646f })
            {
                Tuft(cv, tx, 26f + Hash((int)tx, 0, 104) * 12f, C(0.42f, 0.72f, 0.34f), C(0.30f, 0.56f, 0.28f), 7);
            }

            foreach ((float bx, float h) in new[] { (370f, 110f), (384f, 86f), (500f, 96f) })
            {
                for (int k = 0; k < (int)(h / 16f); k++)
                {
                    float y0 = Floor - k * 16f;
                    cv.Piece(Capsule(bx, y0, bx + 1f, y0 - 15f, 2.6f), C(0.46f, 0.70f, 0.30f), 2f, null, 0.3f);
                    cv.Piece(Box(bx - 3f, y0 - 16f, bx + 4f, y0 - 14f), C(0.34f, 0.54f, 0.24f), 1f, null, 0f);
                    if (k % 2 == 1) cv.Piece(Rotated(bx + (k % 4 == 1 ? 9f : -8f), y0 - 14f, 9f, 2.4f, k % 4 == 1 ? -0.5f : 0.5f), C(0.40f, 0.66f, 0.30f), 1.5f, null, 0.2f);
                }
            }

            Shell(cv, 460f, C(0.96f, 0.86f, 0.78f));
            Shell(cv, 560f, C(0.90f, 0.80f, 0.86f));
            Star(cv, 630f, Floor + 4f, 9f, C(0.96f, 0.60f, 0.30f));
            Pebbles(cv, 280f, 340f, 4, 5, C(0.80f, 0.78f, 0.72f), C(0.66f, 0.64f, 0.58f));
        });

        /// <summary>Banquise : eau glacée, plafond de glace et stalactites, blocs de glace, galets sombres, laminaires brunes, anémones blanches.</summary>
        public static Color[,] Ice(Color[,] room16) => Compose(room16, cv =>
        {
            Color ice = C(0.82f, 0.94f, 1f), iceShade = C(0.56f, 0.78f, 0.92f);
            DrawWater(cv, new Water
            {
                Shallow = C(0.58f, 0.82f, 0.90f), Deep = C(0.08f, 0.20f, 0.34f), Far = C(0.12f, 0.26f, 0.40f), Near = C(0.10f, 0.22f, 0.34f), Rays = 0.14f,
                Air = C(0.72f, 0.86f, 0.94f),
            });
            DrawSand(cv, C(0.40f, 0.42f, 0.46f), true);

            // Plafond de banquise : épaisseur qui varie, stalactites de glace.
            float IceBottom(float x) => WaterLine + 9f + Mathf.Sin(x * 0.05f) * 4f + Mathf.Sin(x * 0.13f + 1f) * 2f;
            Func<int, int, Color, Color> iceTexture = (x, y, c) =>
                Mathf.Abs(Mathf.Repeat(x * 0.8f - y * 1.4f, 40f) - 20f) < 1.2f ? Color.Lerp(c, Color.white, 0.6f) : Hash(x / 3, y / 2, 111) > 0.85f ? Color.Lerp(c, iceShade, 0.5f) : c;
            cv.Piece((x, y) => InWater(x, y) && y >= WaterLine && y < IceBottom(x), ice, 3f, iceTexture, 0.4f, 0.6f);
            for (int i = 0; i < 22; i++)
            {
                float cx = Mathf.Lerp(Left + 12, Right - 12, Hash(i, 1, 112));
                float len = 8f + Hash(i, 2, 113) * 26f, w = 3f + Hash(i, 3, 114) * 4f;
                float baseY = IceBottom(cx) - 1f;
                cv.Piece((x, y) => InWater(x, y) && y >= baseY && y < baseY + len * (1f - Mathf.Abs(x - cx) / w), ice, 2f, iceTexture, 0.3f, 0.6f);
            }

            // Blocs de glace tombés au fond, galets sombres.
            foreach ((float bx, float bw, float bh, float tilt) in new[] { (190f, 34f, 30f, 0.15f), (236f, 18f, 16f, -0.2f), (660f, 40f, 34f, -0.12f), (720f, 20f, 18f, 0.2f) })
            {
                cv.Piece((x, y) =>
                {
                    float dx = x - bx, dy = y - (Floor - bh * 0.5f + 4f);
                    float u = dx * Mathf.Cos(tilt) + dy * Mathf.Sin(tilt), v = -dx * Mathf.Sin(tilt) + dy * Mathf.Cos(tilt);
                    return InWater(x, y) && Mathf.Abs(u) < bw && Mathf.Abs(v) < bh * 0.5f && y < Floor + 5f;
                }, ice, 4f, iceTexture, 0.6f, 0.55f);
            }

            Pebbles(cv, 280f, 620f, 16, 7, C(0.26f, 0.28f, 0.32f), C(0.36f, 0.38f, 0.42f), C(0.20f, 0.22f, 0.26f), C(0.46f, 0.44f, 0.42f));
            Laminaria(cv, 310f, 110f, C(0.50f, 0.38f, 0.16f));
            Laminaria(cv, 452f, 96f, C(0.44f, 0.34f, 0.14f));
            Laminaria(cv, 560f, 124f, C(0.50f, 0.38f, 0.16f));
            Anemone(cv, 400f, Floor + 2f, C(0.94f, 0.94f, 0.96f), C(1f, 0.72f, 0.60f));
            Anemone(cv, 610f, Floor + 2f, C(0.96f, 0.70f, 0.56f));
            Star(cv, 506f, Floor + 4f, 10f, C(0.86f, 0.30f, 0.30f));
            Urchin(cv, 360f, Floor + 3f, C(0.40f, 0.62f, 0.30f), 0.8f);
        });
    }
}
