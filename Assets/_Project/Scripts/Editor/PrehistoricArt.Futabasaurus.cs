using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Futabasaurus, plésiosaure du Crétacé du Japon : cou interminable, petite tête aux dents en aiguilles, corps rond
    /// et quatre longues rames. Robe violette, dents de scie turquoise le long du cou et zébrures sur le dos, ventre pâle.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string FutabasaurusId = "futabasaurus-suzukii";
        private const int FutaWidth = 392;
        private const int FutaHeight = 168;
        private const float FutaTilt = -12f;
        private const float FutaScale = 1.18f;
        private static readonly Vector2 FutaJaw = new Vector2(345f, 136f);

        private static readonly Vector3[] FutaLine =
        {
            new Vector3(24f, 60f, 1.2f), new Vector3(42f, 63f, 3.8f), new Vector3(58f, 65f, 7f), new Vector3(72f, 66f, 12f),
            new Vector3(87f, 67f, 18.5f), new Vector3(103f, 68f, 24f), new Vector3(121f, 69f, 25.5f), new Vector3(139f, 73f, 22f),
            new Vector3(156f, 79f, 16f), new Vector3(175f, 88f, 11.5f), new Vector3(197f, 101f, 9.2f), new Vector3(218f, 118f, 8.2f),
            new Vector3(236f, 133f, 7.8f), new Vector3(256f, 145f, 7.5f), new Vector3(277f, 150.5f, 7.2f), new Vector3(298f, 150f, 7.1f),
            new Vector3(314f, 146.5f, 7.2f), new Vector3(328f, 142.5f, 7.4f),
        };

        private static readonly Vector2[] FutaNearFront = { N(154, 62), N(163, 46), N(182, 33), N(201, 21), N(210, 13), N(207, 10), N(196, 12), N(178, 19), N(158, 30), N(144, 43), N(138, 56) };
        private static readonly Vector2[] FutaFarFront = { N(141, 50), N(146, 37), N(153, 27), N(157, 19), N(154, 16), N(145, 21), N(133, 31), N(123, 44) };
        private static readonly Vector2[] FutaNearBack = { N(118, 66), N(98, 63), N(72, 59), N(44, 51), N(21, 41), N(13, 35), N(18, 33), N(42, 36), N(72, 40), N(98, 45), N(114, 52) };
        private static readonly Vector2[] FutaFarBack = { N(86, 54), N(68, 46), N(53, 35), N(40, 21), N(34, 10), N(38, 8), N(51, 16), N(66, 28), N(82, 40), N(94, 50) };

        private static Vector2 FutaHead(float u, float v)
        {
            float a = FutaTilt * Mathf.Deg2Rad;
            return FutaJaw + FutaScale * new Vector2(u * Mathf.Cos(a) - v * Mathf.Sin(a), u * Mathf.Sin(a) + v * Mathf.Cos(a));
        }

        private static Vector2 FutaLocal(float x, float y)
        {
            float a = FutaTilt * Mathf.Deg2Rad;
            Vector2 d = (new Vector2(x, y) - FutaJaw) / FutaScale;
            return new Vector2(d.x * Mathf.Cos(a) + d.y * Mathf.Sin(a), -d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
        }

        // Profils : nuque renflée, front qui descend, museau plat ; la gueule presque fermée.
        private static float FutaTop(float u) => Curve(u, -27f, 5f, -24f, 9f, -19f, 12.2f, -13f, 13.4f, -6f, 13f, 0f, 11.4f, 6f, 8.6f, 12f, 6.3f, 20f, 4.6f, 28f, 3.4f, 32f, 2f, 34f, 0.3f);
        private static float FutaMouth(float u) => Curve(u, -27f, -1f, -2f, 1.4f, 4f, 0.2f, 14f, -0.6f, 24f, 0.2f, 34f, -0.4f);
        private static float FutaLow(float u) => Curve(u, -27f, -4f, -22f, -6.2f, -12f, -7f, -2f, -6f, 8f, -4.8f, 20f, -4f, 29f, -3.2f, 32.5f, -1f);

        private static Color[,] Futabasaurus()
        {
            var p = new Color[FutaWidth, FutaHeight];
            List<SpinePoint> spine = Spine(FutaLine);
            Color back = C(64, 36, 100), side = C(98, 58, 140), belly = C(220, 216, 208), glow = C(88, 200, 198), ink = C(30, 18, 52);

            BasiloFin(p, FutaFarFront, N(134, 50), C(80, 50, 116), ink, 3, false);
            PaleUnder(p, FutaFarFront, N(134, 50), 1f, belly, 0.62f);
            Swing(p, "Rame", N(136, 54), 24f, 42f, 0.3f, 0.6f, 0.4f);
            BasiloFin(p, FutaFarBack, N(90, 52), C(80, 50, 116), ink, 4, false);
            PaleUnder(p, FutaFarBack, N(90, 52), -1f, belly, 0.62f);
            Swing(p, "Rame", N(92, 56), 20f, 66f, 0.4f, 0.7f, -1.5f);

            for (int x = 0; x < FutaWidth; x++)
            for (int y = 0; y < FutaHeight; y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                float s = at.Length / spine[spine.Count - 1].Length;
                float trunk = Mathf.InverseLerp(0.46f, 0.36f, s);   // 1 sur le corps, 0 sur le cou
                float wave = Mathf.PerlinNoise(x * 0.06f + 3f, y * 0.06f + 9f) - 0.5f, fine = Mathf.PerlinNoise(x * 0.22f, y * 0.22f + 30f) - 0.5f;
                Color c = Color.Lerp(side, back, Mathf.Clamp01(Mathf.InverseLerp(-0.25f, 0.8f, v + wave * 0.6f)));

                // Le cou : des dents de scie turquoise, larges sur la nuque et pointues vers le bas.
                float tooth = Mathf.Abs(Mathf.Repeat(at.Length / 9.6f, 1f) - 0.5f) * 2f;
                float long01 = Mathf.Lerp(0.02f, -0.2f, Hash(Mathf.FloorToInt(at.Length / 9.6f), 2, 6));
                bool saw = tooth < 0.62f * Mathf.InverseLerp(long01, 0.95f, v + fine * 0.12f);
                // Le dos et la queue : des zébrures qui ondulent et se rejoignent.
                float lane = (x - 20f + wave * 7f + Mathf.Sin(y * 0.22f + x * 0.05f) * 1.7f + v * 3f) / 7.6f;
                float zebra = Mathf.Abs(Mathf.Repeat(lane, 1f) - 0.5f) * 2f;
                float foot = Mathf.Lerp(0.18f, -0.34f, Hash(Mathf.FloorToInt(lane), 4, 6));
                bool band = zebra < Mathf.Lerp(0.05f, 0.64f, Mathf.InverseLerp(foot, foot + 0.6f, v + fine * 0.3f)) && v > foot && Mathf.PerlinNoise(x * 0.11f + 70f, y * 0.16f) > 0.27f;
                if (trunk > 0.5f + fine * 0.5f ? band : saw)
                {
                    Color bright = Color.Lerp(glow, C(142, 226, 214), Mathf.Clamp01(fine * 1.6f + 0.25f));
                    c = Color.Lerp(c, bright, v > 0.9f ? 0.65f : 0.95f);
                }

                // Ventre pâle, finement plissé sous le cou.
                float border = Mathf.Lerp(-0.12f, -0.42f, trunk) + wave * 0.25f;
                float white = Mathf.InverseLerp(border + 0.07f, border - 0.07f, v) * Mathf.InverseLerp(0.1f, 0.2f, s);
                if (white > 0f)
                {
                    Color pale = Color.Lerp(belly, C(190, 186, 188), Mathf.Clamp01(0.35f + fine * 1.2f));
                    if (Mathf.Repeat(at.Length * 0.32f + v * 0.8f, 1f) < 0.2f) pale = Darker(pale, 0.9f);
                    c = Color.Lerp(c, pale, white);
                }

                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                float light = 0.66f + 0.5f * Mathf.Clamp01(up.x * -0.28f + up.y * 0.6f + round * 0.7f);
                if (v > 0.45f && v < 0.68f) light += 0.12f;
                c = Shade(c, light);
                if (v < -0.5f) c = Color.Lerp(c, C(136, 126, 138), Mathf.InverseLerp(-0.5f, -1f, v) * 0.75f);
                float grain = Hash(x, y, 93);
                if (grain > 0.92f) c = Darker(c, 0.9f); else if (grain < 0.05f) c = Shade(c, 1.14f);
                c.a = 1f;
                p[x, y] = c;
            }

            Still(p, "Corps");
            FutaHeadArt(p, back, side, belly, glow, ink);
            BasiloFin(p, FutaNearFront, N(147, 60), C(106, 68, 150), ink, 7, true);
            PaleUnder(p, FutaNearFront, N(147, 60), -1f, belly, 0.8f, 3.4f);
            Swing(p, "Rame", N(147, 60), 24f, 80f, 0.3f, 0.7f, 0f);
            BasiloFin(p, FutaNearBack, N(116, 59), C(112, 74, 156), ink, 8, true);
            Swing(p, "Rame", N(116, 59), 17f, 104f, 0.4f, 0.8f, -1.9f);
            Body(p, 130f, 5f, 9f, 2.2f, 0f, C(18, 10, 34), 0.6f);
            PixelArt.SelectiveOutline(p, C(18, 10, 34), 0.6f);
            return p;
        }

        /// <summary>Le dessous clair d'une rame, visible d'un côté de son axe (<paramref name="side"/> : 1 à gauche de l'axe, -1 à droite).</summary>
        private static void PaleUnder(Color[,] p, Vector2[] outline, Vector2 root, float side, Color pale, float strength, float start = 1.2f)
        {
            var shape = CreatureShapes.Poly(Smooth(outline));
            Vector2 tip = root;
            foreach (Vector2 q in outline) if (Vector2.Distance(q, root) > Vector2.Distance(tip, root)) tip = q;
            Vector2 way = (tip - root).normalized;
            float length = Vector2.Distance(tip, root);
            for (int x = 0; x < p.GetLength(0); x++)
            for (int y = 0; y < p.GetLength(1); y++)
            {
                if (!shape(x + 0.5f, y + 0.5f)) continue;
                Vector2 d = new Vector2(x, y) - root;
                float along = Vector2.Dot(d, way) / length, across = (way.x * d.y - way.y * d.x) * side;
                float line = start + (Mathf.PerlinNoise(x * 0.15f, y * 0.15f) - 0.5f) * 3f;
                if (along < 0.22f || across < line) continue;
                float k = strength * Mathf.InverseLerp(0.22f, 0.36f, along) * Mathf.InverseLerp(line, line + 1.5f, across) * Mathf.InverseLerp(1f, 0.86f, along);
                Color c = Color.Lerp(p[x, y], Shade(pale, 0.82f + p[x, y].grayscale * 0.35f), k);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static void FutaHeadArt(Color[,] p, Color back, Color side, Color belly, Color glow, Color ink)
        {
            for (int x = 300; x < FutaWidth; x++)
            for (int y = 100; y < FutaHeight; y++)
            {
                Vector2 q = FutaLocal(x, y);
                float u = q.x, w = q.y;
                if (u < -27f || u > 34f || w > FutaTop(u) || w < FutaLow(u)) continue;
                float t = Mathf.InverseLerp(FutaLow(u), FutaTop(u), w), fine = Mathf.PerlinNoise(x * 0.2f + 5f, y * 0.2f + 5f) - 0.5f;
                bool upper = w > FutaMouth(u);
                Color c = upper ? Color.Lerp(side, back, Mathf.Clamp01(t * 1.6f - 0.55f + fine)) : Color.Lerp(belly, C(188, 184, 190), Mathf.Clamp01(0.3f + fine));
                // Nuque tachetée, mufle plus clair ; un trait turquoise part de l'œil et se perd dans le cou.
                if (upper && u < 2f && Mathf.PerlinNoise(x * 0.34f + 50f, y * 0.34f) > 0.66f) c = Darker(c, 0.72f);
                if (upper && u > 14f) c = Color.Lerp(c, C(132, 88, 168), 0.3f);
                if (u < 0f && u > -21f && Mathf.Abs(w - 5.4f + u * 0.06f) < 1.1f * Mathf.InverseLerp(-21f, -6f, u)) c = Color.Lerp(c, glow, 0.85f);
                if (!upper && u > -20f && w > FutaMouth(u) - 1.6f && u < 0f) c = Color.Lerp(c, side, 0.6f);
                float round = t * 2f - 1f;
                c = Shade(c, 0.76f + 0.44f * Mathf.Clamp01(round * 0.5f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f));
                if (Hash(x, y, 94) > 0.92f) c = Darker(c, 0.88f);
                if (u < -16f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-27f, -16f, u)));
                c.a = 1f;
                p[x, y] = c;
            }

            // La fente de la gueule, puis les aiguilles qui se croisent par-dessus les lèvres.
            for (float u = -3f; u < 33.5f; u += 0.3f)
            {
                Dot(p, FutaHead(u, FutaMouth(u)), C(38, 14, 34));
                if (u > 1f && u < 32f) Dot(p, FutaHead(u, FutaMouth(u) - 0.8f), C(92, 40, 62));
            }

            bool Under(int x, int y)
            {
                Vector2 q = FutaLocal(x, y);
                return q.x > -16f && q.y < FutaMouth(q.x) + 0.4f;
            }

            Still(p, "Tête", (x, y) => !Under(x, y));
            FutaTeeth(p, C(244, 240, 222), 1);
            Jaw(p, FutaHead(-7f, 0f), 0f, -23f, 14f, null, 0.7f);
            FutaTeeth(p, C(244, 240, 222), 0);

            // L'œil turquoise sous une arcade, la narine, et les plis de la commissure.
            Vector2 eye = FutaHead(4.5f, 5.4f);
            Disc(p, eye.x, eye.y, 3.3f, ink);
            Disc(p, eye.x, eye.y, 2.2f, C(74, 190, 206));
            Still(p, "Oeil");
            Disc(p, eye.x, eye.y + 0.2f, 1f, C(8, 10, 20));
            Dot(p, eye + new Vector2(-1.1f, 1f), Color.white);
            Gaze(p, eye, 1f);
            BeastCutter.Active?.Lid(eye, 3.4f, 3.4f, C(92, 56, 132));
            for (float u = 0.5f; u < 10f; u += 0.3f) Dot(p, FutaHead(u, 8.9f - (u - 0.5f) * 0.2f), C(150, 108, 184));
            Dot(p, FutaHead(15f, 4f), ink);
            Dot(p, FutaHead(15.8f, 3.9f), ink);
            Still(p, "Museau");
        }

        private static void FutaTeeth(Color[,] p, Color color, int first)
        {
            for (int i = first; i < 12; i += 2)
            {
                float u = 4f + i * 2.45f, size = 2.3f + (i * 7 % 4) * 0.45f + (i > 7 ? 0.7f : 0f), way = i % 2 == 0 ? -1f : 1f;
                for (float s = 0f; s <= size; s += 0.3f)
                {
                    Dot(p, FutaHead(u + s * 0.12f, FutaMouth(u) + way * s), s > size - 0.7f ? Darker(color, 0.9f) : color);
                    if (s < size * 0.45f) Dot(p, FutaHead(u - 0.8f, FutaMouth(u) + way * s), Darker(color, 0.74f));
                }
            }
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        private static Color[,] FutabasaurusSlab()
        {
            Color[,] alive = Futabasaurus();
            Color[,] p = BlankSlab(FutaWidth + Margin * 2, FutaHeight + Margin * 2, 33);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < FutaWidth; x++)
            for (int y = 0; y < FutaHeight; y++)
                if (alive[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = Darker(p[x + Margin, y + Margin], 0.84f);

            Color shadow = Darker(BoneColor, 0.62f);
            GreatPaddle(p, FutaFarFront, N(135, 48), shift, shadow);
            GreatPaddle(p, FutaFarBack, N(86, 50), shift, shadow);
            SpineBones(p, Spine(FutaLine), shift, 0.14f, 0.45f, false);
            GreatPaddle(p, FutaNearFront, N(149, 54), shift, shadow);
            GreatPaddle(p, FutaNearBack, N(110, 56), shift, shadow);

            for (int x = 300; x < FutaWidth; x++)
            for (int y = 100; y < FutaHeight; y++)
            {
                Vector2 q = FutaLocal(x, y);
                float u = q.x, w = q.y;
                int px = x + Margin, py = y + Margin;
                if (u < -19f + (w - 5f) * (w - 5f) * 0.09f || u > 33.5f || w > FutaTop(u) - 1f || w < FutaLow(u) * 0.75f || !OnSlab(p, px, py)) continue;
                if (w < FutaMouth(u) - 1f - 5f * Mathf.InverseLerp(-13f, -3f, u)) continue;
                float t = Mathf.InverseLerp(FutaLow(u), FutaTop(u), w);
                Color c = Color.Lerp(BoneColor, Shade(BoneLight, 1.18f), Mathf.Clamp01(t * 1.2f + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.7f));
                if (Hash(x, y, 51) > 0.95f) c = Darker(c, 0.82f);
                if ((u > -5f && Mathf.Abs(w - FutaMouth(u)) < 0.6f) || Mathf.Abs(u - 10f - (w - 3f) * 0.8f) < 0.45f) c = shadow;
                if (Oval(q, -9f, 6.6f, 5.6f, 4.2f) || Oval(q, 3.6f, 5.6f, 3.6f, 3.2f) || Oval(q, 15f, 3.8f, 1.8f, 0.9f))
                    c = Oval(q, -9f, 6.6f, 4.2f, 2.9f) || Oval(q, 3.6f, 5.6f, 2.4f, 2f) ? C(0.30f, 0.23f, 0.17f) : C(0.40f, 0.30f, 0.21f);
                c.a = 1f;
                p[px, py] = c;
            }

            var teeth = new Color[FutaWidth, FutaHeight];
            FutaTeeth(teeth, C(0.90f, 0.80f, 0.62f), 1);
            FutaTeeth(teeth, C(0.90f, 0.80f, 0.62f), 0);
            for (int x = 0; x < FutaWidth; x++)
            for (int y = 0; y < FutaHeight; y++)
                if (teeth[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = teeth[x, y];

            // Des dents de requin restées entre les côtes, comme sur le vrai squelette.
            foreach (Vector2 at in new[] { N(112, 78), N(127, 60), N(96, 70), N(140, 70) })
            for (int k = 0; k < 4; k++)
            for (int o = -(3 - k) / 2 - 1; o <= (3 - k) / 2 + 1; o++)
                if (k < 3 || o == 0) Dot(p, at + shift + N(o, -k), k == 0 ? C(0.34f, 0.30f, 0.30f) : C(0.20f, 0.20f, 0.24f));

            p = Rock(p, blank, FutaWidth + FutaHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
