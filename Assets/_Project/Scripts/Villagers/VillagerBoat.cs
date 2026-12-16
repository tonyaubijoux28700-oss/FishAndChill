using UnityEngine;

namespace FishAndChill.Villagers
{
    /// <summary>
    /// La barque-panier d'un habitant : le fond et les fruits derrière lui, le bord tressé devant. Elle le suit sur l'eau, et
    /// reste à son amarre quand il est rentré.
    /// </summary>
    public sealed class VillagerBoat : MonoBehaviour
    {
        /// <summary>Le fond de la barque sous les pieds de l'habitant, en cases.</summary>
        public const float Sink = 0.34375f;

        [SerializeField] private Villager _master;

        private void LateUpdate()
        {
            if (_master != null) transform.position = _master.MapPosition + Vector2.down * Sink;
        }
    }
}
