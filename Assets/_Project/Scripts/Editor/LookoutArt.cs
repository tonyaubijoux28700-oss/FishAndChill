using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Dessins de l'observation en mer du haut du phare (y depuis le bas, affichés à 4 pixels d'écran par pixel) :
    /// le large vu de la galerie (960×270, jour / soir / nuit), la balustrade et la longue-vue au premier plan
    /// (480×270), la mer vue dans la longue-vue (480×270, se répète en largeur), le cercle de la lunette, et les
    /// baleines à bosse (dos, souffle, queue, saut, gerbe). La longue-vue grossit quatre fois : les petites baleines
    /// du large sont les mêmes dessins réduits.
    /// </summary>
    public static class LookoutArt
    {
        public const int ViewWidth = 480;
        public const int ViewHeight = 270;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Foam = C(0.96f, 0.98f, 1f);
        private static readonly Color FoamShade = C(0.74f, 0.84f, 0.92f);

        // ---------- La longue-vue ----------

        public const int ScopeWidth = 960, ScopeHeight = 540;

        /// <summary>
        /// Le cadre de la longue-vue (960×540) : gros anneau de laiton gradué, cuir cousu tout autour, bord du verre assombri et reflet.
        /// Le centre est transparent.
        /// </summary>
        public static Color[,] ScopeMask()
        {
            var p = new Color[ScopeWidth, ScopeHeight];
            for (int x = 0; x < ScopeWidth; x++)
            for (int row = 0; row < ScopeHeight; row++)
            {
                float dx = x + 0.5f - ScopeWidth * 0.5f, dy = row + 0.5f - ScopeHeight * 0.5f;   // y depuis le haut
                float d = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx), deg = Mathf.Repeat(a * Mathf.Rad2Deg, 360f);
                float lit = 0.5f + 0.5f * Mathf.Cos(a + 2.2f);
                Color c;
                if (d < 244f)
                {
                    float k = (d - 196f) / 48f;
                    c = k > 0f ? C(0.012f, 0.02f, 0.047f, Mathf.Floor(k * k * 8f + ((x + row) & 1) * 0.5f) / 8f * 0.62f) : Color.clear;
                    float side = Mathf.Abs(Mathf.DeltaAngle(deg, 232f));
                    if (Mathf.Abs(d - 226f) < 3.2f && side < 17f) c = C(0.86f, 0.93f, 1f, 0.2f * (1f - side / 17f) + 0.05f);
                }
                else if (d < 250f) c = C(0.07f, 0.043f, 0.024f);
                else if (d < 268f) c = Brass((d - 250f) / 18f, lit, deg % 30f);
                else c = Leather(x, row, d, a, lit);
                p[x, ScopeHeight - 1 - row] = c;
            }

            return p;
        }

        /// <summary>L'anneau : arrondi, éclairé en haut à gauche, un cran tous les 30 degrés et un filet gravé.</summary>
        private static Color Brass(float u, float lit, float tick)
        {
            float round = Mathf.Sin(u * Mathf.PI), v = 0.30f + 0.62f * lit * round + (u < 0.35f ? (1f - lit) * 0.35f * round : 0f);
            Color c = v > 0.8f ? C(1f, 0.886f, 0.541f) : v > 0.62f ? C(0.91f, 0.722f, 0.329f) : v > 0.46f ? C(0.745f, 0.549f, 0.227f) : v > 0.33f ? C(0.533f, 0.369f, 0.149f) : C(0.329f, 0.22f, 0.094f);
            if ((tick < 0.5f || tick > 29.5f) && u > 0.25f && u < 0.75f) c = C(0.235f, 0.149f, 0.063f);
            return Mathf.Abs(u - 0.5f) < 0.05f && tick >= 2f && tick <= 28f ? Color.Lerp(c, C(0.275f, 0.173f, 0.07f), 0.55f) : c;
        }

        /// <summary>Le cuir du tube, plus sombre vers les bords, avec sa double couture.</summary>
        private static Color Leather(int x, int y, float d, float a, float lit)
        {
            if (d < 274f) return C(0.024f, 0.016f, 0.016f);
            float grain = Mathf.Sin(x * 0.9f + Mathf.Sin(y * 0.35f) * 2f) * Mathf.Sin(y * 0.8f + Mathf.Sin(x * 0.3f) * 2f);
            float v = Mathf.Lerp(0.16f, 0.045f, (d - 268f) / 210f) * (grain > 0.55f ? 0.72f : 1f) * (1f + 0.12f * ((x * 7 + y * 13) % 17) / 17f) * (0.75f + 0.5f * lit);
            float seam = Mathf.Abs(d - 330f);
            if (seam < 1f) v *= 0.5f;
            else if (Mathf.Abs(seam - 2.5f) < 1f) v *= 1.5f;
            if ((Mathf.Abs(d - 324f) < 1.2f || Mathf.Abs(d - 336f) < 1.2f) && Mathf.Repeat(a * d / 7f, 1f) < 0.55f)
            {
                float k = 0.45f + 0.5f * lit;
                return C(0.588f * k, 0.439f * k, 0.251f * k);
            }

            return C(v * 1.25f, v * 0.86f, v * 0.62f);
        }

        /// <summary>Premier plan de la galerie : plancher de fonte, balustrade à barreaux et longue-vue de laiton sur trépied.</summary>
        public static Color[,] Gallery()
        {
            var p = new Color[ViewWidth, ViewHeight];
            Color iron = C(0.20f, 0.21f, 0.24f), ironLit = C(0.36f, 0.37f, 0.42f), ironDark = C(0.10f, 0.10f, 0.13f);
            Color paint = C(0.76f, 0.18f, 0.18f), paintLit = C(0.92f, 0.36f, 0.32f);

            for (int x = 0; x < ViewWidth; x++)
            {
                for (int y = 0; y < 22; y++)
                {
                    Color c = y > 18 ? ironLit : y < 3 ? ironDark : iron;
                    if (x % 60 == 0) c = ironDark;
                    if (y == 11 && x % 60 == 6) c = ironLit;
                    p[x, y] = c;
                }
            }

            for (int x = 4; x < ViewWidth; x += 12)
            {
                bool post = x % 96 == 4;
                int w = post ? 5 : 2;
                for (int k = 0; k < w; k++)
                {
                    for (int y = 22; y < 74; y++) p[Mathf.Min(ViewWidth - 1, x + k), y] = k == 0 ? ironLit : k == w - 1 ? ironDark : iron;
                }
            }

            for (int x = 0; x < ViewWidth; x++)
            {
                for (int y = 22; y < 26; y++) p[x, y] = y == 25 ? ironLit : iron;
                for (int y = 72; y < 80; y++) p[x, y] = y >= 78 ? paintLit : y <= 73 ? C(0.46f, 0.10f, 0.10f) : paint;
            }

            // Longue-vue de laiton sur trépied, à droite.
            Color brass = C(0.80f, 0.60f, 0.24f), brassLit = C(0.98f, 0.84f, 0.44f), brassDark = C(0.48f, 0.32f, 0.12f), wood = C(0.40f, 0.26f, 0.16f);
            var pivot = new Vector2(404f, 96f);
            foreach (float dx in new[] { -26f, 0f, 24f })
            {
                Line(p, pivot, new Vector2(pivot.x + dx, 14f), 3, wood, C(0.56f, 0.38f, 0.24f));
            }

            var dir = new Vector2(-0.94f, 0.34f).normalized;
            var normal = new Vector2(-dir.y, dir.x);
            for (float s = -22f; s <= 46f; s += 0.5f)
            {
                float r = s < -14f ? 5.5f : s < 18f ? 4.5f : s < 40f ? 3.6f : 4.4f;
                for (float n = -r; n <= r; n += 0.5f)
                {
                    Vector2 q = pivot + dir * s + normal * n;
                    int x = Mathf.RoundToInt(q.x), y = Mathf.RoundToInt(q.y);
                    if (x < 0 || x >= ViewWidth || y < 0 || y >= ViewHeight) continue;
                    float u = n / r;
                    Color c = u > 0.45f ? brassLit : u < -0.5f ? brassDark : brass;
                    if (Mathf.Abs(s + 14f) < 0.6f || Mathf.Abs(s - 18f) < 0.6f || Mathf.Abs(s - 40f) < 0.6f) c = brassDark;
                    p[x, y] = c;
                }
            }

            PixelArt.Set(p, (int)pivot.x, (int)pivot.y, brassDark);
            return p;
        }

        private static void Line(Color[,] p, Vector2 a, Vector2 b, int width, Color c, Color lit)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * 2f);
            for (int i = 0; i <= steps; i++)
            {
                Vector2 q = Vector2.Lerp(a, b, i / (float)steps);
                for (int k = 0; k < width; k++) PixelArt.Set(p, Mathf.RoundToInt(q.x) + k, Mathf.RoundToInt(q.y), k == 0 ? lit : c);
            }
        }

        // ---------- Baleines à bosse ----------

        // Quatre tons de peau, trois de ventre : ombrage en paliers, comme les poissons du jeu.
        private static readonly Color[] SkinTones = { C(0.08f, 0.09f, 0.13f), C(0.15f, 0.17f, 0.23f), C(0.25f, 0.28f, 0.36f), C(0.40f, 0.44f, 0.53f) };
        private static readonly Color[] BellyTones = { C(0.56f, 0.60f, 0.68f), C(0.80f, 0.83f, 0.88f), C(0.96f, 0.97f, 0.98f) };
        private static readonly Color Ink = C(0.04f, 0.05f, 0.08f);

        private static Color Tone(Color[] tones, float light) => tones[Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp01(light) * tones.Length), 0, tones.Length - 1)];

        /// <summary>
        /// Une baleine à bosse le long d'un axe (queue vers tête) : corps trapu, dos qui s'aplatit sur la tête, gorge
        /// bombée et plissée blanche, bosses sur le rostre, petite dorsale, longue pectorale blanche à bord bosselé,
        /// nageoire caudale au bout. Ombrage en paliers, lumière du haut. Rien n'est dessiné sous <paramref name="water"/>.
        /// </summary>
        private static void DrawWhale(Color[,] p, Vector2 tail, Vector2 head, float girth, float bellySide, float pectoral, float fluke, int water)
        {
            Vector2 axis = (head - tail).normalized;
            Vector2 normal = new Vector2(-axis.y, axis.x) * bellySide;   // côté ventre
            float length = Vector2.Distance(tail, head);
            int w = p.GetLength(0), h = p.GetLength(1);
            float upOfBelly = Vector2.Dot(normal, Vector2.up);           // le ventre regarde-t-il le ciel ?

            if (fluke > 0f) Fluke(p, tail, -axis, normal, girth * fluke, water, bellySide > 0f);

            for (int x = 0; x < w; x++)
            {
                for (int y = Mathf.Max(0, water); y < h; y++)
                {
                    Vector2 q = new Vector2(x + 0.5f, y + 0.5f) - tail;
                    float along = Vector2.Dot(q, axis) / length;
                    if (along < 0f || along > 1f) continue;
                    float side = Vector2.Dot(q, normal);
                    // Dos : monte jusqu'au tiers avant puis s'aplatit en long rostre. Ventre : gorge pleine jusqu'à la mâchoire.
                    float body = along < 0.5f ? Mathf.Lerp(0.12f, 1f, Mathf.SmoothStep(0f, 1f, along / 0.5f)) : 1f;
                    float back = girth * body * (along < 0.55f ? 1f : Mathf.Lerp(1f, 0.05f, Mathf.Pow((along - 0.55f) / 0.45f, 1.6f)));
                    float belly = girth * body * (along < 0.6f ? 1f : Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((along - 0.6f) / 0.40f, 2f))) * 1.05f);
                    if (side < -back || side > belly) continue;
                    float u = side < 0f ? side / back : side / belly;   // -1 dos, +1 ventre
                    float round = Mathf.Sqrt(Mathf.Max(0f, 1f - u * u));
                    float light = round * 0.7f + 0.15f - u * upOfBelly * 0.35f;
                    bool white = u > 0.3f && along > 0.58f;
                    Color c = white ? Tone(BellyTones, light + 0.2f) : Tone(SkinTones, light);
                    if (white && Mathf.Repeat(u * belly, 2.4f) < 0.8f) c = BellyTones[0];                     // plis de la gorge
                    if (u < -0.15f && along > 0.78f && Mathf.PerlinNoise(x * 0.55f, y * 0.55f) > 0.64f) c = SkinTones[3];   // bosses du rostre
                    p[x, y] = c;
                }
            }

            // Ligne de la bouche, de la pointe vers l'œil.
            for (float s = 0.74f; s <= 0.99f; s += 0.01f)
            {
                Vector2 m = Vector2.Lerp(tail, head, s) + normal * girth * Mathf.Lerp(0.05f, -0.15f, (s - 0.74f) / 0.25f);
                if (m.y >= water) PixelArt.Set(p, Mathf.RoundToInt(m.x), Mathf.RoundToInt(m.y), Ink);
            }

            Vector2 eye = Vector2.Lerp(tail, head, 0.72f) + normal * girth * 0.05f;
            if (eye.y >= water) PixelArt.Set(p, Mathf.RoundToInt(eye.x), Mathf.RoundToInt(eye.y), Ink);

            // Petite dorsale sur le dos, au tiers arrière.
            Vector2 dorsal = Vector2.Lerp(tail, head, 0.32f) - normal * girth * 0.62f;
            for (int k = 0; k < Mathf.CeilToInt(girth * 0.35f); k++)
            {
                Vector2 d = dorsal - normal * k - axis * k * 0.6f;
                float half = Mathf.Max(0.5f, (girth * 0.35f - k) * 0.4f);
                for (float s = -half; s <= half; s += 0.5f)
                {
                    Vector2 q = d + axis * s;
                    if (q.y >= water) PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), SkinTones[1]);
                }
            }

            // Longue pectorale blanche (un tiers du corps), bord d'attaque bosselé.
            if (pectoral > 0f)
            {
                Vector2 root = Vector2.Lerp(tail, head, 0.64f) + normal * girth * 0.55f;
                Vector2 dirFin = (normal * 0.8f - axis * 0.6f + axis * pectoral * 0.7f).normalized;
                Vector2 fn = new Vector2(-dirFin.y, dirFin.x);
                if (Vector2.Dot(fn, axis) < 0f) fn = -fn;                // bord d'attaque vers la tête
                float finLength = length * 0.33f;
                for (float s = 0f; s <= 1f; s += 0.01f)
                {
                    Vector2 q = root + dirFin * finLength * s;
                    float r = girth * Mathf.Lerp(0.26f, 0.07f, s * s);
                    for (float k = -r; k <= r; k += 0.5f)
                    {
                        Vector2 pt = q + fn * k;
                        if (pt.y < water) continue;
                        float u = k / r;
                        Color c = Tone(BellyTones, 0.55f + u * 0.4f);
                        if (u > 0.7f && Mathf.Repeat(s * 22f, 2f) < 0.8f) c = BellyTones[0];   // tubercules
                        if (s > 0.92f) c = SkinTones[2];
                        PixelArt.Set(p, Mathf.RoundToInt(pt.x), Mathf.RoundToInt(pt.y), c);
                    }
                }
            }
        }

        /// <summary>Nageoire caudale vue de face : deux lobes en flèche, bord de fuite dentelé, dessous blanc taché.</summary>
        private static void Fluke(Color[,] p, Vector2 root, Vector2 outward, Vector2 across, float span, int water, bool showUnderside)
        {
            int w = p.GetLength(0), h = p.GetLength(1);
            for (int x = 0; x < w; x++)
            {
                for (int y = Mathf.Max(0, water); y < h; y++)
                {
                    Vector2 q = new Vector2(x + 0.5f, y + 0.5f) - root;
                    float u = Vector2.Dot(q, across) / span, v = Vector2.Dot(q, outward) / span;
                    float a = Mathf.Abs(u);
                    if (a > 1f) continue;
                    float lead = -0.10f + 0.55f * Mathf.Pow(a, 1.6f);
                    float trail = 0.38f + 0.26f * Mathf.Pow(a, 1.2f) - 0.18f * Mathf.Exp(-a * a * 70f);
                    if (Mathf.Sin(a * 30f) > 0.5f) trail -= 0.04f;
                    if (a > 0.85f) trail = Mathf.Lerp(trail, lead, (a - 0.85f) / 0.15f);
                    if (v < lead || v > trail) continue;
                    float mid = (v - lead) / Mathf.Max(0.01f, trail - lead);
                    Color c = showUnderside
                        ? (Mathf.PerlinNoise(x * 0.4f, y * 0.4f) > 0.62f ? SkinTones[1] : Tone(BellyTones, 0.4f + mid * 0.6f))
                        : Tone(SkinTones, 0.2f + mid * 0.5f);
                    if (a < 0.06f && v > 0.12f) c = SkinTones[0];
                    p[x, y] = c;
                }
            }
        }

        /// <summary>Écume au ras de l'eau, plus haute au milieu, de <paramref name="x0"/> à <paramref name="x1"/>.</summary>
        private static void FoamLine(Color[,] p, int x0, int x1, int y, int seed, int height = 3)
        {
            var rng = new System.Random(seed);
            for (int x = x0; x <= x1; x++)
            {
                float t = (x - x0) / (float)Mathf.Max(1, x1 - x0);
                int hgt = 1 + Mathf.RoundToInt(Mathf.Sin(t * Mathf.PI) * height * (0.5f + (float)rng.NextDouble() * 0.5f));
                for (int k = 0; k < hgt; k++) PixelArt.Set(p, x, y + k, k == hgt - 1 ? Foam : FoamShade);
            }
        }

        /// <summary>Gouttes au bord d'une forme (l'eau qui ruisselle).</summary>
        private static void Drips(Color[,] p, int count, int seed, int yMin)
        {
            var rng = new System.Random(seed);
            int w = p.GetLength(0), h = p.GetLength(1);
            for (int i = 0; i < count; i++)
            {
                int x = rng.Next(1, w - 1), y = rng.Next(Mathf.Max(1, yMin), h - 1);
                if (p[x, y].a > 0f) continue;
                if (p[x - 1, y].a > 0f && p[x - 1, y] != Foam || p[x + 1, y].a > 0f && p[x + 1, y] != Foam) p[x, y] = Foam;
            }
        }

        private static void Finish(Color[,] p) => PixelArt.SelectiveOutline(p, Ink, 0.5f);

        private static void Disc(Color[,] p, Vector2 c, float r, Color color, int water)
        {
            for (int x = Mathf.FloorToInt(c.x - r); x <= c.x + r; x++)
            {
                for (int y = Mathf.FloorToInt(c.y - r); y <= c.y + r; y++)
                {
                    if (y < water) continue;
                    float dx = x + 0.5f - c.x, dy = y + 0.5f - c.y;
                    if (dx * dx + dy * dy <= r * r) PixelArt.Set(p, x, y, color);
                }
            }
        }

        /// <summary>
        /// Le dos qui affleure, avec la petite dorsale (6 images) : 0 à 2 il monte, 3 il s'arrondit, 4 et 5 il roule
        /// vers l'avant et s'enfonce.
        /// </summary>
        public static Color[,] Back(int frame)
        {
            var p = new Color[76, 22];
            float[] rises = { 3f, 7f, 10f, 13f, 10f, 5f };
            float[] tilts = { 0f, 0f, 0f, 2f, 3f, 3f };
            float rise = rises[Mathf.Clamp(frame, 0, 5)], tilt = tilts[Mathf.Clamp(frame, 0, 5)];
            float finX = 22f - tilt * 2f;
            for (int x = 6; x < 70; x++)
            {
                float u = (x - 38f) / 32f;
                float top = 3f + rise * (1f - u * u) - u * tilt;
                if (top < 3.5f) continue;
                for (int y = 3; y <= top; y++)
                {
                    float v = (top - y) / Mathf.Max(1f, top - 3f);   // 0 au sommet
                    p[x, y] = Tone(SkinTones, 0.95f - v * 0.85f);
                }

                float dx = x - finX;
                if (dx > -4f && dx < 2f && rise > 5f)
                {
                    int fin = Mathf.RoundToInt(dx < 0 ? (4f + dx) * 0.9f : 3f - dx * 1.5f);
                    for (int k = 1; k <= fin; k++) PixelArt.Set(p, x, Mathf.RoundToInt(top) + k, SkinTones[1]);   // dorsale
                }
            }

            Finish(p);
            FoamLine(p, 2, 73, 1, 7 + frame, frame >= 4 ? 3 : 2);
            return p;
        }

        /// <summary>Le souffle (4 images) : jet serré qui monte, s'ouvre en bouquet, puis se disperse.</summary>
        public static Color[,] Spout(int frame)
        {
            var p = new Color[28, 44];
            var rng = new System.Random(30 + frame);
            float[] heights = { 12f, 24f, 36f, 40f };
            float[] spreads = { 1.5f, 3.5f, 8f, 12f };
            frame = Mathf.Clamp(frame, 0, 3);
            for (int i = 0; i < 520; i++)
            {
                float t = (float)rng.NextDouble();
                float y = 2 + t * heights[frame];
                float w = Mathf.Lerp(1.5f, spreads[frame], Mathf.Pow(t, 1.6f));
                float x = 14 + (float)(rng.NextDouble() * 2 - 1) * w;
                if (frame == 3 && t < 0.5f && rng.Next(3) > 0) continue;   // le pied se dissipe
                Color c = rng.Next(4) == 0 ? FoamShade : Foam;
                if (frame == 3) c.a = 0.7f;
                PixelArt.Set(p, Mathf.RoundToInt(x), Mathf.RoundToInt(y), c);
            }

            return p;
        }

        /// <summary>
        /// La queue (8 images) : elle sort de l'eau et se dresse (0 à 4), reste en l'air en ruisselant (5), puis
        /// glisse dans l'eau tout droit (6 et 7). Elle ne bouge pas de côté.
        /// </summary>
        public static Color[,] Tail(int frame)
        {
            var p = new Color[50, 46];
            float[] roots = { -9f, -3f, 4f, 11f, 17f, 19f, 9f, -2f };
            float[] spans = { 15f, 17f, 19f, 20f, 21f, 21f, 21f, 20f };
            frame = Mathf.Clamp(frame, 0, 7);
            var root = new Vector2(25f, roots[frame]);
            Fluke(p, root, Vector2.up, Vector2.right, spans[frame], 2, true);
            for (int y = 2; y < root.y + 2; y++)
            {
                float half = 3f + (root.y - y) * 0.12f;
                for (int x = Mathf.RoundToInt(25 - half); x <= 25 + half; x++)
                {
                    float u = (x - 25f) / half;
                    PixelArt.Set(p, x, y, Tone(SkinTones, 0.75f - u * 0.4f - Mathf.Abs(u) * 0.3f));   // pédoncule
                }
            }

            Finish(p);
            if (frame == 4 || frame == 5 || frame == 6)
            {
                // Filets d'eau qui tombent du bord de la queue.
                var rng = new System.Random(5 + frame);
                for (int i = 0; i < 12; i++)
                {
                    int x = 6 + rng.Next(38);
                    for (int y = 6 + (int)root.y + rng.Next(8); y > 2; y -= 2)
                    {
                        if (y < 46 && p[x, y].a == 0f) p[x, y] = rng.Next(3) == 0 ? FoamShade : Foam;
                    }
                }
            }

            FoamLine(p, frame == 7 ? 4 : 10, frame == 7 ? 46 : 40, 0, 11 + frame, frame == 7 ? 6 : 3);
            return p;
        }

        private struct Pose
        {
            public Vector2 Tail, Head;
            public float Pectoral, Fluke;
        }

        private static readonly Pose[] BreachKeys =
        {
            new Pose { Tail = new Vector2(44f, -40f), Head = new Vector2(48f, 34f), Pectoral = 0.2f, Fluke = 0f },
            new Pose { Tail = new Vector2(42f, -18f), Head = new Vector2(50f, 66f), Pectoral = 0.3f, Fluke = 0f },
            new Pose { Tail = new Vector2(38f, -2f), Head = new Vector2(54f, 80f), Pectoral = 0.7f, Fluke = 0.6f },
            new Pose { Tail = new Vector2(34f, 10f), Head = new Vector2(58f, 90f), Pectoral = 1f, Fluke = 1.2f },
            new Pose { Tail = new Vector2(24f, 20f), Head = new Vector2(74f, 76f), Pectoral = 0.9f, Fluke = 1.2f },
            new Pose { Tail = new Vector2(16f, 22f), Head = new Vector2(86f, 48f), Pectoral = 0.8f, Fluke = 1.2f },
        };

        /// <summary>
        /// Le saut (6 images) : la tête perce l'eau, le corps jaillit, monte presque droit pectorales ouvertes, puis
        /// bascule et retombe sur le dos.
        /// </summary>
        public static Color[,] Breach(int frame)
        {
            var p = new Color[96, 96];
            Pose k = BreachKeys[Mathf.Clamp(frame, 0, BreachKeys.Length - 1)];
            DrawWhale(p, k.Tail, k.Head, 13f, frame >= 4 ? -1f : 1f, k.Pectoral, k.Fluke, 3);
            Finish(p);
            Drips(p, 900, 60 + frame, 4);
            float left = Mathf.Min(k.Tail.x, k.Head.x) - 14f, right = Mathf.Max(k.Tail.x, k.Head.x) + 14f;
            FoamLine(p, Mathf.Max(2, (int)left), Mathf.Min(93, (int)right), 1, 70 + frame, frame == 0 ? 8 : 5);
            return p;
        }

        /// <summary>La gerbe de la retombée (4 images) : elle jaillit, monte en colonne, retombe, puis s'étale en cercle.</summary>
        public static Color[,] Splash(int frame)
        {
            var p = new Color[96, 56];
            var rng = new System.Random(80 + frame);
            float[] heights = { 26f, 50f, 38f, 16f };
            float[] widths = { 22f, 30f, 42f, 46f };
            frame = Mathf.Clamp(frame, 0, 3);
            for (int i = 0; i < 1400; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI;
                float r = (float)rng.NextDouble();
                float x = 48 + Mathf.Cos(a) * r * widths[frame];
                float y = 3 + Mathf.Sin(a) * r * heights[frame] * (1f - Mathf.Abs(Mathf.Cos(a)) * 0.3f);
                if (frame >= 2 && r < 0.45f && y > 10) continue;   // le cœur retombe en premier
                Color c = rng.Next(5) == 0 ? FoamShade : Foam;
                if (frame == 3) c.a = 0.8f;
                PixelArt.Set(p, Mathf.RoundToInt(x), Mathf.RoundToInt(y), c);
            }

            FoamLine(p, 4, 92, 0, 90 + frame, 4);
            return p;
        }

        /// <summary>
        /// Une mouette de profil (3 images de vol : ailes hautes, à plat, basses), tournée vers la droite.
        /// <paramref name="big"/> : la même, vue à la longue-vue (deux fois et demie plus grande).
        /// </summary>
        public static Color[,] Gull(int frame, bool big)
        {
            float s = big ? 2.5f : 1f;
            int w = Mathf.RoundToInt(18 * s), h = Mathf.RoundToInt(14 * s);
            var p = new Color[w, h];
            Color white = C(0.97f, 0.97f, 0.96f), grey = C(0.66f, 0.70f, 0.76f), black = C(0.12f, 0.12f, 0.14f), beak = C(0.98f, 0.76f, 0.20f);
            float cy = h * 0.5f;
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float u = (x + 0.5f - 9f * s) / (6.5f * s), v = (y + 0.5f - cy) / (2.2f * s);
                    if (u * u + v * v <= 1f) p[x, y] = v < -0.2f ? C(0.86f, 0.88f, 0.90f) : white;
                }
            }

            Disc(p, new Vector2(14.5f * s, cy + 1f * s), 2.2f * s, white, 0);
            PixelArt.Set(p, Mathf.RoundToInt(15.5f * s), Mathf.RoundToInt(cy + 1.5f * s), black);
            for (int k = 0; k < Mathf.RoundToInt(2.5f * s); k++) PixelArt.Set(p, Mathf.RoundToInt(16.5f * s) + k, Mathf.RoundToInt(cy + 0.5f * s), beak);

            // Aile : de l'épaule vers le bout, levée, à plat ou baissée ; bout noir.
            float[] lifts = { 5.5f, 0.5f, -4.5f };
            float lift = lifts[Mathf.Clamp(frame, 0, 2)] * s;
            var shoulder = new Vector2(9.5f * s, cy + 0.5f * s);
            Vector2 tip = shoulder + new Vector2(-4f * s, lift);
            Vector2 elbow = Vector2.Lerp(shoulder, tip, 0.5f) + new Vector2(0f, lift > 0f ? 1.2f * s : -0.8f * s);
            for (float t = 0f; t <= 1f; t += 0.02f)
            {
                Vector2 q = t < 0.5f ? Vector2.Lerp(shoulder, elbow, t * 2f) : Vector2.Lerp(elbow, tip, (t - 0.5f) * 2f);
                Disc(p, q, Mathf.Lerp(1.6f * s, 0.6f * s, t), t > 0.78f ? black : grey, -100);
            }

            PixelArt.SelectiveOutline(p, C(0.24f, 0.26f, 0.30f), 0.5f);
            return p;
        }

        /// <summary>Une rafale : trait d'air pâle et courbe qui s'efface aux deux bouts (48×5).</summary>
        public static Color[,] Wind()
        {
            var p = new Color[48, 5];
            for (int x = 0; x < 48; x++)
            {
                float t = x / 47f;
                int y = Mathf.RoundToInt(2f + Mathf.Sin(t * Mathf.PI * 1.5f) * 1.6f);
                float a = Mathf.Sin(t * Mathf.PI) * 0.7f;
                p[x, y] = C(1f, 1f, 1f, Mathf.Round(a * 4f) / 4f);
            }

            return p;
        }

        /// <summary>Goutte de pluie en biais (3×10), plus claire en bas.</summary>
        public static Color[,] RainDrop()
        {
            var p = new Color[3, 10];
            for (int y = 0; y < 10; y++) p[y < 3 ? 2 : y < 7 ? 1 : 0, 9 - y] = C(1f, 1f, 1f, y < 3 ? 1f : 0.7f);
            return p;
        }

        /// <summary>Version vue du large : le même dessin réduit quatre fois.</summary>
        public static Color[,] Far(Color[,] near) => PixelArt.Downscale(near, 4, 0.3f);

        // ---------- La baleine à bosse de près, pour la longue-vue ----------

        /// <summary>Bout du museau dans <see cref="WhaleBody"/> (pixels, y depuis le bas).</summary>
        private const float NoseX = 190f, NoseY = 66f;

        private static float Along(float s, params float[] k)
        {
            for (int i = 0; i + 3 < k.Length; i += 2)
            {
                if (s > k[i + 2]) continue;
                float t = Mathf.Clamp01((s - k[i]) / (k[i + 2] - k[i]));
                return Mathf.Lerp(k[i + 1], k[i + 3], Mathf.SmoothStep(0f, 1f, t) * 0.5f + t * 0.5f);
            }

            return k[k.Length - 1];
        }

        private static float WhaleTop(float s) => Along(s, 0f, 1.5f, 6f, 5f, 16f, 8f, 27f, 10.5f, 34f, 13.5f, 48f, 17f, 68f, 19f, 90f, 16f, 112f, 9.5f, 132f, 4.5f, 146f, 3f);
        private static float WhaleBottom(float s) => -Along(s, 0f, 3f, 4f, 9f, 12f, 15f, 28f, 20.5f, 48f, 22.5f, 68f, 21f, 90f, 14.5f, 112f, 7.5f, 132f, 3.6f, 146f, 2.6f);
        private static float WhaleMouth(float s) => Along(s, 0f, -1.5f, 12f, -1f, 24f, -3.5f, 34f, -8.5f, 38f, -11f);

        private static readonly Color Slate = C(0.212f, 0.243f, 0.322f), SlateBack = C(0.118f, 0.137f, 0.196f), WhalePale = C(0.871f, 0.894f, 0.918f), WhaleGrey = C(0.588f, 0.635f, 0.698f);

        private static Color Lit(Color c, float light)
        {
            c = light < 1f ? c * light : Color.Lerp(c, C(0.86f, 0.93f, 1f), (light - 1f) * 0.8f);
            c.a = 1f;
            return c;
        }

        /// <summary>
        /// La baleine à bosse entière, de profil, tête à droite (200×116) : bosses du museau, gorge plissée claire, longues
        /// nageoires tachées, balanes du menton, petite dorsale. <c>UI/SpyglassPainter</c> la tourne et la découpe à la ligne d'eau.
        /// </summary>
        public static Color[,] WhaleBody()
        {
            var p = new Color[200, 116];
            WhaleTailFin(p);
            WhaleFlipper(p, 52f, new Vector2(0.75f, -0.62f), 34f, 5f, 0.5f);
            for (int x = 0; x < 200; x++)
            for (int y = 0; y < 116; y++)
            {
                float s = NoseX - x, d = y - NoseY;
                if (s < 0f || s > 147f) continue;
                float top = WhaleTop(s), bottom = WhaleBottom(s);
                float knob = s > 3f && s < 27f ? Mathf.Max(0f, Mathf.Sin(s * 1.35f)) * 1.5f : 0f;
                float dorsal = s > 86f && s < 101f ? Mathf.Max(0f, Along(s, 86f, 0f, 91f, 3f, 95f, 7f, 98f, 5f, 101f, 0f)) : 0f;
                if (d > top + knob + dorsal || d < bottom) continue;
                float v = Mathf.Clamp01((d - bottom) / (top - bottom)), cloud = Mathf.PerlinNoise(s * 0.07f + 2f, d * 0.12f + 30f), grain = Mathf.PerlinNoise(s * 0.5f, d * 0.5f + 9f) - 0.5f;
                float light = 0.62f + 0.5f * Mathf.Pow(Mathf.Sin(Mathf.Clamp01(v * 0.86f + 0.08f) * Mathf.PI), 0.8f) + (v - 0.55f) * 0.42f + grain * 0.12f;
                if (v > 0.7f && v < 0.84f && cloud > 0.42f) light += 0.2f;   // dos mouillé
                Color c = Color.Lerp(Slate, SlateBack, Mathf.InverseLerp(0.55f, 1f, v + (cloud - 0.5f) * 0.5f));
                float limit = (s < 66f ? Mathf.Lerp(-5f, -9f, s / 66f) : Mathf.Lerp(-9f, -26f, (s - 66f) / 40f)) + (cloud - 0.5f) * 9f;
                if (s < 38f) limit = Mathf.Min(limit, WhaleMouth(s) - 2.5f);
                if (d < limit && s < 108f)
                {
                    // La gorge claire et ses longs plis.
                    bool fold = s < 84f && Mathf.Repeat((d - bottom) * (1f + s * 0.002f) + Mathf.Sin(s * 0.05f) * 1.5f, 3.4f) < 1.05f;
                    c = fold ? C(0.502f, 0.549f, 0.635f) : cloud > 0.66f ? WhaleGrey : WhalePale;
                    light = 0.66f + 0.42f * (d - bottom) / Mathf.Max(1f, limit - bottom) + grain * 0.1f;
                }
                else if (Mathf.PerlinNoise(s * 0.31f + 50f, d * 0.31f) > 0.75f) c = Color.Lerp(c, WhaleGrey, 0.45f);   // cicatrices

                if (knob > 0.6f && d > top - 3f) light += 0.35f;
                if (s < 39f && Mathf.Abs(d - WhaleMouth(s)) < 0.8f)
                {
                    c = C(0.055f, 0.063f, 0.094f);
                    light = 1f;
                }

                p[x, y] = Lit(c, Mathf.Clamp(light, 0.4f, 1.5f));
            }

            void Dot(float s, float d, Color c) => p[Mathf.RoundToInt(NoseX - s), Mathf.RoundToInt(NoseY + d)] = c;

            // L'oeil, puis les balanes du menton.
            for (int i = 0; i < 4; i++) Dot(41f + i % 2, -6f + i / 2, C(0.03f, 0.035f, 0.055f));
            Dot(41f, -5f, C(0.82f, 0.88f, 0.94f));
            for (int i = 0; i < 5; i++) Dot(39.5f + i, -3.6f, C(0.376f, 0.424f, 0.518f));
            var random = new System.Random(4);
            for (int i = 0; i < 16; i++)
            {
                float s = 3f + (float)random.NextDouble() * 13f, d = WhaleBottom(s) + 1.5f + (float)random.NextDouble() * 5f;
                Dot(s, d, C(0.808f, 0.8f, 0.729f));
                Dot(s, d - 1f, C(0.43f, 0.44f, 0.44f));
            }

            WhaleFlipper(p, 50f, new Vector2(0.45f, -0.9f), 44f, 6.2f, 0.78f);
            PixelArt.SelectiveOutline(p, C(0.035f, 0.043f, 0.07f), 0.65f);
            return p;
        }

        /// <summary>La caudale vue de profil, deux lobes en perspective.</summary>
        private static void WhaleTailFin(Color[,] p)
        {
            for (int x = 0; x < 200; x++)
            for (int y = 0; y < 116; y++)
            {
                float s = NoseX - x - 143f, d = y - NoseY, a = Mathf.Abs(d) / (d > 0f ? 25f : 19f);
                if (a > 1f) continue;
                float lead = -1f + 20f * Mathf.Pow(a, 1.35f), trail = 11f + 13f * Mathf.Pow(a, 1.1f) - 6f * Mathf.Exp(-a * a * 50f);
                if (a > 0.86f) trail = Mathf.Lerp(trail, lead, (a - 0.86f) / 0.14f);
                if (Mathf.Sin(a * 34f) > 0.6f) trail -= 1.2f;
                if (s < lead || s > trail) continue;
                float m = (s - lead) / Mathf.Max(1f, trail - lead), noise = Mathf.PerlinNoise(x * 0.2f, y * 0.2f);
                p[x, y] = Lit(Color.Lerp(Slate, SlateBack, m * 0.8f), d > 0f ? 1.12f - m * 0.3f + noise * 0.2f : 0.72f + noise * 0.15f);
            }
        }

        /// <summary>Une longue nageoire pectorale, bosselée devant, blanche tachée de gris.</summary>
        private static void WhaleFlipper(Color[,] p, float root, Vector2 way, float length, float wide, float light)
        {
            way.Normalize();
            var across = new Vector2(-way.y, way.x);
            for (int x = 0; x < 200; x++)
            for (int y = 0; y < 116; y++)
            {
                var q = new Vector2(NoseX - x - root, y - NoseY + 12f);
                float a = Vector2.Dot(q, way) / length, u = Vector2.Dot(q, across) - 6f * a * a;
                if (a < 0f || a > 1f) continue;
                float r = wide * (a < 0.12f ? 0.7f + a * 2.5f : Mathf.Lerp(1f, 0.32f, Mathf.Pow((a - 0.12f) / 0.88f, 1.25f))) * (a > 0.93f ? Mathf.Sqrt(1f - (a - 0.93f) / 0.07f) : 1f);
                if (u > r || u < -r - (u < 0f ? Mathf.Max(0f, Mathf.Sin(a * 30f)) * 0.9f : 0f)) continue;
                float v = (u + r) / (2f * Mathf.Max(0.01f, r));
                Color c = a > 0.95f || Mathf.PerlinNoise(x * 0.16f + 5f, y * 0.16f) > 0.62f ? WhaleGrey : WhalePale;
                if (v < 0.2f) c = Color.Lerp(c, Slate, 0.55f);
                p[x, y] = Lit(c, light + 0.32f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI) - (v > 0.8f ? 0.2f : 0f));
            }
        }

        /// <summary>La queue dressée hors de l'eau, vue de dos (80×70), dessous blanc taché.</summary>
        public static Color[,] WhaleTail()
        {
            var p = new Color[80, 70];
            Fluke(p, new Vector2(40f, 34f), Vector2.up, Vector2.right, 34f, 0, true);
            for (int y = 0; y < 38; y++)
            {
                float half = 4.5f + (34 - y) * 0.12f;
                for (int x = (int)(40f - half); x <= 40f + half; x++)
                {
                    float u = (x - 40f) / half;
                    p[x, y] = Tone(SkinTones, 0.75f - u * 0.4f - Mathf.Abs(u) * 0.3f);
                }
            }

            PixelArt.SelectiveOutline(p, Ink, 0.5f);
            return p;
        }
    }
}
