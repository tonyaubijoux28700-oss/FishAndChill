using FishAndChill.UI;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class BagLayoutTests
    {
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(8)]
        public void Places_StayInsideTheBag_WithoutOverlap(int places)
        {
            Vector2 cell = BagLayout.Cell(places);
            for (int i = 0; i < places; i++)
            {
                Vector2 at = BagLayout.Center(i, places);
                Assert.LessOrEqual(Mathf.Abs(at.x) + cell.x * 0.5f, BagLayout.Width * 0.5f);
                Assert.LessOrEqual(Mathf.Abs(at.y) + cell.y * 0.5f, BagLayout.Height * 0.5f);
                for (int j = 0; j < i; j++)
                {
                    Vector2 gap = BagLayout.Center(j, places) - at;
                    Assert.IsTrue(Mathf.Abs(gap.x) >= cell.x - 0.01f || Mathf.Abs(gap.y) >= cell.y - 0.01f);
                }
            }
        }

        [Test]
        public void EightPlaces_AreTwoRowsOfFour()
        {
            Assert.AreEqual(4, BagLayout.Columns(8));
            Assert.AreEqual(BagLayout.Center(0, 8).y, BagLayout.Center(3, 8).y);
            Assert.Less(BagLayout.Center(4, 8).y, BagLayout.Center(3, 8).y);
        }
    }
}
