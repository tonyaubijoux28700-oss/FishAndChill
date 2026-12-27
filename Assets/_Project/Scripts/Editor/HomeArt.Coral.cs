using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La maison en pierre de corail d'Aïcha et de Yassir, aux Maldives (modèle <see cref="CoralHouse"/>) : murs de corail chaulés,
    /// fenêtre sur le lagon où passe un dhoni, bac de boutures de corail d'Aïcha, sa combinaison et ses palmes, coin cuisine à la soupe
    /// de thon, balancelle maldivienne (« undholi »), natte tressée, tambours et noix de coco de Yassir, gecko au mur.
    /// </summary>
    public static partial class HomeArt
    {
        public const int CoralHouse = 11;

        private static readonly Color Lime = C(0.95f, 0.92f, 0.84f);
        private static readonly Color Turquoise = C(0.20f, 0.70f, 0.72f);
        private static readonly Color CoconutWood = C(0.58f, 0.36f, 0.20f);

        /// <summary>La flamme sous la marmite et sa vapeur, les poissons et les bulles du bac à boutures (calque rapide).</summary>
        private static void CoralFast(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / FastFrames;
            for (int k = 0; k < 5; k++)
            {
                float h = 3f + Mathf.Sin(turn + k * 1.7f) * 1.2f;
                cv.Piece(Capsule(27f + k * 3f, 81f, 27f + k * 3f, 81f - h, 0.9f), k % 2 == 0 ? C(0.36f, 0.66f, 1f) : C(1f, 0.70f, 0.26f), 0.6f, null, 0f);
            }

            for (int k = 0; k < 3; k++)
            {
                float t = ((k + frame / (float)FastFrames) % 3f) / 3f, r = 1.5f + t * 2f;
                if (t < 0.9f) cv.Piece(Ellipse(33f + Mathf.Sin(t * 5f + k) * 2f, 58f - t * 22f, r, r * 0.8f), Color.Lerp(C(0.98f, 0.98f, 0.96f), C(0.86f, 0.88f, 0.88f), t), 2f, null, 0f);
            }

            // Dans le bac : bulles du diffuseur, trois petits poissons qui frétillent.
            for (int k = 0; k < 4; k++)
            {
                float t = ((k + frame / (float)FastFrames) % 4f) / 4f;
                cv.Piece(Ellipse(204f + Mathf.Sin(t * 9f + k) * 1.2f, 88f - t * 24f, 1f, 1f), C(0.90f, 1f, 1f), 0.6f, null, 0f);
            }

            foreach ((float x, float y, float d, Color body) in new[] { (166f, 70f, 1f, C(1f, 0.52f, 0.14f)), (181f, 75f, -1f, C(0.20f, 0.44f, 0.96f)), (194f, 69f, -1f, C(1f, 0.84f, 0.20f)) })
            {
                float fx = x + Mathf.Sin(turn + x) * 1.2f, tail = Mathf.Sin(turn * 2f + x) * 1f;
                cv.Piece(Union(Ellipse(fx, y, 3f, 1.8f), Capsule(fx - d * 2.8f, y, fx - d * 4.8f, y - 1.2f + tail, 0.7f), Capsule(fx - d * 2.8f, y, fx - d * 4.8f, y + 1.2f + tail, 0.7f)), body, 1.4f, (px, py, c) => px == (int)fx && body.r > 0.9f && body.g < 0.6f ? Color.white : c);
                cv.Dot((int)(fx + d * 2f), (int)(y - 1f), C(0.06f, 0.06f, 0.08f));
            }
        }

        /// <summary>La balancelle qui berce, le dhoni qui passe dans la fenêtre, le mobile de coquillages, le gecko (calque lent).</summary>
        private static void CoralSlow(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / SlowFrames, sway = Mathf.Sin(turn);

            // Le dhoni, coupé par la fenêtre et son croisillon.
            float bx = 74f + frame / (float)SlowFrames * 76f, by = 47f + Mathf.Sin(turn * 2f) * 0.6f;
            System.Func<float, float, bool> inWindow = (x, y) => x > 82 && x < 142 && y > 26 && y < 62 && Mathf.Abs(x - 112f) > 1.6f;
            cv.Piece((x, y) => inWindow(x, y) && y > by && y < by + 4f && Mathf.Abs(x - bx) < 9f - (y - by) * 0.7f, CoconutWood, 1.2f, null, 0f);
            cv.Piece((x, y) => inWindow(x, y) && Capsule(bx + 8f, by + 1f, bx + 10f, by - 5f, 0.9f)(x, y), CoconutWood, 0.8f, null, 0f);
            cv.Piece((x, y) => inWindow(x, y) && x < bx + 1f && y > by - 12f && y < by - 0.5f && x > bx - 7f + (by - y) * 0.45f, Cream, 0.8f, null, 0f);

            // Mobile de coquillages et de corail, pendu à la poutre.
            foreach ((float x, float length, float phase, Color tint) in new[] { (158f, 20f, 0f, C(0.98f, 0.70f, 0.62f)), (162f, 29f, 1.4f, Cream), (166f, 16f, 2.7f, C(0.98f, 0.84f, 0.52f)) })
            {
                float end = x + Mathf.Sin(turn + phase) * 1.4f;
                cv.Piece(Capsule(x, 7f, end, length, 0.35f), C(0.62f, 0.56f, 0.46f), 0.3f, null, 0f);
                cv.Piece(Ellipse(end, length + 2f, 2.6f, 2.4f), tint, 1.6f, (px, py, c) => px % 2 == 0 ? Darker(c, 0.86f) : c);
            }

            // Le siège de la balancelle, ses quatre cordes, le coussin.
            float s = sway * 3f;
            foreach ((float top, float foot) in new[] { (27f, 27f), (77f, 77f), (31f, 31f), (73f, 73f) })
            {
                cv.Piece(Capsule(top, 132f, foot + s, 159f, 0.6f), C(0.86f, 0.80f, 0.62f), 0.5f, (x, y, c) => y % 3 == 0 ? Darker(c, 0.7f) : c);
            }

            cv.Piece(Box(22f + s, 158f, 82f + s, 166f), CoconutWood, 2.4f, (x, y, c) => y == 162 ? Darker(c, 0.7f) : c);
            cv.Piece(Box(25f + s, 153f, 79f + s, 160f), C(0.98f, 0.58f, 0.46f), 2.6f, (x, y, c) => (x - (int)s) / 4 % 3 == 0 ? Cream : c);
            cv.Piece(Ellipse(31f + s, 151f, 6f, 4f), Turquoise, 2.6f, (x, y, c) => (x + y) % 5 == 0 ? Cream : c);

            // Le gecko : il grimpe d'un pas ou deux et remue la queue.
            float gy = 52f - Mathf.Abs(frame - 3f) * 1.6f;
            Color green = C(0.46f, 0.76f, 0.36f);
            cv.Piece(Union(Ellipse(214f, gy, 1.9f, 4.2f), Ellipse(214f, gy - 5f, 1.8f, 1.8f), Capsule(214f, gy + 4f, 214f + sway * 2f, gy + 9f, 0.7f)), green, 1.4f);
            for (int k = 0; k < 4; k++) cv.Piece(Capsule(214f, gy - 2f + k / 2 * 4f, 214f + (k % 2 == 0 ? -4f : 4f), gy - 3f + k / 2 * 6f + (k % 2 == 0 ? sway : -sway), 0.6f), green, 0.5f);
            cv.Dot(213, (int)(gy - 6f), Color.black);
            cv.Dot(215, (int)(gy - 6f), Color.black);
        }

        public const int NightFrames = 12;

        private static readonly (int X, int Y)[] NightStars =
        {
            (85, 30), (89, 37), (91, 28), (95, 33), (98, 40), (101, 29), (104, 35), (108, 31), (107, 41), (86, 42), (115, 28), (128, 29), (131, 38), (134, 31), (138, 35), (140, 28), (136, 42), (126, 42),
        };

        /// <summary>
        /// La nuit dans la fenêtre d'Aïcha et de Yassir, calque posé par-dessus le jour : lune et étoiles qui scintillent, son reflet
        /// sur le lagon, plancton lumineux au bord, dhoni rentrant à la lanterne, et la tache de lune sur le sol à la place du soleil.
        /// </summary>
        public static Color[,] CoralNight(int frame)
        {
            var cv = new VolumeCanvas(Width, Height);
            float turn = frame * Mathf.PI * 2f / NightFrames;
            float bx = 74f + frame / (float)NightFrames * 76f, by = 49f + Mathf.Sin(turn * 2f) * 0.6f;
            var lantern = new Vector2(bx - 8f, by - 5f);
            Color moonlight = C(0.96f, 0.95f, 0.82f);
            cv.Piece(Box(82, 26, 142, 62), C(0.08f, 0.12f, 0.28f), 0.3f, (x, y, c) =>
            {
                if (Mathf.Abs(x - 112f) <= 1f) return Darker(CoconutWood, 0.62f);
                float glow = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, y), lantern) / 8f);
                Color p;
                if (y < 44)
                {
                    float moon = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(120.5f, 34.5f));
                    if (moon < 4.6f) return (x == 119 && y == 33) || (x == 121 && y == 35) || (x == 118 && y == 36) ? C(0.82f, 0.82f, 0.72f) : moonlight;
                    p = Color.Lerp(C(0.05f, 0.07f, 0.20f), C(0.16f, 0.22f, 0.46f), (y - 26f) / 18f);
                    p = Color.Lerp(p, C(0.50f, 0.56f, 0.78f), Mathf.Clamp01(1f - (moon - 4.6f) / 7f) * 0.45f);
                    int star = System.Array.IndexOf(NightStars, (x, y));
                    if (star >= 0) p = (star + frame / 2) % 4 == 0 ? C(0.46f, 0.52f, 0.76f) : star % 3 == 0 ? Color.white : C(0.78f, 0.84f, 1f);
                }
                else if (y < 47) p = C(0.05f, 0.12f, 0.28f);
                else
                {
                    p = Color.Lerp(C(0.07f, 0.24f, 0.44f), C(0.10f, 0.42f, 0.56f), (y - 47f) / 14f);
                    float path = 2f + (y - 47f) * 0.34f;   // le chemin de lune, en éclats qui dansent
                    if (Mathf.Abs(x - 120.5f + Mathf.Sin(turn + y * 1.9f) * 1.2f) < path && (x + y * 3 + frame) % 4 < 2) p = Color.Lerp(p, moonlight, 0.8f - (y - 47f) * 0.025f);
                    else if (y > 52 && Mathf.PerlinNoise(x * 0.9f + frame / 3 * 5.3f, y * 0.9f) > 0.70f) p = C(0.36f, 0.94f, 1f);   // plancton qui brille
                    if (Mathf.Abs(x - lantern.x) < 1.5f && y > by + 3f && (y + frame) % 3 != 0) p = Color.Lerp(p, C(1f, 0.70f, 0.30f), 0.8f);
                }

                return Color.Lerp(p, C(1f, 0.62f, 0.26f), glow * glow * 0.55f);
            }, 0.02f);

            // Le dhoni qui rentre, en ombre, sa lanterne à la poupe.
            System.Func<float, float, bool> inWindow = (x, y) => x > 82 && x < 142 && y > 26 && y < 62 && Mathf.Abs(x - 112f) > 1.6f;
            Color dark = C(0.40f, 0.24f, 0.17f);
            cv.Piece((x, y) => inWindow(x, y) && y > by && y < by + 4f && Mathf.Abs(x - bx) < 9f - (y - by) * 0.7f, dark, 1f, null, 0f);
            cv.Piece((x, y) => inWindow(x, y) && Capsule(bx + 8f, by + 1f, bx + 10f, by - 5f, 0.9f)(x, y), dark, 0.6f, null, 0f);
            cv.Piece((x, y) => inWindow(x, y) && x < bx + 1f && y > by - 12f && y < by - 0.5f && x > bx - 7f + (by - y) * 0.45f, C(0.70f, 0.72f, 0.82f), 0.6f, null, 0f);
            cv.Piece((x, y) => inWindow(x, y) && Ellipse(lantern.x, lantern.y, 1.7f, 1.9f)(x, y), frame % 3 == 0 ? C(1f, 0.80f, 0.40f) : C(1f, 0.90f, 0.56f), 0.4f, null, 0f);
            CoralPots(cv, 0.62f);

            return Moonlit(cv.Finish(C(0.15f, 0.11f, 0.09f), 0.4f), 112f, 30f, 134);
        }

        /// <summary>Ajoute la tache de lune au sol, à la place de celle du soleil (mêmes repères que <see cref="Floor"/>, coupée en <paramref name="end"/>).</summary>
        private static Color[,] Moonlit(Color[,] night, float sunX, float sunHalf, int end)
        {
            for (int y = WallBottom + 1; y < WallBottom + 74 && y < end; y++)
            {
                float depth = y - WallBottom;
                for (int x = 0; x < Width; x++)
                {
                    if (Mathf.Abs(x - sunX - depth * 0.35f) >= sunHalf - depth * 0.12f) continue;
                    int py = Height - 1 - y;
                    if (night[x, py].a < 0.01f) night[x, py] = C(0.50f, 0.58f, 0.86f, 0.30f);
                }
            }

            return night;
        }

        /// <summary>Les pots de fleurs sur l'appui de la fenêtre (<paramref name="light"/> : 1 le jour, plus sombres la nuit).</summary>
        private static void CoralPots(VolumeCanvas cv, float light)
        {
            foreach ((float fx, Color petal) in new[] { (92f, Cream), (99f, C(0.97f, 0.78f, 0.28f)), (128f, Cream), (135f, C(0.98f, 0.60f, 0.66f)) })
            {
                cv.Piece(Box(fx - 3f, 60f, fx + 3f, 66f), Darker(C(0.78f, 0.42f, 0.28f), light), 1.4f);
                cv.Piece(Ellipse(fx, 57f, 3.6f, 3f), Darker(Leaf, light), 1.6f);
                cv.Piece(Ellipse(fx, 56f, 1.9f, 1.8f), Darker(petal, light), 1f);
            }
        }

        private static void CoralInside(VolumeCanvas cv)
        {
            Color red = C(0.86f, 0.28f, 0.24f), yellow = C(0.97f, 0.78f, 0.28f), orange = C(1f, 0.56f, 0.18f);

            // Murs de pierres de corail sous la chaux, soubassement turquoise.
            BackWall(cv, Lime, (x, y, c) =>
            {
                if (y > 62) return y == 63 ? Cream : (x * 3 + y * 7) % 29 == 0 ? Darker(Turquoise, 0.88f) : Turquoise;
                int row = y / 12, u = x + row * 13 + (int)(Mathf.PerlinNoise(row * 3.1f, 0.4f) * 9f);
                if (y % 12 == 0 || u % 25 == 0) return Darker(c, 0.90f);
                return Mathf.PerlinNoise(x * 0.45f, y * 0.45f) > 0.74f ? Darker(c, 0.93f) : c;   // les petits trous du corail
            }, CoconutWood);
            Floor(cv, C(0.90f, 0.82f, 0.66f), (x, y, c) =>
            {
                Color p = (x * 13 + y * 7) % 37 == 0 ? Darker(c, 0.88f) : (x * 5 + y * 17) % 61 == 0 ? Cream : (x * 3 + y * 5) % 97 < 2 ? C(0.96f, 0.76f, 0.70f) : c;
                float u = (x - 52f) / 32f, v = (y - 178f) / 5f;
                return u * u + v * v < 1f ? Darker(p, 0.84f) : p;   // l'ombre de la balancelle
            }, 112f, 30f);   // sable de corail tassé
            cv.Piece(Box(-1, -1, Width + 1, 7), CoconutWood, 2.5f, (x, y, c) => x % 41 < 2 ? Darker(c, 0.62f) : (x + y * 9) % 17 == 0 ? Darker(c, 0.84f) : c);

            // ---------- La fenêtre sur le lagon, volets turquoise ----------
            cv.Piece(Box(79, 23, 145, 65), CoconutWood, 2f);
            cv.Piece(Box(82, 26, 142, 62), C(0.56f, 0.84f, 0.98f), 0.3f, (x, y, c) =>
            {
                if (Mathf.Abs(x - 112f) <= 1f) return CoconutWood;
                if (y < 44) return Ellipse(96f, 33f, 7f, 2.4f)(x, y) || Ellipse(130f, 37f, 6f, 2f)(x, y) ? Color.white : Color.Lerp(C(0.46f, 0.78f, 0.98f), C(0.84f, 0.95f, 1f), (y - 26f) / 18f);
                if (y < 47) return C(0.10f, 0.46f, 0.72f);
                return (x * 3 + y * 5) % 17 < 2 ? C(0.80f, 1f, 0.96f) : Color.Lerp(C(0.10f, 0.66f, 0.76f), C(0.40f, 0.92f, 0.84f), (y - 47f) / 14f);
            }, 0.1f);
            foreach (float vx in new[] { 68f, 145f }) cv.Piece(Box(vx, 23f, vx + 11f, 65f), Turquoise, 1.6f, (x, y, c) => (y - 23) % 5 == 0 ? Darker(c, 0.7f) : c);
            CoralPots(cv, 1f);

            // ---------- Le coin cuisine : réchaud, marmite de soupe au thon, étagère aux épices, bananes ----------
            cv.Piece(Box(10, 84, 62, 114), Lime, 2.4f, (x, y, c) => (y - 84) % 10 == 0 || (x + (y - 84) / 10 * 9) % 18 == 0 ? Darker(c, 0.84f) : c);
            cv.Piece(Box(8, 80, 64, 87), CoconutWood, 1.8f);
            cv.Piece(Box(16, 94, 36, 114), C(0.42f, 0.27f, 0.17f), 1f);
            cv.Piece(Ellipse(26f, 108f, 7f, 6f), C(0.58f, 0.38f, 0.22f), 3f, (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 0.75f) : c);   // noix de coco sous le plan
            cv.Piece(Box(40, 94, 58, 112), Turquoise, 1.6f, (x, y, c) => x == 49 ? Darker(c, 0.7f) : c);
            cv.Piece(Box(23, 80, 43, 82), C(0.20f, 0.20f, 0.23f), 0.8f);
            cv.Piece(Union(Box(22, 63, 44, 77), Ellipse(33f, 76f, 11f, 3f)), C(0.66f, 0.68f, 0.72f), 4f, (x, y, c) => x < 26 && y > 65 ? Darker(c, 1.2f) : c);
            cv.Piece(Ellipse(33f, 63f, 11f, 3f), C(0.92f, 0.66f, 0.34f), 1f, (x, y, c) => (x * 3 + y * 5) % 11 == 0 ? Leaf : (x + y * 3) % 9 == 0 ? red : c);
            cv.Piece(Union(Box(18, 66, 23, 68), Box(43, 66, 48, 68)), C(0.36f, 0.36f, 0.40f), 0.8f);
            cv.Piece(Box(51, 72, 60, 81), Cream, 1.8f, (x, y, c) => y == 76 ? C(0.24f, 0.46f, 0.78f) : c);
            cv.Piece(Capsule(58f, 72f, 61f, 63f, 0.7f), CoconutWood, 0.6f);
            cv.Piece(Box(10, 40, 62, 43), CoconutWood, 1.2f);
            foreach ((float jx, Color spice) in new[] { (15f, red), (24f, yellow), (33f, C(0.50f, 0.30f, 0.16f)), (42f, orange), (51f, Leaf) })
            {
                cv.Piece(Box(jx - 3f, 30f, jx + 4f, 40f), spice, 1.8f, (x, y, c) => y < 33 ? Cream : c);
            }

            cv.Piece(Capsule(56f, 6f, 56f, 13f, 1f), C(0.44f, 0.54f, 0.24f), 0.8f);   // régime de bananes, pendu à la poutre
            for (int row = 0; row < 2; row++)
            {
                for (int k = 0; k < 4; k++)
                {
                    float d = k - 1.5f, by = 14f + row * 6f;
                    cv.Piece(Union(Capsule(56f + d * 2.4f, by, 56f + d * 4.4f, by + 5f, 1.7f), Capsule(56f + d * 4.4f, by + 5f, 56f + d * 4.6f, by + 8f, 1.3f)), row == 0 ? yellow : C(0.94f, 0.80f, 0.30f), 1.6f);
                    cv.Dot((int)(56f + d * 4.6f), (int)(by + 9f), C(0.34f, 0.24f, 0.12f));
                }
            }

            // ---------- Le bac à boutures d'Aïcha, sur sa table ----------
            cv.Piece(Box(150, 92, 214, 99), CoconutWood, 2f);
            foreach (float lx in new[] { 155f, 209f }) cv.Piece(Box(lx - 2.5f, 98f, lx + 2.5f, 118f), Darker(CoconutWood, 0.86f), 1.4f);
            cv.Piece(Box(154, 60, 211, 93), C(0.30f, 0.30f, 0.34f), 1.6f);
            cv.Piece(Box(157, 63, 208, 91), C(0.24f, 0.68f, 0.82f), 0.4f, (x, y, c) => y < 65 ? C(0.86f, 1f, 1f) : y > 87 ? (x * 3 + y) % 5 == 0 ? Cream : C(0.92f, 0.84f, 0.66f) : Color.Lerp(C(0.42f, 0.86f, 0.92f), C(0.12f, 0.46f, 0.70f), (y - 65f) / 24f), 0.2f);
            cv.Piece(Box(155, 56, 210, 61), C(0.22f, 0.22f, 0.26f), 1.4f, (x, y, c) => y == 60 ? C(0.80f, 0.92f, 1f) : c);   // la rampe de lumière
            int n = 0;
            foreach (float cx in new[] { 163f, 173f, 183f, 193f })
            {
                Color tint = n == 0 ? C(0.96f, 0.46f, 0.58f) : n == 1 ? C(0.64f, 0.46f, 0.92f) : n == 2 ? C(0.98f, 0.74f, 0.26f) : C(0.40f, 0.86f, 0.62f);
                cv.Piece(Box(cx - 3f, 86f, cx + 3f, 89f), Cream, 0.8f);
                for (int k = 0; k < 4; k++)
                {
                    float a = Mathf.PI * (0.2f + 0.6f * k / 3f), len = 6f + (k * 5 + n) % 3;
                    cv.Piece(Capsule(cx, 86f, cx - Mathf.Cos(a) * len * 0.8f, 86f - Mathf.Sin(a) * len, 1.1f), tint, 1f);
                }

                n++;
            }

            cv.Piece(Box(162, 101, 184, 112), C(0.94f, 0.92f, 0.86f), 1f, (x, y, c) => y % 3 == 0 && x > 164 && x < 182 ? C(0.44f, 0.56f, 0.72f) : c);   // son carnet de mesures, pendu à un clou
            cv.Piece((x, y) => y > 107f && y < 122f && Mathf.Abs(x - 197f) < 8f - (y - 107f) * 0.16f, orange, 3f, (x, y, c) => y == 111 ? Darker(c, 0.72f) : c);   // un seau et son anse
            cv.Piece(Ellipse(197f, 107f, 8f, 2.4f), C(0.36f, 0.78f, 0.90f), 0.8f);
            for (int k = 0; k < 9; k++) cv.Dot((int)(197f - Mathf.Cos(k / 8f * Mathf.PI) * 8f), (int)(107f - Mathf.Sin(k / 8f * Mathf.PI) * 7f), C(0.34f, 0.34f, 0.38f));

            // Carte du récif épinglée, punaises des boutures.
            cv.Piece(Box(170, 14, 206, 42), C(0.98f, 0.94f, 0.82f), 0.8f, (x, y, c) =>
            {
                float ring = Mathf.Sqrt(Mathf.Pow((x - 188f) / 13f, 2f) + Mathf.Pow((y - 28f) / 9f, 2f));
                if ((x == 184 && y == 26) || (x == 191 && y == 30) || (x == 188 && y == 24)) return red;
                return ring > 0.84f && ring < 1.12f ? C(0.96f, 0.74f, 0.44f) : ring <= 0.84f ? C(0.46f, 0.88f, 0.86f) : x < 172 || x > 203 || y < 16 || y > 39 ? c : C(0.36f, 0.66f, 0.88f);
            });

            // ---------- Le coin plongée : combinaison, tuba, bouteille, palmes ----------
            cv.Piece(Box(224, 14, 282, 18), CoconutWood, 1.2f);
            cv.Piece(Union(Box(232, 22, 250, 50), Ellipse(241f, 23f, 7f, 3f), Capsule(233f, 25f, 228f, 46f, 3f), Capsule(249f, 25f, 254f, 46f, 3f), Box(232, 48, 240, 74), Box(242, 48, 250, 74)), C(0.18f, 0.22f, 0.32f), 3f,
                (x, y, c) => Mathf.Abs(x - 241) < 1 && y < 48 ? C(0.60f, 0.64f, 0.70f) : (x < 236 || x > 246) && y > 24 && y < 48 ? C(0.20f, 0.66f, 0.72f) : c);
            foreach (float px in new[] { 263f, 275f })
            {
                cv.Piece((x, y) => y > 22f && y < 56f && Mathf.Abs(x - px) < (y < 34f ? 2.6f : 2.6f + (y - 34f) * 0.14f), yellow, 2f, (x, y, c) => y > 36 && x % 3 == 0 ? Darker(c, 0.78f) : y < 30 ? C(0.20f, 0.20f, 0.24f) : c);
            }

            cv.Piece(Union(Box(262, 82, 276, 116), Ellipse(269f, 82f, 7f, 5f)), C(0.94f, 0.94f, 0.96f), 4f, (x, y, c) => y >= 94 && y <= 98 ? orange : c);
            cv.Piece(Box(266, 72, 272, 79), C(0.40f, 0.42f, 0.46f), 1.2f);
            cv.Piece(Box(222, 88, 258, 116), CoconutWood, 2.2f, (x, y, c) => y == 101 || x == 240 ? Darker(c, 0.62f) : c);   // la commode
            cv.Piece(Box(219, 84, 261, 90), Darker(CoconutWood, 1.14f), 1.6f);
            cv.Piece(Box(225, 71, 237, 84), CoconutWood, 1f, (x, y, c) => x < 227 || x > 234 || y < 73 || y > 81 ? c : Ellipse(229f, 77f, 1.6f, 2f)(x, y) ? C(0.44f, 0.27f, 0.18f) : Ellipse(233f, 78f, 1.6f, 2f)(x, y) ? C(0.36f, 0.22f, 0.15f) : y > 79 ? orange : C(0.66f, 0.90f, 0.94f));   // photo du frère et de la soeur
            cv.Piece(Ellipse(248f, 80f, 6f, 4f), C(0.98f, 0.78f, 0.70f), 2.6f, (x, y, c) => (x + y / 2) % 3 == 0 ? Darker(c, 0.84f) : c);   // grand coquillage

            // ---------- La balancelle : son portique (le siège est dans le calque lent), le panier ----------
            foreach (float px in new[] { 16f, 88f })
            {
                cv.Piece(Union(Capsule(px, 128f, px - 5f, 182f, 1.8f), Capsule(px, 128f, px + 5f, 182f, 1.8f)), Darker(CoconutWood, 0.9f), 1.6f);
            }

            cv.Piece(Capsule(12f, 129f, 92f, 129f, 2.4f), CoconutWood, 2f, (x, y, c) => x % 13 == 0 ? Darker(c, 0.7f) : c);

            // ---------- La natte tressée (« thundu kunaa ») : noir, safran et paille ----------
            cv.Piece(Box(108, 136, 192, 178), C(0.88f, 0.76f, 0.50f), 0.8f, (x, y, c) =>
            {
                int u = x - 108, v = y - 136;
                if (u < 3 || u > 80 || v < 3 || v > 38) return C(0.20f, 0.16f, 0.14f);
                if (u < 7 || u > 76 || v < 7 || v > 34) return C(0.86f, 0.54f, 0.18f);
                int diamond = (Mathf.Abs((u + 4) % 23 - 11) + Mathf.Abs(v - 20));
                return diamond == 9 || diamond == 5 ? C(0.24f, 0.18f, 0.15f) : diamond < 4 ? C(0.86f, 0.54f, 0.18f) : (u + v) % 2 == 0 ? Darker(c, 0.93f) : c;
            });

            // ---------- Les tambours de Yassir, les baguettes, la pyramide de noix de coco ----------
            foreach ((float dx, float bottom, float r, float h, Color band) in new[] { (262f, 184f, 12f, 30f, red), (232f, 186f, 9f, 22f, Turquoise), (250f, 200f, 8f, 16f, yellow) })
            {
                float top = bottom - h;
                cv.Piece((x, y) => y > top && y < bottom && Mathf.Abs(x - dx) < r - 1f + Mathf.Sin((y - top) / h * Mathf.PI) * 2.4f, CoconutWood, 4f, (x, y, c) => Mathf.Abs(y - (top + bottom) * 0.5f) < 2.5f ? band : (x + (y < (top + bottom) * 0.5f ? y : -y) + 400) % 7 == 0 ? Cream : c);
                cv.Piece(Ellipse(dx, top, r, r * 0.36f), Darker(CoconutWood, 0.7f), 1f);
                cv.Piece(Ellipse(dx, top - 0.6f, r - 1.6f, r * 0.36f - 0.8f), C(0.95f, 0.88f, 0.72f), 0.8f);
            }

            foreach ((float nx, float ny) in new[] { (206f, 202f), (216f, 203f), (211f, 195f) })
            {
                cv.Piece(Ellipse(nx, ny, 5.4f, 5f), C(0.48f, 0.31f, 0.18f), 4f, (x, y, c) => (x * 3 + y * 5) % 7 == 0 ? Darker(c, 0.74f) : c);
            }

            cv.Piece(Ellipse(20f, 202f, 10f, 7f), C(0.86f, 0.72f, 0.46f), 3f, (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 0.78f) : c);   // panier de serviettes
            cv.Piece(Union(Ellipse(16f, 195f, 5f, 3.6f), Ellipse(24f, 195f, 5f, 3.6f)), Turquoise, 2f, (x, y, c) => x > 19 ? C(0.98f, 0.62f, 0.52f) : c);
        }
    }
}
