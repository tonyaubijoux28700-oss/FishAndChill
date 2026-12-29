using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Caméra qui suit le joueur en douceur, sans jamais montrer ce qu'il y a au-delà de la carte.
    /// À placer sur la caméra (orthographique).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        [SerializeField, Tooltip("Optionnel : la caméra reste dans les limites de cette carte.")]
        private WorldMap _map;

        [SerializeField, Min(0f), Tooltip("Temps de rattrapage en secondes (0 = collée au joueur).")]
        private float _smoothTime = 0.15f;

        private Camera _camera;
        private Vector3 _velocity;
        private Rect? _boundsOverride;

        private float _usualSize;
        private bool _open;

        /// <summary>
        /// Limites temporaires (ex. l'intérieur d'un bâtiment) ; null pour revenir à la carte. <paramref name="size"/> : demi-hauteur
        /// vue dans cette salle, pour une salle plus grande que les autres (0 : la taille habituelle). <paramref name="open"/> : lieu en
        /// plein air (le haut du phare), dont le décor continue au-delà des limites : pas de cache autour.
        /// </summary>
        public void SetBoundsOverride(Rect? bounds, float size = 0f, bool open = false)
        {
            _open = open;
            _boundsOverride = bounds;
            _focus = null;
            if (_beforeFocus > 0f && _camera != null) _camera.orthographicSize = _beforeFocus;
            _beforeFocus = 0f;
            if (_camera == null) return;
            if (size > 0f)
            {
                if (_usualSize <= 0f) _usualSize = _camera.orthographicSize;
                _camera.orthographicSize = size;
            }
            else if (_usualSize > 0f)
            {
                _camera.orthographicSize = _usualSize;
                _usualSize = 0f;
            }
        }

        private Vector2? _focus;
        private bool _focusFree;
        private float _focusSize, _beforeFocus, _sizeVelocity;

        /// <summary>Regarde un point de près (l'estrade du dressing), en douceur ; null pour revenir à la cible.</summary>
        /// <param name="free">Peut sortir des limites de la pièce (pour la laisser sous une fenêtre de dialogue).</param>
        public void Focus(Vector2? point, float size = 0f, bool free = false)
        {
            _focus = point;
            _focusFree = free;
            if (!point.HasValue) return;
            if (_beforeFocus <= 0f) _beforeFocus = _camera.orthographicSize;
            _focusSize = size;
        }

        private void UpdateFocus()
        {
            if (_beforeFocus <= 0f) return;
            float target = _focus.HasValue ? _focusSize : _beforeFocus;
            float size = Mathf.SmoothDamp(_camera.orthographicSize, target, ref _sizeVelocity, 0.18f);
            bool arrived = Mathf.Abs(size - target) < 0.005f;
            _camera.orthographicSize = arrived ? target : size;
            if (arrived && !_focus.HasValue) _beforeFocus = 0f;
        }

        /// <summary>Décalage vers ce qu'il faut regarder (ex. le bouchon pendant la pêche) ; la caméra y glisse en douceur.</summary>
        public Vector2 LookAhead { get; set; }

        public Transform Target
        {
            get => _target;
            set => _target = value;
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Start()
        {
            SnapToTarget();
        }

        private Vector3 _lastShake;
        private float _shakeStrength;
        private float _shakeTime;
        private float _shakeDuration;

        /// <summary>Secoue la caméra (coup de foudre…) : décalage de <paramref name="strength"/> cases qui s'éteint en <paramref name="seconds"/> s.</summary>
        public void Shake(float strength, float seconds)
        {
            if (strength < _shakeStrength * (1f - _shakeTime / Mathf.Max(0.01f, _shakeDuration)))
            {
                return;   // une secousse plus forte est déjà en cours
            }

            _shakeStrength = strength;
            _shakeDuration = Mathf.Max(0.01f, seconds);
            _shakeTime = 0f;
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            UpdateFocus();

            // La secousse s'ajoute à la position suivie sans la perturber (on la retire avant de suivre).
            Vector3 basePosition = transform.position - _lastShake;
            Vector3 desired = DesiredPosition();
            basePosition = _smoothTime > 0f
                ? Vector3.SmoothDamp(basePosition, desired, ref _velocity, _smoothTime)
                : desired;
            Vector3 shake = Vector3.zero;
            if (_shakeTime < _shakeDuration)
            {
                _shakeTime += Time.unscaledDeltaTime;
                float s = _shakeStrength * (1f - _shakeTime / _shakeDuration);
                shake = new Vector3(Random.Range(-s, s), Random.Range(-s, s), 0f);
            }

            _lastShake = shake;
            transform.position = basePosition + shake;
            UpdateMask();
        }

        // ---------- Cache autour d'un intérieur ----------
        // Quand la pièce est plus petite que l'écran, la caméra montrerait ce qui l'entoure (la mer, d'autres pièces) :
        // quatre grands rectangles de la couleur du fond recouvrent tout ce qui dépasse des limites.

        private const float MaskSize = 400f;
        private SpriteRenderer[] _mask;

        private void UpdateMask()
        {
            bool shown = _boundsOverride.HasValue && !_open && _camera != null;
            if (_mask == null)
            {
                if (!shown) return;
                var sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), Vector2.zero, 4f);
                Shader unlit = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");   // pas assombri la nuit
                Material material = unlit != null ? new Material(unlit) : null;
                _mask = new SpriteRenderer[4];
                for (int i = 0; i < 4; i++)
                {
                    var part = new GameObject("Cache de l'intérieur").AddComponent<SpriteRenderer>();
                    part.sprite = sprite;
                    part.sortingOrder = short.MaxValue;
                    if (material != null) part.sharedMaterial = material;
                    _mask[i] = part;
                }
            }

            foreach (SpriteRenderer part in _mask) part.enabled = shown;
            if (!shown) return;
            Rect r = _boundsOverride.Value;
            Color color = _camera.backgroundColor;
            Place(_mask[0], new Rect(r.xMin - MaskSize, r.yMin - MaskSize, MaskSize, r.height + MaskSize * 2f), color);   // gauche
            Place(_mask[1], new Rect(r.xMax, r.yMin - MaskSize, MaskSize, r.height + MaskSize * 2f), color);              // droite
            Place(_mask[2], new Rect(r.xMin, r.yMin - MaskSize, r.width, MaskSize), color);                                // bas
            Place(_mask[3], new Rect(r.xMin, r.yMax, r.width, MaskSize), color);                                           // haut
        }

        private static void Place(SpriteRenderer part, Rect area, Color color)
        {
            part.transform.position = new Vector3(area.xMin, area.yMin, 0f);
            part.transform.localScale = new Vector3(area.width, area.height, 1f);
            part.color = color;
        }

        /// <summary>Place la caméra directement sur la cible, sans glissement.</summary>
        public void SnapToTarget()
        {
            if (_target != null)
            {
                transform.position = DesiredPosition();
                _lastShake = Vector3.zero;
                _velocity = Vector3.zero;
            }
        }

        private Vector3 DesiredPosition()
        {
            Vector2 center = _focus ?? (Vector2)_target.position + (_boundsOverride.HasValue ? Vector2.zero : LookAhead);
            if (_camera != null && _camera.orthographic && !(_focus.HasValue && _focusFree) && (_boundsOverride.HasValue || _map != null))
            {
                var halfExtents = new Vector2(_camera.orthographicSize * _camera.aspect, _camera.orthographicSize);
                Rect bounds = _boundsOverride ?? _map.WorldBounds;
                center = CameraMath.ClampToBounds(center, halfExtents, bounds);
            }

            return new Vector3(center.x, center.y, transform.position.z);
        }
    }
}
