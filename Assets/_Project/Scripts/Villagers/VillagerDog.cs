using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Villagers
{
    /// <summary>
    /// Le chien d'un habitant : il marche sur ses talons, s'arrête quand il s'arrête et rentre avec lui dormir dans son panier. Quand le pêcheur
    /// s'approche, il se tourne vers lui et remue la queue.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class VillagerDog : MonoBehaviour
    {
        private const float Heel = 1.15f;        // il s'arrête à cette distance de son maître
        private const float Follow = 1.9f;       // et repart au-delà
        private const float Lost = 6f;

        [SerializeField] private Villager _master;
        [SerializeField] private WorldMap _map;
        [SerializeField] private PlayerMovement _player;
        [SerializeField, Tooltip("Tête vers la droite : debout, queue levée, pas, pas, couché, couché qui respire.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Son panier, dans la maison : il y dort quand son maître est rentré.")] private Vector2 _basket;
        [SerializeField, Min(0.2f)] private float _speed = 2.3f;

        private SpriteRenderer _renderer;
        private bool _running;
        private bool _hidden = true;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            if (_master == null || _frames.Length < 6) enabled = false;
        }

        private void LateUpdate()
        {
            if (_master.IsHome)
            {
                transform.position = _basket;
                _renderer.enabled = true;
                _renderer.flipX = false;
                _renderer.sprite = _frames[4 + (int)(Time.time / 0.9f) % 2];
                _hidden = true;
                return;
            }

            Vector2 master = _master.transform.position, at = transform.position;
            if (_hidden || Vector2.Distance(master, at) > Lost)
            {
                at = Beside(master);
                _hidden = false;
            }

            _renderer.enabled = true;
            float gap = Vector2.Distance(master, at);
            _running = _running ? gap > Heel : gap > Follow;
            bool greets = _player != null && InteriorBuilding.Occupied == null && Vector2.Distance(_player.transform.position, at) < 1.8f;
            int frame = 0;
            if (_running)
            {
                Vector2 step = (master - at).normalized * (_speed * Time.deltaTime);
                foreach (Vector2 attempt in new[] { step, new Vector2(step.x, 0f), new Vector2(0f, step.y) })
                {
                    if (_map != null && !_map.CanStandAt(at + attempt, 0.15f)) continue;
                    at += attempt;
                    break;
                }

                if (Mathf.Abs(step.x) > 0.001f) _renderer.flipX = step.x < 0f;
                frame = 2 + (int)(Time.time * 7f) % 2;
            }
            else if (greets)
            {
                _renderer.flipX = _player.transform.position.x < at.x;
                frame = (int)(Time.time * 7f) % 2;
            }
            else
            {
                frame = Time.time % 6f < 1f ? (int)(Time.time * 5f) % 2 : 0;   // un coup de queue de temps en temps
            }

            transform.position = at;
            _renderer.sprite = _frames[frame];
        }

        private Vector2 Beside(Vector2 master)
        {
            foreach (Vector2 offset in new[] { new Vector2(1.2f, -0.2f), new Vector2(-1.2f, -0.2f), new Vector2(0f, -0.8f) })
            {
                if (_map == null || _map.CanStandAt(master + offset, 0.15f)) return master + offset;
            }

            return master;
        }
    }
}
