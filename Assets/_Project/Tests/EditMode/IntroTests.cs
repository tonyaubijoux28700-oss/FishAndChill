using FishAndChill.Collection;
using FishAndChill.Gear;
using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Tests
{
    /// <summary>L'introduction : ordre des objectifs, heure qui suit l'histoire, portes et vitrines qui s'ouvrent.</summary>
    public sealed class IntroTests
    {
        private PlayerProgress _progress;

        [SetUp]
        public void NewGame()
        {
            VillagerMemory.Load(null);
            VillagerRequests.Load(null);
            _progress = new GameObject("Progression").AddComponent<PlayerProgress>();
            var so = new SerializedObject(_progress);
            foreach ((string field, string type) in new[] { ("_gearCatalog", "GearCatalog"), ("_baitCatalog", "BaitCatalog") })
            {
                string[] found = AssetDatabase.FindAssets($"t:{type}");
                so.FindProperty(field).objectReferenceValue = AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(found[0]));
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            _progress.EnsureCreated();
        }

        [TearDown]
        public void Clean()
        {
            Object.DestroyImmediate(_progress.gameObject);
            VillagerMemory.Load(null);
            VillagerRequests.Load(null);
        }

        private static FishSpecies Fish(string id)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:FishSpecies"))
            {
                var species = AssetDatabase.LoadAssetAtPath<FishSpecies>(AssetDatabase.GUIDToAssetPath(guid));
                if (species.Id == id) return species;
            }

            return null;
        }

        private void Expose(params string[] ids)
        {
            foreach (string id in ids) _progress.Aquarium.Restore(new CaughtFish(Fish(id), 20f));
        }

        private bool Bag(string id) => _progress.Bag.TryAdd(new CaughtFish(Fish(id), 20f));

        private void Expect(int stage, IntroObjective.Goal goal)
        {
            IntroObjective now = IntroObjective.Current(_progress);
            Assert.That(now, Is.Not.Null);
            Assert.That(now.Stage, Is.EqualTo(stage), now.Title);
            Assert.That(now.Target, Is.EqualTo(goal), now.Title);
        }

        [Test]
        public void NothingBeforeTheCurator_NorAfterTheKey()
        {
            Assert.That(IntroObjective.Current(_progress), Is.Null);
            VillagerMemory.MarkMet("conservateur");
            Assert.That(IntroObjective.Current(_progress), Is.Not.Null);
            IntroQuest.SkipForOldSave();
            Assert.That(IntroObjective.Current(_progress), Is.Null);
            Assert.That(IntroQuest.IslandOpen && IntroQuest.ShopOpen && IntroQuest.LabOpen && IntroQuest.LighthouseOpen && IntroQuest.EverythingOnSale, Is.True);
            Assert.That(IntroQuest.OrdersOpen("linh"), Is.True);
        }

        [Test]
        public void Objectives_FollowTheStory_FromTheBeachToTheKey()
        {
            VillagerMemory.MarkMet("conservateur");
            Expect(0, IntroObjective.Goal.Water);
            Bag("abudefduf-vaigiensis");
            Bag("abudefduf-vaigiensis");
            Assert.That(IntroObjective.Current(_progress).Count, Is.EqualTo(1), "deux fois la même espèce");
            Expose("abudefduf-vaigiensis", "acanthurus-triostegus");
            Bag("chaetodon-auriga");
            Expect(1, IntroObjective.Goal.Curator);
            Assert.That(IntroQuest.ShopOpen, Is.False);

            Expose("chaetodon-auriga");
            _progress.Bag.TakeAll();
            IntroQuest.MarkShopOpen();
            Expect(2, IntroObjective.Goal.Water);
            Bag("chaetodon-auriga");
            Expect(2, IntroObjective.Goal.Shop);
            Assert.That(IntroQuest.ShopOpen, Is.True);
            Assert.That(IntroQuest.RodsOnSale, Is.False);
            IntroQuest.MarkBaitBought();
            Expect(3, IntroObjective.Goal.Curator);
            Assert.That(IntroQuest.NightStep, Is.False);

            IntroQuest.MarkNightFishAsked();
            Expect(4, IntroObjective.Goal.Water);
            Assert.That(IntroQuest.NightStep, Is.True);
            Assert.That(IntroQuest.BiteFactor(Fish(IntroQuest.NightFish), _progress), Is.GreaterThan(1f));
            Bag(IntroQuest.NightFish);
            Expect(5, IntroObjective.Goal.Curator);
            _progress.Bag.TakeAll();
            Expose(IntroQuest.NightFish);
            IntroQuest.MarkGrannyAsked();
            Expect(6, IntroObjective.Goal.Granny);
            Assert.That(IntroQuest.NightStep, Is.False);

            IntroQuest.MarkGrannyVisited();
            Expect(7, IntroObjective.Goal.Water);
            Bag(IntroQuest.GrannyFish);
            Expect(7, IntroObjective.Goal.Curator);   // le premier va à l'aquarium
            Expose(IntroQuest.GrannyFish);
            Expect(7, IntroObjective.Goal.Granny);
            _progress.Bag.TakeAll();
            int places = _progress.Bag.Capacity;
            _progress.ReceiveBag();
            Assert.That(_progress.Bag.Capacity, Is.EqualTo(places + 1));
            IntroQuest.MarkGrannyServed();
            Expect(8, IntroObjective.Goal.Curator);
            Assert.That(IntroQuest.OrdersOpen(IntroQuest.FirstCustomer), Is.False);

            IntroQuest.MarkOrdersExplained();
            Assert.That(IntroQuest.OrdersOpen(IntroQuest.FirstCustomer), Is.True);
            Assert.That(IntroQuest.OrdersOpen("linh"), Is.False);
            Expect(9, IntroObjective.Goal.Customer);
            VillagerRequests.Get(IntroQuest.FirstCustomer).Asked = true;
            Expect(10, IntroObjective.Goal.Water);
            IntroQuest.MarkOrderServed();
            Assert.That(IntroQuest.RodsOnSale, Is.True);
            Assert.That(IntroQuest.EverythingOnSale, Is.False);
            Expect(11, IntroObjective.Goal.Water);
            _progress.Wallet.Add(80);
            Expect(11, IntroObjective.Goal.Shop);
            Assert.That(_progress.BuyGearItem(GearCategory.Rod, IntroQuest.LightRod), Is.EqualTo(GearPurchase.Bought));
            Expect(12, IntroObjective.Goal.Water);
            IntroQuest.Caught(Fish("mulloidichthys-flavolineatus"), _progress);
            Expect(12, IntroObjective.Goal.Water);    // calme : ce n'est pas un nerveux
            _progress.Gear.Equip(GearCategory.Rod, IntroQuest.LightRod);
            IntroQuest.Caught(Fish("acanthurus-triostegus"), _progress);
            Expect(13, IntroObjective.Goal.Curator);

            Assert.That(IntroQuest.LighthouseOpen, Is.False);
            IntroQuest.MarkLighthouseAsked();
            Expect(14, IntroObjective.Goal.Lighthouse);
            Assert.That(IntroQuest.NightStep, Is.True);
            IntroQuest.MarkLegendSeen();
            Expect(15, IntroObjective.Goal.Curator);
            Assert.That(IntroQuest.LabOpen, Is.False);
            IntroQuest.MarkLegendTold();
            Expect(15, IntroObjective.Goal.Lab);
            Assert.That(IntroQuest.NightStep, Is.False);
            IntroQuest.MarkDone();
            Expect(16, IntroObjective.Goal.Curator);
            Assert.That(IntroQuest.HouseLocked, Is.True);
            IntroQuest.MarkHouseKeyGiven();
            Expect(17, IntroObjective.Goal.House);
            Assert.That(IntroQuest.HouseLocked, Is.False);
            Assert.That(IntroQuest.NightStep, Is.True, "le soir tombe : au lit");
            Assert.That(IslandVisit.Due, Is.False, "la vendeuse attend le lendemain");
            IntroQuest.MarkSlept();
            Expect(18, IntroObjective.Goal.Curator);
            Assert.That(IntroQuest.NightStep, Is.False);
            Assert.That(IntroQuest.IslandOpen || IslandVisit.Due, Is.False);
            IntroQuest.MarkAquariumGiven();
            Assert.That(IntroQuest.IslandOpen && IslandVisit.Due, Is.True);
        }

        /// <summary>Avant, la clé et l'aquarium venaient ensemble : ces parties ne reviennent pas en arrière.</summary>
        [Test]
        public void SaveWithTheOldKey_HasNothingLeftToDo()
        {
            VillagerMemory.MarkMet("conservateur");
            VillagerMemory.MarkMet("quete-introduction:cle");
            Assert.That(IntroQuest.HouseKeyGiven && IntroQuest.Slept && IntroQuest.AquariumGiven, Is.True);
            Assert.That(IntroObjective.Current(_progress), Is.Null);
        }

        [Test]
        public void SaveAlreadyAtTheLighthouse_SkipsTheNewSteps()
        {
            VillagerMemory.MarkMet("conservateur");
            Expose("abudefduf-vaigiensis", "acanthurus-triostegus", "chaetodon-auriga", IntroQuest.NightFish);
            IntroQuest.MarkBaitBought();
            IntroQuest.MarkNightFishAsked();
            IntroQuest.MarkGrannyAsked();
            IntroQuest.MarkGrannyVisited();
            IntroQuest.MarkGrannyServed();
            IntroQuest.MarkOrdersExplained();
            IntroQuest.MarkLighthouseAsked();
            _progress.Gear.Own(GearCategory.Rod, IntroQuest.LightRod);
            Expect(14, IntroObjective.Goal.Lighthouse);
        }

        [Test]
        public void Hours_StopAtTheEnd_AndFitTheirHalfOfTheDay()
        {
            Assert.That(IntroHours.Hold(16f, 16.2f, IntroHours.DayTo), Is.EqualTo(16.2f).Within(0.001f));
            Assert.That(IntroHours.Hold(16.3f, 16.6f, IntroHours.DayTo), Is.EqualTo(IntroHours.DayTo));
            Assert.That(IntroHours.Hold(IntroHours.DayTo, 16.6f, IntroHours.DayTo), Is.EqualTo(IntroHours.DayTo));
            Assert.That(IntroHours.Hold(23.9f, 0.1f, IntroHours.NightTo), Is.EqualTo(0.1f));
            Assert.That(IntroHours.Hold(4.3f, 4.5f, IntroHours.NightTo), Is.EqualTo(IntroHours.NightTo));
            foreach (float hour in new[] { 8f, IntroHours.DayFrom, IntroHours.DayTo }) Assert.That(IntroHours.Fits(hour, false), Is.True);
            foreach (float hour in new[] { IntroHours.NightFrom, 0f, IntroHours.NightTo }) Assert.That(IntroHours.Fits(hour, true), Is.True);
            Assert.That(IntroHours.Fits(12f, true), Is.False);
            Assert.That(IntroHours.Fits(22f, false), Is.False);
        }

        [Test]
        public void StoryFish_BiteAtTheirHour()
        {
            foreach (float hour in new[] { IntroHours.NightFrom, 1f, IntroHours.NightTo })
                Assert.That(World.DayCycleMath.IsActive(Fish(IntroQuest.NightFish).ActiveTime, hour), Is.True);
            foreach (string id in new[] { IntroQuest.GrannyFish, IntroQuest.FirstOrderFish })
            foreach (float hour in new[] { IntroHours.DayFrom, IntroHours.DayTo })
                Assert.That(World.DayCycleMath.IsActive(Fish(id).ActiveTime, hour), Is.True, id);
        }
    }
}
