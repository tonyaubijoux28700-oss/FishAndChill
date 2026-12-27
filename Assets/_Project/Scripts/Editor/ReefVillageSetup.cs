using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Villagers;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La vie de la Grande Barrière : Tilly la soigneuse, Lachlan le sauveteur et le vieux Barnaby (<see cref="Profiles"/>), puis leur
    /// coin dans la scène (<see cref="Install"/>) : le bassin où la tortue Crêpe guérit commande après commande
    /// (<see cref="Story.TurtleCare"/>), la maison sur pilotis où l'on entre (<see cref="BuildQueenslander"/>), le crocodile de la crique et le kookaburra du poste de secours. Places en cases dans la
    /// région du récif (<see cref="ReefPlan"/>).
    /// </summary>
    public static partial class ReefVillageSetup
    {
        private const int Region = 4;
        private const string Folder = "Assets/_Project/Art/Characters/Barriere";
        private const string RootName = "Vie de la Grande Barrière - Habitants";

        /// <summary>Le bas du bassin, sur la plage entre la tour des sauveteurs et le ponton.</summary>
        private static readonly Vector2 Pool = new Vector2(38.6f, 22.55f);
        private static readonly Vector2 Croc = new Vector2(14.35f, 40.6f);

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>
        /// La maison sur pilotis de Tilly et Barnaby, où l'on entre par l'escalier : 17e maison d'habitant, pièce au-dessus de celle
        /// d'Aïcha et de Yassir.
        /// </summary>
        public static void BuildQueenslander(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find("Maison Queenslander");   // l'ancien décor, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            const float stairs = 104f;   // le milieu de l'escalier, sur l'image
            Vector2Int cell = ReefPlan.Build().House;
            Vector2 origin = map.RegionBounds(Region).min;
            Vector2 door = origin + new Vector2(cell.x + 0.5f + (stairs - ReefLandmarkArt.HouseWidth * 0.5f) / VolumeCanvas.PixelsPerUnit, cell.y);
            // Ses anciens pieds pleins : pilotis, puis citerne.
            FjordVillageSetup.ForgetSolid(map, new Rect(origin.x + cell.x + 0.25f - 3f, origin.y + cell.y - 0.1f, 6f, 1.6f));
            FjordVillageSetup.ForgetSolid(map, new Rect(origin.x + cell.x + 3.7f - 0.6f, origin.y + cell.y - 0.1f, 1.2f, 1.4f));

            Vector2 interior = GameObject.Find("Maison d'habitant 16").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 14f;
            PixelArt.EnsureFolder(Folder);
            Sprite sprite = Save("Maison", ReefLandmarkArt.House(), new Vector2(stairs / ReefLandmarkArt.HouseWidth, ReefLandmarkArt.HousePivot.y));
            MapSetup.BuildVillagerHouse(16, door, interior, map, player, follow, HomeArt.Queenslander, sprite, new Vector2(6f, 1.5f));
            MapSetup.NightLayer(17, $"{Folder}/Fenetre_Nuit", HomeArt.QueenslandNight);

            Transform house = GameObject.Find("Maison d'habitant 17").transform;
            Transform old = house.Find("Citerne");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var tank = new GameObject("Citerne");
            tank.transform.SetParent(house, false);
            LakeVillageSetup.Solid(tank, new Rect(2.85f, 0f, 1.2f, 1.3f));
        }

        /// <summary>Son coin, le chemin qui y mène, la porte où il disparaît le soir et ce qu'il regarde.</summary>
        public static void Settle(SerializedObject villager, string id)
        {
            ReefPlan plan = ReefPlan.Build();
            bool lachlan = id == "lachlan", tilly = id == "tilly";
            // Tilly et son grand-père Barnaby habitent la maison sur pilotis ; Lachlan dort dans sa tour.
            Vector2 porch = new Vector2(plan.House.x + 0.25f, plan.House.y - 0.7f), tower = new Vector2(plan.Tower.x + 0.5f, plan.Tower.y - 0.5f);
            villager.FindProperty("_anchor").vector2Value = At(tilly ? new Vector2(41.9f, 22.4f) : lachlan ? new Vector2(34.1f, 22.7f) : new Vector2(18.6f, 42.7f));
            villager.FindProperty("_doorstep").vector2Value = lachlan ? At(tower) : Vector2.zero;
            villager.FindProperty("_focus").vector2Value = At(tilly ? Pool + Vector2.up : lachlan ? new Vector2(34.1f, 5f) : new Vector2(40f, 42.7f));   // Barnaby tourne le dos à la crique
            villager.FindProperty("_whereabouts").stringValue = "sur la Grande Barrière";

            // Par la piste de terre rouge.
            Vector2[] route = lachlan ? new[] { new Vector2(34.1f, tower.y) }
                : tilly ? new[] { new Vector2(porch.x, 35.6f), new Vector2(50f, 35.5f), new Vector2(43.1f, 33f), new Vector2(43.1f, 23.4f) }
                : new[] { new Vector2(porch.x, 35.6f), new Vector2(50f, 35.5f), new Vector2(43f, 33f), new Vector2(32f, 37f), new Vector2(24f, 42f), new Vector2(20.5f, 43.8f) };
            SerializedProperty list = villager.FindProperty("_route");
            list.arraySize = route.Length;
            for (int i = 0; i < route.Length; i++) list.GetArrayElementAtIndex(i).vector2Value = At(route[i]);
        }

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        private static Sprite[] Frames(string file, int count, Vector2 pivot, System.Func<int, Color[,]> draw) =>
            Enumerable.Range(0, count).Select(i => Save($"{file}_{i}", draw(i), pivot)).ToArray();

        /// <summary>Le bassin, le crocodile et le kookaburra (après la pose des habitants).</summary>
        public static void Install(PlayerMovement player)
        {
            PixelArt.EnsureFolder(Folder);
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;
            Vector2 middle = Vector2.one * 0.5f;

            const int count = ReefVillageArt.Frames;
            var foot = new Vector2(72f / ReefVillageArt.PoolWidth, 8f / ReefVillageArt.PoolHeight);
            Sprite[] stages = Frames("Bassin", ReefVillageArt.Stages * count, foot, i => ReefVillageArt.Pool(i / count, i % count));
            GameObject pool = LakeVillageSetup.Put(root, "Bassin de la tortue", At(Pool), stages[0]);
            LakeVillageSetup.Solid(pool, new Rect(-1.95f, 0.1f, 3.9f, 1.9f));
            LakeVillageSetup.Solid(pool, new Rect(-2.2f, 0f, 0.9f, 0.4f));    // l'ardoise
            LakeVillageSetup.Solid(pool, new Rect(1.9f, 0.1f, 0.6f, 0.4f));   // le seau
            var so = new SerializedObject(pool.AddComponent<TurtlePool>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), stages);
            so.FindProperty("_framesPerStage").intValue = count;
            LakeVillageSetup.Fill(so.FindProperty("_swim"), Frames("Tortue", 4, middle, ReefVillageArt.FreeTurtle));
            so.FindProperty("_from").vector2Value = At(new Vector2(32.5f, 19f));
            so.FindProperty("_to").vector2Value = At(new Vector2(40.3f, 19f));
            so.ApplyModifiedPropertiesWithoutUndo();

            Sprite[] croc = Frames("Crocodile", 6, middle, ReefVillageArt.Croc);
            GameObject beast = LakeVillageSetup.Put(root, "Crocodile de la crique", At(Croc), croc[0]);
            beast.GetComponent<SpriteRenderer>().sortingOrder = -16;   // dans l'eau, sous la passerelle et les palétuviers
            so = new SerializedObject(beast.AddComponent<CreekCrocodile>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_player").objectReferenceValue = player.transform;
            LakeVillageSetup.Fill(so.FindProperty("_float"), croc.Take(4).ToArray());
            so.FindProperty("_blink").objectReferenceValue = croc[4];
            so.FindProperty("_under").objectReferenceValue = croc[5];
            so.ApplyModifiedPropertiesWithoutUndo();

            Vector2Int tower = ReefPlan.Build().Tower;
            Sprite[] bird = Frames("Kookaburra", 4, new Vector2(0.5f, 3f / ReefVillageArt.BirdHeight), ReefVillageArt.Kookaburra);
            GameObject perch = LakeVillageSetup.Put(root, "Kookaburra", At(new Vector2(tower.x - 0.3f, tower.y + 3.55f)), bird[0]);
            perch.GetComponent<SpriteRenderer>().sortingOrder = 11;   // perché sur le toit de la tour
            so = new SerializedObject(perch.AddComponent<LaughingBird>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            GameObject people = GameObject.Find("Habitants");
            Transform lachlan = people != null ? people.transform.Find("Lachlan") : null;
            so.FindProperty("_victim").objectReferenceValue = lachlan != null ? lachlan.GetComponent<Villager>() : null;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), bird);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Pose les habitants de la Grande Barrière dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les habitants de la Grande Barrière")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildQueenslander(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install(player);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
