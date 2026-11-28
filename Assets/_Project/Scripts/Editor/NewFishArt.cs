using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Poissons ajoutés ensuite qui ne se dessinent pas de profil : la raie-guitare géante et le requin-tapis barbu, vus de dessus comme les autres
    /// raies (<see cref="RayArt.GiantGuitarfish"/>). Les autres poissons ajoutés sont dans <see cref="NewDetailedFishArt"/>
    /// et <see cref="SharkArt"/>.
    /// </summary>
    public static class NewFishArt
    {
        public static bool TryGet(string id, out Color[,] pixels)
        {
            pixels = id == "glaucostegus-typus" ? RayArt.GiantGuitarfish() : id == "eucrossorhinus-dasypogon" ? RayArt.TasselledWobbegong() : null;
            return pixels != null;
        }
    }
}
