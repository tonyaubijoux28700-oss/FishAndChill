using FishAndChill.Collection;
using FishAndChill.Fishing;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class NetRulesTests
    {
        [Test]
        public void EachKind_ReactsInItsOwnWay()
        {
            Assert.That(NetRules.Behaviour(CreatureKind.Crustacean), Is.EqualTo(CritterBehaviour.Hide));
            Assert.That(NetRules.Behaviour(CreatureKind.Cephalopod), Is.EqualTo(CritterBehaviour.Ink));
            Assert.That(NetRules.Behaviour(CreatureKind.Echinoderm), Is.EqualTo(CritterBehaviour.Burrow));
            Assert.That(NetRules.Behaviour(CreatureKind.Fish), Is.EqualTo(CritterBehaviour.Dart), "la lamproie file");
        }

        [Test]
        public void RarerCritters_AreBigger_HoldLonger_AndStruggleHarder()
        {
            Assert.That(NetRules.Scale(Rarity.Legendary), Is.GreaterThan(NetRules.Scale(Rarity.Common)));
            Assert.That(NetRules.HoldSeconds(Rarity.Common, CritterBehaviour.Hide), Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(NetRules.HoldSeconds(Rarity.Legendary, CritterBehaviour.Hide), Is.GreaterThan(2f));
            Assert.That(NetRules.HoldSeconds(Rarity.Common, CritterBehaviour.Burrow), Is.GreaterThan(NetRules.HoldSeconds(Rarity.Common, CritterBehaviour.Hide)));
            Assert.That(NetRules.StruggleSpeed(CritterBehaviour.Hide, Rarity.Epic, 1f), Is.GreaterThan(NetRules.StruggleSpeed(CritterBehaviour.Hide, Rarity.Common, 1f)));
            Assert.That(NetRules.StruggleSpeed(CritterBehaviour.Burrow, Rarity.Common, 1f), Is.LessThan(NetRules.StruggleSpeed(CritterBehaviour.Hide, Rarity.Common, 1f)));
        }

        [Test]
        public void TheSurprise_HoldsHerAMoment()
        {
            Assert.That(NetRules.StruggleSpeed(CritterBehaviour.Hide, Rarity.Common, 0f), Is.EqualTo(0f));
            Assert.That(NetRules.StruggleSpeed(CritterBehaviour.Hide, Rarity.Common, 0.1f), Is.LessThan(NetRules.StruggleSpeed(CritterBehaviour.Hide, Rarity.Common, 0.5f)));
        }

        [Test]
        public void TheCircle_Fills_WhileSheIsUnder_AndDrainsOtherwise()
        {
            float p = 0f;
            for (int i = 0; i < 30; i++) p = NetRules.Progress(p, true, 1f, 1f / 60f);
            Assert.That(p, Is.EqualTo(0.5f).Within(1e-3f));
            p = NetRules.Progress(p, false, 1f, 0.1f);
            Assert.That(p, Is.EqualTo(0.35f).Within(1e-3f));
            Assert.That(NetRules.Progress(0.99f, true, 1f, 0.1f), Is.EqualTo(1f), "plein : elle est prise");
            Assert.That(NetRules.Under(5f, 1f), Is.True);
            Assert.That(NetRules.Under(40f, 1f), Is.False);
        }

        [Test]
        public void TheNet_IsQuickInTheAir_AndSlowUnderWater()
        {
            Vector2 air = NetRules.FollowPointer(Vector2.zero, new Vector2(100f, 0f), false, 1f / 60f);
            Vector2 water = NetRules.FollowPointer(Vector2.zero, new Vector2(100f, 0f), true, 1f / 60f);
            Assert.That(air.x, Is.GreaterThan(25f));
            Assert.That(water.x, Is.EqualTo(NetRules.DiveSpeed / 60f).Within(1e-3f));
        }
    }
}
