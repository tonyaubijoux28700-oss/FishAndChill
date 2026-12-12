using System;
using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>Ce qu'a donné un coup de marteau.</summary>
    public enum HammerHit { Nothing, Chipped, Cracked }

    /// <summary>
    /// Un fossile pris dans la roche (logique pure, testée). Chaque case a une épaisseur : 0 propre, 1 poussière, 2 roche
    /// friable, 3 et plus roche dure. Le marteau fait sauter une couche d'un coup, mais fend le fossile s'il tape là où il
    /// affleure (et s'il n'y a plus de roche dure sous le coup, il mord dans la friable) ; le pinceau enlève la poussière et la roche friable sans risque, et ne peut rien contre la roche dure.
    /// Après <see cref="MaxCracks"/> fissures, le marteau est rangé et toute la roche devient friable : on finit au pinceau.
    /// </summary>
    public sealed class FossilBlock
    {
        public const int Clean = 0;
        public const int Dust = 1;
        public const int Crumbly = 2;
        public const int HammerRadius = 10;
        public const int BrushRadius = 7;
        public const int MaxCracks = 3;

        /// <summary>La pointe du marteau : si le fossile affleure sur plus de la moitié de ce petit rond, il se fend.</summary>
        public const int TipRadius = 3;

        /// <summary>Part dégagée à partir de laquelle le fossile est fini.</summary>
        public const float DoneShare = 0.97f;

        private readonly int[,] _depth;
        private readonly bool[,] _fossil;
        private readonly System.Random _random;
        private readonly int _total;
        private int _clean;

        public int Width { get; }
        public int Height { get; }
        public int Cracks { get; private set; }

        public FossilBlock(int width, int height, Func<int, int, bool> fossil, int seed)
        {
            Width = width;
            Height = height;
            _depth = new int[width, height];
            _fossil = new bool[width, height];
            _random = new System.Random(seed);
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    _fossil[x, y] = fossil(x, y);
                    if (_fossil[x, y]) _total++;
                    _depth[x, y] = Mathf.PerlinNoise(x * 0.09f + seed, y * 0.09f + seed) > 0.5f ? 4 : 3;
                }
            }
        }

        public int Depth(int x, int y) => _depth[x, y];
        public bool IsFossil(int x, int y) => _fossil[x, y];
        public float Progress => _total == 0 ? 1f : (float)_clean / _total;
        public bool Done => Progress >= DoneShare;
        public bool HammerAllowed => Cracks < MaxCracks;

        /// <summary>Reste-t-il de la roche dure sur le fossile ? Sinon le pinceau suffit.</summary>
        public bool NeedsHammer
        {
            get
            {
                for (int x = 0; x < Width; x++)
                    for (int y = 0; y < Height; y++)
                        if (_fossil[x, y] && _depth[x, y] > Crumbly) return true;
                return false;
            }
        }

        public HammerHit Hammer(Vector2 at)
        {
            if (!HammerAllowed) return HammerHit.Nothing;
            int tip = 0, bare = 0, hard = 0;
            bool chipped = false;
            ForEach(at, TipRadius, (x, y) =>
            {
                tip++;
                if (_fossil[x, y] && _depth[x, y] <= Dust) bare++;
            });
            ForEach(at, HammerRadius, (x, y) => { if (_depth[x, y] > Crumbly) hard++; });
            ForEach(at, HammerRadius, (x, y) =>
            {
                // Tant qu'il reste de la roche dure sous le coup, la roche friable d'à côté ne bouge pas.
                if (_depth[x, y] < Crumbly || (hard > 0 && _depth[x, y] == Crumbly)) return;
                _depth[x, y]--;
                chipped = true;
            });

            if (bare * 2 > tip)
            {
                Cracks++;
                if (!HammerAllowed) Soften();
                return HammerHit.Cracked;
            }

            return chipped ? HammerHit.Chipped : HammerHit.Nothing;
        }

        /// <summary>Un passage de pinceau ; vrai s'il a enlevé quelque chose.</summary>
        public bool Brush(Vector2 at)
        {
            bool swept = false;
            ForEach(at, BrushRadius, (x, y) =>
            {
                int depth = _depth[x, y];
                if (depth == Clean || depth > Crumbly) return;
                if (_random.NextDouble() > (depth == Dust ? 0.55 : 0.25)) return;
                _depth[x, y]--;
                if (_depth[x, y] == Clean && _fossil[x, y]) _clean++;
                swept = true;
            });
            return swept;
        }

        private void Soften()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    _depth[x, y] = Mathf.Min(_depth[x, y], Crumbly);
        }

        /// <summary>Fini : enlève les derniers grains qui restent sur le fossile.</summary>
        public void Finish()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    if (_fossil[x, y]) _depth[x, y] = Clean;
            _clean = _total;
        }

        private void ForEach(Vector2 at, int radius, Action<int, int> action)
        {
            for (int x = Mathf.Max(0, Mathf.FloorToInt(at.x) - radius); x <= Mathf.Min(Width - 1, Mathf.FloorToInt(at.x) + radius); x++)
            {
                for (int y = Mathf.Max(0, Mathf.FloorToInt(at.y) - radius); y <= Mathf.Min(Height - 1, Mathf.FloorToInt(at.y) + radius); y++)
                {
                    float dx = x + 0.5f - at.x, dy = y + 0.5f - at.y;
                    if (dx * dx + dy * dy <= radius * radius) action(x, y);
                }
            }
        }
    }
}
