using FishAndChill.Collection;
using FishAndChill.Fishing;
using FishAndChill.Player;
using FishAndChill.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.World
{
    /// <summary>
    /// La chasse aux lucioles, tant que la lanterne achetée au marchand n'est pas pleine (<see cref="FireflyLantern"/>) :
    /// la nuit, tout près d'une luciole qui brille, Espace l'attrape. Les lucioles sont celles d'<see cref="AmbientLife"/>.
    /// </summary>
    public sealed class FireflyHunt : MonoBehaviour
    {
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private FishingController _fishing;
        [SerializeField] private UiSkin _skin;
        [SerializeField, Tooltip("La lanterne vide, pour la vitrine du marchand.")] private Sprite _empty;
        [SerializeField, Tooltip("La lanterne pleine, pour le journal de quêtes et la vitrine.")] private Sprite _full;

        private AmbientLife[] _lives = new AmbientLife[0];
        private Text _prompt;
        private string _news;
        private float _newsTimer;

        /// <summary>La chasse de la scène (pour les dessins de la lanterne).</summary>
        public static FireflyHunt Instance { get; private set; }

        public Sprite Empty => _empty;
        public Sprite Full => _full;

        private bool Ready => _progress != null && _progress.Lantern.Hunting && _player != null && !_player.Locked && !InteriorBuilding.Sheltered
            && _fishing != null && _fishing.State == FishingState.Idle;

        private void Awake() => Instance = this;

        private void Start()
        {
            _lives = FindObjectsByType<AmbientLife>();
            BuildPrompt();
            if (_fishing != null) _fishing.BeforeCast += TryCatch;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (_fishing != null) _fishing.BeforeCast -= TryCatch;
        }

        private void Update()
        {
            bool scaring = _progress != null && _progress.Lantern.Hunting && _player != null && _player.IsMoving;
            foreach (AmbientLife life in _lives)
            {
                if (life != null) life.Hunted = scaring;
            }

            if (_newsTimer > 0f) _newsTimer -= Time.deltaTime;
            string text = _newsTimer > 0f ? _news : null;
            if (Ready && Nearest(out AmbientLife _, out int _, out bool shining))
            {
                text = shining ? "Espace : attraper la luciole" : "Attends qu'elle brille…";
            }

            bool show = !string.IsNullOrEmpty(text) && (_player == null || !_player.Locked);
            if (_prompt.gameObject.activeSelf != show) _prompt.gameObject.SetActive(show);
            if (show && _prompt.text != text) _prompt.text = text;
        }

        /// <summary>La luciole la plus proche, si elle est à portée de main.</summary>
        private bool Nearest(out AmbientLife life, out int index, out bool shining)
        {
            life = null;
            index = -1;
            shining = false;
            float best = FireflyRules.CatchRadius;
            foreach (AmbientLife candidate in _lives)
            {
                if (candidate == null) continue;
                int found = candidate.NearestFirefly(_player.transform.position, out float distance, out float glow);
                if (found < 0 || distance > best) continue;
                best = distance;
                life = candidate;
                index = found;
                shining = FireflyRules.CanCatch(distance, glow);
            }

            return life != null;
        }

        /// <summary>Appelé par la pêche quand on appuie sur l'action : vrai si l'appui visait une luciole (pas de lancer).</summary>
        public bool TryCatch()
        {
            if (!Ready || !Nearest(out AmbientLife life, out int index, out bool shining)) return false;
            if (!shining) return true;
            life.TakeFirefly(index);
            FireflyLantern lantern = _progress.Lantern;
            lantern.Catch();
            _news = lantern.Lit ? "Ta lanterne s'allume ! Elle t'éclairera toutes les nuits."
                : $"Une luciole dans ta lanterne !   {lantern.Fireflies} / {FireflyLantern.Needed}";
            _newsTimer = lantern.Lit ? 6f : 2.5f;
            return true;
        }

        private void BuildPrompt()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Interface des lucioles", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9;   // sous les fenêtres et la carte de prise
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _prompt = UiFactory.Label(canvasObject.GetComponent<RectTransform>(), "Invite lucioles", 32, TextAnchor.MiddleCenter, new Color(0.94f, 1f, 0.66f));
            UiFactory.Bold(_prompt);
            UiFactory.Place(_prompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(1100f, 50f));
            _prompt.gameObject.SetActive(false);
        }
    }
}
