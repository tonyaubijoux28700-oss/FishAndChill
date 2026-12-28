using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Gear;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class BaitTests
    {
        [Test]
        public void Bag_ConsumesUses_ThenFallsBackToTheDefault()
        {
            var bag = new BaitBag();
            bag.Add("pain", 0);
            bag.Add("ver", 2);
            Assert.That(bag.Equip("ver"), Is.True);
            Assert.That(bag.ConsumeEquipped("pain"), Is.False);
            Assert.That(bag.Count("ver"), Is.EqualTo(1));
            Assert.That(bag.ConsumeEquipped("pain"), Is.True);
            Assert.That(bag.Owns("ver"), Is.False);
            Assert.That(bag.Equipped, Is.EqualTo("pain"));
        }

        [Test]
        public void Bag_UnlimitedBaitNeverRunsOut_AndPacksAddUp()
        {
            var bag = new BaitBag();
            bag.Add("leurre", 0);
            for (int i = 0; i < 50; i++) bag.ConsumeEquipped("leurre");
            Assert.That(bag.Count("leurre"), Is.EqualTo(BaitBag.Unlimited));

            bag.Add("ver", 15);
            bag.Add("ver", 15);
            Assert.That(bag.Count("ver"), Is.EqualTo(30));
        }

        [Test]
        public void Bag_CyclesThroughOwnedBaits()
        {
            var bag = new BaitBag();
            bag.Add("a", 0);
            bag.Add("b", 3);
            bag.Add("c", 3);
            bag.Cycle(1);
            Assert.That(bag.Equipped, Is.EqualTo("b"));
            bag.Cycle(-1);
            bag.Cycle(-1);
            Assert.That(bag.Equipped, Is.EqualTo("c"));
        }

        [Test]
        public void Bag_RestoresASavedState()
        {
            var bag = new BaitBag();
            bag.Restore(new[] { new KeyValuePair<string, int>("pain", -1), new KeyValuePair<string, int>("ver", 4) }, "ver");
            Assert.That(bag.Equipped, Is.EqualTo("ver"));
            Assert.That(bag.Count("ver"), Is.EqualTo(4));
        }

        [Test]
        public void Bag_MergesOldModelsThatBecameTheSameLure()
        {
            var bag = new BaitBag();
            bag.Restore(new[] { new KeyValuePair<string, int>("frais", 12), new KeyValuePair<string, int>("frais", 8), new KeyValuePair<string, int>("nageur", -1), new KeyValuePair<string, int>("nageur", -1) }, "nageur");
            Assert.That(bag.Count("frais"), Is.EqualTo(20));
            Assert.That(bag.Count("nageur"), Is.EqualTo(BaitBag.Unlimited));
            Assert.That(bag.Owned.Count, Is.EqualTo(2));
        }

        [Test]
        public void Catalog_AdvisesTheRightLure_AndTheGuideCounts()
        {
            Bait Lure(string id, LureType type)
            {
                var b = ScriptableObject.CreateInstance<Bait>();
                b.hideFlags = HideFlags.HideAndDontSave;
                b.name = id;
                b.Configure(id, string.Empty, 10, 0, new FishSpecies[0]);
                b.ConfigureType(type, string.Empty);
                return b;
            }

            Bait worm = Lure("ver", LureType.Natural), fresh = Lure("frais", LureType.Natural), minnow = Lure("nageur", LureType.Minnow);
            var catalog = ScriptableObject.CreateInstance<BaitCatalog>();
            catalog.hideFlags = HideFlags.HideAndDontSave;
            catalog.Configure(new[] { worm, fresh, minnow });
            FishSpecies common = TestFish.Species("guide-commune", 5), uncommon = TestFish.Species("guide-peu", 10), rare = TestFish.Species("guide-rare", 30);
            JsonUtility.FromJsonOverwrite("{\"_rarity\":0,\"_lures\":[3]}", common);
            JsonUtility.FromJsonOverwrite("{\"_rarity\":1,\"_lures\":[0]}", uncommon);
            JsonUtility.FromJsonOverwrite("{\"_rarity\":2,\"_lures\":[0,3]}", rare);
            Assert.That(catalog.For(common), Is.EqualTo(new[] { worm }));
            Assert.That(catalog.For(uncommon), Is.EqualTo(new[] { worm }));
            Assert.That(catalog.For(rare), Is.EqualTo(new[] { fresh, minnow }));

            var zones = new[] { new KeyValuePair<string, IEnumerable<FishSpecies>>("Lac", new[] { common, uncommon }), new KeyValuePair<string, IEnumerable<FishSpecies>>("Mer", new[] { uncommon, rare }) };
            LureGuide guide = LureGuide.For(s => catalog.For(s).Contains(worm), zones, null);
            Assert.That(guide.Total, Is.EqualTo(2));
            Assert.That(guide.Missing, Is.EqualTo(2));
            Assert.That(guide.BestZones[0], Is.EqualTo("Lac"));
            Assert.That(LureGuide.For(s => catalog.For(s).Contains(minnow), zones, null).BestZones, Is.EqualTo(new[] { "Mer" }));
        }

        [Test]
        public void LabBait_SuitsEverySpecies_ButRaresMost()
        {
            FishSpecies rare = TestFish.Species("lab-rare", 10);
            JsonUtility.FromJsonOverwrite("{\"_rarity\":2}", rare);
            var bait = ScriptableObject.CreateInstance<Bait>();
            bait.hideFlags = HideFlags.HideAndDontSave;
            bait.Configure("Appât du labo", string.Empty, 0, 5, new FishSpecies[0], rareBonus: 2.5f);
            bait.SetLabBait(true);
            Assert.That(bait.ForSale, Is.False);
            Assert.That(bait.Multiplier(TestFish.Species("lab-common", 5), false), Is.EqualTo(1f));
            Assert.That(bait.Multiplier(rare, false), Is.EqualTo(2.5f));
        }

        [Test]
        public void Bait_FavoursItsSpecies_AndNightOrRareBonuses()
        {
            FishSpecies pike = TestFish.Species("bait-pike", 10);
            JsonUtility.FromJsonOverwrite("{\"_rarity\":2}", pike);
            FishSpecies roach = TestFish.Species("bait-roach", 5);
            FishSpecies burbot = TestFish.Species("bait-burbot", 30);
            JsonUtility.FromJsonOverwrite("{\"_activeTime\":2}", burbot);

            var lure = ScriptableObject.CreateInstance<Bait>();
            lure.hideFlags = HideFlags.HideAndDontSave;
            lure.Configure("Leurre", string.Empty, 100, 0, new[] { pike }, favoritesOnly: true);
            Assert.That(lure.Multiplier(pike, false), Is.EqualTo(3f));
            Assert.That(lure.Multiplier(roach, false), Is.EqualTo(0.5f));

            var glow = ScriptableObject.CreateInstance<Bait>();
            glow.hideFlags = HideFlags.HideAndDontSave;
            glow.Configure("Lumineux", string.Empty, 40, 10, new FishSpecies[0], rareBonus: 2f, nightBonus: 3f);
            Assert.That(glow.Multiplier(burbot, true), Is.EqualTo(3f));
            Assert.That(glow.Multiplier(burbot, false), Is.EqualTo(1f));
            Assert.That(glow.Multiplier(pike, false), Is.EqualTo(2f));
        }
    }
}
