using FishAndChill.Player;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// La pose du pêcheur selon le moment de la pêche : bras levé pour armer le début du lancer, canne tenue pendant le
    /// vol, l'attente et la touche, moulinet tourné pendant le combat (deux images en alternance) et joie après une prise.
    /// </summary>
    public static class FishingPoseRules
    {
        /// <summary>Part du lancer où le bras reste levé (la canne arme puis fouette).</summary>
        public const float CastRaised = 0.22f;

        /// <summary>Durée d'une image de moulinet, en secondes.</summary>
        public const float ReelFrame = 0.12f;

        /// <summary>Joie gardée une fois la carte de prise refermée, en secondes : juste de quoi l'apercevoir.</summary>
        public const float CheerAfterCard = 0.35f;

        public static FishingPose For(FishingState state, float castProgress, float time, bool cheering)
        {
            switch (state)
            {
                case FishingState.Casting:
                    return castProgress < CastRaised ? FishingPose.Cast : FishingPose.Hold;
                case FishingState.Waiting:
                case FishingState.Bite:
                    return FishingPose.Hold;
                case FishingState.Reeling:
                    return ((int)(time / ReelFrame)) % 2 == 0 ? FishingPose.ReelA : FishingPose.ReelB;
                case FishingState.Result:
                case FishingState.BagFull:
                    return cheering ? FishingPose.Cheer : FishingPose.None;
                default:
                    return FishingPose.None;
            }
        }
    }
}
