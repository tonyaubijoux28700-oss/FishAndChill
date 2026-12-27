using FishAndChill.Story;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le bassin aux carpes de la baie d'Izu : il montre où en est sa remise en état (<see cref="KoiBasin"/>), et les carpes déjà
    /// revenues y tournent lentement, sous les nénuphars. Dans un groupe de tri : eau, carpes, puis nénuphars.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class KoiPond : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField, Tooltip("Les images de chaque étape, à la suite.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Ce qui flotte, mêmes images.")] private Sprite[] _lilies = new Sprite[0];
        [SerializeField, Tooltip("Images par étape.")] private int _framesPerStage = 8;
        [SerializeField, Tooltip("Vues de dessus, tête à droite : carpe 0 images 0 à 3, carpe 1, ...")] private Sprite[] _koi = new Sprite[0];
        [SerializeField, Tooltip("Milieu des deux ronds d'eau, depuis le pied du bassin.")] private Vector2 _left;
        [SerializeField] private Vector2 _right;
        [SerializeField] private float _framesPerSecond = 4f;
        [SerializeField, Tooltip("Durée d'un tour de carpe (secondes).")] private float _lap = 11f;

        private const int Beats = 4;
        private SpriteRenderer _renderer;
        private SpriteRenderer _top;
        private SpriteRenderer[] _fish;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _fish = new SpriteRenderer[_koi.Length / Beats];
            for (int i = 0; i < _fish.Length; i++) _fish[i] = Layer($"Carpe {i + 1}", 1 + i);
            _top = Layer("Nénuphars", 1 + _fish.Length);
        }

        private SpriteRenderer Layer(string label, int order)
        {
            var layer = new GameObject(label).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(transform, false);
            layer.sharedMaterial = _renderer.sharedMaterial;
            layer.sortingLayerID = _renderer.sortingLayerID;
            layer.sortingOrder = _renderer.sortingOrder + order;
            layer.enabled = false;
            return layer;
        }

        private void Update()
        {
            if (_frames.Length == 0 || (_map != null && _map.CurrentRegion != _region)) return;
            float t = Time.time;
            int stage = Mathf.Min(KoiBasin.Koi, _frames.Length / _framesPerStage - 1);
            int image = stage * _framesPerStage + (int)(t * _framesPerSecond) % _framesPerStage;
            _renderer.sprite = _frames[image];
            _top.enabled = stage >= 2 && image < _lilies.Length;
            if (_top.enabled) _top.sprite = _lilies[image];

            for (int i = 0; i < _fish.Length; i++)
            {
                _fish[i].enabled = i < stage;
                if (i >= stage) continue;
                // Chacune son ovale, une sur deux dans l'autre sens et dans l'autre rond.
                float way = i % 2 == 0 ? 1f : -1f, a = way * t * Mathf.PI * 2f / (_lap + i * 1.7f) + i * 1.7f;
                Vector2 radius = new Vector2(0.80f + i * 0.09f, 0.28f + i * 0.06f), middle = i % 2 == 0 ? _left : _right;
                _fish[i].transform.localPosition = middle + new Vector2(Mathf.Cos(a) * radius.x, Mathf.Sin(a) * radius.y);
                _fish[i].transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way * Mathf.Cos(a) * radius.y, -way * Mathf.Sin(a) * radius.x) * Mathf.Rad2Deg);
                _fish[i].sprite = _koi[i * Beats + (int)(t * 3.5f + i) % Beats];
            }
        }
    }
}
