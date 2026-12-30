using System;
using System.Collections;
using FishAndChill.Player;
using FishAndChill.Save;
using FishAndChill.Sound;
using FishAndChill.Story;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Un objet reçu qui devient un menu : il surgit en grand au milieu de l'écran, puis file se ranger à la place de son
    /// icône. Le sac, la carte et le journal sont donnés par <see cref="IntroScene"/> ; le carnet part d'ici, dès que la
    /// conversation avec le conservateur est finie (<see cref="MenuAccess.NotebookDue"/>).
    /// </summary>
    public sealed class KeepsakeGift : MonoBehaviour
    {
        public enum Item { Bag, Map, Journal, Notebook }

        private const float Appear = 0.5f;
        private const float Fly = 0.65f;
        private const float Land = 0.6f;
        private const int SparkCount = 26;
        private const float PictureSize = 432f;   // 72 px dessinés, six fois plus grands
        private static readonly Vector2 Middle = new Vector2(0f, 90f);
        private static readonly Color Gold = new Color(1f, 0.84f, 0.40f);

        private static readonly string[] Names = { "Un vieux sac", "Une carte de l'île", "Un journal", "Le carnet de poissons" };
        private static readonly string[] Details = { "Tes prises et ton matériel", "Pour ne jamais te perdre", "Tout ce que tu as promis de faire", "Leurs heures, leurs goûts, leurs cachettes" };

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerMovement _player;
        [SerializeField, Tooltip("Sac, carte, journal, carnet, en grand.")] private Sprite[] _pictures = new Sprite[0];
        [SerializeField] private Sprite _rays;
        [SerializeField] private Sprite _glow;

        private RectTransform _root;
        private Image _shade;
        private Image _raysImage;
        private Image _halo;
        private Image _picture;
        private Text _name;
        private Text _detail;
        private Text _help;
        private readonly Image[] _sparks = new Image[SparkCount];
        private bool _closing;
        private float _calm;

        /// <summary>Un objet est à l'écran : la carte ne s'ouvre pas, le pêcheur ne bouge pas.</summary>
        public static bool Playing { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Playing = false;

        private void OnDisable() => Playing = false;

        /// <summary>Range l'objet (public pour les tests).</summary>
        public void Close() => _closing = true;

        private void Update()
        {
            if (Playing || !SaveManager.InGame) return;
            bool ready = MenuAccess.NotebookDue && !IntroScene.Playing && !DialogueBox.Busy && !_player.Locked && Time.timeScale > 0f;
            _calm = ready ? _calm + Time.unscaledDeltaTime : 0f;
            if (_calm > 0.3f) StartCoroutine(GiveNotebook());
        }

        private void LateUpdate()
        {
            if (Playing) _player.Locked = true;
        }

        private IEnumerator GiveNotebook()
        {
            var index = FindAnyObjectByType<FishIndex>();
            yield return Give(Item.Notebook, index != null ? index.Icon : null, MenuAccess.MarkNotebook);
            _player.Locked = false;
        }

        /// <summary>Montre l'objet, attend le joueur, puis l'envoie sur <paramref name="icon"/> ; <paramref name="landed"/> quand il y arrive.</summary>
        public IEnumerator Give(Item item, RectTransform icon, Action landed)
        {
            if (_root == null) BuildUi();
            Playing = true;
            _calm = 0f;
            _closing = false;
            _root.gameObject.SetActive(true);
            _picture.enabled = true;
            _picture.sprite = _pictures[(int)item];
            _name.text = Names[(int)item];
            _detail.text = Details[(int)item];
            var sound = FindAnyObjectByType<SoundDirector>();
            if (sound != null) sound.Play(SoundId.RareCatch);
            int opened = Time.frameCount;
            for (float t = 0f; !_closing; t += Time.unscaledDeltaTime)
            {
                Light(Mathf.Clamp01(t / 0.3f), t);
                Words(Mathf.Clamp01((t - 0.4f) / 0.25f), Mathf.Clamp01((t - 1f) / 0.3f));
                _picture.rectTransform.localScale = Vector3.one * Pop(t / Appear);
                _picture.rectTransform.anchoredPosition = Middle + new Vector2(0f, Mathf.Sin(t * 2.6f) * 10f);
                _picture.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 2.1f) * 2.3f);
                Sparks(Middle, (t - 0.15f) / 0.75f, 450f, SparkCount);
                bool clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
                if (t > Appear && Time.frameCount != opened && (clicked || PauseInput.ConfirmPressedThisFrame() || InteractInput.PressedThisFrame())) _closing = true;
                yield return null;
            }

            // Il tourbillonne jusqu'à sa place.
            Vector2 target = Place(icon);
            float small = item == Item.Map ? 0.35f : 0.2f;
            if (sound != null) sound.Play(SoundId.CardDeal);
            for (float t = 0f; t < Fly; t += Time.unscaledDeltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / Fly);
                Light(1f - Mathf.Clamp01(t / 0.35f), 3f);
                Words(1f - Mathf.Clamp01(t / 0.15f), 0f);
                _picture.rectTransform.anchoredPosition = Path(target, k);
                _picture.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, small, k);
                _picture.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -360f * k);
                Trail(target, k);
                yield return null;
            }

            Light(0f, 0f);
            _picture.enabled = false;
            landed?.Invoke();
            if (sound != null) sound.Play(SoundId.MenuConfirm);
            for (float t = 0f; t < Land; t += Time.unscaledDeltaTime)
            {
                // L'icône rebondit ; la carte, elle, se déplie.
                if (icon != null)
                {
                    icon.localScale = item == Item.Map
                        ? new Vector3(Mathf.Clamp(Pop(t / 0.4f), 0.03f, 1f), 1f, 1f)
                        : Vector3.one * (1f + 0.35f * Mathf.Exp(-t * 6f) * Mathf.Cos(t * 16f));
                }

                Sparks(target, t / Land, 170f, 16);
                yield return null;
            }

            if (icon != null) icon.localScale = Vector3.one;
            _root.gameObject.SetActive(false);
            Playing = false;
        }

        private static Vector2 Path(Vector2 target, float k) => Vector2.Lerp(Middle, target, k) + new Vector2(0f, Mathf.Sin(k * Mathf.PI) * 165f);

        /// <summary>Le milieu de l'icône, dans notre écran.</summary>
        private Vector2 Place(RectTransform icon)
        {
            if (icon == null) return new Vector2(-880f, -460f);
            var corners = new Vector3[4];
            Vector3 scale = icon.localScale;
            icon.localScale = Vector3.one;
            icon.GetWorldCorners(corners);
            icon.localScale = scale;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_root, (corners[0] + corners[2]) * 0.5f, null, out Vector2 local);
            return local;
        }

        private void Light(float k, float time)
        {
            _shade.color = new Color(0.02f, 0.03f, 0.08f, 0.72f * k);
            _halo.color = new Color(1f, 0.88f, 0.55f, 0.45f * k);
            _raysImage.color = new Color(1f, 0.84f, 0.43f, 0.8f * k);
            _raysImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -time * 14f);
        }

        private void Words(float k, float help)
        {
            _name.color = new Color(Gold.r, Gold.g, Gold.b, k);
            _detail.color = new Color(0.91f, 0.93f, 0.95f, k);
            _help.color = new Color(0.70f, 0.76f, 0.84f, help);
        }

        private void Sparks(Vector2 from, float k, float reach, int count)
        {
            for (int i = 0; i < SparkCount; i++)
            {
                bool on = i < count && k > 0f && k < 1f;
                _sparks[i].enabled = on;
                if (!on) continue;
                float angle = i * 2.399f, far = reach * (0.35f + 0.65f * (i * 37 % 10 / 10f)) * (1f - (1f - k) * (1f - k) * (1f - k));
                _sparks[i].rectTransform.anchoredPosition = from + new Vector2(Mathf.Cos(angle) * far, Mathf.Sin(angle) * far * 0.8f - 60f * k * k);
                _sparks[i].color = new Color(1f, i % 3 == 0 ? 0.96f : 0.84f, i % 3 == 0 ? 0.85f : 0.40f, 1f - k);
            }
        }

        private void Trail(Vector2 target, float k)
        {
            for (int i = 0; i < SparkCount; i++)
            {
                float behind = k - 0.05f * (i + 1);
                _sparks[i].enabled = i < 6 && behind > 0f;
                if (!_sparks[i].enabled) continue;
                _sparks[i].rectTransform.anchoredPosition = Path(target, behind) + new Vector2(i * 13 % 19 - 9f, i * 7 % 17 - 8f);
                _sparks[i].color = new Color(1f, 0.84f, 0.40f, 0.6f - i * 0.09f);
            }
        }

        /// <summary>De 0 à 1, en dépassant un peu avant de revenir.</summary>
        private static float Pop(float k)
        {
            if (k <= 0f) return 0f;
            if (k >= 1f) return 1f;
            float b = k - 1f;
            return 1f + 2.4f * b * b * b + 1.4f * b * b;
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Objet reçu - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 14;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _root = canvasObject.GetComponent<RectTransform>();

            _shade = UiFactory.Plain(_root, "Ombre", Color.clear);
            UiFactory.Stretch(_shade.rectTransform);
            _halo = Picture("Halo", _glow, new Vector2(900f, 900f));
            _raysImage = Picture("Rayons", _rays, new Vector2(1024f, 1024f));
            _picture = Picture("Objet", null, new Vector2(PictureSize, PictureSize));
            _name = Line("Nom", 64, -225f, 80f);
            UiFactory.Bold(_name);
            _detail = Line("Détail", 36, -290f, 50f);
            _help = Line("Aide", 28, -395f, 44f);
            _help.text = "Clic ou Espace : continuer";
            for (int i = 0; i < SparkCount; i++)
            {
                _sparks[i] = UiFactory.Plain(_root, "Étincelle", Color.white);
                float size = 6f + i % 3 * 3f;
                UiFactory.Center(_sparks[i].rectTransform, Vector2.zero, new Vector2(size, size));
                _sparks[i].enabled = false;
            }

            Image Picture(string name, Sprite sprite, Vector2 size)
            {
                Image image = UiFactory.Plain(_root, name, Color.white);
                image.sprite = sprite;
                image.raycastTarget = false;
                UiFactory.Center(image.rectTransform, Middle, size);
                return image;
            }

            Text Line(string name, int size, float y, float height)
            {
                Text text = UiFactory.Label(_root, name, size, TextAnchor.MiddleCenter, Color.white);
                UiFactory.Center(text.rectTransform, new Vector2(0f, y), new Vector2(1500f, height));
                return text;
            }
        }
    }
}
