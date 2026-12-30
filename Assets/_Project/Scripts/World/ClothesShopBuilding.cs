using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La boutique de vêtements « Le Fil à l'eau » : pièce de 11×8 cases, la couturière derrière son comptoir, portants,
    /// mannequins, cabine d'essayage et table à couture (dessins <c>Editor/ClothesShopArt</c>). Derrière le rideau de la cabine, le dressing
    /// (<c>Editor/DressingRoomArt</c>, <c>UI/DressingRoom</c>).
    /// </summary>
    public sealed class ClothesShopBuilding : InteriorBuilding
    {
        public const float InteriorWidth = 11f;
        public const float InteriorHeight = 8f;

        /// <summary>Fermée pendant l'introduction, puis jusqu'à son tour dans la visite de l'île (la machine à capsules devenue folle).</summary>
        public override string ClosedReason => !Story.IntroQuest.IslandOpen ? "Fermé. « On range les tenues. Revenez bientôt ! »"
            : !Story.IntroQuest.AquariumGiven || Story.IslandVisit.ClothesDue || Story.IslandVisit.ClothesShopOpen ? null
            : "Fermé. « Grand entretien de la machine à capsules. Tout va très bien se passer. »";

        public override string DoorName => "Boutique de vêtements";

        public override Vector2 InteriorSize => new Vector2(InteriorWidth, InteriorHeight);

        protected override Rect FloorArea => new Rect(0.3f, 0.15f, InteriorWidth - 0.6f, 4.6f);

        /// <summary>Pieds des meubles, relatifs au coin de la pièce.</summary>
        public static readonly Rect Counter = new Rect(3.6f, 3.4f, 3.8f, 0.9f);
        public static readonly Rect Rack = new Rect(0.3f, 4.0f, 1.5f, 0.8f);
        public static readonly Rect Cabin = new Rect(8.1f, 3.9f, 2.5f, 0.9f);
        public static readonly Rect Mannequins = new Rect(0.6f, 0.55f, 2.0f, 1.9f);
        public static readonly Rect Plant = new Rect(2.9f, 0.45f, 0.9f, 0.9f);
        public static readonly Rect SewingTable = new Rect(8.1f, 1.0f, 2.4f, 0.9f);

        /// <summary>Pied de la machine à capsules.</summary>
        public static readonly Rect Machine = new Rect(1.8f, 3.69f, 1.75f, 0.9f);

        public Vector2 MachineSpot => InteriorOrigin + new Vector2(Machine.center.x, Machine.yMin);

        public Vector2 CounterSpot => InteriorOrigin + new Vector2(Counter.center.x, Counter.yMin);

        /// <summary>La couturière, juste derrière le comptoir.</summary>
        public Vector2 KeeperSpot => InteriorOrigin + new Vector2(Counter.center.x, Counter.yMin + 1.25f);

        protected override void SetupInterior(WorldMap map)
        {
            foreach (Rect item in new[] { Counter, Rack, Cabin, Mannequins, SewingTable, Machine, Plant })
            {
                map.AddObstacle(new Rect(InteriorOrigin + item.position, item.size));
            }

            map.AddWalkableArea(new Rect(DressingOrigin + new Vector2(0.4f, 0.15f), new Vector2(DressingWidth - 0.8f, 4f)));
            map.AddObstacle(new Rect(DressingOrigin + Dais.position, Dais.size));
            foreach (Vector2 stand in Stands) map.AddObstacle(new Rect(DressingOrigin + stand + new Vector2(-0.6f, -0.12f), new Vector2(1.2f, 0.34f)));
            foreach (float x in new[] { 0.4f, 11.6f }) map.AddObstacle(new Rect(DressingOrigin + new Vector2(x, 0.15f), new Vector2(1f, 0.6f)));   // les plantes
        }

        public const float DressingWidth = 13f;
        public const float DressingHeight = 8f;

        /// <summary>Demi-hauteur vue par la caméra dans le dressing.</summary>
        private const float DressingView = 5f;

        /// <summary>L'estrade ronde devant le miroir : emprise, puis pieds du pêcheur quand il y monte.</summary>
        public static readonly Rect Dais = new Rect(4.75f, 2.65f, 3.5f, 1f);
        public static readonly Vector2 Podium = new Vector2(6.5f, 3.375f);

        /// <summary>Où l'on se retrouve en descendant : assez loin de l'estrade pour pouvoir marcher.</summary>
        public static readonly Vector2 PodiumStep = new Vector2(6.5f, 2.2f);

        /// <summary>Bas du miroir et paillasson du dressing.</summary>
        public static readonly Vector2 MirrorFoot = new Vector2(6.5f, 4.656f);
        public static readonly Vector2 DressingExit = new Vector2(6.5f, 0.6f);

        /// <summary>Pieds des mannequins de décoration : les dernières tenues gagnées.</summary>
        public static readonly Vector2[] Stands = { new Vector2(3.3125f, 1.375f), new Vector2(9.6875f, 1.375f), new Vector2(1.625f, 1.875f), new Vector2(11.375f, 1.875f) };

        /// <summary>Coin bas-gauche du dressing (à droite de la boutique, hors de l'île).</summary>
        public Vector2 DressingOrigin => InteriorOrigin + new Vector2(20f, 0f);

        /// <summary>Le joueur est dans le dressing.</summary>
        public bool InDressing { get; private set; }

        /// <summary>La petite carte cacherait un coin du dressing, ou de la course au panier.</summary>
        public override bool HidesMinimap => InDressing || Story.CrazyMachine.Playing;

        protected override Rect CameraRect => InDressing ? new Rect(DressingOrigin, new Vector2(DressingWidth, DressingHeight)) : InteriorRect;

        /// <summary>Le joueur est devant le rideau de la cabine.</summary>
        public bool AtCurtain => IsPlayerInside && !InDressing && Player != null
            && new Rect(InteriorOrigin + new Vector2(Cabin.xMin, Cabin.yMin - 0.8f), new Vector2(Cabin.width, 0.9f)).Contains(Player.transform.position);

        public override void Enter()
        {
            InDressing = false;
            base.Enter();
        }

        /// <summary>Passe le rideau : de la boutique au dressing, ou retour devant la cabine.</summary>
        public void GoToDressing(bool enter)
        {
            InDressing = enter;
            if (enter) Player.Teleport(DressingOrigin + DressingExit + new Vector2(0f, 0.3f), Vector2.up);
            else Player.Teleport(InteriorOrigin + new Vector2(Cabin.center.x, Cabin.yMin - 0.35f), Vector2.down);
            if (FollowCamera == null) return;
            FollowCamera.SetBoundsOverride(CameraRect, enter ? DressingView : 0f);
            FollowCamera.SnapToTarget();
        }
    }
}
