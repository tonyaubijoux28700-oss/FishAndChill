using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Un milieu naturel où l'on observe les bêtes préhistoriques relâchées (longue-vue de la nurserie, <c>UI.ObservationView</c>).
    /// Il sert à plusieurs espèces (colonne « Milieu » de <c>Data/Prehistoire.csv</c>). Dessin de 960×540, mesures en pixels depuis
    /// le haut à gauche. Créé par <c>Editor/HabitatSetup</c>.
    /// </summary>
    public sealed class Habitat : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _backdrop;
        [SerializeField, Tooltip("Plantes qui se balancent, posées par leur pied.")] private Sprite[] _plants = new Sprite[0];
        [SerializeField] private Vector2[] _plantFeet = new Vector2[0];
        [SerializeField, Tooltip("Banc de petits poissons qui passe au loin (facultatif).")] private Sprite _school;
        [SerializeField, Tooltip("D'où montent les bulles.")] private Vector2 _bubbles;
        [SerializeField, Tooltip("Haut de l'eau où l'on peut nager, et niveau du fond.")] private Vector2 _depth;

        public string Id => _id;
        public string DisplayName => _displayName;
        public Sprite Backdrop => _backdrop;
        public Sprite[] Plants => _plants;
        public Vector2[] PlantFeet => _plantFeet;
        public Sprite School => _school;
        public Vector2 Bubbles => _bubbles;
        public float Top => _depth.x;
        public float Bottom => _depth.y;

        public void Configure(string id, string displayName, Sprite backdrop, Sprite[] plants, Vector2[] feet, Sprite school, Vector2 bubbles, Vector2 depth)
        {
            _id = id;
            _displayName = displayName;
            _backdrop = backdrop;
            _plants = plants;
            _plantFeet = feet;
            _school = school;
            _bubbles = bubbles;
            _depth = depth;
        }
    }
}
