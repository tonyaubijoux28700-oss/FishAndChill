using FishAndChill.UI;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class TreasureChartLayoutTests
    {
        [Test]
        public void RouteOrder_GoesFromWestToEast()
        {
            var positions = new[] { new Vector2(0.8f, 0.5f), new Vector2(0.1f, 0.3f), new Vector2(0.5f, 0.9f), new Vector2(0.5f, 0.2f) };
            CollectionAssert.AreEqual(new[] { 1, 3, 2, 0 }, TreasureChartLayout.RouteOrder(positions));
        }

        [Test]
        public void LabelSides_BelowWhenFree()
        {
            var markers = new[] { new Vector2(0f, 0f), new Vector2(400f, 0f) };
            var sizes = new[] { new Vector2(120f, 26f), new Vector2(120f, 26f) };
            var sides = TreasureChartLayout.LabelSides(markers, 40f, sizes);
            Assert.AreEqual(TreasureChartLayout.Side.Below, sides[0]);
            Assert.AreEqual(TreasureChartLayout.Side.Below, sides[1]);
        }

        [Test]
        public void LabelSides_MovesAboveWhenAMarkerIsJustBelow()
        {
            // Norvège juste au-dessus d'Annecy : son étiquette passe au-dessus, celle d'Annecy reste dessous.
            var markers = new[] { new Vector2(0f, 62f), new Vector2(-10f, 0f) };
            var sizes = new[] { new Vector2(150f, 26f), new Vector2(120f, 26f) };
            var sides = TreasureChartLayout.LabelSides(markers, 40f, sizes);
            Assert.AreEqual(TreasureChartLayout.Side.Above, sides[0]);
            Assert.AreEqual(TreasureChartLayout.Side.Below, sides[1]);
        }
    }
}
