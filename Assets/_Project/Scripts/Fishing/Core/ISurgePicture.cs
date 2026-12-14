using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>Une image qui recouvre l'écran quand une légende surgit, redessinée au fil du temps (0 à 1, comme dans
    /// <see cref="LegendSurgeMath"/>), de la taille de <see cref="SurgeCloud"/>.</summary>
    public interface ISurgePicture
    {
        /// <summary>L'image, y depuis le bas.</summary>
        Color32[] Pixels { get; }

        void Paint(float t);
    }
}
