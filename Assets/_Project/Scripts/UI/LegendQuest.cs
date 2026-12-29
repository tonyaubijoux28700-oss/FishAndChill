using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// La grande quête des légendes : une étape par idole, qui dit ce qu'il reste à faire pour elle (fragments, laboratoire, réveil,
    /// combat). D'abord les vaincues, puis celles en cours, puis « ??? » pour celles dont on n'a encore aucun fragment. L'image et la
    /// note suivent l'idole la plus avancée. Logique pure, testée.
    /// </summary>
    public static class LegendQuest
    {
        public const string Title = "Les légendes de la mer";

        /// <param name="given">La légende confiée par la scientifique, montrée même sans fragment (null : pas encore).</param>
        /// <returns>null tant qu'aucune légende n'est commencée.</returns>
        public static QuestEntry Build(IEnumerable<LegendFish> all, LegendProgress progress, string given)
        {
            List<LegendFish> legends = all.Where(l => l != null).ToList();
            List<LegendFish> beaten = legends.Where(l => progress.State(l.Id) == LegendState.Beaten).ToList();
            List<LegendFish> current = legends.Where(l => !beaten.Contains(l) && (progress.State(l.Id) != LegendState.Collecting || progress.Fragments(l.Id) > 0 || l.Id == given))
                .OrderByDescending(l => Advance(l, progress)).ToList();
            if (beaten.Count + current.Count == 0) return null;

            bool done = beaten.Count == legends.Count;
            LegendFish focus = current.Count > 0 ? current[0] : beaten[beaten.Count - 1];
            var quest = new QuestEntry
            {
                Title = Title,
                Where = $"Toutes les zones   •   {beaten.Count} / {legends.Count} {(beaten.Count > 1 ? "vaincues" : "vaincue")}",
                Picture = current.Count > 0 && progress.State(focus.Id) == LegendState.Collecting ? focus.Silhouette : focus.Artifact,
                PictureTint = current.Count > 0 && progress.State(focus.Id) == LegendState.Collecting ? new Color(0.78f, 0.82f, 0.88f) : Color.white,
                Done = done,
                Note = done ? "Toutes les légendes nagent dans le Gouffre, sous le laboratoire."
                    : current.Count == 0 ? "D'autres idoles brisées dorment au fond des mers : leurs morceaux remontent parfois au bout de la ligne."
                    : Hint(focus, progress),
            };
            foreach (LegendFish legend in beaten) quest.Step($"{legend.Title}, {legend.Agree("vaincu")}   •   {Place(legend)}", true);
            foreach (LegendFish legend in current)
            {
                quest.Step(Task(legend, progress), false);
                if (Advance(legend, progress) > 0) continue;
                QuestStep step = quest.Steps[quest.Steps.Count - 1];
                step.Label = $"{legend.ArtifactName} : fragments   •   {Place(legend)}";
                step.Count = progress.Fragments(legend.Id);
                step.Max = legend.FragmentCount;
            }

            // Des morceaux à poser, un artefact à assembler ou à réveiller : au laboratoire.
            if (current.Count > 0 && (Advance(focus, progress) == 1 || Advance(focus, progress) == 2 || progress.InHand(focus.Id) > 0)) quest.Target = Story.IntroObjective.Goal.Lab;
            for (int i = beaten.Count + current.Count; i < legends.Count; i++) quest.Step("???", false, false);
            return quest;
        }

        private static string Place(LegendFish legend) => legend.Zone != null ? legend.Zone.DisplayName : "Mahana";

        /// <summary>De 0 (fragments à pêcher) à 3 (la légende attend le combat).</summary>
        private static int Advance(LegendFish legend, LegendProgress progress)
        {
            LegendState state = progress.State(legend.Id);
            return state == LegendState.Summoned ? 3 : state == LegendState.Complete ? 2 : progress.Fragments(legend.Id) >= legend.FragmentCount ? 1 : 0;
        }

        private static string Task(LegendFish legend, LegendProgress progress)
        {
            switch (Advance(legend, progress))
            {
                case 3: return $"Vaincre {legend.Inside()}   •   {Place(legend)}";
                case 2: return $"{legend.ArtifactName} : réveiller son gardien";
                case 1: return $"{legend.ArtifactName} : à assembler au laboratoire";
                default: return $"{legend.ArtifactName} : fragments {progress.Fragments(legend.Id)} / {legend.FragmentCount}   •   {Place(legend)}";
            }
        }

        private static string Hint(LegendFish legend, LegendProgress progress)
        {
            switch (Advance(legend, progress))
            {
                case 3: return $"{legend.Title} t'attend au remous légendaire : le point doré sur ta carte.";
                case 2: return "L'artefact est entier. Active-le sur le socle du laboratoire, si tu l'oses.";
                case 1: return "Tu as tous les morceaux : pose-les sur le socle du laboratoire.";
                default: return progress.InHand(legend.Id) > 0 ? "Les morceaux que tu as en poche se posent sur le socle du laboratoire."
                    : $"Pêche du côté de « {Place(legend)} » : les morceaux remontent parfois au bout de la ligne.";
            }
        }
    }
}
