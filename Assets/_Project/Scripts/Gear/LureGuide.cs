using System;
using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;

namespace FishAndChill.Gear
{
    /// <summary>
    /// Ce qu'un leurre ou un hameçon apporte (logique pure, testée) : combien d'espèces le demandent, combien manquent encore au joueur, et
    /// les zones où il sert le plus. Affiché par le marchand.
    /// </summary>
    public sealed class LureGuide
    {
        public int Total { get; private set; }

        /// <summary>Parmi elles, celles jamais pêchées.</summary>
        public int Missing { get; private set; }

        /// <summary>Noms des deux zones où le plus d'espèces y mordent, la meilleure d'abord.</summary>
        public IReadOnlyList<string> BestZones { get; private set; }

        public static LureGuide For(Func<FishSpecies, bool> suits, IEnumerable<KeyValuePair<string, IEnumerable<FishSpecies>>> zones, CatchLog log)
        {
            var seen = new HashSet<string>();
            var perZone = new List<KeyValuePair<string, int>>();
            int missing = 0;
            foreach (KeyValuePair<string, IEnumerable<FishSpecies>> zone in zones)
            {
                int here = 0;
                foreach (FishSpecies species in zone.Value)
                {
                    if (species == null || !suits(species)) continue;
                    here++;
                    if (seen.Add(species.Id) && (log == null || !log.IsDiscovered(species.Id))) missing++;
                }

                if (here > 0) perZone.Add(new KeyValuePair<string, int>(zone.Key, here));
            }

            return new LureGuide
            {
                Total = seen.Count,
                Missing = missing,
                BestZones = perZone.OrderByDescending(z => z.Value).Take(2).Select(z => z.Key).ToList(),
            };
        }

        /// <summary>« 27 poissons y mordent, dont 12 à trouver. » (<paramref name="verb"/> : « y mordent », « l'exigent »)</summary>
        public string Text(string verb) => $"{Total} poissons {verb}"
            + (Missing == 0 ? ", et tu les as tous !" : Missing == Total ? ", et tu n'en as aucun." : $", dont {Missing} à trouver.");
    }
}
