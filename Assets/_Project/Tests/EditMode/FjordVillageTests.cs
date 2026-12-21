using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    /// <summary>Les habitants des fjords : la barque d'Ingrid qui avance commande après commande.</summary>
    public sealed class FjordVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void Each_order_builds_the_boat_until_it_is_finished()
        {
            for (int i = 0; i < BoatRebuild.Steps; i++)
            {
                Assert.That(BoatRebuild.Built, Is.EqualTo(i));
                Assert.That(BoatRebuild.Ready, Is.False);
                Assert.That(BoatRebuild.Advance(), Is.Not.Empty);
            }

            Assert.That(BoatRebuild.Ready, Is.True);
            Assert.That(BoatRebuild.Advance(), Is.Empty);
            Assert.That(FloatingGarden.Grown, Is.EqualTo(0), "le potager d'Iara compte à part");
        }

        [Test]
        public void Only_the_grown_ups_pass_the_boat_orders()
        {
            Assert.That(BoatRebuild.Lives("ingrid"), Is.True);
            Assert.That(BoatRebuild.Lives("halvor"), Is.True);
            Assert.That(BoatRebuild.Lives("sander"), Is.False);
            Assert.That(BoatRebuild.Family("sander"), Is.True);
            Assert.That(BoatRebuild.Lives("iara"), Is.False);
        }
    }
}
