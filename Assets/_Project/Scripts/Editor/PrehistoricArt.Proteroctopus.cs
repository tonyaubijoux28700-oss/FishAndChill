using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Proteroctopus, pieuvre du Jurassique trouvée en Ardèche : un corps en sac orangé avec deux nageoires, un grand oeil
    /// vert et huit longs bras fins qui s'enroulent au bout.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string ProteroctopusId = "proteroctopus-ribeti";
        private const int ProtoWidth = 330;
        private const int ProtoHeight = 236;

        private static readonly Color ProtoFlesh = C(212, 104, 72);
        private static readonly Color ProtoDark = C(124, 42, 42);
        private static readonly Color ProtoPale = C(226, 178, 152);
        private static readonly Color ProtoInk = C(48, 18, 24);

        // Du front à l'arrière du sac : position et demi-épaisseur.
        private static readonly Vector3[] ProtoSpine =
        {
            new Vector3(192, 128, 21), new Vector3(174, 128, 28), new Vector3(148, 119, 28.5f), new Vector3(116, 103, 35), new Vector3(82, 89, 33),
            new Vector3(58, 84, 24), new Vector3(47, 87, 16),
        };

        private static readonly Vector2[] ProtoRearFin = { N(62, 98), N(57, 122), N(57, 140), N(47, 152), N(33, 153), N(22, 143), N(21, 128), N(29, 112), N(36, 96), N(44, 80) };
        private static readonly Vector2[] ProtoSideFin = { N(126, 95), N(112, 98), N(96, 91), N(80, 80), N(68, 68), N(62, 56), N(74, 58), N(92, 66), N(110, 78) };

        private static Vector3[] _protoPath;
        internal static Vector3[] ProtoPath => _protoPath ??= SpinePath(ProtoSpine);

        private static Color[,] Proteroctopus()
        {
            var p = new Color[ProtoWidth, ProtoHeight];
            Color far = Darker(ProtoFlesh, 0.7f);
            SuckerArm(p, 1, N(205, 134), -26f, 122f, 170f, 0.6f, 5.4f, far, ProtoInk, false);
            SuckerArm(p, 2, N(200, 120), -66f, 92f, 250f, 2.2f, 5.4f, far, ProtoInk, false);
            SuckerArm(p, 3, N(186, 112), -104f, 98f, 130f, 4f, 5.2f, far, ProtoInk, false);

            ProtoFin(p, ProtoRearFin, N(50, 88), N(34, 152), 0.9f);
            Swing(p, "Nageoire arrière", N(50, 92), 16f, 62f, 0.8f, 1.4f, 0.6f);
            ProtoFunnel(p);
            ProtoBody(p);
            ProtoEye(p);

            ProtoFin(p, ProtoSideFin, N(120, 96), N(64, 58), 0.98f);
            Swing(p, "Nageoire", N(120, 94), 13f, 64f, 0.8f, 1.4f, 2.4f);

            SuckerArm(p, 4, N(180, 108), -132f, 108f, -80f, 3.4f, 5.6f, Shade(ProtoFlesh, 0.95f), ProtoInk, true, true);
            SuckerArm(p, 5, N(188, 110), -108f, 112f, -190f, 0.8f, 6f, ProtoFlesh, ProtoInk, true, true);
            SuckerArm(p, 6, N(203, 139), -2f, 132f, 190f, 4.6f, 5.8f, Shade(ProtoFlesh, 1.04f), ProtoInk, true, true);
            SuckerArm(p, 7, N(197, 115), -78f, 112f, 210f, 5.4f, 6.2f, Shade(ProtoFlesh, 1.02f), ProtoInk, true, true);
            SuckerArm(p, 8, N(205, 126), -44f, 132f, -210f, 1.6f, 6.2f, Shade(ProtoFlesh, 1.06f), ProtoInk, true, true);

            Body(p, 186f, 4f, 0f, 1.4f, 9f, C(30, 14, 20), 0.58f);
            PixelArt.SelectiveOutline(p, C(30, 14, 20), 0.58f);
            return p;
        }

        // =====================================================================
        // Balayage d'une échine (partagé)
        // =====================================================================

        /// <summary>Une échine (position, demi-épaisseur) lissée en petits pas.</summary>
        internal static Vector3[] SpinePath(Vector3[] spine)
        {
            var path = new List<Vector3>();
            for (int i = 0; i < spine.Length - 1; i++)
            {
                Vector3 a = spine[Mathf.Max(0, i - 1)], b = spine[i], c = spine[i + 1], d = spine[Mathf.Min(spine.Length - 1, i + 2)];
                for (float k = 0f; k < 1f; k += 0.05f)
                    path.Add(0.5f * (2f * b + (c - a) * k + (2f * a - 5f * b + 4f * c - d) * (k * k) + (3f * b - a - 3f * c + d) * (k * k * k)));
            }

            return path.ToArray();
        }

        /// <summary>Le point de l'échine le plus proche, en comptant l'épaisseur : <paramref name="u"/> va du ventre (-1) au dos (1),
        /// <paramref name="along"/> de l'avant (0) à l'arrière (1), <paramref name="near"/> est négatif dans le corps.</summary>
        internal static bool OnSpine(Vector3[] path, float x, float y, out float along, out float u, out float near)
        {
            int best = 0;
            near = float.MaxValue;
            for (int i = 0; i < path.Length; i++)
            {
                Vector3 s = path[i];
                float dx = x - s.x, dy = y - s.y, d = Mathf.Sqrt(dx * dx + dy * dy) - s.z;
                if (d >= near) continue;
                near = d;
                best = i;
            }

            along = best / (float)(path.Length - 1);
            Vector3 at = path[best], next = path[Mathf.Min(path.Length - 1, best + 1)], prev = path[Mathf.Max(0, best - 1)];
            var way = new Vector2(prev.x - next.x, prev.y - next.y).normalized;
            u = ((x - at.x) * -way.y + (y - at.y) * way.x) / at.z;
            return near <= 0f;
        }

        // =====================================================================
        // Le corps
        // =====================================================================

        private static void ProtoBody(Color[,] p)
        {
            for (int x = 0; x < 230; x++)
            for (int y = 36; y < 180; y++)
            {
                if (!OnSpine(ProtoPath, x, y, out float s, out float u, out float near)) continue;
                float cloud = Mathf.PerlinNoise(x * 0.05f + 4f, y * 0.06f + 30f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.3f + 60f, y * 0.3f) - 0.5f;

                // Dos orangé, ventre rose pâle et grisé.
                float h = -u + cloud * 0.6f + grain * 0.2f;
                Color c = h < 0.2f ? ProtoFlesh : Color.Lerp(ProtoFlesh, ProtoPale, Mathf.InverseLerp(0.2f, 0.85f, h) * 0.75f);
                if (h < -0.2f) c = Color.Lerp(c, C(228, 124, 78), Mathf.InverseLerp(-0.2f, -0.8f, h) * 0.6f);

                // Rides en long, qui suivent le sac.
                float crease = Mathf.PerlinNoise(s * 5f + 9f, u * 7f + 3f);
                if (Mathf.Abs(crease - 0.5f) < 0.035f && near < -4f) c = Color.Lerp(c, ProtoDark, 0.34f);
                else if (Mathf.Abs(crease - 0.57f) < 0.03f && near < -4f) c = Shade(c, 1.08f);

                // Des points de couleur serrés, et de plus grandes taches sur le dos.
                float spot = Mathf.PerlinNoise(x * 0.15f + 20f, y * 0.15f + 70f);
                if (u > -0.1f && spot > 0.64f) c = Color.Lerp(c, ProtoDark, Mathf.InverseLerp(0.64f, 0.8f, spot) * 0.62f);
                float dot = Hash(x, y, 611);
                if (dot > 0.94f) c = Color.Lerp(c, ProtoPale, 0.4f); else if (dot < 0.1f) c = Color.Lerp(c, ProtoDark, 0.42f);

                // La lumière tourne autour du sac ; un reflet mouillé en haut.
                float light = 0.8f + 0.34f * Mathf.Sin((u + 0.25f) * 1.35f) + grain * 0.14f;
                if (near > -3f) light -= u > 0.2f ? 0.02f : 0.16f;
                if (u > 0.52f && u < 0.7f && Mathf.PerlinNoise(s * 14f, 2f) > 0.42f) light += 0.12f;

                // Le pli du cou sépare la tête du manteau.
                float neck = x - Curve(y, 80f, 158f, 106f, 152f, 126f, 146f, 152f, 138f);
                if (Mathf.Abs(neck) < 1f) light -= 0.24f; else if (neck > 0f && neck < 3f) light -= 0.1f; else if (neck < 0f && neck > -3f) light += 0.08f;
                c = Shade(c, light);
                c.a = 1f;
                p[x, y] = c;
            }

            Still(p, "Corps");
        }

        /// <summary>Une nageoire souple, striée de l'attache vers le bord.</summary>
        private static void ProtoFin(Color[,] p, Vector2[] outline, Vector2 root, Vector2 tip, float dim)
        {
            var closed = new Vector2[outline.Length + 1];
            outline.CopyTo(closed, 0);
            closed[outline.Length] = outline[0];
            List<Vector2> shape = AquiSmooth(closed);
            float length = Vector2.Distance(root, tip);
            Vector2 way = (tip - root) / length, side = new Vector2(-way.y, way.x);
            for (int x = 10; x < 140; x++)
            for (int y = 46; y < 170; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                var q = new Vector2(x, y);
                float edge = AquiNearest(shape, q, out _), t = Vector2.Dot(q - root, way) / length, n = Vector2.Dot(q - root, side);
                float grain = Mathf.PerlinNoise(x * 0.3f, y * 0.3f + 15f) - 0.5f;
                Color c = Color.Lerp(ProtoFlesh, C(232, 148, 108), Mathf.Clamp01(t) * 0.7f);
                float ray = Mathf.Repeat(Mathf.Atan2(n, Mathf.Max(6f, t * length + 22f)) * 24f + grain * 0.3f, 1f);
                float light = dim + grain * 0.18f - (ray < 0.22f ? 0.13f : ray < 0.44f ? -0.06f : 0f);
                if (edge < 1.8f) light += 0.12f;
                if (Hash(x, y, 613) < 0.07f) c = Color.Lerp(c, ProtoDark, 0.4f);
                c = Shade(c, light);
                if (edge < 0.9f) c = Color.Lerp(c, ProtoInk, 0.6f);
                if (p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.InverseLerp(0f, 0.34f, t));
                c.a = 1f;
                p[x, y] = c;
            }
        }

        /// <summary>L'entonnoir, sous la tête, par où il crache l'eau pour filer.</summary>
        private static void ProtoFunnel(Color[,] p)
        {
            Vector2 a = N(160, 100), b = N(168, 78), d = (b - a).normalized, n = new Vector2(-d.y, d.x);
            float length = Vector2.Distance(a, b);
            for (float k = 0f; k <= length; k += 0.4f)
            {
                float r = Mathf.Lerp(9f, 4.4f, k / length);
                for (float s = -r; s <= r; s += 0.4f)
                {
                    Color c = Shade(Color.Lerp(ProtoFlesh, ProtoPale, 0.3f), 0.78f + 0.2f * s / r);
                    if (Mathf.Abs(s) > r - 1f || k > length - 1f) c = Darker(ProtoFlesh, 0.5f);
                    if (k > length - 3f && Mathf.Abs(s) < r - 1.4f) c = ProtoInk;
                    Dot(p, a + d * k + n * s, c);
                }
            }

            Swing(p, "Entonnoir", a, 8f, length, 0.5f, 0.6f, 1f, 1f);
        }

        /// <summary>Le grand oeil vert dans son bourrelet, pupille en fente couchée.</summary>
        private static void ProtoEye(Color[,] p)
        {
            Vector2 e = N(177, 132);
            for (int x = -15; x <= 15; x++)
            for (int y = -15; y <= 15; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y), lit = (y - x * 0.4f) / Mathf.Max(1f, r);
                if (r > 13.4f) continue;
                Color c;
                if (r > 12.2f) c = Darker(ProtoFlesh, 0.6f);
                else if (r > 8.8f) c = Shade(ProtoFlesh, (r > 10.6f ? 1f : 1.14f) + lit * 0.2f);
                else if (r > 7.7f) c = ProtoInk;
                else
                {
                    c = Color.Lerp(C(214, 222, 124), C(86, 116, 48), Mathf.InverseLerp(1f, 7.7f, r - lit * 1.4f));
                    if (Mathf.Sin(Mathf.Atan2(y, x) * 13f) > 0.7f && r > 3.4f) c = Darker(c, 0.82f);
                    if (y > 4) c = Darker(c, 0.68f);
                }

                if (r > 8.8f && Hash(x, y, 617) < 0.1f) c = Color.Lerp(c, ProtoDark, 0.4f);
                c.a = 1f;
                p[(int)e.x + x, (int)e.y + y] = c;
            }

            Still(p, "Oeil");
            for (int x = -5; x <= 5; x++)
            for (int y = -2; y <= 2; y++)
                if (Mathf.Abs(x) + Mathf.Abs(y) * 2 <= 6) p[(int)e.x + x, (int)e.y + y] = C(14, 12, 14);
            Disc(p, e.x - 3f, e.y + 3f, 1.1f, Color.white);
            Dot(p, e + new Vector2(3f, -3f), C(228, 236, 180));
            EyeMoves(p, e, 8.6f, 8.6f, ProtoFlesh);
        }
    }
}
