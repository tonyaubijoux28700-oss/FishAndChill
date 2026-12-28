using System;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Deux rideaux rouges qui se ferment puis se rouvrent sur autre chose (le dressing, le tirage de la machine à capsules).
    /// L'appelant bloque le joueur ; ce qu'il faut changer se fait rideau fermé.
    /// </summary>
    public sealed class CurtainWipe : MonoBehaviour
    {
        private const float HalfSeconds = 0.28f;

        [SerializeField] private Sprite _curtain;

        private static CurtainWipe _instance;
        private RectTransform _left, _right;
        private Action _middle;
        private float _time = -1f;

        /// <summary>Les rideaux bougent : les écrans n'écoutent pas les touches.</summary>
        public static bool Playing => _instance != null && _instance._time >= 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => _instance = null;

        private void Awake() => _instance = this;

        private void Start()
        {
            var canvas = new GameObject("Rideaux", typeof(Canvas), typeof(CanvasScaler)).GetComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30;
            _left = Half(canvas.GetComponent<RectTransform>(), _curtain, 1f);
            _right = Half(canvas.GetComponent<RectTransform>(), _curtain, -1f);
            Set(0f);
        }

        private static RectTransform Half(RectTransform parent, Sprite curtain, float flip)
        {
            Image image = UiFactory.Plain(parent, "Rideau", Color.white);
            image.sprite = curtain;
            image.rectTransform.localScale = new Vector3(flip, 1f, 1f);
            image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
            return image.rectTransform;
        }

        /// <summary>Ferme les rideaux, exécute <paramref name="middle"/>, les rouvre. Sans effet s'ils bougent déjà.</summary>
        public static void Play(Action middle)
        {
            if (Playing) return;
            if (_instance == null)
            {
                middle();
                return;
            }

            _instance._middle = middle;
            _instance._time = 0f;
        }

        private void Update()
        {
            if (_time < 0f) return;
            _time += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (_time >= HalfSeconds && _middle != null)
            {
                Action middle = _middle;
                _middle = null;
                middle();
            }

            Set(Mathf.SmoothStep(0f, 1f, 1f - Mathf.Abs(_time / HalfSeconds - 1f)));
            if (_time >= HalfSeconds * 2f) _time = -1f;
        }

        /// <summary>0 : ouverts (hors de l'écran), 1 : fermés.</summary>
        private void Set(float closed)
        {
            _left.gameObject.SetActive(closed > 0f);
            _right.gameObject.SetActive(closed > 0f);
            _left.anchorMin = new Vector2(closed * 0.505f - 0.505f, 0f);
            _left.anchorMax = new Vector2(closed * 0.505f, 1f);
            _right.anchorMin = new Vector2(1f - closed * 0.505f, 0f);
            _right.anchorMax = new Vector2(1.505f - closed * 0.505f, 1f);
        }
    }
}
