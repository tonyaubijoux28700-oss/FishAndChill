using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le haut du phare dans le style en volume (<see cref="VolumeCanvas"/>, 32 px par case), y compté depuis le haut :
    /// la galerie ronde (320×256, 10×8 cases) vue de dessus, plancher de fonte riveté posé sur la mer lointaine,
    /// balustrade rouge tout autour (ouverte en bas sur la trappe de l'escalier), rouleau de cordage, seau et caisse
    /// de pétrole ; à part, la lanterne vitrée (lentille dorée, dôme rouge) et la longue-vue sur trépied, triées avec
    /// le pêcheur. Les zones où l'on marche sont celles de <see cref="World.LighthouseTop"/>.
    /// </summary>
    public static class LighthouseTopArt
    {
        public const int Width = 320;
        public const int Height = 256;

        /// <summary>Centre de la galerie, rayons du plancher et de la balustrade (pixels, y depuis le haut).</summary>
        public const float Cx = 160f, Cy = 128f, FloorRx = 150f, FloorRy = 118f, RailRx = 142f, RailRy = 110f;

        public const int LanternWidth = 120, LanternHeight = 168;
        public static readonly Vector2 LanternPivot = new Vector2(0.5f, 14f / LanternHeight);
        /// <summary>Pied de la lanterne dans la pièce (pixels, y depuis le haut).</summary>
        public static readonly Vector2 LanternFoot = new Vector2(160f, 148f);

        public const int ScopeWidth = 56, ScopeHeight = 64;
        public static readonly Vector2 ScopePivot = new Vector2(0.5f, 4f / ScopeHeight);
        /// <summary>Pied de la longue-vue dans la pièce (pixels, y depuis le haut).</summary>
        public static readonly Vector2 ScopeFoot = new Vector2(250f, 64f);

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Iron = C(0.38f, 0.40f, 0.45f);
        private static readonly Color IronDark = C(0.20f, 0.21f, 0.25f);
        private static readonly Color Red = C(0.80f, 0.20f, 0.18f);
        private static readonly Color Brass = C(0.86f, 0.66f, 0.28f);

        public static Color[,] Room()
        {
            var cv = new VolumeCanvas(Width, Height);

            // Épaisseur de la galerie (on voit son bord sous le plancher) puis le plancher riveté.
            cv.Piece(Ellipse(Cx, Cy + 7f, FloorRx, FloorRy), IronDark, 1.5f,
                (x, y, c) => (x % 14 == 0) ? Darker(c, 0.75f) : c, 0f);
            cv.Piece(Ellipse(Cx, Cy, FloorRx, FloorRy), Iron, 1.2f,
                (x, y, c) =>
                {
                    float u = (x - Cx) / FloorRx, v = (y - Cy) / FloorRy;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Atan2(v, u) * Mathf.Rad2Deg + 180f;
                    bool ring = Mathf.Abs(Mathf.Repeat(r, 0.24f)) < 0.012f;
                    bool spoke = r > 0.34f && Mathf.Repeat(a, 30f) < 0.9f;
                    bool rivet = r > 0.34f && Mathf.Abs(Mathf.Repeat(r, 0.24f) - 0.03f) < 0.012f && Mathf.Repeat(a + 15f, 10f) < 1.4f;
                    Color plate = ((int)(a / 30f) + (int)(r / 0.24f)) % 2 == 0 ? c : Darker(c, 0.94f);
                    plate = Color.Lerp(plate, Darker(plate, 0.75f), Mathf.Clamp01((r - 0.85f) * 6f));   // bord plus sombre
                    return rivet ? C(0.62f, 0.64f, 0.70f) : ring || spoke ? Darker(c, 0.72f) : plate;
                }, 0.6f);

            // Trappe de l'escalier, en bas (ouverte, marches qui descendent dans le noir).
            cv.Piece(Box(140, 214, 180, 244), IronDark, 2f);
            cv.Piece(Box(144, 218, 176, 242), C(0.06f, 0.05f, 0.05f), 0.5f,
                (x, y, c) => (y - 218) % 7 < 2 ? C(0.36f, 0.24f, 0.14f) : c, 0f);

            // Balustrade : barreaux tout autour, main courante rouge, ouverte devant la trappe.
            for (int deg = 0; deg < 360; deg += 9)
            {
                float a = deg * Mathf.Deg2Rad;
                float px = Cx + Mathf.Cos(a) * RailRx, py = Cy + Mathf.Sin(a) * RailRy;
                if (py > Cy + RailRy - 14f && Mathf.Abs(px - Cx) < 26f) continue;   // ouverture de la trappe
                bool post = deg % 45 == 0;
                cv.Piece(Capsule(px, py - 14f, px, py, post ? 2.6f : 1.4f), post ? Iron : IronDark, 1.2f, null, 0.7f);
            }

            cv.Piece((x, y) =>
            {
                float u = (x - Cx) / RailRx, v = (y + 14f - Cy) / RailRy;
                float d = Mathf.Sqrt(u * u + v * v);
                bool gap = y + 14f > Cy + RailRy - 14f && Mathf.Abs(x - Cx) < 26f;
                return !gap && Mathf.Abs(d - 1f) < 0.022f;
            }, Red, 1.5f, (x, y, c) => y < Cy ? Darker(c, 0.85f) : c, 0.6f);

            // Rouleau de cordage, seau et caisse de pétrole, à gauche.
            cv.Piece(Ellipse(62, 170, 15, 10), C(0.78f, 0.64f, 0.40f), 3f,
                (x, y, c) => Mathf.Repeat(Mathf.Sqrt((x - 62) * (x - 62) + (y - 170) * (y - 170) * 2.2f), 4f) < 1.2f ? Darker(c, 0.7f) : c);
            cv.Piece(Ellipse(62, 170, 4, 3), C(0.30f, 0.22f, 0.14f), 1f);
            cv.Piece(Capsule(92, 176, 92, 186, 8f), C(0.56f, 0.60f, 0.66f), 3f, (x, y, c) => y == 180 ? Darker(c, 0.7f) : c);
            cv.Piece(Ellipse(92, 175, 7, 3), C(0.18f, 0.30f, 0.44f), 1f);
            cv.Piece(Box(46, 92, 78, 118), C(0.62f, 0.42f, 0.24f), 2.5f,
                (x, y, c) => x == 62 || y == 104 ? Darker(c, 0.7f) : (x * 3 + y) % 17 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Box(50, 86, 74, 92), C(0.50f, 0.32f, 0.18f), 2f);

            return cv.Finish(C(0.10f, 0.10f, 0.14f), 0.4f);
        }

        /// <summary>Largeur et hauteur de la mer autour de la galerie (32×20 cases, la galerie au milieu).</summary>
        public const int SeaWidth = 1024, SeaHeight = 640;

        /// <summary>
        /// Ce qu'on voit en bas, tout autour de la galerie (4 images en boucle) : la pointe nord de l'île sous la tour
        /// (herbe, chemin de terre qui monte du village, plage, rochers) et la mer tout autour, mêmes vagues que celles de l'île (tuiles
        /// <c>Eau_0</c> et <c>Eau_1</c>), eau claire et ressac au bord ; l'ombre de la galerie par-dessus.
        /// </summary>
        public static Color[,] Sea(int frame)
        {
            var p = new Color[SeaWidth, SeaHeight];
            Color deep = C(0.05f, 0.24f, 0.42f), foam = C(0.95f, 0.98f, 1f), shallow = C(0.46f, 0.86f, 0.84f);
            Color[,] waves = PixelArt.Load($"Assets/_Project/Art/Tiles/Eau_0_f{frame}.png"), others = PixelArt.Load($"Assets/_Project/Art/Tiles/Eau_1_f{frame}.png");
            int tile = waves.GetLength(0);
            Color grass = C(0.33f, 0.65f, 0.31f), grassDark = C(0.25f, 0.54f, 0.26f), grassLight = C(0.46f, 0.76f, 0.38f);
            Color sand = C(0.95f, 0.87f, 0.66f), sandShade = C(0.89f, 0.79f, 0.57f), wetSand = C(0.80f, 0.70f, 0.50f);
            Color rock = C(0.52f, 0.52f, 0.54f), rockDark = C(0.34f, 0.34f, 0.38f), rockLight = C(0.70f, 0.70f, 0.72f);
            Color path = C(0.78f, 0.64f, 0.42f), pathDark = C(0.66f, 0.52f, 0.34f);
            float cx = SeaWidth * 0.5f, cy = SeaHeight * 0.5f;
            float swell = Mathf.Sin(frame * Mathf.PI * 0.5f);   // le ressac avance et recule

            for (int x = 0; x < SeaWidth; x++)
            {
                // La pointe nord de l'île : la terre s'élargit vers le sud, la tour est posée sur sa pointe.
                float dx = Mathf.Abs(x - cx);
                float coast = cy + 70f - Mathf.Pow(dx / 300f, 1.6f) * 300f + (Mathf.PerlinNoise(x * 0.012f, 3.1f) - 0.5f) * 40f;
                for (int y = 0; y < SeaHeight; y++)
                {
                    float above = y - coast;   // > 0 : en mer, à cette distance du rivage
                    Color c;
                    if (above > 0f)
                    {
                        Color[,] water = (x / tile * 7 + y / tile * 13) % 5 < 2 ? others : waves;
                        c = water[x % tile, y % tile];
                        // La côte est en biais : distance au rivage, pas seulement vers le haut.
                        float shore = above / Mathf.Sqrt(1f + Mathf.Pow(dx / 300f, 1.2f) * 2.6f);
                        c = Color.Lerp(c, deep, Mathf.Clamp01((shore - 40f) / 190f) * 0.42f + Mathf.PerlinNoise(x * 0.008f + 4f, y * 0.011f) * 0.16f);
                        c = Color.Lerp(c, shallow, Mathf.Round(Mathf.Clamp01(1f - shore / 34f) * 5f) / 5f * 0.72f);   // eau claire près du bord
                        // Ressac : une ligne d'écume qui avance et recule, une seconde plus au large.
                        float wash = 2.5f + swell * 2f + (Mathf.PerlinNoise(x * 0.06f, frame * 0.3f) - 0.5f) * 4f;
                        float second = shore - 12f - swell * 4f - (Mathf.PerlinNoise(x * 0.05f, y * 0.05f) - 0.5f) * 7f;
                        if (shore < wash) c = foam;
                        else if (Mathf.Abs(second) < 1f && Mathf.PerlinNoise(x * 0.05f + frame * 0.2f, 2f) > 0.4f) c = Color.Lerp(c, Color.white, 0.65f);
                        c.a = 1f;
                    }
                    else
                    {
                        float inland = -above;
                        float n = Mathf.PerlinNoise(x * 0.05f, y * 0.05f);
                        if (inland < 7f) c = inland < 2.5f ? wetSand : (x * 7 + y * 3) % 11 == 0 ? sandShade : sand;   // plage
                        else if (inland < 12f) c = (x + y) % 5 == 0 ? grass : sand;                                      // sable dans l'herbe
                        else
                        {
                            double roll = ((x * 73856093) ^ (y * 19349663)) & 1023;
                            c = roll < 100 ? grassDark : roll < 160 ? grassLight : grass;
                            if (n > 0.68f) c = Color.Lerp(c, grassDark, 0.5f);
                            if (roll > 1018) c = (x + y) % 2 == 0 ? C(1f, 0.92f, 0.40f) : C(0.98f, 0.62f, 0.70f);   // fleurettes
                        }

                        // Rochers le long du rivage, près de la pointe.
                        float r = Mathf.PerlinNoise(x * 0.06f, y * 0.06f + 7f);
                        if (inland < 18f && dx < 330f && r > 0.62f) c = r > 0.74f ? rockLight : r > 0.67f ? rock : rockDark;

                        // Chemin de terre qui monte du village jusqu'à la porte du phare.
                        float pathX = cx + Mathf.Sin(y * 0.02f) * 14f;
                        if (y < cy - 80f && Mathf.Abs(x - pathX) < 9f) c = Mathf.Abs(x - pathX) > 7f || (x + y * 3) % 13 == 0 ? pathDark : path;
                    }

                    p[x, y] = c;
                }
            }

            // Ombre de la galerie sur ce qu'il y a dessous.
            for (int x = 0; x < SeaWidth; x++)
            {
                for (int y = 0; y < SeaHeight; y++)
                {
                    float u = (x - cx - 10f) / (FloorRx + 10f), v = (y - cy + 18f) / (FloorRy + 8f);
                    if (u * u + v * v <= 1f) p[x, y] = Color.Lerp(p[x, y], C(0.02f, 0.04f, 0.08f), 0.35f);
                }
            }

            return p;
        }

        /// <summary>La lanterne : socle de pierre, cage vitrée à montants, grande lentille dorée, galerie de dôme rouge.</summary>
        public static Color[,] Lantern()
        {
            var cv = new VolumeCanvas(LanternWidth, LanternHeight);
            float cx = LanternWidth * 0.5f;
            float baseY = LanternHeight - 14f;

            cv.Piece(Ellipse(cx, baseY - 2f, 54f, 13f), C(0.04f, 0.04f, 0.06f, 0.35f), 0f, null, 0f);   // ombre portée
            // Socle (tambour de pierre peint en blanc).
            cv.Piece(Union(Box(cx - 50f, baseY - 30f, cx + 50f, baseY), Ellipse(cx, baseY, 50f, 11f)), C(0.94f, 0.92f, 0.88f), 6f,
                (x, y, c) => (y - (int)(baseY - 30f)) % 10 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece(Ellipse(cx, baseY - 30f, 50f, 11f), C(0.80f, 0.78f, 0.74f), 2f);
            // Cage vitrée.
            float glassBottom = baseY - 34f, glassTop = baseY - 100f;
            cv.Piece(Union(Box(cx - 44f, glassTop, cx + 44f, glassBottom), Ellipse(cx, glassBottom, 44f, 9f)), C(0.52f, 0.74f, 0.86f), 5f,
                (x, y, c) =>
                {
                    float rel = (x - cx) / 44f;
                    bool mullion = Mathf.Abs(Mathf.Repeat(Mathf.Asin(Mathf.Clamp(rel, -1f, 1f)) * 3.2f, 1f) - 0.5f) > 0.46f;
                    bool bar = Mathf.Abs(y - (glassTop + glassBottom) * 0.5f) < 1f;
                    float lens = Mathf.Sqrt((x - cx) * (x - cx) / 900f + (y - (glassTop + glassBottom) * 0.5f) * (y - (glassTop + glassBottom) * 0.5f) / 900f);
                    Color inside = lens < 1f ? (Mathf.Repeat(lens * 5f, 1f) < 0.3f ? C(1f, 0.92f, 0.56f) : C(0.92f, 0.70f, 0.26f)) : c;
                    if (lens >= 1f && (x + y) % 11 == 0) inside = C(0.82f, 0.94f, 1f);   // reflets sur la vitre
                    return mullion || bar ? C(0.18f, 0.18f, 0.22f) : inside;
                }, 0.6f, 0.6f);
            // Toit : bord, dôme rouge, boule et paratonnerre.
            cv.Piece(Ellipse(cx, glassTop, 52f, 10f), C(0.22f, 0.22f, 0.26f), 2f);
            cv.Piece(Union(Ellipse(cx, glassTop - 2f, 46f, 26f)), Red, 8f, (x, y, c) => y > glassTop - 2f ? C(0f, 0f, 0f, 0f) : Mathf.Abs(x - cx) % 15 < 1f ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(cx, glassTop - 30f, 7f, 7f), C(0.22f, 0.22f, 0.26f), 3f);
            cv.Piece(Box(cx - 1f, glassTop - 50f, cx + 1f, glassTop - 36f), C(0.30f, 0.30f, 0.34f), 1f);
            return cv.Finish(C(0.10f, 0.10f, 0.14f), 0.5f);
        }

        /// <summary>La longue-vue de laiton sur trépied de bois, tournée vers le large (vers le haut et la droite).</summary>
        public static Color[,] Telescope()
        {
            var cv = new VolumeCanvas(ScopeWidth, ScopeHeight);
            Color wood = C(0.52f, 0.34f, 0.20f);
            float hx = 26f, hy = 30f;
            cv.Piece(Ellipse(hx, ScopeHeight - 6f, 18f, 5f), C(0.04f, 0.04f, 0.06f, 0.35f), 0f, null, 0f);
            cv.Piece(Capsule(hx, hy, hx - 14f, ScopeHeight - 6f, 1.8f), wood, 1.5f);
            cv.Piece(Capsule(hx, hy, hx + 14f, ScopeHeight - 6f, 1.8f), wood, 1.5f);
            cv.Piece(Capsule(hx, hy, hx + 2f, ScopeHeight - 3f, 1.8f), Darker(wood, 0.85f), 1.5f);
            cv.Piece(Capsule(hx - 16f, hy + 6f, hx + 20f, hy - 16f, 5f), Brass, 3f,
                (x, y, c) => Mathf.Abs((x - hx) * 0.6f + (y - hy) * 1f) < 0.8f ? Darker(c, 0.7f) : c);
            cv.Piece(Capsule(hx + 18f, hy - 15f, hx + 24f, hy - 19f, 6f), Brass, 3f);
            cv.Piece(Ellipse(hx - 17f, hy + 7f, 3f, 3f), C(0.30f, 0.22f, 0.10f), 1f);
            return cv.Finish(C(0.16f, 0.10f, 0.06f), 0.5f);
        }
    }
}
