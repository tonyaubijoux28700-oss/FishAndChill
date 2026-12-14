using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Stenopterygius, ichtyosaure du Jurassique : silhouette de dauphin, long bec fin garni de petites dents, gros œil,
    /// nageoire dorsale et queue en croissant verticale. Son fossile garde, comme les vrais, l'ombre noire de la peau.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string StenopterygiusId = "stenopterygius-quadriscissus";
        private const int StenoWidth = 330;
        private const int StenoHeight = 152;

        // Profil du dos et du ventre, de la queue (x = 36) au bout du bec (x = 318).
        private static float StenoTop(float x) => StenoBend(x) + Curve(x, 30f, 70f, 46f, 77f, 58f, 82f, 77f, 89f, 96f, 94.5f, 115f, 101f, 134f, 108f, 153f, 113.5f, 172f, 116.5f, 191f, 117.5f, 210f, 117f,
            227f, 115.5f, 240f, 111.5f, 252f, 104.5f, 262f, 98f, 270f, 94f, 278f, 91.2f, 290f, 89.8f, 305f, 88.6f, 318f, 86.4f);
        private static float StenoLow(float x) => StenoBend(x) + Curve(x, 30f, 56f, 46f, 62f, 58f, 66f, 77f, 68.5f, 96f, 69f, 115f, 66f, 134f, 60.5f, 153f, 57.5f, 172f, 57f, 191f, 58.5f, 210f, 62f,
            227f, 66f, 240f, 70f, 252f, 74f, 262f, 78f, 270f, 81.5f, 278f, 83.4f, 290f, 84.4f, 305f, 85f, 318f, 85.4f);

        /// <summary>Le corps entier est un peu cambré : la queue se relève, la tête aussi.</summary>
        private static float StenoBend(float x) => Mathf.Pow((x - 175f) / 145f, 2f) * 9f - 4f;

        private static readonly Vector2[] StenoFluke = { N(58, 74), N(48, 82), N(36, 93), N(22, 105), N(12, 110), N(9, 107), N(15, 98), N(21, 86), N(24, 73), N(22, 58), N(16, 40), N(11, 21), N(15, 19), N(26, 31), N(38, 48), N(48, 60), N(56, 66) };
        private static readonly Vector2[] StenoDorsal = { N(198, 110), N(190, 118), N(179, 126), N(167, 133), N(156, 137), N(155, 134), N(158, 127), N(159, 119), N(156, 106) };
        private static readonly Vector2[] StenoNearFront = { N(232, 84), N(230, 73), N(219, 60), N(204, 47), N(190, 38), N(184, 37), N(185, 43), N(194, 57), N(205, 71), N(216, 84), N(225, 89) };
        private static readonly Vector2[] StenoFarFront = { N(240, 78), N(244, 66), N(243, 54), N(237, 41), N(232, 37), N(228, 41), N(226, 53), N(222, 66), N(220, 76) };
        private static readonly Vector2[] StenoNearBack = { N(122, 76), N(123, 68), N(117, 59), N(108, 52), N(104, 53), N(105, 61), N(109, 70), N(114, 78) };
        private static readonly Vector2[] StenoFarBack = { N(129, 66), N(132, 58), N(129, 50), N(125, 48), N(121, 54), N(118, 64) };

        private static bool InSteno(float x, float y) => x >= 34f && x <= 318f && y <= StenoTop(x) && y >= StenoLow(x);

        private static Color[,] Stenopterygius()
        {
            var p = new Color[StenoWidth, StenoHeight];
            Color back = C(84, 90, 72), side = C(134, 136, 104), belly = C(206, 208, 160), throat = C(206, 214, 208), ink = C(34, 38, 34);

            StenoFin(p, StenoFarFront, N(232, 78), C(62, 66, 60), ink, 3);
            Swing(p, "Rame", N(236, 78), 14f, 46f, 0.4f, 0.7f, 0.5f, 0.5f);
            StenoFin(p, StenoFarBack, N(125, 66), C(62, 66, 60), ink, 4);
            Swing(p, "Rame", N(127, 68), 12f, 22f, 0.4f, 0.7f, 1.5f);
            StenoFin(p, StenoDorsal, N(174, 108), C(104, 108, 86), ink, 5);
            Swing(p, "Dorsale", N(176, 106), 4f, 36f, 0.7f, 0.6f);
            StenoFin(p, StenoFluke, N(64, 72), C(122, 124, 94), ink, 6);
            BeastCutter.Active?.Cut(p, Tail(N(62, 74), 0.24f));

            // Le corps : dos olive, flanc plus clair, ventre jaune pâle et gorge blanche.
            for (int x = 30; x < 320; x++)
            for (int y = 0; y < StenoHeight; y++)
            {
                if (!InSteno(x, y)) continue;
                float top = StenoTop(x), low = StenoLow(x), t = Mathf.InverseLerp(top, low, y);
                float cloud = (Mathf.PerlinNoise(x * 0.06f + 3f, y * 0.09f) - 0.5f) * 0.28f + (Mathf.PerlinNoise(x * 0.24f, y * 0.24f + 8f) - 0.5f) * 0.14f;
                float h = t + cloud;
                Color under = Color.Lerp(belly, throat, Mathf.InverseLerp(205f, 240f, x));
                Color c = h < 0.5f ? Color.Lerp(back, side, Mathf.InverseLerp(0.12f, 0.5f, h)) : Color.Lerp(side, under, Mathf.InverseLerp(0.5f, 0.78f, h));

                // Le masque : une bande noire de l'œil à l'épaule, qui se défait en taches le long du flanc.
                float lane = Mathf.Lerp(0.36f, 0.48f, Mathf.InverseLerp(150f, 250f, x)) + Mathf.Sin(x * 0.11f) * 0.025f;
                float mask = 1f - Mathf.Abs(t - lane) / Mathf.Lerp(0.05f, 0.11f, Mathf.InverseLerp(185f, 240f, x));
                if (x < 258 && mask > 0f) c = Color.Lerp(c, ink, Mathf.Clamp01(mask * 2f + cloud) * 0.75f * Mathf.InverseLerp(165f, 215f, x));

                // Barres de la queue, larges et irrégulières, jusque sous le ventre.
                float phase = Mathf.Repeat((x - 30f + (t - 0.5f) * 7f + (Mathf.PerlinNoise(x * 0.12f, y * 0.12f) - 0.5f) * 7f) / 15.5f, 1f);
                float tail = Mathf.InverseLerp(134f, 104f, x);
                if (phase < 0.48f) c = Color.Lerp(c, ink, tail * (t < 0.93f ? 0.8f : 0.35f));

                // Volume, arête mouillée sur le dos, ombre du ventre.
                float round = 1f - t * 2f, light = 0.66f + 0.46f * Mathf.Clamp01(round * 0.45f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f);
                if (t > 0.07f && t < 0.2f) light += 0.13f;
                c = Shade(c, light);
                if (t > 0.72f) c = Color.Lerp(c, C(132, 128, 96), Mathf.InverseLerp(0.72f, 1f, t) * 0.75f);
                // Peau lisse : un grain fin et quelques éraflures claires.
                float grain = Hash(x, y, 81);
                if (grain > 0.93f) c = Darker(c, 0.9f);
                else if (grain < 0.03f) c = Shade(c, 1.12f);
                c.a = 1f;
                p[x, y] = c;
            }

            // Taches du flanc : deux rangées qui ne se suivent pas, plus petites vers le ventre.
            for (int i = 0; i < 15; i++)
            {
                float x = 132f + i * 6.1f + Hash(i, 1, 5) * 2.5f;
                Splotch(p, x, Mathf.Lerp(StenoTop(x), StenoLow(x), 0.43f + Hash(i, 2, 5) * 0.05f), 2.4f, 1.7f, ink);
                if (i % 3 != 1) Splotch(p, x + 2f, Mathf.Lerp(StenoTop(x), StenoLow(x), 0.58f + Hash(i, 3, 5) * 0.07f), 1.5f, 1.3f, ink);
            }

            foreach (Vector2 scar in new[] { N(202, 98), N(160, 92), N(142, 80) })
                Line(p, scar, scar + N(5f, -8f), C(168, 170, 140));

            StenoHead(p, side, throat, ink);
            Still(p, "Museau");
            StenoFin(p, StenoNearBack, N(118, 79), C(74, 78, 68), ink, 7);
            Swing(p, "Rame", N(118, 76), 13f, 32f, 0.4f, 0.7f, 1f);
            StenoFin(p, StenoNearFront, N(227, 88), C(78, 84, 78), ink, 8);
            Swing(p, "Rame", N(228, 84), 15f, 64f, 0.4f, 0.7f, 0f, 0.5f);
            Body(p, 215f, 8f, 1.5f, 2.6f, 9f, C(20, 24, 22), 0.6f);
            PixelArt.SelectiveOutline(p, C(20, 24, 22), 0.6f);
            return p;
        }

        private static void Splotch(Color[,] p, float cx, float cy, float rx, float ry, Color ink)
        {
            for (int x = (int)(cx - rx) - 1; x <= cx + rx + 1; x++)
            for (int y = (int)(cy - ry) - 1; y <= cy + ry + 1; y++)
                if (p[x, y].a > 0.5f && Oval(N(x, y), cx, cy, rx, ry + Hash(x, y, 12) * 0.5f)) p[x, y] = Color.Lerp(p[x, y], ink, 0.72f);
        }

        /// <summary>La fente des mâchoires, de la commissure au bout du bec.</summary>
        private static float StenoMouth(float x) => Mathf.Lerp(StenoTop(x), StenoLow(x), Curve(x, 258f, 0.72f, 272f, 0.6f, 290f, 0.52f, 318f, 0.5f));

        private static void StenoHead(Color[,] p, Color side, Color throat, Color ink)
        {
            // Le bec s'assombrit vers le bout, dessus surtout.
            for (int x = 256; x < 320; x++)
            for (int y = 60; y < StenoHeight; y++)
            {
                if (!InSteno(x, y)) continue;
                bool upper = y > StenoMouth(x);
                Color c = upper ? Color.Lerp(p[x, y], C(62, 64, 58), Mathf.InverseLerp(256f, 280f, x) * 0.85f)
                    : Color.Lerp(Color.Lerp(p[x, y], throat, Mathf.InverseLerp(256f, 272f, x) * 0.5f), C(92, 88, 78), Mathf.InverseLerp(272f, 312f, x) * 0.9f);
                if (StenoTop(x) - y < 1.2f) c = Shade(c, 1.3f);
                p[x, y] = c;
            }

            // Mâchoires : trait sombre, et de toutes petites dents qui s'y croisent.
            for (float x = 259f; x < 317f; x += 0.5f) Dot(p, N(x, StenoMouth(x)), C(26, 20, 20));
            for (int x = 270; x < 315; x += 3)
            {
                Dot(p, N(x, StenoMouth(x) - 1f), C(232, 226, 202));
                if (x % 2 == 0) Dot(p, N(x + 1, StenoMouth(x + 1) + 1f), C(206, 198, 172));
            }

            bool Chin(int x, int y) => x >= 258 && y < StenoMouth(x) - 0.4f;
            Still(p, "Corps", (x, y) => !Chin(x, y));
            Jaw(p, N(260f, StenoMouth(260f)), 0f, -11f, 16f, null, 0.4f);

            // Marque claire sous l'œil, gros œil à l'iris cuivré et narine juste devant.
            Vector2 eye = N(257f, StenoLow(257f) + (StenoTop(257f) - StenoLow(257f)) * 0.63f);
            Splotch(p, eye.x + 1f, eye.y - 9f, 5f, 1.8f, ink);
            for (int x = (int)eye.x - 8; x <= eye.x + 8; x++)
            for (int y = (int)eye.y - 8; y <= eye.y + 8; y++)
            {
                float d = Vector2.Distance(N(x, y), eye);
                if (d < 3.9f) p[x, y] = y > eye.y ? C(104, 70, 38) : C(156, 112, 60);
                else if (d < 4.9f) p[x, y] = ink;
                else if (d < 6.1f) p[x, y] = Color.Lerp(p[x, y], y > eye.y ? C(172, 174, 146) : C(70, 72, 62), 0.75f);
            }

            Still(p, "Oeil");
            for (int x = (int)eye.x - 3; x <= eye.x + 3; x++)
            for (int y = (int)eye.y - 3; y <= eye.y + 3; y++)
                if (Vector2.Distance(N(x, y), eye) < 2.1f) p[x, y] = C(14, 14, 16);

            Dot(p, eye + N(-1f, 1.4f), Color.white);
            Dot(p, eye + N(-1.6f, 1.4f), C(230, 226, 210));
            EyeMoves(p, eye, 4.9f, 4.9f, C(92, 96, 78));
            for (float o = 0f; o < 3.5f; o += 0.5f) Dot(p, N(267f + o, StenoTop(267f + o) - 4.4f), ink);
        }

        /// <summary>Nageoire de peau lisse et raide : bord d'attaque clair, bord de fuite sombre et un peu effrangé, barres sur la queue.</summary>
        private static void StenoFin(Color[,] p, Vector2[] outline, Vector2 root, Color skin, Color ink, int seed)
        {
            var shape = CreatureShapes.Poly(Smooth(outline));
            float reach = 1f;
            foreach (Vector2 q in outline) reach = Mathf.Max(reach, Vector2.Distance(q, root));
            bool fluke = seed == 6, over = seed > 6;
            for (int x = 0; x < StenoWidth; x++)
            for (int y = 0; y < StenoHeight; y++)
            {
                if (!shape(x + 0.5f, y + 0.5f)) continue;
                bool front = !shape(x + 2.5f, y + 0.5f), rear = !shape(x - 1.5f, y + 0.5f);
                if (rear && !front && Hash(y / 2, seed, 91) > 0.92f) continue;
                Vector2 d = N(x, y) - root;
                float k = d.magnitude / reach;
                Color c = Color.Lerp(skin, Darker(skin, 0.72f), k);
                float cloud = Mathf.PerlinNoise(x * 0.17f + seed, y * 0.17f);
                c = Shade(c, 0.94f + cloud * 0.22f);
                if (fluke && Mathf.Repeat(d.magnitude / 15f + cloud * 0.5f, 1f) < 0.46f) c = Color.Lerp(c, ink, 0.75f);
                if (seed == 5 && cloud > 0.62f) c = Color.Lerp(c, ink, 0.4f);
                // Fibres très fines, dans la longueur.
                if (k > 0.2f && Mathf.Repeat(Mathf.Atan2(d.y, d.x) * 14f, 1f) < 0.14f) c = Darker(c, 0.88f);
                if (front) c = Shade(c, 1.35f);
                else if (rear) c = Darker(c, 0.75f);
                if (k > 0.9f) c = Color.Lerp(c, ink, 0.5f);
                if (over && p[x, y].a > 0.5f && k < 0.3f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.04f, 0.3f, k)));
                c.a = 1f;
                p[x, y] = c;
                // Ombre portée sur le ventre.
                if (over && y > 2 && !shape(x + 0.5f, y - 0.5f) && p[x, y - 1].a > 0.5f && k > 0.3f) p[x, y - 1] = Darker(p[x, y - 1], 0.72f);
            }
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        private static Color[,] StenopterygiusSlab()
        {
            Color[,] alive = Stenopterygius();
            Color[,] p = BlankSlab(StenoWidth + Margin * 2, StenoHeight + Margin * 2, 41);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            // L'ombre de la peau, un film presque noir autour des os : c'est par elle qu'on connaît la dorsale et la queue.
            for (int x = 0; x < StenoWidth; x++)
            for (int y = 0; y < StenoHeight; y++)
            {
                if (alive[x, y].a < 0.5f || !OnSlab(p, x + Margin, y + Margin)) continue;
                float film = 0.5f + (Mathf.PerlinNoise(x * 0.14f, y * 0.14f) - 0.5f) * 0.45f;
                p[x + Margin, y + Margin] = Color.Lerp(p[x + Margin, y + Margin], C(66, 54, 46), film);
            }

            Color shadow = Darker(BoneColor, 0.55f);
            MosaicPaddle(p, StenoFarFront, N(232, 76), shift, shadow);
            MosaicPaddle(p, StenoFarBack, N(126, 64), shift, shadow);

            // La colonne : des disques serrés, qui plongent dans le lobe du bas de la queue.
            Vector2 last = N(248f, StenoSpine(248f));
            for (float x = 248f; x > 46f; x -= Mathf.Lerp(2.6f, 4f, Mathf.InverseLerp(60f, 170f, x)))
            {
                var at = N(x, StenoSpine(x));
                float half = (StenoTop(x) - StenoLow(x)) * 0.5f;
                float size = Mathf.Lerp(1.6f, 3f, Mathf.InverseLerp(60f, 150f, x));
                float up = StenoTop(x) - at.y - size, down = at.y - StenoLow(x) - size;
                ThickBone(p, at + shift + N(0f, size), at + shift + N(-up * 0.3f, size + up * 0.55f), x > 110f ? 0.9f : 0.5f, shadow);
                if (x > 130f && x < 240f)
                {
                    // Longues côtes arquées, qui descendent presque jusqu'au ventre.
                    Vector2 from = at + shift - N(0f, size);
                    for (int k = 1; k <= 8; k++)
                    {
                        float t = k / 8f;
                        Vector2 rib = at + shift + N(-Mathf.Sin(t * Mathf.PI * 0.6f) * down * 0.36f, -size - down * 0.86f * t);
                        ThickBone(p, from, rib, 0.5f, shadow);
                        from = rib;
                    }
                }
                else if (x <= 130f) ThickBone(p, at + shift - N(0f, size), at + shift - N(half * 0.25f, size + down * 0.45f), 0.5f, shadow);
                DiscBone(p, at + shift, size, shadow);
                last = at;
            }

            var tip = N(17f, 33f);
            for (float t = 0.07f; t < 1f; t += 0.062f)
                DiscBone(p, Vector2.Lerp(last, tip, t) + shift + N(0f, Mathf.Sin(t * Mathf.PI) * 4f), Mathf.Lerp(1.5f, 0.7f, t), shadow);

            MosaicPaddle(p, StenoNearBack, N(117, 74), shift, shadow);
            MosaicPaddle(p, StenoNearFront, N(226, 84), shift, shadow);
            StenoSkull(p, shadow);
            p = Rock(p, blank, StenoWidth + StenoHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        private static float StenoSpine(float x) => Mathf.Lerp(StenoLow(x), StenoTop(x), Curve(x, 46f, 0.5f, 120f, 0.6f, 190f, 0.68f, 248f, 0.56f));

        private static void DiscBone(Color[,] p, Vector2 at, float size, Color shadow)
        {
            for (int x = Mathf.FloorToInt(at.x - size) - 1; x <= at.x + size + 1; x++)
            for (int y = Mathf.FloorToInt(at.y - size) - 1; y <= at.y + size + 1; y++)
            {
                if (!OnSlab(p, x, y)) continue;
                if (Oval(N(x, y), at.x, at.y, size * 0.62f, size + 0.3f)) p[x, y] = Color.Lerp(BoneColor, Shade(BoneLight, 1.25f), Mathf.InverseLerp(-size, size, y - at.y + (at.x - x)));
                else if (Oval(N(x, y), at.x + 0.8f, at.y - 0.6f, size * 0.62f, size + 0.3f)) p[x, y] = Color.Lerp(p[x, y], shadow, 0.6f);
            }
        }

        /// <summary>La palette d'un ichtyosaure : un bras court, puis des dizaines de petits os ronds serrés comme des pavés.</summary>
        private static void MosaicPaddle(Color[,] p, Vector2[] outline, Vector2 root, Vector2 shift, Color shadow)
        {
            var shape = CreatureShapes.Poly(Smooth(outline));
            Vector2 tip = root;
            foreach (Vector2 q in outline) if (Vector2.Distance(q, root) > Vector2.Distance(tip, root)) tip = q;
            Vector2 way = (tip - root).normalized, across = new Vector2(-way.y, way.x);
            float length = Vector2.Distance(tip, root);
            ThickBone(p, root + shift, root + shift + way * Mathf.Min(7f, length * 0.2f), 1.8f, shadow);
            int row = 0;
            for (float s = Mathf.Min(10f, length * 0.28f); s < length * 0.95f; s += Mathf.Lerp(3.6f, 2.6f, s / length), row++)
            {
                float size = Mathf.Lerp(1.5f, 0.8f, s / length);
                for (int k = -4; k <= 4; k++)
                {
                    Vector2 at = root + way * s + across * ((k + (row % 2) * 0.5f) * (size * 2f + 0.5f));
                    if (shape(at.x + across.x * 1.6f, at.y + across.y * 1.6f) && shape(at.x - across.x * 1.6f, at.y - across.y * 1.6f)) Pebble(p, at + shift, size, shadow);
                }
            }
        }

        private static void Pebble(Color[,] p, Vector2 at, float size, Color shadow)
        {
            for (int x = Mathf.FloorToInt(at.x - size) - 1; x <= at.x + size + 1; x++)
            for (int y = Mathf.FloorToInt(at.y - size) - 1; y <= at.y + size + 1; y++)
            {
                if (!OnSlab(p, x, y)) continue;
                if (Oval(N(x, y), at.x, at.y, size, size)) p[x, y] = y > at.y ? BoneLight : BoneColor;
                else if (Oval(N(x, y), at.x + 0.6f, at.y - 0.6f, size, size)) p[x, y] = Color.Lerp(p[x, y], shadow, 0.5f);
            }
        }

        private static void StenoSkull(Color[,] p, Color shadow)
        {
            Vector2 eye = N(257f, StenoLow(257f) + (StenoTop(257f) - StenoLow(257f)) * 0.6f);
            for (int x = 240; x < 318; x++)
            for (int y = 50; y < StenoHeight; y++)
            {
                if (!InSteno(x, y) || !OnSlab(p, x + Margin, y + Margin)) continue;
                float t = Mathf.InverseLerp(StenoLow(x), StenoTop(x), y), mouth = StenoMouth(x);
                if (t > 0.93f || (t < 0.1f && x < 285)) continue;
                if (x < 247f + Mathf.Pow(t * 2f - 1.1f, 2f) * 7f) continue;   // nuque arrondie
                Color c = Color.Lerp(BoneColor, Shade(BoneLight, 1.2f), Mathf.Clamp01(t + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.6f));
                if (x > 258 && Mathf.Abs(y - mouth) < 0.6f) c = shadow;
                if (x > 266 && x < 312 && Mathf.Abs(y - Mathf.Lerp(mouth, StenoTop(x), 0.55f)) < 0.4f && StenoTop(x) - mouth > 3f) c = Darker(BoneColor, 0.8f);
                if (Mathf.Abs(x - 249f - (y - eye.y) * 0.4f) < 0.5f) c = shadow;

                // L'orbite immense, et dedans l'anneau de plaques d'os qui soutenait l'œil.
                float d = Vector2.Distance(N(x, y), eye);
                if (d < 6.6f)
                {
                    float plate = Mathf.Repeat(Mathf.Atan2(y - eye.y, x - eye.x) / (Mathf.PI * 2f) * 11f, 1f);
                    c = d < 2.4f ? C(0.24f, 0.18f, 0.14f) : d < 5.4f ? (plate < 0.2f ? shadow : Shade(BoneLight, 1.15f)) : C(0.26f, 0.19f, 0.14f);
                }

                c.a = 1f;
                p[x + Margin, y + Margin] = c;
            }

            for (int x = 270; x < 315; x += 3)
            for (int o = -1; o <= 1; o += 2)
                if (OnSlab(p, x + Margin, 80)) Dot(p, N(x + (o > 0 ? 1 : 0), StenoMouth(x) + o * 1.1f) + N(Margin, Margin), C(0.86f, 0.74f, 0.56f));
        }
    }
}
