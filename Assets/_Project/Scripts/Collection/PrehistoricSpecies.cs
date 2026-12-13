using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Une espèce préhistorique, connue par son fossile puis ranimée. Fiche créée par la génération d'après
    /// <c>Data/Prehistoire.csv</c>, avec ses dessins (<c>Art/Prehistoire/</c>).
    /// </summary>
    public sealed class PrehistoricSpecies : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private string _scientificName;
        [SerializeField, Tooltip("Zone où se trouvent ses fossiles (nom de l'asset de zone).")] private string _zoneId;
        [SerializeField] private string _period;
        [SerializeField] private int _ageMillionYears;
        [SerializeField] private Vector2 _sizeRangeCm;
        [SerializeField] private bool _feminine;
        [SerializeField, TextArea] private string _description;
        [SerializeField, Tooltip("La bête ranimée.")] private Sprite _sprite;
        [SerializeField, Tooltip("L'empreinte vide de tout le fossile.")] private Sprite _imprint;
        [SerializeField, Tooltip("Les morceaux, de gauche à droite, tous à la taille de l'empreinte pour s'y superposer.")] private Sprite[] _pieces = new Sprite[0];

        public string Id => _id;
        public string DisplayName => _displayName;
        public string ScientificName => _scientificName;
        public string ZoneId => _zoneId;
        public string Period => _period;
        public int AgeMillionYears => _ageMillionYears;
        public Vector2 SizeRangeCm => _sizeRangeCm;
        public bool Feminine => _feminine;
        public string Description => _description;
        public Sprite Sprite => _sprite;
        public Sprite Imprint => _imprint;
        public IReadOnlyList<Sprite> Pieces => _pieces;

        /// <summary>Remplit la fiche (génération et tests).</summary>
        public void Configure(PrehistoricRow row, Sprite sprite, Sprite imprint, Sprite[] pieces)
        {
            _id = row.Id;
            _displayName = row.Name;
            _scientificName = row.ScientificName;
            _zoneId = row.Zone;
            _period = row.Period;
            _ageMillionYears = row.AgeMillionYears;
            _sizeRangeCm = new Vector2(row.MinSizeCm, row.MaxSizeCm);
            _feminine = row.Feminine;
            _description = row.Description;
            _sprite = sprite;
            _imprint = imprint;
            _pieces = pieces;
        }
    }
}
