using System;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'Hallucigenia, petite bête à pattes molles du Cambrien : un corps en tuyau qui finit par une tête allongée, deux rangs
    /// de grands piquants sur le dos, sept paires de pattes à griffes et de fins tentacules sous le cou.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string HallucigeniaId = "hallucigenia-sparsa";
        private const int HalluWidth = 320;
        private const int HalluHeight = 196;

        private static readonly Color HalluSkin = C(152, 88, 62);
        private static readonly Color HalluInk = C(34, 18, 20);

        // Le corps : une échine arquée, de la queue (à gauche) à la tête qui penche vers le sol (à droite).
        private static float HalluSpine(float x) => Curve(x, 28f, 84f, 44f, 94f, 70f, 106f, 110f, 115f, 150f, 116f, 186f, 109f, 214f, 96f, 244f, 77f, 272f, 59f, 300f, 43f);
        private static float HalluHalf(float x) => Curve(x, 28f, 4f, 40f, 6.4f, 70f, 9.6f, 110f, 11.4f, 160f, 11f, 200f, 9f, 232f, 7.4f, 258f, 7.4f, 276f, 8.8f, 290f, 8.6f, 300f, 7f);

        private static Vector2 HalluNormal(float x) => new Vector2(HalluSpine(x - 2f) - HalluSpine(x + 2f), 4f).normalized;

        /// <summary>Un point du corps : <paramref name="t"/> vaut 1 sur le dos, -1 sous le ventre.</summary>
        private static Vector2 HalluAt(float x, float t) => new Vector2(x, HalluSpine(x)) + HalluNormal(x) * (HalluHalf(x) * t);

        private static Color[,] Hallucigenia()
        {
            var p = new Color[HalluWidth, HalluHeight];
            float[] spines = { 54f, 79f, 104f, 130f, 156f, 182f, 206f }, lean = { 151f, 130f, 112f, 98f, 85f, 70f, 49f }, tall = { 56f, 64f, 70f, 72f, 70f, 66f, 58f };
            float[] legs = { 40f, 62f, 86f, 112f, 138f, 164f, 188f }, step = { -112f, -106f, -98f, -93f, -88f, -82f, -76f }, reach = { 62f, 76f, 85f, 90f, 91f, 86f, 78f };
            float[] beard = { 209f, 220f, 231f, 242f };

            // Le rang du fond : piquants, pattes et tentacules, dans l'ombre du corps.
            for (int i = 0; i < spines.Length; i++) HalluThorn(p, i, HalluAt(spines[i] + 10f, 0.7f), lean[i] - 11f, tall[i] * 0.9f, false);
            for (int i = 0; i < legs.Length; i++) HalluLeg(p, i, HalluAt(legs[i] + 12f, -0.5f), step[i] + (i % 2 == 0 ? 11f : -9f), reach[i] * 0.93f, false);
            for (int i = 0; i < beard.Length; i++) HalluFeeler(p, i, HalluAt(beard[i] + 6f, -0.6f), -84f + i * 5f, 44f - i * 5f, false);

            HalluBody(p);
            HalluHead(p);

            for (int i = 0; i < beard.Length; i++) HalluFeeler(p, i + 4, HalluAt(beard[i], -0.55f), -104f + i * 6f, 50f - i * 5f, true);
            for (int i = 0; i < legs.Length; i++) HalluLeg(p, i + 7, HalluAt(legs[i], -0.25f), step[i] + (i % 2 == 0 ? -7f : 8f), reach[i], true);
            for (int i = 0; i < spines.Length; i++) HalluThorn(p, i + 7, HalluAt(spines[i], 0.5f), lean[i], tall[i], true);

            Body(p, 130f, 1.5f, 2.5f, 1.6f, 0f, C(22, 12, 16), 0.6f);
            PixelArt.SelectiveOutline(p, C(22, 12, 16), 0.6f);
            return p;
        }

        private static void HalluBody(Color[,] p)
        {
            Color back = C(84, 40, 36), side = HalluSkin, belly = C(214, 160, 116), blotch = C(58, 30, 30);
            for (int x = 20; x < 312; x++)
            for (int y = 20; y < 140; y++)
            {
                // Le point de l'échine le plus proche, en suivant la pente.
                float at = x;
                for (int k = 0; k < 3; k++)
                {
                    Vector2 n0 = HalluNormal(Mathf.Clamp(at, 28f, 300f));
                    at = x - n0.x * ((y - HalluSpine(Mathf.Clamp(at, 28f, 300f))) / Mathf.Max(0.5f, n0.y));
                }

                float on = Mathf.Clamp(at, 28f, 300f);
                Vector2 d = new Vector2(x, y) - new Vector2(on, HalluSpine(on)), n = HalluNormal(on);
                float half = HalluHalf(on), t = Vector2.Dot(d, n) / half;
                if (d.magnitude > half) continue;
                float cloud = Mathf.PerlinNoise(on * 0.07f + 4f, t * 1.1f + 7f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.33f, y * 0.33f + 12f) - 0.5f;
                float tone = 0.5f + 0.5f * Mathf.Sin((t + 0.18f) * 1.35f) + cloud * 0.2f + grain * 0.22f;

                // Le dos brun-rouge, le ventre clair ; la tête et le cou plus roux.
                Color skin = Color.Lerp(side, C(186, 106, 66), Mathf.InverseLerp(205f, 270f, on));
                Color c = t > -0.1f ? Color.Lerp(skin, back, Mathf.InverseLerp(0.15f, 1f, t + cloud) * 0.75f) : Color.Lerp(skin, belly, Mathf.InverseLerp(-0.15f, -0.8f, t + cloud * 0.6f) * 0.55f);
                c = Shade(c, 0.62f + tone * 0.5f);

                // Anneaux fins de la peau molle, qui s'effacent vers la tête.
                float ring = Mathf.Repeat(on / 4.2f + t * t * 0.35f, 1f), soft = Mathf.InverseLerp(290f, 225f, on);
                if (ring < 0.24f) c = Darker(c, 1f - 0.2f * soft);
                else if (ring < 0.48f && t > 0f) c = Shade(c, 1f + 0.08f * soft);

                // Marbrures sombres, surtout au pied des piquants.
                float spot = Mathf.PerlinNoise(x * 0.12f + 30f, y * 0.15f + 5f) + (t > 0f ? 0.1f : -0.06f);
                if (on < 222f && spot > 0.6f) c = Color.Lerp(c, blotch, Mathf.InverseLerp(0.6f, 0.72f, spot) * 0.8f);
                if (Hash(x, y, 91) > 0.955f) c = Shade(c, 1.2f); else if (Hash(x, y, 92) > 0.955f) c = Darker(c, 0.8f);
                if (t > 0.5f && t < 0.72f && Hash(x / 2, 3, 93) > 0.35f) c = Shade(c, 1.13f);
                c.a = 1f;
                p[x, y] = c;
            }

            Still(p, "Corps");
        }

        /// <summary>Une petite tête sans cou marqué : un oeil tout simple et le fameux sourire.</summary>
        private static void HalluHead(Color[,] p)
        {
            for (float k = 0f; k <= 1f; k += 0.04f)
            {
                Vector2 q = HalluAt(Mathf.Lerp(304.5f, 293f, k), -0.22f - 0.36f * Mathf.Sin(k * Mathf.PI) - 0.1f * k);
                Dot(p, q, C(62, 26, 26));
                if (k > 0.2f && k < 0.8f) Dot(p, q - new Vector2(0f, 1f), C(220, 150, 104));
            }

            Vector2 e = HalluAt(288f, 0.34f);
            e = new Vector2(Mathf.Round(e.x), Mathf.Round(e.y));
            Disc(p, e.x, e.y, 3.6f, C(112, 58, 42));
            Disc(p, e.x, e.y, 2.8f, C(226, 180, 120));
            Still(p, "Tête");
            Disc(p, e.x, e.y, 1.9f, C(14, 10, 14));
            Dot(p, e + new Vector2(-1f, 1f), Color.white);
            EyeMoves(p, e, 3.2f, 3.2f, C(176, 100, 64));
        }

        // =====================================================================
        // Piquants, pattes, tentacules
        // =====================================================================

        /// <summary>Un membre courbe et effilé : <paramref name="paint"/> reçoit l'avancée (0 à 1), le travers (-1 à 1), la lumière et le pixel.</summary>
        private static Vector2 HalluTube(Color[,] p, Vector2 start, float heading, float bend, float length, float r0, float r1, float power, Color edge, Func<float, float, float, int, int, Color> paint)
        {
            const float step = 0.35f;
            int count = Mathf.CeilToInt(length / step);
            for (int pass = 0; pass < 2; pass++)
            {
                Vector2 q = start;
                for (int i = 0; i <= count; i++)
                {
                    float t = i / (float)count, a = (heading + bend * t) * Mathf.Deg2Rad, r = Mathf.Lerp(r0, r1, Mathf.Pow(t, power));
                    var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    var n = new Vector2(-way.y, way.x);
                    if (pass == 0)
                    {
                        if (t > 0.08f) Disc(p, q.x, q.y, r + 0.9f, edge);
                    }
                    else
                    {
                        for (float s = -r; s <= r; s += 0.35f)
                        {
                            float u = s / r;
                            int x = Mathf.RoundToInt(q.x + n.x * s), y = Mathf.RoundToInt(q.y + n.y * s);
                            Color c = paint(t, u, u * (n.y * 0.7f - n.x * 0.6f), x, y);
                            c.a = 1f;
                            PixelArt.Set(p, x, y, c);
                        }
                    }

                    if (i < count) q += way * step;
                    else if (pass == 1) return q;
                }
            }

            return start;
        }

        /// <summary>Un grand piquant dur, posé sur un bourrelet : presque noir à la base, bagué, ivoire à la pointe.</summary>
        private static void HalluThorn(Color[,] p, int index, Vector2 from, float heading, float length, bool near)
        {
            float dim = near ? 1f : 0.74f;
            Color edge = Color.Lerp(HalluInk, HalluSkin, 0.015f * (index + 1));
            Color dark = C(66, 44, 42), horn = C(172, 128, 84), ivory = C(246, 232, 198);
            Disc(p, from.x, from.y, 5.6f, edge);
            Disc(p, from.x, from.y, 4.7f, Darker(C(112, 62, 48), dim));
            Disc(p, from.x - 1f, from.y + 1.2f, 2.6f, Darker(C(170, 104, 72), dim));
            float bend = Mathf.Lerp(-10f, 10f, Mathf.InverseLerp(50f, 150f, heading));
            HalluTube(p, from, heading, bend, length, 3.7f, 0.55f, 0.9f, edge, (t, u, lit, x, y) =>
            {
                Color c = t < 0.55f ? Color.Lerp(dark, horn, Mathf.InverseLerp(0.12f, 0.55f, t)) : Color.Lerp(horn, ivory, Mathf.InverseLerp(0.55f, 0.82f, t));
                float band = Mathf.PerlinNoise(t * 9f + index * 3.7f, 1f);
                if (t > 0.2f && t < 0.8f && band > 0.56f) c = Color.Lerp(c, dark, 0.7f);
                c = Shade(c, 0.94f + lit * 0.5f);
                if (Mathf.Abs(u - 0.2f) < 0.12f) c = Shade(c, 1.12f);
                return Darker(c, dim);
            });
            Swing(p, "Piquant", from, 3.2f, length, 0.2f, 0.5f, index * 0.7f, 0.5f);
        }

        /// <summary>Une longue patte molle, annelée, qui pâlit vers le bas et finit par deux griffes.</summary>
        private static void HalluLeg(Color[,] p, int index, Vector2 from, float heading, float length, bool near)
        {
            float dim = near ? 1f : 0.66f, bend = index % 3 == 0 ? 30f : index % 3 == 1 ? -34f : 22f;
            Color edge = Color.Lerp(HalluInk, HalluSkin, 0.013f * (index + 1)), pale = C(226, 172, 122);
            Vector2 foot = HalluTube(p, from, heading - bend * 0.55f, bend, length, 4.7f, 1.7f, 0.6f, edge, (t, u, lit, x, y) =>
            {
                Color c = Color.Lerp(HalluSkin, pale, Mathf.InverseLerp(0.1f, 0.75f, t));
                c = Shade(c, 0.94f + lit * 0.55f + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.22f);
                if (Mathf.Repeat(t * length / 4f + u * u * 0.4f, 1f) < 0.26f) c = Darker(c, 0.82f);
                if (t > 0.9f) c = Darker(c, 0.8f);
                return Darker(c, dim);
            });

            // Les deux griffes.
            for (int k = -1; k <= 1; k += 2)
            {
                Vector2 tip = foot + new Vector2(k * 3.2f + 1.5f, -4.6f);
                Line(p, foot + new Vector2(k * 1.6f, 0f), tip, edge);
                Line(p, foot + new Vector2(k * 1.6f + 1f, 0f), tip + new Vector2(0f, 1f), Darker(C(92, 58, 48), dim));
            }

            Swing(p, "Patte", from, 9f, length, 0.25f, 0.5f, index * 2.2f, 1f);
        }

        /// <summary>Un tentacule tout fin, sous le cou : il porte la nourriture à la bouche.</summary>
        private static void HalluFeeler(Color[,] p, int index, Vector2 from, float heading, float length, bool near)
        {
            float dim = near ? 1f : 0.72f;
            Color edge = Color.Lerp(HalluInk, HalluSkin, 0.02f * (index + 1)), pale = C(240, 206, 160);
            HalluTube(p, from, heading, index % 2 == 0 ? -34f : 26f, length, 2.1f, 0.7f, 0.8f, edge, (t, u, lit, x, y) =>
                Darker(Shade(Color.Lerp(C(196, 128, 88), pale, Mathf.InverseLerp(0f, 0.4f, t)), 1f + lit * 0.4f), dim));
            Swing(p, "Tentacule", from, 12f, length, 0.9f, 1.8f, index * 1.3f, 1f);
        }
    }
}
