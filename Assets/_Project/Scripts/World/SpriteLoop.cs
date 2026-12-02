using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>Fait défiler des images en boucle sur un SpriteRenderer (la mer autour du haut du phare…).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteLoop : MonoBehaviour
    {
        [SerializeField] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Min(0.02f)] private float _frameTime = 0.3f;

        private SpriteRenderer _renderer;

        private void Awake() => _renderer = GetComponent<SpriteRenderer>();

        private void Update()
        {
            if (_frames.Length == 0 || !_renderer.isVisible) return;
            _renderer.sprite = _frames[Mathf.FloorToInt(Time.time / _frameTime) % _frames.Length];
        }
    }
}
