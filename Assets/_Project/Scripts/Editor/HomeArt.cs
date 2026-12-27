using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Intérieurs des maisons d'habitants (<see cref="VillageFacadeArt"/>), style en volume (32 px par case), 288×224 px
    /// (9×7 cases) : le mobilier est peint contre le mur du fond et dans les coins, le milieu de la pièce reste libre.
    /// 0 cabane du pêcheur (planches bleu-gris, poêle, filet, trophée, tonneaux, table au poisson grillé),
    /// 1 maison pastel (carrelage, canapé, bibliothèque, jouets de l'enfant, table fleurie),
    /// 3 chaumière (murs de pierre, cheminée, fauteuil à bascule, lit à courtepointe, chat sur le tapis).
    /// Disposition calée sur les obstacles posés par <c>MapSetup</c> (<see cref="Obstacles"/>). y compté depuis le haut.
    /// </summary>
    public static partial class HomeArt
    {
        public const int Width = 288;
        public const int Height = 224;
        private const int WallBottom = 80;   // limite mur / sol (4,5 cases au-dessus du bas)

        /// <summary>Cabane de Chiyo, la vieille ama de la baie d'Izu.</summary>
        public const int AmaHut = 4;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Wood = C(0.62f, 0.42f, 0.24f);
        private static readonly Color WoodDark = C(0.40f, 0.26f, 0.14f);
        private static readonly Color Glass = C(0.66f, 0.86f, 0.92f);
        private static readonly Color Brass = C(0.88f, 0.70f, 0.32f);
        private static readonly Color Leaf = C(0.34f, 0.62f, 0.30f);
        private static readonly Color Cream = C(0.97f, 0.93f, 0.82f);

        /// <summary>
        /// Pieds des meubles infranchissables pour chaque modèle (en cases, relatifs au coin bas-gauche de la pièce)
        /// et place de chaque habitant (pieds), dans le même ordre que <see cref="Residents"/>.
        /// </summary>
        public static Rect[] Obstacles(int variant)
        {
            switch (variant)
            {
                case 0: return new[] { new Rect(0.3f, 3.4f, 1.6f, 1.2f), new Rect(7.1f, 3.3f, 1.6f, 1.3f), new Rect(6.0f, 1.1f, 2.6f, 1.0f) };
                case 1: return new[] { new Rect(0.8f, 3.6f, 3.0f, 1.0f), new Rect(6.8f, 3.6f, 1.9f, 1.0f), new Rect(4.6f, 1.8f, 1.4f, 0.6f) };
                case LogCabin: return new[] { new Rect(0.2f, 3.4f, 2.6f, 1.2f), new Rect(3.1f, 3.4f, 2.0f, 0.9f), new Rect(6.3f, 3.3f, 2.5f, 1.3f), new Rect(0.75f, 1.45f, 1.9f, 0.8f), new Rect(6.1f, 1.4f, 2.2f, 0.8f) };
                case HearthHouse: return new[] { new Rect(0.2f, 3.4f, 2.1f, 1.2f), new Rect(6.0f, 3.4f, 1.3f, 1.2f), new Rect(7.35f, 3.4f, 1.55f, 1.2f), new Rect(3.72f, 1.6f, 1.7f, 0.95f), new Rect(6.9f, 1.2f, 1.2f, 0.65f), new Rect(0.4f, 0.8f, 1.4f, 0.85f) };
                case Queenslander: return new[] { new Rect(0.2f, 3.4f, 2.1f, 1.2f), new Rect(4.75f, 3.25f, 2f, 1.15f), new Rect(7.35f, 3.35f, 1.55f, 1.25f), new Rect(0.35f, 1.3f, 1.9f, 1.0f), new Rect(7.15f, 0.95f, 1.2f, 0.85f), new Rect(0.5f, 0.35f, 1.1f, 0.6f) };
                case CoralHouse: return new[] { new Rect(0.2f, 3.35f, 1.9f, 1.25f), new Rect(4.6f, 3.2f, 2.2f, 1.2f), new Rect(6.85f, 3.3f, 1.95f, 1.3f), new Rect(0.35f, 1.25f, 2.55f, 0.85f), new Rect(6.2f, 0.55f, 2.4f, 1.15f), new Rect(0.3f, 0.45f, 0.65f, 0.45f) };
                case DarkShack: return new[] { new Rect(0.3f, 3.3f, 2.5f, 1.3f), new Rect(3.65f, 3.05f, 1.7f, 0.7f), new Rect(6.0f, 3.1f, 2.9f, 1.4f), new Rect(7.4f, 0.55f, 1.0f, 0.75f), new Rect(0.6f, 2.1f, 1.2f, 0.5f) };
                case RorbuHome: return new[] { new Rect(0.3f, 3.4f, 2.3f, 1.2f), new Rect(3.0f, 3.25f, 2.1f, 1.2f), new Rect(6.7f, 3.35f, 2.15f, 1.25f), new Rect(0.6f, 0.85f, 1.4f, 1.4f), new Rect(6.6f, 0.75f, 1.8f, 0.9f) };
                case Stilt: return new[] { new Rect(0.3f, 3.4f, 2.9f, 1.2f), new Rect(6.2f, 3.4f, 0.4f, 0.5f), new Rect(8.65f, 3.4f, 0.3f, 0.5f), new Rect(0.4f, 0.8f, 1.5f, 1.2f), new Rect(6.6f, 0.7f, 2.1f, 1.1f), new Rect(8.0f, 0.85f, 0.6f, 0.5f) };
                case Floating: return new[] { new Rect(0.2f, 3.4f, 2.3f, 1.2f), new Rect(1.05f, 1.6f, 1.9f, 1.45f), new Rect(0.35f, 1.25f, 0.7f, 1.0f), new Rect(6.5f, 3.4f, 2.3f, 1.2f), new Rect(5.15f, 3.4f, 1.2f, 0.6f), new Rect(5.85f, 1.5f, 2.45f, 0.85f), new Rect(6.1f, 1.0f, 0.5f, 0.35f) };
                case Chalet: return new[] { new Rect(0.2f, 3.4f, 2.3f, 1.2f), new Rect(2.5f, 3.5f, 0.95f, 0.9f), new Rect(3.6f, 3.5f, 2.1f, 1.1f), new Rect(6.8f, 3.5f, 2.0f, 1.1f), new Rect(0.5f, 1.95f, 1.5f, 0.7f), new Rect(5.6f, 1.2f, 2.6f, 1.3f) };
                case AmaHut: return new[] { new Rect(6.7f, 3.3f, 2.0f, 1.3f), new Rect(6.2f, 1.5f, 1.8f, 0.85f), new Rect(0.7f, 1.2f, 1.4f, 0.95f), new Rect(0.3f, 3.3f, 0.9f, 1.1f) };
                default: return new[] { new Rect(3.4f, 3.6f, 2.2f, 1.0f), new Rect(6.8f, 3.0f, 1.9f, 1.6f), new Rect(0.9f, 2.6f, 1.4f, 0.9f) };
            }
        }

        /// <summary>Habitants de chaque modèle : (nom du dessin, place des pieds en cases dans la pièce).</summary>
        public static (string Name, Vector2 Feet)[] Residents(int variant)
        {
            switch (variant)
            {
                case 0: return new[] { ("Vieux pêcheur", new Vector2(3.2f, 3.0f)) };
                case AmaHut: return new[] { ("Ama", new Vector2(3.4f, 3.0f)) };
                case LogCabin: return new[] { ("Doyenne", new Vector2(5.55f, 3.05f)), ("Apprenti", new Vector2(3.15f, 1.6f)) };
                case HearthHouse: return new[] { ("Pêcheur au bandeau", new Vector2(2.95f, 2.0f)), ("Patronne du bain", new Vector2(5.8f, 2.5f)) };
                case Queenslander: return new[] { ("Soigneuse", new Vector2(5.6f, 2.75f)), ("Vieux de la brousse", new Vector2(2.9f, 1.75f)) };
                case CoralHouse: return new[] { ("Plongeuse", new Vector2(4.1f, 2.95f)), ("Tambour", new Vector2(6.6f, 1.95f)) };
                case DarkShack: return new[] { ("Silhouette", new Vector2(5.75f, 2.55f)) };
                case RorbuHome: return new[] { ("Pêcheuse", new Vector2(4.0f, 2.7f)), ("Petit-fils", new Vector2(5.9f, 1.9f)) };
                case Stilt: return new[] { ("Jardinière", new Vector2(3.6f, 3.1f)), ("Grand-père", new Vector2(5.9f, 2.85f)), ("Petit frère", new Vector2(4.6f, 1.7f)) };
                case Floating: return new[] { ("Marchande", new Vector2(3.1f, 3.1f)), ("Cerf-volant", new Vector2(4.75f, 2.75f)), ("Fillette", new Vector2(3.4f, 1.5f)) };
                case Chalet: return new[] { ("Fromagère", new Vector2(4.2f, 2.95f)), ("Peintre", new Vector2(7.0f, 2.95f)), ("Berger", new Vector2(2.75f, 1.35f)) };
                case 1: return new[] { ("Maman", new Vector2(2.6f, 2.8f)), ("Enfant", new Vector2(6.4f, 1.6f)) };
                default: return new[] { ("Grand-mère", new Vector2(2.6f, 2.0f)) };
            }
        }

        public static Color[,] Interior(int variant)
        {
            var cv = new VolumeCanvas(Width, Height);
            switch (variant)
            {
                case 0: FisherCabin(cv); break;
                case 1: PastelHouse(cv); break;
                case AmaHut: AmaCabin(cv); break;
                case Chalet: SavoyChalet(cv); break;
                case Floating: FloatingHome(cv); break;
                case LogCabin: LogCabinHome(cv); break;
                case Stilt: StiltHome(cv); break;
                case HearthHouse: HearthInside(cv); break;
                case Queenslander: QueenslandInside(cv); break;
                case CoralHouse: CoralInside(cv); break;
                case DarkShack: ShackInside(cv); break;
                case RorbuHome: RorbuInside(cv); break;
                default: StoneCottage(cv); break;
            }

            // Murs de côté et bas de la pièce : épaisseur, liseré clair côté pièce ; paillasson au milieu.
            Color edge = C(0.36f, 0.26f, 0.20f);
            cv.Piece(Union(Box(-1, -1, 7, Height + 1), Box(Width - 7, -1, Width + 1, Height + 1)), edge, 2f,
                (x, y, c) => x == 6 || x == Width - 7 ? Darker(c, 1.3f) : c);
            cv.Piece(Box(-1, Height - 5, Width + 1, Height + 1), edge, 2f, (x, y, c) => y == Height - 4 ? Darker(c, 1.3f) : c);
            cv.Piece(Box(126, Height - 12, 160, Height - 4), C(0.74f, 0.54f, 0.32f), 2.5f,
                (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.85f) : c);
            return cv.Finish(C(0.15f, 0.11f, 0.09f), 0.4f);
        }

        // ---------- Pièces communes ----------

        /// <summary>Mur du fond : sa matière, l'ombre sous le plafond, une plinthe sombre.</summary>
        private static void BackWall(VolumeCanvas cv, Color baseColor, System.Func<int, int, Color, Color> texture, Color plinth)
        {
            cv.Piece(Box(-1, -1, Width + 1, WallBottom), baseColor, 1.5f,
                (x, y, c) =>
                {
                    Color t = texture(x, y, c);
                    return Color.Lerp(t, Darker(t, 0.76f), Mathf.Clamp01((14 - y) / 14f));   // ombre sous le plafond
                });
            cv.Piece(Box(-1, WallBottom - 4, Width + 1, WallBottom + 1), plinth, 1.5f, (x, y, c) => y == WallBottom - 4 ? Darker(c, 1.2f) : c);
        }

        /// <summary>
        /// Sol : son motif, la tache de soleil qui tombe de la fenêtre (centrée en <paramref name="sunX"/>), la lueur
        /// chaude d'un feu (en <paramref name="glow"/>, rayon <paramref name="glowR"/> ; 0 = pas de feu) et l'ombre le
        /// long des murs.
        /// </summary>
        private static void Floor(VolumeCanvas cv, Color baseColor, System.Func<int, int, Color, Color> pattern, float sunX, float sunHalf,
            Vector2 glow = default, float glowR = 0f)
        {
            cv.Piece(Box(-1, WallBottom, Width + 1, Height + 1), baseColor, 1.2f,
                (x, y, c) =>
                {
                    Color p = pattern(x, y, c);
                    float depth = y - WallBottom;
                    float sun = depth < 74 && Mathf.Abs(x - sunX - depth * 0.35f) < sunHalf - depth * 0.12f ? 1f : 0f;
                    p = Color.Lerp(p, C(1f, 0.88f, 0.64f), sun * 0.26f);
                    if (glowR > 0f)
                    {
                        float d = Vector2.Distance(new Vector2(x, y * 1.6f), new Vector2(glow.x, glow.y * 1.6f)) / glowR;
                        p = Color.Lerp(p, C(1f, 0.70f, 0.38f), Mathf.Clamp01(1f - d) * 0.3f);
                    }

                    float wall = Mathf.Max(Mathf.Clamp01((10f - depth) / 10f), Mathf.Clamp01((16f - Mathf.Min(x, Width - x)) / 16f));
                    return Color.Lerp(p, Darker(p, 0.7f), wall * 0.6f);
                }, 0.9f, 0.8f);
        }

        /// <summary>Parquet de lames décalées, veinées, une rangée sur deux un peu plus claire.</summary>
        private static System.Func<int, int, Color, Color> Planks(Color light, int plank = 12) => (x, y, c) =>
        {
            int row = (y - WallBottom) / plank;
            if ((y - WallBottom) % plank == 0) return Darker(c, 0.70f);
            if ((x + row * 37) % 64 == 0) return Darker(c, 0.72f);
            Color p = row % 2 == 0 ? c : Color.Lerp(c, light, 0.35f);
            return (x * 3 + y * 11 + row * 5) % 29 == 0 ? Darker(p, 0.88f) : (x * 7 + row * 13) % 53 == 0 ? Darker(p, 0.8f) : p;
        };

        /// <summary>Fenêtre ouverte sur le dehors : ciel en dégradé, horizon, mer ou jardin, petit soleil et nuage, rebord.</summary>
        private static void ViewWindow(VolumeCanvas cv, int x0, int y0, int x1, int y1, Color frame, bool garden)
        {
            int cx = (x0 + x1) / 2, cy = (y0 + y1) / 2, horizon = y0 + (y1 - y0) * 11 / 20;
            cv.Piece(Box(x0 - 5, y0 - 5, x1 + 5, y1 + 5), frame, 2.5f);
            cv.Piece((x, y) => Box(x0, y0, x1, y1)(x, y) && Mathf.Abs(x - cx) > 1 && Mathf.Abs(y - cy) > 1, C(0.62f, 0.84f, 0.96f), 1f,
                (x, y, c) =>
                {
                    if (y < horizon) return Color.Lerp(C(0.62f, 0.85f, 0.98f), C(0.92f, 0.97f, 1f), (y - y0) / (float)(horizon - y0));
                    if (garden)
                    {
                        Color g = Color.Lerp(C(0.46f, 0.72f, 0.40f), C(0.30f, 0.56f, 0.30f), (y - horizon) / (float)(y1 - horizon));
                        return (x * 5 + y * 3) % 11 == 0 ? Darker(g, 1.15f) : g;
                    }

                    if (y == horizon) return C(0.86f, 0.95f, 1f);
                    Color sea = Color.Lerp(C(0.26f, 0.62f, 0.80f), C(0.12f, 0.42f, 0.64f), (y - horizon) / (float)(y1 - horizon));
                    return (x * 5 + y * 3) % 13 == 0 ? C(0.80f, 0.94f, 1f) : sea;
                });
            cv.Piece(Ellipse(x1 - 8f, y0 + 8f, 3.5f, 3f), C(1f, 0.92f, 0.55f), 2f);
            cv.Piece(Union(Ellipse(x0 + 10f, y0 + 7f, 5f, 2f), Ellipse(x0 + 15f, y0 + 6f, 4f, 2.5f)), C(0.98f, 0.98f, 0.96f), 2f);
            cv.Piece(Box(x0 - 8, y1 + 3, x1 + 8, y1 + 9), frame, 3f);   // rebord
        }

        /// <summary>Fenêtre simple (cabane de l'ama) : cadre, ciel, mer, rebord.</summary>
        private static void Window(VolumeCanvas cv, int x0, int y0, int x1, int y1, Color frame, Color sky, Color sea)
        {
            cv.Piece(Box(x0 - 3, y0 - 3, x1 + 3, y1 + 3), frame, 2f);
            int mid = (y0 + y1) / 2 + 3;
            cv.Piece(Box(x0, y0, x1, y1), sky, 1.5f,
                (x, y, c) =>
                {
                    if (x == (x0 + x1) / 2 || y == (y0 + y1) / 2) return frame;
                    if (y > mid) return (x + y) % 7 == 0 ? Color.Lerp(sea, Color.white, 0.4f) : sea;
                    return (x - y) % 13 == 0 ? Color.Lerp(sky, Color.white, 0.6f) : sky;
                });
            cv.Piece(Box(x0 - 5, y1 + 2, x1 + 5, y1 + 6), frame, 2f);
        }

        /// <summary>Rideaux à plis de part et d'autre d'une fenêtre, embrasses dorées, tringle.</summary>
        private static void Curtains(VolumeCanvas cv, float left, float right, float bottom, Color cloth)
        {
            foreach (float cx in new[] { left, right })
            {
                float side = cx < (left + right) / 2f ? 2f : -2f;
                cv.Piece(Union(Capsule(cx, 8f, cx, bottom - 20f, 6f), Capsule(cx, bottom - 20f, cx + side, bottom, 4.5f)), cloth, 5f,
                    (x, y, c) => ((int)x - (int)cx + 20) % 4 == 0 ? Darker(c, 0.82f) : c);
                cv.Piece(Ellipse(cx, bottom - 19f, 6.5f, 2f), Brass, 2f);
            }

            cv.Piece(Box(left - 8, 5, right + 8, 9), WoodDark, 1.5f);
            cv.Piece(Union(Ellipse(left - 8f, 7f, 3f, 3f), Ellipse(right + 8f, 7f, 3f, 3f)), Brass, 2f);
        }

        /// <summary>Tapis ovale tressé en anneaux.</summary>
        private static void Rug(VolumeCanvas cv, float cx, float cy, float rx, float ry, Color a, Color b)
        {
            cv.Piece(Ellipse(cx, cy, rx, ry), a, 3f,
                (x, y, c) =>
                {
                    float u = (x - cx) / rx, v = (y - cy) / ry;
                    float r = Mathf.Sqrt(u * u + v * v);
                    int ring = (int)(r * 6f);
                    Color band = r > 0.9f ? Darker(a, 0.8f) : ring % 2 == 0 ? c : b;
                    return ((int)(Mathf.Atan2(v, u) * 12f) + ring) % 2 == 0 ? Darker(band, 0.92f) : band;
                }, 0.92f);
        }

        /// <summary>Lanterne suspendue à une chaîne : verre chaud, chapeau de laiton.</summary>
        private static void HangingLamp(VolumeCanvas cv, float x, float chainEnd)
        {
            cv.Piece(Capsule(x, 0f, x, chainEnd, 0.7f), C(0.30f, 0.28f, 0.28f), 0.8f);
            cv.Piece(Union(Ellipse(x, chainEnd + 9f, 6f, 7f), Box(x - 5f, chainEnd + 5f, x + 5f, chainEnd + 14f)), C(1f, 0.86f, 0.52f), 5f, null, 0.95f);
            cv.Piece(Union(Ellipse(x, chainEnd + 3f, 7f, 3f), Box(x - 3f, chainEnd, x + 3f, chainEnd + 3f)), Brass, 2f);
            cv.Piece(Box(x - 6f, chainEnd + 15f, x + 6f, chainEnd + 18f), Brass, 1.5f);
        }

        // ---------- 0. Cabane du pêcheur ----------

        /// <summary>
        /// Cabane du vieux pêcheur : planches bleu-gris délavées, poutre où pendent une lanterne et un chapelet de poissons
        /// séchés, fenêtre sur la mer, filet tendu en guirlande avec ses flotteurs, rames croisées, trophée ; poêle à
        /// bois et sa bûche, bouilloire qui fume, tas de bois ; tonneaux, cannes dans un seau, bouée ; table à toile cirée
        /// (poisson grillé, chope, lampe à pétrole) et deux tabourets ; tapis tressé, bottes près de la porte.
        /// </summary>
        private static void FisherCabin(VolumeCanvas cv)
        {
            Color wall = C(0.50f, 0.60f, 0.68f);
            BackWall(cv, wall, (x, y, c) =>
            {
                int board = x / 14;
                Color b = board % 3 == 0 ? Darker(c, 0.94f) : board % 3 == 1 ? c : Darker(c, 1.05f);
                if (x % 14 == 0) return Darker(c, 0.66f);
                if (x % 14 == 1) return Darker(c, 1.12f);
                if ((x * 7 + y * 3) % 47 == 0 || ((x + board * 5) % 14 == 7 && (y + board * 9) % 40 == 20)) return Darker(b, 0.78f);   // nœuds
                return (y + board * 13) % 23 == 0 ? Darker(b, 0.9f) : b;
            }, WoodDark);
            Floor(cv, C(0.56f, 0.40f, 0.26f), Planks(C(0.66f, 0.48f, 0.30f)), 136f, 26f, new Vector2(34f, 112f), 70f);

            // Poutre et ce qui y pend.
            cv.Piece(Box(-1, -1, Width + 1, 7), WoodDark, 2f, (x, y, c) => x % 48 == 0 ? Darker(c, 0.7f) : c);
            HangingLamp(cv, 92f, 10f);
            cv.Piece(Capsule(176f, 6f, 196f, 14f, 0.6f), C(0.82f, 0.72f, 0.50f), 0.6f);
            for (int k = 0; k < 3; k++)
            {
                float fx = 180f + k * 6f, fy = 8f + k * 2.6f;
                cv.Piece(Union(Ellipse(fx, fy + 10f, 2.4f, 7f), (x, y) => Mathf.Abs(x - fx) < (y - fy - 16f) * 0.6f && y > fy + 16f && y < fy + 21f),
                    C(0.72f, 0.60f, 0.42f), 2f, (x, y, c) => (int)y % 3 == 0 ? Darker(c, 0.85f) : c);   // poissons séchés
            }

            // Fenêtre sur la mer.
            ViewWindow(cv, 116, 16, 160, 52, WoodDark, false);
            cv.Piece(Union(Ellipse(152f, 57f, 4f, 3f), Box(148, 57, 156, 61)), C(0.50f, 0.56f, 0.62f), 2.5f);    // bocal à coquillages
            cv.Piece(Ellipse(152f, 56f, 3f, 1.5f), C(0.96f, 0.86f, 0.76f), 1.5f);

            // Filet tendu en guirlande avec ses flotteurs.
            cv.Piece((x, y) =>
            {
                if (x < 200 || x > 272) return false;
                float sag = 10f + Mathf.Sin((x - 200f) / 72f * Mathf.PI) * 12f;
                return y > 10 && y < sag + 30f && (((int)x + (int)y) % 6 == 0 || ((int)x - (int)y + 300) % 6 == 0);
            }, C(0.88f, 0.84f, 0.64f), 0.6f);
            foreach (int fx in new[] { 206, 222, 236, 250, 266 })
            {
                float sag = 10f + Mathf.Sin((fx - 200f) / 72f * Mathf.PI) * 12f;
                cv.Piece(Ellipse(fx, sag + 1f, 3.6f, 3.2f), fx % 2 == 0 ? C(0.94f, 0.36f, 0.26f) : C(0.96f, 0.80f, 0.30f), 2f);
            }

            // Trophée : un gros poisson sur son écusson ; rames croisées.
            cv.Piece(Union(Ellipse(58f, 24f, 24f, 12f), Box(34, 21, 82, 27)), WoodDark, 3f);
            cv.Piece(Union(Ellipse(56f, 24f, 16f, 6.5f), (x, y) => x > 70 && x < 80 && Mathf.Abs(y - 24f) < (x - 70) * 0.8f), C(0.36f, 0.58f, 0.66f), 5f,
                (x, y, c) => y > 25 ? Color.Lerp(c, Cream, 0.5f) : (x + y) % 5 == 0 ? Darker(c, 0.82f) : c);
            cv.Piece((x, y) => x > 48 && x < 62 && y > 15 && y < 19 && (x - 48) < (y - 15) * 6, C(0.30f, 0.48f, 0.58f), 3f);
            cv.Dot(45, 23, C(0.08f, 0.06f, 0.08f));
            cv.Piece(Union(Capsule(176f, 66f, 196f, 22f, 1.6f), Capsule(196f, 66f, 176f, 22f, 1.6f)), Wood, 1.6f);
            cv.Piece(Union(Ellipse(176f, 66f, 3.4f, 6f), Ellipse(196f, 66f, 3.4f, 6f)), C(0.86f, 0.30f, 0.26f), 2.5f);   // pelles peintes

            // Poêle à bois à gauche : tuyau, porte vitrée et feu, bouilloire qui fume, tas de bûches.
            cv.Piece(Capsule(30f, 0f, 30f, 52f, 3.4f), C(0.26f, 0.26f, 0.28f), 2f, (x, y, c) => (int)y % 16 == 0 ? Darker(c, 1.3f) : c);
            cv.Piece(Box(12, 52, 58, 112), C(0.24f, 0.24f, 0.28f), 4f,
                (x, y, c) => y > 72 && y < 100 && x > 20 && x < 50 ? C(0.12f, 0.08f, 0.08f) : (x + y) % 9 == 0 ? Darker(c, 1.15f) : c);   // le feu : StoveFire, animé
            cv.Piece(Box(9, 46, 61, 53), C(0.34f, 0.34f, 0.38f), 2f);
            cv.Piece(Box(14, 108, 22, 115), C(0.20f, 0.20f, 0.22f), 1.5f);
            cv.Piece(Box(48, 108, 56, 115), C(0.20f, 0.20f, 0.22f), 1.5f);
            cv.Piece(Union(Ellipse(18f, 40f, 7f, 6f), Box(11, 40, 25, 46)), C(0.32f, 0.54f, 0.68f), 4f);   // bouilloire, à gauche du tuyau
            cv.Piece(Capsule(12f, 38f, 10f, 33f, 1.2f), C(0.32f, 0.54f, 0.68f), 1.5f);
            cv.Piece((x, y) => Ellipse(18f, 34f, 4.5f, 3f)(x, y) && y < 34, C(0.22f, 0.22f, 0.24f), 1.5f);   // la vapeur : Steam, animée

            for (int k = 0; k < 3; k++)
            {
                float ly = 108f - k * 7f;
                foreach (float lx in k == 2 ? new[] { 74f } : new[] { 68f, 80f })
                {
                    cv.Piece(Union(Box(lx - 6f, ly - 3.5f, lx + 4f, ly + 3.5f), Ellipse(lx + 4f, ly, 3f, 3.5f)), C(0.56f, 0.38f, 0.22f), 2.5f,
                        (x, y, c) => Ellipse(lx + 4f, ly, 2.2f, 2.6f)(x, y) ? ((int)(Vector2.Distance(new Vector2(x, y), new Vector2(lx + 4f, ly)) * 2f) % 2 == 0 ? C(0.86f, 0.70f, 0.48f) : C(0.74f, 0.56f, 0.36f)) : c);
                }
            }

            // Tonneaux, seau de cannes, bouée accrochée.
            cv.Piece(Ellipse(254f, 32f, 12f, 12f), C(0.94f, 0.30f, 0.26f), 3f,
                (x, y, c) => Mathf.Abs(Mathf.Atan2(y - 32f, x - 254f)) % 1.57f < 0.5f ? Cream : c);
            cv.Piece(Ellipse(254f, 32f, 5.5f, 5.5f), wall, 1f);
            cv.Piece(Capsule(254f, 20f, 254f, 12f, 0.6f), C(0.82f, 0.72f, 0.50f), 0.6f);
            foreach ((int bx, int by) in new[] { (240, 116), (266, 116) })
            {
                cv.Piece(Union(Box(bx - 12, by - 36, bx + 12, by), Ellipse(bx, by - 18f, 13.5f, 16f)), Wood, 5f,
                    (x, y, c) => (int)y == by - 29 || (int)y == by - 7 ? C(0.30f, 0.30f, 0.34f) : (int)x % 5 == 0 ? Darker(c, 0.82f) : c);
                cv.Piece(Ellipse(bx, by - 36f, 11f, 3.5f), Darker(Wood, 0.85f), 1.5f, (x, y, c) => (int)x % 4 == 0 ? Darker(c, 0.85f) : c);
            }

            cv.Piece(Union(Capsule(258f, 80f, 248f, 30f, 1f), Capsule(264f, 80f, 270f, 26f, 1f), Capsule(261f, 80f, 262f, 22f, 1f)), WoodDark, 1f);   // cannes
            cv.Piece(Union(Box(252, 76, 272, 84), Ellipse(262f, 76f, 10f, 3f)), C(0.40f, 0.50f, 0.56f), 2.5f);   // seau posé sur le tonneau

            // Table à toile cirée dans le coin bas droit : assiette au poisson grillé, chope, lampe à pétrole ; tabourets.
            cv.Piece(Union(Box(212, 170, 218, 190), Box(262, 170, 268, 190)), WoodDark, 2f);
            cv.Piece(Box(204, 154, 276, 172), C(0.92f, 0.90f, 0.84f), 3f,
                (x, y, c) => ((x / 6) + (y / 6)) % 2 == 0 ? c : C(0.36f, 0.56f, 0.72f));   // toile cirée à carreaux
            cv.Piece(Box(204, 170, 276, 175), Darker(C(0.36f, 0.56f, 0.72f), 0.85f), 1.5f);
            cv.Piece(Ellipse(230f, 160f, 11f, 4.5f), Cream, 2f);
            cv.Piece(Union(Ellipse(229f, 159f, 7f, 2.2f), (x, y) => x > 235 && x < 240 && Mathf.Abs(y - 159f) < (x - 235) * 0.7f), C(0.82f, 0.54f, 0.28f), 1.5f,
                (x, y, c) => (int)x % 3 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Box(250, 150, 258, 162), Ellipse(254f, 150f, 4f, 1.5f)), C(0.62f, 0.44f, 0.26f), 3f);   // chope
            cv.Piece(Capsule(258f, 153f, 261f, 158f, 1f), C(0.62f, 0.44f, 0.26f), 1f);
            cv.Piece(Union(Ellipse(268f, 158f, 4.5f, 3f), Box(266, 146, 270, 158)), Brass, 2.5f);                       // lampe à pétrole
            cv.Piece(Ellipse(268f, 142f, 3.4f, 5f), C(1f, 0.88f, 0.56f), 3f, null, 0.95f);
            cv.Piece(Ellipse(194f, 180f, 8f, 5f), Wood, 3f);
            cv.Piece(Capsule(194f, 184f, 194f, 196f, 2f), WoodDark, 1.5f);
            cv.Piece(Ellipse(240f, 190f, 8f, 5f), Wood, 3f);
            cv.Piece(Capsule(240f, 194f, 240f, 204f, 2f), WoodDark, 1.5f);

            // Tapis tressé, bottes de pluie et caisse à crabes près de la porte.
            Rug(cv, 112f, 160f, 46f, 19f, C(0.30f, 0.46f, 0.62f), Cream);
            foreach (float bx in new[] { 30f, 41f })
            {
                cv.Piece(Union(Box(bx - 4, 182, bx + 4, 200), Ellipse(bx + 2f, 200f, 6f, 3f)), C(0.94f, 0.80f, 0.22f), 4f);
            }

            cv.Piece(Box(60, 186, 96, 206), Wood, 3f, (x, y, c) => (x - 60) % 7 == 0 || y == 196 ? Darker(c, 0.7f) : c);   // casier
            cv.Piece(Ellipse(72f, 186f, 6f, 3f), C(0.86f, 0.34f, 0.24f), 2.5f);   // un crabe qui dépasse
        }

        // ---------- 1. Maison pastel ----------

        /// <summary>
        /// Maison pastel de la maman et de l'enfant : papier peint à rayures et petites fleurs, lambris blanc, fenêtre au
        /// jardin et rideaux roses, cadres et dessin d'enfant ; canapé rebondi (coussins, plaid), lampadaire ; grande
        /// bibliothèque (livres, globe, plante) ; carrelage vert d'eau ; table ronde à nappe (fleurs, tasses, gâteau) et
        /// deux chaises ; tapis rond ; jouets (ballon, cubes, ours en peluche, bateau) ; plante dans le coin.
        /// </summary>
        private static void PastelHouse(VolumeCanvas cv)
        {
            Color wall = C(0.98f, 0.87f, 0.80f);
            BackWall(cv, wall, (x, y, c) =>
            {
                if (y > 54) return x % 10 == 0 ? Darker(Cream, 0.84f) : x % 10 == 1 ? Darker(Cream, 1.06f) : Cream;   // lambris
                if (y > 50) return y == 51 ? Darker(Cream, 1.1f) : Darker(Cream, 0.86f);                           // cimaise
                Color band = (x / 10) % 2 == 0 ? c : Color.Lerp(c, C(0.96f, 0.78f, 0.76f), 0.5f);
                bool flower = x % 20 == 15 && y % 16 == 8;
                bool petal = x % 20 == 15 && (y % 16 == 7 || y % 16 == 9) || (x % 20 == 14 || x % 20 == 16) && y % 16 == 8;
                return flower ? C(1f, 0.86f, 0.36f) : petal ? C(0.96f, 0.58f, 0.66f) : band;
            }, C(0.90f, 0.82f, 0.74f));
            // Carrelage vert d'eau et blanc, joints clairs.
            Floor(cv, C(0.94f, 0.97f, 0.95f), (x, y, c) =>
            {
                int fy = y - WallBottom;
                if (x % 16 == 0 || fy % 16 == 0) return Darker(c, 0.86f);
                Color t = ((x / 16) + (fy / 16)) % 2 == 0 ? c : C(0.68f, 0.88f, 0.82f);
                return (x % 16 == 1 || fy % 16 == 1) ? Darker(t, 1.06f) : t;
            }, 148f, 24f);

            // Fenêtre au jardin, rideaux roses, géraniums sur le rebord.
            ViewWindow(cv, 128, 14, 168, 46, C(0.98f, 0.98f, 0.96f), true);
            Curtains(cv, 120f, 176f, 62f, C(0.98f, 0.62f, 0.70f));
            for (int k = 0; k < 3; k++)
            {
                float px = 136f + k * 12f;
                cv.Piece(Union(Box(px - 4, 46, px + 4, 54), Ellipse(px, 46f, 4.5f, 1.5f)), C(0.86f, 0.52f, 0.36f), 2.5f);
                cv.Piece(Union(Ellipse(px - 2f, 42f, 3f, 2.5f), Ellipse(px + 2f, 41f, 3f, 2.5f)), Leaf, 2.5f);
                cv.Piece(Ellipse(px, 38f, 2.4f, 2.2f), k == 1 ? C(0.98f, 0.96f, 0.94f) : C(0.94f, 0.28f, 0.36f), 2f);
            }

            // Cadres : un paysage, un portrait, le dessin de l'enfant punaisé (maison et soleil).
            cv.Piece(Box(38, 12, 72, 38), Brass, 2f);
            cv.Piece(Box(41, 15, 69, 35), C(0.60f, 0.82f, 0.94f), 1.5f, (x, y, c) => y > 27 ? (y > 31 ? C(0.36f, 0.62f, 0.80f) : C(0.40f, 0.70f, 0.40f)) : c);
            cv.Piece(Ellipse(62f, 21f, 3.4f, 3.4f), C(1f, 0.86f, 0.36f), 1.5f);
            cv.Piece(Box(80, 18, 100, 40), WoodDark, 2f);
            cv.Piece(Box(83, 21, 97, 37), C(0.98f, 0.92f, 0.86f), 1.5f, (x, y, c) => Ellipse(90f, 28f, 4f, 4.5f)(x, y) ? C(0.80f, 0.56f, 0.40f) : y > 32 && Mathf.Abs(x - 90) < 6 ? C(0.86f, 0.30f, 0.36f) : c);
            cv.Piece(Box(186, 14, 208, 34), C(1f, 1f, 0.98f), 1f,
                (x, y, c) => Box(192, 24, 202, 32)(x, y) ? C(0.96f, 0.46f, 0.40f) : (y >= 19 && y < 24 && Mathf.Abs(x - 197) < (y - 18) * 1.2f) ? C(0.40f, 0.56f, 0.90f) : Ellipse(203f, 18f, 2.5f, 2.5f)(x, y) ? C(1f, 0.82f, 0.20f) : c);
            cv.Piece(Ellipse(197f, 15f, 1.4f, 1.4f), C(0.90f, 0.20f, 0.24f), 1f);

            // Lampadaire près du canapé.
            cv.Piece(Capsule(12f, 30f, 12f, 108f, 1.2f), Brass, 1.2f);
            cv.Piece(Ellipse(12f, 108f, 7f, 2.5f), Brass, 1.5f);
            cv.Piece((x, y) => y > 16 && y < 32 && Mathf.Abs(x - 12f) < 5f + (y - 16f) * 0.4f, C(1f, 0.90f, 0.66f), 4f, null, 0.95f);

            // Canapé rebondi : dossier, coussins d'assise, accoudoirs, coussins, plaid.
            Color sofa = C(0.38f, 0.60f, 0.78f);
            cv.Piece(Box(28, 60, 120, 92), Darker(sofa, 0.92f), 5f, (x, y, c) => (x - 28) % 46 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Box(32, 84, 74, 104), Box(76, 84, 118, 104)), sofa, 5f, (x, y, c) => y > 100 ? Darker(c, 0.86f) : c);
            cv.Piece(Union(Box(20, 70, 34, 108), Ellipse(27f, 70f, 7f, 4f)), Darker(sofa, 0.86f), 4f);
            cv.Piece(Union(Box(114, 70, 128, 108), Ellipse(121f, 70f, 7f, 4f)), Darker(sofa, 0.86f), 4f);
            cv.Piece(Box(24, 106, 30, 112), WoodDark, 1.5f);
            cv.Piece(Box(118, 106, 124, 112), WoodDark, 1.5f);
            cv.Piece(Ellipse(48f, 76f, 9f, 8f), C(1f, 0.84f, 0.36f), 4f, (x, y, c) => Mathf.Abs(x - 48f) < 1 && Mathf.Abs(y - 76f) < 1 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(100f, 76f, 9f, 8f), C(0.98f, 0.62f, 0.68f), 4f, (x, y, c) => ((int)x + (int)y) % 4 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece((x, y) => x > 82 && x < 112 && y > 82 && y < 100 + (x - 82) * 0.3f, C(0.98f, 0.92f, 0.76f), 3f,
                (x, y, c) => ((int)x / 4) % 2 == 0 ? Darker(c, 0.9f) : (int)y % 5 == 0 ? C(0.94f, 0.56f, 0.60f) : c);   // plaid
            cv.Piece(Ellipse(66f, 94f, 6f, 3f), C(0.66f, 0.46f, 0.30f), 2f);   // livre ouvert laissé là
            cv.Piece(Capsule(61f, 93f, 71f, 93f, 0.6f), Cream, 0.6f);

            // Grande bibliothèque : livres de toutes tailles, globe, petite plante.
            cv.Piece(Box(216, 4, 280, 112), WoodDark, 3f);
            cv.Piece(Box(220, 8, 276, 108), Darker(WoodDark, 0.8f), 1f);
            Color[] spines = { C(0.86f, 0.30f, 0.30f), C(0.30f, 0.56f, 0.86f), C(0.98f, 0.80f, 0.30f), C(0.40f, 0.70f, 0.46f), C(0.66f, 0.46f, 0.80f), C(0.96f, 0.60f, 0.40f) };
            for (int shelf = 0; shelf < 3; shelf++)
            {
                int top = 8 + shelf * 34;
                cv.Piece(Box(218, top + 30, 278, top + 34), Wood, 2f);
                int bx = 222;
                for (int b = 0; bx < 272; b++)
                {
                    if (shelf == 0 && bx > 252) break;
                    if (shelf == 2 && bx > 246) break;
                    int w = 5 + (b * 3 + shelf) % 3, h = 18 + (b * 5 + shelf * 3) % 9;
                    bool lean = shelf == 1 && b == 4;
                    Color col = spines[(b + shelf * 2) % spines.Length];
                    if (lean) cv.Piece((x, y) => y > top + 30 - h && y < top + 30 && x > bx + (top + 30 - y) * 0.35f && x < bx + w + 2 + (top + 30 - y) * 0.35f, col, 1.5f);
                    else cv.Piece(Box(bx, top + 30 - h, bx + w, top + 30), col, 1.5f, (x, y, c) => (int)y == top + 30 - h + 3 || (int)y == top + 26 ? Brass : c);
                    bx += w + 1 + (lean ? 6 : 0);
                }
            }

            cv.Piece(Ellipse(264f, 28f, 8f, 8f), C(0.36f, 0.62f, 0.86f), 4f, (x, y, c) => Mathf.PerlinNoise(x * 0.3f, y * 0.3f) > 0.55f ? C(0.46f, 0.74f, 0.40f) : c);   // globe
            cv.Piece(Union(Capsule(264f, 36f, 264f, 38f, 1f), Ellipse(264f, 38.5f, 5f, 1.5f)), Brass, 1.5f);
            cv.Piece(Union(Box(254, 98, 266, 108), Ellipse(260f, 98f, 6f, 1.5f)), C(0.86f, 0.52f, 0.36f), 2.5f);
            cv.Piece(Union(Ellipse(256f, 92f, 4f, 3f), Ellipse(263f, 90f, 4f, 3.5f), Ellipse(260f, 87f, 3f, 3f)), Leaf, 3f);

            // Tapis rond, table ronde à nappe : bouquet, tasses, gâteau ; deux chaises.
            Rug(cv, 150f, 170f, 56f, 22f, C(0.98f, 0.72f, 0.62f), Cream);
            foreach (float sx in new[] { 140f, 200f })
            {
                cv.Piece(Box(sx - 7, 140, sx + 7, 156), Wood, 3.5f, (x, y, c) => (y - 140) % 5 == 0 ? Darker(c, 0.85f) : c);
                cv.Piece(Box(sx - 8, 126, sx + 8, 132), C(0.98f, 0.98f, 0.96f), 2.5f);   // dossier blanc
                cv.Piece(Union(Box(sx - 7, 130, sx - 4, 142), Box(sx + 4, 130, sx + 7, 142)), C(0.98f, 0.98f, 0.96f), 2f);
            }

            cv.Piece(Box(166, 152, 174, 168), WoodDark, 2f);
            cv.Piece(Ellipse(170f, 146f, 24f, 10f), C(0.98f, 0.98f, 0.96f), 5f,
                (x, y, c) => Vector2.Distance(new Vector2(x, y * 2.4f), new Vector2(170f, 146f * 2.4f)) > 20f ? C(0.96f, 0.70f, 0.76f) : c);   // nappe à bordure rose
            cv.Piece((x, y) => y > 146 && y < 160 && Mathf.Abs(x - 170f) < 24f - (y - 146) * 0.25f && !Ellipse(170f, 146f, 24f, 10f)(x, y), C(0.96f, 0.70f, 0.76f), 3f,
                (x, y, c) => (int)x % 4 == 0 ? Darker(c, 0.85f) : c, 0.8f);
            cv.Piece(Union(Box(164, 128, 176, 144), Ellipse(170f, 144f, 6f, 2f)), C(0.66f, 0.86f, 0.94f), 2.5f);   // vase
            foreach ((float fx, float fy, Color fc) in new[] { (164f, 124f, C(0.98f, 0.36f, 0.50f)), (171f, 121f, C(1f, 0.86f, 0.30f)), (177f, 125f, C(0.98f, 0.98f, 0.96f)), (168f, 118f, C(0.70f, 0.50f, 0.90f)) })
            {
                cv.Piece(Ellipse(fx, fy, 3.6f, 3.4f), fc, 2f, (x, y, c) => Mathf.Abs(x - fx) < 1f && Mathf.Abs(y - fy) < 1f ? C(1f, 0.92f, 0.50f) : c);
            }

            cv.Piece(Union(Capsule(166f, 126f, 162f, 132f, 1f), Capsule(176f, 127f, 180f, 133f, 1f)), Leaf, 1.5f);
            cv.Piece(Union(Ellipse(152f, 146f, 4.5f, 3.5f), Box(148, 140, 156, 146)), C(0.98f, 0.98f, 0.96f), 2.5f);   // tasses
            cv.Piece(Union(Ellipse(188f, 148f, 4.5f, 3.5f), Box(184, 142, 192, 148)), C(0.98f, 0.98f, 0.96f), 2.5f);
            cv.Piece(Union(Box(180, 134, 194, 142), Ellipse(187f, 134f, 7f, 2.5f)), C(0.96f, 0.84f, 0.62f), 3f, (x, y, c) => y < 136 ? C(0.98f, 0.94f, 0.96f) : (int)y == 138 ? C(0.86f, 0.40f, 0.46f) : c);   // gâteau
            cv.Piece(Ellipse(187f, 131f, 1.4f, 1.4f), C(0.90f, 0.20f, 0.24f), 1f);

            // Jouets : ballon, cubes, ours en peluche, petit bateau.
            cv.Piece(Ellipse(234f, 186f, 8f, 8f), C(0.94f, 0.30f, 0.30f), 4f, (x, y, c) => Mathf.Abs(x - 234f) < 2f ? Cream : Mathf.Abs(y - 186f) < 1.5f ? C(0.30f, 0.56f, 0.90f) : c);
            cv.Piece(Box(248, 182, 258, 192), C(0.30f, 0.56f, 0.90f), 2f, (x, y, c) => Box(251, 185, 255, 189)(x, y) ? Cream : c);
            cv.Piece(Box(260, 186, 270, 196), C(1f, 0.80f, 0.30f), 2f, (x, y, c) => Box(263, 189, 267, 193)(x, y) ? C(0.86f, 0.30f, 0.30f) : c);
            cv.Piece(Box(253, 172, 263, 182), C(0.46f, 0.76f, 0.44f), 2f, (x, y, c) => Box(256, 175, 260, 179)(x, y) ? Cream : c);
            Color bear = C(0.74f, 0.52f, 0.30f);
            cv.Piece(Union(Ellipse(40f, 176f, 9f, 10f), Ellipse(40f, 162f, 7f, 6.5f), Ellipse(34f, 156f, 2.6f, 2.6f), Ellipse(46f, 156f, 2.6f, 2.6f),
                Ellipse(31f, 182f, 4f, 3.5f), Ellipse(49f, 182f, 4f, 3.5f), Ellipse(32f, 172f, 3.5f, 4f), Ellipse(48f, 172f, 3.5f, 4f)), bear, 4f,
                (x, y, c) => Ellipse(40f, 165f, 3f, 2.2f)(x, y) ? C(0.92f, 0.80f, 0.62f) : Ellipse(40f, 178f, 5f, 5f)(x, y) ? Color.Lerp(c, Cream, 0.3f) : c);
            cv.Dot(37, 161, C(0.08f, 0.06f, 0.08f));
            cv.Dot(43, 161, C(0.08f, 0.06f, 0.08f));
            cv.Dot(40, 164, C(0.20f, 0.12f, 0.10f));
            cv.Piece(Box(36, 168, 44, 170), C(0.86f, 0.30f, 0.36f), 1f);   // nœud
            cv.Piece((x, y) => y > 198 && y < 204 && x > 88f + (y - 198) * 0.8f && x < 112f - (y - 198) * 0.8f, C(0.94f, 0.94f, 0.90f), 2f);   // bateau
            cv.Piece((x, y) => y > 186 && y < 198 && x > 98 && x < 98 + (y - 186) * 0.9f, C(0.94f, 0.36f, 0.30f), 1.5f);
            cv.Piece(Capsule(98f, 185f, 98f, 199f, 0.6f), WoodDark, 0.6f);

            // Plante dans le coin bas gauche.
            cv.Piece(Union(Box(12, 196, 32, 214), Ellipse(22f, 196f, 10f, 3f)), C(0.86f, 0.56f, 0.40f), 3f, (x, y, c) => (int)y == 200 ? Darker(c, 0.8f) : c);
            for (int k = 0; k < 7; k++)
            {
                float a = Mathf.Lerp(210f, 330f, k / 6f) * Mathf.Deg2Rad;
                float len = 12f + (k % 3) * 4f;
                cv.Piece(Capsule(22f, 194f, 22f + Mathf.Cos(a) * len, 194f + Mathf.Sin(a) * len, 2.6f - (k % 2) * 0.6f), k % 2 == 0 ? Leaf : Darker(Leaf, 0.85f), 2.5f, null, 0.85f);
            }
        }

        // ---------- 3. Chaumière de pierre ----------

        /// <summary>
        /// Chaumière de la grand-mère : murs de moellons irréguliers, poutres où sèchent des bouquets d'herbes ; grande
        /// cheminée voûtée, feu, chaudron, manteau (horloge, bougeoirs, pots), casseroles de cuivre ; fenêtre au jardin et
        /// jardinière ; étagère de confitures ; lit à courtepointe et table de nuit à bougie ; fauteuil à bascule et
        /// coussin, panier à tricot ; tapis tressé et chat endormi ; balai dans le coin ; lueur du feu sur le parquet.
        /// </summary>
        private static void StoneCottage(VolumeCanvas cv)
        {
            Color stone = C(0.68f, 0.65f, 0.60f);
            BackWall(cv, stone, (x, y, c) =>
            {
                int row = y / 11;
                int offset = (row * 7) % 13;
                int col = (x + offset * 3) / (16 + (row * 5) % 7);
                float h = ((col * 73 + row * 151) % 97) / 97f;
                int localX = (x + offset * 3) % (16 + (row * 5) % 7);
                if (y % 11 == 0 || localX == 0) return C(0.52f, 0.48f, 0.44f);                 // mortier
                Color s = h < 0.3f ? Darker(c, 0.9f) : h < 0.6f ? c : h < 0.85f ? Darker(c, 1.06f) : C(0.66f, 0.60f, 0.52f);
                if (y % 11 == 1 || localX == 1) s = Darker(s, 1.12f);                          // arête éclairée
                if (y % 11 == 10) s = Darker(s, 0.84f);
                return (x * 5 + y * 7) % 31 == 0 ? Darker(s, 0.9f) : s;
            }, WoodDark);
            Floor(cv, C(0.68f, 0.48f, 0.29f), Planks(C(0.78f, 0.58f, 0.36f), 14), 52f, 20f, new Vector2(144f, 112f), 90f);

            // Poutres et bouquets d'herbes qui sèchent.
            cv.Piece(Box(-1, -1, Width + 1, 8), WoodDark, 2f, (x, y, c) => x % 52 == 0 ? Darker(c, 0.7f) : c);
            foreach ((float hx, Color hc) in new[] { (20f, C(0.46f, 0.62f, 0.34f)), (86f, C(0.66f, 0.54f, 0.78f)), (200f, C(0.54f, 0.66f, 0.40f)), (276f, C(0.86f, 0.74f, 0.36f)) })
            {
                cv.Piece(Capsule(hx, 6f, hx, 12f, 0.6f), C(0.82f, 0.72f, 0.50f), 0.6f);
                cv.Piece((x, y) => y > 12 && y < 28 && Mathf.Abs(x - hx) < 2f + (y - 12f) * 0.3f, hc, 2f, (x, y, c) => ((int)x + (int)y) % 3 == 0 ? Darker(c, 0.8f) : c);
                cv.Piece(Box(hx - 2.5f, 11, hx + 2.5f, 14), C(0.80f, 0.30f, 0.26f), 1f);
            }

            // Grande cheminée voûtée.
            Color hearth = C(0.58f, 0.55f, 0.50f);
            cv.Piece(Box(102, 8, 186, 112), hearth, 3f,
                (x, y, c) => (y / 9 + (x + (y / 9) * 7) / 15) % 2 == 0 && (x + (y / 9) * 7) % 15 == 0 ? Darker(c, 0.68f) : y % 9 == 0 ? Darker(c, 0.76f) : (x * 3 + y) % 19 == 0 ? Darker(c, 1.08f) : c);
            cv.Piece(Box(96, 40, 192, 50), WoodDark, 3f, (x, y, c) => y == 41 ? Darker(c, 1.25f) : c);   // manteau
            cv.Piece((x, y) => x > 116 && x < 172 && y > 62 && y < 112 && (y > 76 || Ellipse(144f, 76f, 28f, 14f)(x, y)), C(0.10f, 0.08f, 0.08f), 2f,
                (x, y, c) => y > 100 ? Color.Lerp(c, C(0.42f, 0.18f, 0.08f), (y - 100) / 12f) : c);   // foyer voûté, rougi par les braises
            cv.Piece((x, y) => Ellipse(144f, 76f, 31f, 16f)(x, y) && !Ellipse(144f, 76f, 28f, 13.5f)(x, y) && y < 78, C(0.70f, 0.66f, 0.60f), 2f,
                (x, y, c) => ((int)(Mathf.Atan2(y - 76f, x - 144f) * 6f)) % 2 == 0 ? Darker(c, 0.85f) : c);   // claveaux de la voûte
            cv.Piece(Union(Capsule(124f, 106f, 162f, 101f, 3.2f), Capsule(126f, 101f, 164f, 106f, 3.2f)), C(0.46f, 0.30f, 0.18f), 2.5f);   // bûches
            // Les flammes, la soupe qui bout et les flammes des bougies : HearthFire, animés.

            cv.Piece(Capsule(144f, 62f, 144f, 70f, 0.8f), C(0.30f, 0.30f, 0.32f), 0.8f);
            cv.Piece((x, y) => Ellipse(144f, 80f, 12f, 9f)(x, y) && y > 73, C(0.18f, 0.18f, 0.20f), 4f, (x, y, c) => x > 150 && y < 80 ? Darker(c, 1.5f) : c);   // chaudron
            cv.Piece(Ellipse(144f, 73.5f, 11f, 2.5f), C(0.62f, 0.72f, 0.36f), 1.5f, (x, y, c) => (x + y) % 4 == 0 ? C(0.82f, 0.86f, 0.50f) : c);   // soupe
            cv.Piece(Capsule(133f, 72f, 155f, 72f, 1f), C(0.30f, 0.30f, 0.32f), 1f);
            // Sur le manteau : horloge, bougeoirs, pots.
            cv.Piece(Union(Box(134, 22, 154, 40), Ellipse(144f, 22f, 10f, 6f)), C(0.52f, 0.32f, 0.18f), 3f);
            cv.Piece(Ellipse(144f, 26f, 6f, 6f), Cream, 2f, (x, y, c) => (Mathf.Abs(x - 144f) < 0.7f && y < 26f && y > 21.5f) || (Mathf.Abs(y - 26f) < 0.7f && x > 144f && x < 148f) ? C(0.12f, 0.10f, 0.10f) : c);
            cv.Piece(Ellipse(144f, 26f, 6.5f, 6.5f), Brass, 1f, (x, y, c) => Ellipse(144f, 26f, 5.5f, 5.5f)(x, y) ? Cream : c);
            cv.Piece(Ellipse(144f, 26f, 1f, 1f), C(0.12f, 0.10f, 0.10f), 0.5f);
            foreach (float bx in new[] { 112f, 176f })
            {
                cv.Piece(Union(Ellipse(bx, 39f, 4f, 1.5f), Box(bx - 1.2f, 30f, bx + 1.2f, 39f)), Brass, 1.5f);
                cv.Piece(Box(bx - 1.6f, 22f, bx + 1.6f, 30f), C(0.98f, 0.96f, 0.88f), 1.5f);
            }

            cv.Piece(Union(Box(120, 30, 128, 40), Ellipse(124f, 30f, 4f, 1.5f)), C(0.86f, 0.30f, 0.30f), 2f, (x, y, c) => y < 33 ? Cream : c);
            cv.Piece(Union(Box(160, 31, 168, 40), Ellipse(164f, 31f, 4f, 1.5f)), C(0.30f, 0.52f, 0.80f), 2f);
            // Casseroles de cuivre accrochées à côté de la cheminée.
            foreach ((float px, float py, float pr) in new[] { (196f, 26f, 8f), (208f, 40f, 6.5f) })
            {
                cv.Piece(Capsule(px, py - pr - 8f, px, py - pr, 1f), C(0.64f, 0.38f, 0.22f), 1f);
                cv.Piece(Ellipse(px, py, pr, pr), C(0.86f, 0.50f, 0.28f), 3f, (x, y, c) => x < px - pr * 0.3f && y < py ? C(1f, 0.78f, 0.52f) : c);
            }

            // Fenêtre au jardin et jardinière ; étagère de confitures.
            ViewWindow(cv, 30, 16, 70, 48, WoodDark, true);
            cv.Piece(Box(24, 54, 76, 62), C(0.56f, 0.38f, 0.24f), 2.5f);
            for (int k = 0; k < 5; k++) cv.Piece(Ellipse(30f + k * 10f, 51f, 3.2f, 3f), k % 2 == 0 ? C(0.94f, 0.36f, 0.46f) : C(0.98f, 0.86f, 0.36f), 2f);
            cv.Piece(Box(222, 32, 278, 36), Wood, 2f);
            for (int j = 0; j < 5; j++)
            {
                float jx = 226 + j * 10.5f;
                cv.Piece(Union(Box(jx, 20, jx + 8, 32), Ellipse(jx + 4f, 32f, 4f, 1f)), Color.Lerp(C(0.80f, 0.20f, 0.30f), C(1f, 0.66f, 0.24f), j / 4f), 2f,
                    (x, y, c) => y < 23 ? (((int)x + (int)y) % 2 == 0 ? C(0.86f, 0.30f, 0.30f) : Cream) : y > 26 && y < 29 && Mathf.Abs(x - jx - 4f) < 3f ? Cream : c);
            }

            // Lit à courtepointe à droite, table de nuit et bougie.
            cv.Piece(Union(Box(218, 58, 278, 76), Ellipse(248f, 58f, 30f, 7f)), WoodDark, 3f, (x, y, c) => (x - 218) % 10 == 5 && y > 60 ? Darker(c, 0.78f) : c);   // tête de lit
            cv.Piece(Box(220, 72, 276, 130), WoodDark, 3f);
            cv.Piece(Ellipse(248f, 80f, 22f, 7f), C(0.98f, 0.96f, 0.92f), 6f, null, 0.84f);   // oreiller
            cv.Piece(Box(222, 88, 274, 126), C(0.86f, 0.40f, 0.36f), 6f,
                (x, y, c) =>
                {
                    int u = (x - 222) / 9, v = (y - 88) / 9;
                    if ((x - 222) % 9 == 0 || (y - 88) % 9 == 0) return C(0.96f, 0.90f, 0.78f);   // coutures
                    int k = (u * 3 + v * 5) % 4;
                    return k == 0 ? c : k == 1 ? C(0.96f, 0.80f, 0.46f) : k == 2 ? C(0.40f, 0.62f, 0.80f) : C(0.52f, 0.72f, 0.48f);
                }, 0.78f);
            cv.Piece(Box(222, 86, 274, 92), C(0.98f, 0.96f, 0.92f), 3f);   // drap replié
            cv.Piece(Box(218, 128, 278, 134), WoodDark, 2f);
            cv.Piece(Box(196, 92, 214, 116), Wood, 3f, (x, y, c) => y == 103 ? Darker(c, 0.7f) : c);
            cv.Piece(Ellipse(205f, 109f, 1.5f, 1.5f), Brass, 1.5f);
            cv.Piece(Union(Ellipse(205f, 91f, 5f, 1.5f), Box(203.5f, 82f, 206.5f, 91f)), C(0.98f, 0.96f, 0.88f), 1.5f);
            cv.Piece(Box(198, 88, 204, 91), C(0.40f, 0.30f, 0.50f), 1f);   // livre

            // Fauteuil à bascule, coussin, plaid ; panier à tricot.
            cv.Piece(Box(32, 84, 70, 98), Wood, 3f);
            cv.Piece(Union(Box(36, 58, 66, 88), Ellipse(51f, 58f, 15f, 5f)), C(0.56f, 0.36f, 0.20f), 3f, (x, y, c) => (x - 36) % 6 == 3 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(51f, 88f, 14f, 6f), C(0.62f, 0.42f, 0.70f), 4f, (x, y, c) => ((int)x + (int)y) % 5 == 0 ? Darker(c, 0.85f) : c);
            cv.Piece((x, y) => x > 54 && x < 70 && y > 64 && y < 96 && x < 70 - (y - 64) * 0.1f, C(0.96f, 0.86f, 0.56f), 3f, (x, y, c) => ((int)y / 4) % 2 == 0 ? Darker(c, 0.9f) : (int)x % 5 == 0 ? C(0.86f, 0.40f, 0.36f) : c);   // plaid
            cv.Piece(Capsule(24f, 114f, 78f, 114f, 2f), WoodDark, 2f);
            cv.Piece(Union(Capsule(26f, 114f, 22f, 110f, 2f), Capsule(76f, 114f, 80f, 110f, 2f)), WoodDark, 2f);
            cv.Piece(Capsule(36f, 98f, 34f, 112f, 1.6f), WoodDark, 1.5f);
            cv.Piece(Capsule(66f, 98f, 68f, 112f, 1.6f), WoodDark, 1.5f);
            cv.Piece(Capsule(32f, 76f, 34f, 98f, 1.5f), WoodDark, 1.5f);
            cv.Piece(Capsule(70f, 76f, 68f, 98f, 1.5f), WoodDark, 1.5f);
            cv.Piece((x, y) => Ellipse(90f, 114f, 11f, 8f)(x, y) && y > 108, C(0.78f, 0.62f, 0.36f), 3f, (x, y, c) => ((int)x + (int)y) % 4 == 0 ? Darker(c, 0.8f) : (int)y % 3 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece(Ellipse(86f, 106f, 4.5f, 4.5f), C(0.56f, 0.40f, 0.70f), 2.5f, (x, y, c) => ((int)(x - y)) % 3 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(94f, 107f, 4.5f, 4.5f), C(0.40f, 0.70f, 0.50f), 2.5f, (x, y, c) => ((int)(x + y)) % 3 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Capsule(88f, 104f, 98f, 96f, 0.6f), Capsule(91f, 104f, 100f, 98f, 0.6f)), C(0.80f, 0.80f, 0.84f), 0.6f);   // aiguilles

            // Tapis tressé devant la cheminée, chat noir et blanc qui dort.
            Rug(cv, 144f, 152f, 48f, 19f, C(0.62f, 0.36f, 0.30f), C(0.90f, 0.80f, 0.56f));
            cv.Piece(Ellipse(149f, 152f, 17f, 5.5f), C(0.44f, 0.26f, 0.22f), 1f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.9f) : c);   // ombre du chat (SleepingCat, animé)

            // Balai de bruyère dans le coin bas droit, contre le mur.
            cv.Piece(Capsule(270f, 150f, 262f, 200f, 1.2f), Wood, 1.2f);
            cv.Piece((x, y) => y > 196 && y < 214 && Mathf.Abs(x - 261f) < 3f + (y - 196f) * 0.35f, C(0.72f, 0.58f, 0.34f), 2f, (x, y, c) => (int)x % 2 == 0 ? Darker(c, 0.82f) : c);
            cv.Piece(Box(256, 198, 266, 201), C(0.80f, 0.30f, 0.26f), 1f);
        }

        // ---------- Animations (calques de la taille de la pièce, posés par-dessus) ----------

        /// <summary>Images du calque rapide (feux, flammes, vapeur, lampes) et durée de chaque image.</summary>
        public const int FastFrames = 4;
        public const float FastFrameTime = 0.14f;

        /// <summary>Images du calque lent (le chat qui respire) et durée de chaque image.</summary>
        public const int SlowFrames = 6;
        public const float SlowFrameTime = 0.45f;

        /// <summary>
        /// Calque animé d'un modèle, image <paramref name="frame"/> : rapide (feu du poêle, vapeur de la bouilloire,
        /// lanterne et lampe qui vacillent ; feu de la cheminée, soupe qui bout, bougies) ou lent (le chat qui dort).
        /// Transparent ailleurs, même taille et même origine que <see cref="Interior"/>. null : rien d'animé.
        /// </summary>
        public static Color[,] Animation(int variant, bool slow, int frame)
        {
            var cv = new VolumeCanvas(Width, Height);
            switch (variant)
            {
                case 0 when !slow:
                    StoveFire(cv, frame);
                    Steam(cv, frame);
                    float flick = 0.5f + 0.5f * Mathf.Sin(frame * 2.3f);
                    LampGlass(cv, 92f, 10f, flick);
                    cv.Piece(Ellipse(268f, 142f + (frame % 2) * 0.4f, 3.4f + flick * 0.4f, 5f), Color.Lerp(C(1f, 0.82f, 0.48f), C(1f, 0.95f, 0.72f), 1f - flick), 3f, null, 0.95f);
                    break;
                case HearthHouse when !slow:
                    HearthFast(cv, frame);
                    break;
                case HearthHouse:
                    HearthSlow(cv, frame);
                    break;
                case Queenslander when !slow:
                    QueenslandFast(cv, frame);
                    break;
                case Queenslander:
                    QueenslandSlow(cv, frame);
                    break;
                case CoralHouse when !slow:
                    CoralFast(cv, frame);
                    break;
                case CoralHouse:
                    CoralSlow(cv, frame);
                    break;
                case DarkShack when !slow:
                    ShackCandle(cv, frame);
                    break;
                case DarkShack:
                    ShackBones(cv, frame);
                    break;
                case RorbuHome when !slow:
                    RorbuFire(cv, frame);
                    break;
                case RorbuHome:
                    RorbuSlow(cv, frame);
                    break;
                case Stilt when !slow:
                    StiltFire(cv, frame);
                    break;
                case Stilt:
                    StiltSlow(cv, frame);
                    break;
                case LogCabin when !slow:
                    LogCabinLife(cv, frame);
                    break;
                case Floating when !slow:
                    FloatingLife(cv, frame);
                    break;
                case Chalet when !slow:
                    ChaletFire(cv, frame);
                    break;
                case 3 when !slow:
                    HearthFire(cv, frame);
                    break;
                case 3:
                    SleepingCat(cv, frame);
                    break;
                default:
                    return null;
            }

            return cv.Finish(C(0.15f, 0.11f, 0.09f), 0.4f);
        }

        /// <summary>Le feu derrière la vitre du poêle : langues de flammes qui montent et descendent, grille par-dessus.</summary>
        private static void StoveFire(VolumeCanvas cv, int frame)
        {
            cv.Piece(Box(21, 73, 49, 99), C(0.12f, 0.08f, 0.08f), 1f,
                (x, y, c) =>
                {
                    if ((x - 20) % 10 == 0 || y == 86) return C(0.18f, 0.18f, 0.20f);
                    float h = 13f + 6f * Mathf.Sin(x * 0.55f + frame * 1.7f) + 3f * Mathf.Sin(x * 1.3f - frame * 2.9f);
                    float top = 99f - h;
                    if (y < top) return y > top - 3 && (x + frame) % 4 == 0 ? C(0.60f, 0.20f, 0.08f) : c;
                    float depth = (y - top) / Mathf.Max(1f, h);
                    return depth > 0.65f ? C(1f, 0.90f, 0.46f) : depth > 0.3f ? C(1f, 0.64f, 0.22f) : C(0.92f, 0.38f, 0.14f);
                }, 0.5f);
        }

        /// <summary>Volutes de vapeur qui montent du bec de la bouilloire, grossissent et s'effacent.</summary>
        private static void Steam(VolumeCanvas cv, int frame)
        {
            for (int k = 0; k < 3; k++)
            {
                float t = ((k + frame / (float)FastFrames) % 3f) / 3f;   // 0 au bec, 1 en haut
                float sx = 12f + Mathf.Sin(t * 5f + k) * 1.5f + t * 2f, sy = 30f - t * 20f, sr = 1.6f + t * 1.6f;
                if (t > 0.92f) continue;
                cv.Piece(Ellipse(sx, sy, sr, sr * 0.8f), Color.Lerp(C(0.94f, 0.96f, 0.98f), C(0.78f, 0.84f, 0.88f), t), 2f);
            }
        }

        /// <summary>Verre de la lanterne suspendue (et son chapeau), plus ou moins vif selon <paramref name="flicker"/>.</summary>
        private static void LampGlass(VolumeCanvas cv, float x, float chainEnd, float flicker)
        {
            cv.Piece(Union(Ellipse(x, chainEnd + 9f, 6f, 7f), Box(x - 5f, chainEnd + 5f, x + 5f, chainEnd + 14f)),
                Color.Lerp(C(1f, 0.82f, 0.46f), C(1f, 0.95f, 0.72f), flicker), 5f, null, 0.95f);
            cv.Piece(Ellipse(x, chainEnd + 10f, 1.5f, 2.6f + flicker), C(1f, 0.98f, 0.86f), 1f);   // la mèche
            cv.Piece(Union(Ellipse(x, chainEnd + 3f, 7f, 3f), Box(x - 3f, chainEnd, x + 3f, chainEnd + 3f)), Brass, 2f);
            cv.Piece(Box(x - 6f, chainEnd + 15f, x + 6f, chainEnd + 18f), Brass, 1.5f);
        }

        /// <summary>Feu de la cheminée (flammes qui dansent), soupe qui bout dans le chaudron, flammes des trois bougies.</summary>
        private static void HearthFire(VolumeCanvas cv, int frame)
        {
            (float fx, float fh)[] flames = { (132f, 10f), (140f, 16f), (148f, 13f), (156f, 9f) };
            for (int i = 0; i < flames.Length; i++)
            {
                float fx = flames[i].fx + Mathf.Sin(frame * 1.9f + i * 2.4f) * 1.2f;
                float fh = flames[i].fh * (0.82f + 0.3f * (0.5f + 0.5f * Mathf.Sin(frame * 1.6f + i * 2.1f)));
                cv.Piece((x, y) => Ellipse(fx, 100f - fh * 0.5f, 4.6f, fh * 0.62f)(x, y) || (y < 100f - fh * 0.9f && y > 100f - fh * 1.3f && Mathf.Abs(x - fx) < (y - (100f - fh * 1.3f)) * 0.5f),
                    C(1f, 0.52f, 0.14f), 3f, (x, y, c) => y > 99f - fh * 0.3f ? (Mathf.Abs(x - fx) < 2f ? C(1f, 0.94f, 0.60f) : c) : C(1f, 0.82f, 0.32f));
            }

            // Étincelles qui montent.
            foreach (int k in new[] { 0, 1, 2 })
            {
                float t = ((k * 1.3f + frame) % FastFrames) / FastFrames;
                cv.Dot(Mathf.RoundToInt(136f + k * 9f + Mathf.Sin(frame + k) * 2f), Mathf.RoundToInt(84f - t * 14f), C(1f, 0.86f, 0.40f));
            }

            // Bulles de la soupe.
            foreach (int k in new[] { 0, 1, 2 })
            {
                float bx = 137f + ((k * 5 + frame * 3) % 14), r = 0.8f + ((k + frame) % 3) * 0.5f;
                cv.Piece(Ellipse(bx, 73.5f, r + 0.4f, r), C(0.86f, 0.90f, 0.56f), 1f);
            }

            // Flammes des bougies (manteau et table de nuit).
            foreach ((float bx, float by, int seed) in new[] { (112f, 19.5f, 0), (176f, 19.5f, 1), (205f, 79.5f, 2) })
            {
                float s = Mathf.Sin(frame * 2.2f + seed * 1.7f);
                cv.Piece(Ellipse(bx + s * 0.4f, by - s * 0.3f, 1.3f + s * 0.15f, 2.3f + s * 0.4f), C(1f, 0.78f, 0.30f), 1f,
                    (x, y, c) => y > by ? C(1f, 0.95f, 0.70f) : c);
            }
        }

        /// <summary>Le chat noir et blanc qui dort sur le tapis : il respire, remue le bout de la queue, et une oreille frémit.</summary>
        private static void SleepingCat(VolumeCanvas cv, int frame)
        {
            Color cat = C(0.16f, 0.14f, 0.16f);
            float phase = frame * Mathf.PI * 2f / SlowFrames;
            float breath = Mathf.Sin(phase);
            cv.Piece(Ellipse(150f, 147f - breath * 0.4f, 13f, 7.5f + breath * 0.6f), cat, 5f, (x, y, c) => x < 146 && y > 146 ? Cream : c);
            cv.Piece(Ellipse(138f, 146f, 6.5f, 5.5f), cat, 4f, (x, y, c) => y > 147 ? Cream : c);
            bool twitch = frame == 3;
            cv.Piece(Union((x, y) => y > 137 && y < 143 && Mathf.Abs(x - 135f) < (y - 137f) * 0.6f,
                (x, y) => y > (twitch ? 138 : 137) && y < 143 && Mathf.Abs(x - (twitch ? 142f : 141f)) < (y - (twitch ? 138f : 137f)) * 0.6f), cat, 2f);
            float tip = Mathf.Sin(phase * 2f);
            var tail = new Vector2(147f + tip * 4f, 156f - Mathf.Abs(tip) * 3f);
            cv.Piece(Union(Capsule(162f, 150f, 157f, 157f, 1.8f), Capsule(157f, 157f, tail.x, tail.y, 1.7f)), cat, 1.8f);
            cv.Piece(Ellipse(tail.x, tail.y, 2.2f, 1.9f), Cream, 1.5f);   // bout de la queue blanc
            cv.Piece(Union(Capsule(134f, 146f, 136f, 146f, 0.4f), Capsule(139f, 146f, 141f, 146f, 0.4f)), C(0.40f, 0.36f, 0.36f), 0.5f);   // yeux fermés
        }

        // ---------- 4. Cabane de l'ama ----------

        /// <summary>Petite étoile à cinq branches aux pointes arrondies (signe porte-bonheur des ama).</summary>
        private static System.Func<float, float, bool> Star(float cx, float cy, float r) => (x, y) =>
        {
            float dx = x - cx, dy = cy - y;
            float a = Mathf.Atan2(dx, dy);
            return Mathf.Sqrt(dx * dx + dy * dy) < r * (0.62f + 0.38f * Mathf.Cos(5f * a));
        };

        /// <summary>
        /// Cabane de Chiyo : enduit crème entre poteaux sombres, fenêtre sur la mer entre deux shoji ouverts, tenue blanche
        /// d'ama suspendue à une perche (étoile et grille brodées), filet qui sèche et panier ; tatamis ; lanterne de
        /// papier, baquet et paniers de coquillages au fond à droite, table basse et théière, baquet de la récolte.
        /// </summary>
        private static void AmaCabin(VolumeCanvas cv)
        {
            Color plaster = C(0.90f, 0.84f, 0.70f);
            Color post = C(0.30f, 0.20f, 0.14f);
            Color paper = C(0.97f, 0.95f, 0.86f);
            Color navy = C(0.16f, 0.20f, 0.42f);
            Color straw = C(0.80f, 0.74f, 0.48f);
            cv.Piece(Box(-1, -1, Width + 1, WallBottom), plaster, 1.5f,
                (x, y, c) => (x * 5 + y * 3) % 41 == 0 ? Darker(c, 0.92f) : c);
            foreach (int px in new[] { 6, 100, 188, 282 })
            {
                cv.Piece(Box(px - 4, -1, px + 4, WallBottom), post, 2f, (x, y, c) => y % 11 == 0 ? Darker(c, 0.85f) : c);
            }

            cv.Piece(Box(-1, 4, Width + 1, 11), post, 2f);                       // poutre haute
            cv.Piece(Box(-1, WallBottom - 5, Width + 1, WallBottom + 1), post, 1.5f);

            // Fenêtre sur la mer, shoji ouverts de chaque côté.
            Window(cv, 124, 18, 164, 52, post, C(0.98f, 0.84f, 0.70f), C(0.30f, 0.56f, 0.74f));
            foreach (int sx in new[] { 106, 168 })
            {
                cv.Piece(Box(sx, 14, sx + 14, 60), paper, 1.5f, (x, y, c) => (x - sx) % 7 == 0 || (y - 14) % 9 == 0 ? post : c);
            }

            // Tenue d'ama suspendue à une perche de bambou : veste blanche aux larges manches, corde bleue, signes brodés.
            cv.Piece(Capsule(16f, 16f, 92f, 16f, 2f), C(0.70f, 0.66f, 0.36f), 2f, (x, y, c) => (int)x % 13 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece(Capsule(20f, 10f, 20f, 16f, 1f), C(0.50f, 0.40f, 0.30f), 1f);
            cv.Piece(Capsule(88f, 10f, 88f, 16f, 1f), C(0.50f, 0.40f, 0.30f), 1f);
            System.Func<float, float, bool> jacket = Union(
                (x, y) => y > 17 && y < 34 && x > 20f + (y - 17f) * 0.35f && x < 88f - (y - 17f) * 0.35f,
                (x, y) => y > 17 && y < 70 && Mathf.Abs(x - 54f) < 17f + Mathf.Sin(y * 0.4f) * 0.6f);
            cv.Piece(jacket, C(0.95f, 0.95f, 0.92f), 3f,
                (x, y, c) =>
                {
                    if (y < 34 && Mathf.Abs(x - 54f) < 8f - (y - 17f) * 0.45f) return Darker(c, 0.82f);    // col en V
                    if (Mathf.Abs(x - 54f) < 1f && y > 26) return Darker(c, 0.88f);                         // croisé
                    return (x * 3 + y * 7) % 29 == 0 ? Darker(c, 0.93f) : c;
                });
            cv.Piece(Box(37, 44, 71, 48), navy, 1.5f);                                                   // corde nouée
            cv.Piece(Capsule(66f, 48f, 69f, 58f, 1.2f), navy, 1f);
            cv.Piece(Star(46f, 58f, 6f), navy, 0.6f);
            cv.Piece((x, y) => x > 54 && x < 65 && y > 52 && y < 63 && ((int)(x - 54) % 4 == 0 || (int)(y - 52) % 4 == 0), navy, 0.5f);

            // Filet qui sèche avec ses flotteurs, panier tressé accroché.
            cv.Piece((x, y) => x > 200 && x < 266 && y > 12 && y < 52 + Mathf.Sin(x * 0.12f) * 3f && (((int)x + (int)y) % 6 == 0 || ((int)x - (int)y + 300) % 6 == 0), C(0.86f, 0.82f, 0.62f), 0.6f);
            foreach (int fx in new[] { 206, 228, 250 })
            {
                cv.Piece(Ellipse(fx, 14f, 3.5f, 3f), C(0.94f, 0.40f, 0.24f), 2f);
            }

            cv.Piece(Ellipse(272f, 38f, 9f, 11f), C(0.72f, 0.56f, 0.32f), 3f, (x, y, c) => ((int)x + (int)y * 2) % 5 == 0 ? Darker(c, 0.75f) : (int)y % 4 == 0 ? Darker(c, 0.88f) : c);

            // Tatamis : nattes de paille aux bords de tissu sombre, posées tantôt en long, tantôt en large.
            Color hem = C(0.22f, 0.28f, 0.20f);
            cv.Piece(Box(-1, WallBottom, Width + 1, Height + 1), straw, 1.2f,
                (x, y, c) =>
                {
                    int fy = y - WallBottom;
                    int row = fy / 48;
                    bool along = (row + x / 96) % 2 == 0;
                    int u = along ? x % 96 : (x + 48) % 48;
                    int v = along ? fy % 48 : fy % 48;
                    if (u < 3 || v < 3) return hem;
                    bool weave = along ? x % 2 == 0 : y % 2 == 0;
                    return weave ? Darker(c, 0.94f) : (x * 7 + y * 3) % 53 == 0 ? Darker(c, 0.86f) : c;
                }, 0.9f, 0.8f);

            // Lanterne de papier dans le coin gauche, au fond.
            cv.Piece(Box(14, 116, 36, 122), post, 2f);
            cv.Piece(Box(16, 86, 34, 116), paper, 3f, (x, y, c) => (y - 86) % 10 == 0 || x == 25 ? Darker(post, 1.2f) : Color.Lerp(c, C(1f, 0.86f, 0.52f), 0.35f));
            cv.Piece(Box(14, 82, 36, 87), post, 1.5f);

            // Au fond à droite : grand baquet de bois cerclé et paniers de coquillages.
            cv.Piece((x, y) => Ellipse(236f, 100f, 22f, 18f)(x, y) && y > 86, C(0.66f, 0.48f, 0.28f), 4f,
                (x, y, c) => (int)y == 98 || (int)y == 108 ? C(0.36f, 0.34f, 0.32f) : (int)x % 6 == 0 ? Darker(c, 0.85f) : c);
            cv.Piece(Ellipse(236f, 88f, 22f, 7f), C(0.30f, 0.46f, 0.56f), 1.5f, (x, y, c) => (x + y) % 7 == 0 ? Color.Lerp(c, Color.white, 0.35f) : c);
            cv.Piece(Ellipse(268f, 104f, 12f, 10f), C(0.76f, 0.60f, 0.34f), 3f, (x, y, c) => ((int)x + (int)y) % 4 == 0 ? Darker(c, 0.76f) : c);
            foreach ((float sx, float sy, Color sc) in new[] { (263f, 96f, C(0.96f, 0.86f, 0.76f)), (270f, 94f, C(0.90f, 0.70f, 0.62f)), (274f, 98f, C(0.98f, 0.94f, 0.88f)) })
            {
                cv.Piece(Ellipse(sx, sy, 3.5f, 2.8f), sc, 2f);
            }

            // Table basse ronde, théière de fonte et deux tasses, coussin violet.
            cv.Piece(Box(210, 166, 216, 178), post, 1.5f);
            cv.Piece(Box(240, 166, 246, 178), post, 1.5f);
            cv.Piece(Ellipse(228f, 160f, 28f, 10f), C(0.46f, 0.28f, 0.16f), 4f, (x, y, c) => (x * 3 + y) % 23 == 0 ? Darker(c, 0.85f) : c);
            cv.Piece(Ellipse(226f, 152f, 7f, 6f), C(0.20f, 0.20f, 0.22f), 4f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Capsule(220f, 146f, 232f, 146f, 1f), C(0.30f, 0.30f, 0.32f), 1.5f);
            cv.Piece(Capsule(232f, 152f, 237f, 149f, 1.2f), C(0.20f, 0.20f, 0.22f), 1.5f);
            cv.Piece(Ellipse(244f, 158f, 3.5f, 3f), C(0.90f, 0.88f, 0.80f), 2f);
            cv.Piece(Ellipse(212f, 160f, 3.5f, 3f), C(0.90f, 0.88f, 0.80f), 2f);
            cv.Piece(Ellipse(186f, 182f, 14f, 9f), C(0.50f, 0.32f, 0.56f), 3f, (x, y, c) => Mathf.Abs(x - 186f) < 1.5f && Mathf.Abs(y - 182f) < 1.5f ? Darker(c, 0.7f) : c);

            // Baquet de la récolte, en bas à gauche : eau, ormeaux et oursins.
            cv.Piece((x, y) => Ellipse(44f, 172f, 23f, 15f)(x, y) && y > 164, C(0.62f, 0.44f, 0.26f), 4f,
                (x, y, c) => (int)y == 176 ? C(0.36f, 0.34f, 0.32f) : (int)x % 6 == 0 ? Darker(c, 0.85f) : c);
            cv.Piece(Ellipse(44f, 164f, 23f, 8f), C(0.28f, 0.50f, 0.60f), 1.5f, (x, y, c) => (x - y) % 9 == 0 ? Color.Lerp(c, Color.white, 0.35f) : c);
            cv.Piece(Ellipse(36f, 163f, 6f, 4f), C(0.62f, 0.56f, 0.46f), 2.5f, (x, y, c) => ((int)(x + y)) % 3 == 0 ? C(0.56f, 0.72f, 0.70f) : c);
            cv.Piece(Ellipse(52f, 165f, 5f, 3.5f), C(0.64f, 0.58f, 0.48f), 2.5f, (x, y, c) => ((int)(x - y)) % 3 == 0 ? C(0.70f, 0.60f, 0.76f) : c);
            cv.Piece((x, y) => { float dx = x - 46f, dy = y - 159f; float a = Mathf.Atan2(dy, dx); return Mathf.Sqrt(dx * dx + dy * dy) < 3.5f + 1.5f * Mathf.Abs(Mathf.Sin(a * 6f)); }, C(0.22f, 0.12f, 0.24f), 2f);
        }
    }
}
