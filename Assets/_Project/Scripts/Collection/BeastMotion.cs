using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// La vie d'une bête, instant après instant : elle bat plus vite et plus fort quand elle accélère, respire, cligne des yeux
    /// et regarde ailleurs à des moments imprévisibles, ouvre grand la gueule quand on le lui demande.
    /// </summary>
    public sealed class BeastMotion
    {
        private const float BlinkTime = 0.24f;
        private readonly System.Random _random;
        private float _effort = 1f;
        private float _breath;
        private float _jaw = 0.1f;
        private float _untilBlink;
        private float _blink;
        private float _untilGlance;
        private Vector2 _gaze;
        private Vector2 _glance;

        public BeastPose Pose { get; private set; }

        public BeastMotion(int seed)
        {
            _random = new System.Random(seed);
            _untilBlink = Between(1f, 4f);
            _untilGlance = Between(1f, 3f);
            Pose = new BeastPose { Swim = Between(0f, 6f), Effort = 1f, Jaw = _jaw };
        }

        private float Between(float from, float to) => Mathf.Lerp(from, to, (float)_random.NextDouble());

        /// <summary><paramref name="effort"/> : 1 = nage tranquille, davantage = élan. <paramref name="gape"/> : gueule voulue (0 à 1).</summary>
        public void Step(float dt, float effort, float gape)
        {
            _effort = Mathf.MoveTowards(_effort, effort, dt * 2.5f);
            _breath += dt * 1.7f;
            _jaw = Mathf.MoveTowards(_jaw, Mathf.Max(gape, 0.12f + 0.08f * Mathf.Sin(_breath)), dt * 5f);

            _blink = Mathf.Max(0f, _blink - dt);
            _untilBlink -= dt;
            if (_untilBlink <= 0f)
            {
                _blink = BlinkTime;
                // De temps en temps, deux clignements de suite.
                _untilBlink = _random.NextDouble() < 0.2 ? BlinkTime + 0.12f : Between(2.2f, 6.5f);
            }

            _untilGlance -= dt;
            if (_untilGlance <= 0f)
            {
                _untilGlance = Between(0.9f, 3.6f);
                _glance = _random.NextDouble() < 0.35 ? Vector2.zero : new Vector2(Between(-1f, 1f), Between(-1f, 1f));
            }

            _gaze = Vector2.MoveTowards(_gaze, _glance, dt * 7f);
            Pose = new BeastPose
            {
                Swim = Pose.Swim + dt * (1.3f + 3.1f * _effort * _effort),
                Effort = _effort,
                Jaw = _jaw,
                Blink = Mathf.Clamp01(Mathf.Sin(_blink / BlinkTime * Mathf.PI) * 1.5f),
                Gaze = _gaze,
            };
        }
    }
}
