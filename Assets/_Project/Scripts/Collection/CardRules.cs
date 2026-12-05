using System;
using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Règles des boosters du magasin de cartes (logique pure, testée) : prix, nombre de cartes, chances de chaque
    /// rareté, chance d'une carte brillante, et tirage d'une carte parmi celles d'une rareté.
    /// </summary>
    public static class CardRules
    {
        public const int BoosterPrice = 25;
        public const int CardsPerBooster = 3;
        public const double ShinyChance = 0.05;

        /// <summary>Chance de chaque rareté, dans l'ordre de <see cref="CardRarity"/> (somme : 1).</summary>
        public static readonly double[] RarityChances = { 0.50, 0.27, 0.14, 0.065, 0.022, 0.003 };

        /// <summary>La rareté d'une carte pour un tirage uniforme dans [0, 1[.</summary>
        public static CardRarity RollRarity(double roll)
        {
            double sum = 0.0;
            for (int i = 0; i < RarityChances.Length; i++)
            {
                sum += RarityChances[i];
                if (roll < sum) return (CardRarity)i;
            }

            return CardRarity.Legend;
        }

        public static bool RollShiny(double roll) => roll < ShinyChance;

        /// <summary>
        /// Tire une carte : sa rareté, puis une carte au hasard parmi celles de cette rareté. S'il n'y en a aucune de cette
        /// rareté, la rareté la plus proche en dessous (puis au-dessus). -1 si la liste est vide.
        /// </summary>
        public static int Draw(Random random, IReadOnlyList<CardRarity> cards)
        {
            if (cards == null || cards.Count == 0) return -1;
            int wanted = (int)RollRarity(random.NextDouble());
            for (int step = 0; step < 12; step++)
            {
                int rarity = step <= wanted ? wanted - step : step;
                var pool = new List<int>();
                for (int i = 0; i < cards.Count; i++)
                {
                    if ((int)cards[i] == rarity) pool.Add(i);
                }

                if (pool.Count > 0) return pool[random.Next(pool.Count)];
            }

            return random.Next(cards.Count);
        }

        /// <summary>La rareté d'une carte d'espèce : celle de l'espèce.</summary>
        public static CardRarity Of(Rarity rarity) => (CardRarity)(int)rarity;
    }
}
