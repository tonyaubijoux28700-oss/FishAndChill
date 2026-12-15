using System;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Les filaments de la Guêpe de mer : ils s'abattent du haut de l'écran l'un après l'autre, annelés et luisants, puis s'arrachent
    /// tous d'un coup. Là où ils ont touché, des brûlures en échelle (celles des vraies cuboméduses) rougeoient puis s'effacent.
    /// Calcul pur, testé.
    /// </summary>
    public sealed class StingingStrands : ISurgePicture
    {
        /// <summary>L'instant où les filaments s'arrachent (et où l'écran tremble).</summary>
        public const float Lash = 0.4f;

        private const int Width = SurgeCloud.Width, Height = SurgeCloud.Height, Strands = 13;
        private const float LastFall = 0.22f, FallTime = 0.11f, Gone = 0.48f, Healed = 0.76f;

        private static readonly Color Veil = new Color(0.10f, 0.03f, 0.20f);
        private static readonly Color Core = new Color(0.36f, 0.62f, 0.82f);
        private static readonly Color Bead = new Color(0.94f, 0.80f, 1f);
        private static readonly Color Aura = new Color(0.62f, 0.30f, 0.92f);
        private static readonly Color Hot = new Color(1f, 0.82f, 0.62f);
        private static readonly Color Burn = new Color(0.94f, 0.18f, 0.28f);

        private struct Strand
        {
            public float X, Lean, Wave, Phase, Start, Reach, Thick;
        }

        private readonly Strand[] _strands = new Strand[Strands];

        public Color32[] Pixels { get; } = new Color32[Width * Height];

        public StingingStrands(System.Random random)
        {
            float Roll(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
            for (int i = 0; i < Strands; i++)
            {
                // Réparties sur la largeur, mais tombées dans le désordre.
                _strands[i] = new Strand
                {
                    X = (i + 0.5f) / Strands * Width + Roll(-6f, 6f), Lean = Roll(-34f, 34f), Wave = Roll(5f, 12f), Phase = Roll(0f, 6.28f),
                    Start = (i * 5 % Strands) / (Strands - 1f) * LastFall, Reach = Roll(0.72f, 1.1f), Thick = Roll(1.3f, 2.5f),
                };
            }
        }

        /// <summary>Où passe un filament, <paramref name="down"/> allant de 0 (haut de l'écran) à 1 (bas).</summary>
        private static float At(in Strand s, float down, float t) =>
            s.X + s.Lean * down + s.Wave * down * Mathf.Sin(down * 7f + s.Phase + Mathf.Min(t, Lash) * 9f);

        public void Paint(float t)
        {
            Array.Clear(Pixels, 0, Pixels.Length);
            if (t <= 0f || t >= Healed) return;
            float veil = Mathf.Min(Mathf.InverseLerp(0f, 0.1f, t), 1f - Mathf.InverseLerp(Lash, Gone, t));
            if (veil > 0f)
            {
                Color c = Veil;
                c.a = Mathf.Ceil(veil * 6f) / 6f * 0.62f;
                Color32 shade = c;
                for (int i = 0; i < Pixels.Length; i++) Pixels[i] = shade;
            }

            foreach (Strand s in _strands)
            {
                if (t >= Lash) Scar(s, t);
                if (t < Gone) Fall(s, t);
            }
        }

        private void Fall(in Strand s, float t)
        {
            // Il tombe de plus en plus vite ; arraché, il remonte d'un coup.
            float fall = Mathf.Clamp01((t - s.Start) / FallTime), tip = s.Reach * fall * fall;
            if (t > Lash) tip *= 1f - Mathf.InverseLerp(Lash, Gone, t);
            int length = Mathf.Min(Height, Mathf.CeilToInt(tip * Height));
            for (int d = 0; d < length; d++)
            {
                float down = d / (float)Height, x = At(s, down, t), thick = s.Thick * (1f - 0.45f * down / s.Reach);
                bool bead = (d + (int)(s.Phase * 9f)) % 7 < 2;
                int y = Height - 1 - d;
                for (int k = -7; k <= 7; k++)
                {
                    int px = Mathf.RoundToInt(x) + k;
                    if (px < 0 || px >= Width) continue;
                    float off = Mathf.Abs(px - x);
                    if (off <= thick + (bead ? 0.9f : 0f)) Pixels[y * Width + px] = bead ? Bead : off > thick - 0.8f ? Color.Lerp(Core, Aura, 0.6f) : Core;
                    else if (off < 7f) Glow(y * Width + px, Aura, Mathf.Round((1f - off / 7f) * 4f) / 4f * 0.55f);
                }
            }
        }

        /// <summary>La brûlure : deux lignes et leurs barreaux, blanches de chaleur puis rouges, qui s'effacent par paliers.</summary>
        private void Scar(in Strand s, float t)
        {
            float age = Mathf.InverseLerp(Lash, Healed, t), keep = Mathf.Ceil((1f - age) * 6f) / 6f;
            Color line = Color.Lerp(Hot, Burn, Mathf.Clamp01(age * 2.5f));
            int length = Mathf.Min(Height, Mathf.CeilToInt(s.Reach * Height));
            for (int d = 0; d < length; d++)
            {
                float x = At(s, d / (float)Height, Lash);
                // Des barreaux inégaux, des lignes qui s'interrompent : une vraie brûlure.
                float wear = Mathf.PerlinNoise(d * 0.31f, s.Phase * 10f), width = 1.6f + 2.2f * Mathf.PerlinNoise(d * 0.17f, s.Phase * 23f);
                bool rung = (d + (int)(wear * 5f)) % 4 < 2 && wear > 0.3f;
                int y = Height - 1 - d;
                for (int k = -6; k <= 6; k++)
                {
                    int px = Mathf.RoundToInt(x) + k;
                    if (px < 0 || px >= Width) continue;
                    float off = Mathf.Abs(px - x);
                    bool mark = off < width && rung || off < 1.1f && wear > 0.42f;
                    Glow(y * Width + px, mark ? line : Burn, mark ? keep : off < 6f ? keep * 0.3f * (1f - off / 6f) : 0f);
                }
            }
        }

        private void Glow(int at, Color light, float force)
        {
            if (force <= 0f) return;
            Color under = Pixels[at];
            Color c = under.a <= 0f ? light : Color.Lerp(under, light, force);
            c.a = Mathf.Max(under.a, force);
            Pixels[at] = c;
        }
    }
}
