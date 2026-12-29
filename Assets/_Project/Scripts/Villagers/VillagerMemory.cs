using System.Collections.Generic;

namespace FishAndChill.Villagers
{
    /// <summary>Les habitants déjà rencontrés (ils se présentent une seule fois). Sauvegardé avec la partie.</summary>
    public static class VillagerMemory
    {
        private static readonly HashSet<string> Met = new HashSet<string>();

        public static bool HasMet(string id) => Met.Contains(id);

        /// <summary>Quelqu'un de plus (ou une étape de quête) : à sauvegarder.</summary>
        public static event System.Action Changed;

        public static void MarkMet(string id)
        {
            if (!string.IsNullOrEmpty(id) && Met.Add(id)) Changed?.Invoke();
        }

        public static List<string> Capture() => new List<string>(Met);

        public static void Load(IEnumerable<string> ids)
        {
            Met.Clear();
            if (ids == null) return;
            foreach (string id in ids) if (!string.IsNullOrEmpty(id)) Met.Add(id);
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Met.Clear();
    }
}
