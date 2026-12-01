using System.Collections.Generic;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// L'observation en mer du haut du phare. Au pied du phare, en poussant vers sa porte, on monte sur la galerie :
    /// le large s'ouvre en plein écran (ciel du jour, du soir ou de la nuit), balustrade et longue-vue au premier plan.
    /// Gauche / Droite balaient l'horizon ; Espace (clic, A) met l'œil à la longue-vue, qui grossit quatre fois ;
    /// Échap (B) fait redescendre. Au large passent des troupeaux de baleines à bosse (<see cref="WhaleHerd"/>) : pur
    /// spectacle, sans effet sur la pêche. Dessins : <c>Editor/LookoutArt</c>, affichés à 4 pixels d'écran par pixel.
    /// </summary>
    public sealed class LighthouseLookout : MonoBehaviour
    {
        private const float Scale = 4f;
        private const float ViewWidth = 480f;
        private const float ViewHeight = 270f;
        private const float Horizon = 150f;
        private const float ScopeHorizon = 228f;
        private const float PanSpeed = 110f;

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private UiSkin _skin;
        [SerializeField] private Lighthouse _lighthouse;

        [Header("Dessins")]
        [SerializeField, Tooltip("Le large vu de la galerie : jour, soir, nuit (960×270).")] private Sprite[] _panoramas = new Sprite[3];
        [SerializeField, Tooltip("La mer dans la longue-vue : jour, soir, nuit (480×270, se répète en largeur).")] private Sprite[] _scopeSeas = new Sprite[3];
        [SerializeField, Tooltip("Balustrade et longue-vue au premier plan (480×270).")] private Sprite _gallery;
        [SerializeField, Tooltip("Cercle de la longue-vue (480×270).")] private Sprite _scopeMask;
        [SerializeField, Tooltip("Baleine de près, une image par pose (ordre de WhalePose), pied au milieu en bas.")] private Sprite[] _whaleNear = new Sprite[12];
        [SerializeField, Tooltip("Les mêmes, réduites quatre fois (vues du large).")] private Sprite[] _whaleFar = new Sprite[12];

        private GameObject _window;
        private RectTransform _panorama;
        private Image _panoramaImage;
        private GameObject _scope;
        private RawImage _scopeSea;
        private RectTransform _nearLayer;
        private Text _prompt;
        private readonly List<Image> _farImages = new List<Image>();
        private readonly List<Image> _nearImages = new List<Image>();
        private readonly List<WhaleSight> _sights = new List<WhaleSight>();

        private float _pan;
        private bool _scoped;
        private int _light;
        private int _openedFrame = -1;
        private WhaleHerd _herd;
        private float _nextHerd;
        private int _herdSeed;

        public bool IsOpen => _window != null && _window.activeSelf;

        private void Start()
        {
            if (_lighthouse == null) _lighthouse = FindAnyObjectByType<Lighthouse>();
            if (_cycle == null) _cycle = FindAnyObjectByType<DayNightCycle>();
            _herdSeed = System.Environment.TickCount;
            BuildUi();
        }

        private void Update()
        {
            if (IsOpen)
            {
                UpdateView();
                return;
            }

            bool atDoor = AtDoor;
            _prompt.gameObject.SetActive(atDoor);
            if (atDoor && _player.LastInput.y > 0.5f)
            {
                Open();
            }
        }

        /// <summary>Juste devant la porte du phare, dehors, rien d'autre en cours.</summary>
        private bool AtDoor
        {
            get
            {
                if (_lighthouse == null || _player == null || _player.Locked || InteriorBuilding.Occupied != null) return false;
                Vector2 foot = _lighthouse.transform.position;
                Vector2 feet = _player.transform.position;
                return Mathf.Abs(feet.x - foot.x) < 0.8f && feet.y < foot.y - 0.05f && feet.y > foot.y - 0.95f;
            }
        }

        /// <summary>Monte en haut du phare. Public pour les essais.</summary>
        public void Open()
        {
            _openedFrame = Time.frameCount;
            _light = LightOf(_cycle != null ? _cycle.Hour : 12f);
            _panoramaImage.sprite = _panoramas[_light];
            _scopeSea.texture = _scopeSeas[_light] != null ? _scopeSeas[_light].texture : null;
            if (_scopeSea.texture != null) _scopeSea.texture.wrapMode = TextureWrapMode.Repeat;
            Color tint = _light == 2 ? new Color(0.55f, 0.62f, 0.85f) : _light == 1 ? new Color(1f, 0.86f, 0.82f) : Color.white;
            foreach (Image image in _farImages) image.color = tint;
            foreach (Image image in _nearImages) image.color = tint;

            _pan = (960f - ViewWidth) * 0.5f;
            _scoped = false;
            _scope.SetActive(false);
            _prompt.gameObject.SetActive(false);
            if (_herd == null) _nextHerd = 2f + Random.value * 4f;
            _window.SetActive(true);
            _player.Locked = true;
        }

        /// <summary>Redescend au pied du phare.</summary>
        public void Close()
        {
            _window.SetActive(false);
            if (_player != null)
            {
                _player.Locked = false;
            }
        }

        /// <summary>0 jour, 1 lever ou coucher du soleil, 2 nuit.</summary>
        public static int LightOf(float hour)
        {
            if (hour >= 7f && hour < 17.5f) return 0;
            if ((hour >= 17.5f && hour < 20f) || (hour >= 5.5f && hour < 7f)) return 1;
            return 2;
        }

        private void UpdateView()
        {
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            bool justOpened = Time.frameCount == _openedFrame;
            if (!justOpened && ((k != null && k.escapeKey.wasPressedThisFrame) || (g != null && g.buttonEast.wasPressedThisFrame)))
            {
                Close();
                return;
            }

            if (!justOpened && ((k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame)
                || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)))
            {
                _scoped = !_scoped;
                _scope.SetActive(_scoped);
            }

            float move = 0f;
            if (k != null)
            {
                if (k.leftArrowKey.isPressed || k.aKey.isPressed) move -= 1f;
                if (k.rightArrowKey.isPressed || k.dKey.isPressed) move += 1f;
            }

            if (g != null) move += g.leftStick.ReadValue().x;
            move = Mathf.Clamp(move, -1f, 1f);
            _pan = Mathf.Clamp(_pan + move * PanSpeed * (_scoped ? 0.25f : 1f) * Time.deltaTime, 0f, 960f - ViewWidth);
            _panorama.anchoredPosition = new Vector2(-_pan * Scale, 0f);
            _scopeSea.uvRect = new Rect(_pan * Scale / ViewWidth, 0f, 1f, 1f);

            // Troupeau : un premier peu après l'arrivée, puis un autre de temps en temps.
            if (_herd == null)
            {
                _nextHerd -= Time.deltaTime;
                if (_nextHerd <= 0f) _herd = new WhaleHerd(_herdSeed++, 960f, Horizon, _pan, _pan + ViewWidth);
            }
            else
            {
                _herd.Update(Time.deltaTime);
                if (_herd.IsOver)
                {
                    _herd = null;
                    _nextHerd = 25f + Random.value * 30f;
                }
            }

            if (_herd != null) _herd.Sights(_sights);
            else _sights.Clear();
            ShowWhales();
        }

        private void ShowWhales()
        {
            float center = _pan + ViewWidth * 0.5f;
            for (int i = 0; i < _farImages.Count; i++)
            {
                bool on = i < _sights.Count && _sights[i].Pose != WhalePose.None;
                _farImages[i].enabled = on;
                _nearImages[i].enabled = on && _scoped;
                if (!on) continue;
                WhaleSight sight = _sights[i];
                Place(_farImages[i], _whaleFar[(int)sight.Pose], new Vector2(sight.X, sight.Y), sight.FacingRight);
                var near = new Vector2(ViewWidth * 0.5f + (sight.X - center) * 4f, ScopeHorizon - (Horizon - sight.Y) * 4f);
                if (_scoped) Place(_nearImages[i], _whaleNear[(int)sight.Pose], near, sight.FacingRight);
            }
        }

        private static void Place(Image image, Sprite sprite, Vector2 foot, bool facingRight)
        {
            image.sprite = sprite;
            if (sprite == null) return;
            RectTransform rect = image.rectTransform;
            rect.sizeDelta = sprite.rect.size * Scale;
            rect.anchoredPosition = foot * Scale;
            rect.localScale = new Vector3(facingRight ? 1f : -1f, 1f, 1f);
        }

        // ---------- Construction ----------

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Interface du phare", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 15;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            _prompt = UiFactory.Label(root, "Invite phare", 32, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_prompt);
            _prompt.text = $"{KeyNames.Of(Key.W, "Z")} : monter en haut du phare";
            UiFactory.Place(_prompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(900f, 50f));
            _prompt.gameObject.SetActive(false);

            Image back = UiFactory.Plain(root, "Phare", Color.black);
            UiFactory.Stretch(back.rectTransform);
            back.raycastTarget = true;
            _window = back.gameObject;

            Image view = UiFactory.Plain(back.rectTransform, "Vue", Color.black);
            UiFactory.Center(view.rectTransform, Vector2.zero, new Vector2(ViewWidth * Scale, ViewHeight * Scale));
            view.gameObject.AddComponent<RectMask2D>();
            RectTransform viewRect = view.rectTransform;

            _panoramaImage = UiFactory.Plain(viewRect, "Le large", Color.white);
            _panorama = _panoramaImage.rectTransform;
            Corner(_panorama, new Vector2(960f, ViewHeight) * Scale);
            for (int i = 0; i < 24; i++) _farImages.Add(WhaleImage(_panorama, "Baleine au loin"));

            Image gallery = UiFactory.Plain(viewRect, "Galerie", Color.white);
            gallery.sprite = _gallery;
            Corner(gallery.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);

            Image scope = UiFactory.Plain(viewRect, "Longue-vue", Color.clear);
            Corner(scope.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);
            _scope = scope.gameObject;
            var seaObject = new GameObject("Mer de près", typeof(RectTransform), typeof(RawImage));
            seaObject.transform.SetParent(scope.rectTransform, false);
            _scopeSea = seaObject.GetComponent<RawImage>();
            _scopeSea.raycastTarget = false;
            Corner(_scopeSea.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);
            var near = new GameObject("Baleines de près", typeof(RectTransform));
            near.transform.SetParent(scope.rectTransform, false);
            _nearLayer = near.GetComponent<RectTransform>();
            Corner(_nearLayer, new Vector2(ViewWidth, ViewHeight) * Scale);
            for (int i = 0; i < 24; i++) _nearImages.Add(WhaleImage(_nearLayer, "Baleine de près"));
            Image mask = UiFactory.Plain(scope.rectTransform, "Cercle", Color.white);
            mask.sprite = _scopeMask;
            Corner(mask.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);

            Text help = UiFactory.Label(back.rectTransform, "Aide", 26, TextAnchor.MiddleCenter, new Color(0.86f, 0.88f, 0.92f));
            help.text = "Gauche / Droite : regarder   •   Espace : longue-vue   •   Échap : redescendre";
            UiFactory.Place(help.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(0f, 40f));

            _window.SetActive(false);
        }

        /// <summary>Calé en bas à gauche de son parent (coordonnées en pixels d'écran depuis ce coin).</summary>
        private static void Corner(RectTransform rect, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }

        private static Image WhaleImage(RectTransform parent, string name)
        {
            Image image = UiFactory.Plain(parent, name, Color.white);
            RectTransform rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0f);
            image.enabled = false;
            return image;
        }
    }
}
