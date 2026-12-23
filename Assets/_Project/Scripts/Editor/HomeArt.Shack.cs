using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La cabane de Naar, sur la Côte des Squelettes (modèle <see cref="DarkShack"/>), la seule pièce lugubre du jeu : tôle rouillée
    /// couverte de traits comptés, fenêtre condamnée, voiles vides pendus à des crochets, crâne d'oryx, photos aux visages grattés,
    /// bocaux, lit fait d'une longue caisse, poupée tournée vers le coin, traces de pas qui entrent dans le mur. Une seule bougie,
    /// sur un crâne : l'obscurité vient de la lumière du jeu, pas du dessin. Tout y bouge un peu : ombres,
    /// voiles, yeux des bocaux ; et quand la bougie faiblit, ce qui ne devrait pas bouger bouge aussi.
    /// </summary>
    public static partial class HomeArt
    {
        public const int DarkShack = 10;

        /// <summary>La flamme de la bougie, sur l'image de la pièce (y depuis le haut).</summary>
        public static readonly Vector2 ShackFlame = new Vector2(144f, 78f);

        private static readonly Color OldBone = C(0.84f, 0.79f, 0.66f);
        private static readonly Color Void = C(0.05f, 0.04f, 0.05f);
        private static readonly Color DrySand = C(0.76f, 0.66f, 0.50f);
        private static readonly Color GreyWood = C(0.42f, 0.36f, 0.31f);

        /// <summary>La flamme qui danse (calque rapide).</summary>
        private static void ShackCandle(VolumeCanvas cv, int frame) => ShackFlameAt(cv, frame, 1f);

        /// <summary>La flamme : <paramref name="life"/> de 0 (presque morte) à 1 (haute).</summary>
        private static void ShackFlameAt(VolumeCanvas cv, int frame, float life)
        {
            float s = Mathf.Sin(frame * Mathf.PI * 0.5f), h = 0.35f + 0.65f * life;
            cv.Piece(Union(Ellipse(144f + s * 0.5f, 80f - 1.5f * h, 2.8f * h, 3.8f * h), Capsule(144f + s * 0.4f, 79f - 2f * h, 144f + s * 1.8f, 80f - (9f + s) * h, 1.1f * h)), C(1f, 0.62f, 0.20f), 1f,
                (x, y, c) => y > 77 && Mathf.Abs(x - 144) < 2 ? C(1f, 0.96f, 0.74f) : y > 74 ? C(1f, 0.82f, 0.36f) : c, 0f);
        }

        /// <summary>La flamme presque éteinte, quand un souffle passe.</summary>
        public static Color[,] DyingFlame(int frame) => ShackLayer(cv => ShackFlameAt(cv, frame, 0f));

        private static Color[,] ShackLayer(System.Action<VolumeCanvas> draw)
        {
            var cv = new VolumeCanvas(Width, Height);
            draw(cv);
            return cv.Finish(C(0.10f, 0.08f, 0.08f), 0.3f);
        }

        private static readonly (float X, float Length, Color Cloth)[] ShackVeils =
        {
            (232f, 78f, C(0.30f, 0.33f, 0.43f)), (251f, 86f, C(0.40f, 0.30f, 0.25f)), (270f, 74f, C(0.31f, 0.22f, 0.27f)),
        };

        /// <summary>Les os et les voiles qui se balancent alors qu'il n'y a pas de vent, les yeux des bocaux qui tournent (calque lent).</summary>
        private static void ShackBones(VolumeCanvas cv, int frame)
        {
            float turn = frame * Mathf.PI * 2f / SlowFrames;
            foreach ((float x, float length, float phase) in new[] { (104f, 25f, 0f), (113f, 34f, 1.2f), (122f, 22f, 2.6f) })
            {
                float end = x + Mathf.Sin(turn + phase) * 2.6f;
                cv.Piece(Capsule(x, 6f, end, length, 0.35f), C(0.56f, 0.48f, 0.36f), 0.3f, null, 0f);
                cv.Piece(Union(Capsule(end, length, end, length + 8f, 1f), Ellipse(end - 1.2f, length, 1.3f, 1.2f), Ellipse(end + 1.2f, length, 1.3f, 1.2f),
                    Ellipse(end - 1.2f, length + 8f, 1.3f, 1.2f), Ellipse(end + 1.2f, length + 8f, 1.3f, 1.2f)), OldBone, 1f);
            }

            // Les voiles vides, pendus à leurs crochets comme s'il y avait quelqu'un dedans.
            for (int k = 0; k < ShackVeils.Length; k++)
            {
                (float x0, float length, Color cloth) = ShackVeils[k];
                float sway = Mathf.Sin(turn + k * 1.9f) * 2f;
                cv.Piece(Capsule(x0, 17f, x0, 21f, 0.8f), C(0.60f, 0.60f, 0.62f), 0.6f);
                cv.Piece((x, y) =>
                {
                    if (y < 21f || y > length + Mathf.Sin(x * 0.9f) * 2f) return false;
                    float half = y < 27f ? 2f + (y - 21f) * 0.8f : y < 42f ? 6.8f : 7.4f + (y - 42f) * 0.03f;
                    return Mathf.Abs(x - x0 - sway * (y - 21f) / 60f) < half;
                }, cloth, 3f, (x, y, c) => y > 40 && (Mathf.RoundToInt(x - x0 - sway * (y - 21f) / 60f) + 20) % 5 == 0 ? Darker(c, 0.68f) : c);
                cv.Piece(Union(Capsule(x0 - 3f, 33f, x0 + 3f, 33f, 1.4f), Capsule(x0 - 1.4f, 35f, x0 + 1.4f, 35f, 1f)), Void, 0.4f, null, 0f);
            }

            // Les bocaux de l'étagère ; les gros yeux regardent ailleurs, puis par ici.
            Vector2[] looks = { Vector2.zero, new Vector2(-1.6f, 0.4f), new Vector2(-1.6f, 0.4f), new Vector2(0f, 1.2f), new Vector2(1.5f, 0f), new Vector2(1.5f, 0f) };
            foreach ((float jx, int kind) in new[] { (204f, 0), (220f, 1), (237f, 2), (254f, 0), (271f, 1) })
            {
                cv.Piece(Box(jx - 6f, 71f, jx + 6f, 89f), kind == 0 ? C(0.37f, 0.45f, 0.28f) : kind == 1 ? C(0.45f, 0.38f, 0.22f) : C(0.30f, 0.40f, 0.42f), 2.6f, (x, y, c) => x < jx - 3f && y > 74 && y < 82 ? Darker(c, 1.5f) : c);
                cv.Piece(Box(jx - 6.5f, 68f, jx + 6.5f, 72f), C(0.36f, 0.28f, 0.22f), 1.2f);
                if (kind == 0)
                {
                    // Un poisson réduit à ses arêtes, qui monte et descend.
                    int bob = frame % 6 < 3 ? 0 : 1;
                    for (int y = 75; y < 88; y++)
                    {
                        int half = y < 78 ? 1 : y == 79 || y == 81 ? 3 : y == 83 ? 2 : y == 86 ? 1 : y == 87 ? 2 : 0;
                        for (int i = -half; i <= half; i++) cv.Dot((int)jx + i, y - bob, y == 76 && i == 0 ? Void : OldBone);
                    }
                }
                else if (kind == 1)
                {
                    Vector2 look = looks[(frame + (jx > 250f ? 1 : 0)) % looks.Length];
                    float px = jx + look.x, py = 81f + look.y;
                    cv.Piece(Ellipse(jx, 81f, 4.4f, 4.2f), C(0.88f, 0.86f, 0.74f), 1.8f, (x, y, c) => Ellipse(px, py, 1.3f, 1.3f)(x, y) ? Void : Ellipse(px, py, 2.5f, 2.5f)(x, y) ? C(0.72f, 0.54f, 0.18f) : c, 0f);
                }
                else
                {
                    // Des dents.
                    for (int k = 0; k < 7; k++) cv.Piece((x, y) => Mathf.Abs(x - (jx - 3.6f + (k % 4) * 2.4f)) < 1.2f - (y - (80f + k / 4 * 4f)) * 0.3f && y > 80f + k / 4 * 4f && y < 84f + k / 4 * 4f, OldBone, 0.5f, null, 0f);
                }
            }
        }

        public const int ShadowFrames = 6;

        /// <summary>Les ombres que la bougie jette au mur et au sol, plus grandes que les choses et qui bougent avec la flamme : noir transparent.</summary>
        public static Color[,] ShackShadows(int frame)
        {
            float turn = frame * Mathf.PI * 2f / ShadowFrames, sway = Mathf.Sin(turn) * 3f, grow = 1.35f + Mathf.Sin(turn * 2f + 1f) * 0.06f;
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    float dark = 0f;
                    if (y > 7 && y < WallBottom - 4)
                    {
                        // Le crâne et ses cornes, agrandis derrière lui.
                        float u = (x - 146f - sway * (62f - y) / 40f) / grow + 146f, v = 66f - (66f - y) / grow;
                        if (OryxShape(u, v) && !OryxShape(x, y)) dark = 0.5f;
                        // Trois silhouettes derrière les voiles, penchées.
                        foreach ((float x0, float length, Color _) in ShackVeils)
                        {
                            float w = (x - x0 - 9f - sway * 0.8f - (y - 21f) * 0.05f) / 1.15f;
                            if (y > 19f && y < 67f && Mathf.Abs(w) < (y < 30f ? 2f + (y - 19f) * 0.5f : 7.4f)) dark = Mathf.Max(dark, 0.42f);
                        }
                    }
                    else if (y > 126 && y < 214)
                    {
                        // La caisse à la bougie, son ombre s'étale vers nous.
                        float half = 24f + (y - 126f) * 0.5f, edge = Mathf.Abs(x - 144f - sway * (y - 126f) / 50f);
                        if (edge < half) dark = 0.42f * Mathf.Clamp01((214f - y) / 60f);
                    }

                    p[x, Height - 1 - y] = new Color(0f, 0f, 0f, dark);
                }
            }

            return p;
        }

        private static bool OryxShape(float x, float y)
        {
            if (y > 34f && y < 62f) return Mathf.Abs(x - 146f) < (y < 44f ? 7f : 7f - (y - 44f) * 0.24f);
            return y > 8f && y <= 36f && Mathf.Abs(Mathf.Abs(x - 146f) - (3f + (36f - y) * 0.3f)) < 1.7f;
        }

        /// <summary>
        /// Deux yeux pâles entre les planches de la fenêtre. <paramref name="open"/> : 0 = une fente, 1 = mi-clos, 2 = grands ouverts ;
        /// <paramref name="look"/> : -1 = vers la gauche, 0 = vers nous, 1 = vers la droite.
        /// </summary>
        public static Color[,] WatchingEyes(int open, int look) => ShackLayer(cv =>
        {
            foreach (float x in new[] { 187f, 200f })
            {
                float ry = open == 0 ? 0.7f : open == 1 ? 1.6f : 3f;
                cv.Piece(Ellipse(x + look, 41f, 3.6f, ry), C(0.92f, 0.93f, 0.76f), 0.6f, (px, py, c) => open > 0 && Mathf.Abs(px + 0.5f - x - look * 3f) < 1.1f && Mathf.Abs(py + 0.5f - 41f) < 1.6f ? Void : c, 0f, 0.95f);
            }
        });

        /// <summary>Dans le noir, le voile du milieu n'est plus vide : deux petites lueurs dans sa fente.</summary>
        public static Color[,] VeilEyes() => ShackLayer(cv =>
        {
            foreach (float x in new[] { 249f, 253f }) cv.Piece(Ellipse(x, 33f, 1.1f, 0.9f), C(0.96f, 0.86f, 0.56f), 0.4f, null, 0f, 0.95f);
        });

        /// <summary>La poupée, la tête tournée vers nous : visage de toile, boutons noirs, bouche cousue.</summary>
        public static Color[,] DollTurned() => ShackLayer(cv =>
        {
            cv.Piece(Ellipse(253f, 164f, 6.4f, 6.4f), C(0.25f, 0.18f, 0.15f), 2.4f);
            cv.Piece(Ellipse(253f, 165f, 5f, 4.8f), C(0.80f, 0.72f, 0.58f), 2f);
            foreach (float x in new[] { 251f, 255f }) cv.Piece(Ellipse(x, 164f, 1.3f, 1.3f), Void, 0.4f, null, 0f);
            for (int x = 250; x <= 255; x++) cv.Dot(x, x % 2 == 0 ? 167 : 168, C(0.36f, 0.12f, 0.12f));
        });

        private static void ShackInside(VolumeCanvas cv)
        {
            Color rust = C(0.50f, 0.27f, 0.17f), tin = C(0.42f, 0.38f, 0.36f);
            BackWall(cv, tin, (x, y, c) =>
            {
                float patch = Mathf.PerlinNoise(x * 0.05f + 4.7f, y * 0.06f + 1.9f);
                Color k = patch > 0.56f ? rust : patch > 0.50f ? Color.Lerp(c, rust, 0.5f) : c;
                if (x % 6 == 0) return Darker(k, 0.66f);
                if (x % 6 == 1) return Darker(k, 1.12f);
                return Mathf.PerlinNoise(x * 0.35f, y * 0.04f + 8f) > 0.72f ? Darker(k, 0.7f) : k;   // coulures
            }, C(0.22f, 0.17f, 0.15f));

            System.Func<int, int, Color, Color> boards = Planks(C(0.44f, 0.36f, 0.30f), 14);
            Floor(cv, C(0.35f, 0.28f, 0.24f), (x, y, c) =>
            {
                // Une grande tache sombre, que personne n'a réussi à laver.
                float u = (x - 206f) / 26f, v = (y - 156f) / 13f;
                Color p = boards(x, y, c);
                return u * u + v * v < 1f + Mathf.Sin(Mathf.Atan2(v, u) * 5f) * 0.22f ? Color.Lerp(p, C(0.17f, 0.09f, 0.08f), 0.72f) : p;
            }, -200f, 0f);

            // Poutre du plafond, toiles d'araignée dans les coins.
            cv.Piece(Box(-1, -1, Width + 1, 7), C(0.26f, 0.20f, 0.17f), 2.5f, (x, y, c) => x % 53 < 2 ? Darker(c, 0.6f) : c);
            foreach (float side in new[] { 7f, 281f })
            {
                float d = side < 100f ? 1f : -1f;
                cv.Piece((x, y) =>
                {
                    float u = (x - side) * d, v = y - 7f, r = Mathf.Sqrt(u * u + v * v);
                    if (u < 0f || v < 0f || r > 25f) return false;
                    float a = Mathf.Atan2(v, u) / (Mathf.PI * 0.5f) * 4f;
                    return r % 7f < 0.8f || Mathf.Abs(a - Mathf.Round(a)) * r < 1.6f;
                }, C(0.66f, 0.66f, 0.66f, 0.7f), 0.3f, null, 0f);
            }

            // ---------- Les jours comptés, gravés dans la tôle ----------
            Color scratch = C(0.72f, 0.68f, 0.62f);
            for (int row = 0; row < 4; row++)
            {
                for (int group = 0; group < 5; group++)
                {
                    float gx = 16f + group * 15f, gy = 15f + row * 9f;
                    if (row == 3 && group > 2) continue;
                    for (int k = 0; k < 4; k++)
                    {
                        int x = (int)gx + k * 3, top = (int)gy + (k * 7 + group) % 2;
                        for (int y = top; y < top + 6; y++) cv.Dot(x, y, scratch);
                    }

                    for (int k = -1; k < 12; k++) cv.Dot((int)gx + k, (int)gy + 5 - (k + 1) / 3, scratch);
                }
            }

            // ---------- Le crâne d'oryx, longues cornes droites, au-dessus de la bougie ----------
            foreach (float d in new[] { -1f, 1f }) cv.Piece(Capsule(146f + d * 3f, 36f, 146f + d * 11f, 9f, 1.4f), C(0.20f, 0.17f, 0.16f), 1.4f, (x, y, c) => y % 3 == 0 ? Darker(c, 1.5f) : c);
            cv.Piece((x, y) => y > 34f && y < 62f && Mathf.Abs(x - 146f) < (y < 44f ? 7f : 7f - (y - 44f) * 0.24f), OldBone, 3f, (x, y, c) => (x * 5 + y * 3) % 17 == 0 ? Darker(c, 0.8f) : c);
            foreach (float d in new[] { -1f, 1f })
            {
                cv.Piece(Ellipse(146f + d * 4f, 43f, 2.1f, 2.7f), Void, 0.4f, null, 0f);
                cv.Piece(Ellipse(146f + d * 1.2f, 57f, 0.8f, 2.2f), Void, 0.3f, null, 0f);
            }

            // ---------- La fenêtre condamnée : du noir derrière les planches ----------
            cv.Piece(Box(174, 22, 214, 60), GreyWood, 2f);
            cv.Piece(Box(177, 25, 211, 57), Void, 0.4f);
            foreach ((float a, float b) in new[] { (30f, 27f), (50f, 55f) })
            {
                cv.Piece((x, y) => x > 170f && x < 218f && Mathf.Abs(y - Mathf.Lerp(a, b, (x - 170f) / 48f)) < 4f, C(0.46f, 0.38f, 0.30f), 1.8f, (x, y, c) => (x == 174 || x == 213) ? C(0.16f, 0.15f, 0.16f) : (x + y * 7) % 19 == 0 ? Darker(c, 0.7f) : c);
            }

            cv.Piece(Box(222, 14, 280, 18), C(0.30f, 0.23f, 0.18f), 1.4f);

            // ---------- La longue caisse qui sert de lit : trop étroite, trop bien ajustée ----------
            cv.Piece((x, y) => x > 12f && x < 88f && y > 78f + Mathf.Abs(x - 30f) * 0.07f && y < 116f - Mathf.Abs(x - 30f) * 0.05f, C(0.36f, 0.26f, 0.20f), 3f, (x, y, c) => y % 9 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece((x, y) => x > 17f && x < 83f && y > 83f + Mathf.Abs(x - 30f) * 0.07f && y < 104f - Mathf.Abs(x - 30f) * 0.05f, C(0.13f, 0.10f, 0.10f), 1f);
            cv.Piece((x, y) => x > 34f && x < 81f && y > 86f + Mathf.Abs(x - 30f) * 0.06f && y < 103f - Mathf.Abs(x - 30f) * 0.05f, C(0.40f, 0.37f, 0.37f), 2.4f, (x, y, c) => (x / 4 + y / 4) % 3 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(26f, 93f, 7f, 5f), C(0.62f, 0.57f, 0.50f), 2.4f, (x, y, c) => Ellipse(26f, 93f, 3f, 2.4f)(x, y) ? Darker(c, 0.72f) : c);   // l'oreiller creusé
            foreach (float nx in new[] { 18f, 40f, 62f, 82f }) cv.Piece(Ellipse(nx, 111f - Mathf.Abs(nx - 30f) * 0.05f, 1f, 1f), C(0.66f, 0.66f, 0.66f), 0.5f);

            // ---------- La caisse à la bougie, posée sur un petit crâne, la cire qui a coulé partout ----------
            cv.Piece(Box(120, 104, 168, 126), GreyWood, 2.2f, (x, y, c) => y == 112 || y == 119 || x == 126 || x == 161 ? Darker(c, 0.6f) : c);
            cv.Piece(Box(117, 100, 171, 106), Darker(GreyWood, 1.12f), 1.8f);
            cv.Piece(Union(Ellipse(144f, 98f, 7f, 5f), Box(140, 99, 148, 105)), OldBone, 3f, (x, y, c) => y > 101 && x % 2 == 0 ? Darker(c, 0.6f) : c);
            foreach (float d in new[] { -1f, 1f }) cv.Piece(Ellipse(144f + d * 2.8f, 98.5f, 1.6f, 1.7f), Void, 0.3f, null, 0f);
            cv.Piece(Union(Box(141, 81, 147, 96), Ellipse(144f, 95.5f, 5f, 1.8f), Capsule(140f, 95f, 139f, 101f, 0.9f), Capsule(148.5f, 95f, 149f, 99f, 0.9f)), C(0.90f, 0.85f, 0.70f), 1.6f);
            foreach ((float x, float h) in new[] { (125f, 4f), (130f, 7f), (161f, 5f) })
            {
                cv.Piece(Union(Box(x - 2f, 101f - h, x + 2f, 102f), Ellipse(x, 102f, 3.6f, 1.2f)), C(0.72f, 0.67f, 0.56f), 1.2f);
                cv.Piece(Capsule(x, 100f - h, x, 99f - h, 0.5f), Void, 0.3f, null, 0f);
            }

            // ---------- Les photos de marins, visages grattés ----------
            foreach ((float px, float py) in new[] { (88f, 48f), (106f, 54f) })
            {
                cv.Piece(Box(px, py, px + 13f, py + 16f), C(0.60f, 0.54f, 0.42f), 1f, (x, y, c) =>
                {
                    float u = x - px, v = y - py;
                    if (u < 2f || u > 11f || v < 2f || v > 14f) return c;
                    if (Ellipse(6.5f, 6.4f, 3f, 3f)(u, v)) return (x + y) % 2 == 0 || (x - y + 60) % 3 == 0 ? C(0.92f, 0.90f, 0.84f) : C(0.40f, 0.35f, 0.28f);
                    return v > 9f && Mathf.Abs(u - 6.5f) < 4.5f ? C(0.17f, 0.17f, 0.21f) : C(0.47f, 0.42f, 0.33f);
                });
            }

            // ---------- L'étagère aux bocaux ----------
            cv.Piece(Box(196, 92, 282, 124), C(0.31f, 0.24f, 0.20f), 2.4f, (x, y, c) => (x - 196) % 17 == 0 ? Darker(c, 0.66f) : c);
            cv.Piece(Box(193, 88, 284, 94), C(0.38f, 0.30f, 0.24f), 1.6f);

            // ---------- Le sable qui entre par le coin, et les traces de pas qui vont vers le mur sans revenir ----------
            cv.Piece((x, y) => y > 212f - Mathf.Clamp01((92f - x) / 92f) * 46f + Mathf.Sin(x * 0.12f) * 3f && x < 96f && y < Height, DrySand, 5f, (x, y, c) => (x + y * 3) % 13 == 0 ? Darker(c, 0.86f) : c);
            for (int k = 0; k < 11; k++)
            {
                int fx = 112 - k + (k % 2 == 0 ? -4 : 4), fy = 200 - k * 11;   // jusqu'au pied du mur, entre le lit et la bougie
                foreach (string row in new[] { "0:.xx.", "1:xxxx", "2:xxxx", "3:xxx.", "4:.xx.", "5:.xx.", "6:.xx.", "7:xxx.", "8:.xx." })
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (row[2 + i] == 'x') cv.Dot(fx + (k % 2 == 0 ? i : 3 - i), fy + row[0] - '0', C(0.60f, 0.51f, 0.40f));
                    }
                }
            }

            // ---------- La poupée de chiffon sur sa chaise, tournée vers le coin ----------
            cv.Piece(Union(Box(240, 158, 244, 206), Box(262, 158, 266, 206), Box(240, 184, 266, 190)), C(0.38f, 0.28f, 0.22f), 1.6f);
            cv.Piece(Union(Ellipse(253f, 178f, 6.5f, 8f), Capsule(248f, 175f, 245f, 184f, 1.6f), Capsule(258f, 175f, 261f, 184f, 1.6f)), C(0.50f, 0.27f, 0.26f), 2.6f, (x, y, c) => (x + y) % 6 == 0 ? Darker(c, 0.75f) : c);
            cv.Piece(Ellipse(253f, 164f, 6f, 6f), C(0.25f, 0.18f, 0.15f), 2.4f, (x, y, c) => x % 3 == 0 ? Darker(c, 1.35f) : c);   // on ne voit que ses cheveux
            cv.Piece(Union(Box(238, 170, 268, 173), Box(238, 179, 268, 182)), C(0.42f, 0.31f, 0.24f), 1.2f);

            // ---------- La vertèbre de baleine et la bouée d'un bateau disparu ----------
            cv.Piece(Union(Ellipse(38f, 150f, 13f, 7f), Capsule(20f, 148f, 56f, 148f, 2.4f), Capsule(38f, 150f, 38f, 138f, 2.6f)), OldBone, 3f, (x, y, c) => Ellipse(38f, 149f, 5f, 2.6f)(x, y) ? Darker(c, 0.66f) : (x * 7 + y * 3) % 19 == 0 ? Darker(c, 0.82f) : c);
        }
    }
}
