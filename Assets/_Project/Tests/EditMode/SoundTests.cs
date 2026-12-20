using System;
using System.Linq;
using FishAndChill.Sound;
using NUnit.Framework;
using UnityEditor;

namespace FishAndChill.Tests
{
    public sealed class SoundTests
    {
        [Test]
        public void Sea_IsFullAtTheShoreAndNeverSilent()
        {
            Assert.That(SoundMath.SeaGain(1f), Is.EqualTo(1f).Within(0.001f));
            Assert.That(SoundMath.SeaGain(6f), Is.LessThan(SoundMath.SeaGain(3f)));
            Assert.That(SoundMath.SeaGain(100f), Is.GreaterThan(0f).And.LessThan(0.2f));
        }

        [Test]
        public void Crickets_SingOnlyAtNight()
        {
            Assert.That(SoundMath.Night(12f), Is.EqualTo(0f));
            Assert.That(SoundMath.Night(22f), Is.EqualTo(1f));
            Assert.That(SoundMath.Night(0f), Is.EqualTo(1f));
            Assert.That(SoundMath.Night(24f), Is.EqualTo(1f));
            Assert.That(SoundMath.Night(8f), Is.EqualTo(0f));
        }

        [Test]
        public void Variant_NeverRepeats()
        {
            for (int count = 2; count <= 6; count++)
            for (int previous = -1; previous < count; previous++)
            for (float roll = 0f; roll <= 1f; roll += 0.125f)
            {
                int next = SoundMath.NextVariant(previous, count, roll);
                Assert.That(next, Is.InRange(0, count - 1));
                Assert.That(next, Is.Not.EqualTo(previous));
            }

            Assert.That(SoundMath.NextVariant(0, 1, 0.5f), Is.EqualTo(0));
        }

        [Test]
        public void Bank_HasAClipForEverySound()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>("Assets/_Project/Data/Sons.asset");
            Assert.That(bank, Is.Not.Null);
            foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
            {
                SoundCue cue = bank.Cue(id);
                Assert.That(cue, Is.Not.Null, id.ToString());
                Assert.That(cue.Clips, Is.Not.Empty, id.ToString());
                Assert.That(cue.Clips.All(c => c != null), id.ToString());
            }

            Assert.That(bank.Reel && bank.Rain && bank.Crickets && bank.Music);
            Assert.That(bank.Wind && bank.Birds && bank.Cave);
            Assert.That(bank.Bubbles.Count, Is.EqualTo(2));
            Assert.That(bank.Bubbles.All(c => c != null));
            Assert.That(bank.Waves.Count, Is.GreaterThan(1));
            Assert.That(bank.Waves.All(c => c != null));
        }

        [Test]
        public void Bank_KnowsEveryZone()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>("Assets/_Project/Data/Sons.asset");
            foreach (string guid in AssetDatabase.FindAssets("t:FishingZone"))
            {
                var zone = AssetDatabase.LoadAssetAtPath<FishAndChill.World.FishingZone>(AssetDatabase.GUIDToAssetPath(guid));
                Assert.That(bank.Ambience(zone.Id).ZoneId, Is.EqualTo(zone.Id));
            }
        }
    }
}
