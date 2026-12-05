using System.Collections.Generic;
using FishAndChill.Collection;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class CardTests
    {
        [Test]
        public void Chances_AddUpToOne_LegendsRarest()
        {
            double sum = 0.0;
            foreach (double c in CardRules.RarityChances) sum += c;
            Assert.AreEqual(1.0, sum, 1e-9);
            Assert.AreEqual(6, CardRules.RarityChances.Length);
            for (int i = 1; i < CardRules.RarityChances.Length; i++) Assert.Less(CardRules.RarityChances[i], CardRules.RarityChances[i - 1]);
        }

        [Test]
        public void RollRarity_FollowsTheTable()
        {
            Assert.AreEqual(CardRarity.Common, CardRules.RollRarity(0.0));
            Assert.AreEqual(CardRarity.Common, CardRules.RollRarity(0.49));
            Assert.AreEqual(CardRarity.Uncommon, CardRules.RollRarity(0.5));
            Assert.AreEqual(CardRarity.Rare, CardRules.RollRarity(0.80));
            Assert.AreEqual(CardRarity.Epic, CardRules.RollRarity(0.95));
            Assert.AreEqual(CardRarity.Legendary, CardRules.RollRarity(0.99));
            Assert.AreEqual(CardRarity.Legend, CardRules.RollRarity(0.9995));
        }

        [Test]
        public void Shiny_OneInTwenty()
        {
            Assert.IsTrue(CardRules.RollShiny(0.01));
            Assert.IsFalse(CardRules.RollShiny(0.05));
        }

        [Test]
        public void Draw_FallsBackToARarityThatExists()
        {
            var onlyRare = new List<CardRarity> { CardRarity.Rare, CardRarity.Rare };
            var random = new System.Random(3);
            for (int i = 0; i < 50; i++)
            {
                int pick = CardRules.Draw(random, onlyRare);
                Assert.That(pick, Is.InRange(0, 1));
            }

            Assert.AreEqual(-1, CardRules.Draw(random, new List<CardRarity>()));
        }

        [Test]
        public void Draw_IsMostlyCommon()
        {
            var cards = new List<CardRarity>();
            foreach (CardRarity r in System.Enum.GetValues(typeof(CardRarity))) cards.Add(r);
            var random = new System.Random(7);
            int common = 0;
            for (int i = 0; i < 2000; i++)
            {
                if (cards[CardRules.Draw(random, cards)] == CardRarity.Common) common++;
            }

            Assert.That(common, Is.InRange(900, 1100));
        }

        [Test]
        public void Album_CountsCopiesAndShinies()
        {
            var album = new CardAlbum();
            Assert.IsTrue(album.Add("perche", false));
            Assert.IsFalse(album.Add("perche", false));
            Assert.IsTrue(album.Add("perche", true));   // première brillante : nouvelle aussi
            Assert.IsFalse(album.Add("perche", true));
            Assert.AreEqual(4, album.CountOf("perche"));
            Assert.AreEqual(2, album.ShinyCountOf("perche"));
            Assert.AreEqual(1, album.DistinctCount);
            Assert.AreEqual(1, album.ShinyDistinctCount);
            Assert.IsFalse(album.Has("brochet"));
        }

        [Test]
        public void Album_Restore_IgnoresEmptyAndClampsShinies()
        {
            var album = new CardAlbum();
            album.Restore(new[] { "a", "b", "" }, new[] { 2, 0, 5 }, new[] { 9, 1, 1 });
            Assert.AreEqual(2, album.CountOf("a"));
            Assert.AreEqual(2, album.ShinyCountOf("a"));
            Assert.IsFalse(album.Has("b"));
            Assert.AreEqual(1, album.DistinctCount);
        }
    }
}
