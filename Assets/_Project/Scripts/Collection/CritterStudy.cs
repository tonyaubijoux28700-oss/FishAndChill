using System;
using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Les bestioles de l'épuisette rapportées à la Dr Hina Teva (logique pure, testée) : une prime pour chaque espèce
    /// qu'elle n'a pas encore étudiée, une grosse prime par zone complète, et un bocal que les doublons remplissent : plein, il
    /// donne des appâts du labo.
    /// </summary>
    public sealed class CritterStudy
    {
        /// <summary>Prime d'une zone dont toutes les bestioles ont été rapportées.</summary>
        public const int ZoneReward = 250;

        /// <summary>Points pour remplir le bocal.</summary>
        public const int JarSize = 10;

        /// <summary>L'appât du labo (identifiant dans le catalogue) et combien un bocal plein en donne.</summary>
        public const string BaitId = "AppatDuLabo";
        public const int BaitsPerJar = 5;

        /// <summary>Ce qu'une visite a donné.</summary>
        public sealed class Delivery
        {
            public List<CaughtFish> New { get; } = new List<CaughtFish>();
            public List<CaughtFish> Known { get; } = new List<CaughtFish>();

            /// <summary>Points versés au bocal par les doublons.</summary>
            public int Points { get; set; }

            /// <summary>Appâts du labo obtenus (bocaux remplis).</summary>
            public int Baits { get; set; }

            public bool IsEmpty => New.Count == 0 && Known.Count == 0;
        }

        private readonly HashSet<string> _studied = new HashSet<string>();
        private readonly HashSet<string> _zones = new HashSet<string>();

        public event Action Changed;

        public IEnumerable<string> Studied => _studied;
        public IEnumerable<string> RewardedZones => _zones;
        public int Count => _studied.Count;

        /// <summary>Points dans le bocal (toujours sous <see cref="JarSize"/>).</summary>
        public int Jar { get; private set; }

        public bool IsStudied(string speciesId) => speciesId != null && _studied.Contains(speciesId);

        /// <summary>Prime d'une espèce nouvelle pour elle.</summary>
        public static int NewReward(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Uncommon: return 40;
                case Rarity.Rare: return 80;
                case Rarity.Epic: return 160;
                case Rarity.Legendary: return 320;
                default: return 20;
            }
        }

        /// <summary>Ce qu'un doublon verse au bocal : 1, 2, 4, 8, 16 de commune à légendaire.</summary>
        public static int JarPoints(Rarity rarity) => 1 << (int)rarity;

        /// <summary>Y a-t-il des bestioles pour elle dans le sac ?</summary>
        public static bool HasAny(Inventory bag)
        {
            if (bag == null) return false;
            foreach (CaughtFish fish in bag.Fish)
            {
                if (fish.IsCritter) return true;
            }

            return false;
        }

        /// <summary>Elle prend toutes les bestioles du sac : prime pour les nouvelles, points du bocal pour les autres. Poissons et oeufs
        /// restent dans le sac ; c'est à l'appelant de donner les appâts gagnés.</summary>
        public Delivery Deliver(Inventory bag, Wallet wallet)
        {
            var delivery = new Delivery();
            int coins = 0;
            for (int slot = 0; slot < bag.Count;)
            {
                if (!bag.Fish[slot].IsCritter)
                {
                    slot++;
                    continue;
                }

                CaughtFish critter = bag.RemoveAt(slot);
                if (_studied.Add(critter.SpeciesId))
                {
                    delivery.New.Add(critter);
                    coins += NewReward(critter.Species.Rarity);
                }
                else
                {
                    delivery.Known.Add(critter);
                    delivery.Points += JarPoints(critter.Species.Rarity);
                }
            }

            if (delivery.IsEmpty) return delivery;
            Jar += delivery.Points;
            delivery.Baits = Jar / JarSize * BaitsPerJar;
            Jar %= JarSize;
            if (coins > 0) wallet.Add(coins);
            Changed?.Invoke();
            return delivery;
        }

        /// <summary>Combien de ces espèces a-t-elle étudiées ?</summary>
        public int CountOf(IEnumerable<string> speciesIds)
        {
            int count = 0;
            foreach (string id in speciesIds)
            {
                if (IsStudied(id)) count++;
            }

            return count;
        }

        /// <summary>Toutes les bestioles de la zone sont étudiées : verse la prime, une seule fois.</summary>
        public bool ClaimZone(string zoneId, ICollection<string> speciesIds, Wallet wallet)
        {
            if (string.IsNullOrEmpty(zoneId) || _zones.Contains(zoneId) || !PearlNecklace.ZoneComplete(speciesIds, IsStudied)) return false;
            _zones.Add(zoneId);
            wallet.Add(ZoneReward);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Chargement d'une partie.</summary>
        public void Restore(IEnumerable<string> studied, IEnumerable<string> zones, int jar = 0)
        {
            Jar = Math.Max(0, jar) % JarSize;
            _studied.Clear();
            _zones.Clear();
            if (studied != null) _studied.UnionWith(studied);
            if (zones != null) _zones.UnionWith(zones);
            Changed?.Invoke();
        }
    }
}
