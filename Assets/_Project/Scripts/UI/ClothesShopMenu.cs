using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Save;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// La boutique de vêtements : devant le comptoir, « E : parler à la couturière » ouvre une fenêtre avec, à gauche, « Mes habits »
    /// et les tenues (vignette, nom, tickets demandés, « À toi » ou « Sur toi ») ; à droite, la cabine d'essayage : le pêcheur du joueur
    /// marche sur place dans la tenue choisie, avant même de l'avoir. Mêmes touches que l'animalerie (<see cref="PetShopMenu"/>).
    /// </summary>
    public sealed class ClothesShopMenu : MonoBehaviour
    {
        private const float ListHeight = 770f;
        private const float RowWidth = 600f;
        private const float RowPitch = 64f;
        /// <summary>Lignes visibles à la fois : au-delà, la liste défile pour garder la ligne choisie en vue.</summary>
        private const int VisibleRows = 11;
        private const float FrameSeconds = 0.18f;

        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color Muted = new Color(0.66f, 0.72f, 0.78f);
        private static readonly Color Good = new Color(0.55f, 0.95f, 0.55f);
        private static readonly Color Bad = new Color(1f, 0.55f, 0.45f);
        private static readonly Color RowIdle = new Color(0.62f, 0.66f, 0.72f, 0.25f);
        private static readonly Color RowHover = new Color(0.85f, 0.90f, 1f, 0.55f);

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private ClothesShopBuilding _shop;
        [SerializeField] private OutfitCatalog _catalog;

        private Text _prompt;
        private GameObject _window;
        private RectTransform _windowRect;
        private Text _message;
        private Text _coins;
        private RectTransform _list;
        private readonly List<Row> _rows = new List<Row>();
        private Image _portrait;
        private Text _name;
        private Image _badge;
        private Text _badgeText;
        private Text _bonus;
        private Image _button;
        private Text _buttonText;
        private Text _note;
        private SaveManager _save;
        private readonly Dictionary<Outfit, CharacterSprites> _tries = new Dictionary<Outfit, CharacterSprites>();
        private int _selected;
        private int _hover = -1;
        private bool _hoverButton;
        private int _openedFrame = -1;
        private float _animTime;
        private int _firstRow;
        private Image _scrollTrack;
        private Image _scrollThumb;

        private sealed class Row
        {
            public Image Background;
            public Image Icon;
            public Text Name;
            public Text Price;
        }

        /// <summary>La fenêtre est ouverte, ou le joueur est devant le comptoir (E y est réservé).</summary>
        public static bool Busy { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Busy = false;

        public bool IsOpen => _window != null && _window.activeSelf;

        private int Count => 1 + (_catalog != null ? _catalog.Entries.Count : 0);

        /// <summary>La tenue d'une ligne (null : la première, ses propres habits).</summary>
        private OutfitCatalog.Entry EntryAt(int row) => row > 0 && row < Count ? _catalog.Entries[row - 1] : null;

        private Outfit OutfitAt(int row) => EntryAt(row)?.Outfit ?? Outfit.None;

        private Outfit Worn => _save != null ? _save.Look.Outfit : Outfit.None;

        private void Start()
        {
            _save = FindAnyObjectByType<SaveManager>();
            BuildUi();
        }

        private void OnDisable() => Busy = false;

        private void Update()
        {
            if (IsOpen)
            {
                Busy = true;
                _prompt.gameObject.SetActive(false);
                AnimatePortrait();
                if (Time.frameCount == _openedFrame) return;
                if (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame())
                {
                    Close();
                    return;
                }

                if (!HandleMouse()) return;
                (_, int dy) = IndexInput.NavigationThisFrame();
                if (dy != 0)
                {
                    Select(_selected - dy);
                }
                else if (InteractInput.PressedThisFrame() || PauseInput.ConfirmPressedThisFrame())
                {
                    Choose();
                }

                return;
            }

            bool atCounter = AtCounter();
            Busy = atCounter;
            _prompt.gameObject.SetActive(atCounter);
            if (atCounter && InteractInput.PressedThisFrame()) Open();
        }

        private bool AtCounter()
        {
            if (_shop == null || _player == null || _player.Locked || !_shop.IsPlayerInside) return false;
            Vector2 front = _shop.CounterSpot + Vector2.down * 0.5f;
            return Vector2.Distance(_player.transform.position, front) < 1.4f;
        }

        /// <summary>Ouvre la boutique (public pour les tests).</summary>
        public void Open()
        {
            _progress.EnsureCreated();
            _tries.Clear();   // l'apparence a pu changer depuis la dernière visite
            _selected = Mathf.Max(0, IndexOf(Worn));
            _animTime = 0f;
            _openedFrame = Time.frameCount;
            _window.SetActive(true);
            if (_player != null) _player.Locked = true;
            Busy = true;
            Say("« Bonjour ! Tu veux te changer ? La cabine est libre. »", Muted);
            Refresh();
        }

        public void Close()
        {
            _window.SetActive(false);
            if (_player != null) _player.Locked = false;
        }

        /// <summary>Choisit une ligne de la liste (bornée), public pour les tests.</summary>
        public void Select(int index)
        {
            int clamped = Mathf.Clamp(index, 0, Count - 1);
            if (clamped != _selected) _animTime = 0f;
            _selected = clamped;
            Refresh();
        }

        private int IndexOf(Outfit outfit)
        {
            for (int i = 0; i < Count; i++)
            {
                if (OutfitAt(i) == outfit) return i;
            }

            return 0;
        }

        /// <summary>Échange des tickets contre la tenue choisie (il l'enfile aussitôt), ou enfile une tenue déjà à lui.</summary>
        public void Choose()
        {
            OutfitCatalog.Entry entry = EntryAt(_selected);
            Outfit outfit = OutfitAt(_selected);
            Wardrobe wardrobe = _progress.Wardrobe;
            if (outfit == Worn) Say(entry == null ? "« Tu es très bien comme ça ! »" : "« Tu l'as déjà sur toi, et elle te va à ravir. »", Muted);
            else if (wardrobe.Owns(outfit))
            {
                _save.Wear(outfit);
                Say(entry == null ? "« Tes habits à toi, propres et repassés. »" : "« Hop, dans la cabine ! Parfait. »", Good);
            }
            else if (wardrobe.TryTrade(outfit, CapsuleMachine.TicketCost(entry.Rarity)))
            {
                _save.Wear(outfit);
                Say("« Tes tickets, et voilà la tenue ! Elle est à toi pour toujours. »", Good);
            }
            else Say("« Celle-là, il faut la chance à la machine, ou des tickets ! »", Bad);

            Refresh();
        }

        private void Say(string text, Color color)
        {
            _message.text = text;
            _message.color = color;
            Talk.Say(Talk.Dressmaker, text);
        }

        private static bool Over(RectTransform rect, Vector2 screen) =>
            rect != null && rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, screen, null);

        /// <summary>
        /// Souris : survol d'une ligne ou du bouton mis en valeur, clic sur une ligne pour la choisir, sur le bouton pour
        /// enfiler ou échanger, molette pour passer d'une tenue à l'autre, clic à côté de la fenêtre pour sortir.
        /// Renvoie faux si le menu vient d'être fermé ou si le clic a déjà servi.
        /// </summary>
        private bool HandleMouse()
        {
            Mouse mouse = Mouse.current;
            int hover = -1;
            bool hoverButton = false;
            if (mouse != null)
            {
                Vector2 at = mouse.position.ReadValue();
                for (int i = 0; i < _rows.Count; i++)
                {
                    if (Over(_rows[i].Background.rectTransform, at)) hover = i;
                }

                hoverButton = Over(_button.rectTransform, at);
                if (hover != _hover || hoverButton != _hoverButton)
                {
                    _hover = hover;
                    _hoverButton = hoverButton;
                    Refresh();
                }

                float wheel = mouse.scroll.ReadValue().y;
                if (wheel != 0f) Select(_selected + (wheel > 0f ? -1 : 1));

                if (mouse.leftButton.wasPressedThisFrame)
                {
                    if (!Over(_windowRect, at))
                    {
                        Close();
                        return false;
                    }

                    if (hover >= 0)
                    {
                        Select(hover);
                        return false;
                    }

                    if (hoverButton)
                    {
                        Choose();
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>La cabine : quelques pas de face, puis de profil, de dos et de l'autre profil.</summary>
        private void AnimatePortrait()
        {
            _animTime += Time.unscaledDeltaTime;
            CharacterSprites sprites = Try(OutfitAt(_selected));
            int step = (int)(_animTime / FrameSeconds);
            Sprite[][] turns = { sprites.Down, sprites.Right, sprites.Up, sprites.Left };
            Sprite[] turn = turns[step / 8 % turns.Length];
            _portrait.sprite = turn[step % 2 == 0 ? 0 : step % 4 == 1 ? 1 : 2];
        }

        /// <summary>Le pêcheur du joueur dans cette tenue.</summary>
        private CharacterSprites Try(Outfit outfit)
        {
            if (_tries.TryGetValue(outfit, out CharacterSprites sprites)) return sprites;
            CharacterLook look = _save != null ? _save.Look.Clone() : new CharacterLook();
            look.Outfit = outfit;
            return _tries[outfit] = CharacterSprites.Build(look);
        }

        private void Refresh()
        {
            int count = Count;
            if (_rows.Count != count) BuildRows(count);
            Wardrobe wardrobe = _progress.Wardrobe;
            int tickets = wardrobe.Tickets;
            _coins.text = $"Tes tickets : {tickets}";

            LayoutRows(count);
            for (int i = 0; i < count; i++)
            {
                Row row = _rows[i];
                OutfitCatalog.Entry entry = EntryAt(i);
                bool selected = i == _selected;
                row.Background.color = selected ? Gold : i == _hover ? RowHover : RowIdle;
                row.Name.color = selected ? Gold : Color.white;
                row.Icon.sprite = Try(OutfitAt(i)).Down[0];
                row.Name.text = entry == null ? "Mes habits" : entry.Name;
                if (OutfitAt(i) == Worn) SetText(row.Price, "Sur toi", Good);
                else if (wardrobe.Owns(OutfitAt(i))) SetText(row.Price, "À toi", Color.white);
                else SetText(row.Price, $"{CapsuleMachine.TicketCost(entry.Rarity)} tickets", tickets >= CapsuleMachine.TicketCost(entry.Rarity) ? Gold : Muted);
            }

            RefreshDetail(wardrobe, tickets);
        }

        private void RefreshDetail(Wardrobe wardrobe, int tickets)
        {
            OutfitCatalog.Entry entry = EntryAt(_selected);
            Outfit outfit = OutfitAt(_selected);
            if (_animTime == 0f) _portrait.sprite = Try(outfit).Down[0];
            _name.text = entry == null ? "Mes habits" : entry.Name;
            _bonus.text = entry == null ? "Ceux que tu as choisis en créant ton pêcheur." : entry.Description;
            bool active = true;
            if (outfit == Worn)
            {
                Badge("Sur toi", Good);
                _buttonText.text = "Tu la portes en ce moment";
                active = false;
            }
            else if (wardrobe.Owns(outfit))
            {
                Badge("À toi", Color.white);
                _buttonText.text = entry == null ? "Remettre mes habits" : "Enfiler cette tenue";
            }
            else
            {
                int cost = CapsuleMachine.TicketCost(entry.Rarity);
                Badge(CapsuleMachine.Name(entry.Rarity), entry.Rarity.DisplayColor());
                active = tickets >= cost;
                _buttonText.text = active ? $"Échanger {cost} tickets" : $"Il te manque {cost - tickets} {(cost - tickets > 1 ? "tickets" : "ticket")}";
            }

            if (entry == null && outfit == Worn) _buttonText.text = "Tu les portes en ce moment";
            _button.color = !active ? new Color(0.62f, 0.60f, 0.56f) : _hoverButton ? new Color(1f, 1f, 0.82f) : Color.white;
            _buttonText.color = active ? UiSkin.PlaqueText : new Color(0.30f, 0.27f, 0.24f);
        }

        private void Badge(string text, Color color)
        {
            _badge.gameObject.SetActive(text != null);
            if (text == null) return;
            _badge.color = new Color(color.r, color.g, color.b, 0.9f);
            SetText(_badgeText, text, color);
        }

        private static void SetText(Text label, string text, Color color)
        {
            label.text = text;
            label.color = color;
        }

        /// <summary>
        /// Place les lignes visibles (au plus <see cref="VisibleRows"/>) : la liste défile pour garder la ligne choisie en
        /// vue, les autres sont cachées ; la barre à droite montre où on en est.
        /// </summary>
        private void LayoutRows(int count)
        {
            int visible = Mathf.Min(VisibleRows, count);
            _firstRow = Mathf.Clamp(_firstRow, Mathf.Max(0, _selected - visible + 1), Mathf.Min(_selected, count - visible));
            float x = count > visible ? -10f : 0f;
            for (int i = 0; i < count; i++)
            {
                int slot = i - _firstRow;
                bool shown = slot >= 0 && slot < visible;
                RectTransform rect = _rows[i].Background.rectTransform;
                rect.gameObject.SetActive(shown);
                if (shown) rect.anchoredPosition = new Vector2(x, ListHeight * 0.5f - 11f - RowPitch * (slot + 0.5f));
            }

            bool scrolls = count > visible;
            _scrollTrack.gameObject.SetActive(scrolls);
            if (!scrolls) return;
            float track = ListHeight - 30f;
            float thumb = Mathf.Max(40f, track * visible / count);
            float t = (float)_firstRow / (count - visible);
            UiFactory.Center(_scrollThumb.rectTransform, new Vector2(0f, (track - thumb) * (0.5f - t)), new Vector2(12f, thumb));
        }

        private void BuildRows(int count)
        {
            foreach (Row old in _rows) Destroy(old.Background.gameObject);
            _rows.Clear();
            for (int i = 0; i < count; i++)
            {
                var row = new Row();
                row.Background = UiFactory.Sliced(_list, $"Ligne {i + 1}", _skin != null ? _skin.Slot : null, RowIdle);
                RectTransform rect = row.Background.rectTransform;
                UiFactory.Center(rect, Vector2.zero, new Vector2(RowWidth, RowPitch - 4f));
                row.Icon = UiFactory.Plain(rect, "Icône", Color.white);
                row.Icon.preserveAspect = true;
                UiFactory.Center(row.Icon.rectTransform, new Vector2(-RowWidth * 0.5f + 46f, 0f), new Vector2(60f, 54f));
                row.Name = UiFactory.Label(rect, "Nom", 27, TextAnchor.MiddleLeft, Color.white);
                UiFactory.Center(row.Name.rectTransform, new Vector2(-58f, 0f), new Vector2(300f, RowPitch - 4f));
                row.Price = UiFactory.Label(rect, "Prix", 24, TextAnchor.MiddleRight, Gold);
                UiFactory.Bold(row.Price);
                UiFactory.Center(row.Price.rectTransform, new Vector2(168f, 0f), new Vector2(220f, RowPitch - 4f));
                _rows.Add(row);
            }
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Boutique de vêtements - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 13;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            _prompt = UiFactory.Label(root, "Invite", 30, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.60f));
            _prompt.text = $"{KeyNames.Of(Key.E, "E")} : parler à la couturière";
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -395f), new Vector2(1200f, 50f));
            _prompt.gameObject.SetActive(false);

            Image window = UiFactory.Sliced(root, "Fenêtre de la boutique de vêtements", _skin != null ? _skin.Panel : null, _skin != null ? Color.white : new Color(0.08f, 0.12f, 0.19f));
            _window = window.gameObject;
            _windowRect = window.rectTransform;
            UiFactory.Center(_windowRect, Vector2.zero, new Vector2(1820f, 960f));
            UiFactory.TitlePlaque(_windowRect, _skin, "Le Fil à l'eau", 30, new Vector2(0f, 480f), new Vector2(420f, 64f), out _);
            _coins = UiFactory.TitlePlaque(_windowRect, _skin, "Tes tickets : 0", 28, new Vector2(680f, 400f), new Vector2(340f, 60f), out _);
            _message = UiFactory.Label(_windowRect, "Message", 24, TextAnchor.MiddleLeft, Muted);
            UiFactory.Center(_message.rectTransform, new Vector2(-250f, 400f), new Vector2(1200f, 40f));

            // La liste, à gauche.
            Image list = UiFactory.Sliced(_windowRect, "Liste des tenues", _skin != null ? _skin.Slot : null, Color.white);
            UiFactory.Center(list.rectTransform, new Vector2(-540f, -30f), new Vector2(640f, ListHeight));
            _list = list.rectTransform;
            // La barre de défilement, quand toutes les tenues ne tiennent pas à la fois.
            _scrollTrack = UiFactory.Sliced(_list, "Défilement", _skin != null ? _skin.Slot : null, new Color(0.30f, 0.24f, 0.18f, 0.6f));
            UiFactory.Center(_scrollTrack.rectTransform, new Vector2(302f, 0f), new Vector2(16f, ListHeight - 26f));
            _scrollThumb = UiFactory.Sliced(_scrollTrack.rectTransform, "Curseur", _skin != null ? _skin.Slot : null, Gold);

            // La cabine d'essayage, à droite.
            Image detail = UiFactory.Sliced(_windowRect, "Fiche", _skin != null ? _skin.Slot : null, Color.white);
            UiFactory.Center(detail.rectTransform, new Vector2(335f, -30f), new Vector2(1050f, ListHeight));
            Image water = UiFactory.Sliced(_windowRect, "Fond", _skin != null ? _skin.WaterBackdrop : null, Color.white);
            UiFactory.Center(water.rectTransform, new Vector2(120f, 90f), new Vector2(520f, 450f));
            _portrait = UiFactory.Plain(_windowRect, "Portrait", Color.white);
            _portrait.preserveAspect = true;
            UiFactory.Center(_portrait.rectTransform, new Vector2(120f, 72f), new Vector2(272f, 408f));

            _name = UiFactory.Label(_windowRect, "Nom", 60, TextAnchor.MiddleLeft, Gold);
            UiFactory.Bold(_name);
            UiFactory.Center(_name.rectTransform, new Vector2(650f, 265f), new Vector2(460f, 90f));
            _badge = UiFactory.Sliced(_windowRect, "État", _skin != null ? _skin.Slot : null, Good);
            UiFactory.Center(_badge.rectTransform, new Vector2(537f, 185f), new Vector2(226f, 50f));
            _badgeText = UiFactory.Label(_badge.rectTransform, "Texte", 26, TextAnchor.MiddleCenter, Good);
            UiFactory.Bold(_badgeText);
            UiFactory.Stretch(_badgeText.rectTransform);
            _bonus = UiFactory.Label(_windowRect, "Bonus", 28, TextAnchor.UpperLeft, Color.white);
            _bonus.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_bonus.rectTransform, new Vector2(624f, 20f), new Vector2(400f, 240f));

            _buttonText = UiFactory.TitlePlaque(_windowRect, _skin, string.Empty, 34, new Vector2(350f, -222f), new Vector2(820f, 84f), out RectTransform button);
            _button = button.GetComponent<Image>();
            _note = UiFactory.Label(_windowRect, "Note", 21, TextAnchor.MiddleCenter, Muted);
            _note.horizontalOverflow = HorizontalWrapMode.Wrap;
            _note.text = "Une tenue change seulement ton look. La machine à capsules les distribue ; un doublon te donne un ticket à échanger ici.";
            UiFactory.Center(_note.rectTransform, new Vector2(335f, -325f), new Vector2(950f, 70f));

            Text help = UiFactory.Label(_windowRect, "Aide", 22, TextAnchor.MiddleCenter, Muted);
            help.text = $"Haut / Bas, molette ou souris : choisir   •   {KeyNames.Of(Key.E, "E")}, Espace ou clic : enfiler ou échanger   •   Échap : fermer";
            UiFactory.Center(help.rectTransform, new Vector2(0f, -440f), new Vector2(1600f, 30f));
            _window.SetActive(false);
        }
    }
}
