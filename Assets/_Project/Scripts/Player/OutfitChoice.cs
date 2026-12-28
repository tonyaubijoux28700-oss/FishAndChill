using System.Collections.Generic;
using FishAndChill.Collection;

namespace FishAndChill.Player
{
    /// <summary>
    /// Faire défiler les tenues devant le miroir (logique pure, testée). Position 0 : ses propres habits ; ensuite les tenues du
    /// catalogue, rangées par rareté. La liste tourne en rond.
    /// </summary>
    public static class OutfitChoice
    {
        /// <summary>Position suivante ou précédente, pour <paramref name="outfits"/> tenues au catalogue.</summary>
        public static int Step(int position, int by, int outfits)
        {
            int count = outfits + 1;
            return ((position + by) % count + count) % count;
        }

        /// <summary>Première tenue de la rareté suivante (<paramref name="direction"/> 1) ou précédente (-1) ; ses habits comptent comme un groupe.</summary>
        public static int JumpRarity(IReadOnlyList<Rarity> rarities, int position, int direction)
        {
            int count = rarities.Count + 1;
            int Group(int at) => at == 0 ? -1 : (int)rarities[at - 1];
            int here = Group(position), found = position;
            for (int i = 1; i < count; i++)
            {
                found = Step(position, i * direction, rarities.Count);
                if (Group(found) != here) break;
            }

            while (found > 0 && Group(found - 1) == Group(found)) found--;
            return found;
        }
    }
}
