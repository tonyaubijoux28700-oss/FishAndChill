using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Onglet « Cartes » de l'inventaire (<see cref="InventoryHud"/>) : l'album des cartes à collectionner. À gauche, les
    /// zones (puis les légendes et la préhistoire) avec leur compte et une barre de progression ; au-dessus des cartes, des pastilles de
    /// filtre (Tout, Manquantes, Brillantes, une rareté) ; au milieu, 10 grandes cartes par page avec leur nom et leur
    /// rareté écrits dessous (les manquantes en silhouette) ; à droite, une fiche sur parchemin : la carte survolée en
    /// grand, sa rareté en pierres, ses exemplaires et la description de l'espèce.
    /// Haut / Bas ou clic : zone ; clic sur une pastille (gâchettes à la manette) : filtre ; molette : page.
    /// </summary>
    public sealed class CardAlbumPage
    {
        private const int Columns = 5;
        private const int Rows = 2;
        private const int PerPage = Columns * Rows;
        private const float SmallScale = 1.7f;
        private const float BigScale = 2.5f;
        private const float GridX = -128f;
        private const float ColumnPitch = 172f;
        private const float RowPitch = 262f;
        private const float BarWidth = 228f;

        private static readonly Color Gold = new Color(1f, 0.85f, 0.32f);
        private static readonly Color Muted = new Color(0.72f, 0.76f, 0.82f);
        private static readonly Color Faded = new Color(0.50f, 0.54f, 0.62f);
        private static readonly Color RowIdle = new Color(0.78f, 0.84f, 0.95f);
        private static readonly Color RowSelected = Color.white;
        private static readonly Color Ink = new Color(0.22f, 0.13f, 0.07f);
        private static readonly Color InkSoft = new Color(0.44f, 0.31f, 0.18f);

        private sealed class Group
        {
            public string Title;
            public readonly List<CardCatalog.Card> Cards = new List<CardCatalog.Card>();
            public Image Row;
            public Text Label;
            public Text Count;
            public Image Fill;
        }

        private sealed class Cell
        {
            public CardView Card;
            public Text Name;
            public Text Detail;
            public float Top;
        }

        private sealed class Chip
        {
            public CardFilter.Kind Kind;
            public Image Back;
            public Text Label;
        }

        private readonly PlayerProgress _progress;
        private readonly CardCatalog _catalog;
        private readonly UiSkin _skin;
        private readonly Sprite _darkCard;
        private readonly List<Group> _groups = new List<Group>();
        private readonly List<Cell> _cells = new List<Cell>();
        private readonly List<Chip> _chips = new List<Chip>();
        private readonly List<CardCatalog.Card> _shown = new List<CardCatalog.Card>();
        private readonly List<Image> _gems = new List<Image>();
        private Image _selection;
        private readonly Text _header;
        private readonly Text _pageLabel;
        private readonly Text _previous;
        private readonly Text _next;
        private readonly Text _empty;
        private readonly CardView _big;
        private readonly Text _name;
        private readonly Text _latin;
        private readonly Text _rarity;
        private readonly Text _owned;
        private readonly Image _rule;
        private readonly Text _where;
        private readonly Text _description;
        private int _group;
        private int _page;
        private int _hover = -1;
        private CardFilter.Kind _filter = CardFilter.Kind.All;
        private Vector2 _lastMouse = new Vector2(float.NaN, float.NaN);

        public CardAlbumPage(RectTransform page, UiSkin skin, PlayerProgress progress, Sprite paper, Sprite darkCard)
        {
            _progress = progress;
            _catalog = progress != null ? progress.CardCatalog : null;
            _skin = skin;
            _darkCard = darkCard;
            _header = UiFactory.Label(page, "Titre", 32, TextAnchor.MiddleLeft, Gold);
            UiFactory.Bold(_header);
            UiFactory.Center(_header.rectTransform, new Vector2(-250f, 290f), new Vector2(1140f, 40f));

            BuildGroups();
            BuildZoneColumn(page);
            BuildChips(page);
            BuildGrid(page);

            _previous = UiFactory.Label(page, "Page précédente", 22, TextAnchor.MiddleRight, Gold);
            _previous.text = "Page précédente";
            UiFactory.Center(_previous.rectTransform, new Vector2(GridX - 190f, -300f), new Vector2(200f, 32f));
            _pageLabel = UiFactory.Label(page, "Page", 22, TextAnchor.MiddleCenter, Muted);
            UiFactory.Center(_pageLabel.rectTransform, new Vector2(GridX, -300f), new Vector2(160f, 32f));
            _next = UiFactory.Label(page, "Page suivante", 22, TextAnchor.MiddleLeft, Gold);
            _next.text = "Page suivante";
            UiFactory.Center(_next.rectTransform, new Vector2(GridX + 190f, -300f), new Vector2(200f, 32f));
            _empty = UiFactory.Label(page, "Aucune carte", 24, TextAnchor.MiddleCenter, Muted);
            _empty.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_empty.rectTransform, new Vector2(GridX, 20f), new Vector2(700f, 80f));

            // La fiche de droite : un parchemin, la carte en grand en haut à gauche, son nom à côté, la description dessous.
            Image sheet = UiFactory.Sliced(page, "Fiche", paper, paper != null ? Color.white : new Color(0.92f, 0.86f, 0.70f));
            UiFactory.Center(sheet.rectTransform, new Vector2(577f, -25f), new Vector2(500f, 556f));
            RectTransform s = sheet.rectTransform;
            _big = new CardView(s, "Carte en grand", _catalog, BigScale);
            UiFactory.Center(_big.Root, new Vector2(-250f + 26f + _big.Root.sizeDelta.x * 0.5f, 278f - 26f - _big.Root.sizeDelta.y * 0.5f), _big.Root.sizeDelta);
            float textX = 96f;
            const float textWidth = 270f;
            _name = InkLabel(s, "Nom", 30, Ink);
            UiFactory.Bold(_name);
            UiFactory.Center(_name.rectTransform, new Vector2(textX, 214f), new Vector2(textWidth, 76f));
            _latin = InkLabel(s, "Nom scientifique", 21, InkSoft);
            _latin.fontStyle = FontStyle.Italic;
            UiFactory.Center(_latin.rectTransform, new Vector2(textX, 158f), new Vector2(textWidth, 52f));
            for (int i = 0; i < 5; i++)
            {
                Image gem = UiFactory.Plain(s, $"Pierre {i + 1}", Color.white);
                gem.sprite = skin != null ? skin.Gem : null;
                gem.preserveAspect = true;
                UiFactory.Center(gem.rectTransform, new Vector2(textX - textWidth * 0.5f + 12f + i * 26f, 112f), new Vector2(22f, 22f));
                _gems.Add(gem);
            }

            _rarity = InkLabel(s, "Rareté", 24, Ink);
            UiFactory.Center(_rarity.rectTransform, new Vector2(textX, 80f), new Vector2(textWidth, 30f));
            _owned = InkLabel(s, "Exemplaires", 22, Ink);
            UiFactory.Center(_owned.rectTransform, new Vector2(textX, 22f), new Vector2(textWidth, 80f));
            _rule = UiFactory.Plain(s, "Filet", new Color(0.62f, 0.47f, 0.26f));
            UiFactory.Center(_rule.rectTransform, new Vector2(0f, -32f), new Vector2(440f, 3f));
            _where = InkLabel(s, "Zone et taille", 22, InkSoft);
            UiFactory.Center(_where.rectTransform, new Vector2(0f, -58f), new Vector2(440f, 30f));
            _description = InkLabel(s, "Description", 22, Ink);
            UiFactory.Center(_description.rectTransform, new Vector2(0f, -170f), new Vector2(440f, 180f));
        }

        /// <summary>Place un élément par le milieu de son bord haut (pour empiler des textes de hauteur variable).</summary>
        private static void TopCenter(RectTransform rect, Vector2 position, Vector2 size) =>
            UiFactory.Place(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), position, size);

        /// <summary>Pose un texte sous le précédent, à sa hauteur réelle, et descend le curseur.</summary>
        private static void Stack(Text text, float x, float width, ref float y, float gap)
        {
            if (string.IsNullOrEmpty(text.text)) return;
            text.rectTransform.sizeDelta = new Vector2(width, 10f);
            float height = text.preferredHeight;
            TopCenter(text.rectTransform, new Vector2(x, y), new Vector2(width, height));
            y -= height + gap;
        }

        private static Text InkLabel(RectTransform parent, string name, int size, Color color)
        {
            Text text = UiFactory.Label(parent, name, size, TextAnchor.UpperLeft, color, shadow: false);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private void BuildGroups()
        {
            // Une zone après l'autre (dans l'ordre du catalogue), puis les légendes et la préhistoire.
            var legends = new Group { Title = "Légendes" };
            var beasts = new Group { Title = "Préhistoire" };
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

                    if (card.Rarity == CardRarity.Prehistoric)
                    {
                        beasts.Cards.Add(card);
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
            if (beasts.Cards.Count > 0) _groups.Add(beasts);
        }

        private void BuildZoneColumn(RectTransform page)
        {
            float pitch = Mathf.Min(50f, 556f / Mathf.Max(1, _groups.Count));
            float height = pitch - 5f;
            Sprite slot = _skin != null ? _skin.Slot : null;
            // Liseré doré derrière la zone choisie (déplacé à chaque choix).
            _selection = UiFactory.Sliced(page, "Zone choisie", slot, Gold);
            _selection.rectTransform.sizeDelta = new Vector2(276f, height + 8f);
            for (int i = 0; i < _groups.Count; i++)
            {
                Group group = _groups[i];
                Vector2 center = new Vector2(-694f, 248f - height * 0.5f - i * pitch);
                group.Row = UiFactory.Sliced(page, $"Zone {i + 1}", _darkCard != null ? _darkCard : slot, RowIdle);
                UiFactory.Center(group.Row.rectTransform, center, new Vector2(268f, height));
                RectTransform row = group.Row.rectTransform;
                group.Label = UiFactory.Label(row, "Nom", 20, TextAnchor.MiddleLeft, Color.white);
                group.Label.text = group.Title;
                UiFactory.Center(group.Label.rectTransform, new Vector2(-42f, 5f), new Vector2(164f, height - 14f));
                // Un nom long (« Côte des Squelettes ») rapetisse pour tenir sur une ligne à côté du compte.
                int minimum = Mathf.Max(8, group.Label.fontSize * 2 / 3);
                while (group.Label.preferredWidth > 164f && group.Label.fontSize > minimum) group.Label.fontSize--;
                group.Count = UiFactory.Label(row, "Compte", 18, TextAnchor.MiddleRight, Muted);
                UiFactory.Center(group.Count.rectTransform, new Vector2(88f, 5f), new Vector2(70f, height - 14f));

                Image bar = UiFactory.Sliced(row, "Progression", slot, new Color(0.05f, 0.08f, 0.14f));
                UiFactory.Center(bar.rectTransform, new Vector2(0f, -height * 0.5f + 9f), new Vector2(BarWidth + 6f, 9f));
                group.Fill = UiFactory.Plain(bar.rectTransform, "Remplissage", Gold);
                UiFactory.Place(group.Fill.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(3f, 0f), new Vector2(0f, 5f));
            }
        }

        private void BuildChips(RectTransform page)
        {
            float x = GridX - 2f * ColumnPitch - 72f * SmallScale * 0.5f;
            foreach (CardFilter.Kind kind in CardFilter.Order)
            {
                string title = CardFilter.Label(kind);
                float width = 22f + title.Length * 10f;
                var chip = new Chip { Kind = kind };
                chip.Back = UiFactory.Sliced(page, $"Filtre {title}", _darkCard != null ? _darkCard : _skin != null ? _skin.Slot : null, Color.white);
                UiFactory.Center(chip.Back.rectTransform, new Vector2(x + width * 0.5f, 248f), new Vector2(width, 34f));
                chip.Label = UiFactory.Label(chip.Back.rectTransform, "Nom", 18, TextAnchor.MiddleCenter, ChipColor(kind));
                chip.Label.text = title;
                UiFactory.Stretch(chip.Label.rectTransform);
                _chips.Add(chip);
                x += width + 8f;
            }
        }

        private static Color ChipColor(CardFilter.Kind kind)
        {
            CardRarity? rarity = CardFilter.RarityOf(kind);
            if (rarity.HasValue) return rarity.Value.DisplayColor();
            return kind == CardFilter.Kind.Shiny ? new Color(0.70f, 0.92f, 1f) : Color.white;
        }

        private void BuildGrid(RectTransform page)
        {
            for (int i = 0; i < PerPage; i++)
            {
                int col = i % Columns, row = i / Columns;
                var cell = new Cell { Card = new CardView(page, $"Carte {i + 1}", _catalog, SmallScale) };
                Vector2 center = new Vector2(GridX + (col - 2) * ColumnPitch, 137f - row * RowPitch);
                UiFactory.Center(cell.Card.Root, center, cell.Card.Root.sizeDelta);
                float below = center.y - cell.Card.Root.sizeDelta.y * 0.5f;
                cell.Name = UiFactory.Label(page, $"Nom {i + 1}", 21, TextAnchor.UpperCenter, Color.white);
                cell.Name.horizontalOverflow = HorizontalWrapMode.Wrap;
                cell.Name.verticalOverflow = VerticalWrapMode.Overflow;
                cell.Name.lineSpacing = 0.85f;
                TopCenter(cell.Name.rectTransform, new Vector2(center.x, below - 6f), new Vector2(ColumnPitch - 6f, 24f));
                cell.Detail = UiFactory.Label(page, $"Rareté {i + 1}", 18, TextAnchor.UpperCenter, Muted);
                TopCenter(cell.Detail.rectTransform, new Vector2(center.x, below - 30f), new Vector2(ColumnPitch - 6f, 22f));
                cell.Top = below - 6f;
                _cells.Add(cell);
            }
        }

        public string Help => "Haut / Bas : zone   •   Clic : filtre   •   Molette : page   •   Survol : voir une carte   •   ";

        private Group Current => _group < _groups.Count ? _groups[_group] : null;

        private int PageCount => Mathf.Max(1, (_shown.Count + PerPage - 1) / PerPage);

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
                bool complete = owned == group.Cards.Count;
                group.Row.color = selected ? RowSelected : RowIdle;
                group.Label.color = selected ? Gold : Color.white;
                group.Count.text = $"{owned} / {group.Cards.Count}";
                group.Count.color = complete || selected ? Gold : Muted;
                float ratio = group.Cards.Count > 0 ? (float)owned / group.Cards.Count : 0f;
                group.Fill.rectTransform.sizeDelta = new Vector2(BarWidth * ratio, 5f);
                group.Fill.color = complete ? Gold : new Color(0.95f, 0.72f, 0.26f);
                if (selected)
                {
                    _selection.rectTransform.anchoredPosition = group.Row.rectTransform.anchoredPosition;
                    _selection.transform.SetSiblingIndex(group.Row.transform.GetSiblingIndex());
                    group.Row.transform.SetSiblingIndex(_selection.transform.GetSiblingIndex() + 1);
                }
            }

            foreach (Chip chip in _chips)
            {
                bool on = chip.Kind == _filter;
                chip.Back.sprite = on && _skin != null && _skin.Plaque != null ? _skin.Plaque : _darkCard != null ? _darkCard : _skin != null ? _skin.Slot : null;
                chip.Back.type = chip.Back.sprite != null && chip.Back.sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
                chip.Back.color = on ? Color.white : RowIdle;
                chip.Label.color = on ? Ink : ChipColor(chip.Kind);
            }

            _shown.Clear();
            if (Current != null)
            {
                foreach (CardCatalog.Card card in Current.Cards)
                {
                    if (CardFilter.Matches(_filter, card.Rarity, album.CountOf(card.Id), album.ShinyCountOf(card.Id))) _shown.Add(card);
                }
            }

            _page = Mathf.Clamp(_page, 0, PageCount - 1);
            for (int i = 0; i < _cells.Count; i++)
            {
                int index = _page * PerPage + i;
                Cell cell = _cells[i];
                bool shown = index < _shown.Count;
                cell.Card.Root.gameObject.SetActive(shown);
                cell.Name.gameObject.SetActive(shown);
                cell.Detail.gameObject.SetActive(shown);
                if (!shown) continue;
                CardCatalog.Card card = _shown[index];
                int count = album.CountOf(card.Id);
                int shiny = album.ShinyCountOf(card.Id);
                if (count > 0)
                {
                    cell.Card.ShowFace(card, shiny > 0);
                    cell.Name.text = card.Name;
                    cell.Name.color = i == _hover ? Gold : Color.white;
                    cell.Detail.text = count > 1 ? $"{card.Rarity.DisplayName()}  •  x{count}" : card.Rarity.DisplayName();
                    cell.Detail.color = card.Rarity.DisplayColor();
                }
                else
                {
                    cell.Card.ShowMissing(card);
                    cell.Name.text = "???";
                    cell.Name.color = Faded;
                    cell.Detail.text = string.Empty;
                }

                cell.Name.rectTransform.sizeDelta = new Vector2(ColumnPitch - 6f, 10f);
                float nameHeight = cell.Name.preferredHeight;
                TopCenter(cell.Name.rectTransform, new Vector2(cell.Card.Root.anchoredPosition.x, cell.Top), new Vector2(ColumnPitch - 6f, nameHeight));
                cell.Detail.rectTransform.anchoredPosition = new Vector2(cell.Card.Root.anchoredPosition.x, cell.Top - nameHeight - 2f);

                cell.Card.Root.localScale = Vector3.one * (i == _hover ? 1.06f : 1f);
            }

            _empty.gameObject.SetActive(_shown.Count == 0);
            _empty.text = _filter == CardFilter.Kind.Missing ? "Aucune carte ne manque ici : la zone est complète !" : "Aucune carte de ce genre ici pour l'instant.";
            bool pages = PageCount > 1;
            _pageLabel.text = pages ? $"Page {_page + 1} / {PageCount}" : string.Empty;
            _previous.gameObject.SetActive(pages);
            _next.gameObject.SetActive(pages);
            _previous.color = _page > 0 ? Gold : Faded;
            _next.color = _page < PageCount - 1 ? Gold : Faded;
            ShowDetail();
        }

        private void ShowDetail()
        {
            int index = _page * PerPage + Mathf.Max(0, _hover);
            bool any = index < _shown.Count;
            _big.Root.gameObject.SetActive(any);
            _rule.gameObject.SetActive(any);
            foreach (Image gem in _gems) gem.gameObject.SetActive(false);
            if (!any)
            {
                _name.text = _latin.text = _rarity.text = _owned.text = _where.text = _description.text = string.Empty;
                return;
            }

            CardCatalog.Card card = _shown[index];
            CardAlbum album = _progress.Cards;
            int count = album.CountOf(card.Id);
            int shiny = album.ShinyCountOf(card.Id);
            _where.text = card.Zone != null ? card.Zone.DisplayName : string.Empty;
            if (count > 0)
            {
                _big.ShowFace(card, shiny > 0);
                _name.text = card.Name;
                _latin.text = card.FirstLine;
                Color color = card.Rarity.DisplayColor();
                // Une bête préhistorique est hors échelle : pas de pierres de rareté.
                int stones = card.Beast != null ? 0 : Mathf.Min(_gems.Count, (int)card.Rarity + 1);
                for (int i = 0; i < stones; i++)
                {
                    _gems[i].gameObject.SetActive(true);
                    _gems[i].color = color;
                }

                _rarity.text = card.Rarity.DisplayName();
                _rarity.color = Color.Lerp(color, Ink, 0.45f);
                _owned.text = shiny > 0
                    ? $"{count} exemplaire{(count > 1 ? "s" : "")}\ndont {shiny} brillant{(shiny > 1 ? "s" : "")}"
                    : $"{count} exemplaire{(count > 1 ? "s" : "")}";
                _owned.color = Ink;
                _where.text = card.Beast != null && card.Zone != null ? $"{card.Zone.DisplayName}  •  {card.SecondLine}" : card.SecondLine;
                _description.text = card.Beast != null ? card.Beast.Description : card.Legend != null ? $"La légende de {card.Zone?.DisplayName}." : card.Species != null ? card.Species.Description : string.Empty;
            }
            else
            {
                _big.ShowMissing(card);
                _name.text = "???";
                _latin.text = string.Empty;
                _rarity.text = string.Empty;
                _owned.text = "Pas encore dans l'album : elle sortira peut-être du prochain booster.";
                _owned.color = InkSoft;
                _description.text = string.Empty;
            }

            LayoutSheet(count > 0 && card.Beast == null);
        }

        /// <summary>
        /// Range la fiche : à droite de la grande carte, le nom, le nom scientifique, les pierres de rareté et les
        /// exemplaires, l'un sous l'autre à leur hauteur réelle ; sous la carte, un filet, la zone et la description.
        /// </summary>
        private void LayoutSheet(bool gems)
        {
            const float x = 96f, width = 270f;
            float y = 250f;
            Stack(_name, x, width, ref y, 4f);
            Stack(_latin, x, width, ref y, 12f);
            if (gems)
            {
                for (int i = 0; i < _gems.Count; i++) _gems[i].rectTransform.anchoredPosition = new Vector2(x - width * 0.5f + 11f + i * 26f, y - 11f);
                y -= 28f;
            }

            Stack(_rarity, x, width, ref y, 10f);
            Stack(_owned, x, width, ref y, 0f);

            float bottom = Mathf.Min(y, _big.Root.anchoredPosition.y - _big.Root.sizeDelta.y * 0.5f) - 18f;
            _rule.rectTransform.anchoredPosition = new Vector2(0f, bottom);
            bottom -= 14f;
            Stack(_where, 0f, 440f, ref bottom, 10f);
            Stack(_description, 0f, 440f, ref bottom, 0f);
        }

        /// <summary>Fait glisser le reflet des cartes brillantes (appelé chaque image, page ouverte).</summary>
        public void Tick(float deltaTime)
        {
            foreach (Cell cell in _cells) cell.Card.Tick(deltaTime);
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

        private void SelectFilter(CardFilter.Kind kind)
        {
            if (kind == _filter) return;
            _filter = kind;
            _page = 0;
            _hover = -1;
            Refresh();
        }

        private void StepFilter(int step)
        {
            int index = System.Array.IndexOf(CardFilter.Order, _filter);
            int count = CardFilter.Order.Length;
            SelectFilter(CardFilter.Order[((index + step) % count + count) % count]);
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
            if (g != null && g.rightTrigger.wasPressedThisFrame) StepFilter(1);
            if (g != null && g.leftTrigger.wasPressedThisFrame) StepFilter(-1);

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

                foreach (Chip chip in _chips)
                {
                    if (RectTransformUtility.RectangleContainsScreenPoint(chip.Back.rectTransform, p, null))
                    {
                        SelectFilter(chip.Kind);
                        return;
                    }
                }

                if (_previous.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(_previous.rectTransform, p, null)) TurnPage(-1);
                else if (_next.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(_next.rectTransform, p, null)) TurnPage(1);
            }

            int hover = -1;
            for (int i = 0; i < _cells.Count; i++)
            {
                if (_cells[i].Card.Root.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(_cells[i].Card.Root, p, null)) hover = i;
            }

            if (hover >= 0 && hover != _hover)
            {
                _hover = hover;
                Refresh();
            }
        }
    }
}
