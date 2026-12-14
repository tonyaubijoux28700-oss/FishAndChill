using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'Aquilolamna, requin-aigle du Crétacé mexicain : un corps de requin, une large tête à la bouche fendue, et deux
    /// nageoires immenses, en ailes, avec lesquelles il plane. Dos bleu-vert, flancs terreux, ventre crème.
    /// </summary>
    public static partial class PrehistoricArt
    {
        private const string AquilolamnaId = "aquilolamna-milarcae";
        private const int AquiWidth = 350;
        private const int AquiHeight = 276;

        // Les mesures sont prises sur un corps qui plonge ; on le redresse de cet angle pour qu'il plane à plat.
        private const float AquiTurn = 22f;

        private static Vector2 AquiAt(float x, float y)
        {
            float c = Mathf.Cos(AquiTurn * Mathf.Deg2Rad), s = Mathf.Sin(AquiTurn * Mathf.Deg2Rad);
            return new Vector2(214f + (x - 190f) * c - (y - 105f) * s, 146f + (x - 190f) * s + (y - 105f) * c);
        }

        private static Vector2 AquiFrom(float x, float y)
        {
            float c = Mathf.Cos(AquiTurn * Mathf.Deg2Rad), s = Mathf.Sin(AquiTurn * Mathf.Deg2Rad);
            return new Vector2(190f + (x - 214f) * c + (y - 146f) * s, 105f - (x - 214f) * s + (y - 146f) * c);
        }

        private static Vector3 AquiBone(float x, float y, float half)
        {
            Vector2 q = AquiAt(x, y);
            return new Vector3(q.x, q.y, half);
        }

        private static readonly Color AquiTeal = C(72, 114, 110);
        private static readonly Color AquiDark = C(34, 56, 62);
        private static readonly Color AquiEarth = C(150, 122, 88);
        private static readonly Color AquiCream = C(224, 206, 168);
        private static readonly Color AquiInk = C(20, 26, 30);

        // L'échine, du museau à la pointe de la queue : position et demi-épaisseur.
        private static readonly Vector3[] AquiSpine =
        {
            AquiBone(287, 57, 19), AquiBone(272, 68, 24), AquiBone(248, 83, 25.5f), AquiBone(222, 97, 24), AquiBone(196, 109, 20.5f),
            AquiBone(168, 120, 16), AquiBone(140, 130, 11.4f), AquiBone(114, 138, 7.6f), AquiBone(94, 146, 5.6f), AquiBone(78, 163, 4.8f),
            AquiBone(60, 186, 3.8f), AquiBone(36, 208, 2.5f), AquiBone(11, 226, 0.9f),
        };

        // Chaque aile : bord d'attaque puis bord de fuite, de l'attache au bout.
        private static readonly Vector2[] AquiNearLead = { AquiAt(254, 78), AquiAt(240, 56), AquiAt(214, 37), AquiAt(180, 22), AquiAt(142, 12), AquiAt(106, 10), AquiAt(77, 18), AquiAt(54, 34), AquiAt(39, 54) };
        private static readonly Vector2[] AquiNearTrail = { AquiAt(196, 104), AquiAt(188, 72), AquiAt(171, 51), AquiAt(144, 39), AquiAt(113, 30), AquiAt(85, 29), AquiAt(62, 39), AquiAt(39, 54) };
        private static readonly Vector2[] AquiFarLead = { AquiAt(270, 88), AquiAt(281, 106), AquiAt(290, 127), AquiAt(296, 150), AquiAt(295, 172), AquiAt(285, 191) };
        private static readonly Vector2[] AquiFarTrail = { AquiAt(226, 112), AquiAt(247, 125), AquiAt(263, 138), AquiAt(275, 154), AquiAt(281, 172), AquiAt(285, 191) };
        private static readonly Vector2[] AquiTailLead = { AquiAt(94, 152), AquiAt(78, 168), AquiAt(58, 192), AquiAt(36, 211), AquiAt(11, 227) };
        private static readonly Vector2[] AquiTailTrail = { AquiAt(99, 141), AquiAt(91, 128), AquiAt(80, 110), AquiAt(77, 124), AquiAt(74, 140), AquiAt(66, 158), AquiAt(52, 181), AquiAt(32, 204), AquiAt(11, 227) };

        private static Vector3[] AquiPath;

        private static Color[,] Aquilolamna()
        {
            var p = new Color[AquiWidth, AquiHeight];
            AquiWing(p, AquiFarLead, AquiFarTrail, 0.7f, false);
            Swing(p, "Aile", AquiAt(254, 104), 19f, 100f, 1.1f, 1.1f, Mathf.PI, 0.5f);

            AquiWing(p, AquiTailLead, AquiTailTrail, 0.92f, true);
            Swing(p, "Nageoire de queue", AquiAt(114, 138), 8f, 130f, 1.1f, 1.2f, 0.4f);
            AquiFinlet(p, AquiAt(156, 138), AquiAt(149, 151), AquiAt(140, 136));
            AquiFinlet(p, AquiAt(132, 139), AquiAt(121, 157), AquiAt(112, 141));
            AquiFinlet(p, AquiAt(128, 128), AquiAt(108, 119), AquiAt(112, 134));
            Still(p, "Petites nageoires");

            AquiBody(p);
            if (Cutting)
            {
                BeastCutter.Active.Cut(p, Limb("Queue", AquiAt(114, 138), 8f, 130f, 1.1f, 1.2f, 0.4f), (x, y) => AquiFrom(x, y).x < 106f);
                BeastCutter.Active.Cut(p, new BeastPart { Name = "Mâchoire", Move = BeastMove.Jaw, Pivot = AquiAt(262, 56), Amount = -21f, Soft = 14f, Flex = 1f }, (x, y) => AquiChin(x, y));
            }

            Still(p, "Corps");
            AquiFace(p);

            AquiWing(p, AquiNearLead, AquiNearTrail, 1f, false);
            Swing(p, "Aile", AquiAt(224, 86), 17f, 190f, 1.15f, 1.2f, 0f, 0.5f);
            Body(p, 200f, 7f, 1f, 1.8f, 0f, C(14, 18, 24), 0.6f);
            PixelArt.SelectiveOutline(p, C(14, 18, 24), 0.6f);
            return p;
        }

        // =====================================================================
        // Formes
        // =====================================================================

        /// <summary>Une ligne lissée par des points, en petits pas.</summary>
        private static List<Vector2> AquiSmooth(Vector2[] points)
        {
            var line = new List<Vector2>();
            for (int i = 0; i < points.Length - 1; i++)
            {
                Vector2 a = points[Mathf.Max(0, i - 1)], b = points[i], c = points[i + 1], d = points[Mathf.Min(points.Length - 1, i + 2)];
                for (float k = 0f; k < 1f; k += 0.08f)
                    line.Add(0.5f * (2f * b + (c - a) * k + (2f * a - 5f * b + 4f * c - d) * (k * k) + (3f * b - a - 3f * c + d) * (k * k * k)));
            }

            line.Add(points[points.Length - 1]);
            return line;
        }

        private static float AquiNearest(List<Vector2> line, Vector2 q, out float along)
        {
            float best = float.MaxValue;
            along = 0f;
            for (int i = 0; i < line.Count - 1; i++)
            {
                Vector2 ab = line[i + 1] - line[i];
                float k = Mathf.Clamp01(Vector2.Dot(q - line[i], ab) / Mathf.Max(0.001f, ab.sqrMagnitude)), d = (q - line[i] - ab * k).sqrMagnitude;
                if (d >= best) continue;
                best = d;
                along = (i + k) / (line.Count - 1);
            }

            return Mathf.Sqrt(best);
        }

        private static bool AquiInside(List<Vector2> shape, float x, float y)
        {
            bool inside = false;
            for (int i = 0, j = shape.Count - 1; i < shape.Count; j = i++)
                if (shape[i].y > y != shape[j].y > y && x < (shape[j].x - shape[i].x) * (y - shape[i].y) / (shape[j].y - shape[i].y) + shape[i].x) inside = !inside;
            return inside;
        }

        /// <summary>Une aile : bord d'attaque crème, longue traînée sombre derrière, rayons fins, bord de fuite clair et un peu usé.</summary>
        private static void AquiWing(Color[,] p, Vector2[] leadPoints, Vector2[] trailPoints, float dim, bool tail)
        {
            List<Vector2> lead = AquiSmooth(leadPoints), trail = AquiSmooth(trailPoints), shape = new List<Vector2>(lead);
            for (int i = trail.Count - 1; i >= 0; i--) shape.Add(trail[i]);
            for (int x = 0; x < AquiWidth; x++)
            for (int y = 0; y < AquiHeight; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                var q = new Vector2(x, y);
                float front = AquiNearest(lead, q, out float s), back = AquiNearest(trail, q, out float s2), v = front / Mathf.Max(0.01f, front + back);
                float grain = Mathf.PerlinNoise(x * 0.3f + 8f, y * 0.3f) - 0.5f, cloud = Mathf.PerlinNoise(x * 0.07f + 3f, y * 0.09f + 11f) - 0.5f;

                // De l'attache (bleu-vert, comme le dos) vers une membrane terreuse puis crème.
                float root = Mathf.InverseLerp(0.34f, 0.02f, s + cloud * 0.16f);
                Color c = Color.Lerp(AquiEarth, AquiCream, Mathf.InverseLerp(0.4f, 1f, v + cloud * 0.5f + grain * 0.2f));
                float streak = Mathf.InverseLerp(0.1f, 0.2f, v + grain * 0.1f) * Mathf.InverseLerp(0.64f, 0.4f, v + cloud * 0.4f + grain * 0.16f);
                c = Color.Lerp(c, Color.Lerp(AquiDark, AquiTeal, root * 0.7f + 0.12f), streak * 0.92f);
                c = Color.Lerp(c, AquiTeal, root * 0.62f * (1f - v * 0.6f));
                if (tail && Mathf.Repeat(s * 9f + cloud, 1f) < 0.42f && s > 0.36f) c = Color.Lerp(c, AquiDark, 0.75f);

                // Rayons, couchés vers le bout.
                float ray = Mathf.Repeat((tail ? s2 * 26f : s * 34f + v * 2.4f) + grain * 0.2f, 1f);
                if (v > 0.3f) c = ray < 0.24f ? Darker(c, 0.84f) : ray < 0.46f ? Shade(c, 1.07f) : c;

                // Le bord d'attaque est épais et rond, le bord de fuite mince.
                float light = front < 2.2f ? 1.1f : 1.02f - v * 0.1f;
                if (front < 4.4f && front >= 2.2f) light = 1f;
                if (front < 3f) c = Color.Lerp(c, AquiCream, 0.62f * Mathf.InverseLerp(0.02f, 0.14f, s));
                if (back < 1.6f) c = Color.Lerp(c, AquiCream, 0.4f);
                if (Hash(x, y, 404) > 0.965f) light *= 0.84f;
                c = Shade(Darker(c, dim), light + grain * 0.14f);
                // L'attache se fond dans le flanc.
                if (!tail && p[x, y].a > 0.5f) c = Color.Lerp(p[x, y], c, Mathf.InverseLerp(0f, 0.13f, s));
                c.a = 1f;
                p[x, y] = c;
            }
        }

        private static void AquiFinlet(Color[,] p, Vector2 front, Vector2 tip, Vector2 rear)
        {
            List<Vector2> lead = AquiSmooth(new[] { front, (front + tip) * 0.5f + N(1, 1), tip }), trail = AquiSmooth(new[] { tip, (tip + rear) * 0.5f + N(2, 0), rear });
            var shape = new List<Vector2>(lead);
            shape.AddRange(trail);
            for (int x = 90; x < 220; x++)
            for (int y = 100; y < 220; y++)
            {
                if (!AquiInside(shape, x, y)) continue;
                float k = AquiNearest(lead, new Vector2(x, y), out _);
                Color c = Color.Lerp(AquiDark, AquiTeal, 0.3f + k * 0.08f);
                if (Mathf.Repeat(x + y * 0.6f, 3f) < 1f) c = Darker(c, 0.84f);
                p[x, y] = k < 1.2f ? Shade(c, 1.2f) : c;
            }
        }

        private static float AquiMouth(float x) => Curve(x, 256f, 59f, 264f, 55.5f, 276f, 51.5f, 290f, 48.6f, 308f, 46f);

        private static bool AquiChin(float x, float y)
        {
            Vector2 q = AquiFrom(x, y);
            return q.x > 260f && q.y < AquiMouth(q.x) - 0.5f;
        }

        /// <summary>Le point de l'échine le plus proche, en comptant l'épaisseur : <paramref name="u"/> va du ventre (-1) au dos (1).</summary>
        private static bool AquiOnBody(float x, float y, out float along, out float u, out float near)
        {
            if (AquiPath == null)
            {
                var path = new List<Vector3>();
                for (int i = 0; i < AquiSpine.Length - 1; i++)
                {
                    Vector3 a = AquiSpine[Mathf.Max(0, i - 1)], b = AquiSpine[i], c = AquiSpine[i + 1], d = AquiSpine[Mathf.Min(AquiSpine.Length - 1, i + 2)];
                    for (float k = 0f; k < 1f; k += 0.05f)
                        path.Add(0.5f * (2f * b + (c - a) * k + (2f * a - 5f * b + 4f * c - d) * (k * k) + (3f * b - a - 3f * c + d) * (k * k * k)));
                }

                AquiPath = path.ToArray();
            }

            int best = 0;
            near = float.MaxValue;
            for (int i = 0; i < AquiPath.Length; i++)
            {
                Vector3 s = AquiPath[i];
                float dx = x - s.x, dy = y - s.y, d = Mathf.Sqrt(dx * dx + dy * dy) - s.z;
                if (d >= near) continue;
                near = d;
                best = i;
            }

            along = best / (float)(AquiPath.Length - 1);
            Vector3 at = AquiPath[best], next = AquiPath[Mathf.Min(AquiPath.Length - 1, best + 1)], prev = AquiPath[Mathf.Max(0, best - 1)];
            var way = new Vector2(prev.x - next.x, prev.y - next.y).normalized;
            u = ((x - at.x) * -way.y + (y - at.y) * way.x) / at.z;
            return near <= 0f;
        }

        // =====================================================================
        // Le corps
        // =====================================================================

        private static void AquiBody(Color[,] p)
        {
            for (int x = 0; x < AquiWidth; x++)
            for (int y = 20; y < AquiHeight; y++)
            {
                if (!AquiOnBody(x, y, out float s, out float u, out float near)) continue;
                float cloud = Mathf.PerlinNoise(x * 0.06f + 14f, y * 0.08f + 2f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.31f, y * 0.31f + 6f) - 0.5f;

                // Dos bleu-vert, une lisière irrégulière de brun, puis le ventre crème.
                float h = -u + cloud * 0.5f + grain * 0.22f;
                Color c = h < 0.12f ? Color.Lerp(AquiTeal, AquiDark, Mathf.InverseLerp(-0.1f, -1f, h) * 0.5f)
                    : h < 0.5f ? Color.Lerp(AquiTeal, AquiEarth, Mathf.InverseLerp(0.12f, 0.36f, h)) : Color.Lerp(AquiEarth, AquiCream, Mathf.InverseLerp(0.5f, 0.82f, h));

                // Marbrures du dos, sombres et claires, plus grandes vers l'épaule.
                float spot = Mathf.PerlinNoise(x * 0.11f + 50f, y * 0.14f + 9f);
                // Sous la bouche, le menton est clair.
                bool chin = AquiChin(x, y);
                if (chin) c = Color.Lerp(AquiCream, AquiEarth, 0.42f + cloud * 1.2f + grain * 0.4f);
                if (h < 0.1f && spot > 0.62f && !chin) c = Color.Lerp(c, AquiDark, Mathf.InverseLerp(0.62f, 0.78f, spot) * 0.7f);
                if (h < 0.2f && spot < 0.33f) c = Color.Lerp(c, C(120, 156, 142), Mathf.InverseLerp(0.33f, 0.18f, spot) * 0.5f);
                if (s > 0.72f && Mathf.Repeat(s * 22f + cloud, 1f) < 0.4f) c = Color.Lerp(c, AquiDark, 0.6f);

                // Lumière du haut, peau râpeuse, ligne latérale.
                float light = 0.9f + 0.2f * Mathf.Sin((u + 0.15f) * 1.5f) + grain * 0.16f;
                if (u > 0.4f && u < 0.66f && spot > 0.4f) light += 0.08f;
                if (u < -0.82f) light -= 0.16f;
                float skin = Hash(x, y, 71);
                if (skin > 0.94f) light += 0.14f; else if (skin < 0.07f) light -= 0.13f;
                if (Mathf.Abs(u - 0.04f) < 0.045f && s > 0.2f && s < 0.7f && Mathf.Repeat(x, 4f) < 2.6f) light -= 0.14f;
                c = Shade(c, light);
                c.a = 1f;
                p[x, y] = c;
            }

            // La large bouche fendue, et le bourrelet clair des lèvres.
            for (float along = 262f; along < 309f; along += 0.4f)
            {
                Vector2 q = AquiAt(along, AquiMouth(along));
                float x = q.x, y = q.y;
                if (!AquiOnBody(x, y, out _, out _, out float near) || near > -0.5f) continue;
                PixelArt.Set(p, Mathf.RoundToInt(x), Mathf.RoundToInt(y + 1.6f), Shade(AquiEarth, 1.14f));
                PixelArt.Set(p, Mathf.RoundToInt(x), Mathf.RoundToInt(y - 1.8f), Shade(AquiCream, 1.04f));
                PixelArt.Set(p, Mathf.RoundToInt(x), Mathf.RoundToInt(y - 0.6f), C(58, 26, 30));
                PixelArt.Set(p, Mathf.RoundToInt(x), Mathf.RoundToInt(y + 0.4f), C(30, 16, 22));
            }
        }

        private static void AquiFace(Color[,] p)
        {
            // Cinq fentes de branchies, devant l'aile.
            for (int i = 0; i < 5; i++)
            for (float k = 0f; k <= 1f; k += 0.05f)
            {
                Vector2 q = AquiAt(258 - i * 5 - 4f * Mathf.Sin(k * Mathf.PI) + Mathf.Lerp(-3f, 4f, k), 74 + i * 2 + Mathf.Lerp(-8f, 8f, k));
                Dot(p, q, AquiInk);
                Dot(p, q + new Vector2(-1f, 0f), Darker(AquiTeal, 0.8f));
                Dot(p, q + new Vector2(1f, 0f), Shade(AquiEarth, 1.1f));
            }

            // Narine, petites rides du museau.
            Vector2 nostril = AquiAt(300f, 56f);
            Disc(p, nostril.x, nostril.y, 1.5f, AquiInk);
            Dot(p, nostril + N(1, 2), Shade(AquiTeal, 1.2f));
            for (int i = 0; i < 9; i++) Dot(p, AquiAt(272 + i * 3, 68 + (i * 7) % 9), Darker(AquiTeal, 0.6f));
            
            Vector2 e = AquiAt(282f, 62f);
            e = new Vector2(Mathf.Round(e.x), Mathf.Round(e.y));
            Disc(p, e.x, e.y, 6.2f, Darker(AquiEarth, 0.6f));
            Disc(p, e.x, e.y + 0.4f, 5.2f, Shade(AquiEarth, 1.12f));
            Disc(p, e.x, e.y, 4.6f, AquiInk);
            Disc(p, e.x, e.y, 3.7f, C(212, 178, 92));
            Still(p, "Oeil");
            Disc(p, e.x, e.y, 2.3f, C(10, 10, 14));
            Dot(p, e + new Vector2(-1f, 1f), Color.white);
            EyeMoves(p, e, 4.8f, 4.8f, Color.Lerp(AquiTeal, AquiEarth, 0.5f));
        }

        // =====================================================================
        // Le fossile
        // =====================================================================

        /// <summary>Un squelette de cartilage : l'ombre brune de la peau, la colonne, et les rayons des grandes ailes.</summary>
        private static Color[,] AquilolamnaSlab()
        {
            Color[,] alive = Aquilolamna();
            Color[,] p = BlankSlab(AquiWidth + Margin * 2, AquiHeight + Margin * 2, 97);
            var blank = (Color[,])p.Clone();
            var shift = new Vector2(Margin, Margin);
            for (int x = 0; x < AquiWidth; x++)
            for (int y = 0; y < AquiHeight; y++)
            {
                if (alive[x, y].a < 0.5f || !OnSlab(p, x + Margin, y + Margin)) continue;
                bool body = AquiOnBody(x, y, out _, out float u, out float near);
                float film = (body ? 0.5f : 0.36f) + (Mathf.PerlinNoise(x * 0.12f + 5f, y * 0.12f) - 0.5f) * 0.4f;
                if (body && near > -1.6f) film += 0.16f;
                p[x + Margin, y + Margin] = Color.Lerp(p[x + Margin, y + Margin], C(92, 66, 46), film);
            }

            // Les rayons : de l'attache vers le bord de fuite, serrés.
            Color rod = Darker(BoneColor, 0.78f), lit = Shade(BoneLight, 1.18f);
            foreach (Vector2[][] wing in new[] { new[] { AquiFarLead, AquiFarTrail }, new[] { AquiNearLead, AquiNearTrail }, new[] { AquiTailLead, AquiTailTrail } })
            {
                List<Vector2> lead = AquiSmooth(wing[0]), trail = AquiSmooth(wing[1]);
                for (int i = 0; i < lead.Count - 1; i++) ThickBone(p, lead[i] + shift, lead[i + 1] + shift, 1.1f, lit);
                for (float k = 0.03f; k < 0.97f; k += 0.022f)
                {
                    Vector2 a = lead[Mathf.RoundToInt(k * (lead.Count - 1))], b = trail[Mathf.RoundToInt(Mathf.Min(1f, k * 1.04f + 0.02f) * (trail.Count - 1))];
                    Line(p, a + shift, Vector2.Lerp(a, b, 0.94f) + shift, rod);
                }
            }

            // Arcs de la tête et des branchies, puis la colonne par-dessus.
            for (int i = 0; i < 5; i++) ThickBone(p, AquiAt(255 - i * 5, 66 + i * 2) + shift, AquiAt(261 - i * 5, 82 + i * 2) + shift, 0.7f, rod);
            for (float x = 264f; x < 303f; x += 1f) ThickBone(p, AquiAt(x, AquiMouth(x) + 2f) + shift, AquiAt(x + 1f, AquiMouth(x + 1f) + 2f) + shift, 1.1f, lit);
            for (float x = 266f; x < 300f; x += 1f) ThickBone(p, AquiAt(x, AquiMouth(x) - 5f) + shift, AquiAt(x + 1f, AquiMouth(x + 1f) - 5f) + shift, 1f, lit);
            for (int i = 26; i < AquiPath.Length; i += i < 120 ? 2 : 3)
            {
                Vector3 s = AquiPath[i];
                Pebble(p, new Vector2(s.x, s.y) + shift, Mathf.Clamp(s.z * 0.16f, 0.9f, 3.2f), lit);
            }

            Disc(p, AquiAt(282f, 62f).x + Margin, AquiAt(282f, 62f).y + Margin, 5f, C(0.34f, 0.25f, 0.18f));
            p = Rock(p, blank, AquiWidth + AquiHeight);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
    }
}
