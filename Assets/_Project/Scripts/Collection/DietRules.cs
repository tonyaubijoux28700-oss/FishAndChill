using System;

namespace FishAndChill.Collection
{
    /// <summary>Les goûts des petits préhistoriques (logique pure, testée).</summary>
    public static class DietRules
    {
        public const float SmallCm = 20f;
        public const float BigCm = 50f;

        /// <summary>Cette prise est-elle son plat préféré ?</summary>
        public static bool Likes(Diet diet, bool critter, float sizeCm, Rarity rarity)
        {
            if (diet == Diet.Critters) return critter;
            if (critter) return false;
            switch (diet)
            {
                case Diet.SmallFish: return sizeCm < SmallCm;
                case Diet.MediumFish: return sizeCm >= SmallCm && sizeCm < BigCm;
                case Diet.BigFish: return sizeCm >= BigCm;
                case Diet.RareFish: return rarity >= Rarity.Rare;
                default: return false;
            }
        }

        /// <summary>« les petits poissons (moins de 20 cm) ».</summary>
        public static string Text(Diet diet)
        {
            switch (diet)
            {
                case Diet.SmallFish: return $"les petits poissons (moins de {SmallCm:0} cm)";
                case Diet.MediumFish: return $"les poissons de {SmallCm:0} à {BigCm:0} cm";
                case Diet.BigFish: return $"les gros poissons ({BigCm:0} cm et plus)";
                case Diet.RareFish: return "les poissons rares";
                default: return "les petites bêtes de l'épuisette";
            }
        }

        /// <summary>Lit la colonne « Gout » de la table : petit, moyen, gros, rare ou bestioles.</summary>
        public static Diet Parse(string text)
        {
            switch (SpeciesTable.Normalize(text))
            {
                case "petit": return Diet.SmallFish;
                case "moyen": return Diet.MediumFish;
                case "gros": return Diet.BigFish;
                case "rare": return Diet.RareFish;
                case "bestioles": return Diet.Critters;
                default: throw new FormatException($"goût « {text} » inconnu (petit, moyen, gros, rare, bestioles)");
            }
        }
    }
}
