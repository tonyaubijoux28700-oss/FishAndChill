using FishAndChill.Player;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Crée (ou met à jour) le catalogue de la boutique de vêtements : <c>Data/Tenues/Tenues.asset</c>.</summary>
    public static class OutfitSetup
    {
        private const string Folder = "Assets/_Project/Data/Tenues";

        public static OutfitCatalog CreateOrUpdate()
        {
            PixelArt.EnsureFolder(Folder);
            string path = $"{Folder}/Tenues.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<OutfitCatalog>(path);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<OutfitCatalog>();
                AssetDatabase.CreateAsset(catalog, path);
            }

            catalog.Configure(new[]
            {
                new OutfitCatalog.Entry(Outfit.Raincoat, "Ciré jaune", 300, "Long ciré, bottes et suroît : même l'orage n'y peut rien."),
                new OutfitCatalog.Entry(Outfit.Winter, "Pull de Noël", 300, "Gros pull à frise, écharpe et bonnet à pompon, tricotés maison."),
                new OutfitCatalog.Entry(Outfit.Explorer, "Explorateur", 400, "Chapeau de cuir, foulard rouge et sac à dos, prêt pour la jungle."),
                new OutfitCatalog.Entry(Outfit.Yukata, "Yukata", 500, "Coton indigo semé de vaguelettes, large ceinture et chapeau de paille."),
                new OutfitCatalog.Entry(Outfit.Diver, "Plongeur", 600, "Combinaison, masque relevé, bouteille et palmes. Pour rester au sec."),
                new OutfitCatalog.Entry(Outfit.Captain, "Capitaine", 800, "Boutons dorés, épaulettes et casquette blanche : à vos ordres !"),
                new OutfitCatalog.Entry(Outfit.Tuxedo, "Smoking", 1000, "Noeud papillon et haut-de-forme, pour les grandes soirées à l'aquarium."),
                new OutfitCatalog.Entry(Outfit.Pirate, "Pirate", 1200, "Manteau galonné d'or, tricorne et bandeau sur l'oeil."),
                new OutfitCatalog.Entry(Outfit.Clownfish, "Poisson-clown", 1200, "Trois bandes blanches et des nageoires. Anémone non fournie."),
                new OutfitCatalog.Entry(Outfit.Lobster, "Homard", 1500, "De vraies grosses pinces, et des antennes qui dépassent."),
                new OutfitCatalog.Entry(Outfit.Shark, "Requin", 2000, "Une capuche pleine de dents et un aileron dans le dos."),
                new OutfitCatalog.Entry(Outfit.HardHat, "Scaphandrier", 3000, "Casque de cuivre à hublots et semelles de plomb : la pièce rare."),
            });
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        /// <summary>Pose le menu de la boutique dans la scène.</summary>
        public static void Place(GameObject partie, PlayerMovement player, Collection.PlayerProgress progress, UI.UiSkin skin)
        {
            var menu = partie.GetComponent<UI.ClothesShopMenu>();
            if (menu == null) menu = partie.AddComponent<UI.ClothesShopMenu>();
            var so = new SerializedObject(menu);
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_shop").objectReferenceValue = Object.FindAnyObjectByType<World.ClothesShopBuilding>();
            so.FindProperty("_catalog").objectReferenceValue = CreateOrUpdate();
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
