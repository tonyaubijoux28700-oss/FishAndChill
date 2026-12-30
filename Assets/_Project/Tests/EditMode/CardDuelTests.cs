using System;
using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Story;
using FishAndChill.UI;
using FishAndChill.Villagers;
using NUnit.Framework;
using UnityEditor;

namespace FishAndChill.Tests
{
    public sealed class CardDuelTests
    {
        [SetUp]
        public void Clean() => VillagerMemory.Load(null);

        [TearDown]
        public void Leave() => VillagerMemory.Load(null);

        private static CardCatalog Catalog => AssetDatabase.LoadAssetAtPath<CardCatalog>("Assets/_Project/Data/Cartes/Catalogue_Cartes.asset");

        private static List<float> RealSizes()
        {
            var sizes = new List<float>();
            foreach (CardCatalog.Card card in CardSeller.Pool(Catalog, Catalog.Find(IslandVisit.LostCard))) sizes.Add(CardDuelMenu.SizeOf(card));
            return sizes;
        }

        [Test]
        public void LostCard_Exists_AndItsIslandHasPlentyOfCards()
        {
            Assert.That(Catalog.Find(IslandVisit.LostCard), Is.Not.Null);
            Assert.That(RealSizes().Count, Is.GreaterThan(20));
        }

        [Test]
        public void Draw_NeverPutsCloseSizesTogether_NorTheSameCardTwiceInARow()
        {
            List<float> sizes = RealSizes();
            int bigger = 0, total = 0;
            for (int seed = 0; seed < 60; seed++)
            {
                var duel = new CardDuel(sizes, new Random(seed));
                for (int i = 0; i < 40; i++, total++)
                {
                    float a = sizes[duel.Known], b = sizes[duel.Hidden];
                    Assert.That(Math.Max(a, b) / Math.Min(a, b), Is.GreaterThanOrEqualTo(CardDuel.MinRatio - 0.001f));
                    if (b > a) bigger++;
                    int hidden = duel.Hidden, known = duel.Known;
                    duel.Next();
                    Assert.That(duel.Known, Is.EqualTo(hidden));
                    Assert.That(duel.Hidden, Is.Not.EqualTo(hidden).And.Not.EqualTo(known));
                }
            }

            // Aucune des deux réponses ne gagne à tous les coups.
            Assert.That(bigger / (float)total, Is.InRange(0.35f, 0.65f));
        }

        [Test]
        public void ThreeRightAnswersInARow_Win_AndAMistakeStartsAgain()
        {
            var sizes = new List<float> { 10f, 50f, 200f };
            var duel = new CardDuel(sizes, new Random(4));
            bool Truth() => sizes[duel.Hidden] > sizes[duel.Known];
            Assert.That(duel.Answer(Truth()), Is.True);
            duel.Next();
            Assert.That(duel.Answer(Truth()), Is.True);
            Assert.That((duel.Streak, duel.Won), Is.EqualTo((2, false)));
            duel.Next();
            Assert.That(duel.Answer(!Truth()), Is.False);
            Assert.That(duel.Streak, Is.Zero);
            for (int i = 0; i < CardDuel.Goal; i++)
            {
                Assert.That(duel.Won, Is.False);
                duel.Next();
                duel.Answer(Truth());
            }

            Assert.That(duel.Won, Is.True);
        }

        [Test]
        public void SameSizesOnly_IsRefused() => Assert.Throws<ArgumentException>(() => new CardDuel(new List<float> { 20f, 21f }, new Random(1)));

        [Test]
        public void Card_IsGiven_ThenReturned_ThenTheShopOpens()
        {
            IntroQuest.MarkAquariumGiven();
            IslandVisit.MarkStarted();
            foreach (string pet in IslandVisit.Fugitives) IslandVisit.MarkFound(pet);
            Assert.That(IslandVisit.CardDue, Is.False);
            IslandVisit.MarkPetShopOpen();
            Assert.That(IslandVisit.CardDue, Is.True);
            IslandVisit.MarkCardGiven();
            Assert.That((IslandVisit.CardDue, IslandVisit.CardAwaited, IslandVisit.Challenged), Is.EqualTo((false, true, false)));
            IslandVisit.MarkCardReturned();
            Assert.That((IslandVisit.CardAwaited, IslandVisit.Challenged), Is.EqualTo((false, true)));
            VillagerMemory.Load(VillagerMemory.Capture());
            IslandVisit.MarkCardShopOpen();
            Assert.That((IslandVisit.Challenged, IslandVisit.CardShopOpen), Is.EqualTo((false, true)));
        }

        [Test]
        public void SaveWithCards_SkipsTheStolenCard()
        {
            IntroQuest.MarkAquariumGiven();
            IslandVisit.MarkCardShopOpen();
            IslandVisit.MarkPetShopOpen();
            Assert.That(IslandVisit.CardDue || IslandVisit.CardAwaited || IslandVisit.Challenged, Is.False);
        }
    }
}
