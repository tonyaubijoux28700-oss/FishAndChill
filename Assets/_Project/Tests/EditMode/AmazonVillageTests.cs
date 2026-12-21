using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    /// <summary>La famille du fleuve Amazone : le potager flottant d'Iara qui pousse commande après commande.</summary>
    public sealed class AmazonVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void Each_order_grows_the_garden_until_it_is_finished()
        {
            for (int i = 0; i < FloatingGarden.Steps; i++)
            {
                Assert.That(FloatingGarden.Grown, Is.EqualTo(i));
                Assert.That(FloatingGarden.Ready, Is.False);
                Assert.That(FloatingGarden.Advance(), Is.Not.Empty);
            }

            Assert.That(FloatingGarden.Ready, Is.True);
            Assert.That(FloatingGarden.Advance(), Is.Empty);
            Assert.That(IglooBuild.Built, Is.EqualTo(0), "l'igloo de la banquise compte à part");
            Assert.That(LanternFestival.Hung, Is.EqualTo(0), "les lanternes d'Ha Long comptent à part");
        }

        [Test]
        public void Only_the_grown_ups_pass_the_garden_orders()
        {
            Assert.That(FloatingGarden.Lives("iara"), Is.True);
            Assert.That(FloatingGarden.Lives("raimundo"), Is.True);
            Assert.That(FloatingGarden.Lives("caua"), Is.False);
            Assert.That(FloatingGarden.Family("caua"), Is.True);
            Assert.That(FloatingGarden.Lives("mai"), Is.False);
        }

        [Test]
        public void The_last_step_announces_the_hummingbirds()
        {
            for (int i = 0; i < FloatingGarden.Steps - 1; i++) FloatingGarden.Advance();
            string[] last = FloatingGarden.Advance();
            Assert.That(string.Join(" ", last), Does.Contain("colibris"));
        }
    }
}
