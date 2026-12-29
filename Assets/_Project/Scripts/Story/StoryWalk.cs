using System.Collections;
using FishAndChill.Player;
using UnityEngine;

namespace FishAndChill.Story
{
    /// <summary>Le pêcheur marche tout seul pendant une scène écrite.</summary>
    public static class StoryWalk
    {
        /// <summary>Va vers ce point (en ligne droite, les obstacles l'arrêtent), en y passant <paramref name="seconds"/> au plus.</summary>
        public static IEnumerator Player(PlayerMovement player, Vector2 target, float seconds)
        {
            for (float t = 0f; t < seconds && Vector2.Distance(player.transform.position, target) > 0.12f; t += Time.deltaTime)
            {
                player.Move((target - (Vector2)player.transform.position).normalized, Time.deltaTime);
                yield return null;
            }
        }
    }
}
