using FishAndChill.Collection;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Une carte à collectionner à l'écran (pour l'ouverture des boosters et l'album) : le dos, ou la face avec son
    /// cadre de rareté, le dessin de la bête, son nom en haut et deux lignes en bas (nom scientifique ; zone et taille).
    /// Une carte brillante a un reflet arc-en-ciel qui glisse dessus (<see cref="Tick"/>). Une carte manquante de
    /// l'album est montrée en silhouette, sans nom.
    /// </summary>
    public sealed class CardView
    {
        private static readonly Color Ink = new Color(0.20f, 0.13f, 0.08f);
        private static readonly Color Soft = new Color(0.38f, 0.30f, 0.22f);
        private static readonly Color LegendGold = new Color(1.00f, 0.82f, 0.36f);
        private static readonly Color LegendSoft = new Color(0.90f, 0.62f, 0.50f);

        private readonly CardCatalog _catalog;
        private readonly float _scale;
        private readonly Image _back;
        private readonly RectTransform _face;
        private readonly Image _frame;
        private readonly Image _art;
        private readonly Text _name;
        private readonly Text _first;
        private readonly Text _second;
        private readonly RectTransform _shineMask;
        private readonly Image _shine;
        private float _shineTime;

        public RectTransform Root { get; }
        public bool Shiny { get; private set; }

        public CardView(RectTransform parent, string name, CardCatalog catalog, float scale)
        {
            _catalog = catalog;
            _scale = scale;
            var go = new GameObject(name, typeof(RectTransform));
            Root = go.GetComponent<RectTransform>();
            Root.SetParent(parent, false);
            UiFactory.Center(Root, Vector2.zero, new Vector2(CardLayout.Width, CardLayout.Height) * scale);

            _back = UiFactory.Plain(Root, "Dos", Color.white);
            _back.sprite = catalog != null ? catalog.Back : null;
            UiFactory.Stretch(_back.rectTransform);

            var faceObject = new GameObject("Face", typeof(RectTransform));
            _face = faceObject.GetComponent<RectTransform>();
            _face.SetParent(Root, false);
            UiFactory.Stretch(_face);

            _frame = UiFactory.Plain(_face, "Cadre", Color.white);
            UiFactory.Stretch(_frame.rectTransform);

            _art = UiFactory.Plain(_face, "Dessin", Color.white);
            _art.preserveAspect = true;
            RectInt art = CardLayout.Art;
            Place(_art.rectTransform, new RectInt(art.x + 3, art.y + 3, art.width - 6, art.height - 6));

            _name = Text(_face, "Nom", CardLayout.Name, 0.7f);
            RectInt info = CardLayout.Info;
            _first = Text(_face, "Nom scientifique", new RectInt(info.x + 1, info.y + 1, info.width - 2, info.height / 2 - 1), 0.85f);
            _second = Text(_face, "Zone et taille", new RectInt(info.x + 1, info.y + info.height / 2 + 1, info.width - 2, info.height / 2 - 1), 0.85f);
            _first.fontStyle = FontStyle.Italic;

            // Reflet des brillantes : une bande qui glisse, coupée aux bords de la carte.
            var maskObject = new GameObject("Reflet", typeof(RectTransform), typeof(RectMask2D));
            _shineMask = maskObject.GetComponent<RectTransform>();
            _shineMask.SetParent(_face, false);
            UiFactory.Stretch(_shineMask, scale * 2f);
            _shine = UiFactory.Plain(_shineMask, "Bande", Color.white);
            _shine.sprite = catalog != null ? catalog.Shine : null;
            UiFactory.Center(_shine.rectTransform, Vector2.zero, new Vector2(CardLayout.Width, CardLayout.Height) * scale);
            _shineMask.gameObject.SetActive(false);
        }

        private void Place(RectTransform rect, RectInt pixels)
        {
            var center = new Vector2(pixels.x + pixels.width * 0.5f - CardLayout.Width * 0.5f, CardLayout.Height * 0.5f - (pixels.y + pixels.height * 0.5f));
            UiFactory.Center(rect, center * _scale, new Vector2(pixels.width, pixels.height) * _scale);
        }

        private Text Text(RectTransform parent, string label, RectInt pixels, float heightShare)
        {
            int size = Mathf.Max(10, Mathf.RoundToInt(pixels.height * _scale * heightShare));
            Text text = UiFactory.Label(parent, label, size, TextAnchor.MiddleCenter, Ink, shadow: false);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.resizeTextForBestFit = true;
            text.resizeTextMaxSize = text.fontSize;
            text.resizeTextMinSize = Mathf.Max(8, text.fontSize / 3);
            Place(text.rectTransform, pixels);
            return text;
        }

        /// <summary>Montre le dos de la carte.</summary>
        public void ShowBack()
        {
            _back.gameObject.SetActive(true);
            _face.gameObject.SetActive(false);
        }

        /// <summary>Montre la face d'une carte (brillante ou non).</summary>
        public void ShowFace(CardCatalog.Card card, bool shiny)
        {
            _back.gameObject.SetActive(false);
            _face.gameObject.SetActive(true);
            bool legend = card.Rarity == CardRarity.Legend;
            _frame.sprite = _catalog.Frame(card.Rarity);
            _frame.color = Color.white;
            Sprite art = card.Art != null ? card.Art : _catalog.Critter;
            _art.sprite = art;
            _art.enabled = art != null;
            _art.color = Color.white;
            _name.text = card.Name;
            _name.color = legend ? LegendGold : Ink;
            _first.text = card.FirstLine;
            _first.color = legend ? LegendSoft : Soft;
            _second.text = card.SecondLine;
            _second.color = legend ? LegendSoft : Soft;
            Shiny = shiny;
            _shineMask.gameObject.SetActive(shiny);
            _shineTime = 0f;
        }

        /// <summary>Remplace la ligne du bas (le défi de la vendeuse y cache, puis y montre, la taille).</summary>
        public void SetSecondLine(string text, Color? color = null)
        {
            _second.text = text;
            _second.color = color ?? Ink;
        }

        /// <summary>Carte manquante de l'album : cadre terne, bête en silhouette, nom caché, zone seulement.</summary>
        public void ShowMissing(CardCatalog.Card card)
        {
            _back.gameObject.SetActive(false);
            _face.gameObject.SetActive(true);
            _frame.sprite = _catalog.Frame(card.Beast != null ? CardRarity.Prehistoric : CardRarity.Common);
            _frame.color = new Color(0.55f, 0.55f, 0.58f);
            Sprite art = card.Art != null ? card.Art : _catalog.Critter;
            _art.sprite = art;
            _art.enabled = art != null;
            _art.color = new Color(0.10f, 0.12f, 0.18f, 0.75f);
            _name.text = "???";
            _name.color = Soft;
            _first.text = string.Empty;
            _second.text = card.Zone != null ? card.Zone.DisplayName : string.Empty;
            _second.color = Soft;
            Shiny = false;
            _shineMask.gameObject.SetActive(false);
        }

        /// <summary>Fait glisser le reflet d'une carte brillante (une passe toutes les 2,4 s).</summary>
        public void Tick(float deltaTime)
        {
            if (!Shiny) return;
            _shineTime += deltaTime;
            float t = Mathf.Repeat(_shineTime / 2.4f, 1f);
            float width = CardLayout.Width * _scale;
            _shine.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-width * 1.1f, width * 1.1f, t), 0f);
        }
    }
}
