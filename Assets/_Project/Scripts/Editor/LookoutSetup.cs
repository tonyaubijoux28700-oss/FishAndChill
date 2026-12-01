using FishAndChill.Player;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// L'observation en mer du haut du phare dans la scène : enregistre les dessins (<see cref="LookoutArt"/>) dans
    /// <c>Art/UI/Phare/</c> et pose <see cref="LighthouseLookout"/> sur l'objet « Partie ». Appelé par la génération de la scène.
    /// </summary>
    public static class LookoutSetup
    {
        private const string Folder = "Assets/_Project/Art/UI/Phare";
        private static readonly string[] Lights = { "Jour", "Soir", "Nuit" };

        public static void Install(GameObject partie, PlayerMovement movement, DayNightCycle cycle, UiSkin skin)
        {
            PixelArt.EnsureFolder(Folder);
            var panoramas = new Sprite[3];
            var scopeSeas = new Sprite[3];
            for (int i = 0; i < 3; i++)
            {
                panoramas[i] = PixelArt.Save($"{Folder}/Large_{Lights[i]}.png", LookoutArt.Panorama(i), 16, Vector2.zero);
                scopeSeas[i] = PixelArt.Save($"{Folder}/LongueVue_Mer_{Lights[i]}.png", LookoutArt.ScopeSea(i), 16, Vector2.zero);
            }

            Sprite gallery = PixelArt.Save($"{Folder}/Galerie.png", LookoutArt.Gallery(), 16, Vector2.zero);
            Sprite mask = PixelArt.Save($"{Folder}/LongueVue_Cercle.png", LookoutArt.ScopeMask(), 16, Vector2.zero);

            Color[][,] poses =
            {
                LookoutArt.Back(0), LookoutArt.Back(1), LookoutArt.Spout(0), LookoutArt.Spout(1), LookoutArt.Spout(2),
                LookoutArt.Tail(0), LookoutArt.Tail(1), LookoutArt.Breach(0), LookoutArt.Breach(1), LookoutArt.Breach(2),
                LookoutArt.Splash(0), LookoutArt.Splash(1),
            };
            var near = new Sprite[poses.Length];
            var far = new Sprite[poses.Length];
            var pivot = new Vector2(0.5f, 0f);
            for (int i = 0; i < poses.Length; i++)
            {
                string name = ((WhalePose)i).ToString();
                near[i] = PixelArt.Save($"{Folder}/Baleine_{name}.png", poses[i], 16, pivot);
                far[i] = PixelArt.Save($"{Folder}/Baleine_{name}_Loin.png", LookoutArt.Far(poses[i]), 16, pivot);
            }

            var lookout = partie.GetComponent<LighthouseLookout>();
            if (lookout == null) lookout = partie.AddComponent<LighthouseLookout>();
            var so = new SerializedObject(lookout);
            so.FindProperty("_player").objectReferenceValue = movement;
            so.FindProperty("_cycle").objectReferenceValue = cycle;
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_lighthouse").objectReferenceValue = Object.FindAnyObjectByType<Lighthouse>();
            so.FindProperty("_gallery").objectReferenceValue = gallery;
            so.FindProperty("_scopeMask").objectReferenceValue = mask;
            SetArray(so.FindProperty("_panoramas"), panoramas);
            SetArray(so.FindProperty("_scopeSeas"), scopeSeas);
            SetArray(so.FindProperty("_whaleNear"), near);
            SetArray(so.FindProperty("_whaleFar"), far);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(SerializedProperty list, Sprite[] sprites)
        {
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }
    }
}
