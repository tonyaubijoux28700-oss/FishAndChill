using System;
using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le deuxième lot de bêtes de l'épuisette : crevettes de récif, méduses, nudibranches, magnapinna, hippocampes,
    /// axolotl. En volume, d'après les vraies espèces ; dessins originaux.
    /// </summary>
    public static class MoreNetArt
    {
        public static bool TryGet(string id, out Color[,] pixels)
        {
            pixels = id switch
            {
                "hymenocera-picta" => Harlequin(),
                "alpheus-bellulus" => PistolShrimp(),
                "zenopontonia-rex" => EmperorShrimp(),
                "lysmata-debelius" => FireShrimp(),
                "gnathophyllum-americanum" => BumblebeeShrimp(),
                "chironex-fleckeri" => BoxJelly(),
                "stygiomedusa-gigantea" => PhantomJelly(),
                "cyanea-capillata" => LionsMane(),
                "phacellophora-camtschatica" => EggYolkJelly(),
                "atolla-wyvillei" => Atolla(),
                "okenia-rosacea" => HopkinsRose(),
                "hermissenda-opalescens" => Opalescent(),
                "jorunna-parva" => SeaBunny(),
                "magnapinna-pacifica" => Magnapinna(),
                "hippocampus-bargibanti" => PygmySeahorse(),
                "ambystoma-mexicanum" => Axolotl(),
                "phycodurus-eques" => LeafyDragon(),
                _ => null,
            };
            return pixels != null;
        }

        private static Color C(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);

        private static float Hash(int x, int y, int seed = 0)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2246822519);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        // ---------- Outils ----------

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

        /// <summary>Ellipse tournée de <paramref name="deg"/> degrés.</summary>
        private static Func<float, float, bool> Leaf(float cx, float cy, float rx, float ry, float deg)
        {
            float a = deg * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
            return (x, y) =>
            {
                float dx = x - cx, dy = y - cy;
                float u = (dx * cs + dy * sn) / rx, w = (-dx * sn + dy * cs) / ry;
                return u * u + w * w <= 1f;
            };
        }

        /// <summary>Courbe lissée passant par les points donnés (Catmull-Rom), échantillonnée finement.</summary>
        private static List<Vector2> Curve(params Vector2[] pts)
        {
            var list = new List<Vector2>();
            for (int i = 0; i < pts.Length - 1; i++)
            {
                Vector2 a = pts[Mathf.Max(0, i - 1)], b = pts[i], c = pts[i + 1], d = pts[Mathf.Min(pts.Length - 1, i + 2)];
                for (int k = 0; k < 12; k++)
                {
                    float t = k / 12f, t2 = t * t, t3 = t2 * t;
                    list.Add(0.5f * (2f * b + (-a + c) * t + (2f * a - 5f * b + 4f * c - d) * t2 + (-a + 3f * b - 3f * c + d) * t3));
                }
            }

            list.Add(pts[pts.Length - 1]);
            return list;
        }

        /// <summary>Un fil d'un pixel le long d'une courbe, d'une couleur à l'autre.</summary>
        private static void Thread(VolumeCanvas v, Color from, Color to, params Vector2[] pts)
        {
            List<Vector2> line = Curve(pts);
            for (int i = 0; i < line.Count - 1; i++)
            {
                float len = Vector2.Distance(line[i], line[i + 1]);
                for (float s = 0f; s < len; s += 0.5f)
                {
                    Vector2 q = Vector2.Lerp(line[i], line[i + 1], s / Mathf.Max(0.001f, len));
                    v.Dot(Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), Color.Lerp(from, to, i / (float)line.Count));
                }
            }
        }

        /// <summary>Un membre en tube le long d'une courbe, d'épaisseur r0 à r1.</summary>
        private static void Limb(VolumeCanvas v, float r0, float r1, Color color, Func<int, int, Color, Color> tex, float shadow, params Vector2[] pts)
        {
            List<Vector2> line = Curve(pts);
            for (int i = 0; i < line.Count - 1; i += 2)
            {
                int j = Mathf.Min(line.Count - 1, i + 2);
                float r = Mathf.Lerp(r0, r1, i / (float)(line.Count - 1));
                v.Piece(Capsule(line[i].x, line[i].y, line[j].x, line[j].y, r), color, Mathf.Max(0.8f, r), tex, shadow, 0.6f);
            }
        }

        /// <summary>Un tentacule qui pend et ondule doucement.</summary>
        private static void Strand(VolumeCanvas v, Vector2 root, float len, float r, Color color, float phase, float sway = 3f, float drift = 0f)
        {
            Vector2 p = root;
            int steps = Mathf.Max(4, (int)(len / 4f));
            for (int k = 0; k < steps; k++)
            {
                float t = (k + 1f) / steps;
                var q = new Vector2(root.x + Mathf.Sin(t * 6f + phase) * sway * t + drift * t, root.y + len * t);
                v.Piece(Capsule(p.x, p.y, q.x, q.y, Mathf.Lerp(r, r * 0.55f, t)), color, 1f, null, 0.92f, 0.75f);
                p = q;
            }
        }

        /// <summary>Un fil de tentacule fin, d'un pixel.</summary>
        private static void Hair(VolumeCanvas v, Vector2 root, float len, Color color, float phase, float sway, float drift = 0f)
        {
            for (float t = 0f; t <= 1f; t += 0.5f / len)
            {
                float x = root.x + Mathf.Sin(t * 5f + phase) * sway * t + drift * t * t;
                v.Dot(Mathf.RoundToInt(x), Mathf.RoundToInt(root.y + len * t), Color.Lerp(color, Darker(color, 0.8f), t));
            }
        }

        /// <summary>Ombrelle de méduse de profil : un dôme au bord festonné.</summary>
        private static Func<float, float, bool> Bell(float cx, float top, float rx, float height, int lappets, float flat = 1f)
            => (x, y) =>
            {
                float u = (x - cx) / rx;
                if (Mathf.Abs(u) > 1f) return false;
                float rim = top + height + Mathf.Abs(Mathf.Sin(u * lappets * Mathf.PI * 0.5f)) * 2.5f;
                return y >= top + height * (1f - Mathf.Pow(1f - u * u, 0.5f * flat)) && y <= rim;
            };

        // =====================================================================
        // Crevettes : de profil, tête à droite
        // =====================================================================

        private sealed class Shrimp
        {
            public int W = 132, H = 88;
            public Color Body, Light, Leg, Antenna, Outline;
            public Color Eye = new Color(0.08f, 0.06f, 0.07f);
            public Func<int, int, Color, Color> Tex;
            public float Arch = 12f, Thick = 1f, LegLen = 16f, Shift;
            public bool HiddenEye;
            public Action<VolumeCanvas> Behind, Front;
        }

        /// <summary>
        /// Une crevette posée : éventail de la queue à gauche, abdomen en six anneaux arqués, carapace, rostre, œil, pattes
        /// de marche sous la carapace, antennes. Les pinces et les décors se posent dans <see cref="Shrimp.Behind"/> /
        /// <see cref="Shrimp.Front"/>.
        /// </summary>
        private static Color[,] DrawShrimp(Shrimp s)
        {
            var v = new VolumeCanvas(s.W, s.H);
            float o = s.Shift;
            s.Behind?.Invoke(v);
            // Les antennes longues, qui partent en arc au-dessus du dos.
            Thread(v, s.Antenna, Darker(s.Antenna, 0.85f), new Vector2(98f + o, 40f), new Vector2(110f + o, 22f), new Vector2(96f + o, 8f), new Vector2(60f + o, 6f), new Vector2(26f + o, 16f));
            Thread(v, s.Antenna, Darker(s.Antenna, 0.85f), new Vector2(100f + o, 41f), new Vector2(118f + o, 28f), new Vector2(124f + o, 12f));
            // Pattes de marche, fines, sous la carapace ; pléopodes sous l'abdomen.
            for (int i = 0; i < 5; i++)
            {
                float x = 70f + o + i * 5.5f;
                Limb(v, 1.2f, 0.7f, s.Leg, null, 0.9f, new Vector2(x, 50f), new Vector2(x + 3f, 50f + s.LegLen * 0.5f), new Vector2(x - 1f, 50f + s.LegLen));
            }

            for (int i = 0; i < 4; i++)
            {
                float x = 34f + o + i * 8f;
                Limb(v, 1.4f, 0.8f, Color.Lerp(s.Leg, s.Body, 0.4f), null, 0.9f, new Vector2(x, 52f - Mathf.Sin(i / 4f * Mathf.PI) * s.Arch * 0.4f), new Vector2(x - 3f, 60f), new Vector2(x - 5f, 64f));
            }

            // L'éventail de la queue : trois lames.
            foreach (float deg in new[] { 200f, 180f, 160f })
            {
                float a = deg * Mathf.Deg2Rad;
                var tip = new Vector2(24f + o + Mathf.Cos(a) * 14f, 54f + Mathf.Sin(a) * 9f + (deg == 180f ? 0f : 3f));
                v.Piece(Leaf((24f + o + tip.x) * 0.5f, (54f + tip.y) * 0.5f, 9f, 4.4f * s.Thick, deg), Color.Lerp(s.Body, s.Light, 0.2f), 2.5f, s.Tex, 0.85f);
            }

            // L'abdomen : six anneaux qui se recouvrent, de la queue vers la carapace.
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f;
                float cx = 28f + o + t * 42f, cy = 54f - Mathf.Sin(t * Mathf.PI * 0.85f) * s.Arch;
                float ry = (6f + t * 5f) * s.Thick, rx = 6.6f + t * 1.6f;
                v.Piece(Ellipse(cx, cy, rx, ry), s.Body, ry * 0.8f, (x, y, c) =>
                {
                    Color k = s.Tex != null ? s.Tex(x, y, c) : c;
                    if (y < cy - ry * 0.55f) k = Color.Lerp(k, s.Light, 0.25f);
                    if (x > cx + rx * 0.72f) k = Darker(k, 0.86f);   // le bord de l'anneau, dans l'ombre du suivant
                    return k;
                }, 0.8f);
            }

            // La carapace et le rostre.
            v.Piece(Union(Ellipse(84f + o, 42f, 19f, 12.5f * s.Thick), Ellipse(96f + o, 41f, 9f, 8.5f * s.Thick)), s.Body, 9f, (x, y, c) =>
            {
                Color k = s.Tex != null ? s.Tex(x, y, c) : c;
                if (y < 36) k = Color.Lerp(k, s.Light, 0.22f);
                return Hash(x, y, 21) > 0.93f ? Darker(k, 0.9f) : k;
            });
            v.Piece(Taper(new Vector2(100f + o, 37f), new Vector2(116f + o, 33f), 2.4f, 0.6f), Color.Lerp(s.Body, s.Light, 0.3f), 1.5f, s.Tex);
            if (!s.HiddenEye)
            {
                v.Piece(Capsule(98f + o, 38f, 102f + o, 34f, 2.2f), s.Body, 2f, s.Tex);
                v.Piece(Ellipse(103f + o, 33f, 3.4f, 3.2f), s.Eye, 2.5f);
                v.Dot(Mathf.RoundToInt(102f + o), 32, C(246, 246, 250));
            }

            s.Front?.Invoke(v);
            return v.Finish(s.Outline, 0.5f);
        }

        /// <summary>Crevette arlequin : blanc crème à grandes taches roses cerclées de bleu, pinces et antennules en larges pétales.</summary>
        private static Color[,] Harlequin()
        {
            Color cream = C(246, 240, 228), pink = C(236, 112, 150), blue = C(84, 92, 196);
            Func<int, int, Color, Color> spots = (x, y, c) =>
            {
                float n = Mathf.PerlinNoise(x * 0.13f + 4f, y * 0.13f + 9f);
                if (n > 0.66f) return Color.Lerp(pink, C(250, 160, 190), Hash(x, y, 3) * 0.4f);
                if (n > 0.6f) return blue;
                return Hash(x, y, 4) > 0.94f ? C(250, 230, 236) : c;
            };
            var s = new Shrimp { Body = cream, Light = C(255, 252, 246), Leg = C(240, 224, 220), Antenna = C(232, 214, 210), Outline = C(80, 50, 90), Tex = spots, Arch = 10f, Thick = 1.05f };
            s.Front = v =>
            {
                // Les antennules en pétales, dressées au-dessus de la tête.
                v.Piece(Leaf(108f, 20f, 9f, 3.6f, -60f), cream, 2f, spots, 0.85f);
                v.Piece(Leaf(114f, 22f, 8f, 3.2f, -30f), cream, 2f, spots, 0.85f);
                // Les deux grandes pinces plates, en feuilles, tendues devant et vers le bas.
                Limb(v, 2f, 2f, cream, spots, 0.85f, new Vector2(90f, 50f), new Vector2(96f, 60f), new Vector2(102f, 62f));
                v.Piece(Leaf(112f, 64f, 13f, 7.5f, -12f), cream, 4f, spots, 0.75f);
                v.Piece(Leaf(122f, 58f, 7f, 2.6f, -32f), cream, 2f, spots, 0.85f);
                Limb(v, 1.8f, 1.8f, Darker(cream, 0.9f), spots, 0.85f, new Vector2(84f, 50f), new Vector2(86f, 62f), new Vector2(92f, 70f));
                v.Piece(Leaf(102f, 74f, 12f, 6.5f, -6f), Darker(cream, 0.94f), 4f, spots, 0.75f);
            };
            return DrawShrimp(s);
        }

        /// <summary>Crevette-pistolet tigrée : brun orangé zébré de selles sombres et de traits blancs, une pince énorme devant, yeux sous la carapace.</summary>
        private static Color[,] PistolShrimp()
        {
            Color tan = C(214, 150, 88), dark = C(110, 58, 40), white = C(250, 236, 214);
            Func<int, int, Color, Color> tiger = (x, y, c) =>
            {
                float n = Mathf.Sin(x * 0.42f + Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 5f);
                if (n > 0.55f) return Color.Lerp(dark, C(140, 70, 44), Hash(x, y, 2) * 0.5f);
                if (n < -0.9f) return white;
                return Hash(x, y, 5) > 0.92f ? C(236, 180, 120) : c;
            };
            var s = new Shrimp { Body = tan, Light = C(240, 196, 140), Leg = C(232, 190, 150), Antenna = C(214, 160, 120), Outline = C(70, 34, 20), Tex = tiger, Arch = 8f, Thick = 1.1f, HiddenEye = true, LegLen = 12f, Shift = -8f };
            s.Front = v =>
            {
                // Les yeux, petits points sous le capuchon de la carapace.
                v.Piece(Ellipse(94f, 38f, 2.2f, 2f), C(30, 20, 18), 1f);
                // La pince-pistolet : bras court, paume énorme et lisse, doigt mobile replié, bout blanc.
                Limb(v, 3f, 3.2f, tan, tiger, 0.8f, new Vector2(82f, 50f), new Vector2(92f, 58f), new Vector2(100f, 58f));
                v.Piece(Union(Ellipse(112f, 56f, 15f, 10f), Ellipse(124f, 54f, 6f, 6f)), C(226, 160, 96), 7f, (x, y, c) =>
                {
                    Color k = Mathf.PerlinNoise(x * 0.16f, y * 0.16f) > 0.62f ? C(170, 96, 56) : c;
                    return y < 51 ? Color.Lerp(k, C(250, 210, 160), 0.3f) : k;
                }, 0.7f);
                v.Piece(Leaf(122f, 46f, 7f, 3f, -20f), C(240, 214, 180), 2f, null, 0.8f);   // le doigt qui claque
                v.Piece(Ellipse(129f, 54f, 2.6f, 3f), white, 1.5f);
                // La petite pince, derrière.
                Limb(v, 1.6f, 1.2f, Darker(tan, 0.9f), tiger, 0.85f, new Vector2(78f, 52f), new Vector2(82f, 64f), new Vector2(92f, 70f));
                v.Piece(Leaf(96f, 71f, 5f, 2f, 10f), Darker(tan, 0.9f), 1.5f, tiger);
            };
            return DrawShrimp(s);
        }

        /// <summary>Crevette empereur : trapue, rouge orangé tachée de blanc, longues pinces violacées au bout blanc.</summary>
        private static Color[,] EmperorShrimp()
        {
            Color orange = C(236, 104, 52), white = C(250, 240, 232), violet = C(170, 84, 150);
            Func<int, int, Color, Color> patches = (x, y, c) =>
            {
                float n = Mathf.PerlinNoise(x * 0.11f + 2f, y * 0.11f + 5f);
                if (n > 0.64f) return Color.Lerp(white, C(252, 220, 200), Hash(x, y, 2) * 0.5f);
                return Hash(x, y, 3) > 0.9f ? C(250, 150, 90) : c;
            };
            var s = new Shrimp { Body = orange, Light = C(252, 160, 100), Leg = C(240, 150, 120), Antenna = C(236, 130, 90), Outline = C(90, 26, 20), Tex = patches, Arch = 13f, Thick = 1.15f, LegLen = 13f };
            s.Front = v =>
            {
                foreach (int k in new[] { 0, 1 })
                {
                    Color arm = k == 0 ? violet : Darker(violet, 0.85f);
                    float dy = k * 9f;
                    Limb(v, 2.2f, 2.6f, arm, null, 0.85f, new Vector2(86f - k * 4f, 50f), new Vector2(98f, 60f + dy), new Vector2(110f, 58f + dy));
                    v.Piece(Taper(new Vector2(110f, 58f + dy), new Vector2(124f, 52f + dy), 3.4f, 1.4f), arm, 2.5f, (x, y, c) => x > 119 ? white : c, 0.8f);
                    v.Piece(Taper(new Vector2(112f, 60f + dy), new Vector2(124f, 58f + dy), 1.6f, 0.8f), white, 1f);
                }
            };
            return DrawShrimp(s);
        }

        /// <summary>Crevette cardinale : rouge sang semé de points blancs, longues pattes et antennes blanches.</summary>
        private static Color[,] FireShrimp()
        {
            Color red = C(196, 22, 34), white = C(250, 250, 250);
            Func<int, int, Color, Color> dots = (x, y, c) =>
            {
                if (Hash(x / 2, y / 2, 7) > 0.9f && Hash(x, y, 8) > 0.3f) return white;
                return Mathf.PerlinNoise(x * 0.12f, y * 0.12f) > 0.62f ? C(220, 40, 46) : c;
            };
            var s = new Shrimp { Body = red, Light = C(236, 70, 70), Leg = white, Antenna = white, Outline = C(70, 6, 14), Tex = dots, Arch = 12f, LegLen = 22f };
            s.Behind = v =>
            {
                // Les grandes antennes blanches tendues vers l'avant, derrière tout.
                Thread(v, white, C(220, 220, 228), new Vector2(100f, 40f), new Vector2(118f, 34f), new Vector2(130f, 40f));
                Thread(v, white, C(220, 220, 228), new Vector2(100f, 41f), new Vector2(120f, 46f), new Vector2(131f, 56f));
            };
            s.Front = v =>
            {
                // Petites pinces blanches.
                Limb(v, 1.4f, 1.1f, white, null, 0.85f, new Vector2(88f, 50f), new Vector2(100f, 60f), new Vector2(112f, 62f));
                v.Piece(Leaf(115f, 61f, 4f, 1.8f, -10f), white, 1.5f);
            };
            return DrawShrimp(s);
        }

        /// <summary>Crevette bourdon : petite et bossue, brun noir cerclé de fines bandes jaune crème, points orange, pattes blanches au bout bleu.</summary>
        private static Color[,] BumblebeeShrimp()
        {
            Color black = C(46, 34, 30), yellow = C(244, 214, 110);
            Func<int, int, Color, Color> bands = (x, y, c) =>
            {
                float b = Mathf.Repeat(x * 0.125f + y * 0.03f, 1f);
                if (b < 0.3f) return Color.Lerp(yellow, C(250, 236, 170), Hash(x, y, 2) * 0.5f);
                return Hash(x / 2, y / 2, 9) > 0.92f ? C(236, 120, 50) : c;
            };
            var s = new Shrimp { Body = black, Light = C(90, 70, 60), Leg = C(240, 232, 214), Antenna = C(220, 190, 120), Outline = C(20, 14, 12), Tex = bands, Arch = 18f, Thick = 1.25f, LegLen = 12f };
            s.Front = v =>
            {
                for (int i = 0; i < 5; i++) v.Dot(72 + i * 6, 50 + 12, C(80, 130, 230));   // le bout bleu des pattes
                Limb(v, 2.2f, 2.4f, black, bands, 0.85f, new Vector2(88f, 50f), new Vector2(98f, 58f), new Vector2(108f, 58f));
                v.Piece(Leaf(114f, 57f, 7f, 4f, -10f), black, 3f, bands, 0.8f);
            };
            return DrawShrimp(s);
        }

        // =====================================================================
        // Méduses
        // =====================================================================

        /// <summary>Méduse-boîte : cloche cubique transparente bleutée, quatre coins d'où pendent des faisceaux de longs tentacules pâles.</summary>
        private static Color[,] BoxJelly()
        {
            var v = new VolumeCanvas(110, 170);
            Color glass = C(190, 220, 236), line = C(150, 190, 214);
            // Les coins de derrière, plus sombres, puis ceux de devant.
            foreach (var corner in new[] { (40f, 0.8f), (70f, 0.8f), (28f, 1f), (82f, 1f) })
            {
                float x = corner.Item1;
                Color c = Darker(C(200, 226, 240), corner.Item2);
                v.Piece(Capsule(x, 50f, x + (x < 55f ? -2f : 2f), 58f, 2.4f), c, 2f, null, 0.9f);   // le pédalium
                for (int k = 0; k < 3; k++) Hair(v, new Vector2(x - 2f + k * 2f, 58f), 70f + Hash((int)x, k, 3) * 40f, c, k * 1.7f + x * 0.3f, 6f + k * 2f, (x - 55f) * 0.25f + (k - 1) * 6f);
            }

            // La cloche : un cube aux angles arrondis, translucide, arêtes plus claires.
            v.Piece((x, y) =>
            {
                float u = (x - 55f) / 28f;
                if (Mathf.Abs(u) > 1f || y > 54f) return false;
                float top = 14f + 14f * Mathf.Pow(Mathf.Abs(u), 2.2f);
                return y >= top && y <= 54f - Mathf.Pow(Mathf.Abs(u), 6f) * 4f;
            }, glass, 8f, (x, y, c) =>
            {
                if (Mathf.Abs(x - 40) < 1 || Mathf.Abs(x - 70) < 1) return line;   // les arêtes du cube
                if (y > 50) return Color.Lerp(c, C(236, 246, 250), 0.5f);          // le voile du bord
                return Hash(x, y, 4) > 0.94f ? C(236, 246, 252) : c;
            }, 0.9f, 0.6f);
            // L'estomac qui pend au milieu, et les petits yeux sur les faces.
            v.Piece(Capsule(55f, 28f, 55f, 48f, 3f), C(214, 226, 230), 2f, null, 0.95f);
            foreach (float x in new[] { 40f, 70f }) v.Piece(Ellipse(x, 44f, 1.4f, 1.4f), C(90, 70, 50), 1f);
            return v.Finish(C(80, 120, 150), 0.35f);
        }

        /// <summary>Méduse fantôme géante : large ombrelle rouge brun très sombre, quatre immenses bras en rubans qui ondulent.</summary>
        private static Color[,] PhantomJelly()
        {
            var v = new VolumeCanvas(130, 190);
            Color maroon = C(110, 34, 40), deep = C(70, 20, 30);
            for (int i = 0; i < 4; i++)
            {
                float x0 = 42f + i * 15f, phase = i * 1.7f;
                var pts = new List<Vector2>();
                for (int k = 0; k <= 10; k++) pts.Add(new Vector2(x0 + Mathf.Sin(k * 0.8f + phase) * (4f + k * 1.6f) + (i - 1.5f) * k * 1.4f, 46f + k * 13.5f));
                Color c = i % 2 == 0 ? maroon : Darker(maroon, 0.85f);
                Limb(v, 6f, 3f, c, (x, y, k) => Mathf.Sin(y * 0.4f + x * 0.2f) > 0.75f ? Darker(k, 0.8f) : Hash(x, y, 3) > 0.93f ? C(150, 60, 60) : k, 0.85f, pts.ToArray());
            }

            v.Piece(Bell(65f, 6f, 56f, 36f, 14, 0.7f), maroon, 12f, (x, y, c) =>
            {
                float n = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
                if (n > 0.64f) return Darker(c, 0.82f);
                return y > 38 ? Color.Lerp(c, deep, 0.4f) : Hash(x, y, 2) > 0.95f ? C(160, 70, 70) : c;
            });
            return v.Finish(C(30, 6, 12), 0.55f);
        }

        /// <summary>Méduse à crinière de lion : ombrelle rouge orangé en huit lobes, rideaux de bras froncés, crinière de fins tentacules.</summary>
        private static Color[,] LionsMane()
        {
            var v = new VolumeCanvas(130, 190);
            Color red = C(196, 70, 40), orange = C(236, 140, 60), gold = C(246, 196, 110);
            // La crinière : des dizaines de fils rouges, orange et dorés.
            for (int i = 0; i < 60; i++)
            {
                float x = 20f + i * 1.5f;
                Color c = i % 3 == 0 ? red : i % 3 == 1 ? orange : gold;
                Hair(v, new Vector2(x, 44f), 90f + Hash(i, 2, 3) * 50f, c, i * 0.37f, 6f, (x - 65f) * 0.3f);
            }

            // Les bras froncés, en rideau.
            for (int i = 0; i < 5; i++)
            {
                float x = 46f + i * 9.5f;
                v.Piece((px, py) => py > 42f && py < 92f + i % 2 * 8f && Mathf.Abs(px - x - Mathf.Sin(py * 0.18f + i) * 3f) < 5f - (py - 42f) * 0.03f,
                    i % 2 == 0 ? orange : C(220, 110, 60), 3f, (px, py, c) => Mathf.Sin(py * 0.9f + px) > 0.5f ? Darker(c, 0.82f) : Hash(px, py, 4) > 0.9f ? gold : c, 0.85f);
            }

            v.Piece(Bell(65f, 10f, 50f, 30f, 8, 0.8f), red, 12f, (x, y, c) =>
            {
                float a = Mathf.Atan2(y - 44f, x - 65f);
                if (Mathf.Sin(a * 16f) > 0.85f) return Darker(c, 0.8f);   // les sillons entre les lobes
                if (y > 34) return Color.Lerp(c, orange, 0.45f);
                return Mathf.PerlinNoise(x * 0.12f, y * 0.12f) > 0.6f ? C(170, 50, 36) : c;
            });
            return v.Finish(C(70, 20, 14), 0.5f);
        }

        /// <summary>Méduse jaune d'oeuf : ombrelle laiteuse translucide et son centre jaune vif comme un jaune d'oeuf, tentacules en grappes.</summary>
        private static Color[,] EggYolkJelly()
        {
            var v = new VolumeCanvas(120, 170);
            Color milk = C(236, 228, 214), yolk = C(246, 186, 40);
            for (int g = 0; g < 8; g++)
            {
                float x = 20f + g * 11.4f;
                for (int k = 0; k < 5; k++) Hair(v, new Vector2(x + k * 1.2f, 46f), 60f + Hash(g, k, 3) * 60f, C(230, 214, 190), g + k * 0.6f, 3f, (x - 60f) * 0.2f);
            }

            // Les bras buccaux, voiles jaunes plissés.
            for (int i = 0; i < 4; i++)
            {
                float x = 44f + i * 10.5f;
                v.Piece((px, py) => py > 40f && py < 96f && Mathf.Abs(px - x - Mathf.Sin(py * 0.15f + i * 1.3f) * 4f) < 4.6f - (py - 40f) * 0.035f,
                    C(246, 216, 140), 3f, (px, py, c) => Mathf.Sin(py * 0.8f + px * 0.5f) > 0.6f ? C(236, 190, 90) : c, 0.9f);
            }

            v.Piece(Bell(60f, 14f, 48f, 28f, 16, 0.9f), milk, 10f, (x, y, c) =>
            {
                float a = Mathf.Atan2(y - 44f, x - 60f);
                if (Mathf.Sin(a * 32f) > 0.9f) return Darker(c, 0.9f);
                return Hash(x, y, 4) > 0.94f ? C(250, 246, 236) : c;
            }, 0.9f);
            v.Piece(Ellipse(60f, 32f, 24f, 11f), yolk, 7f, (x, y, c) => Mathf.PerlinNoise(x * 0.2f, y * 0.2f) > 0.62f ? C(250, 210, 90) : c, 1f);   // le jaune
            return v.Finish(C(110, 90, 60), 0.4f);
        }

        /// <summary>Méduse atolla : disque rouge sombre vu un peu de dessus, sillon en couronne, bord à lobes et points bleus lumineux, un long tentacule.</summary>
        private static Color[,] Atolla()
        {
            var v = new VolumeCanvas(130, 140);
            Color red = C(170, 24, 40), deep = C(90, 10, 24);
            for (int i = 0; i < 20; i++)
            {
                float a = i / 20f * Mathf.PI;
                Hair(v, new Vector2(65f + Mathf.Cos(a) * 50f, 52f + Mathf.Sin(a) * 12f), 10f + Hash(i, 1, 2) * 8f, C(150, 30, 46), i, 1.5f);
            }

            Limb(v, 1.6f, 0.7f, C(200, 60, 70), null, 0.9f, new Vector2(80f, 58f), new Vector2(92f, 82f), new Vector2(86f, 108f), new Vector2(98f, 134f));   // le tentacule géant
            // Le disque : un bord à lobes, la couronne en relief, le dôme au centre.
            v.Piece((x, y) =>
            {
                float u = (x - 65f) / 54f, w = (y - 48f) / 18f;
                float a = Mathf.Atan2(w, u);
                return u * u + w * w <= 1f + Mathf.Abs(Mathf.Sin(a * 11f)) * 0.08f;
            }, red, 6f, (x, y, c) =>
            {
                float u = (x - 65f) / 54f, w = (y - 48f) / 18f, d = Mathf.Sqrt(u * u + w * w);
                if (Mathf.Abs(d - 0.62f) < 0.05f) return deep;                                     // le sillon de la couronne
                if (d > 0.68f && Mathf.Sin(Mathf.Atan2(w, u) * 22f) > 0.8f) return Darker(c, 0.82f);   // les petits lobes en rayons
                return Hash(x, y, 5) > 0.93f ? C(210, 60, 70) : c;
            });
            v.Piece(Ellipse(65f, 44f, 28f, 10f), Color.Lerp(red, deep, 0.4f), 8f, (x, y, c) => Mathf.PerlinNoise(x * 0.2f, y * 0.2f) > 0.6f ? C(150, 20, 40) : c);
            // Les points bleus de lumière, en couronne.
            for (int i = 0; i < 18; i++)
            {
                float a = i / 18f * Mathf.PI * 2f;
                int x = Mathf.RoundToInt(65f + Mathf.Cos(a) * 41f), y = Mathf.RoundToInt(48f + Mathf.Sin(a) * 13.5f);
                v.Dot(x, y, C(120, 210, 255));
                if (i % 2 == 0) v.Dot(x + 1, y, C(70, 160, 240));
            }

            return v.Finish(C(40, 4, 12), 0.55f);
        }

        // =====================================================================
        // Nudibranches : de profil, tête à droite
        // =====================================================================

        /// <summary>Pied et corps d'une limace de mer allongée, de x0 à x1, sur la ligne y.</summary>
        private static Func<float, float, bool> SlugBody(float x0, float x1, float y, float height)
            => (x, py) =>
            {
                if (x < x0 || x > x1) return false;
                float t = (x - x0) / (x1 - x0);
                float top = y - height * Mathf.Pow(Mathf.Sin(Mathf.Pow(t, 0.8f) * Mathf.PI), 0.7f) * (t < 0.15f ? t / 0.15f * 0.6f + 0.4f : 1f);
                return py >= top && py <= y + 3f - (t < 0.08f ? (0.08f - t) * 30f : 0f);
            };

        /// <summary>Nudibranche rose de Hopkins : tout rose, le dos hérissé de longues papilles souples aux bouts plus clairs.</summary>
        private static Color[,] HopkinsRose()
        {
            var v = new VolumeCanvas(120, 76);
            Color rose = C(250, 104, 150), light = C(255, 190, 214);
            v.Piece(SlugBody(14f, 104f, 56f, 13f), rose, 6f, (x, y, c) => Hash(x, y, 2) > 0.9f ? light : c);
            // Les papilles, en rangées sur le dos et les flancs, celles de derrière plus sombres.
            for (int row = 0; row < 3; row++)
            for (int i = 0; i < 15; i++)
            {
                float x = 20f + i * 5.6f + row * 2f;
                float t = (x - 14f) / 90f;
                float baseY = 56f - 13f * Mathf.Pow(Mathf.Sin(Mathf.Pow(t, 0.8f) * Mathf.PI), 0.7f) + 3f + row * 3f;
                float len = (12f + Hash(i, row, 3) * 6f) * (row == 2 ? 0.6f : 1f);
                float lean = -0.4f + t * 0.3f + (Hash(i, row, 4) - 0.5f) * 0.5f;
                Color c = row == 0 ? Darker(rose, 0.85f) : rose;
                var tip = new Vector2(x + Mathf.Sin(lean) * len, baseY - Mathf.Cos(lean) * len);
                Limb(v, 1.9f, 1f, c, (px, py, k) => py < tip.y + 3f ? Color.Lerp(k, light, 0.7f) : k, 0.88f, new Vector2(x, baseY), new Vector2((x + tip.x) * 0.5f + 1.5f, (baseY + tip.y) * 0.5f), tip);
            }

            // Les rhinophores, et les tentacules de la bouche.
            Limb(v, 1.8f, 1.2f, rose, null, 0.85f, new Vector2(98f, 46f), new Vector2(102f, 36f), new Vector2(104f, 30f));
            Limb(v, 1.4f, 0.9f, rose, null, 0.85f, new Vector2(103f, 55f), new Vector2(111f, 53f), new Vector2(116f, 56f));
            return v.Finish(C(110, 30, 60), 0.5f);
        }

        /// <summary>Nudibranche opalescent : corps blanc translucide, liseré bleu électrique, trait orange sur la tête, cérates orange au bout blanc.</summary>
        private static Color[,] Opalescent()
        {
            var v = new VolumeCanvas(124, 74);
            Color body = C(214, 222, 226), blue = C(60, 150, 236), orange = C(240, 130, 40);
            v.Piece(SlugBody(10f, 108f, 56f, 14f), body, 7f, (x, y, c) =>
            {
                if (y >= 57) return Color.Lerp(blue, C(140, 200, 250), Hash(x, y, 1) * 0.4f);   // le liseré bleu du pied
                if (x > 86 && Mathf.Abs(y - 50) < 1) return orange;                              // le trait orange de la tête
                return Hash(x, y, 3) > 0.92f ? C(240, 246, 250) : c;
            });
            Limb(v, 1.8f, 1f, body, (x, y, c) => x > 112 ? blue : c, 0.85f, new Vector2(104f, 54f), new Vector2(114f, 54f), new Vector2(121f, 60f));   // tentacule de la bouche
            Limb(v, 1.8f, 1.1f, C(230, 200, 150), null, 0.85f, new Vector2(94f, 47f), new Vector2(97f, 38f), new Vector2(99f, 32f));   // rhinophore
            // Les cérates, en grappes de part et d'autre du dos.
            for (int i = 0; i < 18; i++)
            {
                float x = 22f + i * 3.8f;
                float t = (x - 10f) / 98f;
                float baseY = 56f - 14f * Mathf.Pow(Mathf.Sin(Mathf.Pow(t, 0.8f) * Mathf.PI), 0.7f) + 3f;
                float len = 9f + Mathf.Sin(t * Mathf.PI) * 8f + Hash(i, 2, 3) * 3f;
                float lean = -0.7f + Hash(i, 3, 4) * 0.9f;
                var tip = new Vector2(x + Mathf.Sin(lean) * len, baseY - Mathf.Cos(lean) * len);
                Color core = i % 2 == 0 ? C(252, 150, 50) : C(236, 120, 44);
                Limb(v, 2.3f, 1.3f, core, (px, py, k) => Vector2.Distance(new Vector2(px, py), tip) < 2.6f ? C(252, 252, 248) : (px + py) % 4 == 0 ? C(255, 200, 120) : k, 0.92f,
                    new Vector2(x, baseY), new Vector2((x + tip.x) * 0.5f, (baseY + tip.y) * 0.5f - 1f), tip);
            }

            return v.Finish(C(40, 60, 90), 0.45f);
        }

        /// <summary>Lapin de mer : petite boule blanche toute duveteuse piquée de points noirs, deux « oreilles » au bout noir, houppe de branchies à l'arrière.</summary>
        private static Color[,] SeaBunny()
        {
            var v = new VolumeCanvas(96, 72);
            Color white = C(246, 244, 236), cream = C(234, 226, 204), black = C(30, 26, 26);
            // La houppe de branchies, à l'arrière.
            for (int i = 0; i < 7; i++)
            {
                float a = (200f + i * 14f) * Mathf.Deg2Rad;
                var tip = new Vector2(22f + Mathf.Cos(a) * 12f, 38f + Mathf.Sin(a) * 12f);
                Limb(v, 1.6f, 0.9f, cream, (x, y, c) => Vector2.Distance(new Vector2(x, y), tip) < 2f ? black : c, 0.9f, new Vector2(24f, 40f), tip);
            }

            // Le corps : un ovale tout rond, couvert de petites baguettes blanches (le duvet).
            v.Piece((x, y) =>
            {
                float u = (x - 48f) / 30f, w = (y - 44f) / 18f;
                float fuzz = (Hash((int)x, (int)y, 7) - 0.5f) * 0.12f;
                return u * u + w * w <= 1f + fuzz;
            }, white, 12f, (x, y, c) =>
            {
                if (Hash(x / 3, y / 3, 8) > 0.92f && Hash(x, y, 9) > 0.4f) return black;   // les points noirs
                if (Hash(x, y, 10) > 0.7f) return cream;
                return Hash(x, y, 11) > 0.9f ? C(255, 255, 252) : c;
            });
            // Les deux oreilles (rhinophores), blanches au bout noir.
            foreach (var ear in new[] { (64f, -10f, 0.9f), (70f, 14f, 1f) })
            {
                float x = ear.Item1;
                var tip = new Vector2(x + ear.Item2 * 0.4f + 4f, 14f);
                Color c = Darker(white, ear.Item3);
                Limb(v, 3.6f, 2.6f, c, (px, py, k) => py < tip.y + 5f ? black : Hash(px, py, 12) > 0.7f ? cream : k, 0.85f, new Vector2(x, 32f), new Vector2(x + ear.Item2 * 0.2f + 2f, 22f), tip);
            }

            return v.Finish(C(80, 76, 70), 0.45f);
        }

        // =====================================================================
        // Les autres
        // =====================================================================

        /// <summary>
        /// Magnapinna : petit manteau pâle aux deux grandes nageoires rondes, bras tendus à l'horizontale qui se cassent d'un
        /// coup au coude et tombent tout droit en filaments interminables.
        /// </summary>
        private static Color[,] Magnapinna()
        {
            var v = new VolumeCanvas(150, 200);
            Color skin = C(226, 150, 136), pale = C(244, 206, 196), dark = C(170, 90, 90);
            // Les bras : du centre vers le coude, puis à la verticale.
            for (int i = 0; i < 10; i++)
            {
                float side = i < 5 ? -1f : 1f, k = i % 5;
                float elbowX = 75f + side * (14f + k * 11f), elbowY = 66f + k * 1.5f;
                Color c = k % 2 == 0 ? skin : Darker(skin, 0.9f);
                elbowY += Mathf.Sin(k * 1.3f + side) * 4f;
                Limb(v, 2.4f, 1.4f, c, null, 0.9f, new Vector2(75f + side * 3f, 62f), new Vector2((75f + elbowX) * 0.5f, 60f + k * 0.5f), new Vector2(elbowX - side * 2f, elbowY - 2f), new Vector2(elbowX, elbowY + 5f));
                Hair(v, new Vector2(elbowX, elbowY + 5f), 112f - k * 7f + Hash(i, 1, 2) * 18f, c, i * 1.3f, 5f + Hash(i, 2, 2) * 4f, side * (2f + k * 1.5f));
            }

            // Les nageoires en grandes oreilles, puis le manteau.
            foreach (int s in new[] { -1, 1 })
            {
                v.Piece(Leaf(75f + s * 17f, 22f, 16f, 12f, s * 20f), pale, 5f, (x, y, c) => Hash(x, y, 3) > 0.9f ? skin : Mathf.Sin(x * 0.5f + y * 0.3f) > 0.9f ? Darker(c, 0.9f) : c, 0.85f);
            }

            v.Piece(Union(Ellipse(75f, 34f, 9f, 24f), Ellipse(75f, 58f, 8f, 6f)), skin, 7f, (x, y, c) =>
                Mathf.PerlinNoise(x * 0.2f, y * 0.2f) > 0.64f ? dark : Hash(x, y, 4) > 0.92f ? pale : c);
            foreach (int s in new[] { -1, 1 })
            {
                v.Piece(Ellipse(75f + s * 6f, 56f, 3f, 3f), C(40, 30, 40), 2f);
                v.Dot(75 + s * 6 - 1, 55, C(220, 230, 250));
            }

            return v.Finish(C(90, 40, 40), 0.5f);
        }

        /// <summary>Hippocampe pygmée : minuscule, rose lilas couvert de grosses verrues rouges rondes, museau court, queue enroulée.</summary>
        private static Color[,] PygmySeahorse()
        {
            var v = new VolumeCanvas(70, 100);
            Color lilac = C(220, 170, 196), red = C(220, 70, 90);
            Func<int, int, Color, Color> warts = (x, y, c) => Hash(x, y, 4) > 0.93f ? C(246, 220, 230) : Mathf.PerlinNoise(x * 0.25f, y * 0.25f) > 0.66f ? C(200, 140, 176) : c;
            // La queue enroulée.
            Vector2 prev = new Vector2(30f, 74f);
            for (int i = 1; i <= 22; i++)
            {
                float t = i / 22f, a = t * 5f, r = Mathf.Lerp(12f, 3f, t);
                var p = new Vector2(28f + Mathf.Sin(a) * r, 86f - Mathf.Cos(a) * r * 0.9f + (1f - t) * 3f);
                v.Piece(Capsule(prev.x, prev.y, p.x, p.y, Mathf.Lerp(5f, 1.8f, t)), lilac, 3f, warts, 0.85f);
                prev = p;
            }

            // Le corps, bien rond et trapu.
            v.Piece(Union(Ellipse(34f, 56f, 13f, 20f), Ellipse(30f, 36f, 8f, 8f)), lilac, 10f, warts);
            // La tête, le museau court, l'œil.
            v.Piece(Union(Ellipse(34f, 24f, 9f, 9f), Taper(new Vector2(40f, 26f), new Vector2(51f, 30f), 4f, 3f)), lilac, 6f, warts);
            // Les verrues rouges, rondes et en relief.
            for (int i = 0; i < 22; i++)
            {
                float x = 22f + Hash(i, 1, 6) * 26f, y = 16f + Hash(i, 2, 6) * 62f;
                float u = (x - 34f) / 13f, w = (y - 56f) / 20f, hu = (x - 34f) / 9f, hw = (y - 24f) / 9f;
                if (u * u + w * w > 0.9f && hu * hu + hw * hw > 0.9f) continue;
                float r = 1.8f + Hash(i, 3, 6) * 1.6f;
                v.Piece(Ellipse(x, y, r, r), red, r, (px, py, c) => Hash(px, py, 7) > 0.8f ? C(240, 120, 130) : c, 0.8f);
            }

            v.Piece(Ellipse(37f, 23f, 2.2f, 2.2f), C(30, 20, 30), 1.5f);
            v.Dot(36, 22, C(240, 240, 250));
            return v.Finish(C(110, 40, 70), 0.5f);
        }

        /// <summary>Axolotl rose : grosse tête plate au sourire, trois branchies plumeuses rouges de chaque côté, crête qui court jusqu'au bout de la queue.</summary>
        private static Color[,] Axolotl()
        {
            var v = new VolumeCanvas(150, 80);
            Color pink = C(246, 190, 196), deep = C(230, 150, 164), gill = C(220, 70, 100);
            Func<int, int, Color, Color> skin = (x, y, c) => Hash(x, y, 3) > 0.92f ? C(252, 214, 220) : Mathf.PerlinNoise(x * 0.1f, y * 0.1f) > 0.66f ? deep : c;
            // Les pattes de derrière (côté caché).
            Limb(v, 3f, 2f, deep, skin, 0.85f, new Vector2(54f, 50f), new Vector2(50f, 60f), new Vector2(54f, 66f));
            Limb(v, 3f, 2f, deep, skin, 0.85f, new Vector2(98f, 52f), new Vector2(96f, 62f), new Vector2(100f, 68f));
            // Les branchies de l'autre côté, plus sombres, derrière la tête.
            Gills(v, new Vector2(108f, 33f), Darker(gill, 0.8f), -1f);
            // La crête et la queue : un long voile translucide.
            v.Piece((x, y) =>
            {
                if (x < 6f || x > 96f) return false;
                float t = (x - 6f) / 90f;
                float top = 46f - Mathf.Sin(t * Mathf.PI * 0.95f) * 12f - t * 2f, bottom = 46f + Mathf.Sin(t * Mathf.PI * 0.6f) * 9f * (1f - t);
                return y > top && y < bottom + 4f;
            }, C(250, 218, 222), 3f, (x, y, c) => x % 5 == 0 ? Darker(c, 0.94f) : c, 0.9f);
            // Le corps.
            v.Piece(Union(Taper(new Vector2(14f, 46f), new Vector2(60f, 46f), 2f, 8f), Ellipse(82f, 46f, 26f, 10f)), pink, 8f, skin);
            // La tête large et plate, et le sourire.
            v.Piece(Union(Ellipse(116f, 44f, 20f, 13f), Ellipse(128f, 46f, 12f, 10f)), pink, 9f, skin);
            v.Piece(Box(118f, 50f, 138f, 51.2f), C(180, 100, 120), 1f);
            v.Piece(Ellipse(129f, 40f, 2.4f, 2.4f), C(26, 18, 22), 1.5f);
            v.Dot(128, 39, C(250, 250, 252));
            Gills(v, new Vector2(112f, 38f), gill, 1f);
            // Les pattes de devant, aux petits doigts.
            Limb(v, 3.2f, 2.2f, pink, skin, 0.8f, new Vector2(62f, 52f), new Vector2(60f, 62f), new Vector2(64f, 70f));
            Limb(v, 3.2f, 2.2f, pink, skin, 0.8f, new Vector2(104f, 54f), new Vector2(104f, 64f), new Vector2(108f, 72f));
            foreach (var foot in new[] { new Vector2(64f, 71f), new Vector2(108f, 73f) })
            {
                for (int k = -1; k <= 1; k++) v.Piece(Capsule(foot.x, foot.y, foot.x + k * 3f + 2f, foot.y + 3f, 1f), pink, 1f);
            }

            return v.Finish(C(130, 60, 80), 0.45f);
        }

        /// <summary>Trois branchies plumeuses : une tige qui part vers l'arrière et le haut, frangée de filaments.</summary>
        private static void Gills(VolumeCanvas v, Vector2 root, Color color, float near)
        {
            for (int g = 0; g < 3; g++)
            {
                float a = (225f + g * 32f) * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var n = new Vector2(-dir.y, dir.x);
                Vector2 start = root + new Vector2(-g * 2f, g * 4f);
                var tip = start + dir * (18f - g * 2f);
                // Les filaments de part et d'autre de la tige, un pixel chacun, comme des plumes.
                for (float t = 0.2f; t <= 1.02f; t += 0.1f)
                {
                    Vector2 p = Vector2.Lerp(start, tip, t);
                    foreach (int s in new[] { -1, 1 })
                    {
                        for (float k = 1f; k <= 4.5f; k += 0.5f)
                        {
                            Vector2 q = p + n * s * k + dir * k * 0.5f;
                            v.Dot(Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), Color.Lerp(color, C(250, 160, 180), k / 5f * (near > 0 ? 1f : 0.4f)));
                        }
                    }
                }

                Limb(v, 1.6f, 1f, Darker(color, 0.9f), null, 0.95f, start, Vector2.Lerp(start, tip, 0.5f) + n * 1.5f, tip);
            }
        }

        /// <summary>Dragon de mer feuillu : corps de cheval doré cerclé de fines bandes lilas, long museau, couvert de lobes en feuilles d'algue.</summary>
        private static Color[,] LeafyDragon()
        {
            var v = new VolumeCanvas(150, 120);
            Color gold = C(214, 170, 80), leaf = C(196, 160, 70), olive = C(150, 140, 70), lilac = C(190, 150, 190);
            Func<int, int, Color, Color> leafTex = (x, y, c) => Hash(x, y, 2) > 0.9f ? C(236, 200, 120) : Mathf.Sin(x * 0.7f + y * 0.7f) > 0.85f ? Darker(c, 0.85f) : c;
            // Le tracé du corps : la tête à droite, le dos qui descend, la queue qui s'enroule un peu en bas à gauche.
            var spine = Curve(new Vector2(128f, 34f), new Vector2(106f, 40f), new Vector2(86f, 46f), new Vector2(64f, 56f), new Vector2(42f, 70f), new Vector2(24f, 86f), new Vector2(18f, 102f), new Vector2(26f, 110f));
            // Les feuilles, plantées le long du corps, derrière lui.
            int[] at = { 12, 20, 28, 36, 44, 52, 60, 68, 76, 84 };
            for (int n = 0; n < at.Length; n++)
            {
                Vector2 p = spine[Mathf.Min(spine.Count - 1, at[n])];
                foreach (int s in new[] { -1, 1 })
                {
                    float deg = (s < 0 ? -105f + n * 5f : 75f + n * 6f) + (Hash(n, s + 2, 9) - 0.5f) * 30f;
                    float a = deg * Mathf.Deg2Rad, len = 20f - n * 1.1f;
                    Vector2 mid = p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * len * 0.5f, tip = p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * len;
                    Limb(v, 1.2f, 0.8f, olive, null, 0.9f, p, tip);
                    Color lc = s < 0 ? leaf : Darker(leaf, 0.85f);
                    v.Piece(Leaf(tip.x, tip.y, 9f - n * 0.4f, 4.4f, deg), lc, 2.5f, leafTex, 0.85f);
                    v.Piece(Leaf(mid.x + Mathf.Cos(a + 0.9f) * 5f, mid.y + Mathf.Sin(a + 0.9f) * 5f, 6f, 2.8f, deg + 50f), lc, 2f, leafTex, 0.85f);
                    v.Piece(Leaf(mid.x + Mathf.Cos(a - 0.9f) * 5f, mid.y + Mathf.Sin(a - 0.9f) * 5f, 5f, 2.4f, deg - 50f), lc, 2f, leafTex, 0.85f);
                }
            }

            // Le corps : un tube qui s'affine vers la queue, cerclé de bandes lilas.
            for (int i = 0; i < spine.Count - 2; i += 2)
            {
                float t = i / (float)(spine.Count - 1);
                float r = Mathf.Lerp(8f, 2.4f, Mathf.Pow(t, 0.8f)) + (t < 0.4f ? Mathf.Sin(t / 0.4f * Mathf.PI) * 4f : 0f);
                v.Piece(Capsule(spine[i].x, spine[i].y, spine[i + 2].x, spine[i + 2].y, r), gold, r, (x, y, c) =>
                {
                    if ((x + y) % 7 == 0) return lilac;
                    return Hash(x, y, 5) > 0.92f ? C(240, 210, 140) : c;
                }, 0.85f);
            }

            // La tête, le long museau, l'œil, une feuille sur le front.
            v.Piece(Union(Ellipse(125f, 32f, 9f, 7.5f), Taper(new Vector2(130f, 33f), new Vector2(148f, 38f), 3f, 2.2f)), gold, 4f, (x, y, c) => Hash(x, y, 6) > 0.9f ? C(240, 210, 140) : c);
            v.Piece(Leaf(122f, 22f, 6f, 2.6f, -70f), leaf, 1.5f, leafTex, 0.85f);
            v.Piece(Ellipse(128f, 31f, 2.2f, 2.2f), C(30, 24, 20), 1.5f);
            v.Dot(127, 30, C(250, 246, 230));
            return v.Finish(C(80, 60, 20), 0.5f);
        }
    }
}
