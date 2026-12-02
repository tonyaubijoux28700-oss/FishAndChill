using System;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Le petit aquarium de la maison : vide au départ, il reçoit un oeuf de poisson pêché (<see cref="PlaceEgg"/>), qui
    /// éclot le lendemain matin en un alevin d'une espèce au hasard de la zone de l'oeuf (<see cref="Hatch"/>). Nourri une
    /// fois par jour, l'alevin grandit d'un cran par repas jusqu'à sa taille adulte (<see cref="GrowthStages"/> repas).
    /// Un seul pensionnaire à la fois ; pour l'instant il ne rapporte rien.
    /// </summary>
    public sealed class HomeTank
    {
        /// <summary>Repas qu'il faut à l'alevin pour devenir adulte.</summary>
        public const int GrowthStages = 3;

        /// <summary>Heure où commence un nouveau jour pour l'aquarium (l'oeuf éclot « le lendemain matin »).</summary>
        public const double MorningHour = 6.0;

        /// <summary>L'espèce du pensionnaire (null : pas de poisson).</summary>
        public string SpeciesId { get; private set; }

        /// <summary>La zone de l'oeuf posé sur le sable (null : pas d'oeuf).</summary>
        public string EggZone { get; private set; }

        public int EggDay { get; private set; } = -1;
        public int FedDays { get; private set; }
        public int LastFedDay { get; private set; } = -1;

        public bool HasFish => SpeciesId != null;
        public bool HasEgg => EggZone != null;
        public bool IsEmpty => !HasFish && !HasEgg;

        /// <summary>0 : alevin tout juste éclos ; 1 : adulte.</summary>
        public float Growth => HasFish ? FedDays / (float)GrowthStages : 0f;
        public bool IsFry => HasFish && FedDays == 0;

        public event Action Changed;

        /// <summary>Le jour de l'aquarium : il change à <see cref="MorningHour"/> heures.</summary>
        public static int DayOf(double totalHours) => (int)Math.Floor((totalHours - MorningHour) / 24.0);

        /// <summary>Ce qui peut sortir d'un oeuf : un vrai poisson de la canne, jamais une légende.</summary>
        public static bool Hatchable(CreatureKind kind, CatchMethod method, Rarity rarity) =>
            kind == CreatureKind.Fish && method == CatchMethod.Rod && rarity != Rarity.Legendary;

        /// <summary>Taille du pensionnaire, de l'alevin à peine nourri (0,45) à l'adulte (1).</summary>
        public float SizeFactor => 0.45f + 0.55f * Growth;

        /// <summary>Pose un oeuf (de <paramref name="zoneId"/>) dans l'aquarium vide.</summary>
        public bool PlaceEgg(string zoneId, int day)
        {
            if (!IsEmpty || string.IsNullOrEmpty(zoneId)) return false;
            EggZone = zoneId;
            EggDay = day;
            Changed?.Invoke();
            return true;
        }

        /// <summary>L'oeuf est-il prêt à éclore (un nouveau jour depuis qu'il a été posé) ?</summary>
        public bool ReadyToHatch(int day) => HasEgg && day > EggDay;

        /// <summary>L'oeuf éclot : un alevin de <paramref name="speciesId"/>.</summary>
        public void Hatch(string speciesId)
        {
            if (!HasEgg || string.IsNullOrEmpty(speciesId)) return;
            SpeciesId = speciesId;
            EggZone = null;
            EggDay = -1;
            FedDays = 0;
            LastFedDay = -1;
            Changed?.Invoke();
        }

        /// <summary>A-t-il encore faim aujourd'hui ?</summary>
        public bool Hungry(int day) => HasFish && LastFedDay != day;

        /// <summary>Le repas du jour : il grandit d'un cran (jusqu'à adulte). False s'il a déjà mangé aujourd'hui.</summary>
        public bool Feed(int day)
        {
            if (!Hungry(day)) return false;
            LastFedDay = day;
            FedDays = Math.Min(GrowthStages, FedDays + 1);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Relâche le pensionnaire (ou l'oeuf) : l'aquarium redevient vide.</summary>
        public void Empty()
        {
            SpeciesId = null;
            EggZone = null;
            EggDay = -1;
            FedDays = 0;
            LastFedDay = -1;
            Changed?.Invoke();
        }

        /// <summary>Chargement d'une partie.</summary>
        public void Restore(string speciesId, string eggZone, int eggDay, int fedDays, int lastFedDay)
        {
            SpeciesId = string.IsNullOrEmpty(speciesId) ? null : speciesId;
            EggZone = SpeciesId == null && !string.IsNullOrEmpty(eggZone) ? eggZone : null;
            EggDay = EggZone != null ? eggDay : -1;
            FedDays = SpeciesId != null ? Math.Max(0, Math.Min(GrowthStages, fedDays)) : 0;
            LastFedDay = SpeciesId != null ? lastFedDay : -1;
            Changed?.Invoke();
        }
    }
}
