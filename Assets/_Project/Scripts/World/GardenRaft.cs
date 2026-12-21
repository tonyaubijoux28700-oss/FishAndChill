using FishAndChill.Story;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le potager flottant d'Iara : il pousse d'une étape par commande (<see cref="FloatingGarden"/>), ses plantes bougent au vent et
    /// le radeau flotte ; fini, deux colibris viennent butiner autour du papayer pendant la journée.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class GardenRaft : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField, Tooltip("Les images de chaque étape, à la suite : étape 0 image 0, étape 0 image 1, ...")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Images par étape.")] private int _framesPerStage = 4;
        [SerializeField] private Sprite[] _hummingbird = new Sprite[0];
        [SerializeField] private float _framesPerSecond = 4f;

        private SpriteRenderer _renderer;
        private readonly SpriteRenderer[] _birds = new SpriteRenderer[2];
        private Vector3 _rest;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _rest = transform.position;
            for (int i = 0; i < _birds.Length; i++)
            {
                var go = new GameObject("Colibri");
                go.transform.SetParent(transform, false);
                _birds[i] = go.AddComponent<SpriteRenderer>();
                _birds[i].sortingOrder = 30;
                _birds[i].flipX = i == 1;
                _birds[i].enabled = false;
            }
        }

        private void Update()
        {
            if (_frames.Length == 0 || (_map != null && _map.CurrentRegion != _region)) return;
            int frame = (int)(Time.time * _framesPerSecond) % Mathf.Max(1, _framesPerStage);
            int stage = Mathf.Min(FloatingGarden.Grown, _frames.Length / Mathf.Max(1, _framesPerStage) - 1);
            _renderer.sprite = _frames[Mathf.Clamp(stage * _framesPerStage + frame, 0, _frames.Length - 1)];
            // Le radeau se soulève d'un pixel au passage des vaguelettes.
            transform.position = _rest + Vector3.up * (Mathf.Sin(Time.time * 1.6f) > 0.3f ? 1f / 32f : 0f);

            bool day = _cycle == null || _cycle.LampLight < 0.3f;
            bool shown = FloatingGarden.Ready && day && _hummingbird.Length > 0;
            for (int i = 0; i < _birds.Length; i++)
            {
                _birds[i].enabled = shown;
                if (!shown) continue;
                _birds[i].sprite = _hummingbird[((int)(Time.time * 12f) + i) % _hummingbird.Length];
                // Ils butinent autour du papayer et de la treille, en petites boucles.
                float t = Time.time * 0.9f + i * 2.4f;
                Vector2 at = i == 0
                    ? new Vector2(1.2f + Mathf.Cos(t) * 0.3f, 1.9f + Mathf.Sin(t * 2f) * 0.14f)
                    : new Vector2(-1f + Mathf.Sin(t) * 0.25f, 2.6f + Mathf.Cos(t * 1.3f) * 0.12f);
                _birds[i].transform.position = new Vector3(Mathf.Round((_rest.x + at.x) * 32f) / 32f, Mathf.Round((_rest.y + at.y) * 32f) / 32f, 0f);
            }
        }
    }
}
