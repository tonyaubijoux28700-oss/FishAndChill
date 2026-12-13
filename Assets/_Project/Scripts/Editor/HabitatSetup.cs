using System;
using FishAndChill.Collection;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les milieux naturels des bêtes relâchées : dessins (<see cref="HabitatArt"/>, <c>Art/Prehistoire/Milieux/</c>) et fiches
    /// (<c>Data/Milieux/</c>). Nouveau milieu : une ligne ici, et son nom dans la colonne « Milieu » de la table.
    /// </summary>
    public static class HabitatSetup
    {
        private const string DataFolder = "Assets/_Project/Data/Milieux";
        private const string ArtFolder = "Assets/_Project/Art/Prehistoire/Milieux";

        public static string BubblePath => $"{ArtFolder}/Bulle.png";

        /// <summary>La fiche d'un milieu, ou rien s'il n'existe pas.</summary>
        public static Habitat Find(string id) => AssetDatabase.LoadAssetAtPath<Habitat>($"{DataFolder}/{id}.asset");

        public static void Generate()
        {
            PixelArt.EnsureFolder(DataFolder);
            Sprite school = Save("Banc", HabitatArt.School(), Vector2.one * 0.5f);
            Save("Bulle", HabitatArt.Bubble(), Vector2.one * 0.5f);
            Build("mer", "Haute mer", HabitatArt.OpenSea, school, new Vector2(640f, 500f), new Vector2(60f, 440f));
            Build("fleuve", "Grand fleuve", HabitatArt.River, null, new Vector2(560f, 440f), new Vector2(150f, 446f));
            Build("aube", "Mer de l'aube", HabitatArt.DawnSea, null, new Vector2(560f, 430f), new Vector2(50f, 424f));
            Build("coquillages", "Mer à coquillages", HabitatArt.Shelf, null, new Vector2(590f, 420f), new Vector2(50f, 430f));
            Build("froide", "Mer froide", HabitatArt.ColdSea, null, new Vector2(560f, 430f), new Vector2(96f, 436f));
            Build("lagune", "Lagune", HabitatArt.Lagoon, null, new Vector2(590f, 420f), new Vector2(150f, 420f));
        }

        private static Sprite Save(string file, Color[,] pixels, Vector2 pivot) => PixelArt.Save($"{ArtFolder}/{file}.png", pixels, VolumeCanvas.PixelsPerUnit, pivot);

        private static void Build(string id, string name, Func<Color[,]> backdrop, Sprite school, Vector2 bubbles, Vector2 depth)
        {
            Habitat asset = Find(id);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<Habitat>();
                AssetDatabase.CreateAsset(asset, $"{DataFolder}/{id}.asset");
            }

            HabitatArt.Plant[] plants = HabitatArt.Plants(id);
            var sprites = new Sprite[plants.Length];
            var feet = new Vector2[plants.Length];
            for (int i = 0; i < plants.Length; i++)
            {
                sprites[i] = Save($"{id}_plante_{i + 1}", plants[i].Art, new Vector2(0.5f, 0f));
                feet[i] = plants[i].Foot;
            }

            asset.Configure(id, name, Save(id, backdrop(), Vector2.one * 0.5f), sprites, feet, school, bubbles, depth);
            EditorUtility.SetDirty(asset);
        }
    }
}
