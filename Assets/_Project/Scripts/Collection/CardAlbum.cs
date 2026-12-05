using System;
using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>
    /// L'album de cartes du joueur (logique pure, testée) : combien d'exemplaires de chaque carte, dont combien de
    /// brillants. Les doubles s'empilent, sans autre usage.
    /// </summary>
    public sealed class CardAlbum
    {
        private readonly Dictionary<string, int> _counts = new Dictionary<string, int>();
        private readonly Dictionary<string, int> _shiny = new Dictionary<string, int>();

        public event Action Changed;

        /// <summary>Nombre de cartes différentes possédées.</summary>
        public int DistinctCount => _counts.Count;

        /// <summary>Nombre de cartes différentes possédées en version brillante.</summary>
        public int ShinyDistinctCount => _shiny.Count;

        public IEnumerable<string> Ids => _counts.Keys;

        public int CountOf(string id) => id != null && _counts.TryGetValue(id, out int n) ? n : 0;

        public int ShinyCountOf(string id) => id != null && _shiny.TryGetValue(id, out int n) ? n : 0;

        public bool Has(string id) => CountOf(id) > 0;

        /// <summary>Range une carte ; vrai si c'est la première de cette carte (ou la première brillante).</summary>
        public bool Add(string id, bool shiny)
        {
            if (string.IsNullOrEmpty(id)) return false;
            bool isNew = !Has(id) || (shiny && ShinyCountOf(id) == 0);
            _counts[id] = CountOf(id) + 1;
            if (shiny) _shiny[id] = ShinyCountOf(id) + 1;
            Changed?.Invoke();
            return isNew;
        }

        /// <summary>Chargement d'une partie (les comptes à 0 ou moins sont ignorés).</summary>
        public void Restore(IReadOnlyList<string> ids, IReadOnlyList<int> counts, IReadOnlyList<int> shiny)
        {
            _counts.Clear();
            _shiny.Clear();
            if (ids != null)
            {
                for (int i = 0; i < ids.Count; i++)
                {
                    int count = counts != null && i < counts.Count ? counts[i] : 0;
                    int bright = shiny != null && i < shiny.Count ? Math.Min(shiny[i], count) : 0;
                    if (string.IsNullOrEmpty(ids[i]) || count <= 0) continue;
                    _counts[ids[i]] = count;
                    if (bright > 0) _shiny[ids[i]] = bright;
                }
            }

            Changed?.Invoke();
        }
    }
}
