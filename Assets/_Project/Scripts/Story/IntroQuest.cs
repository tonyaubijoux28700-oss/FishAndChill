using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Gear;
using FishAndChill.Villagers;

namespace FishAndChill.Story
{
    /// <summary>
    /// La quête « Introduction », donnée par le conservateur à la fin de l'arrivée sur Mahana : rapporter
    /// <see cref="Species"/> espèces différentes, acheter le deuxième appât de la boutique (<see cref="SecondBait"/>) avec
    /// l'argent des doublons, puis retourner voir le conservateur, qui lance « Remplir l'aquarium ». Tant qu'elle est en
    /// cours (<see cref="Active"/>), pas de fragment d'artefact au bout de la ligne. Ses étapes sont gardées avec les
    /// habitants rencontrés (<see cref="VillagerMemory"/>), donc dans la sauvegarde.
    /// </summary>
    public static class IntroQuest
    {
        public const int Species = 3;

        private const string Curator = "conservateur";
        private const string BaitFlag = "quete-introduction:appat";
        // « :fin » a servi à une ancienne fin trop précoce (clé donnée tôt) : un autre nom, pour que ces parties reprennent l'intro.
        private const string DoneFlag = "quete-introduction:terminee";

        /// <summary>Donnée (le conservateur rencontré) et pas encore terminée.</summary>
        public static bool Active => VillagerMemory.HasMet(Curator) && !Done;

        public static bool BaitBought => VillagerMemory.HasMet(BaitFlag);
        public static bool Done => VillagerMemory.HasMet(DoneFlag);

        public static void MarkBaitBought() => VillagerMemory.MarkMet(BaitFlag);

        /// <summary>Étape 4 : le mérou paon, un poisson de nuit ; la nuit tombe quand le conservateur en parle.</summary>
        public const string NightFish = "cephalopholis-argus";
        private const string NightFishFlag = "quete-introduction:merou";

        /// <summary>Le conservateur a parlé du mérou paon (son nom apparaît alors dans le carnet).</summary>
        public static bool NightFishAsked => VillagerMemory.HasMet(NightFishFlag);
        public static void MarkNightFishAsked() => VillagerMemory.MarkMet(NightFishFlag);

        /// <summary>
        /// Étape 5 : Mamie Rose. Le conservateur l'envoie la voir (<see cref="GrannyAsked"/>), elle demande un perroquet
        /// commun (<see cref="GrannyVisited"/>), on le lui apporte (<see cref="GrannyServed"/>), puis le conservateur explique
        /// les commandes de tous les jours (<see cref="OrdersExplained"/>). Pendant ce temps, Mamie Rose n'a pas d'autre commande.
        /// </summary>
        public const string Granny = "rose";
        public const string GrannyFish = "scarus-psittacus";
        private const string GrannyAskedFlag = "quete-introduction:rose";
        private const string GrannyVisitedFlag = "quete-introduction:rose-vue";
        private const string GrannyServedFlag = "quete-introduction:rose-servie";
        private const string OrdersFlag = "quete-introduction:commandes";

        public static bool GrannyAsked => VillagerMemory.HasMet(GrannyAskedFlag);
        public static bool GrannyVisited => VillagerMemory.HasMet(GrannyVisitedFlag);
        public static bool GrannyServed => VillagerMemory.HasMet(GrannyServedFlag);
        public static bool OrdersExplained => VillagerMemory.HasMet(OrdersFlag);
        public static void MarkGrannyAsked() => VillagerMemory.MarkMet(GrannyAskedFlag);
        public static void MarkGrannyVisited() => VillagerMemory.MarkMet(GrannyVisitedFlag);
        public static void MarkGrannyServed() => VillagerMemory.MarkMet(GrannyServedFlag);
        public static void MarkOrdersExplained() => VillagerMemory.MarkMet(OrdersFlag);

        /// <summary>Mamie Rose attend son perroquet commun (pas de commande du jour pour elle pendant ce temps).</summary>
        public static bool GrannyWaiting => Active && GrannyAsked && !GrannyServed;

        /// <summary>
        /// Étape 8 : le phare. Le conservateur conseille d'y monter la nuit pour voir les baleines (<see cref="LighthouseAsked"/>) ;
        /// dans la longue-vue Tuna surgit et dévore une baleine (<see cref="LegendSeen"/>), et le conservateur raconte la légende de Tuna
        /// (<see cref="LegendTold"/>).
        /// </summary>
        private const string LighthouseFlag = "quete-introduction:phare";
        private const string LegendSeenFlag = "quete-introduction:ombre";
        private const string LegendToldFlag = "quete-introduction:legende";

        public static bool LighthouseAsked => VillagerMemory.HasMet(LighthouseFlag);
        public static bool LegendSeen => VillagerMemory.HasMet(LegendSeenFlag);
        public static bool LegendTold => VillagerMemory.HasMet(LegendToldFlag);
        public static void MarkLighthouseAsked() => VillagerMemory.MarkMet(LighthouseFlag);
        public static void MarkLegendSeen() => VillagerMemory.MarkMet(LegendSeenFlag);
        public static void MarkLegendTold() => VillagerMemory.MarkMet(LegendToldFlag);

        /// <summary>Tuna doit surgir devant la longue-vue (de nuit seulement).</summary>
        public static bool ShadowDue => Active && LighthouseAsked && !LegendSeen;

        /// <summary>
        /// La première pêche guidée : tant que rien n'a été pêché (sac et aquarium vides), des pensées du pêcheur expliquent
        /// chaque moment (lancer, titillements, touche, jauge), la touche dure plus longtemps et la jauge est plus douce.
        /// </summary>
        private const string FirstCatchFlag = "quete-introduction:premiere-prise";
        public static bool FirstCatchDone => VillagerMemory.HasMet(FirstCatchFlag);
        public static void MarkFirstCatch() => VillagerMemory.MarkMet(FirstCatchFlag);

        /// <summary>
        /// Étape 9, la dernière : le conservateur envoie au laboratoire ; la scientifique raconte ce qu'elle sait de Tuna et
        /// donne la grande quête des légendes (<see cref="UI.LegendQuest"/>), en commençant par l'Idole de corail : l'Introduction est alors terminée (<see cref="Done"/>).
        /// Ensuite, dans l'ordre : le conservateur donne la clé de la maison (<see cref="HouseKeyGiven"/>), le soir tombe, on dort chez soi
        /// (<see cref="Slept"/>), et au matin il confie la première salle à remplir (<see cref="AquariumGiven"/>).
        /// </summary>
        public const string FirstLegend = "tuna";
        private const string HouseKeyFlag = "quete-introduction:maison";
        private const string SleptFlag = "quete-introduction:nuit";
        private const string AquariumFlag = "quete-introduction:cle";   // du temps où la clé et l'aquarium étaient donnés ensemble

        public static bool HouseKeyGiven => VillagerMemory.HasMet(HouseKeyFlag) || AquariumGiven;
        public static void MarkHouseKeyGiven() => VillagerMemory.MarkMet(HouseKeyFlag);

        /// <summary>La première nuit dans son lit.</summary>
        public static bool Slept => VillagerMemory.HasMet(SleptFlag) || AquariumGiven;
        public static void MarkSlept() => VillagerMemory.MarkMet(SleptFlag);

        /// <summary>L'introduction est finie : toute l'île est ouverte.</summary>
        public static bool AquariumGiven => VillagerMemory.HasMet(AquariumFlag);
        public static void MarkAquariumGiven() => VillagerMemory.MarkMet(AquariumFlag);

        private const string FlagPrefix = "quete-introduction:";

        /// <summary>Aquarium assez rempli pour qu'une partie sans étape d'introduction date d'avant elle.</summary>
        public const int OldSaveSpecies = 20;

        /// <summary>
        /// Une partie commencée avant que l'introduction existe : aucune de ses étapes, mais déjà des fragments de légende
        /// (impossibles pendant l'introduction) ou un aquarium bien rempli.
        /// </summary>
        public static bool IsOldSave(System.Collections.Generic.IEnumerable<string> flags, bool legendProgress, int aquariumSpecies)
        {
            if (flags != null)
            {
                foreach (string flag in flags)
                {
                    if (flag != null && flag.StartsWith(FlagPrefix)) return false;
                }
            }

            return legendProgress || aquariumSpecies >= OldSaveSpecies;
        }

        /// <summary>Une ancienne partie saute l'introduction : terminée, clé de la maison donnée.</summary>
        public static void SkipForOldSave()
        {
            foreach (string flag in new[] { BaitFlag, NightFishFlag, GrannyAskedFlag, GrannyVisitedFlag, GrannyServedFlag, OrdersFlag,
                         OrderFlag, RodFlag, ShopFlag, ShelvesFlag, LighthouseFlag, LegendSeenFlag, LegendToldFlag, FirstCatchFlag, DoneFlag, AquariumFlag })
            {
                VillagerMemory.MarkMet(flag);
            }
        }

        /// <summary>La maison reste fermée tant que le conservateur n'en a pas donné la clé.</summary>
        public static bool HouseLocked => VillagerMemory.HasMet(Curator) && !HouseKeyGiven;

        public static bool Guiding(PlayerProgress progress) =>
            Active && !FirstCatchDone && !IntroScene.Playing && progress != null && progress.Bag != null && progress.Aquarium != null
            && progress.Bag.Count == 0 && progress.Aquarium.SpeciesCount == 0;

        /// <summary>L'introduction est en cours, jusqu'à ce que l'aquarium soit confié (le conservateur rencontré).</summary>
        public static bool Running => VillagerMemory.HasMet(Curator) && !AquariumGiven;

        /// <summary>
        /// Étape 6 : la première commande. Mamie Rose offre la besace de son mari, le conservateur explique les « ! », et seule
        /// <see cref="FirstCustomer"/> en a un (<see cref="OrderServed"/>) : un poisson facile, mieux payé que d'habitude.
        /// </summary>
        public const string FirstCustomer = "hinano";
        public const string FirstOrderFish = "mulloidichthys-flavolineatus";
        public const int FirstOrderBonus = 25;
        private const string OrderFlag = "quete-introduction:commande-servie";

        public static bool OrderServed => VillagerMemory.HasMet(OrderFlag) || LighthouseAsked;
        public static void MarkOrderServed() => VillagerMemory.MarkMet(OrderFlag);

        /// <summary>Cet habitant peut-il passer commande (« ! », journal) ? Personne avant que le conservateur l'explique.</summary>
        public static bool OrdersOpen(string villagerId) => AquariumGiven || Done || OrderServed || (OrdersExplained && villagerId == FirstCustomer);

        /// <summary>
        /// Étape 7 : la canne légère, achetée au marchand, puis essayée sur un poisson nerveux (<see cref="RodTried"/>).
        /// </summary>
        public const int LightRod = 1;
        private const string RodFlag = "quete-introduction:canne-essayee";

        public static bool RodTried => VillagerMemory.HasMet(RodFlag) || LighthouseAsked;

        public static bool RodBought(PlayerProgress progress)
        {
            if (progress == null || progress.Gear == null) return false;
            for (int i = LightRod; i < 8; i++) if (progress.Gear.Owns(GearCategory.Rod, i)) return true;
            return false;
        }

        public static int RodPrice(PlayerProgress progress)
        {
            GearLine line = progress != null && progress.GearCatalog != null ? progress.GearCatalog.Line(GearCategory.Rod) : null;
            return line != null && line.At(LightRod) != null ? line.At(LightRod).Price : 0;
        }

        /// <summary>Une prise pendant l'étape de la canne : un nerveux, avec une autre canne que celle en bambou.</summary>
        public static void Caught(FishSpecies species, PlayerProgress progress)
        {
            if (Trying(progress) && species != null && species.FightStyle == FightStyle.Nervous && progress.Gear.Level(GearCategory.Rod) >= LightRod) VillagerMemory.MarkMet(RodFlag);
        }

        private static bool Trying(PlayerProgress progress) => Active && OrderServed && !RodTried && RodBought(progress);

        /// <summary>Le poisson que l'étape en cours demande mord bien plus souvent.</summary>
        public const float WantedFactor = 9f;

        public static float BiteFactor(FishSpecies species, PlayerProgress progress)
        {
            if (!Active || species == null || progress == null) return 1f;
            bool wanted = NightFishAsked && !GrannyAsked ? species.Id == NightFish
                : GrannyVisited && !GrannyServed ? species.Id == GrannyFish
                : OrdersExplained && !OrderServed ? species.Id == FirstOrderFish
                : Trying(progress) && species.FightStyle == FightStyle.Nervous;
            return wanted ? WantedFactor : 1f;
        }

        // ---------- L'île s'ouvre avec l'histoire ----------

        private const string ShopFlag = "quete-introduction:boutique";
        private const string ShelvesFlag = "quete-introduction:vitrines";

        /// <summary>La boutique ouvre quand les trois premières espèces sont rendues.</summary>
        public static bool ShopOpen => !Running || BaitBought || VillagerMemory.HasMet(ShopFlag);
        public static void MarkShopOpen() => VillagerMemory.MarkMet(ShopFlag);

        /// <summary>Le rayon des cannes ouvre après la première commande ; hameçons, sacs et le reste à la fin de l'introduction.</summary>
        public static bool RodsOnSale => !Running || OrderServed;
        public static bool EverythingOnSale => !Running;

        /// <summary>Le marchand annonce une seule fois qu'il a tout déballé.</summary>
        public static bool TakeShelvesNews()
        {
            if (Running || !VillagerMemory.HasMet(OrderFlag) || VillagerMemory.HasMet(ShelvesFlag)) return false;
            VillagerMemory.MarkMet(ShelvesFlag);
            return true;
        }

        public static bool GrannyHomeOpen => !Running || GrannyAsked;
        public static bool LighthouseOpen => !Running || LighthouseAsked;
        public static bool LabOpen => !Running || LegendTold;

        /// <summary>Animalerie, vêtements, cartes et maisons des autres habitants : à la fin de l'introduction.</summary>
        public static bool IslandOpen => !Running;

        /// <summary>L'étape en cours se joue de nuit.</summary>
        public static bool NightStep => Running && IntroHours.IsNightStep(NightFishAsked, GrannyAsked, LighthouseAsked, LegendTold, HouseKeyGiven, Slept);

        /// <summary>Une espèce pas encore pêchée dont le carnet montre quand même le nom.</summary>
        public static bool Named(string speciesId) => speciesId == NightFish && NightFishAsked;
        public static void MarkDone() => VillagerMemory.MarkMet(DoneFlag);

        /// <summary>Le deuxième appât de la vitrine (le leurre de légende n'y est pas).</summary>
        public static Bait SecondBait(PlayerProgress progress)
        {
            BaitCatalog catalog = progress != null ? progress.BaitCatalog : null;
            int seen = 0;
            for (int i = 0; catalog != null && i < catalog.Baits.Count; i++)
            {
                if (catalog.Baits[i] == null || !catalog.Baits[i].ForSale) continue;
                if (++seen == 2) return catalog.Baits[i];
            }

            return null;
        }

        /// <summary>Le nom de cet appât, pour les répliques et le journal.</summary>
        public static string SecondBaitName(PlayerProgress progress)
        {
            Bait bait = SecondBait(progress);
            return bait != null ? bait.DisplayName : "un nouvel appât";
        }
    }
}
