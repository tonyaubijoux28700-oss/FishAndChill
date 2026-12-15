using System;
using FishAndChill.World;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class ChasmSwimTests
    {
        private const float HalfGlass = 14f;

        private static ChasmSwim Arrived(int seed = 1)
        {
            var random = new Random(seed);
            var swim = new ChasmSwim(() => (float)random.NextDouble());
            swim.Arrive();
            return swim;
        }

        private static void Run(ChasmSwim swim, float seconds)
        {
            for (float t = 0f; t < seconds; t += 0.05f) swim.Step(0.05f);
        }

        [Test]
        public void Arrive_ComesOutOfTheDark_UpToTheGlass()
        {
            ChasmSwim swim = Arrived();
            Assert.That(swim.Far, Is.EqualTo(1f));
            bool gaped = false;
            for (int i = 0; i < 100; i++)
            {
                swim.Step(0.05f);
                gaped |= swim.Gape > 0f;
            }

            Assert.That(swim.Far, Is.EqualTo(0f).Within(0.001f));
            Assert.That(Math.Abs(swim.X), Is.LessThan(8f));
            Assert.That(gaped, Is.True);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void Swim_RoamsTheWholeBasin_AndNeverDisappearsForLong(int seed)
        {
            ChasmSwim swim = Arrived(seed);
            Run(swim, 5f);
            float left = 0f, right = 0f, farthest = 0f, hidden = 0f, longest = 0f;
            bool turnedInside = false;
            for (int i = 0; i < 6000; i++)   // cinq minutes
            {
                int direction = swim.Direction;
                swim.Step(0.05f);
                left = Math.Min(left, swim.X);
                right = Math.Max(right, swim.X);
                farthest = Math.Max(farthest, swim.Far);
                if (swim.Direction != direction && Math.Abs(swim.X) < HalfGlass)
                {
                    turnedInside = true;
                    Assert.That(swim.Far, Is.EqualTo(1f).Within(0.001f), "demi-tour dans le noir, jamais à vue");
                }

                hidden = Math.Abs(swim.X) - 7f * swim.Size > HalfGlass || swim.Far > 0.95f ? hidden + 0.05f : 0f;
                longest = Math.Max(longest, hidden);
            }

            Assert.That(swim.Away, Is.False, "elle reste tant qu'on ne la renvoie pas");
            Assert.That(left, Is.LessThan(-14f));
            Assert.That(right, Is.GreaterThan(14f));
            Assert.That(farthest, Is.GreaterThan(0.45f));
            Assert.That(turnedInside, Is.True);
            Assert.That(longest, Is.LessThan(5f));
        }

        [Test]
        public void Leave_FadesIntoTheDark()
        {
            ChasmSwim swim = Arrived();
            Run(swim, 5f);
            swim.Leave();
            Assert.That(swim.Away, Is.False);
            Run(swim, 2f);
            Assert.That(swim.Away, Is.True);
        }

        [Test]
        public void Stay_KeepsItInTheBasin()
        {
            ChasmSwim swim = Arrived();
            Run(swim, 5f);
            swim.Leave();
            Run(swim, 0.5f);
            swim.Stay();
            Run(swim, 5f);
            Assert.That(swim.Away, Is.False);
            Assert.That(swim.Far, Is.LessThanOrEqualTo(ChasmSwim.Farthest));
        }
    }
}
