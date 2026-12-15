namespace FishAndChill.Collection
{
    /// <summary>
    /// Accords des légendes dans les messages (« La Guêpe de mer est ferrée », « Il t'attend ») : celles dont le titre commence par
    /// « La » sont au féminin, les autres au masculin. Logique pure, testée.
    /// </summary>
    public static class LegendGrammar
    {
        public static bool IsFeminine(string title) => title != null && title.StartsWith("La ");

        /// <summary>« ferré » / « ferrée ».</summary>
        public static string Agree(string title, string masculine) => SpeciesGrammar.Agree(masculine, IsFeminine(title));

        /// <summary>« Il » / « Elle », en début de phrase.</summary>
        public static string He(string title) => IsFeminine(title) ? "Elle" : "Il";

        /// <summary>Le titre au milieu d'une phrase : « la Guêpe de mer », « le Naufrageur », « Tuna ».</summary>
        public static string Inside(string title) =>
            title != null && (title.StartsWith("La ") || title.StartsWith("Le ") || title.StartsWith("L'")) ? SpeciesGrammar.Lower(title) : title;

        public static string Agree(this LegendFish legend, string masculine) => Agree(legend.Title, masculine);

        public static string He(this LegendFish legend) => He(legend.Title);

        public static string Inside(this LegendFish legend) => Inside(legend.Title);
    }
}
