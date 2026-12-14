using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ipupiara, le payara géant du Fleuve Amazone, le « poisson-vampire », en pièces animées : de profil, tête à droite, flancs
    /// d'acier décharnés aux côtes saillantes, veinés de rouge, nageoires en ailes de chauve-souris déchirées, oeil rouge sang, et
    /// deux crocs immenses plantés dans la mâchoire du bas, qui passent devant le museau quand la gueule se ferme.
    /// </summary>
    public static class IpupiaraArt
    {
        public const int Width = 470;
        public const int Height = 290;

        private static readonly Color Back = C(30, 33, 46);
        private static readonly Color Steel = C(66, 74, 90);
        private static readonly Color Silver = C(132, 142, 150);
        private static readonly Color Blood = C(146, 22, 30);
        private static readonly Color DarkBlood = C(58, 12, 24);
        private static readonly Color Wine = C(104, 26, 40);
        private static readonly Color Bone = C(232, 220, 190);
        private static readonly Color Ink = C(9, 8, 13);

        private const float UpperHeading = 22f;
        private const float JawHeading = -22f;
        private const float Open = 42f;
        private static readonly Vector2 Hinge = N(338, 130);
        private static readonly Vector2 EyeAt = N(354, 176);

        private static float Top(float x) => Curve(x, 66f, 141f, 100f, 150f, 140f, 168f, 190f, 190f, 236f, 206f, 276f, 213f, 306f, 211f, 336f, 205f, 366f, 199f, 396f, 190f, 420f, 184f, 434f, 178f, 440f, 170f);
        private static float Low(float x) => x > Hinge.x ? UpperLip(x) : Curve(x, 66f, 121f, 100f, 112f, 140f, 96f, 190f, 76f, 236f, 62f, 272f, 58f, 300f, 66f, 322f, 88f, 338f, 112f);
        private static float UpperLip(float x) => Hinge.y + (x - Hinge.x) * Mathf.Tan(UpperHeading * Mathf.Deg2Rad) + 2.4f * Mathf.Sin((x - Hinge.x) * 0.09f);
        private static float Cover(float y) => Curve(y, 58f, 322f, 80f, 306f, 106f, 292f, 134f, 287f, 160f, 290f, 188f, 302f, 214f, 318f);

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            var p = new Color[Width, Height];

            // Le côté du fond.
            Wing(p, new[] { N(304, 96), N(302, 94), N(300, 92), N(298, 90), N(296, 90) }, new[] { N(372, 44), N(356, 20), N(328, 13), N(304, 20), N(290, 44) }, 0.55f, 3);
            Swing(p, "Aile du fond", N(302, 94), 18f, 90f, 0.5f, 0.8f, 0.9f);

            Wing(p, new[] { N(78, 138), N(76, 136), N(74, 134), N(72, 131), N(74, 128), N(76, 126), N(78, 124) },
                new[] { N(40, 230), N(14, 206), N(20, 166), N(36, 132), N(20, 96), N(10, 56), N(38, 32) }, 1f, 11);
            Swing(p, "Queue", N(78, 131), 13f, 96f, 0.7f, 0.9f, 1.6f);
            Wing(p, new[] { N(216, 194), N(200, 188), N(184, 181), N(168, 174), N(152, 168), N(140, 163) },
                new[] { N(222, 258), N(194, 274), N(164, 264), N(138, 244), N(120, 218), N(112, 188) }, 0.92f, 23);
            Swing(p, "Dorsale", N(182, 178), 6f, 90f, 0.9f, 0.9f, 0.5f);
            Wing(p, new[] { N(206, 76), N(184, 82), N(162, 90), N(140, 98), N(118, 108), N(100, 114) },
                new[] { N(190, 28), N(164, 30), N(138, 42), N(114, 58), N(96, 76), N(84, 98) }, 0.86f, 31);
            Swing(p, "Anale", N(152, 94), 7f, 70f, 0.9f, 0.9f, 2.4f);

            // Le fond de la gueule et le croc de l'autre côté montent et descendent avec la mâchoire.
            Throat(p, true);
            Still(p, "Palais");
            Throat(p, false);
            Fang(p, 92f, 72f, 8f, 0.72f);
            for (int i = 0; i < 5; i++) Needle(p, JawAt(N(26 + i * 13, 2)), JawWay(94f), 13f - i % 2 * 4f, 2.4f, 0.66f);
            JawMoves(p, "Gueule");

            for (int i = 0; i < 7; i++) UpperTooth(p, 352f + i * 12f, 11f, 0.66f);
            for (int i = 0; i < 8; i++) UpperTooth(p, 346f + i * 11.6f, i == 6 ? 27f : i == 3 ? 20f : 13f - i % 2 * 3f, 1f);
            Flesh(p);
            Still(p, "Corps");
            Eye(p);

            for (int i = 0; i < 7; i++) Needle(p, JawAt(N(16 + i * 10.4f, 1)), JawWay(96f), i == 3 ? 20f : 14f - i % 2 * 5f, 2.8f, 1f);
            Fang(p, 84f, 84f, 9.6f, 1f);
            LowerJaw(p);
            JawMoves(p, "Mâchoire");

            Wing(p, new[] { N(288, 100), N(286, 97), N(284, 94), N(282, 91), N(280, 89), N(278, 88) },
                new[] { N(304, 24), N(274, 12), N(238, 12), N(206, 26), N(188, 48), N(196, 78) }, 1.1f, 47);
            Swing(p, "Aile", N(284, 94), 21f, 100f, 0.5f, 0.8f, 0f);

            PrehistoricArt.Body(p, 330f, 15f, 3f, 2.2f, 3f, Ink, 0.62f);
            PixelArt.SelectiveOutline(p, Ink, 0.62f);
            return p;
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }

        // =====================================================================
        // Le corps et le crâne
        // =====================================================================

        private static void Flesh(Color[,] p)
        {
            for (int x = 66; x <= 440; x++)
            {
                float top = Top(x), low = Low(x);
                for (int y = Mathf.CeilToInt(low); y <= top; y++)
                {
                    float v = (y - low) / Mathf.Max(1f, top - low), behind = x - Cover(y);
                    Color c = behind > 0f ? Skull(x, y, v) : behind > -8f && y > 66 && y < 196 ? Gill(x, y, behind) : Flank(x, y, v);
                    if (behind <= -8f && behind > -14f) c = Shade(c, 0.6f + 0.06f * (-8f - behind));
                    p[x, y] = Solid(c);
                }
            }
        }

        /// <summary>Les branchies rouges, dans la fente derrière l'ouïe.</summary>
        private static Color Gill(float x, float y, float behind) =>
            Shade(Color.Lerp(DarkBlood, C(188, 36, 40), Mathf.Clamp01(Mathf.PerlinNoise(y * 0.42f, behind * 0.16f + 3f) * 1.5f - 0.3f)), behind > -2.4f ? 0.35f : 0.65f + 0.06f * (behind + 8f));

        private static Color Flank(float x, float y, float v)
        {
            float cloud = Mathf.PerlinNoise(x * 0.04f + 7f, y * 0.06f + 21f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.33f + 50f, y * 0.33f) - 0.5f;
            float h = v + cloud * 0.3f + grain * 0.1f;
            Color c = h > 0.55f ? Color.Lerp(Steel, Back, Mathf.InverseLerp(0.55f, 0.82f, h)) : Color.Lerp(Silver, Steel, Mathf.InverseLerp(0.18f, 0.55f, h));
            c = Color.Lerp(c, C(112, 84, 92), Mathf.InverseLerp(0.16f, 0f, h) * 0.7f);
            float light = 0.72f + 0.42f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.72f) + grain * 0.12f;

            // Les écailles, en quinconce : creux sombre derrière, bord clair devant.
            float row = y / 5f, column = (x + (Mathf.FloorToInt(row) % 2 == 0 ? 0f : 3.5f)) / 7f, sx = Mathf.Repeat(column, 1f), sy = Mathf.Repeat(row, 1f) - 0.5f, arc = sx - 1.2f * sy * sy;
            if (arc < 0.14f) light -= 0.24f; else if (arc < 0.32f) light += 0.14f;
            light += (Hash(Mathf.FloorToInt(column), Mathf.FloorToInt(row), 871) - 0.5f) * 0.24f;

            // Les côtes qui tendent la peau.
            if (x > 130f && x < 282f && v > 0.14f && v < 0.66f)
            {
                float rib = Mathf.Repeat((x + 150f * (v - 0.62f) * (v - 0.62f)) / 17f, 1f), strength = Mathf.Sin(Mathf.InverseLerp(0.14f, 0.66f, v) * Mathf.PI) * Mathf.InverseLerp(130f, 190f, x);
                light += (rib < 0.4f ? 0.2f : rib > 0.62f ? -0.3f : 0f) * strength;
            }

            // Ligne latérale, et reflet mouillé sur le dos.
            float line = Mathf.Abs(v - 0.6f - 0.02f * Mathf.Sin(x * 0.05f));
            if (line < 0.012f) light -= 0.34f; else if (line < 0.026f) light += 0.2f;
            light += Sheen(x, v, 0.86f);
            c = Shade(c, light);

            // La tache noire des payaras, derrière l'ouïe.
            float spot = Mathf.Sqrt(Mathf.Pow((x - 268f) / 11f, 2f) + Mathf.Pow((y - 156f) / 15f, 2f)) + cloud * 1.1f + grain * 0.9f;
            if (spot < 1.1f) c = Color.Lerp(c, Ink, 0.8f * Mathf.InverseLerp(1.1f, 0.7f, spot));
            return Veins(c, x, y, Mathf.InverseLerp(170f, 280f, x) * Mathf.InverseLerp(0.75f, 0.3f, v) * 0.75f);
        }

        /// <summary>Le reflet mouillé du dos, qui s'amincit et s'interrompt.</summary>
        private static float Sheen(float x, float v, float at)
        {
            float force = Mathf.InverseLerp(0.3f, 0.7f, Mathf.PerlinNoise(x * 0.045f, 9.3f)), wide = 0.035f * force;
            return Mathf.Abs(v - at - 0.02f * Mathf.Sin(x * 0.06f)) < wide ? 0.42f * force : 0f;
        }

        /// <summary>Des veines rouges sous la peau, plus nombreuses près de l'ouïe et de la gueule.</summary>
        private static Color Veins(Color c, float x, float y, float strength)
        {
            float warp = Mathf.PerlinNoise(x * 0.12f, y * 0.12f + 70f) * 0.22f, vein = Mathf.Abs(Mathf.PerlinNoise(x * 0.034f + 31f + warp, y * 0.055f + 13f + warp) - 0.5f);
            float wide = 0.026f * strength;
            if (vein < wide) return Color.Lerp(c, Blood, 0.85f);
            return vein < wide * 2.4f ? Color.Lerp(c, Wine, 0.45f) : c;
        }

        private static Color Skull(float x, float y, float v)
        {
            float cloud = Mathf.PerlinNoise(x * 0.06f + 3f, y * 0.07f + 41f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.3f + 80f, y * 0.3f) - 0.5f;
            float h = v + cloud * 0.4f + grain * 0.16f, behind = x - Cover(y), light = 0.76f + 0.36f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.7f) + grain * 0.2f;
            Color c = h > 0.5f ? Color.Lerp(Steel, Back, Mathf.InverseLerp(0.5f, 0.8f, h)) : Color.Lerp(Silver, Steel, Mathf.InverseLerp(0.05f, 0.5f, h));

            // Plaques osseuses : bord de l'ouïe, puis le sillon de la joue et ses rayons.
            if (behind < 3f) light += 0.4f;
            float cheek = behind - 24f - 5f * Mathf.Sin(y * 0.05f);
            if (Mathf.Abs(cheek) < 1.4f) light -= 0.45f; else if (cheek > 0f && cheek < 4f) light += 0.2f;
            if (cheek < 0f && behind > 4f && Mathf.Repeat(Mathf.Atan2(y - 172f, x - 336f) * 9f, 1f) < 0.22f) light -= 0.22f;

            // Orbite creuse, arcade, museau ridé.
            float eye = Vector2.Distance(N(x, y), EyeAt);
            if (eye < 25f) light -= Mathf.InverseLerp(25f, 15f, eye) * 0.42f;
            if (x > 376f && v > 0.2f && Mathf.Repeat((x + 5f * Mathf.Sin(y * 0.2f)) / 9f, 1f) < 0.2f) light -= 0.28f;
            light += Sheen(x, v, 0.9f);
            if (Hash((int)x, (int)y, 877) < 0.06f) light -= 0.24f;
            if (Vector2.Distance(N(x, y * 1.4f), N(418, 177 * 1.4f)) < 4f) light = 0.2f;

            // La gencive, à vif au bord de la lèvre.
            if (x > Hinge.x + 2f)
            {
                float lip = y - UpperLip(x);
                if (lip < 5f) return Shade(Color.Lerp(Blood, C(196, 70, 72), lip < 2f ? 0.1f : 0.6f), 0.95f + grain * 0.5f);
                if (lip < 7f) light -= 0.35f;
            }

            return Veins(Shade(c, light), x, y, Mathf.InverseLerp(0.8f, 0.2f, v) * 1.1f);
        }

        private static void UpperTooth(Color[,] p, float x, float length, float dim) => Needle(p, N(x, UpperLip(x) + 2f), N(0.1f, -1f), length, 2.8f, dim);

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
            BeastCutter.Active?.Cut(p, new BeastPart { Name = name, Move = BeastMove.Jaw, Pivot = Hinge, Amount = -Open - 4f, Rest = Open, Flex = 1f });

        private static float JawTop(float u) => Curve(u, -16f, 12f, -4f, 6f, 8f, 1f, 40f, 1f, 74f, 2f, 92f, 5f, 103f, 10f, 108f, 12f);
        private static float JawLow(float u) => Curve(u, -16f, -14f, -4f, -24f, 14f, -27f, 44f, -24f, 72f, -20f, 92f, -14f, 103f, -4f, 108f, 8f);

        private static void LowerJaw(Color[,] p)
        {
            for (float u = -16f; u <= 108f; u += 0.5f)
            for (float w = JawLow(u); w <= JawTop(u); w += 0.5f)
            {
                Vector2 at = JawAt(N(u, w));
                int x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
                float v = (w - JawLow(u)) / Mathf.Max(1f, JawTop(u) - JawLow(u)), lip = JawTop(u) - w;
                float cloud = Mathf.PerlinNoise(x * 0.07f + 60f, y * 0.08f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.31f, y * 0.31f + 90f) - 0.5f;
                Color c = Color.Lerp(Silver, Steel, Mathf.Clamp01(0.35f + v * 0.5f + cloud));
                float light = 0.6f + 0.5f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.66f) + grain * 0.24f;
                if (u > 4f && lip < 4.4f) c = Color.Lerp(Blood, C(196, 70, 72), lip < 1.6f ? 0.7f : 0.15f);
                else
                {
                    if (u > 4f && lip < 6.4f) light -= 0.3f;
                    // Sillon de l'os et pores du menton.
                    float groove = Mathf.Abs(v - 0.42f - 0.05f * Mathf.Sin(u * 0.07f));
                    if (u < 88f && groove < 0.04f) light -= 0.4f; else if (u < 88f && groove < 0.1f && v > 0.42f) light += 0.2f;
                    if (Hash(x / 2, y / 2, 881) < 0.07f) light -= 0.3f;
                    if (v < 0.14f) light -= 0.16f;
                    // La poche osseuse d'où sort le grand croc.
                    float socket = Mathf.Sqrt(Mathf.Pow((u - 84f) / 13f, 2f) + Mathf.Pow((w - 1f) / 14f, 2f));
                    if (socket < 1f) light += socket > 0.8f ? -0.3f : 0.16f;
                    c = Veins(c, x, y, 0.9f);
                }

                Dot(p, at, Solid(Shade(c, light)));
            }
        }

        /// <summary>La joue tendue entre les deux mâchoires : la moitié du haut (le palais) reste au crâne, celle du bas suit la
        /// mâchoire avec la langue, sinon le palais ressortirait au-dessus du museau quand la gueule se ferme.</summary>
        private static void Throat(Color[,] p, bool palate)
        {
            const float seam = Open * 0.46f;
            for (float u = 0f; u <= 100f; u += 0.5f)
            for (float a = palate ? seam - 4f : 0f; a <= (palate ? Open : seam); a += 0.35f)
            {
                // La membrane se creuse entre les deux lèvres.
                float middle = Mathf.Abs(a / Open - 0.46f) * 2f, reach = Mathf.Lerp(46f, 100f, Mathf.Pow(middle, 2.6f));
                if (u > reach) continue;
                Vector2 at = JawAt(Vector2.zero) + JawWay(a) * u;
                float fold = Mathf.PerlinNoise(a * 0.3f, u * 0.05f), depth = u / Mathf.Max(1f, reach);
                Color c = Color.Lerp(DarkBlood, Blood, depth * depth * 0.9f);
                Dot(p, at, Solid(Shade(c, 0.5f + 0.5f * depth + (fold - 0.5f) * 0.6f)));
            }

            if (palate) return;
            for (float u = 18f; u <= 70f; u += 0.5f)
            {
                float half = Curve(u, 18f, 6f, 46f, 7f, 62f, 4.5f, 70f, 1f), mid = 6f + 4f * Mathf.Sin((u - 18f) * 0.05f);
                for (float w = -half; w <= half; w += 0.5f)
                    Dot(p, JawAt(N(u, mid + w)), Solid(Shade(C(150, 48, 60), 0.75f + 0.35f * w / half - (Mathf.Abs(w - 1f) < 0.7f ? 0.25f : 0f))));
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
                    Dot(p, root + way * (k * length) + side * s, Solid(Shade(Color.Lerp(C(176, 138, 104), Bone, Mathf.Clamp01(k * 2.4f)), dim * (s * Mathf.Sign(side.x) < 0f ? 1.06f : 0.74f))));
            }
        }

        /// <summary>Un des deux crocs géants, légèrement courbé vers l'arrière, la racine tachée de sang.</summary>
        private static void Fang(Color[,] p, float u, float length, float wide, float dim)
        {
            Vector2 at = JawAt(N(u, -4f));
            for (float k = 0f; k <= 1f; k += 0.003f)
            {
                Vector2 way = JawWay(84f + 24f * k), side = new Vector2(-way.y, way.x);
                float r = wide * Mathf.Pow(1f - k, 0.62f) * 0.8f;
                for (int pass = 0; pass < 2; pass++)
                for (float s = -r - 1f; s <= r + 1f; s += 0.4f)
                {
                    bool rim = Mathf.Abs(s) > r;
                    if (rim != (pass == 0)) continue;
                    float f = s / Mathf.Max(0.5f, r), crack = Mathf.PerlinNoise(k * 26f, s * 0.14f + 5f);
                    Color c = Color.Lerp(C(150, 104, 78), Bone, Mathf.InverseLerp(0.06f, 0.34f, k + 0.04f * f));
                    float light = 0.92f - 0.3f * f + (Mathf.Abs(f + 0.3f) < 0.16f ? 0.24f : 0f) - (Mathf.Abs(crack - 0.5f) < 0.016f ? 0.3f : 0f);
                    // Des coulures de sang descendent de la pointe et remontent de la gencive.
                    float stain = Mathf.PerlinNoise(s * 0.5f + 12f, 3f + u);
                    if (k < 0.1f + 0.16f * stain || (k > 0.97f - 0.3f * stain && f < 0.4f)) c = Color.Lerp(c, Blood, 0.82f);
                    Vector2 q = at + side * s;
                    int x = Mathf.RoundToInt(q.x), y = Mathf.RoundToInt(q.y);
                    if (rim && x >= 0 && y >= 0 && x < Width && y < Height && p[x, y].a < 0.5f) continue;
                    Dot(p, q, rim ? Ink : Solid(Shade(c, light * dim)));
                }

                at += way * (0.003f * length);
            }
        }

        // =====================================================================
        // Les ailes de chauve-souris
        // =====================================================================

        /// <summary>Des doigts osseux griffus, et entre eux une membrane festonnée, veinée, trouée et déchirée au bord.</summary>
        private static void Wing(Color[,] p, Vector2[] roots, Vector2[] tips, float dim, int seed)
        {
            for (int i = 0; i < roots.Length - 1; i++)
            {
                float length = Mathf.Max(Vector2.Distance(roots[i], tips[i]), Vector2.Distance(roots[i + 1], tips[i + 1])), wide = Vector2.Distance(tips[i], tips[i + 1]);
                float deep = 0.16f + 0.12f * Hash(i, seed, 891), tear = Hash(i, seed, 893);
                for (float s = 0f; s <= 1f; s += 0.5f / wide)
                for (float t = 0f; t <= 1f; t += 0.5f / length)
                {
                    float edge = 1f - deep * 4f * s * (1f - s) - t;
                    // Une déchirure en pointe dans une membrane sur deux, et le bord effiloché.
                    if (tear > 0.5f) edge = Mathf.Min(edge, (Mathf.Abs(s - 0.3f - 0.4f * Hash(i, seed, 895)) - 0.07f * (t - 0.5f) * 2f) * 2f + (t < 0.55f ? 1f : 0f));
                    edge += (Mathf.PerlinNoise(s * wide * 0.3f, seed + i * 3f) - 0.5f) * 0.05f;
                    if (edge < 0f) continue;
                    Vector2 at = Vector2.Lerp(Vector2.Lerp(roots[i], roots[i + 1], s), Vector2.Lerp(tips[i], tips[i + 1], s), t);
                    float hole = Mathf.PerlinNoise(at.x * 0.11f + seed, at.y * 0.11f + seed * 2f);
                    if (hole > 0.82f && t > 0.4f) continue;
                    float cloud = Mathf.PerlinNoise(at.x * 0.06f + seed, at.y * 0.06f) - 0.5f, vein = Mathf.Abs(Mathf.PerlinNoise(at.x * 0.09f + 20f, at.y * 0.09f + seed) - 0.5f);
                    Color c = Color.Lerp(C(40, 20, 32), Wine, Mathf.Clamp01(0.15f + t * 0.8f + cloud * 0.8f));
                    // La peau se creuse entre les doigts.
                    float light = 0.8f + 0.34f * Mathf.Cos(s * Mathf.PI) + (vein < 0.016f ? 0.42f : 0f) - (edge < 0.03f || hole > 0.79f && t > 0.4f ? 0.34f : 0f);
                    Dot(p, at, Solid(Shade(c, light * dim)));
                }
            }

            for (int i = 0; i < roots.Length; i++)
            {
                Vector2 way = tips[i] - roots[i], side = new Vector2(-way.y, way.x).normalized;
                float bow = (i % 2 == 0 ? 1f : 0.6f) * 2f;
                for (float k = 0f; k <= 1.07f; k += 0.4f / way.magnitude)
                {
                    bool claw = k > 0.95f;
                    float r = claw ? 2f * Mathf.InverseLerp(1.07f, 0.95f, k) : Mathf.Lerp(4f, 1.3f, k) + (Mathf.Abs(k - 0.5f) < 0.035f ? 1.2f : 0f);
                    Vector2 mid = roots[i] + way * k + side * (bow * Mathf.Sin(Mathf.Min(1f, k) * Mathf.PI));
                    for (float s = -r; s <= r; s += 0.4f)
                        Dot(p, mid + side * s, Solid(Shade(claw ? Bone : Color.Lerp(Steel, C(108, 70, 78), k), dim * (0.86f + 0.36f * s / Mathf.Max(0.5f, r)))));
                }
            }
        }

        // =====================================================================
        // L'oeil
        // =====================================================================

        private static void Eye(Color[,] p)
        {
            for (int x = -16; x <= 16; x++)
            for (int y = -16; y <= 16; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y), turn = Mathf.Atan2(y, x);
                if (r > 14.6f) continue;
                Color c = Ink;
                if (r < 13f)
                {
                    float ray = Mathf.PerlinNoise(turn * 5f + 20f, r * 0.1f) - 0.5f;
                    c = Color.Lerp(C(255, 196, 84), C(196, 20, 22), Mathf.InverseLerp(3f, 8.5f, r + ray * 4f));
                    c = Color.Lerp(c, C(70, 6, 16), Mathf.InverseLerp(9f, 13f, r));
                    if (y > 6) c = Darker(c, 0.6f);
                }

                Dot(p, EyeAt + N(x, y), Solid(c));
            }

            Still(p, "Oeil");
            for (float y = -9.5f; y <= 9.5f; y += 0.5f)
            {
                float half = 2.8f * (1f - y * y / 92f);
                for (float x = -half; x <= half; x += 0.5f) Dot(p, EyeAt + N(x, y), C(8, 4, 10));
            }

            Disc(p, EyeAt.x - 5f, EyeAt.y + 5f, 1.8f, Color.white);
            EyeMoves(p, EyeAt, 14f, 14f, Shade(Steel, 0.6f));

            // L'arcade, en visière au-dessus de l'oeil.
            List<Vector2> brow = AquiSmooth(new[] { N(332, 192), N(346, 199), N(366, 194), N(382, 180), N(368, 184), N(350, 188), N(332, 192) });
            for (int x = 328; x < 386; x++)
            for (int y = 176; y < 204; y++)
            {
                if (!AquiInside(brow, x, y)) continue;
                float edge = AquiNearest(brow, N(x, y), out _);
                Color c = Shade(Color.Lerp(Back, Steel, 0.6f), 0.9f + 0.5f * Mathf.InverseLerp(184f, 198f, y) + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.4f);
                p[x, y] = Solid(edge < 1f ? Color.Lerp(c, Ink, 0.7f) : c);
            }

            Still(p, "Arcade");
        }
    }
}
