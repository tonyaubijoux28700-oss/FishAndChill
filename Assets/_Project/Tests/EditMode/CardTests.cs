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
            foreach (double c in CardRules.Basic.Chances) sum += c;
            Assert.AreEqual(1.0, sum, 1e-9);
            Assert.AreEqual(7, CardRules.Basic.Chances.Length);
            for (int i = 1; i <= (int)CardRarity.Legend; i++) Assert.Less(CardRules.Basic.Chances[i], CardRules.Basic.Chances[i - 1]);
        }

        [Test]
        public void RollRarity_FollowsTheTable()
        {
            Assert.AreEqual(CardRarity.Common, CardRules.RollRarity(0.0));
            Assert.AreEqual(CardRarity.Common, CardRules.RollRarity(0.49));
            Assert.AreEqual(CardRarity.Uncommon, CardRules.RollRarity(0.5));
            Assert.AreEqual(CardRarity.Rare, CardRules.RollRarity(0.80));
            Assert.AreEqual(CardRarity.Epic, CardRules.RollRarity(0.95));
            Assert.AreEqual(CardRarity.Legendary, CardRules.RollRarity(0.97));
            Assert.AreEqual(CardRarity.Legend, CardRules.RollRarity(0.979));
            Assert.AreEqual(CardRarity.Prehistoric, CardRules.RollRarity(0.99));
            Assert.AreEqual(CardRarity.Prehistoric, CardRules.RollRarity(0.9999999));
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
        public void Boosters_PricierMeansRarer()
        {
            Assert.AreEqual(3, CardRules.Boosters.Length);
            for (int b = 0; b < CardRules.Boosters.Length; b++)
            {
                CardRules.Booster booster = CardRules.Boosters[b];
                double sum = 0.0;
                foreach (double c in booster.Chances) sum += c;
                Assert.AreEqual(1.0, sum, 1e-9, booster.Name);
                Assert.AreEqual(7, booster.Chances.Length);
                if (b == 0) continue;
                CardRules.Booster cheaper = CardRules.Boosters[b - 1];
                Assert.Greater(booster.Price, cheaper.Price);
                Assert.Greater(booster.RareOrBetter, cheaper.RareOrBetter);
                Assert.Greater(booster.Chances[(int)CardRarity.Legend], cheaper.Chances[(int)CardRarity.Legend]);
                Assert.Greater(booster.Chances[(int)CardRarity.Prehistoric], cheaper.Chances[(int)CardRarity.Prehistoric]);
                Assert.Greater(booster.ShinyChance, cheaper.ShinyChance);
            }
        }

        [Test]
        public void AbyssBooster_NeverGivesCommons()
        {
            CardRules.Booster abyss = CardRules.Boosters[2];
            var cards = new List<CardRarity>();
            foreach (CardRarity r in System.Enum.GetValues(typeof(CardRarity))) cards.Add(r);
            var random = new System.Random(11);
            for (int i = 0; i < 500; i++)
            {
                Assert.AreNotEqual(CardRarity.Common, cards[CardRules.Draw(random, cards, abyss.Chances)]);
            }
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

        [Test]
        public void Filter_MissingShinyAndRarity()
        {
            Assert.IsTrue(CardFilter.Matches(CardFilter.Kind.All, CardRarity.Rare, 0, 0));
            Assert.IsTrue(CardFilter.Matches(CardFilter.Kind.Missing, CardRarity.Rare, 0, 0));
            Assert.IsFalse(CardFilter.Matches(CardFilter.Kind.Missing, CardRarity.Rare, 2, 0));
            Assert.IsTrue(CardFilter.Matches(CardFilter.Kind.Shiny, CardRarity.Common, 3, 1));
            Assert.IsFalse(CardFilter.Matches(CardFilter.Kind.Shiny, CardRarity.Common, 3, 0));
            Assert.IsTrue(CardFilter.Matches(CardFilter.Kind.Epic, CardRarity.Epic, 1, 0));
            Assert.IsFalse(CardFilter.Matches(CardFilter.Kind.Epic, CardRarity.Rare, 1, 0));
            // Une carte manquante ne trahit pas sa rareté.
            Assert.IsFalse(CardFilter.Matches(CardFilter.Kind.Epic, CardRarity.Epic, 0, 0));
            Assert.AreEqual(CardRarity.Legendary, CardFilter.RarityOf(CardFilter.Kind.Legendary));
        }
    }
}
