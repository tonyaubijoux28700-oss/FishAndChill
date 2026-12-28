using FishAndChill.Collection;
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
                new OutfitCatalog.Entry(Outfit.Raincoat, "Ciré jaune", Rarity.Common, "Long ciré, bottes et suroît : même l'orage n'y peut rien."),
                new OutfitCatalog.Entry(Outfit.Winter, "Pull de Noël", Rarity.Common, "Gros pull à frise, écharpe et bonnet à pompon, tricotés maison."),
                new OutfitCatalog.Entry(Outfit.Explorer, "Explorateur", Rarity.Common, "Chapeau de cuir, foulard rouge et sac à dos, prêt pour la jungle."),
                new OutfitCatalog.Entry(Outfit.Islander, "Fête de Mahana", Rarity.Common, "Paréo rouge, collier et couronne de fleurs fraîches. La tenue de l'île Mahana."),
                new OutfitCatalog.Entry(Outfit.Mountaineer, "Montagnard", Rarity.Common, "Gilet vert, culotte de velours et feutre à plume. La tenue du lac d'Annecy."),
                new OutfitCatalog.Entry(Outfit.Cook, "Cuisinier", Rarity.Common, "Grande toque et tablier déjà taché. Le poisson est frais !"),
                new OutfitCatalog.Entry(Outfit.Detective, "Détective", Rarity.Common, "Imperméable et chapeau mou. Qui a mangé l'appât ?"),
                new OutfitCatalog.Entry(Outfit.Pajamas, "Pyjama", Rarity.Common, "Bonnet à pompon et chaussons. Il paraît que ça mord mieux au réveil."),
                new OutfitCatalog.Entry(Outfit.Yukata, "Yukata", Rarity.Uncommon, "Coton indigo semé de vaguelettes, large ceinture et chapeau de paille."),
                new OutfitCatalog.Entry(Outfit.Diver, "Plongeur", Rarity.Uncommon, "Combinaison, masque relevé, bouteille et palmes. Pour rester au sec."),
                new OutfitCatalog.Entry(Outfit.Turtle, "Tortue verte", Rarity.Uncommon, "La maison sur le dos, sans se presser. La tenue de la Grande Barrière."),
                new OutfitCatalog.Entry(Outfit.Manta, "Raie manta", Rarity.Uncommon, "Deux grandes ailes pour planer entre les atolls. La tenue des Maldives."),
                new OutfitCatalog.Entry(Outfit.Skeleton, "Squelette", Rarity.Uncommon, "Tous les os sont à leur place, promis. La tenue de la Côte des Squelettes."),
                new OutfitCatalog.Entry(Outfit.Cowboy, "Cow-boy", Rarity.Uncommon, "Gilet de vachette et grand chapeau. Le lasso est resté au bateau."),
                new OutfitCatalog.Entry(Outfit.Octopus, "Pieuvre", Rarity.Uncommon, "Huit bras de plus pour tenir la canne."),
                new OutfitCatalog.Entry(Outfit.Mushroom, "Champignon", Rarity.Uncommon, "Un chapeau si large qu'il pêche toujours à l'ombre."),
                new OutfitCatalog.Entry(Outfit.Firefighter, "Pompier", Rarity.Uncommon, "Casque chromé, bandes réfléchissantes et bouteille d'air. L'eau, il connaît."),
                new OutfitCatalog.Entry(Outfit.Captain, "Capitaine", Rarity.Rare, "Boutons dorés, épaulettes et casquette blanche : à vos ordres !"),
                new OutfitCatalog.Entry(Outfit.Tuxedo, "Smoking", Rarity.Rare, "Noeud papillon et haut-de-forme, pour les grandes soirées à l'aquarium."),
                new OutfitCatalog.Entry(Outfit.Macaw, "Ara", Rarity.Rare, "Bec crochu, plumes vives et longue queue bleue. La tenue du fleuve Amazone."),
                new OutfitCatalog.Entry(Outfit.Viking, "Viking", Rarity.Rare, "Col de fourrure, cape bleue et casque à cornes. La tenue des fjords de Norvège."),
                new OutfitCatalog.Entry(Outfit.Ranger, "Rôdeur", Rarity.Rare, "Cape à capuche, arc et carquois : personne ne l'entend arriver."),
                new OutfitCatalog.Entry(Outfit.Magician, "Sorcier", Rarity.Rare, "Robe étoilée, barbe d'écume et chapeau tordu à la lune d'or."),
                new OutfitCatalog.Entry(Outfit.Aviator, "Aviateur", Rarity.Rare, "Bonnet de cuir, grosses lunettes et écharpe au vent."),
                new OutfitCatalog.Entry(Outfit.Pirate, "Pirate", Rarity.Epic, "Manteau galonné d'or, tricorne et bandeau sur l'oeil."),
                new OutfitCatalog.Entry(Outfit.Clownfish, "Poisson-clown", Rarity.Epic, "Trois bandes blanches et des nageoires. Anémone non fournie."),
                new OutfitCatalog.Entry(Outfit.Lobster, "Homard", Rarity.Epic, "De vraies grosses pinces, et des antennes qui dépassent."),
                new OutfitCatalog.Entry(Outfit.Samurai, "Samouraï", Rarity.Epic, "Armure laquée et casque au croissant d'or. La tenue de la baie d'Izu."),
                new OutfitCatalog.Entry(Outfit.PolarBear, "Ours polaire", Rarity.Epic, "Chaud, doux, et de bonne humeur après manger. La tenue de la banquise."),
                new OutfitCatalog.Entry(Outfit.Ronin, "Ronin", Rarity.Epic, "Un sabre long, un court, et plus aucun maître à servir."),
                new OutfitCatalog.Entry(Outfit.Knight, "Chevalier", Rarity.Epic, "Heaume, panache, et un poisson d'or sur le tabard."),
                new OutfitCatalog.Entry(Outfit.Ninja, "Ninja", Rarity.Epic, "Le poisson ne l'a pas vu venir. Toi non plus."),
                new OutfitCatalog.Entry(Outfit.Musketeer, "Mousquetaire", Rarity.Epic, "Un pour tous, tous pour un poisson."),
                new OutfitCatalog.Entry(Outfit.Shark, "Requin", Rarity.Legendary, "Une capuche pleine de dents et un aileron dans le dos."),
                new OutfitCatalog.Entry(Outfit.HardHat, "Scaphandrier", Rarity.Legendary, "Casque de cuivre à hublots et semelles de plomb : la pièce rare."),
                new OutfitCatalog.Entry(Outfit.Dragon, "Dragon de jade", Rarity.Legendary, "Écailles de jade, bois dorés et crinière de feu. La tenue de la baie d'Ha Long."),
                new OutfitCatalog.Entry(Outfit.Cyber, "Cyber", Rarity.Legendary, "Visière, crête de fibres et néons. Pêche connectée."),
                new OutfitCatalog.Entry(Outfit.Astronaut, "Astronaute", Rarity.Legendary, "Un petit pas pour le pêcheur, un grand plouf pour l'humanité."),
                new OutfitCatalog.Entry(Outfit.AbyssKing, "Roi des abysses", Rarity.Legendary, "Couronne de corail, trident, et sa propre lanterne pour les grands fonds."),
                new OutfitCatalog.Entry(Outfit.Centurion, "Centurion", Rarity.Legendary, "Cuirasse dorée et grande crête. Il est venu, il a vu, il a pêché."),
            });

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        /// <summary>Pose dans la scène le dressing, l'écran de la machine à capsules et le rideau qui passe de l'un à l'autre.</summary>
        public static void Place(GameObject partie, PlayerMovement player, PlayerProgress progress, UI.UiSkin skin)
        {
            var menu = partie.GetComponent<UI.DressingRoom>();
            if (menu == null) menu = partie.AddComponent<UI.DressingRoom>();
            var so = new SerializedObject(menu);
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_progress").objectReferenceValue = progress;
            var shop = Object.FindAnyObjectByType<World.ClothesShopBuilding>();
            OutfitCatalog catalog = CreateOrUpdate();
            so.FindProperty("_shop").objectReferenceValue = shop;
            so.FindProperty("_camera").objectReferenceValue = Object.FindAnyObjectByType<World.CameraFollow>();
            so.FindProperty("_catalog").objectReferenceValue = catalog;
            so.FindProperty("_keeper").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Characters/Couturiere_0.png");
            so.FindProperty("_glow").objectReferenceValue = Art("Halo", CapsuleMachineArt.Glow());
            so.FindProperty("_mirrorMask").objectReferenceValue = PixelArt.Save("Assets/_Project/Art/Buildings/Dressing_Miroir.png", DressingRoomArt.MirrorMask(), VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0f));
            so.ApplyModifiedPropertiesWithoutUndo();

            var capsules = partie.GetComponent<UI.CapsuleMenu>();
            if (capsules == null) capsules = partie.AddComponent<UI.CapsuleMenu>();
            so = new SerializedObject(capsules);
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_shop").objectReferenceValue = shop;
            so.FindProperty("_catalog").objectReferenceValue = catalog;
            Fill(so, "_idle", 2, i => Art($"Machine_{i}", CapsuleMachineArt.Machine(0, false, i)));
            Fill(so, "_turning", CapsuleMachineArt.Turns, i => Art($"Machine_Tour_{i}", CapsuleMachineArt.Machine(i, true)));
            Fill(so, "_capsules", 15, i => Art($"Capsule_{i / 3}_{i % 3}", CapsuleMachineArt.CapsuleArt(i / 3, i % 3)));
            so.FindProperty("_stage").objectReferenceValue = Art("Decor", DressingRoomArt.Stage());
            so.FindProperty("_ring").objectReferenceValue = Art("Anneau", CapsuleMachineArt.Ring());
            so.FindProperty("_ticket").objectReferenceValue = Art("Ticket", CapsuleMachineArt.Ticket());
            so.FindProperty("_rays").objectReferenceValue = Art("Rayons", CapsuleMachineArt.Rays());
            so.FindProperty("_glow").objectReferenceValue = Art("Halo", CapsuleMachineArt.Glow());
            so.ApplyModifiedPropertiesWithoutUndo();

            var wipe = partie.GetComponent<UI.CurtainWipe>();
            if (wipe == null) wipe = partie.AddComponent<UI.CurtainWipe>();
            so = new SerializedObject(wipe);
            so.FindProperty("_curtain").objectReferenceValue = Art("Rideau", DressingRoomArt.Curtain());
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Sprite Art(string name, Color[,] pixels) => PixelArt.Save($"Assets/_Project/Art/UI/Capsules/{name}.png", pixels, VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);

        private static void Fill(SerializedObject so, string property, int count, System.Func<int, Sprite> art)
        {
            SerializedProperty list = so.FindProperty(property);
            list.arraySize = count;
            for (int i = 0; i < count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = art(i);
        }
    }
}
