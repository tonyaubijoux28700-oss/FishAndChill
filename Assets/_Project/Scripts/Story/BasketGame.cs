using System;
using System.Collections.Generic;

namespace FishAndChill.Story
{
    /// <summary>
    /// Le jeu du panier, à la boutique de vêtements : la machine à capsules en crache une à la fois, on court dessous pour la
    /// rattraper. <see cref="Goal"/> capsules : gagné ; <see cref="MaxMissed"/> ratées : perdu. De temps en temps, une chaussette ou
    /// un bouton tombe à l'écart du chemin : l'attraper étourdit une seconde. Le rythme monte, mais la capsule suivante est toujours
    /// à portée de course. Tout est en cases, relatif au coin de la pièce. Logique pure, testée.
    /// </summary>
    public sealed class BasketGame
    {
        public enum Kind { Capsule, Sock, Button }

        /// <summary>Quelque chose que la machine a craché.</summary>
        public sealed class Drop
        {
            public Kind Kind;
            public int Color;
            public float X;
            public float Land;
            public float Flight;
            public bool Caught;

            /// <summary>0 : dans la machine, 1 : à hauteur du panier.</summary>
            public float Progress(float time) => 1f - (Land - time) / Flight;
        }

        public const int Goal = 10;
        public const int MaxMissed = 3;
        public const float Reach = 0.8f;
        public const float StunSeconds = 1f;
        public const float RunSpeed = 5.6f;
        public const float MinX = 1f, MaxX = 10f;

        private const int Colors = 5;
        private const float FirstLand = 2.4f;
        private const float SlowBeat = 1.4f, FastBeat = 1f;
        private const float SlowFlight = 1.6f, FastFlight = 1.35f;
        private const float JunkChance = 0.4f;
        private const float JunkMargin = 1.5f;   // plus large que le panier : on passe à côté sans le vouloir

        private readonly Random _random;
        private readonly List<Drop> _planned = new List<Drop>();
        private readonly List<Drop> _flying = new List<Drop>();
        private float _lastLand, _lastX, _stunnedUntil;
        private int _beats;
        private bool _lastHadJunk;

        public BasketGame(float startX, Random random)
        {
            _random = random;
            _lastX = startX;
        }

        public float Time { get; private set; }
        public int Caught { get; private set; }
        public int Missed { get; private set; }
        public bool Won => Caught >= Goal;
        public bool Lost => Missed >= MaxMissed;
        public bool Stunned => Time < _stunnedUntil;

        /// <summary>Ce qui est en l'air.</summary>
        public IReadOnlyList<Drop> Flying => _flying;

        /// <summary>Avance le jeu, le joueur étant en <paramref name="x"/> ; rend ce qui vient d'arriver à hauteur du panier.</summary>
        public List<Drop> Step(float dt, float x)
        {
            var landed = new List<Drop>();
            if (Won || Lost) return landed;
            Time += dt;
            while (_lastLand < Time + 4f) Plan();
            for (int i = _planned.Count - 1; i >= 0; i--)
            {
                if (_planned[i].Progress(Time) < 0f) continue;
                _flying.Add(_planned[i]);
                _planned.RemoveAt(i);
            }

            _flying.Sort((a, b) => a.Land.CompareTo(b.Land));
            while (_flying.Count > 0 && _flying[0].Land <= Time && !Won && !Lost)
            {
                Drop drop = _flying[0];
                _flying.RemoveAt(0);
                landed.Add(drop);
                drop.Caught = Math.Abs(drop.X - x) <= Reach && !Stunned;
                if (drop.Kind != Kind.Capsule)
                {
                    if (drop.Caught) _stunnedUntil = Time + StunSeconds;
                }
                else if (drop.Caught) Caught++;
                else Missed++;
            }

            return landed;
        }

        private void Plan()
        {
            float pace = Math.Min(1f, _beats / 11f);
            float beat = SlowBeat + (FastBeat - SlowBeat) * pace;
            float flight = SlowFlight + (FastFlight - SlowFlight) * pace;
            float land = _beats == 0 ? FirstLand : _lastLand + beat;
            // Assez loin pour devoir courir, assez près pour y arriver.
            float far = RunSpeed * beat * 0.7f, x;
            do x = MinX + (float)_random.NextDouble() * (MaxX - MinX);
            while (Math.Abs(x - _lastX) < 1.1f || Math.Abs(x - _lastX) > far);
            _planned.Add(new Drop { Kind = Kind.Capsule, Color = _random.Next(Colors), X = x, Land = land, Flight = flight });

            bool junk = _beats >= 2 && !_lastHadJunk && _random.NextDouble() < JunkChance;
            _lastHadJunk = false;
            if (junk) _lastHadJunk = PlanJunk((_lastLand + land) * 0.5f, flight, Math.Min(x, _lastX) - JunkMargin, Math.Max(x, _lastX) + JunkMargin);
            _lastLand = land;
            _lastX = x;
            _beats++;
        }

        /// <summary>Une chaussette ou un bouton, entre deux capsules, hors du chemin de l'une à l'autre ; faux s'il n'y a pas la place.</summary>
        private bool PlanJunk(float land, float flight, float left, float right)
        {
            float before = Math.Max(0f, left - MinX), after = Math.Max(0f, MaxX - right);
            if (before + after <= 0.2f) return false;
            float at = (float)_random.NextDouble() * (before + after);
            float x = at < before ? MinX + at : right + at - before;
            _planned.Add(new Drop { Kind = _random.Next(2) == 0 ? Kind.Sock : Kind.Button, X = x, Land = land, Flight = flight });
            return true;
        }
    }
}
