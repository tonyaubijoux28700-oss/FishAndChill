using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le petit aquarium de la maison : le meuble et son bac dans la pièce (en volume, 32 px par case), la vue en gros plan
    /// (logique 480×270, dessinée en 960×540 et affichée à 2 pixels d'écran par pixel), l'oeuf de poisson et l'alevin.
    /// </summary>
    public static class HomeTankArt
    {
        public const int CabinetWidth = 56;
        public const int CabinetHeight = 60;
        public const int ViewWidth = 480;
        public const int ViewHeight = 270;
        public const int Frames = 4;

        /// <summary>Le gros plan est dessiné à cette résolution de plus que la vue (pixels deux fois plus fins).</summary>
        public const int Detail = 2;

        /// <summary>L'intérieur du bac dans le gros plan (pixels, y depuis le bas) : là où nagent le poisson et l'alevin.</summary>
        public static readonly RectInt Water = new RectInt(52, 58, 376, 160);

        /// <summary>Le dessus du sable, au milieu (y depuis le bas) : là où se pose l'oeuf.</summary>
        public const int SandTop = 74;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Wood = C(0.70f, 0.48f, 0.27f);
        private static readonly Color WoodDark = C(0.46f, 0.29f, 0.15f);
        private static readonly Color WoodLight = C(0.80f, 0.58f, 0.34f);
        private static readonly Color Brass = C(0.86f, 0.68f, 0.30f);
        private static readonly Color WaterTop = C(0.56f, 0.84f, 0.90f);
        private static readonly Color WaterLow = C(0.22f, 0.54f, 0.66f);
        private static readonly Color Sand = C(0.93f, 0.84f, 0.62f);
        private static readonly Color Leaf = C(0.32f, 0.66f, 0.38f);

        /// <summary>Le meuble bas et son bac, dans la pièce (pied au milieu en bas). Le poisson y est posé en jeu.</summary>
        public static Color[,] Cabinet()
        {
            const int w = CabinetWidth, h = CabinetHeight;
            var cv = new VolumeCanvas(w, h);
            // Le meuble : plateau, deux portes à boutons, pieds.
            cv.Piece(Box(3, 30, w - 3, 34), WoodLight, 2f);
            cv.Piece(Box(5, 34, w - 5, h - 4), Wood, 3f, (x, y, c) => x == w / 2 ? Darker(c, 0.7f) : y == 45 ? Darker(c, 0.85f) : c);
            cv.Piece(Union(Ellipse(w / 2 - 4, 44, 1.6f, 1.6f), Ellipse(w / 2 + 4, 44, 1.6f, 1.6f)), Brass, 1.5f);
            cv.Piece(Union(Box(7, h - 5, 11, h), Box(w - 11, h - 5, w - 7, h)), WoodDark, 1.5f);
            // Le bac : cadre de bois, eau, sable, plante, bulles ; couvercle et sa petite lampe.
            cv.Piece(Box(6, 8, w - 6, 31), WoodDark, 2f);
            cv.Piece(Box(8, 11, w - 8, 29), WaterTop, 1f,
                (x, y, c) =>
                {
                    if (y > 25) return (x * 3 + y) % 5 == 0 ? Darker(Sand, 0.86f) : Sand;
                    Color water = Color.Lerp(WaterTop, WaterLow, (y - 11) / 14f);
                    return x == 10 || (x == 11 && y < 18) ? Color.Lerp(water, Color.white, 0.55f) : water;   // reflet sur la vitre
                }, 0.9f);
            cv.Piece(Union(Capsule(16f, 26f, 15f, 15f, 1.4f), Capsule(19f, 26f, 21f, 17f, 1.4f)), Leaf, 1.5f);
            cv.Piece(Ellipse(w - 16f, 25f, 4f, 2.5f), C(0.62f, 0.60f, 0.58f), 2f);                      // galet
            cv.Piece(Union(Capsule(w / 2f + 2f, 26f, w / 2f, 20f, 1.3f), Capsule(w / 2f + 2f, 24f, w / 2f + 5f, 19f, 1.2f)), C(0.96f, 0.50f, 0.58f), 1.5f);   // corail
            foreach (Vector2 b in new[] { new Vector2(w - 14f, 19f), new Vector2(w - 13f, 15f) })
            {
                cv.Piece(Ellipse(b.x, b.y, 1.2f, 1.2f), C(0.90f, 0.98f, 1f), 1f);
            }

            cv.Piece(Box(5, 5, w - 5, 9), WoodLight, 2f);                                                // couvercle
            cv.Piece(Box(w / 2 - 6, 2, w / 2 + 6, 6), Brass, 2f);
            return cv.Finish(C(0.20f, 0.13f, 0.09f), 0.4f);
        }

        /// <summary>Bruit déterministe entre 0 et 1 (grains de sable, veinage, mousse).</summary>
        private static float N(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }

        /// <summary>Veinage horizontal du bois : fines lignes sombres qui ondulent, quelques noeuds.</summary>
        private static Color Grain(int x, int y, Color c, int seed)
        {
            float g = Mathf.Sin(y * 0.55f + Mathf.Sin(x * 0.021f + seed) * 2.2f + Mathf.Sin(x * 0.007f) * 3f);
            if (g > 0.93f) c = Darker(c, 0.86f);
            else if (g < -0.97f) c = Darker(c, 1.08f);
            if (N(x / 2, y, seed) > 0.97f) c = Darker(c, 0.92f);
            return c;
        }

        /// <summary>
        /// Le gros plan : le bac vu de face, la tapisserie de la maison autour, le meuble dessous. Dessiné à
        /// <see cref="Detail"/> fois la résolution de la vue (960×540 pour 480×270), comme le reste du jeu passé à 32 px :
        /// la vue l'affiche à la même taille, en pixels deux fois plus fins.
        /// </summary>
        public static Color[,] CloseUp(int frame)
        {
            const int w = ViewWidth * Detail, h = ViewHeight * Detail;
            var cv = new VolumeCanvas(w, h);
            float sway = frame * Mathf.PI * 0.5f;

            // Le mur derrière : papier peint à rayures et petits brins de feuilles, plus sombre sur les côtés.
            Color paper = C(0.83f, 0.89f, 0.80f);
            Color motifLeaf = C(0.55f, 0.72f, 0.56f);
            cv.Piece(Box(-1, -1, w + 1, h + 1), paper, 1f,
                (x, y, c) =>
                {
                    Color tone = (x / 72) % 2 == 0 ? c : Darker(c, 0.95f);
                    int row = y / 84;
                    int mx = (x + (row % 2) * 36) % 72 - 36, my = y % 84 - 42;
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float lx = mx - side * 5f, ly = my + 3f;
                        float u = lx * 0.8f + side * ly * 0.6f, v = -side * lx * 0.6f + ly * 0.8f;
                        if (u * u / 49f + v * v / 7f < 1f) tone = motifLeaf;
                    }

                    if (mx == 0 && my > -2 && my < 10) tone = Darker(motifLeaf, 0.85f);   // la tige
                    return Color.Lerp(tone, Darker(tone, 0.62f), Mathf.Clamp01((Mathf.Abs(x - w / 2f) - 300f) / 240f));
                });

            // Le meuble, dessous : plateau, caisson, deux portes à panneaux, boutons de laiton.
            cv.Piece(Box(40, 446, w - 40, h + 4), Wood, 6f, (x, y, c) => Grain(x, y, c, 1));
            foreach (int x0 in new[] { 64, 488 })
            {
                cv.Piece(Box(x0, 466, x0 + 408, h + 4), Darker(Wood, 0.9f), 5f, (x, y, c) => Grain(x, y, c, 2));
                cv.Piece(Box(x0 + 22, 486, x0 + 386, h + 4), Wood, 3f, (x, y, c) => Grain(x, y, c, 3));
            }

            cv.Piece(Box(24, 428, w - 24, 450), WoodLight, 6f, (x, y, c) => Grain(x, y, c, 4));
            cv.Piece(Union(Ellipse(w / 2f - 26f, 504f, 7f, 7f), Ellipse(w / 2f + 26f, 504f, 7f, 7f)), Brass, 6f);

            // Le bac : cadre de bois foncé à équerres de laiton, feuillure sombre.
            cv.Piece(Box(80, 60, w - 80, 432), WoodDark, 7f, (x, y, c) => Grain(x, y, c, 5));
            foreach (Vector2 corner in new[] { new Vector2(80, 60), new Vector2(w - 108, 60), new Vector2(80, 404), new Vector2(w - 108, 404) })
            {
                cv.Piece(Box(corner.x, corner.y, corner.x + 28, corner.y + 28), Brass, 4f,
                    (x, y, c) => (x - (int)corner.x - 14) * (x - (int)corner.x - 14) + (y - (int)corner.y - 14) * (y - (int)corner.y - 14) < 9 ? Darker(c, 0.7f) : c);
            }

            cv.Piece(Box(98, 98, w - 98, 430), C(0.14f, 0.11f, 0.10f), 2f, null, 1f);

            // L'eau : plus sombre vers le fond, rayons de la lampe qui ondulent, cône de lumière, reflets sur la vitre.
            int left = Water.x * Detail, right = (Water.x + Water.width) * Detail;
            int top = (ViewHeight - (Water.y + Water.height)) * Detail, bottom = (ViewHeight - Water.y) * Detail;   // y depuis le haut
            cv.Piece(Box(left, top, right, bottom), WaterTop, 1f,
                (x, y, c) =>
                {
                    float depth = (y - top) / (float)(bottom - top);
                    Color water = Color.Lerp(WaterTop, WaterLow, depth);
                    if (N(x / 3, y / 3, 6) > 0.5f && ((x / 3 + y / 3) % 2 == 0)) water = Darker(water, 0.985f);   // trame douce
                    float ray = Mathf.Sin((x + y * 0.45f) * 0.0225f + sway * 0.5f) + Mathf.Sin((x - y * 0.3f) * 0.035f - sway * 0.3f);
                    if (ray > 1.3f) water = Color.Lerp(water, C(0.86f, 0.97f, 1f), 0.22f * (1f - depth));
                    if (Mathf.Abs(x - w / 2f) < 110f + (y - top) * 0.7f) water = Color.Lerp(water, C(1f, 0.98f, 0.86f), 0.07f * (1f - depth));
                    int fromTop = y - top;
                    if (fromTop < 12) water = Color.Lerp(water, C(0.90f, 0.98f, 1f), (12 - fromTop) / 20f);   // la surface
                    if (fromTop == 12 + (int)(Mathf.Sin(x * 0.05f + sway) * 2f)) water = Color.Lerp(water, Color.white, 0.35f);   // la ligne d'eau
                    float glare = (x - 140f) - fromTop * 0.5f, glare2 = (x - 168f) - fromTop * 0.5f;
                    if (fromTop < 150 && (Mathf.Abs(glare) < 4f || Mathf.Abs(glare2) < 1.5f)) water = Color.Lerp(water, Color.white, 0.18f);
                    return water;
                }, 0.95f);

            // Au fond du bac, des roches et des plantes estompées par l'eau : la profondeur.
            Color farRock = Color.Lerp(WaterLow, C(0.30f, 0.36f, 0.40f), 0.45f);
            cv.Piece((x, y) => x > left && x < right && y < bottom &&
                    Union(Ellipse(210f, 396f, 96f, 44f), Ellipse(430f, 400f, 70f, 30f), Ellipse(650f, 390f, 116f, 50f), Ellipse(830f, 398f, 60f, 34f))(x, y),
                farRock, 6f, (x, y, c) => N(x / 4, y / 4, 7) > 0.8f ? Darker(c, 0.92f) : c, 1f, 0.7f);
            for (int k = 0; k < 6; k++)
            {
                float baseX = 280f + k * 86f, height = 120f + (k % 3) * 40f;
                int strand = k;
                cv.Piece((x, y) =>
                {
                    float t = (396f - y) / height;
                    if (t < 0f || t > 1f) return false;
                    float cx = baseX + Mathf.Sin(sway * 0.6f + strand * 1.7f + t * 2.6f) * 10f * t;
                    return Mathf.Abs(x - cx) < 3f + Mathf.Sin(t * Mathf.PI) * 2f - t * 1.5f;
                }, Color.Lerp(WaterLow, Leaf, 0.4f), 2f, null, 1f, 0.7f);
            }

            // Le sable : grains clairs et sombres, rides douces.
            int sandLine = h - SandTop * Detail;
            cv.Piece((x, y) => x > left && x < right && y > sandLine + 6f * Mathf.Sin(x * 0.02f) && y < bottom, Sand, 3f,
                (x, y, c) =>
                {
                    float n = N(x, y, 1);
                    if (n > 0.93f) return Darker(c, 0.8f);
                    if (n > 0.88f) return Color.Lerp(c, Color.white, 0.4f);
                    if (N(x / 4, y / 3, 2) > 0.8f) c = Darker(c, 0.95f);
                    return Mathf.Sin(x * 0.09f + y * 0.5f + Mathf.Sin(x * 0.01f) * 3f) > 0.92f ? Darker(c, 0.93f) : c;
                }, 0.9f);

            // La petite jarre couchée, à moitié enfouie.
            Color clay = C(0.80f, 0.46f, 0.28f);
            cv.Piece(Union(Ellipse(462f, 404f, 24f, 14f), Capsule(480f, 400f, 496f, 395f, 7f)), clay, 8f,
                (x, y, c) => Mathf.Abs(y - 401f + (x - 462f) * 0.12f) < 2f ? C(0.95f, 0.80f, 0.56f) : N(x / 2, y / 2, 9) > 0.9f ? Darker(c, 0.9f) : c);
            cv.Piece(Ellipse(498f, 394f, 5f, 8f), Darker(clay, 0.85f), 3f);
            cv.Piece(Ellipse(499f, 394f, 2.5f, 5f), C(0.22f, 0.12f, 0.09f), 1f);
            cv.Piece(Ellipse(456f, 420f, 34f, 7f), Sand, 3f, (x, y, c) => N(x, y, 1) > 0.9f ? Darker(c, 0.85f) : c);

            // Galets et coquillage.
            foreach (Vector4 stone in new[] { new Vector4(220f, 408f, 18f, 0f), new Vector4(250f, 413f, 12f, 1f), new Vector4(704f, 410f, 14f, 2f), new Vector4(282f, 416f, 7f, 0f) })
            {
                Color grey = stone.w == 0f ? C(0.62f, 0.60f, 0.58f) : stone.w == 1f ? C(0.54f, 0.56f, 0.60f) : C(0.68f, 0.62f, 0.54f);
                cv.Piece(Ellipse(stone.x, stone.y, stone.z, stone.z * 0.65f), grey, 6f, (x, y, c) => N(x, y, 3) > 0.9f ? Darker(c, 0.88f) : c);
            }

            cv.Piece(Union(Ellipse(630f, 414f, 12f, 7f), Box(618, 408, 642, 414)), C(0.96f, 0.80f, 0.74f), 5f,
                (x, y, c) => (x - 618) % 5 == 0 ? Darker(c, 0.85f) : y > 414 ? Color.Lerp(c, C(1f, 0.62f, 0.62f), 0.3f) : c);

            // Une arche de roche à droite, tachée de mousse.
            Color rock = C(0.56f, 0.52f, 0.50f);
            cv.Piece(Union(Ellipse(744f, 388f, 52f, 30f), Ellipse(788f, 400f, 32f, 20f), Ellipse(720f, 364f, 28f, 22f)), rock, 12f,
                (x, y, c) =>
                {
                    if (N(x / 5, y / 5, 4) > 0.72f && y < 392) return Color.Lerp(c, C(0.36f, 0.58f, 0.34f), 0.55f);
                    float n = N(x, y, 5);
                    return n > 0.9f ? Darker(c, 0.82f) : n > 0.86f ? Color.Lerp(c, Color.white, 0.2f) : c;
                });

            // Des rubans d'herbe qui ondulent à gauche.
            for (int k = 0; k < 5; k++)
            {
                float baseX = 156f + k * 18f, height = 140f + (k % 3) * 44f;
                int strand = k;
                float Center(float y)
                {
                    float t = (412f - y) / height;
                    return baseX + Mathf.Sin(sway + strand + t * 3f) * 12f * t;
                }

                cv.Piece((x, y) =>
                {
                    float t = (412f - y) / height;
                    if (t < 0f || t > 1f) return false;
                    return Mathf.Abs(x - Center(y)) < 4.4f + Mathf.Sin(t * Mathf.PI) * 3.2f - t * 1.6f;
                }, k % 2 == 0 ? Leaf : Darker(Leaf, 0.82f), 4f,
                    (x, y, c) => Mathf.Abs(x + 0.5f - Center(y + 0.5f)) < 0.8f ? Darker(c, 0.82f) : (y + strand * 9) % 26 == 0 ? Darker(c, 1.12f) : c, 1f);
            }

            // Petites touffes sur le sable.
            foreach (Vector2 tuft in new[] { new Vector2(300f, 404f), new Vector2(366f, 408f), new Vector2(840f, 410f) })
            {
                for (int b = -2; b <= 2; b++)
                {
                    cv.Piece(Capsule(tuft.x + b * 3f, tuft.y, tuft.x + b * 7f, tuft.y - 16f - (2 - Mathf.Abs(b)) * 5f, 1.6f), Color.Lerp(Leaf, Sand, 0.15f), 2f);
                }
            }

            // Une plante à larges feuilles devant la roche.
            Color darkLeaf = C(0.20f, 0.50f, 0.30f);
            foreach (Vector3 leaf in new[] { new Vector3(704f, 372f, -0.5f), new Vector3(736f, 362f, 0.4f), new Vector3(756f, 384f, 0.9f), new Vector3(690f, 394f, -1.1f) })
            {
                Vector3 l = leaf;
                cv.Piece(Capsule(722f, 410f, l.x, l.y + 6f, 1.6f), Darker(darkLeaf, 0.85f), 2f);
                float ca = Mathf.Cos(l.z), sa = Mathf.Sin(l.z);
                cv.Piece((x, y) =>
                {
                    float dx = x - l.x, dy = y - l.y;
                    float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                    return u * u / 256f + v * v / 72f < 1f;
                }, darkLeaf, 5f, (x, y, c) =>
                {
                    float dx = x - l.x, dy = y - l.y;
                    float v = -dx * sa + dy * ca;
                    return Mathf.Abs(v) < 0.9f ? Color.Lerp(c, C(0.62f, 0.86f, 0.56f), 0.5f) : c;
                });
            }

            // Un corail branchu rose, aux polypes clairs.
            Color coral = C(0.96f, 0.50f, 0.58f);
            var branches = new (float x0, float y0, float x1, float y1)[]
            {
                (524f, 416f, 524f, 352f), (524f, 372f, 492f, 320f), (492f, 336f, 472f, 300f), (492f, 336f, 504f, 292f),
                (524f, 360f, 556f, 308f), (556f, 324f, 580f, 292f), (556f, 324f, 544f, 280f), (524f, 352f, 528f, 300f),
            };
            foreach (var br in branches)
            {
                cv.Piece(Capsule(br.x0, br.y0, br.x1, br.y1, 6.8f), coral, 5f,
                    (x, y, c) => N(x / 2, y / 2, 8) > 0.82f ? Color.Lerp(c, Color.white, 0.4f) : c);
            }

            // Un corail en éventail orange.
            cv.Piece((x, y) => Ellipse(392f, 372f, 40f, 36f)(x, y) && y < 400f, C(0.98f, 0.62f, 0.30f), 4f,
                (x, y, c) =>
                {
                    float a = Mathf.Atan2(y - 400f, x - 392f), r = Vector2.Distance(new Vector2(x, y), new Vector2(392f, 400f));
                    return ((int)(a * 24f)) % 2 == 0 || (int)r % 10 < 2 ? Darker(c, 0.82f) : c;
                }, 0.9f);
            cv.Piece(Box(388, 392, 396, 416), C(0.70f, 0.40f, 0.22f), 3f);

            // Une anémone qui ondule.
            for (int t = 0; t < 11; t++)
            {
                float a = Mathf.Lerp(200f, 340f, t / 10f) * Mathf.Deg2Rad + Mathf.Sin(sway + t) * 0.12f;
                cv.Piece(Capsule(820f, 392f, 820f + Mathf.Cos(a) * 28f, 392f + Mathf.Sin(a) * 32f, 4f), C(0.74f, 0.42f, 0.86f), 3f,
                    (x, y, c) => y < 372 ? Color.Lerp(c, C(1f, 0.80f, 0.96f), 0.5f) : c);
            }

            cv.Piece(Ellipse(820f, 400f, 16f, 10f), C(0.56f, 0.30f, 0.66f), 6f, (x, y, c) => (x + y) % 7 == 0 ? Darker(c, 0.85f) : c);

            // Une étoile de mer, piquée de points clairs.
            cv.Piece((x, y) =>
            {
                float dx = x - 320f, dy = (y - 410f) * 1.5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx);
                return r < 8f + 20f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2.5f)), 3f);
            }, C(0.96f, 0.46f, 0.28f), 5f, (x, y, c) => N(x / 2, y / 2, 10) > 0.75f ? Color.Lerp(c, C(1f, 0.86f, 0.62f), 0.6f) : c);

            // Un oursin.
            for (int s = 0; s < 20; s++)
            {
                float a = s / 19f * Mathf.PI;
                cv.Piece(Capsule(600f, 410f, 600f + Mathf.Cos(a) * 18f, 410f - Mathf.Sin(a) * 18f, 1.2f), C(0.20f, 0.14f, 0.30f), 1.5f);
            }

            cv.Piece(Ellipse(600f, 410f, 10f, 7f), C(0.30f, 0.20f, 0.40f), 6f);

            // Le bulleur et sa colonne de bulles.
            cv.Piece(Union(Box(652, 392, 672, 412), Ellipse(662f, 392f, 10f, 4f)), C(0.40f, 0.42f, 0.46f), 4f,
                (x, y, c) => y == 400 || y == 404 ? Darker(c, 0.8f) : c);
            for (int b = 0; b < 9; b++)
            {
                float y = 380f - ((b * 40 + frame * 12) % 290);
                float r = 4f + (b % 3) * 1.6f;
                float bx = 662f + Mathf.Sin(y * 0.04f) * 6f;
                cv.Piece(Ellipse(bx, y, r, r), C(0.88f, 0.97f, 1f), r,
                    (x, yy, c) => x < bx - r * 0.3f && yy < y - r * 0.3f ? Color.white : c);
            }

            // Le couvercle et sa lampe à fentes.
            cv.Piece(Box(64, 36, w - 64, 64), WoodLight, 6f, (x, y, c) => y == 48 ? Darker(c, 0.85f) : Grain(x, y, c, 6));
            cv.Piece(Box(w / 2 - 100, 16, w / 2 + 100, 40), Brass, 6f, (x, y, c) => (x % 14) < 3 && y > 22 && y < 34 ? Darker(c, 0.7f) : c);
            cv.Piece(Box(w / 2 - 88, 36, w / 2 + 88, 44), C(1f, 0.96f, 0.78f), 3f);
            return cv.Finish(C(0.20f, 0.13f, 0.09f), 0.4f);
        }


        /// <summary>L'oeuf de poisson : une perle d'ambre translucide, deux points d'yeux, le petit poisson enroulé dedans.</summary>
        public static Color[,] Egg()
        {
            const int s = 20;
            var cv = new VolumeCanvas(s, s);
            cv.Piece(Ellipse(10f, 10.5f, 8f, 8.5f), C(1f, 0.70f, 0.34f), 6f,
                (x, y, c) =>
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(10f, 10.5f));
                    return d > 6.5f ? Color.Lerp(c, C(1f, 0.86f, 0.62f), 0.4f) : c;   // membrane plus claire au bord
                });
            cv.Piece((x, y) => Mathf.Abs(Vector2.Distance(new Vector2(x, y), new Vector2(10f, 11f)) - 3.4f) < 0.9f && !(x > 10f && y < 11f), C(0.94f, 0.58f, 0.32f), 1f);   // l'embryon enroulé
            cv.Dot(12, 9, C(0.10f, 0.08f, 0.12f));
            cv.Dot(13, 10, C(0.10f, 0.08f, 0.12f));
            cv.Piece(Ellipse(6.5f, 6.5f, 1.8f, 1.4f), C(1f, 0.98f, 0.92f), 1f);                       // reflet
            return cv.Finish(C(0.62f, 0.34f, 0.14f), 0.25f);
        }

        /// <summary>L'alevin : minuscule, presque transparent, de gros yeux et son sac de vitellus sous le ventre ; la queue frétille.</summary>
        public static Color[,] Fry(int frame)
        {
            const int w = 28, h = 14;
            var cv = new VolumeCanvas(w, h);
            float flick = frame % 2 == 0 ? -1.5f : 1.5f;
            cv.Piece((x, y) => x > 1 && x < 8 && Mathf.Abs(y - 7f - flick * (8 - x) / 7f) < (8 - x) * 0.55f + 0.5f, C(0.80f, 0.90f, 0.92f, 0.65f), 1f);   // queue
            cv.Piece(Capsule(7f, 7f, 21f, 7f, 2.6f), C(0.78f, 0.90f, 0.92f, 0.75f), 2f);
            cv.Piece(Ellipse(17f, 9.2f, 3.4f, 2.4f), C(1f, 0.72f, 0.36f), 2f);                       // vitellus
            cv.Piece(Ellipse(22.5f, 6f, 2.6f, 2.6f), C(0.10f, 0.12f, 0.16f), 2f);                    // gros oeil
            cv.Dot(23, 5, C(0.92f, 0.96f, 1f));
            return cv.Finish(C(0.30f, 0.44f, 0.50f), 0.35f);
        }
    }
}
