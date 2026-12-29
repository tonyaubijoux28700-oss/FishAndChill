using FishAndChill.Player;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le haut du phare dans la scène. <see cref="BuildTop"/> (appelé par <c>MapSetup</c>) pose la galerie où l'on marche
    /// (<see cref="LighthouseTop"/>, dessins <see cref="LighthouseTopArt"/>) ; <see cref="Install"/> (appelé par
    /// <c>PrototypeSetup</c>) enregistre les dessins du large (<see cref="LookoutArt"/>) dans <c>Art/UI/Phare/</c> et pose
    /// <see cref="LighthouseLookout"/> sur l'objet « Partie ».
    /// </summary>
    public static class LookoutSetup
    {
        private const string Folder = "Assets/_Project/Art/UI/Phare";

        /// <summary>La galerie du haut du phare : pièce hors de l'île, lanterne et longue-vue triées avec le pêcheur.</summary>
        public static LighthouseTop BuildTop(GameObject lighthouse, Vector2 interiorOrigin, WorldMap map, PlayerMovement player, CameraFollow follow)
        {
            const string folder = "Assets/_Project/Art/Buildings";
            int ppu = VolumeCanvas.PixelsPerUnit;
            Sprite room = PixelArt.Save($"{folder}/Phare_Galerie.png", LighthouseTopArt.Room(), ppu, Vector2.zero);
            Sprite lantern = PixelArt.Save($"{folder}/Phare_Lanterne.png", LighthouseTopArt.Lantern(), ppu, LighthouseTopArt.LanternPivot);
            Sprite scope = PixelArt.Save($"{folder}/Phare_LongueVue.png", LighthouseTopArt.Telescope(), ppu, LighthouseTopArt.ScopePivot);

            var top = lighthouse.GetComponent<LighthouseTop>();
            if (top == null) top = lighthouse.AddComponent<LighthouseTop>();
            var so = new SerializedObject(top);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = map;
            so.FindProperty("_camera").objectReferenceValue = follow;
            so.FindProperty("_interiorOrigin").vector2Value = interiorOrigin;
            so.FindProperty("_footprint").vector2Value = new Vector2(1.9f, 0.9f);
            so.FindProperty("_interiorBackground").colorValue = new Color(0.06f, 0.18f, 0.32f);
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject roomObject = Child("Phare - Galerie", null);
            roomObject.transform.position = interiorOrigin;
            Sprited(Child("Plancher et mer", roomObject.transform), room, -5, Vector2.zero).spriteSortPoint = SpriteSortPoint.Center;
            Sprited(Child("Lanterne", roomObject.transform), lantern, 10, Feet(LighthouseTopArt.LanternFoot));

            // La mer tout autour, qui bouge (4 images en boucle), la galerie au milieu.
            var seaFrames = new Sprite[4];
            for (int f = 0; f < seaFrames.Length; f++)
            {
                seaFrames[f] = PixelArt.Save($"{folder}/Phare_Mer_{f}.png", LighthouseTopArt.Sea(f), ppu, Vector2.zero);
            }

            var seaOffset = new Vector2(LighthouseTopArt.SeaWidth - LighthouseTopArt.Width, LighthouseTopArt.SeaHeight - LighthouseTopArt.Height) * -0.5f / ppu;
            GameObject seaObject = Child("Mer", roomObject.transform);
            Sprited(seaObject, seaFrames[0], -6, seaOffset).spriteSortPoint = SpriteSortPoint.Center;
            var loop = seaObject.GetComponent<SpriteLoop>();
            if (loop == null) loop = seaObject.AddComponent<SpriteLoop>();
            var loopSo = new SerializedObject(loop);
            SerializedProperty frames = loopSo.FindProperty("_frames");
            frames.arraySize = seaFrames.Length;
            for (int f = 0; f < seaFrames.Length; f++) frames.GetArrayElementAtIndex(f).objectReferenceValue = seaFrames[f];
            loopSo.ApplyModifiedPropertiesWithoutUndo();
            Sprited(Child("Longue-vue", roomObject.transform), scope, 10, Feet(LighthouseTopArt.ScopeFoot));
            return top;
        }

        /// <summary>Pixels de la galerie (y depuis le haut) en position dans la pièce (cases, y depuis le bas).</summary>
        private static Vector2 Feet(Vector2 pixels) => new Vector2(pixels.x, LighthouseTopArt.Height - pixels.y) / VolumeCanvas.PixelsPerUnit;

        private static GameObject Child(string name, Transform parent)
        {
            Transform existing = parent != null ? parent.Find(name) : null;
            GameObject go = existing != null ? existing.gameObject : GameObject.Find(name);
            if (go == null)
            {
                go = new GameObject(name);
                if (parent != null) go.transform.SetParent(parent, false);
            }

            return go;
        }

        private static SpriteRenderer Sprited(GameObject go, Sprite sprite, int order, Vector2 local)
        {
            go.transform.localPosition = local;
            var renderer = go.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return renderer;
        }

        public static void Install(GameObject partie, PlayerMovement movement, DayNightCycle cycle, UiSkin skin)
        {
            PixelArt.EnsureFolder(Folder);
            var kept = new System.Collections.Generic.HashSet<string>();
            Sprite Save(string name, Color[,] pixels, Vector2 at)
            {
                kept.Add(name);
                return PixelArt.Save($"{Folder}/{name}.png", pixels, 16, at);
            }

            Sprite gallery = Save("Galerie", LookoutArt.Gallery(), Vector2.zero);
            Sprite mask = Save("LongueVue_Cadre", LookoutArt.ScopeMask(), Vector2.zero);
            var pivot = new Vector2(0.5f, 0f);

            // Les baleines au large, à l'oeil nu.
            var far = new Sprite[WhaleHerd.TotalFrames];
            for (int kind = 0; kind < WhaleHerd.Frames.Length; kind++)
            {
                for (int f = 0; f < WhaleHerd.Frames[kind]; f++)
                {
                    Color[,] pixels = (WhaleKind)kind switch
                    {
                        WhaleKind.Back => LookoutArt.Back(f),
                        WhaleKind.Spout => LookoutArt.Spout(f),
                        WhaleKind.Tail => LookoutArt.Tail(f),
                        WhaleKind.Breach => LookoutArt.Breach(f),
                        _ => LookoutArt.Splash(f),
                    };
                    far[WhaleHerd.IndexOf((WhaleKind)kind, f)] = Save($"Baleine_{(WhaleKind)kind}_{f}_Loin", LookoutArt.Far(pixels), pivot);
                }
            }

            // De près : la baleine et Tuna, lus point par point par SpyglassPainter.
            var closeUps = new Object[]
            {
                Readable(Save("Baleine_Entiere", LookoutArt.WhaleBody(), Vector2.zero)), Readable(Save("Baleine_Queue", LookoutArt.WhaleTail(), Vector2.zero)),
                Readable(Save("Tuna_Gorge", TunaArt.StrikeLayer(0), Vector2.zero)), Readable(Save("Tuna_Machoire", TunaArt.StrikeLayer(1), Vector2.zero)),
                Readable(Save("Tuna_Corps", TunaArt.StrikeLayer(2), Vector2.zero)), Readable(Save("Tuna_Decharge", TunaArt.StrikeLayer(3), Vector2.zero)),
            };

            var gull = new Sprite[3];
            var gullBig = new Sprite[3];
            for (int f = 0; f < 3; f++)
            {
                gull[f] = Save($"Mouette_{f}", LookoutArt.Gull(f, false), pivot);
                gullBig[f] = Save($"Mouette_Proche_{f}", LookoutArt.Gull(f, true), pivot);
            }

            Sprite wind = Save("Vent", LookoutArt.Wind(), pivot);
            Sprite rainDrop = Save("Goutte", LookoutArt.RainDrop(), pivot);

            // Anciens dessins de ce dossier, tous générés : mers en images fixes, baleines de près, ombre de Tuna.
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!kept.Contains(System.IO.Path.GetFileNameWithoutExtension(path))) AssetDatabase.DeleteAsset(path);
            }

            var lookout = partie.GetComponent<LighthouseLookout>();
            if (lookout == null) lookout = partie.AddComponent<LighthouseLookout>();
            var so = new SerializedObject(lookout);
            so.FindProperty("_player").objectReferenceValue = movement;
            so.FindProperty("_cycle").objectReferenceValue = cycle;
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_gallery").objectReferenceValue = gallery;
            so.FindProperty("_scopeMask").objectReferenceValue = mask;
            so.FindProperty("_wind").objectReferenceValue = wind;
            so.FindProperty("_rainDrop").objectReferenceValue = rainDrop;
            so.FindProperty("_weather").objectReferenceValue = Object.FindAnyObjectByType<WeatherSystem>();
            so.FindProperty("_seaShader").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_Project/Shaders/MerDuPhare.shader");
            SetArray(so.FindProperty("_closeUps"), closeUps);
            SetArray(so.FindProperty("_whaleFar"), far);
            SetArray(so.FindProperty("_gull"), gull);
            SetArray(so.FindProperty("_gullBig"), gullBig);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>L'image du sprite, lisible en jeu.</summary>
        private static Texture2D Readable(Sprite sprite)
        {
            string path = AssetDatabase.GetAssetPath(sprite);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (!importer.isReadable)
            {
                importer.isReadable = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void SetArray(SerializedProperty list, Object[] sprites)
        {
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }
    }
}
