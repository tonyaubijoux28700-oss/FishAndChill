namespace FishAndChill.Collection
{
    /// <summary>Une ligne de la table des espèces préhistoriques (<see cref="PrehistoricTable"/>).</summary>
    public sealed class PrehistoricRow
    {
        public string Id;
        public string Name;
        public string ScientificName;
        public string Zone;
        public string Period;
        public int AgeMillionYears;
        public float MinSizeCm;
        public float MaxSizeCm;
        public int Pieces;
        public bool Feminine;
        public Diet Taste;
        public string Description;
    }
}
