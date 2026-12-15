using System.Linq;
using FishAndChill.Collection;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class BeastPainterTests
    {
        private static readonly Color32 Red = new Color32(200, 40, 40, 255);
        private static readonly Color32 Blue = new Color32(40, 60, 200, 255);

        private static BeastPart Block(int x, int y, int w, int h, Color32 color, BeastMove move = BeastMove.Still) => new BeastPart
        {
            Name = "Bloc",
            Area = new RectInt(x, y, w, h),
            Pixels = Enumerable.Repeat(color, w * h).ToArray(),
            Move = move,
            Pivot = new Vector2(x, y + h * 0.5f),
            Length = w,
        };

        private static BeastPainter Painter(BodyWave wave, params BeastPart[] parts) => new BeastPainter(parts, 60, 40, wave, Color.black, 0.5f);

        private static Color32 At(BeastPainter painter, int x, int y) => painter.Result[(y + BeastPainter.Margin) * painter.Width + x + BeastPainter.Margin];

        [Test]
        public void StillPart_StaysInPlace_WithAnOutline()
        {
            BeastPainter painter = Painter(default, Block(10, 10, 8, 6, Red));
            painter.Paint(new BeastPose { Swim = 2f, Effort = 1f });
            Assert.That(At(painter, 10, 10), Is.EqualTo(Red));
            Assert.That(At(painter, 17, 15), Is.EqualTo(Red));
            Assert.That(At(painter, 18, 12).a, Is.EqualTo(255), "contour");
            Assert.That(At(painter, 18, 12).r, Is.LessThan(Red.r));
            Assert.That(At(painter, 19, 12).a, Is.Zero);
        }

        [Test]
        public void SwingingPart_MovesItsTip_NotItsRoot()
        {
            BeastPart fin = Block(20, 18, 20, 4, Red, BeastMove.Swing);
            fin.Amount = 40f;
            BeastPainter painter = Painter(default, fin);
            var pose = new BeastPose { Swim = Mathf.PI * 0.5f, Effort = 1f };
            painter.Paint(pose);
            Assert.That(At(painter, 21, 20), Is.EqualTo(Red));
            Assert.That(At(painter, 38, 20).a, Is.Zero);
            Vector2 tip = painter.Follow(new Vector2(38.5f, 20.5f), pose);
            Assert.That(tip.y, Is.GreaterThan(28f));
            Assert.That(At(painter, Mathf.FloorToInt(tip.x), Mathf.FloorToInt(tip.y)), Is.EqualTo(Red));
        }

        [Test]
        public void CarriedJaw_FollowsItsArm()
        {
            BeastPart arm = Block(20, 18, 14, 4, Red, BeastMove.Swing);
            arm.Amount = 60f;
            arm.Flex = 0f;
            BeastPart finger = Block(34, 18, 8, 4, Blue, BeastMove.Jaw);
            finger.Carrier = arm.Pivot;
            finger.Carry = 60f;
            BeastPainter painter = Painter(default, arm, finger);
            painter.Paint(new BeastPose { Swim = Mathf.PI * 0.5f, Effort = 1f });
            Assert.That(At(painter, 38, 20).a, Is.Zero);
            // Au bout du bras levé de 60 degrés : 18 cases plus loin dans cette direction.
            Assert.That(At(painter, 29, 35), Is.EqualTo(Blue));
        }

        [Test]
        public void Wave_MovesTheTail_NotTheMiddle()
        {
            BeastPainter painter = Painter(new BodyWave { Center = 40f, Tail = 8f }, Block(0, 18, 60, 4, Red));
            painter.Paint(new BeastPose { Swim = Mathf.PI * 0.5f, Effort = 1f });
            Assert.That(At(painter, 40, 18), Is.EqualTo(Red));
            Assert.That(At(painter, 0, 18).a, Is.Zero);
            Assert.That(At(painter, 1, 32), Is.EqualTo(Red));
        }

        [Test]
        public void Pulse_SqueezesTheBell_AndStretchesItForward()
        {
            var wave = new BodyWave { Center = 40f, Pulse = 0.3f, Mouth = 20f, Axis = 20f };
            BeastPainter painter = Painter(wave, Block(10, 5, 40, 30, Red));
            painter.Paint(new BeastPose { Swim = 0f, Effort = 1f });
            Assert.That(At(painter, 30, 6), Is.EqualTo(Red), "cloche ouverte");
            var pose = new BeastPose { Swim = Mathf.PI * 2f * 0.3f, Effort = 1f };
            painter.Paint(pose);
            Assert.That(BeastPainter.Beat(pose.Swim), Is.EqualTo(1f).Within(0.01f));
            Assert.That(At(painter, 30, 6).a, Is.Zero, "cloche serrée");
            Assert.That(At(painter, 30, 20), Is.EqualTo(Red));
            Assert.That(At(painter, 52, 20), Is.EqualTo(Red), "elle s'allonge vers l'avant");
            Vector2 edge = painter.Follow(new Vector2(30.5f, 33.5f), pose);
            Assert.That(edge.y, Is.EqualTo(20f + 13.5f * 0.7f).Within(0.2f));
            Assert.That(edge.x, Is.GreaterThan(31f));
        }

        [Test]
        public void HeldPart_IsCarriedByTheSpine_WithoutBending()
        {
            var wave = new BodyWave { Center = 58f, Axis = 20f, Coil = 9f, Period = 50f, Girth = 60f, Neck = 10f };
            BeastPart leg = Block(12, 18, 5, 4, Blue);
            leg.Held = true;
            leg.Anchor = new Vector2(14f, 20f);
            BeastPainter painter = Painter(wave, Block(4, 10, 40, 20, Red), leg);
            var before = new BeastPose { Swim = 0f, Effort = 1f };
            painter.Paint(before);
            Assert.That(painter.Follow(new Vector2(14.5f, 20.5f), before).y, Is.EqualTo(20.5f).Within(0.6f), "au repos, rien ne bouge");
            var pose = new BeastPose { Swim = Mathf.PI, Effort = 1f };
            painter.Paint(pose);
            Vector2 at = painter.Follow(new Vector2(14.5f, 20.5f), pose);
            Assert.That((at - new Vector2(14.5f, 20.5f)).magnitude, Is.GreaterThan(3f), "l'échine l'emporte");
            Assert.That(At(painter, Mathf.FloorToInt(at.x), Mathf.FloorToInt(at.y)), Is.EqualTo(Blue));
            Assert.That(painter.Result.Count(c => c.Equals(Blue)), Is.EqualTo(20), "ni pliée ni coupée");
        }

        [Test]
        public void Lid_OnlyShowsWhenBlinking()
        {
            var skin = new Color32(90, 90, 90, 255);
            BeastPainter painter = Painter(default, Block(10, 10, 8, 8, Red), Block(12, 12, 4, 4, skin, BeastMove.Lid));
            painter.Paint(new BeastPose { Effort = 1f });
            Assert.That(At(painter, 13, 13), Is.EqualTo(Red));
            painter.Paint(new BeastPose { Effort = 1f, Blink = 1f });
            Assert.That(At(painter, 13, 13), Is.EqualTo(skin));
        }

        [Test]
        public void Jaw_OpensDownwards()
        {
            BeastPart jaw = Block(20, 16, 20, 4, Red, BeastMove.Jaw);
            jaw.Pivot = new Vector2(20f, 20f);
            jaw.Amount = -30f;
            BeastPainter painter = Painter(default, jaw);
            painter.Paint(new BeastPose { Effort = 1f, Jaw = 0f });
            Assert.That(At(painter, 38, 18), Is.EqualTo(Red));
            painter.Paint(new BeastPose { Effort = 1f, Jaw = 1f });
            Assert.That(At(painter, 38, 18).Equals(Red), Is.False);
        }

        [Test]
        public void Motion_BlinksNowAndThen_AndOpensItsMouthOnDemand()
        {
            var motion = new BeastMotion(7);
            int blinks = 0;
            bool closed = false;
            for (int i = 0; i < 60 * 60; i++)
            {
                motion.Step(1f / 60f, 1f, 0f);
                bool now = motion.Pose.Blink > 0.9f;
                if (now && !closed) blinks++;
                closed = now;
                Assert.That(motion.Pose.Jaw, Is.LessThan(0.25f));
            }

            Assert.That(blinks, Is.InRange(8, 35));
            for (int i = 0; i < 30; i++) motion.Step(1f / 60f, 1.5f, 1f);
            Assert.That(motion.Pose.Jaw, Is.EqualTo(1f).Within(0.01f));
            Assert.That(motion.Pose.Effort, Is.GreaterThan(1.3f));
        }
    }
}
