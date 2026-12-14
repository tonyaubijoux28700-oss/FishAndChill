using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Palaeophis, serpent de mer géant de l'Éocène : un long corps qui ondule, le dos couvert de selles bleu nuit en dents de
    /// scie, les flancs vert jaune pâle, une tête de python à la gueule immense et une queue aplatie en rame.
    /// Dessiné dans les mesures du corps (distance depuis le museau, écart à l'échine) puis posé sur sa vague.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string PalaeophisId = "palaeophis-colossaeus";
        private const int PalaWidth = 384;
        private const int PalaHeight = 132;
        private const float PalaHinge = 44f;

        private static readonly BodyWave PalaWave = new BodyWave { Center = 374f, Axis = 64f, Coil = 30f, Period = 190f, Phase = 0.9f, Girth = 42f };
        private static readonly Color PalaNight = C(34, 52, 68);
        private static readonly Color PalaGrey = C(100, 120, 112);
        private static readonly Color PalaPale = C(190, 190, 136);
        private static readonly Color PalaBelly = C(226, 214, 160);
        private static readonly Color PalaInk = C(16, 24, 32);

        private static float PalaHalf(float s) => Curve(s, 0f, 5f, 4f, 8.6f, 12f, 12f, 24f, 15f, 38f, 16.4f, 50f, 14.6f, 64f, 12.2f, 82f, 12.6f, 110f, 14.2f, 160f, 16f, 230f, 15.4f, 300f, 12f, 350f, 8.6f, 378f, 8.4f, 396f, 7.6f, 410f, 4.4f, 418f, 0.6f);
        private const float PalaLength = 418f;

        /// <summary>La fente de la gueule, en écart à l'échine.</summary>
        private static float PalaMouth(float s) => Curve(s, -2f, -2.6f, 8f, -3.4f, 20f, -5.6f, 33f, -6f, 44f, -2.4f);

        private static Color[,] Palaeophis()
        {
            var p = new Color[PalaWidth, PalaHeight];
            var curve = new SerpentCurve(PalaWave);

            // La mâchoire d'abord, ses dents cachées derrière la lèvre du haut.
            PalaPaint(p, curve, true);
            for (int i = 0; i < 8; i++) PalaTooth(p, curve, 5f + i * 4.4f, 0.6f, 4.6f - i * 0.3f, 1f);
            if (Cutting)
                BeastCutter.Active.Cut(p, new BeastPart { Name = "Mâchoire", Move = BeastMove.Jaw, Pivot = curve.ToImage(PalaHinge, -5f), Amount = -36f, Soft = 14f, Flex = 0.8f });

            PalaPaint(p, curve, false);
            for (int i = 0; i < 7; i++) PalaTooth(p, curve, 3f + i * 4.6f, -0.4f, (i == 1 ? 6.6f : 4.4f) - i * 0.26f, -1f);
            Still(p, "Corps");
            PalaFace(p, curve);
            if (Cutting)
            {
                Still(p, "Reste");
                BeastCutter.Active.Wave = PalaWave;
                BeastCutter.Active.Ink = PalaInk;
                BeastCutter.Active.InkForce = 0.6f;
            }

            PixelArt.SelectiveOutline(p, PalaInk, 0.6f);
            return p;
        }

        private static void PalaPaint(Color[,] p, SerpentCurve curve, bool jaw)
        {
            for (int x = 0; x < PalaWidth; x++)
            for (int y = 0; y < PalaHeight; y++)
            {
                curve.ToBody(x, y, out float s, out float d);
                if (s < 0f || s > PalaLength) continue;
                float half = PalaHalf(s), u = d / half;
                if (Mathf.Abs(u) > 1f) continue;
                bool below = s < PalaHinge && d < PalaMouth(s);
                if (below != jaw) continue;
                // Le menton s'arrête un peu avant le museau.
                if (jaw && s < 1.6f + Mathf.Abs(d + 5f) * 0.3f) continue;
                Color c = PalaSkin(s, d, u, below);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static Color PalaSkin(float s, float d, float u, bool jaw)
        {
            float cloud = Mathf.PerlinNoise(s * 0.07f + 3f, d * 0.1f + 40f) - 0.5f, grain = Mathf.PerlinNoise(s * 0.33f, d * 0.33f + 70f) - 0.5f;
            bool head = s < 58f;

            // Flancs : gris vert en haut, vert jaune, puis le ventre crème.
            Color c = u > 0.1f ? Color.Lerp(PalaPale, PalaGrey, Mathf.InverseLerp(0.1f, 0.75f, u + cloud * 0.5f))
                : Color.Lerp(PalaPale, PalaBelly, Mathf.InverseLerp(0f, -0.6f, u + cloud * 0.3f));

            if (!head)
            {
                // Les selles du dos, en dents de scie un peu irrégulières ; un liseré clair les borde.
                float step = (s + cloud * 10f) / 25f, tooth = 1f - Mathf.Abs(Mathf.Repeat(step, 1f) - 0.5f) * 2f, uneven = Hash(Mathf.FloorToInt(step), 3, 811);
                float edge = Mathf.Lerp(0.72f, -0.22f - uneven * 0.22f, Mathf.Pow(tooth, 0.75f)) + grain * 0.34f;
                if (u > edge) c = Color.Lerp(c, Color.Lerp(PalaNight, C(58, 84, 98), Mathf.Clamp01(cloud + 0.3f)), Mathf.InverseLerp(edge, edge + 0.12f, u) * 0.94f);
                else if (u > edge - 0.16f) c = Color.Lerp(c, C(220, 216, 160), 0.5f);
                // De petites taches sombres au bas du flanc, entre les selles.
                if (u < -0.3f && u > -0.66f && tooth < 0.4f && grain > 0.02f) c = Color.Lerp(c, PalaNight, 0.5f);
            }
            else if (!jaw)
            {
                // La tête : calotte sombre, et un bandeau de l'oeil à la joue.
                float cap = Curve(s, 0f, 0.75f, 12f, 0.56f, 34f, 0.44f, 58f, 0.1f) + grain * 0.2f;
                if (u > cap) c = Color.Lerp(c, PalaNight, Mathf.InverseLerp(cap, cap + 0.14f, u) * 0.9f);
                float band = Mathf.Abs(d - Curve(s, 0f, 2.4f, 20f, 4.6f, 40f, 1.6f, 58f, -2f) + cloud * 2f), wide = Mathf.Lerp(1f, 4.2f, Mathf.InverseLerp(6f, 46f, s));
                if (band < wide) c = Color.Lerp(c, PalaNight, 0.82f);
            }
            else c = Color.Lerp(PalaBelly, PalaPale, 0.2f + cloud);

            // Rond du corps : lumière sur le dos, ventre dans l'ombre.
            float light = 0.84f + 0.28f * Mathf.Sin((u + 0.3f) * 1.3f) + grain * 0.14f;
            if (u > 0.46f && u < 0.68f) light += 0.12f;
            light += 0.14f * Mathf.InverseLerp(-0.3f, -0.7f, u);
            if (u < -0.88f) light -= 0.12f;

            if (!head)
            {
                // Écailles en losange, et larges plaques sous le ventre.
                if (u > -0.66f)
                {
                    float a = Mathf.Repeat((s + d) / 4.4f, 1f), b = Mathf.Repeat((s - d) / 4.4f, 1f);
                    if (a < 0.22f || b < 0.22f) light -= 0.11f; else if (a > 0.62f && b > 0.62f) light += 0.1f;
                }
                else light += Mathf.Repeat(s / 5f, 1f) < 0.24f ? -0.16f : 0.05f;
                // La queue s'aplatit en rame : une crête mince en haut et en bas.
                if (s > 350f && Mathf.Abs(u) > 0.66f) light += Mathf.Repeat(s / 3f, 1f) < 0.34f ? -0.14f : 0.06f;
            }
            else
            {
                // Grandes plaques du crâne, écailles des lèvres.
                float lip = d - PalaMouth(s);
                if (s < PalaHinge && Mathf.Abs(lip) < 3.2f) light += Mathf.Repeat(s / 3.8f, 1f) < 0.22f ? -0.16f : 0.1f;
                else if (Mathf.PerlinNoise(s * 0.42f + 5f, d * 0.42f) > 0.64f) light -= 0.1f;
                if (u > 0.2f && (Mathf.Abs(s - 12f - u * 3f) < 0.6f || Mathf.Abs(s - 27f - u * 4f) < 0.6f)) light -= 0.16f;
                if (s < PalaHinge && lip > 0f && lip < 0.9f) return C(44, 20, 28);
            }

            return Shade(c, light);
        }

        private static void PalaTooth(Color[,] p, SerpentCurve curve, float s, float from, float length, float way)
        {
            for (float k = 0f; k <= length; k += 0.5f)
            {
                // Un peu couchée vers la gorge.
                Vector2 at = curve.ToImage(s + k * 0.35f, PalaMouth(s) + from + way * k);
                Dot(p, at, k > length - 1f ? C(250, 248, 236) : C(226, 220, 196));
                if (k < length * 0.4f) Dot(p, at + N(1, 0), C(202, 192, 164));
            }
        }

        private static void PalaFace(Color[,] p, SerpentCurve curve)
        {
            Vector2 nostril = curve.ToImage(3.6f, 3.4f);
            Dot(p, nostril, PalaInk);
            Dot(p, nostril + N(-1, 0), PalaInk);
            Dot(p, nostril + N(0, 1), Shade(PalaGrey, 1.3f));

            Vector2 e = curve.ToImage(18f, 6f);
            e = new Vector2(Mathf.Round(e.x), Mathf.Round(e.y));
            Disc(p, e.x, e.y, 5.2f, Darker(PalaNight, 0.7f));
            Disc(p, e.x, e.y, 4.3f, Shade(PalaPale, 1.1f));
            Disc(p, e.x, e.y, 3.6f, PalaInk);
            Disc(p, e.x, e.y, 3f, C(220, 182, 78));
            Still(p, "Oeil");
            Disc(p, e.x, e.y, 1.8f, C(10, 12, 16));
            Dot(p, e + N(-1, 1), Color.white);
            EyeMoves(p, e, 4f, 4f, Color.Lerp(PalaNight, PalaGrey, 0.5f));
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>Le crâne aux dents crochues, et des centaines de vertèbres avec leurs côtes, encore posées sur la vague.</summary>
        private static Color[,] PalaeophisSlab()
        {
            Color[,] alive = Palaeophis();
            Color[,] p = BlankSlab(PalaWidth + Margin * 2, PalaHeight + Margin * 2, 109);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            var curve = new SerpentCurve(PalaWave);
            for (int x = 0; x < PalaWidth; x++)
            for (int y = 0; y < PalaHeight; y++)
            {
                if (alive[x, y].a < 0.5f || !OnSlab(p, x + Margin, y + Margin)) continue;
                float film = 0.26f + (Mathf.PerlinNoise(x * 0.13f + 2f, y * 0.13f) - 0.5f) * 0.4f;
                p[x + Margin, y + Margin] = Color.Lerp(p[x + Margin, y + Margin], C(88, 72, 58), film);
            }

            Color shadow = Darker(BoneColor, 0.62f);
            for (float s = PalaLength - 10f; s > 48f; s -= 5.4f)
            {
                float half = PalaHalf(s), mid = half * 0.3f;
                if (s < 350f)
                {
                    ThickBone(p, curve.ToImage(s, mid) + shift, curve.ToImage(s + 5f, -half * 0.3f) + shift, 0.6f, shadow);
                    ThickBone(p, curve.ToImage(s + 5f, -half * 0.3f) + shift, curve.ToImage(s + 6.5f, -half * 0.86f) + shift, 0.5f, shadow);
                }

                ThickBone(p, curve.ToImage(s, mid) + shift, curve.ToImage(s + 2f, half * 0.84f) + shift, 0.7f, shadow);
                Pebble(p, curve.ToImage(s, mid) + shift, Mathf.Clamp(half * 0.21f, 1.2f, 3.2f), shadow);
            }

            for (int x = 300; x < PalaWidth; x++)
            for (int y = 0; y < PalaHeight; y++)
            {
                curve.ToBody(x, y, out float s, out float d);
                float half = PalaHalf(s) * 0.94f, u = d / half, lip = d - PalaMouth(s);
                if (s < 0f || s > 54f || Mathf.Abs(u) > 1f || !OnSlab(p, x + Margin, y + Margin)) continue;
                if (lip < 0f && (s < 3f || s > 50f || u > -0.4f && s > 12f && lip > -1.6f)) continue;
                if (s > 42f && Mathf.Abs(u) > Mathf.Lerp(1f, 0.45f, (s - 42f) / 12f)) continue;
                float grain = Mathf.PerlinNoise(x * 0.3f, y * 0.3f + 5f) - 0.5f, light = 0.86f + 0.24f * u + grain * 0.3f;
                if (Mathf.Abs(lip) < 1f || Mathf.Abs(s - 12f - u * 3f) < 0.6f || Mathf.Abs(s - 28f - u * 4f) < 0.6f) light -= 0.34f;
                if (Mathf.Abs(u) > 0.88f) light -= 0.16f;
                Color c = Shade(Color.Lerp(BoneColor, BoneLight, Mathf.Clamp01(0.5f + u * 0.4f + grain)), light);
                c.a = 1f;
                p[x + Margin, y + Margin] = c;
            }

            for (int i = 0; i < 9; i++)
            for (float k = 0f; k < 3.4f; k += 0.5f)
                Dot(p, curve.ToImage(3f + i * 4.2f + k * 0.35f, PalaMouth(3f + i * 4.2f) - k) + shift, Shade(BoneLight, 1.22f));
            Vector2 e = curve.ToImage(18f, 5.4f) + shift;
            Disc(p, e.x, e.y, 4.4f, C(0.30f, 0.23f, 0.17f));
            p = Rock(p, blank, PalaWidth + PalaHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
