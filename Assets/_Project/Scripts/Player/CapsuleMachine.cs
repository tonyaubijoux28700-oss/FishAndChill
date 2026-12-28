using System.Collections.Generic;
using FishAndChill.Collection;

namespace FishAndChill.Player
{
    /// <summary>
    /// La machine à capsules de la boutique de vêtements (logique pure, testée) : on tire d'abord une rareté, puis une tenue de
    /// cette rareté. Une tenue déjà à soi devient un ticket ; des tickets s'échangent contre la tenue de son choix.
    /// Seulement des pièces du jeu, et les chances sont affichées sur la machine.
    /// </summary>
    public static class CapsuleMachine
    {
        /// <summary>Prix d'une capsule, en pièces.</summary>
        public const int Price = 1000;

        /// <summary>Chances de chaque rareté, en pour cent, dans l'ordre de <see cref="Rarity"/>.</summary>
        private static readonly int[] Chances = { 38, 28, 18, 11, 5 };

        /// <summary>Tickets demandés pour choisir une tenue de chaque rareté.</summary>
        private static readonly int[] Tickets = { 2, 3, 4, 6, 8 };

        private static readonly string[] Names = { "Commune", "Peu commune", "Rare", "Épique", "Légendaire" };

        public static int Chance(Rarity rarity) => Chances[(int)rarity];

        public static int TicketCost(Rarity rarity) => Tickets[(int)rarity];

        /// <summary>Nom de la rareté d'une tenue.</summary>
        public static string Name(Rarity rarity) => Names[(int)rarity];

        /// <summary>
        /// La tenue tirée, selon deux nombres au hasard entre 0 et 1 : le premier choisit la rareté, le second la tenue.
        /// Une rareté sans aucune tenue est sautée (ses chances vont aux autres). -1 si la liste est vide.
        /// </summary>
        public static int Draw(IReadOnlyList<Rarity> outfits, float rarityRoll, float outfitRoll)
        {
            var byRarity = new List<int>[Chances.Length];
            int total = 0;
            for (int i = 0; i < outfits.Count; i++)
            {
                int rarity = (int)outfits[i];
                if (byRarity[rarity] == null)
                {
                    byRarity[rarity] = new List<int>();
                    total += Chances[rarity];
                }

                byRarity[rarity].Add(i);
            }

            List<int> last = null;
            float left = rarityRoll * total;
            for (int rarity = 0; rarity < byRarity.Length; rarity++)
            {
                if (byRarity[rarity] == null) continue;
                last = byRarity[rarity];
                left -= Chances[rarity];
                if (left < 0f) break;
            }

            if (last == null) return -1;
            int pick = (int)(outfitRoll * last.Count);
            return last[pick < last.Count ? pick : last.Count - 1];
        }
    }
}
