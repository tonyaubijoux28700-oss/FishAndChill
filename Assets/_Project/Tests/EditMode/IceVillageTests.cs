using System.Collections.Generic;
using FishAndChill.Story;
using FishAndChill.Villagers;
using FishAndChill.World;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    /// <summary>La vie de la banquise : l'igloo qui monte, la veillée, le circuit du traîneau et le renard chapardeur.</summary>
    public sealed class IceVillageTests
    {
        [SetUp, TearDown]
        public void Forget() => VillagerMemory.Load(null);

        [Test]
        public void Each_order_raises_the_igloo_until_it_is_finished()
        {
            for (int i = 0; i < IglooBuild.Steps; i++)
            {
                Assert.That(IglooBuild.Built, Is.EqualTo(i));
                Assert.That(IglooBuild.Ready, Is.False);
                Assert.That(IglooBuild.Advance(), Is.Not.Empty);
            }

            Assert.That(IglooBuild.Ready, Is.True);
            Assert.That(IglooBuild.Advance(), Is.Empty);
            Assert.That(LanternFestival.Hung, Is.EqualTo(0), "les lanternes d'Ha Long comptent à part");
        }

        [TestCase(12f, false)]
        [TestCase(18.4f, false)]
        [TestCase(18.5f, true)]
        [TestCase(23.9f, true)]
        [TestCase(0.5f, true)]
        [TestCase(1f, false)]
        public void The_camp_keeps_vigil_only_once_the_igloo_is_done(float hour, bool expected)
        {
            Assert.That(IglooBuild.IsVigil(hour, 18.5f), Is.False);
            for (int i = 0; i < IglooBuild.Steps; i++) IglooBuild.Advance();
            Assert.That(IglooBuild.IsVigil(hour, 18.5f), Is.EqualTo(expected));
        }

        private static SledCourse Course() =>
            new SledCourse(IcePlan.SledTrack.xMin, IcePlan.SledTrack.xMax, IcePlan.SledTrack.yMin, IcePlan.SledTrack.yMax, IcePlan.SledPark);

        [Test]
        public void The_sled_comes_back_where_it_started_without_a_jump()
        {
            SledCourse course = Course();
            Assert.That(course.At(0f).x, Is.EqualTo(IcePlan.SledPark).Within(0.001f));
            Assert.That(Vector2.Distance(course.At(0f), course.At(course.Length)), Is.LessThan(0.01f));
            for (float d = 0f; d < course.Length; d += 0.1f) Assert.That(Vector2.Distance(course.At(d), course.At(d + 0.1f)), Is.LessThan(0.11f));
            Assert.That(course.HeadsLeft(0f), Is.False);
            Assert.That(course.HeadsLeft(course.Length * 0.5f), Is.True);
        }

        [Test]
        public void The_whole_team_stays_on_the_ice_and_clear_of_the_camp()
        {
            IcePlan plan = IcePlan.Build();
            SledCourse course = Course();
            for (float d = 0f; d < course.Length; d += 0.25f)
            {
                foreach (float side in new[] { -0.4f, 0.5f })
                {
                    Vector2 at = course.At(d) + Vector2.up * side;
                    Assert.That(plan.Terrain[Mathf.FloorToInt(at.x), Mathf.FloorToInt(at.y)], Is.EqualTo(TerrainType.Sand), $"pas de glace en {at}");
                }

                foreach ((Vector2Int foot, int _) in plan.Shacks) Assert.That(Vector2.Distance(course.At(d), foot + Vector2.right * 0.5f), Is.GreaterThan(1.6f));
            }
        }

        private static readonly List<Vector2> Dens = new List<Vector2> { new Vector2(-10f, 0f), new Vector2(10f, 0f) };

        private static FoxRaid Until(FoxRaid.Mood mood)
        {
            var fox = new FoxRaid(Vector2.zero, Dens, 5);
            for (int i = 0; i < 4000 && fox.Current != mood; i++) fox.Step(0.05f, new Vector2(0f, 50f));
            Assert.That(fox.Current, Is.EqualTo(mood));
            return fox;
        }

        [Test]
        public void The_fox_runs_away_from_the_player_with_a_fish()
        {
            FoxRaid fox = Until(FoxRaid.Mood.Watching);
            Assert.That(fox.HasFish, Is.False);
            var player = new Vector2(2f, 0f);   // le pêcheur arrive par la droite
            fox.Step(0.05f, player);
            Assert.That(fox.Current, Is.EqualTo(FoxRaid.Mood.Fleeing));
            Assert.That(fox.HasFish, Is.True);
            fox.Step(0.05f, player);
            Assert.That(fox.FacesLeft, Is.True);
            for (int i = 0; i < 200; i++) fox.Step(0.05f, player);
            Assert.That(fox.Current, Is.EqualTo(FoxRaid.Mood.Hidden));
            Assert.That(fox.Visibility, Is.EqualTo(0f));
        }

        [Test]
        public void The_fox_waits_while_someone_stands_by_the_rack()
        {
            var fox = new FoxRaid(Vector2.zero, Dens, 5);
            for (int i = 0; i < 2000; i++) fox.Step(0.05f, Vector2.one);
            Assert.That(fox.Current, Is.EqualTo(FoxRaid.Mood.Hidden));
        }
    }
}
