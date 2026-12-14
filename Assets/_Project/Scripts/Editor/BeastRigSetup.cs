using System.IO;
using System.Linq;
using FishAndChill.Collection;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Découpe une bête en pièces animées et les range : une planche (<c>Pieces.png</c>) et une fiche (<see cref="BeastRig"/>).</summary>
    public static class BeastRigSetup
    {
        private const int SheetWidth = 512;

        public static BeastRig Save(string id, string sheetPath, string assetPath, YoungShape[] young) =>
            Save(PrehistoricArt.Animated(id), PrehistoricArt.Revived(id), sheetPath, assetPath, young);

        /// <summary>Pareil pour une légende : <paramref name="still"/> est son dessin immobile.</summary>
        public static BeastRig Save(BeastCutter cut, Color[,] still, string sheetPath, string assetPath, YoungShape[] young)
        {
            BeastPart[] parts = cut.Parts.ToArray();
            Vector2Int[] places = Pack(parts, out int height);
            var sheet = new Color[SheetWidth, height];
            for (int i = 0; i < parts.Length; i++)
            {
                RectInt area = parts[i].Area;
                for (int x = 0; x < area.width; x++)
                for (int y = 0; y < area.height; y++) sheet[places[i].x + x, places[i].y + y] = parts[i].Pixels[y * area.width + x];
            }

            PixelArt.Save(sheetPath, sheet, VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);
            var importer = (TextureImporter)AssetImporter.GetAtPath(sheetPath);
            if (!importer.isReadable)
            {
                importer.isReadable = true;
                importer.SaveAndReimport();
            }

            var rig = AssetDatabase.LoadAssetAtPath<BeastRig>(assetPath);
            if (rig == null)
            {
                rig = ScriptableObject.CreateInstance<BeastRig>();
                AssetDatabase.CreateAsset(rig, assetPath);
            }

            rig.Configure(AssetDatabase.LoadAssetAtPath<Texture2D>(sheetPath), parts, places, new Vector2Int(cut.Width, cut.Height),
                NurseryArt.Bounds(still), cut.Wave, cut.Ink, cut.InkForce, young);
            EditorUtility.SetDirty(rig);
            return rig;
        }

        /// <summary>Range les pièces en rangées, des plus hautes aux plus basses.</summary>
        private static Vector2Int[] Pack(BeastPart[] parts, out int height)
        {
            var places = new Vector2Int[parts.Length];
            int x = 0, y = 0, row = 0;
            foreach (int i in Enumerable.Range(0, parts.Length).OrderByDescending(k => parts[k].Area.height))
            {
                RectInt area = parts[i].Area;
                if (x + area.width > SheetWidth)
                {
                    x = 0;
                    y += row;
                    row = 0;
                }

                places[i] = new Vector2Int(x, y);
                x += area.width;
                row = Mathf.Max(row, area.height);
            }

            height = Mathf.Max(1, y + row);
            return places;
        }
    }
}
