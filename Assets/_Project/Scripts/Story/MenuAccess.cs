using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// Ce que le joueur a reçu, donc les menus qu'il peut ouvrir (logique pure, testée). Le sac, la carte et le journal sont
    /// remis par le conservateur pendant l'arrivée (<see cref="IntroScene"/>) ; le carnet, quand les trois premières espèces
    /// sont rendues (<see cref="NotebookDue"/>). Dans les menus, un onglet n'existe qu'avec son premier objet, et bouge
    /// tant qu'on ne l'a pas regardé (<see cref="IsNew"/>). Gardé dans <see cref="VillagerMemory"/>.
    /// </summary>
    public static class MenuAccess
    {
        private const string NotebookFlag = "objet:carnet";
        private const string TabPrefix = "onglet:";
        private const string TabsFlag = TabPrefix + "suivis";

        /// <summary>Le carnet de poissons ; une partie qui a fini l'introduction l'a forcément.</summary>
        public static bool Notebook => !IntroQuest.Running || VillagerMemory.HasMet(NotebookFlag);
        public static void MarkNotebook() => VillagerMemory.MarkMet(NotebookFlag);

        /// <summary>Le conservateur vient de le promettre : il reste à le montrer en grand.</summary>
        public static bool NotebookDue => IntroQuest.Running && IntroQuest.ShopOpen && !Notebook;

        // ---------- Onglets du sac ----------

        public static bool Relics(PlayerProgress progress) => IntroQuest.Done || !IntroQuest.Running || progress.Pearls.Found.Any();
        public static bool Treasures(PlayerProgress progress) => progress.Treasures.HasShovel;
        public static bool Cards(PlayerProgress progress) => progress.Cards.DistinctCount > 0;

        public static bool Tools(PlayerProgress progress) => progress.HasNet || progress.Treasures.HasShovel || progress.Fossils.HasHammer
            || progress.Fossils.HasBrush || progress.Lantern.Owned;

        /// <summary>Le lagon a sa licence d'office : l'onglet attend le voilier réparé, ou la première licence d'ailleurs.</summary>
        public static bool Licences(PlayerProgress progress) => progress.Licences.Chapter > 1 || progress.Licences.Count > 1;

        // ---------- Onglets du carnet et du journal ----------

        public static bool NetPages(PlayerProgress progress) => progress.HasNet;
        public static bool PrehistoryPages(PlayerProgress progress) => progress.Fossils.Step == FossilStep.Cleaned;
        public static bool DailyQuests => !IntroQuest.Running || IntroQuest.OrdersExplained;

        // ---------- Onglets pas encore regardés ----------

        public static bool IsNew(string tab) => VillagerMemory.HasMet(TabsFlag) && !VillagerMemory.HasMet(TabPrefix + tab);

        public static void See(string tab)
        {
            if (!VillagerMemory.HasMet(TabPrefix + tab)) VillagerMemory.MarkMet(TabPrefix + tab);
        }

        /// <summary>Au premier passage dans une partie, les onglets déjà là ne sont pas des nouveautés.</summary>
        public static void Settle(IEnumerable<string> shown)
        {
            if (VillagerMemory.HasMet(TabsFlag) || !VillagerMemory.HasMet("conservateur")) return;   // rien avant la fin de l'arrivée
            foreach (string tab in shown) See(tab);
            VillagerMemory.MarkMet(TabsFlag);
        }
    }
}
