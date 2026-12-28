using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.UI;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le déroulé en jeu, sur l'objet « Partie » : le voilier réparé ouvre un chapitre (<see cref="VoyagePlan"/>), une
    /// licence achetée ouvre une zone (<see cref="LicenceBook"/>). Quand tout est réuni et que le joueur est libre, le
    /// voilier change à tous les pontons et un grand bandeau l'annonce. Reprend aussi les anciennes parties : les zones déjà
    /// visitées gardent leur licence.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class Voyage : MonoBehaviour
    {
        [SerializeField] private VoyagePlan _plan;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private FishingController _fishing;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private ZoneTravel _travel;
        [SerializeField] private WorldMap _map;
        [SerializeField] private TravelMenu _menu;
        [SerializeField, Tooltip("Le voilier amarré à chaque ponton.")] private SpriteRenderer[] _boats = new SpriteRenderer[0];

        private readonly HashSet<string> _beaten = new HashSet<string>();
        private int _shownBoat;
        private float _calm;

        public static Voyage Instance { get; private set; }

        public VoyagePlan Plan => _plan;
        public LicenceBook Book => _progress.Licences;
        public int Chapter => Book.Chapter;
        public int Species => _progress.Aquarium.SpeciesCount;

        /// <summary>La zone de départ, toujours ouverte.</summary>
        public FishingZone Home => _plan.At(1).Licences[0].Zone;

        /// <summary>Les zones dont la légende a été vaincue.</summary>
        public ICollection<string> BeatenZones
        {
            get
            {
                _beaten.Clear();
                foreach (LegendFish legend in _fishing.Legends)
                {
                    if (legend != null && legend.Zone != null && _progress.Legends.State(legend.Id) == LegendState.Beaten) _beaten.Add(legend.Zone.Id);
                }

                return _beaten;
            }
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            _progress.EnsureCreated();
            Book.Grant(Home.Id);
            if (Book.Chapter == 0) AdoptOldGame();
            ShowBoat();
        }

        /// <summary>
        /// Ancienne partie : le voilier est déjà allé aussi loin que la zone la plus lointaine qu'on ait visitée. Les zones où
        /// l'on a pêché sont données par la sauvegarde ; on ajoute celles dont on a rencontré un habitant.
        /// </summary>
        private void AdoptOldGame()
        {
            foreach (Villagers.Villager villager in Villagers.Villager.Everyone)
            {
                if (villager == null || !Villagers.VillagerMemory.HasMet(villager.Id)) continue;
                foreach (ZoneTravel.Destination destination in _travel.Destinations)
                {
                    if (destination.Zone != null && _map.RegionBounds(destination.Region).Contains((Vector2)villager.transform.position)) Book.Grant(destination.Zone.Id);
                }
            }

            Book.Reach(_plan.FarthestOf(Book.Zones));
        }

        /// <summary>A-t-on la licence de cette zone ?</summary>
        public bool Licensed(FishingZone zone) => zone == null || zone == Home || _plan.ChapterOf(zone.Id) == 0 || Book.Has(zone.Id);

        /// <summary>Le voilier peut-il aller jusque-là ?</summary>
        public bool InReach(FishingZone zone) => zone != null && _plan.ChapterOf(zone.Id) <= Chapter;

        public int PriceOf(FishingZone zone)
        {
            VoyagePlan.Stage stage = _plan.At(_plan.ChapterOf(zone.Id));
            return stage != null ? stage.Price : 0;
        }

        /// <summary>Achète la licence d'une zone à portée du voilier.</summary>
        public bool Buy(FishingZone zone) => InReach(zone) && Book.Buy(zone.Id, PriceOf(zone), _progress.Wallet);

        private void Update()
        {
            if (_shownBoat != Chapter) ShowBoat();
            if (!Save.SaveManager.InGame || _plan.At(Chapter + 1) == null) return;

            // On attend que le joueur soit libre depuis un instant : pas de bandeau sur un menu, un combat ou un dialogue.
            bool free = !_player.Locked && !_menu.IsOpen && !_menu.Traveling && !Story.IntroScene.Playing
                && _fishing.State == FishingState.Idle && Time.timeScale > 0f;
            _calm = free ? _calm + Time.deltaTime : 0f;
            if (_calm < 1.2f) return;
            _calm = 0f;
            int next = Chapter + 1;
            if (!_plan.ReadyFor(next, Species, BeatenZones)) return;
            Book.Reach(next);
            ShowBoat();
            _menu.Announce($"Ton voilier a {_plan.At(next).Repair} !", $"De nouvelles zones à portée : {_plan.ZoneNames(next, "et")}");
        }

        private void ShowBoat()
        {
            _shownBoat = Chapter;
            VoyagePlan.Stage stage = _plan.At(Mathf.Max(1, Chapter));
            if (stage == null || stage.Boat == null) return;
            foreach (SpriteRenderer boat in _boats)
            {
                if (boat != null) boat.sprite = stage.Boat;
            }
        }
    }
}
