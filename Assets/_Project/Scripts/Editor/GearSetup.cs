using FishAndChill.Gear;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Crée (ou met à jour) les données du matériel : une famille par catégorie dans <c>Data/Gear/</c>, avec ses
    /// niveaux, ses prix et son icône, et le catalogue que la partie et le marchand utilisent.
    /// Prix pensés pour l'économie de l'île : une prise rapporte une vingtaine de pièces en moyenne.
    /// </summary>
    public static class GearSetup
    {
        private const string Folder = "Assets/_Project/Data/Gear";
        private const string IconFolder = "Assets/_Project/Art/UI";

        public static GearCatalog CreateOrUpdate()
        {
            PixelArt.EnsureFolder(Folder);
            Sprite rodIcon = PixelArt.Save($"{IconFolder}/IconeCanne.png", UiArt.RodIcon(), 16, new Vector2(0.5f, 0.5f));
            Sprite hookIcon = PixelArt.Save($"{IconFolder}/IconeHamecon.png", UiArt.HookIcon(), 16, new Vector2(0.5f, 0.5f));
            Sprite baitIcon = PixelArt.Save($"{IconFolder}/IconeAppat.png", UiArt.BaitIcon(), 16, new Vector2(0.5f, 0.5f));
            Sprite bagIcon = PixelArt.Save($"{IconFolder}/IconeSac.png", UiArt.BagIcon(), 16, new Vector2(0.5f, 0.5f));

            // Une icône 32×32 par objet (inventaire, marchand).
            Sprite Item(string file, Color[,] pixels) => PixelArt.Save($"{IconFolder}/Materiel/{file}.png", pixels, 16, new Vector2(0.5f, 0.5f));
            Sprite Big(int level) => PixelArt.Save($"{IconFolder}/Materiel/CanneGrande_{level}.png", GearArt.RodLarge(level), 16, Vector2.zero);

            // Cannes : des objets à part, chacun avec sa spécialité (on les achète puis on choisit laquelle on tient).
            // Value = zone de réussite plus large (0,15 = +15 %), Value2 = touches plus rapides ; WithStats = curseur, tension,
            // portée, poissons nerveux / rushs / fuyants. Chacune a un rôle que les autres ne remplissent pas.
            GearLevel RodItem(int i, string name, int price, float value, float value2 = 0f) =>
                new GearLevel(name, price, value, value2).WithIcon(Item($"Canne_{i}", GearArt.Rod(i))).WithIllustration(Big(i));
            GearLine rod = Line("Canne", GearCategory.Rod, "Canne", rodIcon,
                RodItem(0, "Canne en bambou", 0, 0f, 0.2f).WithStats("Discrète : les poissons mordent 20 % plus vite."),
                RodItem(1, "Canne légère", 80, 0.20f).WithStats("Calme vraiment les nerveux, zone +20 %, mais casse vite face aux lourds.", tension: 1.5f, nervous: 0.35f),
                RodItem(2, "Canne longue", 160, 0.15f).WithStats("Lance 3 cases plus loin et retient les fuyants.", cast: 3f, drift: 0.3f),
                RodItem(3, "Canne lourde", 300, 0.20f).WithStats("La meilleure pour les gros et les légendes : la ligne casse rarement, même après un raté.", cursor: 0.95f, tension: 0.35f, rush: 1.6f),
                RodItem(4, "Canne de compétition", 900, 0.30f).WithStats("La plus précise : zone +30 % et curseur lent. Mais sa ligne casse très vite avec les lourds.", cursor: 0.9f, tension: 2.2f, nervous: 0.8f));

            // Trois hameçons (dans l'ordre de HookType). Value = ratés tolérés en plus. Les épiques et les légendaires exigent
            // l'hameçon qui leur va ; chacun aide aussi contre son genre de combat (rushs des chasseurs, tension des lourds).
            GearLevel HookItem(int i, string name, int price, float value, int art) =>
                new GearLevel(name, price, value).WithIcon(Item($"Hamecon_{i}", LureArt.Hook(art)));
            GearLine hook = Line("Hamecon", GearCategory.Hook, "Hameçon", hookIcon,
                HookItem(0, "Petit hameçon", 0, 0f, 0).WithStats("Fin et discret : les petits poissons et les délicats."),
                HookItem(1, "Hameçon triple", 60, 2f, 1).WithStats("Trois pointes pour les chasseurs. 2 ratés de plus, et leurs rushs sont plus espacés.", rush: 1.3f),
                HookItem(2, "Gros hameçon", 240, 3f, 3).WithStats("Du solide pour les géants. 3 ratés de plus, et la ligne casse moins vite.", tension: 0.8f, drift: 0.8f));

            // Sac : Value = nombre de places.
            GearLine bag = Line("Sac", GearCategory.Bag, "Sac", bagIcon,
                new GearLevel("Sacoche", 0, 3f).WithIcon(Item("Sac_0", GearArt.Bag(0))),
                new GearLevel("Besace", 70, 4f).WithIcon(Item("Sac_1", GearArt.Bag(1))),
                new GearLevel("Glacière", 200, 5f).WithIcon(Item("Sac_2", GearArt.Bag(2))),
                new GearLevel("Grande glacière", 600, 6f).WithIcon(Item("Sac_3", GearArt.Bag(3))),
                new GearLevel("Malle du capitaine", 1800, 8f).WithIcon(Item("Sac_4", GearArt.Bag(4))));

            var catalog = LoadOrCreate<GearCatalog>($"{Folder}/CatalogueMateriel.asset");
            // Les appâts ne sont plus du matériel à niveaux : ils ont leur propre catalogue (BaitSetup).
            catalog.Configure(new[] { rod, hook, bag });
            AssetDatabase.DeleteAsset($"{Folder}/Appat.asset");
            for (int i = hook.Levels.Count; i < 6; i++) AssetDatabase.DeleteAsset($"{IconFolder}/Materiel/Hamecon_{i}.png");   // les six anciens
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        private static GearLine Line(string fileName, GearCategory category, string displayName, Sprite icon, params GearLevel[] levels)
        {
            var line = LoadOrCreate<GearLine>($"{Folder}/{fileName}.asset");
            line.Configure(category, displayName, levels, icon);
            EditorUtility.SetDirty(line);
            return line;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }
    }
}
