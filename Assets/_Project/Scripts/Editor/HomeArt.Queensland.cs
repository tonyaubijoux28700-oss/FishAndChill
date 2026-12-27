using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La maison sur pilotis de Tilly et de son grand-père Barnaby, sur la Grande Barrière (modèle <see cref="Queenslander"/>) : murs
    /// de lattes vert pâle, ventilateur au plafond, coin clinique (radio de tortue sur sa plaque lumineuse, bébé tortue dans sa
    /// bassine, bébé kangourou dans son sac), et souvenirs de Barnaby (photo du crocodile au chapeau, gants de boxe, bottes habitées).
    /// </summary>
    public static partial class HomeArt
    {
        public const int Queenslander = 12;

        private static readonly Color Mint = C(0.78f, 0.88f, 0.80f);
        private static readonly Color RedGum = C(0.56f, 0.30f, 0.20f);
        private static readonly Color Khaki = C(0.62f, 0.52f, 0.34f);

        private static bool InBushWindow(float x, float y) => x > 84f && x < 144f && y > 26f && y < 62f && Mathf.Abs(x - 114f) > 1.6f;

        /// <summary>Le ventilateur qui tourne, la flamme et la vapeur de la gamelle, le bébé tortue, la radio qui grésille (calque rapide).</summary>
        private static void QueenslandFast(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / FastFrames;
            for (int k = 0; k < 4; k++)
            {
                float a = k * Mathf.PI * 0.5f + frame * Mathf.PI / 8f, ex = 188f + Mathf.Cos(a) * 26f, ey = 13f + Mathf.Sin(a) * 3.4f;
                cv.Piece(Capsule(188f + Mathf.Cos(a) * 5f, 13f + Mathf.Sin(a) * 0.8f, ex, ey, 1.7f), C(0.72f, 0.50f, 0.32f), 1.2f);
            }

            cv.Piece(Ellipse(188f, 12.6f, 5f, 3f), C(0.86f, 0.74f, 0.42f), 2f);
            for (int k = 0; k < 4; k++) cv.Piece(Capsule(50f + k * 3f, 82f, 50f + k * 3f, 79.6f - Mathf.Sin(turn + k * 1.7f), 0.9f), k % 2 == 0 ? C(0.36f, 0.66f, 1f) : C(1f, 0.70f, 0.26f), 0.6f, null, 0f);
            for (int k = 0; k < 3; k++)
            {
                float t = ((k + frame / (float)FastFrames) % 3f) / 3f;
                if (t < 0.9f) cv.Piece(Ellipse(55f + Mathf.Sin(t * 5f + k) * 2f, 62f - t * 18f, 1.4f + t * 1.8f, 1.2f + t * 1.4f), C(0.95f, 0.96f, 0.95f), 2f, null, 0f);
            }

            // Le bébé tortue pagaie dans sa bassine.
            float bx = 199f + Mathf.Cos(turn) * 3f, by = 86f + Mathf.Sin(turn) * 0.8f, paddle = Mathf.Sin(turn * 2f) * 1.6f;
            foreach (float s in new[] { -1f, 1f }) cv.Piece(Capsule(bx + 1f, by + s * 1.4f, bx + 2f + paddle, by + s * 3.6f, 0.8f), C(0.34f, 0.46f, 0.34f), 0.5f, null, 0f);
            cv.Piece(Ellipse(bx + 4f, by, 1.5f, 1.3f), C(0.40f, 0.52f, 0.38f), 0.8f);
            cv.Piece(Ellipse(bx, by, 3.4f, 2.3f), C(0.30f, 0.38f, 0.26f), 1.4f, (x, y, c) => x % 2 == 0 ? Darker(c, 1.4f) : c);
            for (int k = 0; k < 2; k++)   // les notes de la radio
            {
                float t = ((k + frame / (float)FastFrames) % 2f) / 2f;
                int nx = (int)(263f + Mathf.Sin(t * 6f + k * 2f) * 3f), ny = (int)(72f - t * 14f);
                for (int j = 0; j < 4; j++) cv.Dot(nx + 1, ny - j, C(0.20f, 0.22f, 0.26f));
                cv.Dot(nx, ny, C(0.20f, 0.22f, 0.26f));
                cv.Dot(nx + 2, ny - 3, C(0.20f, 0.22f, 0.26f));
            }
        }

        /// <summary>Le kangourou qui passe dehors, le bébé dans son sac, le crabe dans son casier, le serpent dans la botte (calque lent).</summary>
        private static void QueenslandSlow(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / SlowFrames, sway = Mathf.Sin(turn);

            // Le kangourou, de bond en bond.
            float kx = 76f + frame / (float)SlowFrames * 78f, ky = 51f - (frame % 2 == 1 ? 6f : 0f);
            Color roo = C(0.68f, 0.40f, 0.24f);
            var shape = Union(Ellipse(kx, ky, 3.6f, 4.6f), Capsule(kx + 1f, ky - 3f, kx + 3f, ky - 8f, 1.5f), Ellipse(kx + 4.4f, ky - 9f, 2.4f, 1.5f), Capsule(kx + 2.6f, ky - 9f, kx + 1.8f, ky - 13f, 0.8f),
                Capsule(kx - 2f, ky + 2f, kx - 10f, ky + (frame % 2 == 1 ? 1f : 5f), 1.1f), Capsule(kx, ky + 3f, kx + (frame % 2 == 1 ? -4f : 4f), ky + 6f, 1.2f));
            cv.Piece((x, y) => InBushWindow(x, y) && shape(x, y), roo, 1.6f, null, 0f);

            // Le bébé kangourou : il sort la tête du sac, puis se cache.
            float peek = 2.5f + sway * 2.5f;
            Color joey = C(0.76f, 0.54f, 0.36f);
            foreach (float s in new[] { -1f, 1f }) cv.Piece(Capsule(229f + s * 2f, 48f - peek, 229f + s * 4.4f, 41f - peek, 1.5f), joey, 1f, (x, y, c) => y > 43 - peek && Mathf.Abs(x - 229f - s * 3f) < 1f ? C(0.96f, 0.72f, 0.66f) : c);
            cv.Piece(Ellipse(229f, 51f - peek, 4.6f, 4.2f), joey, 2.4f);
            cv.Dot(227, (int)(50f - peek), Color.black);
            cv.Dot(231, (int)(50f - peek), Color.black);
            cv.Dot(229, (int)(53f - peek), C(0.24f, 0.15f, 0.12f));
            cv.Piece((x, y) => y > 51f && y < 74f && Mathf.Abs(x - 229f - sway * (y - 51f) * 0.03f) < 7f + (y - 51f) * 0.12f - (y > 70f ? (y - 70f) * 1.2f : 0f), C(0.92f, 0.62f, 0.66f), 3.4f,
                (x, y, c) => (x + y * 2) % 11 == 0 && y % 3 == 0 ? Cream : y < 54 ? Darker(c, 0.82f) : c);

            // Le crabe de palétuvier agite ses pinces dans son casier.
            Color crab = C(0.30f, 0.44f, 0.36f);
            foreach (float s in new[] { -1f, 1f })
            {
                float lift = (s > 0f ? sway : -sway) * 2f;
                cv.Piece(Union(Capsule(248f + s * 5f, 176f, 248f + s * 9f, 171f - lift, 1.4f), Ellipse(248f + s * 9f, 169f - lift, 2.8f, 2.4f)), C(0.44f, 0.56f, 0.40f), 1.4f);
            }

            cv.Piece(Ellipse(248f, 177f, 7f, 4.4f), crab, 2.6f, (x, y, c) => (x + y) % 5 == 0 ? Darker(c, 0.8f) : c);
            cv.Dot(246, 172, Color.black);
            cv.Dot(250, 172, Color.black);
            for (int k = 0; k < 6; k++) cv.Piece(Capsule(233f + k * 6f, 163f, 233f + k * 6f, 185f, 0.8f), C(0.86f, 0.88f, 0.88f), 0.6f, null, 0f);   // les barreaux, devant

            // Un petit serpent sort de la botte pour voir qui entre.
            float sn = 3f + sway * 3f;
            Color snake = C(0.42f, 0.66f, 0.28f);
            cv.Piece(Union(Capsule(24f, 192f, 24f + sway * 1.6f, 188f - sn, 1.5f), Ellipse(25f + sway * 1.6f, 187f - sn, 2.6f, 1.8f)), snake, 1.4f, (x, y, c) => y % 3 == 0 ? Darker(c, 0.74f) : c);
            cv.Dot((int)(26f + sway * 1.6f), (int)(186f - sn), Color.black);
            if (frame % 3 == 0) { cv.Dot((int)(28f + sway * 1.6f), (int)(187f - sn), C(0.92f, 0.24f, 0.30f)); cv.Dot((int)(29f + sway * 1.6f), (int)(187f - sn), C(0.92f, 0.24f, 0.30f)); }
        }

        /// <summary>La nuit dans la fenêtre de Tilly et Barnaby (même principe que <see cref="CoralNight"/>) : lune, étoiles, roussettes qui passent.</summary>
        public static Color[,] QueenslandNight(int frame)
        {
            var cv = new VolumeCanvas(Width, Height);
            Color moonlight = C(0.96f, 0.95f, 0.82f);
            cv.Piece(Box(84, 26, 144, 62), C(0.08f, 0.12f, 0.28f), 0.3f, (x, y, c) =>
            {
                if (Mathf.Abs(x - 114f) <= 1f) return Darker(Cream, 0.62f);
                float moon = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(98f, 36f)), hill = BushLine(x);
                if (y > hill) return y < hill + 1.5f ? C(0.14f, 0.22f, 0.26f) : (x * 7 + y * 5) % 13 == 0 ? C(0.13f, 0.21f, 0.22f) : C(0.08f, 0.15f, 0.18f);
                if (GumTree(x, y)) return C(0.04f, 0.08f, 0.13f);
                if (moon < 5.4f) return Mathf.PerlinNoise(x * 0.5f, y * 0.5f) > 0.62f ? C(0.82f, 0.82f, 0.72f) : moonlight;
                Color p = Color.Lerp(C(0.05f, 0.06f, 0.19f), C(0.20f, 0.20f, 0.44f), (y - 26f) / 26f);
                p = Color.Lerp(p, C(0.50f, 0.54f, 0.76f), Mathf.Clamp01(1f - (moon - 5.4f) / 8f) * 0.45f);
                int star = System.Array.IndexOf(BushStars, (x, y));
                return star < 0 ? p : (star + frame / 2) % 4 == 0 ? C(0.46f, 0.50f, 0.74f) : star < 5 ? Color.white : C(0.78f, 0.84f, 1f);
            }, 0.02f);

            for (int k = 0; k < 3; k++)   // les roussettes, grandes chauves-souris, vont dîner
            {
                float bx = 80f + Mathf.Repeat(frame / (float)NightFrames + k * 0.12f, 1f) * 70f, by = 33f + k * 4f + Mathf.Sin(frame + k) * 0.8f, flap = (frame + k) % 2 == 0 ? -2.6f : 1.8f;
                var bat = Union(Ellipse(bx, by, 1.4f, 1.6f), Capsule(bx, by, bx - 3.4f, by + flap * 0.4f, 0.9f), Capsule(bx - 3.4f, by + flap * 0.4f, bx - 6f, by + flap, 0.6f), Capsule(bx, by, bx + 3.4f, by + flap * 0.4f, 0.9f), Capsule(bx + 3.4f, by + flap * 0.4f, bx + 6f, by + flap, 0.6f));
                cv.Piece((x, y) => InBushWindow(x, y) && bat(x, y), C(0.03f, 0.03f, 0.07f), 0.4f, null, 0f);
            }

            return Moonlit(cv.Finish(C(0.15f, 0.11f, 0.09f), 0.4f), 114f, 30f, 134);
        }

        // La Croix du Sud à droite, puis des étoiles semées.
        private static readonly (int X, int Y)[] BushStars =
        {
            (128, 29), (128, 40), (123, 34), (133, 35), (131, 37), (87, 29), (90, 34), (94, 28), (105, 30), (108, 36), (111, 28), (118, 29), (119, 41), (137, 30), (106, 43), (88, 42),
        };

        /// <summary>L'horizon de brousse vu par la fenêtre.</summary>
        private static float BushLine(float x) => 51f + Mathf.Sin(x * 0.12f) * 1.6f;

        /// <summary>L'eucalyptus dehors, à droite de la fenêtre.</summary>
        private static bool GumTree(float x, float y) => Capsule(139f, 53f, 137f, 40f, 1.1f)(x, y) || Capsule(137f, 41f, 132f, 36f, 0.7f)(x, y) || Ellipse(138f, 36f, 5.4f, 3f)(x, y) || Ellipse(131f, 35f, 3.4f, 2f)(x, y);

        private static void QueenslandInside(VolumeCanvas cv)
        {
            Color white = C(0.96f, 0.96f, 0.92f), red = C(0.84f, 0.26f, 0.22f), steel = C(0.70f, 0.74f, 0.78f);

            // Murs de lattes, frise blanche ajourée, soubassement plus sombre ; plancher d'eucalyptus rouge.
            BackWall(cv, Mint, (x, y, c) =>
            {
                if (y > 7 && y < 14) return x % 8 == 4 && y > 8 && y < 13 ? Darker(c, 0.6f) : (x + 4) % 8 < 2 && y == 10 ? Darker(c, 0.7f) : white;
                if (y == 14 || y == 60 || y == 61) return y == 61 ? Darker(white, 0.8f) : white;
                Color p = y > 61 ? Darker(c, 0.86f) : c;
                return x % 6 == 0 ? Darker(p, 0.84f) : x % 6 == 1 ? Darker(p, 1.06f) : p;
            }, white);
            Floor(cv, C(0.66f, 0.40f, 0.27f), Planks(C(0.76f, 0.50f, 0.34f)), 114f, 30f);
            cv.Piece(Box(-1, -1, Width + 1, 7), white, 2.5f, (x, y, c) => x % 47 < 2 ? Darker(c, 0.8f) : c);

            // ---------- La fenêtre à persiennes, la brousse dehors ----------
            cv.Piece(Box(81, 23, 147, 65), white, 2f);
            cv.Piece(Box(84, 26, 144, 62), C(0.60f, 0.86f, 0.98f), 0.3f, (x, y, c) =>
            {
                if (Mathf.Abs(x - 114f) <= 1f) return white;
                float hill = BushLine(x);
                if (y > hill) return (x * 3 + y * 7) % 11 == 0 ? C(0.60f, 0.70f, 0.32f) : y > hill + 6f ? C(0.80f, 0.46f, 0.28f) : C(0.48f, 0.62f, 0.32f);
                if (GumTree(x, y)) return y > 38 && x > 135 ? C(0.90f, 0.86f, 0.78f) : (x + y) % 3 == 0 ? C(0.42f, 0.56f, 0.40f) : C(0.34f, 0.48f, 0.34f);
                return Ellipse(97f, 33f, 7f, 2.2f)(x, y) ? Color.white : Color.Lerp(C(0.42f, 0.74f, 0.96f), C(0.92f, 0.95f, 0.88f), (y - 26f) / 26f);
            }, 0.1f);
            cv.Piece(Box(79, 63, 149, 68), white, 1.8f);
            foreach (float sx in new[] { 72f, 147f }) cv.Piece(Box(sx, 23f, sx + 9f, 63f), C(0.30f, 0.52f, 0.44f), 1.4f, (x, y, c) => (y - 23) % 4 == 0 ? Darker(c, 0.66f) : c);

            // ---------- Le frigo aux aimants, le coin cuisine ----------
            cv.Piece(Box(8, 28, 36, 114), C(0.96f, 0.90f, 0.72f), 4f, (x, y, c) => y == 54 ? Darker(c, 0.6f) : c);
            cv.Piece(Box(31, 36, 33, 48), steel, 0.8f);
            cv.Piece(Box(31, 60, 33, 80), steel, 0.8f);
            cv.Piece(Box(12, 60, 24, 74), white, 0.6f, (x, y, c) => Ellipse(18f, 68f, 3.6f, 2.6f)(x, y) ? C(0.40f, 0.70f, 0.36f) : x == 22 && y == 66 ? C(0.40f, 0.70f, 0.36f) : y < 63 ? C(0.98f, 0.80f, 0.26f) : c);   // le dessin de tortue de Tilly petite
            foreach ((int mx, int my, Color tint) in new[] { (18, 59, red), (13, 40, C(0.24f, 0.52f, 0.86f)), (21, 43, C(0.98f, 0.72f, 0.20f)), (15, 47, C(0.40f, 0.70f, 0.36f)) }) cv.Piece(Ellipse(mx, my, 1.5f, 1.5f), tint, 0.8f);
            cv.Piece(Box(38, 86, 72, 114), white, 2f, (x, y, c) => x == 55 ? Darker(c, 0.7f) : (x == 52 || x == 58) && y > 96 && y < 102 ? steel : c);
            cv.Piece(Box(36, 82, 74, 88), RedGum, 1.6f);
            cv.Piece(Box(47, 80, 63, 82), C(0.20f, 0.20f, 0.23f), 0.8f);
            cv.Piece(Union(Box(48, 67, 62, 79), Ellipse(55f, 78f, 7f, 2f)), C(0.34f, 0.34f, 0.37f), 3f, (x, y, c) => y == 70 ? Darker(c, 1.3f) : c);   // la gamelle noircie du thé de Barnaby
            cv.Piece(Ellipse(55f, 67f, 7f, 2f), C(0.50f, 0.26f, 0.14f), 0.6f);
            for (int k = 0; k <= 10; k++) cv.Dot(49 + k + (k > 5 ? 1 : 0), 66 - (int)(Mathf.Sin(k / 10f * Mathf.PI) * 7f), steel);
            cv.Piece(Box(64, 78, 73, 82), white, 1f);
            foreach (float lx in new[] { 66f, 71f }) cv.Piece(Box(lx - 2f, 73f, lx + 2f, 78f), C(0.36f, 0.20f, 0.14f), 1.2f, (x, y, c) => (x + y) % 2 == 0 ? Cream : c);   // gâteaux au chocolat et à la noix de coco

            // ---------- Le coin clinique de Tilly : radio de tortue, microscope, bassine ----------
            cv.Piece(Box(162, 22, 206, 54), C(0.26f, 0.28f, 0.32f), 1.6f);
            cv.Piece(Box(165, 25, 203, 51), C(0.14f, 0.30f, 0.44f), 0.2f, (x, y, c) =>
            {
                float u = (x - 182f) / 11f, v = (y - 38f) / 8f, d = u * u + v * v;
                Color bone = C(0.86f, 0.96f, 1f);
                if (d < 1f) return d > 0.80f || y == 38 || (x - 171) % 5 == 0 ? bone : C(0.40f, 0.62f, 0.76f);
                if (Ellipse(197f, 38f, 3.4f, 2.6f)(x, y)) return x == 198 && y == 37 ? c : bone;
                foreach (float s in new[] { -1f, 1f }) if (Capsule(188f, 38f + s * 7f, 184f, 38f + s * 11f, 0.9f)(x, y) || Capsule(173f, 38f + s * 6f, 169f, 38f + s * 9f, 0.7f)(x, y)) return bone;
                return x < 167 || x > 200 || y < 27 || y > 48 ? C(0.34f, 0.62f, 0.80f) : c;
            }, 0f);
            cv.Piece(Box(154, 92, 214, 98), white, 1.8f);
            foreach (float lx in new[] { 158f, 210f }) cv.Piece(Box(lx - 2f, 97f, lx + 2f, 118f), steel, 1.2f);
            cv.Piece(Box(160, 104, 208, 107), steel, 1f);
            foreach ((float jx, Color pill) in new[] { (166f, red), (175f, C(0.98f, 0.78f, 0.24f)), (184f, C(0.40f, 0.72f, 0.86f)) }) cv.Piece(Box(jx - 3f, 96f, jx + 3f, 104f), white, 1.4f, (x, y, c) => y > 98 && y < 102 ? pill : c);
            cv.Piece(Box(193, 97, 206, 104), white, 1.2f, (x, y, c) => (x == 199 || x == 200) && y > 98 && y < 103 || (y == 100 || y == 101) && x > 196 && x < 203 ? red : c);   // trousse de secours
            cv.Piece(Union(Box(158, 88, 172, 92), Capsule(168f, 88f, 169f, 78f, 1.6f), Capsule(169f, 78f, 163f, 73f, 1.8f)), C(0.24f, 0.26f, 0.32f), 1.6f);
            cv.Piece(Box(159, 83, 167, 85), steel, 0.6f);
            cv.Piece(Ellipse(199f, 87f, 14f, 6.4f), C(0.96f, 0.56f, 0.28f), 2.6f);
            cv.Piece(Ellipse(199f, 86f, 11f, 4.4f), C(0.36f, 0.78f, 0.90f), 0.4f, (x, y, c) => (x + y * 3) % 13 == 0 ? Color.white : c, 0f);
            cv.Piece(Capsule(229f, 36f, 229f, 40f, 1.2f), RedGum, 0.8f);   // le crochet du sac
            foreach (float s in new[] { -1f, 1f }) cv.Piece(Capsule(229f, 38f, 229f + s * 6.5f, 53f, 0.6f), C(0.80f, 0.50f, 0.54f), 0.5f, null, 0f);

            // ---------- Les souvenirs de Barnaby : la photo du crocodile, les gants de boxe, la radio ----------
            cv.Piece(Box(242, 18, 282, 44), RedGum, 1.8f);
            cv.Piece(Box(245, 21, 279, 41), C(0.86f, 0.78f, 0.60f), 0.2f, (x, y, c) =>
            {
                Color ink = C(0.38f, 0.28f, 0.18f);
                if (y > 36) return Darker(c, 0.76f);
                if (Capsule(249f, 35f, 268f, 33f, 2f)(x, y) || Capsule(266f, 33f, 275f, 34f, 1.2f)(x, y)) return x > 268 && y == 34 && x % 2 == 0 ? Cream : ink;
                if (Box(262, 26, 268, 30)(x, y) || (y == 30 && x > 258 && x < 272)) return Darker(ink, 0.7f);   // son chapeau, sur la tête du crocodile
                return (x * 5 + y * 3) % 19 == 0 ? Darker(c, 0.92f) : c;
            }, 0f);
            foreach (float gx in new[] { 252f, 264f })
            {
                cv.Piece(Capsule(258f, 47f, gx, 53f, 0.5f), white, 0.4f, null, 0f);
                cv.Piece(Union(Ellipse(gx, 60f, 5f, 5.4f), Ellipse(gx + (gx < 258f ? 4f : -4f), 58f, 2.2f, 2.8f)), red, 3f, (x, y, c) => y < 55 ? white : c);
            }

            cv.Piece(Box(238, 88, 282, 114), RedGum, 2.2f, (x, y, c) => y == 100 ? Darker(c, 0.6f) : (y == 94 || y == 107) && x > 256 && x < 264 ? C(0.86f, 0.70f, 0.36f) : c);
            cv.Piece(Box(235, 84, 285, 90), Darker(RedGum, 1.16f), 1.6f);
            cv.Piece(Box(250, 74, 274, 84), C(0.80f, 0.56f, 0.34f), 2f, (x, y, c) => x < 263 ? (x + y) % 2 == 0 ? Darker(c, 0.6f) : c : Ellipse(269f, 79f, 2.6f, 2.6f)(x, y) ? Cream : c);
            cv.Piece(Ellipse(243f, 80f, 4f, 4f), C(0.90f, 0.72f, 0.46f), 2f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.8f) : c);   // sa réserve de bouchons

            // ---------- Le fauteuil de Barnaby et sa couverture au crochet ----------
            cv.Piece(Box(16, 134, 66, 160), Khaki, 5f);
            cv.Piece(Box(20, 154, 62, 176), Darker(Khaki, 1.12f), 4f);
            cv.Piece(Box(12, 146, 23, 180), Darker(Khaki, 0.92f), 4f);
            cv.Piece(Box(59, 146, 70, 180), Darker(Khaki, 0.92f), 4f);
            Color[] wool = { red, C(0.98f, 0.76f, 0.26f), C(0.24f, 0.56f, 0.62f), C(0.46f, 0.66f, 0.34f) };
            cv.Piece(Box(27, 132, 55, 164), Cream, 1.4f, (x, y, c) => (x - 27) % 7 == 0 || (y - 132) % 7 == 0 ? c : wool[((x - 27) / 7 + (y - 132) / 7 * 2) % 4]);

            // ---------- Le tapis rond tressé ----------
            cv.Piece(Ellipse(146f, 158f, 42f, 23f), C(0.86f, 0.80f, 0.64f), 0.8f, (x, y, c) =>
            {
                float d = Mathf.Sqrt(Mathf.Pow((x - 146f) / 42f, 2f) + Mathf.Pow((y - 158f) / 23f, 2f));
                Color ring = d > 0.86f ? C(0.30f, 0.52f, 0.44f) : d > 0.66f ? c : d > 0.46f ? C(0.86f, 0.50f, 0.34f) : d > 0.24f ? c : C(0.30f, 0.52f, 0.44f);
                return (int)(Mathf.Atan2(y - 158f, x - 146f) * 14f + d * 9f + 60f) % 3 == 0 ? Darker(ring, 0.84f) : ring;
            });

            // ---------- Les bottes habitées, le casier à crabes ----------
            foreach (float bx in new[] { 24f, 38f })
            {
                cv.Piece(Union(Box(bx - 5f, 191f, bx + 5f, 206f), Ellipse(bx + 3f, 207f, 8f, 4f)), C(0.44f, 0.29f, 0.18f), 3f, (x, y, c) => x == (int)bx - 2 && y < 202 ? Darker(c, 0.66f) : y > 208 ? Darker(c, 0.6f) : c);
                cv.Piece(Ellipse(bx, 191f, 5f, 1.8f), C(0.16f, 0.10f, 0.08f), 0.4f);
            }

            cv.Piece(Box(230, 184, 266, 192), RedGum, 1.6f);
            cv.Piece(Box(230, 160, 266, 164), steel, 1.2f);
            cv.Piece(Box(231, 164, 265, 185), C(0.34f, 0.25f, 0.20f), 0.2f);
            cv.Piece(Capsule(240f, 160f, 256f, 156f, 0.7f), C(0.90f, 0.80f, 0.52f), 0.6f);
        }
    }
}
