using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le kookaburra perché sur le poste de secours : il guette, penche la tête, éclate de rire de temps en temps, et chaque fois
    /// que Lachlan parle. La nuit, il se tait. Muet pour l'instant.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class LaughingBird : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField, Tooltip("Celui dont il se moque.")] private Villager _victim;
        [SerializeField, Tooltip("0 guette, 1 penche la tête, 2 et 3 il rit.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Toutes les combien de secondes il rit, et combien de temps.")] private Vector2 _laughs = new Vector2(14f, 2.6f);

        private SpriteRenderer _renderer;
        private DayNightCycle _cycle;

        /// <summary>Il est en train de rire.</summary>
        public bool Laughing { get; private set; }

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _cycle = FindAnyObjectByType<DayNightCycle>();
        }

        private void Update()
        {
            if (_frames.Length < 4 || (_map != null && _map.CurrentRegion != _region)) return;
            float t = Time.time;
            bool night = _cycle != null && DayCycleMath.LampLevel(_cycle.Hour) > 0.5f;
            Laughing = !night && ((_victim != null && _victim.IsTalking) || Mathf.Repeat(t, _laughs.x) < _laughs.y);
            _renderer.sprite = _frames[Laughing ? 2 + (int)(t * 8f) % 2 : Mathf.Repeat(t, 4.7f) < 1.1f ? 1 : 0];
        }
    }
}
