using System;

namespace FishAndChill.Collection
{
    /// <summary>L'ondulation du corps entier : le corps reste calme autour de <see cref="Center"/>, la queue et la tête bougent.</summary>
    [Serializable]
    public struct BodyWave
    {
        public float Center;
        public float Tail;
        public float Head;
        /// <summary>Radians de décalage sur toute la longueur.</summary>
        public float Lag;
        /// <summary>Recul de la queue vers le corps quand elle bat vers nous (pixels).</summary>
        public float Squeeze;

        /// <summary>Corps de serpent (<see cref="SerpentCurve"/>) : hauteur de la vague qui descend de la tête à la queue ; 0 pour les autres
        /// bêtes. <see cref="Center"/> est alors le museau.</summary>
        public float Coil;
        /// <summary>Longueur d'une vague, hauteur de la ligne de nage, et point de départ de la vague dans le dessin (radians).</summary>
        public float Period;
        public float Axis;
        public float Phase;
        /// <summary>Jusqu'où le dessin s'écarte de l'échine, gueule ouverte comprise.</summary>
        public float Girth;
        /// <summary>Longueur de la tête, qui ne se courbe pas : la vague ne commence qu'après. 0 : elle naît déjà dans la tête.</summary>
        public float Neck;

        /// <summary>Méduse : part de sa largeur que la cloche perd quand elle se serre pour avancer (0 pour les autres bêtes), autour de
        /// <see cref="Axis"/>. <see cref="Mouth"/> : l'ouverture de la cloche ; devant elle s'allonge, derrière la poussée descend les tentacules.</summary>
        public float Pulse;
        public float Mouth;
    }
}
