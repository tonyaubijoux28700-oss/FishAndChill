using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FishAndChill.World
{
    /// <summary>
    /// La lanterne à lucioles dans la main du pêcheur : dès la tombée du jour, un halo chaud le suit. Allumée comme les
    /// lampadaires (<see cref="DayNightCycle.LampLight"/>), éteinte de jour et à l'abri.
    /// </summary>
    public sealed class LanternHalo : MonoBehaviour
    {
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private FishingController _fishing;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField, Tooltip("Petite lanterne, pivot aux pieds du pêcheur (tri avec les décors).")] private Sprite _sprite;
        [SerializeField, Tooltip("Matériau non éclairé : elle brille dans le noir.")] private Material _glowMaterial;
        [SerializeField] private Color _color = new Color(1f, 0.95f, 0.62f);
        [SerializeField, Min(0f), Tooltip("Rayon du halo, en cases.")] private float _radius = 4.5f;
        [SerializeField, Min(0f)] private float _intensity = 0.9f;

        private SpriteRenderer _renderer;
        private Light2D _light;
        private SpriteRenderer _body;

        private void Start()
        {
            var held = new GameObject("Lanterne à lucioles");
            held.transform.SetParent(_player.transform, false);
            _renderer = held.AddComponent<SpriteRenderer>();
            _renderer.sprite = _sprite;
            _renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            if (_glowMaterial != null) _renderer.sharedMaterial = _glowMaterial;

            var halo = new GameObject("Halo de la lanterne");
            halo.transform.SetParent(_player.transform, false);
            halo.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            _light = halo.AddComponent<Light2D>();
            _light.lightType = Light2D.LightType.Point;
            _light.color = _color;
            _light.pointLightInnerRadius = 0.6f;
            _light.pointLightOuterRadius = _radius;
            _light.falloffIntensity = 0.55f;
            _body = _player.GetComponent<SpriteRenderer>();
            Refresh();
        }

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            float level = _progress != null && _progress.Lantern.Lit && _cycle != null && !InteriorBuilding.Sheltered ? _cycle.LampLight : 0f;
            bool on = level > 0.01f && (_body == null || _body.enabled);
            _light.enabled = on;
            // Les deux mains sont prises pendant la pêche : on ne voit que le halo.
            bool handsFree = _fishing == null || _fishing.State == FishingState.Idle || _fishing.State == FishingState.Result;
            _renderer.enabled = on && handsFree;
            if (!on) return;

            _light.intensity = _intensity * level * (1f + Mathf.Sin(Time.time * 2.1f) * 0.05f + Mathf.Sin(Time.time * 5.3f) * 0.02f);
            // Dans la main ; de dos, elle passe de l'autre côté et derrière lui.
            Vector2 facing = _player.Facing;
            bool side = Mathf.Abs(facing.x) >= 0.5f;
            bool away = !side && facing.y > 0f;
            float x = side ? Mathf.Sign(facing.x) * 0.24f : away ? -0.36f : 0.36f;
            _renderer.transform.localPosition = new Vector3(x, away ? 0.01f : -0.01f, 0f);
            _renderer.color = new Color(1f, 1f, 1f, Mathf.Clamp01(level * 2f));
            if (_body != null)
            {
                _renderer.sortingLayerID = _body.sortingLayerID;
                _renderer.sortingOrder = _body.sortingOrder;
            }
        }
    }
}
