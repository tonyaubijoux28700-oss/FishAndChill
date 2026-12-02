using System.Collections.Generic;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Story
{
    /// <summary>
    /// Le coin isolé de l'arrivée et le chemin jusqu'à l'aquarium : un parcours en largeur des cases où l'on tient debout,
    /// depuis la porte de l'aquarium ; le coin est la case du bord de mer la plus éloignée à vol d'oiseau parmi celles
    /// qu'on rejoint en moins de <see cref="MaxSteps"/> pas. Le chemin va du coin (premier point) à la porte (dernier).
    /// </summary>
    public static class IntroPath
    {
        private const float Radius = 0.3f;
        private const int MaxSteps = 60;
        private const int MinSteps = 24;

        private static readonly Vector2Int[] Neighbours =
        {
            new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1),
        };

        public static List<Vector2> Find(WorldMap map, Vector2 door)
        {
            Vector2 Cell(Vector2Int c) => door + new Vector2(c.x, c.y);
            bool Open(Vector2Int c) => map.CanStandAt(Cell(c), Radius) && !map.IsWater(Cell(c));

            var parent = new Dictionary<Vector2Int, Vector2Int>();
            var steps = new Dictionary<Vector2Int, int>();
            var queue = new Queue<Vector2Int>();
            parent[Vector2Int.zero] = Vector2Int.zero;
            steps[Vector2Int.zero] = 0;
            queue.Enqueue(Vector2Int.zero);
            Vector2Int best = Vector2Int.zero;
            float bestScore = -1f;
            while (queue.Count > 0)
            {
                Vector2Int c = queue.Dequeue();
                int s = steps[c];
                if (s >= MinSteps && OnShore(map, Cell(c)))
                {
                    float score = c.sqrMagnitude;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = c;
                    }
                }

                if (s >= MaxSteps) continue;
                foreach (Vector2Int d in Neighbours)
                {
                    Vector2Int n = c + d;
                    if (steps.ContainsKey(n) || !Open(n)) continue;
                    if (d.x != 0 && d.y != 0 && (!Open(new Vector2Int(c.x + d.x, c.y)) || !Open(new Vector2Int(c.x, c.y + d.y)))) continue;
                    steps[n] = s + 1;
                    parent[n] = c;
                    queue.Enqueue(n);
                }
            }

            if (bestScore < 0f) return null;
            var path = new List<Vector2>();
            for (Vector2Int c = best; ; c = parent[c])
            {
                path.Add(Cell(c));
                if (c == Vector2Int.zero) break;
            }

            return path;
        }

        /// <summary>Sur le sable du bord de mer : l'eau à moins de deux cases, mais pas tout autour.</summary>
        private static bool OnShore(WorldMap map, Vector2 point)
        {
            int water = 0;
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                if (map.IsWater(point + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 2f)) water++;
            }

            return water >= 2 && water <= 4;
        }
    }
}
