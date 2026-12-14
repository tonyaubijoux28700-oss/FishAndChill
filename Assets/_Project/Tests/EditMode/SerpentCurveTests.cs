using FishAndChill.Collection;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class SerpentCurveTests
    {
        private static readonly BodyWave Wave = new BodyWave { Center = 372f, Axis = 64f, Coil = 30f, Period = 190f, Phase = 1f, Girth = 34f };

        [Test]
        public void ThereAndBackGivesTheSamePoint()
        {
            var curve = new SerpentCurve(Wave);
            foreach (float swim in new[] { 0f, 1.3f, 3f, 5f })
            {
                curve.Set(swim, 1f);
                for (float along = 0f; along < 380f; along += 19f)
                for (float off = -14f; off <= 14f; off += 7f)
                {
                    Vector2 at = curve.ToImage(along, off);
                    curve.ToBody(at.x, at.y, out float s, out float u);
                    Assert.AreEqual(along, s, 1.2f);
                    Assert.AreEqual(off, u, 1.2f);
                }
            }
        }

        [Test]
        public void TheBodyKeepsItsLength()
        {
            var curve = new SerpentCurve(Wave);
            foreach (float swim in new[] { 0f, 0.8f, 2.4f, 4.6f })
            {
                curve.Set(swim, 1f);
                float length = 0f;
                for (float s = 0f; s < 380f; s += 1f) length += Vector2.Distance(curve.ToImage(s, 0f), curve.ToImage(s + 1f, 0f));
                Assert.AreEqual(380f, length, 3f);
            }
        }
    }
}
