using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le crocodile de la crique, dans le dos de Barnaby qui jure qu'il n'y en a plus : il flotte, dérive, cligne des yeux, et
    /// s'enfonce quand le pêcheur approche. On ne voit alors plus que ses yeux.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CreekCrocodile : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private Transform _player;
        [SerializeField, Tooltip("Il flotte, tête vers le haut.")] private Sprite[] _float = new Sprite[0];
        [SerializeField] private Sprite _blink;
        [SerializeField, Tooltip("Sous l'eau : juste les yeux.")] private Sprite _under;
        [SerializeField] private float _wary = 4.9f;
        [SerializeField, Tooltip("Dérive le long de la crique, en cases.")] private float _drift = 0.35f;

        private SpriteRenderer _renderer;
        private Vector2 _place;
        private float _dive;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _place = transform.position;
        }

        private void Update()
        {
            if (_float.Length == 0 || (_map != null && _map.CurrentRegion != _region)) return;
            float t = Time.time;
            if (_player != null && Vector2.Distance(_player.position, _place) < _wary) _dive = 3f;   // il remonte un peu après
            _dive -= Time.deltaTime;
            bool blink = Mathf.Repeat(t, 5.3f) < 0.18f;
            _renderer.sprite = _dive > 0f ? _under : blink ? _blink : _float[(int)(t * 2.2f) % _float.Length];
            transform.position = _place + Vector2.up * (Mathf.Sin(t * 0.25f) * _drift);
        }
    }
}
