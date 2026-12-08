using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// Dessins de l'onglet « Trésors » : la carte au trésor du monde (les continents de <see cref="WorldChart"/> à la
    /// plume sur un vieux parchemin, terre hachurée, mer aux vaguelettes, route rouge en pointillés entre les zones, rose
    /// des vents, bords brûlés), le médaillon doré d'un trésor déterré, l'anneau de la zone choisie et le sceau de cire.
    /// Tout est dessiné au lancement, au pixel (même style que <see cref="TreasureMapArt"/>).
    /// </summary>
    public static class TreasureChartArt
    {
        public const int Width = 280;
        public const int Height = 130;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Paper = C(0.91f, 0.83f, 0.64f);
        private static readonly Color PaperDark = C(0.80f, 0.70f, 0.50f);
        private static readonly Color Land = C(0.84f, 0.73f, 0.50f);
        private static readonly Color Hatch = C(0.74f, 0.61f, 0.40f);
        private static readonly Color Ice = C(0.95f, 0.91f, 0.80f);
        private static readonly Color Ink = C(0.32f, 0.20f, 0.10f);
        private static readonly Color Wave = C(0.66f, 0.58f, 0.44f);
        private static readonly Color Route = C(0.70f, 0.16f, 0.10f);

        private static float Hash(int x, int y) => Mathf.Repeat(Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.547f, 1f);

        /// <summary>
        /// Les pixels de la carte (y depuis le bas), <see cref="Width"/> sur <see cref="Height"/>. La route relie les points
        /// donnés (positions normalisées de la carte du monde) dans l'ordre de la liste.
        /// </summary>
        public static Color[] Draw(IReadOnlyList<Vector2> route)
        {
            int w = Width, h = Height;
            var ground = new WorldChart.Ground[w, h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    Vector2 lonLat = WorldChart.ToLonLat(new Vector2((x + 0.5f) / w, (y + 0.5f) / h));
                    ground[x, y] = WorldChart.GroundAt(lonLat.x, lonLat.y);
                }
            }

            bool Sea(int x, int y) => x < 0 || y < 0 || x >= w || y >= h || ground[x, y] == WorldChart.Ground.Sea;
            var p = new Color[w * h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float grain = (Hash(x, y) - 0.5f) * 0.05f;
                    Color c = Paper * (0.96f + grain);
                    if (!Sea(x, y))
                    {
                        bool coast = Sea(x - 1, y) || Sea(x + 1, y) || Sea(x, y - 1) || Sea(x, y + 1);
                        if (coast) c = Ink;
                        else if (ground[x, y] == WorldChart.Ground.Ice) c = Ice;
                        else c = Mathf.Repeat(x + y, 4f) < 1f ? Hatch : Land * (0.97f + grain);
                    }
                    else
                    {
                        bool near = !Sea(x - 2, y) || !Sea(x + 2, y) || !Sea(x, y - 2) || !Sea(x, y + 2);
                        if (near && (x + y) % 2 == 0) c = PaperDark;
                        else
                        {
                            // Vaguelettes en « v » espacées.
                            int cx = x % 16, cy = y % 11;
                            int ox = (y / 11) % 2 == 1 ? (cx + 8) % 16 : cx;
                            if (cy == 4 && (ox == 3 || ox == 5) || cy == 3 && ox == 4) c = Wave;
                        }
                    }

                    // Bords brûlés et assombris.
                    float edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y)) + Mathf.PerlinNoise(x * 0.25f, y * 0.25f) * 5f;
                    if (edge < 2.5f) c = C(0f, 0f, 0f, 0f);
                    else if (edge < 4f) c = C(0.30f, 0.18f, 0.08f);
                    else if (edge < 11f) c = Color.Lerp(C(0.60f, 0.44f, 0.24f), c, (edge - 4f) / 7f);
                    p[y * w + x] = c;
                }
            }

            void Dot(int x, int y, Color c)
            {
                if (x >= 0 && y >= 0 && x < w && y < h && p[y * w + x].a > 0f) p[y * w + x] = c;
            }

            // La route : tirets rouges de 3 pixels, un trou de 3, d'une zone à la suivante.
            for (int i = 0; i + 1 < route.Count; i++)
            {
                Vector2 a = new Vector2(route[i].x * w, route[i].y * h);
                Vector2 b = new Vector2(route[i + 1].x * w, route[i + 1].y * h);
                int steps = Mathf.CeilToInt(Vector2.Distance(a, b));
                for (int s = 0; s <= steps; s++)
                {
                    if (s % 6 >= 3) continue;
                    Vector2 q = Vector2.Lerp(a, b, steps == 0 ? 0f : (float)s / steps);
                    Dot(Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), Route);
                }
            }

            // Rose des vents en bas à droite, en pleine mer (sud de l'océan Indien et du Pacifique).
            int rx = w - 22, ry = 22;
            for (int i = -9; i <= 9; i++)
            {
                Dot(rx + i, ry, Ink);
                Dot(rx, ry + i, Ink);
            }

            for (int i = 1; i <= 4; i++)
            {
                for (int t = -i; t <= i; t++)
                {
                    if (Mathf.Abs(t) != i) continue;
                    Dot(rx + t, ry + 9 - i * 2, Ink);
                    Dot(rx + t, ry - 9 + i * 2, Ink);
                    Dot(rx + 9 - i * 2, ry + t, Ink);
                    Dot(rx - 9 + i * 2, ry + t, Ink);
                }
            }

            for (int i = -2; i <= 2; i++)
            {
                Dot(rx + i, ry + i, Ink);
                Dot(rx + i, ry - i, Ink);
            }

            Dot(rx, ry, Route);
            Dot(rx, ry + 11, Route);   // le nord, en rouge
            Dot(rx - 1, ry + 12, Route);
            Dot(rx + 1, ry + 12, Route);
            return p;
        }

        public static Texture2D Chart(IReadOnlyList<Vector2> route) => Make(Width, Height, Draw(route));

        /// <summary>Médaillon doré en volume (éclairé en haut à gauche), bord bruni, pour un trésor déterré.</summary>
        public static Texture2D Medallion(int size) => Disc(size, C(1f, 0.95f, 0.76f), C(0.88f, 0.66f, 0.26f), C(0.50f, 0.32f, 0.10f), 2);

        /// <summary>Sceau de cire rouge, bord irrégulier, avec un « X » gravé au milieu.</summary>
        public static Texture2D Seal(int size)
        {
            var p = DiscPixels(size, C(0.88f, 0.34f, 0.26f), C(0.62f, 0.12f, 0.08f), C(0.40f, 0.06f, 0.04f), 2, wobble: true);
            int m = size / 2;
            for (int i = -size / 6; i <= size / 6; i++)
            {
                Set(p, size, m + i, m + i, C(0.42f, 0.07f, 0.04f));
                Set(p, size, m + i, m - i, C(0.42f, 0.07f, 0.04f));
            }

            return Make(size, size, p);
        }

        /// <summary>Anneau blanc à halo doux, posé sous le repère choisi.</summary>
        public static Texture2D Ring(int size)
        {
            var p = new Color[size * size];
            float r = size * 0.5f;
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    float band = Mathf.Abs(d - (r - 4f));
                    p[y * size + x] = band < 1.5f ? C(1f, 1f, 0.92f) : C(1f, 0.86f, 0.40f, Mathf.Clamp01(1f - band / 4f) * 0.7f);
                }
            }

            return Make(size, size, p);
        }

        private static Texture2D Disc(int size, Color light, Color body, Color rim, int rimWidth) =>
            Make(size, size, DiscPixels(size, light, body, rim, rimWidth, wobble: false));

        private static Color[] DiscPixels(int size, Color light, Color body, Color rim, int rimWidth, bool wobble)
        {
            var p = new Color[size * size];
            float r = size * 0.5f - 0.5f;
            var center = new Vector2(size * 0.5f, size * 0.5f);
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    Vector2 q = new Vector2(x + 0.5f, y + 0.5f) - center;
                    float edge = r - (wobble ? Mathf.PerlinNoise(Mathf.Atan2(q.y, q.x) * 2f + 3f, 0.5f) * 2.5f : 0f);
                    float d = q.magnitude;
                    if (d > edge)
                    {
                        p[y * size + x] = C(0f, 0f, 0f, 0f);
                        continue;
                    }

                    if (d > edge - rimWidth)
                    {
                        p[y * size + x] = rim;
                        continue;
                    }

                    // Volume : clair vers le haut à gauche, plus sombre en bas à droite, par paliers (pixel art).
                    float lit = Mathf.Clamp01(0.5f + Vector2.Dot(q / r, new Vector2(-0.6f, 0.6f)));
                    float step = Mathf.Round(lit * 3f) / 3f;
                    p[y * size + x] = Color.Lerp(Color.Lerp(rim, body, 0.6f), Color.Lerp(body, light, 0.8f), step);
                }
            }

            return p;
        }

        private static void Set(Color[] p, int size, int x, int y, Color c)
        {
            if (x >= 0 && y >= 0 && x < size && y < size && p[y * size + x].a > 0f) p[y * size + x] = c;
        }

        private static Texture2D Make(int w, int h, Color[] pixels)
        {
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        public static Sprite ToSprite(Texture2D texture) =>
            Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 32f);
    }
}
