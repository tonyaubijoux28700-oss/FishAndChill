using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La vieille maison de Genzo et de sa femme Fumiko, dans la baie d'Izu (modèle <see cref="HearthHouse"/>) : murs de terre ocre,
    /// grosses poutres, foyer creusé au milieu avec sa bouilloire, porte coulissante ouverte sur le jardin et le mont Fuji, empreintes
    /// de poissons à l'encre, chat porte-bonheur, serviettes du bain chaud (et le petit macaque caché dedans), le chat Sashimi.
    /// </summary>
    public static partial class HomeArt
    {
        public const int HearthHouse = 13;

        private static readonly Color DarkBeam = C(0.27f, 0.18f, 0.13f);
        private static readonly Color Ochre = C(0.80f, 0.60f, 0.38f);
        private static readonly Color PaperWhite = C(0.98f, 0.95f, 0.86f);
        private static readonly Color HeronBlue = C(0.22f, 0.34f, 0.58f);

        private static bool InGarden(float x, float y) => x > 100f && x < 172f && y > 20f && y < 76f && (x < 144.6f || x > 147.4f);   // sauf derrière le bambou de la bouilloire

        /// <summary>Le Fuji vu du jardin : hauteur de la pente à la colonne <paramref name="x"/>.</summary>
        private static float FujiLine(float x) { float d = Mathf.Max(0f, Mathf.Abs(x - 124f) - 4f); return 31f + d * 0.50f + d * d * 0.012f; }

        /// <summary>La branche de cerisier qui entre dans le cadre, en haut à droite.</summary>
        private static bool CherryTwig(float x, float y) => Capsule(172f, 30f, 152f, 25f, 1.1f)(x, y) || Capsule(160f, 27f, 153f, 32f, 0.8f)(x, y);

        private static bool CherryBloom(float x, float y) => Ellipse(168f, 25f, 7f, 5f)(x, y) || Ellipse(158f, 23f, 6f, 3.6f)(x, y) || Ellipse(152f, 27f, 4.6f, 3.4f)(x, y) || Ellipse(153f, 33f, 3.6f, 2.8f)(x, y) || Ellipse(168f, 33f, 4.4f, 3f)(x, y);

        /// <summary>Un petit torii au loin, dans le jardin du sanctuaire.</summary>
        private static bool FarTorii(float x, float y) => Box(142, 52, 156, 54)(x, y) || Box(143, 56, 155, 57)(x, y) || Box(144, 53, 146, 66)(x, y) || Box(152, 53, 154, 66)(x, y);

        /// <summary>Les braises, la vapeur de la bouilloire et du riz, le chat porte-bonheur qui salue (calque rapide).</summary>
        private static void HearthFast(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / FastFrames;
            for (int k = 0; k < 7; k++)
            {
                float ex = 137f + k * 3f, ey = 156f + (k * 5) % 4, heat = 0.5f + 0.5f * Mathf.Sin(turn + k * 2.1f);
                cv.Piece(Ellipse(ex, ey, 2.2f, 1.4f), Color.Lerp(C(0.80f, 0.20f, 0.10f), C(1f, 0.70f, 0.26f), heat), 0.8f, null, 0f);
            }

            foreach (float fx in new[] { 141f, 146f, 151f })
            {
                float tall = 4f + Mathf.Sin(turn + fx) * 1.6f;
                cv.Piece((x, y) => y < 156f && y > 156f - tall && Mathf.Abs(x - fx) < (y - 156f + tall) * 0.46f, C(1f, 0.66f, 0.20f), 0.6f, (x, y, c) => y > 153 ? C(1f, 0.90f, 0.50f) : c, 0f);
            }

            foreach ((float sx, float sy) in new[] { (158f, 140f), (31f, 64f) })   // le bec de la bouilloire, la marmite de riz
            {
                for (int k = 0; k < 3; k++)
                {
                    float t = ((k + frame / (float)FastFrames) % 3f) / 3f;
                    if (t < 0.9f) cv.Piece(Ellipse(sx + Mathf.Sin(t * 5f + k) * 2f, sy - t * 18f, 1.4f + t * 2f, 1.2f + t * 1.5f), C(0.96f, 0.96f, 0.94f), 2f, null, 0f);
                }
            }

            // Sa patte qui salue.
            float wave = Mathf.Sin(turn) * 2.4f;
            cv.Piece(Capsule(252f, 76f, 250f - wave * 0.3f, 67f + wave * 0.6f, 1.9f), PaperWhite, 1.4f);
            cv.Dot((int)(250f - wave * 0.3f), (int)(66f + wave * 0.6f), C(0.96f, 0.56f, 0.56f));
        }

        /// <summary>Le macaque qui file avec une serviette et les pétales dehors, le petit dans le panier, Sashimi qui rêve (calque lent).</summary>
        private static void HearthSlow(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / SlowFrames, sway = Mathf.Sin(turn);
            Color fur = C(0.62f, 0.50f, 0.38f), face = C(0.94f, 0.52f, 0.46f);

            // Dehors, sur la palissade : le voleur de serviettes.
            float mx = 92f + frame / (float)SlowFrames * 90f, my = 62f - (frame % 2) * 2f;
            var body = Union(Ellipse(mx, my, 5f, 3.4f), Ellipse(mx + 5f, my - 3.4f, 3.4f, 3.2f), Capsule(mx - 4f, my + 1f, mx - 6f + frame % 2 * 3f, my + 6f, 1.2f), Capsule(mx + 3f, my + 1f, mx + 5f - frame % 2 * 3f, my + 6f, 1.2f), Capsule(mx - 5f, my - 1f, mx - 8f, my - 3f, 1f));
            cv.Piece((x, y) => InGarden(x, y) && body(x, y), fur, 1.6f, null, 0f);
            cv.Piece((x, y) => InGarden(x, y) && Ellipse(mx + 6.4f, my - 3f, 1.8f, 2f)(x, y), face, 0.8f, null, 0f);
            cv.Piece((x, y) => InGarden(x, y) && x > mx - 9f && x < mx + 1f && y > my - 6f - (x - mx) * 0.1f && y < my - 1.6f + Mathf.Sin(x * 0.7f + frame) * 0.8f, Color.white, 0.8f, (x, y, c) => (int)(x - mx) == -7 ? HeronBlue : c, 0f);
            for (int k = 0; k < 6; k++)
            {
                float t = Mathf.Repeat(frame / (float)SlowFrames + k * 0.29f, 1f);
                int px = (int)(168f - (k * 13) % 58 - t * 9f), py = (int)(28f + t * 44f);
                if (InGarden(px, py)) { cv.Dot(px, py, C(1f, 0.74f, 0.84f)); cv.Dot(px + 1, py, C(1f, 0.86f, 0.92f)); }
            }

            // Le petit macaque caché dans le panier à serviettes : il sort la tête, puis replonge.
            float peek = 3f + sway * 3.4f, hx = 218f, hy = 92f - peek;
            cv.Piece((x, y) => y < 95f && Ellipse(hx, hy, 6.4f, 6f)(x, y), fur, 3f, (x, y, c) => (x * 3 + y * 5) % 7 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece((x, y) => y < 95f && (Ellipse(hx - 1.8f, hy, 2.6f, 2.8f)(x, y) || Ellipse(hx + 1.8f, hy, 2.6f, 2.8f)(x, y) || Ellipse(hx, hy + 2.6f, 2.8f, 2.4f)(x, y)), face, 1.2f, null, 0f);
            foreach (int s in new[] { -2, 2 }) if (hy < 93f) cv.Dot((int)hx + s, (int)hy, Color.black);
            cv.Piece((x, y) => Mathf.Abs(x - hx) < 7f && y > hy - 8.4f && y < hy - 4.6f + Mathf.Abs(x - hx) * 0.12f, Color.white, 1.2f, (x, y, c) => x == (int)hx + 4 ? HeronBlue : c);   // une serviette sur la tête, comme les grands

        }

        /// <summary>Sashimi dort en rond : son ventre monte et descend, son oreille bouge, il rêve d'un poisson. À part : il n'est là que quand Genzo est rentré (<see cref="World.HouseCat"/>).</summary>
        public static Color[,] SleepingCat(int frame)
        {
            var cv = new VolumeCanvas(Width, Height);
            float sway = Mathf.Sin(frame * Mathf.PI * 2f / SlowFrames);
            float breath = 1f + sway * 0.05f;
            Color white = C(0.97f, 0.95f, 0.90f), ginger = C(0.92f, 0.54f, 0.20f), black = C(0.24f, 0.20f, 0.20f);
            cv.Piece(Ellipse(240f, 171f, 15f, 8.6f * breath), white, 5f, (x, y, c) => Ellipse(233f, 167f, 7f, 5f)(x, y) ? ginger : Ellipse(247f, 169f, 5f, 5f)(x, y) ? black : c);
            foreach (float s in new[] { -1f, 1f }) cv.Piece((x, y) => y > 166f - (frame == 2 && s > 0f ? 1f : 0f) && y < 172f && Mathf.Abs(x - (229f + s * 3.6f)) < (y - 165f) * 0.5f, s < 0f ? ginger : black, 1f);
            cv.Piece(Ellipse(229f, 174f, 6.4f, 5f), white, 2.6f, (x, y, c) => x < 227 && y < 174 ? ginger : c);
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) cv.Dot(229 + s * (2 + k), 174, black);
            cv.Dot(229, 176, C(0.96f, 0.52f, 0.54f));
            float dream = Mathf.Clamp01(1.4f + sway);
            if (dream > 0.7f)
            {
                cv.Piece(Ellipse(224f, 165f, 1.4f, 1.3f), Color.white, 0.8f);
                cv.Piece(Ellipse(220f, 160f, 2.2f, 1.9f), Color.white, 0.8f);
                cv.Piece(Ellipse(211f, 150f, 11f, 7.4f), Color.white, 1.6f);
                cv.Piece(Union(Ellipse(210f, 150f, 5.4f, 2.8f), (x, y) => x > 214f && x < 219f && Mathf.Abs(y - 150f) < (x - 213f) * 0.7f), C(0.44f, 0.66f, 0.86f), 1f, null, 0.2f);
                cv.Dot(207, 149, Color.black);
            }

            return cv.Finish(C(0.15f, 0.11f, 0.09f), 0.45f);
        }

        /// <summary>La nuit dans le jardin de Genzo et Fumiko : lune sur le Fuji, lanternes du sanctuaire, lucioles.</summary>
        public static Color[,] HearthNight(int frame)
        {
            var cv = new VolumeCanvas(Width, Height);
            cv.Piece(Box(100, 20, 172, 76), C(0.08f, 0.12f, 0.28f), 0.3f, (x, y, c) =>
            {
                if (y > 66) return (x + 2) % 5 == 0 ? C(0.06f, 0.09f, 0.10f) : y == 69 ? C(0.10f, 0.12f, 0.12f) : C(0.17f, 0.21f, 0.18f);
                bool lamp = (x == 140 || x == 158) && y > 58 && y < 62;
                if (lamp) return frame % 5 == 0 ? C(0.94f, 0.66f, 0.30f) : C(1f, 0.80f, 0.42f);
                if ((Mathf.Abs(x - 140) < 4 || Mathf.Abs(x - 158) < 4) && y > 55 && y < 65) return C(0.32f, 0.26f, 0.22f);
                if (CherryBloom(x, y)) return (x * 3 + y * 5) % 7 < 3 ? C(0.46f, 0.36f, 0.56f) : C(0.36f, 0.28f, 0.48f);
                if (CherryTwig(x, y)) return C(0.10f, 0.08f, 0.14f);
                if (FarTorii(x, y)) return C(0.34f, 0.12f, 0.16f);
                if (y > 56f + Mathf.Sin(x * 0.5f) * 1.6f) return (x * 7 + y * 5) % 11 == 0 ? C(0.10f, 0.19f, 0.20f) : C(0.06f, 0.13f, 0.16f);
                float slope = FujiLine(x);
                if (y > slope) return y < 41f + Mathf.Sin(x * 1.1f) * 2.4f ? C(0.62f, 0.68f, 0.86f) : C(0.17f, 0.21f, 0.38f);
                float moon = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(109f, 29f));
                if (moon < 5f) return Mathf.PerlinNoise(x * 0.5f, y * 0.5f) > 0.62f ? C(0.82f, 0.82f, 0.72f) : C(0.96f, 0.95f, 0.82f);
                Color p = Color.Lerp(C(0.05f, 0.06f, 0.19f), C(0.22f, 0.22f, 0.46f), (y - 20f) / 36f);
                p = Color.Lerp(p, C(0.50f, 0.54f, 0.76f), Mathf.Clamp01(1f - (moon - 5f) / 8f) * 0.45f);
                int star = System.Array.IndexOf(GardenStars, (x, y));
                return star < 0 ? p : (star + frame / 2) % 4 == 0 ? C(0.46f, 0.50f, 0.74f) : C(0.88f, 0.92f, 1f);
            }, 0.02f);

            for (int k = 0; k < 6; k++)   // les lucioles
            {
                float a = frame / (float)NightFrames * Mathf.PI * 2f + k * 1.9f;
                if (Mathf.Sin(a * 2f + k) < -0.2f) continue;
                int fx = (int)(109f + k * 10.6f + Mathf.Sin(a) * 4f), fy = (int)(59f + Mathf.Cos(a + k) * 5f);
                foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) cv.Dot(fx + dx, fy + dy, C(0.36f, 0.50f, 0.20f));
                cv.Dot(fx, fy, C(0.92f, 1f, 0.50f));
            }

            Color[,] night = Moonlit(cv.Finish(C(0.15f, 0.11f, 0.09f), 0.4f), 136f, 34f, 134);
            for (int x = 145; x <= 146; x++) for (int y = 0; y < Height; y++) night[x, y] = Color.clear;   // le bambou de la bouilloire passe devant
            return night;
        }

        private static readonly (int X, int Y)[] GardenStars =
        {
            (103, 23), (117, 24), (121, 28), (128, 22), (133, 26), (139, 23), (141, 31), (145, 22), (147, 37), (161, 38), (166, 43), (170, 40), (103, 37), (155, 41), (136, 33),
        };

        private static void HearthInside(VolumeCanvas cv)
        {
            Color cloth = HeronBlue, red = C(0.84f, 0.24f, 0.18f), bamboo = C(0.68f, 0.70f, 0.38f), iron = C(0.20f, 0.20f, 0.23f);

            // Murs de terre ocre mêlée de paille, poteaux et poutres sombres ; plancher ciré, tatamis autour du foyer.
            BackWall(cv, Ochre, (x, y, c) => (x * 5 + y * 3) % 23 == 0 ? Darker(c, 1.14f) : (x * 3 + y * 7) % 37 < 2 ? Darker(c, 0.86f) : c, DarkBeam);
            Floor(cv, C(0.44f, 0.28f, 0.18f), Planks(C(0.56f, 0.37f, 0.24f)), 136f, 34f);
            foreach (float px in new[] { 5f, 80f, 192f, 283f }) cv.Piece(Box(px - 4f, -1f, px + 4f, WallBottom), DarkBeam, 2f, (x, y, c) => (x + y / 6) % 5 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(-1, -1, Width + 1, 9), DarkBeam, 3f, (x, y, c) => (y + x / 30) % 4 == 0 ? Darker(c, 0.82f) : c);
            for (int i = 0; i < 6; i++) cv.Piece(Ellipse(24f + i * 48f, 5f, 4f, 3.6f), C(0.42f, 0.29f, 0.20f), 2f, (x, y, c) => (int)(Mathf.Abs(x - 24f - i * 48f) + Mathf.Abs(y - 5f)) % 3 == 0 ? Darker(c, 0.7f) : c);   // bouts de solives

            // ---------- La porte coulissante sur le jardin et le mont Fuji ----------
            cv.Piece(Box(97, 15, 175, 79), DarkBeam, 2f);
            cv.Piece(Box(100, 20, 172, 76), C(0.62f, 0.84f, 0.96f), 0.3f, (x, y, c) =>
            {
                if (y > 66) return (x + 2) % 5 == 0 ? C(0.42f, 0.46f, 0.22f) : y == 69 ? C(0.30f, 0.24f, 0.16f) : bamboo;   // la palissade
                if ((Mathf.Abs(x - 140) < 4 || Mathf.Abs(x - 158) < 4) && y > 55 && y < 65) return y < 57 ? C(0.44f, 0.44f, 0.46f) : C(0.66f, 0.66f, 0.66f);
                if (CherryBloom(x, y)) return (x * 3 + y * 5) % 7 < 3 ? C(1f, 0.90f, 0.94f) : C(0.98f, 0.70f, 0.82f);
                if (CherryTwig(x, y)) return C(0.36f, 0.24f, 0.18f);
                if (FarTorii(x, y)) return C(0.86f, 0.26f, 0.18f);
                if (y > 56f + Mathf.Sin(x * 0.5f) * 1.6f) return (x * 7 + y * 5) % 11 == 0 ? C(0.44f, 0.66f, 0.34f) : C(0.28f, 0.50f, 0.28f);
                float slope = FujiLine(x);
                if (y > slope) return y < 41f + Mathf.Sin(x * 1.1f) * 2.4f ? (x > 125 ? C(0.84f, 0.88f, 0.96f) : Color.white) : x > 125 ? C(0.36f, 0.46f, 0.64f) : C(0.44f, 0.55f, 0.74f);
                return Color.Lerp(C(0.46f, 0.74f, 0.94f), C(0.98f, 0.92f, 0.86f), (y - 20f) / 34f);
            }, 0.1f);
            foreach (float sx in new[] { 85f, 173f })   // les panneaux de papier, poussés de côté
            {
                cv.Piece(Box(sx, 17f, sx + 15f, 78f), PaperWhite, 0.8f, (x, y, c) => y > 66 ? Darker(Ochre, 0.7f) : (x - (int)sx) % 7 == 0 || (y - 17) % 10 == 0 ? DarkBeam : c);
            }

            // ---------- Le fourneau de terre et la marmite de riz ----------
            cv.Piece((x, y) => x > 8f && x < 72f && y > 78f && y < 114f, C(0.88f, 0.82f, 0.72f), 5f, (x, y, c) => (x * 3 + y * 5) % 29 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece(Box(6, 76, 74, 82), C(0.52f, 0.34f, 0.24f), 1.8f);
            foreach (float ox in new[] { 24f, 55f })
            {
                cv.Piece((x, y) => y > 92f && y < 112f && Mathf.Abs(x - ox) < 8f && (y > 98f || Ellipse(ox, 99f, 8f, 7f)(x, y)), iron, 0.6f, (x, y, c) => ox < 40f && y > 104 ? ((x + y) % 3 == 0 ? C(1f, 0.74f, 0.30f) : C(0.86f, 0.32f, 0.14f)) : c);
            }

            cv.Piece(Union(Ellipse(24f, 73f, 12f, 8f), Box(9, 69, 39, 72)), iron, 4f, (x, y, c) => y == 74 ? Darker(c, 1.5f) : c);
            cv.Piece(Box(12, 63, 36, 68), C(0.70f, 0.50f, 0.30f), 1.6f);   // son couvercle de bois
            cv.Piece(Box(17, 60, 21, 64), C(0.58f, 0.40f, 0.24f), 1f);
            cv.Piece(Box(27, 60, 31, 64), C(0.58f, 0.40f, 0.24f), 1f);
            cv.Piece(Ellipse(55f, 73f, 10f, 5f), HeronBlue, 2.6f, (x, y, c) => (x + y * 2) % 5 == 0 ? PaperWhite : c);   // un grand bol bleu, des radis dedans
            foreach (float rx in new[] { 50f, 55f, 60f }) { cv.Piece(Capsule(rx, 70f, rx + 2f, 63f, 1.7f), Color.white, 1.2f); cv.Piece(Capsule(rx + 2f, 62f, rx + 4f, 57f, 1f), C(0.38f, 0.64f, 0.30f), 0.8f); }
            cv.Piece(Capsule(12f, 24f, 72f, 24f, 1.2f), bamboo, 1f, (x, y, c) => x % 13 == 0 ? Darker(c, 0.6f) : c);   // louche, écumoire, éventail à feu, ail
            cv.Piece(Union(Capsule(20f, 25f, 20f, 40f, 0.9f), Ellipse(20f, 43f, 4f, 3.4f)), C(0.62f, 0.44f, 0.28f), 1.2f);
            cv.Piece(Capsule(34f, 25f, 34f, 34f, 0.9f), DarkBeam, 0.8f);
            cv.Piece((x, y) => y > 33f && y < 48f && Mathf.Pow(x - 34f, 2f) + Mathf.Pow(y - 40f, 2f) < 58f, red, 1f, (x, y, c) => Mathf.Repeat(Mathf.Atan2(48f - y, x - 34f) * 6f, 1f) < 0.24f ? Darker(c, 0.74f) : c);
            for (int k = 0; k < 6; k++) cv.Piece(Ellipse(50f + (k % 2) * 4f, 30f + k * 3.4f, 2.8f, 2.6f), k % 2 == 0 ? PaperWhite : C(0.90f, 0.80f, 0.78f), 1.6f);
            cv.Piece(Capsule(66f, 25f, 66f, 30f, 0.6f), DarkBeam, 0.6f);
            cv.Piece((x, y) => y > 29f && y < 46f && Mathf.Abs(x - 66f) < 4.4f * Mathf.Sin((y - 27f) / 20f * Mathf.PI), C(0.90f, 0.66f, 0.46f), 1.6f, (x, y, c) => (y + x) % 4 == 0 ? Darker(c, 0.8f) : c);   // un poisson séché, hors de portée du chat

            // ---------- L'empreinte de poisson à l'encre, l'étagère de serviettes, le panier ----------
            cv.Piece(Box(198, 14, 228, 58), PaperWhite, 0.6f, (x, y, c) =>
            {
                if (y < 17 || y > 55) return cloth;
                float t = (y - 20f) / 30f, half = t > 0f && t < 0.78f ? 7f * Mathf.Sin(Mathf.PI * (0.10f + t * 1.06f)) : t >= 0.78f && t < 1f ? (t - 0.74f) * 26f : 0f;
                float v = Mathf.Abs(x - 211.5f);
                if (v < half) return x == 209 && y == 25 ? PaperWhite : (x + y) % 3 == 0 || v > half - 1.2f ? C(0.16f, 0.16f, 0.20f) : C(0.44f, 0.44f, 0.48f);
                return Box(221, 44, 226, 49)(x, y) ? red : x == 223 && y > 24 && y < 41 && y % 5 != 0 ? C(0.24f, 0.24f, 0.28f) : c;   // le cachet rouge et deux mots
            }, 0.1f);
            cv.Piece(Box(196, 11, 230, 14), DarkBeam, 1f);
            cv.Piece(Box(196, 57, 230, 60), DarkBeam, 1f);
            cv.Piece((x, y) => y > 92f && y < 114f && Mathf.Abs(x - 213f) < 19f - (y - 92f) * 0.16f, C(0.76f, 0.58f, 0.32f), 4f, (x, y, c) => ((x / 3) + (y / 3)) % 2 == 0 ? Darker(c, 0.78f) : c);
            cv.Piece(Ellipse(213f, 93f, 19f, 4.6f), Darker(Ochre, 0.5f), 0.8f);
            foreach (float tx in new[] { 201f, 208f }) cv.Piece(Box(tx - 5f, 82f + (tx > 205f ? 3f : 0f), tx + 5f, 95f), Color.white, 2.4f, (x, y, c) => y % 5 == 0 ? Darker(c, 0.82f) : x == (int)tx + 2 ? cloth : c);   // le linge du bain, plié
            cv.Piece((x, y) => y > 94f && y < 98f && Mathf.Abs(x - 213f) < 19f, Darker(C(0.76f, 0.58f, 0.32f), 0.9f), 1.4f, (x, y, c) => x % 4 == 0 ? Darker(c, 0.7f) : c);

            // ---------- Le meuble à tiroirs, le chat porte-bonheur, le panneau « interdit aux singes » ----------
            cv.Piece(Box(236, 86, 282, 114), C(0.50f, 0.25f, 0.16f), 2.2f, (x, y, c) => y == 95 || y == 104 || x == 259 && y > 95 ? Darker(c, 0.55f) : (y == 91 || y == 100 || y == 109) && ((x > 245 && x < 251) || (x > 267 && x < 273)) ? iron : c);
            cv.Piece(Box(234, 83, 284, 88), Darker(C(0.50f, 0.25f, 0.16f), 1.2f), 1.4f);
            cv.Piece(Ellipse(258f, 77f, 7f, 7f), PaperWhite, 3.4f, (x, y, c) => y > 76 && y < 81 && x > 256 && x < 262 ? C(0.96f, 0.76f, 0.26f) : c);
            foreach (float s in new[] { -1f, 1f }) cv.Piece((x, y) => y > 59f && y < 66f && Mathf.Abs(x - (258f + s * 4f)) < (y - 58.6f) * 0.45f, PaperWhite, 1f, (x, y, c) => y > 62 ? C(0.96f, 0.60f, 0.60f) : c);
            cv.Piece(Ellipse(258f, 67f, 6.6f, 5.4f), PaperWhite, 2.8f);
            foreach (int s in new[] { -1, 1 }) { cv.Dot(258 + s * 3, 66, Color.black); cv.Dot(258 + s * 2, 67, Color.black); cv.Dot(258 + s * 4, 67, Color.black); }
            cv.Dot(258, 69, red);
            cv.Piece(Box(252, 72, 264, 74), red, 0.8f, (x, y, c) => x == 258 ? C(1f, 0.84f, 0.30f) : c);
            cv.Piece(Ellipse(275f, 78f, 4.6f, 5f), HeronBlue, 2.4f, (x, y, c) => y == 77 ? PaperWhite : c);   // un vase, une branche de cerisier
            cv.Piece(Union(Capsule(275f, 73f, 272f, 62f, 0.7f), Capsule(274f, 68f, 279f, 60f, 0.6f)), DarkBeam, 0.6f);
            foreach ((float bx, float by) in new[] { (272f, 61f), (279f, 59f), (276f, 66f), (270f, 66f) }) cv.Piece(Ellipse(bx, by, 2.2f, 1.9f), C(1f, 0.74f, 0.84f), 1f);

            cv.Piece(Box(238, 16, 274, 46), C(0.84f, 0.68f, 0.44f), 1.6f, (x, y, c) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(256f, 31f));
                if (d > 10f && d < 12.6f || d < 11f && Mathf.Abs((x - 256f) - (y - 31f)) < 1.6f) return red;
                if (Ellipse(256f, 31f, 6f, 5.6f)(x, y) || Ellipse(249.6f, 31f, 1.8f, 2f)(x, y) || Ellipse(262.4f, 31f, 1.8f, 2f)(x, y)) return Ellipse(256f, 32f, 4f, 3.6f)(x, y) ? ((x == 254 || x == 258) && y == 31 ? Color.black : C(0.94f, 0.62f, 0.52f)) : C(0.50f, 0.36f, 0.24f);
                return y % 9 == 0 ? Darker(c, 0.9f) : c;
            }, 0.2f);
            cv.Piece(Capsule(256f, 10f, 244f, 17f, 0.5f), PaperWhite, 0.4f, null, 0f);
            cv.Piece(Capsule(256f, 10f, 268f, 17f, 0.5f), PaperWhite, 0.4f, null, 0f);

            // ---------- Les tatamis et le foyer creusé, sa bouilloire pendue à un crochet en forme de poisson ----------
            cv.Piece(Box(84, 124, 208, 194), C(0.74f, 0.74f, 0.48f), 0.8f, (x, y, c) =>
            {
                bool edge = x < 88 || x > 203 || y < 127 || y > 190 || Mathf.Abs(x - 146) < 2;
                return edge ? (x + y) % 6 == 0 ? Darker(cloth, 1.4f) : Darker(cloth, 0.8f) : y % 2 == 0 ? Darker(c, 0.93f) : (x * 7 + y * 3) % 53 == 0 ? Darker(c, 0.86f) : c;
            }, 0.5f);
            cv.Piece(Box(120, 142, 172, 174), C(0.36f, 0.22f, 0.15f), 2.4f);
            cv.Piece(Box(125, 147, 167, 169), C(0.72f, 0.68f, 0.62f), 0.3f, (x, y, c) => (y + (int)(Mathf.Sin(x * 0.3f) * 1.4f)) % 4 == 0 ? Darker(c, 0.86f) : y < 150 ? Darker(c, 0.7f) : c, 0.3f);   // la cendre peignée
            cv.Piece(Ellipse(146f, 158f, 13f, 5f), C(0.30f, 0.22f, 0.20f), 0.8f);
            cv.Piece(Capsule(146f, 9f, 146f, 122f, 1f), Darker(bamboo, 0.72f), 1f, (x, y, c) => y % 15 == 0 ? Darker(c, 0.6f) : c);
            cv.Piece(Union(Ellipse(146f, 114f, 9f, 3.6f), (x, y) => x > 153f && x < 160f && Mathf.Abs(y - 114f) < (x - 152f) * 0.62f), C(0.56f, 0.36f, 0.22f), 2f, (x, y, c) => x == 139 && y == 113 ? Color.black : (x + y) % 4 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Capsule(146f, 118f, 146f, 130f, 0.8f), iron, 0.6f);
            for (int k = 0; k <= 12; k++) cv.Dot(140 + k, 138 - (int)(Mathf.Sin(k / 12f * Mathf.PI) * 8f), iron);
            cv.Piece(Union(Ellipse(146f, 145f, 9f, 6.6f), Capsule(153f, 144f, 158f, 141f, 1.5f)), iron, 3.6f, (x, y, c) => (x + y * 2) % 5 == 0 ? Darker(c, 1.4f) : c);
            cv.Piece(Ellipse(146f, 138.6f, 4f, 1.6f), Darker(iron, 1.4f), 1f);
            foreach ((float fx, float lean) in new[] { (128f, 2f), (164f, -2f) })   // deux brochettes de poisson plantées dans la cendre
            {
                cv.Piece(Capsule(fx, 165f, fx + lean, 142f, 0.6f), bamboo, 0.5f);
                cv.Piece(Capsule(fx + lean * 0.3f, 158f, fx + lean * 0.8f, 148f, 2.4f), C(0.80f, 0.54f, 0.32f), 1.6f, (x, y, c) => y % 4 == 0 ? Darker(c, 0.7f) : c);
            }

            foreach ((float qx, float qy, Color q) in new[] { (100f, 181f, red), (192f, 181f, C(0.52f, 0.34f, 0.62f)) })
            {
                cv.Piece((x, y) => Mathf.Pow(Mathf.Abs(x - qx) / 12f, 3f) + Mathf.Pow(Mathf.Abs(y - qy) / 7f, 3f) < 1f, q, 3f, (x, y, c) => Mathf.Abs(x - qx) + Mathf.Abs(y - qy) < 1.6f ? PaperWhite : (x + y) % 6 == 0 && (x - y + 300) % 6 == 0 ? Darker(c, 1.3f) : c);
            }

            // ---------- Le coin de Genzo : cannes de bambou, flotteurs de verre, sa caisse ----------
            for (int k = 0; k < 3; k++) cv.Piece(Capsule(16f + k * 6f, 188f, 9f + k * 3f, 124f + k * 5f, 0.9f), Darker(bamboo, 0.9f - k * 0.08f), 0.8f, (x, y, c) => y % 12 == 0 ? Darker(c, 0.6f) : c);
            cv.Piece(Box(14, 172, 56, 198), C(0.62f, 0.44f, 0.28f), 2.2f, (x, y, c) => (y - 172) % 9 == 0 || x == 17 || x == 53 ? Darker(c, 0.68f) : c);
            foreach ((float gx, float gy, float gr, Color g) in new[] { (26f, 167f, 7f, C(0.30f, 0.62f, 0.56f)), (41f, 166f, 8f, C(0.34f, 0.56f, 0.74f)), (52f, 170f, 5f, C(0.46f, 0.70f, 0.50f)) })
            {
                cv.Piece(Ellipse(gx, gy, gr, gr), g, gr * 0.6f, (x, y, c) => (x + y + 90) % 6 == 0 || (x - y + 300) % 6 == 0 ? C(0.86f, 0.78f, 0.54f) : c);
                cv.Dot((int)(gx - gr * 0.3f), (int)(gy - gr * 0.4f), Color.white);
            }

            // Le coussin de Sashimi, et l'arête du dernier repas.
            cv.Piece(Ellipse(240f, 177f, 21f, 10f), C(0.90f, 0.46f, 0.36f), 3.6f, (x, y, c) => (x + y) % 9 == 0 && (x - y + 300) % 9 == 0 ? PaperWhite : c);
            cv.Piece(Union(Capsule(256f, 196f, 268f, 196f, 0.7f), Ellipse(270f, 196f, 2.4f, 2f), Capsule(259f, 193f, 259f, 199f, 0.6f), Capsule(263f, 193f, 263f, 199f, 0.6f), Capsule(254f, 193f, 256f, 196f, 0.6f), Capsule(254f, 199f, 256f, 196f, 0.6f)), PaperWhite, 0.8f);
        }
    }
}
