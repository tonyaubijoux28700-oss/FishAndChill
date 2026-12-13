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
    /// La quête des fossiles dans la scène : dessins du rocher et du premier fossile (<c>Art/Fossiles/</c>), le
    /// <see cref="FossilSite"/> et la fouille (<see cref="FossilDigGame"/>) sur l'objet « Partie », reliés au labo. Appelé par
    /// la génération de la scène ; peut aussi se relancer seul sur la scène ouverte.
    /// </summary>
    public static class FossilSetup
    {
        private const string Folder = "Assets/_Project/Art/Fossiles";
        private const string Tools = "Assets/_Project/Art/UI/Outils";

        public static void Install(GameObject partie, UiSkin skin)
        {
            PixelArt.EnsureFolder(Folder);
            var pivot = new Vector2(0.5f, 4f / FossilArt.RockHeight);
            Sprite rock = PixelArt.Save($"{Folder}/Rocher.png", FossilArt.Rock(false), VolumeCanvas.PixelsPerUnit, pivot);
            Sprite broken = PixelArt.Save($"{Folder}/Rocher_Fendu.png", FossilArt.Rock(true), VolumeCanvas.PixelsPerUnit, pivot);
            var chestPivot = new Vector2(0.5f, (float)FossilArt.ChestFoot / FossilArt.ChestHeight);
            Sprite chestClosed = PixelArt.Save($"{Folder}/Coffre.png", FossilArt.Chest(false), VolumeCanvas.PixelsPerUnit, chestPivot);
            Sprite chestOpen = PixelArt.Save($"{Folder}/Coffre_Ouvert.png", FossilArt.Chest(true), VolumeCanvas.PixelsPerUnit, chestPivot);
            string fossilPath = $"{Folder}/Ammonite.png";
            PixelArt.Save(fossilPath, PrehistoricArt.Fossil(FossilHunt.FirstFossil), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            // La fouille lit les pixels du fossile pour savoir où il est pris dans la roche.
            if (AssetImporter.GetAtPath(fossilPath) is TextureImporter importer && !importer.isReadable)
            {
                importer.isReadable = true;
                importer.SaveAndReimport();
            }

            Sprite fossil = AssetDatabase.LoadAssetAtPath<Sprite>(fossilPath);
            Sprite hammer = AssetDatabase.LoadAssetAtPath<Sprite>($"{Tools}/Marteau.png");
            Sprite brush = AssetDatabase.LoadAssetAtPath<Sprite>($"{Tools}/Pinceau.png");
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            var progress = partie.GetComponent<PlayerProgress>();
            var lab = Object.FindAnyObjectByType<LabBuilding>();

            var site = partie.GetComponent<FossilSite>();
            if (site == null) site = partie.AddComponent<FossilSite>();
            var so = new SerializedObject(site);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_fishing").objectReferenceValue = Object.FindAnyObjectByType<FishingController>();
            so.FindProperty("_travel").objectReferenceValue = Object.FindAnyObjectByType<ZoneTravel>();
            so.FindProperty("_map").objectReferenceValue = Object.FindAnyObjectByType<WorldMap>();
            so.FindProperty("_weather").objectReferenceValue = Object.FindAnyObjectByType<WeatherSystem>();
            so.FindProperty("_cycle").objectReferenceValue = Object.FindAnyObjectByType<DayNightCycle>();
            so.FindProperty("_house").objectReferenceValue = Object.FindAnyObjectByType<HouseBuilding>();
            so.FindProperty("_lab").objectReferenceValue = lab;
            so.FindProperty("_dialogue").objectReferenceValue = Object.FindAnyObjectByType<DialogueBox>();
            so.FindProperty("_camera").objectReferenceValue = Object.FindAnyObjectByType<CameraFollow>();
            so.FindProperty("_rock").objectReferenceValue = rock;
            so.FindProperty("_rockBroken").objectReferenceValue = broken;
            so.FindProperty("_hammer").objectReferenceValue = hammer;
            so.FindProperty("_chestClosed").objectReferenceValue = chestClosed;
            so.FindProperty("_chestOpen").objectReferenceValue = chestOpen;
            so.FindProperty("_exclamation").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/Bulle_Commande.png");
            so.ApplyModifiedPropertiesWithoutUndo();

            var game = partie.GetComponent<FossilDigGame>();
            if (game == null) game = partie.AddComponent<FossilDigGame>();
            var gameSo = new SerializedObject(game);
            gameSo.FindProperty("_player").objectReferenceValue = player;
            gameSo.FindProperty("_progress").objectReferenceValue = progress;
            gameSo.FindProperty("_skin").objectReferenceValue = skin;
            gameSo.FindProperty("_fossil").objectReferenceValue = fossil;
            gameSo.FindProperty("_hammer").objectReferenceValue = hammer;
            gameSo.FindProperty("_brush").objectReferenceValue = brush;
            gameSo.ApplyModifiedPropertiesWithoutUndo();

            var labSo = new SerializedObject(lab);
            labSo.FindProperty("_dig").objectReferenceValue = game;
            labSo.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Relance l'installation sur la scène ouverte (sans tout régénérer).</summary>
        [MenuItem("FishAndChill/Prototype/Installer les fossiles")]
        public static void InstallInOpenScene()
        {
            GameObject partie = GameObject.Find("Partie");
            Install(partie, UiSkinSetup.CreateOrUpdate());
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(partie.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(partie.scene);
        }
    }
}
