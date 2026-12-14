using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les cartes à collectionner : dessins des cadres, du dos, du reflet, du halo et du booster (<c>Art/UI/Cartes/</c>),
    /// le catalogue <c>Data/Cartes/Catalogue_Cartes.asset</c> (une carte par espèce de chaque zone, canne et épuisette,
    /// dans l'ordre des zones du carnet puis la grotte de Chiyo, les dix légendes et les bêtes préhistoriques), relié au <see cref="PlayerProgress"/>,
    /// et la boutique de la vendeuse (<see cref="UI.CardShopMenu"/>) sur l'objet « Partie ».
    /// </summary>
    public static class CardSetup
    {
        private const string ArtFolder = "Assets/_Project/Art/UI/Cartes";
        private const string DataFolder = "Assets/_Project/Data/Cartes";
        private const string CatalogPath = DataFolder + "/Catalogue_Cartes.asset";

        public static CardCatalog CreateOrUpdateCatalog(IReadOnlyList<FishingZone> zones, IReadOnlyList<PrehistoricSpecies> beasts)
        {
            PixelArt.EnsureFolder(ArtFolder);
            PixelArt.EnsureFolder(DataFolder);
            var frames = new Sprite[7];
            for (int i = 0; i < frames.Length; i++)
            {
                frames[i] = PixelArt.Save($"{ArtFolder}/Cadre_{(CardRarity)i}.png", (CardRarity)i == CardRarity.Prehistoric ? FossilCardArt.Frame() : CardArt.Frame((CardRarity)i), 32, new Vector2(0.5f, 0.5f));
            }

            Sprite back = PixelArt.Save($"{ArtFolder}/Dos.png", CardArt.Back(), 32, new Vector2(0.5f, 0.5f));
            Sprite shine = PixelArt.Save($"{ArtFolder}/Reflet.png", CardArt.Shine(), 32, new Vector2(0.5f, 0.5f));
            string[] boosterNames = { "Lagon", "Profondeurs", "Abysses" };
            var boosters = new Sprite[CardRules.Boosters.Length];
            for (int i = 0; i < boosters.Length; i++)
            {
                boosters[i] = PixelArt.Save($"{ArtFolder}/Booster_{boosterNames[Mathf.Min(i, boosterNames.Length - 1)]}.png", CardArt.Booster(i), 32, new Vector2(0.5f, 0.5f));
            }

            Sprite glow = PixelArt.Save($"{ArtFolder}/Halo.png", CardArt.Glow(), 32, new Vector2(0.5f, 0.5f));
            Sprite critter = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/Epuisette/Bestiole_0.png");

            var cards = new List<CardCatalog.Card>();
            var seen = new HashSet<string>();
            foreach (FishingZone zone in zones)
            {
                if (zone == null) continue;
                foreach (IReadOnlyList<FishingZone.SpeciesEntry> list in new[] { zone.Species, zone.NetSpecies })
                {
                    foreach (FishingZone.SpeciesEntry entry in list)
                    {
                        FishSpecies species = entry != null ? entry.Species : null;
                        if (species == null || !seen.Add(species.Id)) continue;
                        cards.Add(new CardCatalog.Card(species.Id, species, null, zone, CardRules.Of(species.Rarity)));
                    }
                }
            }

            string[] legendGuids = AssetDatabase.FindAssets("t:LegendFish", new[] { "Assets/_Project/Data/Legendes" });
            var legends = new List<LegendFish>();
            foreach (string guid in legendGuids)
            {
                LegendFish legend = AssetDatabase.LoadAssetAtPath<LegendFish>(AssetDatabase.GUIDToAssetPath(guid));
                if (legend != null) legends.Add(legend);
            }

            // Les légendes dans l'ordre des zones (la première, Tuna, à Mahana).
            legends.Sort((a, b) => ZoneOrder(zones, a.Zone).CompareTo(ZoneOrder(zones, b.Zone)));
            foreach (LegendFish legend in legends)
            {
                Sprite small = null;
                if (legend.Art != null && legend.Rig != null)
                    small = PixelArt.Save($"{ArtFolder}/Legendes/{legend.Id}.png", NurseryArt.Shrink(PixelArt.Load(AssetDatabase.GetAssetPath(legend.Art)), 162, 102), 96, new Vector2(0.5f, 0.5f), Vector4.zero, FilterMode.Bilinear);
                cards.Add(new CardCatalog.Card($"legende-{legend.Id}", null, legend, legend.Zone, CardRarity.Legend, small));
            }

            foreach (PrehistoricSpecies beast in beasts)
            {
                // Réduite une fois pour toutes (trois pixels par pixel de carte) : le grand dessin scintillerait en petit.
                Sprite art = PixelArt.Save($"{ArtFolder}/Prehistoire/{beast.Id}.png", NurseryArt.Shrink(PrehistoricArt.Revived(beast.Id), 162, 102), 96, new Vector2(0.5f, 0.5f), Vector4.zero, FilterMode.Bilinear);
                FishingZone home = null;
                foreach (FishingZone zone in zones)
                {
                    if (zone != null && zone.name == beast.ZoneId) home = zone;
                }

                if (home == null) Debug.LogError($"[FishAndChill] {beast.Id} : zone « {beast.ZoneId} » introuvable pour sa carte.");
                cards.Add(new CardCatalog.Card($"prehistoire-{beast.Id}", beast, art, home));
            }

            var catalog = AssetDatabase.LoadAssetAtPath<CardCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<CardCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            catalog.Configure(cards, frames, back, shine, boosters, glow, critter);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log($"[FishAndChill] Catalogue des cartes : {cards.Count} cartes ({legends.Count} légendes, {beasts.Count} préhistoriques).");
            return catalog;
        }

        private static int ZoneOrder(IReadOnlyList<FishingZone> zones, FishingZone zone)
        {
            for (int i = 0; i < zones.Count; i++)
            {
                if (zones[i] == zone) return i;
            }

            return zones.Count;
        }

        /// <summary>Zones dans l'ordre du carnet (objet « Partie »), puis la grotte de Chiyo.</summary>
        private static List<FishingZone> IndexZones(GameObject partie)
        {
            var zones = new List<FishingZone>();
            var index = partie.GetComponent<UI.FishIndex>();
            if (index != null)
            {
                var so = new SerializedObject(index);
                SerializedProperty list = so.FindProperty("_zones");
                for (int i = 0; i < list.arraySize; i++) zones.Add(list.GetArrayElementAtIndex(i).objectReferenceValue as FishingZone);
                if (so.FindProperty("_cave").objectReferenceValue is FishingZone cave) zones.Add(cave);
            }

            if (zones.Count == 0)
            {
                foreach (string guid in AssetDatabase.FindAssets("t:FishingZone", new[] { "Assets/_Project/Data/Zones" }))
                {
                    zones.Add(AssetDatabase.LoadAssetAtPath<FishingZone>(AssetDatabase.GUIDToAssetPath(guid)));
                }
            }

            return zones;
        }

        /// <summary>Bêtes préhistoriques du carnet.</summary>
        private static List<PrehistoricSpecies> Beasts(GameObject partie)
        {
            var beasts = new List<PrehistoricSpecies>();
            var index = partie.GetComponent<UI.FishIndex>();
            if (index == null) return beasts;
            SerializedProperty list = new SerializedObject(index).FindProperty("_prehistoric");
            for (int i = 0; i < list.arraySize; i++)
            {
                if (list.GetArrayElementAtIndex(i).objectReferenceValue is PrehistoricSpecies beast) beasts.Add(beast);
            }

            return beasts;
        }

        /// <summary>Refait le catalogue d'après le carnet de l'objet « Partie ».</summary>
        public static CardCatalog Refresh(GameObject partie) => CreateOrUpdateCatalog(IndexZones(partie), Beasts(partie));

        public static void Install(GameObject partie, PlayerMovement player, PlayerProgress progress, UI.UiSkin skin)
        {
            CardCatalog catalog = Refresh(partie);
            var progressSo = new SerializedObject(progress);
            progressSo.FindProperty("_cardCatalog").objectReferenceValue = catalog;
            progressSo.ApplyModifiedPropertiesWithoutUndo();

            var menu = partie.GetComponent<UI.CardShopMenu>();
            if (menu == null) menu = partie.AddComponent<UI.CardShopMenu>();
            var menuSo = new SerializedObject(menu);
            menuSo.FindProperty("_skin").objectReferenceValue = skin;
            menuSo.FindProperty("_player").objectReferenceValue = player;
            menuSo.FindProperty("_progress").objectReferenceValue = progress;
            menuSo.FindProperty("_shop").objectReferenceValue = Object.FindAnyObjectByType<CardShopBuilding>();
            menuSo.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
