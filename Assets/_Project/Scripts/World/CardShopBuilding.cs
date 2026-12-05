using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le magasin de cartes, en haut de l'île : pièce de 11×8 cases (voir <see cref="InteriorBuilding"/> pour l'entrée et
    /// la sortie), avec la vendeuse derrière son comptoir vitré, le rayon de classeurs et la table de jeu (dessins
    /// <c>Editor/CardShopArt</c>). Devant le comptoir, on achète un booster de 3 cartes (<c>UI/CardShopMenu</c>).
    /// </summary>
    public sealed class CardShopBuilding : InteriorBuilding
    {
        public const float InteriorWidth = 11f;
        public const float InteriorHeight = 8f;

        public override Vector2 InteriorSize => new Vector2(InteriorWidth, InteriorHeight);

        protected override Rect FloorArea => new Rect(0.3f, 0.15f, InteriorWidth - 0.6f, 4.6f);

        /// <summary>Pied du comptoir (relatif au coin de la pièce).</summary>
        public static readonly Rect Counter = new Rect(3.6f, 3.4f, 3.8f, 0.9f);

        /// <summary>Pied du rayon de classeurs, de la table de jeu et de ses deux tabourets.</summary>
        public static readonly Rect Shelf = new Rect(0.3f, 4.0f, 3.0f, 1.0f);
        public static readonly Rect Table = new Rect(7.9f, 2.0f, 2.5f, 1.0f);
        public static readonly Rect StoolLeft = new Rect(7.3f, 1.45f, 0.6f, 0.4f);
        public static readonly Rect StoolRight = new Rect(10.3f, 1.45f, 0.5f, 0.4f);

        public Vector2 CounterSpot => InteriorOrigin + new Vector2(Counter.center.x, Counter.yMin);

        /// <summary>La vendeuse, juste derrière le comptoir.</summary>
        public Vector2 KeeperSpot => InteriorOrigin + new Vector2(Counter.center.x, Counter.yMin + 1.25f);

        protected override void SetupInterior(WorldMap map)
        {
            foreach (Rect item in new[] { Counter, Shelf, Table, StoolLeft, StoolRight })
            {
                map.AddObstacle(new Rect(InteriorOrigin + item.position, item.size));
            }
        }
    }
}
