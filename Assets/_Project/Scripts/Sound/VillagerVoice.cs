using System;
using UnityEngine;

namespace FishAndChill.Sound
{
    /// <summary>La voix d'un habitant : les mêmes syllabes pour tous, plus ou moins aiguës et rapprochées.</summary>
    [Serializable]
    public sealed class VillagerVoice
    {
        [SerializeField] private string _speaker;
        [SerializeField, Tooltip("Hauteur : 1 = la voix d'homme enregistrée, 2 = une voix d'enfant.")] private float _pitch = 1.2f;
        [SerializeField, Tooltip("Secondes entre deux syllabes au moins.")] private float _gap = 0.11f;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        public VillagerVoice()
        {
        }

        public VillagerVoice(string speaker, float pitch, float gap, float volume = 1f)
        {
            _speaker = speaker;
            _pitch = pitch;
            _gap = gap;
            _volume = volume;
        }

        /// <summary>Le nom affiché dans le bandeau du dialogue.</summary>
        public string Speaker => _speaker;
        public float Pitch => _pitch;
        public float Gap => _gap;
        public float Volume => _volume;
    }
}
