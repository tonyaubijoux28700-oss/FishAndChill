using System;
using UnityEngine;

namespace FishAndChill.Player
{
    /// <summary>
    /// Ce qu'un habitant porte en plus d'une apparence de pêcheur (<see cref="CharacterLook"/>), dessiné par
    /// <see cref="CharacterPainter"/> dans les 4 directions avec le même pas : barbe, bonnet à pompon, jupe ou robe,
    /// pantalon long et bottes, lunettes, fleur dans les cheveux, foulard d'ama noué (avec ses deux signes porte-bonheur), parka à capuche de fourrure, tresses, taille d'enfant. Une couleur à alpha 0 = absent.
    /// </summary>
    [Serializable]
    public sealed class NpcExtras
    {
        public Color Beard;
        public Color Beanie;
        public Color Skirt;
        public Color Pants;
        public Color HairFlower;
        public Color Headscarf;
        public Color Jacket;
        public Color Beret;
        public Color Apron;
        public Color ConicalHat;
        public Color Robe;
        public Color Parka;
        public Color Braids;
        public bool Glasses;
        public bool Child;

        public bool HasBeard => Beard.a > 0f;
        public bool HasBeanie => Beanie.a > 0f;
        public bool HasSkirt => Skirt.a > 0f;
        public bool HasPants => Pants.a > 0f;
        public bool HasHairFlower => HairFlower.a > 0f;
        public bool HasHeadscarf => Headscarf.a > 0f;
        public bool HasJacket => Jacket.a > 0f;
        public bool HasBeret => Beret.a > 0f;
        public bool HasApron => Apron.a > 0f;
        public bool HasConicalHat => ConicalHat.a > 0f;
        public bool HasRobe => Robe.a > 0f;
        public bool HasParka => Parka.a > 0f;
        public bool HasBraids => Braids.a > 0f;
    }
}
