using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>Attraper une luciole (logique pure, testée) : s'approcher par petits pas, et viser quand elle brille.</summary>
    public static class FireflyRules
    {
        /// <summary>Distance (cases) où la luciole s'inquiète d'un pêcheur qui bouge.</summary>
        public const float WaryRadius = 3f;

        /// <summary>Distance où on peut l'attraper.</summary>
        public const float CatchRadius = 1.4f;

        /// <summary>Secondes de marche tout près avant qu'elle s'envole.</summary>
        public const float ScareSeconds = 0.45f;

        /// <summary>L'inquiétude de la luciole (0 calme, 1 : elle s'envole).</summary>
        public static float Alarm(float alarm, bool moving, float distance, float dt)
        {
            if (moving && distance < WaryRadius) return Mathf.Min(1f, alarm + dt / ScareSeconds);
            return Mathf.Max(0f, alarm - dt * 1.2f);
        }

        public static bool CanCatch(float distance, float glow) => distance <= CatchRadius && glow > 0.25f;
    }
}
