namespace FishAndChill.Collection
{
    /// <summary>
    /// Un poisson attrapé : son espèce et sa taille. Ou un oeuf de poisson (<see cref="Egg"/>) : il prend une place du sac,
    /// sans espèce, jusqu'à ce qu'on le pose dans le petit aquarium de la maison (<see cref="HomeTank"/>).
    /// </summary>
    public sealed class CaughtFish
    {
        /// <summary>Préfixe de l'identifiant d'un oeuf (sauvegarde) : « oeuf:IleMahana ».</summary>
        public const string EggPrefix = "oeuf:";

        public CaughtFish(FishSpecies species, float sizeCm)
        {
            Species = species;
            SizeCm = sizeCm;
        }

        private CaughtFish(string eggZone)
        {
            EggZone = eggZone ?? string.Empty;
        }

        /// <summary>Un oeuf de poisson pêché dans la zone <paramref name="zoneId"/> (il en donnera une espèce).</summary>
        public static CaughtFish Egg(string zoneId) => new CaughtFish(zoneId);

        public FishSpecies Species { get; }
        public float SizeCm { get; }

        /// <summary>La zone de l'oeuf ; null pour un poisson.</summary>
        public string EggZone { get; }
        public bool IsEgg => EggZone != null;

        /// <summary>Une bestiole prise à l'épuisette : pour la Dr Hina Teva (<see cref="CritterStudy"/>), ni aquarium ni marchand.</summary>
        public bool IsCritter => Species != null && Species.Method == CatchMethod.Net;

        /// <summary>Un vrai poisson, pour l'aquarium ou le marchand (ni oeuf, ni bestiole).</summary>
        public bool IsFish => !IsEgg && !IsCritter;

        /// <summary>Identifiant de l'espèce (pratique pour la logique et les tests) ; « oeuf:zone » pour un oeuf.</summary>
        public string SpeciesId => IsEgg ? EggPrefix + EggZone : Species != null ? Species.Id : string.Empty;

        /// <summary>Prix de revente d'un doublon (un oeuf ne se vend pas).</summary>
        public int SalePrice => Species != null ? Species.BasePrice : 0;
    }
}
