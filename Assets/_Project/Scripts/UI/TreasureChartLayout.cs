using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// Mise en place de la carte au trésor du monde (onglet « Trésors ») : l'ordre de la route qui relie les zones (d'ouest
    /// en est) et le côté où poser l'étiquette de chaque zone sans couvrir un repère voisin ni une autre étiquette.
    /// </summary>
    public static class TreasureChartLayout
    {
        /// <summary>Côtés essayés pour l'étiquette, dans l'ordre : dessous, dessus, à droite, à gauche.</summary>
        public enum Side { Below, Above, Right, Left }

        /// <summary>Les indices des repères triés d'ouest en est (de bas en haut à longitude égale).</summary>
        public static int[] RouteOrder(IReadOnlyList<Vector2> positions)
        {
            var order = new List<int>();
            for (int i = 0; i < positions.Count; i++) order.Add(i);
            order.Sort((a, b) =>
            {
                int byX = positions[a].x.CompareTo(positions[b].x);
                return byX != 0 ? byX : positions[a].y.CompareTo(positions[b].y);
            });
            return order.ToArray();
        }

        /// <summary>Centre de l'étiquette d'un repère, du côté donné (repère de rayon <paramref name="radius"/>).</summary>
        public static Vector2 LabelCenter(Vector2 marker, Side side, float radius, Vector2 label)
        {
            switch (side)
            {
                case Side.Above: return marker + new Vector2(0f, radius + label.y * 0.5f + 2f);
                case Side.Right: return marker + new Vector2(radius + label.x * 0.5f + 4f, 0f);
                case Side.Left: return marker - new Vector2(radius + label.x * 0.5f + 4f, 0f);
                default: return marker - new Vector2(0f, radius + label.y * 0.5f + 2f);
            }
        }

        /// <summary>
        /// Pour chaque repère (positions en pixels, y vers le haut), le premier côté où son étiquette (de la taille
        /// donnée) ne touche ni un autre repère ni une étiquette déjà posée ; dessous si aucun ne convient.
        /// </summary>
        public static Side[] LabelSides(IReadOnlyList<Vector2> markers, float radius, IReadOnlyList<Vector2> labelSizes)
        {
            var sides = new Side[markers.Count];
            var placed = new List<Rect>();
            for (int i = 0; i < markers.Count; i++)
            {
                sides[i] = Side.Below;
                Rect chosen = Box(LabelCenter(markers[i], Side.Below, radius, labelSizes[i]), labelSizes[i]);
                foreach (Side side in new[] { Side.Below, Side.Above, Side.Right, Side.Left })
                {
                    Rect box = Box(LabelCenter(markers[i], side, radius, labelSizes[i]), labelSizes[i]);
                    if (Clear(box, i, markers, radius, placed))
                    {
                        sides[i] = side;
                        chosen = box;
                        break;
                    }
                }

                placed.Add(chosen);
            }

            return sides;
        }

        private static Rect Box(Vector2 center, Vector2 size) => new Rect(center - size * 0.5f, size);

        private static bool Clear(Rect box, int self, IReadOnlyList<Vector2> markers, float radius, List<Rect> placed)
        {
            for (int j = 0; j < markers.Count; j++)
            {
                if (j == self) continue;
                var marker = new Rect(markers[j] - Vector2.one * radius, Vector2.one * radius * 2f);
                if (box.Overlaps(marker)) return false;
            }

            foreach (Rect other in placed)
            {
                if (box.Overlaps(other)) return false;
            }

            return true;
        }
    }
}
