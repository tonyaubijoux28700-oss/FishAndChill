using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Règles de la chasse au trésor (logique pure, testée) : cartes dans les bouteilles, la croix rouge où l'on peut
    /// creuser, et le rythme de l'animation de la pelle.
    /// </summary>
    public static class TreasureRules
    {
        /// <summary>Part des bouteilles qui contiennent la carte de la zone (tant qu'elle n'est pas trouvée).</summary>
        public const float MapChanceInBottle = 1f / 3f;

        /// <summary>Distance (en cases) à la croix sous laquelle « E : creuser » apparaît.</summary>
        public const float DigRadius = 1.3f;

        /// <summary>Durée du pelletage avant que le coffre sorte, en secondes.</summary>
        public const float DigSeconds = 3f;

        /// <summary>Durée d'un coup de pelle (pelle levée puis enfoncée), en secondes.</summary>
        public const float StrokeSeconds = 0.75f;

        /// <summary>Assez près de la croix pour creuser.</summary>
        public static bool CanDig(Vector2 feet, Vector2 spot) => Vector2.Distance(feet, spot) <= DigRadius;

        /// <summary>
        /// La pelle est-elle levée à cet instant du pelletage ? Chaque coup commence pelle enfoncée (première moitié),
        /// puis la relève avec sa motte de terre (seconde moitié).
        /// </summary>
        public static bool ShovelLifted(float elapsed) => Mathf.Repeat(elapsed, StrokeSeconds) >= StrokeSeconds * 0.5f;

        /// <summary>Profondeur du trou, de 0 à 1 : il se creuse d'un cran à chaque coup de pelle.</summary>
        public static float HoleDepth(float elapsed)
        {
            int strokes = Mathf.CeilToInt(DigSeconds / StrokeSeconds);
            int done = Mathf.Clamp(Mathf.FloorToInt(elapsed / StrokeSeconds) + 1, 0, strokes);
            return done / (float)strokes;
        }
    }
}
