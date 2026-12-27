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
    /// La vie des Maldives : Aïcha qui soigne les coraux, le vieux capitaine Ibrahim et Yassir au bar de plage (<see cref="Profiles"/>),
    /// puis leur coin dans la scène (<see cref="Install"/>) : le jardin de corail qui pousse dans le lagon commande après commande
    /// (<see cref="Story.CoralNursery"/>), la maison au toit rouge où l'on entre (<see cref="BuildCoralHouse"/>), le tambour de Yassir et le bernard-l'ermite à la noix de coco. Places en cases dans la
    /// région de l'atoll (<see cref="AtollPlan"/>).
    /// </summary>
    public static partial class MaldivesVillageSetup
    {
        private const int Region = 5;
        private const string Folder = "Assets/_Project/Art/Characters/Maldives";
        private const string RootName = "Vie des Maldives - Habitants";

        /// <summary>Le milieu du jardin de corail, dans le lagon, entre les villas et le ponton.</summary>
        private static readonly Vector2 Garden = new Vector2(40.4f, 37.3f);

        /// <summary>La place de Yassir, à gauche du bar, et son tambour juste devant lui.</summary>
        private static readonly Vector2 Seat = new Vector2(52.4f, 44.3f);
        private static readonly Vector2 Drum = new Vector2(52.4f, 43.75f);

        /// <summary>La plage devant le bar, où le bernard-l'ermite se promène.</summary>
        private static readonly Vector2 Hermit = new Vector2(48.9f, 43.2f);

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>La maison au toit rouge d'Aïcha et de Yassir, où l'on entre : 16e maison d'habitant, pièce au-dessus de celle de Naar.</summary>
        public static void BuildCoralHouse(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find("Maison en corail 2");   // l'ancien décor, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            Vector2Int cell = AtollPlan.Build().Houses[1];
            Vector2 door = map.RegionBounds(Region).min + new Vector2(cell.x + 0.5f, cell.y);
            // Ses anciens pieds pleins (murs, puis murets et joali), qui débordaient devant la porte.
            FjordVillageSetup.ForgetSolid(map, new Rect(door.x - 2f, door.y - 0.1f, 4f, 2.4f));
            FjordVillageSetup.ForgetSolid(map, new Rect(door.x - 2.5f, door.y + 0.1f, 5f, 0.7f));

            Vector2 interior = GameObject.Find("Maison d'habitant 15").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 14f;
            Sprite sprite = PixelArt.Save("Assets/_Project/Art/Buildings/Atoll_Maison_1.png", AtollLandmarkArt.House(1), VolumeCanvas.PixelsPerUnit, AtollLandmarkArt.HousePivot);
            MapSetup.BuildVillagerHouse(15, door, interior, map, player, follow, HomeArt.CoralHouse, sprite, new Vector2(4f, 2.3f));

            Transform house = GameObject.Find("Maison d'habitant 16").transform;
            foreach ((string name, float x) in new[] { ("Muret de gauche", -2.5f), ("Muret de droite et joali", 1.9f) })
            {
                Transform old = house.Find(name);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var wall = new GameObject(name);
                wall.transform.SetParent(house, false);
                LakeVillageSetup.Solid(wall, new Rect(x, 0.1f, 0.6f, 0.7f));
            }

            // La nuit dans la fenêtre, par-dessus le jour et son dhoni.
            Transform room = GameObject.Find("Maison d'habitant 16 - Intérieur").transform;
            PixelArt.EnsureFolder(Folder);
            MapSetup.LoopLayer(room, "Nuit", $"{Folder}/Fenetre_Nuit", HomeArt.NightFrames, HomeArt.SlowFrameTime, HomeArt.CoralNight);
            GameObject night = room.Find("Animation - Nuit").gameObject;
            night.GetComponent<SpriteRenderer>().sortingOrder = -3;
            if (night.GetComponent<NightWindow>() == null) night.AddComponent<NightWindow>();
        }

        /// <summary>Son coin, le chemin qui y mène, la porte où il disparaît le soir et ce qu'il regarde.</summary>
        public static void Settle(SerializedObject villager, string id)
        {
            AtollPlan plan = AtollPlan.Build();
            bool ibrahim = id == "ibrahim";
            Vector2 anchor = ibrahim ? new Vector2(24.2f, 43f) : id == "yassir" ? Seat : new Vector2(39.2f, 43.2f);
            // Ibrahim habite la maison de l'ouest ; Aïcha et son frère Yassir celle du milieu, au toit rouge.
            Vector2Int house = plan.Houses[ibrahim ? 0 : 1];
            villager.FindProperty("_anchor").vector2Value = At(anchor);
            villager.FindProperty("_doorstep").vector2Value = ibrahim ? At(new Vector2(house.x + 0.5f, house.y - 0.5f)) : Vector2.zero;   // sa maison à lui reste fermée
            villager.FindProperty("_focus").vector2Value = ibrahim ? At(new Vector2(plan.Dhoni.x + 0.5f, plan.Dhoni.y)) : id == "aicha" ? At(Garden) : At(Seat + Vector2.down * 10f);
            villager.FindProperty("_whereabouts").stringValue = "aux Maldives";

            // Par le chemin de sable, puis la plage : la cocoteraie est trop serrée pour couper tout droit.
            const float dock = AtollPlan.DockX + 1f, jetty = AtollPlan.JettyX + 1f;
            Vector2[] route = ibrahim
                ? new[] { new Vector2(house.x + 0.5f, 50.4f), new Vector2(jetty, 50.2f), new Vector2(jetty, 43.6f) }
                : new[] { new Vector2(house.x + 0.5f, 50.4f), new Vector2(dock, 50.4f), new Vector2(dock, 43.4f) };
            SerializedProperty list = villager.FindProperty("_route");
            list.arraySize = route.Length;
            for (int i = 0; i < route.Length; i++) list.GetArrayElementAtIndex(i).vector2Value = At(route[i]);
        }

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        private static Sprite[] Frames(string file, int count, Vector2 pivot, System.Func<int, Color[,]> draw) =>
            Enumerable.Range(0, count).Select(i => Save($"{file}_{i}", draw(i), pivot)).ToArray();

        /// <summary>Le jardin, le tambour et le bernard-l'ermite (après la pose des habitants).</summary>
        public static void Install(PlayerMovement player)
        {
            PixelArt.EnsureFolder(Folder);
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;
            Vector2 middle = Vector2.one * 0.5f;

            const int count = MaldivesVillageArt.Frames;
            Sprite[] garden = Frames("Corail", MaldivesVillageArt.Stages * count, middle, i => MaldivesVillageArt.Garden(i / count, i % count));
            GameObject reef = LakeVillageSetup.Put(root, "Jardin de corail", At(Garden), garden[0]);
            reef.GetComponent<SpriteRenderer>().sortingOrder = -16;   // au fond du lagon, au-dessus de l'eau dessinée, sous les pontons
            var so = new SerializedObject(reef.AddComponent<CoralGarden>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), garden);
            so.FindProperty("_framesPerStage").intValue = count;
            LakeVillageSetup.Fill(so.FindProperty("_buoys"), Frames("Bouees", count, middle, MaldivesVillageArt.Buoys));
            LakeVillageSetup.Fill(so.FindProperty("_manta"), Frames("Manta", 4, middle, MaldivesVillageArt.Manta));
            LakeVillageSetup.Fill(so.FindProperty("_turtle"), Frames("Tortue", 2, middle, VolumeReefLifeArt.SeaTurtle));
            so.ApplyModifiedPropertiesWithoutUndo();

            Color skin = CharacterOptions.SkinColors[5];
            var foot = new Vector2(0.5f, 4f / MaldivesVillageArt.DrumHeight);
            Sprite silent = Save("Tambour", MaldivesVillageArt.Drum(-1, skin), foot);
            GameObject drum = LakeVillageSetup.Put(root, "Tambour de Yassir", At(Drum), silent);
            LakeVillageSetup.Solid(drum, new Rect(-0.4f, 0f, 0.8f, 0.3f));
            so = new SerializedObject(drum.AddComponent<BeachDrum>());
            GameObject people = GameObject.Find("Habitants");
            Transform yassir = people != null ? people.transform.Find("Yassir") : null;
            so.FindProperty("_player").objectReferenceValue = yassir != null ? yassir.GetComponent<Villager>() : null;
            so.FindProperty("_seat").vector2Value = At(Seat);
            so.FindProperty("_silent").objectReferenceValue = silent;
            LakeVillageSetup.Fill(so.FindProperty("_beating"), Frames("Tambour_Mains", 4, foot, i => MaldivesVillageArt.Drum(i, skin)));
            so.ApplyModifiedPropertiesWithoutUndo();

            var claws = new Vector2(0.5f, 2f / MaldivesVillageArt.CrabHeight);
            Sprite[] walk = Frames("Ermite", 4, claws, MaldivesVillageArt.CoconutCrab);
            GameObject hermit = LakeVillageSetup.Put(root, "Bernard-l'ermite à la noix de coco", At(Hermit), walk[0]);
            so = new SerializedObject(hermit.AddComponent<CoconutHermit>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_player").objectReferenceValue = player.transform;
            so.FindProperty("_far").vector2Value = new Vector2(2.6f, -0.4f);
            LakeVillageSetup.Fill(so.FindProperty("_walk"), walk);
            so.FindProperty("_hidden").objectReferenceValue = Save("Ermite_Cache", MaldivesVillageArt.CoconutCrab(-1), claws);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Pose les habitants des Maldives dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les habitants des Maldives")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildCoralHouse(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install(player);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
