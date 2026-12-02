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

            // La mer, tout en bas : bleu profond et petites crêtes.
            cv.Piece(Box(-1, -1, Width + 1, Height + 1), C(0.10f, 0.32f, 0.52f), 0f,
                (x, y, c) =>
                {
                    bool crest = (y % 9 == 0) && ((x + y * 7) % 23 < 6);
                    bool glint = (y % 9 == 1) && ((x + y * 7) % 23 == 2);
                    return glint ? C(0.70f, 0.88f, 0.98f) : crest ? C(0.20f, 0.46f, 0.66f) : c;
                }, 0f, 1f);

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
