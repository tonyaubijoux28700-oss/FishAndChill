using UnityEngine;

namespace FishAndChill.Story
{
    /// <summary>
    /// L'heure suit l'histoire pendant l'introduction (logique pure, testée) : chaque étape a sa plage, de jour ou de nuit.
    /// L'heure y avance normalement puis s'arrête au bout, pour qu'on ne rate jamais le bon moment ; quand une étape demande
    /// l'autre moitié du jour, <c>UI/IntroGuide</c> fait tomber la nuit ou lever le jour.
    /// </summary>
    public static class IntroHours
    {
        // Mamie Rose est dehors de 10 h à 17 h : le jour de l'histoire commence et finit dans ses heures.
        public const float DayFrom = 10f, DayTo = 16.4f;
        public const float NightFrom = 21f, NightTo = 4.4f;

        /// <summary>La plage de l'étape en cours ; faux hors de l'introduction (l'heure est libre).</summary>
        public static bool Window(bool night, out float from, out float to)
        {
            from = night ? NightFrom : DayFrom;
            to = night ? NightTo : DayTo;
            return true;
        }

        /// <summary>L'étape en cours se joue-t-elle de nuit ? Le mérou paon, et l'attaque vue du phare jusqu'à ce qu'on l'ait racontée, puis la première nuit chez soi.</summary>
        public static bool IsNightStep(bool nightFishAsked, bool grannyAsked, bool lighthouseAsked, bool legendTold, bool houseKeyGiven, bool slept) =>
            (nightFishAsked && !grannyAsked) || (lighthouseAsked && !legendTold) || (houseKeyGiven && !slept);

        /// <summary>L'heure est-elle déjà dans la bonne moitié du jour ? (Le matin d'arrivée, dès 7 h, compte comme le jour.)</summary>
        public static bool Fits(float hour, bool night)
        {
            hour = Mathf.Repeat(hour, 24f);
            return night ? hour >= 20.2f || hour <= NightTo + 0.1f : hour >= 7f && hour <= DayTo + 0.1f;
        }

        /// <summary>L'heure à ne pas dépasser en avançant de <paramref name="before"/> à <paramref name="after"/>.</summary>
        public static float Hold(float before, float after, float end)
        {
            float step = Mathf.Repeat(after - before, 24f);
            float left = Mathf.Repeat(end - before, 24f);
            return left <= step ? end : after;
        }
    }
}
