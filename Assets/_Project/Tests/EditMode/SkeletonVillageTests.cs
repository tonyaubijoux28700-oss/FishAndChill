using FishAndChill.Player;
using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    /// <summary>Naar, la silhouette voilée de la Côte des Squelettes, et son fanal.</summary>
    public sealed class SkeletonVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void Each_order_builds_the_beacon_until_it_is_lit()
        {
            for (int i = 0; i < WreckLight.Steps; i++)
            {
                Assert.That(WreckLight.Built, Is.EqualTo(i));
                Assert.That(WreckLight.Ready, Is.False);
                Assert.That(WreckLight.Advance(), Is.Not.Empty);
            }

            Assert.That(WreckLight.Ready, Is.True);
            Assert.That(WreckLight.Advance(), Is.Empty);
            Assert.That(BoatRebuild.Built, Is.EqualTo(0), "la barque d'Ingrid compte à part");
        }

        [Test]
        public void Only_the_veiled_one_keeps_the_beacon()
        {
            Assert.That(WreckLight.Lives("naar"), Is.True);
            Assert.That(WreckLight.Lives("ingrid"), Is.False);
        }

        [Test]
        public void Nothing_of_the_body_shows_under_the_veil()
        {
            var pale = new CharacterLook { Skin = 0, HairColor = 2, Hat = 0 };
            var dark = new CharacterLook { Skin = 5, HairColor = 1, Hat = 0 };
            for (int sway = 0; sway < CharacterPainter.VeilFrames; sway++)
            {
                NpcExtras veil = new NpcExtras { Veil = new Color(0.24f, 0.27f, 0.38f), Robe = new Color(0.62f, 0.46f, 0.28f) }.Swaying(sway);
                for (int frame = 0; frame < 3; frame++)
                {
                    Assert.That(CharacterPainter.Front(pale, veil, frame, false), Is.EqualTo(CharacterPainter.Front(dark, veil, frame, false)), $"face {frame}");
                    Assert.That(CharacterPainter.Front(pale, veil, frame, true), Is.EqualTo(CharacterPainter.Front(dark, veil, frame, true)), $"dos {frame}");
                    Assert.That(CharacterPainter.Side(pale, veil, frame), Is.EqualTo(CharacterPainter.Side(dark, veil, frame)), $"profil {frame}");
                }
            }
        }
    }
}
