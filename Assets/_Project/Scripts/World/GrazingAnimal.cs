using System;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Une bête au pré (logique pure, testée) : elle broute, relève la tête, regarde autour d'elle, avance de quelques pas et
    /// recommence, sans jamais quitter son coin de prairie.
    /// </summary>
    public sealed class GrazingAnimal
    {
        public enum Mood { Graze, Look, Walk }

        private readonly System.Random _random;
        private readonly Vector2 _home;
        private readonly float _radius;
        private readonly float _speed;
        private Vector2 _target;
        private float _left;

        public GrazingAnimal(Vector2 home, float radius, float speed, int seed)
        {
            _random = new System.Random(seed);
            _home = home;
            _radius = radius;
            _speed = speed;
            Position = home;
            FacesLeft = _random.Next(2) == 0;
            Current = Mood.Graze;
            _left = Range(1f, 8f);
        }

        public Vector2 Position { get; private set; }
        public bool FacesLeft { get; private set; }
        public Mood Current { get; private set; }

        /// <summary>Avance de <paramref name="dt"/> ; <paramref name="free"/> dit si elle peut se tenir à un endroit.</summary>
        public void Step(float dt, Func<Vector2, bool> free)
        {
            _left -= dt;
            if (Current == Mood.Walk)
            {
                Vector2 gap = _target - Position;
                float step = _speed * dt;
                Vector2 next = gap.magnitude <= step ? _target : Position + gap.normalized * step;
                if (!free(next))
                {
                    Rest();   // un arbre, une autre vache, le pêcheur : elle s'arrête là
                    return;
                }

                Position = next;
                if (gap.magnitude <= step) Rest();
                return;
            }

            if (_left > 0f) return;
            if (_random.Next(5) < 2)
            {
                Current = Current == Mood.Graze ? Mood.Look : Mood.Graze;
                _left = Current == Mood.Look ? Range(2f, 5f) : Range(4f, 10f);
                return;
            }

            for (int attempt = 0; attempt < 8; attempt++)
            {
                double angle = _random.NextDouble() * Math.PI * 2.0;
                float distance = (float)Math.Sqrt(_random.NextDouble()) * _radius;
                // Elle marche surtout de côté : on la voit toujours de profil.
                Vector2 candidate = _home + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle) * 0.6f) * distance;
                if (Mathf.Abs(candidate.x - Position.x) < 0.5f || !free(candidate)) continue;
                _target = candidate;
                FacesLeft = candidate.x < Position.x;
                Current = Mood.Walk;
                return;
            }

            Rest();
        }

        private void Rest()
        {
            Current = Mood.Graze;
            _left = Range(4f, 10f);
        }

        private float Range(float min, float max) => min + (float)_random.NextDouble() * (max - min);
    }
}
