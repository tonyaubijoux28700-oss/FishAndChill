using FishAndChill.Collection;
using FishAndChill.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Carte de la chasse au trésor, à la place de la carte de prise : la carte au trésor sortie d'une bouteille (le
    /// parchemin de la zone et sa croix), ou le trésor déterré (l'objet qui tourne doucement dans un halo, sa note, x / 10).
    /// </summary>
    public sealed class TreasureCard
    {
        private static readonly Color Ink = new Color(0.24f, 0.16f, 0.10f);
        private static readonly Color Gold = new Color(1.00f, 0.85f, 0.32f);
        private static readonly Color Muted = new Color(0.70f, 0.76f, 0.82f);

        private readonly GameObject _root;
        private readonly RectTransform _panel;
        private readonly Text _title;
        private readonly Image _picture;
        private readonly Image _halo;
        private readonly Text _name;
        private readonly Text _note;
        private readonly Text _footer;
        private float _age;
        private bool _treasure;

        public TreasureCard(RectTransform canvas, UiSkin skin)
        {
            _root = new GameObject("Carte au trésor", typeof(RectTransform));
            var rootRect = _root.GetComponent<RectTransform>();
            rootRect.SetParent(canvas, false);
            UiFactory.Stretch(rootRect);

            Image dim = UiFactory.Plain(rootRect, "Voile", new Color(0f, 0f, 0f, 0.45f));
            UiFactory.Stretch(dim.rectTransform);

            Image panel = UiFactory.Sliced(rootRect, "Cadre", skin != null ? skin.Panel : null, skin != null ? Color.white : new Color(0.08f, 0.12f, 0.19f));
            _panel = panel.rectTransform;
            UiFactory.Center(_panel, Vector2.zero, new Vector2(820f, 680f));
            _title = UiFactory.TitlePlaque(_panel, skin, string.Empty, 36, new Vector2(0f, 328f), new Vector2(520f, 72f), out _);

            _halo = UiFactory.Plain(_panel, "Halo", new Color(1f, 0.86f, 0.42f, 0.35f));
            _halo.sprite = skin != null ? skin.Glow : null;
            UiFactory.Center(_halo.rectTransform, new Vector2(0f, 110f), new Vector2(300f, 300f));
            _picture = UiFactory.Plain(_panel, "Image", Color.white);
            _picture.preserveAspect = true;

            _name = UiFactory.Label(_panel, "Nom", 34, TextAnchor.MiddleCenter, Gold);
            UiFactory.Bold(_name);
            UiFactory.Center(_name.rectTransform, new Vector2(0f, -120f), new Vector2(740f, 44f));

            Image paper = UiFactory.Plain(_panel, "Papier", new Color(0.96f, 0.91f, 0.76f));
            UiFactory.Center(paper.rectTransform, new Vector2(0f, -205f), new Vector2(700f, 110f));
            _note = UiFactory.Label(paper.rectTransform, "Note", 24, TextAnchor.MiddleCenter, Ink, shadow: false);
            _note.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_note.rectTransform, Vector2.zero, new Vector2(660f, 100f));

            _footer = UiFactory.Label(_panel, "Aide", 21, TextAnchor.MiddleCenter, Muted);
            UiFactory.Center(_footer.rectTransform, new Vector2(0f, -296f), new Vector2(740f, 30f));
            Hide();
        }

        public bool IsVisible => _root.activeSelf;

        /// <summary>La carte au trésor d'une zone vient de sortir d'une bouteille.</summary>
        public void ShowMap(Sprite map, string zoneName, int coins)
        {
            _treasure = false;
            _title.text = "Une carte au trésor !";
            _picture.sprite = map;
            UiFactory.Center(_picture.rectTransform, new Vector2(0f, 95f), new Vector2(528f, 330f));
            _halo.gameObject.SetActive(false);
            _name.text = zoneName;
            _note.text = "Roulée dans la bouteille, une carte de la zone avec une croix rouge. Sur place, la même croix est peinte au sol : creuse dessus.";
            _footer.text = (coins > 0 ? $"+{coins} pièces   •   " : string.Empty) + "Rangée dans ton sac (onglet Trésors)   •   Espace : continuer";
            Open();
        }

        /// <summary>Un coffre vient d'être déterré : le trésor, sa note, et combien sur dix.</summary>
        public void ShowTreasure(Sprite icon, int index, int found)
        {
            _treasure = true;
            TreasureLore.Treasure t = TreasureLore.At(index);
            _title.text = "Trésor déterré !";
            _picture.sprite = icon;
            UiFactory.Center(_picture.rectTransform, new Vector2(0f, 110f), new Vector2(240f, 240f));
            _halo.gameObject.SetActive(true);
            _name.text = t.Name;
            _note.text = t.Note;
            _footer.text = $"Trésors : {found} / {TreasureLore.Count}   •   Espace pour continuer";
            Open();
        }

        private void Open()
        {
            _age = 0f;
            _root.SetActive(true);
            Animate(0f);
        }

        public void Hide() => _root.SetActive(false);

        /// <summary>La carte saute à l'apparition ; le trésor flotte et son halo respire.</summary>
        public void Animate(float deltaTime)
        {
            if (!IsVisible) return;
            _age += deltaTime;
            float t = Mathf.Clamp01(_age / 0.35f);
            _panel.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, t) * (1f + Mathf.Sin(t * Mathf.PI) * 0.1f);
            if (!_treasure) return;
            _picture.rectTransform.anchoredPosition = new Vector2(0f, 110f + Mathf.Sin(_age * 2f) * 8f);
            _picture.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(_age * 1.3f) * 5f);
            float pulse = 1f + Mathf.Sin(_age * 2.4f) * 0.08f;
            _halo.rectTransform.localScale = Vector3.one * pulse;
            _halo.color = new Color(1f, 0.86f, 0.42f, 0.25f + 0.15f * Mathf.Sin(_age * 2.4f));
        }
    }
}
