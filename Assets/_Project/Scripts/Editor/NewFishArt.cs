using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Poissons ajoutés ensuite qui ne se dessinent pas de profil : la raie-guitare géante, vue de dessus comme les autres
    /// raies (<see cref="RayArt.GiantGuitarfish"/>). Les autres poissons ajoutés sont dans <see cref="NewDetailedFishArt"/>
    /// et <see cref="SharkArt"/>.
    /// </summary>
    public static class NewFishArt
    {
        public static bool TryGet(string id, out Color[,] pixels)
        {
            pixels = id == "glaucostegus-typus" ? RayArt.GiantGuitarfish() : null;
            return pixels != null;
        }
    }
}
