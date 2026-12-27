using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le balai de Hana et son tas de pétales, dans la baie d'Izu : on ne les voit que quand elle est à sa place, et elle s'arrête de
    /// balayer pour parler.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PetalBroom : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private Villager _sweeper;
        [SerializeField, Tooltip("Sa place (monde).")] private Vector2 _spot;
        [SerializeField] private Sprite[] _frames = new Sprite[0];
        [SerializeField] private float _framesPerSecond = 6f;

        private SpriteRenderer _renderer;
        private float _time;

        /// <summary>Elle balaie, là, maintenant.</summary>
        public bool Sweeping { get; private set; }

        private void Start() => _renderer = GetComponent<SpriteRenderer>();

        private void Update()
        {
            if (_frames.Length == 0 || _sweeper == null || (_map != null && _map.CurrentRegion != _region)) return;
            bool there = !_sweeper.IsHome && ((Vector2)_sweeper.transform.position - _spot).sqrMagnitude < 0.04f;
            _renderer.enabled = there;
            Sweeping = there && !_sweeper.IsTalking;
            if (Sweeping) _time += Time.deltaTime;
            _renderer.sprite = _frames[(int)(_time * _framesPerSecond) % _frames.Length];
        }
    }
}
