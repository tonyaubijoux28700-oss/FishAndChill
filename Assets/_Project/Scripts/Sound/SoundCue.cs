using System;
using UnityEngine;

namespace FishAndChill.Sound
{
    /// <summary>Un bruitage : ses variantes (tirées au hasard, jamais deux fois la même de suite), son volume et sa hauteur.</summary>
    [Serializable]
    public sealed class SoundCue
    {
        [SerializeField] private SoundId _id;
        [SerializeField] private AudioClip[] _clips = new AudioClip[0];
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;
        [SerializeField, Tooltip("Hauteur du son, tirée entre ces deux valeurs (1 = telle quelle).")]
        private Vector2 _pitch = Vector2.one;

        public SoundCue()
        {
        }

        public SoundCue(SoundId id, float volume, Vector2 pitch, params AudioClip[] clips)
        {
            _id = id;
            _volume = volume;
            _pitch = pitch;
            _clips = clips;
        }

        public SoundId Id => _id;
        public AudioClip[] Clips => _clips;
        public float Volume => _volume;
        public Vector2 Pitch => _pitch;
    }
}
