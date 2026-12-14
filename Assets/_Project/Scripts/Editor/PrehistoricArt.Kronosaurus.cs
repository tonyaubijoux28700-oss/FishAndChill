using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Kronosaurus, pliosaure géant du Crétacé du Queensland : tête énorme aux crocs inégaux, corps en tonneau, quatre
    /// grandes rames et une courte queue relevée. Dos vert sombre finement rayé de clair, ventre blanc éclaboussé de taches.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string KronosaurusId = "kronosaurus-queenslandicus";
        private const int KronoWidth = 352;
        private const int KronoHeight = 160;
        private const float KronoTilt = -5f;
        private const float KronoScale = 1.2f;
        private const float KronoGape = -31f;
        private static readonly Vector2 KronoJaw = new Vector2(267f, 64f);

        private static readonly Vector3[] KronoLine =
        {
            new Vector3(12f, 143f, 1.2f), new Vector3(30f, 136f, 3.2f), new Vector3(50f, 124f, 6f), new Vector3(70f, 111f, 9.5f),
            new Vector3(92f, 100f, 15f), new Vector3(116f, 92f, 21f), new Vector3(142f, 87f, 25.5f), new Vector3(168f, 84f, 27f),
            new Vector3(194f, 81f, 26f), new Vector3(216f, 78f, 24.5f), new Vector3(234f, 74.5f, 22.5f), new Vector3(246f, 72f, 21.5f),
        };

        private static readonly Vector2[] KronoNearFront = { N(229, 74), N(225, 55), N(213, 37), N(196, 21), N(177, 10), N(170, 9), N(172, 16), N(184, 32), N(195, 50), N(203, 72) };
        private static readonly Vector2[] KronoFarFront = { N(236, 62), N(245, 47), N(249, 31), N(246, 16), N(240, 12), N(235, 20), N(229, 35), N(219, 52) };
        private static readonly Vector2[] KronoNearBack = { N(134, 84), N(131, 66), N(119, 49), N(103, 35), N(87, 26), N(80, 26), N(83, 34), N(93, 48), N(102, 64), N(108, 84) };
        private static readonly Vector2[] KronoFarBack = { N(146, 68), N(156, 53), N(160, 38), N(157, 26), N(151, 23), N(145, 31), N(138, 44), N(126, 60) };
        private static readonly Vector2[] KronoTailFin = { N(46, 130), N(38, 139), N(27, 148), N(18, 153), N(14, 150), N(17, 144), N(24, 138), N(34, 131) };

        private static Vector2 KronoHead(float u, float v, float turn = 0f)
        {
            float a = (KronoTilt + turn) * Mathf.Deg2Rad;
            u *= KronoScale;
            v *= KronoScale;
            return KronoJaw + new Vector2(u * Mathf.Cos(a) - v * Mathf.Sin(a), u * Mathf.Sin(a) + v * Mathf.Cos(a));
        }

        private static Vector2 KronoLocal(float x, float y, float turn = 0f)
        {
            float a = (KronoTilt + turn) * Mathf.Deg2Rad;
            Vector2 d = (new Vector2(x, y) - KronoJaw) / KronoScale;
            return new Vector2(d.x * Mathf.Cos(a) + d.y * Mathf.Sin(a), -d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
        }

        // Profils : crâne de crocodile, bosse du sourcil, museau épais et arrondi ; mâchoire du bas massive au menton carré.
        private static float KronoSkullTop(float u) => Curve(u, -18f, 21f, -8f, 20.6f, 2f, 20f, 8f, 18.8f, 14f, 15.6f, 22f, 13f, 34f, 10.8f, 48f, 9.4f, 57f, 8.8f, 62f, 7f, 65f, 3.5f);
        private static float KronoSkullLow(float u) => Curve(u, -18f, -2f, 0f, 0f, 12f, 0.6f, 24f, 0f, 36f, 0.9f, 50f, -0.3f, 60f, -0.4f, 65f, 1f);
        private static float KronoJawTop(float u) => Curve(u, -14f, 6f, 0f, 0.8f, 14f, 1.2f, 30f, 0f, 46f, 0.6f, 60f, 0.4f);
        private static float KronoJawLow(float u) => Curve(u, -14f, -19f, -5f, -17.5f, 8f, -12.5f, 22f, -9.4f, 38f, -7.6f, 50f, -7.8f, 57f, -6f, 60f, -2.5f);

        private static Color[,] Kronosaurus()
        {
            var p = new Color[KronoWidth, KronoHeight];
            List<SpinePoint> spine = Spine(KronoLine);
            Color back = C(34, 58, 54), side = C(66, 98, 86), belly = C(222, 222, 202), stripe = C(158, 188, 168), ink = C(18, 32, 32);

            TaniPaddle(p, KronoFarFront, N(236, 64), C(40, 60, 56), 3);
            Swing(p, "Rame", N(236, 66), 20f, 56f, 0.4f, 0.7f, 0.5f);
            TaniPaddle(p, KronoFarBack, N(138, 68), C(40, 60, 56), 4);
            Swing(p, "Rame", N(140, 72), 18f, 50f, 0.4f, 0.7f, 2.6f);
            TaniPaddle(p, KronoTailFin, N(46, 126), C(48, 76, 68), 5);
            Still(p, "Queue");

            for (int x = 0; x < KronoWidth; x++)
            for (int y = 0; y < KronoHeight; y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                float s = at.Length / spine[spine.Count - 1].Length;
                float cloud = (Mathf.PerlinNoise(x * 0.07f + 4f, y * 0.07f) - 0.5f) * 0.4f + (Mathf.PerlinNoise(x * 0.24f, y * 0.24f + 5f) - 0.5f) * 0.22f;
                // Limite nette et déchiquetée entre le vert et le blanc, plus basse sur la queue.
                float border = Mathf.Lerp(-0.85f, -0.3f, Mathf.InverseLerp(0.1f, 0.4f, s)) + cloud * 0.9f;
                bool white = v < border;
                Color c = white ? Color.Lerp(belly, C(196, 206, 190), Mathf.Clamp01(cloud + 0.3f))
                    : Color.Lerp(side, back, Mathf.Clamp01(Mathf.InverseLerp(-0.3f, 0.65f, v + cloud)));

                // Fines rayures claires qui tombent du dos, une sur deux plus courte, parfois brisées.
                float lane = at.Length + (1f - v) * 3.5f + (Mathf.PerlinNoise(x * 0.05f, y * 0.05f + 20f) - 0.5f) * 8f;
                int index = Mathf.FloorToInt(lane / 9.5f);
                float reach = Mathf.Lerp(0.35f, -0.3f, Hash(index, 3, 9));
                if (!white && v > reach && v < 0.93f && Mathf.Repeat(lane, 9.5f) < 1.25f)
                    c = Color.Lerp(c, stripe, 0.75f);

                // Éclaboussures sombres sur le blanc, serrées près de la limite.
                float blot = Mathf.PerlinNoise(x * 0.4f + 60f, y * 0.4f + 13f);
                if (white && blot > Mathf.Lerp(0.5f, 0.72f, Mathf.InverseLerp(0f, 0.45f, border - v))) c = Color.Lerp(side, back, 0.4f);
                if (!white && blot > 0.74f) c = Darker(c, 0.75f);

                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                float light = 0.64f + 0.52f * Mathf.Clamp01(up.x * -0.3f + up.y * 0.6f + round * 0.7f);
                if (v > 0.5f && v < 0.7f) light += 0.12f;
                c = Shade(c, light);
                if (v < -0.5f) c = Color.Lerp(c, C(132, 134, 120), Mathf.InverseLerp(-0.5f, -1f, v) * 0.8f);

                // Peau grenue, et deux plis derrière la tête.
                float grain = Hash(x / 2 + y / 2 % 2, y / 2, 77);
                if (grain > 0.8f) c = Darker(c, white ? 0.96f : 0.88f);
                else if (grain < 0.12f) c = Shade(c, 1.1f);
                float fold = Mathf.Repeat(at.Length * 0.16f + v * v * 0.45f, 1f), neck = Mathf.InverseLerp(0.88f, 0.94f, s) * Mathf.InverseLerp(0.8f, 0.4f, Mathf.Abs(v));
                if (fold < 0.16f) c = Color.Lerp(c, Darker(c, 0.65f), neck);
                if (v > 0.94f) c = Color.Lerp(c, ink, 0.4f);
                c.a = 1f;
                p[x, y] = c;
            }

            // Petites bosses de cuir au milieu du dos.
            for (int i = 24; i < spine.Count - 10; i += 7)
            {
                Vector2 up = new Vector2(-spine[i].Along.y, spine[i].Along.x), foot = spine[i].At + up * spine[i].Half;
                Dot(p, foot + up * 0.8f, back);
                Dot(p, foot + up * 0.8f - spine[i].Along, ink);
            }

            Still(p, "Corps");
            KronoHeadArt(p, back, side, belly, stripe, ink);
            Still(p, "Museau");
            TaniPaddle(p, KronoNearBack, N(121, 88), C(58, 90, 80), 6);
            Swing(p, "Rame", N(121, 82), 20f, 72f, 0.4f, 0.7f, 2.1f);
            TaniPaddle(p, KronoNearFront, N(216, 78), C(58, 90, 80), 7);
            Swing(p, "Rame", N(216, 74), 21f, 82f, 0.4f, 0.7f, 0f);
            Body(p, 200f, 9f, 2.5f, 2.6f, 0f, C(10, 20, 22), 0.62f);
            PixelArt.SelectiveOutline(p, C(10, 20, 22), 0.62f);
            return p;
        }

        private static void KronoHeadArt(Color[,] p, Color back, Color side, Color belly, Color stripe, Color ink)
        {
            Color throat = C(40, 14, 22), flesh = C(178, 84, 86), gum = C(116, 58, 62);
            for (int x = 230; x < KronoWidth; x++)
            for (int y = 0; y < KronoHeight; y++)
            {
                Vector2 q = KronoLocal(x, y), j = KronoLocal(x, y, KronoGape);
                bool skull = q.x >= -18f && q.x <= 65f && q.y <= KronoSkullTop(q.x) && q.y >= KronoSkullLow(q.x);
                bool jaw = !skull && j.x >= -14f && j.x <= 60f && j.y <= KronoJawTop(j.x) && j.y >= KronoJawLow(j.x);
                if (!skull && !jaw)
                {
                    // Le fond de la gueule, et la joue tendue entre les mâchoires.
                    if (q.x > -5f && q.x < 18f - Mathf.Abs(q.y + q.x * 0.22f) * 0.4f && q.y < 1.5f && j.y > -1f) p[x, y] = Color.Lerp(throat, flesh, Mathf.InverseLerp(9f, 20f, q.x) * 0.45f);
                    continue;
                }

                float u = skull ? q.x : j.x, w = skull ? q.y : j.y;
                float top = skull ? KronoSkullTop(u) : KronoJawTop(u), low = skull ? KronoSkullLow(u) : KronoJawLow(u);
                float t = Mathf.InverseLerp(low, top, w), grain = Mathf.PerlinNoise(x * 0.19f, y * 0.19f) - 0.5f;
                float blot = Mathf.PerlinNoise(x * 0.36f + 12f, y * 0.36f + 40f);
                Color c;
                if (skull)
                {
                    c = Color.Lerp(side, back, Mathf.Clamp01(t * 1.5f - 0.2f + grain * 0.8f));
                    // Lèvre pâle mouchetée, trait clair du sourcil au museau.
                    if (t < 0.3f + grain * 0.2f && u > 2f) c = Color.Lerp(c, belly, blot > 0.56f ? 0.1f : 0.6f);
                    if (u > 16f && u < 52f && Mathf.Abs(t - 0.72f - grain * 0.12f) < 0.05f) c = Color.Lerp(c, stripe, 0.6f);
                    if (u > 1f && w - low < 1.3f) c = gum;
                }
                else
                {
                    c = Color.Lerp(belly, C(188, 198, 180), Mathf.Clamp01(0.4f + grain));
                    if (t > 0.62f + grain * 0.5f) c = Color.Lerp(c, side, 0.75f);
                    if (blot > 0.6f && t > 0.15f) c = Color.Lerp(c, side, 0.8f);
                    float inner = top - w;
                    if (u > 2f && inner < 3f && u < 56f) c = Color.Lerp(flesh, throat, Mathf.InverseLerp(20f, 4f, u) + (inner > 1.6f ? 0.3f : 0f));
                    if (t < 0.18f) c = Color.Lerp(c, C(122, 124, 110), 0.5f);
                }

                float round = t * 2f - 1f;
                c = Shade(c, 0.72f + 0.46f * Mathf.Clamp01(round * 0.5f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f));
                if (Hash(x / 2, y / 2, 78) > 0.82f) c = Darker(c, 0.88f);
                if (u < -2f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(skull ? -18f : -14f, -2f, u)));
                c.a = 1f;
                p[x, y] = c;
            }

            Mouth(p, () => KronoTeeth(p, 1f, C(240, 232, 204), 0f), (x, y) =>
            {
                Vector2 q = KronoLocal(x, y), j = KronoLocal(x, y, KronoGape);
                bool skull = q.x >= -18f && q.x <= 65f && q.y <= KronoSkullTop(q.x) && q.y >= KronoSkullLow(q.x);
                return !skull && j.x >= -14f && j.x <= 60f && j.y <= KronoJawTop(j.x) && j.y >= KronoJawLow(j.x);
            }, KronoJaw, KronoGape);

            // Trois cicatrices de combat sur le museau.
            for (int i = 0; i < 3; i++) Line(p, KronoHead(29f + i * 3.4f, 9.6f - i * 0.3f), KronoHead(26.5f + i * 3.4f, 5.4f), Color.Lerp(stripe, side, 0.2f));

            // Petit œil jaune, enfoncé sous un sourcil lourd ; narine juste devant.
            Vector2 eye = KronoHead(8f, 12.6f);
            Disc(p, eye.x, eye.y, 4.3f, Color.Lerp(back, ink, 0.6f));
            Disc(p, eye.x, eye.y, 2.5f, C(206, 178, 52));
            Disc(p, eye.x - 0.5f, eye.y - 0.8f, 1.2f, C(240, 222, 112));
            Still(p, "Oeil");
            for (float o = -2f; o <= 2f; o += 0.5f) Dot(p, eye + new Vector2(0.4f, o), C(10, 12, 10));
            Dot(p, eye + new Vector2(-1.2f, 1f), Color.white);
            EyeMoves(p, eye, 3.4f, 3.4f, C(44, 70, 64));
            for (float u = 1.5f; u <= 14.5f; u += 0.4f)
            {
                float arch = 17f - Mathf.Pow((u - 5f) / 9f, 2f) * 3.2f;
                Dot(p, KronoHead(u, arch), stripe);
                Dot(p, KronoHead(u, arch - 1f), side);
                Dot(p, KronoHead(u, arch - 2f), ink);
            }

            for (float u = 19f; u <= 22f; u += 0.4f) Dot(p, KronoHead(u, 10.2f), ink);
        }

        /// <summary>Les crocs coniques, inégaux, qui s'entrecroisent ; les plus grands au tiers avant des deux mâchoires.</summary>
        private static void KronoTeeth(Color[,] p, float scale, Color color, float slide)
        {
            float[] upper = { 3.4f, 4.4f, 5.4f, 6.6f, 5.2f, 4.4f, 5.6f, 7.6f, 8.2f, 6f, 7f, 5f };
            float[] lower = { 3.4f, 4.6f, 5f, 4.2f, 5.4f, 5f, 6.4f, 7.8f, 6.8f, 5.4f };
            for (int i = 0; i < upper.Length; i++)
            {
                float u = 10f + i * 4.6f + slide;
                if (u < 64f) KronoTooth(p, u, KronoSkullLow(u) + 0.6f, -1f, upper[i] * scale, 0f, color);
            }

            for (int i = 0; i < lower.Length; i++)
            {
                float u = 12f + i * 4.8f + slide;
                if (u < 59f) KronoTooth(p, u, KronoJawTop(u) - 0.6f, 1f, lower[i] * scale, KronoGape, color);
            }
        }

        private static void KronoTooth(Color[,] p, float u, float root, float way, float size, float turn, Color color)
        {
            if (NotThisJaw(way)) return;
            for (float s = 0f; s <= size; s += 0.3f)
            {
                float half = Mathf.Lerp(1.5f, 0.2f, s / size), bend = s * s / size * 0.3f;
                for (float o = -half; o <= half; o += 0.35f)
                {
                    Color c = o < -half * 0.2f ? Darker(color, 0.76f) : color;
                    if (s < 1.2f) c = Color.Lerp(c, C(150, 118, 84), 0.45f);
                    Dot(p, KronoHead(u + o - bend, root + way * s, turn), c);
                }
            }
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        private static Color[,] KronosaurusSlab()
        {
            Color[,] alive = Kronosaurus();
            Color[,] p = BlankSlab(KronoWidth + Margin * 2, KronoHeight + Margin * 2, 29);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < KronoWidth; x++)
            for (int y = 0; y < KronoHeight; y++)
                if (alive[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = Darker(p[x + Margin, y + Margin], 0.84f);

            Color shadow = Darker(BoneColor, 0.62f);
            foreach (var paddle in new[] { (KronoFarFront, N(234, 62)), (KronoFarBack, N(139, 68)) })
                GreatPaddle(p, paddle.Item1, paddle.Item2, shift, shadow);
            SpineBones(p, Spine(KronoLine), shift, 0.42f, 0.9f, false);
            foreach (var paddle in new[] { (KronoNearBack, N(120, 78)), (KronoNearFront, N(215, 68)) })
                GreatPaddle(p, paddle.Item1, paddle.Item2, shift, shadow);
            KronoSkullBones(p, shadow);
            p = Rock(p, blank, KronoWidth + KronoHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        /// <summary>Une grande rame de pliosaure : un os du bras en massue, puis cinq longs doigts d'osselets en sablier.</summary>
        private static void GreatPaddle(Color[,] p, Vector2[] outline, Vector2 root, Vector2 shift, Color shadow)
        {
            var shape = CreatureShapes.Poly(Smooth(outline));
            Vector2 tip = root;
            foreach (Vector2 q in outline) if (Vector2.Distance(q, root) > Vector2.Distance(tip, root)) tip = q;
            Vector2 way = (tip - root).normalized, across = new Vector2(-way.y, way.x);
            float length = Vector2.Distance(tip, root), arm = length * 0.3f;
            for (float s = 0f; s <= arm; s += 0.5f)
            {
                float half = 1.7f + Mathf.Abs(s / arm - 0.35f) * 3.4f;
                ThickBone(p, root + shift + way * s - across * half, root + shift + way * s + across * half, 0.4f, shadow);
            }

            for (int side = -1; side <= 1; side++) Pebble(p, root + shift + way * (arm + 3.4f) + across * side * 3.6f, 1.9f, shadow);
            for (int finger = -2; finger <= 2; finger++)
            for (float s = arm + 7f; s < length * (0.97f - Mathf.Abs(finger) * 0.05f); s += 4.8f)
            {
                float k = Mathf.InverseLerp(arm, length, s);
                Vector2 a = root + way * s + across * finger * Mathf.Lerp(2.9f, 1.5f, k), b = a + way * 3f;
                if (!shape(b.x, b.y)) continue;
                ThickBone(p, a + shift, b + shift, 0.5f, shadow);
                Dot(p, a + shift + across * 0.9f, BoneLight);
                Dot(p, b + shift + across * 0.9f, BoneColor);
            }
        }

        private static void KronoSkullBones(Color[,] p, Color shadow)
        {
            for (int x = 230; x < KronoWidth; x++)
            for (int y = 0; y < KronoHeight; y++)
            {
                Vector2 q = KronoLocal(x, y), j = KronoLocal(x, y, KronoGape);
                bool skull = q.x >= -15f + (q.y - 10f) * (q.y - 10f) * 0.05f && q.x <= 64f && q.y <= KronoSkullTop(q.x) - 1.5f && q.y >= KronoSkullLow(q.x) + 0.5f;
                bool jaw = !skull && j.x >= -6f && j.x <= 59f && j.y <= KronoJawTop(j.x) && j.y >= KronoJawLow(j.x) * 0.72f;
                int px = x + Margin, py = y + Margin;
                if ((!skull && !jaw) || !OnSlab(p, px, py)) continue;
                float t = skull ? Mathf.InverseLerp(KronoSkullLow(q.x), KronoSkullTop(q.x), q.y) : Mathf.InverseLerp(KronoJawLow(j.x) * 0.72f, KronoJawTop(j.x), j.y);
                Color c = Color.Lerp(BoneColor, Shade(BoneLight, 1.18f), Mathf.Clamp01(t * 1.2f + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.7f));
                if (t < 0.16f) c = Darker(c, 0.78f);
                if (Hash(x, y, 51) > 0.95f) c = Darker(c, 0.82f);
                bool suture = skull ? Mathf.Abs(q.x - 20f - (q.y - 6f) * 0.8f) < 0.5f || (q.x > 21f && q.x < 58f && Mathf.Abs(q.y - KronoSkullTop(q.x) * 0.5f) < 0.45f)
                    : Mathf.Abs(j.x - 16f + j.y * 0.8f) < 0.5f || (j.x > 17f && j.x < 48f && Mathf.Abs(j.y - KronoJawLow(j.x) * 0.36f) < 0.4f);
                if (suture) c = shadow;
                // Les fenêtres : grande tempe ovale, orbite, narine.
                if (skull && (Oval(q, -5f, 11f, 7f, 5f) || Oval(q, 8.5f, 11.4f, 4.6f, 4f) || Oval(q, 21f, 9f, 2.2f, 1.1f)))
                    c = Oval(q, -5f, 11f, 5.4f, 3.5f) || Oval(q, 8.5f, 11.4f, 3.2f, 2.7f) ? C(0.30f, 0.23f, 0.17f) : C(0.40f, 0.30f, 0.21f);
                c.a = 1f;
                p[px, py] = c;
            }

            var teeth = new Color[KronoWidth, KronoHeight];
            KronoTeeth(teeth, 1f, C(0.38f, 0.26f, 0.18f), 0f);
            for (int x = 0; x < KronoWidth; x++)
            for (int y = 0; y < KronoHeight; y++)
                if (teeth[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = teeth[x, y];
        }
    }
}
