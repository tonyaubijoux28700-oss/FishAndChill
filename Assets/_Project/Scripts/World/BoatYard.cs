using FishAndChill.Story;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le chantier d'Ingrid, dans les fjords : la barque avance d'une étape par commande (<see cref="BoatRebuild"/>) et le pot de
    /// goudron fume ; finie, elle quitte ses tréteaux le jour pour faire le tour du fjord sous sa voile, et y revient la nuit.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class BoatYard : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField, Tooltip("Les images de chaque étape, à la suite (la dernière étape : tréteaux vides).")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Images par étape.")] private int _framesPerStage = 4;
        [SerializeField] private Sprite[] _sailing = new Sprite[0];
        [SerializeField, Tooltip("Centre du tour du fjord, dans le monde.")] private Vector2 _loopCenter;
        [SerializeField, Tooltip("Demi-largeur et demi-hauteur du tour, en cases.")] private Vector2 _loopSize = new Vector2(5f, 3.5f);
        [SerializeField, Tooltip("Secondes pour un tour complet.")] private float _loopSeconds = 90f;
        [SerializeField] private float _framesPerSecond = 4f;

        private SpriteRenderer _renderer;
        private SpriteRenderer _boat;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            var go = new GameObject("Barque d'Ingrid sous voile");
            go.transform.SetParent(transform, false);
            _boat = go.AddComponent<SpriteRenderer>();
            _boat.sortingOrder = 10;
            _boat.spriteSortPoint = SpriteSortPoint.Pivot;
            _boat.enabled = false;
        }

        private void Update()
        {
            if (_frames.Length == 0 || (_map != null && _map.CurrentRegion != _region)) return;
            int stages = _frames.Length / Mathf.Max(1, _framesPerStage);
            int frame = (int)(Time.time * _framesPerSecond) % Mathf.Max(1, _framesPerStage);
            bool day = _cycle == null || _cycle.LampLight < 0.3f;
            bool sailing = BoatRebuild.Ready && day && _sailing.Length > 0;
            // Finie : sur ses tréteaux la nuit, partie naviguer le jour (tréteaux vides, la dernière étape).
            int stage = sailing ? stages - 1 : Mathf.Min(BoatRebuild.Built, stages - 2);
            _renderer.sprite = _frames[Mathf.Clamp(stage * _framesPerStage + frame, 0, _frames.Length - 1)];

            _boat.enabled = sailing;
            if (!sailing) return;
            float angle = Time.time * Mathf.PI * 2f / Mathf.Max(1f, _loopSeconds);
            Vector2 at = _loopCenter + new Vector2(Mathf.Cos(angle) * _loopSize.x, Mathf.Sin(angle) * _loopSize.y);
            _boat.flipX = Mathf.Sin(angle) > 0f;   // proue à droite dessinée : elle file vers la gauche en haut du tour
            _boat.sprite = _sailing[(int)(Time.time * _framesPerSecond) % _sailing.Length];
            _boat.transform.position = new Vector3(Mathf.Round(at.x * 32f) / 32f, Mathf.Round(at.y * 32f) / 32f, 0f);
        }
    }
}
