using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le bernard-l'ermite à la noix de coco, devant le bar de plage des Maldives : il va et vient sans se presser, s'arrête, et rentre
    /// tout entier sous sa noix quand le pêcheur approche.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CoconutHermit : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private Transform _player;
        [SerializeField, Tooltip("Il marche de sa place jusqu'à ce point, puis revient.")] private Vector2 _far = new Vector2(3f, 0f);
        [SerializeField, Tooltip("Sa marche, tête vers la droite.")] private Sprite[] _walk = new Sprite[0];
        [SerializeField, Tooltip("La noix seule.")] private Sprite _hidden;
        [SerializeField] private float _speed = 0.35f;
        [SerializeField] private float _shy = 1.6f;

        private SpriteRenderer _renderer;
        private Vector2 _near;
        private bool _returning;
        private float _pause;
        private float _hide;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _near = transform.position;
        }

        private void Update()
        {
            if (_walk.Length == 0 || (_map != null && _map.CurrentRegion != _region)) return;
            if (_player != null && Vector2.Distance(_player.position, transform.position) < _shy) _hide = 2.5f;   // il attend un peu avant de ressortir
            if (_hide > 0f)
            {
                _hide -= Time.deltaTime;
                _renderer.sprite = _hidden;
                return;
            }

            if (_pause > 0f)
            {
                _pause -= Time.deltaTime;
                _renderer.sprite = _walk[0];
                return;
            }

            Vector2 goal = _returning ? _near : _near + _far;
            _renderer.flipX = goal.x < transform.position.x;
            _renderer.sprite = _walk[(int)(Time.time * 7f) % _walk.Length];
            transform.position = Vector2.MoveTowards(transform.position, goal, _speed * Time.deltaTime);
            if (Vector2.Distance(transform.position, goal) > 0.02f) return;
            _returning = !_returning;
            _pause = Random.Range(1.5f, 5f);
        }
    }
}
