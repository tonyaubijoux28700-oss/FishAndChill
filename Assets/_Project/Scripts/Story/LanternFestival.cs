using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// La fête des lanternes de la baie d'Ha Long : chaque commande servie à un habitant de la baie accroche une paire de
    /// lanternes sur la passerelle ; quand elles y sont toutes, elles s'allument chaque soir. Gardé avec les habitants
    /// rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class LanternFestival
    {
        /// <summary>Paires de lanternes à accrocher.</summary>
        public const int Steps = 5;

        private const string Flag = "lanternes-ha-long:";

        private static readonly string[] Lines =
        {
            "Tiens, regarde la passerelle ! Autrefois, on y accrochait des lanternes pour la fête. Un poisson partagé, une paire de lanternes : on recommence ?",
            "Et deux lanternes de plus sur la passerelle ! On commence à la voir de loin.",
            "Voilà la troisième paire. Les anciens disent que les lanternes montrent le chemin à ceux qui sont en mer.",
            "Encore une paire ! Il n'en manque plus qu'une, et tout le village regarde déjà la passerelle.",
            "La dernière paire est accrochée. Cette fois, ça y est : la fête des lanternes est de retour !",
        };

        /// <summary>Les habitants de la baie d'Ha Long.</summary>
        public static bool Lives(string id) => id == "mai" || id == "bao" || id == "linh" || id == "nam";

        /// <summary>Combien de paires sont accrochées (0 à <see cref="Steps"/>).</summary>
        public static int Hung
        {
            get
            {
                int hung = 0;
                while (hung < Steps && VillagerMemory.HasMet(Flag + (hung + 1))) hung++;
                return hung;
            }
        }

        /// <summary>Toutes accrochées : la fête a lieu chaque soir.</summary>
        public static bool Ready => Hung >= Steps;

        /// <summary>Une commande servie : une paire de plus. Ce qu'on en dit (rien une fois la passerelle complète).</summary>
        public static string[] Advance()
        {
            int hung = Hung;
            if (hung >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (hung + 1));
            if (hung + 1 < Steps) return new[] { Lines[hung], $"(Les lanternes de la passerelle : {hung + 1} / {Steps} paires.)" };
            return new[]
            {
                Lines[hung],
                "Reviens à la tombée de la nuit. On allumera tout, et on posera des lotus de lumière sur l'eau. C'est grâce à toi.",
                "(Chaque soir, les lanternes s'allument maintenant sur la baie d'Ha Long.)",
            };
        }
    }
}
