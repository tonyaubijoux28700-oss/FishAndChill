using System.Linq;
using FishAndChill.Collection;
using FishAndChill.UI;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class LegendQuestTests
    {
        private LegendFish[] _legends;

        private static LegendFish Legend(string id, string title, string artifact)
        {
            var legend = ScriptableObject.CreateInstance<LegendFish>();
            legend.Configure(id, title, null, null, 400f, artifact, 4, 0.1f, null, null, null, null, null);
            return legend;
        }

        [SetUp]
        public void Create() => _legends = new[]
        {
            Legend("tuna", "Tuna", "Idole de corail"), Legend("guepe", "La Guêpe de mer", "Perle de verre"), Legend("kraken", "Kraken", "Corne des marins"),
        };

        [TearDown]
        public void Destroy()
        {
            foreach (LegendFish legend in _legends) Object.DestroyImmediate(legend);
        }

        [Test]
        public void NothingStarted_NoQuest_UnlessTheScientistGaveOne()
        {
            var progress = new LegendProgress();
            Assert.That(LegendQuest.Build(_legends, progress, null), Is.Null);

            QuestEntry quest = LegendQuest.Build(_legends, progress, "tuna");
            Assert.That(quest.Steps.Count, Is.EqualTo(3));
            Assert.That(quest.Steps[0].Text, Does.StartWith("Idole de corail : fragments 0 / 4"));
            Assert.That(quest.Steps.Skip(1).All(s => !s.Reached), Is.True);
        }

        [Test]
        public void EachIdolIsOneStep_BeatenFirst_ThenTheMostAdvanced()
        {
            var progress = new LegendProgress();
            progress.Restore("tuna", 2, 0, LegendState.Collecting);
            progress.Restore("guepe", 4, 4, LegendState.Beaten);
            progress.Restore("kraken", 4, 4, LegendState.Summoned);
            QuestEntry quest = LegendQuest.Build(_legends, progress, "tuna");
            Assert.That(quest.Steps[0].Text, Does.StartWith("La Guêpe de mer, vaincue"));
            Assert.That(quest.Steps[0].Done, Is.True);
            Assert.That(quest.Steps[1].Text, Does.StartWith("Vaincre Kraken"));
            Assert.That(quest.Steps[2].Text, Does.StartWith("Idole de corail : fragments 2 / 4"));
            Assert.That(quest.Where, Does.Contain("1 / 3 vaincue"));
            Assert.That(quest.Done, Is.False);
        }

        [Test]
        public void AllBeaten_FinishesTheQuest()
        {
            var progress = new LegendProgress();
            foreach (LegendFish legend in _legends) progress.Restore(legend.Id, 4, 4, LegendState.Beaten);
            QuestEntry quest = LegendQuest.Build(_legends, progress, "tuna");
            Assert.That(quest.Done, Is.True);
            Assert.That(quest.Steps.All(s => s.Done), Is.True);
        }
    }
}
