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
            Assert.IsTrue(hunt.StormDue(3, FossilHunt.FirstZone));
            hunt.UncoverRock(3);
            Assert.IsFalse(hunt.StormDue(4, FossilHunt.FirstZone));
        }

        [Test]
        public void Rock_IsBuriedTheNextDay_AndAnotherStormComes()
        {
            var hunt = new FossilHunt();
            hunt.FindHammer(2);
            hunt.UncoverRock(3);
            Assert.IsTrue(hunt.RockVisible(3));
            Assert.IsFalse(hunt.BuryRock(3));
            Assert.IsFalse(hunt.RockVisible(4));
            Assert.IsTrue(hunt.BuryRock(4));
            Assert.IsFalse(hunt.StormDue(4, FossilHunt.FirstZone));
            Assert.IsTrue(hunt.StormDue(5, FossilHunt.FirstZone));
            hunt.UncoverRock(5);
            hunt.TakeStone();
            Assert.IsTrue(hunt.RockVisible(5));
            Assert.IsFalse(hunt.RockVisible(6));
            Assert.IsFalse(hunt.BuryRock(6));
            Assert.AreEqual(FossilStep.Stone, hunt.Step);
        }

        [Test]
        public void Restore_KeepsStepAndCracks()
        {
            var hunt = new FossilHunt();
            hunt.Restore((int)FossilStep.Cleaned, 4, 5, new List<string> { FossilHunt.FirstFossil }, new List<int> { 2 });
            Assert.AreEqual(FossilStep.Cleaned, hunt.Step);
            Assert.AreEqual(2, hunt.Cleaned[FossilHunt.FirstFossil]);
            hunt.Restore(99, -1, -1, null, null);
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
