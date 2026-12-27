using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Sashimi, le chat de Genzo, dans la baie d'Izu : sous le séchoir à poissons tant que Genzo est dehors, endormi sur son coussin
    /// dès qu'il est rentré. Jamais aux deux endroits. Posé sur le séchoir.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class HouseCat : MonoBehaviour
    {
        [SerializeField, Tooltip("Celui qu'il suit.")] private Villager _owner;
        [SerializeField, Tooltip("Le séchoir avec le chat.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Le séchoir tout seul, mêmes images.")] private Sprite[] _alone = new Sprite[0];
        [SerializeField, Tooltip("Le chat endormi, dans la maison.")] private SpriteRenderer _indoor;
        [SerializeField] private float _frameTime = 0.32f;

        private SpriteRenderer _renderer;

        /// <summary>Il dort à la maison.</summary>
        public bool Indoors => _owner != null && _owner.IsHome;

        private void Start() => _renderer = GetComponent<SpriteRenderer>();

        private void Update()
        {
            Sprite[] frames = Indoors ? _alone : _frames;
            if (frames.Length > 0) _renderer.sprite = frames[(int)(Time.time / _frameTime) % frames.Length];
            if (_indoor != null) _indoor.enabled = Indoors;
        }
    }
}
