using System;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'Isonade, la légende de la Baie d'Izu, en pièces animées : une rascasse titan au visage de démon japonais. De profil, tête à
    /// droite : cornes, masque d'os peint de traînées rouges, défenses de la mâchoire du bas, oeil d'ambre ; épines venimeuses tendues
    /// de voiles déchirées ; et sa queue en éventail de crochets de fer, dont la légende dit qu'elle arrache les marins des barques. La
    /// corde sacrée qui devait la lier lui pend encore au cou, avec ses papiers pliés.
    /// </summary>
    public static class IsonadeDemonArt
    {
        public const int Width = 470;
        public const int Height = 290;

        private static readonly Color Black = C(26, 14, 18);
        private static readonly Color Red = C(112, 24, 26);
        private static readonly Color Rust = C(146, 62, 42);
        private static readonly Color Pale = C(156, 122, 98);
        private static readonly Color Bone = C(222, 206, 172);
        private static readonly Color Paint = C(150, 14, 24);
        private static readonly Color Maw = C(70, 10, 20);
        private static readonly Color Iron = C(74, 76, 84);
        private static readonly Color Straw = C(192, 158, 92);
        private static readonly Color Ink = C(10, 6, 9);

        private const float UpperHeading = 19f;
        private const float JawHeading = -25f;
        private const float Open = 44f;
        private static readonly Vector2 Hinge = N(326, 116);
        private static readonly Vector2 EyeAt = N(366, 174);
        private static readonly Vector2 TailRoot = N(112, 139);

        private static float Top(float x) => Curve(x, 100f, 150f, 130f, 154f, 165f, 169f, 200f, 187f, 240f, 202f, 280f, 211f, 320f, 213f, 350f, 209f, 380f, 198f, 406f, 187f, 424f, 183f, 438f, 177f, 446f, 166f, 448f, 158f);
        private static float Low(float x) => x > Hinge.x ? UpperLip(x) : Curve(x, 100f, 128f, 130f, 121f, 165f, 101f, 200f, 79f, 240f, 63f, 272f, 58f, 296f, 66f, 314f, 84f, 326f, 104f);
        private static float UpperLip(float x) => Hinge.y + (x - Hinge.x) * Mathf.Tan(UpperHeading * Mathf.Deg2Rad) + 3f * Mathf.Sin((x - Hinge.x) * 0.075f);

        /// <summary>Le bord de l'ouïe : devant, la tête ; derrière, le corps.</summary>
        private static float Cover(float y) => Curve(y, 56f, 304f, 80f, 296f, 110f, 284f, 140f, 280f, 170f, 284f, 196f, 298f, 216f, 316f);

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            var p = new Color[Width, Height];

            // Le côté du fond.
            Fin(p, new[] { N(292, 88), N(288, 86), N(284, 84), N(280, 82) }, new[] { N(330, 22), N(306, 10), N(282, 14), N(262, 30) }, 0.5f, 5, 2.4f);
            Swing(p, "Pectorale du fond", N(288, 88), 14f, 80f, 0.6f, 0.8f, 1.1f);
            Horn(p, N(384, 190), N(414, 214), N(418, 262), 7f, 0.55f);
            Still(p, "Corne du fond");

            Tail(p);
            Swing(p, "Queue", TailRoot, 17f, 100f, 0.6f, 0.8f, 1.6f);

            Fin(p, new[] { N(196, 180), N(182, 173), N(168, 166), N(154, 160), N(140, 154) }, new[] { N(178, 236), N(156, 236), N(136, 224), N(122, 204), N(118, 180) }, 0.85f, 13, 2.6f);
            Swing(p, "Dorsale molle", N(168, 166), 9f, 70f, 0.8f, 0.9f, 0.6f);
            Fin(p, new[] { N(206, 82), N(190, 90), N(174, 98), N(158, 106), N(144, 114) }, new[] { N(190, 26), N(166, 30), N(146, 46), N(130, 66), N(122, 90) }, 0.85f, 17, 2.8f);
            Swing(p, "Anale", N(174, 100), 9f, 70f, 0.8f, 0.9f, 2.4f);
            Sails(p);
            Swing(p, "Épines", N(246, 196), 4f, 90f, 0.9f, 0.8f, 0.3f);

            Throat(p, true);
            Still(p, "Palais");
            Throat(p, false);
            for (int i = 0; i < 7; i++) Needle(p, JawAt(N(22 + i * 13, 2)), JawWay(98f), 14f - i % 2 * 4f, 2.6f, 0.6f);
            Tusk(p, 92f, 46f, 7f, 0.6f);
            JawMoves(p, "Gueule");

            for (int i = 0; i < 11; i++) Needle(p, N(342f + i * 9.6f, UpperLip(342f + i * 9.6f) + 2f), N(-0.12f, -1f), i % 3 == 1 ? 23f : 14f - i % 2 * 3f, 3f, 1f);
            Flesh(p);
            Tatters(p);
            Still(p, "Corps");
            Eye(p);

            for (int i = 0; i < 8; i++) Needle(p, JawAt(N(16 + i * 12.6f, 1)), JawWay(97f), i % 3 == 2 ? 20f : 13f - i % 2 * 3f, 3f, 1f);
            Tusk(p, 82f, 58f, 8.4f, 1f);
            LowerJaw(p);
            JawMoves(p, "Mâchoire");

            Horn(p, N(352, 202), N(372, 226), N(376, 284), 9f, 1f);
            Still(p, "Corne");

            Rope(p);
            Still(p, "Corde");
            for (int i = 0; i < 2; i++)
            {
                Vector2 at = RopeAt(0.26f + i * 0.38f) + N(-5f, -3f);
                Charm(p, at, i);
                Swing(p, "Papier " + (i + 1), at, 24f, 34f, 0.6f, 0.7f, i * 0.8f);
            }

            Fin(p, new[] { N(268, 112), N(264, 109), N(260, 106), N(256, 103), N(254, 100), N(252, 97), N(252, 94) },
                new[] { N(268, 18), N(240, 8), N(210, 14), N(186, 30), N(170, 54), N(166, 82), N(174, 108) }, 1.08f, 41, 4f);
            Swing(p, "Pectorale", N(262, 106), 20f, 100f, 0.5f, 0.8f, 0f);

            PrehistoricArt.Body(p, 330f, 13f, 3f, 2.1f, 3f, Ink, 0.62f);
            PixelArt.SelectiveOutline(p, Ink, 0.62f);
            return p;
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }

        private static Vector2 Bend(Vector2 a, Vector2 b, Vector2 c, float k) => Vector2.Lerp(Vector2.Lerp(a, b, k), Vector2.Lerp(b, c, k), k);

        /// <summary>Un membre rond qui suit une courbe : <paramref name="paint"/> reçoit la place le long (0 à 1) et en travers (-1 à 1, 1 vers la lumière).</summary>
        private static void Rod(Color[,] p, Vector2 a, Vector2 b, Vector2 c, Func<float, float> radius, Func<float, float, Color> paint)
        {
            float length = Vector2.Distance(a, b) + Vector2.Distance(b, c);
            for (int pass = 0; pass < 2; pass++)
            for (float k = 0f; k <= 1f; k += 0.35f / length)
            {
                Vector2 at = Bend(a, b, c, k), way = (Bend(a, b, c, Mathf.Min(1f, k + 0.02f)) - Bend(a, b, c, Mathf.Max(0f, k - 0.02f))).normalized, side = new Vector2(-way.y, way.x);
                if (side.y < 0f || (Mathf.Abs(side.y) < 0.15f && side.x > 0f)) side = -side;
                float r = radius(k);
                for (float s = -r - (pass == 0 ? 1f : 0f); s <= r + (pass == 0 ? 1f : 0f); s += 0.45f)
                {
                    Vector2 q = at + side * s;
                    if (q.x < 1f || q.y < 1f || q.x > Width - 2f || q.y > Height - 2f) continue;
                    Dot(p, q, pass == 0 ? Ink : Solid(paint(k, s / Mathf.Max(0.5f, r))));
                }
            }
        }

        // =====================================================================
        // Le corps et le masque
        // =====================================================================

        private static void Flesh(Color[,] p)
        {
            for (int x = 100; x <= 448; x++)
            {
                float top = Top(x), low = Low(x);
                // Le dos est bosselé de verrues.
                top += x < 330 ? 2.2f * Mathf.Max(0f, Mathf.Sin(x * 0.42f)) * Mathf.PerlinNoise(x * 0.1f, 3f) : 0f;
                for (int y = Mathf.CeilToInt(low); y <= top; y++)
                {
                    float v = (y - low) / Mathf.Max(1f, top - low), behind = x - Cover(y);
                    Color c = behind > 0f ? Mask(x, y, v, behind) : Flank(x, y, v);
                    if (behind <= 0f && behind > -9f) c = Shade(c, 0.42f + 0.06f * -behind);
                    p[x, y] = Solid(c);
                }
            }
        }

        /// <summary>La peau : marbrures rouges et noires, écailles rudes au bord relevé, ventre pâle.</summary>
        private static Color Flank(float x, float y, float v)
        {
            float cloud = Mathf.PerlinNoise(x * 0.028f + 4f, y * 0.04f + 11f), grain = Mathf.PerlinNoise(x * 0.33f, y * 0.33f + 40f) - 0.5f, warp = (cloud - 0.5f) * 26f;
            float band = Mathf.PerlinNoise((x + warp) * 0.045f + 60f, y * 0.016f + 9f) + grain * 0.14f;
            Color c = Color.Lerp(Red, Rust, Mathf.InverseLerp(0.5f, 0.72f, cloud + grain * 0.2f));
            c = Color.Lerp(c, Black, Mathf.InverseLerp(0.5f, 0.6f, band) * 0.9f);
            c = Color.Lerp(c, Pale, Mathf.InverseLerp(0.24f, 0.02f, v + grain * 0.2f) * 0.7f);
            float light = 0.66f + 0.5f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.74f) + grain * 0.16f;

            float row = y / 6.4f, column = (x + (Mathf.FloorToInt(row) % 2 == 0 ? 0f : 4.5f)) / 9f, sx = Mathf.Repeat(column, 1f), sy = Mathf.Repeat(row, 1f) - 0.5f, arc = sx - 1.3f * sy * sy;
            if (arc < 0.13f) light -= 0.34f; else if (arc < 0.3f) light += 0.2f;
            light += (Hash(Mathf.FloorToInt(column), Mathf.FloorToInt(row), 1101) - 0.5f) * 0.3f;

            // Le dos noircit, les cicatrices restent pâles.
            c = Color.Lerp(c, Black, Mathf.InverseLerp(0.8f, 1f, v) * 0.6f);
            float scar = Mathf.Abs(y - 138f - (x - 200f) * 0.5f), scar2 = Mathf.Abs(y - 124f - (x - 200f) * 0.5f);
            if (x > 176f && x < 240f && Mathf.Min(scar, scar2) < 1.5f * Mathf.Sin(Mathf.InverseLerp(176f, 240f, x) * Mathf.PI)) return Shade(C(206, 132, 112), light + 0.15f);
            return Shade(c, light);
        }

        /// <summary>Le masque : os ivoire craquelé, traînées rouges peintes qui partent de l'oeil, crêtes et verrues.</summary>
        private static Color Mask(float x, float y, float v, float behind)
        {
            float cloud = Mathf.PerlinNoise(x * 0.05f + 30f, y * 0.06f + 2f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.3f + 9f, y * 0.3f) - 0.5f;
            float light = 0.5f + 0.54f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.72f) + grain * 0.22f + cloud * 0.3f;
            Vector2 from = N(x, y) - EyeAt;
            float d = from.magnitude, turn = Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg;

            // L'os du visage se fond dans la peau rouge derrière la joue.
            float face = Mathf.InverseLerp(16f, 40f, behind + cloud * 26f);
            Color c = Color.Lerp(Color.Lerp(Red, Black, Mathf.Clamp01(0.25f + cloud * 1.6f)), Color.Lerp(Pale, Bone, 0.45f + cloud), face);

            // Les traînées du maquillage de démon, effilées, qui rayonnent de l'oeil.
            (float Turn, float Curl, float Wide, float Reach)[] strokes = { (176f, 0.55f, 10f, 80f), (214f, 0.45f, 8f, 70f), (252f, 0.35f, 9f, 52f), (-62f, -0.4f, 8f, 50f), (-18f, -0.35f, 8f, 82f), (12f, -0.15f, 6f, 78f) };
            foreach ((float way, float curl, float wide, float reach) in strokes)
            {
                float off = Mathf.Abs(Mathf.DeltaAngle(turn, way + curl * (d - 20f)));
                if (d > 15f && d < reach && off * d * Mathf.Deg2Rad < wide * 0.6f * Mathf.Sqrt(1f - d / reach) + grain * 2f) c = Color.Lerp(c, d < reach * 0.8f ? Paint : C(110, 16, 22), 0.88f);
            }

            // Orbite creuse, bord de l'ouïe, sillon de la joue, rides du museau.
            if (d < 25f) light -= Mathf.InverseLerp(25f, 13f, d) * 0.5f;
            if (behind < 3.4f) light += 0.4f;
            float cheek = behind - 20f - 5f * Mathf.Sin(y * 0.06f);
            if (Mathf.Abs(cheek) < 1.6f) light -= 0.5f; else if (cheek > 0f && cheek < 4.5f) light += 0.22f;
            if (x > 392f && v > 0.16f && Mathf.Repeat((x + 7f * Mathf.Sin(y * 0.16f)) / 10f, 1f) < 0.2f) light -= 0.34f;
            float crack = Mathf.Abs(Mathf.PerlinNoise(x * 0.05f + y * 0.021f + 90f, y * 0.07f - x * 0.017f + 15f) - 0.5f);
            if (crack < 0.012f) light -= 0.42f;
            if (Hash((int)x / 2, (int)y / 2, 1103) < 0.05f) light -= 0.26f;
            if (Vector2.Distance(N(x, y * 1.3f), N(430, 171 * 1.3f)) < 4.4f) light = 0.16f;

            if (x > Hinge.x + 2f)
            {
                float lip = y - UpperLip(x);
                if (lip < 5f) return Shade(Color.Lerp(Maw, C(186, 62, 64), lip < 2f ? 0.25f : 0.75f), 0.95f + grain * 0.5f);
                if (lip < 7.5f) light -= 0.4f;
            }

            return Shade(c, light);
        }

        /// <summary>Lambeaux de peau qui pendent des flancs, et épines de l'ouïe.</summary>
        private static void Tatters(Color[,] p)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 at = N(Cover(92f + i * 22f) + 4f, 92f + i * 22f);
                float drop = -5f + i * 3f;
                Rod(p, at, at + N(-14f, 2f), at + N(-27f, drop), k => 4.2f * (1f - k) + 0.4f, (k, f) => Shade(Color.Lerp(C(150, 92, 70), Bone, k * 1.4f), 0.85f + 0.3f * f));
            }

            for (int i = 0; i < 13; i++)
            {
                float x = 140f + 130f * Hash(i, 3, 1105), y = Mathf.Lerp(Low(x) + 6f, Top(x) - 18f, Hash(i, 5, 1105)), l = 7f + 8f * Hash(i, 7, 1105);
                Rod(p, N(x, y), N(x - 2f, y - l * 0.6f), N(x - 6f, y - l), k => 2.4f * (1f - k * 0.7f), (k, f) => Shade(Color.Lerp(Red, Rust, k), 0.9f + 0.3f * f));
            }
        }

        // =====================================================================
        // La mâchoire du bas : dessinée ouverte, le long de son axe
        // =====================================================================

        private static Vector2 JawAt(Vector2 q)
        {
            float a = JawHeading * Mathf.Deg2Rad;
            return Hinge + N(q.x * Mathf.Cos(a) - q.y * Mathf.Sin(a), q.x * Mathf.Sin(a) + q.y * Mathf.Cos(a));
        }

        private static Vector2 JawWay(float degrees) => N(Mathf.Cos((JawHeading + degrees) * Mathf.Deg2Rad), Mathf.Sin((JawHeading + degrees) * Mathf.Deg2Rad));

        private static void JawMoves(Color[,] p, string name) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = name, Move = BeastMove.Jaw, Pivot = Hinge, Amount = -Open - 2f, Rest = Open, Flex = 1f });

        private static float JawTop(float u) => Curve(u, -18f, -8f, -10f, 2f, 0f, 4f, 8f, 1f, 50f, 0f, 90f, 3f, 110f, 9f, 122f, 17f, 127f, 20f);
        private static float JawLow(float u) => Curve(u, -18f, -16f, -4f, -30f, 18f, -36f, 54f, -33f, 86f, -27f, 108f, -17f, 121f, -2f, 127f, 15f);

        private static void LowerJaw(Color[,] p)
        {
            // Une barbiche de lambeaux, sous le menton.
            for (int i = 0; i < 7; i++)
            {
                float u = 30f + i * 12f, l = 16f + 10f * Hash(i, 9, 1109);
                Vector2 at = JawAt(N(u, JawLow(u) + 4f));
                Rod(p, at, at + N(-3f, -l * 0.6f), at + N(-11f, -l), k => 3.2f * (1f - k * 0.8f), (k, f) => Shade(Color.Lerp(C(120, 30, 28), Black, k), 0.95f + 0.4f * f));
            }

            for (float u = -18f; u <= 127f; u += 0.5f)
            for (float w = JawLow(u); w <= JawTop(u); w += 0.5f)
            {
                Vector2 at = JawAt(N(u, w));
                int x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
                float v = (w - JawLow(u)) / Mathf.Max(1f, JawTop(u) - JawLow(u)), lip = JawTop(u) - w;
                float cloud = Mathf.PerlinNoise(x * 0.05f + 60f, y * 0.06f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.31f, y * 0.31f + 90f) - 0.5f;
                float face = Mathf.InverseLerp(-26f, 14f, u + cloud * 24f);
                Color c = Color.Lerp(Color.Lerp(Red, Black, Mathf.Clamp01(0.3f + cloud * 1.6f)), Color.Lerp(Pale, Bone, 0.3f + cloud), face);
                float light = 0.52f + 0.56f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.66f) + grain * 0.24f;
                if (u > 4f && lip < 4.6f) c = Color.Lerp(Maw, C(186, 62, 64), lip < 1.6f ? 0.8f : 0.3f);
                else
                {
                    if (u > 4f && lip < 7f) light -= 0.34f;
                    // Deux traînées peintes sous la lèvre, et les plis du menton.
                    float stroke = Mathf.Abs(w + 13f + 3f * Mathf.Sin(u * 0.05f)), stroke2 = Mathf.Abs(w + 24f + 4f * Mathf.Sin(u * 0.05f + 1f));
                    if (stroke < 3.2f * Mathf.Clamp01((112f - u) / 70f) || (u < 78f && stroke2 < 2.4f * Mathf.Clamp01((78f - u) / 50f))) c = Color.Lerp(c, Paint, 0.85f);
                    if (u > 40f && Mathf.Repeat((u + 6f * Mathf.Sin(w * 0.2f)) / 13f, 1f) < 0.14f && v < 0.6f) light -= 0.3f;
                    if (Hash(x / 2, y / 2, 1107) < 0.07f) light -= 0.28f;
                    float socket = Mathf.Sqrt(Mathf.Pow((u - 82f) / 13f, 2f) + Mathf.Pow((w - 1f) / 13f, 2f));
                    if (socket < 1f) light += socket > 0.78f ? -0.34f : 0.18f;
                }

                Dot(p, at, Solid(Shade(c, light)));
            }
        }

        /// <summary>La joue tendue : la moitié du haut (le palais) reste au crâne, celle du bas suit la mâchoire avec la langue.</summary>
        private static void Throat(Color[,] p, bool palate)
        {
            const float seam = Open * 0.46f;
            for (float u = 0f; u <= 112f; u += 0.5f)
            for (float a = palate ? seam - 4f : 0f; a <= (palate ? Open : seam); a += 0.3f)
            {
                float middle = Mathf.Abs(a / Open - 0.46f) * 2f, reach = Mathf.Lerp(52f, 112f, Mathf.Pow(middle, 2.6f));
                if (u > reach) continue;
                float fold = Mathf.PerlinNoise(a * 0.3f, u * 0.05f), depth = u / Mathf.Max(1f, reach);
                Dot(p, JawAt(Vector2.zero) + JawWay(a) * u, Solid(Shade(Color.Lerp(Black, C(150, 24, 32), depth * depth * 0.9f), 0.5f + 0.6f * depth + (fold - 0.5f) * 0.6f)));
            }

            if (palate) return;
            for (float u = 18f; u <= 84f; u += 0.5f)
            {
                float half = Curve(u, 18f, 8f, 50f, 9f, 72f, 6f, 84f, 1f), mid = 8f + 5f * Mathf.Sin((u - 18f) * 0.05f);
                for (float w = -half; w <= half; w += 0.5f)
                    Dot(p, JawAt(N(u, mid + w)), Solid(Shade(C(126, 40, 58), 0.75f + 0.4f * w / half - (Mathf.Abs(w - 1f) < 0.8f ? 0.28f : 0f))));
            }
        }

        private static void Needle(Color[,] p, Vector2 root, Vector2 way, float length, float wide, float dim)
        {
            way = way.normalized;
            var side = new Vector2(-way.y, way.x);
            for (float k = -0.12f; k <= 1f; k += 0.02f)
            {
                float r = wide * Mathf.Pow(1f - Mathf.Max(0f, k), 0.7f);
                for (float s = -r; s <= r; s += 0.4f)
                    Dot(p, root + way * (k * length) + side * s, Solid(Shade(Color.Lerp(C(160, 116, 78), Bone, Mathf.Clamp01(k * 2.2f)), dim * (s * Mathf.Sign(side.x) < 0f ? 1.06f : 0.72f))));
            }
        }

        /// <summary>Une défense de démon, plantée dans la mâchoire du bas, qui remonte devant la lèvre.</summary>
        private static void Tusk(Color[,] p, float u, float length, float wide, float dim)
        {
            Vector2 at = JawAt(N(u, -6f));
            Rod(p, at, at + JawWay(74f) * (length * 0.62f), at + JawWay(98f) * length, k => wide * 0.82f * Mathf.Pow(1f - k, 0.6f) + 0.3f, (k, f) =>
                Shade(Color.Lerp(C(128, 82, 52), Bone, Mathf.InverseLerp(0.04f, 0.4f, k + 0.05f * f)), dim * (0.86f + 0.26f * f + (Mathf.Abs(f - 0.3f) < 0.16f ? 0.2f : 0f) - (Mathf.Repeat(k * 9f, 1f) < 0.1f && k < 0.5f ? 0.2f : 0f))));
        }

        /// <summary>Une corne noire annelée, rougie à la base.</summary>
        private static void Horn(Color[,] p, Vector2 root, Vector2 bend, Vector2 tip, float wide, float dim) =>
            Rod(p, root, bend, tip, k => wide * Mathf.Pow(1f - k, 0.65f) + 0.4f, (k, f) =>
            {
                float ring = Mathf.Repeat(k * 11f + f * 0.2f, 1f);
                Color c = Color.Lerp(Color.Lerp(Paint, C(52, 40, 46), Mathf.InverseLerp(0.02f, 0.3f, k)), C(206, 184, 150), Mathf.InverseLerp(0.6f, 1f, k));
                return Shade(c, dim * (0.95f + 0.36f * f - (ring < 0.22f ? 0.34f : ring < 0.4f ? -0.2f : 0f)));
            });

        // =====================================================================
        // L'oeil
        // =====================================================================

        private static void Eye(Color[,] p)
        {
            for (int x = -17; x <= 17; x++)
            for (int y = -17; y <= 17; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y), turn = Mathf.Atan2(y, x);
                if (r > 15f) continue;
                Color c = Ink;
                if (r < 13.4f)
                {
                    float ray = Mathf.PerlinNoise(turn * 5f + 20f, r * 0.1f) - 0.5f;
                    c = Color.Lerp(C(255, 238, 150), C(240, 150, 30), Mathf.InverseLerp(2f, 8f, r + ray * 4f));
                    c = Color.Lerp(c, C(120, 34, 10), Mathf.InverseLerp(8.5f, 13.4f, r));
                    if (y > 7) c = Shade(c, 0.6f);
                }

                Dot(p, EyeAt + N(x, y), Solid(c));
            }

            Still(p, "Oeil");
            for (float y = -10f; y <= 10f; y += 0.5f)
            {
                float half = 2.6f * (1f - y * y / 101f);
                for (float x = -half; x <= half; x += 0.5f) Dot(p, EyeAt + N(x, y), Ink);
            }

            Disc(p, EyeAt.x - 5f, EyeAt.y + 5f, 1.8f, Color.white);
            EyeMoves(p, EyeAt, 14f, 14f, Shade(Paint, 0.55f));

            // L'arcade froncée du masque, qui coupe le haut de l'oeil.
            Rod(p, N(336, 186), N(362, 203), N(402, 170), k => 7.4f * Mathf.Sin(Mathf.Lerp(0.2f, 2.95f, k)) + 0.6f, (k, f) =>
                Shade(Color.Lerp(Color.Lerp(Paint, Black, 0.35f), Color.Lerp(Pale, Bone, 0.3f), Mathf.InverseLerp(-0.5f, 0.5f, f + (Mathf.PerlinNoise(k * 20f, f) - 0.5f))), 0.78f + 0.34f * f - (Mathf.Repeat(k * 7f - f * 0.3f, 1f) < 0.14f ? 0.3f : 0f)));
            Still(p, "Arcade");
        }

        // =====================================================================
        // Les nageoires, les épines, la queue
        // =====================================================================

        /// <summary>Une nageoire en éventail : rayons osseux barrés, membrane sombre bandée, au bord déchiré.</summary>
        private static void Fin(Color[,] p, Vector2[] roots, Vector2[] tips, float dim, int seed, float ray)
        {
            for (int i = 0; i < roots.Length - 1; i++)
            {
                float length = Mathf.Max(Vector2.Distance(roots[i], tips[i]), Vector2.Distance(roots[i + 1], tips[i + 1])), wide = Vector2.Distance(tips[i], tips[i + 1]);
                float deep = 0.09f + 0.13f * Hash(i, seed, 1111);
                for (float s = 0f; s <= 1f; s += 0.5f / wide)
                for (float t = 0f; t <= 1f; t += 0.5f / length)
                {
                    float edge = 1f - deep * 4f * s * (1f - s) - t + (Mathf.PerlinNoise(s * wide * 0.35f, seed + i * 3f) - 0.5f) * 0.09f;
                    if (edge < 0f) continue;
                    Vector2 at = Vector2.Lerp(Vector2.Lerp(roots[i], roots[i + 1], s), Vector2.Lerp(tips[i], tips[i + 1], s), t);
                    float hole = Mathf.PerlinNoise(at.x * 0.12f + seed, at.y * 0.12f + seed * 2f);
                    if (hole > 0.8f && t > 0.4f) continue;
                    // Des bandes pâles en travers, comme les pectorales des vraies rascasses.
                    float band = Mathf.Repeat(t * 4.2f + (Mathf.PerlinNoise(at.x * 0.07f, at.y * 0.07f + seed) - 0.5f) * 0.9f, 1f);
                    Color c = Color.Lerp(C(58, 16, 20), Red, Mathf.Clamp01(t * 0.9f));
                    if (band < 0.34f) c = Color.Lerp(c, Rust, 0.75f);
                    else if (band > 0.8f) c = Color.Lerp(c, Black, 0.6f);
                    Dot(p, at, Solid(Shade(c, dim * (0.82f + 0.3f * Mathf.Cos(s * Mathf.PI) - (edge < 0.035f || hole > 0.77f && t > 0.4f ? 0.34f : 0f)))));
                }
            }

            for (int i = 0; i < roots.Length; i++)
                Rod(p, roots[i], Vector2.Lerp(roots[i], tips[i], 0.5f) + N(2f, 1f), tips[i] + (tips[i] - roots[i]).normalized * 3f, k => ray * 0.66f * (1f - 0.7f * k),
                    (k, f) => Shade(Color.Lerp(C(84, 24, 26), Pale, 0.1f + 0.6f * k), dim * (0.85f + 0.3f * f - (Mathf.Repeat(k * 12f, 1f) < 0.16f ? 0.26f : 0f))));
        }

        /// <summary>Les épines venimeuses du dos : neuf dards d'os au bout verdâtre, et des voiles trouées entre eux.</summary>
        private static void Sails(Color[,] p)
        {
            const int Count = 9;
            var roots = new Vector2[Count];
            var tips = new Vector2[Count];
            for (int i = 0; i < Count; i++)
            {
                float x = 312f - i * 15f, tall = Curve(i, 0f, 34f, 1f, 54f, 2f, 68f, 3f, 74f, 5f, 72f, 7f, 58f, 8f, 46f) + (i % 2) * 5f;
                roots[i] = N(x, Top(x) - 6f);
                tips[i] = N(x - tall * 0.42f, Mathf.Min(Height - 4f, Top(x) + tall));
            }

            for (int i = 0; i < Count - 1; i++)
            for (float s = 0f; s <= 1f; s += 0.02f)
            for (float t = 0f; t <= 0.94f; t += 0.006f)
            {
                float edge = 0.9f - (0.36f + 0.2f * Hash(i, 2, 1113)) * 4f * s * (1f - s) - t + (Mathf.PerlinNoise(s * 8f, i * 3f) - 0.5f) * 0.1f;
                if (edge < 0f) continue;
                Vector2 at = Vector2.Lerp(Vector2.Lerp(roots[i], roots[i + 1], s), Vector2.Lerp(tips[i], tips[i + 1], s), t);
                float hole = Mathf.PerlinNoise(at.x * 0.13f + 7f, at.y * 0.13f + 3f);
                if (hole > 0.78f && t > 0.3f) continue;
                float vein = Mathf.Abs(Mathf.PerlinNoise(at.x * 0.1f + 50f, at.y * 0.1f) - 0.5f);
                Color c = Color.Lerp(C(50, 14, 20), C(142, 34, 30), Mathf.Clamp01(t + (Mathf.PerlinNoise(at.x * 0.05f, at.y * 0.05f) - 0.4f)));
                Dot(p, at, Solid(Shade(c, 0.85f + 0.3f * Mathf.Cos(s * Mathf.PI) + (vein < 0.016f ? 0.36f : 0f) - (edge < 0.04f ? 0.3f : 0f))));
            }

            for (int i = 0; i < Count; i++)
                Rod(p, roots[i], Vector2.Lerp(roots[i], tips[i], 0.5f) + N(5f, 2f), tips[i], k => 4.4f * Mathf.Pow(1f - k, 0.7f) + 0.5f, (k, f) =>
                    Shade(k > 0.78f ? Color.Lerp(Bone, C(150, 160, 58), Mathf.InverseLerp(0.78f, 0.9f, k)) : Color.Lerp(C(120, 40, 34), Bone, Mathf.InverseLerp(0f, 0.5f, k)), 0.9f + 0.32f * f - (Mathf.Repeat(k * 8f, 1f) < 0.1f ? 0.22f : 0f)));
        }

        /// <summary>La queue : un éventail de rayons finis en énormes hameçons de fer, et une rame brisée prise dedans.</summary>
        private static void Tail(Color[,] p)
        {
            var roots = new Vector2[7];
            var tips = new Vector2[7];
            for (int i = 0; i < 7; i++)
            {
                float a = Mathf.Lerp(62f, -62f, i / 6f) * Mathf.Deg2Rad;
                roots[i] = TailRoot + N(4f, 9f - i * 3f);
                tips[i] = TailRoot + N(-Mathf.Cos(a) * 68f, Mathf.Sin(a) * 92f);
            }

            Fin(p, roots, tips, 0.95f, 71, 3.6f);

            // La rame brisée, derrière les crochets de devant.
            Rod(p, N(26, 56), N(62, 76), N(98, 98), k => k > 0.94f ? 2f : 3f, (k, f) => Shade(C(134, 96, 58), 0.85f + 0.3f * f - (Mathf.PerlinNoise(k * 60f, f * 2f) > 0.6f ? 0.24f : 0f)));
            Rod(p, N(2, 43), N(16, 50), N(32, 59), k => 8f * Mathf.Sin(Mathf.Lerp(0.7f, 2.8f, k)), (k, f) => Shade(C(124, 86, 50), 0.85f + 0.24f * f - (Mathf.Abs(f) < 0.1f ? 0.3f : 0f)));

            for (int i = 0; i < 7; i++)
            {
                Vector2 way = (tips[i] - roots[i]).normalized;
                float turn = i <= 3 ? 1f : -1f;
                Hook(p, tips[i] - way * 8f, way, turn, i == 3 ? 38f : 34f);
                for (int j = 0; j < 2; j++) Hook(p, Vector2.Lerp(roots[i], tips[i], 0.46f + j * 0.24f), way, j == 0 ? -turn : turn, 13f);
            }
        }

        /// <summary>Un hameçon de fer rouillé : la tige, la courbe, la pointe et son ardillon.</summary>
        private static void Hook(Color[,] p, Vector2 at, Vector2 way, float turn, float size)
        {
            var side = new Vector2(-way.y, way.x) * turn;
            float thick = size * 0.066f + 0.6f;
            Color Metal(float k, float f) => Shade(Color.Lerp(Iron, C(138, 78, 46), Mathf.InverseLerp(0.5f, 0.7f, Mathf.PerlinNoise(at.x * 0.3f + k * 5f, at.y * 0.3f + f))), 0.9f + 0.5f * f);
            Vector2 elbow = at + way * (size * 0.62f), far = at + way * (size * 1.02f) + side * (size * 0.36f), tip = at + way * (size * 0.16f) + side * (size * 0.66f);
            Rod(p, at, Vector2.Lerp(at, elbow, 0.5f), elbow, k => thick, Metal);
            Rod(p, elbow, at + way * size, far, k => thick, Metal);
            Rod(p, far, at + way * (size * 0.98f) + side * (size * 0.78f), tip, k => thick * (1f - k * 0.85f) + 0.3f, (k, f) => k > 0.7f ? Shade(C(176, 180, 186), 0.95f + 0.3f * f) : Metal(k, f));
            if (size > 20f) Rod(p, Vector2.Lerp(far, tip, 0.62f) + side * (size * 0.1f), Vector2.Lerp(far, tip, 0.5f), Vector2.Lerp(far, tip, 0.5f) - side * (size * 0.16f) + way * (size * 0.02f), k => 1.6f * (1f - k) + 0.3f, Metal);
        }

        // =====================================================================
        // La corde sacrée
        // =====================================================================

        private static Vector2 RopeAt(float k) => Bend(N(312, 218), N(262, 142), N(292, 58), k);

        /// <summary>La grosse corde de paille tressée, autour du cou, qui s'effiloche.</summary>
        private static void Rope(Color[,] p)
        {
            Rod(p, N(312, 218), N(262, 142), N(292, 58), k => 7.4f + 0.7f * Mathf.Sin(k * 60f), (k, f) =>
            {
                float twist = Mathf.Repeat(k * 15f + f * 0.5f, 1f);
                return Shade(Color.Lerp(Straw, C(120, 88, 48), Mathf.PerlinNoise(k * 50f, f * 3f) * 0.7f), (twist < 0.16f ? 0.45f : 0.82f + 0.4f * Mathf.Sin(twist * Mathf.PI)) - 0.14f * Mathf.Abs(f));
            });
            for (int i = 0; i < 26; i++)
            {
                float k = Hash(i, 1, 1115), a = Hash(i, 3, 1115) * 6.28f;
                Vector2 at = RopeAt(k) + N(Mathf.Cos(a), Mathf.Sin(a)) * 6f, end = at + N(Mathf.Cos(a), Mathf.Sin(a) - 0.5f) * (4f + 5f * Hash(i, 5, 1115));
                for (float s = 0f; s <= 1f; s += 0.1f) Dot(p, Vector2.Lerp(at, end, s), Solid(Shade(Straw, 0.9f - 0.3f * s)));
            }
        }

        /// <summary>Un papier sacré plié en éclair, sali et déchiré au bout.</summary>
        private static void Charm(Color[,] p, Vector2 at, int seed)
        {
            for (int fold = 0; fold < 4; fold++)
            {
                float left = -7f - fold * 6.5f, low = at.y - 1f - fold * 8.5f;
                for (float y = 0f; y <= 12f; y += 0.5f)
                for (float x = 0f; x <= 12f; x += 0.5f)
                {
                    float torn = fold == 3 ? 4f + 5f * Mathf.PerlinNoise(x * 0.6f, seed * 3f) : 12f;
                    if (y > torn) continue;
                    var q = N(at.x + left + x + y * 0.3f, low - y);
                    float dirt = Mathf.PerlinNoise(q.x * 0.16f + seed, q.y * 0.16f);
                    bool rim = x < 0.6f || x > 11.4f || y < 0.6f || y > torn - 0.8f;
                    Dot(p, q, Solid(Shade(Color.Lerp(C(240, 234, 214), C(168, 138, 96), Mathf.InverseLerp(0.4f, 0.9f, dirt)), rim ? 0.4f : fold % 2 == 0 ? 0.98f : 0.8f)));
                }
            }
        }
    }
}
