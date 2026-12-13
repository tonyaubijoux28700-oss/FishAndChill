using FishAndChill.Collection;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class CritterStudyTests
    {
        private static CaughtFish Critter(string id, Rarity rarity = Rarity.Common)
        {
            FishSpecies species = TestFish.Species(id, 10);
            JsonUtility.FromJsonOverwrite($"{{\"_method\":{(int)CatchMethod.Net},\"_rarity\":{(int)rarity}}}", species);
            return new CaughtFish(species, 5f);
        }

        [Test]
        public void Deliver_TakesOnlyCritters_AndPaysNewOnesMore()
        {
            var bag = new Inventory(5);
            var wallet = new Wallet();
            var study = new CritterStudy();
            bag.TryAdd(Critter("crabe", Rarity.Rare));
            bag.TryAdd(TestFish.Fish(TestFish.Species("perche", 10)));
            bag.TryAdd(Critter("crabe", Rarity.Rare));
            bag.TryAdd(CaughtFish.Egg("IleMahana"));

            CritterStudy.Delivery delivery = study.Deliver(bag, wallet);

            Assert.That(delivery.New.Count, Is.EqualTo(1));
            Assert.That(delivery.Known.Count, Is.EqualTo(1), "le deuxième crabe, elle le connaît déjà");
            Assert.That(wallet.Coins, Is.EqualTo(80), "un doublon ne rapporte pas de pièces");
            Assert.That(study.Jar, Is.EqualTo(4));
            Assert.That(delivery.Baits, Is.EqualTo(0));
            Assert.That(bag.Count, Is.EqualTo(2), "le poisson et l'oeuf restent dans le sac");
            Assert.That(study.IsStudied("crabe"), Is.True);
            Assert.That(CritterStudy.HasAny(bag), Is.False);
        }

        [Test]
        public void FullJar_GivesBaits_AndKeepsTheRest()
        {
            var bag = new Inventory(4);
            var study = new CritterStudy();
            study.Restore(new[] { "nautile", "crabe" }, null, 7);
            bag.TryAdd(Critter("crabe", Rarity.Uncommon));
            Assert.That(study.Deliver(bag, new Wallet()).Baits, Is.EqualTo(0));
            Assert.That(study.Jar, Is.EqualTo(9));

            bag.TryAdd(Critter("nautile", Rarity.Legendary));
            CritterStudy.Delivery delivery = study.Deliver(bag, new Wallet());
            Assert.That(delivery.Points, Is.EqualTo(16));
            Assert.That(delivery.Baits, Is.EqualTo(2 * CritterStudy.BaitsPerJar), "25 points : deux bocaux");
            Assert.That(study.Jar, Is.EqualTo(5));
        }

        [Test]
        public void ZoneReward_IsPaidOnce_WhenEverySpeciesIsStudied()
        {
            var bag = new Inventory(3);
            var wallet = new Wallet();
            var study = new CritterStudy();
            string[] zone = { "crabe", "oursin" };
            bag.TryAdd(Critter("crabe"));
            study.Deliver(bag, wallet);
            Assert.That(study.ClaimZone("IleMahana", zone, wallet), Is.False);

            bag.TryAdd(Critter("oursin"));
            study.Deliver(bag, wallet);
            Assert.That(study.ClaimZone("IleMahana", zone, wallet), Is.True);
            Assert.That(study.ClaimZone("IleMahana", zone, wallet), Is.False);
            Assert.That(wallet.Coins, Is.EqualTo(40 + CritterStudy.ZoneReward));
        }

        [Test]
        public void Critters_NeverGoToTheAquarium_NorToTheMerchant()
        {
            var bag = new Inventory(3);
            var aquarium = new AquariumCollection();
            bag.TryAdd(Critter("crabe"));
            bag.TryAdd(Critter("crabe"));

            DepositResult result = aquarium.Deposit(bag);

            Assert.That(result.IsEmpty, Is.True);
            Assert.That(result.LeftInBag, Is.EqualTo(0), "aucun poisson pour le marchand");
            Assert.That(bag.Count, Is.EqualTo(2));
            Assert.That(FishShop.SellAll(bag, new Wallet(), aquarium), Is.EqualTo(0));
        }

        [Test]
        public void Restore_KeepsStudiedSpeciesAndPaidZones()
        {
            var study = new CritterStudy();
            study.Restore(new[] { "crabe" }, new[] { "IleMahana" });
            Assert.That(study.Count, Is.EqualTo(1));
            Assert.That(study.ClaimZone("IleMahana", new[] { "crabe" }, new Wallet()), Is.False);
            study.Restore(null, null);
            Assert.That(study.Count, Is.EqualTo(0));
        }
    }
}
