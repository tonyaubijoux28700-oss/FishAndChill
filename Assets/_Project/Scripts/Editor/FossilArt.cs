using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les dessins de la quête des fossiles : le coffre de Marco, et le rocher que la première tempête dégage sur la plage de Mahana, dans le style en volume (32 px par case) : un gros
    /// bloc de calcaire gris d'où dépasse la spirale d'une ammonite ; puis le même, fendu, sans son morceau. y depuis le haut.
    /// </summary>
    public static class FossilArt
    {
        public const int RockWidth = 48;
        public const int RockHeight = 36;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static float Hash(int x, int y, int seed)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        public const int ChestWidth = 52;
        public const int ChestHeight = 52;
        /// <summary>Bas du coffre dans son dessin, en pixels depuis le bas.</summary>
        public const int ChestFoot = 4;

        /// <summary>
        /// Le coffre de marin de Marco : planches à la peinture bleue écaillée, coins et sangles de laiton, « M. R. » peint
        /// devant. Ouvert : couvercle relevé, cordages et vieux ciré qui dépassent.
        /// </summary>
        public static Color[,] Chest(bool open)
        {
            var cv = new VolumeCanvas(ChestWidth, ChestHeight);
            Color blue = C(0.22f, 0.50f, 0.62f), wood = C(0.62f, 0.46f, 0.30f), brass = C(0.92f, 0.72f, 0.30f), white = C(0.95f, 0.92f, 0.82f);
            Color Paint(int x, int y, Color c)
            {
                if (Mathf.PerlinNoise(x * 0.23f + 5f, y * 0.31f) > 0.70f) return Darker(wood, 0.9f);   // peinture partie
                return Hash(x, y, 9) > 0.93f ? Darker(c, 0.82f) : c;
            }

            if (open)
            {
                cv.Piece(Box(4f, 3f, 48f, 18f), Darker(blue, 0.75f), 2f, (x, y, c) => y == 10 ? Darker(c, 0.7f) : Paint(x, y, c));
                cv.Piece(Box(5f, 17f, 47f, 27f), C(0.16f, 0.11f, 0.10f), 0.5f);
                cv.Piece(Ellipse(17f, 23f, 10f, 5f), C(0.93f, 0.76f, 0.22f), 3f);                                   // ciré jaune
                cv.Piece(CreatureShapes.Ring(35f, 22f, 8f, 4.5f, 2f), C(0.80f, 0.68f, 0.46f), 1.5f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.75f) : c);
            }
            else
            {
                // Couvercle bombé.
                cv.Piece(CreatureShapes.Poly(new Vector2(3, 27), new Vector2(4, 18), new Vector2(9, 13), new Vector2(43, 13), new Vector2(48, 18), new Vector2(49, 27)), Darker(blue, 1.12f), 4f,
                    (x, y, c) => y == 19 ? Darker(c, 0.78f) : Paint(x, y, c));
            }

            cv.Piece(Box(4f, 26f, 48f, 47f), blue, 2.5f, (x, y, c) => y == 36 ? Darker(c, 0.7f) : Paint(x, y, c));
            foreach (float x in new[] { 4f, 43f })
            {
                cv.Piece(Box(x, 26f, x + 5f, 47f), brass, 1.5f, (px, py, c) => py % 7 == 3 && px == (int)x + 2 ? Darker(c, 0.55f) : c);
                if (!open) cv.Piece(Box(x, 15f, x + 5f, 26f), brass, 1.5f);
            }

            if (!open) cv.Piece(Box(22f, 23f, 30f, 31f), brass, 2f, (x, y, c) => x >= 25 && x <= 26 && y >= 26 && y <= 28 ? C(0.16f, 0.10f, 0.08f) : c);

            Color[,] result = cv.Finish(C(0.14f, 0.12f, 0.16f), 0.5f);
            // Les initiales, à la peinture blanche (dessin rendu : y depuis le bas).
            string[] letters = { "#...#.....###....", "##.##.....#..#...", "#.#.#.....###....", "#...#.....#.#....", "#...#..#..#..#..#" };
            for (int row = 0; row < letters.Length; row++)
            {
                for (int col = 0; col < letters[row].Length; col++)
                {
                    if (letters[row][col] == '#') result[18 + col, ChestHeight - 1 - (38 + row)] = white;
                }
            }

            return result;
        }

        /// <summary>Les dessins du rocher ont été pensés en 80×60 ; il est peint à cette échelle (une case et demie de large).</summary>
        private const float RockScale = 0.6f;

        private static Vector2 P(float x, float y) => new Vector2(x, y) * RockScale;

        public static Color[,] Rock(bool broken)
        {
            var cv = new VolumeCanvas(RockWidth, RockHeight);
            Color stone = C(0.60f, 0.57f, 0.53f), sand = C(0.90f, 0.80f, 0.58f);
            Color Grain(int x, int y, Color c)
            {
                float strata = Mathf.Sin((y + x * 0.22f) * 0.75f + Mathf.PerlinNoise(x * 0.07f, y * 0.07f) * 5f);
                Color k = strata > 0.82f ? Darker(c, 0.86f) : c;
                if (Mathf.PerlinNoise(x * 0.16f + 9f, y * 0.16f) > 0.66f) k = Darker(k, 0.9f);
                return Hash(x, y, 3) > 0.95f ? Darker(k, 0.78f) : k;
            }

            // Sable retourné par la mer, au pied, puis un petit bloc derrière.
            cv.Piece(Ellipse(24f, 31f, 22f, 4.2f), sand, 1.5f, (x, y, c) => Hash(x, y, 5) > 0.88f ? Darker(c, 0.88f) : c);
            cv.Piece(CreatureShapes.Poly(P(50, 30), P(62, 23), P(72, 32), P(75, 50), P(50, 52)), Darker(stone, 0.9f), 5f, Grain);
            if (!broken)
            {
                cv.Piece(CreatureShapes.Poly(P(8, 50), P(6, 34), P(15, 17), P(30, 7), P(47, 9),
                    P(58, 22), P(60, 40), P(56, 52), P(30, 55)), stone, 5f, Grain);
                // La spirale qui dépasse : côtes serrées, prise dans la pierre.
                Vector2 o = P(33f, 29f);
                cv.Piece((x, y) => Vector2.Distance(new Vector2(x, y), o) < 8.5f, C(0.74f, 0.50f, 0.26f), 4f, (x, y, c) =>
                {
                    Vector2 d = new Vector2(x + 0.5f, y + 0.5f) - o;
                    float a = Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f), r = d.magnitude;
                    if (Mathf.Repeat(r / 3.4f - a, 1f) < 0.3f) return Darker(c, 0.5f);
                    return Mathf.Repeat(a * 16f + r * 0.1f, 1f) < 0.35f ? Darker(c, 0.76f) : c;
                });
            }
            else
            {
                // Fendu : il reste le socle, la cassure claire et à vif, et des éclats dans le sable.
                cv.Piece(CreatureShapes.Poly(P(8, 50), P(6, 36), P(14, 30), P(24, 37), P(36, 34),
                    P(48, 24), P(57, 22), P(60, 40), P(56, 52), P(30, 55)), stone, 5f, Grain);
                cv.Piece(CreatureShapes.Poly(P(14, 31), P(24, 38), P(36, 35), P(48, 25), P(50, 32),
                    P(37, 43), P(23, 45), P(13, 38)), C(0.80f, 0.76f, 0.68f), 1.5f, (x, y, c) => Hash(x, y, 8) > 0.85f ? Darker(c, 0.85f) : c);
                foreach (Vector3 p in new[] { new Vector3(14, 54, 3.2f), new Vector3(24, 56, 2.2f), new Vector3(66, 54, 3f) })
                {
                    cv.Piece(Ellipse(p.x * RockScale, p.y * RockScale, p.z * 0.9f, p.z * 0.7f), stone, 2f, Grain);
                }
            }

            return cv.Finish(C(0.16f, 0.13f, 0.12f), 0.5f);
        }
    }
}
