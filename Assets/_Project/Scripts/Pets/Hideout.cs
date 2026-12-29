using System.Collections;
using UnityEngine;

namespace FishAndChill.Pets
{
    /// <summary>
    /// Une cachette d'un des trois animaux en fuite, menée par <see cref="PetHunt"/> : ce qu'on voit tant qu'il s'y cache
    /// (<see cref="Tick"/>), ce que propose E quand on est à portée (<see cref="Prompt"/>), et la découverte (<see cref="Act"/>).
    /// </summary>
    public abstract class Hideout
    {
        protected readonly PetHunt Hunt;

        protected Hideout(PetHunt hunt, PetDefinition pet)
        {
            Hunt = hunt;
            Pet = pet;
        }

        public PetDefinition Pet { get; }

        /// <summary>Ce que fait E ici ; null si le joueur est trop loin.</summary>
        public abstract string Prompt(Vector2 player);

        /// <summary>La petite scène de la découverte (le joueur est immobile pendant ce temps).</summary>
        public abstract IEnumerator Act(Vector2 player);

        /// <summary>À chaque image ; <paramref name="hiding"/> : l'animal s'y cache en ce moment.</summary>
        public abstract void Tick(bool hiding, Vector2 player, Vector2 facing, float dt);
    }
}
