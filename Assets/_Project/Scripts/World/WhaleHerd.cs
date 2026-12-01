using System.Collections.Generic;

namespace FishAndChill.World
{
    /// <summary>Ce qu'on voit d'une baleine à un instant (dessins de <c>Editor/LookoutArt</c>).</summary>
    public enum WhalePose
    {
        None = -1,
        Back0, Back1, Spout0, Spout1, Spout2, Tail0, Tail1, Breach0, Breach1, Breach2, Splash0, Splash1,
    }

    /// <summary>Une image de baleine à afficher : pose, position (pixels du large, pied sur l'eau), sens.</summary>
    public readonly struct WhaleSight
    {
        public readonly WhalePose Pose;
        public readonly float X;
        public readonly float Y;
        public readonly bool FacingRight;

        public WhaleSight(WhalePose pose, float x, float y, bool facingRight)
        {
            Pose = pose;
            X = x;
            Y = y;
            FacingRight = facingRight;
        }
    }

    /// <summary>
    /// Un troupeau de baleines à bosse qui traverse le large, vu du haut du phare (C# pur). Chaque baleine enchaîne :
    /// le dos qui affleure, le souffle, le dos qui s'arrondit, la queue dressée, puis la plongée ; de temps en temps,
    /// un saut hors de l'eau suivi d'une grande gerbe. Positions en pixels du panorama (y : ligne d'eau).
    /// </summary>
    public sealed class WhaleHerd
    {
        public const float Speed = 7f;
        public const float BreachChance = 0.22f;

        private static readonly (WhalePose pose, WhalePose extra, float duration)[] Surfacing =
        {
            (WhalePose.Back0, WhalePose.None, 0.7f),
            (WhalePose.Back0, WhalePose.Spout0, 0.25f),
            (WhalePose.Back0, WhalePose.Spout1, 0.3f),
            (WhalePose.Back0, WhalePose.Spout2, 0.7f),
            (WhalePose.Back1, WhalePose.None, 0.9f),
            (WhalePose.Tail0, WhalePose.None, 0.5f),
            (WhalePose.Tail1, WhalePose.None, 1.5f),
        };

        private static readonly (WhalePose pose, WhalePose extra, float duration)[] Breaching =
        {
            (WhalePose.Breach0, WhalePose.None, 0.3f),
            (WhalePose.Breach1, WhalePose.None, 0.55f),
            (WhalePose.Breach2, WhalePose.None, 0.4f),
            (WhalePose.Splash0, WhalePose.None, 0.5f),
            (WhalePose.Splash1, WhalePose.None, 0.8f),
        };

        private sealed class Whale
        {
            public float Offset;
            public float Y;
            public (WhalePose pose, WhalePose extra, float duration)[] Sequence;
            public int Step;
            public float Timer;
            public float Dive;   // temps restant sous l'eau (0 : en surface)
        }

        private readonly List<Whale> _whales = new List<Whale>();
        private readonly System.Random _random;
        private readonly float _width;
        private readonly bool _rightward;
        private float _x;

        /// <param name="width">Largeur du panorama.</param>
        /// <param name="waterline">Ligne d'eau la plus lointaine (juste sous l'horizon).</param>
        /// <param name="viewLeft">Bord gauche de ce qu'on regarde : le troupeau entre juste à côté.</param>
        /// <param name="viewRight">Bord droit de ce qu'on regarde.</param>
        public WhaleHerd(int seed, float width, float waterline, float viewLeft = 0f, float viewRight = -1f)
        {
            _random = new System.Random(seed);
            _width = width;
            _rightward = _random.Next(2) == 0;
            if (viewRight < viewLeft) viewRight = width;
            _x = _rightward ? viewLeft - 50f : viewRight + 50f;
            int count = 4 + _random.Next(3);
            for (int i = 0; i < count; i++)
            {
                _whales.Add(new Whale
                {
                    Offset = (float)(_random.NextDouble() * 2.0 - 1.0) * 46f,
                    Y = waterline - 6f - (float)_random.NextDouble() * 20f,
                    Sequence = Surfacing,
                    Step = 0,
                    Dive = 0.5f + (float)_random.NextDouble() * 5f,   // ne remontent pas toutes ensemble
                });
            }
        }

        public bool Rightward => _rightward;

        /// <summary>Le troupeau est sorti du panorama.</summary>
        public bool IsOver => _rightward ? _x - 60f > _width : _x + 60f < 0f;

        public int Count => _whales.Count;

        public void Update(float dt)
        {
            _x += (_rightward ? Speed : -Speed) * dt;
            foreach (Whale whale in _whales)
            {
                if (whale.Dive > 0f)
                {
                    whale.Dive -= dt;
                    if (whale.Dive <= 0f)
                    {
                        whale.Sequence = _random.NextDouble() < BreachChance ? Breaching : Surfacing;
                        whale.Step = 0;
                        whale.Timer = 0f;
                    }

                    continue;
                }

                whale.Timer += dt;
                while (whale.Dive <= 0f && whale.Timer >= whale.Sequence[whale.Step].duration)
                {
                    whale.Timer -= whale.Sequence[whale.Step].duration;
                    whale.Step++;
                    if (whale.Step >= whale.Sequence.Length)
                    {
                        whale.Step = 0;
                        whale.Dive = 3f + (float)_random.NextDouble() * 5f;
                    }
                }
            }
        }

        /// <summary>Les images à montrer maintenant (le souffle vient après le dos qui le porte).</summary>
        public void Sights(List<WhaleSight> into)
        {
            into.Clear();
            foreach (Whale whale in _whales)
            {
                if (whale.Dive > 0f) continue;
                var step = whale.Sequence[whale.Step];
                float x = _x + whale.Offset;
                into.Add(new WhaleSight(step.pose, x, whale.Y, _rightward));
                if (step.extra != WhalePose.None) into.Add(new WhaleSight(step.extra, x + (_rightward ? 6f : -6f), whale.Y + 2f, _rightward));
            }
        }
    }
}
