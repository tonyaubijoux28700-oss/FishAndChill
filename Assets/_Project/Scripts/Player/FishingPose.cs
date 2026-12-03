namespace FishAndChill.Player
{
    /// <summary>
    /// Pose du pêcheur pendant la pêche (<see cref="CharacterPainter.Fishing"/>) : la canne tenue devant lui, le bras
    /// levé pour armer le lancer, le moulinet qu'on tourne (deux images, penché en arrière) et la joie d'une prise.
    /// </summary>
    public enum FishingPose
    {
        None,
        Hold,
        Cast,
        ReelA,
        ReelB,
        Cheer,
    }
}
