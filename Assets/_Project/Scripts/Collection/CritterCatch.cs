namespace FishAndChill.Collection
{
    /// <summary>Une bestiole qui vient d'être prise à l'épuisette, et tout ce que sa carte doit dire.</summary>
    public sealed class CritterCatch
    {
        public CritterCatch(CaughtFish critter, bool isNew, float beatenRecord, int found, int total, string pearl, bool studied)
        {
            Critter = critter;
            IsNew = isNew;
            BeatenRecord = beatenRecord;
            Found = found;
            Total = total;
            Pearl = pearl;
            Studied = studied;
        }

        public CaughtFish Critter { get; }

        /// <summary>Toute première prise de l'espèce.</summary>
        public bool IsNew { get; }

        /// <summary>Ancien record battu (0 : pas de record).</summary>
        public float BeatenRecord { get; }

        /// <summary>Bestioles de la zone au carnet, sur <see cref="Total"/>.</summary>
        public int Found { get; }
        public int Total { get; }

        /// <summary>La perle trouvée au fond du filet (null : aucune).</summary>
        public string Pearl { get; }

        /// <summary>La Dr Hina Teva a-t-elle déjà étudié l'espèce ?</summary>
        public bool Studied { get; }
    }
}
