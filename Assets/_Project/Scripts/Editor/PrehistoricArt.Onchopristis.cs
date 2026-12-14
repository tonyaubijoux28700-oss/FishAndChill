using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'Onchopristis, poisson-scie géant des fleuves du Crétacé, vu d'un peu au-dessus : une longue scie aux dents en harpon, un
    /// corps aplati tout en bruns, trois rangées d'épines blanches sur le dos, de larges nageoires et deux ailerons sur la queue.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string OnchopristisId = "onchopristis-numida";
        private const int OnchoWidth = 376;
        private const int OnchoHeight = 180;

        private static readonly Color OnchoBrown = C(142, 112, 76);
        private static readonly Color OnchoUmber = C(112, 84, 56);
        private static readonly Color OnchoDeep = C(66, 46, 30);
        private static readonly Color OnchoPale = C(182, 152, 110);
        private static readonly Color OnchoIvory = C(236, 226, 204);
        private static readonly Color OnchoInk = C(30, 20, 14);

        // Du front à la queue : position et demi-largeur.
        private static readonly Vector3[] OnchoSpine =
        {
            new Vector3(264, 92, 11.5f), new Vector3(248, 93, 19), new Vector3(226, 94, 26), new Vector3(198, 95, 30), new Vector3(168, 97, 26.5f), new Vector3(138, 99, 19),
            new Vector3(108, 101, 11.5f), new Vector3(80, 103, 8), new Vector3(56, 106, 5.6f), new Vector3(38, 110, 4),
        };

        private static readonly Vector2[] OnchoNearWing = { N(234, 76), N(226, 62), N(210, 42), N(188, 22), N(174, 17), N(167, 24), N(167, 42), N(162, 58), N(146, 80), N(168, 92), N(206, 92) };
        private static readonly Vector2[] OnchoFarWing = { N(236, 108), N(224, 126), N(206, 144), N(190, 154), N(181, 151), N(179, 137), N(171, 121), N(160, 108), N(196, 98) };
        private static readonly Vector2[] OnchoNearPelvic = { N(140, 90), N(130, 72), N(114, 59), N(105, 60), N(106, 73), N(108, 92) };
        private static readonly Vector2[] OnchoFarPelvic = { N(140, 110), N(129, 126), N(115, 135), N(109, 131), N(110, 119), N(108, 106) };
        private static readonly Vector2[] OnchoFirstDorsal = { N(106, 106), N(99, 126), N(88, 145), N(81, 147), N(80, 134), N(76, 108) };
        private static readonly Vector2[] OnchoSecondDorsal = { N(70, 106), N(63, 124), N(53, 141), N(47, 142), N(47, 130), N(44, 110) };
        private static readonly Vector2[] OnchoTail = { N(54, 108), N(38, 116), N(22, 134), N(10, 156), N(5, 157), N(9, 138), N(18, 118), N(21, 104), N(14, 91), N(18, 86), N(34, 93), N(54, 101) };

        private static Vector3[] _onchoPath;
        internal static Vector3[] OnchoPath => _onchoPath ??= SpinePath(OnchoSpine);

        private static float OnchoSawMid(float x) => Curve(x, 240f, 93f, 262f, 92f, 300f, 89f, 340f, 85f, 372f, 82f);
        private static float OnchoSawHalf(float x) => Curve(x, 240f, 15f, 262f, 10.6f, 282f, 8f, 310f, 6.8f, 345f, 6f, 358f, 5.8f, 365f, 4f, 368f, 0.6f);

        private static Color[,] Onchopristis()
        {
            var p = new Color[OnchoWidth, OnchoHeight];
            OnchoFin(p, OnchoFarWing, N(196, 102), 0.72f, 0f);
            Swing(p, "Grande nageoire", N(200, 104), 13f, 62f, 1f, 1f, Mathf.PI);
            OnchoFin(p, OnchoFarPelvic, N(124, 104), 0.72f, 0f);
            Swing(p, "Pelvienne", N(124, 104), 10f, 34f, 0.8f, 0.9f, 2.4f);
            OnchoFin(p, OnchoTail, N(52, 105), 0.94f, 0.2f);
            Swing(p, "Queue", N(56, 105), 13f, 64f, 0.8f, 1f, 1.2f);
            OnchoFin(p, OnchoSecondDorsal, N(57, 106), 0.94f, 0f);
            Swing(p, "Aileron", N(57, 107), 8f, 36f, 0.8f, 0.8f, 0.9f);
            OnchoFin(p, OnchoFirstDorsal, N(91, 104), 0.96f, 0f);
            Swing(p, "Aileron", N(91, 106), 7f, 42f, 0.8f, 0.8f, 0.6f);

            OnchoSaw(p, N(0, 0), false);
            Swing(p, "Scie", N(252, 92), 5f, 116f, 0.7f, 0.5f, 2.6f);
            OnchoBody(p);
            OnchoSpines(p);
            Still(p, "Corps");

            OnchoFin(p, OnchoNearPelvic, N(124, 94), 1f, 0.14f);
            Swing(p, "Pelvienne", N(124, 92), 12f, 36f, 0.8f, 0.9f, 1.8f);
            OnchoFin(p, OnchoNearWing, N(198, 92), 1.04f, 0.2f);
            Swing(p, "Grande nageoire", N(200, 88), 15f, 72f, 1f, 1.1f);
            OnchoFace(p);
            Body(p, 226f, 13f, 1f, 2.4f, 7f, OnchoInk, 0.6f);
            PixelArt.SelectiveOutline(p, OnchoInk, 0.6f);
            return p;
        }

        // =====================================================================
        // Les nageoires
        // =====================================================================

        /// <summary>Une nageoire brune marbrée, plus sombre vers la pointe et le bord de fuite ; <paramref name="melt"/> la fond dans le corps.</summary>
        private static void OnchoFin(Color[,] p, Vector2[] outline, Vector2 root, float dim, float melt)
        {
            var closed = new Vector2[outline.Length + 1];
            outline.CopyTo(closed, 0);
            closed[outline.Length] = outline[0];
            List<Vector2> shape = AquiSmooth(closed);
            float reach = 1f;
            foreach (Vector2 q in shape) reach = Mathf.Max(reach, Vector2.Distance(q, root));
            for (int x = 0; x < 260; x++)
            for (int y = 0; y < OnchoHeight; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                var q = new Vector2(x, y);
                float edge = AquiNearest(shape, q, out _), t = Vector2.Distance(q, root) / reach;
                float grain = Mathf.PerlinNoise(x * 0.3f + 6f, y * 0.3f) - 0.5f, cloud = Mathf.PerlinNoise(x * 0.08f + 2f, y * 0.08f + 33f) - 0.5f;
                float spot = Mathf.PerlinNoise(x * 0.19f + 40f, y * 0.19f);
                Color c = Color.Lerp(OnchoUmber, OnchoDeep, Mathf.Clamp01(0.2f + cloud * 1.3f));
                if (spot > 0.62f) c = Color.Lerp(c, OnchoPale, Mathf.InverseLerp(0.62f, 0.8f, spot) * 0.5f);
                c = Color.Lerp(c, C(72, 50, 34), Mathf.InverseLerp(0.72f, 1.04f, t + cloud * 0.4f) * 0.6f);
                float ray = Mathf.Repeat(Mathf.Atan2(q.y - root.y, q.x - root.x) * 20f + grain * 0.35f, 1f), light = 1f + grain * 0.2f;
                if (t > 0.42f) light += ray < 0.26f ? -0.12f : ray < 0.5f ? 0.06f : 0f;
                bool over = melt > 0f && p[x, y].a > 0.5f;
                if (edge < 2f && !over) light += 0.14f;
                if (Hash(x, y, 751) < 0.06f) light -= 0.13f;
                c = Shade(c, light * dim);
                if (over) c = Color.Lerp(p[x, y], c, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.14f, 0.14f + melt * 1.6f, t)));
                c.a = 1f;
                p[x, y] = c;
            }
        }

        // =====================================================================
        // Le corps
        // =====================================================================

        private static void OnchoBody(Color[,] p)
        {
            for (int x = 30; x < 280; x++)
            for (int y = 60; y < 130; y++)
            {
                if (!OnSpine(OnchoPath, x, y, out float s, out float u, out float near)) continue;
                float cloud = Mathf.PerlinNoise(x * 0.06f + 7f, y * 0.08f + 12f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.31f, y * 0.31f + 16f) - 0.5f;
                Color c = OnchoSkin(x, y, u, cloud, grain);

                // Le dos bombé prend la lumière un peu au-dessus du milieu ; le flanc tourné vers nous plonge dans l'ombre.
                float light = 0.82f + 0.3f * Mathf.Sin((u + 0.55f) * 1.05f) + grain * 0.16f;
                if (u < -0.8f) light -= 0.1f;
                if (near > -1.8f && u > 0f) light -= 0.1f;
                float skin = Hash(x, y, 757);
                if (skin > 0.94f) light += 0.13f; else if (skin < 0.07f) light -= 0.13f;
                c = Shade(c, light);
                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static Color OnchoSkin(float x, float y, float u, float cloud, float grain)
        {
            // Large bande brune au milieu, flancs plus sombres, lisière pâle en bas.
            float h = Mathf.Abs(u - 0.12f) + cloud * 0.5f + grain * 0.16f;
            Color c = Color.Lerp(OnchoBrown, OnchoUmber, Mathf.InverseLerp(0.38f, 0.66f, h));
            float spot = Mathf.PerlinNoise(x * 0.17f + 60f, y * 0.17f + 8f);
            if (spot > 0.63f) c = Color.Lerp(c, OnchoPale, Mathf.InverseLerp(0.63f, 0.8f, spot) * 0.4f);
            else if (spot < 0.34f) c = Color.Lerp(c, OnchoDeep, Mathf.InverseLerp(0.34f, 0.2f, spot) * 0.6f);
            if (u < -0.7f) c = Color.Lerp(c, C(190, 164, 124), Mathf.InverseLerp(-0.7f, -0.95f, u) * 0.7f);
            return c;
        }

        /// <summary>Trois rangées d'épines blanches, couchées vers la queue.</summary>
        private static void OnchoSpines(Color[,] p)
        {
            for (int row = 0; row < 3; row++)
            for (int i = 34 + row * 2; i < 136; i += 5)
            {
                Vector3 s = OnchoPath[i];
                float lane = new[] { 0.62f, 0.16f, -0.3f }[row];
                Vector2 at = new Vector2(s.x, s.y + lane * s.z);
                float size = (row == 1 ? 5f : 4f) * Mathf.Lerp(1f, 0.6f, Mathf.InverseLerp(80f, 136f, i));
                for (float k = 0f; k < size; k += 0.5f)
                {
                    Vector2 q = at + new Vector2(-k, k * 0.5f);
                    Dot(p, q + N(0, -1), Darker(OnchoBrown, 0.55f));
                    Dot(p, q, k > size * 0.6f ? C(250, 244, 230) : OnchoIvory);
                    if (k < size * 0.4f) Dot(p, q + N(0, 1), Shade(OnchoIvory, 0.9f));
                }
            }
        }

        private static void OnchoFace(Color[,] p)
        {
            // L'évent, derrière l'oeil, et quelques rides du front.
            for (float k = 0f; k <= 1f; k += 0.08f)
            {
                Vector2 q = N(227, 84) + new Vector2(-2.4f * Mathf.Sin(k * Mathf.PI), Mathf.Lerp(-3f, 3f, k));
                Dot(p, q, OnchoInk);
                Dot(p, q + N(1, 0), Darker(OnchoDeep, 0.8f));
                Dot(p, q + N(-1, 0), Shade(OnchoUmber, 1.24f));
            }

            for (int i = 0; i < 9; i++) Dot(p, N(246 + i * 3, 88 + i * 5 % 11), Darker(OnchoBrown, 0.6f));

            // L'autre oeil, au bord du crâne, presque caché.
            Disc(p, 240f, 106f, 3.4f, Darker(OnchoBrown, 0.6f));
            Disc(p, 240f, 106.6f, 2.6f, Shade(OnchoBrown, 1.14f));
            for (int x = 238; x <= 242; x++) Dot(p, N(x, 106), OnchoInk);

            Vector2 e = N(240, 84);
            for (int x = -8; x <= 8; x++)
            for (int y = -6; y <= 7; y++)
            {
                float r = Mathf.Sqrt(x * x / 64f + y * y / 42f);
                if (r <= 1f) Dot(p, e + N(x, y), r > 0.84f ? Darker(OnchoBrown, 0.58f) : Shade(OnchoBrown, 1f + y * 0.05f));
            }

            Disc(p, e.x, e.y, 4.4f, OnchoInk);
            Disc(p, e.x, e.y, 3.5f, C(214, 178, 88));
            Disc(p, e.x, e.y - 1.2f, 2.3f, C(232, 206, 124));
            Still(p, "Oeil");
            for (int x = -3; x <= 3; x++) Dot(p, e + N(x, 0), C(12, 12, 14));
            Dot(p, e + N(-1, -1), C(12, 12, 14));
            Dot(p, e + N(0, -1), C(12, 12, 14));
            Dot(p, e + N(1, -1), C(12, 12, 14));
            Dot(p, e + N(-1, 2), Color.white);
            EyeMoves(p, e, 4.8f, 4.6f, Shade(OnchoBrown, 0.94f));
        }

        // =====================================================================
        // La scie
        // =====================================================================

        /// <summary>La lame et ses dents : grandes dents en harpon, petites entre deux. <paramref name="fossil"/> : en os.</summary>
        private static void OnchoSaw(Color[,] p, Vector2 shift, bool fossil)
        {
            for (int i = 0; i < 17; i++)
            {
                float x = 264f + i * 6f, grow = Mathf.Lerp(0.6f, 1f, Mathf.InverseLerp(262f, 300f, x));
                bool big = i % 2 == 0;
                float length = (big ? 12f - i % 3 : 6.5f) * grow;
                OnchoTooth(p, new Vector2(x, OnchoSawMid(x) + OnchoSawHalf(x) - 0.6f) + shift, 1f, length, big, fossil);
                OnchoTooth(p, new Vector2(x + 2f, OnchoSawMid(x) - OnchoSawHalf(x) + 0.6f) + shift, -1f, length, big, fossil);
            }

            for (int x = 238; x < 369; x++)
            for (int y = 60; y < 120; y++)
            {
                float half = OnchoSawHalf(x), u = (y - OnchoSawMid(x)) / half;
                if (Mathf.Abs(u) > 1f) continue;
                float cloud = Mathf.PerlinNoise(x * 0.06f + 7f, y * 0.08f + 12f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.31f, y * 0.31f + 16f) - 0.5f;
                Color c = fossil ? Color.Lerp(BoneColor, BoneLight, Mathf.Clamp01(0.5f + u * 0.4f + grain)) : OnchoSkin(x, y, u * 0.8f, cloud, grain);
                if (!fossil) c = Color.Lerp(c, OnchoDeep, Mathf.InverseLerp(300f, 368f, x) * 0.4f);
                // Une arête au milieu, un sillon de chaque côté, le bord un peu relevé.
                float light = 0.88f + 0.2f * u + grain * 0.2f;
                if (Mathf.Abs(u) < 0.16f) light += 0.16f;
                else if (Mathf.Abs(Mathf.Abs(u) - 0.4f) < 0.12f) light -= 0.16f;
                if (Mathf.Abs(u) > 0.78f) light += u > 0f ? 0.1f : -0.1f;
                if (Hash(x, y, 761) < 0.07f) light -= 0.14f;
                c = Shade(c, light);
                c.a = 1f;
                PixelArt.Set(p, x + (int)shift.x, y + (int)shift.y, c);
            }
        }

        private static void OnchoTooth(Color[,] p, Vector2 root, float way, float length, bool hook, bool fossil)
        {
            Color ivory = fossil ? Shade(BoneLight, 1.2f) : OnchoIvory, dark = fossil ? Darker(BoneColor, 0.7f) : C(150, 134, 116);
            for (float k = 0f; k <= length; k += 0.4f)
            {
                float t = k / length;
                // La pointe se recourbe vers l'arrière.
                Vector2 at = root + new Vector2(1.6f * t - 4.2f * t * t, way * k);
                float wide = hook ? Mathf.Lerp(1.9f, 0.3f, t) : Mathf.Lerp(1.2f, 0.2f, t);
                for (float s = -wide; s <= wide; s += 0.5f) Dot(p, at + new Vector2(s, 0f), s < -wide * 0.2f ? dark : Shade(ivory, 0.86f + 0.2f * t));
                // Le petit crochet du harpon.
                if (hook && t > 0.58f && t < 0.72f) Dot(p, at + new Vector2(-2f, -way), ivory);
            }
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>La scie et ses dents, dures comme la pierre ; du reste, en cartilage, l'ombre, la colonne et les rayons.</summary>
        private static Color[,] OnchopristisSlab()
        {
            Color[,] alive = Onchopristis();
            Color[,] p = BlankSlab(OnchoWidth + Margin * 2, OnchoHeight + Margin * 2, 113);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < OnchoWidth; x++)
            for (int y = 0; y < OnchoHeight; y++)
            {
                if (alive[x, y].a < 0.5f || !OnSlab(p, x + Margin, y + Margin)) continue;
                bool body = OnSpine(OnchoPath, x, y, out _, out _, out _);
                float film = (body ? 0.46f : 0.28f) + (Mathf.PerlinNoise(x * 0.13f + 8f, y * 0.13f) - 0.5f) * 0.4f;
                p[x + Margin, y + Margin] = Color.Lerp(p[x + Margin, y + Margin], C(92, 70, 52), film);
            }

            Color shadow = Darker(BoneColor, 0.62f);
            FinRods(p, OnchoFarWing, N(198, 106), shift, shadow);
            FinRods(p, OnchoNearWing, N(198, 84), shift, shadow);
            FinRods(p, OnchoFarPelvic, N(124, 108), shift, shadow);
            FinRods(p, OnchoNearPelvic, N(124, 90), shift, shadow);
            FinRods(p, OnchoFirstDorsal, N(92, 108), shift, shadow);
            FinRods(p, OnchoSecondDorsal, N(58, 110), shift, shadow);
            FinRods(p, OnchoTail, N(50, 105), shift, shadow);

            // Le crâne de cartilage, puis la colonne et les épines du dos.
            ThickBone(p, N(256, 92) + shift, N(226, 94) + shift, 5.4f, shadow);
            ThickBone(p, N(238, 106) + shift, N(236, 82) + shift, 2.4f, shadow);
            for (int i = 30; i < OnchoPath.Length; i += i < 110 ? 3 : 4)
                Pebble(p, new Vector2(OnchoPath[i].x, OnchoPath[i].y) + shift, Mathf.Clamp(OnchoPath[i].z * 0.16f, 1.1f, 3.4f), shadow);
            for (int row = 0; row < 2; row++)
            for (int i = 38; i < 134; i += 6)
            {
                Vector2 at = new Vector2(OnchoPath[i].x, OnchoPath[i].y + (row == 0 ? 0.56f : -0.5f) * OnchoPath[i].z) + shift;
                for (float k = 0f; k < 3.4f; k += 0.5f) Dot(p, at + new Vector2(-k, k * 0.4f), Shade(BoneLight, 1.2f));
            }

            OnchoSaw(p, shift, true);
            p = Rock(p, blank, OnchoWidth + OnchoHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
