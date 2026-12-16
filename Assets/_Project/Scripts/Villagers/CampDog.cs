using FishAndChill.Player;
using FishAndChill.Story;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Villagers
{
    /// <summary>
    /// Le vieux husky du camp : assis près du feu le jour, en boule la nuit ; il se lève quand le pêcheur approche. Les soirs de veillée, il
    /// rejoint tout le monde devant l'igloo.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CampDog : MonoBehaviour
    {
        private const float Speed = 2.6f;

        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField, Tooltip("Tête vers la droite : debout, assis, deux pas, deux souffles en dormant.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Sa place devant l'igloo, dans le monde.")] private Vector2 _vigil;

        private SpriteRenderer _renderer;
        private Vector2 _fire;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _fire = transform.position;
            if (_map == null || _player == null || _cycle == null || _frames.Length < 6) enabled = false;
        }

        private void Update()
        {
            bool vigil = IglooBuild.IsVigil(_cycle.Hour, 19f);
            Vector2 goal = vigil ? _vigil : _fire;
            if (_map.CurrentRegion != _region)
            {
                transform.position = goal;
                return;
            }

            Vector2 at = transform.position, player = _player.transform.position;
            if (Vector2.Distance(at, goal) > 0.02f)
            {
                _renderer.flipX = goal.x < at.x;
                _renderer.sprite = _frames[2 + (int)(Time.time * 7f) % 2];
                transform.position = Vector2.MoveTowards(at, goal, Speed * Time.deltaTime);
                return;
            }

            bool greets = InteriorBuilding.Occupied == null && Vector2.Distance(at, player) < 1.9f;
            _renderer.flipX = greets ? player.x < at.x : true;   // sinon, tourné vers le feu ou l'igloo
            bool asleep = !vigil && VillagerSchedule.IsDark(_cycle.Hour);
            _renderer.sprite = _frames[greets ? 0 : asleep ? 4 + (int)(Time.time / 0.9f) % 2 : 1];
        }
    }
}
