using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Le tirage de la machine à capsules (boutique de vêtements), en plein écran : le pêcheur glisse ses pièces, le joueur tourne la
    /// manivelle (E plusieurs fois, ou maintenu), la capsule roule vers nous, s'ouvre en trois coups (sa couleur monte jusqu'à la vraie
    /// rareté) et le pêcheur bondit dans la tenue. Scène dessinée en 480 × 270 (<c>Editor/DressingRoomArt.Stage</c>), agrandie quatre fois.
    /// La tenue est acquise et enregistrée dès la pièce mise : passer ou fermer l'animation ne fait rien perdre.
    /// </summary>
    public sealed class CapsuleMenu : MonoBehaviour
    {
        private enum Phase { Wait, Coin, Crank, Fall, Capsule, Open, Show }

        private const float Scale = 4f;
        private const float CrankTurns = 16f;
        private const float CoinTime = 46f, FallTime = 52f, OpenTime = 16f, Settled = 40f;   // en soixantièmes de seconde
        private const int Taps = 3;

        // Repères de la scène, en pixels depuis le haut à gauche.
        private const float MachineX = 270f, MachineTop = 64f, FisherX = 186f, Ground = 244f;

        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color Muted = new Color(0.66f, 0.72f, 0.78f);
        private static readonly Color PromptColor = new Color(1f, 0.92f, 0.60f);
        private static readonly Color Night = new Color(0.06f, 0.03f, 0.10f);

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private ClothesShopBuilding _shop;
        [SerializeField] private OutfitCatalog _catalog;
        [SerializeField] private Sprite[] _idle;
        [SerializeField] private Sprite[] _turning;
        [SerializeField, Tooltip("Par rareté : fermée, couvercle, fond.")] private Sprite[] _capsules;
        [SerializeField] private Sprite _ticket;
        [SerializeField] private Sprite _rays;
        [SerializeField] private Sprite _glow;
        [SerializeField] private Sprite _ring;
        [SerializeField] private Sprite _stage;

        /// <summary>Pour les sons : un cran de manivelle, la capsule qui tombe, un coup dessus, son ouverture, la tenue (vrai : nouvelle et au moins épique).</summary>
        public event Action Turned;
        public event Action Dropped;
        public event Action Tapped;
        public event Action Opened;
        public event Action<bool> Revealed;

        private SaveManager _save;
        private Text _prompt;
        private GameObject _window;
        private RectTransform _scene, _reveal;
        private Image _machine, _ringImage, _fisher, _dark, _halo, _capsule, _flash, _lid, _bottom;
        private Image _raysImage, _hero, _heroShadow, _ticketImage, _white;
        private readonly Image[] _coinImages = new Image[5];
        private readonly Image[] _confetti = new Image[46];
        private Text _name, _result, _ticketNote, _hint, _help, _coins, _tickets;
        private GameObject _chances, _hintPlate;
        private readonly Text[] _counts = new Text[5];
        private Image _drawButton, _wearButton;
        private Text _drawText, _wearText;
        private bool _wearSelected;

        private Phase _phase;
        private float _time, _clock, _angle, _aim, _hop, _zoom = 1f;
        private int _tapCount;
        private bool _landed;
        private int _openedFrame = -1;
        private OutfitCatalog.Entry _won;
        private bool _wonNew;
        private Action _gift;   // la capsule est offerte : quoi faire une fois la tenue enfilée
        private CharacterSprites _sprites, _wonSprites;
        private Sprite _wonCheer;

        /// <summary>L'écran est ouvert, ou le joueur est devant la machine (E y est réservé).</summary>
        public static bool Busy { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Busy = false;

        public bool IsOpen => _window != null && _window.activeSelf;

        /// <summary>Un tirage est en train de se jouer.</summary>
        public bool Drawing => _phase != Phase.Wait && (_phase != Phase.Show || _time < Settled);

        /// <summary>La dernière tenue tirée (null : aucune depuis l'ouverture).</summary>
        public OutfitCatalog.Entry Won => _won;

        /// <summary>Où en est le tirage (tests).</summary>
        public string Step => _phase.ToString();

        private bool CanPay => _progress.Wallet.Coins >= CapsuleMachine.Price;

        private bool CanWear => _won != null && !Drawing && _save.Look.Outfit != _won.Outfit;

        private void Start()
        {
            _save = FindAnyObjectByType<SaveManager>();
            BuildUi();
        }

        private void OnDisable() => Busy = false;

        private void Update()
        {
            if (!IsOpen)
            {
                bool near = AtMachine();
                Busy = near;
                _prompt.gameObject.SetActive(near);
                if (near && InteractInput.PressedThisFrame())
                {
                    _player.Locked = true;
                    CurtainWipe.Play(Open);
                }

                return;
            }

            Busy = true;
            _prompt.gameObject.SetActive(false);
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f) * 60f;
            _time += dt;
            _clock += dt;
            _hop = Mathf.Max(0f, _hop - dt);
            Advance(dt);
            Animate(dt);
            if (Time.frameCount == _openedFrame || CurtainWipe.Playing) return;
            if (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame())
            {
                if (Drawing) Skip();
                else if (_gift != null) FinishGift();
                else CurtainWipe.Play(Close);
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (_gift == null && CanWear && keyboard != null && (keyboard.FindKeyOnCurrentKeyboardLayout("r") ?? keyboard.rKey).wasPressedThisFrame)
            {
                Wear();
                return;
            }

            if (HandleMouse()) return;
            (int dx, _) = IndexInput.NavigationThisFrame();
            if (dx != 0 && CanWear && _gift == null)
            {
                _wearSelected = !_wearSelected;
                Refresh();
            }
            else if (InteractInput.PressedThisFrame() || PauseInput.ConfirmPressedThisFrame())
            {
                Act(_wearSelected);
            }
        }

        private bool AtMachine() => _shop != null && _player != null && !_player.Locked && !CurtainWipe.Playing && _shop.IsPlayerInside && !_shop.InDressing && !Story.IslandVisit.ClothesDue
            && Vector2.Distance(_player.transform.position, _shop.MachineSpot + Vector2.down * 0.25f) < 0.85f;

        /// <summary>Ouvre l'écran (public pour les tests).</summary>
        public void Open()
        {
            _progress.EnsureCreated();
            _openedFrame = Time.frameCount;
            Set(Phase.Wait);
            _zoom = 1f;
            _won = null;
            _wearSelected = false;
            _sprites = CharacterSprites.Build(_save.Look);
            _window.SetActive(true);
            _player.Locked = true;
            Busy = true;
            Animate(0f);
            Refresh();
        }

        /// <summary>La capsule offerte par la couturière : elle tombe tout de suite, rien à payer ; <paramref name="then"/> une fois la tenue enfilée, rideaux fermés.</summary>
        public void OpenGift(Action then)
        {
            Open();
            _gift = then;
            Pull(Phase.Fall);
        }

        private void FinishGift()
        {
            if (CurtainWipe.Playing) return;   // le rideau n'écouterait pas : on resterait devant la tenue
            Action then = _gift;
            Wear();
            CurtainWipe.Play(() =>
            {
                _gift = null;
                Close();
                then();
            });
        }

        public void Close()
        {
            _window.SetActive(false);
            _player.Locked = false;
        }

        /// <summary>La touche d'action : lancer, un cran de manivelle, un coup sur la capsule, relancer ou enfiler (public pour les tests).</summary>
        public void Act(bool wear = false)
        {
            switch (_phase)
            {
                case Phase.Crank:
                    _aim = Mathf.Min(CrankTurns, _aim + 2f);
                    _hop = 6f;
                    Turned?.Invoke();
                    break;
                case Phase.Capsule:
                    if (_time < 22f && _tapCount == 0) break;
                    _tapCount++;
                    _hop = 12f;
                    if (_tapCount < Taps)
                    {
                        Tapped?.Invoke();
                        break;
                    }

                    Set(Phase.Open);
                    Opened?.Invoke();
                    break;
                case Phase.Wait:
                case Phase.Show:
                    if (Drawing) break;
                    if (_gift != null) FinishGift();
                    else if (wear && CanWear) Wear();
                    else Draw();
                    break;
            }
        }

        /// <summary>Met les pièces : la tenue (ou le ticket) est acquise tout de suite. Faux s'il manque des pièces.</summary>
        public bool Draw()
        {
            if (Drawing || _gift != null || !_progress.Wallet.TrySpend(CapsuleMachine.Price)) return false;
            Pull(Phase.Coin);
            return true;
        }

        private void Pull(Phase start)
        {
            List<Rarity> rarities = _catalog.Entries.Select(e => e.Rarity).ToList();
            _won = _catalog.Entries[CapsuleMachine.Draw(rarities, UnityEngine.Random.value, UnityEngine.Random.value)];
            _wonNew = _progress.Wardrobe.Receive(_won.Outfit);
            CharacterLook look = _save.Look.Clone();
            look.Outfit = _won.Outfit;
            _wonSprites = CharacterSprites.Build(look);
            _wonCheer = CharacterSprites.ToSprite(CharacterPainter.Fishing(look, SpriteDirection.Down, FishingPose.Cheer), "Joie");
            _angle = _aim = 0f;
            _tapCount = 0;
            _landed = false;
            _wearSelected = false;
            Set(start);
            Refresh();
        }

        /// <summary>Saute à la fin du tirage.</summary>
        public void Skip()
        {
            if (!Drawing) return;
            if (_phase != Phase.Show) Reveal();
            _time = Settled;
            Refresh();
            Animate(0f);
        }

        /// <summary>Enfile la tenue tirée.</summary>
        public void Wear()
        {
            _save.Wear(_won.Outfit);
            _sprites = _wonSprites;
            _wearSelected = false;
            Refresh();
        }

        private void Set(Phase phase)
        {
            _phase = phase;
            _time = 0f;
        }

        private void Reveal()
        {
            Set(Phase.Show);
            Refresh();
            Revealed?.Invoke(_wonNew && _won.Rarity >= Rarity.Epic);
        }

        private void Advance(float dt)
        {
            switch (_phase)
            {
                case Phase.Coin when _time > CoinTime: Set(Phase.Crank); break;
                case Phase.Crank:
                    if (InteractInput.Held()) _aim = Mathf.Min(CrankTurns, _aim + dt * 0.09f);
                    _angle += (_aim - _angle) * Mathf.Min(1f, 0.18f * dt);
                    if (_angle > CrankTurns - 0.5f) Set(Phase.Fall);
                    break;
                case Phase.Fall:
                    if (!_landed && _time > 14f)
                    {
                        _landed = true;
                        Dropped?.Invoke();
                    }

                    if (_time > FallTime) Set(Phase.Capsule);
                    break;
                case Phase.Open when _time > OpenTime: Reveal(); break;
                case Phase.Show when _time >= Settled && _time - dt < Settled: Refresh(); break;
            }
        }

        private void Animate(float dt)
        {
            float t = _time;
            bool show = _phase == Phase.Show, close = _phase == Phase.Capsule || _phase == Phase.Open;
            float jolt = Mathf.Sin(_hop * 2f) * _hop * 0.25f;

            // La vue se rapproche de la machine, puis de la capsule.
            float target = _phase == Phase.Crank ? 1.18f : _phase == Phase.Fall ? 1.18f + Mathf.Min(1f, t / FallTime) * 0.9f : close ? 2.08f : 1f;
            _zoom += (target - _zoom) * Mathf.Min(1f, 0.12f * dt);
            float near = Mathf.Clamp01((_zoom - 1f) / 1.08f);
            _scene.localScale = Vector3.one * (Scale * _zoom);
            _scene.anchoredPosition = new Vector2(-30f * near * _zoom + (_phase == Phase.Crank ? jolt : 0f), 73f * near * _zoom) * Scale;

            // La machine, sa manivelle et le pêcheur qui se penche.
            bool turning = _phase == Phase.Crank && _aim - _angle > 0.15f;
            _machine.enabled = _fisher.enabled = !show;
            _machine.sprite = turning ? _turning[(int)_angle % _turning.Length] : _idle[(int)(_clock / 32f) % _idle.Length];
            At(_machine, MachineX + (turning ? jolt : 0f), MachineTop + 88f, 112f, 176f);
            _ringImage.enabled = _phase == Phase.Crank;
            _ringImage.fillAmount = _angle / CrankTurns;
            bool lean = turning || _phase == Phase.Coin && t < 40f;
            _fisher.sprite = _sprites.Right[turning ? 1 + (int)(_clock / 8f) % 2 : 0];
            At(_fisher, FisherX + (lean ? 4f : 0f), Ground - 48f, 64f, 96f);
            for (int i = 0; i < _coinImages.Length; i++)
            {
                float a = (t - i * 6f) / 16f;
                _coinImages[i].enabled = _phase == Phase.Coin && a > 0f && a < 1f;
                At(_coinImages[i], Mathf.Lerp(206f, 296f, a), Mathf.Lerp(196f, 179f, a) - Mathf.Sin(a * Mathf.PI) * 34f, 2f + 8f * Mathf.Abs(Mathf.Cos(t * 0.4f)), 10f);
            }

            // La capsule : elle tombe, rebondit, vient vers nous, et change de couleur à chaque coup.
            _dark.color = new Color(Night.r, Night.g, Night.b, close ? 0.62f : show ? 0.45f : _phase == Phase.Fall ? t / FallTime * 0.5f : 0f);
            _capsule.enabled = _phase == Phase.Fall || _phase == Phase.Capsule;
            _halo.enabled = _phase == Phase.Capsule;
            _flash.enabled = _lid.enabled = _bottom.enabled = _phase == Phase.Open;
            int rarity = _won != null ? (int)_won.Rarity : 0;
            int shown = Mathf.Min(rarity, rarity * _tapCount / (Taps - 1));
            _capsule.sprite = _capsules[shown * 3];
            if (_phase == Phase.Fall)
            {
                float a = Mathf.Min(1f, t / FallTime);
                float y = t < 14f ? 210f + t * t * 0.12f : 234f - Mathf.Abs(Mathf.Sin((t - 14f) * 0.28f)) * Mathf.Max(0f, 16f - (t - 14f) * 0.5f);
                At(_capsule, MachineX, y - a * 14f, 20f + a * 24f, 20f + a * 24f, Mathf.Max(0f, 1f - t / 40f) * -400f);
            }
            else if (_phase == Phase.Capsule)
            {
                At(_capsule, MachineX, 220f - Mathf.Abs(jolt) * 2f, 44f, 44f, jolt * 7f + Mathf.Sin(_clock * 0.5f) * 1.7f * _tapCount);
                Color color = ((Rarity)shown).DisplayColor();
                color.a = 0.25f + 0.12f * Mathf.Sin(_clock * 0.15f) + _tapCount * 0.08f;
                _halo.color = color;
                At(_halo, MachineX, 220f, 60f + _tapCount * 16f, 60f + _tapCount * 16f);
            }
            else if (_phase == Phase.Open)
            {
                _flash.color = new Color(1f, 1f, 1f, Mathf.Min(1f, t / 14f));
                At(_flash, MachineX, 220f, t * t * 2.6f, t * t * 2.6f);
                _lid.sprite = _capsules[rarity * 3 + 1];
                _bottom.sprite = _capsules[rarity * 3 + 2];
                At(_lid, MachineX, 220f - t * 3f, 44f, 44f);
                At(_bottom, MachineX, 220f + t * 2f, 44f, 44f);
            }

            _reveal.gameObject.SetActive(show);
            _name.enabled = _result.enabled = show && t > 16f;
            _ticketNote.enabled = show && !_wonNew && t > 58f;
            if (show) AnimateReveal(t, rarity);
            ShowHint();
        }

        private void AnimateReveal(float t, int rarity)
        {
            Color color = _won.Rarity.DisplayColor();
            _raysImage.color = new Color(color.r, color.g, color.b, _won.Rarity >= Rarity.Epic ? 0.5f : 0.26f);
            _raysImage.rectTransform.localEulerAngles = new Vector3(0f, 0f, _clock * -0.46f);
            float jump = t < 30f ? Mathf.Sin(Mathf.Min(1f, t / 26f) * Mathf.PI) * 46f : 0f;
            float rise = (1f - Mathf.Min(1f, t / 14f)) * 30f;
            At(_heroShadow, 240f, 211f, 88f - jump * 0.8f, 24f - jump * 0.24f);
            bool cheer = t < 56f || t % 200f > 150f;
            Sprite[][] turns = { _wonSprites.Right, _wonSprites.Up, _wonSprites.Left, _wonSprites.Down };
            int walk = (int)(_clock / 8f) % 4;
            _hero.sprite = cheer ? _wonCheer : turns[(int)((t - 56f) / 16f) % 4][walk % 2 == 0 ? 0 : walk == 1 ? 1 : 2];
            At(_hero, 240f, 212f - 72f - jump + rise, 96f, 144f);
            int count = rarity >= (int)Rarity.Legendary ? _confetti.Length : rarity == (int)Rarity.Epic ? 22 : 0;
            for (int i = 0; i < _confetti.Length; i++)
            {
                _confetti[i].enabled = i < count;
                float fall = Mathf.Repeat(t * (1.2f + i % 3 * 0.4f) + i * 37f, 290f) - 10f;
                At(_confetti[i], Mathf.Repeat(i * 53f + Mathf.Sin(fall * 0.05f + i) * 12f, 480f), fall, 4f, i % 2 == 0 ? 6f : 4f);
                if (i % 4 == 3) _confetti[i].color = color;
            }

            float b = Mathf.Clamp01((t - 34f) / 24f);
            _ticketImage.enabled = !_wonNew && t > 34f;
            At(_ticketImage, 240f + b * 96f, 170f - b * 50f - Mathf.Sin(b * Mathf.PI) * 30f, 84f, 54f, Mathf.Sin(_clock * 0.06f) * 8.6f);
            _white.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - t / 12f));
        }

        private void ShowHint()
        {
            string key = KeyNames.Of(Key.E, "E");
            string text = _phase == Phase.Crank ? $"{key}, {key}, {key} : tourne la manivelle !"
                : _phase == Phase.Capsule && (_time > 22f || _tapCount > 0) ? (_tapCount == 0 ? $"{key} : ouvre la capsule !" : _tapCount == 1 ? "Encore !" : "Encore une fois !")
                : null;
            _hintPlate.SetActive(text != null);
            if (text == null) return;
            _hint.text = text;
            _hint.color = (int)(_clock / 16f) % 2 == 0 ? PromptColor : Color.white;
        }

        /// <summary>Place une image de la scène : centre et taille en pixels de la scène, y depuis le haut.</summary>
        private static void At(Image image, float x, float y, float width, float height, float angle = 0f)
        {
            RectTransform rect = image.rectTransform;
            rect.anchoredPosition = new Vector2(x - 240f, 135f - y);
            rect.sizeDelta = new Vector2(width, height);
            rect.localEulerAngles = new Vector3(0f, 0f, angle);
        }

        private static bool Over(RectTransform rect, Vector2 screen) =>
            rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, screen, null);

        /// <summary>Souris : bouton survolé mis en valeur ; un clic lance, enfile, ou fait le geste du moment. Vrai si le clic a servi.</summary>
        private bool HandleMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return false;
            Vector2 at = mouse.position.ReadValue();
            bool draw = Over(_drawButton.rectTransform, at), wear = CanWear && Over(_wearButton.rectTransform, at);
            if (mouse.delta.ReadValue() != Vector2.zero && (draw || wear) && wear != _wearSelected)
            {
                _wearSelected = wear;
                Refresh();
            }

            if (!mouse.leftButton.wasPressedThisFrame) return false;
            if (Drawing || draw || wear || _gift != null) Act(wear);
            return true;
        }

        /// <summary>Textes et boutons ; rien n'y dévoile le résultat avant l'ouverture de la capsule.</summary>
        private void Refresh()
        {
            Wardrobe wardrobe = _progress.Wardrobe;
            bool drawing = Drawing;
            foreach (Text plaque in new[] { _coins, _tickets }) plaque.transform.parent.gameObject.SetActive(!drawing && _gift == null);
            _coins.text = $"Tes pièces : {_progress.Wallet.Coins}";
            _tickets.text = $"Tes tickets : {wardrobe.Tickets}";
            _chances.SetActive(_phase == Phase.Wait);
            for (int r = 0; r < _counts.Length; r++)
            {
                List<OutfitCatalog.Entry> entries = _catalog.Entries.Where(e => (int)e.Rarity == r).ToList();
                _counts[r].text = $"{entries.Count(e => wardrobe.Owns(e.Outfit))} / {entries.Count}";
            }

            if (_won != null)
            {
                _name.text = _won.Name;
                _result.text = $"{CapsuleMachine.Name(_won.Rarity)} !";
                _result.color = _won.Rarity.DisplayColor();
            }

            if (!CanWear) _wearSelected = false;
            bool both = _phase == Phase.Show;
            _drawButton.gameObject.SetActive(!drawing && _gift == null);
            _wearButton.rectTransform.anchoredPosition = new Vector2(_gift != null ? 0f : 270f, -425f);
            _wearButton.gameObject.SetActive(!drawing && both);
            _drawButton.rectTransform.anchoredPosition = both ? new Vector2(-270f, -425f) : new Vector2(660f, -215f);
            _drawText.text = !CanPay ? $"Il te manque {CapsuleMachine.Price - _progress.Wallet.Coins} pièces" : $"{(both ? "Relancer" : "Lancer")} : {CapsuleMachine.Price} pièces";
            Paint(_drawButton, _drawText, CanPay, !_wearSelected);
            _wearText.text = CanWear ? "Enfiler la tenue" : "Tu la portes";
            Paint(_wearButton, _wearText, CanWear, _wearSelected || _gift != null);
            _help.text = drawing ? "Échap : passer"
                : _gift != null ? $"{KeyNames.Of(Key.E, "E")} ou clic : enfiler la tenue et passer au dressing"
                : $"{KeyNames.Of(Key.E, "E")} ou clic : {(both ? "relancer" : "lancer")}{(CanWear ? "   •   R : enfiler   •   Gauche / Droite : choisir" : string.Empty)}   •   Échap : sortir";
        }

        private static void Paint(Image button, Text text, bool ready, bool selected)
        {
            button.color = !ready ? new Color(0.62f, 0.60f, 0.56f) : selected ? Color.white : new Color(0.88f, 0.86f, 0.80f);
            text.color = ready ? UiSkin.PlaqueText : new Color(0.30f, 0.27f, 0.24f);
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Machine à capsules - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 13;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            _prompt = UiFactory.Label(root, "Invite", 30, TextAnchor.MiddleCenter, PromptColor);
            _prompt.text = $"{KeyNames.Of(Key.E, "E")} : tenter ta chance ({CapsuleMachine.Price} pièces)";
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -425f), new Vector2(1200f, 50f));
            _prompt.gameObject.SetActive(false);

            Image window = UiFactory.Plain(root, "Tirage", new Color(0.10f, 0.05f, 0.10f));
            UiFactory.Stretch(window.rectTransform);
            _window = window.gameObject;
            BuildScene(window.rectTransform);
            BuildReveal(window.rectTransform);
            BuildPanel(window.rectTransform);
            _window.SetActive(false);
        }

        private void BuildScene(RectTransform window)
        {
            _scene = Layer(window, "Scène");
            At(Picture(_scene, "Décor", _stage, Color.white), 240f, 135f, 480f, 270f);
            var shade = new Color(0.08f, 0.03f, 0.08f, 0.3f);
            At(Picture(_scene, "Ombre de la machine", _glow, shade), MachineX, 238f, 100f, 26f);
            At(Picture(_scene, "Ombre du pêcheur", _glow, shade), FisherX, 243f, 52f, 14f);
            _machine = Picture(_scene, "Machine", _idle[0], Color.white);
            _ringImage = Picture(_scene, "Manivelle", _ring, PromptColor);
            _ringImage.type = Image.Type.Filled;
            _ringImage.fillMethod = Image.FillMethod.Radial360;
            _ringImage.fillOrigin = (int)Image.Origin360.Top;
            At(_ringImage, MachineX - 56f + 46f, MachineTop + 116f, 50f, 50f);
            _fisher = Picture(_scene, "Pêcheur", null, Color.white);
            for (int i = 0; i < _coinImages.Length; i++) _coinImages[i] = Picture(_scene, "Pièce", _glow, Gold);
            _dark = Picture(_scene, "Pénombre", null, Color.clear);
            At(_dark, 240f, 135f, 1000f, 700f);
            _halo = Picture(_scene, "Halo", _glow, Color.white);
            _capsule = Picture(_scene, "Capsule", _capsules[0], Color.white);
            _flash = Picture(_scene, "Éclair", _glow, Color.white);
            _bottom = Picture(_scene, "Fond de capsule", _capsules[2], Color.white);
            _lid = Picture(_scene, "Couvercle", _capsules[1], Color.white);
        }

        private void BuildReveal(RectTransform window)
        {
            _reveal = Layer(window, "Révélation");
            _reveal.localScale = Vector3.one * Scale;
            _raysImage = Picture(_reveal, "Rayons", _rays, Color.white);
            At(_raysImage, 240f, 140f, 760f, 760f);
            _heroShadow = Picture(_reveal, "Ombre", _glow, new Color(0.08f, 0.03f, 0.08f, 0.4f));
            _hero = Picture(_reveal, "Pêcheur en tenue", null, Color.white);
            for (int i = 0; i < _confetti.Length; i++)
            {
                _confetti[i] = Picture(_reveal, "Confetti", null, i % 4 == 0 ? Color.white : i % 4 == 1 ? Gold : new Color(0.94f, 0.46f, 0.60f));
            }

            _ticketImage = Picture(_reveal, "Ticket", _ticket, Color.white);
            _white = Picture(_reveal, "Éblouissement", null, Color.white);
            At(_white, 240f, 135f, 1000f, 700f);
        }

        private void BuildPanel(RectTransform window)
        {
            _name = UiFactory.Label(window, "Nom", 110, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_name);
            UiFactory.Center(_name.rectTransform, new Vector2(0f, 400f), new Vector2(1100f, 140f));
            _result = UiFactory.Label(window, "Rareté", 60, TextAnchor.MiddleCenter, Gold);
            UiFactory.Center(_result.rectTransform, new Vector2(0f, 312f), new Vector2(900f, 80f));
            _ticketNote = UiFactory.Label(window, "Doublon", 42, TextAnchor.MiddleCenter, Gold);
            _ticketNote.text = "Déjà à toi : un ticket !";
            UiFactory.Center(_ticketNote.rectTransform, new Vector2(400f, -110f), new Vector2(560f, 60f));

            _coins = UiFactory.TitlePlaque(window, _skin, string.Empty, 28, new Vector2(760f, 490f), new Vector2(340f, 60f), out _);
            _tickets = UiFactory.TitlePlaque(window, _skin, string.Empty, 28, new Vector2(760f, 425f), new Vector2(340f, 60f), out _);

            // Les chances et la collection, avant de lancer.
            Image board = UiFactory.Sliced(window, "Chances", _skin.Panel, Color.white);
            _chances = board.gameObject;
            RectTransform panel = board.rectTransform;
            UiFactory.Center(panel, new Vector2(660f, 90f), new Vector2(560f, 500f));
            Cell(panel, "Chances", 75f, 190f, 160f, TextAnchor.MiddleCenter, Muted, 24);
            Cell(panel, "Tes tenues", 200f, 190f, 150f, TextAnchor.MiddleCenter, Muted, 24);
            for (int r = 0; r < _counts.Length; r++)
            {
                var rarity = (Rarity)r;
                float y = 125f - r * 66f;
                Image capsule = Picture(panel, "Capsule", _capsules[r * 3], Color.white);
                UiFactory.Center(capsule.rectTransform, new Vector2(-232f, y), new Vector2(64f, 64f));
                Cell(panel, CapsuleMachine.Name(rarity), -85f, y, 210f, TextAnchor.MiddleLeft, rarity.DisplayColor());
                Cell(panel, $"{CapsuleMachine.Chance(rarity)} %", 75f, y, 120f, TextAnchor.MiddleCenter, Color.white);
                _counts[r] = Cell(panel, string.Empty, 200f, y, 120f, TextAnchor.MiddleCenter, Color.white);
            }

            Cell(panel, "Un doublon devient un ticket pour le dressing", 0f, -205f, 540f, TextAnchor.MiddleCenter, Muted, 21);

            Image plate = UiFactory.Sliced(window, "Invite du tirage", _skin.Panel, Color.white);
            _hintPlate = plate.gameObject;
            UiFactory.Center(plate.rectTransform, new Vector2(0f, -425f), new Vector2(720f, 86f));
            _hint = UiFactory.Label(plate.rectTransform, "Texte", 40, TextAnchor.MiddleCenter, PromptColor);
            UiFactory.Stretch(_hint.rectTransform);
            _drawText = UiFactory.TitlePlaque(window, _skin, string.Empty, 34, new Vector2(0f, -425f), new Vector2(500f, 80f), out RectTransform draw);
            _drawButton = draw.GetComponent<Image>();
            _wearText = UiFactory.TitlePlaque(window, _skin, string.Empty, 34, new Vector2(270f, -425f), new Vector2(500f, 80f), out RectTransform wear);
            _wearButton = wear.GetComponent<Image>();
            Image strip = UiFactory.Plain(window, "Bande", new Color(0.06f, 0.03f, 0.10f, 0.75f));
            UiFactory.Center(strip.rectTransform, new Vector2(0f, -512f), new Vector2(3000f, 56f));
            _help = UiFactory.Label(window, "Aide", 24, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Center(_help.rectTransform, new Vector2(0f, -512f), new Vector2(1600f, 40f));
        }

        private static RectTransform Layer(RectTransform parent, string name)
        {
            var layer = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            layer.SetParent(parent, false);
            UiFactory.Center(layer, Vector2.zero, new Vector2(480f, 270f));
            return layer;
        }

        private static Image Picture(RectTransform parent, string name, Sprite sprite, Color color)
        {
            Image image = UiFactory.Plain(parent, name, color);
            image.sprite = sprite;
            UiFactory.Center(image.rectTransform, Vector2.zero, Vector2.one);
            return image;
        }

        private static Text Cell(RectTransform parent, string text, float x, float y, float width, TextAnchor anchor, Color color, int size = 32)
        {
            Text label = UiFactory.Label(parent, "Case", size, anchor, color);
            label.text = text;
            UiFactory.Center(label.rectTransform, new Vector2(x, y), new Vector2(width, 60f));
            return label;
        }
    }
}
