using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le renard polaire chapardeur : il sort d'une cachette, trotte jusqu'au séchoir, s'assied et guette ; dès qu'on approche (ou quand
    /// il n'y tient plus), il file avec un poisson vers la cachette la plus à l'abri. Logique pure, aléatoire par graine.
    /// </summary>
    public sealed class FoxRaid
    {
        public enum Mood { Hidden, Coming, Watching, Fleeing }

        public const float Scare = 3.4f;
        private const float Trot = 1.7f;
        private const float Dash = 5.2f;
        private const float FadeDistance = 1.8f;

        private readonly Vector2 _rack;
        private readonly IReadOnlyList<Vector2> _dens;
        private readonly System.Random _random;
        private Vector2 _den;
        private float _wait;

        public FoxRaid(Vector2 rack, IReadOnlyList<Vector2> dens, int seed)
        {
            _rack = rack;
            _dens = dens;
            _random = new System.Random(seed);
            Position = _den = dens[0];
            _wait = Between(3f, 8f);
        }

        public Mood Current { get; private set; }
        public Vector2 Position { get; private set; }
        public bool FacesLeft { get; private set; }

        /// <summary>A-t-il un poisson dans la gueule ?</summary>
        public bool HasFish { get; private set; }

        /// <summary>Il se fond dans la neige près de ses cachettes (0 = invisible).</summary>
        public float Visibility
        {
            get
            {
                if (Current == Mood.Hidden) return 0f;
                float nearest = float.MaxValue;
                foreach (Vector2 den in _dens) nearest = Mathf.Min(nearest, Vector2.Distance(den, Position));
                return Mathf.Clamp01(nearest / FadeDistance);
            }
        }

        private float Between(float min, float max) => min + (float)_random.NextDouble() * (max - min);

        public void Step(float dt, Vector2 player)
        {
            bool scared = Vector2.Distance(player, Position) < Scare;
            switch (Current)
            {
                case Mood.Hidden:
                    _wait -= dt;
                    if (_wait > 0f) return;
                    _den = _dens[_random.Next(_dens.Count)];
                    if (Vector2.Distance(player, _den) < Scare * 1.5f || Vector2.Distance(player, _rack) < Scare * 1.5f)
                    {
                        _wait = 2f;   // quelqu'un traîne par là : il attend
                        return;
                    }

                    Position = _den;
                    HasFish = false;
                    Current = Mood.Coming;
                    return;

                case Mood.Coming:
                    if (scared) Flee(player);
                    else if (Move(_rack, Trot * dt))
                    {
                        Current = Mood.Watching;
                        FacesLeft = true;
                        _wait = Between(12f, 26f);
                    }

                    return;

                case Mood.Watching:
                    _wait -= dt;
                    if (!scared && _wait > 0f) return;
                    HasFish = true;
                    Flee(player);
                    return;

                case Mood.Fleeing:
                    if (!Move(_den, Dash * dt)) return;
                    Current = Mood.Hidden;
                    _wait = Between(20f, 45f);
                    return;
            }
        }

        /// <summary>Vers la cachette qui l'éloigne le plus du pêcheur.</summary>
        private void Flee(Vector2 player)
        {
            float best = float.MinValue;
            foreach (Vector2 den in _dens)
            {
                float away = Vector2.Dot((den - Position).normalized, (Position - player).normalized);
                if (away <= best) continue;
                best = away;
                _den = den;
            }

            Current = Mood.Fleeing;
        }

        private bool Move(Vector2 target, float step)
        {
            if (Mathf.Abs(target.x - Position.x) > 0.05f) FacesLeft = target.x < Position.x;
            Position = Vector2.MoveTowards(Position, target, step);
            return Vector2.Distance(Position, target) < 0.02f;
        }
    }
}
