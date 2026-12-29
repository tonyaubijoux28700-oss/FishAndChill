using System;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FishAndChill.Sound
{
    /// <summary>
    /// Le son du jeu : il écoute la pêche, les pièces, les portes, les menus, la météo, l'heure et l'endroit, et joue
    /// les sons de la <see cref="SoundBank"/>. Aucun autre système n'a besoin de le connaître.
    /// </summary>
    public sealed class SoundDirector : MonoBehaviour
    {
        private const int Voices = 8;
        private const int WaveVoices = 3;
        private const float StepLength = 1.45f;
        private const float IndoorSea = 0.18f;
        private const float TalkDuck = 0.35f;

        /// <summary>Ce qu'on entend du voilier en route : secondes après le départ, bruitage, force.</summary>
        private static readonly (float At, SoundId Id, float Gain)[] SailPlan =
        {
            (0.35f, SoundId.HullCreak, 1f),
            (0.75f, SoundId.SailFlap, 0.7f),
            (1.1f, SoundId.HullCreak, 0.85f),
        };

        [SerializeField] private SoundBank _bank;
        [SerializeField] private FishingController _fishing;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private WorldMap _map;
        [SerializeField] private WeatherSystem _weather;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private TitleScreen _title;
        [SerializeField, Tooltip("Dalles et pavés : les pas y sonnent sur la pierre.")] private Tilemap _paving;

        private readonly AudioSource[] _voices = new AudioSource[Voices];
        private readonly AudioSource[] _waves = new AudioSource[WaveVoices];
        private readonly int[] _lastVariant = new int[Enum.GetValues(typeof(SoundId)).Length];
        private AudioSource _reel;
        private AudioSource _rain;
        private AudioSource _crickets;
        private AudioSource _wind;
        private AudioSource _birds;
        private AudioSource _cave;
        private readonly AudioSource[] _bubbles = new AudioSource[2];
        private AudioSource _music;
        private PlayerAnimator _animator;
        private TidePoolGame _tidePool;
        private CardShopMenu _cardShop;
        private CapsuleMenu _capsules;
        private DialogueBox _dialogue;
        private FossilDigGame _dig;
        private AquariumBuilding _aquarium;
        private AudioSource _speech;
        private TravelMenu _boat;
        private IntroGuide _guide;
        private AudioSource _hull;
        private float _dockedAt = -10f;
        private int _sailStep = SailPlan.Length;
        private float _departedAt;
        private float _nextSyllable;
        private float _talkUntil;
        private string _saidBy;
        private string _said;
        private float _saidAt;
        private float _duck = 1f;
        private float _nextBrush;
        private float _thunderAt = -1f;
        private float _nextThunder;

        private int _voice;
        private int _wave;
        private int _lastWave = -1;
        private float _nextWave;
        private float _sea;
        private float _seaTarget;
        private float _seaCheck;
        private float _musicFade;
        private float _musicWait;
        private bool _musicStarted;
        private FishingState _state;
        private bool _endedEmpty;
        private bool _ended;
        private bool _rewarded;
        private bool _rareReward;
        private int _coins;
        private InteriorBuilding _building;
        private bool _locked;
        private Vector2 _lastFeet;
        private float _walked;
        private float _quietUntil;

        /// <summary>Dernier bruitage joué (pour les essais).</summary>
        public SoundId? LastPlayed { get; private set; }

        /// <summary>Nombre de bruitages joués depuis le lancement (pour les essais).</summary>
        public int PlayedCount { get; private set; }

        private void Awake()
        {
            for (int i = 0; i < Voices; i++) _voices[i] = NewSource(null, false);
            for (int i = 0; i < WaveVoices; i++) _waves[i] = NewSource(null, false);
            _reel = NewSource(_bank != null ? _bank.Reel : null, true);
            _rain = NewSource(_bank != null ? _bank.Rain : null, true);
            _crickets = NewSource(_bank != null ? _bank.Crickets : null, true);
            _wind = NewSource(_bank != null ? _bank.Wind : null, true);
            _birds = NewSource(_bank != null ? _bank.Birds : null, true);
            _cave = NewSource(_bank != null ? _bank.Cave : null, true);
            for (int i = 0; i < _bubbles.Length; i++)
            {
                _bubbles[i] = NewSource(_bank != null && _bank.Bubbles.Count > i ? _bank.Bubbles[i] : null, true);
                _bubbles[i].pitch = i == 0 ? 1f : 0.86f;
            }
            _music = NewSource(_bank != null ? _bank.Music : null, false);
            _tidePool = FindAnyObjectByType<TidePoolGame>(FindObjectsInactive.Include);
            _cardShop = FindAnyObjectByType<CardShopMenu>(FindObjectsInactive.Include);
            _capsules = FindAnyObjectByType<CapsuleMenu>(FindObjectsInactive.Include);
            _dialogue = FindAnyObjectByType<DialogueBox>(FindObjectsInactive.Include);
            _dig = FindAnyObjectByType<FossilDigGame>(FindObjectsInactive.Include);
            _aquarium = FindAnyObjectByType<AquariumBuilding>(FindObjectsInactive.Include);
            _speech = NewSource(null, false);
            _guide = FindAnyObjectByType<IntroGuide>(FindObjectsInactive.Include);
            _boat = FindAnyObjectByType<TravelMenu>(FindObjectsInactive.Include);
            _hull = NewSource(_bank != null ? _bank.Hull : null, true);
            for (int i = 0; i < _lastVariant.Length; i++) _lastVariant[i] = -1;
            if (_player != null)
            {
                _animator = _player.GetComponentInChildren<PlayerAnimator>();
                _lastFeet = _player.transform.position;
            }
        }

        private AudioSource NewSource(AudioClip clip, bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.clip = clip;
            source.loop = loop;
            source.volume = 0f;
            return source;
        }

        private void OnEnable()
        {
            if (_tidePool != null)
            {
                _tidePool.Scooped += OnScoop;
                _tidePool.CritterBagged += OnBagged;
            }

            if (_capsules != null)
            {
                _capsules.Turned += OnCardFlipped;
                _capsules.Tapped += OnCardFlipped;
                _capsules.Dropped += OnCardsDealt;
                _capsules.Opened += OnPackTorn;
                _capsules.Revealed += OnOutfit;
            }

            if (_cardShop != null)
            {
                _cardShop.PackTorn += OnPackTorn;
                _cardShop.CardsDealt += OnCardsDealt;
                _cardShop.CardFlipped += OnCardFlipped;
            }

            if (_guide != null) _guide.Achieved += OnAchieved;
            if (_boat != null)
            {
                _boat.Departed += OnDeparted;
                _boat.Arrived += OnArrived;
                _boat.Stamped += OnStamped;
                _boat.Refused += OnRefused;
                _boat.Announced += OnAnnounced;
            }

            Talk.Typed += OnTyped;
            Talk.Said += OnSaid;
            if (_dig != null)
            {
                _dig.Struck += OnStruck;
                _dig.Brushed += OnBrushed;
                _dig.Freed += OnFreed;
            }

            if (_aquarium != null) _aquarium.Deposited += OnDeposited;
            if (_weather != null) _weather.Lightning += OnLightning;

            if (_fishing == null) return;
            _fishing.StateChanged += OnFishingState;
            _fishing.QtePressed += OnQte;
            _fishing.Nibbled += OnNibble;
            _fishing.FishCaught += OnFish;
            _fishing.BottleFound += OnBottle;
            _fishing.FragmentFound += OnFragment;
            _fishing.LegendBeaten += OnLegend;
            _fishing.CritterOffered += OnCritter;
            _fishing.EggFound += OnEgg;
            _fishing.TreasureMapFound += OnBottle;
            _fishing.TreasureDugUp += OnTreasure;
        }

        private void OnDisable()
        {
            if (_tidePool != null)
            {
                _tidePool.Scooped -= OnScoop;
                _tidePool.CritterBagged -= OnBagged;
            }

            if (_capsules != null)
            {
                _capsules.Turned -= OnCardFlipped;
                _capsules.Tapped -= OnCardFlipped;
                _capsules.Dropped -= OnCardsDealt;
                _capsules.Opened -= OnPackTorn;
                _capsules.Revealed -= OnOutfit;
            }

            if (_cardShop != null)
            {
                _cardShop.PackTorn -= OnPackTorn;
                _cardShop.CardsDealt -= OnCardsDealt;
                _cardShop.CardFlipped -= OnCardFlipped;
            }

            if (_guide != null) _guide.Achieved -= OnAchieved;
            if (_boat != null)
            {
                _boat.Departed -= OnDeparted;
                _boat.Arrived -= OnArrived;
                _boat.Stamped -= OnStamped;
                _boat.Refused -= OnRefused;
                _boat.Announced -= OnAnnounced;
            }

            Talk.Typed -= OnTyped;
            Talk.Said -= OnSaid;
            if (_dig != null)
            {
                _dig.Struck -= OnStruck;
                _dig.Brushed -= OnBrushed;
                _dig.Freed -= OnFreed;
            }

            if (_aquarium != null) _aquarium.Deposited -= OnDeposited;
            if (_weather != null) _weather.Lightning -= OnLightning;

            if (_fishing == null) return;
            _fishing.StateChanged -= OnFishingState;
            _fishing.QtePressed -= OnQte;
            _fishing.Nibbled -= OnNibble;
            _fishing.FishCaught -= OnFish;
            _fishing.BottleFound -= OnBottle;
            _fishing.FragmentFound -= OnFragment;
            _fishing.LegendBeaten -= OnLegend;
            _fishing.CritterOffered -= OnCritter;
            _fishing.EggFound -= OnEgg;
            _fishing.TreasureMapFound -= OnBottle;
            _fishing.TreasureDugUp -= OnTreasure;
        }

        /// <summary>Joue un bruitage de la banque.</summary>
        public void Play(SoundId id, float gain = 1f)
        {
            SoundCue cue = _bank != null ? _bank.Cue(id) : null;
            if (cue == null || cue.Clips.Length == 0) return;
            int variant = SoundMath.NextVariant(_lastVariant[(int)id], cue.Clips.Length, UnityEngine.Random.value);
            _lastVariant[(int)id] = variant;
            AudioSource source = _voices[_voice];
            _voice = (_voice + 1) % Voices;
            source.clip = cue.Clips[variant];
            source.volume = cue.Volume * gain;
            source.pitch = UnityEngine.Random.Range(cue.Pitch.x, cue.Pitch.y);
            source.Play();
            LastPlayed = id;
            PlayedCount++;
        }

        // ---------- Pêche ----------

        private void OnFishingState()
        {
            FishingState state = _fishing.State;
            if (state == _state) return;
            if (_state == FishingState.Casting && state == FishingState.Waiting) Play(SoundId.Splash);
            if (state == FishingState.Bite) Play(SoundId.Bite);
            if (state == FishingState.Result || state == FishingState.BagFull)
            {
                // L'événement de la prise arrive juste après : on attend la fin de l'image pour savoir si c'est raté.
                _ended = true;
                _endedEmpty = _state == FishingState.Bite || _state == FishingState.Reeling;
            }

            _state = state;
        }

        private void OnQte(QtePressResult result)
        {
            if (result == QtePressResult.Hit) Play(SoundId.QteHit);
            else if (result == QtePressResult.Miss) Play(SoundId.QteMiss);
        }

        private void OnNibble(int count) => Play(SoundId.Nibble);

        private void OnScoop() => Play(SoundId.NetDip);

        private void OnBagged() => Play(SoundId.NetBag);

        private void OnPackTorn() => Play(SoundId.PackOpen);

        private void OnOutfit(bool great) => Play(great ? SoundId.RareCatch : SoundId.Catch);

        private void OnCardsDealt() => Play(SoundId.CardDeal);

        private void OnCardFlipped() => Play(SoundId.CardFlip);

        private void OnStamped() => Play(SoundId.BoatDock);

        private void OnRefused() => Play(SoundId.QteMiss);

        private void OnAchieved() => Play(SoundId.Catch);

        private void OnAnnounced() => Play(SoundId.RareCatch);
        private void OnFish(CaughtFish fish, bool isNew, bool bagFull) => Reward(isNew || _fishing.LastBeatenRecord > 0f);
        private void OnBottle(string text, int coins) => Reward(true);
        private void OnFragment(LegendFish legend, int count) => Reward(true);
        private void OnLegend(LegendFish legend, int coins) => Reward(true);
        private void OnCritter(CritterCatch caught) => Reward(false);
        private void OnEgg(CaughtFish egg, bool kept) => Reward(true);
        private void OnTreasure(int index) => Reward(true);

        private void Reward(bool rare)
        {
            _rewarded = true;
            _rareReward |= rare;
        }

        private void FinishCatch()
        {
            if (_rewarded) Play(_rareReward ? SoundId.RareCatch : SoundId.Catch);
            else if (_ended && _endedEmpty) Play(SoundId.Fail);
            _rewarded = _rareReward = _ended = _endedEmpty = false;
        }

        // ---------- Habitants, fouille, orage ----------

        /// <summary>Une syllabe par groupe de voyelles qui s'écrit, à la voix de celui qui parle.</summary>
        private void OnTyped(string speaker, string line, int from, int to)
        {
            if (SpeechMath.IsAside(line)) return;
            _talkUntil = Time.unscaledTime + 1f;
            if (Time.unscaledTime < _nextSyllable || !SpeechMath.HasSyllable(line, from, to)) return;
            SoundCue cue = _bank != null ? _bank.Cue(SoundId.Speech) : null;
            if (cue == null || cue.Clips.Length == 0) return;
            VillagerVoice voice = _bank.Voice(speaker);
            _nextSyllable = Time.unscaledTime + voice.Gap;
            int variant = SoundMath.NextVariant(_lastVariant[(int)SoundId.Speech], cue.Clips.Length, UnityEngine.Random.value);
            _lastVariant[(int)SoundId.Speech] = variant;
            _speech.clip = cue.Clips[variant];
            _speech.volume = cue.Volume * voice.Volume;
            _speech.pitch = voice.Pitch * UnityEngine.Random.Range(cue.Pitch.x, cue.Pitch.y) * (SpeechMath.IsRising(line, to) ? 1.14f : 1f);
            _speech.Play();
            LastPlayed = SoundId.Speech;
            PlayedCount++;
        }

        /// <summary>Boutiques et fouille : le texte s'affiche d'un coup, la voix le lit à la vitesse des dialogues.</summary>
        private void OnSaid(string speaker, string text)
        {
            string said = SpeechMath.Quoted(text);
            if (said.Length == 0 || said == _said) return;
            _saidBy = speaker;
            _said = said;
            _saidAt = 0f;
        }

        private void UpdateSaid(float dt)
        {
            if (_said == null) return;
            int before = (int)_saidAt;
            _saidAt += dt * DialogueBox.LettersPerSecond;
            OnTyped(_saidBy, _said, before, (int)_saidAt);
            // Écran refermé : il se tait.
            if (_saidAt >= _said.Length || !_player.Locked) _said = null;
        }

        private void OnStruck(HammerHit hit)
        {
            Play(SoundId.FossilHammer, hit == HammerHit.Nothing ? 0.45f : 1f);
            if (hit == HammerHit.Cracked) Play(SoundId.FossilCrack);
        }

        private void OnBrushed()
        {
            if (Time.unscaledTime < _nextBrush) return;
            _nextBrush = Time.unscaledTime + 0.24f;
            Play(SoundId.FossilBrush);
        }

        private void OnDeparted()
        {
            Play(SoundId.SailFlap);
            _departedAt = Time.unscaledTime;
            _sailStep = 0;
            _hull.time = 0f;
            _hull.Play();
        }

        private void OnArrived()
        {
            Play(SoundId.BoatDock);
            _dockedAt = Time.unscaledTime;
        }

        /// <summary>L'eau contre l'étrave monte au départ et s'éteint doucement après le ponton.</summary>
        private void UpdateHull(float dt)
        {
            while (_sailStep < SailPlan.Length && Time.unscaledTime - _departedAt >= SailPlan[_sailStep].At)
            {
                Play(SailPlan[_sailStep].Id, SailPlan[_sailStep].Gain);
                _sailStep++;
            }

            if (!_hull.isPlaying) return;
            bool sailing = _boat != null && _boat.Traveling && Time.unscaledTime - _dockedAt > 2f;
            _hull.volume = SoundMath.Fade(_hull.volume, sailing ? _bank.HullVolume : 0f, dt, sailing ? 0.8f : 1.6f);
            if (!sailing && _hull.volume <= 0f) _hull.Stop();
        }

        private void OnFreed() => Play(SoundId.RareCatch);

        private void OnDeposited(DepositResult result)
        {
            if (result != null && !result.IsEmpty) Play(SoundId.Splash, 0.7f);
        }

        /// <summary>Le tonnerre suit l'éclair ; un seul à la fois, même quand les éclairs s'enchaînent.</summary>
        private void OnLightning(float epic)
        {
            if (_thunderAt >= 0f || Time.unscaledTime < _nextThunder) return;
            _thunderAt = Time.unscaledTime + (epic > 0.3f ? 0.25f : UnityEngine.Random.Range(0.5f, 1.8f));
        }

        private void UpdateThunder()
        {
            if (_thunderAt < 0f || Time.unscaledTime < _thunderAt) return;
            _thunderAt = -1f;
            _nextThunder = Time.unscaledTime + 4f;
            Play(SoundId.Thunder, InteriorBuilding.Sheltered ? 0.3f : 1f);
        }

        // ---------- À chaque image ----------

        private void LateUpdate()
        {
            if (_bank == null || _player == null) return;
            float dt = Time.unscaledDeltaTime;
            bool title = _title != null && _title.IsOpen;
            if (title) _quietUntil = Time.unscaledTime + 1f;
            bool ready = Time.unscaledTime >= _quietUntil;

            FinishCatch();
            UpdateCoins(ready);
            UpdateDoors(ready);
            UpdateMenus(title, ready);
            UpdateSteps(title);
            UpdateSaid(dt);
            UpdateThunder();
            UpdateReel(dt);
            UpdateHull(dt);
            // La mer, le vent et la musique se font discrets pendant qu'un habitant parle ou que le voilier navigue.
            _duck = SoundMath.Fade(_duck, Time.unscaledTime < _talkUntil || (_dialogue != null && _dialogue.IsOpen) || LabBuilding.DialogOpen || (_boat != null && _boat.Traveling) ? TalkDuck : 1f, dt, 0.5f);
            UpdateAmbience(dt);
            UpdateMusic(dt, title);
        }

        private void UpdateCoins(bool ready)
        {
            if (_progress == null || _progress.Wallet == null) return;
            int coins = _progress.Wallet.Coins;
            if (ready && coins != _coins) Play(SoundId.Coins);
            _coins = coins;
        }

        private void UpdateDoors(bool ready)
        {
            InteriorBuilding building = InteriorBuilding.Occupied;
            if (building == _building) return;
            // La grotte n'a pas de porte.
            if (ready && !(building is CaveBuilding) && !(_building is CaveBuilding))
            {
                Play(building != null ? SoundId.DoorOpen : SoundId.DoorClose);
            }

            _building = building;
            _lastFeet = _player.transform.position;
        }

        private void UpdateMenus(bool title, bool ready)
        {
            bool locked = _player.Locked;
            bool digging = _animator != null && _animator.ActionPose != FishingPose.None;
            if (locked != _locked)
            {
                _locked = locked;
                // Débarquer n'est pas refermer un menu.
                bool docking = Time.unscaledTime - _dockedAt < 2f;
                if (ready && !digging && !docking) Play(locked ? SoundId.MenuOpen : SoundId.MenuClose);
                return;
            }

            // Pendant une fouille, Espace tape et les touches déplacent l'outil : pas de bruit de menu.
            if ((!locked && !title) || digging || (_dig != null && _dig.IsOpen)) return;
            (int dx, int dy) = IndexInput.NavigationThisFrame();
            if (dx != 0 || dy != 0) Play(SoundId.MenuMove);
            else if (IndexInput.ConfirmPressedThisFrame()) Play(SoundId.MenuConfirm);
        }

        private void UpdateSteps(bool title)
        {
            Vector2 feet = _player.transform.position;
            float moved = Vector2.Distance(feet, _lastFeet);
            _lastFeet = feet;
            if (title || !_player.IsMoving || moved > 1f)
            {
                // Le premier pas sonne presque tout de suite.
                _walked = StepLength * 0.7f;
                return;
            }

            _walked += moved;
            if (_walked < StepLength) return;
            _walked -= StepLength;
            Play(Ground(feet));
        }

        /// <summary>Le sol sous les pieds : bois (pontons, maisons), pierre (pavés, grotte, labo), herbe, neige ou sable.</summary>
        public SoundId Ground(Vector2 feet)
        {
            InteriorBuilding building = InteriorBuilding.Occupied;
            if (building != null)
            {
                return building is CaveBuilding || building is LabBuilding || building is AquariumBuilding || building is LighthouseTop
                    ? SoundId.StepStone
                    : SoundId.StepWood;
            }

            if (_map == null) return SoundId.StepSand;
            if (_map.IsDock(feet)) return SoundId.StepWood;
            if (_paving != null && _paving.HasTile(_paving.WorldToCell(feet))) return SoundId.StepStone;
            if (ZoneId == "Banquise") return SoundId.StepSnow;
            TileBase tile = _map.Land != null ? _map.Land.GetTile(_map.Land.WorldToCell(feet)) : null;
            return tile != null && tile.name.IndexOf("Herbe", StringComparison.OrdinalIgnoreCase) >= 0 ? SoundId.StepGrass : SoundId.StepSand;
        }

        private string ZoneId => _fishing != null && _fishing.Zone != null ? _fishing.Zone.Id : null;

        private void UpdateReel(float dt)
        {
            FishingState state = _fishing != null ? _fishing.State : FishingState.Idle;
            // Le fil file vite pendant le lancer, puis le moulinet tourne pendant le combat.
            bool casting = state == FishingState.Casting;
            bool on = (casting || state == FishingState.Reeling) && Time.timeScale > 0f;
            if (on && !_reel.isPlaying)
            {
                _reel.Play();
            }

            if (on) _reel.pitch = casting ? 1.35f : 1f;
            float target = on ? _bank.ReelVolume * (casting ? 0.6f : 1f) : 0f;
            _reel.volume = SoundMath.Fade(_reel.volume, target, dt, 0.25f);
            if (!on && _reel.volume <= 0f && _reel.isPlaying) _reel.Stop();
        }

        private void UpdateAmbience(float dt)
        {
            ZoneAmbience zone = _bank.Ambience(ZoneId);
            bool inside = InteriorBuilding.Sheltered;
            _seaCheck -= dt;
            if (_seaCheck <= 0f)
            {
                _seaCheck = 0.3f;
                // À l'intérieur, la pièce est hors de la carte : on garde la mer de la porte.
                if (InteriorBuilding.Occupied == null) _seaTarget = SoundMath.SeaGain(DistanceToWater(_player.transform.position));
            }

            _sea = SoundMath.Fade(_sea, _seaTarget * zone.Waves * (inside ? IndoorSea : 1f), dt, 2f);
            foreach (AudioSource wave in _waves) wave.volume = _sea * _bank.WavesVolume * _duck;
            _nextWave -= dt;
            if (_nextWave <= 0f && _bank.Waves.Count > 0)
            {
                _lastWave = SoundMath.NextVariant(_lastWave, _bank.Waves.Count, UnityEngine.Random.value);
                AudioSource source = _waves[_wave];
                _wave = (_wave + 1) % WaveVoices;
                source.clip = _bank.Waves[_lastWave];
                source.pitch = UnityEngine.Random.Range(0.85f, 1.05f);
                source.Play();
                // La suivante commence avant la fin de celle-ci : la mer ne s'arrête jamais.
                _nextWave = source.clip.length / source.pitch * UnityEngine.Random.Range(0.55f, 0.85f);
            }

            float rain = _weather != null ? Mathf.Clamp01(_weather.Rain) : 0f;
            Loop(_rain, rain * _bank.RainVolume * (inside ? 0.35f : 1f), dt);
            float night = _cycle != null ? SoundMath.Night(_cycle.Hour) : 0f;
            Loop(_crickets, night * (1f - rain) * zone.Crickets * _bank.CricketsVolume * (inside ? 0.25f : 1f), dt);

            // Les salles qui ont leur propre ambiance : la grotte de Chiyo et l'aquarium (le dehors s'y tait).
            InteriorBuilding room = InteriorBuilding.Occupied;
            float outdoors = room is CaveBuilding || room is AquariumBuilding ? 0f : inside ? 0.25f : 1f;
            // Vent et oiseaux selon la zone (les oiseaux se taisent la nuit et sous la pluie), étouffés à l'intérieur.
            Loop(_wind, zone.Wind * _bank.WindVolume * (1f + rain * 0.3f) * outdoors, dt);
            Loop(_birds, (1f - night) * (1f - rain) * zone.Birds * _bank.BirdsVolume * outdoors, dt);
            Loop(_cave, room is CaveBuilding ? _bank.CaveVolume : 0f, dt);
            for (int i = 0; i < _bubbles.Length; i++) Loop(_bubbles[i], room is AquariumBuilding ? _bank.BubblesVolume * (i == 0 ? 1f : 0.6f) : 0f, dt);
        }

        private void Loop(AudioSource source, float target, float dt)
        {
            target *= _duck;
            if (target > 0f && !source.isPlaying) source.Play();
            source.volume = SoundMath.Fade(source.volume, target, dt, _duck < 1f ? 0.5f : 2f);
            if (target <= 0f && source.volume <= 0f && source.isPlaying) source.Stop();
        }

        /// <summary>Distance à l'eau la plus proche, en cases (<see cref="SoundMath.FarSea"/> au plus).</summary>
        private float DistanceToWater(Vector2 from)
        {
            if (_map == null) return SoundMath.FarSea;
            for (float radius = 1f; radius < SoundMath.FarSea; radius += radius < 4f ? 1f : 2f)
            {
                for (int i = 0; i < 12; i++)
                {
                    float angle = i * Mathf.PI / 6f;
                    if (_map.IsWater(from + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius)) return radius;
                }
            }

            return SoundMath.FarSea;
        }

        private void UpdateMusic(float dt, bool title)
        {
            // La musique se tait pendant un combat de légende et sa tempête.
            bool epic = (_weather != null && _weather.Epic > 0.3f) || (_fishing != null && _fishing.HookedLegend != null && _fishing.State == FishingState.Reeling);
            bool wanted = !epic && (title || _bank.Ambience(ZoneId).Music);
            _musicFade = SoundMath.Fade(_musicFade, wanted ? 1f : 0f, dt, 3f);
            _music.volume = _musicFade * _bank.MusicVolume * SoundOptions.Music * _duck;
            if (_musicStarted && !_music.isPlaying)
            {
                _musicStarted = false;
                _musicWait = _bank.MusicPause;
            }

            if (!wanted)
            {
                if (_musicFade <= 0f && _music.isPlaying)
                {
                    _music.Stop();
                    _musicStarted = false;
                    _musicWait = 2f;
                }

                return;
            }

            _musicWait -= dt;
            if (!_music.isPlaying && _musicWait <= 0f && _music.clip != null)
            {
                _music.Play();
                _musicStarted = true;
            }
        }
    }
}
