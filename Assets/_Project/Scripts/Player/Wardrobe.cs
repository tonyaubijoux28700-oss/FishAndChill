using System;
using System.Collections.Generic;
using FishAndChill.Collection;

namespace FishAndChill.Player
{
    /// <summary>
    /// La garde-robe du joueur (logique pure, testée) : les tenues achetées, gardées pour toujours. Celle qu'il porte est dans
    /// son apparence (<see cref="CharacterLook.Outfit"/>). Aucune tenue ne donne de bonus.
    /// </summary>
    public sealed class Wardrobe
    {
        private readonly List<Outfit> _owned = new List<Outfit>();

        public event Action Changed;

        public IReadOnlyList<Outfit> Owned => _owned;

        /// <summary>Ses propres habits sont toujours à lui.</summary>
        public bool Owns(Outfit outfit) => outfit == Outfit.None || _owned.Contains(outfit);

        /// <summary>Achète une tenue ; faux si elle est déjà à lui ou s'il manque des pièces (rien n'est alors dépensé).</summary>
        public bool TryBuy(Outfit outfit, int price, Wallet wallet)
        {
            if (Owns(outfit) || wallet == null || !wallet.TrySpend(price)) return false;
            _owned.Add(outfit);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Recharge depuis la sauvegarde (noms des tenues ; un nom inconnu est ignoré).</summary>
        public void Load(IEnumerable<string> names)
        {
            _owned.Clear();
            if (names != null)
            {
                foreach (string name in names)
                {
                    if (Enum.TryParse(name, out Outfit outfit) && Enum.IsDefined(typeof(Outfit), outfit) && !Owns(outfit)) _owned.Add(outfit);
                }
            }

            Changed?.Invoke();
        }

        /// <summary>Pour la sauvegarde.</summary>
        public List<string> Capture() => _owned.ConvertAll(o => o.ToString());
    }
}
