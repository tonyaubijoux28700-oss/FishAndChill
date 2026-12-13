using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Le sac ouvert de la page « Mes poissons » : les prises couchées sur la glace pilée, calées par des glaçons, chacune
    /// avec son étiquette en papier (numéro, nom, taille, rareté). Une place libre est une empreinte dans la glace. Le sac
    /// change d'allure avec son niveau. Placement : <see cref="BagLayout"/> ; dessins : OpenBagArt (éditeur).
    /// </summary>
    public sealed class BagTray
    {
        private static readonly Color TagInk = new Color(0.22f, 0.13f, 0.07f);
        private static readonly Color TagSoft = new Color(0.34f, 0.24f, 0.15f);
        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color EggTint = new Color(1f, 0.7f, 0.34f);
        private static readonly Color FishShadow = new Color(0.08f, 0.20f, 0.35f, 0.45f);
        private static readonly Color Dent = new Color(0.15f, 0.35f, 0.55f, 0.40f);

        private sealed class Place
        {
            public RectTransform Root;
            public Image Shadow;
            public Image Fish;
            public Image Cubes;
            public Image Tag;
            public Image Strip;
            public Text Name;
            public Text Details;
            public RectTransform Number;
        }

        private readonly Image _bag;
        private readonly Sprite[] _bags;
        private readonly Sprite[] _cubes;
        private readonly Sprite _tag;
        private readonly Sprite _dent;
        private readonly UiSkin _skin;
        private readonly List<Place> _places = new List<Place>();
        private int _filled;

        public BagTray(RectTransform parent, Vector2 center, UiSkin skin, Sprite[] bags, Sprite[] cubes, Sprite tag, Sprite dent)
        {
            _skin = skin;
            _bags = bags;
            _cubes = cubes;
            _tag = tag;
            _dent = dent;
            _bag = UiFactory.Plain(parent, "Sac ouvert", Color.white);
            UiFactory.Center(_bag.rectTransform, center, new Vector2(BagLayout.Width, BagLayout.Height));
        }

        /// <summary>La place pleine sous ce point de l'écran, ou -1.</summary>
        public int PlaceAt(Vector2 screen)
        {
            for (int i = 0; i < _filled && i < _places.Count; i++)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(_places[i].Root, screen, null)) return i;
            }

            return -1;
        }

        public void Refresh(Inventory bag, int level)
        {
            if (_bags.Length > 0) _bag.sprite = _bags[Mathf.Clamp(level, 0, _bags.Length - 1)];
            if (_places.Count != bag.Capacity) Build(bag.Capacity);
            _filled = bag.Count;
            for (int i = 0; i < _places.Count; i++)
            {
                if (i < bag.Count) Fill(_places[i], bag.Fish[i]);
                else Empty(_places[i]);
            }
        }

        /// <summary>Le poisson survolé grossit ; pendant le choix « sac plein », les étiquettes clignotent en doré.</summary>
        public void Animate(bool choosing, int hovered)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);
            for (int i = 0; i < _places.Count; i++)
            {
                Place place = _places[i];
                place.Root.localScale = Vector3.one * (i == hovered ? 1.05f : 1f);
                place.Tag.color = choosing ? Color.Lerp(Color.white, Gold, pulse * 0.5f) : Color.white;
                place.Number.localScale = Vector3.one * (choosing ? 1f + 0.12f * pulse : 1f);
            }
        }

        private Vector2 FishBox => new Vector2(Mathf.Min(BagLayout.Cell(_places.Count).x - 14f, 330f), _places.Count <= 4 ? 158f : 136f);

        private void Fill(Place place, CaughtFish fish)
        {
            Sprite sprite;
            Vector2 size;
            Color rarity;
            if (fish.IsEgg)
            {
                // L'oeuf de poisson : il attend d'être posé dans le petit aquarium de la maison.
                sprite = _skin != null ? _skin.FishEgg : null;
                size = new Vector2(96f, 96f);
                rarity = EggTint;
                place.Fish.color = sprite != null ? Color.white : EggTint;
                place.Name.text = "Oeuf de poisson";
                place.Details.text = "Pour ton petit aquarium";
            }
            else
            {
                sprite = fish.Species.Sprite;
                size = FishDisplayScale.Fit(FishBox, sprite != null ? sprite.rect.size : new Vector2(2f, 1f), fish.SizeCm);
                size *= Mathf.Min(1.25f, FishBox.x / size.x, FishBox.y / size.y);   // un peu plus gros, sans déborder
                rarity = fish.Species.Rarity.DisplayColor();
                place.Fish.color = sprite != null ? Color.white : fish.Species.PlaceholderColor;
                place.Name.text = fish.Species.CommonName;
                place.Details.text = $"{FishDisplayScale.SizeText(fish.SizeCm)}  •  {fish.Species.Rarity.DisplayName()}";
            }

            place.Fish.sprite = sprite;
            place.Fish.rectTransform.sizeDelta = size;
            place.Shadow.sprite = sprite;
            place.Shadow.color = FishShadow;
            place.Shadow.rectTransform.sizeDelta = size;
            place.Shadow.rectTransform.anchoredPosition = place.Fish.rectTransform.anchoredPosition + new Vector2(8f, -10f);
            place.Cubes.rectTransform.anchoredPosition = place.Fish.rectTransform.anchoredPosition + new Vector2(0f, -size.y * 0.5f + 4f);
            place.Cubes.rectTransform.sizeDelta = new Vector2(176f, 48f) * Mathf.Clamp((size.x + 24f) / 176f, 0.5f, 1f);
            place.Strip.color = rarity;
            Show(place, true);
        }

        private void Empty(Place place)
        {
            place.Shadow.sprite = _dent;
            place.Shadow.color = Dent;
            place.Shadow.rectTransform.sizeDelta = new Vector2(150f, 80f);
            place.Shadow.rectTransform.anchoredPosition = new Vector2(0f, 10f);
            Show(place, false);
        }

        private static void Show(Place place, bool filled)
        {
            place.Fish.enabled = filled;
            place.Cubes.enabled = filled;
            place.Tag.gameObject.SetActive(filled);
        }

        private void Build(int count)
        {
            foreach (Place place in _places) Object.Destroy(place.Root.gameObject);
            _places.Clear();
            Vector2 cell = BagLayout.Cell(count);
            bool roomy = count <= 4;
            float tagWidth = Mathf.Min(cell.x - 10f, 330f), tagHeight = roomy ? 88f : 100f;
            for (int i = 0; i < count; i++)
            {
                var root = new GameObject($"Place {i + 1}", typeof(RectTransform)).GetComponent<RectTransform>();
                root.SetParent(_bag.rectTransform, false);
                UiFactory.Center(root, BagLayout.Center(i, count), cell - new Vector2(6f, 6f));
                Quaternion tilt = Quaternion.Euler(0f, 0f, i % 2 == 0 ? -4f : 4f);
                var fishSpot = new Vector2(0f, 54f);

                var place = new Place { Root = root };
                place.Shadow = Picture(root, "Ombre", fishSpot, tilt);
                place.Fish = Picture(root, "Poisson", fishSpot, tilt);
                place.Cubes = Picture(root, "Glaçons", fishSpot, Quaternion.identity);
                place.Cubes.sprite = _cubes.Length > 0 ? _cubes[i % _cubes.Length] : null;

                place.Tag = UiFactory.Sliced(root, "Étiquette", _tag, Color.white);
                RectTransform tag = place.Tag.rectTransform;
                UiFactory.Center(tag, new Vector2(0f, -62f), new Vector2(tagWidth, tagHeight));
                place.Name = UiFactory.Label(tag, "Nom", 25, TextAnchor.MiddleCenter, TagInk, shadow: false);
                UiFactory.Bold(place.Name);
                place.Name.lineSpacing = 0.8f;
                Fit(place.Name, 16);
                UiFactory.Center(place.Name.rectTransform, new Vector2(0f, 15f), new Vector2(tagWidth - 24f, roomy ? 44f : 60f));
                place.Details = UiFactory.Label(tag, "Détails", 21, TextAnchor.MiddleCenter, TagSoft, shadow: false);
                Fit(place.Details, 15);
                UiFactory.Center(place.Details.rectTransform, new Vector2(0f, roomy ? -20f : -27f), new Vector2(tagWidth - 18f, 30f));
                place.Strip = UiFactory.Plain(tag, "Rareté", Color.white);
                UiFactory.Center(place.Strip.rectTransform, new Vector2(0f, -tagHeight * 0.5f + 7f), new Vector2(tagWidth - 40f, 5f));
                UiFactory.TitlePlaque(tag, _skin, (i + 1).ToString(), 22, new Vector2(-tagWidth * 0.5f + 6f, tagHeight * 0.5f + 8f), new Vector2(38f, 34f), out place.Number);
                _places.Add(place);
            }
        }

        private static Image Picture(RectTransform parent, string name, Vector2 position, Quaternion tilt)
        {
            Image image = UiFactory.Plain(parent, name, Color.white);
            image.preserveAspect = true;
            UiFactory.Center(image.rectTransform, position, Vector2.zero);
            image.rectTransform.localRotation = tilt;
            return image;
        }

        private static void Fit(Text text, int minSize)
        {
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.resizeTextForBestFit = true;
            text.resizeTextMaxSize = text.fontSize;
            text.resizeTextMinSize = UiFactory.Size(minSize);
        }
    }
}
