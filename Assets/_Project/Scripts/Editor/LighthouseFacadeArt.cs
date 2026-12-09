using System;
using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Façade du phare en volume (80×240, 2,5 × 7,5 cases, 32 px par case, y depuis le haut) : dessinée sur une grille de
    /// 64×192 agrandie de 1,25 ; pied à 10 px du bas, centre de la lanterne à 47,5 px du haut (le faisceau de nuit en part).
    /// </summary>
    public static class LighthouseFacadeArt
    {
        /// <summary>Le dessin est fait sur une grille de 64×192 puis agrandi de ce facteur (les formes, pas les pixels).</summary>
        private const float Scale = 1.25f;
        public const int Width = 80;
        public const int Height = 240;
        private const float LanternY = 38f;
        private const float Foot = 10f;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color White = C(0.97f, 0.96f, 0.92f);
        private static readonly Color Iron = C(0.18f, 0.19f, 0.22f);
        private static readonly Color Brass = C(0.88f, 0.70f, 0.32f);
        private static readonly Color Light = C(1f, 0.92f, 0.58f);
        private static readonly Color Stone = C(0.64f, 0.62f, 0.58f);

        /// <summary>Pied du phare (10 px sur 240).</summary>
        public static readonly Vector2 Pivot = new Vector2(0.5f, Foot / Height);

        /// <summary>Centre de la lanterne, en unités au-dessus du pivot.</summary>
        public static readonly Vector2 LanternOffset = new Vector2(0f, (Height - Foot - LanternY * Scale) / PixelsPerUnit);

        /// <summary>
        /// Phare de granit : tour en blocs qui s'affine, bandeau rouge sous la galerie, fenêtres éclairées en quinconce le
        /// long de l'escalier, porte en arc dans un encadrement de pierre claire et ses marches, rochers moussus et ancre
        /// appuyée ; galerie sur consoles de pierre, balustrade de fer forgé à volutes, lanterne à vitres en losanges de
        /// laiton, coupole de cuivre vert-de-gris à côtes, boule et girouette.
        /// </summary>
        public static Color[,] Exterior()
        {
            var cv = new ScaledCanvas(new VolumeCanvas(Width, Height), Scale);
            Color granite = C(0.74f, 0.72f, 0.68f), copper = C(0.38f, 0.68f, 0.60f), red = C(0.78f, 0.24f, 0.22f);
            const float baseY = 170f, topY = 66f;
            float Half(float y) => Mathf.Lerp(14f, 20f, (y - topY) / (baseY - topY));

            // Tour de granit en blocs, un bandeau rouge sous la galerie.
            cv.Piece((x, y) => y > topY && y < baseY && Mathf.Abs(x - 32f) < Half(y), granite, 12f, (x, y, c) =>
            {
                if (y < topY + 10) return y == (int)topY + 9 ? Darker(red, 0.7f) : red;
                int row = ((int)baseY - y) / 8;
                if (((int)baseY - y) % 8 == 0 || (x + row % 2 * 6) % 12 == 0) return Darker(c, 0.78f);
                return (x * 7 + y * 13) % 11 == 0 ? Darker(c, 0.9f) : (x * 3 + y * 5) % 17 == 0 ? Darker(c, 1.08f) : c;
            });

            // Fenêtres en arc éclairées, en quinconce le long de l'escalier.
            foreach ((float wx, float wy) in new[] { (28f, 128f), (36f, 100f), (30f, 80f) })
            {
                cv.Piece(Union(Box(wx - 4, wy - 2, wx + 4, wy + 8), Ellipse(wx, wy - 2, 4f, 4f)), C(0.90f, 0.88f, 0.84f), 1.5f);
                cv.Piece(Union(Box(wx - 2.5f, wy - 2, wx + 2.5f, wy + 7), Ellipse(wx, wy - 2, 2.5f, 2.5f)), Light, 1.5f, null, 0.8f, 0.85f);
            }

            // Porte en arc dans un encadrement de pierre claire, marches.
            cv.Piece(Union(Box(22, 148, 42, 172), Ellipse(32f, 148f, 10f, 8f)), C(0.88f, 0.86f, 0.82f), 2.5f,
                (x, y, c) => y < 148 && (int)(Mathf.Atan2(148f - y, x - 32f) * 5f) % 2 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Union(Box(25, 150, 39, 172), Ellipse(32f, 150f, 7f, 6f)), C(0.46f, 0.30f, 0.20f), 2f,
                (x, y, c) => x == 32 ? Darker(c, 0.7f) : (y - 150) % 7 == 0 ? Darker(c, 0.82f) : c);
            cv.Piece(Ellipse(35f, 162f, 1f, 1f), Brass, 1f);
            cv.Piece(Union(Box(20, 172, 44, 176), Box(17, 176, 47, 180)), Stone, 1.5f, (x, y, c) => y == 176 ? Darker(c, 0.8f) : c);

            // Rochers au pied, touffes d'herbe, ancre appuyée.
            Rocks(cv);
            cv.Piece(Union(Capsule(52f, 160f, 54f, 178f, 1.2f), Capsule(48f, 163f, 56f, 163f, 1f)), C(0.30f, 0.32f, 0.36f), 1f);
            cv.Piece((x, y) => { float d = Vector2.Distance(new Vector2(x, y), new Vector2(54f, 176f)); return d < 5f && d > 3.4f && y > 176f; }, C(0.30f, 0.32f, 0.36f), 1f);

            // Galerie sur consoles de pierre, balustrade de fer forgé.
            for (int k = 0; k < 6; k++)
            {
                float kx = 10f + k * 8.8f;
                cv.Piece((x, y) => y > 63 && y < 72 && Mathf.Abs(x - kx) < (72 - y) * 0.4f, Stone, 1.5f);
            }

            cv.Piece(Box(3, 58, 61, 65), C(0.40f, 0.40f, 0.42f), 2f);
            Lantern(cv, Light, (x, y, c) =>
            {
                float u = x - 32f, v = y - LanternY;
                return Mathf.Abs(Mathf.Repeat(u + v, 8f) - 4f) < 0.6f || Mathf.Abs(Mathf.Repeat(u - v, 8f) - 4f) < 0.6f ? Brass : c;   // losanges
            });
            Railing(cv, Iron, true);

            // Coupole de cuivre à côtes, boule et flèche.
            cv.Piece((x, y) => y < 22f && Ellipse(32f, 22f, 18f, 14f)(x, y), copper, 8f, (x, y, c) => (x - 32) % 6 == 0 ? Darker(c, 0.82f) : c);
            cv.Piece(Box(12, 19, 52, 24), Darker(copper, 0.8f), 1.5f);
            cv.Piece(Capsule(32f, 1f, 32f, 9f, 1f), Iron, 1f);
            cv.Piece(Ellipse(32f, 8f, 2.2f, 2.2f), Brass, 1.5f);
            cv.Piece(Union(Capsule(26f, 3f, 38f, 3f, 0.6f), (x, y) => x > 38 && x < 42 && Mathf.Abs(y - 3f) < (42 - x) * 0.8f), Iron, 0.6f);

            return Finish(cv);
        }

        // ======================================================================

        private static void Lantern(ScaledCanvas cv, Color glow, Func<int, int, Color, Color> glazing)
        {
            cv.Piece(Box(17, 20, 47, 58), glow, 4f, (x, y, c) =>
                glazing(x, y, Color.Lerp(c, C(1f, 0.99f, 0.85f), 1f - Mathf.Abs(y - LanternY) / 18f)), 0.8f, 0.85f);
            cv.Piece(Box(15, 54, 49, 59), Iron, 1.5f);
        }

        private static void Railing(ScaledCanvas cv, Color color, bool curls)
        {
            var parts = new List<Func<float, float, bool>> { Box(3, 44, 61, 47) };
            for (int x = 7; x <= 57; x += 10)
            {
                parts.Add(Box(x - 0.8f, 44, x + 0.8f, 59));
            }

            if (curls)
            {
                for (int x = 12; x <= 52; x += 10)
                {
                    float cx = x;
                    parts.Add((px, py) => { float d = Vector2.Distance(new Vector2(px, py), new Vector2(cx, 52f)); return d < 3f && d > 1.8f; });
                }
            }

            cv.Piece(Union(parts.ToArray()), color, 1f, null, 0.5f);
        }

        private static void Rocks(ScaledCanvas cv)
        {
            foreach ((float cx, float cy, float rx, float ry) in new[] { (12f, 178f, 13f, 9f), (52f, 179f, 12f, 8f), (32f, 182f, 18f, 7f), (4f, 183f, 6f, 5f), (60f, 182f, 5f, 4f) })
            {
                cv.Piece(Ellipse(cx, cy, rx, ry), Stone, 5f,
                    (x, y, c) => (x * 3 + y * 7) % 13 == 0 ? Darker(c, 0.72f) : (x * 5 + y) % 11 == 0 ? Darker(c, 1.1f) : c);
            }

            cv.Piece((x, y) => Union(Ellipse(10f, 170.5f, 7f, 2.2f), Ellipse(54f, 172f, 6f, 2f))(x, y) && (int)(x * 1.7f) % 3 != 0, C(0.40f, 0.62f, 0.30f), 1.5f);
        }

        private static Color[,] Finish(ScaledCanvas cv)
        {
            Color[,] p = cv.Canvas.Finish(C(0.12f, 0.08f, 0.09f));
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < 11; y++)
                {
                    float u = (x + 0.5f - 40f) / 37f, v = (y + 0.5f - 6f) / 5f;
                    if (u * u + v * v <= 1f && p[x, y].a < 0.01f) p[x, y] = C(0.05f, 0.14f, 0.08f, 0.32f);
                }
            }

            return p;
        }

        /// <summary>Toile agrandie : formes et textures reçoivent les coordonnées de la grille de départ.</summary>
        private sealed class ScaledCanvas
        {
            private readonly float _scale;

            public ScaledCanvas(VolumeCanvas canvas, float scale)
            {
                Canvas = canvas;
                _scale = scale;
            }

            public VolumeCanvas Canvas { get; }

            public void Piece(Func<float, float, bool> inside, Color baseColor, float bulge,
                Func<int, int, Color, Color> texture = null, float castShadow = 0.8f, float minLight = 0.42f)
            {
                float s = _scale;
                Canvas.Piece((x, y) => inside(x / s, y / s), baseColor, bulge * s,
                    texture == null ? null : (x, y, c) => texture(Mathf.FloorToInt((x + 0.5f) / s), Mathf.FloorToInt((y + 0.5f) / s), c), castShadow, minLight);
            }
        }
    }
}
