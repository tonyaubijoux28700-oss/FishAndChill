using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le déroulé de l'attaque de Tuna vue du phare (C# pur, secondes et pixels de la longue-vue 960×540, y vers le bas) :
    /// des baleines passent tranquillement, la mer se vide, une ombre arrive ; une baleine bondit et Tuna surgit dessous,
    /// l'attrape en l'air, passe en arc devant la lune et replonge. Dessin : <c>UI/SpyglassPainter</c>.
    /// </summary>
    public static class TunaStrike
    {
        /// <summary>La baleine bondit, Tuna affleure, les mâchoires se ferment, tout est calme, la vue est rendue au joueur.</summary>
        public const float Leap = 12.35f, Rise = 12.9f, Bite = 13.75f, Calm = 19f, End = 23f;

        /// <summary>De là jusqu'au retour au calme, le regard reste fixé sur la scène.</summary>
        public const float HoldFrom = 9.8f, HoldTo = 18.5f;

        /// <summary>Le saut paisible du début.</summary>
        public const float PlayfulLeap = 5f, PlayfulTime = 1.9f;

        public const float Waterline = 402f;
        public const float RiseX = 592f, Radius = 112f, DiveX = RiseX - 2f * Radius;
        public const float BodyLength = 448f;
        private const float ArcTop = 250f, Climb = 560f, Arc = Mathf.PI * Radius;

        /// <summary>Distance parcourue par la tête quand elle crève la surface, puis quand elle y replonge.</summary>
        public const float SurfaceAt = Climb - (Waterline - ArcTop), DiveAt = Climb + Arc + (Waterline - ArcTop);

        /// <summary>Un point du chemin (monte, passe en demi-cercle, redescend) et sa direction.</summary>
        public static Vector2 Path(float distance, out Vector2 way)
        {
            float d = Mathf.Max(0f, distance);
            if (d < Climb)
            {
                way = new Vector2(0f, -1f);
                return new Vector2(RiseX, ArcTop + Climb - d);
            }

            d -= Climb;
            if (d < Arc)
            {
                float a = d / Radius, c = Mathf.Cos(a), s = Mathf.Sin(a);
                way = new Vector2(-s, -c);
                return new Vector2(RiseX - Radius + c * Radius, ArcTop - s * Radius);
            }

            way = new Vector2(0f, 1f);
            return new Vector2(DiveX, ArcTop + d - Arc);
        }

        /// <summary>Où en est la tête : elle jaillit, se fige un instant en mordant, puis emporte sa proie de plus en plus vite.</summary>
        public static float HeadAt(float time)
        {
            if (time < Bite) return SurfaceAt - 60f + (time - Rise) * 300f;
            float bite = SurfaceAt - 60f + (Bite - Rise) * 300f, after = time - Bite - 0.32f;
            return after < 0f ? bite + (time - Bite) * 18f : bite + 6f + after * 175f + after * after * 62f;
        }

        /// <summary>Ouverture de la gueule (radians).</summary>
        public static float JawAt(float time)
        {
            if (time < Bite) return Mathf.Lerp(0.55f, 0.75f, Ease(Rise, Bite, time));
            float gulp = time > Bite + 0.9f && time < Bite + 1.5f ? 0.22f * Mathf.Sin((time - Bite - 0.9f) / 0.6f * Mathf.PI) : 0f;
            return Mathf.Lerp(0.75f, 0.10f, Ease(Bite, Bite + 0.16f, time)) + gulp;
        }

        /// <summary>L'ombre sous l'eau avant et après (0 à 1), et sa place.</summary>
        public static float ShadeAt(float time, out float x)
        {
            x = time < 14f ? Mathf.Lerp(290f, RiseX, Ease(9.8f, 12.4f, time)) : Mathf.Lerp(DiveX, 240f, Ease(18f, 21.5f, time));
            return Ease(9.8f, 11.4f, time) * (1f - Ease(12.8f, 13.2f, time)) + Ease(17.4f, 18.2f, time) * (1f - Ease(19.5f, 21.5f, time));
        }

        /// <summary>La décharge de la morsure, qui clignote.</summary>
        public static bool Sparks(float time) => (time > Bite - 0.05f && time < Bite + 0.75f && Mathf.FloorToInt(time * 15f) % 3 != 1) || (time > 15.2f && time < 15.6f);

        /// <summary>Secousse de l'image (0 à 1) : il surgit, il mord, il retombe.</summary>
        public static float ShakeAt(float time)
        {
            float bite = time > Bite && time < Bite + 0.6f ? 1f - (time - Bite) / 0.6f : 0f;
            float fall = time > 15.6f && time < 16.6f ? (16.6f - time) * 0.7f : 0f;
            return Mathf.Max(bite, Mathf.Max(fall, time > Rise && time < Rise + 0.4f ? 0.5f : 0f));
        }

        /// <summary>Adoucit de 0 à 1 entre deux instants (dans un sens ou dans l'autre).</summary>
        public static float Ease(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }
    }
}
