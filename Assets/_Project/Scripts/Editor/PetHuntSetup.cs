using FishAndChill.Collection;
using FishAndChill.Pets;
using FishAndChill.Player;
using FishAndChill.Story;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Installe la quête « Visite de l'île » sur l'objet « Partie » : la vendeuse (<see cref="PetSeller"/>), les cachettes
    /// (<see cref="PetHunt"/>) et le choix de l'animal (<see cref="PetChoiceMenu"/>), avec leurs dessins
    /// (<see cref="RunawayArt"/>). Appelé par <c>PrototypeSetup</c> ; le menu fait la même chose dans la scène ouverte.
    /// </summary>
    public static class PetHuntSetup
    {
        private const string Folder = "Assets/_Project/Art/Animaux/Fuite";
        private const string Characters = "Assets/_Project/Art/Characters";

        /// <summary>La vendeuse : rousse à queue de cheval, fleur dans les cheveux, t-shirt jaune, tablier vert d'eau.</summary>
        private static readonly CharacterLook Look = new CharacterLook { Skin = 0, HairStyle = 4, HairColor = 3, Hat = 0, Top = 1, TopColor = 2, Bottom = 5 };

        private static NpcExtras Extras => new NpcExtras
        {
            Apron = new Color(0.36f, 0.76f, 0.70f), HairFlower = new Color(0.98f, 0.95f, 0.86f), Pants = new Color(0.30f, 0.42f, 0.62f),
        };

        /// <summary>De face (0 à 2), pour son comptoir aussi.</summary>
        public static Color[,] Seller(int frame) => CharacterPainter.Front(Look, Extras, frame, false);

        public static void Install(GameObject partie, PlayerMovement player, PlayerProgress progress, UiSkin skin)
        {
            PixelArt.EnsureFolder(Folder);
            var foot = new Vector2(0.5f, 0f);
            Sprite Art(string name, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{Folder}/{name}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

            var dialogue = Object.FindAnyObjectByType<DialogueBox>();
            var shop = Object.FindAnyObjectByType<PetShopBuilding>();
            var store = Object.FindAnyObjectByType<ShopBuilding>();
            var lighthouse = Object.FindAnyObjectByType<LighthouseTop>();
            Vector2 granny = GameObject.Find("Maison d'habitant 3").transform.position;

            var hunt = Get<PetHunt>(partie);
            var seller = Get<PetSeller>(partie);
            var choice = Get<PetChoiceMenu>(partie);

            var so = new SerializedObject(hunt);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_dialogue").objectReferenceValue = dialogue;
            so.FindProperty("_skin").objectReferenceValue = skin;
            // Dans la rue du port, devant la boutique ; sur le toit de Mamie Rose ; sur la plage à l'ouest du phare.
            so.FindProperty("_barrelFrom").vector2Value = store.OutsideDoor + new Vector2(5.5f, -1.4f);
            so.FindProperty("_barrelTo").vector2Value = store.OutsideDoor + new Vector2(-3.5f, -1.4f);
            so.FindProperty("_roof").vector2Value = granny + new Vector2(-1.15f, 2.15f);
            so.FindProperty("_yard").vector2Value = granny + new Vector2(0f, -1.6f);
            Vector2 beach = lighthouse.transform.position;
            so.FindProperty("_rockHome").vector2Value = beach + new Vector2(-12.8f, -4.1f);
            so.FindProperty("_rockMaxX").floatValue = beach.x - 6f;
            var barrelPivot = new Vector2(0.5f, 2f / 48f);
            Set(so.FindProperty("_barrelWalk"), RunawayArt.BarrelFrames, f => Art($"Tonneau_Marche_{f}", RunawayArt.WalkingBarrel(f), barrelPivot));
            Set(so.FindProperty("_barrelStill"), 2, f => Art($"Tonneau_Fige_{f}", RunawayArt.StillBarrel(f), barrelPivot));
            so.FindProperty("_barrelEmpty").objectReferenceValue = Art("Tonneau_Vide", RunawayArt.EmptyBarrel(), barrelPivot);
            so.FindProperty("_mast").objectReferenceValue = Art("Girouette_Mat", RunawayArt.Mast(), foot);
            so.FindProperty("_arrow").objectReferenceValue = Art("Girouette_Fleche", RunawayArt.Arrow(), foot);
            so.FindProperty("_egg").objectReferenceValue = Art("Oeuf", RunawayArt.Egg(), new Vector2(0.5f, 0.5f));
            so.FindProperty("_worm").objectReferenceValue = Art("Ver", RunawayArt.Worm(), foot);
            so.FindProperty("_rock").objectReferenceValue = Art("Rocher_Etoile", RunawayArt.Rock(), foot);
            so.FindProperty("_heart").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/Bulle_Coeur.png");
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(seller);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_aquarium").objectReferenceValue = Object.FindAnyObjectByType<AquariumBuilding>();
            so.FindProperty("_shop").objectReferenceValue = shop;
            so.FindProperty("_dialogue").objectReferenceValue = dialogue;
            so.FindProperty("_hunt").objectReferenceValue = hunt;
            so.FindProperty("_choice").objectReferenceValue = choice;
            Set(so.FindProperty("_sprites"), 9, f => PixelArt.Save($"{Characters}/Vendeuse_{new[] { "Face", "Dos", "Cote" }[f / 3]}_{f % 3}.png",
                f < 3 ? Seller(f) : f < 6 ? CharacterPainter.Front(Look, Extras, f - 3, true) : CharacterPainter.Side(Look, Extras, f - 6), TileArt.Size, CharacterArt.Pivot));
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(choice);
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Get<T>(GameObject go) where T : Component
        {
            var found = go.GetComponent<T>();
            return found != null ? found : go.AddComponent<T>();
        }

        private static void Set(SerializedProperty list, int count, System.Func<int, Sprite> save)
        {
            list.arraySize = count;
            for (int i = 0; i < count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = save(i);
        }

        [MenuItem("FishAndChill/Prototype/Installer la visite de l'île")]
        public static void InstallInOpenScene()
        {
            GameObject partie = GameObject.Find("Partie");
            if (partie == null || EditorApplication.isPlaying)
            {
                Debug.LogWarning("Visite de l'île : ouvrir la scène du jeu, hors du mode Play.");
                return;
            }

            // La vendeuse remplace aussi l'image derrière le comptoir.
            PixelArt.Save($"{Characters}/Vendeur_Animalerie.png", Seller(0), TileArt.Size, CharacterArt.Pivot);
            Install(partie, Object.FindAnyObjectByType<PlayerMovement>(), Object.FindAnyObjectByType<PlayerProgress>(), UiSkinSetup.CreateOrUpdate());
            CardDuelSetup.Install(partie, Object.FindAnyObjectByType<PlayerMovement>(), Object.FindAnyObjectByType<PlayerProgress>(), UiSkinSetup.CreateOrUpdate());
            CrazyMachineSetup.Install(partie, Object.FindAnyObjectByType<PlayerMovement>(), Object.FindAnyObjectByType<PlayerProgress>(), UiSkinSetup.CreateOrUpdate());
            EditorSceneManager.MarkSceneDirty(partie.scene);
            EditorSceneManager.SaveScene(partie.scene);
        }
    }
}
