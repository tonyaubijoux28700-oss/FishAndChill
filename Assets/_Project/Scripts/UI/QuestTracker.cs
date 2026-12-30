using System;
using System.Collections.Generic;

namespace FishAndChill.UI
{
    /// <summary>
    /// La quête que le joueur suit (choisie dans <see cref="QuestJournal"/>, affichée sur le côté par <see cref="IntroGuide"/>),
    /// désignée par son titre et sauvegardée. Sans choix, on suit la visite de l'île tant qu'elle est ouverte, puis les légendes
    /// (les morceaux de Tuna), puis la première quête principale en cours. Une quête finie rend la place à celle suivie juste avant. Logique pure, testée.
    /// </summary>
    public static class QuestTracker
    {
        /// <summary>« Ne plus suivre » : aucune quête, pas même celle proposée d'office.</summary>
        private const string Nothing = "-";

        private static string _choice = string.Empty;   // vide : celle proposée d'office
        private static string _before = string.Empty;

        /// <summary>Le joueur a changé de quête suivie (sauvegarde).</summary>
        public static event Action Changed;

        /// <summary>Ce qui part dans la sauvegarde.</summary>
        public static string Saved => _choice;

        /// <summary>Où mène la quête suivie, dehors (épingle de la minimap), ou rien.</summary>
        public static UnityEngine.Vector2? Spot { get; set; }

        /// <summary>Une quête est affichée sur le côté : la minimap ne montre alors que sa destination, pas celle d'une autre quête.</summary>
        public static bool Following { get; set; }

        public static void Load(string saved)
        {
            _choice = saved ?? string.Empty;
            _before = string.Empty;
            Spot = null;
            Following = false;
        }

        /// <summary>Le titre de la quête suivie ; null si aucune.</summary>
        public static string Title(IEnumerable<QuestEntry> main)
        {
            if (_choice == Nothing) return null;
            if (_choice.Length > 0) return _choice;
            string first = null;
            string legends = null;
            foreach (QuestEntry quest in main)
            {
                if (quest.Done || quest.Title == QuestCatalog.Introduction) continue;
                if (quest.Title == Story.IslandVisit.Title) return quest.Title;
                if (quest.Title == LegendQuest.Title) legends = quest.Title;
                if (first == null) first = quest.Title;
            }

            return legends ?? first;
        }

        /// <summary>Suit cette quête, ou cesse de la suivre si c'est déjà elle (<paramref name="current"/> : <see cref="Title"/>).</summary>
        public static void Toggle(string title, string current)
        {
            if (string.IsNullOrEmpty(title)) return;
            bool stop = title == current;
            _before = stop ? string.Empty : _choice;
            _choice = stop ? Nothing : title;
            Changed?.Invoke();
        }

        /// <summary>La quête suivie est finie, ou n'existe plus (commande de la veille) : retour à celle d'avant.</summary>
        public static void Release()
        {
            _choice = _before;
            _before = string.Empty;
            Changed?.Invoke();
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Load(null);
            Changed = null;
        }
    }
}
