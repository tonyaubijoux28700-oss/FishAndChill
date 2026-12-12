using System.Collections;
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
    /// vieille caisse de la maison de Marco, la tempête du lendemain sur Mahana, et le rocher qu'elle dégage près du rivage,
    /// d'où l'on détache un bloc au marteau. La suite se passe au laboratoire (<see cref="LabBuilding"/>). L'invite et la
    /// touche E passent par le sac (<see cref="InventoryHud"/>), comme pour creuser un trésor.
    /// </summary>
    public sealed class FossilSite : MonoBehaviour
    {
        private const float CrateReach = 1.25f;
        private const float RockReach = 1.9f;
        private const float StormHours = 4f;
        private const int Blows = 3;
        private const float BlowSeconds = 0.55f;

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

        private SpriteRenderer _rockRenderer;
        private Rect? _obstacle;
        private bool _striking;
        private bool _stormThought;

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

        /// <summary>Où se trouve le rocher : terre ferme près du rivage de Mahana, toujours le même endroit.</summary>
        public Vector2? RockSpot => TreasureDig.Instance != null ? TreasureDig.Instance.ShoreSpot(FossilHunt.FirstZone, "fossile") : null;

        /// <summary>Où mène l'étape en cours (épingle de la minimap), ou rien.</summary>
        public Vector2? Goal
        {
            get
            {
                if (_progress == null) return null;
                switch (Hunt.Step)
                {
                    case FossilStep.RockUncovered: return RockSpot;
                    case FossilStep.Stone:
                    case FossilStep.Brush: return _lab != null ? _lab.OutsideDoor : (Vector2?)null;
                    default: return null;
                }
            }
        }

        private bool AtCrate => Hunt.Step == FossilStep.Start && _house != null && _house.IsPlayerInside
                                && Vector2.Distance(_player.transform.position, _house.InteriorOrigin + HouseBuilding.Crate.center) <= CrateReach;

        private bool AtRock => Hunt.Step == FossilStep.RockUncovered && _rockRenderer != null && _rockRenderer.gameObject.activeSelf
                               && InteriorBuilding.Occupied == null
                               && Vector2.Distance(_player.transform.position, (Vector2)_rockRenderer.transform.position + Vector2.up * 0.3f) <= RockReach;

        /// <summary>Quelque chose à faire ici avec E ?</summary>
        public bool PlayerCanAct => !_striking && _progress != null && _player != null && !_player.Locked && (AtCrate || AtRock);

        /// <summary>L'invite, sans la touche.</summary>
        public string Prompt => AtCrate ? "fouiller la vieille caisse" : "frapper le rocher au marteau";

        public void Act()
        {
            if (!PlayerCanAct) return;
            if (AtCrate) FindHammer();
            else StartCoroutine(StrikeRock());
        }

        private void FindHammer()
        {
            Hunt.FindHammer(Today);
            Think(_hammer,
                "(Des cordages, un vieux ciré... et tout au fond, enroulé dans un chiffon : un marteau.)",
                "(La tête est taillée en pointe d'un côté. Ce n'est pas un outil de pêcheur. Sur le manche, deux lettres gravées : « M. R. »)",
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

        private void Update()
        {
            if (!SaveManager.InGame || _progress == null || _player == null) return;
            if (_weather != null && Hunt.StormDue(Today, _travel != null ? _travel.CurrentZoneId : null))
            {
                _weather.StartStorm(StormHours);
                Hunt.UncoverRock();
                _stormThought = true;
            }

            if (_stormThought && OnMahana && InteriorBuilding.Occupied == null && !_player.Locked && _dialogue != null && !_dialogue.IsOpen
                && (_fishing == null || _fishing.State == FishingState.Idle))
            {
                _stormThought = false;
                Think(null,
                    "(Quelle tempête ! Les vagues retournent toute la plage...)",
                    "(On dirait qu'elles ont dégagé quelque chose près du rivage. L'endroit est marqué sur ta carte.)");
            }

            ShowRock();
        }

        private void ShowRock()
        {
            bool whole = Hunt.Step == FossilStep.RockUncovered;
            Vector2? spot = OnMahana && (whole || Hunt.Step == FossilStep.Stone) ? RockSpot : null;
            if (!spot.HasValue)
            {
                if (_rockRenderer != null) _rockRenderer.gameObject.SetActive(false);
                SetObstacle(null);
                return;
            }

            if (_rockRenderer == null)
            {
                var go = new GameObject("Rocher au fossile");
                go.transform.SetParent(transform, false);
                go.SetActive(false);
                _rockRenderer = go.AddComponent<SpriteRenderer>();
                _rockRenderer.sortingOrder = 10;
                _rockRenderer.spriteSortPoint = SpriteSortPoint.Pivot;
            }

            if (!_rockRenderer.gameObject.activeSelf)
            {
                // Jamais sur le joueur : on attend qu'il s'écarte.
                if (Vector2.Distance(_player.transform.position, spot.Value) < 2.5f) return;
                _rockRenderer.transform.position = spot.Value;
                _rockRenderer.gameObject.SetActive(true);
                SetObstacle(new Rect(spot.Value.x - 0.95f, spot.Value.y - 0.05f, 1.9f, 0.6f));
            }

            if (!_striking) _rockRenderer.sprite = whole ? _rock : _rockBroken;
        }

        private void SetObstacle(Rect? area)
        {
            if (_map == null) return;
            if (_obstacle.HasValue) _map.RemoveObstacle(_obstacle.Value);
            _obstacle = area;
            if (area.HasValue) _map.AddObstacle(area.Value);
        }

        /// <summary>Trois coups de marteau : le rocher tremble, puis le bloc se détache.</summary>
        private IEnumerator StrikeRock()
        {
            _striking = true;
            _player.Locked = true;
            Vector3 home = _rockRenderer.transform.position;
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
                    hammer.transform.position = home + new Vector3(side * (0.75f + 0.25f * lift), 1.35f + 0.45f * lift, 0f);
                    hammer.transform.rotation = Quaternion.Euler(0f, 0f, side * Mathf.Lerp(35f, -35f, lift));
                    if (!struck && k > 0.7f)
                    {
                        struck = true;
                        if (_camera != null) _camera.Shake(0.07f, 0.18f);
                        if (blow == Blows - 1) _rockRenderer.sprite = _rockBroken;
                    }

                    _rockRenderer.transform.position = home + (struck ? new Vector3(Mathf.Sin(t * 90f) * 0.03f, 0f, 0f) : Vector3.zero);
                    yield return null;
                }
            }

            _rockRenderer.transform.position = home;
            Destroy(hammer.gameObject);
            Hunt.TakeStone();
            _striking = false;
            _player.Locked = false;
            Think(_hammer,
                "(Un gros morceau se détache d'un coup. Le marteau de Marco était fait pour ça !)",
                "(Il y a une drôle de spirale à l'intérieur... mais elle est prise dans la roche.)",
                "(La Dr Hina Teva saura peut-être ce que c'est. Direction le laboratoire.)");
        }
    }
}
