using System.Collections;
using System.Collections.Generic;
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
    /// La vendeuse de cartes pendant la « Visite de l'île » (<see cref="IslandVisit"/>) : elle cherche sa carte devant sa boutique
    /// fermée, emmène le joueur à sa table de jeu et le défie (<see cref="CardDuelMenu"/>). Défi arrêté en route : elle reste à
    /// sa table (E : le relever). Gagné : la carte est à lui, un booster est offert, et elle retourne derrière son comptoir, où
    /// l'image fixe de la salle la remplace le reste du temps.
    /// </summary>
    public sealed class CardSeller : MonoBehaviour
    {
        private const float Reach = 1.5f;

        /// <summary>Où l'on joue, de chaque côté de la table (relatif au coin de la pièce).</summary>
        private static readonly Vector2 PlayerSeat = new Vector2(6.95f, 1.55f);
        private static readonly Vector2 SellerSeat = new Vector2(10.45f, 1.5f);

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private CardShopBuilding _shop;
        [SerializeField] private DialogueBox _dialogue;
        [SerializeField] private PetHunt _hunt;
        [SerializeField] private CardDuelMenu _duel;
        [SerializeField] private CardGift _gift;
        [SerializeField] private CardShopMenu _boosters;
        [SerializeField, Tooltip("L'image fixe derrière le comptoir.")] private SpriteRenderer _atCounter;
        [SerializeField, Tooltip("Face, dos, côté (vers la droite) : 3 images de marche chacun.")] private Sprite[] _sprites = new Sprite[0];

        private StoryActor _actor;

        public static CardSeller Instance { get; private set; }

        /// <summary>Une de ses scènes est en cours : ni sac ni pêche.</summary>
        public static bool Playing { get; private set; }

        public Sprite Portrait => _sprites.Length > 0 ? _sprites[0] : null;

        /// <summary>Où elle attend, à côté de la porte de sa boutique.</summary>
        public Vector2 WaitingSpot => _shop.OutsideDoor + new Vector2(-1.2f, 0f);

        private Vector2 PlayerAt => _player.transform.position;
        private bool Free => !_player.Locked && !_dialogue.IsOpen && Time.timeScale > 0f;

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
            if (_player == null || _progress == null || _shop == null || _dialogue == null || _hunt == null || _duel == null || _gift == null
                || _boosters == null || _atCounter == null || _sprites.Length < StoryActor.Frames)
            {
                enabled = false;
                return;
            }

            _progress.EnsureCreated();
            _actor = new StoryActor("Vendeuse de cartes", transform, _sprites);
        }

        private void Update()
        {
            if (!SaveManager.InGame || Playing) return;
            // Une partie qui a déjà des cartes a connu la boutique ouverte : elle le reste.
            if (!IslandVisit.CardShopOpen && _progress.Cards.DistinctCount > 0) IslandVisit.MarkCardShopOpen();

            bool outside = IslandVisit.CardAwaited;
            _actor.Visible = outside || IslandVisit.Challenged;
            _atCounter.enabled = !_actor.Visible;
            if (!_actor.Visible) return;
            _actor.Feet = outside ? WaitingSpot : _shop.InteriorOrigin + SellerSeat;
            Vector2 to = PlayerAt - _actor.Feet;
            _actor.Show(to.magnitude < 5f ? to : outside ? Vector2.down : Vector2.left);
            if (outside && Free && to.magnitude < 2.6f && InteriorBuilding.Occupied == null) StartCoroutine(Meeting());
        }

        private void LateUpdate()
        {
            if (Playing) _player.Locked = true;
        }

        /// <summary>Le joueur est à la table (de son côté ou du sien), le défi l'attend.</summary>
        public bool CanTalk => enabled && _actor != null && !Playing && IslandVisit.Challenged && _shop.IsPlayerInside
            && (Vector2.Distance(PlayerAt, _shop.InteriorOrigin + SellerSeat) < Reach || Vector2.Distance(PlayerAt, _shop.InteriorOrigin + PlayerSeat) < Reach);

        public void Talk()
        {
            if (CanTalk) StartCoroutine(Again());
        }

        // ---------- Devant la boutique ----------

        private IEnumerator Meeting()
        {
            Playing = true;
            Vector2 to = PlayerAt - _actor.Feet;
            _player.Teleport(PlayerAt, -to);
            _hunt.Pop("!", _actor.Feet + new Vector2(0f, 1.6f));
            yield return new WaitForSeconds(0.6f);
            yield return _hunt.Toss(PlayerAt + new Vector2(0f, 0.7f), _actor.Feet + new Vector2(0f, 0.7f));
            yield return Lines(
                "Ma carte ! Je retourne la boutique depuis ce matin !",
                "Une poule, tu dis ? Je ne veux même pas savoir.",
                "Entre, entre ! J'ai une idée.");
            yield return _actor.Walk(_shop.OutsideDoor);
            yield return _actor.Walk(_shop.OutsideDoor + new Vector2(0f, 0.6f));
            _actor.Visible = false;
            yield return new WaitForSeconds(0.25f);
            IslandVisit.MarkCardReturned();
            _shop.Enter();
            _atCounter.enabled = false;
            _actor.Feet = _shop.InsideDoor + new Vector2(1f, 0.3f);
            _actor.Visible = true;
            Coroutine seller = StartCoroutine(_actor.Walk(_shop.InteriorOrigin + SellerSeat));
            yield return TakeSeat();
            yield return seller;
            _actor.Show(Vector2.left);
            yield return Lines(
                "Dis donc, tu pêches, toi ? Alors tu dois connaître tes poissons. On va voir ça...",
                "Je te montre une carte, puis une autre : plus gros, ou plus petit ? Trois bonnes réponses de suite, et la carte est à toi !");
            yield return Challenge();
        }

        private IEnumerator Again()
        {
            Playing = true;
            yield return TakeSeat();
            yield return Lines("Ah, te revoilà ! Trois bonnes réponses de suite, et la carte est à toi.");
            yield return Challenge();
        }

        // ---------- Le défi ----------

        private IEnumerator Challenge()
        {
            CardCatalog catalog = _progress.CardCatalog;
            CardCatalog.Card lost = catalog.Find(IslandVisit.LostCard);
            _duel.Open(catalog, Pool(catalog, lost));
            while (_duel.IsOpen) yield return null;
            if (!_duel.Won)
            {
                yield return Lines("Tu abandonnes déjà ? Reviens quand tu veux, je garde la table au chaud.");
                End();
                yield break;
            }

            yield return Lines("Trois de suite ! Chapeau, l'artiste ! Tiens, garde-la, tu l'as bien gagnée.");
            yield return _gift.Show(lost, $"La carte est à toi : {lost.Name}");
            yield return Lines("Et cadeau de la maison : ton premier booster !");
            // Tout se range d'un coup : quitter pendant l'ouverture ne fait rien perdre.
            _progress.Cards.Add(lost.Id, false);
            IslandVisit.MarkCardShopOpen();
            _boosters.OpenGift(0);
            while (_boosters.IsOpen) yield return null;
            yield return Lines(
                "Elles sont rangées dans ton album : ouvre ton sac, onglet « Cartes ».",
                "La boutique est ouverte ! Si tu veux d'autres boosters, je suis au comptoir.");
            Vector2 room = _shop.InteriorOrigin;
            foreach (Vector2 step in new[] { new Vector2(7.6f, 1.2f), new Vector2(7.6f, 4.65f) }) yield return _actor.Walk(room + step);
            yield return _actor.Walk(_shop.KeeperSpot);
            End();
        }

        /// <summary>Les bêtes de l'île de la carte perdue : celles que le joueur a une chance de connaître.</summary>
        public static List<CardCatalog.Card> Pool(CardCatalog catalog, CardCatalog.Card lost)
        {
            var pool = new List<CardCatalog.Card>();
            foreach (CardCatalog.Card card in catalog.Cards) if (card.Species != null && card.Zone == lost.Zone && card.Art != null) pool.Add(card);
            return pool;
        }

        // ---------- Outils ----------

        /// <summary>Le pêcheur marche jusqu'à sa place, puis se tourne vers la table.</summary>
        private IEnumerator TakeSeat()
        {
            _dialogue.OnTop = true;   // la table est en bas de la pièce : la fenêtre du bas la cacherait
            Vector2 seat = _shop.InteriorOrigin + PlayerSeat;
            // Entré par le côté de la vendeuse : la table et les tabourets barrent le chemin, on passe devant.
            if (PlayerAt.x > seat.x + 0.8f) yield return Step(_shop.InteriorOrigin + new Vector2(PlayerSeat.x, 0.9f), 2.5f);
            yield return Step(seat, 2.5f);
            _player.Teleport(seat, Vector2.right);
        }

        private IEnumerator Step(Vector2 target, float seconds)
        {
            for (float t = 0f; t < seconds && Vector2.Distance(PlayerAt, target) > 0.12f; t += Time.deltaTime)
            {
                _player.Move((target - PlayerAt).normalized, Time.deltaTime);
                yield return null;
            }
        }

        private void End()
        {
            Playing = false;
            _player.Locked = false;
            _dialogue.OnTop = false;
        }

        private IEnumerator Lines(params string[] lines)
        {
            var speakers = new string[lines.Length];
            var portraits = new Sprite[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                speakers[i] = UI.Talk.CardSeller;
                portraits[i] = Portrait;
            }

            _dialogue.OpenScene(speakers, portraits, lines);
            while (_dialogue.IsOpen) yield return null;
        }
    }
}
