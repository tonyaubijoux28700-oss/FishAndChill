using FishAndChill.Collection;
using FishAndChill.Pets;
using FishAndChill.Player;
using FishAndChill.Story;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// « Choisis celui qui reste avec toi » : les trois fugitifs côte à côte, l'un marche sur place quand il est choisi.
    /// Gauche / Droite ou souris pour choisir, Espace, E ou clic pour adopter. On ne peut pas repartir sans choisir.
    /// </summary>
    public sealed class PetChoiceMenu : MonoBehaviour
    {
        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.30f);
        private static readonly Color Muted = new Color(0.66f, 0.72f, 0.78f);

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerProgress _progress;

        private readonly PetDefinition[] _pets = new PetDefinition[IslandVisit.Fugitives.Length];
        private readonly Image[] _cards = new Image[IslandVisit.Fugitives.Length];
        private readonly Image[] _portraits = new Image[IslandVisit.Fugitives.Length];
        private readonly Text[] _names = new Text[IslandVisit.Fugitives.Length];
        private GameObject _window;
        private int _selected;
        private int _openedFrame;
        private float _time;

        public bool IsOpen => _window != null && _window.activeSelf;

        /// <summary>L'animal adopté, une fois l'écran refermé.</summary>
        public PetDefinition Chosen { get; private set; }

        public void Open()
        {
            if (_window == null) BuildUi();
            Chosen = null;
            _selected = 0;
            _openedFrame = Time.frameCount;
            _window.SetActive(true);
            Refresh();
        }

        public void Select(int index)
        {
            _selected = Mathf.Clamp(index, 0, _pets.Length - 1);
            _time = 0f;
            Refresh();
        }

        public void Adopt()
        {
            Chosen = _pets[_selected];
            _window.SetActive(false);
        }

        private void Update()
        {
            if (!IsOpen || Time.timeScale <= 0f) return;
            _time += Time.unscaledDeltaTime;
            Sprite[] steps = _pets[_selected].Side;
            _portraits[_selected].sprite = steps[1 + (int)(_time * 6f) % 2];
            if (Time.frameCount == _openedFrame) return;

            Mouse mouse = Mouse.current;
            if (mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 0f || mouse.leftButton.wasPressedThisFrame))
            {
                for (int i = 0; i < _cards.Length; i++)
                {
                    if (!RectTransformUtility.RectangleContainsScreenPoint(_cards[i].rectTransform, mouse.position.ReadValue(), null)) continue;
                    if (i != _selected) Select(i);
                    if (!mouse.leftButton.wasPressedThisFrame) continue;
                    Adopt();
                    return;
                }
            }

            (int dx, _) = IndexInput.NavigationThisFrame();
            if (dx != 0) Select(_selected + dx);
            else if (PauseInput.ConfirmPressedThisFrame() || InteractInput.PressedThisFrame()) Adopt();
        }

        private void Refresh()
        {
            for (int i = 0; i < _pets.Length; i++)
            {
                bool on = i == _selected;
                _cards[i].color = on ? Gold : Color.white;
                _names[i].color = on ? Gold : Color.white;
                _portraits[i].sprite = on ? _pets[i].Side[1] : _pets[i].Idle[0];
            }
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Choix de l'animal - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 13;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Image window = UiFactory.Sliced(canvasObject.GetComponent<RectTransform>(), "Fenêtre", _skin != null ? _skin.Panel : null, Color.white);
            _window = window.gameObject;
            UiFactory.Center(window.rectTransform, Vector2.zero, new Vector2(1440f, 680f));
            UiFactory.TitlePlaque(window.rectTransform, _skin, "Choisis celui qui reste avec toi", 34, new Vector2(0f, 340f), new Vector2(760f, 74f), out _);
            string[] titles = { "Le chat", "La poule", "La tortue" };
            for (int i = 0; i < _pets.Length; i++)
            {
                _pets[i] = _progress.PetCatalog.Find(IslandVisit.Fugitives[i]);
                _cards[i] = UiFactory.Sliced(window.rectTransform, titles[i], _skin != null ? _skin.Slot : null, Color.white);
                RectTransform card = _cards[i].rectTransform;
                UiFactory.Center(card, new Vector2((i - 1) * 440f, 15f), new Vector2(410f, 480f));
                _portraits[i] = UiFactory.Plain(card, "Portrait", Color.white);
                _portraits[i].preserveAspect = true;
                UiFactory.Center(_portraits[i].rectTransform, new Vector2(0f, 85f), new Vector2(260f, 234f));
                _names[i] = UiFactory.Label(card, "Nom", 40, TextAnchor.MiddleCenter, Color.white);
                UiFactory.Bold(_names[i]);
                _names[i].text = titles[i];
                UiFactory.Center(_names[i].rectTransform, new Vector2(0f, -70f), new Vector2(380f, 60f));
                Text bonus = UiFactory.Label(card, "Bonus", 26, TextAnchor.UpperCenter, Color.white);
                bonus.horizontalOverflow = HorizontalWrapMode.Wrap;
                bonus.text = _pets[i].BonusText;
                UiFactory.Center(bonus.rectTransform, new Vector2(0f, -165f), new Vector2(350f, 120f));
            }

            Text help = UiFactory.Label(window.rectTransform, "Aide", 26, TextAnchor.MiddleCenter, Muted);
            help.text = "Gauche / Droite : choisir   •   Espace : adopter";
            UiFactory.Center(help.rectTransform, new Vector2(0f, -285f), new Vector2(1300f, 40f));
            _window.SetActive(false);
        }
    }
}
