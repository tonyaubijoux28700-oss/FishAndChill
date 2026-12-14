using System;
using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Comment le dessin de l'adulte se déforme pour donner son petit : d'où vient chaque colonne, et de combien elle s'étire en
    /// hauteur. Calculé par <c>Editor/BabyArt</c>, rejoué à chaque image par <see cref="YoungPainter"/>. Tout est compté tête à
    /// droite, dans le dessin de l'adulte sans ses bords vides (y depuis le bas).
    /// </summary>
    [Serializable]
    public sealed class YoungShape
    {
        /// <summary>Vide ajouté tout autour du petit, et finesse de la moyenne (points par pixel dans chaque sens).</summary>
        public const int Margin = 18;
        public const int Fine = 3;

        /// <summary>Taille du petit, tête à droite.</summary>
        public Vector2Int Size;
        /// <summary>Colonne de l'adulte et étirement en hauteur, pour chaque point d'une ligne du petit (marges comprises).</summary>
        public float[] Columns = new float[0];
        public float[] Stretch = new float[0];
        /// <summary>Hauteur du bas du petit et pas d'un pixel, dans le dessin déformé ; milieux du dessin déformé et de l'adulte.</summary>
        public float RowStart;
        public float RowStep;
        public float WarpedMiddle;
        public float AdultMiddle;
        /// <summary>Dessin vu de dessus, tête en haut : tourné pour la déformation, puis remis droit.</summary>
        public bool HeadUp;
        /// <summary>Les yeux dans le dessin entier de l'adulte, leur rayon dans le petit, et leur couleur.</summary>
        public Vector2[] Eyes = new Vector2[0];
        public int EyeRadius;
        public Color Iris;
        /// <summary>La couleur des paupières : celle de la peau autour des yeux.</summary>
        public Color Lid;
    }
}
