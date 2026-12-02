using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Salle de la banquise à l'aquarium, même découpage que les autres (passage de 2 cases puis salle de 24 cases,
    /// 416×288 à 16 px par case) : plancher de bouleau clair, mur de rondins blanchis givré en haut ; bassin d'eau
    /// glacée sous un plafond de banquise aux bords déchiquetés (glaçons qui pendent), fond de galets sombres, laminaires
    /// brunes. Mobilier : cabane de pêche miniature, inukshuk de pierre, lampe à huile (style en volume).
    /// </summary>
    public static class AquariumIceArt
    {
        public const int Width = 416;
        public const int Height = 288;
        private const int Room = 32;
        private const int TankLeft = Room + 20;
        private const int TankRight = Width - 21;
        private const int TankBottom = 180;
        private const int TankTop = 282;
        private const int Frame = 5;
        private const int WaterLine = 272;
        private const int StandBottom = 166;
        private const int PassageBottom = 51;
        private const int PassageTop = 96;

        private static readonly Color Birch = C(0.82f, 0.74f, 0.58f);
        private static readonly Color Whitewash = C(0.86f, 0.88f, 0.90f);
        private static readonly Color Grey = C(0.42f, 0.44f, 0.48f);
        private static readonly Color Frost = C(0.92f, 0.97f, 1f);
        private static readonly Color DeepCold = C(0.03f, 0.10f, 0.20f);
        private static readonly Color TopCold = C(0.20f, 0.40f, 0.56f);
        private static readonly Color IceSheet = C(0.74f, 0.88f, 0.96f);

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);
        private static Color S(Color c, float light) => DetailedFish.Shade(c, light);

        /// <summary>Passage puis salle de la banquise, 416×288 (y depuis le bas).</summary>
        public static Color[,] IceRoom()
        {
            var p = new Color[Width, Height];

            // Plancher de lames de bouleau clair, joints décalés.
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < StandBottom; y++)
                {
                    int row = y / 10;
                    Color c = row % 2 == 0 ? Birch : S(Birch, 1.05f);
                    if (y % 10 == 0 || (x + row * 37) % 72 == 0) c = S(Birch, 0.74f);
                    if (Mathf.PerlinNoise(x * 0.08f, y * 0.5f) > 0.72f) c = S(c, 0.93f);
                    p[x, y] = c;
                }
            }

            // Mur du fond : rondins blanchis, couche de givre en haut.
            for (int x = Room; x < Width; x++)
            {
                for (int y = StandBottom; y < Height; y++)
                {
                    int ly = (y - StandBottom) % 12;
                    Color c = ly < 2 ? S(Whitewash, 0.76f) : ly < 4 ? S(Whitewash, 0.9f) : Whitewash;
                    if (y > Height - 14 - Mathf.PerlinNoise(x * 0.2f, 1f) * 8f) c = Frost;
                    p[x, y] = c;
                }
            }

            // Meuble du bassin en bois gris délavé.
            PixelArt.Rect(p, TankLeft - 4, StandBottom, TankRight + 4, TankBottom - 1, Grey);
            for (int x = TankLeft - 4; x <= TankRight + 4; x++)
            {
                if (x % 12 == 0) PixelArt.Rect(p, x, StandBottom + 2, x, TankBottom - 3, S(Grey, 0.7f));
                PixelArt.Set(p, x, TankBottom - 3, Frost);
            }

            DrawTank(p);

            // Murs latéraux sombres ; ouverture du passage à gauche.
            PixelArt.Rect(p, Room, 0, Room + 9, Height - 1, C(0.18f, 0.20f, 0.24f));
            PixelArt.Rect(p, Width - 10, 0, Width - 1, Height - 1, C(0.18f, 0.20f, 0.24f));
            PixelArt.Rect(p, Width - 10, 0, Width - 10, StandBottom, Grey);

            PixelArt.Rect(p, 0, 0, Room + 9, PassageBottom - 1, C(0.06f, 0.06f, 0.07f));
            PixelArt.Rect(p, 0, PassageTop + 6, Room + 9, Height - 1, C(0.06f, 0.06f, 0.07f));
            for (int x = 0; x <= Room + 9; x++)
            {
                for (int y = PassageBottom; y <= PassageTop; y++) p[x, y] = y % 10 == 0 ? S(Birch, 0.74f) : Birch;
            }

            PixelArt.Rect(p, 0, PassageTop + 1, Room + 9, PassageTop + 5, Grey);
            PixelArt.Rect(p, Room + 10, PassageBottom - 1, Room + 10, PassageTop + 4, Grey);
            return p;
        }

        /// <summary>Bassin d'eau glacée : plafond de banquise et glaçons, galets sombres, laminaires brunes.</summary>
        private static void DrawTank(Color[,] p)
        {
            int left = TankLeft + Frame;
            int right = TankRight - Frame;
            int bottom = TankBottom + Frame;
            PixelArt.Rect(p, TankLeft, TankBottom, TankRight, TankTop, Grey);
            PixelArt.Rect(p, TankLeft, TankTop - 1, TankRight, TankTop, Frost);

            for (int x = left; x <= right; x++)
            {
                // Le dessous de la banquise : bord déchiqueté, plus épais par endroits.
                int iceBottom = WaterLine - 4 - Mathf.RoundToInt(Mathf.PerlinNoise(x * 0.07f, 3f) * 10f);
                for (int y = bottom; y <= TankTop - Frame; y++)
                {
                    Color c;
                    if (y >= iceBottom)
                    {
                        c = y > iceBottom + 2 ? IceSheet : S(IceSheet, 0.82f);
                        if ((x * 3 + y) % 17 == 0) c = Frost;
                    }
                    else
                    {
                        float t = Mathf.InverseLerp(bottom, iceBottom, y);
                        c = Color.Lerp(DeepCold, TopCold, Mathf.Round(t * 7f) / 7f);
                        // Lumière qui filtre à travers la glace, en colonnes pâles.
                        if (Mathf.Repeat(x * 0.9f - y * 0.3f, 60f) < 6f && t > 0.4f) c = Color.Lerp(c, IceSheet, 0.15f);
                    }

                    p[x, y] = c;
                }

                // Glaçons qui pendent sous la glace.
                if (x % 23 == 7)
                {
                    int len = 4 + (x * 7) % 9;
                    for (int k = 1; k <= len; k++) PixelArt.Set(p, x, iceBottom - k, k > len - 2 ? S(IceSheet, 0.85f) : IceSheet);
                }
            }

            // Fond de galets sombres arrondis.
            var random = new System.Random(9393);
            for (int x = left; x <= right; x++)
            {
                int top = bottom + 5 + Mathf.RoundToInt(Mathf.Sin(x * 0.05f) * 2f);
                for (int y = bottom; y <= top; y++) p[x, y] = C(0.26f, 0.28f, 0.32f);
            }

            for (int i = 0; i < 70; i++)
            {
                int gx = left + random.Next(0, right - left), gy = bottom + 2 + random.Next(0, 6);
                Color stone = random.Next(3) == 0 ? C(0.48f, 0.50f, 0.54f) : C(0.36f, 0.38f, 0.42f);
                for (int dx = -2; dx <= 2; dx++) for (int dy = -1; dy <= 1; dy++) if (dx * dx + dy * dy * 3 <= 5) PixelArt.Set(p, gx + dx, gy + dy, dy > 0 ? S(stone, 1.15f) : stone);
            }

            // Grands rochers et laminaires brunes.
            for (int i = 0; i < 3; i++)
            {
                int rx = left + 50 + i * (right - left - 100) / 2 + random.Next(-14, 14);
                int half = 14 + random.Next(0, 8), rh = 16 + random.Next(0, 12);
                for (int y = 0; y <= rh; y++)
                {
                    int w = Mathf.RoundToInt(half * Mathf.Sqrt(1f - (y / (float)rh) * (y / (float)rh)));
                    for (int x = -w; x <= w; x++) PixelArt.Set(p, rx + x, bottom + 4 + y, x < -w / 3 ? C(0.46f, 0.48f, 0.52f) : x > w / 3 ? C(0.28f, 0.30f, 0.34f) : C(0.38f, 0.40f, 0.44f));
                }
            }

            for (int i = 0; i < 10; i++)
            {
                int kx = left + 10 + random.Next(0, right - left - 20);
                int height = 20 + random.Next(0, 44);
                Color kelp = i % 2 == 0 ? C(0.42f, 0.34f, 0.16f) : C(0.32f, 0.26f, 0.12f);
                for (int y = 0; y < height; y++)
                {
                    int x = kx + Mathf.RoundToInt(Mathf.Sin(y * 0.12f + i) * 3f);
                    PixelArt.Rect(p, x, bottom + 4 + y, x + 1, bottom + 4 + y, kelp);
                    if (y % 11 == 5) PixelArt.Rect(p, x + 2, bottom + 4 + y, x + 5, bottom + 5 + y, S(kelp, 1.15f));   // fronde
                }
            }
        }

        /// <summary>Vitre du bassin : cadre de bois gris givré, reflets obliques, montants. Même taille que la salle.</summary>
        public static Color[,] TankGlass()
        {
            var p = new Color[Width, Height];
            int left = TankLeft + Frame;
            int right = TankRight - Frame;
            int bottom = TankBottom + Frame;
            for (int x = TankLeft; x <= TankRight; x++)
            {
                for (int y = TankBottom; y <= TankTop; y++)
                {
                    bool inside = x >= left && x <= right && y >= bottom && y <= TankTop - Frame;
                    if (!inside) p[x, y] = y >= TankTop - 1 || y == TankBottom + 1 ? Frost : x < left ? Grey : S(Grey, 0.8f);
                }
            }

            for (int x = left; x <= right; x++)
            {
                for (int y = bottom; y <= WaterLine; y++)
                {
                    int band = (x - y + 900) % 96;
                    if (band < 3 || band == 7) p[x, y] = C(1f, 1f, 1f, band == 7 ? 0.08f : 0.12f);
                }
            }

            foreach (int x in new[] { TankLeft + 115, TankRight - 115 })
            {
                for (int y = bottom; y <= TankTop - Frame; y++)
                {
                    p[x, y] = C(0.24f, 0.26f, 0.30f, 0.9f);
                    p[x + 1, y] = C(0.86f, 0.92f, 0.98f, 0.9f);
                }
            }

            return p;
        }

        // ---------- Mobilier (style en volume, 16 px par case comme les autres meubles) ----------

        /// <summary>Cabane de pêche miniature, rouge, sur un socle de glace (48×52).</summary>
        public static Color[,] ShackModel()
        {
            var cv = new VolumeCanvas(48, 52);
            cv.Piece(Box(4, 42, 44, 52), C(0.70f, 0.84f, 0.94f), 2f, (x, y, c) => y == 44 ? Frost : c);
            cv.Piece(Box(12, 22, 36, 42), C(0.78f, 0.18f, 0.16f), 2.5f, (x, y, c) => (x - 12) % 5 == 0 ? S(c, 0.75f) : c);
            cv.Piece(Box(21, 30, 27, 42), C(0.40f, 0.10f, 0.08f), 1f);
            cv.Piece((x, y) => y > 10 && y < 24 && Mathf.Abs(x - 24f) < 16f - (24f - y) * 1.1f, Frost, 2.5f);
            cv.Piece(Box(30, 6, 33, 16), C(0.40f, 0.40f, 0.44f), 1f);
            return cv.Finish(C(0.10f, 0.08f, 0.10f));
        }

        /// <summary>Inukshuk de pierres empilées, bras écartés (32×52).</summary>
        public static Color[,] InukshukStatue()
        {
            var cv = new VolumeCanvas(32, 52);
            Color stone = C(0.52f, 0.52f, 0.56f);
            cv.Piece(Box(8, 34, 13, 52), stone, 2f);
            cv.Piece(Box(19, 34, 24, 52), S(stone, 0.92f), 2f);
            cv.Piece(Box(6, 27, 26, 34), S(stone, 1.06f), 2f);
            cv.Piece(Box(1, 21, 31, 27), stone, 2f);
            cv.Piece(Box(9, 10, 23, 21), S(stone, 0.92f), 2f);
            cv.Piece(Box(11, 2, 21, 10), stone, 2f);
            cv.Piece(Box(1, 20, 31, 22), Frost, 1f);
            return cv.Finish(C(0.12f, 0.12f, 0.16f));
        }

        /// <summary>Lampe à huile de laiton suspendue, verre ambré allumé (24×44).</summary>
        public static Color[,] OilLamp()
        {
            var cv = new VolumeCanvas(24, 44);
            Color brass = C(0.80f, 0.60f, 0.26f);
            cv.Piece(Box(11, 0, 13, 10), C(0.30f, 0.30f, 0.32f), 1f);
            cv.Piece(Box(6, 10, 18, 14), brass, 1.5f);
            cv.Piece(Ellipse(12f, 24f, 7f, 10f), C(1f, 0.80f, 0.40f), 3f, (x, y, c) => Mathf.Abs(x - 12) < 2 && y > 22 && y < 28 ? C(1f, 0.96f, 0.80f) : c);
            cv.Piece(Box(5, 33, 19, 38), brass, 2f);
            cv.Piece(Ellipse(12f, 40f, 8f, 3f), S(brass, 0.85f), 2f);
            return cv.Finish(C(0.14f, 0.10f, 0.06f));
        }
    }
}
