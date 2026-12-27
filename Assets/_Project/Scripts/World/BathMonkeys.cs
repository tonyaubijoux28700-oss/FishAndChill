using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>Les macaques qui squattent l'onsen de la baie d'Izu : ils mijotent dans l'eau chaude, et tournent tous le dos dès que Fumiko, la patronne, parle.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class BathMonkeys : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField, Tooltip("Celle qu'ils n'écoutent pas.")] private Villager _owner;
        [SerializeField, Tooltip("Ils mijotent, puis deux images de dos.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField] private float _framesPerSecond = 3.5f;

        private SpriteRenderer _renderer;

        /// <summary>Ils boudent : tous de dos.</summary>
        public bool Sulking { get; private set; }

        private void Start() => _renderer = GetComponent<SpriteRenderer>();

        private void Update()
        {
            if (_frames.Length < 3 || (_map != null && _map.CurrentRegion != _region)) return;
            Sulking = _owner != null && _owner.IsTalking;
            int beat = (int)(Time.time * _framesPerSecond), calm = _frames.Length - 2;
            _renderer.sprite = _frames[Sulking ? calm + beat / 2 % 2 : beat % calm];
        }
    }
}
