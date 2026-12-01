using UnityEngine;
using static FishAndChill.Editor.DetailedFish;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Poissons osseux ajoutés ensuite, dans le style détaillé des autres (<see cref="DetailedFish"/> : corps en volume
    /// éclairé par paliers, écailles, nageoires à rayons) : marlin bleu, poisson-flûte, blobfish, poisson porc-épic,
    /// ranchu, poisson-ruban, guppy, carpe koï, coryphène, poisson rouge, barramundi, saumonée léopard, poisson-reine. Profil tête à droite, dessins originaux d'après les vraies espèces.
    /// </summary>
    public static class NewDetailedFishArt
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
                case "makaira-nigricans": fish = Marlin(); return true;
                case "fistularia-commersonii": fish = Cornetfish(); return true;
                case "psychrolutes-marcidus": fish = Blobfish(); return true;
                case "diodon-holocanthus": fish = Porcupine(); return true;
                case "carassius-auratus-ranchu": fish = Ranchu(); return true;
                case "regalecus-glesne": fish = Oarfish(); return true;
                case "poecilia-reticulata": fish = Guppy(); return true;
                case "cyprinus-rubrofuscus": fish = Koi(); return true;
                case "coryphaena-hippurus": fish = Dorado(); return true;
                case "carassius-auratus": fish = Goldfish(); return true;
                case "lates-calcarifer": fish = Barramundi(); return true;
                case "plectropomus-leopardus": fish = LeopardGrouper(); return true;
                case "scomberoides-commersonnianus": fish = Queenfish(); return true;
                case "amphiprion-percula": fish = Clownfish(); return true;
                case "paracanthurus-hepatus": fish = BlueTang(); return true;
                case "zanclus-cornutus": fish = MoorishIdol(); return true;
                case "pomacanthus-imperator": fish = EmperorAngelfish(); return true;
                case "ostracion-cubicus": fish = Boxfish(); return true;
                case "balistoides-viridescens": fish = TitanTrigger(); return true;
                case "cheilinus-undulatus": fish = Napoleon(); return true;
                case "bolbometopon-muricatum": fish = Bumphead(); return true;
                case "paracheirodon-innesi": fish = NeonTetra(); return true;
                case "thunnus-albacares": fish = YellowfinTuna(); return true;
                case "toxotes-jaculatrix": fish = Archerfish(); return true;
                case "salmo-salar": fish = AtlanticSalmon(); return true;
                case "silurus-glanis": fish = WelsCatfish(); return true;
                case "anguilla-anguilla": fish = EuropeanEel(); return true;
                case "cyclopterus-lumpus": fish = Lumpsucker(); return true;
                case "lophius-piscatorius": fish = Anglerfish(false); return true;
                case "lophius-vomerinus": fish = Anglerfish(true); return true;
                case "pleuronectes-platessa": fish = Plaice(); return true;
                case "hippoglossus-hippoglossus": fish = Halibut(); return true;
                case "anarhichas-lupus": fish = Wolffish(); return true;
                case "trichiurus-lepturus": fish = Cutlassfish(); return true;
                case "gadus-morhua": fish = Gadoid(0); return true;
                case "melanogrammus-aeglefinus": fish = Gadoid(1); return true;
                case "pollachius-virens": fish = Gadoid(2); return true;
                case "molva-molva": fish = Gadoid(3); return true;
                case "scomber-scombrus": fish = Mackerel(); return true;
                case "sebastes-norvegicus": fish = Redfish(); return true;
                case "naso-unicornis": fish = Unicornfish(); return true;
                case "arothron-hispidus": fish = WhiteSpottedPuffer(); return true;
                case "lutjanus-sebae": fish = EmperorSnapper(); return true;
                case "forcipiger-flavissimus": fish = LongnoseButterfly(); return true;
                case "gnathanodon-speciosus": fish = GoldenTrevally(); return true;
                case "acanthurus-leucosternon": fish = PowderBlueTang(); return true;
                case "chrysiptera-cyanea": fish = BlueDamsel(); return true;
                case "myripristis-murdjan": fish = Soldierfish(); return true;
                case "cetoscarus-bicolor": fish = BicolorParrotfish(); return true;
                case "gymnothorax-javanicus": fish = Moray(true); return true;
                case "gymnothorax-kidako": fish = Moray(false); return true;
                case "echeneis-naucrates": fish = Remora(); return true;
                case "platycephalus-indicus": fish = Flathead(); return true;
                case "pampus-argenteus": fish = Pomfret(); return true;
                case "rachycentron-canadum": fish = Cobia(); return true;
                case "katsuwonus-pelamis": fish = Skipjack(); return true;
                case "scomberomorus-commerson": fish = SpanishMackerel(); return true;
                case "epinephelus-lanceolatus": fish = GiantGrouper(); return true;
                case "cephalopholis-miniata": fish = CoralHind(); return true;
                case "caesio-xanthonota": fish = YellowbackFusilier(); return true;
                case "piaractus-brachypomus": fish = Pacu(); return true;
                case "dichistius-capensis": fish = Galjoen(); return true;
                case "pachymetopon-blochii": fish = Hottentot(); return true;
                case "epinephelus-coioides": fish = OrangeSpottedGrouper(); return true;
                case "siganus-guttatus": fish = GoldenRabbitfish(); return true;
                case "scardinius-erythrophthalmus": fish = Rudd(); return true;
                case "phoxinus-phoxinus": fish = Minnow(); return true;
                case "clupea-harengus": fish = Clupeid(0); return true;
                case "sardinops-sagax": fish = Clupeid(1); return true;
                case "stolephorus-commersonnii": fish = Clupeid(2); return true;
                case "parapristipoma-trilineatum": fish = ThreeLineGrunt(); return true;
                case "nemipterus-virgatus": fish = ThreadfinBream(); return true;
                case "lutjanus-gibbus": fish = HumpbackSnapper(); return true;
                case "acanthopagrus-latus": fish = YellowfinSeabream(); return true;
                case "larimichthys-crocea": fish = Croaker(true); return true;
                case "argyrosomus-coronus": fish = BenguelaKob(); return true;
                case "mugil-cephalus": fish = Mullet(); return true;
                case "merluccius-capensis": fish = Hake(); return true;
                case "pomatomus-saltatrix": fish = Bluefish(); return true;
                case "seriola-lalandi": fish = Yellowtail(); return true;
                case "trachurus-capensis": fish = HorseMackerel(); return true;
                case "lithognathus-aureti": fish = Steenbras(); return true;
                case "thyrsites-atun": fish = Snoek(); return true;
                case "hoplias-aimara": fish = Aimara(); return true;
                case "lutjanus-argentimaculatus": fish = MangroveSnapper(); return true;
                case "sillago-ciliata": fish = SandWhiting(); return true;
                case "elagatis-bipinnulata": fish = RainbowRunner(); return true;
                case "sphyraena-qenie": fish = BlackfinBarracuda(); return true;
                default: fish = null; return false;
            }
        }

        private static void Line(Color[,] p, Vector2 a, Vector2 b, Color color)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 1.5f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 q = Vector2.Lerp(a, b, i / (float)Mathf.Max(1, steps));
                PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), color);
            }
        }

        /// <summary>Coryphène : front très bombé presque vertical, tête verte, dos bleu, flancs jaune vif tachés de bleu, longue dorsale sombre de la tête à la queue, queue jaune très fourchue.</summary>
        private static DetailedFish Dorado()
        {
            var yellow = C(0.92f, 0.86f, 0.18f);
            var yellowRay = C(0.74f, 0.68f, 0.10f);
            var fish = new DetailedFish
            {
                Width = 116, Height = 50, CenterY = 23f,
                Upper = V((16, 1.8f), (24, 3f), (40, 6.5f), (60, 9.5f), (80, 12f), (92, 13.5f), (98, 13.5f), (102, 12.5f), (105, 10f), (107, 6.5f), (108, 3f), (108, 0f)),
                Lower = V((16, 1.8f), (24, 3f), (40, 6f), (60, 8f), (80, 9f), (92, 9.5f), (100, 8.5f), (104, 7f), (107, 5f), (108, 3.5f)),
                Back = C(0.12f, 0.34f, 0.72f), Flank = C(0.88f, 0.86f, 0.18f), Belly = C(0.95f, 0.92f, 0.42f),
                FlankStart = 0.52f, BellyStart = 0.80f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 16, Span = 18f, Base = yellow, Ray = yellowRay, Edge = C(0.98f, 0.94f, 0.40f) },
                EyeX = 101, EyeYOffset = 1f, EyeRadius = 2, Iris = C(0.95f, 0.88f, 0.30f),
                GillX = 94, GillTint = C(0.60f, 0.62f, 0.14f), MouthXStart = 102, MouthXEnd = 108, MouthYOffset = -3f, MouthSlope = 0.05f,
                Seed = 709,
            };
            var dark = C(0.10f, 0.22f, 0.30f);
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 99, HeightRear = 3f, HeightFront = 8f, Base = dark, Ray = C(0.05f, 0.13f, 0.20f), Edge = C(0.16f, 0.34f, 0.44f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 58, HeightRear = 2.5f, HeightFront = 4f, Base = yellow, Ray = yellowRay, Edge = C(0.98f, 0.94f, 0.40f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 82, XFront = 89, HeightRear = 1.5f, HeightFront = 7f, Shape = FinShape.Falcate, Base = yellow, Ray = yellowRay, Edge = C(0.98f, 0.94f, 0.40f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 90, BaseYOffset = -1f, Length = 12, Width = 2f, Slope = 0.15f, Base = C(0.40f, 0.62f, 0.30f), Ray = C(0.26f, 0.46f, 0.22f), Edge = C(0.62f, 0.78f, 0.36f) });
            // Large bande bleue sur le haut du corps, qui passe vite au jaune vers le milieu.
            fish.BodyPatterns.Add((x, y, t, c) => Color.Lerp(c, C(0.12f, 0.36f, 0.74f), Mathf.Clamp01((0.46f - t) / 0.14f) * 0.9f));
            // Tête verte : le haut de l'avant du corps vire du bleu et du jaune au vert.
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float k = Mathf.Clamp01((x - 86f) / 12f) * Mathf.Clamp01(1f - t / 0.75f);
                return Color.Lerp(c, C(0.30f, 0.62f, 0.24f), k * 0.85f);
            });
            fish.Details.Add(Spots(80, 22, 96, 0.08f, 0.68f, C(0.08f, 0.28f, 0.52f), null, 709, 0.25f));
            return fish;
        }

        /// <summary>Poisson rouge (forme commune) : corps fuselé orange vif aux écailles brillantes, joue et gorge argentées, grand œil cerclé d'argent, haute dorsale et queue très fourchue aux bords fumés.</summary>
        private static DetailedFish Goldfish()
        {
            var fin = C(0.88f, 0.38f, 0.10f);
            var finRay = C(0.66f, 0.24f, 0.05f);
            var smoke = C(0.36f, 0.32f, 0.32f);
            var fish = new DetailedFish
            {
                Width = 98, Height = 50, CenterY = 22f,
                Upper = V((16, 2.5f), (24, 4.5f), (36, 9.5f), (50, 13f), (62, 13f), (74, 11f), (84, 8f), (90, 5.5f), (94, 3f), (96, 0.5f)),
                Lower = V((16, 2.5f), (24, 4.5f), (36, 8.5f), (50, 11.5f), (62, 12f), (74, 10.5f), (84, 8f), (90, 5.5f), (94, 3f), (96, 1f)),
                Back = C(0.80f, 0.24f, 0.03f), Flank = C(0.92f, 0.38f, 0.06f), Belly = C(0.94f, 0.70f, 0.50f),
                FlankStart = 0.35f, BellyStart = 0.72f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 18, Span = 18f, Base = fin, Ray = finRay, Edge = smoke },
                EyeX = 89, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.86f, 0.86f, 0.82f),
                GillX = 80, MouthXStart = 94, MouthXEnd = 96, MouthYOffset = -1f, OutlineColor = C(0.30f, 0.16f, 0.10f), Seed = 712,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 38, XFront = 62, HeightRear = 3f, HeightFront = 13f, Shape = FinShape.Falcate, Base = fin, Ray = finRay, Edge = smoke });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 29, XFront = 37, HeightRear = 2f, HeightFront = 8f, Shape = FinShape.Falcate, Base = fin, Ray = finRay, Edge = smoke });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 58, XFront = 65, HeightRear = 1f, HeightFront = 8f, Shape = FinShape.Falcate, Base = fin, Ray = finRay, Edge = smoke });
            fish.PectoralFins.Add(new Pectoral { BaseX = 78, BaseYOffset = -4f, Length = 8, Width = 2.5f, Slope = 0.45f, Base = fin, Ray = finRay, Edge = C(0.98f, 0.70f, 0.40f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Joue et gorge argentées sous l'œil.
                float k = Mathf.Clamp01((x - 78f) / 8f) * Mathf.Clamp01((t - 0.5f) / 0.2f);
                return Color.Lerp(c, C(0.86f, 0.82f, 0.76f), k * 0.6f);
            });
            return fish;
        }

        /// <summary>Barramundi : grand perciforme argenté au dos olive bossu, front concave vers un museau pointu, grande gueule à mâchoire du bas saillante, œil rouge, dorsale épineuse puis molle, queue ronde sombre.</summary>
        private static DetailedFish Barramundi()
        {
            var dark = C(0.34f, 0.36f, 0.32f);
            var darkRay = C(0.22f, 0.24f, 0.20f);
            var yellow = C(0.82f, 0.76f, 0.52f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 50, CenterY = 23f,
                Upper = V((16, 4.5f), (22, 5.5f), (34, 9f), (50, 12.5f), (66, 14f), (78, 13.5f), (88, 11f), (92, 8f), (96, 6f), (100, 4.5f), (104, 2.8f), (107, 1f)),
                Lower = V((16, 4.5f), (22, 5.5f), (34, 9f), (50, 11.5f), (66, 12f), (78, 11f), (88, 9f), (96, 6.5f), (102, 4.5f), (106, 3f), (108, 2f)),
                Back = C(0.42f, 0.44f, 0.36f), Flank = C(0.74f, 0.76f, 0.70f), Belly = C(0.90f, 0.90f, 0.86f),
                FlankStart = 0.35f,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 16, Span = 14f, Base = dark, Ray = darkRay, Edge = C(0.20f, 0.20f, 0.18f) },
                EyeX = 101, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.90f, 0.30f, 0.25f),
                GillX = 92, GillStrength = 0.5f, MouthXStart = 96, MouthXEnd = 108, MouthYOffset = -1.5f, MouthSlope = -0.1f,
                Seed = 714,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 56, XFront = 74, HeightRear = 4f, HeightFront = 9f, Base = dark, Ray = darkRay, Edge = C(0.50f, 0.52f, 0.46f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 52, HeightRear = 4f, HeightFront = 9f, Shape = FinShape.Rounded, Base = C(0.56f, 0.58f, 0.48f), Ray = C(0.40f, 0.42f, 0.34f), Edge = C(0.66f, 0.68f, 0.58f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 42, HeightRear = 3f, HeightFront = 8f, Shape = FinShape.Rounded, Base = C(0.56f, 0.58f, 0.48f), Ray = C(0.40f, 0.42f, 0.34f), Edge = C(0.66f, 0.68f, 0.58f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 72, XFront = 78, HeightRear = 1f, HeightFront = 7f, Shape = FinShape.Falcate, Base = yellow, Ray = C(0.66f, 0.60f, 0.40f), Edge = C(0.92f, 0.88f, 0.66f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 88, BaseYOffset = -3f, Length = 10, Width = 2.5f, Slope = 0.15f, Base = yellow, Ray = C(0.66f, 0.60f, 0.40f), Edge = C(0.92f, 0.88f, 0.66f) });
            fish.Details.Add((f, p) =>
            {
                // Ligne latérale en pointillé, dans le tiers haut du corps.
                for (int x = 20; x <= 90; x += 2)
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x) * 0.5f);
                    if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.20f, 0.22f, 0.20f), 0.6f);
                }
            });
            return fish;
        }

        /// <summary>Saumonée léopard : mérou trapu à grosse tête et lèvres épaisses, flancs crème lavés d'orange, tête et nageoires orange, criblé de petites taches sombres (en tirets sur le corps, en traits sur la tête), pectorale sombre, queue carrée.</summary>
        private static DetailedFish LeopardGrouper()
        {
            var orange = C(0.92f, 0.50f, 0.26f);
            var orangeRay = C(0.72f, 0.34f, 0.18f);
            var orangeEdge = C(0.98f, 0.72f, 0.52f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 48, CenterY = 22f,
                Upper = V((16, 5f), (22, 6.5f), (34, 10f), (50, 12.5f), (66, 13.5f), (80, 13f), (90, 11f), (98, 8.5f), (104, 6f), (108, 3.5f), (110, 1.5f)),
                Lower = V((16, 5f), (22, 6.5f), (34, 9.5f), (50, 11f), (66, 11.5f), (80, 11f), (90, 10f), (98, 8f), (104, 6f), (108, 4f), (111, 2.5f)),
                Back = C(0.90f, 0.56f, 0.34f), Flank = C(0.95f, 0.86f, 0.76f), Belly = C(0.97f, 0.93f, 0.86f),
                FlankStart = 0.3f, BellyStart = 0.72f,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 16, Span = 13f, Base = C(0.90f, 0.62f, 0.46f), Ray = orangeRay, Edge = orangeEdge },
                EyeX = 102, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.95f, 0.66f, 0.22f),
                GillX = 88, GillStrength = 0.45f, MouthXStart = 98, MouthXEnd = 111, MouthYOffset = -1.5f, MouthSlope = -0.05f,
                Seed = 716,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 66, XFront = 88, HeightRear = 4f, HeightFront = 5f, Base = orange, Ray = orangeRay, Edge = orangeEdge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 64, HeightRear = 5f, HeightFront = 8f, Shape = FinShape.Rounded, Base = orange, Ray = orangeRay, Edge = orangeEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 32, XFront = 44, HeightRear = 3f, HeightFront = 8f, Shape = FinShape.Rounded, Base = orange, Ray = orangeRay, Edge = orangeEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 80, XFront = 86, HeightRear = 1f, HeightFront = 7f, Shape = FinShape.Falcate, Base = orange, Ray = orangeRay, Edge = orangeEdge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = -1f, Length = 11, Width = 3f, Slope = 0.1f, Base = C(0.26f, 0.20f, 0.20f), Ray = C(0.12f, 0.10f, 0.10f), Edge = C(0.56f, 0.36f, 0.28f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Tête toute orange, dos lavé d'orange qui s'efface vers le ventre crème.
                float head = Mathf.Clamp01((x - 84f) / 8f);
                float back = Mathf.Clamp01((0.38f - t) / 0.3f) * 0.6f;
                return Color.Lerp(c, C(0.92f, 0.46f, 0.22f), Mathf.Max(head * 0.85f, back));
            });
            fish.Overlays.Add((f, p) =>
            {
                // Petites taches sombres partout, bien espacées : tirets verticaux sur le corps, traits sur la tête, points sur les nageoires.
                var random = new System.Random(7161);
                var placed = new System.Collections.Generic.List<Vector2>();
                Color spot = C(0.24f, 0.12f, 0.12f);
                for (int i = 0; i < 1600; i++)
                {
                    int x = random.Next(4, 110), y = random.Next(1, f.Height - 2);
                    if (!PixelArt.IsFilled(p, x, y) || !PixelArt.IsFilled(p, x, y + 1) || !PixelArt.IsFilled(p, x - 1, y) || !PixelArt.IsFilled(p, x + 1, y)) continue;
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) < 4f) continue;
                    if (x > 96 && Mathf.Abs(y - (f.CenterY + f.MouthYOffset)) < 2f) continue;
                    bool crowded = false;
                    foreach (Vector2 q in placed) if ((q - new Vector2(x, y)).sqrMagnitude < 9f) { crowded = true; break; }
                    if (crowded) continue;
                    placed.Add(new Vector2(x, y));
                    p[x, y] = spot;
                    if (!f.InBody(x, y)) continue;
                    if (x > 88) PixelArt.Set(p, x + 1, y, spot);           // traits sur la tête
                    else if (random.NextDouble() < 0.6) PixelArt.Set(p, x, y + 1, spot);   // tirets verticaux sur le corps
                }

                // Lèvres épaisses orangées.
                for (int x = 99; x <= 111; x++) PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - 3f - (x - 99) * -0.05f), C(0.94f, 0.56f, 0.36f));
            });
            return fish;
        }

        /// <summary>Poisson-reine : long corps argenté aplati au dos gris bleuté, rangée de grosses taches sombres au-dessus de la ligne latérale, petite tête pointue à grande gueule, épines dorsales séparées, dorsale et anale en faucille prolongées en longues nageoires basses dentelées, queue très fourchue.</summary>
        private static DetailedFish Queenfish()
        {
            var fin = C(0.70f, 0.72f, 0.76f);
            var finRay = C(0.52f, 0.54f, 0.58f);
            var finEdge = C(0.86f, 0.88f, 0.90f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 56, CenterY = 26f,
                Upper = V((14, 1.8f), (20, 2.5f), (30, 5f), (46, 8.5f), (60, 10f), (72, 10f), (84, 9f), (92, 7.5f), (98, 5.5f), (103, 3.5f), (106, 1.5f), (107, 0f)),
                Lower = V((14, 1.8f), (20, 2.5f), (30, 5f), (46, 8f), (60, 9.5f), (72, 9.5f), (84, 8.5f), (92, 7f), (98, 5.5f), (102, 4f), (105, 2.5f), (107, 1.5f)),
                Back = C(0.50f, 0.56f, 0.64f), Flank = C(0.82f, 0.85f, 0.88f), Belly = C(0.94f, 0.95f, 0.96f),
                FlankStart = 0.22f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 19f, Base = C(0.62f, 0.64f, 0.68f), Ray = C(0.46f, 0.48f, 0.52f), Edge = C(0.42f, 0.38f, 0.42f) },
                EyeX = 101, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.30f, 0.26f, 0.22f),
                GillX = 92, GillStrength = 0.4f, MouthXStart = 95, MouthXEnd = 107, MouthYOffset = -1f, MouthSlope = -0.1f,
                Seed = 718,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 50, XFront = 60, HeightRear = 2.5f, HeightFront = 14f, Base = fin, Ray = finRay, Edge = finEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 17, XFront = 48, HeightRear = 2f, HeightFront = 2.5f, Base = fin, Ray = finRay, Edge = finEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 51, XFront = 60, HeightRear = 2.5f, HeightFront = 11f, Base = fin, Ray = finRay, Edge = finEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 17, XFront = 50, HeightRear = 2f, HeightFront = 2.5f, Base = fin, Ray = finRay, Edge = finEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 88, XFront = 92, HeightRear = 1f, HeightFront = 4f, Base = fin, Ray = finRay, Edge = finEdge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 90, BaseYOffset = -1f, Length = 8, Width = 2f, Slope = 0.1f, Base = fin, Ray = finRay, Edge = finEdge });
            fish.Details.Add((f, p) =>
            {
                // Ligne latérale fine et légèrement ondulée à l'avant.
                for (int x = 24; x <= 92; x++)
                {
                    float wave = x > 70 ? Mathf.Sin((x - 70) / 7f) * 0.8f : 0f;
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x) * 0.25f + wave);
                    if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.30f, 0.34f, 0.40f), 0.55f);
                }

                // La rangée de grosses taches sombres au-dessus de la ligne latérale.
                int k = 0;
                foreach (int x in new[] { 48, 56, 63, 70, 77 })
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x) * 0.5f) - (k++ % 2);
                    for (int dx = 0; dx <= 1; dx++)
                    {
                        for (int dy = 0; dy <= 1; dy++)
                        {
                            if (f.InBody(x + dx, y + dy)) p[x + dx, y + dy] = C(0.24f, 0.26f, 0.32f);
                        }
                    }
                }

                // Tache sombre à la base de la pectorale.
                PixelArt.Set(p, 90, Mathf.RoundToInt(f.CenterY - 1f), C(0.20f, 0.20f, 0.24f));
                PixelArt.Set(p, 89, Mathf.RoundToInt(f.CenterY - 1f), C(0.20f, 0.20f, 0.24f));
            });
            fish.Overlays.Add((f, p) =>
            {
                // Épines dorsales séparées, courtes et couchées vers l'arrière, devant la grande dorsale.
                for (int x = 64; x <= 84; x += 3)
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1;
                    for (int k = 0; k < 3; k++) PixelArt.Set(p, x - k, y + k, C(0.32f, 0.36f, 0.42f));
                }

                // Bord dentelé des longues nageoires basses (dorsale et anale).
                for (int x = 19; x <= 46; x += 3)
                {
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 3, finRay);
                    PixelArt.Set(p, x - 1, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 3, finEdge);
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 3, finRay);
                    PixelArt.Set(p, x - 1, Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 3, finEdge);
                }
            });
            return fish;
        }

        /// <summary>Poisson-clown : ovale orange vif, trois bandes blanches bordées de noir (derrière l'œil, au milieu bombée vers l'avant, sur le pédoncule), nageoires orange liserées de noir.</summary>
        private static DetailedFish Clownfish()
        {
            var orange = C(0.96f, 0.46f, 0.08f);
            var black = C(0.08f, 0.07f, 0.07f);
            var fish = new DetailedFish
            {
                Width = 72, Height = 40, CenterY = 19.5f,
                Upper = V((14, 3f), (20, 6f), (28, 10f), (38, 12f), (48, 11.5f), (56, 9.5f), (62, 7f), (66, 4f), (68, 1.5f)),
                Lower = V((14, 3f), (20, 5.5f), (28, 8.5f), (38, 10f), (48, 10f), (56, 8.5f), (62, 6f), (66, 3.5f), (68, 1.5f)),
                Back = C(0.92f, 0.40f, 0.06f), Flank = orange, Belly = C(0.98f, 0.56f, 0.16f),
                Caudal = new Tail { Shape = TailShape.Round, XTip = 3, XBase = 14, Span = 9f, Base = orange, Ray = C(0.80f, 0.34f, 0.04f), Edge = black },
                EyeX = 61, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.96f, 0.50f, 0.10f),
                MouthXStart = 66, MouthXEnd = 68, MouthYOffset = -1f, Seed = 720,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 40, XFront = 52, HeightRear = 3f, HeightFront = 3.5f, Base = orange, Ray = C(0.80f, 0.34f, 0.04f), Edge = black, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 40, HeightRear = 4f, HeightFront = 6f, Shape = FinShape.Rounded, Base = orange, Ray = C(0.80f, 0.34f, 0.04f), Edge = black });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 34, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = orange, Ray = C(0.80f, 0.34f, 0.04f), Edge = black });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 48, XFront = 52, HeightRear = 1f, HeightFront = 5f, Shape = FinShape.Rounded, Base = orange, Ray = C(0.80f, 0.34f, 0.04f), Edge = black });
            fish.PectoralFins.Add(new Pectoral { BaseX = 52, BaseYOffset = -1f, Length = 7, Width = 3f, Slope = 0.2f, Base = orange, Ray = C(0.80f, 0.34f, 0.04f), Edge = C(0.98f, 0.60f, 0.20f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Les trois bandes blanches, bordées d'un fin trait noir ; celle du milieu bombe vers l'avant.
                float dy = (y - 19.5f) / 11f;
                float[] centers = { 56.5f, 38f + 3f * (1f - dy * dy), 16.5f };
                float[] halves = { 2f, 2.5f, 1.5f };
                for (int i = 0; i < 3; i++)
                {
                    float d = Mathf.Abs(x - centers[i]);
                    if (d <= halves[i]) return C(0.98f, 0.98f, 0.96f);
                    if (d <= halves[i] + 1f) return black;
                }

                return c;
            });
            return fish;
        }

        /// <summary>Chirurgien bleu : ovale bleu roi, grande « palette » noire en forme de 6 qui part de l'œil vers la queue, queue jaune vif bordée de noir, dorsale et anale bleues liserées de noir.</summary>
        private static DetailedFish BlueTang()
        {
            var blue = C(0.12f, 0.32f, 0.86f);
            var black = C(0.06f, 0.06f, 0.12f);
            var yellow = C(0.98f, 0.84f, 0.10f);
            var fish = new DetailedFish
            {
                Width = 80, Height = 46, CenterY = 22.5f,
                Upper = V((14, 3f), (20, 6f), (30, 13f), (42, 15.5f), (54, 15f), (64, 12f), (70, 8.5f), (74, 4.5f), (76, 1.5f)),
                Lower = V((14, 3f), (20, 5.5f), (30, 11f), (42, 13.5f), (54, 13f), (64, 10f), (70, 7f), (74, 4f), (76, 1.5f)),
                Back = blue, Flank = C(0.18f, 0.40f, 0.92f), Belly = C(0.26f, 0.50f, 0.94f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 14, Span = 11f, Base = yellow, Ray = C(0.84f, 0.66f, 0.04f), Edge = black },
                EyeX = 68, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.10f, 0.12f, 0.24f),
                GillX = 0, MouthXStart = 74, MouthXEnd = 76, MouthYOffset = -1.5f, Seed = 721,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 18, XFront = 64, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = blue, Ray = C(0.08f, 0.22f, 0.66f), Edge = black });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 50, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = blue, Ray = C(0.08f, 0.22f, 0.66f), Edge = black });
            fish.PectoralFins.Add(new Pectoral { BaseX = 60, BaseYOffset = -2f, Length = 8, Width = 3f, Slope = 0.2f, Base = yellow, Ray = C(0.84f, 0.66f, 0.04f), Edge = C(1f, 0.92f, 0.40f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // La palette noire : bande haute de l'œil à la queue, bande basse rejoignant l'avant, fermées en boucle.
                bool top = t >= 0.10f && t <= 0.30f && x >= 18 && x <= 68;
                bool low = t >= 0.42f && t <= 0.55f && x >= 26 && x <= 56;
                bool front = x >= 52 && x <= 57 && t >= 0.10f && t <= 0.55f;
                bool tail = x >= 16 && x <= 23 && t >= 0.10f && t <= 0.62f;
                if (top || low || front || tail) return black;
                if (t > 0.30f && t < 0.42f && x > 23 && x < 52) return C(0.26f, 0.52f, 0.98f);   // le bleu clair dans la boucle
                return c;
            });
            return fish;
        }

        /// <summary>Idole des Maures : corps en disque très haut, museau en tube avec une selle orange, larges bandes noires et blanches verticales, arrière jaune, dorsale en faucille prolongée par un long filament blanc, queue noire.</summary>
        private static DetailedFish MoorishIdol()
        {
            var white = C(0.97f, 0.96f, 0.92f);
            var black = C(0.07f, 0.07f, 0.08f);
            var fish = new DetailedFish
            {
                Width = 74, Height = 78, CenterY = 34f,
                Upper = V((14, 2f), (18, 4f), (26, 12f), (34, 19f), (42, 22f), (50, 21f), (56, 17f), (60, 12f), (63, 7f), (66, 4f), (71, 2f)),
                Lower = V((14, 2f), (18, 4f), (26, 12f), (34, 19f), (42, 22f), (50, 20f), (56, 15f), (60, 9f), (63, 5f), (66, 3f), (71, 1.5f)),
                Back = white, Flank = white, Belly = white, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 3, XBase = 14, Span = 8f, Base = black, Ray = C(0.16f, 0.16f, 0.18f), Edge = white },
                EyeX = 57, EyeYOffset = 6f, EyeRadius = 2, Iris = C(0.80f, 0.72f, 0.30f),
                GillX = 0, MouthXStart = 69, MouthXEnd = 71, MouthYOffset = 0f, Seed = 722,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 46, HeightRear = 3f, HeightFront = 13f, Shape = FinShape.Falcate, Base = black, Ray = C(0.20f, 0.20f, 0.22f), Edge = white });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 46, HeightRear = 3f, HeightFront = 12f, Shape = FinShape.Falcate, Base = black, Ray = C(0.20f, 0.20f, 0.22f), Edge = white });
            fish.PectoralFins.Add(new Pectoral { BaseX = 50, BaseYOffset = -2f, Length = 6, Width = 2.5f, Slope = 0.2f, Base = C(0.90f, 0.86f, 0.70f), Ray = C(0.70f, 0.66f, 0.50f), Edge = white });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Bande noire à travers l'œil, large bande noire au milieu, pédoncule noir ; arrière et haut de la tête jaunes.
                if (x >= 52 && x <= 59) return black;
                if (x >= 29 && x <= 40) return black;
                if (x <= 18) return black;
                if (x > 18 && x < 29) return C(0.98f, 0.84f, 0.18f);
                if (x > 40 && x < 52 && t < 0.35f) return Color.Lerp(white, C(0.98f, 0.86f, 0.30f), 0.7f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Selle orange sur le museau.
                for (int x = 62; x <= 66; x++) PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) - 1, C(0.96f, 0.56f, 0.16f));

                // Le long filament blanc de la dorsale, qui monte puis retombe vers l'arrière.
                var a = new Vector2(44f, f.CenterY + f.UpperAt(44f) + 12f);
                for (int k = 0; k <= 40; k++)
                {
                    float s = k / 40f;
                    var q = new Vector2(Mathf.Lerp(a.x, 8f, s), a.y + Mathf.Sin(s * Mathf.PI * 0.8f) * 9f - s * 6f);
                    PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), white);
                }
            });
            return fish;
        }

        /// <summary>Poisson-ange empereur : ovale bleu violet strié de fines lignes jaunes, masque bleu nuit à travers l'œil sur un visage pâle, bande sombre derrière la tête, queue jaune.</summary>
        private static DetailedFish EmperorAngelfish()
        {
            var blue = C(0.16f, 0.24f, 0.62f);
            var yellow = C(0.98f, 0.78f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 84, Height = 50, CenterY = 24.5f,
                Upper = V((14, 3f), (20, 6f), (30, 13f), (42, 16f), (54, 15.5f), (64, 12.5f), (70, 9f), (74, 5.5f), (77, 2f)),
                Lower = V((14, 3f), (20, 5.5f), (30, 11.5f), (42, 14f), (54, 13.5f), (64, 11f), (70, 7.5f), (74, 4.5f), (77, 2f)),
                Back = blue, Flank = blue, Belly = C(0.20f, 0.30f, 0.66f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 14, Span = 11f, Base = yellow, Ray = C(0.86f, 0.62f, 0.06f), Edge = C(1f, 0.90f, 0.40f) },
                EyeX = 69, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.10f, 0.12f, 0.26f),
                GillX = 0, MouthXStart = 75, MouthXEnd = 77, MouthYOffset = -1.5f, Seed = 723,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 58, HeightRear = 6f, HeightFront = 3f, Shape = FinShape.Rounded, Base = blue, Ray = yellow, Edge = C(0.50f, 0.74f, 1f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 46, HeightRear = 6f, HeightFront = 3f, Shape = FinShape.Rounded, Base = C(0.12f, 0.16f, 0.46f), Ray = C(0.30f, 0.50f, 0.90f), Edge = C(0.50f, 0.74f, 1f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 60, BaseYOffset = -2f, Length = 7, Width = 2.5f, Slope = 0.2f, Base = C(0.10f, 0.12f, 0.30f), Ray = C(0.06f, 0.08f, 0.20f), Edge = C(0.40f, 0.60f, 0.96f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float cy = 24.5f;
                if (x >= 56f && x <= 59f) return C(0.06f, 0.06f, 0.14f);                 // bande sombre derrière la tête
                if (x > 59f && x <= 60f) return C(0.40f, 0.70f, 1f);                     // liseré bleu clair
                if (x > 60f)
                {
                    float m = Mathf.Abs(x - (69f + (y - cy) * 0.35f));
                    if (m < 2.6f && y > cy - 5f) return C(0.06f, 0.08f, 0.24f);           // masque à travers l'œil
                    if (m < 3.4f && y > cy - 5f) return C(0.40f, 0.70f, 1f);
                    return C(0.80f, 0.88f, 0.95f);                                       // visage pâle
                }

                // Fines lignes jaunes horizontales, un peu courbées.
                return Mathf.Repeat(y + (x - 40f) * (x - 40f) * 0.004f, 3.2f) < 1.2f ? yellow : c;
            });
            return fish;
        }

        /// <summary>Taches rondes bien espacées sur le corps (graine, nombre d'essais, écart minimal au carré, couleur, centre clair optionnel).</summary>
        private static System.Action<DetailedFish, Color[,]> RoundSpots(int seed, int tries, float spacing2, Color color, Color? center = null, float tMax = 1f)
        {
            return (f, p) =>
            {
                var random = new System.Random(seed);
                var placed = new System.Collections.Generic.List<Vector2>();
                for (int i = 0; i < tries; i++)
                {
                    int x = random.Next(0, f.Width), y = random.Next(0, f.Height);
                    if (!f.InBody(x, y) || !f.InBody(x + 1, y + 1) || !f.InBody(x - 1, y - 1)) continue;
                    float top = f.CenterY + f.UpperAt(x), bottom = f.CenterY - f.LowerAt(x);
                    if ((top - y) / Mathf.Max(1f, top - bottom) > tMax) continue;
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) < f.EyeRadius + 2.5f) continue;
                    bool crowded = false;
                    foreach (Vector2 q in placed) if ((q - new Vector2(x, y)).sqrMagnitude < spacing2) { crowded = true; break; }
                    if (crowded) continue;
                    placed.Add(new Vector2(x, y));
                    p[x, y] = color;
                    if (center.HasValue)
                    {
                        // Tache de 2 sur 2, un pixel plus clair au centre.
                        PixelArt.Set(p, x + 1, y, color);
                        PixelArt.Set(p, x, y + 1, color);
                        PixelArt.Set(p, x + 1, y + 1, center.Value);
                    }
                }
            };
        }

        /// <summary>Poisson-coffre jaune : petite boîte jaune vif au dos et au ventre plats, plaques à peine marquées, semée de points noirs, gros œil, bouche en bec, petites nageoires et queue ronde.</summary>
        private static DetailedFish Boxfish()
        {
            var yellow = C(0.98f, 0.84f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 70, Height = 36, CenterY = 17.5f,
                Upper = V((12, 2f), (16, 4f), (20, 9f), (26, 11f), (50, 11.5f), (56, 10.5f), (60, 8f), (63, 5f), (65, 2f)),
                Lower = V((12, 2f), (16, 4f), (20, 9f), (26, 11f), (50, 11f), (56, 10f), (60, 7.5f), (63, 4.5f), (65, 1.5f)),
                Back = C(0.94f, 0.76f, 0.10f), Flank = yellow, Belly = C(0.99f, 0.92f, 0.50f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 12, Span = 7f, Base = yellow, Ray = C(0.80f, 0.64f, 0.06f), Edge = C(1f, 0.92f, 0.46f) },
                EyeX = 56, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.30f, 0.26f, 0.10f),
                GillX = 0, MouthXStart = 63, MouthXEnd = 65, MouthYOffset = -2f, Seed = 724,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 21, XFront = 27, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = yellow, Ray = C(0.80f, 0.64f, 0.06f), Edge = C(1f, 0.92f, 0.46f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 21, XFront = 27, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = yellow, Ray = C(0.80f, 0.64f, 0.06f), Edge = C(1f, 0.92f, 0.46f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 52, BaseYOffset = 0f, Length = 5, Width = 2.5f, Slope = 0f, Base = yellow, Ray = C(0.80f, 0.64f, 0.06f), Edge = C(1f, 0.92f, 0.46f) });
            // Plaques de la carapace : fin réseau hexagonal plus foncé.
            fish.BodyPatterns.Add((x, y, t, c) => (Mathf.Repeat(x + (Mathf.FloorToInt(y / 4f) % 2) * 2.5f, 5f) < 0.8f || Mathf.Repeat(y, 4f) < 0.7f) && x < 60 ? Color.Lerp(c, C(0.80f, 0.60f, 0.06f), 0.45f) : c);
            fish.Details.Add(RoundSpots(7241, 700, 14f, C(0.08f, 0.06f, 0.04f)));
            return fish;
        }

        /// <summary>Baliste titan : grand losange olive aux écailles sombres bordées de clair, tête jaune pâle à longue joue, « moustache » sombre au-dessus de la bouche, œil haut et reculé, épine dorsale, dorsale et anale molles hautes à l'avant.</summary>
        private static DetailedFish TitanTrigger()
        {
            var fin = C(0.30f, 0.34f, 0.28f);
            var fish = new DetailedFish
            {
                Width = 88, Height = 58, CenterY = 28f,
                Upper = V((14, 3f), (20, 6f), (30, 12f), (42, 17f), (52, 19f), (60, 18f), (66, 14f), (72, 9f), (77, 5f), (80, 2f)),
                Lower = V((14, 3f), (20, 6f), (30, 12f), (42, 16f), (52, 17f), (60, 15f), (66, 11f), (72, 7f), (77, 4f), (80, 2f)),
                Back = C(0.44f, 0.46f, 0.30f), Flank = C(0.62f, 0.62f, 0.40f), Belly = C(0.80f, 0.76f, 0.52f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 2, XBase = 14, Span = 12f, Base = fin, Ray = C(0.20f, 0.22f, 0.18f), Edge = C(0.14f, 0.14f, 0.12f) },
                EyeX = 63, EyeYOffset = 8f, EyeRadius = 2, Iris = C(0.80f, 0.70f, 0.30f),
                GillX = 0, MouthXStart = 78, MouthXEnd = 80, MouthYOffset = -1f, Seed = 725,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 54, XFront = 60, HeightRear = 3f, HeightFront = 7f, Base = fin, Ray = C(0.18f, 0.20f, 0.16f), Edge = C(0.14f, 0.14f, 0.12f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 46, HeightRear = 3f, HeightFront = 10f, Base = fin, Ray = C(0.20f, 0.22f, 0.18f), Edge = C(0.12f, 0.12f, 0.10f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 46, HeightRear = 3f, HeightFront = 9f, Base = fin, Ray = C(0.20f, 0.22f, 0.18f), Edge = C(0.12f, 0.12f, 0.10f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 60, BaseYOffset = 0f, Length = 6, Width = 2.5f, Slope = 0.1f, Base = C(0.84f, 0.76f, 0.44f), Ray = C(0.66f, 0.58f, 0.30f), Edge = C(0.94f, 0.88f, 0.60f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Tête jaune pâle et « moustache » sombre entre la bouche et l'œil.
                if (x > 62)
                {
                    if (y == 28 && x >= 68 && x <= 76) return C(0.16f, 0.16f, 0.14f);
                    return Color.Lerp(c, C(0.88f, 0.78f, 0.46f), 0.75f);
                }

                // Grandes écailles sombres en damier, bordées de clair.
                int row = Mathf.FloorToInt(y / 4f);
                float u = Mathf.Repeat(x + (row % 2) * 2.5f, 5f), v = Mathf.Repeat(y, 4f);
                return u < 1f || v < 0.8f ? Color.Lerp(c, C(0.86f, 0.80f, 0.48f), 0.5f) : Color.Lerp(c, C(0.16f, 0.20f, 0.16f), 0.55f);
            });
            return fish;
        }

        /// <summary>Napoléon : très grand labre vert bleuté à bosse sur le front, grosses lèvres, deux traits sombres derrière l'œil, fines marques ondulées sur chaque écaille, nageoires arrondies, queue ronde.</summary>
        private static DetailedFish Napoleon()
        {
            var fin = C(0.24f, 0.50f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 54, CenterY = 26f,
                Upper = V((16, 5f), (22, 7f), (34, 12f), (50, 15f), (66, 16f), (80, 16f), (88, 17f), (93, 18f), (97, 15f), (100, 10.5f), (103, 6f), (106, 2.5f), (107, 0f)),
                Lower = V((16, 5f), (22, 7f), (34, 11.5f), (50, 13.5f), (66, 13.5f), (80, 12.5f), (90, 10.5f), (98, 7.5f), (104, 4.5f), (107, 2f)),
                Back = C(0.20f, 0.46f, 0.46f), Flank = C(0.30f, 0.60f, 0.56f), Belly = C(0.50f, 0.70f, 0.62f),
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 16, Span = 14f, Base = fin, Ray = C(0.16f, 0.36f, 0.36f), Edge = C(0.56f, 0.78f, 0.62f) },
                EyeX = 96, EyeYOffset = 5f, EyeRadius = 2, Iris = C(0.92f, 0.62f, 0.20f),
                GillX = 88, MouthXStart = 100, MouthXEnd = 107, MouthYOffset = -1.5f, Seed = 726,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 84, HeightRear = 7f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.16f, 0.36f, 0.36f), Edge = C(0.56f, 0.78f, 0.62f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 52, HeightRear = 7f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.16f, 0.36f, 0.36f), Edge = C(0.56f, 0.78f, 0.62f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 78, XFront = 84, HeightRear = 1f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.16f, 0.36f, 0.36f), Edge = C(0.56f, 0.78f, 0.62f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = -1f, Length = 10, Width = 3f, Slope = 0.15f, Base = C(0.40f, 0.66f, 0.58f), Ray = C(0.24f, 0.48f, 0.44f), Edge = C(0.66f, 0.84f, 0.70f) });
            // Petite marque sombre ondulée sur chaque écaille.
            fish.BodyPatterns.Add((x, y, t, c) => x < 88 && Mathf.Repeat(x, 4f) < 1f && Mathf.Repeat(y + Mathf.Floor(x / 4f), 3f) < 1.4f ? Color.Lerp(c, C(0.10f, 0.26f, 0.28f), 0.5f) : c);
            fish.Details.Add((f, p) =>
            {
                // Deux traits sombres derrière l'œil.
                int ey = Mathf.RoundToInt(f.CenterY + f.EyeYOffset);
                for (int x = 84; x <= 93; x++)
                {
                    PixelArt.Set(p, x, ey + (x < 89 ? 1 : 0), C(0.10f, 0.22f, 0.24f));
                    PixelArt.Set(p, x, ey - 3 + (x < 89 ? 1 : 0), C(0.10f, 0.22f, 0.24f));
                }

                // Grosses lèvres.
                for (int x = 101; x <= 107; x++)
                {
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - 0.5f), C(0.60f, 0.74f, 0.50f));
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - 2.5f), C(0.60f, 0.74f, 0.50f));
                }
            });
            return fish;
        }

        /// <summary>Perroquet à bosse : énorme poisson gris vert sombre au front bombé presque vertical et pâle, bec de dents soudées blanc verdâtre, grandes écailles, queue carrée.</summary>
        private static DetailedFish Bumphead()
        {
            var fin = C(0.24f, 0.32f, 0.34f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 56, CenterY = 26f,
                Upper = V((16, 5f), (22, 7f), (34, 12f), (50, 15.5f), (66, 16.5f), (80, 16f), (90, 16f), (96, 18f), (101, 18f), (104, 15f), (106, 10f), (107, 4f), (107, 0f)),
                Lower = V((16, 5f), (22, 7f), (34, 11.5f), (50, 13.5f), (66, 13.5f), (80, 12.5f), (90, 11f), (98, 8f), (103, 5f), (106, 2f)),
                Back = C(0.24f, 0.32f, 0.34f), Flank = C(0.34f, 0.44f, 0.44f), Belly = C(0.46f, 0.54f, 0.50f),
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 16, Span = 14f, Base = fin, Ray = C(0.16f, 0.22f, 0.24f), Edge = C(0.40f, 0.50f, 0.50f) },
                EyeX = 97, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.80f, 0.74f, 0.40f),
                GillX = 88, MouthXStart = 107, MouthXEnd = 106, Seed = 727,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 86, HeightRear = 6f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.16f, 0.22f, 0.24f), Edge = C(0.40f, 0.50f, 0.50f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 50, HeightRear = 6f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.16f, 0.22f, 0.24f), Edge = C(0.40f, 0.50f, 0.50f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 78, XFront = 84, HeightRear = 1f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.16f, 0.22f, 0.24f), Edge = C(0.40f, 0.50f, 0.50f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = 0f, Length = 10, Width = 3f, Slope = 0.15f, Base = C(0.40f, 0.50f, 0.50f), Ray = C(0.24f, 0.34f, 0.34f), Edge = C(0.56f, 0.66f, 0.62f) });
            // La bosse du front, pâle vert rosé.
            fish.BodyPatterns.Add((x, y, t, c) => x > 96 && t < 0.65f ? Color.Lerp(c, C(0.70f, 0.80f, 0.64f), Mathf.Clamp01((x - 96f) / 6f) * 0.8f) : c);
            fish.Overlays.Add((f, p) =>
            {
                // Le bec : dents soudées blanc verdâtre, coupé d'un trait sombre.
                int y = Mathf.RoundToInt(f.CenterY);
                for (int x = 103; x <= 107; x++)
                {
                    for (int dy = -3; dy <= 1; dy++) PixelArt.Set(p, x, y + dy, C(0.86f, 0.92f, 0.80f));
                    PixelArt.Set(p, x, y - 1, C(0.20f, 0.24f, 0.22f));
                }
            });
            return fish;
        }

        /// <summary>Néon bleu : tout petit poisson fuselé, bande bleu électrique de l'œil à l'adipeuse, bande rouge vif sous l'arrière du corps, ventre argenté, nageoires transparentes.</summary>
        private static DetailedFish NeonTetra()
        {
            var fin = C(0.82f, 0.84f, 0.86f);
            var fish = new DetailedFish
            {
                Width = 58, Height = 28, CenterY = 13.5f,
                Upper = V((10, 2f), (14, 3f), (22, 5f), (32, 6f), (40, 5.5f), (46, 4.5f), (50, 3f), (53, 1.5f), (54, 0f)),
                Lower = V((10, 2f), (14, 3f), (22, 4.5f), (32, 5.5f), (40, 5f), (46, 4f), (50, 3f), (53, 1.5f), (54, 1f)),
                Back = C(0.46f, 0.42f, 0.30f), Flank = C(0.84f, 0.86f, 0.88f), Belly = C(0.96f, 0.96f, 0.96f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 10, Span = 7f, Base = fin, Ray = C(0.66f, 0.68f, 0.70f), Edge = C(0.94f, 0.94f, 0.96f) },
                EyeX = 48, EyeYOffset = 1f, EyeRadius = 2, Iris = C(0.30f, 0.60f, 0.90f),
                GillX = 0, MouthXStart = 52, MouthXEnd = 54, MouthYOffset = -0.5f, Seed = 728,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 31, HeightRear = 1f, HeightFront = 4f, Base = fin, Ray = C(0.66f, 0.68f, 0.70f), Edge = C(0.94f, 0.94f, 0.96f) });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 14, XFront = 16, HeightRear = 1f, HeightFront = 1.5f, Base = fin, Ray = fin, Edge = fin });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 16, XFront = 26, HeightRear = 1.5f, HeightFront = 3f, Base = fin, Ray = C(0.66f, 0.68f, 0.70f), Edge = C(0.94f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 42, BaseYOffset = -1.5f, Length = 4, Width = 1.5f, Slope = 0.2f, Base = fin, Ray = C(0.66f, 0.68f, 0.70f), Edge = C(0.94f, 0.94f, 0.96f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t >= 0.24f && t <= 0.44f && x >= 14 && x <= 50) return Mathf.Abs(t - 0.34f) < 0.05f ? C(0.50f, 0.90f, 1f) : C(0.10f, 0.62f, 0.98f);   // bande bleu électrique
                if (t >= 0.56f && x >= 11 && x <= 34) return C(0.92f, 0.12f, 0.14f);   // bande rouge
                return c;
            });
            return fish;
        }

        /// <summary>Thon jaune : torpille bleu nuit au ventre argenté strié, bande dorée le long du flanc, très hautes deuxième dorsale et anale jaunes en faucille, pinnules jaunes, longue pectorale, queue en croissant.</summary>
        private static DetailedFish YellowfinTuna()
        {
            var navy = C(0.10f, 0.16f, 0.34f);
            var yellow = C(0.98f, 0.82f, 0.12f);
            var fish = new DetailedFish
            {
                Width = 124, Height = 62, CenterY = 29f,
                Upper = V((16, 2f), (22, 3f), (34, 8f), (52, 13f), (70, 14.5f), (84, 13.5f), (96, 11f), (106, 7.5f), (112, 4.5f), (116, 2f), (117, 0f)),
                Lower = V((16, 2f), (22, 3f), (34, 8f), (52, 12.5f), (70, 14f), (84, 13f), (96, 10.5f), (106, 7f), (112, 4.5f), (116, 2.5f), (117, 1f)),
                Back = navy, Flank = C(0.62f, 0.68f, 0.76f), Belly = C(0.90f, 0.92f, 0.94f), FlankStart = 0.32f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 16, Span = 22f, Base = C(0.22f, 0.28f, 0.42f), Ray = navy, Edge = C(0.30f, 0.36f, 0.50f) },
                EyeX = 106, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.70f, 0.70f, 0.60f),
                GillX = 98, MouthXStart = 111, MouthXEnd = 117, MouthYOffset = -1f, Seed = 729,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 66, XFront = 80, HeightRear = 2f, HeightFront = 6f, Base = navy, Ray = C(0.06f, 0.10f, 0.22f), Edge = C(0.30f, 0.36f, 0.50f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 55, XFront = 63, HeightRear = 2f, HeightFront = 16f, Base = yellow, Ray = C(0.80f, 0.62f, 0.06f), Edge = C(1f, 0.90f, 0.40f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 55, XFront = 63, HeightRear = 2f, HeightFront = 14f, Base = yellow, Ray = C(0.80f, 0.62f, 0.06f), Edge = C(1f, 0.90f, 0.40f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 94, BaseYOffset = 1f, Length = 22, Width = 2f, Slope = 0.25f, Base = navy, Ray = C(0.06f, 0.10f, 0.22f), Edge = C(0.30f, 0.36f, 0.50f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t >= 0.30f && t <= 0.40f && x > 30 && x < 98) return Color.Lerp(c, C(0.94f, 0.78f, 0.20f), 0.7f);   // bande dorée
                if (t > 0.62f && Mathf.Repeat(x, 5f) < 1f && Mathf.Repeat(y, 2f) < 1f) return Color.Lerp(c, C(1f, 1f, 1f), 0.5f);   // stries pâles du ventre
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Pinnules jaunes au bord noir, en haut et en bas, de la queue aux grandes nageoires.
                for (int x = 22; x <= 50; x += 4)
                {
                    int top = Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1, bottom = Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1;
                    PixelArt.Set(p, x, top, yellow);
                    PixelArt.Set(p, x - 1, top + 1, C(0.20f, 0.18f, 0.10f));
                    PixelArt.Set(p, x, bottom, yellow);
                    PixelArt.Set(p, x - 1, bottom - 1, C(0.20f, 0.18f, 0.10f));
                }
            });
            return fish;
        }

        /// <summary>Poisson-archer : dos droit en pente vers une tête pointue à grande bouche relevée, gros œil, corps argenté barré de larges coins noirs, dorsale et anale reculées sombres.</summary>
        private static DetailedFish Archerfish()
        {
            var dark = C(0.16f, 0.16f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 86, Height = 46, CenterY = 22f,
                Upper = V((12, 3f), (18, 5f), (28, 10f), (38, 12.5f), (48, 12.5f), (58, 11f), (66, 9f), (72, 7f), (77, 5f), (80, 3f), (82, 1f)),
                Lower = V((12, 3f), (18, 5f), (28, 10.5f), (38, 13f), (48, 13f), (58, 11.5f), (66, 9f), (72, 6.5f), (77, 4f), (80, 2f), (82, 0.5f)),
                Back = C(0.62f, 0.66f, 0.56f), Flank = C(0.86f, 0.88f, 0.84f), Belly = C(0.97f, 0.97f, 0.95f),
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 12, Span = 10f, Base = C(0.70f, 0.72f, 0.66f), Ray = C(0.50f, 0.52f, 0.46f), Edge = C(0.40f, 0.42f, 0.38f) },
                EyeX = 74, EyeYOffset = 2.5f, EyeRadius = 3, Iris = C(0.92f, 0.80f, 0.36f),
                GillX = 66, MouthXStart = 76, MouthXEnd = 82, MouthYOffset = -1f, MouthSlope = -0.35f, Seed = 730,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 34, HeightRear = 5f, HeightFront = 7f, Base = dark, Ray = C(0.08f, 0.08f, 0.08f), Edge = C(0.40f, 0.40f, 0.36f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 38, HeightRear = 6f, HeightFront = 6f, Shape = FinShape.Rounded, Base = dark, Ray = C(0.08f, 0.08f, 0.08f), Edge = C(0.40f, 0.40f, 0.36f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 54, XFront = 58, HeightRear = 1f, HeightFront = 4f, Base = C(0.86f, 0.86f, 0.80f), Ray = C(0.66f, 0.66f, 0.60f), Edge = C(0.96f, 0.96f, 0.92f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 64, BaseYOffset = -2f, Length = 7, Width = 2.5f, Slope = 0.2f, Base = C(0.90f, 0.88f, 0.70f), Ray = C(0.70f, 0.68f, 0.50f), Edge = C(0.98f, 0.96f, 0.84f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Larges coins noirs qui descendent du dos et s'amincissent vers le ventre.
                foreach (float bx in new[] { 62f, 50f, 39f, 28f })
                {
                    float half = Mathf.Lerp(2.8f, 0f, t / 0.6f);
                    if (half > 0f && Mathf.Abs(x - bx) <= half) return C(0.08f, 0.08f, 0.08f);
                }

                return c;
            });
            return fish;
        }

        /// <summary>Saumon atlantique (d'après image) : corps argenté gris au reflet rosé, tête plus sombre à gueule entrouverte et mâchoire crochue, taches sombres rondes ou en croix sur le haut et la joue, nageoires gris foncé, adipeuse ronde, queue carrée.</summary>
        private static DetailedFish AtlanticSalmon()
        {
            var fin = C(0.40f, 0.42f, 0.46f);
            var finRay = C(0.26f, 0.28f, 0.32f);
            var finEdge = C(0.56f, 0.58f, 0.62f);
            var fish = new DetailedFish
            {
                Width = 118, Height = 46, CenterY = 22f,
                Upper = V((16, 4f), (22, 5.5f), (34, 9f), (50, 12f), (66, 13f), (80, 13f), (90, 12f), (98, 10f), (104, 7.5f), (109, 4.5f), (112, 2f), (113, 0f)),
                Lower = V((16, 4f), (22, 5.5f), (34, 8.5f), (50, 11f), (66, 12f), (80, 11.5f), (90, 10f), (98, 8f), (104, 6f), (110, 4.5f), (113, 3.5f)),
                Back = C(0.44f, 0.50f, 0.56f), Flank = C(0.76f, 0.78f, 0.80f), Belly = C(0.92f, 0.92f, 0.92f), FlankStart = 0.35f,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 16, Span = 15f, Base = C(0.56f, 0.58f, 0.60f), Ray = finRay, Edge = C(0.26f, 0.28f, 0.30f) },
                EyeX = 104, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.78f, 0.62f, 0.26f),
                GillX = 92, GillStrength = 0.5f, MouthXStart = 114, MouthXEnd = 113, Seed = 731,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 60, XFront = 72, HeightRear = 3f, HeightFront = 10f, Shape = FinShape.Falcate, Base = fin, Ray = finRay, Edge = finEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 32, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = C(0.42f, 0.42f, 0.40f), Ray = C(0.42f, 0.42f, 0.40f), Edge = C(0.30f, 0.30f, 0.28f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 40, HeightRear = 2f, HeightFront = 8f, Base = C(0.60f, 0.62f, 0.64f), Ray = finRay, Edge = finEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 56, XFront = 64, HeightRear = 1f, HeightFront = 7f, Base = C(0.60f, 0.62f, 0.64f), Ray = finRay, Edge = finEdge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 90, BaseYOffset = -4f, Length = 12, Width = 2.5f, Slope = 0.15f, Base = fin, Ray = finRay, Edge = finEdge });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 92 && t < 0.5f) return Color.Lerp(c, C(0.34f, 0.40f, 0.48f), 0.55f);       // dessus de la tête plus sombre
                if (t > 0.44f && t < 0.56f && x < 92) return Color.Lerp(c, C(0.86f, 0.76f, 0.80f), 0.35f);   // reflet rosé le long du flanc
                return c;
            });
            // Taches sombres rondes ou en croix, sur le haut du corps et la joue.
            fish.Details.Add((f, p) =>
            {
                var random = new System.Random(7311);
                var placed = new System.Collections.Generic.List<Vector2>();
                Color s = C(0.12f, 0.14f, 0.16f);
                for (int i = 0; i < 900; i++)
                {
                    int x = random.Next(24, 106);
                    int y = random.Next(Mathf.RoundToInt(f.CenterY), Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) - 1);
                    if (!f.InBody(x, y) || !f.InBody(x + 1, y + 1)) continue;
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) < 4f) continue;
                    bool crowded = false;
                    foreach (Vector2 q in placed) if ((q - new Vector2(x, y)).sqrMagnitude < 30f) { crowded = true; break; }
                    if (crowded) continue;
                    placed.Add(new Vector2(x, y));
                    // Petite tache irrégulière : un bloc de 2 sur 2, parfois un pixel de plus.
                    p[x, y] = s;
                    PixelArt.Set(p, x + 1, y, s);
                    PixelArt.Set(p, x, y + 1, s);
                    if (random.NextDouble() < 0.6) PixelArt.Set(p, x + 1, y + 1, s);
                    if (random.NextDouble() < 0.3) PixelArt.Set(p, x - 1, y + 1, s);
                }
            });
            fish.Overlays.Add((f, p) =>
            {
                // Gueule entrouverte : mâchoire du bas un peu crochue, intérieur pâle.
                float cy = f.CenterY;
                var hinge = new Vector2(100f, cy - 1.5f);
                var upperTip = new Vector2(114f, cy + 0.5f);
                var lowerTip = new Vector2(114f, cy - 3.5f);
                for (int x = 99; x <= 115; x++)
                {
                    for (int y = Mathf.FloorToInt(cy - 5f); y <= Mathf.CeilToInt(cy + 1f); y++)
                    {
                        Vector2 q = new Vector2(x, y);
                        float d1 = (q.x - upperTip.x) * (hinge.y - upperTip.y) - (hinge.x - upperTip.x) * (q.y - upperTip.y);
                        float d2 = (q.x - lowerTip.x) * (upperTip.y - lowerTip.y) - (upperTip.x - lowerTip.x) * (q.y - lowerTip.y);
                        float d3 = (q.x - hinge.x) * (lowerTip.y - hinge.y) - (lowerTip.x - hinge.x) * (q.y - hinge.y);
                        bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
                        if (!(neg && pos)) PixelArt.Set(p, x, y, C(0.80f, 0.72f, 0.72f));
                    }
                }

                for (int x = 100; x <= 114; x++)
                {
                    float k = (x - 100f) / 14f;
                    PixelArt.Set(p, x, Mathf.RoundToInt(Mathf.Lerp(hinge.y, upperTip.y, k)) + 1, C(0.22f, 0.24f, 0.28f));   // lèvre du haut
                    PixelArt.Set(p, x, Mathf.RoundToInt(Mathf.Lerp(hinge.y, lowerTip.y, k)) - 1, C(0.62f, 0.64f, 0.66f));   // mâchoire du bas
                }

                PixelArt.Set(p, 115, Mathf.RoundToInt(lowerTip.y), C(0.62f, 0.64f, 0.66f));   // le petit crochet
                PixelArt.Set(p, 115, Mathf.RoundToInt(lowerTip.y) + 1, C(0.62f, 0.64f, 0.66f));
            });
            return fish;
        }

        /// <summary>Silure glane : très long corps sans écailles marbré olive sombre au ventre pâle, large tête plate à grande gueule, deux très longs barbillons et quatre courts, minuscule dorsale, anale immense jusqu'à la petite queue ronde.</summary>
        private static DetailedFish WelsCatfish()
        {
            var fin = C(0.24f, 0.24f, 0.20f);
            var fish = new DetailedFish
            {
                Width = 128, Height = 46, CenterY = 22f,
                Upper = V((6, 1.5f), (14, 3f), (30, 5.5f), (50, 8f), (70, 9.5f), (86, 10f), (98, 9f), (108, 7f), (116, 4.5f), (121, 2f), (123, 0f)),
                Lower = V((6, 1.5f), (14, 3f), (30, 6f), (50, 8.5f), (70, 10f), (86, 10.5f), (98, 9.5f), (108, 7.5f), (116, 5f), (121, 3f), (123, 1.5f)),
                Back = C(0.20f, 0.22f, 0.16f), Flank = C(0.40f, 0.40f, 0.32f), Belly = C(0.82f, 0.80f, 0.70f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 7, Span = 6f, Base = fin, Ray = C(0.14f, 0.14f, 0.12f), Edge = C(0.36f, 0.36f, 0.30f) },
                EyeX = 113, EyeYOffset = 3f, EyeRadius = 1, Iris = C(0.70f, 0.62f, 0.36f),
                GillX = 102, GillStrength = 0.3f, MouthXStart = 112, MouthXEnd = 123, MouthYOffset = -1f, Seed = 732,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 86, XFront = 90, HeightRear = 1f, HeightFront = 4f, Base = fin, Ray = C(0.14f, 0.14f, 0.12f), Edge = C(0.36f, 0.36f, 0.30f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 8, XFront = 74, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.14f, 0.14f, 0.12f), Edge = C(0.36f, 0.36f, 0.30f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 74, XFront = 79, HeightRear = 1f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.14f, 0.14f, 0.12f), Edge = C(0.36f, 0.36f, 0.30f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 102, BaseYOffset = -4f, Length = 8, Width = 2.5f, Slope = 0.3f, Base = fin, Ray = C(0.14f, 0.14f, 0.12f), Edge = C(0.36f, 0.36f, 0.30f) });
            // Peau marbrée de taches sombres sur le dos et les flancs.
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.7f && Mathf.PerlinNoise(x * 0.16f + 2f, y * 0.22f + 5f) > 0.58f ? Color.Lerp(c, C(0.10f, 0.12f, 0.08f), 0.6f) : c);
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                Color barbel = C(0.66f, 0.62f, 0.50f);
                // Les deux très longs barbillons de la mâchoire du haut, qui retombent vers l'arrière.
                for (int k = 0; k <= 60; k++)
                {
                    float s = k / 60f;
                    PixelArt.Set(p, Mathf.RoundToInt(Mathf.Lerp(117f, 86f, s)), Mathf.RoundToInt(Mathf.Lerp(cy + 1f, cy - 12f, s) + Mathf.Sin(s * Mathf.PI) * 4f), barbel);
                }

                // Quatre petits barbillons sous le menton.
                foreach (int bx in new[] { 112, 114, 116, 118 })
                {
                    int by = Mathf.RoundToInt(cy - f.LowerAt(bx)) - 1;
                    for (int k = 0; k < 3; k++) PixelArt.Set(p, bx - k, by - k, C(0.70f, 0.66f, 0.56f));
                }
            });
            return fish;
        }

        /// <summary>Anguille européenne : long corps de serpent olive au ventre jaune, petite tête pointue à mâchoire du bas plus longue, dorsale qui commence loin derrière la tête et rejoint l'anale autour de la queue, petite pectorale.</summary>
        private static DetailedFish EuropeanEel()
        {
            var fin = C(0.40f, 0.38f, 0.22f);
            var fish = new DetailedFish
            {
                Width = 128, Height = 22, CenterY = 10.5f,
                Upper = V((2, 0.5f), (10, 1.5f), (30, 3.5f), (60, 4.5f), (90, 4.5f), (110, 4f), (118, 3f), (123, 1.5f), (125, 0f)),
                Lower = V((2, 0.5f), (10, 1.5f), (30, 3.5f), (60, 4.5f), (90, 4.5f), (110, 4f), (118, 3f), (123, 2f), (125, 1f)),
                Back = C(0.28f, 0.28f, 0.16f), Flank = C(0.46f, 0.44f, 0.26f), Belly = C(0.88f, 0.80f, 0.44f), ScaleTexture = false,
                EyeX = 119, EyeYOffset = 1f, EyeRadius = 1, Iris = C(0.70f, 0.64f, 0.40f),
                GillX = 0, MouthXStart = 120, MouthXEnd = 125, MouthYOffset = -0.5f, Seed = 733,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 1, XFront = 78, HeightRear = 2f, HeightFront = 1.5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.26f, 0.24f, 0.14f), Edge = C(0.56f, 0.52f, 0.32f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 1, XFront = 66, HeightRear = 2f, HeightFront = 1.5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.26f, 0.24f, 0.14f), Edge = C(0.56f, 0.52f, 0.32f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 111, BaseYOffset = -0.5f, Length = 4, Width = 2f, Slope = 0.1f, Base = C(0.60f, 0.56f, 0.34f), Ray = fin, Edge = C(0.74f, 0.70f, 0.46f) });
            return fish;
        }

        /// <summary>Lompe : boule trapue au dos très bombé en crête, rangées de tubercules osseux, dos bleu gris et ventre orange (mâle), petite bouche, grosse pectorale, ventouse sous le ventre.</summary>
        private static DetailedFish Lumpsucker()
        {
            var fin = C(0.36f, 0.44f, 0.46f);
            var fish = new DetailedFish
            {
                Width = 74, Height = 50, CenterY = 22f,
                Upper = V((12, 3f), (16, 6f), (22, 12f), (30, 18f), (40, 21f), (48, 20f), (56, 16f), (62, 11f), (66, 7f), (68, 3f), (69, 0f)),
                Lower = V((12, 3f), (16, 5f), (22, 9f), (30, 12f), (40, 14f), (48, 14f), (56, 12f), (62, 9f), (66, 6f), (68, 3f), (69, 1f)),
                Back = C(0.30f, 0.38f, 0.42f), Flank = C(0.46f, 0.54f, 0.54f), Belly = C(0.92f, 0.50f, 0.24f), BellyStart = 0.62f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 12, Span = 8f, Base = fin, Ray = C(0.24f, 0.30f, 0.32f), Edge = C(0.56f, 0.62f, 0.62f) },
                EyeX = 60, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.70f, 0.60f, 0.30f),
                GillX = 0, MouthXStart = 66, MouthXEnd = 69, MouthYOffset = -1f, Seed = 734,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 17, XFront = 27, HeightRear = 5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.24f, 0.30f, 0.32f), Edge = C(0.56f, 0.62f, 0.62f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 17, XFront = 27, HeightRear = 4f, HeightFront = 2f, Shape = FinShape.Rounded, Base = C(0.86f, 0.50f, 0.26f), Ray = C(0.66f, 0.34f, 0.14f), Edge = C(0.96f, 0.66f, 0.40f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 54, BaseYOffset = -3f, Length = 9, Width = 4f, Slope = 0.1f, Base = fin, Ray = C(0.24f, 0.30f, 0.32f), Edge = C(0.56f, 0.62f, 0.62f) });
            fish.Overlays.Add((f, p) =>
            {
                // Trois rangées de tubercules osseux : la crête du dos et deux rangées sur le flanc.
                foreach (float k in new[] { 0.94f, 0.62f, 0.25f })
                {
                    for (int x = 20; x <= 62; x += 4)
                    {
                        float top = f.CenterY + f.UpperAt(x), bottom = f.CenterY - f.LowerAt(x);
                        int y = Mathf.RoundToInt(Mathf.Lerp(bottom, top, k));
                        if (!f.InBody(x, y)) continue;
                        p[x, y] = C(0.76f, 0.82f, 0.80f);
                        PixelArt.Set(p, x, y - 1, C(0.20f, 0.26f, 0.28f));
                    }
                }

                // La ventouse sous le ventre.
                for (int x = 42; x <= 52; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1;
                    PixelArt.Set(p, x, y, C(0.70f, 0.56f, 0.48f));
                    if (x > 43 && x < 51) PixelArt.Set(p, x, y - 1, C(0.50f, 0.38f, 0.32f));
                }
            });
            return fish;
        }

        /// <summary>Baudroie : énorme tête à gueule béante garnie de dents pointues, mâchoire du bas en avant frangée de petits lambeaux, leurre au bout d'un filament sur la tête, corps qui s'effile vers une petite queue, peau brune marbrée (plus grise pour celle du Cap).</summary>
        private static DetailedFish Anglerfish(bool cape)
        {
            var skin = cape ? C(0.42f, 0.38f, 0.32f) : C(0.42f, 0.30f, 0.18f);
            var fin = cape ? C(0.32f, 0.28f, 0.24f) : C(0.32f, 0.22f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 124, Height = 58, CenterY = 25f,
                Upper = V((8, 2f), (16, 3f), (30, 5f), (48, 7f), (64, 9.5f), (78, 12.5f), (90, 14f), (100, 13.5f), (108, 11f), (114, 7f), (117, 3f), (118, 0f)),
                Lower = V((8, 2f), (16, 3f), (30, 5f), (48, 7f), (64, 9f), (78, 11f), (90, 13f), (100, 14f), (108, 13f), (114, 11f), (119, 8f)),
                Back = C(skin.r * 0.8f, skin.g * 0.8f, skin.b * 0.8f), Flank = skin, Belly = C(0.80f, 0.74f, 0.62f), BellyStart = 0.75f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 9, Span = 8f, Base = fin, Ray = C(0.18f, 0.14f, 0.10f), Edge = C(0.12f, 0.10f, 0.08f) },
                EyeX = 100, EyeYOffset = 10f, EyeRadius = 2, Iris = C(0.80f, 0.70f, 0.40f),
                GillX = 0, MouthXStart = 120, MouthXEnd = 119, Seed = cape ? 736 : 735,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 36, HeightRear = 3f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.18f, 0.14f, 0.10f), Edge = C(0.56f, 0.48f, 0.36f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 34, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.18f, 0.14f, 0.10f), Edge = C(0.56f, 0.48f, 0.36f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 72, BaseYOffset = -4f, Length = 11, Width = 4.5f, Slope = 0.35f, Base = fin, Ray = C(0.18f, 0.14f, 0.10f), Edge = C(0.56f, 0.48f, 0.36f) });
            // Peau marbrée.
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.75f && Mathf.PerlinNoise(x * 0.18f + (cape ? 9f : 1f), y * 0.18f + 3f) > 0.6f ? Color.Lerp(c, C(0.12f, 0.10f, 0.08f), 0.55f) : c);
            fish.Overlays.Add((f, p) =>
            {
                float cy = f.CenterY;
                // Gueule béante : intérieur sombre, rangées de dents pointues tournées vers l'intérieur.
                var hinge = new Vector2(96f, cy - 2f);
                var upperTip = new Vector2(118f, cy + 1f);
                var lowerTip = new Vector2(120f, cy - 8f);
                for (int x = 94; x <= 121; x++)
                {
                    for (int y = Mathf.FloorToInt(cy - 10f); y <= Mathf.CeilToInt(cy + 2f); y++)
                    {
                        var q = new Vector2(x, y);
                        float d1 = (q.x - upperTip.x) * (hinge.y - upperTip.y) - (hinge.x - upperTip.x) * (q.y - upperTip.y);
                        float d2 = (q.x - lowerTip.x) * (upperTip.y - lowerTip.y) - (upperTip.x - lowerTip.x) * (q.y - lowerTip.y);
                        float d3 = (q.x - hinge.x) * (lowerTip.y - hinge.y) - (lowerTip.x - hinge.x) * (q.y - hinge.y);
                        bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
                        if (!(neg && pos)) PixelArt.Set(p, x, y, Color.Lerp(C(0.10f, 0.06f, 0.06f), C(0.34f, 0.16f, 0.16f), (x - 96f) / 24f));
                    }
                }

                for (int x = 99; x <= 118; x += 2)
                {
                    float k = (x - hinge.x) / (upperTip.x - hinge.x);
                    int yu = Mathf.RoundToInt(Mathf.Lerp(hinge.y, upperTip.y, k));
                    PixelArt.Set(p, x, yu - 1, C(0.96f, 0.94f, 0.86f));
                    PixelArt.Set(p, x, yu - 2, C(0.86f, 0.84f, 0.76f));
                    float kl = (x - hinge.x) / (lowerTip.x - hinge.x);
                    int yl = Mathf.RoundToInt(Mathf.Lerp(hinge.y, lowerTip.y, Mathf.Clamp01(kl)));
                    PixelArt.Set(p, x, yl + 1, C(0.96f, 0.94f, 0.86f));
                    PixelArt.Set(p, x, yl + 2, C(0.86f, 0.84f, 0.76f));
                }

                // Lambeaux de peau qui frangent la mâchoire du bas.
                for (int x = 100; x <= 120; x += 3)
                {
                    float kl = (x - hinge.x) / (lowerTip.x - hinge.x);
                    int yl = Mathf.RoundToInt(Mathf.Lerp(hinge.y, lowerTip.y, Mathf.Clamp01(kl))) - 1;
                    PixelArt.Set(p, x, yl, fin);
                    PixelArt.Set(p, x - 1, yl - 1, fin);
                }

                // Le leurre : filament qui part du dessus de la tête et se termine par un petit lambeau clair.
                var a = new Vector2(108f, cy + f.UpperAt(108f));
                for (int k = 0; k <= 30; k++)
                {
                    float s = k / 30f;
                    PixelArt.Set(p, Mathf.RoundToInt(a.x + s * 10f), Mathf.RoundToInt(a.y + Mathf.Sin(s * Mathf.PI * 0.6f) * 12f), C(0.30f, 0.24f, 0.18f));
                }

                var lure = new Vector2(118f, a.y + Mathf.Sin(Mathf.PI * 0.6f) * 12f);
                PixelArt.Set(p, Mathf.RoundToInt(lure.x), Mathf.RoundToInt(lure.y), C(0.92f, 0.86f, 0.70f));
                PixelArt.Set(p, Mathf.RoundToInt(lure.x) + 1, Mathf.RoundToInt(lure.y), C(0.92f, 0.86f, 0.70f));
                PixelArt.Set(p, Mathf.RoundToInt(lure.x), Mathf.RoundToInt(lure.y) - 1, C(0.80f, 0.70f, 0.50f));
            });
            return fish;
        }

        /// <summary>Deuxième œil des poissons plats, juste à côté du premier (les deux yeux sont sur le même côté).</summary>
        private static System.Action<DetailedFish, Color[,]> SecondEye(int x, float yOffset, Color iris)
        {
            return (f, p) =>
            {
                int y = Mathf.RoundToInt(f.CenterY + yOffset);
                for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++) if (dx != 0 || dy != 0) PixelArt.Set(p, x + dx, y + dy, C(0.20f, 0.18f, 0.14f));
                PixelArt.Set(p, x, y, iris);
                PixelArt.Set(p, x + 1, y, C(0.05f, 0.05f, 0.06f));
            };
        }

        /// <summary>Plie : poisson plat ovale vu du côté des yeux, brun olive semé de taches orange vif, nageoires en frange tout autour, petite tête aux deux yeux du même côté.</summary>
        private static DetailedFish Plaice()
        {
            var skin = C(0.44f, 0.38f, 0.26f);
            var fish = new DetailedFish
            {
                Width = 92, Height = 58, CenterY = 28f,
                Upper = V((14, 3f), (18, 6f), (26, 14f), (38, 19f), (52, 20f), (64, 18f), (72, 14f), (78, 9f), (82, 5f), (84, 2f), (85, 0f)),
                Lower = V((14, 3f), (18, 6f), (26, 13f), (38, 18f), (52, 19f), (64, 17f), (72, 13f), (78, 8f), (82, 4.5f), (84, 2f), (85, 1f)),
                Back = C(0.40f, 0.34f, 0.22f), Flank = skin, Belly = C(0.48f, 0.42f, 0.30f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 14, Span = 9f, Base = skin, Ray = C(0.30f, 0.26f, 0.16f), Edge = C(0.56f, 0.50f, 0.36f) },
                EyeX = 77, EyeYOffset = 6f, EyeRadius = 2, Iris = C(0.80f, 0.70f, 0.40f),
                GillX = 0, MouthXStart = 82, MouthXEnd = 85, MouthYOffset = -1f, MouthSlope = 0.3f, Seed = 737,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 18, XFront = 80, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = skin, Ray = C(0.30f, 0.26f, 0.16f), Edge = C(0.56f, 0.50f, 0.36f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 70, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = skin, Ray = C(0.30f, 0.26f, 0.16f), Edge = C(0.56f, 0.50f, 0.36f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 70, BaseYOffset = 0f, Length = 6, Width = 2.5f, Slope = 0.1f, Base = skin, Ray = C(0.30f, 0.26f, 0.16f), Edge = C(0.56f, 0.50f, 0.36f) });
            fish.Details.Add(RoundSpots(7371, 900, 40f, C(0.96f, 0.50f, 0.16f), C(1f, 0.66f, 0.30f)));
            fish.Details.Add(SecondEye(75, 1.5f, C(0.80f, 0.70f, 0.40f)));
            return fish;
        }

        /// <summary>Flétan atlantique : grand poisson plat allongé brun olive sombre et uniforme, ligne latérale arquée au-dessus de la pectorale, grande gueule, deux yeux du même côté, queue en croissant.</summary>
        private static DetailedFish Halibut()
        {
            var skin = C(0.30f, 0.30f, 0.24f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 54, CenterY = 26f,
                Upper = V((16, 3f), (22, 6f), (32, 12f), (46, 16f), (62, 17f), (76, 15f), (88, 11f), (96, 7f), (101, 4f), (104, 1.5f), (105, 0f)),
                Lower = V((16, 3f), (22, 6f), (32, 11f), (46, 15f), (62, 16f), (76, 14f), (88, 10f), (96, 6.5f), (101, 4f), (104, 2f), (105, 1f)),
                Back = C(0.26f, 0.26f, 0.20f), Flank = skin, Belly = C(0.34f, 0.32f, 0.26f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 16, Span = 14f, Base = skin, Ray = C(0.18f, 0.18f, 0.14f), Edge = C(0.40f, 0.40f, 0.32f) },
                EyeX = 95, EyeYOffset = 5f, EyeRadius = 2, Iris = C(0.80f, 0.74f, 0.50f),
                GillX = 0, MouthXStart = 94, MouthXEnd = 105, MouthYOffset = -2f, MouthSlope = 0.08f, Seed = 738,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 92, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = skin, Ray = C(0.18f, 0.18f, 0.14f), Edge = C(0.40f, 0.40f, 0.32f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 80, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = skin, Ray = C(0.18f, 0.18f, 0.14f), Edge = C(0.40f, 0.40f, 0.32f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = 0f, Length = 8, Width = 2.5f, Slope = 0.1f, Base = skin, Ray = C(0.18f, 0.18f, 0.14f), Edge = C(0.40f, 0.40f, 0.32f) });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.12f + 6f, y * 0.12f) > 0.62f ? Color.Lerp(c, C(0.16f, 0.16f, 0.12f), 0.35f) : c);
            fish.Details.Add((f, p) =>
            {
                // Ligne latérale arquée au-dessus de la pectorale.
                for (int x = 22; x <= 90; x++)
                {
                    float arch = x > 70 ? Mathf.Sin((x - 70f) / 20f * Mathf.PI) * 4f : 0f;
                    int y = Mathf.RoundToInt(f.CenterY + arch);
                    if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.50f, 0.50f, 0.42f), 0.6f);
                }
            });
            fish.Details.Add(SecondEye(93, 0.5f, C(0.80f, 0.74f, 0.50f)));
            return fish;
        }

        /// <summary>Loup de mer : long corps gris bleu barré de bandes sombres irrégulières, grosse tête ronde aux mâchoires puissantes armées de crocs, dorsale de la nuque à la queue, petite queue ronde.</summary>
        private static DetailedFish Wolffish()
        {
            var fin = C(0.42f, 0.46f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 124, Height = 44, CenterY = 21f,
                Upper = V((6, 2f), (14, 3.5f), (30, 6f), (50, 8.5f), (70, 10f), (88, 11f), (100, 11f), (108, 9.5f), (114, 7f), (118, 4f), (120, 1.5f), (121, 0f)),
                Lower = V((6, 2f), (14, 3.5f), (30, 6f), (50, 8f), (70, 9f), (88, 9.5f), (100, 9.5f), (108, 8.5f), (114, 7f), (118, 5f), (121, 3f)),
                Back = C(0.36f, 0.40f, 0.44f), Flank = C(0.50f, 0.54f, 0.58f), Belly = C(0.74f, 0.74f, 0.72f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 8, Span = 6f, Base = fin, Ray = C(0.28f, 0.32f, 0.36f), Edge = C(0.58f, 0.62f, 0.66f) },
                EyeX = 112, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.70f, 0.66f, 0.50f),
                GillX = 102, MouthXStart = 112, MouthXEnd = 121, MouthYOffset = -1f, Seed = 739,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 8, XFront = 104, HeightRear = 4f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.28f, 0.32f, 0.36f), Edge = C(0.58f, 0.62f, 0.66f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 8, XFront = 60, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.28f, 0.32f, 0.36f), Edge = C(0.58f, 0.62f, 0.66f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 102, BaseYOffset = -3f, Length = 9, Width = 4f, Slope = 0.2f, Base = fin, Ray = C(0.28f, 0.32f, 0.36f), Edge = C(0.58f, 0.62f, 0.66f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Bandes sombres verticales, irrégulières, qui s'effacent vers le ventre.
                if (x < 16 || x > 100 || t > 0.68f) return c;
                float wobble = Mathf.Sin(y * 0.7f + x * 0.3f) * 1.2f;
                return Mathf.Repeat(x + wobble, 9f) < 2.6f ? Color.Lerp(c, C(0.16f, 0.18f, 0.22f), 0.7f) : c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Crocs qui dépassent des lèvres épaisses.
                int y = Mathf.RoundToInt(f.CenterY - 1f);
                foreach (int x in new[] { 117, 119, 121 })
                {
                    PixelArt.Set(p, x, y + 1, C(0.96f, 0.94f, 0.86f));
                    PixelArt.Set(p, x - 1, y - 1, C(0.96f, 0.94f, 0.86f));
                }
            });
            return fish;
        }

        /// <summary>Poisson-sabre : long ruban argent métallique qui s'effile en fil sans nageoire caudale, longue dorsale basse translucide, gros œil jaune, mâchoire pointue armée de crocs.</summary>
        private static DetailedFish Cutlassfish()
        {
            var fin = C(0.80f, 0.84f, 0.88f);
            var fish = new DetailedFish
            {
                Width = 132, Height = 22, CenterY = 10.5f,
                Upper = V((1, 0.2f), (10, 0.6f), (30, 2f), (60, 4f), (90, 5f), (110, 5f), (120, 4f), (126, 2.5f), (129, 1f), (130, 0f)),
                Lower = V((1, 0.2f), (10, 0.6f), (30, 2f), (60, 4f), (90, 5f), (110, 5f), (120, 4.5f), (126, 3.5f), (130, 2f)),
                Back = C(0.66f, 0.70f, 0.76f), Flank = C(0.86f, 0.88f, 0.92f), Belly = C(0.95f, 0.96f, 0.97f), ScaleTexture = false,
                EyeX = 121, EyeYOffset = 1f, EyeRadius = 2, Iris = C(0.92f, 0.82f, 0.36f),
                GillX = 116, MouthXStart = 121, MouthXEnd = 130, MouthYOffset = -1f, MouthSlope = 0.1f, Seed = 740,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 10, XFront = 116, HeightRear = 2f, HeightFront = 2.5f, Base = fin, Ray = C(0.62f, 0.66f, 0.72f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 115, BaseYOffset = -1f, Length = 4, Width = 1.5f, Slope = 0.2f, Base = fin, Ray = C(0.62f, 0.66f, 0.72f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.Overlays.Add((f, p) =>
            {
                // Crocs au bout des mâchoires.
                int y = Mathf.RoundToInt(f.CenterY - 1f);
                PixelArt.Set(p, 128, y - 1, C(0.98f, 0.98f, 0.96f));
                PixelArt.Set(p, 126, y + 1, C(0.98f, 0.98f, 0.96f));
                PixelArt.Set(p, 124, y - 1, C(0.98f, 0.98f, 0.96f));
            });
            return fish;
        }

        /// <summary>
        /// Famille de la morue : trois dorsales et deux anales (deux dorsales pour la lingue), barbillon au menton, ligne
        /// latérale marquée. 0 = morue (sable tacheté, ligne claire), 1 = églefin (gris violacé, ligne noire, tache noire
        /// au-dessus de la pectorale), 2 = lieu noir (dos vert-noir, ligne claire droite, queue un peu fourchue),
        /// 3 = lingue (très allongée, brune marbrée, longue deuxième dorsale).
        /// </summary>
        private static DetailedFish Gadoid(int kind)
        {
            Color back, flank, belly, line, fin;
            switch (kind)
            {
                case 1: back = C(0.30f, 0.30f, 0.36f); flank = C(0.62f, 0.64f, 0.68f); belly = C(0.94f, 0.94f, 0.94f); line = C(0.08f, 0.08f, 0.10f); fin = C(0.34f, 0.34f, 0.40f); break;
                case 2: back = C(0.14f, 0.20f, 0.20f); flank = C(0.44f, 0.50f, 0.48f); belly = C(0.86f, 0.88f, 0.86f); line = C(0.82f, 0.86f, 0.84f); fin = C(0.18f, 0.24f, 0.24f); break;
                case 3: back = C(0.36f, 0.30f, 0.20f); flank = C(0.54f, 0.48f, 0.34f); belly = C(0.86f, 0.84f, 0.76f); line = C(0.80f, 0.76f, 0.62f); fin = C(0.36f, 0.30f, 0.22f); break;
                default: back = C(0.46f, 0.42f, 0.28f); flank = C(0.66f, 0.62f, 0.46f); belly = C(0.92f, 0.90f, 0.84f); line = C(0.92f, 0.90f, 0.80f); fin = C(0.50f, 0.46f, 0.32f); break;
            }

            var ray = C(fin.r * 0.7f, fin.g * 0.7f, fin.b * 0.7f);
            var edge = C(Mathf.Min(1f, fin.r * 1.4f), Mathf.Min(1f, fin.g * 1.4f), Mathf.Min(1f, fin.b * 1.4f));
            DetailedFish fish;
            if (kind == 3)
            {
                fish = new DetailedFish
                {
                    Width = 128, Height = 38, CenterY = 18f,
                    Upper = V((10, 2f), (18, 3.5f), (34, 6f), (56, 7.5f), (80, 8f), (98, 7.5f), (110, 6f), (117, 4f), (121, 1.5f), (122, 0f)),
                    Lower = V((10, 2f), (18, 3.5f), (34, 5.5f), (56, 7f), (80, 7.5f), (98, 7f), (110, 6f), (117, 4.5f), (122, 2.5f)),
                    Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 10, Span = 7f, Base = fin, Ray = ray, Edge = C(0.90f, 0.88f, 0.82f) },
                    EyeX = 114, EyeYOffset = 2f, GillX = 106, MouthXStart = 113, MouthXEnd = 122,
                };
                fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 92, XFront = 102, HeightRear = 2f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = C(0.90f, 0.88f, 0.82f) });
                fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 12, XFront = 90, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = C(0.90f, 0.88f, 0.82f) });
                fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 12, XFront = 72, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = C(0.90f, 0.88f, 0.82f) });
                fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 104, XFront = 108, HeightRear = 1f, HeightFront = 4f, Base = fin, Ray = ray, Edge = edge });
                fish.PectoralFins.Add(new Pectoral { BaseX = 104, BaseYOffset = -2f, Length = 6, Width = 2.5f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
                fish.BodyPatterns.Add((x, y, t, c) => t < 0.7f && Mathf.PerlinNoise(x * 0.2f + 3f, y * 0.25f + 1f) > 0.6f ? Color.Lerp(c, C(0.20f, 0.16f, 0.10f), 0.45f) : c);
            }
            else
            {
                fish = new DetailedFish
                {
                    Width = 114, Height = 48, CenterY = 22f,
                    Upper = V((16, 3f), (22, 4.5f), (34, 8f), (50, 11f), (66, 12f), (80, 11.5f), (92, 10f), (100, 8f), (106, 5.5f), (110, 3f), (112, 0.5f)),
                    Lower = V((16, 3f), (22, 4.5f), (34, 7.5f), (50, 10f), (66, 11f), (80, 11f), (92, 10f), (100, 8f), (106, 6f), (110, 4f), (112, kind == 2 ? 1.5f : 2.5f)),
                    Caudal = new Tail { Shape = kind == 2 ? TailShape.Forked : TailShape.Truncate, XTip = 2, XBase = 16, Span = kind == 2 ? 13f : 11f, Base = fin, Ray = ray, Edge = edge },
                    EyeX = 103, EyeYOffset = 3f, GillX = 94, MouthXStart = 104, MouthXEnd = 112,
                };
                fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 78, XFront = 90, HeightRear = 3f, HeightFront = kind == 1 ? 11f : 8f, Shape = kind == 1 ? FinShape.Linear : FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
                fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 54, XFront = 74, HeightRear = 3f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
                fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 50, HeightRear = 3f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
                fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 54, XFront = 72, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
                fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 50, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
                fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 92, XFront = 96, HeightRear = 1f, HeightFront = 5f, Base = fin, Ray = ray, Edge = edge });
                fish.PectoralFins.Add(new Pectoral { BaseX = 90, BaseYOffset = -2f, Length = 9, Width = 2.5f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
                if (kind == 0) fish.BodyPatterns.Add((x, y, t, c) => t < 0.65f && Mathf.PerlinNoise(x * 0.35f + 1f, y * 0.35f + 7f) > 0.66f ? Color.Lerp(c, C(0.34f, 0.28f, 0.16f), 0.5f) : c);
            }

            fish.Back = back;
            fish.Flank = flank;
            fish.Belly = belly;
            fish.FlankStart = 0.3f;
            fish.EyeRadius = 2;
            fish.Iris = C(0.80f, 0.78f, 0.66f);
            fish.MouthYOffset = -1.5f;
            fish.Seed = 741 + kind;
            fish.Details.Add((f, p) =>
            {
                // Ligne latérale, arquée au-dessus de la pectorale.
                int x0 = kind == 3 ? 14 : 20, x1 = kind == 3 ? 108 : 96;
                for (int x = x0; x <= x1; x++)
                {
                    float arch = kind == 2 ? 0f : Mathf.Clamp01((x - x0 - (x1 - x0) * 0.55f) / ((x1 - x0) * 0.45f));
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x) * (0.3f + 0.25f * Mathf.Sin(arch * Mathf.PI)));
                    if (f.InBody(x, y)) p[x, y] = line;
                }

                // La « marque du pouce » de l'églefin, tache noire au-dessus de la pectorale.
                if (kind == 1)
                {
                    for (int x = 84; x <= 87; x++)
                    {
                        for (int y = Mathf.RoundToInt(f.CenterY + 1f); y <= Mathf.RoundToInt(f.CenterY + 4f); y++) if (f.InBody(x, y)) p[x, y] = C(0.08f, 0.08f, 0.10f);
                    }
                }
            });
            fish.Overlays.Add((f, p) =>
            {
                // Barbillon sous le menton (minuscule chez le lieu noir).
                int bx = f.MouthXEnd - 4;
                int by = Mathf.RoundToInt(f.CenterY - f.LowerAt(bx)) - 1;
                Color b = C(0.80f, 0.76f, 0.64f);
                PixelArt.Set(p, bx, by, b);
                if (kind != 2)
                {
                    PixelArt.Set(p, bx - 1, by - 1, b);
                    PixelArt.Set(p, bx - 1, by - 2, b);
                }
            });
            return fish;
        }

        /// <summary>Maquereau : fuseau au dos vert bleuté zébré de bandes noires ondulées, flancs argentés, deux dorsales écartées, pinnules, queue fourchue.</summary>
        private static DetailedFish Mackerel()
        {
            var fin = C(0.40f, 0.48f, 0.52f);
            var fish = new DetailedFish
            {
                Width = 104, Height = 40, CenterY = 19f,
                Upper = V((14, 1.5f), (20, 2.5f), (32, 6f), (48, 8.5f), (64, 9f), (78, 8f), (88, 6.5f), (94, 4.5f), (99, 2.5f), (102, 0f)),
                Lower = V((14, 1.5f), (20, 2.5f), (32, 6f), (48, 8f), (64, 8.5f), (78, 7.5f), (88, 6f), (94, 4.5f), (99, 2.5f), (102, 1f)),
                Back = C(0.12f, 0.36f, 0.42f), Flank = C(0.78f, 0.84f, 0.86f), Belly = C(0.96f, 0.96f, 0.97f), FlankStart = 0.42f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 14f, Base = C(0.30f, 0.36f, 0.40f), Ray = C(0.20f, 0.24f, 0.28f), Edge = C(0.16f, 0.18f, 0.22f) },
                EyeX = 94, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.80f, 0.82f, 0.84f),
                GillX = 87, MouthXStart = 96, MouthXEnd = 102, MouthYOffset = -1f, Seed = 745,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 58, XFront = 68, HeightRear = 2f, HeightFront = 6f, Base = fin, Ray = C(0.26f, 0.32f, 0.36f), Edge = C(0.56f, 0.64f, 0.68f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 40, XFront = 46, HeightRear = 1f, HeightFront = 4f, Base = fin, Ray = C(0.26f, 0.32f, 0.36f), Edge = C(0.56f, 0.64f, 0.68f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 38, XFront = 46, HeightRear = 1f, HeightFront = 4f, Base = C(0.84f, 0.86f, 0.88f), Ray = C(0.66f, 0.70f, 0.72f), Edge = C(0.94f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = 0f, Length = 8, Width = 2f, Slope = 0.15f, Base = fin, Ray = C(0.26f, 0.32f, 0.36f), Edge = C(0.56f, 0.64f, 0.68f) });
            // Bandes noires ondulées sur le dos vert bleuté.
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.4f && x > 18 && x < 92 && Mathf.Repeat(x + Mathf.Sin(y * 0.6f + x * 0.05f) * 3f, 8f) < 2.4f ? C(0.04f, 0.10f, 0.12f) : c);
            fish.Overlays.Add((f, p) =>
            {
                // Pinnules en haut et en bas devant la queue.
                for (int x = 20; x <= 36; x += 3)
                {
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1, fin);
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1, fin);
                }
            });
            return fish;
        }

        /// <summary>Sébaste du Nord : rouge orangé vif, très gros œil sombre, tête épineuse, grande dorsale épineuse, large pectorale, mâchoire du bas en avant.</summary>
        private static DetailedFish Redfish()
        {
            var red = C(0.88f, 0.32f, 0.18f);
            var fish = new DetailedFish
            {
                Width = 102, Height = 52, CenterY = 25f,
                Upper = V((14, 3.5f), (20, 5.5f), (32, 10f), (48, 13f), (62, 13.5f), (74, 12.5f), (84, 10.5f), (90, 8f), (95, 5f), (98, 2f), (99, 0f)),
                Lower = V((14, 3.5f), (20, 5.5f), (32, 9f), (48, 11f), (62, 11.5f), (74, 11f), (84, 9.5f), (90, 7.5f), (95, 5f), (98, 3f), (100, 2f)),
                Back = C(0.78f, 0.22f, 0.12f), Flank = C(0.92f, 0.40f, 0.24f), Belly = C(0.96f, 0.70f, 0.58f),
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 14, Span = 12f, Base = red, Ray = C(0.66f, 0.18f, 0.10f), Edge = C(0.96f, 0.56f, 0.40f) },
                EyeX = 87, EyeYOffset = 3f, EyeRadius = 3, Iris = C(0.16f, 0.10f, 0.10f),
                GillX = 80, GillStrength = 0.4f, MouthXStart = 92, MouthXEnd = 100, MouthYOffset = -1.5f, MouthSlope = -0.15f, Seed = 746,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 50, XFront = 82, HeightRear = 6f, HeightFront = 8f, Base = red, Ray = C(0.66f, 0.18f, 0.10f), Edge = C(0.96f, 0.56f, 0.40f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 48, HeightRear = 6f, HeightFront = 6f, Shape = FinShape.Rounded, Base = red, Ray = C(0.66f, 0.18f, 0.10f), Edge = C(0.96f, 0.56f, 0.40f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 28, XFront = 40, HeightRear = 3f, HeightFront = 8f, Base = red, Ray = C(0.66f, 0.18f, 0.10f), Edge = C(0.96f, 0.56f, 0.40f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 74, XFront = 80, HeightRear = 1f, HeightFront = 7f, Base = red, Ray = C(0.66f, 0.18f, 0.10f), Edge = C(0.96f, 0.56f, 0.40f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 78, BaseYOffset = -2f, Length = 12, Width = 4f, Slope = 0.2f, Base = red, Ray = C(0.66f, 0.18f, 0.10f), Edge = C(0.96f, 0.56f, 0.40f) });
            fish.Overlays.Add((f, p) =>
            {
                // Petites épines sur la tête, au-dessus et derrière l'œil.
                foreach (int x in new[] { 82, 85, 90 })
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x));
                    PixelArt.Set(p, x, y + 1, C(0.70f, 0.20f, 0.10f));
                }
            });
            return fish;
        }

        /// <summary>Nason licorne (d'après photo) : ovale gris brun sombre criblé de petits points noirs, longue corne à hauteur de l'œil qui pointe vers l'avant, gros œil rouge, trait blanc au bord de l'ouïe, pectorale pâle, queue claire en éventail.</summary>
        private static DetailedFish Unicornfish()
        {
            var fin = C(0.24f, 0.22f, 0.24f);
            var skin = C(0.32f, 0.30f, 0.32f);
            var fish = new DetailedFish
            {
                Width = 98, Height = 50, CenterY = 24f,
                Upper = V((14, 2.5f), (20, 5f), (30, 11f), (44, 14.5f), (58, 15f), (70, 13f), (76, 11f), (80, 9f), (84, 6f), (87, 3.5f), (89, 1f), (90, 0f)),
                Lower = V((14, 2.5f), (20, 5f), (30, 11f), (44, 14.5f), (58, 14.5f), (70, 12.5f), (78, 9.5f), (84, 6f), (88, 3f), (90, 1f)),
                Back = C(0.26f, 0.26f, 0.28f), Flank = skin, Belly = C(0.40f, 0.34f, 0.36f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 14, Span = 12f, Base = C(0.80f, 0.86f, 0.92f), Ray = C(0.62f, 0.70f, 0.80f), Edge = C(0.96f, 0.98f, 1f) },
                EyeX = 80, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.82f, 0.30f, 0.30f),
                GillX = 0, MouthXStart = 88, MouthXEnd = 90, MouthYOffset = -2f, Seed = 747,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 70, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.14f, 0.14f, 0.16f), Edge = C(0.36f, 0.34f, 0.36f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 54, HeightRear = 3f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.14f, 0.14f, 0.16f), Edge = C(0.36f, 0.34f, 0.36f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 72, BaseYOffset = -2f, Length = 8, Width = 3f, Slope = 0.2f, Base = C(0.70f, 0.70f, 0.70f), Ray = C(0.50f, 0.50f, 0.52f), Edge = C(0.86f, 0.86f, 0.86f) });
            fish.Details.Add(RoundSpots(7471, 1400, 7f, C(0.10f, 0.10f, 0.12f)));
            fish.Details.Add((f, p) =>
            {
                // Trait blanc qui borde l'ouïe.
                for (int y = Mathf.RoundToInt(f.CenterY - 7f); y <= Mathf.RoundToInt(f.CenterY + 2f); y++)
                {
                    int x = 75 + Mathf.RoundToInt(Mathf.Sin((y - f.CenterY + 7f) / 9f * Mathf.PI) * 1.5f);
                    if (f.InBody(x, y)) p[x, y] = C(0.92f, 0.92f, 0.94f);
                }
            });
            fish.Overlays.Add((f, p) =>
            {
                // La corne : part juste devant l'œil, à sa hauteur, épaisse à la base, et pointe vers l'avant.
                float cy = f.CenterY;
                for (int x = 83; x <= 97; x++)
                {
                    float k = (x - 83f) / 14f;
                    float mid = cy + 4f + k * 0.5f;
                    float half = Mathf.Lerp(1.6f, 0.4f, k);
                    for (int y = Mathf.FloorToInt(mid - half); y <= Mathf.CeilToInt(mid + half); y++)
                    {
                        if (Mathf.Abs(y - mid) > half + 0.3f) continue;
                        PixelArt.Set(p, x, y, y > mid ? C(0.40f, 0.38f, 0.40f) : C(0.24f, 0.22f, 0.24f));
                    }
                }
            });
            return fish;
        }

        /// <summary>Poisson-ballon à taches blanches : ovale gonflable gris brun semé de petits points blancs, ventre blanc rayé de sombre, pectorale cerclée de noir et de jaune, bouche en bec.</summary>
        private static DetailedFish WhiteSpottedPuffer()
        {
            var fin = C(0.46f, 0.46f, 0.40f);
            var fish = new DetailedFish
            {
                Width = 84, Height = 48, CenterY = 23f,
                Upper = V((14, 3f), (18, 6f), (26, 12f), (36, 15.5f), (48, 16.5f), (58, 15f), (66, 12f), (72, 8f), (76, 4f), (78, 1.5f), (79, 0f)),
                Lower = V((14, 3f), (18, 6f), (26, 12f), (36, 15f), (48, 16f), (58, 14.5f), (66, 11f), (72, 7f), (76, 3.5f), (78, 1.5f), (79, 1f)),
                Back = C(0.34f, 0.34f, 0.28f), Flank = C(0.46f, 0.46f, 0.40f), Belly = C(0.92f, 0.90f, 0.84f), BellyStart = 0.62f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 14, Span = 9f, Base = fin, Ray = C(0.30f, 0.30f, 0.26f), Edge = C(0.66f, 0.66f, 0.58f) },
                EyeX = 68, EyeYOffset = 5f, EyeRadius = 2, Iris = C(0.70f, 0.74f, 0.40f),
                GillX = 0, MouthXStart = 77, MouthXEnd = 79, MouthYOffset = -1f, Seed = 748,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 26, HeightRear = 4f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.30f, 0.30f, 0.26f), Edge = C(0.66f, 0.66f, 0.58f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 26, HeightRear = 4f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.30f, 0.30f, 0.26f), Edge = C(0.66f, 0.66f, 0.58f) });
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.66f && Mathf.Repeat(y, 3f) < 1f && x > 22 && x < 70 ? Color.Lerp(c, C(0.30f, 0.30f, 0.26f), 0.6f) : c);
            fish.Details.Add(RoundSpots(7481, 1400, 7f, C(0.96f, 0.96f, 0.92f), null, 0.6f));
            fish.Details.Add((f, p) =>
            {
                // Cercle noir puis jaune autour de la base de la pectorale.
                var center = new Vector2(60f, f.CenterY - 1f);
                for (int x = 55; x <= 65; x++)
                {
                    for (int y = Mathf.RoundToInt(center.y) - 5; y <= Mathf.RoundToInt(center.y) + 5; y++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), center);
                        if (d > 2.5f && d <= 3.5f) PixelArt.Set(p, x, y, C(0.08f, 0.08f, 0.08f));
                        else if (d > 3.5f && d <= 4.3f) PixelArt.Set(p, x, y, C(0.96f, 0.82f, 0.20f));
                        else if (d <= 2.5f) PixelArt.Set(p, x, y, C(0.66f, 0.64f, 0.56f));
                    }
                }
            });
            return fish;
        }

        /// <summary>Vivaneau empereur (d'après photo) : corps haut blanc, front droit longé d'une bande rouge qui passe par l'œil, large bande rouge du début de la dorsale vers le flanc, ventre rouge orangé, bande en biais de l'arrière du dos au lobe bas de la queue, nageoires rouges.</summary>
        private static DetailedFish EmperorSnapper()
        {
            var red = C(0.72f, 0.10f, 0.12f);
            var white = C(0.97f, 0.96f, 0.95f);
            var orange = C(0.92f, 0.28f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 102, Height = 58, CenterY = 28f,
                Upper = V((14, 4f), (20, 6f), (30, 10.5f), (44, 14f), (58, 16.5f), (70, 17f), (80, 16f), (86, 13f), (92, 9f), (96, 5.5f), (99, 2f), (100, 0f)),
                Lower = V((14, 4f), (20, 6f), (30, 10.5f), (44, 13.5f), (58, 14.5f), (70, 14f), (80, 12f), (88, 9f), (94, 5.5f), (98, 3f), (100, 1.5f)),
                Back = white, Flank = white, Belly = white,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 14f, Base = white, Ray = C(0.86f, 0.84f, 0.84f), Edge = red },
                EyeX = 90, EyeYOffset = 6f, EyeRadius = 2, Iris = C(0.86f, 0.16f, 0.14f),
                GillX = 0, MouthXStart = 94, MouthXEnd = 100, MouthYOffset = -2.5f, Seed = 749,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 58, XFront = 78, HeightRear = 6f, HeightFront = 4f, Base = red, Ray = C(0.52f, 0.06f, 0.08f), Edge = C(0.86f, 0.24f, 0.24f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 56, HeightRear = 9f, HeightFront = 6f, Base = white, Ray = C(0.86f, 0.84f, 0.84f), Edge = red });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 42, HeightRear = 8f, HeightFront = 4f, Base = red, Ray = C(0.52f, 0.06f, 0.08f), Edge = C(0.86f, 0.24f, 0.24f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 64, XFront = 72, HeightRear = 2f, HeightFront = 7f, Shape = FinShape.Falcate, Base = red, Ray = C(0.52f, 0.06f, 0.08f), Edge = C(0.86f, 0.24f, 0.24f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 76, BaseYOffset = -3f, Length = 10, Width = 3f, Slope = 0.2f, Base = orange, Ray = C(0.76f, 0.26f, 0.10f), Edge = C(0.98f, 0.66f, 0.50f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float dy = y - 28f;
                // Bande étroite qui longe le front, de la nuque au museau, à travers l'œil.
                if (x > 80 && x < 99 && 28f + (x > 80 ? 0f : 0f) + UpperOf(x) - y < 6.5f) return red;
                // Large bande du début de la dorsale qui descend vers le milieu du flanc.
                if (dy > -8f && Mathf.Abs(x - (66f + dy * 0.2f)) < 5f) return red;
                // Ventre rouge orangé derrière la pectorale.
                float e = Mathf.Pow((x - 60f) / 18f, 2f) + Mathf.Pow((y - 21f) / 9f, 2f);
                if (e < 1f) return Color.Lerp(orange, c, Mathf.Clamp01((e - 0.6f) / 0.4f));
                // Bande de l'arrière du dos qui file en biais vers le bas de la queue.
                float k = Mathf.InverseLerp(52f, 14f, x);
                if (x <= 54 && Mathf.Abs(y - Mathf.Lerp(28f + 14f, 28f - 4f, k)) < 3.5f) return red;
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Lobe du bas de la queue rouge, pointe du lobe du haut rouge.
                for (int x = 0; x < 14; x++)
                {
                    for (int y = 0; y < f.Height; y++)
                    {
                        if (!PixelArt.IsFilled(p, x, y)) continue;
                        if (y < f.CenterY - 1f || (y > f.CenterY + 9f && x < 5)) p[x, y] = red;
                    }
                }
            });
            return fish;
        }

        private static float UpperOf(float x)
        {
            // Profil du dos du vivaneau empereur (même que plus haut) pour suivre le front.
            if (x < 80f) return 16f;
            if (x < 86f) return Mathf.Lerp(16f, 13f, (x - 80f) / 6f);
            if (x < 92f) return Mathf.Lerp(13f, 9f, (x - 86f) / 6f);
            if (x < 96f) return Mathf.Lerp(9f, 5.5f, (x - 92f) / 4f);
            return Mathf.Lerp(5.5f, 2f, (x - 96f) / 3f);
        }

        /// <summary>Poisson-pincette jaune : disque jaune vif à très long museau en tube, haut de la tête noir et bas blanc, tache noire en œil sur l'anale, queue transparente.</summary>
        private static DetailedFish LongnoseButterfly()
        {
            var yellow = C(0.98f, 0.84f, 0.10f);
            var fish = new DetailedFish
            {
                Width = 88, Height = 52, CenterY = 24f,
                Upper = V((12, 2f), (16, 4f), (24, 12f), (34, 17f), (44, 18f), (52, 16f), (58, 12f), (62, 8f), (66, 4f), (70, 2f), (84, 1f), (86, 0f)),
                Lower = V((12, 2f), (16, 4f), (24, 12f), (34, 16f), (44, 17f), (52, 15f), (58, 11f), (62, 7f), (66, 4f), (70, 1.5f), (84, 0.5f), (86, 0.5f)),
                Back = yellow, Flank = yellow, Belly = C(0.99f, 0.88f, 0.24f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 3, XBase = 12, Span = 8f, Base = C(0.86f, 0.90f, 0.92f), Ray = C(0.70f, 0.74f, 0.78f), Edge = C(0.96f, 0.97f, 0.98f) },
                EyeX = 60, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.30f, 0.26f, 0.20f),
                GillX = 0, MouthXStart = 85, MouthXEnd = 86, MouthYOffset = 0f, Seed = 750,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 18, XFront = 54, HeightRear = 6f, HeightFront = 6f, Shape = FinShape.Rounded, Base = yellow, Ray = C(0.80f, 0.62f, 0.04f), Edge = C(0.30f, 0.50f, 0.80f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 40, HeightRear = 6f, HeightFront = 5f, Shape = FinShape.Rounded, Base = yellow, Ray = C(0.80f, 0.62f, 0.04f), Edge = C(0.30f, 0.50f, 0.80f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 52, BaseYOffset = -2f, Length = 7, Width = 2.5f, Slope = 0.2f, Base = C(0.92f, 0.94f, 0.94f), Ray = C(0.76f, 0.78f, 0.80f), Edge = C(0.98f, 0.98f, 0.98f) });
            // Haut de la tête noir, bas blanc, jusqu'au bout du museau.
            fish.BodyPatterns.Add((x, y, t, c) => x > 55 ? (y >= 24f + 1f - (x - 55f) * 0.05f ? C(0.08f, 0.08f, 0.10f) : C(0.96f, 0.96f, 0.94f)) : c);
            fish.Overlays.Add((f, p) =>
            {
                // Tache noire en œil sur l'arrière de l'anale.
                int y = Mathf.RoundToInt(f.CenterY - f.LowerAt(22f)) - 3;
                for (int dx = 0; dx <= 1; dx++) for (int dy = 0; dy <= 1; dy++) PixelArt.Set(p, 21 + dx, y + dy, C(0.06f, 0.06f, 0.08f));
            });
            return fish;
        }

        /// <summary>Carangue dorée : corps haut jaune d'or, barres noires verticales nettes, museau arrondi à lèvres charnues sans dents, nageoires jaunes, queue fourchue bordée de noir.</summary>
        private static DetailedFish GoldenTrevally()
        {
            var yellow = C(0.98f, 0.80f, 0.16f);
            var fish = new DetailedFish
            {
                Width = 100, Height = 50, CenterY = 24f,
                Upper = V((13, 2f), (20, 3.5f), (32, 10f), (48, 14.5f), (62, 15f), (74, 13f), (82, 10.5f), (88, 7.5f), (92, 4.5f), (95, 2f), (96, 0f)),
                Lower = V((13, 2f), (20, 3.5f), (32, 9f), (48, 13f), (62, 13.5f), (74, 12f), (82, 9.5f), (88, 7f), (92, 4.5f), (95, 2.5f), (96, 1.5f)),
                Back = C(0.92f, 0.72f, 0.14f), Flank = yellow, Belly = C(0.99f, 0.92f, 0.56f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 13, Span = 15f, Base = yellow, Ray = C(0.80f, 0.60f, 0.08f), Edge = C(0.10f, 0.10f, 0.10f) },
                EyeX = 87, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.86f, 0.70f, 0.20f),
                GillX = 79, MouthXStart = 92, MouthXEnd = 96, MouthYOffset = -1.5f, Seed = 751,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 62, XFront = 70, HeightRear = 2f, HeightFront = 4f, Base = yellow, Ray = C(0.80f, 0.60f, 0.08f), Edge = C(0.20f, 0.18f, 0.10f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 58, HeightRear = 1.5f, HeightFront = 8f, Shape = FinShape.Falcate, Base = yellow, Ray = C(0.80f, 0.60f, 0.08f), Edge = C(0.20f, 0.18f, 0.10f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 50, HeightRear = 1.5f, HeightFront = 7f, Shape = FinShape.Falcate, Base = yellow, Ray = C(0.80f, 0.60f, 0.08f), Edge = C(0.20f, 0.18f, 0.10f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 78, BaseYOffset = -1f, Length = 14, Width = 1.8f, Slope = 0.25f, Base = yellow, Ray = C(0.80f, 0.60f, 0.08f), Edge = C(1f, 0.92f, 0.50f) });
            fish.BodyPatterns.Add(VerticalBars(new[] { 30, 40, 50, 60, 70, 80 }, 2, C(0.10f, 0.10f, 0.10f), 0.9f));
            return fish;
        }

        /// <summary>Chirurgien à poitrine blanche : ovale bleu poudre, visage noir, gorge blanche, dorsale jaune vif bordée de bleu, pédoncule jaune, queue blanche à bande noire, anale et ventrales blanches.</summary>
        private static DetailedFish PowderBlueTang()
        {
            var blue = C(0.36f, 0.66f, 0.92f);
            var fish = new DetailedFish
            {
                Width = 84, Height = 48, CenterY = 23.5f,
                Upper = V((14, 3f), (20, 6f), (30, 13f), (42, 15.5f), (54, 15f), (64, 12f), (70, 8.5f), (74, 4.5f), (76, 1.5f)),
                Lower = V((14, 3f), (20, 5.5f), (30, 11f), (42, 13.5f), (54, 13f), (64, 10f), (70, 7f), (74, 4f), (76, 1.5f)),
                Back = blue, Flank = blue, Belly = C(0.44f, 0.72f, 0.94f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 2, XBase = 14, Span = 11f, Base = C(0.96f, 0.96f, 0.96f), Ray = C(0.80f, 0.80f, 0.82f), Edge = C(0.08f, 0.08f, 0.10f) },
                EyeX = 68, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.30f, 0.30f, 0.34f),
                GillX = 0, MouthXStart = 74, MouthXEnd = 76, MouthYOffset = -1.5f, Seed = 752,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 18, XFront = 64, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = C(0.98f, 0.86f, 0.10f), Ray = C(0.84f, 0.68f, 0.04f), Edge = C(0.40f, 0.70f, 1f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 52, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = C(0.96f, 0.96f, 0.96f), Ray = C(0.80f, 0.80f, 0.82f), Edge = C(0.40f, 0.70f, 1f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 56, XFront = 60, HeightRear = 1f, HeightFront = 5f, Base = C(0.96f, 0.96f, 0.96f), Ray = C(0.80f, 0.80f, 0.82f), Edge = C(1f, 1f, 1f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 60, BaseYOffset = -1f, Length = 7, Width = 2.5f, Slope = 0.2f, Base = C(0.70f, 0.84f, 0.96f), Ray = C(0.50f, 0.66f, 0.86f), Edge = C(0.90f, 0.96f, 1f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 60)
                {
                    if (t > 0.62f) return C(0.97f, 0.97f, 0.97f);   // gorge blanche
                    return C(0.08f, 0.08f, 0.12f);                 // visage noir
                }

                if (x < 19) return C(0.98f, 0.86f, 0.10f);         // pédoncule jaune
                return c;
            });
            return fish;
        }

        /// <summary>Demoiselle bleue : petit ovale bleu électrique, liseré sombre de l'œil au museau, queue transparente (mâle : queue orangée).</summary>
        private static DetailedFish BlueDamsel()
        {
            var blue = C(0.12f, 0.46f, 0.98f);
            var fish = new DetailedFish
            {
                Width = 60, Height = 34, CenterY = 16.5f,
                Upper = V((12, 2f), (16, 4f), (22, 7.5f), (30, 9f), (38, 8.5f), (44, 7f), (48, 5f), (51, 2.5f), (52, 0.5f)),
                Lower = V((12, 2f), (16, 4f), (22, 6.5f), (30, 7.5f), (38, 7f), (44, 5.5f), (48, 4f), (51, 2f), (52, 1f)),
                Back = C(0.10f, 0.40f, 0.92f), Flank = blue, Belly = C(0.30f, 0.62f, 1f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 2, XBase = 12, Span = 8f, Base = C(0.96f, 0.62f, 0.30f), Ray = C(0.86f, 0.46f, 0.18f), Edge = C(1f, 0.80f, 0.56f) },
                EyeX = 46, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.10f, 0.14f, 0.30f),
                GillX = 0, MouthXStart = 50, MouthXEnd = 52, MouthYOffset = -1f, Seed = 753,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 15, XFront = 42, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = blue, Ray = C(0.06f, 0.30f, 0.76f), Edge = C(0.50f, 0.80f, 1f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 16, XFront = 28, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = blue, Ray = C(0.06f, 0.30f, 0.76f), Edge = C(0.50f, 0.80f, 1f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 40, BaseYOffset = -1f, Length = 4, Width = 2f, Slope = 0.2f, Base = C(0.60f, 0.80f, 1f), Ray = blue, Edge = C(0.86f, 0.94f, 1f) });
            fish.Details.Add((f, p) =>
            {
                // Petit trait sombre de l'œil au museau.
                int y = Mathf.RoundToInt(f.CenterY + f.EyeYOffset);
                for (int x = 48; x <= 51; x++) if (f.InBody(x, y)) p[x, y] = C(0.04f, 0.10f, 0.30f);
            });
            return fish;
        }

        /// <summary>Poisson-soldat : ovale rouge vif aux grandes écailles bordées de sombre, œil énorme noir, nageoires rouges liserées de blanc, bord noir derrière l'ouïe.</summary>
        private static DetailedFish Soldierfish()
        {
            var red = C(0.88f, 0.18f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 80, Height = 44, CenterY = 21f,
                Upper = V((13, 3f), (18, 5f), (26, 10f), (36, 12.5f), (48, 12.5f), (58, 11f), (65, 8.5f), (70, 5.5f), (73, 2.5f), (74, 0.5f)),
                Lower = V((13, 3f), (18, 5f), (26, 9.5f), (36, 11.5f), (48, 11.5f), (58, 10f), (65, 7.5f), (70, 5f), (73, 2.5f), (74, 1.5f)),
                Back = C(0.76f, 0.12f, 0.10f), Flank = red, Belly = C(0.96f, 0.46f, 0.40f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 13, Span = 12f, Base = red, Ray = C(0.62f, 0.10f, 0.08f), Edge = C(0.98f, 0.90f, 0.88f) },
                EyeX = 64, EyeYOffset = 2.5f, EyeRadius = 4, Iris = C(0.10f, 0.08f, 0.08f),
                GillX = 57, GillStrength = 0.7f, GillTint = C(0.10f, 0.04f, 0.04f), MouthXStart = 70, MouthXEnd = 74, MouthYOffset = -2f, MouthSlope = -0.1f, Seed = 754,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 38, XFront = 58, HeightRear = 4f, HeightFront = 7f, Base = red, Ray = C(0.62f, 0.10f, 0.08f), Edge = C(0.98f, 0.90f, 0.88f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 36, HeightRear = 3f, HeightFront = 7f, Base = red, Ray = C(0.62f, 0.10f, 0.08f), Edge = C(0.98f, 0.90f, 0.88f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 32, HeightRear = 3f, HeightFront = 7f, Base = red, Ray = C(0.62f, 0.10f, 0.08f), Edge = C(0.98f, 0.90f, 0.88f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 50, XFront = 55, HeightRear = 1f, HeightFront = 6f, Base = red, Ray = C(0.62f, 0.10f, 0.08f), Edge = C(0.98f, 0.90f, 0.88f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 54, BaseYOffset = -2f, Length = 7, Width = 2.5f, Slope = 0.2f, Base = C(0.96f, 0.50f, 0.44f), Ray = red, Edge = C(1f, 0.80f, 0.76f) });
            // Grandes écailles bordées de sombre.
            fish.BodyPatterns.Add((x, y, t, c) => x < 56 && (Mathf.Repeat(x + (Mathf.FloorToInt(y / 3f) % 2) * 2f, 4f) < 0.9f) ? Color.Lerp(c, C(0.50f, 0.06f, 0.06f), 0.5f) : c);
            return fish;
        }

        /// <summary>Perroquet bicolore (mâle) : grand corps vert émeraude aux écailles bordées de rose, tête rose saumon semée de points sombres, bec vert, nageoires vertes bordées de rose, queue en croissant à longs lobes.</summary>
        private static DetailedFish BicolorParrotfish()
        {
            var green = C(0.20f, 0.64f, 0.46f);
            var pink = C(0.94f, 0.58f, 0.62f);
            var fish = new DetailedFish
            {
                Width = 108, Height = 50, CenterY = 24f,
                Upper = V((16, 4.5f), (22, 6.5f), (34, 11f), (50, 13.5f), (66, 14f), (80, 13.5f), (90, 12f), (96, 9.5f), (101, 6f), (104, 3f), (105, 0.5f)),
                Lower = V((16, 4.5f), (22, 6.5f), (34, 10.5f), (50, 12.5f), (66, 12.5f), (80, 11.5f), (90, 10f), (97, 7f), (102, 4f), (105, 2f)),
                Back = C(0.14f, 0.50f, 0.38f), Flank = green, Belly = C(0.36f, 0.74f, 0.56f),
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 16, Span = 15f, Base = green, Ray = C(0.12f, 0.44f, 0.32f), Edge = pink },
                EyeX = 97, EyeYOffset = 3.5f, EyeRadius = 2, Iris = C(0.90f, 0.60f, 0.30f),
                GillX = 0, MouthXStart = 106, MouthXEnd = 105, Seed = 755,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 86, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = green, Ray = C(0.12f, 0.44f, 0.32f), Edge = pink });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 50, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = green, Ray = C(0.12f, 0.44f, 0.32f), Edge = pink });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 80, XFront = 86, HeightRear = 1f, HeightFront = 6f, Base = green, Ray = C(0.12f, 0.44f, 0.32f), Edge = pink });
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = -1f, Length = 9, Width = 3f, Slope = 0.15f, Base = C(0.40f, 0.76f, 0.60f), Ray = C(0.20f, 0.56f, 0.42f), Edge = pink });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 88) return Color.Lerp(c, pink, Mathf.Clamp01((x - 88f) / 5f));                                   // tête rose
                return Mathf.Repeat(x + (Mathf.FloorToInt(y / 3f) % 2) * 2.5f, 5f) < 1f ? Color.Lerp(c, pink, 0.55f) : c;   // écailles bordées de rose
            });
            fish.Overlays.Add((f, p) =>
            {
                // Points sombres sur la tête rose, et le bec vert.
                var random = new System.Random(7551);
                for (int i = 0; i < 14; i++)
                {
                    int x = random.Next(92, 103), y = random.Next(Mathf.RoundToInt(f.CenterY - 6f), Mathf.RoundToInt(f.CenterY + 8f));
                    if (f.InBody(x, y) && Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) > 3f) p[x, y] = C(0.30f, 0.16f, 0.20f);
                }

                int my = Mathf.RoundToInt(f.CenterY);
                for (int x = 103; x <= 106; x++) for (int dy = -2; dy <= 1; dy++) PixelArt.Set(p, x, my + dy, C(0.30f, 0.78f, 0.60f));
                PixelArt.Set(p, 104, my - 1, C(0.10f, 0.30f, 0.24f));
                PixelArt.Set(p, 105, my - 1, C(0.10f, 0.30f, 0.24f));
            });
            return fish;
        }

        /// <summary>
        /// Murène : long corps de serpent sans écailles ni pectorale, dorsale continue de la nuque à la queue, gueule
        /// entrouverte aux dents pointues, petit œil. Javanaise : brune criblée de taches sombres en léopard, tête plus
        /// sombre. Japonaise : jaune brun marbrée de larges taches brun foncé, nageoires bordées de blanc.
        /// </summary>
        private static DetailedFish Moray(bool javanese)
        {
            Color skin = javanese ? C(0.52f, 0.44f, 0.26f) : C(0.66f, 0.56f, 0.30f);
            Color dark = javanese ? C(0.16f, 0.12f, 0.08f) : C(0.30f, 0.20f, 0.10f);
            var fish = new DetailedFish
            {
                Width = 128, Height = 30, CenterY = 14f,
                Upper = V((2, 1f), (10, 2.5f), (30, 5.5f), (60, 7.5f), (90, 8f), (106, 7.5f), (114, 6f), (120, 4f), (124, 2f), (125, 0f)),
                Lower = V((2, 1f), (10, 2.5f), (30, 5.5f), (60, 7f), (90, 7.5f), (106, 7f), (114, 6f), (120, 4.5f), (124, 3f), (126, 2f)),
                Back = C(skin.r * 0.8f, skin.g * 0.8f, skin.b * 0.8f), Flank = skin, Belly = C(skin.r * 1.15f, skin.g * 1.12f, skin.b * 1.1f), ScaleTexture = false,
                EyeX = 116, EyeYOffset = 2.5f, EyeRadius = 1, Iris = C(0.80f, 0.74f, 0.40f),
                GillX = 0, MouthXStart = 127, MouthXEnd = 126, Seed = javanese ? 756 : 757,
            };
            Color edge = javanese ? skin : C(0.96f, 0.94f, 0.88f);
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 1, XFront = 108, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = skin, Ray = dark, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 1, XFront = 70, HeightRear = 2.5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = skin, Ray = dark, Edge = edge });
            if (javanese)
            {
                fish.Details.Add(RoundSpots(7561, 1600, 6f, dark, dark));
            }
            else
            {
                fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.14f + 2f, y * 0.3f + 4f) > 0.55f ? Color.Lerp(c, dark, 0.75f) : c);
            }

            fish.Overlays.Add((f, p) =>
            {
                // Gueule entrouverte et dents pointues.
                float cy = f.CenterY;
                for (int x = 116; x <= 126; x++)
                {
                    float k = (x - 116f) / 10f;
                    int top = Mathf.RoundToInt(cy - 0.5f + k * 0.5f), bottom = Mathf.RoundToInt(cy - 1.5f - k * 1.5f);
                    for (int y = bottom; y <= top; y++) PixelArt.Set(p, x, y, C(0.30f, 0.12f, 0.12f));
                    if (x % 2 == 0) PixelArt.Set(p, x, top, C(0.96f, 0.94f, 0.86f));
                    if (x % 3 == 0) PixelArt.Set(p, x, bottom, C(0.96f, 0.94f, 0.86f));
                }
            });
            return fish;
        }

        /// <summary>Rémora rayé : long corps gris traversé d'une bande noire bordée de blanc du museau à la queue, disque de succion lamellé sur le dessus de la tête, mâchoire du bas en avant, queue fourchue.</summary>
        private static DetailedFish Remora()
        {
            var fin = C(0.36f, 0.38f, 0.40f);
            var fish = new DetailedFish
            {
                Width = 114, Height = 32, CenterY = 15f,
                Upper = V((14, 2f), (20, 3f), (34, 5.5f), (54, 6.5f), (74, 6.5f), (90, 6f), (100, 5f), (106, 3.5f), (110, 1.5f), (111, 0f)),
                Lower = V((14, 2f), (20, 3f), (34, 5.5f), (54, 7f), (74, 7f), (90, 6.5f), (100, 5.5f), (106, 4f), (110, 2.5f), (112, 1.5f)),
                Back = C(0.40f, 0.42f, 0.44f), Flank = C(0.52f, 0.54f, 0.56f), Belly = C(0.72f, 0.74f, 0.74f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 10f, Base = fin, Ray = C(0.22f, 0.24f, 0.26f), Edge = C(0.90f, 0.92f, 0.92f) },
                EyeX = 103, EyeYOffset = 1f, EyeRadius = 1, Iris = C(0.80f, 0.78f, 0.60f),
                GillX = 96, MouthXStart = 104, MouthXEnd = 112, MouthYOffset = -1f, Seed = 758,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 50, HeightRear = 2f, HeightFront = 4f, Base = fin, Ray = C(0.22f, 0.24f, 0.26f), Edge = C(0.90f, 0.92f, 0.92f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 50, HeightRear = 2f, HeightFront = 4f, Base = fin, Ray = C(0.22f, 0.24f, 0.26f), Edge = C(0.90f, 0.92f, 0.92f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 94, BaseYOffset = 0f, Length = 7, Width = 2f, Slope = 0.15f, Base = fin, Ray = C(0.22f, 0.24f, 0.26f), Edge = C(0.70f, 0.72f, 0.72f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t >= 0.40f && t <= 0.56f) return C(0.08f, 0.08f, 0.10f);
                if ((t >= 0.33f && t < 0.40f) || (t > 0.56f && t <= 0.63f)) return C(0.94f, 0.94f, 0.94f);
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Le disque de succion sur le dessus de la tête : lamelles claires et sombres.
                for (int x = 84; x <= 104; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x));
                    Color lam = x % 2 == 0 ? C(0.80f, 0.80f, 0.78f) : C(0.26f, 0.26f, 0.28f);
                    PixelArt.Set(p, x, y, lam);
                    PixelArt.Set(p, x, y + 1, C(0.56f, 0.56f, 0.56f));
                }
            });
            return fish;
        }

        /// <summary>Platycéphale : long poisson plat et bas, tête large et aplatie en coin avec les yeux sur le dessus, brun sable piqueté de sombre, deux dorsales, grande pectorale, queue carrée rayée de jaune et de noir.</summary>
        private static DetailedFish Flathead()
        {
            var fin = C(0.52f, 0.44f, 0.32f);
            var fish = new DetailedFish
            {
                Width = 122, Height = 30, CenterY = 13.5f,
                Upper = V((14, 2.5f), (20, 3.5f), (34, 5f), (54, 5.5f), (74, 5.5f), (90, 5f), (100, 4f), (108, 3f), (114, 2f), (118, 1f), (119, 0f)),
                Lower = V((14, 2.5f), (20, 3.5f), (34, 5f), (54, 5.5f), (74, 5.5f), (90, 5f), (100, 4f), (108, 3f), (114, 2f), (118, 1.5f), (120, 1f)),
                Back = C(0.46f, 0.38f, 0.26f), Flank = C(0.58f, 0.50f, 0.36f), Belly = C(0.88f, 0.84f, 0.74f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 14, Span = 8f, Base = C(0.90f, 0.78f, 0.30f), Ray = C(0.10f, 0.10f, 0.10f), Edge = C(0.20f, 0.18f, 0.14f) },
                EyeX = 106, EyeYOffset = 3f, EyeRadius = 1, Iris = C(0.70f, 0.66f, 0.50f),
                GillX = 96, MouthXStart = 108, MouthXEnd = 120, MouthYOffset = -0.5f, Seed = 759,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 82, XFront = 92, HeightRear = 1.5f, HeightFront = 4f, Base = fin, Ray = C(0.30f, 0.24f, 0.16f), Edge = C(0.70f, 0.62f, 0.48f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 40, XFront = 74, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.30f, 0.24f, 0.16f), Edge = C(0.70f, 0.62f, 0.48f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 40, XFront = 72, HeightRear = 2.5f, HeightFront = 2.5f, Shape = FinShape.Rounded, Base = C(0.80f, 0.76f, 0.66f), Ray = C(0.60f, 0.56f, 0.46f), Edge = C(0.92f, 0.90f, 0.84f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 80, XFront = 86, HeightRear = 1f, HeightFront = 4f, Base = fin, Ray = C(0.30f, 0.24f, 0.16f), Edge = C(0.70f, 0.62f, 0.48f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 92, BaseYOffset = -1f, Length = 10, Width = 3.5f, Slope = 0.1f, Base = fin, Ray = C(0.30f, 0.24f, 0.16f), Edge = C(0.70f, 0.62f, 0.48f) });
            fish.Details.Add(RoundSpots(7591, 1200, 9f, C(0.24f, 0.18f, 0.12f), null, 0.55f));
            fish.Overlays.Add((f, p) =>
            {
                // Queue rayée : bandes noires horizontales sur fond jaune.
                for (int x = 1; x < 14; x++)
                {
                    for (int y = 0; y < f.Height; y++)
                    {
                        if (!PixelArt.IsFilled(p, x, y)) continue;
                        if (Mathf.Abs(y - f.CenterY) % 3 < 1 && x > 2) p[x, y] = C(0.12f, 0.10f, 0.08f);
                    }
                }

                // Petites épines sur le bord de la tête.
                foreach (int x in new[] { 100, 103 }) PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1, C(0.36f, 0.30f, 0.20f));
            });
            return fish;
        }

        /// <summary>Stromatée argenté : losange très haut tout argenté, toute petite tête, dorsale et anale en faucille à l'avant, pas de ventrales, queue fourchue au lobe du bas plus long.</summary>
        private static DetailedFish Pomfret()
        {
            var fin = C(0.80f, 0.82f, 0.86f);
            var fish = new DetailedFish
            {
                Width = 80, Height = 58, CenterY = 28f,
                Upper = V((12, 2f), (16, 4f), (24, 11f), (34, 17f), (44, 20f), (54, 19f), (62, 15f), (68, 10f), (72, 6f), (74, 3f), (75, 0f)),
                Lower = V((12, 2f), (16, 4f), (24, 11f), (34, 16.5f), (44, 19.5f), (54, 18.5f), (62, 14f), (68, 9f), (72, 5f), (74, 2.5f), (75, 1f)),
                Back = C(0.70f, 0.74f, 0.80f), Flank = C(0.88f, 0.90f, 0.92f), Belly = C(0.96f, 0.96f, 0.97f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 12, Span = 13f, Base = fin, Ray = C(0.62f, 0.66f, 0.72f), Edge = C(0.94f, 0.95f, 0.96f) },
                EyeX = 66, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.60f, 0.62f, 0.66f),
                GillX = 60, GillStrength = 0.25f, MouthXStart = 73, MouthXEnd = 75, MouthYOffset = -1f, Seed = 760,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 46, HeightRear = 2f, HeightFront = 10f, Base = fin, Ray = C(0.62f, 0.66f, 0.72f), Edge = C(0.94f, 0.95f, 0.96f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 46, HeightRear = 2f, HeightFront = 10f, Base = fin, Ray = C(0.62f, 0.66f, 0.72f), Edge = C(0.94f, 0.95f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 58, BaseYOffset = -2f, Length = 10, Width = 2.5f, Slope = 0.3f, Base = fin, Ray = C(0.62f, 0.66f, 0.72f), Edge = C(0.94f, 0.95f, 0.96f) });
            fish.Overlays.Add((f, p) =>
            {
                // Le lobe du bas de la queue, plus long.
                for (int k = 0; k < 4; k++) PixelArt.Set(p, 0, Mathf.RoundToInt(f.CenterY - 13f - k * 0.5f), fin);
            });
            return fish;
        }

        /// <summary>Cobia : long corps brun foncé au ventre blanc, bande sombre du museau à la queue bordée de deux lignes claires, tête large et plate, courtes épines dorsales séparées, longue deuxième dorsale, queue en croissant.</summary>
        private static DetailedFish Cobia()
        {
            var fin = C(0.22f, 0.18f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 120, Height = 42, CenterY = 20f,
                Upper = V((16, 2.5f), (22, 3.5f), (34, 6.5f), (54, 9f), (74, 9.5f), (90, 9f), (100, 7.5f), (108, 5f), (113, 3f), (116, 1f), (117, 0f)),
                Lower = V((16, 2.5f), (22, 3.5f), (34, 6.5f), (54, 8.5f), (74, 9f), (90, 8.5f), (100, 7f), (108, 5f), (113, 3.5f), (117, 2f)),
                Back = C(0.24f, 0.20f, 0.16f), Flank = C(0.36f, 0.30f, 0.24f), Belly = C(0.90f, 0.88f, 0.84f), BellyStart = 0.68f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 16, Span = 15f, Base = fin, Ray = C(0.12f, 0.10f, 0.08f), Edge = C(0.36f, 0.30f, 0.24f) },
                EyeX = 107, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.66f, 0.56f, 0.36f),
                GillX = 98, MouthXStart = 108, MouthXEnd = 117, MouthYOffset = -1f, Seed = 761,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 80, HeightRear = 2f, HeightFront = 8f, Base = fin, Ray = C(0.12f, 0.10f, 0.08f), Edge = C(0.36f, 0.30f, 0.24f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 62, HeightRear = 2f, HeightFront = 7f, Base = fin, Ray = C(0.12f, 0.10f, 0.08f), Edge = C(0.36f, 0.30f, 0.24f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 96, BaseYOffset = -1f, Length = 12, Width = 2.5f, Slope = 0.3f, Base = fin, Ray = C(0.12f, 0.10f, 0.08f), Edge = C(0.36f, 0.30f, 0.24f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 112) return c;
                if ((t >= 0.32f && t < 0.37f) || (t > 0.50f && t <= 0.55f)) return C(0.90f, 0.88f, 0.82f);   // lignes claires
                if (t >= 0.37f && t <= 0.50f) return C(0.10f, 0.08f, 0.06f);                                  // bande sombre
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Courtes épines dorsales séparées devant la longue dorsale.
                for (int x = 84; x <= 96; x += 3)
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1;
                    PixelArt.Set(p, x, y, fin);
                    PixelArt.Set(p, x, y + 1, fin);
                }
            });
            return fish;
        }

        /// <summary>Bonite à ventre rayé : petite torpille au dos bleu violet sombre, ventre argenté barré de 4 à 6 bandes sombres longitudinales, dorsales rapprochées, pinnules, queue en croissant.</summary>
        private static DetailedFish Skipjack()
        {
            var navy = C(0.14f, 0.16f, 0.36f);
            var fish = new DetailedFish
            {
                Width = 108, Height = 48, CenterY = 23f,
                Upper = V((16, 2f), (22, 3f), (34, 8f), (50, 12f), (64, 13f), (76, 12f), (88, 9.5f), (96, 6.5f), (101, 3.5f), (104, 1f), (105, 0f)),
                Lower = V((16, 2f), (22, 3f), (34, 8f), (50, 12f), (64, 13f), (76, 12f), (88, 9.5f), (96, 6.5f), (101, 3.5f), (105, 1.5f)),
                Back = navy, Flank = C(0.70f, 0.74f, 0.80f), Belly = C(0.92f, 0.93f, 0.95f), FlankStart = 0.38f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 16, Span = 18f, Base = C(0.24f, 0.28f, 0.40f), Ray = navy, Edge = C(0.30f, 0.34f, 0.46f) },
                EyeX = 95, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.66f, 0.66f, 0.60f),
                GillX = 87, MouthXStart = 99, MouthXEnd = 105, MouthYOffset = -1f, Seed = 762,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 58, XFront = 74, HeightRear = 2f, HeightFront = 7f, Base = navy, Ray = C(0.08f, 0.10f, 0.24f), Edge = C(0.30f, 0.34f, 0.50f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 48, XFront = 56, HeightRear = 2f, HeightFront = 6f, Base = navy, Ray = C(0.08f, 0.10f, 0.24f), Edge = C(0.30f, 0.34f, 0.50f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 46, XFront = 54, HeightRear = 2f, HeightFront = 5f, Base = C(0.80f, 0.82f, 0.86f), Ray = C(0.60f, 0.62f, 0.66f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = 1f, Length = 10, Width = 2f, Slope = 0.2f, Base = navy, Ray = C(0.08f, 0.10f, 0.24f), Edge = C(0.30f, 0.34f, 0.50f) });
            // Bandes sombres longitudinales sur le ventre argenté.
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.5f && x > 24 && x < 86 && Mathf.Repeat(t * 22f, 2.2f) < 0.8f ? C(0.24f, 0.26f, 0.36f) : c);
            fish.Overlays.Add((f, p) =>
            {
                for (int x = 22; x <= 44; x += 4)
                {
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1, navy);
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1, C(0.70f, 0.72f, 0.76f));
                }
            });
            return fish;
        }

        /// <summary>Thazard rayé : long fuseau argenté au dos bleu gris, flancs barrés de nombreuses fines bandes verticales ondulées, deux dorsales, pinnules, queue en croissant, gueule pointue aux dents fines.</summary>
        private static DetailedFish SpanishMackerel()
        {
            var fin = C(0.36f, 0.42f, 0.50f);
            var fish = new DetailedFish
            {
                Width = 124, Height = 40, CenterY = 19f,
                Upper = V((16, 1.5f), (22, 2.5f), (34, 5.5f), (54, 8f), (74, 9f), (90, 8.5f), (102, 6.5f), (110, 4f), (116, 2f), (119, 0f)),
                Lower = V((16, 1.5f), (22, 2.5f), (34, 5.5f), (54, 8f), (74, 8.5f), (90, 8f), (102, 6f), (110, 4f), (116, 2.5f), (119, 1.5f)),
                Back = C(0.26f, 0.36f, 0.48f), Flank = C(0.76f, 0.80f, 0.84f), Belly = C(0.94f, 0.95f, 0.96f), FlankStart = 0.3f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 16, Span = 16f, Base = fin, Ray = C(0.22f, 0.26f, 0.34f), Edge = C(0.50f, 0.56f, 0.64f) },
                EyeX = 109, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.70f, 0.70f, 0.66f),
                GillX = 101, MouthXStart = 110, MouthXEnd = 119, MouthYOffset = -1f, Seed = 763,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 70, XFront = 94, HeightRear = 2f, HeightFront = 5f, Base = fin, Ray = C(0.22f, 0.26f, 0.34f), Edge = C(0.50f, 0.56f, 0.64f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 52, XFront = 62, HeightRear = 2f, HeightFront = 7f, Base = fin, Ray = C(0.22f, 0.26f, 0.34f), Edge = C(0.50f, 0.56f, 0.64f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 50, XFront = 60, HeightRear = 2f, HeightFront = 6f, Base = C(0.80f, 0.82f, 0.86f), Ray = C(0.60f, 0.62f, 0.66f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 98, BaseYOffset = 1f, Length = 9, Width = 2f, Slope = 0.2f, Base = fin, Ray = C(0.22f, 0.26f, 0.34f), Edge = C(0.50f, 0.56f, 0.64f) });
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.15f && t < 0.65f && x > 22 && x < 98 && Mathf.Repeat(x + Mathf.Sin(y * 0.8f) * 1.2f, 4f) < 1.1f ? Color.Lerp(c, C(0.20f, 0.28f, 0.38f), 0.7f) : c);
            fish.Overlays.Add((f, p) =>
            {
                for (int x = 22; x <= 48; x += 4)
                {
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1, fin);
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1, fin);
                }
            });
            return fish;
        }

        /// <summary>Mérou géant : énorme corps trapu brun gris marbré de grandes taches sombres et de points clairs, nageoires jaunes tachées de noir, très grande gueule, queue ronde.</summary>
        private static DetailedFish GiantGrouper()
        {
            var yellow = C(0.90f, 0.76f, 0.24f);
            var fish = new DetailedFish
            {
                Width = 120, Height = 56, CenterY = 27f,
                Upper = V((16, 5f), (22, 7.5f), (34, 12f), (50, 15.5f), (66, 17f), (80, 17f), (92, 15f), (100, 12f), (106, 8.5f), (111, 5f), (114, 2f), (115, 0f)),
                Lower = V((16, 5f), (22, 7.5f), (34, 12f), (50, 14.5f), (66, 15.5f), (80, 15.5f), (92, 14f), (100, 11.5f), (106, 8.5f), (111, 5.5f), (115, 3f)),
                Back = C(0.28f, 0.26f, 0.22f), Flank = C(0.40f, 0.38f, 0.32f), Belly = C(0.58f, 0.56f, 0.48f),
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 16, Span = 16f, Base = yellow, Ray = C(0.70f, 0.56f, 0.14f), Edge = C(0.30f, 0.24f, 0.10f) },
                EyeX = 104, EyeYOffset = 5f, EyeRadius = 2, Iris = C(0.80f, 0.70f, 0.36f),
                GillX = 94, GillStrength = 0.45f, MouthXStart = 102, MouthXEnd = 115, MouthYOffset = -2f, MouthSlope = -0.08f, Seed = 764,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 64, XFront = 92, HeightRear = 5f, HeightFront = 5f, Base = yellow, Ray = C(0.70f, 0.56f, 0.14f), Edge = C(0.30f, 0.24f, 0.10f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 62, HeightRear = 7f, HeightFront = 5f, Shape = FinShape.Rounded, Base = yellow, Ray = C(0.70f, 0.56f, 0.14f), Edge = C(0.30f, 0.24f, 0.10f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 46, HeightRear = 7f, HeightFront = 4f, Shape = FinShape.Rounded, Base = yellow, Ray = C(0.70f, 0.56f, 0.14f), Edge = C(0.30f, 0.24f, 0.10f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 82, XFront = 88, HeightRear = 1f, HeightFront = 7f, Shape = FinShape.Rounded, Base = yellow, Ray = C(0.70f, 0.56f, 0.14f), Edge = C(0.30f, 0.24f, 0.10f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 90, BaseYOffset = -2f, Length = 11, Width = 4f, Slope = 0.15f, Base = yellow, Ray = C(0.70f, 0.56f, 0.14f), Edge = C(0.30f, 0.24f, 0.10f) });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.09f + 3f, y * 0.12f + 8f) > 0.58f ? Color.Lerp(c, C(0.12f, 0.12f, 0.10f), 0.6f) : c);
            fish.Details.Add(RoundSpots(7641, 1200, 12f, C(0.80f, 0.76f, 0.62f)));
            fish.Overlays.Add((f, p) =>
            {
                // Taches noires sur les nageoires jaunes.
                var random = new System.Random(7642);
                for (int i = 0; i < 400; i++)
                {
                    int x = random.Next(0, f.Width), y = random.Next(0, f.Height);
                    if (PixelArt.IsFilled(p, x, y) && !f.InBody(x, y) && PixelArt.IsFilled(p, x + 1, y) && PixelArt.IsFilled(p, x, y + 1) && random.NextDouble() < 0.25) p[x, y] = C(0.14f, 0.12f, 0.08f);
                }
            });
            return fish;
        }

        /// <summary>Mérou rouge : ovale rouge orangé vif semé de petits points bleu clair cerclés de sombre, nageoires rouges bordées de bleu, queue ronde.</summary>
        private static DetailedFish CoralHind()
        {
            var red = C(0.90f, 0.26f, 0.14f);
            var blue = C(0.40f, 0.76f, 1f);
            var fish = new DetailedFish
            {
                Width = 90, Height = 44, CenterY = 21f,
                Upper = V((14, 3.5f), (20, 5.5f), (30, 10f), (44, 12.5f), (58, 13f), (68, 11.5f), (76, 9f), (81, 6f), (84, 3f), (86, 0.5f)),
                Lower = V((14, 3.5f), (20, 5.5f), (30, 9.5f), (44, 11.5f), (58, 11.5f), (68, 10.5f), (76, 8f), (81, 5.5f), (85, 3f), (87, 1.5f)),
                Back = C(0.80f, 0.18f, 0.10f), Flank = red, Belly = C(0.96f, 0.46f, 0.30f),
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 14, Span = 11f, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = blue },
                EyeX = 79, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.86f, 0.40f, 0.20f),
                GillX = 72, MouthXStart = 80, MouthXEnd = 87, MouthYOffset = -1.5f, Seed = 765,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 48, XFront = 70, HeightRear = 4f, HeightFront = 4f, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = blue, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 46, HeightRear = 6f, HeightFront = 4f, Shape = FinShape.Rounded, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = blue });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 36, HeightRear = 6f, HeightFront = 3f, Shape = FinShape.Rounded, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = blue });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 60, XFront = 65, HeightRear = 1f, HeightFront = 5f, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = blue });
            fish.PectoralFins.Add(new Pectoral { BaseX = 70, BaseYOffset = -2f, Length = 8, Width = 3f, Slope = 0.2f, Base = C(0.96f, 0.50f, 0.30f), Ray = red, Edge = C(1f, 0.74f, 0.56f) });
            fish.Details.Add(RoundSpots(7651, 1400, 9f, blue));
            return fish;
        }

        /// <summary>Fusilier à dos jaune : fuseau bleu vif au ventre blanc rosé, large bande jaune sur tout le dos jusqu'à la queue jaune très fourchue, petite bouche.</summary>
        private static DetailedFish YellowbackFusilier()
        {
            var yellow = C(0.98f, 0.84f, 0.16f);
            var fish = new DetailedFish
            {
                Width = 90, Height = 36, CenterY = 17f,
                Upper = V((14, 2f), (20, 3f), (30, 6f), (44, 8f), (58, 8.5f), (68, 7.5f), (76, 5.5f), (81, 3f), (84, 1f), (85, 0f)),
                Lower = V((14, 2f), (20, 3f), (30, 6f), (44, 7.5f), (58, 8f), (68, 7f), (76, 5f), (81, 3f), (85, 1.5f)),
                Back = yellow, Flank = C(0.20f, 0.52f, 0.96f), Belly = C(0.96f, 0.88f, 0.90f), FlankStart = 0.36f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 13f, Base = yellow, Ray = C(0.84f, 0.66f, 0.06f), Edge = C(1f, 0.92f, 0.46f) },
                EyeX = 78, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.30f, 0.40f, 0.70f),
                GillX = 72, MouthXStart = 82, MouthXEnd = 85, MouthYOffset = -1f, Seed = 766,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 64, HeightRear = 3f, HeightFront = 4f, Base = yellow, Ray = C(0.84f, 0.66f, 0.06f), Edge = C(1f, 0.92f, 0.46f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 42, HeightRear = 3f, HeightFront = 3f, Base = C(0.90f, 0.86f, 0.90f), Ray = C(0.70f, 0.66f, 0.72f), Edge = C(0.98f, 0.96f, 0.98f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 70, BaseYOffset = -1f, Length = 6, Width = 2f, Slope = 0.2f, Base = C(0.80f, 0.86f, 0.96f), Ray = C(0.50f, 0.66f, 0.90f), Edge = C(0.94f, 0.96f, 1f) });
            // Le jaune du dos reste net et gagne la queue en s'élargissant vers l'arrière.
            fish.BodyPatterns.Add((x, y, t, c) => t < Mathf.Lerp(0.85f, 0.3f, Mathf.InverseLerp(18f, 50f, x)) && x < 74 ? yellow : (t < 0.6f ? C(0.20f, 0.52f, 0.96f) : c));
            return fish;
        }

        /// <summary>Pacu : grand disque gris argenté au dos sombre, gorge et ventre rouge orangé, petite tête à dents carrées presque humaines, adipeuse, queue noire.</summary>
        private static DetailedFish Pacu()
        {
            var dark = C(0.20f, 0.22f, 0.24f);
            var fish = new DetailedFish
            {
                Width = 92, Height = 54, CenterY = 26f,
                Upper = V((14, 3f), (18, 5f), (26, 12f), (36, 17f), (48, 19f), (60, 18f), (70, 14f), (77, 9f), (82, 5f), (85, 2f), (86, 0f)),
                Lower = V((14, 3f), (18, 5f), (26, 12f), (36, 16.5f), (48, 18f), (60, 17f), (70, 13f), (77, 8.5f), (82, 5f), (86, 2f)),
                Back = C(0.30f, 0.32f, 0.34f), Flank = C(0.62f, 0.64f, 0.66f), Belly = C(0.92f, 0.44f, 0.24f), BellyStart = 0.66f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 12f, Base = dark, Ray = C(0.10f, 0.10f, 0.12f), Edge = C(0.30f, 0.32f, 0.34f) },
                EyeX = 77, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.80f, 0.60f, 0.30f),
                GillX = 70, MouthXStart = 83, MouthXEnd = 86, MouthYOffset = -2f, Seed = 767,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 40, XFront = 52, HeightRear = 3f, HeightFront = 8f, Base = dark, Ray = C(0.10f, 0.10f, 0.12f), Edge = C(0.30f, 0.32f, 0.34f) });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 24, HeightRear = 2f, HeightFront = 2f, Shape = FinShape.Rounded, Base = dark, Ray = dark, Edge = C(0.30f, 0.32f, 0.34f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 40, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = C(0.86f, 0.36f, 0.20f), Ray = C(0.60f, 0.20f, 0.10f), Edge = dark });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 54, XFront = 58, HeightRear = 1f, HeightFront = 5f, Base = C(0.90f, 0.40f, 0.22f), Ray = C(0.60f, 0.20f, 0.10f), Edge = C(0.96f, 0.60f, 0.40f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 68, BaseYOffset = -4f, Length = 7, Width = 2.5f, Slope = 0.2f, Base = C(0.90f, 0.46f, 0.26f), Ray = C(0.60f, 0.20f, 0.10f), Edge = C(0.96f, 0.66f, 0.46f) });
            // Gorge et ventre rouge orangé bien visibles.
            fish.BodyPatterns.Add((x, y, t, c) => t > 0.55f ? Color.Lerp(c, C(0.98f, 0.46f, 0.22f), Mathf.Clamp01((t - 0.55f) / 0.12f)) : c);
            fish.Overlays.Add((f, p) =>
            {
                for (int x = 0; x < f.Width; x++)
                {
                    for (int y = 0; y < f.Height; y++)
                    {
                        if (!f.InBody(x, y)) continue;
                        float top = f.CenterY + f.UpperAt(x), bottom = f.CenterY - f.LowerAt(x);
                        if ((top - y) / Mathf.Max(1f, top - bottom) > 0.66f) p[x, y] = Color.Lerp(p[x, y], C(0.96f, 0.48f, 0.24f), 0.45f);
                    }
                }
            });
            fish.Overlays.Add((f, p) =>
            {
                // Dents carrées presque humaines au bord des lèvres.
                int y = Mathf.RoundToInt(f.CenterY - 2f);
                foreach (int x in new[] { 83, 85 }) { PixelArt.Set(p, x, y + 1, C(0.96f, 0.94f, 0.86f)); PixelArt.Set(p, x, y - 1, C(0.96f, 0.94f, 0.86f)); }
            });
            return fish;
        }

        /// <summary>Galjoen : corps haut et trapu gris bronze presque noir, fines barres verticales plus sombres, petite tête à petite bouche, dorsale épineuse longue, queue légèrement fourchue.</summary>
        private static DetailedFish Galjoen()
        {
            var fin = C(0.18f, 0.18f, 0.16f);
            var fish = new DetailedFish
            {
                Width = 96, Height = 52, CenterY = 25f,
                Upper = V((14, 3.5f), (20, 6f), (30, 12f), (44, 16f), (58, 16.5f), (70, 14f), (78, 10.5f), (84, 7f), (88, 4f), (90, 1.5f), (91, 0f)),
                Lower = V((14, 3.5f), (20, 6f), (30, 11.5f), (44, 15f), (58, 15f), (70, 12.5f), (78, 9.5f), (84, 6.5f), (88, 3.5f), (91, 1.5f)),
                Back = C(0.20f, 0.20f, 0.18f), Flank = C(0.36f, 0.34f, 0.28f), Belly = C(0.52f, 0.50f, 0.42f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 2, XBase = 14, Span = 13f, Base = fin, Ray = C(0.10f, 0.10f, 0.08f), Edge = C(0.30f, 0.30f, 0.26f) },
                EyeX = 84, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.70f, 0.60f, 0.30f),
                GillX = 76, MouthXStart = 88, MouthXEnd = 91, MouthYOffset = -1.5f, Seed = 768,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 74, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.10f, 0.10f, 0.08f), Edge = C(0.30f, 0.30f, 0.26f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 40, HeightRear = 5f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.10f, 0.10f, 0.08f), Edge = C(0.30f, 0.30f, 0.26f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 62, XFront = 67, HeightRear = 1f, HeightFront = 5f, Base = fin, Ray = C(0.10f, 0.10f, 0.08f), Edge = C(0.30f, 0.30f, 0.26f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 72, BaseYOffset = -2f, Length = 8, Width = 2.5f, Slope = 0.2f, Base = C(0.40f, 0.38f, 0.32f), Ray = fin, Edge = C(0.56f, 0.54f, 0.46f) });
            fish.BodyPatterns.Add(VerticalBars(new[] { 26, 33, 40, 47, 54, 61, 68 }, 2, C(0.12f, 0.12f, 0.10f), 0.85f));
            return fish;
        }

        /// <summary>Hottentot : dorade trapue au dos bleu gris et aux flancs bronze, front arrondi, petite bouche, nageoires sombres, queue fourchue.</summary>
        private static DetailedFish Hottentot()
        {
            var fin = C(0.30f, 0.32f, 0.36f);
            var fish = new DetailedFish
            {
                Width = 92, Height = 46, CenterY = 22f,
                Upper = V((14, 3f), (20, 5f), (30, 10f), (44, 13.5f), (58, 14f), (70, 12f), (78, 9f), (83, 6f), (86, 3f), (88, 0.5f)),
                Lower = V((14, 3f), (20, 5f), (30, 9.5f), (44, 12.5f), (58, 12.5f), (70, 10.5f), (78, 8f), (84, 5f), (87, 2.5f), (88, 1.5f)),
                Back = C(0.32f, 0.38f, 0.46f), Flank = C(0.62f, 0.54f, 0.38f), Belly = C(0.82f, 0.76f, 0.62f), FlankStart = 0.35f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 13f, Base = fin, Ray = C(0.18f, 0.20f, 0.24f), Edge = C(0.44f, 0.46f, 0.50f) },
                EyeX = 80, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.80f, 0.70f, 0.40f),
                GillX = 72, MouthXStart = 85, MouthXEnd = 88, MouthYOffset = -1.5f, Seed = 769,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 70, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.18f, 0.20f, 0.24f), Edge = C(0.44f, 0.46f, 0.50f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 24, XFront = 38, HeightRear = 5f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.18f, 0.20f, 0.24f), Edge = C(0.44f, 0.46f, 0.50f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 60, XFront = 65, HeightRear = 1f, HeightFront = 5f, Base = fin, Ray = C(0.18f, 0.20f, 0.24f), Edge = C(0.44f, 0.46f, 0.50f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 70, BaseYOffset = -1f, Length = 10, Width = 2.5f, Slope = 0.25f, Base = C(0.56f, 0.50f, 0.38f), Ray = C(0.40f, 0.34f, 0.24f), Edge = C(0.72f, 0.66f, 0.52f) });
            return fish;
        }

        /// <summary>Mérou à taches orange : gros mérou gris brun semé de petites taches orange brun, cinq barres sombres obliques effacées, grande gueule, nageoires tachées, queue ronde.</summary>
        private static DetailedFish OrangeSpottedGrouper()
        {
            var fin = C(0.46f, 0.42f, 0.34f);
            var fish = new DetailedFish
            {
                Width = 110, Height = 50, CenterY = 24f,
                Upper = V((16, 4.5f), (22, 6.5f), (34, 10.5f), (50, 13.5f), (66, 14.5f), (80, 14f), (90, 12f), (98, 9f), (103, 6f), (106, 3f), (107, 0f)),
                Lower = V((16, 4.5f), (22, 6.5f), (34, 10f), (50, 12.5f), (66, 13f), (80, 12.5f), (90, 11f), (98, 8.5f), (103, 6f), (107, 3f)),
                Back = C(0.40f, 0.38f, 0.32f), Flank = C(0.56f, 0.54f, 0.46f), Belly = C(0.80f, 0.78f, 0.70f),
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 16, Span = 14f, Base = fin, Ray = C(0.30f, 0.26f, 0.20f), Edge = C(0.62f, 0.58f, 0.48f) },
                EyeX = 97, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.80f, 0.66f, 0.34f),
                GillX = 88, GillStrength = 0.45f, MouthXStart = 96, MouthXEnd = 107, MouthYOffset = -2f, Seed = 770,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 62, XFront = 88, HeightRear = 5f, HeightFront = 5f, Base = fin, Ray = C(0.30f, 0.26f, 0.20f), Edge = C(0.62f, 0.58f, 0.48f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 60, HeightRear = 7f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.30f, 0.26f, 0.20f), Edge = C(0.62f, 0.58f, 0.48f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 44, HeightRear = 7f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.30f, 0.26f, 0.20f), Edge = C(0.62f, 0.58f, 0.48f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 76, XFront = 82, HeightRear = 1f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.30f, 0.26f, 0.20f), Edge = C(0.62f, 0.58f, 0.48f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = -2f, Length = 10, Width = 3.5f, Slope = 0.15f, Base = fin, Ray = C(0.30f, 0.26f, 0.20f), Edge = C(0.62f, 0.58f, 0.48f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                float dy = y - 24f;
                foreach (float bx in new[] { 32f, 46f, 60f, 74f, 86f }) if (Mathf.Abs(x - (bx + dy * 0.3f)) < 3f && t < 0.8f) return Color.Lerp(c, C(0.22f, 0.20f, 0.16f), 0.4f);
                return c;
            });
            fish.Details.Add(RoundSpots(7701, 1600, 8f, C(0.80f, 0.44f, 0.18f)));
            return fish;
        }

        /// <summary>Sigan doré : ovale gris bleuté couvert de taches dorées serrées, grosse tache jaune sous l'arrière de la dorsale, petite bouche de lapin, nageoires épineuses.</summary>
        private static DetailedFish GoldenRabbitfish()
        {
            var fin = C(0.56f, 0.58f, 0.56f);
            var fish = new DetailedFish
            {
                Width = 90, Height = 48, CenterY = 23f,
                Upper = V((14, 3f), (20, 6f), (30, 12f), (44, 15f), (58, 15f), (68, 12.5f), (76, 9f), (81, 5.5f), (84, 2.5f), (85, 0.5f)),
                Lower = V((14, 3f), (20, 6f), (30, 11.5f), (44, 14f), (58, 14f), (68, 11.5f), (76, 8f), (81, 5f), (84, 2.5f), (85, 1.5f)),
                Back = C(0.46f, 0.52f, 0.58f), Flank = C(0.60f, 0.66f, 0.70f), Belly = C(0.80f, 0.82f, 0.80f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 14, Span = 11f, Base = fin, Ray = C(0.40f, 0.42f, 0.40f), Edge = C(0.76f, 0.78f, 0.76f) },
                EyeX = 77, EyeYOffset = 3.5f, EyeRadius = 2, Iris = C(0.80f, 0.70f, 0.30f),
                GillX = 0, MouthXStart = 83, MouthXEnd = 85, MouthYOffset = -1.5f, Seed = 771,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 70, HeightRear = 5f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.40f, 0.42f, 0.40f), Edge = C(0.76f, 0.78f, 0.76f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 20, XFront = 50, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.40f, 0.42f, 0.40f), Edge = C(0.76f, 0.78f, 0.76f), Spiny = true });
            fish.PectoralFins.Add(new Pectoral { BaseX = 68, BaseYOffset = -1f, Length = 6, Width = 2.5f, Slope = 0.2f, Base = C(0.80f, 0.80f, 0.70f), Ray = fin, Edge = C(0.92f, 0.92f, 0.84f) });
            fish.Details.Add(RoundSpots(7711, 2000, 5f, C(0.96f, 0.76f, 0.22f)));
            fish.Details.Add((f, p) =>
            {
                // Grosse tache jaune sous l'arrière de la dorsale.
                var c0 = new Vector2(26f, f.CenterY + f.UpperAt(26f) - 4f);
                for (int x = 22; x <= 30; x++) for (int y = Mathf.RoundToInt(c0.y) - 3; y <= Mathf.RoundToInt(c0.y) + 3; y++)
                    if (f.InBody(x, y) && Vector2.Distance(new Vector2(x, y), c0) < 3.2f) p[x, y] = C(0.98f, 0.86f, 0.20f);
            });
            return fish;
        }

        /// <summary>Rotengle : cyprin argenté doré au dos olive, nageoires rouge vif, dorsale reculée en arrière des pelviennes, œil à iris orange, bouche relevée.</summary>
        private static DetailedFish Rudd()
        {
            var red = C(0.90f, 0.24f, 0.16f);
            var fish = new DetailedFish
            {
                Width = 90, Height = 42, CenterY = 20f,
                Upper = V((14, 2.5f), (20, 4f), (30, 8.5f), (44, 11.5f), (56, 12f), (66, 10.5f), (74, 8f), (80, 5f), (84, 2.5f), (85, 0.5f)),
                Lower = V((14, 2.5f), (20, 4f), (30, 8.5f), (44, 11f), (56, 11f), (66, 9.5f), (74, 7f), (80, 4.5f), (84, 2.5f), (85, 1.5f)),
                Back = C(0.42f, 0.46f, 0.28f), Flank = C(0.86f, 0.80f, 0.56f), Belly = C(0.96f, 0.94f, 0.86f), FlankStart = 0.3f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 12f, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = C(0.98f, 0.50f, 0.40f) },
                EyeX = 77, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.96f, 0.50f, 0.16f),
                GillX = 70, MouthXStart = 82, MouthXEnd = 85, MouthYOffset = 0f, MouthSlope = -0.3f, Seed = 772,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 36, XFront = 46, HeightRear = 2f, HeightFront = 7f, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = C(0.98f, 0.50f, 0.40f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 36, HeightRear = 2f, HeightFront = 6f, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = C(0.98f, 0.50f, 0.40f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 50, XFront = 55, HeightRear = 1f, HeightFront = 6f, Base = red, Ray = C(0.66f, 0.14f, 0.08f), Edge = C(0.98f, 0.50f, 0.40f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 68, BaseYOffset = -3f, Length = 7, Width = 2f, Slope = 0.3f, Base = C(0.94f, 0.50f, 0.36f), Ray = red, Edge = C(1f, 0.70f, 0.60f) });
            return fish;
        }

        /// <summary>Vairon : petit poisson fuselé olive aux flancs dorés marqués d'une rangée de taches sombres, ventre rouge (mâle en frai), queue fourchue.</summary>
        private static DetailedFish Minnow()
        {
            var fin = C(0.60f, 0.58f, 0.40f);
            var fish = new DetailedFish
            {
                Width = 62, Height = 28, CenterY = 13.5f,
                Upper = V((10, 2f), (14, 3f), (22, 5f), (32, 6f), (42, 5.5f), (50, 4f), (55, 2.5f), (57, 1f), (58, 0f)),
                Lower = V((10, 2f), (14, 3f), (22, 4.5f), (32, 5.5f), (42, 5f), (50, 4f), (55, 2.5f), (58, 1f)),
                Back = C(0.36f, 0.40f, 0.24f), Flank = C(0.70f, 0.66f, 0.42f), Belly = C(0.90f, 0.30f, 0.20f), BellyStart = 0.7f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 10, Span = 8f, Base = fin, Ray = C(0.40f, 0.38f, 0.24f), Edge = C(0.76f, 0.74f, 0.56f) },
                EyeX = 52, EyeYOffset = 1.5f, EyeRadius = 1, Iris = C(0.80f, 0.70f, 0.40f),
                GillX = 47, MouthXStart = 55, MouthXEnd = 58, MouthYOffset = -1f, Seed = 773,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 32, HeightRear = 1f, HeightFront = 4f, Base = fin, Ray = C(0.40f, 0.38f, 0.24f), Edge = C(0.76f, 0.74f, 0.56f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 24, HeightRear = 1f, HeightFront = 3f, Base = fin, Ray = C(0.40f, 0.38f, 0.24f), Edge = C(0.76f, 0.74f, 0.56f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 32, XFront = 35, HeightRear = 1f, HeightFront = 3f, Base = C(0.90f, 0.40f, 0.30f), Ray = C(0.70f, 0.24f, 0.16f), Edge = C(0.96f, 0.60f, 0.50f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 45, BaseYOffset = -2f, Length = 4, Width = 1.5f, Slope = 0.2f, Base = C(0.90f, 0.40f, 0.30f), Ray = C(0.70f, 0.24f, 0.16f), Edge = C(0.96f, 0.60f, 0.50f) });
            fish.Details.Add((f, p) =>
            {
                // Rangée de taches sombres le long du flanc.
                for (int x = 14; x <= 46; x += 4)
                {
                    int y = Mathf.RoundToInt(f.CenterY + 0.5f);
                    for (int dx = 0; dx <= 1; dx++) for (int dy = 0; dy <= 1; dy++) if (f.InBody(x + dx, y + dy)) p[x + dx, y + dy] = C(0.18f, 0.20f, 0.12f);
                }
            });
            return fish;
        }

        /// <summary>
        /// Harengs et cousins : fuseau argenté sans ligne latérale, une seule dorsale au milieu du dos, queue fourchue,
        /// ventre en carène. 0 = hareng (dos bleu vert, mâchoire du bas relevée), 1 = pilchard (dos bleu, rangée de
        /// points noirs sur le flanc), 2 = anchois (petit, translucide, large bande argentée, museau qui dépasse).
        /// </summary>
        private static DetailedFish Clupeid(int kind)
        {
            Color back = kind == 0 ? C(0.16f, 0.36f, 0.40f) : kind == 1 ? C(0.14f, 0.26f, 0.48f) : C(0.66f, 0.72f, 0.70f);
            var fin = C(0.70f, 0.74f, 0.78f);
            bool anchovy = kind == 2;
            var fish = new DetailedFish
            {
                Width = anchovy ? 66 : 92, Height = anchovy ? 24 : 34, CenterY = anchovy ? 11.5f : 16f,
                Upper = anchovy ? V((10, 1.5f), (14, 2f), (22, 3.5f), (34, 4.5f), (46, 4.5f), (54, 3.5f), (59, 2.5f), (62, 1.5f), (63, 0f))
                                : V((14, 2f), (20, 3f), (30, 6f), (44, 8f), (58, 8.5f), (70, 7.5f), (78, 5.5f), (84, 3f), (87, 1f), (88, 0f)),
                Lower = anchovy ? V((10, 1.5f), (14, 2f), (22, 3.5f), (34, 4.5f), (46, 4.5f), (54, 3.5f), (59, 2.5f), (62, 1f))
                                : V((14, 2f), (20, 3f), (30, 6f), (44, 8.5f), (58, 9f), (70, 8f), (78, 6f), (84, 3.5f), (88, 1.5f)),
                Back = back, Flank = anchovy ? C(0.84f, 0.86f, 0.84f) : C(0.80f, 0.84f, 0.88f), Belly = C(0.96f, 0.96f, 0.97f), FlankStart = 0.32f, ScaleTexture = !anchovy,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = anchovy ? 10 : 14, Span = anchovy ? 7f : 11f, Base = fin, Ray = C(0.50f, 0.54f, 0.58f), Edge = C(0.40f, 0.44f, 0.50f) },
                EyeX = anchovy ? 56 : 80, EyeYOffset = 1f, EyeRadius = 2, Iris = C(0.80f, 0.82f, 0.84f),
                GillX = anchovy ? 50 : 74, MouthXStart = anchovy ? 52 : 82, MouthXEnd = anchovy ? 61 : 88, MouthYOffset = anchovy ? -1.5f : -0.5f, MouthSlope = kind == 0 ? -0.2f : 0f, Seed = 774 + kind,
            };
            int dx = anchovy ? 28 : 46;
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = dx, XFront = dx + (anchovy ? 6 : 10), HeightRear = 1f, HeightFront = anchovy ? 4f : 6f, Base = fin, Ray = C(0.50f, 0.54f, 0.58f), Edge = C(0.86f, 0.88f, 0.90f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = anchovy ? 16 : 22, XFront = anchovy ? 24 : 32, HeightRear = 1f, HeightFront = anchovy ? 2.5f : 4f, Base = fin, Ray = C(0.50f, 0.54f, 0.58f), Edge = C(0.86f, 0.88f, 0.90f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = anchovy ? 48 : 72, BaseYOffset = -2f, Length = anchovy ? 4 : 6, Width = 1.5f, Slope = 0.2f, Base = fin, Ray = C(0.50f, 0.54f, 0.58f), Edge = C(0.86f, 0.88f, 0.90f) });
            if (anchovy)
            {
                // Large bande argentée brillante le long du flanc.
                fish.BodyPatterns.Add((x, y, t, c) => t > 0.36f && t < 0.56f && x > 12 && x < 52 ? C(0.96f, 0.97f, 1f) : c);
            }
            else if (kind == 1)
            {
                fish.Details.Add((f, p) =>
                {
                    for (int x = 30; x <= 70; x += 5)
                    {
                        int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x) * 0.3f);
                        if (f.InBody(x, y)) p[x, y] = C(0.08f, 0.10f, 0.14f);
                        if (f.InBody(x + 1, y)) p[x + 1, y] = C(0.08f, 0.10f, 0.14f);
                    }
                });
            }

            return fish;
        }

        /// <summary>Grondeur à trois lignes (d'après photo) : fuseau argenté au dos olive, trois larges bandes brun noir le long du corps séparées de lignes claires, œil cerclé de jaune, dorsale olive jaunâtre, ventrales jaunes, queue grise fourchue.</summary>
        private static DetailedFish ThreeLineGrunt()
        {
            var fin = C(0.40f, 0.42f, 0.44f);
            var yellow = C(0.86f, 0.80f, 0.36f);
            var fish = new DetailedFish
            {
                Width = 96, Height = 40, CenterY = 19f,
                Upper = V((14, 2.5f), (20, 4f), (30, 8f), (44, 10.5f), (58, 11f), (70, 10f), (80, 7.5f), (86, 5f), (90, 2.5f), (91, 0.5f)),
                Lower = V((14, 2.5f), (20, 4f), (30, 7.5f), (44, 9.5f), (58, 10f), (70, 9f), (80, 6.5f), (86, 4.5f), (90, 2.5f), (91, 1.5f)),
                Back = C(0.40f, 0.46f, 0.30f), Flank = C(0.86f, 0.88f, 0.88f), Belly = C(0.96f, 0.96f, 0.96f), FlankStart = 0.15f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 12f, Base = fin, Ray = C(0.26f, 0.28f, 0.30f), Edge = C(0.30f, 0.32f, 0.34f) },
                EyeX = 84, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.96f, 0.84f, 0.30f),
                GillX = 76, MouthXStart = 87, MouthXEnd = 91, MouthYOffset = -1.5f, Seed = 777,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 72, HeightRear = 4f, HeightFront = 5f, Shape = FinShape.Rounded, Base = C(0.60f, 0.60f, 0.36f), Ray = C(0.40f, 0.40f, 0.22f), Edge = yellow, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 38, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = C(0.80f, 0.80f, 0.70f), Ray = C(0.60f, 0.60f, 0.50f), Edge = C(0.92f, 0.92f, 0.84f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 62, XFront = 66, HeightRear = 1f, HeightFront = 5f, Base = yellow, Ray = C(0.66f, 0.60f, 0.20f), Edge = C(0.96f, 0.92f, 0.60f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 74, BaseYOffset = -2f, Length = 7, Width = 2f, Slope = 0.2f, Base = C(0.86f, 0.86f, 0.80f), Ray = C(0.66f, 0.66f, 0.60f), Edge = C(0.96f, 0.96f, 0.92f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x < 16 || x > 86) return c;
                foreach (float s in new[] { 0.16f, 0.34f, 0.52f })
                {
                    if (Mathf.Abs(t - s) < 0.055f) return C(0.24f, 0.22f, 0.16f);   // bande brun noir
                    if (Mathf.Abs(t - s - 0.09f) < 0.025f) return C(0.94f, 0.94f, 0.84f);   // ligne claire
                }

                return c;
            });
            return fish;
        }

        /// <summary>Cohana doré : fuseau rose saumon aux bandes jaune d'or le long du flanc, ventre blanc nacré, queue fourchue jaune au lobe du haut prolongé d'un filament.</summary>
        private static DetailedFish ThreadfinBream()
        {
            var pink = C(0.94f, 0.56f, 0.56f);
            var yellow = C(0.98f, 0.82f, 0.22f);
            var fish = new DetailedFish
            {
                Width = 96, Height = 42, CenterY = 20f,
                Upper = V((14, 2.5f), (20, 4f), (30, 8f), (44, 10.5f), (58, 11f), (70, 10f), (80, 7.5f), (86, 5f), (90, 2.5f), (91, 0.5f)),
                Lower = V((14, 2.5f), (20, 4f), (30, 7.5f), (44, 9.5f), (58, 10f), (70, 9f), (80, 6.5f), (86, 4.5f), (90, 2.5f), (91, 1.5f)),
                Back = C(0.88f, 0.46f, 0.48f), Flank = pink, Belly = C(0.98f, 0.94f, 0.94f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 12f, Base = yellow, Ray = C(0.84f, 0.64f, 0.10f), Edge = C(1f, 0.90f, 0.50f) },
                EyeX = 83, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.90f, 0.70f, 0.36f),
                GillX = 76, MouthXStart = 87, MouthXEnd = 91, MouthYOffset = -1.5f, Seed = 778,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 72, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = C(0.96f, 0.80f, 0.76f), Ray = pink, Edge = yellow });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 40, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = C(0.96f, 0.86f, 0.80f), Ray = pink, Edge = yellow });
            fish.PectoralFins.Add(new Pectoral { BaseX = 74, BaseYOffset = -2f, Length = 8, Width = 2f, Slope = 0.2f, Base = C(0.96f, 0.76f, 0.74f), Ray = pink, Edge = C(1f, 0.90f, 0.88f) });
            fish.BodyPatterns.Add(Lines(new[] { 0.30f, 0.46f, 0.60f }, yellow, 0.9f, 16, 82));
            fish.Overlays.Add((f, p) =>
            {
                // Le filament du lobe du haut de la queue.
                for (int k = 0; k < 6; k++) PixelArt.Set(p, Mathf.Max(0, 1 - k / 3), Mathf.RoundToInt(f.CenterY + 12f + k), yellow);
            });
            return fish;
        }

        /// <summary>
        /// Vivaneau bossu : silhouette relevée sur photo avec <see cref="PhotoSilhouette"/> (dos en arc jusqu'à la bosse
        /// derrière la tête, front arrondi qui descend vers un museau pointu placé haut, ventre presque droit, pédoncule
        /// bas et grande queue fourchue) ; corps argenté verdâtre, visage saumon, gros œil cerclé d'or, nageoires rouge
        /// orangé, dorsale et queue bordeaux bordées de blanc.
        /// </summary>
        private static DetailedFish HumpbackSnapper()
        {
            var orange = C(0.94f, 0.40f, 0.24f);
            var maroon = C(0.52f, 0.14f, 0.14f);
            var fish = new DetailedFish
            {
                Width = 114, Height = 56, CenterY = 26f, LowerCanRise = true,
                Upper = V((24, 4f), (28, 5.6f), (32, 7.6f), (36, 9.5f), (40, 12f), (44, 14.4f), (50, 17.3f), (56, 19.8f), (60, 21.4f), (66, 23.4f), (70, 24.4f), (76, 25f), (80, 25f), (84, 24.5f), (88, 23.7f), (92, 21.8f), (96, 18.8f), (100, 16f), (104, 13f), (106, 12f), (108, 11f), (110, 9.8f), (111, 9f)),
                Lower = V((24, 4f), (28, 5.6f), (32, 7.6f), (36, 9.3f), (40, 9.8f), (44, 10f), (50, 10.1f), (56, 9.7f), (60, 9.6f), (66, 9.4f), (70, 9.1f), (76, 8.6f), (80, 8.2f), (84, 6.6f), (88, 5.4f), (92, 3.9f), (96, 2.4f), (100, 0.9f), (104, -1.1f), (106, -1.8f), (108, -2.7f), (110, -3.7f), (111, -4.5f)),
                Back = C(0.66f, 0.68f, 0.52f), Flank = C(0.84f, 0.84f, 0.74f), Belly = C(0.94f, 0.88f, 0.86f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 26, Span = 14f, Base = maroon, Ray = C(0.36f, 0.08f, 0.08f), Edge = C(0.98f, 0.92f, 0.90f) },
                EyeX = 97, EyeYOffset = 10.7f, EyeRadius = 3, Iris = C(0.96f, 0.74f, 0.20f),
                GillX = 84, GillTint = C(0.96f, 0.70f, 0.20f), MouthXStart = 104, MouthXEnd = 111, MouthYOffset = 2.6f, MouthSlope = -0.45f, Seed = 779,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 34, XFront = 84, HeightRear = 3f, HeightFront = 2.5f, Base = maroon, Ray = C(0.36f, 0.08f, 0.08f), Edge = C(0.98f, 0.92f, 0.90f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 33, XFront = 50, HeightRear = 4f, HeightFront = 3f, Shape = FinShape.Rounded, Base = orange, Ray = C(0.70f, 0.24f, 0.12f), Edge = C(1f, 0.70f, 0.56f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 64, XFront = 76, HeightRear = 1f, HeightFront = 8f, Shape = FinShape.Falcate, Base = orange, Ray = C(0.70f, 0.24f, 0.12f), Edge = C(1f, 0.70f, 0.56f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 82, BaseYOffset = 3f, Length = 20, Width = 3.5f, Slope = -0.25f, Base = orange, Ray = C(0.70f, 0.24f, 0.12f), Edge = C(1f, 0.70f, 0.56f) });
            // Visage saumon.
            fish.BodyPatterns.Add((x, y, t, c) => x > 86 ? Color.Lerp(c, C(0.96f, 0.72f, 0.58f), Mathf.Clamp01((x - 86f) / 6f) * 0.8f) : c);
            return fish;
        }

        /// <summary>Pagre jaune (d'après photo) : corps de vivaneau argenté, dos gris jaunâtre barré de fines bandes claires, toutes les nageoires jaune vif, tête pointue à lèvres épaisses, œil jaune orangé.</summary>
        private static DetailedFish YellowfinSeabream()
        {
            var yellow = C(0.98f, 0.84f, 0.16f);
            var yellowRay = C(0.80f, 0.62f, 0.06f);
            var fish = new DetailedFish
            {
                Width = 108, Height = 50, CenterY = 19f, LowerCanRise = true,
                Upper = V((17, 3f), (20, 3.6f), (22, 4.2f), (33, 8.5f), (43, 13.8f), (54, 19.1f), (65, 22.8f), (74, 24f), (82, 22.3f), (91, 17f), (97, 11.7f), (101, 7.4f), (103, 4.2f), (104, 2.5f)),
                Lower = V((17, 4.2f), (20, 5f), (22, 6.4f), (33, 8.5f), (43, 9.6f), (54, 10f), (65, 10f), (74, 9.6f), (82, 7.9f), (91, 5.4f), (97, 2.8f), (101, 0.7f), (103, -0.6f), (104, -1.5f)),
                Back = C(0.70f, 0.70f, 0.60f), Flank = C(0.88f, 0.88f, 0.86f), Belly = C(0.96f, 0.96f, 0.95f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 18, Span = 12.5f, Base = yellow, Ray = yellowRay, Edge = C(1f, 0.92f, 0.50f) },
                EyeX = 86, EyeYOffset = 10.5f, EyeRadius = 2, Iris = C(0.96f, 0.62f, 0.14f),
                GillX = 77, MouthXStart = 95, MouthXEnd = 103, MouthYOffset = 2.5f, MouthSlope = 0f, Seed = 780,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 65, XFront = 90, HeightRear = 4f, HeightFront = 4f, Base = C(0.92f, 0.86f, 0.50f), Ray = C(0.70f, 0.64f, 0.30f), Edge = yellow, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 29, XFront = 64, HeightRear = 6f, HeightFront = 5f, Shape = FinShape.Rounded, Base = yellow, Ray = yellowRay, Edge = C(1f, 0.92f, 0.50f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 29, XFront = 40, HeightRear = 7f, HeightFront = 4f, Shape = FinShape.Rounded, Base = yellow, Ray = yellowRay, Edge = C(1f, 0.92f, 0.50f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 56, XFront = 68, HeightRear = 1f, HeightFront = 6f, Base = yellow, Ray = yellowRay, Edge = C(1f, 0.92f, 0.50f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 72, BaseYOffset = 2f, Length = 9, Width = 2.5f, Slope = 0.2f, Base = C(0.96f, 0.90f, 0.60f), Ray = C(0.80f, 0.74f, 0.40f), Edge = C(1f, 0.96f, 0.76f) });
            // Fines bandes claires verticales sur le haut du corps.
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.5f && x > 32 && x < 86 && Mathf.Repeat(x, 6f) < 1.4f ? Color.Lerp(c, C(0.98f, 0.98f, 0.94f), 0.7f) : c);
            fish.Details.Add((f, p) =>
            {
                // Lèvres épaisses claires.
                for (int x = 96; x <= 103; x++) PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + 1.5f), C(0.92f, 0.88f, 0.80f));
            });
            return fish;
        }

        /// <summary>
        /// Courbines (maigres) : long corps au dos arqué, tête en pente à bouche terminale, dorsale épineuse courte collée à
        /// une longue dorsale molle, queue en losange. Jaune : dos gris doré, ventre et nageoires jaune d'or. Benguela : bronze
        /// argenté, nageoires grises, ligne latérale marquée qui file jusque dans la queue.
        /// </summary>
        private static DetailedFish Croaker(bool yellowOne)
        {
            Color fin = yellowOne ? C(0.94f, 0.76f, 0.20f) : C(0.54f, 0.50f, 0.42f);
            var fish = new DetailedFish
            {
                Width = 110, Height = 42, CenterY = 20f,
                Upper = V((14, 2.5f), (20, 4f), (32, 7.5f), (48, 10.5f), (64, 11.5f), (78, 11f), (88, 9f), (96, 6.5f), (101, 4f), (104, 1.5f), (105, 0f)),
                Lower = V((14, 2.5f), (20, 4f), (32, 7f), (48, 9f), (64, 9.5f), (78, 9f), (88, 8f), (96, 6f), (101, 4f), (105, 1.5f)),
                Back = yellowOne ? C(0.58f, 0.54f, 0.36f) : C(0.48f, 0.44f, 0.34f),
                Flank = yellowOne ? C(0.86f, 0.76f, 0.40f) : C(0.78f, 0.74f, 0.64f),
                Belly = yellowOne ? C(0.98f, 0.84f, 0.30f) : C(0.94f, 0.92f, 0.88f),
                Caudal = new Tail { Shape = TailShape.Round, XTip = 1, XBase = 14, Span = 10f, Base = fin, Ray = C(fin.r * 0.7f, fin.g * 0.7f, fin.b * 0.7f), Edge = C(fin.r * 0.6f, fin.g * 0.6f, fin.b * 0.6f) },
                EyeX = 96, EyeYOffset = 2.5f, EyeRadius = 2, Iris = C(0.80f, 0.70f, 0.40f),
                GillX = 88, MouthXStart = 99, MouthXEnd = 105, MouthYOffset = -1f, Seed = yellowOne ? 781 : 782,
            };
            Color ray = C(fin.r * 0.7f, fin.g * 0.7f, fin.b * 0.7f), edge = C(Mathf.Min(1f, fin.r * 1.15f), Mathf.Min(1f, fin.g * 1.15f), Mathf.Min(1f, fin.b * 1.15f));
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 72, XFront = 86, HeightRear = 3f, HeightFront = 7f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 71, HeightRear = 3f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 34, HeightRear = 2f, HeightFront = 5f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 74, XFront = 80, HeightRear = 1f, HeightFront = 5f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = -1f, Length = 9, Width = 2.5f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.Details.Add((f, p) =>
            {
                // Ligne latérale arquée qui file jusque dans la queue.
                for (int x = 6; x <= 90; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY + (x > 14 ? f.UpperAt(x) * 0.4f : 0f));
                    if (PixelArt.IsFilled(p, x, y)) p[x, y] = Color.Lerp(p[x, y], yellowOne ? C(0.60f, 0.50f, 0.20f) : C(0.34f, 0.30f, 0.24f), 0.6f);
                }
            });
            return fish;
        }

        /// <summary>Mulet cabot : torpille gris argenté à fines rayures sombres longitudinales, tête large et plate au museau court, paupière grasse, deux dorsales très écartées, queue fourchue.</summary>
        private static DetailedFish Mullet()
        {
            var fin = C(0.50f, 0.54f, 0.58f);
            var fish = new DetailedFish
            {
                Width = 104, Height = 38, CenterY = 18f,
                Upper = V((14, 2.5f), (20, 4f), (32, 7f), (48, 9f), (64, 9.5f), (78, 9f), (88, 8f), (94, 6.5f), (98, 4.5f), (100, 2f), (101, 0f)),
                Lower = V((14, 2.5f), (20, 4f), (32, 7f), (48, 9f), (64, 9.5f), (78, 9f), (88, 8f), (94, 6f), (98, 4f), (101, 1.5f)),
                Back = C(0.36f, 0.42f, 0.48f), Flank = C(0.74f, 0.78f, 0.82f), Belly = C(0.94f, 0.95f, 0.96f), FlankStart = 0.3f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 12f, Base = fin, Ray = C(0.34f, 0.38f, 0.42f), Edge = C(0.30f, 0.34f, 0.38f) },
                EyeX = 94, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.80f, 0.80f, 0.74f),
                GillX = 86, MouthXStart = 98, MouthXEnd = 101, MouthYOffset = -1.5f, Seed = 783,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 56, XFront = 62, HeightRear = 1f, HeightFront = 5f, Base = fin, Ray = C(0.34f, 0.38f, 0.42f), Edge = C(0.66f, 0.70f, 0.74f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 36, HeightRear = 1f, HeightFront = 5f, Base = fin, Ray = C(0.34f, 0.38f, 0.42f), Edge = C(0.66f, 0.70f, 0.74f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 38, HeightRear = 1f, HeightFront = 5f, Base = C(0.80f, 0.82f, 0.84f), Ray = C(0.60f, 0.62f, 0.66f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 62, XFront = 66, HeightRear = 1f, HeightFront = 4f, Base = C(0.80f, 0.82f, 0.84f), Ray = C(0.60f, 0.62f, 0.66f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = 3f, Length = 7, Width = 2f, Slope = 0.2f, Base = fin, Ray = C(0.34f, 0.38f, 0.42f), Edge = C(0.66f, 0.70f, 0.74f) });
            fish.BodyPatterns.Add(Lines(new[] { 0.14f, 0.26f, 0.38f, 0.50f, 0.62f }, C(0.30f, 0.36f, 0.42f), 0.5f, 18, 86));
            return fish;
        }

        /// <summary>Merlu du Cap : long poisson gris argenté au dos ardoise, grand œil, grande gueule aux dents fines, courte première dorsale et longue deuxième, longue anale, queue carrée.</summary>
        private static DetailedFish Hake()
        {
            var fin = C(0.46f, 0.50f, 0.54f);
            var fish = new DetailedFish
            {
                Width = 114, Height = 38, CenterY = 18f,
                Upper = V((14, 2f), (20, 3f), (34, 5.5f), (54, 7.5f), (74, 8.5f), (88, 8.5f), (98, 7f), (104, 5f), (108, 3f), (110, 1f), (111, 0f)),
                Lower = V((14, 2f), (20, 3f), (34, 5.5f), (54, 7f), (74, 8f), (88, 8f), (98, 7f), (104, 5.5f), (108, 4f), (111, 2.5f)),
                Back = C(0.34f, 0.38f, 0.44f), Flank = C(0.74f, 0.76f, 0.80f), Belly = C(0.94f, 0.94f, 0.95f), FlankStart = 0.3f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 2, XBase = 14, Span = 9f, Base = fin, Ray = C(0.30f, 0.34f, 0.38f), Edge = C(0.22f, 0.24f, 0.28f) },
                EyeX = 101, EyeYOffset = 2.5f, EyeRadius = 3, Iris = C(0.80f, 0.78f, 0.60f),
                GillX = 92, MouthXStart = 99, MouthXEnd = 111, MouthYOffset = -1.5f, Seed = 784,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 82, XFront = 90, HeightRear = 2f, HeightFront = 7f, Base = fin, Ray = C(0.30f, 0.34f, 0.38f), Edge = C(0.62f, 0.66f, 0.70f) });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 18, XFront = 78, HeightRear = 3f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.30f, 0.34f, 0.38f), Edge = C(0.62f, 0.66f, 0.70f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 18, XFront = 66, HeightRear = 3f, HeightFront = 3f, Shape = FinShape.Rounded, Base = C(0.80f, 0.82f, 0.84f), Ray = C(0.60f, 0.62f, 0.66f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 88, XFront = 92, HeightRear = 1f, HeightFront = 4f, Base = C(0.80f, 0.82f, 0.84f), Ray = C(0.60f, 0.62f, 0.66f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 88, BaseYOffset = 0f, Length = 10, Width = 2f, Slope = 0.25f, Base = fin, Ray = C(0.30f, 0.34f, 0.38f), Edge = C(0.62f, 0.66f, 0.70f) });
            return fish;
        }

        /// <summary>Tassergal (d'après photo) : fuseau argenté au dos gris bleu vert, grosse tête à grand œil et mâchoire du bas en avant, épines de la première dorsale séparées, deuxième dorsale et anale en triangle reculées, tache noire à la base de la pectorale, pédoncule fin et queue fourchue sombre.</summary>
        private static DetailedFish Bluefish()
        {
            var fin = C(0.62f, 0.72f, 0.74f);
            var dark = C(0.20f, 0.22f, 0.24f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 46, CenterY = 22f,
                Upper = V((18, 2f), (21, 2.4f), (24, 3f), (30, 4.5f), (40, 7.5f), (50, 9.5f), (60, 11f), (70, 11.5f), (80, 11f), (88, 10f), (94, 8.5f), (100, 6.5f), (104, 4.5f), (107, 2.5f), (108, 1f)),
                Lower = V((18, 2f), (21, 2.4f), (24, 3f), (30, 4.5f), (40, 7.5f), (50, 9.5f), (60, 10.5f), (70, 11f), (80, 11f), (88, 10.5f), (94, 9.5f), (100, 7.5f), (104, 5.5f), (107, 3.5f), (109, 2f)),
                Back = C(0.42f, 0.56f, 0.60f), Flank = C(0.80f, 0.84f, 0.86f), Belly = C(0.94f, 0.95f, 0.96f), FlankStart = 0.32f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 19, Span = 14f, Base = dark, Ray = C(0.10f, 0.12f, 0.14f), Edge = C(0.30f, 0.32f, 0.34f) },
                EyeX = 99, EyeYOffset = 3f, EyeRadius = 3, Iris = C(0.86f, 0.82f, 0.60f),
                GillX = 90, MouthXStart = 97, MouthXEnd = 109, MouthYOffset = -1.5f, Seed = 785,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 38, XFront = 54, HeightRear = 2f, HeightFront = 10f, Base = fin, Ray = C(0.44f, 0.54f, 0.56f), Edge = C(0.84f, 0.90f, 0.92f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 38, XFront = 56, HeightRear = 2f, HeightFront = 8f, Base = fin, Ray = C(0.44f, 0.54f, 0.56f), Edge = C(0.84f, 0.90f, 0.92f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 80, XFront = 84, HeightRear = 1f, HeightFront = 5f, Base = fin, Ray = C(0.44f, 0.54f, 0.56f), Edge = C(0.84f, 0.90f, 0.92f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 86, BaseYOffset = -1f, Length = 11, Width = 2.5f, Slope = 0.15f, Base = C(0.66f, 0.70f, 0.70f), Ray = C(0.44f, 0.48f, 0.50f), Edge = C(0.84f, 0.88f, 0.88f) });
            fish.Details.Add((f, p) =>
            {
                // Tache noire à la base de la pectorale.
                for (int x = 85; x <= 87; x++) for (int y = Mathf.RoundToInt(f.CenterY - 2f); y <= Mathf.RoundToInt(f.CenterY); y++) if (f.InBody(x, y)) p[x, y] = C(0.08f, 0.08f, 0.10f);
            });
            fish.Overlays.Add((f, p) =>
            {
                // Épines de la première dorsale, fines et séparées, couchées vers l'arrière.
                for (int x = 64; x <= 82; x += 3)
                {
                    int y = Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1;
                    for (int k = 0; k < 4; k++) PixelArt.Set(p, x - k / 2, y + k, C(0.36f, 0.42f, 0.44f));
                }
            });
            return fish;
        }
        /// <summary>Courbine du Benguela (silhouette relevée sur photo) : long corps gris argenté au dos arqué, dorsale épineuse puis longue dorsale molle grises, queue carrée sombre, tête en pente au museau pointu, ligne latérale qui file dans la queue.</summary>
        private static DetailedFish BenguelaKob()
        {
            var fin = C(0.54f, 0.52f, 0.48f);
            var ray = C(0.36f, 0.34f, 0.30f);
            var edge = C(0.66f, 0.64f, 0.58f);
            var fish = new DetailedFish
            {
                Width = 112, Height = 46, CenterY = 22f,
                Upper = V((14, 3.2f), (17, 4.2f), (20, 5.6f), (26, 7f), (30, 8f), (40, 10.5f), (50, 12.5f), (60, 14.5f), (70, 15.8f), (80, 16f), (84, 15.1f), (88, 14f), (92, 12.6f), (96, 10.8f), (100, 8.3f), (104, 6.1f), (108, 4f), (109, 3f)),
                Lower = V((14, 3f), (17, 4f), (20, 5.2f), (26, 5.8f), (30, 7.5f), (34, 8.5f), (40, 9.5f), (46, 9.8f), (50, 9.9f), (56, 10.6f), (60, 11f), (70, 11f), (80, 11f), (84, 11f), (88, 10.6f), (92, 9.9f), (96, 8.9f), (100, 7.8f), (104, 6f), (108, 3.9f), (109, 3f)),
                Back = C(0.50f, 0.52f, 0.52f), Flank = C(0.74f, 0.76f, 0.76f), Belly = C(0.92f, 0.92f, 0.92f),
                Caudal = new Tail { Shape = TailShape.Truncate, XTip = 1, XBase = 15, Span = 9.5f, Base = C(0.26f, 0.26f, 0.26f), Ray = C(0.14f, 0.14f, 0.14f), Edge = C(0.20f, 0.20f, 0.20f) },
                EyeX = 100, EyeYOffset = 4f, EyeRadius = 2, Iris = C(0.80f, 0.76f, 0.60f),
                GillX = 90, MouthXStart = 104, MouthXEnd = 109, MouthYOffset = -1f, Seed = 782,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 64, XFront = 80, HeightRear = 3f, HeightFront = 7f, Base = fin, Ray = ray, Edge = edge, Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 24, XFront = 62, HeightRear = 4f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 40, HeightRear = 2f, HeightFront = 6f, Base = fin, Ray = ray, Edge = edge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 70, XFront = 78, HeightRear = 1f, HeightFront = 7f, Base = fin, Ray = ray, Edge = edge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = -1f, Length = 9, Width = 2.5f, Slope = 0.2f, Base = fin, Ray = ray, Edge = edge });
            fish.Details.Add((f, p) =>
            {
                for (int x = 8; x <= 90; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY + (x > 20 ? f.UpperAt(x) * 0.35f : 1f));
                    if (PixelArt.IsFilled(p, x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.36f, 0.36f, 0.34f), 0.6f);
                }
            });
            return fish;
        }


        /// <summary>Sériole chicard : grande torpille au dos bleu vert et au ventre argenté, bande jaune bronze le long du flanc, trait sombre à travers l'œil, queue jaune fourchue.</summary>
        private static DetailedFish Yellowtail()
        {
            var yellow = C(0.96f, 0.80f, 0.20f);
            var fish = new DetailedFish
            {
                Width = 118, Height = 44, CenterY = 21f,
                Upper = V((16, 2f), (22, 3f), (34, 7.5f), (52, 11f), (68, 11.5f), (82, 10.5f), (94, 8.5f), (102, 6f), (108, 3.5f), (111, 1f), (112, 0f)),
                Lower = V((16, 2f), (22, 3f), (34, 7.5f), (52, 10.5f), (68, 11f), (82, 10f), (94, 8f), (102, 6f), (108, 4f), (112, 2f)),
                Back = C(0.18f, 0.38f, 0.44f), Flank = C(0.76f, 0.82f, 0.86f), Belly = C(0.95f, 0.96f, 0.96f), FlankStart = 0.32f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 16, Span = 16f, Base = yellow, Ray = C(0.80f, 0.60f, 0.08f), Edge = C(0.90f, 0.70f, 0.14f) },
                EyeX = 102, EyeYOffset = 2f, EyeRadius = 2, Iris = C(0.80f, 0.76f, 0.56f),
                GillX = 93, MouthXStart = 105, MouthXEnd = 112, MouthYOffset = -1f, Seed = 786,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 76, XFront = 86, HeightRear = 1.5f, HeightFront = 4f, Base = C(0.30f, 0.44f, 0.46f), Ray = C(0.18f, 0.28f, 0.30f), Edge = C(0.56f, 0.66f, 0.68f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 28, XFront = 72, HeightRear = 2f, HeightFront = 7f, Base = C(0.30f, 0.44f, 0.46f), Ray = C(0.18f, 0.28f, 0.30f), Edge = yellow });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 28, XFront = 56, HeightRear = 2f, HeightFront = 6f, Base = C(0.84f, 0.80f, 0.60f), Ray = C(0.66f, 0.60f, 0.36f), Edge = yellow });
            fish.PectoralFins.Add(new Pectoral { BaseX = 90, BaseYOffset = 0f, Length = 9, Width = 2f, Slope = 0.2f, Base = C(0.86f, 0.80f, 0.56f), Ray = C(0.66f, 0.60f, 0.36f), Edge = yellow });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (t > 0.36f && t < 0.44f && x < 104) return Color.Lerp(c, C(0.92f, 0.76f, 0.30f), 0.8f);   // bande jaune bronze
                return c;
            });
            fish.Details.Add((f, p) =>
            {
                // Trait sombre en biais à travers l'œil.
                for (int x = 96; x <= 108; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY + 5f - (x - 96) * 0.45f);
                    if (f.InBody(x, y) && Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) > 2.2f) p[x, y] = Color.Lerp(p[x, y], C(0.16f, 0.22f, 0.24f), 0.7f);
                }
            });
            return fish;
        }

        /// <summary>Chinchard du Cap : fuseau au dos bleu gris et aux flancs argentés, rangée d'écussons osseux le long de la ligne latérale qui plonge au milieu, grand œil, tache noire au bord de l'ouïe, queue fourchue.</summary>
        private static DetailedFish HorseMackerel()
        {
            var fin = C(0.56f, 0.62f, 0.66f);
            var fish = new DetailedFish
            {
                Width = 98, Height = 38, CenterY = 18f,
                Upper = V((14, 1.8f), (20, 2.8f), (30, 6f), (44, 8.5f), (58, 9f), (70, 8.5f), (80, 7f), (87, 5f), (92, 2.5f), (94, 0.5f)),
                Lower = V((14, 1.8f), (20, 2.8f), (30, 6f), (44, 8f), (58, 8.5f), (70, 8f), (80, 6.5f), (87, 4.5f), (92, 2.5f), (94, 1.5f)),
                Back = C(0.30f, 0.40f, 0.50f), Flank = C(0.80f, 0.84f, 0.88f), Belly = C(0.95f, 0.96f, 0.96f), FlankStart = 0.3f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 14, Span = 12f, Base = fin, Ray = C(0.36f, 0.42f, 0.46f), Edge = C(0.30f, 0.36f, 0.40f) },
                EyeX = 86, EyeYOffset = 1.5f, EyeRadius = 3, Iris = C(0.80f, 0.80f, 0.76f),
                GillX = 78, MouthXStart = 89, MouthXEnd = 94, MouthYOffset = -1f, MouthSlope = -0.15f, Seed = 787,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 62, XFront = 72, HeightRear = 2f, HeightFront = 6f, Base = fin, Ray = C(0.36f, 0.42f, 0.46f), Edge = C(0.76f, 0.80f, 0.84f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 60, HeightRear = 2f, HeightFront = 4f, Base = fin, Ray = C(0.36f, 0.42f, 0.46f), Edge = C(0.76f, 0.80f, 0.84f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 52, HeightRear = 2f, HeightFront = 4f, Base = C(0.82f, 0.84f, 0.86f), Ray = C(0.62f, 0.64f, 0.66f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 76, BaseYOffset = 0f, Length = 12, Width = 1.8f, Slope = 0.2f, Base = fin, Ray = C(0.36f, 0.42f, 0.46f), Edge = C(0.76f, 0.80f, 0.84f) });
            fish.Details.Add((f, p) =>
            {
                // Écussons le long de la ligne latérale, qui plonge au milieu du corps.
                for (int x = 16; x <= 80; x++)
                {
                    float k = Mathf.InverseLerp(64f, 50f, x);
                    int y = Mathf.RoundToInt(f.CenterY + Mathf.Lerp(f.UpperAt(x) * 0.55f, 0f, k));
                    if (!f.InBody(x, y)) continue;
                    p[x, y] = x % 2 == 0 ? C(0.40f, 0.46f, 0.52f) : C(0.92f, 0.94f, 0.96f);
                }

                // Tache noire au bord de l'ouïe.
                PixelArt.Set(p, 78, Mathf.RoundToInt(f.CenterY + 4f), C(0.08f, 0.08f, 0.10f));
                PixelArt.Set(p, 79, Mathf.RoundToInt(f.CenterY + 4f), C(0.08f, 0.08f, 0.10f));
            });
            return fish;
        }

        /// <summary>Steenbras de Namibie : dorade allongée argent bronzé barrée de bandes sombres effacées, long museau pointu au front en pente, dorsale épineuse, queue fourchue.</summary>
        private static DetailedFish Steenbras()
        {
            var fin = C(0.56f, 0.54f, 0.48f);
            var fish = new DetailedFish
            {
                Width = 108, Height = 44, CenterY = 21f,
                Upper = V((14, 2f), (17, 3f), (20, 4f), (30, 8.5f), (44, 12f), (58, 13f), (70, 12f), (80, 10f), (88, 7.5f), (95, 5f), (100, 3f), (103, 1f)),
                Lower = V((14, 2f), (17, 3f), (20, 4f), (30, 8f), (44, 11f), (58, 11.5f), (70, 10.5f), (80, 8.5f), (88, 6.5f), (95, 4.5f), (100, 3f), (103, 1.5f)),
                Back = C(0.56f, 0.52f, 0.40f), Flank = C(0.82f, 0.80f, 0.72f), Belly = C(0.94f, 0.93f, 0.90f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 13f, Base = fin, Ray = C(0.38f, 0.36f, 0.30f), Edge = C(0.34f, 0.32f, 0.28f) },
                EyeX = 88, EyeYOffset = 3.5f, EyeRadius = 2, Iris = C(0.80f, 0.74f, 0.50f),
                GillX = 80, MouthXStart = 98, MouthXEnd = 103, MouthYOffset = -1f, Seed = 788,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 74, HeightRear = 5f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.38f, 0.36f, 0.30f), Edge = C(0.70f, 0.68f, 0.60f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 40, HeightRear = 5f, HeightFront = 3f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.38f, 0.36f, 0.30f), Edge = C(0.70f, 0.68f, 0.60f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 62, XFront = 67, HeightRear = 1f, HeightFront = 5f, Base = fin, Ray = C(0.38f, 0.36f, 0.30f), Edge = C(0.70f, 0.68f, 0.60f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 76, BaseYOffset = -1f, Length = 10, Width = 2.5f, Slope = 0.25f, Base = C(0.80f, 0.76f, 0.62f), Ray = fin, Edge = C(0.90f, 0.88f, 0.80f) });
            fish.BodyPatterns.Add(VerticalBars(new[] { 30, 39, 48, 57, 66, 75 }, 3, C(0.40f, 0.36f, 0.28f), 0.7f));
            return fish;
        }

        /// <summary>Thyrsite (snoek) : long corps fin et aplati au dos bleu noir et aux flancs argentés, longue dorsale épineuse noire, pinnules, grande gueule à crocs, queue fourchue.</summary>
        private static DetailedFish Snoek()
        {
            var dark = C(0.14f, 0.16f, 0.22f);
            var fish = new DetailedFish
            {
                Width = 128, Height = 32, CenterY = 15f,
                Upper = V((12, 1.5f), (15, 2f), (18, 2.5f), (30, 4.5f), (50, 6f), (70, 6.5f), (90, 6.5f), (104, 5.5f), (114, 3.5f), (120, 1.5f), (122, 0f)),
                Lower = V((12, 1.5f), (15, 2f), (18, 2.5f), (30, 4.5f), (50, 6f), (70, 6.5f), (90, 6.5f), (104, 5.5f), (114, 4f), (120, 2.5f), (123, 1.5f)),
                Back = C(0.16f, 0.20f, 0.30f), Flank = C(0.76f, 0.80f, 0.84f), Belly = C(0.92f, 0.93f, 0.95f), FlankStart = 0.36f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 13, Span = 10f, Base = C(0.40f, 0.44f, 0.50f), Ray = dark, Edge = dark },
                EyeX = 113, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.80f, 0.80f, 0.74f),
                GillX = 106, MouthXStart = 110, MouthXEnd = 123, MouthYOffset = -1f, Seed = 789,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 50, XFront = 104, HeightRear = 2f, HeightFront = 4f, Base = dark, Ray = C(0.06f, 0.06f, 0.10f), Edge = C(0.30f, 0.32f, 0.40f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 46, HeightRear = 2f, HeightFront = 3f, Base = C(0.50f, 0.54f, 0.60f), Ray = dark, Edge = C(0.70f, 0.74f, 0.80f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 44, HeightRear = 2f, HeightFront = 3f, Base = C(0.80f, 0.82f, 0.86f), Ray = C(0.60f, 0.62f, 0.66f), Edge = C(0.92f, 0.94f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 104, BaseYOffset = 0f, Length = 6, Width = 1.5f, Slope = 0.2f, Base = C(0.50f, 0.54f, 0.60f), Ray = dark, Edge = C(0.70f, 0.74f, 0.80f) });
            fish.Overlays.Add((f, p) =>
            {
                for (int x = 15; x <= 24; x += 3)
                {
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY + f.UpperAt(x)) + 1, dark);
                    PixelArt.Set(p, x, Mathf.RoundToInt(f.CenterY - f.LowerAt(x)) - 1, C(0.70f, 0.72f, 0.76f));
                }

                int y = Mathf.RoundToInt(f.CenterY - 1f);
                foreach (int x in new[] { 116, 119, 121 }) PixelArt.Set(p, x, y + 1, C(0.98f, 0.98f, 0.94f));
            });
            return fish;
        }

        /// <summary>Aimara : gros prédateur cylindrique brun olive marbré, très grosse tête à grande gueule armée de crocs, tache sombre derrière l'œil, nageoires arrondies piquetées de sombre, queue ronde.</summary>
        private static DetailedFish Aimara()
        {
            var fin = C(0.42f, 0.38f, 0.28f);
            var fish = new DetailedFish
            {
                Width = 116, Height = 44, CenterY = 21f,
                Upper = V((14, 3f), (17, 4f), (20, 5f), (32, 8f), (50, 10.5f), (68, 11.5f), (84, 11.5f), (96, 10f), (104, 7.5f), (110, 4.5f), (113, 1.5f), (114, 0f)),
                Lower = V((14, 3f), (17, 4f), (20, 5f), (32, 8f), (50, 10.5f), (68, 11f), (84, 11f), (96, 10f), (104, 8f), (110, 5.5f), (114, 2.5f)),
                Back = C(0.30f, 0.28f, 0.20f), Flank = C(0.50f, 0.46f, 0.32f), Belly = C(0.80f, 0.76f, 0.62f), ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 15, Span = 10f, Base = fin, Ray = C(0.24f, 0.22f, 0.16f), Edge = C(0.56f, 0.52f, 0.40f) },
                EyeX = 104, EyeYOffset = 3f, EyeRadius = 2, Iris = C(0.90f, 0.66f, 0.26f),
                GillX = 94, GillStrength = 0.4f, MouthXStart = 100, MouthXEnd = 114, MouthYOffset = -1.5f, Seed = 790,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 58, XFront = 72, HeightRear = 4f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.24f, 0.22f, 0.16f), Edge = C(0.56f, 0.52f, 0.40f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 36, HeightRear = 5f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.24f, 0.22f, 0.16f), Edge = C(0.56f, 0.52f, 0.40f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 62, XFront = 70, HeightRear = 2f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.24f, 0.22f, 0.16f), Edge = C(0.56f, 0.52f, 0.40f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 92, BaseYOffset = -4f, Length = 9, Width = 3.5f, Slope = 0.2f, Base = fin, Ray = C(0.24f, 0.22f, 0.16f), Edge = C(0.56f, 0.52f, 0.40f) });
            fish.BodyPatterns.Add((x, y, t, c) => t < 0.7f && Mathf.PerlinNoise(x * 0.15f + 5f, y * 0.22f + 2f) > 0.6f ? Color.Lerp(c, C(0.16f, 0.14f, 0.10f), 0.5f) : c);
            fish.Details.Add((f, p) =>
            {
                // Grosse tache sombre derrière l'œil, sur l'opercule.
                var c0 = new Vector2(96f, f.CenterY + 2f);
                for (int x = 92; x <= 100; x++) for (int y = Mathf.RoundToInt(c0.y) - 3; y <= Mathf.RoundToInt(c0.y) + 3; y++)
                    if (f.InBody(x, y) && Vector2.Distance(new Vector2(x, y), c0) < 3f) p[x, y] = C(0.12f, 0.10f, 0.08f);
            });
            fish.Overlays.Add((f, p) =>
            {
                int y = Mathf.RoundToInt(f.CenterY - 1.5f);
                foreach (int x in new[] { 107, 110, 113 }) { PixelArt.Set(p, x, y - 1, C(0.98f, 0.96f, 0.90f)); PixelArt.Set(p, x - 1, y + 1, C(0.98f, 0.96f, 0.90f)); }
            });
            return fish;
        }

        /// <summary>Vivaneau des mangroves : vivaneau allongé au dos brun cuivré et aux flancs rose argenté, écailles à centre sombre, museau pointu à deux crocs, nageoires brun rougeâtre, queue légèrement échancrée.</summary>
        private static DetailedFish MangroveSnapper()
        {
            var fin = C(0.58f, 0.30f, 0.22f);
            var fish = new DetailedFish
            {
                Width = 110, Height = 48, CenterY = 22f,
                Upper = V((14, 2.5f), (17, 3.5f), (20, 4.5f), (30, 9f), (44, 13f), (58, 14.5f), (70, 14f), (80, 12f), (88, 9.5f), (95, 6.5f), (100, 3.5f), (103, 1f)),
                Lower = V((14, 2.5f), (17, 3.5f), (20, 4.5f), (30, 8.5f), (44, 11.5f), (58, 12f), (70, 11.5f), (80, 10f), (88, 8f), (95, 5.5f), (100, 3f), (103, 1.5f)),
                Back = C(0.52f, 0.28f, 0.20f), Flank = C(0.82f, 0.62f, 0.58f), Belly = C(0.94f, 0.86f, 0.84f),
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 12f, Base = fin, Ray = C(0.40f, 0.18f, 0.12f), Edge = C(0.30f, 0.14f, 0.10f) },
                EyeX = 90, EyeYOffset = 3.5f, EyeRadius = 2, Iris = C(0.86f, 0.60f, 0.30f),
                GillX = 82, MouthXStart = 96, MouthXEnd = 103, MouthYOffset = -1.5f, Seed = 791,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 78, HeightRear = 6f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.40f, 0.18f, 0.12f), Edge = C(0.74f, 0.46f, 0.38f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 40, HeightRear = 6f, HeightFront = 4f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.40f, 0.18f, 0.12f), Edge = C(0.74f, 0.46f, 0.38f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 64, XFront = 70, HeightRear = 1f, HeightFront = 6f, Base = fin, Ray = C(0.40f, 0.18f, 0.12f), Edge = C(0.74f, 0.46f, 0.38f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 78, BaseYOffset = -1f, Length = 10, Width = 2.5f, Slope = 0.2f, Base = C(0.86f, 0.60f, 0.50f), Ray = fin, Edge = C(0.94f, 0.76f, 0.68f) });
            // Écailles à centre sombre, en rangées.
            fish.BodyPatterns.Add((x, y, t, c) => x < 82 && Mathf.Repeat(x + (Mathf.FloorToInt(y / 3f) % 2) * 2f, 4f) < 1f && Mathf.Repeat(y, 3f) < 1f ? Color.Lerp(c, C(0.36f, 0.18f, 0.14f), 0.45f) : c);
            fish.Overlays.Add((f, p) =>
            {
                int y = Mathf.RoundToInt(f.CenterY - 1.5f);
                PixelArt.Set(p, 101, y + 1, C(0.98f, 0.96f, 0.90f));
                PixelArt.Set(p, 99, y - 1, C(0.98f, 0.96f, 0.90f));
            });
            return fish;
        }

        /// <summary>Merlan des sables : fuseau fin couleur sable argenté, museau conique pointu, deux dorsales (la première épineuse), tache sombre à la base de la pectorale, nageoires pâles, queue un peu échancrée.</summary>
        private static DetailedFish SandWhiting()
        {
            var fin = C(0.86f, 0.82f, 0.70f);
            var fish = new DetailedFish
            {
                Width = 100, Height = 32, CenterY = 15f,
                Upper = V((12, 1.5f), (15, 2f), (18, 2.5f), (28, 4.5f), (42, 6f), (58, 6.5f), (72, 6f), (82, 5f), (89, 3.5f), (94, 2f), (97, 0.5f)),
                Lower = V((12, 1.5f), (15, 2f), (18, 2.5f), (28, 4.5f), (42, 6f), (58, 6.5f), (72, 6f), (82, 5f), (89, 3.5f), (94, 2f), (97, 1f)),
                Back = C(0.74f, 0.68f, 0.52f), Flank = C(0.88f, 0.86f, 0.78f), Belly = C(0.96f, 0.96f, 0.94f), FlankStart = 0.3f,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 13, Span = 8f, Base = fin, Ray = C(0.66f, 0.62f, 0.50f), Edge = C(0.56f, 0.52f, 0.42f) },
                EyeX = 86, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.80f, 0.78f, 0.66f),
                GillX = 79, MouthXStart = 93, MouthXEnd = 97, MouthYOffset = -1f, Seed = 792,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 62, XFront = 72, HeightRear = 2f, HeightFront = 5f, Base = fin, Ray = C(0.66f, 0.62f, 0.50f), Edge = C(0.94f, 0.92f, 0.86f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 60, HeightRear = 2f, HeightFront = 3.5f, Base = fin, Ray = C(0.66f, 0.62f, 0.50f), Edge = C(0.94f, 0.92f, 0.86f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 50, HeightRear = 2f, HeightFront = 3f, Base = fin, Ray = C(0.66f, 0.62f, 0.50f), Edge = C(0.94f, 0.92f, 0.86f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 76, BaseYOffset = 0f, Length = 6, Width = 2f, Slope = 0.2f, Base = fin, Ray = C(0.66f, 0.62f, 0.50f), Edge = C(0.94f, 0.92f, 0.86f) });
            fish.Details.Add((f, p) =>
            {
                PixelArt.Set(p, 76, Mathf.RoundToInt(f.CenterY), C(0.20f, 0.18f, 0.14f));
                PixelArt.Set(p, 77, Mathf.RoundToInt(f.CenterY), C(0.20f, 0.18f, 0.14f));
            });
            return fish;
        }

        /// <summary>Comète saumon : longue torpille au dos bleu marine, deux bandes bleu clair encadrant une bande jaune olive le long du flanc, ventre blanc, pinnule au bout de la dorsale et de l'anale, queue fourchue jaune vert.</summary>
        private static DetailedFish RainbowRunner()
        {
            var tail = C(0.74f, 0.76f, 0.30f);
            var fish = new DetailedFish
            {
                Width = 116, Height = 38, CenterY = 18f,
                Upper = V((14, 1.8f), (17, 2.4f), (20, 3f), (32, 6f), (50, 8f), (68, 8.5f), (84, 8f), (96, 6.5f), (104, 4.5f), (109, 2f), (111, 0f)),
                Lower = V((14, 1.8f), (17, 2.4f), (20, 3f), (32, 6f), (50, 8f), (68, 8.5f), (84, 8f), (96, 6.5f), (104, 4.5f), (109, 2.5f), (111, 1.5f)),
                Back = C(0.10f, 0.20f, 0.42f), Flank = C(0.40f, 0.62f, 0.82f), Belly = C(0.95f, 0.95f, 0.96f), FlankStart = 0.3f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 14f, Base = tail, Ray = C(0.54f, 0.56f, 0.18f), Edge = C(0.50f, 0.52f, 0.16f) },
                EyeX = 101, EyeYOffset = 1.5f, EyeRadius = 2, Iris = C(0.70f, 0.72f, 0.66f),
                GillX = 94, MouthXStart = 105, MouthXEnd = 111, MouthYOffset = -1f, Seed = 793,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 78, XFront = 88, HeightRear = 1.5f, HeightFront = 3.5f, Base = C(0.20f, 0.30f, 0.50f), Ray = C(0.10f, 0.18f, 0.34f), Edge = C(0.40f, 0.56f, 0.76f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 26, XFront = 74, HeightRear = 2f, HeightFront = 5f, Base = C(0.30f, 0.44f, 0.56f), Ray = C(0.16f, 0.24f, 0.36f), Edge = C(0.56f, 0.70f, 0.80f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 50, HeightRear = 2f, HeightFront = 4f, Base = C(0.86f, 0.88f, 0.90f), Ray = C(0.66f, 0.68f, 0.72f), Edge = C(0.96f, 0.96f, 0.98f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 92, BaseYOffset = 0f, Length = 7, Width = 2f, Slope = 0.2f, Base = C(0.70f, 0.76f, 0.82f), Ray = C(0.46f, 0.54f, 0.62f), Edge = C(0.90f, 0.94f, 0.96f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                if (x > 104) return c;
                if (t > 0.30f && t < 0.37f) return C(0.50f, 0.80f, 0.96f);   // bande bleu clair
                if (t >= 0.37f && t < 0.46f) return C(0.78f, 0.74f, 0.34f);  // bande jaune olive
                if (t >= 0.46f && t < 0.52f) return C(0.50f, 0.80f, 0.96f);  // bande bleu clair
                return c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Une pinnule au bout de la dorsale et de l'anale.
                PixelArt.Set(p, 22, Mathf.RoundToInt(f.CenterY + f.UpperAt(22)) + 1, C(0.30f, 0.44f, 0.56f));
                PixelArt.Set(p, 22, Mathf.RoundToInt(f.CenterY - f.LowerAt(22)) - 1, C(0.86f, 0.88f, 0.90f));
            });
            return fish;
        }

        /// <summary>Bécune à nageoires noires : barracuda argenté barré de nombreux chevrons sombres, nageoires noires, queue fourchue noire à pointes blanches, longues mâchoires à crocs.</summary>
        private static DetailedFish BlackfinBarracuda()
        {
            var black = C(0.10f, 0.10f, 0.12f);
            var fish = new DetailedFish
            {
                Width = 120, Height = 30, CenterY = 14f,
                Upper = V((14, 2f), (17, 2.4f), (20, 2.8f), (30, 5f), (50, 6f), (72, 5.8f), (88, 4.5f), (98, 2.8f), (104, 1.5f), (108, 0.8f)),
                Lower = V((14, 2f), (17, 2.4f), (20, 2.8f), (30, 4.8f), (50, 5.8f), (72, 5.6f), (88, 4.6f), (98, 3.5f), (104, 2.4f), (110, 1.4f)),
                Back = C(0.40f, 0.46f, 0.52f), Flank = C(0.76f, 0.80f, 0.84f), Belly = C(0.95f, 0.96f, 0.96f), ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 1, XBase = 15, Span = 9f, Base = black, Ray = C(0.04f, 0.04f, 0.06f), Edge = C(0.96f, 0.96f, 0.96f) },
                EyeX = 95, EyeYOffset = 1.5f, EyeRadius = 1, Iris = C(0.80f, 0.80f, 0.60f),
                GillX = 86, MouthXStart = 92, MouthXEnd = 109, MouthYOffset = -0.5f, MouthSlope = 0.02f, Seed = 794,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 64, XFront = 71, HeightRear = 1f, HeightFront = 5f, Base = black, Ray = black, Edge = C(0.30f, 0.30f, 0.32f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 30, XFront = 36, HeightRear = 1f, HeightFront = 4f, Base = black, Ray = black, Edge = C(0.30f, 0.30f, 0.32f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 28, XFront = 34, HeightRear = 1f, HeightFront = 4f, Base = black, Ray = black, Edge = C(0.30f, 0.30f, 0.32f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 60, XFront = 64, HeightRear = 1f, HeightFront = 3f, Base = black, Ray = black, Edge = C(0.30f, 0.30f, 0.32f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = 0f, Length = 6, Width = 1.5f, Slope = 0.2f, Base = black, Ray = black, Edge = C(0.30f, 0.30f, 0.32f) });
            // Nombreux chevrons sombres pointés vers l'arrière, sur le haut du corps.
            fish.BodyPatterns.Add((x, y, t, c) => x > 18 && x < 86 && t < 0.7f && Mathf.Repeat(x + Mathf.Abs(y - 14f) * 0.8f, 4f) < 1.1f ? Color.Lerp(c, C(0.22f, 0.26f, 0.30f), 0.75f) : c);
            fish.Overlays.Add((f, p) =>
            {
                int y = Mathf.RoundToInt(f.CenterY - 0.5f);
                foreach (int x in new[] { 98, 102, 106 }) PixelArt.Set(p, x, y + 1, C(0.98f, 0.98f, 0.94f));
            });
            return fish;
        }

        /// <summary>Marlin bleu : torpille bleu nuit au ventre argenté, haute dorsale en faucille, bandes bleu pâle, long rostre, queue en croissant.</summary>
        private static DetailedFish Marlin()
        {
            var fin = C(0.14f, 0.22f, 0.44f);
            var fish = new DetailedFish
            {
                Width = 124, Height = 48, CenterY = 21.5f,
                Upper = V((16, 2f), (24, 4f), (40, 8.5f), (58, 10.5f), (76, 10f), (92, 8f), (102, 5.5f), (108, 3f), (111, 1.4f)),
                Lower = V((16, 2f), (24, 3.5f), (40, 7.5f), (58, 9f), (76, 8.5f), (92, 7f), (102, 5f), (108, 3f), (111, 1.4f)),
                Back = C(0.10f, 0.18f, 0.38f), Flank = C(0.24f, 0.40f, 0.64f), Belly = C(0.86f, 0.90f, 0.94f),
                FlankStart = 0.3f, BellyStart = 0.56f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Lunate, XTip = 1, XBase = 17, Span = 19f, Base = fin, Ray = C(0.22f, 0.30f, 0.50f), Edge = C(0.32f, 0.44f, 0.66f) },
                EyeX = 103, EyeYOffset = 1.5f, EyeRadius = 1, Iris = C(0.30f, 0.36f, 0.46f),
                GillX = 97, MouthXStart = 108, MouthXEnd = 111, MouthYOffset = -0.5f, Seed = 701,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 70, XFront = 97, HeightRear = 2f, HeightFront = 14f, Shape = FinShape.Falcate, Base = fin, Ray = C(0.30f, 0.46f, 0.80f), Edge = C(0.38f, 0.58f, 0.92f), Spiny = true });
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 20, XFront = 24, HeightRear = 2f, HeightFront = 3f, Base = fin, Ray = fin, Edge = C(0.30f, 0.44f, 0.70f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 26, XFront = 38, HeightRear = 2f, HeightFront = 6f, Shape = FinShape.Falcate, Base = fin, Ray = C(0.24f, 0.36f, 0.62f), Edge = C(0.36f, 0.52f, 0.80f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 95, BaseYOffset = -2f, Length = 13, Width = 2f, Slope = 0.55f, Base = fin, Ray = C(0.24f, 0.34f, 0.56f), Edge = C(0.36f, 0.50f, 0.76f) });
            fish.BodyPatterns.Add(VerticalBars(new[] { 42, 50, 58, 66, 74, 82, 90 }, 1, C(0.56f, 0.76f, 0.96f), 0.5f, 0.15f));
            fish.Details.Add((f, p) =>
            {
                // Le rostre en épée : long, fin, plus clair dessus.
                float y = f.CenterY + 0.5f;
                for (int x = 110; x < f.Width; x++)
                {
                    float k = (x - 110f) / (f.Width - 110f);
                    PixelArt.Set(p, x, Mathf.RoundToInt(y), C(0.14f, 0.20f, 0.32f));
                    if (k < 0.6f) PixelArt.Set(p, x, Mathf.RoundToInt(y) + 1, C(0.30f, 0.40f, 0.58f));
                }
            });
            return fish;
        }

        /// <summary>Poisson-flûte : corps très long et fin, vert olive pointillé de bleu, museau en tube, petite queue fourchue prolongée d'un filament.</summary>
        private static DetailedFish Cornetfish()
        {
            var fin = C(0.62f, 0.58f, 0.44f);
            var fish = new DetailedFish
            {
                Width = 124, Height = 22, CenterY = 10.5f,
                Upper = V((12, 1f), (18, 1.6f), (40, 2.6f), (70, 3f), (86, 2.8f), (92, 2f), (98, 1.4f), (118, 1.2f), (121, 0.8f)),
                Lower = V((12, 1f), (18, 1.5f), (40, 2.4f), (70, 2.8f), (86, 2.6f), (92, 1.8f), (98, 1.2f), (118, 1f), (121, 0.8f)),
                Back = C(0.40f, 0.50f, 0.40f), Flank = C(0.58f, 0.66f, 0.52f), Belly = C(0.86f, 0.88f, 0.80f),
                FlankStart = 0.35f, BellyStart = 0.62f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 7, XBase = 13, Span = 6f, Base = fin, Ray = C(0.50f, 0.46f, 0.34f), Edge = C(0.76f, 0.72f, 0.58f) },
                EyeX = 90, EyeYOffset = 1f, EyeRadius = 1, Iris = C(0.70f, 0.60f, 0.30f),
                GillX = 84, MouthXStart = 119, MouthXEnd = 121, MouthYOffset = 0f, Seed = 702,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 22, XFront = 30, HeightRear = 1f, HeightFront = 3f, Base = fin, Ray = C(0.50f, 0.46f, 0.34f), Edge = C(0.80f, 0.76f, 0.62f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 22, XFront = 30, HeightRear = 1f, HeightFront = 3f, Base = fin, Ray = C(0.50f, 0.46f, 0.34f), Edge = C(0.80f, 0.76f, 0.62f) });
            fish.Details.Add(Spots(34, 20, 86, 0.05f, 0.55f, C(0.40f, 0.64f, 0.88f), null, 7021, 0.1f));
            fish.BodyPatterns.Add(Lines(new[] { 0.3f }, C(0.70f, 0.80f, 0.64f), 0.3f, 14, 92));
            fish.Details.Add((f, p) => Line(p, new Vector2(0f, f.CenterY), new Vector2(8f, f.CenterY), C(0.62f, 0.62f, 0.52f)));   // le filament
            return fish;
        }

        /// <summary>Blobfish remonté à l'air : masse rose gélatineuse, nez mou qui tombe, bouche triste, petits yeux, corps qui s'affaisse vers une petite queue.</summary>
        private static DetailedFish Blobfish()
        {
            var fish = new DetailedFish
            {
                Width = 80, Height = 50, CenterY = 25.5f,
                Upper = V((10, 2.5f), (20, 5f), (32, 10f), (46, 15f), (58, 17f), (66, 16f), (72, 12f), (76, 7f), (78, 3f)),
                Lower = V((10, 2.5f), (20, 5.5f), (32, 10.5f), (46, 14f), (58, 17f), (66, 18f), (72, 15f), (76, 10f), (78, 5f)),
                Back = C(0.80f, 0.50f, 0.52f), Flank = C(0.90f, 0.64f, 0.64f), Belly = C(0.96f, 0.78f, 0.76f),
                FlankStart = 0.3f, BellyStart = 0.65f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 2, XBase = 11, Span = 6f, Base = C(0.86f, 0.58f, 0.58f), Ray = C(0.76f, 0.48f, 0.50f), Edge = C(0.94f, 0.72f, 0.70f) },
                EyeX = 66, EyeYOffset = 6f, EyeRadius = 1, Iris = C(0.22f, 0.16f, 0.16f),
                GillX = 0, MouthXStart = 0, MouthXEnd = 0, OutlineColor = C(0.40f, 0.22f, 0.24f), Seed = 703,
            };
            fish.PectoralFins.Add(new Pectoral { BaseX = 50, BaseYOffset = -3f, Length = 6, Width = 3f, Slope = 0.4f, Base = C(0.88f, 0.60f, 0.60f), Ray = C(0.78f, 0.50f, 0.52f), Edge = C(0.94f, 0.74f, 0.72f) });
            fish.BodyPatterns.Add((x, y, t, c) => Mathf.PerlinNoise(x * 0.12f, y * 0.12f) > 0.64f ? Color.Lerp(c, C(1f, 0.86f, 0.84f), 0.5f) : c);   // reflets gélatineux
            fish.Overlays.Add((f, p) =>
            {
                // Le gros nez mou qui pend devant la bouche.
                for (int x = 66; x <= 79; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    float dx = (x - 72f) / 6.5f, dy = (y - (f.CenterY - 4f)) / 7.5f;
                    float d2 = dx * dx + dy * dy;
                    if (d2 < 1f && d2 > 0.72f && (dy < 0.3f || dx < 0f)) { PixelArt.Set(p, x, y, C(0.56f, 0.28f, 0.32f)); continue; }   // le contour du nez
                    if (dx * dx + dy * dy < 1f) PixelArt.Set(p, x, y, Shade(C(0.90f, 0.58f, 0.60f), Mathf.Round((0.8f + (dy + 1f) * 0.18f - dx * 0.05f) * 6f) / 6f));
                }

                // La bouche triste, en arc tombant aux coins, sous le nez.
                for (int x = 52; x <= 70; x++)
                {
                    int y = Mathf.RoundToInt(f.CenterY - 9f - (x - 61f) * (x - 61f) / 12f);
                    PixelArt.Set(p, x, y, C(0.42f, 0.18f, 0.22f));
                    PixelArt.Set(p, x, y - 1, C(0.70f, 0.40f, 0.42f));
                }
            });
            return fish;
        }

        /// <summary>Poisson porc-épic gonflé (d'après photo) : boule au dessus rouille et au ventre blanc, couverte de courtes épines coniques rouille en rangs, gros œil sombre cerclé d'or, petite bouche ouverte, nageoires translucides.</summary>
        private static DetailedFish Porcupine()
        {
            var fin = C(0.92f, 0.78f, 0.64f);
            var fish = new DetailedFish
            {
                Width = 86, Height = 72, CenterY = 35.5f,
                Upper = V((16, 3f), (22, 8f), (28, 15f), (36, 21f), (46, 24f), (56, 22f), (64, 17f), (70, 10f), (74, 4f)),
                Lower = V((16, 3f), (22, 8f), (28, 15f), (36, 21f), (46, 23f), (56, 21f), (64, 16f), (70, 9f), (74, 3f)),
                Back = C(0.60f, 0.30f, 0.20f), Flank = C(0.84f, 0.64f, 0.54f), Belly = C(0.96f, 0.94f, 0.88f),
                FlankStart = 0.32f, BellyStart = 0.5f, ScaleTexture = false,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 5, XBase = 17, Span = 9f, Base = fin, Ray = C(0.80f, 0.60f, 0.46f), Edge = C(0.98f, 0.90f, 0.80f) },
                EyeX = 63, EyeYOffset = 9f, EyeRadius = 3, Iris = C(0.40f, 0.28f, 0.12f),
                GillX = 0, MouthXStart = 71, MouthXEnd = 74, MouthYOffset = -1f, Seed = 704,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 21, XFront = 27, HeightRear = 5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.80f, 0.60f, 0.46f), Edge = C(0.98f, 0.90f, 0.80f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 21, XFront = 27, HeightRear = 5f, HeightFront = 2f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.80f, 0.60f, 0.46f), Edge = C(0.98f, 0.90f, 0.80f) });
            // Le ventre reste blanc dans l'ombre : on éclaircit le bas, qui virait au gris bleu.
            fish.Overlays.Add((f, p) =>
            {
                for (int x = 0; x < f.Width; x++)
                {
                    for (int y = 0; y < f.CenterY - 2f; y++)
                    {
                        if (f.InBody(x, y)) p[x, y] = Color.Lerp(p[x, y], C(0.94f, 0.92f, 0.88f), 0.5f);
                    }
                }
            });
            // Dessus rouille bien net, puis tout le bas blanc.
            fish.BodyPatterns.Add((x, y, t, c) => Color.Lerp(C(0.62f, 0.30f, 0.18f), C(1f, 0.99f, 0.96f), Mathf.InverseLerp(0.28f, 0.44f, t)));
            fish.PectoralFins.Add(new Pectoral { BaseX = 56, BaseYOffset = 2f, Length = 8, Width = 3.5f, Slope = -0.1f, Base = fin, Ray = C(0.80f, 0.60f, 0.46f), Edge = C(0.98f, 0.90f, 0.80f) });
            fish.Overlays.Add((f, p) =>
            {
                Color rust = C(0.62f, 0.30f, 0.16f), glint = C(0.92f, 0.62f, 0.36f);

                // Courtes épines coniques en rangs décalés sur toute la boule : base rouille, pointe éclairée.
                for (int row = 0; row < 16; row++)
                {
                    int y = 13 + row * 3;
                    for (int x = 20 + (row % 2) * 3; x < 74; x += 6)
                    {
                        if (!f.InBody(x, y) || !f.InBody(x, y + 2) || !f.InBody(x - 2, y) || !f.InBody(x + 2, y)) continue;
                        if (Vector2.Distance(new Vector2(x, y), new Vector2(f.EyeX, f.CenterY + f.EyeYOffset)) < 5.5f) continue;
                        p[x, y] = Color.Lerp(p[x, y], rust, 0.75f);
                        p[x, y + 1] = glint;
                    }
                }

                // Épines du pourtour, courtes et coniques.
                var center = new Vector2(46f, f.CenterY);
                for (int i = 0; i < 36; i++)
                {
                    float a = i / 36f * Mathf.PI * 2f + 0.05f;
                    var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    if (dir.x < -0.8f) continue;   // pas sur la queue
                    float r = 1f;
                    while (r < 40f && f.InBody(Mathf.RoundToInt(center.x + dir.x * r), Mathf.RoundToInt(center.y + dir.y * r))) r += 0.5f;
                    Vector2 root = center + dir * (r - 1f), tip = center + dir * (r + 3.5f);
                    Line(p, root, tip, glint);
                    Line(p, root + new Vector2(-dir.y, dir.x), Vector2.Lerp(root, tip, 0.5f), rust);
                }

                // Lèvre claire autour de la petite bouche ouverte.
                int my = Mathf.RoundToInt(f.CenterY - 1f);
                PixelArt.Set(p, 74, my + 1, C(0.96f, 0.88f, 0.82f));
                PixelArt.Set(p, 74, my - 1, C(0.96f, 0.88f, 0.82f));
                PixelArt.Set(p, 73, my, C(0.40f, 0.16f, 0.14f));
            });
            return fish;
        }

        /// <summary>
        /// Ranchu (d'après photo) : corps blanc nacré bleuté à grosses écailles, dos bombé sans dorsale, plus long que haut ;
        /// tête large au visage rosé coiffée d'un bonnet rouge en framboise sur le dessus ; quelques touches orange ;
        /// nageoires translucides bleutées, queue courte.
        /// </summary>
        private static DetailedFish Ranchu()
        {
            var fin = C(0.86f, 0.90f, 0.96f);
            var finRay = C(0.62f, 0.72f, 0.86f);
            var finEdge = C(0.96f, 0.98f, 1f);
            var fish = new DetailedFish
            {
                Width = 88, Height = 48, CenterY = 22.5f,
                Upper = V((22, 3f), (28, 7.5f), (36, 12f), (48, 15f), (60, 15.5f), (68, 14f), (74, 11.5f), (79, 8f), (82, 4f)),
                Lower = V((22, 3f), (28, 7.5f), (36, 12.5f), (48, 15.5f), (60, 15f), (68, 13f), (74, 10f), (79, 7f), (82, 3.5f)),
                Back = C(0.78f, 0.84f, 0.92f), Flank = C(0.90f, 0.93f, 0.96f), Belly = C(0.98f, 0.95f, 0.90f),
                FlankStart = 0.3f, BellyStart = 0.66f, ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Round, XTip = 9, XBase = 23, Span = 15f, Base = fin, Ray = finRay, Edge = finEdge, BaseTint = C(0.98f, 0.70f, 0.50f) },
                EyeX = 74, EyeYOffset = 1f, EyeRadius = 1, Iris = C(0.96f, 0.52f, 0.24f),
                GillX = 66, GillTint = C(0.98f, 0.74f, 0.62f), MouthXStart = 81, MouthXEnd = 82, MouthYOffset = -1.5f,
                OutlineColor = C(0.30f, 0.34f, 0.42f), Seed = 705,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 36, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = finRay, Edge = finEdge });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 48, XFront = 55, HeightRear = 3f, HeightFront = 6f, Shape = FinShape.Rounded, Base = fin, Ray = finRay, Edge = finEdge });
            fish.PectoralFins.Add(new Pectoral { BaseX = 64, BaseYOffset = -5f, Length = 7, Width = 3f, Slope = 0.5f, Base = fin, Ray = finRay, Edge = finEdge });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Le visage rosé, quelques touches orange sur le corps.
                if (x > 66) return Color.Lerp(c, C(0.98f, 0.80f, 0.70f), Mathf.Clamp01((x - 66f) / 10f) * 0.6f);
                return Mathf.PerlinNoise(x * 0.25f + 5f, y * 0.25f) > 0.74f ? Color.Lerp(c, C(0.96f, 0.58f, 0.30f), 0.6f) : c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Le bonnet rouge en framboise : de petites boules serrées sur le dessus de la tête seulement.
                Color dark = C(0.80f, 0.08f, 0.06f), red = C(0.94f, 0.16f, 0.10f), light = C(1f, 0.42f, 0.34f);
                for (int x = 63; x <= 79; x += 2)
                {
                    float top = f.CenterY + f.UpperAt(x);
                    int rows = x < 66 || x > 77 ? 1 : 2;
                    for (int r = 0; r < rows; r++)
                    {
                        var c = new Vector2(x + (r == 1 ? 1f : 0f), top - 1f - r * 2.6f);
                        for (int px = x - 2; px <= x + 3; px++)
                        for (int py = Mathf.RoundToInt(c.y) - 2; py <= Mathf.RoundToInt(c.y) + 2; py++)
                        {
                            float d = Vector2.Distance(new Vector2(px, py), c);
                            if (d < 1.8f) PixelArt.Set(p, px, py, d < 0.8f ? light : (py > c.y ? red : dark));
                        }
                    }
                }
            });
            return fish;
        }

        /// <summary>Poisson-ruban (régalec) : très long ruban argenté aux stries sombres ondulées, crête rouge sur tout le dos, plumet rouge sur la tête.</summary>
        private static DetailedFish Oarfish()
        {
            var red = C(0.86f, 0.20f, 0.22f);
            var fish = new DetailedFish
            {
                Width = 140, Height = 32, CenterY = 13.5f,
                Upper = V((2, 0.8f), (20, 2f), (50, 3.5f), (90, 4.5f), (120, 4.8f), (130, 4.2f), (134, 3f), (137, 1.4f)),
                Lower = V((2, 0.8f), (20, 2f), (50, 3.2f), (90, 4f), (120, 4.3f), (130, 3.8f), (134, 2.6f), (137, 1.2f)),
                Back = C(0.58f, 0.64f, 0.74f), Flank = C(0.80f, 0.84f, 0.90f), Belly = C(0.94f, 0.95f, 0.96f),
                FlankStart = 0.3f, BellyStart = 0.6f, ScaleTexture = false,
                EyeX = 133, EyeYOffset = 0.5f, EyeRadius = 1, Iris = C(0.80f, 0.80f, 0.84f),
                GillX = 128, MouthXStart = 136, MouthXEnd = 137, MouthYOffset = -0.5f, Seed = 706,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 3, XFront = 130, HeightRear = 1.5f, HeightFront = 3f, Base = red, Ray = C(0.66f, 0.10f, 0.12f), Edge = C(0.98f, 0.42f, 0.40f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Stries sombres ondulées et quelques taches, plus nettes sur le flanc.
                float n = Mathf.PerlinNoise(x * 0.12f, y * 0.45f);
                if (t > 0.15f && t < 0.75f && Mathf.Abs(n - 0.5f) < 0.04f) return Color.Lerp(c, C(0.20f, 0.24f, 0.34f), 0.7f);
                return Mathf.PerlinNoise(x * 0.5f + 7f, y * 0.5f) > 0.8f ? Color.Lerp(c, C(0.30f, 0.34f, 0.44f), 0.5f) : c;
            });
            fish.Overlays.Add((f, p) =>
            {
                // Le plumet rouge dressé sur la tête, et le long rayon de la nageoire ventrale.
                for (int i = 0; i < 6; i++)
                {
                    var root = new Vector2(130f - i * 1.2f, f.CenterY + f.UpperAt(130f) + 1f);
                    Line(p, root, root + new Vector2(-4f - i * 1.5f, 6f + (i % 3) * 2f), i % 2 == 0 ? red : C(0.98f, 0.42f, 0.40f));
                }

                var pelvic = new Vector2(124f, f.CenterY - f.LowerAt(124f));
                Line(p, pelvic, pelvic + new Vector2(-14f, -6f), C(0.80f, 0.24f, 0.26f));
            });
            return fish;
        }

        /// <summary>Guppy mâle : petit corps gris vert taché d'orange, très grande queue en éventail orange tachée de bleu, dorsale bleue.</summary>
        private static DetailedFish Guppy()
        {
            var orange = C(0.96f, 0.50f, 0.16f);
            var blue = C(0.30f, 0.56f, 0.92f);
            var fish = new DetailedFish
            {
                Width = 64, Height = 36, CenterY = 17.5f,
                Upper = V((26, 2.5f), (32, 4f), (42, 5.5f), (52, 5f), (58, 3.5f), (61, 1.8f)),
                Lower = V((26, 2.2f), (32, 3.5f), (42, 5f), (52, 4.6f), (58, 3f), (61, 1.5f)),
                Back = C(0.46f, 0.52f, 0.40f), Flank = C(0.68f, 0.72f, 0.58f), Belly = C(0.92f, 0.90f, 0.82f),
                FlankStart = 0.35f, BellyStart = 0.62f, ScaleTexture = true,
                EyeX = 56, EyeYOffset = 1f, EyeRadius = 1, Iris = C(0.90f, 0.80f, 0.40f),
                GillX = 52, MouthXStart = 60, MouthXEnd = 61, MouthYOffset = 0f, Seed = 707,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 32, XFront = 42, HeightRear = 6f, HeightFront = 2f, Shape = FinShape.Rounded, Base = blue, Ray = C(0.20f, 0.40f, 0.76f), Edge = C(0.50f, 0.74f, 0.98f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 34, XFront = 38, HeightRear = 2f, HeightFront = 3f, Base = orange, Ray = C(0.84f, 0.34f, 0.10f), Edge = C(0.98f, 0.70f, 0.30f) });
            fish.Details.Add(Spots(6, 30, 50, 0.2f, 0.7f, orange, null, 7071, 0.6f));
            fish.Overlays.Add((f, p) =>
            {
                // La grande queue en éventail : s'ouvre depuis le pédoncule, bord arrière arrondi et un peu ondulé, rayons fins,
                // orange taché de bleu, éclairée par paliers (plus claire en haut).
                var root = new Vector2(28f, f.CenterY);
                for (int x = 0; x < 28; x++)
                for (int y = 0; y < f.Height; y++)
                {
                    if (p[x, y].a > 0.5f) continue;
                    Vector2 d = new Vector2(x + 0.5f, y + 0.5f) - root;
                    float a = Mathf.Atan2(d.y, -d.x);
                    float r = d.magnitude;
                    float reach = 26f + Mathf.Sin(a * 7f) * 1.2f;
                    if (d.x > -1f || Mathf.Abs(a) > 0.66f || r > reach) continue;
                    Color c = Mathf.PerlinNoise(x * 0.22f + 3f, y * 0.22f) > 0.62f ? blue : orange;
                    if (Mathf.Abs(Mathf.Sin(a * 11f)) < 0.14f) c = Color.Lerp(c, C(0.70f, 0.26f, 0.08f), 0.5f);   // les rayons
                    if (r > reach - 1.5f) c = Color.Lerp(c, C(1f, 0.82f, 0.50f), 0.5f);                           // le bord clair
                    float light = Mathf.Round((0.86f + (y - f.CenterY) / f.Height * 0.4f + 0.1f) * 6f) / 6f;
                    p[x, y] = Shade(c, light);
                }
            });
            return fish;
        }

        /// <summary>Carpe koï (kohaku) : corps de carpe blanc nacré à écailles, grandes taches rouges aux bords irréguliers, barbillons, nageoires blanches.</summary>
        private static DetailedFish Koi()
        {
            var fin = C(0.94f, 0.92f, 0.88f);
            var red = C(0.86f, 0.22f, 0.12f);
            var fish = new DetailedFish
            {
                Width = 104, Height = 44, CenterY = 21.5f,
                Upper = V((16, 3f), (24, 6f), (36, 11f), (50, 13.5f), (64, 13.5f), (78, 12f), (88, 9f), (95, 6f), (99, 3f)),
                Lower = V((16, 3f), (24, 5.5f), (36, 9.5f), (50, 11f), (64, 11f), (78, 10f), (88, 8f), (95, 5.5f), (99, 3f)),
                Back = C(0.93f, 0.92f, 0.88f), Flank = C(0.97f, 0.96f, 0.93f), Belly = C(0.98f, 0.97f, 0.95f),
                FlankStart = 0.35f, BellyStart = 0.66f, ScaleTexture = true,
                Caudal = new Tail { Shape = TailShape.Forked, XTip = 2, XBase = 17, Span = 17f, Base = fin, Ray = C(0.80f, 0.78f, 0.74f), Edge = C(0.99f, 0.98f, 0.96f) },
                EyeX = 92, EyeYOffset = 2f, EyeRadius = 1, Iris = C(0.80f, 0.66f, 0.40f),
                GillX = 84, MouthXStart = 97, MouthXEnd = 99, MouthYOffset = -1.5f, OutlineColor = C(0.30f, 0.26f, 0.24f), Seed = 708,
            };
            fish.Fins.Add(new Fin { Side = FinSide.Up, XRear = 40, XFront = 70, HeightRear = 3f, HeightFront = 7f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.80f, 0.78f, 0.74f), Edge = C(0.99f, 0.98f, 0.96f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 30, XFront = 38, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.80f, 0.78f, 0.74f), Edge = C(0.99f, 0.98f, 0.96f) });
            fish.Fins.Add(new Fin { Side = FinSide.Down, XRear = 52, XFront = 58, HeightRear = 3f, HeightFront = 5f, Shape = FinShape.Rounded, Base = fin, Ray = C(0.80f, 0.78f, 0.74f), Edge = C(0.99f, 0.98f, 0.96f) });
            fish.PectoralFins.Add(new Pectoral { BaseX = 84, BaseYOffset = -3f, Length = 8, Width = 3f, Slope = 0.4f, Base = fin, Ray = C(0.80f, 0.78f, 0.74f), Edge = C(0.99f, 0.98f, 0.96f) });
            fish.BodyPatterns.Add((x, y, t, c) =>
            {
                // Grandes taches rouges du kohaku, plus présentes sur le dos, jamais sur le ventre.
                float n = Mathf.PerlinNoise(x * 0.07f + 3f, y * 0.1f + 1f) + (t < 0.5f ? 0.12f : -0.25f);
                return n > 0.62f ? red : c;
            });
            fish.Details.Add((f, p) =>
            {
                // Deux paires de barbillons au coin de la bouche.
                int y = Mathf.RoundToInt(f.CenterY - 2f);
                PixelArt.Set(p, 97, y - 1, C(0.86f, 0.80f, 0.74f));
                PixelArt.Set(p, 96, y - 2, C(0.86f, 0.80f, 0.74f));
                PixelArt.Set(p, 99, y - 1, C(0.86f, 0.80f, 0.74f));
            });
            return fish;
        }
    }
}
