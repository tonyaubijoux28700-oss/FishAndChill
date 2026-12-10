using UnityEngine;

namespace FishAndChill.Pets
{
    /// <summary>
    /// Une autre couleur d'un animal (le caméléon sur le sable, la roche, le plancher) : mêmes images que
    /// <see cref="PetDefinition"/>, 3 directions × 3 images et l'attente.
    /// </summary>
    [System.Serializable]
    public sealed class PetSkin
    {
        [SerializeField] private Sprite[] _down = new Sprite[3];
        [SerializeField] private Sprite[] _up = new Sprite[3];
        [SerializeField] private Sprite[] _side = new Sprite[3];
        [SerializeField] private Sprite[] _idle = new Sprite[2];

        public Sprite[] Down => _down;
        public Sprite[] Up => _up;
        public Sprite[] Side => _side;
        public Sprite[] Idle => _idle;
    }
}
