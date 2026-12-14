using System.Linq;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class InkCloudTests
    {
        private static float Covered(InkCloud ink, float t)
        {
            ink.Paint(t);
            return ink.Pixels.Count(p => p.a > 0) / (float)ink.Pixels.Length;
        }

        [Test]
        public void Ink_FloodsTheScreen_ThenClearsBeforeTheGaugeMoves()
        {
            for (int seed = 0; seed < 8; seed++)
            {
                var ink = new InkCloud(new System.Random(seed));
                Assert.AreEqual(0f, Covered(ink, 0.2f));
                Assert.Greater(Covered(ink, 0.64f), 0.85f);
                Assert.Less(Covered(ink, 0.86f), 0.5f);
                Assert.AreEqual(0f, Covered(ink, 1f));
            }
        }
    }
}
