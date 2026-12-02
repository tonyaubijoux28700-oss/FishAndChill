using FishAndChill.World;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public sealed class IceTests
    {
        [Test]
        public void HolesRefreezeAndOldestGoesFirst()
        {
            var field = new IceHoleField();
            for (int i = 0; i < IceHoleField.MaxHoles; i++) field.Drill(new Vector2(i * 3f, 0f));
            IceHoleField.Hole removed = field.Drill(new Vector2(20f, 0f));
            Assert.That(removed, Is.Not.Null);
            Assert.That(removed.Center, Is.EqualTo(Vector2.zero));
            Assert.That(field.Holes.Count, Is.EqualTo(IceHoleField.MaxHoles));

            field.Tick(IceHoleField.Lifetime - 1f);
            Assert.That(field.Holes[0].Freezing, Is.True);
            field.Tick(2f);
            Assert.That(field.Holes.Count, Is.EqualTo(0), "Tous les trous ont regelé.");
        }

        [Test]
        public void CastAimsAtTheHoleInFront()
        {
            var field = new IceHoleField();
            field.Drill(new Vector2(0f, 1.1f));
            field.Drill(new Vector2(4f, 0f));
            Assert.That(field.Aim(Vector2.zero, Vector2.up, 6f), Is.EqualTo(new Vector2(0f, 1.1f)));
            Assert.That(field.Aim(Vector2.zero, Vector2.right, 6f), Is.EqualTo(new Vector2(4f, 0f)));
            Assert.That(field.Aim(Vector2.zero, Vector2.down, 6f), Is.Null);
            Assert.That(field.TooClose(new Vector2(0.3f, 1.3f)), Is.True);
        }

        [Test]
        public void PlanHasIceSnowOpenWaterAndADock()
        {
            IcePlan plan = IcePlan.Build();
            int ice = 0, snow = 0, water = 0;
            foreach (TerrainType t in plan.Terrain)
            {
                if (t == TerrainType.Sand) ice++;
                else if (t == TerrainType.Grass) snow++;
                else water++;
            }

            Assert.That(ice, Is.GreaterThan(900));
            Assert.That(snow, Is.GreaterThan(200));
            Assert.That(water, Is.GreaterThan(400));
            Assert.That(plan.Terrain[plan.DockFoot.x, plan.DockFoot.y], Is.Not.EqualTo(TerrainType.Water));
            Assert.That(plan.Terrain[plan.DockFoot.x, plan.DockFoot.y + 1], Is.EqualTo(TerrainType.Water), "Le ponton part vers l'eau, au nord.");
            Assert.That(plan.Terrain[(int)IcePlan.Polynya.x, (int)IcePlan.Polynya.y], Is.EqualTo(TerrainType.Water), "La polynie est ouverte.");
        }
    }
}
