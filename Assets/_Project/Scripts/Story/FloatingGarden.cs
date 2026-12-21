using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// Le potager flottant d'Iara, sur le fleuve Amazone : chaque commande servie à Iara ou à Seu Raimundo le fait pousser d'une
    /// étape (manioc, piments, fruit de la passion, papayer) ; fini, les colibris viennent le visiter le jour. Gardé avec les
    /// habitants rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class FloatingGarden
    {
        /// <summary>Étapes de pousse, du radeau nu au papayer.</summary>
        public const int Steps = 4;

        private const string Flag = "potager-amazonie:";

        private static readonly string[] Lines =
        {
            "Avec ce que tu m'as apporté, on a pu acheter des boutures de manioc. Regarde le radeau : les premières pousses sont plantées !",
            "Le manioc a pris, et les piments aussi. Rouges, jaunes... Seu Raimundo dit qu'ils piquent comme des fourmis.",
            "La treille est montée ! Le fruit de la passion grimpe déjà dessus, et Cauã a posé des pots de fleurs partout.",
            "Le papayer est planté au milieu, dans son tonneau. Le potager flottant est fini !",
        };

        /// <summary>Ceux qui passent les commandes du potager : Iara et Seu Raimundo.</summary>
        public static bool Lives(string id) => id == "iara" || id == "raimundo";

        /// <summary>La famille du fleuve, Cauã compris (pour la pose dans la scène).</summary>
        public static bool Family(string id) => Lives(id) || id == "caua";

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

        /// <summary>Tout a poussé : les colibris viennent le jour.</summary>
        public static bool Ready => Grown >= Steps;

        /// <summary>Une commande servie : le potager pousse d'une étape. Ce qu'on en dit (rien une fois fini).</summary>
        public static string[] Advance()
        {
            int grown = Grown;
            if (grown >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (grown + 1));
            if (grown + 1 < Steps) return new[] { Lines[grown], $"(Le potager flottant d'Iara : {grown + 1} / {Steps} étapes.)" };
            return new[]
            {
                Lines[grown],
                "Reste un peu, regarde : les colibris arrivent déjà. Ils savent toujours où sont les fleurs. Merci, vraiment.",
                "(Le potager flottant d'Iara est fini : les colibris viennent le visiter chaque jour.)",
            };
        }
    }
}
