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
    /// Les écrans de la nurserie. Devant un bassin, E ouvre le gros plan : le petit y nage, on choisit un poisson de son sac
    /// et on le nourrit une fois par jour (<see cref="Collection.Nursery"/>). Devant la cuve, E ranime le fossile complet qui
    /// attend : bouillonnement, éclair, et un petit en sort, installé dans un bassin.
    /// </summary>
    public sealed class NurseryView : MonoBehaviour
    {
        private const int SlotCount = 5;

        /// <summary>L'eau visible du gros plan, au-dessus des panneaux (unités d'interface, centre de l'écran = 0).</summary>
        private static readonly Rect Swim = new Rect(-740f, -190f, 1480f, 560f);
        private const float SurfaceY = 372f;

        private static readonly Color Gold = new Color(1f, 0.86f, 0.42f);
        private static readonly Color Soft = new Color(0.80f, 0.86f, 0.90f);
        private static readonly Color Dim = new Color(0.55f, 0.62f, 0.68f);
        private static readonly Color Green = new Color(0.66f, 0.94f, 0.62f);
        private static readonly Color DarkInk = new Color(0.26f, 0.16f, 0.08f);

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private LabBuilding _lab;
        [SerializeField] private NurseryRoom _room;
        [SerializeField] private ObservationView _observation;
        [SerializeField, Tooltip("Le gros plan de chaque bassin (960×540).")] private Sprite[] _closeUps = new Sprite[0];
        [SerializeField, Tooltip("La cuve vide (96×152).")] private Sprite _vat;
        [SerializeField, Tooltip("Case choisie.")] private Sprite _cell;

        private sealed class Slot
        {
            public Image Frame;
            public Image Icon;
            public Text Name;
            public Text Tag;
            public int BagIndex = -1;
        }

        private Text _prompt;

        // Gros plan d'un bassin.
        private GameObject _window;
        private Image _view;
        private WigglingImage _baby;
        private Image _food;
        private Text _name;
        private Text _meals;
        private readonly Image[] _gems = new Image[Nursery.MealsPerStage];
        private readonly Image[] _ages = new Image[3];
        private readonly Text[] _ageNames = new Text[3];
        private Text _taste;
        private Text _ask;
        private Text _help;
        private readonly List<Slot> _slots = new List<Slot>();
        private int _tank;
        private int _selected;
        private int _scroll;
        private Vector2 _position;
        private Vector2 _target;
        private float _facing = 1f;
        private float _pop;
        private float _messageTimer;
        private bool _eating;
        private Vector2 _foodAt;
        private string _afterMeal;
        private AgeStage _shownStage;

        // Réanimation.
        private GameObject _vatWindow;
        private RectTransform _vatRect;
        private readonly List<Image> _pieces = new List<Image>();
        private Image _newborn;
        private Image _flash;
        private Text _vatText;
        private Text _vatHelp;
        private readonly List<Image> _bubbles = new List<Image>();
        private PrehistoricSpecies _reviving;
        private float _vatTimer;
        private bool _born;

        private int _openedFrame = -1;
        private int _closedFrame = -1;

        /// <summary>Le joueur est devant un bassin ou la cuve, ou l'un de leurs écrans est ouvert : E n'ouvre pas le sac.</summary>
        public static bool Busy { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetFlags() => Busy = false;

        private Nursery Babies => _progress.Nursery;
        private int Today => HomeTank.DayOf(_cycle != null ? _cycle.TotalHours : 0.0);
        private PrehistoricSpecies Species => _room.Find(Babies.SpeciesIn(_tank));

        private void Start() => BuildUi();

        private void Update()
        {
            if (_lab == null || _room == null || _progress == null) return;
            if (_observation != null && _observation.IsOpen)
            {
                Busy = true;
                _closedFrame = Time.frameCount;
                return;
            }

            if (_window.activeSelf || _vatWindow.activeSelf)
            {
                Busy = true;
                if (_window.activeSelf) UpdateFeeding(Time.unscaledDeltaTime);
                else UpdateRevival(Time.unscaledDeltaTime);
                return;
            }

            bool free = _player != null && !_player.Locked;
            int tank = free ? _lab.NurseryTankInFront() : -1;
            bool vat = free && tank < 0 && _lab.AtVat;
            bool scope = free && tank < 0 && !vat && _observation != null && _lab.AtScope;
            Busy = tank >= 0 || vat || scope;
            _prompt.gameObject.SetActive(Busy);
            if (!Busy) return;

            if (scope)
            {
                bool any = _observation.HasSomethingToShow;
                _prompt.text = any ? $"{KeyNames.Of(Key.E, "E")} : regarder dans la longue-vue" : "Longue-vue : relâche d'abord une bête adulte";
                if (!any || !InteractInput.PressedThisFrame() || Time.frameCount == _closedFrame) return;
                _prompt.gameObject.SetActive(false);
                _observation.Open();
                return;
            }

            PrehistoricSpecies living = tank >= 0 ? _room.Find(Babies.SpeciesIn(tank)) : null;
            PrehistoricSpecies waiting = vat ? _room.Waiting() : null;
            bool ready = waiting != null && Babies.NextTank() >= 0;
            _prompt.text = vat ? VatPrompt(waiting, ready) : TankPrompt(tank, living);
            if (!InteractInput.PressedThisFrame() || Time.frameCount == _closedFrame) return;
            if (living != null) OpenTank(tank);
            else if (ready) OpenVat(waiting);
        }

        private static string VatPrompt(PrehistoricSpecies waiting, bool ready) =>
            waiting == null ? "Cuve de réanimation : il lui faut un fossile complet"
            : ready ? $"{KeyNames.Of(Key.E, "E")} : ranimer le fossile ({waiting.DisplayName})"
            : "Plus de place : élève d'abord un petit jusqu'à l'âge adulte";

        private string TankPrompt(int tank, PrehistoricSpecies living)
        {
            if (living == null) return "Bassin libre : il attend un petit";
            string hunger = Babies.Hungry(tank, Today) ? ", a faim" : string.Empty;
            return $"{KeyNames.Of(Key.E, "E")} : {living.DisplayName} ({AgeName(Babies.Stage(tank)).ToLowerInvariant()}{hunger})";
        }

        private static string AgeName(AgeStage stage) => stage == AgeStage.Baby ? "Bébé" : stage == AgeStage.Young ? "Jeune" : "Adulte";

        private static string Pronoun(PrehistoricSpecies s) => s.Feminine ? "Elle" : "Il";

        private void Lock(bool on)
        {
            if (_player != null) _player.Locked = on;
            if (on) _openedFrame = Time.frameCount;
            else _closedFrame = Time.frameCount;
            _prompt.gameObject.SetActive(false);
        }

        // ---------- Nourrir ----------

        /// <summary>Se penche sur un bassin. Public pour les essais.</summary>
        public void OpenTank(int tank)
        {
            _tank = tank;
            _view.sprite = _closeUps[tank];
            _window.SetActive(true);
            Lock(true);
            _selected = 0;
            _scroll = 0;
            _eating = false;
            _food.enabled = false;
            _messageTimer = 0f;
            _position = new Vector2(-60f, 80f);
            _target = PickWander();
            _pop = 0f;
            Refresh();
        }

        public void Close()
        {
            _window.SetActive(false);
            Lock(false);
        }

        /// <summary>Les prises du sac qu'on peut donner (pas les oeufs), par leur place dans le sac.</summary>
        private List<int> Meals()
        {
            IReadOnlyList<CaughtFish> bag = _progress.Bag.Fish;
            return Enumerable.Range(0, bag.Count).Where(i => !bag[i].IsEgg && bag[i].Species != null).ToList();
        }

        private void UpdateFeeding(float dt)
        {
            if (Time.frameCount != _openedFrame)
            {
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                if ((k != null && k.escapeKey.wasPressedThisFrame) || (g != null && g.buttonEast.wasPressedThisFrame))
                {
                    Close();
                    return;
                }

                if ((k != null && (k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)) || (g != null && g.dpad.left.wasPressedThisFrame)) Choose(_selected - 1);
                if ((k != null && (k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame)) || (g != null && g.dpad.right.wasPressedThisFrame)) Choose(_selected + 1);
                if ((k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame)) Give();
                Click();
            }

            Swimming(dt);
            if (_messageTimer <= 0f) return;
            _messageTimer -= dt;
            if (_messageTimer <= 0f) Refresh();
        }

        /// <summary>Souris : un clic choisit une prise, un second clic la donne.</summary>
        private void Click()
        {
            Mouse m = Mouse.current;
            if (m == null || !m.leftButton.wasPressedThisFrame) return;
            int slot = _slots.FindIndex(s => s.BagIndex >= 0 && RectTransformUtility.RectangleContainsScreenPoint(s.Frame.rectTransform, m.position.ReadValue()));
            if (slot < 0) return;
            if (_scroll + slot == _selected) Give();
            else Choose(_scroll + slot);
        }

        private void Choose(int index)
        {
            int count = Meals().Count;
            if (count == 0) return;
            _selected = (index + count) % count;
            _scroll = Mathf.Clamp(_scroll, Mathf.Max(0, _selected - SlotCount + 1), _selected);
            Refresh();
        }

        /// <summary>Donne la prise choisie. Public pour les essais.</summary>
        public void Give()
        {
            PrehistoricSpecies s = Species;
            if (_eating || s == null) return;
            if (Babies.Stage(_tank) == AgeStage.Adult)
            {
                Release(s);
                return;
            }

            List<int> meals = Meals();
            string it = Pronoun(s);
            string refusal = !Babies.Hungry(_tank, Today) ? $"{it} a déjà mangé aujourd'hui. Reviens demain !"
                : meals.Count == 0 ? "Ton sac est vide. Va pêcher quelque chose !" : null;
            if (refusal != null)
            {
                Say(refusal, Gold);
                return;
            }

            // Le repas est compté tout de suite ; à l'écran, le petit fonce d'abord sur le poisson qui tombe dans l'eau.
            CaughtFish meal = _progress.Bag.RemoveAt(meals[Mathf.Clamp(_selected, 0, meals.Count - 1)]);
            bool favorite = DietRules.Likes(s.Taste, meal.IsCritter, meal.SizeCm, meal.Species.Rarity);
            bool discovered = favorite && !Babies.KnowsTaste(s.Id);
            _shownStage = Babies.Stage(_tank);
            _eating = true;
            Babies.Feed(_tank, Today, favorite);
            AgeStage after = Babies.Stage(_tank);
            string taste = discovered ? $"{it} adore {DietRules.Text(s.Taste)} : ce repas compte double !"
                : favorite ? "Son plat préféré ! Ce repas compte double."
                : $"{it} mange, sans plus. Ce n'est pas son plat préféré.";
            if (after == _shownStage)
            {
                _afterMeal = taste;
            }
            else if (after == AgeStage.Young)
            {
                _afterMeal = $"{it} a grandi ! Regarde comme {it.ToLowerInvariant()} a changé.";
            }
            else
            {
                int reward = Nursery.AdultReward(s.SizeRangeCm.y);
                _progress.Wallet.Add(reward);
                _afterMeal = $"{it} est adulte ! Le laboratoire t'offre {reward} pièces.";
            }

            _food.enabled = true;
            _food.sprite = meal.Species.MiniSprite;
            _foodAt = new Vector2(_position.x + (_position.x > 0f ? -420f : 420f), SurfaceY);
            _selected = Mathf.Clamp(_selected, 0, Mathf.Max(0, meals.Count - 2));
            _scroll = Mathf.Clamp(_scroll, 0, _selected);
            _messageTimer = 0f;
            Refresh();
        }

        /// <summary>Relâche l'adulte, et le suit jusque dans son milieu naturel.</summary>
        private void Release(PrehistoricSpecies s)
        {
            if (!Babies.Release(_tank)) return;
            Close();
            if (_observation != null) _observation.OpenRelease(s);
        }

        private void EndMeal()
        {
            _eating = false;
            _food.enabled = false;
            _pop = 0.5f;
            _target = PickWander();
            Say(_afterMeal, Green);
            Refresh();
        }

        private void Swimming(float dt)
        {
            PrehistoricSpecies s = Species;
            if (s == null) return;
            Sprite sprite = s.AtAge(_eating ? _shownStage : Babies.Stage(_tank));
            Vector2 size = sprite.rect.size * 2f;
            float speed = 90f;
            if (_eating)
            {
                _foodAt.y = Mathf.Max(60f, _foodAt.y - 170f * dt);
                _food.rectTransform.anchoredPosition = _foodAt;
                _food.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime * 5f) * 20f);
                float side = Mathf.Sign(_foodAt.x - _position.x);
                _target = _foodAt - new Vector2(side * size.x * 0.4f, 0f);
                speed = 420f;
                if (Vector2.Distance(_position, _target) < 14f)
                {
                    EndMeal();
                    return;
                }
            }
            else if (Vector2.Distance(_position, _target) < 8f)
            {
                _target = PickWander();
            }

            Vector2 to = _target - _position;
            _position += Vector2.ClampMagnitude(to, speed * dt);
            if (Mathf.Abs(to.x) > 10f) _facing = Mathf.Sign(to.x);

            _pop = Mathf.Max(0f, _pop - dt);
            float grow = 1f + Mathf.Sin(_pop / 0.5f * Mathf.PI) * 0.14f;
            _baby.sprite = sprite;
            RectTransform rect = _baby.rectTransform;
            rect.sizeDelta = size;
            rect.anchoredPosition = _position + new Vector2(0f, Mathf.Sin(Time.unscaledTime * 2f) * 6f);
            rect.localScale = new Vector3(_facing * grow, grow, 1f);
            _baby.Phase = Time.unscaledTime * (_eating ? 16f : 7f);
            _baby.Amplitude = size.y > size.x ? 0f : _eating ? 3f : 1.5f;   // vues de dessus : elles ne battent pas de la queue
            _baby.Refresh();
        }

        private Vector2 PickWander()
        {
            PrehistoricSpecies s = Species;
            Vector2 half = s != null ? s.AtAge(Babies.Stage(_tank)).rect.size : Vector2.zero;   // demi-taille à l'écran (dessin doublé)
            float x = Mathf.Max(0f, Swim.width * 0.5f - half.x), y = Mathf.Max(0f, Swim.height * 0.5f - half.y);
            return Swim.center + new Vector2(Random.Range(-x, x), Random.Range(-y, y));
        }

        private void Say(string text, Color color)
        {
            _taste.text = text;
            _taste.color = color;
            _messageTimer = 5f;
        }

        private void Refresh()
        {
            PrehistoricSpecies s = Species;
            if (s == null) return;
            AgeStage stage = _eating ? _shownStage : Babies.Stage(_tank);
            bool adult = stage == AgeStage.Adult, hungry = Babies.Hungry(_tank, Today), knows = Babies.KnowsTaste(s.Id) && !_eating;
            int inStage = adult ? Nursery.MealsPerStage : Mathf.Min(Nursery.MealsPerStage, Babies.Meals(_tank) - (int)stage * Nursery.MealsPerStage);
            _name.text = s.DisplayName;
            _meals.text = adult ? "Adulte" : $"{AgeName(stage)}   •   {inStage} / {Nursery.MealsPerStage} repas";
            for (int i = 0; i < _gems.Length; i++) _gems[i].color = i < inStage ? Gold : new Color(0.30f, 0.36f, 0.42f);
            for (int i = 0; i < 3; i++)
            {
                _ages[i].sprite = s.AtAge((AgeStage)i);
                _ages[i].color = i <= (int)stage ? Color.white : new Color(0.16f, 0.22f, 0.28f, 0.9f);
                _ageNames[i].color = i == (int)stage ? Gold : Dim;
            }

            _ask.text = adult ? "Mission réussie" : hungry || _eating ? "Que lui donner ?" : "Le ventre plein";
            if (_messageTimer <= 0f)
            {
                _taste.text = adult ? $"{Pronoun(s)} est {SpeciesGrammar.Agree("prêt", s.Feminine)} à retrouver la vie sauvage. Tu pourras l'observer à la longue-vue."
                    : knows ? $"{Pronoun(s)} adore {DietRules.Text(s.Taste)}." : "Plat préféré : à découvrir";
                _taste.color = knows || adult ? Green : Soft;
            }

            List<int> bag = Meals();
            for (int i = 0; i < _slots.Count; i++) RefreshSlot(_slots[i], _scroll + i, bag);
            _help.text = adult ? "Espace : relâcher   •   Échap : partir" : bag.Count > 0 && hungry ? "Gauche / Droite : choisir   •   Espace : nourrir   •   Échap : partir" : "Échap : partir";
        }

        private void RefreshSlot(Slot slot, int at, List<int> bag)
        {
            slot.BagIndex = at < bag.Count ? bag[at] : -1;
            bool full = slot.BagIndex >= 0, on = full && at == _selected;
            slot.Frame.sprite = on && _cell != null ? _cell : _skin.Slot;
            slot.Frame.color = on ? Gold : Color.white;
            slot.Icon.enabled = full;
            slot.Name.color = on ? DarkInk : full ? Soft : Dim;
            slot.Name.text = "Vide";
            slot.Tag.text = string.Empty;
            if (!full) return;

            CaughtFish fish = _progress.Bag.Fish[slot.BagIndex];
            slot.Icon.sprite = fish.Species.MiniSprite;
            slot.Name.text = $"{fish.Species.CommonName}, {fish.SizeCm:0} cm";
            // Pour ne pas donner par erreur une espèce qui manque encore à l'aquarium.
            if (fish.IsFish && !_progress.Aquarium.Contains(fish.SpeciesId)) slot.Tag.text = "Manque à l'aquarium";
            slot.Tag.color = on ? new Color(0.62f, 0.16f, 0.10f) : new Color(1f, 0.66f, 0.42f);
        }

        // ---------- Ranimer ----------

        /// <summary>Lance la réanimation d'un fossile complet. Public pour les essais.</summary>
        public void OpenVat(PrehistoricSpecies species)
        {
            _reviving = species;
            _vatTimer = 0f;
            _born = false;
            _vatWindow.SetActive(true);
            Lock(true);
            Vector2 whole = species.Imprint.rect.size;
            float fit = Mathf.Min(280f / whole.x, 260f / whole.y);
            for (int i = 0; i < _pieces.Count; i++)
            {
                bool on = i < species.Pieces.Count;
                _pieces[i].enabled = on;
                if (!on) continue;
                _pieces[i].sprite = species.Pieces[i];
                _pieces[i].rectTransform.sizeDelta = whole * fit;
            }

            _newborn.enabled = false;
            _flash.color = Color.clear;
            _vatHelp.text = string.Empty;
        }

        private void UpdateRevival(float dt)
        {
            const float boil = 1.6f, crack = 3.2f, birth = 4.6f;
            _vatTimer += dt;
            float t = _vatTimer, heat = Mathf.Clamp01((t - boil) / (birth - boil)), shake = _born ? 0f : heat * 7f;
            _vatRect.anchoredPosition = new Vector2(Mathf.Sin(t * 61f), Mathf.Cos(t * 47f)) * shake + new Vector2(0f, 30f);
            foreach (Image piece in _pieces)
            {
                piece.rectTransform.anchoredPosition = new Vector2(0f, -24f + Mathf.Sin(t * 1.8f) * 8f);
                piece.color = Color.Lerp(Color.white, new Color(1f, 0.92f, 0.62f), heat);
            }

            for (int i = 0; i < _bubbles.Count; i++)
            {
                float rise = Mathf.Repeat(i * 0.37f + t * (_born ? 0.2f : 0.25f + heat * 0.5f), 1f);
                _bubbles[i].rectTransform.anchoredPosition = new Vector2(Mathf.Sin(i * 2.4f + t * 2f) * 10f + (i % 7 - 3) * 44f, -150f + rise * 290f);
            }

            if (!_born)
            {
                _vatText.text = t < boil ? "Le fossile descend dans la cuve..." : t < crack ? "Le liquide se met à bouillonner !" : "La pierre se fend...";
                _flash.color = new Color(1f, 0.97f, 0.86f, Mathf.Clamp01((t - birth + 0.35f) / 0.35f));
                if (t >= birth) Birth();
                return;
            }

            float since = t - birth, appear = Mathf.Clamp01(since / 0.5f);
            _flash.color = new Color(1f, 0.97f, 0.86f, 1f - Mathf.Clamp01(since / 0.9f));
            _newborn.rectTransform.localScale = Vector3.one * (appear * (1f + Mathf.Sin(appear * Mathf.PI) * 0.25f));
            _newborn.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * 1.4f) * 8f, -24f + Mathf.Sin(t * 2.3f) * 9f);
            bool leave = InteractInput.PressedThisFrame() || PauseInput.ConfirmPressedThisFrame() || PauseInput.BackPressedThisFrame() || PauseInput.TogglePressedThisFrame();
            if (since > 0.8f && leave) CloseVat();
        }

        private void Birth()
        {
            _born = true;
            _progress.Fossils.Revive(_reviving.Id, _reviving.Pieces.Count);
            Babies.Welcome(_reviving.Id);
            foreach (Image piece in _pieces) piece.enabled = false;
            Sprite baby = _reviving.AtAge(AgeStage.Baby);
            _newborn.enabled = true;
            _newborn.sprite = baby;
            _newborn.rectTransform.sizeDelta = baby.rect.size * Mathf.Min(2f, 330f / baby.rect.width);
            string gone = SpeciesGrammar.Agree("disparu", _reviving.Feminine);
            _vatText.text = $"Un bébé ! {_reviving.DisplayName}, {gone} depuis des millions d'années, ouvre les yeux.";
            _vatHelp.text = "Espace : l'installer dans son bassin";
        }

        public void CloseVat()
        {
            _vatWindow.SetActive(false);
            Lock(false);
        }

        // ---------- Construction ----------

        private static Image Picture(RectTransform parent, string name, Vector2 position, Vector2 size)
        {
            Image image = UiFactory.Plain(parent, name, Color.white);
            image.preserveAspect = true;
            image.raycastTarget = false;
            UiFactory.Center(image.rectTransform, position, size);
            return image;
        }

        private static Text Write(RectTransform parent, string text, int size, Color color, Vector2 position, Vector2 box, bool fit = false)
        {
            Text label = UiFactory.Label(parent, "Texte", size, TextAnchor.MiddleCenter, color);
            label.text = text;
            UiFactory.Center(label.rectTransform, position, box);
            if (!fit) return label;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 10;
            label.resizeTextMaxSize = label.fontSize;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            return label;
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Interface de la nurserie", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 15;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            _prompt = Write(root, string.Empty, 30, new Color(1f, 0.92f, 0.60f), new Vector2(0f, -395f), new Vector2(1400f, 50f));
            _prompt.gameObject.SetActive(false);
            BuildTank(root);
            BuildVat(root);
        }

        private RectTransform Window(RectTransform root, string name, Color color)
        {
            Image back = UiFactory.Plain(root, name, color);
            UiFactory.Stretch(back.rectTransform);
            back.raycastTarget = true;
            back.gameObject.SetActive(false);
            return back.rectTransform;
        }

        private void BuildTank(RectTransform root)
        {
            RectTransform w = Window(root, "Bassin", Color.black);
            _window = w.gameObject;
            _view = Picture(w, "Gros plan", Vector2.zero, new Vector2(1920f, 1080f));
            _food = Picture(w, "Repas", Vector2.zero, new Vector2(120f, 60f));
            var babyObject = new GameObject("Petit", typeof(RectTransform), typeof(WigglingImage));
            babyObject.transform.SetParent(w, false);
            _baby = babyObject.GetComponent<WigglingImage>();
            _baby.raycastTarget = false;

            RectTransform left = UiFactory.Sliced(w, "Fiche", _skin.Panel, Color.white).rectTransform;
            UiFactory.Center(left, new Vector2(-500f, -408f), new Vector2(760f, 190f));
            _name = Write(left, string.Empty, 36, Gold, new Vector2(-195f, 52f), new Vector2(330f, 46f), true);
            _meals = Write(left, string.Empty, 26, Soft, new Vector2(-195f, 10f), new Vector2(340f, 32f));
            for (int i = 0; i < _gems.Length; i++)
            {
                _gems[i] = Picture(left, "Repas pris", new Vector2(-255f + i * 60f, -42f), new Vector2(38f, 38f));
                _gems[i].sprite = _skin.Gem;
            }

            float[] x = { 20f, 130f, 270f }, size = { 76f, 110f, 150f };
            for (int i = 0; i < 3; i++)
            {
                string age = AgeName((AgeStage)i);
                _ages[i] = Picture(left, age, new Vector2(x[i], 16f), new Vector2(size[i], 88f));
                _ageNames[i] = Write(left, age, 24, Dim, new Vector2(x[i], -52f), new Vector2(130f, 30f));
            }

            RectTransform right = UiFactory.Sliced(w, "Repas possibles", _skin.Panel, Color.white).rectTransform;
            UiFactory.Center(right, new Vector2(395f, -408f), new Vector2(990f, 190f));
            _ask = Write(right, string.Empty, 28, Gold, new Vector2(-340f, 64f), new Vector2(260f, 34f));
            _taste = Write(right, string.Empty, 24, Soft, new Vector2(130f, 64f), new Vector2(660f, 32f), true);
            for (int i = 0; i < SlotCount; i++)
            {
                var slot = new Slot { Frame = UiFactory.Sliced(right, "Case", _skin.Slot, Color.white) };
                RectTransform rect = slot.Frame.rectTransform;
                UiFactory.Center(rect, new Vector2(-372f + i * 186f, -16f), new Vector2(178f, 116f));
                slot.Icon = Picture(rect, "Prise", new Vector2(0f, 4f), new Vector2(116f, 48f));
                slot.Name = Write(rect, string.Empty, 19, Soft, new Vector2(0f, -38f), new Vector2(160f, 24f), true);
                slot.Tag = Write(rect, string.Empty, 16, Gold, new Vector2(0f, 40f), new Vector2(160f, 20f), true);
                _slots.Add(slot);
            }

            _help = Write(w, string.Empty, 26, Color.white, new Vector2(0f, -521f), new Vector2(1500f, 34f));
        }

        private void BuildVat(RectTransform root)
        {
            RectTransform w = Window(root, "Réanimation", new Color(0.05f, 0.10f, 0.13f));
            _vatWindow = w.gameObject;
            Image glow = Picture(w, "Lueur", new Vector2(0f, 40f), new Vector2(1300f, 1000f));
            glow.sprite = _skin.Glow;
            glow.preserveAspect = false;
            glow.color = new Color(1f, 0.62f, 0.26f, 0.35f);

            // La cuve, à 5,5 unités par pixel.
            Image vat = Picture(w, "Cuve", Vector2.zero, new Vector2(96f, 152f) * 5.5f);
            vat.sprite = _vat;
            _vatRect = vat.rectTransform;
            for (int i = 0; i < 14; i++)
            {
                Image bubble = Picture(_vatRect, "Bulle", Vector2.zero, Vector2.one * (12f + i % 3 * 6f));
                bubble.color = new Color(1f, 0.96f, 0.80f, 0.8f);
                bubble.sprite = _skin.Gem;
                _bubbles.Add(bubble);
            }

            for (int i = 0; i < 3; i++) _pieces.Add(Picture(_vatRect, "Morceau", Vector2.zero, Vector2.one));
            _newborn = Picture(_vatRect, "Nouveau-né", Vector2.zero, Vector2.one);
            UiFactory.TitlePlaque(w, _skin, "Réanimation", 36, new Vector2(0f, 496f), new Vector2(460f, 68f), out _);
            RectTransform panel = UiFactory.Sliced(w, "Récit", _skin.Panel, Color.white).rectTransform;
            UiFactory.Center(panel, new Vector2(0f, -464f), new Vector2(1300f, 120f));
            _vatText = Write(panel, string.Empty, 30, Color.white, new Vector2(0f, 14f), new Vector2(1220f, 44f), true);
            _vatHelp = Write(panel, string.Empty, 22, Soft, new Vector2(0f, -30f), new Vector2(1220f, 28f));
            _flash = UiFactory.Plain(w, "Éclair", Color.clear);
            UiFactory.Stretch(_flash.rectTransform);
            _flash.raycastTarget = false;
        }
    }
}
