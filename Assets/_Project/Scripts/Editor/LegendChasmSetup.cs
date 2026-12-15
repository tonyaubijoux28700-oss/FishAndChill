using System.Linq;
using FishAndChill.Collection;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le Gouffre dans la scène. <see cref="BuildRoom"/> (appelé par <c>MapSetup</c>) pose l'eau, la roche, le sol et les socles
    /// (<see cref="LegendChasmArt"/>) ; <see cref="Assign"/> (appelé par <c>PrototypeSetup</c>) relie les légendes et la progression.
    /// </summary>
    public static class LegendChasmSetup
    {
        private const string Folder = "Assets/_Project/Art/Buildings/Laboratoire/Gouffre";
        private const string RoomName = "Laboratoire - Gouffre";

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        private static SpriteRenderer Put(Transform parent, string name, Vector2 at, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        public static void BuildRoom(LabBuilding lab)
        {
            PixelArt.EnsureFolder(Folder);
            foreach (string name in new[] { RoomName, "Laboratoire - Salle des spécimens" })   // la salle aux tubes d'avant
            {
                GameObject old = GameObject.Find(name);
                if (old != null) Object.DestroyImmediate(old);
            }

            var roomObject = new GameObject(RoomName);
            Transform room = roomObject.transform;
            room.position = lab.ChasmOrigin;
            Vector2 middle = Vector2.one * 0.5f;
            Put(room, "Eau du gouffre", Vector2.zero, Save("Eau", LegendChasmArt.Water(), Vector2.zero), -9);
            SpriteRenderer beast = Put(room, "Légende", Vector2.zero, null, -7);
            Put(room, "Roche, baie et sol", Vector2.zero, Save("Grotte", LegendChasmArt.Cave(), Vector2.zero), -5);
            SpriteRenderer ripples = Put(room, "Reflets de l'eau", Vector2.zero, Save("Reflets", LegendChasmArt.Ripples(), Vector2.zero), -4);

            var so = new SerializedObject(roomObject.AddComponent<LegendChasm>());
            so.FindProperty("_lab").objectReferenceValue = lab;
            so.FindProperty("_beast").objectReferenceValue = beast.gameObject.AddComponent<BeastSprite>();
            so.FindProperty("_ripples").objectReferenceValue = ripples;
            so.FindProperty("_bubble").objectReferenceValue = Save("Bulle", LabArt.Bubble(), middle);
            so.FindProperty("_glass").vector2Value = new Vector2(LegendChasmArt.GlassX, LegendChasmArt.Height - LegendChasmArt.GlassY) / VolumeCanvas.PixelsPerUnit;

            Sprite plinth = Save("Socle", LegendChasmArt.Plinth(), new Vector2(0.5f, 0f));
            Sprite glow = Save("Lueur", LegendChasmArt.Glow(), middle);
            SerializedProperty artifacts = so.FindProperty("_artifacts"), glows = so.FindProperty("_glows");
            artifacts.arraySize = glows.arraySize = LabBuilding.StandCount;
            for (int i = 0; i < LabBuilding.StandCount; i++)
            {
                var stand = new GameObject($"Socle {i + 1}");
                stand.transform.SetParent(room, false);
                stand.transform.localPosition = LabBuilding.StandFoot(i);
                stand.AddComponent<SortingGroup>().sortingOrder = 10;
                Put(stand.transform, "Pierre", Vector2.zero, plinth, 0);
                SpriteRenderer light = Put(stand.transform, "Lueur", new Vector2(0f, 1.9f), glow, 1);
                light.color = new Color(1f, 1f, 1f, 0f);
                glows.GetArrayElementAtIndex(i).objectReferenceValue = light;
                artifacts.GetArrayElementAtIndex(i).objectReferenceValue = Put(stand.transform, "Artefact", new Vector2(0f, 1.9f), null, 2);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Une légende par socle, dans l'ordre des légendes.</summary>
        public static void Assign(PlayerProgress progress, LegendFish[] legends)
        {
            var so = new SerializedObject(Object.FindAnyObjectByType<LegendChasm>(FindObjectsInactive.Include));
            so.FindProperty("_progress").objectReferenceValue = progress;
            SerializedProperty list = so.FindProperty("_legends");
            list.arraySize = Mathf.Min(legends.Length, LabBuilding.StandCount);
            for (int i = 0; i < list.arraySize; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = legends[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Refait la salle dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer le Gouffre")]
        public static void InstallInOpenScene()
        {
            var lab = Object.FindAnyObjectByType<LabBuilding>();
            BuildRoom(lab);
            Assign(Object.FindAnyObjectByType<PlayerProgress>(), Object.FindAnyObjectByType<Fishing.FishingController>().Legends.ToArray());
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lab.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(lab.gameObject.scene);
        }
    }
}
