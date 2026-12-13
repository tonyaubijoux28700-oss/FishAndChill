using FishAndChill.Collection;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Pose le bocal de la Dr Hina Teva sur son bureau (<see cref="LabJar"/>, dessins <see cref="LabBaitArt"/>). Appelé par
    /// <c>MapSetup</c> ; le menu l'installe dans la scène ouverte, avec l'appât du labo, sans tout régénérer.
    /// </summary>
    public static class LabJarSetup
    {
        private const string Folder = "Assets/_Project/Art/Buildings/Laboratoire";

        /// <summary>Milieu du bocal et bas du bocal, depuis le pied du bureau (pixels).</summary>
        private static readonly Vector2 OnDesk = new Vector2(53f, 35f);

        public static void Build(LabBuilding lab, Transform room)
        {
            PixelArt.EnsureFolder(Folder);
            int ppu = VolumeCanvas.PixelsPerUnit;
            // Le pivot est au pied du bureau : le bocal se trie avec lui, devant la scientifique et derrière le pêcheur.
            var pivot = new Vector2(0.5f, -OnDesk.y / LabBaitArt.JarHeight);
            var levels = new Sprite[CritterStudy.JarSize + 1];
            for (int i = 0; i < levels.Length; i++)
            {
                levels[i] = PixelArt.Save($"{Folder}/Bocal_{i}.png", LabBaitArt.Jar((float)i / CritterStudy.JarSize), ppu, pivot);
            }

            Transform existing = room.Find("Bocal");
            GameObject jar = existing != null ? existing.gameObject : new GameObject("Bocal");
            jar.transform.SetParent(room, false);
            jar.transform.position = lab.DeskSpot + new Vector2(OnDesk.x / ppu, -0.01f);
            var renderer = jar.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = jar.AddComponent<SpriteRenderer>();
            renderer.sprite = levels[0];
            renderer.sortingOrder = 10;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            Transform desk = room.Find("Bureau");
            if (desk != null) renderer.sharedMaterial = desk.GetComponent<SpriteRenderer>().sharedMaterial;

            var view = jar.GetComponent<LabJar>();
            if (view == null) view = jar.AddComponent<LabJar>();
            var so = new SerializedObject(view);
            SerializedProperty list = so.FindProperty("_levels");
            list.arraySize = levels.Length;
            for (int i = 0; i < levels.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        [MenuItem("FishAndChill/Prototype/Installer le bocal et l'appât du labo")]
        public static void InstallInOpenScene()
        {
            BaitSetup.CreateOrUpdate();
            var lab = Object.FindAnyObjectByType<LabBuilding>();
            Build(lab, GameObject.Find("Laboratoire - Intérieur").transform);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lab.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lab.gameObject.scene);
        }
    }
}
