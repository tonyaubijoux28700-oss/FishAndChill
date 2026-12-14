using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>Nom et couleur d'une rareté de carte : ceux de l'espèce, plus les légendes et les bêtes préhistoriques.</summary>
    public static class CardRarityExtensions
    {
        private static readonly Color LegendRed = new Color(0.95f, 0.30f, 0.25f);
        private static readonly Color Amber = new Color(1.00f, 0.64f, 0.22f);

        public static string DisplayName(this CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Legend: return "Légende";
                case CardRarity.Prehistoric: return "Préhistorique";
                default: return ((Rarity)(int)rarity).DisplayName();
            }
        }

        public static Color DisplayColor(this CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Legend: return LegendRed;
                case CardRarity.Prehistoric: return Amber;
                default: return ((Rarity)(int)rarity).DisplayColor();
            }
        }
    }
}
