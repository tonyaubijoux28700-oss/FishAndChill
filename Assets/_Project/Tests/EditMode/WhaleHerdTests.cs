using System.Collections.Generic;
using FishAndChill.UI;
using FishAndChill.World;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class WhaleHerdTests
    {
        [Test]
        public void HerdCrossesTheWholeSeaThenEnds()
        {
            var herd = new WhaleHerd(3, 960f, 150f);
            Assert.That(herd.Count, Is.InRange(4, 6));
            Assert.That(herd.IsOver, Is.False);
            float t = 0f;
            while (!herd.IsOver && t < 400f)
            {
                herd.Update(0.1f);
                t += 0.1f;
            }

            Assert.That(herd.IsOver, Is.True);
            Assert.That(t, Is.GreaterThan(100f), "Le troupeau prend son temps pour traverser.");
        }

        [Test]
        public void WhalesSpoutAndSometimesBreach()
        {
            var poses = new HashSet<WhalePose>();
            var sights = new List<WhaleSight>();
            for (int seed = 0; seed < 4; seed++)
            {
                var herd = new WhaleHerd(seed, 960f, 150f);
                while (!herd.IsOver)
                {
                    herd.Update(0.05f);
                    herd.Sights(sights);
                    foreach (WhaleSight sight in sights)
                    {
                        poses.Add(sight.Pose);
                        Assert.That(sight.Y, Is.LessThan(150f), "Les baleines restent sous l'horizon.");
                    }
                }
            }

            Assert.That(poses, Does.Contain(WhalePose.Spout2));
            Assert.That(poses, Does.Contain(WhalePose.Tail1));
            Assert.That(poses, Does.Contain(WhalePose.Breach1));
        }

        [TestCase(12f, 0)]
        [TestCase(18.5f, 1)]
        [TestCase(6f, 1)]
        [TestCase(23f, 2)]
        [TestCase(3f, 2)]
        public void SkyFollowsTheHour(float hour, int light)
        {
            Assert.That(LighthouseLookout.LightOf(hour), Is.EqualTo(light));
        }
    }
}
