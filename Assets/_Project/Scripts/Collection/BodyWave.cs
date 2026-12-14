using System;

namespace FishAndChill.Collection
{
    /// <summary>L'ondulation du corps entier : le corps reste calme autour de <see cref="Center"/>, la queue et la tête bougent.</summary>
    [Serializable]
    public struct BodyWave
    {
        public float Center;
        public float Tail;
        public float Head;
        /// <summary>Radians de décalage sur toute la longueur.</summary>
        public float Lag;
        /// <summary>Recul de la queue vers le corps quand elle bat vers nous (pixels).</summary>
        public float Squeeze;
    }
}
