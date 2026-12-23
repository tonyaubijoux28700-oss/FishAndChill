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
    /// La vie des fjords de Norvège : Ingrid la pêcheuse, le pasteur Halvor et Sander, le petit-fils d'Ingrid (<see cref="Profiles"/>),
    /// puis leur coin dans la scène (<see cref="Install"/>) : le chantier où Ingrid rebâtit la barque de son père, commande après
    /// commande (<see cref="BoatRebuild"/>), et la barque finie qui fait le tour du fjord. Places en cases dans la région des fjords
    /// (<see cref="FjordPlan"/>).
    /// </summary>
    public static partial class FjordVillageSetup
    {
        private const int Region = 7;
        private const string Folder = "Assets/_Project/Art/Characters/Fjords";
        private const string RootName = "Vie des fjords - Habitants";

        /// <summary>Le chantier, sur la pointe de galets entre le fjord et l'anse, à gauche du ponton.</summary>
        private static readonly Vector2 Yard = new Vector2(52f, 27.4f);

        /// <summary>Le tour que fait la barque finie, au milieu du fjord.</summary>
        private static readonly Vector2 Loop = new Vector2(40.5f, 21.5f);

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>Son coin, la porte où il disparaît le soir et ce qu'il regarde.</summary>
        public static void Settle(SerializedObject villager, string id)
        {
            bool halvor = id == "halvor";
            Vector2 anchor = halvor ? new Vector2(73.5f, 38.4f) : id == "ingrid" ? new Vector2(51.6f, 26.4f) : new Vector2(53.2f, 26.2f);
            villager.FindProperty("_anchor").vector2Value = At(anchor);
            // Halvor rentre à l'église ; Ingrid et Sander dorment dans leur rorbu (BuildRorbu).
            villager.FindProperty("_doorstep").vector2Value = halvor ? At(new Vector2(74.5f, 39.7f)) : Vector2.zero;
            villager.FindProperty("_focus").vector2Value = halvor ? Vector2.zero : At(Yard + Vector2.up * 1.2f);
            villager.FindProperty("_whereabouts").stringValue = "dans les fjords de Norvège";
            if (id == "sander") villager.FindProperty("_leaderOffset").vector2Value = new Vector2(1.3f, -0.3f);
        }

        /// <summary>Le rorbu où l'on entre (indice dans <see cref="FjordPlan.Rorbuer"/>) : le rouge près du ponton.</summary>
        public const int OpenRorbu = 2;

        /// <summary>
        /// Le rorbu d'Ingrid et Sander : 14e maison d'habitant, pièce au-dessus de la maison bleue. Sa porte donne sur la plate-forme
        /// au-dessus de l'eau, rendue praticable depuis la rive (<see cref="WalkableDeck"/>).
        /// </summary>
        public static void BuildRorbu(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find($"Rorbu {OpenRorbu + 1}");   // l'ancienne façade, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            Vector2 origin = map.RegionBounds(Region).min;
            Vector2Int cell = FjordPlan.Build().Rorbuer[OpenRorbu];
            Vector2 foot = origin + new Vector2(cell.x + 0.5f, cell.y + 0.2f);
            ForgetSolid(map, new Rect(foot.x - 1.8f, foot.y, 3.6f, 1.6f));   // l'ancien pied plein, d'avant la porte

            const float doorRise = 43f / VolumeCanvas.PixelsPerUnit;   // du pied des pilotis au seuil de la porte
            Vector2 door = foot + Vector2.up * doorRise;
            Vector2 interior = GameObject.Find("Maison d'habitant 13").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 14f;
            PixelArt.EnsureFolder(Folder);
            var pivot = new Vector2(FjordLandmarkArt.RorbuPivot.x, FjordLandmarkArt.RorbuPivot.y + doorRise * VolumeCanvas.PixelsPerUnit / FjordLandmarkArt.RorbuHeight);
            Sprite sprite = Save("Rorbu", FjordLandmarkArt.Rorbu(), pivot);
            MapSetup.BuildVillagerHouse(13, door, interior, map, player, follow, HomeArt.RorbuHome, sprite, new Vector2(3.6f, 1f));

            GameObject house = GameObject.Find("Maison d'habitant 14");
            WalkableDeck platform = house.GetComponent<WalkableDeck>();
            if (platform == null) platform = house.AddComponent<WalkableDeck>();
            var deck = new SerializedObject(platform);
            deck.FindProperty("_map").objectReferenceValue = map;
            deck.FindProperty("_area").rectValue = new Rect(foot.x - 1.7f, door.y - 1.25f, 3.4f, 1.25f);
            deck.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void ForgetSolid(WorldMap map, Rect solid)
        {
            var so = new SerializedObject(map);
            SerializedProperty list = so.FindProperty("_staticObstacles");
            for (int i = list.arraySize - 1; i >= 0; i--)
            {
                Rect r = list.GetArrayElementAtIndex(i).rectValue;
                if (Vector2.Distance(r.position, solid.position) < 0.01f && Vector2.Distance(r.size, solid.size) < 0.01f) list.DeleteArrayElementAtIndex(i);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        /// <summary>Le chantier et la barque (après la pose des habitants).</summary>
        public static void Install(PlayerMovement player)
        {
            PixelArt.EnsureFolder(Folder);
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;

            var frames = new System.Collections.Generic.List<Sprite>();
            for (int stage = 0; stage < FjordVillageArt.Stages; stage++)
            {
                for (int f = 0; f < 4; f++) frames.Add(Save($"Chantier_{stage}_{f}", FjordVillageArt.Boatyard(stage, f), FjordVillageArt.YardPivot));
            }

            GameObject yard = LakeVillageSetup.Put(root, "Chantier de la barque d'Ingrid", At(Yard), frames[0]);
            LakeVillageSetup.Solid(yard, new Rect(-2f, -0.1f, 4f, 0.6f));
            var so = new SerializedObject(yard.AddComponent<BoatYard>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_cycle").objectReferenceValue = Object.FindAnyObjectByType<DayNightCycle>();
            LakeVillageSetup.Fill(so.FindProperty("_frames"), frames);
            so.FindProperty("_framesPerStage").intValue = 4;
            LakeVillageSetup.Fill(so.FindProperty("_sailing"),
                Enumerable.Range(0, 4).Select(i => Save($"BarqueSousVoile_{i}", FjordVillageArt.Sailing(i), FjordVillageArt.SailPivot)).ToArray());
            so.FindProperty("_loopCenter").vector2Value = At(Loop);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Pose les habitants des fjords dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les habitants des fjords")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildRorbu(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install(player);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
