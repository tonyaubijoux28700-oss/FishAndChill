using System;
using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les céphalopodes du carnet de l'épuisette, en volume, d'après les vraies espèces : pieuvres vues de dessus (manteau,
    /// yeux, huit bras qui s'enroulent au bout, toile éventuelle), calmars de profil en diagonale (manteau trapu, nageoire en flèche, bras en éventail et deux
    /// tentacules à massue), seiches (manteau ovale bordé d'une nageoire ondulante, yeux en W), nautile de profil.
    /// Dessins originaux.
    /// </summary>
    public static class CephaloArt
    {
        private static Color C(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);

        private static float Hash(int x, int y, int seed = 0)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2246822519);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        public static readonly string[] Ids =
        {
            "octopus-cyanea", "octopus-vulgaris", "enteroctopus-dofleini", "hapalochlaena-lunulata", "vampyroteuthis-infernalis",
            "opisthoteuthis-depressa", "loligo-forbesii", "watasenia-scintillans", "architeuthis-dux", "sepia-latimanus",
            "sepia-pharaonis", "metasepia-pfefferi", "sepia-bandensis", "nautilus-pompilius",
        };

        public static bool TryGet(string id, out Color[,] pixels)
        {
            pixels = Draw(id);
            return pixels != null;
        }

        private static Color[,] Draw(string id)
        {
            switch (id)
            {
                case "octopus-cyanea": return Octopus(OctoCyanea());
                case "octopus-vulgaris": return Octopus(OctoVulgaris());
                case "enteroctopus-dofleini": return Octopus(OctoGiant());
                case "hapalochlaena-lunulata": return Octopus(OctoBlueRing());
                case "vampyroteuthis-infernalis": return Octopus(Vampire());
                case "opisthoteuthis-depressa": return Octopus(Umbrella());
                case "thaumoctopus-mimicus": return Octopus(Mimic());
                case "grimpoteuthis-discoveryi": return Octopus(Dumbo());
                case "loligo-forbesii": return Squid(SquidVeined());
                case "watasenia-scintillans": return Squid(SquidFirefly());
                case "architeuthis-dux": return Squid(SquidGiant());
                case "sepia-latimanus": return Cuttle(CuttleBroadclub());
                case "sepia-pharaonis": return Cuttle(CuttlePharaoh());
                case "metasepia-pfefferi": return Cuttle(CuttleFlamboyant());
                case "sepia-bandensis": return Cuttle(CuttleStumpy());
                case "nautilus-pompilius": return Nautilus();
                default: return null;
            }
        }

        private static Func<float, float, bool> Taper(Vector2 a, Vector2 b, float r0, float r1)
        {
            Vector2 ab = b - a;
            float len2 = Mathf.Max(0.0001f, ab.sqrMagnitude);
            return (x, y) =>
            {
                var p = new Vector2(x, y);
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
                return (p - (a + ab * t)).magnitude <= Mathf.Lerp(r0, r1, t);
            };
        }

        /// <summary>Un bras souple : il part dans une direction et s'enroule de plus en plus vers le bout.</summary>
        private static Vector2[] Arm(Vector2 root, float angle, float length, float curl, int steps = 16)
        {
            var pts = new Vector2[steps + 1];
            Vector2 p = root;
            float a = angle;
            for (int i = 0; i <= steps; i++)
            {
                pts[i] = p;
                float t = i / (float)steps;
                a += curl * t * t * 0.6f;
                p += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (length / steps);
            }

            return pts;
        }

        private static void DrawArm(VolumeCanvas v, Vector2[] pts, float r0, float r1, Color color, Func<int, int, Color, Color> tex, Color suckers)
        {
            for (int i = 0; i < pts.Length - 1; i++)
            {
                float t = i / (float)(pts.Length - 2);
                float r = Mathf.Lerp(r0, r1, t);
                v.Piece(Capsule(pts[i].x, pts[i].y, pts[i + 1].x, pts[i + 1].y, r), color, Mathf.Max(1f, r), tex, 0.85f);
                // Les ventouses se voient sur la fin du bras, là où il s'enroule.
                if (t > 0.55f && i % 2 == 0 && suckers.a > 0f) v.Dot(Mathf.RoundToInt(pts[i].x), Mathf.RoundToInt(pts[i].y), suckers);
            }
        }

        private static void Eye(VolumeCanvas v, Vector2 at, float r, Color iris, bool wPupil = false, bool round = false)
        {
            v.Piece(Ellipse(at.x, at.y, r, r * 0.85f), iris, Mathf.Max(1f, r * 0.8f));
            var pupil = new Color(0.06f, 0.05f, 0.06f);
            if (round) v.Piece(Ellipse(at.x, at.y, r * 0.55f, r * 0.55f), pupil, 1f);
            else if (wPupil)
            {
                for (int i = -2; i <= 2; i++) v.Dot(Mathf.RoundToInt(at.x + i * r * 0.3f), Mathf.RoundToInt(at.y + (Mathf.Abs(i) % 2 == 0 ? 0f : r * 0.3f)), pupil);
            }
            else v.Piece(Box(at.x - r * 0.7f, at.y - r * 0.18f, at.x + r * 0.7f, at.y + r * 0.18f), pupil, 1f);
            v.Dot(Mathf.RoundToInt(at.x - r * 0.4f), Mathf.RoundToInt(at.y - r * 0.4f), new Color(1f, 1f, 1f));
        }

        // ---------- Pieuvres ----------

        private sealed class Octo
        {
            public int W = 160, H = 150;
            public Vector2 Mantle = new Vector2(80f, 34f);
            public float MantleRx = 16f, MantleRy = 22f;
            public float ArmLen = 66f, ArmR0 = 4.4f, ArmR1 = 0.9f, Curl = 2f;
            public Color Skin, Suckers = new Color(0.95f, 0.85f, 0.8f);
            public Func<int, int, Color, Color> Tex;
            public Color Iris = new Color(0.85f, 0.7f, 0.3f);
            public bool Web;
            public Color WebColor;
            public Action<VolumeCanvas, Octo> Extras;
            public Color Outline = new Color(0.18f, 0.1f, 0.1f);
            public bool Fins;
            public bool Pattern;   // le motif de la peau compte (anneaux, rayures) : on le garde sur le dessin lisse
        }

        /// <summary>
        /// Les huit bras d'une pieuvre posée : ils partent de sous la tête, tombent vers le bas en éventail, ondulent
        /// doucement et ne s'enroulent qu'au bout, chacun un peu différent.
        /// </summary>
        private static List<Vector2[]> OctoArms(Octo o)
        {
            var head = o.Mantle + new Vector2(0f, o.MantleRy * 0.95f);
            var arms = new List<Vector2[]>();
            for (int i = 0; i < 8; i++)
            {
                float t0 = i / 7f;
                float angle = Mathf.Lerp(38f, 142f, t0) * Mathf.Deg2Rad + (Hash(i, 3, 5) - 0.5f) * 0.15f;
                var root = head + new Vector2(Mathf.Lerp(-0.75f, 0.75f, t0) * o.MantleRx, 2f);
                float len = o.ArmLen * (0.82f + Hash(i, 4, 6) * 0.3f);
                float phase = Hash(i, 5, 7) * 6.28f, curlSide = i < 4 ? -1f : 1f;
                var pts = new Vector2[21];
                Vector2 p = root;
                for (int k = 0; k < pts.Length; k++)
                {
                    float t = k / (float)(pts.Length - 1);
                    float a = angle + Mathf.Sin(t * 5f + phase) * 0.28f * t + (t > 0.72f ? curlSide * (t - 0.72f) * (t - 0.72f) * o.Curl * 9f : 0f);
                    pts[k] = p;
                    p += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (len / (pts.Length - 1));
                }

                arms.Add(pts);
            }

            return arms;
        }

        private static Color[,] Octopus(Octo o)
        {
            if (!o.Web) return SwimOctopus(o);
            var v = new VolumeCanvas(o.W, o.H);
            var head = o.Mantle + new Vector2(0f, o.MantleRy * 0.95f);
            // Les huit bras, qui tombent vers le bas derrière la tête, chacun avec sa courbe.
            List<Vector2[]> arms = OctoArms(o);

            if (o.Web)
            {
                // La toile entre les bras : un voile qui relie leurs premiers deux tiers.
                var poly = new List<Vector2>();
                foreach (Vector2[] arm in arms) poly.Add(arm[arm.Length * 2 / 3]);
                v.Piece((x, y) =>
                {
                    var p = new Vector2(x, y);
                    float d = Vector2.Distance(p, head);
                    float ang = Mathf.Atan2(y - head.y, x - head.x);
                    float reach = 0f;
                    foreach (Vector2 q in poly)
                    {
                        float qa = Mathf.Atan2(q.y - head.y, q.x - head.x);
                        float diff = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, qa * Mathf.Rad2Deg));
                        reach = Mathf.Max(reach, Vector2.Distance(q, head) * Mathf.Clamp01(1f - diff / 40f));
                    }

                    return d < reach * 0.95f;
                }, o.WebColor, 4f, o.Tex, 0.8f);
            }

            foreach (int i in new[] { 0, 7, 1, 6, 2, 5, 3, 4 }) DrawArm(v, arms[i], o.ArmR0, o.ArmR1, o.Skin, o.Tex, o.Suckers);   // ceux du milieu par-dessus

            // Le manteau, bombé, un peu irrégulier.
            v.Piece((x, y) =>
            {
                float u = (x - o.Mantle.x) / o.MantleRx, t = (y - o.Mantle.y) / o.MantleRy;
                return u * u + t * t <= 1f + Mathf.Sin(Mathf.Atan2(t, u) * 3f) * 0.05f;
            }, o.Skin, o.MantleRx * 0.8f, o.Tex, 0.6f);
            if (o.Fins)
            {
                foreach (int s in new[] { -1, 1 }) v.Piece(Ellipse(o.Mantle.x + s * o.MantleRx * 0.95f, o.Mantle.y - o.MantleRy * 0.2f, 5f, 3f), o.Skin, 2f, o.Tex);
            }

            foreach (int s in new[] { -1, 1 }) Eye(v, head + new Vector2(s * o.MantleRx * 0.78f, -2f), Mathf.Max(2.2f, o.MantleRx * 0.22f), o.Iris);
            o.Extras?.Invoke(v, o);
            return v.Finish(o.Outline, 0.55f);
        }

        /// <summary>
        /// Pieuvre en pleine nage, de trois quarts : gros manteau rond en oeuf couché vers le haut à gauche, d'un seul tenant
        /// avec la tête ; l'œil sur une bosse, le siphon dessous ; les huit bras serrés filent vers le bas à droite en
        /// ondulant et s'enroulent au bout, ventouses claires sur ceux de devant.
        /// </summary>
        private static Color[,] SwimOctopus(Octo o)
        {
            float k = o.MantleRx / 16f, reach = Mathf.Min(1.2f, o.ArmLen / 66f);
            var v = new VolumeCanvas(Mathf.RoundToInt((190f + (reach - 1f) * 90f) * k), Mathf.RoundToInt((136f + (reach - 1f) * 50f) * k));
            Func<int, int, Color, Color> tex = o.Pattern ? o.Tex : null;   // sinon des aplats propres, sans grain
            Color back = Color.Lerp(o.Skin, Color.black, 0.14f), pale = Color.Lerp(o.Suckers, o.Skin, 0.5f);
            var head = new Vector2(70f, 58f) * k;
            for (int i = 0; i < 8; i++)
            {
                float spread = (i - 3.5f) * 5f;
                Vector2 root = head + new Vector2(14f, 14f) * k + new Vector2(-spread * 0.24f, spread * 0.24f) * k;
                List<Vector2> pts = SwimArm(root, 28f + spread * 0.9f, (104f - Mathf.Abs(spread) * 1.5f) * k * reach, i % 2 == 0 ? 1f : -1f, i);
                float r0 = o.ArmR0 * 1.2f * k;
                TaperedTube(v, pts, r0, 0.9f, i < 3 || i > 5 ? back : o.Skin, tex, r0 * 0.8f);
                if ((i == 4 || i == 5) && o.Suckers.a > 0f) SwimSuckers(v, pts, r0, pale);
            }

            Vector2 h = head + new Vector2(12f, 9f) * k;
            float ax = 212f * Mathf.Deg2Rad;
            var axis = new Vector2(Mathf.Cos(ax), Mathf.Sin(ax));
            Vector2 m = h + axis * 24f * k;
            Func<float, float, bool> egg = (x, y) =>
            {
                Vector2 d = new Vector2(x, y) - m;
                float u = Vector2.Dot(d, axis) / (28f * k), w = (d.x * -axis.y + d.y * axis.x) / (23f * k);
                if (u < 0f) w /= Mathf.Lerp(1f, 0.7f, Mathf.Clamp01(-u));   // il se resserre vers la tête
                return u * u + w * w <= 1f;
            };
            v.Piece(Union(egg, Ellipse(h.x, h.y, 15f * k, 12f * k)), o.Skin, 16f * k, tex, 0.6f);
            v.Piece(Ellipse(h.x + 6f * k, h.y - 5f * k, 6f * k, 5f * k), Color.Lerp(o.Skin, Color.white, 0.12f), 3f * k, null, 0.85f);
            Eye(v, h + new Vector2(6f, -6f) * k, Mathf.Max(2.4f, 3.4f * k), o.Iris);
            v.Piece(Capsule(h.x - 4f * k, h.y + 9f * k, h.x - 9f * k, h.y + 13f * k, 3f * k), Color.Lerp(o.Skin, Color.black, 0.08f), 2f * k, tex, 0.85f);   // le siphon
            o.Extras?.Invoke(v, o);
            return v.Finish(o.Outline, 0.55f);
        }

        /// <summary>Le tracé d'un bras qui file en ondulant puis s'enroule au bout (angle en degrés, y vers le bas).</summary>
        private static List<Vector2> SwimArm(Vector2 root, float angleDeg, float len, float turn, int seed)
        {
            const int steps = 40;
            float a = angleDeg * Mathf.Deg2Rad;
            Vector2 p = root;
            var pts = new List<Vector2> { p };
            for (int i = 0; i < steps; i++)
            {
                float t = i / (float)steps;
                a += turn * (0.008f + Mathf.Pow(Mathf.Max(0f, t - 0.4f), 1.2f) * 1.05f) + Mathf.Sin(t * 8f + seed) * 0.035f;
                p += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (len / steps) * Mathf.Lerp(1.15f, 0.8f, t);
                pts.Add(p);
            }

            return pts;
        }

        /// <summary>Un tube d'un seul morceau le long d'un tracé (une seule lumière, sans bosses entre les tronçons).</summary>
        private static void TaperedTube(VolumeCanvas v, List<Vector2> pts, float r0, float r1, Color color, Func<int, int, Color, Color> tex, float bulge)
        {
            int n = pts.Count - 1;
            var radii = new float[n + 1];
            for (int i = 0; i <= n; i++) radii[i] = Mathf.Lerp(r0, r1, Mathf.Pow(i / (float)n, 0.6f));
            v.Piece((x, y) =>
            {
                var q = new Vector2(x, y);
                for (int i = 0; i < n; i++)
                {
                    Vector2 a0 = pts[i], ab = pts[i + 1] - a0;
                    float u = Mathf.Clamp01(Vector2.Dot(q - a0, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
                    float r = Mathf.Lerp(radii[i], radii[i + 1], u);
                    if ((q - (a0 + ab * u)).sqrMagnitude <= r * r) return true;
                }

                return false;
            }, color, bulge, tex, 0.78f);
        }

        /// <summary>Les ventouses claires, sous le bras.</summary>
        private static void SwimSuckers(VolumeCanvas v, List<Vector2> pts, float r0, Color color)
        {
            int n = pts.Count - 1;
            for (int i = 6; i < n - 2; i += 4)
            {
                float r = Mathf.Lerp(r0, 0.9f, Mathf.Pow(i / (float)n, 0.6f));
                Vector2 d = (pts[i + 1] - pts[i]).normalized;
                Vector2 q = pts[i] + new Vector2(d.y, -d.x) * r * 0.6f;
                float s = Mathf.Max(0.7f, r * 0.34f);
                v.Piece(Ellipse(q.x, q.y, s, s), color, Mathf.Max(0.6f, s), null, 0.97f);
            }
        }

        /// <summary>Poulpe cyané : brun-rouge marbré, peau grumeleuse, un ocelle sombre cerclé de clair à la base des bras.</summary>
        private static Octo OctoCyanea()
        {
            var o = new Octo
            {
                Skin = C(150, 84, 62),
                Tex = (x, y, c) => Mathf.PerlinNoise(x * 0.18f, y * 0.18f) > 0.62f ? C(196, 130, 96) : Hash(x, y, 1) > 0.9f ? Darker(c, 0.8f) : c,
                Iris = C(230, 190, 80),
            };
            return o;
        }

        /// <summary>Pieuvre commune : gris-brun marbré de taches blanches, bras épais.</summary>
        private static Octo OctoVulgaris() => new Octo
        {
            Skin = C(132, 110, 92), ArmR0 = 5f,
            Tex = (x, y, c) => Hash(x / 2, y / 2, 2) > 0.86f ? C(230, 220, 204) : Mathf.PerlinNoise(x * 0.12f, y * 0.12f) > 0.6f ? C(96, 76, 60) : c,
        };

        /// <summary>Poulpe géant du Pacifique : rouge orangé, peau ridée semée de petites taches blanches, très longs bras.</summary>
        private static Octo OctoGiant() => new Octo
        {
            W = 200, H = 196, Mantle = new Vector2(100f, 42f), MantleRx = 20f, MantleRy = 27f, ArmLen = 84f, ArmR0 = 5.6f, Curl = 3f,
            Skin = C(186, 76, 48),
            Tex = (x, y, c) => Hash(x, y, 3) > 0.92f ? C(246, 220, 200) : Mathf.Sin(x * 0.7f + y * 0.3f) > 0.85f ? Darker(c, 0.85f) : c,
        };

        /// <summary>Pieuvre à anneaux bleus : petite, beige jaunâtre, couverte d'anneaux bleu électrique cerclés de noir.</summary>
        private static Octo OctoBlueRing()
        {
            Func<int, int, Color, Color> rings = (x, y, c) =>
            {
                int gx = x / 7, gy = y / 7;
                if (Hash(gx, gy, 4) < 0.35f) return c;
                float cx = gx * 7 + 1.5f + Hash(gx, gy, 12) * 4f, cy = gy * 7 + 1.5f + Hash(gy, gx, 13) * 4f;
                float k = 0.7f + Hash(gx, gy, 14) * 0.5f;   // anneaux de tailles variées, éparpillés
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) / k;
                return d < 1.4f ? C(150, 120, 60) : d < 2.4f ? C(50, 140, 255) : d < 3.2f ? C(20, 20, 24) : c;
            };
            return new Octo
            {
                W = 124, H = 118, Mantle = new Vector2(62f, 28f), MantleRx = 13f, MantleRy = 17f, ArmLen = 48f, ArmR0 = 3.4f, Curl = 3.4f,
                Skin = C(210, 170, 90), Tex = rings, Iris = C(200, 160, 60), Pattern = true,
            };
        }

        /// <summary>Vampire des abysses : rouge très sombre, toile noire entre les bras, deux nageoires en oreilles, grands yeux bleus.</summary>
        private static Octo Vampire()
        {
            var o = new Octo
            {
                Skin = C(110, 26, 36), Web = true, WebColor = C(40, 14, 20), Fins = true, ArmR0 = 3.4f, Curl = 2.4f,
                Tex = (x, y, c) => Mathf.PerlinNoise(x * 0.2f, y * 0.2f) > 0.65f ? Darker(c, 1.2f) : c, Iris = C(80, 150, 230),
                Suckers = new Color(0, 0, 0, 0), Outline = C(20, 6, 10),
            };
            o.Extras = (v, k) =>
            {
                // Les bouts des bras, blancs.
                foreach (Vector2[] arm in OctoArms(k))
                {
                    Vector2 tip = arm[arm.Length - 1];
                    v.Piece(Ellipse(tip.x, tip.y, 1.6f, 1.6f), C(240, 240, 236), 1f);
                }
            };
            return o;
        }

        /// <summary>Pieuvre parapluie : corps aplati en ombrelle rose orangé, bras reliés par une toile jusqu'au bout, petites oreilles.</summary>
        private static Octo Umbrella() => new Octo
        {
            Mantle = new Vector2(80f, 52f), MantleRx = 22f, MantleRy = 16f, ArmLen = 44f, ArmR0 = 3f, Curl = 1.2f,
            Skin = C(232, 120, 100), Web = true, WebColor = C(214, 104, 90), Fins = true,
            Tex = (x, y, c) => Hash(x / 2, y / 2, 5) > 0.88f ? C(246, 170, 150) : c, Iris = C(40, 30, 30),
            Suckers = new Color(0, 0, 0, 0), Outline = C(90, 36, 30),
        };

        /// <summary>Pieuvre mimétique : petite tête, très longs bras minces, rayée de brun chocolat et de blanc crème partout.</summary>
        private static Octo Mimic() => new Octo
        {
            W = 180, H = 160, Mantle = new Vector2(90f, 30f), MantleRx = 11f, MantleRy = 17f, ArmLen = 96f, ArmR0 = 3f, ArmR1 = 0.7f, Curl = 1.6f,
            Skin = C(120, 70, 44), Pattern = true,
            Tex = (x, y, c) =>
            {
                float band = Mathf.Repeat((x * 0.6f + y) * 0.16f + Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 1.5f, 1f);
                return band < 0.36f ? C(246, 234, 212) : c;
            },
            Iris = C(220, 200, 120), Suckers = C(240, 220, 200), Outline = C(50, 26, 16),
        };

        /// <summary>Poulpe dumbo : manteau rond rose pâle presque translucide, deux grandes nageoires en oreilles, courts bras reliés par une toile.</summary>
        private static Octo Dumbo()
        {
            var o = new Octo
            {
                W = 150, H = 130, Mantle = new Vector2(75f, 46f), MantleRx = 22f, MantleRy = 20f, ArmLen = 40f, ArmR0 = 3.4f, Curl = 1.4f,
                Skin = C(240, 196, 196), Web = true, WebColor = C(226, 170, 176),
                Tex = (x, y, c) => Hash(x, y, 5) > 0.93f ? C(250, 226, 226) : Mathf.PerlinNoise(x * 0.12f, y * 0.12f) > 0.66f ? C(220, 160, 170) : c,
                Iris = C(30, 24, 30), Suckers = new Color(0, 0, 0, 0), Outline = C(110, 60, 70),
            };
            o.Extras = (v, k) =>
            {
                // Les oreilles : deux grandes nageoires rondes sur le haut du manteau, comme celles d'un éléphant.
                foreach (int s in new[] { -1, 1 })
                {
                    float cx = k.Mantle.x + s * (k.MantleRx + 9f), cy = k.Mantle.y - k.MantleRy * 0.45f;
                    v.Piece((x, y) => { float u = (x - cx) / 12f, w = (y - cy) / 9f; return u * u + w * w <= 1f && (x - k.Mantle.x) * s > k.MantleRx * 0.6f; },
                        C(236, 180, 186), 5f, (x, y, c) => Mathf.Sin((x - cx) * 0.9f * s + y * 0.2f) > 0.8f ? Darker(c, 0.9f) : k.Tex(x, y, c), 0.85f);
                }
            };
            return o;
        }

        // ---------- Calmars ----------

        /// <summary>
        /// Calmar de profil, en plein élan : le manteau trapu monte en diagonale vers le haut à droite, coiffé d'une large
        /// nageoire en pointe de flèche ; sous la tête au petit œil, huit bras ondulés s'ouvrent en éventail vers le bas
        /// à gauche (du bras tendu à gauche jusqu'à ceux qui tombent vers le bas à droite), dont deux tentacules à massue.
        /// </summary>
        private sealed class Sq
        {
            public int Size = 170;
            public float K = 1f;   // échelle générale du dessin
            public Color Skin, Back, Iris, Outline, Sucker;
            public Func<int, int, Color, Color> Tex;
        }

        /// <summary>Bras de calmar : il ondule et se recourbe au bout (angle en degrés, y vers le bas).</summary>
        private static List<Vector2> SquidArm(Vector2 root, float angleDeg, float len, float turn, float wave, float phase, int steps = 30)
        {
            var pts = new List<Vector2>();
            Vector2 p = root;
            float a = angleDeg * Mathf.Deg2Rad;
            for (int i = 0; i <= steps; i++)
            {
                pts.Add(p);
                float t = i / (float)steps;
                a += turn * 4f * Mathf.Pow(t, 3f) / steps + wave * Mathf.Sin(t * 9f + phase) / steps;
                p += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (len / steps) * (1f - 0.4f * t);
            }

            return pts;
        }

        /// <summary>Un tube le long d'un tracé, d'épaisseur r0 au départ à r1 au bout.</summary>
        private static Func<float, float, bool> Tube(List<Vector2> pts, float r0, float r1)
        {
            return (x, y) =>
            {
                var p = new Vector2(x, y);
                for (int i = 0; i < pts.Count - 1; i++)
                {
                    Vector2 a = pts[i], ab = pts[i + 1] - a;
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
                    float r = Mathf.Lerp(r0, r1, (i + t) / (pts.Count - 1));
                    if ((p - (a + ab * t)).sqrMagnitude <= r * r) return true;
                }

                return false;
            };
        }

        private static Color[,] Squid(Sq s)
        {
            float k = s.K;
            int size = s.Size;
            var v = new VolumeCanvas(size, size);
            float bodyAng = 35f * Mathf.Deg2Rad;
            Vector2 u = new Vector2(Mathf.Cos(bodyAng), -Mathf.Sin(bodyAng)), n = new Vector2(-u.y, u.x);   // u : vers la pointe ; n : côté ventre
            Vector2 head = new Vector2(size * 0.34f, size * 0.57f);
            Func<float, float, Vector2> local = (x, y) => { Vector2 d = new Vector2(x, y) - head; return new Vector2(Vector2.Dot(d, u), Vector2.Dot(d, n)); };
            Func<float, float, Vector2> at = (a, w) => head + u * a + n * w;

            float m0 = 6f * k, mL = 84f * k, mW = 16f * k;
            Func<float, float> mantleHalf = a =>
            {
                float t = (a - m0) / mL;
                if (t < 0f || t > 1f) return -1f;
                float w = t < 0.7f ? Mathf.Lerp(0.78f, 1f, t / 0.7f) : Mathf.Lerp(1f, 0.45f, (t - 0.7f) / 0.3f);
                return mW * w;
            };
            Color backSkin = Darker(s.Skin, 0.8f);

            // Les bras en éventail : angle à l'écran, longueur, enroulement du bout, devant ou derrière, tentacule.
            var arms = new (float ang, float len, float turn, bool front, bool tentacle)[]
            {
                (184f, 1.45f, -2.0f, false, true),   // tentacule tendu vers la gauche
                (152f, 1.2f, -1.6f, false, false),
                (120f, 1.25f, 1.8f, false, false),
                (74f, 1.45f, 2.0f, false, true),     // tentacule qui tombe vers le bas à droite
                (168f, 1.3f, -1.9f, true, false),
                (136f, 1.35f, 1.7f, true, false),
                (104f, 1.35f, -1.8f, true, false),
                (88f, 1.2f, 2.2f, true, false),
            };
            var front = new List<(List<Vector2> path, float r0)>();
            for (int i = 0; i < arms.Length; i++)
            {
                var d = arms[i];
                float spread = Mathf.InverseLerp(185f, 75f, d.ang);
                Vector2 root = at(-7f * k, Mathf.Lerp(-7f, 9f, spread) * k);
                List<Vector2> path = SquidArm(root, d.ang, 46f * k * d.len, d.turn, 1.6f, i * 1.7f);
                float r0 = (d.tentacle ? 2.4f : 3.4f) * k;
                if (d.front)
                {
                    front.Add((path, r0));
                    continue;
                }

                v.Piece(Tube(path, r0, 0.9f * k), backSkin, 2.2f * k, s.Tex, 0.85f);
                if (d.tentacle)
                {
                    Vector2 a = path[path.Count - 7], b = path[path.Count - 2];
                    v.Piece(Tube(new List<Vector2> { a, Vector2.Lerp(a, b, 0.5f), b }, 2.4f * k, 1.6f * k), backSkin, 2f * k, s.Tex, 0.85f);   // la massue
                }
            }

            // La nageoire en large pointe de flèche, au bout du manteau.
            float f0 = m0 + mL * 0.45f, f1 = m0 + mL + 14f * k;
            v.Piece((x, y) =>
            {
                Vector2 l = local(x, y);
                if (l.x < f0 || l.x > f1) return false;
                float t = (l.x - f0) / (f1 - f0);
                float half = t < 0.8f ? mW * 0.5f + 26f * k * Mathf.Pow(t / 0.8f, 2.2f) : (mW * 0.5f + 26f * k) * Mathf.Pow((1f - t) / 0.2f, 0.8f);
                return Mathf.Abs(l.y) <= half;
            }, Darker(s.Skin, 0.92f), 4f * k, s.Tex, 0.7f);

            // Le manteau trapu : dos plus sombre, taches en bandes.
            v.Piece((x, y) => { Vector2 l = local(x, y); float h = mantleHalf(l.x); return h > 0f && Mathf.Abs(l.y) <= h; },
                s.Skin, mW * 0.9f, (x, y, c) =>
                {
                    Vector2 l = local(x, y);
                    c = s.Tex(x, y, c);
                    float h = Mathf.Max(1f, mantleHalf(l.x));
                    if (l.y < -h * 0.4f) c = Color.Lerp(c, s.Back, 0.5f);
                    if (Mathf.Repeat(l.x * 0.12f, 1f) < 0.18f && l.y < h * 0.2f) c = Darker(c, 0.88f);
                    return c;
                }, 0.6f);
            // La tête, plus étroite que le manteau.
            v.Piece((x, y) =>
            {
                Vector2 l = local(x, y) - new Vector2(-1f * k, 0f);
                return (l.x / (10f * k)) * (l.x / (10f * k)) + (l.y / (12f * k)) * (l.y / (12f * k)) <= 1f;
            }, s.Skin, 7f * k, s.Tex, 0.75f);
            // Les bras de devant et leurs ventouses claires.
            foreach (var f in front)
            {
                v.Piece(Tube(f.path, f.r0, 0.9f * k), s.Skin, 2.4f * k, s.Tex, 0.8f);
                for (int j = 8; j < f.path.Count - 2; j += 4) v.Dot(Mathf.RoundToInt(f.path[j].x), Mathf.RoundToInt(f.path[j].y), s.Sucker);
            }

            // Le petit œil sombre, sur le côté de la tête.
            Vector2 eye = at(1f * k, -2f * k);
            float er = 3.4f * k;
            v.Piece(Ellipse(eye.x, eye.y, er + 1f, er + 0.8f), Darker(s.Skin, 0.75f), 1.2f);
            v.Piece(Ellipse(eye.x, eye.y, er, er * 0.9f), s.Iris, 1.5f);
            v.Dot(Mathf.RoundToInt(eye.x - er * 0.3f), Mathf.RoundToInt(eye.y - er * 0.35f), Color.white);
            return Crop(v.Finish(s.Outline, 0.6f));
        }

        /// <summary>Coupe les bords vides de la toile, avec un pixel de marge.</summary>
        private static Color[,] Crop(Color[,] p)
        {
            int w = p.GetLength(0), h = p.GetLength(1), x0 = w, x1 = -1, y0 = h, y1 = -1;
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (p[x, y].a < 0.01f) continue;
                    x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y);
                }
            }

            if (x1 < 0) return p;
            x0 = Mathf.Max(0, x0 - 1); y0 = Mathf.Max(0, y0 - 1); x1 = Mathf.Min(w - 1, x1 + 1); y1 = Mathf.Min(h - 1, y1 + 1);
            var r = new Color[x1 - x0 + 1, y1 - y0 + 1];
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++) r[x - x0, y - y0] = p[x, y];
            }

            return r;
        }

        /// <summary>Calmar veiné : rose translucide semé de chromatophores brun-rouge, dos plus foncé.</summary>
        private static Sq SquidVeined() => new Sq
        {
            Size = 170, Skin = C(226, 172, 160), Back = C(176, 92, 82), Iris = C(40, 30, 30), Outline = C(100, 50, 46), Sucker = C(246, 216, 206),
            Tex = (x, y, c) => Hash(x, y, 6) > 0.86f ? Darker(c, 0.75f) : Hash(x / 2, y / 2, 7) > 0.84f ? Color.Lerp(c, C(190, 100, 90), 0.5f) : c,
        };

        /// <summary>Calmar luciole : petit, bleu-noir, constellé de points lumineux bleu vif.</summary>
        private static Sq SquidFirefly() => new Sq
        {
            Size = 120, K = 0.7f, Skin = C(52, 62, 104), Back = C(28, 32, 64), Iris = C(10, 10, 20), Outline = C(10, 14, 30), Sucker = C(150, 230, 255),
            Tex = (x, y, c) => Hash(x, y, 8) > 0.9f ? C(120, 220, 255) : Hash(x, y, 9) > 0.97f ? C(220, 250, 255) : c,
        };

        /// <summary>Encornet géant : grand calmar rouge sombre marbré de clair.</summary>
        private static Sq SquidGiant() => new Sq
        {
            Size = 220, K = 1.3f, Skin = C(180, 50, 44), Back = C(116, 24, 24), Iris = C(20, 10, 10), Outline = C(50, 10, 10), Sucker = C(230, 150, 130),
            Tex = (x, y, c) => Mathf.PerlinNoise(x * 0.12f, y * 0.12f) > 0.66f ? Color.Lerp(c, C(214, 90, 74), 0.5f) : Hash(x, y, 10) > 0.93f ? Darker(c, 0.8f) : c,
        };

        // ---------- Seiches ----------

        private sealed class Cu
        {
            public float Scale = 1f, Stubby = 1f;
            public Color Skin, Fin;
            public Func<int, int, Color, Color> Tex;
            public Color Iris = new Color(0.93f, 0.81f, 0.43f), Outline = new Color(0.2f, 0.09f, 0.12f);
        }

        /// <summary>
        /// Seiche de profil en pleine nage, tête à droite : le manteau d'un seul tenant avec la tête, large devant et
        /// resserré à l'arrière ; la nageoire claire et ondulée qui en fait tout le tour ; le gros œil doré à pupille en W ;
        /// les huit bras serrés en pointe vers l'avant.
        /// </summary>
        private static Color[,] Cuttle(Cu s)
        {
            float k = s.Scale, len = s.Stubby;
            var v = new VolumeCanvas(Mathf.RoundToInt(200f * k * (0.3f + 0.7f * len)), Mathf.RoundToInt(100f * k));
            float shift = 200f * (1f - len) * 0.7f;   // une seiche trapue est plus courte : tout glisse vers la gauche
            Vector2 P(float x, float y) => new Vector2((x - shift) * k, y * k);
            Vector2 m = P(84f + (1f - len) * 30f, 50f);
            float rx = 50f * len * k, ry = 20f * k;

            // La nageoire, un peu plus grande que le manteau, au bord ondulé et rayé de fines nervures.
            v.Piece(Mantle(m, rx + 8f * k, ry + 8f * k, 0.06f), s.Fin, 3f * k,
                (x, y, c) => Mathf.Repeat(x * 0.25f / k, 1f) < 0.2f ? Color.Lerp(c, s.Outline, 0.15f) : c, 0.8f);

            // Les bras, en bouquet pointé vers l'avant.
            Vector2 root = P(146f, 56f);
            for (int i = 0; i < 8; i++)
            {
                float o = (i - 3.5f) / 3.5f;
                List<Vector2> pts = CuttleArm(root + new Vector2(0f, o * 6.4f * k), 10f + o * 9f, 52f * k * (0.85f + 0.15f * (1f - Mathf.Abs(o))), -o * 0.5f, i);
                Color c = Mathf.Abs(o) > 0.6f ? Color.Lerp(s.Skin, Color.black, 0.12f) : s.Skin;
                TaperedTube(v, pts, 4f * k, 0.7f, c, s.Tex, 3.2f * k);
            }

            Vector2 head = P(136f, 52f);
            v.Piece(Union(Mantle(m, rx, ry, 0f), Ellipse(head.x, head.y, 17f * k, 16f * k)), s.Skin, 18f * k, s.Tex, 0.55f);
            CuttleEye(v, P(140f, 46f), 6.5f * k, s);
            return v.Finish(s.Outline, 0.55f);
        }

        /// <summary>Le manteau vu de profil : une ellipse qui se resserre vers l'arrière, au bord éventuellement ondulé.</summary>
        private static Func<float, float, bool> Mantle(Vector2 m, float rx, float ry, float wobble) => (x, y) =>
        {
            float u = (x - m.x) / rx, w = (y - m.y) / ry;
            if (u < 0.2f) w /= Mathf.Lerp(1f, 0.72f, Mathf.Clamp01((0.2f - u) / 1.2f));
            return u * u + w * w <= 1f + Mathf.Sin(u * 16f) * wobble;
        };

        private static List<Vector2> CuttleArm(Vector2 root, float angleDeg, float len, float turn, int seed)
        {
            const int steps = 24;
            float a = angleDeg * Mathf.Deg2Rad;
            Vector2 p = root;
            var pts = new List<Vector2> { p };
            for (int i = 0; i < steps; i++)
            {
                float t = i / (float)steps;
                a += turn * (0.006f + Mathf.Pow(Mathf.Max(0f, t - 0.4f), 1.2f) * 1.05f) + Mathf.Sin(t * 8f + seed) * 0.02f;
                p += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (len / steps) * Mathf.Lerp(1.15f, 0.85f, t);
                pts.Add(p);
            }

            return pts;
        }

        /// <summary>L'œil de seiche : paupière claire, iris doré, pupille sombre en W, un reflet.</summary>
        private static void CuttleEye(VolumeCanvas v, Vector2 at, float r, Cu s)
        {
            v.Piece(Ellipse(at.x, at.y, r * 1.25f, r), Color.Lerp(s.Skin, Color.white, 0.25f), r * 0.8f, null, 0.85f);
            v.Piece(Ellipse(at.x, at.y, r, r * 0.82f), s.Iris, r * 0.7f);
            var w = new List<Vector2>();
            Vector2[] ctrl =
            {
                at + new Vector2(-r * 0.7f, -r * 0.25f), at + new Vector2(-r * 0.35f, r * 0.35f), at + new Vector2(0f, -r * 0.05f),
                at + new Vector2(r * 0.35f, r * 0.35f), at + new Vector2(r * 0.7f, -r * 0.25f),
            };
            for (int i = 0; i < ctrl.Length - 1; i++)
                for (int j = 0; j < 5; j++) w.Add(Vector2.Lerp(ctrl[i], ctrl[i + 1], j / 5f));
            w.Add(ctrl[ctrl.Length - 1]);
            TaperedTube(v, w, Mathf.Max(0.8f, r * 0.2f), Mathf.Max(0.7f, r * 0.18f), C(20, 12, 16), null, 0.6f);
            v.Dot(Mathf.RoundToInt(at.x - r * 0.5f), Mathf.RoundToInt(at.y - r * 0.55f), Color.white);
        }

        /// <summary>Seiche à larges bras : brun marbré de blanc, fines rayures zébrées sur le dos.</summary>
        private static Cu CuttleBroadclub() => new Cu
        {
            Scale = 0.9f, Skin = C(150, 120, 90), Fin = C(214, 202, 178),
            Tex = (x, y, c) => Mathf.PerlinNoise(x * 0.15f, y * 0.15f) > 0.62f ? C(232, 222, 200) : Mathf.Sin(y * 0.9f + x * 0.2f) > 0.8f ? C(96, 74, 54) : c,
        };

        /// <summary>Seiche pharaon : bandes ondulées et marbrées brun pourpre en travers du dos crème.</summary>
        private static Cu CuttlePharaoh() => new Cu
        {
            Skin = C(214, 190, 160), Fin = C(206, 186, 214),
            Tex = (x, y, c) =>
            {
                float w = Mathf.Sin(x * 0.36f + Mathf.PerlinNoise(x * 0.06f, y * 0.09f) * 5f + y * 0.08f);
                Color o = w > 0.45f ? Color.Lerp(c, C(122, 70, 92), 0.75f) : w > 0.2f ? Color.Lerp(c, C(122, 70, 92), 0.35f) : c;
                return Mathf.PerlinNoise(x * 0.3f + 9f, y * 0.3f) > 0.7f ? Color.Lerp(o, Color.white, 0.25f) : o;
            },
        };

        /// <summary>Seiche flamboyante : petite et trapue, brun pourpre sombre, plaques blanches, bordure jaune et rouge.</summary>
        private static Cu CuttleFlamboyant() => new Cu
        {
            Scale = 0.62f, Stubby = 0.78f, Skin = C(86, 42, 62), Fin = C(250, 210, 60),
            Tex = (x, y, c) => Mathf.PerlinNoise(x * 0.2f, y * 0.2f) > 0.64f ? C(240, 236, 226) : Mathf.PerlinNoise(x * 0.3f + 5f, y * 0.3f) > 0.66f ? C(220, 60, 70) : c,
            Iris = C(250, 210, 80), Outline = C(30, 14, 22),
        };

        /// <summary>Seiche trapue : petite, brun chaud, semée de petites taches blanches.</summary>
        private static Cu CuttleStumpy() => new Cu
        {
            Scale = 0.56f, Stubby = 0.82f, Skin = C(150, 100, 66), Fin = C(200, 166, 126),
            Tex = (x, y, c) => Hash(x / 2, y / 2, 11) > 0.84f ? C(240, 230, 214) : c,
        };

        // ---------- Nautile (de profil) ----------

        /// <summary>
        /// Nautile de profil, tourné vers la droite (d'après une vraie photo) : la grosse coquille enroulée, rayée en haut et
        /// à l'arrière de flammes brun-rouge ondulées qui partent de l'ombilic, blanche en bas ; à l'ouverture, le capuchon
        /// pointu vers l'avant, beige-brun couvert d'un réseau de points blancs ; dessous, les gaines blanches des tentacules
        /// empilées en lobes et les fins tentacules qui dépassent ; le petit œil sombre à la jonction capuchon-coquille.
        /// (Dessiné ouverture à gauche, puis retourné.)
        /// </summary>
        private static Color[,] Nautilus()
        {
            var v = new VolumeCanvas(140, 104);
            var c = new Vector2(92f, 48f);
            // Le contour suit une spirale logarithmique : très large à l'ouverture, il se resserre en tournant.
            float lip = 165f * Mathf.Deg2Rad, rMax = 46f, shrink = Mathf.Log(3.2f);
            Func<float, float, float> turn = (x, y) => Mathf.Repeat(Mathf.Atan2(y - c.y, x - c.x) - lip, Mathf.PI * 2f) / (Mathf.PI * 2f);
            Func<float, float, float> edge = (x, y) => rMax * Mathf.Exp(-shrink * turn(x, y));

            // La coquille.
            v.Piece((x, y) => Vector2.Distance(new Vector2(x, y), c) <= edge(x, y), C(246, 240, 230), 18f, (x, y, col) =>
            {
                float t = turn(x, y), r = Vector2.Distance(new Vector2(x, y), c), a = Mathf.Atan2(y - c.y, x - c.x);
                // Flammes brun-rouge, ondulées, rayonnant de l'ombilic ; elles couvrent le haut et l'arrière, pas le bas ni l'ouverture.
                bool upper = Mathf.Sin(a) < 0.35f;
                float flame = Mathf.Sin(a * 14f + Mathf.Log(Mathf.Max(1f, r)) * 5f + Mathf.Sin(r * 0.35f) * 0.8f);
                if (t > 0.18f && upper && flame > 0.15f && r > 6f)
                {
                    return Color.Lerp(C(160, 52, 30), C(200, 90, 50), Mathf.PerlinNoise(x * 0.2f, y * 0.2f));
                }

                return Hash(x, y, 13) > 0.95f ? Darker(col, 0.94f) : col;
            });
            v.Piece(Ellipse(c.x - 1f, c.y + 1f, 4f, 4f), C(110, 60, 40), 3f);   // l'ombilic

            // Le corps, clair, qui remplit toute l'ouverture : pas de vide entre la coquille et les tentacules.
            v.Piece(Union(Taper(new Vector2(74f, 54f), new Vector2(50f, 64f), 7f, 9f), Ellipse(56f, 66f, 11f, 9f)), C(232, 224, 212), 6f,
                (x, y, col) => Hash(x, y, 16) > 0.9f ? Darker(col, 0.92f) : col, 0.7f);

            // Les gaines blanches des tentacules, qui sortent du corps et s'empilent sous le capuchon, et les fins
            // tentacules qui dépassent au bout.
            for (int i = 0; i < 4; i++)
            {
                var from = new Vector2(62f - i * 1.5f, 57f + i * 4.6f);
                var to = new Vector2(28f + i * 4f, 62f + i * 5.5f);
                for (int k = 0; k < 3; k++)
                {
                    var tip = to + new Vector2(-8f - k * 3f - Hash(i, k, 3) * 4f, -2f + k * 2.5f);
                    v.Piece(Capsule(to.x, to.y, tip.x, tip.y, 0.7f), C(236, 222, 196), 1f, null, 0.85f, 0.85f);
                }

                v.Piece(Taper(from, to, 4.6f, 2f), C(240, 236, 228), 3f, (x, y, col) => (x + i) % 5 == 0 ? Darker(col, 0.9f) : col, 0.8f);
            }

            // Le capuchon : pointu vers l'avant, beige-brun, couvert d'un réseau serré de points blancs.
            v.Piece(Union(Taper(new Vector2(66f, 46f), new Vector2(22f, 56f), 11f, 2.5f), Ellipse(66f, 46f, 10f, 11f)), C(186, 130, 70), 7f, (x, y, col) =>
            {
                // Points blancs irréguliers, plus serrés vers le bout ; quelques taches plus sombres.
                float density = Mathf.Lerp(0.55f, 0.35f, Mathf.InverseLerp(66f, 22f, x));
                if (Hash(x, y, 15) > density + 0.2f && Hash(x + 1, y, 15) < 0.9f) return C(250, 244, 230);
                return Mathf.PerlinNoise(x * 0.25f, y * 0.25f) > 0.66f ? C(140, 90, 50) : col;
            });
            // L'œil, petit et sombre, à la jonction entre le capuchon et la coquille.
            v.Piece(Ellipse(72f, 53f, 3.4f, 3.2f), C(28, 22, 22), 2f);
            v.Dot(71, 52, new Color(0.8f, 0.8f, 0.8f));

            // Retourné : l'ouverture et le capuchon à droite, comme sur la photo.
            Color[,] p = v.Finish(C(90, 50, 34), 0.5f);
            int w = p.GetLength(0), h = p.GetLength(1);
            var flipped = new Color[w, h];
            for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) flipped[w - 1 - x, y] = p[x, y];
            return flipped;
        }
    }
}
