using System.Collections;
using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.Save;
using FishAndChill.Story;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Le guide à l'écran : l'objectif de l'introduction (<see cref="IntroObjective"/>), puis l'étape en cours de la quête suivie
    /// (<see cref="QuestTracker"/>, choisie dans le journal), affiché en haut à droite, un bandeau quand il est réussi, un
    /// repère doré dans le monde (ou une flèche au bord de l'écran). Pendant l'introduction seulement : l'écriteau et le cadenas
    /// des portes encore fermées, et l'heure qui suit l'histoire (<see cref="IntroHours"/>).
    /// </summary>
    public sealed class IntroGuide : MonoBehaviour
    {
        private const float PanelWidth = 590f;
        private const float DoneSeconds = 2.4f;
        private const float BannerSeconds = 2.8f;
        private const float SweepSeconds = 2.8f;

        private static readonly Color Gold = new Color(1f, 0.87f, 0.44f);
        private static readonly Color Good = new Color(0.56f, 0.90f, 0.54f);
        private static readonly Color Soft = new Color(0.87f, 0.90f, 0.94f);

        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private FishingController _fishing;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private WeatherSystem _weather;
        [SerializeField] private Minimap _minimap;
        [SerializeField] private WorldMap _map;
        [SerializeField] private UiSkin _skin;
        [SerializeField, Tooltip("Icônes : eau, conservateur, boutique, Mamie Rose, commande, phare, laboratoire (ordre de IntroObjective.Goal, après None).")]
        private Sprite[] _icons = new Sprite[0];
        [SerializeField, Tooltip("Cadenas des portes fermées.")] private Sprite _lock;

        private readonly List<(InteriorBuilding building, SpriteRenderer padlock)> _doors = new List<(InteriorBuilding, SpriteRenderer)>();
        private RectTransform _root;
        private RectTransform _panel;
        private Image _icon;
        private Image _check;
        private Text _title;
        private Text _detail;
        private Text _count;
        private RectTransform _bar;
        private RectTransform _barFill;
        private Image _banner;
        private Text _bannerTitle;
        private Text _bannerDetail;
        private readonly Image[] _sparks = new Image[18];
        private Image _pin;
        private RectTransform _edge;
        private RectTransform _edgeArrow;
        private Image _edgeIcon;
        private GameObject _sign;
        private Text _signName;
        private Text _signText;
        private Image _dusk;
        private Text _duskTitle;
        private Text _duskDetail;

        private TrackedObjective _shown;
        private TrackedObjective _tracked;   // la quête suivie, relue deux fois par seconde
        private float _nextTracked;
        private int _missing;
        private float _slide = 1f;        // 1 : hors de l'écran, 0 : en place
        private float _done = -1f;        // temps depuis la réussite
        private float _bannerTime = -1f;
        private float _signTime;
        private float _calm;
        private bool _sweeping;
        private float _nextDoors;

        /// <summary>Un objectif vient d'être réussi (son).</summary>
        public event System.Action Achieved;

        /// <summary>L'objectif est affiché : l'aide du haut de l'écran descend d'un cran pour ne pas passer dessous.</summary>
        public static bool PanelOpen { get; private set; }

        /// <summary>Hauteur du panneau : une étape longue passe sur deux lignes.</summary>
        public static float PanelHeight { get; private set; }

        /// <summary>Le bandeau « Objectif réussi ! » occupe la place de l'aide.</summary>
        public static bool BannerOpen { get; private set; }

        /// <summary>L'objectif affiché (null : aucun).</summary>
        public TrackedObjective Shown => _shown;

        /// <summary>La nuit tombe ou le jour se lève.</summary>
        public bool Sweeping => _sweeping;

        private void Start()
        {
            if (_progress == null || _player == null || _cycle == null)
            {
                enabled = false;
                return;
            }

            _progress.EnsureCreated();
            BuildUi();
            foreach (InteriorBuilding building in FindObjectsByType<InteriorBuilding>())
            {
                var go = new GameObject("Cadenas");
                go.transform.SetParent(transform, false);
                go.transform.position = building.transform.position + new Vector3(0f, 0.95f, 0f);
                go.transform.localScale = Vector3.one * 1.6f;
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = _lock;
                renderer.sortingOrder = 31;
                renderer.enabled = false;
                _doors.Add((building, renderer));
            }

            InteriorBuilding.DoorRefused += OnDoorRefused;
        }

        private void OnDestroy()
        {
            InteriorBuilding.DoorRefused -= OnDoorRefused;
            PanelOpen = BannerOpen = false;
        }

        private void Update()
        {
            if (!SaveManager.InGame) return;
            bool running = IntroQuest.Running && !IntroScene.Playing;
            if (Time.unscaledTime >= _nextDoors)
            {
                _nextDoors = Time.unscaledTime + 0.25f;
                foreach ((InteriorBuilding building, SpriteRenderer padlock) in _doors) padlock.enabled = (running || (IntroQuest.AquariumGiven && (building is PetShopBuilding || building is CardShopBuilding || building is ClothesShopBuilding))) && building.ClosedReason != null;
                // Partie commencée avant que la boutique soit fermée : les trois espèces sont déjà rendues.
                if (running && _progress.Aquarium.SpeciesCount >= IntroQuest.Species) IntroQuest.MarkShopOpen();
            }

            UpdateClock(running);
            UpdateObjective(running);
            UpdateBanner();
            UpdateSign();
            UpdateMarkers(running);
        }

        // ---------- L'heure suit l'histoire ----------

        private void UpdateClock(bool running)
        {
            if (!running)
            {
                _cycle.HoldAt = -1f;
                return;
            }

            if (_weather != null && _weather.Current != Weather.Clear) _weather.SetWeather(Weather.Clear, 24f);
            if (_sweeping) return;
            bool night = IntroQuest.NightStep;
            IntroHours.Window(night, out float from, out float to);
            bool fits = IntroHours.Fits(_cycle.Hour, night);
            _cycle.HoldAt = fits ? to : _cycle.Hour;
            if (fits)
            {
                _calm = 0f;
                return;
            }

            bool free = !_player.Locked && (_fishing == null || _fishing.State == FishingState.Idle) && Time.timeScale > 0f;
            _calm = free ? _calm + Time.deltaTime : 0f;
            if (_calm > 0.35f) StartCoroutine(Sweep(night, from));
        }

        /// <summary>Le soleil file jusqu'à l'heure de l'étape, le joueur immobile, une phrase au milieu de l'écran.</summary>
        private IEnumerator Sweep(bool night, float target)
        {
            _sweeping = true;
            _calm = 0f;
            float start = _cycle.Hour;
            float hours = Mathf.Repeat(target - start, 24f);
            _duskTitle.text = night ? "La nuit tombe..." : "Un nouveau jour se lève";
            _duskDetail.text = night ? (IntroQuest.HouseKeyGiven ? "Ton lit t'attend, dans la maison au toit de tuiles" : IntroQuest.LighthouseAsked ? "Le phare s'allume sur la pointe nord" : "Le mérou paon va bientôt sortir")
                : IntroQuest.LegendTold ? "Le laboratoire vient d'ouvrir" : "L'île se réveille doucement";
            for (float t = 0f; t < SweepSeconds; t += Time.unscaledDeltaTime)
            {
                _player.Locked = true;
                float k = Mathf.Clamp01(t / SweepSeconds);
                _cycle.HoldAt = -1f;
                _cycle.SetHour(start + hours * Mathf.SmoothStep(0f, 1f, k));
                float alpha = Mathf.Min(Mathf.Clamp01(t / 0.4f), Mathf.Clamp01((SweepSeconds - t) / 0.5f));
                ShowDusk(alpha);
                yield return null;
            }

            _cycle.SetHour(target);
            ShowDusk(0f);
            _player.Locked = false;
            _sweeping = false;
        }

        private void ShowDusk(float alpha)
        {
            _dusk.enabled = alpha > 0f;
            _dusk.color = new Color(0.03f, 0.05f, 0.13f, 0.45f * alpha);
            _duskTitle.color = new Color(1f, 0.95f, 0.82f, alpha);
            _duskDetail.color = new Color(0.84f, 0.89f, 0.94f, alpha);
        }

        // ---------- L'objectif ----------

        /// <summary>L'étape en cours de la quête suivie, hors de l'introduction.</summary>
        private TrackedObjective Tracked()
        {
            if (IntroQuest.Running || IntroScene.Playing) return _tracked = null;
            if (Time.unscaledTime < _nextTracked) return _tracked;
            _nextTracked = Time.unscaledTime + 0.5f;
            List<QuestEntry> main = QuestCatalog.Main(_progress, _fishing);
            string title = QuestTracker.Title(main);
            // La quête suivie d'office vient de finir : on la fête avant de passer à la suivante.
            if (_shown != null && !_shown.Intro && !_shown.Finished && _shown.Quest != title && QuestTracker.Saved.Length == 0)
            {
                QuestEntry finished = main.Find(q => q.Title == _shown.Quest && q.Done);
                if (finished != null) return _tracked = TrackedObjective.From(finished);
            }

            QuestEntry quest = QuestCatalog.Find(title, main, _progress, _fishing);
            // Une commande de la veille n'existe plus : au bout de trois secondes, retour à la quête d'avant.
            _missing = title != null && quest == null ? _missing + 1 : 0;
            if (_missing > 6)
            {
                _missing = 0;
                QuestTracker.Release();
            }

            _tracked = TrackedObjective.From(quest);
            // Suivie, mais déjà finie avant d'être montrée : rien à fêter.
            if (quest != null && quest.Done && (_shown == null || _shown.Quest != quest.Title))
            {
                QuestTracker.Release();
                _tracked = null;
            }

            return _tracked;
        }

        private void UpdateObjective(bool running)
        {
            float dt = Time.unscaledDeltaTime;
            bool busy = _player.Locked || _sweeping || (_minimap != null && _minimap.IsOpen);
            TrackedObjective now = running ? TrackedObjective.From(IntroObjective.Current(_progress)) : busy ? _tracked : Tracked();
            if (_done >= 0f)
            {
                _done += dt;
                if (_done >= DoneSeconds) { _shown = null; _done = -1f; _slide = 1f; }
            }
            else if (!busy)
            {
                bool achieved = _shown != null && _shown.AchievedBy(now);
                if (achieved && _fishing != null && _fishing.State != FishingState.Idle)
                {
                    // On laisse d'abord admirer la prise ; le bandeau vient juste après.
                }
                else if (achieved)
                {
                    _done = 0f;
                    _bannerTime = 0f;
                    bool finished = now != null && now.Finished && !_shown.Intro;
                    _bannerTitle.text = finished ? "Quête terminée !" : _shown.Intro ? "Objectif réussi !" : "Étape réussie !";
                    _bannerDetail.text = _shown.Intro || finished ? _shown.Title : _shown.Detail;
                    if (finished)
                    {
                        QuestTracker.Release();
                        _nextTracked = 0f;
                    }

                    if (_shown.Max > 0) _shown.Count = _shown.Max;
                    Fill(_shown, true);
                    Achieved?.Invoke();
                }
                else if (now != null)
                {
                    _shown = now;
                    Fill(now, false);
                }
                else
                {
                    _shown = null;
                }
            }

            bool fighting = _fishing != null && _fishing.State == FishingState.Reeling;   // la jauge du combat prend toute la place
            bool visible = _shown != null && !busy && !fighting && !(_done > DoneSeconds - 0.4f);
            _slide = Mathf.MoveTowards(_slide, visible ? 0f : 1f, dt * 3f);
            float eased = 1f - (1f - _slide) * (1f - _slide);
            PanelOpen = _shown != null && _slide < 1f;
            _panel.gameObject.SetActive(PanelOpen);
            _panel.anchoredPosition = new Vector2(-28f + eased * (PanelWidth + 60f), -90f);
            float pop = _done >= 0f ? Mathf.Max(0f, 1f - _done * 3f) * 0.4f : 0f;
            _check.rectTransform.localScale = Vector3.one * (1f + pop);
        }

        private void Fill(TrackedObjective objective, bool done)
        {
            bool counted = objective.Max > 0;
            _icon.enabled = !done;
            _check.enabled = done;
            _icon.sprite = objective.Intro ? IconOf(objective.Target) : objective.Picture;
            _icon.color = objective.Tint;
            if (_icon.sprite == null) _icon.enabled = false;
            _title.color = done ? Good : Gold;
            if (_title.text != objective.Title) _title.text = objective.Title;
            if (_detail.text != objective.Detail) _detail.text = objective.Detail;
            float lines = Mathf.Max(36f, _detail.preferredHeight);
            _detail.rectTransform.sizeDelta = new Vector2(_detail.rectTransform.sizeDelta.x, lines);
            PanelHeight = (counted ? 124f : 88f) + lines;
            _panel.sizeDelta = new Vector2(PanelWidth, PanelHeight);
            _bar.gameObject.SetActive(counted);
            _count.enabled = counted;
            if (!counted) return;
            _count.text = $"{objective.Count} / {objective.Max}";
            _barFill.anchorMax = new Vector2(Mathf.Clamp01(objective.Count / (float)objective.Max), 1f);
            _barFill.GetComponent<Image>().color = done ? Good : new Color(0.94f, 0.70f, 0.16f);
        }

        private Sprite IconOf(IntroObjective.Goal goal)
        {
            int index = (int)goal - 1;
            return index >= 0 && index < _icons.Length ? _icons[index] : null;
        }

        private void UpdateBanner()
        {
            if (_bannerTime >= 0f) _bannerTime += Time.unscaledDeltaTime;
            if (_bannerTime > BannerSeconds) _bannerTime = -1f;
            bool on = _bannerTime >= 0f && !_player.Locked;
            BannerOpen = on;
            _banner.gameObject.SetActive(on);
            if (!on) return;
            float t = _bannerTime;
            float alpha = Mathf.Min(Mathf.Clamp01(t / 0.25f), Mathf.Clamp01((BannerSeconds - t) / 0.4f));
            float open = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / 0.35f), 3f);
            _banner.rectTransform.sizeDelta = new Vector2(Mathf.Max(120f, 760f * open), 92f);
            _banner.color = new Color(1f, 1f, 1f, alpha);
            float text = alpha * Mathf.Clamp01((t - 0.2f) / 0.2f);
            _bannerTitle.color = new Color(UiSkin.PlaqueText.r, UiSkin.PlaqueText.g, UiSkin.PlaqueText.b, text);
            _bannerDetail.color = new Color(1f, 1f, 1f, text);
            for (int i = 0; i < _sparks.Length; i++)
            {
                float angle = i * 2.4f;
                float distance = (1f - Mathf.Pow(1f - Mathf.Clamp01(t / 1.2f), 3f)) * (130f + i * 13 % 100);
                _sparks[i].rectTransform.anchoredPosition = new Vector2(Mathf.Cos(angle) * distance * 2.3f, Mathf.Sin(angle) * distance * 0.8f);
                Color color = i % 2 == 0 ? new Color(1f, 0.97f, 0.85f) : Gold;
                color.a = alpha * Mathf.Clamp01(1f - t / 1.3f);
                _sparks[i].color = color;
            }
        }

        // ---------- Portes fermées ----------

        private void OnDoorRefused(InteriorBuilding building)
        {
            if (IntroScene.Playing) return;
            _signName.text = building.DoorName;
            _signText.text = building.ClosedReason;
            _signTime = 2.4f;
            foreach ((InteriorBuilding door, SpriteRenderer padlock) in _doors)
            {
                if (door == building) padlock.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 40f) * 10f);
            }
        }

        private void UpdateSign()
        {
            _signTime -= Time.unscaledDeltaTime;
            bool on = _signTime > 0f && !_player.Locked;
            if (_sign.activeSelf == on) return;
            _sign.SetActive(on);
            if (!on) foreach ((InteriorBuilding _, SpriteRenderer padlock) in _doors) padlock.transform.localRotation = Quaternion.identity;
        }

        // ---------- Repère doré ----------

        private void UpdateMarkers(bool running)
        {
            QuestTracker.Following = _shown != null;
            QuestTracker.Spot = _shown != null && !_shown.Intro && _done < 0f ? Outside(_shown) : null;
            bool free = _shown != null && _done < 0f && !_player.Locked && !_sweeping;
            Vector2? spot = !free ? null : _shown.Intro ? (running ? Spot(_shown.Target) : null) : TrackedSpot(_shown);
            bool inside = InteriorBuilding.Occupied != null;
            Camera view = Camera.main;
            if (spot == null || view == null || (_minimap != null && _minimap.IsOpen))
            {
                _pin.gameObject.SetActive(false);
                _edge.gameObject.SetActive(false);
                return;
            }

            Vector2 at = view.WorldToViewportPoint(spot.Value);
            Vector2 size = _root.rect.size;
            var local = new Vector2((at.x - 0.5f) * size.x, (at.y - 0.5f) * size.y);
            bool seen = at.x > 0.03f && at.x < 0.97f && at.y > 0.03f && at.y < 0.93f;
            bool nearWater = _shown.Target == IntroObjective.Goal.Water && !inside && NearWater();
            _pin.gameObject.SetActive(seen && !nearWater);
            _edge.gameObject.SetActive(!seen && !inside && !nearWater);
            float time = Time.unscaledTime;
            if (seen)
            {
                _pin.sprite = _minimap != null ? _minimap.GoalSprite : null;
                _pin.rectTransform.anchoredPosition = local + new Vector2(0f, 14f + Mathf.Abs(Mathf.Sin(time * 3.2f)) * 20f);
                return;
            }

            // Hors de l'écran : au bord, dans sa direction, sans toucher ni l'objectif ni les icônes.
            Vector2 half = size * 0.5f;
            Vector2 direction = local.normalized;
            float reach = Mathf.Min((half.x - 150f) / Mathf.Max(0.001f, Mathf.Abs(direction.x)), (half.y - (direction.y > 0f ? 270f : 250f)) / Mathf.Max(0.001f, Mathf.Abs(direction.y)));
            _edge.anchoredPosition = direction * (reach + Mathf.Sin(time * 5f) * 7f);
            _edgeArrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            _edgeArrow.anchoredPosition = direction * 52f;
            _edgeIcon.sprite = _shown.Target != IntroObjective.Goal.None ? IconOf(_shown.Target) : _shown.Picture;
        }

        /// <summary>Où mène la quête suivie, dehors : un lieu, un habitant ou un bâtiment ; rien la plupart du temps.</summary>
        private Vector2? Outside(TrackedObjective objective) =>
            objective.Place ?? (objective.Person != null ? Minimap.Above(objective.Person) : _minimap != null ? _minimap.SpotOf(objective.Target) : null);

        /// <summary>
        /// Le repère de la quête suivie, plus discret que celui de l'introduction : seulement sur cette île, et à l'intérieur
        /// seulement dans la bonne pièce (pas de flèche vers la sortie).
        /// </summary>
        private Vector2? TrackedSpot(TrackedObjective objective)
        {
            InteriorBuilding room = InteriorBuilding.Occupied;
            if (room != null)
            {
                bool here = (room is AquariumBuilding && objective.Target == IntroObjective.Goal.Curator)
                    || (room is ShopBuilding && objective.Target == IntroObjective.Goal.Shop) || (room is LabBuilding && objective.Target == IntroObjective.Goal.Lab)
                    || (room is HouseBuilding && objective.Target == IntroObjective.Goal.House);
                return here ? Spot(objective.Target) : null;
            }

            Vector2? spot = Outside(objective);
            return spot.HasValue && _minimap != null && _minimap.Shows(spot.Value) ? spot : null;
        }

        private bool NearWater()
        {
            if (_map == null) return false;
            Vector2 feet = _player.transform.position;
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                if (_map.IsWater(feet + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 2f)) return true;
            }

            return false;
        }

        /// <summary>Où poser le repère : la destination, celui qui attend dans la pièce, ou le paillasson pour ressortir.</summary>
        private Vector2? Spot(IntroObjective.Goal goal)
        {
            InteriorBuilding room = InteriorBuilding.Occupied;
            if (room == null) return _minimap != null ? _minimap.SpotOf(goal) : null;
            switch (room)
            {
                case AquariumBuilding _ when goal == IntroObjective.Goal.Curator:
                    Villagers.Villager curator = Villagers.Villager.ById("conservateur");
                    return curator != null ? (Vector2)curator.transform.position + new Vector2(0f, 1.3f) : (Vector2?)null;
                case ShopBuilding shop when goal == IntroObjective.Goal.Shop: return shop.CounterFront;
                case LabBuilding lab when goal == IntroObjective.Goal.Lab: return lab.DeskFront;
                case HouseBuilding house when goal == IntroObjective.Goal.House: return house.BedFront;
                case LighthouseTop top when goal == IntroObjective.Goal.Lighthouse: return top.InteriorOrigin + LighthouseTop.ScopeFront;
                default: return room.InsideDoor + new Vector2(0f, -0.5f);
            }
        }

        // ---------- Interface ----------

        private void BuildUi()
        {
            var canvasObject = new GameObject("Interface de l'introduction", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 4;   // sous la petite carte, le sac et les menus
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _root = canvasObject.GetComponent<RectTransform>();

            _dusk = UiFactory.Plain(_root, "Crépuscule", Color.clear);
            UiFactory.Stretch(_dusk.rectTransform);

            _pin = UiFactory.Plain(_root, "Repère", Color.white);
            UiFactory.Center(_pin.rectTransform, Vector2.zero, new Vector2(72f, 90f));
            _pin.rectTransform.pivot = new Vector2(0.5f, 0f);

            var edge = new GameObject("Flèche de bord", typeof(RectTransform));
            _edge = edge.GetComponent<RectTransform>();
            _edge.SetParent(_root, false);
            UiFactory.Center(_edge, Vector2.zero, new Vector2(84f, 84f));
            Image arrow = UiFactory.Plain(_edge, "Flèche", Color.white);
            arrow.sprite = Draw(20, 24, (x, y) => Arrow(x, y));
            _edgeArrow = arrow.rectTransform;
            UiFactory.Center(_edgeArrow, Vector2.zero, new Vector2(50f, 60f));
            Image disc = UiFactory.Plain(_edge, "Rond", Color.white);
            disc.sprite = Draw(28, 28, (x, y) =>
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(14f, 14f));
                return d > 14f ? Color.clear : d > 12.4f ? Dark : d > 10.4f ? Gold : new Color(1f, 0.96f, 0.85f);
            });
            UiFactory.Center(disc.rectTransform, Vector2.zero, new Vector2(84f, 84f));
            _edgeIcon = UiFactory.Plain(_edge, "Icône", Color.white);
            _edgeIcon.preserveAspect = true;
            UiFactory.Center(_edgeIcon.rectTransform, Vector2.zero, new Vector2(48f, 48f));

            Image panel = UiFactory.Sliced(_root, "Objectif", _skin != null ? _skin.Panel : null, Color.white);
            _panel = panel.rectTransform;
            UiFactory.Place(_panel, Vector2.one, Vector2.one, Vector2.one, new Vector2(-28f, -90f), new Vector2(PanelWidth, 124f));
            _icon = UiFactory.Plain(_panel, "Icône", Color.white);
            _icon.preserveAspect = true;
            Left(_icon.rectTransform, 62f, new Vector2(60f, 60f));
            _check = UiFactory.Plain(_panel, "Réussi", Color.white);
            _check.sprite = Draw(20, 20, (x, y) => Check(x, y));
            Left(_check.rectTransform, 62f, new Vector2(64f, 64f));
            _title = UiFactory.Label(_panel, "Titre", 32, TextAnchor.MiddleLeft, Gold);
            UiFactory.Place(_title.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, 1f), new Vector2(112f, -20f), new Vector2(-130f, 42f));
            _detail = UiFactory.Label(_panel, "Détail", 27, TextAnchor.MiddleLeft, Soft);
            _detail.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Place(_detail.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, 1f), new Vector2(112f, -62f), new Vector2(-130f, 36f));
            Image bar = UiFactory.Plain(_panel, "Barre", new Color(0.03f, 0.05f, 0.09f));
            _bar = bar.rectTransform;
            UiFactory.Place(_bar, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0.5f), new Vector2(112f, 38f), new Vector2(280f, 20f));
            Image fill = UiFactory.Plain(_bar, "Avancée", Gold);
            _barFill = fill.rectTransform;
            UiFactory.Stretch(_barFill, 3f);
            _count = UiFactory.Label(_panel, "Compte", 30, TextAnchor.MiddleRight, Color.white);
            UiFactory.Place(_count.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0.5f), new Vector2(-26f, 38f), new Vector2(150f, 40f));

            _banner = UiFactory.Sliced(_root, "Objectif réussi", _skin != null ? _skin.Plaque : null, Color.white);
            UiFactory.Center(_banner.rectTransform, new Vector2(0f, 268f), new Vector2(760f, 92f));
            for (int i = 0; i < _sparks.Length; i++)
            {
                _sparks[i] = UiFactory.Plain(_banner.rectTransform, "Étincelle", Color.clear);
                UiFactory.Center(_sparks[i].rectTransform, Vector2.zero, new Vector2(9f, 9f));
            }

            _bannerTitle = UiFactory.Label(_banner.rectTransform, "Titre", 46, TextAnchor.MiddleCenter, UiSkin.PlaqueText, shadow: false);
            _bannerTitle.text = "Objectif réussi !";
            UiFactory.Center(_bannerTitle.rectTransform, Vector2.zero, new Vector2(760f, 70f));
            _bannerDetail = UiFactory.Label(_banner.rectTransform, "Détail", 34, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Center(_bannerDetail.rectTransform, new Vector2(0f, -76f), new Vector2(1000f, 46f));

            Image sign = UiFactory.Sliced(_root, "Écriteau", _skin != null ? _skin.Panel : null, Color.white);
            UiFactory.Place(sign.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(1040f, 136f));
            _signText = UiFactory.Label(sign.rectTransform, "Texte", 32, TextAnchor.MiddleCenter, Color.white);
            _signText.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Stretch(_signText.rectTransform, 26f);
            _signName = UiFactory.TitlePlaque(sign.rectTransform, _skin, "Porte", 30, new Vector2(0f, 70f), new Vector2(380f, 60f), out _);
            _sign = sign.gameObject;
            _sign.SetActive(false);

            _duskTitle = UiFactory.Label(_root, "Heure", 78, TextAnchor.MiddleCenter, Color.clear);
            UiFactory.Center(_duskTitle.rectTransform, new Vector2(0f, 250f), new Vector2(1400f, 100f));
            _duskDetail = UiFactory.Label(_root, "Détail de l'heure", 36, TextAnchor.MiddleCenter, Color.clear);
            UiFactory.Center(_duskDetail.rectTransform, new Vector2(0f, 178f), new Vector2(1200f, 50f));

            foreach (Graphic graphic in canvasObject.GetComponentsInChildren<Graphic>(true)) graphic.raycastTarget = false;
            ShowDusk(0f);
            _panel.gameObject.SetActive(false);
            _banner.gameObject.SetActive(false);
            _pin.gameObject.SetActive(false);
            _edge.gameObject.SetActive(false);
        }

        private static void Left(RectTransform rect, float x, Vector2 size) =>
            UiFactory.Place(rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0f), size);

        // ---------- Petits dessins (faits au démarrage, comme ceux de la minimap) ----------

        private static readonly Color Dark = new Color(0.30f, 0.16f, 0.04f);

        /// <summary>Pointe dorée tournée vers la droite.</summary>
        private static Color Arrow(int x, int y)
        {
            bool In(float px, float py) => px >= 2f && px <= 18f && Mathf.Abs(py - 11.5f) <= (18f - px) * 0.68f;
            if (!In(x, y)) return Color.clear;
            return In(x - 2, y) && In(x + 2, y) && In(x, y - 2) && In(x, y + 2) ? new Color(1f, 0.79f, 0.24f) : Dark;
        }

        /// <summary>Rond vert coché.</summary>
        private static Color Check(int x, int y)
        {
            var p = new Vector2(x + 0.5f, y + 0.5f);
            float d = Vector2.Distance(p, new Vector2(10f, 10f));
            if (d > 9.8f) return Color.clear;
            bool tick = (p.x >= 5f && p.x <= 8.6f && Mathf.Abs(p.y - (15f - p.x) + 0.6f) < 1.6f) || (p.x > 7.6f && p.x <= 15.4f && Mathf.Abs(p.y - (p.x - 2f)) < 1.6f);
            return tick ? new Color(0.94f, 1f, 0.86f) : d > 8.4f ? new Color(0.08f, 0.26f, 0.12f) : new Color(0.20f, 0.54f, 0.25f);
        }

        private static Sprite Draw(int width, int height, System.Func<int, int, Color> pixel)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++) texture.SetPixel(x, y, pixel(x, y));
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 16f);
        }
    }
}
