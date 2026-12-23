using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    /// <summary>Les habitants des Maldives : le jardin de corail qui pousse commande après commande.</summary>
    public sealed class MaldivesVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void Each_order_grows_the_coral_garden_until_it_is_finished()
        {
            for (int i = 0; i < CoralNursery.Steps; i++)
            {
                Assert.That(CoralNursery.Grown, Is.EqualTo(i));
                Assert.That(CoralNursery.Ready, Is.False);
                Assert.That(CoralNursery.Advance(), Is.Not.Empty);
            }

            Assert.That(CoralNursery.Ready, Is.True);
            Assert.That(CoralNursery.Advance(), Is.Empty);
            Assert.That(FloatingGarden.Grown, Is.EqualTo(0), "le potager d'Iara compte à part");
        }

        [Test]
        public void The_three_of_them_help_the_garden()
        {
            foreach (string id in new[] { "aicha", "ibrahim", "yassir" }) Assert.That(CoralNursery.Lives(id), Is.True);
            foreach (string id in new[] { "iara", "naar", "tavita" }) Assert.That(CoralNursery.Lives(id), Is.False);
        }
    }
}
