using System.Linq;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Dunkleosteus, placoderme géant du Dévonien : tête et poitrail sous une cuirasse de plaques d'os, lames tranchantes à
    /// la place des dents, petit oeil cerclé d'os, et derrière un long corps de cuir qui s'effile. Cuirasse gris pierre, en grandes plaques craquelées.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string DunkleosteusId = "dunkleosteus-terrelli";
        private const int DunkWidth = 336;
        private const int DunkHeight = 176;
        private const float DunkGape = -33f;
        private static readonly Vector2 DunkHinge = new Vector2(263f, 66f);
        private static readonly Vector2 DunkEye = new Vector2(298f, 102f);

        private static float DunkTop(float x) => Curve(x, 4f, 121f, 20f, 117f, 40f, 110f, 60f, 104.5f, 84f, 103f, 110f, 107f, 140f, 115f, 170f, 123f, 200f, 129f, 226f, 132f, 270f, 130f);
        private static float DunkLow(float x) => Curve(x, 4f, 119f, 20f, 110f, 40f, 99f, 60f, 89f, 84f, 80f, 110f, 69f, 140f, 57f, 170f, 47f, 200f, 41.5f, 236f, 40f, 252f, 43f, 264f, 51f, 272f, 60f);

        // La cuirasse : bouclier du poitrail, charnière de la nuque, puis le crâne au museau court et bombé.
        private static float DunkRear(float y) => Curve(y, 36f, 220f, 48f, 212f, 70f, 197f, 92f, 201f, 112f, 193f, 136f, 178f);
        private static float DunkNeck(float y) => Curve(y, 36f, 243f, 60f, 239f, 90f, 238f, 115f, 233f, 138f, 226f);
        private static float DunkSkullTop(float x) => Curve(x, 222f, 134f, 238f, 135.4f, 254f, 134f, 268f, 130.5f, 282f, 125f, 296f, 117.5f, 308f, 108.5f, 317f, 98f, 322f, 88f, 324f, 80f, 323f, 76f);
        private static float DunkSkullLow(float x) => Curve(x, 236f, 62f, 246f, 56f, 257f, 56f, 266f, 64f, 280f, 71f, 296f, 76f, 308f, 77f, 317f, 74f, 324f, 72f);

        // La mâchoire du bas, dans son repère (charnière en 0, ouverte de DunkGape).
        private static float DunkJawTop(float u) => Curve(u, -16f, 3f, 0f, 0f, 16f, -1f, 34f, 0f, 50f, 1f, 54f, 0f);
        private static float DunkJawLow(float u) => Curve(u, -16f, -8f, -6f, -13.5f, 8f, -16f, 24f, -14.5f, 40f, -12f, 49f, -9f, 54f, -3f);

        private static readonly Vector2[] DunkTail = { N(10, 116), N(28, 108), N(48, 98), N(72, 87), N(80, 80), N(74, 68), N(66, 54), N(56, 42), N(47, 36), N(44, 41), N(45, 54), N(41, 68), N(34, 82), N(22, 98), N(9, 111) };
        private static readonly Vector2[] DunkDorsal = { N(194, 122), N(178, 137), N(160, 150), N(144, 159), N(138, 158), N(139, 151), N(134, 147), N(134, 139), N(128, 134), N(127, 125), N(118, 102) };
        private static readonly Vector2[] DunkPelvic = { N(146, 62), N(140, 48), N(128, 37), N(115, 32), N(110, 35), N(113, 44), N(117, 53), N(119, 66) };
        private static readonly Vector2[] DunkNearPectoral = { N(220, 64), N(216, 46), N(203, 28), N(185, 14), N(166, 6), N(156, 7), N(158, 15), N(168, 28), N(176, 42), N(182, 56), N(194, 72) };
        private static readonly Vector2[] DunkFarPectoral = { N(246, 50), N(250, 35), N(247, 20), N(240, 11), N(235, 13), N(232, 26), N(224, 42) };

        /// <summary>Le coeur de chaque plaque ; les sutures passent à mi-chemin. Les premières sont le poitrail, les autres le crâne.</summary>
        private static readonly Vector2[] DunkChest = { N(208, 134), N(216, 88), N(226, 34) };
        private static readonly Vector2[] DunkSkull = { N(246, 138), N(246, 98), N(288, 128), N(272, 86), N(252, 52), N(313, 94) };

        private static readonly Vector2[] DunkUpperBlade = { N(298, 82), N(321, 80), N(323, 73), N(320, 66), N(316, 60), N(313.5f, 65), N(311.5f, 71), N(308.5f, 71), N(305, 64), N(302, 68), N(299, 73), N(295, 69), N(291, 72.5f), N(287, 67.5f), N(283, 70), N(278, 65.5f), N(272, 66), N(268, 69), N(282, 78) };
        private static readonly Vector2[] DunkLowerBlade = { N(17, -3), N(54, -4), N(54, 3), N(52, 7), N(48, 13), N(45.5f, 8), N(43, 4), N(38, 2.5f), N(33.5f, 9), N(30, 3.5f), N(25, 5), N(21, 2), N(17, 2) };

        private static Vector2 DunkJawAt(float u, float v)
        {
            float a = DunkGape * Mathf.Deg2Rad;
            return DunkHinge + new Vector2(u * Mathf.Cos(a) - v * Mathf.Sin(a), u * Mathf.Sin(a) + v * Mathf.Cos(a));
        }

        private static Vector2 DunkJawLocal(float x, float y)
        {
            float a = DunkGape * Mathf.Deg2Rad;
            Vector2 d = new Vector2(x, y) - DunkHinge;
            return new Vector2(d.x * Mathf.Cos(a) + d.y * Mathf.Sin(a), -d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
        }

        private static bool InDunkJaw(float x, float y, out float u, out float t)
        {
            Vector2 q = DunkJawLocal(x, y);
            u = q.x;
            t = Mathf.InverseLerp(DunkJawLow(u), DunkJawTop(u), q.y);
            return u >= -16f && u <= 54f && q.y <= DunkJawTop(u) && q.y >= DunkJawLow(u);
        }

        private static bool InDunkSkull(float x, float y) => x <= 324f && x > DunkNeck(y) + 1.6f && y <= DunkSkullTop(x) && y >= DunkSkullLow(x);
        private static bool InDunkChest(float x, float y) => x <= DunkNeck(y) && x >= DunkRear(y) && y <= DunkTop(x) + 2f && y >= DunkLow(x) - 1f;

        private static Color[,] Dunkleosteus()
        {
            var p = new Color[DunkWidth, DunkHeight];
            Color back = C(46, 58, 60), side = C(106, 119, 115), belly = C(162, 168, 156), ink = C(20, 22, 26);
            Color fin = C(88, 100, 98);

            BasiloFin(p, DunkFarPectoral, N(237, 52), Darker(fin, 0.62f), ink, 3, false);
            Swing(p, "Pectorale", N(237, 54), 13f, 42f, 0.4f, 0.7f, 0.5f);
            BasiloFin(p, DunkTail, N(58, 96), Darker(fin, 0.94f), ink, 4, false);
            Swing(p, "Queue", N(52, 94), 9f, 58f, 0.7f, 0.9f, 1.4f);
            BasiloFin(p, DunkDorsal, N(150, 120), Darker(fin, 0.86f), ink, 5, false);
            Swing(p, "Dorsale", N(150, 120), 5f, 42f, 0.7f, 0.6f);
            DunkBody(p, back, side, belly, ink);
            DunkThroat(p);
            Still(p, "Corps");

            DunkJawArt(p, false);
            DunkBlade(p, DunkLowerBlade.Select(q => DunkJawAt(q.x, q.y)).ToArray(), 1f, C(206, 200, 178), C(108, 104, 96));
            Jaw(p, DunkHinge, -DunkGape * 0.74f, DunkGape * 0.95f, 16f);

            DunkBlade(p, DunkUpperBlade, -1f, C(216, 210, 188), C(112, 108, 100));
            DunkArmour(p, false, Vector2.zero);
            DunkHeadDetails(p, ink);
            Still(p, "Museau");

            BasiloFin(p, DunkPelvic, N(131, 62), fin, ink, 7, true);
            Swing(p, "Pelvienne", N(132, 60), 11f, 38f, 0.4f, 0.7f, 1.8f, 0.5f);
            BasiloFin(p, DunkNearPectoral, N(203, 66), Shade(fin, 1.06f), ink, 8, true);
            Swing(p, "Pectorale", N(203, 62), 15f, 62f, 0.4f, 0.7f, 0f, 0.5f);
            Body(p, 250f, 12f, 1f, 2.6f, 12f, C(14, 14, 22), 0.62f);
            PixelArt.SelectiveOutline(p, C(14, 14, 22), 0.62f);
            return p;
        }

        private static void DunkBody(Color[,] p, Color back, Color side, Color belly, Color ink)
        {
            for (int x = 4; x < 272; x++)
            for (int y = 0; y < DunkHeight; y++)
            {
                float top = DunkTop(x), low = DunkLow(x);
                if (y > top || y < low) continue;
                float t = Mathf.InverseLerp(top, low, y);
                float cloud = (Mathf.PerlinNoise(x * 0.055f + 13f, y * 0.09f + 2f) - 0.5f) * 0.34f, fine = Mathf.PerlinNoise(x * 0.24f + 4f, y * 0.24f) - 0.5f;
                float h = t + cloud + fine * 0.2f;
                Color c = h < 0.52f ? Color.Lerp(back, side, Mathf.InverseLerp(0.08f, 0.52f, h)) : Color.Lerp(side, belly, Mathf.InverseLerp(0.52f, 0.7f, h));
                // Cuir grenu : petites bosses serrées, en quinconce.
                float bx = Mathf.Repeat(x + (y / 3 % 2) * 1.5f, 3f), by = Mathf.Repeat(y, 3f);
                if (bx < 1f && by < 1f) c = Darker(c, 0.84f); else if (bx >= 1f && bx < 2f && by >= 2f) c = Shade(c, 1.09f);
                // Zébrures pâles et irrégulières du dos, puis le long du flanc une bande sombre aux muscles en chevrons.
                float bar = Mathf.Sin(x * 0.17f + t * 2.4f + cloud * 10f);
                if (bar > 0.72f && t < 0.42f + fine * 0.5f) c = Color.Lerp(c, side, 0.5f);
                float band = Mathf.InverseLerp(0.44f, 0.5f, t + fine * 0.06f) * Mathf.InverseLerp(0.7f, 0.63f, t + fine * 0.06f) * Mathf.InverseLerp(48f, 90f, x);
                if (band > 0f)
                {
                    c = Color.Lerp(c, Darker(back, 0.82f), band * 0.72f);
                    if (Mathf.Repeat(x + Mathf.Abs(t - 0.57f) * 60f, 8f) < 3f && Mathf.Abs(t - 0.57f) > 0.015f) c = Color.Lerp(c, Darker(side, 0.95f), band * 0.75f);
                }

                float moss = Mathf.PerlinNoise(x * 0.16f + 70f, y * 0.2f + 30f);
                if (moss > 0.7f && t < 0.5f) c = Color.Lerp(c, C(74, 88, 50), 0.55f);

                float round = 1f - t * 2f, light = 0.64f + 0.48f * Mathf.Clamp01(round * 0.45f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f);
                if (t > 0.07f && t < 0.19f) light += 0.13f;
                c = Shade(c, light);
                if (t > 0.74f) c = Color.Lerp(c, C(92, 98, 94), Mathf.InverseLerp(0.74f, 1f, t) * 0.8f);
                float grain = Hash(x, y, 131);
                if (grain > 0.85f) c = Darker(c, 0.9f); else if (grain < 0.08f) c = Shade(c, 1.12f);
                // La gorge, entre le poitrail et le menton : peau plissée, dans l'ombre de la tête.
                if (x > 236)
                {
                    c = Shade(Color.Lerp(Color.Lerp(side, back, 0.3f), back, Mathf.Clamp01(0.3f + fine + Mathf.InverseLerp(44f, 64f, y) * 0.6f)), 0.92f);
                    if (Mathf.Repeat(x * 0.9f + y * 0.5f + fine * 4f, 6f) < 1.2f) c = Darker(c, 0.72f);
                }

                // L'ombre que la cuirasse jette sur la peau.
                float rear = DunkRear(y) - x;
                if (rear > 0f && rear < 7f) c = Darker(c, Mathf.Lerp(0.58f, 1f, rear / 7f));
                if (x < 60 && y < DunkLow(x) + 3f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, 0.5f);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        /// <summary>Le fond de la gueule, sombre, et la joue tendue entre les mâchoires.</summary>
        private static void DunkThroat(Color[,] p)
        {
            for (int x = 256; x < 306; x++)
            for (int y = 51; y < 80; y++)
            {
                if (y > DunkSkullLow(x) + 4f) continue;
                Vector2 j = DunkJawLocal(x, y);
                float depth = Vector2.Distance(new Vector2(x, y), DunkHinge);
                if (j.x < 2f || j.y < DunkJawTop(j.x) - 2f || depth > 31f + Mathf.Abs(j.y - 9f) * 0.8f) continue;
                Color c = Color.Lerp(C(34, 10, 18), C(150, 62, 66), Mathf.InverseLerp(16f, 38f, depth) * 0.75f);
                if (Mathf.Repeat(depth, 5f) < 1f) c = Darker(c, 0.75f);
                p[x, y] = c;
            }
        }

        /// <summary>Distance à la suture la plus proche, et plaque où l'on est.</summary>
        private static float DunkSeam(Vector2[] hearts, float x, float y, out int plate)
        {
            float wx = x + (Mathf.PerlinNoise(x * 0.16f + 5f, y * 0.16f) - 0.5f) * 5f, wy = y + (Mathf.PerlinNoise(x * 0.16f, y * 0.16f + 9f) - 0.5f) * 5f;
            float first = 999f, second = 999f;
            plate = 0;
            for (int i = 0; i < hearts.Length; i++)
            {
                float d = Vector2.Distance(new Vector2(wx, wy), hearts[i]);
                if (d < first)
                {
                    second = first;
                    first = d;
                    plate = i;
                }
                else if (d < second) second = d;
            }

            return (second - first) * 0.5f;
        }

        /// <summary>Les plaques d'os, bombées, grenues, séparées par des sutures creuses ; en couleur, ou en os pour le fossile.</summary>
        private static void DunkArmour(Color[,] p, bool fossil, Vector2 shift)
        {
            Color dark = fossil ? Darker(BoneColor, 0.9f) : C(72, 77, 78), mid = fossil ? BoneColor : C(122, 127, 125), bright = fossil ? Shade(BoneLight, 1.2f) : C(176, 182, 182);
            Color groove = fossil ? Darker(BoneColor, 0.5f) : C(24, 27, 30);
            for (int x = 170; x < DunkWidth; x++)
            for (int y = 30; y < 142; y++)
            {
                bool skull = InDunkSkull(x, y), chest = !skull && InDunkChest(x, y);
                int px = x + Mathf.RoundToInt(shift.x), py = y + Mathf.RoundToInt(shift.y);
                if (fossil && !OnSlab(p, px, py)) continue;
                if (!skull && !chest)
                {
                    // La charnière de la nuque : une fente sombre entre les deux boucliers.
                    if (x > DunkNeck(y) - 1f && x < DunkNeck(y) + 3f && y < DunkSkullTop(x) - 1f && y > 58f) p[px, py] = groove;
                    continue;
                }

                Vector2[] hearts = skull ? DunkSkull : DunkChest;
                float seam = DunkSeam(hearts, x, y, out int plate);
                Vector2 d = new Vector2(x, y) - hearts[plate];
                float tone = Hash(plate, skull ? 1 : 2, 33), noise = Mathf.PerlinNoise(x * 0.12f + 33f, y * 0.12f) - 0.5f;
                float ray = Mathf.Sin(Mathf.Atan2(d.y, d.x) * 22f + plate) * Mathf.InverseLerp(5f, 12f, d.magnitude);
                float t = Mathf.Clamp01(0.36f + tone * 0.2f + noise * 0.75f + ray * 0.03f + (y - 88f) * 0.0035f);
                Color c = t < 0.5f ? Color.Lerp(dark, mid, t * 2f) : Color.Lerp(mid, bright, t * 2f - 1f);

                // Volume : la tête entière est ronde, chaque plaque est un peu bombée.
                float whole = skull ? Mathf.InverseLerp(DunkSkullLow(x), DunkSkullTop(x), y) : Mathf.InverseLerp(DunkLow(x), DunkTop(x), y);
                float round = whole * 2f - 1f, front = skull ? Mathf.InverseLerp(296f, 320f, x) : 0f;
                float light = 0.64f + 0.5f * Mathf.Clamp01(round * 0.4f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.8f) - front * 0.14f;
                light += Mathf.Clamp((d.y - d.x) / 34f, -1f, 1f) * 0.1f;
                if (whole > 0.82f && whole < 0.93f) light += 0.14f;
                c = Shade(c, light);

                // Grains de l'os : un point clair, son ombre à droite.
                float grain = Hash(x, y, 141);
                if (grain > 0.94f) c = Shade(c, 1.1f);
                else if (Hash(x - 1, y, 141) > 0.94f) c = Darker(c, 0.88f);

                // Fines craquelures et rides de l'os, en réseau.
                float Crack(float a, float b) => Mathf.Min(Mathf.Abs(Mathf.PerlinNoise(a * 0.105f + 50f, b * 0.105f + plate * 7f) - 0.5f), Mathf.Abs(Mathf.PerlinNoise(a * 0.16f + 90f, b * 0.07f + 40f) - 0.48f) * 1.2f);
                if (Crack(x, y) < 0.0125f) c = Darker(c, 0.72f);
                else if (Crack(x - 1f, y + 1f) < 0.0125f) c = Shade(c, 1.07f);

                // Un peu d'algue accrochée dans les creux.
                if (!fossil && Mathf.PerlinNoise(x * 0.14f + 7f, y * 0.17f + 61f) > 0.73f) c = Color.Lerp(c, C(82, 94, 54), 0.5f);

                // Les grandes plaques se chevauchent : fente profonde, lèvre claire, ombre longue en dessous.
                if (seam < 0.85f) c = groove;
                else if (DunkSeam(hearts, x - 1f, y + 1.5f, out _) < 0.85f) c = Darker(c, 0.7f);
                else if (DunkSeam(hearts, x + 1f, y - 1.5f, out _) < 0.85f) c = Shade(c, 1.18f);
                else if (DunkSeam(hearts, x - 2f, y + 3.5f, out _) < 0.85f) c = Darker(c, 0.84f);

                // Tranches de la cuirasse : arête claire à l'arrière du crâne et du poitrail.
                float edge = skull ? x - DunkNeck(y) - 1.6f : x - DunkRear(y);
                if (edge < 1.4f) c = Shade(c, 1.2f); else if (edge < 2.6f) c = Darker(c, 0.8f);
                if (skull && x > 262 && y - DunkSkullLow(x) < 1.4f) c = Darker(c, 0.62f);
                c.a = 1f;
                p[px, py] = c;
            }
        }

        private static void DunkJawArt(Color[,] p, bool fossil)
        {
            int m = fossil ? Margin : 0;
            Color dark = fossil ? Darker(BoneColor, 0.85f) : C(66, 70, 72), bright = fossil ? Shade(BoneLight, 1.15f) : C(168, 172, 166), pale = C(142, 142, 134);
            for (int x = 240; x < DunkWidth; x++)
            for (int y = 0; y < 90; y++)
            {
                if (!InDunkJaw(x, y, out float u, out float t) || (fossil && !OnSlab(p, x + m, y + m))) continue;
                float n = Mathf.PerlinNoise(x * 0.13f + 11f, y * 0.13f + 21f) - 0.5f;
                Color c = Color.Lerp(dark, bright, Mathf.Clamp01(0.45f + n + Mathf.Sin(u * 0.5f + t * 2f) * 0.06f));
                if (!fossil && t < 0.36f + n * 0.4f) c = Color.Lerp(c, pale, 0.7f);
                float round = t * 2f - 1f;
                c = Shade(c, 0.64f + 0.5f * Mathf.Clamp01(round * 0.5f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f));
                float grain = Hash(x, y, 151);
                if (grain > 0.93f) c = Shade(c, 1.2f); else if (grain < 0.07f) c = Darker(c, 0.8f);
                if (t > 0.9f && u > 2f) c = fossil ? Darker(c, 0.75f) : C(104, 72, 68);
                if (Mathf.Abs(u - 17f - t * 5f) < 0.6f) c = fossil ? Darker(BoneColor, 0.5f) : C(26, 28, 30);
                if (Mathf.Abs(Mathf.PerlinNoise(x * 0.12f, y * 0.12f + 80f) - 0.5f) < 0.02f) c = Darker(c, 0.68f);
                if (!fossil && u < 0f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-16f, -2f, u)));
                c.a = 1f;
                p[x + m, y + m] = c;
            }
        }

        /// <summary>Une lame d'os : deux crocs et un tranchant d'un seul tenant, polis par l'usure, bruns à la racine.</summary>
        private static void DunkBlade(Color[,] p, Vector2[] outline, float way, Color ivory, Color root)
        {
            var shape = CreatureShapes.Poly(outline);
            for (int x = 250; x < p.GetLength(0); x++)
            for (int y = 0; y < 110; y++)
            {
                if (!shape(x + 0.5f, y + 0.5f)) continue;
                int deep = 0;
                while (deep < 14 && shape(x + 0.5f, y + 0.5f + way * (deep + 1))) deep++;
                Color c = Color.Lerp(ivory, root, Mathf.InverseLerp(3f, 11f, deep));
                if (Hash(x, 7, 161) > 0.72f) c = Darker(c, 0.88f);   // stries de l'usure
                if (!shape(x - 1f, y + 0.5f)) c = Shade(c, 1.14f);
                else if (!shape(x + 2f, y + 0.5f)) c = Darker(c, 0.7f);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static void DunkHeadDetails(Color[,] p, Color ink)
        {
            // Trois griffures sur la joue, et la narine au bout du museau.
            for (int i = 0; i < 3; i++)
            {
                Line(p, N(252f + i * 5f, 101f - i * 2f), N(261f + i * 5f, 92f - i * 2f), C(58, 62, 64));
                Line(p, N(253f + i * 5f, 101f - i * 2f), N(262f + i * 5f, 92f - i * 2f), C(192, 194, 186));
            }

            Disc(p, 318f, 88f, 1.3f, ink);

            // Petit oeil pâle et fixe dans son anneau d'os, sous une arcade.
            Vector2 e = DunkEye;
            Disc(p, e.x, e.y, 7.6f, C(40, 44, 46));
            for (int x = -7; x <= 7; x++)
            for (int y = -7; y <= 7; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x);
                if (r > 6.6f || r < 3.8f) continue;
                Color c = Shade(C(150, 153, 148), 0.95f + (y - x) * 0.035f);
                if (Mathf.Abs(Mathf.Sin(a * 2f + 0.5f)) < 0.16f) c = C(60, 64, 66);
                p[(int)e.x + x, (int)e.y + y] = c;
            }

            Disc(p, e.x, e.y, 4.2f, C(26, 28, 30));
            Disc(p, e.x, e.y, 3.5f, C(196, 188, 150));
            Still(p, "Oeil");
            Disc(p, e.x, e.y, 1.7f, C(12, 12, 14));
            Dot(p, e + new Vector2(-1f, 1.2f), Color.white);
            EyeMoves(p, e, 4.2f, 4.2f, C(104, 109, 108));
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>Seule la cuirasse était en os : elle ressort, superbe ; le reste du corps n'est qu'une ombre et quelques perles.</summary>
        private static Color[,] DunkleosteusSlab()
        {
            Color[,] alive = Dunkleosteus();
            Color[,] p = BlankSlab(DunkWidth + Margin * 2, DunkHeight + Margin * 2, 61);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < DunkWidth; x++)
            for (int y = 0; y < DunkHeight; y++)
            {
                if (alive[x, y].a < 0.5f || !OnSlab(p, x + Margin, y + Margin)) continue;
                float film = 0.26f + (Mathf.PerlinNoise(x * 0.13f + 5f, y * 0.13f) - 0.5f) * 0.36f;
                p[x + Margin, y + Margin] = Color.Lerp(p[x + Margin, y + Margin], C(88, 74, 62), film);
            }

            Color shadow = Darker(BoneColor, 0.6f);
            FinRods(p, DunkTail, N(62, 92), shift, shadow);
            FinRods(p, DunkDorsal, N(150, 120), shift, shadow);
            FinRods(p, DunkPelvic, N(131, 62), shift, shadow);
            FinRods(p, DunkFarPectoral, N(237, 52), shift, shadow);
            for (float x = 14f; x < 196f; x += 5f)
            {
                float top = DunkTop(x), low = DunkLow(x), mid = Mathf.Lerp(low, top, 0.58f);
                Vector2 at = new Vector2(x, mid) + shift;
                ThickBone(p, at + new Vector2(0f, 2f), at + new Vector2(-(top - mid) * 0.35f, 2f + (top - mid) * 0.45f), 0.5f, shadow);
                if (x < 120f) ThickBone(p, at - new Vector2(0f, 2f), at - new Vector2((mid - low) * 0.35f, 2f + (mid - low) * 0.45f), 0.5f, shadow);
                Pebble(p, at, Mathf.Lerp(1.1f, 2f, Mathf.InverseLerp(14f, 150f, x)), shadow);
            }

            DunkJawArt(p, true);
            Color enamel = C(0.72f, 0.56f, 0.38f), root = Darker(BoneColor, 0.8f);
            DunkBlade(p, DunkLowerBlade.Select(q => DunkJawAt(q.x, q.y) + shift).ToArray(), 1f, enamel, root);
            DunkBlade(p, DunkUpperBlade.Select(q => q + shift).ToArray(), -1f, enamel, root);
            DunkArmour(p, true, shift);

            // L'orbite vide et son anneau d'os, resté en place.
            Vector2 e = DunkEye + shift;
            Disc(p, e.x, e.y, 7.6f, C(0.30f, 0.23f, 0.17f));
            for (int i = 0; i < 4; i++)
            for (float a = 0.1f; a < 1.4f; a += 0.05f)
            for (float r = 4f; r < 6.8f; r += 0.5f)
            {
                float turn = a + i * Mathf.PI * 0.5f;
                Dot(p, e + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * r, r > 5.8f ? Darker(BoneLight, 0.85f) : Shade(BoneLight, 1.15f));
            }

            FinRods(p, DunkNearPectoral, N(203, 64), shift, shadow);
            p = Rock(p, blank, DunkWidth + DunkHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
