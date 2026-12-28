using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Save;
using FishAndChill.UI;
using NUnit.Framework;
using UnityEditor;

namespace FishAndChill.Tests
{
    /// <summary>Le déroulé : chapitres du voilier, licences et quête « Prendre le large », sur le vrai <c>Voyage.asset</c>.</summary>
    public class VoyageTests
    {
        private static readonly string[] None = new string[0];
        private VoyagePlan _plan;

        [SetUp]
        public void Load() => _plan = AssetDatabase.LoadAssetAtPath<VoyagePlan>("Assets/_Project/Data/Voyage.asset");

        [Test]
        public void Plan_CoversTheTenZones_EachWithItsStampAndBoat()
        {
            Assert.That(_plan.Stages.Count, Is.EqualTo(4));
            Assert.That(_plan.LicenceCount, Is.EqualTo(10));
            var ids = _plan.Stages.SelectMany(s => s.Licences).Select(l => l.Zone.Id).ToList();
            Assert.That(ids.Distinct().Count(), Is.EqualTo(10));
            Assert.That(ids, Is.EquivalentTo(TreasureLore.ZoneIds));
            Assert.That(_plan.Stages.SelectMany(s => s.Licences).All(l => l.Stamp != null), Is.True);
            Assert.That(_plan.Stages.Select(s => s.Boat).Distinct().Count(), Is.EqualTo(4));
            Assert.That(_plan.At(1).Price, Is.Zero);
            Assert.That(_plan.Stages.Select(s => s.Species), Is.Ordered);
            Assert.That(_plan.Stages.Select(s => s.Price), Is.Ordered);
        }

        [Test]
        public void EveryStageHasEnoughSpeciesBeforeIt()
        {
            int available = 0;
            foreach (VoyagePlan.Stage stage in _plan.Stages)
            {
                Assert.That(stage.Species, Is.LessThanOrEqualTo(available), stage.Name);
                available += stage.Licences.Sum(l => l.Zone.Species.Count);
            }
        }

        [Test]
        public void Boat_NeedsTheSpecies_AndALegendOfTheChapterBefore()
        {
            Assert.That(_plan.ReadyFor(2, 15, new[] { "IleMahana" }), Is.True);
            Assert.That(_plan.ReadyFor(2, 14, new[] { "IleMahana" }), Is.False);
            Assert.That(_plan.ReadyFor(2, 40, None), Is.False);
            Assert.That(_plan.ReadyFor(3, 55, new[] { "IleMahana" }), Is.False);
            Assert.That(_plan.ReadyFor(3, 55, new[] { "FleuveAmazone" }), Is.True);
            Assert.That(_plan.ReadyFor(5, 999, new[] { "Banquise" }), Is.False);
        }

        [Test]
        public void Licence_IsPaidOnce_AndOnlyWithEnoughCoins()
        {
            var book = new LicenceBook();
            var wallet = new Wallet();
            wallet.Add(500);
            Assert.That(book.Buy("LacAnnecy", 400, wallet), Is.True);
            Assert.That(wallet.Coins, Is.EqualTo(100));
            Assert.That(book.Buy("LacAnnecy", 50, wallet), Is.False);
            Assert.That(book.Buy("BaieJaponaise", 400, wallet), Is.False);
            Assert.That(wallet.Coins, Is.EqualTo(100));
            Assert.That(book.Count, Is.EqualTo(1));
        }

        [Test]
        public void Boat_NeverGoesBack()
        {
            var book = new LicenceBook();
            Assert.That(book.Chapter, Is.EqualTo(1));
            Assert.That(book.Reach(3), Is.True);
            Assert.That(book.Reach(2), Is.False);
            Assert.That(book.Chapter, Is.EqualTo(3));
        }

        [Test]
        public void OldSave_IsRecognized_AndKeepsTheZonesAlreadyVisited()
        {
            SaveData old = SaveSerializer.FromJson("{\"Version\":1,\"Coins\":12}");
            Assert.That(old.VoyageChapter, Is.Zero);
            Assert.That(old.Licences, Is.Not.Null.And.Empty);
            Assert.That(_plan.FarthestOf(new[] { "IleMahana" }), Is.EqualTo(1));
            Assert.That(_plan.FarthestOf(new[] { "IleMahana", "Banquise", "LacAnnecy" }), Is.EqualTo(4));
        }

        [Test]
        public void Quest_SaysWhatIsMissing_ThenEnds()
        {
            var book = new LicenceBook();
            book.Grant("IleMahana");
            QuestEntry quest = VoyageQuest.Build(_plan, book, 8, new List<string>());
            Assert.That(quest.Done, Is.False);
            Assert.That(quest.Steps[0].Text, Does.Contain("8 / 15"));
            Assert.That(quest.Note, Does.Contain("Île Mahana"));
            Assert.That(quest.Steps.Count(s => !s.Reached), Is.EqualTo(2));

            foreach (VoyagePlan.Licence licence in _plan.Stages.SelectMany(s => s.Licences)) book.Grant(licence.Zone.Id);
            book.Reach(4);
            quest = VoyageQuest.Build(_plan, book, 200, new List<string>());
            Assert.That(quest.Done, Is.True);
            Assert.That(quest.Steps.All(s => s.Done), Is.True);
        }
    }
}
