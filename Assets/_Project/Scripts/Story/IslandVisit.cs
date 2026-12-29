using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// La quête « Visite de l'île », lancée dans le hall juste après « Remplir l'aquarium » : la vendeuse de l'animalerie a
    /// laissé filer trois animaux (<see cref="Fugitives"/>). On les retrouve (<see cref="Found"/>), on les lui ramène, et on en
    /// garde un ; l'animalerie rouvre alors (<see cref="PetShopOpen"/>). Étapes gardées avec les habitants rencontrés
    /// (<see cref="VillagerMemory"/>), donc dans la sauvegarde. Logique pure, testée.
    /// </summary>
    public static class IslandVisit
    {
        public const string Title = "Visite de l'île";

        /// <summary>Les identifiants des trois animaux (<see cref="Pets.PetDefinition.Id"/>).</summary>
        public static readonly string[] Fugitives = { "chat", "poule", "tortue" };

        /// <summary>Ce qu'on raconte de chacun, tant qu'il court : dans le journal, et par la vendeuse.</summary>
        private static readonly string[] Hints =
        {
            "On a vu un tonneau se promener tout seul devant la boutique du port.",
            "La girouette de Mamie Rose glousse depuis ce matin.",
            "Sur la plage du phare, un rocher change de place dès qu'on lui tourne le dos.",
        };

        private const string Prefix = "visite-ile:";
        private const string StartedFlag = Prefix + "lancee";
        private const string PetShopFlag = Prefix + "animalerie";

        /// <summary>La vendeuse peut débouler dans le hall : la clé et l'aquarium sont donnés, elle n'est pas encore venue.</summary>
        public static bool Due => IntroQuest.KeyGiven && !Started && !PetShopOpen;

        public static bool Started => VillagerMemory.HasMet(StartedFlag);
        public static void MarkStarted() => VillagerMemory.MarkMet(StartedFlag);

        /// <summary>Les animaux sont dans la nature, ou derrière le joueur, mais pas encore rendus.</summary>
        public static bool Hunting => Started && !PetShopOpen;

        public static bool Found(string pet) => VillagerMemory.HasMet(Prefix + pet);
        public static void MarkFound(string pet) => VillagerMemory.MarkMet(Prefix + pet);

        public static int FoundCount
        {
            get
            {
                int count = 0;
                foreach (string pet in Fugitives) if (Found(pet)) count++;
                return count;
            }
        }

        public static bool AllFound => FoundCount == Fugitives.Length;

        /// <summary>Un animal est adopté, les autres sont rentrés : l'animalerie est ouverte.</summary>
        public static bool PetShopOpen => VillagerMemory.HasMet(PetShopFlag);
        public static void MarkPetShopOpen() => VillagerMemory.MarkMet(PetShopFlag);

        /// <summary>Les indices des animaux qui manquent encore, l'un après l'autre.</summary>
        public static string HintsLeft()
        {
            string text = string.Empty;
            for (int i = 0; i < Fugitives.Length; i++)
            {
                if (!Found(Fugitives[i])) text += (text.Length > 0 ? " " : string.Empty) + Hints[i];
            }

            return text;
        }

        public static string FirstHint()
        {
            for (int i = 0; i < Fugitives.Length; i++) if (!Found(Fugitives[i])) return Hints[i];
            return null;
        }
    }
}
