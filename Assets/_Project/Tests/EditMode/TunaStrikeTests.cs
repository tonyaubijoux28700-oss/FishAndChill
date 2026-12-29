using System.Collections.Generic;
using FishAndChill.UI;
using FishAndChill.World;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class TunaStrikeTests
    {
        [Test]
        public void PathIsSmoothAndEndsUnderWater()
        {
            Vector2 before = TunaStrike.Path(0f, out _);
            for (float d = 1f; d < 1600f; d += 1f)
            {
                Vector2 now = TunaStrike.Path(d, out Vector2 way);
                Assert.That(Vector2.Distance(now, before), Is.EqualTo(1f).Within(0.02f));
                Assert.That(way.magnitude, Is.EqualTo(1f).Within(0.001f));
                before = now;
            }

            Assert.That(TunaStrike.Path(TunaStrike.SurfaceAt, out _).y, Is.EqualTo(TunaStrike.Waterline).Within(0.01f));
            Assert.That(TunaStrike.Path(TunaStrike.DiveAt, out _).y, Is.EqualTo(TunaStrike.Waterline).Within(0.01f));
        }

        [Test]
        public void HeadOnlyGoesForwardAndTunaIsGoneBeforeTheCalm()
        {
            float before = TunaStrike.HeadAt(TunaStrike.Rise);
            for (float t = TunaStrike.Rise; t < TunaStrike.Calm; t += 0.02f)
            {
                float now = TunaStrike.HeadAt(t);
                Assert.That(now, Is.GreaterThanOrEqualTo(before - 0.01f), $"à {t} s");
                before = now;
            }

            Assert.That(before - TunaStrike.BodyLength, Is.GreaterThan(TunaStrike.DiveAt));
            Assert.That(TunaStrike.HeadAt(TunaStrike.Bite), Is.GreaterThan(TunaStrike.SurfaceAt), "Il mord hors de l'eau.");
        }

        [Test]
        public void PainterShowsTunaThenAnEmptySea()
        {
            SpyglassPainter.Art Block(int w, int h)
            {
                var pixels = new Color32[w * h];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(90, 90, 90, 255);
                return new SpyglassPainter.Art(w, h, pixels);
            }

            var painter = new SpyglassPainter(Block(200, 116), Block(80, 70), Block(452, 216), Block(452, 216), Block(452, 216), Block(452, 216));
            var none = new List<WhalePose>();
            int Filled(float strike)
            {
                painter.Paint(new SpyglassPainter.View { Delta = 0.05f, Light = 2, DiscX = 452f, Strike = strike }, none);
                int n = 0;
                foreach (Color32 c in painter.Pixels) if (c.a > 0) n++;
                return n;
            }

            Assert.That(Filled(float.NaN), Is.EqualTo(0), "Pas de baleine : rien à peindre.");
            Assert.That(Filled(15f), Is.GreaterThan(20000));
            painter.Reset();
            Assert.That(Filled(22.5f), Is.LessThan(2000));
        }

        [Test]
        public void HerdPosesFollowTheSights()
        {
            var herd = new WhaleHerd(5, 960f, 120f);
            var poses = new List<WhalePose>();
            var kinds = new HashSet<WhaleKind>();
            for (int i = 0; i < 4000 && !herd.IsOver; i++)
            {
                herd.Update(0.05f);
                herd.Poses(poses);
                foreach (WhalePose pose in poses)
                {
                    kinds.Add(pose.Kind);
                    Assert.That(pose.Progress, Is.InRange(0f, 1f));
                    Assert.That(pose.Y, Is.LessThan(120f));
                }
            }

            Assert.That(kinds, Does.Contain(WhaleKind.Back));
            Assert.That(kinds, Does.Contain(WhaleKind.Tail));
        }
    }
}
