using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La cabane en rondins de la banquise (modèle <see cref="LogCabin"/>), chez Anik et Nuka : rondins calfeutrés de mousse, poêle en
    /// fonte et moufles qui sèchent, fenêtre givrée sur la glace, établi aux sculptures de pierre, grand lit de fourrures sous les
    /// raquettes, igloo en morceaux de sucre, et la lampe à huile de pierre sur la table du dîner.
    /// </summary>
    public static partial class HomeArt
    {
        /// <summary>Cabane en rondins d'Anik et Nuka.</summary>
        public const int LogCabin = 7;

        private static readonly Color Stone = C(0.42f, 0.50f, 0.50f);

        /// <summary>Le feu du poêle, la vapeur de la bouilloire, la neige à la fenêtre, les flammes de la lampe (animés).</summary>
        private static void LogCabinLife(VolumeCanvas cv, int frame, bool steam = true)
        {
            float turn = frame * Mathf.PI * 2f / FastFrames, step = frame / (float)FastFrames;
            cv.Piece(Box(22, 84, 48, 101), C(0.14f, 0.07f, 0.06f), 1f, (x, y, c) =>
            {
                float top = 93f - 5f * Mathf.Sin(x * 0.6f + turn) - 2.5f * Mathf.Sin(x * 1.5f - turn);
                return y < top ? c : y > top + 5f ? C(1f, 0.88f, 0.44f) : C(0.97f, 0.50f, 0.16f);
            }, 0.5f);
            for (int k = 0; steam && k < 3; k++)
            {
                float t = (k + step) / 3f, r = 1.4f + t * 1.8f;
                if (t < 0.9f) cv.Piece(Ellipse(7.5f + t * 4f + Mathf.Sin(t * 6f) * 1.5f, 51f - t * 12f, r, r * 0.8f), Color.Lerp(C(0.98f, 0.98f, 0.97f), C(0.66f, 0.52f, 0.40f), t), 2f);
            }

            // La fenêtre : la nuit polaire au loin, la glace, un iceberg, la neige qui tombe.
            cv.Piece((x, y) => Box(100, 24, 152, 58)(x, y) && Mathf.Abs(x - 126f) > 1f && Mathf.Abs(y - 41f) > 1f, C(0.56f, 0.76f, 0.92f), 1f, (x, y, c) =>
            {
                Color view = y < 45 ? Color.Lerp(C(0.46f, 0.66f, 0.88f), C(0.84f, 0.92f, 0.98f), (y - 24) / 21f) : y == 45 ? C(0.40f, 0.58f, 0.76f) : C(0.90f, 0.95f, 1f);
                if (y < 45 && y > 34 + Mathf.Abs(x - 139f) * 1.1f) view = x < 139 ? C(0.96f, 0.98f, 1f) : C(0.66f, 0.80f, 0.94f);
                if (Ellipse(112f, 53f, 8f, 7f)(x, y) && y < 54) view = y % 3 == 0 || (x + y / 3 * 2) % 5 == 0 ? C(0.42f, 0.58f, 0.80f) : C(0.80f, 0.88f, 0.98f);   // l'igloo de Nuka
                float corner = Mathf.Min(x - 100, 152 - x) + Mathf.Min(y - 24, 58 - y);
                if (corner < 7f + (x * 7 + y * 5) % 4) return Color.Lerp(view, Color.white, 0.72f);   // givre dans les coins
                int fall = Mathf.RoundToInt(y - step * 34f + 340f);
                return (x * 11 + (fall % 34) * 17) % 59 == 0 ? Color.white : view;
            }, 0.9f);

            // Les petites flammes de la lampe à huile, en rang sur le bord de la pierre.
            for (int i = 0; i < 6; i++)
            {
                float fx = 219f + i * 4.2f, tall = 3f + Mathf.Sin(turn + i * 1.9f) * 0.9f;
                cv.Piece(Ellipse(fx, 152.5f - tall * 0.5f, 1.5f, tall), C(0.98f, 0.60f, 0.20f), 1f, (x, y, c) => y > 151 ? C(1f, 0.92f, 0.58f) : c, 0.95f);
            }
        }

        private static void LogCabinHome(VolumeCanvas cv)
        {
            Color log = C(0.66f, 0.46f, 0.30f), moss = C(0.80f, 0.76f, 0.60f), iron = C(0.25f, 0.26f, 0.30f), red = C(0.80f, 0.24f, 0.22f);
            Color blue = C(0.22f, 0.44f, 0.62f), fur = C(0.62f, 0.50f, 0.40f), bone = C(0.94f, 0.90f, 0.80f), gold = C(0.94f, 0.68f, 0.26f);
            BackWall(cv, log, (x, y, c) =>
            {
                int row = y / 13, v = y % 13;
                if (v == 0) return (x * 5 + row * 7) % 6 == 0 ? Darker(moss, 0.8f) : moss;   // mousse entre les rondins
                float round = 1.16f - Mathf.Abs(v - 4.5f) * 0.075f;
                Color k = Darker(c, round);
                if (Ellipse((row * 83 + 41) % 270 + 8f, row * 13 + 7f, 3.4f, 2f)(x, y)) return Darker(k, (x + y) % 2 == 0 ? 0.62f : 0.74f);   // nœuds
                return (x + row * 31) % 43 < 9 && v == 8 || (x * 3 + y * 7 + row * 11) % 67 == 0 ? Darker(k, 0.82f) : k;
            }, WoodDark);
            Floor(cv, C(0.64f, 0.50f, 0.36f), Planks(C(0.76f, 0.62f, 0.46f), 14), 126f, 24f, new Vector2(36f, 112f), 74f);
            cv.Piece(Box(-1, -1, Width + 1, 7), WoodDark, 2.5f, (x, y, c) => x % 52 == 0 ? Darker(c, 0.7f) : c);

            cv.Piece(Ellipse(100f, 10f, 1.6f, 1.6f), Brass, 1f);
            // La corde à linge, du tuyau du poêle au mur : deux paires de moufles.
            cv.Piece((x, y) => x > 39f && x < 100f && Mathf.Abs(y - (10f + Mathf.Sin((x - 39f) / 61f * Mathf.PI) * 5f)) < 0.8f, bone, 0.6f);
            foreach ((float mx, Color tint) in new[] { (55f, red), (64f, red), (76f, gold), (85f, gold) })
            {
                float my = 8f + Mathf.Sin((mx - 39f) / 61f * Mathf.PI) * 5f, thumb = mx == 55f || mx == 76f ? 3.4f : -3.4f;
                cv.Piece(Union(Ellipse(mx, my + 11f, 3.4f, 4.6f), Box(mx - 3f, my + 3f, mx + 3f, my + 10f), Ellipse(mx + thumb, my + 9f, 1.5f, 2.6f)), tint, 2.4f, (x, y, c) => y < my + 5f ? Cream : y == (int)(my + 8f) && x % 2 == 0 ? Cream : c);
            }

            // Le poêle en fonte, sa bouilloire, les bûches et l'écuelle du vieux chien.
            cv.Piece(Capsule(36f, -2f, 36f, 62f, 4f), iron, 2.6f, (x, y, c) => y % 18 == 0 ? Darker(c, 1.5f) : c);
            cv.Piece(Box(12, 66, 58, 110), iron, 4f, (x, y, c) => x < 15 || x > 55 ? Darker(c, 1.25f) : c);
            cv.Piece(Box(8, 61, 62, 68), Darker(iron, 1.3f), 2.2f);
            cv.Piece(Box(19, 78, 51, 104), Darker(iron, 1.5f), 2f);
            cv.Piece(Box(30, 71, 40, 74), Brass, 1f);
            foreach (float lx in new[] { 15f, 51f }) cv.Piece(Box(lx, 108f, lx + 6f, 116f), Darker(iron, 0.8f), 1.5f);
            cv.Piece(Union(Ellipse(20f, 55f, 7.4f, 6f), Capsule(14f, 55f, 9f, 51f, 1.4f)), C(0.30f, 0.54f, 0.56f), 4f, (x, y, c) => y == 57 ? Cream : c);
            cv.Piece((x, y) => Ellipse(20f, 49f, 5.4f, 5f)(x, y) && !Ellipse(20f, 49f, 3.8f, 3.6f)(x, y) && y < 50f, iron, 0.8f);
            for (int k = 0; k < 6; k++)
            {
                float lx = 71f + (k < 3 ? k * 8.4f : k < 5 ? (k - 3) * 8.4f + 4.2f : 8.4f), ly = k < 3 ? 108f : k < 5 ? 101f : 94f;
                cv.Piece(Ellipse(lx, ly, 4.4f, 4.2f), C(0.86f, 0.70f, 0.48f), 1.6f, (x, y, c) =>
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(lx, ly));
                    return d > 3.3f ? C(0.46f, 0.32f, 0.22f) : (int)(d * 1.4f) % 2 == 1 ? Darker(c, 0.82f) : c;
                });
            }

            // La fenêtre givrée et son rebord.
            cv.Piece(Box(94, 18, 158, 64), WoodDark, 2.5f);
            cv.Piece(Box(91, 61, 161, 67), Wood, 2f);

            // L'établi : une ourse et un phoque taillés dans la pierre, un bloc entamé, le ciseau.
            cv.Piece(Box(104, 92, 109, 113), WoodDark, 1.6f);
            cv.Piece(Box(153, 92, 158, 113), WoodDark, 1.6f);
            cv.Piece(Box(100, 87, 162, 95), Wood, 2.2f, (x, y, c) => (x * 3 + y) % 23 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Capsule(110f, 79f, 120f, 78f, 4.4f), Capsule(107f, 81f, 107f, 86f, 1.8f), Capsule(113f, 81f, 113f, 86f, 1.8f), Capsule(121f, 80f, 122f, 86f, 1.9f), Ellipse(126f, 77f, 3.6f, 3f)), C(0.88f, 0.92f, 0.94f), 3f);
            cv.Dot(127, 76, C(0.10f, 0.10f, 0.12f));
            cv.Piece(Union(Capsule(133f, 84f, 142f, 82f, 3.2f), Ellipse(144f, 79f, 2.8f, 3f), Capsule(131f, 84f, 128.5f, 81f, 1.2f)), Stone, 2.6f);
            cv.Dot(145, 78, C(0.08f, 0.08f, 0.10f));
            cv.Piece(Box(149, 78, 158, 87), Darker(Stone, 1.2f), 2f, (x, y, c) => x - 149 > y - 76 ? Darker(c, 0.8f) : c);
            for (int i = 0; i < 5; i++) cv.Dot(140 + i * 3, 115 - i % 2, Darker(Stone, 1.4f));   // éclats au sol

            // Au mur : la tenture cousue (ours, aurore, traîneau) et les raquettes croisées.
            cv.Piece(Box(166, 15, 198, 17), Wood, 1f);
            cv.Piece(Box(168, 17, 196, 62), C(0.18f, 0.28f, 0.44f), 1.4f, (x, y, c) =>
            {
                if (x < 171 || x > 193 || y > 58) return (x + y) % 4 < 2 ? red : gold;
                float wave = Mathf.Sin(x * 0.42f) * 2f;
                if (Mathf.Abs(y - 24f - wave) < 1.5f || Mathf.Abs(y - 30f - wave) < 1.2f) return C(0.42f, 0.86f, 0.62f);
                if (y > 50) return Cream;
                if (Union(Capsule(177f, 44f, 184f, 43f, 3.4f), Ellipse(188f, 41f, 2.5f, 2.1f), Box(174, 45, 177, 51), Box(183, 45, 186, 51))(x, y)) return Color.white;
                return (x * 7 + y * 11) % 53 == 0 ? Cream : c;
            }, 0.9f);
            void Snowshoe(float x0, float y0, float x1, float y1)
            {
                var a = new Vector2(x0, y0);
                var b = new Vector2(x1, y1);
                Vector2 axis = (b - a).normalized, side = new Vector2(-axis.y, axis.x);
                float length = (b - a).magnitude;
                float Edge(float x, float y)
                {
                    Vector2 d = new Vector2(x, y) - a;
                    float u = Vector2.Dot(d, axis) / length;
                    if (u < 0f || u > 1f) return 9f;
                    float width = u < 0.68f ? 7f * Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow((u - 0.34f) / 0.36f, 2f))) : Mathf.Max(1f, 2.6f * (1f - u) * 3f);
                    return Mathf.Abs(Vector2.Dot(d, side)) / Mathf.Max(0.8f, width);
                }

                cv.Piece((x, y) => Edge(x, y) < 0.78f && ((int)(x + y) % 3 == 0 || (int)(x - y + 300) % 3 == 0), bone, 0.6f);
                cv.Piece((x, y) => Edge(x, y) <= 1.05f && Edge(x, y) > 0.74f, Wood, 1.2f);
            }

            Snowshoe(218f, 12f, 260f, 58f);
            Snowshoe(262f, 12f, 220f, 58f);

            // Le grand lit de fourrures : montants de bouleau, courtepointe en étoile, peaux de caribou, deux oreillers.
            cv.Piece(Box(204, 64, 279, 100), WoodDark, 2.5f, (x, y, c) => (x - 204) % 13 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece(Box(206, 80, 277, 116), Cream, 3f);
            foreach (float px in new[] { 224f, 258f }) cv.Piece(Ellipse(px, 82f, 13f, 6f), C(0.98f, 0.97f, 0.93f), 4f);
            cv.Piece(Box(206, 88, 277, 112), blue, 3f, (x, y, c) =>
            {
                float u = Mathf.Abs(x - 241.5f), v = Mathf.Abs(y - 99f) * 1.5f, star = Mathf.Min(u + v * 0.45f, u * 0.45f + v);
                if (star < 5f) return Cream;
                if (star < 9f) return gold;
                if (star < 13f) return red;
                return (x + y) % 12 == 0 || (x - y + 300) % 12 == 0 ? Darker(c, 0.82f) : c;
            });
            cv.Piece((x, y) => x > 203f && x < 280f && y > 107f + Mathf.Sin(x * 0.21f) * 1.6f && y < 119f + Mathf.Sin(x * 0.9f) * 1.6f, fur, 4f, (x, y, c) =>
                Ellipse(222f, 112f, 6f, 3f)(x, y) || Ellipse(259f, 113f, 8f, 3f)(x, y) ? Color.Lerp(c, bone, 0.7f) : (x * 5 + y * 3) % 7 == 0 ? Darker(c, 0.8f) : c);
            foreach (float px in new[] { 204f, 279f }) cv.Piece(Capsule(px, 60f, px, 119f, 3.4f), C(0.90f, 0.86f, 0.76f), 2.4f, (x, y, c) => (x * 3 + y * 7) % 17 < 2 ? C(0.34f, 0.30f, 0.28f) : c);

            // Au milieu : une peau de caribou étalée.
            cv.Piece((x, y) =>
            {
                float u = (x - 140f) / 40f, v = (y - 158f) / 17f, a = Mathf.Atan2(v, u);
                return Mathf.Sqrt(u * u + v * v) < 0.9f + 0.13f * Mathf.Cos(a * 4f) + 0.03f * Mathf.Sin(a * 19f);
            }, fur, 3f, (x, y, c) =>
            {
                float u = (x - 140f) / 40f, v = (y - 158f) / 17f, d = Mathf.Sqrt(u * u + v * v);
                Color k = Color.Lerp(Darker(c, 0.86f), bone, Mathf.Clamp01((d - 0.5f) * 1.6f));
                return (x * 5 + y * 7) % 9 == 0 ? Darker(k, 0.86f) : k;
            }, 0.9f);

            // Le coin de Nuka : une caisse retournée, l'igloo en morceaux de sucre, la boîte renversée, un traîneau miniature.
            cv.Piece(Box(24, 150, 84, 178), Wood, 2f, (x, y, c) => y < 163 ? Darker(c, 1.14f) : (y - 163) % 7 == 0 ? Darker(c, 0.6f) : c);
            cv.Piece((x, y) => y < 159f && Ellipse(48f, 159f, 15f, 19f)(x, y) && !(Mathf.Abs(x - 48f) < 3.6f && y > 152f) && !(x > 52f && y < 146f), C(0.95f, 0.96f, 0.98f), 5f, (x, y, c) =>
                (159 - y) % 5 == 0 || (x + (159 - y) / 5 * 3) % 6 == 0 ? C(0.70f, 0.76f, 0.86f) : c);
            cv.Piece(Box(45, 152, 52, 159), C(0.26f, 0.22f, 0.24f), 0.8f);
            cv.Piece(Box(69, 148, 81, 158), red, 2f, (x, y, c) => y > 150 && y < 155 ? Cream : c);
            foreach ((float x, float y) in new[] { (64f, 158f), (67f, 161f), (60f, 161f) }) cv.Piece(Box(x - 2f, y - 2f, x + 2f, y + 2f), Color.white, 1f);
            cv.Piece(Union(Capsule(30f, 193f, 50f, 193f, 1f), Capsule(50f, 193f, 54f, 189f, 1f), Box(32, 187, 48, 190)), gold, 1f);
            cv.Piece(Box(34, 182, 43, 187), blue, 1.4f);

            // La table basse du dîner : la lampe à huile de pierre en demi-lune, le pain, le poisson séché, les bols ; des coussins de peau.
            foreach ((float x, float y) in new[] { (188f, 168f), (272f, 170f), (230f, 190f) }) cv.Piece(Ellipse(x, y, 9f, 5f), fur, 3f, (px, py, c) => (px * 5 + py * 3) % 7 == 0 ? bone : c);
            foreach (float tx in new[] { 206f, 254f }) cv.Piece(Capsule(tx, 170f, tx, 180f, 2f), WoodDark, 1.6f);
            cv.Piece(Ellipse(230f, 162f, 34f, 13f), Wood, 3f, (x, y, c) => y % 6 == 0 ? Darker(c, 0.82f) : (x * 3 + y * 7) % 31 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece((x, y) => Ellipse(229.5f, 152.5f, 15f, 7.5f)(x, y) && y > 151f, Stone, 3f);
            cv.Piece((x, y) => Ellipse(229.5f, 153f, 12.5f, 3.6f)(x, y) && y > 152f, C(0.80f, 0.62f, 0.26f), 0.8f);
            LogCabinLife(cv, 0, false);
            cv.Piece(Ellipse(213f, 166f, 8f, 3.8f), C(0.80f, 0.56f, 0.30f), 2.6f, (x, y, c) => (x + y * 2) % 7 == 0 ? Darker(c, 0.78f) : c);
            cv.Piece(Ellipse(234f, 168.5f, 9f, 3.4f), Cream, 1f);
            foreach (float d in new[] { 0f, 4f }) cv.Piece(Union(Ellipse(232f + d, 167f + d * 0.4f, 5.4f, 1.3f), Capsule(237f + d, 167f + d * 0.4f, 240f + d, 165.5f + d * 0.4f, 0.8f)), C(0.80f, 0.42f, 0.30f), 1f);
            foreach ((float x, float y) in new[] { (253f, 160f), (204f, 158f) })
            {
                cv.Piece((px, py) => Ellipse(x, y, 5f, 4.4f)(px, py) && py > y - 1f, red, 2f, (px, py, c) => py == (int)y + 1 ? Cream : c);
                cv.Piece(Ellipse(x, y - 1f, 4.4f, 1.8f), C(0.86f, 0.64f, 0.36f), 1.2f);
            }

            // Près de la porte : les bottes fourrées, la grande et la petite paire.
            foreach ((float x, float size, Color tint) in new[] { (96f, 1f, red), (106f, 1f, red), (181f, 0.75f, gold), (189f, 0.75f, gold) })
            {
                cv.Piece(Union(Box(x - 3.6f * size, 209f - 15f * size, x + 3.6f * size, 208f), Ellipse(x + 1.5f, 208f, 5.4f * size, 3f * size)), C(0.52f, 0.36f, 0.26f), 2.6f, (px, py, c) => py > 209f - 9f * size && py < 209f - 6f * size ? tint : c);
                cv.Piece(Ellipse(x, 209f - 15f * size, 4.8f * size, 2.4f * size), bone, 1.6f);
            }
        }
    }
}
