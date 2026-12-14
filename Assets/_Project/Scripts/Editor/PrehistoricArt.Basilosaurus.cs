using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Basilosaurus, baleine de l'Éocène au corps de serpent de mer : dos brun ardoise, ventre blanc effiloché, cou
    /// plissé, longue gueule aux dents de deux sortes, pattes arrière minuscules et queue à deux lobes couchés.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string BasilosaurusId = "basilosaurus-isis";
        private const int BasiloWidth = 384;
        private const int BasiloHeight = 150;
        private const float BasiloTilt = 13f;
        private const float BasiloGape = -22f;
        private const float BasiloScale = 1.08f;
        private static readonly Vector2 BasiloJaw = new Vector2(312f, 79f);

        private static readonly Vector3[] BasiloLine =
        {
            new Vector3(22f, 42f, 2.6f), new Vector3(27f, 60f, 4.6f), new Vector3(38f, 81f, 7.2f), new Vector3(56f, 99f, 10f),
            new Vector3(80f, 110f, 12.8f), new Vector3(107f, 112f, 15f), new Vector3(135f, 106f, 16.8f), new Vector3(163f, 95f, 18.5f),
            new Vector3(191f, 83f, 20f), new Vector3(219f, 73f, 21.5f), new Vector3(246f, 68f, 22f), new Vector3(270f, 69f, 20.5f),
            new Vector3(287f, 74f, 17.5f), new Vector3(298f, 78f, 15.5f),
        };

        private static readonly Vector2[] BasiloNearPaddle = { N(288, 70), N(286, 59), N(278, 50), N(266, 43), N(256, 40), N(251, 42), N(254, 48), N(261, 55), N(267, 63), N(272, 72) };
        private static readonly Vector2[] BasiloFarPaddle = { N(298, 68), N(303, 58), N(304, 49), N(300, 43), N(296, 45), N(292, 52), N(285, 60) };
        private static readonly Vector2[] BasiloLeg = { N(130, 97), N(127, 90), N(121, 85), N(115, 83), N(113, 85), N(116, 89), N(119, 94), N(122, 100) };
        private static readonly Vector2[] BasiloNearFluke = { N(25, 58), N(32, 50), N(42, 41), N(51, 29), N(52, 21), N(45, 22), N(34, 28), N(25, 33), N(20, 40) };
        private static readonly Vector2[] BasiloFarFluke = { N(24, 56), N(16, 51), N(8, 41), N(4, 29), N(6, 24), N(12, 28), N(18, 33), N(24, 38) };

        private static Vector2 BasiloHead(float u, float v, float turn = 0f)
        {
            float a = (BasiloTilt + turn) * Mathf.Deg2Rad;
            return BasiloJaw + BasiloScale * new Vector2(u * Mathf.Cos(a) - v * Mathf.Sin(a), u * Mathf.Sin(a) + v * Mathf.Cos(a));
        }

        private static Vector2 BasiloLocal(float x, float y, float turn = 0f)
        {
            float a = (BasiloTilt + turn) * Mathf.Deg2Rad;
            Vector2 d = (new Vector2(x, y) - BasiloJaw) / BasiloScale;
            return new Vector2(d.x * Mathf.Cos(a) + d.y * Mathf.Sin(a), -d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
        }

        // Profils : crâne bas, narines en bosse au milieu du long museau droit.
        private static float BasiloSkullTop(float u) => Curve(u, -16f, 16f, -6f, 14.6f, 4f, 13.6f, 11f, 12f, 19f, 9f, 26f, 7.8f, 31f, 8f, 36f, 6.6f, 47f, 5f, 55f, 4f, 59f, 1.5f);
        private static float BasiloSkullLow(float u) => Curve(u, -16f, -3f, 0f, 0f, 14f, -0.5f, 34f, 0.2f, 59f, 0f);
        private static float BasiloJawTop(float u) => Curve(u, -13f, 5f, 0f, 0.6f, 18f, 0.6f, 55f, 0.2f);
        private static float BasiloJawLow(float u) => Curve(u, -13f, -14.5f, -5f, -13.5f, 8f, -9.6f, 22f, -6.6f, 38f, -4.6f, 50f, -3.6f, 55f, -1f);

        private static Color[,] Basilosaurus()
        {
            var p = new Color[BasiloWidth, BasiloHeight];
            List<SpinePoint> spine = Spine(BasiloLine);
            Color back = C(70, 60, 66), side = C(116, 100, 104), belly = C(228, 226, 212), ink = C(34, 28, 34);

            BasiloFin(p, BasiloFarPaddle, N(294, 68), C(72, 62, 68), ink, 3, false);
            Swing(p, "Patte", N(296, 68), 14f, 28f, 0.4f, 0.6f, 0.5f);
            BasiloFin(p, BasiloFarFluke, N(24, 54), C(66, 57, 64), ink, 4, false);
            Swing(p, "Queue", N(24, 54), 16f, 34f, 0.5f, 0.6f, 2.2f);

            for (int x = 0; x < BasiloWidth; x++)
            for (int y = 0; y < BasiloHeight; y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                float s = at.Length / spine[spine.Count - 1].Length, high = v * at.Half;
                // Tout est étiré dans la longueur : le blanc s'effiloche, la peau garde des traînées de nage.
                float brush = Mathf.PerlinNoise(at.Length * 0.055f + 7f, high * 0.42f + 50f) - 0.5f;
                float fine = Mathf.PerlinNoise(at.Length * 0.16f + 31f, high * 1.1f + 80f) - 0.5f;
                float border = Mathf.Lerp(-0.62f, -0.34f, Mathf.Sin(Mathf.Clamp01(s) * Mathf.PI)) + brush * 0.55f + fine * 0.35f;
                Color skin = Color.Lerp(side, back, Mathf.Clamp01(Mathf.InverseLerp(-0.35f, 0.7f, v + brush * 0.7f)));
                skin = Shade(skin, 1f + fine * 0.42f);
                float white = Mathf.InverseLerp(border + 0.1f, border - 0.12f, v) * Mathf.InverseLerp(0.06f, 0.2f, s) * (1f - 0.7f * Mathf.InverseLerp(0.93f, 1f, s));
                Color c = Color.Lerp(skin, Color.Lerp(belly, C(204, 208, 200), Mathf.Clamp01(0.3f + fine * 1.4f)), white);

                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                float light = 0.64f + 0.5f * Mathf.Clamp01(up.x * -0.32f + up.y * 0.6f + round * 0.7f);
                if (v > 0.42f && v < 0.64f) light += 0.16f + fine * 0.2f;   // reflet mouillé le long du dos
                c = Shade(c, light);
                if (v < -0.55f) c = Color.Lerp(c, C(150, 142, 126), Mathf.InverseLerp(-0.55f, -1f, v) * 0.75f);

                // Grains clairs, petites cicatrices rondes, et plis profonds du cou.
                float grain = Hash(x, y, 83);
                if (grain > 0.95f) c = Shade(c, 1.2f); else if (grain < 0.07f) c = Darker(c, 0.88f);
                float fold = Mathf.Repeat(at.Length * 0.19f - v * v * 0.6f + brush * 0.5f, 1f), neck = Mathf.InverseLerp(0.87f, 0.91f, s) * Mathf.InverseLerp(0.75f, 0.4f, v);
                if (fold < 0.2f) c = Color.Lerp(c, ink, neck * 0.65f);
                else if (fold < 0.42f) c = Color.Lerp(c, Shade(c, 1.28f), neck);
                if (white > 0.3f) c = Color.Lerp(c, C(Mathf.Min(1f, c.grayscale * 1.06f), c.grayscale * 1.02f, c.grayscale * 0.92f), white * 0.8f);   // blanc crème, sans bleu
                if (v > 0.93f) c = Color.Lerp(c, ink, 0.35f);
                c.a = 1f;
                p[x, y] = c;
            }

            // Une crête basse de lambeaux de peau, de la queue au milieu du dos, de moins en moins haute.
            for (int i = 70; i < 330; i += 11)
            {
                Vector2 up = new Vector2(-spine[i].Along.y, spine[i].Along.x);
                float tall = 1.5f * Mathf.Sin(Mathf.InverseLerp(50f, 350f, i) * Mathf.PI) + 0.8f;
                for (int k = 0; k < 9; k++)
                {
                    SpinePoint q = spine[i + k];
                    Vector2 foot = q.At + up * q.Half;
                    Line(p, foot, foot + up * tall * (1f - k / 9f), k == 0 ? ink : k < 4 ? side : back);
                }
            }

            Still(p, "Corps");
            BasiloHeadArt(p, back, side, belly, ink);
            Still(p, "Museau");
            BasiloFin(p, BasiloNearFluke, N(25, 54), C(92, 80, 86), ink, 5, false);
            Swing(p, "Queue", N(25, 54), 16f, 42f, 0.5f, 0.6f, 2f);
            BasiloFin(p, BasiloLeg, N(125, 98), C(104, 90, 94), ink, 6, true);
            Swing(p, "Petite patte", N(126, 97), 13f, 18f, 0.3f, 0.5f, 1f);
            BasiloFin(p, BasiloNearPaddle, N(279, 70), C(96, 83, 88), ink, 7, true);
            Swing(p, "Patte", N(280, 68), 16f, 40f, 0.4f, 0.6f, 0f);
            Body(p, 265f, 8f, 2f, 3.6f, 0f, C(20, 16, 22), 0.6f);
            PixelArt.SelectiveOutline(p, C(20, 16, 22), 0.6f);
            return p;
        }

        /// <summary>Nageoire de baleine : peau épaisse et lisse, bord d'attaque arrondi et clair, quelques traînées et éraflures.</summary>
        private static void BasiloFin(Color[,] p, Vector2[] outline, Vector2 root, Color skin, Color ink, int seed, bool over)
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
                float brush = Mathf.PerlinNoise(angle * 9f + seed * 5f + 40f, k * 3f) - 0.5f;
                Color c = Shade(Color.Lerp(skin, Darker(skin, 0.74f), k), 1.02f + brush * 0.5f);
                if (!shape(x - 1.5f, y + 2f)) c = Shade(c, 1.3f);
                else if (!shape(x + 2.5f, y - 1f)) c = Darker(c, 0.74f);
                if (Hash(x, y, 84) > 0.95f) c = Shade(c, 1.18f);
                if (over && k < 0.36f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.36f, k)));
                else if (over && (!shape(x + 1.5f, y + 0.5f) || !shape(x - 0.5f, y + 0.5f))) c = Color.Lerp(c, ink, 0.45f);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static void BasiloHeadArt(Color[,] p, Color back, Color side, Color belly, Color ink)
        {
            Color throat = C(44, 18, 24), flesh = C(182, 96, 94), gum = C(128, 70, 74);
            for (int x = 285; x < BasiloWidth; x++)
            for (int y = 30; y < BasiloHeight; y++)
            {
                Vector2 q = BasiloLocal(x, y), j = BasiloLocal(x, y, BasiloGape);
                bool skull = q.x >= -16f && q.x <= 59f && q.y <= BasiloSkullTop(q.x) && q.y >= BasiloSkullLow(q.x);
                bool jaw = !skull && j.x >= -13f && j.x <= 55f && j.y <= BasiloJawTop(j.x) && j.y >= BasiloJawLow(j.x);
                if (!skull && !jaw)
                {
                    if (q.x > -5f && q.x < 15f && q.y < 1.5f && j.y > -1f) p[x, y] = Color.Lerp(throat, flesh, Mathf.InverseLerp(7f, 17f, q.x) * 0.4f);
                    continue;
                }

                float u = skull ? q.x : j.x, w = skull ? q.y : j.y;
                float top = skull ? BasiloSkullTop(u) : BasiloJawTop(u), low = skull ? BasiloSkullLow(u) : BasiloJawLow(u);
                float t = Mathf.InverseLerp(low, top, w), brush = Mathf.PerlinNoise(u * 0.1f + 20f, w * 0.6f + 20f) - 0.5f;
                Color c;
                if (skull)
                {
                    c = Color.Lerp(side, back, Mathf.Clamp01(t * 1.5f - 0.2f + brush));
                    if (u > 2f && t < 0.26f + brush * 0.25f) c = Color.Lerp(c, belly, 0.5f);
                    if (u > 1f && w - low < 1.2f) c = gum;
                }
                else
                {
                    c = Color.Lerp(belly, side, Mathf.InverseLerp(0.45f, 0.8f, t + brush * 0.5f) * 0.8f);
                    c = Color.Lerp(c, C(188, 202, 206), Mathf.Clamp01(brush));
                    if (u > 2f && u < 51f && top - w < 2.6f) c = Color.Lerp(flesh, throat, Mathf.InverseLerp(18f, 3f, u));
                    if (t < 0.18f) c = Color.Lerp(c, C(130, 126, 124), 0.55f);
                }

                float round = t * 2f - 1f;
                c = Shade(c, 0.74f + 0.46f * Mathf.Clamp01(round * 0.5f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f));
                if (Hash(x, y, 85) > 0.93f) c = Darker(c, 0.86f);
                if (u < -1f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(skull ? -16f : -13f, -1f, u)));
                c.a = 1f;
                p[x, y] = c;
            }

            Mouth(p, () => BasiloTeeth(p, C(240, 234, 212)), (x, y) =>
            {
                Vector2 q = BasiloLocal(x, y), j = BasiloLocal(x, y, BasiloGape);
                bool skull = q.x >= -16f && q.x <= 59f && q.y <= BasiloSkullTop(q.x) && q.y >= BasiloSkullLow(q.x);
                return !skull && j.x >= -13f && j.x <= 55f && j.y <= BasiloJawTop(j.x) && j.y >= BasiloJawLow(j.x);
            }, BasiloJaw, BasiloGape);

            // Petit œil brun et doux, bas sur la tête, cerné de plis ; narines en fente au milieu du museau.
            Vector2 eye = BasiloHead(5.5f, 6.8f);
            for (float a = 0.1f; a < 3f; a += 0.08f) Dot(p, eye + new Vector2(Mathf.Cos(a) * 5f, Mathf.Sin(a) * 4.2f), C(146, 130, 132));
            Disc(p, eye.x, eye.y, 3.1f, ink);
            Disc(p, eye.x, eye.y, 1.9f, C(126, 78, 42));
            Still(p, "Oeil");
            Disc(p, eye.x, eye.y, 1f, C(12, 10, 10));
            Dot(p, eye + new Vector2(-1f, 1f), Color.white);
            EyeMoves(p, eye, 3.2f, 3.2f, C(92, 80, 86));
            for (float u = 27.5f; u <= 31f; u += 0.4f) Dot(p, BasiloHead(u, 6.4f + (u - 27.5f) * 0.1f), ink);
            for (float u = 12f; u < 26f; u += 0.4f) Dot(p, BasiloHead(u, Mathf.Lerp(5.8f, 4.6f, (u - 12f) / 14f)), Darker(side, 0.8f));
        }

        /// <summary>Devant, des crocs pointus ; derrière, de larges triangles dentelés. C'est la marque de ces premières baleines.</summary>
        private static void BasiloTeeth(Color[,] p, Color color)
        {
            for (int jaw = 0; jaw < 2; jaw++)
            {
                float turn = jaw == 0 ? 0f : BasiloGape, way = jaw == 0 ? -1f : 1f;
                if (NotThisJaw(way)) continue;
                for (int i = 0; i < 6; i++)
                {
                    float u = 33f + i * 4.2f - jaw * 2.2f;
                    if (u > 57f - jaw * 4f) continue;
                    float root = jaw == 0 ? BasiloSkullLow(u) + 0.4f : BasiloJawTop(u) - 0.4f, size = 5f - i % 2 * 0.8f;
                    for (float s = 0f; s <= size; s += 0.3f)
                    for (float o = -1.2f * (1f - s / size) - 0.1f; o <= 1.2f * (1f - s / size) + 0.1f; o += 0.35f)
                        Dot(p, BasiloHead(u + o - s * s / size * 0.35f, root + way * s, turn), o < -0.2f ? Darker(color, 0.76f) : color);
                }

                for (int i = 0; i < 4; i++)
                {
                    float u = 12f + i * 5.6f - jaw * 2.6f + jaw * 2f, root = jaw == 0 ? BasiloSkullLow(u) + 0.4f : BasiloJawTop(u) - 0.4f, size = 3.4f + i * 0.3f;
                    for (float s = 0f; s <= size; s += 0.3f)
                    {
                        float half = 2.4f * (1f - s / size) + (Mathf.Repeat(s, 1.5f) < 0.7f ? 0.5f : 0f);
                        for (float o = -half; o <= half; o += 0.35f) Dot(p, BasiloHead(u + o, root + way * s, turn), o < -half * 0.4f ? Darker(color, 0.76f) : color);
                    }
                }
            }
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        private static Color[,] BasilosaurusSlab()
        {
            Color[,] alive = Basilosaurus();
            Color[,] p = BlankSlab(BasiloWidth + Margin * 2, BasiloHeight + Margin * 2, 17);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < BasiloWidth; x++)
            for (int y = 0; y < BasiloHeight; y++)
                if (alive[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = Darker(p[x + Margin, y + Margin], 0.84f);

            Color shadow = Darker(BoneColor, 0.62f);
            GreatPaddle(p, BasiloFarPaddle, N(295, 66), shift, shadow);
            // Des vertèbres longues comme des tambours ; les côtes seulement dans la poitrine, tout à l'avant.
            SpineBones(p, Spine(BasiloLine), shift, 0.68f, 0.93f, false, 0.34f, 1.9f);
            GreatPaddle(p, BasiloNearPaddle, N(278, 64), shift, shadow);
            // Les pattes arrière, minuscules mais complètes : bassin, fémur, tibia, trois orteils.
            ThickBone(p, N(130, 99) + shift, N(123, 98) + shift, 0.5f, shadow);
            ThickBone(p, N(125, 95) + shift, N(121, 92) + shift, 0.5f, shadow);
            ThickBone(p, N(120, 90) + shift, N(118, 88) + shift, 0.5f, shadow);
            for (int toe = 0; toe < 3; toe++) ThickBone(p, N(117, 88 - toe * 1.6f) + shift, N(115, 87 - toe * 1.6f) + shift, 0.2f, shadow);

            for (int x = 285; x < BasiloWidth; x++)
            for (int y = 30; y < BasiloHeight; y++)
            {
                Vector2 q = BasiloLocal(x, y), j = BasiloLocal(x, y, BasiloGape);
                bool skull = q.x >= -12f + (q.y - 7f) * (q.y - 7f) * 0.07f && q.x <= 58f && q.y <= BasiloSkullTop(q.x) - 1.2f && q.y >= BasiloSkullLow(q.x) + (q.x < 14f ? 2f : 0.5f);
                bool jaw = !skull && j.x >= -6f && j.x <= 54f && j.y <= BasiloJawTop(j.x) && j.y >= BasiloJawLow(j.x) * 0.7f;
                int px = x + Margin, py = y + Margin;
                if ((!skull && !jaw) || !OnSlab(p, px, py)) continue;
                float t = skull ? Mathf.InverseLerp(BasiloSkullLow(q.x), BasiloSkullTop(q.x), q.y) : Mathf.InverseLerp(BasiloJawLow(j.x) * 0.7f, BasiloJawTop(j.x), j.y);
                Color c = Color.Lerp(BoneColor, Shade(BoneLight, 1.18f), Mathf.Clamp01(t * 1.2f + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.7f));
                if (t < 0.16f) c = Darker(c, 0.78f);
                if (Hash(x, y, 51) > 0.95f) c = Darker(c, 0.82f);
                if (skull ? Mathf.Abs(q.x - 15f - (q.y - 5f) * 0.8f) < 0.5f || (q.x > 16f && q.x < 52f && Mathf.Abs(q.y - BasiloSkullTop(q.x) * 0.45f) < 0.4f) : Mathf.Abs(j.x - 12f + j.y * 0.8f) < 0.5f) c = shadow;
                if (skull && (Oval(q, -4.5f, 8.2f, 5.4f, 3.8f) || Oval(q, 6f, 7f, 3.6f, 3f) || Oval(q, 29f, 6f, 3.4f, 1.1f)))
                    c = Oval(q, -4.5f, 8.2f, 4f, 2.5f) || Oval(q, 6f, 7f, 2.3f, 1.8f) ? C(0.30f, 0.23f, 0.17f) : C(0.40f, 0.30f, 0.21f);
                c.a = 1f;
                p[px, py] = c;
            }

            var teeth = new Color[BasiloWidth, BasiloHeight];
            BasiloTeeth(teeth, C(0.38f, 0.26f, 0.18f));
            for (int x = 0; x < BasiloWidth; x++)
            for (int y = 0; y < BasiloHeight; y++)
                if (teeth[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = teeth[x, y];

            p = Rock(p, blank, BasiloWidth + BasiloHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
