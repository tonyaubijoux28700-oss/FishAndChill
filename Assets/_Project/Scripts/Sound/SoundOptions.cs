using UnityEngine;

namespace FishAndChill.Sound
{
    /// <summary>Volume de la musique, réglé dans le menu pause et retenu d'une partie à l'autre (en plus du volume général).</summary>
    public static class SoundOptions
    {
        private const string MusicKey = "options.musique";
        private static float? _music;

        public static float Music
        {
            get => _music ??= PlayerPrefs.GetFloat(MusicKey, 0.6f);
            set
            {
                _music = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(MusicKey, _music.Value);
                PlayerPrefs.Save();
            }
        }
    }
}
