using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.Gear
{
    /// <summary>Tous les appâts du jeu, dans l'ordre du marchand. Le premier est l'appât de départ, gratuit et illimité.</summary>
    [CreateAssetMenu(menuName = "FishAndChill/Catalogue d'appâts", fileName = "CatalogueAppats")]
    public sealed class BaitCatalog : ScriptableObject
    {
        [SerializeField] private List<Bait> _baits = new List<Bait>();

        public IReadOnlyList<Bait> Baits => _baits;

        /// <summary>Appât de départ (toujours possédé).</summary>
        public Bait Default => _baits.Count > 0 ? _baits[0] : null;

        public Bait Find(string id)
        {
            foreach (Bait bait in _baits)
            {
                if (bait != null && bait.Id == id)
                {
                    return bait;
                }
            }

            return null;
        }

        /// <summary>
        /// Les leurres à conseiller pour une espèce, le premier d'abord : l'appât de départ pour une commune (elle mord à
        /// tout) ; sinon un par famille qu'elle aime, l'appât naturel étant celui de départ jusqu'aux peu communes et l'appât
        /// acheté à partir des rares. Rien que du vendu (ni leurre de légende, ni appât du labo).
        /// </summary>
        public List<Bait> For(FishSpecies species)
        {
            var suited = new List<Bait>();
            if (species == null || Default == null) return suited;
            if (species.Rarity == Rarity.Common)
            {
                suited.Add(Default);
                return suited;
            }

            foreach (LureType type in species.Lures)
            {
                bool starter = type == Default.LureType && species.Rarity < Rarity.Rare;
                Bait bait = starter ? Default : _baits.Find(b => b != null && b != Default && b.ForSale && b.LureType == type);
                if (bait != null && !suited.Contains(bait)) suited.Add(bait);
            }

            return suited;
        }

        public void Configure(IEnumerable<Bait> baits)
        {
            _baits = new List<Bait>(baits);
        }
    }
}
