using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// Peint le bloc en cours de fouille (<see cref="FossilBlock"/>) : le bureau en bois, la roche dure en couches, la roche
    /// friable, la poussière, puis le fossile dégagé et ses fissures. Deux pixels par case ; y depuis le bas.
    /// </summary>
    public sealed class FossilDigArt
    {
        public const int CellsWide = 110;
        public const int CellsHigh = 84;
        public const int Scale = 2;
        public const int Width = CellsWide * Scale;
        public const int Height = CellsHigh * Scale;

        private static readonly Color Rock = new Color(0.44f, 0.40f, 0.37f);
        private static readonly Color RockTop = new Color(0.52f, 0.48f, 0.44f);
        private static readonly Color Crumble = new Color(0.64f, 0.57f, 0.47f);
        private static readonly Color DustColor = new Color(0.72f, 0.64f, 0.50f);
        private static readonly Color Matrix = new Color(0.50f, 0.43f, 0.35f);
        private static readonly Color CrackInk = new Color(0.14f, 0.09f, 0.07f);

        private readonly Color32[] _fossil;
        private readonly int _fossilWidth;
        private readonly int _fossilHeight;
        private readonly int _left;
        private readonly int _bottom;
        private readonly float[] _grain = new float[Width * Height];
        private readonly bool[] _inside = new bool[Width * Height];
        private readonly bool[] _crack = new bool[Width * Height];
        private readonly Color32[] _pixels = new Color32[Width * Height];

        public FossilDigArt(Color32[] fossil, int width, int height)
        {
            _fossil = fossil;
            _fossilWidth = width;
            _fossilHeight = height;
            _left = (Width - width) / 2;
            _bottom = (Height - height) / 2;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    int i = y * Width + x;
                    float fine = Mathf.PerlinNoise(x * 0.31f, y * 0.31f), wide = Mathf.PerlinNoise(x * 0.06f + 20f, y * 0.06f);
                    _grain[i] = 0.84f + fine * 0.16f + wide * 0.14f + (Hash(x, y) > 0.95f ? -0.12f : 0f);
                    // Contour irrégulier du bloc : un rectangle aux coins très cassés.
                    float dx = Mathf.Min(x, Width - 1 - x) - 14f, dy = Mathf.Min(y, Height - 1 - y) - 2f;
                    float rough = Mathf.PerlinNoise(x * 0.09f + 3f, y * 0.09f + 7f) * 7f;
                    float edge = dx < 34f && dy < 34f ? 34f - new Vector2(34f - dx, 34f - dy).magnitude : Mathf.Min(dx, dy);
                    _inside[i] = edge > rough - 2f;
                }
            }
        }

        /// <summary>Le fossile sans ses bords vides, réduit au besoin pour tenir dans le bloc.</summary>
        public static FossilDigArt Fitted(Color32[] source, int width, int height)
        {
            int x0 = width, x1 = -1, y0 = height, y1 = -1;
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i].a <= 127) continue;
                x0 = Mathf.Min(x0, i % width);
                x1 = Mathf.Max(x1, i % width);
                y0 = Mathf.Min(y0, i / width);
                y1 = Mathf.Max(y1, i / width);
            }

            if (x1 < 0) return new FossilDigArt(source, width, height);
            const int Fine = 3;
            int w = x1 - x0 + 1, h = y1 - y0 + 1;
            float k = Mathf.Min(1f, Mathf.Min((Width - 40f) / w, (Height - 16f) / h));
            int nw = Mathf.Max(1, Mathf.RoundToInt(w * k)), nh = Mathf.Max(1, Mathf.RoundToInt(h * k));
            var result = new Color32[nw * nh];
            for (int i = 0; i < result.Length; i++)
            {
                int r = 0, g = 0, b = 0, count = 0;
                for (int s = 0; s < Fine * Fine; s++)
                {
                    int x = x0 + (int)((i % nw + (s % Fine + 0.5f) / Fine) * w / nw), y = y0 + (int)((i / nw + (s / Fine + 0.5f) / Fine) * h / nh);
                    Color32 c = source[y * width + x];
                    if (c.a <= 127) continue;
                    r += c.r;
                    g += c.g;
                    b += c.b;
                    count++;
                }

                if (count * 2 > Fine * Fine) result[i] = new Color32((byte)(r / count), (byte)(g / count), (byte)(b / count), 255);
            }

            return new FossilDigArt(result, nw, nh);
        }

        public bool IsFossilCell(int cx, int cy) =>
            _inside[(cy * Scale + 1) * Width + cx * Scale + 1] && FossilPixel(cx * Scale + 1, cy * Scale + 1).a > 127;

        private Color32 FossilPixel(int x, int y)
        {
            int fx = x - _left, fy = y - _bottom;
            return fx < 0 || fy < 0 || fx >= _fossilWidth || fy >= _fossilHeight ? new Color32(0, 0, 0, 0) : _fossil[fy * _fossilWidth + fx];
        }

        private static float Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }

        /// <summary>Une fissure part du point touché (en cases) et file en trois branches brisées.</summary>
        public void AddCrack(Vector2 cell, System.Random random)
        {
            float turn = (float)random.NextDouble() * 360f;
            for (int branch = 0; branch < 3; branch++)
            {
                Vector2 p = cell * Scale;
                float angle = turn + branch * 120f;
                for (int step = 0; step < 26; step++)
                {
                    if (step % 5 == 0) angle += (float)random.NextDouble() * 90f - 45f;
                    p += new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                    int x = Mathf.RoundToInt(p.x), y = Mathf.RoundToInt(p.y);
                    if (x < 0 || y < 0 || x >= Width - 1 || y >= Height) break;
                    _crack[y * Width + x] = true;
                    if (step < 14) _crack[y * Width + x + 1] = true;
                }
            }
        }

        public Color32[] Paint(FossilBlock block)
        {
            int Depth(int x, int y) => x < 0 || y < 0 || x >= Width || y >= Height || !_inside[y * Width + x] ? -1 : block.Depth(x / Scale, y / Scale);
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    int i = y * Width + x;
                    if (!_inside[i])
                    {
                        // Le bureau, avec l'ombre du bloc en bas à droite.
                        float wood = y % 28 == 0 ? 0.6f : 0.9f + 0.1f * Mathf.Sin(x * 0.07f + Mathf.Sin(y * 0.8f) * 2f);
                        bool shade = Depth(x - 4, y + 4) >= 0 || Depth(x - 2, y + 2) >= 0;
                        _pixels[i] = Opaque(new Color(0.34f, 0.21f, 0.13f) * wood * (shade ? 0.55f : 1f));
                        continue;
                    }

                    int d = Depth(x, y);
                    Color32 bone = FossilPixel(x, y);
                    Color c = bone.a > 127 ? (Color)bone : Matrix * _grain[i];
                    if (d > FossilBlock.Crumbly) c = (d > 3 ? RockTop : Rock) * _grain[i];
                    else if (d == FossilBlock.Crumbly) c = Crumble * (_grain[i] - (Hash(x / 2, y / 2) > 0.7f ? 0.14f : 0f));
                    else if (d == FossilBlock.Dust) c = Color.Lerp(c, DustColor * _grain[i], Hash(x, y) > 0.25f ? 0.82f : 0.5f);

                    if (_crack[i] && d <= FossilBlock.Dust && bone.a > 127) c = CrackInk;

                    // Relief : arête éclairée en haut à gauche, ombre portée au pied d'une couche plus haute.
                    int left = Depth(x - 1, y), up = Depth(x, y + 1);
                    int cast = Mathf.Max(Mathf.Max(left, up), Mathf.Max(Depth(x - 2, y + 2), Depth(x - 3, y + 1)));
                    if (cast > d) c *= cast - d > 1 ? 0.62f : 0.78f;
                    else if (Mathf.Min(left, up) < d) c *= 1.22f;
                    if (Depth(x + 1, y) < 0 || Depth(x, y - 1) < 0) c *= 0.6f;
                    _pixels[i] = Opaque(c);
                }
            }

            return _pixels;
        }

        private static Color32 Opaque(Color c)
        {
            c.a = 1f;
            return c;
        }
    }
}
