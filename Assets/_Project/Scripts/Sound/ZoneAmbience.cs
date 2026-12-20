using System;
using UnityEngine;

namespace FishAndChill.Sound
{
    /// <summary>L'ambiance sonore d'une zone : force des vagues, des grillons la nuit, du vent, des oiseaux le jour, et musique ou non.</summary>
    [Serializable]
    public sealed class ZoneAmbience
    {
        [SerializeField] private string _zoneId;
        [SerializeField, Range(0f, 1f)] private float _waves = 1f;
        [SerializeField, Range(0f, 1f)] private float _crickets = 1f;
        [SerializeField, Range(0f, 1f)] private float _wind;
        [SerializeField, Range(0f, 1f)] private float _birds;
        [SerializeField] private bool _music;

        public ZoneAmbience()
        {
        }

        public ZoneAmbience(string zoneId, float waves, float crickets, bool music)
        {
            _zoneId = zoneId;
            _waves = waves;
            _crickets = crickets;
            _music = music;
        }

        public ZoneAmbience(string zoneId, float waves, float crickets, bool music, float wind, float birds)
            : this(zoneId, waves, crickets, music)
        {
            _wind = wind;
            _birds = birds;
        }

        public string ZoneId => _zoneId;
        public float Waves => _waves;
        public float Crickets => _crickets;
        public bool Music => _music;
        public float Wind => _wind;
        public float Birds => _birds;
    }
}
