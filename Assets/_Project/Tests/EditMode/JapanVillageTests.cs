using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    /// <summary>Les habitants de la baie d'Izu : le bassin aux carpes, remis en état commande après commande.</summary>
    public sealed class JapanVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void Each_order_brings_back_a_koi()
        {
            for (int i = 0; i < KoiBasin.Steps; i++)
            {
                Assert.That(KoiBasin.Koi, Is.EqualTo(i));
                Assert.That(KoiBasin.Ready, Is.False);
                Assert.That(KoiBasin.Advance(), Is.Not.Empty);
            }

            Assert.That(KoiBasin.Ready, Is.True);
            Assert.That(KoiBasin.Advance(), Is.Empty);
            Assert.That(TurtleCare.Healed, Is.EqualTo(0), "la tortue de la Grande Barrière compte à part");
        }

        [Test]
        public void Chiyo_keeps_out_of_it()
        {
            foreach (string id in new[] { "hana", "genzo", "fumiko" }) Assert.That(KoiBasin.Lives(id), Is.True);
            foreach (string id in new[] { "chiyo", "tilly", "naar" }) Assert.That(KoiBasin.Lives(id), Is.False);
        }
    }
}
