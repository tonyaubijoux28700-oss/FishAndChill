using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// Crêpe, la tortue verte blessée que soigne Tilly sur la plage de la Grande Barrière : chaque commande servie à Tilly, Lachlan ou
    /// Barnaby la guérit d'une étape (filet coupé, appétit, nage, retour à la mer) ; relâchée, elle revient nager devant la plage.
    /// Gardé avec les habitants rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class TurtleCare
    {
        /// <summary>Étapes de la guérison, du filet au retour à la mer.</summary>
        public const int Steps = 4;

        private const string Flag = "tortue-barriere:";

        private static readonly string[] Lines =
        {
            "Ça y est, le filet est coupé ! Sa nageoire est pansée, et le poste de secours a prêté un parasol. Crêpe a la meilleure place de la plage.",
            "Crêpe a mangé ! Trois salades de mer d'un coup. Et elle a boudé la quatrième, c'est très bon signe.",
            "Plus de pansement ! Elle fait des tours de bassin toute la journée. Elle commence à le trouver petit, son bassin.",
            "C'est le grand jour. On l'a portée à quatre jusqu'à l'eau, elle a donné un coup de nageoire, et hop... partie !",
        };

        /// <summary>Les habitants de la Grande Barrière ; tous les trois passent des commandes.</summary>
        public static bool Lives(string id) => id == "tilly" || id == "lachlan" || id == "barnaby";

        /// <summary>Combien d'étapes sont passées (0 à <see cref="Steps"/>).</summary>
        public static int Healed
        {
            get
            {
                int healed = 0;
                while (healed < Steps && VillagerMemory.HasMet(Flag + (healed + 1))) healed++;
                return healed;
            }
        }

        /// <summary>Elle est guérie et rendue à la mer.</summary>
        public static bool Free => Healed >= Steps;

        /// <summary>Une commande servie : la tortue va mieux d'une étape. Ce qu'on en dit (rien une fois relâchée).</summary>
        public static string[] Advance()
        {
            int healed = Healed;
            if (healed >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (healed + 1));
            if (healed + 1 < Steps) return new[] { Lines[healed], $"(La tortue Crêpe : {healed + 1} / {Steps} étapes.)" };
            return new[]
            {
                Lines[healed],
                "Et tu sais quoi ? Elle n'est pas allée bien loin. Regarde devant la plage, près du ponton : elle vient dire bonjour !",
                "(La tortue Crêpe est guérie : elle nage devant la plage.)",
            };
        }
    }
}
