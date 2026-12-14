using System.Collections.Generic;
using System.Linq;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Ce qu'on voit dans la longue-vue de la nurserie : une bête relâchée à la fois, en plein écran, dans son milieu naturel
    /// (<see cref="Habitat"/>). Elle va et vient, s'éloigne et se rapproche, et fait parfois quelque chose de spécial : charger un
    /// banc de poissons, filer d'un trait ou fouiller le fond. La lumière suit l'heure du jeu. Ouvert par <see cref="NurseryView"/>.
    /// </summary>
    public sealed class ObservationView : MonoBehaviour
    {
        /// <summary>Unités d'interface par pixel du décor (960×540 en 1920×1080).</summary>
        private const float Unit = 2f;
        private const int BubbleCount = 7;
        private const int PuffCount = 8;
        private const float Flattened = 0.6f;

        private static readonly Color Gold = new Color(1f, 0.86f, 0.42f);
        private static readonly Color Soft = new Color(0.86f, 0.90f, 0.93f);

        /// <summary>Teinte d'une bête loin de la longue-vue.</summary>
        private static readonly Color Far = new Color(0.62f, 0.76f, 0.84f);

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private UiSkin _skin;
        [SerializeField] private NurseryRoom _room;
        [SerializeField, Tooltip("Pour le nom de la zone où vit chaque bête.")] private FishingZone[] _zones = new FishingZone[0];
        [SerializeField] private Sprite _bubbleSprite;

        private GameObject _window;
        private Image _backdrop;
        private Image _school;
        private RectTransform _plantRoot;
        private readonly List<Image> _plants = new List<Image>();
        private readonly List<Image> _bubbles = new List<Image>();
        private readonly List<Image> _puffs = new List<Image>();
        private BeastImage _beast;
        private Text _place;
        private Text _name;
        private Text _where;
        private Text _help;
        private Image _flash;

        private List<PrehistoricSpecies> _species = new List<PrehistoricSpecies>();
        private int _index;
        private Vector2 _position;
        private Vector2 _target;
        private float _depth;
        private float _targetDepth;
        private float _facing = 1f;
        private float _special;
        private float _dash;
        private float _dig;
        private float _schoolX;
        private float _schoolFacing = 1f;
        private float _schoolFear;
        private float _flashTime;
        private int _openedFrame = -1;

        public bool IsOpen => _window != null && _window.activeSelf;

        private PrehistoricSpecies Current => _species[_index];
        private Habitat Home => Current.Habitat;

        /// <summary>Au moins une bête vit dehors : la longue-vue a quelque chose à montrer.</summary>
        public bool HasSomethingToShow => _room.Released().Any();

        private void Start() => BuildUi();

        /// <summary>Regarde dans la longue-vue.</summary>
        public void Open() => Open(null);

        /// <summary>Suit une bête qu'on vient de relâcher : elle arrive dans son milieu.</summary>
        public void OpenRelease(PrehistoricSpecies species) => Open(species);

        private void Open(PrehistoricSpecies arriving)
        {
            _species = _room.Released().ToList();
            if (_species.Count == 0) return;
            _index = arriving != null ? Mathf.Max(0, _species.IndexOf(arriving)) : Mathf.Clamp(_index, 0, _species.Count - 1);
            _window.SetActive(true);
            _openedFrame = Time.frameCount;
            if (_player != null) _player.Locked = true;
            Show();
            if (arriving == null) return;
            _flashTime = 1f;
            _position.x = -1300f;
            _facing = 1f;
            _target = new Vector2(120f, _position.y);
            _special = 14f;
            _where.text = "Retour à la vie sauvage : la voilà chez elle !";
            if (!arriving.Feminine) _where.text = "Retour à la vie sauvage : le voilà chez lui !";
        }

        public void Close()
        {
            _window.SetActive(false);
            if (_player != null) _player.Locked = false;
        }

        private void Update()
        {
            if (!IsOpen) return;
            if (Time.frameCount != _openedFrame)
            {
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                if (PauseInput.BackPressedThisFrame() || PauseInput.TogglePressedThisFrame())
                {
                    Close();
                    return;
                }

                if ((k != null && (k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)) || (g != null && g.dpad.left.wasPressedThisFrame)) Choose(-1);
                if ((k != null && (k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame)) || (g != null && g.dpad.right.wasPressedThisFrame)) Choose(1);
            }

            float dt = Time.unscaledDeltaTime;
            Color light = Light();
            AnimateHabitat(dt, light);
            if (Current.BottomDweller) Crawl(dt);
            else Swim(dt);
            DrawBeast(dt, light);
            _flashTime = Mathf.Max(0f, _flashTime - dt);
            _flash.color = new Color(1f, 1f, 1f, _flashTime);
        }

        private void Choose(int step)
        {
            if (_species.Count < 2) return;
            _index = (_index + step + _species.Count) % _species.Count;
            Show();
        }

        /// <summary>Installe le décor et la bête choisie.</summary>
        private void Show()
        {
            PrehistoricSpecies s = Current;
            _backdrop.sprite = Home.Backdrop;
            _school.enabled = Home.School != null;
            _school.sprite = Home.School;
            if (Home.School != null) _school.rectTransform.sizeDelta = Home.School.rect.size * Unit;
            _schoolX = -560f;
            _schoolFacing = 1f;
            _schoolFear = 0f;
            for (int i = 0; i < Mathf.Max(_plants.Count, Home.Plants.Length); i++)
            {
                if (i == _plants.Count) _plants.Add(Picture(_plantRoot, "Plante"));
                bool on = i < Home.Plants.Length;
                _plants[i].enabled = on;
                if (!on) continue;
                RectTransform rect = _plants[i].rectTransform;
                _plants[i].sprite = Home.Plants[i];
                rect.pivot = new Vector2(0.5f, 0f);
                rect.sizeDelta = Home.Plants[i].rect.size * Unit;
                rect.anchoredPosition = ToScreen(Home.PlantFeet[i]);
            }

            foreach (Image puff in _puffs) puff.enabled = false;
            _beast.Show(s, AgeStage.Adult);
            _depth = _targetDepth = 0.15f;
            _position = s.BottomDweller ? new Vector2(-120f, FloorY()) : new Vector2(-160f, SwimArea().center.y);
            _dash = 0f;
            _dig = 0f;
            _special = Random.Range(5f, 9f);
            PickTarget();

            FishingZone zone = System.Array.Find(_zones, z => z != null && z.Id == s.ZoneId);
            _place.text = Home.DisplayName;
            _name.text = s.DisplayName;
            _where.text = $"{SpeciesGrammar.Agree("Relâché", s.Feminine)}   •   {(zone != null ? zone.DisplayName : s.ZoneId)}   •   {_index + 1} / {_species.Count}";
            _help.text = _species.Count > 1 ? "Gauche / Droite : changer de bête   •   Échap : partir" : "Échap : partir";
        }

        // ---------- La bête ----------

        private static Vector2 ToScreen(Vector2 pixel) => new Vector2((pixel.x - 480f) * Unit, (270f - pixel.y) * Unit);

        private float Scale => Mathf.Lerp(2.1f, 1.15f, _depth);

        /// <summary>Bête dessinée vue de dessus, la tête en haut : on la couche sur le fond, tête en avant, un peu aplatie.</summary>
        private bool FromAbove => Current.Sprite.rect.height > Current.Sprite.rect.width;

        /// <summary>Place prise à l'écran.</summary>
        private Vector2 Size
        {
            get
            {
                Vector2 size = Current.Sprite.rect.size * Scale;
                return FromAbove ? new Vector2(size.y, size.x * Flattened) : size;
            }
        }

        /// <summary>Où peut nager le milieu de la bête, à sa distance actuelle, au-dessus du panneau.</summary>
        private Rect SwimArea()
        {
            Vector2 half = Size * 0.5f;
            float top = (270f - Home.Top) * Unit - half.y, bottom = Mathf.Max((270f - Home.Bottom) * Unit + 20f, -370f) + half.y;
            if (bottom > top) bottom = top = (bottom + top) * 0.5f;
            float side = Mathf.Max(80f, 940f - half.x);
            return Rect.MinMaxRect(-side, bottom, side, top);
        }

        private float FloorY() => (270f - Home.Bottom) * Unit - 24f + _depth * 30f + Size.y * 0.5f;

        private void PickTarget()
        {
            _targetDepth = Random.value < 0.35f ? Random.Range(0.6f, 1f) : Random.Range(0f, 0.35f);
            Rect area = SwimArea();
            // Toujours un vrai trajet, plutôt que de tourner sur place.
            float x = Random.Range(0.35f, 1f) * area.xMax * (_position.x > 0f ? -1f : 1f);
            _target = new Vector2(x, Random.Range(area.yMin, area.yMax));
        }

        private void Swim(float dt)
        {
            _special -= dt;
            if (_special <= 0f)
            {
                _special = Random.Range(13f, 22f);
                _dash = 1.8f;
                if (Home.School != null)
                {
                    // La charge : droit sur le banc, qui s'enfuit.
                    _schoolFear = 1.8f;
                    _schoolFacing = Mathf.Sign(_schoolX - _position.x);
                    _targetDepth = 0.45f;
                    _target = new Vector2(Mathf.Clamp(_schoolX, -700f, 700f), 240f);
                }
                else
                {
                    Rect area = SwimArea();
                    _target = new Vector2(_position.x > 0f ? area.xMin : area.xMax, Random.Range(area.yMin, area.yMax));
                }
            }

            _dash = Mathf.Max(0f, _dash - dt);
            if (Vector2.Distance(_position, _target) < 12f) PickTarget();
            _depth = Mathf.MoveTowards(_depth, _targetDepth, dt * (_dash > 0f ? 0.5f : 0.12f));
            float speed = (_dash > 0f ? 620f : 120f) * Mathf.Lerp(1f, 0.6f, _depth);
            Vector2 to = _target - _position;
            _position += Vector2.ClampMagnitude(to, speed * dt);
            if (Mathf.Abs(to.x) > 8f) _facing = Mathf.Sign(to.x);
        }

        /// <summary>Au fond : quelques pas, puis elle s'arrête et fouille le sable.</summary>
        private void Crawl(float dt)
        {
            if (_dig > 0f)
            {
                _dig -= dt;
            }
            else
            {
                _special -= dt;
                if (_special <= 0f)
                {
                    _special = Random.Range(10f, 18f);
                    _dig = 3.2f;
                }

                if (Mathf.Abs(_position.x - _target.x) < 8f) PickTarget();
                _depth = Mathf.MoveTowards(_depth, _targetDepth * 0.5f, dt * 0.08f);
                float step = Mathf.Clamp(_target.x - _position.x, -60f * dt, 60f * dt);
                _position.x += step;
                if (Mathf.Abs(_target.x - _position.x) > 8f) _facing = Mathf.Sign(step);
            }

            _position.y = Mathf.Max(FloorY(), -300f);
            Vector2 half = Size * 0.5f;
            for (int i = 0; i < _puffs.Count; i++)
            {
                float life = Mathf.Repeat(Time.unscaledTime * 1.1f + i / (float)PuffCount, 1f);
                _puffs[i].enabled = _dig > 0f;
                float spread = (Mathf.Repeat(i * 0.618f, 1f) - 0.5f) * 120f;
                _puffs[i].rectTransform.anchoredPosition = _position + new Vector2(_facing * half.x * 0.85f + spread * life, -half.y + life * 110f);
                _puffs[i].rectTransform.sizeDelta = Vector2.one * (14f + life * 26f);
                _puffs[i].color = new Color(0.86f, 0.74f, 0.52f, (1f - life) * 0.8f);
            }
        }

        private void DrawBeast(float dt, Color light)
        {
            RectTransform rect = _beast.rectTransform;
            _beast.SetScale(Scale);
            rect.localScale = FromAbove ? new Vector3(_facing * Flattened, 1f, 1f) : new Vector3(_facing, 1f, 1f);
            rect.anchoredPosition = _position + new Vector2(0f, Current.BottomDweller ? 0f : Mathf.Sin(Time.unscaledTime * 1.6f) * 9f);
            float tilt = _dig > 0f ? -6f + Mathf.Sin(Time.unscaledTime * 14f) * 2f
                : Current.BottomDweller ? Mathf.Sin(Time.unscaledTime * 3f) : Mathf.Clamp((_target.y - _position.y) * 0.03f, -9f, 9f);
            rect.localRotation = Quaternion.Euler(0f, 0f, (tilt - (FromAbove ? 90f : 0f)) * _facing);
            _beast.color = Color.Lerp(Color.white, Far, _depth * 0.85f) * light;
            // Gueule grande ouverte en arrivant sur le banc ; petites bouchées en fouillant le fond.
            float gape = _dig > 0f ? 0.35f + 0.35f * Mathf.Sin(Time.unscaledTime * 8f) : _dash > 0.35f && _dash < 1.5f ? 1f : 0f;
            _beast.Step(dt, _dash > 0f ? 1.5f : _dig > 0f ? 0.6f : 1f, gape);
        }

        // ---------- Le milieu ----------

        /// <summary>La lumière de l'heure qu'il est, adoucie : la nuit reste lisible.</summary>
        private Color Light()
        {
            Color light = Color.Lerp(Color.white, DayCycleMath.SkyColor(_cycle != null ? _cycle.Hour : 12f), 0.68f);
            light.a = 1f;
            return light;
        }

        private void AnimateHabitat(float dt, Color light)
        {
            float t = Time.unscaledTime;
            _backdrop.color = light;
            for (int i = 0; i < Home.Plants.Length; i++)
            {
                _plants[i].color = light;
                _plants[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.8f + i * 1.3f) * 2.6f);
            }

            for (int i = 0; i < _bubbles.Count; i++)
            {
                float rise = Mathf.Repeat(t * 0.11f + i / (float)BubbleCount, 1f);
                float y = Mathf.Lerp(Home.Bubbles.y, Home.Top, rise);
                _bubbles[i].rectTransform.anchoredPosition = ToScreen(new Vector2(Home.Bubbles.x + Mathf.Sin(t * 1.7f + i * 2.1f) * 7f, y));
                _bubbles[i].color = light * new Color(1f, 1f, 1f, 0.85f * Mathf.Clamp01((1f - rise) * 8f));
            }

            if (Home.School == null) return;
            _schoolFear = Mathf.Max(0f, _schoolFear - dt);
            _schoolX += _schoolFacing * (_schoolFear > 0f ? 760f : 46f) * dt;
            if (Mathf.Abs(_schoolX) > 1300f)
            {
                // Le banc a fui hors de vue : il revient tranquillement.
                _schoolFacing = -Mathf.Sign(_schoolX);
                _schoolFear = 0f;
            }
            RectTransform rect = _school.rectTransform;
            rect.anchoredPosition = new Vector2(_schoolX, 240f + Mathf.Sin(t * 0.5f) * 24f);
            float stretch = 1f + (_schoolFear > 0f ? 0.25f : Mathf.Sin(t * 0.9f) * 0.05f);
            rect.localScale = new Vector3(_schoolFacing * stretch, 2f - stretch, 1f);
            _school.color = light;
        }

        // ---------- Construction ----------

        private static Image Picture(RectTransform parent, string name)
        {
            Image image = UiFactory.Plain(parent, name, Color.white);
            image.raycastTarget = false;
            UiFactory.Center(image.rectTransform, Vector2.zero, new Vector2(960f, 540f) * Unit);
            return image;
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Interface de la longue-vue", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 16;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Image back = UiFactory.Plain(canvasObject.GetComponent<RectTransform>(), "Longue-vue", Color.black);
            UiFactory.Stretch(back.rectTransform);
            _window = back.gameObject;
            RectTransform w = back.rectTransform;
            _backdrop = Picture(w, "Décor");
            _school = Picture(w, "Banc de poissons");
            _plantRoot = new GameObject("Plantes", typeof(RectTransform)).GetComponent<RectTransform>();
            _plantRoot.SetParent(w, false);
            for (int i = 0; i < BubbleCount; i++)
            {
                Image bubble = Picture(w, "Bulle");
                bubble.sprite = _bubbleSprite;
                bubble.rectTransform.sizeDelta = Vector2.one * (12f + i % 3 * 6f);
                _bubbles.Add(bubble);
            }

            var beast = new GameObject("Bête", typeof(RectTransform), typeof(BeastImage));
            beast.transform.SetParent(w, false);
            _beast = beast.GetComponent<BeastImage>();
            _beast.raycastTarget = false;
            for (int i = 0; i < PuffCount; i++)
            {
                Image puff = Picture(w, "Sable soulevé");
                puff.sprite = _skin.Glow;
                _puffs.Add(puff);
            }

            _place = UiFactory.TitlePlaque(w, _skin, string.Empty, 34, new Vector2(0f, 496f), new Vector2(500f, 68f), out _);
            RectTransform panel = UiFactory.Sliced(w, "Fiche", _skin.Panel, Color.white).rectTransform;
            UiFactory.Center(panel, new Vector2(0f, -436f), new Vector2(1040f, 126f));
            _name = Write(panel, 44, Gold, new Vector2(0f, 20f), new Vector2(980f, 54f));
            _where = Write(panel, 28, Soft, new Vector2(0f, -28f), new Vector2(980f, 36f));
            Image shade = UiFactory.Sliced(w, "Fond de l'aide", _skin.Slot, Color.white);
            UiFactory.Center(shade.rectTransform, new Vector2(0f, -520f), new Vector2(760f, 40f));
            shade.raycastTarget = false;
            _help = Write(w, 26, Color.white, new Vector2(0f, -521f), new Vector2(1500f, 34f));
            _flash = UiFactory.Plain(w, "Éclat", Color.clear);
            UiFactory.Stretch(_flash.rectTransform);
            _flash.raycastTarget = false;
            _window.SetActive(false);
        }

        private static Text Write(RectTransform parent, int size, Color color, Vector2 position, Vector2 box)
        {
            Text label = UiFactory.Label(parent, "Texte", size, TextAnchor.MiddleCenter, color);
            UiFactory.Center(label.rectTransform, position, box);
            return label;
        }
    }
}
