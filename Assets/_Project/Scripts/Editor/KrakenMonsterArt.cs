using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Kraken des fjords de Norvège, en pièces animées : un calmar colossal rouge sang, couvert de cicatrices rondes et de
    /// bernacles, un vieux harpon planté dans le dos. Ses huit bras et ses deux tentacules à griffes s'ouvrent autour d'un
    /// grand bec noir. De profil, tête à droite.
    /// </summary>
    public static class KrakenMonsterArt
    {
        public const int Width = 470;
        public const int Height = 290;

        private static readonly Color Flesh = C(116, 26, 32);
        private static readonly Color Deep = C(48, 10, 20);
        private static readonly Color Hot = C(166, 48, 42);
        private static readonly Color Pale = C(204, 142, 126);
        private static readonly Color Ink = C(14, 5, 10);
        private static readonly Color Bone = C(226, 214, 186);
        private static readonly Color Wood = C(94, 70, 54);

        // De la tête à la pointe : position et demi-épaisseur.
        private static readonly Vector3[] Spine =
        {
            new Vector3(290, 144, 27), new Vector3(268, 147, 34), new Vector3(246, 152, 34), new Vector3(226, 158, 38), new Vector3(192, 168, 47),
            new Vector3(148, 181, 44), new Vector3(102, 195, 32), new Vector3(62, 208, 17), new Vector3(24, 220, 2),
        };

        private static readonly Vector2[] FarFin = { N(142, 208), N(128, 236), N(104, 262), N(80, 276), N(74, 266), N(60, 268), N(58, 254), N(42, 250), N(44, 238), N(26, 226), N(60, 206), N(104, 190) };
        private static readonly Vector2[] NearFin = { N(138, 176), N(124, 150), N(98, 124), N(70, 110), N(66, 122), N(50, 118), N(50, 134), N(32, 138), N(38, 154), N(16, 168), N(22, 190), N(20, 216), N(58, 210), N(100, 196) };

        private static readonly Vector2 EyeAt = N(262, 153);

        private static Vector3[] _path;

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            _path ??= SpinePath(Spine);
            var p = new Color[Width, Height];
            Fin(p, FarFin, N(112, 206), N(76, 272), 0.62f);
            Swing(p, "Nageoire du fond", N(108, 204), 11f, 72f, 0.8f, 1.2f, 0.4f);

            // Les bras du fond, sombres.
            Arm(p, "Bras 1", 1, N(280, 160), 92f, 150f, -270f, 0.4f, 10f, 0.58f);
            Arm(p, "Bras 2", 2, N(288, 156), 40f, 168f, 230f, 2.4f, 10f, 0.62f);
            Arm(p, "Bras 3", 3, N(290, 132), -34f, 172f, -230f, 4.1f, 10f, 0.62f);
            Arm(p, "Bras 4", 4, N(280, 124), -88f, 146f, 270f, 1.2f, 10f, 0.58f);
            // Les deux longues tentacules de chasse, lancées vers l'avant.
            Hunter(p, "Tentacule 1", 5, N(284, 164), 22f, 178f, 1.1f, 0.9f);
            Hunter(p, "Tentacule 2", 6, N(284, 122), -20f, 168f, 3.6f, 1f);
            Mouth(p);

            Arm(p, "Bras 5", 7, N(270, 162), 118f, 150f, -330f, 5.2f, 12.5f, 1f);
            Arm(p, "Bras 6", 8, N(280, 160), 64f, 176f, -250f, 2.9f, 13f, 1.04f);
            Arm(p, "Bras 7", 9, N(268, 122), -118f, 146f, 330f, 0.2f, 12.5f, 0.94f);
            Arm(p, "Bras 8", 10, N(280, 126), -58f, 182f, 270f, 0.9f, 13.5f, 1f);

            Mantle(p);
            Harpoon(p);
            Eye(p);
            Fin(p, NearFin, N(112, 178), N(52, 122), 0.98f);
            Swing(p, "Nageoire", N(108, 186), 12f, 78f, 0.8f, 1.2f, 2f);
            Body(p, 268f, 6f, 0f, 1.5f, 7f, Ink, 0.6f);
            PixelArt.SelectiveOutline(p, Ink, 0.6f);
            return p;
        }

        // =====================================================================
        // Les bras
        // =====================================================================

        private struct Path
        {
            public Vector2[] At;
            public Vector2[] Way;
            public int Index;
            public float Thick, Curl, Tone;
            public float Radius(float t) => Mathf.Lerp(Thick, 1.6f, Mathf.Pow(t, 0.85f));
        }

        private const float Step = 0.35f;

        private static Path Trace(int index, Vector2 start, float heading, float length, float curl, float phase, float thick, float tone, float wave = 22f)
        {
            int count = Mathf.CeilToInt(length / Step);
            var path = new Path { At = new Vector2[count + 1], Way = new Vector2[count + 1], Index = index, Thick = thick, Curl = curl, Tone = tone };
            Vector2 q = start;
            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count;
                float a = (heading + wave * Mathf.Sin(t * 5f + phase) - wave * Mathf.Sin(phase) + curl * Mathf.Pow(t, 2.4f)) * Mathf.Deg2Rad;
                path.Way[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                path.At[i] = q;
                q += path.Way[i] * Step;
            }

            return path;
        }

        private static void Arm(Color[,] p, string name, int index, Vector2 start, float heading, float length, float curl, float phase, float thick, float tone)
        {
            Path path = Trace(index, start, heading, length, curl, phase, thick, tone);
            Limb(p, path);
            Swing(p, name, start, 11f, length * 0.62f, 1.1f, 2.1f, index * 1.7f, index % 3 == 0 ? 2f : 1f);
        }

        /// <summary>Un bras : le liseré, la chair ronde et mouillée, puis les ventouses (et des griffes au milieu).</summary>
        private static void Limb(Color[,] p, Path path)
        {
            int count = path.At.Length - 1;
            float inner = path.Curl >= 0f ? 1f : -1f;
            float next = 16f;
            Color flesh = Shade(Flesh, path.Tone), under = Shade(Pale, path.Tone * 0.82f);
            for (int i = 0; i <= count; i += 2) Disc(p, path.At[i].x, path.At[i].y, path.Radius(i / (float)count) + 1f, Ink);
            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count, r = path.Radius(t), along = i * Step;
                var n = new Vector2(-path.Way[i].y, path.Way[i].x);
                for (float s = -r; s <= r; s += 0.35f)
                {
                    float u = s / r, inside = u * inner, lit = u * n.y * 0.85f - u * n.x * 0.3f;
                    int x = Mathf.RoundToInt(path.At[i].x + n.x * s), y = Mathf.RoundToInt(path.At[i].y + n.y * s);
                    float grain = Mathf.PerlinNoise(x * 0.31f + path.Index * 9f, y * 0.31f) - 0.5f, cloud = Mathf.PerlinNoise(along * 0.09f + path.Index * 7f, u * 1.3f) - 0.5f;
                    Color c = Color.Lerp(flesh, Shade(Deep, path.Tone), Mathf.Clamp01(0.3f - inside * 0.5f + cloud * 1.3f));
                    // Le dessous, plus pâle, porte les ventouses.
                    if (inside > 0.12f) c = Color.Lerp(c, under, Mathf.InverseLerp(0.12f, 0.5f, inside) * 0.7f);
                    // Plis en travers, reflets mouillés et grains de peau.
                    float ring = Mathf.Repeat(along / 5.2f + inside * 0.35f, 1f);
                    float light = 0.94f + 0.42f * lit + grain * 0.34f - (ring < 0.18f ? 0.16f : ring < 0.36f ? -0.08f : 0f);
                    if (lit > 0.42f && lit < 0.68f && Mathf.PerlinNoise(along * 0.16f, path.Index * 3f) > 0.45f) light += 0.34f;
                    if (Mathf.Abs(u) > 0.86f && lit < 0f) light -= 0.22f;
                    float dot = Hash(x, y, 700 + path.Index);
                    if (dot > 0.95f) c = Color.Lerp(c, Hot, 0.5f); else if (dot < 0.06f) c = Color.Lerp(c, Deep, 0.5f);
                    PixelArt.Set(p, x, y, Solid(Shade(c, light)));
                }

            }

            for (int i = 0; i <= count; i++)
            {
                float t = i / (float)count, r = path.Radius(t), along = i * Step;
                var n = new Vector2(-path.Way[i].y, path.Way[i].x);
                if (along < next || r < 2.2f) continue;
                next += Mathf.Max(3.2f, r * 0.95f);
                Sucker(p, path.At[i] + n * (inner * r * 0.6f) - path.Way[i] * (r * 0.4f), Mathf.Max(1.2f, r * 0.36f), path.Tone);
                if (t > 0.25f && t < 0.72f && r > 4.5f && (int)(along / 9f) % 2 == 0)
                    Claw(p, path.At[i] + n * (inner * r * 0.35f), n * inner, path.Way[i], r * 0.8f, path.Tone);
            }
        }

        private static void Sucker(Color[,] p, Vector2 at, float r, float tone)
        {
            Disc(p, at.x, at.y, r + 0.8f, Shade(Deep, tone));
            Disc(p, at.x, at.y, r, Solid(Shade(Bone, tone * 0.92f)));
            if (r > 1.5f) Disc(p, at.x + 0.2f, at.y - 0.3f, r * 0.55f, Solid(Shade(C(96, 30, 38), tone)));
        }

        private static void Claw(Color[,] p, Vector2 at, Vector2 outward, Vector2 way, float length, float tone)
        {
            for (float k = 0f; k <= 1f; k += 0.06f)
            {
                Vector2 q = at + outward * (length * Mathf.Sin(k * 1.5f)) + way * (length * 0.7f * k * k);
                float w = Mathf.Lerp(1.3f, 0.2f, k);
                for (float s = -w; s <= w; s += 0.5f) Dot(p, q + way * s, Solid(Shade(Color.Lerp(C(120, 92, 70), Bone, k), tone)));
            }
        }

        private static float Club(float t) => Curve(t, 0f, 3.4f, 0.3f, 9.4f, 0.6f, 8.6f, 1f, 1f);

        /// <summary>Une tentacule de chasse : long fouet fin, massue large hérissée de griffes.</summary>
        private static void Hunter(Color[,] p, string name, int index, Vector2 start, float heading, float length, float phase, float tone)
        {
            Path path = Trace(index, start, heading, length * 0.8f, 0f, phase, 5f, tone, 26f);
            int end = path.At.Length - 1;
            for (int i = 0; i <= end; i++)
            {
                var n = new Vector2(-path.Way[i].y, path.Way[i].x);
                float r = Mathf.Lerp(5f, 3.4f, i / (float)end);
                for (float s = -r - 1f; s <= r + 1f; s += 0.35f)
                {
                    float u = s / r, lit = u * n.y * 0.85f - u * n.x * 0.3f, ring = Mathf.Repeat(i * Step / 4f, 1f);
                    Color c = Color.Lerp(Flesh, Pale, u < -0.2f ? 0.43f : 0.18f);
                    Dot(p, path.At[i] + n * s, Mathf.Abs(u) > 1f ? Ink : Solid(Shade(c, tone * (0.95f + 0.5f * lit - (ring < 0.25f ? 0.16f : 0f)))));
                }
            }

            Vector2 root = path.At[end], way = path.Way[end], side = new Vector2(-way.y, way.x);
            const float club = 44f;
            for (int pass = 0; pass < 2; pass++)
            for (float k = 0f; k <= club; k += 0.35f)
            {
                float t = k / club, r = Club(t);
                Vector2 mid = root + way * k + side * (5f * t * t);
                for (float s = -r - 1.2f; s <= r + 1.2f; s += 0.35f)
                {
                    float u = s / r;
                    if (pass == 0) Dot(p, mid + side * s, Ink);
                    if (pass == 0 || Mathf.Abs(u) > 1f) continue;
                    Color c = Color.Lerp(Flesh, Pale, Mathf.InverseLerp(0.75f, 0.2f, Mathf.Abs(u)) * 0.6f);
                    Dot(p, mid + side * s, Solid(Shade(c, tone * (0.92f + 0.34f * u * side.y + 0.3f * (Mathf.PerlinNoise(k * 0.4f, s * 0.4f + 9f) - 0.5f)))));
                }
            }

            for (int i = 0; i < 9; i++)
            {
                float t = 0.12f + i * 0.095f, r = Club(t);
                Vector2 mid = root + way * (t * club) + side * (5f * t * t);
                Sucker(p, mid, Mathf.Max(1.1f, r * 0.26f), tone);
                Claw(p, mid + side * (r * 0.6f), side, way, r * 1.15f, tone);
                Claw(p, mid - side * (r * 0.6f), -side, way, r * 1.15f, tone);
            }

            Swing(p, name, start, 8f, length * 0.7f, 1f, 1.8f, 4f + index * 0.5f);   // presque ensemble : leurs massues ne se croisent pas
        }

        // =====================================================================
        // La gueule
        // =====================================================================

        /// <summary>Le bec noir, seul, planté dans le creux sombre d'où partent les bras.</summary>
        private static void Mouth(Color[,] p)
        {
            for (int x = -16; x <= 16; x++)
            for (int y = -26; y <= 26; y++)
            {
                float r = Mathf.Sqrt(x * x / 256f + y * y / 676f);
                if (r <= 1f) PixelArt.Set(p, (int)BeakHinge.x + x, (int)BeakHinge.y + y, Solid(Color.Lerp(Ink, Deep, r * r)));
            }

            Still(p, "Creux de la gueule");
            Beak(p, -1f);
            BeastCutter.Active?.Cut(p, new BeastPart { Name = "Bec du bas", Move = BeastMove.Jaw, Pivot = BeakHinge, Amount = -30f, Rest = BeakGape, Flex = 1f });
            Beak(p, 1f);
            BeastCutter.Active?.Cut(p, new BeastPart { Name = "Bec du haut", Move = BeastMove.Jaw, Pivot = BeakHinge, Amount = 22f, Rest = -BeakGape, Flex = 1f });
        }

        private static readonly Vector2 BeakHinge = N(290, 143);

        /// <summary>Le bec est dessiné entrouvert de cet angle de chaque côté.</summary>
        private const float BeakGape = 13f;

        /// <summary>Une moitié du bec de perroquet (1 en haut, -1 en bas), noire aux reflets de corne.</summary>
        private static void Beak(Color[,] p, float way)
        {
            bool upper = way > 0f;
            float cos = Mathf.Cos(way * BeakGape * Mathf.Deg2Rad), sin = Mathf.Sin(way * BeakGape * Mathf.Deg2Rad);
            for (float k = 0f; k <= 1f; k += 0.005f)
            {
                float outer = upper ? 20f * Mathf.Sqrt(1f - Mathf.Pow(k, 2.6f)) - 11f * k * k : 14f * Mathf.Sqrt(1f - k * k);
                float inner = upper ? 1f - 11f * k * k - Mathf.Max(0f, k - 0.8f) * 24f : 0f;
                for (float h = inner; h <= outer; h += 0.4f)
                {
                    float v = Mathf.InverseLerp(inner, outer, h);
                    Color c = v < 0.14f ? C(168, 142, 112) : v < 0.5f ? C(58, 48, 54) : C(38, 30, 37);
                    if (upper && v > 0.55f && v < 0.8f) c = v > 0.62f && v < 0.72f && k > 0.2f && k < 0.6f ? C(196, 196, 204) : C(128, 116, 122);
                    float bx = 1f + k * 44f, by = way * (h + 0.6f);
                    Dot(p, BeakHinge + N(bx * cos - by * sin, bx * sin + by * cos), c);
                }
            }
        }

        // =====================================================================
        // Le corps
        // =====================================================================

        private static void Mantle(Color[,] p)
        {
            for (int x = 10; x < 325; x++)
            for (int y = 100; y < 235; y++)
            {
                if (!OnSpine(_path, x, y, out float s, out float u, out float near)) continue;
                // Le devant de la tête s'ouvre en lambeaux sur les bras.
                if (x > 292f + 5f * Mathf.Sin(y * 0.42f) - Mathf.Abs(y - 144f) * 0.22f) continue;
                float cloud = Mathf.PerlinNoise(x * 0.045f + 4f, y * 0.05f + 30f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.3f + 60f, y * 0.3f) - 0.5f;
                float h = u + cloud * 0.9f + grain * 0.25f;
                Color c = h > 0f ? Color.Lerp(Flesh, Deep, Mathf.InverseLerp(-0.1f, 0.7f, h) * 0.98f) : Color.Lerp(Flesh, Hot, Mathf.InverseLerp(0f, -0.8f, h) * 0.6f);
                if (u < -0.6f) c = Color.Lerp(c, Pale, Mathf.InverseLerp(-0.6f, -1f, u) * 0.4f);

                // Grandes marbrures, veines et rides dans le sens du manteau.
                float spot = Mathf.PerlinNoise(x * 0.11f + 20f, y * 0.13f + 70f);
                if (spot > 0.6f) c = Color.Lerp(c, Ink, Mathf.InverseLerp(0.6f, 0.8f, spot) * 0.6f);
                float crease = Mathf.PerlinNoise(s * 6f + 9f, u * 6f + 3f);
                if (Mathf.Abs(crease - 0.5f) < 0.03f && near < -3f) c = Color.Lerp(c, Ink, 0.4f);
                else if (Mathf.Abs(crease - 0.56f) < 0.025f && near < -3f) c = Shade(c, 1.16f);
                float dot = Hash(x, y, 711);
                if (dot > 0.95f) c = Color.Lerp(c, Hot, 0.55f); else if (dot < 0.08f) c = Color.Lerp(c, Ink, 0.4f);

                float light = 0.76f + 0.5f * Mathf.Sin((u + 0.3f) * 1.35f) + grain * 0.2f;
                if (near > -3.5f && u <= 0.2f) light -= 0.22f;
                if (u > 0.5f && u < 0.72f && Mathf.PerlinNoise(s * 16f, 2f) > 0.42f) light += 0.4f;
                if (near > -1.6f && u > 0.3f) c = Color.Lerp(c, C(110, 120, 150), 0.35f);

                // Le bord du manteau déborde sur la tête comme un col.
                float neck = x - (238f + 7f * Mathf.Sin((y - 112f) * 0.05f) + 2f * Mathf.Sin(y * 0.5f));
                if (neck > 0f && neck < 7f) light -= Mathf.Lerp(0.5f, 0.05f, neck / 7f);
                else if (neck <= 0f && neck > -4f) light += 0.2f;
                PixelArt.Set(p, x, y, Solid(Shade(c, Mathf.Max(0.16f, light))));
            }

            // Cicatrices rondes des ventouses d'un rival, longues balafres et bernacles.
            foreach (Vector3 m in new[] { M(206, 176, 7), M(190, 160, 5), M(168, 178, 6), M(214, 150, 5), M(152, 196, 4), M(140, 174, 5), M(184, 192, 4), M(122, 192, 4), M(262, 130, 4) }) Ring(p, m);
            for (int i = 0; i < 3; i++)
            for (float k = 0f; k < 1f; k += 0.01f)
            {
                Vector2 at = N(158 + i * 8 + k * 22f, 162 - i * 3 - k * 14f + 3f * Mathf.Sin(k * 3f));
                Dot(p, at, C(206, 128, 112));
                Dot(p, at - Vector2.up, C(60, 12, 20));
            }

            foreach (Vector3 b in new[] { M(170, 218, 4), M(179, 214, 3), M(162, 214, 3), M(176, 206, 2), M(120, 219, 3), M(127, 214, 2), M(232, 190, 3), M(226, 186, 2) }) Barnacle(p, b);
            Still(p, "Corps");
        }

        private static Vector3 M(float x, float y, float r) => new Vector3(x, y, r);

        private static void Ring(Color[,] p, Vector3 m)
        {
            for (float x = -m.z - 1f; x <= m.z + 1f; x++)
            for (float y = -m.z - 1f; y <= m.z + 1f; y++)
            {
                float d = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x);
                int px = (int)(m.x + x), py = (int)(m.y + y);
                if (p[px, py].a < 0.5f) continue;
                if (Mathf.Abs(d - m.z) < 0.7f && Mathf.Sin(a * 9f + m.x) > -0.75f) p[px, py] = Color.Lerp(p[px, py], Pale, 0.75f);
                else if (d < m.z - 0.6f) p[px, py] = Solid(Shade(p[px, py], 0.78f));
            }
        }

        private static void Barnacle(Color[,] p, Vector3 b)
        {
            Disc(p, b.x, b.y, b.z + 0.9f, Ink);
            for (float x = -b.z; x <= b.z; x++)
            for (float y = -b.z; y <= b.z; y++)
            {
                float d = Mathf.Sqrt(x * x + y * y) / b.z;
                if (d > 1.05f) continue;
                Color c = d < 0.36f ? C(34, 26, 28) : Shade(C(168, 160, 142), 0.8f + 0.22f * y / b.z + (Mathf.Sin(Mathf.Atan2(y, x) * 5f) > 0.5f ? -0.2f : 0.1f));
                Dot(p, N(b.x + x, b.y + y), Solid(c));
            }
        }

        /// <summary>Un harpon de baleinier rouillé, planté depuis longtemps, et son bout de corde.</summary>
        private static void Harpoon(Color[,] p)
        {
            Vector2 a = N(203, 200), b = N(176, 252), d = (b - a).normalized, n = new Vector2(-d.y, d.x);
            float length = Vector2.Distance(a, b);
            for (float k = 0f; k <= length; k += 0.4f)
            for (float s = -2.2f; s <= 2.2f; s += 0.4f)
            {
                bool iron = k < 26f;
                if (iron && Mathf.Abs(s) > 1.5f) continue;
                if (k > length - 4f && Hash((int)(s * 3f + 9f), 3, 5) > (length - k) / 4f) continue;   // manche cassé net
                Color c = iron ? Color.Lerp(C(96, 92, 92), C(142, 72, 38), Mathf.PerlinNoise(k * 0.35f, s + 5f)) : Shade(Wood, 0.9f + 0.3f * Mathf.PerlinNoise(k * 0.2f, s * 2f + 9f));
                Dot(p, a + d * k + n * s, Solid(Shade(c, 1f - s * 0.18f)));
            }

            for (float s = -3.6f; s <= 3.6f; s += 0.4f)
            for (float k = 24f; k < 28f; k += 0.4f) Dot(p, a + d * k + n * s, C(112, 84, 60));
            // La chair gonflée autour du fer.
            for (float q = 0f; q < 6.3f; q += 0.1f) Dot(p, a + new Vector2(Mathf.Cos(q) * 5f, Mathf.Sin(q) * 2.6f), Mathf.Sin(q) > 0f ? C(188, 92, 82) : C(44, 8, 16));
            Still(p, "Harpon");

            Vector2 from = a + d * 26f;
            for (float k = 0f; k <= 1f; k += 0.006f)
            {
                Vector2 at = from + new Vector2(-k * 46f, -10f * Mathf.Sin(k * 5f) + 6f * k);
                Color c = Mathf.Repeat(k * 22f, 1f) < 0.5f ? C(176, 152, 104) : C(116, 92, 58);
                Dot(p, at, c);
                Dot(p, at + Vector2.up, Solid(Shade(c, 1.15f)));
                Dot(p, at - Vector2.up, Ink);
            }

            Swing(p, "Corde", from, 12f, 46f, 0.9f, 2f, 1f, 2f);
        }

        /// <summary>L'oeil énorme, doré, à la pupille ondulée des céphalopodes, sous une arcade lourde.</summary>
        private static void Eye(Color[,] p)
        {
            const int reach = 22;
            for (int x = -reach; x <= reach; x++)
            for (int y = -reach; y <= reach; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x), lit = (y - x * 0.4f) / Mathf.Max(1f, r);
                float rim = 20.5f + 1.2f * Mathf.Sin(a * 7f);
                if (r > rim) continue;
                Color c;
                if (r > 15f)
                {
                    float ring = Mathf.Sin(r * 2.1f + Mathf.Sin(a * 5f) * 0.6f);
                    c = r > rim - 1.1f ? Ink : Shade(Color.Lerp(Flesh, Deep, 0.35f), 0.95f + 0.3f * lit + ring * 0.18f);
                }
                else if (r > 13.6f) c = Ink;
                else
                {
                    c = Color.Lerp(C(255, 226, 112), C(196, 84, 20), Mathf.InverseLerp(3f, 13.6f, r));
                    float ray = Mathf.PerlinNoise(a * 7f + 25f, r * 0.16f);
                    if (ray > 0.56f) c = Darker(c, 0.7f); else if (ray < 0.36f) c = Shade(c, 1.2f);
                    if (r > 11.6f) c = Darker(c, 0.62f);
                }

                p[(int)EyeAt.x + x, (int)EyeAt.y + y] = Solid(c);
            }

            Still(p, "Oeil");
            for (int x = -9; x <= 9; x++)
            {
                float mid = 1.5f - 3.2f * Mathf.Abs(Mathf.Sin(x * 0.36f)) + (Mathf.Abs(x) > 7 ? 1.4f : 0f);
                for (float y = mid - 2.6f; y <= mid + 2.2f; y += 0.5f) Dot(p, EyeAt + N(x, y), C(10, 6, 10));
            }

            Disc(p, EyeAt.x - 5f, EyeAt.y + 6f, 2.1f, Color.white);
            Dot(p, EyeAt + N(5, -6), C(255, 240, 190));
            EyeMoves(p, EyeAt, 14.4f, 14.4f, Shade(Flesh, 0.8f));

            // L'arcade, qui donne un air mauvais.
            for (float k = -1f; k <= 1f; k += 0.01f)
            {
                Vector2 at = EyeAt + N(k * 21f, 14.5f - 7f * k - 5f * k * k);
                float w = 5.2f * Mathf.Sqrt(1f - k * k) + 0.6f;
                for (float s = -w; s <= w; s += 0.4f)
                {
                    Color c = Shade(Color.Lerp(Flesh, Deep, 0.55f), 0.8f + 0.55f * s / w + 0.5f * (Mathf.PerlinNoise(at.x * 0.3f, (at.y + s) * 0.3f) - 0.5f));
                    Dot(p, at + Vector2.up * s, s < -w + 1.2f ? Ink : Solid(c));
                }
            }

            Still(p, "Arcade");
        }

        private static void Fin(Color[,] p, Vector2[] outline, Vector2 root, Vector2 tip, float dim)
        {
            var closed = new Vector2[outline.Length + 1];
            outline.CopyTo(closed, 0);
            closed[outline.Length] = outline[0];
            List<Vector2> shape = AquiSmooth(closed);
            float length = Vector2.Distance(root, tip);
            Vector2 way = (tip - root) / length, side = new Vector2(-way.y, way.x);
            for (int x = 8; x < 150; x++)
            for (int y = 100; y < 284; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                var q = new Vector2(x, y);
                float edge = AquiNearest(shape, q, out _), t = Vector2.Dot(q - root, way) / length, n = Vector2.Dot(q - root, side);
                float grain = Mathf.PerlinNoise(x * 0.3f, y * 0.3f + 15f) - 0.5f, cloud = Mathf.PerlinNoise(x * 0.07f + 8f, y * 0.07f) - 0.5f;
                Color c = Color.Lerp(Flesh, Hot, Mathf.Clamp01(t * 0.6f + cloud));
                c = Color.Lerp(c, Deep, Mathf.Clamp01(0.35f - cloud * 1.6f));
                // Muscles en éventail.
                float ray = Mathf.Repeat(Mathf.Atan2(n, Mathf.Max(8f, t * length + 34f)) * 22f + grain * 0.3f, 1f);
                float light = dim * (0.92f + grain * 0.3f - (ray < 0.2f ? 0.3f : ray < 0.45f ? -0.16f : 0f));
                if (edge < 2.4f) light += 0.2f;
                if (Hash(x, y, 713) < 0.07f) c = Color.Lerp(c, Ink, 0.4f);
                c = Shade(c, light);
                if (edge < 0.9f) c = Color.Lerp(c, Ink, 0.7f);
                // L'attache se fond dans le corps.
                if (p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.InverseLerp(-0.1f, 0.32f, t));
                p[x, y] = Solid(c);
            }
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }
    }
}
