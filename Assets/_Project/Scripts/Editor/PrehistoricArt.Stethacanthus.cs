using System.Linq;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Stethacanthus, petit requin d'avant les dinosaures : sur le dos du mâle, une « enclume » coiffée d'une brosse de
    /// piquants, une autre brosse sur le front, et un long fouet rayé derrière chaque pectorale. Dos bleu nuit marbré de
    /// bronze, ventre pâle.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string StethacanthusId = "stethacanthus-altonensis";
        private const int StethaWidth = 330;
        private const int StethaHeight = 158;

        /// <summary>L'arrière du corps se relève : un coup de queue en cours.</summary>
        private static float StethaBend(float x) => x < 205f ? Mathf.Pow((205f - x) / 195f, 2f) * 17f + 10f : 10f - Mathf.Pow((x - 205f) / 115f, 2f) * 3f;
        private static Vector2 B(float x, float y) => new Vector2(x, y + StethaBend(x));

        private static float StethaTop(float x) => StethaBend(x) + Curve(x, 48f, 70.5f, 70f, 72.5f, 92f, 76.8f, 118f, 82.4f, 143f, 87.5f, 169f, 90.6f, 195f, 91.6f, 221f, 91.8f, 247f, 90.8f, 268f, 88.6f,
            284f, 85.8f, 297f, 81.8f, 306f, 76.8f, 312f, 71.5f, 317f, 65f, 319f, 60f);
        private static float StethaLow(float x) => StethaBend(x) + Curve(x, 48f, 63f, 70f, 62.5f, 92f, 62f, 118f, 58.6f, 143f, 52f, 169f, 45.8f, 195f, 42.2f, 221f, 41f, 247f, 41.4f, 272f, 42.4f,
            292f, 44f, 304f, 46.8f, 312f, 50.5f, 317f, 55f, 319f, 59f);

        private static readonly Vector2[] StethaTail = { B(70, 73), B(57, 83), B(43, 95), B(27, 106), B(12, 113), B(13, 106), B(22, 93), B(30, 80), B(32, 67), B(28, 52), B(18, 36), B(15, 29), B(22, 32), B(38, 43), B(54, 56), B(70, 63) };
        private static readonly Vector2[] StethaDorsal = { B(178, 88), B(170, 99), B(161, 111), B(152, 118), B(148, 116), B(149, 106), B(147, 96), B(141, 84) };
        private static readonly Vector2[] StethaAnvil = { B(266, 86), B(256, 92), B(250, 101), B(251, 111), B(259, 119), B(268, 125), B(262, 128), B(240, 127), B(216, 123), B(196, 116), B(197, 112), B(210, 108), B(222, 101), B(226, 93), B(219, 86) };
        private static readonly Vector2[] StethaNearPectoral = { B(256, 60), B(254, 42), B(246, 25), B(234, 13), B(225, 9), B(222, 14), B(226, 29), B(229, 44), B(230, 60) };
        private static readonly Vector2[] StethaFarPectoral = { B(280, 50), B(281, 36), B(275, 25), B(267, 21), B(264, 25), B(264, 37), B(260, 48) };
        private static readonly Vector2[] StethaPelvic = { B(176, 60), B(170, 45), B(158, 33), B(145, 26), B(140, 28), B(142, 39), B(146, 49), B(148, 60) };

        private static Color[,] Stethacanthus()
        {
            var p = new Color[StethaWidth, StethaHeight];
            Color back = C(26, 44, 74), side = C(74, 122, 150), belly = C(224, 226, 218), bronze = C(112, 98, 74), ink = C(12, 20, 38);

            BasiloFin(p, StethaFarPectoral, B(271, 50), C(34, 58, 88), ink, 3, false);
            Swing(p, "Pectorale", B(271, 52), 13f, 32f, 0.4f, 0.7f, 0.5f, 0.5f);
            Whip(p, B(262, 40), B(240, 30), B(206, 24), B(176, 27), Darker(belly, 0.72f), C(28, 46, 74));
            Swing(p, "Fouet", B(262, 40), 13f, 90f, 0.9f, 3f, 1.2f, 0.5f);
            BasiloFin(p, StethaTail, B(74, 68), C(46, 82, 118), ink, 4, false);
            BeastCutter.Active?.Cut(p, Tail(B(72, 68), 0.45f));
            BasiloFin(p, StethaDorsal, B(160, 86), C(42, 74, 108), ink, 5, false);
            Swing(p, "Dorsale", B(162, 84), 5f, 36f, 0.7f, 0.6f);
            StethaAnvilArt(p, back, side, ink);

            Still(p, "Enclume");
            for (int x = 46; x < 320; x++)
            for (int y = 0; y < StethaHeight; y++)
            {
                float top = StethaTop(x), low = StethaLow(x);
                if (y > top || y < low) continue;
                float t = Mathf.InverseLerp(top, low, y);
                float cloud = (Mathf.PerlinNoise(x * 0.05f + 3f, y * 0.1f) - 0.5f) * 0.3f, fine = Mathf.PerlinNoise(x * 0.26f, y * 0.26f + 8f) - 0.5f;
                float h = t + cloud + fine * 0.16f;
                Color c = h < 0.5f ? Color.Lerp(back, side, Mathf.InverseLerp(0.1f, 0.5f, h)) : Color.Lerp(side, belly, Mathf.InverseLerp(0.5f, 0.68f, h));
                // Marbrures de bronze sur le dos, et quelques selles plus sombres.
                float marble = Mathf.PerlinNoise(x * 0.12f + 60f, y * 0.17f + 20f);
                if (marble > 0.56f && t < 0.55f) c = Color.Lerp(c, bronze, Mathf.InverseLerp(0.56f, 0.72f, marble) * 0.75f);
                if (Mathf.Sin(x * 0.105f + cloud * 6f) > 0.72f && t < 0.34f + fine * 0.2f) c = Color.Lerp(c, back, 0.6f);
                // La ligne latérale, fine et claire.
                if (x < 262 && Mathf.Abs(t - 0.4f) < 0.016f && x % 4 != 0) c = Color.Lerp(c, C(170, 196, 206), 0.5f);

                float round = 1f - t * 2f, light = 0.66f + 0.46f * Mathf.Clamp01(round * 0.45f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f);
                if (t > 0.08f && t < 0.2f) light += 0.14f;
                c = Shade(c, light);
                if (t > 0.72f) c = Color.Lerp(c, C(138, 142, 144), Mathf.InverseLerp(0.72f, 1f, t) * 0.75f);
                // Peau de requin : un grain serré.
                float grain = Hash(x, y, 111);
                if (grain > 0.84f) c = Darker(c, 0.91f); else if (grain < 0.08f) c = Shade(c, 1.12f);
                // Le bout du corps se fond dans la queue.
                if (x < 78 && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(48f, 78f, x)));
                c.a = 1f;
                p[x, y] = c;
            }

            StethaHead(p, ink);
            Still(p, "Museau");
            BasiloFin(p, StethaPelvic, B(161, 58), C(48, 84, 118), ink, 7, true);
            Swing(p, "Pelvienne", B(163, 56), 11f, 36f, 0.4f, 0.7f, 1.8f, 0.5f);
            Whip(p, B(150, 40), B(138, 42), B(124, 43), B(106, 48), belly, C(28, 46, 74));
            Swing(p, "Fouet", B(150, 40), 13f, 46f, 0.8f, 2.4f, 2f, 0.5f);
            Whip(p, B(234, 50), B(212, 38), B(180, 29), B(146, 33), belly, C(28, 46, 74));
            Swing(p, "Fouet", B(234, 50), 14f, 92f, 0.9f, 3f, 0f, 0.5f);
            BasiloFin(p, StethaNearPectoral, B(243, 60), C(52, 90, 124), ink, 8, true);
            Swing(p, "Pectorale", B(243, 56), 14f, 52f, 0.4f, 0.7f, 0f, 0.5f);
            Body(p, 215f, 7f, 1.5f, 2.6f, 9f, C(8, 14, 28), 0.6f);
            PixelArt.SelectiveOutline(p, C(8, 14, 28), 0.6f);
            return p;
        }

        private static void StethaAnvilArt(Color[,] p, Color back, Color side, Color ink)
        {
            var shape = CreatureShapes.Poly(Smooth(StethaAnvil));
            for (int x = 185; x < 280; x++)
            for (int y = 80; y < StethaHeight; y++)
            {
                if (!shape(x + 0.5f, y + 0.5f)) continue;
                float k = Mathf.InverseLerp(98f, 134f, y);
                Color c = Color.Lerp(back, side, k * 0.8f);
                // Les fibres montent en gerbe depuis le pied vers la brosse.
                float fan = Mathf.Atan2(y - 84f, x - 238f + k * 4f);
                float fiber = Mathf.Repeat(fan * 11f + Mathf.PerlinNoise(x * 0.1f, y * 0.1f) * 0.8f, 1f);
                if (fiber < 0.22f) c = Darker(c, 0.74f); else if (fiber > 0.8f) c = Shade(c, 1.16f);
                if (!shape(x + 3f, y + 0.5f)) c = Shade(c, 1.28f);
                else if (!shape(x - 2f, y - 1f)) c = Color.Lerp(c, ink, 0.45f);
                c.a = 1f;
                p[x, y] = c;
            }

            // La brosse : plusieurs rangs de piquants ivoire, serrés sur tout le plateau.
            Vector2 from = B(195, 114), to = B(268, 126);
            for (int row = 2; row >= 0; row--)
                Bristles(p, t => Vector2.Lerp(from, to, t) + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * 2.2f + row * 1.8f - 1.5f), 30, row == 2 ? 4.6f : 3.4f, new Vector2(-0.15f, 1f), row * 7 + 3);
        }

        /// <summary>Un rang de piquants le long d'une ligne : petits cônes clairs, ombrés à droite, de tailles inégales.</summary>
        private static void Bristles(Color[,] p, System.Func<float, Vector2> line, int count, float size, Vector2 up, int seed)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 foot = line((i + Hash(i, seed, 2) * 0.7f) / count);
                float tall = size * Mathf.Lerp(0.6f, 1.15f, Hash(i, seed, 3));
                for (float s = 0f; s <= tall; s += 0.4f)
                {
                    float half = Mathf.Lerp(1.3f, 0f, s / tall);
                    for (float o = -half; o <= half; o += 0.5f)
                        Dot(p, foot + up * s + new Vector2(o, 0f), o > 0.3f ? C(156, 148, 128) : Color.Lerp(C(196, 188, 164), C(246, 242, 226), s / tall));
                }

                Dot(p, foot + new Vector2(1.2f, 0f), C(84, 80, 78));
            }
        }

        /// <summary>Le fouet rayé, courbe et de plus en plus fin.</summary>
        private static void Whip(Color[,] p, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color pale, Color ink)
        {
            float walked = 0f;
            Vector2 last = a;
            for (float t = 0f; t <= 1f; t += 0.004f)
            {
                float u = 1f - t;
                Vector2 q = a * u * u * u + b * 3f * u * u * t + c * 3f * u * t * t + d * t * t * t;
                walked += Vector2.Distance(last, q);
                last = q;
                Color color = Mathf.Repeat(walked, 8f) < 4f ? ink : pale;
                float half = Mathf.Lerp(1.6f, 0.4f, t);
                for (float o = -half; o <= half; o += 0.5f) Dot(p, q + new Vector2(0f, o), o < 0f ? Darker(color, 0.72f) : color);
            }
        }

        private static void StethaHead(Color[,] p, Color ink)
        {
            // La gueule entrouverte : un coin sombre, gencive rosée, petites dents à trois pointes.
            float Lip(float x) => StethaBend(x) + Curve(x, 287f, 52.5f, 296f, 54.8f, 306f, 56.4f, 318f, 57.6f);
            float Chin(float x) => StethaBend(x) + Curve(x, 287f, 52.5f, 296f, 51.4f, 306f, 51.2f, 314f, 52.6f, 318f, 54f);
            for (int x = 287; x < 319; x++)
            for (int y = Mathf.RoundToInt(Chin(x)); y <= Mathf.RoundToInt(Lip(x)); y++)
            {
                if (p[x, y].a < 0.5f) continue;
                float edge = Mathf.Min(Lip(x) - y, y - Chin(x));
                p[x, y] = edge < 0.9f ? C(150, 82, 86) : C(38, 14, 24);
            }

            for (float x = 290f; x < 317f; x += 2.7f)
            {
                var root = new Vector2(x, Lip(x));
                for (int s = 0; s < 3; s++) Dot(p, root - new Vector2(0.1f * s, s), C(244, 242, 228));
                Dot(p, root - new Vector2(1f, 0f), C(190, 184, 170));
                if (x > 293f)
                {
                    var foot = new Vector2(x + 1.3f, Chin(x));
                    for (int s = 0; s < 2; s++) Dot(p, foot + new Vector2(0f, s), C(232, 228, 210));
                }
            }

            // Cinq fentes branchiales, courbes, bordées de clair.
            for (int i = 0; i < 5; i++)
            for (float a = -1f; a <= 1f; a += 0.05f)
            {
                var q = new Vector2(258f + i * 4.3f - (1f - a * a) * 2.6f, 60f + StethaBend(265f) + a * (8f - i * 0.4f));
                Dot(p, q, ink);
                Dot(p, q + new Vector2(-1f, 0f), Color.Lerp(p[(int)q.x - 1, (int)q.y], C(190, 206, 212), 0.45f));
            }

            bool Jawed(int x, int y) => x >= 286 && y <= Mathf.RoundToInt(Chin(x)) + (x > 294 ? 1 : 0);
            Still(p, "Corps", (x, y) => !Jawed(x, y));
            Jaw(p, new Vector2(288f, Chin(288f)), 0f, -15f, 14f);

            // Grand œil rond et pâle, narine, pores du museau.
            Vector2 eye = B(302f, 66.5f);
            Disc(p, eye.x, eye.y, 5f, C(24, 38, 60));
            Disc(p, eye.x, eye.y, 3.9f, C(178, 188, 152));
            Still(p, "Oeil");
            Disc(p, eye.x, eye.y, 2.2f, C(10, 12, 18));
            Dot(p, eye + new Vector2(-1.2f, 1.4f), Color.white);
            Dot(p, eye + new Vector2(-0.4f, 1.4f), C(220, 228, 232));
            EyeMoves(p, eye, 4.9f, 4.9f, C(46, 76, 104));
            Dot(p, B(314f, 62f), ink);
            Dot(p, B(313.2f, 62.4f), ink);
            for (int i = 0; i < 7; i++) Dot(p, B(307f + Hash(i, 1, 8) * 7f, 59f + Hash(i, 2, 8) * 8f), C(38, 62, 88));

            // La brosse du front : des piquants plus courts, du museau à la nuque.
            for (int row = 1; row >= 0; row--)
                Bristles(p, t => { float x = Mathf.Lerp(277f, 312f, t); return new Vector2(x, StethaTop(x) - 2.6f + row * 1.6f); }, 17, 3f, new Vector2(0.25f, 1f), 50 + row);
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>
        /// Un requin n'a pas d'os : la peau laisse une ombre, le cartilage des perles et des baguettes. Les brosses, les dents
        /// et l'enclume, très dures, ressortent nettement.
        /// </summary>
        private static Color[,] StethacanthusSlab()
        {
            Color[,] alive = Stethacanthus();
            Color[,] p = BlankSlab(StethaWidth + Margin * 2, StethaHeight + Margin * 2, 47);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < StethaWidth; x++)
            for (int y = 0; y < StethaHeight; y++)
            {
                if (alive[x, y].a < 0.5f || !OnSlab(p, x + Margin, y + Margin)) continue;
                float film = 0.34f + (Mathf.PerlinNoise(x * 0.13f, y * 0.13f) - 0.5f) * 0.4f;
                p[x + Margin, y + Margin] = Color.Lerp(p[x + Margin, y + Margin], C(88, 74, 62), film);
            }

            Color shadow = Darker(BoneColor, 0.6f);
            FinRods(p, StethaFarPectoral, B(271, 50), shift, shadow);
            FinRods(p, StethaDorsal, B(162, 84), shift, shadow);
            FinRods(p, StethaTail, B(76, 68), shift, shadow);

            // Les arcs au-dessus et au-dessous de la corde, puis les perles de cartilage.
            for (float x = 44f; x < 268f; x += 4.4f)
            {
                float top = StethaTop(x), low = StethaLow(x), mid = Mathf.Lerp(low, top, 0.56f);
                var at = new Vector2(x, mid) + shift;
                ThickBone(p, at + new Vector2(0f, 2f), at + new Vector2(-(top - mid) * 0.3f, 2f + (top - mid) * 0.4f), 0.5f, shadow);
                if (x < 150f) ThickBone(p, at - new Vector2(0f, 2f), at - new Vector2((mid - low) * 0.3f, 2f + (mid - low) * 0.4f), 0.5f, shadow);
                Pebble(p, at, Mathf.Lerp(1.2f, 2f, Mathf.InverseLerp(44f, 150f, x)), shadow);
            }

            FinRods(p, StethaPelvic, B(162, 56), shift, shadow);
            FinRods(p, StethaNearPectoral, B(243, 56), shift, shadow);
            var bony = new Color[StethaWidth, StethaHeight];
            Whip(bony, B(234, 50), B(212, 38), B(180, 29), B(146, 33), BoneLight, Darker(BoneColor, 0.9f));
            Whip(bony, B(150, 40), B(138, 42), B(124, 43), B(106, 48), BoneLight, Darker(BoneColor, 0.9f));
            StethaAnvilArt(bony, BoneColor, BoneLight, shadow);
            for (int row = 1; row >= 0; row--)
                Bristles(bony, t => { float x = Mathf.Lerp(277f, 312f, t); return new Vector2(x, StethaTop(x) - 2.6f + row * 1.6f); }, 17, 3f, new Vector2(0.25f, 1f), 50 + row);

            // La boîte du crâne, la mâchoire entrouverte, l'orbite et les arcs des branchies.
            for (int x = 270; x < 318; x++)
            for (int y = 30; y < 110; y++)
            {
                float bend = StethaBend(x), h = y - bend;
                bool brain = Oval(new Vector2(x, h), 294f, 68f, 22f, 10.5f) && h > 57.5f, jaw = x > 280 && x < 315 && h < 52f + (x - 284f) * 0.02f && h > Mathf.Lerp(44.5f, 49.5f, Mathf.InverseLerp(284f, 315f, x)) + Mathf.Max(0f, 286f - x) * 0.8f;
                if (!brain && !jaw) continue;
                float n = Mathf.PerlinNoise(x * 0.35f, y * 0.35f);
                Color c = Color.Lerp(BoneColor, Shade(BoneLight, 1.15f), Mathf.Clamp01((h - 46f) / 30f + (n - 0.5f) * 0.9f));
                if (Mathf.Abs(n - 0.5f) < 0.02f) c = Darker(c, 0.75f);   // mosaïque du cartilage
                float eye = Vector2.Distance(new Vector2(x, h), new Vector2(302f, 66.5f));
                if (eye < 5.2f) c = eye < 3.8f ? C(0.28f, 0.21f, 0.16f) : C(0.40f, 0.30f, 0.21f);
                c.a = 1f;
                bony[x, y] = c;
            }

            for (float x = 290f; x < 315f; x += 2.7f)
            for (int s = 0; s < 3; s++)
            {
                Dot(bony, B(x, 57.5f - s), C(0.90f, 0.80f, 0.62f));
                if (s < 2) Dot(bony, B(x + 1.3f, 52f + s), C(0.86f, 0.74f, 0.56f));
            }

            for (int x = 0; x < StethaWidth; x++)
            for (int y = 0; y < StethaHeight; y++)
                if (bony[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = bony[x, y];
            for (int i = 0; i < 5; i++)
            {
                float x = 254f + i * 4.6f;
                ThickBone(p, B(x, 68f) + shift, B(x - 3f, 60f) + shift, 0.5f, shadow);
                ThickBone(p, B(x - 3f, 60f) + shift, B(x + 1f, 51f) + shift, 0.5f, shadow);
            }

            p = Rock(p, blank, StethaWidth + StethaHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        /// <summary>Les baguettes de cartilage d'une nageoire, en éventail depuis l'attache.</summary>
        private static void FinRods(Color[,] p, Vector2[] outline, Vector2 root, Vector2 shift, Color shadow)
        {
            var shape = CreatureShapes.Poly(Smooth(outline));
            float reach = outline.Max(q => Vector2.Distance(q, root));
            for (float a = 0f; a < Mathf.PI * 2f; a += 4.2f / reach)
            {
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float from = -1f, to = -1f;
                for (float s = reach * 0.16f; s < reach; s += 0.5f)
                {
                    Vector2 q = root + way * s;
                    if (!shape(q.x, q.y)) continue;
                    if (from < 0f) from = s;
                    to = s;
                }

                if (from >= 0f && to - from > 6f) ThickBone(p, root + shift + way * from, root + shift + way * Mathf.Lerp(from, to, 0.82f), 0.4f, shadow);
            }
        }
    }
}
