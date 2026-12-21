using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>Comment une bestiole de la flaque réagit quand elle s'inquiète.</summary>
    public enum CritterBehaviour
    {
        /// <summary>Elle court se cacher sous le rocher le plus proche, puis ressort (crabes, crevettes, limule…).</summary>
        Hide,
        /// <summary>Elle bondit loin de l'épuisette (lamproie, vers, tortues).</summary>
        Dart,
        /// <summary>Presque invisible tant qu'elle est calme ; inquiète, elle lâche de l'encre et réapparaît ailleurs (céphalopodes).</summary>
        Ink,
        /// <summary>Elle ne fuit pas mais s'enfouit sur place un moment (coquillages, oursins, étoiles, méduses).</summary>
        Burrow,
    }

    /// <summary>
    /// Règles de la pêche à l'épuisette, « Coince-la » (logique pure, testée), en pixels de la flaque (320×192) : le
    /// filet suit le pointeur ; maintenir l'action le plonge sur une bête, et un cercle se remplit tant qu'elle reste
    /// dessous. Elle se débat pour sortir, plus vite si elle est rare ; plongé, le filet est freiné par l'eau.
    /// </summary>
    public static class NetRules
    {
        /// <summary>Plongées par flaque (une seule prise : chaque raté compte).</summary>
        public const int Tries = 3;

        /// <summary>Bestioles dans la flaque à l'ouverture.</summary>
        public const int Critters = 5;

        /// <summary>Rayon du cercle de l'épuisette (pixels de la flaque).</summary>
        public const float NetRadius = 18f;

        /// <summary>Vitesse de l'épuisette plongée (pixels par seconde) : l'eau la freine.</summary>
        public const float DiveSpeed = 90f;

        /// <summary>Durée maximale d'une plongée : au-delà, le pêcheur doit relever le filet.</summary>
        public const float DiveSeconds = 3.2f;

        /// <summary>Distance à laquelle une plongée effraie les autres bêtes.</summary>
        public const float SplashDistance = 44f;

        /// <summary>Hors de l'eau, l'épuisette suit vite le pointeur (part du chemin faite en une seconde).</summary>
        public const float Drag = 22f;

        /// <summary>Vitesse à laquelle le cercle se vide quand la bête est sortie de dessous (par seconde).</summary>
        public const float Drain = 1.5f;

        public static CritterBehaviour Behaviour(CreatureKind kind)
        {
            switch (kind)
            {
                case CreatureKind.Crustacean:
                case CreatureKind.Chelicerate:
                case CreatureKind.Amphibian:
                    return CritterBehaviour.Hide;
                case CreatureKind.Cephalopod:
                    return CritterBehaviour.Ink;
                case CreatureKind.Mollusc:
                case CreatureKind.Echinoderm:
                case CreatureKind.Cnidarian:
                case CreatureKind.Tunicate:
                    return CritterBehaviour.Burrow;
                default:
                    return CritterBehaviour.Dart;
            }
        }

        /// <summary>Taille de la bestiole (1 = dessin de base) : de 0,8 pour une commune à 1,6 pour une légendaire.</summary>
        public static float Scale(Rarity rarity) => 0.8f + 0.2f * (int)rarity;

        /// <summary>
        /// Temps à la garder sous le filet : 0,8 s pour une commune, 2,2 s pour une légendaire ; celles qui s'enfouissent
        /// s'accrochent au sable un peu plus longtemps.
        /// </summary>
        public static float HoldSeconds(Rarity rarity, CritterBehaviour behaviour) =>
            (0.8f + 0.35f * (int)rarity) * (behaviour == CritterBehaviour.Burrow ? 1.3f : 1f);

        /// <summary>
        /// Vitesse à laquelle elle se débat pour sortir du filet : les crabes filent, les coquillages traînent, les rares un
        /// peu plus vite. Le premier quart de seconde, la surprise la retient.
        /// </summary>
        public static float StruggleSpeed(CritterBehaviour behaviour, Rarity rarity, float diveTime)
        {
            float speed;
            switch (behaviour)
            {
                case CritterBehaviour.Hide: speed = 62f; break;
                case CritterBehaviour.Dart: speed = 70f; break;
                case CritterBehaviour.Ink: speed = 55f; break;
                default: speed = 28f; break;
            }

            return speed * (1f + 0.1f * (int)rarity) * Mathf.Clamp01(diveTime * 4f);
        }

        /// <summary>Le cercle se remplit tant qu'elle est sous le filet, se vide sinon.</summary>
        public static float Progress(float progress, bool under, float holdSeconds, float dt) =>
            Mathf.Clamp01(under ? progress + dt / holdSeconds : progress - Drain * dt);

        /// <summary>Sous le filet : son centre dans le cercle (un peu plus large pour une grosse bête).</summary>
        public static bool Under(float distance, float scale) => distance < NetRadius + 3f * scale;

        /// <summary>L'épuisette suit le pointeur : vite hors de l'eau, plafonnée à <see cref="DiveSpeed"/> une fois plongée.</summary>
        public static Vector2 FollowPointer(Vector2 net, Vector2 pointer, bool diving, float dt)
        {
            if (!diving) return net + (pointer - net) * (1f - Mathf.Exp(-Drag * dt));
            return Vector2.MoveTowards(net, pointer, DiveSpeed * dt);
        }
    }
}
