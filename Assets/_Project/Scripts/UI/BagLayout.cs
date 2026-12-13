using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// Où se posent les poissons dans le sac ouvert selon son nombre de places (logique pure, testée) : deux rangées, des
    /// poissons plus gros quand il y a peu de places. Positions en unités d'interface, depuis le centre du sac.
    /// </summary>
    public static class BagLayout
    {
        public const float Width = 880f;
        public const float Height = 592f;

        /// <summary>Largeur utile, une fois les bords du sac enlevés.</summary>
        private const float Inside = 788f;
        private const float RowStep = 250f;

        public static int Columns(int places) => places <= 4 ? 2 : places <= 6 ? 3 : Mathf.CeilToInt(places / 2f);

        /// <summary>Place réservée à un poisson et son étiquette.</summary>
        public static Vector2 Cell(int places) => new Vector2(Inside / Columns(places), RowStep);

        /// <summary>Centre de la place ; une rangée incomplète est centrée.</summary>
        public static Vector2 Center(int index, int places)
        {
            int columns = Columns(places), row = index / columns;
            int inRow = Mathf.Min(columns, places - row * columns);
            return new Vector2((index % columns - (inRow - 1) * 0.5f) * Cell(places).x, RowStep * (0.5f - row));
        }
    }
}
