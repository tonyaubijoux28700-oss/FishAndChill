using System.Collections.Generic;
using FishAndChill.Collection;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class FossilTests
    {
        [Test]
        public void Steps_OnlyInOrder()
        {
            var hunt = new FossilHunt();
            Assert.IsFalse(hunt.UncoverRock(1));
            Assert.IsFalse(hunt.TakeStone());
            Assert.IsFalse(hunt.ReceiveBrush());
            Assert.IsTrue(hunt.FindHammer(2));
            Assert.IsFalse(hunt.FindHammer(5));
            Assert.IsTrue(hunt.HasHammer);
            Assert.IsFalse(hunt.HasBrush);
            Assert.IsTrue(hunt.UncoverRock(3));
            Assert.IsTrue(hunt.TakeStone());
            Assert.IsTrue(hunt.ReceiveBrush());
            Assert.IsTrue(hunt.HasBrush);
            Assert.IsTrue(hunt.CleanFirst(1));
            Assert.IsFalse(hunt.CleanFirst(0));
            Assert.AreEqual(1, hunt.Cleaned[FossilHunt.FirstFossil]);
        }

        [Test]
        public void Storm_TheNextDay_OnMahanaOnly()
        {
            var hunt = new FossilHunt();
            Assert.IsFalse(hunt.StormDue(9, FossilHunt.FirstZone));
            hunt.FindHammer(2);
            Assert.IsFalse(hunt.StormDue(2, FossilHunt.FirstZone));
            Assert.IsFalse(hunt.StormDue(3, "LacAnnecy"));
            Assert.IsTrue(hunt.StormDue(2, FossilHunt.FirstZone, true), "dormi après la visite");
            Assert.IsTrue(hunt.StormDue(3, FossilHunt.FirstZone));
            hunt.UncoverRock(3);
            Assert.IsFalse(hunt.StormDue(4, FossilHunt.FirstZone));
        }

        [Test]
        public void EachStorm_RevealsADeposit_ThatStaysUntilOpened()
        {
            PrehistoricSpecies[] all = { Species("a", "Lac", 1), Species("b", "Lac", 3), Species("c", "Ile", 1) };
            var hunt = new FossilHunt();
            Assert.IsFalse(hunt.RevealDeposit("Lac", all), "pas avant la fin de la quête");
            hunt.Restore((int)FossilStep.Cleaned, 1, 2, new List<string> { "b#1" }, new List<int> { 0 });
            Assert.IsTrue(hunt.RevealDeposit("Lac", all));
            Assert.IsTrue(hunt.RevealDeposit("Ile", all));
            Assert.IsTrue(hunt.RevealDeposit("Lac", all), "un deuxième orage, un deuxième gisement");
            CollectionAssert.AreEqual(new[] { "b#2", "c", "b#3" }, hunt.Deposits, "le fossile commencé d'abord");

            Assert.IsTrue(hunt.OpenDeposit("b#2"));
            Assert.IsFalse(hunt.OpenDeposit("b#2"));
            CollectionAssert.AreEqual(new[] { "b#2" }, hunt.Stones);
            CollectionAssert.AreEqual(new[] { "c", "b#3" }, hunt.Deposits);
            Assert.IsTrue(hunt.RevealDeposit("Lac", all));
            Assert.IsFalse(hunt.RevealDeposit("Lac", all), "plus rien à trouver ici");

            Assert.AreEqual(1, hunt.FoundPieces("b", 3), "un bloc fermé ne compte pas");
            Assert.IsTrue(hunt.CleanStone("b#2", 1));
            Assert.IsFalse(hunt.CleanStone("b#2", 1));
            Assert.AreEqual(2, hunt.FoundPieces("b", 3));
            Assert.AreEqual("b", FossilHunt.SpeciesOf("b#2", out int number));
            Assert.AreEqual(2, number);
        }

        private static PrehistoricSpecies Species(string id, string zone, int pieces)
        {
            var species = ScriptableObject.CreateInstance<PrehistoricSpecies>();
            species.Configure(new PrehistoricRow { Id = id, Zone = zone }, null, null, new Sprite[pieces]);
            return species;
        }

        [Test]
        public void Restore_KeepsStepAndCracks()
        {
            var hunt = new FossilHunt();
            hunt.Restore((int)FossilStep.Cleaned, 4, 5, new List<string> { FossilHunt.FirstFossil }, new List<int> { 2 });
            Assert.AreEqual(FossilStep.Cleaned, hunt.Step);
            Assert.AreEqual(2, hunt.Cleaned[FossilHunt.FirstFossil]);
            hunt.Restore((int)FossilStep.Cleaned, 4, 5, null, null, null, new[] { "a" }, new[] { "b#2" });
            CollectionAssert.AreEqual(new[] { "a" }, hunt.Deposits);
            CollectionAssert.AreEqual(new[] { "b#2" }, hunt.Stones);
            hunt.Restore(99, -1, -1, null, null);
            Assert.AreEqual(0, hunt.Deposits.Count + hunt.Stones.Count);
            Assert.AreEqual(FossilStep.Start, hunt.Step);
            Assert.AreEqual(0, hunt.Cleaned.Count);
        }

        private static FossilBlock Block() => new FossilBlock(60, 60, (x, y) => x > 10 && x < 50 && y > 10 && y < 50, 7);

        private static readonly Vector2 Middle = new Vector2(30f, 30f);

        [Test]
        public void Brush_UselessOnHardRock()
        {
            FossilBlock block = Block();
            Assert.IsFalse(block.Brush(Middle));
            Assert.IsTrue(block.NeedsHammer);
            Assert.AreEqual(0f, block.Progress);
        }

        [Test]
        public void Hammer_ChipsThenCracksTheBareFossil()
        {
            FossilBlock block = Block();
            Assert.AreEqual(HammerHit.Chipped, block.Hammer(Middle));
            Assert.AreEqual(0, block.Cracks);
            HammerHit last = HammerHit.Nothing;
            for (int i = 0; i < 5 && last != HammerHit.Cracked; i++) last = block.Hammer(Middle);
            Assert.AreEqual(HammerHit.Cracked, last);
            Assert.AreEqual(1, block.Cracks);
        }

        [Test]
        public void ThreeCracks_PutTheHammerAway_AndTheBrushIsEnough()
        {
            FossilBlock block = Block();
            for (int i = 0; i < 20; i++) block.Hammer(Middle);
            Assert.AreEqual(FossilBlock.MaxCracks, block.Cracks);
            Assert.IsFalse(block.HammerAllowed);
            Assert.AreEqual(HammerHit.Nothing, block.Hammer(new Vector2(12f, 12f)));
            Assert.IsFalse(block.NeedsHammer);
            SweepAll(block);
            Assert.IsTrue(block.Done);
        }

        [Test]
        public void CarefulDig_LeavesItIntact()
        {
            FossilBlock block = Block();
            // Deux passages de marteau espacés, puis le pinceau partout : la roche dure est partie sans toucher le fossile.
            for (int x = 5; x <= 55; x += 10)
                for (int y = 5; y <= 55; y += 10)
                    for (int hit = 0; hit < 4; hit++)
                        if (block.Depth(x, y) > FossilBlock.Crumbly) block.Hammer(new Vector2(x, y));
            SweepAll(block);
            Assert.AreEqual(0, block.Cracks);
            Assert.Greater(block.Progress, 0.8f);
            block.Finish();
            Assert.AreEqual(1f, block.Progress);
        }

        [Test]
        public void LastBitOfRock_InTheMiddleOfTheBareFossil_ComesOffWithoutACrack()
        {
            FossilBlock block = Block();
            for (int hit = 0; hit < 2; hit++)
                for (int x = 5; x <= 55; x += 5)
                    for (int y = 5; y <= 55; y += 5)
                        if (block.Depth(x, y) > FossilBlock.Crumbly && Vector2.Distance(new Vector2(x, y), Middle) > 14f) block.Hammer(new Vector2(x, y));
            SweepAll(block);
            Assert.Greater(block.Depth(30, 30), FossilBlock.Crumbly);
            for (int hit = 0; hit < 2 && block.Depth(30, 30) > FossilBlock.Crumbly; hit++) Assert.AreEqual(HammerHit.Chipped, block.Hammer(Middle));
            Assert.AreEqual(0, block.Cracks);
        }

        private static void SweepAll(FossilBlock block)
        {
            for (int pass = 0; pass < 30; pass++)
                for (int x = 0; x < block.Width; x += 5)
                    for (int y = 0; y < block.Height; y += 5)
                        block.Brush(new Vector2(x, y));
        }
    }
}
