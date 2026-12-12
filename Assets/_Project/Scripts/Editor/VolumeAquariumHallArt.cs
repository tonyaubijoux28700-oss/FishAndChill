using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Grand hall de l'aquarium dans le style en volume (32 px par case) : 960×576 px = 30×18 cases, mêmes limites que
    /// l'ancien dessin à 16 px (<see cref="AquariumArt"/>) et que <see cref="World.AquariumBuilding.HallTank"/>.
    /// Bassin géant au cadre d'acier riveté et liseré de laiton (eau en dégradé, rayons, sable ondulé, rochers, coraux,
    /// gorgones, algues, coffre, amphore), meuble à plaques dorées, colonnes à appliques sur les côtés ; sol de marbre en
    /// grandes dalles bleu nuit et turquoise veinées, joints dorés, reflets du bassin qui dansent près de la vitre, allée
    /// de marbre noir à vague dorée, médaillon au poisson d'or, paillasson. y compté depuis le haut.
    /// </summary>
    public static class VolumeAquariumHallArt
    {
        public const int Width = 960;
        public const int Height = 576;

        // Le bassin (bords extérieurs du cadre), l'eau, la ligne d'eau, le bas du meuble : en pixels depuis le haut.
        private const int TankLeft = 40;
        private const int TankRight = 918;
        private const int TankTop = 12;
        private const int TankBottom = 216;
        private const int Frame = 10;
        private const int WaterLine = 32;
        private const int StandBottom = 244;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Steel = C(0.15f, 0.26f, 0.32f);
        private static readonly Color SteelLight = C(0.32f, 0.48f, 0.54f);
        private static readonly Color Brass = C(0.88f, 0.70f, 0.32f);
        private static readonly Color BrassDark = C(0.62f, 0.45f, 0.16f);
        private static readonly Color Navy = C(0.12f, 0.17f, 0.28f);
        private static readonly Color Teal = C(0.11f, 0.31f, 0.36f);
        private static readonly Color Sand = C(0.92f, 0.82f, 0.58f);
        private static readonly Color Weed = C(0.30f, 0.66f, 0.36f);
        private static readonly Color Rock = C(0.46f, 0.52f, 0.60f);

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 73856093 ^ y * 19349663 ^ seed * 83492791;
                h = (h << 13) ^ h;
                return ((h * (h * h * 15731 + 789221) + 1376312589) & 0x7fffffff) / 2147483647f;
            }
        }

        // ======================================================================
        // Salle
        // ======================================================================

        public static Color[,] Interior()
        {
            var cv = new VolumeCanvas(Width, Height);
            DrawFloor(cv);
            DrawWall(cv);
            DrawTank(cv);

            // Colonnes des côtés : marbre sombre, bagues de laiton, applique allumée.
            foreach ((int x0, int x1) in new[] { (-1, 40), (918, Width + 1) })
            {
                cv.Piece(Box(x0, -1, x1, StandBottom + 2), C(0.16f, 0.24f, 0.32f), 4f,
                    (x, y, c) => (y + x * 2) % 23 == 0 ? Color.Lerp(c, Color.white, 0.12f) : y % 60 < 4 ? Brass : c);
                float cx = (x0 + x1) / 2f;
                cv.Piece(Union(Box(cx - 7f, 96f, cx + 7f, 104f), Capsule(cx, 104f, cx, 112f, 2f)), Brass, 2f);
                cv.Piece((x, y) => y > 78 && y < 97 && Mathf.Abs(x - cx) < 4f + (y - 78f) * 0.32f, C(1f, 0.90f, 0.62f), 3f, null, 0f, 1f);   // tulipe allumée
            }

            // Bords de la pièce (murs de côté et du bas, vus en coupe) et paillasson de sortie.
            Color edge = C(0.08f, 0.13f, 0.18f);
            cv.Piece(Union(Box(-1, StandBottom, 12, Height + 1), Box(Width - 12, StandBottom, Width + 1, Height + 1)), edge, 2f,
                (x, y, c) => x == 11 || x == Width - 12 ? SteelLight : c);
            cv.Piece(Box(-1, Height - 6, Width + 1, Height + 1), edge, 2f, (x, y, c) => y == Height - 5 ? SteelLight : c);
            cv.Piece(Box(432, Height - 22, 528, Height - 5), C(0.18f, 0.56f, 0.62f), 3f,
                (x, y, c) => x < 437 || x > 522 || y < Height - 18 || y > Height - 10 ? Darker(c, 0.75f) : (x / 4 + y / 4) % 2 == 0 ? C(0.40f, 0.78f, 0.80f) : c);
            Color[,] room = cv.Finish(C(0.04f, 0.07f, 0.10f), 0.4f);
            StampGoldFish(room, 480, Height - 392);
            return room;
        }

        /// <summary>
        /// Marbre en dalles de 64 px, damier bleu nuit / turquoise profond, veines claires, chaque dalle bombée (lumière en
        /// haut à gauche), joints dorés à clous aux croisements ; près du bassin, lueur bleue et reflets d'eau qui ondulent.
        /// </summary>
        private static void DrawFloor(VolumeCanvas cv)
        {
            Color vein = C(0.66f, 0.78f, 0.84f);
            Color runner = C(0.07f, 0.10f, 0.17f);
            cv.Piece(Box(-1, StandBottom, Width + 1, Height + 1), Navy, 1f,
                (x, y, c) =>
                {
                    int fy = y - StandBottom;
                    int tx = x / 64, ty = fy / 64, lx = x % 64, ly = fy % 64;
                    Color t = (tx + ty) % 2 == 0 ? Navy : Teal;
                    float seed = Hash(tx, ty, 3) * 20f;
                    float wave = Mathf.Sin((x + y * 0.6f) * 0.055f + seed) * 8f + Mathf.Sin(y * 0.11f + seed * 2f) * 4f;
                    float line = Mathf.Repeat(x - y * 0.8f + wave + seed * 7f, 46f);
                    if (line < 1.2f) t = Color.Lerp(t, vein, 0.38f);
                    else if (line < 2.6f || Hash(x, y, 7) > 0.985f) t = Color.Lerp(t, vein, 0.14f);
                    if (lx < 3 || ly < 3) t = Color.Lerp(t, Color.white, 0.10f);   // biseau éclairé
                    else if (lx > 60 || ly > 60) t = Darker(t, 0.82f);
                    if (lx == 0 || ly == 0) t = lx == 0 && ly == 0 ? C(0.98f, 0.86f, 0.46f) : C(0.74f, 0.58f, 0.26f);   // joints dorés

                    // Allée centrale de marbre noir bordée de laiton, vague dorée incrustée.
                    if (x >= 432 && x <= 527)
                    {
                        int inlay = Mathf.RoundToInt(480f + Mathf.Sin(y * 0.09f) * 18f);
                        if (x <= 437 || x >= 522) t = x == 432 || x == 527 ? BrassDark : Brass;
                        else if (Mathf.Abs(x - inlay) <= 1) t = Brass;
                        else t = Darker(runner, 0.95f + Hash(x / 4, y / 4, 5) * 0.12f);
                    }

                    // Le bassin se reflète : lueur bleue près du mur et reflets d'eau qui serpentent.
                    float glow = Mathf.Clamp01(1f - fy / 230f);
                    t = Color.Lerp(t, C(0.30f, 0.64f, 0.82f), glow * glow * 0.42f);
                    float caustic = Mathf.Sin(x * 0.07f + Mathf.Sin(y * 0.11f) * 2.2f) + Mathf.Sin(y * 0.19f - x * 0.03f);
                    if (fy < 120 && caustic > 1.6f) t = Color.Lerp(t, C(0.56f, 0.86f, 0.96f), (1f - fy / 120f) * 0.18f);
                    return t;
                }, 0.9f, 0.8f);

            DrawMedallion(cv, 480f, 392f, 80f);
        }

        /// <summary>Médaillon incrusté, rond : anneau de laiton, frise de vagues, eau en dégradé, ronds pointillés (le poisson : GoldFish).</summary>
        private static void DrawMedallion(VolumeCanvas cv, float cx, float cy, float r)
        {
            cv.Piece(Ellipse(cx, cy, r + 6f, r + 6f), Brass, 3f, (x, y, c) => (x + y) % 9 == 0 ? BrassDark : c, 0.9f);
            cv.Piece(Ellipse(cx, cy, r, r), C(0.18f, 0.56f, 0.62f), 2f,
                (x, y, c) =>
                {
                    float u = (x - cx) / r, v = (y - cy) / r;
                    float d = Mathf.Sqrt(u * u + v * v);
                    if (d > 0.9f) return Mathf.Sin(Mathf.Atan2(v, u) * 16f) > 0f ? C(0.18f, 0.56f, 0.62f) : C(0.88f, 0.95f, 0.96f);   // frise
                    Color water = Color.Lerp(C(0.22f, 0.60f, 0.66f), C(0.10f, 0.34f, 0.54f), Mathf.Round((v + 1f) * 2f) / 4f);
                    foreach (float ring in new[] { 0.55f, 0.75f })
                    {
                        if (Mathf.Abs(d - ring) < 0.02f && Mathf.Sin(Mathf.Atan2(v, u) * 5f) > -0.3f) return C(0.56f, 0.82f, 0.88f);
                    }

                    return water;
                }, 0.9f);
        }

        /// <summary>
        /// Poisson d'or du médaillon : même dessin que l'ancien (<see cref="DetailedFish"/>, écailles, nageoires à rayons,
        /// queue fourchue) tracé deux fois plus fin, posé au centre de <paramref name="p"/> (y depuis le bas), avec ses bulles.
        /// </summary>
        private static void StampGoldFish(Color[,] p, int cx, int cy)
        {
            Color gold = C(0.94f, 0.76f, 0.32f);
            Color goldDark = C(0.60f, 0.42f, 0.12f);
            Color goldLight = C(1f, 0.92f, 0.62f);
            Vector2 V(float x, float y) => new Vector2(x * 2f, y * 2f);
            var fish = new DetailedFish
            {
                Width = 124, Height = 68, CenterY = 33.5f,
                Upper = new[] { V(12, 2.5f), V(18, 5f), V(27, 9f), V(38, 10.5f), V(48, 9.5f), V(54, 7f), V(58, 4f), V(61, 1.5f) },
                Lower = new[] { V(12, 2.5f), V(18, 4.5f), V(27, 8f), V(38, 9.5f), V(48, 8.5f), V(54, 6f), V(58, 3.5f), V(61, 1f) },
                Back = C(0.70f, 0.50f, 0.16f), Flank = gold, Belly = goldLight,
                FlankStart = 0.3f,
                Caudal = new DetailedFish.Tail { Shape = DetailedFish.TailShape.Forked, XTip = 2, XBase = 26, Span = 22f, Base = gold, Ray = goldDark, Edge = goldLight },
                EyeX = 110, EyeYOffset = 5f, EyeRadius = 4, Iris = C(0.20f, 0.50f, 0.62f), Pupil = C(0.06f, 0.06f, 0.08f),
                GillX = 100, GillStrength = 0.45f, MouthXStart = 118, MouthXEnd = 122, MouthYOffset = -1f,
                OutlineColor = C(0.30f, 0.18f, 0.04f),
                Seed = 91,
            };
            fish.Fins.Add(new DetailedFish.Fin { Side = DetailedFish.FinSide.Up, XRear = 52, XFront = 84, HeightRear = 8f, HeightFront = 16f, Shape = DetailedFish.FinShape.Falcate, Base = gold, Ray = goldDark, Edge = goldLight });
            fish.Fins.Add(new DetailedFish.Fin { Side = DetailedFish.FinSide.Down, XRear = 44, XFront = 60, HeightRear = 4f, HeightFront = 10f, Base = gold, Ray = goldDark, Edge = goldLight });
            fish.Fins.Add(new DetailedFish.Fin { Side = DetailedFish.FinSide.Down, XRear = 76, XFront = 86, HeightRear = 2f, HeightFront = 10f, Base = gold, Ray = goldDark, Edge = goldLight });
            fish.PectoralFins.Add(new DetailedFish.Pectoral { BaseX = 96, BaseYOffset = -4f, Length = 14, Width = 5f, Slope = 0.3f, Base = goldLight, Ray = gold, Edge = C(1f, 0.97f, 0.82f) });

            Color[,] drawn = fish.Draw();
            int w = drawn.GetLength(0), h = drawn.GetLength(1);
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (drawn[x, y].a > 0.5f) p[cx - w / 2 + x, cy - h / 2 + y] = drawn[x, y];
                }
            }

            foreach ((int bx, int by, int r) in new[] { (w / 2 + 6, 6, 2), (w / 2 + 10, 14, 3), (w / 2 + 7, 23, 2) })
            {
                for (int x = -r; x <= r; x++)
                {
                    for (int y = -r; y <= r; y++)
                    {
                        if (x * x + y * y <= r * r) p[cx + bx + x, cy + by + y] = x + y < 0 ? goldLight : gold;
                    }
                }
            }
        }

        /// <summary>Le mur du fond et le meuble du bassin : acier riveté, liseré de laiton, trois plaques dorées.</summary>
        private static void DrawWall(VolumeCanvas cv)
        {
            cv.Piece(Box(-1, -1, Width + 1, StandBottom + 1), C(0.13f, 0.23f, 0.31f), 1.5f,
                (x, y, c) => x % 80 == 0 ? C(0.10f, 0.18f, 0.25f) : c);
            cv.Piece(Box(TankLeft - 8, TankBottom - 2, TankRight + 8, StandBottom), Steel, 3f,
                (x, y, c) => (x - TankLeft) % 48 == 24 && (y == TankBottom + 6 || y == StandBottom - 6) ? SteelLight : y == StandBottom - 2 ? Darker(c, 0.7f) : c);
            cv.Piece(Box(TankLeft - 8, TankBottom - 3, TankRight + 8, TankBottom + 1), Brass, 1.5f);
            foreach (int px in new[] { 180, 480, 780 })
            {
                cv.Piece(Box(px - 30, TankBottom + 9, px + 30, TankBottom + 22), BrassDark, 2f);
                cv.Piece(Box(px - 27, TankBottom + 11, px + 27, TankBottom + 20), Brass, 1.5f,
                    (x, y, c) => y == TankBottom + 15 && x > px - 20 && x < px + 20 && x % 3 != 0 ? BrassDark : c);   // lignes gravées
            }
        }

        /// <summary>
        /// Le bassin géant : eau en dégradé tramé (sans bandes), rayons de soleil obliques, deux lointains de récif bleutés
        /// pour la profondeur, sable ondulé ; un vrai récif devant : deux massifs de roche sur les côtés, une arche au
        /// centre, des rochers ; dessus coraux branchus, coraux tables, éponges tubes, anémones, gorgones, coraux cerveaux ;
        /// sur le sable étoiles de mer, oursins, coquillages, coffre à demi enfoui, amphore, herbiers. Le haut reste libre
        /// pour les poissons (qui nagent devant tout le décor).
        /// </summary>
        private static void DrawTank(VolumeCanvas cv)
        {
            int left = TankLeft + Frame, right = TankRight - Frame, top = TankTop + Frame, bottom = TankBottom - Frame;
            float floor = bottom - 17f;
            float SandTop(float x) => floor - 3f - Mathf.Sin(x * 0.03f) * 4f - Mathf.Sin(x * 0.09f + 1f) * 1.5f;

            // Lointains : deux crêtes de récif qui se fondent dans l'eau.
            float FarRidge(float x) => 128f + Mathf.Sin(x * 0.012f) * 16f + Mathf.Sin(x * 0.037f + 1f) * 7f + Mathf.Sin(x * 0.11f) * 2f;
            float NearRidge(float x) => 160f + Mathf.Sin(x * 0.019f + 2f) * 12f + Mathf.Sin(x * 0.063f) * 5f + Mathf.Sin(x * 0.17f + 3f) * 2f;
            int[] bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
            Color shallow = C(0.44f, 0.80f, 0.88f), deep = C(0.08f, 0.30f, 0.50f);

            cv.Piece(Box(TankLeft, TankTop, TankRight, TankBottom), Steel, 4f);
            cv.Piece(Box(left, top, right, bottom), deep, 1f,
                (x, y, c) =>
                {
                    if (y < WaterLine) return C(0.20f, 0.30f, 0.38f);
                    float threshold = (bayer[(x & 3) + (y & 3) * 4] + 0.5f) / 16f;
                    float t = (y - WaterLine) / (float)(bottom - WaterLine);
                    float level = t * 14f;
                    float step = Mathf.Floor(level) + (level - Mathf.Floor(level) > threshold ? 1f : 0f);
                    Color water = Color.Lerp(shallow, deep, step / 14f);
                    if (y <= WaterLine + 1) return Color.Lerp(water, Color.white, (x / 6) % 3 == 0 ? 0.6f : 0.32f);
                    if (y == WaterLine + 2 && (x / 6) % 3 == 0) return Color.Lerp(water, Color.white, 0.25f);

                    // Rayons de soleil obliques, plus larges et plus doux, qui s'éteignent vers le fond.
                    float band = Mathf.Repeat(x + (y - WaterLine) * 0.42f, 210f);
                    float rayWidth = 30f + (int)(x / 210f) % 3 * 8f;
                    if (band < rayWidth)
                    {
                        float edge = Mathf.Min(band, rayWidth - band) / 6f;
                        float strength = Mathf.Clamp01(edge) * (1f - t) * 0.16f;
                        if (strength > threshold * 0.16f) water = Color.Lerp(water, C(0.85f, 1f, 1f), strength);
                    }

                    // Les lointains du récif.
                    if (y > FarRidge(x)) water = Color.Lerp(water, C(0.10f, 0.32f, 0.48f), Hash(x / 3, y / 3, 41) > 0.93f ? 0.25f : 0.45f);
                    if (y > NearRidge(x)) water = Color.Lerp(water, C(0.08f, 0.26f, 0.38f), Hash(x / 2, y / 2, 43) > 0.9f ? 0.35f : 0.6f);
                    return water;
                }, 0f, 1f);

            // Sable.
            cv.Piece((x, y) => x > left && x < right && y > SandTop(x) && y < bottom, Sand, 2f,
                (x, y, c) =>
                {
                    if (y < SandTop(x) + 2f) return Color.Lerp(c, Color.white, 0.3f);
                    if (Mathf.Sin(x * 0.18f + Mathf.Sin(y * 0.5f) * 1.5f + y * 0.9f) > 0.82f) return Darker(c, 0.88f);   // rides
                    float h = Hash(x, y, 9);
                    return h > 0.96f ? Darker(c, 0.78f) : h < 0.03f ? Color.Lerp(c, Color.white, 0.4f) : c;
                }, 0f);

            // Herbiers au ras du sable, derrière la roche.
            foreach (int hx in new[] { 268, 300, 392, 586, 620, 700 })
            {
                for (int b = -2; b <= 2; b++)
                {
                    float hh = 14f + Hash(hx, b, 3) * 14f;
                    cv.Piece(Capsule(hx + b * 3f, floor, hx + b * 5f + Mathf.Sin(hx + b) * 3f, floor - hh, 1.6f),
                        b % 2 == 0 ? Weed : C(0.22f, 0.54f, 0.32f), 1.5f, null, 0.4f);
                }
            }

            // Roche : plaques de teintes voisines, fissures et trous sombres, sommet encroûté d'algues calcaires et de mousse.
            Color rock = C(0.46f, 0.47f, 0.54f);
            System.Func<int, int, Color, Color> RockTexture(Func<float, float> topOf) => (x, y, c) =>
            {
                float depth = y - topOf(x);
                if (depth < 3f) return Hash(x / 3, y, 11) > 0.6f ? C(0.82f, 0.50f, 0.56f) : C(0.42f, 0.64f, 0.40f);
                if (depth < 7f && Hash(x / 3, y / 2, 12) > 0.55f) return C(0.36f, 0.56f, 0.36f);
                // Pierres arrondies soudées (cellules irrégulières) : chacune sa teinte, éclairée en haut à gauche,
                // joints sombres entre elles.
                const float cell = 24f;
                int gx0 = Mathf.FloorToInt(x / cell), gy0 = Mathf.FloorToInt(y / cell);
                float d1 = float.MaxValue, d2 = float.MaxValue, sx = 0f, sy = 0f;
                int id = 0;
                for (int gx = gx0 - 1; gx <= gx0 + 1; gx++)
                {
                    for (int gy = gy0 - 1; gy <= gy0 + 1; gy++)
                    {
                        float cx = (gx + 0.2f + Hash(gx, gy, 31) * 0.6f) * cell, cy = (gy + 0.2f + Hash(gx, gy, 32) * 0.6f) * cell;
                        float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy) * 1.4f);
                        if (d < d1) { d2 = d1; d1 = d; sx = cx; sy = cy; id = gx * 7919 + gy; }
                        else if (d < d2) d2 = d;
                    }
                }

                float tone = Hash(id, 0, 33);
                Color t = tone < 0.3f ? Color.Lerp(c, C(0.38f, 0.46f, 0.52f), 0.5f) : tone > 0.75f ? Color.Lerp(c, C(0.62f, 0.56f, 0.50f), 0.45f) : c;
                float side = ((x - sx) + (y - sy)) / cell + d1 / cell * 0.5f;   // chaque bloc bombé
                if (side < -0.25f) t = Color.Lerp(t, Color.white, side < -0.55f ? 0.16f : 0.08f);
                else if (side > 0.6f) t = Darker(t, side > 0.95f ? 0.78f : 0.88f);
                if (d2 - d1 < 1.3f && Hash(id, (int)(d2 * 3f), 34) > 0.25f) t = Darker(c, 0.70f);        // joints, pas partout
                if (Hash(x, y, 16) > 0.996f) t = Darker(c, 0.6f);                             // petits trous
                t = Darker(t, Mathf.Lerp(1f, 0.82f, Mathf.Clamp01((y - (floor - 40f)) / 46f)));      // plus sombre au pied
                return t;
            };

            float Peak(float x, float cx, float halfWidth, float peakY)
            {
                float u = (x - cx) / halfWidth;
                if (Mathf.Abs(u) >= 1f) return float.MaxValue;
                float shape = Mathf.Pow(1f - u * u, 0.65f);
                return floor + 6f - (floor + 6f - peakY) * shape + Mathf.Sin(x * 0.21f + cx) * 2.5f + Mathf.Sin(x * 0.07f) * 3f;
            }

            float LeftTop(float x) => Mathf.Min(Peak(x, 112f, 118f, 108f), Peak(x, 222f, 52f, 148f));
            float RightTop(float x) => Mathf.Min(Peak(x, 852f, 112f, 102f), Peak(x, 746f, 58f, 142f));
            float ArchTop(float x) => Mathf.Min(Peak(x, 470f, 86f, 136f), Peak(x, 530f, 52f, 152f));
            System.Func<float, float, bool> Massif(Func<float, float> topOf) => (x, y) => x > left && x < right && y > topOf(x) && y < floor + 6f;

            cv.Piece(Massif(LeftTop), rock, 9f, RockTexture(LeftTop), 0.7f);
            cv.Piece(Massif(RightTop), rock, 9f, RockTexture(RightTop), 0.7f);
            cv.Piece((x, y) => Massif(ArchTop)(x, y) && !Ellipse(486f, floor + 2f, 30f, 30f)(x, y), rock, 8f, RockTexture(ArchTop), 0.7f);
            foreach ((float rx, float rw, float rh) in new[] { (350f, 26f, 18f), (640f, 34f, 22f), (300f, 14f, 9f) })
            {
                float SmallTop(float x) => floor + 4f - rh * Mathf.Sqrt(Mathf.Max(0f, 1f - (x - rx) * (x - rx) / (rw * rw)));
                cv.Piece((x, y) => Ellipse(rx, floor + 4f, rw, rh)(x, y) && y < floor + 5f, rock, 6f, RockTexture(SmallTop), 0.7f);
            }

            // Coraux branchus (bois de cerf) : branches qui se divisent, bouts clairs.
            void Branching(float bx, float by, float h, Color col)
            {
                for (int b = -2; b <= 2; b++)
                {
                    float mx = bx + b * h * 0.16f, my = by - h * 0.5f;
                    float tx = bx + b * h * 0.34f, ty = by - h * (1f - Mathf.Abs(b) * 0.16f);
                    cv.Piece(Capsule(bx + b * 1.5f, by, mx, my, 2.8f), col, 2.5f);
                    cv.Piece(Capsule(mx, my, tx, ty, 2.4f), col, 2.5f);
                    cv.Piece(Capsule(mx, my, mx + (b <= 0 ? -1f : 1f) * h * 0.14f, my - h * 0.24f, 2f), col, 2.5f);
                    cv.Piece(Ellipse(tx, ty, 2.6f, 2.6f), Color.Lerp(col, Color.white, 0.45f), 1.5f);
                }
            }

            // Corail table : plateau évasé sur un pied, stries rayonnantes.
            void Table(float tx, float ty, float w, Color col)
            {
                cv.Piece(Capsule(tx, ty, tx, ty - 10f, 3f), Darker(col, 0.8f), 2f);
                cv.Piece((x, y) => Ellipse(tx, ty - 13f, w, 5f)(x, y) && y < ty - 9f, col, 3f,
                    (x, y, c) => ((int)Mathf.Abs(x - tx) % 5 == 0) ? Darker(c, 0.82f) : y < ty - 15f ? Color.Lerp(c, Color.white, 0.2f) : c);
            }

            // Éponges tubes.
            void Sponges(float sx, float sy, Color col)
            {
                foreach ((float ox, float h, float r) in new[] { (-7f, 22f, 4.5f), (0f, 32f, 5.5f), (7f, 18f, 4f) })
                {
                    cv.Piece(Capsule(sx + ox, sy, sx + ox * 1.3f, sy - h, r), col, 4f, (x, y, c) => Hash(x, y, 17) > 0.9f ? Darker(c, 0.8f) : c);
                    cv.Piece(Ellipse(sx + ox * 1.3f, sy - h - r * 0.3f, r * 0.6f, r * 0.35f), Darker(col, 0.45f), 1f, null, 0f);
                }
            }

            // Anémone : colonne et couronne de tentacules qui ondulent, bouts blancs.
            void Anemone(float ax, float ay, Color col)
            {
                cv.Piece(Ellipse(ax, ay - 4f, 9f, 6f), Darker(col, 0.7f), 3f);
                for (int k = 0; k < 11; k++)
                {
                    float a = Mathf.Lerp(-1.25f, 1.25f, k / 10f);
                    float len = 13f + (k % 3) * 3f;
                    float ex = ax + Mathf.Sin(a) * len, ey = ay - 7f - Mathf.Cos(a) * len;
                    cv.Piece(Capsule(ax + Mathf.Sin(a) * 4f, ay - 7f, ex, ey, 1.8f), col, 1.5f, null, 0.3f);
                    cv.Piece(Ellipse(ex, ey, 1.8f, 1.8f), C(1f, 0.92f, 0.94f), 1f, null, 0f);
                }
            }

            // Gorgone en éventail : réseau de mailles.
            void SeaFan(float gx, float gy, float r, Color col)
            {
                cv.Piece((x, y) => y < gy - 4f && Ellipse(gx, gy - r, r, r)(x, y) && Mathf.Abs(x - gx) < (gy - y) * 0.9f, col, 1.5f,
                    (x, y, c) =>
                    {
                        float ang = Mathf.Atan2(x - gx, gy - y);
                        float rad = Mathf.Sqrt((x - gx) * (x - gx) + (gy - y) * (gy - y));
                        bool rib = Mathf.Abs(Mathf.Repeat(ang * 9f, 1f) - 0.5f) > 0.38f;
                        bool ring = Mathf.Repeat(rad, 5f) < 1.1f;
                        return rib || ring ? c : Color.clear;
                    }, 0.5f);
                cv.Piece(Capsule(gx, gy, gx, gy - 6f, 2f), Darker(col, 0.7f), 1.5f);
            }

            // Corail cerveau.
            void Brain(float bx, float by, float r, Color col) =>
                cv.Piece((x, y) => Ellipse(bx, by, r, r * 0.75f)(x, y) && y < by + 2f, col, 6f,
                    (x, y, c) => Mathf.Sin((x - bx) * 0.8f + Mathf.Sin((y - by) * 0.6f) * 2.2f) > 0.45f ? Darker(c, 0.76f) : c);

            Color pink = C(0.96f, 0.48f, 0.58f), orange = C(1f, 0.60f, 0.26f), purple = C(0.66f, 0.42f, 0.86f);
            Color yellow = C(0.98f, 0.82f, 0.34f), mint = C(0.40f, 0.78f, 0.66f), red = C(0.88f, 0.30f, 0.36f);

            // Massif de gauche.
            Branching(74f, LeftTop(74f) + 3f, 30f, orange);
            Table(118f, LeftTop(118f) + 4f, 22f, mint);
            Anemone(160f, LeftTop(160f) + 3f, purple);
            SeaFan(200f, LeftTop(200f) + 3f, 20f, red);
            Sponges(236f, LeftTop(236f) + 4f, yellow);
            Brain(90f, floor - 2f, 14f, C(0.78f, 0.62f, 0.88f));
            Branching(150f, floor + 2f, 26f, pink);

            // Arche du centre et rochers.
            Branching(440f, ArchTop(440f) + 3f, 24f, pink);
            Anemone(496f, ArchTop(496f) + 2f, C(1f, 0.62f, 0.70f));
            Sponges(534f, ArchTop(534f) + 4f, purple);
            SeaFan(350f, floor - 14f, 22f, purple);
            Brain(640f, floor - 18f, 11f, yellow);
            Table(400f, floor + 2f, 18f, orange);
            Branching(578f, floor + 2f, 22f, orange);

            // Massif de droite.
            SeaFan(740f, RightTop(740f) + 3f, 24f, C(0.94f, 0.58f, 0.30f));
            Branching(790f, RightTop(790f) + 3f, 28f, pink);
            Table(842f, RightTop(842f) + 4f, 24f, C(0.52f, 0.70f, 0.86f));
            Anemone(884f, RightTop(884f) + 3f, C(0.56f, 0.84f, 0.56f));
            Sponges(810f, floor + 2f, orange);
            Brain(870f, floor - 1f, 13f, pink);

            // Coffre à demi enfoui, couvercle levé, pièces qui débordent sur le sable.
            Color wood = C(0.54f, 0.34f, 0.20f);
            cv.Piece((x, y) => x > 670 && x < 714 && y > floor - 25f - (714f - x) * 0.5f && y < floor - 17f - (714f - x) * 0.5f,
                C(0.60f, 0.38f, 0.22f), 3f, (x, y, c) => x == 680 || x == 704 ? Brass : c);   // couvercle levé, derrière
            cv.Piece(Box(672, floor - 18f, 712, floor + 4f), wood, 3f, (x, y, c) => x == 680 || x == 704 ? Brass : (int)y % 6 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(692f, floor - 19f, 17f, 4f), C(1f, 0.84f, 0.34f), 2f, (x, y, c) => Hash(x, y, 21) > 0.8f ? C(1f, 0.97f, 0.76f) : c, 0f, 1f);
            foreach ((float px, float py) in new[] { (720f, 1f), (727f, 3f), (716f, 4f), (734f, 4f) })
            {
                cv.Piece(Ellipse(px, floor + py, 2.6f, 1.6f), C(1f, 0.82f, 0.30f), 1f, null, 0.3f, 1f);
            }

            // Amphore couchée, à moitié dans le sable.
            cv.Piece((x, y) => Union(Ellipse(286f, floor - 1f, 20f, 9f), Capsule(304f, floor - 3f, 318f, floor - 6f, 4f))(x, y) && y < floor + 3f,
                C(0.80f, 0.48f, 0.30f), 5f, (x, y, c) => Mathf.Abs(y - floor + 4f) < 1f || (int)x % 11 == 0 && y < floor - 3f ? Darker(c, 0.8f) : c);

            // Étoiles de mer, oursins, coquillages.
            void Star(float sx, float sy, float r, Color col) =>
                cv.Piece((x, y) =>
                {
                    float dx = x - sx, dy = (y - sy) * 1.6f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Atan2(dy, dx) + 0.3f;
                    return d < r * (0.38f + 0.62f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2.5f)), 2.2f));
                }, col, 2f, (x, y, c) => Hash(x, y, 23) > 0.82f ? Color.Lerp(c, Color.white, 0.4f) : c);
            Star(252f, floor + 3f, 11f, C(0.96f, 0.42f, 0.32f));
            Star(608f, floor + 4f, 9f, C(0.98f, 0.70f, 0.30f));
            Star(902f - 120f, floor + 4f, 10f, C(0.70f, 0.42f, 0.86f));

            foreach ((float ux, float uy) in new[] { (420f, floor + 3f), (760f, floor + 2f) })
            {
                for (int k = 0; k < 12; k++)
                {
                    float a = k / 12f * Mathf.PI;
                    cv.Piece(Capsule(ux, uy - 3f, ux + Mathf.Cos(a) * 10f, uy - 3f - Mathf.Sin(a) * 9f, 0.8f), C(0.24f, 0.14f, 0.34f), 0.5f, null, 0f);
                }

                cv.Piece((x, y) => Ellipse(ux, uy - 2f, 6f, 5f)(x, y) && y < uy, C(0.38f, 0.22f, 0.50f), 4f);
            }

            foreach ((float sx, Color col) in new[] { (210f, C(0.98f, 0.86f, 0.80f)), (460f, C(0.96f, 0.72f, 0.66f)), (548f, C(0.98f, 0.92f, 0.82f)), (720f, C(0.90f, 0.80f, 0.92f)) })
            {
                cv.Piece((x, y) => Ellipse(sx, floor + 4f, 5f, 3.6f)(x, y) && y < floor + 5f, col, 2.5f,
                    (x, y, c) => (int)Mathf.Abs(x - sx) % 2 == 1 ? Darker(c, 0.85f) : c);
            }

            // Cadre par-dessus l'eau : liseré de laiton et rivets (la vitre et ses montants : TankGlass).
            cv.Piece((x, y) => Box(TankLeft, TankTop, TankRight, TankBottom)(x, y) && !Box(left, top, right, bottom)(x, y), Steel, 4f,
                (x, y, c) => (x == TankLeft + 4 || x == TankRight - 5 || y == TankTop + 4 || y == TankBottom - 5) && ((int)(x + y) % 24 == 0) ? SteelLight : c);
        }

        // ======================================================================
        // Vitre (passe devant les poissons)
        // ======================================================================

        /// <summary>Le cadre du bassin, ses montants et ses reflets, transparent ailleurs (même taille que la salle).</summary>
        public static Color[,] TankGlass()
        {
            int left = TankLeft + Frame, right = TankRight - Frame, top = TankTop + Frame, bottom = TankBottom - Frame;
            var cv = new VolumeCanvas(Width, Height);
            cv.Piece((x, y) => Box(TankLeft, TankTop, TankRight, TankBottom)(x, y) && !Box(left, top, right, bottom)(x, y), Steel, 4f,
                (x, y, c) => ((x - TankLeft) % 32 == 16 && (y == TankTop + 5 || y == TankBottom - 5)) || ((y - TankTop) % 32 == 16 && (x == TankLeft + 5 || x == TankRight - 5)) ? Brass : c);
            cv.Piece((x, y) => Box(left - 2, top - 2, right + 2, bottom + 2)(x, y) && !Box(left, top, right, bottom)(x, y), Brass, 1f);
            foreach (int mx in new[] { 260, 480, 700 })
            {
                cv.Piece(Box(mx - 2, top, mx + 3, bottom), Steel, 2f, (x, y, c) => x == mx - 1 ? SteelLight : c);
                cv.Piece(Union(Ellipse(mx + 0.5f, top + 6f, 3f, 3f), Ellipse(mx + 0.5f, bottom - 6f, 3f, 3f)), Brass, 1.5f);
            }

            Color[,] p = cv.Finish(C(0.04f, 0.07f, 0.10f), 0.4f);

            // Reflets en biais sur la vitre (tableau en y depuis le bas).
            for (int x = left; x < right; x++)
            {
                for (int y = WaterLine; y < bottom; y++)
                {
                    int band = (x - y + 1800) % 192;
                    int py = Height - 1 - y;
                    if (p[x, py].a > 0.01f) continue;
                    if (band < 8) p[x, py] = C(1f, 1f, 1f, 0.15f);
                    else if (band == 14 || band == 15) p[x, py] = C(1f, 1f, 1f, 0.10f);
                }
            }

            return p;
        }

        // ======================================================================
        // Banc
        // ======================================================================

        public const int BenchWidth = 128;
        public const int BenchHeight = 60;

        /// <summary>Banc face au bassin 128×60, pivot au pied : pieds en fer forgé à volutes, lattes de bois verni, accoudoirs.</summary>
        public static Color[,] Bench()
        {
            var cv = new VolumeCanvas(BenchWidth, BenchHeight);
            Color wood = C(0.62f, 0.42f, 0.24f);
            Color iron = C(0.16f, 0.20f, 0.24f);
            foreach (float lx in new[] { 14f, 114f })
            {
                cv.Piece(Union(Capsule(lx, 58f, lx, 18f, 2.4f), Capsule(lx - 4f, 58f, lx + 4f, 58f, 1.6f)), iron, 2f);
                cv.Piece((x, y) => Mathf.Abs(Vector2.Distance(new Vector2(x, y), new Vector2(lx + (lx < 64f ? -4f : 4f), 30f)) - 5f) < 1.3f, iron, 1f);   // volute
            }

            for (int k = 0; k < 3; k++)
            {
                float y0 = 4f + k * 7f;
                cv.Piece(Box(8, y0, 120, y0 + 5f), wood, 2.5f, (x, y, c) => (x * 3 + (int)y0) % 19 == 0 ? Darker(c, 0.85f) : c);   // dossier
            }

            cv.Piece(Box(4, 30, 124, 44), wood, 3f, (x, y, c) => y == 34 || y == 39 ? Darker(c, 0.75f) : (x * 5 + y) % 23 == 0 ? Darker(c, 0.88f) : c);   // assise
            cv.Piece(Union(Capsule(6f, 28f, 6f, 6f, 2f), Capsule(122f, 28f, 122f, 6f, 2f)), iron, 2f);
            cv.Piece(Union(Capsule(2f, 28f, 14f, 28f, 2f), Capsule(114f, 28f, 126f, 28f, 2f)), iron, 2f);   // accoudoirs
            return cv.Finish(C(0.05f, 0.06f, 0.08f), 0.5f);
        }
    }
}
