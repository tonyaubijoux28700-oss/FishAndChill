using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using FishAndChill.Collection;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les espèces préhistoriques : lit <c>Data/Prehistoire.csv</c>, dessine chaque bête, l'empreinte de son fossile et ses
    /// morceaux (<c>Art/Prehistoire/</c>), crée les fiches (<c>Data/Prehistoire/</c>) et les donne au carnet.
    /// </summary>
    public static class PrehistoricSetup
    {
        private const string TablePath = "Assets/_Project/Data/Prehistoire.csv";
        private const string DataFolder = "Assets/_Project/Data/Prehistoire";
        private const string ArtFolder = "Assets/_Project/Art/Prehistoire";

        /// <summary>Redessine tout, refait les fiches et les relie au carnet et à la nurserie de la scène ouverte.</summary>
        [MenuItem("FishAndChill/Prototype/Générer les espèces préhistoriques")]
        public static void GenerateAndInstall()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[FishAndChill] Quitte le Play mode avant de générer les espèces préhistoriques.");
                return;
            }

            int count = Generate().Length;
            var index = Object.FindAnyObjectByType<FishIndex>(FindObjectsInactive.Include);
            if (index != null)
            {
                Install(index);
                CardSetup.Refresh(index.gameObject);
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(index.gameObject.scene);
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(index.gameObject.scene);
            }

            Debug.Log($"[FishAndChill] {count} espèces préhistoriques prêtes.");
        }

        /// <summary>Relie les fiches au carnet et, si elle est déjà construite, à la nurserie : gisements, bassins, longue-vue (en les générant la première fois).</summary>
        public static void Install(FishIndex index)
        {
            PrehistoricSpecies[] species = Rows().Select(r => AssetDatabase.LoadAssetAtPath<PrehistoricSpecies>(AssetPath(r.Id))).ToArray();
            if (species.Any(s => s == null)) species = Generate();
            Fill(index, "_prehistoric", species);
            var room = Object.FindAnyObjectByType<NurseryRoom>(FindObjectsInactive.Include);
            if (room != null) Fill(room, "_species", species);
        }

        private static void Fill(Object target, string field, PrehistoricSpecies[] species)
        {
            var so = new SerializedObject(target);
            SerializedProperty list = so.FindProperty(field);
            list.arraySize = species.Length;
            for (int i = 0; i < species.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = species[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string AssetPath(string id) => $"{DataFolder}/{id}.asset";

        private static List<PrehistoricRow> Rows()
        {
            PrehistoricTable.Result table = PrehistoricTable.Parse(File.ReadAllText(TablePath, Encoding.UTF8));
            foreach (string error in table.Errors) Debug.LogError($"[FishAndChill] {TablePath}, {error}");
            return table.Rows;
        }

        private static PrehistoricSpecies[] Generate()
        {
            PixelArt.EnsureFolder(DataFolder);
            HabitatSetup.Generate();
            var result = new List<PrehistoricSpecies>();
            foreach (PrehistoricRow row in Rows())
            {
                Color[,] alive = PrehistoricArt.Revived(row.Id);
                if (alive == null)
                {
                    Debug.LogError($"[FishAndChill] {row.Id} : pas de dessin dans PrehistoricArt.");
                    continue;
                }

                Sprite Save(string file, Color[,] pixels) =>
                    PixelArt.Save($"{ArtFolder}/{row.Id}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);

                Color[,] fossil = Trim(PrehistoricArt.Fossil(row.Id));
                List<Color[,]> pieces = Pieces(fossil, row.Pieces);
                if (pieces.Count != row.Pieces) Debug.LogError($"[FishAndChill] {row.Id} : {pieces.Count} morceaux dessinés au lieu de {row.Pieces}.");

                Sprite sprite = Save("Ranime", Trim(alive));
                Sprite imprint = Save("Empreinte", Imprint(fossil));
                Sprite[] sprites = pieces.Select((piece, i) => Readable(Save($"Morceau_{i + 1}", piece))).ToArray();

                var asset = AssetDatabase.LoadAssetAtPath<PrehistoricSpecies>(AssetPath(row.Id));
                if (asset == null)
                {
                    asset = ScriptableObject.CreateInstance<PrehistoricSpecies>();
                    AssetDatabase.CreateAsset(asset, AssetPath(row.Id));
                }

                asset.Configure(row, sprite, imprint, sprites);
                Habitat habitat = HabitatSetup.Find(row.Habitat);
                if (habitat == null) Debug.LogError($"[FishAndChill] {row.Id} : milieu « {row.Habitat} » inconnu (HabitatSetup).");
                Color[,] baby = BabyArt.Draw(row.Id, alive, 1f, 170, 110, out YoungShape babyMotion), young = BabyArt.Draw(row.Id, alive, 0.5f, 260, 150, out YoungShape youngMotion);
                BeastRig rig = BeastRigSetup.Save(row.Id, $"{ArtFolder}/{row.Id}/Pieces.png", $"{DataFolder}/{row.Id}_Mouvement.asset", new[] { babyMotion, youngMotion });
                asset.ConfigureNursery(
                    rig,
                    new[] { Save("Bebe", baby), Save("Jeune", young) },
                    new[]
                    {
                        Save("Petit_Bebe", BabyArt.Draw(row.Id, alive, 1f, 46, 34)),
                        Save("Petit_Jeune", BabyArt.Draw(row.Id, alive, 0.5f, 62, 42)),
                        Save("Petit_Adulte", BabyArt.Draw(row.Id, alive, 0f, 80, 48)),
                    },
                    Save("Petit_Fossile", NurseryArt.Shrink(fossil, 42, 42)), habitat);
                EditorUtility.SetDirty(asset);
                result.Add(asset);
            }

            AssetDatabase.SaveAssets();
            return result.ToArray();
        }

        /// <summary>La fouille lit les pixels des morceaux pour savoir où ils sont pris dans la roche.</summary>
        public static Sprite Readable(Sprite sprite)
        {
            string path = AssetDatabase.GetAssetPath(sprite);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer) || importer.isReadable) return sprite;
            importer.isReadable = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Ôte les bords vides du dessin.</summary>
        private static Color[,] Trim(Color[,] p)
        {
            int w = p.GetLength(0), h = p.GetLength(1), x0 = w, x1 = -1, y0 = h, y1 = -1;
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (p[x, y].a < 0.05f) continue;
                x0 = Mathf.Min(x0, x);
                x1 = Mathf.Max(x1, x);
                y0 = Mathf.Min(y0, y);
                y1 = Mathf.Max(y1, y);
            }

            if (x1 < 0) return p;
            var r = new Color[x1 - x0 + 1, y1 - y0 + 1];
            for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) r[x - x0, y - y0] = p[x, y];
            return r;
        }

        /// <summary>L'empreinte vide : la forme de la pierre, hachurée à l'encre pâle.</summary>
        private static Color[,] Imprint(Color[,] fossil)
        {
            int w = fossil.GetLength(0), h = fossil.GetLength(1);
            var r = new Color[w, h];
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                if (fossil[x, y].a > 0.5f) r[x, y] = new Color(0.45f, 0.36f, 0.24f, (x + y) % 6 < 3 ? 0.42f : 0.28f);
            return r;
        }

        /// <summary>
        /// Sépare les morceaux du fossile (des îlots de pierre disjoints), rangés de gauche à droite, ou de bas en haut pour un
        /// fossile cassé dans ce sens. Les petits éclats détachés suivent le morceau le plus proche.
        /// </summary>
        private static List<Color[,]> Pieces(Color[,] fossil, int count)
        {
            int w = fossil.GetLength(0), h = fossil.GetLength(1);
            var seen = new bool[w, h];
            var islands = new List<List<Vector2Int>>();
            for (int sx = 0; sx < w; sx++)
            for (int sy = 0; sy < h; sy++)
            {
                if (seen[sx, sy] || fossil[sx, sy].a < 0.05f) continue;
                var island = new List<Vector2Int>();
                var open = new Stack<Vector2Int>();
                open.Push(new Vector2Int(sx, sy));
                seen[sx, sy] = true;
                while (open.Count > 0)
                {
                    Vector2Int at = open.Pop();
                    island.Add(at);
                    foreach (Vector2Int step in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                    {
                        Vector2Int n = at + step;
                        if (n.x < 0 || n.y < 0 || n.x >= w || n.y >= h || seen[n.x, n.y] || fossil[n.x, n.y].a < 0.05f) continue;
                        seen[n.x, n.y] = true;
                        open.Push(n);
                    }
                }

                islands.Add(island);
            }

            Vector2 Middle(List<Vector2Int> island) => new Vector2((float)island.Average(q => q.x), (float)island.Average(q => q.y));
            List<List<Vector2Int>> main = islands.OrderByDescending(i => i.Count).Take(count).ToList();
            foreach (List<Vector2Int> crumb in islands.Except(main).ToList())
            {
                Vector2 at = Middle(crumb);
                main.OrderBy(m => (Middle(m) - at).sqrMagnitude).First().AddRange(crumb);
            }

            List<Vector2> centers = main.Select(Middle).ToList();
            bool upright = centers.Max(c => c.y) - centers.Min(c => c.y) > centers.Max(c => c.x) - centers.Min(c => c.x);
            return main.OrderBy(m => upright ? Middle(m).y : Middle(m).x).Select(m =>
            {
                var piece = new Color[w, h];
                foreach (Vector2Int q in m) piece[q.x, q.y] = fossil[q.x, q.y];
                return piece;
            }).ToList();
        }
    }
}
