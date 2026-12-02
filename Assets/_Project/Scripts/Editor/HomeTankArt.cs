using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le petit aquarium de la maison : le meuble et son bac dans la pièce (en volume, 32 px par case), la vue en gros plan
    /// (480×270, affichée à 4 pixels d'écran par pixel, comme la longue-vue du phare), l'oeuf de poisson et l'alevin.
    /// </summary>
    public static class HomeTankArt
    {
        public const int CabinetWidth = 56;
        public const int CabinetHeight = 60;
        public const int ViewWidth = 480;
        public const int ViewHeight = 270;
        public const int Frames = 4;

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

        /// <summary>Le gros plan : le bac vu de face, la tapisserie de la maison autour, le meuble dessous.</summary>
        public static Color[,] CloseUp(int frame)
        {
            const int w = ViewWidth, h = ViewHeight;
            var cv = new VolumeCanvas(w, h);
            Color paper = C(0.83f, 0.89f, 0.80f);
            // Le mur derrière, en papier peint à feuilles (le même que la pièce, plus gros), un peu dans l'ombre.
            cv.Piece(Box(-1, -1, w + 1, h + 1), paper, 1f,
                (x, y, c) =>
                {
                    Color band = (x / 36) % 2 == 0 ? c : Darker(c, 0.95f);
                    bool motif = x % 36 >= 16 && x % 36 <= 19 && (y % 42 >= 18 && y % 42 <= 23);
                    Color tone = motif ? C(0.55f, 0.72f, 0.56f) : band;
                    return Color.Lerp(tone, Darker(tone, 0.62f), Mathf.Clamp01((Mathf.Abs(x - w / 2f) - 150f) / 120f));
                });
            // Le meuble, dessous.
            cv.Piece(Box(20, 222, w - 20, h + 2), Wood, 4f, (x, y, c) => x == w / 2 ? Darker(c, 0.7f) : (x * 7 + y * 3) % 41 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece(Box(12, 214, w - 12, 224), WoodLight, 4f);
            cv.Piece(Union(Ellipse(w / 2f - 14f, 246f, 4f, 4f), Ellipse(w / 2f + 14f, 246f, 4f, 4f)), Brass, 3f);

            // Le bac : cadre de bois foncé, l'eau qui s'assombrit vers le fond, les rayons de la lampe qui ondulent.
            cv.Piece(Box(40, 30, w - 40, 216), WoodDark, 5f);
            int top = h - (Water.y + Water.height), bottom = h - Water.y;   // y depuis le haut
            float sway = frame * Mathf.PI * 0.5f;
            cv.Piece(Box(Water.x, top, Water.x + Water.width, bottom), WaterTop, 1f,
                (x, y, c) =>
                {
                    float depth = (y - top) / (float)(bottom - top);
                    Color water = Color.Lerp(WaterTop, WaterLow, depth);
                    float ray = Mathf.Sin((x + y * 0.45f) * 0.045f + sway * 0.5f) + Mathf.Sin((x - y * 0.3f) * 0.07f - sway * 0.3f);
                    if (ray > 1.3f) water = Color.Lerp(water, C(0.86f, 0.97f, 1f), 0.22f * (1f - depth));
                    if (y - top < 6) water = Color.Lerp(water, C(0.90f, 0.98f, 1f), (6 - (y - top)) / 10f);   // la surface
                    return water;
                }, 0.95f);

            // Le sable, ses galets et ses coquillages.
            int sandLine = h - SandTop;
            cv.Piece((x, y) => x > Water.x && x < Water.x + Water.width && y > sandLine + 3f * Mathf.Sin(x * 0.04f) && y < bottom, Sand, 2f,
                (x, y, c) => (x * 5 + y * 7) % 23 == 0 ? Darker(c, 0.82f) : (x * 3 + y * 11) % 31 == 0 ? Color.Lerp(c, Color.white, 0.4f) : c, 0.9f);
            foreach (Vector3 stone in new[] { new Vector3(110f, 204f, 9f), new Vector3(124f, 206f, 6f), new Vector3(352f, 204f, 7f), new Vector3(300f, 207f, 5f) })
            {
                cv.Piece(Ellipse(stone.x, stone.y, stone.z, stone.z * 0.65f), C(0.62f, 0.60f, 0.58f), 3f);
            }

            cv.Piece(Union(Ellipse(232f, 207f, 6f, 3.5f), Box(226, 204, 238, 207)), C(0.96f, 0.80f, 0.74f), 3f,
                (x, y, c) => ((int)x - 226) % 3 == 0 ? Darker(c, 0.85f) : c);                                  // coquillage

            // Une arche de roche à droite, et deux plantes qui ondulent à gauche.
            cv.Piece(Union(Ellipse(372f, 194f, 26f, 15f), Ellipse(394f, 200f, 16f, 10f), Ellipse(360f, 182f, 14f, 11f)), C(0.56f, 0.52f, 0.50f), 7f,
                (x, y, c) => (x * 3 + y * 5) % 17 == 0 ? Darker(c, 0.8f) : c);
            for (int k = 0; k < 5; k++)
            {
                float baseX = 78f + k * 9f, height = 70f + (k % 3) * 22f;
                int strand = k;
                // Un ruban d'un seul tenant : il ondule de plus en plus vers le haut, plus large au milieu.
                cv.Piece((x, y) =>
                {
                    float t = (206f - y) / height;
                    if (t < 0f || t > 1f) return false;
                    float cx = baseX + Mathf.Sin(sway + strand + t * 3f) * 6f * t;
                    return Mathf.Abs(x - cx) < 2.2f + Mathf.Sin(t * Mathf.PI) * 1.6f - t * 0.8f;
                }, k % 2 == 0 ? Leaf : Darker(Leaf, 0.82f), 2f, (x, y, c) => (y + strand * 5) % 13 == 0 ? Darker(c, 1.15f) : c, 1f);
            }

            // Un corail branchu rose, un corail en éventail orange, une anémone, une étoile de mer et un oursin.
            Color coral = C(0.96f, 0.50f, 0.58f);
            var branches = new (float x0, float y0, float x1, float y1)[]
            {
                (262f, 208f, 262f, 176f), (262f, 186f, 246f, 160f), (246f, 168f, 236f, 150f), (246f, 168f, 252f, 146f),
                (262f, 180f, 278f, 154f), (278f, 162f, 290f, 146f), (278f, 162f, 272f, 140f), (262f, 176f, 264f, 150f),
            };
            foreach (var br in branches)
            {
                cv.Piece(Capsule(br.x0, br.y0, br.x1, br.y1, 3.4f), coral, 2.5f, (x, y, c) => (x * 7 + y * 5) % 9 == 0 ? Color.Lerp(c, Color.white, 0.35f) : c);
            }

            cv.Piece((x, y) => Ellipse(196f, 186f, 20f, 18f)(x, y) && y < 200f, C(0.98f, 0.62f, 0.30f), 2f,
                (x, y, c) => (((int)(Mathf.Atan2(y - 200f, x - 196f) * 12f)) % 2 == 0) || ((int)Vector2.Distance(new Vector2(x, y), new Vector2(196f, 200f)) % 5 == 0) ? Darker(c, 0.82f) : c, 0.9f);   // éventail
            cv.Piece(Box(194, 196, 198, 208), C(0.70f, 0.40f, 0.22f), 1.5f);
            for (int t = 0; t < 9; t++)
            {
                float a = Mathf.Lerp(200f, 340f, t / 8f) * Mathf.Deg2Rad + Mathf.Sin(sway + t) * 0.12f;
                cv.Piece(Capsule(410f, 196f, 410f + Mathf.Cos(a) * 14f, 196f + Mathf.Sin(a) * 16f, 2f), C(0.74f, 0.42f, 0.86f), 1.5f,
                    (x, y, c) => y < 186f ? Color.Lerp(c, C(1f, 0.80f, 0.96f), 0.5f) : c);                // anémone
            }

            cv.Piece(Ellipse(410f, 200f, 8f, 5f), C(0.56f, 0.30f, 0.66f), 3f);
            cv.Piece((x, y) =>
            {
                float dx = x - 160f, dy = (y - 205f) * 1.5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx);
                return r < 4f + 10f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2.5f)), 3f);
            }, C(0.96f, 0.46f, 0.28f), 2.5f, (x, y, c) => (x + y) % 3 == 0 ? Color.Lerp(c, C(1f, 0.86f, 0.62f), 0.5f) : c);   // étoile de mer
            for (int s = 0; s < 14; s++)
            {
                float a = s / 14f * Mathf.PI;
                cv.Piece(Capsule(300f, 205f, 300f + Mathf.Cos(a) * 9f, 205f - Mathf.Sin(a) * 9f, 0.7f), C(0.20f, 0.14f, 0.30f), 0.8f);   // piquants
            }

            cv.Piece(Ellipse(300f, 205f, 5f, 3.5f), C(0.30f, 0.20f, 0.40f), 3f);                         // oursin

            // Le bulleur et sa colonne de bulles.
            cv.Piece(Union(Box(326, 196, 336, 206), Ellipse(331f, 196f, 5f, 2f)), C(0.40f, 0.42f, 0.46f), 2f);
            for (int b = 0; b < 7; b++)
            {
                float y = 190f - ((b * 24 + frame * 6) % 150);
                float r = 2f + (b % 3) * 0.8f;
                cv.Piece(Ellipse(331f + Mathf.Sin(y * 0.08f) * 3f, y, r, r), C(0.88f, 0.97f, 1f, 0.9f), r,
                    (x, yy, c) => x < 331f + Mathf.Sin(y * 0.08f) * 3f - r * 0.3f && yy < y - r * 0.3f ? Color.white : c);
            }

            // La vitre : deux reflets en biais. Le couvercle, sa lampe.
            cv.Piece((x, y) => x > Water.x && x < Water.x + Water.width && y > top && y < bottom
                && (Mathf.Abs((x - 70f) - (y - top) * 0.5f) < 2f || Mathf.Abs((x - 82f) - (y - top) * 0.5f) < 0.8f) && y < top + 70, C(1f, 1f, 1f, 0.12f), 1f, null, 1f);
            cv.Piece(Box(32, 18, w - 32, 32), WoodLight, 4f, (x, y, c) => y == 24 ? Darker(c, 0.85f) : c);
            cv.Piece(Box(w / 2 - 50, 8, w / 2 + 50, 20), Brass, 4f);
            cv.Piece(Box(w / 2 - 44, 18, w / 2 + 44, 22), C(1f, 0.96f, 0.78f), 1.5f);                   // la lumière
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
