using System.Collections;
using FishAndChill.Collection;
using FishAndChill.Player;
using FishAndChill.Sound;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Une carte reçue en main propre, en grand au milieu de l'écran : elle se retourne, flotte, et on la range d'un clic ou
    /// d'Espace. Rien n'est ajouté à l'album ici : c'est la scène qui l'appelle qui décide.
    /// </summary>
    public sealed class CardGift : MonoBehaviour
    {
        private const float Appear = 0.45f;
        private const float Leave = 0.25f;

        [SerializeField] private UiSkin _skin;
        [SerializeField] private PlayerProgress _progress;

        private GameObject _overlay;
        private Image _shade;
        private Image _halo;
        private Text _caption;
        private CardView _card;
        private bool _closing;

        public bool IsOpen => _overlay != null && _overlay.activeSelf;

        /// <summary>Range la carte (public pour les tests).</summary>
        public void Close() => _closing = true;

        public IEnumerator Show(CardCatalog.Card card, string caption)
        {
            if (_overlay == null) BuildUi();
            _card.ShowFace(card, false);
            _caption.text = caption;
            _halo.color = card.Rarity.DisplayColor();
            _closing = false;
            _overlay.SetActive(true);
            var sound = FindAnyObjectByType<SoundDirector>();
            if (sound != null) sound.Play(SoundId.RareCatch);
            int opened = Time.frameCount;
            for (float t = 0f; !_closing; t += Time.unscaledDeltaTime)
            {
                float k = Mathf.Clamp01(t / Appear);
                Draw(k, t);
                bool clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
                if (k >= 1f && Time.frameCount != opened && (clicked || PauseInput.ConfirmPressedThisFrame() || InteractInput.PressedThisFrame())) _closing = true;
                yield return null;
            }

            for (float t = 0f; t < Leave; t += Time.unscaledDeltaTime)
            {
                Draw(1f - t / Leave, 0f);
                yield return null;
            }

            _overlay.SetActive(false);
        }

        private void Draw(float k, float time)
        {
            float eased = 1f - (1f - k) * (1f - k);
            _shade.color = new Color(0.02f, 0.03f, 0.08f, 0.72f * k);
            Color glow = _halo.color;
            _halo.color = new Color(glow.r, glow.g, glow.b, k * (0.35f + 0.08f * Mathf.Sin(time * 2.4f)));
            _card.Root.localScale = new Vector3(Mathf.Max(0.04f, eased), 0.6f + 0.4f * eased, 1f);
            _card.Root.anchoredPosition = new Vector2(0f, 70f + Mathf.Sin(time * 2.6f) * 9f);
            _caption.color = new Color(1f, 0.84f, 0.42f, k);
        }

        private void BuildUi()
        {
            UiFactory.UseSkin(_skin);
            var canvasObject = new GameObject("Carte reçue - Interface", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 14;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            _shade = UiFactory.Plain(canvasObject.GetComponent<RectTransform>(), "Ombre", Color.clear);
            _overlay = _shade.gameObject;
            UiFactory.Stretch(_shade.rectTransform);
            CardCatalog catalog = _progress.CardCatalog;
            _halo = UiFactory.Plain(_shade.rectTransform, "Halo", Color.clear);
            _halo.sprite = catalog.Glow;
            UiFactory.Center(_halo.rectTransform, new Vector2(0f, 70f), new Vector2(1000f, 1100f));
            _card = new CardView(_shade.rectTransform, "Carte", catalog, 7f);
            _caption = UiFactory.Label(_shade.rectTransform, "Légende", 46, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Bold(_caption);
            UiFactory.Center(_caption.rectTransform, new Vector2(0f, -355f), new Vector2(1500f, 70f));
            Text help = UiFactory.Label(_shade.rectTransform, "Aide", 28, TextAnchor.MiddleCenter, new Color(0.80f, 0.84f, 0.90f));
            help.text = "Clic ou Espace : continuer";
            UiFactory.Center(help.rectTransform, new Vector2(0f, -430f), new Vector2(1200f, 44f));
            _overlay.SetActive(false);
        }
    }
}
