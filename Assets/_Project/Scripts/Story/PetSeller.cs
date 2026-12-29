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
    /// La vendeuse de l'animalerie pendant la « Visite de l'île » (<see cref="IslandVisit"/>) : elle déboule dans le hall de
    /// l'aquarium, attend ensuite devant sa boutique fermée (E : lui parler, elle redonne un indice), accueille les trois
    /// animaux, en offre un (<see cref="PetChoiceMenu"/>), puis rentre rouvrir. Le reste du temps elle est derrière son comptoir.
    /// </summary>
    public sealed class PetSeller : MonoBehaviour
    {
        private const float Reach = 1.5f;

        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private AquariumBuilding _aquarium;
        [SerializeField] private PetShopBuilding _shop;
        [SerializeField] private DialogueBox _dialogue;
        [SerializeField] private PetHunt _hunt;
        [SerializeField] private PetChoiceMenu _choice;
        [SerializeField] private CardGift _gift;
        [SerializeField, Tooltip("Face, dos, côté (vers la droite) : 3 images de marche chacun.")] private Sprite[] _sprites = new Sprite[0];

        private StoryActor _actor;
        private SoundDirector _sound;
        private float _still;

        public static PetSeller Instance { get; private set; }

        /// <summary>Une de ses scènes est en cours : ni sac ni pêche.</summary>
        public static bool Playing { get; private set; }

        public Sprite Portrait => _sprites.Length > 0 ? _sprites[0] : null;

        /// <summary>Où elle attend, à côté de la porte de sa boutique.</summary>
        public Vector2 WaitingSpot => _shop.OutsideDoor + new Vector2(1.1f, 0f);

        private Vector2 Feet => _actor.Feet;

        private bool Waiting => !Playing && (IslandVisit.Hunting || IslandVisit.CardDue) && !_aquarium.IsPlayerInside;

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
            if (_player == null || _progress == null || _aquarium == null || _shop == null || _dialogue == null || _hunt == null || _choice == null || _gift == null || _sprites.Length < StoryActor.Frames)
            {
                enabled = false;
                return;
            }

            _sound = FindAnyObjectByType<SoundDirector>();
            _actor = new StoryActor("Vendeuse de l'animalerie", transform, _sprites);
        }

        private void Update()
        {
            if (!SaveManager.InGame || Playing) return;
            if (Waiting)
            {
                _actor.Visible = true;
                _actor.Feet = WaitingSpot;
                Vector2 to = (Vector2)_player.transform.position - WaitingSpot;
                Show(to.magnitude < 5f ? to : Vector2.down, 0f);
                if (!Free || to.magnitude >= 3f || InteriorBuilding.Occupied != null) return;
                if (IslandVisit.CardDue) StartCoroutine(CatchUp());
                else if (IslandVisit.AllFound) StartCoroutine(Return());
                return;
            }

            _actor.Visible = false;
            // Dans le hall, une fois la conversation avec le conservateur finie et le joueur écarté du paillasson.
            bool ready = IslandVisit.Due && Free && !IntroScene.Playing && _aquarium.IsPlayerInside && _aquarium.CurrentFloor == 0
                && _progress.Pets.Owned.Count == 0 && Vector2.Distance(_player.transform.position, _aquarium.InsideDoor) > 1.7f;
            _still = ready ? _still + Time.deltaTime : 0f;
            if (_still > 0.5f) StartCoroutine(Arrival());
        }

        private bool Free => !_player.Locked && !_dialogue.IsOpen && Time.timeScale > 0f;

        private void LateUpdate()
        {
            if (Playing) _player.Locked = true;
        }

        /// <summary>Le joueur est assez près d'elle pour lui parler, devant la boutique.</summary>
        public bool CanTalk => enabled && _actor != null && Waiting && IslandVisit.Hunting && !IslandVisit.AllFound && Vector2.Distance(_player.transform.position, WaitingSpot) < Reach;

        public void Talk()
        {
            if (!CanTalk) return;
            int left = IslandVisit.Fugitives.Length - IslandVisit.FoundCount;
            StartCoroutine(Alone(Lines(
                left == 3 ? "Je n'ose pas bouger d'ici, au cas où ils reviendraient tout seuls..." : left == 1 ? "Plus qu'un ! Je savais que je pouvais compter sur toi." : "Oh, tu en as déjà un ! Encore deux.",
                "Écoute ça : " + char.ToLowerInvariant(IslandVisit.FirstHint()[0]) + IslandVisit.FirstHint().Substring(1),
                "C'est peut-être idiot, mais moi, j'irais voir.")));
        }

        private IEnumerator Alone(IEnumerator scene)
        {
            Playing = true;
            yield return scene;
            End();
        }

        private void End()
        {
            Playing = false;
            _player.Locked = false;
            _dialogue.OnTop = false;
            _hunt.CardInBeak = true;
        }

        // ---------- Le hall ----------

        private IEnumerator Arrival()
        {
            Playing = true;
            _still = 0f;
            _dialogue.OnTop = true;
            Vector2 door = _aquarium.InsideDoor;
            Vector2 player = _player.transform.position;
            float side = door.x >= player.x ? 1f : -1f;
            Play(SoundId.DoorClose);
            _hunt.Pop("BLAM !", door + new Vector2(0f, 1.2f));
            yield return new WaitForSeconds(0.45f);
            // Très loin dans le hall : elle a déjà couru une partie du chemin.
            _actor.Feet = new Vector2(Mathf.Clamp(door.x, player.x - 11f, player.x + 11f), door.y);
            _actor.Visible = true;
            _player.Teleport(player, new Vector2(side, 0f));
            yield return Walk(player + new Vector2(side * 1.25f, 0f));
            Show(new Vector2(-side, 0f), 0f);
            _hunt.Sweat(Feet);
            yield return new WaitForSeconds(0.35f);
            yield return Lines(
                "Conservateur ! C'est la catastrophe ! J'ai ouvert les cages pour le grand ménage... et j'ai oublié la porte !",
                "Mon chat, ma poule et ma tortue se sont fait la malle. Oui, même la tortue !",
                "Toi, tu as l'air débrouillard. Tu veux bien m'aider à les retrouver ? Ramène-les-moi devant l'animalerie, dans la rue du port.",
                "Je file là-bas, au cas où ils reviendraient tout seuls. Merci, merci, merci !");
            yield return Walk(new Vector2(Mathf.Clamp(door.x, Feet.x - 11f, Feet.x + 11f), door.y));
            _actor.Visible = false;
            Play(SoundId.DoorClose);
            yield return new WaitForSeconds(0.3f);
            _dialogue.OpenScene(new[] { "Le conservateur", null }, new[] { CuratorPortrait(), null }, new[]
            {
                "Eh bien ! Voilà une bonne occasion de visiter l'île.",
                "(Nouvelle quête : Visite de l'île.)",
            });
            while (_dialogue.IsOpen) yield return null;
            IslandVisit.MarkStarted();
            End();
        }

        private static Sprite CuratorPortrait()
        {
            foreach (Villagers.Villager villager in Villagers.Villager.Everyone) if (villager.DisplayName == "Le conservateur") return villager.Portrait;
            return null;
        }

        // ---------- Le retour ----------

        private IEnumerator Return()
        {
            Playing = true;
            Vector2 to = (Vector2)_player.transform.position - Feet;
            _player.Teleport(_player.transform.position, -to);
            Show(to, 0f);
            _hunt.Pop("Oh !", Feet + new Vector2(0f, 1.5f));
            // Le temps que la petite troupe arrive.
            yield return new WaitForSeconds(1.2f);
            yield return Lines("Mes bébés ! Vous êtes tous là ! Même toi, la fusée...");
            bool card = !IslandVisit.CardShopOpen;   // une partie qui a déjà des cartes n'a pas besoin de cette suite
            if (card) yield return StolenCard();
            yield return Lines(card
                ? "Bon, à nous ! Regarde-les : ils ne te lâchent plus. Choisis celui qui reste avec toi, c'est cadeau !"
                : "Regarde-les : ils ne te lâchent plus. Choisis celui qui reste avec toi, c'est cadeau !");
            _choice.Open();
            while (_choice.IsOpen) yield return null;
            PetDefinition kept = _choice.Chosen;
            _hunt.Trail.Remove(kept);
            _progress.Pets.Adopt(kept.Id);
            IslandVisit.MarkPetShopOpen();
            if (card) IslandVisit.MarkCardGiven();
            _hunt.CardInBeak = true;
            Play(SoundId.Catch);
            yield return new WaitForSeconds(0.7f);
            yield return Lines(
                $"{kept.DisplayName} et toi, c'était écrit ! Prends-en bien soin.",
                "Je rentre les deux autres et je rouvre la boutique. Passe quand tu veux : j'ai plein d'autres compagnons !");
            Vector2 door = _shop.OutsideDoor + new Vector2(0f, 0.6f);
            _hunt.Trail.SendHome(door);
            yield return Walk(_shop.OutsideDoor);
            yield return Walk(door);
            Show(Vector2.up, 0f);
            for (float t = 0f; t < 5f && _hunt.Trail.Count > 0; t += Time.deltaTime) yield return null;
            _hunt.Trail.Clear();
            _actor.Visible = false;
            Play(SoundId.DoorClose);
            End();
        }

        // ---------- La carte volée ----------

        /// <summary>La poule a une carte dans le bec : la vendeuse la voit, le joueur la récupère.</summary>
        private IEnumerator StolenCard()
        {
            Vector2 hen = _hunt.Trail.At(_hunt.Hen) ?? Feet;
            _hunt.Pop("...cot ?", hen + new Vector2(0f, 1f));
            Show(hen - Feet, 0f);
            yield return new WaitForSeconds(0.9f);
            _hunt.Pop("!", Feet + new Vector2(0f, 1.6f));
            yield return Lines("Attends... Qu'est-ce que tu as dans le bec, toi ? Oh non. Une carte de la boutique de cartes !");
            _hunt.CardInBeak = false;
            yield return GiveCard(hen + new Vector2(0f, 0.6f));
        }

        private IEnumerator GiveCard(Vector2 from)
        {
            yield return _hunt.Toss(from, (Vector2)_player.transform.position + new Vector2(0f, 0.7f));
            Show((Vector2)_player.transform.position - Feet, 0f);
            CardCatalog.Card lost = _progress.CardCatalog.Find(IslandVisit.LostCard);
            yield return _gift.Show(lost, $"Tu récupères une carte : {lost.Name}");
            yield return Lines("Tu veux bien la rapporter ? C'est tout en haut de l'île. Elle doit la chercher partout, la pauvre...");
        }

        /// <summary>Les animaux étaient déjà rendus avant que cette suite existe : elle guette le joueur pour lui donner la carte.</summary>
        private IEnumerator CatchUp()
        {
            Playing = true;
            Vector2 to = (Vector2)_player.transform.position - Feet;
            _player.Teleport(_player.transform.position, -to);
            Show(to, 0f);
            _hunt.Pop("Ah !", Feet + new Vector2(0f, 1.5f));
            yield return new WaitForSeconds(0.5f);
            yield return Lines(
                "Te voilà ! Devine ce que j'ai trouvé dans le nid de la poule...",
                "Une carte de la boutique de cartes ! Elle l'a volée pendant sa fugue, cette chipie.");
            yield return GiveCard(Feet + new Vector2(0f, 0.8f));
            IslandVisit.MarkStarted();
            foreach (string pet in IslandVisit.Fugitives) IslandVisit.MarkFound(pet);
            IslandVisit.MarkCardGiven();
            yield return Walk(_shop.OutsideDoor);
            yield return Walk(_shop.OutsideDoor + new Vector2(0f, 0.6f));
            _actor.Visible = false;
            Play(SoundId.DoorClose);
            End();
        }

        // ---------- Outils ----------

        private IEnumerator Lines(params string[] lines)
        {
            var speakers = new string[lines.Length];
            var portraits = new Sprite[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                speakers[i] = UI.Talk.PetSeller;
                portraits[i] = Portrait;
            }

            _dialogue.OpenScene(speakers, portraits, lines);
            while (_dialogue.IsOpen) yield return null;
        }

        private IEnumerator Walk(Vector2 target) => _actor.Walk(target);

        private void Show(Vector2 facing, float time) => _actor.Show(facing, time);

        private void Play(SoundId id)
        {
            if (_sound != null) _sound.Play(id);
        }
    }
}
