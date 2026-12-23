using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// Le jardin de corail d'Aïcha, dans le lagon des Maldives : chaque commande servie à Aïcha, Ibrahim ou Yassir le fait grandir
    /// d'une étape (boutures, couleurs, récif, jardin plein de vie) ; fini, une tortue et une raie manta viennent y tourner. Gardé
    /// avec les habitants rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class CoralNursery
    {
        /// <summary>Étapes de pousse, des cadres nus au jardin plein de vie.</summary>
        public const int Steps = 4;

        private const string Flag = "corail-maldives:";

        private static readonly string[] Lines =
        {
            "Les premières boutures sont accrochées aux cadres ! Elles sont toutes pâles, mais elles tiennent. Regarde dans le lagon, derrière les bouées.",
            "Ça pousse, et les couleurs reviennent ! Il y a même des poissons-clowns qui visitent. Ils font les difficiles, mais ils vont rester.",
            "Le récif s'étend tout seul entre les cadres. Un corail cerveau, un bénitier bleu... Personne ne les a plantés, ceux-là !",
            "On ne voit plus un bout de métal, juste du corail. Le jardin est fini !",
        };

        /// <summary>Les habitants des Maldives ; tous les trois passent des commandes.</summary>
        public static bool Lives(string id) => id == "aicha" || id == "ibrahim" || id == "yassir";

        /// <summary>Combien d'étapes ont poussé (0 à <see cref="Steps"/>).</summary>
        public static int Grown
        {
            get
            {
                int grown = 0;
                while (grown < Steps && VillagerMemory.HasMet(Flag + (grown + 1))) grown++;
                return grown;
            }
        }

        /// <summary>Tout a poussé : la tortue et la raie manta viennent.</summary>
        public static bool Ready => Grown >= Steps;

        /// <summary>Une commande servie : le jardin pousse d'une étape. Ce qu'on en dit (rien une fois fini).</summary>
        public static string[] Advance()
        {
            int grown = Grown;
            if (grown >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (grown + 1));
            if (grown + 1 < Steps) return new[] { Lines[grown], $"(Le jardin de corail : {grown + 1} / {Steps} étapes.)" };
            return new[]
            {
                Lines[grown],
                "Et reste un peu au bord de l'eau : une tortue a déjà trouvé l'adresse. Et derrière elle, la grande ombre... c'est une raie manta !",
                "(Le jardin de corail est fini : une tortue et une raie manta viennent y tourner.)",
            };
        }
    }
}
