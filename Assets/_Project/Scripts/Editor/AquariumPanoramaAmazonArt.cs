using System;
using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage Amazonie en grande vitre : on suit l'eau, du ruisseau de forêt (igarapé) à la forêt inondée (igapó), puis au
    /// grand fleuve. La surface est visible : la jungle et le ciel au-dessus, les poissons en dessous. Entre les deux
    /// derniers milieux, la rencontre des eaux : l'eau noire touche l'eau ocre sans s'y mêler. 32 px par case, y depuis le haut.
    /// </summary>
    public static class AquariumPanoramaAmazonArt
    {
        private const float Surface = 72f;

        // ---------- Relief ----------

        private static float Ground(float x)
        {
            float bed = 252f - Mathf.Sin(x * 0.021f) * 5f - Mathf.Sin(x * 0.057f + 2f) * 2f;
            float bank = 236f * Smooth(74f, -24f, x);                                   // la berge, au départ du ruisseau
            float channel = 120f * Smooth(1190f, 1400f, x) * Smooth(1800f, 1620f, x);   // le lit du fleuve, trop profond pour être vu
            return bed - bank + channel - 10f * Smooth(1700f, 1860f, x);                // puis un banc de sable
        }

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells) => Mathf.Max(0f, (WaterBottom - Ground(cells * PixelsPerUnit)) / PixelsPerUnit);

        /// <summary>Hauteur de la surface, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        private static float Meeting(float x, float y)
        {
            // Le bord des deux eaux : des volutes qui se tordent en descendant.
            float edge = 1236f + (y - 160f) * 0.24f + Mathf.Sin(y * 0.052f) * 15f + Mathf.Sin(y * 0.13f + 1.3f) * 7f;
            float curl = (Mathf.PerlinNoise(x * 0.035f + 7f, y * 0.05f) - 0.5f) * 46f;
            return x + curl - edge;
        }

        // ---------- Arbres de la forêt inondée ----------

        private static readonly (float x, float r, float flare)[] Trees = { (664f, 15f, 30f), (812f, 23f, 46f), (986f, 18f, 36f), (1120f, 13f, 28f) };

        private static bool Tree(float x, float y, out Color color)
        {
            color = default;
            foreach ((float cx, float r, float flare) in Trees)
            {
                float foot = Ground(cx) + 10f, up = foot - y;
                if (up < 0f) continue;
                float c = cx + Mathf.Sin(y * 0.021f + cx) * 3f;
                float spread = flare * Mathf.Exp(-up / 26f);
                float half = r + spread + Mathf.Sin(y * 0.11f + cx) * 1.2f;
                float u = (x - c) / half;
                if (Mathf.Abs(u) > 1f) continue;
                if (up < 46f)
                {
                    // Contreforts : le pied s'ouvre en racines, on voit l'ombre entre elles.
                    float fingers = Mathf.Sin(u * 8.2f + cx);
                    if (fingers < -0.62f + up / 46f * -0.4f && Mathf.Abs(u) > 0.18f)
                    {
                        color = C(0.10f, 0.06f, 0.05f);
                        return true;
                    }
                }

                float ridge = Mathf.Sin(u * r * 0.95f + Mathf.Sin(y * 0.05f + cx) * 1.6f);
                float light = u < -0.75f ? 0.92f : u < -0.15f ? 1.24f : u < 0.4f ? 1f : u < 0.78f ? 0.78f : 0.58f;
                if (ridge > 0.72f) light *= 0.76f;
                else if (ridge < -0.8f) light *= 1.1f;
                Color bark = Color.Lerp(C(0.50f, 0.36f, 0.25f), C(0.42f, 0.34f, 0.28f), Hash((int)cx, (int)(y / 17f), 5));
                if (y < Surface + 5f && Hash((int)x / 3, (int)y / 2, 51) > 0.62f - (u < 0f ? 0.16f : 0f)) bark = C(0.38f, 0.54f, 0.24f);   // mousse hors de l'eau
                if (Mathf.Abs(u) > 0.94f) light *= 0.6f;
                color = Darker(bark, light);
                return true;
            }

            return false;
        }

        // ---------- Au-dessus de l'eau ----------

        private static Color Air(int x, int y)
        {
            float t = (y - WaterTop) / (Surface - WaterTop);

            // Sous-bois : des feuillages de plus en plus proches, percés de lumière.
            Color jungle = Color.Lerp(C(0.66f, 0.82f, 0.50f), C(0.34f, 0.58f, 0.36f), Step(t, 6, x, y));
            float farTrunk = Mathf.Repeat(x + Hash(x / 47, 0, 61) * 14f, 47f);
            if (farTrunk < 5f) jungle = C(0.30f, 0.46f, 0.32f);
            float crown = WaterTop + 16f + Mathf.Sin(x * 0.05f) * 7f + Mathf.Abs(Mathf.Sin(x * 0.17f)) * 6f + Hash(x / 3, 0, 62) * 4f;
            if (y < crown) jungle = Hash(x / 3, y / 2, 63) > 0.55f ? C(0.20f, 0.42f, 0.22f) : C(0.14f, 0.32f, 0.19f);
            float bush = Surface - 13f - Mathf.Abs(Mathf.Sin(x * 0.09f + 1f)) * 9f - Hash(x / 2, 1, 64) * 4f;
            if (y > bush) jungle = y < bush + 2.5f ? C(0.46f, 0.68f, 0.28f) : Hash(x / 2, y / 2, 65) > 0.5f ? C(0.22f, 0.46f, 0.22f) : C(0.16f, 0.36f, 0.20f);

            // Le fleuve : ciel d'orage doré, l'autre rive tout au loin.
            Color sky = Color.Lerp(C(0.50f, 0.74f, 0.88f), C(1f, 0.88f, 0.66f), Step(t * 1.15f, 10, x, y));
            float cloud = Mathf.PerlinNoise(x * 0.017f, y * 0.07f + 4f);
            if (cloud > 0.60f) sky = Color.Lerp(sky, C(1f, 0.97f, 0.90f), cloud > 0.68f ? 0.75f : 0.4f);
            float shore = Surface - 9f - Mathf.Abs(Mathf.Sin(x * 0.041f)) * 4f - Hash(x / 4, 2, 66) * 3f;
            if (y > shore) sky = y < shore + 1.5f ? C(0.56f, 0.70f, 0.58f) : C(0.40f, 0.57f, 0.52f);

            // La lisière : le dernier feuillage se découpe en boules sur le ciel.
            float edge = 1204f - (y - WaterTop) * 0.30f + Mathf.Sin(y * 0.24f) * 11f + Mathf.Sin(y * 0.61f + 2f) * 5f + Hash(x / 3, y / 3, 67) * 9f;
            if (y > Surface - 15f - Hash(x / 3, 3, 68) * 4f) edge += 46f + (y - Surface) * 0.8f;
            if (x > edge) return sky;
            return x > edge - 5f ? C(0.52f, 0.72f, 0.30f) : x > edge - 60f ? (Hash(x / 3, y / 2, 69) > 0.5f ? C(0.24f, 0.48f, 0.22f) : C(0.16f, 0.36f, 0.19f)) : jungle;
        }

        // ---------- Eau ----------

        private static readonly Color StreamTop = C(0.70f, 0.88f, 0.60f), StreamLow = C(0.20f, 0.48f, 0.40f);
        private static readonly Color BlackTop = C(0.74f, 0.44f, 0.16f), BlackLow = C(0.13f, 0.06f, 0.07f);
        private static readonly Color RiverTop = C(0.95f, 0.76f, 0.45f), RiverLow = C(0.42f, 0.25f, 0.13f);

        /// <summary>Couleur de l'eau, vers laquelle tirent les poissons éloignés.</summary>
        public static Color WaterTint(float x) => x > 1236f ? C(0.70f, 0.49f, 0.26f) : Color.Lerp(C(0.36f, 0.62f, 0.46f), C(0.36f, 0.19f, 0.10f), Smooth(540f, 760f, x));

        /// <summary>Lumière que le bassin jette sur le parquet.</summary>
        public static Color Light(float x) => Color.Lerp(Color.Lerp(C(0.62f, 0.86f, 0.56f), C(0.76f, 0.42f, 0.18f), Smooth(540f, 760f, x)), C(0.96f, 0.74f, 0.42f), Smooth(1150f, 1320f, x));

        private static Color Water(int x, int y)
        {
            float t = (y - Surface) / (WaterBottom - Surface), dark = Smooth(520f, 770f, x), s = Step(t, 16, x, y);
            float meet = Meeting(x, y);
            bool river = meet > 0f;
            Color water = river
                ? Color.Lerp(RiverTop, RiverLow, Mathf.Pow(s, 0.85f))
                : Color.Lerp(Color.Lerp(StreamTop, StreamLow, s), Color.Lerp(BlackTop, BlackLow, Mathf.Pow(s, 0.7f)), Step(dark, 20, x, y + 1));

            if (!river)
            {
                // Au loin : racines et troncs noyés.
                float lane = x / 61f, index = Mathf.Floor(lane);
                float root = Mathf.Abs(Mathf.Repeat(x, 61f) - 26f - Hash((int)index, 0, 71) * 18f - Mathf.Sin(y * 0.03f + index) * 5f);
                float thick = 4f + Hash((int)index, 1, 72) * 5f + Mathf.Max(0f, y - 215f) * 0.12f;
                if (root < thick && x > 250) water = Color.Lerp(water, Darker(water, 0.6f), 0.55f);
                float hill = 214f - 15f * Mathf.Sin(x * 0.023f) - 4f * Mathf.Sin(x * 0.09f);
                if (y > hill) water = Color.Lerp(water, Darker(water, 0.7f), 0.5f);
            }
            else
            {
                // Eau chargée de limon : de longues traînées, plus claires en haut.
                float silt = Mathf.PerlinNoise(x * 0.011f, y * 0.06f + 11f);
                if (silt > 0.60f) water = Color.Lerp(water, C(1f, 0.84f, 0.56f), (silt > 0.70f ? 0.20f : 0.10f) * (1f - t * 0.6f));
                else if (silt < 0.32f) water = Darker(water, 0.93f);
                if (Dolphin(x, y)) water = Color.Lerp(water, C(0.80f, 0.42f, 0.40f), 0.48f);
            }

            if (Mathf.Abs(meet) < 3.2f) water = Color.Lerp(water, river ? C(1f, 0.90f, 0.66f) : C(0.60f, 0.34f, 0.15f), 0.55f);   // l'écume des deux eaux

            // Rayons : nombreux dans le ruisseau, rares sous les arbres, larges et voilés dans le fleuve.
            float spacing = river ? 210f : 118f, width = river ? 48f : 22f;
            float band = Mathf.Repeat(x + y * 0.42f, spacing);
            if (band < width)
            {
                float strength = Mathf.Clamp01(Mathf.Min(band, width - band) / 7f) * (1f - t * (river ? 1.25f : 1.0f)) * (river ? 0.20f : Mathf.Lerp(0.34f, 0.20f, dark));
                if (strength > Dither(x, y) * 0.2f) water = Color.Lerp(water, river ? C(1f, 0.93f, 0.72f) : Color.Lerp(C(0.96f, 1f, 0.78f), C(1f, 0.76f, 0.36f), dark), strength);
            }

            return water;
        }

        /// <summary>Au loin dans le fleuve, l'ombre d'un dauphin rose.</summary>
        private static bool Dolphin(float x, float y)
        {
            float u = (x - 1852f) / 40f, v = y - 112f + Mathf.Cos(u * 1.5f) * 5f;
            if (Mathf.Abs(u) < 1f && Mathf.Abs(v) < 12f * Mathf.Pow(Mathf.Max(0f, 1f - u * u), 0.55f) * (u > 0f ? 0.8f : 1f)) return true;       // corps
            float nose = -u - 0.86f;
            if (nose > 0f && nose < 0.52f && Mathf.Abs(v - 2f) < 2.2f - nose * 1.6f) return true;                                                  // long bec, à gauche
            if (u > -0.1f && u < 0.45f && v < 0f && v > -15f + Mathf.Abs(u - 0.2f) * 18f) return true;                                             // dorsale basse
            float tail = u - 0.88f;
            if (tail > 0f && tail < 0.42f && Mathf.Abs(v + 1f) < 2f + tail * 22f && Mathf.Abs(v + 1f) > tail * 9f - 2f) return true;             // queue
            return u > -0.55f && u < -0.15f && v > 6f && v < 20f + (u + 0.15f) * 22f;                                                              // nageoire
        }

        private static Color Bed(int x, int y, float depth)
        {
            float mud = Smooth(500f, 740f, x) * (1f - Smooth(1500f, 1700f, x));
            Color sand = Color.Lerp(C(0.94f, 0.86f, 0.64f), C(0.70f, 0.60f, 0.40f), Step(depth / 36f, 6, x, y));
            Color silt = Color.Lerp(C(0.40f, 0.25f, 0.16f), C(0.22f, 0.13f, 0.10f), Step(depth / 30f, 6, x, y));
            Color c = Color.Lerp(sand, silt, Step(mud, 12, x, y));
            // La berge s'éboule dans le sable : un bord irrégulier, des mottes tombées.
            float crumble = 62f + (y - 200f) * 0.42f + Mathf.Sin(y * 0.19f) * 4f + Hash(x / 3, y / 3, 75) * 9f;
            if (x < crumble || (x < crumble + 34f && Hash(x / 4, y / 3, 76) > 0.86f))
            {
                // La berge : terre rouge en couches, racines qui dépassent.
                c = Color.Lerp(C(0.62f, 0.38f, 0.24f), C(0.36f, 0.22f, 0.17f), Step(depth / 70f, 7, x, y));
                if (Mathf.Repeat(y + Mathf.Sin(x * 0.12f) * 4f, 23f) < 2f) c = Darker(c, 0.8f);
                if (Mathf.Abs(Mathf.Repeat(x + y * 0.5f + Mathf.Sin(y * 0.13f) * 7f, 37f) - 4f) < 1.5f) c = C(0.70f, 0.52f, 0.34f);
                if (y < Surface + 3f && depth < 8f + Hash(x / 2, 0, 73) * 4f) c = depth < 3f ? C(0.56f, 0.76f, 0.32f) : C(0.30f, 0.54f, 0.24f);
            }

            if (depth < 1.6f && (x >= 66 || y > Surface)) c = Color.Lerp(c, Color.white, 0.28f);
            float h = Hash(x, y, 74);
            c = h > 0.965f ? Darker(c, 0.78f) : h < 0.02f ? Darker(c, 1.2f) : c;
            return x > 1300 ? Color.Lerp(c, C(0.62f, 0.42f, 0.22f), 0.34f) : c;
        }

        // ---------- Le tableau ----------

        public static Color[,] Amazon()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                float wave = Surface + Mathf.Sin(x * 0.07f) * 0.9f + Mathf.Sin(x * 0.031f) * 1.1f;
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    bool wet = y > wave;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y, Light(x));
                    else if (y > Ground(x)) c = Bed(x, y, y - Ground(x));
                    else if (Tree(x, y, out Color tree))
                    {
                        float deep = (y - Surface) / (WaterBottom - Surface);
                        c = wet ? Color.Lerp(Color.Lerp(tree, tree * C(1f, 0.70f, 0.48f), 0.8f), C(0.15f, 0.07f, 0.06f), 0.14f + deep * 0.36f) : tree;
                    }
                    else c = wet ? Water(x, y) : Air(x, y);

                    // La ligne d'eau, collée à la vitre.
                    if (y >= WaterTop && y < WaterBottom && y <= Ground(x) + 1f)
                    {
                        float d = y - wave;
                        if (d > -1f && d <= 1.2f) c = Color.Lerp(c, C(1f, 1f, 0.94f), 0.80f);
                        else if (d > 1.2f && d < 4.5f) c = Color.Lerp(c, C(1f, 0.98f, 0.82f), 0.26f);
                        else if (d > 4.5f && d < 8f && Mathf.Sin(x * 0.21f + y) > 0.5f) c = Color.Lerp(c, Color.white, 0.14f);
                    }

                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Plants(p);
            return Frame(p, Light);
        }

        private static void Stamp(Color[,] p, float w, float h, float cx, float foot, float haze, Action<VolumeCanvas> draw)
        {
            var cv = new VolumeCanvas(Mathf.CeilToInt(w), Mathf.CeilToInt(h));
            draw(cv);
            Color[,] s = cv.Finish(C(0.10f, 0.08f, 0.07f), 0.5f);
            int x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Height - 1 - Mathf.RoundToInt(foot);
            for (int x = 0; x < s.GetLength(0); x++)
            {
                for (int y = 0; y < s.GetLength(1); y++)
                {
                    int px = x0 + x, py = y0 + y, top = Height - 1 - py;
                    if (s[x, y].a < 0.5f || px < 0 || px >= Width || top < WaterTop || top >= WaterBottom) continue;
                    Color c = s[x, y];
                    if (top > Surface)
                    {
                        float dark = px < 1236 ? Smooth(540f, 760f, px) : 0f;
                        c = Color.Lerp(Color.Lerp(c, c * C(1f, 0.74f, 0.52f), dark), WaterTint(px), haze + (px > 1236 ? 0.12f : 0.04f));
                    }

                    p[px, py] = Opaque(c);
                }
            }
        }

        private static Func<float, float, bool> Leaf(float x0, float y0, float x1, float y1, float half)
        {
            Vector2 a = new Vector2(x0, y0), d = new Vector2(x1 - x0, y1 - y0);
            float length = d.magnitude;
            Vector2 n = d / Mathf.Max(0.01f, length);
            return (x, y) =>
            {
                float along = ((x - a.x) * n.x + (y - a.y) * n.y) / length, side = Mathf.Abs(-(x - a.x) * n.y + (y - a.y) * n.x);
                return along > 0f && along < 1f && side < half * Mathf.Sin(Mathf.Pow(along, 0.8f) * Mathf.PI);
            };
        }

        private static void Sword(Color[,] p, float x, float h, Color green, float haze = 0f) => Stamp(p, h * 1.8f, h * 1.15f, x, Ground(x) + 5f, haze, cv =>
        {
            float cx = h * 0.9f, foot = h * 1.1f;
            foreach (int b in new[] { -3, 3, -2, 2, -1, 1, 0 })
            {
                float a = b * 0.27f, k = h * (1f - Mathf.Abs(b) * 0.09f);
                cv.Piece(Leaf(cx, foot, cx + Mathf.Sin(a) * k, foot - Mathf.Cos(a) * k, h * 0.095f), b % 2 == 0 ? green : Darker(green, 0.82f), 2f, null, 0.5f);
            }
        });

        /// <summary>Cabomba : des tiges fines garnies d'éventails de brins qui se relèvent vers la lumière.</summary>
        private static void Feather(Color[,] p, float x, float h, Color green)
        {
            float foot = Ground(x) + 4f;
            for (int s = 0; s < 4; s++)
            {
                float stemX = x + (s - 1.5f) * 12f, top = h * (1f - Mathf.Abs(s - 1.2f) * 0.17f), lean = (s - 1.5f) * 5f;
                float At(float up) => stemX + lean * up / top + Mathf.Sin(up * 0.05f + s * 2f) * 3.5f;
                Color body = s % 2 == 0 ? Darker(green, 0.84f) : green;
                for (float up = 0f; up < top; up++) { Set(p, At(up), foot - up, Darker(body, 0.62f)); Set(p, At(up) + 1f, foot - up, Darker(body, 0.8f)); }
                for (float up = 6f; up < top; up += 8f)
                {
                    float reach = Mathf.Lerp(12f, 5f, up / top);
                    for (int b = -3; b <= 3; b++)
                    {
                        float a = b * 0.42f;
                        for (float k = 1f; k <= reach; k += 0.5f)
                        {
                            float bx = At(up) + Mathf.Sin(a) * k, by = foot - up - Mathf.Cos(a) * k * 0.55f - k * k * 0.018f;
                            Set(p, bx, by, k > reach - 2f ? Darker(body, 1.35f) : b < 0 ? Darker(body, 1.08f) : Darker(body, 0.86f));
                        }
                    }
                }
            }
        }

        private static void DeadLeaf(Color[,] p, float x, float y, float angle, Color col) => Stamp(p, 22f, 18f, x, y + 9f, 0f, cv =>
        {
            float dx = Mathf.Cos(angle) * 8f, dy = Mathf.Sin(angle) * 8f;
            cv.Piece(Leaf(11f - dx, 9f - dy, 11f + dx, 9f + dy, 3.8f), col, 1.5f, (px, py, c) => Mathf.Abs((px + 0.5f - 11f) * dy - (py + 0.5f - 9f) * dx) < 5f ? Darker(c, 0.74f) : c, 0.4f);
        });

        private static void Vine(Color[,] p, float x, float length, float lean)
        {
            for (float t = 0f; t < 1f; t += 0.5f / length)
            {
                float vx = x + lean * t * t + Mathf.Sin(t * 7f + x) * 2f, vy = WaterTop + t * length;
                for (int w = 0; w < 2; w++) Set(p, vx + w, vy, w == 0 ? C(0.44f, 0.40f, 0.20f) : C(0.24f, 0.24f, 0.13f));
                if (Mathf.Repeat(t * length, 8f) < 0.5f)
                {
                    int side = Mathf.Repeat(t * length, 16f) < 8f ? 1 : -1;
                    for (int k = 1; k < 8; k++) for (int j = 0; j < 5; j++) if (Mathf.Abs(j - 2) < 2.6f - Mathf.Abs(k - 3) * 0.5f) Set(p, vx + side * k, vy + j + k * 0.5f, j < 2 ? C(0.66f, 0.86f, 0.36f) : C(0.36f, 0.62f, 0.26f));
                }
            }
        }

        private static void Set(Color[,] p, float x, float y, Color c)
        {
            int px = Mathf.RoundToInt(x), top = Mathf.RoundToInt(y);
            if (px >= 0 && px < Width && top >= WaterTop && top < WaterBottom) p[px, Height - 1 - top] = Opaque(c);
        }

        /// <summary>Nénuphar géant : plateau au bord relevé posé sur l'eau, nervures rouges dessous, longue tige à épines.</summary>
        private static void Victoria(Color[,] p, float x, float r, float lean, bool flower)
        {
            for (float t = 0f; t < 1f; t += 0.002f)
            {
                float sx = x + lean * t * t + Mathf.Sin(t * 5f) * 5f, sy = Surface + 5f + t * 214f, fade = 0.10f + t * 0.62f;
                for (int w = -2; w <= 2; w++)
                {
                    Color stem = w < -1 ? C(0.64f, 0.58f, 0.32f) : w < 1 ? C(0.50f, 0.42f, 0.24f) : C(0.32f, 0.22f, 0.16f);
                    Set(p, sx + w, sy, Color.Lerp(stem, C(0.56f, 0.36f, 0.19f), fade));
                }

                if (Mathf.Repeat(t * 500f, 19f) < 1f) for (int k = 3; k < 6; k++) Set(p, sx + (Mathf.Repeat(t * 500f, 38f) < 19f ? k : -k), sy - k + 3f, Color.Lerp(C(0.34f, 0.18f, 0.14f), C(0.56f, 0.36f, 0.19f), fade));
            }

            Stamp(p, r * 2f + 12f, 50f, x, Surface + 14f, 0f, cv =>
            {
                float c = r + 6f, line = 36f;
                cv.Piece((px, py) => py > line && py < line + 9f * Mathf.Sqrt(Mathf.Max(0f, 1f - (px - c) * (px - c) / (r * r * 0.94f))), C(0.66f, 0.26f, 0.26f), 3f,
                    (px, py, k) => Mathf.Repeat(Mathf.Atan2(py - line + 3f, px - c) * 9f, 1.3f) < 0.4f ? C(0.88f, 0.52f, 0.40f) : k);
                cv.Piece(Box(c - r, line - 7f, c + r, line + 1f), C(0.46f, 0.70f, 0.30f), 2f, (px, py, k) => py <= line - 6f ? C(0.78f, 0.88f, 0.46f) : (px + py) % 9 == 0 ? Darker(k, 0.8f) : k);
                if (!flower) return;
                for (int b = -3; b <= 3; b++) cv.Piece(Leaf(c + 10f, line - 5f, c + 10f + b * 4.6f, line - 25f + Mathf.Abs(b) * 4.2f, 3.8f), b % 2 == 0 ? C(1f, 0.92f, 0.94f) : C(0.98f, 0.70f, 0.80f), 1.5f, null, 0.8f);
            });
        }

        private static void Log(Color[,] p, float x, float w, float r) => Stamp(p, w + 24f, r * 2f + 22f, x, Ground(x) + 9f, 0f, cv =>
        {
            float cy = r + 16f;
            cv.Piece(Capsule(w * 0.64f, cy, w * 0.78f, 5f, 4f), C(0.44f, 0.31f, 0.21f), 3f, null, 0.7f);
            cv.Piece(Capsule(12f + r, cy, w - r, cy - 5f, r), C(0.50f, 0.35f, 0.23f), r * 0.85f,
                (px, py, c) => py < cy - r * 0.45f + Mathf.Sin(px * 0.2f) * 3f ? (Hash(px / 2, py / 2, 81) > 0.35f ? C(0.44f, 0.66f, 0.28f) : C(0.32f, 0.50f, 0.22f)) : (px / 4 + py * 2) % 7 == 0 ? Darker(c, 0.74f) : c);
            cv.Piece(Ellipse(w - r + 3f, cy - 5f, r * 0.5f, r * 0.94f), C(0.78f, 0.60f, 0.38f), 2f,
                (px, py, c) => Mathf.Repeat(Mathf.Sqrt((px - w + r - 3f) * (px - w + r - 3f) * 4f + (py - cy + 5f) * (py - cy + 5f)), 4f) < 1.2f ? Darker(c, 0.74f) : c);
        });

        private static void Roots(Color[,] p, float x, float length, float lean)
        {
            for (int strand = 0; strand < 3; strand++)
            {
                float l = length * (1f - strand * 0.2f);
                for (float t = 0f; t < 1f; t += 0.4f / l)
                {
                    float rx = x + strand * 7f - 7f + (lean + strand * 9f - 9f) * t * t + Mathf.Sin(t * 6f + strand * 2f + x) * 4f, ry = WaterTop + t * (l + 44f), half = Mathf.Lerp(3.4f, 1f, t);
                    for (float w = -half; w <= half; w++)
                    {
                        Color c = w < -half * 0.3f ? C(0.66f, 0.48f, 0.31f) : w < half * 0.5f ? C(0.50f, 0.34f, 0.22f) : C(0.28f, 0.18f, 0.13f);
                        Set(p, rx + w, ry, ry > Surface ? Color.Lerp(c, WaterTint(x), 0.16f) : c);
                    }
                }
            }
        }

        private static void Plants(Color[,] p)
        {
            Color fresh = C(0.44f, 0.76f, 0.32f), deep = C(0.28f, 0.58f, 0.30f), red = C(0.78f, 0.36f, 0.30f);

            // Le ruisseau : racines de la berge, plantes épées, cabombas, tronc moussu.
            Roots(p, 84f, 118f, 26f); Roots(p, 226f, 78f, -14f); Roots(p, 520f, 130f, 22f);
            Feather(p, 124f, 104f, fresh); Feather(p, 162f, 74f, red); Sword(p, 212f, 58f, deep);
            Log(p, 340f, 170f, 15f);
            Sword(p, 452f, 72f, fresh); Feather(p, 500f, 92f, deep); Sword(p, 566f, 48f, deep); Feather(p, 604f, 60f, fresh);

            // La forêt inondée : feuilles mortes, quelques pousses sombres entre les contreforts.
            Roots(p, 728f, 150f, 18f); Roots(p, 900f, 120f, -20f); Roots(p, 1052f, 164f, 14f);
            Sword(p, 742f, 44f, C(0.48f, 0.56f, 0.24f)); Sword(p, 912f, 54f, C(0.52f, 0.56f, 0.22f)); Sword(p, 1066f, 40f, C(0.48f, 0.54f, 0.24f));
            for (int i = 0; i < 58; i++)
            {
                float x = 250f + Hash(i, 0, 91) * 930f;
                Color c = Hash(i, 3, 92) > 0.6f ? C(0.86f, 0.46f, 0.18f) : Hash(i, 4, 92) > 0.5f ? C(0.68f, 0.32f, 0.16f) : C(0.88f, 0.66f, 0.28f);
                DeadLeaf(p, x, Ground(x) + 4f + Hash(i, 1, 93) * 24f, (Hash(i, 2, 94) - 0.5f) * 2.2f, c);
            }

            foreach ((float x, float y, float a) in new[] { (700f, 148f, 0.6f), (872f, 118f, -0.8f), (940f, 196f, 0.3f), (1034f, 132f, 1.1f) }) DeadLeaf(p, x, y, a, C(0.90f, 0.56f, 0.22f));

            // Le fleuve : les nénuphars géants.
            Victoria(p, 1404f, 44f, 46f, false); Victoria(p, 1506f, 34f, -20f, true); Victoria(p, 1716f, 40f, -56f, false);

            foreach ((float x, float l, float lean) in new[] { (110f, 46f, 8f), (262f, 34f, -10f), (300f, 50f, 4f), (424f, 40f, 12f), (590f, 44f, -8f), (716f, 38f, 8f), (872f, 46f, -6f), (1040f, 34f, 10f), (1150f, 48f, 12f) }) Vine(p, x, l, lean);
        }
    }
}
