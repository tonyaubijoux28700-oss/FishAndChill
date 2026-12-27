using System;
using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// La fouille d'un fossile sur le bureau de la scientifique : le bloc en grand, le marteau pour la roche dure (un coup
    /// par appui), le pinceau pour la roche friable et la poussière (maintenir et frotter). Taper là où le fossile affleure
    /// le fend ; après trois fissures le marteau est rangé et on finit au pinceau : on ne peut pas tout perdre. Échap ou B
    /// pour revenir : le bloc reste tel quel tant que le jeu est lancé. Règles dans <see cref="FossilBlock"/>.
    /// </summary>
    public sealed class FossilDigGame : MonoBehaviour
    {
        private const float Zoom = 4f;
        private const float CellUnits = Zoom * FossilDigArt.Scale;
        private const float ChipSeconds = 0.55f;
        private const float HitSeconds = 0.18f;

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private UiSkin _skin;
        [SerializeField, Tooltip("Le premier fossile dans sa plaque (texture lisible).")] private Sprite _fossil;
        [SerializeField] private Sprite _hammer;
        [SerializeField] private Sprite _brush;

        private sealed class Chip
        {
            public Image Image;
            public Vector2 Velocity;
            public float Age;
        }

        private readonly List<Chip> _chips = new List<Chip>();
        private readonly System.Random _random = new System.Random();
        private FossilBlock _block;
        private FossilDigArt _art;
        private Texture2D _texture;
        private GameObject _window;
        private RectTransform _area;
        private Image _cursor;
        private Image _hammerSlot;
        private Image _brushSlot;
        private Text _hint;
        private Text _state;
        private Vector2 _at;
        private Vector2 _lastMouse;
        private Vector2 _lastSweep;
        private bool _brushing;
        private bool _finished;
        private float _hitAge = 99f;
        private float _warning;
        private readonly HashSet<string> _told = new HashSet<string>();
        private string _shownHint;
        private int _nextChip;
        private int _openedFrame = -1;
        private Action _whenCleaned;
        // Le bloc de gisement en cours (null : l'ammonite du début).
        private PrehistoricSpecies _species;
        private string _piece;

        /// <summary>Un coup de marteau vient de tomber (même dans le vide).</summary>
        public event Action<HammerHit> Struck;

        /// <summary>Le pinceau frotte.</summary>
        public event Action Brushed;

        /// <summary>Le fossile est entièrement dégagé.</summary>
        public event Action Freed;

        public bool IsOpen => _window != null && _window.activeSelf;

        private void Start() => BuildUi();

        private FossilHunt Hunt => _progress.Fossils;

        /// <summary>Le bloc entamé est toujours à dégager (faux si une autre partie a été chargée).</summary>
        private bool StillThere => _piece == null ? Hunt.Step == FossilStep.Brush : Hunt.Stones.Contains(_piece);

        /// <summary>
        /// Ouvre la fouille de l'ammonite, ou d'un bloc de gisement (<paramref name="piece"/>, morceau de <paramref name="species"/>) ;
        /// <paramref name="whenCleaned"/> est appelé une fois le fossile dégagé et l'écran refermé.
        /// </summary>
        public void Open(Action whenCleaned, PrehistoricSpecies species = null, string piece = null)
        {
            if (IsOpen || _progress == null) return;
            if (_piece != piece) _block = null;
            _species = species;
            _piece = piece;
            if (!StillThere) return;
            _whenCleaned = whenCleaned;
            if (_block == null) NewBlock();
            _brushing = !_block.NeedsHammer;
            _at = new Vector2(FossilDigArt.CellsWide, FossilDigArt.CellsHigh) * 0.5f;
            _lastMouse = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
            _openedFrame = Time.frameCount;
            _told.Clear();
            _shownHint = null;
            _warning = 0f;
            _window.SetActive(true);
            if (_player != null) _player.Locked = true;
            Repaint();
        }

        private void NewBlock()
        {
            _finished = false;
            int number = 1, seed = 11;
            if (_piece != null)
            {
                FossilHunt.SpeciesOf(_piece, out number);
                seed = _piece.Length * 7 + number;
            }

            Texture2D source = (_piece == null ? _fossil : _species.Pieces[number - 1]).texture;
            _art = _piece == null ? new FossilDigArt(source.GetPixels32(), source.width, source.height)
                : FossilDigArt.Fitted(source.GetPixels32(), source.width, source.height);
            _block = new FossilBlock(FossilDigArt.CellsWide, FossilDigArt.CellsHigh, _art.IsFossilCell, seed);
        }

        private void Close()
        {
            _window.SetActive(false);
            if (_player != null) _player.Locked = false;
            if (!_finished) return;
            _block = null;
            Action done = _whenCleaned;
            _whenCleaned = null;
            done?.Invoke();
        }

        private void Update()
        {
            if (!IsOpen)
            {
                // Une autre partie a été chargée : le bloc commencé n'est pas le sien.
                if (_block != null && !StillThere) _block = null;
                return;
            }

            float dt = Time.unscaledDeltaTime;
            MoveCursor(dt);
            AnimateChips(dt);
            _hitAge += dt;
            _warning -= dt;
            if (Time.frameCount != _openedFrame) HandleInput();
            if (!IsOpen) return;
            ShowCursor();
            ShowTexts();
        }

        private void HandleInput()
        {
            Mouse mouse = Mouse.current;
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            bool click = mouse != null && mouse.leftButton.wasPressedThisFrame;
            bool pressed = click || (k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame);
            if (_finished)
            {
                // Le bouton qui frottait encore ne doit pas fermer : il faut un nouvel appui.
                if (pressed || InteractInput.PressedThisFrame() || PauseInput.TogglePressedThisFrame()) Close();
                return;
            }

            if (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame())
            {
                Close();
                return;
            }

            if (click)
            {
                Vector2 p = mouse.position.ReadValue();
                if (Over(_hammerSlot, p)) { Take(false); return; }
                if (Over(_brushSlot, p)) { Take(true); return; }
            }

            bool swap = (mouse != null && (mouse.rightButton.wasPressedThisFrame || Mathf.Abs(mouse.scroll.ReadValue().y) > 0.1f))
                        || (k != null && k.rKey.wasPressedThisFrame) || (g != null && g.buttonWest.wasPressedThisFrame);
            if (swap) Take(!_brushing);

            bool held = (mouse != null && mouse.leftButton.isPressed) || (k != null && k.spaceKey.isPressed) || (g != null && g.buttonSouth.isPressed);
            if (_brushing)
            {
                if (held && (_at - _lastSweep).sqrMagnitude > 4f) Sweep(_at);   // il n'agit qu'en frottant
            }
            else if (pressed)
            {
                Strike(_at);
            }
        }

        private void Take(bool brush) => _brushing = brush || !_block.HammerAllowed;

        /// <summary>Un coup de marteau à cette case (public pour les tests).</summary>
        public HammerHit Strike(Vector2 at)
        {
            if (_block == null || _finished) return HammerHit.Nothing;
            HammerHit hit = _block.Hammer(at);
            _hitAge = 0f;
            Struck?.Invoke(hit);
            if (hit == HammerHit.Nothing) return hit;
            for (int i = 0; i < 9; i++) Throw(at);
            if (hit == HammerHit.Cracked)
            {
                _art.AddCrack(at, _random);
                _warning = 3.5f;
                if (!_block.HammerAllowed) _brushing = true;
            }

            Repaint();
            return hit;
        }

        /// <summary>Un passage de pinceau à cette case (public pour les tests).</summary>
        public void Sweep(Vector2 at)
        {
            if (_block == null || _finished) return;
            _lastSweep = at;
            Brushed?.Invoke();
            if (!_block.Brush(at)) return;
            if (_block.Done)
            {
                _block.Finish();
                _finished = true;
                if (_piece == null) Hunt.CleanFirst(_block.Cracks);
                else Hunt.CleanStone(_piece, _block.Cracks);
                Freed?.Invoke();
            }

            Repaint();
        }

        private void MoveCursor(float dt)
        {
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 screen = mouse.position.ReadValue();
                if ((screen - _lastMouse).sqrMagnitude > 0.5f && RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, screen, null, out Vector2 local))
                {
                    _at = local / CellUnits;
                }

                _lastMouse = screen;
            }

            Vector2 move = Vector2.zero;
            Keyboard k = Keyboard.current;
            if (k != null)
            {
                if (k.wKey.isPressed || k.upArrowKey.isPressed) move.y += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) move.y -= 1f;
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) move.x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) move.x += 1f;
            }

            if (Gamepad.current != null) move += Gamepad.current.leftStick.ReadValue();
            _at += Vector2.ClampMagnitude(move, 1f) * 55f * dt;
            _at = new Vector2(Mathf.Clamp(_at.x, 0f, FossilDigArt.CellsWide), Mathf.Clamp(_at.y, 0f, FossilDigArt.CellsHigh));
        }

        private void ShowCursor()
        {
            _cursor.enabled = !_finished;
            _cursor.sprite = _brushing ? _brush : _hammer;
            RectTransform rect = _cursor.rectTransform;
            rect.pivot = _brushing ? new Vector2(0.5f, 0.25f) : new Vector2(0.06f, 0.88f);   // les soies, ou la pointe du pic
            rect.anchoredPosition = _at * CellUnits;
            float swing = _hitAge < HitSeconds ? Mathf.Sin(_hitAge / HitSeconds * Mathf.PI) : 0f;
            float stroke = (_at - _lastSweep).sqrMagnitude < 9f ? Mathf.Sin(Time.unscaledTime * 18f) * 5f : 0f;
            rect.localRotation = Quaternion.Euler(0f, 0f, _brushing ? -32f + stroke : -14f + swing * 26f);
        }

        private void ShowTexts()
        {
            Color off = new Color(0.5f, 0.5f, 0.55f);
            _hammerSlot.color = !_brushing ? Color.white : off;
            _brushSlot.color = _brushing ? Color.white : off;
            _state.text = $"Dégagé\n{Mathf.FloorToInt(_block.Progress * 100f)} %\n\nFissures\n{_block.Cracks} / {FossilBlock.MaxCracks}";
            string hint = Hint();
            _hint.text = hint;
            if (hint == _shownHint) return;
            _shownHint = hint;
            // Chaque conseil est dit une fois ; les avertissements, à chaque fois.
            if (!_finished && (_told.Add(hint) || _warning > 0f)) Talk.Say(World.LabBuilding.ScientistName, hint);
        }

        private string Hint()
        {
            if (_finished && _piece != null)
            {
                int total = _species.Pieces.Count, found = Hunt.FoundPieces(_species.Id, total);
                string what = total == 1 ? "un fossile entier" : $"{found} / {total} morceaux";
                return $"{_species.DisplayName} : {what}, vieux de {_species.AgeMillionYears} millions d'années !   •   Espace : continuer";
            }

            if (_finished)
            {
                return _block.Cracks == 0 ? "Une ammonite, intacte ! Elle nageait il y a 180 millions d'années.   •   Espace : continuer"
                    : "Une ammonite ! Un peu fendue, mais bien là après 180 millions d'années.   •   Espace : continuer";
            }

            if (_warning > 0f)
            {
                return _block.HammerAllowed ? "Dr Teva : « Aïe, doucement ! Là où le fossile affleure, c'est le pinceau. »"
                    : "Dr Teva : « Je garde le marteau ! Le reste s'effrite, finis au pinceau. »";
            }

            if (!_brushing) return "Dr Teva : « Casse la roche sombre. Dès qu'elle devient claire, passe au pinceau. »";
            return _block.NeedsHammer ? "Dr Teva : « Frotte les gravats clairs et la poussière. Pour la roche sombre, reprends le marteau. »"
                : "Dr Teva : « Plus de roche dure ! Frotte partout, tout doucement. »";
        }

        private void Repaint()
        {
            _texture.SetPixels32(_art.Paint(_block));
            _texture.Apply(false);
        }

        private void Throw(Vector2 cell)
        {
            Chip chip = _chips[_nextChip];
            _nextChip = (_nextChip + 1) % _chips.Count;
            chip.Age = 0f;
            chip.Velocity = new Vector2((float)_random.NextDouble() * 700f - 350f, (float)_random.NextDouble() * 420f + 120f);
            chip.Image.rectTransform.anchoredPosition = cell * CellUnits;
            chip.Image.enabled = true;
        }

        private void AnimateChips(float dt)
        {
            foreach (Chip chip in _chips)
            {
                if (!chip.Image.enabled) continue;
                chip.Age += dt;
                chip.Velocity += Vector2.down * 1900f * dt;
                chip.Image.rectTransform.anchoredPosition += chip.Velocity * dt;
                if (chip.Age > ChipSeconds) chip.Image.enabled = false;
            }
        }

        private static bool Over(Image image, Vector2 p) => RectTransformUtility.RectangleContainsScreenPoint(image.rectTransform, p, null);

        // ---------- Construction ----------

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Interface de la fouille", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 15;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            Vector2 size = new Vector2(FossilDigArt.Width, FossilDigArt.Height) * Zoom;
            Image window = UiFactory.Sliced(root, "Fouille", _skin != null ? _skin.Panel : null, _skin != null ? Color.white : new Color(0.08f, 0.12f, 0.19f));
            _window = window.gameObject;
            UiFactory.Center(window.rectTransform, Vector2.zero, size + new Vector2(380f, 220f));
            UiFactory.TitlePlaque(window.rectTransform, _skin, "La fouille", 34, new Vector2(0f, size.y * 0.5f + 106f), new Vector2(420f, 64f), out _);

            _texture = new Texture2D(FossilDigArt.Width, FossilDigArt.Height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            Image area = UiFactory.Plain(window.rectTransform, "Bloc", Color.white);
            area.sprite = Sprite.Create(_texture, new Rect(0, 0, _texture.width, _texture.height), new Vector2(0.5f, 0.5f), 32f);
            _area = area.rectTransform;
            UiFactory.Center(_area, Vector2.zero, size);
            _area.pivot = Vector2.zero;   // coordonnées depuis le coin bas gauche
            _area.anchoredPosition = new Vector2(-size.x * 0.5f - 145f, 34f - size.y * 0.5f);

            // Les deux outils à droite, l'avancement dessous.
            float column = size.x * 0.5f + 18f;
            _hammerSlot = ToolSlot(window.rectTransform, "Marteau", _hammer, new Vector2(column - 66f, 230f));
            _brushSlot = ToolSlot(window.rectTransform, "Pinceau", _brush, new Vector2(column + 66f, 230f));
            _state = UiFactory.Label(window.rectTransform, "Avancement", 30, TextAnchor.UpperCenter, new Color(1f, 0.92f, 0.60f));
            UiFactory.Center(_state.rectTransform, new Vector2(column, -70f), new Vector2(240f, 280f));

            _hint = UiFactory.Label(window.rectTransform, "Conseil", 26, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Center(_hint.rectTransform, new Vector2(0f, -size.y * 0.5f - 4f), new Vector2(size.x + 320f, 40f));
            Text help = UiFactory.Label(window.rectTransform, "Aide", 20, TextAnchor.MiddleCenter, new Color(0.66f, 0.72f, 0.78f));
            help.text = $"Souris ou {KeyNames.Move} : viser   •   Clic ou Espace : frapper, maintenir pour frotter   •   Clic droit ou {KeyNames.Of(Key.R, "R")} : changer d'outil   •   Échap : revenir";
            UiFactory.Center(help.rectTransform, new Vector2(0f, -size.y * 0.5f - 62f), new Vector2(size.x + 340f, 30f));

            for (int i = 0; i < 36; i++)
            {
                Image chip = UiFactory.Plain(_area, "Éclat", i % 3 == 0 ? new Color(0.64f, 0.57f, 0.47f) : new Color(0.40f, 0.36f, 0.33f));
                chip.rectTransform.anchorMin = chip.rectTransform.anchorMax = Vector2.zero;
                chip.rectTransform.sizeDelta = Vector2.one * (i % 2 == 0 ? 8f : 12f);
                chip.enabled = false;
                _chips.Add(new Chip { Image = chip });
            }

            _cursor = UiFactory.Plain(_area, "Outil en main", Color.white);
            _cursor.rectTransform.anchorMin = _cursor.rectTransform.anchorMax = Vector2.zero;
            _cursor.rectTransform.sizeDelta = new Vector2(192f, 384f);
            _window.SetActive(false);
        }

        private Image ToolSlot(RectTransform parent, string title, Sprite sprite, Vector2 at)
        {
            Image slot = UiFactory.Sliced(parent, title, _skin != null ? _skin.Slot : null, Color.white);
            UiFactory.Center(slot.rectTransform, at, new Vector2(124f, 250f));
            Image picture = UiFactory.Plain(slot.rectTransform, "Dessin", Color.white);
            picture.sprite = sprite;
            picture.preserveAspect = true;
            UiFactory.Center(picture.rectTransform, new Vector2(0f, 14f), new Vector2(96f, 192f));
            Text label = UiFactory.Label(slot.rectTransform, "Nom", 22, TextAnchor.MiddleCenter, Color.white);
            label.text = title;
            UiFactory.Center(label.rectTransform, new Vector2(0f, -98f), new Vector2(120f, 28f));
            return slot;
        }
    }
}
