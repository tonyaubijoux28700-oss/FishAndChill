using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Tuiles de transition arrondies (double grille) : pour chacun des 16 masques de coins, dessine la
    /// matière (lagon, sable ou herbe) là où le champ lissé dépasse 0,5, avec une bordure intérieure et
    /// un liseré extérieur (écume, sable mouillé, lisière d'herbe). Le reste est transparent : la couche
    /// du dessous apparaît.
    /// </summary>
    public static class TransitionArt
    {
        public sealed class Style
        {
            /// <summary>Texture de la matière (carrée, 16 ou 32 px, périodique).</summary>
            public Color[,] Fill;

            /// <summary>Largeur (en unités de champ) de la bordure intérieure, et sa couleur.</summary>
            public float InnerBand;
            public Color InnerColor;
            public float InnerBlend = 1f;

            /// <summary>Liseré extérieur (au-delà de la frontière), et sa couleur ; null = aucun.</summary>
            public float OuterBand;
            public Color? OuterColor;

            /// <summary>Le liseré extérieur est tramé (un pixel sur deux) pour un fondu doux.</summary>
            public bool DitherOuter;

            /// <summary>
            /// Dégradé (en unités de champ de part et d'autre de la frontière, 0 = aucun) : une teinte à mi-chemin entre la
            /// matière et <see cref="OuterColor"/>, de plus en plus dense en trame ordonnée en approchant de la frontière,
            /// puis de plus en plus clairsemée au-delà ; aucune ligne nette. Remplace le liseré et la bordure intérieure.
            /// </summary>
            public float Fade;
        }

        /// <summary>Seuils de trame ordonnée 4×4 (Bayer), entre 0 et 1.</summary>
        private static readonly float[] Bayer =
        {
            0.03f, 0.53f, 0.16f, 0.66f, 0.78f, 0.28f, 0.91f, 0.41f, 0.22f, 0.72f, 0.09f, 0.59f, 0.97f, 0.47f, 0.84f, 0.34f,
        };

        public static Color[,] Build(int mask, Style style)
        {
            int size = style.Fill.GetLength(0); // 16 px (zones) ou 32 px (île principale, en volume)
            var p = new Color[size, size];
            SmoothTerrain.MaskCorners(mask, out float bl, out float br, out float tl, out float tr);

            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float u = (x + 0.5f) / size;
                    float v = (y + 0.5f) / size;
                    float f = SmoothTerrain.Field(bl, br, tl, tr, u, v);
                    const float t = SmoothTerrain.Threshold;

                    if (f >= t)
                    {
                        Color c = style.Fill[x, y];
                        if (style.Fade > 0f && f < t + style.Fade)
                        {
                            // Côté matière : de plus en plus de pixels de la teinte intermédiaire en approchant de la frontière.
                            float inside = (f - t) / style.Fade; // 0 contre la frontière, 1 au bout du dégradé
                            if (1f - inside > Bayer[(x % 4) * 4 + y % 4])
                            {
                                c = Color.Lerp(style.OuterColor ?? c, c, 0.5f);
                            }
                        }
                        else if (f < t + style.InnerBand && mask != 15)
                        {
                            c = Color.Lerp(c, style.InnerColor, style.InnerBlend);
                        }

                        p[x, y] = c;
                    }
                    else if (style.Fade > 0f && f >= t - style.Fade)
                    {
                        float k = (f - (t - style.Fade)) / style.Fade; // 1 contre la frontière, 0 au bout du dégradé
                        if (k > Bayer[(x % 4) * 4 + y % 4])
                        {
                            // Côté extérieur : la teinte intermédiaire s'éclaircit en trame jusqu'à laisser voir la couche du dessous.
                            p[x, y] = Color.Lerp(style.OuterColor ?? style.Fill[x, y], style.Fill[x, y], 0.5f);
                        }
                    }
                    else if (style.OuterColor.HasValue && f >= t - style.OuterBand && mask != 0)
                    {
                        if (!style.DitherOuter || (x + y) % 2 == 0)
                        {
                            p[x, y] = style.OuterColor.Value;
                        }
                    }
                }
            }

            return p;
        }
    }
}
