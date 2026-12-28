using System.Collections.Generic;
using FishAndChill.Gear;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Crée ou met à jour les leurres et appâts du marchand et leur catalogue (Data/Gear/Appats) : sept en tout,
    /// un par famille (ver, appât frais, cuillère, poisson nageur, leurre de fond, leurre du large, mouche), dessinés par <see cref="LureArt"/>. Chaque espèce mord à certains types
    /// (colonne Appats de la table, voir <see cref="LureRules"/>). Les appâts naturels se vendent en paquets, les leurres
    /// sont réutilisables. Appelé par le menu du prototype, après la création des espèces.
    /// </summary>
    public static class BaitSetup
    {
        private const string Folder = "Assets/_Project/Data/Gear/Appats";
        private const string IconFolder = "Assets/_Project/Art/UI/Materiel";

        public static BaitCatalog CreateOrUpdate()
        {
            PixelArt.EnsureFolder(Folder);
            Sprite Icon(string file, Color[,] pixels) => PixelArt.Save($"{IconFolder}/Leurre_{file}.png", pixels, 16, new Vector2(0.5f, 0.5f));
            var all = new List<Bait>();
            void Add(string id, string name, LureType type, string model, string description, int price, int uses, Color[,] art,
                float rare = 1f, float night = 1f, float wait = 1f)
            {
                all.Add(Make(id, name, type, model, description, price, uses, Icon(id, art), rare, night, wait));
            }

            Color gold = new Color(0.94f, 0.76f, 0.30f);

            // Sept leurres et appâts, chacun son rôle. Les identifiants d'origine restent : les sauvegardes les connaissent.
            // Le premier est l'appât de départ, gratuit et illimité ; le deuxième est celui que l'introduction fait acheter.
            Add("VerDeTerreau", "Ver de terreau", LureType.Natural, "Gratuit, toujours dans ta poche.",
                "Le plus simple des appâts : tous les petits poissons courants y mordent, mais jamais les rares.", 0, 0, LureArt.Worm());
            Add("CrevetteGrise", "Appât frais", LureType.Natural, "Pour les rares qui aiment le vrai.",
                "Une belle crevette piquée sur l'hameçon : raies, mérous et requins veulent du vrai.", 20, 10, LureArt.Shrimp(), rare: 1.3f, wait: 0.9f);
            Add("PaletteColorado", "Cuillère", LureType.Spinner, "Pour les chasseurs d'eau douce et d'eau froide.",
                "Sa palette dorée tourne et brille : les chasseurs d'eau douce et d'eau froide lui courent après.", 120, 0, LureArt.Spinner(1, gold), rare: 1.2f);
            Add("Crankbait", "Poisson nageur", LureType.Minnow, "Pour les chasseurs près de la surface.",
                "Un petit poisson de bois qui se dandine : les chasseurs l'attaquent près de la surface.", 200, 0, LureArt.Minnow(2), rare: 1.2f);
            Add("SlowJig", "Leurre de fond", LureType.Jig, "Pour ceux des profondeurs.",
                "Une feuille de métal qui coule tout droit vers les poissons des profondeurs.", 200, 0, LureArt.Jig(2), rare: 1.2f);
            Add("JupeOctopus", "Leurre du large", LureType.Troll, "Pour les géants du large.",
                "Une jupe de lanières qui pulse dans les vagues : thons et marlins foncent dessus.", 320, 0, LureArt.Troll(0), rare: 1.2f);
            Add("StreamerClouser", "Mouche", LureType.Fly, "Pour les truites et leurs cousins.",
                "Quelques poils et deux yeux rouges : truites, ombles et leurs cousins n'y résistent pas.", 110, 0, LureArt.Fly(2), rare: 1.2f);

            // Les anciens appâts disparaissent (les sauvegardes sont converties, LureRules.ConvertOldBait).
            foreach (string old in new[] { "MieDePain", "VerDeTerre", "Crevette", "LeurreBrillant", "AppatLumineux", "Calmar",
                "OndulanteToby", "OndulanteCrocodile", "Devon", "ShadPalette", "Finesse", "Grub", "Egi", "TurluttePhospho",
                "Asticots", "LaniereCalmar", "PaletteAglia", "PaletteSaule", "Minnow", "Jerkbait", "Popper", "Stickbait", "WalkingTheDog",
                "Pilker", "CastingJig", "PlumeTraine", "MoucheAdams", "WoollyBugger" })
            {
                AssetDatabase.DeleteAsset($"{Folder}/{old}.asset");
                AssetDatabase.DeleteAsset($"Assets/_Project/Art/UI/Materiel/Leurre_{old}.png");
            }

            // Le leurre de légende : jamais vendu, le cartographe le donne pour les dix trésors. Tout y mord.
            Add("LeurreDeLegende", "Leurre de légende", LureType.Minnow, "Or, nacre et cristal : tout ce qui nage y mord.",
                "Le leurre des pêcheurs de légende, trouvé par le cartographe au bout de sa vie de voyages. Aucun poisson, même le plus rare, ne lui résiste.",
                0, 0, TreasureArt.LegendLure(), rare: 1.3f);
            all[all.Count - 1].SetUniversal(true);

            // L'appât du labo : jamais vendu, la Dr Hina Teva le donne quand son bocal est plein.
            Add(Collection.CritterStudy.BaitId, "Appât du labo", LureType.Natural, "Tous les poissons rares y mordent.",
                "Une bille de gelée lumineuse préparée par la Dr Hina Teva : les poissons rares mordent bien plus souvent, quel que soit leur leurre préféré.",
                0, Collection.CritterStudy.BaitsPerJar, LabBaitArt.Bait(LureArt.Width, LureArt.Height), rare: 2.5f);
            all[all.Count - 1].SetLabBait(true);

            var catalog = AssetDatabase.LoadAssetAtPath<BaitCatalog>($"{Folder}/CatalogueAppats.asset");
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<BaitCatalog>();
                AssetDatabase.CreateAsset(catalog, $"{Folder}/CatalogueAppats.asset");
            }

            catalog.Configure(all);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        private static Bait Make(string file, string name, LureType type, string model, string description, int price, int uses, Sprite icon,
            float rareBonus, float nightBonus, float biteWait)
        {
            string path = $"{Folder}/{file}.asset";
            var bait = AssetDatabase.LoadAssetAtPath<Bait>(path);
            if (bait == null)
            {
                bait = ScriptableObject.CreateInstance<Bait>();
                AssetDatabase.CreateAsset(bait, path);
            }

            bait.Configure(name, description, price, uses, new Collection.FishSpecies[0], rareBonus, nightBonus, false, biteWait, icon);
            bait.ConfigureType(type, model);
            EditorUtility.SetDirty(bait);
            return bait;
        }
    }
}
