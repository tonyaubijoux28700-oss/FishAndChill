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
        /// <summary>Identifiant du milieu naturel (<see cref="Collection.Habitat"/>).</summary>
        public string Habitat;
        /// <summary>Marche ou fouille au fond, au lieu de nager en pleine eau.</summary>
        public bool BottomDweller;
        public string Description;
    }
}
