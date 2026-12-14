using System;
using System.Collections.Generic;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Toutes les cartes à collectionner (généré par <c>Editor/CardSetup</c>) : une par espèce de chaque zone (canne et
    /// épuisette), rangées par zone, puis les dix légendes et les bêtes préhistoriques. Chaque carte connaît sa rareté et les deux lignes de sa
    /// plaque du bas (nom scientifique, zone et taille).
    /// </summary>
    [CreateAssetMenu(menuName = "FishAndChill/Catalogue des cartes")]
    public sealed class CardCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Card
        {
            [SerializeField] private string _id;
            [SerializeField] private FishSpecies _species;
            [SerializeField] private LegendFish _legend;
            [SerializeField] private FishingZone _zone;
            [SerializeField] private CardRarity _rarity;
            [SerializeField] private PrehistoricSpecies _beast;
            [SerializeField, Tooltip("Grand dessin (bête préhistorique, nouvelle légende) réduit à la taille de la carte.")] private Sprite _smallArt;

            public Card(string id, FishSpecies species, LegendFish legend, FishingZone zone, CardRarity rarity, Sprite smallArt = null)
            {
                _smallArt = smallArt;
                _id = id;
                _species = species;
                _legend = legend;
                _zone = zone;
                _rarity = rarity;
            }

            /// <summary>La carte d'une bête préhistorique.</summary>
            public Card(string id, PrehistoricSpecies beast, Sprite art, FishingZone zone)
            {
                _id = id;
                _beast = beast;
                _smallArt = art;
                _zone = zone;
                _rarity = CardRarity.Prehistoric;
            }

            public string Id => _id;
            public PrehistoricSpecies Beast => _beast;
            public FishSpecies Species => _species;
            public LegendFish Legend => _legend;
            public FishingZone Zone => _zone;
            public CardRarity Rarity => _rarity;

            public string Name => _beast != null ? _beast.DisplayName : _legend != null ? _legend.Title : _species != null ? _species.CommonName : _id;

            public Sprite Art => _smallArt != null ? _smallArt : _legend != null ? _legend.Art : _species != null ? _species.Sprite : null;

            /// <summary>Première ligne de la plaque : le nom scientifique (le genre de bête pour une légende).</summary>
            public string FirstLine => _beast != null ? _beast.ScientificName : _legend != null ? _legend.KindName
                : _species != null && !string.IsNullOrEmpty(_species.ScientificName) ? _species.ScientificName : string.Empty;

            /// <summary>Deuxième ligne : « Zone  •  10 à 20 cm » (la taille de la bête pour une légende, « Époque  •  taille » pour une bête préhistorique).</summary>
            public string SecondLine
            {
                get
                {
                    if (_beast != null) return $"{_beast.Period}  •  {PrehistoricTable.SizeText(_beast.SizeRangeCm.x, _beast.SizeRangeCm.y)}";
                    string zone = _zone != null ? _zone.DisplayName : string.Empty;
                    string size;
                    if (_legend != null)
                    {
                        size = $"{Mathf.RoundToInt(_legend.SizeCm)} cm";
                    }
                    else if (_species != null)
                    {
                        Vector2 range = _species.SizeRangeCm;
                        size = $"{Mathf.RoundToInt(range.x)} à {Mathf.RoundToInt(range.y)} cm";
                    }
                    else
                    {
                        size = string.Empty;
                    }

                    return string.IsNullOrEmpty(zone) ? size : $"{zone}  •  {size}";
                }
            }
        }

        [SerializeField] private List<Card> _cards = new List<Card>();
        [SerializeField, Tooltip("Cadre de chaque rareté, dans l'ordre de CardRarity.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField] private Sprite _back;
        [SerializeField] private Sprite _shine;
        [SerializeField, Tooltip("Dessin de chaque sorte de booster, dans l'ordre de CardRules.Boosters.")] private Sprite[] _boosters = new Sprite[0];
        [SerializeField, Tooltip("Halo doux derrière une carte retournée (teinté de la couleur de sa rareté).")] private Sprite _glow;
        [SerializeField, Tooltip("Dessin de remplacement d'une bête sans dessin (épuisette).")] private Sprite _critter;

        private List<CardRarity> _rarities;
        private Dictionary<string, Card> _byId;

        public IReadOnlyList<Card> Cards => _cards;
        public Sprite Back => _back;
        public Sprite Shine => _shine;
        public Sprite Booster(int kind) => _boosters != null && kind >= 0 && kind < _boosters.Length ? _boosters[kind] : null;
        public Sprite Glow => _glow;
        public Sprite Critter => _critter;

        public Sprite Frame(CardRarity rarity) => _frames != null && (int)rarity < _frames.Length ? _frames[(int)rarity] : null;

        public Card Find(string id)
        {
            if (_byId == null || _byId.Count != _cards.Count)
            {
                _byId = new Dictionary<string, Card>();
                foreach (Card card in _cards)
                {
                    if (card != null && !string.IsNullOrEmpty(card.Id)) _byId[card.Id] = card;
                }
            }

            return id != null && _byId.TryGetValue(id, out Card found) ? found : null;
        }

        /// <summary>Tire une carte au hasard selon les chances des raretés (<see cref="CardRules"/>).</summary>
        public Card Draw(System.Random random, CardRules.Booster booster = null)
        {
            if (_rarities == null || _rarities.Count != _cards.Count)
            {
                _rarities = new List<CardRarity>();
                foreach (Card card in _cards) _rarities.Add(card.Rarity);
            }

            int index = CardRules.Draw(random, _rarities, (booster ?? CardRules.Basic).Chances);
            return index >= 0 ? _cards[index] : null;
        }

        public void Configure(List<Card> cards, Sprite[] frames, Sprite back, Sprite shine, Sprite[] boosters, Sprite glow, Sprite critter)
        {
            _cards = cards;
            _frames = frames;
            _back = back;
            _shine = shine;
            _boosters = boosters;
            _glow = glow;
            _critter = critter;
            _rarities = null;
            _byId = null;
        }
    }
}
