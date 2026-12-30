using FishAndChill.Player;
using FishAndChill.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Installe sur « Partie » les objets reçus qui deviennent des menus (<see cref="KeepsakeGift"/>) et leurs dessins.</summary>
    public static class KeepsakeSetup
    {
        private const string Folder = "Assets/_Project/Art/UI/Objets";

        public static void Install(GameObject partie, PlayerMovement player, UiSkin skin)
        {
            PixelArt.EnsureFolder(Folder);
            var middle = new Vector2(0.5f, 0.5f);
            Sprite Art(string name, Color[,] pixels) => PixelArt.Save($"{Folder}/{name}.png", pixels, VolumeCanvas.PixelsPerUnit, middle);
            var gift = partie.GetComponent<KeepsakeGift>();
            if (gift == null) gift = partie.AddComponent<KeepsakeGift>();
            var so = new SerializedObject(gift);
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_rays").objectReferenceValue = Art("Rayons", KeepsakeArt.Rays());
            so.FindProperty("_glow").objectReferenceValue = Art("Halo", KeepsakeArt.Glow());
            Sprite[] pictures = { Art("Sac", KeepsakeArt.Bag()), Art("Carte", KeepsakeArt.Map()), Art("Journal", KeepsakeArt.Journal()), Art("Carnet", KeepsakeArt.Notebook()) };
            SerializedProperty list = so.FindProperty("_pictures");
            list.arraySize = pictures.Length;
            for (int i = 0; i < pictures.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = pictures[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        [MenuItem("FishAndChill/Prototype/Installer les objets reçus")]
        public static void InstallInScene()
        {
            GameObject partie = GameObject.Find("Partie");
            Install(partie, Object.FindAnyObjectByType<PlayerMovement>(), UiSkinSetup.CreateOrUpdate());
            EditorSceneManager.MarkSceneDirty(partie.scene);
            EditorSceneManager.SaveScene(partie.scene);
        }
    }
}
