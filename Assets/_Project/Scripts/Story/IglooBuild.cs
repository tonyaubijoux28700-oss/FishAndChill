using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// L'igloo de Nuka, sur la banquise : chaque commande servie à un habitant du camp le fait monter d'un rang ; fini, il
    /// s'éclaire chaque nuit, tout le camp veille devant et l'aurore passe au-dessus de la glace. Gardé avec les habitants
    /// rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class IglooBuild
    {
        /// <summary>Rangs de blocs à poser.</summary>
        public const int Steps = 4;

        /// <summary>L'heure où la veillée finit : chacun entre dormir dans l'igloo.</summary>
        public const float VigilEnd = 1f;

        private const string Flag = "igloo-banquise:";

        private static readonly string[] Lines =
        {
            "Avec un bon repas dans le ventre, on porte mieux les blocs ! Nuka a fini un rang de plus. Va voir son igloo, près de la crevasse.",
            "Et encore un rang ! L'igloo arrive déjà plus haut que la tête de Nuka. Bon, ce n'est pas très haut.",
            "Le mur se referme, il ne reste que le toit. C'est la partie difficile : chaque bloc tient grâce à son voisin. Comme nous.",
            "Le dernier bloc est posé, celui du sommet. L'igloo de Nuka est fini !",
        };

        /// <summary>Les habitants de la banquise.</summary>
        public static bool Lives(string id) => id == "anik" || id == "siku" || id == "nuka";

        /// <summary>Combien de rangs sont posés (0 à <see cref="Steps"/>).</summary>
        public static int Built
        {
            get
            {
                int built = 0;
                while (built < Steps && VillagerMemory.HasMet(Flag + (built + 1))) built++;
                return built;
            }
        }

        /// <summary>L'igloo est fini : on y veille chaque nuit.</summary>
        public static bool Ready => Built >= Steps;

        /// <summary>Est-ce l'heure de la veillée, pour qui finit sa journée à <paramref name="homeHour"/> ?</summary>
        public static bool IsVigil(float hour, float homeHour) => Ready && (hour >= homeHour || hour < VigilEnd);

        /// <summary>Une commande servie : un rang de plus. Ce qu'on en dit (rien une fois l'igloo fini).</summary>
        public static string[] Advance()
        {
            int built = Built;
            if (built >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (built + 1));
            if (built + 1 < Steps) return new[] { Lines[built], $"(L'igloo de Nuka : {built + 1} / {Steps} rangs.)" };
            return new[]
            {
                Lines[built],
                "Ce soir, on y allume la lampe à huile, et on veille tous devant. Viens à la tombée de la nuit, et pense à lever la tête.",
                "(Chaque soir, le camp veille maintenant devant l'igloo, sous l'aurore.)",
            };
        }
    }
}
