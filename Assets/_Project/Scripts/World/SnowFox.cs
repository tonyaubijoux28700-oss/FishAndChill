using System.Collections.Generic;
using FishAndChill.Player;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>Le renard polaire qui rôde autour du séchoir à poissons (<see cref="FoxRaid"/>).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SnowFox : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private PlayerMovement _player;
        [SerializeField, Tooltip("Tête vers la droite : debout, assis, deux pas avec un poisson, deux pas sans.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Ses cachettes, dans le monde.")] private List<Vector2> _dens = new List<Vector2>();

        private SpriteRenderer _renderer;
        private FoxRaid _raid;

        /// <summary>Ce que fait le renard (pour les essais).</summary>
        public FoxRaid Raid => _raid;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.enabled = false;
            if (_map == null || _player == null || _frames.Length < 6 || _dens.Count == 0) enabled = false;
            else _raid = new FoxRaid(transform.position, _dens, 71);
        }

        private void Update()
        {
            if (_map.CurrentRegion != _region || InteriorBuilding.Occupied != null) return;
            _raid.Step(Time.deltaTime, _player.transform.position);
            float alpha = _raid.Visibility;
            _renderer.enabled = alpha > 0.02f;
            if (!_renderer.enabled) return;
            int step = (int)(Time.time * (_raid.Current == FoxRaid.Mood.Fleeing ? 11f : 6f)) % 2;
            _renderer.sprite = _frames[_raid.Current == FoxRaid.Mood.Watching ? (Time.time % 7f < 0.8f ? 0 : 1) : (_raid.HasFish ? 2 : 4) + step];
            _renderer.flipX = _raid.FacesLeft;
            _renderer.color = new Color(1f, 1f, 1f, alpha);
            transform.position = _raid.Position;
        }
    }
}
