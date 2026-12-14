using System;
using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Bramafan, « qui crie famine », l'écrevisse géante du Lac d'Annecy, en pièces animées : de profil, tête à droite, dressée
    /// sur ses pattes, la queue repliée. Armure de bronze sombre fendue et verdie par les algues, moules accrochées au dos, deux
    /// pinces énormes au dessous rouge, marquées à l'articulation de la tache claire de l'écrevisse signal.
    /// </summary>
    public static class BramafanArt
    {
        public const int Width = 470;
        public const int Height = 290;

        private static readonly Color Shell = C(72, 56, 44);
        private static readonly Color Dark = C(26, 20, 24);
        private static readonly Color Bright = C(134, 100, 66);
        private static readonly Color Red = C(158, 50, 32);
        private static readonly Color Signal = C(176, 232, 224);
        private static readonly Color Algae = C(74, 92, 46);
        private static readonly Color Bone = C(224, 210, 178);
        private static readonly Color Ink = C(10, 8, 11);

        private static readonly Vector2[] Carapace =
        {
            N(172, 182), N(198, 196), N(230, 201), N(262, 197), N(288, 190), N(314, 187), N(348, 190), N(322, 176), N(312, 164), N(306, 148),
            N(292, 128), N(264, 112), N(226, 104), N(196, 107), N(176, 122), N(168, 150),
        };

        // Du thorax au bout de la queue, repliée dessous : position et demi-épaisseur.
        private static readonly Vector3[] Tail =
        {
            new Vector3(184, 152, 40), new Vector3(154, 160, 40), new Vector3(122, 161, 37), new Vector3(92, 150, 32), new Vector3(68, 130, 27), new Vector3(56, 104, 21),
        };

        private static readonly Vector2 EyeAt = N(317, 163);
        private static Vector3[] _tail;

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            _tail ??= SpinePath(Tail);
            var p = new Color[Width, Height];

            // Le côté du fond, dans l'ombre.
            Whip(p, N(322, 172), 26f, 132f, -50f, 0.6f);
            Swing(p, "Antenne du fond", N(322, 172), 7f, 130f, 1f, 1.4f, 2f);
            Leg(p, "Patte du fond 1", 1, 0.56f, N(272, 124), N(304, 100), N(312, 62), N(326, 30));
            Leg(p, "Patte du fond 2", 2, 0.56f, N(250, 120), N(266, 84), N(268, 54), N(276, 24));
            Leg(p, "Patte du fond 3", 3, 0.56f, N(228, 116), N(224, 82), N(218, 54), N(218, 24));
            Leg(p, "Patte du fond 4", 4, 0.56f, N(204, 118), N(186, 92), N(172, 64), N(166, 30));
            Claw(p, "du fond", N(288, 158), N(322, 194), N(336, 202), 22f, 0.9f, 0.66f, 20f, 5);

            Fan(p);
            Abdomen(p);
            Leg(p, "Patte 1", 6, 1f, N(204, 116), N(176, 90), N(158, 58), N(144, 16));
            Leg(p, "Patte 2", 7, 1f, N(224, 112), N(210, 76), N(200, 46), N(194, 10));
            Leg(p, "Patte 3", 8, 1f, N(246, 112), N(250, 74), N(246, 44), N(252, 8));
            Leg(p, "Patte 4", 9, 1f, N(268, 118), N(290, 84), N(294, 48), N(306, 12));

            Jaws(p);
            Body(p);
            Eye(p);
            Tube(p, N(310, 148), N(338, 151), 8f, 5f, 0.9f, 62, 0.3f);
            Still(p, "Socle de l'antenne");
            Whip(p, N(336, 150), 62f, 236f, 150f, 1f);
            Swing(p, "Antenne", N(336, 150), 11f, 200f, 1f, 1.8f, 0f);
            Claw(p, "", N(286, 136), N(318, 92), N(336, 100), 6f, 1.1f, 1f, 24f, 10);

            PrehistoricArt.Body(p, 240f, 3f, 5f, 1f, 0f, Ink, 0.62f);
            PixelArt.SelectiveOutline(p, Ink, 0.62f);
            return p;
        }

        // =====================================================================
        // La carapace
        // =====================================================================

        /// <summary>
        /// La matière de l'armure en un point : bronze marbré, grains, algues là où le dessus est à plat. <paramref name="height"/> va
        /// du bas (-1) au haut (1) de la plaque.
        /// </summary>
        private static Color Armor(int x, int y, float height, float light, float red, int seed)
        {
            float cloud = Mathf.PerlinNoise(x * 0.05f + seed * 3.1f, y * 0.055f + 30f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.32f + 60f, y * 0.32f + seed) - 0.5f;
            float tone = height + cloud * 1.2f + grain * 0.4f;
            Color c = tone > 0f ? Color.Lerp(Shell, Bright, Mathf.Clamp01(tone) * 0.55f) : Color.Lerp(Shell, Dark, Mathf.Clamp01(-tone) * 0.8f);
            c = Color.Lerp(c, Red, Mathf.Clamp01(red + grain * 0.4f + cloud * 0.5f * Mathf.Sign(red)));
            float moss = Mathf.PerlinNoise(x * 0.07f + 90f, y * 0.1f + seed * 2f) + height * 0.22f;
            if (red < 0.35f && moss > 0.7f) c = Color.Lerp(c, Algae, Mathf.InverseLerp(0.7f, 0.9f, moss) * 0.7f);

            // Tubercules : un point clair, son ombre juste dessous.
            float bump = Hash(x / 2, y / 2, 801 + seed);
            if (bump > 0.93f) light += y % 2 == 0 ? -0.28f : 0.34f;
            float fine = Hash(x, y, 811);
            if (fine < 0.07f) light -= 0.22f;

            // Fentes sinueuses.
            float crack = Mathf.PerlinNoise(x * 0.05f + 12.3f + seed * 1.7f + grain * 0.35f, y * 0.06f + 55.4f + cloud * 0.8f);
            if (Mathf.Abs(crack - 0.36f) < 0.008f) light *= 0.36f; else if (crack > 0.368f && crack < 0.384f) light += 0.16f;
            return Solid(Shade(c, Mathf.Max(0.14f, light + grain * 0.24f)));
        }

        /// <summary>Remplit une plaque bombée : arête claire en haut, ombre dessous. <paramref name="red"/> rougit selon la hauteur (-1 à 1).</summary>
        private static void Plate(Color[,] p, Vector2[] outline, float dim, int seed, Func<float, float> red = null)
        {
            List<Vector2> shape = Smoothed(outline);
            float x0 = float.MaxValue, x1 = 0f, y0 = float.MaxValue, y1 = 0f;
            foreach (Vector2 q in shape)
            {
                x0 = Mathf.Min(x0, q.x);
                x1 = Mathf.Max(x1, q.x);
                y0 = Mathf.Min(y0, q.y);
                y1 = Mathf.Max(y1, q.y);
            }

            for (int x = Mathf.Max(0, (int)x0); x <= x1 && x < Width; x++)
            for (int y = Mathf.Max(0, (int)y0); y <= y1 && y < Height; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                // Épaisseur de plaque au-dessus et au-dessous de ce point : le volume.
                float up = 1f, down = 1f;
                while (up < 60f && AquiInside(shape, x, y + up)) up += 2f;
                while (down < 60f && AquiInside(shape, x, y - down)) down += 2f;
                float h = (down - up) / (down + up), light = 0.82f + 0.36f * Mathf.Sin((h + 0.1f) * 1.4f);
                if (up < 2.5f) light += 0.4f;
                if (down < 3.5f) light -= 0.3f;
                if (h > 0.45f && h < 0.62f && Mathf.PerlinNoise(x * 0.12f, seed * 5f) > 0.5f) light += 0.34f;
                p[x, y] = Armor(x, y, h, light * dim, red?.Invoke(h) ?? 0f, seed);
                if (AquiNearest(shape, N(x, y), out _) < 1f) p[x, y] = Color.Lerp(p[x, y], Ink, 0.75f);
            }
        }

        private static List<Vector2> Smoothed(Vector2[] outline)
        {
            var closed = new Vector2[outline.Length + 1];
            outline.CopyTo(closed, 0);
            closed[outline.Length] = outline[0];
            return AquiSmooth(closed);
        }

        private static void Body(Color[,] p)
        {
            Plate(p, Carapace, 1f, 1, h => h < -0.55f ? 0.35f : 0f);

            // Le sillon qui sépare la tête du thorax, et la ligne du dos.
            for (int y = 112; y <= 198; y++)
            {
                float k = (y - 112) / 86f, x = 236f + 34f * (k - 0.42f) * (k - 0.42f) * 2.6f + 1.4f * Mathf.Sin(y * 0.4f);
                for (int w = -4; w <= 4; w++) Tint(p, N(Mathf.Round(x) + w, y), w == 0 || w == 1 ? 0.3f : w > 1 ? 0.5f + 0.12f * w : 1.3f + 0.06f * w);
            }

            for (int x = 178; x <= 234; x++) Tint(p, N(x, 178f + 7f * Mathf.Sin((x - 178) * 0.045f)), 0.5f);

            // Épines du rostre, du front et des joues.
            for (int i = 0; i < 5; i++) Spine(p, N(340 - i * 11, 188 + i * 0.6f), N(0.75f, 1f), 9f - i, 2.6f);
            Spine(p, N(300, 150), N(1f, -0.1f), 12f, 3.4f);
            Spine(p, N(292, 134), N(1f, -0.35f), 10f, 3f);
            for (int i = 0; i < 4; i++) Spine(p, N(250 - i * 17, 200 - i * 0.8f), N(0.4f, 1f), 7f, 3f);

            foreach (Vector3 m in new[] { M(186, 190, 9), M(214, 198, 9), M(200, 201, 11), M(206, 188, 8), M(194, 182, 7) }) Mussel(p, m);
            Still(p, "Carapace");
            Weed(p, "Algues 1", N(224, 106), 34f, 3);
            Weed(p, "Algues 2", N(186, 112), 26f, 7);
        }

        private static Vector3 M(float x, float y, float r) => new Vector3(x, y, r);

        private static void Tint(Color[,] p, Vector2 at, float light)
        {
            int x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
            if (x >= 0 && y >= 0 && x < Width && y < Height && p[x, y].a > 0.5f) p[x, y] = Solid(Shade(p[x, y], light));
        }

        private static void Spine(Color[,] p, Vector2 root, Vector2 way, float length, float wide, float dim = 1f)
        {
            way = way.normalized;
            var side = new Vector2(-way.y, way.x);
            for (float k = 0f; k <= 1f; k += 0.04f)
            for (float s = -wide * (1f - k); s <= wide * (1f - k); s += 0.4f)
                Dot(p, root + way * (k * length) + side * s, Solid(Shade(Color.Lerp(Shell, Bone, k * 0.9f), dim * (1f + 0.3f * s / wide))));
        }

        /// <summary>Une moule zébrée, plantée de travers.</summary>
        private static void Mussel(Color[,] p, Vector3 m)
        {
            float tilt = 0.5f + Hash((int)m.x, (int)m.y, 31) * 2f;
            var way = new Vector2(Mathf.Cos(tilt), Mathf.Sin(tilt));
            for (float x = -m.z - 1f; x <= m.z + 1f; x += 0.5f)
            for (float y = -m.z - 1f; y <= m.z + 1f; y += 0.5f)
            {
                float u = (x * way.x + y * way.y) / m.z, v = (-x * way.y + y * way.x) / (m.z * (0.62f + 0.22f * u)), r = u * u + v * v;
                if (r > 1.3f) continue;
                Color c = r > 1f ? Ink : Mathf.Repeat((u + 1f + v * v * 0.35f) * 2.6f, 1f) < 0.3f ? C(112, 122, 142) : C(44, 50, 74);
                Dot(p, N(m.x + x, m.y + y), r > 1f ? c : Solid(Shade(c, 0.95f + 0.45f * v)));
            }
        }

        private static void Weed(Color[,] p, string name, Vector2 root, float length, int seed)
        {
            for (int i = 0; i < 4; i++)
            for (float k = 0f; k <= 1f; k += 0.01f)
            {
                float reach = length * (0.6f + 0.4f * Hash(i, seed, 41));
                Vector2 at = root + N(i * 4f - 6f + 3f * Mathf.Sin(k * 5f + i * 2f + seed), -k * reach);
                Dot(p, at, Solid(Shade(Algae, 0.65f + 0.5f * Hash(i, seed, 43))));
                if (k < 0.6f) Dot(p, at + Vector2.right, Solid(Shade(Algae, 1.15f)));
            }

            Swing(p, name, root, 14f, length, 0.9f, 1.6f, seed, 2f);
        }

        // =====================================================================
        // La queue
        // =====================================================================

        private static void Abdomen(Color[,] p)
        {
            const int rings = 6;
            for (int x = 20; x < 200; x++)
            for (int y = 70; y < 206; y++)
            {
                if (!OnSpine(_tail, x, y, out float s, out float u, out float near)) continue;
                float at = Mathf.Min(s, 0.995f) * rings, part = Mathf.Repeat(at, 1f), light = 0.8f + 0.38f * Mathf.Sin((u + 0.1f) * 1.4f);
                // Chaque anneau passe sous le précédent : bord clair, puis ombre portée.
                if (part > 0.86f) light += 0.32f; else if (part < 0.16f) light -= 0.42f * (1f - part / 0.16f);
                if (near > -2.4f && u > 0f) light += 0.3f;
                if (u > 0.4f && u < 0.56f && part > 0.3f) light += 0.28f;
                p[x, y] = Armor(x, y, u, light, u < -0.5f ? 0.45f : part > 0.86f ? 0.22f : 0f, 2 + (int)at);
                if (part < 0.05f || near > -0.8f) p[x, y] = Color.Lerp(p[x, y], Ink, 0.8f);
            }

            // Les flancs pointus des anneaux, qui pendent sous la queue.
            for (int i = 0; i < rings - 1; i++)
            {
                int k = (int)((i + 0.62f) / rings * (_tail.Length - 1));
                Vector3 c = _tail[k], n = _tail[Mathf.Min(_tail.Length - 1, k + 2)];
                Vector2 way = new Vector2(n.x - c.x, n.y - c.y).normalized, belly = new Vector2(-way.y, way.x);
                if (belly.y > 0f && i < 3) belly = -belly;
                Vector2 root = new Vector2(c.x, c.y) + belly * (c.z * 0.72f);
                float w = 13f - i * 1.3f;
                Plate(p, new[] { root - way * w, root - way * (w * 0.8f) + belly * 10f, root + way * (w * 0.4f) + belly * (24f - i * 2f), root + way * w + belly * 8f, root + way * w }, 0.86f, 20 + i, h => 0.5f);
            }

            foreach (Vector3 m in new[] { M(140, 198, 8), M(152, 198, 9) }) Mussel(p, m);
            Swing(p, "Queue", N(182, 150), 8f, 150f, 1f, 0.9f, 1f);
        }

        /// <summary>L'éventail du bout de la queue : cinq palettes nervurées, bordées de soies.</summary>
        private static void Fan(Color[,] p)
        {
            Vector2 root = N(55, 104);
            foreach (int i in new[] { 0, 4, 1, 3, 2 })
            {
                float a = (-158f + i * 33f) * Mathf.Deg2Rad, length = i == 2 ? 62f : 56f;
                Vector2 way = new Vector2(Mathf.Cos(a), Mathf.Sin(a)), side = new Vector2(-way.y, way.x);
                for (float k = 0f; k <= 1.12f; k += 0.006f)
                for (float s = -1f; s <= 1f; s += 0.025f)
                {
                    float w = Curve(k, 0f, 8f, 0.45f, 15f, 0.8f, 18f, 1f, 12f, 1.12f, 11f), round = k - 0.12f * (1f - s * s);
                    if (round > 1f) continue;
                    bool hair = round > 0.9f;
                    if (hair && Mathf.Repeat(s * 9f, 1f) < 0.45f) continue;
                    Vector2 at = root + way * (k * length) + side * (s * w);
                    int x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
                    float rib = Mathf.Abs(s) < 0.1f ? 0.35f : Mathf.Repeat(s * 4f + 0.5f, 1f) < 0.2f ? -0.2f : 0f;
                    Color c = hair ? C(120, 92, 62) : Armor(x, y, s * 0.5f, 0.86f + rib + (Mathf.Abs(k - 0.62f) < 0.02f ? -0.4f : 0f), 0.28f, 30 + i);
                    if (Mathf.Abs(s) > 0.93f) c = Ink;
                    PixelArt.Set(p, x, y, c);
                }
            }

        }

        // =====================================================================
        // Les pattes
        // =====================================================================

        /// <summary>Un tronçon d'armure entre deux articulations.</summary>
        private static void Tube(Color[,] p, Vector2 a, Vector2 b, float r0, float r1, float dim, int seed, float red)
        {
            Vector2 way = (b - a).normalized, side = new Vector2(-way.y, way.x);
            if (side.y < 0f) side = -side;
            float length = Vector2.Distance(a, b);
            for (int pass = 0; pass < 2; pass++)
            for (float k = 0f; k <= length; k += 0.4f)
            {
                float t = k / length, r = Mathf.Lerp(r0, r1, t) * (1f + 0.16f * Mathf.Sin(t * Mathf.PI)) + (pass == 0 ? 1f : 0f);
                for (float s = -r; s <= r; s += 0.4f)
                {
                    Vector2 at = a + way * k + side * s;
                    int x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
                    float u = s / r, light = 0.8f + 0.4f * u + (u > 0.35f && u < 0.6f ? 0.24f : 0f) - (t < 0.1f ? 0.3f : 0f) + (t > 0.9f ? 0.2f : 0f);
                    PixelArt.Set(p, x, y, pass == 0 ? Ink : Armor(x, y, u, light * dim, red + (u < -0.3f ? 0.2f : 0f), seed));
                }
            }
        }

        private static void Leg(Color[,] p, string name, int seed, float dim, Vector2 hip, Vector2 knee, Vector2 ankle, Vector2 foot)
        {
            Tube(p, ankle, foot, 4.6f, 0.8f, dim, seed, 0.3f);
            Tube(p, knee, ankle, 6f, 4.4f, dim, seed, 0.12f);
            Tube(p, hip, knee, 8.4f, 6.6f, dim, seed, 0f);
            Vector2 outward = (knee - Vector2.Lerp(hip, ankle, 0.5f)).normalized;
            Spine(p, knee + outward * 4f, outward + Vector2.up * 0.4f, 8f, 2.6f, dim);
            Swing(p, name, hip, 10f, Vector2.Distance(hip, foot), 0.8f, 0.5f, seed * 1.9f);
        }

        // =====================================================================
        // Les pinces
        // =====================================================================

        // La main et son doigt fixe (dessous), puis le doigt qui claque : le long de la pince, en travers.
        private static readonly Vector2[] Palm =
        {
            N(0, -9), N(10, -22), N(32, -31), N(60, -31), N(86, -26), N(108, -15), N(121, 1), N(106, -7), N(90, -10), N(74, -9), N(66, -3), N(66, 10), N(56, 24), N(34, 29), N(12, 21), N(0, 9),
        };

        private static readonly Vector2[] Finger = { N(46, 22), N(54, 31), N(74, 34), N(98, 27), N(115, 12), N(120, -2), N(106, 8), N(90, 14), N(74, 12), N(64, 4), N(52, 8) };
        private static readonly Vector2 Knuckle = N(58, 17);

        /// <summary>Un bras et sa pince. <paramref name="open"/> : angle du doigt, dessiné ouvert.</summary>
        private static void Claw(Color[,] p, string name, Vector2 shoulder, Vector2 elbow, Vector2 wrist, float heading, float scale, float dim, float open, int seed)
        {
            float a = heading * Mathf.Deg2Rad, cos = Mathf.Cos(a) * scale, sin = Mathf.Sin(a) * scale;
            Vector2 At(Vector2 q) => wrist + N(q.x * cos - q.y * sin, q.x * sin + q.y * cos);
            Vector2 Turned(Vector2 q)
            {
                float o = open * Mathf.Deg2Rad;
                Vector2 d = q - Knuckle;
                return At(Knuckle + N(d.x * Mathf.Cos(o) - d.y * Mathf.Sin(o), d.x * Mathf.Sin(o) + d.y * Mathf.Cos(o)));
            }

            Tube(p, shoulder, elbow, 12f * scale, 15f * scale, dim, seed, 0.05f);
            Tube(p, elbow, wrist + (wrist - elbow).normalized * 10f, 15f * scale, 12f * scale, dim, seed + 1, 0.12f);
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = Vector2.Lerp(shoulder, elbow, 0.45f + i * 0.25f);
                Spine(p, at + Vector2.up * (9f * scale), N(0.5f, 1f), 9f * scale, 3f * scale, dim);
            }

            // Les dents du doigt fixe d'abord, pour qu'elles sortent de sous l'armure.
            for (int i = 0; i < 6; i++) Tooth(p, At(N(72 + i * 7.4f, -8.5f + i * i * 0.18f)), (i == 1 ? 5.4f : 3.6f - i * 0.2f) * scale, dim);
            Plate(p, Array.ConvertAll(Palm, At), dim, seed + 2, h => h < -0.1f ? Mathf.InverseLerp(-0.1f, -0.9f, h) * 0.9f : 0f);
            for (int i = 0; i < 5; i++) Spine(p, At(N(16 + i * 10f, 22f + (i < 3 ? i * 2f : 6f - i))), At(N(0.35f, 1f)) - At(Vector2.zero), 7f * scale, 2.6f * scale, dim);
            for (int i = 0; i < 4; i++) Spine(p, At(N(36 + i * 15f, -29f + i * 1.4f)), At(N(0.5f, -1f)) - At(Vector2.zero), 6f * scale, 2.4f * scale, dim);
            ArmMoves(p, "Pince " + name, shoulder, seed);

            for (int i = 0; i < 6; i++) Tooth(p, Turned(N(72 + i * 7.2f, 11.5f - i * i * 0.26f)), (i == 2 ? 5f : 3.4f - i * 0.2f) * scale, dim);
            Plate(p, Array.ConvertAll(Finger, Turned), dim, seed + 3, h => h < 0f ? -h * 0.9f : 0f);
            BeastCutter.Active?.Cut(p, new BeastPart { Name = "Doigt " + name, Move = BeastMove.Jaw, Pivot = At(Knuckle), Amount = open + 12f, Rest = -open, Flex = 1f, Carrier = shoulder, Carry = ArmSwing, Phase = seed * 0.4f });

            // L'articulation, avec la tache claire de l'écrevisse signal.
            Vector2 joint = At(Knuckle);
            float size = 11f * scale;
            for (float x = -size - 1f; x <= size + 1f; x++)
            for (float y = -size - 1f; y <= size + 1f; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y) / size * (0.8f + 0.55f * Mathf.PerlinNoise(x * 0.16f + seed * 2f + 20f, y * 0.16f + 20f));
                if (r > 1.08f) continue;
                Color c = Color.Lerp(C(226, 248, 240), Color.Lerp(Signal, C(62, 108, 108), Mathf.InverseLerp(0.45f, 1f, r)), Mathf.InverseLerp(0f, 0.45f, r));
                Dot(p, joint + N(x, y), r > 1f ? Ink : Solid(Shade(c, (0.5f + 0.5f * dim) * (0.94f + 0.16f * y / size))));
            }

            ArmMoves(p, "Tache " + name, shoulder, seed);
        }

        private const float ArmSwing = 8f;

        /// <summary>Le bras se brandit d'un bloc depuis l'épaule ; le doigt de la pince suit (<see cref="BeastPart.Carry"/>).</summary>
        private static void ArmMoves(Color[,] p, string name, Vector2 shoulder, int seed) => Swing(p, name, shoulder, ArmSwing, 150f, 0f, 0f, seed * 0.4f);

        private static void Tooth(Color[,] p, Vector2 at, float r, float dim)
        {
            Disc(p, at.x, at.y, r + 1f, Ink);
            Disc(p, at.x, at.y, r, Solid(Shade(Bone, 0.78f * dim)));
            Disc(p, at.x - r * 0.25f, at.y + r * 0.25f, r * 0.5f, Solid(Shade(Bone, 1.1f * dim)));
        }

        // =====================================================================
        // La tête
        // =====================================================================

        /// <summary>Les pattes-mâchoires : trois crochets repliés sous la tête, qui mâchonnent.</summary>
        private static void Jaws(Color[,] p)
        {
            for (int i = 2; i >= 0; i--)
            {
                Vector2 hip = N(286 + i * 7, 138 + i * 4), knee = hip + N(26, -12 + i * 2), tip = knee + N(-3, -22);
                Tube(p, knee, tip, 4.4f, 1f, 0.95f - i * 0.16f, 50 + i, 0.5f);
                Tube(p, hip, knee, 6f, 5f, 0.95f - i * 0.16f, 50 + i, 0.3f);
                Swing(p, "Mâchoire " + (i + 1), hip, 7f, 44f, 0.5f, 0.5f, i * 2f, 2f);
            }
        }

        /// <summary>L'oeil sur son pédoncule : une grosse bille à facettes, froide et luisante.</summary>
        private static void Eye(Color[,] p)
        {
            Tube(p, N(300, 160), EyeAt, 8f, 9f, 0.9f, 60, 0f);
            for (int x = -13; x <= 13; x++)
            for (int y = -13; y <= 13; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y);
                if (r > 12.6f) continue;
                Color c = Ink;
                if (r < 11.2f)
                {
                    bool seam = (x + (y % 6 == 0 ? 0 : (y + 60) / 3 % 2 * 2)) % 4 == 0 || (y + 60) % 3 == 0;
                    c = Color.Lerp(C(222, 255, 236), C(34, 116, 118), Mathf.InverseLerp(1f, 11f, r + (x - y) * 0.16f));
                    if (seam) c = Darker(c, 0.74f);
                    if (y > 6) c = Darker(c, 0.6f);
                }

                Dot(p, EyeAt + N(x, y), Solid(c));
            }

            Still(p, "Oeil");
            for (float y = -8f; y <= 8f; y += 0.5f)
            for (float x = -2.4f * (1f - y * y / 70f); x <= 2.4f * (1f - y * y / 70f); x += 0.5f) Dot(p, EyeAt + N(x, y), C(6, 14, 18));
            Disc(p, EyeAt.x - 4f, EyeAt.y + 5f, 1.7f, Color.white);
            EyeMoves(p, EyeAt, 12f, 12f, Shade(Shell, 0.9f));

            // L'arcade épineuse par-dessus.
            Plate(p, new[] { N(294, 176), N(306, 184), N(326, 180), N(344, 186), N(330, 172), N(312, 171) }, 1.04f, 61);
            Still(p, "Arcade");
        }

        /// <summary>Une longue antenne annelée qui s'incurve.</summary>
        private static void Whip(Color[,] p, Vector2 root, float heading, float length, float curl, float dim)
        {
            Vector2 at = root;
            for (float k = 0f; k <= length; k += 0.4f)
            {
                float t = k / length, a = (heading + curl * t + 8f * Mathf.Sin(t * 7f)) * Mathf.Deg2Rad, r = Mathf.Lerp(3.6f, 0.5f, Mathf.Pow(t, 0.6f));
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var side = new Vector2(-way.y, way.x);
                float ring = Mathf.Repeat(k / 5f, 1f);
                for (float s = -r; s <= r; s += 0.4f)
                    Dot(p, at + side * s, Solid(Shade(Color.Lerp(Red, Bright, t), dim * (0.85f + 0.3f * s / r - (ring < 0.3f ? 0.3f : 0f)))));
                at += way * 0.4f;
            }
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }
    }
}
