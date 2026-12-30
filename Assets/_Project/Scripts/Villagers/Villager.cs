using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Story;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Villagers
{
    /// <summary>
    /// Un habitant qui vit sa journée : la nuit chez lui (debout dans sa maison, <see cref="_indoor"/>), le jour dehors.
    /// À l'heure de sortie il apparaît devant sa porte et marche jusqu'à son coin préféré (<see cref="_anchor"/>), s'y
    /// balade (un point au hasard, une pause, un autre point), puis rentre à pied le soir. Un enfant suit son
    /// <see cref="_leader"/> au lieu de choisir ses propres buts. Il s'arrête et se tourne vers le joueur quand celui-ci
    /// est tout près ; on lui parle avec E (<see cref="UI.DialogueBox"/>). Images : celles du pêcheur, avec ses
    /// accessoires (<see cref="CharacterSprites.Build(CharacterLook, NpcExtras)"/>).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Villager : MonoBehaviour
    {
        private enum State { Home, Leaving, Out, Returning }

        private const float BodyRadius = 0.2f;
        private const float TalkDistance = 1.3f;
        private const float BoatTalkDistance = 1.9f;   // du bord de l'eau
        private const float FramesPerSecond = 6f;
        private const float VeilFramesPerSecond = 3f;

        [SerializeField] private VillagerProfile _profile;
        [SerializeField, Tooltip("Sa maison : il en sort le matin et y rentre le soir.")] private VillagerHouseBuilding _home;
        [SerializeField, Tooltip("L'habitant debout dans sa maison (affiché quand il est chez lui).")] private SpriteRenderer _indoor;
        [SerializeField, Tooltip("Centre de son coin préféré, sur l'île.")] private Vector2 _anchor;
        [SerializeField, Tooltip("Optionnel : un parent qu'il suit au lieu de se balader seul.")] private Villager _leader;
        [SerializeField] private Vector2 _leaderOffset = new Vector2(1.1f, -0.5f);
        [SerializeField, Tooltip("Sur l'eau, dans sa barque : il va et vient de gauche à droite, sans marcher.")] private bool _aboard;
        [SerializeField, Tooltip("Optionnel, sans pièce à visiter : la porte où il disparaît le soir.")] private Vector2 _doorstep;
        [SerializeField, Tooltip("Optionnel : le chemin de sa porte à son coin (il fait le tour du lac), repris à l'envers le soir.")]
        private Vector2[] _route = new Vector2[0];
        [SerializeField, Tooltip("Optionnel : ce qu'il regarde quand il s'arrête (son chevalet, son étal), dans le monde.")] private Vector2 _focus;
        [SerializeField, Tooltip("Optionnel : le traîneau à chiens qui le porte dans la journée.")] private DogSled _sled;
        [SerializeField, Tooltip("Optionnel : sa place devant l'igloo, les soirs de veillée (IglooBuild).")] private Vector2 _vigil;
        [SerializeField, Tooltip("L'entrée de l'igloo : il y dort après la veillée, et en sort le matin.")] private Vector2 _vigilDoor;
        [SerializeField, Tooltip("Où il se promène, pour le journal de quêtes.")] private string _whereabouts = "sur l'île";
        [SerializeField] private WorldMap _map;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DayNightCycle _clock;
        [SerializeField] private WeatherSystem _weather;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private int _seed = 1;

        [Header("Conservateur")]
        [SerializeField, Tooltip("Optionnel : l'aquarium où il travaille ; on lui parle dedans, et il y prend les nouvelles espèces du sac.")]
        private AquariumBuilding _aquarium;

        [Header("Commandes")]
        [SerializeField, Tooltip("Bulle « ! » : une nouvelle commande à écouter.")] private Sprite _exclamation;
        [SerializeField, Tooltip("Bulle vide où se pose la petite image du poisson demandé, quand on l'a dans le sac.")] private Sprite _fishBubble;

        private static readonly List<Villager> All = new List<Villager>();

        private SpriteRenderer _bubble;
        private SpriteRenderer _bubbleFish;
        private VillagerRequest _request;

        private SpriteRenderer _renderer;
        private CharacterSprites _sprites;
        private CharacterSprites[] _veil;   // le voile dans le vent, image par image (seulement une silhouette voilée)
        private System.Random _random;
        private State _state;
        private Vector2 _target;
        private Vector2 _facing = Vector2.down;
        private float _pause;
        private float _walkTime;
        private float _stuck;
        private bool _moving;
        private bool _talking;
        private int _leg;   // prochaine étape du chemin vers son coin
        private bool _keptVigil;   // il a veillé : il dort dans l'igloo
        private bool _wasDay;      // sans maison : pour voir le jour se lever

        /// <summary>Tous les habitants présents (pour trouver celui à qui parler).</summary>
        public static IReadOnlyList<Villager> Everyone => All;

        public string DisplayName => _profile != null ? _profile.DisplayName : name;

        public bool IsHome => _state == State.Home;

        /// <summary>Passe-t-il des commandes de poissons (a-t-il des zones préférées) ?</summary>
        public bool TakesOrders => _profile != null && _profile.Zones.Count > 0;

        private Vector2 DoorStep => _keptVigil ? _vigilDoor : _aboard ? _doorstep : _home != null ? (Vector2)_home.transform.position + Vector2.down * 0.7f : _doorstep != Vector2.zero ? _doorstep : _anchor;

        /// <summary>« sur l'île », « au bord du lac »… : pour le journal de quêtes.</summary>
        public string Whereabouts => _whereabouts;

        private float Hour => _clock != null ? _clock.Hour : 12f;

        public bool IsTalking => _talking;

        /// <summary>La veillée devant l'igloo a lieu en ce moment, et il y est attendu.</summary>
        private bool Vigil => _vigil != Vector2.zero && _profile != null && IglooBuild.IsVigil(Hour, _profile.HomeHour);

        /// <summary>Son traîneau le porte : il est là, tourné dans le sens de la marche.</summary>
        public void Ride(Vector2 at, Vector2 facing)
        {
            if (_scripted) return;
            transform.position = at;
            if (!_talking) _facing = facing;
        }

        private void OnEnable() => All.Add(this);

        private void OnDisable() => All.Remove(this);

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _random = new System.Random(_seed);
            // Jamais sur l'eau : un coin préféré posé dans l'eau glisse sur la terre (ou le ponton) la plus proche.
            _anchor = Standable(_anchor);
            if (_profile != null)
            {
                _sprites = CharacterSprites.Build(_profile.Look, _profile.Extras);
                if (_profile.Extras != null && _profile.Extras.HasVeil) _veil = WindInVeil();
                if (_indoor != null) _indoor.sprite = _sprites.Down[0];
                _request = VillagerRequests.Get(_profile.Id);
                EnsureRequest();
            }

            BuildBubble();

            // Au lancement, chacun est déjà là où il doit être : dans son coin le jour, chez lui la nuit.
            if (IsOutsideTime())
            {
                _state = State.Out;
                _leg = _route.Length;
                transform.position = SpawnPoint();
                _pause = VillagerSchedule.PauseSeconds(_random, 0.5f, 3f);
                _target = NextWanderTarget();
            }
            else
            {
                _state = State.Home;
            }

            _wasDay = IsDay;
            ApplyVisibility();
            ApplySprite();
        }

        private CharacterSprites[] WindInVeil()
        {
            var frames = new CharacterSprites[CharacterPainter.VeilFrames];
            for (int i = 0; i < frames.Length; i++) frames[i] = CharacterSprites.Build(_profile.Look, _profile.Extras.Swaying(i));
            return frames;
        }

        private bool IsDay => _profile == null || VillagerSchedule.IsOutside(Hour, _profile.LeaveHour, _profile.HomeHour);

        private void Update()
        {
            if (_sprites == null)
            {
                return;
            }

            if (_scripted)
            {
                // Mis en scène (l'arrivée du pêcheur) : il ne fait que ce que la scène lui dit.
                _moving = false;
                if (_scriptTarget.HasValue && Walk(_scriptTarget.Value, Time.deltaTime, forceArrive: true)) _scriptTarget = null;
                if (_moving) _walkTime += Time.deltaTime;
                else _walkTime = 0f;
                _renderer.enabled = !_scriptHidden;
                ApplySprite();
                return;
            }

            float dt = Time.deltaTime;
            bool outsideTime = IsOutsideTime();

            // La nuit tombée, celui qui n'est pas encore rentré (trajet long, coincé) rentre d'un coup chez lui
            // (sauf en pleine conversation : il rentrera juste après).
            if (_state != State.Home && !_talking && !Homeless && !_keptVigil && !Vigil && VillagerSchedule.IsDark(Hour))
            {
                transform.position = DoorStep;
                _state = State.Home;
            }

            // Sans maison, il ne sort jamais de chez lui : c'est le lever du jour qui lui donne une nouvelle commande.
            if (Homeless)
            {
                if (IsDay && !_wasDay) NewDay();
                _wasDay = IsDay;
            }

            _moving = false;
            switch (_state)
            {
                case State.Home:
                    if (outsideTime)
                    {
                        if (!Vigil) NewDay();
                        _state = State.Leaving;
                        transform.position = DoorStep;
                        _leg = _keptVigil ? _route.Length : 0;   // de l'igloo, il va tout droit à son coin
                        _target = _leader != null ? (Vector2)_leader.transform.position + _leaderOffset : _anchor;
                        _facing = Vector2.down;
                        _keptVigil = false;
                    }

                    break;

                case State.Leaving:
                    if (!outsideTime) BeginReturn();
                    else if (Frozen()) break;
                    else if (_leg < _route.Length)
                    {
                        if (Walk(_route[_leg], dt, forceArrive: true)) _leg++;
                    }
                    else if (Walk(_target, dt, forceArrive: true)) { _state = State.Out; _pause = VillagerSchedule.PauseSeconds(_random, _profile.MinPause, _profile.MaxPause); }
                    break;

                case State.Out:
                    if (_sled != null && _sled.Carries(outsideTime && !Vigil)) break;
                    if (Vigil)
                    {
                        KeepVigil(dt);
                        break;
                    }

                    if (_keptVigil && outsideTime)
                    {
                        // Le jour s'est levé pendant la veillée (le pêcheur a dormi).
                        _keptVigil = false;
                        NewDay();
                        _target = NextWanderTarget();
                    }

                    if (!outsideTime)
                    {
                        BeginReturn();
                        break;
                    }

                    if (Frozen()) break;
                    if (_leader != null) _target = (Vector2)_leader.transform.position + _leaderOffset;
                    if (_pause > 0f)
                    {
                        _pause -= dt;
                        if (_focus != Vector2.zero) _facing = _focus - (Vector2)transform.position;
                        break;
                    }

                    if (Walk(_target, dt, forceArrive: false))
                    {
                        _pause = _leader != null ? 0.4f : VillagerSchedule.PauseSeconds(_random, _profile.MinPause, _profile.MaxPause);
                        _target = NextWanderTarget();
                    }

                    break;

                case State.Returning:
                    if (outsideTime) { _state = State.Out; _target = NextWanderTarget(); }
                    else if (Frozen()) break;
                    else if (_leg > 0)
                    {
                        if (Walk(_route[_leg - 1], dt, forceArrive: true)) _leg--;
                    }
                    else if (Walk(DoorStep, dt, forceArrive: true)) _state = State.Home;
                    break;
            }

            if (_moving) _walkTime += dt;
            else _walkTime = 0f;
            ApplyVisibility();
            ApplySprite();
            UpdateBubble();
        }

        /// <summary>Un nouveau jour : une nouvelle commande s'il a été servi la veille.</summary>
        private void NewDay()
        {
            if (_request == null) return;
            _request.DoneToday = false;
            EnsureRequest();
        }

        /// <summary>Il rejoint sa place devant l'igloo et y reste, tourné vers la lumière.</summary>
        private void KeepVigil(float dt)
        {
            _keptVigil = true;
            _leg = 0;   // il ira dormir droit dans l'igloo
            if (Frozen()) return;
            if (Walk(_vigil, dt, forceArrive: true)) _facing = _vigilDoor - _vigil;
        }

        private bool _scripted;
        private const float ScriptSpeed = 3.8f;
        private bool _scriptHidden;
        private Vector2? _scriptTarget;

        /// <summary>Une scène prend la main sur lui : il apparaît là, et n'obéit plus qu'à <see cref="ScriptWalk"/>.</summary>
        public void BeginScript(Vector2 at)
        {
            _scripted = true;
            _scriptHidden = false;
            _scriptTarget = null;
            _state = State.Out;
            transform.position = at;
        }

        /// <summary>Il marche vers ce point (null : il s'arrête). <see cref="ScriptArrived"/> passe à vrai une fois arrivé.</summary>
        public void ScriptWalk(Vector2? target) => _scriptTarget = target;

        public bool ScriptArrived => !_scriptTarget.HasValue;

        public void ScriptFace(Vector2 direction) => _facing = direction;

        public void ScriptHide(bool hidden) => _scriptHidden = hidden;

        /// <summary>Fin de la scène : il reprend sa vie, depuis ce point.</summary>
        public void EndScript(Vector2 at)
        {
            _scripted = false;
            _scriptTarget = null;
            _scriptHidden = false;
            transform.position = at;
            _target = NextWanderTarget();
            _pause = 1f;
        }

        /// <summary>Dehors seulement aux heures de sortie, et jamais une fois la nuit tombée ; sans maison (le cartographe), toujours dehors.</summary>
        private bool IsOutsideTime() => Homeless || Vigil || !VillagerSchedule.IsDark(Hour) && (_profile == null || VillagerSchedule.IsOutside(Hour, _profile.LeaveHour, _profile.HomeHour));

        private void BeginReturn()
        {
            _state = State.Returning;
            _pause = 0f;
        }

        /// <summary>Arrêté pendant qu'on lui parle, ou quand le joueur est tout près (il se tourne vers lui).</summary>
        private bool Frozen()
        {
            if (_talking) return true;
            if (_player == null || InteriorBuilding.Occupied != null) return false;
            Vector2 toPlayer = (Vector2)_player.transform.position - (Vector2)transform.position;
            float near = _aboard ? BoatTalkDistance : 0.9f;
            if (toPlayer.sqrMagnitude > near * near) return false;
            _facing = _aboard ? Vector2.down : toPlayer;   // dans sa barque, jamais de dos
            return true;
        }

        private Vector2 NextWanderTarget()
        {
            if (_leader != null) return (Vector2)_leader.transform.position + _leaderOffset;
            for (int attempt = 0; attempt < 12; attempt++)
            {
                Vector2 candidate = VillagerSchedule.WanderTarget(_random, _anchor, _profile != null ? _profile.WanderRadius : 4f);
                if (_aboard) candidate.y = _anchor.y;
                if (Fits(candidate)) return candidate;
            }

            return _anchor;
        }

        /// <summary>Peut-il se tenir là ? Dans sa barque, partout.</summary>
        private bool Fits(Vector2 at) => _aboard || _map == null || _map.CanStandAt(at, BodyRadius);

        private Vector3 SpawnPoint()
        {
            Vector2 spot = _leader != null ? _anchor + _leaderOffset : _anchor;
            return Fits(spot) ? (Vector3)spot : (Vector3)Standable(DoorStep);
        }

        /// <summary>Sans maison (le cartographe) : toujours dehors, il ne rentre jamais.</summary>
        private bool Homeless => _home == null && _indoor == null && _doorstep == Vector2.zero;

        /// <summary>Le point praticable (terre ou ponton) le plus proche, en cercles de plus en plus larges ; le point lui-même s'il l'est.</summary>
        private Vector2 Standable(Vector2 point)
        {
            if (Fits(point)) return point;
            for (float r = 0.5f; r <= 8f; r += 0.5f)
            {
                int steps = Mathf.CeilToInt(r * 8f);
                for (int i = 0; i < steps; i++)
                {
                    float a = i * Mathf.PI * 2f / steps;
                    Vector2 candidate = point + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                    if (_map.CanStandAt(candidate, BodyRadius)) return candidate;
                }
            }

            return point;
        }

        /// <summary>
        /// Un pas vers <paramref name="target"/> (d'abord tout droit, sinon en glissant le long de l'obstacle). Vrai une fois
        /// arrivé. Bloqué trop longtemps : un trajet obligé (sortie, retour) saute au but, une balade change de but.
        /// </summary>
        private bool Walk(Vector2 target, float dt, bool forceArrive)
        {
            Vector2 position = transform.position;
            Vector2 toTarget = target - position;
            // Mené par une scène (l'arrivée), il marche d'un bon pas, presque comme le joueur.
            float step = (_scripted ? ScriptSpeed : _profile != null ? _profile.Speed : 1.6f) * dt;
            if (toTarget.magnitude <= Mathf.Max(step, 0.05f))
            {
                if (Fits(target)) transform.position = target;   // jamais un dernier pas sur l'eau
                _stuck = 0f;
                return true;
            }

            Vector2 move = toTarget.normalized * step;
            foreach (Vector2 attempt in new[] { move, new Vector2(move.x, 0f), new Vector2(0f, move.y) })
            {
                if (attempt.sqrMagnitude < 1e-6f) continue;
                Vector2 next = position + attempt;
                if (Fits(next))
                {
                    transform.position = next;
                    _facing = attempt;
                    _moving = true;
                    _stuck = 0f;
                    return false;
                }
            }

            _stuck += dt;
            if (_stuck < 1.5f) return false;
            _stuck = 0f;
            if (forceArrive)
            {
                transform.position = Standable(target);
                return true;
            }

            _target = NextWanderTarget();
            return false;
        }

        private void ApplyVisibility()
        {
            bool home = _state == State.Home;
            _renderer.enabled = !home;
            if (_indoor != null) _indoor.enabled = home && !_keptVigil;   // après la veillée, il dort dans l'igloo
        }

        private void ApplySprite()
        {
            if (_veil != null)
            {
                _sprites = _veil[(int)(Time.time * VeilFramesPerSecond) % _veil.Length];
                if (_indoor != null) _indoor.sprite = _sprites.Down[0];
            }

            Sprite[] frames;
            switch (PlayerAnimator.DirectionOf(_facing))
            {
                case SpriteDirection.Up: frames = _sprites.Up; break;
                case SpriteDirection.Left: frames = _sprites.Left; break;
                case SpriteDirection.Right: frames = _sprites.Right; break;
                default: frames = _sprites.Down; break;
            }

            _renderer.sprite = _moving && !_aboard ? frames[PlayerAnimator.WalkFrameIndex(_walkTime, FramesPerSecond, frames.Length)] : frames[0];
        }

        /// <summary>Le joueur peut-il lui parler : dehors tout près de lui, ou chez lui quand le joueur est dans sa maison.</summary>
        public bool CanTalk(Vector2 playerFeet, out float distance)
        {
            distance = float.MaxValue;
            if (_state == State.Home)
            {
                if (_keptVigil || _indoor == null || _home == null || !_home.IsPlayerInside) return false;
                distance = Vector2.Distance(playerFeet, _indoor.transform.position);
            }
            else
            {
                if (InteriorBuilding.Occupied != (InteriorBuilding)_aquarium) return false;   // le conservateur, seulement dans son aquarium
                distance = Vector2.Distance(playerFeet, transform.position);
            }

            return distance <= (_aboard ? BoatTalkDistance : TalkDistance);
        }

        /// <summary>Commence une conversation : se tourne vers le joueur et choisit ses répliques.</summary>
        public string[] Talk(Vector2 playerFeet)
        {
            _talking = true;
            if (_state != State.Home)
            {
                _facing = _aboard ? Vector2.down : playerFeet - (Vector2)transform.position;
                ApplySprite();
            }

            string id = _profile != null ? _profile.Id : name;
            var context = new DialogueContext
            {
                FirstMeeting = !VillagerMemory.HasMet(id),
                Raining = _weather != null && _weather.Rain > 0.3f,
                Night = Hour >= 19f || Hour < 6f,
                AquariumSpecies = _progress != null && _progress.Aquarium != null ? _progress.Aquarium.SpeciesCount : 0,
            };
            VillagerMemory.MarkMet(id);
            var pages = new List<string>(VillagerDialogue.Pick(_profile != null ? _profile.Lines : null, context, _random.Next()));
            // Mamie Rose pendant la quête « Introduction » : le perroquet commun remplace sa commande du jour.
            bool granny = id == IntroQuest.Granny && GrannyLines(pages, context.FirstMeeting);
            bool waiting = _request != null && !_request.DoneToday;
            string requestLine = granny ? null : RequestLine(context.FirstMeeting);
            if (requestLine != null)
            {
                if (!context.FirstMeeting) pages.Clear();   // la commande remplace la réplique du jour
                pages.Add(requestLine);
            }

            // La première commande de l'introduction : un petit plus, et la suite chez le marchand.
            if (id == IntroQuest.FirstCustomer && IntroQuest.Active && !IntroQuest.OrderServed && waiting && _request.DoneToday)
            {
                IntroQuest.MarkOrderServed();
                _progress.Wallet.Add(IntroQuest.FirstOrderBonus);
                pages.Add($"Et ça, c'est pour ta première commande sur l'île ! (+{IntroQuest.FirstOrderBonus} pièces)");
                pages.Add("Avec une si vieille canne, tu as du mérite... Le marchand vient de sortir les siennes. Va donc y jeter un oeil !");
                pages.Add("(Nouvel objectif : acheter la « Canne légère » au marchand.)");
            }

            // Camille vient de recevoir son modèle : son tableau avance.
            if (id == LakePainting.Painter && waiting && _request.DoneToday) pages.AddRange(LakePainting.Advance());

            // Une commande servie à Ha Long : deux lanternes de plus sur la passerelle.
            if (LanternFestival.Lives(id) && waiting && _request.DoneToday) pages.AddRange(LanternFestival.Advance());

            // Une commande servie sur la banquise : l'igloo de Nuka monte d'un rang.
            if (IglooBuild.Lives(id) && waiting && _request.DoneToday) pages.AddRange(IglooBuild.Advance());

            // Une commande servie au bord du fleuve Amazone : le potager flottant d'Iara pousse d'une étape.
            if (FloatingGarden.Lives(id) && waiting && _request.DoneToday) pages.AddRange(FloatingGarden.Advance());

            // Une commande servie dans les fjords : la barque d'Ingrid avance d'une étape.
            if (BoatRebuild.Lives(id) && waiting && _request.DoneToday) pages.AddRange(BoatRebuild.Advance());

            // Une commande servie sur la Côte des Squelettes : le fanal du cargo avance d'une étape.
            if (WreckLight.Lives(id) && waiting && _request.DoneToday) pages.AddRange(WreckLight.Advance());

            // Une commande servie aux Maldives : le jardin de corail pousse d'une étape.
            if (CoralNursery.Lives(id) && waiting && _request.DoneToday) pages.AddRange(CoralNursery.Advance());

            // Une commande servie sur la Grande Barrière : la tortue Crêpe va mieux.
            if (TurtleCare.Lives(id) && waiting && _request.DoneToday) pages.AddRange(TurtleCare.Advance());

            // Une commande servie dans la baie d'Izu : une carpe de plus dans le bassin du sanctuaire.
            if (KoiBasin.Lives(id) && waiting && _request.DoneToday) pages.AddRange(KoiBasin.Advance());

            // Chiyo donne son épuisette à qui n'en a pas encore.
            string[] gift = _profile != null ? _profile.Lines.NetGift : null;
            if (gift != null && gift.Length > 0 && _progress != null && _progress.ReceiveNet()) pages.AddRange(gift);
            else if (gift != null && gift.Length > 0 && _progress != null) PearlLines(pages, context.FirstMeeting);

            // Le cartographe donne sa pelle, puis suit la chasse au trésor.
            string[] shovel = _profile != null ? _profile.Lines.ShovelGift : null;
            if (shovel != null && shovel.Length > 0 && _progress != null) TreasureLines(pages, shovel);

            // Le conservateur prend les nouvelles espèces du sac pour les bassins.
            if (_aquarium != null && _progress != null) CuratorLines(pages, context.FirstMeeting);

            return pages.ToArray();
        }

        public void EndTalk() => _talking = false;

        /// <summary>
        /// Le conservateur : il installe les nouvelles espèces du sac dans leurs bassins, puis dit où en est l'aquarium ;
        /// pendant la quête « Introduction » (<see cref="IntroQuest"/>), il guide le pêcheur étape par étape. La quête passe
        /// avant le sac, sauf au tout début, quand rapporter des espèces est justement la quête.
        /// </summary>
        private void CuratorLines(List<string> pages, bool firstMeeting)
        {
            int need = IntroQuest.Species;
            int before = _aquarium.TotalProgress(out _);
            bool questFirst = (IntroQuest.Active && before >= need) || (IntroQuest.Done && !IntroQuest.AquariumGiven);
            var lines = new List<string>();   // la quête
            var sack = new List<string>();    // les espèces du sac
            var names = new List<string>();
            bool deposited = false, critters = CritterStudy.HasAny(_progress.Bag);
            foreach (CaughtFish carried in _progress.Bag.Fish) deposited |= carried.IsFish;
            bool nightFishNow = false, nightFishWanted = IntroQuest.Active && IntroQuest.BaitBought && IntroQuest.NightFishAsked;
            if (deposited)
            {
                DepositResult result = _aquarium.Deposit();
                FishSpecies single = null;
                foreach (CaughtFish fish in result.NewSpecies)
                {
                    if (fish.Species == null) continue;
                    if (questFirst && nightFishWanted && fish.Species.Id == IntroQuest.NightFish) nightFishNow = true;   // annoncé par la quête, pas deux fois
                    else { names.Add(fish.Species.CommonName); single = fish.Species; }
                }

                if (names.Count == 1) sack.Add($"Oh ! Une nouvelle espèce : {single.Definite()}. Je l'installe tout de suite dans son bassin.");
                else if (names.Count > 1) sack.Add($"{names.Count} nouvelles espèces ! {string.Join(", ", names)}. Je les installe tout de suite dans leurs bassins.");
                else if (!nightFishNow) sack.Add("Hmm... Toutes ces espèces sont déjà dans nos bassins.");

                if (result.LeftInBag > 0)
                {
                    sack.Add(result.LeftInBag > 1
                        ? $"Les {result.LeftInBag} autres poissons, garde-les : le marchand t'en donnera un bon prix."
                        : "L'autre poisson, garde-le : le marchand t'en donnera un bon prix.");
                }
            }

            if (critters && IntroQuest.Done) sack.Add("Et ces petites bêtes, dans ton sac ? La Dr Hina Teva, au laboratoire, sera ravie de les étudier.");

            int shown = _aquarium.TotalProgress(out int total);
            string bait = IntroQuest.SecondBaitName(_progress);
            if (IntroQuest.Active)
            {
                if (shown < need)
                {
                    // Étape 1 : les premières espèces.
                    int missing = need - shown;
                    if (deposited) lines.Add(missing > 1 ? $"Encore {missing} espèces différentes, et ce hall reprendra vie." : "Plus qu'une espèce différente, et ce hall reprendra vie !");
                }
                else if (before < need)
                {
                    lines.Add("Trois espèces ! Regarde-moi ce hall : on dirait qu'il respire à nouveau.");
                    IntroQuest.MarkShopOpen();
                    if (!IntroQuest.BaitBought)
                    {
                        // Étape 2 : les doublons et le marchand.
                        lines.Add("Écoute bien : quand tu pêcheras une espèce que j'ai déjà, ne la relâche pas. Va voir le marchand, à la boutique : il rachète les doublons, et il vient de rouvrir.");
                        lines.Add($"Avec tes pièces, achète-toi un nouvel appât : « {bait} ». Ton ver de terreau n'attire que les petits poissons ; avec ça, de plus gros viendront. Puis reviens me voir.");
                        lines.Add($"(Nouvel objectif : acheter « {bait} » au marchand.)");
                        // Le carnet s'affiche en grand dès que la conversation se ferme (UI/KeepsakeGift).
                        if (MenuAccess.NotebookDue) lines.Add("Ah, et tu l'as bien mérité : mon carnet de poissons. Tout ce que je sais d'eux est écrit dedans.");
                    }
                    else
                    {
                        AskNightFish(lines, bait);
                    }
                }
                else if (!IntroQuest.BaitBought)
                {
                    lines.Add($"Le marchand t'attend, à la boutique : vends-lui tes doublons, et achète-lui « {bait} ». Puis reviens me voir.");
                }
                else if (!IntroQuest.NightFishAsked)
                {
                    AskNightFish(lines, bait);
                }
                else if (nightFishNow)
                {
                    // Étape 4 réussie : il a trouvé l'info dans son carnet.
                    lines.Add("Le mérou paon ! Regarde-le, on dirait qu'il a toujours vécu dans ce bassin.");
                    lines.Add("Tu as compris le secret : chaque poisson a ses heures et ses goûts. Tout est écrit dans ton carnet.");
                    AskGranny(lines);
                }
                else if (!_progress.Aquarium.Contains(IntroQuest.NightFish))
                {
                    lines.Add("Toujours pas de mérou paon ? Prends ton temps, la nuit est à toi. Et ton carnet dit tout ce qu'il faut savoir sur lui.");
                }
                else if (!IntroQuest.GrannyAsked)
                {
                    AskGranny(lines);
                }
                else if (!IntroQuest.GrannyServed)
                {
                    lines.Add("Mamie Rose t'attend, dans sa chaumière. Elle sera tellement contente de te voir !");
                }
                else if (!IntroQuest.OrdersExplained)
                {
                    // Étape 5 terminée : les commandes de tous les jours.
                    lines.Add("Mamie Rose te fait dire merci ? Et elle t'a donné la besace de son mari ! Ça faisait des années qu'elle n'avait pas mangé de poisson frais. Tu lui as fait un beau cadeau.");
                    lines.Add("Tu sais, elle n'est pas la seule. Chaque jour, les habitants de Mahana ont une envie de poisson : une bulle au-dessus de leur tête te dira laquelle.");
                    lines.Add("Apporte-leur ce qu'ils demandent, ils te paieront bien. Et une île où l'on mange du poisson frais, c'est une île qui revit.");
                    lines.Add("Commence donc par Hinano : elle se promène devant l'aquarium, avec son fils. Tu verras un « ! » au-dessus de sa tête.");
                    lines.Add("(Les commandes du jour s'affichent dans ton journal, avec les quêtes quotidiennes.)");
                    lines.Add("(Nouvel objectif : servir la commande d'Hinano.)");
                    IntroQuest.MarkOrdersExplained();
                    GiveFirstOrder();
                }
                else if (!IntroQuest.OrderServed)
                {
                    lines.Add("Hinano t'attend devant l'aquarium. Un « ! », une envie de poisson : ce n'est pas plus compliqué que ça !");
                }
                else if (!IntroQuest.RodBought(_progress))
                {
                    lines.Add("Le marchand a sorti ses cannes ? Prends la « Canne légère » : c'est la meilleure amie des débutants.");
                }
                else if (!IntroQuest.RodTried)
                {
                    lines.Add("Une canne légère ! Essaie-la donc sur un poisson nerveux, un de ceux qui donnent des coups de tête : un chirurgien, un sergent-major...");
                }
                else if (!IntroQuest.LighthouseAsked)
                {
                    lines.Add("Alors, cette canne ? Chacune a son caractère : la bonne canne pour le bon poisson, voilà tout le métier.");
                    AskLighthouse(lines);
                }
                else if (!IntroQuest.LegendSeen)
                {
                    lines.Add("Alors, ces baleines ? Monte au phare une nuit, et regarde dans la longue-vue : la mer est si belle sous la lune.");
                }
                else if (!IntroQuest.LegendTold)
                {
                    TellLegend(lines);
                }
                else
                {
                    lines.Add("La Dr Hina Teva t'attend au laboratoire. Raconte-lui ce que tu as vu au phare.");
                }
            }
            else if (IntroQuest.Done && !IntroQuest.HouseKeyGiven)
            {
                // Après la scientifique : la clé de la maison, et une vraie nuit.
                lines.Add("Alors, la Dr Teva t'a confié Tuna ? Ça ne m'étonne pas d'elle... Ni de toi.");
                lines.Add("Tu sais, depuis ton arrivée, tu as abattu un sacré travail. Les bassins se remplissent, Mamie Rose mange du poisson frais, et l'île recommence à sourire.");
                lines.Add("Pour te remercier, j'ai quelque chose pour toi. La maison au toit de tuiles, celle du vieux Marco, est vide depuis qu'il a quitté l'île. Tiens, voici la clé : elle est à toi.");
                lines.Add("Il a laissé son vieux coffre de marin, le bleu, à droite de la porte. Jettes-y un oeil : s'il y a quelque chose d'utile, garde-le.");
                lines.Add("Un vrai lit, ça te changera du sable ! Tu y dormiras, et tu pourras te reposer entre deux pêches.");
                lines.Add("(Tu reçois la clé de ta maison.)");
                lines.Add("Allez, assez travaillé pour aujourd'hui. Rentre dormir, et repasse me voir demain matin : j'aurai quelque chose de grand à te confier.");
                lines.Add("(Nouvel objectif : dormir dans ta maison.)");
                IntroQuest.MarkHouseKeyGiven();
            }
            else if (IntroQuest.Done && !IntroQuest.Slept)
            {
                lines.Add("Encore debout ? Rentre dormir ! Ta maison est celle au toit de tuiles. On parlera demain matin.");
            }
            else if (IntroQuest.Done && !IntroQuest.AquariumGiven)
            {
                // Au matin : la première salle de l'aquarium à remplir. La vendeuse de l'animalerie déboule juste après (PetSeller).
                lines.Add("Ah, te voilà ! Alors, bien dormi ? Ça vaut mieux que le sable, pas vrai ?");
                lines.Add("Bon, au travail : chaque étage de l'aquarium est une salle, une par région du monde. On commence par la première, celle de Mahana.");
                lines.Add("Remplis ses bassins avec toutes les espèces de l'île. Quand elle sera complète, on passera à la suivante.");
                lines.Add("(Nouvelle quête : Remplir l'aquarium.)");
                IntroQuest.MarkAquariumGiven();
            }
            else if (names.Count > 0)
            {
                lines.Add(shown >= total
                    ? "Et voilà... L'aquarium est complet. Toutes les espèces du monde, ici, à Mahana. Merci."
                    : $"L'aquarium compte maintenant {shown} espèces sur {total}.");
            }

            if (!questFirst) lines.InsertRange(0, sack);
            else if (sack.Count > 0)
            {
                if (names.Count > 0 || (deposited && !nightFishNow)) lines.Add("Bon, voyons maintenant ce que tu as dans ton sac...");
                lines.AddRange(sack);
            }

            if (lines.Count == 0) return;
            if (!firstMeeting) pages.Clear();
            pages.AddRange(lines);
        }

        /// <summary>
        /// Étape 3 : après l'appât, le mérou paon : il ne sort que la nuit, et le soir tombe aussitôt (<see cref="IntroHours"/>).
        /// </summary>
        /// <summary>Étape 8 : il donne la clé du phare et envoie voir les baleines de nuit, du haut du phare (Tuna y surgira).</summary>
        private static void AskLighthouse(List<string> lines)
        {
            lines.Add("Tu l'as bien mérité : tiens, voici la clé du phare. Il y a une longue-vue tout en haut, sur la galerie.");
            lines.Add("Les nuits de pleine lune, on y voit passer les baleines à bosse. Elles soufflent, elles sautent... Un spectacle !");
            lines.Add("Va donc y jeter un oeil, ce soir. Et raconte-moi ce que tu as vu.");
            lines.Add("(Nouvel objectif : observer la mer depuis le phare, de nuit.)");
            IntroQuest.MarkLighthouseAsked();
        }

        /// <summary>Le joueur raconte l'attaque ; le conservateur raconte la légende de Tuna, la murène du lagon.</summary>
        private static void TellLegend(List<string> lines)
        {
            lines.Add("(Tu lui racontes la bête qui a jailli sous la lune, la gueule pleine de crocs, et la baleine avalée tout entière.)");
            lines.Add("(Le conservateur pâlit.)");
            lines.Add("Une baleine... d'un seul coup ?");
            lines.Add("Alors il est revenu. Assieds-toi, je vais te raconter ce que racontaient les anciens de Mahana.");
            lines.Add("Il y a très longtemps, une murène vivait dans le lagon. Pas une murène comme les autres : plus longue qu'une pirogue, avec des dents comme des harpons. On l'appelait Tuna.");
            lines.Add("Tuna gardait la passe. Tant qu'il dormait au fond, le lagon était plein de poissons, et les pêcheurs le remerciaient par des offrandes de corail.");
            lines.Add("Ils avaient même sculpté une idole à son image, l'Idole de corail. Mais une nuit de tempête, elle s'est brisée, et ses morceaux ont roulé au fond de la mer.");
            lines.Add("Depuis, le gardien ne dort plus que d'un oeil. Les filets sont revenus vides, et les pêcheurs sont partis, un par un...");
            lines.Add("Mamie Rose te dira que ce sont des histoires de grand-mère. Mais aucune histoire de grand-mère n'avale une baleine.");
            lines.Add("Mais je ne suis qu'un vieux gardien de poissons. Pour Tuna, il te faut quelqu'un de plus savant que moi.");
            lines.Add("Va voir la Dr Hina Teva, au laboratoire. Elle étudie les légendes de la mer depuis des années : raconte-lui ce que tu as vu.");
            lines.Add("(Nouvel objectif : parler à la scientifique, au laboratoire.)");
            IntroQuest.MarkLegendTold();
        }

        private static void AskGranny(List<string> lines)
        {
            lines.Add("Au fait, tu connais Mamie Rose ? Elle vit dans la chaumière. Depuis que les pêcheurs sont partis, plus personne ne lui apporte de poisson frais...");
            lines.Add("Va donc la voir. Ça lui ferait tellement plaisir.");
            lines.Add("(Nouvel objectif : rendre visite à Mamie Rose.)");
            IntroQuest.MarkGrannyAsked();
        }

        /// <summary>
        /// Mamie Rose pendant la quête « Introduction » : elle demande un perroquet commun, puis le prend (sauf le premier
        /// de l'espèce, à garder pour l'aquarium) et renvoie au conservateur. Vrai si elle a parlé de la quête.
        /// </summary>
        private bool GrannyLines(List<string> pages, bool firstMeeting)
        {
            if (!IntroQuest.GrannyWaiting || _progress == null) return false;
            FishSpecies fish = FindSpecies(IntroQuest.GrannyFish);
            string name = fish != null ? SpeciesGrammar.Lower(fish.CommonName) : "perroquet commun";
            bool feminine = fish != null && fish.Feminine;
            string a = feminine ? "une" : "un", that = feminine ? "cette" : "ce", first = feminine ? "première" : "premier";
            if (!firstMeeting) pages.Clear();
            if (!IntroQuest.GrannyVisited)
            {
                pages.Add("Le conservateur t'envoie ? Un pêcheur, sur Mahana... Ça alors ! Ça fait des années que je n'ai pas cuisiné un bon poisson.");
                pages.Add($"Tu m'apporterais {a} {name} ? Mon défunt mari en pêchait tous les dimanches. Je le faisais griller avec du citron vert...");
                pages.Add($"(Nouvel objectif : apporter {a} {name} à Mamie Rose.)");
                IntroQuest.MarkGrannyVisited();
                return true;
            }

            bool exposed = _progress.Aquarium != null && _progress.Aquarium.Contains(IntroQuest.GrannyFish);
            int slot = RequestRules.DeliverySlot(_progress.Bag.Fish, IntroQuest.GrannyFish, exposed);
            if (slot >= 0)
            {
                int reward = fish != null ? RequestRules.Reward(fish.BasePrice, fish.Rarity) : 20;
                _progress.Bag.RemoveAt(slot);
                _progress.Wallet.Add(reward);
                pages.Add($"{(feminine ? "Une" : "Un")} {name} ! Oh, mon petit... Tu me rappelles de si bons souvenirs.");
                pages.Add($"Tiens, pour ta peine. Et va remercier le conservateur de ma part, veux-tu ? (+{reward} pièces)");
                if (_progress.Gear.Level(Gear.GearCategory.Bag) == 0)
                {
                    pages.Add("Et ton sac, il est minuscule ! Prends la besace de mon mari : elle a vu plus de poissons que toi et moi réunis.");
                    pages.Add("(Tu reçois une besace : une place de plus pour tes poissons.)");
                    _progress.ReceiveBag();
                }

                pages.Add("(Nouvel objectif : retourner voir le conservateur.)");
                IntroQuest.MarkGrannyServed();
            }
            else if (slot == RequestRules.KeepForAquarium)
            {
                pages.Add($"C'est ton {first} {name} ? Alors garde-le pour l'aquarium, mon petit : le conservateur serait si content ! Rapporte-m'en un autre.");
            }
            else
            {
                pages.Add($"Alors, {that} {name} ? Mon citron vert t'attend !");
            }

            return true;
        }

        private static void AskNightFish(List<string> lines, string bait)
        {
            int number = Object.FindAnyObjectByType<UI.FishIndex>() is UI.FishIndex index ? index.NumberOf(IntroQuest.NightFish) : 0;
            lines.Add($"Alors, « {bait} » ? Tu vois : quelques doublons, un peu de matériel, et tout devient possible.");
            lines.Add("J'ai un vieux rêve, tu sais : revoir un mérou paon dans le grand bassin. Un poisson splendide, couvert de points bleus.");
            lines.Add("Mais il dort toute la journée, caché dans son trou, et ne chasse que la nuit. Tiens, justement : le soir tombe.");
            lines.Add(number > 0
                ? $"Chaque poisson a ses heures : c'est écrit dans ton carnet. Le mérou paon, c'est le numéro {number} de l'île Mahana."
                : "Chaque poisson a ses heures : c'est écrit dans ton carnet, page de l'île Mahana.");
            lines.Add("(Nouvel objectif : pêcher un mérou paon et le rapporter au conservateur.)");
            IntroQuest.MarkNightFishAsked();
        }

        /// <summary>Le cartographe : la pelle la première fois, puis où en sont les trésors, et le leurre de légende pour les dix.</summary>
        private void TreasureLines(List<string> pages, string[] shovelGift)
        {
            TreasureHunt hunt = _progress.Treasures;
            if (!IntroQuest.IslandOpen) return;   // une chose à la fois : la chasse au trésor attend la fin de l'introduction
            if (hunt.ReceiveShovel())
            {
                pages.AddRange(shovelGift);
                return;
            }

            if (hunt.Complete && hunt.ClaimReward())
            {
                pages.Clear();
                pages.AddRange(_profile.Lines.TreasureReward);
                Gear.Bait lure = null;
                if (_progress.BaitCatalog != null)
                {
                    foreach (Gear.Bait bait in _progress.BaitCatalog.Baits) if (bait != null && bait.Universal) lure = bait;
                }

                if (lure != null)
                {
                    _progress.Baits.Add(lure.Id, 0);
                    _progress.Baits.Equip(lure.Id);
                    pages.Add($"(Tu reçois le « {lure.DisplayName} ». Il est accroché à ta ligne.)");
                }

                return;
            }

            if (hunt.RewardGiven) return;
            pages.Clear();
            pages.Add(hunt.DugCount == 0
                ? "Aucun trésor encore ? Pêche, encore et encore. Les bouteilles finissent toujours par mordre."
                : $"{hunt.DugCount} trésor{(hunt.DugCount > 1 ? "s" : string.Empty)} sur {TreasureLore.Count}. Continue, il en reste {TreasureLore.Count - hunt.DugCount} sous la terre du monde.");
        }

        /// <summary>Chiyo enfile les perles rapportées : pour chacune, elle la reconnaît et raconte un souvenir.</summary>
        private void PearlLines(List<string> pages, bool firstMeeting)
        {
            List<string> threaded = _progress.Pearls.ThreadAll();
            if (threaded.Count == 0) return;
            if (!firstMeeting) pages.Clear();   // les perles remplacent la réplique du jour
            foreach (string zone in threaded)
            {
                string name = PearlLore.NameOf(zone);
                pages.Add($"Oh... {char.ToUpper(name[0])}{name.Substring(1)}. Tu l'as retrouvée. Donne, que je l'enfile.");
                pages.Add(PearlLore.MemoryOf(zone));
            }

            int left = PearlLore.Count - _progress.Pearls.ThreadedCount;
            pages.Add(left > 0
                ? $"Plus que {left} perle{(left > 1 ? "s" : string.Empty)} et mon collier sera complet."
                : "Mon collier... complet. Merci. Va en baie d'Ha Long, à la grotte au pied de la montagne. Les lanternes t'attendent. Tu comprendras.");
        }

        // ---------- Commandes ----------

        /// <summary>L'espèce demandée par la commande en cours (null s'il n'y en a pas).</summary>
        /// <summary>Où le trouver sur la carte : dehors, là où il est ; chez lui, devant sa porte.</summary>
        public Vector2 MapPosition => _state == State.Home ? DoorStep : (Vector2)transform.position;

        /// <summary>L'habitant qui a cet identifiant (null s'il n'est pas là).</summary>
        public static Villager ById(string id)
        {
            foreach (Villager villager in All) if (villager.Id == id) return villager;
            return null;
        }

        /// <summary>Cet habitant vit-il dans cette maison ?</summary>
        public static bool LivesIn(string id, VillagerHouseBuilding house)
        {
            Villager resident = ById(id);
            return resident != null && resident._home == house;
        }

        /// <summary>L'introduction lui donne sa première commande, un poisson facile.</summary>
        private static void GiveFirstOrder()
        {
            VillagerRequest order = VillagerRequests.Get(IntroQuest.FirstCustomer);
            order.SpeciesId = IntroQuest.FirstOrderFish;
            order.Asked = false;
            order.DoneToday = false;
        }

        public string Id => _profile != null ? _profile.Id : name;

        public FishSpecies RequestedSpecies =>
            _request != null && _request.IsOpen && IntroQuest.OrdersOpen(Id) && !(IntroQuest.GrannyWaiting && _profile != null && _profile.Id == IntroQuest.Granny)
                ? FindSpecies(_request.SpeciesId) : null;

        /// <summary>Son portrait de face (pour la liste des quêtes).</summary>
        public Sprite Portrait => _sprites != null ? _sprites.Down[0] : null;

        /// <summary>Où en est sa commande, pour la liste des quêtes.</summary>
        public QuestStatus Quest
        {
            get
            {
                FishSpecies species = RequestedSpecies;
                if (species == null) return _request != null && _request.DoneToday ? QuestStatus.ServedToday : QuestStatus.None;
                if (!_request.Asked) return QuestStatus.NotHeard;
                int slot = DeliverySlot(species);
                return slot >= 0 ? QuestStatus.Ready : slot == RequestRules.KeepForAquarium ? QuestStatus.KeepForAquarium : QuestStatus.Fishing;
            }
        }

        /// <summary>La zone où se pêche le poisson demandé (parmi ses zones préférées).</summary>
        public string RequestZoneName
        {
            get
            {
                FishSpecies species = RequestedSpecies;
                if (species == null || _profile == null) return string.Empty;
                foreach (FishingZone zone in KnownZones())
                {
                    if (zone == null) continue;
                    foreach (FishingZone.SpeciesEntry entry in zone.Species)
                    {
                        if (entry.Species == species) return zone.DisplayName;
                    }
                }

                return string.Empty;
            }
        }

        /// <summary>
        /// Les zones dont il peut demander un poisson : ses préférées, si on en a la licence ; sinon, le lagon de Mahana.
        /// </summary>
        private List<FishingZone> OrderZones()
        {
            var zones = new List<FishingZone>();
            Voyage voyage = Voyage.Instance;
            foreach (FishingZone zone in _profile.Zones)
            {
                if (zone != null && (voyage == null || voyage.Licensed(zone))) zones.Add(zone);
            }

            if (zones.Count == 0 && _profile.Zones.Count > 0 && voyage != null) zones.Add(voyage.Home);
            return zones;
        }

        /// <summary>Toutes les zones où peut vivre le poisson commandé : ses préférées, et le lagon de Mahana.</summary>
        private IEnumerable<FishingZone> KnownZones()
        {
            foreach (FishingZone zone in _profile.Zones) yield return zone;
            if (Voyage.Instance != null) yield return Voyage.Instance.Home;
        }

        /// <summary>Le poisson commandé vit-il dans une zone où l'on a le droit de pêcher ?</summary>
        private bool Reachable(string speciesId)
        {
            if (Voyage.Instance == null) return true;
            foreach (FishingZone zone in KnownZones())
            {
                if (zone == null || !Voyage.Instance.Licensed(zone)) continue;
                foreach (FishingZone.SpeciesEntry entry in zone.Species)
                {
                    if (entry.Species != null && entry.Species.Id == speciesId) return true;
                }
            }

            return false;
        }

        /// <summary>Une commande s'il n'en a pas et n'a pas déjà été servi aujourd'hui (espèce de ses zones préférées).</summary>
        private void EnsureRequest()
        {
            if (_request == null || _request.DoneToday || _profile == null) return;
            if (_request.IsOpen && !Reachable(_request.SpeciesId)) _request.SpeciesId = null;
            if (_request.IsOpen) return;
            var candidates = new List<FishSpecies>();
            foreach (FishingZone zone in OrderZones())
            {
                if (zone == null) continue;
                foreach (FishingZone.SpeciesEntry entry in zone.Species) candidates.Add(entry.Species);
            }

            FishSpecies species = RequestRules.PickSpecies(_random, candidates);
            _request.SpeciesId = species != null ? species.Id : null;
            _request.Asked = false;
        }

        private FishSpecies FindSpecies(string id)
        {
            if (_profile == null) return null;
            foreach (FishingZone zone in KnownZones())
            {
                if (zone == null) continue;
                foreach (FishingZone.SpeciesEntry entry in zone.Species)
                {
                    if (entry.Species != null && entry.Species.Id == id) return entry.Species;
                }
            }

            return null;
        }

        /// <summary>Où en est la commande quand on lui parle : il la demande, la prend (et paie), ou la rappelle.</summary>
        private string RequestLine(bool firstMeeting)
        {
            FishSpecies species = RequestedSpecies;
            if (species == null || _profile == null) return null;
            VillagerLines lines = _profile.Lines;
            string name = species.CommonName;
            if (!_request.Asked)
            {
                _request.Asked = true;
                return Line(lines.Ask, name, 0);
            }

            int slot = DeliverySlot(species);
            if (slot >= 0)
            {
                int reward = RequestRules.Reward(species.BasePrice, species.Rarity);
                _progress.Bag.RemoveAt(slot);
                _progress.Wallet.Add(reward);
                _request.SpeciesId = null;
                _request.Asked = false;
                _request.DoneToday = true;
                return Line(lines.Thanks, name, reward) + $" (+{reward} pièces)";
            }

            if (slot == RequestRules.KeepForAquarium) return Line(lines.KeepIt, name, 0);
            return !firstMeeting && _random.Next(2) == 0 ? Line(lines.Waiting, name, 0) : null;
        }

        private string Line(string[] options, string fish, int coins)
        {
            if (options == null || options.Length == 0) return null;
            return string.Format(options[_random.Next(options.Length)], fish, coins);
        }

        private int DeliverySlot(FishSpecies species)
        {
            if (_progress == null || _progress.Bag == null) return RequestRules.NoFish;
            bool exposed = _progress.Aquarium != null && _progress.Aquarium.Contains(species.Id);
            return RequestRules.DeliverySlot(_progress.Bag.Fish, species.Id, exposed);
        }

        private void BuildBubble()
        {
            var bubbleObject = new GameObject($"Bulle de {DisplayName}");
            _bubble = bubbleObject.AddComponent<SpriteRenderer>();
            _bubble.sortingOrder = 100;   // devant tout (papillons, feuillages)
            var fishObject = new GameObject("Poisson demandé");
            fishObject.transform.SetParent(bubbleObject.transform, false);
            _bubbleFish = fishObject.AddComponent<SpriteRenderer>();
            _bubbleFish.sortingOrder = 101;
            bubbleObject.SetActive(false);
        }

        /// <summary>« ! » : une commande pas encore écoutée ; le poisson : on a dans le sac de quoi le servir.</summary>
        private void UpdateBubble()
        {
            if (_bubble == null) return;
            FishSpecies species = RequestedSpecies;
            bool ask = species != null && !_request.Asked;
            bool ready = species != null && _request.Asked && DeliverySlot(species) >= 0;
            bool visible = (ask || ready) && !_talking && (_state != State.Home || (!_keptVigil && _indoor != null && _home != null && _home.IsPlayerInside));
            _bubble.gameObject.SetActive(visible);
            if (!visible) return;

            _bubble.sprite = ask ? _exclamation : _fishBubble;
            Transform body = _state == State.Home ? _indoor.transform : transform;
            float height = _profile != null && _profile.Extras != null && _profile.Extras.Child ? 1.35f : 1.65f;
            float bob = Mathf.Round(Mathf.Sin(Time.time * 3f) * 1.5f) / 16f;
            _bubble.transform.position = body.position + new Vector3(0f, height + bob, 0f);

            _bubbleFish.gameObject.SetActive(ready && species.MiniSprite != null);
            if (ready && species.MiniSprite != null)
            {
                _bubbleFish.sprite = species.MiniSprite;
                Vector2 size = species.MiniSprite.bounds.size;
                float scale = Mathf.Min(1.0f / Mathf.Max(0.01f, size.x), 0.6f / Mathf.Max(0.01f, size.y));
                _bubbleFish.transform.localScale = Vector3.one * scale;
                _bubbleFish.transform.localPosition = new Vector3(0f, (3f + 6.5f) / 16f, 0f) - (Vector3)(species.MiniSprite.bounds.center * scale);
            }
        }
    }
}
