using System;
using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>Les tenues à vendre dans la boutique de vêtements, dans l'ordre de la liste.</summary>
    public sealed class OutfitCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            [SerializeField] private Outfit _outfit;
            [SerializeField] private string _name;
            [SerializeField, Min(0)] private int _price;
            [SerializeField, TextArea] private string _description;

            public Entry(Outfit outfit, string name, int price, string description)
            {
                _outfit = outfit;
                _name = name;
                _price = price;
                _description = description;
            }

            public Outfit Outfit => _outfit;
            public string Name => _name;
            public int Price => _price;
            public string Description => _description;
        }

        [SerializeField] private List<Entry> _entries = new List<Entry>();

        public IReadOnlyList<Entry> Entries => _entries;

        public void Configure(IEnumerable<Entry> entries) => _entries = new List<Entry>(entries);
    }
}
