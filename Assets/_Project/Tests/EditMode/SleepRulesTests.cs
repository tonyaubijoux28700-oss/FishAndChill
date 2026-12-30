using FishAndChill.World;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class SleepRulesTests
    {
        [Test]
        public void Night_FromSixPmToSevenAm()
        {
            Assert.That(SleepRules.IsNight(12f), Is.False, "en plein jour");
            Assert.That(SleepRules.IsNight(18f), Is.True);
            Assert.That(SleepRules.IsNight(23.5f), Is.True);
            Assert.That(SleepRules.IsNight(6.5f), Is.True);
            Assert.That(SleepRules.IsNight(7f), Is.False);
        }

        [Test]
        public void HoursSlept_UntilMorning_OrUntilEveningForANap()
        {
            Assert.That(SleepRules.HoursSlept(22f), Is.EqualTo(9f).Within(0.001f));
            Assert.That(SleepRules.HoursSlept(3f), Is.EqualTo(4f).Within(0.001f));
            Assert.That(SleepRules.HoursSlept(13f), Is.EqualTo(5f).Within(0.001f), "sieste jusqu'à 18 h");
            Assert.That(SleepRules.WakeFor(13f), Is.EqualTo(18f));
            Assert.That(SleepRules.HoursSlept(13f, true), Is.EqualTo(18f).Within(0.001f), "journée finie : jusqu'au matin");
            Assert.That(SleepRules.HourDuring(13f, 1f, true), Is.EqualTo(7f).Within(0.001f));
        }

        [Test]
        public void HourDuring_RunsTheClockAcrossMidnight()
        {
            Assert.That(SleepRules.HourDuring(22f, 0f), Is.EqualTo(22f).Within(0.001f));
            Assert.That(SleepRules.HourDuring(22f, 0.5f), Is.EqualTo(2.5f).Within(0.001f));
            Assert.That(SleepRules.HourDuring(22f, 1f), Is.EqualTo(7f).Within(0.001f));
        }

        [Test]
        public void SettingTheClock_WhileItRuns_NeverSkipsADay()
        {
            // Le réveil : l'horloge avait déjà un peu dépassé 7 h quand on la règle sur 7 h.
            Assert.AreEqual(-0.02f, DayCycleMath.Elapsed(7.02f, 7f), 0.001f);
            Assert.AreEqual(-0.02f, DayCycleMath.Elapsed(0.01f, 23.99f), 0.001f);
            Assert.AreEqual(13f, DayCycleMath.Elapsed(18f, 7f), 0.001f);
            Assert.AreEqual(0.5f, DayCycleMath.Elapsed(23.75f, 0.25f), 0.001f);
        }
    }
}
