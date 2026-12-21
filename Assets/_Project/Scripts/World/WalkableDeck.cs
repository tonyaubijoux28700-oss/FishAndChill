using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>Un plancher au-dessus de l'eau où l'on peut marcher (la plate-forme devant la porte d'un rorbu).</summary>
    public sealed class WalkableDeck : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField, Tooltip("Le plancher, dans le monde.")] private Rect _area;

        private void Start()
        {
            if (_map != null) _map.AddWalkableArea(_area);
        }
    }
}
