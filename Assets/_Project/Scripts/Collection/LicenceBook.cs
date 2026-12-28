using System;
using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Le carnet de licences (logique pure, testée) : les zones où l'on a le droit de pêcher, et le chapitre atteint par le
    /// voilier (1 : le lagon). Une licence est valable pour toujours, et le voilier ne revient jamais en arrière.
    /// </summary>
    public sealed class LicenceBook
    {
        private readonly HashSet<string> _zones = new HashSet<string>();

        public event Action Changed;

        /// <summary>Chapitre atteint par le voilier ; 0 seulement pour une ancienne sauvegarde, le temps de la reprendre.</summary>
        public int Chapter { get; private set; } = 1;

        public IEnumerable<string> Zones => _zones;
        public int Count => _zones.Count;

        public bool Has(string zoneId) => zoneId != null && _zones.Contains(zoneId);

        /// <summary>Donne une licence, sans la payer ; faux si on l'a déjà.</summary>
        public bool Grant(string zoneId)
        {
            if (string.IsNullOrEmpty(zoneId) || !_zones.Add(zoneId)) return false;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Achète une licence ; faux si on l'a déjà ou s'il manque des pièces.</summary>
        public bool Buy(string zoneId, int price, Wallet wallet)
        {
            if (string.IsNullOrEmpty(zoneId) || Has(zoneId) || !wallet.TrySpend(price)) return false;
            return Grant(zoneId);
        }

        /// <summary>Le voilier est réparé : il atteint ce chapitre (jamais en arrière).</summary>
        public bool Reach(int chapter)
        {
            if (chapter <= Chapter) return false;
            Chapter = chapter;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Chargement d'une partie.</summary>
        public void Restore(IEnumerable<string> zones, int chapter)
        {
            _zones.Clear();
            if (zones != null)
            {
                foreach (string zone in zones)
                {
                    if (!string.IsNullOrEmpty(zone)) _zones.Add(zone);
                }
            }

            Chapter = Math.Max(0, chapter);
            Changed?.Invoke();
        }
    }
}
