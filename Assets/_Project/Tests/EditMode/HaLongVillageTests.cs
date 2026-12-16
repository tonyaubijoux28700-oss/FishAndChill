using FishAndChill.Story;
using FishAndChill.UI;
using FishAndChill.Villagers;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    /// <summary>La vie de la baie d'Ha Long : la fête des lanternes, et le journal qui défile quand les commandes s'accumulent.</summary>
    public sealed class HaLongVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void Each_order_hangs_a_pair_then_the_festival_is_back()
        {
            for (int i = 0; i < LanternFestival.Steps; i++)
            {
                Assert.That(LanternFestival.Hung, Is.EqualTo(i));
                Assert.That(LanternFestival.Ready, Is.False);
                Assert.That(LanternFestival.Advance(), Is.Not.Empty);
            }

            Assert.That(LanternFestival.Ready, Is.True);
            Assert.That(LanternFestival.Advance(), Is.Empty);
        }

        [Test]
        public void The_lanterns_are_kept_in_the_save()
        {
            LanternFestival.Advance();
            LanternFestival.Advance();
            System.Collections.Generic.List<string> saved = VillagerMemory.Capture();
            VillagerMemory.Load(null);
            Assert.That(LanternFestival.Hung, Is.EqualTo(0));
            VillagerMemory.Load(saved);
            Assert.That(LanternFestival.Hung, Is.EqualTo(2));
            Assert.That(LakePainting.Done, Is.EqualTo(0), "le tableau de Camille compte à part");
        }

        [TestCase(0, 3, 8, 5, 0)]     // liste courte : rien ne bouge
        [TestCase(0, 7, 8, 11, 0)]    // encore dans la fenêtre
        [TestCase(0, 8, 8, 11, 1)]    // une ligne plus bas
        [TestCase(0, 10, 8, 11, 3)]   // la dernière
        [TestCase(3, 0, 8, 11, 0)]    // retour au début
        [TestCase(3, 2, 8, 4, 0)]     // la liste a raccourci
        public void The_list_follows_the_chosen_quest(int top, int selected, int visible, int count, int expected) =>
            Assert.That(ListWindow.Top(top, selected, visible, count), Is.EqualTo(expected));
    }
}
