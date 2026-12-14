using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Taniwhasaurus, mosasaure du Crétacé de Nouvelle-Zélande, et son fossile. Seule bête du lot au corps ondulant : tout
    /// est posé le long d'une ligne de dos courbe (position en long, hauteur entre ventre et dos), tête à droite.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string TaniwhasaurusId = "taniwhasaurus-oweni";
        private const int TaniWidth = 330;
        private const int TaniHeight = 168;
        private const float TaniGape = -31f;

        /// <summary>La ligne du corps, de la pointe de la queue à la nuque : position, demi-épaisseur.</summary>
        private static readonly Vector3[] TaniLine =
        {
            new Vector3(14f, 50f, 1.5f), new Vector3(34f, 43f, 4f), new Vector3(58f, 40f, 6.5f), new Vector3(84f, 46f, 9.5f),
            new Vector3(110f, 60f, 13f), new Vector3(136f, 77f, 17.5f), new Vector3(162f, 89f, 20.5f), new Vector3(188f, 94.5f, 21.5f),
            new Vector3(210f, 100f, 20f), new Vector3(228f, 105f, 18.5f), new Vector3(240f, 108.5f, 17.5f), new Vector3(249f, 111f, 16.5f),
        };

        private static readonly Vector2 TaniJaw = new Vector2(261f, 105f);
        private const float TaniTilt = 0f;
        private const float TaniHeadScale = 1.14f;

        private struct SpinePoint
        {
            public Vector2 At;
            public Vector2 Along;
            public float Half;
            public float Length;
        }

        private static List<SpinePoint> TaniSpine() => Spine(TaniLine);

        /// <summary>Lisse une ligne de corps (position, demi-épaisseur) en points serrés, avec leur direction et leur distance à la queue.</summary>
        private static List<SpinePoint> Spine(Vector3[] line)
        {
            var result = new List<SpinePoint>();
            float length = 0f;
            for (int i = 0; i + 1 < line.Length; i++)
            {
                Vector3 a = line[Mathf.Max(0, i - 1)], b = line[i], c = line[i + 1], d = line[Mathf.Min(line.Length - 1, i + 2)];
                for (int k = 0; k < 40; k++)
                {
                    float t = k / 40f;
                    Vector3 q = 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t);
                    if (result.Count > 0) length += Vector2.Distance(result[result.Count - 1].At, q);
                    result.Add(new SpinePoint { At = q, Half = q.z, Length = length });
                }
            }

            for (int i = 0; i < result.Count; i++)
            {
                SpinePoint p = result[i];
                p.Along = (result[Mathf.Min(result.Count - 1, i + 1)].At - result[Mathf.Max(0, i - 1)].At).normalized;
                result[i] = p;
            }

            return result;
        }

        /// <summary>Un point de la tête : <paramref name="u"/> vers le museau, <paramref name="v"/> vers le haut, depuis l'angle des mâchoires.</summary>
        private static Vector2 TaniHead(float u, float v, float turn = 0f)
        {
            float a = (TaniTilt + turn) * Mathf.Deg2Rad;
            u *= TaniHeadScale;
            v *= TaniHeadScale;
            return TaniJaw + new Vector2(u * Mathf.Cos(a) - v * Mathf.Sin(a), u * Mathf.Sin(a) + v * Mathf.Cos(a));
        }

        private static Vector2 TaniLocal(float x, float y, float turn = 0f)
        {
            float a = (TaniTilt + turn) * Mathf.Deg2Rad;
            Vector2 d = (new Vector2(x, y) - TaniJaw) / TaniHeadScale;
            return new Vector2(d.x * Mathf.Cos(a) + d.y * Mathf.Sin(a), -d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
        }

        internal static float Curve(float u, params float[] points)
        {
            for (int i = 0; i + 3 < points.Length; i += 2)
                if (u <= points[i + 2]) return Mathf.Lerp(points[i + 1], points[i + 3], Mathf.InverseLerp(points[i], points[i + 2], u));
            return points[points.Length - 1];
        }

        // Profils de la tête : grand coin triangulaire, haut à la nuque, qui file droit jusqu'à un museau pointu.
        private static float SkullTop(float u) => Curve(u, -11f, 20.4f, -3.3f, 19.6f, 5.5f, 17.8f, 16.7f, 14.4f, 28.9f, 11.1f, 38.9f, 7.8f, 47f, 5f);
        private static float SkullLow(float u) => Curve(u, -11f, 0f, 0f, 0f, 5.5f, 0.5f, 16.7f, 2f, 28.9f, 3.1f, 38.9f, 4.2f, 47f, 4.5f);
        private static float JawTop(float u) => Curve(u, -9f, 5f, 0f, 0.5f, 43f, 0f);
        private static float JawLow(float u) => Curve(u, -9f, -16f, -3f, -15.4f, 10f, -12f, 23f, -8f, 37f, -3.8f, 43f, -0.6f);

        internal static Vector2 N(float x, float y) => new Vector2(x, y);

        // Les quatre palettes natatoires et la nageoire de la queue : contour, puis attache et bout.
        private static readonly Vector2[] TaniFrontPaddle = { N(232, 105), N(232, 93), N(228, 80), N(221, 68), N(212, 59), N(207, 57), N(207, 65), N(210, 77), N(214, 91), N(219, 105) };
        private static readonly Vector2[] TaniBackPaddle = { N(140, 72), N(141, 58), N(137, 45), N(127, 33), N(115, 25), N(106, 22), N(103, 25), N(108, 35), N(117, 47), N(121, 58), N(126, 72) };
        private static readonly Vector2[] TaniFarFront = { N(236, 99), N(242, 89), N(245, 79), N(244, 71), N(240, 68), N(235, 74), N(230, 83), N(224, 93) };
        private static readonly Vector2[] TaniFarBack = { N(150, 76), N(160, 65), N(167, 52), N(168, 41), N(164, 35), N(159, 37), N(155, 47), N(147, 57), N(136, 66) };
        private static readonly Vector2[] TaniFluke = { N(66, 45), N(54, 50), N(42, 60), N(32, 72), N(27, 76), N(25, 70), N(27, 60), N(26, 52), N(16, 50), N(8, 50), N(16, 43), N(34, 38), N(56, 35) };

        private static Color[,] Taniwhasaurus()
        {
            var p = new Color[TaniWidth, TaniHeight];
            List<SpinePoint> spine = TaniSpine();
            Color back = C(58, 68, 72), side = C(112, 120, 116), belly = C(226, 218, 196), ink = C(34, 41, 45);

            TaniPaddle(p, TaniFarFront, N(229, 97), Darker(side, 0.62f), 3);
            Swing(p, "Rame", N(232, 100), 17f, 46f, 0.4f, 0.7f, 0.5f);
            TaniPaddle(p, TaniFarBack, N(142, 70), Darker(side, 0.62f), 4);
            Swing(p, "Rame", N(144, 74), 15f, 42f, 0.4f, 0.7f, 2.4f);
            TaniPaddle(p, TaniFluke, N(72, 42), Color.Lerp(back, side, 0.25f), 5);
            Swing(p, "Queue", N(72, 42), 7f, 56f, 0.5f, 0.7f, 2.4f);

            // Le corps : ardoise sur le dos, ventre crème ; écailles en losange, barres sombres sur la queue, taches sur les flancs.
            for (int x = 0; x < TaniWidth; x++)
            for (int y = 0; y < TaniHeight; y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                float s = at.Length / spine[spine.Count - 1].Length;
                float wave = (Mathf.PerlinNoise(x * 0.07f + 9f, y * 0.07f) - 0.5f) * 0.6f + (Mathf.PerlinNoise(x * 0.25f, y * 0.25f + 5f) - 0.5f) * 0.25f;
                float h = v + wave;
                Color c = h > 0.3f ? Color.Lerp(side, back, Mathf.InverseLerp(0.3f, 0.75f, h)) : Color.Lerp(belly, side, Mathf.InverseLerp(-0.45f, 0.3f, h));

                // Barres qui descendent du dos, serrées et nettes sur la queue, fondues sur le tronc.
                float bar = Mathf.Sin(at.Length * 0.42f + Mathf.PerlinNoise(x * 0.1f, y * 0.1f) * 2.2f + v * 0.8f);
                float strength = Mathf.Lerp(0.75f, 0.22f, Mathf.InverseLerp(0.2f, 0.55f, s)) * Mathf.InverseLerp(-0.75f, 0.1f, v);
                if (bar > 0.15f) c = Color.Lerp(c, ink, strength * Mathf.InverseLerp(0.15f, 0.5f, bar));

                // Petites taches rousses et grises sur le flanc clair.
                float spot = Mathf.PerlinNoise(x * 0.33f + 40f, y * 0.33f + 11f);
                if (v < 0.15f && v > -0.8f && spot > 0.7f) c = Color.Lerp(c, C(136, 104, 84), 0.65f);

                // Volume : lumière d'en haut à gauche, reflet bleuté de l'eau sous le ventre.
                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                float light = 0.62f + 0.5f * Mathf.Clamp01(up.x * -0.35f + up.y * 0.62f + round * 0.7f);
                if (v > 0.35f && v < 0.62f) light += 0.1f;
                c = Shade(c, light);
                if (v < -0.35f) c = Color.Lerp(c, C(150, 140, 124), Mathf.InverseLerp(-0.35f, -1f, v) * 0.85f);   // ombre chaude du ventre

                // Écailles : losanges dont le haut accroche la lumière.
                float row = at.Length * 0.5f, line = v * at.Half * 0.5f;
                float a = Mathf.Repeat(row + line, 2f), b = Mathf.Repeat(row - line, 2f);
                if (a < 0.45f || b < 0.45f) c = Darker(c, v > -0.4f ? 0.87f : 0.95f);
                else if (a > 1.4f && b < 1f) c = Shade(c, 1.1f);

                // Arête du dos, et pli de l'épaule et du cou.
                if (v > 0.9f) c = Color.Lerp(c, ink, 0.35f);
                // Le cou fripé : des plis en travers, sombres et clairs, de l'épaule à la joue.
                float fold = Mathf.Repeat(at.Length * 0.27f + v * v * 0.5f + Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.8f, 1f), neck = Mathf.InverseLerp(0.84f, 0.9f, s) * Mathf.InverseLerp(0.95f, 0.6f, v);
                if (fold < 0.2f) c = Color.Lerp(c, C(70, 70, 64), neck * 0.55f);
                else if (fold < 0.42f) c = Color.Lerp(c, Shade(c, 1.2f), neck);
                if (s < 0.2f) c = Color.Lerp(c, Color.Lerp(back, ink, bar > 0f ? 0.6f : 0f), Mathf.InverseLerp(0.2f, 0.07f, s) * 0.8f);   // le bout de la queue est sombre
                c.a = 1f;
                p[x, y] = c;
            }

            // Petite crête d'écailles dressées, de la nuque à la queue.
            for (int i = 30; i < spine.Count - 12; i += 5)
            {
                Vector2 up = new Vector2(-spine[i].Along.y, spine[i].Along.x);
                Vector2 foot = spine[i].At + up * spine[i].Half;
                Line(p, foot, foot + (up * 1.8f - spine[i].Along * 1.5f), i % 10 == 0 ? ink : back);
            }

            Still(p, "Corps");
            TaniHeadArt(p, back, side, belly, ink);
            Still(p, "Museau");
            TaniPaddle(p, TaniBackPaddle, N(129, 66), side, 6);
            Swing(p, "Rame", N(131, 68), 17f, 56f, 0.4f, 0.7f, 2f);
            TaniPaddle(p, TaniFrontPaddle, N(226, 106), side, 7);
            Swing(p, "Rame", N(226, 104), 18f, 64f, 0.4f, 0.7f, 0f);
            Body(p, 215f, 11f, 2f, 3.2f, 0f, C(18, 24, 28), 0.6f);
            PixelArt.SelectiveOutline(p, C(18, 24, 28), 0.6f);
            return p;
        }

        private static bool OnTani(List<SpinePoint> spine, int x, int y, out SpinePoint at, out float v)
        {
            var q = new Vector2(x, y);
            int best = 0;
            float least = float.MaxValue;
            for (int i = 0; i < spine.Count; i++)
            {
                float d = (spine[i].At - q).sqrMagnitude;
                if (d < least) { least = d; best = i; }
            }

            at = spine[best];
            Vector2 up = new Vector2(-at.Along.y, at.Along.x);
            v = Mathf.Sign(Vector2.Dot(q - at.At, up)) * Mathf.Sqrt(least) / at.Half;
            return Mathf.Abs(v) <= 1f;
        }

        private static void TaniHeadArt(Color[,] p, Color back, Color side, Color belly, Color ink)
        {
            Color throat = C(38, 18, 20), flesh = C(178, 92, 62), cheek = C(176, 170, 128), cream = C(232, 226, 184);
            for (int x = 232; x < TaniWidth; x++)
            for (int y = 50; y < TaniHeight; y++)
            {
                Vector2 q = TaniLocal(x, y), j = TaniLocal(x, y, TaniGape);
                bool skull = q.x >= -11f && q.x <= 47f && q.y <= SkullTop(q.x) && q.y >= SkullLow(q.x);
                bool jaw = !skull && j.x >= -9f && j.x <= 43f && j.y <= JawTop(j.x) && j.y >= JawLow(j.x);
                if (!skull && !jaw)
                {
                    // Le fond de la gueule : un coin sombre, vite refermé.
                    if (q.x > -3f && q.x < 9f && q.y < 1f && j.y > -1f) p[x, y] = throat;
                    continue;
                }

                float u = skull ? q.x : j.x, w = skull ? q.y : j.y;
                float top = skull ? SkullTop(u) : JawTop(u), low = skull ? SkullLow(u) : JawLow(u);
                float t = Mathf.InverseLerp(low, top, w);
                float grain = Mathf.PerlinNoise(x * 0.2f, y * 0.2f) - 0.5f;
                Color c;
                if (skull)
                {
                    c = Color.Lerp(C(138, 132, 118), C(96, 98, 98), Mathf.Clamp01(t * 1.3f + grain * 0.6f));
                    // Deux traînées noires partent du front et filent vers le museau.
                    float streak = Mathf.Min(Mathf.Abs(t - 0.93f), Mathf.Abs(t - 0.74f + u * 0.002f) * 1.3f);
                    if (u > -4f && u < 34f && streak < 0.075f + grain * 0.06f) c = Color.Lerp(c, ink, 0.8f);
                    // La joue ridée, beige verdâtre, derrière l'œil ; le bord des lèvres sombre ; le bout du museau noirci.
                    float pale = 1f - Mathf.Clamp01(new Vector2((u + 2f) / 6f, (w - 7f) / 7f).magnitude);
                    c = Color.Lerp(c, cheek, Mathf.Clamp01(pale * 2.2f));
                    if (u > 3f && w - low < 1.1f) c = ink;
                    else if (u > 10f && w - low < 2.6f) c = Color.Lerp(c, cream, 0.35f);
                    c = Color.Lerp(c, ink, Mathf.InverseLerp(38f, 47f, u) * 0.6f);
                }
                else
                {
                    // Mâchoire du bas crème, grise dessous ; la chair orangée de la gueule borde le dessus.
                    c = Color.Lerp(side, cream, Mathf.Clamp01(t * 2.2f - 0.25f + grain * 0.7f));
                    float inner = top - w, thick = 3.6f * Mathf.InverseLerp(39f, 20f, u) + 0.8f;
                    if (u > 3f && u < 39f && inner < thick) c = Color.Lerp(flesh, throat, Mathf.Clamp01(Mathf.InverseLerp(16f, 3f, u) + grain * 0.7f));
                    else if (u > 3f && inner < thick + 1.1f) c = Color.Lerp(c, C(120, 84, 60), 0.7f);
                    if (t < 0.12f) c = Color.Lerp(c, ink, 0.35f);
                    c = Color.Lerp(c, ink, Mathf.InverseLerp(33f, 42f, u) * 0.75f);
                }

                float round = t * 2f - 1f;
                c = Shade(c, 0.76f + 0.4f * Mathf.Clamp01(round * 0.5f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f));
                // Peau fripée : fins plis dans le sens de la tête.
                if (Mathf.Repeat(w * 0.42f + Mathf.Sin(u * 0.35f) * 0.35f + grain, 1.25f) < 0.24f) c = Darker(c, 0.86f);
                if (Hash(x, y, 71) > 0.9f) c = Darker(c, 0.9f);
                // Derrière les mâchoires, la tête se fond dans le cou.
                if (u < -1f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.InverseLerp(skull ? -11f : -9f, -1f, u));
                c.a = 1f;
                p[x, y] = c;
            }

            Mouth(p, () => TaniTeeth(p, 2.3f, C(236, 226, 196)), (x, y) =>
            {
                Vector2 q = TaniLocal(x, y), j = TaniLocal(x, y, TaniGape);
                bool skull = q.x >= -11f && q.x <= 47f && q.y <= SkullTop(q.x) && q.y >= SkullLow(q.x);
                return !skull && j.x >= -9f && j.x <= 43f && j.y <= JawTop(j.x) && j.y >= JawLow(j.x);
            }, TaniJaw, TaniGape);

            // L'œil : sombre, ovale, enfoncé dans un cercle de plis bruns ; un trait clair file vers la narine.
            Vector2 eye = TaniHead(7.5f, 8f);
            for (int x = (int)eye.x - 9; x <= eye.x + 9; x++)
            for (int y = (int)eye.y - 8; y <= eye.y + 8; y++)
            {
                var q = new Vector2(x, y);
                if (Oval(q, eye.x, eye.y, 3.9f, 2.9f)) PixelArt.Set(p, x, y, Oval(q, eye.x, eye.y, 2.9f, 1.9f) ? C(22, 18, 16) : C(70, 48, 34));
                else if (Oval(q, eye.x, eye.y, 5.3f, 4.1f)) PixelArt.Set(p, x, y, y > eye.y ? C(156, 144, 118) : C(92, 78, 62));
            }

            Still(p, "Oeil");
            Dot(p, eye + new Vector2(-1f, 1f), C(236, 232, 216));
            Dot(p, eye + new Vector2(1f, -1f), C(104, 70, 40));
            EyeMoves(p, eye, 4f, 3.1f, C(126, 112, 90));
            for (float u = 13f; u < 27f; u += 0.4f) Dot(p, TaniHead(u, Mathf.Lerp(8.2f, 7.2f, (u - 13f) / 14f)), C(166, 154, 128));
            for (float u = 25f; u <= 28.5f; u += 0.4f) Dot(p, TaniHead(u, 9f), ink);
            // Les plis de la joue.
            for (int i = 0; i < 3; i++)
            for (float a = -1f; a <= 1f; a += 0.06f)
                Dot(p, TaniHead(-1.5f - i * 2.6f + a * a * 1.6f, 8f + a * 5.5f), Color.Lerp(cheek, ink, i == 1 ? 0.55f : 0.35f));
        }

        /// <summary>Les petites dents serrées des deux mâchoires ; le bout du museau n'en porte pas.</summary>
        private static void TaniTeeth(Color[,] p, float size, Color color)
        {
            for (int i = 0; i < 9; i++)
            {
                float u = 11f + i * 3.3f;
                TaniTooth(p, u, SkullLow(u) + 0.2f, -1f, size * (i % 3 == 1 ? 1.2f : 1f), 0f, color);
                if (i < 8) TaniTooth(p, u + 1.6f, JawTop(u) - 0.2f, 1f, size, TaniGape, color);
            }
        }

        private static void TaniTooth(Color[,] p, float u, float root, float way, float size, float turn, Color color)
        {
            if (NotThisJaw(way)) return;
            for (float s = 0f; s <= size; s += 0.3f)
            {
                float half = Mathf.Lerp(0.8f, 0.1f, s / size), bend = s * s / size * 0.35f;
                for (float o = -half; o <= half; o += 0.4f)
                    Dot(p, TaniHead(u + o - bend, root + way * s, turn), o < -half * 0.3f ? Darker(color, 0.78f) : color);
            }
        }

        internal static void Dot(Color[,] p, Vector2 at, Color color) => PixelArt.Set(p, Mathf.RoundToInt(at.x), Mathf.RoundToInt(at.y), color);

        /// <summary>Le même contour, arrondi.</summary>
        private static Vector2[] Smooth(Vector2[] v)
        {
            var result = new List<Vector2>();
            int n = v.Length;
            for (int i = 0; i < n; i++)
            for (int k = 0; k < 6; k++)
            {
                float t = k / 6f;
                Vector2 a = v[(i + n - 1) % n], b = v[i], c = v[(i + 1) % n], d = v[(i + 2) % n];
                result.Add(0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t));
            }

            return result.ToArray();
        }

        /// <summary>Palette de chair : doigts devinés en plis depuis l'attache, bord avant éclairé, bout plus sombre.</summary>
        private static void TaniPaddle(Color[,] p, Vector2[] outline, Vector2 root, Color skin, int seed)
        {
            var shape = CreatureShapes.Poly(Smooth(outline));
            float reach = 1f;
            foreach (Vector2 q in outline) reach = Mathf.Max(reach, Vector2.Distance(q, root));
            for (int x = 0; x < p.GetLength(0); x++)
            for (int y = 0; y < p.GetLength(1); y++)
            {
                if (!shape(x + 0.5f, y + 0.5f)) continue;
                Vector2 d = new Vector2(x, y) - root;
                float k = d.magnitude / reach, angle = Mathf.Atan2(d.y, d.x);
                float fold = Mathf.Repeat(angle * 8.5f + Mathf.Sin(k * 4f) * 0.25f + seed * 0.3f, 1f);
                Color c = Color.Lerp(skin, C(52, 60, 66), k * 0.55f);
                c = Shade(c, 1.06f + 0.14f * Mathf.Sin(fold * Mathf.PI * 2f));
                if (fold < 0.16f && k > 0.18f) c = Darker(c, 0.76f);
                if (Mathf.Repeat(x * 0.5f + y * 0.5f, 2f) < 0.5f || Mathf.Repeat(x * 0.5f - y * 0.5f, 2f) < 0.5f) c = Darker(c, 0.93f);
                if (Mathf.PerlinNoise(x * 0.28f + seed, y * 0.28f) > 0.72f) c = Color.Lerp(c, C(190, 184, 164), 0.3f);
                if (!shape(x - 1f, y + 1.5f)) c = Shade(c, 1.25f);
                else if (!shape(x + 2f, y - 0.5f)) c = Darker(c, 0.72f);
                // L'attache se fond dans le corps.
                if (k < 0.42f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.06f, 0.34f, k)));
                c.a = 1f;
                p[x, y] = c;
            }
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>Le squelette couché dans la pierre : vertèbres, côtes, doigts des palettes, crâne aux grandes fenêtres et toutes ses dents.</summary>
        private static Color[,] TaniwhasaurusSlab()
        {
            Color[,] alive = Taniwhasaurus();
            Color[,] p = BlankSlab(TaniWidth + Margin * 2, TaniHeight + Margin * 2, 23);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < TaniWidth; x++)
            for (int y = 0; y < TaniHeight; y++)
                if (alive[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = Darker(p[x + Margin, y + Margin], 0.84f);

            Color shadow = Darker(BoneColor, 0.62f);
            foreach (var paddle in new[] { (TaniFarFront, N(231, 93)), (TaniFarBack, N(143, 68)), (TaniBackPaddle, N(129, 62)), (TaniFrontPaddle, N(225, 100)) })
                PaddleBones(p, paddle.Item1, paddle.Item2 + shift, shift);

            SpineBones(p, TaniSpine(), shift, 0.5f, 0.9f, true);
            SkullBones(p, shift, shadow);
            p = Rock(p, blank, TaniWidth + TaniHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        /// <summary>La colonne, ses apophyses et les côtes, le long de la ligne du corps ; <paramref name="fluke"/> dresse celles du bout de la queue.</summary>
        private static void SpineBones(Color[,] p, List<SpinePoint> spine, Vector2 shift, float ribsFrom, float ribsTo, bool fluke, float chevrons = 1f, float stretch = 1f)
        {
            Color shadow = Darker(BoneColor, 0.62f);
            float total = spine[spine.Count - 1].Length, next = 3f;
            foreach (SpinePoint point in spine)
            {
                if (point.Length < next) continue;
                float s = point.Length / total, size = Mathf.Clamp(point.Half * 0.2f, 1f, 3.2f);
                next = point.Length + size * stretch * 2f + 1.2f;
                Vector2 up = new Vector2(-point.Along.y, point.Along.x), at = point.At + shift + up * point.Half * 0.28f;
                // Les apophyses : en haut partout, en bas sous la queue ; dressées au bout pour porter la nageoire.
                float crest = point.Half * 0.52f + (fluke && s > 0.05f && s < 0.17f ? 7f : 0f);
                ThickBone(p, at + up * size, at + up * (size + crest) - point.Along * crest * 0.4f, size > 2f ? 0.9f : 0.5f, shadow);
                if (s < ribsFrom)
                {
                    if (s < chevrons) ThickBone(p, at - up * size, at - up * (size + point.Half * 0.6f) - point.Along * point.Half * 0.35f, 0.5f, shadow);
                }
                else if (s < ribsTo)
                {
                    // La côte : un arc qui descend en s'enroulant vers la queue.
                    float reach = point.Half * Mathf.Lerp(1.08f, 0.5f, Mathf.InverseLerp(ribsTo - 0.1f, ribsTo, s));
                    Vector2 last = at - up * size;
                    for (int k = 1; k <= 8; k++)
                    {
                        float t = k / 8f;
                        Vector2 rib = at - up * (size + reach * t) - point.Along * Mathf.Sin(t * Mathf.PI * 0.6f) * reach * 0.4f;
                        ThickBone(p, last, rib, 0.5f, shadow);
                        last = rib;
                    }
                }

                // La vertèbre, en bobine : bords clairs, taille creusée.
                for (float a = -size * stretch; a <= size * stretch; a += 0.4f)
                for (float b = -size * 0.85f; b <= size * 0.85f; b += 0.4f)
                {
                    Vector2 q = at + point.Along * a + up * b;
                    Color c = Color.Lerp(BoneColor, BoneLight, Mathf.Clamp01(b / size + 0.3f));
                    if (Mathf.Abs(a) > size * stretch - 0.8f) c = Shade(BoneLight, 1.2f);
                    if (OnSlab(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y))) Dot(p, q, c);
                }
            }

        }

        private static void ThickBone(Color[,] p, Vector2 a, Vector2 b, float half, Color shadow)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 2f) + 1;
            for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i <= steps; i++)
            {
                Vector2 q = Vector2.Lerp(a, b, i / (float)steps) + (pass == 0 ? new Vector2(0.8f, -0.8f) : Vector2.zero);
                for (float o = -half; o <= half; o += 0.5f)
                {
                    int x = Mathf.RoundToInt(q.x + o), y = Mathf.RoundToInt(q.y);
                    if (OnSlab(p, x, y)) p[x, y] = pass == 0 ? Color.Lerp(p[x, y], shadow, 0.55f) : o <= 0f ? BoneLight : BoneColor;
                }
            }
        }

        /// <summary>Les os d'une palette : un bras court, deux os de l'avant-bras, puis cinq doigts en chapelet de phalanges.</summary>
        private static void PaddleBones(Color[,] p, Vector2[] outline, Vector2 root, Vector2 shift)
        {
            Vector2 tip = root;
            foreach (Vector2 q in outline) if (Vector2.Distance(q + shift, root) > Vector2.Distance(tip, root)) tip = q + shift;
            Vector2 way = (tip - root).normalized, across = new Vector2(-way.y, way.x);
            float length = Vector2.Distance(tip, root);
            Color shadow = Darker(BoneColor, 0.62f);
            var shape = CreatureShapes.Poly(Smooth(outline));
            ThickBone(p, root, root + way * length * 0.2f, 1.6f, shadow);
            ThickBone(p, root + way * length * 0.25f + across * 2f, root + way * length * 0.38f + across * 3f, 0.9f, shadow);
            ThickBone(p, root + way * length * 0.25f - across * 2f, root + way * length * 0.38f - across * 3f, 0.9f, shadow);
            for (int finger = -2; finger <= 2; finger++)
            for (float s = 0.45f; s < 0.95f - Mathf.Abs(finger) * 0.06f; s += 5.2f / length)
            {
                float spread = finger * Mathf.Lerp(2f, 3.4f, Mathf.Sin(Mathf.InverseLerp(0.45f, 1f, s) * Mathf.PI));
                Vector2 a = root + way * length * s + across * spread, b = a + way * 2.6f;
                if (shape(b.x - shift.x, b.y - shift.y)) ThickBone(p, a, b, 0.5f, shadow);
            }
        }

        private static void SkullBones(Color[,] p, Vector2 shift, Color shadow)
        {
            for (int x = 232; x < TaniWidth; x++)
            for (int y = 50; y < TaniHeight; y++)
            {
                Vector2 q = TaniLocal(x, y), j = TaniLocal(x, y, TaniGape);
                bool skull = q.x >= -11f + (q.y - 9f) * (q.y - 9f) * 0.06f && q.x <= 46f && q.y <= SkullTop(q.x) - 1.5f && q.y >= SkullLow(q.x) + 0.6f;
                bool jaw = !skull && j.x >= -4f && j.x <= 42f && j.y <= JawTop(j.x) && j.y >= JawLow(j.x) * 0.62f;
                int px = x + Margin, py = y + Margin;
                if ((!skull && !jaw) || !OnSlab(p, px, py)) continue;
                float t = skull ? Mathf.InverseLerp(SkullLow(q.x), SkullTop(q.x), q.y) : Mathf.InverseLerp(JawLow(j.x) * 0.62f, JawTop(j.x), j.y);
                Color c = Color.Lerp(BoneColor, Shade(BoneLight, 1.18f), Mathf.Clamp01(t * 1.2f + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.6f));
                if (t < 0.16f) c = Darker(c, 0.78f);
                if (Hash(x, y, 51) > 0.95f) c = Darker(c, 0.82f);
                // Sutures entre les os, et les fenêtres : tempe, orbite, narine.
                bool suture = skull ? Mathf.Abs(q.x - 16f - (q.y - 7f) * 0.7f) < 0.5f || (q.x > 17f && q.x < 42f && Mathf.Abs(q.y - (SkullTop(q.x) + SkullLow(q.x)) * 0.5f) < 0.45f)
                    : Mathf.Abs(j.x - 12f + j.y * 0.8f) < 0.5f;
                if (suture) c = shadow;
                bool hole = skull && (Oval(q, 8f, 9f, 4.6f, 4f) || Oval(q, -3.5f, 10f, 5f, 4.4f) || Oval(q, 27f, 7.4f, 5f, 1.4f));
                if (hole) c = Oval(q, 8f, 9f, 3.2f, 2.7f) || Oval(q, -3.5f, 10f, 3.5f, 3f) ? C(0.30f, 0.23f, 0.17f) : C(0.40f, 0.30f, 0.21f);
                c.a = 1f;
                p[px, py] = c;
            }

            Color tooth = C(0.36f, 0.25f, 0.17f);
            var teeth = new Color[p.GetLength(0), p.GetLength(1)];
            TaniTeeth(teeth, 3f, tooth);

            for (int x = 0; x < TaniWidth; x++)
            for (int y = 0; y < TaniHeight; y++)
                if (teeth[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = teeth[x, y];
        }

        private static bool Oval(Vector2 q, float x, float y, float rx, float ry) => (q.x - x) * (q.x - x) / (rx * rx) + (q.y - y) * (q.y - y) / (ry * ry) <= 1f;
    }
}
