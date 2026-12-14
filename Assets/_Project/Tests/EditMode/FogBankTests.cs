using System.Linq;
using FishAndChill.Fishing;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class FogBankTests
    {
        private static float Covered(FogBank fog, float t)
        {
            fog.Paint(t);
            return fog.Pixels.Count(p => p.a > 100) / (float)fog.Pixels.Length;
        }

        [Test]
        public void Fog_DrownsTheScreen_ThenIsTornAndGoneBeforeTheGaugeMoves()
        {
            for (int seed = 0; seed < 5; seed++)
            {
                var fog = new FogBank(new System.Random(seed));
                Assert.AreEqual(0f, Covered(fog, 0f));
                Assert.Greater(Covered(fog, 0.3f), 0.98f);
                Assert.Less(Covered(fog, 0.6f), 0.6f);
                Assert.AreEqual(0f, Covered(fog, 0.93f));
            }
        }

        [Test]
        public void Lantern_ShinesGreenThroughTheFog()
        {
            var fog = new FogBank(new System.Random(1));
            fog.Paint(0.35f);
            Vector2 lamp = FogBank.Lantern(0.35f);
            Color32 glow = fog.Pixels[(int)lamp.y * SurgeCloud.Width + (int)lamp.x + 10];
            Assert.Greater(glow.g, glow.r + 40);
        }
    }
}
