using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Villagers;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La vie de la baie d'Izu, autour de Chiyo : Hana la gardienne du sanctuaire, Genzo le vieux pêcheur et sa femme Fumiko, patronne
    /// de l'onsen (<see cref="Profiles"/>), puis leur coin dans la scène (<see cref="Install"/>) : leur maison où l'on entre (<see cref="BuildHearthHouse"/>), le bassin aux carpes
    /// (<see cref="Story.KoiBasin"/>), les macaques de l'onsen, le séchoir à poissons et son chat, le balai et les pétales. Places en
    /// cases dans la région de la baie (<see cref="BayPlan"/>).
    /// </summary>
    public static partial class JapanVillageSetup
    {
        private const int Region = 3;
        private const string Folder = "Assets/_Project/Art/Characters/Izu";
        private const string RootName = "Vie de la baie d'Izu - Habitants";

        /// <summary>La porte coulissante est à droite du milieu de la façade (cases).</summary>
        private const float DoorShift = 0.75f;

        /// <summary>Le pied du bassin, sur l'herbe entre la maison de Genzo et l'allée du sanctuaire.</summary>
        private static readonly Vector2 Pond = new Vector2(37.4f, 33.4f);
        private static readonly Vector2 HanaSpot = new Vector2(41.6f, 33.4f);
        private static readonly Vector2 Rack = new Vector2(40.9f, 22.7f);

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>
        /// La maison au toit de paille de Genzo et Fumiko, où l'on entre : 18e maison d'habitant, pièce au-dessus de celle de Tilly et
        /// de Barnaby.
        /// </summary>
        public static void BuildHearthHouse(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find("Maison de pêcheur 2");   // l'ancien décor, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            Vector2Int cell = BayPlan.Build().Houses[1];
            Vector2 origin = map.RegionBounds(Region).min;
            FjordVillageSetup.ForgetSolid(map, new Rect(origin.x + cell.x + 0.5f - 1.75f, origin.y + cell.y - 0.1f, 3.5f, 1.9f));

            Vector2 door = origin + new Vector2(cell.x + 0.5f + DoorShift, cell.y);
            Vector2 interior = GameObject.Find("Maison d'habitant 17").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 14f;
            PixelArt.EnsureFolder(Folder);
            Sprite sprite = PixelArt.Save($"{Folder}/Maison.png", JapanLandmarkArt.House(1), VolumeCanvas.PixelsPerUnit,
                new Vector2(0.5f + DoorShift * VolumeCanvas.PixelsPerUnit / JapanLandmarkArt.HouseWidth, JapanLandmarkArt.HousePivot.y));
            MapSetup.BuildVillagerHouse(17, door, interior, map, player, follow, HomeArt.HearthHouse, sprite, new Vector2(3.5f, 1.9f), -DoorShift);
            MapSetup.NightLayer(18, $"{Folder}/Fenetre_Nuit", HomeArt.HearthNight);
            MapSetup.LoopLayer(GameObject.Find("Maison d'habitant 18 - Intérieur").transform, "Sashimi", $"{Folder}/Sashimi", HomeArt.SlowFrames, HomeArt.SlowFrameTime, HomeArt.SleepingCat);
        }

        /// <summary>Son coin, le chemin qui y mène, la porte où il disparaît le soir et ce qu'il regarde.</summary>
        public static void Settle(SerializedObject villager, string id)
        {
            BayPlan plan = BayPlan.Build();
            bool hana = id == "hana", genzo = id == "genzo";
            // Genzo et sa femme Fumiko habitent la deuxième maison de pêcheur ; Hana dort au sanctuaire.
            Vector2 door = plan.Houses[1] + new Vector2(0.5f + DoorShift, -0.9f), shrine = new Vector2(plan.Shrine.x + 0.5f, plan.Shrine.y - 0.6f);
            villager.FindProperty("_anchor").vector2Value = At(hana ? HanaSpot : genzo ? new Vector2(38.5f, 22.7f) : new Vector2(75.2f, 28.1f));
            villager.FindProperty("_doorstep").vector2Value = hana ? At(shrine) : Vector2.zero;
            villager.FindProperty("_focus").vector2Value = At(hana ? new Vector2(46f, HanaSpot.y) : genzo ? new Vector2(38.5f, 5f) : new Vector2(79f, 28.1f));
            villager.FindProperty("_whereabouts").stringValue = "dans la baie d'Izu";

            // Hana descend l'allée ; Fumiko suit le chemin de la côte et passe le pont.
            Vector2[] route = hana ? new[] { new Vector2(shrine.x, 33.4f) }
                : genzo ? new[] { new Vector2(door.x, 25.8f), new Vector2(38.5f, 25.2f) }
                : new[] { new Vector2(door.x, 26f), new Vector2(44f, 26.5f), new Vector2(56f, 26f), new Vector2(62f, 24.8f), new Vector2(66.8f, 24.4f), new Vector2(70f, 22.2f), new Vector2(74.2f, 20.2f), new Vector2(75.2f, 22f) };
            SerializedProperty list = villager.FindProperty("_route");
            list.arraySize = route.Length;
            for (int i = 0; i < route.Length; i++) list.GetArrayElementAtIndex(i).vector2Value = At(route[i]);
        }

        private static Sprite[] Frames(string file, int count, Vector2 pivot, System.Func<int, Color[,]> draw) =>
            Enumerable.Range(0, count).Select(i => PixelArt.Save($"{Folder}/{file}_{i}.png", draw(i), VolumeCanvas.PixelsPerUnit, pivot)).ToArray();

        /// <summary>Un objet animé qui dépend de la zone : la région, ses images, et l'habitant qui va avec.</summary>
        private static SerializedObject Wire(Component part, Sprite[] frames, string villagerField, string villager)
        {
            var so = new SerializedObject(part);
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), frames);
            if (villagerField == null) return so;
            GameObject people = GameObject.Find("Habitants");
            Transform who = people != null ? people.transform.Find(villager) : null;
            so.FindProperty(villagerField).objectReferenceValue = who != null ? who.GetComponent<Villager>() : null;
            return so;
        }

        /// <summary>Le bassin, les macaques, le séchoir et le balai (après la pose des habitants).</summary>
        public static void Install()
        {
            PixelArt.EnsureFolder(Folder);
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;

            // Bassin.
            const int count = JapanVillageArt.Frames, all = JapanVillageArt.Stages * count;
            const float foot = 10f;
            var pivot = new Vector2(0.5f, foot / JapanVillageArt.PondHeight);
            Sprite[] pond = Frames("Bassin", all, pivot, i => JapanVillageArt.Pond(i / count, i % count));
            GameObject basin = LakeVillageSetup.Put(root, "Bassin aux carpes", At(Pond), pond[0]);
            basin.AddComponent<SortingGroup>().sortingOrder = 10;
            LakeVillageSetup.Solid(basin, new Rect(-2.25f, 0.05f, 4.55f, 1.95f));
            LakeVillageSetup.Solid(basin, new Rect(-2.65f, 0.25f, 0.6f, 0.4f));   // la lanterne
            LakeVillageSetup.Solid(basin, new Rect(1.9f, 1.3f, 0.75f, 0.7f));      // le bambou à bascule
            SerializedObject so = Wire(basin.AddComponent<KoiPond>(), pond, null, null);
            LakeVillageSetup.Fill(so.FindProperty("_lilies"), Frames("Nenuphars", all, pivot, i => JapanVillageArt.Lilies(i / count, i % count)));
            so.FindProperty("_framesPerStage").intValue = count;
            LakeVillageSetup.Fill(so.FindProperty("_koi"), Frames("Carpe", JapanVillageArt.KoiKinds * 4, Vector2.one * 0.5f, i => JapanVillageArt.Koi(i / 4, i % 4)));
            Vector2 Local(float x, float y) => new Vector2(x - JapanVillageArt.PondWidth * 0.5f, JapanVillageArt.PondHeight - y - foot) / VolumeCanvas.PixelsPerUnit;
            so.FindProperty("_left").vector2Value = Local(80f, 92f);
            so.FindProperty("_right").vector2Value = Local(106f, 90f);
            so.ApplyModifiedPropertiesWithoutUndo();

            // Macaques, juste devant l'image de l'onsen.
            Vector2Int onsen = BayPlan.Build().Onsen;
            Sprite[] monkeys = Frames("Macaques", JapanVillageArt.MonkeyFrames, JapanLandmarkArt.OnsenPivot, JapanVillageArt.Monkeys);
            GameObject bath = LakeVillageSetup.Put(root, "Macaques de l'onsen", At(new Vector2(onsen.x + 0.5f, onsen.y - 0.02f)), monkeys[0]);
            Wire(bath.AddComponent<BathMonkeys>(), monkeys, "_owner", "Fumiko").ApplyModifiedPropertiesWithoutUndo();

            // Séchoir et chat.
            var low = new Vector2(0.5f, 6f / JapanVillageArt.RackHeight);
            Sprite[] drying = Frames("Sechoir", JapanVillageArt.RackFrames, low, i => JapanVillageArt.Rack(i));
            GameObject rack = LakeVillageSetup.Put(root, "Séchoir de Genzo", At(Rack), drying[0]);
            LakeVillageSetup.Solid(rack, new Rect(-1.25f, 0f, 2.5f, 0.35f));
            GameObject people = GameObject.Find("Habitants"), house = GameObject.Find("Maison d'habitant 18 - Intérieur");
            Transform genzo = people != null ? people.transform.Find("Genzo") : null, asleep = house != null ? house.transform.Find("Animation - Sashimi") : null;
            so = new SerializedObject(rack.AddComponent<HouseCat>());
            so.FindProperty("_owner").objectReferenceValue = genzo != null ? genzo.GetComponent<Villager>() : null;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), drying);
            LakeVillageSetup.Fill(so.FindProperty("_alone"), Frames("Sechoir_Seul", JapanVillageArt.RackFrames, low, i => JapanVillageArt.Rack(i, false)));
            so.FindProperty("_indoor").objectReferenceValue = asleep != null ? asleep.GetComponent<SpriteRenderer>() : null;
            so.ApplyModifiedPropertiesWithoutUndo();

            // Balai : ses mains sont à gauche de l'image, un peu devant elle.
            Sprite[] sweep = Frames("Balai", JapanVillageArt.SweepFrames, new Vector2(2f / JapanVillageArt.SweepWidth, 9f / JapanVillageArt.SweepHeight), JapanVillageArt.Sweep);
            GameObject broom = LakeVillageSetup.Put(root, "Balai de Hana", At(HanaSpot + new Vector2(0f, -0.02f)), sweep[0]);
            so = Wire(broom.AddComponent<PetalBroom>(), sweep, "_sweeper", "Hana");
            so.FindProperty("_spot").vector2Value = At(HanaSpot);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Pose les habitants de la baie d'Izu dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les habitants de la baie d'Izu")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildHearthHouse(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
