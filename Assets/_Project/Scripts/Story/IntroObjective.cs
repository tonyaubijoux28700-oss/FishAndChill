using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Gear;
using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.Story
{
    /// <summary>
    /// Ce qu'il y a à faire tout de suite dans l'introduction (logique pure, testée) : une phrase, un détail, un compte et une
    /// destination. Affiché en permanence par <c>UI/IntroGuide</c> ; la destination sert aussi à la minimap. Quand
    /// <see cref="Stage"/> monte, l'objectif précédent est réussi ; à étape égale, seul le texte change.
    /// </summary>
    public sealed class IntroObjective
    {
        /// <summary>Où aller (repère doré).</summary>
        public enum Goal { None, Water, Curator, Shop, Granny, Customer, Lighthouse, Lab, House }

        public int Stage;
        public string Title;
        public string Detail;
        public int Count;
        public int Max;
        public Goal Target;

        private IntroObjective(int stage, Goal target, string title, string detail, int count = 0, int max = 0)
        {
            Stage = stage;
            Target = target;
            Title = title;
            Detail = detail;
            Count = Mathf.Min(count, max);
            Max = max;
        }

        private const string AtAquarium = "Il t'attend dans l'aquarium";

        /// <summary>L'objectif du moment ; null hors de l'introduction.</summary>
        public static IntroObjective Current(PlayerProgress progress)
        {
            if (!IntroQuest.Running || progress == null || progress.Bag == null || progress.Aquarium == null) return null;
            if (IntroQuest.Slept) return new IntroObjective(18, Goal.Curator, "Retourne voir le conservateur", AtAquarium);
            if (IntroQuest.HouseKeyGiven) return new IntroObjective(17, Goal.House, "Rentre dormir chez toi", "La maison au toit de tuiles");
            if (IntroQuest.Done) return new IntroObjective(16, Goal.Curator, "Retourne voir le conservateur", "Il a quelque chose pour toi");
            int shown = progress.Aquarium.SpeciesCount;
            if (shown < IntroQuest.Species && !IntroQuest.BaitBought)
            {
                int have = shown + NewSpecies(progress);
                return have < IntroQuest.Species
                    ? new IntroObjective(0, Goal.Water, $"Pêche {IntroQuest.Species} espèces différentes", "Au bord de l'eau, partout sur l'île", have, IntroQuest.Species)
                    : new IntroObjective(1, Goal.Curator, "Va voir le conservateur", AtAquarium);
            }

            if (!IntroQuest.BaitBought)
            {
                Bait bait = IntroQuest.SecondBait(progress);
                int price = bait != null ? bait.Price : 0;
                return Purchase(2, $"Achète « {IntroQuest.SecondBaitName(progress)} »", price, progress);
            }

            if (!IntroQuest.NightFishAsked) return new IntroObjective(3, Goal.Curator, "Retourne voir le conservateur", AtAquarium);
            if (!IntroQuest.GrannyAsked)
            {
                if (progress.Aquarium.Contains(IntroQuest.NightFish)) return new IntroObjective(5, Goal.Curator, "Retourne voir le conservateur", AtAquarium);
                return InBag(progress, IntroQuest.NightFish)
                    ? new IntroObjective(5, Goal.Curator, "Rapporte le mérou paon", "Le conservateur l'attend à l'aquarium")
                    : new IntroObjective(4, Goal.Water, "Pêche un mérou paon", "Il ne sort que la nuit : c'est le moment !");
            }

            if (!IntroQuest.GrannyVisited) return new IntroObjective(6, Goal.Granny, "Rencontre Mamie Rose", "Devant sa chaumière");
            if (!IntroQuest.GrannyServed)
            {
                return Delivery(7, progress, IntroQuest.GrannyFish, Goal.Granny, "Pêche un perroquet commun", "Pour le repas de Mamie Rose", "Apporte le perroquet commun", "Mamie Rose a sorti le citron vert");
            }

            if (!IntroQuest.OrdersExplained) return new IntroObjective(8, Goal.Curator, "Retourne voir le conservateur", AtAquarium);
            if (!IntroQuest.OrderServed)
            {
                VillagerRequest order = VillagerRequests.Get(IntroQuest.FirstCustomer);
                if (!order.Asked) return new IntroObjective(9, Goal.Customer, "Parle à Hinano", "Elle a un « ! » au-dessus de la tête");
                return Delivery(10, progress, IntroQuest.FirstOrderFish, Goal.Customer, "Pêche un rouget-barbet", "La commande d'Hinano", "Apporte le rouget à Hinano", "Sur le parvis de l'aquarium");
            }

            if (!IntroQuest.RodBought(progress)) return Purchase(11, "Achète la « Canne légère »", IntroQuest.RodPrice(progress), progress);
            if (!IntroQuest.RodTried) return new IntroObjective(12, Goal.Water, "Pêche un poisson nerveux", "Prends ta canne légère : elle le calme");
            if (!IntroQuest.LighthouseAsked) return new IntroObjective(13, Goal.Curator, "Retourne voir le conservateur", AtAquarium);
            if (!IntroQuest.LegendSeen) return new IntroObjective(14, Goal.Lighthouse, "Monte en haut du phare", "Observe les baleines à la longue-vue");
            return !IntroQuest.LegendTold
                ? new IntroObjective(15, Goal.Curator, "Raconte ce que tu as vu", "Le conservateur t'attend à l'aquarium")
                : new IntroObjective(15, Goal.Lab, "Va au laboratoire", "La Dr Hina Teva étudie les légendes");
        }

        /// <summary>Un achat : aller à la boutique dès qu'on a l'argent ou un doublon à vendre ; sinon, pêcher des doublons.</summary>
        private static IntroObjective Purchase(int stage, string title, int price, PlayerProgress progress)
        {
            int coins = progress.Wallet != null ? progress.Wallet.Coins : 0;
            bool enough = coins >= price;
            bool sell = HasDouble(progress);
            return new IntroObjective(stage, enough || sell ? Goal.Shop : Goal.Water, title,
                enough ? "Chez le marchand, à la boutique" : sell ? "Vends d'abord tes doublons au marchand" : "Pêche des doublons, puis vends-les", coins, price);
        }

        /// <summary>Un poisson à apporter : le premier de l'espèce va d'abord à l'aquarium.</summary>
        private static IntroObjective Delivery(int stage, PlayerProgress progress, string fish, Goal to, string catchTitle, string catchDetail, string bringTitle, string bringDetail)
        {
            int slot = RequestRules.DeliverySlot(progress.Bag.Fish, fish, progress.Aquarium.Contains(fish));
            if (slot >= 0) return new IntroObjective(stage, to, bringTitle, bringDetail);
            return slot == RequestRules.KeepForAquarium
                ? new IntroObjective(stage, Goal.Curator, "Donne ce premier à l'aquarium", "Puis pêches-en un autre")
                : new IntroObjective(stage, Goal.Water, catchTitle, catchDetail);
        }

        /// <summary>Les espèces du sac qui manquent encore à l'aquarium.</summary>
        public static int NewSpecies(PlayerProgress progress)
        {
            var seen = new HashSet<string>();
            foreach (CaughtFish fish in progress.Bag.Fish)
            {
                if (fish != null && fish.IsFish && fish.Species != null && !progress.Aquarium.Contains(fish.Species.Id)) seen.Add(fish.Species.Id);
            }

            return seen.Count;
        }

        /// <summary>Un poisson que le marchand peut acheter : l'espèce est déjà exposée, ou en double dans le sac.</summary>
        private static bool HasDouble(PlayerProgress progress)
        {
            var seen = new HashSet<string>();
            foreach (CaughtFish fish in progress.Bag.Fish)
            {
                if (fish == null || !fish.IsFish || fish.Species == null) continue;
                if (progress.Aquarium.Contains(fish.Species.Id) || !seen.Add(fish.Species.Id)) return true;
            }

            return false;
        }

        public static bool InBag(PlayerProgress progress, string speciesId)
        {
            foreach (CaughtFish fish in progress.Bag.Fish)
            {
                if (fish != null && fish.Species != null && fish.Species.Id == speciesId) return true;
            }

            return false;
        }
    }
}
