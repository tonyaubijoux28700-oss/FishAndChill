using System.Collections.Generic;

namespace FishAndChill.World
{
    /// <summary>Ce qu'on voit d'une baleine (dessins de <c>Editor/LookoutArt</c>, plusieurs images chacun).</summary>
    public enum WhaleKind
    {
        Back,
        Spout,
        Tail,
        Breach,
        Splash,
    }

    /// <summary>Une image de baleine à afficher : sorte, image, position (pixels du large, pied sur l'eau), sens.</summary>
    public readonly struct WhaleSight
    {
        public readonly WhaleKind Kind;
        public readonly int Frame;
        public readonly float X;
        public readonly float Y;
        public readonly bool FacingRight;

        public WhaleSight(WhaleKind kind, int frame, float x, float y, bool facingRight)
        {
            Kind = kind;
            Frame = frame;
            X = x;
            Y = y;
            FacingRight = facingRight;
        }

        /// <summary>Rang de l'image parmi toutes celles des baleines (ordre des sortes, puis des images).</summary>
        public int Index => WhaleHerd.IndexOf(Kind, Frame);
    }

    /// <summary>
    /// Un troupeau de baleines à bosse qui traverse le large, vu du haut du phare (C# pur). Chaque baleine enchaîne :
    /// le dos qui monte, le souffle, le dos qui roule, la queue qui se dresse puis s'enfonce ; de temps en temps, un
    /// saut hors de l'eau suivi d'une grande gerbe. Une baleine n'avance que sous l'eau (et à peine quand son dos
    /// affleure) : la queue et le saut restent sur place. Positions en pixels du panorama (y : ligne d'eau).
    /// </summary>
    public sealed class WhaleHerd
    {
        public const float Speed = 7f;
        public const float BreachChance = 0.22f;

        /// <summary>Nombre d'images de chaque sorte (ordre de <see cref="WhaleKind"/>).</summary>
        public static readonly int[] Frames = { 6, 4, 8, 6, 4 };

        public static int TotalFrames
        {
            get
            {
                int n = 0;
                foreach (int f in Frames) n += f;
                return n;
            }
        }

        public static int IndexOf(WhaleKind kind, int frame)
        {
            int index = 0;
            for (int k = 0; k < (int)kind; k++) index += Frames[k];
            return index + frame;
        }

        private readonly struct Step
        {
            public readonly WhaleKind Kind;
            public readonly int Frame;
            public readonly int Spout;   // image du souffle par-dessus, -1 sans
            public readonly float Duration;

            public Step(WhaleKind kind, int frame, float duration, int spout = -1)
            {
                Kind = kind;
                Frame = frame;
                Duration = duration;
                Spout = spout;
            }
        }

        private static readonly Step[] Surfacing =
        {
            new Step(WhaleKind.Back, 0, 0.16f), new Step(WhaleKind.Back, 1, 0.16f), new Step(WhaleKind.Back, 2, 0.2f),
            new Step(WhaleKind.Back, 2, 0.14f, 0), new Step(WhaleKind.Back, 2, 0.14f, 1), new Step(WhaleKind.Back, 2, 0.2f, 2),
            new Step(WhaleKind.Back, 2, 1.1f, 3), new Step(WhaleKind.Back, 3, 0.3f), new Step(WhaleKind.Back, 4, 0.2f),
            new Step(WhaleKind.Back, 5, 0.18f),
            new Step(WhaleKind.Tail, 0, 0.12f), new Step(WhaleKind.Tail, 1, 0.12f), new Step(WhaleKind.Tail, 2, 0.14f),
            new Step(WhaleKind.Tail, 3, 0.16f), new Step(WhaleKind.Tail, 4, 0.3f), new Step(WhaleKind.Tail, 5, 0.9f),
            new Step(WhaleKind.Tail, 6, 0.18f), new Step(WhaleKind.Tail, 7, 0.22f),
        };

        private static readonly Step[] Breaching =
        {
            new Step(WhaleKind.Breach, 0, 0.12f), new Step(WhaleKind.Breach, 1, 0.14f), new Step(WhaleKind.Breach, 2, 0.18f),
            new Step(WhaleKind.Breach, 3, 0.4f), new Step(WhaleKind.Breach, 4, 0.2f), new Step(WhaleKind.Breach, 5, 0.18f),
            new Step(WhaleKind.Splash, 0, 0.14f), new Step(WhaleKind.Splash, 1, 0.3f), new Step(WhaleKind.Splash, 2, 0.3f),
            new Step(WhaleKind.Splash, 3, 0.4f),
        };

        private sealed class Whale
        {
            public float X;
            public float Offset;
            public float Y;
            public Step[] Sequence;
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
                float offset = (float)(_random.NextDouble() * 2.0 - 1.0) * 46f;
                _whales.Add(new Whale
                {
                    Offset = offset,
                    X = _x + offset,
                    Y = waterline - 6f - (float)_random.NextDouble() * 20f,
                    Sequence = Surfacing,
                    Dive = 0.5f + (float)_random.NextDouble() * 5f,   // ne remontent pas toutes ensemble
                });
            }
        }

        public bool Rightward => _rightward;

        /// <summary>Le troupeau est sorti du panorama.</summary>
        public bool IsOver
        {
            get
            {
                foreach (Whale whale in _whales)
                {
                    if (_rightward ? whale.X - 60f <= _width : whale.X + 60f >= 0f) return false;
                }

                return true;
            }
        }

        public int Count => _whales.Count;

        public void Update(float dt)
        {
            float dir = _rightward ? 1f : -1f;
            _x += dir * Speed * dt;
            foreach (Whale whale in _whales)
            {
                if (whale.Dive > 0f)
                {
                    // Sous l'eau : rattrape sa place dans le troupeau.
                    float target = _x + whale.Offset;
                    whale.X += dir * Speed * 1.4f * dt;
                    if ((target - whale.X) * dir < 0f) whale.X = target;
                    whale.Dive -= dt;
                    if (whale.Dive <= 0f)
                    {
                        whale.Sequence = _random.NextDouble() < BreachChance ? Breaching : Surfacing;
                        whale.Step = 0;
                        whale.Timer = 0f;
                    }

                    continue;
                }

                if (whale.Sequence[whale.Step].Kind == WhaleKind.Back) whale.X += dir * Speed * 0.3f * dt;   // le dos glisse un peu
                whale.Timer += dt;
                while (whale.Dive <= 0f && whale.Timer >= whale.Sequence[whale.Step].Duration)
                {
                    whale.Timer -= whale.Sequence[whale.Step].Duration;
                    whale.Step++;
                    if (whale.Step >= whale.Sequence.Length)
                    {
                        whale.Step = 0;
                        whale.Dive = 3f + (float)_random.NextDouble() * 5f;
                    }
                }
            }
        }

        /// <summary>Les baleines en surface et où en est leur geste, pour les dessiner de près (<c>UI/SpyglassPainter</c>).</summary>
        public void Poses(List<WhalePose> into)
        {
            into.Clear();
            for (int i = 0; i < _whales.Count; i++)
            {
                Whale whale = _whales[i];
                if (whale.Dive > 0f) continue;
                WhaleKind kind = whale.Sequence[whale.Step].Kind;
                float before = 0f, total = 0f;
                for (int k = 0; k < whale.Sequence.Length; k++)
                {
                    if (whale.Sequence[k].Kind != kind) continue;
                    total += whale.Sequence[k].Duration;
                    if (k < whale.Step) before += whale.Sequence[k].Duration;
                }

                into.Add(new WhalePose(i, kind, (before + whale.Timer) / total, whale.X, whale.Y, _rightward));
            }

            into.Sort((a, b) => b.Y.CompareTo(a.Y));   // la plus lointaine d'abord
        }

        /// <summary>Les images à montrer maintenant (le souffle vient après le dos qui le porte).</summary>
        public void Sights(List<WhaleSight> into)
        {
            into.Clear();
            foreach (Whale whale in _whales)
            {
                if (whale.Dive > 0f) continue;
                Step step = whale.Sequence[whale.Step];
                into.Add(new WhaleSight(step.Kind, step.Frame, whale.X, whale.Y, _rightward));
                if (step.Spout >= 0) into.Add(new WhaleSight(WhaleKind.Spout, step.Spout, whale.X + (_rightward ? 6f : -6f), whale.Y + 2f, _rightward));
            }
        }
    }
}
