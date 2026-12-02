using System.Collections.Generic;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// L'observation en mer du haut du phare. Sur la galerie (<see cref="LighthouseTop"/>), devant la longue-vue, E met
    /// l'œil à la lunette : la mer grossie quatre fois dans un cercle de laiton. Espace (clic, A) relève la tête pour voir
    /// tout le large (balustrade au premier plan), Gauche / Droite balaient l'horizon, Échap (B) fait reculer.
    /// La mer bouge (vagues qui glissent), des mouettes passent, le vent souffle par rafales, et au large passent des
    /// troupeaux de baleines à bosse (<see cref="WhaleHerd"/>) : pur spectacle, sans effet sur la pêche.
    /// Dessins : <c>Editor/LookoutArt</c>, affichés à 4 pixels d'écran par pixel.
    /// </summary>
    public sealed class LighthouseLookout : MonoBehaviour
    {
        private const float Scale = 4f;
        private const float ViewWidth = 480f;
        private const float ViewHeight = 270f;
        private const float PanoramaWidth = 960f;
        private const float Horizon = 150f;
        private const float ScopeHorizon = 228f;
        private const float PanSpeed = 110f;
        private const int SeaFrames = 4;
        private const float SeaFrameTime = 0.28f;

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private UiSkin _skin;

        [Header("Dessins")]
        [SerializeField, Tooltip("Le large vu de la galerie : 4 images par lumière (jour, soir, nuit), 960×270.")] private Sprite[] _panoramas = new Sprite[12];
        [SerializeField, Tooltip("La mer dans la longue-vue : 4 images par lumière (jour, soir, nuit), 480×270.")] private Sprite[] _scopeSeas = new Sprite[12];
        [SerializeField, Tooltip("Balustrade et longue-vue au premier plan (480×270).")] private Sprite _gallery;
        [SerializeField, Tooltip("Cercle de la longue-vue (480×270).")] private Sprite _scopeMask;
        [SerializeField, Tooltip("Baleine de près, toutes les images (ordre de WhaleHerd.IndexOf), pied au milieu en bas.")] private Sprite[] _whaleNear = new Sprite[0];
        [SerializeField, Tooltip("Les mêmes, réduites quatre fois (vues du large).")] private Sprite[] _whaleFar = new Sprite[0];
        [SerializeField, Tooltip("Mouette en vol, 3 images (vue de loin).")] private Sprite[] _gull = new Sprite[3];
        [SerializeField, Tooltip("Mouette en vol, 3 images (vue à la longue-vue).")] private Sprite[] _gullBig = new Sprite[3];
        [SerializeField, Tooltip("Trait de vent (48×5).")] private Sprite _wind;
        [SerializeField, Tooltip("Goutte de pluie en biais (3×10).")] private Sprite _rainDrop;
        [SerializeField, Tooltip("L'ombre de la légende (Tuna) qui ondule sous la surface, 4 images, pied au milieu en bas.")] private Sprite[] _legendNear = new Sprite[0];
        [SerializeField, Tooltip("La même, réduite quatre fois (vue du large).")] private Sprite[] _legendFar = new Sprite[0];
        [SerializeField] private WeatherSystem _weather;

        private sealed class Flyer
        {
            public Image Image;
            public Vector2 Position;   // pixels de la vue (ou du panorama pour les mouettes du large)
            public float Speed;
            public float Age;
            public float Life;
            public bool Active;
        }

        private GameObject _window;
        private RectTransform _panorama;
        private Image _panoramaImage;
        private GameObject _scope;
        private Image _scopeSeaImage;
        private Image _scopeSeaTwin;
        private RectTransform _scopeSea;
        private Text _prompt;
        private readonly List<Image> _farImages = new List<Image>();
        private readonly List<Image> _nearImages = new List<Image>();
        private readonly List<WhaleSight> _sights = new List<WhaleSight>();
        private readonly List<Flyer> _farGulls = new List<Flyer>();
        private readonly List<Flyer> _nearGulls = new List<Flyer>();
        private readonly List<Flyer> _farWind = new List<Flyer>();
        private readonly List<Flyer> _nearWind = new List<Flyer>();
        private readonly List<Flyer> _rain = new List<Flyer>();
        private Image _fog;
        private Image _galleryImage;
        private Image _scopeMaskImage;
        private RectTransform _weatherLayer;

        private float _pan;
        private bool _scoped;
        private int _light;
        private int _openedFrame = -1;
        private WhaleHerd _herd;
        private float _nextHerd;
        private int _herdSeed;
        private float _seaClock;
        private float _nextGull;
        private float _nextGust;
        private Image _shadowFar;
        private Image _shadowNear;
        private Text _thought;
        private float _shadowClock = -1f;
        private float _shadowX;
        private float _thoughtTimer;

        public bool IsOpen => _window != null && _window.activeSelf;

        private void Start()
        {
            if (_cycle == null) _cycle = FindAnyObjectByType<DayNightCycle>();
            if (_weather == null) _weather = FindAnyObjectByType<WeatherSystem>();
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

            bool atScope = LighthouseTop.PlayerAtScope;
            _prompt.gameObject.SetActive(atScope);
            if (atScope && InteractInput.PressedThisFrame())
            {
                Open();
            }
        }

        /// <summary>Met l'œil à la longue-vue. Public pour les essais.</summary>
        public void Open()
        {
            _openedFrame = Time.frameCount;
            _light = LightOf(_cycle != null ? _cycle.Hour : 12f);
            Color tint = _light == 2 ? new Color(0.55f, 0.62f, 0.85f) : _light == 1 ? new Color(1f, 0.86f, 0.82f) : Color.white;
            foreach (Image image in _farImages) image.color = tint;
            foreach (Image image in _nearImages) image.color = tint;

            _pan = (PanoramaWidth - ViewWidth) * 0.5f;
            SetScoped(true);
            _prompt.gameObject.SetActive(false);
            if (_herd == null) _nextHerd = 2f + Random.value * 4f;
            _nextGull = 3f + Random.value * 5f;
            _nextGust = 4f + Random.value * 6f;
            // Étape du phare de l'introduction : la nuit, une ombre immense passe au large, une seule fois.
            _shadowClock = _light == 2 && Story.IntroQuest.ShadowDue ? -(3f + Random.value * 2f) : float.NaN;
            _thoughtTimer = 0f;
            _thought.gameObject.SetActive(false);
            _window.SetActive(true);
            _player.Locked = true;
            ShowSea();
        }

        /// <summary>Recule de la longue-vue.</summary>
        public void Close()
        {
            _window.SetActive(false);
            if (_player != null) _player.Locked = false;
        }

        /// <summary>0 jour, 1 lever ou coucher du soleil, 2 nuit.</summary>
        public static int LightOf(float hour)
        {
            if (hour >= 7f && hour < 17.5f) return 0;
            if ((hour >= 17.5f && hour < 20f) || (hour >= 5.5f && hour < 7f)) return 1;
            return 2;
        }

        private void SetScoped(bool scoped)
        {
            _scoped = scoped;
            _scope.SetActive(scoped);
            // La pluie tombe devant ce qu'on regarde : dans la lunette (sous la bague), ou devant la balustrade.
            if (scoped)
            {
                _weatherLayer.SetParent(_scope.transform, false);
                _scopeMaskImage.transform.SetAsLastSibling();   // le cercle reste par-dessus, même si la lunette est rouverte
            }
            else
            {
                _weatherLayer.SetParent(_scope.transform.parent, false);
                _weatherLayer.SetAsLastSibling();
            }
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
                SetScoped(!_scoped);
            }

            float move = 0f;
            if (k != null)
            {
                if (k.leftArrowKey.isPressed || k.aKey.isPressed) move -= 1f;
                if (k.rightArrowKey.isPressed || k.dKey.isPressed) move += 1f;
            }

            if (g != null) move += g.leftStick.ReadValue().x;
            move = Mathf.Clamp(move, -1f, 1f);
            float dt = Time.deltaTime;
            _pan = Mathf.Clamp(_pan + move * PanSpeed * (_scoped ? 0.25f : 1f) * dt, 0f, PanoramaWidth - ViewWidth);
            _panorama.anchoredPosition = new Vector2(-_pan * Scale, 0f);

            _seaClock += dt;
            ShowSea();
            UpdateHerd(dt);
            UpdateGulls(dt);
            UpdateWind(dt);
            UpdateWeather(dt);
            UpdateShadow(dt);
        }

        /// <summary>La mer qui bouge : images en boucle, et la mer de la lunette qui suit le regard en défilant.</summary>
        private void ShowSea()
        {
            int step = Mathf.FloorToInt(_seaClock / SeaFrameTime);
            int swell = step % 6;
            int wide = swell < 4 ? swell : 6 - swell;   // aller-retour : 0 1 2 3 2 1
            _panoramaImage.sprite = _panoramas[_light * SeaFrames + wide];
            _scopeSeaImage.sprite = _scopeSeaTwin.sprite = _scopeSeas[_light * SeaFrames + step % SeaFrames];
            // Deux mers de lunette côte à côte, décalées selon le regard (la mer se raccorde en largeur).
            float shift = Mathf.Repeat(_pan * Scale, ViewWidth);
            _scopeSea.anchoredPosition = new Vector2(-shift * Scale, 0f);
        }

        private void UpdateHerd(float dt)
        {
            if (_herd == null)
            {
                _nextHerd -= dt;
                if (_nextHerd <= 0f) _herd = new WhaleHerd(_herdSeed++, PanoramaWidth, Horizon, _pan, _pan + ViewWidth);
            }
            else
            {
                _herd.Update(dt);
                if (_herd.IsOver)
                {
                    _herd = null;
                    _nextHerd = 25f + Random.value * 30f;
                }
            }

            if (_herd != null) _herd.Sights(_sights);
            else _sights.Clear();

            float center = _pan + ViewWidth * 0.5f;
            for (int i = 0; i < _farImages.Count; i++)
            {
                bool on = i < _sights.Count;
                _farImages[i].enabled = on;
                _nearImages[i].enabled = on && _scoped;
                if (!on) continue;
                WhaleSight sight = _sights[i];
                int index = Mathf.Clamp(sight.Index, 0, _whaleFar.Length - 1);
                Place(_farImages[i], _whaleFar[index], new Vector2(sight.X, sight.Y), sight.FacingRight);
                var near = new Vector2(ViewWidth * 0.5f + (sight.X - center) * 4f, ScopeHorizon - (Horizon - sight.Y) * 4f);
                if (_scoped) Place(_nearImages[i], _whaleNear[index], near, sight.FacingRight);
            }
        }


        private const float ShadowTime = 16f;
        private const float ShadowSpeed = 9f;

        /// <summary>
        /// L'ombre de Tuna (étape du phare de l'introduction) : une longue forme sombre ondule au large, de gauche à droite,
        /// sans qu'on voie la tête ni la queue, puis s'enfonce. Ensuite une pensée, et l'étape est vue.
        /// </summary>
        private void UpdateShadow(float dt)
        {
            if (_thoughtTimer > 0f)
            {
                _thoughtTimer -= dt;
                if (_thoughtTimer <= 0f) _thought.gameObject.SetActive(false);
            }

            bool on = false;
            if (!float.IsNaN(_shadowClock))
            {
                float before = _shadowClock;
                _shadowClock += dt;
                if (before < 0f && _shadowClock >= 0f) _shadowX = _pan + ViewWidth * 0.5f - ShadowTime * ShadowSpeed * 0.45f;
                if (before < ShadowTime * 0.3f && _shadowClock >= ShadowTime * 0.3f) Story.IntroQuest.MarkLegendSeen();   // vue, même si on recule avant la fin
                if (_shadowClock >= ShadowTime)
                {
                    _shadowClock = float.NaN;
                    Story.IntroQuest.MarkLegendSeen();
                    _thought.gameObject.SetActive(true);
                    _thoughtTimer = 6f;
                }
                else if (_shadowClock >= 0f && _legendNear.Length > 0 && _legendFar.Length > 0)
                {
                    on = true;
                    float t = _shadowClock / ShadowTime;
                    float x = _shadowX + _shadowClock * ShadowSpeed;
                    float y = Horizon - 44f - Mathf.Sin(t * Mathf.PI * 2f) * 2f;
                    int frame = Mathf.FloorToInt(_shadowClock / 0.3f) % _legendNear.Length;
                    var color = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Sin(t * Mathf.PI) * 1.8f));
                    _shadowFar.color = _shadowNear.color = color;
                    Place(_shadowFar, _legendFar[frame % _legendFar.Length], new Vector2(x, y), true);
                    float center = _pan + ViewWidth * 0.5f;
                    Place(_shadowNear, _legendNear[frame], new Vector2(ViewWidth * 0.5f + (x - center) * 4f, ScopeHorizon - (Horizon - y) * 4f), true);
                }
            }

            _shadowFar.enabled = on;
            _shadowNear.enabled = on && _scoped;
        }
        /// <summary>Mouettes : de temps en temps une à trois traversent le ciel du large, ou passent devant la lunette. Pas la nuit.</summary>
        private void UpdateGulls(float dt)
        {
            if (_light != 2 && (_weather == null || _weather.Rain < 0.3f))
            {
                _nextGull -= dt;
                if (_nextGull <= 0f)
                {
                    _nextGull = 6f + Random.value * 9f;
                    bool right = Random.value < 0.5f;
                    int count = 1 + Random.Range(0, 3);
                    for (int i = 0; i < count; i++)
                    {
                        // Au large (coordonnées du panorama, près de ce qu'on regarde).
                        Launch(_farGulls, new Vector2(right ? _pan - 20f - i * 14f : _pan + ViewWidth + 20f + i * 14f, 175f + Random.value * 70f + i * 4f),
                            (right ? 1f : -1f) * (26f + Random.value * 10f), 30f);
                        // Dans la lunette, plus grande et plus vive.
                        if (Random.value < 0.6f)
                        {
                            Launch(_nearGulls, new Vector2(right ? -60f - i * 40f : ViewWidth + 60f + i * 40f, 150f + Random.value * 90f),
                                (right ? 1f : -1f) * (70f + Random.value * 30f), 12f);
                        }
                    }
                }
            }

            FlyGulls(_farGulls, _gull, dt, true);
            FlyGulls(_nearGulls, _gullBig, dt, _scoped);
        }

        private void FlyGulls(List<Flyer> gulls, Sprite[] frames, float dt, bool visible)
        {
            foreach (Flyer gull in gulls)
            {
                if (!gull.Active) continue;
                gull.Age += dt;
                gull.Position += new Vector2(gull.Speed * dt, Mathf.Sin(gull.Age * 1.7f) * 4f * dt);
                if (gull.Age > gull.Life)
                {
                    gull.Active = false;
                    gull.Image.enabled = false;
                    continue;
                }

                // Battements : haut, à plat, bas, à plat… avec de petites glissades ailes à plat.
                int beat = Mathf.FloorToInt(gull.Age * 7f) % 8;
                int frame = beat >= 6 ? 1 : beat % 4 == 3 ? 1 : beat % 4 == 2 ? 2 : beat % 4 == 1 ? 1 : 0;
                gull.Image.enabled = visible;
                Place(gull.Image, frames[frame], gull.Position, gull.Speed > 0f);
            }
        }

        /// <summary>Le vent : de temps en temps une rafale de traits d'air pâles qui filent au-dessus de l'eau.</summary>
        private void UpdateWind(float dt)
        {
            _nextGust -= dt;
            if (_nextGust <= 0f)
            {
                _nextGust = 7f + Random.value * 10f;
                bool right = Random.value < 0.5f;
                int count = 3 + Random.Range(0, 4);
                for (int i = 0; i < count; i++)
                {
                    float speed = (right ? 1f : -1f) * (150f + Random.value * 60f);
                    Launch(_farWind, new Vector2(Random.value * ViewWidth, 90f + Random.value * 150f), speed, 1.2f + Random.value * 0.8f);
                    Launch(_nearWind, new Vector2(Random.value * ViewWidth, 40f + Random.value * 200f), speed * 1.6f, 1f + Random.value * 0.6f);
                }
            }

            foreach ((List<Flyer> list, bool visible) in new[] { (_farWind, true), (_nearWind, _scoped) })
            {
                foreach (Flyer gust in list)
                {
                    if (!gust.Active) continue;
                    gust.Age += dt;
                    gust.Position.x += gust.Speed * dt;
                    if (gust.Age > gust.Life)
                    {
                        gust.Active = false;
                        gust.Image.enabled = false;
                        continue;
                    }

                    float t = gust.Age / gust.Life;
                    gust.Image.enabled = visible;
                    gust.Image.color = new Color(1f, 1f, 1f, Mathf.Sin(t * Mathf.PI) * (_light == 2 ? 0.35f : 0.7f));
                    Place(gust.Image, _wind, gust.Position, gust.Speed > 0f);
                }
            }
        }

        /// <summary>La météo du dehors : ciel assombri, éclairs, pluie en biais, brume.</summary>
        private void UpdateWeather(float dt)
        {
            float rain = _weather != null ? Mathf.Clamp01(_weather.Rain + _weather.Epic) : 0f;
            Color tint = _weather != null ? _weather.Tint : Color.white;
            tint.a = 1f;
            float flash = _weather != null ? _weather.Flash : 0f;
            Color look = Color.Lerp(tint, Color.white, flash * 0.8f);
            _panoramaImage.color = _scopeSeaImage.color = _scopeSeaTwin.color = look;
            _galleryImage.color = Color.Lerp(look, Color.white, 0.3f);
            _fog.color = new Color(0.86f, 0.88f, 0.92f, _weather != null ? Mathf.Clamp01(_weather.Fog) * 0.55f : 0f);

            int wanted = Mathf.RoundToInt(_rain.Count * rain);
            for (int i = 0; i < _rain.Count; i++)
            {
                Flyer drop = _rain[i];
                if (!drop.Active)
                {
                    if (i >= wanted) continue;
                    drop.Active = true;
                    drop.Position = new Vector2(Random.value * (ViewWidth + 60f), ViewHeight + Random.value * ViewHeight);
                    drop.Speed = 320f + Random.value * 120f;
                }

                drop.Position += new Vector2(-0.3f, -1f) * drop.Speed * dt;
                if (drop.Position.y < -12f)
                {
                    drop.Active = false;
                    drop.Image.enabled = false;
                    continue;
                }

                drop.Image.enabled = true;
                drop.Image.color = new Color(0.82f, 0.90f, 1f, 0.6f);
                Place(drop.Image, _rainDrop, drop.Position, true);
            }
        }

        private static void Launch(List<Flyer> pool, Vector2 position, float speed, float life)
        {
            foreach (Flyer flyer in pool)
            {
                if (flyer.Active) continue;
                flyer.Active = true;
                flyer.Position = position;
                flyer.Speed = speed;
                flyer.Age = 0f;
                flyer.Life = life;
                return;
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

            _prompt = UiFactory.Label(root, "Invite longue-vue", 32, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_prompt);
            _prompt.text = "E : regarder dans la longue-vue";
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

            // Le large, à l'œil nu.
            _panoramaImage = UiFactory.Plain(viewRect, "Le large", Color.white);
            _panorama = _panoramaImage.rectTransform;
            Corner(_panorama, new Vector2(PanoramaWidth, ViewHeight) * Scale);
            _shadowFar = NewImage(_panorama, "Ombre au loin");
            for (int i = 0; i < 24; i++) _farImages.Add(NewImage(_panorama, "Baleine au loin"));
            for (int i = 0; i < 6; i++) _farGulls.Add(new Flyer { Image = NewImage(_panorama, "Mouette au loin") });
            RectTransform wideWind = Layer(viewRect, "Vent");
            for (int i = 0; i < 10; i++) _farWind.Add(new Flyer { Image = NewImage(wideWind, "Rafale") });
            _galleryImage = UiFactory.Plain(viewRect, "Galerie", Color.white);
            _galleryImage.sprite = _gallery;
            Corner(_galleryImage.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);

            // La longue-vue : mer de près (deux bandes côte à côte pour défiler sans fin), baleines, mouettes, vent, cercle.
            RectTransform scope = Layer(viewRect, "Longue-vue");
            Image scopeBack = scope.gameObject.AddComponent<Image>();
            scopeBack.color = Color.black;
            _scope = scope.gameObject;
            _scopeSea = Layer(scope, "Mer de près");
            _scopeSea.sizeDelta = new Vector2(ViewWidth * 2f, ViewHeight) * Scale;
            _scopeSeaImage = UiFactory.Plain(_scopeSea, "Mer", Color.white);
            Corner(_scopeSeaImage.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);
            _scopeSeaTwin = UiFactory.Plain(_scopeSea, "Mer (suite)", Color.white);
            Corner(_scopeSeaTwin.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);
            _scopeSeaTwin.rectTransform.anchoredPosition = new Vector2(ViewWidth * Scale, 0f);
            RectTransform near = Layer(scope, "Baleines de près");
            _shadowNear = NewImage(near, "Ombre de près");
            for (int i = 0; i < 24; i++) _nearImages.Add(NewImage(near, "Baleine de près"));
            for (int i = 0; i < 6; i++) _nearGulls.Add(new Flyer { Image = NewImage(near, "Mouette de près") });
            for (int i = 0; i < 10; i++) _nearWind.Add(new Flyer { Image = NewImage(near, "Rafale de près") });
            // Pluie et brume, par-dessus le large comme la lunette (sous le cercle de laiton).
            RectTransform weather = Layer(viewRect, "Météo");
            for (int i = 0; i < 90; i++) _rain.Add(new Flyer { Image = NewImage(weather, "Goutte") });
            _fog = UiFactory.Plain(weather, "Brume", new Color(0.86f, 0.88f, 0.92f, 0f));
            Corner(_fog.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);
            _weatherLayer = weather;

            Image mask = UiFactory.Plain(scope, "Cercle", Color.white);
            _scopeMaskImage = mask;
            mask.sprite = _scopeMask;
            Corner(mask.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);

            Text help = UiFactory.Label(back.rectTransform, "Aide", 26, TextAnchor.MiddleCenter, new Color(0.86f, 0.88f, 0.92f));
            help.text = "Gauche / Droite : regarder   •   Espace : longue-vue ou large   •   Échap : reculer";
            UiFactory.Place(help.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(0f, 40f));

            _thought = UiFactory.Label(back.rectTransform, "Pensée", 36, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_thought);
            _thought.text = "(Qu'est-ce que c'était que ça... ?)";
            UiFactory.Place(_thought.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 90f), new Vector2(0f, 60f));
            _thought.gameObject.SetActive(false);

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

        private static RectTransform Layer(RectTransform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            Corner(rect, new Vector2(ViewWidth, ViewHeight) * Scale);
            return rect;
        }

        private static Image NewImage(RectTransform parent, string name)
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
