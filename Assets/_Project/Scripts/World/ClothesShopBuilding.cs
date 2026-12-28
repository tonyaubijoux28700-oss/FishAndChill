using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La boutique de vêtements « Le Fil à l'eau » : pièce de 11×8 cases, la couturière derrière son comptoir, portants,
    /// mannequins, cabine d'essayage et table à couture (dessins <c>Editor/ClothesShopArt</c>). Achats : <c>UI/ClothesShopMenu</c>.
    /// </summary>
    public sealed class ClothesShopBuilding : InteriorBuilding
    {
        public const float InteriorWidth = 11f;
        public const float InteriorHeight = 8f;

        public override Vector2 InteriorSize => new Vector2(InteriorWidth, InteriorHeight);

        protected override Rect FloorArea => new Rect(0.3f, 0.15f, InteriorWidth - 0.6f, 4.6f);

        /// <summary>Pieds des meubles, relatifs au coin de la pièce.</summary>
        public static readonly Rect Counter = new Rect(3.6f, 3.4f, 3.8f, 0.9f);
        public static readonly Rect Rack = new Rect(0.4f, 4.0f, 2.9f, 0.8f);
        public static readonly Rect Cabin = new Rect(8.1f, 3.9f, 2.5f, 0.9f);
        public static readonly Rect Mannequins = new Rect(0.5f, 1.7f, 2.3f, 0.6f);
        public static readonly Rect SewingTable = new Rect(8.1f, 1.0f, 2.4f, 0.9f);

        /// <summary>Pied de la machine à capsules.</summary>
        public static readonly Rect Machine = new Rect(2.65f, 0.45f, 1.45f, 0.6f);

        public Vector2 MachineSpot => InteriorOrigin + new Vector2(Machine.center.x, Machine.yMin);

        public Vector2 CounterSpot => InteriorOrigin + new Vector2(Counter.center.x, Counter.yMin);

        /// <summary>La couturière, juste derrière le comptoir.</summary>
        public Vector2 KeeperSpot => InteriorOrigin + new Vector2(Counter.center.x, Counter.yMin + 1.25f);

        protected override void SetupInterior(WorldMap map)
        {
            foreach (Rect item in new[] { Counter, Rack, Cabin, Mannequins, SewingTable, Machine })
            {
                map.AddObstacle(new Rect(InteriorOrigin + item.position, item.size));
            }
        }
    }
}
