using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Cephalaspis, poisson sans mâchoire du Dévonien, vu de trois quarts dessus : un grand bouclier osseux en croissant,
    /// deux petits yeux rapprochés tournés vers le ciel, des bandes sensibles sur les bords et un corps cuirassé de hautes écailles.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string CephalaspisId = "cephalaspis-lyelli";
        private const int CephaWidth = 286;
        private const int CephaHeight = 176;

        private static readonly Vector3[] CephaLine =
        {
            new Vector3(12f, 163f, 1f), new Vector3(26f, 153f, 3.4f), new Vector3(42f, 140f, 7f), new Vector3(62f, 126f, 11.5f), new Vector3(84f, 114f, 16f),
            new Vector3(108f, 104f, 20.5f), new Vector3(132f, 96f, 24.5f), new Vector3(156f, 88f, 27.5f), new Vector3(178f, 81f, 27f),
        };

        private static readonly Vector2[] CephaShield =
        {
            N(109, 51), N(110, 49), N(124, 38), N(146, 26), N(178, 16), N(214, 13), N(246, 20), N(267, 36), N(274, 57), N(264, 81), N(243, 102), N(216, 118),
            N(192, 131), N(168, 139), N(166, 137), N(182, 126), N(188, 117), N(185, 109), N(175, 106), N(156, 103), N(153, 101), N(162, 90), N(166, 77), N(161, 64), N(149, 56), N(130, 53),
        };

        private static readonly Vector2[] CephaCaudal = { N(74, 116), N(62, 112), N(48, 114), N(35, 121), N(24, 132), N(14, 147), N(8, 160), N(10, 165), N(16, 163), N(30, 152), N(48, 138), N(70, 126) };
        private static readonly Vector2[] CephaNearFin = { N(170, 60), N(165, 72), N(148, 81), N(127, 87), N(108, 89), N(96, 85), N(93, 78), N(102, 69), N(125, 59), N(158, 50) };
        private static readonly Vector2[] CephaFarFin = { N(190, 108), N(184, 126), N(168, 135), N(150, 142), N(134, 144), N(125, 138), N(127, 128), N(143, 118), N(172, 104) };
        private static readonly Vector2[] CephaNearField = { N(146, 37), N(176, 27), N(212, 24), N(240, 30), N(256, 42) };
        private static readonly Vector2[] CephaFarField = { N(208, 115), N(232, 103), N(252, 86), N(264, 68) };

        private static float ToLine(Vector2 q, Vector2[] line, out float ends)
        {
            float best = float.MaxValue;
            for (int i = 1; i < line.Length; i++) best = Mathf.Min(best, DistToSegment(q, line[i - 1], line[i]));
            ends = Mathf.Min(Vector2.Distance(q, line[0]), Vector2.Distance(q, line[line.Length - 1]));
            return best;
        }

        private static Color[,] Cephalaspis(bool soft = true)
        {
            var p = new Color[CephaWidth, CephaHeight];
            Color back = C(62, 60, 78), side = C(112, 108, 124), pale = C(168, 156, 154), ink = C(26, 24, 36);
            Vector2[] shield = Smooth(Smooth(CephaShield));
            var inShield = CreatureShapes.Poly(shield);
            var mask = new bool[CephaWidth, CephaHeight];
            var rest = new bool[CephaWidth, CephaHeight];
            for (int x = 0; x < CephaWidth; x++)
            for (int y = 0; y < CephaHeight; y++)
            {
                mask[x, y] = inShield(x + 0.5f, y + 0.5f);
                rest[x, y] = !mask[x, y];
            }

            float[,] toShield = DistanceTo(mask), depth = DistanceTo(rest);

            CephaPaddle(p, CephaFarFin, C(96, 84, 88), 137);
            Swing(p, "Nageoire", N(180, 108), 14f, 60f, 0.4f, 0.7f, 0.5f);
            BasiloFin(p, Smooth(CephaCaudal), N(62, 122), C(78, 74, 94), ink, 32, true);
            Swing(p, "Queue", N(72, 116), 11f, 80f, 0.5f, 0.8f, 2.4f);

            CephaBody(p, back, side, pale, ink, toShield);
            // L'ombre du bouclier tombe sur le corps et sur la nageoire.
            void Shadow(bool freshOnly)
            {
                for (int x = 100; x < CephaWidth; x++)
                for (int y = 0; y < CephaHeight; y++)
                    if (p[x, y].a > 0.5f && (!freshOnly || BeastCutter.Active.Fresh(p, x, y)) && toShield[x, y] < 5f) p[x, y] = Darker(p[x, y], Mathf.Lerp(0.55f, 1f, toShield[x, y] / 5f));
            }

            if (Cutting)
            {
                Shadow(false);
                Still(p, "Corps");
            }

            CephaPaddle(p, CephaNearFin, C(132, 106, 100), 138);
            Shadow(Cutting);
            Swing(p, "Nageoire", N(160, 56), 14f, 72f, 0.4f, 0.7f, 0f);

            CephaShieldArt(p, mask, depth, soft);
            Body(p, 225f, 9f, 1f, 3f, 0f, C(18, 14, 22), 0.6f);
            PixelArt.SelectiveOutline(p, C(18, 14, 22), 0.6f);
            return p;
        }

        /// <summary>Le corps : trois étages de hautes écailles en plaques, qui se chevauchent comme une armure.</summary>
        private static void CephaBody(Color[,] p, Color back, Color side, Color pale, Color ink, float[,] toShield)
        {
            List<SpinePoint> spine = Spine(CephaLine);
            float total = spine[spine.Count - 1].Length;
            for (int x = 0; x < CephaWidth; x++)
            for (int y = 0; y < CephaHeight; y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                float s = at.Length / total, wave = Mathf.PerlinNoise(x * 0.06f + 3f, y * 0.06f) - 0.5f;
                float h = v + wave * 0.5f;
                Color c = h > 0.1f ? Color.Lerp(side, back, Mathf.InverseLerp(0.1f, 0.7f, h)) : Color.Lerp(pale, side, Mathf.InverseLerp(-0.9f, 0.1f, h));
                if (Mathf.PerlinNoise(x * 0.13f + 40f, y * 0.13f) > 0.64f) c = Color.Lerp(c, C(140, 92, 84), 0.4f);

                // Les plaques : hautes au milieu du flanc, petites près du dos et sous le ventre.
                float lean = Mathf.Abs(v - 0.1f) * at.Half * 0.22f, width = Mathf.Lerp(2.8f, 5.6f, s);
                bool middle = v < 0.5f && v > -0.55f;
                float lane = Mathf.Repeat((at.Length + lean + (middle ? 0f : width * 0.5f)) / width, 1f);
                float light = 0.94f + 0.2f * lane;
                if (lane < 0.9f / width) light = 0.6f;
                if (Mathf.Abs(v - 0.5f) * at.Half < 0.55f || Mathf.Abs(v + 0.55f) * at.Half < 0.55f) light *= 0.7f;
                else if (Mathf.Abs(v - 0.5f + 1.2f / at.Half) * at.Half < 0.55f) light *= 1.12f;

                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                light *= 0.58f + 0.62f * Mathf.Clamp01(up.x * -0.3f + up.y * 0.55f + round * 0.72f);
                c = Shade(c, light);
                float grain = Hash(x, y, 131);
                if (grain > 0.9f) c = Darker(c, 0.88f); else if (grain < 0.06f) c = Shade(c, 1.12f);
                if (toShield[x, y] < 8f) c = Darker(c, Mathf.Lerp(0.62f, 1f, toShield[x, y] / 8f));
                c.a = 1f;
                p[x, y] = c;
            }

            // Petite arête d'écailles redressées tout le long du dos, qui ne porte pas de nageoire.
            for (int i = 0; i < spine.Count; i++)
            {
                if (i % 7 != 0 || spine[i].Length < total * 0.2f || spine[i].Length > total * 0.94f) continue;
                Vector2 up = new Vector2(-spine[i].Along.y, spine[i].Along.x), foot = spine[i].At + up * spine[i].Half;
                Line(p, foot, foot + up * 1.6f - spine[i].Along * 1.2f, back);
            }
        }

        /// <summary>Le bouclier : bombé, en mosaïque d'os, marbré de rouille, avec ses yeux, sa narine et ses champs sensibles.</summary>
        private static void CephaShieldArt(Color[,] p, bool[,] mask, float[,] depth, bool soft)
        {
            Color bone = C(206, 186, 166), rose = C(196, 136, 112), grey = C(140, 132, 136), seam = C(112, 78, 70), field = C(150, 122, 92);
            var middle = new Vector2(221f, 84f);
            Vector2 axis = new Vector2(0.9f, -0.436f), cross = new Vector2(0.436f, 0.9f);
            for (int x = 1; x < CephaWidth - 1; x++)
            for (int y = 1; y < CephaHeight - 1; y++)
            {
                if (!mask[x, y]) continue;
                var q = new Vector2(x + 0.5f, y + 0.5f);
                float rust = Mathf.PerlinNoise(x * 0.045f + 7f, y * 0.06f + 2f) + (Mathf.PerlinNoise(x * 0.17f, y * 0.17f + 9f) - 0.5f) * 0.5f;
                float dull = Mathf.PerlinNoise(x * 0.05f + 60f, y * 0.05f) + (Mathf.PerlinNoise(x * 0.2f + 8f, y * 0.2f) - 0.5f) * 0.4f;
                Color c = Color.Lerp(bone, rose, Mathf.InverseLerp(0.5f, 0.78f, rust) * 0.85f);
                c = Color.Lerp(c, grey, Mathf.InverseLerp(0.55f, 0.85f, dull) * 0.6f);

                // Bombé : la lumière vient d'en haut à gauche, le bord tombe vite.
                float dome = CephaDome(depth[x, y]);
                float slopeX = CephaDome(depth[x + 1, y]) - CephaDome(depth[x - 1, y]), slopeY = CephaDome(depth[x, y + 1]) - CephaDome(depth[x, y - 1]);
                float light = 0.74f + dome * 0.2f + Mathf.Clamp(slopeX * 1.1f - slopeY * 2.2f, -0.26f, 0.2f);
                light += (Vector2.Dot(q - middle, new Vector2(-0.3f, 0.95f))) * 0.0016f;

                // Mosaïque d'os : des cellules irrégulières, joints à peine marqués.
                float first = 99f, second = 99f;
                int cx = Mathf.FloorToInt(x / 7f), cy = Mathf.FloorToInt(y / 6f);
                for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    var node = new Vector2((cx + i + Hash(cx + i, cy + j, 132)) * 7f, (cy + j + Hash(cx + i, cy + j, 133)) * 6f);
                    float d = Vector2.Distance(q, node);
                    if (d < first) { second = first; first = d; }
                    else if (d < second) second = d;
                }

                if (second - first < 0.8f) light *= soft ? 0.9f : 0.74f; else if (first < 1.1f) light *= 1.07f;

                // Les champs sensibles : creux, finement grenus, cernés d'un rebord clair.
                float near = ToLine(q, CephaNearField, out float endNear), far = ToLine(q, CephaFarField, out float endFar);
                float reach = near < far ? near - Mathf.Min(3.4f, 1.2f + endNear * 0.2f) : far - Mathf.Min(2.8f, 1f + endFar * 0.2f);
                float a = Vector2.Dot(q - middle, axis) / 10.5f, b = Vector2.Dot(q - middle, cross) / 4.4f;
                reach = Mathf.Min(reach, (Mathf.Sqrt(a * a + b * b) - 1f) * 4.4f);
                if (reach < 0f)
                {
                    c = (x + y) % 2 == 0 && Hash(x, y, 134) > 0.2f ? Shade(field, 1.28f) : Darker(field, 0.82f);
                    if (reach > -1f) c = seam;
                }
                else if (reach < 1.2f) light *= 1.14f;

                // Crête du milieu, de la pointe arrière jusqu'au champ central.
                float ridge = DistToSegment(q, new Vector2(156f, 102f), new Vector2(206f, 91f));
                if (reach > 0f && ridge < 3f) light *= Vector2.Dot(q - new Vector2(156f, 102f), new Vector2(0.215f, 0.977f)) > 0f ? 1.1f : 0.86f;

                c = Shade(c, light);
                if (depth[x, y] < 2.2f) c = Shade(c, slopeY < 0f ? 1.12f : 0.82f);
                float grain = Hash(x, y, 135);
                if (grain > 0.93f) c = Darker(c, 0.82f); else if (grain < 0.04f) c = Shade(c, 1.12f);
                c.a = 1f;
                p[x, y] = c;
            }

            // Petits tubercules sur le rebord.
            for (int x = 2; x < CephaWidth - 2; x++)
            for (int y = 2; y < CephaHeight - 2; y++)
                if (mask[x, y] && depth[x, y] > 3f && depth[x, y] < 5f && Hash(x, y, 136) > 0.86f) { p[x, y] = Shade(p[x, y], 1.22f); p[x + 1, y - 1] = Darker(p[x + 1, y - 1], 0.78f); }

            if (!soft)
            {
                // Fêlures de la pierre à travers le bouclier fossile.
                CephaCrack(p, mask, N(164, 74), N(228, 34), 1);
                CephaCrack(p, mask, N(196, 54), N(186, 16), 2);
                CephaCrack(p, mask, N(206, 120), N(194, 88), 3);
            }

            CephaEye(p, N(230, 65), soft);
            CephaEye(p, N(241, 80), soft);
            Dot(p, N(237, 74), seam);
            Dot(p, N(236, 74), seam);
            for (float t = -2.4f; t <= 2.4f; t += 0.4f)
            {
                Dot(p, N(247, 69) + axis * t, C(40, 24, 30));
                Dot(p, N(247, 69) + axis * t + Vector2.up, Shade(bone, 1.1f));
            }
        }

        private static void CephaCrack(Color[,] p, bool[,] mask, Vector2 a, Vector2 b, int seed)
        {
            Vector2 side = Vector2.Perpendicular((b - a).normalized);
            float length = Vector2.Distance(a, b);
            for (float t = 0f; t <= length; t += 0.4f)
            {
                Vector2 q = Vector2.Lerp(a, b, t / length) + side * ((Mathf.PerlinNoise(t * 0.13f, seed * 7.3f) - 0.5f) * 12f);
                int x = Mathf.RoundToInt(q.x), y = Mathf.RoundToInt(q.y);
                if (!mask[x, y]) continue;
                p[x, y] = C(52, 34, 30);
                if (mask[x + 1, y - 1]) p[x + 1, y - 1] = Shade(p[x + 1, y - 1], 1.06f);
            }
        }

        /// <summary>Une nageoire de côté : une longue palette charnue au bout rond, couverte de petits grains, cernée d'un liseré clair.</summary>
        private static void CephaPaddle(Color[,] p, Vector2[] outline, Color skin, int seed)
        {
            var inside = CreatureShapes.Poly(Smooth(Smooth(outline)));
            var rest = new bool[CephaWidth, CephaHeight];
            for (int x = 0; x < CephaWidth; x++)
            for (int y = 0; y < CephaHeight; y++) rest[x, y] = !inside(x + 0.5f, y + 0.5f);
            float[,] depth = DistanceTo(rest);
            for (int x = 1; x < CephaWidth - 1; x++)
            for (int y = 1; y < CephaHeight - 1; y++)
            {
                if (rest[x, y]) continue;
                float slope = Mathf.Min(14f, depth[x, y + 1]) - Mathf.Min(14f, depth[x, y - 1]);
                float light = 0.84f + Mathf.Clamp01(depth[x, y] / 12f) * 0.14f - slope * 0.12f;
                // Les grains : petits, serrés, posés sans ordre, éclairés par le haut.
                float first = 99f, rise = 0f;
                int cx = Mathf.FloorToInt(x / 3.2f), cy = Mathf.FloorToInt(y / 3.2f);
                for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    float nx = (cx + i + 0.15f + Hash(cx + i, cy + j, seed) * 0.7f) * 3.2f, ny = (cy + j + 0.15f + Hash(cx + i, cy + j, seed + 9) * 0.7f) * 3.2f;
                    float d = new Vector2(x - nx, y - ny).magnitude;
                    if (d < first) { first = d; rise = y - ny; }
                }

                light *= first > 1.5f ? 0.82f : 1.02f + Mathf.Clamp(rise, -1f, 1f) * 0.12f;
                Color c = Color.Lerp(skin, C(166, 108, 88), Mathf.InverseLerp(0.55f, 0.8f, Mathf.PerlinNoise(x * 0.09f + seed, y * 0.09f)) * 0.5f);
                c = Shade(c, light);
                if (depth[x, y] < 2.1f) c = Color.Lerp(c, C(196, 172, 152), slope < 0f ? 0.65f : 0.3f);
                c.a = 1f;
                p[x, y] = c;
            }

            // Un trait d'ombre autour, pour la détacher du corps.
            for (int x = 1; x < CephaWidth - 1; x++)
            for (int y = 1; y < CephaHeight - 1; y++)
                if (rest[x, y] && p[x, y].a > 0.5f && (!rest[x + 1, y] || !rest[x - 1, y] || !rest[x, y + 1] || !rest[x, y - 1])) p[x, y] = C(30, 26, 38);
        }

        private static float CephaDome(float depth)
        {
            float t = 1f - Mathf.Clamp01(depth / 30f);
            return 1f - t * t * t;
        }

        private static void CephaEye(Color[,] p, Vector2 at, bool soft)
        {
            Disc(p, at.x, at.y - 0.5f, 5.2f, C(122, 84, 76));
            Disc(p, at.x, at.y + 0.4f, 4.8f, C(224, 200, 176));
            Disc(p, at.x, at.y, 3.7f, C(24, 20, 30));
            if (!soft) return;
            Still(p, "Bouclier");
            for (float a = 200f; a < 340f; a += 12f) Dot(p, at + 2.6f * new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)), C(92, 108, 140));
            Dot(p, at + new Vector2(-1.2f, 1.4f), Color.white);
            Dot(p, at + new Vector2(-0.2f, 1.4f), C(200, 214, 230));
            EyeMoves(p, at, 4.6f, 4.6f, C(176, 138, 122));
        }
    }
}
