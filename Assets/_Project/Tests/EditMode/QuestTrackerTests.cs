using System.Collections.Generic;
using FishAndChill.Save;
using FishAndChill.UI;
using NUnit.Framework;
using UnityEngine;

namespace FishAndChill.Tests
{
    public class QuestTrackerTests
    {
        private static List<QuestEntry> Main(bool legendsDone = false) => new List<QuestEntry>
        {
            new QuestEntry { Title = QuestCatalog.Introduction },
            new QuestEntry { Title = "Remplir l'aquarium" },
            new QuestEntry { Title = LegendQuest.Title, Done = legendsDone },
        };

        [SetUp, TearDown]
        public void Clear() => QuestTracker.Load(null);

        [Test]
        public void WithoutChoice_FollowsNothing()
        {
            Assert.That(QuestTracker.Title(Main()), Is.Null);
            Assert.That(QuestTracker.Title(Main(true)), Is.Null);
            Assert.That(QuestTracker.Title(new List<QuestEntry>()), Is.Null);
        }

        [Test]
        public void Toggle_Follows_ThenStops_AndStopIsKept()
        {
            QuestTracker.Toggle("Les perles de Chiyo", QuestTracker.Title(Main()));
            Assert.That(QuestTracker.Title(Main()), Is.EqualTo("Les perles de Chiyo"));
            QuestTracker.Toggle("Les perles de Chiyo", QuestTracker.Title(Main()));
            Assert.That(QuestTracker.Title(Main()), Is.Null);
            QuestTracker.Load(QuestTracker.Saved);
            Assert.That(QuestTracker.Title(Main()), Is.Null);
        }

        [Test]
        public void StoppingTheProposedQuest_FollowsNothing()
        {
            var visit = new List<QuestEntry> { new QuestEntry { Title = Story.IslandVisit.Title } };
            QuestTracker.Toggle(Story.IslandVisit.Title, QuestTracker.Title(visit));
            Assert.That(QuestTracker.Title(visit), Is.Null);
        }

        [Test]
        public void Release_GoesBackToTheQuestBefore_ThenToNothing()
        {
            QuestTracker.Toggle("Les perles de Chiyo", QuestTracker.Title(Main()));
            QuestTracker.Toggle("La commande de Hinano", QuestTracker.Title(Main()));
            QuestTracker.Release();
            Assert.That(QuestTracker.Title(Main()), Is.EqualTo("Les perles de Chiyo"));
            QuestTracker.Release();
            Assert.That(QuestTracker.Title(Main()), Is.Null);
        }

        [Test]
        public void Choice_SurvivesTheSave()
        {
            QuestTracker.Toggle("La lanterne à lucioles", null);
            string json = JsonUtility.ToJson(new SaveData { FollowedQuest = QuestTracker.Saved });
            QuestTracker.Load(JsonUtility.FromJson<SaveData>(json).FollowedQuest);
            Assert.That(QuestTracker.Title(Main()), Is.EqualTo("La lanterne à lucioles"));
        }

        [Test]
        public void Panel_ShowsTheCurrentStep_WithItsCountApart()
        {
            var quest = new QuestEntry { Title = "Q", Note = "La suite viendra." };
            quest.Step("Un", true).Counted("Deux", 3, 10, false).Step("Trois", false, false);
            Assert.That(quest.Steps[1].Text, Is.EqualTo("Deux   3 / 10"));
            TrackedObjective shown = TrackedObjective.From(quest);
            Assert.That((shown.Title, shown.Detail, shown.Count, shown.Max), Is.EqualTo(("Q", "Deux", 3, 10)));

            var waiting = new QuestEntry { Title = "Q", Note = "La suite viendra." };
            waiting.Step("Un", true).Step("Deux", false, false);
            Assert.That(TrackedObjective.From(waiting).Detail, Is.EqualTo("La suite viendra."));
        }

        [Test]
        public void Achieved_OnlyWhenTheSameQuestMovesOn()
        {
            TrackedObjective Quest(string title, int stage, bool done = false) => new TrackedObjective { Quest = title, Stage = stage, Finished = done };
            Assert.That(Quest("Q", 1).AchievedBy(Quest("Q", 2)), Is.True);
            Assert.That(Quest("Q", 1).AchievedBy(Quest("Q", 1)), Is.False);
            Assert.That(Quest("Q", 1).AchievedBy(Quest("Q", 1, true)), Is.True);
            Assert.That(Quest("Q", 1).AchievedBy(Quest("Autre", 5)), Is.False, "on a changé de quête suivie");
            Assert.That(Quest("Q", 1).AchievedBy(null), Is.False, "on ne suit plus rien");
            var intro = new TrackedObjective { Quest = QuestCatalog.Introduction, Intro = true, Stage = 16 };
            Assert.That(intro.AchievedBy(null), Is.True);
            Assert.That(intro.AchievedBy(Quest("Q", 0)), Is.True, "fin de l'introduction");
        }
    }
}
