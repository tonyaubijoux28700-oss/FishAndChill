using System.Linq;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class FrostScreenTests
    {
        private static float Covered(FrostScreen frost, float t)
        {
            frost.Paint(t);
            return frost.Pixels.Count(p => p.a > 0) / (float)frost.Pixels.Length;
        }

        [Test]
        public void Frost_CreepsFromTheEdges_FreezesAll_ThenShattersBeforeTheGaugeMoves()
        {
            for (int seed = 0; seed < 5; seed++)
            {
                var frost = new FrostScreen(new System.Random(seed));
                Assert.AreEqual(0f, Covered(frost, 0.2f));
                float creeping = Covered(frost, 0.5f);
                Assert.That(creeping, Is.InRange(0.15f, 0.85f));
                int middle = SurgeCloud.Height / 2 * SurgeCloud.Width + SurgeCloud.Width / 2;
                Assert.AreEqual(0, frost.Pixels[middle].a, "le milieu gèle en dernier");
                Assert.Greater(Covered(frost, 0.66f), 0.98f);
                Assert.Less(Covered(frost, 0.88f), 0.4f);
                Assert.AreEqual(0f, Covered(frost, 0.95f));
            }
        }
    }
}
