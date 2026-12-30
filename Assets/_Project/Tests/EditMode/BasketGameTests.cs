using System;
using System.Collections.Generic;
using FishAndChill.Story;
using FishAndChill.Villagers;
using NUnit.Framework;

namespace FishAndChill.Tests
{
    public sealed class BasketGameTests
    {
        private const float Frame = 1f / 60f;

        [SetUp]
        public void Clean() => VillagerMemory.Load(null);

        [TearDown]
        public void Leave() => VillagerMemory.Load(null);

        /// <summary>Joue une partie en courant sous la prochaine capsule, sans regarder les chaussettes ; rend tout ce qui est tombé.</summary>
        private static List<BasketGame.Drop> Run(BasketGame game, float start, float speed = BasketGame.RunSpeed)
        {
            var landed = new List<BasketGame.Drop>();
            float x = start;
            for (int i = 0; i < 60 * 60 && !game.Won && !game.Lost; i++)
            {
                BasketGame.Drop next = null;
                foreach (BasketGame.Drop drop in game.Flying)
                {
                    if (next == null && drop.Kind == BasketGame.Kind.Capsule) next = drop;
                }

                if (next != null && !game.Stunned) x += Math.Clamp(next.X - x, -speed * Frame, speed * Frame);
                landed.AddRange(game.Step(Frame, x));
            }

            return landed;
        }

        [Test]
        public void RunningUnderEachCapsule_AlwaysWins_WithoutASingleMiss()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var game = new BasketGame(5.5f, new Random(seed));
                Run(game, 5.5f);
                Assert.That(game.Won, Is.True, $"tirage {seed}");
                Assert.That(game.Missed, Is.Zero, $"tirage {seed}");
            }
        }

        [Test]
        public void StandingStill_Loses_AfterThreeMisses()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                var game = new BasketGame(5.5f, new Random(seed));
                Run(game, 5.5f, 0f);
                Assert.That(game.Lost, Is.True, $"tirage {seed}");
                Assert.That(game.Missed, Is.EqualTo(BasketGame.MaxMissed));
                Assert.That(game.Step(1f, 5.5f), Is.Empty);
            }
        }

        [Test]
        public void Drops_StayInTheRoom_AndSocksShowUp()
        {
            int junk = 0;
            for (int seed = 0; seed < 100; seed++)
            {
                foreach (BasketGame.Drop drop in Run(new BasketGame(1.5f, new Random(seed)), 1.5f))
                {
                    Assert.That(drop.X, Is.InRange(BasketGame.MinX, BasketGame.MaxX));
                    if (drop.Kind != BasketGame.Kind.Capsule) junk++;
                }
            }

            Assert.That(junk, Is.GreaterThan(50));
        }

        [Test]
        public void ASockOnTheHead_StunsForAWhile_ButCostsNothing()
        {
            for (int seed = 0; seed < 100; seed++)
            {
                var game = new BasketGame(5.5f, new Random(seed));
                while (!game.Won && !game.Lost)
                {
                    float x = game.Flying.Count > 0 ? game.Flying[0].X : 5.5f;
                    foreach (BasketGame.Drop drop in game.Step(Frame, x))
                    {
                        if (drop.Kind == BasketGame.Kind.Capsule) continue;
                        Assert.That(drop.Caught, Is.True);
                        Assert.That(game.Stunned, Is.True);
                        Assert.That(game.Missed, Is.Zero);
                        game.Step(BasketGame.StunSeconds * 0.99f, -10f);
                        Assert.That(game.Stunned, Is.True);
                        game.Step(0.05f, -10f);
                        Assert.That(game.Stunned, Is.False);
                        return;
                    }
                }
            }

            Assert.Fail("aucune chaussette");
        }

        [Test]
        public void TheClothesShop_WaitsForTheTwoOthers()
        {
            Assert.That(IslandVisit.ClothesDue, Is.False);
            IntroQuest.MarkAquariumGiven();
            IslandVisit.MarkPetShopOpen();
            Assert.That(IslandVisit.ClothesDue, Is.False);
            IslandVisit.MarkCardShopOpen();
            Assert.That(IslandVisit.ClothesDue, Is.True);
            IslandVisit.MarkClothesShopOpen();
            Assert.That(IslandVisit.ClothesDue, Is.False);
        }
    }
}
