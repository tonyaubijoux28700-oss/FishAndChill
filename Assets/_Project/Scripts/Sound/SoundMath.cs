using UnityEngine;

namespace FishAndChill.Sound
{
    /// <summary>Calculs du son (logique pure, testée) : mer selon la distance, nuit des grillons, variantes, fondus.</summary>
    public static class SoundMath
    {
        public const float FarSea = 14f;
        private const float FarGain = 0.12f;

        /// <summary>Force de la mer selon la distance à l'eau, en cases : pleine au bord, lointaine dans les terres, jamais nulle.</summary>
        public static float SeaGain(float distance)
        {
            float t = Mathf.InverseLerp(1.5f, FarSea, distance);
            return Mathf.Lerp(FarGain, 1f, (1f - t) * (1f - t));
        }

        /// <summary>Chant des grillons selon l'heure : monte de 19 h 30 à 21 h, s'éteint de 5 h à 6 h 30.</summary>
        public static float Night(float hour)
        {
            hour = Mathf.Repeat(hour, 24f);
            return hour >= 12f ? Mathf.InverseLerp(19.5f, 21f, hour) : 1f - Mathf.InverseLerp(5f, 6.5f, hour);
        }

        /// <summary>Variante suivante, différente de la précédente dès qu'il y en a deux. <paramref name="roll"/> va de 0 à 1.</summary>
        public static int NextVariant(int previous, int count, float roll)
        {
            if (count <= 1) return 0;
            if (previous < 0 || previous >= count) return Mathf.Min(count - 1, (int)(Mathf.Clamp01(roll) * count));
            int step = 1 + Mathf.Min(count - 2, (int)(Mathf.Clamp01(roll) * (count - 1)));
            return (previous + step) % count;
        }

        /// <summary>Fait glisser un volume vers sa cible (0 à 1 en <paramref name="seconds"/> secondes).</summary>
        public static float Fade(float volume, float target, float deltaTime, float seconds)
            => Mathf.MoveTowards(volume, target, deltaTime / Mathf.Max(0.01f, seconds));
    }
}
