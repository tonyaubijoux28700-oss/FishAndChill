using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Nipponites, ammonite du Crétacé japonais : sa coquille est un tuyau côtelé qui se tord en noeud. Ivoire rayé de
    /// framboise, ombres bleu-violet ; une tête rose, des bras courts et deux longs tentacules terminés en palette.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string NipponitesId = "nipponites-mirabilis";
        private const int NippoWidth = 352;
        private const int NippoHeight = 226;
        private const float NippoTilt = -8f;
        private static readonly Vector2 NippoMouth = new Vector2(206f, 58f);

        // Le tuyau, de l'ouverture à la pointe : position, épaisseur, et rang de profondeur (grand : devant).
        private static readonly Vector4[] NippoPath =
        {
            new Vector4(206, 58, 22f, 3f),
            new Vector4(158, 56, 22f, 3f),
            new Vector4(108, 60, 21.5f, 2.6f),
            new Vector4(66, 84, 21f, 2.2f),
            new Vector4(50, 126, 20f, 2.2f),
            new Vector4(70, 168, 19f, 2.6f),
            new Vector4(112, 190, 18.5f, 3f),
            new Vector4(154, 180, 18f, 3f),
            new Vector4(174, 148, 17.2f, 2.4f),
            new Vector4(160, 114, 16.5f, 2.2f),
            new Vector4(126, 102, 15.8f, 1.8f),
            new Vector4(97, 120, 15f, 0.8f),
            new Vector4(106, 150, 14.2f, -0.6f),
            new Vector4(134, 172, 13.6f, -1.6f),
            new Vector4(172, 198, 13f, -1f),
            new Vector4(208, 190, 12.6f, 0.4f),
            new Vector4(227, 158, 12.2f, 1.4f),
            new Vector4(220, 122, 11.4f, 1.8f),
            new Vector4(196, 100, 10.2f, 2.6f),
            new Vector4(170, 97, 8.8f, 3.4f),
            new Vector4(154, 113, 7.4f, 3.8f),
            new Vector4(162, 132, 6f, 4f),
            new Vector4(180, 132, 4.6f, 4f),
            new Vector4(183, 117, 3f, 4.1f),
            new Vector4(173, 114, 1.6f, 4.2f),
        };

        private static Vector2 NippoAt(float s, float n)
        {
            float a = NippoTilt * Mathf.Deg2Rad;
            return NippoMouth + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * s + new Vector2(-Mathf.Sin(a), Mathf.Cos(a)) * n;
        }

        private static Vector2 NippoLocal(float x, float y)
        {
            float a = NippoTilt * Mathf.Deg2Rad;
            Vector2 d = new Vector2(x, y) - NippoMouth;
            return new Vector2(d.x * Mathf.Cos(a) + d.y * Mathf.Sin(a), -d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
        }

        private static float NippoBow(float n) => 7f * Mathf.Sqrt(Mathf.Max(0f, 1f - n * n / 484f));
        private static float NippoHeadTop(float s) => Curve(s, -14f, 16f, 0f, 18f, 14f, 20f, 26f, 18f, 37f, 13f, 46f, 8f, 51f, 3f);
        private static float NippoHeadLow(float s) => Curve(s, -14f, -17f, 4f, -18f, 20f, -16f, 34f, -12f, 46f, -8f, 51f, -2f);

        private static Color[,] Nipponites()
        {
            var p = new Color[NippoWidth, NippoHeight];
            Color flesh = C(216, 112, 112), ink = C(52, 18, 34);
            Color far = Darker(flesh, 0.7f);

            NippoTentacle(p, 0, NippoAt(40f, 4f), 22f, -52f, 84f, far, ink, false);
            SuckerArm(p, 1, NippoAt(39f, 7f), 34f, 58f, 120f, 0.6f, 4.2f, far, ink, false);
            SuckerArm(p, 2, NippoAt(40f, 1f), -2f, 66f, -150f, 2.4f, 4.2f, far, ink, false);
            SuckerArm(p, 3, NippoAt(38f, -8f), -78f, 46f, 140f, 1.5f, 4f, far, ink, false);

            NippoOpening(p, ink);
            NippoHead(p, flesh, ink);
            NippoShell(p, false, Vector2.zero);
            Still(p, "Coquille");
            NippoEye(p, flesh, ink);

            SuckerArm(p, 4, NippoAt(42f, 9f), 18f, 66f, 190f, 5f, 4.6f, flesh, ink, true);
            SuckerArm(p, 5, NippoAt(40f, -9f), -62f, 54f, -170f, 0.3f, 4.6f, flesh, ink, true);
            NippoTentacle(p, 6, NippoAt(43f, -3f), -34f, 46f, 96f, flesh, ink, true);
            SuckerArm(p, 7, NippoAt(43f, 4f), -4f, 70f, -180f, 3.4f, 4.8f, Shade(flesh, 1.04f), ink, true);
            SuckerArm(p, 8, NippoAt(42f, -5f), -40f, 60f, 170f, 4.6f, 4.8f, Shade(flesh, 0.97f), ink, true);
            SuckerArm(p, 9, NippoAt(43f, 0f), -22f, 64f, -200f, 1.9f, 5f, Shade(flesh, 1.06f), ink, true);

            Body(p, 150f, 0f, 0f, 0f, 0f, C(26, 14, 26), 0.58f);
            PixelArt.SelectiveOutline(p, C(26, 14, 26), 0.58f);
            return p;
        }

        // =====================================================================
        // La coquille nouée
        // =====================================================================

        private static Vector4 NippoPoint(float t)
        {
            int last = NippoPath.Length - 1, i = Mathf.Clamp(Mathf.FloorToInt(t), 0, last - 1);
            float k = t - i;
            Vector4 a = NippoPath[Mathf.Max(0, i - 1)], b = NippoPath[i], c = NippoPath[i + 1], d = NippoPath[Mathf.Min(last, i + 2)];
            return 0.5f * (2f * b + (c - a) * k + (2f * a - 5f * b + 4f * c - d) * (k * k) + (3f * b - a - 3f * c + d) * (k * k * k));
        }

        /// <summary>
        /// Le tuyau est balayé de l'ouverture à la pointe dans un tampon de profondeur : les boucles passent vraiment devant et
        /// derrière. La couleur vient ensuite, avec l'ombre portée d'une boucle sur celle d'en dessous.
        /// </summary>
        private static void NippoShell(Color[,] p, bool fossil, Vector2 shift)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            var depth = new float[w, h];
            var around = new float[w, h];
            var along = new float[w, h];
            var size = new float[w, h];
            var lights = new float[w, h];
            for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) depth[x, y] = -999f;

            float turn = 0f;
            Vector4 before = NippoPoint(0f);
            for (float t = 0.004f; t <= NippoPath.Length - 1; t += 0.006f)
            {
                Vector4 now = NippoPoint(t);
                var way = new Vector2(now.x - before.x, now.y - before.y);
                float r = Mathf.Max(0.8f, now.z);
                turn += way.magnitude / (r * 0.36f + 1.6f);
                before = now;
                way.Normalize();
                var n = new Vector2(-way.y, way.x);
                for (float s = -r; s <= r; s += 0.4f)
                {
                    float u = s / r, rise = Mathf.Sqrt(1f - u * u);
                    int x = Mathf.RoundToInt(now.x + n.x * s + shift.x), y = Mathf.RoundToInt(now.y + n.y * s + shift.y);
                    if (x < 0 || y < 0 || x >= w || y >= h) continue;
                    if (t < 1f)
                    {
                        Vector2 q = NippoLocal(x - shift.x, y - shift.y);
                        if (q.x > -NippoBow(q.y)) continue;
                    }

                    float z = now.w * 22f + rise * r * 0.5f;
                    if (z <= depth[x, y]) continue;
                    depth[x, y] = z;
                    around[x, y] = u;
                    along[x, y] = turn;
                    size[x, y] = r;
                    lights[x, y] = n.x * u * -0.42f + n.y * u * 0.62f + rise * 0.62f;
                }
            }

            Color ivory = fossil ? Shade(BoneLight, 1.4f) : C(236, 208, 184), rose = fossil ? BoneLight : C(206, 122, 122), berry = fossil ? BoneColor : C(142, 40, 66);
            Color violet = fossil ? Darker(BoneColor, 0.6f) : C(56, 66, 132), gap = fossil ? Darker(BoneColor, 0.36f) : C(34, 20, 46);
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (depth[x, y] < -900f || (fossil && !OnSlab(p, x, y))) continue;
                float u = around[x, y], a = along[x, y] + u * u * 0.5f, r = size[x, y];
                float grain = Mathf.PerlinNoise(x * 0.32f + 9f, y * 0.32f) - 0.5f, cloud = Mathf.PerlinNoise(a * 0.23f, u * 1.3f + 5f) - 0.5f;
                float tone = lights[x, y] + grain * 0.16f;

                // Une côte par tour de phase : crête éclairée, creux sombre.
                float rib = Mathf.Repeat(a, 1f);
                tone += 0.24f * Mathf.Sin(rib * Mathf.PI * 2f) - (rib > 0.8f ? 0.1f : 0f);

                // Rayures framboise en zigzag, dans le sens des côtes, qui se rejoignent par endroits.
                float stripe = Mathf.Sin(a * Mathf.PI * 0.9f + Mathf.Sin(u * 2.4f + a * 0.4f) * 0.5f + cloud * 4.4f);
                Color c = Color.Lerp(ivory, rose, Mathf.InverseLerp(-0.9f, 0.1f, stripe + grain * 0.9f) * 0.9f);
                c = Color.Lerp(c, berry, Mathf.InverseLerp(0.2f, 0.5f, stripe + grain * 0.7f) * 0.9f);

                // Le côté à l'ombre vire au bleu-violet.
                c = Color.Lerp(c, violet, Mathf.InverseLerp(0.52f, -0.2f, tone) * 0.78f);
                c = Shade(c, 0.56f + Mathf.Clamp(tone, -0.2f, 1.05f) * 0.56f);
                if (rib > 0.9f && r > 4f) c = Darker(c, 0.7f);
                if (tone > 0.98f) c = Color.Lerp(c, Color.white, 0.22f);
                if (Hash(x, y, 317) > 0.97f) c = Darker(c, 0.86f);

                // Ombre portée et trait sombre sous une boucle qui passe devant.
                float over = 0f;
                for (int k = 1; k <= 7; k++)
                {
                    int sx = x - k / 2, sy = y + k;
                    if (sx >= 0 && sy < h && depth[sx, sy] - depth[x, y] > 9f) over = Mathf.Max(over, 1f - k / 8f);
                }

                c = Color.Lerp(c, gap, over * 0.7f);
                bool edge = false;
                for (int k = 0; k < 4; k++)
                {
                    int sx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), sy = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                    if (sx >= 0 && sy >= 0 && sx < w && sy < h && depth[sx, sy] - depth[x, y] > 7f) edge = true;
                }

                if (edge) c = gap;

                // La lèvre de l'ouverture.
                Vector2 q = NippoLocal(x - shift.x, y - shift.y);
                float lip = -NippoBow(q.y) - q.x;
                if (along[x, y] < 5f && lip < 2.2f) c = Shade(ivory, 0.66f + lights[x, y] * 0.4f);
                else if (along[x, y] < 5f && lip < 3.6f) c = Darker(c, 0.68f);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static void NippoOpening(Color[,] p, Color ink)
        {
            for (int x = 190; x < 222; x++)
            for (int y = 30; y < 86; y++)
            {
                Vector2 q = NippoLocal(x, y);
                if (Mathf.Abs(q.y) > 21.6f || q.x < -12f) continue;
                float far = NippoBow(q.y) * 0.8f - q.x;
                if (far < 0f) continue;
                p[x, y] = far < 1.2f || Mathf.Abs(q.y) > 20.4f ? C(236, 206, 190) : far < 2.6f ? C(160, 110, 120) : ink;
            }
        }

        // =====================================================================
        // La tête et les tentacules
        // =====================================================================

        private static void NippoHead(Color[,] p, Color flesh, Color ink)
        {
            Color light = C(250, 196, 184), dark = C(140, 48, 70);
            for (int x = 188; x < 264; x++)
            for (int y = 24; y < 92; y++)
            {
                Vector2 q = NippoLocal(x, y);
                if (q.x < -13f || q.x > 51f) continue;
                float top = NippoHeadTop(q.x), low = NippoHeadLow(q.x);
                if (q.y > top || q.y < low) continue;
                float t = Mathf.InverseLerp(low, top, q.y), edge = Mathf.Min(top - q.y, q.y - low);
                float grain = Mathf.PerlinNoise(x * 0.36f, y * 0.36f + 23f) - 0.5f, cloud = Mathf.PerlinNoise(x * 0.11f + 2f, y * 0.11f + 40f) - 0.5f;
                float tone = 0.28f + 0.66f * Mathf.Sin(Mathf.Clamp01(t * 0.82f + 0.06f) * Mathf.PI * 0.62f) + cloud * 0.3f + grain * 0.26f;
                Color c = tone < 0.6f ? Color.Lerp(dark, flesh, Mathf.InverseLerp(0.14f, 0.6f, tone)) : Color.Lerp(flesh, light, Mathf.InverseLerp(0.6f, 0.96f, tone));

                // Petits points serrés rouges et clairs, comme une peau de poulpe.
                float dot = Hash(x, y, 53);
                if (dot > 0.9f) c = Shade(c, 1.2f); else if (dot < 0.11f) c = Color.Lerp(c, dark, 0.45f);
                float fold = q.y - Curve(q.x, -14f, 7f, 8f, 9f, 20f, 12f, 34f, 10f, 46f, 5f);
                if (Mathf.Abs(fold) < 0.7f) c = Color.Lerp(c, dark, 0.55f);
                if (edge < 1.2f) c = q.y > 0f ? Shade(c, 1.1f) : Color.Lerp(c, ink, 0.4f);
                c = Color.Lerp(c, ink, Mathf.InverseLerp(13f, 0f, q.x + NippoBow(q.y)) * 0.62f);
                c.a = 1f;
                p[x, y] = c;
            }

            Still(p, "Tête");
        }

        /// <summary>L'oeil en amande, à demi couvert par sa paupière.</summary>
        private static void NippoEye(Color[,] p, Color flesh, Color ink)
        {
            Vector2 e = NippoAt(22f, 1f);
            e = new Vector2(Mathf.Round(e.x), Mathf.Round(e.y));
            for (int x = -11; x <= 11; x++)
            for (int y = -9; y <= 9; y++)
            {
                float r = Mathf.Sqrt(x * x / 1.5f + y * y);
                if (r > 8f) continue;
                Color c = r > 7f ? Darker(flesh, 0.6f) : r > 5.2f ? Shade(flesh, 1.1f + y * 0.03f) : r > 4.4f ? ink
                    : Color.Lerp(C(252, 222, 132), C(196, 122, 48), Mathf.InverseLerp(0f, 4.4f, r - y * 0.2f));
                if (r <= 4.4f && y >= 3) c = Darker(c, 0.66f);
                c.a = 1f;
                p[(int)e.x + x, (int)e.y + y] = c;
            }

            Still(p, "Oeil");
            for (int x = -3; x <= 3; x++)
            for (int y = -1; y <= 1; y++)
                if (Mathf.Abs(x) < 3 || y == 0) p[(int)e.x + x, (int)e.y + y] = C(18, 10, 18);
            Dot(p, e + new Vector2(-2f, 2f), Color.white);
            Dot(p, e + new Vector2(-1f, 2f), Color.white);
            EyeMoves(p, e, 6f, 4.9f, flesh);
        }

        /// <summary>Un long tentacule de chasse, tout fin, avec sa palette à ventouses au bout.</summary>
        private static void NippoTentacle(Color[,] p, int index, Vector2 from, float heading, float bend, float length, Color flesh, Color ink, bool near)
        {
            const float step = 0.35f;
            Color edge = Color.Lerp(ink, flesh, 0.02f * (index + 1)), light = Shade(flesh, 1.28f), dark = Darker(flesh, 0.62f);
            int count = Mathf.CeilToInt(length / step);
            float Radius(float t) => t < 0.72f ? Mathf.Lerp(3f, 1.7f, t / 0.72f) : 0.7f + 5.4f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow((t - 0.72f) / 0.28f, 0.75f)), 0.8f) * (1f - 0.3f * (t - 0.72f) / 0.28f) + (t < 0.78f ? 1f - (t - 0.72f) / 0.06f : 0f);
            for (int pass = 0; pass < 3; pass++)
            {
                Vector2 q = from;
                float next = 0.76f;
                for (int i = 0; i <= count; i++)
                {
                    float t = i / (float)count, a = (heading + bend * t + 16f * Mathf.Sin(t * 5f + index)) * Mathf.Deg2Rad, r = Radius(t);
                    var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    var n = new Vector2(-way.y, way.x);
                    if (pass == 0 && t > 0.1f) Disc(p, q.x, q.y, r + 0.9f, edge);
                    if (pass == 1)
                        for (float s = -r; s <= r; s += 0.35f)
                        {
                            float lit = s / r * (n.y * 0.8f - n.x * 0.35f);
                            int x = Mathf.RoundToInt(q.x + n.x * s), y = Mathf.RoundToInt(q.y + n.y * s);
                            lit += (Mathf.PerlinNoise(x * 0.3f, y * 0.3f + index) - 0.5f) * 0.5f;
                            PixelArt.Set(p, x, y, lit < 0f ? Color.Lerp(flesh, dark, -lit) : Color.Lerp(flesh, light, lit));
                        }

                    if (pass == 2 && t > next && t < 0.96f && r > 2f)
                    {
                        next += 0.034f;
                        for (int k = -1; k <= 1; k += 2) Dot(p, q + n * (k * r * 0.42f - r * 0.1f), near ? C(255, 226, 214) : Darker(C(255, 226, 214), 0.74f));
                    }

                    q += way * step;
                }
            }

            Swing(p, "Tentacule", from, 12f, length * 0.8f, 0.9f, 2.2f, index * 1.7f, 0.5f);
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>Le noeud de pierre, seul : les parties molles ont disparu.</summary>
        private static Color[,] NipponitesSlab()
        {
            const int width = 256, height = 224;
            Color[,] p = BlankSlab(width + Margin * 2, height + Margin * 2, 87);
            var blank = (Color[,])p.Clone();
            NippoShell(p, true, new Vector2(Margin, Margin));
            p = Rock(p, blank, width + height);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
