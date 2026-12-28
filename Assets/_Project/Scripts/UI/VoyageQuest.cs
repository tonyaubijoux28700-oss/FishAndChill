using System.Collections.Generic;
using FishAndChill.Collection;

namespace FishAndChill.UI
{
    /// <summary>
    /// La quête « Prendre le large » : réparer le voilier chapitre après chapitre, et acheter les licences. Les chapitres
    /// passés tiennent en une ligne, le suivant dit ce qu'il manque, les autres restent « ??? ». Logique pure, testée.
    /// </summary>
    public static class VoyageQuest
    {
        public const string Title = "Prendre le large";

        public static QuestEntry Build(VoyagePlan plan, LicenceBook book, int species, ICollection<string> beatenZones)
        {
            int last = plan.Stages.Count;
            int chapter = System.Math.Min(last, System.Math.Max(1, book.Chapter));
            bool complete = chapter == last && book.Count >= plan.LicenceCount;
            var quest = new QuestEntry
            {
                Title = Title,
                Where = $"Chapitre {chapter} : {plan.At(chapter).Name}   •   Licences {book.Count} / {plan.LicenceCount}",
                Picture = plan.At(chapter).Boat,
                Done = complete,
                Note = complete ? "Plus aucune mer ne t'est interdite."
                    : chapter == last ? "Ton voilier peut aller partout. Les licences se prennent au ponton, sur la carte du monde."
                    : !AnyLicence(plan, book, chapter) ? "Les licences se prennent au ponton, sur la carte du monde."
                    : !plan.LegendBeaten(chapter + 1, beatenZones) ? $"Légende à vaincre : {plan.ZoneNames(chapter, "ou")}."
                    : "Ton voilier sera réparé dès que tout sera réuni.",
            };
            for (int c = 2; c <= chapter; c++) quest.Step($"{Capital(plan.At(c).Repair)}   •   {plan.ZoneNames(c, "et")}", true);
            if (chapter < last)
            {
                VoyagePlan.Stage next = plan.At(chapter + 1);
                string repair = Capital(next.Repair);
                quest.Step($"{repair} : espèces à l'aquarium   {System.Math.Min(species, next.Species)} / {next.Species}", species >= next.Species);
                quest.Step($"{repair} : une légende vaincue", plan.LegendBeaten(chapter + 1, beatenZones));
            }

            for (int c = chapter + 2; c <= last; c++) quest.Step("???", false, false);
            quest.Step($"Toutes les licences   {book.Count} / {plan.LicenceCount}", book.Count >= plan.LicenceCount);
            return quest;
        }

        /// <summary>A-t-on déjà une licence de ce chapitre ?</summary>
        private static bool AnyLicence(VoyagePlan plan, LicenceBook book, int chapter)
        {
            foreach (VoyagePlan.Licence licence in plan.At(chapter).Licences)
            {
                if (licence.Zone != null && book.Has(licence.Zone.Id)) return true;
            }

            return false;
        }

        private static string Capital(string text) => string.IsNullOrEmpty(text) ? string.Empty : char.ToUpperInvariant(text[0]) + text.Substring(1);
    }
}
