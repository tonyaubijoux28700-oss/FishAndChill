using System.Collections.Generic;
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
    /// La vie du lac d'Annecy : Josette la fromagère, Camille la peintre et Émile le berger (<see cref="Profiles"/>), puis leur
    /// coin dans la scène (<see cref="Install"/>) : étal, chevalet, troupeau, patou, et le tableau offert au mur de la maison.
    /// Places en cases dans la région du lac (<see cref="LakePlan"/>).
    /// </summary>
    public static class LakeVillageSetup
    {
        private const int Region = 1;
        private const string Folder = "Assets/_Project/Art/Characters/Lac";
        private const string RootName = "Vie du lac - Habitants";

        private static readonly Vector2 Stall = new Vector2(58.4f, 25.5f);
        private static readonly Vector2 Easel = new Vector2(52.5f, 27f);

        /// <summary>Le tour du lac par le sud, du chalet à la prairie.</summary>
        private static readonly Vector2[] ShepherdRoute =
        {
            new Vector2(65.3f, 25.2f), new Vector2(67f, 23f), new Vector2(67f, 18f), new Vector2(57f, 9f), new Vector2(44f, 8f),
            new Vector2(31f, 9f), new Vector2(20f, 14.6f),
        };

        private static readonly Vector2[] Cows = { new Vector2(12.2f, 11.6f), new Vector2(10.2f, 7.6f), new Vector2(20.8f, 8.2f), new Vector2(15.6f, 6.4f) };

        private static CharacterLook Look(int skin, int hairStyle, int hairColor, int top, int topColor, int bottom) =>
            new CharacterLook { Skin = skin, HairStyle = hairStyle, HairColor = hairColor, Hat = 0, Top = top, TopColor = topColor, Bottom = bottom };

        public static bool Lives(string id) => id == "josette" || id == Story.LakePainting.Painter || id == "emile";

        public static VillagerProfile[] Profiles()
        {
            var lake = new[] { "LacAnnecy" };
            VillagerProfile josette = VillagerSetup.Save("josette", "Josette", Look(1, 5, 5, 1, 4, 1),
                new NpcExtras { Skirt = new Color(0.24f, 0.36f, 0.62f), Apron = new Color(0.97f, 0.96f, 0.92f) },
                8f, 18.5f, 0.5f, 1.2f, 4f, 10f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Approche, approche ! Moi, c'est Josette. Le chalet, l'étal, les fromages : tout ça, c'est la maison.",
                        "Goûte-moi ce reblochon. Le lait est de ce matin : mon Émile garde les vaches dans la prairie, de l'autre côté du lac.",
                        "Et toi, tu pêches ? Parfait. Moi, j'ai le fromage, et un poisson du lac au reblochon... Tu vois où je veux en venir.",
                    },
                    Daily = new[]
                    {
                        "Une bonne tomme, c'est comme un bon pêcheur : il faut lui laisser le temps.",
                        "Si Émile te dit que ce sont ses vaches qui font le fromage, dis-lui que c'est moi qui me lève pour le retourner.",
                        "Camille me loue la chambre du haut. Elle paie son loyer en tableaux. Je n'ai plus un mur de libre !",
                        "La croûte du reblochon, ça se mange. Celui qui la laisse, je ne le ressers pas.",
                        "Au printemps, je mets des géraniums au balcon. Les vaches en rêvent toute l'année.",
                    },
                    Rain = new[]
                    {
                        "Il pleut ? Le fromage s'en moque, il est sous la cloche. C'est toi qui vas prendre froid.",
                        "De la pluie sur le lac, et de la soupe sur le feu. Il n'y a pas de mauvais temps.",
                    },
                    Night = new[] { "La nuit tombe. Je remballe, et Émile va encore rentrer avec de la paille plein le béret." },
                    Aquarium = new[] { "{0} espèces à ton aquarium ? Et aucune servie avec du fromage ? Quel gâchis." },
                });
            VillagerSetup.Requests(josette, lake,
                new[] { "J'ai une envie de gratin, et il me manque l'essentiel : {0}. Tu m'en pêcherais ?", "Pour midi, je verrais bien ceci : {0}. Avec un peu de crème, évidemment." },
                new[] { "Le four est chaud, et toujours pas de poisson ({0}) !", "Je patiente, je patiente. Mais le fromage, lui, il coule. ({0})" },
                new[] { "Oh, qu'il est beau ! Il va être encore plus beau sous le reblochon. Tiens, pour toi.", "Parfait ! Reviens ce soir, ça sentira bon jusqu'au ponton." },
                new[] { "C'est ton seul ({0}) ? Garde-le pour ton aquarium, va. Je ferai une omelette." });

            VillagerProfile camille = VillagerSetup.Save(Story.LakePainting.Painter, "Camille", Look(0, 2, 3, 3, 8, 5),
                new NpcExtras { Beret = new Color(0.80f, 0.20f, 0.22f), Pants = new Color(0.28f, 0.38f, 0.58f) },
                9f, 19f, 0.6f, 0.8f, 5f, 12f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Chut... La lumière change. Voilà. C'est fichu. Bonjour quand même, moi c'est Camille.",
                        "Je peins ce lac depuis deux ans. Enfin, je le commence. Il n'a jamais deux fois la même couleur, c'est d'un pénible !",
                        "Il me faudrait un modèle. Des écailles, des vrais reflets... Dis, tu n'aurais pas un poisson sous la main, un de ces jours ?",
                    },
                    Daily = new[]
                    {
                        "Ce bleu est trop vert. Et ce vert est trop bleu. Ne me parle pas du gris.",
                        "Tu as vu le cygne, là-bas ? Dès que je prends mon pinceau, il se retourne. Il le fait exprès.",
                        "Josette dit que c'est très joli. Josette dit ça de tout, sauf du fromage des autres.",
                        "Reculer de trois pas, plisser les yeux, soupirer. C'est ça, la peinture.",
                        "Le sapin de l'îlot est tout seul depuis toujours. C'est le seul ici qui tienne la pose.",
                    },
                    Rain = new[]
                    {
                        "La pluie ! Enfin un lac qui ne me demande pas de reflets.",
                        "Si mon tableau coule, je dirai que c'est de l'aquarelle.",
                    },
                    Night = new[] { "Le soir, tout devient bleu. C'est magnifique, et je n'y vois plus rien." },
                    Aquarium = new[] { "{0} espèces, et elles bougent toutes ? Je n'arriverais jamais à les peindre." },
                });
            VillagerSetup.Requests(camille, lake,
                new[] { "J'ai trouvé ce qu'il manque à mon tableau ! Un modèle : {0}. Tu peux m'en apporter un ?", "Pour la suite du tableau, il me faut ces couleurs-là : {0}." },
                new[] { "J'attends mon modèle ({0}) pour continuer. Sans lui, je vais encore tout effacer.", "Toujours pas de modèle ({0}) ? Je taille mes crayons, alors." },
                new[] { "Oh, quelle merveille ! Pose-le là, dans la lumière." },
                new[] { "Ton unique exemplaire ({0}) ? Non, non, il doit d'abord poser pour ton aquarium. J'attendrai le suivant." });

            VillagerProfile emile = VillagerSetup.Save("emile", "Émile", Look(1, 0, 5, 1, 3, 2),
                new NpcExtras { Beard = new Color(0.88f, 0.87f, 0.84f), Beret = new Color(0.20f, 0.19f, 0.24f), Pants = new Color(0.42f, 0.31f, 0.22f) },
                6.5f, 17.5f, 3f, 1.6f, 5f, 12f,
                new VillagerLines
                {
                    Intro = new[]
                    {
                        "Doucement, Marquise, c'est juste un pêcheur... Oh. Bonjour. Je parlais à la vache.",
                        "Émile. Le berger. Il y a Marquise, Noisette, Duchesse et Pâquerette. Et Flocon, le patou. C'est lui le chef.",
                        "Voilà. D'habitude, je ne parle pas autant.",
                    },
                    Daily = new[]
                    {
                        "Hm. Beau temps. Noisette est d'accord.",
                        "Duchesse boude. Elle a vu un papillon, il ne s'est pas posé sur elle.",
                        "Flocon t'aime bien. Moi aussi, sûrement.",
                        "Le tour du lac, je le fais matin et soir. Quarante ans. Il n'a pas rétréci.",
                        "Les cloches ? C'est pour savoir où elles sont. Enfin, c'est pour qu'elles sachent où je suis.",
                    },
                    Rain = new[]
                    {
                        "Il pleut. Les vaches le savaient. Moi, on ne me dit rien.",
                        "Flocon mouillé, c'est trois jours d'odeur. Garde tes distances.",
                    },
                    Night = new[] { "La nuit, on rentre. Josette n'aime pas réchauffer la soupe." },
                    Aquarium = new[] { "{0} espèces... Et tu leur as donné un nom, à chacune ? Il faut." },
                });
            VillagerSetup.Requests(emile, lake,
                new[] { "C'est bientôt la fête de Josette. Elle aime ça : {0}. Moi, je n'ai jamais su pêcher.", "Dis. Il me faudrait ceci : {0}. Ne le dis pas aux vaches." },
                new[] { "Le poisson ({0}) ? Non, rien ne presse. Pâquerette demandait.", "Toujours rien ({0}) ? Hm. Flocon non plus n'a rien pris." },
                new[] { "Ah. Merci. Tu vois, Marquise ? Je t'avais dit.", "Beau poisson. Josette va m'embrasser. Tiens." },
                new[] { "Le seul que tu as ({0}) ? Garde-le. On ne sépare pas le premier du troupeau." });
            return new[] { josette, camille, emile };
        }

        private static WorldMap Map => Object.FindAnyObjectByType<WorldMap>();

        private static Vector2 At(Vector2 cell) => Map.RegionBounds(Region).min + cell;

        /// <summary>Sa porte, son coin, son chemin et ce qu'il regarde.</summary>
        public static void Settle(SerializedObject villager, string id)
        {
            Vector2 anchor = id == "josette" ? Stall + new Vector2(-0.3f, 0.75f) : id == "emile" ? new Vector2(16.5f, 10.8f) : Easel + new Vector2(1.3f, 0f);
            Vector2[] route = id == "emile" ? ShepherdRoute : new[] { new Vector2(60.2f, 25.2f), new Vector2(60.2f, 26.5f) };
            villager.FindProperty("_anchor").vector2Value = At(anchor);
            villager.FindProperty("_focus").vector2Value = id == "josette" ? At(anchor) + Vector2.down * 5f : id == "emile" ? Vector2.zero : At(Easel);
            villager.FindProperty("_whereabouts").stringValue = "au lac d'Annecy";
            SerializedProperty list = villager.FindProperty("_route");
            list.arraySize = route.Length;
            for (int i = 0; i < route.Length; i++) list.GetArrayElementAtIndex(i).vector2Value = At(route[i]);
        }

        /// <summary>Le chalet : façade au bout de la presqu'île, pièce au-dessus des autres intérieurs (70 cases plus haut que la cabane de Chiyo).</summary>
        public static void BuildChalet(WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            GameObject facade = GameObject.Find("Chalet du lac");   // l'ancienne façade, sans porte
            if (facade != null) Object.DestroyImmediate(facade);
            Vector2 interior = GameObject.Find("Maison d'habitant 9").GetComponent<VillagerHouseBuilding>().InteriorOrigin + Vector2.up * 70f;
            Sprite chalet = PixelArt.Save("Assets/_Project/Art/Buildings/Lac_Chalet.png", LakeLandmarkArt.Chalet(), VolumeCanvas.PixelsPerUnit, LakeLandmarkArt.ChaletPivot);
            MapSetup.BuildVillagerHouse(9, map.RegionBounds(Region).min + new Vector2(62.5f, 26f), interior, map, player, follow, HomeArt.Chalet, chalet, new Vector2(3.6f, 2.3f));
        }

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{Folder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        internal static GameObject Put(Transform root, string name, Vector2 at, Sprite sprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = at;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 10;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return go;
        }

        internal static void Solid(GameObject go, Rect foot)
        {
            var so = new SerializedObject(go.AddComponent<SolidProp>());
            so.FindProperty("_map").objectReferenceValue = Map;
            so.FindProperty("_foot").rectValue = foot;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void Fill(SerializedProperty list, IReadOnlyList<Sprite> sprites)
        {
            list.arraySize = sprites.Count;
            for (int i = 0; i < sprites.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }

        /// <summary>Étal, chevalet, vaches, patou et tableau offert (après la pose des habitants).</summary>
        public static void Install(PlayerMovement player)
        {
            PixelArt.EnsureFolder(Folder);
            GameObject old = GameObject.Find(RootName);
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject(RootName).transform;

            Solid(Put(root, "Étal de Josette", At(Stall), Save("Etal", LakeVillageArt.CheeseStall(), LakeVillageArt.StallPivot)), new Rect(-1.15f, -0.05f, 2.3f, 0.45f));

            Sprite[] stages = Enumerable.Range(0, LakeVillageArt.PaintingStages).Select(i => Save($"Chevalet_{i}", LakeVillageArt.Easel(i), LakeVillageArt.EaselPivot)).ToArray();
            GameObject easel = Put(root, "Chevalet de Camille", At(Easel), stages[0]);
            Solid(easel, new Rect(-0.4f, -0.02f, 0.8f, 0.3f));
            var easelSo = new SerializedObject(easel.AddComponent<PaintingEasel>());
            Fill(easelSo.FindProperty("_stages"), stages);
            easelSo.ApplyModifiedPropertiesWithoutUndo();

            var herd = new GameObject("Vaches d'Émile");
            herd.transform.SetParent(root, false);
            var herdSo = new SerializedObject(herd.AddComponent<Herd>());
            herdSo.FindProperty("_map").objectReferenceValue = Map;
            herdSo.FindProperty("_region").intValue = Region;
            herdSo.FindProperty("_player").objectReferenceValue = player;
            Fill(herdSo.FindProperty("_frames"), Enumerable.Range(0, 4).Select(i => Save($"Vache_{i}", LakeVillageArt.Cow(i), LakeVillageArt.CowPivot)).ToArray());
            SerializedProperty spots = herdSo.FindProperty("_spots");
            spots.arraySize = Cows.Length;
            for (int i = 0; i < Cows.Length; i++) spots.GetArrayElementAtIndex(i).vector2Value = At(Cows[i]);
            herdSo.ApplyModifiedPropertiesWithoutUndo();

            Sprite[] dogFrames = Enumerable.Range(0, 6).Select(i => Save($"Patou_{i}", LakeVillageArt.SheepDog(i), LakeVillageArt.DogPivot)).ToArray();
            var dogSo = new SerializedObject(Put(root, "Flocon, le patou", At(new Vector2(18f, 10.6f)), dogFrames[0]).AddComponent<VillagerDog>());
            dogSo.FindProperty("_master").objectReferenceValue = GameObject.Find("Habitants").transform.Find("Émile").GetComponent<Villager>();
            dogSo.FindProperty("_map").objectReferenceValue = Map;
            dogSo.FindProperty("_player").objectReferenceValue = player;
            Fill(dogSo.FindProperty("_frames"), dogFrames);
            dogSo.FindProperty("_basket").vector2Value = GameObject.Find("Maison d'habitant 10").GetComponent<VillagerHouseBuilding>().InteriorOrigin + HomeArt.DogBasket;
            dogSo.ApplyModifiedPropertiesWithoutUndo();

            // Le tableau offert, au mur de la maison du pêcheur, à droite du poisson empaillé.
            var house = Object.FindAnyObjectByType<HouseBuilding>();
            GameObject painting = Put(root, "Tableau de Camille", house.InteriorOrigin + new Vector2(8.25f, 6.3f), Save("Tableau", LakeVillageArt.FramedPainting(), Vector2.one * 0.5f));
            painting.GetComponent<SpriteRenderer>().sortingOrder = -4;
            painting.AddComponent<PaintingEasel>();
        }

        /// <summary>Pose les habitants du lac dans la scène ouverte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les habitants du lac")]
        public static void InstallInOpenScene()
        {
            var player = Object.FindAnyObjectByType<PlayerMovement>();
            BuildChalet(Map, player, Object.FindAnyObjectByType<CameraFollow>());
            VillagerSetup.Place(Profiles(), null, Vector2.zero, Map, player, Object.FindAnyObjectByType<DayNightCycle>(),
                Object.FindAnyObjectByType<WeatherSystem>(), Object.FindAnyObjectByType<PlayerProgress>());
            Install(player);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(player.gameObject.scene);
        }
    }
}
