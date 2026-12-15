using System;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// La légende de Long Vuong : des pitons de calcaire jaillissent de la mer l'un après l'autre, puis sa queue les fait voler en
    /// éclats et soulève une vague qui balaie l'écran avant de s'écouler. Calcul pur, testé.
    /// </summary>
    public sealed class KarstWave : ISurgePicture
    {
        /// <summary>L'instant du coup de queue (et où l'écran tremble).</summary>
        public const float Strike = 0.41f;

        private const int Width = SurgeCloud.Width, Height = SurgeCloud.Height, Count = 8;
        private const float LastRise = 0.27f, Rising = 0.09f, Fallen = 0.64f, Crossed = 0.62f, Draining = 0.56f, Drained = 0.8f;

        private static readonly Color Veil = new Color(0.02f, 0.09f, 0.09f);
        private static readonly Color Stone = new Color(0.55f, 0.56f, 0.52f);
        private static readonly Color Ochre = new Color(0.70f, 0.62f, 0.48f);
        private static readonly Color Moss = new Color(0.10f, 0.25f, 0.13f);
        private static readonly Color Leaf = new Color(0.38f, 0.56f, 0.24f);
        private static readonly Color Deep = new Color(0.02f, 0.20f, 0.24f);
        private static readonly Color Water = new Color(0.10f, 0.46f, 0.48f);
        private static readonly Color Foam = new Color(0.90f, 0.98f, 0.95f);
        private static readonly Color Ink = new Color(0.02f, 0.05f, 0.06f);

        private struct Chip
        {
            public Vector2 Center, Speed;
        }

        private sealed class Piton
        {
            public int Left, Wide, Tall;
            public float Start, Seed;
            public Color32[] Rock;
            public Chip[] Chips;
            public byte[] Owner;
        }

        private readonly Piton[] _pitons = new Piton[Count];
        private readonly float _seed;

        public Color32[] Pixels { get; } = new Color32[Width * Height];

        public KarstWave(System.Random random)
        {
            float Roll(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            _seed = Roll(0f, 90f);
            for (int i = 0; i < Count; i++)
            {
                // Grands sur les côtés, plus bas au milieu : la bête se voit passer.
                float at = (i + Roll(0.3f, 0.7f)) / Count, side = Mathf.Abs(at * 2f - 1f);
                int tall = Mathf.RoundToInt(Mathf.Lerp(46f, 104f, side) + Roll(-10f, 14f)), wide = Mathf.RoundToInt(Roll(26f, 34f) + tall * 0.1f);
                _pitons[i] = Carve(random, Mathf.RoundToInt(at * Width) - wide / 2, wide, tall, 0.03f + (i * 3 % Count) / (Count - 1f) * (LastRise - 0.03f), Roll(0f, 90f));
            }
        }

        /// <summary>Taille un piton : parois droites striées, sommet couvert de jungle, et les éclats où il se brisera.</summary>
        private static Piton Carve(System.Random random, int left, int wide, int tall, float start, float seed)
        {
            var piton = new Piton { Left = left, Wide = wide, Tall = tall, Start = start, Seed = seed, Rock = new Color32[wide * tall], Owner = new byte[wide * tall], Chips = new Chip[Mathf.Max(8, tall / 5)] };
            for (int i = 0; i < piton.Chips.Length; i++)
            {
                var at = new Vector2((float)random.NextDouble() * wide, (float)random.NextDouble() * tall);
                // Ils volent vers l'avant, dans le sens du coup de queue, et vers le haut.
                piton.Chips[i] = new Chip { Center = at, Speed = new Vector2(160f + 420f * (float)random.NextDouble(), 120f + 420f * (float)random.NextDouble()) };
            }

            for (int x = 0; x < wide; x++)
            for (int y = 0; y < tall; y++)
            {
                float k = y / (float)tall, s = (x + 0.5f) / wide * 2f - 1f;
                float half = (k < 0.1f ? 0.94f : k < 0.6f ? 0.84f : 0.84f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((k - 0.6f) / 0.42f, 2.4f)))) + (Mathf.PerlinNoise(y * 0.14f + seed, s > 0f ? 3f : 11f) - 0.5f) * 0.3f;
                float rim = (half - Mathf.Abs(s)) * wide * 0.5f;
                if (rim < 0f) continue;
                float streak = Mathf.PerlinNoise(x * 0.42f + seed, y * 0.05f) - 0.5f, grain = Mathf.PerlinNoise(x * 0.7f + seed, y * 0.7f) - 0.5f;
                float light = 0.8f - 0.42f * s + streak * 0.9f + grain * 0.3f;
                Color c = Color.Lerp(Stone, Ochre, Mathf.Clamp01(streak * 2.4f));
                if (Mathf.PerlinNoise(x * 0.17f + seed, y * 0.17f + 40f) + (k - 0.5f) * 0.62f > 0.63f)
                {
                    c = Color.Lerp(Moss, Leaf, Mathf.Clamp01(0.45f + grain * 2f - s * 0.4f));
                    light = 1f + grain * 0.6f;
                }

                c = rim < 1.2f ? Ink : c * Mathf.Clamp(Mathf.Round(light * 7f) / 7f, 0.25f, 1.3f);
                c.a = 1f;
                piton.Rock[y * wide + x] = c;
                float best = float.MaxValue;
                for (int i = 0; i < piton.Chips.Length; i++)
                {
                    float d = (piton.Chips[i].Center - new Vector2(x, y)).sqrMagnitude;
                    if (d >= best) continue;
                    best = d;
                    piton.Owner[y * wide + x] = (byte)i;
                }
            }

            return piton;
        }

        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            if (t <= 0f || t >= Drained) return;
            float veil = Mathf.Min(Mathf.InverseLerp(0f, 0.08f, t), 1f - Mathf.InverseLerp(Strike, Strike + 0.08f, t));
            if (veil > 0f)
            {
                Color c = Veil;
                c.a = Mathf.Ceil(veil * 6f) / 6f * 0.45f;
                Color32 shade = c;
                for (int i = 0; i < Pixels.Length; i++) Pixels[i] = shade;
            }

            foreach (Piton piton in _pitons)
            {
                if (t < Strike) Rise(piton, t);
                else if (t < Fallen) Burst(piton, t);
            }

            if (t >= Strike) Sweep(t);
        }

        private void Rise(Piton piton, float t)
        {
            float k = Mathf.Clamp01((t - piton.Start) / Rising);
            if (k <= 0f) return;
            // Il jaillit, dépasse un peu, puis se cale ; ils grondent tous juste avant le coup de queue.
            float up = k < 1f ? 1.08f * Mathf.Sin(k * Mathf.PI * 0.5f) : 1f + 0.08f * Mathf.Max(0f, 1f - (t - piton.Start - Rising) / 0.03f);
            int shake = t > Strike - 0.05f || k < 1f ? (Mathf.RoundToInt(t * 260f + piton.Seed) & 1) : 0, down = Mathf.RoundToInt((1f - up) * piton.Tall);
            for (int x = 0; x < piton.Wide; x++)
            for (int y = Mathf.Max(0, down); y < piton.Tall; y++)
            {
                Color32 c = piton.Rock[y * piton.Wide + x];
                if (c.a != 0) Put(piton.Left + x + shake, y - down, c);
            }

            // L'écume au pied, et les gerbes d'eau quand il perce la surface.
            float splash = Mathf.Clamp01(1.4f - (t - piton.Start) / 0.1f);
            for (int x = -5; x < piton.Wide + 5; x++)
            {
                float lap = 3f + 5f * Mathf.PerlinNoise(x * 0.3f + piton.Seed, t * 30f) + splash * 22f * Mathf.Pow(Mathf.PerlinNoise(x * 0.5f + piton.Seed, t * 14f), 2f);
                for (int y = 0; y < lap; y++) Put(piton.Left + x, y, y > lap - 2.5f ? Foam : Water);
            }
        }

        private void Burst(Piton piton, float t)
        {
            float age = (t - Strike) / (Fallen - Strike);
            for (int x = 0; x < piton.Wide; x++)
            for (int y = 0; y < piton.Tall; y++)
            {
                int at = y * piton.Wide + x;
                Color32 c = piton.Rock[at];
                if (c.a == 0) continue;
                Chip chip = piton.Chips[piton.Owner[at]];
                // Chaque éclat rapetisse un peu en volant : on voit le jour entre eux.
                Vector2 arm = new Vector2(x, y) - chip.Center;
                if (Mathf.Abs(arm.x) + Mathf.Abs(arm.y) > 13f - age * 8f) continue;
                Vector2 go = chip.Center + arm + chip.Speed * age + new Vector2(0f, -640f * age * age);
                Put(piton.Left + Mathf.RoundToInt(go.x), Mathf.RoundToInt(go.y), c);
            }
        }

        /// <summary>La vague : une crête d'écume qui traverse l'écran, l'eau derrière elle, puis tout s'écoule vers le bas.</summary>
        private void Sweep(float t)
        {
            float front = Mathf.Lerp(-30f, Width + 80f, Mathf.InverseLerp(Strike, Crossed, t)), drain = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Draining, Drained, t));
            for (int x = 0; x < Width; x++)
            {
                float behind = front - x, ripple = Mathf.PerlinNoise(x * 0.06f + _seed, t * 16f) - 0.5f;
                if (behind < -16f) continue;
                // La lèvre de la vague s'avance au-dessus du creux.
                float top = behind < 26f ? 118f - Mathf.Pow((behind - 14f) / 30f, 2f) * 40f : Mathf.Lerp(62f, 116f, Mathf.Exp(-(behind - 26f) / 34f));
                top = (top + ripple * 18f) * drain;
                float floor = behind < 12f ? Mathf.Lerp(top - 4f, 0f, Mathf.Pow(Mathf.Clamp01((behind + 16f) / 28f), 2.2f)) : 0f;
                for (int y = Mathf.Max(0, Mathf.FloorToInt(floor)); y < Mathf.Min(Height, top); y++)
                {
                    float under = top - y, line = Mathf.Repeat((behind * 0.5f + y * 0.8f + 9f * Mathf.PerlinNoise(x * 0.05f, y * 0.06f + _seed)) / 11f, 1f);
                    float froth = 3f + 7f * Mathf.PerlinNoise(x * 0.22f + t * 40f, _seed + 3f);
                    Color c = under < froth || (behind < 12f && y - floor < 2.5f) ? Foam : line < 0.14f ? Color.Lerp(Water, Foam, 0.45f) : Color.Lerp(Water, Deep, Mathf.Clamp01(under / 70f));
                    // Épaisse à la crête, claire derrière : la bête se voit au travers.
                    float alpha = under < froth ? 0.95f : Mathf.Lerp(0.92f, 0.42f, Mathf.InverseLerp(18f, 60f, behind)) * Mathf.Lerp(0.5f, 1f, drain);
                    c.a = Mathf.Ceil(alpha * 8f) / 8f;
                    Put(x, y, c);
                }
            }

            // Les embruns, devant et au-dessus de la crête.
            for (int i = 0; i < 70; i++)
            {
                float a = Mathf.PerlinNoise(i * 7.3f, _seed), b = Mathf.PerlinNoise(i * 3.1f, _seed + 20f), hop = Mathf.Repeat(t * 9f + i * 0.37f, 1f);
                int x = Mathf.RoundToInt(front + 30f - a * 110f + hop * 26f), y = Mathf.RoundToInt((92f + b * 46f + 40f * hop * (1f - hop)) * drain), size = i % 4 == 0 ? 2 : 1;
                for (int dx = 0; dx < size; dx++)
                for (int dy = 0; dy < size; dy++) Put(x + dx, y + dy, Foam);
            }
        }

        private void Put(int x, int y, Color32 c)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            Pixels[y * Width + x] = c;
        }
    }
}
