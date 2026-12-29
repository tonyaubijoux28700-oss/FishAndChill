namespace FishAndChill.Story
{
    /// <summary>Un personnage de quête à qui l'on parle avec E quand il attend quelque part ; l'invite et la touche passent par <see cref="Pets.PetHunt"/>.</summary>
    public interface IStoryTalker
    {
        /// <summary>Le joueur est à sa portée, et il a quelque chose à dire.</summary>
        bool CanTalk { get; }

        /// <summary>Après « E : ».</summary>
        string Prompt { get; }

        void Talk();
    }
}
