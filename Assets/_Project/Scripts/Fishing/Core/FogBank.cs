using System;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Le brouillard du Naufrageur : la brume noie l'écran, on n'y voit plus que la lueur verte de sa lanterne qui approche, puis
    /// un coup de scie la déchire en travers et elle se retire avant que la jauge reparte. Calcul pur, testé.
    /// </summary>
    public sealed class FogBank : ISurgePicture
    {
        /// <summary>L'instant du coup de scie.</summary>
        public const float Tear = 0.43f;

        private const int Width = SurgeCloud.Width, Height = SurgeCloud.Height;
        private const float Full = 0.2f, FadeFrom = 0.62f, End = 0.93f, Glow = 58f;

        private static readonly Color Deep = new Color(0.30f, 0.39f, 0.41f);
        private static readonly Color Pale = new Color(0.74f, 0.81f, 0.80f);
        private static readonly Color Green = new Color(0.41f, 1f, 0.66f);
        private static readonly Color Heart = new Color(0.90f, 1f, 0.93f);
        private static readonly Vector2 Middle = new Vector2(124f, 70f);
        private static readonly Vector2 Way = new Vector2(0.93f, -0.37f).normalized;

        private readonly float _seed;

        public Color32[] Pixels { get; } = new Color32[Width * Height];

        public FogBank(System.Random random) => _seed = (float)random.NextDouble() * 60f;

        /// <summary>Où se trouve la lanterne à l'écran, d'après la trajectoire de la bête (voir LegendSurge et WreckSharkArt).</summary>
        public static Vector2 Lantern(float t)
        {
            float turn = Mathf.Lerp(16f, -16f, t) * Mathf.Deg2Rad, cos = Mathf.Cos(turn), sin = Mathf.Sin(turn);
            var held = new Vector2(53f, 22f);
            return new Vector2(Width * 0.5f + LegendSurgeMath.Across(t) * 219f + held.x * cos - held.y * sin,
                Height * 0.5f + Mathf.Lerp(-85f, 2.5f, LegendSurgeMath.Rise(t)) + held.x * sin + held.y * cos);
        }

        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            if (t <= 0f || t >= End) return;
            float come = Mathf.InverseLerp(0f, Full, t), gone = Mathf.InverseLerp(FadeFrom, End, t), drift = t * 34f;
            Vector2 lamp = Lantern(t);
            float shine = Mathf.InverseLerp(0.08f, 0.24f, t) * (0.92f + 0.08f * Mathf.Sin(t * 130f)) * (1f - Mathf.InverseLerp(Tear, Tear + 0.12f, t));
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                float px = x, py = y;
                bool lip = false;
                if (t > Tear)
                {
                    // La déchirure court de gauche à droite, aux bords en dents de scie, et pousse la brume des deux côtés.
                    float along = (x - Middle.x) * Way.x + (y - Middle.y) * Way.y, off = (y - Middle.y) * Way.x - (x - Middle.x) * Way.y;
                    float since = t - Tear - Mathf.InverseLerp(-130f, 130f, along) * 0.05f;
                    if (since > 0f)
                    {
                        float open = 74f * (1f - Mathf.Exp(-since * 7f)) + 3f, tooth = Mathf.Abs(Mathf.Repeat(along / 13f, 1f) - 0.5f) * 2f;
                        float edge = open - 9f * tooth * Mathf.Clamp01(open / 12f), far = Mathf.Abs(off);
                        if (far < edge) continue;
                        lip = far < edge + 1.6f && gone < 0.5f;
                        float side = off > 0f ? open : -open;
                        px += Way.y * side;
                        py -= Way.x * side;
                    }
                }

                // Des bancs étirés qui dérivent, éclairés par le dessus.
                float wisp = Puff(px, py, drift), above = Puff(px, py + 5f, drift);
                float shade = Mathf.Clamp01(0.40f + (wisp - 0.5f) * 1.2f + (wisp - above) * 1.3f + (y / (float)Height - 0.5f) * 0.45f);
                float reach = Mathf.Min(Mathf.Min(x, Width - 1 - x) / (Width * 0.5f), y / (float)Height * 1.1f);   // elle entre par les côtés et par l'eau
                float thick = Mathf.Clamp01((come * 1.9f - reach - (1f - wisp) * 0.8f) * 3f) * Mathf.Clamp01((1.15f + wisp * 0.5f - gone * 1.75f) * 1.6f - 0.4f);
                if (thick <= 0.02f) continue;
                Color c = Color.Lerp(Deep, Pale, Mathf.Round(shade * 11f + ((x + y) % 2 == 0 ? 0.22f : -0.22f)) / 11f);
                float alpha = Mathf.Ceil(thick * 5f) / 5f * 0.97f;
                float d = Vector2.Distance(new Vector2(x, y), lamp) * (1.12f - 0.24f * wisp);
                if (d < Glow && shine > 0f)
                {
                    // La lueur : un coeur blanc, un halo vert par paliers, et la bête qu'on devine dedans.
                    float halo = Mathf.Round((1f - d / Glow) * 7f) / 7f * shine;
                    c = d < 3.5f ? Color.Lerp(c, Heart, shine) : Color.Lerp(c, Green, Mathf.Min(1f, halo * 1.25f));
                    if (d >= 3.5f) alpha *= 1f - 0.5f * halo;
                }

                if (lip) c = Color.Lerp(c, Color.white, 0.75f);
                c.a = alpha;
                Pixels[y * Width + x] = c;
            }
        }

        private float Puff(float x, float y, float drift)
        {
            // Un premier bruit tord le second : des volutes, pas des vagues.
            float bend = Mathf.PerlinNoise(x * 0.018f + _seed, y * 0.026f + drift * 0.04f) - 0.5f;
            return Mathf.PerlinNoise(x * 0.014f + _seed + drift * 0.05f + bend * 1.2f, y * 0.024f + 7f + bend) * 0.66f + Mathf.PerlinNoise(x * 0.04f - drift * 0.06f + 40f + bend * 2f, y * 0.058f + _seed) * 0.34f;
        }
    }
}
