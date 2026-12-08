using System;
using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Façades de l'île dans le style en volume (<see cref="VolumeCanvas"/>, 32 px par case, y depuis le HAUT pendant le
    /// dessin) : maison du joueur 160×160 (5 × 5 cases), phare 64×192 (2 × 6 cases), tour de l'aquarium 384×640
    /// (12 × 20 cases). Mêmes empreintes et mêmes pieds que les anciens dessins à 16 px.
    /// </summary>
    public static class VolumeTownArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color White = C(0.97f, 0.96f, 0.92f);
        private static readonly Color Wood = C(0.46f, 0.30f, 0.18f);
        private static readonly Color Glass = C(0.62f, 0.84f, 0.94f);
        private static readonly Color Stone = C(0.64f, 0.62f, 0.58f);
        private static readonly Color BuoyRed = C(0.88f, 0.28f, 0.24f);
        private static readonly Color GroundShadow = C(0.05f, 0.15f, 0.08f, 0.3f);

        // ======================================================================
        // Maison du joueur
        // ======================================================================

        public const int HouseWidth = 160;
        public const int HouseHeight = 160;

        /// <summary>Pied de la porte, au même endroit que l'ancien dessin (3 px sur 80).</summary>
        public static readonly Vector2 HousePivot = new Vector2(0.5f, 6f / HouseHeight);

        /// <summary>
        /// Maison du pêcheur : murs crème à colombages, toit de tuiles rondes, cheminée de briques, volets bleus,
        /// jardinières fleuries, soubassement de pierres ; et la vie du pêcheur : girouette en poisson, filet à flotteurs
        /// sous l'avant-toit, boîte aux lettres, bouée, casier à homard et rames contre le mur.
        /// </summary>
        public static Color[,] PlayerHouse()
        {
            var cv = new VolumeCanvas(HouseWidth, HouseHeight);
            Color wall = C(0.95f, 0.91f, 0.82f), beam = C(0.48f, 0.32f, 0.20f), roof = C(0.82f, 0.32f, 0.24f);
            Color shutter = C(0.26f, 0.48f, 0.72f), door = C(0.64f, 0.42f, 0.24f), brick = C(0.70f, 0.36f, 0.28f);

            // Cheminée, derrière le toit.
            cv.Piece(Box(108, 6, 124, 50), brick, 2f, (x, y, c) => y % 5 == 0 || (x + (y / 5) % 2 * 4) % 8 == 0 ? Darker(c, 0.75f) : c);
            cv.Piece(Box(105, 3, 127, 10), Stone, 2f);

            // Murs enduits, poteaux d'angle et écharpes des colombages.
            cv.Piece(Box(14, 80, 146, 146), wall, 2.5f,
                (x, y, c) => (x * 7 + y * 13) % 23 == 0 ? Darker(c, 0.93f) : (x * 3 + y * 5) % 31 == 0 ? Darker(c, 1.05f) : c);
            cv.Piece(Union(Box(11, 78, 19, 148), Box(141, 78, 149, 148)), beam, 2f, (x, y, c) => (x + y * 3) % 11 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Capsule(21f, 128f, 30f, 92f, 1.8f), Capsule(139f, 128f, 130f, 92f, 1.8f)), beam, 1.6f);

            // Soubassement de pierres.
            cv.Piece(Box(9, 140, 151, 154), Stone, 2.5f,
                (x, y, c) => (y - 140) % 7 == 0 || (x + ((y - 140) / 7) * 6) % 13 == 0 ? Darker(c, 0.72f) : (x * 3 + y) % 7 == 0 ? Darker(c, 1.08f) : c);

            // Fenêtres à volets et jardinières fleuries.
            foreach (int left in new[] { 28, 104 })
            {
                foreach (int sx in new[] { left - 9, left + 29 })
                {
                    cv.Piece(Box(sx, 92, sx + 8, 124), shutter, 1.5f, (x, y, c) => (y - 92) % 4 == 0 ? Darker(c, 0.72f) : c);
                }

                Window(cv, left, 90, 30, 34);
                cv.Piece(Box(left - 3, 124, left + 31, 132), Wood, 2f, (x, y, c) => y == 127 ? Darker(c, 0.8f) : c);
                cv.Piece((x, y) => y > 119 && y < 125.5f && x > left - 2 && x < left + 30 && (x * 3 + (int)y) % 5 != 0, C(0.32f, 0.60f, 0.28f), 1.5f);
                Color[] flowers = { C(0.94f, 0.30f, 0.36f), C(1f, 0.82f, 0.30f), C(0.96f, 0.58f, 0.78f) };
                for (int i = 0; i < 6; i++)
                {
                    cv.Piece(Ellipse(left + 2f + i * 5f, 120f + (i % 2), 1.9f, 1.9f), flowers[(i + left) % 3], 1.5f);
                }
            }

            // Porte à hublot, seuil de pierre.
            cv.Piece(Box(64, 90, 96, 148), Wood, 2f);
            cv.Piece(Box(68, 94, 92, 148), door, 2.5f, (x, y, c) => (x - 68) % 6 == 0 ? Darker(c, 0.78f) : c);
            cv.Piece(Union(Ellipse(80f, 106f, 7f, 6f), Box(73, 106, 87, 110)), Glass, 2.5f, (x, y, c) => x == 80 ? White : c);
            cv.Piece(Ellipse(88f, 124f, 1.6f, 1.6f), C(1f, 0.82f, 0.36f), 1.2f);
            cv.Piece(Box(60, 146, 100, 153), C(0.78f, 0.76f, 0.70f), 2f, (x, y, c) => (x - 60) % 10 == 0 ? Darker(c, 0.8f) : c);

            // Toit : versant avant en trapèze, tuiles rondes en quinconce, bord festonné, faîtage.
            cv.Piece((x, y) => y > 22 && y < 84 + ((((int)x) % 10) < 5 ? 2 : 0) && Mathf.Abs(x - 80f) < 52f + (y - 22f) * 28f / 62f, roof, 8f,
                (x, y, c) =>
                {
                    int row = (y - 22) / 8, local = (y - 22) % 8;
                    float curve = Mathf.Abs(((x + row % 2 * 5) % 10) / 10f - 0.5f) * 2f;   // bord de la tuile ronde
                    return local >= 6 ? Darker(c, 0.66f) : curve > 0.8f ? Darker(c, 0.80f) : curve < 0.3f && local < 4 ? Darker(c, 1.12f) : c;
                });
            cv.Piece(Capsule(30f, 22f, 130f, 22f, 4f), Darker(roof, 0.86f), 3f, (x, y, c) => x % 9 == 0 ? Darker(c, 0.75f) : c);

            // Girouette en poisson sur le faîtage.
            cv.Piece(Capsule(52f, 4f, 52f, 20f, 0.8f), C(0.30f, 0.30f, 0.32f), 0.8f);
            FishShape(cv, 52f, 7f, 7f, 3.2f, -1, C(0.95f, 0.74f, 0.30f));

            // Filet à flotteurs tendu sous l'avant-toit, au-dessus des deux fenêtres.
            var rope = new List<Func<float, float, bool>>();
            foreach ((float a, float b) in new[] { (18f, 62f), (98f, 142f) })
            {
                float aa = a, bb = b;
                float Sag(float x, float depth) => 88f + Mathf.Sin((x - aa) / (bb - aa) * Mathf.PI) * depth;
                for (int i = 0; i < 10; i++)
                {
                    float x0 = Mathf.Lerp(a, b, i / 10f), x1 = Mathf.Lerp(a, b, (i + 1) / 10f);
                    rope.Add(Capsule(x0, Sag(x0, 6f), x1, Sag(x1, 6f), 0.7f));
                }

                cv.Piece((x, y) => x > aa + 3 && x < bb - 3 && y > Sag(x, 6f) && y < Sag(x, 11f) + 1f && ((int)(x + y) % 4 == 0 || (int)(x - y + 200) % 4 == 0),
                    C(0.80f, 0.74f, 0.58f), 0.6f, null, 0.5f);
                for (int k = 0; k < 3; k++)
                {
                    float fx = Mathf.Lerp(a, b, 0.2f + k * 0.3f);
                    cv.Piece(Ellipse(fx, Sag(fx, 6f) + 1f, 3f, 3f), k == 1 ? C(0.96f, 0.56f, 0.20f) : White, 2.5f);
                }
            }

            cv.Piece(Union(rope.ToArray()), C(0.62f, 0.52f, 0.36f), 0.7f);

            // Casier à homard, rames, bouée, boîte aux lettres.
            cv.Piece(Box(1, 136, 22, 156), C(0.62f, 0.46f, 0.28f), 2.5f,
                (x, y, c) => (x - 1) % 5 == 0 || (y - 136) % 5 == 0 ? Darker(c, 0.62f) : (x + y) % 2 == 0 ? C(0.22f, 0.18f, 0.14f) : c);
            cv.Piece(Union(Capsule(150f, 104f, 156f, 152f, 1.3f), Capsule(155f, 102f, 158f, 152f, 1.3f)), C(0.74f, 0.56f, 0.34f), 1.2f);
            cv.Piece(Union(Ellipse(151f, 106f, 2.6f, 7f), Ellipse(156f, 104f, 2.4f, 7f)), C(0.30f, 0.56f, 0.66f), 2f);
            Buoy(cv, 102f, 134f, 5.8f, 2.4f);
            cv.Piece(Box(57, 132, 60, 152), Wood, 1f);
            cv.Piece(Union(Box(52, 124, 65, 133), Ellipse(58.5f, 124f, 6.5f, 3f)), C(0.30f, 0.52f, 0.78f), 2.5f);
            cv.Piece(Box(63, 120, 65, 126), C(0.90f, 0.26f, 0.22f), 1f);

            Color[,] p = cv.Finish(C(0.14f, 0.09f, 0.07f));
            ShadowBand(p, 4, 7);
            return p;
        }

        // ======================================================================
        // Phare
        // ======================================================================

        public const int LighthouseWidth = 64;
        public const int LighthouseHeight = 192;

        /// <summary>Pied du phare (8 px sur 192, comme 4 px sur 96 avant).</summary>
        public static readonly Vector2 LighthousePivot = new Vector2(0.5f, 8f / LighthouseHeight);

        private const float LanternCenterY = 38f;

        /// <summary>Centre de la lanterne, en unités au-dessus du pivot.</summary>
        public static readonly Vector2 LanternOffset = new Vector2(0f, (LighthouseHeight - 8f - LanternCenterY) / PixelsPerUnit);

        /// <summary>
        /// Phare : socle de rochers moussus, tour ronde rayée rouge et blanc qui s'affine, porte en arc, hublots,
        /// bouée au mur, galerie à balustrade où se pose une mouette, lanterne vitrée allumée, dôme rouge et sa pointe.
        /// </summary>
        public static Color[,] Lighthouse()
        {
            var cv = new VolumeCanvas(LighthouseWidth, LighthouseHeight);
            Color red = C(0.86f, 0.22f, 0.22f), dark = C(0.22f, 0.24f, 0.28f);

            // Tour : un cylindre qui s'affine, rayé.
            const float baseY = 168f, topY = 62f;
            cv.Piece((x, y) => y > topY && y < baseY && Mathf.Abs(x - 32f) < Mathf.Lerp(13f, 20f, (y - topY) / (baseY - topY)), White, 12f,
                (x, y, c) => ((int)(baseY - y) / 18) % 2 == 0 ? red : (x * 5 + y * 3) % 29 == 0 ? Darker(c, 0.92f) : c);

            // Porte en arc et hublots.
            cv.Piece(Union(Box(24, 146, 40, 170), Ellipse(32f, 146f, 8f, 7f)), C(0.36f, 0.24f, 0.16f), 2f);
            cv.Piece(Union(Box(27, 148, 37, 170), Ellipse(32f, 148f, 5f, 5f)), C(0.56f, 0.36f, 0.22f), 2f, (x, y, c) => x == 32 ? Darker(c, 0.75f) : c);
            foreach (float wy in new[] { 118f, 86f })
            {
                cv.Piece(Ellipse(32f, wy, 4.5f, 5.5f), C(0.30f, 0.30f, 0.34f), 2f);
                cv.Piece(Ellipse(32f, wy, 3f, 4f), C(0.24f, 0.42f, 0.62f), 2f, (x, y, c) => x == 31 && y < wy ? Glass : c);
            }

            Buoy(cv, 46f, 140f, 5f, 2.1f);

            // Rochers au pied, moussus.
            foreach ((float cx, float cy, float rx, float ry) in new[] { (14f, 176f, 14f, 10f), (50f, 177f, 14f, 9f), (32f, 180f, 18f, 8f), (5f, 182f, 6f, 5f) })
            {
                cv.Piece(Ellipse(cx, cy, rx, ry), Stone, 5f,
                    (x, y, c) => (x * 3 + y * 7) % 13 == 0 ? Darker(c, 0.72f) : (x * 5 + y) % 11 == 0 ? Darker(c, 1.1f) : c);
            }

            cv.Piece((x, y) => Union(Ellipse(12f, 168f, 7f, 2.4f), Ellipse(52f, 169.5f, 6f, 2f))(x, y) && (int)(x * 1.7f) % 3 != 0, C(0.40f, 0.62f, 0.30f), 1.5f);

            // Galerie : plateau, balustrade.
            cv.Piece(Box(4, 59, 60, 64), dark, 2f);

            // Lanterne vitrée allumée, montants.
            cv.Piece(Box(17, 20, 47, 58), C(1f, 0.92f, 0.58f), 4f,
                (x, y, c) => (x - 17) % 10 == 0 ? dark : Color.Lerp(c, C(1f, 0.99f, 0.85f), 1f - Mathf.Abs(y - LanternCenterY) / 18f), 0.8f, 0.85f);
            cv.Piece(Box(15, 54, 49, 59), dark, 1.5f);

            // Balustrade devant la lanterne.
            var rails = new List<Func<float, float, bool>> { Box(4, 44, 60, 47) };
            for (int x = 7; x <= 57; x += 10)
            {
                rails.Add(Box(x - 0.8f, 44, x + 0.8f, 59));
            }

            cv.Piece(Union(rails.ToArray()), C(0.34f, 0.38f, 0.44f), 1f, null, 0.5f);

            // Mouette posée sur la rambarde.
            cv.Piece(Ellipse(52f, 40f, 5f, 3.4f), White, 2.5f);
            cv.Piece(Ellipse(55.5f, 36.5f, 2.6f, 2.4f), White, 2f);
            cv.Piece(Capsule(47f, 40f, 53f, 38.5f, 1.6f), C(0.62f, 0.66f, 0.72f), 1.5f);
            cv.Piece(Box(57.5f, 36.5f, 60.5f, 38f), C(1f, 0.78f, 0.24f), 0.8f);
            cv.Dot(56, 36, C(0.1f, 0.08f, 0.08f));

            // Dôme rouge, pointe et boule.
            cv.Piece((x, y) => y < 22f && Ellipse(32f, 22f, 18f, 14f)(x, y), red, 8f);
            cv.Piece(Box(12, 20, 52, 24), Darker(red, 0.8f), 1.5f);
            cv.Piece(Capsule(32f, 2f, 32f, 9f, 1.1f), dark, 1f);
            cv.Piece(Ellipse(32f, 3f, 2f, 2f), C(0.95f, 0.78f, 0.32f), 1.5f);

            Color[,] p = cv.Finish(C(0.12f, 0.08f, 0.09f));
            AddGroundShadow(p, 32f, 5f, 30f, 4f);
            return p;
        }

        // ======================================================================
        // Tour de l'aquarium
        // ======================================================================

        public const int AquariumWidth = 384;
        public const int AquariumHeight = 640;

        /// <summary>Pied du perron, au milieu de la façade (la porte) : 4 px sur 640, comme 2 sur 320 avant.</summary>
        public static readonly Vector2 AquariumPivot = new Vector2(0.5f, 4f / AquariumHeight);

        private static readonly Color Plaster = C(0.95f, 0.93f, 0.87f);
        private static readonly Color Ashlar = C(0.84f, 0.82f, 0.77f);
        private static readonly Color Teal = C(0.18f, 0.56f, 0.62f);
        private static readonly Color TealDark = C(0.12f, 0.42f, 0.48f);
        private static readonly Color Brass = C(0.86f, 0.68f, 0.30f);
        private static readonly Color WaterTop = C(0.46f, 0.82f, 0.88f);
        private static readonly Color WaterDeep = C(0.10f, 0.34f, 0.54f);
        private static readonly Color Sand = C(0.92f, 0.82f, 0.58f);

        /// <summary>
        /// La tour des bassins : pavillon d'entrée à colonnes, ailes à vitrines en arc (eau, algues, poissons), toits de
        /// tuiles turquoise ; derrière, une tour enduite d'un seul tenant, sans étages visibles : de chaque côté de la gaine
        /// vitrée de l'ascenseur, une grande baie cintrée monte du pied jusqu'au dôme comme une colonne d'eau (algues,
        /// poissons, raie, bulles) ; une seule corniche, sous le dôme de verre à nervures, sa lanterne et sa girouette.
        /// </summary>
        public static Color[,] AquariumTower()
        {
            var cv = new VolumeCanvas(AquariumWidth, AquariumHeight);
            const float cx = 192f;
            const int towerLeft = 80, towerRight = 304, towerTop = 148, towerBottom = 530;

            AquariumDome(cv, cx, towerTop + 2);

            // Corps de la tour enduit, à larges cannelures ; une corniche de carreaux et de laiton sous le dôme.
            cv.Piece(Box(towerLeft, towerTop - 2, towerRight, towerBottom), Plaster, 10f,
                (x, y, c) => (x - towerLeft) % 28 == 0 ? Color.Lerp(c, Ashlar, 0.5f) : (x * 7 + y * 3) % 29 == 0 ? Darker(c, 0.95f) : c);
            cv.Piece(Box(towerLeft - 6, towerTop - 1, towerRight + 6, towerTop + 12), Teal, 2.5f,
                (x, y, c) => y < towerTop + 3 ? Brass : ((x / 8) + (y - towerTop) / 4) % 2 == 0 ? c : TealDark);

            // Deux colonnes d'eau, du pied jusqu'au dôme.
            WaterColumn(cv, 96, towerTop + 40, 168, towerBottom - 8, 3);
            WaterColumn(cv, 216, towerTop + 40, 288, towerBottom - 8, 7);

            // Pilastres d'angle.
            foreach (int px in new[] { towerLeft - 2, towerRight - 10 })
            {
                cv.Piece(Box(px, towerTop + 12, px + 12, towerBottom), Ashlar, 3f, (x, y, c) => (x - px) % 4 == 0 ? Darker(c, 0.9f) : c);
            }

            // Gaine vitrée de l'ascenseur et sa cabine éclairée.
            ElevatorShaft(cv, cx, towerTop + 12, towerBottom, towerTop + 150);

            AquariumEntrance(cv);

            Color[,] p = cv.Finish(C(0.07f, 0.10f, 0.14f));
            ShadowBand(p, 4, 5);
            return p;
        }

        /// <summary>Gaine vitrée de l'ascenseur (montants de laiton, eau, reflets) et sa cabine éclairée.</summary>
        private static void ElevatorShaft(VolumeCanvas cv, float cx, int top, int bottom, int cabin)
        {
            cv.Piece(Box(cx - 18, top, cx + 18, bottom), WaterDeep, 3f, (x, y, c) =>
            {
                if (x == (int)cx - 18 + 1 || x == (int)cx + 18 - 1) return Brass;
                if ((x - (int)cx + 18) % 12 == 0) return C(0.62f, 0.45f, 0.16f);
                Color water = Color.Lerp(WaterDeep, WaterTop, Mathf.InverseLerp(bottom, top, y) * 0.6f + 0.2f);
                return (x + y) % 41 < 3 ? Color.Lerp(water, Color.white, 0.4f) : water;
            });
            cv.Piece(Box(cx - 14, cabin, cx + 14, cabin + 38), Brass, 3f);
            cv.Piece(Box(cx - 9, cabin + 8, cx + 9, cabin + 26), C(1f, 0.92f, 0.62f), 2f, null, 0.8f, 0.85f);
        }

        /// <summary>Haute baie cintrée pleine d'eau : dégradé doux, algues, poissons, raie, bulles ; montants verticaux de laiton.</summary>
        private static void WaterColumn(VolumeCanvas cv, int x0, int top, int x1, int bottom, int seed)
        {
            float mid = (x0 + x1) / 2f, half = (x1 - x0) / 2f;
            Color waterTop = C(0.52f, 0.86f, 0.90f), waterDeep = C(0.08f, 0.30f, 0.50f);
            cv.Piece(Union(Box(x0 - 4, top + half, x1 + 4, bottom + 4), Ellipse(mid, top + half, half + 4f, half + 4f)), Brass, 3f);
            cv.Piece(Union(Box(x0, top + half, x1, bottom), Ellipse(mid, top + half, half, half)), waterDeep, 4f, (x, y, c) =>
            {
                float v = Mathf.InverseLerp(top, bottom, y);
                Color water = Color.Lerp(waterTop, waterDeep, Mathf.Round(v * 16f) / 16f);
                if (Mathf.Abs(x - mid) < 1f || Mathf.Abs(x - (mid - half * 0.5f)) < 0.6f || Mathf.Abs(x - (mid + half * 0.5f)) < 0.6f) return Brass;
                if (y > bottom - 8 + Mathf.Sin(x * 0.4f) * 2f) return (x * 3 + y) % 5 == 0 ? Darker(Sand, 0.85f) : Sand;
                foreach (float kx in new[] { x0 + 8f, x1 - 10f, mid + 14f })
                {
                    float sway = Mathf.Sin(y * 0.12f + kx) * 3f;
                    if (Mathf.Abs(x - kx - sway) < 1.8f && y > bottom - 120 + (int)kx % 40) return (y / 4) % 2 == 0 ? C(0.26f, 0.60f, 0.34f) : C(0.34f, 0.70f, 0.40f);
                }

                int d = (x - x0) - (y - top) / 3;
                return d > 4 && d < 8 ? Color.Lerp(water, Color.white, 0.3f) : water;
            });

            var random = new System.Random(seed);
            Color[] colors = { C(1f, 0.56f, 0.22f), C(1f, 0.86f, 0.30f), C(0.96f, 0.50f, 0.58f), C(0.55f, 0.75f, 1f), C(0.95f, 0.95f, 0.98f) };
            for (int k = 0; k < 7; k++)
            {
                float fy = top + 30f + k * (bottom - top - 60f) / 7f + (float)random.NextDouble() * 12f;
                float fx = x0 + 12f + (float)random.NextDouble() * (x1 - x0 - 24f);
                float size = 0.8f + (float)random.NextDouble() * 0.6f;
                FishShape(cv, fx, fy, 6f * size, 2.8f * size, random.Next(2) == 0 ? 1 : -1, colors[random.Next(colors.Length)]);
            }

            // Une raie qui plane, et des bulles qui montent.
            float ry = top + (bottom - top) * 0.45f, rx = mid + (seed % 2 == 0 ? -6f : 6f);
            cv.Piece(Union((x, y) => Mathf.Abs(y - ry) < 6f - Mathf.Abs(x - rx) * 0.4f, Capsule(rx, ry, rx, ry + 14f, 0.6f)), C(0.40f, 0.46f, 0.56f), 2.5f);
            for (int k = 0; k < 6; k++)
            {
                cv.Piece(Ellipse(x1 - 8f + (k % 2) * 2f, top + 40f + k * 22f, 1.6f, 1.6f), C(0.88f, 0.97f, 1f), 1.2f);
            }
        }

        /// <summary>Dôme de verre à nervures de laiton posé sur <paramref name="domeBase"/>, sa lanterne et sa girouette en poisson.</summary>
        private static void AquariumDome(VolumeCanvas cv, float cx, float domeBase)
        {
            float b = domeBase;
            cv.Piece(Capsule(cx, b - 146f, cx, b - 120f, 1.4f), C(0.30f, 0.30f, 0.34f), 1.2f);
            FishShape(cv, cx, b - 140f, 11f, 4.5f, 1, Brass);
            cv.Piece(Box(cx - 14, b - 112, cx + 14, b - 88), C(1f, 0.92f, 0.62f), 3f, (x, y, c) => (x - (int)cx) % 7 == 0 ? Brass : c);
            cv.Piece((x, y) => y < b - 110f && Ellipse(cx, b - 110f, 18f, 12f)(x, y), Teal, 6f);

            const float domeRx = 104f, domeRy = 92f;
            cv.Piece((x, y) => y < domeBase && Ellipse(cx, domeBase, domeRx, domeRy)(x, y), C(0.44f, 0.72f, 0.86f), 22f, (x, y, c) =>
            {
                float v = (domeBase - y) / domeRy;
                float half = domeRx * Mathf.Sqrt(Mathf.Max(0.0001f, 1f - v * v));
                float u = Mathf.Clamp((x - cx) / half, -1f, 1f);
                float meridian = Mathf.Asin(u) / Mathf.PI * 8f;                       // 8 fuseaux
                bool rib = Mathf.Abs(meridian - Mathf.Round(meridian)) < 0.07f / Mathf.Max(0.35f, Mathf.Sqrt(1f - u * u));
                bool ring = Mathf.Abs(v * 4f - Mathf.Round(v * 4f)) < 0.04f && v > 0.1f;
                if (rib || ring) return Brass;
                Color glass = Color.Lerp(c, C(0.74f, 0.92f, 0.98f), v * 0.7f);
                int d = x - y;
                return ((d % 37) + 37) % 37 < 3 && u < 0f ? Color.Lerp(glass, Color.white, 0.5f) : glass;
            });
        }

        /// <summary>
        /// Pavillon d'entrée et ailes, au pied de la tour (coordonnées d'un dessin de 640 px de haut, perron à y = 636) :
        /// toits de tuiles turquoise, vitrines en arc, colonnes, rosace, enseigne au poisson, porte vitrée, perron, palmiers.
        /// </summary>
        private static void AquariumEntrance(VolumeCanvas cv)
        {
            const float cx = 192f;

            // Toits des ailes.
            foreach ((int x0, int x1) in new[] { (14, 132), (252, 370) })
            {
                int a = x0, b = x1;
                cv.Piece((x, y) => y > 478 && y < 510 && x > a + (510 - y) * 1.5f && x < b - (510 - y) * 1.5f, C(0.16f, 0.50f, 0.58f), 6f,
                    (x, y, c) => (y - 478) % 8 == 0 ? Darker(c, 0.72f) : (x + ((y - 478) / 8) * 6) % 16 == 0 ? Darker(c, 0.85f) : c);
            }

            // Ailes : murs enduits, soubassement en carreaux, corniche ondulée.
            cv.Piece(Box(14, 506, 370, 628), Plaster, 3f, (x, y, c) =>
                y > 610 ? (((x / 16) + (y / 8)) % 2 == 0 ? Teal : TealDark) : y % 24 == 0 ? Color.Lerp(c, Ashlar, 0.5f) : c);
            cv.Piece((x, y) => x > 10 && x < 374 && y > 500 + Mathf.Sin(x * 0.22f) * 2f && y < 514, Teal, 3f,
                (x, y, c) => y > 510 ? C(0.30f, 0.46f, 0.52f) : y > 506 ? c : TealDark);

            // Vitrines en arc (deux par aile, en miroir) et pilastres.
            int[] windows = { 28, 78 };
            for (int i = 0; i < windows.Length; i++)
            {
                ArchWindow(cv, windows[i], windows[i] + 36, 532, 604, 11 + i);
                ArchWindow(cv, 384 - windows[i] - 36, 384 - windows[i], 532, 604, 21 + i);
            }

            foreach (int px in new[] { 14, 66, 116 })
            {
                foreach (int x0 in new[] { px, 384 - px - 10 })
                {
                    cv.Piece(Box(x0, 516, x0 + 10, 612), Ashlar, 3f, (x, y, c) => y % 24 == 0 ? Darker(c, 0.86f) : c);
                    cv.Piece(Box(x0 - 2, 512, x0 + 12, 520), Brass, 2f);
                }
            }

            // Pavillon, plus haut, en avant.
            cv.Piece(Box(128, 476, 256, 628), C(0.98f, 0.96f, 0.91f), 3f, (x, y, c) =>
                y > 610 ? (((x / 16) + (y / 8)) % 2 == 0 ? Teal : TealDark) : y % 24 == 0 ? Color.Lerp(c, Ashlar, 0.4f) : c);
            cv.Piece(Box(122, 466, 262, 482), Teal, 3f, (x, y, c) => y > 478 ? C(0.30f, 0.46f, 0.52f) : y < 470 ? Brass : c);
            foreach (int x0 in new[] { 128, 244 })
            {
                cv.Piece(Box(x0, 482, x0 + 12, 628), Ashlar, 5f, (x, y, c) => (x - x0) % 4 == 0 ? Darker(c, 0.88f) : c);
                cv.Piece(Box(x0 - 3, 482, x0 + 15, 490), Brass, 2f);
            }

            // Rosace, enseigne au poisson, porte vitrée en arc.
            cv.Piece(Ellipse(cx, 504f, 14f, 14f), Brass, 3f);
            cv.Piece(Ellipse(cx, 504f, 10f, 10f), WaterTop, 4f, (x, y, c) =>
                Mathf.Abs(x - cx) < 1f || Mathf.Abs(y - 504f) < 1f || Mathf.Abs(Mathf.Abs(x - cx) - Mathf.Abs(y - 504f)) < 1f ? Brass : c);
            cv.Piece(Box(150, 524, 234, 542), Brass, 3f);
            cv.Piece(Box(154, 527, 230, 539), TealDark, 2f);
            FishShape(cv, cx, 533f, 12f, 4f, 1, Brass);
            cv.Piece(Union(Box(160, 584, 224, 628), Ellipse(cx, 584f, 32f, 26f)), TealDark, 3f);
            cv.Piece(Union(Box(166, 586, 218, 628), Ellipse(cx, 586f, 26f, 21f)), WaterTop, 4f, (x, y, c) =>
            {
                if (Mathf.Abs(x - cx) < 1.5f) return Brass;
                if (y > 586 && (y - 586) % 14 == 0) return Brass;
                int d = x - y;
                return ((d % 19) + 19) % 19 < 2 ? Color.Lerp(c, Color.white, 0.5f) : Color.Lerp(c, WaterDeep, (y - 566) / 80f);
            });
            cv.Piece(Union(Ellipse(cx - 5f, 608f, 1.6f, 3f), Ellipse(cx + 5f, 608f, 1.6f, 3f)), Brass, 1.5f);

            // Perron : trois marches et un tapis.
            for (int s = 0; s < 3; s++)
            {
                int inset = (2 - s) * 6;
                cv.Piece(Box(136 + inset, 626 + s * 4, 248 - inset, 631 + s * 4), C(0.86f, 0.84f, 0.80f), 1.5f, (x, y, c) => x % 12 == 0 ? Darker(c, 0.88f) : c);
            }

            cv.Piece(Box(170, 626, 214, 638), C(0.80f, 0.22f, 0.24f), 1.5f, (x, y, c) => x == 173 || x == 210 ? Brass : c);

            // Jardinières à petits palmiers de chaque côté du perron.
            foreach (float px in new[] { 116f, 268f })
            {
                cv.Piece(Box(px - 14, 604, px + 14, 630), Ashlar, 3f, (x, y, c) => y == 610 ? Teal : c);
                cv.Piece(Capsule(px, 604f, px + 1f, 578f, 2f), C(0.58f, 0.42f, 0.26f), 2f, (x, y, c) => y % 3 == 0 ? Darker(c, 0.75f) : c);
                foreach (float a in new[] { 200f, 160f, 240f, 120f, 290f, 70f })
                {
                    float r = a * Mathf.Deg2Rad;
                    cv.Piece(Capsule(px + 1f, 578f, px + 1f + Mathf.Cos(r) * 14f, 578f - Mathf.Sin(r) * 8f + 4f, 2.4f), C(0.30f, 0.62f, 0.28f), 2f);
                }
            }
        }

        /// <summary>Vitrine en arc de laiton : eau en dégradé, algues, poisson.</summary>
        private static void ArchWindow(VolumeCanvas cv, int x0, int x1, int y0, int y1, int seed)
        {
            float mid = (x0 + x1) / 2f, half = (x1 - x0) / 2f;
            cv.Piece(Union(Box(x0 - 3, y0 + half, x1 + 3, y1 + 3), Ellipse(mid, y0 + half, half + 3f, half + 3f)), Brass, 3f);
            cv.Piece(Union(Box(x0, y0 + half, x1, y1), Ellipse(mid, y0 + half, half, half)), WaterDeep, 4f, (x, y, c) =>
            {
                if (y > y1 - 6) return (x % 3 == 0) ? Darker(Sand, 0.85f) : Sand;
                bool weed = (Mathf.Abs(x - (x0 + 7) - Mathf.Sin(y * 0.3f) * 2f) < 1.8f || Mathf.Abs(x - (x1 - 9) - Mathf.Sin(y * 0.3f + 1f) * 2f) < 1.8f) && y > y1 - 30;
                if (weed) return C(0.30f, 0.66f, 0.36f);
                if (Mathf.Abs(x - mid) < 1f && y > y0 + half) return Brass;
                return Color.Lerp(WaterTop, WaterDeep, Mathf.Round(Mathf.InverseLerp(y0, y1, y) * 4f) / 4f);
            });
            var random = new System.Random(seed);
            FishShape(cv, mid + (float)(random.NextDouble() * 10 - 5), y0 + half + 10f + (float)(random.NextDouble() * 10), 6f, 3f,
                random.Next(2) == 0 ? 1 : -1, random.Next(2) == 0 ? C(1f, 0.62f, 0.28f) : C(1f, 0.86f, 0.30f));
        }

        // ======================================================================
        // Petites pièces communes
        // ======================================================================

        /// <summary>Fenêtre à petits bois : cadre blanc, vitre en dégradé et reflets en diagonale.</summary>
        private static void Window(VolumeCanvas cv, int left, int top, int width, int height)
        {
            int right = left + width, bottom = top + height;
            float cx = left + width / 2f, cy = top + height / 2f;
            cv.Piece(Box(left - 1, top, right - 1, bottom), White, 2f);
            cv.Piece((x, y) => Box(left + 2, top + 3, right - 4, bottom - 3)(x, y) && Mathf.Abs(x - cx + 1f) > 1 && Mathf.Abs(y - cy) > 1, Glass, 3f,
                (x, y, c) =>
                {
                    int d = (x - left) - (bottom - 3 - y);
                    return (d > 2 && d < 6) || (d > 9 && d < 11) ? C(0.92f, 0.98f, 1f) : Color.Lerp(Darker(c, 0.82f), c, (bottom - 3 - y) / (float)height);
                });
        }

        /// <summary>Petit poisson (corps ovale et queue), tourné vers <paramref name="dir"/> (1 = droite).</summary>
        private static void FishShape(VolumeCanvas cv, float cx, float cy, float rx, float ry, int dir, Color color)
        {
            float tail = cx - dir * rx;
            cv.Piece(Union(Ellipse(cx, cy, rx, ry), (x, y) =>
            {
                float t = (tail - x) * dir;   // distance derrière la base de la queue
                return t > -1f && t < ry * 1.6f && Mathf.Abs(y - cy) < (t + 1f) * 0.9f;
            }), color, Mathf.Min(3f, ry));
            cv.Dot((int)(cx + dir * rx * 0.55f), (int)(cy - ry * 0.2f), C(0.08f, 0.06f, 0.08f));
        }

        /// <summary>Bouée de sauvetage : anneau blanc à quartiers rouges.</summary>
        private static void Buoy(VolumeCanvas cv, float cx, float cy, float outer, float inner)
        {
            cv.Piece((x, y) => { float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)); return d < outer && d > inner; }, White, 2f,
                (x, y, c) => ((int)((Mathf.Atan2(y - cy, x - cx) + Mathf.PI) / (Mathf.PI / 2f))) % 2 == 0 ? BuoyRed : c);
        }

        /// <summary>Bande d'ombre au sol (y depuis le bas), seulement là où il n'y a rien.</summary>
        private static void ShadowBand(Color[,] p, int margin, int height)
        {
            for (int x = margin; x < p.GetLength(0) - margin; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (p[x, y].a < 0.01f)
                    {
                        p[x, y] = GroundShadow;
                    }
                }
            }
        }

        /// <summary>Ombre ovale au pied d'un dessin (y depuis le bas), seulement là où il n'y a rien.</summary>
        private static void AddGroundShadow(Color[,] p, float cx, float cy, float rx, float ry)
        {
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < p.GetLength(1); y++)
                {
                    float u = (x + 0.5f - cx) / rx, v = (y + 0.5f - cy) / ry;
                    if (u * u + v * v <= 1f && p[x, y].a < 0.01f)
                    {
                        p[x, y] = GroundShadow;
                    }
                }
            }
        }
    }
}
