using System;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// L'aquarium, une tour : un étage par zone, desservis par un ascenseur (dans le mur du bas, un tapis devant ; le menu des
    /// étages dans <see cref="UI.ElevatorMenu"/>). La caméra ne montre que l'étage où l'on est. Les salles (voir
    /// <see cref="InteriorBuilding"/> pour
    /// l'entrée et la sortie) :
    /// - le grand hall du lagon (30×18 cases) : bassin géant tropical sur tout le mur du fond, colonnes à méduses, bancs ;
    /// - l'étage du lac (60×11,25 cases) : une grande vitre, du torrent à la roselière et ses pilotis, au tombant puis au gouffre du Boubioz ;
    /// - l'étage Amazonie (60×11,25 cases) : une grande vitre vue de face, du ruisseau de forêt au grand fleuve, qu'on longe ;
    /// - l'étage Japon (60×11,25 cases) : une grande vitre vue de face, du bassin du jardin à la côte au torii puis aux abysses ;
    /// - l'étage Grande Barrière (60×11,25 cases) : une grande vitre, de la mangrove au jardin de corail, à la passe et à l'hydravion coulé ;
    /// - l'étage Maldives (60×11,25 cases) : une seule grande vitre vue de face, du récif au grand bleu, qu'on longe ;
    /// - l'étage Côte des Squelettes (60×11,25 cases) : une grande vitre vue de face, du kelp à l'épave et au large, qu'on longe ;
    /// - l'étage des fjords de Norvège (60×11,25 cases) : une grande vitre, du quai sur pilotis aux laminaires, à la paroi et au grand fond ;
    /// - l'étage de la baie d'Ha Long (60×11,25 cases) : une grande vitre, de la vasière au village flottant, au piton calcaire et au large ;
    /// - l'étage de la banquise (60×11,25 cases), tout au bout : une grande vitre vue sous la glace, de la rivière gelée au grand fond.
    /// Chaque bassin montre les espèces de sa zone. Devant l'un ou l'autre, E dépose le sac : chaque nouvelle espèce entre,
    /// une espèce déjà exposée ne change plus (la taille ne compte pas) ; les doublons restent dans le sac.
    /// </summary>
    public sealed class AquariumBuilding : InteriorBuilding
    {
        public const float HallWidth = 60f;
        public const float PassageWidth = 2f;
        public const float LakeRoomWidth = 60f;
        public const float LakeRoomX = HallWidth + PassageWidth;
        public const float AmazonRoomWidth = 60f;
        public const float AmazonRoomX = LakeRoomX + LakeRoomWidth + PassageWidth;
        public const float JapanRoomWidth = 60f;
        public const float JapanRoomX = AmazonRoomX + AmazonRoomWidth + PassageWidth;
        public const float ReefRoomWidth = 60f;
        public const float ReefRoomX = JapanRoomX + JapanRoomWidth + PassageWidth;
        public const float AtollRoomWidth = 60f;
        public const float AtollRoomX = ReefRoomX + ReefRoomWidth + PassageWidth;
        public const float SkeletonRoomWidth = 60f;
        public const float SkeletonRoomX = AtollRoomX + AtollRoomWidth + PassageWidth;
        public const float FjordRoomWidth = 60f;
        public const float FjordRoomX = SkeletonRoomX + SkeletonRoomWidth + PassageWidth;
        public const float HaLongRoomWidth = 60f;
        public const float HaLongRoomX = FjordRoomX + FjordRoomWidth + PassageWidth;
        public const float IceRoomWidth = 60f;
        public const float IceRoomX = HaLongRoomX + HaLongRoomWidth + PassageWidth;
        public const float InteriorWidth = IceRoomX + IceRoomWidth;
        public const float InteriorHeight = 18f;

        /// <summary>Les étages en grande vitre (grand hall, lac, Amazonie, Japon, Grande Barrière, Ha Long, Maldives, Côte des Squelettes, fjords, Banquise) : juste la hauteur de l'écran, un bout de parquet en bas.</summary>
        public const float WindowRoomHeight = 11.25f;
        /// <summary>Grandes vitres : parquet et rebord sous la vitre, puis l'eau seule (pas de ciel), en cases.</summary>
        public const float WindowBase = 4.125f, WindowWater = 6.75f;

        public const float WindowFloorTop = 3.2f;

        /// <summary>Haut du sol : au-delà commencent les bassins.</summary>
        public const float FloorTop = 10.75f;

        /// <summary>Passage voûté entre les deux salles : bas et haut, relatifs au coin de la salle.</summary>
        public const float PassageBottom = 3.2f;
        public const float PassageTop = 6.0f;

        /// <summary>Eau du bassin du hall et de celui de la salle du lac (relatives au coin de la salle).</summary>
        public static readonly Rect HallTank = new Rect(0f, WindowBase, HallWidth, WindowWater);
        public static readonly Rect LakeTank = new Rect(LakeRoomX, WindowBase, LakeRoomWidth, WindowWater);
        public static readonly Rect AmazonTank = new Rect(AmazonRoomX, WindowBase, AmazonRoomWidth, WindowWater);
        public static readonly Rect JapanTank = new Rect(JapanRoomX, WindowBase, JapanRoomWidth, WindowWater);
        public static readonly Rect ReefTank = new Rect(ReefRoomX, WindowBase, ReefRoomWidth, WindowWater);
        public static readonly Rect AtollTank = new Rect(AtollRoomX, WindowBase, AtollRoomWidth, WindowWater);
        public static readonly Rect SkeletonTank = new Rect(SkeletonRoomX, WindowBase, SkeletonRoomWidth, WindowWater);
        public static readonly Rect FjordTank = new Rect(FjordRoomX, WindowBase, FjordRoomWidth, WindowWater);
        public static readonly Rect HaLongTank = new Rect(HaLongRoomX, WindowBase, HaLongRoomWidth, WindowWater);
        public static readonly Rect IceTank = new Rect(IceRoomX, WindowBase, IceRoomWidth, WindowWater);

        /// <summary>
        /// Les étages : le hall au rez-de-chaussée, puis une salle par zone. Les salles restent côte à côte dans le monde,
        /// mais sans passage entre elles : on va de l'une à l'autre par l'ascenseur, et la caméra ne montre que l'étage.
        /// </summary>
        public static readonly Rect[] Floors =
        {
            new Rect(0f, 0f, HallWidth, WindowRoomHeight),
            new Rect(LakeRoomX, 0f, LakeRoomWidth, WindowRoomHeight),
            new Rect(AmazonRoomX, 0f, AmazonRoomWidth, WindowRoomHeight),
            new Rect(JapanRoomX, 0f, JapanRoomWidth, WindowRoomHeight),
            new Rect(ReefRoomX, 0f, ReefRoomWidth, WindowRoomHeight),
            new Rect(AtollRoomX, 0f, AtollRoomWidth, WindowRoomHeight),
            new Rect(SkeletonRoomX, 0f, SkeletonRoomWidth, WindowRoomHeight),
            new Rect(FjordRoomX, 0f, FjordRoomWidth, WindowRoomHeight),
            new Rect(HaLongRoomX, 0f, HaLongRoomWidth, WindowRoomHeight),
            new Rect(IceRoomX, 0f, IceRoomWidth, WindowRoomHeight),
        };

        /// <summary>
        /// Milieu du tapis de l'ascenseur de chaque étage, contre le mur du bas (relatif au coin de l'intérieur) : l'ascenseur
        /// est dans ce mur qu'on ne voit pas, on l'appelle en marchant vers le bas sur le tapis, comme on sort par le paillasson.
        /// </summary>
        public static readonly Vector2[] ElevatorSpots =
        {
            new Vector2(HallWidth * 0.5f + 4f, 0f),   // hall : à droite du paillasson de sortie
            new Vector2(LakeRoomX + 6.5f, 0f),   // devant le torrent
            new Vector2(AmazonRoomX + 6.5f, 0f),     // au début du voyage, côté ruisseau
            new Vector2(JapanRoomX + 6.5f, 0f),   // devant le bassin du jardin
            new Vector2(ReefRoomX + 6.5f, 0f),   // devant la mangrove
            new Vector2(AtollRoomX + 6.5f, 0f),      // au début du voyage, côté récif (et pas sous les icônes du sac)
            new Vector2(SkeletonRoomX + 6.5f, 0f),   // côté plage
            new Vector2(FjordRoomX + 6.5f, 0f),   // devant le quai
            new Vector2(HaLongRoomX + 6.5f, 0f),   // devant la vasière
            new Vector2(IceRoomX + 6.5f, 0f),   // côté rivière
        };

        /// <summary>Bancs du hall sur le parquet, face à la vitre (pied, relatif au coin de la salle).</summary>
        public static readonly Vector2[] Benches =
        {
            new Vector2(12f, 1.9f), new Vector2(48f, 1.9f),
        };

        [SerializeField] private PlayerProgress _progress;

        [SerializeField, Tooltip("Pied du mobilier des autres salles (barque, pirogue, rochers…), relatif au coin de l'intérieur : infranchissable.")]
        private System.Collections.Generic.List<Rect> _furniture = new System.Collections.Generic.List<Rect>();

        [SerializeField, Tooltip("Optionnel : pas de dépôt pendant une partie de pêche.")]
        private FishingController _fishing;

        [Header("Ascenseur")]
        [SerializeField, Tooltip("Zone dont chaque étage expose les espèces (même ordre que Floors).")]
        private FishingZone[] _floorZones = new FishingZone[0];

        public event Action<DepositResult> Deposited;

        /// <summary>L'étage où se trouve le joueur (0 = hall).</summary>
        public int CurrentFloor { get; private set; }

        public int FloorCount => Floors.Length;

        /// <summary>La zone exposée à un étage (null si inconnue).</summary>
        public FishingZone FloorZone(int floor) => floor >= 0 && floor < _floorZones.Length ? _floorZones[floor] : null;

        /// <summary>La caméra ne montre que l'étage où l'on est.</summary>
        protected override Rect CameraRect => WorldRect(Floors[Mathf.Clamp(CurrentFloor, 0, Floors.Length - 1)]);

        public override void Enter()
        {
            CurrentFloor = 0;
            base.Enter();
            // Le hall aussi est une grande vitre : la caméra le montre juste à la hauteur de l'écran.
            if (FollowCamera != null)
            {
                FollowCamera.SetBoundsOverride(CameraRect, CameraSize);
                FollowCamera.SnapToTarget();
            }
        }

        private static readonly Rect[] Tanks = { HallTank, LakeTank, AmazonTank, JapanTank, ReefTank, AtollTank, SkeletonTank, FjordTank, HaLongTank, IceTank };

        /// <summary>Haut du sol d'un étage (la grande vitre n'en a qu'une bande).</summary>
        public static float FloorTopOf(int floor) => IsWindowFloor(floor) ? WindowFloorTop : FloorTop;

        /// <summary>Cet étage est une grande vitre vue de face (salle basse, qu'on longe).</summary>
        public static bool IsWindowFloor(int floor) => floor >= 0 && floor < Floors.Length && Floors[floor].height < InteriorHeight;

        /// <summary>Devant la grande vitre, la petite carte du coin s'efface : elle cacherait les poissons.</summary>
        public override bool HidesMinimap => AtWindow;

        /// <summary>Le joueur longe une grande vitre : il marche tout en bas de l'écran (les aides se mettent à côté).</summary>
        public bool AtWindow => IsPlayerInside && IsWindowFloor(CurrentFloor);

        /// <summary>Demi-hauteur vue à cet étage : une grande vitre remplit juste l'écran (0 : la taille habituelle).</summary>
        public float CameraSize => AtWindow ? WindowRoomHeight * 0.5f : 0f;

        /// <summary>Place des aides du bas de l'écran (repère 1920×1080, depuis le milieu du bord bas) devant une grande vitre.</summary>
        public static readonly Vector2 WindowPromptSpot = new Vector2(640f, 60f);

        /// <summary>Le joueur est au rez-de-chaussée, près du paillasson de sortie (l'aide « sortir » ne s'affiche que là).</summary>
        public bool PlayerNearExit => IsPlayerInside && CurrentFloor == 0 && Player != null && Mathf.Abs(Player.transform.position.x - InteriorOrigin.x - EntranceX) < 3f;

        /// <summary>L'étage dont le joueur est sur le tapis de l'ascenseur, ou -1.</summary>
        public int PlayerAtElevator
        {
            get
            {
                if (!IsPlayerInside || Player == null)
                {
                    return -1;
                }

                Vector2 feet = (Vector2)Player.transform.position - InteriorOrigin;
                for (int i = 0; i < ElevatorSpots.Length; i++)
                {
                    Vector2 e = ElevatorSpots[i];
                    if (Mathf.Abs(feet.x - e.x) < 1.3f && feet.y < e.y + 1.1f)
                    {
                        return i;
                    }
                }

                return -1;
            }
        }

        /// <summary>
        /// Emmène le joueur à un étage : juste au-dessus du tapis de son ascenseur, la caméra calée sur la salle. À appeler
        /// pendant un fondu au noir (<see cref="UI.ElevatorMenu"/>). Public pour les tests.
        /// </summary>
        public void GoToFloor(int floor)
        {
            if (!IsPlayerInside || Player == null || floor < 0 || floor >= Floors.Length)
            {
                return;
            }

            CurrentFloor = floor;
            // Sorti de l'ascenseur, on fait un pas dans la salle (hors du tapis, pour ne pas le rappeler aussitôt).
            Player.Teleport(InteriorOrigin + ElevatorSpots[floor] + new Vector2(0f, Mathf.Min(1.6f, FloorTopOf(floor) - 0.35f)), Vector2.up);
            if (FollowCamera != null)
            {
                FollowCamera.SetBoundsOverride(CameraRect, CameraSize);
                FollowCamera.SnapToTarget();
            }
        }

        public override Vector2 InteriorSize => new Vector2(InteriorWidth, InteriorHeight);

        /// <summary>La porte d'entrée est au milieu du mur du bas du grand hall.</summary>
        protected override float EntranceX => HallWidth * 0.5f;

        protected override Rect FloorArea => new Rect(0.7f, 0.15f, HallWidth - 1.4f, WindowFloorTop - 0.15f);

        /// <summary>Eau d'un bassin en coordonnées du monde.</summary>
        public Rect WorldRect(Rect local) => new Rect(InteriorOrigin + local.position, local.size);

        /// <summary>Le pêcheur (pour la vue de près des bassins).</summary>
        public PlayerMovement Visitor => Player;

        /// <summary>Le joueur est devant la vitre d'un des bassins et peut déposer.</summary>
        public bool PlayerAtTank
        {
            get
            {
                if (!IsPlayerInside || Player == null)
                {
                    return false;
                }

                Vector2 feet = (Vector2)Player.transform.position - InteriorOrigin;
                // Sur la bande de parquet d'une grande vitre, le tapis de l'ascenseur passe d'abord ; au-dessus du paillasson
                // non plus (en entrant, Haut encore enfoncé, on ne veut pas tomber tout de suite sur la vue de près).
                if (AtWindow && PlayerAtElevator >= 0) return false;
                if (CurrentFloor == 0 && Mathf.Abs(feet.x - EntranceX) < 1.6f) return false;

                for (int i = 0; i < Tanks.Length; i++)
                {
                    float top = FloorTopOf(i);
                    if (feet.x >= Tanks[i].xMin && feet.x <= Tanks[i].xMax) return feet.y >= top - Mathf.Min(1.4f, top * 0.5f);
                }

                return false;
            }
        }

        /// <summary>Espèces exposées et espèces attendues à un étage (la zone de la salle, poissons de la canne).</summary>
        public int FloorProgress(int floor, out int total)
        {
            total = 0;
            int shown = 0;
            FishingZone zone = FloorZone(floor);
            if (zone == null) return 0;
            foreach (FishingZone.SpeciesEntry entry in zone.Species)
            {
                if (entry.Species == null) continue;
                total++;
                if (_progress != null && _progress.Aquarium.Contains(entry.Species.Id)) shown++;
            }

            return shown;
        }

        /// <summary>Espèces exposées et espèces attendues dans tout l'aquarium.</summary>
        public int TotalProgress(out int total)
        {
            total = 0;
            int shown = 0;
            for (int floor = 0; floor < Floors.Length; floor++)
            {
                shown += FloorProgress(floor, out int count);
                total += count;
            }

            return shown;
        }

        protected override void SetupInterior(WorldMap map)
        {
            // Le sol de chaque salle, sans passage entre elles : on change d'étage par l'ascenseur.
            for (int i = 1; i < Floors.Length; i++)
            {
                map.AddWalkableArea(new Rect(InteriorOrigin + new Vector2(Floors[i].x + 0.7f, 0.15f), new Vector2(Floors[i].width - 1.4f, FloorTopOf(i) - 0.15f)));
            }

            foreach (Vector2 spot in Benches)
            {
                Vector2 foot = InteriorOrigin + spot;
                map.AddObstacle(new Rect(foot.x - 1.9f, foot.y - 0.1f, 3.8f, 0.8f));
            }

            foreach (Rect item in _furniture)
            {
                map.AddObstacle(new Rect(InteriorOrigin + item.position, item.size));
            }
        }

        /// <summary>Dépose le sac dans les bassins : c'est le conservateur du hall qui s'en charge quand on lui parle.</summary>
        public DepositResult Deposit()
        {
            if (_progress == null)
            {
                return new DepositResult();
            }

            _progress.EnsureCreated();
            DepositResult result = _progress.DepositBag();
            Deposited?.Invoke(result);
            return result;
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();
            Gizmos.color = Color.cyan;
            Rect hall = WorldRect(HallTank);
            Rect lake = WorldRect(LakeTank);
            Gizmos.DrawWireCube(hall.center, hall.size);
            Gizmos.DrawWireCube(lake.center, lake.size);
        }
    }
}
