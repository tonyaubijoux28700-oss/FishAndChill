using FishAndChill.Collection;
using FishAndChill.Gear;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class LureRulesTests
    {
        private static readonly LureType[] Lures = { LureType.Minnow, LureType.Spinner };
        private static readonly HookType[] Hooks = { HookType.Treble };

        [Test]
        public void CommonsBiteOnAnything()
        {
            Assert.IsTrue(LureRules.Allows(Rarity.Common, LureType.Fly, HookType.Big, Lures, Hooks));
        }

        [Test]
        public void RaresNeedTheirLureButNotTheHook()
        {
            Assert.IsFalse(LureRules.Allows(Rarity.Rare, LureType.Natural, HookType.Treble, Lures, Hooks));
            Assert.IsTrue(LureRules.Allows(Rarity.Uncommon, LureType.Spinner, HookType.Small, Lures, Hooks));
        }

        [Test]
        public void EpicsNeedLureAndHook()
        {
            Assert.IsFalse(LureRules.Allows(Rarity.Epic, LureType.Minnow, HookType.Small, Lures, Hooks));
            Assert.IsFalse(LureRules.Allows(Rarity.Legendary, LureType.Jig, HookType.Treble, Lures, Hooks));
            Assert.IsTrue(LureRules.Allows(Rarity.Legendary, LureType.Minnow, HookType.Treble, Lures, Hooks));
        }

        [Test]
        public void StarterBaitStopsAtRares()
        {
            var natural = new[] { LureType.Natural };
            Assert.IsTrue(LureRules.Allows(Rarity.Uncommon, LureType.Natural, HookType.Small, natural, Hooks, starterBait: true));
            Assert.IsFalse(LureRules.Allows(Rarity.Rare, LureType.Natural, HookType.Small, natural, Hooks, starterBait: true));
            Assert.IsFalse(LureRules.Allows(Rarity.Epic, LureType.Natural, HookType.Treble, natural, new[] { HookType.Treble }, starterBait: true));
            Assert.IsTrue(LureRules.Allows(Rarity.Epic, LureType.Natural, HookType.Treble, natural, new[] { HookType.Treble }));
        }

        [Test]
        public void EmptyListsAllowEverything()
        {
            Assert.IsTrue(LureRules.Allows(Rarity.Epic, LureType.Fly, HookType.Small, new LureType[0], new HookType[0]));
        }

        [Test]
        public void ParsesTableWords()
        {
            Assert.AreEqual(LureType.Spinner, LureRules.ParseLure("Ondulante"));
            Assert.AreEqual(LureType.Minnow, LureRules.ParseLure("souple"));
            Assert.AreEqual(LureType.Jig, LureRules.ParseLure("turlutte"));
            Assert.AreEqual(LureType.Troll, LureRules.ParseLure("traîne"));
            Assert.AreEqual(LureType.Natural, LureRules.ParseLure("crevette"));
            Assert.IsNull(LureRules.ParseLure("banane"));
            Assert.AreEqual(HookType.Big, LureRules.ParseHook("forgé"));
            Assert.AreEqual(HookType.Small, LureRules.ParseHook("petit"));
        }

        [Test]
        public void ConvertsOldBaits()
        {
            Assert.AreEqual("VerDeTerreau", LureRules.ConvertOldBait("MieDePain"));
            Assert.AreEqual("PaletteColorado", LureRules.ConvertOldBait("LeurreBrillant"));
            Assert.AreEqual("Crankbait", LureRules.ConvertOldBait("Popper"));
            Assert.AreEqual("PaletteColorado", LureRules.ConvertOldBait("OndulanteCrocodile"));
            Assert.AreEqual("Crankbait", LureRules.ConvertOldBait("Grub"));
            Assert.AreEqual("SlowJig", LureRules.ConvertOldBait("TurluttePhospho"));
        }

        [Test]
        public void EveryOldLure_BecomesOneOfTheSeven()
        {
            Assert.AreEqual("JupeOctopus", LureRules.ConvertOldBait("PlumeTraine"));
            Assert.AreEqual("CrevetteGrise", LureRules.ConvertOldBait("LaniereCalmar"));
            Assert.AreEqual("StreamerClouser", LureRules.ConvertOldBait("MoucheAdams"));
            Assert.AreEqual("LeurreDeLegende", LureRules.ConvertOldBait("LeurreDeLegende"));
        }

        [Test]
        public void LureNames_TakeTheirArticle()
        {
            Assert.AreEqual("au poisson nageur", LureRules.To("Poisson nageur"));
            Assert.AreEqual("à l'appât frais", LureRules.To("Appât frais"));
            Assert.AreEqual("à la cuillère", LureRules.To("Cuillère"));
            Assert.AreEqual("la mouche", LureRules.The("Mouche"));
        }

        [Test]
        public void OldHooks_BecomeOneOfTheThree()
        {
            int[] expected = { 0, 1, 2, 2, 1, 0 };
            for (int i = 0; i < expected.Length; i++) Assert.AreEqual(expected[i], LureRules.ConvertOldHook(i));
        }
    }
}
