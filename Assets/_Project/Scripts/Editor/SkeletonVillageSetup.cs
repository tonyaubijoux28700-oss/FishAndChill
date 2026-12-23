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
    /// La Côte des Squelettes n'a qu'un seul habitant : Naar, silhouette voilée dont on ne voit jamais le visage, qui veille le
    /// jour devant le cargo échoué (<see cref="Profiles"/>), y rallume un fanal, commande après commande (<see cref="Install"/>,
    /// <see cref="WreckLight"/>), et passe la nuit dans la cabane du prospecteur, à la bougie (<see cref="BuildShack"/>). Places en cases dans la région (<see cref="SkeletonPlan"/>).
    /// </summary>
    public static class SkeletonVillageSetup
    {
        private const int Region = 6;
        private const string Folder = "Assets/_Project/Art/Characters/Squelettes";
        private const string RootName = "Vie de la Côte des Squelettes - Fanal";

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>Le pied du cargo (le pivot de son image).</summary>
        private static Vector2 Wreck
        {
            get
            {
                Vector2Int cell = SkeletonPlan.Build().Wreck;
                return new Vector2(cell.x + 0.5f, cell.y);
            }
        }

        public static VillagerProfile[] Profiles()
        {
            VillagerProfile naar = VillagerSetup.Save(WreckLight.Keeper, "Naar",
                new CharacterLook { Skin = 4, HairStyle = 0, HairColor = 1, Hat = 0, Top = 1, TopColor = 9, Bottom = 7 },
                new NpcExtras { Veil = new Color(0.24f, 0.27f, 0.38f), Robe = new Color(0.62f, 0.46f, 0.28f) },
                6f, 20f, 2f, 0.5f, 8f, 18f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "...",
                        "Tu marches comme quelqu'un qui n'a pas peur du sable. Il s'en souviendra.",
                        "On m'appelle Naar. Le reste, le vent l'a effacé.",
                        "Ce cargo a suivi une lumière, une nuit de brume. Elle mentait. Je veux en allumer une vraie.",
                    },
                    Daily = new[]
                    {
                        "Le désert et la mer se touchent ici. Aucun des deux ne cède.",
                        "J'ai compté les épaves. Puis j'ai arrêté. Elles, non.",
                        "La baleine est venue mourir face aux dunes. Je crois qu'elle voulait voir.",
                        "Tu regardes mon voile. Tout le monde le regarde. Personne ne demande.",
                        "La cabane, à l'est, était à un chercheur de diamants. Il n'en a plus besoin. J'y garde une bougie.",
                        "Marche là où le sable est dur. Ailleurs, il écoute.",
                    },
                    Rain = new[]
                    {
                        "La pluie. Ici, on la salue. On ne sait jamais si elle reviendra.",
                        "Écoute. Le désert boit.",
                    },
                    Night = new[]
                    {
                        "La nuit, une lanterne se promène au large. Ne la suis pas.",
                        "Je ne dors pas. Quelqu'un doit garder la flamme.",
                        "Si une bougie faiblit, ne regarde pas les fenêtres.",
                        "Trois voiles pendent chez moi. N'en compte jamais quatre.",
                    },
                    Aquarium = new[] { "{0} espèces, derrière du verre. Est-ce qu'elles rêvent encore du large ?" },
                });
            VillagerSetup.Requests(naar, new[] { "CoteDesSquelettes" },
                new[]
                {
                    "La mer garde quelque chose qu'il me faut : {0}. Je l'échangerai contre ce qui manque au fanal.",
                    "Un poisson : {0}. Ne demande pas pourquoi. Apporte-le.",
                },
                new[] { "Pas encore ({0}). Le sable sait attendre. Moi aussi.", "La brume revient. Le poisson, non ({0})." },
                new[] { "Bien. Prends ceci. Les pièces ne valent rien dans le désert.", "Tu tiens parole. C'est rare, sur cette côte." },
                new[] { "Le seul que tu as ({0}) ? Garde-le. Je ne prends pas ce qui est unique." });
            return new[] { naar };
        }

        /// <summary>Devant le cargo, tourné vers le large ; la nuit, dans sa cabane.</summary>
        public static void Settle(SerializedObject villager)
        {
            villager.FindProperty("_anchor").vector2Value = At(Wreck + new Vector2(2f, -1.1f));
            villager.FindProperty("_doorstep").vector2Value = Vector2.zero;
            villager.FindProperty("_focus").vector2Value = At(Wreck + new Vector2(2f, -30f));
            villager.FindProperty("_whereabouts").stringValue = "sur la Côte des Squelettes";
        }

        /// <summary>
        /// La cabane du prospecteur, où l'on entre : 15e maison d'habitant, pièce au-dessus de celle du rorbu, éclairée par une seule
        /// bougie (<see cref="CandleRoom"/>).
        /// </summary>
        public static void BuildShack(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find("Cabane du prospecteur");   // l'ancien décor, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            Vector2 origin = map.RegionBounds(Region).min;
            Vector2Int cell = SkeletonPlan.Build().Shack;
            FjordVillageSetup.ForgetSolid(map, new Rect(origin.x + cell.x + 0.2f - 1.9f, origin.y + cell.y - 0.1f, 3.8f, 2.1f));   // son ancien pied plein

            const int ppu = VolumeCanvas.PixelsPerUnit;
            const float doorX = 66f, wallsX = 71f;   // la porte qui pend et le milieu des murs, sur l'image
            var door = new Vector2(origin.x + cell.x + 0.5f + (doorX - SkeletonLandmarkArt.ShackWidth * 0.5f) / ppu, origin.y + cell.y);
            Vector2 interior = GameObject.Find("Maison d'habitant 14").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 14f;
            PixelArt.EnsureFolder(Folder);
            Sprite sprite = PixelArt.Save($"{Folder}/Cabane.png", SkeletonLandmarkArt.Shack(), ppu, new Vector2(doorX / SkeletonLandmarkArt.ShackWidth, SkeletonLandmarkArt.ShackPivot.y));
            MapSetup.BuildVillagerHouse(14, door, interior, map, player, follow, HomeArt.DarkShack, sprite, new Vector2(3.8f, 2f), (wallsX - doorX) / ppu);

            // La bougie : la flamme brille dans le noir, le reste n'est vu que par elle.
            var glow = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
            Transform room = GameObject.Find("Maison d'habitant 15 - Intérieur").transform;
            var flame = room.Find("Animation - Feux").GetComponent<SpriteRenderer>();
            flame.sharedMaterial = glow;
            flame.sortingOrder = -2;
            Sprite Layer(string file, Color[,] pixels) => PixelArt.Save($"{Folder}/Cabane_{file}.png", pixels, ppu, Vector2.zero);

            CandleRoom candle = room.GetComponent<CandleRoom>();
            if (candle == null) candle = room.gameObject.AddComponent<CandleRoom>();
            var so = new SerializedObject(candle);
            so.FindProperty("_house").objectReferenceValue = GameObject.Find("Maison d'habitant 15").GetComponent<VillagerHouseBuilding>();
            so.FindProperty("_player").objectReferenceValue = player.transform;
            so.FindProperty("_flame").objectReferenceValue = flame;
            LakeVillageSetup.Fill(so.FindProperty("_dying"), Enumerable.Range(0, HomeArt.FastFrames).Select(i => Layer($"Mourante_{i}", HomeArt.DyingFlame(i))).ToArray());
            LakeVillageSetup.Fill(so.FindProperty("_shadows"), Enumerable.Range(0, HomeArt.ShadowFrames).Select(i => Layer($"Ombres_{i}", HomeArt.ShackShadows(i))).ToArray());
            LakeVillageSetup.Fill(so.FindProperty("_eyes"), Enumerable.Range(0, 9).Select(i => Layer($"Yeux_{i / 3}_{i % 3}", HomeArt.WatchingEyes(i / 3, i % 3 - 1))).ToArray());
            so.FindProperty("_veilEyes").objectReferenceValue = Layer("Voile", HomeArt.VeilEyes());
            so.FindProperty("_dollTurned").objectReferenceValue = Layer("Poupee", HomeArt.DollTurned());
            so.FindProperty("_glow").objectReferenceValue = glow;
            so.FindProperty("_lit").objectReferenceValue = room.Find("Sol et murs").GetComponent<SpriteRenderer>().sharedMaterial;
            so.FindProperty("_candle").vector2Value = new Vector2(HomeArt.ShackFlame.x, HomeArt.Height - HomeArt.ShackFlame.y) / ppu;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Sprite Save(string file, Color[,] pixels) =>
            PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, SkeletonLandmarkArt.WreckPivot);

        /// <summary>Le fanal sur le cargo.</summary>
        public static void Install()
        {
            PixelArt.EnsureFolder(Folder);
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;

            Sprite[] stages = Enumerable.Range(0, SkeletonVillageArt.Stages).Select(i => Save($"Fanal_{i}", SkeletonVillageArt.Beacon(i))).ToArray();
            Sprite[] shining = Enumerable.Range(0, SkeletonVillageArt.ShineFrames).Select(i => Save($"Fanal_Allume_{i}", SkeletonVillageArt.Shine(i))).ToArray();
            GameObject beacon = LakeVillageSetup.Put(root, "Fanal du cargo", At(Wreck), stages[0]);
            var renderer = beacon.GetComponent<SpriteRenderer>();
            renderer.sortingOrder = 11;   // juste devant le cargo, posé au même point
            renderer.enabled = false;     // rien avant la première commande
            var so = new SerializedObject(beacon.AddComponent<WreckBeacon>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_region").intValue = Region;
            so.FindProperty("_cycle").objectReferenceValue = Object.FindAnyObjectByType<DayNightCycle>();
            LakeVillageSetup.Fill(so.FindProperty("_stages"), stages);
            LakeVillageSetup.Fill(so.FindProperty("_shining"), shining);
            so.FindProperty("_glow").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
            Vector2 lamp = SkeletonVillageArt.Lamp;
            so.FindProperty("_lamp").vector2Value = new Vector2(lamp.x - SkeletonLandmarkArt.WreckWidth * 0.5f,
                SkeletonLandmarkArt.WreckHeight * (1f - SkeletonLandmarkArt.WreckPivot.y) - lamp.y) / VolumeCanvas.PixelsPerUnit;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Pose Naar et son fanal dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer Naar sur la Côte des Squelettes")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildShack(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
