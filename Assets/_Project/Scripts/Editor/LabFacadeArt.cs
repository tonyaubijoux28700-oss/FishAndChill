using System;
using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;
using static FishAndChill.Editor.CreatureShapes;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Façades du laboratoire en volume (256×144, 32 px par case, y depuis le haut) : bâtiment principal de 160 px, porte
    /// à x = 80, et aile des spécimens à droite (x 160 à 250). Même empreinte que l'ancien dessin.
    /// </summary>
    public static class LabFacadeArt
    {
        public const int Width = 256;
        public const int Height = 144;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Brass = C(0.86f, 0.68f, 0.30f);
        private static readonly Color White = C(0.95f, 0.95f, 0.92f);
        private static readonly Color Glow = C(0.55f, 1f, 0.72f);
        private static readonly Color Liquid = C(0.16f, 0.54f, 0.50f);

        /// <summary>Pied de la façade : la porte, à x = 80.</summary>
        public static readonly Vector2 Pivot = new Vector2(80f / Width, 6f / Height);

        /// <summary>Pied de la façade avec l'aile de la nurserie : toujours la porte.</summary>
        public static readonly Vector2 NurseryPivot = new Vector2((80f + NurseryWidth) / (Width + NurseryWidth), 6f / Height);

        /// <summary>
        /// Station marine en pierre et cuivre : pierre de taille gris-bleu à chaînes d'angle claires, toit de cuivre
        /// vert-de-gris à joints debout, fronton à oculus au nautile, porte cintrée à imposte en éventail entre deux
        /// lanternes, fenêtres en arc où l'on voit les étagères à bocaux, cheminée, anémomètre ; à droite, l'aile des
        /// spécimens en serre de verre et de fer blanc où luisent les tubes, sur un muret de pierre, plantes en pot.
        /// </summary>
        public static Color[,] Exterior()
        {
            var cv = new VolumeCanvas(Width, Height);
            Color stone = C(0.72f, 0.76f, 0.80f), copper = C(0.38f, 0.68f, 0.60f), quoin = C(0.88f, 0.88f, 0.85f);

            // Cheminée de pierre et anémomètre, derrière le toit.
            cv.Piece(Box(124, 18, 136, 44), stone, 2f, (x, y, c) => (y - 18) % 6 == 0 ? Darker(c, 0.75f) : c);
            cv.Piece(Box(121, 15, 139, 20), quoin, 2f);
            cv.Piece(Capsule(30f, 8f, 30f, 36f, 1f), C(0.40f, 0.42f, 0.46f), 1f);
            cv.Piece(Capsule(21f, 9f, 39f, 9f, 0.7f), C(0.40f, 0.42f, 0.46f), 0.7f);
            foreach (float ax in new[] { 21f, 39f })
            {
                cv.Piece(Ellipse(ax, 9f, 2.6f, 2.2f), White, 1.8f);
            }

            cv.Piece(Ellipse(30f, 5f, 2.2f, 2f), C(0.95f, 0.30f, 0.26f), 1.5f);

            // Murs en pierre de taille, chaînes d'angle claires, soubassement.
            cv.Piece(Box(10, 58, 150, 132), stone, 2.5f, (x, y, c) =>
            {
                int course = (y - 58) / 8;
                if ((y - 58) % 8 == 0 || (x + course % 2 * 10) % 20 == 0) return Darker(c, 0.80f);
                return (x * 7 + y * 3) % 17 == 0 ? Darker(c, 0.93f) : (x * 3 + y * 11) % 19 == 0 ? Darker(c, 1.06f) : c;
            });
            // Chaînes d'angle : blocs clairs alternativement longs et courts.
            float QuoinWidth(float y) => ((int)(y - 58f) / 10) % 2 == 0 ? 13f : 8f;
            cv.Piece((x, y) => y > 58 && y < 132 && (x > 8 && x < 8 + QuoinWidth(y) || x < 152 && x > 152 - QuoinWidth(y)),
                quoin, 2f, (x, y, c) => (y - 58) % 10 == 0 ? Darker(c, 0.8f) : c);

            cv.Piece(Box(6, 128, 154, 138), C(0.52f, 0.54f, 0.58f), 2.5f, (x, y, c) => x % 18 == 0 || y == 133 ? Darker(c, 0.75f) : c);

            // Fenêtres hautes en arc : on voit les étagères à bocaux.
            foreach (float wx in new[] { 36f, 124f })
            {
                ArchWindowWithJars(cv, wx, 84f, 120f, 11f, (int)wx);
            }

            // Porte en arc : encadrement de pierre, battants peints, imposte en éventail.
            cv.Piece(Union(Box(64, 98, 96, 134), Ellipse(80f, 98f, 16f, 14f)), quoin, 3f, (x, y, c) =>
                y < 98 && (int)(Mathf.Atan2(98f - y, x - 80f) * 7f) % 2 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Union(Box(68, 100, 92, 134), Ellipse(80f, 100f, 12f, 11f)), C(0.18f, 0.40f, 0.46f), 2.5f, (x, y, c) =>
            {
                if (y < 100) return Mathf.Abs(x - 80) < 1 || Mathf.Abs(Mathf.Atan2(100f - y, x - 80f) - Mathf.PI / 2f) % 0.6f < 0.1f ? Brass : C(0.98f, 0.88f, 0.60f);
                if (Mathf.Abs(x - 80) < 1) return Darker(c, 0.6f);
                return (y - 100) % 16 == 0 || x == 71 || x == 89 ? Darker(c, 0.78f) : c;
            });
            cv.Piece(Union(Ellipse(77f, 118f, 1.4f, 2.4f), Ellipse(83f, 118f, 1.4f, 2.4f)), Brass, 1.2f);

            // Lanternes de part et d'autre de la porte.
            foreach (float lx in new[] { 56f, 104f })
            {
                cv.Piece(Capsule(lx, 96f, lx + (lx < 80 ? 3f : -3f), 96f, 0.8f), C(0.22f, 0.24f, 0.28f), 0.8f);
                cv.Piece(Box(lx - 3, 98, lx + 3, 108), C(1f, 0.86f, 0.52f), 2f, null, 0.8f, 0.85f);
                cv.Piece(Union(Box(lx - 4, 96, lx + 4, 99), Box(lx - 3, 107, lx + 3, 110)), C(0.22f, 0.24f, 0.28f), 1f);
            }

            // Toit de cuivre vert-de-gris à joints debout.
            cv.Piece((x, y) => y > 28 && y < 62 && Mathf.Abs(x - 80f) < 62f + (y - 28f) * 16f / 34f, copper, 6f,
                (x, y, c) => x % 7 == 0 ? Darker(c, 0.74f) : x % 7 == 1 ? Darker(c, 1.15f) : y > 57 ? Darker(c, 0.82f) : (x * 13 + y * 7) % 23 == 0 ? Darker(c, 1.08f) : c);

            // Fronton de pierre au-dessus de la porte, oculus au nautile, épi de laiton.
            cv.Piece((x, y) => y > 12 && y < 64 && Mathf.Abs(x - 80f) < (y - 12f) * 0.68f + 4f, copper, 4f);
            cv.Piece((x, y) => y > 18 && y < 64 && Mathf.Abs(x - 80f) < (y - 18f) * 0.64f, quoin, 3f, (x, y, c) => y > 60 ? Darker(c, 0.85f) : c);
            cv.Piece(Ellipse(80f, 46f, 11f, 11f), Brass, 3f);
            cv.Piece(Ellipse(80f, 46f, 8f, 8f), C(0.24f, 0.46f, 0.62f), 4f);
            Nautilus(cv, 80f, 46f, 6f);
            cv.Piece(Capsule(80f, 2f, 80f, 14f, 1f), Brass, 1f);
            cv.Piece(Ellipse(80f, 4f, 2.4f, 2.4f), Brass, 2f);

            // ---------- Aile des spécimens : serre de fer blanc et de verre ----------
            const float w0 = 160f, w1 = 250f, wc = (w0 + w1) / 2f;
            cv.Piece(Box(148, 78, 164, 132), stone, 2f, (x, y, c) => (y - 78) % 8 == 0 ? Darker(c, 0.8f) : c);   // passage couvert
            cv.Piece(Box(147, 74, 165, 80), copper, 2f);

            // Toit en berceau de verre, nervures blanches, épi.
            cv.Piece((x, y) => y < 68 && Ellipse(wc, 68f, (w1 - w0) / 2f, 30f)(x, y), C(0.56f, 0.82f, 0.80f), 10f, (x, y, c) =>
            {
                float u = (x - wc) / ((w1 - w0) / 2f);
                float meridian = Mathf.Asin(Mathf.Clamp(u, -1f, 1f)) / Mathf.PI * 7f;
                if (Mathf.Abs(meridian - Mathf.Round(meridian)) < 0.09f || (68 - y) % 12 == 0) return White;
                float glow = Mathf.Repeat((x - w0) / 15f, 1f);
                return glow > 0.35f && glow < 0.6f && y > 52 ? Color.Lerp(c, Glow, 0.45f) : (x - y) % 23 == 0 ? Color.Lerp(c, Color.white, 0.5f) : c;
            });
            cv.Piece(Capsule(wc, 30f, wc, 40f, 1.2f), White, 1f);
            cv.Piece(Ellipse(wc, 29f, 2.2f, 2.2f), Brass, 1.8f);

            // Parois vitrées à montants blancs, tubes lumineux derrière.
            cv.Piece(Box(w0 + 2, 66, w1 - 2, 116), C(0.50f, 0.74f, 0.74f), 2f, (x, y, c) =>
            {
                int local = x - (int)w0 - 2;
                if (local % 15 == 0 || y == 67 || y == 90) return White;
                float tubeX = (int)w0 + 2 + (local / 15) * 15 + 7.5f;
                if (Mathf.Abs(x - tubeX) < 3.5f && y > 72 && y < 112)
                {
                    bool creature = Mathf.Abs(x - tubeX) < 2f && Mathf.Abs(y - (90 + (local / 15) % 3 * 4)) < 4;
                    return creature ? C(0.10f, 0.22f, 0.20f) : Color.Lerp(Liquid, Glow, (112 - y) / 50f);
                }

                return (x + y) % 19 < 2 ? Color.Lerp(c, Color.white, 0.35f) : c;
            });
            cv.Piece(Box(w0 - 1, 64, w1 + 1, 69), White, 1.5f);

            // Muret de pierre sous la serre, plantes en pot.
            cv.Piece(Box(w0 - 2, 114, w1 + 2, 138), stone, 2.5f, (x, y, c) => (y - 114) % 8 == 0 || (x + ((y - 114) / 8) % 2 * 9) % 18 == 0 ? Darker(c, 0.8f) : c);
            foreach (float px in new[] { 176f, 234f })
            {
                cv.Piece(Box(px - 6, 126, px + 6, 138), C(0.76f, 0.44f, 0.30f), 2.5f, (x, y, c) => y < 129 ? Darker(c, 1.1f) : c);
                cv.Piece(Union(Ellipse(px - 3f, 121f, 4f, 5f), Ellipse(px + 3f, 120f, 4f, 6f), Ellipse(px, 117f, 3.5f, 5f)), C(0.30f, 0.60f, 0.32f), 3f);
            }

            return Finish(cv, C(0.12f, 0.14f, 0.20f));
        }

        // ---------- Aile de la nurserie, à gauche ----------

        /// <summary>Largeur ajoutée à gauche du bâtiment principal.</summary>
        public const int NurseryWidth = 96;

        /// <summary>
        /// Aile de la nurserie préhistorique : même pierre et même cuivre que la station, toit arrondi à lucarne portant une
        /// ammonite, grande baie en arc où l'on voit un bassin chauffé et un petit qui nage, tuyau de cuivre qui fume.
        /// </summary>
        public static Color[,] NurseryWing()
        {
            var cv = new VolumeCanvas(NurseryWidth + 14, Height);
            Color stone = C(0.72f, 0.76f, 0.80f), copper = C(0.38f, 0.68f, 0.60f), quoin = C(0.88f, 0.88f, 0.85f), pipe = C(0.78f, 0.46f, 0.27f);

            // Passage couvert vers le bâtiment principal.
            cv.Piece(Box(82, 80, 110, 134), stone, 2f, (x, y, c) => (y - 80) % 8 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(82, 75, 110, 82), copper, 2f);

            // Cheminée de cuivre de l'eau chaude, et sa vapeur.
            cv.Piece(Box(15, 26, 22, 62), pipe, 3f, (x, y, c) => y % 14 < 2 ? Darker(c, 0.7f) : c);
            cv.Piece(Union(Box(12, 22, 25, 27), Ellipse(18.5f, 22f, 6.5f, 2.5f)), Darker(pipe, 0.85f), 2f);
            cv.Piece(Union(Ellipse(19f, 15f, 4f, 3.4f), Ellipse(24f, 10f, 4.6f, 3.8f), Ellipse(30f, 6f, 3.4f, 2.8f)), C(0.93f, 0.95f, 0.96f), 3f);

            // Murs de pierre de taille, chaînes d'angle, soubassement.
            cv.Piece(Box(6, 64, 88, 132), stone, 2.5f, (x, y, c) =>
            {
                int course = (y - 64) / 8;
                if ((y - 64) % 8 == 0 || (x + course % 2 * 10) % 20 == 0) return Darker(c, 0.80f);
                return (x * 7 + y * 3) % 17 == 0 ? Darker(c, 0.93f) : c;
            });
            float Corner(float y) => ((int)(y - 64f) / 10) % 2 == 0 ? 11f : 7f;
            cv.Piece((x, y) => y > 64 && y < 132 && (x > 4 && x < 4 + Corner(y) || x < 90 && x > 90 - Corner(y)), quoin, 2f, (x, y, c) => (y - 64) % 10 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(2, 128, 92, 138), C(0.52f, 0.54f, 0.58f), 2.5f, (x, y, c) => x % 18 == 0 || y == 133 ? Darker(c, 0.75f) : c);

            // Grande baie en arc : l'eau chaude, la lampe rouge, un petit qui passe, des algues.
            const float cx = 47f;
            cv.Piece(Union(Box(cx - 29, 88, cx + 29, 124), Ellipse(cx, 88f, 29f, 17f)), quoin, 3f,
                (x, y, c) => y < 88 && (int)(Mathf.Atan2(88f - y, x - cx) * 7f) % 2 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece(Union(Box(cx - 25, 88, cx + 25, 121), Ellipse(cx, 88f, 25f, 13.5f)), C(0.34f, 0.74f, 0.78f), 2f, (x, y, c) =>
            {
                Color water = Color.Lerp(c, C(0.10f, 0.36f, 0.50f), Mathf.Round((y - 76f) / 45f * 6f) / 6f);
                if (Mathf.Abs(x - cx) < 6f + (y - 82f) * 0.5f) water = Color.Lerp(water, C(1f, 0.80f, 0.42f), 0.34f * (1f - (y - 78f) / 46f));
                return y > 115 + Mathf.Sin(x * 0.3f) ? C(0.90f, 0.79f, 0.56f) : water;
            });
            cv.Piece(Poly(new Vector2(cx - 12, 82), new Vector2(cx - 7, 76), new Vector2(cx + 7, 76), new Vector2(cx + 12, 82)), C(0.72f, 0.26f, 0.18f), 2f);
            cv.Piece(Box(cx - 10, 81, cx + 10, 84), C(1f, 0.95f, 0.72f), 1f, null, 1f, 1f);
            foreach (Vector3 weed in new[] { new Vector3(27, 92, 1), new Vector3(31, 101, -1), new Vector3(66, 96, 1) })
            {
                cv.Piece(Tube(Curve(new Vector2(weed.x, 117), new Vector2(weed.x + weed.z * 4f, 108), new Vector2(weed.x, weed.y), 14), 1.8f, 0.8f), C(0.26f, 0.56f, 0.34f), 1.5f);
            }

            Color baby = C(0.18f, 0.26f, 0.32f);
            cv.Piece(Union(Ellipse(48f, 101f, 9f, 3.6f), Tube(Curve(new Vector2(41, 101), new Vector2(35, 104), new Vector2(32, 99), 12), 2.6f, 0.8f),
                Ellipse(57f, 99.5f, 4f, 2.6f), Capsule(58f, 99f, 64f, 98.5f, 1.2f), Capsule(51f, 103f, 47f, 108f, 1.2f), Capsule(43f, 103f, 40f, 107f, 1f)), baby, 2.5f);
            cv.Dot(57, 98, C(1f, 0.84f, 0.36f));
            foreach (float mx in new[] { cx - 25.5f, cx + 24.5f }) cv.Piece(Box(mx, 88, mx + 1.5f, 121), Brass, 1f);
            cv.Piece(Box(cx - 31, 121, cx + 31, 126), quoin, 1.5f);

            // Toit de cuivre arrondi à joints debout.
            cv.Piece((x, y) => y > 32 && y < 68 && Mathf.Abs(x - cx) < 47f * Mathf.Sqrt(Mathf.Clamp01(1f - (68f - y) * (68f - y) / 1500f)), copper, 6f,
                (x, y, c) => x % 7 == 0 ? Darker(c, 0.74f) : x % 7 == 1 ? Darker(c, 1.15f) : y > 63 ? Darker(c, 0.82f) : (x * 13 + y * 7) % 23 == 0 ? Darker(c, 1.08f) : c);

            // Lucarne ronde : l'ammonite, emblème de la nurserie.
            cv.Piece(Union(Ellipse(cx, 49f, 15f, 14f), Box(cx - 15, 49, cx + 15, 64)), quoin, 3f);
            cv.Piece(Ellipse(cx, 49f, 11.5f, 11.5f), Brass, 3f);
            cv.Piece(Ellipse(cx, 49f, 9f, 9f), C(0.20f, 0.34f, 0.44f), 2f);
            cv.Piece(Ellipse(cx, 49f, 7.6f, 7.6f), C(0.94f, 0.74f, 0.42f), 3f, (x, y, c) =>
            {
                float dx = x + 0.5f - cx, dy = y + 0.5f - 49f, r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx);
                if (Mathf.Repeat(r - a * 0.56f, 3.5f) < 1.1f) return C(0.46f, 0.26f, 0.16f);
                return Mathf.Repeat(a * 2.6f, 1f) < 0.3f ? Darker(c, 0.82f) : c;
            });
            cv.Piece(Capsule(cx, 26f, cx, 34f, 1f), Brass, 1f);
            cv.Piece(Ellipse(cx, 26f, 2.2f, 2.2f), Brass, 1.8f);

            // Au pied du mur : caisse de poissons frais et seau.
            cv.Piece(Box(12, 125, 30, 138), C(0.60f, 0.41f, 0.24f), 2f, (x, y, c) => y == 129 || y == 134 ? Darker(c, 0.66f) : c);
            foreach (float fx in new[] { 15f, 20f, 25f }) cv.Piece(Capsule(fx, 124.5f, fx + 3.5f, 123.5f, 1.6f), C(0.56f, 0.74f, 0.86f), 1.5f);
            cv.Piece(Poly(new Vector2(70, 126), new Vector2(82, 126), new Vector2(80, 138), new Vector2(72, 138)), C(0.66f, 0.72f, 0.76f), 3f, (x, y, c) => y == 129 ? Darker(c, 0.74f) : c);

            Color[,] p = cv.Finish(C(0.12f, 0.14f, 0.20f));
            for (int x = 2; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < 6; y++)
                {
                    if (p[x, y].a < 0.01f) p[x, y] = C(0.05f, 0.15f, 0.08f, 0.3f);
                }
            }

            return p;
        }

        /// <summary>La station entière avec l'aile de la nurserie : la porte passe à x = 80 + <see cref="NurseryWidth"/>.</summary>
        public static Color[,] ExteriorWithNursery()
        {
            Color[,] wing = NurseryWing(), main = Exterior();
            var result = new Color[NurseryWidth + Width, Height];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < wing.GetLength(0); x++) result[x, y] = wing[x, y];
                for (int x = 0; x < Width; x++)
                {
                    if (main[x, y].a > 0.5f || result[x + NurseryWidth, y].a < 0.05f) result[x + NurseryWidth, y] = main[x, y];
                }
            }

            return result;
        }

        // ======================================================================
        // Pièces communes
        // ======================================================================

        private static void ArchWindowWithJars(VolumeCanvas cv, float cx, float top, float bottom, float half, int seed)
        {
            cv.Piece(Union(Box(cx - half - 3, top, cx + half + 3, bottom + 2), Ellipse(cx, top, half + 3f, half + 3f)), C(0.88f, 0.88f, 0.85f), 2f);
            Color[] jars = { C(0.95f, 0.70f, 0.30f), C(0.55f, 0.85f, 0.70f), C(0.85f, 0.50f, 0.60f), C(0.60f, 0.70f, 0.95f) };
            cv.Piece(Union(Box(cx - half, top, cx + half, bottom), Ellipse(cx, top, half, half)), C(0.30f, 0.50f, 0.58f), 3f, (x, y, c) =>
            {
                if (Mathf.Abs(x - cx) < 1f || Mathf.Abs(y - (top + 6)) < 1f) return White;
                if (y == (int)(top + 16) || y == (int)(top + 28)) return C(0.42f, 0.28f, 0.18f);   // étagères
                if ((y == (int)(top + 14) || y == (int)(top + 13) || y == (int)(top + 26) || y == (int)(top + 25)) && x % 4 != 0)
                {
                    return jars[(x / 4 + seed) % jars.Length];
                }

                int d = (x - (int)cx) + ((int)bottom - y) / 2;
                return d > -6 && d < -3 ? Color.Lerp(c, Color.white, 0.45f) : Color.Lerp(c, Darker(c, 0.75f), (y - top) / (bottom - top));
            });
            cv.Piece(Box(cx - half - 4, bottom, cx + half + 4, bottom + 4), C(0.88f, 0.88f, 0.85f), 1.5f);
        }

        private static void Nautilus(VolumeCanvas cv, float cx, float cy, float r)
        {
            cv.Piece(Ellipse(cx, cy, r, r), C(0.96f, 0.90f, 0.78f), 3f, (x, y, c) =>
            {
                float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                float a = Mathf.Atan2(dy, dx), d = Mathf.Sqrt(dx * dx + dy * dy);
                float turn = Mathf.Repeat(d / r * 2f - a / (Mathf.PI * 2f), 1f);
                if (turn < 0.16f) return C(0.42f, 0.28f, 0.20f);           // spirale
                return Mathf.Repeat(a * 3f / Mathf.PI, 1f) < 0.3f && d > r * 0.45f ? C(0.80f, 0.48f, 0.30f) : c;   // stries
            });
        }

        private static Color[,] Finish(VolumeCanvas cv, Color outline)
        {
            Color[,] p = cv.Finish(outline);

            // Ombre au sol et paillasson bleu sous la porte (y depuis le bas).
            for (int x = 2; x < Width - 2; x++)
            {
                for (int y = 0; y < 6; y++)
                {
                    if (p[x, y].a < 0.01f) p[x, y] = C(0.05f, 0.15f, 0.08f, 0.3f);
                }
            }

            for (int x = 64; x <= 96; x++)
            {
                for (int y = 0; y <= 4; y++)
                {
                    p[x, y] = y == 0 || y == 4 ? C(0.14f, 0.28f, 0.46f) : (x + y) % 3 == 0 ? C(0.40f, 0.66f, 0.86f) : C(0.22f, 0.44f, 0.68f);
                }
            }

            return p;
        }
    }
}
