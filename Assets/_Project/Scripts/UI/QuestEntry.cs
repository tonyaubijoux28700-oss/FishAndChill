using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>Une étape d'une quête : son texte, atteinte ou non (sinon « ??? »), faite ou non.</summary>
    public sealed class QuestStep
    {
        public string Text;
        /// <summary>Le texte sans son compte, et ce compte (<see cref="Max"/> à 0 : rien à compter), pour la barre du panneau de côté.</summary>
        public string Label;
        public int Count;
        public int Max;
        public bool Reached = true;
        public bool Done;
    }

    /// <summary>
    /// Une quête du journal (<see cref="QuestJournal"/>), quelle que soit sa sorte : titre, où elle se passe, une image
    /// (artefact, habitant, poisson demandé), ses étapes, une note (récompense, souvenir), et la rangée des perles de Chiyo.
    /// </summary>
    public sealed class QuestEntry
    {
        public string Title;
        public string Where;
        public Sprite Picture;
        public Color PictureTint = Color.white;
        public readonly List<QuestStep> Steps = new List<QuestStep>();
        public string Note;
        public bool Done;
        public bool Pearls;

        /// <summary>Où aller tout de suite, quand il y a quelque part où aller : un bâtiment, un habitant, ou un lieu.</summary>
        public Story.IntroObjective.Goal Target;
        public string Person;
        public Vector2? Place;

        /// <summary>L'étape à faire maintenant ; null si aucune n'est ouverte.</summary>
        public QuestStep Current => Steps.Find(s => s.Reached && !s.Done);

        public QuestEntry Step(string text, bool done, bool reached = true)
        {
            Steps.Add(new QuestStep { Text = text, Label = text, Done = done, Reached = reached });
            return this;
        }

        /// <summary>Une étape qui se compte : « texte   n / m ».</summary>
        public QuestEntry Counted(string label, int count, int max, bool done, bool reached = true, string after = null)
        {
            Step($"{label}   {count} / {max}{after}", done, reached);
            QuestStep step = Steps[Steps.Count - 1];
            step.Label = label;
            step.Count = count;
            step.Max = max;
            return this;
        }
    }
}
