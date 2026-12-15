using System;
using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>Ce qui fait bouger une pièce d'une bête.</summary>
    public enum BeastMove
    {
        /// <summary>Suit seulement l'ondulation du corps.</summary>
        Still,
        /// <summary>Tourne autour de son attache, de plus en plus vers le bout si elle est souple (nageoire, rame, bras, pince).</summary>
        Swing,
        /// <summary>S'écrase vers son attache, comme une queue qui bat vers nous.</summary>
        Fold,
        /// <summary>Mâchoire du bas : s'ouvre et se ferme autour de sa charnière.</summary>
        Jaw,
        /// <summary>Pupille : glisse dans l'oeil.</summary>
        Gaze,
        /// <summary>Paupière : descend sur l'oeil.</summary>
        Lid,
        /// <summary>Éclair : n'apparaît qu'un court moment à chaque battement (<see cref="BeastPart.Flex"/> : part du temps où il se voit).</summary>
        Spark,
    }

    /// <summary>
    /// Une pièce d'une bête animée : son dessin (pixels, y depuis le bas) et sa façon de bouger. Les pièces se superposent dans
    /// l'ordre de la liste. Découpées par <c>Editor/BeastCutter</c>, assemblées par <see cref="BeastPainter"/>.
    /// </summary>
    [Serializable]
    public sealed class BeastPart
    {
        public string Name;
        public RectInt Area;
        /// <summary>Non enregistré : relu dans la planche de <see cref="BeastRig"/>.</summary>
        [NonSerialized] public Color32[] Pixels;
        public BeastMove Move;
        /// <summary>L'attache (ou la charnière, ou le centre de l'oeil).</summary>
        public Vector2 Pivot;
        /// <summary>Degrés pour un battement ou une mâchoire ; part écrasée (0 à 1) pour un repli ; pixels pour un regard.</summary>
        public float Amount;
        /// <summary>Battements par battement du corps, et décalage (radians).</summary>
        public float Rate = 1f;
        public float Phase;
        /// <summary>0 = raide, 1 = ne plie qu'au bout. Mâchoire : part de sa longueur où se voit le fond de la gueule.</summary>
        public float Flex;
        /// <summary>Retard du bout sur la base (radians) : petit pour une nageoire, grand pour un tentacule.</summary>
        public float Lag;
        public float Length = 1f;
        /// <summary>Mâchoire : angle au repos (gueule fermée = 0 quand elle est dessinée fermée), et largeur du pli de la gorge.</summary>
        public float Rest;
        public float Soft;
        /// <summary>Mâchoire portée par un membre raide (le doigt d'une pince au bout d'un bras) : l'attache de ce membre et ses
        /// degrés ; elle suit son battement (<see cref="Rate"/>, <see cref="Phase"/>). 0 degré : elle ne suit rien.</summary>
        public Vector2 Carrier;
        public float Carry;
        /// <summary>Corps de serpent : cette pièce ne se courbe pas, elle est portée par l'échine au point <see cref="Anchor"/> (patte, tête)
        /// et prend la part <see cref="Turn"/> de sa pente.</summary>
        public bool Held;
        public Vector2 Anchor;
        public float Turn;
    }
}
