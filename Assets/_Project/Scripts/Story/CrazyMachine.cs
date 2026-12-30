using System.Collections;
using FishAndChill.Collection;
using FishAndChill.Pets;
using FishAndChill.Player;
using FishAndChill.Save;
using FishAndChill.Sound;
using FishAndChill.UI;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Story
{
    /// <summary>
    /// La troisième boutique de la « Visite de l'île » (<see cref="IslandVisit"/>) : la machine à capsules s'est emballée. Un grand
    /// boum en sortant dehors, la boutique qui fume et crache des capsules par la porte, puis la couturière, une casserole sur la tête
    /// derrière son comptoir, lance un panier au pêcheur (<see cref="CapsuleRush"/>). Dix capsules rattrapées : la machine se calme,
    /// il en garde une (<see cref="CapsuleMenu.OpenGift"/>) et l'essaie au dressing ; la boutique ouvre.
    /// </summary>
    public sealed class CrazyMachine : MonoBehaviour, IStoryTalker
    {
        private const float BoomEvery = 4.2f;
        private const float SpitEvery = 1.9f;
        private const float SeenFrom = 11f;

        /// <summary>Le point que regarde la caméra pendant le jeu (relatif au coin de la pièce), et sa demi-hauteur.</summary>
        private static readonly Vector2 View = new Vector2(5.5f, 3.95f);
        private const float ViewSize = 4.05f;

        /// <summary>Quand on parle, la vue monte : la pièce passe sous la fenêtre de dialogue.</summary>
        private static readonly Vector2 TalkView = View + new Vector2(0f, 1.6f);

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private ClothesShopBuilding _shop;
        [SerializeField] private CameraFollow _camera;
        [SerializeField] private DialogueBox _dialogue;
        [SerializeField] private PetHunt _words;
        [SerializeField] private CapsuleRush _rush;
        [SerializeField] private CapsuleMenu _capsules;
        [SerializeField] private DressingRoom _dressing;
        [SerializeField, Tooltip("La machine à capsules de la salle.")] private Transform _machine;
        [SerializeField, Tooltip("La couturière derrière son comptoir.")] private Transform _keeper;
        [SerializeField] private Sprite _portrait;

        private SpriteRenderer _pan;
        private Vector2 _machineHome, _keeperHome;
        private float _still, _nextBoom, _nextSpit, _bonk, _ducking, _calm;
        private bool _called;
        private bool _up;

        public static CrazyMachine Instance { get; private set; }

        /// <summary>Une de ses scènes est en cours : ni sac ni pêche.</summary>
        public static bool Playing { get; private set; }

        public Sprite Portrait => _portrait;

        private Vector2 PlayerAt => _player.transform.position;
        private bool Free => !_player.Locked && !_dialogue.IsOpen && Time.timeScale > 0f;
        private Vector2 PanSpot => (Vector2)_keeper.position + new Vector2(0.12f, 1.3f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Playing = false;

        private void Awake() => Instance = this;

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            Playing = false;
        }

        private void Start()
        {
            if (_player == null || _progress == null || _shop == null || _camera == null || _dialogue == null || _words == null || _rush == null
                || _capsules == null || _dressing == null || _machine == null || _keeper == null)
            {
                enabled = false;
                return;
            }

            _progress.EnsureCreated();
            _machineHome = _machine.position;
            _keeperHome = _keeper.position;
            _pan = _words.Make("Casserole", _rush.Pan, _keeperHome, 11);
            _pan.enabled = false;
        }

        private void Update()
        {
            if (!SaveManager.InGame) return;
            // Une partie qui a déjà des tenues a connu la boutique ouverte : elle le reste.
            if (!IslandVisit.ClothesShopOpen && _progress.Wardrobe.Owned.Count > 0) IslandVisit.MarkClothesShopOpen();
            bool mad = IslandVisit.ClothesDue;
            Tremble(mad);
            if (!mad || Playing) return;

            bool outside = InteriorBuilding.Occupied == null;
            if (outside && Time.time >= _nextBoom && Vector2.Distance(PlayerAt, _shop.OutsideDoor) < SeenFrom) Boom();
            if (_shop.IsPlayerInside && Time.time >= _nextSpit) Spit();

            bool ready = Free && (outside && (!IslandVisit.BoomHeard || !IslandVisit.MachineSeen && !_called && Vector2.Distance(PlayerAt, _shop.OutsideDoor) < 4.5f)
                || _shop.IsPlayerInside && !IslandVisit.MachineSeen);
            _still = ready ? _still + Time.deltaTime : 0f;
            if (_still < 0.6f) return;
            _still = 0f;
            StartCoroutine(!outside ? Meeting() : !IslandVisit.BoomHeard ? FarBoom() : Voice());
        }

        private void LateUpdate()
        {
            if (Playing) _player.Locked = true;
        }

        // ---------- E, pour reprendre après avoir arrêté ----------

        public bool CanTalk => enabled && !Playing && IslandVisit.ClothesDue && IslandVisit.MachineSeen && _shop.IsPlayerInside
            && Vector2.Distance(PlayerAt, _shop.CounterSpot + Vector2.down * 0.5f) < 1.8f;

        public string Prompt => "reprendre le panier";

        public void Talk()
        {
            if (CanTalk) StartCoroutine(Again());
        }

        // ---------- La machine folle ----------

        /// <summary>La machine saute sur place, la couturière se cache derrière son comptoir, une casserole sur la tête.</summary>
        private void Tremble(bool mad)
        {
            bool shown = mad || _calm > 0f;
            _pan.enabled = mad || _up;
            if (!shown)
            {
                if (_ducking <= 0f && _machine.localRotation == Quaternion.identity) return;
                _ducking = 0f;
                _machine.position = _machineHome;
                _machine.localRotation = Quaternion.identity;
                _keeper.position = _keeperHome;
                return;
            }

            float t = Time.time, force = mad ? 1f - _calm : 0f;
            _machine.position = _machineHome + new Vector2(Mathf.Sin(t * 47f) * 0.07f * force, 0f);
            _machine.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 31f) * 3f * force);
            _ducking = Mathf.MoveTowards(_ducking, _up || !mad ? 0f : 1f, Time.deltaTime * 5f);
            _bonk = Mathf.Max(0f, _bonk - Time.deltaTime * 2.5f);
            float hit = Mathf.Sin(_bonk * Mathf.PI);
            _keeper.position = _keeperHome + new Vector2(0f, -0.4f * _ducking + Mathf.Sin(t * 20f) * 0.025f * _ducking - hit * 0.2f);
            _pan.transform.position = PanSpot + new Vector2(0f, hit * 0.45f - _rush.Pan.bounds.extents.y);
        }

        private void Bonk() => _bonk = 1f;

        /// <summary>De temps en temps, une capsule traverse la pièce.</summary>
        private void Spit()
        {
            _nextSpit = Time.time + SpitEvery;
            var floor = _shop.InteriorOrigin + new Vector2(Random.Range(1f, 9.8f), Random.Range(2.2f, 3f));
            _rush.Things.Puff(_rush.Mouth, 3, 0.6f);
            _rush.Things.Toss(_rush.CapsuleOf(Random.Range(0, 5)), _rush.Mouth, floor, 2f, 1.3f, CapsuleRush.CapsuleSize, -400f, 1.4f);
        }

        /// <summary>Vue de dehors : la boutique tousse de la fumée et des capsules.</summary>
        private void Boom()
        {
            _nextBoom = Time.time + BoomEvery;
            Vector2 door = _shop.OutsideDoor + new Vector2(0f, 1f);
            _words.Pop("BOUM !", door + new Vector2(0f, 2.4f));
            _words.Play(SoundId.FossilCrack);
            _camera.Shake(0.12f, 0.4f);
            _rush.Things.Puff(door + new Vector2(0f, 0.5f), 6, 1.2f);
            _rush.Things.Puff(door + new Vector2(-1.4f, 1.6f), 3);
            _rush.Things.Puff(door + new Vector2(1.4f, 1.6f), 3);
            for (int i = 0; i < 4; i++)
            {
                float side = (i - 1.5f) * 1.1f + Random.Range(-0.3f, 0.3f);
                _rush.Things.Toss(_rush.CapsuleOf(Random.Range(0, 5)), door, door + new Vector2(side, -1.5f - Random.Range(0f, 0.8f)), 1.6f, 0.8f + i * 0.08f, CapsuleRush.CapsuleSize, -500f, 1.8f);
            }
        }

        // ---------- Les scènes ----------

        private IEnumerator FarBoom()
        {
            Playing = true;
            _words.Play(SoundId.FossilCrack);
            _camera.Shake(0.15f, 0.5f);
            _words.Pop("BOUM !", PlayerAt + new Vector2(0f, 1.7f));
            yield return new WaitForSeconds(0.9f);
            yield return _words.Think("(Qu'est-ce que c'était que ça ?)", "(Ça venait de la rue du port... de la boutique de vêtements !)");
            // Partie d'avant la visite de l'île : la quête apparaît maintenant.
            IslandVisit.MarkStarted();
            foreach (string pet in IslandVisit.Fugitives) IslandVisit.MarkFound(pet);
            IslandVisit.MarkBoomHeard();
            End();
        }

        private IEnumerator Voice()
        {
            Playing = true;
            _called = true;
            _player.Teleport(PlayerAt, _shop.OutsideDoor + Vector2.up - PlayerAt);
            Boom();
            yield return new WaitForSeconds(0.8f);
            yield return _dialogue.Say("Une voix, à l'intérieur", null, "Non ! Non, non, non ! Pas les chaussettes ! Au secouuurs !");
            End();
        }

        private IEnumerator Meeting()
        {
            Begin();
            IslandVisit.MarkStarted();
            IslandVisit.MarkBoomHeard();
            yield return StoryWalk.Player(_player, _shop.InteriorOrigin + new Vector2(5.5f, CapsuleRush.Lane), 1.5f);
            _player.Teleport(PlayerAt, Vector2.up);
            Spit();
            _up = true;
            yield return new WaitForSeconds(0.4f);
            yield return Lines(
                "Ne reste pas là ! Je l'ai juste un peu huilée... et depuis, elle crache toute ma collection !",
                "Moi ? Je me protège ! Tiens, attrape ce panier et rattrape-moi ces capsules !");
            yield return HandBasket();
            IslandVisit.MarkMachineSeen();
            yield return Rush();
        }

        private IEnumerator Again()
        {
            Begin();
            yield return StoryWalk.Player(_player, _shop.InteriorOrigin + new Vector2(5.5f, CapsuleRush.Lane), 1.5f);
            _player.Teleport(PlayerAt, Vector2.up);
            _up = true;
            yield return Lines("Te revoilà ! Vite, le panier ! Il m'en faut dix !");
            yield return HandBasket();
            yield return Rush();
        }

        private void Begin()
        {
            Playing = true;
            _dialogue.OnTop = true;   // en bas, la fenêtre cacherait le pêcheur et les capsules
            _camera.Focus(_shop.InteriorOrigin + TalkView, ViewSize, true);
        }

        private IEnumerator HandBasket()
        {
            _camera.Focus(_shop.InteriorOrigin + View, ViewSize);
            bool caught = false;
            _rush.Things.Toss(_rush.Basket, _keeperHome + new Vector2(0f, 0.9f), PlayerAt + new Vector2(0f, 1.7f), 1f, 0.6f, 1f, -600f, 0f, () => caught = true);
            while (!caught) yield return null;
            _words.Play(SoundId.NetBag);
            _rush.Hold(true);
            _player.Teleport(PlayerAt, Vector2.down);
            _up = false;
            yield return new WaitForSeconds(0.4f);
        }

        private IEnumerator Rush()
        {
            while (true)
            {
                yield return _rush.Play(_keeperHome + new Vector2(0.12f, 0.9f), Bonk);
                if (_rush.Game.Won) break;
                // Le temps que la dernière capsule sonne la casserole.
                yield return new WaitForSeconds(_rush.Quit ? 0.2f : 1f);
                _up = true;
                _camera.Focus(_shop.InteriorOrigin + TalkView, ViewSize, true);
                if (_rush.Quit)
                {
                    _rush.Hold(false);
                    yield return Lines("Tu me laisses seule avec ce monstre ? Reviens vite, je tiens le comptoir !");
                    _up = false;
                    End();
                    yield break;
                }

                yield return Lines("Aïe ! Ma pauvre casserole ! Allez, on ramasse tout et on recommence !");
                _camera.Focus(_shop.InteriorOrigin + View, ViewSize);
                _up = false;
                yield return new WaitForSeconds(0.3f);
            }

            yield return Calm();
            yield return Reward();
        }

        /// <summary>Un dernier hoquet, et la machine s'arrête.</summary>
        private IEnumerator Calm()
        {
            _words.Play(SoundId.Catch);
            _player.Teleport(PlayerAt, Vector2.down);
            _words.Pop("Dix ! Bravo !", PlayerAt + new Vector2(0f, 2.5f));
            yield return new WaitForSeconds(0.8f);
            _words.Pop("Teuf... teuf... pfff.", _rush.Mouth);
            _rush.Things.Puff(_rush.Mouth, 7, 1.1f);
            for (; _calm < 1f; _calm += Time.deltaTime / 1.2f) yield return null;
            _calm = 1f;
            yield return new WaitForSeconds(0.3f);
            // La toute dernière, pour lui.
            bool caught = false;
            Vector2 basket = PlayerAt + new Vector2(0f, 1.9f);
            _words.Pop("Ploc.", _shop.MachineSpot + new Vector2(0f, 0.8f));
            _rush.Things.Toss(_rush.CapsuleOf(1), _shop.MachineSpot + new Vector2(0f, 0.5f), basket, 1.4f, 0.8f, CapsuleRush.CapsuleSize, -400f, 0f, () => caught = true);
            while (!caught) yield return null;
            _words.Play(SoundId.NetBag);
            _up = true;
            yield return new WaitForSeconds(0.4f);
        }

        private IEnumerator Reward()
        {
            _camera.Focus(_shop.InteriorOrigin + TalkView, ViewSize, true);
            yield return Lines(
                "Elle s'est arrêtée... Tu m'as sauvé ma collection !",
                "Celle qui vient de tomber, garde-la. C'est cadeau !");
            bool dressed = false;
            CurtainWipe.Play(() =>
            {
                // Tout s'enregistre d'un coup : quitter pendant l'ouverture ne fait rien perdre.
                IslandVisit.MarkClothesShopOpen();
                _rush.Hold(false);
                _capsules.OpenGift(() =>
                {
                    _dressing.Arrive();
                    _player.Teleport(_shop.DressingOrigin + ClothesShopBuilding.PodiumStep, Vector2.up);
                    dressed = true;
                });
            });
            while (!dressed) yield return null;
            _up = false;
            _calm = 0f;
            yield return new WaitForSeconds(1.3f);
            _player.Teleport(PlayerAt, Vector2.down);
            _dialogue.OnTop = false;
            yield return Lines(
                "Ça te va à ravir ! Le dressing est à toi : monte sur l'estrade pour te changer.",
                "Et la machine est réparée. Enfin... je crois.",
                "Allez, file te reposer. Avec la journée que tu viens d'avoir, ton lit l'a bien mérité, et toi aussi !");
            End();
        }

        private void End()
        {
            Playing = false;
            _player.Locked = false;
            _dialogue.OnTop = false;
            if (_shop.IsPlayerInside && !_shop.InDressing) _camera.Focus(null);
        }

        private IEnumerator Lines(params string[] lines) => _dialogue.Say(UI.Talk.Dressmaker, _portrait, lines);
    }
}
