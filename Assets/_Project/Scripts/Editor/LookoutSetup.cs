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
        private static readonly string[] Lights = { "Jour", "Soir", "Nuit" };
        private const int SeaFrames = 4;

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
            var panoramas = new Sprite[3 * SeaFrames];
            var scopeSeas = new Sprite[3 * SeaFrames];
            for (int i = 0; i < 3; i++)
            {
                for (int f = 0; f < SeaFrames; f++)
                {
                    panoramas[i * SeaFrames + f] = PixelArt.Save($"{Folder}/Large_{Lights[i]}_{f}.png", LookoutArt.Panorama(i, f), 16, Vector2.zero);
                    scopeSeas[i * SeaFrames + f] = PixelArt.Save($"{Folder}/LongueVue_Mer_{Lights[i]}_{f}.png", LookoutArt.ScopeSea(i, f), 16, Vector2.zero);
                }
            }

            Sprite gallery = PixelArt.Save($"{Folder}/Galerie.png", LookoutArt.Gallery(), 16, Vector2.zero);
            Sprite mask = PixelArt.Save($"{Folder}/LongueVue_Cercle.png", LookoutArt.ScopeMask(), 16, Vector2.zero);
            var pivot = new Vector2(0.5f, 0f);

            var near = new Sprite[WhaleHerd.TotalFrames];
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
                    int index = WhaleHerd.IndexOf((WhaleKind)kind, f);
                    string name = $"Baleine_{(WhaleKind)kind}_{f}";
                    near[index] = PixelArt.Save($"{Folder}/{name}.png", pixels, 16, pivot);
                    far[index] = PixelArt.Save($"{Folder}/{name}_Loin.png", LookoutArt.Far(pixels), 16, pivot);
                }
            }

            var gull = new Sprite[3];
            var gullBig = new Sprite[3];
            for (int f = 0; f < 3; f++)
            {
                gull[f] = PixelArt.Save($"{Folder}/Mouette_{f}.png", LookoutArt.Gull(f, false), 16, pivot);
                gullBig[f] = PixelArt.Save($"{Folder}/Mouette_Proche_{f}.png", LookoutArt.Gull(f, true), 16, pivot);
            }

            Sprite wind = PixelArt.Save($"{Folder}/Vent.png", LookoutArt.Wind(), 16, pivot);
            Sprite rainDrop = PixelArt.Save($"{Folder}/Goutte.png", LookoutArt.RainDrop(), 16, pivot);
            var legendNear = new Sprite[LookoutArt.LegendShadowFrames];
            var legendFar = new Sprite[LookoutArt.LegendShadowFrames];
            for (int f = 0; f < legendNear.Length; f++)
            {
                Color[,] shadow = LookoutArt.LegendShadow(f);
                legendNear[f] = PixelArt.Save($"{Folder}/Ombre_Legende_{f}.png", shadow, 16, pivot);
                legendFar[f] = PixelArt.Save($"{Folder}/Ombre_Legende_{f}_Loin.png", LookoutArt.Far(shadow), 16, pivot);
            }


            // Anciens dessins (une seule image par pose, mer fixe).
            foreach (string old in new[] { "Large_Jour", "Large_Soir", "Large_Nuit", "LongueVue_Mer_Jour", "LongueVue_Mer_Soir", "LongueVue_Mer_Nuit" })
            {
                AssetDatabase.DeleteAsset($"{Folder}/{old}.png");
            }

            foreach (string guid in AssetDatabase.FindAssets("Baleine_", new[] { Folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string file = System.IO.Path.GetFileNameWithoutExtension(path);
                if (!char.IsDigit(file.Replace("_Loin", "")[file.Replace("_Loin", "").Length - 1])) AssetDatabase.DeleteAsset(path);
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
            SetArray(so.FindProperty("_panoramas"), panoramas);
            SetArray(so.FindProperty("_scopeSeas"), scopeSeas);
            SetArray(so.FindProperty("_whaleNear"), near);
            SetArray(so.FindProperty("_whaleFar"), far);
            SetArray(so.FindProperty("_gull"), gull);
            SetArray(so.FindProperty("_gullBig"), gullBig);
            SetArray(so.FindProperty("_legendNear"), legendNear);
            SetArray(so.FindProperty("_legendFar"), legendFar);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(SerializedProperty list, Sprite[] sprites)
        {
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }
    }
}
