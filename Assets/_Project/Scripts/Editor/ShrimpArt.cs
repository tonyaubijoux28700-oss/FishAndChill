using System;
using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les crevettes, toutes sur le même modèle : de profil, tête à droite, la queue repliée en C sous le corps. Le corps
    /// est un seul tube le long de l'échine (une seule lumière) ; les anneaux de la queue se lisent par un trait sombre,
    /// un reflet clair et un léger ressaut de la silhouette. Chaque espèce y pose ses couleurs, son motif et ses pinces.
    /// Dessins originaux, d'après les vraies espèces.
    /// </summary>
    public static class ShrimpArt
    {
        private enum Claws { None, Small, Long, Big, Petal }

        private sealed class Style
        {
            public float Scale = 1f;
            public Color Body;
            public Color Ink = new Color(0.27f, 0.06f, 0.08f);
            public Func<float, float, int, int, Color, Color> Pattern;   // (le long du corps, en travers, x, y, couleur)
            public Color? DorsalStripe;
            public Color Legs, Antennae, TailTip;
            public Color Eye = new Color(0.08f, 0.05f, 0.07f);
            public Claws Claws;
            public Color ClawColor;
            public Func<int, int, Color, Color> ClawPattern;
            public float Plump = 1f;
        }

        public static bool TryGet(string id, out Color[,] pixels)
        {
            Style s = id switch
            {
                "stenopus-hispidus" => BandedCleaner(),
                "phyllognathia-ceratophthalma" => SpinyTiger(),
                "macrobrachium-amazonicum" => AmazonRiver(),
                "macrobrachium-carcinus" => BigRiver(),
                "penaeus-monodon" => Tiger(),
                "pandalus-borealis" => Northern(),
                "hymenocera-picta" => Harlequin(),
                "alpheus-bellulus" => Pistol(),
                "zenopontonia-rex" => Emperor(),
                "lysmata-debelius" => Cardinal(),
                "gnathophyllum-americanum" => Bumblebee(),
                _ => null,
            };
            pixels = s != null ? Draw(s) : null;
            return pixels != null;
        }

        // --- Les espèces -------------------------------------------------------------------------------------------

        private static Style BandedCleaner() => new Style
        {
            Body = C(244, 238, 232), Legs = C(244, 238, 232), Antennae = C(250, 250, 250), TailTip = C(214, 40, 48),
            Pattern = (t, s, x, y, c) => Mathf.Repeat(t * 8f, 1f) < 0.5f ? C(214, 40, 48) : c,
            Claws = Claws.Long, ClawColor = C(244, 238, 232),
            ClawPattern = (x, y, c) => Mathf.Repeat((x + y) / 9f, 1f) < 0.5f ? C(214, 40, 48) : c,
        };

        private static Style SpinyTiger() => new Style
        {
            Scale = 0.5f, Body = C(240, 230, 206), Legs = C(236, 210, 170), Antennae = C(236, 200, 150), TailTip = C(200, 110, 50),
            Pattern = (t, s, x, y, c) => Spot(x, y, 5, 0.55f, 1.6f) ? C(184, 92, 40) : c,
            Claws = Claws.Small, ClawColor = C(230, 190, 140), Ink = C(90, 44, 20),
        };

        private static Style AmazonRiver() => new Style
        {
            Scale = 0.95f, Body = C(200, 212, 196), Legs = C(210, 220, 206), Antennae = C(220, 228, 216), TailTip = C(140, 170, 200),
            Pattern = (t, s, x, y, c) => Spot(x, y, 6, 0.4f, 0.9f) ? C(120, 150, 120) : c,
            Claws = Claws.Long, ClawColor = C(130, 160, 196), Ink = C(40, 60, 60),
        };

        private static Style BigRiver() => new Style
        {
            Body = C(132, 92, 50), Legs = C(170, 130, 80), Antennae = C(210, 170, 90), TailTip = C(80, 100, 150),
            Pattern = (t, s, x, y, c) => Mathf.Repeat(s * 2.2f + 0.2f, 1f) < 0.22f ? C(222, 190, 90) : c,
            Claws = Claws.Long, ClawColor = C(64, 86, 130), Ink = C(40, 24, 14),
        };

        private static Style Tiger() => new Style
        {
            Body = C(70, 74, 82), Legs = C(226, 110, 70), Antennae = C(226, 110, 70), TailTip = C(226, 90, 60),
            Pattern = (t, s, x, y, c) => t < 0.62f && Mathf.Repeat(t * 14f, 1f) < 0.4f ? C(224, 204, 112) : c,
            Ink = C(24, 24, 30),
        };

        private static Style Northern() => new Style
        {
            Scale = 0.6f, Body = C(234, 124, 104), Legs = C(244, 160, 140), Antennae = C(244, 170, 150), TailTip = C(214, 80, 70),
            Ink = C(110, 30, 30),
        };

        private static Style Harlequin() => new Style
        {
            Scale = 0.7f, Body = C(244, 236, 226), Legs = C(244, 236, 226), Antennae = C(230, 200, 220), TailTip = C(200, 90, 170),
            Pattern = (t, s, x, y, c) => Spot(x, y, 9, 0.6f, 3.4f) ? (Spot(x, y, 9, 0.6f, 2.4f) ? C(214, 92, 176) : C(70, 90, 190)) : c,
            Claws = Claws.Petal, ClawColor = C(244, 236, 226),
            ClawPattern = (x, y, c) => Spot(x, y, 7, 0.55f, 2.6f) ? C(214, 92, 176) : c,
            Ink = C(80, 40, 80),
        };

        private static Style Pistol() => new Style
        {
            Scale = 0.7f, Body = C(244, 232, 214), Legs = C(240, 200, 150), Antennae = C(220, 140, 70), TailTip = C(200, 100, 50),
            Pattern = (t, s, x, y, c) => Mathf.Repeat(t * 9f + s * 0.3f, 1f) < 0.48f ? C(196, 104, 46) : c,
            Claws = Claws.Big, ClawColor = C(220, 150, 80),
            ClawPattern = (x, y, c) => Mathf.Repeat((x - y) / 10f, 1f) < 0.4f ? C(244, 232, 214) : c,
            Ink = C(80, 36, 14),
        };

        private static Style Emperor() => new Style
        {
            Scale = 0.7f, Body = C(236, 124, 44), Legs = C(176, 120, 190), Antennae = C(230, 170, 120), TailTip = C(176, 110, 190),
            Pattern = (t, s, x, y, c) => Spot(x, y, 8, 0.5f, 2f) ? C(250, 244, 236) : c,
            Claws = Claws.Small, ClawColor = C(176, 110, 190), Ink = C(90, 34, 20),
        };

        private static Style Cardinal() => new Style
        {
            Scale = 0.7f, Body = C(206, 36, 46), Legs = C(246, 240, 236), Antennae = C(250, 250, 250), TailTip = C(246, 240, 236),
            DorsalStripe = C(246, 240, 236),
            Pattern = (t, s, x, y, c) => Spot(x, y, 9, 0.35f, 1.2f) ? C(250, 220, 220) : c,
            Ink = C(70, 14, 20),
        };

        private static Style Bumblebee() => new Style
        {
            Scale = 0.7f, Plump = 1.2f, Body = C(44, 34, 30), Legs = C(230, 200, 90), Antennae = C(230, 200, 90), TailTip = C(230, 200, 90),
            Pattern = (t, s, x, y, c) => Mathf.Repeat(t * 7f, 1f) < 0.3f ? C(236, 204, 76) : (Spot(x, y, 6, 0.3f, 0.9f) ? C(244, 240, 230) : c),
            Claws = Claws.Small, ClawColor = C(60, 48, 40), Ink = C(20, 14, 10),
        };

        // --- Le dessin --------------------------------------------------------------------------------------------------

        private static Color[,] Draw(Style st)
        {
            float k = st.Scale;
            Vector2 P(float x, float y) => new Vector2(x * k, y * k);
            var v = new VolumeCanvas(Mathf.RoundToInt(200f * k), Mathf.RoundToInt(112f * k));
            Color white = st.Legs;
            float thin = Mathf.Max(0.6f, 0.9f * k);

            // Derrière le corps : antennes, pattes, pléopodes, et la pince du fond.
            Antenna(v, P(136, 42), -55f, 90f * k, -1f, thin, st.Antennae);
            Antenna(v, P(134, 44), -30f, 70f * k, -0.5f, thin, st.Antennae);
            if (st.Claws != Claws.None) Claw(v, st, k, true);
            for (int i = 0; i < 5; i++)
            {
                float x = 96f + i * 8f;
                Tube(v, Spline(new[] { P(x, 48), P(x + 5, 62), P(x + 2 - i * 0.5f, 76) }, 6), Mathf.Max(0.8f, 1.1f * k), Mathf.Max(0.6f, 0.8f * k), white, 1.5f * k, null);
            }

            for (int i = 0; i < 3; i++)
                Tube(v, Spline(new[] { P(54 + i * 8, 48 + i * 4), P(62 + i * 8, 54 + i * 4), P(64 + i * 8, 60 + i * 3) }, 6), Mathf.Max(0.8f, 1.2f * k), Mathf.Max(0.6f, 0.9f * k), Color.Lerp(st.Body, white, 0.4f), 1.5f * k, null);

            Fan(v, P(58, 82), 20f, 20f, 19f * k, st.Body, st.TailTip, st.Pattern);

            var spine = Spline(new[] { P(58, 82), P(36, 74), P(32, 52), P(50, 36), P(84, 32), P(112, 38), P(134, 48) }, 10);
            Body(v, spine, t => Profile(t) * k * st.Plump, 0.62f, 6, st);

            v.Piece(Capsule(136 * k, 48 * k, 158 * k, 42 * k, Mathf.Max(1f, 1.6f * k)), st.Body, 1.5f * k, null, 0.8f);   // le rostre
            v.Piece(Capsule(129 * k, 40 * k, 132 * k, 37 * k, Mathf.Max(1f, 1.4f * k)), st.Body, 1f);                         // la tige de l'œil
            v.Piece(Ellipse(133 * k, 36 * k, Mathf.Max(1.6f, 3.2f * k), Mathf.Max(1.5f, 3f * k)), st.Eye, 2f * k);
            v.Dot(Mathf.RoundToInt(132 * k), Mathf.RoundToInt(35 * k), Color.white);

            if (st.Claws != Claws.None) Claw(v, st, k, false);
            return v.Finish(st.Ink, 0.55f);
        }

        /// <summary>L'épaisseur du corps, de la queue (0) à la tête (1) : la queue s'élargit, la carapace est la plus haute.</summary>
        private static float Profile(float t) => t < 0.62f
            ? Mathf.Lerp(5f, 10.5f, Mathf.SmoothStep(0f, 1f, t / 0.62f))
            : t < 0.85f ? Mathf.Lerp(10.5f, 13f, (t - 0.62f) / 0.23f) : Mathf.Lerp(13f, 7f, (t - 0.85f) / 0.15f);

        private static void Body(VolumeCanvas v, List<Vector2> sp, Func<float, float> rad, float carapace, int segs, Style st)
        {
            int n = sp.Count - 1;
            var normals = new Vector2[n + 1];
            for (int i = 0; i <= n; i++)
            {
                Vector2 d = (sp[Mathf.Min(n, i + 1)] - sp[Mathf.Max(0, i - 1)]).normalized;
                normals[i] = new Vector2(d.y, -d.x);   // vers le dos
            }

            Color white = new Color(0.96f, 0.94f, 0.92f);
            Func<int, int, Color, Color> tex = (x, y, c) =>
            {
                var q = new Vector2(x + 0.5f, y + 0.5f);
                int bi = 0;
                float bd = float.MaxValue;
                for (int i = 0; i <= n; i++)
                {
                    float d = (q - sp[i]).sqrMagnitude;
                    if (d < bd) { bd = d; bi = i; }
                }

                float t = bi / (float)n, s = Vector2.Dot(q - sp[bi], normals[bi]) / Mathf.Max(0.5f, rad(t));
                if (st.Pattern != null) c = st.Pattern(t, s, x, y, c);
                if (st.DorsalStripe.HasValue && s > 0.72f) return st.DorsalStripe.Value;
                if (t < carapace)
                {
                    float f = 1f - Mathf.Repeat(t / carapace * segs, 1f);
                    if (f < 0.1f) return Color.Lerp(c, st.Ink, 0.6f);
                    if (f < 0.24f) return Color.Lerp(c, white, 0.3f);
                    if (s < -0.55f) return Color.Lerp(c, white, 0.25f);
                }
                else if (s < -0.45f) return Color.Lerp(c, white, 0.2f);

                return c;
            };

            v.Piece((x, y) =>
            {
                var q = new Vector2(x, y);
                for (int i = 0; i < n; i++)
                {
                    Vector2 a0 = sp[i], ab = sp[i + 1] - a0;
                    float u = Mathf.Clamp01(Vector2.Dot(q - a0, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
                    float tt = (i + u) / n;
                    float r = rad(tt) * (tt < carapace ? 0.88f + 0.12f * Mathf.Repeat(tt / carapace * segs, 1f) : 1f);   // le ressaut de chaque anneau
                    if ((q - (a0 + ab * u)).sqrMagnitude <= r * r) return true;
                }

                return false;
            }, st.Body, 9f * st.Scale, tex, 0.55f);
        }

        /// <summary>L'éventail de la queue : cinq lames, le bout d'une autre couleur.</summary>
        private static void Fan(VolumeCanvas v, Vector2 at, float baseDeg, float span, float len, Color body, Color tip, Func<float, float, int, int, Color, Color> pattern)
        {
            for (int i = 0; i < 5; i++)
            {
                float a = (baseDeg + (i - 2) * span) * Mathf.Deg2Rad;
                Vector2 m = at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * len * 0.55f;
                float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                Func<float, float, bool> leaf = (x, y) =>
                {
                    float dx = x - m.x, dy = y - m.y;
                    float u = (dx * ca + dy * sa) / (len * 0.55f), w = (-dx * sa + dy * ca) / (len * 0.2f);
                    return u * u + w * w <= 1f;
                };
                Color c = i == 2 ? body : Color.Lerp(body, Color.black, 0.12f);
                v.Piece(leaf, c, 3f * len / 19f, (x, y, cc) => Vector2.Distance(new Vector2(x, y), at) > len * 0.85f ? tip : (pattern != null ? pattern(0f, 0f, x, y, cc) : cc), 0.7f);
            }
        }

        /// <summary>Les pinces : la paire du fond (back) est dessinée avant le corps, un peu plus sombre.</summary>
        private static void Claw(VolumeCanvas v, Style st, float k, bool back)
        {
            Vector2 P(float x, float y) => new Vector2(x * k, y * k);
            Vector2 o = back ? new Vector2(-5f, -3f) * k : Vector2.zero;
            Color c = back ? Color.Lerp(st.ClawColor, Color.black, 0.15f) : st.ClawColor;
            switch (st.Claws)
            {
                case Claws.Small:
                    Tube(v, Spline(new[] { P(124, 52) + o, P(134, 62) + o, P(148, 60) + o }, 6), 1.6f * k, 1.4f * k, c, 1.5f * k, st.ClawPattern);
                    Pincer(v, P(148, 60) + o, 0f, 7f * k, 2.4f * k, c, st.ClawPattern);
                    break;
                case Claws.Long:
                    Tube(v, Spline(new[] { P(122, 52) + o, P(136, 68) + o, P(162, 70) + o, P(176, 60) + o }, 8), 2.4f * k, 1.8f * k, c, 2f * k, st.ClawPattern);
                    Pincer(v, P(176, 60) + o, -30f, 14f * k, 3.2f * k, c, st.ClawPattern);
                    break;
                case Claws.Big:
                    if (back)
                    {
                        Tube(v, Spline(new[] { P(124, 52) + o, P(134, 62) + o, P(146, 60) + o }, 6), 1.4f * k, 1.2f * k, c, 1.5f * k, st.ClawPattern);
                        Pincer(v, P(146, 60) + o, 0f, 6f * k, 2f * k, c, st.ClawPattern);
                        break;
                    }

                    Tube(v, Spline(new[] { P(124, 54), P(132, 64), P(142, 66) }, 6), 3f * k, 3f * k, c, 2f * k, st.ClawPattern);
                    v.Piece(Ellipse(156 * k, 66 * k, 15f * k, 8.5f * k), c, 6f * k, st.ClawPattern, 0.6f);   // la grosse pince qui claque
                    v.Piece(Capsule(166 * k, 61 * k, 180 * k, 63 * k, 3.4f * k), c, 3f * k, st.ClawPattern, 0.7f);
                    v.Piece(Capsule(166 * k, 71 * k, 178 * k, 68 * k, 2.6f * k), Color.Lerp(c, Color.black, 0.1f), 2f * k, st.ClawPattern, 0.7f);
                    break;
                case Claws.Petal:
                    Tube(v, Spline(new[] { P(124, 50) + o, P(134, 44) + o, P(144, 40) + o }, 6), 1.6f * k, 1.4f * k, c, 1.5f * k, null);
                    Vector2 m = P(156, 34) + o;
                    float a = -25f * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    v.Piece((x, y) =>
                    {
                        float dx = x - m.x, dy = y - m.y;
                        float u = (dx * ca + dy * sa) / (15f * k), w = (-dx * sa + dy * ca) / (8f * k);
                        return u * u + w * w <= 1f;
                    }, c, 3f * k, st.ClawPattern, 0.65f);   // la pince plate en pétale
                    break;
            }
        }

        private static void Pincer(VolumeCanvas v, Vector2 at, float deg, float len, float r, Color c, Func<int, int, Color, Color> tex)
        {
            float a = deg * Mathf.Deg2Rad;
            var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var nrm = new Vector2(-d.y, d.x);
            Vector2 tip1 = at + d * len - nrm * r * 0.6f, tip2 = at + d * len * 0.85f + nrm * r * 0.8f;
            v.Piece(Ellipse(at.x + d.x * len * 0.2f, at.y + d.y * len * 0.2f, r * 1.3f, r * 1.1f), c, r, tex, 0.7f);
            v.Piece(Capsule(at.x, at.y, tip1.x, tip1.y, Mathf.Max(0.8f, r * 0.55f)), c, r * 0.6f, tex, 0.8f);
            v.Piece(Capsule(at.x, at.y, tip2.x, tip2.y, Mathf.Max(0.7f, r * 0.45f)), Color.Lerp(c, Color.black, 0.1f), r * 0.5f, tex, 0.8f);
        }

        private static void Antenna(VolumeCanvas v, Vector2 root, float deg, float len, float turn, float r, Color c)
        {
            const int steps = 40;
            float a = deg * Mathf.Deg2Rad;
            Vector2 p = root;
            var pts = new List<Vector2> { p };
            for (int i = 0; i < steps; i++)
            {
                float t = i / (float)steps;
                a += turn * (0.004f + Mathf.Pow(Mathf.Max(0f, t - 0.4f), 1.2f) * 1.05f) + Mathf.Sin(t * 8f + deg) * 0.01f;
                p += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (len / steps) * Mathf.Lerp(1.15f, 0.9f, t);
                pts.Add(p);
            }

            Tube(v, pts, r, r * 0.6f, c, 0.6f, null, 0.9f);
        }

        /// <summary>Un tube d'un seul morceau le long d'un tracé.</summary>
        private static void Tube(VolumeCanvas v, List<Vector2> pts, float r0, float r1, Color c, float bulge, Func<int, int, Color, Color> tex, float shadow = 0.8f)
        {
            int n = pts.Count - 1;
            var rad = new float[n + 1];
            for (int i = 0; i <= n; i++) rad[i] = Mathf.Lerp(r0, r1, Mathf.Pow(i / (float)n, 0.6f));
            v.Piece((x, y) =>
            {
                var q = new Vector2(x, y);
                for (int i = 0; i < n; i++)
                {
                    Vector2 a0 = pts[i], ab = pts[i + 1] - a0;
                    float u = Mathf.Clamp01(Vector2.Dot(q - a0, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
                    float r = Mathf.Lerp(rad[i], rad[i + 1], u);
                    if ((q - (a0 + ab * u)).sqrMagnitude <= r * r) return true;
                }

                return false;
            }, c, bulge, tex, shadow);
        }

        private static List<Vector2> Spline(Vector2[] c, int per)
        {
            var o = new List<Vector2>();
            for (int i = 0; i < c.Length - 1; i++)
            {
                Vector2 p0 = c[Mathf.Max(0, i - 1)], p1 = c[i], p2 = c[i + 1], p3 = c[Mathf.Min(c.Length - 1, i + 2)];
                for (int s = 0; s < per; s++)
                {
                    float t = s / (float)per, t2 = t * t, t3 = t2 * t;
                    o.Add(0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3));
                }
            }

            o.Add(c[c.Length - 1]);
            return o;
        }

        /// <summary>Des taches rondes semées au hasard (une par case de la grille, certaines cases vides).</summary>
        private static bool Spot(int x, int y, int cell, float fill, float radius)
        {
            int gx = Mathf.FloorToInt(x / (float)cell), gy = Mathf.FloorToInt(y / (float)cell);
            if (Hash(gx, gy, 3) > fill) return false;
            float cx = gx * cell + cell * (0.25f + Hash(gx, gy, 7) * 0.5f), cy = gy * cell + cell * (0.25f + Hash(gy, gx, 11) * 0.5f);
            float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
            return dx * dx + dy * dy <= radius * radius;
        }

        private static float Hash(int x, int y, int s)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + s * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        private static Color C(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);
    }
}
