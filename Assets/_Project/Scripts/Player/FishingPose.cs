namespace FishAndChill.Player
{
    /// <summary>
    /// Pose d'action du pêcheur (<see cref="CharacterPainter.Fishing"/>) : pendant la pêche, la canne tenue devant lui,
    /// le bras levé pour armer le lancer, le moulinet qu'on tourne (deux images, penché en arrière) et la joie d'une
    /// prise ; pour la chasse au trésor, la pelle levée avec sa motte de terre puis enfoncée dans le sol.
    /// </summary>
    public enum FishingPose
    {
        None,
        Hold,
        Cast,
        ReelA,
        ReelB,
        Cheer,
        DigLift,
        DigPush,
    }
}
