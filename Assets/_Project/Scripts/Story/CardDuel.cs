using System;
using System.Collections.Generic;

namespace FishAndChill.Story
{
    /// <summary>
    /// « Plus gros ou plus petit ? », le défi de la vendeuse de cartes : une carte connue, une carte dont on cache la taille,
    /// et il faut dire si la bête est plus grosse ou plus petite. <see cref="Goal"/> bonnes réponses de suite pour gagner ;
    /// une erreur remet la série à zéro, sans rien coûter. Deux tailles trop proches ne tombent jamais ensemble, et une carte
    /// ne revient pas avant <see cref="Memory"/> tirages. Logique pure, testée.
    /// </summary>
    public sealed class CardDuel
    {
        public const int Goal = 3;

        /// <summary>La plus grosse des deux fait au moins une fois et quart la plus petite.</summary>
        public const float MinRatio = 1.25f;

        private const int Memory = 8;

        private readonly IReadOnlyList<float> _sizes;
        private readonly Random _random;
        private readonly List<int> _recent = new List<int>();

        /// <param name="sizes">La taille de chaque carte (au moins deux assez différentes).</param>
        public CardDuel(IReadOnlyList<float> sizes, Random random)
        {
            _sizes = sizes;
            _random = random;
            var starts = new List<int>();
            for (int i = 0; i < sizes.Count; i++) if (Candidates(i, true, false).Count + Candidates(i, false, false).Count > 0) starts.Add(i);
            if (starts.Count == 0) throw new ArgumentException("Il faut au moins deux cartes de tailles différentes.", nameof(sizes));
            Known = starts[random.Next(starts.Count)];
            Remember(Known);
            Draw();
        }

        public int Known { get; private set; }
        public int Hidden { get; private set; }
        public int Streak { get; private set; }
        public bool Won => Streak >= Goal;

        /// <summary>La réponse du joueur ; vrai si elle est bonne.</summary>
        public bool Answer(bool bigger)
        {
            bool right = _sizes[Hidden] > _sizes[Known] == bigger;
            Streak = right ? Streak + 1 : 0;
            return right;
        }

        /// <summary>La carte qu'on vient de découvrir devient la carte connue, et une autre arrive.</summary>
        public void Next()
        {
            Known = Hidden;
            Draw();
        }

        private void Draw()
        {
            foreach (bool fresh in new[] { true, false })
            {
                List<int> bigger = Candidates(Known, true, fresh), smaller = Candidates(Known, false, fresh);
                if (bigger.Count + smaller.Count == 0) continue;
                // D'abord le côté, à pile ou face : sinon une petite bête annoncerait presque toujours « plus gros ».
                List<int> side = smaller.Count == 0 || (bigger.Count > 0 && _random.Next(2) == 0) ? bigger : smaller;
                Hidden = side[_random.Next(side.Count)];
                Remember(Hidden);
                return;
            }
        }

        private List<int> Candidates(int than, bool bigger, bool fresh)
        {
            var found = new List<int>();
            for (int i = 0; i < _sizes.Count; i++)
            {
                float big = bigger ? _sizes[i] : _sizes[than], small = bigger ? _sizes[than] : _sizes[i];
                if (big >= small * MinRatio && !(fresh && _recent.Contains(i))) found.Add(i);
            }

            return found;
        }

        private void Remember(int card)
        {
            _recent.Add(card);
            if (_recent.Count > Memory) _recent.RemoveAt(0);
        }
    }
}
