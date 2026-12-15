using System.Linq;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class StingingStrandsTests
    {
        private static int Solid(StingingStrands s) => s.Pixels.Count(p => p.a == 255);
        private static int Red(StingingStrands s) => s.Pixels.Count(p => p.a > 60 && p.r > 180 && p.b < 120);

        [Test]
        public void Strands_FallOneAfterAnother_ThenTearAway_LeavingBurnsThatHeal()
        {
            for (int seed = 0; seed < 5; seed++)
            {
                var strands = new StingingStrands(new System.Random(seed));
                strands.Paint(0.1f);
                int few = Solid(strands);
                Assert.AreEqual(0, Red(strands), "pas encore de brûlure");
                strands.Paint(0.36f);
                Assert.Greater(Solid(strands), few * 2, "de plus en plus de filaments");
                strands.Paint(0.54f);
                Assert.Greater(Red(strands), 1500, "les brûlures restent");
                Assert.Greater(strands.Pixels.Count(p => p.a == 0) / (float)strands.Pixels.Length, 0.2f, "on revoit la bête quand elle surgit");
                strands.Paint(0.78f);
                Assert.IsTrue(strands.Pixels.All(p => p.a == 0));
            }
        }
    }
}
