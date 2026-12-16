using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le circuit d'un traîneau : deux longues lignes droites reliées par deux demi-tours, parcouru dans un seul sens. Le départ est
    /// sur la ligne du bas, vers la droite. Logique pure.
    /// </summary>
    public sealed class SledCourse
    {
        private readonly Vector2 _start;
        private readonly float _left, _right, _bottom, _radius;

        /// <param name="start">Où le traîneau se range, sur la ligne du bas.</param>
        public SledCourse(float left, float right, float bottom, float top, float start)
        {
            _radius = (top - bottom) * 0.5f;
            _left = left + _radius;
            _right = right - _radius;
            _bottom = bottom;
            _start = new Vector2(Mathf.Clamp(start, _left, _right), bottom);
            Length = (_right - _left) * 2f + Mathf.PI * 2f * _radius;
        }

        /// <summary>Longueur d'un tour, en cases.</summary>
        public float Length { get; }

        /// <summary>Le point à <paramref name="distance"/> cases du départ (négatif : derrière lui).</summary>
        public Vector2 At(float distance)
        {
            float straight = _right - _left, turn = Mathf.PI * _radius, middle = _bottom + _radius;
            float d = Mathf.Repeat(distance + _start.x - _left, Length);
            if (d < straight) return new Vector2(_left + d, _bottom);
            d -= straight;
            if (d < turn)
            {
                float a = d / _radius - Mathf.PI * 0.5f;
                return new Vector2(_right + Mathf.Cos(a) * _radius, middle + Mathf.Sin(a) * _radius);
            }

            d -= turn;
            if (d < straight) return new Vector2(_right - d, middle + _radius);
            d -= straight;
            float b = d / _radius + Mathf.PI * 0.5f;
            return new Vector2(_left + Mathf.Cos(b) * _radius, middle + Mathf.Sin(b) * _radius);
        }

        /// <summary>À cet endroit du tour, va-t-on vers la gauche ?</summary>
        public bool HeadsLeft(float distance) => At(distance + 0.1f).x < At(distance - 0.1f).x;
    }
}
