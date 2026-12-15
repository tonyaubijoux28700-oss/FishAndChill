using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Outils communs aux artefacts des légendes : taille du cadre, découpe en fragments qui se superposent à l'artefact entier, centre
    /// et silhouette. Tableaux [x, y] avec y depuis le bas.
    /// </summary>
    public static class LegendArt
    {
        public const int IdolWidth = 48;
        public const int IdolHeight = 64;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        /// <summary>
        /// Découpe un fragment dans un artefact entier : <paramref name="pieceOf"/> donne le numéro du fragment de chaque
        /// pixel (y depuis le bas). Le fragment garde le cadre de l'artefact ; sa cassure est assombrie.
        /// </summary>
        public static Color[,] Cut(Color[,] full, System.Func<int, int, int> pieceOf, int piece)
        {
            int w = full.GetLength(0), h = full.GetLength(1);
            var p = new Color[w, h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (full[x, y].a < 0.01f || pieceOf(x, y) != piece)
                    {
                        continue;
                    }

                    bool edge = false;
                    for (int dx = -1; dx <= 1 && !edge; dx++)
                    {
                        for (int dy = -1; dy <= 1 && !edge; dy++)
                        {
                            int a = x + dx, b = y + dy;
                            edge = a >= 0 && b >= 0 && a < w && b < h && full[a, b].a > 0.01f && pieceOf(a, b) != piece;
                        }
                    }

                    p[x, y] = edge ? Darker(full[x, y], 0.62f) : full[x, y];
                }
            }

            return p;
        }

        /// <summary>Centre de ce qui est dessiné dans le cadre (0 à 1).</summary>
        public static Vector2 Center(Color[,] p)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            int xMin = w, xMax = -1, yMin = h, yMax = -1;
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (p[x, y].a < 0.01f) continue;
                    xMin = Mathf.Min(xMin, x);
                    xMax = Mathf.Max(xMax, x);
                    yMin = Mathf.Min(yMin, y);
                    yMax = Mathf.Max(yMax, y);
                }
            }

            return xMax < 0 ? new Vector2(0.5f, 0.5f) : new Vector2((xMin + xMax + 1) * 0.5f / w, (yMin + yMax + 1) * 0.5f / h);
        }

        /// <summary>Un artefact en ombre sombre et transparente : la place des fragments manquants.</summary>
        public static Color[,] Silhouette(Color[,] full)
        {
            int w = full.GetLength(0), h = full.GetLength(1);
            var p = new Color[w, h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (full[x, y].a > 0.01f)
                    {
                        p[x, y] = C(0.46f, 0.56f, 0.68f, 0.5f);   // assez clair pour se voir sur les cases sombres
                    }
                }
            }

            return p;
        }
    }
}
