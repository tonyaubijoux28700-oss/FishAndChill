using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class SurgeCloudTests
    {
        private static float Covered(SurgeCloud ink, float t)
        {
            ink.Paint(t);
            return ink.Pixels.Count(p => p.a > 0) / (float)ink.Pixels.Length;
        }

        [Test]
        public void Ink_FloodsTheScreen_ThenClearsBeforeTheGaugeMoves()
        {
            for (int seed = 0; seed < 8; seed++)
            {
                var ink = new SurgeCloud(SurgeEffect.Ink, new System.Random(seed));
                Assert.AreEqual(0f, Covered(ink, 0.2f));
                Assert.Greater(Covered(ink, 0.64f), 0.85f);
                Assert.Less(Covered(ink, 0.86f), 0.5f);
                Assert.AreEqual(0f, Covered(ink, 1f));
            }
        }

        [Test]
        public void Mud_RisesFromTheBottom_WhenTheClawSnaps()
        {
            for (int seed = 0; seed < 8; seed++)
            {
                var mud = new SurgeCloud(SurgeEffect.Mud, new System.Random(seed));
                Assert.AreEqual(0f, Covered(mud, LegendSurgeMath.Snap - 0.02f));
                Assert.Greater(Covered(mud, 0.67f), 0.5f);
                Assert.Greater(mud.Pixels.Take(SurgeCloud.Width * 30).Count(p => p.a > 0), SurgeCloud.Width * 27, "le bas de l'écran");
                Assert.Less(Covered(mud, 0.88f), 0.4f);
                Assert.AreEqual(0f, Covered(mud, 1f));
            }
        }
    }
}
