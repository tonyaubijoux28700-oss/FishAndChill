using System;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les espèces préhistoriques, ressuscitées au laboratoire à partir de fossiles : la bête vivante (« ranimée ») et
    /// son fossile dans sa plaque de pierre, découpé en morceaux (1 à 3 selon l'espèce). Vraies espèces, dessins
    /// originaux d'après les reconstitutions ; poissons de profil tête à droite, trilobite et euryptéride vus de dessus.
    /// </summary>
    public static partial class PrehistoricArt
    {
        public static readonly string[] Ids =
        {
            "leedsichthys-problematicus", "xiphactinus-audax", "otodus-megalodon", "helicoprion-bessonowi", "redlichia-chinensis",
            "tiktaalik-roseae", "mawsonia-gigas", "pterygotus-anglicus", "stupendemys-geographica", "dactylioceras-commune",
            TaniwhasaurusId, StenopterygiusId, KronosaurusId, BasilosaurusId, FutabasaurusId, AnomalocarisId, StethacanthusId, MesosaurusId, CephalaspisId, PurussaurusId, DunkleosteusId, EndocerasId, HallucigeniaId, NipponitesId, AquilolamnaId, ProteroctopusId, RolfosteusId, PalaeophisId, OnchopristisId, LivyatanId,
        };

        /// <summary>Nombre de morceaux de fossile à trouver pour reconstituer l'espèce.</summary>
        public static int PieceCount(string id)
        {
            switch (id)
            {
                case "redlichia-chinensis":
                case AnomalocarisId:
                case HallucigeniaId:
                case ProteroctopusId:
                case MesosaurusId:
                case CephalaspisId:
                case "dactylioceras-commune": return 1;
                case NipponitesId:
                case AquilolamnaId:
                case RolfosteusId:
                case "helicoprion-bessonowi":
                case "pterygotus-anglicus":
                case StenopterygiusId:
                case StethacanthusId:
                case "stupendemys-geographica": return 2;
                default: return 3;
            }
        }

        internal static Color C(float r, float g, float b) => new Color(r, g, b);
        internal static Color C(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);

        private static Vector2[] V(params (int x, float h)[] points)
        {
            var result = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++) result[i] = new Vector2(points[i].x, points[i].h);
            return result;
        }

        internal static float Hash(int x, int y, int seed = 0)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2246822519);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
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

        internal static void Line(Color[,] p, Vector2 a, Vector2 b, Color color)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 1.5f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 q = Vector2.Lerp(a, b, i / (float)Mathf.Max(1, steps));
                PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), color);
            }
        }

        internal static void Disc(Color[,] p, float cx, float cy, float r, Color color)
        {
            for (int x = Mathf.FloorToInt(cx - r); x <= Mathf.CeilToInt(cx + r); x++)
            for (int y = Mathf.FloorToInt(cy - r); y <= Mathf.CeilToInt(cy + r); y++)
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r) PixelArt.Set(p, x, y, color);
        }

        private static Color[,] FlipX(Color[,] p)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            var q = new Color[w, h];
            for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) q[w - 1 - x, y] = p[x, y];
            return q;
        }

        // =====================================================================
        // Les bêtes ranimées
        // =====================================================================

        public static Color[,] Revived(string id)
        {
            DetailedFish fish = Fish(id);
            if (fish != null) return fish.Draw();
            switch (id)
            {
                case "redlichia-chinensis": return Trilobite();
                case "pterygotus-anglicus": return Eurypterid();
                case "stupendemys-geographica": return Stupendemys();
                case "dactylioceras-commune": return Ammonite();
                case TaniwhasaurusId: return Taniwhasaurus();
                case StenopterygiusId: return Stenopterygius();
                case KronosaurusId: return Kronosaurus();
                case BasilosaurusId: return Basilosaurus();
                case FutabasaurusId: return Futabasaurus();
                case AnomalocarisId: return Anomalocaris();
                case StethacanthusId: return Stethacanthus();
                case MesosaurusId: return Mesosaurus();
                case CephalaspisId: return Cephalaspis();
                case PurussaurusId: return Purussaurus();
                case DunkleosteusId: return Dunkleosteus();
                case EndocerasId: return Endoceras();
                case HallucigeniaId: return Hallucigenia();
                case NipponitesId: return Nipponites();
                case AquilolamnaId: return Aquilolamna();
                case ProteroctopusId: return Proteroctopus();
                case RolfosteusId: return Rolfosteus();
                case PalaeophisId: return Palaeophis();
                case OnchopristisId: return Onchopristis();
                case LivyatanId: return Livyatan();
                default: return null;
            }
        }

        private static DetailedFish Fish(string id)
        {
            switch (id)
            {
                case "leedsichthys-problematicus": return Leedsichthys();
                case "xiphactinus-audax": return Xiphactinus();
                case "otodus-megalodon": return Megalodon();
                case "helicoprion-bessonowi": return Helicoprion();
                case "tiktaalik-roseae": return Tiktaalik();
                case "mawsonia-gigas": return Mawsonia();
                default: return null;
            }
        }

        /// <summary>
        /// Leedsichthys (grand format, 256 px) : le plus grand poisson osseux connu, filtreur de plancton. Long corps fuselé
        /// beige brun, rayé en long de fines bandes sombres et tacheté ; tête cuirassée de plaques d'os aux sutures
        /// marquées (grand opercule arrondi), petit œil, gueule entrouverte au bout du museau, mâchoire du bas qui pend ;
        /// grandes pectorales larges qui pendent sous la tête, petite dorsale triangulaire au milieu, pelviennes et anale
        /// petites, grande queue fourchue au lobe du haut un peu plus long.
        /// </summary>
        private static DetailedFish Leedsichthys()
        {
            var fin = C(0.60f, 0.58f, 0.53f);
            var ray = C(0.42f, 0.40f, 0.36f);
            var edge = C(0.77f, 0.75f, 0.70f);
            var brown = C(0.30f, 0.27f, 0.23f);
            var fish = new DetailedFish
            {
                Width = 256, Height = 112, CenterY = 58f,
                Upper = V((40, 5f), (56, 9f), (80, 15f), (110, 21f), (140, 25f), (170, 27f), (195, 27f), (212, 25f), (226, 21f), (236, 15f), (243, 8f), (248, 3f), (251, -1f)),
                Lower = V((40, 5f), (56, 8f), (80, 12f), (110, 16f), (140, 19f), (170, 21f), (195, 22f), (212, 21f), (226, 19f), (236, 17f), (242, 15f), (246, 13f), (249, 12f), (251, 9f)),
                Back = C(0.44f, 0.42f, 0.38f), Flank = C(0.66f, 0.63f, 0.57f), Belly = C(0.88f, 0.86f, 0.80f), FlankStart = 0.28f, BellyStart = 0.7f,
                Caudal = null,   // queue dessinée à part (lobe du haut plus long), voir plus bas
                EyeX = 230, EyeYOffset = 7f, EyeRadius = 2, Iris = C(0.58f, 0.54f, 0.46f),
                GillX = 0, MouthXStart = 0, MouthXEnd = 0, Seed = 7101,
                OutlineColor = C(0.16f, 0.12f, 0.08f),
            };

            // Fines bandes sombres en long, qui ondulent un peu ; elles s'arrêtent à la tête.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 204 || t < 0.08f || t > 0.72f) return c;
                float band = Mathf.Repeat(t * 11f + Mathf.Sin(x * 0.05f) * 0.25f, 1f);
                return band < 0.16f ? Color.Lerp(c, brown, 0.5f) : c;
            });
            fish.Details.Add(Spots(80, 50, 204, 0.05f, 0.7f, C(0.42f, 0.40f, 0.36f), null, 7111, 0.15f));

            // La tête lisse, os à peine grenu ; juste derrière l'œil, sur l'opercule, un amas de grosses plaques bombées
            // (chacune éclairée en haut, ombrée en bas, cernée d'une suture sombre) ; l'opercule fermé par une courbe douce.
            fish.Details.Add((f, p) =>
            {
                float cy = f.CenterY;
                var plateCenter = new Vector2(221f, cy + 15f);
                var random = new System.Random(7121);
                var seeds = new System.Collections.Generic.List<Vector2>();
                for (int gx = 200; gx < 232; gx += 6)
                for (int gy = (int)cy - 20; gy < (int)cy + 24; gy += 6)
                    seeds.Add(new Vector2(gx + (float)random.NextDouble() * 4f, gy + (float)random.NextDouble() * 4f));
                for (int x = 204; x < f.Width; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    if (!f.InBody(x, y)) continue;
                    Color c = Color.Lerp(p[x, y], C(0.78f, 0.76f, 0.70f), 0.15f);
                    if (Hash(x, y, 31) > 0.92f) c = Darker(c, 0.93f);
                    float u = (x - plateCenter.x) / 17f, t = (y - plateCenter.y) / 9f;
                    if (u * u + t * t <= 1f + Hash(x, y, 33) * 0.15f)
                    {
                        var q = new Vector2(x, y);
                        float d1 = float.MaxValue, d2 = float.MaxValue;
                        Vector2 seed = q;
                        foreach (Vector2 s in seeds)
                        {
                            float d = (s - q).sqrMagnitude;
                            if (d < d1) { d2 = d1; d1 = d; seed = s; }
                            else if (d < d2) d2 = d;
                        }

                        float border = Mathf.Sqrt(d2) - Mathf.Sqrt(d1);
                        float bulge = Mathf.Clamp((y - seed.y) / 3f, -1f, 1f);
                        c = Shade(c, 1f + bulge * 0.26f);
                        if (border < 1.1f) c = Color.Lerp(c, brown, 0.85f);
                    }

                    p[x, y] = c;
                }

                // L'opercule : courbe douce qui ferme la tête, ombrée juste derrière.
                for (int y = 0; y < f.Height; y++)
                {
                    float dy = y - cy;
                    int ox = Mathf.RoundToInt(206f - 6f * Mathf.Sqrt(Mathf.Max(0f, 1f - dy * dy / 700f)));
                    if (f.InBody(ox, y)) p[ox, y] = Color.Lerp(p[ox, y], brown, 0.6f);
                    if (f.InBody(ox - 1, y)) p[ox - 1, y] = Darker(p[ox - 1, y], 0.88f);
                }
            });

            fish.Overlays.Add((f, p) =>
            {
                // Ombre du ventre réchauffée : brun sable plutôt que bleu froid, comme sur les reconstitutions.
                for (int x = 0; x < f.Width; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    if (!f.InBody(x, y) || f.BodyT(x, y) < 0.45f) continue;
                    Color c = p[x, y];
                    p[x, y] = Color.Lerp(c, new Color(c.r * 1.04f + 0.03f, c.g * 1.0f + 0.03f, c.b * 0.9f + 0.02f, 1f), 0.6f);
                }
            });
            fish.Overlays.Add((f, p) =>
            {
                // La gueule : longue fente qui part sous l'œil et s'ouvre en coin vers l'avant ; la mâchoire du bas,
                // épaisse, est un peu abaissée et finit presque au bout du museau arrondi.
                float cy = f.CenterY;
                for (int x = 222; x <= 250; x++)
                {
                    float k = Mathf.InverseLerp(222f, 250f, x);
                    float top = cy - 7.5f + k * 4.5f, bottom = cy - 8f - k * 1f;   // fente en biais, entrouverte devant
                    int yt = Mathf.RoundToInt(top), yb = Mathf.RoundToInt(bottom);
                    for (int y = yb; y <= yt; y++)
                    {
                        bool deep = y > yb && y < yt;
                        PixelArt.Set(p, x, y, deep ? C(0.20f, 0.08f, 0.08f) : C(0.36f, 0.16f, 0.14f));
                    }

                    // La lèvre du haut, claire, qui borde la fente ; l'arête de la mâchoire du bas, en lumière.
                    if (f.InBody(x, yt + 1)) PixelArt.Set(p, x, yt + 1, C(0.90f, 0.88f, 0.82f));
                    if (f.InBody(x, yb - 1)) PixelArt.Set(p, x, yb - 1, C(0.82f, 0.80f, 0.74f));
                    // Le pli de la mâchoire du bas, sous la fente.
                    if (x < 240 && f.InBody(x, yb - 3)) PixelArt.Set(p, x, yb - 3, Color.Lerp(p[x, yb - 3], brown, 0.35f));
                }

                // Le coin de la bouche, creusé, et la narine sur le museau.
                PixelArt.Set(p, 221, Mathf.RoundToInt(cy - 8f), brown);
                PixelArt.Set(p, 220, Mathf.RoundToInt(cy - 8f), Color.Lerp(brown, C(0.70f, 0.62f, 0.50f), 0.5f));
                PixelArt.Set(p, 245, Mathf.RoundToInt(cy - 3f), brown);
                PixelArt.Set(p, 246, Mathf.RoundToInt(cy - 3f), brown);
                bool Chin(int x, int y) => x >= 220 && y <= Mathf.RoundToInt(cy - 8f - Mathf.InverseLerp(222f, 250f, x)) - 1;
                Still(p, "Corps", (x, y) => !Chin(x, y));
                Jaw(p, new Vector2(221f, cy - 8f), 0f, -13f, 22f);
            });

            // La queue (derrière le corps) : grande, fourchue, lobe du haut plus long et plus fin, lobe du bas plus large.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var tail = CreatureShapes.Poly(
                    new Vector2(48f, cy + 6f), new Vector2(40f, cy + 21f), new Vector2(25f, cy + 39f), new Vector2(3f, cy + 54f),
                    new Vector2(12f, cy + 42f), new Vector2(22f, cy + 22f), new Vector2(28f, cy + 8f), new Vector2(31f, cy + 1f),
                    new Vector2(27f, cy - 7f), new Vector2(18f, cy - 26f), new Vector2(10f, cy - 40f), new Vector2(6f, cy - 47f), new Vector2(22f, cy - 41f),
                    new Vector2(37f, cy - 24f), new Vector2(48f, cy - 6f));
                FinFan(f, p, tail, new Vector2(50f, cy), fin, ray, edge, 0.34f, false, Tail(new Vector2(48f, cy), 0.4f));

                // Dorsale, pelvienne et anale : triangles dont la pointe file vers la queue (bord avant droit, bord arrière creusé).
                var dorsal = CreatureShapes.Poly(new Vector2(174f, cy + 24f), new Vector2(160f, cy + 38f), new Vector2(145f, cy + 50f), new Vector2(147f, cy + 42f), new Vector2(148f, cy + 33f), new Vector2(146f, cy + 24f));
                FinFan(f, p, dorsal, new Vector2(162f, cy + 24f), fin, ray, edge, 0.3f, false, Limb("Dorsale", new Vector2(164f, cy + 24f), 4f, 30f));
                var pelvic = CreatureShapes.Poly(new Vector2(140f, cy - 17f), new Vector2(126f, cy - 28f), new Vector2(113f, cy - 37f), new Vector2(115f, cy - 30f), new Vector2(118f, cy - 17f));
                FinFan(f, p, pelvic, new Vector2(130f, cy - 17f), fin, ray, edge, 0.3f, false, Limb("Pelvienne", new Vector2(132f, cy - 15f), 9f, 26f, 0.5f, 0.6f, 1.5f));
                var anal = CreatureShapes.Poly(new Vector2(82f, cy - 10f), new Vector2(70f, cy - 17f), new Vector2(59f, cy - 23f), new Vector2(62f, cy - 16f), new Vector2(64f, cy - 8f));
                FinFan(f, p, anal, new Vector2(74f, cy - 9f), fin, ray, edge, 0.3f, false, Limb("Anale", new Vector2(76f, cy - 7f), 8f, 20f, 0.5f, 0.6f, 1f));
            });

            // Les pectorales : grandes palettes larges, attachées bas juste derrière la tête, qui pendent vers l'arrière.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var pectoral = CreatureShapes.Poly(
                    new Vector2(212f, cy - 13f), new Vector2(202f, cy - 26f), new Vector2(190f, cy - 40f), new Vector2(180f, cy - 51f), new Vector2(172f, cy - 55f),
                    new Vector2(164f, cy - 54f), new Vector2(160f, cy - 49f), new Vector2(168f, cy - 40f), new Vector2(180f, cy - 28f), new Vector2(192f, cy - 19f),
                    new Vector2(198f, cy - 15f));
                FinFan(f, p, pectoral, new Vector2(205f, cy - 13f), fin, ray, edge, 0.5f, true, Limb("Pectorale", new Vector2(206f, cy - 14f), 13f, 58f, 0.5f, 0.9f, 0.5f, 0.5f));
            });
            Swims(fish, 190f, 7f, 1.5f, 2.6f, 8f, C(0.60f, 0.57f, 0.51f));
            return fish;
        }

        /// <summary>
        /// Nageoire de forme libre : remplie, rayons en éventail depuis <paramref name="origin"/>, bord clair, plus sombre
        /// vers le bout (<paramref name="shadow"/>). Sans <paramref name="overBody"/>, elle reste derrière le corps.
        /// </summary>
        private static void FinFan(DetailedFish f, Color[,] p, Func<float, float, bool> shape, Vector2 origin, Color fin, Color ray, Color edge, float shadow, bool overBody, BeastPart move = null)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            if (Cutting && move != null)
            {
                if (!overBody)
                {
                    BeastCutter.Active.Behind(w, h, q => FinFan(f, q, shape, origin, fin, ray, edge, shadow, true), move);
                    return;
                }

                Still(p, "Corps");
            }

            float reach = 1f;
            for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) if (shape(x + 0.5f, y + 0.5f)) reach = Mathf.Max(reach, Vector2.Distance(origin, new Vector2(x, y)));
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (!shape(x + 0.5f, y + 0.5f) || (!overBody && f.InBody(x, y))) continue;
                var d = new Vector2(x, y) - origin;
                float k = d.magnitude / reach;
                bool border = !shape(x + 1.5f, y + 0.5f) || !shape(x - 0.5f, y + 0.5f) || !shape(x + 0.5f, y + 1.5f) || !shape(x + 0.5f, y - 0.5f);
                Color c = Shade(fin, 1.08f - shadow * k);
                if (Mathf.Repeat(Mathf.Atan2(d.y, d.x) * 10f, 1f) < 0.22f && k > 0.12f) c = Color.Lerp(c, Darker(ray, 0.85f), 0.8f);
                if (border) c = Color.Lerp(edge, ray, k * 0.4f);
                if (Hash(x, y, 41) > 0.93f) c = Darker(c, 0.92f);
                c.a = 1f;
                p[x, y] = c;
            }

            if (move != null) BeastCutter.Active?.Cut(p, move);
        }

        /// <summary>
        /// Xiphactinus (grand format, 288 px) : immense prédateur fuselé. Dos bleu marine dont les taches sombres
        /// descendent en festons sur des flancs argentés, quelques taches ovales sombres derrière la tête ; nageoires
        /// bronze striées de brun. Tête de bouledogue : énorme mâchoire du bas relevée qui dépasse devant, gueule ouverte
        /// vers le haut, hérissée de longs crocs irréguliers ; opercule cerné de plusieurs courbes, œil orange.
        /// Petite dorsale et anale reculées, pectorales en longues faux le long du ventre, queue très fourchue.
        /// </summary>
        private static DetailedFish Xiphactinus()
        {
            var fin = C(0.62f, 0.48f, 0.28f);
            var ray = C(0.30f, 0.22f, 0.13f);
            var edge = C(0.82f, 0.68f, 0.42f);
            var navy = C(0.12f, 0.17f, 0.30f);
            var ivory = C(0.96f, 0.94f, 0.86f);
            var fish = new DetailedFish
            {
                Width = 288, Height = 120, CenterY = 60f,
                Upper = V((48, 5f), (64, 9f), (90, 18f), (120, 25f), (150, 29f), (180, 31.5f), (205, 32.5f), (220, 33f), (226, 32f), (229, 27f), (236, 26.5f), (244, 28f), (254, 24f), (262, 17f), (268, 12f), (272, 6f)),
                Lower = V((48, 5f), (64, 8f), (90, 15f), (120, 21f), (150, 25f), (180, 28f), (205, 29.5f), (220, 30f), (226, 29f), (229, 25f), (236, 26f), (248, 26f), (256, 24f), (264, 14f), (270, 2f), (272, -3f)),
                Back = C(0.16f, 0.22f, 0.36f), Flank = C(0.78f, 0.81f, 0.87f), Belly = C(0.92f, 0.93f, 0.95f), FlankStart = 0.3f, BellyStart = 0.62f,
                Caudal = null,
                EyeX = 258, EyeYOffset = 12f, EyeRadius = 3, Iris = C(0.92f, 0.56f, 0.20f),
                GillX = 0, MouthXStart = 0, MouthXEnd = 0, Seed = 7201,
                OutlineColor = C(0.06f, 0.08f, 0.14f),
            };

            // Le dos bleu marine qui descend en festons sur l'argent, et les taches ovales sombres derrière la tête.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 262) return c;
                float scallop = x > 236 ? Mathf.Lerp(0.3f, 0.42f, (x - 236f) / 26f) : 0.28f + 0.11f * Mathf.Sin(x * 0.17f) + 0.04f * Mathf.Sin(x * 0.43f);
                if (t < scallop) return Color.Lerp(c, navy, 0.75f);
                if (t < scallop + 0.04f) return Color.Lerp(c, navy, 0.3f);
                return c;
            });
            fish.Details.Add((f, p) =>
            {
                float cy = f.CenterY;
                int[] xs = { 196, 182, 168, 156 };
                float[] rs = { 4.5f, 3.8f, 3f, 2.4f };
                for (int i = 0; i < xs.Length; i++)
                {
                    float sy = cy - 4f;
                    for (int x = xs[i] - 6; x <= xs[i] + 6; x++)
                    for (int y = (int)sy - 4; y <= (int)sy + 4; y++)
                    {
                        float u = (x - xs[i]) / (rs[i] * 1.4f), v = (y - sy) / rs[i];
                        if (u * u + v * v <= 1f && f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], navy, 0.7f);
                    }
                }

                // L'opercule : plusieurs courbes sombres concentriques, et la joue cernée sous l'œil.
                var center = new Vector2(247f, cy + 2f);
                foreach (float r in new[] { 8f, 13f, 18f })
                {
                    for (float a = 95f; a <= 265f; a += 1.5f)
                    {
                        var q = center + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad) * 1.15f) * r;
                        int x = Mathf.RoundToInt(q.x), y = Mathf.RoundToInt(q.y);
                        if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], navy, 0.8f);
                    }
                }

                for (float a = 180f; a <= 340f; a += 2f)
                {
                    var q = new Vector2(258f, cy + 12f) + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad) * 8f, Mathf.Sin(a * Mathf.Deg2Rad) * 6f);
                    int x = Mathf.RoundToInt(q.x), y = Mathf.RoundToInt(q.y);
                    if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], navy, 0.6f);
                }
            });

            // Les nageoires, derrière le corps : queue très fourchue, petite dorsale et anale reculées, pelvienne.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var tail = CreatureShapes.Poly(
                    new Vector2(56f, cy + 6f), new Vector2(44f, cy + 21f), new Vector2(26f, cy + 41f), new Vector2(6f, cy + 57f),
                    new Vector2(16f, cy + 42f), new Vector2(27f, cy + 21f), new Vector2(35f, cy + 2f), new Vector2(27f, cy - 18f),
                    new Vector2(16f, cy - 40f), new Vector2(8f, cy - 55f), new Vector2(26f, cy - 39f), new Vector2(44f, cy - 20f),
                    new Vector2(56f, cy - 6f));
                FinFan(f, p, tail, new Vector2(58f, cy), fin, ray, edge, 0.3f, false, Tail(new Vector2(56f, cy), 0.45f));
                var dorsal = CreatureShapes.Poly(new Vector2(126f, cy + 16f), new Vector2(112f, cy + 33f), new Vector2(97f, cy + 49f), new Vector2(100f, cy + 38f), new Vector2(103f, cy + 14f));
                FinFan(f, p, dorsal, new Vector2(114f, cy + 16f), fin, ray, edge, 0.3f, false, Limb("Dorsale", new Vector2(114f, cy + 20f), 6f, 34f));
                var anal = CreatureShapes.Poly(new Vector2(106f, cy - 13f), new Vector2(94f, cy - 26f), new Vector2(83f, cy - 37f), new Vector2(86f, cy - 26f), new Vector2(88f, cy - 10f));
                FinFan(f, p, anal, new Vector2(97f, cy - 12f), fin, ray, edge, 0.3f, false, Limb("Anale", new Vector2(98f, cy - 12f), 8f, 28f, 0.5f, 0.6f, 1f));
                var pelvic = CreatureShapes.Poly(new Vector2(172f, cy - 20f), new Vector2(162f, cy - 29f), new Vector2(149f, cy - 36f), new Vector2(153f, cy - 28f), new Vector2(156f, cy - 18f));
                FinFan(f, p, pelvic, new Vector2(164f, cy - 19f), fin, ray, edge, 0.3f, false, Limb("Pelvienne", new Vector2(165f, cy - 18f), 10f, 24f, 0.5f, 0.6f, 2f));
            });

            // La gueule (comme sur les reconstitutions) : coin de la bouche sous l'œil ; mâchoire du haut courte qui
            // descend jusqu'au museau ; énorme mâchoire du bas, épaisse, qui remonte en biais et dépasse loin devant,
            // gueule grande ouverte entre les deux ; crocs irréguliers, les plus longs devant.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var corner = new Vector2(246f, cy - 12f);
                var snout = new Vector2(271f, cy + 5f);
                var chin = new Vector2(284f, cy - 1f);
                var jaw = CreatureShapes.Poly(
                    new Vector2(232f, cy - 27f), new Vector2(252f, cy - 29f), new Vector2(270f, cy - 22f), new Vector2(282f, cy - 12f),
                    new Vector2(286f, cy - 5f), new Vector2(286f, cy + 1f), chin, new Vector2(266f, cy - 6.5f), corner, new Vector2(236f, cy - 17f));
                var mouth = CreatureShapes.Poly(corner, snout, new Vector2(277f, cy + 3f), chin, new Vector2(266f, cy - 6.8f));
                Still(p, "Corps");
                for (int x = 228; x < f.Width; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    if (mouth(x + 0.5f, y + 0.5f))
                    {
                        // Fond de la gueule : rouge sombre, plus clair vers la langue en bas.
                        float k = Mathf.InverseLerp(cy + 4f, cy - 10f, y);
                        p[x, y] = Color.Lerp(C(0.16f, 0.05f, 0.07f), C(0.46f, 0.18f, 0.20f), k * 0.8f);
                    }
                    else if (jaw(x + 0.5f, y + 0.5f))
                    {
                        // Mâchoire : gris bleu clair sur l'arête, plus sombre vers le bas, os un peu grenu.
                        float k = Mathf.InverseLerp(cy - 2f, cy - 29f, y);
                        Color c = Color.Lerp(C(0.78f, 0.82f, 0.88f), C(0.30f, 0.38f, 0.52f), k);
                        if (Hash(x, y, 51) > 0.92f) c = Darker(c, 0.9f);
                        p[x, y] = c;
                    }
                }

                // Le tour de la mâchoire du bas, cerné de sombre pour qu'elle se détache de la gorge.
                for (int x = 228; x < f.Width; x++)
                for (int y = 1; y < f.Height - 1; y++)
                {
                    if (!jaw(x + 0.5f, y + 0.5f) || mouth(x + 0.5f, y + 0.5f)) continue;
                    bool rim = !jaw(x + 1.5f, y + 0.5f) && !mouth(x + 1.5f, y + 0.5f) || !jaw(x + 0.5f, y - 0.5f) || !jaw(x - 0.5f, y + 0.5f) && !mouth(x - 0.5f, y + 0.5f);
                    if (rim && p[x, y].a > 0f) p[x, y] = Color.Lerp(p[x, y], navy, 0.65f);
                }

                // Lignes de la tête : lèvre du haut claire, gencive sombre sur la mâchoire du bas, pli de la mâchoire.
                for (float t = 0f; t <= 1f; t += 0.02f)
                {
                    var up = Vector2.Lerp(corner, snout, t);
                    PixelArt.Set(p, Mathf.RoundToInt(up.x), Mathf.RoundToInt(up.y) + 1, C(0.86f, 0.88f, 0.92f));
                    var low = Vector2.Lerp(corner, chin, t);
                    PixelArt.Set(p, Mathf.RoundToInt(low.x), Mathf.RoundToInt(low.y) - 1, C(0.52f, 0.24f, 0.26f));
                    var fold = Vector2.Lerp(new Vector2(240f, cy - 21f), new Vector2(280f, cy - 10f), t);
                    if (t < 0.85f) PixelArt.Set(p, Mathf.RoundToInt(fold.x), Mathf.RoundToInt(fold.y), Color.Lerp(navy, C(0.5f, 0.56f, 0.66f), 0.4f));
                }

                // Les crocs.
                void Fang(Vector2 root, Vector2 dir, float length, float width)
                {
                    dir.Normalize();
                    var side = new Vector2(-dir.y, dir.x);
                    for (float s = 0f; s <= length; s += 0.35f)
                    {
                        float w = Mathf.Lerp(width, 0.15f, s / length);
                        for (float o = -w; o <= w; o += 0.35f)
                        {
                            var q = root + dir * s + side * o;
                            PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), o < 0f ? ivory : C(0.78f, 0.76f, 0.68f));
                        }
                    }
                }

                var random = new System.Random(7231);
                float[] upperLen = { 3f, 4f, 3f, 5f, 4f, 6f, 8f };
                for (int i = 0; i < upperLen.Length; i++) upperLen[i] += (float)random.NextDouble();
                void UpperFangs()
                {
                    for (int i = 0; i < upperLen.Length; i++)
                    {
                        float t = (i + 0.5f) / upperLen.Length;
                        Fang(Vector2.Lerp(corner, snout, t), new Vector2(0.55f + t * 0.3f, -1f), upperLen[i], 0.6f + t * 0.6f);
                    }
                }

                if (!Cutting) UpperFangs();
                Still(p, "Tête", (x, y) => !jaw(x + 0.5f, y + 0.5f) || mouth(x + 0.5f, y + 0.5f));

                float[] lowerLen = { 3f, 5f, 4f, 6f, 5f, 8f, 7f, 10f };
                for (int i = 0; i < lowerLen.Length; i++)
                {
                    float t = (i + 0.5f) / lowerLen.Length;
                    Fang(Vector2.Lerp(corner, chin, t) + new Vector2(0f, 0.5f), new Vector2(-0.1f + t * 0.4f, 1f), lowerLen[i] + (float)random.NextDouble(), 0.6f + t * 0.7f);
                }

                // Les grands crocs de devant : un au bout du museau, deux au menton, pointés vers l'avant.
                if (!Cutting) Fang(snout + new Vector2(-1f, 0f), new Vector2(0.8f, -1f), 9f, 1.3f);
                Fang(chin + new Vector2(0f, 0.5f), new Vector2(0.3f, 1f), 9f, 1.3f);
                Fang(chin + new Vector2(1.5f, -0.5f), new Vector2(1f, 0.9f), 6f, 1f);
                if (Cutting)
                {
                    Jaw(p, corner, 9f, -15f, 24f);
                    UpperFangs();
                    Fang(snout + new Vector2(-1f, 0f), new Vector2(0.8f, -1f), 9f, 1.3f);
                    Still(p, "Crocs");
                }
            });

            // Les pectorales : longues faux bronze, attachées bas derrière la tête, couchées le long du ventre.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var pectoral = CreatureShapes.Poly(
                    new Vector2(228f, cy - 20f), new Vector2(208f, cy - 30f), new Vector2(186f, cy - 38f), new Vector2(160f, cy - 47f),
                    new Vector2(168f, cy - 41f), new Vector2(190f, cy - 33f), new Vector2(212f, cy - 25f), new Vector2(219f, cy - 22f));
                FinFan(f, p, pectoral, new Vector2(224f, cy - 21f), fin, ray, edge, 0.35f, true, Limb("Pectorale", new Vector2(224f, cy - 21f), 11f, 70f, 0.5f, 0.9f, 0.5f, 0.5f));
            });
            Swims(fish, 205f, 8f, 1.5f, 2.8f, 9f, C(0.24f, 0.31f, 0.46f));
            return fish;
        }

        /// <summary>
        /// Mégalodon (grand format, 300 px) : requin colossal au dos presque plat, gris dessus, ventre blanc à la limite
        /// irrégulière ; museau conique qui déborde au-dessus d'une gueule grande ouverte (mâchoire du bas abaissée),
        /// gencives rouges, rangées de grandes dents triangulaires blanches, gorge noire ; petit œil noir, cinq fentes
        /// branchiales ; haute dorsale triangulaire, grandes pectorales en faux, queue en croissant au grand lobe du haut.
        /// </summary>
        private static DetailedFish Megalodon()
        {
            var fin = C(0.34f, 0.36f, 0.38f);
            var ray = C(0.31f, 0.33f, 0.35f);
            var edge = C(0.44f, 0.46f, 0.48f);
            var white = C(0.92f, 0.92f, 0.90f);
            var gum = C(0.40f, 0.38f, 0.40f);
            var fish = new DetailedFish
            {
                Width = 300, Height = 140, CenterY = 72f,
                Upper = V((56, 5f), (72, 10f), (100, 18f), (130, 24f), (160, 28f), (190, 30f), (215, 31f), (240, 31f), (258, 30f), (272, 28.5f), (284, 26f), (292, 23f), (298, 18f)),
                Lower = V((56, 5f), (72, 8f), (100, 16f), (130, 24f), (160, 31f), (190, 35f), (215, 36f), (232, 37f), (238, 30f), (241, 6f), (262, 3f), (284, -2f), (292, -6f), (298, -11f)),
                LowerCanRise = true,
                Back = C(0.38f, 0.40f, 0.42f), Flank = C(0.58f, 0.60f, 0.62f), Belly = white, FlankStart = 0.3f, BellyStart = 0.56f, ScaleTexture = false,
                Caudal = null,
                EyeX = 277, EyeYOffset = 20f, EyeRadius = 2, Iris = C(0.06f, 0.06f, 0.08f),
                GillX = 0, MouthXStart = 0, MouthXEnd = 0, Seed = 7301,
                OutlineColor = C(0.08f, 0.10f, 0.12f),
            };

            // La limite gris / blanc, irrégulière, qui remonte vers la gueule.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float line = 0.5f + 0.05f * Mathf.Sin(x * 0.21f) + 0.03f * Mathf.Sin(x * 0.57f) - Mathf.InverseLerp(220f, 286f, x) * 0.06f;
                if (t > line + 0.04f) return white;
                if (t > line) return Color.Lerp(c, white, 0.6f);
                return Mathf.PerlinNoise(x * 0.12f, y * 0.2f) > 0.68f ? Darker(c, 0.93f) : c;
            });

            fish.Details.Add((f, p) =>
            {
                // Les cinq fentes branchiales, courbes.
                float cy = f.CenterY;
                for (int i = 0; i < 5; i++)
                {
                    float x0 = 208f + i * 4.5f;
                    for (float y = cy - 18f + i; y <= cy + 14f - i; y += 0.5f)
                    {
                        int x = Mathf.RoundToInt(x0 - Mathf.Pow((y - cy) / 16f, 2f) * 3f);
                        if (f.InBody(x, Mathf.RoundToInt(y))) p[x, Mathf.RoundToInt(y)] = Color.Lerp(p[x, Mathf.RoundToInt(y)], C(0.18f, 0.20f, 0.24f), 0.75f);
                    }
                }

                // La narine, sur le museau.
                PixelArt.Set(p, 291, Mathf.RoundToInt(cy + 16f), C(0.14f, 0.15f, 0.18f));
                PixelArt.Set(p, 292, Mathf.RoundToInt(cy + 16f), C(0.14f, 0.15f, 0.18f));
            });

            // Les couleurs de la photo : un gris neutre (sans reflets bleus ni dorés), et un ventre bien blanc sous la limite.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                for (int x = 0; x < f.Width; x++)
                {
                    float top = cy + f.UpperAt(x), bottom = cy - f.LowerAt(x);
                    float line = 0.5f + 0.05f * Mathf.Sin(x * 0.21f) + 0.03f * Mathf.Sin(x * 0.57f) - Mathf.InverseLerp(220f, 286f, x) * 0.06f;
                    for (int y = 0; y < f.Height; y++)
                    {
                        if (!f.InBody(x, y) || p[x, y].a < 0.5f) continue;
                        float t = (top - y) / Mathf.Max(1f, top - bottom);
                        float g = p[x, y].grayscale;
                        g = t > line + 0.04f ? Mathf.Lerp(0.74f, 0.96f, Mathf.InverseLerp(0.3f, 0.9f, g)) : Mathf.Lerp(0.30f, 0.66f, Mathf.InverseLerp(0.2f, 0.9f, g));
                        p[x, y] = new Color(g * 1.0f, g * 1.0f, g * 1.02f, 1f);
                    }
                }
            });
            // Les nageoires, derrière le corps.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var tail = CreatureShapes.Poly(
                    new Vector2(62f, cy + 6f), new Vector2(46f, cy + 22f), new Vector2(26f, cy + 42f), new Vector2(6f, cy + 61f),
                    new Vector2(14f, cy + 48f), new Vector2(26f, cy + 28f), new Vector2(38f, cy + 8f), new Vector2(40f, cy + 2f),
                    new Vector2(36f, cy - 8f), new Vector2(28f, cy - 24f), new Vector2(20f, cy - 41f), new Vector2(36f, cy - 28f),
                    new Vector2(50f, cy - 16f), new Vector2(62f, cy - 6f));
                void Fan(Func<float, float, bool> shape, Vector2 origin, float shadow, BeastPart part)
                {
                    if (Cutting) BeastCutter.Active.Behind(f.Width, f.Height, q => FinFan(f, q, shape, origin, fin, ray, edge, shadow, true), part);
                    else FinFan(f, p, shape, origin, fin, ray, edge, shadow, false);
                }

                Still(p, "Corps");
                Fan(tail, new Vector2(64f, cy), 0.25f, new BeastPart { Name = "Queue", Move = BeastMove.Fold, Pivot = new Vector2(62f, cy), Amount = 0.45f });
                Fan(CreatureShapes.Poly(new Vector2(186f, cy + 28f), new Vector2(170f, cy + 42f), new Vector2(152f, cy + 57f), new Vector2(150f, cy + 49f), new Vector2(152f, cy + 37f), new Vector2(146f, cy + 25f)),
                    new Vector2(166f, cy + 28f), 0.25f, Limb("Dorsale", new Vector2(166f, cy + 28f), 3f, 34f, 0.8f, 0.6f, 0f));
                Fan(CreatureShapes.Poly(new Vector2(90f, cy + 17f), new Vector2(82f, cy + 25f), new Vector2(76f, cy + 25f), new Vector2(77f, cy + 14f)),
                    new Vector2(84f, cy + 16f), 0.2f, Limb("Petite dorsale", new Vector2(84f, cy + 14f), 9f, 14f, 0.5f, 0.5f, 1f));
                Fan(CreatureShapes.Poly(new Vector2(132f, cy - 24f), new Vector2(120f, cy - 34f), new Vector2(113f, cy - 35f), new Vector2(116f, cy - 22f)),
                    new Vector2(124f, cy - 24f), 0.2f, Limb("Pelvienne", new Vector2(124f, cy - 22f), 10f, 16f, 0.5f, 0.5f, 2f));
                Fan(CreatureShapes.Poly(new Vector2(86f, cy - 14f), new Vector2(78f, cy - 22f), new Vector2(72f, cy - 21f), new Vector2(74f, cy - 12f)),
                    new Vector2(80f, cy - 13f), 0.2f, Limb("Anale", new Vector2(80f, cy - 11f), 9f, 12f, 0.5f, 0.5f, 1.4f));
            });

            // La gueule grande ouverte : mâchoire du bas abaissée, gencives rouges, dents triangulaires, gorge noire.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var corner = new Vector2(238f, cy - 4f);
                var upperFront = new Vector2(286f, cy + 8f);
                var lowerFront = new Vector2(276f, cy - 33f);
                var jaw = CreatureShapes.Poly(
                    new Vector2(230f, cy - 37f), new Vector2(246f, cy - 40f), new Vector2(260f, cy - 42f), new Vector2(271f, cy - 41f),
                    new Vector2(278f, cy - 38f), new Vector2(281f, cy - 34f), lowerFront, corner, new Vector2(232f, cy - 10f));
                var gape = CreatureShapes.Poly(corner, upperFront, new Vector2(286f, cy + 1f), new Vector2(283f, cy - 14f), lowerFront);
                for (int pass = 0; pass < 2; pass++)
                for (int x = 200; x < f.Width; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    bool inJaw = jaw(x + 0.5f, y + 0.5f);
                    if (pass == 1 && inJaw)
                    {
                        float k = Mathf.InverseLerp(cy - 42f, cy - 8f, y);
                        Color c = Color.Lerp(Darker(white, 0.82f), white, k);
                        if (Hash(x, y, 61) > 0.95f) c = Darker(c, 0.94f);
                        if (p[x, y].a > 0.5f && x < 248) c = Color.Lerp(p[x, y], c, Mathf.InverseLerp(230f, 248f, x));   // fondu avec la gorge
                        p[x, y] = c;
                    }
                    else if (pass == 0 && !inJaw && gape(x + 0.5f, y + 0.5f))
                    {
                        // Gencives en bordure, puis le fond qui s'enfonce vers le noir.
                        float dUp = DistToSegment(new Vector2(x, y), corner, upperFront);
                        float dLow = DistToSegment(new Vector2(x, y), corner, lowerFront);
                        float d = Mathf.Min(dUp, dLow);
                        if (Cutting && dLow < dUp) continue;   // la gencive du bas suit la mâchoire
                        Color c = d < 3.2f ? Color.Lerp(gum, Darker(gum, 0.75f), d / 3.2f)
                            : PixelArt.Clear;   // le fond de la gueule reste vide
                        p[x, y] = c;
                    }
                }

                if (Cutting)
                {
                    for (int x = 200; x < f.Width; x++)
                    for (int y = 0; y < f.Height; y++)
                        if (!jaw(x + 0.5f, y + 0.5f) && gape(x + 0.5f, y + 0.5f) && DistToSegment(new Vector2(x, y), corner, lowerFront) < 3.2f) p[x, y] = Darker(gum, 0.9f);
                }

                // Les lèvres : bord clair autour de la gueule.
                for (float t = 0f; t <= 1f; t += 0.01f)
                {
                    var a = Vector2.Lerp(corner, upperFront, t);
                    PixelArt.Set(p, Mathf.RoundToInt(a.x), Mathf.RoundToInt(a.y) + 1, white);
                }

                for (float t = 0f; t <= 1f; t += 0.01f)
                {
                    var b = Vector2.Lerp(corner, lowerFront, t);
                    PixelArt.Set(p, Mathf.RoundToInt(b.x) + 1, Mathf.RoundToInt(b.y), white);
                }

                // Les dents : grands triangles blancs plantés dans la gencive, pointés vers l'intérieur.
                void Tooth(Vector2 root, Vector2 dir, float length, float half)
                {
                    dir.Normalize();
                    var side = new Vector2(-dir.y, dir.x);
                    for (float s = 0f; s <= length; s += 0.3f)
                    {
                        float w = Mathf.Lerp(half, 0.1f, s / length);
                        for (float o = -w; o <= w; o += 0.3f)
                        {
                            var q = root + dir * s + side * o;
                            Color c = o > 0f ? C(0.98f, 0.97f, 0.92f) : C(0.84f, 0.82f, 0.76f);
                            if (Mathf.Abs(Mathf.Abs(o) - w) < 0.3f && Mathf.RoundToInt(s * 2f) % 2 == 0) c = C(0.70f, 0.66f, 0.60f);   // dentelure
                            PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), c);
                        }
                    }
                }

                Vector2 upDir = Vector2.Perpendicular(upperFront - corner).normalized;
                if (upDir.y > 0f) upDir = -upDir;
                for (int i = 0; i < 10; i++)
                {
                    float t = (i + 0.6f) / 10.4f;
                    Tooth(Vector2.Lerp(corner, upperFront, t) - upDir * -1f, upDir, Mathf.Lerp(3f, 6.5f, t), Mathf.Lerp(1.3f, 2.2f, t));
                }

                Vector2 lowDir = Vector2.Perpendicular(lowerFront - corner).normalized;
                if (lowDir.x < 0f) lowDir = -lowDir;
                for (int i = 0; i < 9; i++)
                {
                    float t = (i + 0.6f) / 9.4f;
                    Tooth(Vector2.Lerp(corner, lowerFront, t) - lowDir * 1f, lowDir, Mathf.Lerp(3f, 6.5f, t), Mathf.Lerp(1.3f, 2.2f, t));
                }

                bool Below(int x, int y) => x >= 226 && DistToSegment(new Vector2(x, y), corner, lowerFront) < DistToSegment(new Vector2(x, y), corner, upperFront) && y < cy + 2f || jaw(x + 0.5f, y + 0.5f);
                Still(p, "Tête", (x, y) => !Below(x, y));
                Jaw(p, corner, 25f, -25f, 44f);
            });

            // Les pectorales, par-dessus : grandes faux grises.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                FinFan(f, p, CreatureShapes.Poly(new Vector2(216f, cy - 26f), new Vector2(200f, cy - 40f), new Vector2(180f, cy - 54f), new Vector2(158f, cy - 66f),
                        new Vector2(166f, cy - 56f), new Vector2(184f, cy - 42f), new Vector2(196f, cy - 32f)),
                    new Vector2(208f, cy - 28f), fin, ray, edge, 0.3f, true);
                Swing(p, "Pectorale", new Vector2(210f, cy - 28f), 10f, 64f, 0.5f, 0.9f, 0.6f, 0.5f);
            });
            Swims(fish, 205f, 6f, 1.5f, 2.6f, 9f, C(0.36f, 0.38f, 0.40f));
            return fish;
        }

        private static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
            return Vector2.Distance(p, a + ab * t);
        }

        /// <summary>Centre et rayon de la spirale de dents sur le dessin de l'Helicoprion (à la pointe de la mâchoire du bas).</summary>
        private static readonly Vector2 WhorlOffset = new Vector2(268f, -27f);
        private const float WhorlRadius = 14f;

        /// <summary>Helicoprion : requin élancé gris bleu au long rostre pointu ; à la pointe de la mâchoire du bas, sa célèbre spirale de dents enroulée.</summary>
        private static DetailedFish Helicoprion()
        {
            var fin = C(0.60f, 0.58f, 0.56f);
            var ray = C(0.54f, 0.52f, 0.50f);
            var edge = C(0.72f, 0.70f, 0.66f);
            var tailFin = C(0.30f, 0.32f, 0.34f);
            var white = C(0.91f, 0.91f, 0.87f);
            var gum = C(0.62f, 0.54f, 0.54f);
            var fish = new DetailedFish
            {
                Width = 300, Height = 130, CenterY = 64f,
                Upper = V((66, 5f), (80, 9f), (100, 17f), (125, 25f), (150, 30f), (175, 31f), (200, 29f), (222, 24f), (240, 18f), (255, 13f), (268, 9f), (280, 6f), (290, 3.5f), (298, 2f)),
                Lower = V((66, 5f), (80, 8f), (100, 15f), (125, 22f), (150, 27f), (175, 29f), (200, 27f), (222, 22f), (234, 19f), (240, 13f), (246, 5f), (256, 1.5f), (270, 0.5f), (285, 0f), (298, -0.5f)),
                LowerCanRise = true,
                Back = C(0.38f, 0.48f, 0.52f), Flank = C(0.56f, 0.65f, 0.67f), Belly = white, FlankStart = 0.3f, BellyStart = 0.62f, ScaleTexture = false,
                Caudal = null,
                EyeX = 246, EyeYOffset = 8f, EyeRadius = 2, Iris = C(0.10f, 0.10f, 0.10f),
                GillX = 0, MouthXStart = 0, MouthXEnd = 0, Seed = 7401,
                OutlineColor = C(0.10f, 0.12f, 0.14f),
            };

            // Dos gris bleu parcouru d'un fin réseau plus sombre, ventre blanc à la limite irrégulière.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float line = 0.56f + 0.04f * Mathf.Sin(x * 0.18f) + 0.025f * Mathf.Sin(x * 0.51f) - Mathf.InverseLerp(215f, 260f, x) * 0.12f;
                if (t > line + 0.04f) return white;
                if (t > line) return Color.Lerp(c, white, 0.55f);
                float gx = x * 0.16f, gy = y * 0.26f;
                int ix = Mathf.FloorToInt(gx), iy = Mathf.FloorToInt(gy);
                float d1 = 9f, d2 = 9f;
                for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    float px = ix + i + Hash(ix + i, iy + j, 41), py = iy + j + Hash(ix + i, iy + j, 43);
                    float d = (px - gx) * (px - gx) + (py - gy) * (py - gy);
                    if (d < d1) { d2 = d1; d1 = d; }
                    else if (d < d2) d2 = d;
                }

                float net = Mathf.Sqrt(d2) - Mathf.Sqrt(d1);
                if (net < 0.13f && t < line - 0.05f) return Color.Lerp(c, Darker(c, 0.72f), 1f - t / line * 0.6f);
                return c;
            });

            fish.Details.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Cinq fentes branchiales, petites et courbes, derrière la bouche.
                for (int i = 0; i < 5; i++)
                {
                    float x0 = 214f + i * 4f;
                    for (float y = cy - 14f + i * 0.5f; y <= cy + 2f - i * 0.5f; y += 0.5f)
                    {
                        int x = Mathf.RoundToInt(x0 - Mathf.Pow((y - cy + 6f) / 9f, 2f) * 2f), yy = Mathf.RoundToInt(y);
                        if (f.InBody(x, yy)) p[x, yy] = Color.Lerp(p[x, yy], C(0.20f, 0.22f, 0.26f), 0.7f);
                    }
                }

                // Le rostre : clair dessous, piqué de pores sombres.
                for (int x = 250; x < 298; x++)
                for (int y = Mathf.RoundToInt(cy - 1f); y < Mathf.RoundToInt(cy + f.UpperAt(x)); y++)
                {
                    if (!f.InBody(x, y)) continue;
                    if (y < cy + 2f) p[x, y] = Color.Lerp(p[x, y], white, 0.6f);
                    else if (Hash(x, y, 77) > 0.93f) p[x, y] = Darker(p[x, y], 0.62f);
                }

                PixelArt.Set(p, 287, Mathf.RoundToInt(cy + 3f), C(0.14f, 0.15f, 0.18f));
                PixelArt.Set(p, 288, Mathf.RoundToInt(cy + 3f), C(0.14f, 0.15f, 0.18f));
            });

            // Les nageoires derrière le corps : queue en croissant au long lobe du haut sombre, dorsale haute, pelvienne, anale.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var tail = CreatureShapes.Poly(
                    new Vector2(70f, cy + 5f), new Vector2(58f, cy + 20f), new Vector2(44f, cy + 40f), new Vector2(26f, cy + 63f),
                    new Vector2(34f, cy + 44f), new Vector2(44f, cy + 22f), new Vector2(50f, cy + 6f), new Vector2(49f, cy - 4f),
                    new Vector2(43f, cy - 14f), new Vector2(36f, cy - 28f), new Vector2(48f, cy - 20f), new Vector2(60f, cy - 10f), new Vector2(70f, cy - 5f));
                FinFan(f, p, tail, new Vector2(72f, cy), tailFin, Darker(tailFin, 0.9f), C(0.44f, 0.46f, 0.48f), 0.2f, false, Tail(new Vector2(70f, cy), 0.45f));
                FinFan(f, p, CreatureShapes.Poly(new Vector2(186f, cy + 28f), new Vector2(172f, cy + 44f), new Vector2(156f, cy + 60f), new Vector2(150f, cy + 61f),
                        new Vector2(150f, cy + 48f), new Vector2(146f, cy + 28f)),
                    new Vector2(166f, cy + 28f), fin, ray, edge, 0.25f, false, Limb("Dorsale", new Vector2(166f, cy + 28f), 3f, 34f));
                FinFan(f, p, CreatureShapes.Poly(new Vector2(138f, cy - 22f), new Vector2(126f, cy - 31f), new Vector2(112f, cy - 40f), new Vector2(114f, cy - 30f), new Vector2(118f, cy - 20f)),
                    new Vector2(128f, cy - 22f), fin, ray, edge, 0.2f, false, Limb("Pelvienne", new Vector2(129f, cy - 20f), 10f, 24f, 0.5f, 0.6f, 2f));
                FinFan(f, p, CreatureShapes.Poly(new Vector2(98f, cy - 14f), new Vector2(90f, cy - 22f), new Vector2(83f, cy - 23f), new Vector2(85f, cy - 12f)),
                    new Vector2(91f, cy - 14f), fin, ray, edge, 0.2f, false, Limb("Anale", new Vector2(92f, cy - 12f), 9f, 14f, 0.5f, 0.6f, 1f));
            });

            // La bouche entrouverte sous le rostre, et la mâchoire du bas qui porte la spirale de dents.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var corner = new Vector2(236f, cy - 9f);
                var jawTip = new Vector2(264f, cy - 14f);
                var jaw = CreatureShapes.Poly(corner, new Vector2(250f, cy - 12f), jawTip, new Vector2(268f, cy - 18f),
                    new Vector2(262f, cy - 25f), new Vector2(248f, cy - 25f), new Vector2(234f, cy - 22f), new Vector2(226f, cy - 18f));
                var gape = CreatureShapes.Poly(corner, new Vector2(246f, cy - 5f), new Vector2(258f, cy - 1.5f), new Vector2(270f, cy - 1f), jawTip, new Vector2(250f, cy - 12f));
                Still(p, "Corps");
                for (int x = 220; x < 280; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    if (jaw(x + 0.5f, y + 0.5f))
                    {
                        Color c = y > cy - 15f ? Color.Lerp(fish.Flank, white, 0.4f) : white;
                        if (y < cy - 22f) c = Darker(c, 0.9f);
                        if (p[x, y].a > 0.5f && x < 238) c = Color.Lerp(p[x, y], c, Mathf.InverseLerp(226f, 238f, x));
                        p[x, y] = c;
                    }
                    else if (gape(x + 0.5f, y + 0.5f))
                    {
                        float d = Mathf.Min(Mathf.Abs(y - (cy - 1.5f)), DistToSegment(new Vector2(x, y), corner, jawTip));
                        p[x, y] = d < 2.5f ? Color.Lerp(gum, Darker(gum, 0.7f), d / 2.5f) : PixelArt.Clear;
                    }
                }

                // Quelques petites dents sous le rostre.
                for (int i = 0; i < 6; i++)
                {
                    int x = 244 + i * 4;
                    int y = Mathf.RoundToInt(cy - 3f + Mathf.InverseLerp(244f, 266f, x) * 1.5f);
                    PixelArt.Set(p, x, y, C(0.96f, 0.95f, 0.90f));
                    PixelArt.Set(p, x, y - 1, C(0.86f, 0.84f, 0.78f));
                }

                bool Low(int x, int y) => jaw(x + 0.5f, y + 0.5f) || gape(x + 0.5f, y + 0.5f) && y < cy - 4f && DistToSegment(new Vector2(x, y), corner, jawTip) < 2.5f;
                Still(p, "Tête", (x, y) => !Low(x, y));
                ToothWhorl(p, new Vector2(WhorlOffset.x, cy + WhorlOffset.y), WhorlRadius,
                    C(0.98f, 0.97f, 0.92f), C(0.80f, 0.78f, 0.72f), C(0.84f, 0.78f, 0.76f), C(0.40f, 0.36f, 0.36f), Mathf.PI * 0.85f);
                Jaw(p, corner, 9f, -17f, 24f);
            });

            // La pectorale, par-dessus : grande faux pointée vers l'arrière.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                FinFan(f, p, CreatureShapes.Poly(new Vector2(216f, cy - 15f), new Vector2(204f, cy - 28f), new Vector2(188f, cy - 44f), new Vector2(170f, cy - 57f),
                        new Vector2(178f, cy - 45f), new Vector2(192f, cy - 29f), new Vector2(200f, cy - 18f)),
                    new Vector2(208f, cy - 17f), fin, ray, edge, 0.3f, true, Limb("Pectorale", new Vector2(209f, cy - 18f), 11f, 56f, 0.5f, 0.9f, 0.5f, 0.5f));
            });
            Swims(fish, 200f, 7f, 1.5f, 2.6f, 9f, C(0.38f, 0.46f, 0.50f));
            return fish;
        }

        /// <summary>
        /// La spirale de dents de l'Helicoprion : une bande de racines enroulée (environ trois tours) d'où sortent des dents
        /// triangulaires pointées vers l'extérieur, de plus en plus petites vers le centre.
        /// </summary>
        private static void ToothWhorl(Color[,] p, Vector2 c, float rMax, Color enamel, Color enamelShade, Color root, Color seam, float start = Mathf.PI * 0.5f)
        {
            const float k = 0.11f;
            const float teethPerTurn = 13f;
            float twoPi = Mathf.PI * 2f;
            float reach = rMax * 1.25f;
            for (int x = Mathf.FloorToInt(c.x - reach); x <= Mathf.CeilToInt(c.x + reach); x++)
            for (int y = Mathf.FloorToInt(c.y - reach); y <= Mathf.CeilToInt(c.y + reach); y++)
            {
                if (x < 0 || y < 0 || x >= p.GetLength(0) || y >= p.GetLength(1)) continue;
                float dx = x + 0.5f - c.x, dy = y + 0.5f - c.y;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                // Paramètre de la spirale (sens horaire depuis l'angle de départ) pour ce point.
                float a0 = Mathf.Repeat(start - Mathf.Atan2(dy, dx), twoPi);
                for (int n = 0; n < 6; n++)
                {
                    float aOut = a0 + twoPi * n, aIn = aOut + twoPi;
                    float rOut = rMax * Mathf.Exp(-k * aOut), rIn = rMax * Mathf.Exp(-k * aIn);
                    if (rOut < 1.6f) break;
                    float band = rOut - rIn;
                    if (d > rOut + band * 0.55f) break;
                    if (d > rOut)
                    {
                        // Couronne d'une dent de ce tour, au-delà de sa racine.
                        float h = (d - rOut) / (band * 0.55f);
                        float s = aOut * teethPerTurn / twoPi + h * 0.35f;
                        float fr = Mathf.Repeat(s, 1f);
                        if (Mathf.Abs(fr - 0.5f) * 2f < 1f - h)
                            p[x, y] = fr < 0.5f ? enamel : enamelShade;
                        break;
                    }

                    if (d > rIn + band * 0.55f || n == 5 || rIn < 1.6f)
                    {
                        // La racine de ce tour, avec la jointure entre deux dents.
                        float fr = Mathf.Repeat(aOut * teethPerTurn / twoPi, 1f);
                        Color col = fr < 0.12f ? seam : Color.Lerp(root, Darker(root, 0.85f), Mathf.InverseLerp(rOut, rIn, d));
                        if (d > rOut - 0.9f) col = Darker(col, 0.8f);
                        p[x, y] = col;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Tiktaalik : long poisson presque amphibien, tête plate de crocodile aux yeux sur le dessus, sans dorsale ; écailles
        /// brun olive tachetées de brun sombre, ventre jaune ; pectorales et pelviennes charnues en pattes terminées par un
        /// éventail de rayons ; queue effilée bordée d'une frange de nageoire.
        /// </summary>
        private static DetailedFish Tiktaalik()
        {
            var fin = C(0.50f, 0.42f, 0.24f);
            var ray = C(0.40f, 0.32f, 0.18f);
            var edge = C(0.72f, 0.62f, 0.38f);
            var spot = C(0.20f, 0.14f, 0.08f);
            var lip = C(0.90f, 0.72f, 0.26f);
            var fish = new DetailedFish
            {
                Width = 300, Height = 104, CenterY = 54f,
                Upper = V((16, 1.2f), (40, 3f), (70, 5.5f), (100, 8.5f), (130, 12f), (160, 15.5f), (190, 18.5f), (215, 20f), (232, 19.5f), (244, 17.5f), (252, 17f), (258, 15.5f), (266, 11f), (276, 8f), (287, 5f), (296, 2f)),
                Lower = V((16, 1.2f), (40, 2.5f), (70, 4.5f), (100, 7.5f), (130, 11f), (160, 14.5f), (190, 17.5f), (215, 18.5f), (232, 16.5f), (250, 13f), (265, 10f), (280, 7f), (292, 4f), (296, 2f)),
                Back = C(0.30f, 0.24f, 0.13f), Flank = C(0.48f, 0.37f, 0.20f), Belly = C(0.86f, 0.70f, 0.38f), FlankStart = 0.32f, BellyStart = 0.72f,
                Caudal = null,
                EyeX = 253, EyeYOffset = 13f, EyeRadius = 2, Iris = C(0.62f, 0.46f, 0.16f),
                GillX = 0, MouthXStart = 0, MouthXEnd = 0, Seed = 7601,
                OutlineColor = C(0.12f, 0.08f, 0.04f),
            };

            // Grandes taches brun sombre, irrégulières, comme un léopard étiré ; plus serrées sur le dos.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t > 0.74f) return c;
                float gx = x * 0.07f, gy = y * 0.15f;
                int ix = Mathf.FloorToInt(gx), iy = Mathf.FloorToInt(gy);
                float d1 = 9f;
                for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    float px = ix + i + Hash(ix + i, iy + j, 51), py = iy + j + Hash(ix + i, iy + j, 53);
                    d1 = Mathf.Min(d1, (px - gx) * (px - gx) + (py - gy) * (py - gy));
                }

                float wobble = Mathf.PerlinNoise(x * 0.25f, y * 0.25f) * 0.22f - 0.06f;
                float size = Mathf.Lerp(0.2f, 0.1f, t);
                if (d1 + wobble < size) return Color.Lerp(c, spot, 0.8f);
                if (d1 + wobble < size + 0.04f) return Color.Lerp(c, spot, 0.4f);
                return c;
            });

            fish.Details.Add((f, p) =>
            {
                float cy = f.CenterY;
                // La gueule : longue fente presque droite, lèvre jaune dessous, quelques petites dents.
                for (int x = 248; x <= 295; x++)
                {
                    float y = cy - 3f - Mathf.InverseLerp(295f, 248f, x) * 2.5f;
                    int yy = Mathf.RoundToInt(y);
                    if (!f.InBody(x, yy)) continue;
                    p[x, yy] = C(0.16f, 0.10f, 0.06f);
                    if (f.InBody(x, yy - 1)) p[x, yy - 1] = lip;
                    if (f.InBody(x, yy - 2) && x > 256) p[x, yy - 2] = Color.Lerp(p[x, yy - 2], lip, 0.5f);
                    if (x % 5 == 0 && f.InBody(x, yy + 1)) p[x, yy + 1] = C(0.92f, 0.88f, 0.76f);
                }

                // Le crâne plat : bourrelets autour de l'œil, petites plaques, narine au bout.
                for (int x = 236; x < 296; x++)
                for (int y = Mathf.RoundToInt(cy); y < cy + 18f; y++)
                {
                    if (!f.InBody(x, y)) continue;
                    float n = Mathf.PerlinNoise(x * 0.4f + 3f, y * 0.4f);
                    if (Mathf.Abs(n - 0.5f) < 0.03f) p[x, y] = Darker(p[x, y], 0.75f);
                }

                PixelArt.Set(p, 292, Mathf.RoundToInt(cy + 1f), C(0.14f, 0.10f, 0.06f));
                PixelArt.Set(p, 291, Mathf.RoundToInt(cy + 1f), C(0.14f, 0.10f, 0.06f));
            });

            fish.Overlays.Add((f, p) =>
            {
                bool Chin(int x, int y) => x >= 248 && y < Mathf.RoundToInt(f.CenterY - 3f - Mathf.InverseLerp(295f, 248f, x) * 2.5f);
                Still(p, "Corps", (x, y) => !Chin(x, y));
                Jaw(p, new Vector2(249f, f.CenterY - 5.5f), 0f, -13f, 14f, null, 0.55f);
            });

            // La frange de nageoire autour de la queue effilée.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var fringe = CreatureShapes.Poly(
                    new Vector2(124f, cy + 11f), new Vector2(100f, cy + 14f), new Vector2(72f, cy + 15f), new Vector2(44f, cy + 12f), new Vector2(20f, cy + 6f), new Vector2(2f, cy + 1f),
                    new Vector2(20f, cy - 5f), new Vector2(44f, cy - 10f), new Vector2(70f, cy - 12f), new Vector2(92f, cy - 11f), new Vector2(108f, cy - 8f));
                FinFan(f, p, fringe, new Vector2(80f, cy), fin, ray, edge, 0.2f, false, new BeastPart { Name = "Frange" });
            });

            // Les nageoires-pattes : lobe charnu tacheté, puis éventail de rayons en palette, couchés vers l'arrière.
            void Limb(Color[,] p, DetailedFish f, Vector2 shoulder, Vector2 elbow, Vector2 wrist, float r0, float r1, Func<float, float, bool> fan, Vector2 fanOrigin)
            {
                FinFan(f, p, fan, fanOrigin, fin, ray, edge, 0.2f, true);
                foreach (var (a, b, ra, rb) in new[] { (shoulder, elbow, r0, (r0 + r1) * 0.5f), (elbow, wrist, (r0 + r1) * 0.5f, r1) })
                {
                    var shape = Taper(a, b, ra, rb);
                    for (int x = Mathf.FloorToInt(Mathf.Min(a.x, b.x) - ra - 1); x <= Mathf.CeilToInt(Mathf.Max(a.x, b.x) + ra + 1); x++)
                    for (int y = Mathf.FloorToInt(Mathf.Min(a.y, b.y) - ra - 1); y <= Mathf.CeilToInt(Mathf.Max(a.y, b.y) + ra + 1); y++)
                    {
                        if (!shape(x + 0.5f, y + 0.5f)) continue;
                        float d = DistToSegment(new Vector2(x + 0.5f, y + 0.5f), a, b) / Mathf.Max(ra, rb);
                        Color c = Shade(fish.Flank, Mathf.Lerp(1.12f, 0.72f, Mathf.Clamp01(d + (y < (a.y + b.y) * 0.5f ? 0.3f : -0.2f))));
                        if (Hash(x / 3, y / 3, 71) > 0.72f) c = Color.Lerp(c, spot, 0.6f);
                        if (Hash(x, y, 72) > 0.9f) c = Darker(c, 0.88f);
                        PixelArt.Set(p, x, y, c);
                    }
                }
            }

            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                Still(p, "Corps");
                // Pelvienne, plus petite, vers l'arrière.
                Limb(p, f, new Vector2(126f, cy - 8f), new Vector2(120f, cy - 12f), new Vector2(114f, cy - 16f), 5f, 3f,
                    CreatureShapes.Poly(new Vector2(118f, cy - 13f), new Vector2(104f, cy - 20f), new Vector2(94f, cy - 25f), new Vector2(102f, cy - 27f), new Vector2(114f, cy - 23f), new Vector2(120f, cy - 17f)),
                    new Vector2(114f, cy - 16f));
                Swing(p, "Patte arrière", new Vector2(126f, cy - 8f), 15f, 34f, 0.3f, 0.5f, 2.4f);
                // Pectorale : épaule, coude plié, poignet, et l'éventail de rayons au bout.
                Limb(p, f, new Vector2(226f, cy - 9f), new Vector2(218f, cy - 17f), new Vector2(210f, cy - 24f), 7f, 4f,
                    CreatureShapes.Poly(new Vector2(214f, cy - 20f), new Vector2(200f, cy - 28f), new Vector2(186f, cy - 35f), new Vector2(178f, cy - 40f), new Vector2(190f, cy - 41f), new Vector2(204f, cy - 37f), new Vector2(214f, cy - 30f), new Vector2(218f, cy - 24f)),
                    new Vector2(210f, cy - 24f));
                Swing(p, "Patte avant", new Vector2(226f, cy - 9f), 15f, 52f, 0.3f, 0.5f, 0f);
            });
            Swims(fish, 215f, 9f, 2f, 3.4f, 0f, C(0.34f, 0.27f, 0.14f));
            return fish;
        }

        /// <summary>
        /// Mawsonia : cœlacanthe géant au corps massif gris bleu et olive marbré de clair, grosse tête cuirassée (opercule en
        /// arcs), gueule ouverte ; première dorsale en éventail, nageoires lobées sur des moignons charnus (seconde dorsale,
        /// pectorale, pelvienne, anale) et queue à trois lobes rayée.
        /// </summary>
        private static DetailedFish Mawsonia()
        {
            var fin = C(0.46f, 0.44f, 0.30f);
            var ray = C(0.30f, 0.28f, 0.18f);
            var edge = C(0.70f, 0.68f, 0.52f);
            var flesh = C(0.52f, 0.52f, 0.42f);
            var pale = C(0.78f, 0.76f, 0.62f);
            var gum = C(0.36f, 0.32f, 0.30f);
            var fish = new DetailedFish
            {
                Width = 300, Height = 160, CenterY = 76f,
                Upper = V((22, 5f), (36, 9f), (52, 15f), (70, 24f), (90, 33f), (110, 40f), (135, 44f), (163, 45f), (190, 42f), (205, 38f), (222, 31f), (238, 23f), (252, 18f), (266, 14f), (280, 9f), (289, 4f), (294, -1f), (296, -6f)),
                Lower = V((22, 4f), (36, 8f), (52, 14f), (70, 22f), (90, 32f), (113, 40f), (140, 44f), (163, 45.5f), (190, 45.5f), (213, 45f), (232, 43f), (244, 40f), (250, 30f), (256, 22f), (266, 17f), (280, 14f), (290, 12f), (296, 10f)),
                LowerCanRise = true,
                Back = C(0.38f, 0.43f, 0.47f), Flank = C(0.52f, 0.53f, 0.45f), Belly = C(0.70f, 0.69f, 0.58f), FlankStart = 0.3f, BellyStart = 0.72f,
                Caudal = null,
                EyeX = 266, EyeYOffset = 1f, EyeRadius = 3, Iris = C(0.66f, 0.66f, 0.36f),
                GillX = 222, GillStrength = 0.05f, MouthXStart = 0, MouthXEnd = 0, Seed = 7701,
                OutlineColor = C(0.12f, 0.12f, 0.10f),
            };

            // Marbrures claires sur le flanc, et une bande sombre le long de la ligne latérale jusqu'à la queue.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float n = Mathf.PerlinNoise(x * 0.07f + 3f, y * 0.11f);
                if (x < 240 && n > 0.66f) return Color.Lerp(c, pale, n > 0.72f ? 0.55f : 0.3f);
                if (x < 230 && Mathf.Abs(t - 0.48f - 0.03f * Mathf.Sin(x * 0.1f)) < 0.025f) return Darker(c, 0.78f);
                return c;
            });

            fish.Details.Add((f, p) =>
            {
                float cy = f.CenterY;
                // L'opercule et le préopercule : deux grands arcs, convexes vers l'arrière.
                foreach (var (r, k) in new[] { (36f, 0.7f), (27f, 0.82f) })
                {
                    var center = new Vector2(252f, cy - 6f);
                    for (float a = -1.9f; a <= 1.9f; a += 0.01f)
                    {
                        int x = Mathf.RoundToInt(center.x - Mathf.Cos(a) * r), y = Mathf.RoundToInt(center.y + Mathf.Sin(a) * r * 1.05f);
                        if (!f.InBody(x, y)) continue;
                        p[x, y] = Darker(p[x, y], k);
                    }
                }

                // Les plaques du crâne : sutures fines, et la joue sous l'œil.
                for (int x = 222; x < 296; x++)
                for (int y = Mathf.RoundToInt(cy - 30f); y < cy + 30f; y++)
                {
                    if (!f.InBody(x, y)) continue;
                    float n = Mathf.PerlinNoise(x * 0.16f + 9f, y * 0.16f);
                    if (Mathf.Abs(n - 0.5f) < 0.018f) p[x, y] = Darker(p[x, y], 0.8f);
                }

                for (float a = 0f; a < Mathf.PI; a += 0.02f)
                {
                    int x = Mathf.RoundToInt(266f - Mathf.Sin(a) * 18f), y = Mathf.RoundToInt(cy - 6f - Mathf.Cos(a) * 6f);
                    if (f.InBody(x, y)) p[x, y] = Darker(p[x, y], 0.82f);
                }

                PixelArt.Set(p, 290, Mathf.RoundToInt(cy - 4f), C(0.12f, 0.12f, 0.10f));
            });

            // Nageoires derrière le corps : queue à trois lobes, première dorsale en éventail, seconde dorsale et anale lobées.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Lobes du haut et du bas, attachés le long de l'arrière du corps, et le petit lobe du milieu.
                FinFan(f, p, CreatureShapes.Poly(new Vector2(80f, cy + 28f), new Vector2(60f, cy + 38f), new Vector2(40f, cy + 44f), new Vector2(22f, cy + 42f),
                        new Vector2(10f, cy + 32f), new Vector2(14f, cy + 20f), new Vector2(26f, cy + 6f), new Vector2(50f, cy + 14f)),
                    new Vector2(56f, cy + 8f), fin, ray, edge, 0.2f, false, Tail(new Vector2(80f, cy), 0.22f));
                FinFan(f, p, CreatureShapes.Poly(new Vector2(80f, cy - 26f), new Vector2(60f, cy - 36f), new Vector2(40f, cy - 42f), new Vector2(22f, cy - 40f),
                        new Vector2(10f, cy - 30f), new Vector2(14f, cy - 18f), new Vector2(26f, cy - 5f), new Vector2(50f, cy - 13f)),
                    new Vector2(56f, cy - 7f), fin, ray, edge, 0.2f, false, Tail(new Vector2(80f, cy), 0.22f));
                FinFan(f, p, CreatureShapes.Poly(new Vector2(26f, cy + 6f), new Vector2(12f, cy + 8f), new Vector2(3f, cy + 5f), new Vector2(1f, cy),
                        new Vector2(3f, cy - 4f), new Vector2(12f, cy - 6f), new Vector2(26f, cy - 5f)),
                    new Vector2(30f, cy + 1f), Darker(fin, 0.9f), ray, edge, 0.2f, false, Limb("Petit lobe", new Vector2(30f, cy + 1f), 14f, 30f, 0.5f, 0.8f));
                // Première dorsale en éventail.
                FinFan(f, p, CreatureShapes.Poly(new Vector2(206f, cy + 36f), new Vector2(196f, cy + 52f), new Vector2(180f, cy + 70f), new Vector2(168f, cy + 78f),
                        new Vector2(170f, cy + 64f), new Vector2(174f, cy + 48f), new Vector2(176f, cy + 43f)),
                    new Vector2(190f, cy + 38f), fin, ray, edge, 0.25f, false, Limb("Dorsale", new Vector2(192f, cy + 38f), 6f, 44f));
                // Seconde dorsale et anale, lobées.
                LobedFin(f, p, new Vector2(132f, cy + 40f), new Vector2(122f, cy + 49f), 6.5f, 4.5f, 34f, 10f, fin, ray, edge, fish.Flank, pale, false, 6f, Limb("Seconde dorsale", new Vector2(132f, cy + 40f), 15f, 46f, 0.3f, 0.8f, 1f));
                LobedFin(f, p, new Vector2(132f, cy - 38f), new Vector2(122f, cy - 47f), 6.5f, 4.5f, 34f, 10f, fin, ray, edge, fish.Flank, pale, false, -6f, Limb("Anale", new Vector2(132f, cy - 38f), 15f, 46f, 0.3f, 0.8f, 4.1f));
            });
            // La gueule ouverte : mâchoire du bas abaissée, bord de gencive sombre, fond vide.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                var corner = new Vector2(254f, cy - 21f);
                var snout = new Vector2(295f, cy - 9f);
                var chin = new Vector2(292f, cy - 32f);
                var jaw = CreatureShapes.Poly(corner, new Vector2(270f, cy - 26f), new Vector2(284f, cy - 29f), chin, new Vector2(293f, cy - 36f),
                    new Vector2(288f, cy - 40f), new Vector2(274f, cy - 42f), new Vector2(258f, cy - 44f), new Vector2(244f, cy - 44f), new Vector2(238f, cy - 40f));
                var gape = CreatureShapes.Poly(corner, new Vector2(270f, cy - 15f), new Vector2(284f, cy - 11f), snout, chin, new Vector2(284f, cy - 29f), new Vector2(270f, cy - 26f));
                Still(p, "Corps");
                for (int x = 230; x < f.Width; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    if (jaw(x + 0.5f, y + 0.5f))
                    {
                        Color c = Color.Lerp(Darker(fish.Belly, 0.85f), fish.Flank, Mathf.InverseLerp(cy - 44f, cy - 24f, y));
                        if (Hash(x, y, 63) > 0.93f) c = Darker(c, 0.9f);
                        if (y > cy - 30f && y < cy - 28f) c = Darker(c, 0.85f);
                        if (p[x, y].a > 0.5f && x < 246) c = Color.Lerp(p[x, y], c, Mathf.InverseLerp(236f, 246f, x));
                        p[x, y] = c;
                    }
                    else if (gape(x + 0.5f, y + 0.5f))
                    {
                        float d = Mathf.Min(DistToSegment(new Vector2(x, y), corner, snout), DistToSegment(new Vector2(x, y), corner, chin));
                        p[x, y] = d < 2.5f ? Color.Lerp(gum, Darker(gum, 0.7f), d / 2.5f) : PixelArt.Clear;
                    }
                }

                // De petites dents coniques le long des deux mâchoires.
                for (int i = 1; i < 9; i++)
                {
                    var u = Vector2.Lerp(corner, snout, i / 9f);
                    PixelArt.Set(p, Mathf.RoundToInt(u.x), Mathf.RoundToInt(u.y) - 1, C(0.92f, 0.90f, 0.82f));
                    var l = Vector2.Lerp(corner, chin, i / 9f);
                    PixelArt.Set(p, Mathf.RoundToInt(l.x) - 1, Mathf.RoundToInt(l.y) + 1, C(0.92f, 0.90f, 0.82f));
                }

                bool Low(int x, int y) => jaw(x + 0.5f, y + 0.5f) || gape(x + 0.5f, y + 0.5f) && DistToSegment(new Vector2(x, y), corner, chin) < DistToSegment(new Vector2(x, y), corner, snout);
                Still(p, "Tête", (x, y) => !Low(x, y));
                Jaw(p, corner, 17f, -21f, 30f);
            });

            // Par-dessus : pectorale et pelvienne lobées.
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                LobedFin(f, p, new Vector2(226f, cy - 16f), new Vector2(213f, cy - 20f), 7f, 5f, 42f, 11f, fin, ray, edge, fish.Flank, pale, true, -6f, Limb("Pectorale", new Vector2(226f, cy - 16f), 20f, 54f, 0.3f, 0.8f, 0f));
                LobedFin(f, p, new Vector2(186f, cy - 41f), new Vector2(177f, cy - 49f), 6.5f, 4.5f, 32f, 9f, fin, ray, edge, fish.Flank, pale, true, -6f, Limb("Pelvienne", new Vector2(186f, cy - 41f), 18f, 44f, 0.3f, 0.8f, 3.1f));
            });
            Swims(fish, 210f, 5f, 1.5f, 2.4f, 5f, C(0.40f, 0.43f, 0.42f));
            return fish;
        }

        /// <summary>
        /// Nageoire lobée de cœlacanthe : court moignon charnu écailleux de <paramref name="a"/> à <paramref name="b"/>, entouré
        /// d'une membrane à rayons qui naît sur ses côtés, s'élargit puis se termine en pointe arrondie, un peu recourbée vers l'arrière
        /// (<paramref name="sweep"/> : décalage latéral du bout, en pixels).
        /// </summary>
        private static void LobedFin(DetailedFish f, Color[,] p, Vector2 a, Vector2 b, float ra, float rb, float fanLength, float fanWidth,
            Color fin, Color ray, Color edge, Color flesh, Color speck, bool overBody, float sweep = 0f, BeastPart move = null)
        {
            if (Cutting && move != null)
            {
                if (!overBody)
                {
                    BeastCutter.Active.Behind(f.Width, f.Height, q => LobedFin(f, q, a, b, ra, rb, fanLength, fanWidth, fin, ray, edge, flesh, speck, true, sweep), move);
                    return;
                }

                Still(p, "Corps");
            }

            Vector2 dir = (b - a).normalized, side = new Vector2(-dir.y, dir.x);
            Vector2 start = Vector2.Lerp(a, b, 0.35f);
            float total = Vector2.Distance(start, b) + fanLength;
            var left = new System.Collections.Generic.List<Vector2>();
            var right = new System.Collections.Generic.List<Vector2>();
            for (int i = 0; i <= 16; i++)
            {
                float t = i / 16f;
                float w = Mathf.Lerp(rb + 1f, 0f, t) * (1f - t) + fanWidth * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.8f))), 0.8f);   // en feuille, pointue au bout
                Vector2 axis = start + dir * (total * t) + side * (sweep * t * t);
                left.Add(axis + side * w);
                right.Add(axis - side * w);
            }

            right.Reverse();
            left.AddRange(right);
            FinFan(f, p, CreatureShapes.Poly(left.ToArray()), a, fin, ray, edge, 0.25f, overBody);
            FleshyLobe(p, a, b, ra, rb, flesh, speck);
            if (move != null) BeastCutter.Active?.Cut(p, move);
        }

        /// <summary>Moignon charnu d'une nageoire lobée : éclairé dessus, ombré dessous, piqué d'écailles claires.</summary>
        private static void FleshyLobe(Color[,] p, Vector2 a, Vector2 b, float ra, float rb, Color flesh, Color speck)
        {
            var shape = Taper(a, b, ra, rb);
            float r = Mathf.Max(ra, rb);
            for (int x = Mathf.FloorToInt(Mathf.Min(a.x, b.x) - r - 1); x <= Mathf.CeilToInt(Mathf.Max(a.x, b.x) + r + 1); x++)
            for (int y = Mathf.FloorToInt(Mathf.Min(a.y, b.y) - r - 1); y <= Mathf.CeilToInt(Mathf.Max(a.y, b.y) + r + 1); y++)
            {
                if (x < 0 || y < 0 || x >= p.GetLength(0) || y >= p.GetLength(1) || !shape(x + 0.5f, y + 0.5f)) continue;
                var q = new Vector2(x + 0.5f, y + 0.5f);
                float d = DistToSegment(q, a, b) / r;
                float light = Mathf.Lerp(0.9f, 0.66f, Mathf.Clamp01(d * d + (q.y < (a.y + b.y) * 0.5f ? 0.2f : 0f)));
                Color c = Shade(flesh, light);
                if ((x + (y / 3 % 2) * 2) % 4 == 0 && y % 3 == 0) c = Darker(c, 0.8f);
                else if (Hash(x, y, 81) > 0.9f) c = Color.Lerp(c, speck, 0.4f);
                if (d > 0.85f) c = Darker(c, 0.8f);
                p[x, y] = c;
            }
        }

        /// <summary>
        /// Trilobite (Redlichia), vu de dessus, tête en haut : corps ovale gris, bouclier céphalique arrondi aux yeux sombres en
        /// croissant, glabelle bombée ; segments du thorax arqués, chacun terminé par une pointe recourbée vers l'arrière, rose
        /// au bout ; petit pygidium ; longues antennes sombres.
        /// </summary>
        private static Color[,] Trilobite(bool soft = true)
        {
            const float cx = 70f;
            var v = new VolumeCanvas(140, 200);
            Color grey = C(132, 134, 122), light = C(168, 168, 154), dark = C(70, 72, 66), axisCol = C(146, 144, 132);
            Color pink = C(206, 120, 116), red = C(150, 66, 72);
            Color Grain(int x, int y, Color c)
            {
                float h = Hash(x, y, 11);
                if (h > 0.88f) return Shade(c, 1.1f);
                if (h < 0.12f) return Darker(c, 0.9f);
                return c;
            }

            const float top = 66f, bottom = 168f;
            const int segments = 14;
            float step = (bottom - top) / segments;
            // Demi-largeur du thorax : un ovale qui s'arrondit vers l'arrière.
            float Half(float y) { float t = Mathf.InverseLerp(top - 10f, bottom + 14f, y); return 50f * Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow(t * 1.05f, 2.2f))) + 2f; }
            // Les segments sont arqués : leurs bords reculent vers les côtés.
            float Bend(float d) => 12f * Mathf.Pow(d / 50f, 1.6f);

            if (soft)
            {
                // Les longues antennes sombres, qui s'écartent en ondulant.
                foreach (int s in new[] { -1, 1 })
                {
                    var p0 = new Vector2(cx + s * 7f, 24f);
                    var p1 = new Vector2(cx + s * 16f, 10f);
                    var p2 = new Vector2(cx + s * 30f, 4f);
                    var p3 = new Vector2(cx + s * 50f, 1.5f);
                    v.Piece(Taper(p0, p1, 1.4f, 1.1f), dark, 1f);
                    v.Piece(Taper(p1, p2, 1.1f, 0.9f), dark, 1f);
                    v.Piece(Taper(p2, p3, 0.9f, 0.5f), dark, 1f);
                    if (Cutting) Swing(v.Snapshot(), "Antenne", new Vector2(p0.x, 200f - p0.y), 15f, 50f, 0.7f, 1.6f, s * 0.9f, 0.5f);
                }
            }

            // Les pointes pleurales : une par segment, qui sort du flanc et se recourbe vers l'arrière, rose puis rouge au bout.
            for (int i = 0; i < segments; i++)
            {
                float y = top + (i + 0.5f) * step, half = Half(y);
                foreach (int s in new[] { -1, 1 })
                {
                    var a = new Vector2(cx + s * (half - 6f), y + Bend(half) - 1f);
                    var m = new Vector2(cx + s * (half + 8f), y + Bend(half) + 3f + i * 0.2f);
                    var b = new Vector2(cx + s * (half + 13f - i * 0.4f), y + Bend(half) + 12f + i * 0.5f);
                    Color Tip(int x, int yy, Color c)
                    {
                        float k = Mathf.InverseLerp(half - 1f, half + 13f, Mathf.Abs(x - cx));
                        return Grain(x, yy, k < 0.35f ? grey : k < 0.8f ? pink : red);
                    }

                    v.Piece(Taper(a, m, 3.2f, 2.2f), pink, 1.5f, Tip);
                    v.Piece(Taper(m, b, 2.2f, 0.3f), pink, 1.2f, Tip);
                    // Les pointes rament en vague, de la tête vers la queue.
                    if (Cutting) Swing(v.Snapshot(), "Pointe", new Vector2(a.x, 200f - a.y), 13f, 24f, 0.3f, 0.4f, -i * 0.6f + (s > 0 ? 0f : Mathf.PI));
                }
            }

            // Le pygidium, petit, aux bords dentelés.
            v.Piece((x, y) =>
            {
                float u = (x - cx) / 16f, t = (y - (bottom + 2f)) / 10f;
                float r = Mathf.Sqrt(u * u + t * t);
                float teeth = 1f + 0.12f * Mathf.Sin(Mathf.Atan2(t, u) * 9f);
                return r <= teeth && y > bottom - 6f;
            }, grey, 4f, (x, y, c) => Grain(x, y, Mathf.Abs(x - cx) < 5f ? axisCol : c), 0.8f);

            // Le thorax : une seule carapace bombée, rythmée de segments arqués (crête claire, sillon sombre).
            v.Piece((x, y) => y > top - 4f && y < bottom + 2f && Mathf.Abs(x - cx) < Half(y), grey, 7f,
                (x, y, c) =>
                {
                    float d = Mathf.Abs(x - cx);
                    float local = (y - Bend(d) - top) / step;
                    if (local < 0f) local = 0f;
                    float f = Mathf.Repeat(local, 1f);
                    float axisHalf = 15f - local * 0.5f;
                    Color baseCol = d < axisHalf ? axisCol : grey;
                    if (Mathf.Abs(d - axisHalf) < 1.2f) return Darker(c, 0.7f);   // les sillons de l'axe
                    if (f > 0.84f) baseCol = Darker(baseCol, 0.7f);              // le sillon entre deux segments
                    else if (f < 0.3f) baseCol = Shade(baseCol, 1.12f);          // la crête de devant, claire
                    // Le sillon pleural, en biais sur chaque côté.
                    if (d > axisHalf + 3f && Mathf.Abs(f - (0.42f + (d - axisHalf) * 0.006f)) < 0.07f) baseCol = Darker(baseCol, 0.84f);
                    return Grain(x, y, baseCol);
                }, 0.75f);

            // Le bouclier céphalique arrondi, aux courtes pointes génales.
            foreach (int s in new[] { -1, 1 })
                v.Piece(Taper(new Vector2(cx + s * 46f, 62f), new Vector2(cx + s * 52f, 80f), 4f, 0.6f), grey, 2f, Grain);
            v.Piece((x, y) =>
            {
                float u = (x - cx) / 51f, t = (y - 66f) / 48f;
                return u * u + Mathf.Pow(Mathf.Abs(t), 2.3f) <= 1f && y <= 70f - 6f * (x - cx) * (x - cx) / 2600f;
            }, grey, 8f, (x, y, c) =>
            {
                float u = (x - cx) / 51f, t = (y - 66f) / 48f;
                float r = u * u + Mathf.Pow(Mathf.Abs(t), 2.3f);
                if (r > 0.86f) return Grain(x, y, light);           // le rebord
                if (r > 0.80f) return Darker(c, 0.82f);
                return Grain(x, y, c);
            });

            // Les joues bombées, puis la glabelle à lobes arrondis.
            foreach (int s in new[] { -1, 1 }) v.Piece(Ellipse(cx + s * 27f, 52f, 16f, 12f), grey, 6f, Grain, 0.9f);
            v.Piece(Union(Ellipse(cx, 38f, 14f, 11f), (x, y) => y > 38f && y < 66f && Mathf.Abs(x - cx) < 14f - (y - 38f) * 0.12f), axisCol, 7f,
                (x, y, c) =>
                {
                    float d = Mathf.Abs(x - cx);
                    foreach (float fy in new[] { 42f, 50f, 57f })
                        if (Mathf.Abs(y - (fy + d * 0.25f)) < 0.8f && d > 5f) return Darker(c, 0.74f);
                    return Grain(x, y, c);
                });

            // Les yeux : grands croissants sombres et luisants, bordés d'un lobe clair côté glabelle.
            foreach (int s in new[] { -1, 1 })
            {
                var eyeC = new Vector2(cx + s * 12f, 44f);
                bool Arc(float x, float y, float r0, float r1)
                {
                    float d = Vector2.Distance(new Vector2(x, y), eyeC);
                    return d > r0 && d < r1 && (x - cx) * s > 17f && y > 30f && y < 58f;
                }

                v.Piece((x, y) => Arc(x, y, 10.5f, 13.5f), light, 1.5f, Grain);
                v.Piece((x, y) => Arc(x, y, 13.5f, 18.5f), C(40, 38, 42), 3f, (x, y, c) => Hash(x, y, 5) > 0.85f ? C(96, 96, 104) : c);
            }

            if (Cutting) Body(v.Snapshot(), 70f, 0f, 0f, 0f, 0f, C(36, 36, 32), 0.5f);
            return v.Finish(C(36, 36, 32), 0.5f);
        }

        /// <summary>
        /// Euryptéride, le scorpion de mer géant, vu de dessus, tête en haut : carapace dorée bosselée, pattes rouge orangé ; prosome carré
        /// aux gros yeux sur les coins avant ; trois paires de pattes ravisseuses hérissées de longues épines tendues vers
        /// l'avant, une patte marcheuse et deux grandes palettes de nage ; abdomen de douze segments qui s'effile ; telson
        /// en longue pointe.
        /// </summary>
        private static Color[,] Eurypterid()
        {
            const float cx = 80f;
            var v = new VolumeCanvas(160, 240);
            Color shell = C(160, 124, 74), light = C(198, 166, 112), dark = C(92, 64, 38), spine = C(232, 196, 156);
            Color leg = C(184, 96, 58), legLight = C(222, 140, 92);
            Color Bumps(int x, int y, Color c)
            {
                float h = Hash(x, y, 17);
                if (h > 0.9f) return Shade(c, 1.14f);
                if (h < 0.08f) return Darker(c, 0.82f);
                return c;
            }

            // Une patte articulée : segments qui s'affinent, articulations sombres, épines sur un côté.
            void Leg(Vector2[] joints, float r0, float r1, int spineSide, float spineLength, float spacing, float phase = 99f)
            {
                for (int i = 0; i + 1 < joints.Length; i++)
                {
                    float ra = Mathf.Lerp(r0, r1, i / (float)(joints.Length - 1)), rb = Mathf.Lerp(r0, r1, (i + 1f) / (joints.Length - 1));
                    var a = joints[i];
                    var b = joints[i + 1];
                    if (spineSide != 0 && spineLength > 0f)
                    {
                        Vector2 d = (b - a).normalized, n = new Vector2(-d.y, d.x) * spineSide;
                        float len = Vector2.Distance(a, b);
                        for (float t = 2f; t < len - 1f; t += spacing)
                        {
                            var root = a + d * t;
                            float l = spineLength * Mathf.Lerp(0.7f, 1.1f, t / len);
                            v.Piece(Taper(root, root + (n * 0.9f + d * 0.45f).normalized * l, 0.9f, 0.3f), spine, 1f);
                        }
                    }

                    v.Piece(Taper(a, b, ra, rb), leg, 2f, (x, y, c) =>
                    {
                        if (Vector2.Distance(new Vector2(x, y), b) < rb + 0.8f && i + 2 < joints.Length) return Darker(leg, 0.6f);
                        return Bumps(x, y, Vector2.Distance(new Vector2(x, y), a) < ra + 1f ? legLight : c);
                    });
                }

                if (Cutting && phase < 99f) Swing(v.Snapshot(), "Patte", new Vector2(joints[0].x, 240f - joints[0].y), 9f, Vector2.Distance(joints[0], joints[joints.Length - 1]), 0.6f, 0.7f, phase);
            }

            foreach (int s in new[] { -1, 1 })
            {
                Vector2 P(float x, float y) => new Vector2(cx + s * x, y);
                // Les palettes de nage, à l'arrière du prosome : patte épaisse puis grande palette ovale segmentée.
                Leg(new[] { P(22f, 68f), P(40f, 78f), P(50f, 90f) }, 4.5f, 4f, 0, 0f, 0f);
                v.Piece((x, y) => { var q = new Vector2(x, y) - P(55f, 104f); float u = (q.x * 0.94f + q.y * 0.34f * s) / 9f, t = (-q.x * 0.34f * s + q.y * 0.94f) / 15f; return u * u + t * t <= 1f; },
                    leg, 4f, (x, y, c) => Bumps(x, y, Mathf.Abs((y - 92) % 7) < 1 ? Darker(c, 0.78f) : c));
                if (Cutting) Swing(v.Snapshot(), "Palette", new Vector2(P(22f, 68f).x, 240f - 68f), 17f, 60f, 0.4f, 0.7f, s > 0 ? 0f : Mathf.PI);
                // La patte marcheuse, sur le côté.
                Leg(new[] { P(24f, 62f), P(42f, 62f), P(58f, 70f), P(68f, 82f) }, 3f, 1.6f, -1, 3f, 4f, 1.2f + s * 1.57f);
                // Les trois paires de pattes ravisseuses, tendues vers l'avant, hérissées de longues épines.
                Leg(new[] { P(22f, 54f), P(42f, 46f), P(58f, 36f), P(70f, 22f) }, 3f, 1.4f, s, 8f, 3f, 2.4f + s * 1.57f);
                Leg(new[] { P(20f, 46f), P(36f, 32f), P(48f, 18f), P(56f, 4f) }, 3f, 1.4f, s, 9f, 3f, 3.6f + s * 1.57f);
                Leg(new[] { P(16f, 40f), P(24f, 24f), P(30f, 10f), P(34f, 1.5f) }, 2.6f, 1.2f, s, 7f, 3f, 4.8f + s * 1.57f);
            }

            // Le telson : longue pointe effilée avec son arête.
            v.Piece(Taper(new Vector2(cx, 184f), new Vector2(cx, 238f), 6f, 0.5f), shell, 3f, (x, y, c) => Mathf.Abs(x - cx) < 1f ? light : Bumps(x, y, c));
            // L'abdomen : sept larges segments, puis cinq étroits ; posés de l'arrière vers l'avant pour que chacun recouvre le suivant.
            for (int i = 11; i >= 0; i--)
            {
                float y0 = i < 7 ? 70f + i * 9f : 133f + (i - 7) * 10f;
                float h = i < 7 ? 9.6f : 10.6f;
                float half = i < 7 ? 28f + 4f * Mathf.Sin(i / 6f * Mathf.PI * 0.8f) - Mathf.Max(0, i - 3) * 3f : 15f - (i - 7) * 1.2f;
                float yy0 = y0, hh = h, hf = half;
                v.Piece((x, y) => y > yy0 && y < yy0 + hh && Mathf.Abs(x - cx) < hf - (y - yy0) * 0.15f, shell, 3f,
                    (x, y, c) =>
                    {
                        if (y < yy0 + 1.6f) return dark;
                        if (y < yy0 + 3f) return Bumps(x, y, light);
                        if (Mathf.Abs(Mathf.Abs(x - cx) - hf * 0.45f) < 0.8f && hf > 18f) return Darker(c, 0.85f);
                        return Bumps(x, y, c);
                    }, 0.75f);
                // Petites épines au coin arrière des segments étroits.
                if (i >= 7)
                    foreach (int s in new[] { -1, 1 })
                        v.Piece(Taper(new Vector2(cx + s * (hf - 2f), yy0 + hh - 2f), new Vector2(cx + s * (hf + 1.5f), yy0 + hh + 3f), 1.4f, 0.3f), shell, 1f);
            }

            // L'abdomen et le telson ondulent de plus en plus vers la pointe.
            if (Cutting) Swing(v.Snapshot(), "Abdomen", new Vector2(cx, 240f - 72f), 9f, 166f, 1.1f, 1.8f, 0f, 1f);
            // Le prosome : grande plaque presque carrée aux coins arrondis, bosselée.
            v.Piece((x, y) =>
            {
                float half = Mathf.Lerp(23f, 28f, Mathf.InverseLerp(28f, 72f, y));
                float u = Mathf.Abs(x - cx) / half, t = Mathf.Abs(y - 51f) / 22f;
                return Mathf.Pow(u, 4f) + Mathf.Pow(t, 4f) <= 1f;
            }, shell, 7f, (x, y, c) => Bumps(x, y, y > 70f ? Darker(c, 0.85f) : c));
            // Les gros yeux composés sur les coins avant, et les deux petits ocelles au centre.
            foreach (int s in new[] { -1, 1 })
            {
                v.Piece(Ellipse(cx + s * 16f, 37f, 6f, 5f), light, 3f);
                v.Piece(Ellipse(cx + s * 16.5f, 37f, 4.2f, 3.6f), C(46, 32, 22), 2f, (x, y, c) => Hash(x, y, 4) > 0.7f ? C(110, 80, 56) : c);
                v.Dot(Mathf.RoundToInt(cx + s * 2.5f), 47, C(46, 30, 20));
            }

            if (Cutting) Body(v.Snapshot(), 80f, 0f, 0f, 0f, 0f, C(52, 32, 18), 0.5f);
            return v.Finish(C(52, 32, 18), 0.5f);
        }

        /// <summary>
        /// Stupendemys, la tortue d'eau douce géante d'Amazonie, de trois quarts (vue d'un peu au-dessus, tête à droite) :
        /// grande carapace bombée gris brun en écailles discrètes, bord de marginales festonné à l'arrière, deux courtes cornes
        /// à l'avant de part et d'autre du cou ; long cou, tête gris foncé tachée de rouge, pattes palmées griffues, petite
        /// queue (parties molles : pas sur le fossile).
        /// </summary>
        private static Color[,] Stupendemys(bool soft = true)
        {
            var v = new VolumeCanvas(264, 150);
            Color shell = C(124, 114, 100), seam = C(72, 64, 56), skin = C(88, 82, 80), claw = C(206, 196, 180), red = C(170, 72, 62);
            Color Skin(int x, int y, Color c)
            {
                if (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) > 0.68f) return Darker(c, 0.8f);
                return Hash(x, y, 23) > 0.9f ? Shade(c, 1.1f) : c;
            }

            // Une patte palmée : bras, puis palette ovale dans l'axe, griffes au bout.
            void Flipper(Vector2 a, Vector2 b, float r0, float r1, float paddle, float phase)
            {
                if (Cutting) Still(v.Snapshot(), "Corps");
                v.Piece(Taper(a, b, r0, r1), skin, 4f, Skin);
                Vector2 dir = (b - a).normalized, side = new Vector2(-dir.y, dir.x);
                var center = b + dir * (paddle * 0.5f);
                float ang = Mathf.Atan2(dir.y, dir.x), co = Mathf.Cos(ang), si = Mathf.Sin(ang);
                v.Piece((x, y) =>
                {
                    float dx = x - center.x, dy = y - center.y;
                    float u = (dx * co + dy * si) / paddle, t = (-dx * si + dy * co) / (paddle * 0.62f);
                    return u * u + t * t <= 1f;
                }, skin, 3f, (x, y, c) => Skin(x, y, Mathf.Abs(Vector2.Dot(new Vector2(x, y) - center, side)) % 3.5f < 0.8f ? Darker(c, 0.86f) : c));
                for (int k = -2; k <= 2; k++)
                {
                    var root = center + dir * (paddle * 0.85f) + side * (k * paddle * 0.22f);
                    v.Piece(Taper(root, root + (dir + side * k * 0.2f).normalized * 5f, 1.2f, 0.4f), claw, 1f);
                }

                if (Cutting) Swing(v.Snapshot(), "Patte", new Vector2(a.x, 150f - a.y), 21f, (b - a).magnitude + paddle * 1.6f, 0.3f, 0.6f, phase);
            }

            if (soft)
            {
                // Côté éloigné, à moitié caché par la carapace : patte avant et patte arrière.
                Flipper(new Vector2(184f, 40f), new Vector2(204f, 26f), 7f, 5.5f, 11f, 3.3f);
                Flipper(new Vector2(46f, 42f), new Vector2(26f, 32f), 7f, 5.5f, 9f, 0.6f);
                // La queue.
                v.Piece(Taper(new Vector2(30f, 76f), new Vector2(8f, 86f), 6f, 0.8f), skin, 3f, Skin);
                if (Cutting) Swing(v.Snapshot(), "Queue", new Vector2(30f, 74f), 14f, 24f, 0.5f, 0.8f, 1f);
                // Le long cou qui sort de sous la carapace.
                v.Piece(Taper(new Vector2(182f, 68f), new Vector2(222f, 90f), 14f, 10f), skin, 6f, (x, y, c) => Skin(x, y, (x + y) % 7 == 0 ? Darker(c, 0.85f) : c));
            }

            // Les cornes : deux courtes pointes à l'avant, de part et d'autre du cou (la plus loin à moitié cachée).
            v.Piece(Taper(new Vector2(182f, 42f), new Vector2(212f, 36f), 7f, 1f), Darker(shell, 0.9f), 5f);

            // La carapace : dessus bombé (écailles vu en perspective) et, dessous, la jupe des marginales.
            const float tcx = 110f, tcy = 56f, trx = 92f, try_ = 46f;
            float TopR(float x, float y) { float u = (x - tcx) / trx, t = (y - tcy) / try_; return Mathf.Sqrt(u * u + t * t); }
            float SkirtR(float x, float y)
            {
                float u = (x - tcx) / (trx + 3f), t = (y - tcy - 8f) / (try_ + 1f);
                float scallop = x < 80f ? 0.03f * Mathf.Abs(Mathf.Sin(x * 0.42f)) : 0f;
                return Mathf.Sqrt(u * u + t * t) + scallop;
            }

            var centers = new System.Collections.Generic.List<Vector2>();
            for (int i = 0; i < 5; i++) centers.Add(new Vector2(50f + i * 30f, 52f - Mathf.Sin(i / 4f * Mathf.PI) * 4f));
            for (int j = 0; j < 4; j++) centers.Add(new Vector2(62f + j * 34f, 76f - Mathf.Sin(j / 3f * Mathf.PI) * 2f));
            for (int j = 0; j < 4; j++) centers.Add(new Vector2(66f + j * 32f, 30f));
            v.Piece((x, y) => TopR(x, y) <= 1f || (SkirtR(x, y) <= 1f && y > tcy), shell, 26f, (x, y, c) =>
            {
                float r = TopR(x, y);
                // Le dôme : clair en haut à gauche, qui s'assombrit vers le bas et le bord.
                float dome = 1.14f - 0.3f * r * r - 0.16f * Mathf.Clamp((y - tcy) / try_, -1f, 1f) + 0.06f * Mathf.Clamp((tcx - x) / trx, -1f, 1f);
                c = Shade(c, Mathf.Round(dome * 10f) / 10f);
                if (r > 1f)
                {
                    // La jupe : marginales vues de côté, plus sombres.
                    float seg = Mathf.Repeat(x / 11f, 1f);
                    if (seg < 0.1f) return seam;
                    return Hash(x, y, 7) > 0.9f ? Darker(c, 0.7f) : Darker(c, 0.78f);
                }

                if (r > 0.9f)
                {
                    float ang = Mathf.Atan2((y - tcy) / try_, (x - tcx) / trx) / (Mathf.PI * 2f) * 30f;
                    if (Mathf.Abs(Mathf.Repeat(ang, 1f) - 0.5f) > 0.44f || Mathf.Abs(r - 0.905f) < 0.01f) return seam;
                    return Hash(x, y, 8) > 0.88f ? Darker(c, 0.9f) : Shade(c, 1.04f);
                }

                float d1 = 999f, d2 = 999f;
                foreach (var ce in centers)
                {
                    float dx = x - ce.x, dy = (y - ce.y) * 1.6f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d < d1) { d2 = d1; d1 = d; }
                    else if (d < d2) d2 = d;
                }

                float gap = d2 - d1;
                if (gap < 1.6f) return seam;
                if (Mathf.Repeat(gap, 5f) < 0.8f && gap < 14f) return Darker(c, 0.9f);
                return Hash(x, y, 11) > 0.92f ? Darker(c, 0.9f) : (gap > 14f ? Shade(c, 1.04f) : c);
            });

            if (soft)
            {
                // Côté proche, devant la carapace : patte avant et patte arrière.
                // La corne proche, devant la base du cou.
                v.Piece(Taper(new Vector2(188f, 76f), new Vector2(218f, 72f), 8f, 1f), shell, 5f, (x, y, c) => x > 208 ? Shade(c, 1.1f) : c);
                Flipper(new Vector2(168f, 100f), new Vector2(190f, 122f), 11f, 9f, 16f, 0f);
                Flipper(new Vector2(64f, 102f), new Vector2(52f, 124f), 11f, 9f, 14f, 2.8f);
                // La tête, un peu penchée : museau arrondi, œil, tache rougeâtre sur le dessus.
                var head = new Vector2(238f, 96f);
                v.Piece((x, y) =>
                {
                    float dx = x - head.x, dy = y - head.y;
                    float u = (dx * 0.94f + dy * 0.34f) / 19f, t = (-dx * 0.34f + dy * 0.94f) / 12f;
                    return u * u + t * t <= 1f;
                }, skin, 6f, (x, y, c) =>
                {
                    float d = Vector2.Distance(new Vector2(x, y), head + new Vector2(-3f, -5f)) / 9f;
                    float k = Mathf.Clamp01(1f - d) * (0.55f + 0.45f * Mathf.PerlinNoise(x * 0.5f + 4f, y * 0.5f));
                    if (k > 0.12f) return Skin(x, y, Color.Lerp(c, red, Mathf.Round(k * 4f) / 4f));
                    return Skin(x, y, c);
                });
                v.Piece(Ellipse(244f, 92f, 3f, 2.6f), C(30, 26, 22), 1.5f, (x, y, c) => Hash(x, y, 2) > 0.7f ? C(150, 130, 70) : c);
                for (int x = 236; x < 254; x++) v.Dot(x, Mathf.RoundToInt(101f + (x - 236) * 0.34f), C(40, 34, 32));
                v.Dot(254, 98, C(30, 26, 22));
            }

            if (Cutting)
            {
                Body(v.Snapshot(), 130f, 1f, 8f, 1.6f, 0f, C(34, 30, 28), 0.5f);
                BeastCutter.Active.Lid(new Vector2(244f, 58f), 3.8f, 3.4f, skin);
            }

            return v.Finish(C(34, 30, 28), 0.5f);
        }

        /// <summary>
        /// Ammonite (Dactylioceras), de profil, grand format : coquille enroulée où se voient tous les tours, chaque tour bombé
        /// comme un tube et barré de grosses côtes arquées, or et crème sur les crêtes, olive sombre dans les creux ; à
        /// l'ouverture (en bas), le capuchon olive grenu, la tête orangée au gros œil et une gerbe de bras roses qui ondulent
        /// vers l'arrière-droite (parties molles : pas sur le fossile).
        /// </summary>
        private static Color[,] Ammonite(bool soft = true)
        {
            var v = new VolumeCanvas(244, 192);
            var c = new Vector2(86f, 78f);
            const float rMax = 70f;
            float grow = Mathf.Log(1.9f);                     // chaque tour est 1,9 fois plus large que le précédent
            float end = Mathf.PI * 0.5f + 0.2f;               // l'ouverture : en bas, un peu à gauche du centre
            float twoPi = Mathf.PI * 2f;
            Color gold = C(198, 158, 64), cream = C(236, 222, 170), olive = C(50, 54, 32), seamCol = C(24, 24, 16);
            Color skin = C(220, 120, 96), skinLight = C(244, 168, 146), skinDark = C(168, 78, 64);

            // Position dans l'enroulement : partie entière = numéro du tour (0 = le dernier), partie décimale = place dans le
            // tube (0 = bord extérieur... 1 = bord intérieur) ; f = avancement le long du tour.
            void Spiral(float x, float y, out float ph, out float f)
            {
                float r = Mathf.Max(0.5f, Vector2.Distance(new Vector2(x, y), c));
                float th = Mathf.Atan2(y - c.y, x - c.x);
                f = Mathf.Repeat(end - th, twoPi) / twoPi;
                ph = Mathf.Log(rMax / r) / grow - (1f - f);
            }

            // Un bras : chemin ondulant, épais à la base, effilé, bout un peu élargi en spatule.
            void Arm(Vector2 from, Vector2 to, float wave, float phaseShift, float r0, Color col)
            {
                Vector2 d = to - from, n = new Vector2(-d.y, d.x).normalized;
                const int steps = 12;
                Vector2 prev = from;
                for (int k = 1; k <= steps; k++)
                {
                    float t = k / (float)steps;
                    Vector2 q = from + d * t + n * (Mathf.Sin(t * Mathf.PI * 1.6f + phaseShift) * wave * t);
                    float ra = Mathf.Lerp(r0, 0.9f, (k - 1f) / steps), rb = Mathf.Lerp(r0, 0.9f, t);
                    var a = prev;
                    v.Piece(Taper(a, q, ra, rb), col, 1.8f, (x, y, cc) =>
                    {
                        // Dessus plus sombre, dessous clair piqué de ventouses.
                        float side = Vector2.Dot(new Vector2(x, y) - a, n);
                        if (side > ra * 0.4f) return Hash(x, y, 41) > 0.93f ? skinLight : Shade(cc, 1.1f);
                        if (side < -ra * 0.4f) return Darker(cc, 0.82f);
                        return Hash(x, y, 43) > 0.96f ? Darker(cc, 0.9f) : cc;
                    }, 0.88f);
                    prev = q;
                }

                v.Piece(Ellipse(prev.x, prev.y, 2.4f, 1.8f), col, 1.5f);
                if (Cutting) Swing(v.Snapshot(), "Bras", new Vector2(from.x, 192f - from.y), 17f, d.magnitude, 0.9f, 3.1f, phaseShift * 2.3f, 0.5f);
            }

            if (soft)
            {
                // Bras du fond, plus sombres.
                var backEnds = new[] { new Vector2(188f, 112f), new Vector2(216f, 132f), new Vector2(234f, 160f) };
                for (int i = 0; i < backEnds.Length; i++)
                    Arm(new Vector2(116f, 122f + i * 5f), backEnds[i], 12f, i * 1.7f, 4.5f, skinDark);
            }

            // La coquille : chaque tour est un tube (clair au milieu, sombre aux coutures) barré de côtes arquées.
            v.Piece((x, y) =>
            {
                float r = Vector2.Distance(new Vector2(x, y), c);
                if (r < 2f) return false;
                Spiral(x, y, out float ph, out _);
                return ph >= 0f;
            }, gold, 3f, (x, y, col) =>
            {
                Spiral(x, y, out float ph, out float f);
                int turn = Mathf.FloorToInt(ph);
                float within = ph - turn;
                if (within < 0.02f || within > 0.985f) return seamCol;
                if (turn == 0 && f > 0.985f) return Shade(cream, 0.6f + 0.5f * Mathf.Sin(within * Mathf.PI));   // le bord de l'ouverture
                float tube = Mathf.Sin(within * Mathf.PI);          // 0 aux coutures, 1 au milieu du tube
                float ribsPerTurn = 26f - turn * 2f;
                float rib = Mathf.Repeat(f * ribsPerTurn + (within - 0.5f) * (within - 0.5f) * 3f + turn * 0.37f, 1f);
                float crest = 1f - Mathf.Abs(rib - 0.4f) * 2.5f;     // > 0 : sur la côte
                Color baseCol;
                if (crest > 0.55f) baseCol = Color.Lerp(gold, cream, Mathf.Clamp01((crest - 0.55f) * 2.5f) * (0.4f + 0.6f * tube));
                else if (crest > 0.25f) baseCol = gold;
                else if (crest > -0.05f) baseCol = Color.Lerp(gold, olive, 0.55f);
                else baseCol = olive;
                // Le volume du tube, et un peu d'usure.
                float light = 0.62f + 0.5f * tube - (within > 0.6f ? 0.1f : 0f);
                Color result = Shade(baseCol, Mathf.Round(light * 8f) / 8f);
                if (Hash(x, y, 13) > 0.94f) result = Darker(result, 0.85f);
                return result;
            });

            if (soft)
            {
                if (Cutting) Still(v.Snapshot(), "Coquille");
                // La tête, d'un seul tenant avec l'ouverture : aussi haute que la loge à l'arrière, collée au bord de la coquille
                // (le corps continue dedans), puis elle s'affine vers les bras.
                float Face(float y) => Mathf.Lerp(78.7f, 72.1f, Mathf.InverseLerp(114.3f, 146.6f, y));   // le bord de l'ouverture
                bool Head(float x, float y)
                {
                    if (x < Face(y) - 1f) return false;
                    float k = Mathf.InverseLerp(76f, 122f, x);
                    float mid = Mathf.Lerp(130.5f, 128.5f, k), half = Mathf.Lerp(16.5f, 9.5f, 1f - (1f - k) * (1f - k));
                    if (x > 122f) { float u = (x - 122f) / 9f, t = (y - 128.5f) / 9.5f; return u * u + t * t <= 1f; }
                    return Mathf.Abs(y - mid) <= half;
                }

                v.Piece(Head, skin, 6f, (x, y, cc) =>
                {
                    Color col = Hash(x, y, 47) > 0.86f ? skinLight : (Hash(x, y, 48) > 0.92f ? skinDark : cc);
                    float shadow = Mathf.InverseLerp(Face(y) + 8f, Face(y), x);   // l'ombre de la coquille sur le corps qui en sort
                    return shadow > 0f ? Darker(col, 1f - 0.4f * shadow) : col;
                });
                // Le capuchon olive grenu, qui sort de la loge par-dessus la tête.
                v.Piece((x, y) => { if (x > 104f || !Head(x, y)) return false; float k = Mathf.InverseLerp(76f, 122f, x); float top = Mathf.Lerp(130.5f, 128.5f, k) - Mathf.Lerp(16.5f, 9.5f, 1f - (1f - k) * (1f - k)); return y < top + Mathf.Lerp(6f, 2f, Mathf.InverseLerp(80f, 104f, x)); }, C(150, 136, 58), 3f,
                    (x, y, cc) => Hash(x, y, 51) > 0.6f ? Darker(cc, 0.82f) : (Hash(x, y, 52) > 0.85f ? Shade(cc, 1.15f) : cc));
                // Le gros œil : orbite claire, iris doré, pupille en W.
                v.Piece(Ellipse(108f, 126f, 7f, 6.5f), C(236, 206, 180), 2f);
                v.Piece(Ellipse(108.5f, 126f, 5f, 4.6f), C(170, 120, 40), 1.5f);
                if (Cutting) Still(v.Snapshot(), "Tête");
                for (int x = 106; x <= 111; x++) v.Dot(x, x % 2 == 0 ? 127 : 128, C(16, 12, 10));
                v.Dot(107, 125, C(250, 248, 240));
                if (Cutting)
                {
                    Gaze(v.Snapshot(), new Vector2(108f, 66f), 2f);
                    BeastCutter.Active.Lid(new Vector2(108f, 65.5f), 7f, 6.5f, skin);
                }

                // Bras du devant, plus clairs, en gerbe ondulante.
                var frontEnds = new[] { new Vector2(214f, 142f), new Vector2(234f, 172f), new Vector2(208f, 184f), new Vector2(174f, 182f) };
                for (int i = 0; i < frontEnds.Length; i++)
                    Arm(new Vector2(120f, 124f + i * 3.5f), frontEnds[i], 14f - i * 2f, 2.4f + i * 1.4f, 5f, i % 2 == 0 ? skin : Color.Lerp(skin, skinLight, 0.3f));
            }

            if (Cutting) Body(v.Snapshot(), 100f, 0f, 0f, 0f, 0f, C(30, 26, 16), 0.5f);
            return v.Finish(C(30, 26, 16), 0.5f);
        }

        // =====================================================================
        // Les fossiles
        // =====================================================================

        private static readonly Color Stone = C(0.80f, 0.74f, 0.62f);
        private static readonly Color BoneColor = C(0.48f, 0.34f, 0.22f);
        private static readonly Color BoneLight = C(0.62f, 0.46f, 0.30f);
        private const int Margin = 7;
        private const int Gap = 3;

        /// <summary>Le fossile de l'espèce : sa plaque de pierre, découpée en morceaux (écartés de quelques pixels).</summary>
        public static Color[,] Fossil(string id)
        {
            Color[,] slab;
            bool vertical = false;
            DetailedFish fish = Fish(id);
            if (id == "otodus-megalodon") slab = MegalodonSlab();
            else if (id == "helicoprion-bessonowi") slab = HelicoprionSlab();
            else if (id == TaniwhasaurusId) slab = TaniwhasaurusSlab();
            else if (id == StenopterygiusId) slab = StenopterygiusSlab();
            else if (id == KronosaurusId) slab = KronosaurusSlab();
            else if (id == BasilosaurusId) slab = BasilosaurusSlab();
            else if (id == FutabasaurusId) slab = FutabasaurusSlab();
            else if (id == StethacanthusId) slab = StethacanthusSlab();
            else if (id == MesosaurusId) slab = MesosaurusSlab();
            else if (id == CephalaspisId) slab = CreatureSlab(Cephalaspis(false), false);
            else if (id == PurussaurusId) slab = PurussaurusSlab();
            else if (id == DunkleosteusId) slab = DunkleosteusSlab();
            else if (id == EndocerasId) slab = EndocerasSlab();
            else if (id == NipponitesId) slab = NipponitesSlab();
            else if (id == AquilolamnaId) slab = AquilolamnaSlab();
            else if (id == RolfosteusId) slab = RolfosteusSlab();
            else if (id == PalaeophisId) slab = PalaeophisSlab();
            else if (id == OnchopristisId) slab = OnchopristisSlab();
            else if (id == LivyatanId) slab = LivyatanSlab();
            else if (fish != null) slab = FishSlab(fish);
            else
            {
                slab = CreatureSlab(id == "redlichia-chinensis" ? Trilobite(false) : id == "dactylioceras-commune" ? Ammonite(false)
                    : id == "stupendemys-geographica" ? Stupendemys(false) : Revived(id), id == "dactylioceras-commune");
                vertical = id == "pterygotus-anglicus";
            }

            return Split(slab, PieceCount(id), vertical, id.Length * 31);
        }

        /// <summary>La plaque de calcaire de départ (rectangle), taillée ensuite en bloc irrégulier par <see cref="Rock"/>.</summary>
        private static Color[,] BlankSlab(int w, int h, int seed)
        {
            var p = new Color[w, h];
            var inside = new bool[w, h];
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                float dx = Mathf.Min(x, w - 1 - x), dy = Mathf.Min(y, h - 1 - y);
                float rough = Mathf.PerlinNoise(x * 0.15f + seed, y * 0.15f) * 4f;
                float corner = dx < 6 && dy < 6 ? 6f - Mathf.Sqrt((6 - dx) * (6 - dx) + (6 - dy) * (6 - dy)) : 1f;
                inside[x, y] = dx > rough && dy > rough && corner > 0f;
            }

            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (!inside[x, y]) continue;
                Color c = StoneAt(x, y, seed);
                // Bord : éclairé en haut et à gauche, ombré en bas et à droite.
                bool edgeTop = y + 1 < h && !inside[x, y + 1], edgeLeft = x > 0 && !inside[x - 1, y];
                bool edgeBottom = y > 0 && !inside[x, y - 1], edgeRight = x + 1 < w && !inside[x + 1, y];
                if (edgeTop || edgeLeft) c = Shade(c, 1.15f);
                else if (edgeBottom || edgeRight) c = Shade(c, 0.72f);
                c.a = 1f;
                p[x, y] = c;
            }

            return p;
        }

        /// <summary>Le grain du calcaire en un point : marbrure douce, fines strates, quelques grains sombres.</summary>
        private static Color StoneAt(int x, int y, int seed)
        {
            float n = Mathf.PerlinNoise(x * 0.08f + seed, y * 0.08f);
            float strata = Mathf.Sin(y * 0.9f + Mathf.PerlinNoise(x * 0.05f, seed) * 6f) > 0.86f ? 0.94f : 1f;
            Color c = Color.Lerp(Darker(Stone, 0.9f), Stone, n) * strata;
            if (Hash(x, y, seed) > 0.96f) c = Darker(c, 0.85f);
            c.a = 1f;
            return c;
        }

        private const int RockPad = 40;
        private const float RockClose = 34f;

        /// <summary>
        /// Taille la plaque en bloc de pierre irrégulier : on garde une bordure de roche de 7 à 18 pixels autour de tout ce
        /// qui a été dessiné (les creux étroits sont comblés), aux bords cassés, éclairés en haut à gauche.
        /// </summary>
        private static Color[,] Rock(Color[,] p, Color[,] blank, int seed)
        {
            int w0 = p.GetLength(0), h0 = p.GetLength(1), w = w0 + RockPad * 2, h = h0 + RockPad * 2;
            var drawn = new bool[w, h];
            for (int x = 0; x < w0; x++)
            for (int y = 0; y < h0; y++)
                drawn[x + RockPad, y + RockPad] = p[x, y].a > 0.5f && p[x, y] != blank[x, y];

            // Fermeture : gonfler de RockClose, puis ronger d'un peu moins pour laisser la bordure de roche.
            float[,] toDrawn = DistanceTo(drawn);
            var outside = new bool[w, h];
            for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) outside[x, y] = toDrawn[x, y] > RockClose;
            float[,] toOutside = DistanceTo(outside);

            var keep = new bool[w, h];
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                float border = 7f + Mathf.PerlinNoise(x * 0.035f + seed, y * 0.035f + 3f) * 9f + Mathf.PerlinNoise(x * 0.15f, y * 0.15f + seed) * 2.5f;
                keep[x, y] = toOutside[x, y] > RockClose - border;
            }

            var r = new Color[w, h];
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (!keep[x, y]) continue;
                int ox = x - RockPad, oy = y - RockPad;
                Color c = drawn[x, y] ? p[ox, oy] : StoneAt(ox, oy, seed);
                bool lit = (y + 1 < h && !keep[x, y + 1]) || (x > 0 && !keep[x - 1, y]);
                bool shaded = (y > 0 && !keep[x, y - 1]) || (x + 1 < w && !keep[x + 1, y]);
                if (!drawn[x, y])
                {
                    if (lit) c = Shade(c, 1.15f);
                    else if (shaded) c = Shade(c, 0.72f);
                }

                c.a = 1f;
                r[x, y] = c;
            }

            return Crop(r, 0);
        }

        /// <summary>Distance (approchée, en pixels) de chaque case à la case marquée la plus proche.</summary>
        private static float[,] DistanceTo(bool[,] target)
        {
            int w = target.GetLength(0), h = target.GetLength(1);
            const float diag = 1.4142f;
            var d = new float[w, h];
            for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) d[x, y] = target[x, y] ? 0f : 1e6f;
            void Relax(int x, int y, int nx, int ny, float step)
            {
                if (nx >= 0 && ny >= 0 && nx < w && ny < h && d[nx, ny] + step < d[x, y]) d[x, y] = d[nx, ny] + step;
            }

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Relax(x, y, x - 1, y, 1f); Relax(x, y, x, y - 1, 1f); Relax(x, y, x - 1, y - 1, diag); Relax(x, y, x + 1, y - 1, diag);
            }

            for (int y = h - 1; y >= 0; y--)
            for (int x = w - 1; x >= 0; x--)
            {
                Relax(x, y, x + 1, y, 1f); Relax(x, y, x, y + 1, 1f); Relax(x, y, x + 1, y + 1, diag); Relax(x, y, x - 1, y + 1, diag);
            }

            return d;
        }
        private static bool OnSlab(Color[,] p, int x, int y) => x >= 0 && y >= 0 && x < p.GetLength(0) && y < p.GetLength(1) && p[x, y].a > 0.5f;

        private static void Bone(Color[,] p, int x, int y, bool light = false)
        {
            if (OnSlab(p, x, y)) p[x, y] = light ? BoneLight : BoneColor;
        }

        private static void BoneLine(Color[,] p, Vector2 a, Vector2 b)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 1.5f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 q = Vector2.Lerp(a, b, i / (float)Mathf.Max(1, steps));
                Bone(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y));
            }
        }

        /// <summary>Squelette fossile d'un poisson : empreinte du corps, crâne en plaques, colonne, côtes et épines, rayons des nageoires.</summary>
        private static Color[,] FishSlab(DetailedFish f)
        {
            Color[,] alive = f.Draw();
            int w = f.Width + Margin * 2, h = f.Height + Margin * 2;
            Color[,] p = BlankSlab(w, h, f.Seed % 50);
            var blank = (Color[,])p.Clone();
            int x0 = f.Upper[0].x > 0 ? Mathf.RoundToInt(f.Upper[0].x) : 0;
            int x1 = Mathf.RoundToInt(f.Upper[f.Upper.Length - 1].x);
            int skull = f.GillX > 0 ? f.GillX : Mathf.RoundToInt(Mathf.Lerp(x0, x1, 0.82f));

            // L'empreinte : la silhouette, un peu plus sombre que la pierre ; les nageoires en rayons d'os.
            float tailBaseY = f.CenterY;
            for (int x = 0; x < f.Width; x++)
            for (int y = 0; y < f.Height; y++)
            {
                if (alive[x, y].a < 0.5f) continue;
                int px = x + Margin, py = y + Margin;
                if (!OnSlab(p, px, py)) continue;
                p[px, py] = Darker(p[px, py], 0.86f);
                if (f.InBody(x, y)) continue;
                // Rayons : en éventail depuis la base de la queue, presque droits ailleurs.
                bool ray = x < x0 + 2
                    ? Mathf.Repeat(Mathf.Atan2(y - tailBaseY, x0 + 4 - x) * 9f, 1f) < 0.32f
                    : (x + Mathf.RoundToInt(Mathf.Abs(y - f.CenterY) * 0.5f)) % 3 == 0;
                if (ray) p[px, py] = Color.Lerp(p[px, py], BoneColor, 0.75f);
            }

            // La colonne (vertèbres) et les côtes / épines, inclinées vers la queue.
            for (int x = x0 + 2; x < skull; x++)
            {
                float top = f.CenterY + f.UpperAt(x), bottom = f.CenterY - f.LowerAt(x);
                float mid = (top + bottom) * 0.5f;
                int my = Mathf.RoundToInt(mid);
                Bone(p, x + Margin, my + Margin);
                if (x % 3 == 0)
                {
                    Bone(p, x + Margin, my + Margin + 1, true);
                    Bone(p, x + Margin, my + Margin - 1);
                }
                else if (x % 3 == 2)
                {
                    PixelArt.Set(p, x + Margin, my + Margin, Darker(BoneColor, 0.7f));
                }

                if (x % 4 == 0 && top - bottom > 5f)
                {
                    BoneLine(p, new Vector2(x + Margin, mid + Margin + 1f), new Vector2(x + Margin - (top - mid) * 0.45f, top + Margin - 1.2f));
                    BoneLine(p, new Vector2(x + Margin, mid + Margin - 1f), new Vector2(x + Margin - (mid - bottom) * 0.45f, bottom + Margin + 1.2f));
                }
            }

            // Le crâne : plaques d'os jointes, orbite, mâchoire.
            for (int x = skull; x <= x1; x++)
            {
                float top = f.CenterY + f.UpperAt(x), bottom = f.CenterY - f.LowerAt(x);
                for (int y = Mathf.CeilToInt(bottom + 0.6f); y <= Mathf.FloorToInt(top - 0.6f); y++)
                {
                    float n = Mathf.PerlinNoise(x * 0.35f + 7f, y * 0.35f);
                    bool suture = Mathf.Abs(n - 0.5f) < 0.035f;
                    if (!suture) Bone(p, x + Margin, y + Margin, n > 0.6f || y > top - 2f);
                }
            }

            if (f.EyeX > 0)
            {
                Vector2 eye = new Vector2(f.EyeX + Margin, f.CenterY + f.EyeYOffset + Margin);
                float r = Mathf.Max(2.2f, f.EyeRadius + 1.4f);
                for (int x = Mathf.FloorToInt(eye.x - r); x <= Mathf.CeilToInt(eye.x + r); x++)
                for (int y = Mathf.FloorToInt(eye.y - r); y <= Mathf.CeilToInt(eye.y + r); y++)
                    if (Vector2.Distance(new Vector2(x, y), eye) <= r && OnSlab(p, x, y)) p[x, y] = Darker(Stone, 0.7f);
            }

            p = Rock(p, blank, w + h);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        /// <summary>Recadre un dessin sur ses pixels visibles, avec une petite marge.</summary>
        private static Color[,] Crop(Color[,] p, int pad)
        {
            int w = p.GetLength(0), h = p.GetLength(1), x0 = w, y0 = h, x1 = -1, y1 = -1;
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (p[x, y].a < 0.5f) continue;
                x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y);
            }

            if (x1 < 0) return p;
            x0 = Mathf.Max(0, x0 - pad); y0 = Mathf.Max(0, y0 - pad); x1 = Mathf.Min(w - 1, x1 + pad); y1 = Mathf.Min(h - 1, y1 + pad);
            var r = new Color[x1 - x0 + 1, y1 - y0 + 1];
            for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) r[x - x0, y - y0] = p[x, y];
            return r;
        }
        /// <summary>Fossile d'une bête à carapace : sa forme passée dans la pierre, teinte d'os ou de nacre selon la lumière du dessin.</summary>
        private static Color[,] CreatureSlab(Color[,] alive, bool nacre)
        {
            alive = Crop(alive, 3);
            int aw = alive.GetLength(0), ah = alive.GetLength(1);
            int w = aw + Margin * 2, h = ah + Margin * 2;
            Color[,] p = BlankSlab(w, h, aw + ah);
            var blank = (Color[,])p.Clone();
            Color dark = nacre ? C(0.44f, 0.30f, 0.16f) : C(0.30f, 0.22f, 0.16f);
            Color light = nacre ? C(0.90f, 0.70f, 0.38f) : C(0.66f, 0.52f, 0.38f);
            for (int x = 0; x < aw; x++)
            for (int y = 0; y < ah; y++)
            {
                if (alive[x, y].a < 0.5f) continue;
                int px = x + Margin, py = y + Margin;
                if (!OnSlab(p, px, py)) continue;
                float lum = Mathf.Clamp01((alive[x, y].grayscale - 0.15f) / 0.65f);
                p[px, py] = Color.Lerp(dark, light, lum);
            }

            p = Rock(p, blank, w + h);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        /// <summary>
        /// L'Helicoprion, au squelette de cartilage, ne laisse que sa spirale de dents : une grande volute couchée dans la
        /// pierre, avec l'empreinte du cartilage de la mâchoire qui la portait.
        /// </summary>
        private static Color[,] HelicoprionSlab()
        {
            const int w = 170, h = 104;
            Color[,] p = BlankSlab(w, h, 37);
            var blank = (Color[,])p.Clone();
            var c = new Vector2(88f, 50f);
            // L'empreinte de la mâchoire : une bande sombre qui part de la spirale vers l'arrière.
            var jaw = CreatureShapes.Poly(new Vector2(20f, 70f), new Vector2(60f, 74f), new Vector2(84f, 70f), new Vector2(92f, 60f),
                new Vector2(80f, 58f), new Vector2(54f, 62f), new Vector2(22f, 62f));
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                if (jaw(x + 0.5f, y + 0.5f) && OnSlab(p, x, y))
                    p[x, y] = Darker(p[x, y], Mathf.PerlinNoise(x * 0.2f, y * 0.2f) > 0.55f ? 0.8f : 0.86f);

            // Une ombre douce sous la spirale, puis la spirale en os et en émail fossilisés.
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c + new Vector2(1.5f, -1.5f));
                if (d < 46f && OnSlab(p, x, y)) p[x, y] = Darker(p[x, y], Mathf.Lerp(0.82f, 1f, d / 46f));
            }

            var tmp = new Color[w, h];
            ToothWhorl(tmp, c, 37f, C(0.84f, 0.66f, 0.44f), C(0.64f, 0.48f, 0.30f), BoneColor, C(0.26f, 0.18f, 0.12f));
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                if (tmp[x, y].a > 0.5f && OnSlab(p, x, y)) p[x, y] = tmp[x, y];

            p = Rock(p, blank, w + h);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }
        /// <summary>Le mégalodon ne laisse presque que ses dents (cartilage) : une dent géante, un morceau de mâchoire garni de dents, une rangée de vertèbres en disques.</summary>
        private static Color[,] MegalodonSlab()
        {
            const int w = 166, h = 80;
            Color[,] p = BlankSlab(w, h, 17);
            var blank = (Color[,])p.Clone();
            Color enamel = C(0.30f, 0.32f, 0.34f), enamelLight = C(0.52f, 0.54f, 0.56f), root = C(0.42f, 0.30f, 0.20f);

            // La dent géante, à gauche : triangle aux bords en dents de scie, racine brune.
            var tipT = new Vector2(30f, 70f);
            for (int x = 8; x <= 52; x++)
            for (int y = 10; y <= 72; y++)
            {
                float half = 20f * Mathf.Pow(1f - Mathf.InverseLerp(25f, 70f, y), 0.85f);   // bords un peu bombés
                float d = Mathf.Abs(x - 30f);
                bool serr = (y % 2 == 0) && Mathf.Abs(d - half) < 0.8f;
                if (y >= 25 && d <= half - (serr ? 1f : 0f))
                {
                    float shade = Mathf.InverseLerp(30f - half, 30f + half, x);
                    p[x, y] = Color.Lerp(enamelLight, enamel, shade);
                    if (Hash(x, y, 3) > 0.94f) p[x, y] = Darker(p[x, y], 0.8f);
                }
                else if (y >= 21 && y < 25 && d <= 20.5f)
                {
                    p[x, y] = Color.Lerp(C(0.30f, 0.26f, 0.22f), C(0.42f, 0.36f, 0.30f), Hash(x, y, 4));   // le bourrelet sombre
                }
                else if (y < 21 && y > 8 && d <= 21f - (21f - y) * 0.15f && d >= (16f - y) * 1.6f)
                {
                    p[x, y] = Hash(x, y, 5) > 0.9f ? Darker(root, 0.8f) : root;   // la racine en deux lobes, creusée en V
                }
            }

            // Le morceau de mâchoire, au milieu : arc d'os gris et rangée de dents.
            var c = new Vector2(92f, 18f);
            for (int x = 62; x <= 122; x++)
            for (int y = 10; y <= 70; y++)
            {
                float r = Vector2.Distance(new Vector2(x, y), c);
                if (r > 30f && r < 37f && y > 16) p[x, y] = Hash(x, y, 7) > 0.85f ? BoneLight : BoneColor;
            }

            for (int i = 0; i < 9; i++)
            {
                float a = Mathf.Lerp(20f, 160f, i / 8f) * Mathf.Deg2Rad;
                var basePt = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 37f;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                for (int k = 0; k < 7; k++)
                {
                    float half = Mathf.Lerp(3f, 0.3f, k / 6f);
                    var at = basePt + dir * k;
                    var side = new Vector2(-dir.y, dir.x);
                    for (float s = -half; s <= half; s += 0.5f)
                    {
                        int x = Mathf.RoundToInt(at.x + side.x * s), y = Mathf.RoundToInt(at.y + side.y * s);
                        if (OnSlab(p, x, y)) p[x, y] = s < 0 ? enamelLight : enamel;
                    }
                }
            }

            // Les vertèbres, à droite : disques empilés, cernés de cercles de croissance.
            for (int i = 0; i < 4; i++)
            {
                var vc = new Vector2(144f, 18f + i * 15f);
                for (int x = 130; x <= 158; x++)
                for (int y = Mathf.RoundToInt(vc.y - 7f); y <= Mathf.RoundToInt(vc.y + 7f); y++)
                {
                    float u = (x - vc.x) / 12f, t = (y - vc.y) / 6.5f;
                    float d = u * u + t * t;
                    if (d > 1f || !OnSlab(p, x, y)) continue;
                    p[x, y] = Mathf.Repeat(Mathf.Sqrt(d) * 4f, 1f) < 0.25f ? BoneColor : BoneLight;
                }
            }

            p = Rock(p, blank, w + h);
            PixelArt.SelectiveOutline(p, C(0.30f, 0.24f, 0.18f), 0.5f);
            return p;
        }

        /// <summary>
        /// Coupe la plaque en <paramref name="pieces"/> morceaux par des cassures dentelées (en travers de x, ou de y pour
        /// une bête vue de dessus) et écarte les morceaux de quelques pixels.
        /// </summary>
        private static Color[,] Split(Color[,] slab, int pieces, bool vertical, int seed)
        {
            if (pieces <= 1) return slab;
            int w = slab.GetLength(0), h = slab.GetLength(1);
            int along = vertical ? h : w, across = vertical ? w : h;
            int gaps = (pieces - 1) * Gap;
            var result = vertical ? new Color[w, h + gaps] : new Color[w + gaps, h];
            for (int a = 0; a < along; a++)
            for (int b = 0; b < across; b++)
            {
                int x = vertical ? b : a, y = vertical ? a : b;
                Color c = slab[x, y];
                if (c.a < 0.01f) continue;
                int piece = 0;
                bool crackEdge = false;
                for (int k = 1; k < pieces; k++)
                {
                    float cut = along * k / (float)pieces + (Mathf.PerlinNoise(b * 0.22f, seed + k * 3.1f) - 0.5f) * 10f + ((b + k) % 3 == 0 ? 1f : 0f);
                    if (a >= cut) piece = k;
                    if (Mathf.Abs(a - cut) < 1f) crackEdge = true;
                }

                if (crackEdge) c = Darker(c, 0.7f);
                int na = a + piece * Gap;
                if (vertical) result[x, na] = c; else result[na, y] = c;
            }

            return result;
        }
    }
}
