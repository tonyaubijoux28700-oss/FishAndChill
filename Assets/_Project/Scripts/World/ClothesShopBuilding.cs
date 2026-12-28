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

            map.AddWalkableArea(new Rect(DressingOrigin + new Vector2(0.4f, 0.15f), new Vector2(DressingWidth - 0.8f, 5.05f)));
            map.AddObstacle(new Rect(DressingOrigin + Dais.position, Dais.size));
        }

        public const float DressingWidth = 15f;
        public const float DressingHeight = 9f;
        public const int DressingSlots = 22;

        /// <summary>L'estrade du milieu du dressing, relative à son coin.</summary>
        public static readonly Rect Dais = new Rect(2f, 2.31f, 11f, 0.94f);

        /// <summary>Devant le miroir et sur le paillasson du dressing.</summary>
        public static readonly Vector2 MirrorFoot = new Vector2(7.5f, 5.66f);
        public static readonly Vector2 DressingExit = new Vector2(7.5f, 0.6f);

        /// <summary>Pieds du mannequin d'une place : douze contre le mur, de part et d'autre du miroir, dix sur l'estrade.</summary>
        public static Vector2 DressingSlot(int slot)
        {
            if (slot < 6) return new Vector2(1f + slot * 1.0625f, 5.375f);
            if (slot < 12) return new Vector2(8.6875f + (slot - 6) * 1.0625f, 5.375f);
            return new Vector2(2.71875f + (slot - 12) * 1.0625f, 2.75f);
        }

        /// <summary>Coin bas-gauche du dressing (à droite de la boutique, hors de l'île).</summary>
        public Vector2 DressingOrigin => InteriorOrigin + new Vector2(20f, 0f);

        /// <summary>Le joueur est dans le dressing.</summary>
        public bool InDressing { get; private set; }

        /// <summary>La petite carte cacherait un coin du dressing.</summary>
        public override bool HidesMinimap => InDressing;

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
            FollowCamera.SetBoundsOverride(CameraRect);
            FollowCamera.SnapToTarget();
        }
    }
}
