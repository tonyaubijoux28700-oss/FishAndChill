using FishAndChill.Collection;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class TreasureTests
    {
        [Test]
        public void Lore_HasTenDistinctZones()
        {
            Assert.AreEqual(10, TreasureLore.Count);
            var seen = new System.Collections.Generic.HashSet<string>();
            foreach (string zone in TreasureLore.ZoneIds) Assert.IsTrue(seen.Add(zone), zone);
            Assert.IsFalse(TreasureLore.Has("GrotteHaLong"));
        }

        [Test]
        public void NoMap_WithoutShovel()
        {
            var hunt = new TreasureHunt();
            Assert.IsFalse(hunt.CanFindMap("LacAnnecy"));
            Assert.IsFalse(hunt.FindMap("LacAnnecy"));
            Assert.IsTrue(hunt.ReceiveShovel());
            Assert.IsFalse(hunt.ReceiveShovel());
            Assert.IsTrue(hunt.FindMap("LacAnnecy"));
            Assert.IsFalse(hunt.FindMap("LacAnnecy"));
            Assert.IsFalse(hunt.FindMap("ZoneInconnue"));
        }

        [Test]
        public void DigUp_NeedsTheMap_AndUsesIt()
        {
            var hunt = new TreasureHunt();
            hunt.ReceiveShovel();
            Assert.IsFalse(hunt.DigUp("Banquise"));
            hunt.FindMap("Banquise");
            Assert.AreEqual(TreasureState.Mapped, hunt.StateOf("Banquise"));
            Assert.IsTrue(hunt.DigUp("Banquise"));
            Assert.AreEqual(TreasureState.Dug, hunt.StateOf("Banquise"));
            Assert.IsFalse(hunt.CanFindMap("Banquise"));
            Assert.AreEqual(1, hunt.DugCount);
        }

        [Test]
        public void Reward_OnlyOnce_AfterTen()
        {
            var hunt = new TreasureHunt();
            hunt.ReceiveShovel();
            Assert.IsFalse(hunt.ClaimReward());
            foreach (string zone in TreasureLore.ZoneIds)
            {
                hunt.FindMap(zone);
                hunt.DigUp(zone);
            }

            Assert.IsTrue(hunt.Complete);
            Assert.IsTrue(hunt.ClaimReward());
            Assert.IsFalse(hunt.ClaimReward());
        }

        [Test]
        public void Restore_DropsMapsAlreadyDug()
        {
            var hunt = new TreasureHunt();
            hunt.Restore(true, new[] { "Maldives", "LacAnnecy" }, new[] { "LacAnnecy" }, false);
            Assert.AreEqual(TreasureState.Mapped, hunt.StateOf("Maldives"));
            Assert.AreEqual(TreasureState.Dug, hunt.StateOf("LacAnnecy"));
            Assert.IsTrue(hunt.HasShovel);
        }

        [Test]
        public void CanDig_OnlyOnTheCross()
        {
            Vector2 spot = new Vector2(10f, 10f);
            Assert.IsTrue(TreasureRules.CanDig(new Vector2(10.5f, 10.5f), spot));
            Assert.IsTrue(TreasureRules.CanDig(new Vector2(11.2f, 10f), spot));
            Assert.IsFalse(TreasureRules.CanDig(new Vector2(12f, 10f), spot));
            Assert.IsFalse(TreasureRules.CanDig(new Vector2(30f, 10f), spot));
        }

        [Test]
        public void Shovel_PushesThenLifts_EachStroke()
        {
            Assert.IsFalse(TreasureRules.ShovelLifted(0f));
            Assert.IsTrue(TreasureRules.ShovelLifted(TreasureRules.StrokeSeconds * 0.6f));
            Assert.IsFalse(TreasureRules.ShovelLifted(TreasureRules.StrokeSeconds * 1.1f));
        }

        [Test]
        public void Hole_DeepensStrokeByStroke_AndIsFullAtTheEnd()
        {
            float first = TreasureRules.HoleDepth(0f);
            Assert.Greater(first, 0f);
            Assert.Less(first, 1f);
            Assert.AreEqual(first, TreasureRules.HoleDepth(TreasureRules.StrokeSeconds * 0.9f));
            Assert.Greater(TreasureRules.HoleDepth(TreasureRules.StrokeSeconds * 1.1f), first);
            Assert.AreEqual(1f, TreasureRules.HoleDepth(TreasureRules.DigSeconds));
        }
    }
}
