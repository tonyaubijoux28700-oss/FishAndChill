using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La boutique : pièce de 10×7 cases avec un comptoir et le marchand (voir <see cref="InteriorBuilding"/>
    /// pour l'entrée et la sortie).
    /// </summary>
    public sealed class ShopBuilding : InteriorBuilding
    {
        public const float InteriorWidth = 10f;
        public const float InteriorHeight = 7f;

        public override Vector2 InteriorSize => new Vector2(InteriorWidth, InteriorHeight);

        protected override Rect FloorArea => new Rect(0.6f, 0.15f, InteriorWidth - 1.2f, 4.35f);

        /// <summary>Devant le comptoir, là où l'on parle au marchand.</summary>
        public override string ClosedReason => Story.IntroQuest.ShopOpen ? null : "Fermé. « Je rouvre dès qu'un pêcheur aura des poissons à me vendre ! »";

        public override string DoorName => "Boutique";

        public Vector2 CounterFront => InteriorOrigin + new Vector2(InteriorWidth * 0.5f, 2.55f);

        /// <summary>Emplacement (pieds) du marchand, derrière le comptoir.</summary>
        public Vector2 MerchantSpot => InteriorOrigin + new Vector2(InteriorWidth * 0.5f, 4.05f);

        /// <summary>Pied du comptoir (pivot de son sprite).</summary>
        /// <summary>Pied du vivier d'appâts (devant à gauche) et de la table de matériel (devant à droite), relatifs au coin de la pièce.</summary>
        public static readonly Rect BaitTank = new Rect(0.7f, 0.55f, 2.0f, 0.65f);
        public static readonly Rect GearTable = new Rect(7.3f, 0.55f, 2.15f, 0.65f);

        public Vector2 CounterSpot => InteriorOrigin + new Vector2(InteriorWidth * 0.5f, 3.1f);

        protected override void SetupInterior(WorldMap map)
        {
            map.AddObstacle(new Rect(CounterSpot.x - 2.5f, CounterSpot.y - 0.1f, 5f, 0.9f));
            foreach (Rect item in new[] { BaitTank, GearTable })
            {
                map.AddObstacle(new Rect(InteriorOrigin + item.position, item.size));
            }
        }
    }
}
