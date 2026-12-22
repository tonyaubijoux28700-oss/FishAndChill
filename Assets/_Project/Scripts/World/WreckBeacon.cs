using FishAndChill.Story;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FishAndChill.World
{
    /// <summary>
    /// Le fanal posé sur le cargo échoué : il se construit au fil des commandes de Naar (<see cref="WreckLight"/>) ; fini, sa lanterne
    /// et sa guirlande s'allument avec la nuit et éclairent la plage. Images à la taille du cargo, posées exactement dessus.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WreckBeacon : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField, Tooltip("Panneau solaire, guirlande, lanterne éteinte.")] private Sprite[] _stages = new Sprite[0];
        [SerializeField, Tooltip("Ce qui brille, une fois fini.")] private Sprite[] _shining = new Sprite[0];
        [SerializeField, Tooltip("Matériau non éclairé : il brille dans le noir.")] private Material _glow;
        [SerializeField, Tooltip("La lanterne, depuis le pied du cargo.")] private Vector2 _lamp;
        [SerializeField] private Color _warm = new Color(1f, 0.80f, 0.46f);
        [SerializeField, Tooltip("Portée de la lumière, en cases.")] private float _radius = 10f;
        [SerializeField] private float _framesPerSecond = 2.5f;

        private SpriteRenderer _renderer;
        private SpriteRenderer _shine;
        private Light2D _light;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            var shine = new GameObject("Fanal allumé");
            shine.transform.SetParent(transform, false);
            _shine = shine.AddComponent<SpriteRenderer>();
            _shine.sharedMaterial = _glow;
            _shine.sortingOrder = _renderer.sortingOrder + 1;
            _shine.spriteSortPoint = SpriteSortPoint.Pivot;
            _shine.enabled = false;

            var lamp = new GameObject("Lueur du fanal");
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = _lamp;
            _light = lamp.AddComponent<Light2D>();
            _light.lightType = Light2D.LightType.Point;
            _light.color = _warm;
            _light.pointLightInnerRadius = 1f;
            _light.pointLightOuterRadius = _radius;
            _light.falloffIntensity = 0.5f;
            _light.enabled = false;
        }

        private void Update()
        {
            if (_stages.Length == 0) return;
            bool here = _map == null || _map.CurrentRegion == _region;
            int built = WreckLight.Built;
            _renderer.enabled = here && built > 0;
            if (built > 0) _renderer.sprite = _stages[Mathf.Min(built, _stages.Length) - 1];

            float level = here && WreckLight.Ready && _cycle != null ? _cycle.LampLight : 0f;
            bool lit = level > 0.02f && _shining.Length > 0;
            _shine.enabled = _light.enabled = lit;
            if (!lit) return;
            _shine.sprite = _shining[(int)(Time.time * _framesPerSecond) % _shining.Length];
            _shine.color = new Color(1f, 1f, 1f, level);
            _light.intensity = level * (1.25f + Mathf.Sin(Time.time * 1.7f) * 0.06f + Mathf.Sin(Time.time * 4.1f) * 0.03f);
        }
    }
}
