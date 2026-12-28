using FishAndChill.Collection;
using FishAndChill.Pets;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les animaux de compagnie (<see cref="PetDefinition"/> et <see cref="PetCatalog"/> dans <c>Data/Animaux/</c>, images
    /// <see cref="PetArt"/> dans <c>Art/Animaux/</c>), puis leur pose dans la scène : l'animal qui suit le joueur
    /// (<see cref="PetFollower"/>) et la boutique du vendeur (<see cref="UI.PetShopMenu"/>).
    /// </summary>
    public static class PetSetup
    {
        private const string DataFolder = "Assets/_Project/Data/Animaux";
        private const string ArtFolder = "Assets/_Project/Art/Animaux";

        public static PetCatalog CreateOrUpdate()
        {
            PixelArt.EnsureFolder(DataFolder);
            PixelArt.EnsureFolder(ArtFolder);
            PetDefinition cat = Save("chat", "Chat", PetKind.Cat, PetArt.Kind.Cat, 300, "Les poissons mordent un peu plus vite.",
                0.85f, 1f, 0f, false);
            PetDefinition dog = Save("bouledogue", "Bouledogue", PetKind.Dog, PetArt.Kind.Dog, 300, "Trouve parfois quelques pièces en se promenant avec toi.",
                1f, 1f, 1f / 75f, false);
            PetDefinition parrot = Save("perroquet", "Perroquet", PetKind.Parrot, PetArt.Kind.Parrot, 800, "Repère les poissons rares : un peu plus de chances d'en attraper.",
                1f, 1.35f, 0f, true);
            PetDefinition penguin = Save("manchot", "Manchot", PetKind.Penguin, PetArt.Kind.Penguin, 800, "Le marchand t'achète tes poissons 20 % plus cher.",
                1f, 1f, 0f, false, sell: 1.2f);
            PetDefinition crocodile = Save("crocodile", "Crocodile", PetKind.Crocodile, PetArt.Kind.Crocodile, 1000, "Les poissons que tu attrapes sont souvent plus gros.",
                1f, 1f, 0f, false, sizeBias: 1.8f);
            PetDefinition spider = Save("araignee", "Grosse araignée", PetKind.Spider, PetArt.Kind.Spider, 600, "Sa toile t'aide au combat : zone de réussite plus large.",
                1f, 1f, 0f, false, zone: 1.2f);
            PetDefinition turtle = Save("tortue", "Tortue", PetKind.Turtle, PetArt.Kind.Turtle, 350, "Calme comme tout : pendant le combat, le curseur va moins vite.",
                1f, 1f, 0f, false, cursor: 0.8f);
            PetDefinition bat = Save("chauvesouris", "Chauve-souris", PetKind.Bat, PetArt.Kind.Bat, 600, "Voit dans le noir : la nuit, les poissons rares mordent deux fois plus.",
                1f, 1f, 0f, true, nightRare: 2f);
            PetDefinition toucan = Save("toucan", "Toucan", PetKind.Toucan, PetArt.Kind.Toucan, 800, "Repère ce qui flotte : plus de bouteilles et de fragments d'artefact.",
                1f, 1f, 0f, true, surprise: 1.6f);
            PetDefinition hen = Save("poule", "Poule", PetKind.Hen, PetArt.Kind.Hen, 250, "Picore en se promenant avec toi : trouve parfois des appâts.",
                1f, 1f, 0f, false, baitChance: 1f / 60f);
            PetDefinition mole = Save("taupe", "Taupe", PetKind.Mole, PetArt.Kind.Mole, 350, "Creuse en se promenant avec toi : déterre parfois une bonne poignée de pièces.",
                1f, 1f, 1f / 90f, false, coinMin: 10, coinMax: 30, move: "Creuse sous terre en te suivant et sort la tête quand tu t'arrêtes.");
            PetDefinition mantis = Save("mante", "Mante religieuse", PetKind.Mantis, PetArt.Kind.Mantis, 600, "Précise comme une chasseuse : zone de réussite du combat bien plus large.",
                1f, 1f, 0f, false, zone: 1.25f, move: "Te suit à petits pas saccadés et s'assoit à côté de toi quand tu pêches.");
            PetDefinition snail = Save("escargot", "Escargot", PetKind.Snail, PetArt.Kind.Snail, 250, "Adore la pluie : sous la pluie, les poissons rares mordent deux fois plus.",
                1f, 1f, 0f, false, rainRare: 2f, move: "Glisse derrière toi (étonnamment vite) et s'installe à côté de toi quand tu pêches.");
            PetDefinition chameleon = Save("cameleon", "Caméléon", PetKind.Chameleon, PetArt.Kind.Chameleon, 800, "Se fond dans le décor : les poissons mordent un peu plus vite, et les rares un peu plus souvent.",
                0.9f, 1.15f, 0f, false, move: "Te suit partout et prend la couleur du sol : herbe, sable, roche ou plancher.", skins: PetArtExotic.ChameleonSkins - 1);
            PetDefinition hummingbird = Save("colibri", "Colibri", PetKind.Hummingbird, PetArt.Kind.Hummingbird, 600, "Vif comme l'éclair : le jour, les poissons rares mordent bien plus.",
                1f, 1f, 0f, true, dayRare: 1.6f, move: "Vole à hauteur d'épaule en faisant du sur-place, et se pose sur ton chapeau.");
            PetDefinition octopus = Save("poulpe", "Poulpe", PetKind.Octopus, PetArt.Kind.Octopus, 1200, "Ses huit bras rattrapent parfois un poisson qui s'échappe (pas quand la ligne casse).",
                1f, 1f, 0f, false, escape: 0.33f, move: "Rampe sur ses bras, la tête dans un bocal d'eau, et s'assoit à côté de toi quand tu pêches.");
            PetDefinition rat = Save("rat", "Rat", PetKind.Rat, PetArt.Kind.Rat, 250, "Fouine partout : trouve souvent quelques pièces en se promenant avec toi.",
                1f, 1f, 1f / 40f, false, coinMin: 2, coinMax: 6, move: "Trottine derrière toi et s'assoit à côté de toi quand tu pêches.");
            PetDefinition frog = Save("grenouille", "Grenouille verte", PetKind.Frog, PetArt.Kind.Frog, 300, "Gobe des insectes en sautant : te rapporte souvent des appâts.",
                1f, 1f, 0f, false, baitChance: 1f / 40f, move: "Te suit par petits bonds et s'assoit à côté de toi quand tu pêches.");
            PetDefinition axolotl = Save("axolotl", "Axolotl", PetKind.Axolotl, PetArt.Kind.Axolotl, 1500, "Porte-bonheur des collectionneurs : les espèces jamais pêchées mordent plus souvent.",
                1f, 1f, 0f, false, newSpecies: 1.5f, move: "Nage dans un bocal rond qui roule derrière toi.");
            PetDefinition platypus = Save("ornithorynque", "Ornithorynque", PetKind.Platypus, PetArt.Kind.Platypus, 1000, "Sent les poissons sous l'eau : ils mordent bien plus vite.",
                0.75f, 1f, 0f, false, move: "Se dandine derrière toi et s'assoit à côté de toi quand tu pêches.");
            PetDefinition scorpion = Save("scorpion", "Scorpion", PetKind.Scorpion, PetArt.Kind.Scorpion, 800, "Fouille le sable : plus de bouteilles et de fragments d'artefact.",
                1f, 1f, 0f, false, surprise: 1.4f, move: "Te suit, la queue dressée, et s'assoit à côté de toi quand tu pêches.");
            PetDefinition kakapo = Save("kakapo", "Kakapo", PetKind.Kakapo, PetArt.Kind.Kakapo, 1000, "Oiseau de nuit : la nuit, les rares mordent plus ; et les poissons mordent un peu plus vite.",
                0.9f, 1f, 0f, false, nightRare: 1.5f, move: "Ce perroquet ne vole pas : il te suit en se dandinant.");
            PetDefinition beetle = Save("scarabee", "Scarabée rhinocéros", PetKind.Beetle, PetArt.Kind.Beetle, 800, "Costaud : prises plus grosses, et le curseur du combat va un peu moins vite.",
                1f, 1f, 0f, false, sizeBias: 1.5f, cursor: 0.9f, move: "Te suit d'un pas lourd et s'assoit à côté de toi quand tu pêches.");

            string path = $"{DataFolder}/Animaux.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<PetCatalog>(path);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<PetCatalog>();
                AssetDatabase.CreateAsset(catalog, path);
            }

            var so = new SerializedObject(catalog);
            SerializedProperty list = so.FindProperty("_pets");
            PetDefinition[] pets =
            {
                cat, dog, parrot, penguin, crocodile, spider, turtle, bat, toucan, hen,
                mole, mantis, snail, chameleon, hummingbird, octopus, rat, frog, axolotl, platypus, scorpion, kakapo, beetle,
            };
            list.arraySize = pets.Length;
            for (int i = 0; i < pets.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = pets[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        private static PetDefinition Save(string id, string displayName, PetKind kind, PetArt.Kind art, int price, string bonus,
            float biteWait, float rare, float coinChance, bool flies, float sell = 1f, float sizeBias = 1f, float zone = 1f,
            float cursor = 1f, float nightRare = 1f, float surprise = 1f, float baitChance = 0f, int coinMin = 5, int coinMax = 15,
            float rainRare = 1f, float dayRare = 1f, float newSpecies = 1f, float escape = 0f, string move = "", int skins = 0)
        {
            string path = $"{DataFolder}/{displayName}.asset";
            var pet = AssetDatabase.LoadAssetAtPath<PetDefinition>(path);
            if (pet == null)
            {
                pet = ScriptableObject.CreateInstance<PetDefinition>();
                AssetDatabase.CreateAsset(pet, path);
            }

            // Le perroquet vole : ses images sont posées plus haut que son point de suivi (pivot sous les pattes).
            Vector2 pivot = flies ? new Vector2(0.5f, -0.55f) : PetArt.Pivot;
            Sprite Frame(PetArt.Facing facing, int frame) =>
                PixelArt.Save($"{ArtFolder}/{displayName}_{facing}_{frame}.png", PetArt.Draw(art, facing, frame), CharacterSprites.PixelsPerUnit, pivot);

            var so = new SerializedObject(pet);
            so.FindProperty("_id").stringValue = id;
            so.FindProperty("_displayName").stringValue = displayName;
            so.FindProperty("_kind").enumValueIndex = (int)kind;
            so.FindProperty("_price").intValue = price;
            so.FindProperty("_bonusText").stringValue = bonus;
            so.FindProperty("_biteWaitFactor").floatValue = biteWait;
            so.FindProperty("_rareMultiplier").floatValue = rare;
            so.FindProperty("_coinChancePerSecond").floatValue = coinChance;
            so.FindProperty("_coinMin").intValue = coinMin;
            so.FindProperty("_coinMax").intValue = coinMax;
            so.FindProperty("_sellFactor").floatValue = sell;
            so.FindProperty("_sizeBias").floatValue = sizeBias;
            so.FindProperty("_zoneFactor").floatValue = zone;
            so.FindProperty("_cursorFactor").floatValue = cursor;
            so.FindProperty("_nightRareMultiplier").floatValue = nightRare;
            so.FindProperty("_surpriseFactor").floatValue = surprise;
            so.FindProperty("_baitChancePerSecond").floatValue = baitChance;
            so.FindProperty("_rainRareMultiplier").floatValue = rainRare;
            so.FindProperty("_dayRareMultiplier").floatValue = dayRare;
            so.FindProperty("_newSpeciesMultiplier").floatValue = newSpecies;
            so.FindProperty("_escapeSaveChance").floatValue = escape;
            so.FindProperty("_moveText").stringValue = move;
            so.FindProperty("_flies").boolValue = flies;
            foreach ((string field, PetArt.Facing facing) in new[] { ("_down", PetArt.Facing.Down), ("_up", PetArt.Facing.Up), ("_side", PetArt.Facing.Side) })
            {
                SerializedProperty frames = so.FindProperty(field);
                frames.arraySize = 3;
                for (int f = 0; f < 3; f++) frames.GetArrayElementAtIndex(f).objectReferenceValue = Frame(facing, f);
            }

            // L'attente, de face (le perroquet est perché sur la tête du pêcheur : pivot sous ses pattes).
            SerializedProperty idle = so.FindProperty("_idle");
            idle.arraySize = 2;
            for (int f = 0; f < 2; f++)
            {
                idle.GetArrayElementAtIndex(f).objectReferenceValue =
                    PixelArt.Save($"{ArtFolder}/{displayName}_Attente_{f}.png", PetArt.DrawIdle(art, f), CharacterSprites.PixelsPerUnit, PetArt.Pivot);
            }

            // Les autres couleurs (le caméléon : sable, roche, plancher), mêmes images.
            SerializedProperty skinList = so.FindProperty("_skins");
            skinList.arraySize = skins;
            for (int k = 0; k < skins; k++)
            {
                SerializedProperty skin = skinList.GetArrayElementAtIndex(k);
                int variant = k + 1;
                foreach ((string field, PetArt.Facing facing) in new[] { ("_down", PetArt.Facing.Down), ("_up", PetArt.Facing.Up), ("_side", PetArt.Facing.Side) })
                {
                    SerializedProperty frames = skin.FindPropertyRelative(field);
                    frames.arraySize = 3;
                    for (int f = 0; f < 3; f++)
                    {
                        frames.GetArrayElementAtIndex(f).objectReferenceValue = PixelArt.Save($"{ArtFolder}/{displayName}_{variant}_{facing}_{f}.png",
                            PetArt.Draw(art, facing, f, variant), CharacterSprites.PixelsPerUnit, pivot);
                    }
                }

                SerializedProperty skinIdle = skin.FindPropertyRelative("_idle");
                skinIdle.arraySize = 2;
                for (int f = 0; f < 2; f++)
                {
                    skinIdle.GetArrayElementAtIndex(f).objectReferenceValue = PixelArt.Save($"{ArtFolder}/{displayName}_{variant}_Attente_{f}.png",
                        PetArt.DrawIdle(art, f, variant), CharacterSprites.PixelsPerUnit, PetArt.Pivot);
                }
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            return pet;
        }

        /// <summary>L'animal qui suit le joueur, et la boutique du vendeur sur l'objet « Partie ».</summary>
        public static void Place(GameObject partie, PlayerMovement player, PlayerProgress progress, UI.UiSkin skin)
        {
            GameObject follower = GameObject.Find("Animal de compagnie");
            if (follower == null) follower = new GameObject("Animal de compagnie");
            var renderer = follower.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = follower.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 10;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            follower.transform.position = player.transform.position + Vector3.left * 0.8f;
            var pet = follower.GetComponent<PetFollower>();
            if (pet == null) pet = follower.AddComponent<PetFollower>();
            var petSo = new SerializedObject(pet);
            petSo.FindProperty("_player").objectReferenceValue = player;
            petSo.FindProperty("_progress").objectReferenceValue = progress;
            petSo.FindProperty("_coinBubble").objectReferenceValue =
                PixelArt.Save("Assets/_Project/Art/UI/Bulle_Piece.png", BubbleArt.Coin(), CharacterSprites.PixelsPerUnit, BubbleArt.ExclamationPivot);
            petSo.FindProperty("_baitBubble").objectReferenceValue =
                PixelArt.Save("Assets/_Project/Art/UI/Bulle_Ver.png", BubbleArt.Worm(), CharacterSprites.PixelsPerUnit, BubbleArt.ExclamationPivot);
            petSo.FindProperty("_heartBubble").objectReferenceValue =
                PixelArt.Save("Assets/_Project/Art/UI/Bulle_Coeur.png", BubbleArt.Heart(), CharacterSprites.PixelsPerUnit, BubbleArt.ExclamationPivot);
            petSo.FindProperty("_fishing").objectReferenceValue = Object.FindAnyObjectByType<Fishing.FishingController>();
            petSo.FindProperty("_map").objectReferenceValue = Object.FindAnyObjectByType<World.WorldMap>();
            petSo.ApplyModifiedPropertiesWithoutUndo();

            // Tourné vers l'animal, E le caresse : c'est l'inventaire qui reçoit la touche et la lui passe.
            var hud = partie.GetComponent<UI.InventoryHud>();
            if (hud != null)
            {
                var hudSo = new SerializedObject(hud);
                hudSo.FindProperty("_pet").objectReferenceValue = pet;
                hudSo.ApplyModifiedPropertiesWithoutUndo();
            }

            var menu = partie.GetComponent<UI.PetShopMenu>();
            if (menu == null) menu = partie.AddComponent<UI.PetShopMenu>();
            var menuSo = new SerializedObject(menu);
            menuSo.FindProperty("_skin").objectReferenceValue = skin;
            menuSo.FindProperty("_player").objectReferenceValue = player;
            menuSo.FindProperty("_progress").objectReferenceValue = progress;
            menuSo.FindProperty("_shop").objectReferenceValue = Object.FindAnyObjectByType<PetShopBuilding>();
            menuSo.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
