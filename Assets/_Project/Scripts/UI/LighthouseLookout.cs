using System.Collections.Generic;
using System.Threading.Tasks;
using FishAndChill.Player;
using FishAndChill.Sound;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// L'observation en mer du haut du phare. Sur la galerie (<see cref="LighthouseTop"/>), devant la longue-vue, E met
    /// l'œil à la lunette : la mer grossie quatre fois dans un anneau de laiton. Espace (clic, A) relève la tête pour voir
    /// tout le large (balustrade au premier plan), Gauche / Droite balaient l'horizon, Échap (B) fait reculer.
    /// Ciel et mer sont calculés par le shader « Mer du phare » ; dans la lunette, <see cref="SpyglassPainter"/> peint baleines
    /// et gerbes en arrière-plan. Des mouettes passent, le vent souffle par rafales, des troupeaux de baleines à bosse
    /// (<see cref="WhaleHerd"/>) traversent le large ; une nuit de l'introduction, Tuna surgit et en dévore une (<see cref="TunaStrike"/>).
    /// Dessins : <c>Editor/LookoutArt</c>.
    /// </summary>
    public sealed class LighthouseLookout : MonoBehaviour
    {
        private const float Scale = 4f;
        private const float ViewWidth = 480f;
        private const float ViewHeight = 270f;
        private const float PanoramaWidth = 960f;
        private const float Horizon = 120f;
        /// <summary>La vue calculée, deux fois plus fine que les dessins ; ligne d'horizon de la lunette et du large (depuis le haut).</summary>
        private const int SeaWidth = 960, SeaHeight = 540;
        private const float ScopeHorizon = 212f, WideHorizon = 300f;
        private const float PaintTime = 0.05f;
        private const float PanSpeed = 110f;

        /// <summary>Lune ou soleil par lumière : place dans la vue et rayon.</summary>
        private static readonly Vector3[] ScopeDiscs = { new Vector3(330f, 70f, 30f), new Vector3(470f, 196f, 58f), new Vector3(452f, 128f, 62f) };
        private static readonly Vector3[] WideDiscs = { new Vector3(700f, 70f, 16f), new Vector3(520f, 282f, 26f), new Vector3(330f, 96f, 20f) };

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private UiSkin _skin;

        [Header("Dessins")]
        [SerializeField, Tooltip("Shader « Mer du phare ».")] private Shader _seaShader;
        [SerializeField, Tooltip("Balustrade et longue-vue au premier plan (480×270).")] private Sprite _gallery;
        [SerializeField, Tooltip("Cadre de la longue-vue (960×540).")] private Sprite _scopeMask;
        [SerializeField, Tooltip("Baleine au large, toutes les images (ordre de WhaleHerd.IndexOf), pied au milieu en bas.")] private Sprite[] _whaleFar = new Sprite[0];
        [SerializeField, Tooltip("Dessins lisibles pour la lunette : baleine, queue, puis les 4 couches de Tuna.")] private Texture2D[] _closeUps = new Texture2D[6];
        [SerializeField, Tooltip("Mouette en vol, 3 images (vue de loin).")] private Sprite[] _gull = new Sprite[3];
        [SerializeField, Tooltip("Mouette en vol, 3 images (vue à la longue-vue).")] private Sprite[] _gullBig = new Sprite[3];
        [SerializeField, Tooltip("Trait de vent (48×5).")] private Sprite _wind;
        [SerializeField, Tooltip("Goutte de pluie en biais (3×10).")] private Sprite _rainDrop;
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
        private RawImage _seaImage;
        private Material _seaMaterial;
        private RenderTexture _seaTexture;
        private GameObject _scope;
        private RawImage _creatures;
        private Texture2D _creatureTexture;
        private SpyglassPainter _painter;
        private Task _painting;
        private float _paintDelay;
        private bool _forgetWater;
        private readonly List<WhalePose> _poses = new List<WhalePose>();
        private RectTransform _view;
        private Text _prompt;
        private readonly List<Image> _farImages = new List<Image>();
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
        private Text _thought;
        private Image _thoughtPlate;
        private float _strike = float.NaN;
        private float _strikePan;
        private SoundDirector _sound;
        private float _thoughtTimer;

        public bool IsOpen => _window != null && _window.activeSelf;

        private void Start()
        {
            if (_cycle == null) _cycle = FindAnyObjectByType<DayNightCycle>();
            if (_weather == null) _weather = FindAnyObjectByType<WeatherSystem>();
            _sound = FindAnyObjectByType<SoundDirector>();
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

            _pan = (PanoramaWidth - ViewWidth) * 0.5f;
            SetScoped(true);
            _prompt.gameObject.SetActive(false);
            if (_herd == null) _nextHerd = 2f + Random.value * 4f;
            _nextGull = 3f + Random.value * 5f;
            _nextGust = 4f + Random.value * 6f;
            // Étape du phare de l'introduction : la nuit, Tuna vient dévorer une baleine, une seule fois.
            _strike = _light == 2 && Story.IntroQuest.ShadowDue ? 0f : float.NaN;
            _strikePan = _pan;
            if (!float.IsNaN(_strike)) _herd = null;
            _seaClock = 0f;
            _paintDelay = PaintTime;
            _forgetWater = true;
            _thoughtTimer = 0f;
            _thoughtPlate.gameObject.SetActive(false);
            _window.SetActive(true);
            _player.Locked = true;
            ShowSea();
        }

        /// <summary>Recule de la longue-vue.</summary>
        public void Close()
        {
            _window.SetActive(false);
            _view.anchoredPosition = Vector2.zero;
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
            _panorama.gameObject.SetActive(!scoped);
            _galleryImage.enabled = !scoped;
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

            bool held = _strike >= TunaStrike.HoldFrom && _strike < TunaStrike.HoldTo;   // le regard reste fixé sur l'attaque
            if (!justOpened && !held && ((k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame)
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
            if (held)
            {
                if (!_scoped) SetScoped(true);
                _pan = Mathf.MoveTowards(Mathf.Lerp(_pan, _strikePan, 1f - Mathf.Exp(-3f * dt)), _strikePan, 4f * dt);
            }
            else _pan = Mathf.Clamp(_pan + move * PanSpeed * (_scoped ? 0.25f : 1f) * dt, 0f, PanoramaWidth - ViewWidth);

            _panorama.anchoredPosition = new Vector2(-_pan * Scale, 0f);

            _seaClock += dt;
            UpdateStrike(dt);
            ShowSea();
            UpdateHerd(dt);
            PaintCreatures(dt);
            UpdateGulls(dt);
            UpdateWind(dt);
            UpdateWeather(dt);
        }

        /// <summary>Décalage du regard dans le paysage calculé (8 points par pixel du large dans la lunette, 2 à l'oeil nu).</summary>
        private float Shift => (_pan - (PanoramaWidth - ViewWidth) * 0.5f) * (_scoped ? 8f : 2f);

        /// <summary>Le ciel et la mer, calculés par le shader dans une petite image affichée en gros pixels.</summary>
        private void ShowSea()
        {
            Vector3 disc = (_scoped ? ScopeDiscs : WideDiscs)[_light];
            float shift = Mathf.Round(Shift), shade = 0f, swimmer = 0f;
            if (_scoped && !float.IsNaN(_strike)) shade = TunaStrike.ShadeAt(_strike, out swimmer);
            _seaMaterial.SetFloat("_Clock", Mathf.Floor(_seaClock * 12f) / 12f);
            _seaMaterial.SetFloat("_Hour", _light);
            _seaMaterial.SetFloat("_Horizon", _scoped ? ScopeHorizon : WideHorizon);
            _seaMaterial.SetFloat("_Zoom", _scoped ? 1.6f : 2.6f);
            _seaMaterial.SetFloat("_Shift", shift);
            _seaMaterial.SetVector("_Disc", new Vector4(disc.x - shift, disc.y));
            _seaMaterial.SetFloat("_DiscRadius", disc.z);
            _seaMaterial.SetFloat("_Shade", shade);
            _seaMaterial.SetVector("_Swimmer", new Vector4(swimmer + StrikeShift - shift, TunaStrike.Waterline + 4f));
            _seaMaterial.SetFloat("_Flash", _scoped && _strike < TunaStrike.Bite + 0.55f && TunaStrike.Sparks(_strike) ? 0.55f : 0f);
            Graphics.Blit(null, _seaTexture, _seaMaterial);
        }

        private float StrikeShift => (_strikePan - (PanoramaWidth - ViewWidth) * 0.5f) * 8f;

        private void UpdateHerd(float dt)
        {
            if (!float.IsNaN(_strike))
            {
                _nextHerd = 12f + Random.value * 10f;   // la mer reste vide un moment après l'attaque
            }
            else if (_herd == null)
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

            for (int i = 0; i < _farImages.Count; i++)
            {
                bool on = i < _sights.Count;
                _farImages[i].enabled = on;
                if (!on) continue;
                WhaleSight sight = _sights[i];
                Place(_farImages[i], _whaleFar[Mathf.Clamp(sight.Index, 0, _whaleFar.Length - 1)], new Vector2(sight.X, sight.Y), sight.FacingRight);
            }
        }

        /// <summary>
        /// Les bêtes et l'eau projetée dans la lunette : <see cref="SpyglassPainter"/> travaille en arrière-plan, vingt fois par
        /// seconde au plus, et le jeu n'attend jamais.
        /// </summary>
        private void PaintCreatures(float dt)
        {
            _paintDelay += dt;
            if (_painting != null)
            {
                if (!_painting.IsCompleted) return;
                if (_painting.IsFaulted) Debug.LogException(_painting.Exception);
                else
                {
                    _creatureTexture.SetPixels32(_painter.Pixels);
                    _creatureTexture.Apply(false);
                    _creatures.enabled = !_forgetWater;
                }

                _painting = null;
            }

            if (!_scoped || _paintDelay < PaintTime) return;
            if (_forgetWater) _painter.Reset();
            _forgetWater = false;
            _poses.Clear();
            if (_herd != null)
            {
                _herd.Poses(_poses);
                float middle = PanoramaWidth * 0.5f;
                for (int i = 0; i < _poses.Count; i++)
                {
                    WhalePose p = _poses[i];
                    _poses[i] = new WhalePose(p.Id, p.Kind, p.Progress, SeaWidth * 0.5f + (p.X - middle) * 8f, ScopeHorizon + (Horizon - p.Y) * 8f, p.FacingRight);
                }
            }

            var view = new SpyglassPainter.View
            {
                Delta = Mathf.Min(_paintDelay, 0.15f), Light = _light, Camera = Mathf.Round(Shift), DiscX = ScopeDiscs[_light].x - Shift, Strike = _strike, StrikeX = StrikeShift,
            };
            _paintDelay = 0f;
            _painting = Task.Run(() => _painter.Paint(view, _poses));
        }

        /// <summary>L'attaque de Tuna (étape du phare de l'introduction) : elle se déroule seule, puis vient une pensée.</summary>
        private void UpdateStrike(float dt)
        {
            if (_thoughtTimer > 0f)
            {
                _thoughtTimer -= dt;
                if (_thoughtTimer <= 0f) _thoughtPlate.gameObject.SetActive(false);
            }

            if (float.IsNaN(_strike)) return;
            float before = _strike;
            _strike += dt;
            bool Passes(float time) => before < time && _strike >= time;
            if (Passes(TunaStrike.Leap)) Splash(0.6f);
            if (Passes(TunaStrike.Rise + 0.18f)) Splash(1f);
            if (Passes(TunaStrike.Bite)) Story.IntroQuest.MarkLegendSeen();   // vue, même si on recule avant la fin
            if (Passes(16f)) Splash(1f);
            if (Passes(TunaStrike.Calm))
            {
                _thoughtPlate.gameObject.SetActive(true);
                _thoughtTimer = 4.5f;
            }

            float shake = TunaStrike.ShakeAt(_strike);
            _view.anchoredPosition = shake > 0f ? new Vector2(Random.Range(-15f, 15f), Random.Range(-11f, 11f)) * shake : Vector2.zero;
            if (_strike >= TunaStrike.End) _strike = float.NaN;
        }

        private void Splash(float gain)
        {
            if (_sound != null) _sound.Play(SoundId.Splash, gain);
        }

        private void OnDestroy()
        {
            if (_seaTexture != null) _seaTexture.Release();
            Destroy(_seaTexture);
            Destroy(_seaMaterial);
            Destroy(_creatureTexture);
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
            _seaImage.color = _creatures.color = look;
            Color hour = _light == 2 ? new Color(0.45f, 0.49f, 0.68f) : _light == 1 ? new Color(1f, 0.82f, 0.80f) : Color.white;
            _galleryImage.color = Color.Lerp(look, Color.white, 0.3f) * hour;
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
            _view = viewRect;

            // Ciel et mer, pour les deux vues.
            _seaMaterial = new Material(_seaShader) { hideFlags = HideFlags.HideAndDontSave };
            _seaTexture = new RenderTexture(SeaWidth, SeaHeight, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { filterMode = FilterMode.Point };
            _seaImage = Raw(viewRect, "Ciel et mer", _seaTexture);
            Corner(_seaImage.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);

            // Le large, à l'œil nu.
            _panorama = Layer(viewRect, "Le large");
            _panorama.sizeDelta = new Vector2(PanoramaWidth, ViewHeight) * Scale;
            for (int i = 0; i < 24; i++) _farImages.Add(NewImage(_panorama, "Baleine au loin"));
            for (int i = 0; i < 6; i++) _farGulls.Add(new Flyer { Image = NewImage(_panorama, "Mouette au loin") });
            RectTransform wideWind = Layer(viewRect, "Vent");
            for (int i = 0; i < 10; i++) _farWind.Add(new Flyer { Image = NewImage(wideWind, "Rafale") });
            _galleryImage = UiFactory.Plain(viewRect, "Galerie", Color.white);
            _galleryImage.sprite = _gallery;
            Corner(_galleryImage.rectTransform, new Vector2(ViewWidth, ViewHeight) * Scale);

            // La longue-vue : les bêtes peintes au-dessus de la mer, mouettes, vent, cadre.
            RectTransform scope = Layer(viewRect, "Longue-vue");
            _scope = scope.gameObject;
            _creatureTexture = new Texture2D(SpyglassPainter.Size, SpyglassPainter.Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            _creatures = Raw(scope, "Baleines", _creatureTexture);
            _creatures.uvRect = new Rect(0f, 1f, 1f, -1f);   // première ligne en haut
            _creatures.enabled = false;
            Corner(_creatures.rectTransform, Vector2.one * SpyglassPainter.Size * 2f);
            _creatures.rectTransform.anchoredPosition = new Vector2(SpyglassPainter.Left, SeaHeight - SpyglassPainter.Top - SpyglassPainter.Size) * 2f;
            _painter = new SpyglassPainter(ArtOf(0), ArtOf(1), ArtOf(2), ArtOf(3), ArtOf(4), ArtOf(5));
            RectTransform near = Layer(scope, "De près");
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

            Image plate = UiFactory.Sliced(back.rectTransform, "Fond de l'aide", _skin.Slot, Color.white);
            UiFactory.Place(plate.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(1060f, 58f));
            Text help = UiFactory.Label(plate.rectTransform, "Aide", 26, TextAnchor.MiddleCenter, new Color(0.86f, 0.88f, 0.92f));
            help.text = "Gauche / Droite : regarder   •   Espace : longue-vue ou large   •   Échap : reculer";
            UiFactory.Stretch(help.rectTransform);

            _thoughtPlate = UiFactory.Sliced(back.rectTransform, "Fond de la pensée", _skin.Panel, Color.white);
            UiFactory.Place(_thoughtPlate.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 92f), new Vector2(860f, 92f));
            _thought = UiFactory.Label(_thoughtPlate.rectTransform, "Pensée", 36, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_thought);
            _thought.text = "(Une baleine entière... D'un seul coup !)";
            UiFactory.Stretch(_thought.rectTransform);
            _thoughtPlate.gameObject.SetActive(false);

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

        private static RawImage Raw(RectTransform parent, string name, Texture texture)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        private SpyglassPainter.Art ArtOf(int index)
        {
            Texture2D texture = _closeUps[index];
            return new SpyglassPainter.Art(texture.width, texture.height, texture.GetPixels32());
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
