using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class MenuAccessTests
    {
        [SetUp, TearDown]
        public void Clean() => VillagerMemory.Load(null);

        [Test]
        public void Notebook_ComesWithTheThreeFirstSpecies()
        {
            VillagerMemory.MarkMet("conservateur");
            Assert.That(MenuAccess.Notebook || MenuAccess.NotebookDue, Is.False);
            IntroQuest.MarkShopOpen();
            Assert.That(MenuAccess.NotebookDue && !MenuAccess.Notebook, Is.True);
            MenuAccess.MarkNotebook();
            Assert.That(MenuAccess.Notebook && !MenuAccess.NotebookDue, Is.True);
        }

        [Test]
        public void FinishedIntro_KeepsTheNotebookAndTheDailyQuests()
        {
            VillagerMemory.MarkMet("conservateur");
            Assert.That(MenuAccess.DailyQuests, Is.False);
            IntroQuest.MarkOrdersExplained();
            Assert.That(MenuAccess.DailyQuests, Is.True);
            VillagerMemory.Load(null);
            VillagerMemory.MarkMet("conservateur");
            IntroQuest.MarkAquariumGiven();
            Assert.That(MenuAccess.Notebook && MenuAccess.DailyQuests && !MenuAccess.NotebookDue, Is.True);
        }

        [Test]
        public void Tabs_AlreadyThere_AreNotNew_ButTheNextOnesAre()
        {
            MenuAccess.Settle(new[] { "sac" });
            Assert.That(MenuAccess.IsNew("outils"), Is.False, "pas avant la fin de l'arrivée");
            VillagerMemory.MarkMet("conservateur");
            MenuAccess.Settle(new[] { "sac" });
            MenuAccess.Settle(new[] { "sac", "outils" });
            Assert.That(!MenuAccess.IsNew("sac") && MenuAccess.IsNew("outils"), Is.True);
            VillagerMemory.Load(VillagerMemory.Capture());
            MenuAccess.See("outils");
            Assert.That(MenuAccess.IsNew("outils"), Is.False);
        }
    }
}
