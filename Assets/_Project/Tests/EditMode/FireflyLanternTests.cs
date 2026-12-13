using FishAndChill.Collection;
using FishAndChill.World;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class FireflyLanternTests
    {
        [Test]
        public void Lantern_LightsOnlyWithItsFiveFireflies()
        {
            var lantern = new FireflyLantern();
            var wallet = new Wallet();
            Assert.That(lantern.Catch(), Is.False, "pas de lanterne, pas de luciole");
            Assert.That(lantern.Buy(wallet), Is.False, "pas assez de pièces");

            wallet.Add(FireflyLantern.Price * 2);
            Assert.That(lantern.Buy(wallet), Is.True);
            Assert.That(lantern.Buy(wallet), Is.False, "une seule suffit");
            Assert.That(wallet.Coins, Is.EqualTo(FireflyLantern.Price));

            for (int i = 0; i < FireflyLantern.Needed; i++)
            {
                Assert.That(lantern.Lit, Is.False);
                Assert.That(lantern.Catch(), Is.True);
            }

            Assert.That(lantern.Lit, Is.True);
            Assert.That(lantern.Catch(), Is.False);
        }

        [Test]
        public void Restore_KeepsTheLantern_AndBoundsTheCount()
        {
            var lantern = new FireflyLantern();
            lantern.Restore(true, 99);
            Assert.That(lantern.Fireflies, Is.EqualTo(FireflyLantern.Needed));
            Assert.That(lantern.Lit, Is.True);
            lantern.Restore(false, 3);
            Assert.That(lantern.Fireflies, Is.EqualTo(0));
        }

        [Test]
        public void Fireflies_FleeFromARunner_ButNotFromSomeoneStill()
        {
            float alarm = 0f;
            for (int i = 0; i < 30; i++) alarm = FireflyRules.Alarm(alarm, true, 2f, 1f / 60f);
            Assert.That(alarm, Is.GreaterThanOrEqualTo(1f), "une demi-seconde à courir tout près : elle s'envole");

            alarm = 0.8f;
            for (int i = 0; i < 60; i++) alarm = FireflyRules.Alarm(alarm, false, 1f, 1f / 60f);
            Assert.That(alarm, Is.EqualTo(0f), "immobile : elle se calme");
            Assert.That(FireflyRules.Alarm(0f, true, 5f, 1f), Is.EqualTo(0f), "trop loin pour s'inquiéter");
        }

        [Test]
        public void Firefly_IsCaughtOnlyCloseAndShining()
        {
            Assert.That(FireflyRules.CanCatch(1f, 0.8f), Is.True);
            Assert.That(FireflyRules.CanCatch(1f, 0f), Is.False);
            Assert.That(FireflyRules.CanCatch(2.5f, 1f), Is.False);
        }
    }
}
