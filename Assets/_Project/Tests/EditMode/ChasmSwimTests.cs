using System;
using FishAndChill.World;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class ChasmSwimTests
    {
        private static ChasmSwim Arrived(float watcher)
        {
            var swim = new ChasmSwim(() => 0.9f);
            swim.Arrive(watcher);
            return swim;
        }

        private static void Run(ChasmSwim swim, float seconds, float watcher)
        {
            for (float t = 0f; t < seconds; t += 0.05f) swim.Step(0.05f, watcher);
        }

        [TestCase(-11f)]
        [TestCase(0f)]
        [TestCase(11f)]
        public void Arrive_ComesOutOfTheDark_AndSlowsInFrontOfTheWatcher(float watcher)
        {
            ChasmSwim swim = Arrived(watcher);
            Assert.That(swim.Far, Is.EqualTo(1f));
            bool gaped = false;
            float closest = float.MaxValue;
            for (int i = 0; i < 200; i++)
            {
                swim.Step(0.05f, watcher);
                gaped |= swim.Gape > 0f;
                closest = Math.Min(closest, Math.Abs(swim.X - watcher));
            }

            Assert.That(swim.Far, Is.EqualTo(0f).Within(0.001f));
            Assert.That(closest, Is.LessThan(1.6f));
            Assert.That(gaped, Is.True);
        }

        [Test]
        public void Swim_GoesOutOfSight_ThenComesBackTheOtherWay()
        {
            ChasmSwim swim = Arrived(0f);
            int first = swim.Direction;
            bool turned = false;
            for (int i = 0; i < 1200 && !turned; i++)
            {
                swim.Step(0.05f, 0f);
                turned = swim.Direction != first;
            }

            Assert.That(turned, Is.True);
            Assert.That(Math.Abs(swim.X), Is.GreaterThanOrEqualTo(ChasmSwim.HalfRoom + ChasmSwim.HalfBeast));
            Run(swim, 12f, 0f);
            Assert.That(Math.Abs(swim.X), Is.LessThan(5f));
        }

        [Test]
        public void Leave_FadesIntoTheDark()
        {
            ChasmSwim swim = Arrived(0f);
            Run(swim, 5f, 0f);
            swim.Leave();
            Assert.That(swim.Away, Is.False);
            Run(swim, 2f, 0f);
            Assert.That(swim.Away, Is.True);
        }

        [Test]
        public void Stay_BringsItBackToTheGlass()
        {
            ChasmSwim swim = Arrived(0f);
            Run(swim, 5f, 0f);
            swim.Leave();
            Run(swim, 0.5f, 0f);
            swim.Stay();
            Run(swim, 3f, 0f);
            Assert.That(swim.Away, Is.False);
            Assert.That(swim.Far, Is.EqualTo(0f).Within(0.001f));
        }
    }
}
