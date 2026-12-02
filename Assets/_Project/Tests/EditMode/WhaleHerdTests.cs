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
            var poses = new HashSet<(WhaleKind, int)>();
            var tailX = new Dictionary<float, float>();
            var sights = new List<WhaleSight>();
            for (int seed = 0; seed < 4; seed++)
            {
                var herd = new WhaleHerd(seed, 960f, 150f);
                while (!herd.IsOver)
                {
                    herd.Update(0.05f);
                    herd.Sights(sights);
                    var tailsNow = new HashSet<float>();
                    foreach (WhaleSight sight in sights)
                    {
                        poses.Add((sight.Kind, sight.Frame));
                        if (sight.Kind == WhaleKind.Tail)
                        {
                            if (tailX.TryGetValue(sight.Y, out float x)) Assert.That(sight.X, Is.EqualTo(x).Within(0.001f), "La queue reste sur place.");
                            tailX[sight.Y] = sight.X;
                            tailsNow.Add(sight.Y);
                        }

                        Assert.That(sight.Y, Is.LessThan(150f), "Les baleines restent sous l'horizon.");
                    }

                    foreach (float y in new List<float>(tailX.Keys)) if (!tailsNow.Contains(y)) tailX.Remove(y);
                }
            }

            Assert.That(poses, Does.Contain((WhaleKind.Spout, 3)));
            Assert.That(poses, Does.Contain((WhaleKind.Tail, 5)));
            Assert.That(poses, Does.Contain((WhaleKind.Breach, 3)));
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
