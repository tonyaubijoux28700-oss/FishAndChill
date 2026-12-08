namespace FishAndChill.Collection
{
    /// <summary>
    /// Filtres de l'album de cartes : tout, les manquantes, les brillantes, ou une seule rareté. Le nom affiché sur la
    /// pastille et le test d'une carte (selon ses exemplaires et ses brillantes).
    /// </summary>
    public static class CardFilter
    {
        public enum Kind
        {
            All,
            Missing,
            Shiny,
            Common,
            Uncommon,
            Rare,
            Epic,
            Legendary,
        }

        public static readonly Kind[] Order =
        {
            Kind.All, Kind.Missing, Kind.Shiny, Kind.Common, Kind.Uncommon, Kind.Rare, Kind.Epic, Kind.Legendary,
        };

        public static string Label(Kind kind)
        {
            switch (kind)
            {
                case Kind.Missing: return "Manquantes";
                case Kind.Shiny: return "Brillantes";
                case Kind.Common: return "Commun";
                case Kind.Uncommon: return "Peu commun";
                case Kind.Rare: return "Rare";
                case Kind.Epic: return "Épique";
                case Kind.Legendary: return "Légendaire";
                default: return "Tout";
            }
        }

        /// <summary>La rareté que retient un filtre de rareté (null pour Tout, Manquantes, Brillantes).</summary>
        public static CardRarity? RarityOf(Kind kind)
        {
            if (kind < Kind.Common) return null;
            return (CardRarity)(kind - Kind.Common);
        }

        /// <summary>Une carte passe-t-elle le filtre ? Un filtre de rareté ne montre que les cartes déjà obtenues.</summary>
        public static bool Matches(Kind kind, CardRarity rarity, int owned, int shiny)
        {
            switch (kind)
            {
                case Kind.All: return true;
                case Kind.Missing: return owned <= 0;
                case Kind.Shiny: return shiny > 0;
                default: return owned > 0 && rarity == RarityOf(kind);
            }
        }
    }
}
