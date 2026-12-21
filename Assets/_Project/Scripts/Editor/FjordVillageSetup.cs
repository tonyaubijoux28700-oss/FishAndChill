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
            // Halvor rentre à l'église ; Ingrid et Sander au rorbu rouge près du ponton, où l'on n'entre pas encore.
            villager.FindProperty("_doorstep").vector2Value = At(halvor ? new Vector2(74.5f, 39.7f) : new Vector2(64.5f, 26.4f));
            villager.FindProperty("_focus").vector2Value = halvor ? Vector2.zero : At(Yard + Vector2.up * 1.2f);
            villager.FindProperty("_whereabouts").stringValue = "dans les fjords de Norvège";
            if (id == "sander") villager.FindProperty("_leaderOffset").vector2Value = new Vector2(1.3f, -0.3f);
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
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install(player);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
