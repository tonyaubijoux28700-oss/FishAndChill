using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Villagers
{
    /// <summary>
    /// Le traîneau à chiens d'une habitante : quand elle est à son poste, il fait le tour de la glace (<see cref="SledCourse"/>), tiré par
    /// ses chiens, puis se repose. Il s'arrête net quand le pêcheur est devant ou tout près. Le soir, il finit son tour et se range ; les
    /// chiens dorment en boule à côté.
    /// </summary>
    public sealed class DogSled : MonoBehaviour
    {
        private const float DriverBehind = 1.9f;
        private const float TeamAhead = 5.4f;
        private const float NearPlayer = 1.7f;
        private const float Acceleration = 2.4f;
        private const float StrideLength = 0.55f;
        private const int LinePoints = 10;

        /// <summary>Place de chaque chien : cases devant le traîneau, décalage en hauteur.</summary>
        private static readonly Vector2[] Harness = { new Vector2(2.9f, 0.4f), new Vector2(3.1f, -0.35f), new Vector2(4.9f, 0.4f), new Vector2(5.1f, -0.35f) };

        [SerializeField] private Villager _driver;
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private SpriteRenderer _sled;
        [SerializeField, Tooltip("Quatre chiens, six images chacun : debout, assis, deux pas, deux souffles en dormant.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField] private LineRenderer _line;
        [SerializeField, Tooltip("Le circuit, dans le monde.")] private Rect _track;
        [SerializeField, Tooltip("Où il se range, en x dans le monde.")] private float _park;
        [SerializeField, Min(0.5f)] private float _speed = 3.4f;

        private readonly SpriteRenderer[] _dogs = new SpriteRenderer[4];
        private SledCourse _course;
        private System.Random _random;
        private Rect _block;
        private bool _blocking;
        private bool _wanted;
        private float _distance, _velocity, _rest = 4f, _still;

        /// <summary>Rangé à sa place, à l'arrêt.</summary>
        public bool Parked => _distance <= 0f && _velocity <= 0f;

        public float Distance => _distance;

        /// <summary>L'habitante veut-elle rester à bord ? Vrai tant qu'il la porte (il finit son tour avant de la laisser descendre).</summary>
        public bool Carries(bool stay)
        {
            _wanted = stay;
            return isActiveAndEnabled && (stay || !Parked);
        }

        private void Awake()
        {
            _course = new SledCourse(_track.xMin, _track.xMax, _track.yMin, _track.yMax, _park);
            _random = new System.Random(57);
            if (_driver == null || _map == null || _player == null || _frames.Length < 24)
            {
                enabled = false;
                return;
            }

            for (int i = 0; i < _dogs.Length; i++)
            {
                var go = new GameObject($"Chien d'attelage {i + 1}");
                go.transform.SetParent(transform, false);
                _dogs[i] = go.AddComponent<SpriteRenderer>();
                _dogs[i].sortingOrder = 10;
                _dogs[i].spriteSortPoint = SpriteSortPoint.Pivot;
            }

            _line.positionCount = LinePoints;
            _line.useWorldSpace = true;
        }

        private void LateUpdate()
        {
            bool here = _map.CurrentRegion == _region;
            if (!here || _driver.IsHome)
            {
                _distance = _velocity = 0f;   // personne pour le voir, ou l'habitante est rentrée : rangé
                _wanted = false;
            }
            else
            {
                Drive(Time.deltaTime);
            }

            if (_wanted || !Parked) _driver.Ride(_course.At(_distance - DriverBehind) + Vector2.up * 0.06f, _course.HeadsLeft(_distance - DriverBehind) ? Vector2.left : Vector2.right);
            UpdateBlock();
            if (here) Show();
        }

        private void Drive(float dt)
        {
            if (Parked)
            {
                _distance = 0f;
                if (!_wanted) return;
                _rest -= dt;
                if (_rest > 0f || InTheWay()) return;
            }

            float target = InTheWay() ? 0f : Mathf.Min(_speed, Mathf.Sqrt(2f * Acceleration * Mathf.Max(0f, _course.Length - _distance)) + 0.15f);
            _velocity = target < _velocity ? Mathf.MoveTowards(_velocity, target, Acceleration * 4f * dt) : Mathf.MoveTowards(_velocity, target, Acceleration * dt);
            _distance += _velocity * dt;
            if (_distance < _course.Length) return;
            _distance = _velocity = 0f;
            _rest = 10f + (float)_random.NextDouble() * 14f;
        }

        /// <summary>Le pêcheur est-il devant l'attelage, contre lui, ou en train de parler à l'habitante ?</summary>
        private bool InTheWay()
        {
            if (_driver.IsTalking) return true;
            if (InteriorBuilding.Occupied != null) return false;
            Vector2 player = _player.transform.position;
            for (float d = -DriverBehind; d <= TeamAhead + 1.5f; d += 0.8f)
            {
                if (Vector2.Distance(player, _course.At(_distance + d)) < NearPlayer) return true;
            }

            return false;
        }

        /// <summary>À l'arrêt, on ne traverse pas le traîneau.</summary>
        private void UpdateBlock()
        {
            bool still = _velocity <= 0f;
            if (_blocking && !still)
            {
                _map.RemoveObstacle(_block);
                _blocking = false;
            }
            else if (!_blocking && still)
            {
                Vector2 at = _course.At(_distance), player = _player.transform.position;
                if (Mathf.Abs(player.x - at.x) < 1.6f && player.y > at.y - 0.35f && player.y < at.y + 0.65f) return;   // jamais sur les pieds du pêcheur
                _block = new Rect(at.x - 1.2f, at.y - 0.05f, 2.4f, 0.4f);
                _map.AddObstacle(_block);
                _blocking = true;
            }
        }

        private void Show()
        {
            _still = _velocity > 0f ? 0f : _still + Time.deltaTime;
            bool asleep = Parked && !_wanted;
            transform.position = _course.At(_distance);
            _sled.flipX = _course.HeadsLeft(_distance);
            for (int i = 0; i < _dogs.Length; i++)
            {
                float d = _distance + Harness[i].x;
                int frame = asleep ? 4 + (int)(Time.time / 0.9f + i * 0.4f) % 2
                    : _velocity > 0.05f ? 2 + (int)(_distance / StrideLength + i * 0.5f) % 2
                    : _still > 1.5f + i * 0.5f ? 1 : 0;
                _dogs[i].sprite = _frames[i * 6 + frame];
                _dogs[i].flipX = _course.HeadsLeft(d);
                _dogs[i].transform.position = _course.At(d) + Vector2.up * Harness[i].y;
            }

            _line.enabled = !asleep;
            for (int i = 0; i < LinePoints; i++)
            {
                float t = i / (LinePoints - 1f);
                float slack = _velocity > 0.05f ? 0.05f : 0.2f;
                Vector2 at = _course.At(_distance + Mathf.Lerp(1.35f, 5.1f, t));
                _line.SetPosition(i, new Vector3(at.x, at.y + 0.5f - Mathf.Sin(t * Mathf.PI) * slack, 0f));
            }
        }
    }
}
