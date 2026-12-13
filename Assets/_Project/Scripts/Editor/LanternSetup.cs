using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Installe la lanterne à lucioles sur l'objet « Partie » : la chasse (<see cref="FireflyHunt"/>) et le halo
    /// (<see cref="LanternHalo"/>), dessins <see cref="FireflyLanternArt"/>. Appelé par <c>PrototypeSetup</c> ; le menu fait la
    /// même chose dans la scène ouverte, avec le mur à outils, sans tout régénérer.
    /// </summary>
    public static class LanternSetup
    {
        private const string Folder = "Assets/_Project/Art/UI/Lanterne";

        public static void Install(GameObject partie, FishingController fishing, PlayerMovement player, DayNightCycle cycle, UiSkin skin)
        {
            PixelArt.EnsureFolder(Folder);
            var center = new Vector2(0.5f, 0.5f);
            Sprite empty = PixelArt.Save($"{Folder}/Lanterne_Vide.png", FireflyLanternArt.Lantern(false), 16, center);
            Sprite full = PixelArt.Save($"{Folder}/Lanterne.png", FireflyLanternArt.Lantern(), 16, center);
            // Pivot aux pieds du pêcheur : la lanterne se trie comme lui devant et derrière les décors.
            Sprite held = PixelArt.Save($"{Folder}/Lanterne_Main.png", FireflyLanternArt.Small(), VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, -9f / 12f));
            var progress = Object.FindAnyObjectByType<PlayerProgress>();

            var hunt = partie.GetComponent<FireflyHunt>();
            if (hunt == null) hunt = partie.AddComponent<FireflyHunt>();
            var so = new SerializedObject(hunt);
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_fishing").objectReferenceValue = fishing;
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_empty").objectReferenceValue = empty;
            so.FindProperty("_full").objectReferenceValue = full;
            so.ApplyModifiedPropertiesWithoutUndo();

            var halo = partie.GetComponent<LanternHalo>();
            if (halo == null) halo = partie.AddComponent<LanternHalo>();
            so = new SerializedObject(halo);
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_fishing").objectReferenceValue = fishing;
            so.FindProperty("_cycle").objectReferenceValue = cycle;
            so.FindProperty("_sprite").objectReferenceValue = held;
            so.FindProperty("_glowMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(
                "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        [MenuItem("FishAndChill/Prototype/Installer la lanterne à lucioles")]
        public static void InstallInOpenScene()
        {
            GameObject partie = GameObject.Find("Partie");
            Install(partie, Object.FindAnyObjectByType<FishingController>(), Object.FindAnyObjectByType<PlayerMovement>(),
                Object.FindAnyObjectByType<DayNightCycle>(), UiSkinSetup.CreateOrUpdate());
            var hud = new SerializedObject(Object.FindAnyObjectByType<InventoryHud>(FindObjectsInactive.Include));
            ToolRackArt.Wire(hud);
            hud.ApplyModifiedPropertiesWithoutUndo();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(partie.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(partie.scene);
        }
    }
}
