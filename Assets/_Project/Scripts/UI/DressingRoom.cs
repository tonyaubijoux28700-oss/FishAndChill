using System.Collections.Generic;
using System.Linq;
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
    /// Se changer dans la boutique de vêtements : la couturière explique, le rideau de la cabine mène au dressing. On y monte sur
    /// l'estrade devant le grand miroir et l'on fait défiler toutes les tenues sur le pêcheur (<see cref="OutfitStrip"/>) ; une tenue
    /// pas encore gagnée est une ombre, à échanger contre des tickets. Les mannequins montrent les dernières tenues gagnées.
    /// </summary>
    public sealed class DressingRoom : MonoBehaviour
    {
        private enum Spot { None, Keeper, Curtain, Exit, Podium, Stand }

        private static readonly Color Bad = new Color(1f, 0.61f, 0.54f);
        private static readonly Color PromptColor = new Color(1f, 0.92f, 0.60f);
        private static readonly Color Shadow = new Color(0.16f, 0.10f, 0.20f);

        /// <summary>Ce que regarde la caméra quand on est sur l'estrade, et la demi-hauteur vue.</summary>
        private static readonly Vector2 CloseUp = new Vector2(6.5f, 4.31f);
        private const float CloseSize = 2.41f;

        /// <summary>« ? » de 5 × 7 pixels, de haut en bas.</summary>
        private static readonly string[] Unknown = { ".###.", "#...#", "....#", "..##.", "..#..", ".....", "..#.." };

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private ClothesShopBuilding _shop;
        [SerializeField] private CameraFollow _camera;
        [SerializeField] private OutfitCatalog _catalog;
        [SerializeField] private Sprite _keeper;
        [SerializeField] private Sprite _glow;
        [SerializeField] private Sprite _mirrorMask;

        private SaveManager _save;
        private DialogueBox _dialogue;
        private PlayerAnimator _animator;
        private SpriteRenderer _body;
        private Text _prompt, _outfitName, _title, _tickets, _message;
        private float _messageTime;
        private bool _talking;
        private bool _met;

        private Transform _room;
        private SpriteRenderer _halo, _reflection, _model;
        private readonly SpriteRenderer[] _dummies = new SpriteRenderer[ClothesShopBuilding.Stands.Length];
        private readonly SpriteRenderer[] _sparks = new SpriteRenderer[12];
        private float _sparkTime = -1f;
        private List<Outfit> _latest = new List<Outfit>();
        private readonly Dictionary<Outfit, Sprite> _mannequins = new Dictionary<Outfit, Sprite>();

        // Sur l'estrade.
        private Canvas _canvas;
        private OutfitStrip _strip;
        private List<Rarity> _rarities;
        private int _position;
        private float _turn, _held, _cheer, _hop;
        private readonly Dictionary<Outfit, Sprite[]> _figures = new Dictionary<Outfit, Sprite[]>();
        private readonly Dictionary<Outfit, Sprite> _shadows = new Dictionary<Outfit, Sprite>();
        private string _figuresLook;

        /// <summary>Le joueur est devant quelque chose à faire ici (E y est réservé).</summary>
        public static bool Busy { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Busy = false;

        /// <summary>Le pêcheur est sur l'estrade et choisit sa tenue.</summary>
        public bool OnPodium { get; private set; }

        /// <summary>La tenue montrée sur l'estrade (tests).</summary>
        public Outfit Shown => OutfitAt(_position);

        private Outfit Worn => _save != null ? _save.Look.Outfit : Outfit.None;

        private Outfit OutfitAt(int position) => position == 0 ? Outfit.None : _catalog.Entries[position - 1].Outfit;

        private OutfitCatalog.Entry EntryOf(Outfit outfit) => _catalog.Entries.FirstOrDefault(e => e.Outfit == outfit);

        private void Start()
        {
            _save = FindAnyObjectByType<SaveManager>();
            _dialogue = FindAnyObjectByType<DialogueBox>();
            if (_player != null)
            {
                _animator = _player.GetComponentInChildren<PlayerAnimator>();
                _body = _animator.GetComponent<SpriteRenderer>();
            }

            _rarities = _catalog.Entries.Select(e => e.Rarity).ToList();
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
            _messageTime -= Time.deltaTime;
            _message.color = new Color(1f, 1f, 1f, Mathf.Clamp01(_messageTime * 2f));

            if (OnPodium)
            {
                Busy = true;
                _prompt.text = string.Empty;
                _outfitName.enabled = false;
                Browse();
                if (inside) AnimateRoom(-1);
                return;
            }

            int stand = -1;
            Spot spot = _player == null || _player.Locked || CurtainWipe.Playing ? Spot.None : Find(out stand);
            Busy = spot != Spot.None;
            Describe(spot, stand);
            if (inside) AnimateRoom(stand);
            if (Busy && !justClosed && InteractInput.PressedThisFrame()) Act(spot, stand);
        }

        // ---------- Dans la pièce ----------

        /// <summary>Ce qui est devant le joueur ; <paramref name="stand"/> : le mannequin.</summary>
        private Spot Find(out int stand)
        {
            stand = -1;
            if (_shop == null || !_shop.IsPlayerInside || Story.IslandVisit.ClothesDue) return Spot.None;
            Vector2 at = _player.transform.position;
            if (!_shop.InDressing)
            {
                if (_shop.AtCurtain) return Spot.Curtain;
                return Vector2.Distance(at, _shop.CounterSpot + Vector2.down * 0.5f) < 1.4f ? Spot.Keeper : Spot.None;
            }

            Vector2 feet = at - _shop.DressingOrigin;
            if (Mathf.Abs(feet.x - ClothesShopBuilding.DressingExit.x) < 0.9f && feet.y < 0.7f) return Spot.Exit;
            float best = 0.95f;
            for (int i = 0; i < _latest.Count; i++)
            {
                float distance = Vector2.Distance(feet, ClothesShopBuilding.Stands[i] + new Vector2(0f, -0.1f));
                if (distance >= best) continue;
                best = distance;
                stand = i;
            }

            if (stand >= 0) return Spot.Stand;
            return Mathf.Abs(feet.x - ClothesShopBuilding.Podium.x) < 2.2f && feet.y > 1.8f ? Spot.Podium : Spot.None;
        }

        private void Describe(Spot spot, int stand)
        {
            string key = KeyNames.Of(Key.E, "E");
            _outfitName.enabled = spot == Spot.Stand;
            switch (spot)
            {
                case Spot.Keeper: _prompt.text = $"{key} : parler à la couturière"; break;
                case Spot.Curtain: _prompt.text = $"{key} : entrer dans le dressing"; break;
                case Spot.Exit: _prompt.text = $"{key} : retourner dans la boutique"; break;
                case Spot.Podium: _prompt.text = $"{key} : te changer devant le miroir"; break;
                case Spot.Stand:
                    OutfitCatalog.Entry entry = EntryOf(_latest[stand]);
                    _outfitName.text = $"{entry.Name}   •   {CapsuleMachine.Name(entry.Rarity)}";
                    _outfitName.color = entry.Rarity.DisplayColor();
                    _prompt.text = Worn == entry.Outfit ? $"{key} : reposer la tenue" : $"{key} : enfiler";
                    break;
                default: _prompt.text = string.Empty; break;
            }
        }

        private void Act(Spot spot, int stand)
        {
            switch (spot)
            {
                case Spot.Keeper: Greet(); break;
                case Spot.Curtain: Go(true); break;
                case Spot.Exit: Go(false); break;
                case Spot.Podium: Mount(); break;
                case Spot.Stand: TakeFromStand(stand); break;
            }
        }

        private void Greet()
        {
            int tickets = _progress.Wardrobe.Tickets;
            string first = _met ? "Te revoilà ! Alors, quelle tenue aujourd'hui ?" : "Bienvenue au Fil à l'eau ! Ici, les tenues sortent de la machine à capsules, juste à côté.";
            string second = tickets > 0
                ? $"Tu as {tickets} {(tickets > 1 ? "tickets" : "ticket")} ! Derrière le rideau rose, monte sur l'estrade : ils s'échangent contre la tenue de ton choix."
                : "Pour te changer, passe derrière le rideau rose et monte sur l'estrade, devant le grand miroir.";
            _met = true;
            _dialogue.OpenScene(new[] { Talk.Dressmaker, Talk.Dressmaker }, new[] { _keeper, _keeper }, new[] { first, second });
        }

        /// <summary>Passe le rideau (public pour les tests).</summary>
        public void Go(bool enter)
        {
            _player.Locked = true;
            CurtainWipe.Play(() =>
            {
                if (enter) Arrive();
                else _shop.GoToDressing(false);
                _player.Locked = false;
            });
        }

        /// <summary>Amène le joueur dans le dressing, déjà prêt, sans passer le rideau.</summary>
        public void Arrive()
        {
            Arrange();
            _shop.GoToDressing(true);
        }

        /// <summary>Enfile la tenue d'un mannequin, ou la repose (public pour les tests).</summary>
        public void TakeFromStand(int stand)
        {
            OutfitCatalog.Entry entry = EntryOf(_latest[stand]);
            if (Worn == entry.Outfit) Wear(Outfit.None, "Tu reposes la tenue.");
            else Wear(entry.Outfit, entry.Description);
        }

        private void Wear(Outfit outfit, string message)
        {
            _save.Wear(outfit);
            Say(message);
            _sparkTime = 0f;
            Arrange();
        }

        private void Say(string message)
        {
            _message.text = message;
            _messageTime = 3.5f;
            UiFactory.Center(_message.rectTransform, new Vector2(0f, OnPodium ? 375f : -518f), new Vector2(1500f, 46f));
        }

        // ---------- Sur l'estrade ----------

        /// <summary>Monte sur l'estrade : la vue s'approche, les tenues défilent (public pour les tests).</summary>
        public void Mount()
        {
            Arrange();
            CharacterLook bare = _save.Look.Clone();
            bare.Outfit = Outfit.None;
            string look = JsonUtility.ToJson(bare);
            if (look != _figuresLook)
            {
                _figures.Clear();
                _shadows.Clear();
                _figuresLook = look;
            }

            OnPodium = true;
            Busy = true;
            _player.Locked = true;
            _body.enabled = false;
            _model.enabled = true;
            _camera.Focus(_shop.DressingOrigin + CloseUp, CloseSize);
            _messageTime = 0f;
            _strip.Show(true);
            _canvas.sortingOrder = 14;   // devant les boutons du bas de l'écran
            _position = Mathf.Max(0, 1 + _catalog.Entries.ToList().FindIndex(e => e.Outfit == Worn));
            _cheer = _hop = _held = 0f;
            Select(_position, 0);
        }

        /// <summary>Descend de l'estrade, avec la tenue vraiment portée (public pour les tests).</summary>
        public void Dismount()
        {
            OnPodium = false;
            _canvas.sortingOrder = 12;
            _strip.Show(false);
            _messageTime = 0f;
            _model.enabled = false;
            _body.enabled = true;
            _camera.Focus(null);
            _player.Teleport(_shop.DressingOrigin + ClothesShopBuilding.PodiumStep, Vector2.down);
            _player.Locked = false;
        }

        private void Browse()
        {
            if (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame())
            {
                Dismount();
                return;
            }

            (int dx, int dy) = IndexInput.NavigationThisFrame();
            int hold = IndexInput.HeldHorizontal();
            _held = hold == 0 || dx != 0 ? 0f : _held + Time.deltaTime;
            if (_held > 0.4f)
            {
                _held -= 0.11f;
                dx = hold;
            }

            Mouse mouse = Mouse.current;
            bool click = mouse != null && mouse.leftButton.wasPressedThisFrame;
            int tile = click ? _strip.TileAt(mouse.position.ReadValue()) : 0;
            if (tile != 0) dx = tile;

            if (dx != 0) Select(OutfitChoice.Step(_position, dx, _rarities.Count), dx);
            else if (dy != 0) Select(OutfitChoice.JumpRarity(_rarities, _position, -dy), 0);
            else if (InteractInput.PressedThisFrame() || PauseInput.ConfirmPressedThisFrame() || click) Validate();
        }

        /// <summary>Montre une tenue sur le pêcheur (public pour les tests) ; <paramref name="slide"/> : sens du glissement de la bande.</summary>
        public void Select(int position, int slide)
        {
            _position = position;
            _turn = 0f;
            _cheer = 0f;
            _hop = 1f;
            RefreshStrip(slide);
        }

        /// <summary>Garde la tenue montrée, ou l'échange contre des tickets (public pour les tests).</summary>
        public void Validate()
        {
            Outfit outfit = Shown;
            if (Worn == outfit) return;
            if (_progress.Wardrobe.Owns(outfit)) Wear(outfit, outfit == Outfit.None ? "Tes habits à toi, propres et repassés." : "Enfilé !");
            else
            {
                int cost = CapsuleMachine.TicketCost(_rarities[_position - 1]);
                if (!_progress.Wardrobe.TryTrade(outfit, cost))
                {
                    Say($"Il te faut {cost} tickets");
                    return;
                }

                Wear(outfit, "Elle est à toi pour toujours !");
            }

            _cheer = 0.6f;
            _hop = 1f;
            _turn = 0f;
            RefreshStrip(0);
        }

        private void RefreshStrip(int slide)
        {
            string key = KeyNames.Of(Key.E, "E");
            Outfit shown = Shown;
            bool owned = _progress.Wardrobe.Owns(shown);
            OutfitCatalog.Entry entry = _position == 0 ? null : _catalog.Entries[_position - 1];
            int cost = entry == null ? 0 : CapsuleMachine.TicketCost(entry.Rarity);
            bool canTrade = !owned && _progress.Wardrobe.Tickets >= cost;
            string act = Worn == shown ? "Sur toi" : owned ? $"{key} : enfiler" : canTrade ? $"{key} : échanger {cost} tickets" : $"À gagner à la machine, ou {cost} tickets";
            _strip.SetHint($"{act}   •   Gauche / Droite : choisir   •   Haut / Bas : rareté   •   Échap : descendre", owned || canTrade ? PromptColor : Bad);
            if (entry == null) _strip.SetName("Tes habits", "Ceux du premier jour", string.Empty, Color.white);
            else _strip.SetName(entry.Name, CapsuleMachine.Name(entry.Rarity), owned ? entry.Description : "Encore un mystère...", entry.Rarity.DisplayColor());
            _strip.Fill(slide, offset =>
            {
                int position = OutfitChoice.Step(_position, offset, _rarities.Count);
                Outfit outfit = OutfitAt(position);
                Color color = position == 0 ? Color.white : _rarities[position - 1].DisplayColor();
                return (_progress.Wardrobe.Owns(outfit) ? Figure(outfit)[0] : ShadowOf(outfit), color, Worn == outfit);
            });
        }

        /// <summary>Le pêcheur dans une tenue : trois images de face, de dos, de profil droit et gauche, puis la joie.</summary>
        private Sprite[] Figure(Outfit outfit)
        {
            if (_figures.TryGetValue(outfit, out Sprite[] figure)) return figure;
            CharacterLook look = _save.Look.Clone();
            look.Outfit = outfit;
            CharacterSprites sprites = CharacterSprites.Build(look);
            figure = sprites.Down.Concat(sprites.Up).Concat(sprites.Right).Concat(sprites.Left)
                .Append(CharacterSprites.ToSprite(CharacterPainter.Fishing(look, SpriteDirection.Down, FishingPose.Cheer), "Joie")).ToArray();
            _figures[outfit] = figure;
            return figure;
        }

        private Sprite ShadowOf(Outfit outfit)
        {
            if (_shadows.TryGetValue(outfit, out Sprite shadow)) return shadow;
            CharacterLook look = _save.Look.Clone();
            look.Outfit = outfit;
            shadow = CharacterSprites.ToSprite(Silhouette(CharacterPainter.Front(look, 0, false), EntryOf(outfit).Rarity.DisplayColor()), $"Ombre_{outfit}");
            _shadows[outfit] = shadow;
            return shadow;
        }

        /// <summary>Le pêcheur sur l'estrade : de face, puis un tour complet sur lui-même ; son reflet le suit.</summary>
        private void AnimateModel()
        {
            _turn = (_turn + Time.deltaTime) % 4.4f;
            _cheer = Mathf.Max(0f, _cheer - Time.deltaTime);
            _hop = Mathf.Max(0f, _hop - Time.deltaTime * 5f);
            Vector2 foot = ClothesShopBuilding.Podium;
            Vector2 mirror = new Vector2(ClothesShopBuilding.MirrorFoot.x, 4.5f);
            _model.transform.localPosition = foot + new Vector2(0f, Mathf.Sin(_hop * Mathf.PI) * 0.16f);
            _reflection.enabled = true;
            _reflection.transform.localPosition = mirror;
            if (!_progress.Wardrobe.Owns(Shown))
            {
                _model.sprite = _reflection.sprite = ShadowOf(Shown);
                return;
            }

            Sprite[] figure = Figure(Shown);
            int[] walk = { 0, 1, 0, 2 };
            int step = walk[(int)(_turn * 7f) % 4];
            int side = _turn < 2f ? 0 : 1 + Mathf.Min(2, (int)((_turn - 2f) / 0.8f));   // face, droite, dos, gauche
            int frame = side == 0 ? 0 : step;
            _model.sprite = _cheer > 0f ? figure[12] : figure[new[] { 0, 6, 3, 9 }[side] + frame];
            _reflection.sprite = figure[(_cheer > 0f ? 3 : new[] { 3, 6, 0, 9 }[side]) + frame];
        }

        // ---------- Décor de la pièce ----------

        /// <summary>Met à jour les mannequins (les dernières tenues gagnées ; socle vide si le joueur la porte) et les bandeaux.</summary>
        private void Arrange()
        {
            _progress.EnsureCreated();
            if (_room == null) BuildRoom();
            _latest = _progress.Wardrobe.Latest(_dummies.Length).Where(o => EntryOf(o) != null).ToList();
            for (int i = 0; i < _dummies.Length; i++)
            {
                _dummies[i].enabled = i < _latest.Count && _latest[i] != Worn;
                if (i < _latest.Count) _dummies[i].sprite = MannequinOf(_latest[i]);
            }

            int owned = _catalog.Entries.Count(e => _progress.Wardrobe.Owns(e.Outfit));
            _title.text = $"Le dressing : {owned} {(owned > 1 ? "tenues" : "tenue")} sur {_catalog.Entries.Count}";
            _tickets.text = $"Tes tickets : {_progress.Wardrobe.Tickets}";
        }

        private Sprite MannequinOf(Outfit outfit)
        {
            if (!_mannequins.TryGetValue(outfit, out Sprite sprite)) _mannequins[outfit] = sprite = CharacterSprites.ToSprite(CharacterPainter.Mannequin(outfit), $"Mannequin_{outfit}");
            return sprite;
        }

        private void AnimateRoom(int stand)
        {
            if (_room == null) Arrange();
            _halo.enabled = stand >= 0;
            if (stand >= 0)
            {
                Color color = EntryOf(_latest[stand]).Rarity.DisplayColor();
                color.a = 0.28f + 0.12f * Mathf.Sin(Time.time * 7f);
                _halo.color = color;
                _halo.transform.localPosition = ClothesShopBuilding.Stands[stand] + new Vector2(0f, 0.69f);
            }

            Vector2 feet = (Vector2)_player.transform.position - _shop.DressingOrigin;
            if (OnPodium)
            {
                AnimateModel();
                feet = ClothesShopBuilding.Podium;
            }
            else
            {
                // Le reflet suit le joueur, un peu ramené vers le milieu du verre.
                Vector2 mirror = ClothesShopBuilding.MirrorFoot;
                _reflection.enabled = Mathf.Abs(feet.x - mirror.x) < 2.8f && feet.y > 1.75f;
                _reflection.sprite = _animator.Reflection;
                _reflection.transform.localPosition = new Vector3(mirror.x + (feet.x - mirror.x) * 0.6f, 4.31f + (4f - feet.y) * 0.15f, 0f);
            }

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
            for (int i = 0; i < _dummies.Length; i++)
            {
                _dummies[i] = Make("Mannequin", null, 10);
                _dummies[i].spriteSortPoint = SpriteSortPoint.Pivot;
                _dummies[i].transform.localPosition = ClothesShopBuilding.Stands[i];
            }

            _model = Make("Pêcheur sur l'estrade", null, 10);
            _model.spriteSortPoint = SpriteSortPoint.Pivot;
            _model.enabled = false;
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
            var canvas = _canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 12;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();
            _strip = new OutfitStrip(root, _skin);
            _title = UiFactory.TitlePlaque(root, _skin, string.Empty, 28, new Vector2(-60f, 484f), new Vector2(520f, 60f), out _);
            _tickets = UiFactory.TitlePlaque(root, _skin, string.Empty, 28, new Vector2(385f, 484f), new Vector2(320f, 60f), out _);
            _message = UiFactory.Label(root, "Message", 30, TextAnchor.MiddleCenter, Color.white);
            _outfitName = UiFactory.Label(root, "Tenue", 36, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_outfitName);
            UiFactory.Center(_outfitName.rectTransform, new Vector2(0f, -442f), new Vector2(1200f, 50f));
            _prompt = UiFactory.Label(root, "Invite", 30, TextAnchor.MiddleCenter, PromptColor);
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -482f), new Vector2(1200f, 50f));
        }
    }
}
