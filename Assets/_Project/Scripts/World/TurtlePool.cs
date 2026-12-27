using FishAndChill.Story;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le bassin de soins sur la plage de la Grande Barrière : il montre où en est la tortue Crêpe (<see cref="TurtleCare"/>) ; une fois
    /// relâchée, il est vide et elle va et vient dans la mer, devant la plage.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class TurtlePool : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField, Tooltip("Les images de chaque étape, à la suite : étape 0 image 0, étape 0 image 1, ...")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Images par étape.")] private int _framesPerStage = 8;
        [SerializeField, Tooltip("Vue de dessus, tête vers la droite.")] private Sprite[] _swim = new Sprite[0];
        [SerializeField, Tooltip("Les deux bouts de sa promenade en mer (monde).")] private Vector2 _from;
        [SerializeField] private Vector2 _to;
        [SerializeField, Tooltip("Durée d'un aller (secondes).")] private float _crossing = 17f;
        [SerializeField] private float _framesPerSecond = 4f;

        private SpriteRenderer _renderer;
        private SpriteRenderer _free;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _free = new GameObject("Tortue en liberté").AddComponent<SpriteRenderer>();
            _free.transform.SetParent(transform, false);
            _free.sharedMaterial = _renderer.sharedMaterial;
            _free.sortingOrder = -16;   // sous l'eau, sous les pontons
            _free.enabled = false;
        }

        private void Update()
        {
            if (_frames.Length == 0 || (_map != null && _map.CurrentRegion != _region)) return;
            float t = Time.time;
            int stage = Mathf.Min(TurtleCare.Healed, _frames.Length / _framesPerStage - 1);
            _renderer.sprite = _frames[stage * _framesPerStage + (int)(t * _framesPerSecond) % _framesPerStage];

            _free.enabled = TurtleCare.Free && _swim.Length > 0;
            if (!_free.enabled) return;
            // Un long ovale : elle tourne au bout au lieu de faire demi-tour sur place.
            float a = t * Mathf.PI / _crossing;
            Vector2 middle = (_from + _to) * 0.5f, half = (_to - _from) * 0.5f;
            const float width = 0.7f;
            _free.sprite = _swim[(int)(t * 2.5f) % _swim.Length];
            _free.transform.position = middle + new Vector2(Mathf.Cos(a) * half.x, Mathf.Sin(a) * width);
            _free.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(Mathf.Cos(a) * width, -Mathf.Sin(a) * half.x) * Mathf.Rad2Deg);
        }
    }
}
