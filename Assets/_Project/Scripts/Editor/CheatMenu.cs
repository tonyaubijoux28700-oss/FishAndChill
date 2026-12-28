using FishAndChill.Fishing;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Triches d'essai (FishAndChill → Triche (test)), utilisables seulement pendant une partie en Play mode, comme le menu
    /// des légendes. Ce qu'elles donnent est sauvegardé comme le vrai. Raccourcis : Ctrl + Alt + M (+10000 pièces), Ctrl + Alt + P
    /// (collier de Chiyo complet).
    /// </summary>
    public static class CheatMenu
    {
        private const string Root = "FishAndChill/Triche (test)/";
        private const int Coins = 10000;

        private static FishingController Fishing => Object.FindAnyObjectByType<FishingController>();

        private static bool InGame() => EditorApplication.isPlaying && Save.SaveManager.InGame && Fishing != null && Fishing.Progress != null;

        [MenuItem(Root + "+10000 pièces %&m")]
        private static void GiveCoins()
        {
            var wallet = Fishing.Progress.Wallet;
            wallet.Add(Coins); // déclenche Changed : l'en-tête et la sauvegarde suivent
            Debug.Log($"[FishAndChill] +{Coins} pièces (total : {wallet.Coins}).");
        }

        [MenuItem(Root + "+10000 pièces %&m", true)]
        private static bool CanGiveCoins() => InGame() && Fishing.Progress.Wallet != null;

        /// <summary>L'épuisette et les 10 perles enfilées sur le collier de Chiyo : la grotte d'Ha Long s'ouvre.</summary>
        [MenuItem(Root + "Collier de Chiyo complet %&p")]
        private static void GiveNecklace()
        {
            var progress = Fishing.Progress;
            progress.ReceiveNet();
            progress.Pearls.Restore(null, Collection.PearlLore.Zones);   // déclenche Changed : la sauvegarde suit
            Debug.Log("[FishAndChill] Collier de Chiyo complet : 10 perles enfilées, la grotte d'Ha Long est ouverte.");
        }

        [MenuItem(Root + "Collier de Chiyo complet %&p", true)]
        private static bool CanGiveNecklace() => InGame();

        /// <summary>Le voilier entièrement réparé et toutes les licences.</summary>
        [MenuItem(Root + "Toutes les licences")]
        private static void GiveLicences()
        {
            World.Voyage voyage = World.Voyage.Instance;
            foreach (Collection.VoyagePlan.Stage stage in voyage.Plan.Stages)
            {
                foreach (Collection.VoyagePlan.Licence licence in stage.Licences) voyage.Book.Grant(licence.Zone.Id);
            }

            voyage.Book.Reach(voyage.Plan.Stages.Count);
            Debug.Log("[FishAndChill] Toutes les licences, et le voilier réparé.");
        }

        [MenuItem(Root + "Toutes les licences", true)]
        private static bool CanGiveLicences() => InGame() && World.Voyage.Instance != null;
    }
}
