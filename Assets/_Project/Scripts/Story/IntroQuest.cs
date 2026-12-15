using FishAndChill.Collection;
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

        /// <summary>Étape 4 : le mérou paon, un poisson de nuit ; le conservateur renvoie au carnet sans dire quand le pêcher.</summary>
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
        /// Étape 6 : le phare. Le conservateur conseille d'y monter la nuit pour voir les baleines (<see cref="LighthouseAsked"/>) ;
        /// dans la longue-vue passe une ombre immense (<see cref="LegendSeen"/>), et le conservateur raconte la légende de Tuna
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

        /// <summary>L'ombre de la légende doit passer dans la longue-vue (de nuit seulement).</summary>
        public static bool ShadowDue => Active && LighthouseAsked && !LegendSeen;

        /// <summary>
        /// La première pêche guidée : tant que rien n'a été pêché (sac et aquarium vides), des pensées du pêcheur expliquent
        /// chaque moment (lancer, titillements, touche, jauge), la touche dure plus longtemps et la jauge est plus douce.
        /// </summary>
        private const string FirstCatchFlag = "quete-introduction:premiere-prise";
        public static bool FirstCatchDone => VillagerMemory.HasMet(FirstCatchFlag);
        public static void MarkFirstCatch() => VillagerMemory.MarkMet(FirstCatchFlag);

        /// <summary>
        /// Étape 7, la dernière : le conservateur envoie au laboratoire ; la scientifique raconte ce qu'elle sait de Tuna et
        /// donne la grande quête des légendes (<see cref="UI.LegendQuest"/>), en commençant par l'Idole de corail : l'Introduction est alors terminée (<see cref="Done"/>).
        /// Ensuite le conservateur donne la clé de la maison et la première salle à remplir (<see cref="KeyGiven"/>).
        /// </summary>
        public const string FirstLegend = "tuna";
        private const string KeyFlag = "quete-introduction:cle";
        public static bool KeyGiven => VillagerMemory.HasMet(KeyFlag);
        public static void MarkKeyGiven() => VillagerMemory.MarkMet(KeyFlag);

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
                         LighthouseFlag, LegendSeenFlag, LegendToldFlag, FirstCatchFlag, DoneFlag, KeyFlag })
            {
                VillagerMemory.MarkMet(flag);
            }
        }

        /// <summary>La maison reste fermée tant que le conservateur n'en a pas donné la clé.</summary>
        public static bool HouseLocked => VillagerMemory.HasMet(Curator) && !KeyGiven;

        public static bool Guiding(PlayerProgress progress) =>
            Active && !FirstCatchDone && !IntroScene.Playing && progress != null && progress.Bag != null && progress.Aquarium != null
            && progress.Bag.Count == 0 && progress.Aquarium.SpeciesCount == 0;

        /// <summary>Où aller pour l'étape en cours (repère doré de la minimap).</summary>
        public enum Goal { None, Curator, Shop, Granny, Lighthouse, Lab }

        /// <summary>
        /// La destination de l'étape en cours. Pour une étape de pêche, rien tant que le bon poisson n'est pas dans le sac
        /// (on peut pêcher partout) ; ensuite, celui à qui l'apporter. <paramref name="shown"/> : espèces exposées.
        /// </summary>
        public static Goal CurrentGoal(PlayerProgress progress, int shown)
        {
            if (Done && HouseLocked) return Goal.Curator;   // la clé de la maison et la première salle
            if (!Active || progress == null || progress.Bag == null || progress.Aquarium == null) return Goal.None;
            if (shown < Species)
            {
                foreach (CaughtFish fish in progress.Bag.Fish)
                {
                    if (fish != null && fish.IsFish && fish.Species != null && !progress.Aquarium.Contains(fish.Species.Id)) return Goal.Curator;
                }

                return Goal.None;
            }

            if (!BaitBought) return Goal.Shop;
            if (!NightFishAsked) return Goal.Curator;
            if (!progress.Aquarium.Contains(NightFish)) return InBag(progress, NightFish) ? Goal.Curator : Goal.None;
            if (!GrannyAsked) return Goal.Curator;
            if (!GrannyVisited) return Goal.Granny;
            if (!GrannyServed)
            {
                int slot = Villagers.RequestRules.DeliverySlot(progress.Bag.Fish, GrannyFish, progress.Aquarium.Contains(GrannyFish));
                return slot >= 0 ? Goal.Granny : slot == Villagers.RequestRules.KeepForAquarium ? Goal.Curator : Goal.None;
            }

            if (!OrdersExplained || !LighthouseAsked) return Goal.Curator;
            if (!LegendSeen) return Goal.Lighthouse;
            return !LegendTold ? Goal.Curator : Goal.Lab;
        }

        private static bool InBag(PlayerProgress progress, string speciesId)
        {
            foreach (CaughtFish fish in progress.Bag.Fish)
            {
                if (fish != null && fish.Species != null && fish.Species.Id == speciesId) return true;
            }

            return false;
        }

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
