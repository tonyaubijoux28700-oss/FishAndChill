using System.Collections.Generic;
using System.IO;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Save
{
    /// <summary>
    /// Sauvegarde automatique de la partie : chargée au démarrage, réécrite une seconde après chaque changement
    /// (prise, dépôt, vente, achat…) et en quittant. Fichier JSON dans le dossier de données du jeu
    /// (<see cref="Application.persistentDataPath"/>), écrit d'abord dans un fichier temporaire pour ne jamais
    /// laisser une sauvegarde à moitié écrite.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class SaveManager : MonoBehaviour
    {
        public const string FileName = "sauvegarde.json";

        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private FishingController _fishing;
        [SerializeField] private ZoneTravel _travel;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private WeatherSystem _weather;

        [SerializeField, Tooltip("Zones dont les espèces peuvent figurer dans la sauvegarde.")]
        private FishingZone[] _zones = new FishingZone[0];

        [SerializeField, Min(0.1f), Tooltip("Délai avant d'écrire après un changement (regroupe les changements rapprochés).")]
        private float _saveDelay = 1f;

        private readonly Dictionary<string, FishSpecies> _species = new Dictionary<string, FishSpecies>();

        /// <summary>Une zone par son identifiant (null si inconnue).</summary>
        public FishingZone FindZone(string id)
        {
            foreach (FishingZone zone in _zones)
            {
                if (zone != null && zone.Id == id) return zone;
            }

            return null;
        }

        /// <summary>Une espèce de la canne par son identifiant (null si inconnue).</summary>
        public FishSpecies FindSpecies(string id) => id != null && _species.TryGetValue(id, out FishSpecies species) ? species : null;
        private bool _dirty;
        private bool _loading;
        private float _timer;

        /// <summary>
        /// Emplacement choisi sur l'écran titre (0 à 2), -1 tant qu'aucun n'est choisi : la scène démarre alors sur
        /// l'écran titre, sans charger ni écrire de sauvegarde. Garde sa valeur quand la scène est rechargée.
        /// </summary>
        public static int ActiveSlot { get; private set; } = -1;

        /// <summary>Chemin complet du fichier de sauvegarde de l'emplacement actif.</summary>
        public static string SavePath => PathFor(ActiveSlot);

        /// <summary>Chemin du fichier d'un emplacement.</summary>
        public static string PathFor(int slot) => Path.Combine(Application.persistentDataPath, SaveSlots.FileName(slot));

        /// <summary>Une partie est-elle en cours (emplacement choisi) ?</summary>
        public static bool InGame => ActiveSlot >= 0;

        private float _playSeconds;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            ActiveSlot = -1; // le rechargement du domaine est désactivé en éditeur
            PendingLook = null;
        }

        /// <summary>Apparence choisie à la création du personnage, appliquée à la nouvelle partie après le rechargement.</summary>
        public static CharacterLook PendingLook { get; set; }

        /// <summary>Prénom et apparence du pêcheur de la partie en cours.</summary>
        public CharacterLook Look { get; private set; } = new CharacterLook();

        /// <summary>Lit un emplacement sans le charger (écran titre) ; null s'il est vide ou illisible.</summary>
        public static SaveData Peek(int slot)
        {
            string path = PathFor(slot);
            try
            {
                return File.Exists(path) ? SaveSerializer.FromJson(File.ReadAllText(path)) : null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        /// <summary>Efface un emplacement.</summary>
        public static void DeleteSlot(int slot)
        {
            try
            {
                if (File.Exists(PathFor(slot)))
                {
                    File.Delete(PathFor(slot));
                }
            }
            catch (IOException exception)
            {
                Debug.LogWarning($"[FishAndChill] Sauvegarde impossible à effacer : {exception.Message}");
            }
        }

        /// <summary>Lance la partie de cet emplacement (reprise, ou nouvelle partie s'il est vide) : recharge la scène.</summary>
        public void PlaySlot(int slot)
        {
            ActiveSlot = Mathf.Clamp(slot, 0, SaveSlots.Count - 1);
            Reload();
        }

        /// <summary>Sauvegarde, puis revient à l'écran titre.</summary>
        public void ReturnToTitle()
        {
            if (InGame)
            {
                Save();
            }

            ActiveSlot = -1;
            Reload();
        }

        private void Reload()
        {
            _dirty = false;
            enabled = false;
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.path);
        }

        /// <summary>La partie a été reprise depuis une sauvegarde.</summary>
        public bool Loaded { get; private set; }

        /// <summary>Zone enregistrée dans la sauvegarde (null si aucune) : ZoneTravel y ramène le joueur au démarrage.</summary>
        public string SavedZone { get; private set; }

        private void Awake()
        {
            if (_progress == null)
            {
                enabled = false;
                return;
            }

            foreach (FishingZone zone in _zones)
            {
                if (zone == null)
                {
                    continue;
                }

                foreach (FishingZone.SpeciesEntry entry in zone.Species)
                {
                    if (entry.Species != null)
                    {
                        _species[entry.Species.Id] = entry.Species;
                    }
                }

                AddNetSpecies(zone);   // une bestiole peut attendre dans le sac
            }

            World.CaveBuilding cave = FindAnyObjectByType<World.CaveBuilding>(FindObjectsInactive.Include);
            if (cave != null) AddNetSpecies(cave.Zone);

            _progress.EnsureCreated();
            if (!InGame)
            {
                // Écran titre : rien n'est chargé ni écrit tant qu'un emplacement n'est pas choisi.
                enabled = false;
                return;
            }

            // Partie lancée : la sauvegarde automatique tourne toujours, même si le composant de la scène est arrivé
            // éteint (l'écran titre l'éteint ; dans l'éditeur, sans rechargement de domaine, cet état pouvait rester
            // collé à la scène et plus aucune partie ne s'enregistrait toute seule).
            enabled = true;
            Load();
            _progress.Changed += MarkDirty;
            _progress.HomeTank.Changed += MarkDirty;
            UI.QuestTracker.Changed += MarkDirty;
            Villagers.VillagerMemory.Changed += MarkDirty;
            if (!Loaded)
            {
                Look = CharacterOptions.Sanitize(PendingLook);
                MarkDirty(); // emplacement vide : la nouvelle partie l'occupe tout de suite
            }

            PendingLook = null;
            PlayerAnimator player = FindAnyObjectByType<PlayerAnimator>();
            if (player != null)
            {
                player.SetLook(Look);
            }

            if (_fishing != null)
            {
                _fishing.CatchLog.Changed += MarkDirty;
            }

            if (_travel != null)
            {
                _travel.Traveled += MarkDirty;
            }
        }

        private void OnDestroy()
        {
            UI.QuestTracker.Changed -= MarkDirty;
            Villagers.VillagerMemory.Changed -= MarkDirty;
            if (_progress != null)
            {
                _progress.Changed -= MarkDirty;
            }

            if (_fishing != null)
            {
                _fishing.CatchLog.Changed -= MarkDirty;
            }

            if (_travel != null)
            {
                _travel.Traveled -= MarkDirty;
            }
        }

        private void Update()
        {
            if (Time.timeScale > 0f)
            {
                _playSeconds += Time.unscaledDeltaTime;
            }

            if (!_dirty)
            {
                return;
            }

            _timer -= Time.unscaledDeltaTime;
            if (_timer <= 0f)
            {
                Save();
            }
        }

        private void OnApplicationQuit()
        {
            if (InGame && enabled)
            {
                Save();
            }
        }

        private void MarkDirty()
        {
            if (_loading)
            {
                return;
            }

            _dirty = true;
            _timer = _saveDelay;
        }

        private void AddNetSpecies(FishingZone zone)
        {
            if (zone == null) return;
            foreach (FishingZone.SpeciesEntry entry in zone.NetSpecies)
            {
                if (entry.Species != null) _species[entry.Species.Id] = entry.Species;
            }
        }

        /// <summary>Le pêcheur enfile cette tenue (None : ses propres habits), aussitôt visible et sauvegardée.</summary>
        public void Wear(Outfit outfit)
        {
            Look = Look.Clone();
            Look.Outfit = outfit;
            PlayerAnimator player = FindAnyObjectByType<PlayerAnimator>();
            if (player != null) player.SetLook(Look);
            MarkDirty();
        }

        /// <summary>Écrit la sauvegarde maintenant.</summary>
        public void Save()
        {
            _dirty = false;
            CatchLog log = _fishing != null ? _fishing.CatchLog : new CatchLog();
            SaveData data = SaveSerializer.Capture(_progress.Bag, _progress.Aquarium, _progress.Wallet, _progress.Gear, log);
            if (_fishing != null)
            {
                foreach (KeyValuePair<string, int> searched in _fishing.Patience.Counts) data.Searched.Add(new SaveData.Catches { Id = searched.Key, Count = searched.Value });
            }

            data.Zone = _travel != null ? _travel.CurrentZoneId : null;
            data.PlaySeconds = _playSeconds;
            data.SavedAtTicks = System.DateTime.Now.Ticks;
            data.Hour = _cycle != null ? _cycle.Hour : 8f;
            data.Weather = _weather != null ? (int)_weather.Current : -1;
            data.WeatherHours = _weather != null ? _weather.HoursLeft : 0f;
            data.Rewards = new List<string>(_progress.ClaimedRewards);
            data.MetVillagers = Villagers.VillagerMemory.Capture();
            data.VillagerRequests = Villagers.VillagerRequests.Capture();
            data.Pets = new List<string>(_progress.Pets.Owned);
            data.EquippedPet = _progress.Pets.Equipped;
            data.Outfits = _progress.Wardrobe.Capture();
            data.OutfitTickets = _progress.Wardrobe.Tickets;
            data.HasNet = _progress.HasNet;
            data.PearlsFound = new List<string>(_progress.Pearls.Found);
            data.PearlsThreaded = new List<string>(_progress.Pearls.Threaded);
            data.CrittersStudied = new List<string>(_progress.Critters.Studied);
            data.CritterZones = new List<string>(_progress.Critters.RewardedZones);
            data.HasLantern = _progress.Lantern.Owned;
            data.Fireflies = _progress.Lantern.Fireflies;
            data.CritterJar = _progress.Critters.Jar;
            data.HasShovel = _progress.Treasures.HasShovel;
            data.TreasureMaps = new List<string>(_progress.Treasures.Maps);
            data.TreasuresDug = new List<string>(_progress.Treasures.Dug);
            data.TreasureReward = _progress.Treasures.RewardGiven;
            data.Licences = new List<string>(_progress.Licences.Zones);
            data.VoyageChapter = _progress.Licences.Chapter;
            data.FollowedQuest = UI.QuestTracker.Saved;
            data.FossilStep = (int)_progress.Fossils.Step;
            data.FossilHammerDay = _progress.Fossils.HammerDay;
            data.FossilRockDay = _progress.Fossils.RockDay;
            foreach (KeyValuePair<string, int> fossil in _progress.Fossils.Cleaned)
            {
                data.Fossils.Add(fossil.Key);
                data.FossilCracks.Add(fossil.Value);
            }

            data.RevivedFossils.AddRange(_progress.Fossils.Revived);
            data.FossilDeposits.AddRange(_progress.Fossils.Deposits);
            data.FossilStones.AddRange(_progress.Fossils.Stones);
            for (int i = 0; i < Nursery.TankCount; i++)
            {
                data.NurserySpecies.Add(_progress.Nursery.SpeciesIn(i) ?? string.Empty);
                data.NurseryMeals.Add(_progress.Nursery.Meals(i));
                data.NurseryFedDays.Add(_progress.Nursery.LastFedDay(i));
            }

            data.NurseryGrown.AddRange(_progress.Nursery.Grown);
            data.NurseryTastes.AddRange(_progress.Nursery.Tastes);

            foreach (string id in _progress.Cards.Ids)
            {
                data.CardIds.Add(id);
                data.CardCounts.Add(_progress.Cards.CountOf(id));
                data.CardShiny.Add(_progress.Cards.ShinyCountOf(id));
            }
            data.CaveDay = _progress.CaveDay;
            data.TankSpecies = _progress.HomeTank.SpeciesId;
            data.TankEggZone = _progress.HomeTank.EggZone;
            data.TankEggDay = _progress.HomeTank.EggDay;
            data.TankFedDays = _progress.HomeTank.FedDays;
            data.TankLastFedDay = _progress.HomeTank.LastFedDay;
            data.TotalHours = _cycle != null ? _cycle.TotalHours : 0.0;
            foreach (string id in _progress.Baits.Owned)
            {
                data.Baits.Add(new SaveData.BaitStock { Id = id, Count = _progress.Baits.Count(id) });
            }

            data.EquippedBait = _progress.Baits.Equipped;
            foreach (string id in _progress.Legends.Ids)
            {
                data.Legends.Add(new SaveData.Legend { Id = id, Fragments = _progress.Legends.Fragments(id), Placed = _progress.Legends.Placed(id), State = (int)_progress.Legends.State(id) });
            }

            data.LastArtifact = _progress.Legends.LastAssembled;
            data.SwimmingLegend = _progress.Legends.Swimming;
            data.Look = Look;
            try
            {
                string temporary = SavePath + ".tmp";
                File.WriteAllText(temporary, SaveSerializer.ToJson(data));
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }

                File.Move(temporary, SavePath);
            }
            catch (IOException exception)
            {
                Debug.LogWarning($"[FishAndChill] Sauvegarde impossible : {exception.Message}");
            }
        }

        /// <summary>Efface la sauvegarde et recharge la scène : la partie repart de zéro.</summary>
        public void StartNewGame()
        {
            _dirty = false;
            enabled = false;
            try
            {
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }
            }
            catch (IOException exception)
            {
                Debug.LogWarning($"[FishAndChill] Sauvegarde impossible à effacer : {exception.Message}");
            }

            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.path);
        }

        /// <summary>Ancienne sauvegarde, d'avant les licences : les zones où le joueur est allé, d'après ce qu'il en a rapporté.</summary>
        private List<string> VisitedZones(SaveData data, CatchLog log)
        {
            var visited = new HashSet<string>(data.TreasureMaps);
            visited.UnionWith(data.TreasuresDug);
            visited.UnionWith(data.PearlsFound);
            visited.UnionWith(data.PearlsThreaded);
            if (!string.IsNullOrEmpty(data.Zone)) visited.Add(data.Zone);
            var homes = new Dictionary<string, FishingZone>();   // espèce : sa zone, ou null si elle vit dans plusieurs
            foreach (FishingZone zone in _zones)
            {
                if (zone == null) continue;
                foreach (FishingZone.SpeciesEntry entry in zone.Species)
                {
                    if (entry.Species != null) homes[entry.Species.Id] = homes.ContainsKey(entry.Species.Id) ? null : zone;
                }
            }

            foreach (string id in log.SpeciesIds)
            {
                if (homes.TryGetValue(id, out FishingZone home) && home != null) visited.Add(home.Id);
            }

            return new List<string>(visited);
        }

        private void Load()
        {
            UI.QuestTracker.Load(null);
            Villagers.VillagerMemory.Load(null);   // nouvelle partie : personne n'a encore été rencontré
            Villagers.VillagerRequests.Load(null);
            if (!File.Exists(SavePath))
            {
                return;
            }

            SaveData data;
            try
            {
                data = SaveSerializer.FromJson(File.ReadAllText(SavePath));
            }
            catch (IOException exception)
            {
                Debug.LogWarning($"[FishAndChill] Sauvegarde illisible : {exception.Message}");
                return;
            }

            if (data == null)
            {
                Debug.LogWarning("[FishAndChill] Sauvegarde abîmée : nouvelle partie.");
                return;
            }

            _loading = true;
            CatchLog log = _fishing != null ? _fishing.CatchLog : new CatchLog();
            SaveSerializer.Restore(data, id => _species.TryGetValue(id, out FishSpecies species) ? species : null,
                _progress.Bag, _progress.Aquarium, _progress.Wallet, _progress.Gear, log);
            if (_fishing != null && data.Searched != null)
            {
                foreach (SaveData.Catches searched in data.Searched) _fishing.Patience.Restore(searched.Id, searched.Count);
            }

            _loading = false;
            Loaded = true;
            SavedZone = data.Zone;
            Look = CharacterOptions.Sanitize(data.Look);
            _playSeconds = data.PlaySeconds;
            _progress.RestoreClaimedRewards(data.Rewards);
            if (data.Baits != null && data.Baits.Count > 0)
            {
                var stocks = new List<KeyValuePair<string, int>>();
                foreach (SaveData.BaitStock stock in data.Baits)
                {
                    // Les anciens appâts deviennent les leurres et appâts d'aujourd'hui.
                    stocks.Add(new KeyValuePair<string, int>(Gear.LureRules.ConvertOldBait(stock.Id), stock.Count));
                }

                _progress.Baits.Restore(stocks, Gear.LureRules.ConvertOldBait(data.EquippedBait));
            }

            _progress.EnsureDefaultBait();
            if (data.Legends != null)
            {
                foreach (SaveData.Legend legend in data.Legends)
                {
                    if (System.Enum.IsDefined(typeof(LegendState), legend.State))
                    {
                        _progress.Legends.Restore(legend.Id, legend.Fragments, legend.Placed, (LegendState)legend.State);
                    }
                }
            }

            _progress.Legends.RestoreLastAssembled(data.LastArtifact);
            _progress.Legends.RestoreSwimming(data.SwimmingLegend);

            if (_cycle != null)
            {
                _cycle.SetHour(data.Hour);
                _cycle.RestoreTotalHours(data.TotalHours > 0.0 ? data.TotalHours : data.Hour);
            }

            Villagers.VillagerMemory.Load(data.MetVillagers);
            UI.QuestTracker.Load(data.FollowedQuest);
            // Partie d'avant l'introduction : elle la saute (sinon maison fermée, pas d'oeuf ni de fragment).
            bool legendProgress = false;
            foreach (SaveData.Legend legend in data.Legends)
            {
                if (legend != null && (legend.Fragments > 0 || legend.State > 0)) legendProgress = true;
            }

            if (Story.IntroQuest.IsOldSave(data.MetVillagers, legendProgress, _progress.Aquarium.SpeciesCount))
            {
                Story.IntroQuest.SkipForOldSave();
            }

            Villagers.VillagerRequests.Load(data.VillagerRequests);
            _progress.Pets.Load(data.Pets, data.EquippedPet);
            _progress.Wardrobe.Load(data.Outfits, data.OutfitTickets);
            _progress.RestoreNet(data.HasNet);
            _progress.Pearls.Restore(data.PearlsFound, data.PearlsThreaded);
            _progress.Critters.Restore(data.CrittersStudied, data.CritterZones, data.CritterJar);
            _progress.Lantern.Restore(data.HasLantern, data.Fireflies);
            _progress.Treasures.Restore(data.HasShovel, data.TreasureMaps, data.TreasuresDug, data.TreasureReward);
            _progress.Licences.Restore(data.VoyageChapter > 0 ? data.Licences : VisitedZones(data, log), data.VoyageChapter);
            _progress.Fossils.Restore(data.FossilStep, data.FossilHammerDay, data.FossilRockDay, data.Fossils, data.FossilCracks, data.RevivedFossils, data.FossilDeposits, data.FossilStones);
            _progress.Nursery.Restore(data.NurserySpecies, data.NurseryMeals, data.NurseryFedDays, data.NurseryGrown, data.NurseryTastes);
            _progress.Cards.Restore(data.CardIds, data.CardCounts, data.CardShiny);
            _progress.CaveDay = data.CaveDay;
            _progress.HomeTank.Restore(data.TankSpecies, data.TankEggZone, data.TankEggDay, data.TankFedDays, data.TankLastFedDay);
            if (_weather != null && data.Weather >= 0 && System.Enum.IsDefined(typeof(Weather), data.Weather))
            {
                _weather.SetWeather((Weather)data.Weather, data.WeatherHours);
            }
        }
    }
}
