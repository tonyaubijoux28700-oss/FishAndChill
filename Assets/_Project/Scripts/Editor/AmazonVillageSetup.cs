using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Story;
using FishAndChill.Villagers;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La vie du fleuve Amazone : Iara et son potager flottant, son grand-père Seu Raimundo et son petit frère Cauã
    /// (<see cref="Profiles"/>), puis leur coin dans la scène (<see cref="Install"/>) : la pirogue d'Iara et le radeau-potager qui
    /// pousse avec les commandes (<see cref="FloatingGarden"/>). Places en cases dans la région du fleuve (<see cref="AmazonPlan"/>).
    /// </summary>
    public static partial class AmazonVillageSetup
    {
        private const int Region = 2;
        private const string Folder = "Assets/_Project/Art/Characters/Amazonie";
        private const string RootName = "Vie du fleuve Amazone - Habitants";

        /// <summary>Le radeau, sur l'eau calme entre la maison bleue et le ponton.</summary>
        private static readonly Vector2 Raft = new Vector2(35.5f, 27.8f);

        /// <summary>Iara, dans sa pirogue, juste à côté de son potager : on lui parle depuis la berge ou le ponton.</summary>
        private static readonly Vector2 Canoe = new Vector2(38.85f, 27.95f);

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>Son coin, la porte où il disparaît le soir et ce qu'il regarde.</summary>
        public static void Settle(SerializedObject villager, string id)
        {
            bool aboard = id == "iara";
            Vector2 anchor = aboard ? Canoe : id == "raimundo" ? new Vector2(33.4f, 26.1f) : new Vector2(32.2f, 25.8f);
            villager.FindProperty("_anchor").vector2Value = At(anchor);
            // Tous dorment dans la maison bleue (BuildStiltHouse) ; Iara laisse d'abord sa pirogue près du radeau.
            villager.FindProperty("_doorstep").vector2Value = aboard ? At(Canoe + Vector2.left * 0.2f) : Vector2.zero;
            villager.FindProperty("_aboard").boolValue = aboard;
            villager.FindProperty("_focus").vector2Value = At(Raft + Vector2.up * 0.8f);
            villager.FindProperty("_whereabouts").stringValue = "au bord du fleuve Amazone";
            if (id == "caua") villager.FindProperty("_leaderOffset").vector2Value = new Vector2(-1.2f, -0.3f);
        }

        /// <summary>La maison bleue sur pilotis (la première de <see cref="AmazonPlan.Houses"/>) : 13e maison d'habitant, pièce au-dessus de la cabane en rondins.</summary>
        public static void BuildStiltHouse(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find("Maison sur pilotis 1");   // l'ancienne façade, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            Vector2 interior = GameObject.Find("Maison d'habitant 12").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 14f;
            Vector2Int cell = AmazonPlan.Build().Houses[0];
            PixelArt.EnsureFolder(Folder);
            Sprite sprite = Save("MaisonBleue", AmazonLandmarkArt.StiltHouse(0), AmazonLandmarkArt.HousePivot);
            MapSetup.BuildVillagerHouse(12, map.RegionBounds(Region).min + cell + Vector2.right * 0.5f, interior, map, player, follow, HomeArt.Stilt, sprite, new Vector2(3.8f, 1.6f));
        }

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        /// <summary>La pirogue d'Iara et le potager flottant (après la pose des habitants).</summary>
        public static void Install(PlayerMovement player)
        {
            PixelArt.EnsureFolder(Folder);
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;
            Transform people = GameObject.Find("Habitants").transform;

            // La pirogue suit Iara ; elle se trie juste derrière elle, qui se tient debout dedans.
            var boat = new GameObject("Pirogue d'Iara");
            boat.transform.SetParent(root, false);
            boat.transform.position = At(Canoe) + Vector2.down * VillagerBoat.Sink;
            LakeVillageSetup.Put(boat.transform, "Coque", (Vector2)boat.transform.position + Vector2.up * 0.375f, Save("Pirogue", AmazonLandmarkArt.Canoe(), Vector2.one * 0.5f));
            var so = new SerializedObject(boat.AddComponent<VillagerBoat>());
            so.FindProperty("_master").objectReferenceValue = people.Find("Iara").GetComponent<Villager>();
            so.ApplyModifiedPropertiesWithoutUndo();

            var frames = new System.Collections.Generic.List<Sprite>();
            for (int stage = 0; stage < AmazonVillageArt.Stages; stage++)
            {
                for (int f = 0; f < 4; f++) frames.Add(Save($"Potager_{stage}_{f}", AmazonVillageArt.Garden(stage, f), AmazonVillageArt.GardenPivot));
            }

            GameObject garden = LakeVillageSetup.Put(root, "Potager flottant d'Iara", At(Raft), frames[0]);
            so = new SerializedObject(garden.AddComponent<GardenRaft>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_cycle").objectReferenceValue = Object.FindAnyObjectByType<DayNightCycle>();
            LakeVillageSetup.Fill(so.FindProperty("_frames"), frames);
            so.FindProperty("_framesPerStage").intValue = 4;
            LakeVillageSetup.Fill(so.FindProperty("_hummingbird"),
                Enumerable.Range(0, 4).Select(i => Save($"Colibri_{i}", AmazonVillageArt.Hummingbird(i), AmazonVillageArt.HummingbirdPivot)).ToArray());
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Pose la famille du fleuve dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les habitants de l'Amazonie")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildStiltHouse(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install(player);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
