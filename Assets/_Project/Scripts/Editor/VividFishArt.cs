using UnityEngine;
using static FishAndChill.Editor.DetailedFish;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vingt poissons vedettes, deux par zone (décembre 2026) : dessins détaillés (<see cref="DetailedFish"/>), profil tête à
    /// droite, originaux, d'après l'anatomie et la livrée des vraies espèces. Mers chaudes ici, eaux douces et froides dans
    /// <c>VividFishArt.Cold.cs</c>.
    /// </summary>
    public static partial class VividFishArt
    {
        private static Color C(float r, float g, float b) => new Color(r, g, b);

        private static Vector2[] V(params (int x, float h)[] points)
        {
            var result = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++) result[i] = new Vector2(points[i].x, points[i].h);
            return result;
        }

        public static bool TryGet(string speciesId, out DetailedFish fish)
        {
            switch (speciesId)
            {
                case "balistoides-conspicillum": fish = ClownTriggerfish(); return true;
                case "aulostomus-chinensis": fish = Trumpetfish(); return true;
                case "synchiropus-splendidus": fish = Mandarinfish(); return true;
                case "plectorhinchus-chaetodonoides": fish = HarlequinSweetlips(); return true;
                case "zebrasoma-desjardinii": fish = SailfinTang(); return true;
                case "nemateleotris-magnifica": fish = FireGoby(); return true;
                case "cololabis-saira": fish = Saury(); return true;
                case "beryx-splendens": fish = Alfonsino(); return true;
                case "scatophagus-argus": fish = SpottedScat(); return true;
                case "cromileptes-altivelis": fish = HumpbackGrouper(); return true;
                case "oncorhynchus-nerka": fish = SockeyeSalmon(); return true;
                case "leptoclinus-maculatus": fish = DaubedShanny(); return true;
                case "diplodus-hottentotus": fish = ZebraSeabream(); return true;
                case "genypterus-capensis": fish = Kingklip(); return true;
                case "labrus-mixtus": fish = CuckooWrasse(); return true;
                case "belone-belone": fish = Garfish(); return true;
                case "pterophyllum-scalare": fish = Angelfish(); return true;
                case "corydoras-panda": fish = PandaCorydoras(); return true;
                case "gobio-gobio": fish = Gudgeon(); return true;
                case "micropterus-salmoides": fish = LargemouthBass(); return true;
                default: fish = null; return false;
            }
        }

        // ---------- Outils ----------

        private static void Line(Color[,] p, Vector2 a, Vector2 b, Color color)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 1.5f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 q = Vector2.Lerp(a, b, i / (float)Mathf.Max(1, steps));
                PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), color);
            }
        }

        /// <summary>Grosses taches rondes sur le corps : (x, t de 0 = dos à 1 = ventre, rayon).</summary>
        private static System.Func<int, int, float, Color, Color> Blotches(DetailedFish f, Color color, float strength, params (float x, float t, float r)[] spots)
        {
            return (x, y, t, c) =>
            {
                foreach ((float sx, float st, float r) in spots)
                {
                    float sy = Mathf.Lerp(f.CenterY + f.UpperAt(sx), f.CenterY - f.LowerAt(sx), st);
                    float d = (x - sx) * (x - sx) + (y - sy) * (y - sy);
                    if (d <= r * r) return Color.Lerp(c, color, strength);
                }

                return c;
            };
        }

        /// <summary>Taches rondes sur les nageoires et la queue (hors du corps), en quinconce.</summary>
        private static void FinSpots(DetailedFish f, Color[,] p, int xMin, int xMax, int period, Color color)
        {
            for (int x = Mathf.Max(0, xMin); x <= Mathf.Min(f.Width - 1, xMax); x++)
            {
                for (int y = 0; y < f.Height; y++)
                {
                    if (!PixelArt.IsFilled(p, x, y) || f.InBody(x, y)) continue;
                    int row = y / period;
                    int lx = (x + row % 2 * (period / 2)) % period;
                    int ly = y % period;
                    if (lx < 2 && ly < 2) p[x, y] = color;
                }
            }
        }

        /// <summary>Teinte une partie des nageoires selon une règle (x, y, couleur).</summary>
        private static void TintFins(DetailedFish f, Color[,] p, System.Func<int, int, Color, Color> tint)
        {
            for (int x = 0; x < f.Width; x++)
            {
                for (int y = 0; y < f.Height; y++)
                {
                    if (PixelArt.IsFilled(p, x, y) && !f.InBody(x, y)) p[x, y] = tint(x, y, p[x, y]);
                }
            }
        }

        // ---------- Île Mahana ----------

        /// <summary>Baliste clown : losange noir, gros ronds blancs sur le ventre, selle jaune réticulée, bouche orange vif, bandeau clair devant l'œil.</summary>
        private static DetailedFish ClownTriggerfish()
        {
            var pale = C(0.90f, 0.88f, 0.70f);
            var fish = new DetailedFish
            {
                Width = 92, Height = 58, CenterY = 28f,
                Upper = V((13, 3f), (20, 5f), (30, 11f), (42, 16f), (54, 17.5f), (64, 15.5f), (74, 10.5f), (82, 5.5f), (87, 2.6f)),
                Lower = V((13, 3f), (20, 5f), (30, 11f), (42, 17f), (52, 18f), (64, 14.5f), (74, 9.5f), (82, 5f), (87, 2.6f)),
                Back = C(0.13f, 0.12f, 0.15f), Flank = C(0.15f, 0.14f, 0.18f), Belly = C(0.12f, 0.11f, 0.14f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 14, Span = 9f, Base = C(0.92f, 0.86f, 0.52f), Ray = C(0.70f, 0.62f, 0.32f), Edge = C(0.14f, 0.13f, 0.15f), BaseTint = C(0.14f, 0.13f, 0.15f) },
                EyeX = 70, EyeYOffset = 7.5f, EyeRadius = 1, Iris = C(0.86f, 0.62f, 0.26f),
                GillX = 0, MouthXStart = 84, MouthXEnd = 87, MouthYOffset = 0f, MouthColor = C(0.45f, 0.12f, 0.04f), Seed = 3001,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 18, XFront = 42, HeightRear = 4f, HeightFront = 8f, Shape = FinShape.Rounded, Base = pale, Ray = C(0.66f, 0.62f, 0.44f), Edge = C(0.96f, 0.90f, 0.62f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 42, HeightRear = 4f, HeightFront = 8f, Shape = FinShape.Rounded, Base = pale, Ray = C(0.66f, 0.62f, 0.44f), Edge = C(0.96f, 0.90f, 0.62f) });
            // La première dorsale : l'épine qui se verrouille.
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 53, XFront = 63, HeightRear = 2f, HeightFront = 9f, Base = C(0.18f, 0.17f, 0.20f), Ray = C(0.10f, 0.09f, 0.12f), Edge = C(0.34f, 0.32f, 0.36f), Spiny = true });
            fish.PectoralFins.Add(new Pectoral { BaseX = 66, BaseYOffset = -1f, Length = 6, Width = 2.6f, Slope = 0.1f, Base = pale, Ray = C(0.66f, 0.62f, 0.44f), Edge = C(0.97f, 0.93f, 0.74f) });
            // Selle jaune à mailles noires sous la dorsale.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t > 0.34f || x < 36 || x > 61) return c;
                float side = Mathf.Abs(x - 48.5f) / 12.5f;
                if (t > 0.34f - side * 0.14f) return c;
                return (x + y) % 5 == 0 || (x - y + 100) % 5 == 0 ? C(0.16f, 0.14f, 0.12f) : C(0.92f, 0.80f, 0.30f);
            });
            fish.BodyPatterns.Add(Blotches(fish, C(0.97f, 0.97f, 0.95f), 1f,
                (30f, 0.56f, 2.6f), (39f, 0.55f, 3.1f), (49f, 0.54f, 3.4f), (59f, 0.58f, 3.1f),
                (25f, 0.86f, 1.5f), (34f, 0.78f, 2.7f), (44f, 0.76f, 3.3f), (54f, 0.77f, 3.2f), (64f, 0.80f, 2.6f),
                (39f, 0.95f, 2.1f), (49f, 0.95f, 2.3f), (59f, 0.96f, 2f)));
            // Bandeau clair devant l'œil et large bouche orange cerclée de blanc.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x >= 83) return C(0.98f, 0.52f, 0.10f);
                if (x == 82 || x == 81) return C(0.97f, 0.94f, 0.82f);
                return x >= 74 && x <= 76 && t > 0.10f && t < 0.42f ? C(0.88f, 0.84f, 0.66f) : c;
            });
            return fish;
        }

        /// <summary>Poisson-trompette, forme jaune : long tube, museau démesuré au bout évasé, petites épines détachées sur le dos, dorsale et anale reculées barrées de noir.</summary>
        private static DetailedFish Trumpetfish()
        {
            var fin = C(0.98f, 0.88f, 0.36f);
            var ray = C(0.82f, 0.64f, 0.14f);
            var edge = C(1f, 0.95f, 0.62f);
            var fish = new DetailedFish
            {
                Width = 128, Height = 30, CenterY = 14f,
                Upper = V((12, 1.6f), (20, 2f), (27, 4f), (40, 5f), (62, 5.3f), (78, 5f), (88, 4.2f), (95, 3f), (108, 2.5f), (119, 2.6f), (124, 3f), (126, 2f)),
                Lower = V((12, 1.6f), (20, 2f), (27, 4f), (40, 5f), (62, 5.2f), (78, 4.8f), (88, 4f), (95, 3.2f), (108, 2.8f), (119, 3.2f), (124, 2f), (126, 0.8f)),
                Back = C(0.90f, 0.70f, 0.10f), Flank = C(0.98f, 0.82f, 0.20f), Belly = C(1f, 0.92f, 0.54f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 13, Span = 5.5f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 88, EyeYOffset = 1.5f, EyeRadius = 1, Iris = C(0.98f, 0.94f, 0.70f),
                GillX = 80, GillStrength = 0.25f, MouthXStart = 121, MouthXEnd = 126, MouthYOffset = 0f, MouthSlope = -0.2f, Seed = 3002,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 33, HeightRear = 2f, HeightFront = 6.5f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 33, HeightRear = 2f, HeightFront = 6.5f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 50, XFront = 55, HeightRear = 3f, HeightFront = 2f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 77, BaseYOffset = -1f, Length = 5, Width = 2f, Slope = 0.1f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add(Lines(new[] { 0.28f, 0.52f, 0.76f }, C(0.80f, 0.58f, 0.06f), 0.4f, 24, 84));
            fish.Overlays.Add((f, p) =>
            {
                // Petites épines libres le long du dos.
                for (int x = 38; x <= 74; x += 5)
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x));
                    PixelArt.Set(p, x, y + 1, C(0.92f, 0.74f, 0.16f));
                    PixelArt.Set(p, x - 1, y + 2, C(1f, 0.93f, 0.56f));
                }

                // Barre noire au pied des nageoires reculées, deux points noirs sur la queue.
                TintFins(f, p, (x, y, c) =>
                {
                    float dy = Mathf.Abs(y - f.CenterY);
                    if (x >= 22 && x <= 32 && dy > 4.5f && dy < 7f) return C(0.16f, 0.13f, 0.10f);
                    return x >= 4 && x <= 6 && dy >= 2f && dy <= 4f ? C(0.14f, 0.12f, 0.10f) : c;
                });

                // Barbillon sous le bout du museau.
                PixelArt.Set(p, 122, Mathf.RoundToInt(f.CenterY - 4f), C(0.96f, 0.80f, 0.28f));
                PixelArt.Set(p, 121, Mathf.RoundToInt(f.CenterY - 5f), C(0.84f, 0.64f, 0.14f));
            });
            return fish;
        }

        // ---------- Grande Barrière ----------

        /// <summary>Poisson-mandarin : petit et trapu, labyrinthe bleu électrique et orange, grande première dorsale à filament, pelviennes en éventail, gros yeux hauts cerclés de rouge.</summary>
        private static DetailedFish Mandarinfish()
        {
            var blue = C(0.10f, 0.34f, 0.86f);
            var orange = C(0.96f, 0.46f, 0.10f);
            var edge = C(0.14f, 0.62f, 0.98f);
            var fish = new DetailedFish
            {
                Width = 84, Height = 54, CenterY = 24f,
                Upper = V((14, 3f), (22, 5f), (36, 8f), (50, 10f), (60, 10.5f), (68, 10f), (74, 7f), (79, 2.5f)),
                Lower = V((14, 3f), (22, 4.5f), (36, 7f), (50, 8.5f), (60, 8.5f), (68, 7.5f), (74, 5.5f), (79, 2.5f)),
                Back = orange, Flank = orange, Belly = C(0.98f, 0.66f, 0.26f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 15, Span = 10f, Base = orange, Ray = C(0.80f, 0.24f, 0.08f), Edge = edge },
                EyeX = 68, EyeYOffset = 7f, EyeRadius = 2, Iris = C(0.92f, 0.24f, 0.12f),
                GillX = 0, MouthXStart = 74, MouthXEnd = 79, MouthYOffset = -1.5f, MouthColor = C(0.06f, 0.14f, 0.40f), Seed = 3003,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 44, HeightRear = 7f, HeightFront = 9f, Shape = FinShape.Rounded, Base = orange, Ray = C(0.78f, 0.26f, 0.08f), Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 47, XFront = 59, HeightRear = 8f, HeightFront = 13f, Shape = FinShape.Rounded, Base = orange, Ray = C(0.78f, 0.26f, 0.08f), Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 38, HeightRear = 7f, HeightFront = 6f, Shape = FinShape.Rounded, Base = blue, Ray = C(0.06f, 0.20f, 0.60f), Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 45, XFront = 60, HeightRear = 13f, HeightFront = 8f, Shape = FinShape.Rounded, Base = C(0.12f, 0.58f, 0.50f), Ray = C(0.06f, 0.30f, 0.60f), Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 56, BaseYOffset = -2f, Length = 11, Width = 4.5f, Slope = 0.15f, Base = C(0.16f, 0.66f, 0.72f), Ray = C(0.08f, 0.36f, 0.74f), Edge = C(0.42f, 0.86f, 0.98f) });
            // Labyrinthe : rubans bleus sinueux bordés de bleu nuit sur fond orange.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 63)
                {
                    // La tête : bleu-vert barré de lignes orange.
                    Color face = Color.Lerp(C(0.08f, 0.52f, 0.62f), C(0.30f, 0.74f, 0.46f), t);
                    return Mathf.Sin(x * 0.9f + y * 0.55f) > 0.62f ? orange : face;
                }

                float w = Mathf.Sin(x * 0.42f + Mathf.Sin(y * 0.55f) * 2.1f) + Mathf.Sin(y * 0.62f + Mathf.Sin(x * 0.3f) * 1.7f);
                if (w > 0.42f) return blue;
                return w > 0.12f ? C(0.05f, 0.14f, 0.44f) : c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Nageoires striées de bleu et filament de la première dorsale.
                TintFins(f, p, (x, y, c) =>
                {
                    float band = Mathf.Sin((y - f.CenterY) * 0.95f + Mathf.Sin(x * 0.35f) * 1.3f);
                    return band > 0.55f ? Color.Lerp(c, y > f.CenterY || x < 15 ? blue : orange, 0.8f) : c;
                });
                float top = f.CenterY + f.UpperAt(57f) + 12f;
                Line(p, new Vector2(57f, top), new Vector2(51f, top + 6f), edge);
            });
            return fish;
        }

        /// <summary>Gaterin arlequin (adulte) : haut, front bombé, grosses lèvres, blanc verdâtre criblé de ronds brun-noir jusque sur les nageoires.</summary>
        private static DetailedFish HarlequinSweetlips()
        {
            var fin = C(0.40f, 0.36f, 0.28f);
            var ray = C(0.24f, 0.20f, 0.16f);
            var edge = C(0.18f, 0.15f, 0.12f);
            var dark = C(0.22f, 0.17f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 100, Height = 54, CenterY = 23f,
                Upper = V((14, 3.5f), (22, 6f), (36, 11f), (52, 15f), (66, 16.5f), (77, 15.5f), (85, 12.5f), (90, 8f), (93, 3.5f), (94, 1.5f)),
                Lower = V((14, 3.5f), (22, 5f), (36, 9f), (52, 11.5f), (66, 11.5f), (77, 10f), (85, 8.2f), (90, 6.6f), (93, 5f), (94, 3f)),
                Back = C(0.70f, 0.70f, 0.56f), Flank = C(0.90f, 0.89f, 0.78f), Belly = C(0.97f, 0.96f, 0.90f), ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 1, XBase = 15, Span = 11f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 81, EyeYOffset = 6f, EyeRadius = 2, Iris = C(0.82f, 0.66f, 0.30f),
                GillX = 73, GillStrength = 0.3f, MouthXStart = 88, MouthXEnd = 94, MouthYOffset = -1.5f, Seed = 3004,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 44, XFront = 70, HeightRear = 6f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 43, HeightRear = 6f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 37, HeightRear = 5f, HeightFront = 8f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 57, XFront = 66, HeightRear = 9f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 70, BaseYOffset = -3f, Length = 10, Width = 3f, Slope = 0.2f, Base = fin, Ray = ray, Edge = C(0.56f, 0.50f, 0.40f) });
            // Ronds sombres serrés en quinconce, qui s'éteignent au bas du ventre.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t > 0.80f || x > 91) return c;
                int row = Mathf.FloorToInt(y / 5f);
                float lx = Mathf.Repeat(x + (row % 2) * 3f, 6f) - 2.5f;
                float ly = Mathf.Repeat(y, 5f) - 2f;
                return lx * lx + ly * ly <= 2.4f ? dark : c;
            });
            fish.BodyPatterns.Add((x, y, t, c) => x >= 90 && t > 0.40f ? Color.Lerp(c, C(0.94f, 0.78f, 0.66f), 0.7f) : c);
            fish.Overlays.Add((f, p) => FinSpots(f, p, 0, 70, 6, C(0.86f, 0.84f, 0.72f)));
            return fish;
        }

        // ---------- Maldives ----------

        /// <summary>Chirurgien voilier : disque à museau en bec, dorsale et anale immenses déployées en voiles, rayures fines jaunes et bleu-gris, queue bleue pointillée, aiguillon blanc.</summary>
        private static DetailedFish SailfinTang()
        {
            var fin = C(0.34f, 0.30f, 0.30f);
            var ray = C(0.20f, 0.18f, 0.22f);
            var edge = C(0.62f, 0.66f, 0.70f);
            var fish = new DetailedFish
            {
                Width = 84, Height = 82, CenterY = 40f,
                Upper = V((13, 3f), (19, 6f), (27, 13f), (38, 18f), (48, 19f), (58, 17f), (66, 11.5f), (73, 5.5f), (79, 2f)),
                Lower = V((13, 3f), (19, 6f), (27, 13f), (38, 18f), (48, 19f), (58, 16f), (66, 10.5f), (73, 5.5f), (79, 2.4f)),
                Back = C(0.36f, 0.32f, 0.30f), Flank = C(0.46f, 0.42f, 0.38f), Belly = C(0.56f, 0.52f, 0.44f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 1, XBase = 14, Span = 11f, Base = C(0.16f, 0.30f, 0.56f), Ray = C(0.10f, 0.18f, 0.38f), Edge = C(0.56f, 0.72f, 0.92f) },
                EyeX = 64, EyeYOffset = 6f, EyeRadius = 1, Iris = C(0.90f, 0.72f, 0.28f),
                GillX = 57, GillStrength = 0.3f, MouthXStart = 76, MouthXEnd = 79, MouthYOffset = -0.5f, Seed = 3005,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 17, XFront = 60, HeightRear = 17f, HeightFront = 11f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 17, XFront = 52, HeightRear = 17f, HeightFront = 10f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 54, XFront = 59, HeightRear = 9f, HeightFront = 3f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 55, BaseYOffset = -2f, Length = 9, Width = 3f, Slope = 0.2f, Base = C(0.80f, 0.70f, 0.42f), Ray = C(0.54f, 0.44f, 0.24f), Edge = C(0.94f, 0.88f, 0.62f) });
            // Bandes verticales : jaunes fines, gris-bleu larges ; points jaunes sur la tête et le ventre.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 58) return (x + y / 2 * 3) % 4 == 0 && y % 2 == 0 ? C(0.94f, 0.82f, 0.40f) : C(0.54f, 0.50f, 0.42f);
                int k = (x + Mathf.RoundToInt(Mathf.Sin(y * 0.16f) * 1.2f) + 60) % 8;
                if (t > 0.78f && y % 3 == 0) return C(0.90f, 0.78f, 0.40f);
                return k == 0 ? C(0.96f, 0.78f, 0.24f) : k == 3 || k == 4 ? C(0.66f, 0.74f, 0.82f) : k == 5 ? C(0.20f, 0.18f, 0.22f) : c;
            });
            fish.BodyPatterns.Add((x, y, t, c) => x >= 65 && x <= 66 || x >= 56 && x <= 58 ? Color.Lerp(c, C(0.16f, 0.14f, 0.16f), 0.75f) : c);
            fish.Overlays.Add((f, p) =>
            {
                TintFins(f, p, (x, y, c) =>
                {
                    if (x < 14) return (x + y) % 4 == 0 && y % 2 == 0 ? C(0.80f, 0.90f, 0.98f) : c;
                    // Arcs clairs des voiles, parallèles au bord.
                    float above = y > f.CenterY ? y - f.CenterY - f.UpperAt(x) : f.CenterY - y - f.LowerAt(x);
                    return Mathf.Repeat(above, 4f) < 1f ? Color.Lerp(c, C(0.84f, 0.72f, 0.36f), 0.65f) : c;
                });
                // Le « scalpel » blanc du pédoncule.
                for (int x = 15; x <= 19; x++) PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY), C(0.98f, 0.98f, 0.96f));
            });
            return fish;
        }

        /// <summary>Gobie de feu : fuseau blanc nacré qui vire au jaune puis au rouge vif vers la queue, longue plume blanche dressée sur la nuque, tête jaune.</summary>
        private static DetailedFish FireGoby()
        {
            var fin = C(0.92f, 0.22f, 0.12f);
            var ray = C(0.60f, 0.08f, 0.08f);
            var edge = C(0.40f, 0.04f, 0.10f);
            var fish = new DetailedFish
            {
                Width = 92, Height = 46, CenterY = 16f,
                Upper = V((14, 3f), (24, 4.5f), (42, 6f), (60, 6.6f), (72, 6.4f), (80, 5f), (86, 2.4f), (88, 1f)),
                Lower = V((14, 3f), (24, 4.3f), (42, 5.6f), (60, 6f), (72, 5.6f), (80, 4.4f), (86, 2.4f), (88, 1.2f)),
                Back = C(0.96f, 0.94f, 0.86f), Flank = C(0.99f, 0.98f, 0.94f), Belly = C(1f, 1f, 0.98f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 15, Span = 8f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 80, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.56f, 0.66f, 0.78f),
                GillX = 72, GillStrength = 0.15f, MouthXStart = 85, MouthXEnd = 88, MouthYOffset = 0f, MouthSlope = -0.3f, MouthColor = C(0.50f, 0.28f, 0.20f), Seed = 3006,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 18, XFront = 54, HeightRear = 6f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 50, HeightRear = 5f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 64, XFront = 69, HeightRear = 6f, HeightFront = 2f, Base = C(0.98f, 0.96f, 0.90f), Ray = C(0.84f, 0.78f, 0.70f), Edge = C(1f, 1f, 0.98f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 70, BaseYOffset = -1f, Length = 8, Width = 2.6f, Slope = 0.1f, Base = C(0.98f, 0.96f, 0.90f), Ray = C(0.82f, 0.78f, 0.70f), Edge = C(1f, 1f, 0.98f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 74) return Color.Lerp(c, C(0.98f, 0.82f, 0.34f), Mathf.InverseLerp(74f, 84f, x) * 0.75f);
                float k = Mathf.InverseLerp(56f, 22f, x);
                Color fire = k < 0.45f ? Color.Lerp(c, C(1f, 0.72f, 0.24f), k / 0.45f) : Color.Lerp(C(1f, 0.72f, 0.24f), C(0.84f, 0.10f, 0.10f), (k - 0.45f) / 0.55f);
                return fire;
            });
            // Petites marques violettes sur la tête.
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.16f && x > 70 && x < 86 && x % 3 == 0 ? Color.Lerp(c, C(0.62f, 0.30f, 0.66f), 0.7f) : c);
            fish.Overlays.Add((f, p) =>
            {
                // La longue plume de la nuque, inclinée vers l'arrière.
                float y0 = f.CenterY + f.UpperAt(68f);
                for (int i = 0; i <= 22; i++)
                {
                    float u = i / 22f;
                    float x = 68f - u * u * 9f;
                    float y = y0 + u * 21f;
                    int w = u < 0.55f ? 2 : 1;
                    for (int k = 0; k < w; k++) PixelArt.Set(p, Mathf.RoundToInt(x) - k, Mathf.RoundToInt(y), k == 0 ? C(1f, 0.99f, 0.92f) : C(0.96f, 0.84f, 0.54f));
                }
            });
            return fish;
        }

        // ---------- Baie japonaise ----------

        /// <summary>Balaou du Pacifique (sanma) : lame d'argent très fine, dos bleu acier, petit bec à pointe jaune, pinnules, queue fourchue.</summary>
        private static DetailedFish Saury()
        {
            var fin = C(0.44f, 0.52f, 0.58f);
            var ray = C(0.28f, 0.34f, 0.42f);
            var edge = C(0.68f, 0.76f, 0.80f);
            var fish = new DetailedFish
            {
                Width = 118, Height = 28, CenterY = 14f,
                Upper = V((14, 1.4f), (22, 2.4f), (38, 4.4f), (60, 5.4f), (80, 5.4f), (94, 4.4f), (104, 2.8f), (111, 1.4f), (115, 0.6f)),
                Lower = V((14, 1.4f), (22, 2.4f), (38, 4.8f), (60, 6f), (80, 6f), (94, 4.8f), (104, 3f), (111, 1.6f), (116, 0.8f)),
                Back = C(0.10f, 0.24f, 0.36f), Flank = C(0.74f, 0.82f, 0.88f), Belly = C(0.97f, 0.98f, 0.98f), FlankStart = 0.42f, BellyStart = 0.6f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 9.5f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 101, EyeYOffset = 0.8f, EyeRadius = 1, Iris = C(0.90f, 0.90f, 0.82f),
                GillX = 93, GillStrength = 0.3f, MouthXStart = 108, MouthXEnd = 116, MouthYOffset = 0f, Seed = 3007,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 32, XFront = 42, HeightRear = 1f, HeightFront = 4f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 32, XFront = 45, HeightRear = 1f, HeightFront = 4f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 58, XFront = 62, HeightRear = 3f, HeightFront = 1f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 91, BaseYOffset = 0.5f, Length = 7, Width = 1.5f, Slope = 0.1f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.Abs(t - 0.36f) < 0.05f && x > 20 && x < 94 ? Color.Lerp(c, C(0.24f, 0.56f, 0.76f), 0.75f) : c);
            fish.BodyPatterns.Add((x, y, t, c) => x >= 112 ? C(0.96f, 0.76f, 0.22f) : c);
            fish.Details.Add(Spots(10, 30, 88, 0.46f, 0.66f, C(0.30f, 0.46f, 0.60f), null, 3017, 0.2f));
            fish.Overlays.Add((f, p) =>
            {
                // Pinnules derrière la dorsale et l'anale.
                for (int x = 18; x <= 30; x += 3)
                {
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1, C(0.36f, 0.46f, 0.54f));
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1, C(0.60f, 0.68f, 0.74f));
                }
            });
            return fish;
        }

        /// <summary>Béryx long (kinmedai) : rouge vif à reflets argent, corps haut, œil doré énorme, dorsale courte et pointue, queue très échancrée.</summary>
        private static DetailedFish Alfonsino()
        {
            var fin = C(0.92f, 0.20f, 0.16f);
            var ray = C(0.66f, 0.08f, 0.10f);
            var edge = C(1f, 0.48f, 0.36f);
            var fish = new DetailedFish
            {
                Width = 98, Height = 56, CenterY = 26f,
                Upper = V((17, 2f), (24, 3.5f), (36, 8.5f), (50, 12.5f), (62, 14f), (74, 12.5f), (83, 8.5f), (89, 4.5f), (93, 1.6f)),
                Lower = V((17, 2f), (24, 3.5f), (36, 8f), (50, 11.5f), (62, 12.5f), (74, 11f), (83, 8.5f), (89, 5.5f), (93, 2.2f)),
                Back = C(0.80f, 0.08f, 0.10f), Flank = C(0.94f, 0.30f, 0.24f), Belly = C(0.99f, 0.78f, 0.72f), FlankStart = 0.34f, BellyStart = 0.6f, ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 18, Span = 19f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 80, EyeYOffset = 3f, EyeRadius = 3, Iris = C(0.98f, 0.80f, 0.28f),
                GillX = 70, GillStrength = 0.3f, MouthXStart = 85, MouthXEnd = 93, MouthYOffset = -1f, MouthSlope = -0.3f, Seed = 3008,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 41, XFront = 56, HeightRear = 3f, HeightFront = 12f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 25, XFront = 48, HeightRear = 3f, HeightFront = 8f, Shape = FinShape.Falcate, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 57, XFront = 64, HeightRear = 8f, HeightFront = 3f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 68, BaseYOffset = -2f, Length = 12, Width = 2.6f, Slope = 0.15f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add(Lines(new[] { 0.32f, 0.46f, 0.60f }, C(1f, 0.86f, 0.82f), 0.32f, 22, 68));
            fish.Details.Add((f, p) =>
            {
                // La pupille des profondeurs : large et sombre (repeinte par l'œil), pommettes argentées.
                for (int x = 74; x <= 86; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY - 5f - Mathf.Abs(x - 80) * 0.2f);
                    if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(1f, 0.92f, 0.90f), 0.6f);
                }
            });
            fish.IrisDrawn += (f, p) =>
            {
                int ey = Mathf.RoundToInt(f.CenterY + f.EyeYOffset);
                for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++) PixelArt.Set(p, f.EyeX + dx, ey + dy, C(0.05f, 0.05f, 0.08f));
            };
            return fish;
        }

        // ---------- Baie d'Ha Long ----------

        /// <summary>Scatophage tacheté : galette presque ronde, petite tête au front creusé, bronze doré à reflets verts et nacre, dos rouge orangé, grosses taches rondes brun-noir, fortes épines dorsales, voiles arrondies à l'arrière.</summary>
        private static DetailedFish SpottedScat()
        {
            var fin = C(0.74f, 0.62f, 0.28f);
            var ray = C(0.46f, 0.34f, 0.14f);
            var edge = C(0.94f, 0.84f, 0.48f);
            var dark = C(0.17f, 0.12f, 0.10f);
            var fish = new DetailedFish
            {
                Width = 94, Height = 80, CenterY = 37f,
                Upper = V((16, 4f), (22, 8f), (30, 16f), (40, 22f), (51, 24f), (61, 22.5f), (68, 18f), (73, 13f), (77, 9.5f), (81, 7.2f), (84, 5f), (86, 2f)),
                Lower = V((16, 4f), (22, 8f), (30, 15.5f), (40, 20.5f), (51, 21.5f), (61, 20.5f), (68, 18f), (74, 14f), (79, 9.8f), (83, 6.6f), (85, 4.4f), (86, 2.4f)),
                Back = C(0.62f, 0.50f, 0.20f), Flank = C(0.84f, 0.78f, 0.44f), Belly = C(0.97f, 0.95f, 0.84f), FlankStart = 0.4f, BellyStart = 0.66f, ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 1, XBase = 17, Span = 12f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 75, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.96f, 0.50f, 0.18f),
                GillX = 66, GillStrength = 0.3f, MouthXStart = 82, MouthXEnd = 86, MouthYOffset = -1.5f, Seed = 3009,
            };
            // Dorsale en deux parties : épines détachées devant, voile arrondie derrière ; l'anale lui répond.
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 19, XFront = 39, HeightRear = 8f, HeightFront = 9f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 19, XFront = 41, HeightRear = 8f, HeightFront = 9f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 40, XFront = 62, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = C(0.60f, 0.38f, 0.16f), Ray = C(0.34f, 0.18f, 0.10f), Edge = C(0.80f, 0.56f, 0.26f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 55, XFront = 63, HeightRear = 10f, HeightFront = 3f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 64, BaseYOffset = -4f, Length = 9, Width = 3f, Slope = 0.2f, Base = C(0.96f, 0.88f, 0.58f), Ray = C(0.70f, 0.56f, 0.28f), Edge = C(1f, 0.97f, 0.78f) });
            // Dos rouge orangé qui fond dans le bronze, reflet vert au milieu du flanc.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t < 0.30f) c = Color.Lerp(c, C(0.88f, 0.32f, 0.12f), 0.72f * Mathf.InverseLerp(0.30f, 0.04f, t));
                float sheen = Mathf.InverseLerp(0.24f, 0.46f, t) * Mathf.InverseLerp(0.72f, 0.50f, t);
                return Color.Lerp(c, C(0.56f, 0.74f, 0.46f), 0.45f * sheen);
            });
            // Barre sombre qui descend du front à travers l'œil, museau doré.
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.Abs(x - 75f) <= 2.2f && t < 0.62f ? Color.Lerp(c, dark, 0.5f * Mathf.InverseLerp(0.62f, 0.40f, t)) : c);
            // Taches rondes, grandes au milieu, petites vers la queue et le ventre, au bord fondu.
            (float x, float t, float r)[] spots =
            {
                (23f, 0.30f, 1.6f), (22f, 0.68f, 1.5f), (29f, 0.50f, 2.2f), (32f, 0.20f, 2.2f), (33f, 0.78f, 1.9f), (38f, 0.37f, 2.8f), (39f, 0.62f, 2.4f),
                (43f, 0.14f, 2.5f), (46f, 0.80f, 2f), (48f, 0.49f, 3f), (50f, 0.28f, 2.8f), (55f, 0.11f, 2.3f), (56f, 0.66f, 2.4f), (59f, 0.40f, 2.7f),
                (62f, 0.20f, 2.2f), (67f, 0.58f, 1.8f), (69f, 0.32f, 1.9f), (58f, 0.86f, 1.6f),
            };
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                foreach ((float sx, float st, float r) in spots)
                {
                    float sy = Mathf.Lerp(fish.CenterY + fish.UpperAt(sx), fish.CenterY - fish.LowerAt(sx), st);
                    float d = Mathf.Sqrt((x - sx) * (x - sx) + (y - sy) * (y - sy));
                    if (d <= r) return dark;
                    if (d <= r + 0.9f) return Color.Lerp(c, dark, 0.38f);
                }

                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Fortes épines de la première dorsale, penchées vers l'arrière.
                float[] heights = { 4f, 8f, 10f, 9f, 8f, 7f };
                for (int i = 0; i < heights.Length; i++)
                {
                    float x = 62f - i * 4f;
                    float y = f.CenterY + f.UpperAt(x);
                    for (float k = 0f; k <= heights[i]; k += 0.5f)
                    {
                        int px = Mathf.RoundToInt(x - k * 0.3f);
                        int py = Mathf.RoundToInt(y + k);
                        PixelArt.Set(p, px, py, C(0.95f, 0.78f, 0.42f));
                        // Membrane brune tendue derrière chaque épine, plus basse que la pointe.
                        for (int m = 1; m <= 3 && k < heights[i] - m * 1.6f; m++) PixelArt.Set(p, px - m, py, C(0.56f, 0.33f, 0.14f));
                    }
                }

                // Ventre nacré : l'ombre froide y est réchauffée.
                for (int x = 0; x < f.Width; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    if (!f.InBody(x, y)) continue;
                    float warm = Mathf.InverseLerp(0.58f, 0.80f, f.BodyT(x, y)) * 0.5f;
                    float lit = Mathf.InverseLerp(0.14f, 0.36f, p[x, y].maxColorComponent);
                    if (lit > 0f) p[x, y] = Color.Lerp(Color.Lerp(p[x, y], new Color(p[x, y].r, p[x, y].g, p[x, y].r), warm), C(0.95f, 0.88f, 0.66f), warm * lit);
                }

                // Rangées de points sur la voile arrière, l'anale et la queue.
                TintFins(f, p, (x, y, c) =>
                {
                    if (x < 16) return x >= 6 && x <= 8 && Mathf.Abs(y - f.CenterY) % 4 < 2 ? Color.Lerp(c, dark, 0.75f) : c;
                    if (x > 39) return c;
                    float above = y > f.CenterY ? y - f.CenterY - f.UpperAt(x) : f.CenterY - y - f.LowerAt(x);
                    return above > 4f && above < 6.2f && x % 5 < 2 ? Color.Lerp(c, dark, 0.75f) : c;
                });
            });
            return fish;
        }

        /// <summary>Mérou bossu : petite tête concave qui plonge sous une nuque bossue, corps haut gris pâle à gros pois noirs, pois jusque sur toutes les nageoires arrondies.</summary>
        private static DetailedFish HumpbackGrouper()
        {
            var fin = C(0.80f, 0.80f, 0.78f);
            var ray = C(0.58f, 0.58f, 0.58f);
            var edge = C(0.94f, 0.94f, 0.92f);
            var dot = C(0.13f, 0.12f, 0.13f);
            var fish = new DetailedFish
            {
                Width = 100, Height = 60, CenterY = 25f,
                Upper = V((15, 4f), (24, 8f), (36, 14f), (50, 18f), (62, 18f), (72, 13f), (80, 8f), (88, 5f), (95, 1.8f)),
                Lower = V((15, 4f), (24, 6.5f), (36, 10f), (50, 12f), (62, 12f), (72, 10f), (80, 7.5f), (88, 5f), (95, 2.4f)),
                Back = C(0.66f, 0.64f, 0.62f), Flank = C(0.86f, 0.85f, 0.82f), Belly = C(0.96f, 0.96f, 0.94f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 16, Span = 11f, Base = fin, Ray = ray, Edge = edge },
                EyeX = 82, EyeYOffset = 3.5f, EyeRadius = 1, Iris = C(0.66f, 0.60f, 0.48f),
                GillX = 70, GillStrength = 0.28f, MouthXStart = 87, MouthXEnd = 95, MouthYOffset = -0.5f, MouthSlope = -0.15f, Seed = 3010,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 62, HeightRear = 8f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 21, XFront = 38, HeightRear = 8f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 56, XFront = 65, HeightRear = 9f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 68, BaseYOffset = -3f, Length = 11, Width = 4f, Slope = 0.15f, Base = fin, Ray = ray, Edge = edge });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.12f + 3f, y * 0.14f) > 0.56f && t < 0.75f ? Color.Lerp(c, C(0.52f, 0.49f, 0.47f), 0.45f) : c);
            fish.BodyPatterns.Add(Blotches(fish, dot, 1f,
                (22f, 0.40f, 1.5f), (30f, 0.22f, 1.8f), (32f, 0.66f, 1.7f), (41f, 0.40f, 2f), (44f, 0.12f, 1.6f), (46f, 0.74f, 1.7f), (53f, 0.28f, 2f),
                (57f, 0.56f, 1.9f), (61f, 0.86f, 1.3f), (64f, 0.18f, 1.7f), (67f, 0.42f, 1.5f), (74f, 0.26f, 1.3f), (75f, 0.68f, 1.3f), (80f, 0.72f, 1.1f), (87f, 0.30f, 1.1f)));
            fish.Overlays.Add((f, p) =>
            {
                foreach ((int x, int y) in new[] { (6, 25), (5, 32), (6, 18), (11, 28), (11, 21), (27, 37), (34, 43), (42, 47), (51, 49), (59, 47), (27, 14), (33, 10), (60, 8), (62, 12), (60, 21), (64, 24) })
                {
                    for (int dx = 0; dx < 2; dx++)
                    for (int dy = 0; dy < 2; dy++)
                    {
                        if (PixelArt.IsFilled(p, x + dx, y + dy)) p[x + dx, y + dy] = dot;
                    }
                }
            });
            return fish;
        }
    }
}
