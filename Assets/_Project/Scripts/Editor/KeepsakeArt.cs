using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les objets que l'on reçoit en main propre et qui deviennent des menus, en grand (72×72) : le vieux sac, la carte de l'île,
    /// le journal de quêtes et le carnet de poissons. Mêmes formes et mêmes couleurs que leurs petites icônes (<see cref="UiArt"/>).
    /// </summary>
    public static class KeepsakeArt
    {
        private const int Size = 72;
        private static readonly Color Ink = new Color(0.12f, 0.07f, 0.05f);
        private static readonly Color Gold = new Color(1f, 0.80f, 0.28f);

        public static Color[,] Bag()
        {
            var c = new VolumeCanvas(Size, Size);
            var leather = new Color(0.64f, 0.41f, 0.23f);
            var dark = new Color(0.46f, 0.28f, 0.16f);
            var fish = new Color(0.40f, 0.72f, 0.82f);
            // La sangle, puis une queue de poisson qui dépasse.
            c.Piece((x, y) => Ring(x, y, 36f, 30f, 21f, 23f, 4.2f) && y < 32f, dark, 2f);
            c.Piece(VolumeCanvas.Union(VolumeCanvas.Capsule(47f, 28f, 48f, 18f, 3.4f), VolumeCanvas.Capsule(48f, 17f, 43f, 9f, 2.6f), VolumeCanvas.Capsule(48f, 17f, 55f, 10f, 2.6f)), fish, 3f,
                (x, y, color) => (x + y) % 4 == 0 ? VolumeCanvas.Darker(color, 0.85f) : color);
            // Le corps, sa poche et ses coutures.
            c.Piece((x, y) => Rounded(x, y, 7f, 27f, 65f, 66f, 6f), leather, 7f,
                (x, y, color) => y == 62 && x > 11 && x < 61 && x % 4 < 2 ? new Color(0.88f, 0.66f, 0.42f) : Scuffed(x, y, color));
            // Le rabat, arrondi, cousu, et une pièce recousue dans un coin.
            c.Piece((x, y) => Rounded(x, y, 5f, 24f, 67f, 40f, 5f) || (y >= 38f && y < 47f - 0.012f * (x - 36f) * (x - 36f) && x > 6f && x < 66f), new Color(0.70f, 0.46f, 0.27f), 5f,
                (x, y, color) => y == 28 && x > 9 && x < 63 && x % 4 < 2 ? new Color(0.90f, 0.70f, 0.46f) : Scuffed(x, y, color));
            c.Piece(VolumeCanvas.Box(12f, 48f, 24f, 59f), new Color(0.40f, 0.50f, 0.42f), 2f,
                (x, y, color) => (x == 13 || x == 22) && y % 3 == 0 || (y == 49 || y == 57) && x % 3 == 0 ? new Color(0.94f, 0.88f, 0.70f) : color);
            // La patte et sa boucle de laiton.
            c.Piece(VolumeCanvas.Box(32f, 34f, 40f, 57f), dark, 2f);
            c.Piece((x, y) => VolumeCanvas.Box(28f, 41f, 44f, 53f)(x, y) && !VolumeCanvas.Box(32f, 44f, 40f, 50f)(x, y), Gold, 2f);
            c.Piece(VolumeCanvas.Capsule(33f, 47f, 41f, 47f, 1.2f), Gold, 1f);
            return c.Finish(Ink);
        }

        public static Color[,] Map()
        {
            var c = new VolumeCanvas(Size, Size);
            var paper = new Color(0.93f, 0.84f, 0.62f);
            var sea = new Color(0.52f, 0.76f, 0.78f);
            var land = new Color(0.52f, 0.70f, 0.36f);
            var sand = new Color(0.97f, 0.88f, 0.62f);
            // Trois volets pliés, un cran plus haut ou plus bas chacun.
            for (int i = 0; i < 3; i++)
            {
                float x0 = 5f + i * 21f, drop = i == 1 ? 4f : 0f;
                int panel = i;
                c.Piece((x, y) =>
                    {
                        float slope = (panel == 1 ? -1f : 1f) * (x - x0) * 0.19f;
                        return x > x0 && x <= x0 + 21f && y > 12f + drop + slope && y < 58f + drop + slope;
                    }, VolumeCanvas.Darker(paper, panel == 1 ? 0.86f : 1f), 1.5f,
                    (x, y, color) =>
                    {
                        float slope = (panel == 1 ? -1f : 1f) * (x - x0) * 0.19f, v = y - drop - slope;
                        if (x < 9 || x > 63 || v < 16f || v > 54f) return color;
                        float light = panel == 1 ? 0.86f : 1f;
                        float dx = (x - 36f) / 21f, dy = (v - 35f) / 13f;
                        float shore = dx * dx + dy * dy + 0.16f * Mathf.Sin(x * 0.55f) + 0.12f * Mathf.Cos(v * 0.8f);
                        if (shore < 0.72f) return VolumeCanvas.Darker(land, light * ((x * 7 + y * 5) % 11 == 0 ? 0.82f : 1f));
                        if (shore < 1f) return VolumeCanvas.Darker(sand, light);
                        return VolumeCanvas.Darker(sea, light * ((y % 6 == 0 && (x + y) % 9 < 4) ? 1.12f : 1f));
                    });
            }

            // Un chemin en pointillés jusqu'à l'aquarium, et une rose des vents.
            var red = new Color(0.82f, 0.22f, 0.18f);
            foreach (Vector2Int p in new[] { new Vector2Int(25, 42), new Vector2Int(28, 41), new Vector2Int(31, 40), new Vector2Int(34, 40), new Vector2Int(37, 39) })
            {
                c.Dot(p.x, p.y, red);
                c.Dot(p.x + 1, p.y, red);
            }

            c.Piece(VolumeCanvas.Box(39f, 33f, 49f, 41f), new Color(0.94f, 0.93f, 0.88f), 1.5f, (x, y, color) => x is 43 or 44 && y > 36 ? new Color(0.20f, 0.46f, 0.58f) : color);
            c.Piece((x, y) => y > 28f && y < 34f && Mathf.Abs(x - 44f) < (y - 27f) * 1.1f, new Color(0.24f, 0.56f, 0.66f), 1.5f);
            var ink = new Color(0.44f, 0.29f, 0.17f);
            foreach (Vector2Int d in new[] { Vector2Int.zero, Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right, Vector2Int.up * 2, Vector2Int.down * 2, Vector2Int.left * 2, Vector2Int.right * 2, Vector2Int.down * 3 }) c.Dot(56 + d.x, 26 + d.y, d.y <= -2 ? red : ink);
            return c.Finish(Ink);
        }

        public static Color[,] Journal()
        {
            var c = new VolumeCanvas(Size, Size);
            var paper = new Color(0.97f, 0.91f, 0.73f);
            var roll = new Color(0.90f, 0.79f, 0.56f);
            var write = new Color(0.42f, 0.27f, 0.15f);
            c.Piece((x, y) => x > 13f + 1.2f * Mathf.Sin(y * 0.5f) && x < 59f + 1.2f * Mathf.Sin(y * 0.6f + 1f) && y > 10f && y < 62f, paper, 3f, (x, y, color) =>
            {
                // Des lignes d'écriture, une case cochée au début de chacune.
                int line = (y - 20) / 8, row = (y - 20) % 8;
                if (y < 20 || line > 3) return color;
                if (x >= 18 && x <= 22 && row <= 4 && (x == 18 || x == 22 || row == 0 || row == 4)) return write;
                if (line < 2 && x >= 19 && x <= 23 && (x - 19 == 3 - row || (x == 19 && row == 2))) return new Color(0.24f, 0.58f, 0.30f);
                int end = line == 0 ? 53 : line == 1 ? 47 : line == 2 ? 51 : 38;
                return x >= 26 && x < end && row is 1 or 2 && (x * 5 + line * 3) % 13 > 1 && (row == 2 || x % 3 != 0) && x >= 26 && x < end ? write : color;
            });
            foreach (float y in new[] { 10f, 61f })
            {
                c.Piece(VolumeCanvas.Capsule(10f, y, 62f, y, 5.4f), roll, 4f, (px, py, color) => (px * 3 + py) % 17 == 0 ? VolumeCanvas.Darker(color, 0.86f) : color);
                foreach (float x in new[] { 8f, 64f }) c.Piece(VolumeCanvas.Ellipse(x, y, 3.2f, 4.6f), new Color(0.66f, 0.45f, 0.25f), 2.5f);
            }

            // Le sceau de cire et son ruban.
            var wax = new Color(0.82f, 0.18f, 0.16f);
            c.Piece(VolumeCanvas.Union(VolumeCanvas.Capsule(46f, 50f, 45f, 59f, 2f), VolumeCanvas.Capsule(51f, 50f, 52f, 58f, 2f)), new Color(0.50f, 0.10f, 0.14f), 1.5f);
            c.Piece((x, y) =>
            {
                float dx = x - 48.5f, dy = y - 48f, a = Mathf.Atan2(dy, dx);
                return dx * dx + dy * dy < Mathf.Pow(8f + 0.7f * Mathf.Sin(a * 7f), 2f);
            }, wax, 4f, (x, y, color) =>
            {
                float dx = x - 48f, dy = y - 48f;
                bool fish = dx * dx / 14f + dy * dy / 5f < 1f || (dx < -3f && dx > -6f && Mathf.Abs(dy) < -dx - 2.4f);
                return fish ? VolumeCanvas.Darker(color, 0.72f) : color;
            });
            return c.Finish(Ink);
        }

        public static Color[,] Notebook()
        {
            var c = new VolumeCanvas(Size, Size);
            var cover = new Color(0.18f, 0.49f, 0.62f);
            var pages = new Color(0.97f, 0.92f, 0.77f);
            // Les pages, dessous et à droite, puis le marque-page.
            c.Piece((x, y) => Rounded(x, y, 14f, 10f, 65f, 68f, 2f), pages, 2f, (x, y, color) => (x > 58 && x % 3 == 0) || (y > 62 && y % 2 == 0) ? VolumeCanvas.Darker(color, 0.82f) : color);
            c.Piece((x, y) => x > 41f && x < 47f && y > 56f && y < 71f - Mathf.Abs(x - 44f), new Color(0.86f, 0.22f, 0.24f), 1.5f);
            // La couverture et le dos.
            c.Piece((x, y) => Rounded(x, y, 8f, 5f, 59f, 63f, 3f), cover, 4f, (x, y, color) =>
                (x is 19 or 54 && y > 9 && y < 59) || (y is 10 or 58 && x > 19 && x < 54) ? VolumeCanvas.Darker(color, 1.28f) : (x * 7 + y * 13) % 29 == 0 ? VolumeCanvas.Darker(color, 0.9f) : color);
            c.Piece((x, y) => Rounded(x, y, 7f, 5f, 16f, 63f, 3f), new Color(0.12f, 0.35f, 0.47f), 4f, (x, y, color) => y is 14 or 15 or 53 or 54 ? Gold : color);
            // Les coins de laiton.
            c.Piece((x, y) => x < 59.5f && y > 4.5f && x - 59f > y - 5f - 10f, Gold, 1.5f);
            c.Piece((x, y) => x < 59.5f && y < 63.5f && x - 59f > 63f - y - 10f, Gold, 1.5f);
            // Le poisson doré en relief : corps, queue, nageoires, oeil.
            c.Piece(VolumeCanvas.Union(VolumeCanvas.Ellipse(40f, 32f, 11.5f, 7.5f), (x, y) => x > 21f && x < 31f && Mathf.Abs(y - 32f) < 1.5f + (31f - x) * 0.75f,
                    (x, y) => y > 21f && y < 27f && x > 34f + (27f - y) * -0.4f && x < 45f - (27f - y) * 0.6f, VolumeCanvas.Capsule(38f, 39f, 35f, 43f, 1.8f)), Gold, 4f,
                (x, y, color) => x is 46 or 47 && y is 29 or 30 && x >= 46 && x <= 47 ? Ink : x is 43 && Mathf.Abs(y - 32) < 5 ? VolumeCanvas.Darker(color, 0.78f)
                    : x < 42 && x > 30 && (x + (y / 2 % 2) * 2) % 4 == 0 && y % 2 == 0 ? VolumeCanvas.Darker(color, 0.86f) : color);
            c.Piece(VolumeCanvas.Capsule(29f, 50f, 47f, 50f, 1.3f), VolumeCanvas.Darker(Gold, 0.85f), 1f);
            return c.Finish(Ink);
        }

        /// <summary>Un halo rond, qui s'éteint en douceur.</summary>
        public static Color[,] Glow()
        {
            const int size = 96;
            var pixels = new Color[size, size];
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f, k = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    pixels[x, y] = new Color(1f, 1f, 1f, k * k * (3f - 2f * k));
                }
            }

            return pixels;
        }

        /// <summary>Les rayons de lumière derrière l'objet : douze pinceaux qui s'effacent vers le bord.</summary>
        public static Color[,] Rays()
        {
            const int size = 128;
            var pixels = new Color[size, size];
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float dx = x - size * 0.5f + 0.5f, dy = y - size * 0.5f + 0.5f, far = Mathf.Sqrt(dx * dx + dy * dy) / (size * 0.5f);
                    float turn = Mathf.Repeat(Mathf.Atan2(dy, dx) / (Mathf.PI * 2f) * 12f, 1f);
                    bool ray = Mathf.Abs(turn - 0.5f) < 0.26f;
                    bool strong = (int)Mathf.Floor(Mathf.Repeat(Mathf.Atan2(dy, dx) / (Mathf.PI * 2f), 1f) * 12f) % 2 == 0;
                    pixels[x, y] = new Color(1f, 1f, 1f, ray && far < 1f ? (strong ? 0.30f : 0.18f) * (1f - far * far) : 0f);
                }
            }

            return pixels;
        }

        private static Color Scuffed(int x, int y, Color color) => (x * 13 + y * 7) % 41 == 0 ? VolumeCanvas.Darker(color, 1.14f) : (x * 5 + y * 11) % 37 == 0 ? VolumeCanvas.Darker(color, 0.88f) : color;

        private static bool Rounded(float x, float y, float x0, float y0, float x1, float y1, float r)
        {
            float dx = Mathf.Max(Mathf.Max(x0 + r - x, x - x1 + r), 0f), dy = Mathf.Max(Mathf.Max(y0 + r - y, y - y1 + r), 0f);
            return dx * dx + dy * dy < r * r;
        }

        private static bool Ring(float x, float y, float cx, float cy, float rx, float ry, float width)
        {
            float dx = x - cx, dy = y - cy;
            return dx * dx / (rx * rx) + dy * dy / (ry * ry) < 1f && dx * dx / ((rx - width) * (rx - width)) + dy * dy / ((ry - width) * (ry - width)) > 1f;
        }
    }
}
