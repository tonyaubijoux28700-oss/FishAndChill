using System.Linq;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class WakingEyesTests
    {
        private static int Golden(WakingEyes eyes) => eyes.Pixels.Count(p => p.a == 255 && p.r > 200 && p.g > 100);

        [Test]
        public void Night_Falls_EyesOpenOneAfterAnother_ThenItLiftsBeforeTheSnap()
        {
            for (int seed = 0; seed < 5; seed++)
            {
                var eyes = new WakingEyes(new System.Random(seed));
                eyes.Paint(0.1f);
                Assert.Greater(eyes.Pixels.Count(p => p.a > 200) / (float)eyes.Pixels.Length, 0.95f, "la nuit couvre l'écran");
                int few = Golden(eyes);
                eyes.Paint(0.38f);
                Assert.Greater(Golden(eyes), few + 200, "de plus en plus d'yeux s'ouvrent");
                eyes.Paint(0.45f);
                Assert.AreEqual(0, Golden(eyes), "ils se ferment tous d'un coup");
                eyes.Paint(0.54f);
                Assert.IsTrue(eyes.Pixels.All(p => p.a == 0));
            }
        }
    }
}
