using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Pièces communes aux intérieurs en volume (boutique, animalerie, magasin de cartes…) : mur du fond ombré sous le
    /// plafond, sol éclairé (soleil d'une fenêtre, halos de lampes, ombre au pied des murs), fenêtre sur la mer, tapis,
    /// suspensions, plantes en pot, guirlandes de fanions. y compté depuis le haut, comme sur <see cref="VolumeCanvas"/>.
    /// </summary>
    public static class RoomKit
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        public static readonly Color Brass = C(0.88f, 0.70f, 0.32f);
        public static readonly Color Leaf = C(0.32f, 0.62f, 0.30f);

        /// <summary>Un halo de lumière posé sur le sol : centre, rayon, couleur et force.</summary>
        public readonly struct Light
        {
            public readonly Vector2 Center;
            public readonly float Radius;
            public readonly Color Color;
            public readonly float Strength;

            public Light(float x, float y, float radius, Color color, float strength = 0.22f)
            {
                Center = new Vector2(x, y);
                Radius = radius;
                Color = color;
                Strength = strength;
            }
        }

        /// <summary>Mur du fond (de y = 0 à <paramref name="wallBottom"/>) : sa matière, l'ombre sous le plafond, une plinthe.</summary>
        public static void BackWall(VolumeCanvas cv, int width, int wallBottom, Color baseColor, Func<int, int, Color, Color> texture, Color plinth)
        {
            cv.Piece(Box(-1, -1, width + 1, wallBottom), baseColor, 1.5f,
                (x, y, c) =>
                {
                    Color t = texture != null ? texture(x, y, c) : c;
                    return Color.Lerp(t, Darker(t, 0.76f), Mathf.Clamp01((16 - y) / 16f));
                });
            cv.Piece(Box(-1, wallBottom - 5, width + 1, wallBottom + 1), plinth, 1.5f, (x, y, c) => y == wallBottom - 5 ? Darker(c, 1.2f) : c);
        }

        /// <summary>
        /// Sol : son motif, la tache de soleil d'une fenêtre (centrée en <paramref name="sunX"/>, 0 = pas de fenêtre),
        /// les halos des lampes et l'ombre le long des murs.
        /// </summary>
        public static void Floor(VolumeCanvas cv, int width, int height, int wallBottom, Color baseColor, Func<int, int, Color, Color> pattern,
            float sunX, float sunHalf, params Light[] lights)
        {
            cv.Piece(Box(-1, wallBottom, width + 1, height + 1), baseColor, 1.2f,
                (x, y, c) =>
                {
                    Color p = pattern(x, y, c);
                    float depth = y - wallBottom;
                    if (sunX > 0f && depth < 80 && Mathf.Abs(x - sunX - depth * 0.35f) < sunHalf - depth * 0.1f)
                    {
                        p = Color.Lerp(p, C(1f, 0.90f, 0.66f), 0.26f);
                    }

                    foreach (Light l in lights)
                    {
                        float d = Vector2.Distance(new Vector2(x, y * 1.8f), new Vector2(l.Center.x, l.Center.y * 1.8f)) / l.Radius;
                        p = Color.Lerp(p, l.Color, Mathf.Clamp01(1f - d) * l.Strength);
                    }

                    float wall = Mathf.Max(Mathf.Clamp01((12f - depth) / 12f), Mathf.Clamp01((18f - Mathf.Min(x, width - x)) / 18f));
                    return Color.Lerp(p, Darker(p, 0.7f), wall * 0.6f);
                }, 0.9f, 0.8f);
        }

        /// <summary>Parquet de lames décalées, veinées, une rangée sur deux un peu plus claire.</summary>
        public static Func<int, int, Color, Color> Planks(int wallBottom, Color light, int plank = 12) => (x, y, c) =>
        {
            int row = (y - wallBottom) / plank;
            if ((y - wallBottom) % plank == 0) return Darker(c, 0.70f);
            if ((x + row * 37) % 64 == 0) return Darker(c, 0.72f);
            Color p = row % 2 == 0 ? c : Color.Lerp(c, light, 0.35f);
            return (x * 3 + y * 11 + row * 5) % 29 == 0 ? Darker(p, 0.88f) : (x * 7 + row * 13) % 53 == 0 ? Darker(p, 0.8f) : p;
        };

        /// <summary>Carrelage en damier de deux couleurs, joints sombres.</summary>
        public static Func<int, int, Color, Color> Checker(int wallBottom, Color other, int tile = 16) => (x, y, c) =>
        {
            int tx = x / tile, ty = (y - wallBottom) / tile;
            if (x % tile == 0 || (y - wallBottom) % tile == 0) return Darker(c, 0.72f);
            Color t = (tx + ty) % 2 == 0 ? c : other;
            int lx = x % tile, ly = (y - wallBottom) % tile;
            return lx == 1 || ly == 1 ? Color.Lerp(t, Color.white, 0.12f) : (x * 5 + y * 3) % 37 == 0 ? Darker(t, 0.92f) : t;
        };

        /// <summary>Fenêtre à croisillon ouverte sur la mer : ciel en dégradé, horizon, vaguelettes, soleil, nuage, rebord.</summary>
        public static void SeaWindow(VolumeCanvas cv, int x0, int y0, int x1, int y1, Color frame)
        {
            int cx = (x0 + x1) / 2, cy = (y0 + y1) / 2, horizon = y0 + (y1 - y0) * 11 / 20;
            cv.Piece(Box(x0 - 5, y0 - 5, x1 + 5, y1 + 5), frame, 2.5f);
            cv.Piece((x, y) => Box(x0, y0, x1, y1)(x, y) && Mathf.Abs(x - cx) > 1 && Mathf.Abs(y - cy) > 1, C(0.62f, 0.84f, 0.96f), 1f,
                (x, y, c) =>
                {
                    if (y < horizon) return Color.Lerp(C(0.62f, 0.85f, 0.98f), C(0.92f, 0.97f, 1f), (y - y0) / (float)(horizon - y0));
                    if (y == horizon) return C(0.86f, 0.95f, 1f);
                    Color sea = Color.Lerp(C(0.26f, 0.62f, 0.80f), C(0.12f, 0.42f, 0.64f), (y - horizon) / (float)(y1 - horizon));
                    return (x * 5 + y * 3) % 13 == 0 ? C(0.80f, 0.94f, 1f) : sea;
                });
            cv.Piece(Ellipse(x1 - 8f, y0 + 8f, 3.5f, 3f), C(1f, 0.92f, 0.55f), 2f);
            cv.Piece(Union(Ellipse(x0 + 10f, y0 + 7f, 5f, 2f), Ellipse(x0 + 15f, y0 + 6f, 4f, 2.5f)), C(0.98f, 0.98f, 0.96f), 2f);
            cv.Piece(Box(x0 - 8, y1 + 3, x1 + 8, y1 + 9), frame, 3f);
        }

        /// <summary>Tapis ovale tressé en anneaux.</summary>
        public static void Rug(VolumeCanvas cv, float cx, float cy, float rx, float ry, Color a, Color b)
        {
            cv.Piece(Ellipse(cx, cy, rx, ry), a, 3f,
                (x, y, c) =>
                {
                    float u = (x - cx) / rx, v = (y - cy) / ry;
                    float r = Mathf.Sqrt(u * u + v * v);
                    int ring = (int)(r * 6f);
                    Color band = r > 0.9f ? Darker(a, 0.8f) : ring % 2 == 0 ? c : b;
                    return ((int)(Mathf.Atan2(v, u) * 12f) + ring) % 2 == 0 ? Darker(band, 0.92f) : band;
                }, 0.92f);
        }

        /// <summary>Tapis rectangulaire à bordure et motif de losanges, franges aux deux bouts.</summary>
        public static void RectRug(VolumeCanvas cv, float x0, float y0, float x1, float y1, Color field, Color border, Color motif)
        {
            float cx = (x0 + x1) / 2f, cy = (y0 + y1) / 2f;
            cv.Piece(Box(x0, y0, x1, y1), field, 2.5f,
                (x, y, c) =>
                {
                    if (x < x0 + 4 || x > x1 - 5 || y < y0 + 4 || y > y1 - 5) return (x + y) % 4 == 0 ? Darker(border, 0.85f) : border;
                    if (x < x0 + 6 || x > x1 - 7 || y < y0 + 6 || y > y1 - 7) return motif;
                    float d = Mathf.Abs(x - cx) / (x1 - x0) * 2.2f + Mathf.Abs(y - cy) / (y1 - y0) * 2.2f;
                    int band = (int)(d * 4f);
                    Color f = band % 2 == 0 ? c : Darker(c, 0.85f);
                    return band == 1 ? motif : (x + y) % 3 == 0 ? Darker(f, 0.93f) : f;
                }, 0.95f);
            for (float fx = x0 + 3; fx < x1 - 2; fx += 3)
            {
                cv.Piece(Union(Box(fx, y0 - 3, fx + 1, y0), Box(fx, y1, fx + 1, y1 + 3)), C(0.94f, 0.90f, 0.78f), 0.5f, null, 0f);
            }
        }

        /// <summary>Suspension à abat-jour conique, ampoule allumée dessous.</summary>
        public static void PendantLamp(VolumeCanvas cv, float x, float chainEnd, Color shade)
        {
            cv.Piece(Capsule(x, 0f, x, chainEnd, 0.7f), C(0.24f, 0.22f, 0.22f), 0.8f);
            cv.Piece((px, py) => py > chainEnd && py < chainEnd + 9f && Mathf.Abs(px - x) < 3f + (py - chainEnd) * 0.9f, shade, 3f,
                (px, py, c) => py == (int)chainEnd + 3 ? Darker(c, 0.85f) : c);
            cv.Piece(Ellipse(x, chainEnd + 10f, 4f, 2.5f), C(1f, 0.94f, 0.66f), 2f, null, 0f, 1f);
        }

        /// <summary>Plante en pot : pot à bord (couleur <paramref name="pot"/>), feuilles en éventail, pieds en <paramref name="baseY"/>.</summary>
        public static void PottedPlant(VolumeCanvas cv, float cx, float baseY, float size, Color pot, int seed = 0)
        {
            float potH = size * 0.8f, potW = size * 0.55f;
            float top = baseY - potH;
            for (int k = 0; k < 9; k++)
            {
                float a = Mathf.Lerp(200f, 340f, k / 8f) * Mathf.Deg2Rad + ((k * 7 + seed) % 5 - 2) * 0.04f;
                float len = size * (0.95f + ((k + seed) % 3) * 0.22f);
                Color leaf = k % 2 == 0 ? Leaf : Darker(Leaf, 0.85f);
                cv.Piece(Capsule(cx, top + 1f, cx + Mathf.Cos(a) * len, top + 1f + Mathf.Sin(a) * len, size * 0.14f + (k % 2)), leaf, 2.5f,
                    (x, y, c) => (x + y) % 5 == 0 ? Darker(c, 1.12f) : c, 0.85f);
            }

            cv.Piece((x, y) => y > top && y < baseY && Mathf.Abs(x - cx) < potW - (y - top) * 0.12f, pot, 4f,
                (x, y, c) => y < top + 4f ? Darker(c, 1.12f) : (x + y) % 7 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece(Box(cx - potW - 1f, top - 1f, cx + potW + 1f, top + 4f), Darker(pot, 1.08f), 2f);
        }

        /// <summary>Guirlande de fanions triangulaires, tendue de <paramref name="x0"/> à <paramref name="x1"/> avec un creux.</summary>
        public static void Bunting(VolumeCanvas cv, float x0, float x1, float y, float sag, Color[] colors)
        {
            float Rope(float x)
            {
                float t = (x - x0) / (x1 - x0);
                return y + sag * 4f * t * (1f - t);
            }

            cv.Piece((x, py) => x > x0 && x < x1 && Mathf.Abs(py - Rope(x)) < 0.8f, C(0.92f, 0.88f, 0.78f), 0.5f, null, 0.6f);
            int n = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 12f));
            for (int i = 0; i < n; i++)
            {
                float fx = x0 + (i + 0.5f) * (x1 - x0) / n, fy = Rope(fx);
                Color col = colors[i % colors.Length];
                cv.Piece((x, py) => py > fy && py < fy + 9f && Mathf.Abs(x - fx) < 4.5f - (py - fy) * 0.5f, col, 1.5f,
                    (x, py, c) => x < fx - 1 ? Darker(c, 1.1f) : c, 0.7f);
            }
        }

        /// <summary>Cadre accroché : baguette, fond, et le dessin qu'on y met (<paramref name="paint"/>, coordonnées de la toile).</summary>
        public static void Frame(VolumeCanvas cv, int x0, int y0, int x1, int y1, Color frame, Color back, Func<int, int, Color, Color> paint = null)
        {
            cv.Piece(Box(x0, y0, x1, y1), frame, 2f);
            cv.Piece(Box(x0 + 3, y0 + 3, x1 - 3, y1 - 3), back, 1f, paint, 0.9f);
        }

        /// <summary>Horloge ronde au mur : boîtier, cadran, aiguilles.</summary>
        public static void Clock(VolumeCanvas cv, float cx, float cy, float r, Color rim)
        {
            cv.Piece(Ellipse(cx, cy, r, r), rim, 3f);
            cv.Piece(Ellipse(cx, cy, r - 2.5f, r - 2.5f), C(0.98f, 0.96f, 0.90f), 1.5f,
                (x, y, c) => (Mathf.Abs(x - cx) < 0.6f && y < cy && y > cy - r + 4f) || (Mathf.Abs(y - cy) < 0.6f && x > cx && x < cx + r - 5f) ? C(0.16f, 0.14f, 0.14f) : c);
            cv.Dot(Mathf.RoundToInt(cx), Mathf.RoundToInt(cy), C(0.84f, 0.26f, 0.24f));
        }
    }
}
