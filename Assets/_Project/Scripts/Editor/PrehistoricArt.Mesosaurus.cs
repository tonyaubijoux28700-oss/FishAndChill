using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Mesosaurus, petit reptile nageur du Permien, saisi en plein plongeon : longue queue enroulée, dos brun bosselé,
    /// flanc ambré rayé de noir, pattes palmées et mâchoires très fines hérissées d'aiguilles.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string MesosaurusId = "mesosaurus-tenuidens";
        private const int MesoWidth = 334;
        private const int MesoHeight = 166;
        private const float MesoTilt = -27f;
        private const float MesoGape = -27f;
        private const float MesoScale = 1.16f;
        private static readonly Vector2 MesoJaw = new Vector2(262f, 62f);

        private static readonly Vector3[] MesoLine =
        {
            new Vector3(34f, 62f, 0.9f), new Vector3(22f, 74f, 2.2f), new Vector3(17f, 92f, 4f), new Vector3(25f, 112f, 6f),
            new Vector3(45f, 130f, 8f), new Vector3(73f, 141f, 10f), new Vector3(104f, 143f, 12.5f), new Vector3(135f, 138f, 16f),
            new Vector3(164f, 127f, 19f), new Vector3(191f, 113f, 19.5f), new Vector3(213f, 99f, 16.5f), new Vector3(230f, 86.5f, 13f),
            new Vector3(243f, 77f, 11.3f), new Vector3(252f, 71f, 11f),
        };

        // Les pattes : deux segments puis l'attache de la main (position, demi-épaisseur), direction et taille du pied palmé.
        private static readonly Vector3[] MesoNearArm = { new Vector3(219f, 92f, 7f), new Vector3(216f, 76f, 5.8f), new Vector3(205f, 65f, 4.2f), new Vector3(199f, 60f, 3.6f) };
        private static readonly Vector3[] MesoFarArm = { new Vector3(234f, 80f, 6f), new Vector3(238f, 64f, 5f), new Vector3(234f, 51f, 3.8f), new Vector3(232f, 47f, 3.4f) };
        private static readonly Vector3[] MesoNearLeg = { new Vector3(149f, 130f, 9f), new Vector3(146f, 109f, 7.6f), new Vector3(131f, 95f, 5.4f), new Vector3(122f, 90f, 4.6f) };
        private static readonly Vector3[] MesoFarLeg = { new Vector3(168f, 114f, 7.5f), new Vector3(176f, 96f, 6.4f), new Vector3(170f, 81f, 4.6f), new Vector3(166f, 75f, 4f) };

        private static Vector2 MesoHead(float u, float v, float turn = 0f)
        {
            float a = (MesoTilt + turn) * Mathf.Deg2Rad;
            return MesoJaw + MesoScale * new Vector2(u * Mathf.Cos(a) - v * Mathf.Sin(a), u * Mathf.Sin(a) + v * Mathf.Cos(a));
        }

        private static Vector2 MesoLocal(float x, float y, float turn = 0f)
        {
            float a = (MesoTilt + turn) * Mathf.Deg2Rad;
            Vector2 d = (new Vector2(x, y) - MesoJaw) / MesoScale;
            return new Vector2(d.x * Mathf.Cos(a) + d.y * Mathf.Sin(a), -d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a));
        }

        private static float MesoSkullTop(float u) => Curve(u, -14f, 11.4f, -5f, 11.6f, 3f, 10.8f, 8f, 9f, 14f, 6.2f, 24f, 4.6f, 40f, 3.4f, 54f, 2.6f, 60f, 0.9f);
        private static float MesoSkullLow(float u) => Curve(u, -14f, -3f, 0f, 0f, 60f, 0f);
        private static float MesoJawTop(float u) => Curve(u, -11f, 4f, 0f, 0.5f, 56f, 0.2f);
        private static float MesoJawLow(float u) => Curve(u, -11f, -9.4f, -3f, -8f, 6f, -5.8f, 16f, -3.8f, 36f, -2.8f, 52f, -2f, 56f, -0.5f);

        private static Color[,] Mesosaurus()
        {
            var p = new Color[MesoWidth, MesoHeight];
            List<SpinePoint> spine = Spine(MesoLine);
            Color back = C(58, 40, 34), side = C(116, 76, 46), amber = C(216, 152, 72), ink = C(28, 18, 18);

            AnomaTube(p, MesoFarLeg, C(52, 36, 32), C(92, 62, 44), false, 0f);
            WebFoot(p, N(165, 73), -118f, 25f, C(84, 56, 42), C(128, 84, 48), ink);
            Swing(p, "Patte", MesoFarLeg[0], 15f, 62f, 0.3f, 0.6f, 3.6f);
            AnomaTube(p, MesoFarArm, C(52, 36, 32), C(92, 62, 44), false, 0f);
            WebFoot(p, N(231.5f, 45), -108f, 19f, C(84, 56, 42), C(128, 84, 48), ink);
            Swing(p, "Bras", MesoFarArm[0], 15f, 55f, 0.3f, 0.6f, 0.5f);

            for (int x = 0; x < MesoWidth; x++)
            for (int y = 0; y < MesoHeight; y++)
            {
                if (!OnTani(spine, x, y, out SpinePoint at, out float v)) continue;
                float s = at.Length / spine[spine.Count - 1].Length;
                float wave = Mathf.PerlinNoise(x * 0.07f + 9f, y * 0.07f) - 0.5f, fine = Mathf.PerlinNoise(x * 0.27f, y * 0.27f + 5f) - 0.5f;
                float h = v + wave * 0.5f + fine * 0.25f;
                Color c = h > 0.2f ? Color.Lerp(side, back, Mathf.InverseLerp(0.2f, 0.65f, h)) : Color.Lerp(amber, side, Mathf.InverseLerp(-0.35f, 0.2f, h));
                c = Color.Lerp(c, side, Mathf.InverseLerp(0.45f, 0.15f, s) * 0.6f);   // la queue est plus terne

                // Rayures sombres du flanc, penchées, effilées aux deux bouts, parfois fourchues.
                float lane = (at.Length + v * 7f + wave * 8f) / 6.4f;
                float reach = Mathf.Lerp(0.5f, 0.95f, Hash(Mathf.FloorToInt(lane), 1, 14));
                float stripe = Mathf.Abs(Mathf.Repeat(lane, 1f) - 0.5f) * 2f, slim = 0.46f * (1f - Mathf.Pow(Mathf.Abs(v + 0.2f) / reach, 2f));
                if (stripe < slim && s < 0.97f) c = Color.Lerp(c, ink, Mathf.Lerp(0.45f, 0.82f, Mathf.InverseLerp(0.2f, 0.55f, s)));

                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v));
                Vector2 up = new Vector2(-at.Along.y, at.Along.x) * v;
                float light = 0.6f + 0.56f * Mathf.Clamp01(up.x * -0.32f + up.y * 0.6f + round * 0.72f);

                // Bosses de cuir en trois rangs le long du dos : dessus éclairé, pied dans l'ombre.
                float step = Mathf.Clamp(at.Half * 0.42f, 2.6f, 7f);
                for (int row = 0; row < 3; row++)
                {
                    float centre = 0.86f - row * 0.27f, along = Mathf.Repeat(at.Length / step + row * 0.5f, 1f) - 0.5f;
                    var knob = new Vector2(along * step, (v - centre) * at.Half);
                    float size = step * (0.4f - row * 0.06f);
                    if (knob.magnitude < size) light += 0.1f + 0.2f * (knob.y - knob.x) / size;
                    else if (knob.magnitude < size + 0.9f && v > 0.2f) light *= 0.78f;
                }

                c = Shade(c, light);
                if (v < -0.6f) c = Color.Lerp(c, C(124, 78, 44), Mathf.InverseLerp(-0.6f, -1f, v) * 0.7f);
                float grain = Hash(x, y, 121);
                if (grain > 0.88f) c = Darker(c, 0.86f); else if (grain < 0.07f) c = Shade(c, 1.15f);
                if (v > 0.93f) c = Color.Lerp(c, ink, 0.4f);
                c.a = 1f;
                p[x, y] = c;
            }

            // La crête dentelée, qui suit tout le dos.
            for (int i = 40; i < spine.Count - 18; i += 8)
            {
                Vector2 up = new Vector2(-spine[i].Along.y, spine[i].Along.x), foot = spine[i].At + up * spine[i].Half;
                Line(p, foot, foot + up * 1.8f, back);
                Line(p, foot - spine[i].Along, foot - spine[i].Along + up * 0.9f, ink);
            }

            Still(p, "Corps");
            MesoHeadArt(p, back, side, amber, ink);
            Still(p, "Museau");
            AnomaTube(p, MesoNearLeg, C(78, 52, 40), C(138, 92, 54), false, 0f);
            WebFoot(p, N(120, 88.5f), -150f, 31f, C(112, 74, 48), C(188, 126, 62), ink);
            FoldLimb(p, MesoNearLeg, ink);
            Swing(p, "Patte", MesoNearLeg[0], 16f, 74f, 0.3f, 0.6f, 3f);
            AnomaTube(p, MesoNearArm, C(78, 52, 40), C(138, 92, 54), false, 0f);
            WebFoot(p, N(197.5f, 58.5f), -136f, 23f, C(112, 74, 48), C(188, 126, 62), ink);
            FoldLimb(p, MesoNearArm, ink);
            Swing(p, "Bras", MesoNearArm[0], 16f, 60f, 0.3f, 0.6f, 0f);
            Body(p, 205f, 8f, 2f, 3f, 0f, C(16, 10, 12), 0.6f);
            PixelArt.SelectiveOutline(p, C(16, 10, 12), 0.6f);
            return p;
        }

        /// <summary>Plis sombres en travers d'une patte, sur sa moitié basse.</summary>
        private static void FoldLimb(Color[,] p, Vector3[] line, Color ink)
        {
            List<SpinePoint> spine = Spine(line);
            for (int i = 30; i < spine.Count - 6; i += 13)
            {
                Vector2 up = new Vector2(-spine[i].Along.y, spine[i].Along.x);
                for (float o = -0.75f; o < 0.4f; o += 0.08f)
                {
                    Vector2 q = spine[i].At + up * spine[i].Half * o + spine[i].Along * o * o * 2f;
                    Dot(p, q, Color.Lerp(p[Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y)], ink, 0.55f));
                }
            }
        }

        /// <summary>Un pied palmé ouvert : cinq doigts bosselés, la peau tendue entre eux, une griffe à chaque bout.</summary>
        private static void WebFoot(Color[,] p, Vector2 at, float direction, float size, Color skin, Color web, Color ink)
        {
            const float spread = 84f;
            for (int x = Mathf.Max(0, (int)(at.x - size)); x <= Mathf.Min(p.GetLength(0) - 1, at.x + size); x++)
            for (int y = Mathf.Max(0, (int)(at.y - size)); y <= Mathf.Min(p.GetLength(1) - 1, at.y + size); y++)
            {
                Vector2 d = new Vector2(x, y) - at;
                float turn = Mathf.DeltaAngle(direction, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg), lane = (turn / spread + 0.5f) * 4f;
                int toe = Mathf.Clamp(Mathf.RoundToInt(lane), 0, 4);
                float reach = size * (0.78f + 0.2f * Mathf.Sin(toe / 4f * Mathf.PI)), off = Mathf.Abs(lane - toe), r = d.magnitude;
                float aside = r * Mathf.Sin(Mathf.Min(90f, Mathf.Abs(turn - (toe / 4f - 0.5f) * spread)) * Mathf.Deg2Rad);
                float thick = Mathf.Lerp(2.3f, 1f, r / reach);
                bool finger = aside < thick && r < reach && Mathf.Abs(turn) < 100f;
                bool skinWeb = Mathf.Abs(turn) < spread * 0.5f && r < reach * (0.82f - off * off * 0.7f);
                if (!finger && !skinWeb && r > 3.6f) continue;
                Color c;
                if (finger || r <= 3.6f)
                {
                    c = Shade(skin, 1.2f - aside / thick * 0.35f);
                    if (Mathf.Repeat(r, 4.6f) < 1f && r > 4f) c = Darker(c, 0.72f);
                    if (r > reach - 3.4f) c = ink;
                }
                else
                {
                    c = Shade(web, 0.8f + off * 0.5f);
                    if (Mathf.PerlinNoise(x * 0.4f, y * 0.4f) > 0.64f) c = Darker(c, 0.8f);
                }

                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static void MesoHeadArt(Color[,] p, Color back, Color side, Color amber, Color ink)
        {
            Color throat = C(44, 14, 18), flesh = C(170, 74, 66);
            for (int x = 235; x < MesoWidth; x++)
            for (int y = 0; y < 110; y++)
            {
                Vector2 q = MesoLocal(x, y), j = MesoLocal(x, y, MesoGape);
                bool skull = q.x >= -14f && q.x <= 60f && q.y <= MesoSkullTop(q.x) && q.y >= MesoSkullLow(q.x);
                bool jaw = !skull && j.x >= -11f && j.x <= 56f && j.y <= MesoJawTop(j.x) && j.y >= MesoJawLow(j.x);
                if (!skull && !jaw)
                {
                    if (q.x > -4f && q.x < 11f && q.y < 1f && j.y > -1f) p[x, y] = Color.Lerp(throat, flesh, Mathf.InverseLerp(5f, 12f, q.x) * 0.5f);
                    continue;
                }

                float u = skull ? q.x : j.x, w = skull ? q.y : j.y;
                float top = skull ? MesoSkullTop(u) : MesoJawTop(u), low = skull ? MesoSkullLow(u) : MesoJawLow(u);
                float t = Mathf.InverseLerp(low, top, w), fine = Mathf.PerlinNoise(x * 0.24f, y * 0.24f) - 0.5f;
                Color c = skull ? Color.Lerp(side, back, Mathf.Clamp01(t * 1.5f - 0.25f + fine)) : Color.Lerp(amber, side, Mathf.Clamp01(t * 1.1f - 0.1f + fine));
                if (skull && u > 2f && t < 0.3f) c = Color.Lerp(c, amber, 0.45f);
                if (u > 1f && u < 54f && (skull ? w - low : top - w) < 1f) c = flesh;
                if (!skull && u < 12f && Mathf.Repeat(u * 0.3f + t * 0.5f, 1f) < 0.3f) c = Color.Lerp(c, ink, 0.6f);
                if (skull && u > 16f && Mathf.Repeat(u * 0.16f, 1f) < 0.22f && t > 0.45f) c = Color.Lerp(c, ink, 0.4f);
                float round = t * 2f - 1f;
                c = Shade(c, 0.74f + 0.48f * Mathf.Clamp01(round * 0.5f + Mathf.Sqrt(Mathf.Max(0f, 1f - round * round)) * 0.75f));
                if (Hash(x, y, 122) > 0.9f) c = Darker(c, 0.84f);
                if (u < -2f && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(skull ? -14f : -11f, -2f, u)));
                c.a = 1f;
                p[x, y] = c;
            }

            Mouth(p, () => MesoNeedles(p, C(246, 238, 210), C(184, 160, 120)), (x, y) =>
            {
                Vector2 q = MesoLocal(x, y), j = MesoLocal(x, y, MesoGape);
                bool skull = q.x >= -14f && q.x <= 60f && q.y <= MesoSkullTop(q.x) && q.y >= MesoSkullLow(q.x);
                return !skull && j.x >= -11f && j.x <= 56f && j.y <= MesoJawTop(j.x) && j.y >= MesoJawLow(j.x);
            }, MesoJaw, MesoGape);

            Vector2 eye = MesoHead(3.5f, 6.4f);
            Disc(p, eye.x, eye.y, 4.4f, ink);
            Disc(p, eye.x, eye.y, 3.3f, C(222, 172, 60));
            Disc(p, eye.x - 0.6f, eye.y - 0.7f, 1.8f, C(246, 214, 112));
            Still(p, "Oeil");
            for (float o = -2f; o <= 2f; o += 0.5f) Dot(p, eye + new Vector2(0.2f, o), C(12, 10, 10));
            Dot(p, eye + new Vector2(-1.4f, 1.4f), Color.white);
            EyeMoves(p, eye, 3.9f, 3.9f, C(88, 58, 40));
            for (float u = -2f; u < 9f; u += 0.4f) Dot(p, MesoHead(u, 10.2f - Mathf.Max(0f, u - 4f) * 0.35f), C(142, 98, 60));
            for (float u = 15f; u <= 17.5f; u += 0.4f) Dot(p, MesoHead(u, 4.6f), ink);
        }

        /// <summary>Les aiguilles : longues, serrées, un peu couchées vers l'avant, sur toute la longueur des mâchoires.</summary>
        private static void MesoNeedles(Color[,] p, Color light, Color foot)
        {
            for (int i = 0; i < 19; i++)
            {
                float u = 9f + i * 2.65f, size = Mathf.Lerp(4.2f, 6.6f, Mathf.Sin(i / 18f * Mathf.PI)) * (i % 2 == 0 ? 1f : 0.8f);
                for (float s = 0f; s <= size; s += 0.3f)
                {
                    Color c = s < 1f ? foot : light;
                    if (!NotThisJaw(-1f)) Dot(p, MesoHead(u + s * 0.3f, -s), c);
                    if (u < 54f && !NotThisJaw(1f)) Dot(p, MesoHead(u + 1f + s * 0.3f, s + 0.2f, MesoGape), c);
                }
            }
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        private static Color[,] MesosaurusSlab()
        {
            Color[,] alive = Mesosaurus();
            Color[,] p = BlankSlab(MesoWidth + Margin * 2, MesoHeight + Margin * 2, 13);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < MesoWidth; x++)
            for (int y = 0; y < MesoHeight; y++)
                if (alive[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = Darker(p[x + Margin, y + Margin], 0.84f);

            Color shadow = Darker(BoneColor, 0.62f);
            LimbBones(p, MesoFarLeg, N(165, 73), -118f, 25f, shift, shadow);
            LimbBones(p, MesoFarArm, N(231.5f, 45), -108f, 19f, shift, shadow);
            SpineBones(p, Spine(MesoLine), shift, 0.6f, 0.92f, false, 0.6f);
            // Ses côtes étaient épaisses et lourdes, en bananes : elles le lestaient. On les engraisse par-dessus.
            List<SpinePoint> spine = Spine(MesoLine);
            float total = spine[spine.Count - 1].Length, next = total * 0.61f;
            foreach (SpinePoint q in spine)
            {
                if (q.Length < next || q.Length > total * 0.9f) continue;
                next = q.Length + 6.2f;
                Vector2 up = new Vector2(-q.Along.y, q.Along.x), from = q.At + shift + up * q.Half * 0.1f;
                for (int k = 1; k <= 8; k++)
                {
                    float t = k / 8f;
                    Vector2 rib = q.At + shift + up * q.Half * (0.1f - t * 0.92f) - q.Along * Mathf.Sin(t * Mathf.PI * 0.6f) * q.Half * 0.4f;
                    ThickBone(p, from, rib, Mathf.Lerp(1.3f, 0.6f, Mathf.Abs(t - 0.4f) * 1.6f), shadow);
                    from = rib;
                }
            }

            LimbBones(p, MesoNearLeg, N(120, 88.5f), -150f, 31f, shift, shadow);
            LimbBones(p, MesoNearArm, N(197.5f, 58.5f), -136f, 23f, shift, shadow);

            var bony = new Color[MesoWidth, MesoHeight];
            for (int x = 235; x < MesoWidth; x++)
            for (int y = 0; y < 110; y++)
            {
                Vector2 q = MesoLocal(x, y), j = MesoLocal(x, y, MesoGape);
                bool skull = q.x >= -11f + (q.y - 5f) * (q.y - 5f) * 0.09f && q.x <= 59f && q.y <= MesoSkullTop(q.x) - 0.8f && q.y >= MesoSkullLow(q.x) + (q.x < 0f ? 1.5f : 0f);
                bool jaw = !skull && j.x >= -5f && j.x <= 55f && j.y <= MesoJawTop(j.x) && j.y >= MesoJawLow(j.x) * 0.8f;
                if (!skull && !jaw) continue;
                float t = skull ? Mathf.InverseLerp(MesoSkullLow(q.x), MesoSkullTop(q.x), q.y) : Mathf.InverseLerp(MesoJawLow(j.x) * 0.8f, MesoJawTop(j.x), j.y);
                Color c = Color.Lerp(BoneColor, Shade(BoneLight, 1.18f), Mathf.Clamp01(t * 1.2f + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.6f));
                if (skull && Mathf.Abs(q.x - 12f - (q.y - 3f) * 0.8f) < 0.45f) c = shadow;
                if (skull && (Oval(q, 3.5f, 6.2f, 4f, 3.4f) || Oval(q, -5.5f, 6f, 2.6f, 2f)))
                    c = Oval(q, 3.5f, 6.2f, 2.8f, 2.2f) || Oval(q, -5.5f, 6f, 1.5f, 1.1f) ? C(0.30f, 0.23f, 0.17f) : C(0.40f, 0.30f, 0.21f);
                c.a = 1f;
                bony[x, y] = c;
            }

            MesoNeedles(bony, C(0.36f, 0.25f, 0.17f), C(0.48f, 0.34f, 0.22f));
            for (int x = 0; x < MesoWidth; x++)
            for (int y = 0; y < MesoHeight; y++)
                if (bony[x, y].a > 0.5f && OnSlab(p, x + Margin, y + Margin)) p[x + Margin, y + Margin] = bony[x, y];

            p = Rock(p, blank, MesoWidth + MesoHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        /// <summary>Les os d'une patte : un gros, deux fins côte à côte, les osselets du poignet, puis cinq doigts.</summary>
        private static void LimbBones(Color[,] p, Vector3[] line, Vector2 foot, float direction, float size, Vector2 shift, Color shadow)
        {
            Vector2 a = (Vector2)line[0] + shift, b = (Vector2)line[1] + shift, c = (Vector2)line[3] + shift;
            float bone = line[1].z * 0.22f;
            ThickBone(p, a, b, bone, shadow);
            Pebble(p, a, bone + 0.9f, shadow);
            Pebble(p, b, bone + 0.7f, shadow);
            Vector2 aside = Vector2.Perpendicular((c - b).normalized) * (bone + 0.9f);
            ThickBone(p, b + aside, c + aside, 0.5f, shadow);
            ThickBone(p, b - aside, c - aside, 0.5f, shadow);
            for (int toe = 0; toe < 5; toe++)
            {
                float a1 = (direction + (toe / 4f - 0.5f) * 84f) * Mathf.Deg2Rad, reach = size * (0.78f + 0.2f * Mathf.Sin(toe / 4f * Mathf.PI));
                var way = new Vector2(Mathf.Cos(a1), Mathf.Sin(a1));
                Pebble(p, foot + shift + way * 3.4f, 1f, shadow);
                for (float s = 5.5f; s < reach; s += reach * 0.24f)
                    ThickBone(p, foot + shift + way * s, foot + shift + way * Mathf.Min(reach, s + reach * 0.24f - 1.6f), 0.4f, shadow);
            }
        }
    }
}
