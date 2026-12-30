using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Story;
using FishAndChill.Villagers;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// Les quêtes du journal, rangées en trois sortes, seulement celles qu'on a récupérées : principales (remplir l'aquarium dès qu'on a rencontré le conservateur ; les légendes, réunies
    /// en une grande quête, <see cref="LegendQuest"/>), secondaires (Chiyo, dès qu'on l'a rencontrée ; le cartographe, dès qu'il a donné sa pelle), quotidiennes (les
    /// commandes des habitants, dès qu'on les a écoutées ; elles changent chaque jour).
    /// </summary>
    public static class QuestCatalog
    {
        public const string Introduction = "Introduction";

        /// <summary>La quête de ce titre, où qu'elle soit rangée ; null si elle n'existe pas (ou plus).</summary>
        public static QuestEntry Find(string title, List<QuestEntry> main, PlayerProgress progress, FishingController fishing)
        {
            if (string.IsNullOrEmpty(title)) return null;
            return main.Find(q => q.Title == title) ?? Side(progress, fishing).Find(q => q.Title == title) ?? Daily().Find(q => q.Title == title);
        }

        public static List<QuestEntry> Main(PlayerProgress progress, FishingController fishing)
        {
            var list = new List<QuestEntry>();
            if (progress == null || fishing == null) return list;
            AddVisit(list);
            AddAquarium(list, progress);
            QuestEntry legends = LegendQuest.Build(fishing.Legends, progress.Legends, IntroQuest.Done ? IntroQuest.FirstLegend : null);
            if (legends != null) list.Add(legends);
            return list;
        }

        /// <summary>La visite de l'île, dès que la vendeuse de l'animalerie a déboulé dans le hall.</summary>
        private static void AddVisit(List<QuestEntry> list)
        {
            if (!IslandVisit.Started) return;
            int found = IslandVisit.FoundCount, all = IslandVisit.Fugitives.Length;
            bool back = IslandVisit.PetShopOpen;
            bool given = IslandVisit.CardGiven, returned = IslandVisit.CardReturned, open = IslandVisit.CardShopOpen;
            bool boom = IslandVisit.BoomHeard, basket = IslandVisit.MachineSeen, dressed = IslandVisit.ClothesShopOpen;
            bool shops = back && open && dressed, done = IslandVisit.Over;
            InteriorBuilding shop = shops || found < all && !back ? null
                : back && open ? Object.FindAnyObjectByType<ClothesShopBuilding>()
                : given && back ? (InteriorBuilding)Object.FindAnyObjectByType<CardShopBuilding>() : Object.FindAnyObjectByType<PetShopBuilding>();
            Sprite seller = back && open && CrazyMachine.Instance != null ? CrazyMachine.Instance.Portrait
                : given && CardSeller.Instance != null ? CardSeller.Instance.Portrait : PetSeller.Instance != null ? PetSeller.Instance.Portrait : null;
            var quest = new QuestEntry
            {
                Title = IslandVisit.Title,
                Where = "Île de Mahana",
                Picture = seller,
                Done = done,
                Target = shops && !done ? IntroObjective.Goal.House : IntroObjective.Goal.None,
                Note = done ? "L'animalerie, la boutique de cartes et la boutique de vêtements sont ouvertes."
                    : shops ? "Les trois boutiques sont ouvertes. Quelle journée ! Ton lit t'attend."
                    : back && open ? basket ? "La couturière a besoin de dix capsules. Une capsule ratée, c'est sa casserole qui trinque."
                        : boom ? "Un grand boum est parti de la rue du port." : "La visite continue dehors..."
                    : returned ? "La vendeuse de cartes t'attend à sa table de jeu : trois bonnes réponses de suite, et la carte est à toi."
                    : given && back ? "La poule avait volé une carte. La boutique de cartes est tout en haut de l'île."
                    : back ? "La vendeuse de l'animalerie a quelque chose à te donner."
                    : found >= all ? "La vendeuse les attend devant l'animalerie."
                    : IslandVisit.HintsLeft(),
                Place = shop != null ? shop.OutsideDoor : (Vector2?)null,
            };
            quest.Counted("Retrouver les trois fugitifs", found, all, back || found >= all)
                .Step("Les ramener devant l'animalerie", back, found >= all);
            if (back && !given && !open) quest.Step("Repasser devant l'animalerie", false, true);
            if (given || !open)
            {
                quest.Step("Rapporter la carte perdue", returned || open, given && back)
                    .Step("Gagner le défi de la vendeuse", open, returned);
            }

            if (boom || !dressed)
            {
                quest.Step("Voir ce qui se passe à la boutique de vêtements", basket || dressed, boom)
                    .Step("Rattraper dix capsules", dressed, basket);
            }

            quest.Step("Rentrer dormir chez toi", done, shops);
            list.Add(quest);
        }

        /// <summary>Remplir l'aquarium, dès qu'on a rencontré le conservateur : une étape par salle.</summary>
        private static void AddAquarium(List<QuestEntry> list, PlayerProgress progress)
        {
            if (!VillagerMemory.HasMet("conservateur")) return;
            AquariumBuilding aquarium = Object.FindAnyObjectByType<AquariumBuilding>();
            if (aquarium == null) return;
            int shown = aquarium.TotalProgress(out int total);
            Sprite portrait = null;
            foreach (Villager villager in Villager.Everyone)
            {
                if (villager.DisplayName == "Le conservateur") portrait = villager.Portrait;
            }

            // D'abord l'introduction : trois espèces, le deuxième appât, puis retour au conservateur ; ensuite tout l'aquarium.
            int need = IntroQuest.Species;
            bool species = shown >= need;
            bool bait = IntroQuest.BaitBought;
            bool introDone = IntroQuest.Done;
            bool asked = IntroQuest.NightFishAsked;
            bool nightFish = progress.Aquarium != null && progress.Aquarium.Contains(IntroQuest.NightFish);
            var intro = new QuestEntry
            {
                Title = Introduction,
                Where = "Aquarium de Mahana",
                Picture = portrait,
                Done = IntroQuest.AquariumGiven,
                Note = introDone ? (IntroQuest.AquariumGiven ? "Le hall reprend vie. Le conservateur compte sur toi pour la suite."
                        : IntroQuest.Slept ? "Le conservateur t'attend dans le grand hall de l'aquarium."
                        : IntroQuest.HouseKeyGiven ? "Ta maison est celle au toit de tuiles. Va te coucher : la journée a été longue." : "Le conservateur t'attend dans le grand hall : il a quelque chose pour toi.")
                    : !species ? "Le conservateur t'attend dans le grand hall de l'aquarium."
                    : !bait ? "Vends tes doublons au marchand, puis achète-lui cet appât (« Acheter », rayon « Leurres »)."
                    : !asked ? "Le conservateur t'attend dans le grand hall de l'aquarium."
                    : !nightFish ? "Le mérou paon ne sort que la nuit : elle durera le temps qu'il faut."
                    : !IntroQuest.GrannyAsked ? "Le conservateur t'attend dans le grand hall de l'aquarium."
                    : !IntroQuest.GrannyServed ? "Mamie Rose est devant sa chaumière."
                    : !IntroQuest.OrdersExplained ? "Le conservateur t'attend dans le grand hall de l'aquarium."
                    : !IntroQuest.OrderServed ? "Hinano se promène devant l'aquarium, un « ! » au-dessus de la tête."
                    : !IntroQuest.RodBought(progress) ? "Vends tes doublons au marchand, puis achète-lui la canne (« Acheter », rayon « Cannes »)."
                    : !IntroQuest.RodTried ? "Les nerveux donnent des coups de tête : chirurgiens, sergents-majors, papillons..."
                    : !IntroQuest.LighthouseAsked ? "Le conservateur t'attend dans le grand hall de l'aquarium."
                    : !IntroQuest.LegendSeen ? "Monte au phare, et regarde la mer dans la longue-vue."
                    : !IntroQuest.LegendTold ? "Raconte au conservateur ce qui a dévoré la baleine."
                    : "La Dr Hina Teva, au laboratoire, étudie les légendes de la mer.",
            };
            intro.Step($"Rapporter {need} espèces différentes au conservateur   {Mathf.Min(shown, need)} / {need}", species)
                .Step($"Acheter « {IntroQuest.SecondBaitName(progress)} » au marchand", bait, species)
                .Step("Retourner voir le conservateur", IntroQuest.NightFishAsked, species && bait)
                .Step("Pêcher un mérou paon et le rapporter au conservateur", nightFish, IntroQuest.NightFishAsked)
                .Step("Rendre visite à Mamie Rose", IntroQuest.GrannyVisited, IntroQuest.GrannyAsked)
                .Step("Apporter un perroquet commun à Mamie Rose", IntroQuest.GrannyServed, IntroQuest.GrannyVisited)
                .Step("Retourner voir le conservateur", IntroQuest.OrdersExplained, IntroQuest.GrannyServed)
                .Step("Servir la commande d'Hinano", IntroQuest.OrderServed, IntroQuest.OrdersExplained)
                .Step("Acheter la « Canne légère » au marchand", IntroQuest.OrderServed && IntroQuest.RodBought(progress), IntroQuest.OrderServed)
                .Step("Pêcher un poisson nerveux avec elle", IntroQuest.RodTried, IntroQuest.OrderServed && IntroQuest.RodBought(progress))
                .Step("Retourner voir le conservateur", IntroQuest.LighthouseAsked, IntroQuest.RodTried)
                .Step("Observer la mer depuis le phare, de nuit", IntroQuest.LegendSeen, IntroQuest.LighthouseAsked)
                .Step("Raconter au conservateur ce que tu as vu", IntroQuest.LegendTold, IntroQuest.LegendSeen)
                .Step("Parler à la scientifique, au laboratoire", introDone, IntroQuest.LegendTold)
                .Step("Retourner voir le conservateur", IntroQuest.HouseKeyGiven, introDone)
                .Step("Dormir dans ta maison", IntroQuest.Slept, IntroQuest.HouseKeyGiven)
                .Step("Retourner voir le conservateur au matin", IntroQuest.AquariumGiven, IntroQuest.Slept);
            if (!introDone || !IntroQuest.AquariumGiven)
            {
                list.Add(intro);
                return;
            }

            bool done = total > 0 && shown >= total;
            var quest = new QuestEntry
            {
                Title = "Remplir l'aquarium",
                Where = $"Aquarium de Mahana   •   {shown} / {total} espèces",
                Picture = portrait,
                Done = done,
                Note = done ? "Toutes les espèces du monde nagent à Mahana." : "Confie tes nouvelles espèces au conservateur, dans le grand hall.",
                Target = IntroObjective.NewSpecies(progress) > 0 ? IntroObjective.Goal.Curator : IntroObjective.Goal.None,
            };
            bool opened = true;
            for (int floor = 0; floor < aquarium.FloorCount; floor++)
            {
                FishingZone zone = aquarium.FloorZone(floor);
                if (zone == null) continue;
                int here = aquarium.FloorProgress(floor, out int count);
                // Une salle à la fois : la suivante se dévoile quand la précédente est complète.
                bool complete = count > 0 && here >= count;
                quest.Counted($"Salle {floor + 1} : {zone.DisplayName}", here, count, complete, opened);
                if (!complete) opened = false;
            }

            list.Add(quest);
            list.Add(intro);
        }

        public static List<QuestEntry> Side(PlayerProgress progress, FishingController fishing)
        {
            var list = new List<QuestEntry>();
            if (progress == null) return list;
            AddChiyo(list, progress, fishing);
            AddCritters(list, progress);
            AddLantern(list, progress);
            AddTreasureHunt(list, progress);
            AddFossils(list, progress);
            return list;
        }

        /// <summary>Les perles de Chiyo, dès qu'on l'a rencontrée.</summary>
        private static void AddChiyo(List<QuestEntry> list, PlayerProgress progress, FishingController fishing)
        {
            bool met = progress.HasNet || VillagerMemory.HasMet("chiyo");
            if (!met) return;

            PearlNecklace necklace = progress.Pearls;
            int threaded = necklace.ThreadedCount, found = 0;
            foreach (string zone in necklace.Found) found++;
            bool open = PearlLore.CaveUnlocked(necklace, progress.CaveDay);
            CaveBuilding cave = CaveBuilding.Current;
            int caveTotal = 0, caveFound = 0;
            if (cave != null && cave.Zone != null && fishing != null && fishing.CatchLog != null)
            {
                foreach (FishingZone.SpeciesEntry entry in cave.Zone.NetSpecies)
                {
                    if (entry.Species == null) continue;
                    caveTotal++;
                    if (fishing.CatchLog.IsDiscovered(entry.Species.Id)) caveFound++;
                }
            }

            bool jelly = cave != null && cave.ChiyoHere;
            Sprite portrait = null;
            foreach (Villager villager in Villager.Everyone)
            {
                if (villager.DisplayName == "Chiyo") portrait = villager.Portrait;
            }

            var chiyo = new QuestEntry
            {
                Title = "Les perles de Chiyo",
                Where = "Baie d'Izu, puis le monde entier",
                Picture = portrait,
                Done = jelly,
                Pearls = true,
                Person = !jelly && found > 0 ? "chiyo" : null,
                Note = jelly ? "Chiyo t'attendait dans la grotte." : found > 0 ? $"{found} perle{(found > 1 ? "s" : string.Empty)} à lui rapporter à Izu." : null,
            };
            chiyo.Step("Rencontrer Chiyo, la vieille ama d'Izu", true)
                .Counted("Retrouver ses perles", threaded, PearlLore.Count, open)
                .Step("Entrer dans la grotte d'Ha Long", caveFound > 0 || jelly, open)
                .Counted("Les bêtes de la grotte", caveFound, caveTotal, caveTotal > 0 && caveFound >= caveTotal, open)
                .Step("La méduse immortelle", jelly, open && caveFound >= caveTotal - 1);
            list.Add(chiyo);
        }

        /// <summary>Les bestioles à rapporter à la Dr Hina Teva, dès qu'on a l'épuisette.</summary>
        private static void AddCritters(List<QuestEntry> list, PlayerProgress progress)
        {
            if (!progress.HasNet) return;
            CritterStudy study = progress.Critters;
            int total = 0, studied = 0, zones = 0, complete = 0;
            Sprite picture = null;
            foreach (FishingZone zone in NetZones.All())
            {
                List<string> ids = NetZones.SpeciesIds(zone);
                int here = study.CountOf(ids);
                total += ids.Count;
                studied += here;
                zones++;
                if (here >= ids.Count) complete++;
                if (picture == null) picture = zone.NetSpecies[0].Species != null ? zone.NetSpecies[0].Species.MiniSprite : null;
            }

            bool done = total > 0 && studied >= total;
            var quest = new QuestEntry
            {
                Title = "Les bestioles de la Dr Teva",
                Where = "Laboratoire de Mahana",
                Target = !done && CritterStudy.HasAny(progress.Bag) ? IntroObjective.Goal.Lab : IntroObjective.Goal.None,
                Picture = picture,
                Done = done,
                Note = done ? "Plus une seule petite bête n'a de secret pour elle."
                    : CritterStudy.HasAny(progress.Bag) ? "Tu as des bestioles dans ton sac : passe la voir au laboratoire."
                    : $"Une prime par nouvelle espèce et par zone complète. Les doublons remplissent son bocal : {study.Jar} / {CritterStudy.JarSize}.",
            };
            quest.Step("Rapporter une première bestiole à la Dr Hina Teva", study.Count > 0)
                .Counted("Espèces étudiées", studied, total, done, study.Count > 0)
                .Counted("Zones complètes", complete, zones, zones > 0 && complete >= zones, study.Count > 0);
            list.Add(quest);
        }

        /// <summary>La lanterne à lucioles, une fois l'introduction finie.</summary>
        private static void AddLantern(List<QuestEntry> list, PlayerProgress progress)
        {
            FireflyLantern lantern = progress.Lantern;
            if (!IntroQuest.Done && !lantern.Owned) return;
            var quest = new QuestEntry
            {
                Title = "La lanterne à lucioles",
                Where = "Mahana, la nuit",
                Target = !lantern.Owned && progress.Wallet != null && progress.Wallet.Coins >= FireflyLantern.Price ? IntroObjective.Goal.Shop : IntroObjective.Goal.None,
                Picture = FireflyHunt.Instance != null ? FireflyHunt.Instance.Full : null,
                Done = lantern.Lit,
                Note = lantern.Lit ? "Elle s'allume toute seule dès la tombée du jour."
                    : lantern.Owned ? "Approche-toi des lucioles par petits pas : si tu cours, elles s'envolent."
                    : "La nuit, on n'y voit pas grand-chose. Une lanterne serait bien utile !",
            };
            quest.Step($"Acheter une lanterne vide au marchand ({FireflyLantern.Price} pièces)", lantern.Owned)
                .Counted("Attraper des lucioles la nuit", lantern.Fireflies, FireflyLantern.Needed, lantern.Lit, lantern.Owned);
            list.Add(quest);
        }

        /// <summary>La chasse au trésor du cartographe, dès qu'il a donné sa pelle.</summary>
        private static void AddTreasureHunt(List<QuestEntry> list, PlayerProgress progress)
        {
            TreasureHunt hunt = progress.Treasures;
            if (!hunt.HasShovel) return;
            int dug = hunt.DugCount, maps = dug, total = TreasureLore.Count;
            foreach (string zone in hunt.Maps) maps++;
            Sprite portrait = null;
            string cartographer = null;
            foreach (Villager villager in Villager.Everyone)
            {
                if (villager.DisplayName != "Le cartographe") continue;
                portrait = villager.Portrait;
                cartographer = villager.Id;
            }

            var quest = new QuestEntry
            {
                Title = "Les trésors du cartographe",
                Where = "Un trésor caché dans chaque zone",
                Person = hunt.Complete && !hunt.RewardGiven ? cartographer : null,
                Picture = portrait,
                Done = hunt.RewardGiven,
                Note = hunt.RewardGiven ? "Le cartographe t'a confié son leurre de légende."
                    : hunt.Complete ? "Les dix trésors sont à toi : va les montrer au cartographe."
                    : maps > dug ? "Une carte t'attend dans ton sac (onglet Trésors) : creuse à la croix."
                    : "Les cartes se cachent dans les bouteilles à la mer.",
            };
            quest.Step("Recevoir la pelle du cartographe", true)
                .Counted("Trouver les cartes au trésor", maps, total, maps >= total)
                .Counted("Déterrer les trésors", dug, total, dug >= total)
                .Step("Les montrer au cartographe", hunt.RewardGiven, hunt.Complete);
            list.Add(quest);
        }

        /// <summary>Le marteau de Marco et le fossile de la plage, dès que le conservateur a donné la clé de sa maison.</summary>
        private static void AddFossils(List<QuestEntry> list, PlayerProgress progress)
        {
            FossilHunt hunt = progress.Fossils;
            if (!hunt.HasHammer && !FishAndChill.Story.IntroQuest.HouseKeyGiven) return;
            FossilStep step = hunt.Step;
            var quest = new QuestEntry
            {
                Title = "Le secret de Marco",
                Where = "Île Mahana",
                Place = step != FossilStep.Cleaned && FossilSite.Instance != null ? FossilSite.Instance.Goal : null,
                Picture = hunt.HasHammer && FossilSite.Instance != null ? FossilSite.Instance.HammerSprite : null,
                Done = step == FossilStep.Cleaned,
                Note = step == FossilStep.Cleaned ? "Marco cherchait des fossiles. Mais pourquoi en secret ?"
                    : step == FossilStep.Start ? "Le conservateur a parlé d'un vieux coffre bleu, à droite de la porte."
                    : step == FossilStep.Hammer ? "À quoi servait ce marteau ? L'île finira bien par te le dire."
                    : step == FossilStep.RockUncovered ? "Le rocher est marqué sur ta carte."
                    : null,
            };
            quest.Step("Fouiller le coffre de Marco, dans ta maison", hunt.HasHammer)
                .Step("Frapper le rocher dégagé par la tempête", step >= FossilStep.Stone, step >= FossilStep.RockUncovered)
                .Step("Montrer le bloc à la Dr Hina Teva", step >= FossilStep.Brush, step >= FossilStep.Stone)
                .Step("Dégager le fossile à son bureau", step >= FossilStep.Cleaned, step >= FossilStep.Brush);
            list.Add(quest);
            if (step == FossilStep.Cleaned) AddDeposits(list, hunt);
        }

        /// <summary>Les gisements que les orages ont dégagés, zone par zone, et les blocs à apporter au laboratoire.</summary>
        private static void AddDeposits(List<QuestEntry> list, FossilHunt hunt)
        {
            FossilSite site = FossilSite.Instance;
            if (site == null) return;
            int total = 0, found = 0;
            foreach (PrehistoricSpecies s in site.Species)
            {
                total += s.Pieces.Count;
                found += hunt.FoundPieces(s.Id, s.Pieces.Count);
            }

            if (total == 0) return;
            var zones = new List<string>();
            foreach ((string name, int count) in site.DepositZones()) zones.Add(count > 1 ? $"{name} ({count})" : name);
            int stones = hunt.Stones.Count;
            var quest = new QuestEntry
            {
                Title = "Les gisements de fossiles",
                Where = "Toutes les zones",
                Place = site.Goal,
                Picture = site.HammerSprite,
                Done = found >= total,
                Note = found >= total ? "Tous les fossiles sont sortis de la roche."
                    : stones > 0 ? (stones == 1 ? "Un bloc attend dans ton sac : dégage-le au bureau de la Dr Teva." : $"{stones} blocs attendent dans ton sac : dégage-les au bureau de la Dr Teva.")
                    : "Chaque orage dégage un gisement là où tu es. Il reste sur la carte tant que tu ne l'as pas ouvert.",
            };
            quest.Counted("Trouver tous les morceaux", found, total, found >= total);
            foreach (string zone in zones) quest.Step($"Ouvrir le gisement : {zone}", false);
            list.Add(quest);
        }

        public static List<QuestEntry> Daily()
        {
            var list = new List<QuestEntry>();
            var villagers = new List<Villager>(Villager.Everyone);
            villagers.Sort((a, b) => string.CompareOrdinal(a.DisplayName, b.DisplayName));
            foreach (Villager villager in villagers)
            {
                if (!villager.TakesOrders) continue;
                QuestStatus status = villager.Quest;
                if (status == QuestStatus.None || status == QuestStatus.NotHeard) continue;   // pas encore écoutée
                FishSpecies species = villager.RequestedSpecies;
                bool served = status == QuestStatus.ServedToday;
                var quest = new QuestEntry
                {
                    Title = $"La commande de {villager.DisplayName}",
                    Where = villager.IsHome ? "En ce moment : à la maison" : $"En ce moment : en balade {villager.Whereabouts}",
                    Picture = species != null && species.MiniSprite != null ? species.MiniSprite : villager.Portrait,
                    Done = served,
                    Note = served ? "Servie aujourd'hui : une nouvelle commande demain matin."
                        : species != null ? $"Récompense : {RequestRules.Reward(species.BasePrice, species.Rarity)} pièces" : null,
                };
                if (species != null)
                {
                    string zone = villager.RequestZoneName;
                    if (status == QuestStatus.Ready) quest.Person = villager.Id;
                    else if (status == QuestStatus.KeepForAquarium) quest.Target = IntroObjective.Goal.Curator;
                    quest.Step($"Pêcher : {species.CommonName}{(string.IsNullOrEmpty(zone) ? string.Empty : $" ({zone})")}", status == QuestStatus.Ready)
                        .Step(status == QuestStatus.KeepForAquarium ? $"D'abord mettre {species.Definite()} à l'aquarium" : (species.Feminine ? "La" : "Le") + " lui apporter", false, status != QuestStatus.Fishing);
                }
                else
                {
                    quest.Step("Commande servie", true);
                }

                if (villager.Id == LakePainting.Painter && !LakePainting.Given) quest.Note += $"   •   Son tableau : {LakePainting.Done} / {LakePainting.Steps}";
                if (LanternFestival.Lives(villager.Id) && !LanternFestival.Ready) quest.Note += $"   •   Fête des lanternes : {LanternFestival.Hung} / {LanternFestival.Steps}";
                if (IglooBuild.Lives(villager.Id) && !IglooBuild.Ready) quest.Note += $"   •   Igloo de Nuka : {IglooBuild.Built} / {IglooBuild.Steps}";
                if (FloatingGarden.Lives(villager.Id) && !FloatingGarden.Ready) quest.Note += $"   •   Potager d'Iara : {FloatingGarden.Grown} / {FloatingGarden.Steps}";
                if (BoatRebuild.Lives(villager.Id) && !BoatRebuild.Ready) quest.Note += $"   •   Barque d'Ingrid : {BoatRebuild.Built} / {BoatRebuild.Steps}";
                if (WreckLight.Lives(villager.Id) && !WreckLight.Ready) quest.Note += $"   •   Fanal du cargo : {WreckLight.Built} / {WreckLight.Steps}";
                if (CoralNursery.Lives(villager.Id) && !CoralNursery.Ready) quest.Note += $"   •   Jardin de corail : {CoralNursery.Grown} / {CoralNursery.Steps}";
                if (TurtleCare.Lives(villager.Id) && !TurtleCare.Free) quest.Note += $"   •   Tortue Crêpe : {TurtleCare.Healed} / {TurtleCare.Steps}";
                if (KoiBasin.Lives(villager.Id) && !KoiBasin.Ready) quest.Note += $"   •   Bassin aux carpes : {KoiBasin.Koi} / {KoiBasin.Steps}";
                list.Add(quest);
            }

            return list;
        }
    }
}
