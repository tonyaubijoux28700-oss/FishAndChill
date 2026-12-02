using System;
using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>Où en est le trésor d'une zone : carte pas encore trouvée, carte en poche, ou coffre déterré.</summary>
    public enum TreasureState { Missing, Mapped, Dug }

    /// <summary>
    /// La chasse au trésor du cartographe (logique pure, testée) : la pelle qu'il donne, une carte par zone trouvée dans
    /// une bouteille à la mer, le coffre déterré à la croix, et la récompense une fois les dix trésors rapportés.
    /// </summary>
    public sealed class TreasureHunt
    {
        private readonly HashSet<string> _maps = new HashSet<string>();
        private readonly HashSet<string> _dug = new HashSet<string>();

        public event Action Changed;

        /// <summary>A-t-on la pelle du cartographe ? Sans elle, pas de carte dans les bouteilles.</summary>
        public bool HasShovel { get; private set; }

        /// <summary>Le leurre de légende a-t-il été donné (les dix trésors rapportés) ?</summary>
        public bool RewardGiven { get; private set; }

        public IEnumerable<string> Maps => _maps;
        public IEnumerable<string> Dug => _dug;
        public int DugCount => _dug.Count;
        public bool Complete => _dug.Count >= TreasureLore.Count;

        public TreasureState StateOf(string zoneId)
        {
            if (string.IsNullOrEmpty(zoneId)) return TreasureState.Missing;
            if (_dug.Contains(zoneId)) return TreasureState.Dug;
            return _maps.Contains(zoneId) ? TreasureState.Mapped : TreasureState.Missing;
        }

        /// <summary>Le cartographe donne sa pelle (une seule fois) ; faux si on l'a déjà.</summary>
        public bool ReceiveShovel()
        {
            if (HasShovel) return false;
            HasShovel = true;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Une carte de cette zone peut-elle sortir d'une bouteille ? Pelle en main, zone à trésor, carte pas encore trouvée.</summary>
        public bool CanFindMap(string zoneId) => HasShovel && TreasureLore.Has(zoneId) && StateOf(zoneId) == TreasureState.Missing;

        /// <summary>La carte de la zone sort d'une bouteille : vrai seulement la première fois.</summary>
        public bool FindMap(string zoneId)
        {
            if (!CanFindMap(zoneId)) return false;
            _maps.Add(zoneId);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Le coffre de la zone est déterré : la carte est rendue, le trésor rejoint la collection.</summary>
        public bool DigUp(string zoneId)
        {
            if (StateOf(zoneId) != TreasureState.Mapped) return false;
            _maps.Remove(zoneId);
            _dug.Add(zoneId);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Les dix trésors rapportés au cartographe : le leurre de légende, une seule fois.</summary>
        public bool ClaimReward()
        {
            if (!Complete || RewardGiven) return false;
            RewardGiven = true;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Chargement d'une partie.</summary>
        public void Restore(bool shovel, IEnumerable<string> maps, IEnumerable<string> dug, bool rewardGiven)
        {
            HasShovel = shovel;
            RewardGiven = rewardGiven;
            _maps.Clear();
            _dug.Clear();
            if (dug != null) foreach (string zone in dug) _dug.Add(zone);
            if (maps != null) foreach (string zone in maps) if (!_dug.Contains(zone)) _maps.Add(zone);
            Changed?.Invoke();
        }
    }
}
