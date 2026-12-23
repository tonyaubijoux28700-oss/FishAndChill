using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FishAndChill.World
{
    /// <summary>
    /// Une pièce éclairée par une seule bougie (la cabane de Naar) : la lumière du jeu y tombe presque à zéro
    /// (<see cref="InteriorBuilding.RoomLight"/>), une vraie lumière qui vacille éclaire les murs et les gens, les ombres bougent avec
    /// elle, et <see cref="CandleHaunting"/> décide de ce qu'on croit avoir vu. Calques à la taille de la pièce, posés à son coin.
    /// </summary>
    public sealed class CandleRoom : MonoBehaviour
    {
        [SerializeField] private InteriorBuilding _house;
        [SerializeField] private Transform _player;
        [SerializeField, Tooltip("La flamme haute, animée toute seule.")] private SpriteRenderer _flame;
        [SerializeField, Tooltip("La flamme presque éteinte.")] private Sprite[] _dying = new Sprite[0];
        [SerializeField, Tooltip("Les ombres que jette la bougie.")] private Sprite[] _shadows = new Sprite[0];
        [SerializeField, Tooltip("Yeux de la fenêtre : fente, mi-clos, ouverts ; pour chacun à gauche, en face, à droite.")] private Sprite[] _eyes = new Sprite[0];
        [SerializeField] private Sprite _veilEyes;
        [SerializeField] private Sprite _dollTurned;
        [SerializeField, Tooltip("Matériau non éclairé : visible dans le noir.")] private Material _glow;
        [SerializeField, Tooltip("Matériau éclairé, celui du décor.")] private Material _lit;
        [SerializeField, Tooltip("La flamme, depuis le coin bas-gauche de la pièce.")] private Vector2 _candle;
        [SerializeField, Tooltip("Milieu de la fenêtre, en cases depuis la gauche.")] private float _windowX = 6f;
        [SerializeField, Tooltip("Ce qu'on devine loin de la bougie.")] private Color _dark = new Color(0.022f, 0.024f, 0.045f);
        [SerializeField] private Color _warm = new Color(1f, 0.60f, 0.27f);
        [SerializeField, Tooltip("Portée de la bougie, en cases.")] private float _radius = 6.5f;
        [SerializeField] private float _strength = 1.5f;

        private const float DyingRadius = 1.8f;
        private const int Looks = 3;

        private Light2D _light;
        private SpriteRenderer _ember;
        private SpriteRenderer _shadow;
        private SpriteRenderer _window;
        private SpriteRenderer _veil;
        private SpriteRenderer _doll;
        private bool _inside;

        /// <summary>Ce qui se passe dans la pièce (public pour les essais).</summary>
        public CandleHaunting Haunting { get; } = new CandleHaunting(new System.Random());

        private void Start()
        {
            var lamp = new GameObject("Lueur de la bougie");
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = _candle;
            _light = lamp.AddComponent<Light2D>();
            _light.lightType = Light2D.LightType.Point;
            _light.color = _warm;
            _light.pointLightInnerRadius = 0.2f;
            _light.falloffIntensity = 0.6f;
            _doll = Layer("Poupée tournée", _lit, -4, _dollTurned);
            _shadow = Layer("Ombres", _lit, -3, null);
            _ember = Layer("Flamme mourante", _glow, -2, null);
            _window = Layer("Yeux de la fenêtre", _glow, -2, null);
            _veil = Layer("Yeux du voile", _glow, -2, _veilEyes);
            _light.enabled = false;
            if (_house != null) _house.RoomLight = _dark;
        }

        private SpriteRenderer Layer(string title, Material material, int order, Sprite sprite)
        {
            var go = new GameObject(title);
            go.transform.SetParent(transform, false);
            var layer = go.AddComponent<SpriteRenderer>();
            layer.sharedMaterial = material;
            layer.sortingOrder = order;
            layer.sprite = sprite;
            layer.enabled = false;
            return layer;
        }

        private void Update()
        {
            bool inside = _house != null && _house.IsPlayerInside;
            if (inside != _inside)
            {
                _inside = inside;
                Haunting.Reset();
                _light.enabled = _shadow.enabled = inside;
                if (!inside) _ember.enabled = _window.enabled = _veil.enabled = _doll.enabled = false;
            }

            if (!inside) return;
            Haunting.Tick(Time.deltaTime);

            float t = Time.time, life = Haunting.Life;
            float flicker = 1f + Mathf.Sin(t * 8.1f) * 0.05f + Mathf.Sin(t * 15.3f + 1f) * 0.05f;
            _light.intensity = _strength * flicker * (0.35f + 0.65f * life);
            _light.pointLightOuterRadius = Mathf.Lerp(DyingRadius, _radius, life) * flicker;
            _light.transform.localPosition = _candle + new Vector2(Mathf.Sin(t * 7.2f) * 0.1f, 0f);

            if (_shadows.Length > 0) _shadow.sprite = _shadows[(int)(t * 4.5f) % _shadows.Length];
            _shadow.color = new Color(1f, 1f, 1f, 0.4f + 0.6f * life);

            bool weak = life < 0.5f && _dying.Length > 0;
            if (_flame != null) _flame.enabled = !weak;
            _ember.enabled = weak;
            if (weak) _ember.sprite = _dying[(int)(t * 7f) % _dying.Length];

            int lids = Haunting.Eyes;
            _window.enabled = lids >= 0 && _eyes.Length == 3 * Looks;
            if (_window.enabled) _window.sprite = _eyes[lids * Looks + LookAt()];
            _veil.enabled = Haunting.VeilStares;
            _doll.enabled = Haunting.DollTurned;
        }

        /// <summary>Les yeux suivent le pêcheur : 0 à gauche, 1 en face, 2 à droite.</summary>
        private int LookAt()
        {
            if (_player == null) return 1;
            float dx = _player.position.x - transform.position.x - _windowX;
            return dx < -1.2f ? 0 : dx > 1.2f ? 2 : 1;
        }
    }
}
