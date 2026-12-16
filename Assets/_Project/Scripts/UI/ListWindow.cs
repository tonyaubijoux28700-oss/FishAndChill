using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>Une longue liste vue par une fenêtre de quelques lignes (logique pure, testée).</summary>
    public static class ListWindow
    {
        /// <summary>
        /// Première ligne à montrer : la fenêtre ne bouge que si la ligne choisie en sort, et ne dépasse jamais la fin de la liste.
        /// </summary>
        public static int Top(int top, int selected, int visible, int count)
        {
            if (selected < top) top = selected;
            else if (selected >= top + visible) top = selected - visible + 1;
            return Mathf.Clamp(top, 0, Mathf.Max(0, count - visible));
        }
    }
}
