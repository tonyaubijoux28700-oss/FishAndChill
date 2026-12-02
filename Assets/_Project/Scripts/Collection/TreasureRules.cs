using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>Ce que donne un coup de pelle : le coffre, un indice de direction, ou rien.</summary>
    public enum DigOutcome { Nothing, Warm, Found }

    /// <summary>Règles de la chasse au trésor (logique pure, testée) : cartes dans les bouteilles et coups de pelle.</summary>
    public static class TreasureRules
    {
        /// <summary>Part des bouteilles qui contiennent la carte de la zone (tant qu'elle n'est pas trouvée).</summary>
        public const float MapChanceInBottle = 1f / 3f;

        /// <summary>Distance (en cases) à la croix sous laquelle la pelle touche le coffre.</summary>
        public const float FoundRadius = 1.1f;

        /// <summary>Distance sous laquelle la terre « sonne creux » et donne la direction de la croix.</summary>
        public const float WarmRadius = 6f;

        public static DigOutcome Dig(Vector2 feet, Vector2 spot)
        {
            float distance = Vector2.Distance(feet, spot);
            if (distance <= FoundRadius) return DigOutcome.Found;
            return distance <= WarmRadius ? DigOutcome.Warm : DigOutcome.Nothing;
        }

        /// <summary>Direction de la croix vue d'ici, en mots (« au nord », « au sud-est »...).</summary>
        public static string Direction(Vector2 feet, Vector2 spot)
        {
            Vector2 d = spot - feet;
            if (d.sqrMagnitude < 0.0001f) return "juste ici";
            float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            int sector = Mathf.RoundToInt(Mathf.Repeat(angle, 360f) / 45f) % 8;
            switch (sector)
            {
                case 0: return "à l'est";
                case 1: return "au nord-est";
                case 2: return "au nord";
                case 3: return "au nord-ouest";
                case 4: return "à l'ouest";
                case 5: return "au sud-ouest";
                case 6: return "au sud";
                default: return "au sud-est";
            }
        }
    }
}
