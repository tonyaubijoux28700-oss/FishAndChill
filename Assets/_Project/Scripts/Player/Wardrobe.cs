using System;
using System.Collections.Generic;

namespace FishAndChill.Player
{
    /// <summary>
    /// La garde-robe du joueur (logique pure, testée) : les tenues sorties de la machine à capsules, gardées pour toujours. Celle qu'il porte est dans
    /// son apparence (<see cref="CharacterLook.Outfit"/>). Aucune tenue ne donne de bonus.
    /// </summary>
    public sealed class Wardrobe
    {
        private readonly List<Outfit> _owned = new List<Outfit>();

        public event Action Changed;

        public IReadOnlyList<Outfit> Owned => _owned;

        /// <summary>Ses propres habits sont toujours à lui.</summary>
        public bool Owns(Outfit outfit) => outfit == Outfit.None || _owned.Contains(outfit);

        /// <summary>Tickets gagnés avec les doublons.</summary>
        public int Tickets { get; private set; }

        /// <summary>Une tenue sort de la machine : vrai si elle est nouvelle, faux si c'est un doublon (elle devient un ticket).</summary>
        public bool Receive(Outfit outfit)
        {
            bool isNew = !Owns(outfit);
            if (isNew) _owned.Add(outfit);
            else Tickets++;
            Changed?.Invoke();
            return isNew;
        }

        /// <summary>Échange des tickets contre une tenue ; faux si elle est déjà à lui ou s'il manque des tickets.</summary>
        public bool TryTrade(Outfit outfit, int tickets)
        {
            if (Owns(outfit) || Tickets < tickets) return false;
            Tickets -= tickets;
            _owned.Add(outfit);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Les dernières tenues gagnées, la plus récente d'abord.</summary>
        public List<Outfit> Latest(int count)
        {
            var latest = new List<Outfit>();
            for (int i = _owned.Count - 1; i >= 0 && latest.Count < count; i--) latest.Add(_owned[i]);
            return latest;
        }

        /// <summary>Recharge depuis la sauvegarde (noms des tenues ; un nom inconnu est ignoré).</summary>
        public void Load(IEnumerable<string> names, int tickets)
        {
            Tickets = Math.Max(0, tickets);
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
