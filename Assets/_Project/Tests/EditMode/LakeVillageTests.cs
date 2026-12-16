using FishAndChill.Story;
using FishAndChill.Villagers;
using FishAndChill.World;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    /// <summary>La vie du lac d'Annecy : le tableau de Camille et les vaches au pré.</summary>
    public sealed class LakeVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void The_painting_moves_on_with_each_order_then_is_given()
        {
            for (int i = 0; i < LakePainting.Steps; i++)
            {
                Assert.That(LakePainting.OnEasel, Is.EqualTo(i));
                Assert.That(LakePainting.Given, Is.False);
                Assert.That(LakePainting.Advance(), Is.Not.Empty);
            }

            Assert.That(LakePainting.Given, Is.True);
            Assert.That(LakePainting.OnEasel, Is.EqualTo(0), "elle commence une nouvelle toile");
            Assert.That(LakePainting.Advance(), Is.Empty, "offert une seule fois");
        }

        [Test]
        public void The_painting_is_kept_in_the_save()
        {
            LakePainting.Advance();
            LakePainting.Advance();
            System.Collections.Generic.List<string> saved = VillagerMemory.Capture();
            VillagerMemory.Load(null);
            Assert.That(LakePainting.Done, Is.EqualTo(0));
            VillagerMemory.Load(saved);
            Assert.That(LakePainting.Done, Is.EqualTo(2));
        }

        [Test]
        public void A_cow_wanders_but_stays_in_her_corner()
        {
            var home = new Vector2(10f, 5f);
            var cow = new GrazingAnimal(home, 2f, 0.5f, 3);
            bool walked = false, grazed = false;
            for (int i = 0; i < 6000; i++)
            {
                cow.Step(0.05f, _ => true);
                walked |= cow.Current == GrazingAnimal.Mood.Walk;
                grazed |= cow.Current == GrazingAnimal.Mood.Graze;
                Assert.That(Vector2.Distance(cow.Position, home), Is.LessThanOrEqualTo(2.01f));
            }

            Assert.That(walked && grazed, Is.True);
        }

        [Test]
        public void A_blocked_cow_does_not_move()
        {
            var cow = new GrazingAnimal(Vector2.zero, 2f, 0.5f, 3);
            for (int i = 0; i < 2000; i++) cow.Step(0.05f, _ => false);
            Assert.That(cow.Position, Is.EqualTo(Vector2.zero));
        }
    }
}
