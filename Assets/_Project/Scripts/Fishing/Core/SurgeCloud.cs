using System;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Le nuage d'une légende qui surgit. L'encre du Kraken : des bouffées crachées sur son passage gonflent jusqu'à noyer
    /// l'écran. La vase de Bramafan : son coup de pince la soulève du fond, avec une volée de cailloux. Puis le nuage se déchire
    /// en lambeaux et laisse revoir la jauge. Calcul pur, testé ; le temps va de 0 à 1 comme dans
    /// <see cref="LegendSurgeMath"/>.
    /// </summary>
    public sealed class SurgeCloud : ISurgePicture
    {
        public const int Width = 240;
        public const int Height = 135;
        private const int Puffs = 18;
        private const int Stones = 26;
        private const float TearTo = 0.95f;

        private readonly bool _mud;
        private readonly float _first, _last, _tearFrom, _spread;
        private readonly Color32 _core, _swirl, _edge;
        // Les cailloux : départ et élan, en cases de l'image.
        private readonly Vector2[] _stones = new Vector2[Stones];
        private readonly Vector2[] _throws = new Vector2[Stones];

        private readonly Vector2[] _from = new Vector2[Puffs];
        private readonly Vector2[] _to = new Vector2[Puffs];
        private readonly float[] _size = new float[Puffs];

        /// <summary>L'image du nuage, y depuis le bas.</summary>
        public Color32[] Pixels { get; } = new Color32[Width * Height];

        /// <param name="effect"><see cref="SurgeEffect.Ink"/> ou <see cref="SurgeEffect.Mud"/>.</param>
        public SurgeCloud(SurgeEffect effect, System.Random random)
        {
            _mud = effect == SurgeEffect.Mud;
            _first = _mud ? LegendSurgeMath.Snap : 0.36f;
            _last = _mud ? LegendSurgeMath.Snap + 0.07f : 0.56f;
            _tearFrom = _mud ? 0.68f : 0.66f;
            _spread = _mud ? 0.045f : 0.055f;
            _core = _mud ? new Color32(58, 46, 32, 255) : new Color32(9, 7, 16, 255);
            _swirl = _mud ? new Color32(84, 68, 45, 255) : new Color32(25, 18, 38, 255);
            _edge = _mud ? new Color32(118, 98, 64, 255) : new Color32(46, 34, 66, 255);
            float Roll(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            for (int i = 0; i < Stones; i++)
            {
                _stones[i] = new Vector2(Width * Roll(0.25f, 0.75f), -4f);
                _throws[i] = new Vector2((_stones[i].x - Width * 0.5f) * Roll(2f, 7f), Roll(420f, 900f));
            }

            for (int i = 0; i < Puffs; i++)
            {
                // Crachée là où passe la bête, la bouffée dérive vers sa case : à elles toutes, elles couvrent l'écran.
                float born = Birth(i);
                _from[i] = new Vector2(Width * (0.5f + 0.5f * LegendSurgeMath.Across(born)), Height * 0.5f);
                int column = i % 6, row = i / 6;
                _to[i] = new Vector2(Width * (column + 0.2f + 0.6f * (float)random.NextDouble()) / 6f, Height * (row + 0.2f + 0.6f * (float)random.NextDouble()) / 3f);
                _size[i] = Roll(50f, 66f);
                if (!_mud) continue;
                // La vase part du fond, sous la bête, et s'arrête avant le haut de l'écran.
                _from[i] = new Vector2(Mathf.Lerp(Width * 0.5f, _to[i].x, 0.6f), -24f);
                _to[i].y = Height * (row * 0.22f - 0.02f + Roll(0f, 0.12f));
                _size[i] = Roll(34f, 48f);
            }
        }

        private float Birth(int puff) => Mathf.Lerp(_first, _last, (puff * 7 % Puffs) / (Puffs - 1f));

        /// <summary>Redessine le nuage à cet instant.</summary>
        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            if (t <= _first || t >= TearTo) return;
            var at = new Vector2[Puffs];
            var reach = new float[Puffs];
            for (int i = 0; i < Puffs; i++)
            {
                float grown = 1f - Mathf.Exp(-Mathf.Max(0f, t - Birth(i)) / _spread);
                at[i] = Vector2.Lerp(_from[i], _to[i], grown);
                reach[i] = _size[i] * grown;
            }

            float tear = Mathf.InverseLerp(_tearFrom, TearTo, t), floor = 0.16f + 1.25f * tear, drift = t * 5f;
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
                Pixels[y * Width + x] = over < 0.05f || lit > 0.46f ? _edge : over < 0.12f || lit > 0.2f ? _swirl : _core;
            }

            if (_mud) ThrowStones(t - _first);
        }

        /// <summary>Les cailloux volent puis retombent.</summary>
        private void ThrowStones(float since)
        {
            for (int i = 0; i < Stones; i++)
            {
                int cx = (int)(_stones[i].x + _throws[i].x * since), cy = (int)(_stones[i].y + _throws[i].y * since - 2600f * since * since), r = 1 + i % 3;
                for (int x = -r - 1; x <= r + 1; x++)
                for (int y = -r - 1; y <= r + 1; y++)
                {
                    int px = cx + x, py = cy + y, d = x * x + y * y;
                    if (d > (r + 1) * (r + 1) || px < 0 || py < 0 || px >= Width || py >= Height) continue;
                    Pixels[py * Width + px] = d > r * r + 1 ? new Color32(24, 20, 20, 255) : y - x > 0 ? new Color32(150, 142, 126, 255) : new Color32(98, 90, 82, 255);
                }
            }
        }
    }
}
