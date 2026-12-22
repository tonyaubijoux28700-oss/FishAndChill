using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// Le fanal du cargo, sur la Côte des Squelettes : chaque commande servie à Naar, la silhouette voilée, le fait avancer
    /// (panneau solaire et batteries, guirlande, lanterne sur le mât, puis la flamme) ; fini, il brille toutes les nuits sur l'épave.
    /// Gardé avec les habitants rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class WreckLight
    {
        public const string Keeper = "naar";

        /// <summary>Étapes, de l'épave nue au fanal allumé.</summary>
        public const int Steps = 4;

        private const string Flag = "fanal-squelettes:";

        private static readonly string[] Lines =
        {
            "Un panneau. Deux batteries. Le soleil d'ici brûle tout. Autant qu'il serve.",
            "La guirlande tient, du mât au château. Le vent joue déjà avec.",
            "La lanterne est au sommet du mât. Elle attend. Moi aussi.",
            "C'est fait. Ce soir, l'épave aura un oeil ouvert.",
        };

        public static bool Lives(string id) => id == Keeper;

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

        /// <summary>Fini : il s'allume à la nuit tombée.</summary>
        public static bool Ready => Built >= Steps;

        /// <summary>Une commande servie : le fanal avance d'une étape. Ce que Naar en dit (rien une fois fini).</summary>
        public static string[] Advance()
        {
            int built = Built;
            if (built >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (built + 1));
            if (built + 1 < Steps) return new[] { Lines[built], $"(Le fanal du cargo : {built + 1} / {Steps} étapes.)" };
            return new[]
            {
                Lines[built],
                "Ceux qui passent au large verront une vraie lumière. Pas l'autre. Celle qui ment.",
                "(Le fanal du cargo est fini : il brille maintenant chaque nuit sur l'épave.)",
            };
        }
    }
}
