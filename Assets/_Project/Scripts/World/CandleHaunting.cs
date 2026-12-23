using System;

namespace FishAndChill.World
{
    /// <summary>
    /// Ce qui se passe dans la cabane de Naar, au hasard et rarement : deux yeux s'ouvrent derrière la fenêtre condamnée ; la bougie
    /// faiblit d'un coup, et dans le noir la fenêtre regarde, parfois aussi le voile vide et la poupée. Logique pure, sans Unity.
    /// </summary>
    public sealed class CandleHaunting
    {
        public const float BreathSeconds = 2.8f;    // la bougie faiblit, reste presque morte, repart
        private const float Fade = 0.4f;
        private const float Lowest = 0.1f;

        private readonly Random _random;
        private float _untilWatch;
        private float _untilBreath;
        private float _watch = -1f;                 // temps écoulé depuis l'ouverture des yeux ; négatif : fermés
        private float _watchSeconds;
        private float _breath = -1f;
        private bool _veilStares;
        private bool _dollTurns;

        public CandleHaunting(Random random)
        {
            _random = random;
            Reset();
        }

        /// <summary>Vigueur de la flamme, de presque morte (0,1) à haute (1).</summary>
        public float Life { get; private set; } = 1f;

        /// <summary>Les yeux de la fenêtre : -1 absents, 0 une fente, 1 mi-clos, 2 grands ouverts.</summary>
        public int Eyes { get; private set; } = -1;

        /// <summary>Deux lueurs dans le voile du milieu.</summary>
        public bool VeilStares => _veilStares && Life < 0.25f;

        /// <summary>La poupée a tourné la tête : on ne la voit jamais bouger, seulement dans le noir.</summary>
        public bool DollTurned => _dollTurns && Life < 0.25f;

        /// <summary>On vient d'entrer : tout est calme, pour un moment.</summary>
        public void Reset()
        {
            _watch = _breath = -1f;
            _untilWatch = Between(6f, 14f);
            _untilBreath = Between(18f, 40f);
            Life = 1f;
            Eyes = -1;
        }

        /// <summary>Fait faiblir la bougie tout de suite.</summary>
        public void Blow()
        {
            _breath = 0f;
            _veilStares = _random.NextDouble() < 0.7;
            _dollTurns = _random.NextDouble() < 0.7;
        }

        public void Tick(float dt)
        {
            if (_breath >= 0f)
            {
                _breath += dt;
                if (_breath >= BreathSeconds)
                {
                    _breath = -1f;
                    _watch = -1f;
                    _untilBreath = Between(35f, 80f);
                    _untilWatch = Math.Max(_untilWatch, 5f);
                }
            }
            else if ((_untilBreath -= dt) <= 0f)
            {
                Blow();
            }

            if (_breath < 0f)
            {
                if (_watch >= 0f)
                {
                    _watch += dt;
                    if (_watch >= _watchSeconds)
                    {
                        _watch = -1f;
                        _untilWatch = Between(12f, 30f);
                    }
                }
                else if ((_untilWatch -= dt) <= 0f)
                {
                    _watch = 0f;
                    _watchSeconds = Between(3f, 6f);
                }
            }

            Life = _breath < 0f ? 1f : FlameAt(_breath);
            Eyes = _breath >= 0f ? (Life < 0.25f ? Lids(_breath - Fade, BreathSeconds - 2f * Fade) : -1) : _watch >= 0f ? Lids(_watch, _watchSeconds) : -1;
        }

        private static float FlameAt(float t)
        {
            float k = Math.Min(t, BreathSeconds - t) / Fade;
            return k >= 1f ? Lowest : 1f - (1f - Lowest) * Math.Max(0f, k);
        }

        /// <summary>Les paupières : elles s'ouvrent, clignent une fois, se referment.</summary>
        private static int Lids(float t, float length)
        {
            float edge = Math.Min(t, length - t);
            if (edge < 0.12f) return 0;
            if (edge < 0.26f) return 1;
            float blink = Math.Abs(t - length * 0.6f);
            return blink < 0.07f ? 0 : 2;
        }

        private float Between(float min, float max) => min + (float)_random.NextDouble() * (max - min);
    }
}
