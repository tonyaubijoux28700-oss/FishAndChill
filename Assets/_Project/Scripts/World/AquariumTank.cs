using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Les pensionnaires du bassin : une miniature animée par espèce déposée (<see cref="FishSpecies.MiniFrames"/>, déjà à
    /// sa taille d'affichage, 32 px par case). Les poissons nagent d'un bord à l'autre en battant de la queue, font des
    /// demi-tours en douceur (le dessin se rétrécit puis se retourne), accélèrent parfois d'un coup de queue et changent
    /// de profondeur ; les petites espèces nagent en banc (quelques copies qui suivent la première). Chacun vit sur un
    /// des trois plans du bassin (<see cref="AquariumMath.PlaneTint"/> : celui du fond est plus sombre et plus bleu).
    /// Les crustacés, reptiles et amphibiens coulent jusqu'au sable, y marchent en bougeant les pattes et s'arrêtent
    /// de temps en temps. Un nouveau venu arrive par la surface.
    /// Dans une grande vitre (<see cref="AquariumHabitats"/>), chaque espèce reste dans son milieu, à sa hauteur au-dessus
    /// du relief ; certains dessins sont agrandis, la murène garde son trou, le rémora suit son requin.
    /// </summary>
    public sealed class AquariumTank : MonoBehaviour
    {
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private AquariumBuilding _building;

        [SerializeField, Tooltip("Zone dont les espèces vivent dans ce bassin (vide = toutes).")]
        private FishingZone _zone;

        [SerializeField, Tooltip("Eau du bassin, relative au coin de la salle.")]
        private Rect _area = new Rect(2.4f, 12.4f, 25.2f, 4.4f);

        [SerializeField, Tooltip("Ordre d'affichage des poissons : entre le fond du bassin et la vitre.")]
        private int _sortingOrder = -4;

        [SerializeField, Min(0.1f)] private float _minSpeed = 0.6f;
        [SerializeField, Min(0.1f)] private float _maxSpeed = 1.6f;

        [SerializeField, Tooltip("Couleur de l'eau, vers laquelle tirent les poissons du fond du bassin.")]
        private Color _water = new Color(0.10f, 0.30f, 0.44f);

        [SerializeField, Tooltip("Grande vitre : les milieux et la place de chaque espèce (vide : tout le bassin pour tous).")]
        private AquariumHabitats _habitats;

        private const float TurnSeconds = 0.35f;

        /// <summary>Lenteur du flottement des poissons d'un banc autour de leur place.</summary>
        private const float SchoolDriftSpeed = 0.18f;

        /// <summary>Temps immobile devant la vitre avant qu'un curieux ne vienne voir (secondes).</summary>
        private const float CuriousWait = 1.5f;

        /// <summary>Distance jusqu'où un poisson remarque le joueur (cases).</summary>
        private const float CuriousReach = 9f;

        /// <summary>Hauteur où se met un curieux (0 au fond, 1 en surface) : à hauteur du regard du joueur.</summary>
        private const float CuriousDepth = 0.3f;

        private float _stillTime;
        private float _curiousCooldown;
        private Vector2 _lastVisitor;
        private float _visitorX;

        /// <summary>Distance au bord où un poisson commence à freiner avant son demi-tour (cases).</summary>
        private const float BrakeDistance = 1.6f;
        private const float FramesPerSecond = 6f;

        private sealed class Swimmer
        {
            public CaughtFish Specimen;
            public SpriteRenderer Renderer;
            public Sprite[] Frames;
            public bool OnBottom;      // crustacés, reptiles, amphibiens : au fond, ils marchent sans nager
            public int Plane;          // 0 fond, 1 milieu, 2 devant
            public float Direction;
            public float Facing;       // sens du dessin, qui suit Direction au bout du demi-tour
            public float TurnTimer;
            public float Speed;
            public float Burst;        // coup de queue : vitesse en plus, qui retombe
            public float Depth;
            public float TargetDepth;
            public float Phase;
            public float Clock;
            public float NextTurn;
            public float NextBurst;
            public float PauseTimer;   // ceux du fond, et ceux qui picorent ou guettent, s'arrêtent de temps en temps
            public float MoveTimer;    // temps de nage avant la prochaine pause
            public float Velocity;     // vitesse du moment, qui rattrape la vitesse voulue (départs et arrêts en douceur)
            public Vector2 Position;   // position exacte (le sprite, lui, est calé au pixel)
            public Swimmer Leader;     // banc : la copie suit ce poisson
            public Vector2 Offset;     // place dans le banc, par rapport au premier
            public float Seed;         // banc : son flottement autour de sa place, propre à chacun
            public float WaveTimer = -1f;   // banc : attente avant de tourner à son tour (-1 : rien en cours)
            public bool Curious;       // vient voir le joueur arrêté devant la vitre
            public float CuriousTimer; // temps qu'il reste à le regarder
            public float CuriousSide;  // où il se met par rapport au joueur (cases)
            public float CuriousRest;  // après une visite, il retourne à ses affaires un moment avant de revenir
            public float Closeness;    // 0 à sa place, 1 tout contre la vitre (plus grand, plus net, devant les autres)
            public int BaseOrder;
            public Color BaseColor, FrontColor;
            public AquariumHabitats.Place Place;   // grande vitre : sa place (null dans un bassin ordinaire)
            public int Rank;           // rang parmi les espèces de son milieu
            public Vector2 SchoolHalf; // demi-taille du banc, pour que les copies ne s'entassent pas au bord
        }

        private readonly Dictionary<string, Swimmer> _swimmers = new Dictionary<string, Swimmer>();
        private readonly List<Swimmer> _all = new List<Swimmer>();
        private System.Random _random = new System.Random(7);

        public int SwimmerCount => _swimmers.Count;

        private readonly List<CaughtFish> _residents = new List<CaughtFish>();

        /// <summary>Les espèces du bassin, dans l'ordre d'arrivée (une par espèce, sans les copies des bancs).</summary>
        public IReadOnlyList<CaughtFish> Residents => _residents;

        /// <summary>La zone exposée dans ce bassin (null : toutes).</summary>
        public FishingZone Zone => _zone;

        /// <summary>Eau du bassin, en coordonnées du monde.</summary>
        public Rect WorldArea => _building.WorldRect(_area);

        /// <summary>Grande vitre à plusieurs milieux, presque aussi haute que l'écran.</summary>
        public bool IsWindow => _habitats != null;

        /// <summary>Hauteur du sable sous la zone de nage (ceux du fond y posent les pattes).</summary>
        private const float SandBelowSwimArea = 0.3f;

        private void Start()
        {
            if (_progress == null || _building == null)
            {
                enabled = false;
                return;
            }

            _progress.EnsureCreated();
            _progress.Aquarium.Changed += Sync;
            Sync();
        }

        private void OnDestroy()
        {
            if (_progress != null && _progress.Aquarium != null)
            {
                _progress.Aquarium.Changed -= Sync;
            }
        }

        /// <summary>
        /// Le pensionnaire sous ce point du monde (le plus en avant s'ils se chevauchent), ou null : pour la fiche de
        /// la vue de près.
        /// </summary>
        public CaughtFish SpecimenAt(Vector2 world)
        {
            Swimmer best = null;
            foreach (Swimmer s in _all)
            {
                if (s.Renderer.sprite == null || !s.Renderer.bounds.Contains(new Vector3(world.x, world.y, s.Renderer.bounds.center.z))) continue;
                if (best == null || s.Plane > best.Plane) best = s;
            }

            return best != null ? best.Specimen : null;
        }

        /// <summary>Où est ce pensionnaire (le premier du banc), pour l'encadrer dans la vue de près.</summary>
        public bool BoundsOf(CaughtFish specimen, out Bounds bounds)
        {
            bounds = default;
            if (specimen == null || !_swimmers.TryGetValue(specimen.SpeciesId, out Swimmer s)) return false;
            bounds = s.Renderer.bounds;
            return true;
        }

        /// <summary>Ajoute un pensionnaire (et son banc) pour chaque espèce arrivée dans l'aquarium.</summary>
        private void Sync()
        {
            foreach (CaughtFish specimen in _progress.Aquarium.Specimens)
            {
                if (specimen.Species == null || _swimmers.ContainsKey(specimen.SpeciesId) || !LivesHere(specimen.Species))
                {
                    continue;
                }

                Swimmer leader = CreateSwimmer(specimen, null, Vector2.zero);
                _swimmers.Add(specimen.SpeciesId, leader);
                _residents.Add(specimen);
                Vector2 size = leader.Renderer.sprite != null ? (Vector2)leader.Renderer.sprite.bounds.size : Vector2.one;
                int school = leader.Place != null ? leader.Place.School : AquariumMath.SchoolSize(size.x, leader.OnBottom);
                for (int i = 1; i < school; i++)
                {
                    Vector2 offset;
                    if (leader.Place != null)
                    {
                        // À fleur d'eau ou sur le sable : tous sur une ligne ; en pleine eau : en banc.
                        bool afloat = leader.Place.Behaviour == TankBehaviour.Surface, line = afloat || leader.OnBottom;
                        offset = (line ? AquariumMath.LineSlot(i, size.x) : AquariumMath.SchoolSlot(i, school, size))
                                 + new Vector2(Range(-0.12f, 0.12f), afloat ? 0f : Range(-0.08f, 0.08f));
                        leader.SchoolHalf = Vector2.Max(leader.SchoolHalf, new Vector2(Mathf.Abs(offset.x), Mathf.Abs(offset.y)));
                    }
                    else
                    {
                        offset = new Vector2(-0.35f * i - Range(0f, 0.25f), Range(-0.35f, 0.35f));
                    }

                    CreateSwimmer(specimen, leader, offset);
                }
            }

            LinkEscorts();
        }

        /// <summary>Le rémora se colle sous son requin dès que les deux sont là.</summary>
        private void LinkEscorts()
        {
            foreach (Swimmer swimmer in _swimmers.Values)
            {
                if (swimmer.Leader != null || swimmer.Place == null || swimmer.Place.Behaviour != TankBehaviour.Escort || swimmer.Place.Host == null
                    || !_swimmers.TryGetValue(swimmer.Place.Host.Id, out Swimmer host) || host.Renderer.sprite == null || swimmer.Renderer.sprite == null)
                {
                    continue;
                }

                swimmer.Leader = host;
                swimmer.Offset = new Vector2(0f, -host.Renderer.sprite.bounds.extents.y * 0.62f - swimmer.Renderer.sprite.bounds.extents.y * 0.5f);
            }
        }

        /// <summary>Où cette espèce nage : son coin de son milieu dans une grande vitre, tout le bassin sinon.</summary>
        private Rect HomeOf(Swimmer swimmer, Rect area)
        {
            if (swimmer.Place == null || _habitats.Habitats.Count == 0) return area;
            Vector2 spot = swimmer.Place.Spot;
            if (swimmer.Place.Behaviour == TankBehaviour.Perch) return new Rect(area.xMin + spot.x - PerchHalf, area.yMin, PerchHalf * 2f, area.height);
            Vector2 span = _habitats.Habitats[Mathf.Clamp(swimmer.Place.Habitat, 0, _habitats.Habitats.Count - 1)].Span;
            span = spot.y > spot.x && swimmer.Place.Behaviour != TankBehaviour.Hole ? spot : AquariumMath.Territory(span, swimmer.Rank, swimmer.SchoolHalf.x, swimmer.Frames[0] != null ? swimmer.Frames[0].bounds.size.x : 0f);
            // Un coin trop étroit pour la bête la ferait buter sans cesse aux deux bords (demi-tours en boucle) : il
            // s'élargit autour de son milieu jusqu'à sa longueur plus de quoi nager.
            float body = swimmer.Frames[0] != null ? swimmer.Frames[0].bounds.size.x : 1f;
            float room = span.y - span.x - swimmer.SchoolHalf.x * 2f, need = body + MinSwimRoom;
            float left = area.xMin + span.x + swimmer.SchoolHalf.x;
            if (room < need)
            {
                left = Mathf.Clamp(left + room * 0.5f - need * 0.5f, area.xMin, area.xMax - need);
                room = need;
            }

            return new Rect(left, area.yMin, room, area.height);
        }

        /// <summary>Hauteur du relief sous ce point (le bas du bassin sans milieux).</summary>
        private float GroundAt(float worldX, Rect area) => area.yMin + (_habitats != null ? Mathf.Max(0f, _habitats.Ground(worldX - area.xMin)) : 0f);

        /// <summary>Place pour nager en plus de sa longueur, dans le coin d'une espèce (cases).</summary>
        private const float MinSwimRoom = 4f;

        /// <summary>Demi-longueur du perchoir d'une bête posée.</summary>
        private const float PerchHalf = 1.9f;

        /// <summary>L'eau où l'on nage : sous la surface quand la vitre la montre.</summary>
        private Rect SwimArea
        {
            get
            {
                Rect area = WorldArea;
                if (_habitats != null && _habitats.Surface > 0f) area.height = Mathf.Min(area.height, _habitats.Surface);
                return area;
            }
        }

        private float Range(float min, float max) => min + (float)_random.NextDouble() * (max - min);

        private bool LivesHere(FishSpecies species)
        {
            if (_zone == null)
            {
                return true;
            }

            foreach (FishingZone.SpeciesEntry entry in _zone.Species)
            {
                if (entry.Species == species)
                {
                    return true;
                }
            }

            return false;
        }

        private Swimmer CreateSwimmer(CaughtFish specimen, Swimmer leader, Vector2 offset)
        {
            FishSpecies species = specimen.Species;
            Rect area = SwimArea;
            bool onBottom = species.Kind.LivesOnBottom();
            var go = new GameObject($"{species.Kind.DisplayName()} - {species.CommonName}");
            go.transform.SetParent(transform, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            Sprite[] frames = species.MiniFrames != null && species.MiniFrames.Length > 0 ? species.MiniFrames : new[] { species.MiniSprite };
            AquariumHabitats.Place place = null;
            Color water = _water;
            if (_habitats != null)
            {
                place = leader != null ? leader.Place : _habitats.PlaceOf(species, frames[0] != null ? frames[0].bounds.size.x : 1f, onBottom);
                if (place.Frames != null && place.Frames.Length > 0) frames = place.Frames;
                if (place.Habitat < _habitats.Habitats.Count) water = _habitats.Habitats[place.Habitat].Water;
                onBottom = place.Behaviour == TankBehaviour.Bottom || place.Behaviour == TankBehaviour.Perch;
            }

            renderer.sprite = frames[0];
            int plane = leader != null ? leader.Plane : place != null ? place.Plane : onBottom ? 2 : _random.Next(3);
            // Grande vitre : les plus proches passent devant les plus lointains.
            renderer.sortingOrder = _sortingOrder + (place != null ? plane - 1 : 0);
            renderer.color = AquariumMath.PlaneTint(plane, water);

            float direction = leader != null ? leader.Direction : _random.NextDouble() < 0.5 ? -1f : 1f;
            var swimmer = new Swimmer
            {
                Specimen = specimen,
                Renderer = renderer,
                Frames = frames,
                OnBottom = onBottom,
                Plane = plane,
                Direction = direction,
                Facing = direction,
                Speed = onBottom ? Range(0.15f, 0.35f) : Range(_minSpeed, _maxSpeed) * AquariumMath.PlaneSpeed(plane),
                Depth = 1f,                                   // arrive par la surface (et coule au fond)
                TargetDepth = onBottom ? 0f : AquariumMath.DepthInPlane(plane, (float)_random.NextDouble()),
                Phase = Range(0f, 10f),
                Clock = Range(0f, 1f),
                NextTurn = Range(3f, 9f),
                MoveTimer = Range(0.5f, 2f),
                Seed = Range(0f, 100f),
                NextBurst = Range(4f, 12f),
                Leader = leader,
                Offset = offset,
                Place = place,
                Rank = place != null ? _habitats.RankOf(place) : 0,
                BaseOrder = renderer.sortingOrder,
                BaseColor = renderer.color,
                FrontColor = AquariumMath.PlaneTint(2, water),
            };

            if (place != null) swimmer.TargetDepth = NextDepth(swimmer);
            Rect home = HomeOf(swimmer, area);
            float x = leader != null ? leader.Position.x + offset.x : Mathf.Lerp(home.xMin + 1f, home.xMax - 1f, (float)_random.NextDouble());
            swimmer.Position = new Vector2(x, area.yMax);
            if (place != null && place.Behaviour == TankBehaviour.Hole) swimmer.Position = area.position + place.Spot;
            go.transform.position = swimmer.Position;
            _all.Add(swimmer);
            return swimmer;
        }

        private void Update()
        {
            Rect area = SwimArea;
            float dt = Time.deltaTime;
            UpdateCuriosity(area, dt);
            foreach (Swimmer swimmer in _all)
            {
                if (swimmer.Leader != null) Follow(swimmer, area, dt);
                else if (swimmer.Place != null && swimmer.Place.Behaviour == TankBehaviour.Hole) Peek(swimmer, area, dt);
                else Swim(swimmer, HomeOf(swimmer, area), area, dt);
                Draw(swimmer, dt);
            }
        }

        /// <summary>Hauteur de nage suivante : entre celles de l'espèce, ou selon son plan dans un bassin ordinaire.</summary>
        private float NextDepth(Swimmer swimmer)
        {
            float roll = (float)_random.NextDouble();
            if (swimmer.Place == null) return AquariumMath.DepthInPlane(swimmer.Plane, roll);
            return swimmer.OnBottom ? 0f : Mathf.Lerp(swimmer.Place.Depth.x, swimmer.Place.Depth.y, roll);
        }

        /// <summary>La murène respire dans son trou : elle sort un peu la tête, puis la rentre.</summary>
        private static void Peek(Swimmer swimmer, Rect area, float dt)
        {
            swimmer.Phase += dt * 0.8f;
            swimmer.Clock += dt * 0.35f;
            swimmer.Direction = swimmer.Facing = 1f;
            swimmer.TurnTimer = 0f;
            swimmer.Position = area.position + swimmer.Place.Spot + new Vector2(Mathf.Sin(swimmer.Phase) * 0.09f, 0f);
        }

        private void Swim(Swimmer swimmer, Rect area, Rect tank, float dt)
        {
            float halfWidth = swimmer.Renderer.sprite != null ? swimmer.Renderer.sprite.bounds.extents.x : 0.5f;
            float halfHeight = swimmer.Renderer.sprite != null ? swimmer.Renderer.sprite.bounds.extents.y : 0.3f;
            Vector2 position = swimmer.Position;

            // Ceux du fond ne bougent qu'une fois posés, et font des pauses.
            bool settled = !swimmer.OnBottom || swimmer.Depth <= 0f;
            if (swimmer.OnBottom && settled)
            {
                swimmer.PauseTimer -= dt;
            }

            AquariumGait gait = AquariumGait.For(swimmer.Place != null ? swimmer.Place.Gait : SwimGait.Normal);
            bool walking = settled && (!swimmer.OnBottom || swimmer.PauseTimer <= 0f);
            swimmer.Renderer.enabled = true;
            if (swimmer.Curious)
            {
                ApproachVisitor(swimmer, tank, halfWidth, ref position, dt);
            }
            else if (walking)
            {
                // Allure : ceux qui picorent ou guettent s'arrêtent, puis repartent.
                float target = swimmer.OnBottom ? swimmer.Speed : swimmer.Speed * gait.Speed;
                if (!swimmer.OnBottom && gait.Pauses)
                {
                    if (swimmer.PauseTimer > 0f)
                    {
                        swimmer.PauseTimer -= dt;
                        target = 0f;
                        if (swimmer.PauseTimer <= 0f) swimmer.MoveTimer = Range(gait.MoveMin, gait.MoveMax);
                    }
                    else
                    {
                        swimmer.MoveTimer -= dt;
                        if (swimmer.MoveTimer <= 0f)
                        {
                            swimmer.PauseTimer = Range(gait.PauseMin, gait.PauseMax);
                            if (_random.NextDouble() < 0.4) swimmer.TargetDepth = NextDepth(swimmer);
                        }
                    }
                }

                // Coup de queue de temps en temps : il file, puis ralentit.
                swimmer.NextBurst -= dt;
                if (!swimmer.OnBottom && gait.Bursts && swimmer.NextBurst <= 0f)
                {
                    swimmer.Burst = swimmer.Speed * 1.8f;
                    swimmer.NextBurst = Range(5f, 14f);
                }

                swimmer.Burst = Mathf.MoveTowards(swimmer.Burst, 0f, dt * swimmer.Speed * 1.6f);
                if (target > 0f) target += swimmer.Burst;

                // Virage en douceur : il ralentit en approchant du bord, puis se retourne.
                float ahead = swimmer.Facing > 0f ? area.xMax - halfWidth - position.x : position.x - area.xMin - halfWidth;
                if (!swimmer.OnBottom && ahead >= 0f) target *= AquariumGait.EdgeBrake(ahead, BrakeDistance);
                if (swimmer.TurnTimer > 0f) target *= 0.3f;
                // Pendant un demi-tour, il finit d'abord sa lancée du côté où il regarde encore : jamais à reculons.
                float accel = swimmer.OnBottom ? 99f : Mathf.Max(0.4f, swimmer.Speed * 1.5f);
                swimmer.Velocity = Mathf.MoveTowards(swimmer.Velocity, target, accel * dt);
                position.x += swimmer.Facing * swimmer.Velocity * dt;

                // Hors de son coin (il revient de la vitre) : il y retourne en nageant, sans sauter.
                bool outside = position.x > area.xMax - halfWidth + 0.05f || position.x < area.xMin + halfWidth - 0.05f;
                swimmer.NextTurn -= dt;
                bool atEdge = position.x >= area.xMax - halfWidth - 0.02f || position.x <= area.xMin + halfWidth + 0.02f;
                if (outside)
                {
                    float back = position.x > area.center.x ? -1f : 1f;
                    if (back != swimmer.Direction && swimmer.TurnTimer <= 0f)
                    {
                        swimmer.Direction = back;
                        swimmer.TurnTimer = TurnSeconds;
                    }
                }
                else if (atEdge || swimmer.NextTurn <= 0f)
                {
                    float before = swimmer.Direction;
                    swimmer.Direction = position.x > area.center.x ? -1f : 1f;
                    if (!atEdge && swimmer.TurnTimer <= 0f)
                    {
                        swimmer.Direction = -before;
                    }

                    if (swimmer.Direction != before)
                    {
                        swimmer.TurnTimer = TurnSeconds;
                        // En repartant, il monte ou descend un peu : il glisse en biais au lieu de rester à plat.
                        if (!swimmer.OnBottom) swimmer.TargetDepth = NextDepth(swimmer);
                    }

                    swimmer.NextTurn = Range(gait.TurnMin, gait.TurnMax);
                    if (swimmer.OnBottom) swimmer.PauseTimer = Range(1f, 4f);   // un temps d'arrêt
                    position.x = Mathf.Clamp(position.x, area.xMin + halfWidth, area.xMax - halfWidth);
                }
            }

            // Profondeur : les poissons ondulent ; ceux du fond coulent jusqu'au sable puis y restent posés.
            float climb = swimmer.OnBottom ? 0.6f : swimmer.Curious || (swimmer.Place != null && swimmer.Depth > swimmer.Place.Depth.y) ? 0.3f : gait.Climb;
            swimmer.Depth = Mathf.MoveTowards(swimmer.Depth, swimmer.TargetDepth, dt * climb);
            swimmer.Phase += dt * (1.5f + swimmer.Speed);
            float yMin = area.yMin + halfHeight - (swimmer.OnBottom ? SandBelowSwimArea : 0f);
            float yMax = area.yMax - halfHeight;
            if (swimmer.Place != null)
            {
                // Au-dessus du relief ; ceux du fond glissent sur le sable, entre la vitre et le relief.
                float ground = GroundAt(position.x, tank);
                yMin = swimmer.OnBottom ? Mathf.Lerp(tank.yMin, ground, 0.45f) : ground + halfHeight + swimmer.SchoolHalf.y;
                if (swimmer.Place.Behaviour == TankBehaviour.Perch) yMin = tank.yMin + swimmer.Place.Spot.y;
                yMax = Mathf.Max(yMin, yMax - swimmer.SchoolHalf.y);
                if (swimmer.Place.Behaviour == TankBehaviour.Surface) yMin = yMax = tank.yMax - 0.14f;   // la ligne d'eau à hauteur des yeux
            }

            float wobble = swimmer.OnBottom ? 0f : Mathf.Sin(swimmer.Phase) * gait.Wobble;
            position.y = Mathf.Lerp(yMin, yMax, swimmer.Depth) + wobble;
            swimmer.Position = position;
            swimmer.Clock += dt * (swimmer.OnBottom ? (walking ? 1f : 0f) : 1f + swimmer.Burst * 1.5f);
        }

        /// <summary>
        /// Le joueur arrêté devant la vitre attire un ou deux curieux du voisinage (le banc suit le sien) ; ils repartent
        /// au bout de quelques secondes, ou dès qu'il bouge.
        /// </summary>
        private void UpdateCuriosity(Rect area, float dt)
        {
            foreach (Swimmer swimmer in _all) swimmer.CuriousRest -= dt;
            Vector2 feet = _building.IsPlayerInside && _building.Visitor != null ? (Vector2)_building.Visitor.transform.position : new Vector2(float.MinValue, 0f);
            bool here = _habitats != null && feet.x > area.xMin && feet.x < area.xMax && feet.y < area.yMin && feet.y > area.yMin - 5f;
            bool still = (feet - _lastVisitor).sqrMagnitude < 0.0004f;
            _lastVisitor = feet;
            _visitorX = feet.x;
            if (!here || !still)
            {
                _stillTime = 0f;
                foreach (Swimmer swimmer in _all) swimmer.Curious = false;
                return;
            }

            _stillTime += dt;
            _curiousCooldown -= dt;
            int count = 0;
            float side = 0f;
            foreach (Swimmer swimmer in _all)
            {
                if (!swimmer.Curious) continue;
                count++;
                side = swimmer.CuriousSide;
            }

            if (_stillTime < CuriousWait || count >= 2 || _curiousCooldown > 0f) return;
            _curiousCooldown = Range(1.5f, 3.5f);
            Swimmer pick = null;
            float best = float.MaxValue;
            foreach (Swimmer swimmer in _all)
            {
                if (!CanBeCurious(swimmer)) continue;
                float distance = Mathf.Abs(swimmer.Position.x - feet.x) + Range(0f, 3f);   // pas toujours le plus proche
                if (distance < CuriousReach && distance < best)
                {
                    best = distance;
                    pick = swimmer;
                }
            }

            if (pick == null) return;
            pick.Curious = true;
            pick.CuriousTimer = Range(5f, 10f);
            pick.CuriousSide = count == 0 ? Range(-0.5f, 0.5f) : side + (side > 0f ? -1.6f : 1.6f);
        }

        /// <summary>Peut venir à la vitre : un nageur seul ou en tête de banc, ni géant, ni grand voyageur, ni du fond.</summary>
        private static bool CanBeCurious(Swimmer swimmer)
        {
            AquariumHabitats.Place place = swimmer.Place;
            return swimmer.Leader == null && !swimmer.Curious && swimmer.CuriousRest <= 0f && !swimmer.OnBottom && place != null && place.Behaviour == TankBehaviour.Swim
                && place.Gait != SwimGait.Cruise && (place.Frames == null || place.Frames.Length == 0)
                && swimmer.Renderer.sprite != null && swimmer.Renderer.sprite.bounds.size.x < 2.2f;
        }

        /// <summary>Le curieux nage jusqu'en face du joueur, ralentit, puis reste là à le regarder.</summary>
        private void ApproachVisitor(Swimmer swimmer, Rect tank, float halfWidth, ref Vector2 position, float dt)
        {
            float targetX = Mathf.Clamp(_visitorX + swimmer.CuriousSide, tank.xMin + halfWidth, tank.xMax - halfWidth);
            float distance = targetX - position.x;
            if (Mathf.Abs(distance) > 0.3f && Mathf.Sign(distance) != swimmer.Direction && swimmer.TurnTimer <= 0f)
            {
                swimmer.Direction = Mathf.Sign(distance);
                swimmer.TurnTimer = TurnSeconds;
            }

            float want = Mathf.Sign(distance) == swimmer.Facing ? Mathf.Min(swimmer.Speed * 1.3f, Mathf.Abs(distance) * 0.9f) : 0f;
            if (swimmer.TurnTimer > 0f) want *= 0.3f;
            swimmer.Velocity = Mathf.MoveTowards(swimmer.Velocity, want, Mathf.Max(0.4f, swimmer.Speed * 1.5f) * dt);
            position.x += swimmer.Facing * swimmer.Velocity * dt;
            swimmer.TargetDepth = CuriousDepth;
            swimmer.Burst = 0f;
            swimmer.CuriousTimer -= dt;
            if (swimmer.CuriousTimer <= 0f)
            {
                swimmer.Curious = false;
                swimmer.CuriousRest = Range(15f, 30f);
                swimmer.TargetDepth = NextDepth(swimmer);
            }
        }

        /// <summary>Une copie du banc : elle tient sa place derrière le premier, avec un léger flottement.</summary>
        private void Follow(Swimmer swimmer, Rect area, float dt)
        {
            Swimmer leader = swimmer.Leader;
            swimmer.Phase += dt * 2f;
            // Grande vitre : le banc garde sa forme, chacun fait demi-tour sur place.
            float side = swimmer.Place != null ? 1f : leader.Direction;
            var slot = new Vector2(swimmer.Offset.x * side, swimmer.Offset.y + Mathf.Sin(swimmer.Phase) * 0.08f);
            bool escort = swimmer.Place != null && swimmer.Place.Behaviour == TankBehaviour.Escort;
            if (!escort && swimmer.Renderer.sprite != null)
            {
                // Chacun flotte un peu autour de sa place : le banc respire et ses membres se doublent un peu.
                Vector2 size = swimmer.Renderer.sprite.bounds.size;
                float time = Time.time * SchoolDriftSpeed;
                slot += new Vector2((Mathf.PerlinNoise(swimmer.Seed, time) - 0.5f) * size.x * 0.4f,
                    (Mathf.PerlinNoise(time, swimmer.Seed) - 0.5f) * size.y * 0.5f);
            }

            Vector2 target = leader.Position + slot;
            target.x = Mathf.Clamp(target.x, area.xMin + 0.3f, area.xMax - 0.3f);
            bool afloat = swimmer.Place != null && swimmer.Place.Behaviour == TankBehaviour.Surface;
            target.y = Mathf.Clamp(target.y, area.yMin + 0.2f, afloat ? area.yMax + 0.1f : area.yMax - 0.2f);
            Vector2 before = swimmer.Position;
            swimmer.Position = Vector2.Lerp(swimmer.Position, target, 1f - Mathf.Exp(-dt * 3f));
            // Jamais à reculons : celui qui n'a pas encore tourné attend sur place que son tour vienne.
            if ((swimmer.Position.x - before.x) * swimmer.Facing < 0f) swimmer.Position.x = before.x;

            if (escort)
            {
                // L'escorte regarde comme son hôte.
                if (leader.Direction != swimmer.Direction)
                {
                    swimmer.Direction = leader.Direction;
                    swimmer.TurnTimer = TurnSeconds;
                }
            }
            else if (leader.Direction != swimmer.Direction)
            {
                // Demi-tour en vague : le premier tourne, puis ses voisins, de proche en proche.
                if (swimmer.WaveTimer < 0f) swimmer.WaveTimer = AquariumMath.SchoolTurnDelay(swimmer.Offset.x, swimmer.Renderer.sprite != null ? swimmer.Renderer.sprite.bounds.size.x : 1f) + Range(0f, 0.05f);
                swimmer.WaveTimer -= dt;
                if (swimmer.WaveTimer <= 0f && swimmer.TurnTimer <= 0f)
                {
                    swimmer.Direction = leader.Direction;
                    swimmer.TurnTimer = TurnSeconds;
                    swimmer.WaveTimer = -1f;
                }
            }
            else
            {
                swimmer.WaveTimer = -1f;
            }

            swimmer.Depth = leader.Depth;
            swimmer.Clock += dt * (1f + leader.Burst * 1.5f);
        }

        private void Draw(Swimmer swimmer, float dt)
        {
            // Demi-tour en douceur : le dessin se rétrécit, se retourne à mi-chemin, puis s'élargit.
            float squash = 1f;
            if (swimmer.TurnTimer > 0f)
            {
                swimmer.TurnTimer -= dt;
                float k = 1f - Mathf.Clamp01(swimmer.TurnTimer / TurnSeconds);
                squash = Mathf.Max(0.15f, Mathf.Abs(Mathf.Cos(k * Mathf.PI)));
                if (k >= 0.5f) swimmer.Facing = swimmer.Direction;
            }
            else
            {
                swimmer.Facing = swimmer.Direction;
            }

            int frame = swimmer.Frames.Length > 1 ? (int)(swimmer.Clock * FramesPerSecond) % swimmer.Frames.Length : 0;
            swimmer.Renderer.sprite = swimmer.Frames[frame];
            // Le dessin regarde vers la droite : on le retourne quand il va vers la gauche.
            swimmer.Renderer.flipX = swimmer.Facing < 0f;
            // Le curieux vient tout contre la vitre : un peu plus grand, aux couleurs nettes, devant les autres.
            bool close = swimmer.Leader != null ? swimmer.Leader.Curious : swimmer.Curious;
            swimmer.Closeness = Mathf.MoveTowards(swimmer.Closeness, close ? 1f : 0f, dt * 0.8f);
            float grow = 1f + swimmer.Closeness * 0.15f;
            if (swimmer.Place != null)
            {
                swimmer.Renderer.color = Color.Lerp(swimmer.BaseColor, swimmer.FrontColor, swimmer.Closeness);
                swimmer.Renderer.sortingOrder = swimmer.Closeness > 0.3f ? _sortingOrder + 2 : swimmer.BaseOrder;
            }

            Transform t = swimmer.Renderer.transform;
            t.localScale = new Vector3(squash * grow, grow, 1f);

            // Pixels nets : le sprite est calé au pixel (32 par case), la position exacte est gardée à part.
            t.position = new Vector3(Mathf.Round(swimmer.Position.x * 32f) / 32f, Mathf.Round(swimmer.Position.y * 32f) / 32f, 0f);
        }
    }
}
