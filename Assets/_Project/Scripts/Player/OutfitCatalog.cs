using System;
using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>Les tenues de la machine à capsules (boutique de vêtements), avec leur rareté, dans l'ordre de la liste.</summary>
    public sealed class OutfitCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            [SerializeField] private Outfit _outfit;
            [SerializeField] private string _name;
            [SerializeField] private Collection.Rarity _rarity;
            [SerializeField, TextArea] private string _description;

            public Entry(Outfit outfit, string name, Collection.Rarity rarity, string description)
            {
                _outfit = outfit;
                _name = name;
                _rarity = rarity;
                _description = description;
            }

            public Outfit Outfit => _outfit;
            public string Name => _name;
            public Collection.Rarity Rarity => _rarity;
            public string Description => _description;
        }

        [SerializeField] private List<Entry> _entries = new List<Entry>();

        public IReadOnlyList<Entry> Entries => _entries;

        public void Configure(IEnumerable<Entry> entries) => _entries = new List<Entry>(entries);
    }
}
