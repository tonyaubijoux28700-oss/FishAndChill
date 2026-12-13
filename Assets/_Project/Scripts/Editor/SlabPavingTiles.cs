using System.Collections.Generic;
using System.Linq;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les tuiles des dalles de Mahana (<see cref="SlabPavingArt"/>) : une seule image, et un seul asset qui contient les
    /// tuiles de chaque masque à chaque place du motif. La place dépend de la case du monde : le motif continue partout.
    /// </summary>
    public static class SlabPavingTiles
    {
        private const string TexturePath = "Assets/_Project/Art/Tiles/Bords/Dalles.png";
        private const string TilesPath = "Assets/_Project/Art/Tiles/Bords/Dalles_Tuiles.asset";
        private const string DataPath = "Assets/_Project/Data/Carte_Tuiles.asset";
        private const string LayerName = "Rendu - Pavés";
        private const string OldPrefix = "Paves_";

        private const int Phases = SlabPavingArt.Phases;
        private const int Margin = 2;   // pixels du bord répétés autour de chaque tuile : pas de couture quand la caméra glisse
        private const int Cell = SlabPavingArt.Size + Margin * 2;

        /// <summary>Dessine l'image et crée (ou garde) les tuiles. Index : <see cref="Pick"/>.</summary>
        public static Tile[] CreateOrUpdate()
        {
            Color[,] pattern = SlabPavingArt.Pattern();
            var atlas = new Color[15 * Cell, Phases * Phases * Cell];
            for (int mask = 1; mask < 16; mask++)
            {
                for (int phase = 0; phase < Phases * Phases; phase++)
                {
                    Color[,] tile = SlabPavingArt.Tile(pattern, mask, phase % Phases, phase / Phases);
                    for (int x = 0; x < Cell; x++)
                    {
                        for (int y = 0; y < Cell; y++)
                        {
                            atlas[(mask - 1) * Cell + x, phase * Cell + y] =
                                tile[Mathf.Clamp(x - Margin, 0, SlabPavingArt.Size - 1), Mathf.Clamp(y - Margin, 0, SlabPavingArt.Size - 1)];
                        }
                    }
                }
            }

            Texture2D texture = PixelArt.Save(TexturePath, atlas, SlabPavingArt.Size, Vector2.one * 0.5f).texture;
            if (AssetDatabase.LoadMainAssetAtPath(TilesPath) == null) AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<Tile>(), TilesPath);
            Object[] known = AssetDatabase.LoadAllAssetsAtPath(TilesPath);

            var tiles = new Tile[16 * Phases * Phases];
            for (int mask = 1; mask < 16; mask++)
            {
                for (int phase = 0; phase < Phases * Phases; phase++)
                {
                    string name = $"Dalles_{mask:00}_{phase:00}";
                    Sprite sprite = known.OfType<Sprite>().FirstOrDefault(s => s.name == name);
                    if (sprite == null)
                    {
                        var rect = new Rect((mask - 1) * Cell + Margin, phase * Cell + Margin, SlabPavingArt.Size, SlabPavingArt.Size);
                        sprite = Sprite.Create(texture, rect, Vector2.one * 0.5f, SlabPavingArt.Size, 0, SpriteMeshType.FullRect);
                        sprite.name = name;
                        AssetDatabase.AddObjectToAsset(sprite, TilesPath);
                    }

                    Tile tile = known.OfType<Tile>().FirstOrDefault(t => t.name == name);
                    if (tile == null)
                    {
                        tile = ScriptableObject.CreateInstance<Tile>();
                        tile.name = name;
                        AssetDatabase.AddObjectToAsset(tile, TilesPath);
                    }

                    tile.sprite = sprite;
                    tile.colliderType = Tile.ColliderType.None;
                    EditorUtility.SetDirty(tile);
                    tiles[mask * Phases * Phases + phase] = tile;
                }
            }

            AssetDatabase.SaveAssets();
            return tiles;
        }

        /// <summary>La tuile d'un masque à une case du monde.</summary>
        public static Tile Pick(Tile[] tiles, int mask, int cellX, int cellY)
        {
            int px = ((cellX % Phases) + Phases) % Phases, py = ((cellY % Phases) + Phases) % Phases;
            return tiles[mask * Phases * Phases + py * Phases + px];
        }

        /// <summary>Pose les dalles dans la couche des pavés (double grille, comme les autres sols).</summary>
        public static void Fill(Tilemap layer, BoundsInt bounds, int width, int height, System.Func<int, int, bool> isSet, Tile[] tiles)
        {
            layer.ClearAllTiles();
            layer.transform.localPosition = new Vector3(0.5f, 0.5f, 0f);
            bool At(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && isSet(x, y);
            for (int x = -1; x < width; x++)
            {
                for (int y = -1; y < height; y++)
                {
                    int mask = SmoothTerrain.Mask(At(x, y), At(x + 1, y), At(x, y + 1), At(x + 1, y + 1));
                    if (mask == 0) continue;
                    var cell = new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0);
                    layer.SetTile(cell, Pick(tiles, mask, cell.x, cell.y));
                }
            }
        }

        /// <summary>Redessine les dalles et remplace les anciens pavés de la carte, sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Installer les dalles de Mahana")]
        public static void InstallInMap()
        {
            Tile[] tiles = CreateOrUpdate();
            var data = AssetDatabase.LoadAssetAtPath<TilemapStoreData>(DataPath);
            List<TilemapStoreData.Layer> layers = data.Layers.ToList();
            int index = layers.FindIndex(l => l.Name == LayerName);
            var temporary = new GameObject("Pavés (provisoire)", typeof(Grid)) { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var map = new GameObject("Couche", typeof(Tilemap)) { hideFlags = HideFlags.HideAndDontSave }.GetComponent<Tilemap>();
                map.transform.SetParent(temporary.transform, false);
                TilemapStoreData.Unpack(layers[index], map);
                int replaced = 0;
                foreach (Vector3Int cell in map.cellBounds.allPositionsWithin)
                {
                    TileBase tile = map.GetTile(cell);
                    if (tile == null || !tile.name.StartsWith(OldPrefix)) continue;
                    map.SetTile(cell, Pick(tiles, int.Parse(tile.name.Substring(OldPrefix.Length, 2)), cell.x, cell.y));
                    replaced++;
                }

                layers[index] = TilemapStoreData.Pack(LayerName, map);
                Debug.Log($"[FishAndChill] Dalles de Mahana : {replaced} cases remplacées.");
            }
            finally
            {
                Object.DestroyImmediate(temporary);
            }

            data.SetLayers(layers);
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            foreach (TilemapStore store in Object.FindObjectsByType<TilemapStore>(FindObjectsSortMode.None)) store.RefreshPreview();
        }
    }
}
