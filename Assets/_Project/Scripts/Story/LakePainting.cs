using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// Le tableau de Camille, au lac d'Annecy : il avance d'une étape à chaque commande servie ; à la dernière, elle l'offre au
    /// pêcheur, qui le retrouve accroché chez lui. Gardé avec les habitants rencontrés (<see cref="VillagerMemory"/>), donc
    /// dans la sauvegarde.
    /// </summary>
    public static class LakePainting
    {
        /// <summary>Identifiant de la peintre.</summary>
        public const string Painter = "camille";

        /// <summary>Commandes à servir pour que le tableau soit fini.</summary>
        public const int Steps = 4;

        private const string Flag = "tableau-camille:";

        private static readonly string[] Lines =
        {
            "Ces reflets, sur ses écailles... Mais oui ! C'est ce bleu-là qu'il me fallait pour la montagne. Regarde, elle prend forme !",
            "Attends, ne bouge plus, je le note. Voilà mon lac ! Enfin, voilà l'eau. C'est déjà beaucoup.",
            "Cette fois, j'ai mis le petit sapin de l'îlot. Il ne manque presque rien... Je déteste quand il ne manque presque rien.",
            "Et voilà. Fini. C'est bien la première fois que je dis ce mot sans tout effacer après.",
        };

        /// <summary>Combien d'étapes sont peintes (0 à <see cref="Steps"/>).</summary>
        public static int Done
        {
            get
            {
                int done = 0;
                while (done < Steps && VillagerMemory.HasMet(Flag + (done + 1))) done++;
                return done;
            }
        }

        /// <summary>Fini et offert : il est accroché dans la maison du pêcheur.</summary>
        public static bool Given => Done >= Steps;

        /// <summary>Ce qu'on voit sur le chevalet : l'avancée du tableau, puis l'esquisse du suivant.</summary>
        public static int OnEasel => Given ? 0 : Done;

        /// <summary>Une commande servie : le tableau avance. Ce qu'elle en dit (rien une fois le tableau offert).</summary>
        public static string[] Advance()
        {
            int done = Done;
            if (done >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (done + 1));
            if (done + 1 < Steps) return new[] { Lines[done], $"(Le tableau de Camille avance : {done + 1} / {Steps}.)" };
            return new[]
            {
                Lines[done],
                "Il est pour toi. Si, si ! Sans tes poissons, j'en serais encore au ciel. Il sera mieux chez toi que sous mon lit.",
                "(Camille t'offre « Le lac au matin ». Il est accroché au mur de ta maison.)",
            };
        }
    }
}
