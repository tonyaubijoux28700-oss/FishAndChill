using FishAndChill.Story;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FishAndChill.World
{
    /// <summary>L'igloo de Nuka : il monte d'un rang par commande (<see cref="IglooBuild"/>) ; fini, sa lampe brille la nuit entre les blocs.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class IglooSite : MonoBehaviour
    {
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField, Tooltip("Du premier rang à l'igloo fini.")] private Sprite[] _stages = new Sprite[0];
        [SerializeField, Tooltip("L'igloo fini, éclairé de l'intérieur.")] private Sprite _lit;
        [SerializeField, Tooltip("Matériau non éclairé : il brille dans le noir.")] private Material _glow;
        [SerializeField] private Color _warm = new Color(1f, 0.58f, 0.26f);

        private SpriteRenderer _renderer;
        private SpriteRenderer _shine;
        private Light2D _light;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            var shine = new GameObject("Igloo éclairé");
            shine.transform.SetParent(transform, false);
            _shine = shine.AddComponent<SpriteRenderer>();
            _shine.sprite = _lit;
            _shine.sharedMaterial = _glow;
            _shine.sortingOrder = _renderer.sortingOrder;
            _shine.spriteSortPoint = SpriteSortPoint.Pivot;
            _shine.enabled = false;

            var lamp = new GameObject("Lueur de l'igloo");
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            _light = lamp.AddComponent<Light2D>();
            _light.lightType = Light2D.LightType.Point;
            _light.color = _warm;
            _light.pointLightInnerRadius = 0.4f;
            _light.pointLightOuterRadius = 7f;
            _light.falloffIntensity = 0.6f;
            _light.enabled = false;
        }

        private void Update()
        {
            if (_stages.Length == 0) return;
            _renderer.sprite = _stages[Mathf.Min(IglooBuild.Built, _stages.Length - 1)];
            float level = IglooBuild.Ready && _cycle != null ? _cycle.LampLight : 0f;
            bool lit = level > 0.02f;
            _light.enabled = _shine.enabled = lit;
            _renderer.enabled = level < 0.98f;
            _shine.color = new Color(1f, 1f, 1f, level);
            _light.intensity = level * (0.85f + Mathf.Sin(Time.time * 1.9f) * 0.05f + Mathf.Sin(Time.time * 4.3f) * 0.03f);
        }
    }
}
