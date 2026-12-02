using FishAndChill.Collection;
using FishAndChill.Gear;
using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// La quête « Introduction », donnée par le conservateur à la fin de l'arrivée sur Mahana : rapporter
    /// <see cref="Species"/> espèces différentes, acheter le deuxième appât de la boutique (<see cref="SecondBait"/>) avec
    /// l'argent des doublons, puis retourner voir le conservateur, qui lance « Remplir l'aquarium ». Tant qu'elle est en
    /// cours (<see cref="Active"/>), pas de fragment d'artefact au bout de la ligne. Ses étapes sont gardées avec les
    /// habitants rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class IntroQuest
    {
        public const int Species = 3;

        private const string Curator = "conservateur";
        private const string BaitFlag = "quete-introduction:appat";
        private const string DoneFlag = "quete-introduction:fin";

        /// <summary>Donnée (le conservateur rencontré) et pas encore terminée.</summary>
        public static bool Active => VillagerMemory.HasMet(Curator) && !Done;

        public static bool BaitBought => VillagerMemory.HasMet(BaitFlag);
        public static bool Done => VillagerMemory.HasMet(DoneFlag);

        public static void MarkBaitBought() => VillagerMemory.MarkMet(BaitFlag);
        public static void MarkDone() => VillagerMemory.MarkMet(DoneFlag);

        /// <summary>Le deuxième appât de la vitrine (le leurre de légende n'y est pas).</summary>
        public static Bait SecondBait(PlayerProgress progress)
        {
            BaitCatalog catalog = progress != null ? progress.BaitCatalog : null;
            int seen = 0;
            for (int i = 0; catalog != null && i < catalog.Baits.Count; i++)
            {
                if (catalog.Baits[i] == null || catalog.Baits[i].Universal) continue;
                if (++seen == 2) return catalog.Baits[i];
            }

            return null;
        }

        /// <summary>Le nom de cet appât, pour les répliques et le journal.</summary>
        public static string SecondBaitName(PlayerProgress progress)
        {
            Bait bait = SecondBait(progress);
            return bait != null ? bait.DisplayName : "un nouvel appât";
        }
    }
}
