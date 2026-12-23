using FishAndChill.Story;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le jardin de corail au fond du lagon des Maldives : il pousse d'une étape par commande (<see cref="CoralNursery"/>) et bouge avec
    /// la houle, ses bouées flottent à la surface ; fini, une tortue en fait le tour et une raie manta le traverse de temps en temps,
    /// sous les bouées.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CoralGarden : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField, Tooltip("Les images de chaque étape, à la suite : étape 0 image 0, étape 0 image 1, ...")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Images par étape.")] private int _framesPerStage = 4;
        [SerializeField] private Sprite[] _buoys = new Sprite[0];
        [SerializeField, Tooltip("Vue de dessus, tête vers la droite.")] private Sprite[] _manta = new Sprite[0];
        [SerializeField, Tooltip("Vue de dessus, tête vers la droite.")] private Sprite[] _turtle = new Sprite[0];
        [SerializeField, Tooltip("Demi-longueur du passage de la raie, en cases (elle reste dans l'eau).")] private float _crossing = 4.6f;
        [SerializeField, Tooltip("Durée d'un aller, puis attente avant le retour (secondes).")] private Vector2 _mantaTimes = new Vector2(16f, 9f);
        [SerializeField] private float _framesPerSecond = 3f;

        private SpriteRenderer _renderer;
        private SpriteRenderer _surface;
        private SpriteRenderer _ray;
        private SpriteRenderer _visitor;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _visitor = Layer("Tortue du jardin", 1);
            _ray = Layer("Raie manta", 2);
            _surface = Layer("Bouées", 3);
        }

        private SpriteRenderer Layer(string title, int above)
        {
            var go = new GameObject(title);
            go.transform.SetParent(transform, false);
            var layer = go.AddComponent<SpriteRenderer>();
            layer.sharedMaterial = _renderer.sharedMaterial;
            layer.sortingOrder = _renderer.sortingOrder + above;
            return layer;
        }

        private void Update()
        {
            if (_frames.Length == 0 || (_map != null && _map.CurrentRegion != _region)) return;
            float t = Time.time;
            int frame = (int)(t * _framesPerSecond);
            int stage = Mathf.Min(CoralNursery.Grown, _frames.Length / _framesPerStage - 1);
            _renderer.sprite = _frames[stage * _framesPerStage + frame % _framesPerStage];
            if (_buoys.Length > 0) _surface.sprite = _buoys[frame % _buoys.Length];

            bool ready = CoralNursery.Ready;
            _visitor.enabled = ready && _turtle.Length > 0;
            if (_visitor.enabled)
            {
                float a = t * 0.22f;
                Swim(_visitor, _turtle, new Vector2(Mathf.Cos(a) * 3.4f, Mathf.Sin(a) * 1.7f), new Vector2(-Mathf.Sin(a) * 3.4f, Mathf.Cos(a) * 1.7f), 1.6f);
            }

            float lap = _mantaTimes.x + _mantaTimes.y, at = Mathf.Repeat(t, lap * 2f);
            bool back = at >= lap;
            float along = Mathf.Repeat(at, lap) / _mantaTimes.x;
            _ray.enabled = ready && _manta.Length > 0 && along < 1f;
            if (!_ray.enabled) return;
            float x = Mathf.Lerp(-_crossing, _crossing, back ? 1f - along : along), wave = along * Mathf.PI * 2f;
            Swim(_ray, _manta, new Vector2(x, Mathf.Sin(wave) * 0.7f), new Vector2(back ? -2f * _crossing : 2f * _crossing, Mathf.Cos(wave) * 0.7f * Mathf.PI * 2f), 2.4f);
            _ray.color = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Min(along, 1f - along) * 6f));   // elle sort du bleu et y retourne
        }

        /// <summary>Pose l'animal, tourné dans le sens de sa nage.</summary>
        private static void Swim(SpriteRenderer body, Sprite[] frames, Vector2 at, Vector2 heading, float framesPerSecond)
        {
            body.sprite = frames[(int)(Time.time * framesPerSecond) % frames.Length];
            body.transform.localPosition = at;
            body.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(heading.y, heading.x) * Mathf.Rad2Deg);
        }
    }
}
