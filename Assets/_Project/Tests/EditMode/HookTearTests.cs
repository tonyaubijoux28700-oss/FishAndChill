using System.Linq;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class HookTearTests
    {
        private static int Solid(HookTear h) => h.Pixels.Count(p => p.a == 255);
        private static float Empty(HookTear h) => h.Pixels.Count(p => p.a == 0) / (float)h.Pixels.Length;

        [Test]
        public void Hooks_PlantOneAfterAnother_ThenRipTheScreen_AndTheTearsClose()
        {
            for (int seed = 0; seed < 5; seed++)
            {
                var hooks = new HookTear(new System.Random(seed));
                hooks.Paint(0.1f);
                int few = Solid(hooks);
                hooks.Paint(0.38f);
                Assert.Greater(Solid(hooks), few * 1.5f, "de plus en plus d'hameçons plantés");
                hooks.Paint(0.54f);
                Assert.AreEqual(0, Solid(hooks), "les hameçons sont repartis");
                Assert.Greater(Empty(hooks), 0.5f, "on voit la bête entre les déchirures");
                Assert.Less(Empty(hooks), 0.95f, "l'écran est déchiré");
                hooks.Paint(0.81f);
                Assert.AreEqual(1f, Empty(hooks));
            }
        }
    }
}
