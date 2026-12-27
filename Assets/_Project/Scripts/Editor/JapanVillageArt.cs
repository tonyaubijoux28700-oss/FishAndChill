using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure les habitants de la baie d'Izu, en volume (32 px par case) : le vieux bassin aux carpes, remis en état
    /// commande après commande (<see cref="Pond"/>, <see cref="Lilies"/>), ses carpes koï (<see cref="Koi"/>), les macaques qui
    /// squattent l'onsen (<see cref="Monkeys"/>), le séchoir à poissons et le chat du pêcheur (<see cref="Rack"/>), le balai et les
    /// pétales de la gardienne (<see cref="Sweep"/>). Y depuis le haut.
    /// </summary>
    public static class JapanVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.10f, 0.08f, 0.08f);
        private static readonly Color Stone = C(0.60f, 0.61f, 0.60f);
        private static readonly Color Moss = C(0.36f, 0.54f, 0.28f);
        private static readonly Color Bamboo = C(0.62f, 0.70f, 0.34f);
        private static readonly Color Wood = C(0.56f, 0.38f, 0.22f);
        private static readonly Color Petal = C(1f, 0.76f, 0.86f);
        private static readonly Color Lily = C(0.36f, 0.64f, 0.32f);
        private static readonly Color Glow = C(1f, 0.84f, 0.46f);

        // ---------- Le bassin aux carpes ----------

        /// <summary>Étapes : 0 = abandonné, eau verte ; puis une carpe de plus à chaque commande ; 4 = tout fleurit, lanterne allumée.</summary>
        public const int Stages = 5;
        public const int Frames = 8;
        public const int PondWidth = 184;
        public const int PondHeight = 140;
        private const float PondX = 92f, PondY = 90f;

        /// <summary>L'eau : deux ronds qui se rejoignent, comme une gourde (<paramref name="grow"/> élargit).</summary>
        private static bool Water(float x, float y, float grow) =>
            Ellipse(PondX - 20f, PondY + 2f, 50f + grow, 30f + grow)(x, y) || Ellipse(PondX + 34f, PondY - 4f, 40f + grow, 26f + grow)(x, y);

        /// <summary>Le bassin à l'étape <paramref name="stage"/>, image <paramref name="frame"/> (0 à 7), sans les carpes ni les nénuphars.</summary>
        public static Color[,] Pond(int stage, int frame)
        {
            float turn = frame * Mathf.PI * 2f / Frames;
            var cv = new VolumeCanvas(PondWidth, PondHeight);

            // Bambous et iris derrière.
            for (int i = 0; i < 5; i++)
            {
                float x = 36f + i * 7f, top = 14f + (i * 13) % 11, lean = Mathf.Sin(turn + i) * 0.8f;
                Color stem = stage == 0 ? C(0.62f, 0.56f, 0.36f) : Bamboo;
                cv.Piece(Capsule(x, 64f, x + lean, top, 1.7f), stem, 1.4f, (px, py, c) => (py + i * 3) % 11 == 0 ? Darker(c, 0.62f) : c);
                for (int k = 0; k < 3; k++) cv.Piece(Capsule(x + lean, top + 5f + k * 9f, x + lean + (k % 2 == 0 ? 8f : -8f), top + 2f + k * 9f, 1.3f), Darker(stem, 0.86f), 0.8f);
            }

            // Couronne de pierres.
            cv.Piece((x, y) => Water(x, y, 9f), Darker(Stone, 0.62f), 3f);
            for (int i = 0; i < 26; i++)
            {
                float a = i / 26f * Mathf.PI * 2f, dx = Mathf.Cos(a), dy = Mathf.Sin(a) * 0.62f, d = 20f;
                while (Water(PondX + dx * d, PondY + dy * d, 3f)) d += 1f;
                float r = 6.4f + (i * 7) % 5 * 0.8f, cx = PondX + dx * d, cy = PondY + dy * d;
                bool green = stage == 0 || i % 4 == 0;
                cv.Piece(Ellipse(cx, cy, r, r * 0.76f), i % 3 == 0 ? Stone : Darker(Stone, 0.84f), r * 0.55f,
                    (x, y, c) => green && y < cy - r * 0.1f && (x * 3 + y * 5) % 7 < 4 ? Moss : (x * 5 + y * 3) % 17 == 0 ? Darker(c, 0.8f) : c);
            }

            Color deep = stage == 0 ? C(0.34f, 0.42f, 0.20f) : C(0.14f, 0.44f, 0.50f);
            cv.Piece((x, y) => Water(x, y, -3f), deep, 0.5f, (x, y, c) =>
            {
                if (!Water(x, y - 7f, -3f)) return Darker(c, 0.72f);
                if (stage == 0)
                {
                    float scum = Mathf.Sin(x * 0.21f + Mathf.Sin(y * 0.3f) * 2f) + Mathf.Sin(y * 0.37f + x * 0.06f);
                    return scum > 0.7f ? C(0.52f, 0.60f, 0.24f) : scum > 0.3f ? C(0.42f, 0.50f, 0.20f) : c;
                }

                float ripple = Mathf.Sin(x * 0.26f + Mathf.Sin(y * 0.42f + turn) * 1.6f + turn) + Mathf.Sin(y * 0.7f - x * 0.1f - turn);
                if (ripple > 1.62f) return Color.Lerp(c, Color.white, 0.42f);
                return (x * 7 + y * 11) % 53 < 2 ? Darker(c, 1.22f) : c;   // les galets du fond
            }, 0f);

            if (stage == 0)
            {
                // Feuilles mortes, un seau percé, une branche tombée.
                cv.Piece(Capsule(46f, 78f, 108f, 100f, 2f), Darker(Wood, 0.7f), 1.6f);
                cv.Piece(Capsule(84f, 91f, 96f, 80f, 1.2f), Darker(Wood, 0.7f), 1f);
                for (int i = 0; i < 13; i++)
                {
                    float lx = 42f + (i * 37) % 96, ly = 76f + (i * 23) % 30;
                    if (Water(lx, ly, -8f)) cv.Piece(Ellipse(lx, ly + Mathf.Sin(turn + i) * 0.5f, 3f, 1.9f), i % 2 == 0 ? C(0.66f, 0.36f, 0.16f) : C(0.74f, 0.54f, 0.22f), 1f);
                }

                foreach (float bx in new[] { 128f, 116f }) { float up = Mathf.Repeat(frame / 8f + bx * 0.03f, 1f); cv.Piece(Ellipse(bx, 86f, 1f + up * 2.4f, 0.8f + up * 1.6f), C(0.62f, 0.70f, 0.36f), 1f); }   // ça glougloute
            }

            // Le bambou à bascule (dès l'étape 2) : il se remplit, bascule, puis retombe.
            if (stage >= 2)
            {
                bool tip = frame == 6 || frame == 7;
                float fill = tip ? 0f : frame / 6f;
                cv.Piece(Union(Capsule(158f, 54f, 158f, 82f, 1.8f), Capsule(168f, 54f, 168f, 82f, 1.8f)), Darker(Bamboo, 0.8f), 1.4f);
                Vector2 a = tip ? new Vector2(147f, 74f) : new Vector2(144f, 58f - fill * 1f), b = tip ? new Vector2(178f, 56f) : new Vector2(180f, 71f);
                cv.Piece(Capsule(a.x, a.y, b.x, b.y, 3.6f), Bamboo, 3f, (x, y, c) => x == 157 || x == 170 ? Darker(c, 0.6f) : c);
                cv.Piece(Ellipse(a.x - 1f, a.y, 1.8f, 2.8f), Darker(Bamboo, 0.45f), 0.6f);
                cv.Piece(Capsule(140f, 38f, 150f, 47f, 2f), Darker(Bamboo, 0.9f), 1.6f);   // le tuyau d'où coule l'eau
                cv.Piece(Capsule(128f, 38f, 140f, 38f, 2f), Darker(Bamboo, 0.9f), 1.6f);
                for (float y = 49f; y < a.y - 2f; y++) if (((int)y + frame) % 4 != 0) cv.Dot(150, (int)y, C(0.84f, 0.96f, 1f));
                if (tip) for (int k = 0; k < 9; k++) cv.Dot(140 - k % 4 + frame % 2, 76 + k, k % 3 == 0 ? Color.white : C(0.70f, 0.92f, 0.98f));
            }

            // La lanterne de pierre, à gauche ; allumée à la fin.
            bool lit = stage >= 4;
            cv.Piece(Box(13, 98, 21, 116), Stone, 2f);
            cv.Piece(Box(8, 114, 26, 121), Darker(Stone, 0.86f), 2f);
            cv.Piece(Box(9, 84, 25, 99), Stone, 2f, (x, y, c) => Mathf.Abs(x - 16.5f) < 4f && y > 86 && y < 96 ? (lit ? (y + frame) % 5 == 0 ? Darker(Glow, 1.1f) : Glow : C(0.24f, 0.24f, 0.24f)) : c);
            cv.Piece((x, y) => y > 75f && y < 86f && Mathf.Abs(x - 17f) < 3f + (y - 75f) * 1.1f, Darker(Stone, 0.8f), 2.4f, (x, y, c) => (stage == 0 || x < 12) && (x + y * 2) % 5 < 2 ? Moss : c);
            cv.Piece(Ellipse(17f, 74f, 2.6f, 3f), Stone, 1.4f);

            // Iris au bord, dès l'étape 1.
            if (stage >= 1)
            {
                foreach ((float x, float y) in new[] { (34f, 122f), (41f, 126f), (150f, 118f), (157f, 114f) })
                {
                    cv.Piece(Union(Capsule(x, y + 6f, x - 2f, y - 5f, 0.9f), Capsule(x + 2f, y + 6f, x + 4f, y - 4f, 0.9f), Capsule(x + 1f, y + 6f, x + 1f, y - 7f, 0.8f)), Lily, 0.8f);
                    cv.Piece(Ellipse(x + 1f, y - 8f, 3f, 2.4f), C(0.46f, 0.36f, 0.86f), 1.4f);
                    cv.Dot((int)x + 1, (int)y - 8, Glow);
                }
            }

            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Ce qui flotte par-dessus les carpes : nénuphars (étape 2), fleurs (3), lotus et pétales (4). Même cadre que le bassin.</summary>
        public static Color[,] Lilies(int stage, int frame)
        {
            float turn = frame * Mathf.PI * 2f / Frames;
            var cv = new VolumeCanvas(PondWidth, PondHeight);
            if (stage < 2) return cv.Finish(Ink);
            (float x, float y, float r)[] pads = { (52f, 102f, 8f), (65f, 109f, 6f), (142f, 96f, 7.4f), (126f, 72f, 5.6f), (46f, 84f, 5.4f) };
            for (int i = 0; i < (stage == 2 ? 3 : 5); i++)
            {
                (float x, float y, float r) = pads[i];
                y += Mathf.Sin(turn + i * 1.7f) * 0.6f;
                float notch = 0.6f + i;
                cv.Piece((px, py) =>
                {
                    float dx = (px - x) / r, dy = (py - y) / (r * 0.62f), a = Mathf.Repeat(Mathf.Atan2(dy, dx) - notch, Mathf.PI * 2f);
                    return dx * dx + dy * dy < 1f && a > 0.5f;
                }, Lily, 1.4f, (px, py, c) => Mathf.Repeat(Mathf.Atan2(py - y, px - x) * 5f / Mathf.PI, 1f) < 0.16f ? Darker(c, 1.25f) : c);
                if (stage >= 3 && i % 2 == 0)
                {
                    Color bloom = i == 2 ? C(1f, 0.97f, 0.92f) : C(0.98f, 0.60f, 0.76f);
                    float size = stage >= 4 ? 1.25f : 0.9f;
                    foreach (float d in new[] { -1f, 1f, -0.5f, 0.5f, 0f }) cv.Piece(Ellipse(x + d * 4.4f * size, y - 3f - (1f - Mathf.Abs(d)) * 2.6f * size, 1.8f * size, 3.2f * size), Darker(bloom, 1f - Mathf.Abs(d) * 0.1f), 1f);
                    cv.Dot((int)x, (int)(y - 3f), Glow);
                }
            }

            if (stage >= 4)
            {
                for (int i = 0; i < 9; i++)   // les pétales tombés sur l'eau
                {
                    int px = 58 + (i * 29) % 82, py = 74 + (i * 17) % 34 + (Mathf.Sin(turn + i) > 0.3f ? 1 : 0);
                    if (!Water(px, py, -7f)) continue;
                    cv.Dot(px, py, Petal);
                    cv.Dot(px + 1, py, Darker(Petal, 0.9f));
                }
            }

            return cv.Finish(Ink, 0.5f);
        }

        public const int KoiWidth = 40;
        public const int KoiHeight = 24;
        public const int KoiKinds = 4;

        /// <summary>
        /// Une carpe koï vue de dessus, tête à droite (images 0 à 3 : la queue ondule). Robes : 0 blanche à taches rouges, 1 dorée,
        /// 2 noire, rouge et blanche, 3 blanche avec un seul rond rouge sur la tête.
        /// </summary>
        public static Color[,] Koi(int kind, int frame)
        {
            var cv = new VolumeCanvas(KoiWidth, KoiHeight);
            float wag = Mathf.Sin(frame * Mathf.PI * 0.5f);
            Color white = C(0.98f, 0.96f, 0.92f), red = C(0.92f, 0.28f, 0.14f), black = C(0.14f, 0.14f, 0.18f), gold = C(0.98f, 0.70f, 0.18f);
            Color body = kind == 1 ? gold : kind == 2 ? black : white, fin = Color.Lerp(body, white, 0.35f);
            float Mid(float x) => 12f + (x < 22f ? (22f - x) * 0.16f * wag : 0f);
            float Half(float x) => x < 9f || x > 35f ? 0f : x < 26f ? 1.5f + (x - 9f) * 0.17f : 4.4f * Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow((x - 26f) / 9f, 2f)));
            foreach (float s in new[] { -1f, 1f })
            {
                cv.Piece(Capsule(27f, 12f + s * 3f, 23f, 12f + s * (8f + wag * s * 0.8f), 1.7f), fin, 1f);
                cv.Piece(Capsule(10f, Mid(10f), 4f, Mid(3f) + s * 3.4f, 1.7f), fin, 1f);
            }

            cv.Piece((x, y) => Mathf.Abs(y - Mid(x)) < Half(x), body, 2.6f, (x, y, c) =>
            {
                float v = y - Mid(x);
                if (kind == 0 && (Ellipse(28f, 12f, 3.4f, 3f)(x, y) || Ellipse(20f, 11f, 3.6f, 3.4f)(x, y) || Ellipse(13f, 12.6f, 2f, 3f)(x, y))) return red;
                if (kind == 1) return (x + (int)(v + 8f)) % 4 == 0 && x < 29 ? Darker(c, 0.84f) : c;
                if (kind == 2) return Ellipse(30f, 10.6f, 2.6f, 2.4f)(x, y) || Ellipse(19f, 13f, 3.4f, 2.6f)(x, y) ? red : Ellipse(25f, 13.6f, 2.6f, 2f)(x, y) || Ellipse(14f, 11f, 2f, 1.6f)(x, y) ? white : c;
                if (kind == 3) return Ellipse(30f, 12f, 2.7f, 2.7f)(x, y) ? red : c;
                return c;
            });
            foreach (int s in new[] { -1, 1 }) { cv.Dot(32, 12 + s * 3 - (s > 0 ? 1 : 0), Color.black); cv.Dot(35, 12 + s * 2, fin); }   // yeux, barbillons
            return cv.Finish(C(0.06f, 0.18f, 0.22f), 0.5f);
        }

        // ---------- Les macaques de l'onsen ----------

        /// <summary>Images des macaques : 0 à 7 (ils mijotent), 8 et 9 (ils tournent le dos, quand la patronne parle).</summary>
        public const int MonkeyFrames = 10;

        private static readonly Color Fur = C(0.66f, 0.56f, 0.44f);
        private static readonly Color Face = C(0.92f, 0.48f, 0.42f);

        private static void Macaque(VolumeCanvas cv, float x, float y, float size, bool shut, bool away, bool sip)
        {
            System.Func<int, int, Color, Color> hair = (px, py, c) => (px * 3 + py * 5) % 7 == 0 ? Darker(c, 0.78f) : (px * 5 + py * 2) % 9 == 0 ? Darker(c, 1.18f) : c;
            foreach (float s in new[] { -1f, 1f }) cv.Piece(Ellipse(x + s * (away ? 10.4f : 9.4f) * size, y - 1f, 2.4f * size, 2.8f * size), Face, 1f);
            cv.Piece(Union(Ellipse(x, y - 1f * size, 9.4f * size, 9f * size), Ellipse(x, y + 4f * size, 10f * size, 6f * size)), Fur, 5f * size, hair);
            if (away)
            {
                // De dos : la nuque ronde au-dessus des épaules, un épi sur le crâne.
                cv.Piece(Ellipse(x, y + 7f * size, 10.6f * size, 4f * size), Darker(Fur, 0.84f), 3f, hair);
                cv.Piece(Ellipse(x, y - 1.6f * size, 8.8f * size, 7.8f * size), Darker(Fur, 1.08f), 4.5f * size, hair);
                foreach (float s in new[] { -1f, 0f, 1f }) cv.Piece(Capsule(x + s * 1.4f, y - 8f * size, x + s * 3.4f, y - 11.4f * size, 0.9f), Darker(Fur, 0.9f), 0.6f);
                return;
            }
            cv.Piece(Union(Ellipse(x - 2.6f * size, y, 3.6f * size, 3.8f * size), Ellipse(x + 2.6f * size, y, 3.6f * size, 3.8f * size), Ellipse(x, y + 3.6f * size, 4.2f * size, 3.4f * size)), Face, 2f);
            foreach (int s in new[] { -1, 1 })
            {
                int ex = Mathf.RoundToInt(x + s * 3f * size), ey = Mathf.RoundToInt(y - 0.4f);
                cv.Dot(ex, ey, C(0.12f, 0.06f, 0.06f));
                if (shut) { cv.Dot(ex + s, ey, C(0.12f, 0.06f, 0.06f)); cv.Dot(ex + s * 2, ey - 1, C(0.40f, 0.14f, 0.12f)); }
                else { cv.Dot(ex, ey + 1, C(0.12f, 0.06f, 0.06f)); cv.Dot(ex, ey - 1, C(1f, 0.86f, 0.60f)); }
            }

            cv.Dot(Mathf.RoundToInt(x) - 1, Mathf.RoundToInt(y + 2.4f * size), Darker(Face, 0.55f));
            cv.Dot(Mathf.RoundToInt(x) + 1, Mathf.RoundToInt(y + 2.4f * size), Darker(Face, 0.55f));
            if (!sip) for (int k = -2; k <= 2; k++) cv.Dot(Mathf.RoundToInt(x) + k, Mathf.RoundToInt(y + 4.8f * size) - (Mathf.Abs(k) == 2 ? 1 : 0), Darker(Face, 0.5f));
        }

        /// <summary>Les macaques et la vapeur, dans le même cadre que <see cref="JapanLandmarkArt.Onsen"/>, à poser par-dessus.</summary>
        public static Color[,] Monkeys(int frame)
        {
            const int w = JapanLandmarkArt.OnsenWidth, h = JapanLandmarkArt.OnsenHeight;
            bool away = frame >= 8;
            float turn = frame * Mathf.PI * 2f / 8f, bob = Mathf.Sin(turn);
            var cv = new VolumeCanvas(w, h);

            // Au fond, assis sur le rocher : il se gratte la tête.
            float scratch = frame % 2 == 0 ? 0f : 1.6f;
            cv.Piece(Ellipse(122f, 63f, 9.6f, 10f), Darker(Fur, 0.94f), 5f, (x, y, c) => (x * 3 + y * 5) % 7 == 0 ? Darker(c, 0.8f) : c);
            foreach (float s in new[] { -1f, 1f }) cv.Piece(Capsule(122f + s * 6f, 69f, 122f + s * 8f, 75f, 2.8f), Darker(Fur, 0.84f), 1.6f);
            Macaque(cv, 122f, 47f, 0.92f, false, away, false);
            if (!away) cv.Piece(Union(Capsule(130f, 59f, 136f, 49f, 2.4f), Capsule(136f, 49f, 130f + scratch, 40f + scratch, 2.2f)), Fur, 1.6f);

            // Dans l'eau : le chef, une serviette pliée sur la tête, puis la maman et son petit.
            float y1 = 86f + bob * 0.8f, y2 = 93f - bob * 0.8f;
            Macaque(cv, 58f, y1, 1f, true, away, false);
            cv.Piece(Box(49, y1 - 14f, 67, y1 - 9f), C(0.98f, 0.98f, 0.96f), 1.6f, (x, y, c) => x == 52 || x == 64 ? C(0.40f, 0.56f, 0.86f) : c);
            Macaque(cv, 96f, y2, 1.06f, frame % 8 < 6, away, false);
            Macaque(cv, 110f, y2 - 3f, 0.62f, false, away, true);

            Color[,] p = cv.Finish(Ink, 0.5f);

            // La ligne d'eau : ce qui est dessous s'efface, avec un petit rond clair autour.
            foreach ((float cx, float cy, float r) in new[] { (58f, 94f, 13f), (100f, 101f, 18f) })
            {
                for (int x = (int)(cx - r - 3); x <= cx + r + 3; x++)
                {
                    for (int y = (int)cy - 6; y < cy + 12; y++)
                    {
                        float dx = (x + 0.5f - cx) / r, edge = cy + 3f * Mathf.Sqrt(Mathf.Max(0f, 1f - dx * dx)) - 2f;
                        int py = h - 1 - y;
                        if (y > edge) p[x, py] = Color.clear;
                        if (Mathf.Abs(dx) < 1f && (int)edge + 1 == y || Mathf.Abs(dx) < 0.8f && (int)edge + 4 + (frame / 2) % 2 == y && x % 5 != frame % 5) p[x, py] = C(0.95f, 1f, 1f, 0.9f);
                    }
                }
            }

            // Vapeur qui monte.
            for (int i = 0; i < 7; i++)
            {
                float up = Mathf.Repeat(frame % 8 / 8f + i * 0.37f, 1f), sx = 34f + i * 18f + Mathf.Sin(up * 5f + i) * 4f, sy = 84f - up * 66f, sr = 7f + up * 8f;
                for (int x = Mathf.Max(0, (int)(sx - sr)); x < Mathf.Min(w, sx + sr); x++)
                {
                    for (int y = Mathf.Max(0, (int)(sy - sr)); y < sy + sr; y++)
                    {
                        float d = (Mathf.Pow(x - sx, 2f) + Mathf.Pow((y - sy) * 1.3f, 2f)) / (sr * sr);
                        if (d > 1f) continue;
                        float a = Mathf.Sin(up * Mathf.PI) * (d > 0.55f ? 0.16f : 0.30f);
                        Color under = p[x, h - 1 - y];
                        Color mixed = under.a > 0.01f ? Color.Lerp(under, Color.white, a) : Color.white;
                        mixed.a = under.a + (1f - under.a) * a;
                        p[x, h - 1 - y] = mixed;
                    }
                }
            }

            return p;
        }

        // ---------- Le séchoir et le chat ----------

        public const int RackWidth = 88;
        public const int RackHeight = 72;
        public const int RackFrames = 8;

        /// <summary>Poissons ouverts qui sèchent sur une corde, et le chat à queue courte qui les veut : 0 à 4 il fixe, 5 à 7 il tend la patte.</summary>
        public static Color[,] Rack(int frame, bool cat = true)
        {
            var cv = new VolumeCanvas(RackWidth, RackHeight);
            float turn = frame * Mathf.PI * 2f / RackFrames;
            foreach (float x in new[] { 8f, 80f }) cv.Piece(Capsule(x, 8f, x, 66f, 2f), Wood, 1.8f, (px, py, c) => py % 9 == 0 ? Darker(c, 0.7f) : c);
            cv.Piece(Capsule(4f, 12f, 84f, 12f, 1.6f), Bamboo, 1.4f, (px, py, c) => px % 17 == 0 ? Darker(c, 0.6f) : c);
            for (int i = 0; i < 4; i++)
            {
                float x = 19f + i * 16f, sway = Mathf.Sin(turn + i * 0.8f) * 1.6f;
                if (i == 3)
                {
                    // Un calmar, les tentacules en bas.
                    cv.Piece((px, py) => py > 15f && py < 32f && Mathf.Abs(px - x - sway * (py - 14f) / 18f) < 3f + (py - 15f) * 0.18f, C(0.96f, 0.82f, 0.74f), 2f);
                    for (int k = -2; k <= 2; k++) cv.Piece(Capsule(x + sway + k * 1.8f, 32f, x + sway * 1.3f + k * 2.6f, 40f, 0.7f), C(0.92f, 0.70f, 0.64f), 0.6f);
                    continue;
                }

                cv.Piece((px, py) => { float t = (py - 14f) / 22f; return t > 0f && t < 1f && Mathf.Abs(px - x - sway * t) < 5.6f * Mathf.Sin(Mathf.PI * (0.16f + t * 0.80f)); }, C(0.90f, 0.66f, 0.46f), 2.4f,
                    (px, py, c) => px == (int)(x + sway * (py - 14f) / 22f) ? Darker(c, 0.66f) : (py + Mathf.Abs(px - (int)x)) % 4 == 0 ? Darker(c, 0.84f) : c);
                cv.Piece((px, py) => py > 34f && py < 40f && Mathf.Abs(px - x - sway) < (py - 33f) * 0.8f, C(0.52f, 0.56f, 0.62f), 1f);
            }

            if (!cat) return cv.Finish(Ink, 0.5f);

            // Le chat, trois couleurs, assis de dos à demi, le museau levé.
            bool reach = frame >= 5;
            float cx = 44f, lift = reach ? -2f : 0f;
            Color white = C(0.97f, 0.95f, 0.90f), ginger = C(0.92f, 0.54f, 0.20f), dark = C(0.24f, 0.20f, 0.20f);
            cv.Piece(Ellipse(cx - 9f, 61f + (frame % 4 < 2 ? 0f : -1f), 3f, 2.8f), dark, 1.4f);   // sa petite queue en pompon
            cv.Piece((x, y) => y < 67f && Ellipse(cx, 60f + lift * 0.4f, 8f, 9f)(x, y), white, 4f, (x, y, c) => Ellipse(cx - 4f, 57f, 5f, 5f)(x, y) ? ginger : Ellipse(cx + 6f, 62f, 3f, 4f)(x, y) ? dark : c);
            float hy = 49f + lift;
            foreach (float s in new[] { -1f, 1f }) cv.Piece((x, y) => y > hy - 10f && y < hy - 2f && Mathf.Abs(x - (cx + 1f + s * 4f)) < (y - hy + 10f) * 0.45f, s < 0f ? ginger : dark, 1.2f);
            cv.Piece(Ellipse(cx + 1f, hy, 7f, 5.8f), white, 3.4f, (x, y, c) => y < hy - 1f && x < cx - 1f ? ginger : y < hy - 1f && x > cx + 4f ? dark : c);
            foreach (int s in new[] { -1, 1 }) { cv.Dot((int)cx + 1 + s * 3, (int)hy - 1, C(0.42f, 0.76f, 0.30f)); cv.Dot((int)cx + 1 + s * 3, (int)hy - 2, Color.black); }   // il regarde en haut
            cv.Dot((int)cx + 1, (int)hy + 1, C(0.96f, 0.52f, 0.54f));
            if (reach) cv.Piece(Capsule(cx + 5f, 56f, cx + 9f + (frame == 6 ? 1f : 0f), frame == 6 ? 41f : 45f, 2f), white, 1.6f);
            foreach (float fx in new[] { cx - 3f, cx + 4f }) if (!reach || fx < cx) cv.Piece(Ellipse(fx, 66f, 2.6f, 1.8f), white, 1f);
            return cv.Finish(Ink, 0.5f);
        }

        // ---------- Le balai ----------

        public const int SweepWidth = 72;
        public const int SweepHeight = 80;
        public const int SweepFrames = 8;

        /// <summary>Le balai de bambou, le tas de pétales, et ceux qui retombent aussitôt (0 à 7) ; les mains de la gardienne sont en haut à gauche.</summary>
        public static Color[,] Sweep(int frame)
        {
            var cv = new VolumeCanvas(SweepWidth, SweepHeight);
            float swing = Mathf.Sin(frame * Mathf.PI * 2f / 8f) * 6f;
            Vector2 hand = new Vector2(8f, 46f), foot = new Vector2(24f + swing, 66f);
            cv.Piece((x, y) => y < 76f && Ellipse(51f, 75f, 17f, 10f)(x, y), Petal, 5f, (x, y, c) => (x * 3 + y * 5) % 7 == 0 ? Color.white : (x * 5 + y * 3) % 8 < 2 ? C(0.96f, 0.56f, 0.72f) : c);   // le tas

            cv.Piece(Capsule(hand.x - 3f, hand.y - 14f, foot.x, foot.y - 6f, 1.2f), Bamboo, 1.2f, (x, y, c) => y % 8 == 0 ? Darker(c, 0.66f) : c);
            Vector2 way = (foot - hand).normalized, across = new Vector2(-way.y, way.x);
            for (int k = -4; k <= 4; k++)
            {
                Vector2 end = foot + way * 9f + across * k * 1.9f;
                cv.Piece(Capsule(foot.x - way.x * 7f, foot.y - way.y * 7f, end.x, Mathf.Min(76f, end.y), 0.8f), k % 2 == 0 ? Wood : Darker(Wood, 0.76f), 0.6f, null, 0f);
            }

            Color[,] p = cv.Finish(C(0.42f, 0.16f, 0.24f), 0.4f);
            for (int i = 0; i < 9; i++)   // et il en tombe toujours
            {
                float down = Mathf.Repeat(frame / 8f + i * 0.31f, 1f);
                int px = (int)(10f + (i * 23) % 56 + Mathf.Sin(down * 7f + i) * 3f), py = SweepHeight - 1 - (int)(down * 72f);
                for (int k = 0; k < 2; k++) if (px + k < SweepWidth) p[px + k, py] = k == 0 ? Petal : Darker(Petal, 0.88f);
            }

            return p;
        }
    }
}
