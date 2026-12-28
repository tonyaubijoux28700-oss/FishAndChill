using System;
using FishAndChill.Player;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class WardrobeTests
    {
        [Test]
        public void Duplicates_BecomeTickets_TradedForAnOutfit()
        {
            var wardrobe = new Wardrobe();
            Assert.IsTrue(wardrobe.Receive(Outfit.Raincoat));
            Assert.IsFalse(wardrobe.Receive(Outfit.Raincoat));
            Assert.IsFalse(wardrobe.TryTrade(Outfit.Winter, 2));
            Assert.IsFalse(wardrobe.Receive(Outfit.Raincoat));
            Assert.IsFalse(wardrobe.TryTrade(Outfit.Raincoat, 2));
            Assert.AreEqual(2, wardrobe.Tickets);
            Assert.IsTrue(wardrobe.TryTrade(Outfit.Winter, 2));
            Assert.AreEqual(0, wardrobe.Tickets);
            Assert.IsTrue(wardrobe.Owns(Outfit.Winter));
            Assert.IsTrue(wardrobe.Owns(Outfit.None));
        }

        [Test]
        public void Load_IgnoresUnknownNames_AndRestoresTheRest()
        {
            var wardrobe = new Wardrobe();
            wardrobe.Load(new[] { "Pirate", "Licorne", "Pirate", "99" }, 3);
            CollectionAssert.AreEqual(new[] { "Pirate" }, wardrobe.Capture());
            Assert.AreEqual(3, wardrobe.Tickets);
            wardrobe.Load(null, -1);
            Assert.AreEqual(0, wardrobe.Tickets);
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
