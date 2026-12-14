using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Nurserie préhistorique du laboratoire, dans le style en volume (32 px par case, y compté depuis le haut) : la pièce de
    /// 18×9 cases, la cuve de réanimation, les bassins des petits (fond, puis vitre par-dessus le petit), le mobilier, le gros
    /// plan d'un bassin et le petit lui-même, tiré du dessin de l'adulte.
    /// </summary>
    public static class NurseryArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Tile = C(0.36f, 0.62f, 0.62f);
        private static readonly Color Floor = C(0.78f, 0.74f, 0.64f);
        private static readonly Color Brass = C(0.88f, 0.68f, 0.30f);
        private static readonly Color Copper = C(0.76f, 0.46f, 0.27f);
        private static readonly Color Wood = C(0.56f, 0.37f, 0.22f);
        private static readonly Color Iron = C(0.24f, 0.30f, 0.34f);
        private static readonly Color Stone = C(0.58f, 0.55f, 0.50f);
        private static readonly Color Sand = C(0.90f, 0.79f, 0.56f);
        private static readonly Color Water = C(0.34f, 0.72f, 0.76f);
        private static readonly Color WaterDeep = C(0.10f, 0.36f, 0.48f);
        private static readonly Color Amber = C(1f, 0.74f, 0.34f);

        // ---------- La pièce ----------

        public const int RoomWidth = 576;
        public const int RoomHeight = 288;
        private const int WallBottom = 112;

        /// <summary>Murs carrelés, hublots, tuyaux, sol de grès mouillé ; le mobilier est à part.</summary>
        public static Color[,] Room()
        {
            const int w = RoomWidth, h = RoomHeight;
            var cv = new VolumeCanvas(w, h);

            // Mur : carreaux émaillés décalés, frise de vagues, lambris sombre.
            cv.Piece(Box(-1, -1, w + 1, WallBottom), Tile, 1f, (x, y, c) =>
            {
                Color shade = Color.Lerp(Darker(c, 0.66f), c, y / 74f);
                int row = y / 8, col = (x + (row % 2) * 8) / 16;
                if (y % 8 == 0 || (x + (row % 2) * 8) % 16 == 0) return Darker(shade, 0.78f);
                float n = Hash(col, row);
                return n > 0.86f ? Darker(shade, 1.12f) : n < 0.14f ? Darker(shade, 0.88f) : shade;
            });
            cv.Piece(Box(-1, 74, w + 1, 88), C(0.92f, 0.86f, 0.70f), 1.5f, (x, y, c) =>
                y > 80.5f + Mathf.Sin(x * 0.2618f) * 2.6f ? C(0.16f, 0.40f, 0.48f) : c);
            cv.Piece(Box(-1, 88, w + 1, WallBottom), C(0.17f, 0.34f, 0.38f), 1.5f, (x, y, c) => x % 32 == 0 ? Darker(c, 0.6f) : x % 32 == 1 ? Darker(c, 1.2f) : c);
            cv.Piece(Box(-1, WallBottom - 5, w + 1, WallBottom + 1), C(0.10f, 0.20f, 0.23f), 1.5f);

            // Tuyaux d'eau chaude : deux rangs de cuivre, colliers.
            foreach (int py in new[] { 4, 13 })
            {
                cv.Piece(Box(-1, py, w + 1, py + 6), Copper, 3f, (x, y, c) => x % 64 < 5 ? Darker(Brass, 0.9f) : c);
            }

            // Sol de grès, carreaux clairs et sombres usés, joints, flaques.
            cv.Piece(Box(-1, WallBottom, w + 1, h + 1), Floor, 1f, (x, y, c) =>
            {
                int tx = x / 16, ty = (y - WallBottom) / 16;
                if (x % 16 == 0 || (y - WallBottom) % 16 == 0) return Darker(c, 0.66f);
                Color t = (tx + ty) % 2 == 0 ? c : Color.Lerp(c, C(0.38f, 0.58f, 0.58f), 0.62f);
                float n = Hash(tx * 3 + 1, ty * 7 + 2);
                t = n > 0.8f ? Darker(t, 0.92f) : n < 0.15f ? Darker(t, 1.07f) : t;
                if (Noise(x / 9f, y / 6f) < 0.24f) t = Darker(t, 0.92f);
                return y < WallBottom + 14 ? Darker(t, 0.8f) : t;
            }, 0.8f, 0.8f);
            foreach (Vector4 p in new[] { new Vector4(250, 204, 28, 7), new Vector4(268, 209, 16, 5), new Vector4(506, 236, 30, 8), new Vector4(60, 246, 22, 6) })
            {
                Vector4 q = p;
                cv.Piece(Ellipse(q.x, q.y, q.z, q.w), C(0.42f, 0.60f, 0.62f), 0.6f, (x, y, c) => (x - y * 2) % 23 < 2 ? C(0.66f, 0.82f, 0.84f) : c, 0.96f, 1f);
            }

            // Rigole et sa grille de fonte, le long des bassins.
            cv.Piece(Box(196, 176, 556, 184), Iron, 1.5f, (x, y, c) => x % 6 < 2 ? Darker(c, 0.45f) : c);

            // Hublots donnant sur la mer.
            foreach (float hx in new[] { 252f, 373f })
            {
                cv.Piece(Ellipse(hx, 46f, 15f, 15f), Brass, 4f);
                cv.Piece(Ellipse(hx, 46f, 11f, 11f), C(0.30f, 0.62f, 0.80f), 1.5f, (x, y, c) => y > 50 ? C(0.14f, 0.44f, 0.62f) : (x - y) % 13 < 2 ? C(0.80f, 0.94f, 1f) : c);
            }

            // Empreintes de petites pattes mouillées : l'un d'eux s'est sauvé.
            for (int i = 0; i < 9; i++)
            {
                float fx = 196f + i * 15f, fy = 228f + Mathf.Sin(i * 0.8f) * 9f + (i % 2) * 8f;
                cv.Piece(Union(Ellipse(fx, fy, 3.2f, 2.4f), Ellipse(fx + 4f, fy - 2.6f, 1.2f, 1f), Ellipse(fx + 5f, fy, 1.2f, 1f), Ellipse(fx + 4f, fy + 2.6f, 1.2f, 1f)),
                    C(0.42f, 0.52f, 0.52f), 0.6f, null, 1f, 0.9f);
            }

            // Bords de la pièce et tapis de sortie.
            cv.Piece(Union(Box(-1, -1, 7, h + 1), Box(w - 7, -1, w + 1, h + 1), Box(-1, h - 4, w + 1, h + 1)), C(0.10f, 0.17f, 0.20f), 2f);
            cv.Piece(Box(106, h - 13, 142, h - 4), C(0.20f, 0.44f, 0.50f), 2.5f, (x, y, c) => x < 110 || x > 138 ? Brass : (x + y) % 3 == 0 ? Darker(c, 0.82f) : c);
            return cv.Finish(C(0.10f, 0.16f, 0.20f), 0.35f);
        }

        // ---------- Cuve de réanimation ----------

        public const int VatWidth = 96;
        public const int VatHeight = 152;

        /// <summary>Socle de pierre cerclé de cuivre, cloche de verre, liquide d'ambre qui luit ; le fossile flotte dedans.</summary>
        public static Color[,] Vat(Color[,] fossil)
        {
            var cv = new VolumeCanvas(VatWidth, VatHeight);
            cv.Piece(Union(Box(5, 118, 91, 142), Ellipse(48f, 142f, 43f, 8f)), Stone, 6f,
                (x, y, c) => y == 130 || (x + (y > 130 ? 11 : 0)) % 22 == 0 ? Darker(c, 0.7f) : Noise(x / 4f, y / 3f) < 0.28f ? Darker(c, 0.88f) : c);
            cv.Piece(Union(Box(10, 106, 86, 120), Ellipse(48f, 120f, 38f, 6f)), Copper, 5f, (x, y, c) => x % 12 == 4 && y > 110 && y < 116 ? Amber : c);

            // Cloche : verre épais, liquide, halo au centre.
            Func<float, float, bool> Dome(float inset) => (x, y) => y >= 48f ? y < 110f && x > 15f + inset && x < 81f - inset : Ellipse(48f, 48f, 33f - inset, 28f - inset)(x, y);
            cv.Piece(Dome(0f), C(0.80f, 0.94f, 0.94f), 3f);
            cv.Piece(Dome(3.5f), Amber, 1f, (x, y, c) =>
            {
                if (y < 34) return C(0.24f, 0.36f, 0.40f);
                if (y < 36) return C(1f, 0.95f, 0.76f);
                float d = Mathf.Sqrt((x - 48f) * (x - 48f) / 900f + (y - 74f) * (y - 74f) / 2000f);
                return Color.Lerp(C(1f, 0.90f, 0.56f), C(0.72f, 0.32f, 0.16f), Mathf.Round(d * 6f) / 6f);
            }, 1f, 0.9f);
            foreach (Vector3 b in new[] { new Vector3(28, 92, 2f), new Vector3(31, 60, 2.6f), new Vector3(66, 52, 2.2f), new Vector3(70, 86, 1.6f), new Vector3(58, 44, 1.5f), new Vector3(38, 46, 1.3f) })
            {
                cv.Piece(Ellipse(b.x, b.y, b.z, b.z), C(1f, 0.96f, 0.80f), b.z, null, 1f);
            }

            // Chapeau, tuyau de cuivre, cerclage, manomètre.
            cv.Piece(Union(Box(40, 6, 56, 18), Ellipse(48f, 19f, 20f, 5f)), Copper, 4f);
            cv.Piece(Tube(Curve(new Vector2(54, 9), new Vector2(98, 4), new Vector2(89, 60), 24), 3f, 3f), Copper, 3f);
            cv.Piece(Tube(Curve(new Vector2(89, 58), new Vector2(92, 96), new Vector2(84, 114), 20), 3f, 3f), Copper, 3f);
            cv.Piece(Union(Box(13, 100, 83, 107), Box(13, 40, 17, 106), Box(79, 40, 83, 106)), Brass, 2.5f);
            cv.Piece(Ellipse(48f, 131f, 9f, 9f), Brass, 3f);
            cv.Piece(Ellipse(48f, 131f, 6f, 6f), C(0.96f, 0.94f, 0.84f), 1f);
            cv.Piece(Capsule(48f, 131f, 51.5f, 127.5f, 0.6f), C(0.80f, 0.18f, 0.14f), 0.5f, null, 1f, 1f);
            Color[,] art = cv.Finish(C(0.12f, 0.12f, 0.14f), 0.45f);
            if (fossil != null) Stamp(art, Shrink(fossil, 42, 42), 48, VatHeight - 72, false);
            Streak(art, 23, VatHeight - 94, VatHeight - 46, 3);
            return art;
        }

        // ---------- Bassin ----------

        public const int TankWidth = 112;
        public const int TankHeight = 112;

        /// <summary>Le bassin sans son petit : socle de pierre, eau, sable, décor de son époque. Éteint quand il est libre.</summary>
        public static Color[,] TankBack(int decor, bool lit)
        {
            const int w = TankWidth, h = TankHeight;
            var cv = new VolumeCanvas(w, h);
            cv.Piece(Box(3, 82, w - 3, h - 2), Stone, 4f,
                (x, y, c) => y == 97 || (x + (y > 97 ? 14 : 0)) % 28 == 0 ? Darker(c, 0.68f) : Noise(x / 4f, y / 3f) < 0.28f ? Darker(c, 0.88f) : c);
            cv.Piece(Box(5, 18, w - 5, 86), Iron, 2f);
            cv.Piece(Box(9, 22, w - 9, 84), Water, 1f, (x, y, c) =>
            {
                float t = (y - 22f) / 62f;
                Color water = Color.Lerp(c, WaterDeep, Mathf.Round(t * 7f) / 7f);
                if (lit && Mathf.Abs(x - w / 2f) < 10f + (y - 20f) * 0.6f) water = Color.Lerp(water, Amber, 0.24f * (1f - t));
                if (y < 25) water = C(0.86f, 0.97f, 0.96f);
                return lit ? water : Darker(water, 0.62f);
            }, 1f, 0.9f);
            cv.Piece((x, y) => x > 9 && x < w - 9 && y < 84 && y > 75f + Mathf.Sin(x * 0.09f + decor) * 2.4f, lit ? Sand : Darker(Sand, 0.66f), 2f,
                (x, y, c) => Hash(x, y) > 0.86f ? Darker(c, 0.82f) : c, 1f);
            if (lit) Decor(cv, decor, 9f, w - 9f, 80f, 0.46f);
            return cv.Finish(C(0.10f, 0.14f, 0.18f), 0.45f);
        }

        /// <summary>Ce qui passe devant le petit : cadre de laiton, lampe chauffante, plaque.</summary>
        public static Color[,] TankFront(bool lit)
        {
            const int w = TankWidth, h = TankHeight;
            var cv = new VolumeCanvas(w, h);
            Func<float, float, bool> hole = Box(9, 22, w - 9, 84), frame = Box(3, 15, w - 3, 88);
            cv.Piece((x, y) => frame(x, y) && !hole(x, y), Brass, 2.5f, (x, y, c) => y > 84 && x % 14 == 7 ? Darker(c, 0.6f) : c);
            cv.Piece(Poly(new Vector2(34, 16), new Vector2(42, 4), new Vector2(70, 4), new Vector2(78, 16)), C(0.68f, 0.26f, 0.18f), 4f);
            cv.Piece(Box(37, 14, 75, 18), lit ? C(1f, 0.95f, 0.72f) : C(0.34f, 0.32f, 0.30f), 1.5f, null, 1f, lit ? 1f : 0.42f);
            cv.Piece(Box(36, 92, 76, 104), Brass, 2f);
            cv.Piece(Box(39, 95, 73, 101), C(0.22f, 0.16f, 0.12f), 1f, (x, y, c) => lit && y == 98 && x > 43 && x < 69 && x % 6 != 0 ? C(0.98f, 0.86f, 0.56f) : c);
            return cv.Finish(C(0.14f, 0.12f, 0.12f), 0.45f);
        }

        /// <summary>Lis de mer, stromatolithes et grandes algues ; <paramref name="s"/> = échelle.</summary>
        private static void Decor(VolumeCanvas cv, int decor, float left, float right, float ground, float s)
        {
            float width = right - left;
            Func<float, float, bool> In(Func<float, float, bool> shape) => (x, y) => x > left && x < right && shape(x, y);

            // Lis de mer : tige annelée, calice, bras plumeux.
            void Crinoid(float at, float height, float lean, Color color)
            {
                float x0 = left + width * at;
                height *= s;
                lean *= s;
                var foot = new Vector2(x0, ground);
                var top = new Vector2(x0 + lean, ground - height);
                cv.Piece(In(Tube(Curve(foot, new Vector2(x0 - lean * 0.4f, ground - height * 0.5f), top, 24), 3.2f * s, 2.2f * s)), Darker(color, 0.82f), 2.5f * s,
                    (x, y, c) => s > 0.8f && y % 7 < 2 ? Darker(c, 0.72f) : c, 0.9f);
                for (int k = -4; k <= 4; k++)
                {
                    float a = k * 0.27f;
                    Vector2 tip = top + new Vector2(Mathf.Sin(a) * 40f, -Mathf.Cos(a) * 44f) * s;
                    Vector2 bend = top + new Vector2(Mathf.Sin(a * 1.7f) * 30f, -20f) * s;
                    cv.Piece(In(Tube(Curve(top, bend, tip, 20), 3.6f * s, 1.3f * s)), k % 2 == 0 ? color : Darker(color, 1.14f), 2.5f * s,
                        (x, y, c) => s > 0.8f && (x + y) % 5 == 0 ? Darker(c, 0.74f) : c, 0.9f);
                }

                cv.Piece(In(Ellipse(top.x, top.y, 8f * s, 7f * s)), color, 4f * s);
            }

            // Stromatolithe : coussin de pierre feuilleté, vert sur le dessus.
            void Stroma(float at, float rx, float ry)
            {
                float x0 = left + width * at;
                rx *= s;
                ry *= s;
                cv.Piece(In((x, y) => Ellipse(x0, ground + 2f * s, rx, ry)(x, y) && y < ground + 5f * s), C(0.52f, 0.46f, 0.44f), 9f * s, (x, y, c) =>
                {
                    float r = Mathf.Sqrt((x - x0) * (x - x0) / (rx * rx) + (y - ground) * (y - ground) / (ry * ry));
                    if (Mathf.Repeat(r * 5f + Noise(x / (6f * s), y / (6f * s)) * 0.7f, 1f) < 0.22f) return Darker(c, 0.74f);
                    return r > 0.84f ? Color.Lerp(c, C(0.40f, 0.62f, 0.36f), 0.6f) : c;
                });
            }

            // Grande algue en ruban.
            void Kelp(float at, float height, float phase, Color color)
            {
                float x0 = left + width * at;
                height *= s;
                float Mid(float y) => x0 + Mathf.Sin(phase + (ground - y) / (34f * s)) * 8f * s;
                cv.Piece(In((x, y) => y < ground && y > ground - height &&
                        Mathf.Abs(x - Mid(y)) < (6.5f + Mathf.Sin(y * 0.22f / s) * 2f) * s * Mathf.Clamp01((y - ground + height) / (26f * s) + 0.15f)),
                    color, 3f * s, (x, y, c) => Mathf.Abs(x + 0.5f - Mid(y)) < 0.9f ? Darker(c, 1.25f) : c, 0.9f);
            }

            Color rose = C(0.90f, 0.46f, 0.46f), gold = C(0.94f, 0.70f, 0.34f), plum = C(0.62f, 0.42f, 0.70f);
            Color kelp = C(0.36f, 0.50f, 0.22f), moss = C(0.24f, 0.56f, 0.38f);
            switch (decor % 3)
            {
                case 0:
                    Kelp(0.05f, 112f, 0f, kelp);
                    Kelp(0.10f, 78f, 1.6f, moss);
                    Stroma(0.21f, 40f, 30f);
                    Crinoid(0.84f, 78f, 8f, rose);
                    Crinoid(0.94f, 46f, -6f, gold);
                    break;
                case 1:
                    Crinoid(0.12f, 70f, 6f, gold);
                    Kelp(0.68f, 66f, 0.8f, moss);
                    Stroma(0.80f, 46f, 36f);
                    Stroma(0.93f, 26f, 22f);
                    break;
                default:
                    Stroma(0.12f, 34f, 40f);
                    Kelp(0.92f, 100f, 0.4f, moss);
                    Kelp(0.84f, 70f, 2f, kelp);
                    Crinoid(0.30f, 44f, 5f, plum);
                    break;
            }
        }

        // ---------- Mobilier ----------

        /// <summary>Table de préparation : seau à poissons, balance, carnet de la Dr Teva.</summary>
        public static Color[,] PrepTable()
        {
            var cv = new VolumeCanvas(112, 72);
            foreach (int lx in new[] { 8, 96 }) cv.Piece(Box(lx, 44, lx + 8, 70), Darker(Wood, 0.8f), 2.5f);
            cv.Piece(Box(8, 54, 104, 60), Darker(Wood, 0.7f), 2f);
            cv.Piece(Box(3, 30, 109, 48), Wood, 2.5f, (x, y, c) => y == 36 || y == 42 ? Darker(c, 0.82f) : Noise(x / 9f, y / 2f) < 0.3f ? Darker(c, 0.9f) : c);

            // Seau en zinc débordant de poissons, queues en l'air.
            foreach (Vector3 f in new[] { new Vector3(18, 12, -0.5f), new Vector3(26, 9, 0.1f), new Vector3(33, 13, 0.6f) })
            {
                var u = new Vector2(Mathf.Sin(f.z), -Mathf.Cos(f.z));
                var side = new Vector2(u.y, -u.x);
                Vector2 tail = new Vector2(f.x, f.y) + u * 5f;
                float middle = f.x;
                cv.Piece(Capsule(f.x - u.x * 8f, f.y - u.y * 8f, f.x + u.x * 2f, f.y + u.y * 2f, 3.4f), C(0.46f, 0.66f, 0.82f), 3f, (x, y, c) => x > middle ? C(0.90f, 0.94f, 0.96f) : c);
                cv.Piece(Poly(tail - u * 3f, tail + u * 3f + side * 4f, tail + u * 3f - side * 4f), C(0.36f, 0.54f, 0.72f), 1.5f);
            }

            cv.Piece(Poly(new Vector2(11, 18), new Vector2(41, 18), new Vector2(37, 42), new Vector2(15, 42)), C(0.66f, 0.72f, 0.76f), 5f, (x, y, c) => y == 24 || y == 37 ? Darker(c, 0.75f) : c);

            // Balance de laiton : fléau, deux plateaux.
            cv.Piece(Union(Capsule(49f, 14f, 44f, 25f, 0.5f), Capsule(49f, 14f, 54f, 25f, 0.5f), Capsule(72f, 14f, 67f, 25f, 0.5f), Capsule(72f, 14f, 77f, 25f, 0.5f)), Iron, 0.5f);
            cv.Piece(Union(Box(59, 10, 62, 38), Box(52, 36, 69, 40), Box(47, 12, 74, 14)), Brass, 1.5f);
            cv.Piece(Union(Ellipse(49f, 26f, 7f, 2.5f), Ellipse(72f, 26f, 7f, 2.5f)), Darker(Brass, 0.9f), 2f);

            // Carnet ouvert.
            cv.Piece(Poly(new Vector2(83, 32), new Vector2(104, 32), new Vector2(106, 43), new Vector2(81, 43)), C(0.96f, 0.92f, 0.78f), 1.5f,
                (x, y, c) => x == 93 ? Darker(c, 0.6f) : y % 3 == 0 && x % 11 > 2 ? Darker(c, 0.7f) : c);
            return cv.Finish(C(0.12f, 0.10f, 0.12f), 0.5f);
        }

        /// <summary>Rayonnage de dalles fossiles en attente, étiquetées.</summary>
        public static Color[,] FossilRack()
        {
            var cv = new VolumeCanvas(72, 92);
            cv.Piece(Box(2, 4, 70, 90), Darker(Wood, 0.62f), 3f);
            cv.Piece(Box(6, 8, 66, 86), Darker(Wood, 0.38f), 1f);
            for (int s = 0; s < 3; s++)
            {
                int y0 = 30 + s * 26;
                for (int k = 0; k < 2; k++)
                {
                    float cx = 21f + k * 29f, cy = y0 - 9f;
                    int seed = s * 2 + k + s;
                    cv.Piece((x, y) => Ellipse(cx, cy, 12f, 9f)(x, y) && y < y0, Color.Lerp(Stone, Sand, seed % 3 * 0.3f), 4f, (x, y, c) =>
                    {
                        float dx = x - cx, dy = y - cy, r = Mathf.Sqrt(dx * dx + dy * dy);
                        bool spiral = r < 7f && Mathf.Repeat(r - Mathf.Atan2(dy, dx) * 0.7f, 4.4f) < 1.5f;
                        bool bones = Mathf.Abs(dx) < 9f && (Mathf.Abs(dy) < 1f || (x % 3 == 0 && Mathf.Abs(dy) < 5f - Mathf.Abs(dx) * 0.4f));
                        return (seed % 2 == 0 ? spiral : bones) ? C(0.42f, 0.28f, 0.18f) : c;
                    });
                }

                cv.Piece(Box(4, y0, 68, y0 + 5), Wood, 2f);
                cv.Piece(Union(Box(16, y0 + 1, 26, y0 + 4), Box(45, y0 + 1, 55, y0 + 4)), C(0.96f, 0.92f, 0.78f), 0.8f);
            }

            return cv.Finish(C(0.10f, 0.08f, 0.10f), 0.5f);
        }

        /// <summary>Planche murale : trois âges d'une même bête, à l'encre.</summary>
        public static Color[,] AgeChart(Color[,] adult)
        {
            var cv = new VolumeCanvas(96, 46);
            cv.Piece(Box(2, 3, 94, 44), C(0.92f, 0.84f, 0.64f), 1.5f, (x, y, c) => Noise(x / 8f, y / 6f) < 0.28f ? Darker(c, 0.93f) : c);
            cv.Piece(Union(Box(0, 1, 96, 5), Box(0, 41, 96, 45)), Wood, 2f);
            Color[,] art = cv.Finish(C(0.20f, 0.14f, 0.10f), 0.4f);
            Color ink = C(0.28f, 0.18f, 0.12f);
            Stamp(art, Flat(Shrink(Young(adult, 1f), 15, 20), ink), 13, 22, false);
            Stamp(art, Flat(Shrink(Young(adult, 0.5f), 25, 20), ink), 36, 22, false);
            Stamp(art, Flat(Shrink(adult, 40, 26), ink), 71, 22, false);
            return art;
        }

        // ---------- Le petit ----------

        /// <summary>
        /// Le dessin de l'adulte (tête à droite) rendu juvénile : tête et oeil plus gros, queue courte et fine.
        /// <paramref name="youth"/> de 0 (adulte) à 1 (bébé).
        /// </summary>
        public static Color[,] Young(Color[,] adult, float youth)
        {
            Color[,] src = Trim(adult);
            int w = src.GetLength(0), h = src.GetLength(1);
            int nw = Mathf.RoundToInt(w * (1f - 0.24f * youth)), nh = Mathf.RoundToInt(h * (1f + 0.2f * youth));
            var result = new Color[nw, nh];
            float power = 1f - 0.34f * youth;   // la tête prend plus de place que la queue
            for (int x = 0; x < nw; x++)
            {
                float u = (x + 0.5f) / nw;
                int sx = Mathf.Min(w - 1, (int)(Mathf.Pow(u, power) * w));
                float tall = Mathf.Lerp(1f - 0.20f * youth, 1f + 0.16f * youth, Mathf.SmoothStep(0f, 1f, u));
                for (int y = 0; y < nh; y++)
                {
                    int sy = Mathf.FloorToInt(((y + 0.5f - nh * 0.5f) / tall) + h * 0.5f);
                    if (sy >= 0 && sy < h) result[x, y] = src[sx, sy];
                }
            }

            return Trim(result);
        }

        // ---------- Gros plan ----------

        public const int ViewWidth = 960;
        public const int ViewHeight = 540;
        public static readonly RectInt ViewWater = new RectInt(100, 138, 760, 326);   // y depuis le bas

        /// <summary>Le bassin vu de près : mur carrelé, cadre de laiton riveté, lampe, eau, fond et décor d'époque.</summary>
        public static Color[,] CloseUp(int decor)
        {
            const int w = ViewWidth, h = ViewHeight;
            var cv = new VolumeCanvas(w, h);
            cv.Piece(Box(-1, -1, w + 1, h + 1), Tile, 1f, (x, y, c) =>
            {
                int row = y / 24, sx = x + (row % 2) * 24;
                Color t = Color.Lerp(c, Darker(c, 0.5f), Mathf.Clamp01((Mathf.Abs(x - w / 2f) - 280f) / 240f));
                if (y % 24 < 2 || sx % 48 < 2) return Darker(t, 0.72f);
                if (y % 24 == 3 || sx % 48 == 3) return Darker(t, 1.16f);
                float n = Hash(sx / 48, row);
                return n > 0.85f ? Darker(t, 1.1f) : n < 0.15f ? Darker(t, 0.88f) : t;
            });

            // Socle de pierre.
            cv.Piece(Box(36, 404, w - 36, h + 4), Stone, 8f, (x, y, c) =>
            {
                int row = (y - 404) / 46, sx = x + (row % 2) * 60;
                if ((y - 404) % 46 < 3 || sx % 120 < 3) return Darker(c, 0.6f);
                return Noise(x / 9f, y / 7f) < 0.27f ? Darker(c, 0.88f) : Hash(x, y) > 0.95f ? Darker(c, 0.82f) : c;
            });

            // Cadre de laiton riveté, un peu verdi.
            int left = ViewWater.x, right = ViewWater.xMax, top = h - ViewWater.yMax, bottom = h - ViewWater.y;
            cv.Piece(Box(left - 30, top - 26, right + 30, bottom + 26), Brass, 8f, (x, y, c) =>
            {
                bool flat = (y < top - 10 && y > top - 18 || y > bottom + 10 && y < bottom + 18) && Mathf.Abs((x - left) % 54 - 27) < 4;
                bool side = (x < left - 12 && x > left - 20 || x > right + 12 && x < right + 20) && Mathf.Abs((y - top) % 54 - 27) < 4;
                return flat || side ? Darker(c, 0.66f) : Noise(x / 12f, y / 12f) < 0.26f ? Color.Lerp(c, C(0.34f, 0.62f, 0.52f), 0.22f) : c;
            });
            cv.Piece(Box(left - 6, top - 6, right + 6, bottom + 6), C(0.10f, 0.13f, 0.15f), 2f);

            // Eau chaude d'un autre âge : dorée sous la lampe, sombre au fond.
            cv.Piece(Box(left, top, right, bottom), Water, 1f, (x, y, c) =>
            {
                float t = (y - top) / (float)(bottom - top);
                Color water = Color.Lerp(c, WaterDeep, Mathf.Round(t * 14f + ((x + y) % 2) * 0.5f) / 14.5f);
                float beam = 1f - Mathf.Abs(x - w / 2f) / (120f + (y - top) * 0.75f);
                if (beam > 0f) water = Color.Lerp(water, Amber, 0.30f * Mathf.Min(1f, beam * 3f) * (1f - t * 0.75f));
                float ray = Mathf.Sin((x + y * 0.5f) * 0.021f) + Mathf.Sin((x - y * 0.35f) * 0.037f);
                if (ray > 1.25f) water = Color.Lerp(water, C(0.96f, 1f, 0.86f), 0.18f * (1f - t));
                if (y - top < 5) return C(0.90f, 0.98f, 0.94f);
                return y - top == 12 + (int)(Mathf.Sin(x * 0.05f) * 3f) ? Color.Lerp(water, Color.white, 0.4f) : water;
            }, 0.95f, 0.9f);

            // Reliefs lointains, noyés de bleu.
            cv.Piece((x, y) => x > left && x < right && y < bottom &&
                    y > bottom - 56f - Noise(x / 90f, 3f) * 60f - 46f * Mathf.Exp(-(x - 260f) * (x - 260f) / 5200f) - 40f * Mathf.Exp(-(x - 700f) * (x - 700f) / 7600f),
                Color.Lerp(WaterDeep, Water, 0.22f), 8f, (x, y, c) => Noise(x / 10f, y / 8f) < 0.3f ? Darker(c, 0.88f) : c, 1f, 0.75f);

            // Sable, rides, éclats de coquilles.
            float ground = bottom - 26f;
            cv.Piece((x, y) => x > left && x < right && y < bottom && y > ground - 12f + Mathf.Sin(x * 0.016f) * 7f, Sand, 3f, (x, y, c) =>
            {
                float n = Hash(x, y);
                if (n > 0.95f) return Darker(c, 0.72f);
                if (n > 0.91f) return Color.Lerp(c, Color.white, 0.4f);
                return Mathf.Sin(x * 0.08f + y * 0.55f + Mathf.Sin(x * 0.012f) * 4f) > 0.9f ? Darker(c, 0.9f) : c;
            }, 0.9f);
            Decor(cv, decor, left, right, ground + 6f, 1.55f);

            // Coquilles d'ammonites et galets posés.
            foreach (Vector3 a in new[] { new Vector3(368, ground + 8, 13), new Vector3(396, ground + 14, 8), new Vector3(624, ground + 10, 10) })
            {
                Vector3 q = a;
                cv.Piece(Ellipse(q.x, q.y, q.z, q.z * 0.9f), C(0.90f, 0.74f, 0.54f), 5f, (x, y, c) =>
                {
                    float dx = x - q.x, dy = y - q.y, r = Mathf.Sqrt(dx * dx + dy * dy);
                    return Mathf.Repeat(r - Mathf.Atan2(dy, dx) * 0.9f, 5.6f) < 1.4f ? C(0.56f, 0.34f, 0.24f) : c;
                });
            }

            foreach (Vector3 g in new[] { new Vector3(470, ground + 12, 12), new Vector3(490, ground + 16, 7), new Vector3(560, ground + 15, 9) })
            {
                cv.Piece(Ellipse(g.x, g.y, g.z, g.z * 0.6f), C(0.50f, 0.52f, 0.52f), 5f);
            }

            // Bulles du diffuseur.
            for (int b = 0; b < 10; b++)
            {
                float y = ground - 6f - b * 27f, r = 3f + (b % 3) * 1.5f, bx = 640f + Mathf.Sin(y * 0.05f) * 7f;
                cv.Piece(Ellipse(bx, y, r, r), C(0.88f, 0.98f, 0.98f), r, null, 1f);
            }

            // Lampe chauffante au-dessus du cadre.
            cv.Piece(Box(474, -2, 486, 20), Iron, 4f);
            cv.Piece(Poly(new Vector2(356, 52), new Vector2(398, 14), new Vector2(562, 14), new Vector2(604, 52)), C(0.70f, 0.26f, 0.18f), 9f);
            cv.Piece(Box(366, 48, 594, 58), C(1f, 0.95f, 0.72f), 3f, null, 1f, 1f);
            return cv.Finish(C(0.10f, 0.12f, 0.14f), 0.4f);
        }

        // ---------- Outils ----------

        public static RectInt Bounds(Color[,] a)
        {
            int x0 = a.GetLength(0), x1 = -1, y0 = a.GetLength(1), y1 = -1;
            for (int x = 0; x < a.GetLength(0); x++)
            for (int y = 0; y < a.GetLength(1); y++)
            {
                if (a[x, y].a < 0.05f) continue;
                x0 = Mathf.Min(x0, x);
                x1 = Mathf.Max(x1, x);
                y0 = Mathf.Min(y0, y);
                y1 = Mathf.Max(y1, y);
            }

            return new RectInt(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
        }

        public static Color[,] Trim(Color[,] a)
        {
            int w = a.GetLength(0), h = a.GetLength(1), x0 = w, x1 = -1, y0 = h, y1 = -1;
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (a[x, y].a < 0.05f) continue;
                    x0 = Mathf.Min(x0, x);
                    x1 = Mathf.Max(x1, x);
                    y0 = Mathf.Min(y0, y);
                    y1 = Mathf.Max(y1, y);
                }
            }

            if (x1 < 0) return a;
            var result = new Color[x1 - x0 + 1, y1 - y0 + 1];
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++) result[x - x0, y - y0] = a[x, y];
            }

            return result;
        }

        /// <summary>Réduit un dessin pour tenir dans la place donnée, en moyennant les pixels (jamais agrandi).</summary>
        public static Color[,] Shrink(Color[,] art, int maxWidth, int maxHeight)
        {
            Color[,] a = Trim(art);
            int w = a.GetLength(0), h = a.GetLength(1);
            float k = Mathf.Min(1f, Mathf.Min(maxWidth / (float)w, maxHeight / (float)h));
            int nw = Mathf.Max(1, Mathf.RoundToInt(w * k)), nh = Mathf.Max(1, Mathf.RoundToInt(h * k));
            var result = new Color[nw, nh];
            for (int x = 0; x < nw; x++)
            {
                for (int y = 0; y < nh; y++)
                {
                    float r = 0f, g = 0f, b = 0f, alpha = 0f;
                    for (int i = 0; i < 16; i++)
                    {
                        Color c = a[Mathf.Min(w - 1, (int)((x + (i % 4 + 0.5f) / 4f) * w / nw)), Mathf.Min(h - 1, (int)((y + (i / 4 + 0.5f) / 4f) * h / nh))];
                        r += c.r * c.a;
                        g += c.g * c.a;
                        b += c.b * c.a;
                        alpha += c.a;
                    }

                    if (alpha >= 6f) result[x, y] = new Color(r / alpha, g / alpha, b / alpha, 1f);
                }
            }

            return result;
        }

        public static Color[,] Flat(Color[,] art, Color color)
        {
            var result = new Color[art.GetLength(0), art.GetLength(1)];
            for (int x = 0; x < art.GetLength(0); x++)
            {
                for (int y = 0; y < art.GetLength(1); y++)
                {
                    if (art[x, y].a > 0.5f) result[x, y] = color;
                }
            }

            return result;
        }

        /// <summary>Pose un dessin centré en (cx, cy), y depuis le bas.</summary>
        public static void Stamp(Color[,] onto, Color[,] art, int cx, int cy, bool flip)
        {
            int w = art.GetLength(0), h = art.GetLength(1);
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    Color c = art[flip ? w - 1 - x : x, y];
                    int px = cx - w / 2 + x, py = cy - h / 2 + y;
                    if (c.a < 0.05f || px < 0 || py < 0 || px >= onto.GetLength(0) || py >= onto.GetLength(1)) continue;
                    Color under = onto[px, py];
                    Color mixed = Color.Lerp(under, c, c.a);
                    mixed.a = Mathf.Max(under.a, c.a);
                    onto[px, py] = mixed;
                }
            }
        }

        /// <summary>Un gros oeil rond de petit, posé sur celui de l'adulte (y depuis le bas).</summary>
        public static void BabyEye(Color[,] art, int cx, int cy, int radius, Color iris, bool upright = true)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / (radius + 0.3f);
                    int x = cx + dx, y = cy + dy;
                    if (d > 1f || x < 0 || y < 0 || x >= art.GetLength(0) || y >= art.GetLength(1)) continue;
                    float side = upright ? dx : dy, high = upright ? dy : dx;
                    bool shine = side <= 0f && side >= -radius * 0.6f && high >= radius * 0.2f && high <= radius * 0.7f && side < -radius * 0.15f;
                    art[x, y] = shine ? Color.white : d > 0.82f ? C(0.12f, 0.10f, 0.10f) : d > 0.55f ? (dy < 0 ? Darker(iris, 1.15f) : iris) : C(0.07f, 0.06f, 0.09f);
                }
            }
        }

        private static void Streak(Color[,] art, int x0, int y0, int y1, int width)
        {
            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x0 + width; x++) art[x, y] = Color.Lerp(art[x, y], Color.white, 0.5f);
            }
        }
    }
}
