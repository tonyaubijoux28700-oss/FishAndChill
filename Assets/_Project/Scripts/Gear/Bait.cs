using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.Gear
{
    /// <summary>
    /// Un appât (ScriptableObject) : vendu par paquet de quelques utilisations (ou illimité), il attire surtout ses
    /// espèces favorites, et selon sa nature les gros poissons rares, les espèces de nuit ou seulement les chasseurs.
    /// Une utilisation part à chaque lancer.
    /// </summary>
    [CreateAssetMenu(menuName = "FishAndChill/Appât", fileName = "Appat")]
    public sealed class Bait : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField, TextArea] private string _description;
        [SerializeField, Min(0), Tooltip("Prix d'un paquet (0 = gratuit).")] private int _price;
        [SerializeField, Min(0), Tooltip("Utilisations par paquet (0 = illimité).")] private int _uses;

        [SerializeField, Tooltip("Espèces que cet appât attire particulièrement.")]
        private List<FishSpecies> _favorites = new List<FishSpecies>();
        [SerializeField, Min(1f)] private float _favoriteBonus = 3f;

        [SerializeField, Min(0f), Tooltip("Multiplicateur des espèces rares, épiques et légendaires.")] private float _rareBonus = 1f;
        [SerializeField, Min(0f), Tooltip("Multiplicateur des espèces de nuit, quand il fait nuit (appât lumineux).")] private float _nightBonus = 1f;
        [SerializeField, Tooltip("Leurre : les espèces qui ne sont pas ses favorites mordent deux fois moins.")] private bool _favoritesOnly;
        [SerializeField, Range(0.3f, 1.5f), Tooltip("Attente de la touche (fraction de l'attente normale).")] private float _biteWaitFactor = 1f;
        [SerializeField, Tooltip("Famille du leurre : les espèces qui mordent à ce type le préfèrent.")] private LureType _lureType;
        [SerializeField, Tooltip("Ce qui le distingue des autres modèles de son type (nage, couleur, solidité).")] private string _model;
        [SerializeField, Tooltip("Leurre de légende : tout mord, sans condition de leurre ni d'hameçon.")] private bool _universal;

        [SerializeField, Tooltip("Appât de la Dr Hina Teva : convient à tous les types de leurre (l'hameçon compte toujours).")] private bool _labBait;

        public string Id => name;
        public string DisplayName => string.IsNullOrEmpty(_displayName) ? name : _displayName;
        public Sprite Icon => _icon;
        public string Description => _description;
        public int Price => _price;
        public int Uses => _uses;
        public bool Unlimited => _uses <= 0;
        public float BiteWaitFactor => _biteWaitFactor;
        public IReadOnlyList<FishSpecies> Favorites => _favorites;
        public LureType LureType => _lureType;
        public string Model => _model;

        /// <summary>Le leurre de légende : toutes les espèces y mordent, quels que soient leur leurre et leur hameçon.</summary>
        public bool Universal => _universal;

        /// <summary>Réglage du leurre de légende (génération des données).</summary>
        public void SetUniversal(bool universal) => _universal = universal;

        /// <summary>L'appât du labo : aucune espèce n'exige un autre leurre, mais l'hameçon compte toujours.</summary>
        public bool LabBait => _labBait;

        public void SetLabBait(bool labBait) => _labBait = labBait;

        /// <summary>Se vend-il à la boutique ? (ni le leurre de légende, ni l'appât du labo)</summary>
        public bool ForSale => !_universal && !_labBait;

        /// <summary>L'espèce préfère cet appât : elle mord à son type de leurre, ou elle est dans sa liste.</summary>
        public bool IsFavorite(FishSpecies species) => species != null && (_favorites.Contains(species) || ContainsType(species.Lures));

        private bool ContainsType(IReadOnlyCollection<LureType> lures)
        {
            if (lures == null) return false;
            foreach (LureType type in lures)
            {
                if (type == _lureType) return true;
            }

            return false;
        }

        /// <summary>Type de leurre et petite phrase sur le modèle (génération des données).</summary>
        public void ConfigureType(LureType type, string model)
        {
            _lureType = type;
            _model = model;
        }

        /// <summary>Multiplicateur de fréquence de cette espèce avec cet appât (de nuit ou de jour).</summary>
        public float Multiplier(FishSpecies species, bool isNight)
        {
            if (species == null)
            {
                return 1f;
            }

            float multiplier = _labBait ? 1f : IsFavorite(species) ? _favoriteBonus : _favoritesOnly ? 0.5f : 1f;
            if (species.Rarity >= Rarity.Rare)
            {
                multiplier *= _rareBonus;
            }

            if (isNight && species.ActiveTime == ActiveTime.Night)
            {
                multiplier *= _nightBonus;
            }

            return multiplier;
        }

        /// <summary>Réglage complet (génération des données et tests).</summary>
        public void Configure(string displayName, string description, int price, int uses, IEnumerable<FishSpecies> favorites,
            float rareBonus = 1f, float nightBonus = 1f, bool favoritesOnly = false, float biteWaitFactor = 1f, Sprite icon = null)
        {
            _displayName = displayName;
            _description = description;
            _price = price;
            _uses = uses;
            _favorites = new List<FishSpecies>(favorites ?? new FishSpecies[0]);
            _rareBonus = rareBonus;
            _nightBonus = nightBonus;
            _favoritesOnly = favoritesOnly;
            _biteWaitFactor = biteWaitFactor;
            _icon = icon;
        }
    }
}
