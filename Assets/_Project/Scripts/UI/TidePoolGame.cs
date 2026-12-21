using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Pêche à pied à l'épuisette. Face à un coin à bulles à portée, l'action (Espace, clic, A) sort l'épuisette au lieu de
    /// lancer : la flaque s'ouvre en grand, vue de dessus, avec quelques bestioles de la zone (une seule forme, plus grande
    /// quand elle est rare). L'épuisette suit la souris (ou le stick, ZQSD) ; un contour blanc montre la bête
    /// visée. « Coince-la » : maintenir l'action (clic, Espace, A) plonge le filet, et un cercle se remplit autour de la bête
    /// tant qu'elle reste dessous ; elle se débat pour sortir, le filet est lent dans l'eau (<see cref="NetRules"/>). Trois
    /// plongées, une seule prise par flaque.
    /// Chaque bête réagit selon sa nature : se cacher sous un rocher, filer, s'enfouir, ou lâcher de l'encre. Les prises
    /// sont montrées sur une carte (<see cref="CatchCard.ShowCritter"/>), notées dans le journal (<see cref="CatchLog"/>) et vont dans le sac, pour la Dr Hina Teva (<see cref="CritterStudy"/>). Échap ou B pour revenir.
    /// </summary>
    public sealed class TidePoolGame : MonoBehaviour
    {
        private const float Zoom = 4f;
        private const float PoolWidth = 320f;
        private const float PoolHeight = 192f;
        private const float Reach = 4.8f;

        [SerializeField] private FishingController _fishing;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private WorldMap _map;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private UiSkin _skin;
        [SerializeField, Tooltip("La progression : il faut avoir reçu l'épuisette.")] private PlayerProgress _progress;

        [Header("Dessins")]
        [SerializeField, Tooltip("La flaque vue de dessus (320×192).")] private Sprite _pool;

        [System.Serializable]
        private sealed class PoolLook
        {
            [Tooltip("Zone (nom de l'asset : IleMahana, LacAnnecy…).")] public string Zone;
            public Sprite Pool;
            [Tooltip("Cachettes de cette flaque (pixels, y depuis le bas).")] public Vector2[] Rocks = new Vector2[0];
        }

        [SerializeField, Tooltip("La flaque de chaque zone, avec ses cachettes (sinon : la flaque par défaut).")]
        private PoolLook[] _looks = new PoolLook[0];

        private Image _poolImage;
        private Vector2[] _defaultRocks;
        [SerializeField, Tooltip("La bestiole sous l'eau (3 images : posée, puis deux en marche).")] private Sprite[] _critter = new Sprite[0];
        [SerializeField, Tooltip("L'épuisette dans l'eau (60×60, cerceau centré au pixel 18, 42 depuis le bas).")] private Sprite _net;

        [SerializeField, Tooltip("Rochers de la flaque où les bêtes se cachent (pixels de la flaque, y depuis le bas).")]
        private Vector2[] _rocks =
        {
            new Vector2(70f, 137f), new Vector2(240f, 52f), new Vector2(258f, 67f), new Vector2(140f, 152f), new Vector2(110f, 32f),
        };

        private sealed class Critter
        {
            public FishSpecies Species;
            public CritterBehaviour Behaviour;
            public Image Image;
            public Vector2 Position;
            public Vector2 Velocity;
            public Vector2 Target;
            public float Scale;
            public float Alarm;
            public float Hidden;
            public bool Running;
            public bool Caught;
            public float Wander;
            public float Anim;
        }

        private readonly List<Critter> _critters = new List<Critter>();
        private readonly List<(Image image, float age)> _inks = new List<(Image, float)>();
        private System.Random _random;
        private FishingSpots[] _spots = new FishingSpots[0];
        private GameObject _window;
        private RectTransform _poolRect;
        private RectTransform _netRect;
        private Image _netImage;
        private Text _tries;
        private Text _message;
        private Text _prompt;
        private Sprite _inkSprite;
        private Vector2 _netPos;
        private Vector2 _netTarget;
        private int _triesLeft;
        private int _caught;
        private Vector2 _spotCenter;
        private FishingSpots _spotSource;
        private Vector2 _lastMouse;
        private int _openedFrame = -1;
        private int _closedFrame = -1;

        // La flaque de la grotte de Chiyo (Ha Long) : sa zone tant qu'on y pêche.
        private FishingZone _caveZone;
        private bool _chiyoAppears;

        private FishingZone CurrentZone => _caveZone != null ? _caveZone : _fishing.Zone;

        private int Today => CaveRules.DayOf(_cycle != null ? _cycle.TotalHours : 0.0);

        /// <summary>Les bêtes de la grotte présentes aujourd'hui : celles déjà au carnet, plus la suivante.</summary>
        private List<string> CaveAvailable(FishingZone zone)
        {
            var ordered = new List<string>();
            foreach (FishingZone.SpeciesEntry entry in zone.NetSpecies)
            {
                if (entry.Species != null) ordered.Add(entry.Species.Id);
            }

            return CaveRules.Available(ordered, _fishing.CatchLog.IsDiscovered);
        }

        /// <summary>
        /// Dans la grotte : la phrase de l'entrée fermée, ou au bord de la flaque l'invite à sortir l'épuisette (une prise par
        /// jour). Vrai si la grotte a pris la main sur l'invite.
        /// </summary>
        private bool UpdateCave()
        {
            CaveBuilding cave = CaveBuilding.Current;
            if (cave == null) return false;
            if (cave.Hint != null)
            {
                _prompt.gameObject.SetActive(true);
                _prompt.text = cave.Hint;
                return true;
            }

            if (!cave.PlayerAtPool || cave.Zone == null || _player == null || _player.Locked) return false;
            bool calm = _progress != null && !CaveRules.CanFish(_progress.CaveDay, Today);
            _prompt.gameObject.SetActive(true);
            _prompt.text = !HasNet ? "Une flaque immense… il faudrait une épuisette."
                : calm ? "La flaque s'est calmée. Reviens demain."
                : "Espace : sortir l'épuisette";
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            bool pressed = (k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame);
            if (pressed && HasNet && !calm && Time.frameCount != _closedFrame)
            {
                _caveZone = cave.Zone;
                _spotSource = null;
                Open();
            }

            return true;
        }

        // « Coince-la » : on maintient l'action pour plonger le filet sur une bête ; le cercle se remplit tant qu'elle
        // reste dessous (NetRules).
        private bool _diving;
        private float _diveTime;
        private Critter _target;
        private float _hold;
        private bool _inked;
        private bool _won;
        private CatchCard _card;
        private float _cardAge;

        /// <summary>Le temps de voir la carte : un appui encore tenu au moment de la prise ne la ferme pas.</summary>
        private const float CardDelay = 0.5f;
        private float _endTimer;

        /// <summary>Temps pour lire le résultat avant que la flaque se ferme toute seule.</summary>
        private const float EndDelay = 2.5f;
        private Image _ring;
        private Image _ringTarget;
        private Sprite _ringSprite;

        /// <summary>Rayon de la bête pour son contour et le cercle qui se remplit (pixels de la flaque, à l'échelle 1).</summary>
        private const float CritterRadius = 13f;

        /// <summary>L'épuisette plonge dans la flaque (pour le son).</summary>
        public event System.Action Scooped;

        /// <summary>Une bête attrapée part dans le sac (pour le son).</summary>
        public event System.Action CritterBagged;

        /// <summary>La flaque est-elle ouverte ?</summary>
        public bool IsOpen => _window != null && _window.activeSelf;

        private void Start()
        {
            _random = new System.Random();
            _spots = FindObjectsByType<FishingSpots>();
            _defaultRocks = _rocks;
            BuildUi();
            _window.SetActive(false);
            if (_fishing != null) _fishing.BeforeCast += TryOpen;
        }

        // ---------- Ouverture depuis la rive ----------

        /// <summary>Le coin à bulles visé (face au pêcheur, à portée de l'épuisette), s'il y en a un.</summary>
        private bool TryFindSpot(out FishingSpots source, out Vector2 center)
        {
            source = null;
            center = Vector2.zero;
            if (_player == null || _map == null || InteriorBuilding.Occupied != null) return false;
            Vector2 origin = _player.transform.position;
            foreach (FishingSpots spots in _spots)
            {
                if (spots == null || spots.Region != _map.CurrentRegion) continue;
                IList<Vector2> centers = spots.Centers;
                int aimed = FishingSpotRules.Assist(origin, _player.Facing, centers, 0.3f, Reach);
                if (aimed < 0) continue;
                source = spots;
                center = centers[aimed];
                return true;
            }

            return false;
        }

        private bool HasNet => _progress == null || _progress.HasNet;

        private bool CanStart => !IsOpen && _fishing != null && _fishing.State == FishingState.Idle && _player != null && !_player.Locked
            && _fishing.Zone != null && _fishing.Zone.NetSpecies.Count > 0;

        /// <summary>Appelé par la pêche quand on appuie sur l'action : vrai si l'épuisette sort (pas de lancer).</summary>
        public bool TryOpen()
        {
            if (Time.frameCount == _closedFrame) return true;   // l'appui qui a refermé la flaque ne lance pas la ligne
            if (!CanStart || !HasNet || !TryFindSpot(out FishingSpots source, out Vector2 center)) return false;
            _spotSource = source;
            _spotCenter = center;
            Open();
            return true;
        }

        private void Open()
        {
            _openedFrame = Time.frameCount;
            UseLookOf(CurrentZone);
            _window.SetActive(true);
            _player.Locked = true;
            _triesLeft = NetRules.Tries;
            _caught = 0;
            _diving = false;
            _target = null;
            _hold = 0f;
            _won = false;
            _endTimer = 0f;
            _ring.enabled = _ringTarget.enabled = false;
            _netPos = _netTarget = new Vector2(PoolWidth * 0.5f, PoolHeight * 0.5f);
            _lastMouse = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
            foreach (Critter c in _critters) Destroy(c.Image.gameObject);
            _critters.Clear();
            foreach (var ink in _inks) Destroy(ink.image.gameObject);
            _inks.Clear();
            SpawnCritters();
            Say("Vise une bête, puis maintiens Clic ou Espace : garde-la sous le filet !");
            RefreshTries();
        }

        /// <summary>La flaque et les cachettes de la zone où l'on pêche.</summary>
        private void UseLookOf(FishingZone zone)
        {
            foreach (PoolLook look in _looks)
            {
                if (look == null || zone == null || look.Zone != zone.Id || look.Pool == null) continue;
                _poolImage.sprite = look.Pool;
                if (look.Rocks.Length > 0) _rocks = look.Rocks;
                return;
            }

            _poolImage.sprite = _pool;
            _rocks = _defaultRocks;
        }

        private void Close()
        {
            _closedFrame = Time.frameCount;
            _card.Hide();
            _window.SetActive(false);
            if (_player != null) _player.Locked = false;
            // Une bête prise : le coin se disperse (une seule prise par flaque). Sinon il s'épuise et finira par partir.
            if (_caveZone != null && _won && _progress != null) _progress.CaveDay = Today;   // une prise par jour dans la grotte
            _caveZone = null;
            ShowChiyo();
            if (_won) _spotSource?.Deplete(_spotCenter);
            else _spotSource?.Consume(_spotCenter);
        }

        /// <summary>La méduse immortelle est prise : Chiyo arrive, une fois le choix « sac plein » fait.</summary>
        private void ShowChiyo()
        {
            if (!_chiyoAppears || _fishing.State == FishingState.BagFull) return;
            _chiyoAppears = false;
            FindAnyObjectByType<DialogueBox>()?.OpenScript("Chiyo", Villagers.ChiyoEnding.Reveal);
        }

        private void SpawnCritters()
        {
            FishingZone zone = CurrentZone;
            float hour = _cycle != null ? _cycle.Hour : 12f;
            var pool = new List<FishingZone.SpeciesEntry>();
            float total = 0f;
            // Dans la grotte : seulement les bêtes déjà au carnet et la suivante, à toute heure.
            List<string> cave = _caveZone != null ? CaveAvailable(zone) : null;
            foreach (FishingZone.SpeciesEntry entry in zone.NetSpecies)
            {
                if (entry.Species == null || !DayCycleMath.IsActive(entry.Species.ActiveTime, hour)) continue;
                if (cave != null && !cave.Contains(entry.Species.Id)) continue;
                pool.Add(entry);
                total += entry.Weight;
            }

            for (int i = 0; i < NetRules.Critters && total > 0f; i++)
            {
                double roll = _random.NextDouble() * total;
                FishSpecies species = pool[pool.Count - 1].Species;
                foreach (FishingZone.SpeciesEntry entry in pool)
                {
                    roll -= entry.Weight;
                    if (roll <= 0) { species = entry.Species; break; }
                }

                var critter = new Critter
                {
                    Species = species,
                    Behaviour = NetRules.Behaviour(species.Kind),
                    Scale = NetRules.Scale(species.Rarity),
                    Position = RandomSpot(),
                    Wander = (float)_random.NextDouble() * 3f,
                };
                critter.Image = UiFactory.Plain(_poolRect, "Bestiole", Color.white);
                critter.Image.sprite = _critter.Length > 0 ? _critter[0] : null;
                critter.Image.rectTransform.anchorMin = critter.Image.rectTransform.anchorMax = Vector2.zero;
                critter.Image.rectTransform.sizeDelta = Vector2.one * 24f * Zoom * critter.Scale;
                critter.Image.transform.SetSiblingIndex(1);
                _critters.Add(critter);
            }
        }

        private Vector2 RandomSpot() => new Vector2(20f + (float)_random.NextDouble() * (PoolWidth - 40f), 20f + (float)_random.NextDouble() * (PoolHeight - 40f));

        // ---------- Chaque image ----------

        private void Update()
        {
            if (!IsOpen)
            {
                if (_fishing != null && _fishing.State == FishingState.BagFull)
                {
                    _prompt.gameObject.SetActive(false);
                    return;
                }

                ShowChiyo();
                if (UpdateCave()) return;
                bool aimed = CanStart && TryFindSpot(out _, out _);
                _prompt.gameObject.SetActive(aimed);
                if (aimed) _prompt.text = HasNet ? "Espace : sortir l'épuisette" : "Des bulles… Chiyo, la vieille ama d'Izu, saurait quoi en faire";
                return;
            }

            _prompt.gameObject.SetActive(false);
            float dt = Time.deltaTime;
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            if (_card.IsVisible)
            {
                UpdateCard(dt, k, g);
                return;
            }

            if ((k != null && k.escapeKey.wasPressedThisFrame) || (g != null && g.buttonEast.wasPressedThisFrame))
            {
                Close();
                return;
            }

            MoveTarget(dt);
            _netPos = NetRules.FollowPointer(_netPos, _netTarget, _diving, dt);

            bool justOpened = Time.frameCount == _openedFrame;   // l'appui qui a ouvert la flaque ne compte pas
            bool pressed = !justOpened && ((Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                || (k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame));
            bool held = (Mouse.current != null && Mouse.current.leftButton.isPressed)
                || (k != null && k.spaceKey.isPressed) || (g != null && g.buttonSouth.isPressed);

            bool finished = Finished;
            if (finished && !_diving) _endTimer += dt;   // fin : la flaque se ferme toute seule après un moment
            if ((pressed || _endTimer >= EndDelay) && finished && !_diving)
            {
                Close();
                return;
            }

            if (pressed && !_diving && !finished) StartDive();
            if (_diving)
            {
                _diveTime += dt;
                if (!held || _diveTime >= NetRules.DiveSeconds) EndDive();
            }

            foreach (Critter c in _critters)
            {
                if (_diving && c == _target) Struggle(c, dt);
                else UpdateCritter(c, dt);
            }

            if (_diving) UpdateHold(dt);
            UpdateInks(dt);
            DrawNet();
            DrawRings();
        }

        /// <summary>La carte de la bête ramassée : Espace, clic, A (ou Échap, B) referme la flaque.</summary>
        private void UpdateCard(float dt, Keyboard k, Gamepad g)
        {
            _card.Animate(dt);
            _cardAge += dt;
            if (_cardAge < CardDelay) return;
            bool done = (k != null && (k.spaceKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame))
                || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                || (g != null && (g.buttonSouth.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame));
            if (done) Close();
        }

        /// <summary>La souris pointe la cible ; le stick et ZQSD (touches physiques WASD) la déplacent.</summary>
        private void MoveTarget(float dt)
        {
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 screen = mouse.position.ReadValue();
                if ((screen - _lastMouse).sqrMagnitude > 0.5f
                    && RectTransformUtility.ScreenPointToLocalPointInRectangle(_poolRect, screen, null, out Vector2 local))
                {
                    _netTarget = local / Zoom;
                }

                _lastMouse = screen;
            }

            Vector2 move = Vector2.zero;
            Keyboard k = Keyboard.current;
            if (k != null)
            {
                if (k.wKey.isPressed || k.upArrowKey.isPressed) move.y += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) move.y -= 1f;
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) move.x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) move.x += 1f;
            }

            if (Gamepad.current != null) move += Gamepad.current.leftStick.ReadValue();
            _netTarget += Vector2.ClampMagnitude(move, 1f) * 90f * dt;   // lent au clavier : on approche sans troubler l'eau
            _netTarget = new Vector2(Mathf.Clamp(_netTarget.x, 0f, PoolWidth), Mathf.Clamp(_netTarget.y, 0f, PoolHeight));
        }

        /// <summary>Le filet plonge : la bête la plus proche sous le cercle est visée, les autres proches s'effraient.</summary>
        private void StartDive()
        {
            _triesLeft--;
            Scooped?.Invoke();
            _diving = true;
            _diveTime = 0f;
            _hold = 0f;
            _inked = false;
            _target = Aimed();
            foreach (Critter c in _critters)
            {
                if (c == _target || c.Caught || c.Hidden > 0f) continue;
                if (Vector2.Distance(c.Position, _netPos) < NetRules.SplashDistance) React(c);
            }

            RefreshTries();
            Say(_target != null ? "Garde-la sous le filet !" : "Rien sous le filet… vise une bête.");
        }

        /// <summary>La bête visible la plus proche sous le cercle du filet, ou aucune.</summary>
        private Critter Aimed()
        {
            Critter best = null;
            float bestDistance = float.MaxValue;
            foreach (Critter c in _critters)
            {
                if (c.Caught || c.Hidden > 0f) continue;
                float d = Vector2.Distance(c.Position, _netPos);
                if (!NetRules.Under(d, c.Scale) || d >= bestDistance) continue;
                best = c;
                bestDistance = d;
            }

            return best;
        }

        /// <summary>Le filet est relevé (bouton lâché ou souffle à bout) sans que le cercle soit plein : elle file.</summary>
        private void EndDive()
        {
            _diving = false;
            Critter c = _target;
            _target = null;
            _hold = 0f;
            if (c != null && !c.Caught)
            {
                c.Alarm = 1.2f;
                React(c);
                Say("Elle s'est échappée !" + (Finished ? EndLine : $"   Encore {_triesLeft} plongée{(_triesLeft > 1 ? "s" : string.Empty)}."));
            }
            else if (!_won)
            {
                Say(Finished ? "Plus de plongées : les bêtes ont gagné cette fois." : "Vise une bête, puis maintiens Clic ou Espace.");
            }
        }

        /// <summary>La flaque est finie : une bête prise, ou plus de plongées.</summary>
        private bool Finished => _won || _triesLeft <= 0;

        private string EndLine => "\nPlus de plongées : la bête a gagné cette fois.";

        /// <summary>
        /// Sous le filet, elle se débat pour sortir : elle fuit le centre du cercle, chaque famille à sa façon (le crabe
        /// louvoie, la lamproie file par à-coups, le céphalopode lâche son encre à mi-chemin).
        /// </summary>
        private void Struggle(Critter c, float dt)
        {
            Vector2 away = c.Position - _netPos;
            if (away.sqrMagnitude < 0.01f) away = new Vector2(Range(-1f, 1f), Range(-1f, 1f));
            away.Normalize();
            float speed = NetRules.StruggleSpeed(c.Behaviour, c.Species.Rarity, _diveTime);
            switch (c.Behaviour)
            {
                case CritterBehaviour.Hide:
                    float sway = Mathf.Sin(_diveTime * 6f + c.Wander) * 0.8f;
                    away = (away + new Vector2(-away.y, away.x) * sway).normalized;
                    break;
                case CritterBehaviour.Dart:
                    speed *= Mathf.Repeat(_diveTime, 0.45f) < 0.15f ? 2.6f : 0.25f;
                    break;
                case CritterBehaviour.Ink:
                    if (!_inked && _hold > 0.5f)
                    {
                        _inked = true;
                        AddInk(c.Position, c.Scale);
                        c.Position += away * 18f;
                    }

                    break;
            }

            c.Position += away * speed * dt;
            c.Position = new Vector2(Mathf.Clamp(c.Position.x, 10f, PoolWidth - 10f), Mathf.Clamp(c.Position.y, 10f, PoolHeight - 10f));
            c.Image.rectTransform.anchoredPosition = c.Position * Zoom;
            c.Anim += dt * 14f;
            if (_critter.Length >= 3) c.Image.sprite = _critter[1 + (int)c.Anim % 2];
            c.Image.color = Color.white;
        }

        /// <summary>Le cercle se remplit tant qu'elle reste dessous ; plein, elle est prise. Sans cible, la première qui passe dessous.</summary>
        private void UpdateHold(float dt)
        {
            if (_target == null)
            {
                _target = Aimed();
                if (_target != null) Say("Garde-la sous le filet !");
                return;
            }

            bool under = NetRules.Under(Vector2.Distance(_target.Position, _netPos), _target.Scale);
            _hold = NetRules.Progress(_hold, under, NetRules.HoldSeconds(_target.Species.Rarity, _target.Behaviour), dt);
            if (_hold >= 1f) Land(_target);
        }

        /// <summary>Le cercle est plein : la bête est dans le filet, puis dans le sac.</summary>
        private void Land(Critter c)
        {
            _diving = false;
            _ring.enabled = _ringTarget.enabled = false;
            _target = null;
            _hold = 0f;
            c.Caught = true;
            c.Image.gameObject.SetActive(false);
            CritterBagged?.Invoke();
            _caught++;
            _won = true;
            bool first = !_fishing.CatchLog.IsDiscovered(c.Species.Id);
            if (first && _caveZone != null && c.Species.Id == CaveRules.LastId) _chiyoAppears = true;   // la méduse immortelle : Chiyo arrive
            Vector2 range = c.Species.SizeRangeCm;
            float size = Mathf.Lerp(range.x, range.y, (float)_random.NextDouble());
            float beaten = _fishing.CatchLog.WouldBeRecord(c.Species.Id, size) ? _fishing.CatchLog.BestSizeOf(c.Species.Id) : 0f;
            _fishing.CatchLog.Register(c.Species.Id, size);
            string pearl = FindPearl();
            CountZone(out int found, out int total);
            var caught = new CritterCatch(new CaughtFish(c.Species, size), first, beaten, found, total, pearl,
                _progress != null && _progress.Critters.IsStudied(c.Species.Id));
            if (_progress != null && !_progress.Bag.TryAdd(caught.Critter))
            {
                // Sac plein : la flaque se ferme et on choisit quoi relâcher, comme pour un poisson.
                _fishing.OfferCritter(caught);
                Close();
                return;
            }

            Say(_caveZone != null ? "La flaque se calme jusqu'à demain." : "Les bulles se dispersent.");
            _cardAge = 0f;
            _card.ShowCritter(caught, false, _progress != null ? _progress.Bag.Count : 0, _progress != null ? _progress.Bag.Capacity : 0);
        }

        /// <summary>Bestioles de la zone déjà au carnet, et combien il y en a.</summary>
        private void CountZone(out int found, out int total)
        {
            found = total = 0;
            foreach (FishingZone.SpeciesEntry entry in CurrentZone.NetSpecies)
            {
                if (entry.Species == null) continue;
                total++;
                if (_fishing.CatchLog.IsDiscovered(entry.Species.Id)) found++;
            }
        }

        /// <summary>
        /// Toutes les bestioles de la zone sont au carnet : la perle de la zone brille au fond de l'épuisette (une seule fois).
        /// Renvoie son nom, ou null.
        /// </summary>
        private string FindPearl()
        {
            FishingZone zone = CurrentZone;
            if (zone == null || _progress == null || System.Array.IndexOf(PearlLore.Zones, zone.Id) < 0) return null;   // pas de perle pour la grotte
            var ids = new List<string>();
            foreach (FishingZone.SpeciesEntry entry in zone.NetSpecies)
            {
                if (entry.Species != null) ids.Add(entry.Species.Id);
            }

            if (!PearlNecklace.ZoneComplete(ids, _fishing.CatchLog.IsDiscovered) || !_progress.Pearls.Find(zone.Id)) return null;
            return PearlLore.NameOf(zone.Id);
        }

        /// <summary>
        /// Hors de l'eau, le contour blanc montre la bête visée ; plongé, le cercle se remplit autour d'elle (jaune, puis
        /// vert près de la prise).
        /// </summary>
        private void DrawRings()
        {
            Critter c = _diving ? _target : Aimed();
            if (c == null || _card.IsVisible || (Finished && !_diving))
            {
                _ring.enabled = _ringTarget.enabled = false;
                return;
            }

            float radius = CritterRadius * c.Scale * Zoom;
            Vector2 at = c.Position * Zoom;
            _ringTarget.enabled = true;
            _ringTarget.rectTransform.anchoredPosition = at;
            _ringTarget.rectTransform.sizeDelta = Vector2.one * radius * 2f;
            _ringTarget.color = _diving ? new Color(0.1f, 0.12f, 0.18f, 0.6f) : new Color(1f, 1f, 1f, 0.8f);
            _ring.enabled = _diving;
            _ring.rectTransform.anchoredPosition = at;
            _ring.rectTransform.sizeDelta = Vector2.one * radius * 2f;
            _ring.fillAmount = _hold;
            _ring.color = _hold > 0.7f ? new Color(0.5f, 1f, 0.6f) : new Color(1f, 0.88f, 0.45f);
            _ringTarget.transform.SetAsLastSibling();
            _ring.transform.SetAsLastSibling();
        }

        private void UpdateCritter(Critter c, float dt)
        {
            if (c.Caught) return;
            RectTransform rect = c.Image.rectTransform;
            if (c.Hidden > 0f)
            {
                c.Hidden -= dt;
                c.Image.enabled = false;
                if (c.Hidden <= 0f)
                {
                    c.Alarm = 0f;
                    c.Running = false;
                    c.Image.enabled = true;
                    if (c.Behaviour == CritterBehaviour.Hide) c.Position += new Vector2(Range(-14f, 14f), Range(-16f, -8f));
                }

                return;
            }

            if (c.Alarm < 1f) c.Alarm = Mathf.Max(0f, c.Alarm - 0.36f * dt);   // seules les plongées effraient
            bool moving = false;
            if (c.Alarm >= 1f && !c.Running)
            {
                React(c);
            }

            if (c.Running)
            {
                Vector2 to = c.Target - c.Position;
                if (to.magnitude < 3f)
                {
                    c.Running = false;
                    c.Hidden = Range(3.5f, 6f);   // à l'abri sous le rocher
                }
                else
                {
                    c.Position += to.normalized * 110f * dt;
                    moving = true;
                }
            }
            else if (c.Velocity.sqrMagnitude > 4f)
            {
                c.Position += c.Velocity * dt;
                c.Velocity *= Mathf.Exp(-4f * dt);
                moving = true;
            }
            else if (c.Behaviour != CritterBehaviour.Burrow)
            {
                // Promenade tranquille.
                c.Wander -= dt;
                if (c.Wander <= 0f)
                {
                    c.Wander = Range(1.5f, 4f);
                    c.Velocity = new Vector2(Range(-1f, 1f), Range(-1f, 1f)).normalized * Range(8f, 16f);
                }

                c.Position += c.Velocity * dt;
                moving = c.Velocity.sqrMagnitude > 1f;
            }

            c.Position = new Vector2(Mathf.Clamp(c.Position.x, 10f, PoolWidth - 10f), Mathf.Clamp(c.Position.y, 10f, PoolHeight - 10f));
            rect.anchoredPosition = c.Position * Zoom;

            // Pattes qui bougent quand elle marche ; les céphalopodes calmes se fondent dans le sable.
            c.Anim += dt * (moving ? 10f : 2f);
            if (_critter.Length >= 3) c.Image.sprite = moving ? _critter[1 + (int)c.Anim % 2] : _critter[(int)c.Anim % 2 == 0 ? 0 : 0];
            float alpha = c.Behaviour == CritterBehaviour.Ink ? Mathf.Clamp01(0.3f + c.Alarm * 0.8f) : 1f;
            c.Image.color = new Color(1f, 1f, 1f, alpha);
        }

        /// <summary>Elle a eu peur : chacune sa façon de s'en tirer.</summary>
        private void React(Critter c)
        {
            switch (c.Behaviour)
            {
                case CritterBehaviour.Hide:
                    c.Running = true;
                    c.Target = NearestRock(c.Position);
                    break;
                case CritterBehaviour.Dart:
                    c.Velocity = (c.Position - _netPos).normalized * 220f;
                    c.Alarm = 0.4f;
                    break;
                case CritterBehaviour.Ink:
                    AddInk(c.Position, c.Scale);
                    c.Position = RandomSpot();
                    c.Alarm = 0.3f;
                    break;
                default:
                    c.Hidden = Range(2.5f, 4.5f);   // enfouie dans le sable
                    break;
            }
        }

        private Vector2 NearestRock(Vector2 from)
        {
            Vector2 best = from;
            float d = float.MaxValue;
            foreach (Vector2 rock in _rocks)
            {
                float e = Vector2.Distance(rock, from);
                if (e < d) { d = e; best = rock; }
            }

            return best;
        }

        private float Range(float a, float b) => a + (float)_random.NextDouble() * (b - a);

        // ---------- Encre, épuisette ----------

        private void AddInk(Vector2 at, float scale)
        {
            Image ink = UiFactory.Plain(_poolRect, "Encre", Color.white);
            ink.sprite = _inkSprite;
            ink.rectTransform.anchorMin = ink.rectTransform.anchorMax = Vector2.zero;
            ink.rectTransform.anchoredPosition = at * Zoom;
            ink.rectTransform.sizeDelta = Vector2.one * 30f * Zoom * scale;
            _inks.Add((ink, 0f));
        }

        private void UpdateInks(float dt)
        {
            for (int i = _inks.Count - 1; i >= 0; i--)
            {
                (Image image, float age) = _inks[i];
                age += dt;
                if (age > 2.5f)
                {
                    Destroy(image.gameObject);
                    _inks.RemoveAt(i);
                    continue;
                }

                image.rectTransform.localScale = Vector3.one * (1f + age * 0.6f);
                image.color = new Color(1f, 1f, 1f, 1f - age / 2.5f);
                _inks[i] = (image, age);
            }
        }

        private void DrawNet()
        {
            float squeeze = _diving ? 0.9f : 1f;   // plongé, le cerceau s'enfonce un peu
            _netRect.anchoredPosition = _netPos * Zoom;
            _netRect.localScale = Vector3.one * squeeze;
            _netImage.color = _diving ? new Color(0.75f, 0.85f, 0.95f, 0.8f) : Color.white;   // sous l'eau : plus terne, on voit la bête
            _netRect.SetAsLastSibling();
        }

        private void Say(string text) => _message.text = text;

        private void RefreshTries() => _tries.text = $"Plongées : {_triesLeft}";

        // ---------- Construction ----------

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Interface de l'épuisette", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 14;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            _prompt = UiFactory.Label(root, "Invite épuisette", 32, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_prompt);
            _prompt.text = "Espace : sortir l'épuisette";
            UiFactory.Place(_prompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(900f, 50f));
            _prompt.gameObject.SetActive(false);

            Image window = UiFactory.Sliced(root, "Flaque", _skin != null ? _skin.Panel : null, _skin != null ? Color.white : new Color(0.08f, 0.12f, 0.19f));
            _window = window.gameObject;
            UiFactory.Center(window.rectTransform, new Vector2(0f, 0f), new Vector2(PoolWidth * Zoom + 60f, PoolHeight * Zoom + 230f));
            UiFactory.TitlePlaque(window.rectTransform, _skin, "Pêche à l'épuisette", 34, new Vector2(0f, PoolHeight * Zoom * 0.5f + 90f), new Vector2(460f, 64f), out _);

            Image pool = UiFactory.Plain(window.rectTransform, "Eau", Color.white);
            pool.sprite = _pool;
            _poolImage = pool;
            _poolRect = pool.rectTransform;
            UiFactory.Center(_poolRect, new Vector2(0f, 40f), new Vector2(PoolWidth * Zoom, PoolHeight * Zoom));
            _poolRect.pivot = Vector2.zero;   // coordonnées des bêtes et de l'épuisette depuis le coin bas gauche
            _poolRect.anchoredPosition = new Vector2(-PoolWidth * Zoom * 0.5f, 40f - PoolHeight * Zoom * 0.5f);
            pool.gameObject.AddComponent<RectMask2D>();

            _netImage = UiFactory.Plain(_poolRect, "Épuisette", Color.white);
            _netImage.sprite = _net;
            _netRect = _netImage.rectTransform;
            _netRect.anchorMin = _netRect.anchorMax = Vector2.zero;
            _netRect.pivot = new Vector2(18f / 60f, 42f / 60f);   // le centre du cerceau (dessin 60×60, TidePoolArt.NetInWater)
            _netRect.sizeDelta = Vector2.one * 60f * Zoom;

            _tries = UiFactory.Label(window.rectTransform, "Coups", 30, TextAnchor.MiddleLeft, new Color(1f, 0.84f, 0.3f));
            UiFactory.Bold(_tries);
            UiFactory.Place(_tries.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0.5f), new Vector2(34f, 92f), new Vector2(200f, 40f));
            _message = UiFactory.Label(window.rectTransform, "Message", 28, TextAnchor.MiddleCenter, Color.white);
            _message.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Place(_message.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(60f, 90f), new Vector2(-320f, 64f));
            Text help = UiFactory.Label(window.rectTransform, "Aide", 22, TextAnchor.MiddleRight, new Color(0.66f, 0.72f, 0.78f));
            help.text = $"Souris ou {KeyNames.Move} : bouger   •   Clic ou Espace (maintenus) : plonger   •   Échap : revenir";
            UiFactory.Place(help.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 38f), new Vector2(-80f, 30f));

            _inkSprite = MakeInk();

            // Le contour de la bête visée, et le cercle qui se remplit pendant la plongée.
            _ringSprite = MakeRing();
            _ringTarget = RingImage("Contour de la bête");
            _ring = RingImage("Cercle qui se remplit");
            _ring.type = Image.Type.Filled;
            _ring.fillMethod = Image.FillMethod.Radial360;
            _ring.fillOrigin = (int)Image.Origin360.Top;
            _ring.fillClockwise = true;
            _card = new CatchCard(root, _skin);   // par-dessus la flaque
        }

        private Image RingImage(string name)
        {
            Image ring = UiFactory.Plain(_poolRect, name, Color.white);
            ring.sprite = _ringSprite;
            ring.raycastTarget = false;
            ring.rectTransform.anchorMin = ring.rectTransform.anchorMax = Vector2.zero;
            ring.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            ring.enabled = false;
            return ring;
        }

        /// <summary>Anneau pixel art (64×64, trait de 5 px, bord sombre à l'extérieur pour se voir sur l'eau claire).</summary>
        private static Sprite MakeRing()
        {
            const int size = 64;
            var tex = new Texture2D(size, size) { filterMode = FilterMode.Point };
            for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32f, 32f));
                Color c = new Color(0f, 0f, 0f, 0f);
                if (d >= 26f && d < 31f) c = Color.white;
                else if (d >= 31f && d < 32f) c = new Color(0.1f, 0.12f, 0.18f, 0.8f);
                tex.SetPixel(x, y, c);
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
        }

        /// <summary>Nuage d'encre : rond sombre aux bords doux (fait au démarrage).</summary>
        private static Sprite MakeInk()
        {
            const int size = 32;
            var tex = new Texture2D(size, size) { filterMode = FilterMode.Point };
            for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(16f, 16f)) / 16f;
                float noise = Mathf.PerlinNoise(x * 0.3f, y * 0.3f) * 0.35f;
                float a = d + noise < 0.95f ? Mathf.Clamp01(0.95f - d - noise) * 1.6f : 0f;
                tex.SetPixel(x, y, new Color(0.10f, 0.08f, 0.14f, Mathf.Min(0.9f, a)));
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
        }
    }
}
