using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>Un objet posé dans une zone (étal, chevalet…) : son pied est infranchissable.</summary>
    public sealed class SolidProp : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField, Tooltip("Pied de l'objet, relatif à sa position.")] private Rect _foot = new Rect(-0.5f, 0f, 1f, 0.4f);

        private void Start()
        {
            if (_map != null) _map.AddObstacle(new Rect((Vector2)transform.position + _foot.position, _foot.size));
        }
    }
}
