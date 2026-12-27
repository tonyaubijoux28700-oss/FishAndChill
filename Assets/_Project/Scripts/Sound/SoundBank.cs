using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.Sound
{
    /// <summary>Tous les sons du jeu et leurs volumes (<c>Data/Sons.asset</c>, écrit par <c>SoundSetup</c>).</summary>
    public sealed class SoundBank : ScriptableObject
    {
        [SerializeField] private SoundCue[] _cues = new SoundCue[0];
        [SerializeField] private ZoneAmbience[] _zones = new ZoneAmbience[0];
        [SerializeField] private VillagerVoice[] _voices = new VillagerVoice[0];

        [Header("Boucles et ambiance")]
        [SerializeField] private AudioClip _reel;
        [SerializeField, Range(0f, 1f)] private float _reelVolume = 0.5f;
        [SerializeField, Tooltip("Vagues séparées, mêlées au hasard pour faire une mer continue.")] private AudioClip[] _waves = new AudioClip[0];
        [SerializeField, Range(0f, 1f)] private float _wavesVolume = 0.5f;
        [SerializeField] private AudioClip _rain;
        [SerializeField, Range(0f, 1f)] private float _rainVolume = 0.5f;
        [SerializeField] private AudioClip _crickets;
        [SerializeField, Range(0f, 1f)] private float _cricketsVolume = 0.4f;
        [SerializeField, Tooltip("Vent en boucle (Banquise, fjords, côtes arides).")] private AudioClip _wind;
        [SerializeField, Range(0f, 1f)] private float _windVolume = 0.4f;
        [SerializeField, Tooltip("Chants d'oiseaux en boucle, le jour.")] private AudioClip _birds;
        [SerializeField, Range(0f, 1f)] private float _birdsVolume = 0.4f;
        [SerializeField, Tooltip("Grotte de Chiyo : souffle sourd et gouttes, en boucle.")] private AudioClip _cave;
        [SerializeField, Range(0f, 1f)] private float _caveVolume = 0.5f;
        [SerializeField, Tooltip("Aquarium : bulles des bassins, deux boucles mêlées.")] private AudioClip[] _bubbles = new AudioClip[0];
        [SerializeField, Range(0f, 1f)] private float _bubblesVolume = 0.3f;
        [SerializeField, Tooltip("Voyage : l'étrave du voilier qui fend l'eau.")] private AudioClip _hull;
        [SerializeField, Range(0f, 1f)] private float _hullVolume = 0.6f;

        [Header("Musique")]
        [SerializeField] private AudioClip _music;
        [SerializeField, Range(0f, 1f)] private float _musicVolume = 0.6f;
        [SerializeField, Min(0f), Tooltip("Silence entre deux passages de la musique, en secondes.")] private float _musicPause = 40f;

        private static readonly VillagerVoice DefaultVoice = new VillagerVoice(string.Empty, 1.25f, 0.11f);
        private static readonly ZoneAmbience Default = new ZoneAmbience(string.Empty, 1f, 0.5f, false);

        public AudioClip Reel => _reel;
        public float ReelVolume => _reelVolume;
        public IReadOnlyList<AudioClip> Waves => _waves;
        public float WavesVolume => _wavesVolume;
        public AudioClip Rain => _rain;
        public float RainVolume => _rainVolume;
        public AudioClip Crickets => _crickets;
        public float CricketsVolume => _cricketsVolume;
        public AudioClip Wind => _wind;
        public float WindVolume => _windVolume;
        public AudioClip Birds => _birds;
        public float BirdsVolume => _birdsVolume;
        public AudioClip Cave => _cave;
        public float CaveVolume => _caveVolume;
        public IReadOnlyList<AudioClip> Bubbles => _bubbles;
        public float BubblesVolume => _bubblesVolume;
        public AudioClip Hull => _hull;
        public float HullVolume => _hullVolume;
        public AudioClip Music => _music;
        public float MusicVolume => _musicVolume;
        public float MusicPause => _musicPause;

        public SoundCue Cue(SoundId id)
        {
            foreach (SoundCue cue in _cues)
            {
                if (cue != null && cue.Id == id) return cue;
            }

            return null;
        }

        /// <summary>La voix de celui qui parle (nom du bandeau) ; une voix moyenne pour un inconnu.</summary>
        public VillagerVoice Voice(string speaker)
        {
            foreach (VillagerVoice voice in _voices)
            {
                if (voice != null && voice.Speaker == speaker) return voice;
            }

            return DefaultVoice;
        }

        public bool HasVoice(string speaker) => Voice(speaker) != DefaultVoice;

        public ZoneAmbience Ambience(string zoneId)
        {
            foreach (ZoneAmbience zone in _zones)
            {
                if (zone != null && zone.ZoneId == zoneId) return zone;
            }

            return Default;
        }
    }
}
