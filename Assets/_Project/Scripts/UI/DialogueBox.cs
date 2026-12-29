using FishAndChill.Player;
using FishAndChill.Villagers;
using FishAndChill.World;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Parler aux habitants : près de l'un d'eux (dehors, ou chez lui quand on est dans sa maison), une invite
    /// « E : parler à … » ; E ouvre une boîte de dialogue en bas de l'écran (cadre de la charte, bandeau à son nom)
    /// avec ses répliques (<see cref="Villager.Talk"/>). E ou Espace : suite, Échap : fermer. Le joueur ne bouge pas
    /// pendant la conversation, et le sac ne s'ouvre pas tant qu'un habitant est à portée (<see cref="Busy"/>). Portrait de
    /// celui qui parle à gauche (pas pour une scène écrite), texte qui s'écrit lettre par lettre (E ou Espace : tout d'un coup).
    /// </summary>
    public sealed class DialogueBox : MonoBehaviour
    {
        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;

        private Text _prompt;
        private GameObject _box;
        private Text _name;
        private Text _line;
        private Text _hint;
        private GameObject _portraitFrame;
        private Image _portrait;
        private float _typed;
        private RectTransform _plaque;
        private string[] _sceneSpeakers;
        private Sprite[] _scenePortraits;
        public const float LettersPerSecond = 45f;
        private Villager _speaker;
        private Villager _nearest;
        private string[] _lines;
        private int _index;
        private int _openedFrame = -1;

        /// <summary>Une conversation est ouverte, ou un habitant est à portée (E lui est réservé).</summary>
        public static bool Busy { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Busy = false;

        public bool IsOpen => _box != null && _box.activeSelf;

        /// <summary>En haut de l'écran plutôt qu'en bas : dans le hall de l'aquarium, la fenêtre du bas cacherait qui parle.</summary>
        public bool OnTop
        {
            set
            {
                float edge = value ? 1f : 0f;
                UiFactory.Place((RectTransform)_box.transform, new Vector2(0.5f, edge), new Vector2(0.5f, edge), new Vector2(0.5f, edge),
                    new Vector2(-90f, value ? -90f : 40f), new Vector2(1260f, 250f));
            }
        }

        private void Start()
        {
            BuildUi();
        }

        private void OnDisable() => Busy = false;

        private void Update()
        {
            if (IsOpen)
            {
                Busy = true;
                _prompt.gameObject.SetActive(false);
                Type();
                if (Time.frameCount == _openedFrame) return;
                if (_sceneSpeakers == null && (PauseInput.TogglePressedThisFrame() || PauseInput.BackPressedThisFrame())) Close();
                else if (InteractInput.PressedThisFrame() || PauseInput.ConfirmPressedThisFrame()) Next();
                return;
            }

            _nearest = FindNearest();
            // Chiyo dans la grotte d'Ha Long (après la méduse immortelle) : elle n'est pas un habitant qui se promène.
            CaveBuilding cave = CaveBuilding.Current;
            bool chiyo = _nearest == null && _player != null && !_player.Locked && cave != null && cave.NearChiyo(_player.transform.position);
            Busy = _nearest != null || chiyo;
            _prompt.gameObject.SetActive(Busy);
            if (chiyo)
            {
                _prompt.text = "E : parler à Chiyo";
                if (InteractInput.PressedThisFrame()) OpenScript("Chiyo", new[] { ChiyoEnding.Later[Random.Range(0, ChiyoEnding.Later.Length)] });
                return;
            }

            if (_nearest == null) return;
            string name = _nearest.DisplayName;
            _prompt.text = name.StartsWith("Le ") ? $"E : parler au {name.Substring(3)}" : $"E : parler à {name}";
            if (InteractInput.PressedThisFrame()) Open(_nearest);
        }

        private Villager FindNearest()
        {
            if (_player == null || _player.Locked || ElevatorMenu.Busy) return null;
            Vector2 feet = _player.transform.position;
            Villager best = null;
            float bestDistance = float.MaxValue;
            foreach (Villager villager in Villager.Everyone)
            {
                if (villager.CanTalk(feet, out float distance) && distance < bestDistance)
                {
                    best = villager;
                    bestDistance = distance;
                }
            }

            return best;
        }

        /// <summary>Ouvre la conversation avec un habitant (public pour les tests).</summary>
        public void Open(Villager villager)
        {
            if (villager == null) return;
            _speaker = villager;
            _sceneSpeakers = null;
            _plaque.gameObject.SetActive(true);
            _lines = villager.Talk(_player != null ? (Vector2)_player.transform.position : Vector2.zero);
            _index = 0;
            _openedFrame = Time.frameCount;
            _name.text = villager.DisplayName;
            SetPortrait(villager.Portrait);
            _box.SetActive(true);
            if (_player != null) _player.Locked = true;
            Busy = true;
            ShowLine();
        }

        /// <summary>Un personnage de scène dit ces phrases ; on attend qu'il ait fini.</summary>
        public System.Collections.IEnumerator Say(string speaker, Sprite portrait, params string[] lines)
        {
            var speakers = new string[lines.Length];
            var portraits = new Sprite[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                speakers[i] = speaker;
                portraits[i] = portrait;
            }

            OpenScene(speakers, portraits, lines);
            while (IsOpen) yield return null;
        }

        /// <summary>Une scène écrite (pas un habitant qui se promène) : Chiyo dans la grotte, par exemple.</summary>
        public void OpenScript(string speaker, string[] lines)
        {
            if (lines == null || lines.Length == 0) return;
            _speaker = null;
            _lines = lines;
            _sceneSpeakers = null;
            _plaque.gameObject.SetActive(true);
            _index = 0;
            _openedFrame = Time.frameCount;
            _name.text = speaker;
            SetPortrait(null);
            _box.SetActive(true);
            if (_player != null) _player.Locked = true;
            Busy = true;
            ShowLine();
        }

        /// <summary>
        /// Une scène : chaque réplique a son orateur et son portrait (orateur vide : une pensée du pêcheur, sans bandeau
        /// ni portrait). Elle se ferme d'elle-même après la dernière (<see cref="IsOpen"/> repasse à faux).
        /// </summary>
        public void OpenScene(string[] speakers, Sprite[] portraits, string[] lines)
        {
            if (lines == null || lines.Length == 0) return;
            _speaker = null;
            _lines = lines;
            _sceneSpeakers = speakers;
            _scenePortraits = portraits;
            _index = 0;
            _openedFrame = Time.frameCount;
            _box.SetActive(true);
            if (_player != null) _player.Locked = true;
            Busy = true;
            ShowLine();
        }

        private void Next()
        {
            if (!IsOpen) return;
            string full = _lines[_index];
            if (_typed < full.Length)
            {
                _typed = full.Length;   // Espace : toute la réplique d'un coup
                _line.text = full;
                return;
            }

            _index++;
            if (_index >= _lines.Length) Close();
            else ShowLine();
        }

        public void Close()
        {
            _box.SetActive(false);
            if (_player != null) _player.Locked = false;
            if (_speaker != null) _speaker.EndTalk();
            _speaker = null;
        }

        private void ShowLine()
        {
            if (_sceneSpeakers != null)
            {
                string who = _sceneSpeakers[_index];
                _plaque.gameObject.SetActive(!string.IsNullOrEmpty(who));
                _name.text = who ?? string.Empty;
                SetPortrait(_scenePortraits != null ? _scenePortraits[_index] : null);
            }

            _typed = 0f;
            _line.text = string.Empty;
            _hint.text = _sceneSpeakers != null ? "E / Espace : suite" : _index < _lines.Length - 1 ? "E / Espace : suite   •   Échap : fermer" : "E / Espace : au revoir";
        }

        /// <summary>Le texte s'écrit lettre par lettre.</summary>
        private void Type()
        {
            string full = _lines[_index];
            if (_typed >= full.Length) return;
            int before = (int)_typed;
            _typed = Mathf.Min(full.Length, _typed + Time.unscaledDeltaTime * LettersPerSecond);
            _line.text = full.Substring(0, (int)_typed);
            string who = _sceneSpeakers != null ? _sceneSpeakers[_index] : _name.text;
            Talk.Type(who, full, before, (int)_typed);
        }

        /// <summary>Le portrait de celui qui parle, à gauche ; sans portrait, le texte prend toute la largeur.</summary>
        private void SetPortrait(Sprite sprite)
        {
            bool shown = sprite != null;
            _portraitFrame.SetActive(shown);
            _portrait.sprite = sprite;
            UiFactory.Center(_line.rectTransform, new Vector2(shown ? 120f : 0f, 6f), new Vector2(shown ? 890f : 1130f, 130f));
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Dialogues - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 14;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasObject.GetComponent<RectTransform>();

            _prompt = UiFactory.Label(root, "Invite", 30, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.60f));
            UiFactory.Center(_prompt.rectTransform, new Vector2(0f, -395f), new Vector2(1200f, 50f));
            _prompt.gameObject.SetActive(false);

            Image box = UiFactory.Sliced(root, "Dialogue", _skin != null ? _skin.Panel : null, _skin != null ? Color.white : new Color(0.08f, 0.12f, 0.19f, 0.95f));
            _box = box.gameObject;
            UiFactory.Place(box.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-90f, 40f), new Vector2(1260f, 250f));
            _name = UiFactory.TitlePlaque(box.rectTransform, _skin, string.Empty, 30, new Vector2(-410f, 125f), new Vector2(360f, 64f), out _plaque);

            _line = UiFactory.Label(box.rectTransform, "Réplique", 30, TextAnchor.UpperLeft, new Color(0.96f, 0.94f, 0.88f));
            _line.horizontalOverflow = HorizontalWrapMode.Wrap;
            UiFactory.Center(_line.rectTransform, new Vector2(0f, 6f), new Vector2(1130f, 130f));

            Image frame = UiFactory.Sliced(box.rectTransform, "Cadre du portrait", _skin != null ? _skin.Slot : null, new Color(0.14f, 0.20f, 0.30f));
            _portraitFrame = frame.gameObject;
            UiFactory.Center(frame.rectTransform, new Vector2(-480f, 4f), new Vector2(200f, 200f));
            Image backdrop = UiFactory.Sliced(frame.rectTransform, "Fond", _skin != null ? _skin.WaterBackdrop : null, new Color(1f, 1f, 1f, 0.4f));
            UiFactory.Center(backdrop.rectTransform, Vector2.zero, new Vector2(172f, 172f));
            _portrait = UiFactory.Plain(frame.rectTransform, "Portrait", Color.white);
            _portrait.preserveAspect = true;
            UiFactory.Center(_portrait.rectTransform, new Vector2(0f, -4f), new Vector2(150f, 170f));

            _hint = UiFactory.Label(box.rectTransform, "Aide", 22, TextAnchor.MiddleRight, new Color(0.70f, 0.76f, 0.82f));
            UiFactory.Center(_hint.rectTransform, new Vector2(0f, -92f), new Vector2(1130f, 30f));
            _box.SetActive(false);
        }
    }
}
