using System;

namespace FishAndChill.Collection
{
    /// <summary>Les époques des bêtes préhistoriques, de la plus ancienne à la plus récente (frise de la page « Préhistoire »).</summary>
    public static class GeologicTime
    {
        public static readonly string[] Periods =
        {
            "Cambrien", "Ordovicien", "Dévonien", "Carbonifère", "Permien", "Jurassique", "Crétacé", "Éocène", "Miocène",
        };

        /// <summary>Rang de l'époque dans la frise, sans souci des accents ; -1 si elle n'y est pas.</summary>
        public static int IndexOf(string period)
        {
            string key = SpeciesTable.Normalize(period);
            return Array.FindIndex(Periods, p => SpeciesTable.Normalize(p) == key);
        }
    }
}
