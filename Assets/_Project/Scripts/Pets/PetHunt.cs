using System.Collections;
using System.Collections.Generic;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Save;
using FishAndChill.Sound;
using FishAndChill.Story;
using FishAndChill.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.Pets
{
    /// <summary>
    /// La chasse aux trois animaux en fuite (<see cref="IslandVisit"/>) : tient les trois cachettes (<see cref="Hideout"/>), la
    /// file des animaux retrouvés (<see cref="Trail"/>) et les petits mots qui sautent au-dessus d'eux. E passe par
    /// l'inventaire (<see cref="PlayerCanAct"/> / <see cref="Act"/>), comme pour creuser ou caresser son animal.
    /// </summary>
    public sealed class PetHunt : MonoBehaviour
    {
        private const float PopSeconds = 1.3f;

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private DialogueBox _dialogue;
        [SerializeField] private UiSkin _skin;

        [Header("Le chat")]
        [SerializeField, Tooltip("Les deux bouts de la promenade du tonneau.")] private Vector2 _barrelFrom;
        [SerializeField] private Vector2 _barrelTo;
        [SerializeField] private Sprite[] _barrelWalk = new Sprite[0];
        [SerializeField] private Sprite[] _barrelStill = new Sprite[0];
        [SerializeField] private Sprite _barrelEmpty;

        [Header("La poule")]
        [SerializeField, Tooltip("Le pied de la girouette, sur le toit.")] private Vector2 _roof;
        [SerializeField, Tooltip("Devant la chaumière.")] private Vector2 _yard;
        [SerializeField] private Sprite _mast;
        [SerializeField] private Sprite _arrow;
        [SerializeField] private Sprite _egg;
        [SerializeField] private Sprite _worm;

        [Header("La tortue")]
        [SerializeField] private Vector2 _rockHome;
        [SerializeField, Tooltip("Jusqu'où le rocher peut avancer, vers la droite.")] private float _rockMaxX;
        [SerializeField] private Sprite _rock;

        [SerializeField] private Sprite _heart;
        [SerializeField, Tooltip("La carte volée par la poule, vue de loin.")] private Sprite _card;

        private sealed class PopText
        {
            public Text Label;
            public Vector2 At;
            public float Time;
        }

        private readonly List<Hideout> _hideouts = new List<Hideout>();
        private readonly List<PopText> _pops = new List<PopText>();
        private RectTransform _canvas;
        private SoundDirector _sound;
        private bool _acting;

        public static PetHunt Instance { get; private set; }

        /// <summary>Les animaux retrouvés, derrière le pêcheur.</summary>
        public RunawayTrail Trail { get; } = new RunawayTrail();

        /// <summary>La poule tient encore la carte volée (faux dès que la vendeuse la lui prend).</summary>
        public bool CardInBeak { get; set; } = true;

        public PetDefinition Hen => _progress.PetCatalog.Find(IslandVisit.Fugitives[1]);

        public Sprite EmptyBarrel => _barrelEmpty;

        private void Awake() => Instance = this;

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            PetCatalog catalog = _progress != null ? _progress.PetCatalog : null;
            if (_player == null || catalog == null || _dialogue == null || _barrelWalk.Length == 0 || _barrelStill.Length == 0)
            {
                enabled = false;
                return;
            }

            _progress.EnsureCreated();
            _sound = FindAnyObjectByType<SoundDirector>();
            BuildCanvas();
            _hideouts.Add(new BarrelCat(this, catalog.Find(IslandVisit.Fugitives[0]), _barrelFrom, _barrelTo, _barrelWalk, _barrelStill));
            _hideouts.Add(new WeathervaneHen(this, catalog.Find(IslandVisit.Fugitives[1]), _roof, _yard, _mast, _arrow, _egg, _worm));
            _hideouts.Add(new RockTurtle(this, catalog.Find(IslandVisit.Fugitives[2]), _rockHome, _rockMaxX, _rock));
        }

        private void Update()
        {
            // Une partie où l'on a déjà un animal n'a pas besoin de cette quête : l'animalerie reste ouverte.
            if (SaveManager.InGame && !IslandVisit.PetShopOpen && _progress.Pets.Owned.Count > 0) IslandVisit.MarkPetShopOpen();

            Vector2 player = _player.transform.position;
            foreach (Hideout hideout in _hideouts)
            {
                bool found = IslandVisit.Found(hideout.Pet.Id);
                hideout.Tick(IslandVisit.Hunting && !found, player, _player.Facing, Time.deltaTime);
                // Partie rechargée : ceux qu'on avait déjà retrouvés suivent toujours.
                if (IslandVisit.Hunting && found && !_acting && !Trail.Has(hideout.Pet))
                {
                    Trail.Add(hideout.Pet, Make(hideout.Pet.DisplayName, hideout.Pet.Down[0], player + Vector2.left * 0.8f, 10));
                }
            }

            if (IslandVisit.Hunting && Trail.Has(Hen)) Trail.Carry(Hen, CardInBeak && !IslandVisit.CardShopOpen ? _card : null);
            Trail.Tick(player, Time.deltaTime);
            UpdatePops();
        }

        private void LateUpdate()
        {
            if (_acting) _player.Locked = true;
        }

        // ---------- La touche E ----------

        private Hideout Near(out string prompt)
        {
            prompt = null;
            if (_acting || !enabled || !IslandVisit.Hunting || World.InteriorBuilding.Occupied != null) return null;
            foreach (Hideout hideout in _hideouts)
            {
                if (IslandVisit.Found(hideout.Pet.Id)) continue;
                prompt = hideout.Prompt(_player.transform.position);
                if (prompt != null) return hideout;
            }

            return null;
        }

        /// <summary>Le personnage de la visite de l'île à qui l'on peut parler ici (null : aucun).</summary>
        private static IStoryTalker Talker()
        {
            if (PetSeller.Instance != null && PetSeller.Instance.CanTalk) return PetSeller.Instance;
            if (CardSeller.Instance != null && CardSeller.Instance.CanTalk) return CardSeller.Instance;
            return CrazyMachine.Instance != null && CrazyMachine.Instance.CanTalk ? CrazyMachine.Instance : null;
        }

        public bool PlayerCanAct => !_acting && (Talker() != null || Near(out _) != null);

        public string Prompt
        {
            get
            {
                IStoryTalker talker = Talker();
                if (talker != null) return talker.Prompt;
                Near(out string prompt);
                return prompt;
            }
        }

        public void Act()
        {
            IStoryTalker talker = Talker();
            if (talker != null)
            {
                talker.Talk();
                return;
            }

            Hideout hideout = Near(out _);
            if (hideout != null) StartCoroutine(Discover(hideout));
        }

        private IEnumerator Discover(Hideout hideout)
        {
            _acting = true;
            yield return hideout.Act(_player.transform.position);
            _acting = false;
            _player.Locked = false;
        }

        // ---------- Pour les cachettes ----------

        public SpriteRenderer Make(string objectName, Sprite sprite, Vector2 at, int order)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(transform, false);
            go.transform.position = at;
            var made = go.AddComponent<SpriteRenderer>();
            made.sprite = sprite;
            made.sortingOrder = order;
            made.spriteSortPoint = SpriteSortPoint.Pivot;
            return made;
        }

        /// <summary>La petite carte saute de l'un à l'autre.</summary>
        public IEnumerator Toss(Vector2 from, Vector2 to)
        {
            Play(SoundId.CardFlip);
            SpriteRenderer card = Make("Carte", _card, from, 100);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.6f)
            {
                card.transform.position = Vector2.Lerp(from, to, t) + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * 0.6f);
                yield return null;
            }

            Destroy(card.gameObject);
        }

        public void Face(Vector2 direction) => _player.Teleport(_player.transform.position, direction);

        public void Play(SoundId id)
        {
            if (_sound != null) _sound.Play(id);
        }

        /// <summary>Des pensées du pêcheur, l'une après l'autre.</summary>
        public IEnumerator Think(params string[] lines)
        {
            _dialogue.OpenScene(new string[lines.Length], new Sprite[lines.Length], lines);
            while (_dialogue.IsOpen) yield return null;
        }

        /// <summary>Trouvé : l'animal saute de joie, un coeur au-dessus de lui, puis il rejoint la file.</summary>
        public IEnumerator Rejoice(PetDefinition pet, SpriteRenderer body, string thought)
        {
            Vector2 at = body.transform.position;
            Play(SoundId.Catch);
            SpriteRenderer heart = Make("Coeur", _heart, at + new Vector2(0f, 1.1f), 100);
            body.flipX = false;
            for (float t = 0f; t < 1.3f; t += Time.deltaTime)
            {
                body.sprite = pet.Idle[(int)(t * 3f) % 2];
                body.transform.position = at + PetMath.ReactionOffset(pet.Kind, Mathf.Min(t, PetMath.ReactionSeconds), out _);
                heart.transform.position = at + new Vector2(0f, 1.1f + Mathf.Sin(t * 4f) * 0.08f);
                yield return null;
            }

            Destroy(heart.gameObject);
            body.transform.position = at;
            IslandVisit.MarkFound(pet.Id);
            Trail.Add(pet, body);
            yield return Think(IslandVisit.AllFound
                ? new[] { thought, "(Les trois sont là ! La vendeuse attend devant l'animalerie, dans la rue du port.)" }
                : new[] { thought });
        }

        // ---------- Les petits mots ----------

        /// <summary>Un mot qui monte et s'efface, à cet endroit de l'île.</summary>
        public void Pop(string text, Vector2 at)
        {
            PopText pop = _pops.Find(p => p.Time >= PopSeconds);
            if (pop == null)
            {
                Text label = UiFactory.Label(_canvas, "Mot", 40, TextAnchor.MiddleCenter, Color.white);
                UiFactory.Bold(label);
                UiFactory.Center(label.rectTransform, Vector2.zero, new Vector2(600f, 60f));
                _pops.Add(pop = new PopText { Label = label });
            }

            pop.Label.text = text;
            pop.At = at;
            pop.Time = 0f;
        }

        public void Sweat(Vector2 at) => Pop("...pff... pff...", at + new Vector2(0f, 1.5f));

        private void UpdatePops()
        {
            Camera view = Camera.main;
            foreach (PopText pop in _pops)
            {
                pop.Time += Time.deltaTime;
                bool on = pop.Time < PopSeconds && view != null;
                pop.Label.enabled = on;
                if (!on) continue;
                Vector2 spot = view.WorldToViewportPoint(pop.At + Vector2.up * (pop.Time * 0.35f));
                if (spot.y > 0.9f && spot.y < 1.15f) spot.y = 0.9f;   // juste au-dessus de l'écran : on le lit quand même
                Vector2 size = _canvas.rect.size;
                pop.Label.rectTransform.anchoredPosition = new Vector2((spot.x - 0.5f) * size.x, (spot.y - 0.5f) * size.y);
                pop.Label.color = new Color(1f, 0.95f, 0.72f, Mathf.Clamp01((PopSeconds - pop.Time) * 3f));
            }
        }

        private void BuildCanvas()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Mots des animaux", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 8;   // sous l'interface
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _canvas = canvasObject.GetComponent<RectTransform>();
        }
    }
}
