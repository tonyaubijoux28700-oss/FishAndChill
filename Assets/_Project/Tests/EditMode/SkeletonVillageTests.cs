using FishAndChill.Player;
using FishAndChill.Story;
using FishAndChill.Villagers;
using FishAndChill.World;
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
        public void The_candle_weakens_but_never_dies_and_the_room_calms_down_again()
        {
            for (int seed = 0; seed < 20; seed++)
            {
                var room = new CandleHaunting(new System.Random(seed));
                int breaths = 0, watched = 0;
                bool weak = false, watching = false;
                for (float t = 0f; t < 300f; t += 0.05f)
                {
                    room.Tick(0.05f);
                    if (t < 5f) Assert.That(room.Eyes, Is.EqualTo(-1), "calme en entrant");
                    Assert.That(room.Life, Is.InRange(0.09f, 1f));
                    Assert.That(room.Eyes, Is.InRange(-1, 2));
                    if (room.Life > 0.5f) Assert.That(room.VeilStares || room.DollTurned, Is.False, "rien ne bouge en pleine lumière");
                    if (room.Life < 0.5f && !weak) breaths++;
                    if (room.Eyes >= 0 && !watching) watched++;
                    weak = room.Life < 0.5f;
                    watching = room.Eyes >= 0;
                }

                Assert.That(breaths, Is.InRange(3, 9), "rare");
                Assert.That(watched, Is.GreaterThan(breaths), "les yeux viennent plus souvent");
                room.Blow();
                room.Reset();
                room.Tick(0.05f);
                Assert.That(room.Life, Is.EqualTo(1f));
            }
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
