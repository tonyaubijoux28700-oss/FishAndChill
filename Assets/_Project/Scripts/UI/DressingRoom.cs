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
    /// Se changer dans la boutique de vêtements : la couturière explique, le rideau de la cabine mène au dressing. Chaque tenue y est
    /// sur un mannequin (une ombre avec « ? » tant qu'on ne l'a pas) : E l'enfile, ou l'échange contre des tickets. Le grand miroir
    /// montre le pêcheur et rend ses propres habits.
    /// </summary>
    public sealed class DressingRoom : MonoBehaviour
    {
        private enum Spot { None, Keeper, Curtain, Exit, Mirror, Outfit }

        private static readonly Color Bad = new Color(1f, 0.61f, 0.54f);
        private static readonly Color PromptColor = new Color(1f, 0.92f, 0.60f);
        private static readonly Color Shadow = new Color(0.16f, 0.10f, 0.20f);

        /// <summary>« ? » de 5 × 7 pixels, de haut en bas.</summary>
        private static readonly string[] Unknown = { ".###.", "#...#", "....#", "..##.", "..#..", ".....", "..#.." };

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private ClothesShopBuilding _shop;
        [SerializeField] private OutfitCatalog _catalog;
        [SerializeField] private Sprite _keeper;
        [SerializeField] private Sprite _glow;
        [SerializeField] private Sprite _mirrorMask;

        private SaveManager _save;
        private DialogueBox _dialogue;
        private PlayerAnimator _animator;
        private Text _prompt, _outfitName, _title, _tickets, _message;
        private float _messageTime;
        private bool _talking;
        private bool _met;
        private Transform _room;
        private readonly List<Dummy> _dummies = new List<Dummy>();
        private SpriteRenderer _halo, _reflection;
        private readonly SpriteRenderer[] _sparks = new SpriteRenderer[12];
        private float _sparkTime = -1f;

        private sealed class Dummy
        {
            public SpriteRenderer Renderer;
            public Sprite Dressed, Hidden;
        }

        /// <summary>Le joueur est devant quelque chose à faire ici (E y est réservé).</summary>
        public static bool Busy { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Busy = false;

        private Outfit Worn => _save != null ? _save.Look.Outfit : Outfit.None;

        private void Start()
        {
            _save = FindAnyObjectByType<SaveManager>();
            _dialogue = FindAnyObjectByType<DialogueBox>();
            if (_player != null) _animator = _player.GetComponentInChildren<PlayerAnimator>();
            BuildUi();
        }

        private void OnDisable() => Busy = false;

        private void Update()
        {
            bool talking = _dialogue != null && _dialogue.IsOpen;
            bool justClosed = _talking && !talking;   // le E qui ferme le dialogue ne le rouvre pas
            _talking = talking;
            bool inside = _shop != null && _shop.IsPlayerInside && _shop.InDressing;
            _title.transform.parent.gameObject.SetActive(inside);
            _tickets.transform.parent.gameObject.SetActive(inside);

            int slot = -1;
            Spot spot = _player == null || _player.Locked || CurtainWipe.Playing ? Spot.None : Find(out slot);
            Busy = spot != Spot.None;
            Describe(spot, slot);
            if (inside) AnimateRoom(slot);
            _messageTime -= Time.deltaTime;
            _message.color = new Color(1f, 1f, 1f, Mathf.Clamp01(_messageTime * 2f));
            if (Busy && !justClosed && InteractInput.PressedThisFrame()) Act(spot, slot);
        }

        /// <summary>Ce qui est devant le joueur ; <paramref name="slot"/> : la place du mannequin.</summary>
        private Spot Find(out int slot)
        {
            slot = -1;
            if (_shop == null || !_shop.IsPlayerInside) return Spot.None;
            Vector2 at = _player.transform.position;
            if (!_shop.InDressing)
            {
                if (_shop.AtCurtain) return Spot.Curtain;
                return Vector2.Distance(at, _shop.CounterSpot + Vector2.down * 0.5f) < 1.4f ? Spot.Keeper : Spot.None;
            }

            Vector2 feet = at - _shop.DressingOrigin;
            if (Mathf.Abs(feet.x - ClothesShopBuilding.DressingExit.x) < 0.9f && feet.y < 0.7f) return Spot.Exit;
            if (Mathf.Abs(feet.x - ClothesShopBuilding.MirrorFoot.x) < 0.72f && feet.y > 4.6f) return Spot.Mirror;
            float best = 0.85f;
            for (int i = 0; i < Mathf.Min(_catalog.Entries.Count, ClothesShopBuilding.DressingSlots); i++)
            {
                Vector2 foot = ClothesShopBuilding.DressingSlot(i);
                float standing = foot.y > 4f ? 5.05f : 2.1f;   // devant le mur, ou devant l'estrade
                float distance = new Vector2(feet.x - foot.x, (feet.y - standing) * 0.8f).magnitude;
                if (distance >= best) continue;
                best = distance;
                slot = i;
            }

            return slot >= 0 ? Spot.Outfit : Spot.None;
        }

        private void Describe(Spot spot, int slot)
        {
            string key = KeyNames.Of(Key.E, "E");
            _prompt.color = PromptColor;
            _outfitName.enabled = spot == Spot.Outfit;
            switch (spot)
            {
                case Spot.Keeper: _prompt.text = $"{key} : parler à la couturière"; break;
                case Spot.Curtain: _prompt.text = $"{key} : entrer dans le dressing"; break;
                case Spot.Exit: _prompt.text = $"{key} : retourner dans la boutique"; break;
                case Spot.Mirror: _prompt.text = Worn == Outfit.None ? "Tu portes tes habits à toi" : $"{key} : remettre tes habits"; break;
                case Spot.Outfit:
                    OutfitCatalog.Entry entry = _catalog.Entries[slot];
                    int cost = CapsuleMachine.TicketCost(entry.Rarity);
                    _outfitName.text = $"{entry.Name}   •   {CapsuleMachine.Name(entry.Rarity)}";
                    _outfitName.color = entry.Rarity.DisplayColor();
                    if (Worn == entry.Outfit) _prompt.text = $"{key} : reposer la tenue";
                    else if (_progress.Wardrobe.Owns(entry.Outfit)) _prompt.text = $"{key} : enfiler";
                    else if (_progress.Wardrobe.Tickets >= cost) _prompt.text = $"{key} : échanger {cost} tickets";
                    else
                    {
                        _prompt.text = $"À gagner à la machine à capsules, ou contre {cost} tickets";
                        _prompt.color = Bad;
                    }

                    break;
                default: _prompt.text = string.Empty; break;
            }
        }

        private void Act(Spot spot, int slot)
        {
            switch (spot)
            {
                case Spot.Keeper: Greet(); break;
                case Spot.Curtain: Go(true); break;
                case Spot.Exit: Go(false); break;
                case Spot.Mirror: if (Worn != Outfit.None) Wear(Outfit.None, "Tes habits à toi, propres et repassés."); break;
                case Spot.Outfit: Choose(slot); break;
            }
        }

        private void Greet()
        {
            int tickets = _progress.Wardrobe.Tickets;
            string first = _met ? "Te revoilà ! Alors, quelle tenue aujourd'hui ?" : "Bienvenue au Fil à l'eau ! Ici, les tenues sortent de la machine à capsules, juste à côté.";
            string second = tickets > 0
                ? $"Tu as {tickets} {(tickets > 1 ? "tickets" : "ticket")} ! Dans le dressing, derrière le rideau rose, ils s'échangent contre la tenue de ton choix."
                : "Pour te changer, passe derrière le rideau rose : tout ce que tu as gagné t'attend dans le dressing.";
            _met = true;
            _dialogue.OpenScene(new[] { Talk.Dressmaker, Talk.Dressmaker }, new[] { _keeper, _keeper }, new[] { first, second });
        }

        /// <summary>Passe le rideau (public pour les tests).</summary>
        public void Go(bool enter)
        {
            _player.Locked = true;
            CurtainWipe.Play(() =>
            {
                if (enter) Arrange();
                _shop.GoToDressing(enter);
                _player.Locked = false;
            });
        }

        /// <summary>Enfile la tenue d'une place, la repose si elle est déjà sur lui, ou l'échange contre des tickets (public pour les tests).</summary>
        public void Choose(int slot)
        {
            OutfitCatalog.Entry entry = _catalog.Entries[slot];
            if (Worn == entry.Outfit) Wear(Outfit.None, "Tu reposes la tenue.");
            else if (_progress.Wardrobe.Owns(entry.Outfit)) Wear(entry.Outfit, entry.Description);
            else if (_progress.Wardrobe.TryTrade(entry.Outfit, CapsuleMachine.TicketCost(entry.Rarity))) Wear(entry.Outfit, "Elle est à toi pour toujours !");
        }

        private void Wear(Outfit outfit, string message)
        {
            _save.Wear(outfit);
            _message.text = message;
            _messageTime = 3.5f;
            _sparkTime = 0f;
            Arrange();
        }

        /// <summary>Met chaque mannequin à jour : habillé, en ombre, ou absent quand la tenue est sur le joueur.</summary>
        private void Arrange()
        {
            _progress.EnsureCreated();
            if (_room == null) BuildRoom();
            int owned = 0;
            for (int i = 0; i < _dummies.Count; i++)
            {
                Outfit outfit = _catalog.Entries[i].Outfit;
                bool has = _progress.Wardrobe.Owns(outfit);
                if (has) owned++;
                _dummies[i].Renderer.enabled = Worn != outfit;
                _dummies[i].Renderer.sprite = has ? _dummies[i].Dressed : _dummies[i].Hidden;
            }

            _title.text = $"Le dressing : {owned} {(owned > 1 ? "tenues" : "tenue")} sur {_catalog.Entries.Count}";
            _tickets.text = $"Tes tickets : {_progress.Wardrobe.Tickets}";
        }

        private void AnimateRoom(int slot)
        {
            if (_room == null) Arrange();
            _halo.enabled = slot >= 0;
            if (slot >= 0)
            {
                Color color = _catalog.Entries[slot].Rarity.DisplayColor();
                color.a = 0.28f + 0.12f * Mathf.Sin(Time.time * 7f);
                _halo.color = color;
                _halo.transform.localPosition = ClothesShopBuilding.DressingSlot(slot) + new Vector2(0f, 0.69f);
            }

            // Le reflet suit le joueur, un peu ramené vers le milieu du verre.
            Vector2 feet = (Vector2)_player.transform.position - _shop.DressingOrigin;
            Vector2 mirror = ClothesShopBuilding.MirrorFoot;
            _reflection.enabled = Mathf.Abs(feet.x - mirror.x) < 1.6f && feet.y > 3.3f;
            _reflection.sprite = _animator.Reflection;
            _reflection.transform.localPosition = new Vector3(mirror.x + (feet.x - mirror.x) * 0.7f, 6.1f - (feet.y - 5.1f) * 0.25f, 0f);

            if (_sparkTime >= 0f) _sparkTime += Time.deltaTime / 0.6f;
            if (_sparkTime > 1f) _sparkTime = -1f;
            for (int i = 0; i < _sparks.Length; i++)
            {
                _sparks[i].enabled = _sparkTime >= 0f;
                float angle = i * Mathf.PI * 2f / _sparks.Length + _sparkTime;
                _sparks[i].transform.localPosition = feet + new Vector2(0f, 0.75f) + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (0.2f + _sparkTime * 1.2f);
            }
        }

        private void BuildRoom()
        {
            _room = new GameObject("Dressing - Mannequins").transform;
            _room.position = _shop.DressingOrigin;
            for (int i = 0; i < Mathf.Min(_catalog.Entries.Count, ClothesShopBuilding.DressingSlots); i++)
            {
                OutfitCatalog.Entry entry = _catalog.Entries[i];
                Color[,] pixels = CharacterPainter.Mannequin(entry.Outfit);
                var dummy = new Dummy { Dressed = CharacterSprites.ToSprite(pixels, $"Mannequin_{entry.Outfit}"), Hidden = CharacterSprites.ToSprite(Silhouette(pixels, entry.Rarity.DisplayColor()), $"Ombre_{entry.Outfit}") };
                dummy.Renderer = Make(entry.Name, null, 10);
                dummy.Renderer.spriteSortPoint = SpriteSortPoint.Pivot;
                dummy.Renderer.transform.localPosition = ClothesShopBuilding.DressingSlot(i);
                _dummies.Add(dummy);
            }

            _halo = Make("Halo", _glow, 9);
            _halo.transform.localScale = new Vector3(0.6f, 0.95f, 1f);
            var mask = new GameObject("Verre du miroir").AddComponent<SpriteMask>();
            mask.transform.SetParent(_room, false);
            mask.transform.localPosition = ClothesShopBuilding.MirrorFoot;
            mask.sprite = _mirrorMask;
            _reflection = Make("Reflet", null, 8);
            _reflection.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            _reflection.color = new Color(0.92f, 0.96f, 1f, 0.75f);
            for (int i = 0; i < _sparks.Length; i++)
            {
                _sparks[i] = Make("Étincelle", _glow, 12);
                _sparks[i].transform.localScale = Vector3.one * 0.05f;
                _sparks[i].color = i % 2 == 0 ? Color.white : new Color(1f, 0.84f, 0.30f);
            }
        }

        private SpriteRenderer Make(string objectName, Sprite sprite, int order)
        {
            var renderer = new GameObject(objectName).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(_room, false);
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        /// <summary>L'ombre d'une tenue pas encore gagnée, avec un « ? » à la couleur de sa rareté.</summary>
        private static Color[,] Silhouette(Color[,] pixels, Color color)
        {
            int width = pixels.GetLength(0), height = pixels.GetLength(1);
            var shadow = new Color[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (pixels[x, y].a > 0.5f) shadow[x, y] = Shadow;
                }
            }

            for (int row = 0; row < Unknown.Length; row++)
            {
                for (int column = 0; column < Unknown[row].Length; column++)
                {
                    if (Unknown[row][column] == '#') shadow[width / 2 - 3 + column, 13 - row] = color;
                }
            }

            return shadow;
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Dressing - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 12;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();
            _title = UiFactory.TitlePlaque(root, _skin, string.Empty, 28, new Vector2(-60f, 465f), new Vector2(520f, 60f), out _);
            _tickets = UiFactory.TitlePlaque(root, _skin, string.Empty, 28, new Vector2(385f, 465f), new Vector2(320f, 60f), out _);
            _message = UiFactory.Label(root, "Message", 30, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Center(_message.rectTransform, new Vector2(0f, -518f), new Vector2(1500f, 46f));
            _outfitName = UiFactory.Label(root, "Tenue", 36, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_outfitName);
            UiFactory.Center(_outfitName.rectTransform, new Vector2(0f, -432f), new Vector2(1200f, 50f));
            _prompt = UiFactory.Label(root, "Invite", 30, TextAnchor.MiddleCenter, PromptColor);
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -478f), new Vector2(1200f, 50f));
        }
    }
}
