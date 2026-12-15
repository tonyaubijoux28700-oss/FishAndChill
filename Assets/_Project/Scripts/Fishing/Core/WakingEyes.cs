using System;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Les yeux de Rannamaari : l'écran plonge dans le noir, des dizaines d'yeux dorés s'y ouvrent deux par deux, puis se ferment
    /// tous d'un coup et la nuit se lève quand il surgit. Calcul pur, testé.
    /// </summary>
    public sealed class WakingEyes : ISurgePicture
    {
        private const int Width = SurgeCloud.Width, Height = SurgeCloud.Height, Pairs = 24;
        private const float Dark = 0.08f, FirstOpen = 0.08f, LastOpen = 0.36f, Shut = 0.4f, Lift = 0.52f;

        private static readonly Color Night = new Color(0.02f, 0.015f, 0.05f);
        private static readonly Color Pale = new Color(1f, 0.96f, 0.78f);
        private static readonly Color Gold = new Color(1f, 0.78f, 0.34f);
        private static readonly Color Ember = new Color(0.94f, 0.46f, 0.14f);

        private readonly Vector4[] _pairs = new Vector4[Pairs];   // centre, taille, instant où ils s'ouvrent
        private readonly float[] _tilt = new float[Pairs];

        public Color32[] Pixels { get; } = new Color32[Width * Height];

        public WakingEyes(System.Random random)
        {
            float Roll(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            for (int i = 0; i < Pairs; i++)
            {
                // Des places assez écartées les unes des autres.
                Vector2 at = default;
                for (int tries = 0; tries < 30; tries++)
                {
                    at = new Vector2(Roll(10f, Width - 10f), Roll(10f, Height - 10f));
                    bool free = true;
                    for (int j = 0; j < i && free; j++) free = Vector2.Distance(at, new Vector2(_pairs[j].x, _pairs[j].y)) > 26f;
                    if (free) break;
                }

                float size = Roll(2.6f, 6.4f);
                _pairs[i] = new Vector4(at.x, at.y, size, Mathf.Lerp(FirstOpen, LastOpen, i / (Pairs - 1f)) + Roll(-0.02f, 0.02f));
                _tilt[i] = Roll(-0.25f, 0.25f);
            }
        }

        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            if (t <= 0f || t >= Lift) return;
            float night = Mathf.Min(Mathf.InverseLerp(0f, Dark, t), 1f - Mathf.InverseLerp(Shut + 0.03f, Lift, t));
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                float dx = x / (float)Width - 0.5f, dy = y / (float)Height - 0.5f, corner = Mathf.Clamp01((dx * dx + dy * dy) * 2.4f);
                Color c = Night;
                c.a = Mathf.Ceil(night * (0.86f + 0.12f * corner) * 6f) / 6f;
                Pixels[y * Width + x] = c;
            }

            for (int i = 0; i < Pairs; i++)
            {
                Vector4 pair = _pairs[i];
                float open = Mathf.Clamp01((t - pair.w) / 0.035f) * (1f - Mathf.Clamp01((t - Shut) / 0.03f));
                if (open <= 0f) continue;
                var side = new Vector2(Mathf.Cos(_tilt[i]), Mathf.Sin(_tilt[i]));
                for (int k = -1; k <= 1; k += 2) Eye(new Vector2(pair.x, pair.y) + side * (k * pair.z * 1.7f), pair.z, open, _tilt[i] + k * 0.18f);
            }
        }

        /// <summary>Un oeil en amande qui s'ouvre (pupille fendue, halo doré autour).</summary>
        private void Eye(Vector2 at, float r, float open, float tilt)
        {
            float cos = Mathf.Cos(tilt), sin = Mathf.Sin(tilt);
            int reach = Mathf.CeilToInt(r * 2.4f);
            for (int y = -reach; y <= reach; y++)
            for (int x = -reach; x <= reach; x++)
            {
                int px = Mathf.RoundToInt(at.x) + x, py = Mathf.RoundToInt(at.y) + y;
                if (px < 0 || py < 0 || px >= Width || py >= Height) continue;
                float u = (x * cos + y * sin) / r, v = (-x * sin + y * cos) / r;
                float lens = 0.6f * open * (1f - u * u), d = Mathf.Sqrt(u * u + v * v);
                int at0 = py * Width + px;
                if (Mathf.Abs(u) < 1f && Mathf.Abs(v) < lens)
                {
                    float iris = Mathf.Sqrt(u * u + v * v * 2f);
                    Color c = Color.Lerp(Pale, Color.Lerp(Gold, Ember, Mathf.Clamp01(iris * 1.4f - 0.4f)), Mathf.Clamp01(iris * 2.2f));
                    if (Mathf.Abs(u) < 0.13f + 0.05f * (1f - open)) c = Night;
                    c.a = 1f;
                    Pixels[at0] = c;
                }
                else if (d < 2.4f)
                {
                    // Le halo : par paliers, posé sur la nuit.
                    float glow = Mathf.Round((1f - d / 2.4f) * 4f) / 4f * 0.5f * open;
                    Color under = Pixels[at0];
                    Color c = Color.Lerp(under, Ember, glow);
                    c.a = Mathf.Max(under.a, glow);
                    Pixels[at0] = c;
                }
            }
        }
    }
}
