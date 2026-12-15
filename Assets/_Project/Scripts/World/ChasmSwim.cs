using System;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La promenade d'une légende dans le bassin du Gouffre, sans s'occuper du joueur : elle sort du noir, traverse toute la baie,
    /// tantôt contre la vitre, tantôt au loin (plus petite, plus sombre), fait demi-tour perdue dans le noir ou hors du cadre (jamais à vue : un dessin de profil s'aplatirait), et bâille de temps en
    /// temps. Quand on la renvoie, elle repart dans le noir. En cases, 0 au milieu.
    /// </summary>
    public sealed class ChasmSwim
    {
        public const float HalfRoom = 15f;
        /// <summary>Demi-longueur d'une bête contre la vitre, un peu large : hors du cadre, on ne voit plus rien d'elle.</summary>
        public const float HalfBeast = 8f;
        /// <summary>L'éloignement le plus grand pendant la promenade : au-delà, elle se perd dans le noir.</summary>
        public const float Farthest = 0.7f;
        private const float TurnDepth = 0.4f;
        private const float GapeTime = 1.6f;

        private readonly Func<float> _random;
        private bool _arriving;
        private bool _leaving;
        private bool _turning;
        private float _speed;
        private float _cruise;
        private float _depth;
        private float _height;
        private float _turnAt;
        private float _nextGape;

        /// <param name="random">Nombre au hasard entre 0 et 1.</param>
        public ChasmSwim(Func<float> random) => _random = random;

        public bool Away { get; private set; } = true;
        public bool Leaving => _leaving && !Away;
        public float X { get; private set; }
        /// <summary>Écart de hauteur, en cases.</summary>
        public float Height { get; private set; }
        /// <summary>0 contre la vitre, 1 perdue dans le noir.</summary>
        public float Far { get; private set; } = 1f;
        /// <summary>Taille à cette distance (1 : contre la vitre).</summary>
        public float Size => 1f - 0.4f * Far;
        /// <summary>1 vers la droite, -1 vers la gauche.</summary>
        public int Direction { get; private set; } = 1;
        public float Effort => 1f + Mathf.Clamp01((_speed - 1f) / 4f) * 0.9f;
        public float Gape => _nextGape < 0f ? 1f : 0f;

        /// <summary>Elle sort du noir, au fond, et vient traverser la baie contre la vitre.</summary>
        public void Arrive()
        {
            Away = _leaving = _turning = false;
            _arriving = true;
            Direction = _random() < 0.5f ? -1 : 1;
            X = -Direction * 8f;
            Far = 1f;
            Height = _height = 0f;
            _depth = 0f;
            _speed = 3.5f;
            _cruise = 2f;
            _turnAt = float.MaxValue;
            _nextGape = 3.2f;
        }

        public void Leave() => _leaving = true;

        /// <summary>Rappelée avant d'avoir disparu : elle revient.</summary>
        public void Stay()
        {
            _leaving = _turning = false;
            _arriving = true;
        }

        /// <summary>Plus là du tout, tout de suite (on a quitté la salle).</summary>
        public void Vanish()
        {
            Away = true;
            Far = 1f;
        }

        public void Step(float dt)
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

            // Vite hors du noir, puis elle s'approche et s'éloigne lentement ; pour un demi-tour, elle s'enfonce dans le noir.
            Far = _turning ? Mathf.MoveTowards(Far, 1f, dt / 2.5f) : Mathf.MoveTowards(Far, _depth, _arriving ? dt / 3f : dt * 0.09f);
            if (Mathf.Approximately(Far, _depth)) _arriving = false;
            Height = Mathf.MoveTowards(Height, _height, dt * 0.25f);
            _speed = Mathf.MoveTowards(_speed, _cruise, dt * 2f);
            X += Direction * _speed * dt;

            _nextGape -= dt;
            if (_nextGape < -GapeTime) _nextGape = 7f + 9f * _random();

            float along = X * Direction;
            if (along > HalfRoom + HalfBeast * Size)
            {
                Turn();   // sortie du cadre
            }
            else if (_turning && Far >= 1f)
            {
                Turn();
                _arriving = true;
            }
            else if (along > _turnAt && Far > TurnDepth)
            {
                _turning = true;
            }
        }

        /// <summary>Demi-tour, et une nouvelle traversée : à quelle distance, à quelle hauteur, à quelle vitesse, jusqu'où.</summary>
        private void Turn()
        {
            Direction = -Direction;
            _turning = false;
            bool close = _random() < 0.45f;
            _depth = close ? 0.1f * _random() : Mathf.Lerp(0.3f, Farthest, _random());
            _height = (_random() - 0.5f) * 2f * (0.35f + 1.8f * _depth);
            _cruise = Mathf.Lerp(1.7f, 3.2f, _random());
            _turnAt = close || _random() < 0.4f ? float.MaxValue : Mathf.Lerp(1f, 6f, _random());
        }
    }
}
