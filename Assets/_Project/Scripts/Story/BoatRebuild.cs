using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// La barque d'Ingrid, dans les fjords de Norvège : chaque commande servie à Ingrid ou au pasteur Halvor fait avancer la
    /// barque de son père sur le chantier (membrures, premiers bordages, coque fermée, peinture) ; finie, elle navigue sur le
    /// fjord pendant la journée. Gardé avec les habitants rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class BoatRebuild
    {
        /// <summary>Étapes du chantier, de la quille seule à la barque peinte.</summary>
        public const int Steps = 4;

        private const string Flag = "barque-fjords:";

        private static readonly string[] Lines =
        {
            "Avec ce que tu m'as apporté, j'ai pu acheter du chêne. Va voir le chantier : les membrures sont posées, on voit déjà la forme de la barque.",
            "Les premiers bordages sont cloués ! Chacun recouvre un peu celui du dessous, comme le faisait mon père. Comme le faisait son père aussi.",
            "La coque est fermée. Elle sent le pin et le goudron... Sander dit que ça sent la vieille chaussette. Il n'a aucun goût.",
            "Le dernier coup de pinceau est donné. La barque de mon père est prête !",
        };

        /// <summary>Ceux qui passent les commandes du chantier : Ingrid et le pasteur Halvor.</summary>
        public static bool Lives(string id) => id == "ingrid" || id == "halvor";

        /// <summary>Les habitants des fjords, Sander compris (pour la pose dans la scène).</summary>
        public static bool Family(string id) => Lives(id) || id == "sander";

        /// <summary>Combien d'étapes sont faites (0 à <see cref="Steps"/>).</summary>
        public static int Built
        {
            get
            {
                int built = 0;
                while (built < Steps && VillagerMemory.HasMet(Flag + (built + 1))) built++;
                return built;
            }
        }

        /// <summary>Finie : elle navigue sur le fjord le jour.</summary>
        public static bool Ready => Built >= Steps;

        /// <summary>Une commande servie : la barque avance d'une étape. Ce qu'on en dit (rien une fois finie).</summary>
        public static string[] Advance()
        {
            int built = Built;
            if (built >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (built + 1));
            if (built + 1 < Steps) return new[] { Lines[built], $"(La barque d'Ingrid : {built + 1} / {Steps} étapes.)" };
            return new[]
            {
                Lines[built],
                "Demain, on la met à l'eau. Regarde le fjord pendant la journée : tu la verras passer, voile au vent. Merci, du fond du coeur.",
                "(La barque d'Ingrid est finie : elle navigue maintenant sur le fjord chaque jour.)",
            };
        }
    }
}
