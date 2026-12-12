using System;
using System.Collections;
using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La chasse au trésor sur le terrain. Chaque zone cache un coffre à un endroit de terre ferme qu'on rejoint à pied
    /// depuis le ponton, tiré une fois pour toutes d'après la carte (toujours le même pour une même carte). Avec la carte
    /// de la zone en poche, une croix rouge est peinte au sol à cet endroit ; dessus, « E : creuser » lance trois secondes
    /// de pelletage, puis le coffre sort. On ne creuse nulle part ailleurs. Sert aussi les dessins (cartes, trésors) à l'interface.
    /// </summary>
    public sealed class TreasureDig : MonoBehaviour
    {
        [SerializeField] private FishingController _fishing;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private WorldMap _map;
        [SerializeField] private ZoneTravel _travel;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField, Tooltip("Sur la banquise, l'action perce la glace : on ne creuse que dans la neige.")] private IceHoles _ice;
        [SerializeField, Tooltip("Les dix trésors, dans l'ordre de TreasureLore.")] private Sprite[] _treasures = new Sprite[0];
        [SerializeField] private Sprite _hole;
        [SerializeField] private Sprite _chestClosed;
        [SerializeField] private Sprite _chestOpen;
        [SerializeField, Tooltip("La croix rouge peinte au sol, à l'endroit du trésor (visible avec la carte de la zone).")] private Sprite _markSprite;

        private readonly Dictionary<string, Vector2?> _spots = new Dictionary<string, Vector2?>();
        private readonly Dictionary<string, Sprite> _mapSprites = new Dictionary<string, Sprite>();
        private readonly List<GameObject> _holes = new List<GameObject>();
        private bool _digging;
        private SpriteRenderer _mark;

        public static TreasureDig Instance { get; private set; }

        public PlayerProgress Progress => _progress;

        private void Awake() => Instance = this;

        private void Start()
        {
            if (_travel != null) _travel.Traveled += ClearHoles;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (_travel != null) _travel.Traveled -= ClearHoles;
        }

        public Sprite TreasureSprite(int index) => index >= 0 && index < _treasures.Length ? _treasures[index] : null;

        private ZoneTravel.Destination DestinationOf(string zoneId)
        {
            if (_travel == null) return null;
            int i = _travel.IndexOf(zoneId);
            return i >= 0 ? _travel.Destinations[i] : null;
        }

        /// <summary>Nom affiché de la zone (pour les cartes et le sac).</summary>
        public string ZoneName(string zoneId)
        {
            ZoneTravel.Destination d = DestinationOf(zoneId);
            return d != null && d.Zone != null ? d.Zone.DisplayName : zoneId;
        }

        /// <summary>Place de la zone sur la carte du monde (0 à 1, y vers le haut), pour la carte au trésor du sac.</summary>
        public Vector2 MapPositionOf(string zoneId)
        {
            ZoneTravel.Destination d = DestinationOf(zoneId);
            return d != null && d.Zone != null ? d.Zone.MapPosition : new Vector2(0.5f, 0.5f);
        }

        /// <summary>La croix rouge peinte au sol (reprise sur la carte au trésor du sac).</summary>
        public Sprite MarkSprite => _markSprite;

        /// <summary>L'endroit du coffre dans cette zone (null : pas de terre ferme accessible).</summary>
        public Vector2? SpotOf(string zoneId)
        {
            if (string.IsNullOrEmpty(zoneId)) return null;
            if (_spots.TryGetValue(zoneId, out Vector2? cached)) return cached;
            ZoneTravel.Destination d = DestinationOf(zoneId);
            Vector2? spot = d != null && _map != null ? FindSpot(zoneId, d) : null;
            _spots[zoneId] = spot;
            return spot;
        }

        /// <summary>Un autre endroit accessible près du rivage de cette zone, propre à <paramref name="purpose"/> (rocher au fossile).</summary>
        public Vector2? ShoreSpot(string zoneId, string purpose)
        {
            string key = zoneId + ":" + purpose;
            if (_spots.TryGetValue(key, out Vector2? cached)) return cached;
            ZoneTravel.Destination d = DestinationOf(zoneId);
            Vector2? spot = d != null && _map != null ? FindSpot(key, d) : null;
            _spots[key] = spot;
            return spot;
        }

        /// <summary>
        /// Parcourt à pied, case par case, la terre accessible depuis le bout du ponton, puis tire au sort (graine : la
        /// zone) une case de terre ferme loin du ponton, de préférence près d'une rive pour qu'on la reconnaisse sur la carte.
        /// </summary>
        private Vector2? FindSpot(string seed, ZoneTravel.Destination d)
        {
            Rect area = _map.RegionBounds(d.Region);
            int w = Mathf.CeilToInt(area.width), h = Mathf.CeilToInt(area.height);
            var seen = new bool[w, h];
            var queue = new Queue<Vector2Int>();
            Vector2Int Cell(Vector2 p) => new Vector2Int(Mathf.FloorToInt(p.x - area.xMin), Mathf.FloorToInt(p.y - area.yMin));
            Vector2 Center(Vector2Int c) => new Vector2(area.xMin + c.x + 0.5f, area.yMin + c.y + 0.5f);
            bool Walk(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < w && c.y < h && _map.CanStandAt(Center(c), 0.3f);

            Vector2Int start = Cell(d.Arrival);
            // L'arrivée est au bout du ponton : on cherche la première case praticable tout autour.
            for (int r = 0; r < 4 && !Walk(start); r++)
            {
                for (int dx = -r; dx <= r && !Walk(start); dx++)
                    for (int dy = -r; dy <= r; dy++)
                        if (Walk(Cell(d.Arrival) + new Vector2Int(dx, dy))) { start = Cell(d.Arrival) + new Vector2Int(dx, dy); break; }
            }

            if (!Walk(start)) return null;
            var candidates = new List<Vector2Int>();
            var nearShore = new List<Vector2Int>();
            seen[start.x, start.y] = true;
            queue.Enqueue(start);
            Vector2Int[] steps = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            while (queue.Count > 0)
            {
                Vector2Int c = queue.Dequeue();
                Vector2 world = Center(c);
                if (!_map.IsWater(world) && (_ice == null || !_ice.IsIce(world)) && _map.CanStandAt(world, 0.55f)
                    && Vector2.Distance(world, d.Arrival) > 10f)
                {
                    candidates.Add(c);
                    bool shore = false;
                    for (int r = 2; r <= 4 && !shore; r++)
                        foreach (Vector2Int s in steps)
                            if (_map.IsWater(world + (Vector2)s * r)) { shore = true; break; }
                    if (shore) nearShore.Add(c);
                }

                foreach (Vector2Int s in steps)
                {
                    Vector2Int n = c + s;
                    if (n.x < 0 || n.y < 0 || n.x >= w || n.y >= h || seen[n.x, n.y] || !Walk(n)) continue;
                    seen[n.x, n.y] = true;
                    queue.Enqueue(n);
                }
            }

            List<Vector2Int> pool = nearShore.Count > 0 ? nearShore : candidates;
            if (pool.Count == 0) return null;
            var random = new System.Random(StableHash(seed));
            return Center(pool[random.Next(pool.Count)]);
        }

        private static int StableHash(string text)
        {
            unchecked
            {
                int hash = 23;
                foreach (char ch in text) hash = hash * 31 + ch;
                return hash;
            }
        }

        /// <summary>La carte au trésor de la zone, dessinée d'après sa côte (gardée en mémoire).</summary>
        public Sprite MapSprite(string zoneId)
        {
            if (_mapSprites.TryGetValue(zoneId, out Sprite cached) && cached != null) return cached;
            ZoneTravel.Destination d = DestinationOf(zoneId);
            Vector2? spot = SpotOf(zoneId);
            if (d == null || !spot.HasValue) return null;
            Rect area = _map.RegionBounds(d.Region);
            Texture2D texture = UI.TreasureMapArt.Texture(_map.IsWater, area, spot.Value, d.Arrival);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 32f);
            _mapSprites[zoneId] = sprite;
            return sprite;
        }

        // ---------- La croix rouge et le pelletage ----------

        private string HereZone => _travel != null ? _travel.CurrentZoneId : null;

        /// <summary>L'endroit du trésor de la zone où l'on est, si l'on a sa carte et qu'il n'est pas encore déterré.</summary>
        private Vector2? MarkedSpotHere()
        {
            if (_progress == null || _map == null) return null;
            string zone = HereZone;
            if (string.IsNullOrEmpty(zone) || _progress.Treasures.StateOf(zone) != TreasureState.Mapped) return null;
            return SpotOf(zone);
        }

        /// <summary>Le joueur est sur la croix rouge et peut creuser (E).</summary>
        public bool PlayerCanDig
        {
            get
            {
                if (_digging || _player == null || _player.Locked || InteriorBuilding.Occupied != null) return false;
                Vector2? spot = MarkedSpotHere();
                return spot.HasValue && TreasureRules.CanDig(_player.transform.position, spot.Value);
            }
        }

        private void Update()
        {
            // La croix rouge peinte au sol : seulement avec la carte de la zone, jusqu'à ce que le coffre soit sorti.
            Vector2? spot = _digging ? null : MarkedSpotHere();
            if (spot.HasValue && _markSprite != null && InteriorBuilding.Occupied == null)
            {
                if (_mark == null) _mark = NewSprite("Croix du trésor", spot.Value, _markSprite, -9);
                _mark.transform.position = spot.Value;
                _mark.gameObject.SetActive(true);
            }
            else if (_mark != null)
            {
                _mark.gameObject.SetActive(false);
            }
        }

        /// <summary>E sur la croix : le pêcheur creuse pendant quelques secondes, puis le coffre sort.</summary>
        public void Dig()
        {
            if (!PlayerCanDig) return;
            string zone = HereZone;
            StartCoroutine(DigRoutine(zone, _player.transform.position));
        }

        private IEnumerator DigRoutine(string zone, Vector2 feet)
        {
            _digging = true;
            _player.Locked = true;
            if (_mark != null) _mark.gameObject.SetActive(false);
            PlayerAnimator animator = _player.GetComponent<PlayerAnimator>();
            Vector2 facing = _player.Facing.sqrMagnitude > 0f ? _player.Facing.normalized : Vector2.down;
            Vector2 at = feet + facing * 0.55f;
            SpriteRenderer hole = NewSprite("Trou de pelle", at, _hole, -8);
            _holes.Add(hole.gameObject);

            // Coups de pelle : enfoncée, puis levée avec sa motte ; le trou se creuse d'un cran à chaque coup.
            for (float t = 0f; t < TreasureRules.DigSeconds; t += Time.deltaTime)
            {
                if (animator != null) animator.ActionPose = TreasureRules.ShovelLifted(t) ? FishingPose.DigLift : FishingPose.DigPush;
                float depth = TreasureRules.HoleDepth(t);
                hole.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1f, depth) * (1f + Mathf.Sin(t * 30f) * 0.03f);
                yield return null;
            }

            if (animator != null) animator.ActionPose = FishingPose.None;
            hole.transform.localScale = Vector3.one;
            SpriteRenderer chest = NewSprite("Coffre déterré", at + new Vector2(0f, 0.1f), _chestClosed, 0);
            _holes.Add(chest.gameObject);
            yield return new WaitForSeconds(0.6f);
            chest.sprite = _chestOpen;
            yield return new WaitForSeconds(0.4f);
            _progress.Treasures.DigUp(zone);
            _player.Locked = false;
            _digging = false;
            _fishing.AnnounceTreasure(TreasureLore.IndexOf(zone));
        }

        private SpriteRenderer NewSprite(string label, Vector2 at, Sprite sprite, int order)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            go.transform.position = at;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return renderer;
        }

        private void ClearHoles()
        {
            foreach (GameObject go in _holes) if (go != null) Destroy(go);
            _holes.Clear();
        }
    }
}
