using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class LegendSurgeMathTests
    {
        [Test]
        public void Across_GoesFromOneEdgeToTheOther_AndSlowsInTheMiddle()
        {
            Assert.AreEqual(-1f, LegendSurgeMath.Across(0f), 1e-4f);
            Assert.AreEqual(0f, LegendSurgeMath.Across(0.5f), 1e-4f);
            Assert.AreEqual(1f, LegendSurgeMath.Across(1f), 1e-4f);
            float edge = LegendSurgeMath.Across(0.1f) - LegendSurgeMath.Across(0f);
            float middle = LegendSurgeMath.Across(0.55f) - LegendSurgeMath.Across(0.45f);
            Assert.Greater(middle, 0f);
            Assert.Greater(edge, middle * 3f);
        }

        [Test]
        public void Veil_IsGoneAtBothEnds()
        {
            Assert.AreEqual(0f, LegendSurgeMath.Veil(0f), 1e-4f);
            Assert.AreEqual(1f, LegendSurgeMath.Veil(0.5f), 1e-4f);
            Assert.AreEqual(0f, LegendSurgeMath.Veil(1f), 1e-4f);
        }
    }
}
