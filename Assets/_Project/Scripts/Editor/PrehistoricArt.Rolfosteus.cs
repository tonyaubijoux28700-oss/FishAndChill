using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Rolfosteus, petit placoderme des récifs d'Australie au Dévonien : un long nez d'os en lance, la tête et les épaules
    /// sous des plaques cousues entre elles, et un corps souple jaune barré d'ardoise, au ventre blanc.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string RolfosteusId = "rolfosteus-canningensis";
        private const int RolfWidth = 350;
        private const int RolfHeight = 168;

        private static readonly Color RolfYellow = C(176, 152, 88);
        private static readonly Color RolfOchre = C(178, 118, 60);
        private static readonly Color RolfSlate = C(66, 62, 62);
        private static readonly Color RolfWhite = C(212, 200, 178);
        private static readonly Color RolfInk = C(28, 24, 24);
        private static readonly Vector2 RolfEye = new Vector2(264f, 100f);

        private static float RolfTop(float x) => Curve(x, 50f, 106f, 70f, 106f, 96f, 109f, 126f, 115f, 160f, 122f, 192f, 127f, 218f, 128.5f, 240f, 125f, 258f, 118.5f, 274f, 112f, 296f, 106f, 320f, 101f, 344f, 97f);
        private static float RolfLow(float x) => Curve(x, 50f, 96f, 70f, 92f, 96f, 87f, 126f, 80f, 160f, 73f, 192f, 68.5f, 220f, 68f, 240f, 70.5f, 258f, 75f, 272f, 80f, 283f, 86f);
        private static float RolfMouth(float x) => Curve(x, 246f, 82f, 256f, 83.5f, 268f, 87.5f, 284f, 91f, 300f, 93f, 320f, 94.4f, 344f, 96f);

        // Le bord arrière de la cuirasse, et la charnière de la nuque.
        private static float RolfRear(float y) => Curve(y, 66f, 206f, 78f, 190f, 92f, 183f, 104f, 188f, 116f, 180f, 130f, 168f);
        private static float RolfNeck(float y) => Curve(y, 66f, 236f, 80f, 236f, 94f, 229f, 110f, 224f, 130f, 214f);

        private static readonly Vector2[] RolfTail =
        {
            N(84, 107), N(64, 109), N(46, 118), N(28, 132), N(8, 145), N(5, 142), N(16, 128), N(28, 112), N(37, 98), N(39, 84), N(34, 68), N(28, 53), N(33, 51), N(46, 62), N(60, 78), N(72, 91), N(84, 92),
        };
        private static readonly Vector2[] RolfDorsal = { N(176, 120), N(169, 136), N(158, 150), N(148, 154), N(140, 149), N(138, 138), N(135, 126), N(124, 112) };
        private static readonly Vector2[] RolfPectoral = { N(221, 80), N(217, 64), N(206, 45), N(193, 30), N(183, 23), N(178, 28), N(180, 44), N(184, 60), N(190, 76), N(200, 84) };
        private static readonly Vector2[] RolfFarPectoral = { N(240, 76), N(239, 60), N(231, 45), N(221, 36), N(215, 40), N(216, 54), N(219, 74) };
        private static readonly Vector2[] RolfPelvic = { N(148, 80), N(143, 66), N(133, 53), N(124, 48), N(119, 53), N(121, 66), N(124, 84) };
        private static readonly Vector2[] RolfAnal = { N(104, 91), N(100, 79), N(91, 71), N(84, 71), N(82, 78), N(84, 94) };

        // Les sutures des plaques de la tête et des épaules.
        private static readonly Vector2[][] RolfSeams =
        {
            new[] { N(277, 111), N(266, 112), N(254, 112), N(243, 116), N(238, 126) },
            new[] { N(254, 112), N(248, 103), N(250, 94), N(258, 89), N(270, 91) },
            new[] { N(248, 103), N(238, 101), N(227, 103) },
            new[] { N(250, 94), N(243, 86), N(236, 80) },
            new[] { N(274, 101), N(282, 103), N(290, 107) },
            new[] { N(274, 98), N(284, 97), N(300, 94) },
            new[] { N(226, 102), N(212, 105), N(200, 103), N(187, 104) },
            new[] { N(212, 105), N(208, 116), N(200, 127) },
            new[] { N(229, 92), N(216, 86), N(204, 84), N(190, 80) },
        };

        private static List<Vector2>[] _rolfSeamLines;

        private static float RolfSeam(Vector2 q)
        {
            _rolfSeamLines ??= System.Array.ConvertAll(RolfSeams, AquiSmooth);
            float best = float.MaxValue;
            foreach (List<Vector2> line in _rolfSeamLines) best = Mathf.Min(best, AquiNearest(line, q, out _));
            return best;
        }

        private static Color[,] Rolfosteus()
        {
            var p = new Color[RolfWidth, RolfHeight];
            RolfFin(p, RolfFarPectoral, N(228, 78), Darker(RolfYellow, 0.62f), 0f);
            Swing(p, "Pectorale", N(228, 76), 14f, 40f, 0.6f, 0.8f, 0.6f);
            RolfFin(p, RolfTail, N(82, 99), RolfYellow, 0.5f);
            Swing(p, "Queue", N(72, 99), 11f, 66f, 0.8f, 1f, 1.4f);
            RolfFin(p, RolfDorsal, N(152, 112), Shade(RolfYellow, 1.02f), 0f);
            Swing(p, "Dorsale", N(152, 116), 6f, 40f, 0.7f, 0.7f);
            RolfFin(p, RolfAnal, N(95, 94), RolfSlate, 0f);
            Swing(p, "Anale", N(95, 90), 9f, 22f, 0.5f, 0.7f, 2.2f);

            RolfBody(p);
            if (Cutting)
                BeastCutter.Active.Cut(p, new BeastPart { Name = "Mâchoire", Move = BeastMove.Jaw, Pivot = N(250, 80), Amount = -22f, Soft = 10f, Flex = 1f },
                    (x, y) => x > 250 && y < RolfMouth(x) - 0.5f);
            Still(p, "Corps");
            RolfFace(p);

            RolfFin(p, RolfPelvic, N(136, 84), RolfWhite, 0f);
            Swing(p, "Pelvienne", N(136, 80), 12f, 34f, 0.5f, 0.8f, 1.8f, 0.5f);
            RolfFin(p, RolfPectoral, N(206, 86), RolfYellow, 0f);
            Swing(p, "Pectorale", N(206, 80), 17f, 60f, 0.6f, 0.8f, 0f, 0.5f);
            Body(p, 244f, 11f, 1.4f, 2.6f, 6f, RolfInk, 0.62f);
            PixelArt.SelectiveOutline(p, RolfInk, 0.62f);
            return p;
        }

        // =====================================================================
        // Les nageoires
        // =====================================================================

        /// <summary>Une nageoire charnue à l'attache, rayée de fins rayons vers le bord, plus sombre au bout.</summary>
        private static void RolfFin(Color[,] p, Vector2[] outline, Vector2 root, Color skin, float bars)
        {
            var closed = new Vector2[outline.Length + 1];
            outline.CopyTo(closed, 0);
            closed[outline.Length] = outline[0];
            List<Vector2> shape = AquiSmooth(closed);
            float reach = 1f;
            foreach (Vector2 q in shape) reach = Mathf.Max(reach, Vector2.Distance(q, root));
            for (int x = 0; x < RolfWidth; x++)
            for (int y = 0; y < RolfHeight; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                var q = new Vector2(x, y);
                float edge = AquiNearest(shape, q, out _), t = Vector2.Distance(q, root) / reach;
                float grain = Mathf.PerlinNoise(x * 0.3f + 12f, y * 0.3f) - 0.5f, cloud = Mathf.PerlinNoise(x * 0.09f, y * 0.09f + 21f) - 0.5f;
                Color c = Color.Lerp(skin, Darker(Color.Lerp(skin, RolfOchre, 0.5f), 0.8f), Mathf.InverseLerp(0.45f, 1f, t + cloud * 0.5f));
                if (bars > 0f && cloud > 0.1f) c = Color.Lerp(c, RolfSlate, bars * Mathf.InverseLerp(0.1f, 0.2f, cloud));
                float ray = Mathf.Repeat(Mathf.Atan2(q.y - root.y, q.x - root.x) * 22f + grain * 0.35f, 1f);
                float light = 1f + grain * 0.2f;
                if (t > 0.3f) light += ray < 0.26f ? -0.15f : ray < 0.5f ? 0.07f : 0f;
                light += 0.12f * Mathf.InverseLerp(0.4f, 0.1f, t);
                if (edge < 2.2f) light += 0.1f;
                if (Hash(x, y, 731) < 0.06f) light -= 0.14f;
                c = Shade(c, light);
                if (p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.InverseLerp(0f, 0.16f, t));
                c.a = 1f;
                p[x, y] = c;
            }
        }

        // =====================================================================
        // Le corps
        // =====================================================================

        private static void RolfBody(Color[,] p)
        {
            for (int x = 50; x < 345; x++)
            {
                float top = RolfTop(x), low = x < 283 ? RolfLow(x) : RolfMouth(x);
                for (int y = Mathf.CeilToInt(low); y <= top; y++)
                {
                    float v = (y - low) / Mathf.Max(1f, top - low);
                    float cloud = Mathf.PerlinNoise(x * 0.07f + 31f, y * 0.09f + 4f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.33f, y * 0.33f + 8f) - 0.5f;
                    bool head = x > RolfNeck(y), armour = x > RolfRear(y), jaw = x > 248 && y < RolfMouth(x);
                    Color c = armour ? RolfPlate(x, y, v, cloud, grain, head, jaw) : RolfSkin(x, v, cloud, grain);

                    float light = 0.84f + 0.3f * Mathf.Sin(Mathf.Clamp01(v * 0.94f + 0.06f) * Mathf.PI * 0.72f) + grain * 0.16f;
                    if (v < 0.09f) light -= 0.13f;
                    if (v > 0.7f && v < 0.84f && cloud > -0.1f) light += 0.1f;
                    float skin = Hash(x, y, 733);
                    if (skin > 0.94f) light += 0.12f; else if (skin < 0.07f) light -= 0.12f;

                    if (armour)
                    {
                        // Plaques : sillon sombre, arête claire juste à côté, os finement grenu.
                        float seam = RolfSeam(new Vector2(x, y));
                        float hinge = Mathf.Abs(x - RolfNeck(y)), rear = x - RolfRear(y);
                        if (seam < 0.8f || hinge < 0.9f) light -= 0.34f;
                        else if (seam < 2f || (x > RolfNeck(y) && hinge < 2.4f)) light += 0.15f;
                        if (rear < 1.2f) light -= 0.36f; else if (rear < 3.4f) light += 0.16f;
                        if (Mathf.PerlinNoise(x * 0.55f + 3f, y * 0.55f) > 0.7f) light -= 0.08f;
                    }
                    else
                    {
                        if (RolfRear(y) - x < 4f) light -= 0.18f;
                        // Ligne latérale, en petits tirets.
                        if (Mathf.Abs(v - 0.6f) < 0.026f && x % 4 < 3) light -= 0.16f;
                    }

                    c = Shade(c, light);
                    c.a = 1f;
                    p[x, y] = c;
                }
            }

            // La bouche, de la commissure jusqu'au départ du nez, et les petites plaques broyeuses.
            for (float x = 248f; x < 283f; x += 0.5f)
            {
                int ix = Mathf.RoundToInt(x), iy = Mathf.RoundToInt(RolfMouth(x));
                PixelArt.Set(p, ix, iy, C(52, 24, 26));
                PixelArt.Set(p, ix, iy - 1, C(88, 42, 38));
                PixelArt.Set(p, ix, iy + 1, Shade(RolfWhite, x > 262f && ix % 5 < 3 ? 1.06f : 0.82f));
            }
        }

        /// <summary>La peau : dos jaune, taches ocre au milieu, ventre blanc, et des barres d'ardoise qui descendent.</summary>
        private static Color RolfSkin(float x, float v, float cloud, float grain)
        {
            float h = v + cloud * 0.16f + grain * 0.07f;
            Color c = h > 0.36f ? RolfYellow : Color.Lerp(RolfWhite, RolfYellow, Mathf.InverseLerp(0.28f, 0.36f, h));
            float step = (x + cloud * 9f - v * 7f + 4f) / 21f, bar = Mathf.Abs(Mathf.Repeat(step, 1f) - 0.5f);
            float blot = Mathf.Sqrt(Mathf.Pow((0.5f - bar) / 0.36f, 2f) + Mathf.Pow((h - 0.5f) / 0.2f, 2f));
            if (blot < 1f) c = Color.Lerp(c, RolfOchre, Mathf.InverseLerp(1f, 0.6f, blot) * 0.85f);
            float width = Mathf.Lerp(0.14f, 0.2f, Mathf.InverseLerp(0.3f, 0.7f, v));
            float ends = Mathf.InverseLerp(0.02f, 0.1f, v) * Mathf.InverseLerp(0.8f, 0.64f, h);
            if (bar < width + grain * 0.12f) c = Color.Lerp(c, RolfSlate, 0.88f * ends);
            if (h > 0.78f) c = Color.Lerp(c, Darker(RolfYellow, 0.78f), Mathf.InverseLerp(0.78f, 0.96f, h) * 0.7f);
            return c;
        }

        /// <summary>Les plaques d'os : jaune et ocre, masque d'ardoise de l'oeil à l'épaule, gorge claire, nez qui fonce au bout.</summary>
        private static Color RolfPlate(float x, float y, float v, float cloud, float grain, bool head, bool jaw)
        {
            Color c = Color.Lerp(RolfYellow, RolfOchre, Mathf.Clamp01(0.24f + cloud * 1.5f));
            float h = v + cloud * 0.16f + grain * 0.06f;
            if (!head)
            {
                if (h < 0.34f) c = Color.Lerp(RolfWhite, c, Mathf.InverseLerp(0.24f, 0.34f, h));
                float cape = y - Curve(x, 168f, 116f, 200f, 114f, 236f, 108f) + cloud * 8f;
                if (Mathf.Abs(cape) < 5f) c = Color.Lerp(c, RolfSlate, Mathf.InverseLerp(5f, 3.4f, Mathf.Abs(cape)) * 0.85f);
                return c;
            }

            if (jaw || (x < 262f && h < 0.24f)) c = Color.Lerp(RolfWhite, RolfYellow, 0.2f + cloud);
            float mask = Mathf.Abs(y - Curve(x, 222f, 112f, 244f, 108f, 264f, 101f, 290f, 100f, 344f, 97f) + cloud * 5f);
            float wide = x < 274f ? 6f : Mathf.Lerp(3.4f, 1.6f, Mathf.InverseLerp(274f, 310f, x));
            if (!jaw && mask < wide) c = Color.Lerp(c, RolfSlate, Mathf.InverseLerp(wide, wide * 0.6f, mask) * 0.85f);
            float nose = Mathf.InverseLerp(288f, 338f, x + cloud * 22f);
            return Color.Lerp(c, C(96, 88, 74), nose * 0.85f);
        }

        private static void RolfFace(Color[,] p)
        {
            // Narine, puis les stries du long nez.
            Disc(p, 287f, 103f, 1.2f, RolfInk);
            for (int x = 292; x < 338; x++)
            {
                float mid = Mathf.Lerp(RolfMouth(x), RolfTop(x), 0.62f);
                if (x % 9 < 6) PixelArt.Set(p, x, Mathf.RoundToInt(mid), Shade(p[x, Mathf.RoundToInt(mid)], 1.24f));
                if (x % 7 < 4 && x < 326) PixelArt.Set(p, x, Mathf.RoundToInt(mid) - 2, Darker(p[x, Mathf.RoundToInt(mid) - 2], 0.78f));
            }

            Vector2 e = RolfEye;
            Disc(p, e.x, e.y, 7.4f, Darker(RolfSlate, 0.6f));
            Disc(p, e.x, e.y, 6.5f, Shade(RolfYellow, 1.14f));
            for (int i = 0; i < 4; i++)
            {
                float turn = 0.78f + i * Mathf.PI * 0.5f;
                Line(p, e + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * 5f, e + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * 6.4f, Darker(RolfOchre, 0.7f));
            }

            Disc(p, e.x, e.y, 4.9f, RolfInk);
            Disc(p, e.x, e.y, 4.1f, C(206, 168, 92));
            Disc(p, e.x, e.y - 1f, 3f, C(160, 116, 56));
            Still(p, "Oeil");
            Disc(p, e.x, e.y, 2.7f, C(10, 10, 14));
            Dot(p, e + new Vector2(-1f, 1f), Color.white);
            EyeMoves(p, e, 5f, 5f, Darker(RolfOchre, 0.86f));
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>L'armure d'os en relief, et du corps mou seulement l'ombre, les vertèbres et les rayons.</summary>
        private static Color[,] RolfosteusSlab()
        {
            Color[,] alive = Rolfosteus();
            Color[,] p = BlankSlab(RolfWidth + Margin * 2, RolfHeight + Margin * 2, 103);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < RolfWidth; x++)
            for (int y = 0; y < RolfHeight; y++)
            {
                if (alive[x, y].a < 0.5f || !OnSlab(p, x + Margin, y + Margin)) continue;
                float film = 0.3f + (Mathf.PerlinNoise(x * 0.13f + 9f, y * 0.13f) - 0.5f) * 0.4f;
                p[x + Margin, y + Margin] = Color.Lerp(p[x + Margin, y + Margin], C(88, 72, 58), film);
            }

            Color shadow = Darker(BoneColor, 0.6f);
            FinRods(p, RolfTail, N(80, 99), shift, shadow);
            FinRods(p, RolfDorsal, N(152, 114), shift, shadow);
            FinRods(p, RolfPelvic, N(136, 82), shift, shadow);
            FinRods(p, RolfAnal, N(95, 92), shift, shadow);
            FinRods(p, RolfFarPectoral, N(228, 78), shift, shadow);
            for (float x = 58f; x < 190f; x += 5f)
            {
                float top = RolfTop(x), low = RolfLow(x), mid = Mathf.Lerp(low, top, 0.58f);
                Vector2 at = new Vector2(x, mid) + shift;
                ThickBone(p, at + N(0, 2), at + new Vector2(-(top - mid) * 0.35f, 1f + (top - mid) * 0.5f), 0.5f, shadow);
                ThickBone(p, at - N(0, 2), at - new Vector2((mid - low) * 0.35f, 1f + (mid - low) * 0.5f), 0.5f, shadow);
                Pebble(p, at, Mathf.Lerp(1.2f, 2f, Mathf.InverseLerp(58f, 160f, x)), shadow);
            }

            for (int x = 160; x < 345; x++)
            {
                float top = RolfTop(x), low = x < 283 ? RolfLow(x) : RolfMouth(x);
                for (int y = Mathf.CeilToInt(low); y <= top; y++)
                {
                    float rear = x - RolfRear(y);
                    if (rear < 0f || !OnSlab(p, x + Margin, y + Margin)) continue;
                    float v = (y - low) / Mathf.Max(1f, top - low), grain = Mathf.PerlinNoise(x * 0.3f, y * 0.3f + 5f) - 0.5f;
                    float seam = Mathf.Min(RolfSeam(new Vector2(x, y)), Mathf.Abs(x - RolfNeck(y)));
                    float light = 0.8f + 0.3f * Mathf.Sin(v * Mathf.PI * 0.74f) + grain * 0.3f;
                    if (x > 248 && x < 283) seam = Mathf.Min(seam, Mathf.Abs(y - RolfMouth(x)) * 0.7f);
                    if (seam < 0.8f) light -= 0.36f; else if (seam < 2f) light += 0.12f;
                    if (rear < 1.4f || v < 0.06f || v > 0.95f) light -= 0.2f;
                    if (Hash(x, y, 739) < 0.06f) light -= 0.16f;
                    Color c = Shade(Color.Lerp(BoneColor, BoneLight, Mathf.Clamp01(v + grain)), light);
                    c.a = 1f;
                    p[x + Margin, y + Margin] = c;
                }
            }

            // L'orbite vide.
            Vector2 e = RolfEye + shift;
            Disc(p, e.x, e.y, 6.8f, Shade(BoneLight, 1.1f));
            Disc(p, e.x, e.y, 5.2f, C(0.30f, 0.23f, 0.17f));
            FinRods(p, RolfPectoral, N(206, 82), shift, shadow);
            p = Rock(p, blank, RolfWidth + RolfHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
