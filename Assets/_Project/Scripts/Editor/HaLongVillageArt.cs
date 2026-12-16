using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure les habitants de la baie d'Ha Long, en volume (32 px par case) : barque-panier de la marchande (fond chargé de
    /// fruits, puis bord tressé qui passe devant elle), buffles, brûle-encens du temple, cerf-volant, lanternes de la passerelle
    /// et lanternes-lotus de la fête. Profils tête vers la droite, y depuis le haut.
    /// </summary>
    public static class HaLongVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color GroundShadow = C(0.05f, 0.10f, 0.06f, 0.26f);
        private static readonly Color Ink = C(0.16f, 0.10f, 0.08f);
        private static readonly Color Silk = C(0.86f, 0.20f, 0.16f);
        private static readonly Color Gold = C(0.96f, 0.76f, 0.30f);

        public static readonly Vector2 BoatPivot = new Vector2(0.5f, 10f / 60f);
        /// <summary>Le fond de la barque se trie juste derrière la marchande : pivot 12 px plus haut que le bord.</summary>
        public static readonly Vector2 BoatBackPivot = new Vector2(0.5f, 22f / 60f);
        public static readonly Vector2 BuffaloPivot = new Vector2(0.5f, 4f / 56f);
        public static readonly Vector2 BurnerPivot = new Vector2(0.5f, 4f / 60f);
        public static readonly Vector2 LanternPivot = new Vector2(6f / 28f, 2f / 60f);

        /// <summary>Barque-panier 88×60. <paramref name="front"/> faux : l'intérieur et les fruits ; vrai : le bord tressé, devant la marchande.</summary>
        public static Color[,] MarketBoat(bool front)
        {
            var cv = new VolumeCanvas(88, 60);
            Color weave = C(0.62f, 0.42f, 0.22f);
            if (front)
            {
                cv.Piece((x, y) => y > 33f && Ellipse(44f, 33f, 40f, 20f)(x, y) && !Ellipse(44f, 32f, 36.5f, 9.5f)(x, y), weave, 6f, (x, y, c) =>
                    ((x + y) / 4 + (x - y + 200) / 4) % 2 == 0 ? Darker(c, 0.82f) : Darker(c, 1.06f));
                cv.Piece((x, y) => y > 31f && Ellipse(44f, 32f, 41f, 12.5f)(x, y) && !Ellipse(44f, 31.5f, 37f, 9.5f)(x, y), C(0.80f, 0.60f, 0.34f), 2f,
                    (x, y, c) => x % 6 == 0 ? Darker(c, 0.7f) : c);
                return cv.Finish(Ink, 0.5f);
            }

            cv.Piece(Ellipse(44f, 32f, 41f, 12.5f), C(0.80f, 0.60f, 0.34f), 2f, (x, y, c) => x % 6 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece(Ellipse(44f, 32.5f, 37f, 10f), C(0.34f, 0.22f, 0.13f), 2f);

            // Fruits du dragon, mangues, citrons verts, pastèque : en tas de chaque côté, la place du milieu pour elle.
            void Fruit(float x, float y, float r, Color skin, bool leaf = false)
            {
                cv.Piece(Ellipse(x, y, r, r * 0.9f), skin, r * 0.8f);
                if (leaf) cv.Piece(Union(Capsule(x, y - r, x - 2f, y - r - 3f, 0.8f), Capsule(x + 1f, y - r, x + 3f, y - r - 2.5f, 0.8f)), C(0.46f, 0.70f, 0.30f), 0.8f);
            }

            foreach ((float x, float y) in new[] { (14f, 30f), (22f, 28f), (30f, 29f), (18f, 24f), (26f, 23.5f) }) Fruit(x, y, 4.4f, C(0.90f, 0.28f, 0.48f), true);
            foreach ((float x, float y) in new[] { (60f, 29f), (68f, 30f), (75f, 31f), (64f, 24.5f), (71.5f, 25.5f) }) Fruit(x, y, 4.2f, C(0.98f, 0.70f, 0.24f));
            foreach ((float x, float y) in new[] { (12f, 36f), (18f, 37f), (24f, 38f) }) Fruit(x, y, 2.8f, C(0.54f, 0.76f, 0.28f));
            cv.Piece(Ellipse(70f, 36f, 7f, 4.6f), C(0.24f, 0.50f, 0.26f), 3.5f, (x, y, c) => x % 4 == 0 ? Darker(c, 0.66f) : c);
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Buffle d'eau 80×56 : 0 = debout, 1 = il broute, 2 et 3 = pas de marche.</summary>
        public static Color[,] Buffalo(int pose)
        {
            var cv = new VolumeCanvas(80, 56);
            Color hide = C(0.40f, 0.38f, 0.40f), dark = C(0.18f, 0.16f, 0.18f), pale = C(0.64f, 0.59f, 0.56f), horn = C(0.74f, 0.68f, 0.58f);
            bool graze = pose == 1;
            float step = pose == 2 ? 2.5f : pose == 3 ? -2.5f : 0f;
            void Leg(float x, float swing, float light) =>
                cv.Piece(Capsule(x, 34f, x + swing, 49f, 2.7f), Darker(hide, light), 2.4f, (px, py, c) => py >= 48 ? dark : py >= 42 ? Color.Lerp(c, pale, 0.45f) : c);

            Leg(21f, -step, 0.72f);
            Leg(46f, step, 0.72f);
            cv.Piece(Capsule(9f, 20f, 6f, 36f, 1.1f), Darker(hide, 0.85f), 1f);
            cv.Piece(Ellipse(6f, 38f, 1.8f, 3.2f), dark, 1.5f);
            cv.Piece(Union(Capsule(19f, 26f, 45f, 26f, 11.5f), Ellipse(45f, 23f, 10f, 10f), Ellipse(16f, 25f, 8f, 9f)), hide, 8f,
                (x, y, c) => (x * 7 + y * 11) % 19 == 0 ? Darker(c, 0.88f) : c);
            Leg(15f, step, 0.96f);
            Leg(51f, -step, 0.96f);

            float hx = graze ? 63f : 63f, hy = graze ? 40f : 22f;
            cv.Piece(Capsule(51f, 24f, hx - 4f, hy - 1f, 6f), hide, 5f);
            cv.Piece(Union(Capsule(hx - 2f, hy - 4f, hx - 11f, hy - 8f, 2f), Capsule(hx - 11f, hy - 8f, hx - 19f, hy - 5f, 1.4f)), Darker(horn, 0.72f), 1.6f);   // corne du fond
            cv.Piece(Union(Ellipse(hx, hy, 6f, 5.4f), Capsule(hx + 2f, hy + 2f, hx + 7f, hy + 5f, 3.6f)), hide, 4.5f);
            cv.Piece(Ellipse(hx + 8.6f, hy + 6f, 3f, 2.8f), dark, 2f);
            cv.Piece(Capsule(hx - 4f, hy + 1f, hx - 10f, hy + 3f, 1.8f), Darker(hide, 0.82f), 1.5f);
            cv.Piece(Union(Capsule(hx - 1f, hy - 4f, hx - 9f, hy - 11f, 2.1f), Capsule(hx - 9f, hy - 11f, hx - 18f, hy - 10f, 1.4f)), horn, 1.8f,
                (x, y, c) => x % 4 == 0 ? Darker(c, 0.8f) : c);                                                                   // grande corne en croissant
            cv.Dot((int)hx + 2, (int)hy - 1, C(0.06f, 0.05f, 0.05f));
            cv.Dot((int)hx + 2, (int)hy, C(0.06f, 0.05f, 0.05f));
            return VolumeLakeArt.Glaze(cv.Finish(C(0.10f, 0.08f, 0.10f), 0.5f), Ellipse(34f, 51f, 26f, 3f), GroundShadow);
        }

        /// <summary>Brûle-encens de bronze 40×60, trois bâtons rougeoyants : <paramref name="frame"/> 0 à 3, la fumée monte.</summary>
        public static Color[,] IncenseBurner(int frame)
        {
            var cv = new VolumeCanvas(40, 60);
            Color bronze = C(0.56f, 0.42f, 0.22f);
            foreach (float x in new[] { 12f, 20f, 28f }) cv.Piece(Capsule(x, 46f, x + (x - 20f) * 0.2f, 55f, 1.8f), Darker(bronze, 0.8f), 1.6f);
            foreach (float s in new[] { -1f, 1f }) cv.Piece((x, y) => Ellipse(20f + s * 14f, 34f, 3.6f, 5f)(x, y) && !Ellipse(20f + s * 14f, 34f, 1.6f, 2.8f)(x, y), bronze, 1.4f);
            cv.Piece((x, y) => Ellipse(20f, 40f, 14f, 9.5f)(x, y) && y > 34f, bronze, 5f, (x, y, c) => y == 41 ? Darker(c, 1.35f) : (x / 3) % 2 == 0 && y > 42 && y < 46 ? Darker(c, 0.76f) : c);
            cv.Piece(Ellipse(20f, 34f, 14f, 3.6f), Darker(bronze, 1.15f), 1.5f);
            cv.Piece(Ellipse(20f, 34f, 11.5f, 2.4f), C(0.80f, 0.76f, 0.70f), 1f);
            foreach (float x in new[] { 15f, 20f, 25f })
            {
                cv.Piece(Capsule(x, 33f, x + (x - 20f) * 0.3f, 24f, 0.6f), C(0.76f, 0.28f, 0.22f), 0.5f);
                cv.Dot(Mathf.RoundToInt(x + (x - 20f) * 0.3f), 23, C(1f, 0.62f, 0.24f));
            }

            Color[,] p = cv.Finish(Ink, 0.5f);
            for (int k = 0; k < 4; k++)
            {
                float t = (k + frame / 4f) / 4f, r = 1.4f + t * 2.4f;
                p = VolumeLakeArt.Glaze(p, Ellipse(20f + Mathf.Sin(t * 7f) * 3f, 22f - t * 20f, r, r * 0.8f), C(0.94f, 0.94f, 0.96f, 0.5f * (1f - t)));
            }

            return VolumeLakeArt.Glaze(p, Ellipse(20f, 56f, 13f, 2f), GroundShadow);
        }

        /// <summary>Cerf-volant 64×72 : une tête de dragon, ailes rouges et dorées, longue queue de rubans qui ondule (<paramref name="frame"/> 0 à 3).</summary>
        public static Color[,] Kite(int frame)
        {
            var cv = new VolumeCanvas(64, 72);
            float phase = frame * Mathf.PI * 0.5f;
            for (int i = 9; i >= 0; i--)
            {
                float t = i / 9f, x = 32f + Mathf.Sin(t * 6f + phase) * (1f + t * 7f), y = 36f + t * 32f;
                cv.Piece(Ellipse(x, y, 4.4f - t * 2.4f, 2.8f - t), i % 2 == 0 ? Silk : Gold, 1.6f);
            }

            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece((x, y) =>
                {
                    float u = (x - 32f) * s / 28f;
                    return u > 0f && u < 1f && y > 14f + u * 6f && y < 34f - u * 8f + Mathf.Sin(u * 12f) * 1.6f;
                }, Silk, 1.6f, (x, y, c) =>
                {
                    float u = Mathf.Abs(x - 32f) / 28f;
                    return u > 0.82f ? Gold : Mathf.Abs(u - 0.5f) < 0.1f ? C(0.22f, 0.46f, 0.70f) : (int)(u * 20f) % 4 == 0 ? Darker(c, 0.8f) : c;
                });
                cv.Piece(Capsule(32f + s * 4f, 12f, 32f + s * 9f, 4f, 1.3f), Gold, 1f);
            }

            cv.Piece(Union(Ellipse(32f, 20f, 9f, 9.5f), Ellipse(32f, 28f, 6f, 5f)), Gold, 4f);
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Ellipse(32f + s * 4f, 18f, 2.8f, 3f), Color.white, 1.4f);
                cv.Piece(Ellipse(32f + s * 3.5f, 18.6f, 1.2f, 1.5f), Ink, 0.6f);
            }

            cv.Piece(Ellipse(32f, 29f, 4f, 1.8f), Silk, 1f);
            return cv.Finish(C(0.30f, 0.08f, 0.06f), 0.5f);
        }

        /// <summary>Lanterne de soie 28×60 à son poteau de bambou, sur la passerelle : éteinte ou allumée.</summary>
        public static Color[,] Lantern(bool lit)
        {
            var cv = new VolumeCanvas(28, 60);
            cv.Piece(Capsule(6f, 8f, 6f, 57f, 1.7f), C(0.72f, 0.66f, 0.34f), 1.5f, (x, y, c) => y % 11 == 0 ? Darker(c, 0.6f) : c);
            cv.Piece(Capsule(6f, 9f, 20f, 8f, 1.1f), C(0.62f, 0.54f, 0.28f), 1f);
            cv.Piece(Capsule(19f, 9f, 19f, 13f, 0.5f), Ink, 0.5f);
            cv.Piece(Ellipse(19f, 21f, 7.6f, 7.4f), lit ? C(1f, 0.36f, 0.20f) : Darker(Silk, 0.66f), 5f, (x, y, c) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(19f, 22f)) / 7f;
                Color k = lit ? Color.Lerp(C(1f, 0.90f, 0.52f), c, Mathf.Clamp01(d)) : c;
                return Mathf.Abs(Mathf.Abs(x - 19f) - 4f) < 0.6f || Mathf.Abs(x - 19f) < 0.6f ? Darker(k, 0.86f) : k;
            }, 0.8f, lit ? 0.85f : 0.42f);
            cv.Piece(Union(Box(15.5f, 12f, 22.5f, 15f), Box(15.5f, 27f, 22.5f, 30f)), Gold, 1f);
            cv.Piece(Capsule(19f, 30f, 19f, 37f, 0.9f), Gold, 0.8f);
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Lanterne-lotus 24×20 qui flotte sur la baie le soir de la fête.</summary>
        public static Color[,] LotusLantern(int tint)
        {
            var cv = new VolumeCanvas(24, 20);
            Color petal = tint == 0 ? C(0.98f, 0.56f, 0.70f) : tint == 1 ? C(1f, 0.72f, 0.36f) : C(0.96f, 0.92f, 0.98f);
            cv.Piece(Ellipse(12f, 15f, 10f, 3.4f), C(0.28f, 0.56f, 0.34f), 1.4f);
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Capsule(12f + s * 3f, 14f, 12f + s * 8f, 9.5f, 2.3f), Darker(petal, 0.9f), 2f, null, 0.8f, 0.8f);
                cv.Piece(Capsule(12f + s * 1.5f, 14f, 12f + s * 4.5f, 7f, 2.4f), petal, 2f, null, 0.8f, 0.85f);
            }

            cv.Piece(Ellipse(12f, 11f, 2.6f, 4.6f), C(1f, 0.94f, 0.62f), 2f, null, 0.9f, 1f);
            return cv.Finish(C(0.34f, 0.16f, 0.20f), 0.45f);
        }
    }
}
