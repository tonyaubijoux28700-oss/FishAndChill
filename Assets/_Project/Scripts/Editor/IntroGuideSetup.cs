using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Pose le guide de l'introduction (<see cref="IntroGuide"/>) sur l'objet « Partie » ; appelé par <c>PrototypeSetup</c>.</summary>
    public static class IntroGuideSetup
    {
        private const string Ui = "Assets/_Project/Art/UI";

        public static void Install(GameObject partie, FishingController fishing, PlayerMovement player, DayNightCycle cycle, UiSkin skin, PlayerProgress progress)
        {
            var guide = partie.GetComponent<IntroGuide>();
            if (guide == null) guide = partie.AddComponent<IntroGuide>();
            var so = new SerializedObject(guide);
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_fishing").objectReferenceValue = fishing;
            so.FindProperty("_cycle").objectReferenceValue = cycle;
            so.FindProperty("_weather").objectReferenceValue = Object.FindAnyObjectByType<WeatherSystem>();
            so.FindProperty("_minimap").objectReferenceValue = Object.FindAnyObjectByType<Minimap>();
            so.FindProperty("_map").objectReferenceValue = Object.FindAnyObjectByType<WorldMap>();
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_lock").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>($"{Ui}/Licences/Cadenas.png");
            string[] icons = { "IconeCanne", "IconeAquarium", "IconeBoutique", "IconeMaison", "Bulle_Commande", "IconePhare", "IconeLaboratoire", "IconeMaison" };
            SerializedProperty list = so.FindProperty("_icons");
            list.arraySize = icons.Length;
            for (int i = 0; i < icons.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>($"{Ui}/{icons[i]}.png");
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
