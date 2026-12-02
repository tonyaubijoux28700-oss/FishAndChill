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
        public void Dig_FoundWarmOrNothing()
        {
            Vector2 spot = new Vector2(10f, 10f);
            Assert.AreEqual(DigOutcome.Found, TreasureRules.Dig(new Vector2(10.5f, 10.5f), spot));
            Assert.AreEqual(DigOutcome.Warm, TreasureRules.Dig(new Vector2(14f, 10f), spot));
            Assert.AreEqual(DigOutcome.Nothing, TreasureRules.Dig(new Vector2(30f, 10f), spot));
        }

        [Test]
        public void Direction_InWords()
        {
            Assert.AreEqual("au nord", TreasureRules.Direction(Vector2.zero, new Vector2(0f, 5f)));
            Assert.AreEqual("au sud-ouest", TreasureRules.Direction(Vector2.zero, new Vector2(-3f, -3f)));
            Assert.AreEqual("à l'est", TreasureRules.Direction(Vector2.zero, new Vector2(4f, 0.5f)));
        }
    }
}
