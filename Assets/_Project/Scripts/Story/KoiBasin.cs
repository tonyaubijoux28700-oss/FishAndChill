using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// Le vieux bassin aux carpes du sanctuaire, dans la baie d'Izu : chaque commande servie à Hana, Genzo ou Fumiko le remet en état
    /// d'une étape, et ramène une carpe koï. Gardé avec les habitants rencontrés (<see cref="VillagerMemory"/>), donc dans la
    /// sauvegarde.
    /// </summary>
    public static class KoiBasin
    {
        /// <summary>Étapes, et autant de carpes.</summary>
        public const int Steps = 4;

        private const string Flag = "bassin-izu:";

        private static readonly string[] Lines =
        {
            "Le bassin est tout propre ! On a sorti trois seaux de feuilles, une branche et une vieille sandale. Et la première carpe est revenue, la blanche et rouge.",
            "La carpe dorée est arrivée ! On a planté des nénuphars et installé le bambou à bascule. Tu l'entendras faire toc.",
            "Voilà la noire ! Elle boude un peu les autres, mais elle vient quand même manger. Et les nénuphars fleurissent.",
            "La dernière est là : la blanche avec un rond rouge sur la tête. On dit qu'elle porte chance. Les lotus se sont ouverts le matin même !",
        };

        /// <summary>Les habitants qui remettent le bassin en état ; tous les trois passent des commandes.</summary>
        public static bool Lives(string id) => id == "hana" || id == "genzo" || id == "fumiko";

        /// <summary>Combien d'étapes sont faites, donc combien de carpes nagent (0 à <see cref="Steps"/>).</summary>
        public static int Koi
        {
            get
            {
                int koi = 0;
                while (koi < Steps && VillagerMemory.HasMet(Flag + (koi + 1))) koi++;
                return koi;
            }
        }

        /// <summary>Les quatre carpes sont là, tout est en fleurs.</summary>
        public static bool Ready => Koi >= Steps;

        /// <summary>Une commande servie : une carpe de plus. Ce qu'on en dit (rien une fois le bassin fini).</summary>
        public static string[] Advance()
        {
            int koi = Koi;
            if (koi >= Steps) return new string[0];
            VillagerMemory.MarkMet(Flag + (koi + 1));
            if (koi + 1 < Steps) return new[] { Lines[koi], $"(Le bassin aux carpes : {koi + 1} / {Steps} étapes.)" };
            return new[]
            {
                Lines[koi],
                "La lanterne est rallumée aussi. Va les voir, les quatre ensemble, près de l'allée du sanctuaire !",
                "(Le bassin aux carpes est terminé.)",
            };
        }
    }
}
