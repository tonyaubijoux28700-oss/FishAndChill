using System.Collections.Generic;
using System.IO;
using System.Text;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Crée les milieux des étages de l'aquarium en grande vitre (<see cref="AquariumHabitats"/>) : leurs limites vont avec
    /// le décor (<see cref="AquariumPanoramaArt"/>), la place de chaque espèce vient de <c>Data/Milieux_Aquarium.csv</c>.
    /// Dessine aussi les images propres à ces bassins : géants agrandis, murène coupée au bord de son trou.
    /// </summary>
    public static class AquariumHabitatSetup
    {
        private const string TablePath = "Assets/_Project/Data/Milieux_Aquarium.csv";
        private const string Folder = "Assets/_Project/Data/Aquarium";
        private const string ZonesFolder = "Assets/_Project/Data/Zones";

        /// <summary>Les milieux des Maldives : récif, tombant, grand bleu.</summary>
        public static AquariumHabitats Atoll()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "recif", Span = new Vector2(0.3f, 19.5f), Water = new Color(0.20f, 0.62f, 0.76f) },
                new AquariumHabitats.Habitat { Id = "tombant", Span = new Vector2(18.5f, 35f), Water = new Color(0.12f, 0.46f, 0.70f) },
                new AquariumHabitats.Habitat { Id = "bleu", Span = new Vector2(33.5f, 59.7f), Water = new Color(0.05f, 0.28f, 0.54f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaArt.GroundHeight(i);
            return Build("Maldives", habitats, ground, 0f);
        }

        /// <summary>Les milieux de l'Amazonie : ruisseau, forêt inondée, grand fleuve ; la surface se voit.</summary>
        public static AquariumHabitats Amazon()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "ruisseau", Span = new Vector2(3.3f, 19.6f), Water = AquariumPanoramaAmazonArt.WaterTint(300f) },
                new AquariumHabitats.Habitat { Id = "foret", Span = new Vector2(19.6f, 38f), Water = AquariumPanoramaAmazonArt.WaterTint(1000f) },
                new AquariumHabitats.Habitat { Id = "fleuve", Span = new Vector2(39.4f, 59.7f), Water = AquariumPanoramaAmazonArt.WaterTint(1600f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaAmazonArt.GroundHeight(i);
            return Build("FleuveAmazone", habitats, ground, AquariumPanoramaAmazonArt.SurfaceHeight);
        }

        /// <summary>Les milieux de la Côte des Squelettes : forêt de kelp, épave, large ; la surface se voit.</summary>
        public static AquariumHabitats Skeleton()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "kelp", Span = new Vector2(4.7f, 19.8f), Water = AquariumPanoramaSkeletonArt.WaterTint(300f) },
                new AquariumHabitats.Habitat { Id = "epave", Span = new Vector2(19.8f, 40f), Water = AquariumPanoramaSkeletonArt.WaterTint(950f) },
                new AquariumHabitats.Habitat { Id = "large", Span = new Vector2(40f, 59.7f), Water = AquariumPanoramaSkeletonArt.WaterTint(1600f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaSkeletonArt.GroundHeight(i);
            return Build("CoteDesSquelettes", habitats, ground, AquariumPanoramaSkeletonArt.SurfaceHeight);
        }

        /// <summary>Les milieux de la Banquise, vus sous la glace : estuaire gelé, dessous de la banquise, grand fond sous l'iceberg.</summary>
        public static AquariumHabitats Ice()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "estuaire", Span = new Vector2(4.2f, 19.4f), Water = AquariumPanoramaIceArt.WaterTint(300f) },
                new AquariumHabitats.Habitat { Id = "banquise", Span = new Vector2(19.4f, 41f), Water = AquariumPanoramaIceArt.WaterTint(950f) },
                new AquariumHabitats.Habitat { Id = "grandfond", Span = new Vector2(41f, 59.7f), Water = AquariumPanoramaIceArt.WaterTint(1600f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaIceArt.GroundHeight(i);
            return Build("Banquise", habitats, ground, AquariumPanoramaIceArt.SurfaceHeight);
        }

        /// <summary>Les milieux du Japon : bassin du jardin, côte rocheuse au torii, large, abysses.</summary>
        public static AquariumHabitats Japan()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "jardin", Span = new Vector2(0.4f, 11.8f), Water = AquariumPanoramaJapanArt.WaterTint(200f) },
                new AquariumHabitats.Habitat { Id = "cote", Span = new Vector2(13.4f, 36f), Water = AquariumPanoramaJapanArt.WaterTint(800f) },
                new AquariumHabitats.Habitat { Id = "large", Span = new Vector2(36f, 45.5f), Water = AquariumPanoramaJapanArt.WaterTint(1300f) },
                new AquariumHabitats.Habitat { Id = "abysses", Span = new Vector2(45.5f, 56.5f), Water = AquariumPanoramaJapanArt.WaterTint(1700f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaJapanArt.GroundHeight(i);
            return Build("BaieJaponaise", habitats, ground, AquariumPanoramaJapanArt.SurfaceHeight);
        }

        /// <summary>Les milieux de la Grande Barrière : mangrove, jardin de corail, passe, épave de l'hydravion.</summary>
        public static AquariumHabitats Reef()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "mangrove", Span = new Vector2(0.4f, 14.7f), Water = AquariumPanoramaReefArt.WaterTint(240f) },
                new AquariumHabitats.Habitat { Id = "corail", Span = new Vector2(14.7f, 37.2f), Water = AquariumPanoramaReefArt.WaterTint(820f) },
                new AquariumHabitats.Habitat { Id = "passe", Span = new Vector2(37.2f, 46.2f), Water = AquariumPanoramaReefArt.WaterTint(1330f) },
                new AquariumHabitats.Habitat { Id = "epave", Span = new Vector2(46.2f, 59.7f), Water = AquariumPanoramaReefArt.WaterTint(1700f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaReefArt.GroundHeight(i);
            return Build("GrandeBarriere", habitats, ground, AquariumPanoramaReefArt.SurfaceHeight);
        }

        /// <summary>Les milieux du lac d'Annecy : torrent, roselière, tombant, gouffre du Boubioz.</summary>
        public static AquariumHabitats Lake()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "torrent", Span = new Vector2(0.4f, 12.5f), Water = AquariumPanoramaLakeArt.WaterTint(200f) },
                new AquariumHabitats.Habitat { Id = "roseliere", Span = new Vector2(12.5f, 31.2f), Water = AquariumPanoramaLakeArt.WaterTint(700f) },
                new AquariumHabitats.Habitat { Id = "tombant", Span = new Vector2(31.2f, 45f), Water = AquariumPanoramaLakeArt.WaterTint(1220f) },
                new AquariumHabitats.Habitat { Id = "gouffre", Span = new Vector2(45f, 59.7f), Water = AquariumPanoramaLakeArt.WaterTint(1700f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaLakeArt.GroundHeight(i);
            return Build("LacAnnecy", habitats, ground, AquariumPanoramaLakeArt.SurfaceHeight);
        }

        /// <summary>Les milieux de la baie d'Ha Long : vasière, village flottant, piton calcaire, large.</summary>
        public static AquariumHabitats HaLong()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "vasiere", Span = new Vector2(0.4f, 13.1f), Water = AquariumPanoramaHaLongArt.WaterTint(200f) },
                new AquariumHabitats.Habitat { Id = "village", Span = new Vector2(13.1f, 31.2f), Water = AquariumPanoramaHaLongArt.WaterTint(700f) },
                new AquariumHabitats.Habitat { Id = "piton", Span = new Vector2(31.2f, 45f), Water = AquariumPanoramaHaLongArt.WaterTint(1220f) },
                new AquariumHabitats.Habitat { Id = "large", Span = new Vector2(45f, 59.7f), Water = AquariumPanoramaHaLongArt.WaterTint(1700f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaHaLongArt.GroundHeight(i);
            return Build("BaieHaLong", habitats, ground, AquariumPanoramaHaLongArt.SurfaceHeight);
        }

        /// <summary>Les milieux des fjords : quai, laminaires, paroi, grand fond.</summary>
        public static AquariumHabitats Fjord()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "quai", Span = new Vector2(0.4f, 14.4f), Water = AquariumPanoramaFjordArt.WaterTint(220f) },
                new AquariumHabitats.Habitat { Id = "laminaires", Span = new Vector2(14.4f, 33.8f), Water = AquariumPanoramaFjordArt.WaterTint(760f) },
                new AquariumHabitats.Habitat { Id = "paroi", Span = new Vector2(33.8f, 46.2f), Water = AquariumPanoramaFjordArt.WaterTint(1280f) },
                new AquariumHabitats.Habitat { Id = "fond", Span = new Vector2(46.2f, 59.7f), Water = AquariumPanoramaFjordArt.WaterTint(1700f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaFjordArt.GroundHeight(i);
            return Build("FjordsNorvege", habitats, ground, AquariumPanoramaFjordArt.SurfaceHeight);
        }

        /// <summary>Les milieux du hall, l'île Mahana : lagon, ponton, patates de corail, tombant de la passe.</summary>
        public static AquariumHabitats Mahana()
        {
            var habitats = new List<AquariumHabitats.Habitat>
            {
                new AquariumHabitats.Habitat { Id = "lagon", Span = new Vector2(0.4f, 16.2f), Water = AquariumPanoramaMahanaArt.WaterTint(260f) },
                new AquariumHabitats.Habitat { Id = "ponton", Span = new Vector2(16.2f, 31.2f), Water = AquariumPanoramaMahanaArt.WaterTint(760f) },
                new AquariumHabitats.Habitat { Id = "corail", Span = new Vector2(31.2f, 45.6f), Water = AquariumPanoramaMahanaArt.WaterTint(1230f) },
                new AquariumHabitats.Habitat { Id = "passe", Span = new Vector2(45.6f, 59.7f), Water = AquariumPanoramaMahanaArt.WaterTint(1700f) },
            };
            var ground = new float[AquariumPanoramaArt.Width / VolumeCanvas.PixelsPerUnit + 1];
            for (int i = 0; i < ground.Length; i++) ground[i] = AquariumPanoramaMahanaArt.GroundHeight(i);
            return Build("IleMahana", habitats, ground, AquariumPanoramaMahanaArt.SurfaceHeight);
        }

        private static AquariumHabitats Build(string zone, List<AquariumHabitats.Habitat> habitats, float[] ground, float surface)
        {
            var errors = new List<string>();
            var fishingZone = AssetDatabase.LoadAssetAtPath<FishingZone>($"{ZonesFolder}/{zone}.asset");
            var places = new List<AquariumHabitats.Place>();
            foreach (AquariumHabitatTable.Row row in AquariumHabitatTable.Parse(File.ReadAllText(TablePath, Encoding.UTF8), errors))
            {
                if (row.Zone != zone) continue;
                FishSpecies species = Find(fishingZone, row.Species);
                int habitat = habitats.FindIndex(h => h.Id == row.Habitat);
                if (species == null || habitat < 0)
                {
                    errors.Add($"{row.Species} : {(species == null ? "espèce" : "milieu")} inconnu");
                    continue;
                }

                var place = new AquariumHabitats.Place
                {
                    Species = species, Habitat = habitat, Behaviour = row.Behaviour, Gait = row.Gait, School = row.School,
                    Depth = new Vector2(row.Low, row.High), Plane = row.Plane,
                };
                if (row.Size > 0f) place.Frames = FishArt.GenerateGiantFrames(row.Species, row.Size);
                if (row.Behaviour == TankBehaviour.Escort) place.Host = Find(fishingZone, row.Detail);
                if (row.Behaviour == TankBehaviour.Hole)
                {
                    place.Frames = FishArt.GenerateHoleFrames(row.Species);
                    if (AquariumHabitatTable.Pair(row.Detail, out float x, out float y)) place.Spot = new Vector2(x, y);
                    else errors.Add($"{row.Species} : position du trou illisible");
                }

                if (row.Behaviour == TankBehaviour.Perch || (row.Behaviour != TankBehaviour.Escort && row.Behaviour != TankBehaviour.Hole && row.Detail.Length > 0))
                {
                    if (AquariumHabitatTable.Pair(row.Detail, out float x, out float y)) place.Spot = new Vector2(x, y);
                    else errors.Add($"{row.Species} : position illisible");
                }

                places.Add(place);
            }

            foreach (string error in errors) Debug.LogError($"[FishAndChill] Table des milieux de l'aquarium, {error}");

            PixelArt.EnsureFolder(Folder);
            string path = $"{Folder}/Milieux_{zone}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<AquariumHabitats>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<AquariumHabitats>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.Set(habitats, places, ground, surface);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        /// <summary>Une espèce de la zone, par son identifiant.</summary>
        private static FishSpecies Find(FishingZone zone, string id)
        {
            foreach (FishingZone.SpeciesEntry entry in zone.Species)
            {
                if (entry.Species != null && entry.Species.Id == id) return entry.Species;
            }

            return null;
        }
    }
}
