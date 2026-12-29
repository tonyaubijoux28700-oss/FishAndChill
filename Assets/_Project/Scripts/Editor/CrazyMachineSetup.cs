using FishAndChill.Collection;
using FishAndChill.Pets;
using FishAndChill.Player;
using FishAndChill.Story;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Installe la fin de la « Visite de l'île » sur l'objet « Partie » : la machine à capsules devenue folle
    /// (<see cref="CrazyMachine"/>) et son jeu du panier (<see cref="CapsuleRush"/>). Après <see cref="PetHuntSetup"/> et <see cref="OutfitSetup"/>.
    /// </summary>
    public static class CrazyMachineSetup
    {
        private const string Folder = "Assets/_Project/Art/UI/Capsules/Folle";
        private const int Colors = 5;

        public static void Install(GameObject partie, PlayerMovement player, PlayerProgress progress, UiSkin skin)
        {
            PixelArt.EnsureFolder(Folder);
            Sprite Art(string name, Color[,] pixels) => PixelArt.Save($"{Folder}/{name}.png", pixels, VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0.5f));

            var shop = Object.FindAnyObjectByType<ClothesShopBuilding>();
            var hunt = partie.GetComponent<PetHunt>();
            var rush = Get<CapsuleRush>(partie);
            var crazy = Get<CrazyMachine>(partie);
            Transform room = GameObject.Find("Boutique de vêtements - Intérieur").transform;

            var so = new SerializedObject(rush);
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_shop").objectReferenceValue = shop;
            so.FindProperty("_words").objectReferenceValue = hunt;
            SerializedProperty capsules = so.FindProperty("_capsules");
            capsules.arraySize = Colors;
            for (int i = 0; i < Colors; i++) capsules.GetArrayElementAtIndex(i).objectReferenceValue = Art($"Capsule_{i}", CapsuleMachineArt.CapsuleArt(i, 0));
            so.FindProperty("_basket").objectReferenceValue = Art("Panier", CrazyMachineArt.Basket());
            so.FindProperty("_sock").objectReferenceValue = Art("Chaussette", CrazyMachineArt.Sock());
            so.FindProperty("_button").objectReferenceValue = Art("Bouton", CrazyMachineArt.Button());
            so.FindProperty("_pan").objectReferenceValue = Art("Casserole", CrazyMachineArt.Pan());
            so.FindProperty("_shadow").objectReferenceValue = Art("Ombre", CrazyMachineArt.Shadow());
            so.FindProperty("_smoke").objectReferenceValue = Art("Fumee", CrazyMachineArt.Smoke());
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(crazy);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_shop").objectReferenceValue = shop;
            so.FindProperty("_camera").objectReferenceValue = Object.FindAnyObjectByType<CameraFollow>();
            so.FindProperty("_dialogue").objectReferenceValue = Object.FindAnyObjectByType<DialogueBox>();
            so.FindProperty("_words").objectReferenceValue = hunt;
            so.FindProperty("_rush").objectReferenceValue = rush;
            so.FindProperty("_capsules").objectReferenceValue = partie.GetComponent<CapsuleMenu>();
            so.FindProperty("_dressing").objectReferenceValue = partie.GetComponent<DressingRoom>();
            so.FindProperty("_machine").objectReferenceValue = room.Find("Machine à capsules");
            so.FindProperty("_keeper").objectReferenceValue = room.Find("Couturière");
            so.FindProperty("_portrait").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Characters/Couturiere_0.png");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Get<T>(GameObject go) where T : Component
        {
            var found = go.GetComponent<T>();
            return found != null ? found : go.AddComponent<T>();
        }
    }
}
