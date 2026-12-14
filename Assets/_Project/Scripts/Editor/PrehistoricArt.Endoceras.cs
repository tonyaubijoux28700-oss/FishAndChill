using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'Endoceras, céphalopode géant de l'Ordovicien : une longue coquille droite et annelée, comme une corne, d'où sortent
    /// une tête charnue au gros oeil et une gerbe de bras souples à ventouses.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string EndocerasId = "endoceras-proteiforme";
        private const int EndoWidth = 356;
        private const int EndoHeight = 210;
        private const float EndoMouth = 226f;

        private static readonly Vector2 EndoTip = new Vector2(10f, 194f);
        private static readonly Vector2 EndoAxis = new Vector2(Mathf.Cos(24f * Mathf.Deg2Rad), -Mathf.Sin(24f * Mathf.Deg2Rad));
        private static readonly Vector2 EndoUp = new Vector2(-EndoAxis.y, EndoAxis.x);

        // Repère de la bête : s le long de la coquille (0 à la pointe, EndoMouth à l'ouverture), n en travers.
        private static Vector2 EndoAt(float s, float n) => EndoTip + EndoAxis * s + EndoUp * n;

        private static Vector2 EndoLocal(float x, float y)
        {
            Vector2 d = new Vector2(x, y) - EndoTip;
            return new Vector2(Vector2.Dot(d, EndoAxis), Vector2.Dot(d, EndoUp));
        }

        private static float EndoHalf(float s) => Curve(s, 0f, 0.8f, 40f, 5.2f, 90f, 10.6f, 150f, 17f, 200f, 22.4f, 226f, 25f, 236f, 25.4f);

        // Anneaux et ouverture sont vus un peu de face : ils se creusent vers la pointe.
        private static float EndoBow(float s, float n)
        {
            float t = Mathf.Clamp(n / EndoHalf(s), -1f, 1f);
            return EndoHalf(s) * 0.3f * Mathf.Sqrt(1f - t * t);
        }

        private static float EndoHeadTop(float s) => Curve(s, 208f, 18f, 222f, 20f, 236f, 22.5f, 248f, 21f, 258f, 16f, 266f, 11f, 272f, 4f);
        private static float EndoHeadLow(float s) => Curve(s, 208f, -19f, 226f, -20f, 244f, -18f, 258f, -14f, 266f, -10f, 272f, -3f);

        private static Color[,] Endoceras()
        {
            var p = new Color[EndoWidth, EndoHeight];
            Color flesh = C(222, 138, 102), ink = C(58, 28, 30);

            // Bras du fond : attache (n), direction de départ, longueur, enroulement du bout.
            EndoArm(p, 0, 9f, 24f, 78f, 150f, 0.4f, 4.4f, Darker(flesh, 0.72f), ink, false);
            EndoArm(p, 1, 5f, -6f, 92f, -170f, 2.1f, 4.6f, Darker(flesh, 0.7f), ink, false);
            EndoArm(p, 2, -5f, -46f, 84f, 190f, 1.2f, 4.6f, Darker(flesh, 0.7f), ink, false);
            EndoArm(p, 3, -10f, -84f, 62f, -150f, 3f, 4.2f, Darker(flesh, 0.74f), ink, false);

            EndoOpening(p, ink);
            EndoFunnel(p, flesh, ink);
            EndoHead(p, flesh, ink);
            EndoShell(p, false, Vector2.zero);
            EndoEye(p, flesh, ink);

            EndoArm(p, 4, 10f, 6f, 92f, 210f, 5.2f, 5f, flesh, ink, true);
            EndoArm(p, 5, -11f, -66f, 72f, -210f, 0.2f, 5f, flesh, ink, true);
            EndoArm(p, 6, 5f, -15f, 104f, -200f, 3.6f, 5.4f, Shade(flesh, 1.03f), ink, true);
            EndoArm(p, 7, -6f, -50f, 92f, -190f, 4.4f, 5.4f, Shade(flesh, 0.98f), ink, true);
            EndoArm(p, 8, 0f, -33f, 96f, 220f, 1.9f, 5.6f, Shade(flesh, 1.05f), ink, true);

            Body(p, 180f, 0f, 0f, 0f, 0f, C(22, 14, 18), 0.6f);
            PixelArt.SelectiveOutline(p, C(22, 14, 18), 0.6f);
            return p;
        }

        // =====================================================================
        // La coquille
        // =====================================================================

        /// <summary>La gueule de la coquille, vue un peu de face : un fond noir et la lèvre de l'autre côté.</summary>
        private static void EndoOpening(Color[,] p, Color ink)
        {
            Color lip = C(206, 194, 146);
            for (int x = 190; x < 250; x++)
            for (int y = 50; y < 145; y++)
            {
                Vector2 q = EndoLocal(x, y);
                float h = EndoHalf(EndoMouth), t = q.y / h;
                if (Mathf.Abs(t) > 1f || q.x < EndoMouth - 12f) continue;
                float far = EndoMouth + h * 0.3f * Mathf.Sqrt(1f - t * t) - q.x;
                if (far < 0f) continue;
                p[x, y] = far < 1.2f || Mathf.Abs(t) > 0.95f ? Shade(lip, 1.1f) : far < 3f ? Darker(lip, 0.75f) : ink;
            }
        }

        /// <summary>Le cône annelé : bourrelets serrés, grandes bandes irrégulières, stries de croissance, usure et quelques hôtes.</summary>
        private static void EndoShell(Color[,] p, bool fossil, Vector2 shift)
        {
            Color light = fossil ? Shade(BoneLight, 1.35f) : C(232, 220, 170);
            Color mid = fossil ? BoneColor : C(190, 172, 120);
            Color dark = fossil ? Darker(BoneColor, 0.6f) : C(86, 84, 62);
            Color band = fossil ? Darker(BoneColor, 0.75f) : C(138, 92, 62);
            int w = p.GetLength(0), h = p.GetLength(1);
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                Vector2 q = EndoLocal(x - shift.x, y - shift.y);
                if (q.x < 0f || q.x > EndoMouth) continue;
                float half = EndoHalf(q.x), t = q.y / half;
                if (Mathf.Abs(t) > 1f) continue;
                float along = q.x + EndoBow(q.x, q.y);
                if (along > EndoMouth) continue;
                if (fossil && !OnSlab(p, x, y)) continue;

                // Les anneaux s'élargissent avec la coquille.
                float count = Mathf.Log(along + 46f) * 17f, ring = Mathf.Repeat(count, 1f);
                float cloud = Mathf.PerlinNoise(along * 0.05f + 3f, t * 1.6f + 9f), grain = Mathf.PerlinNoise(x * 0.31f, y * 0.31f + 40f) - 0.5f;

                // La rondeur : éclairée en haut, ombre en dessous, un reflet de l'eau tout en bas.
                float tone = 0.5f + 0.42f * Mathf.Cos((t - 0.42f) * 1.75f) - 0.12f;
                if (t < -0.86f) tone += 0.16f;
                tone += (ring < 0.3f ? 0.1f : ring > 0.78f ? -0.2f : 0f) + grain * 0.16f;
                Color c = tone < 0.5f ? Color.Lerp(dark, mid, Mathf.InverseLerp(0.02f, 0.5f, tone)) : Color.Lerp(mid, light, Mathf.InverseLerp(0.5f, 0.95f, tone));

                // Une bande sur deux, plus sombre, effilochée sur le flanc.
                float wave = Mathf.Sin(count * Mathf.PI * 0.667f + (cloud - 0.5f) * 1.6f);
                float stain = Mathf.InverseLerp(0.1f, 0.6f, wave + grain * 0.9f) * (0.46f + 0.34f * cloud);
                if (stain > 0f) c = Color.Lerp(c, Shade(band, 0.55f + tone * 0.75f), stain);

                // Stries de croissance, dans le sens des anneaux, et fines rides en long.
                if (Mathf.Repeat(count * 4f + grain, 1f) < 0.2f && half > 9f) c = Darker(c, 0.9f);
                if (Mathf.Abs(Mathf.PerlinNoise(along * 0.035f + 20f, t * 9f + 5f) - 0.5f) < 0.02f) c = Darker(c, 0.82f);
                if (ring > 0.9f) c = Darker(c, 0.66f);
                else if (ring < 0.12f && t > -0.3f) c = Shade(c, 1.12f);
                if (Hash(x, y, 211) > 0.965f) c = Darker(c, 0.82f);

                // La pointe, usée ; la lèvre, épaisse et claire, avec ses ébréchures.
                if (q.x < 34f) c = Color.Lerp(c, Darker(dark, 0.95f), Mathf.InverseLerp(34f, 4f, q.x + grain * 20f) * 0.55f);
                float lip = EndoMouth - along;
                if (lip < 2.4f) c = Shade(light, 0.72f + tone * 0.36f);
                else if (lip < 4f) c = Darker(c, 0.7f);
                if (lip < 2.6f && Mathf.PerlinNoise(q.y * 0.35f, 4f) > 0.7f) c = Darker(c, 0.7f);
                if (!fossil && Mathf.PerlinNoise(x * 0.12f + 31f, y * 0.16f + 12f) > 0.74f) c = Color.Lerp(c, C(94, 102, 62), 0.45f);
                c.a = 1f;
                p[x, y] = c;
            }

            if (fossil) return;

            // Quelques petits coquillages accrochés sur le dessus.
            foreach (Vector2 at in new[] { EndoAt(128f, 8f), EndoAt(133f, 4f), EndoAt(124f, 3f), EndoAt(180f, -9f), EndoAt(186f, -12f), EndoAt(78f, 2f) })
            {
                Disc(p, at.x, at.y, 2.6f, Darker(dark, 0.8f));
                Disc(p, at.x - 0.3f, at.y + 0.4f, 1.9f, C(206, 202, 184));
                Dot(p, at, C(60, 50, 46));
            }

            Still(p, "Coquille");
        }

        // =====================================================================
        // La tête et les bras
        // =====================================================================

        private static void EndoHead(Color[,] p, Color flesh, Color ink)
        {
            Color light = Shade(flesh, 1.24f), dark = Darker(flesh, 0.62f);
            for (int x = 190; x < 270; x++)
            for (int y = 40; y < 145; y++)
            {
                Vector2 q = EndoLocal(x, y);
                if (q.x < 208f || q.x > 272f) continue;
                float top = EndoHeadTop(q.x), low = EndoHeadLow(q.x);
                if (q.y > top || q.y < low) continue;
                float t = Mathf.InverseLerp(low, top, q.y), edge = Mathf.Min(top - q.y, q.y - low);
                float cloud = Mathf.PerlinNoise(x * 0.1f + 8f, y * 0.1f + 3f), grain = Mathf.PerlinNoise(x * 0.34f, y * 0.34f + 17f) - 0.5f;
                float tone = 0.3f + 0.62f * Mathf.Sin(Mathf.Clamp01(t * 0.82f + 0.06f) * Mathf.PI * 0.62f) + (cloud - 0.5f) * 0.34f + grain * 0.2f;
                Color c = tone < 0.6f ? Color.Lerp(dark, flesh, Mathf.InverseLerp(0.2f, 0.6f, tone)) : Color.Lerp(flesh, light, Mathf.InverseLerp(0.6f, 0.98f, tone));

                // Le capuchon bombé, au-dessus de l'oeil : un pli le sépare de la joue.
                float fold = q.y - Curve(q.x, 208f, 3f, 226f, 6f, 238f, 11f, 250f, 12.5f, 262f, 8f);
                if (q.x < 262f && Mathf.Abs(fold) < 0.8f) c = Darker(c, 0.6f);
                else if (q.x < 262f && fold > 0f && fold < 2.2f) c = Shade(c, 1.1f);
                if (fold > 1f && Mathf.PerlinNoise(x * 0.22f + 60f, y * 0.22f) > 0.6f) c = Color.Lerp(c, dark, 0.4f);

                // Peau à verrues et taches de pigment.
                float wart = Hash(x, y, 77);
                if (wart > 0.95f) c = Shade(c, 1.16f); else if (wart < 0.06f) c = Darker(c, 0.78f);
                if (edge < 1.2f) c = q.y > 0f ? Shade(c, 1.1f) : Color.Lerp(c, ink, 0.4f);

                // L'ombre de la coquille sur la chair qui en sort.
                float shadow = Mathf.InverseLerp(15f, 0f, q.x - (EndoMouth - EndoBow(EndoMouth, q.y)));
                c = Color.Lerp(c, ink, shadow * 0.62f);
                c.a = 1f;
                p[x, y] = c;
            }

            Still(p, "Tête");
        }

        /// <summary>L'entonnoir, sous la tête : c'est en crachant l'eau par là qu'il avance.</summary>
        private static void EndoFunnel(Color[,] p, Color flesh, Color ink)
        {
            Vector2 a = EndoAt(232f, -17f), b = EndoAt(251f, -25f), d = (b - a).normalized, n = new Vector2(-d.y, d.x);
            float length = Vector2.Distance(a, b);
            for (float k = 0f; k <= length; k += 0.4f)
            {
                float r = Mathf.Lerp(8f, 4.6f, k / length);
                for (float s = -r; s <= r; s += 0.4f)
                {
                    Color c = Shade(flesh, 0.72f + 0.3f * s / r);
                    if (Mathf.Abs(s) > r - 1f || k > length - 1f) c = Darker(flesh, 0.5f);
                    if (k > length - 3.4f && Mathf.Abs(s) < r - 1.4f) c = ink;
                    Dot(p, a + d * k + n * s, c);
                }
            }

            Swing(p, "Entonnoir", a, 7f, length, 0.5f, 0.6f, 1f, 0.5f);
        }

        private static void EndoEye(Color[,] p, Color flesh, Color ink)
        {
            Vector2 e = EndoAt(244f, 2f);
            e = new Vector2(Mathf.Round(e.x), Mathf.Round(e.y));
            for (int x = -13; x <= 13; x++)
            for (int y = -13; y <= 13; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x);
                if (r > 11.6f) continue;
                float lit = (y - x * 0.5f) / Mathf.Max(1f, r);
                Color c;
                if (r > 10.4f) c = Darker(flesh, 0.55f);
                else if (r > 7.6f) c = Shade(flesh, (r > 9f ? 1.02f : 1.16f) + lit * 0.2f);
                else if (r > 6.7f) c = ink;
                else
                {
                    c = Color.Lerp(C(250, 214, 108), C(184, 104, 30), Mathf.InverseLerp(1.5f, 6.7f, r - lit * 0.8f));
                    if (Mathf.Sin(a * 11f) > 0.72f && r > 3f) c = Darker(c, 0.84f);
                    if (y > 3.6f) c = Darker(c, 0.7f);
                }

                c.a = 1f;
                p[(int)e.x + x, (int)e.y + y] = c;
            }

            Still(p, "Oeil");

            // Une pupille en W, comme ses cousins.
            for (int x = -4; x <= 4; x++)
            {
                int y = Mathf.Abs(Mathf.Abs(x) - 2) - 1;
                for (int k = -1; k <= 1; k++) p[(int)e.x + x, (int)e.y - y + k] = C(16, 10, 12);
            }

            Dot(p, e + new Vector2(-3f, 3f), Color.white);
            Dot(p, e + new Vector2(-2f, 3f), Color.white);
            EyeMoves(p, e, 7.4f, 7.4f, flesh);
        }

        private static void EndoArm(Color[,] p, int index, float from, float heading, float length, float curl, float phase, float thick, Color flesh, Color ink, bool near) =>
            SuckerArm(p, index, EndoAt(near ? 263f : 260f, from), heading, length, curl, phase, thick, flesh, ink, near);

        /// <summary>Un bras de céphalopode : il part de la bouche, ondule, s'affine et s'enroule au bout ; ventouses claires du côté intérieur.</summary>
        private static void SuckerArm(Color[,] p, int index, Vector2 start, float heading, float length, float curl, float phase, float thick, Color flesh, Color ink, bool near, bool melt = false)
        {
            Vector2 q = start;
            const float step = 0.35f;
            int count = Mathf.CeilToInt(length / step);
            var path = new Vector2[count + 1];
            var way = new Vector2[count + 1];
            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count;
                float a = (heading + 20f * Mathf.Sin(t * 5.4f + phase) - 20f * Mathf.Sin(phase) + curl * Mathf.Pow(t, 2.8f)) * Mathf.Deg2Rad;
                way[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                path[i] = q;
                q += way[i] * step;
            }

            float Radius(float t) => Mathf.Lerp(thick, 1.05f, Mathf.Pow(t, 0.8f));
            Color edge = Color.Lerp(ink, flesh, 0.02f * (index + 1));
            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count;
                if (t > 0.1f) Disc(p, path[i].x, path[i].y, Radius(t) + 0.9f, edge);
            }

            float inner = Mathf.Sign(curl);
            Color light = Shade(flesh, 1.26f), dark = Darker(flesh, 0.6f), sucker = Color.Lerp(light, C(255, 236, 214), 0.6f);
            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count, r = Radius(t), along = i * step;
                var n = new Vector2(-way[i].y, way[i].x);
                for (float s = -r; s <= r; s += 0.35f)
                {
                    float u = s / r, lit = u * n.y * 0.8f - u * n.x * 0.35f;
                    int x = Mathf.RoundToInt(path[i].x + n.x * s), y = Mathf.RoundToInt(path[i].y + n.y * s);
                    float tone = lit + (Mathf.PerlinNoise(x * 0.27f + index * 9f, y * 0.27f) - 0.5f) * 0.5f;
                    Color c = tone < 0f ? Color.Lerp(flesh, dark, -tone * 1.15f) : Color.Lerp(flesh, light, tone * 1.2f);
                    // Marbrures en travers, plus fortes vers le bout.
                    if (Mathf.PerlinNoise(along * 0.19f + index * 5f, 2f) > 0.56f && u * inner < 0.3f) c = Color.Lerp(c, dark, 0.2f + 0.3f * t);
                    // Attache fondue dans la peau de la tête.
                    if (melt && along < 15f && x >= 0 && y >= 0 && x < p.GetLength(0) && y < p.GetLength(1) && p[x, y].a > 0.5f)
                        c = Color.Lerp(p[x, y], c, 0.12f + 0.06f * along);
                    c.a = 1f;
                    PixelArt.Set(p, x, y, c);
                }
            }

            // Deux rangs de ventouses en creux, qui rapetissent.
            float next = 13f;
            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count, r = Radius(t);
                if (i * step < next || r < 1.7f) continue;
                next += Mathf.Max(2.6f, r * 1.25f);
                var n = new Vector2(-way[i].y, way[i].x);
                Vector2 at = path[i] + n * (inner * r * 0.58f);
                Color shown = near ? sucker : Darker(sucker, 0.72f);
                if (r > 3f)
                {
                    Disc(p, at.x, at.y, 1.5f, dark);
                    Disc(p, at.x, at.y, 1f, shown);
                }
                else Dot(p, at, shown);
            }

            Swing(p, "Bras", start, near ? 13f : 15f, length * 0.75f, 0.9f, 2.6f, index * 1.9f, 0.5f);
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>
        /// La coquille seule, à demi usée : au-dessus, ses anneaux ; en dessous, l'intérieur mis à nu, avec ses cloisons en
        /// arceaux et le gros tube (le siphon) qui la traversait.
        /// </summary>
        private static Color[,] EndocerasSlab()
        {
            const int width = 250, height = 210;
            Color[,] p = BlankSlab(width + Margin * 2, height + Margin * 2, 73);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            EndoShell(p, true, shift);
            Color calcite = C(0.80f, 0.68f, 0.50f), wall = Darker(BoneColor, 0.62f), tube = C(0.60f, 0.42f, 0.26f);
            for (int x = 0; x < p.GetLength(0); x++)
            for (int y = 0; y < p.GetLength(1); y++)
            {
                Vector2 q = EndoLocal(x - shift.x, y - shift.y);
                if (q.x < 14f || q.x > EndoMouth || !OnSlab(p, x, y)) continue;
                float half = EndoHalf(q.x), t = q.y / half;
                if (Mathf.Abs(t) > 1f || q.x + EndoBow(q.x, q.y) > EndoMouth) continue;

                // Le bord de la cassure, irrégulier ; la loge d'habitation (le dernier quart) est restée fermée.
                float worn = 0.3f + (Mathf.PerlinNoise(q.x * 0.07f, 3f) - 0.5f) * 0.8f - Mathf.InverseLerp(168f, 186f, q.x) * 1.8f;
                if (t > worn || t < -0.93f) continue;
                if (t > worn - 1.6f / half)
                {
                    p[x, y] = Darker(BoneColor, 0.45f);
                    continue;
                }

                float count = Mathf.Log(q.x - half * 0.5f * (1f - t * t) + 60f) * 15f, cell = Mathf.Repeat(count, 1f);
                float noise = Mathf.PerlinNoise(x * 0.2f, y * 0.2f + 50f);
                Color c = cell < 0.2f ? wall : cell < 0.34f ? Shade(calcite, 1.14f) : Color.Lerp(Darker(calcite, 0.72f), calcite, noise);
                if (t < -0.28f && t > -0.8f)
                {
                    float v = (t + 0.54f) / 0.26f;
                    c = Shade(tube, 1.12f - Mathf.Abs(v + 0.1f) * 0.4f + (noise - 0.5f) * 0.3f);
                    if (Mathf.Abs(v) > 0.84f) c = wall;
                    else if (Mathf.Repeat((q.x + Mathf.Abs(v) * half * 0.8f) * 0.11f, 1f) < 0.16f) c = Darker(c, 0.72f);
                }

                c.a = 1f;
                p[x, y] = c;
            }

            p = Rock(p, blank, width + height);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
