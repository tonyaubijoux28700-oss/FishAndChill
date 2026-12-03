using FishAndChill.Collection;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class HomeTankTests
    {
        [Test]
        public void Egg_HatchesTheNextDay_NotTheSameDay()
        {
            var tank = new HomeTank();
            Assert.That(tank.PlaceEgg("IleMahana", 4), Is.True);
            Assert.That(tank.ReadyToHatch(4), Is.False);
            Assert.That(tank.ReadyToHatch(5), Is.True);
            tank.Hatch("scarus-psittacus");
            Assert.That(tank.HasFish && !tank.HasEgg && tank.IsFry, Is.True);
        }

        [Test]
        public void OnlyOneGuest_NoSecondEgg()
        {
            var tank = new HomeTank();
            tank.PlaceEgg("IleMahana", 0);
            Assert.That(tank.PlaceEgg("Fjords", 0), Is.False);
            tank.Hatch("a");
            Assert.That(tank.PlaceEgg("Fjords", 1), Is.False);
            tank.Empty();
            Assert.That(tank.PlaceEgg("Fjords", 1), Is.True);
        }

        [Test]
        public void Feeding_OncePerDay_GrowsToAdult()
        {
            var tank = new HomeTank();
            tank.PlaceEgg("z", 0);
            tank.Hatch("a");
            Assert.That(tank.Feed(1), Is.True);
            Assert.That(tank.Feed(1), Is.False);
            Assert.That(tank.Hungry(1), Is.False);
            tank.Feed(2);
            tank.Feed(3);
            tank.Feed(4);
            Assert.That(tank.Growth, Is.EqualTo(1f));
            Assert.That(tank.FedDays, Is.EqualTo(HomeTank.GrowthStages));
        }

        [Test]
        public void OnlyRodFish_NoLegend_CanHatch()
        {
            Assert.That(HomeTank.Hatchable(CreatureKind.Fish, CatchMethod.Rod, Rarity.Rare), Is.True);
            Assert.That(HomeTank.Hatchable(CreatureKind.Fish, CatchMethod.Rod, Rarity.Legendary), Is.False);
            Assert.That(HomeTank.Hatchable(CreatureKind.Crustacean, CatchMethod.Rod, Rarity.Common), Is.False);
            Assert.That(HomeTank.Hatchable(CreatureKind.Fish, CatchMethod.Net, Rarity.Common), Is.False);
        }

        [Test]
        public void OldSave_WithoutIntroSteps_SkipsTheIntro()
        {
            Assert.That(FishAndChill.Story.IntroQuest.IsOldSave(new[] { "conservateur" }, true, 5), Is.True);
            Assert.That(FishAndChill.Story.IntroQuest.IsOldSave(new[] { "conservateur" }, false, 40), Is.True);
            Assert.That(FishAndChill.Story.IntroQuest.IsOldSave(new[] { "conservateur" }, false, 3), Is.False);
            Assert.That(FishAndChill.Story.IntroQuest.IsOldSave(new[] { "conservateur", "quete-introduction:appat" }, true, 40), Is.False);
        }

        [Test]
        public void DayStartsInTheMorning()
        {
            Assert.That(HomeTank.DayOf(5.9), Is.EqualTo(HomeTank.DayOf(-1.0 + 24.0 - 18.0)));
            Assert.That(HomeTank.DayOf(30.0), Is.EqualTo(HomeTank.DayOf(6.0) + 1));
            Assert.That(HomeTank.DayOf(29.9), Is.EqualTo(HomeTank.DayOf(6.0)));
        }

        [Test]
        public void EggInBag_IsNotSellable_AndStaysAfterDeposit()
        {
            var bag = new Inventory(3);
            bag.TryAdd(CaughtFish.Egg("IleMahana"));
            Assert.That(FishShop.IsSellable(bag.Fish, 0, new AquariumCollection()), Is.False);
            DepositResult result = new AquariumCollection().Deposit(bag);
            Assert.That(result.NewSpecies, Is.Empty);
            Assert.That(bag.Count, Is.EqualTo(1));
            Assert.That(bag.Fish[0].IsEgg, Is.True);
        }
    }
}
