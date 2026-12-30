using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.Save;
using FishAndChill.UI;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le début de la quête des fossiles sur le terrain (étapes : <see cref="FossilHunt"/>) : le marteau caché dans la
    /// vieux coffre de la maison de Marco, la tempête du lendemain sur Mahana, et le rocher qu'elle dégage près du rivage,
    /// d'où l'on détache un bloc au marteau. La suite se passe au laboratoire (<see cref="LabBuilding"/>). L'invite et la
    /// touche E passent par le sac (<see cref="InventoryHud"/>), comme pour creuser un trésor.
    /// Une fois l'ammonite dégagée, chaque orage dégage un gisement dans la zone où l'on est : son rocher y reste, marqué sur
    /// la carte, tant qu'on ne l'a pas ouvert.
    /// </summary>
    public sealed class FossilSite : MonoBehaviour
    {
        private const float ChestReach = 1.45f;
        private const float RockReach = 1.5f;
        private const float StormHours = 4f;
        private const float BrokenRange = 14f;
        private const int Blows = 3;
        private const float BlowSeconds = 0.55f;

        /// <summary>Nom du tout premier rocher, celui de l'ammonite (les autres portent le nom de leur morceau).</summary>
        private const string FirstRock = "";

        /// <summary>Un rocher en place : son dessin, la place qu'il tient au sol, et s'il est déjà fendu.</summary>
        private sealed class Rock
        {
            public string Key;
            public SpriteRenderer Renderer;
            public Rect Obstacle;
            public bool Broken;
        }

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private FishingController _fishing;
        [SerializeField] private ZoneTravel _travel;
        [SerializeField] private WorldMap _map;
        [SerializeField] private WeatherSystem _weather;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private HouseBuilding _house;
        [SerializeField] private LabBuilding _lab;
        [SerializeField] private DialogueBox _dialogue;
        [SerializeField] private CameraFollow _camera;
        [SerializeField, Tooltip("Le rocher à la spirale, dégagé par la tempête.")] private Sprite _rock;
        [SerializeField, Tooltip("Le même, une fois le bloc détaché.")] private Sprite _rockBroken;
        [SerializeField] private Sprite _hammer;
        [SerializeField, Tooltip("Le coffre de Marco, dans la maison.")] private Sprite _chestClosed;
        [SerializeField] private Sprite _chestOpen;
        [SerializeField, Tooltip("Bulle « ! » au-dessus du coffre tant qu'on ne l'a pas ouvert.")] private Sprite _exclamation;

        private SpriteRenderer _chest;
        private SpriteRenderer _chestMark;
        private readonly List<Rock> _rocks = new List<Rock>();
        private readonly Dictionary<string, Vector2?> _spots = new Dictionary<string, Vector2?>();
        private bool _striking;
        private bool _stormThought;
        private bool _depositThought;
        private int _stormsSeen;
        private NurseryRoom _nursery;

        public static FossilSite Instance { get; private set; }

        private void Awake() => Instance = this;

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private FossilHunt Hunt => _progress.Fossils;
        private int Today => CaveRules.DayOf(_cycle != null ? _cycle.TotalHours : 0.0);
        private bool OnMahana => _travel != null && _travel.CurrentZoneId == FossilHunt.FirstZone;

        /// <summary>Le marteau, pour le journal de quêtes.</summary>
        public Sprite HammerSprite => _hammer;

        private string Zone => _travel != null ? _travel.CurrentZoneId : null;

        /// <summary>Toutes les espèces préhistoriques (la liste de la nurserie).</summary>
        public IReadOnlyList<PrehistoricSpecies> Species
        {
            get
            {
                if (_nursery == null) _nursery = FindAnyObjectByType<NurseryRoom>(FindObjectsInactive.Include);
                return _nursery != null ? _nursery.Species : System.Array.Empty<PrehistoricSpecies>();
            }
        }

        /// <summary>L'espèce à qui appartient un morceau (<see cref="FossilHunt.PieceKey"/>).</summary>
        public PrehistoricSpecies SpeciesOf(string piece)
        {
            string id = FossilHunt.SpeciesOf(piece, out _);
            return Species.FirstOrDefault(s => s != null && s.Id == id);
        }

        /// <summary>Les gisements qui attendent dans cette zone.</summary>
        public IEnumerable<string> DepositsIn(string zoneId) => _progress == null ? Enumerable.Empty<string>()
            : Hunt.Deposits.Where(piece => SpeciesOf(piece)?.ZoneId == zoneId);

        /// <summary>Les zones où attendent des gisements, par leur nom affiché, avec leur nombre.</summary>
        public IEnumerable<(string Zone, int Count)> DepositZones() => _travel == null ? Enumerable.Empty<(string, int)>()
            : _travel.Destinations.Where(d => d.Zone != null).Select(d => (d.Zone.DisplayName, DepositsIn(d.Zone.Id).Count())).Where(z => z.Item2 > 0);

        /// <summary>Où attend un gisement : toujours le même endroit pour un même morceau.</summary>
        private Vector2? DepositSpot(string piece)
        {
            if (_spots.TryGetValue(piece, out Vector2? known)) return known;
            PrehistoricSpecies species = SpeciesOf(piece);
            if (TreasureDig.Instance == null || species == null) return null;
            // Les rochers déjà là ne comptent pas dans la recherche : l'endroit serait différent en rechargeant la partie.
            foreach (Rock rock in _rocks) _map.RemoveObstacle(rock.Obstacle);
            Vector2? spot = TreasureDig.Instance.ShoreSpot(species.ZoneId, "fossile " + piece);
            foreach (Rock rock in _rocks) _map.AddObstacle(rock.Obstacle);
            _spots[piece] = spot;
            return spot;
        }

        /// <summary>Le gisement le plus proche dans la zone où l'on est.</summary>
        private Vector2? NearestDeposit()
        {
            Vector2 at = _player.transform.position;
            return DepositsIn(Zone).Select(DepositSpot).Where(s => s.HasValue).OrderBy(s => (s.Value - at).sqrMagnitude).FirstOrDefault();
        }

        /// <summary>Où se trouve le rocher : terre ferme près du rivage de Mahana, toujours le même endroit.</summary>
        public Vector2? RockSpot => TreasureDig.Instance != null ? TreasureDig.Instance.ShoreSpot(FossilHunt.FirstZone, "fossile") : null;

        /// <summary><see cref="Goal"/> est un rocher ou un gisement que l'orage a marqué sur la carte : il se voit même quand on suit une autre quête.</summary>
        public bool Hunting => _progress != null && (Hunt.Step == FossilStep.RockUncovered || Hunt.Step == FossilStep.Cleaned);

        /// <summary>Où mène l'étape en cours (épingle de la minimap), ou rien.</summary>
        public Vector2? Goal
        {
            get
            {
                if (_progress == null) return null;
                switch (Hunt.Step)
                {
                    case FossilStep.Start: return _house != null && Story.IntroQuest.HouseKeyGiven ? _house.OutsideDoor : (Vector2?)null;
                    case FossilStep.RockUncovered: return RockSpot;
                    case FossilStep.Stone:
                    case FossilStep.Brush: return _lab != null ? _lab.OutsideDoor : (Vector2?)null;
                    case FossilStep.Cleaned:
                        return Hunt.Deposits.Count > 0 && NearestDeposit() is Vector2 deposit ? deposit
                            : Hunt.Stones.Count > 0 && _lab != null ? _lab.OutsideDoor : (Vector2?)null;
                    default: return null;
                }
            }
        }

        private bool AtChest => Hunt.Step == FossilStep.Start && _house != null && _house.IsPlayerInside
                                && Vector2.Distance(_player.transform.position, _house.InteriorOrigin + HouseBuilding.Crate.center) <= ChestReach;

        /// <summary>Le rocher entier à portée de marteau (null : aucun).</summary>
        private Rock RockInReach => InteriorBuilding.Occupied != null ? null : _rocks.Find(r => !r.Broken
            && Vector2.Distance(_player.transform.position, (Vector2)r.Renderer.transform.position + Vector2.up * 0.3f) <= RockReach);

        /// <summary>Quelque chose à faire ici avec E ?</summary>
        public bool PlayerCanAct => !_striking && _progress != null && _player != null && !_player.Locked && (AtChest || RockInReach != null);

        /// <summary>L'invite, sans la touche.</summary>
        public string Prompt => AtChest ? "ouvrir le coffre de Marco" : "frapper le rocher au marteau";

        public void Act()
        {
            if (!PlayerCanAct) return;
            if (AtChest) FindHammer();
            else StartCoroutine(StrikeRock(RockInReach));
        }

        private void FindHammer()
        {
            Hunt.FindHammer(Today);
            Think(_hammer,
                "(Des cordages, un vieux ciré... et tout au fond, enroulé dans un chiffon : un marteau.)",
                "(Tout en acier, avec un long pic d'un côté et une poignée bleue. Ce n'est pas un outil de pêcheur. Sur le manche, deux lettres gravées : « M. R. »)",
                "(Le marteau de Marco. À quoi pouvait-il bien lui servir ?)",
                "(Le marteau rejoint l'onglet Outils de ton sac.)");
        }

        /// <summary>Une pensée du pêcheur, avec l'objet dont il est question à la place du portrait.</summary>
        private void Think(Sprite picture, params string[] lines)
        {
            if (_dialogue == null) return;
            var portraits = new Sprite[lines.Length];
            for (int i = 0; i < lines.Length; i++) portraits[i] = picture;
            _dialogue.OpenScene(new string[lines.Length], portraits, lines);
        }

        /// <summary>La première tempête vient après l'introduction et la visite de l'île ; et rien ne doit couper une scène dans le hall : la tempête attend que l'on soit dehors.</summary>
        private static bool StoryFirst => Story.IntroQuest.Running || !Story.IslandVisit.Over || InteriorBuilding.Occupied != null;

        private void Update()
        {
            if (!SaveManager.InGame || _progress == null || _player == null) return;
            ShowChest();
            // Joueur libre seulement : pas pendant son sommeil, l'orage passerait sans qu'il le voie.
            if (_weather != null && _cycle != null && !_player.Locked && !StoryFirst && Hunt.StormDue(Today, Zone, Story.IslandVisit.Rested))
            {
                _weather.StartStorm(StormHours);
                Hunt.UncoverRock(Today);
                _stormThought = true;
            }

            if (_weather != null && _weather.StormCount != _stormsSeen)
            {
                _stormsSeen = _weather.StormCount;
                _depositThought |= Zone != null && Hunt.RevealDeposit(Zone, Species);
            }

            bool quiet = InteriorBuilding.Occupied == null && !_player.Locked && _dialogue != null && !_dialogue.IsOpen
                && (_fishing == null || _fishing.State == FishingState.Idle);
            if (quiet && _depositThought)
            {
                _depositThought = false;
                if (DepositsIn(Zone).Any()) Think(_hammer, "(L'orage a mis un rocher à nu, par ici... Un gisement ! Il est marqué sur ta carte, et il t'attendra.)");
            }
            else if (quiet && OnMahana && _stormThought)
            {
                _stormThought = false;
                Think(null,
                    "(Quelle tempête ! Les vagues retournent toute la plage...)",
                    "(On dirait qu'elles ont dégagé quelque chose près du rivage. C'est marqué sur ta carte. Va voir quand tu veux.)");
            }

            ShowRocks();
        }

        /// <summary>Le coffre de Marco dans la maison : fermé avec une bulle « ! », puis ouvert une fois le marteau pris.</summary>
        private void ShowChest()
        {
            if (_house == null) return;
            if (_chest == null)
            {
                _chest = new GameObject("Coffre de Marco").AddComponent<SpriteRenderer>();
                _chest.transform.SetParent(transform, false);
                _chest.transform.position = _house.InteriorOrigin + new Vector2(HouseBuilding.Crate.center.x, HouseBuilding.Crate.yMin);
                _chest.sortingOrder = 10;
                _chest.spriteSortPoint = SpriteSortPoint.Pivot;
                _chestMark = new GameObject("Bulle du coffre").AddComponent<SpriteRenderer>();
                _chestMark.transform.SetParent(_chest.transform, false);
                _chestMark.sprite = _exclamation;
                _chestMark.sortingOrder = 12;
            }

            bool closed = Hunt.Step == FossilStep.Start;
            _chest.sprite = closed ? _chestClosed : _chestOpen;
            _chestMark.enabled = closed;
            _chestMark.transform.localPosition = new Vector3(0f, 1.3f + Mathf.Sin(Time.time * 4f) * 0.06f, 0f);
        }

        /// <summary>Pose les rochers de la zone, et enlève ceux qui n'ont plus rien à faire là.</summary>
        private void ShowRocks()
        {
            if (_striking || _map == null) return;
            Vector2 at = _player.transform.position;
            var wanted = new List<string>();
            if (OnMahana && Hunt.Step == FossilStep.RockUncovered) wanted.Add(FirstRock);
            if (Hunt.Deposits.Count > 0) wanted.AddRange(DepositsIn(Zone));

            for (int i = _rocks.Count - 1; i >= 0; i--)
            {
                Rock rock = _rocks[i];
                // Un rocher fendu reste en place jusqu'à ce qu'on s'éloigne.
                bool keep = rock.Broken ? Vector2.Distance(at, rock.Renderer.transform.position) < BrokenRange : wanted.Contains(rock.Key);
                if (keep) continue;
                _map.RemoveObstacle(rock.Obstacle);
                Destroy(rock.Renderer.gameObject);
                _rocks.RemoveAt(i);
            }

            foreach (string key in wanted)
            {
                if (_rocks.Exists(r => !r.Broken && r.Key == key)) continue;
                Vector2? spot = key == FirstRock ? RockSpot : DepositSpot(key);
                // Jamais sur le joueur : on attend qu'il s'écarte.
                if (!spot.HasValue || Vector2.Distance(at, spot.Value) < 2.5f) continue;
                var rock = new Rock { Key = key, Renderer = new GameObject("Rocher au fossile").AddComponent<SpriteRenderer>() };
                rock.Renderer.transform.SetParent(transform, false);
                rock.Renderer.transform.position = spot.Value;
                rock.Renderer.sprite = _rock;
                rock.Renderer.sortingOrder = 10;
                rock.Renderer.spriteSortPoint = SpriteSortPoint.Pivot;
                rock.Obstacle = new Rect(spot.Value.x - 0.55f, spot.Value.y - 0.05f, 1.1f, 0.4f);
                _map.AddObstacle(rock.Obstacle);
                _rocks.Add(rock);
            }
        }

        /// <summary>Trois coups de marteau : le rocher tremble, puis le bloc se détache.</summary>
        private IEnumerator StrikeRock(Rock rock)
        {
            _striking = true;
            _player.Locked = true;
            Vector3 home = rock.Renderer.transform.position;
            var hammer = new GameObject("Marteau qui frappe").AddComponent<SpriteRenderer>();
            hammer.sprite = _hammer;
            hammer.sortingOrder = 12;
            hammer.flipX = _player.transform.position.x < home.x;
            float side = hammer.flipX ? -1f : 1f;
            hammer.transform.localScale = Vector3.one * (_hammer != null ? 1.5f / _hammer.bounds.size.y : 1f);
            for (int blow = 0; blow < Blows; blow++)
            {
                bool struck = false;
                for (float t = 0f; t < BlowSeconds; t += Time.deltaTime)
                {
                    float k = t / BlowSeconds;
                    float lift = Mathf.Clamp01(k < 0.55f ? k / 0.55f : 1f - (k - 0.55f) / 0.15f);   // il monte, puis s'abat d'un coup
                    hammer.transform.position = home + new Vector3(side * (0.6f + 0.2f * lift), 0.8f + 0.4f * lift, 0f);
                    hammer.transform.rotation = Quaternion.Euler(0f, 0f, side * Mathf.Lerp(35f, -35f, lift));
                    if (!struck && k > 0.7f)
                    {
                        struck = true;
                        if (_camera != null) _camera.Shake(0.07f, 0.18f);
                        if (blow == Blows - 1) rock.Renderer.sprite = _rockBroken;
                    }

                    rock.Renderer.transform.position = home + (struck ? new Vector3(Mathf.Sin(t * 90f) * 0.03f, 0f, 0f) : Vector3.zero);
                    yield return null;
                }
            }

            rock.Renderer.transform.position = home;
            Destroy(hammer.gameObject);
            rock.Broken = true;
            _striking = false;
            _player.Locked = false;
            if (rock.Key != FirstRock)
            {
                Hunt.OpenDeposit(rock.Key);
                Think(_hammer, "(Un bloc se détache, avec quelque chose pris dedans. À dégager au bureau de la Dr Teva !)");
                yield break;
            }

            Hunt.TakeStone();
            Think(_hammer,
                "(Un gros morceau se détache d'un coup. Le marteau de Marco était fait pour ça !)",
                "(Il y a une drôle de spirale à l'intérieur... mais elle est prise dans la roche.)",
                "(La Dr Hina Teva saura peut-être ce que c'est. Direction le laboratoire.)");
        }
    }
}
