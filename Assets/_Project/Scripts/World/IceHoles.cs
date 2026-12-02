using System.Collections;
using System.Collections.Generic;
using FishAndChill.Fishing;
using FishAndChill.Player;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La pêche sur la banquise : sur la glace on ne lance pas, il n'y a pas d'eau devant soi. L'action perce alors un trou
    /// à la tarière juste devant le pêcheur (quelques instants, la glace s'écaille), puis le lancer va droit dans le trou
    /// visé. Les trous regèlent au bout d'un moment (<see cref="IceHoleField"/>). Ailleurs (neige, autres zones), rien ne change.
    /// </summary>
    public sealed class IceHoles : MonoBehaviour
    {
        [SerializeField] private FishingController _fishing;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private WorldMap _map;
        [SerializeField, Tooltip("Région de la banquise sur la carte.")] private int _region = 9;
        [SerializeField, Tooltip("Coin bas gauche de la banquise (case 0,0 de son plan), en coordonnées du monde.")] private Vector2 _origin;
        [SerializeField, Tooltip("Trou : glace entaillée, à moitié percée, ouvert, en train de regeler.")] private Sprite[] _frames = new Sprite[4];
        [SerializeField, Min(1f)] private float _castReach = 6f;

        private readonly IceHoleField _field = new IceHoleField();
        private readonly Dictionary<IceHoleField.Hole, SpriteRenderer> _sprites = new Dictionary<IceHoleField.Hole, SpriteRenderer>();
        private readonly List<IceHoleField.Hole> _frozen = new List<IceHoleField.Hole>();
        private IcePlan _plan;
        private bool _drilling;

        private bool Here => _map != null && _map.CurrentRegion == _region;

        private void Start()
        {
            _plan = IcePlan.Build();
            if (_fishing != null)
            {
                _fishing.ExtraCastTarget = (origin, facing) => Here ? _field.Aim(origin, facing, _castReach) : null;
                System.Func<bool> before = _fishing.NoWaterAhead;
                _fishing.NoWaterAhead = () => TryDrill() || (before != null && before());
            }
        }

        /// <summary>Ce point du monde est-il sur la glace de la banquise (et pas dans la neige) ?</summary>
        public bool IsIce(Vector2 world)
        {
            if (_plan == null) _plan = IcePlan.Build();
            return OnIce(world);   // hors de la banquise, le point tombe hors du plan : jamais de la glace
        }

        /// <summary>La case de glace (pas de neige) sous ce point du monde.</summary>
        private bool OnIce(Vector2 world)
        {
            Vector2 local = world - _origin;
            int x = Mathf.FloorToInt(local.x), y = Mathf.FloorToInt(local.y);
            return _plan != null && x >= 0 && y >= 0 && x < IcePlan.Width && y < IcePlan.Height && _plan.Terrain[x, y] == TerrainType.Sand;
        }

        private bool TryDrill()
        {
            if (!Here || _drilling || _player == null) return false;
            Vector2 feet = _player.transform.position;
            Vector2 facing = _player.Facing.sqrMagnitude > 0f ? _player.Facing.normalized : Vector2.down;
            Vector2 target = feet + facing * IceHoleField.DrillReach;
            if (!OnIce(feet) || !OnIce(target) || !_map.CanStandAt(target, 0.2f)) return false;
            if (_field.TooClose(target))
            {
                _fishing.ShowIdleMessage("Un trou est déjà ouvert ici : lance ta ligne dedans.");
                return true;
            }

            StartCoroutine(Drill(target));
            return true;
        }

        private IEnumerator Drill(Vector2 target)
        {
            _drilling = true;
            _player.Locked = true;
            SpriteRenderer hole = NewSprite(target);
            float t = 0f;
            while (t < IceHoleField.DrillTime)
            {
                t += Time.deltaTime;
                hole.sprite = _frames[t < IceHoleField.DrillTime * 0.5f ? 0 : 1];
                // La tarière tourne : la glace s'écaille autour, le pêcheur tremble un peu.
                hole.transform.localScale = Vector3.one * (1f + Mathf.Sin(t * 40f) * 0.03f);
                yield return null;
            }

            hole.transform.localScale = Vector3.one;
            hole.sprite = _frames[2];
            IceHoleField.Hole removed = _field.Drill(target);
            if (removed != null && _sprites.TryGetValue(removed, out SpriteRenderer old))
            {
                Destroy(old.gameObject);
                _sprites.Remove(removed);
            }

            _sprites[_field.Holes[_field.Holes.Count - 1]] = hole;
            _player.Locked = false;
            _drilling = false;
            _fishing.ShowIdleMessage("Trou percé ! Lance ta ligne dedans.");
        }

        private SpriteRenderer NewSprite(Vector2 at)
        {
            var go = new GameObject("Trou dans la glace");
            go.transform.SetParent(transform, false);
            go.transform.position = at;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = -8;
            renderer.spriteSortPoint = SpriteSortPoint.Center;
            return renderer;
        }

        private void Update()
        {
            _frozen.Clear();
            _field.Tick(Time.deltaTime, _frozen);
            foreach (IceHoleField.Hole hole in _frozen)
            {
                if (!_sprites.TryGetValue(hole, out SpriteRenderer renderer)) continue;
                Destroy(renderer.gameObject);
                _sprites.Remove(hole);
            }

            foreach (KeyValuePair<IceHoleField.Hole, SpriteRenderer> pair in _sprites)
            {
                pair.Value.sprite = _frames[pair.Key.Freezing ? 3 : 2];
            }
        }
    }
}
