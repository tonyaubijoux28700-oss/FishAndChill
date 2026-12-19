using System;
using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>Façon de vivre d'une espèce dans une grande vitre.</summary>
    public enum TankBehaviour
    {
        /// <summary>Nage dans son milieu, entre ses deux hauteurs.</summary>
        Swim,

        /// <summary>Glisse sur le sable et s'y arrête (raies).</summary>
        Bottom,

        /// <summary>Reste dans son trou, la tête dehors (murène).</summary>
        Hole,

        /// <summary>Se colle sous une autre espèce dès qu'elle est là (rémora), nage seule sinon.</summary>
        Escort,

        /// <summary>À fleur d'eau, la tête à moitié dehors (quatre-yeux).</summary>
        Surface,

        /// <summary>Posé sur un tronc ou une pierre, il y avance un peu de temps en temps (pléco).</summary>
        Perch,
    }

    /// <summary>
    /// Les milieux d'un étage de l'aquarium en grande vitre (récif, tombant, grand bleu…) et la place de chaque espèce :
    /// son milieu, sa hauteur, son banc, son dessin agrandi. Créé par la génération à partir de
    /// <c>Data/Milieux_Aquarium.csv</c>. Une espèce absente de la table reçoit un milieu selon sa taille.
    /// </summary>
    [CreateAssetMenu(menuName = "FishAndChill/Milieux d'aquarium", fileName = "Milieux")]
    public sealed class AquariumHabitats : ScriptableObject
    {
        [Serializable]
        public sealed class Habitat
        {
            [Tooltip("Nom dans la table (recif, tombant…).")] public string Id;
            [Tooltip("Début et fin, en cases depuis le bord gauche du bassin.")] public Vector2 Span;
            [Tooltip("Couleur de l'eau, vers laquelle tirent les poissons éloignés.")] public Color Water;
        }

        [Serializable]
        public sealed class Place
        {
            public FishSpecies Species;
            [Min(0)] public int Habitat;
            public TankBehaviour Behaviour;
            [Tooltip("Manière de nager (croisière, picore, affût, flâne).")] public SwimGait Gait;
            [Min(1)] public int School = 1;
            [Tooltip("Hauteur de nage la plus basse et la plus haute (0 au fond, 1 en surface).")] public Vector2 Depth = new Vector2(0.2f, 0.8f);
            [Range(0, 2), Tooltip("0 loin, 1 milieu, 2 près de la vitre.")] public int Plane = 1;
            [Tooltip("Images propres à ce bassin (géants, murène) ; vide : la miniature de l'espèce.")] public Sprite[] Frames = new Sprite[0];
            [Tooltip("Escorte : sous quelle espèce.")] public FishSpecies Host;
            [Tooltip("Trou ou perchoir : où, en cases depuis le coin bas gauche de l'eau. Nage et fond : début et fin de son coin (0 : choisi tout seul).")] public Vector2 Spot;
        }

        [SerializeField] private List<Habitat> _habitats = new List<Habitat>();
        [SerializeField] private List<Place> _places = new List<Place>();
        [SerializeField, Tooltip("Hauteur du fond tous les une case, en cases au-dessus du bas de l'eau.")] private float[] _ground = new float[0];
        [SerializeField, Min(0f), Tooltip("Hauteur de la surface, en cases au-dessus du bas de l'eau (0 : l'eau va jusqu'en haut de la vitre).")] private float _surface;

        public IReadOnlyList<Habitat> Habitats => _habitats;
        public IReadOnlyList<Place> Places => _places;

        /// <summary>Hauteur de la surface quand on la voit (0 : l'eau remplit toute la vitre).</summary>
        public float Surface => _surface;

        /// <summary>Hauteur du fond à cette distance du bord gauche du bassin.</summary>
        public float Ground(float x) => AquariumMath.GroundAt(_ground, x);

        /// <summary>Rang d'une espèce parmi celles de son milieu (pour lui trouver un coin à elle).</summary>
        public int RankOf(Place place)
        {
            int rank = 0;
            foreach (Place other in _places)
            {
                if (other == place) return rank;
                if (other.Habitat == place.Habitat) rank++;
            }

            return rank + (place.Species != null ? Mathf.Abs(Animator.StringToHash(place.Species.Id)) % 7 : 0);   // espèce hors de la table
        }

        /// <summary>La place d'une espèce ; si la table ne la connaît pas, un milieu d'après la longueur de sa miniature.</summary>
        public Place PlaceOf(FishSpecies species, float lengthUnits, bool onBottom)
        {
            foreach (Place place in _places)
            {
                if (place.Species == species) return place;
            }

            return new Place
            {
                Species = species,
                Habitat = AquariumMath.DefaultHabitat(lengthUnits, onBottom, _habitats.Count),
                Behaviour = onBottom ? TankBehaviour.Bottom : TankBehaviour.Swim,
                School = AquariumMath.SchoolSize(lengthUnits, onBottom),
            };
        }

        /// <summary>Remplit les milieux (génération).</summary>
        public void Set(List<Habitat> habitats, List<Place> places, float[] ground, float surface = 0f)
        {
            _habitats = habitats;
            _places = places;
            _ground = ground;
            _surface = surface;
        }
    }
}
