using System.Linq;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les tuiles des pavés de Mahana (<see cref="CobblePavingArt"/>) : une seule image, et un seul asset qui contient les
    /// tuiles de chaque masque à chaque place du motif. La place dépend de la case du monde : le motif continue partout.
    /// </summary>
    public static class CobblePavingTiles
    {
        private const string TexturePath = "Assets/_Project/Art/Tiles/Bords/PavesRonds.png";
        private const string TilesPath = "Assets/_Project/Art/Tiles/Bords/PavesRonds_Tuiles.asset";

        private const int Phases = CobblePavingArt.Phases;
        private const int Margin = 2;   // pixels du bord répétés autour de chaque tuile : pas de couture quand la caméra glisse
        private const int Cell = CobblePavingArt.Size + Margin * 2;

        /// <summary>Dessine l'image et crée (ou garde) les tuiles. Index : <see cref="Pick"/>.</summary>
        public static Tile[] CreateOrUpdate()
        {
            Color[,] pattern = CobblePavingArt.Pattern();
            var atlas = new Color[15 * Cell, Phases * Phases * Cell];
            for (int mask = 1; mask < 16; mask++)
            {
                for (int phase = 0; phase < Phases * Phases; phase++)
                {
                    Color[,] tile = CobblePavingArt.Tile(pattern, mask, phase % Phases, phase / Phases);
                    for (int x = 0; x < Cell; x++)
                    {
                        for (int y = 0; y < Cell; y++)
                        {
                            atlas[(mask - 1) * Cell + x, phase * Cell + y] =
                                tile[Mathf.Clamp(x - Margin, 0, CobblePavingArt.Size - 1), Mathf.Clamp(y - Margin, 0, CobblePavingArt.Size - 1)];
                        }
                    }
                }
            }

            Texture2D texture = PixelArt.Save(TexturePath, atlas, CobblePavingArt.Size, Vector2.one * 0.5f).texture;
            if (AssetDatabase.LoadMainAssetAtPath(TilesPath) == null) AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<Tile>(), TilesPath);
            Object[] known = AssetDatabase.LoadAllAssetsAtPath(TilesPath);

            var tiles = new Tile[16 * Phases * Phases];
            for (int mask = 1; mask < 16; mask++)
            {
                for (int phase = 0; phase < Phases * Phases; phase++)
                {
                    string name = $"PavesRonds_{mask:00}_{phase:00}";
                    Sprite sprite = known.OfType<Sprite>().FirstOrDefault(s => s.name == name);
                    if (sprite == null)
                    {
                        var rect = new Rect((mask - 1) * Cell + Margin, phase * Cell + Margin, CobblePavingArt.Size, CobblePavingArt.Size);
                        sprite = Sprite.Create(texture, rect, Vector2.one * 0.5f, CobblePavingArt.Size, 0, SpriteMeshType.FullRect);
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

        /// <summary>Pose les pavés dans leur couche (double grille, comme les autres sols).</summary>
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

        /// <summary>Redessine les pavés (les tuiles déjà posées suivent), sans régénérer la carte.</summary>
        [MenuItem("FishAndChill/Prototype/Redessiner les pavés de Mahana")]
        public static void Redraw() => CreateOrUpdate();
    }
}
