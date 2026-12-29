using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le haut du phare : galerie ronde de 10×8 cases (dessin <c>Editor/LighthouseTopArt</c>) autour de la lanterne. On y
    /// monte en poussant vers la porte du phare, on arrive par la trappe de l'escalier (en bas) et on redescend par elle.
    /// On marche sur le plancher à l'intérieur de la balustrade ; devant la longue-vue (en haut à droite), E fait
    /// regarder le large (<c>UI/LighthouseLookout</c>). Entrée et sortie : voir <see cref="InteriorBuilding"/>.
    /// </summary>
    public sealed class LighthouseTop : InteriorBuilding
    {
        public const float InteriorWidth = 10f;
        public const float InteriorHeight = 8f;

        /// <summary>Là où l'on se tient pour regarder dans la longue-vue (relatif à la pièce).</summary>
        public static readonly Vector2 ScopeFront = new Vector2(7.7f, 5.3f);

        /// <summary>Le joueur est devant la longue-vue (E sert alors à regarder, pas à ouvrir le sac).</summary>
        public static bool PlayerAtScope { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => PlayerAtScope = false;

        public override string ClosedReason => Story.IntroQuest.LighthouseOpen ? null : "C'est fermé à clé. Le conservateur sait peut-être où elle est.";

        public override string DoorName => "Phare";

        public override Vector2 InteriorSize => new Vector2(InteriorWidth, InteriorHeight);

        public override bool Outdoors => true;

        /// <summary>Bande du milieu de la galerie ; les autres bandes (plus étroites vers le haut et le bas) sont ajoutées à part.</summary>
        protected override Rect FloorArea => new Rect(1.1f, 3.0f, 7.8f, 2.0f);

        protected override void SetupInterior(WorldMap map)
        {
            // Le plancher rond, en bandes de plus en plus étroites, et la trappe de l'escalier.
            foreach (Rect band in new[]
            {
                new Rect(5f - 2.27f, 0.95f, 4.54f, 0.95f), new Rect(5f - 3.55f, 1.9f, 7.1f, 1.1f),
                new Rect(5f - 3.55f, 5.0f, 7.1f, 1.1f), new Rect(5f - 2.42f, 6.1f, 4.84f, 0.85f),
                new Rect(4.45f, 0.3f, 1.1f, 0.7f),
            })
            {
                map.AddWalkableArea(new Rect(InteriorOrigin + band.position, band.size));
            }

            // Lanterne, caisse, cordage et seau, longue-vue.
            foreach (Rect obstacle in new[]
            {
                new Rect(5f - 1.55f, 3.2f, 3.1f, 1.3f), new Rect(1.4f, 4.25f, 1.1f, 1.1f), new Rect(1.45f, 2.3f, 1.75f, 0.75f),
                new Rect(7.45f, 5.8f, 0.75f, 0.45f),
            })
            {
                map.AddObstacle(new Rect(InteriorOrigin + obstacle.position, obstacle.size));
            }
        }

        protected override void Update()
        {
            base.Update();
            PlayerAtScope = IsPlayerInside && Player != null && !Player.Locked
                            && Vector2.Distance(Player.transform.position, InteriorOrigin + ScopeFront) < 0.8f;
        }
    }
}
