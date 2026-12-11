using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Save;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le petit aquarium de la maison dans la scène. <see cref="BuildCabinet"/> (appelé par <c>MapSetup</c>) pose le meuble
    /// dans la pièce ; <see cref="Install"/> (appelé par <c>PrototypeSetup</c>) enregistre le gros plan et l'alevin
    /// (<see cref="HomeTankArt"/>) dans <c>Art/UI/PetitAquarium/</c> et pose <see cref="HomeTankView"/> sur l'objet « Partie ».
    /// </summary>
    public static class HomeTankSetup
    {
        private const string Folder = "Assets/_Project/Art/UI/PetitAquarium";

        /// <summary>Le meuble et son bac, contre le mur du fond de la maison (trié avec le pêcheur).</summary>
        public static void BuildCabinet(HouseBuilding house, Transform room)
        {
            Sprite cabinet = PixelArt.Save("Assets/_Project/Art/Buildings/Maison_PetitAquarium.png", HomeTankArt.Cabinet(),
                VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0f));
            Transform existing = room.Find("Petit aquarium");
            GameObject go = existing != null ? existing.gameObject : new GameObject("Petit aquarium");
            go.transform.SetParent(room, false);
            go.transform.position = house.TankSpot;
            var renderer = go.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = cabinet;
            renderer.sortingOrder = 10;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
        }

        public static void Install(GameObject partie, PlayerMovement movement, DayNightCycle cycle, UiSkin skin, PlayerProgress progress, SaveManager save)
        {
            PixelArt.EnsureFolder(Folder);
            var closeUp = new Sprite[HomeTankArt.Frames];
            for (int f = 0; f < closeUp.Length; f++)
            {
                closeUp[f] = PixelArt.Save($"{Folder}/GrosPlan_{f}.png", HomeTankArt.CloseUp(f), 16 * HomeTankArt.Detail, Vector2.zero);
            }

            var fry = new Sprite[2];
            for (int f = 0; f < fry.Length; f++)
            {
                fry[f] = PixelArt.Save($"{Folder}/Alevin_{f}.png", HomeTankArt.Fry(f), VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0.5f));
            }

            var view = partie.GetComponent<HomeTankView>();
            if (view == null) view = partie.AddComponent<HomeTankView>();
            var so = new SerializedObject(view);
            so.FindProperty("_player").objectReferenceValue = movement;
            so.FindProperty("_cycle").objectReferenceValue = cycle;
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_save").objectReferenceValue = save;
            SetArray(so.FindProperty("_closeUp"), closeUp);
            SetArray(so.FindProperty("_fry"), fry);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(SerializedProperty list, Sprite[] sprites)
        {
            list.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }
    }
}
