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
    /// de la zone en poche, l'action (dos à l'eau) donne un coup de pelle : le coffre si l'on est sur la croix, sinon un
    /// indice de direction quand on est tout près, ou rien. Sert aussi les dessins (cartes, trésors) à l'interface.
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
        [SerializeField, Min(0.2f)] private float _digSeconds = 0.9f;

        private readonly Dictionary<string, Vector2?> _spots = new Dictionary<string, Vector2?>();
        private readonly Dictionary<string, Sprite> _mapSprites = new Dictionary<string, Sprite>();
        private readonly List<GameObject> _holes = new List<GameObject>();
        private bool _digging;

        public static TreasureDig Instance { get; private set; }

        public PlayerProgress Progress => _progress;

        private void Awake() => Instance = this;

        private void Start()
        {
            if (_fishing != null)
            {
                Func<bool> before = _fishing.NoWaterAhead;
                _fishing.NoWaterAhead = () => TryDig() || (before != null && before());
            }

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

        /// <summary>
        /// Parcourt à pied, case par case, la terre accessible depuis le bout du ponton, puis tire au sort (graine : la
        /// zone) une case de terre ferme loin du ponton, de préférence près d'une rive pour qu'on la reconnaisse sur la carte.
        /// </summary>
        private Vector2? FindSpot(string zoneId, ZoneTravel.Destination d)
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
            var random = new System.Random(StableHash(zoneId));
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

        // ---------- Le coup de pelle ----------

        private string HereZone => _travel != null ? _travel.CurrentZoneId : null;

        private bool TryDig()
        {
            if (_digging || _player == null || _progress == null || _map == null || InteriorBuilding.Occupied != null) return false;
            string zone = HereZone;
            if (_progress.Treasures.StateOf(zone) != TreasureState.Mapped) return false;
            Vector2 feet = _player.transform.position;
            if (_map.IsWater(feet) || (_ice != null && _ice.IsIce(feet))) return false;
            Vector2? spot = SpotOf(zone);
            if (!spot.HasValue) return false;
            StartCoroutine(Dig(zone, feet, spot.Value));
            return true;
        }

        private IEnumerator Dig(string zone, Vector2 feet, Vector2 spot)
        {
            _digging = true;
            _player.Locked = true;
            Vector2 facing = _player.Facing.sqrMagnitude > 0f ? _player.Facing.normalized : Vector2.down;
            Vector2 at = feet + facing * 0.55f;
            SpriteRenderer hole = NewSprite("Trou de pelle", at, _hole, -8);
            _holes.Add(hole.gameObject);
            if (_holes.Count > 10)
            {
                Destroy(_holes[0]);
                _holes.RemoveAt(0);
            }

            // La pelle s'enfonce par à-coups : le trou se creuse en trois temps.
            for (float t = 0f; t < _digSeconds; t += Time.deltaTime)
            {
                float step = Mathf.Floor(t / _digSeconds * 3f + 1f) / 3f;
                hole.transform.localScale = Vector3.one * Mathf.Lerp(0.4f, 1f, step) * (1f + Mathf.Sin(t * 30f) * 0.04f);
                yield return null;
            }

            hole.transform.localScale = Vector3.one;
            DigOutcome outcome = TreasureRules.Dig(feet, spot);
            if (outcome == DigOutcome.Found)
            {
                SpriteRenderer chest = NewSprite("Coffre déterré", at + new Vector2(0f, 0.1f), _chestClosed, 0);
                _holes.Add(chest.gameObject);
                yield return new WaitForSeconds(0.6f);
                chest.sprite = _chestOpen;
                yield return new WaitForSeconds(0.4f);
                _progress.Treasures.DigUp(zone);
                _player.Locked = false;
                _digging = false;
                _fishing.AnnounceTreasure(TreasureLore.IndexOf(zone));
                yield break;
            }

            _player.Locked = false;
            _digging = false;
            _fishing.ShowIdleMessage(outcome == DigOutcome.Warm
                ? $"La terre sonne creux par ici... la croix doit être un peu plus loin, {TreasureRules.Direction(feet, spot)}."
                : $"Rien que de la terre. Compare ta carte au paysage ({UI.KeyNames.Of(UnityEngine.InputSystem.Key.E, "E")} : sac, onglet Trésors).");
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
