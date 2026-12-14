using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'Anomalocaris, grand chasseur des mers du Cambrien, vu de dessus et en biais, tête en bas à droite : corps en plaques
    /// rouge corail, rames en éventail qui pâlissent vers le bout, yeux noirs sur tiges, deux pinces annelées à piquants.
    /// Tout est placé dans un repère propre à la bête : s de la queue vers la tête, n vers son flanc du haut.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string AnomalocarisId = "anomalocaris-canadensis";
        private const int AnomaWidth = 282;
        private const int AnomaHeight = 226;
        private const float AnomaTurn = -24f;
        private const int AnomaFlaps = 12;

        private static float AnomaSway(float s) => 7f * Mathf.Sin((s - 30f) / 165f * Mathf.PI);
        private static float AnomaHalf(float s) => Curve(s, 36f, 5f, 50f, 10.5f, 72f, 17f, 100f, 23f, 126f, 26f, 146f, 25.5f, 158f, 22f, 168f, 20.5f, 180f, 19f, 189f, 15.5f, 195f, 10f, 199f, 1f);

        private static Vector2 AnomaAt(float s, float n)
        {
            float a = AnomaTurn * Mathf.Deg2Rad, x = s - 130f, y = n + AnomaSway(s);
            return new Vector2(124f + x * Mathf.Cos(a) - y * Mathf.Sin(a), 120f + x * Mathf.Sin(a) + y * Mathf.Cos(a));
        }

        private static Vector2 AnomaLocal(float px, float py)
        {
            float a = AnomaTurn * Mathf.Deg2Rad, x = px - 124f, y = py - 120f;
            float s = x * Mathf.Cos(a) + y * Mathf.Sin(a) + 130f;
            return new Vector2(s, -x * Mathf.Sin(a) + y * Mathf.Cos(a) - AnomaSway(s));
        }

        private static Color[,] Anomalocaris()
        {
            var p = new Color[AnomaWidth, AnomaHeight];
            Color shell = C(198, 66, 44), bright = C(236, 118, 74), pale = C(250, 200, 152), deep = C(112, 28, 30), ink = C(54, 14, 22);

            // L'éventail de la queue : trois paires de lames dressées, et deux longs filets.
            for (int side = -1; side <= 1; side += 2)
            {
                var thread = new[] { W3(38f, side * 2f, 1.6f), W3(27f, side * 5f, 1.4f), W3(16f, side * 7f, 1.1f), W3(7f, side * 12f, 0.8f) };
                AnomaTube(p, thread, deep, shell, false, 0f);
                Swing(p, "Filet", AnomaAt(40f, side * 2f), 16f, 40f, 0.8f, 2.2f, side, 0.5f);
                for (int i = 2; i >= 0; i--)
                {
                    AnomaBlade(p, 42f + i * 4f, side * (3f + i * 2f), side, 72f - i * 15f, 34f - i * 3f, 8.5f, Color.Lerp(deep, shell, 0.45f + i * 0.2f), Color.Lerp(shell, pale, 0.35f), ink, 40 + i);
                    Swing(p, "Queue", AnomaAt(42f + i * 4f, side * (3f + i * 2f)), 9f, 34f, 0.5f, 0.6f, i * 0.5f + side * 0.4f);
                }
            }

            // Les rames, de l'arrière vers l'avant : chacune recouvre la suivante et lui fait de l'ombre.
            for (int i = AnomaFlaps - 1; i >= 0; i--)
            for (int side = -1; side <= 1; side += 2)
            {
                float t = i / (AnomaFlaps - 1f), s = Mathf.Lerp(152f, 54f, t);
                float length = Curve(t, 0f, 34f, 0.12f, 47f, 0.35f, 55f, 0.6f, 47f, 0.8f, 36f, 1f, 25f);
                float back = Mathf.Lerp(12f, 52f, t) + Mathf.Sin(i * 0.9f + side) * 6f;
                AnomaBlade(p, s, side * (AnomaHalf(s) - 4f), side, back, length, Mathf.Lerp(13f, 9.5f, t), shell, pale, ink, i * 2 + side);
                // L'ondulation court de la tête vers la queue, d'une rame à l'autre.
                Swing(p, "Rame", AnomaAt(s, side * (AnomaHalf(s) - 4f)), 15f, length, 0.35f, 0.7f, -i * 0.75f + (side > 0 ? 0f : 0.5f), 2f);
            }

            // Les pinces et les tiges des yeux partent de dessous la tête.
            AnomaTube(p, new[] { W3(188f, 9f, 8.5f), W3(204f, 15f, 8f), W3(221f, 19f, 7f), W3(238f, 17f, 5.8f), W3(250f, 9f, 4.5f), W3(254f, -1f, 3.2f), W3(250f, -8f, 1.6f) }, shell, bright, true, -1f);
            Swing(p, "Pince", AnomaAt(188f, 9f), 17f, 75f, 1f, 0.9f, 0f, 1f);
            AnomaTube(p, new[] { W3(188f, -9f, 8.5f), W3(202f, -18f, 8f), W3(216f, -27f, 7f), W3(232f, -32f, 5.8f), W3(246f, -30f, 4.5f), W3(254f, -22f, 3.2f), W3(254f, -14f, 1.6f) }, shell, bright, true, 1f);
            Swing(p, "Pince", AnomaAt(188f, -9f), 17f, 75f, 1f, 0.9f, 2.6f, 1f);
            AnomaTube(p, new[] { W3(176f, 15f, 5f), W3(183f, 25f, 4f), W3(188f, 33f, 4.6f) }, shell, bright, false, 0f);
            Swing(p, "Tige", AnomaAt(176f, 15f), 11f, 26f, 0.2f, 0f, 1f, 0.5f);
            AnomaTube(p, new[] { W3(176f, -15f, 5f), W3(182f, -26f, 4f), W3(186f, -35f, 4.6f) }, shell, bright, false, 0f);
            Swing(p, "Tige", AnomaAt(176f, -15f), 11f, 26f, 0.2f, 0f, 2.2f, 0.5f);

            AnomaBody(p, shell, bright, pale, deep, ink);
            Still(p, "Corps");
            AnomaEye(p, AnomaAt(190f, 38f), 8.2f);
            Swing(p, "Oeil", AnomaAt(176f, 15f), 11f, 26f, 0.2f, 0f, 1f, 0.5f);
            AnomaEye(p, AnomaAt(188f, -40f), 8.8f);
            Swing(p, "Oeil", AnomaAt(176f, -15f), 11f, 26f, 0.2f, 0f, 2.2f, 0.5f);
            Body(p, 175f, 6f, 1f, 2.5f, 0f, C(44, 10, 20), 0.6f);
            PixelArt.SelectiveOutline(p, C(44, 10, 20), 0.6f);
            return p;
        }

        private static Vector3 W3(float s, float n, float half)
        {
            Vector2 at = AnomaAt(s, n);
            return new Vector3(at.x, at.y, half);
        }

        private static void AnomaBody(Color[,] p, Color shell, Color bright, Color pale, Color deep, Color ink)
        {
            for (int x = 0; x < AnomaWidth; x++)
            for (int y = 0; y < AnomaHeight; y++)
            {
                Vector2 q = AnomaLocal(x, y);
                if (q.x < 36f || q.x > 199f) continue;
                float half = AnomaHalf(q.x), v = q.y / half;
                bool head = q.x > 161f - v * v * 7f;
                // Le bord des plaques déborde un peu : contour en dents douces.
                float ring = (160f - q.x - v * v * 7f) / Mathf.Lerp(10.4f, 7.4f, Mathf.InverseLerp(150f, 40f, q.x));
                float frac = Mathf.Repeat(ring, 1f);
                if (Mathf.Abs(v) > (head ? 1f : 0.97f + 0.06f * Mathf.Sin(frac * Mathf.PI))) continue;

                float blot = Mathf.PerlinNoise(x * 0.11f + 5f, y * 0.11f) - 0.5f, fine = Mathf.PerlinNoise(x * 0.42f, y * 0.42f + 7f) - 0.5f;
                Color c = Color.Lerp(shell, bright, Mathf.Clamp01(0.35f + blot * 0.9f + fine * 0.5f));
                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                float light = 0.52f + 0.58f * Mathf.Clamp01(v * 0.5f + round * 0.82f);
                if (head)
                {
                    // Le bouclier de la tête : bombé, grenu, une gouttière de chaque côté.
                    float front = Mathf.InverseLerp(199f, 178f, q.x);
                    light *= Mathf.Lerp(0.78f, 1.06f, front);
                    if (Mathf.Abs(Mathf.Abs(v) - 0.58f - (q.x - 170f) * 0.004f) < 0.05f && q.x < 190f) light *= 0.74f;
                    if (Mathf.Abs(v - 0.3f) < 0.14f && q.x < 188f) light += 0.13f;
                    if (q.x - 161f + v * v * 7f < 1.6f) light *= 0.62f;
                }
                else
                {
                    // Chaque plaque sort de dessous la précédente : ombre devant, lèvre claire puis trait sombre derrière.
                    light *= Mathf.Lerp(0.74f, 1.08f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.55f, frac)));
                    if (frac > 0.78f && frac < 0.92f) light += 0.2f;
                    if (frac > 0.93f) c = Color.Lerp(c, ink, 0.6f);
                    // Trois lobes : un dos central, deux flancs, séparés par des sillons.
                    if (Mathf.Abs(Mathf.Abs(v) - 0.46f) < 0.045f) light *= 0.72f;
                    if (Mathf.Abs(v - 0.2f) < 0.1f) light += 0.08f;
                    float knob = new Vector2((frac - 0.55f) * 9f, (Mathf.Abs(v) - 0.72f) * half).magnitude;
                    if (knob < 1.7f) c = Color.Lerp(c, pale, knob < 1f ? 0.75f : 0.4f);
                }

                c = Shade(c, light);
                if (v < -0.55f) c = Color.Lerp(c, deep, Mathf.InverseLerp(-0.55f, -1f, v) * 0.5f);
                float grain = Hash(x, y, 101);
                if (grain > 0.88f) c = Darker(c, 0.84f); else if (grain < 0.07f) c = Color.Lerp(c, pale, 0.35f);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        /// <summary>Une rame en feuille : nervures parallèles, bord d'attaque clair, pâle et un peu translucide au bout.</summary>
        private static void AnomaBlade(Color[,] p, float s, float n, int side, float back, float length, float width, Color root, Color tip, Color ink, int seed)
        {
            float a = back * Mathf.Deg2Rad;
            var way = new Vector2(-Mathf.Sin(a), side * Mathf.Cos(a));
            var ahead = new Vector2(Mathf.Cos(a), side * Mathf.Sin(a));
            for (int pass = 0; pass < 2; pass++)
            for (int x = 0; x < AnomaWidth; x++)
            for (int y = 0; y < AnomaHeight; y++)
            {
                Vector2 q = AnomaLocal(pass == 0 ? x - 1.5f : x, pass == 0 ? y + 2.5f : y) - new Vector2(s, n);
                float k = Vector2.Dot(q, way) / length, w = Vector2.Dot(q, ahead);
                if (k < 0f || k > 1f) continue;
                w += Mathf.Sin(k * Mathf.PI * 0.9f) * length * 0.09f - k * k * 2f;   // la lame se courbe vers l'arrière
                float half = width * 0.5f * Mathf.Pow(Mathf.Sin(Mathf.Pow(Mathf.Lerp(0.16f, 1f, k), 0.85f) * Mathf.PI), 0.62f) + 0.2f;
                float v = w / half;
                if (Mathf.Abs(v) > 1f) continue;
                if (pass == 0)
                {
                    if (p[x, y].a > 0.5f) p[x, y] = Darker(p[x, y], 0.62f);
                    continue;
                }

                float cloud = Mathf.PerlinNoise(x * 0.13f + seed, y * 0.13f) - 0.5f;
                Color c = Color.Lerp(root, tip, Mathf.Clamp01(Mathf.SmoothStep(0f, 1f, k * 1.15f - 0.08f) + cloud * 0.35f));
                c = Shade(c, 0.84f + 0.2f * Mathf.Sqrt(1f - v * v) + 0.12f * v);
                if (Mathf.Repeat(v * 2.4f + k * 0.6f, 1f) < 0.2f && k < 0.93f) c = Color.Lerp(c, Darker(root, 0.85f), 0.42f);
                if (v > 0.8f) c = Color.Lerp(c, C(255, 226, 186), 0.5f);
                else if (v < -0.82f) c = Color.Lerp(c, ink, 0.28f);
                if (k > 0.9f) c = Color.Lerp(c, shadeTip, 0.35f);
                if (k < 0.16f) c = Darker(c, 0.72f);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static readonly Color shadeTip = C(214, 120, 84);

        /// <summary>Un membre en tube le long d'une courbe. Les pinces sont annelées, avec des piquants en fourche du côté <paramref name="inner"/>.</summary>
        private static void AnomaTube(Color[,] p, Vector3[] line, Color dark, Color bright, bool claw, float inner)
        {
            List<SpinePoint> spine = Spine(line);
            Color thorn = C(252, 214, 164), ink = C(54, 14, 22);
            if (claw)
            {
                int index = 0;
                for (float at = 14f; at < spine[spine.Count - 1].Length - 3f; at += 5.6f, index++)
                {
                    SpinePoint q = spine.Find(o => o.Length >= at);
                    Vector2 up = new Vector2(-q.Along.y, q.Along.x) * inner;
                    float size = (index % 2 == 0 ? 11f : 6.5f) * Mathf.Lerp(1f, 0.45f, at / spine[spine.Count - 1].Length);
                    Vector2 foot = q.At + up * (q.Half - 1f), end = foot + up * size + q.Along * size * 0.35f;
                    for (float t = 0f; t <= 1f; t += 0.04f)
                    {
                        Vector2 b = Vector2.Lerp(foot, end, t);
                        Color c = Color.Lerp(bright, thorn, t);
                        Dot(p, b, c);
                        if (t < 0.65f) Dot(p, b - q.Along * 0.9f, Darker(c, 0.75f));
                    }

                    if (index % 2 == 0) Line(p, Vector2.Lerp(foot, end, 0.5f), Vector2.Lerp(foot, end, 0.5f) + up * 2.6f - q.Along * 2.4f, thorn);
                }
            }

            for (int x = 0; x < p.GetLength(0); x++)
            for (int y = 0; y < p.GetLength(1); y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                float light = 0.6f + 0.55f * Mathf.Clamp01(up.x * -0.35f + up.y * 0.55f + Mathf.Sqrt(Mathf.Max(0f, 1f - v * v)) * 0.75f);
                Color c = Color.Lerp(dark, bright, Mathf.Clamp01(0.4f + (Mathf.PerlinNoise(x * 0.2f, y * 0.2f) - 0.5f) * 1.2f));
                if (claw)
                {
                    float ring = Mathf.Repeat((at.Length + v * v * 2f) / 5.6f, 1f);
                    if (ring < 0.2f) c = Color.Lerp(c, ink, 0.6f);
                    else if (ring < 0.45f) light += 0.16f;
                    if (v * inner > 0.45f) c = Color.Lerp(c, thorn, 0.35f);
                }

                c = Shade(c, light);
                if (Hash(x, y, 102) > 0.9f) c = Darker(c, 0.85f);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        /// <summary>Un gros œil noir et luisant, à facettes : reflet de ciel en haut à gauche, lueur en bas.</summary>
        private static void AnomaEye(Color[,] p, Vector2 at, float r)
        {
            for (int x = (int)(at.x - r) - 1; x <= at.x + r + 1; x++)
            for (int y = (int)(at.y - r) - 1; y <= at.y + r + 1; y++)
            {
                var d = new Vector2(x - at.x, y - at.y) / r;
                if (d.sqrMagnitude > 1f) continue;
                float z = Mathf.Sqrt(1f - d.sqrMagnitude);
                Color c = Color.Lerp(C(8, 10, 20), C(44, 58, 92), Mathf.Clamp01(d.x * -0.45f + d.y * 0.5f + z * 0.35f));
                if ((x + y / 2 * 1) % 2 == 0 && y % 2 == 0) c = Shade(c, 1.35f);
                if (d.y < -0.45f && z < 0.65f) c = Color.Lerp(c, C(120, 60, 70), 0.45f);
                if (Oval(d, -0.34f, 0.4f, 0.3f, 0.2f)) c = C(214, 232, 244);
                else if (Oval(d, 0.3f, 0.52f, 0.12f, 0.1f)) c = C(140, 168, 196);
                c.a = 1f;
                p[x, y] = c;
            }
        }
    }
}
