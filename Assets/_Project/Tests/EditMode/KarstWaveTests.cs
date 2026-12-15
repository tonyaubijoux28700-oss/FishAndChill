using System.Linq;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class KarstWaveTests
    {
        private static int Solid(KarstWave w) => w.Pixels.Count(p => p.a == 255);
        private static float Covered(KarstWave w) => w.Pixels.Count(p => p.a > 0) / (float)w.Pixels.Length;

        [Test]
        public void Pitons_RiseOneAfterAnother_ThenTheWaveSweepsThem_AndDrainsAway()
        {
            for (int seed = 0; seed < 5; seed++)
            {
                var wave = new KarstWave(new System.Random(seed));
                wave.Paint(0.1f);
                int few = Solid(wave);
                wave.Paint(0.38f);
                Assert.Greater(Solid(wave), few * 1.4f, "de plus en plus de pitons");
                Assert.Less(Solid(wave), wave.Pixels.Length * 0.75f, "on voit la bête entre eux");
                wave.Paint(0.56f);
                float high = Covered(wave);
                Assert.Greater(high, 0.4f, "la vague est là");
                wave.Paint(0.72f);
                Assert.Less(Covered(wave), high * 0.8f, "elle s'écoule");
                wave.Paint(0.81f);
                Assert.AreEqual(0f, Covered(wave));
            }
        }
    }
}
