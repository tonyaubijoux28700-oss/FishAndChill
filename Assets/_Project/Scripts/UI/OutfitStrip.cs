using System;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// La bande des tenues, en bas de l'écran quand on est sur l'estrade du dressing : la tenue choisie au milieu, ses voisines de chaque
    /// côté, et une étiquette avec son nom. La bande glisse d'une case à l'autre.
    /// </summary>
    public sealed class OutfitStrip
    {
        private const int Reach = 5;
        private const float Spacing = 180f;

        private readonly GameObject _panel, _plate;
        private readonly RectTransform _row;
        private readonly Image[] _slots = new Image[Reach * 2 + 1];
        private readonly Image[] _figures = new Image[Reach * 2 + 1];
        private readonly Image[] _worn = new Image[Reach * 2 + 1];
        private readonly Text _hint, _name, _rarity, _description;
        private readonly Slider _slider;

        /// <summary>Ramène la bande à sa place, en douceur.</summary>
        private sealed class Slider : MonoBehaviour
        {
            public float Offset;

            private void Update()
            {
                Offset = Mathf.Abs(Offset) < 0.5f ? 0f : Offset * Mathf.Exp(-14f * Time.unscaledDeltaTime);
                ((RectTransform)transform).anchoredPosition = new Vector2(Offset, 32f);
            }
        }

        public OutfitStrip(RectTransform root, UiSkin skin)
        {
            Image panel = UiFactory.Sliced(root, "Bande des tenues", skin.Panel, Color.white);
            UiFactory.Place(panel.rectTransform, Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(-12f, 290f));
            _panel = panel.gameObject;
            var window = new GameObject("Fenêtre", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
            window.SetParent(panel.rectTransform, false);
            UiFactory.Stretch(window, 24f);
            _row = new GameObject("Tenues", typeof(RectTransform)).GetComponent<RectTransform>();
            _row.SetParent(window, false);
            UiFactory.Center(_row, new Vector2(0f, 32f), Vector2.zero);
            _slider = _row.gameObject.AddComponent<Slider>();
            for (int i = 0; i < _slots.Length; i++)
            {
                bool chosen = i == Reach;
                float size = chosen ? 176f : 156f;
                _slots[i] = UiFactory.Sliced(_row, "Case", skin.Slot, Color.white);
                UiFactory.Center(_slots[i].rectTransform, new Vector2((i - Reach) * Spacing, 0f), new Vector2(size, size));
                _figures[i] = UiFactory.Plain(_slots[i].rectTransform, "Tenue", Color.white);
                UiFactory.Center(_figures[i].rectTransform, Vector2.zero, chosen ? new Vector2(96f, 144f) : new Vector2(80f, 120f));
                _worn[i] = UiFactory.Sliced(_slots[i].rectTransform, "Portée", skin.Gem, new Color(0.48f, 0.92f, 0.48f));
                UiFactory.Center(_worn[i].rectTransform, Vector2.one * (size * 0.5f - 24f), new Vector2(24f, 24f));
            }

            _hint = UiFactory.Label(panel.rectTransform, "Aide", 28, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Center(_hint.rectTransform, new Vector2(0f, -95f), new Vector2(1700f, 46f));

            Image plate = UiFactory.Sliced(root, "Étiquette", skin.Panel, Color.white);
            UiFactory.Center(plate.rectTransform, new Vector2(-610f, 40f), new Vector2(520f, 270f));
            _plate = plate.gameObject;
            _name = UiFactory.Label(plate.rectTransform, "Nom", 44, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_name);
            UiFactory.Center(_name.rectTransform, new Vector2(0f, 76f), new Vector2(460f, 60f));
            _rarity = UiFactory.Label(plate.rectTransform, "Rareté", 30, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Center(_rarity.rectTransform, new Vector2(0f, 28f), new Vector2(460f, 40f));
            _description = UiFactory.Label(plate.rectTransform, "Description", 26, TextAnchor.UpperCenter, new Color(0.90f, 0.86f, 0.94f));
            _description.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_description.rectTransform, new Vector2(0f, -54f), new Vector2(440f, 110f));
            Show(false);
        }

        public void Show(bool shown)
        {
            _panel.SetActive(shown);
            _plate.SetActive(shown);
        }

        public void SetHint(string text, Color color)
        {
            _hint.text = text;
            _hint.color = color;
        }

        public void SetName(string name, string rarity, string description, Color color)
        {
            _name.text = name;
            _rarity.text = rarity;
            _rarity.color = color;
            _description.text = description;
        }

        /// <summary>
        /// Remplit les cases (décalage par rapport au milieu : image, couleur de la rareté, tenue portée) ; <paramref name="slide"/> : sens d'où
        /// elles arrivent (0 : sans glisser).
        /// </summary>
        public void Fill(int slide, Func<int, (Sprite figure, Color color, bool worn)> tile)
        {
            _slider.Offset = slide * Spacing;
            for (int i = 0; i < _slots.Length; i++)
            {
                (Sprite figure, Color color, bool worn) = tile(i - Reach);
                _slots[i].color = i == Reach ? color : Color.Lerp(color, new Color(0.35f, 0.30f, 0.42f), 0.35f);
                _figures[i].sprite = figure;
                _worn[i].enabled = worn;
            }
        }

        /// <summary>La case sous la souris, par rapport au milieu (0 : aucune, ou celle du milieu).</summary>
        public int TileAt(Vector2 screen)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(_slots[i].rectTransform, screen)) return i - Reach;
            }

            return 0;
        }
    }
}
