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
    /// L'écran de la machine à capsules (boutique de vêtements) : à gauche la scène du tirage (pièce, manivelle, capsule qui tombe,
    /// s'ouvre et montre le pêcheur dans la tenue), à droite les chances de chaque rareté, la collection et les tickets.
    /// La tenue est acquise et enregistrée dès la pièce mise : passer ou fermer l'animation ne fait rien perdre.
    /// </summary>
    public sealed class CapsuleMenu : MonoBehaviour
    {
        private const float Tick = 0.075f;

        // Étapes du tirage, en pas de Tick.
        private const float CrankStart = 8f, CrankEnd = 34f, Drop = 36f, Closeup = 62f, Burst = 88f, Settled = 102f;
        private const float MachineScale = 4f;

        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color Muted = new Color(0.66f, 0.72f, 0.78f);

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

        /// <summary>La capsule tombe, s'ouvre, et la tenue apparaît (vrai : nouvelle et au moins épique).</summary>
        public event Action Dropped;
        public event Action Opened;
        public event Action<bool> Revealed;

        private SaveManager _save;
        private Text _prompt;
        private GameObject _window;
        private RectTransform _windowRect;
        private Text _coins;
        private Text _tickets;
        private Image _machine, _coin, _capsule, _lid, _bottom, _glowImage, _raysImage, _fisher, _ticketImage;
        private readonly List<Image> _confetti = new List<Image>();
        private Text _name, _result;
        private readonly Text[] _counts = new Text[5];
        private Image _drawButton, _wearButton;
        private Text _drawText, _wearText;
        private bool _wearSelected;
        private float _time = -1f;
        private int _step;
        private int _openedFrame = -1;
        private OutfitCatalog.Entry _won;
        private bool _wonNew;
        private CharacterSprites _wonSprites;

        /// <summary>L'écran est ouvert, ou le joueur est devant la machine (E y est réservé).</summary>
        public static bool Busy { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Busy = false;

        public bool IsOpen => _window != null && _window.activeSelf;

        /// <summary>Un tirage est en train de se jouer.</summary>
        public bool Drawing => _time >= 0f && _time < Settled;

        /// <summary>La dernière tenue tirée (null : aucune depuis l'ouverture).</summary>
        public OutfitCatalog.Entry Won => _won;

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
                if (near && InteractInput.PressedThisFrame()) Open();
                return;
            }

            Busy = true;
            _prompt.gameObject.SetActive(false);
            if (_time >= 0f) _time += Time.unscaledDeltaTime / Tick;
            Announce();
            Animate();
            if (Time.frameCount == _openedFrame) return;
            if (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame())
            {
                if (Drawing) Skip();
                else Close();
                return;
            }

            if (HandleMouse()) return;
            (int dx, _) = IndexInput.NavigationThisFrame();
            if (dx != 0 && CanWear)
            {
                _wearSelected = !_wearSelected;
                Refresh();
            }
            else if (InteractInput.PressedThisFrame() || PauseInput.ConfirmPressedThisFrame())
            {
                Act(_wearSelected);
            }
        }

        private bool AtMachine() => _shop != null && _player != null && !_player.Locked && _shop.IsPlayerInside && !ClothesShopMenu.Busy
            && Vector2.Distance(_player.transform.position, _shop.MachineSpot) < 1.5f;

        /// <summary>Ouvre l'écran (public pour les tests).</summary>
        public void Open()
        {
            _progress.EnsureCreated();
            _openedFrame = Time.frameCount;
            _time = -1f;
            _step = 0;
            _won = null;
            _wearSelected = false;
            _window.SetActive(true);
            _player.Locked = true;
            Busy = true;
            Animate();
            Refresh();
        }

        public void Close()
        {
            _window.SetActive(false);
            _player.Locked = false;
        }

        private void Act(bool wear)
        {
            if (Drawing) Skip();
            else if (wear && CanWear) Wear();
            else Draw();
        }

        /// <summary>Met une pièce et tourne : la tenue (ou le ticket) est acquise tout de suite. Faux s'il manque des pièces.</summary>
        public bool Draw()
        {
            if (Drawing || !_progress.Wallet.TrySpend(CapsuleMachine.Price)) return false;
            List<Rarity> rarities = _catalog.Entries.Select(e => e.Rarity).ToList();
            _won = _catalog.Entries[CapsuleMachine.Draw(rarities, UnityEngine.Random.value, UnityEngine.Random.value)];
            _wonNew = _progress.Wardrobe.Receive(_won.Outfit);
            CharacterLook look = _save.Look.Clone();
            look.Outfit = _won.Outfit;
            _wonSprites = CharacterSprites.Build(look);
            _time = 0f;
            _step = 0;
            _wearSelected = false;
            Refresh();
            return true;
        }

        /// <summary>Saute à la fin du tirage.</summary>
        public void Skip()
        {
            if (!Drawing) return;
            _time = Settled;
            Announce();
            Animate();
        }

        /// <summary>Enfile la tenue tirée.</summary>
        public void Wear()
        {
            _save.Wear(_won.Outfit);
            _wearSelected = false;
            Refresh();
        }

        /// <summary>Prévient des étapes franchies (sons) ; les textes ne se dévoilent qu'à l'ouverture.</summary>
        private void Announce()
        {
            if (_won == null) return;
            if (_step == 0 && _time >= Drop)
            {
                _step = 1;
                if (_time < Closeup) Dropped?.Invoke();
            }

            if (_step == 1 && _time >= Burst)
            {
                _step = 2;
                Opened?.Invoke();
                Revealed?.Invoke(_wonNew && _won.Rarity >= Rarity.Epic);
            }

            if (_step == 2 && _time >= Settled)
            {
                _step = 3;
                Refresh();
            }
        }

        private void Animate()
        {
            float t = _time;
            bool machine = t < Closeup;
            Show(_machine, machine);
            Show(_coin, t >= 0f && t < CrankStart);
            Show(_capsule, t >= Drop && t < Burst);
            Show(_glowImage, t >= Closeup && t < Burst);
            bool open = t >= Burst;
            Show(_raysImage, open);
            Show(_fisher, open);
            Show(_lid, open && t < Settled);
            Show(_bottom, open && t < Settled);
            Show(_ticketImage, open && !_wonNew);
            _name.enabled = _result.enabled = open;
            foreach (Image spark in _confetti) Show(spark, open && _won.Rarity == Rarity.Legendary);

            if (machine)
            {
                bool turning = t >= CrankStart && t < CrankEnd;
                int step = Mathf.FloorToInt(t);
                _machine.sprite = turning ? _turning[step % _turning.Length] : _idle[(int)(Time.unscaledTime / 0.5f) % _idle.Length];
                _machine.rectTransform.anchoredPosition = new Vector2(turning ? (step % 4 == 1 ? 1f : step % 4 == 3 ? -1f : 0f) * MachineScale : 0f, 0f);
                if (_coin.enabled) _coin.rectTransform.anchoredPosition = new Vector2(104f, Mathf.Lerp(190f, -100f, t / CrankStart));
            }

            if (_won == null) return;
            int rarity = (int)_won.Rarity;
            Color color = _won.Rarity.DisplayColor();
            if (t >= Drop && t < Closeup)
            {
                float a = t - Drop;
                float y = a < 8f ? -248f - a * 13f : -352f + Mathf.Abs(Mathf.Sin((a - 8f) * 0.5f)) * Mathf.Max(0f, 10f - (a - 8f)) * 4f;
                _capsule.sprite = _capsules[rarity * 3];
                Place(_capsule, new Vector2(0f, Mathf.Max(-338f, y)), 88f, -Mathf.Min(a, 14f) * 25.7f);
            }
            else if (t >= Closeup && t < Burst)
            {
                float a = t - Closeup;
                float shake = a > 12f ? Mathf.Sin(a * 2.6f) * (a - 12f) * 2.4f : 0f;
                Place(_capsule, new Vector2(shake, 0f), Mathf.Min(384f, 80f + a * 32f), 0f);
                _glowImage.color = new Color(color.r, color.g, color.b, Mathf.Min(0.5f, a * 0.03f));
                Place(_glowImage, Vector2.zero, 240f + a * 22f, 0f);
            }
            else if (open)
            {
                float b = t - Burst, fade = Mathf.Clamp01(1f - b / 14f);
                _raysImage.color = new Color(color.r, color.g, color.b, _won.Rarity >= Rarity.Epic ? 0.55f : 0.28f);
                _raysImage.rectTransform.localEulerAngles = new Vector3(0f, 0f, -b * 1.2f);
                _lid.sprite = _capsules[rarity * 3 + 1];
                _bottom.sprite = _capsules[rarity * 3 + 2];
                _lid.color = _bottom.color = new Color(1f, 1f, 1f, fade);
                Place(_lid, new Vector2(0f, 20f + b * 30f), 384f, 0f);
                Place(_bottom, new Vector2(0f, 20f - b * 30f), 384f, 0f);
                Sprite[][] turns = { _wonSprites.Down, _wonSprites.Right, _wonSprites.Up, _wonSprites.Left };
                Sprite[] turn = turns[(int)(Mathf.Max(0f, b - 14f) / 12f) % 4];
                int walk = (int)(b / 2.4f) % 4;
                _fisher.sprite = turn[walk % 2 == 0 ? 0 : walk == 1 ? 1 : 2];
                for (int i = 0; i < _confetti.Count; i++)
                {
                    float fall = Mathf.Repeat(b * 8f + i * 137f, 760f);
                    _confetti[i].rectTransform.anchoredPosition = new Vector2(-400f + i * 211f % 800f, 380f - fall);
                }
            }
        }

        private static void Show(Image image, bool on)
        {
            if (image.enabled != on) image.enabled = on;
        }

        private static void Place(Image image, Vector2 at, float size, float angle)
        {
            image.rectTransform.anchoredPosition = at;
            image.rectTransform.sizeDelta = new Vector2(size, size);
            image.rectTransform.localEulerAngles = new Vector3(0f, 0f, angle);
        }

        private static bool Over(RectTransform rect, Vector2 screen) =>
            rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rect, screen, null);

        /// <summary>Souris : bouton survolé mis en valeur, clic pour lancer, enfiler ou passer, clic à côté pour sortir. Vrai si le clic a servi.</summary>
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
            if (Drawing) Skip();
            else if (!Over(_windowRect, at)) Close();
            else if (draw || wear) Act(wear);
            return true;
        }

        private void Refresh()
        {
            Wardrobe wardrobe = _progress.Wardrobe;
            _coins.text = $"Tes pièces : {_progress.Wallet.Coins}";
            bool hidden = Drawing;   // rien ne dévoile le résultat avant l'ouverture
            _tickets.text = hidden ? "Tes tickets : ..." : $"Tes tickets : {wardrobe.Tickets}";
            for (int r = 0; r < _counts.Length && !hidden; r++)
            {
                List<OutfitCatalog.Entry> entries = _catalog.Entries.Where(e => (int)e.Rarity == r).ToList();
                _counts[r].text = $"{entries.Count(e => wardrobe.Owns(e.Outfit))} / {entries.Count}";
            }

            if (_won != null)
            {
                _name.text = _won.Name;
                _result.text = _wonNew ? $"{CapsuleMachine.Name(_won.Rarity)} !" : "Déjà à toi : un ticket de plus";
                _result.color = _wonNew ? _won.Rarity.DisplayColor() : Gold;
            }

            if (!CanWear) _wearSelected = false;
            bool ready = Drawing || CanPay;
            _drawText.text = Drawing ? "Passer" : CanPay ? $"{(_won == null ? "Lancer" : "Relancer")} : {CapsuleMachine.Price} pièces"
                : $"Il te manque {CapsuleMachine.Price - _progress.Wallet.Coins} pièces";
            _drawText.color = ready ? UiSkin.PlaqueText : new Color(0.30f, 0.27f, 0.24f);
            _drawButton.color = !ready ? new Color(0.62f, 0.60f, 0.56f) : _wearSelected ? new Color(0.84f, 0.82f, 0.76f) : Color.white;
            _wearButton.gameObject.SetActive(_won != null && !Drawing);
            _wearText.text = CanWear ? "Enfiler la tenue" : "Tu la portes";
            _wearButton.color = _wearSelected ? Color.white : CanWear ? new Color(0.84f, 0.82f, 0.76f) : new Color(0.62f, 0.60f, 0.56f);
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

            _prompt = UiFactory.Label(root, "Invite", 30, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.60f));
            _prompt.text = $"{KeyNames.Of(Key.E, "E")} : tenter ta chance à la machine";
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -395f), new Vector2(1200f, 50f));
            _prompt.gameObject.SetActive(false);

            Image window = UiFactory.Sliced(root, "Fenêtre de la machine", _skin.Panel, Color.white);
            _window = window.gameObject;
            _windowRect = window.rectTransform;
            UiFactory.Center(_windowRect, Vector2.zero, new Vector2(1820f, 960f));
            UiFactory.TitlePlaque(_windowRect, _skin, "Machine à capsules", 30, new Vector2(0f, 480f), new Vector2(460f, 64f), out _);

            // La scène du tirage, à gauche.
            Image stage = UiFactory.Sliced(_windowRect, "Scène", _skin.Slot, Color.white);
            UiFactory.Center(stage.rectTransform, new Vector2(-440f, 10f), new Vector2(860f, 800f));
            Image back = UiFactory.Plain(stage.rectTransform, "Fond", new Color(0.14f, 0.10f, 0.22f));
            UiFactory.Center(back.rectTransform, Vector2.zero, new Vector2(836f, 776f));
            back.gameObject.AddComponent<RectMask2D>();
            RectTransform scene = back.rectTransform;
            _raysImage = Picture(scene, "Rayons", _rays, Vector2.zero, new Vector2(1240f, 1240f));
            _glowImage = Picture(scene, "Halo", _glow, Vector2.zero, new Vector2(240f, 240f));
            _machine = Picture(scene, "Machine", _idle[0], Vector2.zero, new Vector2(112f, 176f) * MachineScale);
            _coin = Picture(scene, "Pièce", _glow, Vector2.zero, new Vector2(30f, 38f));
            _coin.color = Gold;
            _fisher = Picture(scene, "Pêcheur", null, new Vector2(0f, 60f), new Vector2(288f, 432f));
            _capsule = Picture(scene, "Capsule", _capsules[0], Vector2.zero, new Vector2(80f, 80f));
            _bottom = Picture(scene, "Fond de capsule", _capsules[2], Vector2.zero, new Vector2(384f, 384f));
            _lid = Picture(scene, "Couvercle", _capsules[1], Vector2.zero, new Vector2(384f, 384f));
            for (int i = 0; i < 18; i++)
            {
                Image spark = Picture(scene, "Confetti", null, Vector2.zero, new Vector2(12f, 12f));
                spark.color = i % 3 == 0 ? Color.white : i % 3 == 1 ? Gold : new Color(0.94f, 0.46f, 0.60f);
                _confetti.Add(spark);
            }

            _name = UiFactory.Label(scene, "Nom", 60, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_name);
            UiFactory.Center(_name.rectTransform, new Vector2(0f, -236f), new Vector2(820f, 80f));
            _result = UiFactory.Label(scene, "Résultat", 36, TextAnchor.MiddleCenter, Gold);
            UiFactory.Center(_result.rectTransform, new Vector2(0f, -310f), new Vector2(820f, 50f));
            _ticketImage = Picture(scene, "Ticket", _ticket, new Vector2(300f, 60f), new Vector2(168f, 108f));

            // Les chances et la collection, à droite.
            _coins = UiFactory.TitlePlaque(_windowRect, _skin, string.Empty, 28, new Vector2(255f, 380f), new Vector2(380f, 60f), out _);
            _tickets = UiFactory.TitlePlaque(_windowRect, _skin, string.Empty, 28, new Vector2(665f, 380f), new Vector2(380f, 60f), out _);
            Image board = UiFactory.Sliced(_windowRect, "Chances", _skin.Slot, Color.white);
            UiFactory.Center(board.rectTransform, new Vector2(460f, 85f), new Vector2(800f, 500f));
            Header(board.rectTransform, "Rareté", -180f, 300f, TextAnchor.MiddleLeft);
            Header(board.rectTransform, "Chances", 90f, 180f, TextAnchor.MiddleCenter);
            Header(board.rectTransform, "Tes tenues", 280f, 200f, TextAnchor.MiddleCenter);
            for (int r = 0; r < _counts.Length; r++)
            {
                var rarity = (Rarity)r;
                float y = 128f - r * 78f;
                Picture(board.rectTransform, "Capsule", _capsules[r * 3], new Vector2(-350f, y), new Vector2(64f, 64f));
                Cell(board.rectTransform, CapsuleMachine.Name(rarity), -160f, y, 300f, TextAnchor.MiddleLeft, rarity.DisplayColor());
                Cell(board.rectTransform, $"{CapsuleMachine.Chance(rarity)} %", 90f, y, 180f, TextAnchor.MiddleCenter, Color.white);
                _counts[r] = Cell(board.rectTransform, string.Empty, 280f, y, 200f, TextAnchor.MiddleCenter, Color.white);
            }

            _drawText = UiFactory.TitlePlaque(_windowRect, _skin, string.Empty, 34, new Vector2(460f, -225f), new Vector2(780f, 84f), out RectTransform draw);
            _drawButton = draw.GetComponent<Image>();
            _wearText = UiFactory.TitlePlaque(_windowRect, _skin, string.Empty, 30, new Vector2(460f, -315f), new Vector2(520f, 70f), out RectTransform wear);
            _wearButton = wear.GetComponent<Image>();
            Text note = UiFactory.Label(_windowRect, "Note", 21, TextAnchor.MiddleCenter, Muted);
            note.text = "Un doublon devient un ticket : la couturière les échange contre la tenue de ton choix.";
            UiFactory.Center(note.rectTransform, new Vector2(460f, -380f), new Vector2(860f, 40f));
            Text help = UiFactory.Label(_windowRect, "Aide", 22, TextAnchor.MiddleCenter, Muted);
            help.text = $"{KeyNames.Of(Key.E, "E")}, Espace ou clic : lancer ou passer   •   Gauche / Droite : choisir   •   Échap : fermer";
            UiFactory.Center(help.rectTransform, new Vector2(0f, -440f), new Vector2(1600f, 30f));
            _window.SetActive(false);
        }

        private static Image Picture(RectTransform parent, string name, Sprite sprite, Vector2 at, Vector2 size)
        {
            Image image = UiFactory.Plain(parent, name, Color.white);
            image.sprite = sprite;
            UiFactory.Center(image.rectTransform, at, size);
            return image;
        }

        private static void Header(RectTransform parent, string text, float x, float width, TextAnchor anchor) => Cell(parent, text, x, 200f, width, anchor, Muted, 24);

        private static Text Cell(RectTransform parent, string text, float x, float y, float width, TextAnchor anchor, Color color, int size = 32)
        {
            Text label = UiFactory.Label(parent, "Case", size, anchor, color);
            label.text = text;
            UiFactory.Center(label.rectTransform, new Vector2(x, y), new Vector2(width, 60f));
            return label;
        }
    }
}
