using System;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Le nuage d'encre d'une légende qui surgit : des bouffées crachées sur son passage gonflent jusqu'à noyer l'écran, puis
    /// se déchirent en lambeaux et laissent revoir la jauge. Calcul pur, testé ; le temps va de 0 à 1 comme dans
    /// <see cref="LegendSurgeMath"/>.
    /// </summary>
    public sealed class InkCloud
    {
        public const int Width = 240;
        public const int Height = 135;
        private const int Puffs = 18;
        private const float FirstPuff = 0.36f, LastPuff = 0.56f, TearFrom = 0.66f, TearTo = 0.95f;

        private static readonly Color32 Core = new Color32(9, 7, 16, 255);
        private static readonly Color32 Swirl = new Color32(25, 18, 38, 255);
        private static readonly Color32 Edge = new Color32(46, 34, 66, 255);

        private readonly Vector2[] _from = new Vector2[Puffs];
        private readonly Vector2[] _to = new Vector2[Puffs];
        private readonly float[] _size = new float[Puffs];

        /// <summary>L'image du nuage, y depuis le bas.</summary>
        public Color32[] Pixels { get; } = new Color32[Width * Height];

        public InkCloud(System.Random random)
        {
            for (int i = 0; i < Puffs; i++)
            {
                // Crachée là où passe la bête, la bouffée dérive vers sa case : à elles toutes, elles couvrent l'écran.
                float born = Birth(i);
                _from[i] = new Vector2(Width * (0.5f + 0.5f * LegendSurgeMath.Across(born)), Height * 0.5f);
                int column = i % 6, row = i / 6;
                _to[i] = new Vector2(Width * (column + 0.2f + 0.6f * (float)random.NextDouble()) / 6f, Height * (row + 0.2f + 0.6f * (float)random.NextDouble()) / 3f);
                _size[i] = Mathf.Lerp(50f, 66f, (float)random.NextDouble());
            }
        }

        private static float Birth(int puff) => Mathf.Lerp(FirstPuff, LastPuff, (puff * 7 % Puffs) / (Puffs - 1f));

        /// <summary>Redessine le nuage à cet instant.</summary>
        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            if (t <= FirstPuff || t >= TearTo) return;
            var at = new Vector2[Puffs];
            var reach = new float[Puffs];
            for (int i = 0; i < Puffs; i++)
            {
                float grown = 1f - Mathf.Exp(-Mathf.Max(0f, t - Birth(i)) / 0.055f);
                at[i] = Vector2.Lerp(_from[i], _to[i], grown);
                reach[i] = _size[i] * grown;
            }

            float tear = Mathf.InverseLerp(TearFrom, TearTo, t), floor = 0.16f + 1.25f * tear, drift = t * 5f;
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                float ink = 0f, front = 0f, lit = 0f;
                for (int i = 0; i < Puffs; i++)
                {
                    float r = reach[i], dx = x - at[i].x, dy = y - at[i].y, d = dx * dx + dy * dy;
                    if (d >= r * r) continue;
                    float near = 1f - d / (r * r);
                    ink += near * near;
                    if (near <= front) continue;
                    front = near;
                    lit = (dy * 0.85f - dx * 0.45f) / r;
                }

                if (ink <= 0.01f) continue;
                float smoke = Mathf.PerlinNoise(x * 0.045f + drift, y * 0.06f + 7f), wisp = Mathf.PerlinNoise(x * 0.14f + 40f, y * 0.14f - drift + 60f);
                float over = Mathf.Min(1f, ink) + (smoke - 0.5f) * 0.6f + (wisp - 0.5f) * 0.24f - floor;
                if (over <= 0f) continue;
                // Chaque bouffée est une boule, éclairée par le haut.
                lit += (smoke - 0.5f) * 0.5f + (wisp - 0.5f) * 0.45f;
                Pixels[y * Width + x] = over < 0.05f || lit > 0.46f ? Edge : over < 0.12f || lit > 0.2f ? Swirl : Core;
            }
        }
    }
}
