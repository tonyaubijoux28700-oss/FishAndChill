using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Façades des trois maisons d'habitants de l'île, dans le style en volume (<see cref="VolumeCanvas"/>, 32 px par case),
    /// 128×128 px comme les anciennes (mêmes portes, même pied à 6 px du bas, y compté depuis le haut) :
    /// 0 cabane du vieux pêcheur, 1 maison pastel de la maman et de son enfant, 3 chaumière de pierre de la grand-mère.
    /// </summary>
    public static class VillageFacadeArt
    {
        public const int Size = 128;

        /// <summary>Pied de la façade (la porte).</summary>
        public static readonly Vector2 Pivot = new Vector2(0.5f, 6f / Size);

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Cream = C(0.97f, 0.95f, 0.90f);
        private static readonly Color Wood = C(0.60f, 0.40f, 0.24f);
        private static readonly Color WoodDark = C(0.38f, 0.24f, 0.14f);
        private static readonly Color Glass = C(0.62f, 0.84f, 0.94f);
        private static readonly Color Brass = C(0.90f, 0.72f, 0.32f);
        private static readonly Color Leaf = C(0.34f, 0.62f, 0.30f);
        private static readonly Color LeafDark = C(0.22f, 0.46f, 0.24f);
        private static readonly Color Iron = C(0.20f, 0.20f, 0.22f);
        private static readonly Color Lamp = C(1f, 0.86f, 0.46f);
        private static readonly Color Terracotta = C(0.80f, 0.44f, 0.28f);

        /// <summary>La façade d'un modèle de maison (0, 1 ou 3 ; un autre numéro donne la chaumière).</summary>
        public static Color[,] House(int look)
        {
            switch (look)
            {
                case 0: return FisherCabin();
                case 1: return FamilyHouse();
                default: return Cottage();
            }
        }

        // ======================================================================
        // 0. Cabane du vieux pêcheur
        // ======================================================================

        private static Color[,] FisherCabin()
        {
            var cv = new VolumeCanvas(Size, Size);
            Color blue = C(0.36f, 0.58f, 0.80f), rust = C(0.82f, 0.38f, 0.30f);

            // Pilotis courts, murs de planches bleues délavées (la peinture part par endroits), poteaux d'angle.
            cv.Piece(Box(12, 112, 116, 124), WoodDark, 2f, (x, y, c) => x % 13 < 4 ? c : Color.clear);
            cv.Piece(Box(14, 56, 114, 114), blue, 2.5f, (x, y, c) =>
            {
                if (x % 7 == 0) return Darker(c, 0.72f);
                if (((x / 7) * 5 + y / 10) % 9 == 0 && y % 10 < 4) return C(0.72f, 0.62f, 0.48f);
                return (x * 3 + y * 7) % 23 == 0 ? Darker(c, 1.12f) : c;
            });
            cv.Piece(Union(Box(12, 56, 17, 114), Box(111, 56, 116, 114)), Cream, 2f);
            cv.Piece(Box(10, 110, 118, 116), Wood, 2.5f, (x, y, c) => x % 9 == 0 ? Darker(c, 0.72f) : c);

            // Fenêtre à volets rouille, rideaux, jardinière de géraniums.
            Window(cv, 36, 84, 18, 16, Cream, rust, C(0.96f, 0.90f, 0.70f));
            FlowerBox(cv, 36, 97, 28, Wood, C(0.94f, 0.30f, 0.34f), C(1f, 0.94f, 0.94f));

            // Porte crème, marches de bois, lanterne de marin.
            Door(cv, 82, 74, 112, 20, Cream, false);
            cv.Piece(Union(Box(70, 112, 94, 118), Box(68, 118, 96, 124)), Wood, 2f, (x, y, c) => y == 118 ? Darker(c, 0.7f) : x % 8 == 0 ? Darker(c, 0.82f) : c);
            WallLantern(cv, 100f, 78f);

            // Casier à crabes au pied du mur, rames, bouée, canne à pêche appuyée.
            cv.Piece(Union(Box(20, 102, 44, 116), Ellipse(32f, 102f, 12f, 4f)), C(0.66f, 0.50f, 0.30f), 2.5f,
                (x, y, c) => x % 4 == 0 || y % 4 == 0 ? Darker(c, 0.75f) : C(0.16f, 0.20f, 0.26f));
            cv.Piece(Union(Capsule(5f, 64f, 9f, 116f, 1.3f), Capsule(11f, 66f, 3f, 116f, 1.3f)), Wood, 1.5f);
            cv.Piece(Union(Ellipse(8.5f, 112f, 2.6f, 6f), Ellipse(3.5f, 112f, 2.6f, 6f)), Darker(Wood, 1.12f), 2f);
            Buoy(cv, 104f, 96f, 6.5f, 3f, rust);
            cv.Piece(Capsule(124f, 36f, 116f, 116f, 0.7f), C(0.46f, 0.30f, 0.18f), 0.8f);
            cv.Piece(Ellipse(117.5f, 100f, 2.2f, 2.2f), Iron, 1.5f);

            // Toit de palmes séchées en deux épaisseurs, faîtage lié, franges.
            Color thatch = C(0.82f, 0.68f, 0.40f);
            cv.Piece((x, y) => y > 16 && y < 62 && Mathf.Abs(x - 64f) < 63f - (62f - y) * 1.05f, thatch, 6f, (x, y, c) =>
            {
                if (y % 12 > 9) return Darker(c, 0.74f);
                return (x + y / 3) % 5 == 0 ? Darker(c, 0.80f) : (x * 7) % 11 == 0 ? Darker(c, 1.12f) : c;
            });
            cv.Piece((x, y) => y > 55 && y < 68 && x > 1 && x < 127 && y < 62 + (x % 6 < 3 ? 6 : 3), C(0.74f, 0.58f, 0.32f), 2f,
                (x, y, c) => x % 3 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Capsule(46f, 19f, 82f, 19f, 3.6f), C(0.70f, 0.54f, 0.30f), 3f, (x, y, c) => x % 8 == 0 ? WoodDark : c);

            // Filet garni de flotteurs, tendu sous l'avant-toit.
            float Sag(float x) => 62f + 11f * Mathf.Sin((x - 18f) / 42f * Mathf.PI);
            cv.Piece((x, y) => x > 18 && x < 60 && y > 60 && y < Sag(x) && (((int)x + (int)y) % 4 == 0 || ((int)x - (int)y + 200) % 4 == 0),
                C(0.92f, 0.88f, 0.70f), 0.6f, null, 0.5f);
            for (int fx = 23; fx <= 55; fx += 8)
            {
                cv.Piece(Ellipse(fx, Sag(fx), 2f, 1.5f), C(0.96f, 0.62f, 0.28f), 1.2f);
            }

            // Mouette sur le faîte.
            Gull(cv, 88f, 12f);
            return Finish(cv);
        }

        // ======================================================================
        // 1. Maison pastel (la maman et son enfant)
        // ======================================================================

        private static Color[,] FamilyHouse()
        {
            var cv = new VolumeCanvas(Size, Size);
            Color peach = C(0.98f, 0.78f, 0.66f), green = C(0.36f, 0.62f, 0.46f);

            // Cheminée (derrière le toit).
            cv.Piece(Box(88, 8, 100, 34), Cream, 2.5f, (x, y, c) => y % 6 == 0 ? Darker(c, 0.84f) : c);
            cv.Piece(Box(86, 4, 102, 10), C(0.62f, 0.56f, 0.52f), 2f);

            // Enduit pêche, chaînes d'angle blanches, soubassement de pierre, corniche.
            cv.Piece(Box(12, 52, 116, 118), peach, 2.5f, (x, y, c) => (x * 5 + y * 3) % 29 == 0 ? Darker(c, 0.92f) : (x * 7 + y) % 31 == 0 ? Darker(c, 1.06f) : c);
            cv.Piece(Union(Box(12, 52, 19, 112), Box(109, 52, 116, 112)), Cream, 2f,
                (x, y, c) => (y - 52) % 7 == 0 ? Darker(c, 0.8f) : ((y - 52) / 7) % 2 == 0 && (x < 17 && x > 13 || x > 111 && x < 115) ? Darker(c, 0.92f) : c);
            cv.Piece(Box(10, 110, 118, 120), C(0.74f, 0.72f, 0.68f), 2f, (x, y, c) => y == 114 || (x + (y > 114 ? 5 : 0)) % 10 == 0 ? Darker(c, 0.75f) : c);
            cv.Piece(Box(8, 48, 120, 54), Cream, 2f, (x, y, c) => y == 53 ? Darker(c, 0.8f) : c);

            // Fenêtres à volets verts, rideaux roses et jaunes, jardinières.
            Window(cv, 33, 78, 16, 18, Cream, green, C(0.96f, 0.68f, 0.76f));
            Window(cv, 95, 78, 16, 18, Cream, green, C(1f, 0.88f, 0.52f));
            FlowerBox(cv, 33, 92, 26, Cream, C(0.94f, 0.36f, 0.56f), C(1f, 0.84f, 0.30f));
            FlowerBox(cv, 95, 92, 26, Cream, C(0.66f, 0.46f, 0.92f), C(1f, 0.96f, 0.96f));

            // Porte verte en arc sous un fronton, pilastres, imposte, pots de fleurs, marche.
            cv.Piece((x, y) => y > 62 && y < 72 && Mathf.Abs(x - 64f) < (y - 62f) * 1.6f + 4f, Cream, 2f);
            cv.Piece(Union(Box(51, 72, 56, 118), Box(72, 72, 77, 118)), Cream, 2f, (x, y, c) => y % 8 == 0 ? Darker(c, 0.86f) : c);
            Door(cv, 64, 76, 118, 16, green, true);
            cv.Piece(Box(50, 117, 78, 124), C(0.86f, 0.84f, 0.80f), 2f);
            FlowerPot(cv, 46f, 118f, C(0.96f, 0.36f, 0.40f));
            FlowerPot(cv, 82f, 118f, C(1f, 0.84f, 0.30f));

            // Jouets de l'enfant : ballon, seau et pelle de plage, cerf-volant pris sur le toit.
            cv.Piece(Ellipse(106f, 117f, 4.5f, 4.5f), C(0.92f, 0.28f, 0.28f), 3f,
                (x, y, c) => Mathf.Abs(x - 106f) < 1.2f || Mathf.Abs(y - 117f) < 1.2f ? Cream : c);
            cv.Piece(Union(Box(14, 110, 24, 121), Ellipse(19f, 110f, 5f, 1.6f)), C(0.30f, 0.62f, 0.92f), 2f);
            cv.Piece(Capsule(26f, 104f, 22f, 121f, 0.8f), C(1f, 0.80f, 0.24f), 1f);
            cv.Piece(Ellipse(26f, 104f, 2.4f, 2f), C(1f, 0.80f, 0.24f), 1.2f);

            // Toit de tuiles rondes en terre cuite, débordant.
            cv.Piece((x, y) => y > 12 && y < 52 && Mathf.Abs(x - 64f) < 63f - (52f - y) * 1.25f, Terracotta, 5f, (x, y, c) =>
            {
                int row = y / 6;
                int col = (x + (row % 2) * 4) % 8;
                if (y % 6 == 5) return Darker(c, 0.70f);
                return col == 0 ? Darker(c, 0.80f) : y % 6 < 2 && col > 2 && col < 6 ? Darker(c, 1.14f) : c;
            });

            // Oeil-de-boeuf dans le toit, cerf-volant accroché au bord, fleurs de bougainvillée sur l'angle.
            cv.Piece(Ellipse(64f, 34f, 7.5f, 6.5f), Cream, 2.5f);
            cv.Piece(Ellipse(64f, 34f, 4.8f, 4f), Glass, 2f, (x, y, c) => x == 64 || y == 34 ? Cream : x + y < 96 ? C(0.94f, 0.99f, 1f) : c);
            cv.Piece((x, y) => Mathf.Abs(x - 110f) / 7f + Mathf.Abs(y - 36f) / 9f < 1f, C(1f, 0.82f, 0.26f), 2f,
                (x, y, c) => x > 110 == y < 36 ? C(0.36f, 0.66f, 0.94f) : c);
            cv.Piece((x, y) => x > 110 && x < 122 && Mathf.Abs(y - (45f + (x - 110f) * 0.9f + 2f * Mathf.Sin(x * 0.9f))) < 0.7f, Iron, 0.5f, null, 0.4f);
            foreach (float bx in new[] { 113.5f, 118.5f })
            {
                cv.Piece(Ellipse(bx, 45f + (bx - 110f) * 0.9f + 2f * Mathf.Sin(bx * 0.9f), 1.6f, 1.2f), C(0.94f, 0.30f, 0.36f), 1f);
            }

            cv.Piece((x, y) => Union(Ellipse(12f, 54f, 11f, 7f), Ellipse(8f, 64f, 7f, 9f))(x, y), Leaf, 3.5f,
                (x, y, c) => (x * 5 + y * 3) % 7 < 3 ? C(0.88f, 0.26f, 0.56f) : (x + y) % 4 == 0 ? LeafDark : c);
            return Finish(cv);
        }

        // ======================================================================
        // 3. Chaumière de pierre (la grand-mère)
        // ======================================================================

        private static Color[,] Cottage()
        {
            var cv = new VolumeCanvas(Size, Size);
            Color stone = C(0.70f, 0.68f, 0.62f);

            // Cheminée de pierre (derrière le chaume).
            cv.Piece(Box(84, 4, 98, 26), stone, 2.5f, (x, y, c) => y % 6 == 0 || (x + (y / 6 % 2) * 5) % 10 == 0 ? Darker(c, 0.72f) : c);
            cv.Piece(Box(82, 2, 100, 7), Darker(stone, 0.85f), 2f);

            // Murs en moellons arrondis de tailles et de teintes variées.
            cv.Piece(Box(14, 56, 114, 122), stone, 2.5f, (x, y, c) =>
            {
                int row = (y - 56) / 8;
                int seam = (x + row * 7) % 14;
                if ((y - 56) % 8 == 0 || seam == 0) return Darker(c, 0.66f);
                if ((y - 56) % 8 == 1 && seam > 1 && seam < 13) return Darker(c, 1.1f);
                int tone = (row * 3 + (x + row * 7) / 14) % 4;
                return tone == 0 ? Darker(c, 0.9f) : tone == 1 ? C(0.74f, 0.70f, 0.60f) : tone == 2 ? C(0.66f, 0.66f, 0.64f) : c;
            });

            // Fenêtres à petits carreaux, dentelle à gauche, lampe allumée à droite.
            Window(cv, 32, 86, 16, 14, WoodDark, null, C(0.98f, 0.96f, 0.92f));
            Window(cv, 96, 86, 14, 14, WoodDark, null, null, true);
            FlowerBox(cv, 32, 97, 24, WoodDark, C(0.96f, 0.56f, 0.70f), C(0.98f, 0.96f, 0.92f));

            // Porte ronde à pentures de fer, lanterne, marche usée, chat endormi.
            Door(cv, 64, 78, 122, 20, C(0.56f, 0.34f, 0.20f), true);
            foreach (int hy in new[] { 96, 112 })
            {
                cv.Piece(Box(54.5f, hy, 66, hy + 2.5f), Iron, 1f);
                cv.Piece(Ellipse(66f, hy + 1.2f, 1.6f, 1.6f), Iron, 1f);
            }

            cv.Piece(Box(50, 120, 78, 126), C(0.56f, 0.54f, 0.50f), 2f);
            WallLantern(cv, 82f, 82f);
            cv.Piece(Ellipse(46f, 120f, 6f, 3.4f), C(0.94f, 0.60f, 0.28f), 3f, (x, y, c) => x % 3 == 0 ? Darker(c, 0.84f) : c);
            cv.Piece(Ellipse(41f, 118.5f, 3f, 2.6f), C(0.94f, 0.60f, 0.28f), 2.5f);
            cv.Piece(Union((x, y) => y < 117 && y > 114 && Mathf.Abs(x - 39.5f) < (y - 114f) * 0.6f,
                (x, y) => y < 117 && y > 114 && Mathf.Abs(x - 42.5f) < (y - 114f) * 0.6f), C(0.94f, 0.60f, 0.28f), 1f);
            cv.Piece(Capsule(51f, 121f, 54f, 118f, 1f), C(0.94f, 0.60f, 0.28f), 1f);

            // Roses trémières le long du mur de droite, arrosoir, lierre sur l'angle gauche.
            for (int i = 0; i < 3; i++)
            {
                float sx = 106f + i * 5f, top = 70f + (i % 2) * 8f;
                cv.Piece(Capsule(sx, top, sx, 122f, 0.8f), LeafDark, 1f);
                for (float by = top; by < 112f; by += 6f)
                {
                    cv.Piece(Ellipse(sx + ((int)by % 12 < 6 ? 1.5f : -1.5f), by, 2.6f, 2.2f), i == 1 ? C(0.98f, 0.82f, 0.88f) : C(0.90f, 0.36f, 0.56f), 1.5f);
                }
            }

            cv.Piece(Union(Box(86, 112, 98, 122), Capsule(98f, 114f, 104f, 108f, 1.2f), Ellipse(105f, 107f, 2f, 1.5f)), C(0.46f, 0.62f, 0.64f), 2f);
            cv.Piece(Capsule(88f, 112f, 96f, 110f, 0.8f), C(0.46f, 0.62f, 0.64f), 1f);
            cv.Piece((x, y) => x > 10 && x < 28 && y > 52 && y < 118 && (x * 3 + y * 5) % 7 < 3 && (x - 10) * 4 > (y - 52) * 0.4f, Leaf, 2f,
                (x, y, c) => (x + y) % 5 == 0 ? LeafDark : c);

            // Toit de chaume épais et arrondi, moussu, lucarne en sourcil.
            cv.Piece((x, y) => Ellipse(64f, 62f, 64f, 48f)(x, y) && y < 64 && y > 12, C(0.84f, 0.72f, 0.44f), 8f, (x, y, c) =>
            {
                if ((x * 7 + y * 3) % 47 < 6 && y < 50) return C(0.46f, 0.62f, 0.32f);
                if (y > 58) return x % 3 == 0 ? Darker(c, 0.7f) : Darker(c, 0.88f);
                return (x + y / 2) % 4 == 0 ? Darker(c, 0.78f) : y % 7 == 0 ? Darker(c, 0.88f) : c;
            });
            cv.Piece((x, y) => Ellipse(64f, 40f, 14f, 10f)(x, y) && y < 44, C(0.86f, 0.74f, 0.46f), 4f, (x, y, c) => (x + y / 2) % 4 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Box(57, 36, 71, 46), Ellipse(64f, 36f, 7f, 4f)), WoodDark, 2f);
            cv.Piece(Union(Box(59, 37, 69, 45), Ellipse(64f, 37f, 5f, 3f)), Lamp, 1.5f, (x, y, c) => x == 64 || y == 41 ? WoodDark : c, 0.8f, 0.85f);
            return Finish(cv);
        }

        // ======================================================================
        // Pièces communes
        // ======================================================================

        private static void Window(VolumeCanvas cv, float cx, float cy, float w, float h, Color frame, Color? shutter = null, Color? curtain = null, bool lit = false)
        {
            float x0 = cx - w / 2, x1 = cx + w / 2, y0 = cy - h / 2, y1 = cy + h / 2;
            if (shutter.HasValue)
            {
                Color s = shutter.Value;
                cv.Piece(Union(Box(x0 - 8, y0 - 1, x0 - 2, y1 + 1), Box(x1 + 2, y0 - 1, x1 + 8, y1 + 1)), s, 2f,
                    (x, y, c) => y % 3 == 0 ? Darker(c, 0.78f) : x == (int)(x0 - 5) || x == (int)(x1 + 5) ? Darker(c, 0.9f) : c);
            }

            cv.Piece(Box(x0 - 2, y0 - 2, x1 + 2, y1 + 2), frame, 2f);
            Color glass = lit ? Lamp : Glass;
            cv.Piece(Box(x0, y0, x1, y1), glass, 2f, (x, y, c) =>
            {
                if (Mathf.Abs(x - cx) < 1f || Mathf.Abs(y - cy) < 1f) return frame;
                if (lit) return Color.Lerp(c, C(1f, 0.98f, 0.84f), 1f - Mathf.Abs(y - cy) / h);
                int d = (int)(x - x0) - (int)(y - y0);
                return d > 1 && d < 4 ? C(0.94f, 0.99f, 1f) : Color.Lerp(c, C(0.30f, 0.50f, 0.62f), (y - y0) / h * 0.5f);
            }, 0.8f, lit ? 0.85f : 0.42f);

            if (curtain.HasValue)
            {
                Color k = curtain.Value;
                cv.Piece(Union((x, y) => y > y0 && y < y1 - 1 && x > x0 && x < x0 + 3.5f + (y - y0) * 0.12f,
                    (x, y) => y > y0 && y < y1 - 1 && x < x1 && x > x1 - 3.5f - (y - y0) * 0.12f), k, 1.2f, (x, y, c) => x % 2 == 0 ? Darker(c, 0.88f) : c);
                cv.Piece((x, y) => x > x0 && x < x1 && y > y0 && y < y0 + 2.5f + ((int)x % 4 < 2 ? 1 : 0), k, 1f);
            }

            cv.Piece(Box(x0 - 4, y1 + 2, x1 + 4, y1 + 5), Darker(frame, 0.9f), 1.5f);
        }

        private static void FlowerBox(VolumeCanvas cv, float cx, float top, float w, Color box, Color flower, Color flower2)
        {
            cv.Piece(Ellipse(cx, top, w / 2f, 4.5f), Leaf, 2.5f, (x, y, c) => (x + y) % 5 == 0 ? LeafDark : c);
            for (int i = 0; i * 4 < w - 4; i++)
            {
                float fx = cx - w / 2f + 3f + i * 4f;
                cv.Piece(Ellipse(fx, top - 2f + (i % 2), 1.7f, 1.6f), i % 2 == 0 ? flower : flower2, 1.2f);
            }

            cv.Piece(Box(cx - w / 2f, top + 1, cx + w / 2f, top + 6), box, 2f, (x, y, c) => x % 6 == 0 ? Darker(c, 0.82f) : c);
        }

        private static void Door(VolumeCanvas cv, float cx, float top, float bottom, float w, Color color, bool round)
        {
            float half = w / 2f;
            System.Func<float, float, bool> Shape(float grow) => round
                ? Union(Box(cx - half - grow, top + half, cx + half + grow, bottom), Ellipse(cx, top + half, half + grow, half + grow))
                : Box(cx - half - grow, top - grow, cx + half + grow, bottom);
            cv.Piece(Shape(2f), WoodDark, 2f);
            cv.Piece(Shape(0f), color, 3f, (x, y, c) => Mathf.Abs(x - cx) < 0.6f || (y - (int)top) % 9 == 0 ? Darker(c, 0.82f) : c);
            float wy = round ? top + half : top + 6f;
            cv.Piece(Ellipse(cx, wy + 1f, 3.2f, 3.2f), Brass, 1.5f);
            cv.Piece(Ellipse(cx, wy + 1f, 2f, 2f), Glass, 1f);
            cv.Piece(Ellipse(cx + half - 3f, (top + bottom) / 2f + 3f, 1.5f, 1.5f), Brass, 1.5f);
        }

        private static void FlowerPot(VolumeCanvas cv, float cx, float bottom, Color flower)
        {
            cv.Piece((x, y) => y > bottom - 9 && y < bottom && Mathf.Abs(x - cx) < 5f - (y - bottom + 9f) * 0.12f, Terracotta, 3f,
                (x, y, c) => y == (int)bottom - 7 ? Darker(c, 0.78f) : c);
            cv.Piece(Ellipse(cx, bottom - 12f, 6f, 5f), Leaf, 3f, (x, y, c) => (x + y) % 5 == 0 ? LeafDark : c);
            cv.Piece(Ellipse(cx - 2.5f, bottom - 14f, 1.7f, 1.7f), flower, 1.2f);
            cv.Piece(Ellipse(cx + 2.5f, bottom - 12f, 1.7f, 1.7f), flower, 1.2f);
            cv.Piece(Ellipse(cx, bottom - 16f, 1.7f, 1.7f), flower, 1.2f);
        }

        private static void WallLantern(VolumeCanvas cv, float cx, float top)
        {
            cv.Piece(Capsule(cx - 4f, top, cx, top, 0.8f), Iron, 0.8f);
            cv.Piece(Box(cx - 3, top + 1, cx + 3, top + 3), Iron, 1.5f);
            cv.Piece(Box(cx - 2.5f, top + 3, cx + 2.5f, top + 10), Lamp, 1.5f, (x, y, c) => x == (int)cx ? Darker(c, 0.85f) : c, 0.8f, 0.9f);
            cv.Piece(Box(cx - 3, top + 10, cx + 3, top + 12), Iron, 1.5f);
        }

        private static void Buoy(VolumeCanvas cv, float cx, float cy, float outer, float inner, Color stripe)
        {
            cv.Piece((x, y) => { float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)); return d < outer && d > inner; }, Cream, 2.5f,
                (x, y, c) => ((int)((Mathf.Atan2(y - cy, x - cx) + Mathf.PI) / (Mathf.PI / 2f))) % 2 == 0 ? stripe : c);
        }

        private static void Gull(VolumeCanvas cv, float cx, float cy)
        {
            cv.Piece(Ellipse(cx, cy, 5f, 3.4f), Cream, 2.5f);
            cv.Piece(Ellipse(cx + 3.5f, cy - 3.5f, 2.6f, 2.4f), Cream, 2f);
            cv.Piece(Capsule(cx - 5f, cy, cx + 1f, cy - 1.5f, 1.6f), C(0.62f, 0.66f, 0.72f), 1.5f);
            cv.Piece(Box(cx + 5.5f, cy - 3.5f, cx + 8.5f, cy - 2f), C(1f, 0.78f, 0.24f), 0.8f);
            cv.Piece(Union(Box(cx - 1, cy + 3, cx, cy + 6), Box(cx + 2, cy + 3, cx + 3, cy + 6)), C(1f, 0.70f, 0.30f), 0.5f);
            cv.Dot((int)cx + 4, (int)cy - 4, C(0.08f, 0.06f, 0.08f));
        }

        private static Color[,] Finish(VolumeCanvas cv)
        {
            Color[,] p = cv.Finish(C(0.15f, 0.11f, 0.08f));
            for (int x = 2; x < Size - 2; x++)
            {
                for (int y = 0; y < 6; y++)
                {
                    if (p[x, y].a < 0.01f) p[x, y] = C(0.05f, 0.15f, 0.08f, 0.3f);
                }
            }

            return p;
        }
    }
}
