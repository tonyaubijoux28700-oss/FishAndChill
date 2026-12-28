using System;
using FishAndChill.Collection;
using FishAndChill.Player;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class WardrobeTests
    {
        [Test]
        public void Buying_SpendsOnce_AndKeepsTheOutfit()
        {
            var wallet = new Wallet();
            wallet.Add(500);
            var wardrobe = new Wardrobe();
            Assert.IsFalse(wardrobe.TryBuy(Outfit.Shark, 2000, wallet));
            Assert.AreEqual(500, wallet.Coins);
            Assert.IsTrue(wardrobe.TryBuy(Outfit.Raincoat, 300, wallet));
            Assert.IsFalse(wardrobe.TryBuy(Outfit.Raincoat, 300, wallet));
            Assert.AreEqual(200, wallet.Coins);
            Assert.IsTrue(wardrobe.Owns(Outfit.Raincoat));
            Assert.IsTrue(wardrobe.Owns(Outfit.None));
        }

        [Test]
        public void Load_IgnoresUnknownNames_AndRestoresTheRest()
        {
            var wardrobe = new Wardrobe();
            wardrobe.Load(new[] { "Pirate", "Licorne", "Pirate", "99" });
            CollectionAssert.AreEqual(new[] { "Pirate" }, wardrobe.Capture());
            wardrobe.Load(null);
            Assert.AreEqual(0, wardrobe.Owned.Count);
        }

        [Test]
        public void Look_KeepsAKnownOutfit_AndDropsAnUnknownOne()
        {
            var look = new CharacterLook { Outfit = Outfit.Diver };
            Assert.AreEqual(Outfit.Diver, JsonUtility.FromJson<CharacterLook>(JsonUtility.ToJson(CharacterOptions.Sanitize(look))).Outfit);
            Assert.AreEqual(Outfit.None, CharacterOptions.Sanitize(new CharacterLook { Outfit = (Outfit)99 }).Outfit);
        }

        [Test]
        public void EveryOutfit_DrawsEveryDirectionAndPose()
        {
            foreach (Outfit outfit in Enum.GetValues(typeof(Outfit)))
            {
                var look = new CharacterLook { Outfit = outfit };
                foreach (SpriteDirection direction in Enum.GetValues(typeof(SpriteDirection)))
                {
                    foreach (FishingPose pose in Enum.GetValues(typeof(FishingPose)))
                    {
                        if (pose == FishingPose.None) continue;
                        Assert.AreEqual(CharacterPainter.Width, CharacterPainter.Fishing(look, direction, pose).GetLength(0));
                    }
                }
            }
        }
    }
}
