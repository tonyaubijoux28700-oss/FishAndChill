using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>
    /// Choisit l'image du pêcheur selon la direction du regard et s'il marche.
    /// Chaque tableau : [0] = à l'arrêt, [1..n] = images de marche jouées en boucle.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private Sprite[] _down;
        [SerializeField] private Sprite[] _up;
        [SerializeField] private Sprite[] _left;
        [SerializeField] private Sprite[] _right;
        [SerializeField, Tooltip("Poses d'attente, de face (quand on ne bouge plus).")] private Sprite[] _idle;

        [SerializeField, Min(1f), Tooltip("Vitesse de l'animation de marche (images par seconde).")]
        private float _walkFramesPerSecond = 8f;

        private SpriteRenderer _renderer;
        private float _walkTime;
        private float _idleTime;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            if (_movement == null)
            {
                _movement = GetComponent<PlayerMovement>();
            }
        }

        private void LateUpdate()
        {
            if (_movement == null)
            {
                return;
            }

            SpriteDirection direction = DirectionOf(_movement.Facing);
            FishingPose shown = ActionPose != FishingPose.None ? ActionPose : Pose;
            if (shown != FishingPose.None && _fishing != null && _fishing[(int)direction][(int)shown] != null)
            {
                // En train de pêcher ou de creuser : la pose remplace la marche et l'attente.
                _renderer.sprite = _fishing[(int)direction][(int)shown];
                _walkTime = 0f;
                _idleTime = 0f;
                return;
            }

            Sprite[] frames = FramesFor(direction);
            if (frames == null || frames.Length == 0)
            {
                return;
            }

            if (_movement.IsMoving && frames.Length > 1)
            {
                _walkTime += Time.deltaTime;
                _renderer.sprite = frames[WalkFrameIndex(_walkTime, _walkFramesPerSecond, frames.Length)];
            }
            else
            {
                _walkTime = 0f;
                // Immobile et libre (ni menu, ni pêche) : au bout d'un moment, les petites animations d'attente.
                _idleTime = _movement.CanMove ? _idleTime + Time.deltaTime : 0f;
                int pose = IdleMath.PlayerPose(_idleTime);
                _renderer.sprite = pose >= 0 && _idle != null && pose < _idle.Length && _idle[pose] != null ? _idle[pose] : frames[0];
            }

            if (_movement.IsMoving || _movement.LastInput != Vector2.zero) _idleTime = 0f;
        }

        private Sprite[][] _fishing;

        /// <summary>Pose de pêche à montrer (<see cref="FishingPose.None"/> : marche et attente habituelles).</summary>
        public FishingPose Pose { get; set; }

        /// <summary>Pose d'une action hors pêche (la pelle de la chasse au trésor) : passe avant <see cref="Pose"/>, que la pêche réécrit à chaque image.</summary>
        public FishingPose ActionPose { get; set; }

        /// <summary>Apparence actuelle (null tant que le pêcheur n'est pas habillé).</summary>
        public CharacterLook Look { get; private set; }

        /// <summary>Habille le pêcheur : ses images sont redessinées selon l'apparence choisie.</summary>
        public void SetLook(CharacterLook look)
        {
            Look = look;
            CharacterSprites sprites = CharacterSprites.Build(look);
            _down = sprites.Down;
            _up = sprites.Up;
            _left = sprites.Left;
            _right = sprites.Right;
            _idle = sprites.Idle;
            _fishing = CharacterSprites.BuildFishing(look);
            if (_renderer == null)
            {
                _renderer = GetComponent<SpriteRenderer>();
            }

            _renderer.sprite = _down[0];
        }

        /// <summary>Ce que montre un miroir en face : la même image, mais de face quand il est de dos (et l'inverse).</summary>
        public Sprite Reflection
        {
            get
            {
                for (int i = 0; i < _up.Length; i++)
                {
                    if (_renderer.sprite == _up[i]) return _down[i];
                    if (_renderer.sprite == _down[i]) return _up[i];
                }

                return _renderer.sprite;
            }
        }

        /// <summary>Direction d'image la plus proche du regard (l'horizontal l'emporte à égalité).</summary>
        public static SpriteDirection DirectionOf(Vector2 facing)
        {
            if (Mathf.Abs(facing.x) >= Mathf.Abs(facing.y) && facing.x != 0f)
            {
                return facing.x > 0f ? SpriteDirection.Right : SpriteDirection.Left;
            }

            return facing.y < 0f ? SpriteDirection.Down : SpriteDirection.Up;
        }

        /// <summary>Index de l'image de marche (jamais 0, réservé à l'arrêt).</summary>
        public static int WalkFrameIndex(float walkTime, float framesPerSecond, int frameCount)
        {
            int walkFrames = Mathf.Max(1, frameCount - 1);
            return 1 + Mathf.FloorToInt(walkTime * framesPerSecond) % walkFrames;
        }

        private Sprite[] FramesFor(SpriteDirection direction)
        {
            switch (direction)
            {
                case SpriteDirection.Up: return _up;
                case SpriteDirection.Left: return _left;
                case SpriteDirection.Right: return _right;
                default: return _down;
            }
        }
    }
}
