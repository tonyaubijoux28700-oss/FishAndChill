using FishAndChill.Story;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// Ce qu'affiche le panneau de côté (<see cref="IntroGuide"/>) : l'objectif de l'introduction, ou l'étape en cours de la
    /// quête suivie (<see cref="QuestTracker"/>). Quand <see cref="Stage"/> monte dans la même quête, l'étape est réussie.
    /// </summary>
    public sealed class TrackedObjective
    {
        public string Quest;
        public int Stage;
        public string Title;
        public string Detail;
        public int Count;
        public int Max;
        public IntroObjective.Goal Target;
        /// <summary>L'habitant à aller voir (identifiant), ou un lieu précis.</summary>
        public string Person;
        public Vector2? Place;
        public Sprite Picture;
        public Color Tint = Color.white;
        public bool Intro;
        public bool Finished;

        public static TrackedObjective From(IntroObjective objective) => objective == null ? null : new TrackedObjective
        {
            Quest = QuestCatalog.Introduction,
            Intro = true,
            Stage = objective.Stage,
            Title = objective.Title,
            Detail = objective.Detail,
            Count = objective.Count,
            Max = objective.Max,
            Target = objective.Target,
        };

        public static TrackedObjective From(QuestEntry quest)
        {
            if (quest == null) return null;
            QuestStep step = quest.Current;
            int done = 0;
            foreach (QuestStep s in quest.Steps) if (s.Done) done++;
            return new TrackedObjective
            {
                Quest = quest.Title,
                Stage = done,
                Finished = quest.Done,
                Title = quest.Title,
                // Rien à cocher pour l'instant (la suite se fera d'elle-même) : la note du journal.
                Detail = step != null ? step.Label : quest.Note ?? string.Empty,
                Count = step != null ? step.Count : 0,
                Max = step != null ? step.Max : 0,
                Target = quest.Target,
                Person = quest.Person,
                Place = quest.Place,
                Picture = quest.Picture,
                Tint = quest.PictureTint,
            };
        }

        /// <summary>L'étape montrée vient-elle d'être réussie, vu ce qu'il y a à faire maintenant (null : plus rien) ?</summary>
        public bool AchievedBy(TrackedObjective now)
        {
            if (now == null) return Intro;
            if (now.Quest != Quest) return Intro;
            return now.Finished ? !Finished : now.Stage > Stage;
        }
    }
}
