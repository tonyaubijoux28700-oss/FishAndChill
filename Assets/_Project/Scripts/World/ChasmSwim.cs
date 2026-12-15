using System;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La nage d'une légende derrière la baie du Gouffre : elle sort du noir, ralentit devant le joueur et ouvre la gueule, puis
    /// continue, sort du cadre et revient dans l'autre sens. Quand on la renvoie, elle repart dans le noir. En cases, 0 au milieu.
    /// </summary>
    public sealed class ChasmSwim
    {
        public const float HalfRoom = 15f;
        /// <summary>Demi-longueur d'une bête, un peu large : hors du cadre, on ne voit plus rien d'elle.</summary>
        public const float HalfBeast = 8f;
        private const float LingerTime = 11f;
        private const float Cruise = 3f;

        private readonly Func<float> _random;
        private bool _leaving;
        private float _speed;
        private float _linger;
        private float _depth;

        /// <param name="random">Nombre au hasard entre 0 et 1.</param>
        public ChasmSwim(Func<float> random) => _random = random;

        public bool Away { get; private set; } = true;
        public float X { get; private set; }
        /// <summary>Écart de hauteur, en cases.</summary>
        public float Height { get; private set; }
        /// <summary>0 contre la vitre, 1 perdue dans le noir.</summary>
        public float Far { get; private set; } = 1f;
        /// <summary>1 vers la droite, -1 vers la gauche.</summary>
        public int Direction { get; private set; } = 1;
        public float Effort => 1f + Mathf.Clamp01((_speed - 1f) / 4f) * 0.9f;
        public float Gape => _linger < LingerTime - 1.2f && _linger > LingerTime - 2.8f ? 1f : 0f;

        /// <summary>Elle sort du noir et vient vers le joueur, depuis le côté qui a le plus de place.</summary>
        public void Arrive(float watcher)
        {
            Away = false;
            _leaving = false;
            Direction = watcher >= 0f ? 1 : -1;
            X = watcher - Direction * 12f;
            Far = 1f;
            Height = 0f;
            _depth = 0f;
            _speed = 4f;
            _linger = LingerTime;
        }

        public bool Leaving => _leaving && !Away;

        public void Leave() => _leaving = true;

        /// <summary>Rappelée avant d'avoir disparu : elle revient contre la vitre.</summary>
        public void Stay() => _leaving = false;

        /// <summary>Plus là du tout, tout de suite (on a quitté la salle).</summary>
        public void Vanish()
        {
            Away = true;
            Far = 1f;
        }

        public void Step(float dt, float watcher)
        {
            if (Away) return;
            if (_leaving)
            {
                _speed = Mathf.MoveTowards(_speed, 5.5f, dt * 5f);
                X += Direction * _speed * dt;
                Far = Mathf.MoveTowards(Far, 1f, dt / 1.5f);
                if (Far >= 1f) Away = true;
                return;
            }

            Far = Mathf.MoveTowards(Far, _depth, dt / 3f);
            float gap = Mathf.Abs(watcher - X), wanted = Cruise;
            if (_linger > 0f)
            {
                wanted = Mathf.Lerp(0.12f, gap > 5f ? 4f : Cruise, Mathf.Clamp01((gap - 0.6f) / 5f));
                if (gap < 1.6f) _linger -= dt;
            }

            _speed = Mathf.MoveTowards(_speed, wanted, dt * 3f);
            X += Direction * _speed * dt;
            if (X * Direction < HalfRoom + HalfBeast) return;

            // Sortie du cadre : demi-tour hors de vue, parfois un peu plus loin de la vitre.
            Direction = -Direction;
            _linger = LingerTime;
            _depth = _random() < 0.4f ? 0.2f + 0.3f * _random() : 0f;
            Height = (_random() - 0.5f) * 0.7f;
        }
    }
}
