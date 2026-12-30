using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// La quête « Visite de l'île », lancée dans le hall juste après « Remplir l'aquarium » : la vendeuse de l'animalerie a
    /// laissé filer trois animaux (<see cref="Fugitives"/>). On les retrouve (<see cref="Found"/>), on les lui ramène, et on en
    /// garde un ; l'animalerie rouvre alors (<see cref="PetShopOpen"/>). La poule avait volé une carte (<see cref="CardGiven"/>) : on
    /// la rapporte à la vendeuse de cartes (<see cref="CardReturned"/>), et son défi gagné (<see cref="CardDuel"/>) ouvre le
    /// magasin de cartes (<see cref="CardShopOpen"/>). Enfin la machine à capsules s'emballe (<see cref="ClothesDue"/>) : dix capsules
    /// rattrapées (<see cref="BasketGame"/>) ouvrent la boutique de vêtements (<see cref="ClothesShopOpen"/>), et une nuit chez soi finit la quête (<see cref="Over"/>). Étapes gardées avec les habitants rencontrés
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
        private const string CardGivenFlag = Prefix + "carte";
        private const string CardReturnedFlag = Prefix + "carte-rapportee";
        private const string CardShopFlag = Prefix + "cartes";
        private const string BoomFlag = Prefix + "boum";
        private const string MachineFlag = Prefix + "machine";
        private const string ClothesShopFlag = Prefix + "vetements";
        private const string RestedFlag = Prefix + "nuit";

        /// <summary>La carte que la poule a dans le bec (<see cref="Collection.CardCatalog.Card.Id"/>) : le Baliste clown.</summary>
        public const string LostCard = "balistoides-conspicillum";

        /// <summary>La vendeuse peut débouler dans le hall : l'aquarium est confié, au matin de la première nuit chez soi, elle n'est pas encore venue.</summary>
        public static bool Due => IntroQuest.AquariumGiven && !Started && !PetShopOpen;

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

        /// <summary>Le joueur a sur lui la carte volée par la poule.</summary>
        public static bool CardGiven => VillagerMemory.HasMet(CardGivenFlag);
        public static void MarkCardGiven() => VillagerMemory.MarkMet(CardGivenFlag);

        /// <summary>Les animaux sont rentrés sans qu'on parle de la carte (partie d'avant cette étape) : la vendeuse nous rattrape.</summary>
        public static bool CardDue => IntroQuest.AquariumGiven && PetShopOpen && !CardGiven && !CardShopOpen;

        /// <summary>La vendeuse de cartes l'a revue : elle attend à sa table de jeu.</summary>
        public static bool CardReturned => VillagerMemory.HasMet(CardReturnedFlag);
        public static void MarkCardReturned() => VillagerMemory.MarkMet(CardReturnedFlag);

        /// <summary>Elle cherche sa carte devant sa boutique fermée.</summary>
        public static bool CardAwaited => CardGiven && !CardReturned && !CardShopOpen;

        /// <summary>Le défi est lancé, pas encore gagné : la porte est ouverte, mais rien n'est à vendre.</summary>
        public static bool Challenged => CardReturned && !CardShopOpen;

        /// <summary>Le défi est gagné (ou la partie avait déjà des cartes) : le magasin de cartes vend ses boosters.</summary>
        public static bool CardShopOpen => VillagerMemory.HasMet(CardShopFlag);
        public static void MarkCardShopOpen() => VillagerMemory.MarkMet(CardShopFlag);

        /// <summary>La machine à capsules est folle : les deux autres boutiques sont ouvertes, pas encore celle de vêtements.</summary>
        public static bool ClothesDue => IntroQuest.AquariumGiven && PetShopOpen && CardShopOpen && !ClothesShopOpen;

        /// <summary>Le joueur a entendu le grand boum, en sortant dehors.</summary>
        public static bool BoomHeard => VillagerMemory.HasMet(BoomFlag);
        public static void MarkBoomHeard() => VillagerMemory.MarkMet(BoomFlag);

        /// <summary>La couturière lui a donné le panier.</summary>
        public static bool MachineSeen => VillagerMemory.HasMet(MachineFlag);
        public static void MarkMachineSeen() => VillagerMemory.MarkMet(MachineFlag);

        /// <summary>La machine est calmée (ou la partie avait déjà des tenues) : la boutique de vêtements est ouverte.</summary>
        public static bool ClothesShopOpen => VillagerMemory.HasMet(ClothesShopFlag);
        public static void MarkClothesShopOpen() => VillagerMemory.MarkMet(ClothesShopFlag);

        private static bool AllOpen => PetShopOpen && CardShopOpen && ClothesShopOpen;

        /// <summary>Les trois boutiques sont ouvertes : il ne reste qu'à rentrer dormir, à n'importe quelle heure.</summary>
        public static bool SleepDue => Started && AllOpen && !Rested;

        /// <summary>La nuit qui finit la visite.</summary>
        public static bool Rested => VillagerMemory.HasMet(RestedFlag);
        public static void MarkRested() => VillagerMemory.MarkMet(RestedFlag);

        /// <summary>Plus rien à faire dans la visite (ou la partie avait déjà les trois boutiques) : l'orage du premier fossile peut venir.</summary>
        public static bool Over => AllOpen && !SleepDue;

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
