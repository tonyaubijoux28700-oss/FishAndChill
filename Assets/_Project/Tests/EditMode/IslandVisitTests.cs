using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Pets;
using FishAndChill.Story;
using FishAndChill.UI;
using FishAndChill.Villagers;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class IslandVisitTests
    {
        [SetUp]
        public void Clean() => VillagerMemory.Load(null);

        [TearDown]
        public void Leave()
        {
            VillagerMemory.Load(null);
            QuestTracker.Load(null);
        }

        [Test]
        public void Visit_ComesAfterTheKey_ThenTheHunt_ThenTheShopOpens()
        {
            Assert.That(IslandVisit.Due, Is.False);
            IntroQuest.MarkAquariumGiven();
            Assert.That(IslandVisit.Due && !IslandVisit.Hunting, Is.True);
            IslandVisit.MarkStarted();
            Assert.That(!IslandVisit.Due && IslandVisit.Hunting, Is.True);
            foreach (string pet in IslandVisit.Fugitives) IslandVisit.MarkFound(pet);
            Assert.That(IslandVisit.AllFound && IslandVisit.Hunting, Is.True);
            IslandVisit.MarkPetShopOpen();
            Assert.That(IslandVisit.Hunting || IslandVisit.Due, Is.False);
        }

        [Test]
        public void Found_SurvivesTheSave_AndHintsShrink()
        {
            IslandVisit.MarkFound("poule");
            VillagerMemory.Load(VillagerMemory.Capture());
            Assert.That(IslandVisit.FoundCount, Is.EqualTo(1));
            Assert.That(IslandVisit.HintsLeft(), Does.Not.Contain("Mamie Rose").And.Contain("tonneau").And.Contain("rocher"));
            IslandVisit.MarkFound("chat");
            Assert.That(IslandVisit.FirstHint(), Does.Contain("rocher"));
        }

        [Test]
        public void Tracker_ProposesTheVisitFirst_ThenLeavesTheChoice()
        {
            var visit = new QuestEntry { Title = IslandVisit.Title };
            var main = new List<QuestEntry> { new QuestEntry { Title = LegendQuest.Title }, visit };
            Assert.That(QuestTracker.Title(main), Is.EqualTo(IslandVisit.Title));
            visit.Done = true;
            Assert.That(QuestTracker.Title(main), Is.Null);
        }

        [Test]
        public void Visit_EndsWithANight_ThenTheStormMayCome()
        {
            IntroQuest.MarkAquariumGiven();
            IslandVisit.MarkStarted();
            IslandVisit.MarkPetShopOpen();
            IslandVisit.MarkCardShopOpen();
            Assert.That(IslandVisit.SleepDue || IslandVisit.Over, Is.False);
            IslandVisit.MarkClothesShopOpen();
            Assert.That(IslandVisit.SleepDue && !IslandVisit.Over, Is.True);
            IslandVisit.MarkRested();
            Assert.That(!IslandVisit.SleepDue && IslandVisit.Over, Is.True);
        }

        /// <summary>Une partie qui avait déjà les trois boutiques n'a pas de visite à finir.</summary>
        [Test]
        public void OldSave_WithTheThreeShops_HasNothingLeft()
        {
            IslandVisit.MarkPetShopOpen();
            IslandVisit.MarkCardShopOpen();
            IslandVisit.MarkClothesShopOpen();
            Assert.That(!IslandVisit.SleepDue && IslandVisit.Over, Is.True);
        }

        [Test]
        public void Adopt_IsFree_AndFollowsAtOnce()
        {
            var pets = new PetCollection();
            int changes = 0;
            pets.Changed += () => changes++;
            pets.Adopt("tortue");
            pets.Adopt("tortue");
            Assert.That((pets.Owned.Count, pets.Equipped), Is.EqualTo((1, "tortue")));
            Assert.That(changes, Is.GreaterThan(0));
        }

        [Test]
        public void Rock_CreepsBehindYourBack_WithoutTouchingYouNorLeavingTheBeach()
        {
            Assert.That(HideRules.Watching(Vector2.zero, Vector2.right, new Vector2(3f, 1f)), Is.True);
            Assert.That(HideRules.Watching(Vector2.zero, Vector2.left, new Vector2(3f, 1f)), Is.False);
            float x = 0f;
            for (int i = 0; i < 400; i++) x = HideRules.Creep(x, 5f, 0f, 10f, 1.6f, 0.05f);
            Assert.That(x, Is.EqualTo(3.4f).Within(0.001f));
            for (int i = 0; i < 400; i++) x = HideRules.Creep(x, 30f, 0f, 10f, 1.6f, 0.05f);
            Assert.That(x, Is.EqualTo(10f).Within(0.001f));
        }

        [Test]
        public void Barrel_GoesAndComesBack()
        {
            Assert.That(HideRules.Patrol(0f, 7f, 1.5f), Is.EqualTo(0f));
            Assert.That(HideRules.Patrol(8f, 7f, 1.5f), Is.EqualTo(1f));
            Assert.That(HideRules.Patrol(12f, 7f, 1.5f), Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(HideRules.Patrol(16.5f, 7f, 1.5f), Is.EqualTo(0f).Within(0.001f));
        }
    }
}
