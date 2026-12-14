using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Livyatan, cachalot géant du Miocène : une tête énorme et carrée, une gueule aux dents longues comme un avant-bras en
    /// haut et en bas, un corps gris ardoise marbré et couvert de cicatrices, ventre clair, et une queue plate qui bat de haut en bas.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string LivyatanId = "livyatan-melvillei";
        private const int LivyWidth = 360;
        private const int LivyHeight = 168;
        private const int LivyChin = 334;

        private static readonly Color LivySlate = C(78, 91, 108);
        private static readonly Color LivyDark = C(40, 50, 64);
        private static readonly Color LivyLight = C(126, 141, 154);
        private static readonly Color LivyBelly = C(184, 190, 190);
        private static readonly Color LivyTooth = C(238, 226, 188);
        private static readonly Color LivyInk = C(18, 20, 26);
        private static readonly Vector2 LivyEye = new Vector2(246f, 86f);

        private static float LivyTop(float x) => Curve(x, 34f, 103f, 56f, 106f, 88f, 114f, 126f, 125f, 162f, 133f, 200f, 137f, 240f, 139f, 280f, 140f, 308f, 139f, 328f, 134f, 341f, 124f, 348f, 110f, 349f, 98f);
        private static float LivyLow(float x) => Curve(x, 34f, 95f, 56f, 89f, 88f, 77f, 126f, 60f, 162f, 47f, 198f, 39f, 230f, 38f, 252f, 42f, 276f, 49f, 304f, 57f, 326f, 65f, 335f, 71f);
        private static float LivyMouth(float x) => Curve(x, 256f, 74f, 264f, 77f, 284f, 79.5f, 310f, 81.5f, 334f, 84.5f, 344f, 89f, 350f, 96f);

        private static readonly Vector2[] LivyNearFluke = { N(52, 95), N(38, 84), N(22, 68), N(8, 57), N(3, 60), N(6, 74), N(14, 89), N(24, 100), N(38, 102) };
        private static readonly Vector2[] LivyFarFluke = { N(52, 102), N(38, 110), N(26, 122), N(14, 135), N(8, 134), N(10, 120), N(18, 106), N(30, 98) };
        private static readonly Vector2[] LivyDorsal = { N(166, 130), N(154, 138), N(140, 144), N(131, 143), N(129, 136), N(122, 120) };
        private static readonly Vector2[] LivyNearFlipper = { N(232, 70), N(230, 54), N(218, 36), N(200, 21), N(184, 15), N(177, 19), N(180, 33), N(189, 49), N(202, 66), N(216, 74) };
        private static readonly Vector2[] LivyFarFlipper = { N(264, 50), N(262, 34), N(252, 18), N(240, 11), N(234, 15), N(237, 30), N(244, 48) };

        private static Color[,] Livyatan()
        {
            var p = new Color[LivyWidth, LivyHeight];
            LivyFin(p, LivyFarFlipper, N(254, 52), 0.76f);
            Swing(p, "Nageoire", N(254, 50), 12f, 40f, 0.6f, 0.7f, 0.7f, 0.5f);
            LivyFin(p, LivyFarFluke, N(46, 99), 0.8f);
            Swing(p, "Queue", N(50, 99), 12f, 52f, 0.8f, 0.9f, 1.5f);
            LivyFin(p, LivyDorsal, N(146, 126), 0.96f);
            Still(p, "Bosse");

            LivyBody(p, true);
            for (int i = 0; i < 9; i++) LivyFang(p, 271f + i * 7.2f, 1f, 11f - Mathf.Abs(i - 5) * 0.5f, N(0, 0), LivyTooth);
            if (Cutting)
                BeastCutter.Active.Cut(p, new BeastPart { Name = "Mâchoire", Move = BeastMove.Jaw, Pivot = N(258, 68), Amount = -27f, Soft = 18f, Flex = 0.86f });

            LivyBody(p, false);
            for (int i = 0; i < 9; i++) LivyFang(p, 274.4f + i * 7.2f, -1f, 12f - Mathf.Abs(i - 5) * 0.6f, N(0, 0), LivyTooth);
            LivyScars(p);
            Still(p, "Corps");
            LivyFin(p, LivyNearFluke, N(46, 98), 1f);
            Swing(p, "Queue", N(50, 98), 12f, 56f, 0.8f, 0.9f, 1.4f);
            LivyFin(p, LivyNearFlipper, N(219, 70), 1.02f);
            Swing(p, "Nageoire", N(219, 64), 14f, 62f, 0.6f, 0.7f, 0f, 0.5f);
            LivyFace(p);
            Body(p, 238f, 15f, 2f, 2.2f, 3f, LivyInk, 0.6f);
            PixelArt.SelectiveOutline(p, LivyInk, 0.6f);
            return p;
        }

        // =====================================================================
        // Les nageoires
        // =====================================================================

        /// <summary>Une nageoire de baleine, lisse et épaisse, éraflée, le bord de fuite un peu plus clair.</summary>
        private static void LivyFin(Color[,] p, Vector2[] outline, Vector2 root, float dim)
        {
            var closed = new Vector2[outline.Length + 1];
            outline.CopyTo(closed, 0);
            closed[outline.Length] = outline[0];
            List<Vector2> shape = AquiSmooth(closed);
            float reach = 1f;
            foreach (Vector2 q in shape) reach = Mathf.Max(reach, Vector2.Distance(q, root));
            for (int x = 0; x < LivyWidth; x++)
            for (int y = 0; y < LivyHeight; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                var q = new Vector2(x, y);
                float edge = AquiNearest(shape, q, out _), t = Vector2.Distance(q, root) / reach;
                float grain = Mathf.PerlinNoise(x * 0.3f + 9f, y * 0.3f) - 0.5f, spot = Mathf.PerlinNoise(x * 0.13f + 30f, y * 0.13f + 5f);
                Color c = Color.Lerp(LivySlate, LivyDark, Mathf.Clamp01(0.3f + t * 0.35f));
                if (spot > 0.58f) c = Color.Lerp(c, LivyLight, Mathf.InverseLerp(0.58f, 0.8f, spot) * 0.6f);
                // Le bombé : clair au milieu, plus sombre vers les bords, et un liseré.
                float light = Mathf.Lerp(0.84f, 1.08f, Mathf.Clamp01(edge / 9f)) + grain * 0.18f;
                if (edge < 1.6f) light += 0.16f;
                if (Mathf.PerlinNoise(x * 0.06f + y * 0.34f, 3f) > 0.72f) light -= 0.08f;
                if (Hash(x, y, 771) < 0.05f) light -= 0.12f;
                c = Shade(c, light * dim);
                if (p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.04f, 0.34f, t)));
                c.a = 1f;
                p[x, y] = c;
            }
        }

        // =====================================================================
        // Le corps
        // =====================================================================

        private static bool LivyInJaw(float x, float y) => x > 256f && y < LivyMouth(x);

        private static void LivyBody(Color[,] p, bool jaw)
        {
            for (int x = 34; x < 350; x++)
            {
                float top = LivyTop(x), low = x < LivyChin ? LivyLow(x) : LivyMouth(x);
                for (int y = Mathf.CeilToInt(low); y <= top; y++)
                {
                    if (LivyInJaw(x, y) != jaw) continue;
                    float under = LivyLow(Mathf.Min(x, LivyChin)), v = (y - under) / Mathf.Max(1f, top - under);
                    // Le menton et le front s'arrondissent.
                    if (jaw && x > 324f && (x - 324f) * (x - 324f) / 100f + Mathf.Pow((y - 75f) / 10.5f, 2f) > 1f) continue;
                    Color c = LivySkin(x, y, v, jaw);
                    c.a = 1f;
                    p[x, y] = c;
                }
            }
        }

        private static Color LivySkin(float x, float y, float v, bool jaw)
        {
            float cloud = Mathf.PerlinNoise(x * 0.045f + 5f, y * 0.07f + 20f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.31f, y * 0.31f + 28f) - 0.5f;
            float h = v + cloud * 0.34f + grain * 0.12f;

            // Dos ardoise, flancs marbrés, ventre clair ; la gorge et la mâchoire sont pâles.
            float belly = x > 200f ? Mathf.Lerp(0.2f, 0.3f, Mathf.InverseLerp(200f, 250f, x)) : Mathf.Lerp(0.12f, 0.2f, Mathf.InverseLerp(60f, 200f, x));
            Color c = h > belly + 0.16f ? Color.Lerp(LivySlate, LivyDark, Mathf.InverseLerp(0.45f, 0.95f, h) * 0.62f) : Color.Lerp(LivyBelly, LivySlate, Mathf.InverseLerp(belly - 0.1f, belly + 0.16f, h));
            if (jaw)
            {
                float lip = LivyMouth(x) - y;
                c = Color.Lerp(LivyBelly, LivySlate, Mathf.Clamp01(Mathf.InverseLerp(14f, 3f, lip + cloud * 12f)) * 0.75f);
            }

            float spot = Mathf.PerlinNoise(x * 0.12f + 70f, y * 0.16f + 2f);
            if (spot > 0.58f) c = Color.Lerp(c, LivyLight, Mathf.InverseLerp(0.58f, 0.82f, spot) * 0.5f);
            else if (spot < 0.32f && h > belly) c = Color.Lerp(c, LivyDark, Mathf.InverseLerp(0.32f, 0.18f, spot) * 0.6f);

            // Grande masse ronde : lumière d'en haut, reflet mouillé sur le dos, dessous dans l'ombre.
            float light = 0.84f + 0.28f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.68f) + grain * 0.14f;
            light += 0.2f * Mathf.InverseLerp(0.16f, 0.02f, Mathf.Abs(v - 0.88f)) * Mathf.InverseLerp(0.36f, 0.62f, Mathf.PerlinNoise(x * 0.05f, y * 0.16f + 6f));
            if (!jaw && v < 0.07f && x < 256f) light -= 0.14f;
            if (jaw && y - LivyLow(x) < 2.4f) light -= 0.12f;
            if (x > 336f) light -= (x - 336f) * 0.012f;

            // Peau fripée en long derrière la tête, sillons sous la gorge.
            if (x < 236f && v > 0.24f && v < 0.78f)
            {
                float fold = Mathf.PerlinNoise(x * 0.035f + 11f, y * 0.42f);
                if (fold > 0.62f) light -= 0.11f; else if (fold < 0.34f) light += 0.06f;
            }

            if (x > 224f && x < 300f && y < LivyLow(x) + 15f)
            {
                float groove = Mathf.Repeat((y - LivyLow(x)) / 4.6f + grain * 0.2f, 1f);
                if (groove < 0.2f && y > LivyLow(x) + 2f) light -= 0.16f;
            }

            if (!jaw && x > 256f)
            {
                // La lèvre du haut : un bourrelet clair au-dessus des dents.
                float lip = y - LivyMouth(x);
                if (lip < 1.2f) light -= 0.3f; else if (lip < 3.6f) light += 0.14f;
            }

            float skin = Hash((int)x, (int)y, 773);
            if (skin > 0.95f) light += 0.1f; else if (skin < 0.06f) light -= 0.12f;
            return Shade(c, light);
        }

        /// <summary>De longues griffures pâles, par deux ou trois, et quelques marques rondes de ventouses sur le front.</summary>
        private static void LivyScars(Color[,] p)
        {
            void Scratch(float x, float y, float dx, float dy, float bow)
            {
                int steps = Mathf.CeilToInt(Mathf.Sqrt(dx * dx + dy * dy) * 1.3f);
                for (int i = 0; i <= steps; i++)
                {
                    float k = i / (float)steps;
                    int px = Mathf.RoundToInt(x + dx * k), py = Mathf.RoundToInt(y + dy * k + bow * Mathf.Sin(k * Mathf.PI));
                    if (p[px, py].a < 0.5f || (i % 7 == 5)) continue;
                    p[px, py] = Color.Lerp(p[px, py], C(204, 208, 204), k < 0.1f || k > 0.9f ? 0.3f : 0.62f);
                    if (py > 0 && p[px, py - 1].a > 0.5f) p[px, py - 1] = Color.Lerp(p[px, py - 1], LivyDark, 0.34f);
                }
            }

            Scratch(290f, 126f, 34f, -20f, 3f);
            Scratch(296f, 129f, 32f, -19f, 3f);
            Scratch(303f, 130f, 26f, -16f, 2f);
            Scratch(268f, 116f, 28f, 10f, -3f);
            Scratch(270f, 110f, 22f, 8f, -3f);
            Scratch(304f, 94f, 24f, 8f, 2f);
            Scratch(178f, 118f, 34f, -12f, 4f);
            Scratch(182f, 112f, 26f, -10f, 4f);
            Scratch(104f, 108f, 26f, -2f, 3f);
            Scratch(150f, 76f, 24f, 9f, -2f);
            foreach (Vector2 at in new[] { N(319, 106), N(330, 111), N(284, 101) })
            for (int i = 0; i < 26; i++)
            {
                Vector2 q = at + new Vector2(Mathf.Cos(i * 0.25f), Mathf.Sin(i * 0.25f)) * 3.4f;
                if (i % 9 < 7) Dot(p, q, Color.Lerp(LivySlate, LivyLight, 0.85f));
            }
        }

        /// <summary>Une dent énorme, conique, plantée dans la gencive ; <paramref name="way"/> : 1 vers le haut (mâchoire), -1 vers le bas.</summary>
        private static void LivyFang(Color[,] p, float x, float way, float length, Vector2 shift, Color ivory)
        {
            Vector2 root = new Vector2(x, LivyMouth(x) - way * 1.6f) + shift;
            for (float k = 0f; k <= length; k += 0.4f)
            {
                float t = k / length, half = Mathf.Lerp(2.5f, 0.2f, Mathf.Pow(t, 1.5f));
                // Pointe recourbée vers la gorge.
                Vector2 at = root + new Vector2(-2.4f * t * t, way * k);
                for (float s = -half; s <= half; s += 0.5f)
                {
                    float light = 0.84f + 0.2f * s / 2.5f + (t < 0.18f ? -0.16f : 0.1f * t);
                    Dot(p, at + new Vector2(s, 0f), Shade(Color.Lerp(C(196, 166, 112), ivory, Mathf.InverseLerp(0f, 0.4f, t)), light));
                }
            }
        }

        private static void LivyFace(Color[,] p)
        {
            // L'évent, à l'avant du front.
            for (int x = 322; x <= 330; x++)
            {
                int y = Mathf.RoundToInt(LivyTop(x)) - 2;
                Dot(p, N(x, y), LivyInk);
                Dot(p, N(x, y - 1), Shade(LivyLight, 1.1f));
            }

            // Plis autour de l'oeil, petit pour une telle tête.
            Vector2 e = LivyEye;
            for (int ring = 0; ring < 3; ring++)
            for (float a = 0f; a < Mathf.PI * 2f; a += 0.06f)
            {
                float rx = 8f + ring * 2.8f, ry = 5.6f + ring * 2.2f;
                if (ring > 0 && Mathf.Sin(a * 2f + ring) > 0.5f) continue;
                int x = Mathf.RoundToInt(e.x + Mathf.Cos(a) * rx), y = Mathf.RoundToInt(e.y + Mathf.Sin(a) * ry);
                p[x, y] = Darker(p[x, y], ring == 0 ? 0.66f : 0.82f);
            }

            Disc(p, e.x, e.y, 4.8f, Shade(LivyLight, 1.04f));
            Disc(p, e.x, e.y, 4f, LivyInk);
            Disc(p, e.x, e.y, 3.1f, C(150, 108, 62));
            Still(p, "Oeil");
            Disc(p, e.x, e.y, 1.9f, C(10, 10, 12));
            Dot(p, e + N(-1, 1), Color.white);
            EyeMoves(p, e, 4.4f, 4.2f, LivySlate);
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        private static float LivySkullTop(float x) => Curve(x, 226f, 92f, 234f, 112f, 246f, 121f, 258f, 117f, 272f, 104f, 292f, 97f, 320f, 95f, 344f, 93f);

        /// <summary>Le crâne immense au front creusé et ses dents, la colonne, la cage thoracique, les os des nageoires.</summary>
        private static Color[,] LivyatanSlab()
        {
            Color[,] alive = Livyatan();
            Color[,] p = BlankSlab(LivyWidth + Margin * 2, LivyHeight + Margin * 2, 127);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < LivyWidth; x++)
            for (int y = 0; y < LivyHeight; y++)
            {
                if (alive[x, y].a < 0.5f || !OnSlab(p, x + Margin, y + Margin)) continue;
                float film = 0.24f + (Mathf.PerlinNoise(x * 0.12f + 4f, y * 0.12f) - 0.5f) * 0.36f;
                p[x + Margin, y + Margin] = Color.Lerp(p[x + Margin, y + Margin], C(88, 74, 62), film);
            }

            Color shadow = Darker(BoneColor, 0.6f);
            FinRods(p, LivyFarFlipper, N(254, 54), shift, shadow);

            // Vertèbres et leurs pointes, puis les grandes côtes courbes.
            for (float x = 40f; x < 232f; x += Mathf.Lerp(6f, 9f, Mathf.InverseLerp(40f, 200f, x)))
            {
                float top = LivyTop(x), low = LivyLow(x), mid = Mathf.Lerp(low, top, 0.62f), size = Mathf.Lerp(1.8f, 4f, Mathf.InverseLerp(40f, 190f, x));
                Vector2 at = new Vector2(x, mid) + shift;
                ThickBone(p, at + N(0, 2), at + new Vector2(-3f, 2f + (top - mid) * 0.6f), 0.9f, shadow);
                if (x < 130f) ThickBone(p, at - N(0, 2), at - new Vector2(3f, 2f + (mid - low) * 0.4f), 0.7f, shadow);
                if (x > 136f && x < 226f)
                {
                    Vector2 last = at - N(0, 3);
                    for (float k = 0.1f; k <= 1f; k += 0.1f)
                    {
                        Vector2 next = at + new Vector2(-9f * Mathf.Sin(k * Mathf.PI * 0.8f) - 4f * k, -3f - (mid - low - 8f) * k);
                        ThickBone(p, last, next, 0.8f, shadow);
                        last = next;
                    }
                }

                Pebble(p, at, size, shadow);
            }

            // Crâne et mâchoire.
            for (int x = 226; x < 345; x++)
            for (int y = 40; y < 124; y++)
            {
                float mouth = x > 256 ? LivyMouth(x) : 74f, top = LivySkullTop(x);
                bool upper = y > mouth && y < top && !(x < 240 && y < 84f - (x - 226f)), lower = x > 248 && x < 333 && y < mouth - 1f && y > mouth - Curve(x, 248f, 5f, 258f, 15f, 280f, 12f, 310f, 9f, 333f, 5f);
                if ((!upper && !lower) || !OnSlab(p, x + Margin, y + Margin)) continue;
                float v = upper ? (y - mouth) / Mathf.Max(1f, top - mouth) : (y - mouth + 15f) / 15f, grain = Mathf.PerlinNoise(x * 0.28f, y * 0.28f + 5f) - 0.5f;
                float light = 0.8f + 0.26f * v + grain * 0.32f;
                if (upper && (top - y < 1.6f || Mathf.Abs(y - Curve(x, 240f, 92f, 270f, 90f, 345f, 91f)) < 0.7f)) light -= 0.24f;
                if (Hash(x, y, 777) < 0.06f) light -= 0.16f;
                Color c = Shade(Color.Lerp(BoneColor, BoneLight, Mathf.Clamp01(0.3f + v * 0.5f + grain)), light);
                c.a = 1f;
                p[x + Margin, y + Margin] = c;
            }

            Color enamel = Shade(BoneLight, 1.14f);
            for (int i = 0; i < 9; i++)
            {
                LivyFang(p, 271f + i * 7.2f, 1f, 7.4f, shift, enamel);
                LivyFang(p, 274.4f + i * 7.2f, -1f, 9f, shift, enamel);
            }

            Disc(p, LivyEye.x + Margin, LivyEye.y + 6f + Margin, 5.4f, Shade(BoneLight, 1.05f));
            Disc(p, LivyEye.x + Margin, LivyEye.y + 6f + Margin, 4f, C(0.30f, 0.23f, 0.17f));
            FinRods(p, LivyNearFlipper, N(219, 68), shift, shadow);
            p = Rock(p, blank, LivyWidth + LivyHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
