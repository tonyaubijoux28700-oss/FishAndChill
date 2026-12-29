using System;
using System.Collections;
using System.Collections.Generic;
using FishAndChill.Pets;
using FishAndChill.Player;
using FishAndChill.Sound;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.Story
{
    /// <summary>
    /// Le jeu du panier à l'écran (<see cref="BasketGame"/>), dans la vraie boutique : le pêcheur court devant le comptoir, le panier
    /// sur la tête, une ombre au sol montre où ça tombe, une capsule ratée rebondit sur la casserole de la couturière. En haut :
    /// les capsules rattrapées et les casseroles qui restent. Gauche / Droite pour courir, Échap pour arrêter.
    /// </summary>
    public sealed class CapsuleRush : MonoBehaviour
    {
        public const float CapsuleSize = 0.62f;

        /// <summary>La ligne où l'on court, entre le comptoir et les mannequins (relatif au coin de la pièce).</summary>
        public const float Lane = 2.85f;

        private const float BasketFoot = 1.31f;                 // le fond du panier, au-dessus de la tête
        private const float BasketTop = BasketFoot + 0.62f;     // là où une capsule y tombe
        private const float WalkSpeed = 4f;

        private static readonly Color Gold = new Color(1.00f, 0.84f, 0.42f);

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private ClothesShopBuilding _shop;
        [SerializeField] private PetHunt _words;
        [SerializeField, Tooltip("Une capsule de chaque couleur.")] private Sprite[] _capsules = new Sprite[0];
        [SerializeField] private Sprite _basket;
        [SerializeField] private Sprite _sock;
        [SerializeField] private Sprite _button;
        [SerializeField] private Sprite _pan;
        [SerializeField] private Sprite _shadow;
        [SerializeField] private Sprite _smoke;

        private sealed class Body
        {
            public SpriteRenderer Thing;
            public SpriteRenderer Shadow;
        }

        private readonly Dictionary<BasketGame.Drop, Body> _bodies = new Dictionary<BasketGame.Drop, Body>();
        private readonly SpriteRenderer[] _load = new SpriteRenderer[3];
        private readonly Image[] _pans = new Image[BasketGame.MaxMissed];
        private GameObject _hud;
        private Text _count;
        private SpriteRenderer _held;
        private SpriteRenderer _stuck;
        private float _wobble;

        public TossedThings Things { get; private set; }

        public Sprite Basket => _basket;
        public Sprite Pan => _pan;

        /// <summary>La partie en cours (null : aucune).</summary>
        public BasketGame Game { get; private set; }

        /// <summary>Le joueur a arrêté avant la fin.</summary>
        public bool Quit { get; private set; }

        /// <summary>À la place du clavier : le sens de la course, selon la partie (tests).</summary>
        public Func<BasketGame, float, float> Pilot { get; set; }

        private void Awake() => Things = new TossedThings(transform, _smoke);

        private void Update() => Things.Tick(Time.deltaTime);

        public Sprite CapsuleOf(int color) => _capsules[color % _capsules.Length];

        /// <summary>D'où sortent les capsules : le haut de la machine.</summary>
        public Vector2 Mouth => _shop.MachineSpot + new Vector2(0f, 2.85f);

        /// <summary>Montre ou range le panier au-dessus de la tête du pêcheur.</summary>
        public void Hold(bool on)
        {
            if (_held == null)
            {
                // Les capsules dépassent de derrière le bord du panier.
                for (int i = 0; i < _load.Length; i++) _load[i] = Part($"Capsule du panier {i}", CapsuleOf(new[] { 1, 3, 0 }[i]), 39);
                _held = Part("Panier", _basket, 40);
                _stuck = Part("Chaussette sur la tête", _sock, 41);
            }

            _held.enabled = on;
            _stuck.enabled = false;
            foreach (SpriteRenderer load in _load) load.enabled = false;
            Carry(false);
        }

        private SpriteRenderer Part(string objectName, Sprite sprite, int order)
        {
            SpriteRenderer part = _words.Make(objectName, sprite, Vector2.zero, order);
            part.spriteSortPoint = SpriteSortPoint.Center;
            return part;
        }

        private void LateUpdate()
        {
            if (_held != null && _held.enabled) Carry(_player.IsMoving);
        }

        private void Carry(bool running)
        {
            _wobble += Time.deltaTime * 22f;
            Vector2 at = (Vector2)_player.transform.position + new Vector2(0f, BasketFoot + _basket.bounds.extents.y + (running ? Mathf.Sin(_wobble) * 0.05f : 0f));
            _held.transform.position = at;
            int full = Game != null ? Mathf.Min(_load.Length, Game.Caught) : 0;
            for (int i = 0; i < _load.Length; i++)
            {
                _load[i].enabled = _held.enabled && i < full;
                _load[i].transform.position = at + new Vector2((i - 1) * 0.32f, i == 1 ? 0.42f : 0.34f);
                _load[i].transform.localScale = Vector3.one * 0.5f;
            }

            _stuck.transform.position = (Vector2)_player.transform.position + new Vector2(0f, 1.15f);
        }

        /// <summary>Le joueur pose le panier (Échap ; public pour les tests).</summary>
        public void Stop() => Quit = true;

        /// <summary>Une partie, jusqu'à la victoire, trois ratées ou Échap ; <paramref name="bonked"/> : une capsule a sonné la casserole.</summary>
        public IEnumerator Play(Vector2 pan, Action bonked)
        {
            Quit = false;
            Game = new BasketGame(_player.transform.position.x - _shop.InteriorOrigin.x, new System.Random());
            if (_hud == null) BuildHud();
            _hud.SetActive(true);
            Refresh();
            Hold(true);
            float room = _shop.InteriorOrigin.x, lane = _shop.InteriorOrigin.y + Lane;
            while (!Game.Won && !Game.Lost)
            {
                yield return null;
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                if (dt <= 0f) continue;
                if (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame()) Stop();
                if (Quit) break;

                float x = _player.transform.position.x - room;
                float run = Game.Stunned ? 0f : Pilot != null ? Pilot(Game, x) : MoveInput.Read().x;
                bool blocked = x <= BasketGame.MinX && run < 0f || x >= BasketGame.MaxX && run > 0f;
                if (Mathf.Abs(run) > 0.1f && !blocked) _player.Move(new Vector2(run, 0f), dt * BasketGame.RunSpeed / WalkSpeed);
                List<BasketGame.Drop> landed = Game.Step(dt, _player.transform.position.x - room);
                foreach (BasketGame.Drop drop in landed) Land(drop, new Vector2(room + drop.X, lane), pan, bonked);
                foreach (BasketGame.Drop drop in Game.Flying) Fly(drop, new Vector2(room + drop.X, lane));
                _stuck.enabled = Game.Stunned;
            }

            foreach (Body body in _bodies.Values) Remove(body);
            _bodies.Clear();
            _stuck.enabled = false;
            _hud.SetActive(false);
        }

        private Sprite SpriteOf(BasketGame.Drop drop) => drop.Kind == BasketGame.Kind.Sock ? _sock : drop.Kind == BasketGame.Kind.Button ? _button : CapsuleOf(drop.Color);

        private static float SizeOf(BasketGame.Drop drop) => drop.Kind == BasketGame.Kind.Capsule ? CapsuleSize : 1f;

        private void Fly(BasketGame.Drop drop, Vector2 floor)
        {
            float k = Mathf.Clamp01(drop.Progress(Game.Time));
            if (!_bodies.TryGetValue(drop, out Body body))
            {
                _bodies[drop] = body = new Body { Thing = Part("Craché", SpriteOf(drop), 42), Shadow = Part("Ombre", _shadow, 1) };
                body.Thing.transform.localScale = Vector3.one * SizeOf(drop);
                Things.Puff(Mouth, 3, 0.6f);
                _words.Play(SoundId.Nibble);
            }

            Vector2 top = floor + new Vector2(0f, BasketTop);
            body.Thing.transform.position = Vector2.Lerp(Mouth, top, k) + new Vector2(0f, Mathf.Sin(k * Mathf.PI) * 1.7f);
            body.Thing.transform.localRotation = Quaternion.Euler(0f, 0f, k * 500f);
            body.Shadow.transform.position = floor;
            body.Shadow.transform.localScale = Vector3.one * (0.45f + 0.55f * k);
            body.Shadow.color = new Color(1f, 1f, 1f, 0.35f + 0.65f * k);
        }

        private static void Remove(Body body)
        {
            Destroy(body.Thing.gameObject);
            Destroy(body.Shadow.gameObject);
        }

        private void Land(BasketGame.Drop drop, Vector2 floor, Vector2 pan, Action bonked)
        {
            if (_bodies.TryGetValue(drop, out Body body))
            {
                Remove(body);
                _bodies.Remove(drop);
            }

            Vector2 top = floor + new Vector2(0f, BasketTop);
            bool capsule = drop.Kind == BasketGame.Kind.Capsule;
            if (drop.Caught)
            {
                _words.Play(capsule ? SoundId.NetBag : SoundId.QteMiss);
                _words.Pop(capsule ? "+1" : "Pouah !", top + new Vector2(0f, 0.4f));
            }
            else if (!capsule)
            {
                Things.Toss(SpriteOf(drop), top, floor + new Vector2(0.3f, 0.2f), 0f, 0.18f, 1f, -300f, 0.9f);
            }
            else
            {
                // Par terre, puis sur la casserole, puis au diable.
                Sprite sprite = SpriteOf(drop);
                Vector2 ground = floor + new Vector2(0f, 0.25f);
                float side = pan.x < floor.x ? -1f : 1f;
                Things.Toss(sprite, top, ground, 0f, 0.18f, CapsuleSize, -400f, 0f, () =>
                    Things.Toss(sprite, ground, pan, 1.3f, 0.5f, CapsuleSize, -700f, 0f, () =>
                    {
                        _words.Pop("CLONG !", pan + new Vector2(0f, 0.3f));
                        _words.Play(SoundId.QteMiss);
                        bonked?.Invoke();
                        Things.Toss(sprite, pan, pan + new Vector2(2.4f * side, -1.8f), 1.2f, 0.7f, CapsuleSize, -700f, 0.5f);
                    }));
            }

            Refresh();
        }

        // ---------- En haut de l'écran ----------

        private void Refresh()
        {
            _count.text = $"{Game.Caught} / {BasketGame.Goal}";
            for (int i = 0; i < _pans.Length; i++) _pans[i].color = new Color(1f, 1f, 1f, i < _pans.Length - Game.Missed ? 1f : 0.2f);
        }

        private void BuildHud()
        {
            UiFactory.UseSkin(_skin);
            _hud = new GameObject("Jeu du panier - Interface", typeof(Canvas), typeof(CanvasScaler));
            _hud.transform.SetParent(transform, false);
            var canvas = _hud.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 11;
            var scaler = _hud.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = _hud.GetComponent<RectTransform>();

            var top = new Vector2(0.5f, 1f);
            Image panel = UiFactory.Sliced(root, "Compte", _skin != null ? _skin.Panel : null, Color.white);
            UiFactory.Place(panel.rectTransform, top, top, top, new Vector2(0f, -22f), new Vector2(640f, 118f));
            Image capsule = UiFactory.Plain(panel.rectTransform, "Capsule", Color.white);
            capsule.sprite = CapsuleOf(1);
            UiFactory.Center(capsule.rectTransform, new Vector2(-245f, 0f), new Vector2(72f, 72f));
            _count = UiFactory.Label(panel.rectTransform, "Nombre", 50, TextAnchor.MiddleLeft, Gold);
            UiFactory.Bold(_count);
            UiFactory.Center(_count.rectTransform, new Vector2(-85f, 0f), new Vector2(220f, 70f));
            for (int i = 0; i < _pans.Length; i++)
            {
                _pans[i] = UiFactory.Plain(panel.rectTransform, "Casserole", Color.white);
                _pans[i].sprite = _pan;
                UiFactory.Center(_pans[i].rectTransform, new Vector2(70f + 88f * i, 0f), new Vector2(82f, 44f));
            }

            var bottom = new Vector2(0.5f, 0f);
            Image plate = UiFactory.Sliced(root, "Fond de l'aide", _skin != null ? _skin.Panel : null, Color.white);
            UiFactory.Place(plate.rectTransform, bottom, bottom, bottom, new Vector2(0f, 22f), new Vector2(820f, 76f));
            Text help = UiFactory.Label(plate.rectTransform, "Texte", 30, TextAnchor.MiddleCenter, Color.white);
            help.text = "Gauche / Droite : courir   •   Échap : arrêter";
            UiFactory.Stretch(help.rectTransform);
        }
    }
}
