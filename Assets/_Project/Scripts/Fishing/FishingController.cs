using System;
using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Gear;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Fishing
{
    public enum FishingState
    {
        Idle,

        /// <summary>Le bouchon vole vers l'eau (lancer).</summary>
        Casting,

        Waiting,
        Bite,
        Reeling,
        Result,

        /// <summary>Poisson attrapé alors que le sac est plein : le joueur choisit quoi relâcher.</summary>
        BagFull,
    }

    /// <summary>
    /// Déroulé d'une partie de pêche : lancer → attente → touche → QTE → résultat.
    /// Ne gère aucun affichage : la vue écoute ses propriétés et ses événements.
    /// </summary>
    public sealed class FishingController : MonoBehaviour
    {
        private static string IdleMessage => $"{UI.KeyNames.Move} : te déplacer   •   Espace : lancer, face à l'eau";

        [SerializeField] private FishingZone _zone;

        [SerializeField, Tooltip("Horloge : certaines espèces ne mordent que le jour ou la nuit.")]
        private DayNightCycle _cycle;

        [SerializeField, Tooltip("Météo : certaines espèces ne mordent que sous la pluie, l'orage ou le brouillard ; la touche vient plus vite quand le temps se gâte.")]
        private WeatherSystem _weather;

        [SerializeField, Tooltip("Coins à bulles de chaque zone : la canne n'y gagne rien (ils serviront à l'épuisette).")]
        private FishingSpots[] _spots = new FishingSpots[0];

        private string _baitNotice;

        [SerializeField, Tooltip("Sac, aquarium et pièces du joueur. Sans lui, les prises ne sont pas conservées.")]
        private PlayerProgress _progress;

        [Header("Lancer")]
        [SerializeField, Tooltip("Le pêcheur : le lancer part de sa position, dans la direction où il regarde.")]
        private PlayerMovement _angler;

        [SerializeField, Tooltip("Carte : le bouchon doit tomber dans l'eau.")]
        private WorldMap _map;

        [SerializeField, Tooltip("Distance du lancer (min, max).")]
        private Vector2 _castDistance = new Vector2(2.5f, 4.5f);

        [SerializeField, Tooltip("Si le point visé est sur la terre, on cherche de l'eau jusqu'à cette distance.")]
        private float _castMaxDistance = 6f;

        [SerializeField, Min(0f), Tooltip("Imprécision latérale maximale du lancer.")]
        private float _castSpread = 1.2f;

        [Header("Attente de la touche (secondes)")]
        [SerializeField, Min(0f)] private float _minWaitSeconds = 1.5f;
        [SerializeField, Min(0f)] private float _maxWaitSeconds = 4f;

        [SerializeField, Min(0.1f), Tooltip("Durée du vol du bouchon pour un lancer de 4 cases (proportionnelle à la distance).")]
        private float _castFlightSeconds = 0.7f;

        [Header("Réactivité")]
        [SerializeField, Min(0.1f), Tooltip("Temps pour ferrer une fois que ça mord.")]
        private float _biteWindowSeconds = 1f;

        [SerializeField, Min(0.5f)] private float _resultSeconds = 2.5f;

        [SerializeField, Min(0.5f), Tooltip("Durée d'affichage de la carte de prise (Espace pour passer).")]
        private float _catchResultSeconds = 6f;

        private System.Random _random;
        private float _timer;
        private float _phaseDuration;
        private float _biteTime;
        private float _waited;
        private float[] _nibbles = new float[0];

        public event Action StateChanged;
        public event Action<QtePressResult> QtePressed;

        /// <summary>Le poisson titille l'appât (le bouchon tressaille) : numéro du titillement, à partir de 1.</summary>
        public event Action<int> Nibbled;
        /// <summary>Un poisson est attrapé : (poisson, nouvelle espèce ?, sac plein ?).</summary>
        public event Action<CaughtFish, bool, bool> FishCaught;

        /// <summary>Ancien record battu par la dernière prise (0 = pas de nouveau record).</summary>
        public float LastBeatenRecord { get; private set; }

        /// <summary>La dernière prise manquait-elle à l'aquarium (ni exposée, ni déjà dans le sac) ? Même repêchée, elle lui est destinée.</summary>
        public bool LastMissingFromAquarium { get; private set; }

        /// <summary>Une bouteille à la mer a été pêchée à la place d'un poisson : son message et les pièces trouvées dedans.</summary>
        public event Action<string, int> BottleFound;

        [SerializeField, Range(0f, 1f), Tooltip("Chance qu'une prise réussie soit une bouteille à la mer.")]
        private float _bottleChance = BottleMessage.Chance;

        [SerializeField, Tooltip("Poissons de légende : dans leur zone, une prise est parfois un fragment de leur artefact.")]
        private LegendFish[] _legends = new LegendFish[0];

        /// <summary>Un fragment d'artefact a été pêché à la place d'un poisson : (légende, fragments maintenant).</summary>
        public event Action<LegendFish, int> FragmentFound;

        public IReadOnlyList<LegendFish> Legends => _legends;

        private LegendSpot[] _legendSpots = new LegendSpot[0];

        /// <summary>La légende qui a mordu (null pour un poisson ordinaire).</summary>
        public LegendFish HookedLegend { get; private set; }

        /// <summary>Le remous légendaire de la région où l'on est, s'il est là.</summary>
        private LegendSpot ActiveLegendSpot
        {
            get
            {
                foreach (LegendSpot spot in _legendSpots)
                {
                    if (spot != null && spot.Active) return spot;
                }

                return null;
            }
        }

        /// <summary>La légende qui vit dans la zone actuelle (null s'il n'y en a pas).</summary>
        public LegendFish LegendOfZone
        {
            get
            {
                foreach (LegendFish legend in _legends)
                {
                    if (legend != null && legend.Zone == _zone) return legend;
                }

                return null;
            }
        }

        public FishingState State { get; private set; } = FishingState.Idle;
        /// <summary>Horloge du jeu (null sans cycle jour/nuit).</summary>
        public DayNightCycle Cycle => _cycle;
        /// <summary>La météo (null si la pêche n'en a pas).</summary>
        public WeatherSystem Forecast => _weather;

        public FishingZone Zone => _zone;

        /// <summary>Le joueur a changé de zone (voyage) : les espèces qui mordent ne sont plus les mêmes.</summary>
        public event Action ZoneChanged;

        /// <summary>Change la zone de pêche (après un voyage).</summary>
        public void SetZone(FishingZone zone)
        {
            _zone = zone;
            ZoneChanged?.Invoke();
        }

        /// <summary>Point où le bouchon est tombé (valide pendant la pêche).</summary>
        public Vector2 CastPoint { get; private set; }

        /// <summary>Titillements déjà faits pendant l'attente en cours.</summary>
        public int NibbleCount { get; private set; }
        public FishSpecies HookedSpecies { get; private set; }
        public float HookedSizeCm { get; private set; }
        public QteChallenge Challenge { get; private set; }
        public CatchLog CatchLog { get; } = new CatchLog();

        /// <summary>Les espèces longtemps cherchées finissent par mordre plus souvent (sauvegardé).</summary>
        public SearchPatience Patience { get; } = new SearchPatience();

        /// <summary>Appelé avant un lancer : s'il renvoie vrai, on ne lance pas (l'épuisette sort face à un coin à bulles).</summary>
        public System.Func<bool> BeforeCast;

        /// <summary>Cible de lancer en plus de l'eau (trou percé dans la glace) : renvoie le point visé, ou null.</summary>
        public System.Func<Vector2, Vector2, Vector2?> ExtraCastTarget;

        /// <summary>Appelé quand il n'y a pas d'eau devant soi ; vrai s'il a pris la main (sur la banquise : percer un trou).</summary>
        public System.Func<bool> NoWaterAhead;

        /// <summary>Affiche un message au repos (sans lancer).</summary>
        public void ShowIdleMessage(string text)
        {
            if (State == FishingState.Idle) StartPhase(FishingState.Idle, 0f, text);
        }
        public PlayerProgress Progress => _progress;

        /// <summary>Le poisson qui attend une décision quand le sac est plein.</summary>
        public CaughtFish PendingFish { get; private set; }
        /// <summary>Message du moment ; celui du départ est posé dans Awake (il lit le clavier, interdit avant).</summary>
        public string Message { get; private set; } = string.Empty;

        /// <summary>Avancement de la phase en cours, de 0 à 1 (attente, fenêtre de touche, résultat).</summary>
        public float PhaseProgress => _phaseDuration > 0f ? Mathf.Clamp01(1f - _timer / _phaseDuration) : 0f;

        private void Awake()
        {
            Message = IdleMessage;
            _random = new System.Random();
            _legendSpots = FindObjectsByType<LegendSpot>();
            if (_progress != null)
            {
                _progress.EnsureCreated();
            }
        }

        private void Update()
        {
            Tick(Time.deltaTime);

            // Menu ouvert (boutique…) : la pêche ne réagit pas aux touches.
            if (_angler != null && _angler.Locked)
            {
                return;
            }

            // L'arrivée sur Mahana : pas encore de canne (le conservateur la donne à l'aquarium).
            if (FishAndChill.Story.IntroScene.Playing)
            {
                return;
            }

            if (State == FishingState.BagFull && Time.unscaledTime < _chooseAt) return;

            if (State == FishingState.BagFull)
            {
                int slot = FishingInput.SlotPressedThisFrame();
                if (slot >= 0)
                {
                    ChooseReplace(slot);
                    return;
                }
            }

            if (FishingInput.ActionPressedThisFrame())
            {
                PressAction();
            }
        }

        /// <summary>Sac plein : relâche le poisson de la place <paramref name="slot"/> et garde le nouveau.</summary>
        public void ChooseReplace(int slot)
        {
            if (State != FishingState.BagFull || _progress == null || slot < 0 || slot >= _progress.Bag.Count)
            {
                return;
            }

            CaughtFish released = _progress.Bag.Replace(slot, PendingFish);
            string kept = PendingFish.IsEgg ? "l'oeuf de poisson" : PendingFish.Species.Definite();
            PendingFish = null;
            Finish(released.IsEgg
                ? $"Tu rends ton oeuf de poisson à l'eau et gardes {kept}."
                : $"Tu relâches {released.Species.Your()} ({FishDisplayScale.SizeText(released.SizeCm)}) et gardes {kept}.");
        }

        /// <summary>Sac plein : relâche le poisson qui vient d'être attrapé.</summary>
        public void ChooseRelease()
        {
            if (State != FishingState.BagFull)
            {
                return;
            }

            bool egg = PendingFish.IsEgg;
            string name = egg ? string.Empty : PendingFish.Species.Definite();
            PendingFish = null;
            Finish(egg ? "Tu rends l'oeuf de poisson à l'eau." : $"Tu relâches {name}. Bon vent !");
        }

        /// <summary>Fait avancer le temps. Public pour pouvoir piloter le prototype hors clavier.</summary>
        public void Tick(float deltaTime)
        {
            switch (State)
            {
                case FishingState.Casting:
                    if (CountDown(deltaTime))
                    {
                        // Le bouchon touche l'eau : l'attente commence, avec ses titillements.
                        _waited = 0f;
                        NibbleCount = 0;
                        StartPhase(FishingState.Waiting, _biteTime, "Patience… attends que ça morde vraiment."
                            + (_baitNotice != null ? "\n" + _baitNotice : string.Empty));
                    }

                    break;

                case FishingState.Waiting:
                    _waited += deltaTime;
                    while (NibbleCount < _nibbles.Length && _waited >= _nibbles[NibbleCount])
                    {
                        NibbleCount++;
                        Message = "Ça titille… pas encore !";
                        Nibbled?.Invoke(NibbleCount);
                    }

                    if (CountDown(deltaTime))
                    {
                        // Première pêche guidée : on laisse le temps de lire la pensée et de réagir.
                        StartPhase(FishingState.Bite, _biteWindowSeconds * (FishAndChill.Story.IntroQuest.Guiding(_progress) ? 2.5f : 1f), "Ça mord ! Le bouchon coule, ferre vite !");
                    }

                    break;

                case FishingState.Bite:
                    if (CountDown(deltaTime))
                    {
                        Finish(HookedLegend != null
                            ? $"Trop lent… {HookedLegend.Title} a lâché l'appât et replonge dans le remous."
                            : $"Trop lent… {HookedSpecies.Definite()} a lâché l'appât.");
                    }

                    break;

                case FishingState.Reeling:
                    if (LegendFight != null)
                    {
                        TickLegendFight(deltaTime);
                        break;
                    }

                    Challenge.Tick(deltaTime);
                    if (Challenge.Status == QteStatus.Failed)
                    {
                        Lose();
                    }

                    break;

                case FishingState.Result:
                    if (CountDown(deltaTime))
                    {
                        StartPhase(FishingState.Idle, 0f, IdleMessage);
                    }

                    break;
            }
        }

        /// <summary>L'unique bouton d'action. Public pour pouvoir piloter le prototype hors clavier.</summary>
        public void PressAction()
        {
            switch (State)
            {
                case FishingState.Idle:
                    if (ActionTaken()) break; // face aux bulles : l'épuisette sort à la place ; près d'une luciole, on l'attrape
                    Cast();
                    break;

                case FishingState.Casting:
                    break; // le bouchon est en l'air : on attend qu'il se pose

                case FishingState.Waiting:
                    Finish(NibbleCount > 0
                        ? "Trop tôt ! Il ne faisait que titiller l'appât…"
                        : "Trop tôt ! Tu as remonté ta ligne à vide.");
                    break;

                case FishingState.Bite:
                    if (HookedLegend != null)
                    {
                        StartLegendFight(HookedLegend);
                        break;
                    }

                    // Le matériel (canne, hameçon) rend le combat plus facile.
                    // La canne aide aussi à tenir la tension des gros poissons.
                    // Canne et hameçon : chacun a sa spécialité (tension, rushs, nerveux, fuyants).
                    GearEffects fightGear = GearEffects;
                    float tensionRate = fightGear.TensionFactor > 0f ? fightGear.TensionFactor : 1f;
                    QteDifficulty difficulty = fightGear.Apply(HookedSpecies.Difficulty);
                    // La grosse araignée élargit la zone de réussite (pas contre les légendes).
                    Pets.PetDefinition fightPet = _progress != null ? _progress.EquippedPet : null;
                    // La tortue ralentit le curseur.
                    if (fightPet != null && (fightPet.ZoneFactor > 1f || fightPet.CursorFactor < 1f) && difficulty != null)
                    {
                        difficulty = new QteDifficulty(difficulty.CursorSpeed * fightPet.CursorFactor, Pets.PetMath.ZoneWidth(difficulty.ZoneWidth, fightPet.ZoneFactor),
                            difficulty.RequiredHits, difficulty.MaxMisses);
                    }

                    // Première pêche guidée : jauge plus lente et zone verte plus large.
                    if (FishAndChill.Story.IntroQuest.Guiding(_progress) && difficulty != null)
                    {
                        difficulty = new QteDifficulty(difficulty.CursorSpeed * 0.75f, Mathf.Min(0.5f, difficulty.ZoneWidth * 1.5f), difficulty.RequiredHits, difficulty.MaxMisses + 2);
                    }

                    Challenge = new QteChallenge(difficulty, _random, HookedSpecies.FightStyle, tensionRate,
                        fightGear.NervousFactor > 0f ? fightGear.NervousFactor : 1f, fightGear.RushFactor > 0f ? fightGear.RushFactor : 1f,
                        fightGear.DriftFactor > 0f ? fightGear.DriftFactor : 1f);
                    StartPhase(FishingState.Reeling, 0f, FightHint(HookedSpecies.FightStyle));
                    break;

                case FishingState.Reeling:
                    ResolveQtePress();
                    break;

                case FishingState.Result:
                    // Permet de passer l'écran de résultat, sans effacer un appui fait par réflexe.
                    if (_phaseDuration - _timer > 0.5f)
                    {
                        StartPhase(FishingState.Idle, 0f, IdleMessage);
                    }

                    break;

                case FishingState.BagFull:
                    ChooseRelease();
                    break;
            }
        }

        /// <summary>Peut-on lancer d'ici ? Non à l'intérieur de la boutique.</summary>
        /// <summary>Effets du matériel du joueur (aucun si la pêche n'est pas reliée à une partie).</summary>
        private GearEffects GearEffects => _progress != null ? _progress.GearEffects : GearEffects.None;

        /// <summary>Ce point est-il dans l'eau (selon la côte dessinée) ? Sert à garder le poisson hors du sable.</summary>
        public bool IsWater(Vector2 point) => _map == null || _map.IsWater(point);

        /// <summary>Pas de pêche à l'intérieur d'un bâtiment (boutique, aquarium).</summary>
        public bool CanFishHere => InteriorBuilding.Occupied == null;

        private void Cast()
        {
            // Dans la boutique, Espace ne fait rien : pas de lancer, pas de message.
            if (!CanFishHere)
            {
                return;
            }

            if (_zone == null)
            {
                Finish("Aucune zone de pêche n'est assignée au FishingController.");
                return;
            }

            if (!TryFindCastPoint(out Vector2 castPoint))
            {
                if (NoWaterAhead != null && NoWaterAhead()) return;
                StartPhase(FishingState.Idle, 0f, $"Pas d'eau devant toi : tourne-toi vers l'eau ({UI.KeyNames.Move}) puis relance.");
                return;
            }

            CastPoint = castPoint;
            HookedLegend = null;
            LegendSpot legendSpot = ActiveLegendSpot;
            if (legendSpot != null && legendSpot.Contains(castPoint) && legendSpot.Legend.Species != null)
            {
                CastIntoLegendSpot(legendSpot.Legend);
                return;
            }

            // L'appât attire plus souvent les espèces rares et fait mordre plus vite.
            GearEffects gear = GearEffects;
            float hour = _cycle != null ? _cycle.Hour : 12f;
            // L'appât accroché attire ses espèces favorites (et selon lui les rares, ou celles de nuit).
            Bait bait = _progress != null ? _progress.EquippedBait : null;
            bool night = hour >= 20f || hour < 6f;
            World.Weather weather = _weather != null ? _weather.Current : World.Weather.Clear;
            // L'animal qui accompagne le joueur : le perroquet repère les rares, le chat fait mordre plus vite.
            Pets.PetDefinition pet = _progress != null ? _progress.EquippedPet : null;
            // La chauve-souris et le kakapo la nuit, le colibri le jour, l'escargot sous la pluie.
            float petRare = pet != null ? Pets.PetMath.RareBoost(pet.RareMultiplier, pet.NightRareMultiplier, pet.RainRareMultiplier, pet.DayRareMultiplier, night, Pets.PetMath.IsRain(weather)) : 1f;
            float petNew = pet != null ? pet.NewSpeciesMultiplier : 1f;   // l'axolotl : les espèces jamais pêchées
            // Le leurre et l'hameçon : peu communes et rares exigent leur type de leurre, épiques et légendaires aussi leur hameçon.
            Gear.LureType lure = bait != null ? bait.LureType : Gear.LureType.Natural;
            Gear.HookType hook = _progress != null ? (Gear.HookType)_progress.Gear.Level(Gear.GearCategory.Hook) : Gear.HookType.Small;
            bool starter = bait != null && _progress.BaitCatalog != null && bait == _progress.BaitCatalog.Default;
            bool Fits(FishSpecies s) => (bait != null && bait.Universal) || Gear.LureRules.Allows(s.Rarity, lure, hook, bait != null && bait.LabBait ? null : s.Lures, s.Hooks, starter);
            // Ce qui se ramasse à l'épuisette ne mord jamais à la canne.
            bool CanBite(FishSpecies s) => s.Method == CatchMethod.Rod && Fits(s) && DayCycleMath.IsActive(s.ActiveTime, hour) && WeatherMath.Allows(s.Weather, weather);
            HookedSpecies = _zone.PickSpecies(_random, species =>
                CanBite(species)
                    ? gear.RarityMultiplier(species.Rarity)
                        * (bait != null ? bait.Multiplier(species, night) : 1f)
                        * Pets.PetMath.RarityFactor(species.Rarity, petRare)
                        * Pets.PetMath.NewSpeciesFactor(petNew > 1f && NeverCaught(species.Id), petNew)
                        * (NeverCaught(species.Id) ? Patience.Factor(species.Id) : 1f)
                        * FishAndChill.Story.IntroQuest.BiteFactor(species, _progress)
                    : 0f);
            if (HookedSpecies == null)
            {
                HookedSpecies = _zone.PickSpecies(_random, species => species.Method != CatchMethod.Rod || !Fits(species) ? 0f : gear.RarityMultiplier(species.Rarity));
            }
            if (HookedSpecies == null)
            {
                Finish($"Rien à pêcher dans la zone « {_zone.DisplayName} ».");
                return;
            }

            // Bouteille ou fragment : tiré dès le lancer, et c'est un poisson commun qui se débat au bout de la ligne
            // (sa silhouette et son combat), pour ne pas faire croire à une prise rare.
            _surprise = RollSurprise();
            if (_surprise != Surprise.None)
            {
                FishSpecies common = _zone.PickSpecies(_random, s => s.Method == CatchMethod.Rod && s.Rarity == Rarity.Common && s.BodyShape == BodyShape.Fish ? 1f : 0f)
                    ?? _zone.PickSpecies(_random, s => s.Method == CatchMethod.Rod && s.Rarity == Rarity.Common ? 1f : 0f);
                if (common != null) HookedSpecies = common;
            }

            // Les espèces jamais pêchées qui auraient pu mordre et ne l'ont pas fait : leur tour finit par venir.
            foreach (var entry in _zone.Species)
            {
                FishSpecies s = entry.Species;
                if (s != null && s != HookedSpecies && CanBite(s) && NeverCaught(s.Id)) Patience.Miss(s.Id);
            }

            Vector2 range = HookedSpecies.SizeRangeCm;
            // Le crocodile fait pencher la taille vers les gros poissons.
            HookedSizeCm = Mathf.Lerp(range.x, range.y, Pets.PetMath.SizeRoll((float)_random.NextDouble(), pet != null ? pet.SizeBias : 1f));
            float wait = Mathf.Lerp(_minWaitSeconds, Mathf.Max(_minWaitSeconds, _maxWaitSeconds), (float)_random.NextDouble())
                * gear.BiteWaitFactor * (bait != null ? bait.BiteWaitFactor : 1f)
                * WeatherMath.BiteWaitFactor(weather) * (pet != null ? pet.BiteWaitFactor : 1f);

            // Une utilisation de l'appât part à chaque lancer ; le dernier parti, on revient à l'appât de départ.
            _baitNotice = null;
            if (bait != null && !bait.Unlimited && _progress.BaitCatalog != null && _progress.BaitCatalog.Default != null
                && _progress.Baits.ConsumeEquipped(_progress.BaitCatalog.Default.Id))
            {
                _baitNotice = $"C'était ton dernier appât « {bait.DisplayName} » : retour à « {_progress.BaitCatalog.Default.DisplayName} ».";
            }

            // 1 à 3 titillements avant la vraie touche : l'attente s'allonge au besoin pour les espacer.
            _biteTime = Mathf.Max(wait, NibblePlanner.MinimumWait(1) + 0.2f);
            _nibbles = NibblePlanner.Plan(_random, _biteTime);

            // Le bouchon vole d'abord jusqu'à l'eau : plus le lancer est long, plus le vol dure.
            Vector2 origin = _angler != null ? (Vector2)_angler.transform.position : (Vector2)transform.position;
            float flight = _castFlightSeconds * Mathf.Clamp(Vector2.Distance(origin, castPoint) / 4f, 0.7f, 1.4f);
            StartPhase(FishingState.Casting, flight, "Lancer !");
        }

        /// <summary>
        /// Le bouchon tombe dans le remous légendaire : c'est la légende qui mordra, après une longue attente et quelques
        /// titillements. L'appât n'est pas consommé (la légende ne s'y intéresse pas).
        /// </summary>
        private void CastIntoLegendSpot(LegendFish legend)
        {
            _surprise = Surprise.None;
            HookedLegend = legend;
            HookedSpecies = legend.Species;
            HookedSizeCm = legend.SizeCm;
            _baitNotice = $"Le remous bouillonne… {legend.Title} tourne sous ton bouchon.";
            _biteTime = Mathf.Lerp(5f, 8f, (float)_random.NextDouble());
            _nibbles = NibblePlanner.Plan(_random, _biteTime);
            Vector2 origin = _angler != null ? (Vector2)_angler.transform.position : (Vector2)transform.position;
            float flight = _castFlightSeconds * Mathf.Clamp(Vector2.Distance(origin, CastPoint) / 4f, 0.7f, 1.4f);
            StartPhase(FishingState.Casting, flight, "Lancer dans le remous légendaire !");
        }

        /// <summary>Les coins à bulles de la zone où l'on est (pour l'épuisette, à venir).</summary>
        private FishingSpots CurrentSpots
        {
            get
            {
                int region = _map != null ? _map.CurrentRegion : 0;
                foreach (FishingSpots spots in _spots)
                {
                    if (spots != null && spots.Region == region) return spots;
                }

                return null;
            }
        }

        private bool TryFindCastPoint(out Vector2 castPoint)
        {
            Vector2 origin = _angler != null ? (Vector2)_angler.transform.position : (Vector2)transform.position;
            Vector2 facing = _angler != null ? _angler.Facing : Vector2.up;

            // Un trou percé dans la glace, devant soi : le lancer y va tout droit.
            Vector2? hole = ExtraCastTarget?.Invoke(origin, facing);
            if (hole.HasValue)
            {
                castPoint = hole.Value;
                return true;
            }

            // Face au remous légendaire à portée : le lancer y va tout seul.
            LegendSpot legendSpot = ActiveLegendSpot;
            if (legendSpot != null)
            {
                int aimed = FishingSpotRules.Assist(origin, facing, new[] { legendSpot.Center }, 1.5f, _castMaxDistance + GearEffects.CastBonus);
                if (aimed >= 0)
                {
                    Vector2 jitter = new Vector2((float)_random.NextDouble() - 0.5f, (float)_random.NextDouble() - 0.5f) * 0.6f;
                    castPoint = legendSpot.Center + jitter;
                    return true;
                }
            }

            // Une canne longue lance plus loin.
            float reach = GearEffects.CastBonus;
            float desired = Mathf.Lerp(_castDistance.x, _castDistance.y + reach, (float)_random.NextDouble());
            float side = Mathf.Lerp(-_castSpread, _castSpread, (float)_random.NextDouble());
            Func<Vector2, bool> isWater = _map != null ? _map.IsWater : (Func<Vector2, bool>)(_ => true);

            Vector2? point = CastTargeting.FindCastPoint(origin, facing, desired, Mathf.Max(desired, _castMaxDistance + reach), side, isWater);
            castPoint = point ?? origin;
            return point.HasValue;
        }

        private void ResolveQtePress()
        {
            if (LegendFight != null)
            {
                QtePressResult pressed = LegendFight.Press();
                if (pressed != QtePressResult.Ignored)
                {
                    QtePressed?.Invoke(pressed);
                }

                AfterLegendStep();
                return;
            }

            QtePressResult result = Challenge.Press();
            QtePressed?.Invoke(result);

            if (Challenge.Status == QteStatus.Succeeded)
            {
                Catch();
            }
            else if (Challenge.Status == QteStatus.Failed)
            {
                Lose();
            }
        }

        // ---------- Combat d'une légende ----------

        /// <summary>Le combat de légende en cours (null pour un poisson ordinaire).</summary>
        public LegendFight LegendFight { get; private set; }

        /// <summary>Une nouvelle phase du combat de légende commence (numéro à partir de 0).</summary>
        public event Action<int> LegendPhaseStarted;

        /// <summary>Une légende a été sortie de l'eau : (légende, pièces gagnées).</summary>
        public event Action<LegendFish, int> LegendBeaten;

        private int _shownPhase;

        private void StartLegendFight(LegendFish legend)
        {
            GearEffects gear = GearEffects;
            float tension = gear.TensionFactor > 0f ? gear.TensionFactor : 1f;
            float nervous = gear.NervousFactor > 0f ? gear.NervousFactor : 1f;
            float rush = gear.RushFactor > 0f ? gear.RushFactor : 1f;
            float drift = gear.DriftFactor > 0f ? gear.DriftFactor : 1f;
            IReadOnlyList<LegendPhase> phases = legend.Phases != null && legend.Phases.Count > 0
                ? legend.Phases
                : new[] { new LegendPhase(legend.Species.FightStyle, legend.Species.Difficulty, "Il se débat !") };
            LegendFight = new LegendFight(phases, phase => new QteChallenge(gear.Apply(phase.Difficulty), _random, phase.Style, tension, nervous, rush, drift));
            if (legend.Rig != null) LegendFight.Hold(LegendSurgeMath.Seconds);
            Challenge = LegendFight.Challenge;
            _shownPhase = 0;
            StartPhase(FishingState.Reeling, 0f, $"{legend.Title} est {legend.Agree("ferré")} ! {phases[0].Cry}");
            LegendPhaseStarted?.Invoke(0);
        }

        private void TickLegendFight(float deltaTime)
        {
            LegendFight.Tick(deltaTime);
            AfterLegendStep();
        }

        /// <summary>Après chaque instant du combat : nouvelle phase annoncée, victoire ou fuite.</summary>
        private void AfterLegendStep()
        {
            Challenge = LegendFight.Challenge;
            if (LegendFight.Phase != _shownPhase)
            {
                _shownPhase = LegendFight.Phase;
                if (HookedLegend != null && HookedLegend.Rig != null) LegendFight.Hold(LegendSurgeMath.Seconds);
                Message = $"Phase {_shownPhase + 1} / {LegendFight.PhaseCount} : {LegendFight.CurrentPhase.Cry}";
                LegendPhaseStarted?.Invoke(_shownPhase);
                StateChanged?.Invoke();
            }

            if (LegendFight.Status == QteStatus.Succeeded)
            {
                BeatLegend();
            }
            else if (LegendFight.Status == QteStatus.Failed)
            {
                LoseLegend();
            }
        }

        private void BeatLegend()
        {
            LegendFish legend = HookedLegend;
            LegendFight = null;
            int coins = legend.RewardCoins;
            if (_progress != null)
            {
                _progress.Legends.Beat(legend.Id);
                _progress.Wallet.Add(coins);
            }

            StartPhase(FishingState.Result, _catchResultSeconds * 1.5f,
                $"{legend.Title} est {legend.Agree("sorti")} de l'eau ! {legend.SizeCm:0} cm — la légende de « {legend.Zone?.DisplayName} » est vaincue. +{coins} pièces");
            LegendBeaten?.Invoke(legend, coins);
        }

        private void LoseLegend()
        {
            LegendFish legend = HookedLegend;
            QteFailReason reason = LegendFight.FailReason;
            int phase = LegendFight.Phase;
            LegendFight = null;
            Finish(reason == QteFailReason.LineBroke
                ? $"Crac ! {legend.Title} a cassé la ligne (phase {phase + 1}). {legend.He()} retourne dans le remous… retente ta chance !"
                : $"{legend.Title} s'est {legend.Agree("dégagé")} (phase {phase + 1}). {legend.He()} tourne encore dans le remous : retente ta chance !");
        }

        /// <summary>Pour les essais hors jeu : gagne la phase en cours du combat de légende d'un coup.</summary>
        public void DebugWinLegendPhase()
        {
            if (LegendFight == null)
            {
                return;
            }

            int phase = LegendFight.Phase;
            for (int i = 0; i < 50 && LegendFight != null && LegendFight.Phase == phase && LegendFight.Status == QteStatus.InProgress; i++)
            {
                LegendFight.Challenge.Gauge.MoveZone(LegendFight.Challenge.Gauge.Position);
                ResolveQtePress();
            }
        }

        private void Lose()
        {
            // Le poulpe rattrape parfois le poisson qui s'échappe (fil détendu seulement).
            Pets.PetDefinition pet = _progress != null ? _progress.EquippedPet : null;
            if (pet != null && Pets.PetMath.SavesEscape(_random.NextDouble(), pet.EscapeSaveChance, Challenge.FailReason == QteFailReason.LineBroke, HookedLegend != null))
            {
                _savedByPet = true;
                Catch();
                _savedByPet = false;
                return;
            }

            string name = HookedSpecies.CommonName.ToLowerInvariant();
            Finish(Challenge.FailReason == QteFailReason.LineBroke
                ? $"Crac ! La ligne a cassé : trop de tension, ta prise ({name}) est repartie."
                : $"Le fil s'est détendu… ta prise ({name}) s'est échappée !");
        }

        /// <summary>Conseil affiché au début du combat, selon la façon dont le poisson se bat.</summary>
        public static string FightHint(FightStyle style)
        {
            switch (style)
            {
                case FightStyle.Nervous: return "Il est nerveux : le curseur s'emballe, garde ton calme !";
                case FightStyle.Drifting: return "Il file sur le côté : suis la zone verte qui glisse !";
                case FightStyle.Rusher: return "Attention aux rushs : quand la jauge clignote, la zone va sauter !";
                case FightStyle.Heavy: return "Il est lourd : ferre souvent pour garder la tension basse !";
                default: return "Appuie quand le curseur est dans la zone verte !";
            }
        }

        /// <summary>Ce qui remonte au bout de la ligne quand ce n'est pas un poisson.</summary>
        private enum Surprise
        {
            None,
            Bottle,
            Fragment,
            Egg,
        }

        /// <summary>Chance qu'un oeuf de poisson remonte au bout de la ligne (pour le petit aquarium de la maison).</summary>
        public const float EggChance = 0.035f;

        /// <summary>Un oeuf peut-il remonter ? Seulement maison ouverte, et s'il n'y en a ni dans le sac ni dans le petit aquarium.</summary>
        private bool CanFindEgg()
        {
            if (_zone == null || !FishAndChill.Story.IntroQuest.HouseKeyGiven) return false;
            if (_progress.HomeTank.HasEgg) return false;
            foreach (CaughtFish carried in _progress.Bag.Fish)
            {
                if (carried.IsEgg) return false;
            }

            return true;
        }

        private Surprise _surprise;

        /// <summary>Au lancer : une bouteille à la mer, ou dans la zone d'une légende un fragment de son artefact ?</summary>
        private Surprise RollSurprise()
        {
            if (_progress == null || FishAndChill.Story.IntroQuest.Guiding(_progress)) return Surprise.None;   // la première prise est un vrai poisson
            Pets.PetDefinition pet = _progress.EquippedPet;
            float more = pet != null ? pet.SurpriseFactor : 1f;   // le toucan repère bouteilles et fragments
            if (_random.NextDouble() < _bottleChance * more) return Surprise.Bottle;
            if (CanFindEgg() && _random.NextDouble() < EggChance) return Surprise.Egg;
            // Pas de fragment d'artefact avant la fin de la quête « Introduction ».
            LegendFish legend = FishAndChill.Story.IntroQuest.Active ? null : LegendOfZone;
            return legend != null && FragmentRules.ShouldDrop(_random, Mathf.Min(1f, legend.FragmentChance * more),_progress.Legends.CanFindMore(legend.Id, legend.FragmentCount))
                ? Surprise.Fragment
                : Surprise.None;
        }

        private void Catch()
        {
            Surprise surprise = _surprise;
            _surprise = Surprise.None;
            if (surprise == Surprise.Bottle)
            {
                FindBottle();
                return;
            }

            if (surprise == Surprise.Egg)
            {
                FindEgg();
                return;
            }

            // Le fragment tiré au lancer, s'il en reste encore à trouver.
            LegendFish legend = LegendOfZone;
            if (surprise == Surprise.Fragment && legend != null && _progress.Legends.CanFindMore(legend.Id, legend.FragmentCount))
            {
                FindFragment(legend);
                return;
            }

            FishSpecies species = HookedSpecies;
            var fish = new CaughtFish(species, HookedSizeCm);
            LastBeatenRecord = CatchLog.WouldBeRecord(species.Id, HookedSizeCm) ? CatchLog.BestSizeOf(species.Id) : 0f;
            bool isNew = NeverCaught(species.Id);   // la toute première prise, quoi que devienne le poisson ensuite
            Patience.Found(species.Id);
            CatchLog.Register(species.Id, HookedSizeCm);
            FishAndChill.Story.IntroQuest.Caught(species, _progress);
            LastMissingFromAquarium = IsMissingFromAquarium(species.Id);
            string header = $"{species.CommonName} ({species.Rarity.DisplayName()}) — {HookedSizeCm:0} cm";

            if (_progress != null && !_progress.Bag.TryAdd(fish))
            {
                // Sac plein : on attend que le joueur choisisse quoi relâcher (pas de délai).
                PendingFish = fish;
                StartPhase(FishingState.BagFull, 0f, $"{header}\nSac plein ! 1 à {_progress.Bag.Capacity} : relâcher cette prise du sac   •   Espace : relâcher le nouveau");
                FishCaught?.Invoke(fish, isNew, true);
                return;
            }

            string detail = isNew
                ? "Nouvelle espèce ! Garde-la pour l'aquarium."
                : LastMissingFromAquarium ? "Cette espèce manque encore à l'aquarium : garde-la !"
                : $"Doublon : le marchand te l'achètera {FishShop.PriceOf(fish, _progress != null ? _progress.SellFactor : 1f)} pièces.";

            if (_savedByPet) detail = $"Ton compagnon l'a rattrapée de justesse !\n{detail}";
            StartPhase(FishingState.Result, _catchResultSeconds, $"{header}\n{detail}");
            FishCaught?.Invoke(fish, isNew, false);
        }

        /// <summary>Une bestiole de l'épuisette attend une place dans le sac plein : sa carte reste à gauche pendant le choix.</summary>
        public event Action<CritterCatch> CritterOffered;

        /// <summary>Avant cet instant, les appuis ne comptent pas (ceux de la remontée de l'épuisette).</summary>
        private float _chooseAt;

        /// <summary>Sac plein : comme pour un poisson, on choisit quoi relâcher pour garder cette bestiole.</summary>
        public void OfferCritter(CritterCatch caught)
        {
            PendingFish = caught.Critter;
            _chooseAt = Time.unscaledTime + 0.5f;
            StartPhase(FishingState.BagFull, 0f, "Sac plein !");
            CritterOffered?.Invoke(caught);
        }

        /// <summary>L'appui sert-il à autre chose qu'à lancer ? Chaque abonné à <see cref="BeforeCast"/> est consulté.</summary>
        private bool ActionTaken()
        {
            if (BeforeCast == null) return false;
            foreach (Delegate other in BeforeCast.GetInvocationList())
            {
                if (((Func<bool>)other)()) return true;
            }

            return false;
        }

        /// <summary>Un oeuf de poisson est remonté : (oeuf, gardé dans le sac ?).</summary>
        public event Action<CaughtFish, bool> EggFound;

        /// <summary>Ce n'était pas un poisson : un oeuf de poisson, à mettre au chaud dans le petit aquarium de la maison.</summary>
        private void FindEgg()
        {
            CaughtFish egg = CaughtFish.Egg(_zone.Id);
            if (!_progress.Bag.TryAdd(egg))
            {
                // Sac plein : comme pour un poisson, on choisit quoi relâcher pour le garder.
                PendingFish = egg;
                StartPhase(FishingState.BagFull, 0f, $"Un oeuf de poisson !\nSac plein ! 1 à {_progress.Bag.Capacity} : relâcher cette prise du sac   •   Espace : rendre l'oeuf à l'eau");
                EggFound?.Invoke(egg, false);
                return;
            }

            StartPhase(FishingState.Result, _catchResultSeconds, "Un oeuf de poisson ! Il faudrait le mettre à l'abri, dans ton petit aquarium.");
            EggFound?.Invoke(egg, true);
        }

        /// <summary>Ce n'était pas un poisson : une bouteille à la mer, avec un message et quelques pièces.</summary>
        private void FindBottle()
        {
            int coins = BottleMessage.Coins(_random);
            _progress.Wallet.Add(coins);
            var species = new System.Collections.Generic.List<FishSpecies>();
            if (_zone != null)
            {
                foreach (FishingZone.SpeciesEntry entry in _zone.Species)
                {
                    if (entry.Species != null) species.Add(entry.Species);
                }
            }

            string Favorite(FishSpecies s)
            {
                List<Gear.Bait> suited = _progress.BaitCatalog != null ? _progress.BaitCatalog.For(s) : null;
                return suited != null && suited.Count > 0 ? Gear.LureRules.To(suited[0].DisplayName) : null;
            }

            // Pelle en poche, une bouteille sur trois roule la carte au trésor de la zone (tant qu'elle n'est pas trouvée).
            string zoneId = _zone != null ? _zone.Id : null;
            if (_progress.Treasures.CanFindMap(zoneId) && _random.NextDouble() < TreasureRules.MapChanceInBottle && _progress.Treasures.FindMap(zoneId))
            {
                StartPhase(FishingState.Result, _catchResultSeconds * 1.5f, $"Une bouteille à la mer, et dedans une carte au trésor ! +{coins} pièces");
                TreasureMapFound?.Invoke(zoneId, coins);
                return;
            }

            string message = BottleMessage.Write(species, CatchLog, Favorite, _random);
            StartPhase(FishingState.Result, _catchResultSeconds, $"Une bouteille à la mer ! +{coins} pièces");
            BottleFound?.Invoke(message, coins);
        }

        /// <summary>La bouteille contenait la carte au trésor de la zone : (zone, pièces trouvées avec).</summary>
        public event Action<string, int> TreasureMapFound;

        /// <summary>Un coffre vient d'être déterré : (place du trésor dans la collection).</summary>
        public event Action<int> TreasureDugUp;

        /// <summary>Le coffre est sorti de terre : la carte du trésor s'affiche comme une prise.</summary>
        public void AnnounceTreasure(int index)
        {
            if (index < 0) return;
            int found = _progress != null ? _progress.Treasures.DugCount : 0;
            StartPhase(FishingState.Result, _catchResultSeconds * 1.5f, $"Trésor trouvé : {TreasureLore.At(index).Name} ! ({found} / {TreasureLore.Count})");
            TreasureDugUp?.Invoke(index);
        }

        /// <summary>Ce n'était pas un poisson : un fragment de l'artefact de la légende de la zone.</summary>
        private void FindFragment(LegendFish legend)
        {
            int count = _progress.Legends.AddFragment(legend.Id, legend.FragmentCount);
            string text = count >= legend.FragmentCount
                ? $"Le dernier fragment ! Va assembler l'artefact « {legend.ArtifactName} » sur le socle du laboratoire."
                : $"Un fragment de l'artefact « {legend.ArtifactName} » ! ({count} / {legend.FragmentCount})";
            StartPhase(FishingState.Result, _catchResultSeconds, text);
            FragmentFound?.Invoke(legend, count);
        }

        /// <summary>Pour les essais hors jeu : fait comme si la prochaine prise était un fragment.</summary>
        public void DebugFindFragment()
        {
            LegendFish legend = LegendOfZone;
            if (_progress != null && legend != null && _progress.Legends.CanFindMore(legend.Id, legend.FragmentCount))
            {
                FindFragment(legend);
            }
        }

        /// <summary>Le poulpe vient de rattraper la prise : la carte le dit.</summary>
        private bool _savedByPet;

        /// <summary>Une espèce jamais pêchée : ni dans l'aquarium, ni dans le carnet de prises.</summary>
        private bool NeverCaught(string speciesId) =>
            (_progress == null || !_progress.Aquarium.Contains(speciesId)) && CatchLog.CountOf(speciesId) == 0;

        /// <summary>Pas encore dans l'aquarium, ni déjà dans le sac pour y aller.</summary>
        private bool IsMissingFromAquarium(string speciesId)
        {
            if (_progress == null)
            {
                return CatchLog.CountOf(speciesId) == 1;
            }

            if (_progress.Aquarium.Contains(speciesId))
            {
                return false;
            }

            foreach (CaughtFish carried in _progress.Bag.Fish)
            {
                if (carried.SpeciesId == speciesId)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Affiche un message dans le bandeau de la pêche seulement quand la ligne n'est pas à l'eau.
        /// Faux si une pêche est en cours.
        /// </summary>
        public bool ShowNote(string message, float seconds)
        {
            if (State != FishingState.Idle && State != FishingState.Result)
            {
                return false;
            }

            StartPhase(FishingState.Result, Mathf.Max(1f, seconds), message);
            return true;
        }

        private void Finish(string message)
        {
            StartPhase(FishingState.Result, _resultSeconds, message);
        }

        private void StartPhase(FishingState state, float duration, string message)
        {
            State = state;
            _phaseDuration = duration;
            _timer = duration;
            Message = message;
            StateChanged?.Invoke();
        }

        private bool CountDown(float deltaTime)
        {
            _timer -= deltaTime;
            return _timer <= 0f;
        }
    }
}
