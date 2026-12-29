using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Sound;
using FishAndChill.Story;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// L'écran du défi « Plus gros ou plus petit ? » (<see cref="CardDuel"/>) : à gauche la carte connue, à droite une carte dont
    /// la taille est cachée. On répond ; la taille se dévoile et les deux bêtes s'affichent en bas à la même échelle, pendant que
    /// la vendeuse commente. Trois étoiles d'affilée : gagné. Haut / Bas ou souris pour choisir, Espace, E ou clic pour valider,
    /// Échap pour arrêter.
    /// </summary>
    public sealed class CardDuelMenu : MonoBehaviour
    {
        private const float CardScale = 6f;
        private const float DealSeconds = 1.05f;
        private const float SwapSeconds = 0.45f;
        private const float LookSeconds = 3.4f;     // le temps de comparer, puis la suite vient toute seule
        private const float SkipAfter = 0.9f;
        private const float LettersPerSecond = 45f;

        private static readonly Vector2 Left = new Vector2(-390f, 90f);
        private static readonly Vector2 Right = new Vector2(402f, 90f);
        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color Good = new Color(0.55f, 0.95f, 0.55f);
        private static readonly Color Bad = new Color(1f, 0.55f, 0.45f);
        private static readonly Color Muted = new Color(0.80f, 0.84f, 0.90f);
        private static readonly Color Hiding = new Color(0.63f, 0.17f, 0.11f);

        private static readonly string[] First = { "Allez, facile pour commencer.", "On s'échauffe...", "Voyons ce que tu vaux." };
        private static readonly string[] Second = { "Et celle-là ?", "Celle-ci est plus vicieuse...", "Prends ton temps." };
        private static readonly string[] Last = { "Plus qu'une...", "Attention, c'est la dernière !", "Je sens que tu trembles." };
        private static readonly string[] Again = { "Allez, on reprend.", "On recommence, sans rancune.", "Celle-là, tu vas l'avoir." };
        private static readonly string[] Praise = { "Pas mal !", "Bien vu !", "Hmm, tu as l'oeil.", "Bien joué !" };
        private static readonly string[] Tease = { "{0} cm ! Tu les regardes, au moins, tes poissons ?", "Eh non, {0} cm ! Et ça pêche tous les jours...", "Raté ! {0} cm. La mer est pleine de surprises.", "{0} cm ! Ma grand-mère l'aurait eue, celle-là." };

        [SerializeField] private UiSkin _skin;
        [SerializeField] private Sprite _starOn;
        [SerializeField] private Sprite _starOff;
        [SerializeField, Tooltip("Son portrait, à gauche des cartes.")] private Sprite _portrait;

        private enum Phase { Closed, Deal, Choose, Look, Swap }

        private readonly System.Random _random = new System.Random();
        private readonly Image[] _stars = new Image[CardDuel.Goal];
        private readonly Image[] _buttons = new Image[2];
        private readonly Text[] _answers = new Text[2];
        private readonly Image[] _beasts = new Image[2];
        private readonly Text[] _lengths = new Text[2];
        private IReadOnlyList<CardCatalog.Card> _pool;
        private GameObject _overlay;
        private CardView _known;
        private CardView _hidden;
        private Text _verdict;
        private Text _help;
        private Text _speech;
        private RectTransform _bubble;
        private GameObject _ruler;
        private SoundDirector _sound;
        private Phase _phase = Phase.Closed;
        private float _time;
        private float _spoken;
        private string _line = string.Empty;
        private int _selected;
        private bool _right;
        private bool _shown;
        private int _openedFrame;

        public bool IsOpen => _phase != Phase.Closed;

        /// <summary>Le défi a été gagné (à lire une fois l'écran refermé).</summary>
        public bool Won { get; private set; }

        /// <summary>La partie en cours (pour les tests).</summary>
        public CardDuel Duel { get; private set; }

        /// <summary>On attend la réponse du joueur (pour les tests).</summary>
        public bool Asking => _phase == Phase.Choose;

        public static float SizeOf(CardCatalog.Card card) => card.Species.SizeRangeCm.y;

        public void Open(CardCatalog catalog, IReadOnlyList<CardCatalog.Card> pool)
        {
            if (_overlay == null) BuildUi(catalog);
            _pool = pool;
            var sizes = new List<float>();
            foreach (CardCatalog.Card card in pool) sizes.Add(SizeOf(card));
            Duel = new CardDuel(sizes, _random);
            Won = false;
            _openedFrame = Time.frameCount;
            _overlay.SetActive(true);
            _known.Root.gameObject.SetActive(true);
            ShowKnown();
            RefreshStars();
            Say(Pick(First));
            Deal();
        }

        /// <summary>Répond (public pour les tests).</summary>
        public void Choose(bool bigger)
        {
            if (_phase != Phase.Choose) return;
            _right = Duel.Answer(bigger);
            CardCatalog.Card card = _pool[Duel.Hidden];
            _hidden.SetSecondLine(SizeText(card));
            _verdict.text = _right ? "Gagné !" : "Raté !";
            _verdict.color = _right ? Good : Bad;
            Play(_right ? SoundId.Catch : SoundId.QteMiss);
            RefreshStars();
            Say(_right ? Duel.Won ? "Trois ! Chapeau, l'artiste !" : Pick(Praise) : string.Format(Pick(Tease), Mathf.RoundToInt(SizeOf(card))));
            FillRuler();
            Enter(Phase.Look);
        }

        /// <summary>Passe à la suite sans attendre (public pour les tests).</summary>
        public void Continue()
        {
            if (_phase != Phase.Look) return;
            if (Duel.Won)
            {
                Won = true;
                CloseNow();
                return;
            }

            Enter(Phase.Swap);
        }

        /// <summary>Arrête le défi : on pourra le relever plus tard.</summary>
        public void Quit()
        {
            if (Duel != null && Duel.Won) Won = true;
            CloseNow();
        }

        private void CloseNow()
        {
            _phase = Phase.Closed;
            _overlay.SetActive(false);
        }

        private void Update()
        {
            if (!IsOpen) return;
            float dt = Time.unscaledDeltaTime;
            _time += dt;
            _spoken += dt;
            Speak();
            Animate();
            if (Time.frameCount != _openedFrame && IsOpen) HandleInput();
        }

        private void HandleInput()
        {
            if (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame())
            {
                Quit();
                return;
            }

            Mouse mouse = Mouse.current;
            bool clicked = mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool confirm = PauseInput.ConfirmPressedThisFrame() || InteractInput.PressedThisFrame();
            if (_phase == Phase.Look)
            {
                if (_time > SkipAfter && (clicked || confirm)) Continue();
                return;
            }

            if (_phase != Phase.Choose) return;
            if (mouse != null && (clicked || mouse.delta.ReadValue().sqrMagnitude > 0f))
            {
                for (int i = 0; i < _buttons.Length; i++)
                {
                    if (!RectTransformUtility.RectangleContainsScreenPoint(_buttons[i].rectTransform, mouse.position.ReadValue(), null)) continue;
                    Select(i);
                    if (!clicked) continue;
                    Choose(i == 0);
                    return;
                }
            }

            (int dx, int dy) = IndexInput.NavigationThisFrame();
            if (dy != 0 || dx != 0) Select(1 - _selected);
            else if (confirm) Choose(_selected == 0);
        }

        private void Select(int index)
        {
            if (index != _selected) Play(SoundId.MenuMove);
            _selected = index;
            for (int i = 0; i < _buttons.Length; i++)
            {
                bool on = i == _selected;
                _buttons[i].sprite = _skin == null ? null : on ? _skin.Plaque : _skin.Slot;
                _answers[i].color = on ? UiSkin.PlaqueText : Color.white;
            }
        }

        // ---------- Le déroulé ----------

        private void Enter(Phase phase)
        {
            _phase = phase;
            _time = 0f;
            bool choose = phase == Phase.Choose, look = phase == Phase.Look;
            foreach (Image button in _buttons) button.gameObject.SetActive(choose);
            _verdict.gameObject.SetActive(look);
            _ruler.SetActive(look);
            _help.enabled = choose;
        }

        private void Deal()
        {
            _hidden.ShowBack();
            _hidden.Root.gameObject.SetActive(true);
            _hidden.Root.SetAsLastSibling();
            _shown = false;
            Play(SoundId.CardDeal);
            Enter(Phase.Deal);
            Animate();
        }

        private void ShowKnown()
        {
            CardCatalog.Card card = _pool[Duel.Known];
            _known.ShowFace(card, false);
            _known.SetSecondLine(SizeText(card));
            _known.Root.anchoredPosition = Left;
            _known.Root.localScale = Vector3.one;
        }

        private static string SizeText(CardCatalog.Card card) => $"Jusqu'à {Mathf.RoundToInt(SizeOf(card))} cm";

        private void Animate()
        {
            switch (_phase)
            {
                case Phase.Deal:
                {
                    // Elle glisse depuis la droite, de dos, puis se retourne : on voit la bête, pas sa taille.
                    float slide = Mathf.Clamp01(_time / 0.5f), flip = Mathf.Clamp01((_time - 0.55f) / 0.5f);
                    float eased = slide * (2f - slide);
                    _hidden.Root.anchoredPosition = Vector2.Lerp(Right + new Vector2(900f, 0f), Right, eased);
                    _hidden.Root.localScale = new Vector3(Mathf.Max(0.03f, Mathf.Abs(Mathf.Cos(flip * Mathf.PI))), 1f, 1f);
                    if (flip >= 0.5f && !_shown)
                    {
                        _shown = true;
                        _hidden.ShowFace(_pool[Duel.Hidden], false);
                        _hidden.SetSecondLine("Taille : ?", Hiding);
                        Play(SoundId.CardFlip);
                    }

                    if (_time < DealSeconds) break;
                    _hidden.Root.localScale = Vector3.one;
                    Select(_selected);
                    Enter(Phase.Choose);
                    break;
                }
                case Phase.Look:
                {
                    float shake = _right ? 0f : Mathf.Sin(_time * 50f) * 9f * Mathf.Max(0f, 1f - _time * 2f);
                    _hidden.Root.anchoredPosition = Right + new Vector2(shake, 0f);
                    _verdict.rectTransform.anchoredPosition = new Vector2(6f, 84f + Mathf.Sin(_time * 6f) * 6f);
                    float grow = Mathf.Clamp01((_time - 0.15f) / 0.6f);
                    grow *= 2f - grow;
                    foreach (Image beast in _beasts) beast.rectTransform.localScale = Vector3.one * grow;
                    foreach (Text length in _lengths) length.enabled = grow > 0.9f;
                    float pulse = 1f + 0.6f * Mathf.Max(0f, 1f - _time * 2f);
                    if (_right) _stars[Duel.Streak - 1].rectTransform.localScale = Vector3.one * pulse;
                    if (_time > LookSeconds) Continue();
                    break;
                }
                case Phase.Swap:
                {
                    // La carte découverte prend la place de l'ancienne, qui rapetisse.
                    float k = Mathf.Clamp01(_time / SwapSeconds);
                    float eased = k * k * (3f - 2f * k);
                    _known.Root.localScale = Vector3.one * (1f - eased);
                    _hidden.Root.anchoredPosition = Vector2.Lerp(Right, Left, eased);
                    if (k < 1f) break;
                    (_known, _hidden) = (_hidden, _known);
                    Duel.Next();
                    ShowKnown();
                    Say(Pick(Duel.Streak == 0 ? Again : Duel.Streak == 1 ? Second : Last));
                    Deal();
                    break;
                }
            }
        }

        private void RefreshStars()
        {
            for (int i = 0; i < _stars.Length; i++)
            {
                _stars[i].sprite = i < Duel.Streak ? _starOn : _starOff;
                _stars[i].rectTransform.localScale = Vector3.one;
            }
        }

        /// <summary>Les deux bêtes à la même échelle : la plus grande remplit sa place, l'autre suit.</summary>
        private void FillRuler()
        {
            CardCatalog.Card[] cards = { _pool[Duel.Known], _pool[Duel.Hidden] };
            var units = new Vector2[2];   // l'image de chacune, en centimètres
            float scale = float.MaxValue;
            for (int i = 0; i < 2; i++)
            {
                Rect rect = cards[i].Art.rect;
                units[i] = rect.size * (SizeOf(cards[i]) / Mathf.Max(rect.width, rect.height));
                scale = Mathf.Min(scale, 450f / units[i].x, 112f / units[i].y);
            }

            bool firstBigger = SizeOf(cards[0]) > SizeOf(cards[1]);
            for (int i = 0; i < 2; i++)
            {
                _beasts[i].sprite = cards[i].Art;
                _beasts[i].rectTransform.sizeDelta = Vector2.Max(units[i] * scale, new Vector2(3f, 3f));
                _beasts[i].rectTransform.localScale = Vector3.zero;
                _lengths[i].text = $"{Mathf.RoundToInt(SizeOf(cards[i]))} cm";
                _lengths[i].color = firstBigger == (i == 0) ? Gold : Color.white;
                _lengths[i].enabled = false;
            }
        }

        // ---------- La vendeuse ----------

        private string Pick(string[] lines) => lines[_random.Next(lines.Length)];

        private void Say(string line)
        {
            _line = line;
            _spoken = 0f;
            _speech.text = line;
            _bubble.sizeDelta = new Vector2(_bubble.sizeDelta.x, _speech.preferredHeight + 44f);
            Speak();
            Talk.Say(Talk.CardSeller, line);
        }

        private void Speak()
        {
            int count = Mathf.Min(_line.Length, Mathf.FloorToInt(_spoken * LettersPerSecond));
            string shown = _line.Substring(0, count);
            if (_speech.text.Length != count) _speech.text = shown;
        }

        private void Play(SoundId id)
        {
            if (_sound != null) _sound.Play(id);
        }

        // ---------- L'écran ----------

        private void BuildUi(CardCatalog catalog)
        {
            UiFactory.UseSkin(_skin);
            _sound = FindAnyObjectByType<SoundDirector>();
            var canvasObject = new GameObject("Défi des cartes - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 13;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Image shade = UiFactory.Plain(canvasObject.GetComponent<RectTransform>(), "Ombre", new Color(0.02f, 0.04f, 0.08f, 0.76f));
            _overlay = shade.gameObject;
            RectTransform root = shade.rectTransform;
            UiFactory.Stretch(root);

            UiFactory.TitlePlaque(root, _skin, "Plus gros ou plus petit ?", 42, new Vector2(0f, 468f), new Vector2(740f, 84f), out _);
            for (int i = 0; i < _stars.Length; i++)
            {
                _stars[i] = UiFactory.Plain(root, "Étoile", Color.white);
                UiFactory.Center(_stars[i].rectTransform, new Vector2(716f + 82f * i, 385f), new Vector2(72f, 72f));
            }

            Image frame = UiFactory.Sliced(root, "Portrait", _skin != null ? _skin.Panel : null, Color.white);
            UiFactory.Center(frame.rectTransform, new Vector2(-792f, 292f), new Vector2(228f, 228f));
            Image face = UiFactory.Plain(frame.rectTransform, "Vendeuse", Color.white);
            face.sprite = _portrait;
            face.preserveAspect = true;
            UiFactory.Center(face.rectTransform, Vector2.zero, new Vector2(180f, 180f));
            Image bubble = UiFactory.Sliced(root, "Paroles", _skin != null ? _skin.Panel : null, Color.white);
            _bubble = bubble.rectTransform;
            var middle = new Vector2(0.5f, 0.5f);
            UiFactory.Place(_bubble, middle, middle, new Vector2(0.5f, 1f), new Vector2(-792f, 162f), new Vector2(294f, 120f));
            _speech = UiFactory.Label(_bubble, "Texte", 28, TextAnchor.UpperLeft, Color.white);
            _speech.horizontalOverflow = HorizontalWrapMode.Wrap;
            _speech.verticalOverflow = VerticalWrapMode.Overflow;
            UiFactory.Stretch(_speech.rectTransform, 22f);

            var table = new GameObject("Cartes", typeof(RectTransform)).GetComponent<RectTransform>();
            table.SetParent(root, false);
            UiFactory.Stretch(table);
            _known = new CardView(table, "Carte connue", catalog, CardScale);
            _hidden = new CardView(table, "Carte à deviner", catalog, CardScale);

            string[] texts = { "Plus gros", "Plus petit" };
            for (int i = 0; i < _buttons.Length; i++)
            {
                _buttons[i] = UiFactory.Sliced(root, texts[i], _skin != null ? _skin.Slot : null, Color.white);
                UiFactory.Center(_buttons[i].rectTransform, new Vector2(6f, 146f - 112f * i), new Vector2(324f, 94f));
                _answers[i] = UiFactory.Label(_buttons[i].rectTransform, "Texte", 42, TextAnchor.MiddleCenter, Color.white, shadow: false);
                UiFactory.Bold(_answers[i]);
                _answers[i].text = texts[i];
                UiFactory.Stretch(_answers[i].rectTransform);
            }

            _verdict = UiFactory.Label(root, "Verdict", 66, TextAnchor.MiddleCenter, Good);
            UiFactory.Bold(_verdict);
            UiFactory.Center(_verdict.rectTransform, new Vector2(6f, 84f), new Vector2(360f, 100f));
            _help = UiFactory.Label(root, "Aide", 28, TextAnchor.MiddleCenter, Muted);
            _help.text = "Haut / Bas : choisir   •   Espace : valider   •   Échap : arrêter";
            UiFactory.Center(_help.rectTransform, new Vector2(0f, -290f), new Vector2(1400f, 44f));

            Image ruler = UiFactory.Sliced(root, "Même échelle", _skin != null ? _skin.Panel : null, Color.white);
            _ruler = ruler.gameObject;
            UiFactory.Center(ruler.rectTransform, new Vector2(0f, -375f), new Vector2(1090f, 250f));
            Text title = UiFactory.Label(ruler.rectTransform, "Titre", 28, TextAnchor.MiddleCenter, Muted);
            title.text = "À la même échelle";
            UiFactory.Center(title.rectTransform, new Vector2(0f, 92f), new Vector2(700f, 40f));
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -265f : 265f;
                _beasts[i] = UiFactory.Plain(ruler.rectTransform, "Bête", Color.white);
                UiFactory.Center(_beasts[i].rectTransform, new Vector2(x, 10f), Vector2.one);
                _lengths[i] = UiFactory.Label(ruler.rectTransform, "Taille", 32, TextAnchor.MiddleCenter, Color.white);
                UiFactory.Center(_lengths[i].rectTransform, new Vector2(x, -86f), new Vector2(400f, 44f));
            }

            _overlay.SetActive(false);
        }
    }
}
