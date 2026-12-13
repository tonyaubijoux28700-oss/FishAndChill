using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le bocal de la Dr Hina Teva, sur son bureau : il se remplit à mesure qu'on lui rapporte des bestioles en double
    /// (<see cref="CritterStudy.Jar"/>). Posé par <c>LabJarSetup</c>.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class LabJar : MonoBehaviour
    {
        [SerializeField, Tooltip("Du bocal vide au bocal plein.")] private Sprite[] _levels = new Sprite[0];

        private SpriteRenderer _renderer;
        private PlayerProgress _progress;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _progress = FindAnyObjectByType<PlayerProgress>();
        }

        private void Update()
        {
            if (_progress == null || _levels.Length == 0) return;
            int level = Mathf.Clamp(_progress.Critters.Jar * (_levels.Length - 1) / CritterStudy.JarSize, 0, _levels.Length - 1);
            if (_renderer.sprite != _levels[level]) _renderer.sprite = _levels[level];
        }
    }
}
