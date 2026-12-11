using System.Collections.Generic;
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
    /// Le petit aquarium de la maison (<see cref="HomeTank"/>). Dans la pièce, son pensionnaire nage dans le bac du meuble ;
    /// devant, E ouvre le gros plan (vue de 480×270 à 4 pixels d'écran par unité, dessin deux fois plus fin : 960×540) : on y pose l'oeuf
    /// pêché, on tape sur la vitre, on nourrit le poisson une fois par jour (il grandit), ou on le relâche.
    /// L'oeuf éclot le lendemain matin en un alevin d'une espèce au hasard de sa zone.
    /// </summary>
    public sealed class HomeTankView : MonoBehaviour
    {
        private const int ViewWidth = 480;
        private const int ViewHeight = 270;
        private const float Scale = 4f;

        /// <summary>Là où nage le poisson dans le gros plan (pixels, y depuis le bas).</summary>
        private static readonly Rect Swim = new Rect(100f, 96f, 280f, 104f);
        private const float SurfaceY = 212f;
        private const float SandY = 76f;
        private static readonly Vector2 EggSpot = new Vector2(232f, 70f);
        private const int FlakeCount = 10;

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private SaveManager _save;
        [SerializeField, Tooltip("Le bac en gros plan, 4 images (960×540, pour une vue de 480×270).")] private Sprite[] _closeUp = new Sprite[4];
        [SerializeField, Tooltip("L'alevin, 2 images (28×14).")] private Sprite[] _fry = new Sprite[2];

        private enum Mood
        {
            Wander,
            Dart,
            Look,
            Eat,
        }

        private sealed class Flake
        {
            public Image Image;
            public Vector2 Position;
            public float Age;
            public bool Active;
        }

        private GameObject _window;
        private Image _view;
        private RectTransform _viewRect;
        private Text _prompt;
        private Text _title;
        private RectTransform _titlePlaque;
        private Text _status;
        private Text _help;
        private Text _message;
        private Text _knock;
        private float _messageTimer;
        private float _knockTimer;
        private int _openedFrame;

        private WigglingImage _fish;
        private Image _egg;
        private readonly List<Flake> _flakes = new List<Flake>();

        private Mood _mood;
        private Vector2 _position = new Vector2(240f, 150f);
        private Vector2 _target = new Vector2(240f, 150f);
        private float _moodTimer;
        private float _facing = 1f;
        private float _shownSize;
        private float _shakeTimer;
        private float _wobbleTimer;
        private float _releaseArmed;
        private bool _hatchNews;

        // Dans la pièce : le pensionnaire dans le bac du meuble.
        private Transform _roomTank;
        private SpriteRenderer _roomFish;
        private float _roomX;
        private float _roomDir = 1f;

        private HomeTank Tank => _progress != null ? _progress.HomeTank : null;

        public bool IsOpen => _window != null && _window.activeSelf;

        private void Start()
        {
            if (_cycle == null) _cycle = FindAnyObjectByType<DayNightCycle>();
            if (_save == null) _save = FindAnyObjectByType<SaveManager>();
            if (_progress == null) _progress = FindAnyObjectByType<PlayerProgress>();
            BuildUi();
            BuildRoomFish();
        }

        private int Today => HomeTank.DayOf(_cycle != null ? _cycle.TotalHours : 0.0);

        private void Update()
        {
            if (Tank == null) return;
            CheckHatch();
            UpdateRoomFish(Time.deltaTime);
            if (IsOpen)
            {
                UpdateView(Time.unscaledDeltaTime);
                return;
            }

            bool atTank = HouseBuilding.PlayerAtTank;
            _prompt.gameObject.SetActive(atTank);
            if (atTank && InteractInput.PressedThisFrame())
            {
                Open();
            }
        }

        // ---------- L'oeuf éclot le lendemain matin ----------

        private void CheckHatch()
        {
            HomeTank tank = Tank;
            if (!tank.ReadyToHatch(Today) || _save == null) return;
            FishingZone zone = _save.FindZone(tank.EggZone);
            FishSpecies species = zone != null
                ? zone.PickSpecies(new System.Random(), s => HomeTank.Hatchable(s.Kind, s.Method, s.Rarity) ? 1f : 0f)
                : null;
            if (species == null) return;
            tank.Hatch(species.Id);
            _hatchNews = true;
            _shownSize = 0f;
        }

        private FishSpecies Species => Tank != null && Tank.HasFish && _save != null ? _save.FindSpecies(Tank.SpeciesId) : null;

        // ---------- Ouvrir et fermer ----------

        /// <summary>Se penche sur le petit aquarium. Public pour les essais.</summary>
        public void Open()
        {
            _openedFrame = Time.frameCount;
            _prompt.gameObject.SetActive(false);
            _window.SetActive(true);
            if (_player != null) _player.Locked = true;
            _position = new Vector2(Swim.center.x, Swim.center.y);
            _target = PickWander();
            _mood = Mood.Wander;
            _releaseArmed = 0f;
            foreach (Flake flake in _flakes) Hide(flake);
            _shownSize = Tank.SizeFactor;
            float hour = _cycle != null ? _cycle.Hour : 12f;
            int light = LighthouseLookout.LightOf(hour);
            _view.color = light == 2 ? new Color(0.72f, 0.78f, 0.95f) : light == 1 ? new Color(1f, 0.92f, 0.86f) : Color.white;
            if (_hatchNews && Tank.HasFish)
            {
                Say("L'oeuf a éclos ! Un minuscule alevin nage dans ton aquarium.");
                _hatchNews = false;
            }
            else
            {
                _messageTimer = 0f;
            }

            Refresh();
        }

        /// <summary>Se relève.</summary>
        public void Close()
        {
            _window.SetActive(false);
            if (_player != null) _player.Locked = false;
        }

        // ---------- Le gros plan ----------

        private void UpdateView(float dt)
        {
            Keyboard k = Keyboard.current;
            Gamepad g = Gamepad.current;
            Mouse m = Mouse.current;
            bool justOpened = Time.frameCount == _openedFrame;
            if (!justOpened && ((k != null && k.escapeKey.wasPressedThisFrame) || (g != null && g.buttonEast.wasPressedThisFrame)))
            {
                Close();
                return;
            }

            if (!justOpened)
            {
                if ((k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame)
                    || (m != null && m.leftButton.wasPressedThisFrame))
                {
                    Act();
                }
                else if ((k != null && k[Key.F].wasPressedThisFrame) || (g != null && g.buttonWest.wasPressedThisFrame))
                {
                    Feed();
                }
                else if ((k != null && k[Key.R].wasPressedThisFrame) || (g != null && g.buttonNorth.wasPressedThisFrame))
                {
                    Release();
                }
            }

            float t = Time.unscaledTime;
            if (_closeUp != null && _closeUp.Length > 0) _view.sprite = _closeUp[(int)(t * 3f) % _closeUp.Length];
            _shakeTimer = Mathf.Max(0f, _shakeTimer - dt);
            _viewRect.anchoredPosition = _shakeTimer > 0f ? new Vector2(Mathf.Sin(t * 90f) * 6f * _shakeTimer / 0.2f, 0f) : Vector2.zero;
            _releaseArmed = Mathf.Max(0f, _releaseArmed - dt);

            UpdateEgg(dt);
            UpdateFlakes(dt);
            UpdateFish(dt, t);

            if (_messageTimer > 0f)
            {
                _messageTimer -= dt;
                _message.gameObject.SetActive(_messageTimer > 0f);
            }

            if (_knockTimer > 0f)
            {
                _knockTimer -= dt;
                Color c = _knock.color;
                c.a = Mathf.Clamp01(_knockTimer / 0.4f);
                _knock.color = c;
                _knock.rectTransform.anchoredPosition += new Vector2(0f, 30f * dt);
                _knock.gameObject.SetActive(_knockTimer > 0f);
            }

            Refresh();
        }

        /// <summary>Espace : poser l'oeuf dans le bac vide, sinon taper sur la vitre.</summary>
        private void Act()
        {
            HomeTank tank = Tank;
            if (tank.IsEmpty)
            {
                int slot = EggSlot();
                if (slot < 0) return;
                CaughtFish egg = _progress.Bag.RemoveAt(slot);
                tank.PlaceEgg(egg.EggZone, Today);
                _wobbleTimer = 0.8f;
                Say("Tu poses l'oeuf sur le sable. Il éclora demain matin.");
                return;
            }

            // Toc toc : la vitre tremble, le poisson file se cacher... puis revient voir qui frappe.
            float x = Mathf.Clamp(_position.x + Random.Range(-90f, 90f), Swim.xMin, Swim.xMax);
            _knock.rectTransform.anchoredPosition = new Vector2(x, 150f) * Scale;
            _knock.color = Color.white;
            _knock.gameObject.SetActive(true);
            _knockTimer = 1.1f;
            _shakeTimer = 0.2f;
            if (tank.HasEgg)
            {
                _wobbleTimer = 0.8f;
                return;
            }

            _mood = Mood.Dart;
            _moodTimer = 0.7f;
            float away = _position.x < x ? Swim.xMin : Swim.xMax;
            if (Mathf.Abs(away - _position.x) < 40f) away = _position.x < x ? Swim.xMax : Swim.xMin;
            _target = new Vector2(away, Random.Range(Swim.yMin, Swim.yMax));
            _lookAt = new Vector2(x, Random.Range(Swim.yMin + 20f, Swim.yMax - 20f));
        }

        private Vector2 _lookAt;

        private void Feed()
        {
            HomeTank tank = Tank;
            if (!tank.HasFish) return;
            FishSpecies species = Species;
            bool fry = tank.IsFry;
            string pronoun = fry || species == null || !species.Feminine ? "Il" : "Elle";
            if (!tank.Hungry(Today))
            {
                Say($"{pronoun} a déjà mangé aujourd'hui. Reviens demain !");
                return;
            }

            int before = tank.FedDays;
            tank.Feed(Today);
            DropFlakes();
            if (before == 0 && species != null)
            {
                Say($"Ton alevin a grandi : on dirait {species.Definite()} !");
            }
            else if (tank.FedDays >= HomeTank.GrowthStages && before < HomeTank.GrowthStages && species != null)
            {
                Say($"{UpperFirst(species.Your())} est adulte !");
            }
            else
            {
                Say($"{pronoun} se jette sur les flocons !");
            }
        }

        private void Release()
        {
            HomeTank tank = Tank;
            if (tank.IsEmpty) return;
            if (_releaseArmed <= 0f)
            {
                _releaseArmed = 3f;
                string key = KeyNames.Of(Key.R, "R");
                Say(tank.HasEgg ? $"Rendre l'oeuf à la mer ? Appuie encore sur {key}." : $"Le relâcher dans la mer ? Appuie encore sur {key}.");
                return;
            }

            FishSpecies species = Species;
            string who = tank.HasEgg ? "L'oeuf" : tank.IsFry || species == null ? "Ton alevin" : UpperFirst(species.Your());
            tank.Empty();
            _releaseArmed = 0f;
            foreach (Flake flake in _flakes) Hide(flake);
            Say($"{who} retourne à la mer. Bon vent !");
        }

        private int EggSlot()
        {
            IReadOnlyList<CaughtFish> bag = _progress.Bag.Fish;
            for (int i = 0; i < bag.Count; i++)
            {
                if (bag[i].IsEgg) return i;
            }

            return -1;
        }

        private void Say(string text)
        {
            _message.text = text;
            _message.gameObject.SetActive(true);
            _messageTimer = 3.5f;
        }

        private static string UpperFirst(string text) => string.IsNullOrEmpty(text) ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);

        /// <summary>Titre, état et aide selon ce qu'il y a dans le bac.</summary>
        private void Refresh()
        {
            HomeTank tank = Tank;
            FishSpecies species = Species;
            string feed = KeyNames.Of(Key.F, "F"), release = KeyNames.Of(Key.R, "R");
            if (tank.HasFish)
            {
                bool fry = tank.IsFry || species == null;
                bool feminine = !fry && species.Feminine;
                _title.text = fry ? "Un alevin" : species.CommonName;
                string stage = fry ? "Tout juste éclos : nourris-le pour voir ce qu'il deviendra"
                    : tank.FedDays >= HomeTank.GrowthStages ? "Adulte"
                    : tank.FedDays == 1 ? (feminine ? "Toute jeune" : "Tout jeune")
                    : "Presque adulte";
                string hunger = tank.Hungry(Today) ? (feminine ? "Elle a faim" : "Il a faim") : SpeciesGrammar.Agree("Repu", feminine) + " pour aujourd'hui";
                _status.text = $"{stage}   •   {hunger}";
                _help.text = $"Espace : taper sur la vitre   •   {feed} : nourrir   •   {release} : relâcher   •   Échap : partir";
            }
            else if (tank.HasEgg)
            {
                _title.text = "Petit aquarium";
                _status.text = "L'oeuf repose sur le sable. Il éclora demain matin.";
                _help.text = $"Espace : taper sur la vitre   •   {release} : rendre l'oeuf à la mer   •   Échap : partir";
            }
            else
            {
                _title.text = "Petit aquarium";
                bool egg = EggSlot() >= 0;
                _status.text = egg ? "Il est vide. Pose l'oeuf de ton sac sur le sable !" : "Il est vide. Un oeuf de poisson se pêche parfois au bout de la ligne...";
                _help.text = egg ? "Espace : poser l'oeuf   •   Échap : partir" : "Échap : partir";
            }

            // Le bandeau s'élargit pour les noms longs.
            if (_titlePlaque != null) _titlePlaque.sizeDelta = new Vector2(Mathf.Max(520f, _title.preferredWidth + 110f), _titlePlaque.sizeDelta.y);
        }

        private void UpdateEgg(float dt)
        {
            HomeTank tank = Tank;
            _egg.gameObject.SetActive(tank.HasEgg);
            if (!tank.HasEgg) return;
            _wobbleTimer = Mathf.Max(0f, _wobbleTimer - dt);
            float wobble = _wobbleTimer > 0f ? Mathf.Sin(_wobbleTimer * 40f) * 12f * _wobbleTimer : Mathf.Sin(Time.unscaledTime * 1.5f) * 2f;
            _egg.rectTransform.localRotation = Quaternion.Euler(0f, 0f, wobble);
        }

        private void UpdateFish(float dt, float t)
        {
            HomeTank tank = Tank;
            FishSpecies species = Species;
            bool show = tank.HasFish;
            _fish.gameObject.SetActive(show);
            if (!show) return;

            // Où aller selon l'humeur.
            float speed = 26f;
            _moodTimer -= dt;
            switch (_mood)
            {
                case Mood.Dart:
                    speed = 150f;
                    if (_moodTimer <= 0f)
                    {
                        _mood = Mood.Look;
                        _moodTimer = 3f;
                        _target = _lookAt;
                    }

                    break;
                case Mood.Look:
                    speed = 40f;
                    if (_moodTimer <= 0f) _mood = Mood.Wander;
                    break;
                case Mood.Eat:
                    speed = 55f;
                    Flake food = NearestFlake();
                    if (food == null)
                    {
                        _mood = Mood.Wander;
                        _target = PickWander();
                    }
                    else
                    {
                        _target = food.Position;
                        if (Vector2.Distance(_position, food.Position) < 7f) Hide(food);
                    }

                    break;
                default:
                    if (Vector2.Distance(_position, _target) < 4f) _target = PickWander();
                    if (NearestFlake() != null) _mood = Mood.Eat;
                    break;
            }

            Vector2 to = _target - _position;
            float step = Mathf.Min(to.magnitude, speed * dt);
            if (to.sqrMagnitude > 0.01f) _position += to.normalized * step;
            if (Mathf.Abs(to.x) > 2f) _facing = Mathf.Sign(to.x);
            if (_mood == Mood.Look && to.magnitude < 3f) _facing = Mathf.Sign(_lookAt.x - _position.x + 0.01f) * _facing;

            bool fry = tank.IsFry || species == null || species.Sprite == null;
            Sprite sprite = fry ? (_fry != null && _fry.Length > 0 ? _fry[(int)(t * 6f) % _fry.Length] : null) : species.Sprite;
            _fish.sprite = sprite;
            _shownSize = Mathf.MoveTowards(_shownSize, tank.SizeFactor, dt * 0.25f);
            Vector2 pixels = sprite != null ? sprite.rect.size : new Vector2(28f, 14f);
            float size = fry ? 1f : _shownSize;
            RectTransform rect = _fish.rectTransform;
            rect.sizeDelta = pixels * size * Scale;
            float bob = Mathf.Sin(t * 2.2f) * 2f;
            rect.anchoredPosition = (_position + new Vector2(0f, bob)) * Scale;
            rect.localScale = new Vector3(_facing, 1f, 1f);
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(to.y * 0.4f, -12f, 12f) * _facing);
            _fish.Phase = t * (_mood == Mood.Dart ? 22f : 9f);
            _fish.Amplitude = fry ? 0f : _mood == Mood.Dart ? 3f : 1.4f;
            _fish.Refresh();
        }

        private Vector2 PickWander() => new Vector2(Random.Range(Swim.xMin, Swim.xMax), Random.Range(Swim.yMin, Swim.yMax));

        // ---------- Les flocons ----------

        private void DropFlakes()
        {
            for (int i = 0; i < _flakes.Count; i++)
            {
                Flake flake = _flakes[i];
                flake.Active = true;
                flake.Age = -i * 0.08f;
                flake.Position = new Vector2(Mathf.Clamp(_position.x + Random.Range(-50f, 50f), Swim.xMin, Swim.xMax), SurfaceY);
                flake.Image.color = i % 2 == 0 ? new Color(0.92f, 0.56f, 0.24f) : new Color(0.72f, 0.40f, 0.20f);
            }

            _mood = Mood.Eat;
        }

        private void UpdateFlakes(float dt)
        {
            foreach (Flake flake in _flakes)
            {
                if (!flake.Active) continue;
                flake.Age += dt;
                if (flake.Age < 0f)
                {
                    flake.Image.enabled = false;
                    continue;
                }

                if (flake.Position.y > SandY + 2f)
                {
                    flake.Position += new Vector2(Mathf.Sin(flake.Age * 3f + flake.Position.x) * 6f, -14f) * dt;
                }
                else if (flake.Age > 12f)
                {
                    Hide(flake);
                    continue;
                }

                flake.Image.enabled = true;
                flake.Image.rectTransform.anchoredPosition = flake.Position * Scale;
            }
        }

        private Flake NearestFlake()
        {
            Flake best = null;
            float bestDistance = float.MaxValue;
            foreach (Flake flake in _flakes)
            {
                if (!flake.Active || flake.Age < 0f) continue;
                float d = Vector2.Distance(flake.Position, _position);
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = flake;
                }
            }

            return best;
        }

        private static void Hide(Flake flake)
        {
            flake.Active = false;
            flake.Image.enabled = false;
        }

        // ---------- Dans la pièce ----------

        private void BuildRoomFish()
        {
            HouseBuilding house = FindAnyObjectByType<HouseBuilding>();
            if (house == null) return;
            var tank = new GameObject("Petit aquarium - pensionnaire");
            tank.transform.position = house.TankSpot;
            _roomTank = tank.transform;
            var fish = new GameObject("Poisson");
            fish.transform.SetParent(_roomTank, false);
            _roomFish = fish.AddComponent<SpriteRenderer>();
            _roomFish.sortingOrder = 11;
        }

        private void UpdateRoomFish(float dt)
        {
            if (_roomFish == null) return;
            HomeTank tank = Tank;
            FishSpecies species = Species;
            _roomFish.enabled = !tank.IsEmpty;
            if (tank.IsEmpty) return;

            const float pixel = 1f / 32f;
            if (tank.HasEgg)
            {
                Sprite egg = _skin != null ? _skin.FishEgg : null;
                _roomFish.sprite = egg;
                _roomFish.flipX = false;
                float eggScale = egg != null ? 6f * pixel / egg.bounds.size.x : 1f;
                _roomFish.transform.localScale = Vector3.one * eggScale;
                _roomFish.transform.localPosition = new Vector2(4f, 35f) * pixel;
                return;
            }

            bool fry = tank.IsFry || species == null || species.Sprite == null;
            Sprite sprite = fry ? (_fry != null && _fry.Length > 0 ? _fry[(int)(Time.time * 6f) % _fry.Length] : null) : species.Sprite;
            _roomFish.sprite = sprite;
            float width = fry ? 6f : 16f * tank.SizeFactor;
            float scale = sprite != null ? width * pixel / sprite.bounds.size.x : 1f;
            _roomFish.transform.localScale = Vector3.one * scale;
            float range = (17f - width * 0.5f) * pixel;
            _roomX += _roomDir * dt * 0.12f;
            if (Mathf.Abs(_roomX) > range)
            {
                _roomX = Mathf.Clamp(_roomX, -range, range);
                _roomDir = -_roomDir;
            }

            _roomFish.flipX = _roomDir < 0f;
            _roomFish.transform.localPosition = new Vector2(_roomX, (41f + Mathf.Sin(Time.time * 1.7f) * 2f) * pixel);
        }

        // ---------- Construction ----------

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Interface du petit aquarium", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 15;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            _prompt = UiFactory.Label(root, "Invite petit aquarium", 32, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_prompt);
            _prompt.text = $"{KeyNames.Of(Key.E, "E")} : regarder le petit aquarium";
            UiFactory.Place(_prompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(900f, 50f));
            _prompt.gameObject.SetActive(false);

            Image back = UiFactory.Plain(root, "Petit aquarium", Color.black);
            UiFactory.Stretch(back.rectTransform);
            back.raycastTarget = true;
            _window = back.gameObject;

            _view = UiFactory.Plain(back.rectTransform, "Gros plan", Color.white);
            _viewRect = _view.rectTransform;
            UiFactory.Center(_viewRect, Vector2.zero, new Vector2(ViewWidth, ViewHeight) * Scale);
            _view.gameObject.AddComponent<RectMask2D>();

            _egg = NewImage(_viewRect, "Oeuf", new Vector2(0.5f, 0f));
            _egg.sprite = _skin != null ? _skin.FishEgg : null;
            _egg.rectTransform.anchoredPosition = EggSpot * Scale;
            _egg.rectTransform.sizeDelta = new Vector2(20f, 20f) * Scale;

            var fishObject = new GameObject("Pensionnaire", typeof(RectTransform), typeof(WigglingImage));
            fishObject.transform.SetParent(_viewRect, false);
            _fish = fishObject.GetComponent<WigglingImage>();
            _fish.raycastTarget = false;
            RectTransform fishRect = _fish.rectTransform;
            fishRect.anchorMin = fishRect.anchorMax = Vector2.zero;
            fishRect.pivot = new Vector2(0.5f, 0.5f);

            for (int i = 0; i < FlakeCount; i++)
            {
                Image image = NewImage(_viewRect, "Flocon", new Vector2(0.5f, 0.5f));
                image.rectTransform.sizeDelta = new Vector2(i % 3 == 0 ? 3f : 2f, 2f) * Scale;
                _flakes.Add(new Flake { Image = image });
            }

            _knock = UiFactory.Label(_viewRect, "Toc toc", 40, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_knock);
            _knock.text = "Toc toc !";
            _knock.rectTransform.anchorMin = _knock.rectTransform.anchorMax = Vector2.zero;
            _knock.rectTransform.sizeDelta = new Vector2(300f, 60f);
            _knock.gameObject.SetActive(false);

            _title = UiFactory.TitlePlaque(back.rectTransform, _skin, "Petit aquarium", 36, new Vector2(0f, 470f), new Vector2(520f, 72f), out _titlePlaque);

            _status = UiFactory.Label(back.rectTransform, "État", 30, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.70f));
            UiFactory.Bold(_status);
            UiFactory.Place(_status.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(0f, 44f));

            _message = UiFactory.Label(back.rectTransform, "Message", 34, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_message);
            UiFactory.Place(_message.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 90f), new Vector2(0f, 56f));
            _message.gameObject.SetActive(false);

            _help = UiFactory.Label(back.rectTransform, "Aide", 26, TextAnchor.MiddleCenter, new Color(0.86f, 0.88f, 0.92f));
            UiFactory.Place(_help.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(0f, 40f));

            _window.SetActive(false);
        }

        private static Image NewImage(RectTransform parent, string name, Vector2 pivot)
        {
            Image image = UiFactory.Plain(parent, name, Color.white);
            RectTransform rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = pivot;
            image.raycastTarget = false;
            return image;
        }
    }
}
