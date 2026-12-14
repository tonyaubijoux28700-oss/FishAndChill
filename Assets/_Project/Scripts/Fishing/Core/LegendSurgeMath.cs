using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// La trajectoire d'une légende qui surgit à l'écran au début d'une phase de son combat : elle fonce, ralentit au milieu
    /// gueule ouverte, puis repart. Calcul pur, testé ; <c>t</c> va de 0 à 1.
    /// </summary>
    public static class LegendSurgeMath
    {
        /// <summary>Durée du surgissement ; la jauge attend pendant ce temps.</summary>
        public const float Seconds = 2.3f;

        /// <summary>L'instant où la gueule (ou la pince) claque.</summary>
        public const float Snap = 0.54f;

        /// <summary>Place d'un bord à l'autre : -1 hors de l'écran à gauche, 0 au milieu, 1 hors de l'écran à droite.</summary>
        public static float Across(float t)
        {
            float u = Mathf.Clamp01(t) * 2f - 1f;
            return u * (0.24f + 0.76f * u * u);
        }

        /// <summary>Hauteur : elle monte du fond, passe au plus haut au milieu et replonge (0 à 1).</summary>
        public static float Rise(float t) => Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);

        /// <summary>Gueule : elle s'ouvre en grand en arrivant au milieu, claque, puis se rouvre un peu.</summary>
        public static float Gape(float t) => t < 0.22f ? 0.2f : t < 0.52f ? 1f : t < 0.6f ? 0f : 0.45f;

        /// <summary>Éclairs : deux coups de lumière au moment où elle est en face de nous (0 à 1).</summary>
        public static float Flash(float t) => Mathf.Max(Mathf.Clamp01(1f - Mathf.Abs(t - 0.36f) / 0.05f), 0.7f * Mathf.Clamp01(1f - Mathf.Abs(t - 0.5f) / 0.04f));

        /// <summary>Voile sombre et textes : apparaissent vite, s'effacent à la fin (0 à 1).</summary>
        public static float Veil(float t) => Mathf.Clamp01(Mathf.Min(t / 0.1f, (1f - t) / 0.16f));
    }
}
