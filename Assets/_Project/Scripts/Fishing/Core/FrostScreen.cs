using System;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Le gel de Skalugsuak : le givre gagne l'écran depuis les bords, le prend d'un coup quand la gueule claque, se fend, puis
    /// éclate en morceaux qui tombent avant que la jauge reparte. Calcul pur, testé.
    /// </summary>
    public sealed class FrostScreen : ISurgePicture
    {
        /// <summary>L'instant où la glace éclate.</summary>
        public const float Shatter = 0.71f;

        private const int Width = SurgeCloud.Width, Height = SurgeCloud.Height, Cell = 17;
        private const int Columns = Width / Cell + 2, Rows = Height / Cell + 2;
        private const float From = 0.26f, CrackFrom = 0.62f, End = 0.95f;

        private readonly Color32[] _ice = new Color32[Width * Height];
        /// <summary>Quand le givre atteint chaque pixel (0 au bord, 1 au centre), et le morceau auquel il appartient.</summary>
        private readonly float[] _reach = new float[Width * Height];
        private readonly short[] _piece = new short[Width * Height];
        private readonly bool[] _seam = new bool[Width * Height];
        private readonly Vector2[] _centers = new Vector2[Columns * Rows];
        private readonly Vector3[] _throws = new Vector3[Columns * Rows];   // élan, puis rotation

        public Color32[] Pixels { get; } = new Color32[Width * Height];

        public FrostScreen(System.Random random)
        {
            float Roll(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            var tone = new float[_centers.Length];
            for (int i = 0; i < _centers.Length; i++)
            {
                var center = new Vector2((i % Columns - 0.5f + Roll(0.1f, 0.9f)) * Cell, (i / Columns - 0.5f + Roll(0.1f, 0.9f)) * Cell);
                _centers[i] = center;
                Vector2 away = (center - new Vector2(Width, Height) * 0.5f) * Roll(1.2f, 3.6f);
                _throws[i] = new Vector3(away.x, away.y + Roll(0f, 160f), Roll(-9f, 9f));
                tone[i] = Roll(-1f, 1f);
            }

            float seed = Roll(0f, 50f);
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                float first = float.MaxValue, second = float.MaxValue;
                int piece = 0, cx = x / Cell, cy = y / Cell;
                for (int i = Mathf.Max(0, cx - 1); i <= Mathf.Min(Columns - 1, cx + 2); i++)
                for (int j = Mathf.Max(0, cy - 1); j <= Mathf.Min(Rows - 1, cy + 2); j++)
                {
                    float d = Vector2.Distance(_centers[j * Columns + i], new Vector2(x, y));
                    if (d < first)
                    {
                        second = first;
                        first = d;
                        piece = j * Columns + i;
                    }
                    else if (d < second) second = d;
                }

                int at = y * Width + x;
                _piece[at] = (short)piece;
                _seam[at] = second - first < 1.1f;

                // Des fougères de givre : un bruit étiré vers le centre de l'écran.
                float dx = x - Width * 0.5f, dy = y - Height * 0.5f, turn = Mathf.Atan2(dy, dx), far = Mathf.Sqrt(dx * dx + dy * dy);
                float fern = Mathf.PerlinNoise(Mathf.Abs(turn) * 9f + seed, far * 0.05f + (turn < 0f ? 30f : 0f)), leaf = Mathf.PerlinNoise(x * 0.22f + seed, y * 0.22f);
                float edge = Mathf.Min(Mathf.Min(x, Width - 1 - x) / (Width * 0.5f), Mathf.Min(y, Height - 1 - y) / (Height * 0.5f));
                _reach[at] = Mathf.Clamp01(edge * 0.75f + fern * 0.36f + leaf * 0.14f - 0.16f);
                float white = Mathf.Clamp01(1.1f - edge * 1.5f + (fern - 0.5f) * 0.9f + (leaf - 0.5f) * 0.5f);
                Color c = Color.Lerp(new Color(0.32f, 0.62f, 0.80f, 0.58f), new Color(0.90f, 0.97f, 1f, 0.97f), Mathf.Round(white * 5f) / 5f);
                float light = 1f + tone[piece] * 0.1f;
                _ice[at] = new Color(Mathf.Min(1f, c.r * light), Mathf.Min(1f, c.g * light), Mathf.Min(1f, c.b * light), c.a);
            }
        }

        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            if (t <= From || t >= End) return;
            if (t < Shatter) Freeze(t);
            else Burst(t - Shatter, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.84f, End, t)));
        }

        private void Freeze(float t)
        {
            // Il gagne lentement depuis les bords, puis tout gèle au claquement.
            float grown = t < LegendSurgeMath.Snap ? 0.42f * Mathf.InverseLerp(From, LegendSurgeMath.Snap, t) : Mathf.Lerp(0.42f, 1.05f, Mathf.InverseLerp(LegendSurgeMath.Snap, LegendSurgeMath.Snap + 0.05f, t));
            float crack = Mathf.InverseLerp(CrackFrom, Shatter - 0.02f, t) * Width * 0.62f;
            for (int i = 0; i < Pixels.Length; i++)
            {
                float behind = grown - _reach[i];
                if (behind < 0f) continue;
                int dx = i % Width - Width / 2, dy = i / Width - Height / 2;
                bool split = _seam[i] && dx * dx + dy * dy < crack * crack;
                Pixels[i] = split || behind < 0.025f ? new Color32(255, 255, 255, 255) : _ice[i];
            }
        }

        /// <summary>Chaque morceau part en tournant et tombe.</summary>
        private void Burst(float since, float size)
        {
            const int reach = Cell + 6;
            if (size < 0.05f) return;
            for (int piece = 0; piece < _centers.Length; piece++)
            {
                Vector3 push = _throws[piece];
                Vector2 from = _centers[piece], at = from + new Vector2(push.x, push.y) * since + Vector2.down * (2600f * since * since);
                float turn = push.z * since, cos = Mathf.Cos(turn) / size, sin = Mathf.Sin(turn) / size;
                for (int y = Mathf.Max(0, (int)at.y - reach); y <= Mathf.Min(Height - 1, (int)at.y + reach); y++)
                for (int x = Mathf.Max(0, (int)at.x - reach); x <= Mathf.Min(Width - 1, (int)at.x + reach); x++)
                {
                    float dx = x - at.x, dy = y - at.y;
                    int sx = Mathf.RoundToInt(from.x + dx * cos + dy * sin), sy = Mathf.RoundToInt(from.y - dx * sin + dy * cos);
                    if (sx < 0 || sy < 0 || sx >= Width || sy >= Height) continue;
                    int source = sy * Width + sx;
                    if (_piece[source] != piece) continue;
                    Pixels[y * Width + x] = _seam[source] ? new Color32(255, 255, 255, 255) : _ice[source];
                }
            }
        }
    }
}
