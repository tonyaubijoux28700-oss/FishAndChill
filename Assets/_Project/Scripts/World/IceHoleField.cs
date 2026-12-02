using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Les trous percés dans la banquise (C# pur, testé) : on en perce un devant soi à la tarière, on y lance sa ligne,
    /// et il regèle tout seul au bout de <see cref="Lifetime"/> secondes. Au plus <see cref="MaxHoles"/> trous ouverts :
    /// le plus vieux regèle quand on en perce un de trop.
    /// </summary>
    public sealed class IceHoleField
    {
        public const float Lifetime = 180f;
        public const float FreezeWarning = 30f;
        public const int MaxHoles = 4;
        public const float DrillTime = 1.4f;
        public const float DrillReach = 1.1f;
        public const float Radius = 0.45f;
        public const float AimAngle = 35f;

        public sealed class Hole
        {
            public Vector2 Center;
            public float Age;

            /// <summary>Dans ses dernières secondes, la glace se reforme sur les bords.</summary>
            public bool Freezing => Age > Lifetime - FreezeWarning;
        }

        private readonly List<Hole> _holes = new List<Hole>();

        public IReadOnlyList<Hole> Holes => _holes;

        /// <summary>Perce un trou ; renvoie le trou qui a regelé pour faire de la place (null sinon).</summary>
        public Hole Drill(Vector2 center)
        {
            Hole removed = null;
            if (_holes.Count >= MaxHoles)
            {
                removed = _holes[0];
                _holes.RemoveAt(0);
            }

            _holes.Add(new Hole { Center = center });
            return removed;
        }

        /// <summary>Fait vieillir les trous ; ceux qui ont regelé sont retirés et rangés dans <paramref name="frozen"/>.</summary>
        public void Tick(float dt, List<Hole> frozen = null)
        {
            for (int i = _holes.Count - 1; i >= 0; i--)
            {
                _holes[i].Age += dt;
                if (_holes[i].Age < Lifetime) continue;
                frozen?.Add(_holes[i]);
                _holes.RemoveAt(i);
            }
        }

        public bool IsHole(Vector2 point)
        {
            foreach (Hole hole in _holes)
            {
                if ((hole.Center - point).sqrMagnitude <= Radius * Radius) return true;
            }

            return false;
        }

        /// <summary>Le trou ouvert le plus proche devant soi (dans un cône de <see cref="AimAngle"/>°), à portée de lancer ; null sinon.</summary>
        public Vector2? Aim(Vector2 origin, Vector2 facing, float maxDistance)
        {
            Vector2? best = null;
            float bestDistance = float.MaxValue;
            Vector2 forward = facing.sqrMagnitude > 0f ? facing.normalized : Vector2.up;
            foreach (Hole hole in _holes)
            {
                Vector2 to = hole.Center - origin;
                float distance = to.magnitude;
                if (distance < 0.3f || distance > maxDistance || distance >= bestDistance) continue;
                if (Vector2.Angle(forward, to) > AimAngle) continue;
                best = hole.Center;
                bestDistance = distance;
            }

            return best;
        }

        /// <summary>Un trou est déjà ouvert trop près de ce point (on ne perce pas deux fois au même endroit).</summary>
        public bool TooClose(Vector2 point) => IsHole(point) || _holes.Exists(h => (h.Center - point).sqrMagnitude < 1f);
    }
}
