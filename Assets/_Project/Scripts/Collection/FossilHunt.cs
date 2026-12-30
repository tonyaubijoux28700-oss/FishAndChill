using System;
using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>Où en est le début de la quête des fossiles.</summary>
    public enum FossilStep
    {
        /// <summary>Le marteau est encore dans la vieille caisse de la maison.</summary>
        Start,
        /// <summary>Marteau en poche : la tempête viendra le lendemain.</summary>
        Hammer,
        /// <summary>La tempête a dégagé un rocher sur la plage de Mahana.</summary>
        RockUncovered,
        /// <summary>Le bloc détaché est dans le sac, à montrer à la scientifique.</summary>
        Stone,
        /// <summary>Elle a donné son pinceau : le bloc est sur son bureau, à dégager.</summary>
        Brush,
        /// <summary>Le premier fossile est dégagé.</summary>
        Cleaned,
    }

    /// <summary>
    /// La quête des fossiles (logique pure, testée) : le marteau de Marco, la tempête du lendemain, le rocher de la plage,
    /// le pinceau de la scientifique, puis les gisements que les orages dégagent là où l'on est, leurs blocs à dégager, et les
    /// fossiles dégagés avec leur nombre de fissures.
    /// </summary>
    public sealed class FossilHunt
    {
        /// <summary>Le premier fossile, en un seul morceau : l'ammonite de la plage de Mahana.</summary>
        public const string FirstFossil = "dactylioceras-commune";

        /// <summary>Zone où tombe la première tempête.</summary>
        public const string FirstZone = "IleMahana";

        private readonly Dictionary<string, int> _cleaned = new Dictionary<string, int>();
        private readonly HashSet<string> _revived = new HashSet<string>();
        private readonly List<string> _deposits = new List<string>();
        private readonly List<string> _stones = new List<string>();

        public event Action Changed;

        public FossilStep Step { get; private set; } = FossilStep.Start;

        /// <summary>Jour de jeu où le marteau a été trouvé (-1 : pas encore).</summary>
        public int HammerDay { get; private set; } = -1;

        /// <summary>Jour de jeu où la tempête a dégagé le rocher (-1 : jamais) : il reste là tant qu'on ne l'a pas frappé.</summary>
        public int RockDay { get; private set; } = -1;

        public bool HasHammer => Step >= FossilStep.Hammer;
        public bool HasBrush => Step >= FossilStep.Brush;

        /// <summary>Morceaux de fossile dégagés (<see cref="PieceKey"/>), et leurs fissures (0 : intact).</summary>
        public IReadOnlyDictionary<string, int> Cleaned => _cleaned;

        /// <summary>Espèces ranimées.</summary>
        public IReadOnlyCollection<string> Revived => _revived;

        /// <summary>
        /// Gisements dégagés par les orages, désignés par le morceau qu'ils renferment (<see cref="PieceKey"/>) : ils attendent
        /// dans leur zone tant qu'on ne les a pas ouverts.
        /// </summary>
        public IReadOnlyList<string> Deposits => _deposits;

        /// <summary>Blocs détachés des gisements, à dégager au laboratoire, du plus ancien au plus récent.</summary>
        public IReadOnlyList<string> Stones => _stones;

        /// <summary>Un orage éclate dans cette zone : il dégage un gisement, s'il y reste un morceau à trouver.</summary>
        public bool RevealDeposit(string zoneId, IEnumerable<PrehistoricSpecies> species)
        {
            string piece = Step == FossilStep.Cleaned ? NextPiece(zoneId, species) : null;
            if (piece == null) return false;
            _deposits.Add(piece);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Ouvre un gisement au marteau : son bloc rejoint le sac.</summary>
        public bool OpenDeposit(string piece)
        {
            if (!_deposits.Remove(piece)) return false;
            _stones.Add(piece);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Un bloc de gisement est entièrement dégagé.</summary>
        public bool CleanStone(string piece, int cracks)
        {
            if (!_stones.Remove(piece)) return false;
            _cleaned[piece] = Math.Max(0, cracks);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Le morceau du prochain gisement de la zone : d'abord ceux d'un fossile déjà commencé. Null s'il n'en reste pas.</summary>
        private string NextPiece(string zoneId, IEnumerable<PrehistoricSpecies> species)
        {
            string best = null;
            int most = -1;
            foreach (PrehistoricSpecies s in species)
            {
                if (s == null || s.ZoneId != zoneId) continue;
                int taken = 0;
                string missing = null;
                for (int i = 1; i <= s.Pieces.Count; i++)
                {
                    string key = PieceKey(s.Id, i, s.Pieces.Count);
                    if (_cleaned.ContainsKey(key) || _stones.Contains(key) || _deposits.Contains(key)) taken++;
                    else missing ??= key;
                }

                if (missing == null || taken <= most) continue;
                most = taken;
                best = missing;
            }

            return best;
        }

        /// <summary>L'espèce et le numéro (à partir de 1) d'un nom de morceau.</summary>
        public static string SpeciesOf(string piece, out int number)
        {
            int mark = piece.IndexOf('#');
            number = mark >= 0 && int.TryParse(piece.Substring(mark + 1), out int n) ? n : 1;
            return mark >= 0 ? piece.Substring(0, mark) : piece;
        }

        /// <summary>Le nom d'un morceau (à partir de 1) : celui de l'espèce si son fossile est d'un seul tenant, sinon « espèce#2 ».</summary>
        public static string PieceKey(string speciesId, int piece, int pieces) => pieces <= 1 ? speciesId : $"{speciesId}#{piece}";

        public bool HasPiece(string speciesId, int piece, int pieces) => _cleaned.ContainsKey(PieceKey(speciesId, piece, pieces));

        /// <summary>Nombre de morceaux dégagés d'une espèce dont le fossile en compte <paramref name="pieces"/>.</summary>
        public int FoundPieces(string speciesId, int pieces)
        {
            int found = 0;
            for (int i = 1; i <= pieces; i++) if (HasPiece(speciesId, i, pieces)) found++;
            return found;
        }

        /// <summary>Range un morceau dégagé. Faux s'il n'existe pas ou si on l'a déjà.</summary>
        public bool AddPiece(string speciesId, int piece, int pieces, int cracks)
        {
            if (piece < 1 || piece > pieces || HasPiece(speciesId, piece, pieces)) return false;
            _cleaned[PieceKey(speciesId, piece, pieces)] = Math.Max(0, cracks);
            Changed?.Invoke();
            return true;
        }

        public bool IsRevived(string speciesId) => _revived.Contains(speciesId);

        /// <summary>Ranime une espèce : il faut tous ses morceaux, et une seule fois.</summary>
        public bool Revive(string speciesId, int pieces)
        {
            if (FoundPieces(speciesId, pieces) < pieces || !_revived.Add(speciesId)) return false;
            Changed?.Invoke();
            return true;
        }

        public bool FindHammer(int day)
        {
            if (Step != FossilStep.Start) return false;
            HammerDay = Math.Max(0, day);
            return Advance(FossilStep.Hammer);
        }

        /// <summary>La première tempête est due : au moins un jour après le marteau, ou dès qu'on a dormi après la visite de l'île (<paramref name="rested"/>), quand on est à Mahana.</summary>
        public bool StormDue(int day, string zoneId, bool rested = false) => Step == FossilStep.Hammer && (rested || day > HammerDay) && zoneId == FirstZone;

        public bool UncoverRock(int day)
        {
            if (Step != FossilStep.Hammer) return false;
            RockDay = Math.Max(0, day);
            return Advance(FossilStep.RockUncovered);
        }

        public bool TakeStone() => Step == FossilStep.RockUncovered && Advance(FossilStep.Stone);
        public bool ReceiveBrush() => Step == FossilStep.Stone && Advance(FossilStep.Brush);

        /// <summary>Le premier fossile est entièrement dégagé.</summary>
        public bool CleanFirst(int cracks)
        {
            if (Step != FossilStep.Brush) return false;
            _cleaned[FirstFossil] = Math.Max(0, cracks);
            return Advance(FossilStep.Cleaned);
        }

        private bool Advance(FossilStep step)
        {
            Step = step;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Chargement d'une partie.</summary>
        public void Restore(int step, int hammerDay, int rockDay, IList<string> fossils, IList<int> cracks, IEnumerable<string> revived = null,
            IEnumerable<string> deposits = null, IEnumerable<string> stones = null)
        {
            Step = Enum.IsDefined(typeof(FossilStep), step) ? (FossilStep)step : FossilStep.Start;
            HammerDay = hammerDay;
            RockDay = rockDay;
            _cleaned.Clear();
            for (int i = 0; fossils != null && i < fossils.Count; i++)
            {
                if (!string.IsNullOrEmpty(fossils[i])) _cleaned[fossils[i]] = cracks != null && i < cracks.Count ? Math.Max(0, cracks[i]) : 0;
            }

            _revived.Clear();
            if (revived != null) _revived.UnionWith(revived);
            _deposits.Clear();
            if (deposits != null) _deposits.AddRange(deposits);
            _stones.Clear();
            if (stones != null) _stones.AddRange(stones);

            Changed?.Invoke();
        }
    }
}
