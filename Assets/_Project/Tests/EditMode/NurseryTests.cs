using System.Linq;
using FishAndChill.Collection;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class NurseryTests
    {
        [Test]
        public void OneMealADay_ThreePerStage()
        {
            var nursery = new Nursery();
            Assert.AreEqual(0, nursery.Welcome("a"));
            Assert.AreEqual(-1, nursery.Welcome("a"));
            for (int day = 1; day <= 6; day++)
            {
                Assert.IsTrue(nursery.Feed(0, day, false));
                Assert.IsFalse(nursery.Feed(0, day, false));
                Assert.AreEqual(day >= 6 ? AgeStage.Adult : day >= 3 ? AgeStage.Young : AgeStage.Baby, nursery.Stage(0));
            }

            Assert.IsFalse(nursery.Hungry(0, 7));
            CollectionAssert.AreEqual(new[] { "a" }, nursery.Grown);
            Assert.IsFalse(nursery.KnowsTaste("a"));
        }

        [Test]
        public void FavoriteMeal_CountsDouble_AndIsRemembered()
        {
            var nursery = new Nursery();
            nursery.Welcome("a");
            for (int day = 1; day <= 3; day++) nursery.Feed(0, day, true);
            Assert.AreEqual(AgeStage.Adult, nursery.Stage(0));
            Assert.IsTrue(nursery.KnowsTaste("a"));
        }

        [Test]
        public void ForgottenBaby_Waits()
        {
            var nursery = new Nursery();
            nursery.Welcome("a");
            nursery.Feed(0, 1, false);
            Assert.IsTrue(nursery.Hungry(0, 50));
            Assert.AreEqual(1, nursery.Meals(0));
        }

        [Test]
        public void FullNursery_OnlyAnAdultGivesItsPlace()
        {
            var nursery = new Nursery();
            foreach (string id in new[] { "a", "b", "c" }) nursery.Welcome(id);
            Assert.AreEqual(-1, nursery.Welcome("d"));
            for (int day = 1; day <= 3; day++) nursery.Feed(1, day, true);
            Assert.AreEqual(1, nursery.Welcome("d"));
            Assert.AreEqual(AgeStage.Adult, nursery.StageOf("b"));
            Assert.IsTrue(nursery.IsReleased("b"));
            Assert.AreEqual(AgeStage.Baby, nursery.StageOf("d"));
            Assert.AreEqual(-1, nursery.Welcome("b"));
        }

        [Test]
        public void OnlyAnAdult_IsReleased_AndFreesItsTank()
        {
            var nursery = new Nursery();
            nursery.Welcome("a");
            Assert.IsFalse(nursery.Release(0));
            for (int day = 1; day <= 3; day++) nursery.Feed(0, day, true);
            Assert.IsFalse(nursery.IsReleased("a"));
            Assert.IsTrue(nursery.Release(0));
            Assert.IsFalse(nursery.Release(0));
            Assert.IsTrue(nursery.IsReleased("a"));
            Assert.IsNull(nursery.SpeciesIn(0));
            Assert.AreEqual(AgeStage.Adult, nursery.StageOf("a"));
            Assert.AreEqual(-1, nursery.Welcome("a"));
        }

        [Test]
        public void Restore_KeepsEverything_AndAcceptsOldSaves()
        {
            var nursery = new Nursery();
            nursery.Restore(new[] { "", "b" }, new[] { 0, 4 }, new[] { -1, 8 }, new[] { "z" }, new[] { "b" });
            Assert.IsNull(nursery.SpeciesIn(0));
            Assert.AreEqual(AgeStage.Young, nursery.Stage(1));
            Assert.IsFalse(nursery.Hungry(1, 8));
            Assert.IsTrue(nursery.KnowsTaste("b"));
            Assert.AreEqual(AgeStage.Adult, nursery.StageOf("z"));
            nursery.Restore(null, null, null, null, null);
            Assert.AreEqual(0, nursery.NextTank());
            Assert.IsFalse(nursery.Grown.Any());
        }

        [Test]
        public void Diets_MatchTheCatch()
        {
            Assert.IsTrue(DietRules.Likes(Diet.SmallFish, false, 19f, Rarity.Common));
            Assert.IsFalse(DietRules.Likes(Diet.SmallFish, true, 5f, Rarity.Common));
            Assert.IsTrue(DietRules.Likes(Diet.MediumFish, false, 20f, Rarity.Common));
            Assert.IsTrue(DietRules.Likes(Diet.BigFish, false, 50f, Rarity.Common));
            Assert.IsTrue(DietRules.Likes(Diet.RareFish, false, 5f, Rarity.Epic));
            Assert.IsTrue(DietRules.Likes(Diet.Critters, true, 5f, Rarity.Common));
            Assert.AreEqual(Diet.Critters, DietRules.Parse("Bestioles"));
            Assert.Throws<System.FormatException>(() => DietRules.Parse("gateau"));
        }
    }
}
