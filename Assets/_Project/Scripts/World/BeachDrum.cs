using FishAndChill.Villagers;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le tambour « bodu beru » de Yassir, posé devant le bar de plage : ses mains frappent quand il est derrière et qu'on ne lui parle
    /// pas, par petits airs coupés de silences ; sinon le tambour attend tout seul.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class BeachDrum : MonoBehaviour
    {
        [SerializeField] private Villager _player;
        [SerializeField, Tooltip("Sa place, derrière le tambour.")] private Vector2 _seat;
        [SerializeField] private Sprite _silent;
        [SerializeField, Tooltip("Les mains qui frappent tour à tour.")] private Sprite[] _beating = new Sprite[0];

        // Une mesure de seize temps : image des mains à chaque temps (0 gauche, 2 droite, 1 et 3 mains levées).
        private static readonly int[] Rhythm = { 0, 1, 2, 3, 0, 2, 3, 3, 0, 1, 2, 0, 2, 0, 2, 3 };
        private const float BeatsPerSecond = 7f;
        private const int BarsPlayed = 5;   // cinq mesures, puis deux de repos
        private const int BarsInAll = 7;

        private SpriteRenderer _renderer;

        private void Start() => _renderer = GetComponent<SpriteRenderer>();

        private void Update()
        {
            bool seated = _player != null && !_player.IsHome && !_player.IsTalking && Vector2.Distance(_player.transform.position, _seat) < 0.2f;
            int beat = (int)(Time.time * BeatsPerSecond) % (Rhythm.Length * BarsInAll);
            bool playing = seated && _beating.Length > 0 && beat < Rhythm.Length * BarsPlayed;
            _renderer.sprite = playing ? _beating[Rhythm[beat % Rhythm.Length] % _beating.Length] : _silent;
        }
    }
}
