using System;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// La carte au trésor d'une zone, dessinée à la plume sur un vieux parchemin à partir de la vraie côte : terre hachurée,
    /// mer aux vaguelettes, trait de côte à l'encre, le ponton, une rose des vents et la croix rouge. Bords brûlés.
    /// </summary>
    public static class TreasureMapArt
    {
        public const int Width = 176;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Paper = C(0.90f, 0.82f, 0.64f);
        private static readonly Color LandInk = C(0.78f, 0.66f, 0.44f);
        private static readonly Color InkBrown = C(0.32f, 0.20f, 0.10f);
        private static readonly Color Cross = C(0.72f, 0.12f, 0.08f);

        private static float Hash(int x, int y) => Mathf.Repeat(Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.547f, 1f);

        /// <summary>Hauteur de la carte pour une zone de ces proportions.</summary>
        public static int HeightFor(Rect area) => Mathf.Clamp(Mathf.RoundToInt(Width * area.height / Mathf.Max(1f, area.width)), 90, 160);

        /// <summary>Les pixels de la carte (y depuis le bas), de <see cref="Width"/> sur <see cref="HeightFor"/>.</summary>
        public static Color[] Draw(Func<Vector2, bool> isWater, Rect area, Vector2 spot, Vector2? dock)
        {
            int w = Width, h = HeightFor(area);
            int margin = 10;
            Vector2 ToWorld(int x, int y) => new Vector2(
                area.xMin + (x - margin + 0.5f) / (w - 2 * margin) * area.width,
                area.yMin + (y - margin + 0.5f) / (h - 2 * margin) * area.height);
            Vector2Int ToPixel(Vector2 p) => new Vector2Int(
                Mathf.RoundToInt((p.x - area.xMin) / area.width * (w - 2 * margin) + margin),
                Mathf.RoundToInt((p.y - area.yMin) / area.height * (h - 2 * margin) + margin));

            var water = new bool[w, h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    // Hors du cadre, on prolonge le bord de la zone : pas de faux rivage le long de la marge.
                    int sx = Mathf.Clamp(x, margin, w - margin - 1), sy = Mathf.Clamp(y, margin, h - margin - 1);
                    water[x, y] = isWater(ToWorld(sx, sy));
                }
            }

            var p = new Color[w * h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float grain = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.08f + Hash(x, y) * 0.03f;
                    Color c = Paper * (0.95f + grain);
                    bool coast = false;
                    if (!water[x, y])
                    {
                        // Terre : hachures en diagonale, et le trait de côte quand l'eau touche.
                        c = Mathf.Repeat(x + y, 4f) < 1f ? LandInk : C(0.86f, 0.76f, 0.54f) * (0.97f + grain);
                        for (int dx = -1; dx <= 1 && !coast; dx++)
                        {
                            for (int dy = -1; dy <= 1; dy++)
                            {
                                int nx = x + dx, ny = y + dy;
                                if (nx >= 0 && ny >= 0 && nx < w && ny < h && water[nx, ny]) { coast = true; break; }
                            }
                        }

                        if (coast) c = InkBrown;
                    }
                    else if (x > margin && y > margin && x < w - margin && y < h - margin)
                    {
                        // Mer : petites vagues en « v » espacées.
                        int cx = x % 14, cy = y % 10;
                        bool waveOffset = (y / 10) % 2 == 1;
                        int ox = waveOffset ? (cx + 7) % 14 : cx;
                        if (cy == 4 && (ox == 3 || ox == 5) || cy == 3 && ox == 4) c = C(0.62f, 0.56f, 0.44f);
                    }

                    // Bords brûlés et assombris.
                    float edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y)) + Mathf.PerlinNoise(x * 0.3f, y * 0.3f) * 5f;
                    if (edge < 2.5f) c = C(0f, 0f, 0f, 0f);
                    else if (edge < 4f) c = C(0.30f, 0.18f, 0.08f);
                    else if (edge < 9f) c = Color.Lerp(C(0.62f, 0.46f, 0.26f), c, (edge - 4f) / 5f);
                    p[y * w + x] = c;
                }
            }

            void Dot(int x, int y, Color c)
            {
                if (x >= 0 && y >= 0 && x < w && y < h && p[y * w + x].a > 0f) p[y * w + x] = c;
            }

            // Le ponton : un petit rectangle de planches.
            if (dock.HasValue)
            {
                Vector2Int d = ToPixel(dock.Value);
                for (int x = -2; x <= 2; x++) for (int y = -1; y <= 1; y++) Dot(d.x + x, d.y + y, x == -2 || x == 2 || y != 0 ? InkBrown : C(0.62f, 0.42f, 0.22f));
            }

            // Rose des vents dans le coin en haut à gauche.
            int rx = 18, ry = h - 19;
            for (int i = -6; i <= 6; i++)
            {
                Dot(rx + i, ry, InkBrown);
                Dot(rx, ry + i, InkBrown);
            }

            for (int i = 1; i <= 3; i++)
            {
                Dot(rx - i, ry + 6 - i * 2, InkBrown);
                Dot(rx + i, ry + 6 - i * 2, InkBrown);
            }

            Dot(rx, ry + 8, Cross);   // le nord, en rouge
            Dot(rx - 1, ry + 9, Cross);
            Dot(rx + 1, ry + 9, Cross);

            // La croix rouge, épaisse.
            Vector2Int s = ToPixel(spot);
            for (int i = -4; i <= 4; i++)
            {
                for (int t = 0; t <= 1; t++)
                {
                    Dot(s.x + i + t, s.y + i, Cross);
                    Dot(s.x + i + t, s.y - i, Cross);
                }
            }

            return p;
        }

        public static Texture2D Texture(Func<Vector2, bool> isWater, Rect area, Vector2 spot, Vector2? dock)
        {
            int h = HeightFor(area);
            var texture = new Texture2D(Width, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels(Draw(isWater, area, spot, dock));
            texture.Apply();
            return texture;
        }
    }
}
