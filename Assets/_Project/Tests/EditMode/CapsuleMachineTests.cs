using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Player;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class CapsuleMachineTests
    {
        private static readonly Rarity[] Outfits =
        {
            Rarity.Common, Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic, Rarity.Legendary, Rarity.Legendary,
        };

        [Test]
        public void Chances_AddUpToOneHundred_AndRarerIsHarder()
        {
            var all = (Rarity[])System.Enum.GetValues(typeof(Rarity));
            Assert.AreEqual(100, all.Sum(CapsuleMachine.Chance));
            for (int i = 1; i < all.Length; i++)
            {
                Assert.Less(CapsuleMachine.Chance(all[i]), CapsuleMachine.Chance(all[i - 1]));
                Assert.Greater(CapsuleMachine.TicketCost(all[i]), CapsuleMachine.TicketCost(all[i - 1]));
            }
        }

        [Test]
        public void Draw_FollowsTheDisplayedChances()
        {
            var random = new System.Random(7);
            var counts = new int[5];
            const int draws = 100000;
            for (int i = 0; i < draws; i++) counts[(int)Outfits[CapsuleMachine.Draw(Outfits, (float)random.NextDouble(), (float)random.NextDouble())]]++;
            for (int r = 0; r < counts.Length; r++) Assert.AreEqual(CapsuleMachine.Chance((Rarity)r), counts[r] * 100f / draws, 0.6f);
        }

        [Test]
        public void Draw_StaysInTheList_AtTheEnds()
        {
            Assert.AreEqual(0, CapsuleMachine.Draw(Outfits, 0f, 0f));
            Assert.AreEqual(Outfits.Length - 1, CapsuleMachine.Draw(Outfits, 1f, 1f));
            Assert.AreEqual(-1, CapsuleMachine.Draw(new Rarity[0], 0.5f, 0.5f));
            Assert.AreEqual(0, CapsuleMachine.Draw(new[] { Rarity.Epic }, 0.99f, 0.2f));
        }
    }
}
