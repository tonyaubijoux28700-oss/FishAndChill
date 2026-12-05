using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Emplacements sur une carte de 72×100 px (y compté depuis le haut) : plaque du nom, fenêtre du dessin, plaque des
    /// informations (deux lignes bien lisibles), rangée des pierres de rareté. Partagés par le dessin des cadres et
    /// l'affichage en jeu.
    /// </summary>
    public static class CardLayout
    {
        public const int Width = 72;
        public const int Height = 100;
        public static readonly RectInt Name = new RectInt(6, 5, 60, 12);
        public static readonly RectInt Art = new RectInt(6, 20, 60, 40);
        public static readonly RectInt Info = new RectInt(5, 63, 62, 25);
        public const int GemsY = 93;
    }
}
