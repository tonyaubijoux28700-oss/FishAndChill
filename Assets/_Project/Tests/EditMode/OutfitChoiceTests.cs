using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.World;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public class OutfitChoiceTests
    {
        private static readonly Rarity[] Rarities = { Rarity.Common, Rarity.Common, Rarity.Rare, Rarity.Rare, Rarity.Legendary };

        [Test]
        public void Step_GoesAround()
        {
            Assert.AreEqual(1, OutfitChoice.Step(0, 1, 5));
            Assert.AreEqual(5, OutfitChoice.Step(0, -1, 5));
            Assert.AreEqual(0, OutfitChoice.Step(5, 1, 5));
        }

        [Test]
        public void JumpRarity_LandsOnTheFirstOutfitOfTheNextGroup()
        {
            Assert.AreEqual(1, OutfitChoice.JumpRarity(Rarities, 0, 1));
            Assert.AreEqual(3, OutfitChoice.JumpRarity(Rarities, 2, 1));
            Assert.AreEqual(5, OutfitChoice.JumpRarity(Rarities, 3, 1));
            Assert.AreEqual(0, OutfitChoice.JumpRarity(Rarities, 5, 1));
            Assert.AreEqual(3, OutfitChoice.JumpRarity(Rarities, 5, -1));
            Assert.AreEqual(1, OutfitChoice.JumpRarity(Rarities, 4, -1));
            Assert.AreEqual(5, OutfitChoice.JumpRarity(Rarities, 0, -1));
        }

        [Test]
        public void PodiumStep_LeavesRoomToWalk()
        {
            const float radius = 0.25f;   // demi-largeur du pêcheur
            UnityEngine.Vector2 at = ClothesShopBuilding.PodiumStep;
            var body = new UnityEngine.Rect(at.x - radius, at.y - radius, radius * 2f, radius * 2f);
            Assert.IsFalse(body.Overlaps(ClothesShopBuilding.Dais));
        }

        [Test]
        public void Latest_GivesTheMostRecentOutfitsFirst()
        {
            var wardrobe = new Wardrobe();
            foreach (Outfit outfit in new[] { Outfit.Raincoat, Outfit.Winter, Outfit.Raincoat, Outfit.Ronin }) wardrobe.Receive(outfit);
            CollectionAssert.AreEqual(new[] { Outfit.Ronin, Outfit.Winter }, wardrobe.Latest(2));
            CollectionAssert.AreEqual(new[] { Outfit.Ronin, Outfit.Winter, Outfit.Raincoat }, wardrobe.Latest(9));
        }
    }
}
