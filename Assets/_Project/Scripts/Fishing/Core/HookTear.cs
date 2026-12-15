using System;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Les hameçons de l'Isonade : ils jaillissent des bords de l'écran au bout de leurs cordes, s'y plantent en l'étoilant, puis
    /// tirent tous d'un coup et l'arrachent en lambeaux, comme sa queue arrache les marins des barques. Calcul pur, testé.
    /// </summary>
    public sealed class HookTear : ISurgePicture
    {
        /// <summary>L'instant où les hameçons tirent (et où l'écran tremble).</summary>
        public const float Yank = 0.41f;

        private const int Width = SurgeCloud.Width, Height = SurgeCloud.Height, Hooks = 9;
        private const float LastThrow = 0.26f, Flight = 0.06f, Pulled = 0.48f, Closing = 0.6f, Closed = 0.8f, Size = 1.7f;

        private static readonly Color Veil = new Color(0.10f, 0.02f, 0.03f);
        private static readonly Color Abyss = new Color(0.05f, 0.01f, 0.03f);
        private static readonly Color Wound = new Color(0.62f, 0.07f, 0.10f);
        private static readonly Color Rim = new Color(0.95f, 0.90f, 0.80f);
        private static readonly Color Iron = new Color(0.42f, 0.43f, 0.48f);
        private static readonly Color Rust = new Color(0.60f, 0.33f, 0.19f);
        private static readonly Color Steel = new Color(0.88f, 0.90f, 0.94f);
        private static readonly Color Straw = new Color(0.78f, 0.64f, 0.38f);
        private static readonly Color Ink = new Color(0.04f, 0.02f, 0.04f);

        /// <summary>Le profil d'un hameçon : la tige, la courbe, la pointe (x vers l'intérieur de l'écran, y sur le côté).</summary>
        private static readonly Vector2[] Profile =
        {
            new Vector2(-17f, 0f), new Vector2(-8f, 0f), new Vector2(0f, 0.4f), new Vector2(4f, 2f), new Vector2(6f, 5.5f), new Vector2(5.6f, 9f),
            new Vector2(3f, 11.6f), new Vector2(-1f, 12.2f), new Vector2(-5f, 10.6f), new Vector2(-8.5f, 7.6f),
        };

        private struct Line
        {
            public Vector2 Edge, Way;
            public float Reach, Start, Side, Seed;
        }

        private readonly Line[] _lines = new Line[Hooks];

        public Color32[] Pixels { get; } = new Color32[Width * Height];

        public HookTear(System.Random random)
        {
            float Roll(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            for (int i = 0; i < Hooks; i++)
            {
                // Tout autour de l'écran, lancés dans le désordre, vers le milieu à peu près.
                float turn = (i + Roll(0.2f, 0.8f)) / Hooks * Mathf.PI * 2f;
                var ray = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
                float out0 = Mathf.Min(Width * 0.5f / Mathf.Max(0.01f, Mathf.Abs(ray.x)), Height * 0.5f / Mathf.Max(0.01f, Mathf.Abs(ray.y)));
                Vector2 middle = new Vector2(Width, Height) * 0.5f, edge = middle + ray * (out0 + 6f);
                Vector2 way = (middle + new Vector2(Roll(-26f, 26f), Roll(-16f, 16f)) - edge).normalized;
                _lines[i] = new Line { Edge = edge, Way = way, Reach = Mathf.Min(Roll(54f, 84f), out0 * 0.78f), Start = 0.03f + (i * 4 % Hooks) / (Hooks - 1f) * (LastThrow - 0.03f), Side = i % 2 == 0 ? 1f : -1f, Seed = Roll(0f, 90f) };
            }
        }

        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            if (t <= 0f || t >= Closed) return;
            float veil = Mathf.Min(Mathf.InverseLerp(0f, 0.08f, t), 1f - Mathf.InverseLerp(Yank, Pulled, t));
            if (veil > 0f)
            {
                Color c = Veil;
                c.a = Mathf.Ceil(veil * 6f) / 6f * 0.5f;
                Color32 shade = c;
                for (int i = 0; i < Pixels.Length; i++) Pixels[i] = shade;
            }

            foreach (Line line in _lines)
            {
                if (t >= Yank) Tear(line, t);
                else if (t >= line.Start + Flight) Star(line, t);
            }

            foreach (Line line in _lines)
            {
                float reach = t < Yank
                    ? line.Reach * Mathf.Pow(Mathf.Clamp01((t - line.Start) / Flight), 0.7f)
                    : line.Reach * (1f - Mathf.Pow(Mathf.InverseLerp(Yank, Pulled, t), 1.6f) * 1.6f);
                if (t > line.Start && reach > -30f) Hook(line, reach, t);
            }
        }

        /// <summary>La déchirure : large au bord de l'écran, en pointe là où l'hameçon s'était planté, au bord dentelé.</summary>
        private void Tear(in Line line, float t)
        {
            float torn = Mathf.InverseLerp(Yank, Pulled, t), heal = 1f - Mathf.InverseLerp(Closing, Closed, t);
            var side = new Vector2(-line.Way.y, line.Way.x);
            for (float s = -8f; s <= line.Reach; s += 0.5f)
            {
                // Elle s'ouvre de la pointe vers le bord, en suivant l'hameçon.
                float k = 1f - Mathf.Max(0f, s) / line.Reach;
                if (k > torn * 1.15f) continue;
                float jag = (Mathf.PerlinNoise(s * 0.45f, line.Seed) - 0.5f) * 5f * Mathf.Min(1f, k * 3f);
                float half = (1.2f + 9.5f * k) * heal + Mathf.Abs(jag) * 0.5f * heal, bow = 5f * Mathf.Sin(k * 3.2f) * line.Side + jag;
                if (half < 0.6f) continue;
                for (float w = -half - 0.9f; w <= half + 0.9f; w += 0.5f)
                {
                    Vector2 at = line.Edge + line.Way * s + side * (w + bow);
                    float rim = half - Mathf.Abs(w);
                    Put(at, rim < 0f ? Rim : rim < 2f ? Wound : Abyss, rim < 0f ? 0.95f : 0.94f);
                }
            }
        }

        /// <summary>L'écran étoilé autour de la pointe, et une goutte de rouge.</summary>
        private void Star(in Line line, float t)
        {
            float grow = Mathf.Clamp01((t - line.Start - Flight) / 0.03f);
            Vector2 at = line.Edge + line.Way * line.Reach;
            for (int i = 0; i < 7; i++)
            {
                float a = (i + 0.6f * Mathf.PerlinNoise(i * 3.7f, line.Seed)) / 7f * Mathf.PI * 2f, length = (8f + 12f * Mathf.PerlinNoise(i * 5.3f, line.Seed + 7f)) * grow;
                for (float s = 2f; s < length; s += 0.5f)
                {
                    float bent = a + 0.35f * Mathf.Sin(s * 0.5f + i);
                    Put(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * s + new Vector2(Mathf.Cos(bent), Mathf.Sin(bent)), Rim, s < length * 0.6f ? 0.9f : 0.5f);
                }
            }
        }

        private void Hook(in Line line, float reach, float t)
        {
            Vector2 at = line.Edge + line.Way * reach, side = new Vector2(-line.Way.y, line.Way.x) * line.Side;
            // Tendues, les cordes vibrent juste avant de tirer.
            float hum = t < Yank && t > line.Start + Flight ? 0.9f * Mathf.Sin(t * 420f + line.Seed) : 0f;
            for (float s = -6f; s < reach - 16f * Size; s += 0.5f)
            for (float w = -2.4f; w <= 2.4f; w += 0.5f)
            {
                float belly = hum * Mathf.Sin(Mathf.Clamp01(s / Mathf.Max(1f, reach)) * Mathf.PI);
                bool twist = Mathf.Repeat(s * 0.28f + w * 0.2f, 1f) < 0.3f;
                Color c = Mathf.Abs(w) > 1.6f ? Ink : twist ? Straw * 0.55f : Straw;
                Put(line.Edge + line.Way * s + side * (w + belly), c, 1f);
            }

            for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < Profile.Length - 1; i++)
            for (float k = 0f; k < 1f; k += 0.12f)
            {
                Vector2 q = Vector2.Lerp(Profile[i], Profile[i + 1], k) * Size;
                float along = (i + k) / (Profile.Length - 1f), r = along > 0.72f ? Mathf.Lerp(2.1f, 0.4f, (along - 0.72f) / 0.28f) : 2.1f;
                Vector2 center = at + line.Way * q.x + side * q.y;
                float reachOut = r + (pass == 0 ? 1.2f : 0f);
                for (float x = -reachOut; x <= reachOut; x += 0.5f)
                for (float y = -reachOut; y <= reachOut; y += 0.5f)
                {
                    if (x * x + y * y > reachOut * reachOut) continue;
                    Color metal = along > 0.82f ? Steel : Color.Lerp(Iron, Rust, Mathf.Round(Mathf.PerlinNoise(q.x * 0.35f + x * 0.4f + line.Seed, q.y * 0.35f + y * 0.4f) * 3f) / 3f * 0.8f);
                    Put(center + new Vector2(x, y), pass == 0 ? Ink : metal * (0.85f + 0.22f * y / Mathf.Max(0.5f, r)), 1f);
                }
            }
        }

        private void Put(Vector2 at, Color c, float alpha)
        {
            int x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            c.a = alpha;
            Pixels[y * Width + x] = c;
        }
    }
}
