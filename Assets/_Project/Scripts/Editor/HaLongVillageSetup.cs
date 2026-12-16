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
    /// La vie de la baie d'Ha Long : Mai la marchande dans sa barque-panier, Bao le gardien du temple, Linh et Nam, les enfants du
    /// village flottant (<see cref="Profiles"/>), puis leur coin dans la scène (<see cref="Install"/>) : barque, brûle-encens,
    /// cerf-volant, buffles et lanternes de la passerelle. Places en cases dans la région de la baie (<see cref="HaLongPlan"/>).
    /// </summary>
    public static partial class HaLongVillageSetup
    {
        private const int Region = 8;
        private const string Folder = "Assets/_Project/Art/Characters/HaLong";
        private const string RootName = "Vie d'Ha Long - Habitants";
        private const string Unlit = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        private static readonly Vector2 Burner = new Vector2(29.2f, 47.8f);

        /// <summary>La barque longe le bord sud de la plate-forme ; elle s'amarre devant la maison verte.</summary>
        private static readonly Vector2 Boat = new Vector2(63.5f, 20.95f);
        private static readonly Vector2 Mooring = new Vector2(69.2f, 20.95f);
        private static readonly Vector2[] Buffaloes = { new Vector2(60.5f, 50.2f), new Vector2(65.4f, 51.2f) };

        /// <summary>Les lanternes-lotus, en eau libre autour du village flottant et de la passerelle.</summary>
        private static readonly Vector2[] Lotus =
        {
            new Vector2(57f, 28.4f), new Vector2(59.4f, 30.8f), new Vector2(56.2f, 33.4f), new Vector2(59.8f, 35.6f), new Vector2(58f, 38f),
            new Vector2(66.4f, 28f), new Vector2(68.8f, 30.4f), new Vector2(66.8f, 32.8f), new Vector2(69.6f, 35.2f), new Vector2(67f, 37.8f),
            new Vector2(55f, 19f), new Vector2(59f, 18.2f), new Vector2(62.6f, 19.2f), new Vector2(66.4f, 18f), new Vector2(70.4f, 19.2f), new Vector2(64.4f, 16.8f),
        };

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>Son coin, l'endroit où il disparaît le soir et ce qu'il regarde.</summary>
        public static void Settle(SerializedObject villager, string id)
        {
            bool aboard = id == "mai";
            Vector2 anchor = aboard ? Boat : id == "bao" ? new Vector2(31.6f, 47.4f) : new Vector2(64.6f, 23.3f);
            villager.FindProperty("_anchor").vector2Value = At(anchor);
            villager.FindProperty("_doorstep").vector2Value = aboard ? At(Mooring) : id == "bao" ? At(new Vector2(30.5f, 48.4f)) : Vector2.zero;
            villager.FindProperty("_aboard").boolValue = aboard;
            villager.FindProperty("_focus").vector2Value = aboard || id == "bao" ? At(anchor) + Vector2.down * 20f : Vector2.zero;
            villager.FindProperty("_whereabouts").stringValue = "en baie d'Ha Long";
            if (id == "linh") villager.FindProperty("_leaderOffset").vector2Value = new Vector2(-1.5f, 0.2f);
        }

        /// <summary>La maison flottante où l'on entre (indice dans <see cref="HaLongPlan.FloatingHouses"/>) : la verte.</summary>
        public const int OpenHouse = 1;

        /// <summary>La maison verte de Mai, Nam et Linh : 11e maison d'habitant, pièce au-dessus de celle du chalet.</summary>
        public static void BuildFloatingHouse(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find($"Maison flottante {OpenHouse + 1}");   // l'ancienne façade, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            Vector2 interior = GameObject.Find("Maison d'habitant 10").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 14f;
            Vector2Int cell = HaLongPlan.Build().FloatingHouses[OpenHouse];
            PixelArt.EnsureFolder(Folder);
            Sprite sprite = Save("MaisonFlottante", HaLongLandmarkArt.FloatingHouse(OpenHouse), HaLongLandmarkArt.FloatingPivot);
            MapSetup.BuildVillagerHouse(10, map.RegionBounds(Region).min + cell + Vector2.right * 0.5f, interior, map, player, follow, HomeArt.Floating, sprite, new Vector2(3.4f, 1.3f));
        }

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        private static Sprite[] Frames(string file, int count, System.Func<int, Color[,]> draw, Vector2 pivot) =>
            Enumerable.Range(0, count).Select(i => Save($"{file}_{i}", draw(i), pivot)).ToArray();

        private static void Spots(SerializedProperty list, Vector2[] cells)
        {
            list.arraySize = cells.Length;
            for (int i = 0; i < cells.Length; i++) list.GetArrayElementAtIndex(i).vector2Value = At(cells[i]);
        }

        /// <summary>Barque, brûle-encens, cerf-volant, buffles et lanternes (après la pose des habitants).</summary>
        public static void Install(PlayerMovement player)
        {
            PixelArt.EnsureFolder(Folder);
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;
            Transform people = GameObject.Find("Habitants").transform;
            var glow = AssetDatabase.LoadAssetAtPath<Material>(Unlit);

            // La barque : le fond se trie derrière Mai, le bord devant.
            var boat = new GameObject("Barque de Mai");
            boat.transform.SetParent(root, false);
            boat.transform.position = At(Boat) + Vector2.down * VillagerBoat.Sink;
            LakeVillageSetup.Put(boat.transform, "Fond et fruits", (Vector2)boat.transform.position + Vector2.up * 0.375f, Save("Barque_Fond", HaLongVillageArt.MarketBoat(false), HaLongVillageArt.BoatBackPivot));
            LakeVillageSetup.Put(boat.transform, "Bord tressé", boat.transform.position, Save("Barque_Bord", HaLongVillageArt.MarketBoat(true), HaLongVillageArt.BoatPivot));
            var so = new SerializedObject(boat.AddComponent<VillagerBoat>());
            so.FindProperty("_master").objectReferenceValue = people.Find("Mai").GetComponent<Villager>();
            so.ApplyModifiedPropertiesWithoutUndo();

            Sprite[] smoke = Frames("BruleEncens", 4, HaLongVillageArt.IncenseBurner, HaLongVillageArt.BurnerPivot);
            GameObject burner = LakeVillageSetup.Put(root, "Brûle-encens du temple", At(Burner), smoke[0]);
            LakeVillageSetup.Solid(burner, new Rect(-0.45f, -0.02f, 0.9f, 0.35f));
            so = new SerializedObject(burner.AddComponent<SpriteLoop>());
            LakeVillageSetup.Fill(so.FindProperty("_frames"), smoke);
            so.ApplyModifiedPropertiesWithoutUndo();

            Sprite[] dragon = Frames("CerfVolant", 4, HaLongVillageArt.Kite, Vector2.one * 0.5f);
            GameObject kite = LakeVillageSetup.Put(root, "Cerf-volant de Nam", At(new Vector2(67.2f, 29f)), dragon[0]);
            kite.GetComponent<SpriteRenderer>().sortingOrder = 60;
            var line = kite.AddComponent<LineRenderer>();
            line.sharedMaterial = glow;
            line.startWidth = line.endWidth = 1f / VolumeCanvas.PixelsPerUnit;
            line.startColor = line.endColor = new Color(0.96f, 0.94f, 0.86f, 0.85f);
            line.sortingOrder = 59;
            so = new SerializedObject(kite.AddComponent<VillagerKite>());
            so.FindProperty("_child").objectReferenceValue = people.Find("Nam").GetComponent<Villager>();
            so.FindProperty("_weather").objectReferenceValue = Object.FindAnyObjectByType<WeatherSystem>();
            LakeVillageSetup.Fill(so.FindProperty("_frames"), dragon);
            so.ApplyModifiedPropertiesWithoutUndo();

            var herd = new GameObject("Buffles");
            herd.transform.SetParent(root, false);
            so = new SerializedObject(herd.AddComponent<Herd>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_player").objectReferenceValue = player;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), Frames("Buffle", 4, HaLongVillageArt.Buffalo, HaLongVillageArt.BuffaloPivot));
            Spots(so.FindProperty("_spots"), Buffaloes);
            so.ApplyModifiedPropertiesWithoutUndo();

            // Les lanternes de la passerelle, et les lotus sur la baie les soirs de fête.
            HaLongPlan plan = HaLongPlan.Build();
            float step = (plan.Walkway.height - 2f) / LanternFestival.Steps;
            var walk = new GameObject("Lanternes de la passerelle");
            walk.transform.SetParent(root, false);
            so = new SerializedObject(walk.AddComponent<LanternWalk>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_cycle").objectReferenceValue = Object.FindAnyObjectByType<DayNightCycle>();
            so.FindProperty("_off").objectReferenceValue = Save("Lanterne_Eteinte", HaLongVillageArt.Lantern(false), HaLongVillageArt.LanternPivot);
            so.FindProperty("_on").objectReferenceValue = Save("Lanterne_Allumee", HaLongVillageArt.Lantern(true), HaLongVillageArt.LanternPivot);
            LakeVillageSetup.Fill(so.FindProperty("_lotus"), Frames("Lotus", 3, HaLongVillageArt.LotusLantern, Vector2.one * 0.5f));
            so.FindProperty("_glow").objectReferenceValue = glow;
            Spots(so.FindProperty("_posts"), Enumerable.Range(0, LanternFestival.Steps).Select(i => new Vector2(plan.Walkway.xMin + 0.15f, plan.Walkway.yMin + 0.8f + i * step)).ToArray());
            Spots(so.FindProperty("_floating"), Lotus);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Pose les habitants de la baie dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les habitants d'Ha Long")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildFloatingHouse(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install(player);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
