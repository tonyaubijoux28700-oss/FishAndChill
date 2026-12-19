namespace FishAndChill.World
{
    /// <summary>Manière de nager d'une espèce dans une grande vitre (colonne « allure » de la table des milieux).</summary>
    public enum SwimGait
    {
        /// <summary>Va et vient, un coup de queue de temps en temps (vide dans la table).</summary>
        Normal,

        /// <summary>Croisière : thons, carangues, requins tournent sans s'arrêter, à vitesse régulière.</summary>
        Cruise,

        /// <summary>Picore : avance par petites étapes et s'arrête devant le décor (papillons, chirurgiens).</summary>
        Pick,

        /// <summary>Affût : presque immobile, se déplace rarement (mérous, poissons-lions).</summary>
        Ambush,

        /// <summary>Flâne : lent et dandinant (poissons-ballons, poissons-lunes).</summary>
        Wander,
    }

    /// <summary>
    /// Les réglages d'une allure (logique pure, testée) : vitesse, pauses, demi-tours sans raison, ondulation, vitesse
    /// pour changer de hauteur. Les durées vont d'un minimum à un maximum, en secondes.
    /// </summary>
    public readonly struct AquariumGait
    {
        public readonly float Speed;                     // multiplie la vitesse de l'espèce
        public readonly bool Bursts;                     // coups de queue
        public readonly float MoveMin, MoveMax;          // nage entre deux pauses (0 : jamais de pause)
        public readonly float PauseMin, PauseMax;
        public readonly float TurnMin, TurnMax;          // demi-tour sans raison
        public readonly float Wobble;                    // ondulation, en cases
        public readonly float Climb;                     // changement de hauteur, en part de la hauteur par seconde

        private AquariumGait(float speed, bool bursts, float moveMin, float moveMax, float pauseMin, float pauseMax, float turnMin, float turnMax, float wobble, float climb)
        {
            Speed = speed; Bursts = bursts; MoveMin = moveMin; MoveMax = moveMax; PauseMin = pauseMin; PauseMax = pauseMax;
            TurnMin = turnMin; TurnMax = turnMax; Wobble = wobble; Climb = climb;
        }

        public bool Pauses => MoveMax > 0f;

        public static AquariumGait For(SwimGait gait)
        {
            switch (gait)
            {
                case SwimGait.Cruise: return new AquariumGait(1.15f, false, 0f, 0f, 0f, 0f, 14f, 26f, 0.02f, 0.12f);
                case SwimGait.Pick: return new AquariumGait(0.85f, false, 0.8f, 2f, 0.8f, 2.2f, 3f, 7f, 0.04f, 0.3f);
                case SwimGait.Ambush: return new AquariumGait(0.5f, false, 1f, 2.5f, 3f, 8f, 8f, 16f, 0.02f, 0.1f);
                case SwimGait.Wander: return new AquariumGait(0.55f, false, 0f, 0f, 0f, 0f, 5f, 12f, 0.11f, 0.25f);
                default: return new AquariumGait(1f, true, 0f, 0f, 0f, 0f, 4f, 10f, 0.06f, 0.2f);
            }
        }

        /// <summary>L'allure écrite dans la table : vide = normale ; false si le mot est inconnu.</summary>
        public static bool Parse(string text, out SwimGait gait)
        {
            gait = SwimGait.Normal;
            switch ((text ?? string.Empty).Trim())
            {
                case "": return true;
                case "croisiere": gait = SwimGait.Cruise; return true;
                case "picore": gait = SwimGait.Pick; return true;
                case "affut": gait = SwimGait.Ambush; return true;
                case "flane": gait = SwimGait.Wander; return true;
                default: return false;
            }
        }

        /// <summary>
        /// Virage en douceur : part de la vitesse gardée à cette distance du bord vers lequel on nage (1 loin du bord,
        /// jusqu'à <paramref name="slowest"/> tout contre).
        /// </summary>
        public static float EdgeBrake(float distance, float brakeDistance, float slowest = 0.2f)
        {
            if (brakeDistance <= 0f) return 1f;
            float t = distance / brakeDistance;
            if (t >= 1f) return 1f;
            if (t <= 0f) return slowest;
            float smooth = t * t * (3f - 2f * t);
            return slowest + (1f - slowest) * smooth;
        }
    }
}
