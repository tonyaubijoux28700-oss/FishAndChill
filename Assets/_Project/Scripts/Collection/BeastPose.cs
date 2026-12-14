using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>La pose d'une bête à un instant.</summary>
    public struct BeastPose
    {
        /// <summary>Avancée de la nage (radians).</summary>
        public float Swim;
        /// <summary>Force des battements (1 = nage tranquille).</summary>
        public float Effort;
        /// <summary>Gueule : 0 fermée, 1 grande ouverte.</summary>
        public float Jaw;
        /// <summary>Paupières : 0 ouvertes, 1 fermées.</summary>
        public float Blink;
        /// <summary>Où elle regarde (-1 à 1).</summary>
        public Vector2 Gaze;
    }
}
