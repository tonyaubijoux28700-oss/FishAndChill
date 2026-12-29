using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Pets;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// La boutique de la vendeuse de l'animalerie : devant le comptoir, « E : parler à la vendeuse » ouvre une fenêtre avec, à
    /// gauche, la liste des animaux (icône, nom, prix ou « À toi » / « Avec toi ») et « Aucun animal » ; à droite, la
    /// fiche de l'animal choisi (grand portrait animé, état, bonus, bouton d'action) ; les pièces du joueur en haut.
    /// Haut / Bas, molette ou survol et clic pour choisir, E, Espace ou clic sur le bouton : acheter (il accompagne
    /// aussitôt le joueur) ou prendre avec soi un animal déjà acheté, Échap ou clic à côté : fermer.
    /// Le sac ne s'ouvre pas pendant ce temps (<see cref="Busy"/>).
    /// </summary>
    public sealed class PetShopMenu : MonoBehaviour
    {
        private const float ListHeight = 770f;
        private const float RowWidth = 600f;
        private const float RowPitch = 64f;
        /// <summary>Lignes visibles à la fois : au-delà, la liste défile pour garder la ligne choisie en vue.</summary>
        private const int VisibleRows = 11;
        private const float FrameSeconds = 0.35f;

        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color Muted = new Color(0.66f, 0.72f, 0.78f);
        private static readonly Color Good = new Color(0.55f, 0.95f, 0.55f);
        private static readonly Color Bad = new Color(1f, 0.55f, 0.45f);
        private static readonly Color RowIdle = new Color(0.62f, 0.66f, 0.72f, 0.25f);
        private static readonly Color RowHover = new Color(0.85f, 0.90f, 1f, 0.55f);

        /// <summary>Portrait animé : la pose, le geste, puis quelques pas sur place (Attente 0 / 1, Face 0 / 1 / 2).</summary>
        private static readonly (bool idle, int frame)[] Showcase =
        {
            (true, 0), (true, 0), (true, 1), (true, 0), (true, 0), (true, 1), (false, 1), (false, 0), (false, 2), (false, 0),
        };

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private PetShopBuilding _shop;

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
        private Text _bonusTitle;
        private Text _bonus;
        private Text _description;
        private Image _button;
        private Text _buttonText;
        private Text _note;
        private Sprite _paw;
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

        private IReadOnlyList<PetDefinition> Pets => _progress != null && _progress.PetCatalog != null ? _progress.PetCatalog.Pets : new PetDefinition[0];

        private PetDefinition SelectedPet => _selected < Pets.Count ? Pets[_selected] : null;

        private void Start()
        {
            var hud = GetComponent<InventoryHud>();
            _paw = hud != null ? hud.PetPaw : null;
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
            _selected = 0;
            _animTime = 0f;
            _openedFrame = Time.frameCount;
            _window.SetActive(true);
            if (_player != null) _player.Locked = true;
            Busy = true;
            Say("« Bienvenue ! Un compagnon pour tes parties de pêche ? »", Muted);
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
            int clamped = Mathf.Clamp(index, 0, Pets.Count);
            if (clamped != _selected) _animTime = 0f;
            _selected = clamped;
            Refresh();
        }

        /// <summary>Achète ou prend avec soi l'animal choisi ; la dernière ligne laisse l'animal à la maison.</summary>
        public void Choose()
        {
            PetCollection pets = _progress.Pets;
            PetDefinition pet = SelectedPet;
            if (pet == null)
            {
                pets.Equip(null);
                Say("« Ton compagnon t'attendra ici, bien au chaud. »", Muted);
            }
            else if (pets.Equipped == pet.Id)
            {
                Say($"« {pet.DisplayName} est déjà avec toi ! »", Muted);
            }
            else if (pets.Owns(pet.Id))
            {
                pets.Equip(pet.Id);
                Say($"« {pet.DisplayName} t'accompagne ! »", Good);
            }
            else
            {
                switch (pets.TryBuy(pet.Id, pet.Price, _progress.Wallet))
                {
                    case PetPurchase.Bought: Say($"« Prends-en bien soin ! {pet.DisplayName} te suit déjà. »", Good); break;
                    case PetPurchase.NotEnoughCoins: Say($"« Il te manque {pet.Price - _progress.Wallet.Coins} pièces. »", Bad); break;
                }
            }

            Refresh();
        }

        private void Say(string text, Color color)
        {
            _message.text = text;
            _message.color = color;
            Talk.Say(Talk.PetSeller, text);
        }

        private static bool Over(RectTransform rect, Vector2 screen) =>
            rect != null && rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, screen, null);

        /// <summary>
        /// Souris : survol d'une ligne ou du bouton mis en valeur, clic sur une ligne pour la choisir, sur le bouton pour
        /// acheter ou prendre, molette pour passer d'un animal à l'autre, clic à côté de la fenêtre pour sortir.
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

        private void AnimatePortrait()
        {
            PetDefinition pet = SelectedPet;
            if (pet == null) return;
            _animTime += Time.unscaledDeltaTime;
            (bool idle, int frame) = Showcase[(int)(_animTime / FrameSeconds) % Showcase.Length];
            Sprite[] frames = idle ? pet.Idle : pet.Down;
            Sprite sprite = frames != null && frame < frames.Length ? frames[frame] : null;
            _portrait.sprite = sprite != null ? sprite : pet.Portrait;
        }

        private void Refresh()
        {
            int count = Pets.Count + 1;
            if (_rows.Count != count) BuildRows(count);
            PetCollection owned = _progress.Pets;
            int coins = _progress.Wallet.Coins;
            _coins.text = $"Tes pièces : {coins}";

            LayoutRows(count);
            for (int i = 0; i < count; i++)
            {
                Row row = _rows[i];
                bool selected = i == _selected;
                row.Background.color = selected ? Gold : i == _hover ? RowHover : RowIdle;
                row.Name.color = selected ? Gold : Color.white;
                if (i >= Pets.Count)
                {
                    row.Icon.sprite = _paw;
                    row.Icon.enabled = _paw != null;
                    row.Icon.color = new Color(0.62f, 0.48f, 0.34f, 0.85f);
                    row.Name.text = "Aucun animal";
                    row.Price.text = owned.Equipped == null ? "Choisi" : "Gratuit";
                    row.Price.color = owned.Equipped == null ? Good : Muted;
                    continue;
                }

                PetDefinition pet = Pets[i];
                row.Icon.sprite = pet.Portrait;
                row.Icon.enabled = pet.Portrait != null;
                row.Icon.color = Color.white;
                row.Name.text = pet.DisplayName;
                if (owned.Equipped == pet.Id) SetText(row.Price, "Avec toi", Good);
                else if (owned.Owns(pet.Id)) SetText(row.Price, "À toi", Color.white);
                else SetText(row.Price, $"{pet.Price} pièces", coins >= pet.Price ? Gold : Bad);
            }

            RefreshDetail(owned, coins);
        }

        private void RefreshDetail(PetCollection owned, int coins)
        {
            PetDefinition pet = SelectedPet;
            bool active;
            if (pet == null)
            {
                _portrait.sprite = _paw;
                _portrait.enabled = _paw != null;
                _portrait.color = new Color(0.62f, 0.48f, 0.34f, 0.85f);
                UiFactory.Center(_portrait.rectTransform, new Vector2(120f, 90f), new Vector2(200f, 200f));
                _name.text = "Aucun animal";
                bool none = owned.Equipped == null;
                Badge(none ? "Choisi" : null, Good);
                _bonusTitle.enabled = false;
                _bonus.text = "Ton compagnon reste à la maison.";
                _description.text = string.Empty;
                _buttonText.text = none ? "Personne ne t'accompagne" : "Le laisser à la maison";
                _note.text = "Tu pourras reprendre ton compagnon ici à tout moment, gratuitement.";
                active = !none;
            }
            else
            {
                _portrait.enabled = true;
                _portrait.color = Color.white;
                UiFactory.Center(_portrait.rectTransform, new Vector2(120f, 72f), new Vector2(440f, 396f));
                if (_portrait.sprite == null || _animTime == 0f) _portrait.sprite = pet.Portrait;
                _name.text = pet.DisplayName;
                _bonusTitle.enabled = true;
                _bonus.text = pet.BonusText;
                _description.text = !string.IsNullOrEmpty(pet.MoveText) ? pet.MoveText : pet.Flies
                    ? "Vole à hauteur d'épaule et se pose près de toi quand tu pêches."
                    : "Te suit partout et s'assoit à côté de toi quand tu pêches.";
                _note.text = "Un seul compagnon à la fois : ceux que tu as déjà achetés t'attendent ici, tu peux les reprendre gratuitement.";
                if (owned.Equipped == pet.Id)
                {
                    Badge("Avec toi", Good);
                    _buttonText.text = "Avec toi en ce moment";
                    active = false;
                }
                else if (owned.Owns(pet.Id))
                {
                    Badge("À toi", Color.white);
                    _buttonText.text = "Prendre avec toi";
                    active = true;
                }
                else if (coins >= pet.Price)
                {
                    Badge("À vendre", Gold);
                    _buttonText.text = $"Acheter : {pet.Price} pièces";
                    active = true;
                }
                else
                {
                    Badge("Trop cher", Bad);
                    _buttonText.text = $"Il te manque {pet.Price - coins} pièces";
                    active = false;
                }
            }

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
            var canvasObject = new GameObject("Animalerie - Interface", typeof(Canvas), typeof(CanvasScaler));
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
            _prompt.text = $"{KeyNames.Of(Key.E, "E")} : parler à la vendeuse";
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -395f), new Vector2(1200f, 50f));
            _prompt.gameObject.SetActive(false);

            Image window = UiFactory.Sliced(root, "Fenêtre de l'animalerie", _skin != null ? _skin.Panel : null, _skin != null ? Color.white : new Color(0.08f, 0.12f, 0.19f));
            _window = window.gameObject;
            _windowRect = window.rectTransform;
            UiFactory.Center(_windowRect, Vector2.zero, new Vector2(1820f, 960f));
            UiFactory.TitlePlaque(_windowRect, _skin, "Animalerie", 30, new Vector2(0f, 480f), new Vector2(420f, 64f), out _);
            _coins = UiFactory.TitlePlaque(_windowRect, _skin, "Tes pièces : 0", 28, new Vector2(680f, 400f), new Vector2(340f, 60f), out _);
            _message = UiFactory.Label(_windowRect, "Message", 24, TextAnchor.MiddleLeft, Muted);
            UiFactory.Center(_message.rectTransform, new Vector2(-250f, 400f), new Vector2(1200f, 40f));

            // La liste, à gauche.
            Image list = UiFactory.Sliced(_windowRect, "Liste des animaux", _skin != null ? _skin.Slot : null, Color.white);
            UiFactory.Center(list.rectTransform, new Vector2(-540f, -30f), new Vector2(640f, ListHeight));
            _list = list.rectTransform;
            // La barre de défilement, quand tous les animaux ne tiennent pas à la fois.
            _scrollTrack = UiFactory.Sliced(_list, "Défilement", _skin != null ? _skin.Slot : null, new Color(0.30f, 0.24f, 0.18f, 0.6f));
            UiFactory.Center(_scrollTrack.rectTransform, new Vector2(302f, 0f), new Vector2(16f, ListHeight - 26f));
            _scrollThumb = UiFactory.Sliced(_scrollTrack.rectTransform, "Curseur", _skin != null ? _skin.Slot : null, Gold);

            // La fiche de l'animal choisi, à droite.
            Image detail = UiFactory.Sliced(_windowRect, "Fiche", _skin != null ? _skin.Slot : null, Color.white);
            UiFactory.Center(detail.rectTransform, new Vector2(335f, -30f), new Vector2(1050f, ListHeight));
            Image water = UiFactory.Sliced(_windowRect, "Fond", _skin != null ? _skin.WaterBackdrop : null, Color.white);
            UiFactory.Center(water.rectTransform, new Vector2(120f, 90f), new Vector2(520f, 450f));
            _portrait = UiFactory.Plain(_windowRect, "Portrait", Color.white);
            _portrait.preserveAspect = true;
            UiFactory.Center(_portrait.rectTransform, new Vector2(120f, 72f), new Vector2(440f, 396f));

            _name = UiFactory.Label(_windowRect, "Nom", 60, TextAnchor.MiddleLeft, Gold);
            UiFactory.Bold(_name);
            UiFactory.Center(_name.rectTransform, new Vector2(650f, 265f), new Vector2(460f, 90f));
            _badge = UiFactory.Sliced(_windowRect, "État", _skin != null ? _skin.Slot : null, Good);
            UiFactory.Center(_badge.rectTransform, new Vector2(537f, 185f), new Vector2(226f, 50f));
            _badgeText = UiFactory.Label(_badge.rectTransform, "Texte", 26, TextAnchor.MiddleCenter, Good);
            UiFactory.Bold(_badgeText);
            UiFactory.Stretch(_badgeText.rectTransform);
            _bonusTitle = UiFactory.Label(_windowRect, "Titre du bonus", 22, TextAnchor.MiddleLeft, Muted);
            _bonusTitle.text = "Bonus";
            UiFactory.Center(_bonusTitle.rectTransform, new Vector2(624f, 113f), new Vector2(400f, 34f));
            _bonus = UiFactory.Label(_windowRect, "Bonus", 28, TextAnchor.UpperLeft, Color.white);
            _bonus.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_bonus.rectTransform, new Vector2(624f, 20f), new Vector2(400f, 150f));
            _description = UiFactory.Label(_windowRect, "Description", 22, TextAnchor.UpperLeft, Muted);
            _description.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_description.rectTransform, new Vector2(624f, -120f), new Vector2(400f, 80f));

            _buttonText = UiFactory.TitlePlaque(_windowRect, _skin, string.Empty, 34, new Vector2(350f, -222f), new Vector2(820f, 84f), out RectTransform button);
            _button = button.GetComponent<Image>();
            _note = UiFactory.Label(_windowRect, "Note", 21, TextAnchor.MiddleCenter, Muted);
            _note.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_note.rectTransform, new Vector2(335f, -325f), new Vector2(950f, 70f));

            Text help = UiFactory.Label(_windowRect, "Aide", 22, TextAnchor.MiddleCenter, Muted);
            help.text = $"Haut / Bas, molette ou souris : choisir   •   {KeyNames.Of(Key.E, "E")}, Espace ou clic : acheter ou prendre avec toi   •   Échap : fermer";
            UiFactory.Center(help.rectTransform, new Vector2(0f, -440f), new Vector2(1600f, 30f));
            _window.SetActive(false);
        }
    }
}
