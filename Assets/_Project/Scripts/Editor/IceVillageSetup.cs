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
    /// La vie de la banquise : Anik qui pêche au trou, Siku et son traîneau à chiens, Nuka qui bâtit un igloo (<see cref="Profiles"/>),
    /// puis leur coin dans la scène (<see cref="Install"/>) : coin de pêche, traîneau et attelage, vieux husky du feu, renard polaire, igloo
    /// et aurore. Places en cases dans la région de la banquise (<see cref="IcePlan"/>).
    /// </summary>
    public static partial class IceVillageSetup
    {
        private const int Region = 9;
        private const int DogPixelsPerUnit = 40;   // un peu plus petits que leur dessin
        private const string Folder = "Assets/_Project/Art/Characters/Banquise";
        private const string RootName = "Vie de la banquise - Habitants";
        private const string Unlit = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

        private static readonly Vector2 FishingSpot = new Vector2(36.4f, 9.4f);
        private static readonly Vector2 FireDog = new Vector2(33.2f, 14.4f);
        private static readonly Vector2 VigilDog = new Vector2(20.9f, 17.4f);
        private static readonly Vector2 IglooDoor = IcePlan.Igloo + new Vector2(0f, -0.4f);

        /// <summary>Le renard : devant le séchoir, et ses cachettes dans la neige, à l'ouest, au sud et à l'est.</summary>
        private static readonly Vector2 FoxWatch = new Vector2(28.9f, 11.4f);
        private static readonly Vector2[] FoxDens = { new Vector2(12.4f, 11.2f), new Vector2(29.4f, 5.6f), new Vector2(43.4f, 10.4f) };

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>Son coin, la porte où il disparaît le soir, son chemin, et sa place à la veillée.</summary>
        public static void Settle(SerializedObject villager, string id)
        {
            bool anik = id == "anik", siku = id == "siku";
            Vector2 anchor = anik ? new Vector2(37.75f, 9.25f) : siku ? new Vector2(IcePlan.SledPark - 1.9f, IcePlan.SledTrack.yMin + 0.06f) : new Vector2(21.6f, 18.7f);
            villager.FindProperty("_anchor").vector2Value = At(anchor);
            // Anik et Nuka vivent dans la cabane en rondins (BuildLogCabin), Siku dans la cabane bleue, où l'on n'entre pas.
            villager.FindProperty("_doorstep").vector2Value = siku ? At(new Vector2(30.6f, 19.6f)) : Vector2.zero;
            villager.FindProperty("_focus").vector2Value = anik ? At(FishingSpot) : siku ? Vector2.zero : At(IcePlan.Igloo);
            villager.FindProperty("_whereabouts").stringValue = "sur la banquise";
            Vector2[] route = anik ? new[] { new Vector2(16.2f, 2.5f), new Vector2(17f, 6.6f), new Vector2(30f, 10f) }
                : siku ? new Vector2[0]
                : new[] { new Vector2(16.2f, 2.5f), new Vector2(17f, 6.6f), new Vector2(18f, 15f) };
            Spots(villager.FindProperty("_route"), route);
            villager.FindProperty("_vigil").vector2Value = At(anik ? new Vector2(14.7f, 18.5f) : siku ? new Vector2(15.8f, 17.6f) : new Vector2(21.3f, 18.6f));
            villager.FindProperty("_vigilDoor").vector2Value = At(IglooDoor);
        }

        /// <summary>La cabane en rondins d'Anik et Nuka : 12e maison d'habitant, pièce au-dessus de celle de la maison flottante.</summary>
        public static void BuildLogCabin(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find("Cabane du pêcheur");   // l'ancienne façade, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            Vector2 interior = GameObject.Find("Maison d'habitant 11").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 14f;
            PixelArt.EnsureFolder(Folder);
            MapSetup.BuildVillagerHouse(11, map.RegionBounds(Region).min + IcePlan.Build().Cabin + Vector2.right * 0.5f, interior, map, player, follow,
                HomeArt.LogCabin, Save("CabaneEnRondins", IceArt.Cabin(), IceArt.CabinPivot), new Vector2(4.1f, 1.6f));
        }

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot, int ppu = VolumeCanvas.PixelsPerUnit) =>
            PixelArt.Save($"{Folder}/{file}.png", pixels, ppu, pivot);

        private static void Spots(SerializedProperty list, Vector2[] cells)
        {
            list.arraySize = cells.Length;
            for (int i = 0; i < cells.Length; i++) list.GetArrayElementAtIndex(i).vector2Value = At(cells[i]);
        }

        private static Sprite[] Husky(int coat) =>
            Enumerable.Range(0, 6).Select(pose => Save($"Husky_{coat}_{pose}", IceVillageArt.Husky(pose, coat), IceVillageArt.HuskyPivot, DogPixelsPerUnit)).ToArray();

        /// <summary>Coin de pêche, attelage, vieux husky, renard, igloo et aurore (après la pose des habitants).</summary>
        public static void Install(PlayerMovement player)
        {
            PixelArt.EnsureFolder(Folder);
            foreach (string gone in new[] { RootName, "Traîneau et chiens" })
            {
                GameObject old = GameObject.Find(gone);
                if (old != null) Object.DestroyImmediate(old);
            }

            WorldMap map = Map;
            var cycle = Object.FindAnyObjectByType<DayNightCycle>();
            var glow = AssetDatabase.LoadAssetAtPath<Material>(Unlit);
            Transform root = new GameObject(RootName).transform;
            Transform people = GameObject.Find("Habitants").transform;

            GameObject spot = LakeVillageSetup.Put(root, "Coin de pêche d'Anik", At(FishingSpot), Save("CoinDePeche", IceVillageArt.FishingSpot(), IceVillageArt.FishingSpotPivot));
            LakeVillageSetup.Solid(spot, new Rect(-1.4f, -0.05f, 2.4f, 0.35f));

            // Le traîneau de Siku et ses quatre chiens.
            Sprite[][] coats = { Husky(0), Husky(1), Husky(2) };
            var team = new GameObject("Traîneau de Siku");
            team.transform.SetParent(root, false);
            team.transform.position = At(new Vector2(IcePlan.SledPark, IcePlan.SledTrack.yMin));
            GameObject sled = LakeVillageSetup.Put(team.transform, "Traîneau", team.transform.position, Save("Traineau", IceVillageArt.Sled(), IceVillageArt.SledPivot));
            var line = team.AddComponent<LineRenderer>();
            line.sharedMaterial = glow;
            line.startWidth = line.endWidth = 1.5f / VolumeCanvas.PixelsPerUnit;
            line.startColor = line.endColor = new Color(0.36f, 0.22f, 0.16f);
            line.sortingOrder = 9;
            var dogSled = team.AddComponent<DogSled>();
            var siku = people.Find("Siku").GetComponent<Villager>();
            var so = new SerializedObject(dogSled);
            so.FindProperty("_driver").objectReferenceValue = siku;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_sled").objectReferenceValue = sled.GetComponent<SpriteRenderer>();
            so.FindProperty("_line").objectReferenceValue = line;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), new[] { coats[0], coats[1], coats[2], coats[0] }.SelectMany(c => c).ToArray());
            so.FindProperty("_track").rectValue = new Rect(At(IcePlan.SledTrack.position), IcePlan.SledTrack.size);
            so.FindProperty("_park").floatValue = At(new Vector2(IcePlan.SledPark, 0f)).x;
            so.ApplyModifiedPropertiesWithoutUndo();
            so = new SerializedObject(siku);
            so.FindProperty("_sled").objectReferenceValue = dogSled;
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(LakeVillageSetup.Put(root, "Vieux husky du camp", At(FireDog), coats[2][1]).AddComponent<CampDog>());
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_cycle").objectReferenceValue = cycle;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), coats[2]);
            so.FindProperty("_vigil").vector2Value = At(VigilDog);
            so.ApplyModifiedPropertiesWithoutUndo();

            Sprite[] poses = Enumerable.Range(0, 6).Select(i => Save($"Renard_{i}", IceVillageArt.Fox(i), IceVillageArt.FoxPivot)).ToArray();
            so = new SerializedObject(LakeVillageSetup.Put(root, "Renard polaire", At(FoxWatch), poses[1]).AddComponent<SnowFox>());
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_player").objectReferenceValue = player;
            LakeVillageSetup.Fill(so.FindProperty("_frames"), poses);
            Spots(so.FindProperty("_dens"), FoxDens);
            so.ApplyModifiedPropertiesWithoutUndo();

            Sprite[] stages = Enumerable.Range(0, IceVillageArt.IglooStages).Select(i => Save($"Igloo_{i}", IceVillageArt.Igloo(i), IceVillageArt.IglooPivot)).ToArray();
            GameObject igloo = LakeVillageSetup.Put(root, "Igloo de Nuka", At(IcePlan.Igloo), stages[0]);
            LakeVillageSetup.Solid(igloo, new Rect(-1.7f, 0f, 3.6f, 1.1f));
            so = new SerializedObject(igloo.AddComponent<IglooSite>());
            so.FindProperty("_cycle").objectReferenceValue = cycle;
            LakeVillageSetup.Fill(so.FindProperty("_stages"), stages);
            so.FindProperty("_lit").objectReferenceValue = Save("Igloo_Eclaire", IceVillageArt.Igloo(IceVillageArt.IglooStages - 1, lit: true), IceVillageArt.IglooPivot);
            so.FindProperty("_glow").objectReferenceValue = glow;
            so.ApplyModifiedPropertiesWithoutUndo();

            var sky = new GameObject("Aurore boréale");
            sky.transform.SetParent(root, false);
            var aurora = sky.AddComponent<AuroraSky>();   // ajoute aussi son maillage
            var curtain = sky.GetComponent<MeshRenderer>();
            curtain.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");   // celui d'URP n'affiche pas les maillages
            curtain.sortingOrder = 5;   // sur la glace, sous les gens et les cabanes
            so = new SerializedObject(aurora);
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_cycle").objectReferenceValue = cycle;
            so.FindProperty("_weather").objectReferenceValue = Object.FindAnyObjectByType<WeatherSystem>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Pose les habitants de la banquise dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les habitants de la Banquise")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildLogCabin(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install(player);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
