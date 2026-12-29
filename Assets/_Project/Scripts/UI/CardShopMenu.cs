using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Le magasin de cartes : devant le comptoir, « E : acheter un booster (25 pièces) ». L'achat range aussitôt les
    /// trois cartes dans l'album (rien n'est perdu si l'on ferme), puis l'ouverture se joue à l'écran :
    /// le booster arrive et se balance ; clic ou Espace le déchire (il tremble, le haut s'envole, éclair blanc) ; trois
    /// cartes face cachée en sortent et se posent ; un clic sur une carte (ou Espace pour la suivante) la retourne, avec
    /// un halo de la couleur de sa rareté, des étincelles à partir de Rare, un éclair rouge pour une légende, et
    /// « Nouvelle ! » ou « Brillante ! » au-dessus. Une fois les trois retournées : clic ou Espace range les cartes,
    /// E en ouvre un autre. Échap retourne tout d'un coup, puis ferme.
    /// </summary>
    public sealed class CardShopMenu : MonoBehaviour
    {
        private const float CardScale = 5f;
        private const float CardSpacing = 440f;
        private const float BoosterScale = 6f;

        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color Muted = new Color(0.80f, 0.84f, 0.90f);
        private static readonly Color Bad = new Color(1f, 0.55f, 0.45f);
        private static readonly Color Good = new Color(0.55f, 0.95f, 0.55f);
        private static readonly Color LegendRed = new Color(0.95f, 0.25f, 0.20f);

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private CardShopBuilding _shop;

        private enum Phase { Closed, Choose, Appear, Waiting, Tear, Deal, Reveal, Done, Leave }

        private sealed class Offer
        {
            public RectTransform Root;
            public Image Glow;
            public Image Pack;
            public Text Name;
            public Text Price;
            public Text Odds;
        }

        private sealed class Slot
        {
            public CardView View;
            public Image Glow;
            public Text Badge;
            public CardCatalog.Card Card;
            public bool Shiny;
            public bool IsNew;
            public bool Revealed;
            public float FlipTime = -1f;   // < 0 : pas en train de se retourner
            public float RevealedAt;
            public bool Hover;
        }

        private sealed class Spark
        {
            public Image Image;
            public Vector2 From;
            public Vector2 Velocity;
            public float Age;
            public float Life;
        }

        private readonly System.Random _random = new System.Random();
        private readonly List<Slot> _slots = new List<Slot>();
        private readonly List<Spark> _sparks = new List<Spark>();
        private readonly List<Offer> _offers = new List<Offer>();
        private GameObject _chooser;
        private int _choice;
        private int _kind;
        private bool _gift;
        private Text _prompt;
        private Text _say;
        private float _sayTimer;
        private RectTransform _root;
        private GameObject _overlay;
        private Image _shade;
        private Image _flash;
        private Image _halo;
        private Image _boosterBody;
        private Image _boosterTop;
        private Text _help;
        private Text _title;
        private Phase _phase = Phase.Closed;
        private float _time;
        private int _openedFrame = -1;
        private Color _flashColor = Color.white;
        private float _flashTime = 10f;

        /// <summary>L'ouverture est à l'écran, ou le joueur est devant le comptoir (E y est réservé).</summary>
        public static bool Busy { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Busy = false;

        public bool IsOpen => _phase != Phase.Closed;

        /// <summary>Le booster est déchiré, les cartes sont posées, une carte se retourne (pour le son).</summary>
        public event System.Action PackTorn;
        public event System.Action CardsDealt;
        public event System.Action CardFlipped;

        private CardCatalog Catalog => _progress != null ? _progress.CardCatalog : null;

        private void Start() => BuildUi();

        private void OnDisable() => Busy = false;

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (_sayTimer > 0f)
            {
                _sayTimer -= dt;
                if (_sayTimer <= 0f) _say.gameObject.SetActive(false);
            }

            if (IsOpen)
            {
                Busy = true;
                _prompt.gameObject.SetActive(false);
                Animate(dt);
                if (Time.frameCount != _openedFrame) HandleInput();
                return;
            }

            bool atCounter = AtCounter();
            Busy = atCounter;
            _prompt.gameObject.SetActive(atCounter);
            if (atCounter && InteractInput.PressedThisFrame()) OpenChooser();
        }

        private bool AtCounter()
        {
            if (_shop == null || _player == null || _player.Locked || !_shop.IsPlayerInside || Story.IslandVisit.Challenged) return false;
            Vector2 front = _shop.CounterSpot + Vector2.down * 0.5f;
            return Vector2.Distance(_player.transform.position, front) < 1.4f;
        }

        private void Say(string text, Color color)
        {
            _say.text = text;
            Talk.Say(Talk.CardSeller, text);
            _say.color = color;
            _say.gameObject.SetActive(true);
            _sayTimer = 3f;
            _say.transform.SetAsLastSibling();
        }

        /// <summary>Achète un booster et lance son ouverture (public pour les tests) ; faux s'il manque des pièces.</summary>
        public bool Buy() => Buy(0);

        /// <summary>Ouvre la vitrine des trois boosters (public pour les tests).</summary>
        public void OpenChooser()
        {
            _progress.EnsureCreated();
            if (Catalog == null || Catalog.Cards.Count == 0) return;
            _overlay.SetActive(true);
            _chooser.SetActive(true);
            _boosterBody.gameObject.SetActive(false);
            _boosterTop.gameObject.SetActive(false);
            _halo.gameObject.SetActive(false);
            foreach (Slot slot in _slots)
            {
                slot.View.Root.gameObject.SetActive(false);
                slot.Glow.gameObject.SetActive(false);
                slot.Badge.gameObject.SetActive(false);
            }

            _shade.color = new Color(0.02f, 0.03f, 0.08f, 0.78f);
            _flash.color = Color.clear;
            _title.text = "Quel booster ?";
            if (_player != null) _player.Locked = true;
            _openedFrame = Time.frameCount;
            Busy = true;
            Enter(Phase.Choose);
            SelectOffer(_choice);
        }

        private static string Percent(double chance)
        {
            double value = chance * 100.0;
            string text = value >= 10.0 || value == System.Math.Floor(value) ? value.ToString("0") : value.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
            return $"{text} %";
        }

        private void SelectOffer(int index)
        {
            _choice = Mathf.Clamp(index, 0, _offers.Count - 1);
            int coins = _progress.Wallet.Coins;
            for (int i = 0; i < _offers.Count; i++)
            {
                Offer offer = _offers[i];
                bool selected = i == _choice;
                CardRules.Booster booster = CardRules.BoosterAt(i);
                offer.Glow.gameObject.SetActive(selected);
                offer.Name.color = selected ? Gold : Color.white;
                offer.Price.color = coins >= booster.Price ? Gold : Bad;
                offer.Pack.color = selected ? Color.white : new Color(0.75f, 0.75f, 0.8f);
            }
        }

        /// <summary>Achète un booster de la sorte donnée (0 lagon, 1 profondeurs, 2 abysses) et lance son ouverture ; faux s'il manque des pièces.</summary>
        public bool Buy(int kind)
        {
            _progress.EnsureCreated();
            CardCatalog catalog = Catalog;
            if (catalog == null || catalog.Cards.Count == 0) return false;
            CardRules.Booster booster = CardRules.BoosterAt(kind);
            if (!_progress.Wallet.TrySpend(booster.Price))
            {
                Say($"« Il te manque {booster.Price - _progress.Wallet.Coins} pièces pour ce booster. »", Bad);
                return false;
            }

            Open(kind, false);
            return true;
        }

        /// <summary>Le booster offert par la vendeuse après son défi : même ouverture, sans rien payer ni racheter.</summary>
        public void OpenGift(int kind)
        {
            _progress.EnsureCreated();
            if (Catalog == null || Catalog.Cards.Count == 0) return;
            Open(kind, true);
        }

        private void Open(int kind, bool gift)
        {
            CardCatalog catalog = Catalog;
            CardRules.Booster booster = CardRules.BoosterAt(kind);
            _kind = kind;
            _gift = gift;
            // Les cartes sont tirées et rangées tout de suite : fermer l'ouverture ne fait rien perdre.
            foreach (Slot slot in _slots)
            {
                slot.Card = catalog.Draw(_random, booster);
                slot.Shiny = CardRules.RollShiny(_random.NextDouble(), booster);
                slot.IsNew = _progress.Cards.Add(slot.Card.Id, slot.Shiny);
                slot.Revealed = false;
                slot.FlipTime = -1f;
                slot.Hover = false;
                slot.View.ShowBack();
                slot.View.Root.gameObject.SetActive(false);
                slot.Glow.gameObject.SetActive(false);
                slot.Badge.gameObject.SetActive(false);
            }

            _overlay.SetActive(true);
            _boosterBody.gameObject.SetActive(true);
            _boosterTop.gameObject.SetActive(true);
            _halo.gameObject.SetActive(true);
            _boosterTop.rectTransform.anchoredPosition = Vector2.zero;
            _boosterTop.rectTransform.localRotation = Quaternion.identity;
            _boosterTop.color = Color.white;
            _boosterBody.color = Color.white;
            _title.text = gift ? booster.Name + " : offert" : booster.Name;
            _boosterBody.sprite = _boosterTop.sprite = catalog.Booster(kind);
            _chooser.SetActive(false);
            if (_player != null) _player.Locked = true;
            _openedFrame = Time.frameCount;
            Busy = true;
            Enter(Phase.Appear);
        }

        private void Enter(Phase phase)
        {
            _phase = phase;
            _time = 0f;
            if (phase == Phase.Tear) PackTorn?.Invoke();
            else if (phase == Phase.Deal) CardsDealt?.Invoke();
            switch (phase)
            {
                case Phase.Choose: _help.text = $"Gauche / Droite ou souris : choisir   •   {KeyNames.Of(Key.E, "E")}, Espace ou clic : acheter   •   Échap : sortir"; break;
                case Phase.Waiting: _help.text = "Clic ou Espace : ouvrir le booster"; break;
                case Phase.Reveal: _help.text = "Clic sur une carte : la retourner   •   Espace : la suivante   •   Échap : tout retourner"; break;
                case Phase.Done:
                    _help.text = _gift ? "Clic ou Espace : ranger les cartes dans l'album" : $"Clic ou Espace : ranger les cartes dans l'album   •   {KeyNames.Of(Key.E, "E")} : un autre ({CardRules.BoosterAt(_kind).Price} pièces)";
                    break;
                default: _help.text = string.Empty; break;
            }
        }

        private static bool Clicked() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        private static bool Over(RectTransform rect, Vector2 screen) =>
            rect != null && rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, screen, null);

        private void HandleInput()
        {
            bool escape = PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame();
            bool confirm = PauseInput.ConfirmPressedThisFrame() || Clicked();
            switch (_phase)
            {
                case Phase.Choose:
                {
                    if (escape)
                    {
                        CloseNow();
                        break;
                    }

                    (int dx, _) = IndexInput.NavigationThisFrame();
                    if (dx != 0) SelectOffer(_choice + dx);
                    Vector2 at = Mouse.current != null ? Mouse.current.position.ReadValue() : new Vector2(-1f, -1f);
                    int hover = -1;
                    for (int i = 0; i < _offers.Count; i++)
                    {
                        if (Over(_offers[i].Root, at)) hover = i;
                    }

                    if (hover >= 0 && hover != _choice && Mouse.current != null && Mouse.current.delta.ReadValue() != Vector2.zero) SelectOffer(hover);
                    if ((Clicked() && hover >= 0) || PauseInput.ConfirmPressedThisFrame() || InteractInput.PressedThisFrame())
                    {
                        if (hover >= 0 && Clicked()) SelectOffer(hover);
                        Buy(_choice);
                    }
                    else if (Clicked())
                    {
                        CloseNow();
                    }

                    break;
                }
                case Phase.Waiting:
                    if (confirm) Enter(Phase.Tear);
                    else if (escape) RevealAllNow();
                    break;
                case Phase.Appear:
                case Phase.Tear:
                case Phase.Deal:
                    if (escape) RevealAllNow();
                    break;
                case Phase.Reveal:
                    if (escape)
                    {
                        RevealAllNow();
                        break;
                    }

                    Vector2 mouse = Mouse.current != null ? Mouse.current.position.ReadValue() : new Vector2(-1f, -1f);
                    foreach (Slot slot in _slots) slot.Hover = !slot.Revealed && slot.FlipTime < 0f && Over(slot.View.Root, mouse);
                    if (Clicked())
                    {
                        foreach (Slot slot in _slots)
                        {
                            if (slot.Hover) Flip(slot);
                        }
                    }
                    else if (PauseInput.ConfirmPressedThisFrame() || InteractInput.PressedThisFrame())
                    {
                        foreach (Slot slot in _slots)
                        {
                            if (!slot.Revealed && slot.FlipTime < 0f)
                            {
                                Flip(slot);
                                break;
                            }
                        }
                    }

                    break;
                case Phase.Done:
                    if (InteractInput.PressedThisFrame() && !_gift)
                    {
                        CloseNow();
                        Buy(_kind);
                    }
                    else if (confirm || escape || InteractInput.PressedThisFrame())
                    {
                        Enter(Phase.Leave);
                    }

                    break;
            }
        }

        private void Flip(Slot slot)
        {
            if (slot.Revealed || slot.FlipTime >= 0f) return;
            slot.FlipTime = 0f;
            CardFlipped?.Invoke();
            slot.Hover = false;
        }

        /// <summary>Échap : saute l'animation, toutes les cartes face visible.</summary>
        private void RevealAllNow()
        {
            foreach (Slot slot in _slots)
            {
                if (slot.Revealed) continue;
                CardFlipped?.Invoke();
                break;
            }

            _boosterBody.gameObject.SetActive(false);
            _boosterTop.gameObject.SetActive(false);
            _halo.gameObject.SetActive(false);
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slot = _slots[i];
                slot.View.Root.gameObject.SetActive(true);
                slot.View.Root.anchoredPosition = SlotPosition(i);
                slot.View.Root.localRotation = Quaternion.identity;
                slot.View.Root.localScale = Vector3.one;
                if (!slot.Revealed) ShowRevealed(slot, burst: false);
            }

            Enter(Phase.Done);
        }

        private static Vector2 SlotPosition(int i) => new Vector2((i - 1) * CardSpacing, -10f);

        private void ShowRevealed(Slot slot, bool burst)
        {
            slot.Revealed = true;
            slot.FlipTime = -1f;
            slot.RevealedAt = Time.unscaledTime;
            slot.View.ShowFace(slot.Card, slot.Shiny);
            slot.View.Root.localScale = Vector3.one;
            Color glow = slot.Card.Rarity.DisplayColor();
            slot.Glow.color = new Color(glow.r, glow.g, glow.b, 0f);
            slot.Glow.gameObject.SetActive(true);
            string badge = slot.Shiny ? (slot.IsNew ? "Nouvelle et brillante !" : "Brillante !") : slot.IsNew ? "Nouvelle !" : null;
            slot.Badge.gameObject.SetActive(badge != null);
            if (badge != null)
            {
                slot.Badge.text = badge;
                slot.Badge.color = slot.Shiny ? new Color(0.80f, 0.95f, 1f) : Good;
            }

            if (!burst) return;
            int rank = (int)slot.Card.Rarity;
            if (rank >= (int)CardRarity.Rare || slot.Shiny) Burst(slot.View.Root.anchoredPosition, glow, 8 + rank * 5);
            if (slot.Card.Rarity == CardRarity.Legend) Flash(LegendRed);
            else if (rank >= (int)CardRarity.Legendary) Flash(new Color(1f, 0.92f, 0.60f));
        }

        private void Flash(Color color)
        {
            _flashColor = color;
            _flashTime = 0f;
        }

        private void Burst(Vector2 at, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Image image = UiFactory.Plain(_root, "Étincelle", Color.Lerp(color, Color.white, 0.4f));
                float size = Random.Range(8f, 16f);
                UiFactory.Center(image.rectTransform, at, new Vector2(size, size));
                image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float speed = Random.Range(380f, 900f);
                _sparks.Add(new Spark
                {
                    Image = image,
                    From = at,
                    Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed,
                    Life = Random.Range(0.55f, 0.95f),
                });
            }
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        private static float EaseOut(float t) => 1f - (1f - t) * (1f - t) * (1f - t);

        private void Animate(float dt)
        {
            _time += dt;
            RectTransform body = _boosterBody.rectTransform;
            RectTransform top = _boosterTop.rectTransform;
            switch (_phase)
            {
                case Phase.Choose:
                {
                    // Le booster choisi flotte et grossit un peu, les autres restent posés.
                    for (int i = 0; i < _offers.Count; i++)
                    {
                        bool selected = i == _choice;
                        RectTransform pack = _offers[i].Pack.rectTransform;
                        float target = selected ? 1.08f : 0.94f;
                        pack.localScale = Vector3.Lerp(pack.localScale, Vector3.one * target, dt * 12f);
                        pack.anchoredPosition = new Vector2(0f, 60f + (selected ? Mathf.Sin(_time * 3f) * 8f : 0f));
                        pack.localRotation = Quaternion.Euler(0f, 0f, selected ? Mathf.Sin(_time * 2.2f) * 3f : 0f);
                        _offers[i].Glow.color = new Color(1f, 0.86f, 0.45f, 0.35f + Mathf.Sin(_time * 2.4f) * 0.1f);
                    }

                    break;
                }
                case Phase.Appear:
                {
                    float t = Mathf.Clamp01(_time / 0.55f);
                    _shade.color = new Color(0.02f, 0.03f, 0.08f, 0.78f * t);
                    float s = Mathf.Max(0.05f, EaseOutBack(t));
                    body.localScale = top.localScale = Vector3.one * s;
                    body.localRotation = top.localRotation = Quaternion.Euler(0f, 0f, (1f - t) * -25f);
                    _halo.color = new Color(1f, 0.86f, 0.45f, 0.35f * t);
                    if (t >= 1f) Enter(Phase.Waiting);
                    break;
                }
                case Phase.Waiting:
                {
                    // Le booster se balance doucement, son halo respire.
                    float sway = Mathf.Sin(_time * 2.2f) * 4f;
                    float bob = Mathf.Sin(_time * 3.1f) * 10f;
                    body.localRotation = top.localRotation = Quaternion.Euler(0f, 0f, sway);
                    body.anchoredPosition = top.anchoredPosition = new Vector2(0f, bob);
                    body.localScale = top.localScale = Vector3.one * (1f + Mathf.Sin(_time * 3.1f) * 0.015f);
                    _halo.color = new Color(1f, 0.86f, 0.45f, 0.28f + Mathf.Sin(_time * 2.4f) * 0.1f);
                    _halo.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(_time * 2.4f) * 0.05f);
                    break;
                }
                case Phase.Tear:
                {
                    // Il tremble de plus en plus, puis le haut s'arrache et s'envole ; le sachet tombe et s'efface.
                    const float shake = 0.4f;
                    if (_time < shake)
                    {
                        float k = _time / shake;
                        Vector2 jitter = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * (4f + 14f * k);
                        body.anchoredPosition = top.anchoredPosition = jitter;
                        body.localRotation = top.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-3f, 3f) * k);
                    }
                    else
                    {
                        if (_flashTime > 1f && _time - dt < shake) Flash(Color.white);
                        float k = Mathf.Clamp01((_time - shake) / 0.45f);
                        top.anchoredPosition = new Vector2(260f * k, 40f + 520f * EaseOut(k));
                        top.localRotation = Quaternion.Euler(0f, 0f, -110f * k);
                        _boosterTop.color = new Color(1f, 1f, 1f, 1f - k);
                        body.anchoredPosition = new Vector2(0f, -360f * k * k);
                        body.localRotation = Quaternion.identity;
                        _boosterBody.color = new Color(1f, 1f, 1f, 1f - k);
                        _halo.color = new Color(1f, 0.86f, 0.45f, 0.3f * (1f - k));
                        if (k >= 1f)
                        {
                            _boosterBody.gameObject.SetActive(false);
                            _boosterTop.gameObject.SetActive(false);
                            _halo.gameObject.SetActive(false);
                            foreach (Slot slot in _slots)
                            {
                                slot.View.Root.gameObject.SetActive(true);
                                slot.View.Root.anchoredPosition = new Vector2(0f, -40f);
                                slot.View.Root.localScale = Vector3.one * 0.5f;
                            }

                            Enter(Phase.Deal);
                        }
                    }

                    break;
                }
                case Phase.Deal:
                {
                    // Les trois cartes jaillissent du sachet et se posent côte à côte (l'une après l'autre).
                    bool all = true;
                    for (int i = 0; i < _slots.Count; i++)
                    {
                        float k = Mathf.Clamp01((_time - i * 0.12f) / 0.5f);
                        if (k < 1f) all = false;
                        float e = EaseOutBack(k);
                        RectTransform card = _slots[i].View.Root;
                        Vector2 target = SlotPosition(i);
                        card.anchoredPosition = Vector2.LerpUnclamped(new Vector2(0f, -40f), target, e) + new Vector2(0f, Mathf.Sin(k * Mathf.PI) * 120f);
                        card.localRotation = Quaternion.Euler(0f, 0f, (1f - k) * (i - 1) * 30f);
                        card.localScale = Vector3.one * Mathf.LerpUnclamped(0.5f, 1f, e);
                    }

                    if (all) Enter(Phase.Reveal);
                    break;
                }
                case Phase.Reveal:
                case Phase.Done:
                    AnimateCards(dt);
                    if (_phase == Phase.Reveal)
                    {
                        bool all = true;
                        foreach (Slot slot in _slots) all &= slot.Revealed;
                        if (all) Enter(Phase.Done);
                    }

                    break;
                case Phase.Leave:
                {
                    // Les cartes filent vers le bas (l'album, dans le sac) et l'écran s'éclaircit.
                    float k = Mathf.Clamp01(_time / 0.45f);
                    for (int i = 0; i < _slots.Count; i++)
                    {
                        RectTransform card = _slots[i].View.Root;
                        card.anchoredPosition = Vector2.Lerp(SlotPosition(i), new Vector2(0f, -700f), k * k);
                        card.localScale = Vector3.one * Mathf.Lerp(1f, 0.3f, k);
                        _slots[i].Glow.gameObject.SetActive(false);
                        _slots[i].Badge.gameObject.SetActive(false);
                    }

                    _shade.color = new Color(0.02f, 0.03f, 0.08f, 0.78f * (1f - k));
                    if (k >= 1f) CloseNow();
                    break;
                }
            }

            // Éclair plein écran qui s'efface, étincelles qui retombent.
            _flashTime += dt;
            float flash = Mathf.Clamp01(1f - _flashTime / 0.35f);
            _flash.color = new Color(_flashColor.r, _flashColor.g, _flashColor.b, flash * 0.75f);
            for (int i = _sparks.Count - 1; i >= 0; i--)
            {
                Spark spark = _sparks[i];
                spark.Age += dt;
                float k = spark.Age / spark.Life;
                if (k >= 1f)
                {
                    Destroy(spark.Image.gameObject);
                    _sparks.RemoveAt(i);
                    continue;
                }

                spark.Image.rectTransform.anchoredPosition = spark.From + spark.Velocity * spark.Age + new Vector2(0f, -600f) * spark.Age * spark.Age;
                Color c = spark.Image.color;
                spark.Image.color = new Color(c.r, c.g, c.b, 1f - k);
                spark.Image.rectTransform.localScale = Vector3.one * (1f - k * 0.6f);
            }
        }

        /// <summary>Cartes posées : survol qui soulève, retournement (la carte s'aplatit, change de face, s'élargit), halo, reflet.</summary>
        private void AnimateCards(float dt)
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slot = _slots[i];
                RectTransform card = slot.View.Root;
                Vector2 rest = SlotPosition(i);
                if (slot.FlipTime >= 0f)
                {
                    slot.FlipTime += dt;
                    const float half = 0.18f;
                    float lift = Mathf.Sin(Mathf.Clamp01(slot.FlipTime / (half * 2f)) * Mathf.PI) * 40f;
                    card.anchoredPosition = rest + new Vector2(0f, lift);
                    if (slot.FlipTime < half)
                    {
                        card.localScale = new Vector3(1f - slot.FlipTime / half, 1.08f, 1f);
                    }
                    else
                    {
                        if (!slot.Revealed) ShowRevealed(slot, burst: true);
                        slot.FlipTime = Mathf.Max(slot.FlipTime, half);   // ShowRevealed remet FlipTime à -1 : on le garde pour la fin
                        float k = Mathf.Clamp01((Time.unscaledTime - slot.RevealedAt) / half);
                        card.localScale = new Vector3(k, Mathf.Lerp(1.08f, 1f, k), 1f);
                        if (k >= 1f) slot.FlipTime = -1f;
                    }
                }
                else if (!slot.Revealed)
                {
                    float target = slot.Hover ? 1.05f : 1f;
                    card.localScale = Vector3.Lerp(card.localScale, Vector3.one * target, dt * 14f);
                    card.anchoredPosition = Vector2.Lerp(card.anchoredPosition, rest + new Vector2(0f, slot.Hover ? 18f : 0f), dt * 14f);
                    card.localRotation = Quaternion.Euler(0f, 0f, slot.Hover ? Mathf.Sin(Time.unscaledTime * 9f) * 1.5f : 0f);
                }
                else
                {
                    // Face visible : la carte flotte un peu, les légendes tremblent au début.
                    float since = Time.unscaledTime - slot.RevealedAt;
                    Vector2 shake = slot.Card.Rarity == CardRarity.Legend && since < 0.6f
                        ? new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * 8f * (1f - since / 0.6f)
                        : Vector2.zero;
                    card.anchoredPosition = rest + new Vector2(0f, Mathf.Sin(Time.unscaledTime * 2f + i) * 5f) + shake;
                    card.localRotation = Quaternion.identity;
                }

                if (slot.Revealed)
                {
                    slot.View.Tick(dt);
                    float since = Time.unscaledTime - slot.RevealedAt;
                    int rank = (int)slot.Card.Rarity;
                    float strength = 0.25f + rank * 0.1f;
                    float pulse = strength + Mathf.Sin(Time.unscaledTime * 3f + i) * 0.08f;
                    float appear = Mathf.Clamp01(since / 0.3f);
                    Color c = slot.Glow.color;
                    slot.Glow.color = new Color(c.r, c.g, c.b, pulse * appear);
                    slot.Glow.rectTransform.anchoredPosition = card.anchoredPosition;
                    slot.Glow.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 3f + i) * 0.03f + (1f - appear) * 0.3f);
                    slot.Badge.rectTransform.anchoredPosition = card.anchoredPosition + new Vector2(0f, CardLayout.Height * CardScale * 0.5f + 34f + (1f - Mathf.Clamp01(since / 0.25f)) * -20f);
                }
            }
        }

        private void CloseNow()
        {
            foreach (Spark spark in _sparks) Destroy(spark.Image.gameObject);
            _sparks.Clear();
            _overlay.SetActive(false);
            _phase = Phase.Closed;
            _flashTime = 10f;
            if (_player != null) _player.Locked = false;
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Magasin de cartes - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 14;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var canvasRect = canvasObject.GetComponent<RectTransform>();

            _prompt = UiFactory.Label(canvasRect, "Invite", 30, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.60f));
            _prompt.text = $"{KeyNames.Of(Key.E, "E")} : choisir un booster";
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -395f), new Vector2(1200f, 50f));
            _prompt.gameObject.SetActive(false);
            _say = UiFactory.Label(canvasRect, "Vendeuse", 28, TextAnchor.MiddleCenter, Bad);
            UiFactory.Center(_say.rectTransform, new Vector2(0f, -340f), new Vector2(1400f, 50f));
            _say.gameObject.SetActive(false);

            var overlayObject = new GameObject("Ouverture du booster", typeof(RectTransform));
            _root = overlayObject.GetComponent<RectTransform>();
            _root.SetParent(canvasRect, false);
            UiFactory.Stretch(_root);
            _overlay = overlayObject;

            _shade = UiFactory.Plain(_root, "Fond", new Color(0.02f, 0.03f, 0.08f, 0f));
            UiFactory.Stretch(_shade.rectTransform);
            _title = UiFactory.TitlePlaque(_root, _skin, string.Empty, 30, new Vector2(0f, 455f), new Vector2(460f, 64f), out _);

            CardCatalog catalog = Catalog;
            Vector2 boosterSize = new Vector2(BoosterPixelsWide, BoosterPixelsHigh) * BoosterScale;
            _halo = UiFactory.Plain(_root, "Halo", new Color(1f, 0.86f, 0.45f, 0f));
            _halo.sprite = catalog != null ? catalog.Glow : null;
            UiFactory.Center(_halo.rectTransform, Vector2.zero, boosterSize * 1.25f);
            _boosterBody = Booster("Sachet", catalog, boosterSize, 0);
            _boosterTop = Booster("Haut du sachet", catalog, boosterSize, 1);

            // La vitrine des trois boosters : dessin, nom, prix et chances de chacun.
            var chooserObject = new GameObject("Choix du booster", typeof(RectTransform));
            var chooser = chooserObject.GetComponent<RectTransform>();
            chooser.SetParent(_root, false);
            UiFactory.Stretch(chooser);
            _chooser = chooserObject;
            for (int i = 0; i < CardRules.Boosters.Length; i++)
            {
                CardRules.Booster kind = CardRules.Boosters[i];
                var offer = new Offer();
                var rootObject = new GameObject(kind.Name, typeof(RectTransform));
                offer.Root = rootObject.GetComponent<RectTransform>();
                offer.Root.SetParent(chooser, false);
                UiFactory.Center(offer.Root, new Vector2((i - 1) * 540f, -10f), new Vector2(460f, 700f));
                Vector2 pack = new Vector2(BoosterPixelsWide, BoosterPixelsHigh) * 3.6f;
                offer.Glow = UiFactory.Plain(offer.Root, "Halo", Color.clear);
                offer.Glow.sprite = catalog != null ? catalog.Glow : null;
                UiFactory.Center(offer.Glow.rectTransform, new Vector2(0f, 60f), pack * 1.4f);
                offer.Pack = UiFactory.Plain(offer.Root, "Booster", Color.white);
                offer.Pack.sprite = catalog != null ? catalog.Booster(i) : null;
                UiFactory.Center(offer.Pack.rectTransform, new Vector2(0f, 60f), pack);
                Image plate = UiFactory.Sliced(offer.Root, "Panneau", _skin != null ? _skin.Panel : null, new Color(1f, 1f, 1f, 0.96f));
                UiFactory.Center(plate.rectTransform, new Vector2(0f, -222f), new Vector2(470f, 233f));
                offer.Name = UiFactory.Label(offer.Root, "Nom", 34, TextAnchor.MiddleCenter, Color.white);
                UiFactory.Bold(offer.Name);
                offer.Name.text = kind.Name;
                UiFactory.Center(offer.Name.rectTransform, new Vector2(0f, -140f), new Vector2(460f, 44f));
                offer.Price = UiFactory.Label(offer.Root, "Prix", 32, TextAnchor.MiddleCenter, Gold);
                UiFactory.Bold(offer.Price);
                offer.Price.text = $"{kind.Price} pièces";
                UiFactory.Center(offer.Price.rectTransform, new Vector2(0f, -188f), new Vector2(460f, 40f));
                offer.Odds = UiFactory.Label(offer.Root, "Chances", 24, TextAnchor.UpperCenter, Muted);
                offer.Odds.text = $"Rare ou mieux : {Percent(kind.RareOrBetter)} par carte\n"
                    + $"Préhistorique : {Percent(kind.Chances[(int)CardRarity.Prehistoric])}   •   Légende : {Percent(kind.Chances[(int)CardRarity.Legend])}\n"
                    + $"Brillante : {Percent(kind.ShinyChance)}";
                UiFactory.Center(offer.Odds.rectTransform, new Vector2(0f, -270f), new Vector2(460f, 96f));
                _offers.Add(offer);
            }

            _chooser.SetActive(false);

            for (int i = 0; i < CardRules.CardsPerBooster; i++)
            {
                var slot = new Slot();
                slot.Glow = UiFactory.Plain(_root, $"Halo {i + 1}", Color.clear);
                slot.Glow.sprite = catalog != null ? catalog.Glow : null;
                UiFactory.Center(slot.Glow.rectTransform, SlotPosition(i), new Vector2(CardLayout.Width + 22f, CardLayout.Height + 22f) * CardScale);
                slot.View = new CardView(_root, $"Carte {i + 1}", catalog, CardScale);
                slot.Badge = UiFactory.Label(_root, $"Nouvelle {i + 1}", 34, TextAnchor.MiddleCenter, Good);
                UiFactory.Bold(slot.Badge);
                UiFactory.Center(slot.Badge.rectTransform, SlotPosition(i), new Vector2(380f, 50f));
                _slots.Add(slot);
            }

            _flash = UiFactory.Plain(_root, "Éclair", Color.clear);
            UiFactory.Stretch(_flash.rectTransform);
            _help = UiFactory.Label(_root, "Aide", 26, TextAnchor.MiddleCenter, Muted);
            UiFactory.Center(_help.rectTransform, new Vector2(0f, -470f), new Vector2(1800f, 40f));
            _overlay.SetActive(false);
        }

        // Taille du dessin du booster (CardArt.BoosterWidth / BoosterHeight, côté éditeur).
        private const float BoosterPixelsWide = 56f;
        private const float BoosterPixelsHigh = 80f;

        /// <summary>Le sachet en deux morceaux superposés (même dessin) : le corps, et la bande du haut qui s'arrache.</summary>
        private Image Booster(string label, CardCatalog catalog, Vector2 size, int part)
        {
            Image image = UiFactory.Plain(_root, label, Color.white);
            image.sprite = catalog != null ? catalog.Booster(0) : null;
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Vertical;
            image.fillOrigin = part == 0 ? (int)Image.OriginVertical.Bottom : (int)Image.OriginVertical.Top;
            image.fillAmount = part == 0 ? 0.87f : 0.13f;
            UiFactory.Center(image.rectTransform, Vector2.zero, size);
            return image;
        }
    }
}
