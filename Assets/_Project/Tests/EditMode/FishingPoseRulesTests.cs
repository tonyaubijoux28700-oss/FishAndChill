using FishAndChill.Fishing;
using FishAndChill.Player;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class FishingPoseRulesTests
    {
        [Test]
        public void Cast_RaisesTheArm_ThenHoldsTheRod()
        {
            Assert.That(FishingPoseRules.For(FishingState.Casting, 0.1f, 0f, false), Is.EqualTo(FishingPose.Cast));
            Assert.That(FishingPoseRules.For(FishingState.Casting, 0.5f, 0f, false), Is.EqualTo(FishingPose.Hold));
            Assert.That(FishingPoseRules.For(FishingState.Waiting, 0.5f, 0f, false), Is.EqualTo(FishingPose.Hold));
            Assert.That(FishingPoseRules.For(FishingState.Bite, 0f, 0f, false), Is.EqualTo(FishingPose.Hold));
        }

        [Test]
        public void Reeling_AlternatesTwoFrames()
        {
            FishingPose first = FishingPoseRules.For(FishingState.Reeling, 0f, 0.01f, false);
            FishingPose next = FishingPoseRules.For(FishingState.Reeling, 0f, 0.01f + FishingPoseRules.ReelFrame, false);
            Assert.That(first, Is.EqualTo(FishingPose.ReelA));
            Assert.That(next, Is.EqualTo(FishingPose.ReelB));
        }

        [Test]
        public void Cheers_OnlyAfterACatch()
        {
            Assert.That(FishingPoseRules.For(FishingState.Result, 0f, 0f, true), Is.EqualTo(FishingPose.Cheer));
            Assert.That(FishingPoseRules.For(FishingState.Result, 0f, 0f, false), Is.EqualTo(FishingPose.None));
            Assert.That(FishingPoseRules.For(FishingState.Idle, 0f, 0f, true), Is.EqualTo(FishingPose.None));
        }
    }
}
