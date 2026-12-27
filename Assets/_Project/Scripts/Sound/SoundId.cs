namespace FishAndChill.Sound
{
    /// <summary>Les bruitages courts du jeu. Ajouter les nouveaux à la fin : l'ordre est enregistré dans la banque.</summary>
    public enum SoundId
    {
        Splash,
        Nibble,
        Bite,
        QteHit,
        QteMiss,
        Catch,
        RareCatch,
        Fail,
        Coins,
        DoorOpen,
        DoorClose,
        MenuOpen,
        MenuClose,
        MenuMove,
        MenuConfirm,
        StepSand,
        StepGrass,
        StepSnow,
        StepStone,
        StepWood,
        NetDip,
        NetBag,
        PackOpen,
        CardDeal,
        CardFlip,

        /// <summary>Une syllabe d'un habitant qui parle.</summary>
        Speech,

        /// <summary>Fouille : coup de marteau.</summary>
        FossilHammer,

        /// <summary>Fouille : passage du pinceau.</summary>
        FossilBrush,

        /// <summary>Fouille : le fossile se fend.</summary>
        FossilCrack,
        Thunder,

        /// <summary>Voyage : la toile claque au départ.</summary>
        SailFlap,

        /// <summary>Voyage : la coque touche le ponton.</summary>
        BoatDock,

        /// <summary>Voyage : le bois de la coque grince.</summary>
        HullCreak,
    }
}
