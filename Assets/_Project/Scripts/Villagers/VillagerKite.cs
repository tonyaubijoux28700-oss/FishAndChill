using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Villagers
{
    /// <summary>Le cerf-volant d'un enfant : il danse au-dessus de lui au bout de sa ficelle ; rangé la nuit et sous la pluie.</summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(LineRenderer))]
    public sealed class VillagerKite : MonoBehaviour
    {
        private const int Points = 14;

        [SerializeField] private Villager _child;
        [SerializeField] private WeatherSystem _weather;
        [SerializeField, Tooltip("Sa queue ondule.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Où il vole par rapport à l'enfant, en cases.")] private Vector2 _height = new Vector2(2.6f, 5.6f);

        private SpriteRenderer _renderer;
        private LineRenderer _string;
        private Vector2 _at;
        private bool _flying;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _string = GetComponent<LineRenderer>();
            _string.positionCount = Points;
            if (_child == null || _frames.Length == 0) enabled = false;
        }

        private void LateUpdate()
        {
            bool fly = !_child.IsHome && (_weather == null || _weather.Rain < 0.3f);
            _renderer.enabled = _string.enabled = fly;
            if (!fly)
            {
                _flying = false;
                return;
            }

            float t = Time.time;
            Vector2 feet = _child.transform.position;
            Vector2 goal = feet + _height + new Vector2(Mathf.Sin(t * 0.7f) * 0.9f + Mathf.Sin(t * 1.9f) * 0.2f, Mathf.Sin(t * 1.1f) * 0.45f);
            _at = _flying ? Vector2.Lerp(_at, goal, 1f - Mathf.Exp(-2.5f * Time.deltaTime)) : goal;   // il traîne un peu derrière l'enfant
            _flying = true;
            transform.position = new Vector3(Mathf.Round(_at.x * 32f) / 32f, Mathf.Round(_at.y * 32f) / 32f, 0f);
            _renderer.sprite = _frames[(int)(t / 0.18f) % _frames.Length];

            Vector2 hand = feet + new Vector2(0.4f, 0.55f);
            Vector2 tied = (Vector2)transform.position + new Vector2(0f, 0.1f);
            for (int i = 0; i < Points; i++)
            {
                float k = i / (Points - 1f);
                _string.SetPosition(i, Vector2.Lerp(hand, tied, k) + Vector2.down * (Mathf.Sin(k * Mathf.PI) * 0.5f));
            }
        }
    }
}
