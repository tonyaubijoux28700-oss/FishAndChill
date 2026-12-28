using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class SearchPatienceTests
    {
        [Test]
        public void Factor_StaysAtOne_ThenGrows_ThenStops()
        {
            var patience = new SearchPatience();
            for (int i = 0; i < SearchPatience.Start; i++) patience.Miss("ruban");
            Assert.AreEqual(1f, patience.Factor("ruban"), 0.001f);
            for (int i = 0; i < SearchPatience.Step; i++) patience.Miss("ruban");
            Assert.AreEqual(2f, patience.Factor("ruban"), 0.001f);
            for (int i = 0; i < 500; i++) patience.Miss("ruban");
            Assert.AreEqual(SearchPatience.MaxFactor, patience.Factor("ruban"), 0.001f);
            Assert.AreEqual(1f, patience.Factor("perche"), 0.001f);
        }

        [Test]
        public void Found_ForgetsTheCount()
        {
            var patience = new SearchPatience();
            patience.Restore("ruban", SearchPatience.Start + 4 * SearchPatience.Step);
            Assert.AreEqual(5f, patience.Factor("ruban"), 0.001f);
            patience.Found("ruban");
            Assert.AreEqual(0, patience.MissedCasts("ruban"));
            Assert.AreEqual(1f, patience.Factor("ruban"), 0.001f);
        }
    }
}
