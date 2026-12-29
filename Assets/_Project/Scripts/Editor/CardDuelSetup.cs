using FishAndChill.Collection;
using FishAndChill.Pets;
using FishAndChill.Player;
using FishAndChill.Story;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEditor;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Installe la suite de la « Visite de l'île » sur l'objet « Partie » : la vendeuse de cartes qui se promène
    /// (<see cref="CardSeller"/>), son défi (<see cref="CardDuelMenu"/>), la carte reçue en grand (<see cref="CardGift"/>) et la
    /// carte dans le bec de la poule. Après <see cref="PetHuntSetup"/> et <see cref="CardSetup"/>.
    /// </summary>
    public static class CardDuelSetup
    {
        private const string Folder = "Assets/_Project/Art/UI/Cartes/Defi";
        private const string Characters = "Assets/_Project/Art/Characters";

        /// <summary>Chignon noir, lunettes, sweat prune marqué d'une carte, pantalon bleu nuit.</summary>
        private static readonly CharacterLook Look = new CharacterLook { Skin = 3, HairStyle = 5, HairColor = 1, Hat = 0, Top = 1, TopColor = 5, Bottom = 1 };

        private static NpcExtras Extras => new NpcExtras { Glasses = true, Pants = new Color(0.24f, 0.24f, 0.36f) };

        /// <summary>De face (0 à 2), pour son comptoir aussi : la carte dorée sur son sweat.</summary>
        public static Color[,] Seller(int frame)
        {
            Color[,] pixels = CharacterPainter.Front(Look, Extras, frame, false);
            int left = pixels.GetLength(0) / 2 - 2;
            for (int x = 0; x < 4; x++)
            {
                for (int y = 0; y < 5; y++)
                {
                    bool heart = x is 1 or 2 && y is >= 1 and <= 3;
                    pixels[left + x, 6 + y] = heart ? new Color(0.82f, 0.25f, 0.17f) : new Color(0.94f, 0.73f, 0.23f);
                }
            }

            return pixels;
        }

        public static void Install(GameObject partie, PlayerMovement player, PlayerProgress progress, UiSkin skin)
        {
            PixelArt.EnsureFolder(Folder);
            var middle = new Vector2(0.5f, 0.5f);
            Sprite Art(string name, Color[,] pixels) => PixelArt.Save($"{Folder}/{name}.png", pixels, VolumeCanvas.PixelsPerUnit, middle);
            Sprite card = Art("Carte_Volee", CardDuelArt.MiniCard());

            var shop = Object.FindAnyObjectByType<CardShopBuilding>();
            var hunt = partie.GetComponent<PetHunt>();
            var seller = Get<CardSeller>(partie);
            var duel = Get<CardDuelMenu>(partie);
            var gift = Get<CardGift>(partie);
            var sprites = new Sprite[StoryActor.Frames];
            for (int f = 0; f < sprites.Length; f++)
            {
                Color[,] pixels = f < 3 ? Seller(f) : f < 6 ? CharacterPainter.Front(Look, Extras, f - 3, true) : CharacterPainter.Side(Look, Extras, f - 6);
                sprites[f] = PixelArt.Save($"{Characters}/Vendeuse_Cartes_{new[] { "Face", "Dos", "Cote" }[f / 3]}_{f % 3}.png", pixels, TileArt.Size, CharacterArt.Pivot);
            }

            // La même derrière le comptoir.
            var counter = GameObject.Find("Magasin de cartes - Intérieur").transform.Find("Vendeuse").GetComponent<SpriteRenderer>();
            counter.sprite = PixelArt.Save($"{Characters}/Vendeuse_Cartes.png", Seller(0), TileArt.Size, CharacterArt.Pivot);

            var so = new SerializedObject(seller);
            so.FindProperty("_player").objectReferenceValue = player;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.FindProperty("_shop").objectReferenceValue = shop;
            so.FindProperty("_dialogue").objectReferenceValue = Object.FindAnyObjectByType<DialogueBox>();
            so.FindProperty("_hunt").objectReferenceValue = hunt;
            so.FindProperty("_duel").objectReferenceValue = duel;
            so.FindProperty("_gift").objectReferenceValue = gift;
            so.FindProperty("_boosters").objectReferenceValue = partie.GetComponent<CardShopMenu>();
            so.FindProperty("_atCounter").objectReferenceValue = counter;
            SerializedProperty list = so.FindProperty("_sprites");
            list.arraySize = sprites.Length;
            for (int f = 0; f < sprites.Length; f++) list.GetArrayElementAtIndex(f).objectReferenceValue = sprites[f];
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(duel);
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_starOn").objectReferenceValue = Art("Etoile_Allumee", CardDuelArt.Star(true));
            so.FindProperty("_starOff").objectReferenceValue = Art("Etoile_Eteinte", CardDuelArt.Star(false));
            so.FindProperty("_portrait").objectReferenceValue = sprites[0];
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(gift);
            so.FindProperty("_skin").objectReferenceValue = skin;
            so.FindProperty("_progress").objectReferenceValue = progress;
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(hunt);
            so.FindProperty("_card").objectReferenceValue = card;
            so.ApplyModifiedPropertiesWithoutUndo();

            so = new SerializedObject(partie.GetComponent<PetSeller>());
            so.FindProperty("_gift").objectReferenceValue = gift;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Get<T>(GameObject go) where T : Component
        {
            var found = go.GetComponent<T>();
            return found != null ? found : go.AddComponent<T>();
        }
    }
}
