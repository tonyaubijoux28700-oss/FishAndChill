using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La chasse au trésor dans la scène : dessins des dix trésors, du coffre, du trou de pelle et de la croix rouge peinte
    /// au sol (<c>Art/UI/Tresors/</c>),
    /// et le <see cref="TreasureDig"/> sur l'objet « Partie », relié à la pêche, au joueur, à la carte, au voyage et à la
    /// banquise (où l'on ne creuse que dans la neige).
    /// </summary>
    public static class TreasureSetup
    {
        private const string Folder = "Assets/_Project/Art/UI/Tresors";

        public static void Install(GameObject partie, FishingController fishing, PlayerMovement player, ZoneTravel travel, PlayerProgress progress)
        {
            PixelArt.EnsureFolder(Folder);
            var treasures = new Sprite[TreasureLore.Count];
            for (int i = 0; i < treasures.Length; i++)
            {
                treasures[i] = PixelArt.Save($"{Folder}/Tresor_{TreasureLore.At(i).ZoneId}.png", TreasureArt.Treasure(i), VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0.5f));
            }

            Sprite hole = PixelArt.Save($"{Folder}/Trou_Pelle.png", TreasureArt.DugHole(), VolumeCanvas.PixelsPerUnit, new Vector2(0.43f, 0.4f));
            Sprite closed = PixelArt.Save($"{Folder}/Coffre_Ferme.png", TreasureArt.Chest(false), VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0.08f));
            Sprite open = PixelArt.Save($"{Folder}/Coffre_Ouvert.png", TreasureArt.Chest(true), VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0.08f));
            Sprite mark = PixelArt.Save($"{Folder}/Croix_Tresor.png", TreasureArt.TreasureMark(), VolumeCanvas.PixelsPerUnit, new Vector2(0.5f, 0.5f));

            var dig = partie.GetComponent<TreasureDig>();
            if (dig == null) dig = partie.AddComponent<TreasureDig>();
            var so = new SerializedObject(dig);
            so.FindProperty("_fishing").objectReferenceValue = fishing;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_map").objectReferenceValue = Object.FindAnyObjectByType<WorldMap>();
            so.FindProperty("_travel").objectReferenceValue = travel;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_ice").objectReferenceValue = Object.FindAnyObjectByType<IceHoles>();
            SerializedProperty list = so.FindProperty("_treasures");
            list.arraySize = treasures.Length;
            for (int i = 0; i < treasures.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = treasures[i];
            so.FindProperty("_hole").objectReferenceValue = hole;
            so.FindProperty("_chestClosed").objectReferenceValue = closed;
            so.FindProperty("_chestOpen").objectReferenceValue = open;
            so.FindProperty("_markSprite").objectReferenceValue = mark;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
