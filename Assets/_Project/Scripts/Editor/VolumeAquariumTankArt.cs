using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Coraux et décors en volume (32 px par case) posés dans les grandes vitres de l'aquarium : coraux branchus, tables,
    /// éponges, anémones, gorgones, cerveaux, étoiles de mer. Chaque dessin se fait sur un <see cref="VolumeCanvas"/>.
    /// </summary>
    public static class VolumeAquariumTankArt
    {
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

        internal static void Branching(VolumeCanvas cv, float bx, float by, float h, Color col)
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

        internal static void Table(VolumeCanvas cv, float tx, float ty, float w, Color col)
        {
            cv.Piece(Capsule(tx, ty, tx, ty - 10f, 3f), Darker(col, 0.8f), 2f);
            cv.Piece((x, y) => Ellipse(tx, ty - 13f, w, 5f)(x, y) && y < ty - 9f, col, 3f,
                (x, y, c) => ((int)Mathf.Abs(x - tx) % 5 == 0) ? Darker(c, 0.82f) : y < ty - 15f ? Color.Lerp(c, Color.white, 0.2f) : c);
        }

        internal static void Sponges(VolumeCanvas cv, float sx, float sy, Color col, float scale = 1f)
        {
            foreach ((float ox, float h, float r) in new[] { (-7f, 22f, 4.5f), (0f, 32f, 5.5f), (7f, 18f, 4f) })
            {
                cv.Piece(Capsule(sx + ox * scale, sy, sx + ox * 1.3f * scale, sy - h * scale, r * scale), col, 4f, (x, y, c) => Hash(x, y, 17) > 0.9f ? Darker(c, 0.8f) : c);
                cv.Piece(Ellipse(sx + ox * 1.3f * scale, sy - h * scale - r * 0.3f * scale, r * 0.6f * scale, r * 0.35f * scale), Darker(col, 0.45f), 1f, null, 0f);
            }
        }

        internal static void Anemone(VolumeCanvas cv, float ax, float ay, Color col, Color? tip = null)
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

        internal static void SeaFan(VolumeCanvas cv, float gx, float gy, float r, Color col)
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

        internal static void Brain(VolumeCanvas cv, float bx, float by, float r, Color col) =>
            cv.Piece((x, y) => Ellipse(bx, by, r, r * 0.75f)(x, y) && y < by + 2f, col, 6f,
                (x, y, c) => Mathf.Sin((x - bx) * 0.8f + Mathf.Sin((y - by) * 0.6f) * 2.2f) > 0.45f ? Darker(c, 0.76f) : c);

        internal static void Star(VolumeCanvas cv, float sx, float sy, float r, Color col) =>
            cv.Piece((x, y) =>
            {
                float dx = x - sx, dy = (y - sy) * 1.6f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Atan2(dy, dx) + 0.3f;
                return d < r * (0.38f + 0.62f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2.5f)), 2.2f));
            }, col, 2f, (x, y, c) => Hash(x, y, 23) > 0.82f ? Color.Lerp(c, Color.white, 0.4f) : c);
    }
}
