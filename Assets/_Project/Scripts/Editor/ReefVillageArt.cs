using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure les habitants de la Grande Barrière, en volume (32 px par case) : le bassin de soins de la tortue verte, qui
    /// guérit commande après commande (<see cref="Pool"/>), la même tortue rendue à la mer, le crocodile de la crique et le
    /// kookaburra du poste de secours. Y depuis le haut.
    /// </summary>
    public static class ReefVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.07f, 0.12f, 0.14f);
        private static readonly Color Cream = C(0.98f, 0.96f, 0.90f);
        private static readonly Color Rim = C(0.16f, 0.46f, 0.72f);
        private static readonly Color Wood = C(0.66f, 0.44f, 0.26f);

        /// <summary>Étapes du bassin : 0 = tortue blessée, prise dans un filet ; 4 = guérie et relâchée, bassin vide.</summary>
        public const int Stages = 5;
        public const int Frames = 8;
        public const int PoolWidth = 160;
        public const int PoolHeight = 136;
        private const float PoolX = 72f, PoolY = 84f, RadiusX = 60f, RadiusY = 30f;

        /// <summary>
        /// La tortue verte vue de dessus, centrée en (<paramref name="x"/>, <paramref name="y"/>), tournée de <paramref name="angle"/>
        /// (0 = tête à droite) ; <paramref name="stroke"/> (-1 à 1) : le coup de nageoires, <paramref name="health"/> : 0 terne, 1 éclatante.
        /// </summary>
        private static void Turtle(VolumeCanvas cv, float x, float y, float angle, float size, float stroke, float health, bool bandage)
        {
            float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            Vector2 At(float u, float v) => new Vector2(x + (u * cos - v * sin) * size, y + (u * sin + v * cos) * size * 0.86f);
            Vector2 Local(float px, float py)
            {
                float dx = (px - x) / size, dy = (py - y) / (size * 0.86f);
                return new Vector2(dx * cos + dy * sin, -dx * sin + dy * cos);
            }

            Color skin = Color.Lerp(C(0.54f, 0.54f, 0.46f), C(0.52f, 0.62f, 0.34f), health);
            Color shell = Color.Lerp(C(0.42f, 0.40f, 0.34f), C(0.50f, 0.38f, 0.16f), health);
            System.Func<int, int, Color, Color> scales = (px, py, c) => { Vector2 l = Local(px, py); return ((int)(l.x + 60f) / 2 + (int)(l.y + 60f) / 2) % 2 == 0 ? Darker(c, 0.74f) : c; };
            foreach (float s in new[] { -1f, 1f })
            {
                Vector2 a = At(11f, s * 10f), b = At(12f - stroke * 5f, s * 20f), tip = At(4f - stroke * 9f, s * 29f);
                cv.Piece(Union(Capsule(a.x, a.y, b.x, b.y, 4.2f * size), Capsule(b.x, b.y, tip.x, tip.y, 2.8f * size)), skin, 2.4f, scales);
                Vector2 d = At(-14f, s * 9f), e = At(-22f, s * (14f + stroke * 2f));
                cv.Piece(Capsule(d.x, d.y, e.x, e.y, 3f * size), skin, 2f, scales);
                if (bandage && s > 0f)
                {
                    Vector2 g = Vector2.Lerp(a, b, 0.7f), h = Vector2.Lerp(b, tip, 0.35f);
                    cv.Piece(Capsule(g.x, g.y, h.x, h.y, 4.4f * size), Cream, 2f, (px, py, c) => (px + py) % 3 == 0 ? Darker(c, 0.84f) : c);
                    cv.Dot((int)b.x, (int)b.y, C(0.90f, 0.24f, 0.26f));
                }
            }

            Vector2 neck = At(17f, 0f), head = At(24f, 0f);
            cv.Piece(Union(Capsule(neck.x, neck.y, head.x, head.y, 4f * size), Ellipse(head.x, head.y, 5.2f * size, 4.6f * size)), skin, 3f, scales);
            foreach (float s in new[] { -1f, 1f }) { Vector2 eye = At(26f, s * 3.4f); cv.Dot((int)eye.x, (int)eye.y, C(0.05f, 0.05f, 0.06f)); }
            cv.Piece((px, py) => { Vector2 l = Local(px, py); float w = l.x > 0f ? 18f : 20f; return l.x * l.x / (w * w) + l.y * l.y / (14.5f * 14.5f) < 1f; }, shell, 6f, (px, py, c) =>
            {
                Vector2 l = Local(px, py);
                float r = Mathf.Sqrt(l.x * l.x / 380f + l.y * l.y / 210f);
                if (r > 0.88f) return Mathf.Repeat(Mathf.Atan2(l.y, l.x) * 11f / Mathf.PI, 1f) < 0.14f ? Darker(c, 0.6f) : Darker(c, 1.18f);
                bool seam = Mathf.Abs(Mathf.Abs(l.y) - 5f) < 0.7f || (Mathf.Abs(l.y) < 5f ? Mathf.Abs(Mathf.Repeat(l.x + 4f, 8f) - 4f) > 3.4f : Mathf.Abs(Mathf.Repeat(l.x, 8f) - 4f) > 3.4f);
                if (seam) return Darker(c, 0.58f);
                float ray = Mathf.Sin(l.x * 1.9f + l.y * 1.3f);   // les flammes claires des écailles
                return ray > 0.5f ? Color.Lerp(c, C(0.88f, 0.70f, 0.32f), 0.25f + health * 0.35f) : c;
            });
        }

        /// <summary>Le bassin de soins à l'étape <paramref name="stage"/>, image <paramref name="frame"/> (0 à 7).</summary>
        public static Color[,] Pool(int stage, int frame)
        {
            float turn = frame * Mathf.PI * 2f / Frames;
            var cv = new VolumeCanvas(PoolWidth, PoolHeight);

            // Le parasol des sauveteurs, planté derrière (dès l'étape 1) : la tortue est à l'ombre.
            if (stage >= 1)
            {
                cv.Piece(Capsule(126f, 26f, 128f, 80f, 1.4f), Cream, 1.2f);
                cv.Piece((x, y) => y < 30f && Mathf.Pow((x - 126f) / 31f, 2f) + Mathf.Pow((y - 30f) / 22f, 2f) < 1f, C(0.92f, 0.24f, 0.20f), 5f,
                    (x, y, c) => Mathf.Repeat(Mathf.Atan2(30f - y + 6f, x - 126f) * 6f / Mathf.PI, 2f) < 1f ? C(1f, 0.82f, 0.22f) : c);
                cv.Piece(Ellipse(126f, 8f, 1.8f, 2f), Cream, 1f);
            }

            // La paroi, le boudin bleu, l'eau.
            cv.Piece((x, y) => Mathf.Abs(x - PoolX) < RadiusX && y > PoolY && y < PoolY + 14f + RadiusY * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((x - PoolX) / RadiusX, 2f))), C(0.30f, 0.62f, 0.84f), 4f,
                (x, y, c) => (x + 2) % 20 < 2 ? Cream : (x + 2) % 20 == 2 ? Darker(c, 0.7f) : c);
            cv.Piece(Ellipse(PoolX, PoolY, RadiusX + 2f, RadiusY + 2f), Rim, 3f);
            bool full = stage >= 1;
            Color deep = stage == 0 ? C(0.42f, 0.70f, 0.72f) : C(0.20f, 0.66f, 0.80f);
            cv.Piece(Ellipse(PoolX, PoolY + 1f, RadiusX - 4f, RadiusY - 4f), deep, 0.6f, (x, y, c) =>
            {
                if (y < PoolY - 15f + Mathf.Abs(x - PoolX) * 0.14f) return Darker(c, 0.80f);
                float ripple = Mathf.Sin(x * 0.34f + Mathf.Sin(y * 0.5f + turn) * 1.6f + turn) + Mathf.Sin(y * 0.8f - x * 0.12f - turn);
                return ripple > 1.55f ? Color.Lerp(c, Color.white, full ? 0.55f : 0.25f) : c;
            }, 0f);

            // La tortue : au fond et dans son filet, puis pansée, puis qui mange, puis qui tourne dans le bassin.
            if (stage == 0)
            {
                Turtle(cv, 70f, 87f, 0.10f, 0.96f, 0.1f + Mathf.Sin(turn) * 0.08f, 0f, false);
                Color net = C(0.30f, 0.74f, 0.52f);
                for (int nx = 60; nx < 106; nx++)   // le vieux filet, en losanges, serré sur l'avant du corps
                {
                    for (int ny = 62; ny < 112; ny++)
                    {
                        float u = (nx - 84f) / 21f, v = (ny - 88f) / 21f, d = u * u + v * v;
                        if (d > 1f) continue;
                        int sag = (int)(Mathf.Sin(nx * 0.21f) * 2f);
                        bool rope = d > 0.90f && (nx + ny) % 3 > 0;
                        if (rope || (nx + ny + sag + 700) % 9 == 0 || (nx - ny + sag + 700) % 9 == 0) cv.Dot(nx, ny, rope ? Darker(net, 0.7f) : net);
                    }
                }

                foreach ((float fx, float fy) in new[] { (103f, 80f), (99f, 101f) }) cv.Piece(Ellipse(fx, fy, 2.6f, 2.4f), C(0.96f, 0.56f, 0.20f), 1.6f);   // deux flotteurs
            }
            else if (stage == 1) Turtle(cv, 70f, 86f, 0.06f, 0.96f, Mathf.Sin(turn) * 0.2f, 0.35f, true);
            else if (stage == 2)
            {
                Turtle(cv, 66f + Mathf.Sin(turn), 86f, 0f, 0.96f, Mathf.Sin(turn) * 0.45f, 0.7f, true);
                foreach ((float lx, float ly) in new[] { (101f, 82f), (106f, 88f), (98f, 92f), (110f, 81f) }) cv.Piece(Ellipse(lx + Mathf.Sin(turn + lx) * 0.8f, ly, 4f, 2.4f), C(0.44f, 0.80f, 0.32f), 1.4f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 1.25f) : c);
            }
            else if (stage == 3)
            {
                Turtle(cv, PoolX + Mathf.Cos(turn) * 17f, PoolY + 2f + Mathf.Sin(turn) * 4f, Mathf.Atan2(Mathf.Cos(turn) * 0.55f, -Mathf.Sin(turn)), 0.86f, Mathf.Sin(turn * 2f) * 0.9f, 1f, false);
            }

            // Autour : seau, ardoise de la soigneuse, salades de mer.
            cv.Piece((x, y) => y > 104f && y < 122f && Mathf.Abs(x - 142f) < 9f - (y - 104f) * 0.16f, C(0.98f, 0.78f, 0.22f), 3f, (x, y, c) => y == 108 ? Darker(c, 0.74f) : c);
            cv.Piece(Ellipse(142f, 104f, 9f, 2.8f), stage >= 2 ? C(0.40f, 0.74f, 0.32f) : C(0.42f, 0.76f, 0.88f), 1f, (x, y, c) => (x * 3 + y) % 4 == 0 ? Darker(c, 1.2f) : c);
            foreach (float lx in new[] { 8f, 26f }) cv.Piece(Capsule(lx + (lx < 10f ? 2f : -2f), 96f, lx, 126f, 1.3f), Wood, 1.2f);
            cv.Piece(Box(3, 94, 31, 116), Wood, 1.6f);
            cv.Piece(Box(5, 96, 29, 114), C(0.16f, 0.26f, 0.24f), 0.4f);
            for (int k = 0; k < 4; k++)   // quatre coches à la craie : une par étape
            {
                int kx = 8 + k * 5;
                for (int d = 0; d < 3; d++) cv.Dot(kx + d, 111, C(0.54f, 0.62f, 0.60f));
                if (k < stage) { cv.Dot(kx, 107, Cream); cv.Dot(kx + 1, 108, Cream); cv.Dot(kx + 2, 107, Cream); cv.Dot(kx + 3, 106, Cream); }
            }

            string[] heart = { ".x.x.", "xxxxx", ".xxx.", "..x.." };
            for (int j = 0; j < 4; j++) for (int i = 0; i < 5; i++) if (heart[j][i] == 'x') cv.Dot(14 + i, 98 + j, C(0.98f, 0.46f, 0.50f));
            return cv.Finish(Ink, 0.5f);
        }

        public const int SwimWidth = 72;
        public const int SwimHeight = 64;

        /// <summary>La tortue rendue à la mer, vue à travers l'eau, tête vers la droite (images 0 à 3).</summary>
        public static Color[,] FreeTurtle(int frame)
        {
            var cv = new VolumeCanvas(SwimWidth, SwimHeight);
            Turtle(cv, 33f, 32f, 0f, 1f, Mathf.Sin(frame * Mathf.PI * 0.5f), 1f, false);
            return Submerge(cv.Finish(Ink, 0.45f), 0.26f, 0.86f, 0);
        }

        public const int CrocWidth = 36;
        public const int CrocHeight = 88;
        private const int CrocLength = 88, CrocBreadth = 36;

        /// <summary>Le crocodile de la crique, à fleur d'eau dans le sens du courant, tête vers le haut : images 0 à 3 (il flotte), 4 (les yeux fermés), 5 (sous l'eau, juste les yeux).</summary>
        public static Color[,] Croc(int frame)
        {
            var cv = new VolumeCanvas(CrocLength, CrocBreadth);
            bool under = frame == 5, blink = frame == 4;
            float wave = Mathf.Sin(frame * Mathf.PI * 0.5f);
            Color hide = C(0.36f, 0.42f, 0.24f);
            float Mid(float x) => 19f + Mathf.Sin(x * 0.09f + 0.6f) * 1.4f + (x < 26f ? (26f - x) * 0.10f * wave : 0f);
            float Half(float x) => x < 4f || x > 85f ? 0f : x < 30f ? 1.4f + (x - 4f) * 0.17f : x < 52f ? 6.6f : x < 62f ? 5.6f - (x - 52f) * 0.02f : x < 68f ? 6.2f : Mathf.Max(2.9f, 6f - (x - 68f) * 0.34f) + (x > 80f ? 0.7f : 0f);
            cv.Piece((x, y) => Mathf.Abs(y - Mid(x)) < Half(x), hide, 4f, (x, y, c) =>
            {
                float v = y - Mid(x);
                if (x < 62f && Mathf.Abs(Mathf.Abs(v) - 2.6f) < 0.9f && x % 4 < 2) return Darker(c, 1.35f);   // les écailles en crête
                if (x < 62f && x % 4 == 2) return Darker(c, 0.78f);
                return (x * 3 + y * 5) % 11 == 0 ? Darker(c, 0.72f) : c;
            });
            Color[,] p = Submerge(cv.Finish(Ink, 0.5f), under ? 0.72f : 0.24f, under ? 0.42f : 0.95f, 1);

            // Ce qui dépasse de l'eau : les yeux et les narines.
            var top = new VolumeCanvas(CrocLength, CrocBreadth);
            foreach (float s in new[] { -1f, 1f })
            {
                top.Piece(Ellipse(65f, 19f + s * 4f, 2.7f, 2.4f), Darker(hide, 1.15f), 2f);
                if (blink) top.Dot(65, (int)(19f + s * 4f), Darker(hide, 0.5f));
                else { top.Dot(65, (int)(19f + s * 4f), C(0.98f, 0.82f, 0.20f)); top.Dot(66, (int)(19f + s * 4f), Color.black); }
            }

            top.Piece(Ellipse(83f, 19.4f, 2f, 2.6f), Darker(hide, 1.1f), 1.4f);
            Paste(p, top.Finish(Ink, 0.5f));
            var upright = new Color[CrocWidth, CrocHeight];
            for (int x = 0; x < CrocLength; x++) for (int y = 0; y < CrocBreadth; y++) upright[CrocBreadth - 1 - y, x] = p[x, y];
            return upright;
        }

        public const int BirdWidth = 34;
        public const int BirdHeight = 34;

        /// <summary>Le kookaburra perché, bec vers la droite : 0 (il guette), 1 (il penche la tête), 2 et 3 (il éclate de rire, bec au ciel).</summary>
        public static Color[,] Kookaburra(int frame)
        {
            var cv = new VolumeCanvas(BirdWidth, BirdHeight);
            Color white = C(0.95f, 0.92f, 0.84f), brown = C(0.44f, 0.30f, 0.20f), blue = C(0.36f, 0.68f, 0.88f);
            bool laugh = frame >= 2;
            float shake = frame == 3 ? 1f : 0f, hx = laugh ? 17f : 18f, hy = (laugh ? 11f : 12f) + shake + (frame == 1 ? 1f : 0f);
            cv.Piece(Capsule(9f, 24f, 3f, laugh ? 20f + shake : 30f, 2f), brown, 1.6f, (x, y, c) => (x + y) % 5 < 2 ? C(0.76f, 0.48f, 0.26f) : c);   // la queue rayée
            cv.Piece(Ellipse(14f, 21f + shake * 0.5f, 7f, 7.4f), white, 4f, (x, y, c) => y > 23 && y % 3 == 0 ? Darker(c, 0.88f) : c);
            cv.Piece((x, y) => Ellipse(10.5f, 21f, 5f, 6f)(x, y) && x < 14f, brown, 2.4f, (x, y, c) => (x == 9 || x == 10) && y > 17 && y < 23 ? blue : (x + y) % 6 == 0 ? Darker(c, 1.3f) : c);
            cv.Piece(Ellipse(hx, hy, 6.4f, 5.6f), white, 3.4f, (x, y, c) => y < hy - 3f ? (x % 2 == 0 ? brown : Darker(brown, 1.3f)) : c);
            if (laugh)
            {
                cv.Piece(Capsule(hx + 4f, hy - 2f, hx + 10f, hy - 9f, 1.5f), C(0.22f, 0.19f, 0.18f), 1f);
                cv.Piece(Capsule(hx + 5f, hy + 1f, hx + 13f, hy - 3f, 1.4f), C(0.86f, 0.72f, 0.56f), 1f);
                cv.Piece(Capsule(hx + 5f, hy - 1f, hx + 8f, hy - 3.4f, 0.9f), C(0.96f, 0.46f, 0.46f), 0.5f, null, 0f);
                for (int k = 0; k < 4; k++) cv.Dot((int)hx - 1 + k, (int)hy - (k == 1 || k == 2 ? 2 : 1), brown);
            }
            else
            {
                cv.Piece(Capsule(hx + 5f, hy - 0.4f, hx + 13f, hy + 0.6f, 1.6f), C(0.22f, 0.19f, 0.18f), 1f);
                cv.Piece(Capsule(hx + 5f, hy + 1.8f, hx + 12f, hy + 2f, 0.9f), C(0.86f, 0.72f, 0.56f), 0.6f);
                for (int k = -3; k < 4; k++) cv.Dot((int)hx + k, (int)hy, brown);
                cv.Dot((int)hx + 2, (int)hy, Color.black);
                cv.Dot((int)hx + 2, (int)hy - 1, Color.white);
            }

            foreach (float fx in new[] { 13f, 17f }) cv.Piece(Capsule(fx, 28f, fx, 31f, 0.8f), C(0.62f, 0.56f, 0.44f), 0.6f);
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Teinte de l'eau par-dessus (<paramref name="tint"/>) et transparence, sur le lagon (0) ou dans la crique (1).</summary>
        private static Color[,] Submerge(Color[,] p, float tint, float alpha, int water)
        {
            Color sea = water == 0 ? C(0.16f, 0.52f, 0.66f) : C(0.20f, 0.56f, 0.66f);
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < p.GetLength(1); y++)
                {
                    if (p[x, y].a < 0.01f) continue;
                    Color c = Color.Lerp(p[x, y], sea, tint);
                    c.a = alpha * p[x, y].a;
                    p[x, y] = c;
                }
            }

            return p;
        }

        private static void Paste(Color[,] under, Color[,] over)
        {
            for (int x = 0; x < under.GetLength(0); x++)
                for (int y = 0; y < under.GetLength(1); y++)
                    if (over[x, y].a > 0.01f) under[x, y] = over[x, y];
        }
    }
}
