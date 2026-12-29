namespace FishAndChill.World
{
    /// <summary>Une baleine en surface, pour la dessiner de près : ce qu'elle fait, où elle en est (0 à 1), sa place et son sens.</summary>
    public readonly struct WhalePose
    {
        /// <summary>Rang dans le troupeau : la même baleine d'une image à l'autre.</summary>
        public readonly int Id;
        public readonly WhaleKind Kind;
        public readonly float Progress;
        public readonly float X;
        public readonly float Y;
        public readonly bool FacingRight;

        public WhalePose(int id, WhaleKind kind, float progress, float x, float y, bool facingRight)
        {
            Id = id;
            Kind = kind;
            Progress = progress;
            X = x;
            Y = y;
            FacingRight = facingRight;
        }
    }
}
