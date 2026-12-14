using System;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Le coup de crocs d'Ipupiara : deux longues griffures s'ouvrent en travers de l'écran quand la gueule claque, saignent,
    /// puis se referment avant que la jauge reparte. Calcul pur, testé.
    /// </summary>
    public sealed class FangSlashes : ISurgePicture
    {
        private const int Width = SurgeCloud.Width, Height = SurgeCloud.Height;
        private const int Drips = 14, Drops = 34;
        private const float Cut = 0.05f, CloseFrom = 0.7f, CloseTo = 0.93f;

        private static readonly Color32 Abyss = new Color32(16, 4, 10, 255);
        private static readonly Color32 Dark = new Color32(84, 8, 18, 255);
        private static readonly Color32 Blood = new Color32(168, 18, 26, 255);
        private static readonly Color32 Bright = new Color32(236, 74, 62, 255);
        private static readonly Color32 Torn = new Color32(255, 214, 190, 255);

        private readonly float _grain;
        private readonly Vector3[] _drips = new Vector3[Drips];   // place le long de la griffure, longueur, vitesse
        private readonly Vector4[] _drops = new Vector4[Drops];   // départ le long de la griffure, élan, taille

        public Color32[] Pixels { get; } = new Color32[Width * Height];

        public FangSlashes(System.Random random)
        {
            float Roll(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            _grain = Roll(0f, 80f);
            for (int i = 0; i < Drips; i++) _drips[i] = new Vector3(Roll(0.16f, 0.8f), Roll(10f, 36f), Roll(3f, 7f));
            for (int i = 0; i < Drops; i++) _drops[i] = new Vector4(Roll(0.1f, 0.95f), Roll(-260f, 60f), Roll(-60f, 260f), Roll(0.6f, 2.6f));
        }

        /// <summary>Le milieu de la griffure : du haut à droite vers le bas à gauche, en arc.</summary>
        private static Vector2 Along(int slash, float k) =>
            new Vector2(slash == 0 ? 138f : 206f, slash == 0 ? 131f : 125f) + new Vector2(-92f * k + 20f * Mathf.Sin(k * Mathf.PI), -122f * k);

        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            float since = t - LegendSurgeMath.Snap;
            if (since <= 0f || t >= CloseTo) return;
            float run = Mathf.Clamp01(since / Cut), close = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(CloseFrom, CloseTo, t));
            for (int i = 0; i < Drips; i++) Drip(i, run, since, close);
            for (int slash = 0; slash < 2; slash++) Slash(slash, run, close);
            for (int i = 0; i < Drops; i++) Drop(i, since, close);
        }

        private void Slash(int slash, float run, float close)
        {
            for (float k = 0f; k <= run; k += 0.002f)
            {
                Vector2 at = Along(slash, k), way = (Along(slash, k + 0.01f) - at).normalized, side = new Vector2(-way.y, way.x);
                float shape = Mathf.Pow(Mathf.Sin(Mathf.Clamp(k, 0.001f, 0.999f) * Mathf.PI), 0.7f) * close;
                // Les bords sont déchiquetés, chacun à sa façon.
                float left = (9f + 6f * (Mathf.PerlinNoise(k * 38f, _grain + slash * 9f) - 0.5f)) * shape, right = (9f + 6f * (Mathf.PerlinNoise(k * 38f, _grain + 30f + slash * 9f) - 0.5f)) * shape;
                for (float s = -left; s <= right; s += 0.5f)
                {
                    float edge = s < 0f ? s + left : right - s;
                    Set(at + side * s, edge < 1f ? (s > 0f ? Torn : Bright) : edge < 2.6f ? Blood : edge < 4.6f ? Dark : Abyss);
                }
            }
        }

        private void Drip(int i, float run, float since, float close)
        {
            Vector3 drip = _drips[i];
            if (drip.x > run) return;
            Vector2 from = Along(i % 2, drip.x);
            float length = drip.y * Mathf.Clamp01(since * drip.z) + 6f;
            for (float y = 0f; y <= length * close; y += 0.5f)
            {
                bool tip = y > length * close - 3f;
                for (int x = -1; x <= (tip ? 1 : 0); x++) Set(from + new Vector2(x, -y), x < 0 ? Bright : Blood);
            }
        }

        private void Drop(int i, float since, float close)
        {
            Vector4 drop = _drops[i];
            since -= drop.x * Cut;   // elle jaillit au passage du croc
            if (since <= 0f) return;
            Vector2 at = Along(i % 2, drop.x) + new Vector2(drop.y, drop.z) * since + Vector2.down * (900f * since * since);
            float r = drop.w * close;
            if (r < 0.4f) return;
            for (float x = -r; x <= r; x += 0.5f)
            for (float y = -r; y <= r; y += 0.5f)
                if (x * x + y * y <= r * r) Set(at + new Vector2(x, y), x < 0f && y > 0f ? Bright : Blood);
        }

        private void Set(Vector2 at, Color32 color)
        {
            int x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
            if (x >= 0 && y >= 0 && x < Width && y < Height) Pixels[y * Width + x] = color;
        }
    }
}
