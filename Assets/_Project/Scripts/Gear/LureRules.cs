using System.Collections.Generic;
using FishAndChill.Collection;

namespace FishAndChill.Gear
{
    /// <summary>
    /// Qui mord à quoi (logique pure, testée). Chaque espèce a ses types de leurres et ses hameçons, d'après la vraie
    /// pêche (colonnes Appats et Hamecons de la table). La règle suit la rareté : les communes mordent à tout ; les peu
    /// communes et les rares exigent un de leurs types de leurre ; les épiques et les légendaires exigent en plus un de
    /// leurs hameçons. Le bon leurre attire aussi l'espèce trois fois plus.
    /// </summary>
    public static class LureRules
    {
        /// <summary>Multiplicateur de fréquence quand le leurre accroché est un de ceux de l'espèce.</summary>
        public const float RightLureBonus = 3f;

        /// <summary>
        /// L'espèce peut-elle mordre avec ce leurre et cet hameçon ? <paramref name="starterBait"/> : l'appât de départ (ver
        /// de terreau, gratuit et illimité) n'attrape que les communes et les peu communes, jamais les rares ni au-dessus.
        /// </summary>
        public static bool Allows(Rarity rarity, LureType lure, HookType hook, IReadOnlyCollection<LureType> lures, IReadOnlyCollection<HookType> hooks, bool starterBait = false)
        {
            if (starterBait && rarity >= Rarity.Rare) return false;
            if (rarity <= Rarity.Common) return true;
            bool lureOk = lures == null || lures.Count == 0 || Contains(lures, lure);
            if (!lureOk) return false;
            if (rarity < Rarity.Epic) return true;
            return hooks == null || hooks.Count == 0 || Contains(hooks, hook);
        }

        /// <summary>L'hameçon ne compte qu'à partir des épiques.</summary>
        public static bool NeedsHook(Rarity rarity) => rarity >= Rarity.Epic;

        private static bool Contains<T>(IReadOnlyCollection<T> list, T value)
        {
            foreach (T item in list)
            {
                if (EqualityComparer<T>.Default.Equals(item, value)) return true;
            }

            return false;
        }

        /// <summary>Mot de la table des espèces → type de leurre (null si inconnu). Accepte les anciens noms d'appâts.</summary>
        public static LureType? ParseLure(string word)
        {
            switch (SpeciesTable.Normalize(word))
            {
                case "naturel": case "ver": case "mie": case "crevette": case "calmar": return LureType.Natural;
                case "cuillere": case "tournante": return LureType.Spinner;
                case "ondulante": return LureType.Spinner;   // ondulantes retirées : rangées avec les cuillères
                case "nageur": case "leurre": return LureType.Minnow;
                case "souple": return LureType.Minnow;      // leurres souples retirés : rangés avec les poissons nageurs
                case "surface": return LureType.Minnow;     // leurres de surface retirés : rangés avec le poisson nageur
                case "jig": case "lumineux": return LureType.Jig;
                case "turlutte": return LureType.Jig;       // turluttes retirées : rangées avec les jigs
                case "traine": return LureType.Troll;
                case "mouche": return LureType.Fly;
                default: return null;
            }
        }

        /// <summary>Mot de la table des espèces → hameçon (null si inconnu).</summary>
        public static HookType? ParseHook(string word)
        {
            switch (SpeciesTable.Normalize(word))
            {
                case "aberdeen": case "simple": return HookType.Aberdeen;
                case "triple": return HookType.Treble;
                case "circulaire": return HookType.Circle;
                case "forge": return HookType.Forged;
                case "texan": case "offset": return HookType.Offset;
                case "mouche": return HookType.Fly;
                default: return null;
            }
        }

        /// <summary>« le poisson nageur », « la cuillère », « l'appât frais » : le nom d'un leurre avec son article.</summary>
        public static string The(string name)
        {
            string low = name.ToLowerInvariant();
            if ("aâeéèêiouhy".IndexOf(low[0]) >= 0) return "l'" + low;
            return (low.StartsWith("cuillère") || low.StartsWith("mouche") ? "la " : "le ") + low;
        }

        /// <summary>« au poisson nageur », « à la cuillère », « à l'appât frais ».</summary>
        public static string To(string name)
        {
            string the = The(name);
            return the.StartsWith("le ") ? "au " + the.Substring(3) : "à " + the;
        }

        public static string Name(HookType type)
        {
            switch (type)
            {
                case HookType.Aberdeen: return "Aberdeen";
                case HookType.Treble: return "triple";
                case HookType.Circle: return "circulaire";
                case HookType.Forged: return "O'Shaughnessy";
                case HookType.Offset: return "texan";
                default: return "à mouche";
            }
        }

        /// <summary>
        /// Ancien appât d'une sauvegarde → appât d'aujourd'hui (mêmes usages) ; identifiant inchangé s'il existe toujours.
        /// </summary>
        public static string ConvertOldBait(string id)
        {
            switch (id)
            {
                case "MieDePain": case "VerDeTerre": return "VerDeTerreau";
                case "Crevette": case "Calmar": case "Asticots": case "LaniereCalmar": return "CrevetteGrise";
                case "LeurreBrillant": case "OndulanteToby": case "OndulanteCrocodile": case "Devon":
                case "PaletteAglia": case "PaletteSaule": return "PaletteColorado";
                case "ShadPalette": case "Finesse": case "Grub": case "Minnow": case "Jerkbait":
                case "Popper": case "Stickbait": case "WalkingTheDog": return "Crankbait";
                case "AppatLumineux": case "Egi": case "TurluttePhospho": case "Pilker": case "CastingJig": return "SlowJig";
                case "PlumeTraine": return "JupeOctopus";
                case "MoucheAdams": case "WoollyBugger": return "StreamerClouser";
                default: return id;
            }
        }
    }
}
