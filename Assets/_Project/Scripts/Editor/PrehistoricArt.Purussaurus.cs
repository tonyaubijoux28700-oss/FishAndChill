using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Purussaurus, caïman géant du Miocène : corps massif olive moucheté de jaune, dos couvert de plaques carénées,
    /// énorme tête au museau relevé et longue queue crénelée qui s'enroule sous lui.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string PurussaurusId = "purussaurus-brasiliensis";
        private const int PuruWidth = 352;
        private const int PuruHeight = 144;
        private const float PuruTilt = 7f;
        private const float PuruGape = -15f;
        private const float PuruScale = 1.16f;
        private static readonly Vector2 PuruJaw = new Vector2(273f, 97f);

        private static readonly Vector3[] PuruLine =
        {
            new Vector3(86f, 13f, 1f), new Vector3(72f, 17f, 3f), new Vector3(56f, 22f, 5.2f), new Vector3(40f, 30f, 7.4f), new Vector3(28f, 42f, 9f), new Vector3(24f, 57f, 10.5f),
            new Vector3(31f, 73f, 12.5f), new Vector3(48f, 86f, 15f), new Vector3(72f, 93f, 18f), new Vector3(100f, 94f, 21f), new Vector3(130f, 92f, 24f),
            new Vector3(160f, 90f, 27.5f), new Vector3(188f, 90f, 28.5f), new Vector3(214f, 93f, 26f), new Vector3(238f, 98f, 22f), new Vector3(257f, 102f, 19f), new Vector3(272f, 104f, 17f),
        };

        private static readonly Vector3[] PuruNearArm = { new Vector3(226f, 88f, 12f), new Vector3(219f, 71f, 9.5f), new Vector3(230f, 57f, 7f), new Vector3(239f, 50f, 5.4f) };
        private static readonly Vector3[] PuruFarArm = { new Vector3(250f, 88f, 9f), new Vector3(252f, 73f, 7.5f), new Vector3(263f, 63f, 5.6f), new Vector3(270f, 58f, 4.6f) };
        private static readonly Vector3[] PuruNearLeg = { new Vector3(136f, 84f, 17f), new Vector3(151f, 66f, 13.5f), new Vector3(146f, 49f, 8.5f), new Vector3(150f, 38f, 6.4f) };
        private static readonly Vector3[] PuruFarLeg = { new Vector3(170f, 72f, 12f), new Vector3(183f, 57f, 9f), new Vector3(181f, 46f, 6.4f), new Vector3(185f, 39f, 5.2f) };

        private static Vector2 PuruHead(float u, float v, float turn = 0f)
        {
            float a = (PuruTilt + turn) * Mathf.Deg2Rad;
            return PuruJaw + PuruScale * new Vector2(u * Mathf.Cos(a) - v * Mathf.Sin(a), u * Mathf.Sin(a) + v * Mathf.Cos(a));
        }

        private static Vector2 PuruLocal(float x, float y, float turn = 0f)
        {
            float a = (PuruTilt + turn) * Mathf.Deg2Rad;
            Vector2 d = (new Vector2(x, y) - PuruJaw) / PuruScale;
            return new Vector2(d.x * Mathf.Cos(a) + d.y * Mathf.Sin(a), -d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
        }

        private static float PuruSkullTop(float u) => Curve(u, -24f, 18f, -10f, 18.2f, 0f, 18f, 6f, 19f, 10f, 20.4f, 14f, 19.6f, 18f, 16.4f, 25f, 13.4f, 36f, 11.8f, 43f, 12f, 48f, 14f, 53f, 13.4f, 57f, 10.5f, 59f, 6f, 59.6f, 2f);
        private static float PuruSkullLow(float u) => Curve(u, -24f, -4f, -6f, -2f, 0f, 1f, 8f, -0.6f, 16f, -1.4f, 25f, 0.8f, 34f, -0.8f, 41f, 0.9f, 50f, -0.6f, 59.6f, 1.6f);
        private static float PuruJawTop(float u) => Curve(u, -24f, 6f, -4f, 3f, 0f, 0.5f, 56f, 0f);
        private static float PuruJawLow(float u) => Curve(u, -24f, -17f, -8f, -15.5f, 6f, -12.6f, 24f, -9.6f, 42f, -8f, 51f, -6f, 55f, -2.6f, 56f, -0.5f);

        private static Color[,] Purussaurus()
        {
            var p = new Color[PuruWidth, PuruHeight];
            List<SpinePoint> spine = Spine(PuruLine);
            Color back = C(58, 62, 42), side = C(104, 108, 70), pale = C(186, 176, 124), fleck = C(188, 184, 66), ink = C(22, 24, 20);
            Color far = C(62, 66, 48), near = C(106, 108, 70);

            WebFoot(p, N(187, 37), -38f, 19f, Darker(far, 0.95f), Darker(far, 0.8f), ink);
            PuruLimb(p, PuruFarLeg, far, fleck, ink);
            Swing(p, "Patte", N(172, 72), 13f, 48f, 0.3f, 0.5f, 3.6f);
            WebFoot(p, N(272, 56), -28f, 17f, Darker(far, 0.95f), Darker(far, 0.8f), ink);
            PuruLimb(p, PuruFarArm, far, fleck, ink);
            Swing(p, "Patte", N(250, 88), 13f, 50f, 0.3f, 0.5f, 0.5f);

            PuruBody(p, spine, back, side, pale, fleck, ink);
            Still(p, "Corps");
            PuruHeadArt(p, back, side, pale, fleck, ink);
            Still(p, "Museau");

            WebFoot(p, N(152, 36), -50f, 25f, near, C(128, 122, 76), ink);
            PuruLimb(p, PuruNearLeg, near, fleck, ink);
            Swing(p, "Patte", N(138, 80), 13f, 66f, 0.4f, 0.5f, 3f);
            WebFoot(p, N(241, 48), -36f, 21f, near, C(128, 122, 76), ink);
            PuruLimb(p, PuruNearArm, near, fleck, ink);
            Swing(p, "Patte", N(226, 86), 14f, 58f, 0.4f, 0.5f, 0f);
            Body(p, 200f, 6f, 2f, 2.8f, 0f, C(14, 16, 14), 0.6f);
            PixelArt.SelectiveOutline(p, C(14, 16, 14), 0.6f);
            return p;
        }

        /// <summary>Distance au grain d'écaille le plus proche et à son voisin : de quoi tracer des écailles irrégulières.</summary>
        private static float PuruCell(float x, float y, float size, int seed, out float gap)
        {
            float first = 99f, second = 99f;
            int cx = Mathf.FloorToInt(x / size), cy = Mathf.FloorToInt(y / size);
            for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                float nx = (cx + i + 0.15f + Hash(cx + i, cy + j, seed) * 0.7f) * size, ny = (cy + j + 0.15f + Hash(cx + i, cy + j, seed + 5) * 0.7f) * size;
                float d = new Vector2(x - nx, y - ny).magnitude;
                if (d < first) { second = first; first = d; }
                else if (d < second) second = d;
            }

            gap = second - first;
            return first;
        }

        private static void PuruBody(Color[,] p, List<SpinePoint> spine, Color back, Color side, Color pale, Color fleck, Color ink)
        {
            float total = spine[spine.Count - 1].Length;
            // Numéro de rang le long du corps : des plaques serrées au bout de la queue, larges sur le dos, sans saut.
            var rank = new float[Mathf.CeilToInt(total) + 2];
            int walk = 0;
            for (int i = 1; i < rank.Length; i++)
            {
                while (walk < spine.Count - 1 && spine[walk].Length < i) walk++;
                rank[i] = rank[i - 1] + 1f / Mathf.Clamp(spine[walk].Half * 0.34f, 2.6f, 7.4f);
            }

            for (int x = 0; x < PuruWidth; x++)
            for (int y = 0; y < PuruHeight; y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                float s = at.Length / total, wave = Mathf.PerlinNoise(x * 0.06f + 13f, y * 0.06f) - 0.5f, fine = Mathf.PerlinNoise(x * 0.23f, y * 0.23f + 5f) - 0.5f;
                float h = v + wave * 0.45f + fine * 0.2f;
                Color c = h > 0f ? Color.Lerp(side, back, Mathf.InverseLerp(0f, 0.65f, h)) : Color.Lerp(pale, side, Mathf.InverseLerp(-0.85f, 0f, h));
                // Larges bandes sombres, surtout sur la queue.
                float band = Mathf.Sin(at.Length * 0.15f + wave * 4f + v * 1.2f);
                if (band > 0.35f && v > -0.6f) c = Color.Lerp(c, back, Mathf.InverseLerp(0.35f, 0.9f, band) * Mathf.Lerp(0.65f, 0.35f, s));
                if (Mathf.PerlinNoise(x * 0.14f + 70f, y * 0.14f) > 0.66f && v < 0.7f && v > -0.7f) c = Color.Lerp(c, fleck, 0.5f);

                float light = 1f, high = v * at.Half;
                int step = Mathf.Clamp((int)at.Length, 0, rank.Length - 2);
                float place = Mathf.Lerp(rank[step], rank[step + 1], at.Length - step), wide = 1f / (rank[step + 1] - rank[step]);
                bool tail = s < 0.48f;
                if (v > 0.28f)
                {
                    // Plaques carénées en rangs : arête claire au milieu, joint sombre autour.
                    float width = wide, tall = at.Half * 0.18f;
                    float lane = Mathf.Repeat(place, 1f), row = Mathf.Repeat((v - 0.28f) * at.Half / tall, 1f);
                    light = 1.02f + 0.26f * (1f - Mathf.Abs(row - 0.55f) * 2.4f) - lane * 0.06f;
                    if (lane * width < 1f || row * tall < 0.9f) light = 0.62f;
                }
                else if (tail || v < -0.62f)
                {
                    // Queue et ventre : des rangs de plaques rectangulaires.
                    int floor = Mathf.FloorToInt((v + 1f) * 4f);
                    float lane = Mathf.Repeat(place, 1f) * wide, row = Mathf.Repeat((v + 1f) * 4f, 1f) * at.Half * 0.25f;
                    light = 0.98f + Hash(Mathf.FloorToInt(place), floor, 141) * 0.12f;
                    if (lane < 1f) light *= 0.72f; else if (row < 0.9f) light *= 0.82f;
                }
                else
                {
                    float d = PuruCell(at.Length, high, 4.6f, 142, out float gap);
                    light = gap < 0.9f ? 0.78f : 1.1f - d * 0.04f;
                }

                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                float lit = 0.58f + 0.6f * Mathf.Clamp01(up.x * -0.28f + up.y * 0.58f + round * 0.72f);
                light *= Mathf.Lerp(lit, Mathf.Max(0.78f, lit), Mathf.InverseLerp(-0.2f, -0.6f, v));
                if (v < -0.2f) c = Color.Lerp(c, C(196, 178, 112), Mathf.InverseLerp(-0.2f, -0.8f, v) * 0.45f);
                // Plis de peau derrière l'épaule et devant la cuisse.
                float fold = Mathf.Abs(Mathf.Repeat(at.Length + v * v * 9f, 21f) - 10f);
                if (!tail && v < 0.2f && fold < 1f) light *= 0.84f;
                c = Shade(c, light);
                float grain = Hash(x, y, 143);
                if (grain > 0.92f) c = Darker(c, 0.86f); else if (grain < 0.05f) c = Shade(c, 1.14f);
                c.a = 1f;
                p[x, y] = c;
            }

            // Les crêtes : des dents de scie couchées vers l'arrière, plus hautes sur la queue, avec un second rang en retrait.
            float next = 4f;
            foreach (SpinePoint q in spine)
            {
                if (q.Length < next || q.Length > total * 0.97f) continue;
                float s = q.Length / total, size = Curve(s, 0f, 2.2f, 0.12f, 4.4f, 0.4f, 6.2f, 0.55f, 5f, 0.85f, 3.4f, 1f, 2f);
                next = q.Length + size * 1.35f;
                Vector2 up = new Vector2(-q.Along.y, q.Along.x);
                PuruSpike(p, q.At + up * (q.Half - 0.6f), up, q.Along, size, back, ink);
                if (s > 0.24f) PuruSpike(p, q.At + up * q.Half * 0.66f + q.Along * size * 0.6f, up, q.Along, size * 0.62f, Shade(back, 1.15f), ink);
            }
        }

        private static void PuruSpike(Color[,] p, Vector2 foot, Vector2 up, Vector2 along, float size, Color skin, Color ink)
        {
            for (float h = 0f; h <= size; h += 0.35f)
            {
                float t = h / size, half = size * 0.62f * (1f - t);
                for (float o = -half; o <= half; o += 0.35f)
                {
                    // L'avant monte en pente, l'arrière tombe presque droit.
                    Vector2 q = foot + up * h + along * (o - t * size * 0.5f);
                    Dot(p, q, o > half - 1.1f ? Shade(skin, 1.75f) : o < -half + 1f ? ink : Shade(skin, 1.12f));
                }
            }
        }

        /// <summary>Une patte trapue, couverte d'écailles, plus claire dessous, plis sombres à l'articulation.</summary>
        private static void PuruLimb(Color[,] p, Vector3[] line, Color skin, Color fleck, Color ink)
        {
            List<SpinePoint> spine = Spine(line);
            float total = spine[spine.Count - 1].Length;
            for (int x = 1; x < PuruWidth - 1; x++)
            for (int y = 1; y < PuruHeight - 1; y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                float s = at.Length / total;
                PuruCell(x, y, Mathf.Lerp(5f, 3.6f, s), 144, out float gap);
                Color c = Color.Lerp(skin, Shade(skin, 0.72f), Mathf.InverseLerp(0.45f, 0.65f, Mathf.PerlinNoise(x * 0.1f + 4f, y * 0.1f)) * 0.8f);
                if (Mathf.PerlinNoise(x * 0.16f + 30f, y * 0.16f) > 0.64f) c = Color.Lerp(c, fleck, 0.45f);
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                float light = 0.6f + 0.58f * Mathf.Clamp01(up.x * -0.4f + up.y * 0.5f + Mathf.Sqrt(Mathf.Max(0f, 1f - v * v)) * 0.8f);
                if (gap < 0.8f) light *= 0.8f;
                if (s > 0.55f && Mathf.Repeat(at.Length + v * v * 2f, 5f) < 1f) light *= 0.74f;
                c = Shade(c, light);
                c.a = 1f;
                // L'épaule et la cuisse se fondent dans le corps, cernées d'un simple creux.
                if (s < 0.28f && p[x, y].a > 0.5f)
                {
                    float edge = Mathf.Abs(v);
                    if (edge > 0.9f) c = Darker(p[x, y], 0.66f);
                    else c = Color.Lerp(p[x, y], c, Mathf.Clamp01(s / 0.2f + 0.15f));
                }
                else if (Mathf.Abs(v) > 0.93f && p[x, y].a > 0.5f) c = Color.Lerp(c, ink, 0.6f);

                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static void PuruHeadArt(Color[,] p, Color back, Color side, Color pale, Color fleck, Color ink)
        {
            Color throat = C(52, 20, 24), flesh = C(168, 92, 80);
            for (int x = 240; x < PuruWidth; x++)
            for (int y = 50; y < PuruHeight; y++)
            {
                Vector2 q = PuruLocal(x, y), j = PuruLocal(x, y, PuruGape);
                bool skull = q.x >= -24f && q.x <= 59.6f && q.y <= PuruSkullTop(q.x) && q.y >= PuruSkullLow(q.x);
                bool jaw = !skull && j.x >= -24f && j.x <= 56f && j.y <= PuruJawTop(j.x) && j.y >= PuruJawLow(j.x);
                if (!skull && !jaw)
                {
                    if (q.x > -1f && q.x < 50f && q.y < 2f && j.y > -1f) p[x, y] = Color.Lerp(throat, flesh, Mathf.InverseLerp(10f, 40f, q.x) * 0.5f);
                    continue;
                }

                float u = skull ? q.x : j.x, w = skull ? q.y : j.y;
                float top = skull ? PuruSkullTop(u) : PuruJawTop(u), low = skull ? PuruSkullLow(u) : PuruJawLow(u);
                float t = Mathf.InverseLerp(low, top, w), fine = Mathf.PerlinNoise(x * 0.2f, y * 0.2f) - 0.5f, wave = Mathf.PerlinNoise(x * 0.09f + 20f, y * 0.09f) - 0.5f;
                Color c = skull ? Color.Lerp(side, back, Mathf.Clamp01(t * 1.5f - 0.4f + fine + wave)) : Color.Lerp(pale, side, Mathf.Clamp01(t * 0.9f - 0.15f + fine * 0.7f));
                if (Mathf.PerlinNoise(x * 0.15f + 50f, y * 0.15f) > 0.66f) c = Color.Lerp(c, fleck, 0.4f);
                if (u > 1f && (skull ? w - low : top - w) < 1.1f) c = Color.Lerp(c, pale, 0.7f);

                float d = PuruCell(u, w, skull && u > 14f ? 3.4f : 4.4f, 145, out float gap), round = t * 2f - 1f;
                float light = 0.7f + 0.46f * Mathf.Clamp01(round * 0.5f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f);
                light *= gap < 0.8f ? 0.8f : 1.06f - d * 0.03f;
                // La bosse osseuse qui court de l'oeil au museau, et le creux dessous.
                float brow = w - Curve(u, 14f, 14.5f, 25f, 10.4f, 42f, 8.6f);
                if (skull && u > 14f && u < 42f && Mathf.Abs(brow) < 1.8f) light *= brow > 0f ? 1.18f : 0.8f;
                c = Shade(c, light);
                if (u < -8f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-24f, -8f, u)));
                c.a = 1f;
                p[x, y] = c;
            }

            Mouth(p, () => PuruTeeth(p, C(240, 230, 196), C(178, 156, 108)), (x, y) =>
            {
                Vector2 q = PuruLocal(x, y), j = PuruLocal(x, y, PuruGape);
                bool skull = q.x >= -24f && q.x <= 59.6f && q.y <= PuruSkullTop(q.x) && q.y >= PuruSkullLow(q.x);
                return !skull && j.x >= -24f && j.x <= 56f && j.y <= PuruJawTop(j.x) && j.y >= PuruJawLow(j.x);
            }, PuruJaw, PuruGape);

            // Coin de la gueule, pli du cou, oreille.
            for (float u = -5f; u < 1f; u += 0.4f) Dot(p, PuruHead(u, 0.8f + u * u * 0.06f), ink);
            for (float u = -10f; u < 0f; u += 0.4f) { Dot(p, PuruHead(u, 13.6f), ink); Dot(p, PuruHead(u, 14.5f), Shade(side, 1.15f)); }

            // Narine au sommet de la bosse du museau.
            Disc(p, PuruHead(51f, 11.4f).x, PuruHead(51f, 11.4f).y, 2.2f, ink);
            for (float a = 20f; a < 160f; a += 10f) Dot(p, PuruHead(51f, 11.4f) + 3f * new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)), Shade(side, 1.2f));

            Vector2 eye = PuruHead(10.2f, 16f);
            Disc(p, eye.x, eye.y, 4.3f, ink);
            Disc(p, eye.x, eye.y, 3.2f, C(206, 166, 40));
            Disc(p, eye.x - 0.6f, eye.y - 0.7f, 1.7f, C(244, 216, 96));
            Still(p, "Oeil");
            for (float o = -2.4f; o <= 2.4f; o += 0.5f) Dot(p, eye + new Vector2(0.2f, o), C(10, 12, 10));
            Dot(p, eye + new Vector2(-1.4f, 1.4f), Color.white);
            EyeMoves(p, eye, 3.8f, 3.8f, C(84, 88, 58));
            // Lourde paupière : elle lui donne son air mauvais.
            for (float u = 5f; u < 17f; u += 0.35f)
            {
                float lid = 20.2f - Mathf.Max(0f, u - 9f) * 0.5f;
                Dot(p, PuruHead(u, lid), Shade(side, 1.25f));
                Dot(p, PuruHead(u, lid - 0.9f), back);
            }
        }

        /// <summary>De gros crocs coniques, de tailles inégales ; ceux du haut débordent sur la mâchoire du bas.</summary>
        private static void PuruTeeth(Color[,] p, Color light, Color foot)
        {
            for (int i = 0; i < 11; i++)
            {
                float u = 8f + i * 4.6f;
                PuruTooth(p, u, PuruSkullLow(u) + 0.4f, -1f, Mathf.Lerp(3f, 5.4f, Hash(i, 2, 146)) * (i < 2 ? 0.7f : 1f) + (i == 3 || i == 8 ? 2.2f : 0f), 0f, light, foot);
                if (u < 52f) PuruTooth(p, u + 2.3f, -0.3f, 1f, Mathf.Lerp(2.6f, 4.4f, Hash(i, 3, 146)) * (i < 3 ? 0.6f : 1f) + (i == 9 ? 2f : 0f), PuruGape, light, foot);
            }
        }

        private static void PuruTooth(Color[,] p, float u, float root, float way, float size, float turn, Color light, Color foot)
        {
            if (NotThisJaw(way)) return;
            for (float s = 0f; s <= size; s += 0.3f)
            for (float o = -1f; o <= 1f; o += 0.25f)
            {
                float half = Mathf.Lerp(1.15f, 0.15f, s / size);
                Dot(p, PuruHead(u + o * half - s * 0.1f, root + way * s, turn), o > 0.5f ? foot : s < 0.7f ? foot : light);
            }
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        private static Color[,] PurussaurusSlab()
        {
            Color[,] alive = Purussaurus();
            Color[,] p = BlankSlab(PuruWidth + Margin * 2, PuruHeight + Margin * 2, 23);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < PuruWidth; x++)
            for (int y = 0; y < PuruHeight; y++)
                if (alive[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = Darker(p[x + Margin, y + Margin], 0.84f);

            Color shadow = Darker(BoneColor, 0.62f);
            List<SpinePoint> spine = Spine(PuruLine);
            float total = spine[spine.Count - 1].Length;
            LimbBones(p, PuruFarLeg, N(187, 37), -38f, 19f, shift, shadow);
            LimbBones(p, PuruFarArm, N(272, 56), -28f, 17f, shift, shadow);
            SpineBones(p, spine, shift, 0.58f, 0.92f, false, 0.56f);

            // Les plaques d'os de la peau, restées en rang au-dessus du dos.
            float next = 6f;
            foreach (SpinePoint q in spine)
            {
                if (q.Length < next || q.Length > total * 0.93f) continue;
                float size = Mathf.Clamp(q.Half * 0.17f, 1.4f, 3.6f);
                next = q.Length + size * 2f + 3.6f;
                Vector2 up = new Vector2(-q.Along.y, q.Along.x), at = q.At + shift + up * (q.Half * 0.97f);
                Pebble(p, at, size * 0.75f, shadow);
                ThickBone(p, at, at + up * size * 1.1f - q.Along * size * 0.7f, 0.5f, shadow);
            }

            LimbBones(p, PuruNearLeg, N(152, 36), -50f, 25f, shift, shadow);
            LimbBones(p, PuruNearArm, N(241, 48), -36f, 21f, shift, shadow);
            PuruSkull(p, shadow);
            p = Rock(p, blank, PuruWidth + PuruHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        private static void PuruSkull(Color[,] p, Color shadow)
        {
            var bony = new Color[PuruWidth, PuruHeight];
            Color hole = C(0.30f, 0.23f, 0.17f), rim = C(0.40f, 0.30f, 0.21f);
            for (int x = 240; x < PuruWidth; x++)
            for (int y = 50; y < PuruHeight; y++)
            {
                Vector2 q = PuruLocal(x, y), j = PuruLocal(x, y, PuruGape);
                bool skull = q.x >= -14f + (q.y - 12f) * (q.y - 12f) * 0.05f && q.x <= 59f && q.y <= PuruSkullTop(q.x) - 1f && q.y >= Mathf.Max(PuruSkullLow(q.x), q.x < 2f ? 3f : -9f);
                bool jaw = !skull && j.x >= -10f + Mathf.Max(0f, -5f - j.y) * 0.9f && j.x <= 55.5f && j.y <= PuruJawTop(j.x) - (j.x < 0f ? 1f : 0f) && j.y >= PuruJawLow(j.x) * 0.76f;
                if (!skull && !jaw) continue;
                float t = skull ? Mathf.InverseLerp(PuruSkullLow(q.x), PuruSkullTop(q.x), q.y) : Mathf.InverseLerp(PuruJawLow(j.x) * 0.76f, PuruJawTop(j.x), j.y);
                Color c = Color.Lerp(BoneColor, Shade(BoneLight, 1.2f), Mathf.Clamp01(t * 1.1f + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.6f));
                if (Hash(x, y, 147) > 0.9f) c = Darker(c, 0.82f);
                // Sutures, puis les ouvertures : oeil, tempes, l'énorme narine, et la fenêtre de la mâchoire.
                if (skull && (Mathf.Abs(q.x - 19f - (q.y - 6f) * 0.7f) < 0.45f || Mathf.Abs(q.x - 39f + (q.y - 6f) * 0.5f) < 0.45f)) c = shadow;
                if (jaw && Mathf.Abs(j.x - 16f - j.y * 0.8f) < 0.45f) c = shadow;
                if (skull && (Oval(q, 10f, 14.6f, 4.6f, 3.6f) || Oval(q, -1f, 10.4f, 4.6f, 3.4f) || Oval(q, 48.5f, 9.4f, 5.8f, 3f)))
                    c = Oval(q, 10f, 14.6f, 3.5f, 2.6f) || Oval(q, -1f, 10.4f, 3.5f, 2.4f) || Oval(q, 48.5f, 9.4f, 4.8f, 2.1f) ? hole : rim;
                if (jaw && Oval(j, 4f, -5.6f, 3.8f, 1.8f)) c = hole;
                c.a = 1f;
                bony[x, y] = c;
            }

            PuruTeeth(bony, C(0.80f, 0.64f, 0.44f), C(0.36f, 0.25f, 0.17f));
            PixelArt.SelectiveOutline(bony, shadow, 0.8f);
            for (int x = 0; x < PuruWidth; x++)
            for (int y = 0; y < PuruHeight; y++)
                if (bony[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = bony[x, y];
        }
    }
}
