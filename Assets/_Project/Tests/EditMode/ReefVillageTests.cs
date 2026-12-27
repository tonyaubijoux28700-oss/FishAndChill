using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    /// <summary>Les habitants de la Grande Barrière : la tortue Crêpe qui guérit commande après commande.</summary>
    public sealed class ReefVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void Each_order_heals_the_turtle_until_she_is_free()
        {
            for (int i = 0; i < TurtleCare.Steps; i++)
            {
                Assert.That(TurtleCare.Healed, Is.EqualTo(i));
                Assert.That(TurtleCare.Free, Is.False);
                Assert.That(TurtleCare.Advance(), Is.Not.Empty);
            }

            Assert.That(TurtleCare.Free, Is.True);
            Assert.That(TurtleCare.Advance(), Is.Empty);
            Assert.That(CoralNursery.Grown, Is.EqualTo(0), "le jardin de corail compte à part");
        }

        [Test]
        public void The_three_of_them_help_the_turtle()
        {
            foreach (string id in new[] { "tilly", "lachlan", "barnaby" }) Assert.That(TurtleCare.Lives(id), Is.True);
            foreach (string id in new[] { "aicha", "naar", "tavita" }) Assert.That(TurtleCare.Lives(id), Is.False);
        }
    }
}
