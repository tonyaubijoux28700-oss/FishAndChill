using System;
using System.Collections.Generic;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Règles des boosters du magasin de cartes (logique pure, testée) : les trois sortes de boosters (prix, chances de
    /// chaque rareté, chance d'une carte brillante), et le tirage d'une carte parmi celles d'une rareté.
    /// </summary>
    public static class CardRules
    {
        public const int CardsPerBooster = 3;

        /// <summary>Une sorte de booster : plus il est cher, plus les cartes rares sortent souvent.</summary>
        public sealed class Booster
        {
            public readonly string Name;
            public readonly int Price;
            /// <summary>Chance de chaque rareté, dans l'ordre de <see cref="CardRarity"/> (somme : 1).</summary>
            public readonly double[] Chances;
            public readonly double ShinyChance;

            public Booster(string name, int price, double[] chances, double shinyChance)
            {
                Name = name;
                Price = price;
                Chances = chances;
                ShinyChance = shinyChance;
            }

            /// <summary>Chance qu'une carte soit Rare ou mieux (bêtes préhistoriques à part).</summary>
            public double RareOrBetter => Chances[2] + Chances[3] + Chances[4] + Chances[5];
        }

        public static readonly Booster[] Boosters =
        {
            new Booster("Booster du lagon", 25, new[] { 0.50, 0.26, 0.13, 0.065, 0.022, 0.003, 0.02 }, 0.05),
            new Booster("Booster des profondeurs", 150, new[] { 0.13, 0.28, 0.30, 0.16, 0.06, 0.01, 0.06 }, 0.08),
            new Booster("Booster des abysses", 600, new[] { 0.00, 0.06, 0.26, 0.32, 0.19, 0.05, 0.12 }, 0.12),
        };

        /// <summary>Le booster de base (le moins cher).</summary>
        public static Booster Basic => Boosters[0];

        public static Booster BoosterAt(int index) => Boosters[Math.Max(0, Math.Min(Boosters.Length - 1, index))];

        /// <summary>La rareté d'une carte pour un tirage uniforme dans [0, 1[ (chances du booster de base par défaut).</summary>
        public static CardRarity RollRarity(double roll, IReadOnlyList<double> chances = null)
        {
            chances = chances ?? Basic.Chances;
            double sum = 0.0;
            for (int i = 0; i < chances.Count; i++)
            {
                sum += chances[i];
                if (roll < sum) return (CardRarity)i;
            }

            return (CardRarity)(chances.Count - 1);
        }

        public static bool RollShiny(double roll, Booster booster = null) => roll < (booster ?? Basic).ShinyChance;

        /// <summary>
        /// Tire une carte : sa rareté, puis une carte au hasard parmi celles de cette rareté. S'il n'y en a aucune de cette
        /// rareté, la rareté la plus proche en dessous (puis au-dessus). -1 si la liste est vide.
        /// </summary>
        public static int Draw(Random random, IReadOnlyList<CardRarity> cards, IReadOnlyList<double> chances = null)
        {
            if (cards == null || cards.Count == 0) return -1;
            int wanted = (int)RollRarity(random.NextDouble(), chances);
            for (int step = 0; step < 14; step++)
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
