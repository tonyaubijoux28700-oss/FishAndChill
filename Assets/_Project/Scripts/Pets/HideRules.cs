using UnityEngine;

namespace FishAndChill.Pets
{
    /// <summary>Règles des cachettes des trois animaux en fuite (<see cref="PetHunt"/>). Logique pure, testée.</summary>
    public static class HideRules
    {
        /// <summary>Le joueur regarde-t-il vers ce point ? De côté compte encore, derrière lui non.</summary>
        public static bool Watching(Vector2 player, Vector2 facing, Vector2 target)
        {
            Vector2 to = target - player;
            if (to.sqrMagnitude < 0.01f) return true;
            return Vector2.Dot(facing.normalized, to.normalized) > 0.25f;
        }

        /// <summary>« Un, deux, trois, soleil » : le rocher avance vers le joueur, dans son dos, sans le toucher ni sortir de sa plage.</summary>
        public static float Creep(float rock, float player, float min, float max, float gap, float step)
        {
            float side = rock <= player ? -1f : 1f;
            float target = Mathf.Clamp(player + side * gap, min, max);
            // Déjà tout près : il ne recule pas.
            if (Mathf.Abs(player - rock) <= gap) return rock;
            return Mathf.MoveTowards(rock, target, step);
        }

        /// <summary>Va-et-vient entre 0 et 1, avec une petite pause à chaque bout.</summary>
        public static float Patrol(float time, float seconds, float pause)
        {
            float half = seconds + pause;
            float t = Mathf.Repeat(time, half * 2f);
            return t < half ? Mathf.Clamp01(t / seconds) : 1f - Mathf.Clamp01((t - half) / seconds);
        }

        /// <summary>La girouette tourne par à-coups, comme au vent : angle en radians.</summary>
        public static float Vane(float time)
        {
            float[] stops = { 0.2f, 3.3f, 2.8f, 6.1f };
            int i = Mathf.FloorToInt(time / 1.6f);
            int n = stops.Length;
            float from = stops[((i - 1) % n + n) % n], to = stops[(i % n + n) % n];
            return Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, Mathf.Repeat(time, 1.6f) / 0.6f));
        }

        /// <summary>Une chute en cloche d'un point à l'autre (<paramref name="k"/> de 0 à 1).</summary>
        public static Vector2 Arc(Vector2 from, Vector2 to, float k, float height) =>
            Vector2.Lerp(from, to, k) + Vector2.up * (Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI) * height);
    }
}
