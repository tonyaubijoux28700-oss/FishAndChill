using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le déroulé du jeu : <c>Data/Voyage.asset</c> (chapitres, prix des licences, tampons, états du voilier), ses dessins
    /// (<c>Art/UI/Licences/</c>, <c>Art/Tiles/Voilier*.png</c>), et le composant <see cref="Voyage"/> sur « Partie ».
    /// </summary>
    public static class VoyageSetup
    {
        private const string PlanPath = "Assets/_Project/Data/Voyage.asset";
        private const string ArtFolder = "Assets/_Project/Art/UI/Licences";
        private const string BoatFolder = "Assets/_Project/Art/Tiles";

        public static VoyagePlan CreateOrUpdate()
        {
            PixelArt.EnsureFolder(ArtFolder);
            var plan = AssetDatabase.LoadAssetAtPath<VoyagePlan>(PlanPath);
            if (plan == null)
            {
                plan = ScriptableObject.CreateInstance<VoyagePlan>();
                AssetDatabase.CreateAsset(plan, PlanPath);
            }

            // Espèces, prix et ordre des zones : vérifiés sur des parties simulées (chapitre 2 vers 1 h, 3 vers 3 h, 4 vers 5 h).
            plan.Configure(new[]
            {
                Stage(1, "le lagon", "des planches clouées et une voile rapiécée", 0, 0, "IleMahana"),
                Stage(2, "les premiers voyages", "une voile neuve", 15, 400, "LacAnnecy", "FleuveAmazone", "BaieJaponaise"),
                Stage(3, "le grand large", "une coque solide", 55, 1200, "Maldives", "GrandeBarriere", "CoteDesSquelettes"),
                Stage(4, "les mers dangereuses", "une coque renforcée", 110, 3000, "FjordsNorvege", "BaieHaLong", "Banquise"),
            },
            Draw("Carnet", LicenceArt.Book()), Draw("Emplacement", LicenceArt.EmptyStamp()),
            Draw("Cadenas", LicenceArt.Lock(true)), Draw("Cadenas_Loin", LicenceArt.Lock(false)), Draw("Brume", LicenceArt.Mist()));
            EditorUtility.SetDirty(plan);
            return plan;
        }

        private static VoyagePlan.Stage Stage(int chapter, string name, string repair, int species, int price, params string[] zones) => new VoyagePlan.Stage
        {
            Name = name,
            Repair = repair,
            Species = species,
            Price = price,
            Boat = PixelArt.Save($"{BoatFolder}/{(chapter == 3 ? "Voilier" : $"Voilier_{chapter}")}.png", DockArt.Boat(chapter), VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f),
            Licences = zones.Select(id => new VoyagePlan.Licence
            {
                Zone = AssetDatabase.LoadAssetAtPath<FishingZone>($"Assets/_Project/Data/Zones/{id}.asset"),
                Stamp = Draw($"Tampon_{id}", LicenceArt.Stamp(id)),
            }).ToArray(),
        };

        private static Sprite Draw(string name, Color[,] pixels) => PixelArt.Save($"{ArtFolder}/{name}.png", pixels, VolumeCanvas.PixelsPerUnit, Vector2.one * 0.5f);

        /// <summary>Pose (ou met à jour) le déroulé sur « Partie », relié au voyage et aux voiliers des pontons.</summary>
        public static void Install(GameObject partie, FishingController fishing, PlayerMovement player, ZoneTravel travel, PlayerProgress progress)
        {
            var voyage = partie.GetComponent<Voyage>();
            if (voyage == null) voyage = partie.AddComponent<Voyage>();
            var so = new SerializedObject(voyage);
            so.FindProperty("_plan").objectReferenceValue = CreateOrUpdate();
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_fishing").objectReferenceValue = fishing;
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_travel").objectReferenceValue = travel;
            so.FindProperty("_map").objectReferenceValue = Object.FindAnyObjectByType<WorldMap>();
            so.FindProperty("_menu").objectReferenceValue = partie.GetComponent<TravelMenu>();

            var boats = new List<SpriteRenderer>();
            foreach (ZoneTravel.Destination destination in travel.Destinations)
            {
                Transform boat = destination.Marker != null ? destination.Marker.Find("Barque") : null;
                if (boat != null) boats.Add(boat.GetComponent<SpriteRenderer>());
            }

            SerializedProperty list = so.FindProperty("_boats");
            list.arraySize = boats.Count;
            for (int i = 0; i < boats.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = boats[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
