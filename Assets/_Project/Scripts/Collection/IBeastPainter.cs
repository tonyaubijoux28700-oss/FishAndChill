using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>Dessine une bête dans une pose : l'adulte (<see cref="BeastPainter"/>) ou son petit (<see cref="YoungPainter"/>).</summary>
    public interface IBeastPainter
    {
        int Width { get; }
        int Height { get; }
        Color32[] Result { get; }
        void Paint(BeastPose pose);
    }
}
