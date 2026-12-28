using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Coup de pouce pour les espèces longtemps cherchées (logique pure, testée) : chaque lancer où une espèce jamais pêchée
    /// aurait pu mordre (bon leurre, bonne heure, bon temps) mais ne l'a pas fait compte. Après une quinzaine de ces lancers,
    /// elle mord de plus en plus souvent, jusqu'à dix fois plus. Une prise ratée ne remet pas le compte à zéro.
    /// </summary>
    public sealed class SearchPatience
    {
        /// <summary>Lancers sans effet avant que le coup de pouce commence.</summary>
        public const int Start = 15;

        /// <summary>Lancers de plus pour gagner chaque « fois une » supplémentaire.</summary>
        public const int Step = 8;

        public const float MaxFactor = 10f;

        private readonly Dictionary<string, int> _missed = new Dictionary<string, int>();

        public IReadOnlyDictionary<string, int> Counts => _missed;

        public int MissedCasts(string speciesId) => speciesId != null && _missed.TryGetValue(speciesId, out int count) ? count : 0;

        public float Factor(string speciesId) => FactorFor(MissedCasts(speciesId));

        public static float FactorFor(int missed) => Mathf.Clamp(1f + (missed - Start) / (float)Step, 1f, MaxFactor);

        /// <summary>L'espèce aurait pu mordre à ce lancer, et ce n'est pas elle qui est venue.</summary>
        public void Miss(string speciesId)
        {
            if (!string.IsNullOrEmpty(speciesId)) _missed[speciesId] = MissedCasts(speciesId) + 1;
        }

        /// <summary>L'espèce est enfin attrapée : plus besoin de compter.</summary>
        public void Found(string speciesId)
        {
            if (speciesId != null) _missed.Remove(speciesId);
        }

        public void Restore(string speciesId, int missed)
        {
            if (!string.IsNullOrEmpty(speciesId) && missed > 0) _missed[speciesId] = missed;
        }
    }
}
