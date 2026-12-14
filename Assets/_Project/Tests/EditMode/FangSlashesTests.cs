using System.Linq;
using FishAndChill.Fishing;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class FangSlashesTests
    {
        private static int Marked(FangSlashes slashes, float t)
        {
            slashes.Paint(t);
            return slashes.Pixels.Count(p => p.a > 0);
        }

        [Test]
        public void Slashes_OpenWhenTheJawSnaps_ThenCloseBeforeTheGaugeMoves()
        {
            for (int seed = 0; seed < 8; seed++)
            {
                var slashes = new FangSlashes(new System.Random(seed));
                Assert.AreEqual(0, Marked(slashes, LegendSurgeMath.Snap - 0.01f));
                int open = Marked(slashes, 0.66f);
                Assert.Greater(open, slashes.Pixels.Length * 0.1f);
                Assert.Less(open, slashes.Pixels.Length * 0.4f, "on voit encore la bête");
                Assert.Less(Marked(slashes, 0.88f), open / 2);
                Assert.AreEqual(0, Marked(slashes, 0.95f));
            }
        }
    }
}
