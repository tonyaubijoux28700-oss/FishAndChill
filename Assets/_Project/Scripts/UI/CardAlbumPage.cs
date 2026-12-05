using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Onglet « Cartes » de l'inventaire (<see cref="InventoryHud"/>) : l'album des cartes à collectionner. À gauche, les
    /// zones (et les légendes) avec le compte de cartes de chacune ; au milieu, les cartes de la zone choisie, 18 par
    /// page (les manquantes en silhouette) ; à droite, la carte survolée en grand avec son nombre d'exemplaires et sa
    /// description. Haut / Bas ou clic : zone ; molette ou « Page suivante » : page ; survol : carte.
    /// </summary>
    public sealed class CardAlbumPage
    {
        private const int Columns = 6;
        private const int Rows = 3;
        private const int PerPage = Columns * Rows;
        private const float SmallScale = 1.45f;
        private const float BigScale = 3.3f;

        private static readonly Color Gold = new Color(1f, 0.85f, 0.32f);
        private static readonly Color Muted = new Color(0.72f, 0.76f, 0.82f);
        private static readonly Color RowIdle = new Color(0.62f, 0.66f, 0.72f, 0.25f);
        private static readonly Color RowHover = new Color(0.85f, 0.90f, 1f, 0.45f);

        private sealed class Group
        {
            public string Title;
            public readonly List<CardCatalog.Card> Cards = new List<CardCatalog.Card>();
            public Image Row;
            public Text Label;
            public Text Count;
        }

        private readonly PlayerProgress _progress;
        private readonly CardCatalog _catalog;
        private readonly List<Group> _groups = new List<Group>();
        private readonly List<CardView> _cells = new List<CardView>();
        private readonly Text _header;
        private readonly Text _pageLabel;
        private readonly Text _previous;
        private readonly Text _next;
        private readonly CardView _big;
        private readonly Text _name;
        private readonly Text _rarity;
        private readonly Text _owned;
        private readonly Text _description;
        private int _group;
        private int _page;
        private int _hover = -1;
        private Vector2 _lastMouse = new Vector2(float.NaN, float.NaN);

        public CardAlbumPage(RectTransform page, UiSkin skin, PlayerProgress progress)
        {
            _progress = progress;
            _catalog = progress != null ? progress.CardCatalog : null;
            _header = UiFactory.Label(page, "Titre", 32, TextAnchor.MiddleLeft, Gold);
            UiFactory.Bold(_header);
            UiFactory.Center(_header.rectTransform, new Vector2(-250f, 290f), new Vector2(1140f, 40f));

            // Les groupes : une zone après l'autre (dans l'ordre du catalogue), puis les légendes.
            var legends = new Group { Title = "Légendes" };
            if (_catalog != null)
            {
                var byZone = new Dictionary<Object, Group>();
                foreach (CardCatalog.Card card in _catalog.Cards)
                {
                    if (card.Rarity == CardRarity.Legend)
                    {
                        legends.Cards.Add(card);
                        continue;
                    }

                    Object key = card.Zone;
                    if (key == null) continue;
                    if (!byZone.TryGetValue(key, out Group group))
                    {
                        group = new Group { Title = card.Zone.DisplayName };
                        byZone[key] = group;
                        _groups.Add(group);
                    }

                    group.Cards.Add(card);
                }
            }

            if (legends.Cards.Count > 0) _groups.Add(legends);

            float pitch = Mathf.Min(46f, 500f / Mathf.Max(1, _groups.Count));
            for (int i = 0; i < _groups.Count; i++)
            {
                Group group = _groups[i];
                group.Row = UiFactory.Sliced(page, $"Zone {i + 1}", skin != null ? skin.Slot : null, RowIdle);
                UiFactory.Center(group.Row.rectTransform, new Vector2(-694f, 238f - i * pitch), new Vector2(240f, pitch - 4f));
                group.Label = UiFactory.Label(group.Row.rectTransform, "Nom", 19, TextAnchor.MiddleLeft, Color.white);
                group.Label.text = group.Title;
                UiFactory.Center(group.Label.rectTransform, new Vector2(-14f, 0f), new Vector2(180f, pitch - 4f));
                group.Count = UiFactory.Label(group.Row.rectTransform, "Compte", 17, TextAnchor.MiddleRight, Muted);
                UiFactory.Center(group.Count.rectTransform, new Vector2(78f, 0f), new Vector2(80f, pitch - 4f));
            }

            for (int i = 0; i < PerPage; i++)
            {
                int col = i % Columns, row = i / Columns;
                var cell = new CardView(page, $"Carte {i + 1}", _catalog, SmallScale);
                UiFactory.Center(cell.Root, new Vector2(-470f + col * 116f, 172f - row * 160f), cell.Root.sizeDelta);
                _cells.Add(cell);
            }

            _previous = UiFactory.Label(page, "Page précédente", 22, TextAnchor.MiddleCenter, Gold);
            _previous.text = "Page précédente";
            UiFactory.Center(_previous.rectTransform, new Vector2(-410f, -282f), new Vector2(200f, 34f));
            _pageLabel = UiFactory.Label(page, "Page", 22, TextAnchor.MiddleCenter, Muted);
            UiFactory.Center(_pageLabel.rectTransform, new Vector2(-180f, -282f), new Vector2(200f, 34f));
            _next = UiFactory.Label(page, "Page suivante", 22, TextAnchor.MiddleCenter, Gold);
            _next.text = "Page suivante";
            UiFactory.Center(_next.rectTransform, new Vector2(50f, -282f), new Vector2(200f, 34f));

            _big = new CardView(page, "Carte en grand", _catalog, BigScale);
            UiFactory.Center(_big.Root, new Vector2(330f, 50f), _big.Root.sizeDelta);
            _name = UiFactory.Label(page, "Nom", 32, TextAnchor.UpperLeft, Gold);
            UiFactory.Bold(_name);
            _name.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_name.rectTransform, new Vector2(680f, 190f), new Vector2(330f, 80f));
            _rarity = UiFactory.Label(page, "Rareté", 24, TextAnchor.UpperLeft, Color.white);
            UiFactory.Center(_rarity.rectTransform, new Vector2(680f, 128f), new Vector2(330f, 32f));
            _owned = UiFactory.Label(page, "Exemplaires", 22, TextAnchor.UpperLeft, Color.white);
            _owned.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_owned.rectTransform, new Vector2(680f, 82f), new Vector2(330f, 56f));
            _description = UiFactory.Label(page, "Description", 20, TextAnchor.UpperLeft, Muted);
            _description.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_description.rectTransform, new Vector2(680f, -90f), new Vector2(330f, 260f));
        }

        public string Help => "Haut / Bas : zone   •   Molette : page   •   Survol : voir une carte   •   ";

        private Group Current => _group < _groups.Count ? _groups[_group] : null;

        private int PageCount => Current == null ? 1 : Mathf.Max(1, (Current.Cards.Count + PerPage - 1) / PerPage);

        public void Refresh()
        {
            if (_progress == null || _catalog == null)
            {
                _header.text = "Album de cartes : le magasin de cartes est en haut de l'île";
                return;
            }

            CardAlbum album = _progress.Cards;
            _header.text = $"Album de cartes : {album.DistinctCount} / {_catalog.Cards.Count}   •   Brillantes : {album.ShinyDistinctCount}";
            for (int i = 0; i < _groups.Count; i++)
            {
                Group group = _groups[i];
                int owned = 0;
                foreach (CardCatalog.Card card in group.Cards)
                {
                    if (album.Has(card.Id)) owned++;
                }

                bool selected = i == _group;
                group.Row.color = selected ? Gold : RowIdle;
                group.Label.color = selected ? new Color(0.22f, 0.13f, 0.07f) : Color.white;
                group.Count.text = $"{owned} / {group.Cards.Count}";
                group.Count.color = selected ? new Color(0.30f, 0.20f, 0.10f) : owned == group.Cards.Count ? Gold : Muted;
            }

            _page = Mathf.Clamp(_page, 0, PageCount - 1);
            for (int i = 0; i < _cells.Count; i++)
            {
                int index = _page * PerPage + i;
                CardView cell = _cells[i];
                bool shown = Current != null && index < Current.Cards.Count;
                cell.Root.gameObject.SetActive(shown);
                if (!shown) continue;
                CardCatalog.Card card = Current.Cards[index];
                if (album.Has(card.Id)) cell.ShowFace(card, album.ShinyCountOf(card.Id) > 0);
                else cell.ShowMissing(card);
                cell.Root.localScale = Vector3.one * (i == _hover ? 1.08f : 1f);
            }

            _pageLabel.text = $"Page {_page + 1} / {PageCount}";
            _previous.color = _page > 0 ? Gold : new Color(0.5f, 0.5f, 0.5f);
            _next.color = _page < PageCount - 1 ? Gold : new Color(0.5f, 0.5f, 0.5f);
            ShowDetail();
        }

        private void ShowDetail()
        {
            int index = _page * PerPage + Mathf.Max(0, _hover);
            if (Current == null || index >= Current.Cards.Count)
            {
                _big.Root.gameObject.SetActive(false);
                _name.text = _rarity.text = _owned.text = _description.text = string.Empty;
                return;
            }

            CardCatalog.Card card = Current.Cards[index];
            CardAlbum album = _progress.Cards;
            _big.Root.gameObject.SetActive(true);
            int count = album.CountOf(card.Id);
            int shiny = album.ShinyCountOf(card.Id);
            Color rarityColor = card.Rarity == CardRarity.Legend ? new Color(0.95f, 0.30f, 0.25f) : ((Rarity)(int)card.Rarity).DisplayColor();
            _rarity.text = card.Rarity == CardRarity.Legend ? "Légende" : ((Rarity)(int)card.Rarity).DisplayName();
            _rarity.color = rarityColor;
            if (count > 0)
            {
                _big.ShowFace(card, shiny > 0);
                _name.text = card.Name;
                _owned.text = shiny > 0
                    ? $"{count} exemplaire{(count > 1 ? "s" : "")}, dont {shiny} brillant{(shiny > 1 ? "s" : "")}"
                    : $"{count} exemplaire{(count > 1 ? "s" : "")}";
                _owned.color = Color.white;
                _description.text = card.Legend != null ? $"La légende de {card.Zone?.DisplayName}." : card.Species != null ? card.Species.Description : string.Empty;
            }
            else
            {
                _big.ShowMissing(card);
                _name.text = "???";
                _owned.text = "Pas encore dans l'album : elle sortira peut-être du prochain booster.";
                _owned.color = Muted;
                _description.text = string.Empty;
            }
        }

        /// <summary>Fait glisser le reflet des cartes brillantes (appelé chaque image, page ouverte).</summary>
        public void Tick(float deltaTime)
        {
            foreach (CardView cell in _cells) cell.Tick(deltaTime);
            _big.Tick(deltaTime);
        }

        private void SelectGroup(int index)
        {
            if (_groups.Count == 0) return;
            _group = (index + _groups.Count) % _groups.Count;
            _page = 0;
            _hover = -1;
            Refresh();
        }

        private void TurnPage(int step)
        {
            int page = Mathf.Clamp(_page + step, 0, PageCount - 1);
            if (page == _page) return;
            _page = page;
            _hover = -1;
            Refresh();
        }

        public void HandleInput()
        {
            Tick(Time.unscaledDeltaTime);
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            int step = 0;
            if (k != null && (k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame)) step = -1;
            if (k != null && (k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame)) step = 1;
            if (g != null && g.dpad.up.wasPressedThisFrame) step = -1;
            if (g != null && g.dpad.down.wasPressedThisFrame) step = 1;
            if (step != 0) SelectGroup(_group + step);
            if (g != null && g.rightShoulder.wasPressedThisFrame) TurnPage(1);
            if (g != null && g.leftShoulder.wasPressedThisFrame) TurnPage(-1);

            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            float wheel = mouse.scroll.ReadValue().y;
            if (wheel != 0f) TurnPage(wheel > 0f ? -1 : 1);
            Vector2 p = mouse.position.ReadValue();
            bool click = mouse.leftButton.wasPressedThisFrame;
            if (p == _lastMouse && !click) return;
            _lastMouse = p;

            if (click)
            {
                for (int i = 0; i < _groups.Count; i++)
                {
                    if (RectTransformUtility.RectangleContainsScreenPoint(_groups[i].Row.rectTransform, p, null))
                    {
                        SelectGroup(i);
                        return;
                    }
                }

                if (RectTransformUtility.RectangleContainsScreenPoint(_previous.rectTransform, p, null)) TurnPage(-1);
                else if (RectTransformUtility.RectangleContainsScreenPoint(_next.rectTransform, p, null)) TurnPage(1);
            }

            int hover = -1;
            for (int i = 0; i < _cells.Count; i++)
            {
                if (_cells[i].Root.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(_cells[i].Root, p, null)) hover = i;
            }

            if (hover >= 0 && hover != _hover)
            {
                _hover = hover;
                Refresh();
            }
        }
    }
}
