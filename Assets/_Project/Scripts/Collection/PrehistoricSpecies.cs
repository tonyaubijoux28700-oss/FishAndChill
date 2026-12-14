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
        [SerializeField, Tooltip("Plat préféré du petit, à la nurserie.")] private Diet _taste;
        [SerializeField, Tooltip("Là où on l'observe une fois relâchée.")] private Habitat _habitat;
        [SerializeField, Tooltip("Vit au fond au lieu de nager en pleine eau.")] private bool _bottomDweller;
        [SerializeField, TextArea] private string _description;
        [SerializeField, Tooltip("La bête ranimée.")] private Sprite _sprite;
        [SerializeField, Tooltip("La même en pièces animées.")] private BeastRig _rig;
        [SerializeField, Tooltip("L'empreinte vide de tout le fossile.")] private Sprite _imprint;
        [SerializeField, Tooltip("Les morceaux, de gauche à droite, tous à la taille de l'empreinte pour s'y superposer.")] private Sprite[] _pieces = new Sprite[0];

        [SerializeField, Tooltip("Nurserie, gros plan : le bébé puis le jeune (l'adulte est la bête ranimée).")] private Sprite[] _growing = new Sprite[0];
        [SerializeField, Tooltip("Nurserie, dans la salle : bébé, jeune, adulte, en tout petit.")] private Sprite[] _small = new Sprite[0];
        [SerializeField, Tooltip("Le fossile entier, en petit, dans la cuve de la salle.")] private Sprite _smallFossil;

        public string Id => _id;
        public string DisplayName => _displayName;
        public string ScientificName => _scientificName;
        public string ZoneId => _zoneId;
        public string Period => _period;
        public int AgeMillionYears => _ageMillionYears;
        public Vector2 SizeRangeCm => _sizeRangeCm;
        public bool Feminine => _feminine;
        public Diet Taste => _taste;
        public Habitat Habitat => _habitat;
        public bool BottomDweller => _bottomDweller;
        public Sprite SmallFossil => _smallFossil;
        public string Description => _description;
        public Sprite Sprite => _sprite;
        public BeastRig Rig => _rig;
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
            _taste = row.Taste;
            _bottomDweller = row.BottomDweller;
            _description = row.Description;
            _sprite = sprite;
            _imprint = imprint;
            _pieces = pieces;
        }

        /// <summary>Les dessins de la nurserie (génération).</summary>
        public void ConfigureNursery(BeastRig rig, Sprite[] growing, Sprite[] small, Sprite smallFossil, Habitat habitat)
        {
            _rig = rig;
            _habitat = habitat;
            _growing = growing;
            _small = small;
            _smallFossil = smallFossil;
        }

        /// <summary>Le dessin de la bête à cet âge, pour le gros plan.</summary>
        public Sprite AtAge(AgeStage stage) => (int)stage < _growing.Length && _growing[(int)stage] != null ? _growing[(int)stage] : _sprite;

        /// <summary>Le même en tout petit, pour les bassins de la salle.</summary>
        public Sprite SmallAtAge(AgeStage stage) => (int)stage < _small.Length ? _small[(int)stage] : _sprite;
    }
}
