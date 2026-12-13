using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La nurserie dans la scène. <see cref="BuildRoom"/> (appelé par <c>MapSetup</c>) pose la salle, la cuve, les bassins et le
    /// mobilier (<see cref="NurseryArt"/>) ; <see cref="Install"/> (appelé par <c>PrototypeSetup</c>) relie les fiches, la
    /// progression et les écrans (<see cref="NurseryView"/>, sur l'objet « Partie »).
    /// </summary>
    public static class NurserySetup
    {
        private const string Folder = "Assets/_Project/Art/Buildings/Laboratoire/Nurserie";
        private const string RoomName = "Laboratoire - Nurserie";

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) =>
            PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        private static SpriteRenderer Put(Transform parent, string name, Vector2 at, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = at;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return renderer;
        }

        /// <summary>Un meuble fait de plusieurs couches, trié d'un bloc avec le pêcheur.</summary>
        private static Transform Group(Transform room, string name, Vector2 at)
        {
            var go = new GameObject(name);
            go.transform.SetParent(room, false);
            go.transform.localPosition = at;
            go.AddComponent<SortingGroup>().sortingOrder = 10;
            return go.transform;
        }

        public static void BuildRoom(LabBuilding lab)
        {
            PixelArt.EnsureFolder(Folder);
            var foot = new Vector2(0.5f, 0f);
            GameObject old = GameObject.Find(RoomName);
            if (old != null) Object.DestroyImmediate(old);
            var roomObject = new GameObject(RoomName);
            Transform room = roomObject.transform;
            room.position = lab.NurseryOrigin;

            // Le sol et les murs, avec la planche des âges accrochée au-dessus du troisième bassin.
            Color[,] walls = NurseryArt.Room();
            Color[,] chart = NurseryArt.AgeChart(PrehistoricArt.Revived("taniwhasaurus-oweni"));
            NurseryArt.Stamp(walls, chart, 494, NurseryArt.RoomHeight - 66 + chart.GetLength(1) / 2, false);
            Put(room, "Sol et murs", Vector2.zero, Save("Salle", walls, Vector2.zero), -5);
            Put(room, "Étagère à fossiles", LabBuilding.NurseryRackFoot, Save("Etagere", NurseryArt.FossilRack(), foot), 10);
            Put(room, "Table de préparation", LabBuilding.NurseryTableFoot, Save("Table", NurseryArt.PrepTable(), foot), 10);
            Put(room, "Longue-vue sous-marine", LabBuilding.NurseryScopeFoot, Save("LongueVue", HabitatArt.Scope(), foot), 10);

            Transform vat = Group(room, "Cuve de réanimation", LabBuilding.VatFoot);
            Put(vat, "Cuve", Vector2.zero, Save("Cuve", NurseryArt.Vat(null), foot), 0);
            SpriteRenderer fossil = Put(vat, "Fossile", Vector2.zero, null, 1);

            var so = new SerializedObject(roomObject.AddComponent<NurseryRoom>());
            Sprite dark = Save("Bassin_Eteint", NurseryArt.TankBack(2, false), foot);
            Sprite darkFront = Save("Vitre_Eteinte", NurseryArt.TankFront(false), foot);
            so.FindProperty("_lab").objectReferenceValue = lab;
            so.FindProperty("_fossil").objectReferenceValue = fossil;
            so.FindProperty("_darkBack").objectReferenceValue = dark;
            so.FindProperty("_darkFront").objectReferenceValue = darkFront;
            so.FindProperty("_litFront").objectReferenceValue = Save("Vitre", NurseryArt.TankFront(true), foot);
            foreach (string list in new[] { "_litBacks", "_backs", "_babies", "_fronts" }) so.FindProperty(list).arraySize = Nursery.TankCount;
            for (int i = 0; i < Nursery.TankCount; i++)
            {
                int index = i;
                void Set(string list, Object value) => so.FindProperty(list).GetArrayElementAtIndex(index).objectReferenceValue = value;
                Transform tank = Group(room, $"Bassin {i + 1}", LabBuilding.NurseryTankFeet[i]);
                Set("_litBacks", Save($"Bassin_{i + 1}", NurseryArt.TankBack(i, true), foot));
                Set("_backs", Put(tank, "Fond", Vector2.zero, dark, 0));
                Set("_babies", Put(tank, "Petit", Vector2.zero, null, 1));
                Set("_fronts", Put(tank, "Vitre", Vector2.zero, darkFront, 2));
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Refait la salle et ses écrans dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer la nurserie")]
        public static void InstallInOpenScene()
        {
            var lab = Object.FindAnyObjectByType<LabBuilding>();
            GameObject partie = GameObject.Find("Partie");
            BuildRoom(lab);
            Install(partie, Object.FindAnyObjectByType<PlayerMovement>(), UiSkinSetup.CreateOrUpdate(), Object.FindAnyObjectByType<PlayerProgress>(),
                Object.FindAnyObjectByType<FishIndex>(FindObjectsInactive.Include));
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(partie.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(partie.scene);
        }

        /// <summary>L'écran de la longue-vue.</summary>
        private static ObservationView InstallObservation(GameObject partie, PlayerMovement movement, UiSkin skin, NurseryRoom room, SerializedObject index)
        {
            var view = partie.GetComponent<ObservationView>();
            if (view == null) view = partie.AddComponent<ObservationView>();
            var so = new SerializedObject(view);
            so.FindProperty("_player").objectReferenceValue = movement;
            so.FindProperty("_cycle").objectReferenceValue = Object.FindAnyObjectByType<DayNightCycle>();
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_room").objectReferenceValue = room;
            so.FindProperty("_bubbleSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(HabitatSetup.BubblePath);
            SerializedProperty zones = index.FindProperty("_zones"), list = so.FindProperty("_zones");
            list.arraySize = zones.arraySize;
            for (int i = 0; i < zones.arraySize; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = zones.GetArrayElementAtIndex(i).objectReferenceValue;
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        public static void Install(GameObject partie, PlayerMovement movement, UiSkin skin, PlayerProgress progress, FishIndex index)
        {
            var room = Object.FindAnyObjectByType<NurseryRoom>();
            if (room == null)
            {
                Debug.LogWarning("[FishAndChill] Pas de nurserie dans la scène.");
                return;
            }

            var indexSo = new SerializedObject(index);
            SerializedProperty species = indexSo.FindProperty("_prehistoric");
            var roomSo = new SerializedObject(room);
            roomSo.FindProperty("_progress").objectReferenceValue = progress;
            SerializedProperty list = roomSo.FindProperty("_species");
            list.arraySize = species.arraySize;
            for (int i = 0; i < species.arraySize; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = species.GetArrayElementAtIndex(i).objectReferenceValue;
            }

            roomSo.ApplyModifiedPropertiesWithoutUndo();

            var view = partie.GetComponent<NurseryView>();
            if (view == null) view = partie.AddComponent<NurseryView>();
            var so = new SerializedObject(view);
            so.FindProperty("_player").objectReferenceValue = movement;
            so.FindProperty("_cycle").objectReferenceValue = Object.FindAnyObjectByType<DayNightCycle>();
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_lab").objectReferenceValue = Object.FindAnyObjectByType<LabBuilding>();
            so.FindProperty("_room").objectReferenceValue = room;
            so.FindProperty("_vat").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>($"{Folder}/Cuve.png");
            so.FindProperty("_cell").objectReferenceValue = indexSo.FindProperty("_cell").objectReferenceValue;
            so.FindProperty("_observation").objectReferenceValue = InstallObservation(partie, movement, skin, room, indexSo);
            SerializedProperty closeUps = so.FindProperty("_closeUps");
            closeUps.arraySize = Nursery.TankCount;
            for (int i = 0; i < Nursery.TankCount; i++)
            {
                closeUps.GetArrayElementAtIndex(i).objectReferenceValue = Save($"GrosPlan_{i + 1}", NurseryArt.CloseUp(i), Vector2.one * 0.5f);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
