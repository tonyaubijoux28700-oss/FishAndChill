using System;
using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.DetailedFish;
using static FishAndChill.Editor.PrehistoricArt;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Long Vuong, le Roi-Dragon de la baie d'Ha Long, en pièces animées. De profil, tête à droite : long corps de jade, mince comme un serpent, qui ondule derrière la tête,
    /// ventre à plaques de bronze gravées, crête de flammes, bois de cerf, crinière et barbe d'or sombre. Sur son dos poussent des
    /// pitons de calcaire couverts de jungle, ceux que la légende lui fait semer dans la baie ; dans sa griffe de devant, sa perle.
    /// </summary>
    public static class PearlDragonArt
    {
        public const int Width = 572;
        public const int Height = 276;

        private static readonly Color Abyss = C(7, 22, 24);
        private static readonly Color Jade = C(13, 52, 47);
        private static readonly Color Light = C(66, 138, 106);
        private static readonly Color Bronze = C(142, 98, 46);
        private static readonly Color Gold = C(226, 178, 84);
        private static readonly Color Umber = C(84, 28, 18);
        private static readonly Color Bone = C(226, 214, 180);
        private static readonly Color Stone = C(132, 136, 128);
        private static readonly Color Maw = C(64, 8, 20);
        private static readonly Color Glow = C(206, 255, 232);
        private static readonly Color Ink = C(5, 9, 11);

        private const float UpperHeading = 10f;
        private const float JawHeading = -31f;
        private const float Open = UpperHeading - JawHeading;
        private static readonly Vector2 Hinge = N(438, 134);
        private static readonly Vector2 PearlAt = N(440, 45);

        // Le corps se mesure le long de l'échine, depuis le museau. La tête ne se courbe pas.
        private const float Neck = 122f;
        private static readonly BodyWave Wave = new BodyWave { Center = 553f, Axis = 126f, Coil = 43f, Period = 224f, Phase = 2.15f, Girth = 100f, Neck = Neck };
        private static readonly SerpentCurve Curved = new SerpentCurve(Wave);
        private static float _length;

        private static float Length
        {
            get
            {
                if (_length <= 0f) Curved.ToBody(27f, Curved.Height(27f, out _), out _length, out _);
                return _length;
            }
        }

        private static float Radius(float far) => Curve(far, Neck - 20f, 23f, Neck + 20f, 20f, 210f, 20.5f, 300f, 19.5f, 400f, 16.5f, 500f, 12f, 580f, 8f, Length, 3f);

        /// <summary>Un point de l'échine à cette distance du museau : <paramref name="back"/> pointe vers le dos, <paramref name="way"/> vers la queue.</summary>
        private static Vector2 Spine(float far, out Vector2 back, out Vector2 way, out float radius)
        {
            Vector2 at = Curved.ToImage(far, 0f);
            back = (Curved.ToImage(far, 4f) - at).normalized;
            way = (Curved.ToImage(far + 3f, 0f) - Curved.ToImage(far - 3f, 0f)).normalized;
            radius = Radius(far);
            return at;
        }

        /// <summary>Les prochaines pièces sont portées par l'échine à cet endroit.</summary>
        private static Vector2 Hold(float far, float off, float turn)
        {
            Vector2 at = Curved.ToImage(far, off);
            BeastCutter.Active?.Hold(at, turn);
            return at;
        }

        /// <summary>La découpe en pièces animées.</summary>
        public static BeastCutter Animated() => BeastCutter.Run(() => Draw());

        public static Color[,] Draw()
        {
            var p = new Color[Width, Height];

            // Le côté du fond : pattes, pitons et flammes de la queue, portés par l'échine.
            Paddle(p, "Patte avant du fond", 226f, 0.5f, 0.66f, 2.2f);
            Paddle(p, "Patte arrière du fond", 436f, 0.5f, 0.6f, 0.4f);
            Pitons(p);
            Vector2 tail = Hold(Length - 2f, 0f, 1f);
            TailFlames(p, tail);
            Swing(p, "Flammes de la queue", tail, 20f, 40f, 0.6f, 0.8f, 1.2f);

            // Ce qui se courbe : le corps et sa crête.
            BeastCutter.Active?.Release();
            Crest(p);
            Flesh(p);
            Still(p, "Corps");

            Paddle(p, "Patte arrière", 402f, 1f, 0.72f, 1.5f);

            // La tête, portée par la nuque sans jamais se tordre.
            Hold(Neck, 0f, 0f);
            Antler(p, Hinge + N(22, 46), 14f, 0.55f, 0.9f);
            Still(p, "Bois du fond");
            Mane(p);

            // La gueule.
            Throat(p, true);
            Still(p, "Palais");
            Throat(p, false);
            for (int i = 0; i < 6; i++) Needle(p, JawAt(N(26 + i * 12, 1)), JawWay(96f), 10f - i % 2 * 3f, 2.2f, 0.55f);
            JawMoves(p, "Gueule", 1f);
            Tongue(p);
            JawMoves(p, "Langue", 0.5f);
            for (int i = 0; i < 12; i++)
            {
                float s = 12f + i * 8.6f;
                Needle(p, HeadAt(N(s, UpperLip(s) + 3f)), N(-0.1f, -1f), i == 10 ? 30f : i == 7 ? 20f : 10f + 5f * Hash(i, 3, 1201), i == 10 ? 4f : 2.7f, 1f);
            }

            Head(p);
            Still(p, "Tête");
            Eye(p);

            for (int i = 0; i < 9; i++)
            {
                float u = 16f + i * 9.4f;
                Needle(p, JawAt(N(u, 0f)), JawWay(96f), i == 8 ? 25f : i == 5 ? 17f : 9f + 5f * Hash(i, 7, 1203), i == 8 ? 3.8f : 2.6f, 1f);
            }

            LowerJaw(p);
            JawMoves(p, "Mâchoire", 1f);

            Antler(p, Hinge + N(0, 45), 0f, 1f, 1f);
            Still(p, "Bois");

            // La griffe de devant, qui serre la perle.
            Vector2 shoulder = Hold(196f, -7f, 0.35f);
            Leg(p, shoulder, shoulder + N(2f, -46f), PearlAt + N(-30f, 0f), 1.06f, 0.78f, 0f, true);
            Swing(p, "Patte de la perle", shoulder, 7f, 100f, 0.8f, 0.6f, 0.8f);

            Hold(Neck, 0f, 0f);
            Vector2 o = Hinge - N(350, 160);
            Whisker(p, o + N(452, 198), o + N(478, 246), o + N(430, 248), o + N(388, 248), o + N(384, 290));
            Swing(p, "Moustache du haut", o + N(452, 198), 17f, 90f, 0.7f, 1.9f, 0.2f);
            Whisker(p, o + N(450, 174), o + N(480, 138), o + N(462, 110), o + N(440, 84), o + N(470, 62));
            Swing(p, "Moustache du bas", o + N(450, 174), 17f, 90f, 0.7f, 1.9f, 1.4f);

            if (Cutting)
            {
                Still(p, "Reste");
                BeastCutter.Active.Wave = Wave;
                BeastCutter.Active.Ink = Ink;
                BeastCutter.Active.InkForce = 0.62f;
            }

            PixelArt.SelectiveOutline(p, Ink, 0.62f);
            return p;
        }

        private static Color Solid(Color c)
        {
            c.a = 1f;
            return c;
        }

        private static Vector2 Bend(Vector2 a, Vector2 b, Vector2 c, float k) => Vector2.Lerp(Vector2.Lerp(a, b, k), Vector2.Lerp(b, c, k), k);

        private static float Noise(float x, float y) => Mathf.PerlinNoise(x + 31.7f, y + 12.3f) - 0.5f;

        /// <summary>Un membre rond qui suit une courbe : <paramref name="paint"/> reçoit la place le long (0 à 1) et en travers (-1 à 1, 1 vers la lumière).</summary>
        private static void Rod(Color[,] p, Vector2 a, Vector2 b, Vector2 c, Func<float, float> radius, Func<float, float, Color> paint)
        {
            float length = Vector2.Distance(a, b) + Vector2.Distance(b, c);
            for (int pass = 0; pass < 2; pass++)
            for (float k = 0f; k <= 1f; k += 0.35f / length)
            {
                Vector2 at = Bend(a, b, c, k), way = (Bend(a, b, c, Mathf.Min(1f, k + 0.02f)) - Bend(a, b, c, Mathf.Max(0f, k - 0.02f))).normalized, side = new Vector2(-way.y, way.x);
                if (side.y < 0f || (Mathf.Abs(side.y) < 0.15f && side.x > 0f)) side = -side;
                float r = radius(k);
                for (float s = -r - (pass == 0 ? 1f : 0f); s <= r + (pass == 0 ? 1f : 0f); s += 0.45f)
                {
                    Vector2 q = at + side * s;
                    if (q.x < 1f || q.y < 1f || q.x > Width - 2f || q.y > Height - 2f) continue;
                    Dot(p, q, pass == 0 ? Ink : Solid(paint(k, s / Mathf.Max(0.5f, r))));
                }
            }
        }

        // =====================================================================
        // Le corps
        // =====================================================================

        private static void Flesh(Color[,] p)
        {
            for (int x = 1; x < Width - 1; x++)
            for (int y = 1; y < Height - 1; y++)
            {
                Curved.ToBody(x, y, out float far, out float off);
                if (far < Neck - 20f || far > Length) continue;
                float radius = Radius(far), u = off / radius;
                if (Mathf.Abs(u) > 1f) continue;
                float round = Mathf.Sqrt(Mathf.Max(0f, 1f - u * u)), light = 0.3f + 0.42f * round + 0.34f * Mathf.Max(0f, u * 0.8f + round * 0.45f);
                p[x, y] = Solid(Skin(x, y, far, u, radius, light));
            }
        }

        private static Color Skin(float x, float y, float far, float u, float radius, float light)
        {
            float grain = Noise(x * 0.36f, y * 0.36f), cloud = Noise(x * 0.04f, y * 0.04f + 7f);
            const float edge = -0.42f;
            if (u < edge)
            {
                // Le ventre : de larges plaques de bronze qui se recouvrent, gravées d'un filet et d'un point comme un tambour.
                float bow = far + (u - edge) * (u - edge) * 8f, plate = Mathf.Repeat(bow / 8f, 1f), v = Mathf.InverseLerp(edge, -1f, u);
                Color c = Color.Lerp(Bronze, Gold, 0.25f + cloud);
                c = Color.Lerp(c, C(54, 112, 92), Mathf.InverseLerp(0.1f, 0.34f, Noise(x * 0.12f + 40f, y * 0.12f)) * 0.75f);
                light += plate < 0.16f ? -0.5f : plate < 0.36f ? 0.34f : -0.1f * plate;
                if (plate > 0.56f && plate < 0.68f && v > 0.12f && v < 0.9f) light -= 0.2f;
                if (v < 0.1f) light -= 0.3f;
                return Shade(c, light + 0.12f + grain * 0.18f);
            }

            // Les écailles : en quinconce, plus petites vers la queue, bord usé et doré par endroits.
            float size = Mathf.Lerp(4.6f, 8f, Mathf.InverseLerp(5f, 20f, radius)), across = (u - edge) * radius / (size * 0.62f);
            int row = Mathf.FloorToInt(across);
            float column = far / size + (row % 2 == 0 ? 0f : 0.5f), sx = Mathf.Repeat(column, 1f), sy = across - row - 0.5f, arc = sx + 1.5f * sy * sy - 0.28f;
            float one = Hash(Mathf.FloorToInt(arc < 0f ? column - 1f : column) + 400, row + 20, 1205), from = arc < 0f ? arc + 1f : arc;
            Color skin = Color.Lerp(Jade, Light, Mathf.Clamp01(0.12f + cloud * 0.9f + (one - 0.5f) * 0.5f));
            skin = Color.Lerp(skin, Abyss, Mathf.InverseLerp(0.1f, 0.95f, u + cloud) * 0.7f);
            // La racine de l'écaille est dans l'ombre de sa voisine ; son bout accroche la lumière.
            light += from < 0.16f ? -0.4f : from > 0.82f ? 0.3f : -0.1f + 0.22f * from;
            if (from > 0.82f && one > 0.72f && radius > 13f) skin = Color.Lerp(skin, Gold, 0.5f);
            // Une rangée d'écailles d'or au bord du ventre.
            if (row == 0) skin = Color.Lerp(skin, Bronze, 0.7f);

            // De vieilles balafres pâles.
            foreach ((float s, float w) in new[] { (318f, 1.6f), (326f, 2f), (334f, 1.3f) })
            {
                float off = Mathf.Abs(far - s - u * 9f + Noise(y * 0.2f, s) * 1.6f);
                if (off < w * (1f - u * u * 1.5f)) return Shade(C(126, 138, 112), light + 0.12f);
                if (off < w * (1f - u * u * 1.5f) + 1.4f) light -= 0.2f;
            }

            return Shade(skin, light + 0.2f + grain * 0.2f);
        }

        /// <summary>Une langue de flamme, braise sombre à la racine et or au bout.</summary>
        private static void Flame(Color[,] p, Vector2 root, Vector2 bend, Vector2 tip, float wide, float dim) =>
            Rod(p, root, bend, tip, k => wide * Mathf.Pow(1f - k, 0.8f) * (0.75f + 0.5f * Mathf.Sin(Mathf.Min(1f, k * 2.2f) * Mathf.PI * 0.5f)) + 0.3f, (k, f) =>
            {
                float ray = Mathf.Repeat(f * 1.6f + k * 1.2f, 1f);
                Color c = Color.Lerp(Color.Lerp(Umber, Bronze, Mathf.Clamp01(k * 1.7f)), Gold, Mathf.InverseLerp(0.45f, 1f, k));
                return Shade(c, dim * (0.82f + 0.3f * f + (ray < 0.22f ? -0.3f : ray < 0.45f ? 0.14f : 0f)));
            });

        /// <summary>La crête : des flammes couchées vers la queue, courtes dans les creux du S, hautes sur les bosses.</summary>
        private static void Crest(Color[,] p)
        {
            int i = 0;
            for (float far = Length - 10f; far > Neck + 4f; far -= 9.5f, i++)
            {
                Vector2 at = Spine(far, out Vector2 back, out Vector2 way, out float r);
                float tall = (7f + r * 0.62f) * (0.8f + 0.45f * Hash(i, 5, 1207));
                Vector2 root = at + back * (r - 3f);
                Flame(p, root, root + back * tall * 0.75f + way * tall * 0.1f, root + back * tall * 0.95f + way * tall * 0.9f, 2.6f + r * 0.09f, 0.95f);
            }
        }

        private static void TailFlames(Color[,] p, Vector2 root)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = Mathf.Lerp(82f, 262f, i / 6f) * Mathf.Deg2Rad, l = i % 2 == 0 ? 40f : 29f;
                Vector2 way = N(Mathf.Cos(a), Mathf.Sin(a));
                // Les flammes de gauche n'ont pas la place de s'étaler.
                if (way.x < 0f) l = Mathf.Min(l, 25f / Mathf.Max(0.3f, -way.x));
                Flame(p, root, root + way * l * 0.6f + N(-way.y, way.x) * 7f, root + way * l, 4.2f, 1f);
            }
        }

        // =====================================================================
        // Les pitons de la baie
        // =====================================================================

        private static void Pitons(Color[,] p)
        {
            Piton(p, 362f, 20f, 42f, 9);
            Piton(p, 250f, 22f, 50f, 3);
            Piton(p, 326f, 24f, 56f, 5);
            Piton(p, 287f, 32f, 72f, 1);
        }

        /// <summary>Un piton de calcaire : parois droites striées, sommet rond, jungle accrochée, anneau de marée à la base.</summary>
        private static void Piton(Color[,] p, float far, float wide, float tall, int seed)
        {
            // Il penche avec le dos, un peu moins que lui.
            Vector2 foot = Hold(far, 14f, 0.8f);
            Vector2 at = Spine(far, out Vector2 back, out _, out float r), up = (back + N(0f, 0.9f)).normalized, side = N(up.y, -up.x);
            Vector2 root = at + back * (r - 7f);
            for (int x = 1; x < Width - 1; x++)
            for (int y = 1; y < Height - 1; y++)
            {
                Vector2 q = N(x, y) - root;
                float t = Vector2.Dot(q, up) / (tall + 7f), s = Vector2.Dot(q, side);
                if (t < 0f || t > 1.1f) continue;
                float half = wide * 0.5f * Curve(t, 0f, 1.06f, 0.12f, 0.9f, 0.3f, 1f, 0.62f, 0.86f, 0.84f, 0.66f, 0.95f, 0.42f, 1.02f, 0f);
                half += Noise(y * 0.16f + seed * 9f, s > 0f ? 2f : 9f) * wide * 0.22f;
                float v = s / Mathf.Max(0.5f, half);
                if (Mathf.Abs(v) > 1f) continue;
                float streak = Noise(s * 0.42f + seed * 5f, t * 2.4f), grain = Noise(x * 0.4f, y * 0.4f), ledge = Mathf.Repeat(t * 6f + Noise(s * 0.1f, seed) * 2f, 1f);
                // La face gauche prend la lumière, la droite tombe dans l'ombre.
                float light = 0.84f - 0.4f * v * Mathf.Abs(v) - 0.12f * v + streak * 0.9f + grain * 0.24f - (ledge < 0.14f ? 0.2f : 0f);
                Color c = Color.Lerp(Stone, C(176, 160, 128), Mathf.Clamp01(streak * 2f));
                if (t < 0.2f) c = Color.Lerp(c, C(52, 62, 54), 0.7f);
                float jungle = Noise(x * 0.15f + seed * 3f, y * 0.15f) + Curve(t, 0f, -0.34f, 0.4f, -0.12f, 0.75f, 0.1f, 1f, 0.4f) - (Mathf.Abs(v) > 0.8f ? -0.12f : 0f);
                if (jungle > 0.08f)
                {
                    float leaf = Noise(x * 0.55f + seed, y * 0.55f);
                    c = Color.Lerp(C(22, 56, 30), C(92, 138, 58), Mathf.Clamp01(0.45f + leaf * 1.5f - v * 0.35f));
                    light = 0.95f + leaf * 0.5f - 0.2f * v;
                }

                p[x, y] = Solid(Shade(c, light));
            }

            // Des arbres penchés au sommet, et des lianes.
            for (int i = 0; i < 16; i++)
            {
                float t = Mathf.Lerp(0.34f, 1f, Hash(i, seed, 1209)), s = (Hash(i, seed + 3, 1209) - 0.5f) * wide * (1.15f - t * 0.5f);
                Vector2 q = root + up * (t * (tall + 7f)) + side * s;
                float size = 1.1f + 1.3f * Hash(i, seed + 5, 1209);
                Disc(p, q.x, q.y, size + 0.8f, C(14, 36, 24));
                Disc(p, q.x - 0.5f, q.y + 0.6f, size, C(40, 80, 40));
                Disc(p, q.x - 0.9f, q.y + 1.2f, size * 0.4f, C(98, 138, 62));
            }

            Swing(p, "Piton " + seed, foot, 1.5f, 70f, 1f, 0.5f, seed);
        }

        // =====================================================================
        // Les pattes et la perle
        // =====================================================================

        /// <summary>Une patte qui pagaie : repliée vers l'arrière au coude, portée par l'échine.</summary>
        private static void Paddle(Color[,] p, string name, float far, float dim, float size, float phase)
        {
            Vector2 hip = Hold(far, -Radius(far) * 0.35f, 0.55f);
            Leg(p, hip, hip + N(-22f, -44f) * size, hip + N(24f, -66f) * size, dim, size, -22f, false);
            Swing(p, name, hip, 24f, 92f * size, 0.75f, 1.3f, phase);
        }

        /// <summary>Une patte écaillée, flammes au coude, quatre longs doigts aux serres recourbées.</summary>
        private static void Leg(Color[,] p, Vector2 hip, Vector2 knee, Vector2 wrist, float dim, float size, float heading, bool pearl)
        {
            Vector2 elbow = Bend(hip, knee, wrist, 0.56f), out_ = (knee - Vector2.Lerp(hip, wrist, 0.5f)).normalized;
            for (int i = 0; i < 4; i++)
            {
                Vector2 way = Quaternion.Euler(0f, 0f, -34f + i * 20f) * out_;
                Vector2 root = elbow + out_ * 3f + N(-4f + i * 2f, 0f);
                Flame(p, root, root + way * 12f * size, root + way * (22f - i % 2 * 6f) * size + N(-9f, 2f), 3.2f * size, dim * 0.95f);
            }

            Color Scale(float k, float f, float r, float long_)
            {
                float s = k * long_ / 6.4f, a = f * r / 4.4f + 20f;
                int row = Mathf.FloorToInt(a);
                float sx = Mathf.Repeat(s + (row % 2 == 0 ? 0f : 0.5f), 1f), sy = a - row - 0.5f, arc = sx + 1.4f * sy * sy;
                Color c = Color.Lerp(Jade, Light, 0.16f + 0.3f * Hash(Mathf.FloorToInt(s) + 50, row, 1211));
                return Shade(c, dim * (0.78f + 0.34f * f + (arc < 0.2f ? -0.32f : arc > 0.8f && arc < 1f ? 0.22f : 0f)));
            }

            float long_ = Vector2.Distance(hip, knee) + Vector2.Distance(knee, wrist);
            float Thick(float k) => size * Curve(k, 0f, 3f, 0.03f, 10f, 0.08f, 14.5f, 0.2f, 15.5f, 0.42f, 11f, 0.56f, 9.6f, 0.72f, 9f, 0.9f, 6.6f, 1f, 7.4f);
            Rod(p, hip, knee, wrist, Thick, (k, f) => f < -0.5f && k > 0.5f ? Shade(Bronze, dim * (0.8f - (Mathf.Repeat(k * long_ / 6f, 1f) < 0.24f ? 0.3f : 0f))) : Scale(k, f, Thick(k), long_));

            Vector2 Dir(float a) => N(Mathf.Cos((heading + a) * Mathf.Deg2Rad), Mathf.Sin((heading + a) * Mathf.Deg2Rad));
            void Toe(Vector2 from, Vector2 bend, Vector2 to, Vector2 hook, Vector2 tip)
            {
                Rod(p, from, bend, to, k => size * (4.4f - 1.1f * k + 0.8f * Mathf.Sin(k * 9.4f)), (k, f) =>
                    Shade(Color.Lerp(Jade, Light, 0.3f), dim * (0.85f + 0.36f * f - (Mathf.Repeat(k * 4f, 1f) < 0.2f ? 0.3f : 0f))));
                Rod(p, to, hook, tip, k => size * 3.4f * Mathf.Pow(1f - k, 0.7f) + 0.3f, (k, f) =>
                    Shade(Color.Lerp(C(38, 30, 26), Bone, Mathf.InverseLerp(0.05f, 0.75f, k + 0.12f * f)), dim * (0.95f + 0.36f * f)));
            }

            if (!pearl)
            {
                Toe(wrist - Dir(0f) * 2f, wrist - Dir(-50f) * 12f, wrist + Dir(-130f) * 15f * size, wrist + Dir(-120f) * 25f * size, wrist + Dir(-100f) * 27f * size);
                foreach (float a in new[] { 34f, 8f, -24f })
                    Toe(wrist + Dir(a) * 2f, wrist + (Dir(a) * 13f + N(0f, 6f)) * size, wrist + Dir(a) * 24f * size, wrist + (Dir(a) * 37f + N(0f, 3f)) * size, wrist + (Dir(a - 14f) * 38f + N(0f, -9f)) * size);
                return;
            }

            // Deux doigts derrière la perle, deux devant : elle est bien tenue.
            Vector2 o = PearlAt;
            Toe(wrist + N(0f, 3f), o + N(-18f, 24f), o + N(0f, 20f), o + N(14f, 20f), o + N(17f, 6f));
            Pearl(p);
            Toe(wrist + N(0f, -3f), o + N(-20f, -20f), o + N(-5f, -18f), o + N(12f, -18f), o + N(15f, -3f));
            Toe(wrist, o + N(-24f, 2f), o + N(-13f, -3f), o + N(0f, -8f), o + N(3f, 5f));
        }

        private static void Pearl(Color[,] p)
        {
            const float r = 15.5f;
            for (int x = -20; x <= 20; x++)
            for (int y = -20; y <= 20; y++)
            {
                float d = Mathf.Sqrt(x * x + y * y);
                if (d > r) continue;
                // Nacre : un coeur blanc, des reflets de jade et de rose qui tournent.
                float swirl = Noise(x * 0.11f + y * 0.05f + 60f, y * 0.13f - x * 0.04f), near = Vector2.Distance(N(x, y), N(-4f, 5f));
                Color c = Color.Lerp(Color.white, Glow, Mathf.InverseLerp(2f, 11f, near + swirl * 8f));
                c = Color.Lerp(c, C(96, 206, 178), Mathf.InverseLerp(9f, 20f, near + swirl * 10f));
                c = Color.Lerp(c, C(255, 208, 206), Mathf.InverseLerp(0.1f, 0.3f, swirl) * 0.5f);
                if (d > r - 1.3f) c = Color.Lerp(c, C(48, 142, 128), 0.6f);
                Dot(p, PearlAt + N(x, y), Solid(c));
            }
        }

        // =====================================================================
        // La tête : dessinée le long de son axe, gueule ouverte
        // =====================================================================

        private static Vector2 Turned(float heading, Vector2 q)
        {
            float a = heading * Mathf.Deg2Rad;
            return Hinge + N(q.x * Mathf.Cos(a) - q.y * Mathf.Sin(a), q.x * Mathf.Sin(a) + q.y * Mathf.Cos(a));
        }

        private static Vector2 HeadAt(Vector2 q) => Turned(UpperHeading, q);
        private static Vector2 JawAt(Vector2 q) => Turned(JawHeading, q);
        private static Vector2 JawWay(float degrees) => N(Mathf.Cos((JawHeading + degrees) * Mathf.Deg2Rad), Mathf.Sin((JawHeading + degrees) * Mathf.Deg2Rad));

        private static void JawMoves(Color[,] p, string name, float share) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = name, Move = BeastMove.Jaw, Pivot = Hinge, Amount = (-Open - 2f) * share, Rest = Open * share, Flex = 1f });

        private static float SkullTop(float s) => Curve(s, -38f, 8f, -34f, 24f, -22f, 39f, -4f, 47f, 16f, 50f, 32f, 46f, 44f, 35f, 58f, 27f, 74f, 25f, 88f, 29f, 98f, 33f, 108f, 29f, 115f, 18f, 118f, 4f);
        private static float SkullLow(float s) => s > 0f ? UpperLip(s) : Curve(s, -38f, 4f, -33f, -14f, -22f, -25f, -10f, -24f, 0f, -10f);
        private static float UpperLip(float s) => Curve(s, 0f, -10f, 5f, -2f, 22f, -4f, 44f, 2f, 66f, 1f, 86f, -4f, 102f, -10f, 112f, -9f, 118f, 2f);
        private static float JawTop(float u) => Curve(u, -14f, 2f, 0f, 5f, 12f, 1f, 50f, -2f, 80f, 1f, 94f, 7f, 102f, 8f, 106f, 3f);
        private static float JawLow(float u) => Curve(u, -14f, -6f, 0f, -21f, 20f, -24f, 54f, -20f, 82f, -16f, 98f, -8f, 106f, 1f);

        private static void Head(Color[,] p)
        {
            for (float s = -38f; s <= 118f; s += 0.5f)
            for (float d = SkullLow(s); d <= SkullTop(s); d += 0.5f)
            {
                Vector2 at = HeadAt(N(s, d));
                float top = SkullTop(s), low = SkullLow(s), v = (d - low) / Mathf.Max(1f, top - low), lip = d - UpperLip(s);
                float cloud = Noise(at.x * 0.05f, at.y * 0.05f), grain = Noise(at.x * 0.34f, at.y * 0.34f);
                float light = 0.5f + 0.56f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.7f) + grain * 0.2f;
                Color c = Color.Lerp(Jade, Light, Mathf.Clamp01(0.2f + cloud));
                c = Color.Lerp(c, Abyss, Mathf.InverseLerp(0.7f, 1f, v) * 0.5f);

                // De grosses écailles osseuses, rondes, plus fines vers le nez.
                float size = Mathf.Lerp(9.5f, 6f, Mathf.InverseLerp(0f, 90f, s)), near = Pebble(s / size, d / size, out float one);
                light += near > 0.55f ? -0.34f : near < 0.2f ? 0.2f : 0f;
                light += (one - 0.5f) * 0.24f;
                if (one > 0.8f && near < 0.4f) c = Color.Lerp(c, Bronze, 0.45f);

                // Joue : un pli sombre, puis une rangée de plaques d'or le long des lèvres.
                float cheek = Mathf.Abs(N(s + 6f, d - 12f).magnitude - 21f);
                if (s < 14f && cheek < 1.8f) light -= 0.4f; else if (s < 14f && cheek < 4f) light += 0.2f;
                float eye = N(s - 30f, (d - 28f) * 1.1f).magnitude;
                if (eye < 19f) light -= Mathf.InverseLerp(19f, 10f, eye) * 0.5f;

                // Les rides du museau, froncé de colère, et la narine.
                if (s > 46f && s < 92f && v > 0.34f)
                {
                    float fold = Mathf.Repeat((s + 6f * v) / 9f, 1f);
                    light += fold < 0.2f ? -0.36f : fold < 0.5f ? 0.2f : 0f;
                }

                float nose = N(s - 101f, (d - 18f) * 1.3f).magnitude;
                if (nose < 4.6f) light = 0.12f; else if (nose < 8f) light += 0.26f;

                if (s > 4f && lip < 7f)
                {
                    c = lip < 2.6f ? Color.Lerp(Maw, C(170, 52, 60), 0.6f) : Bronze;
                    light = lip < 2.6f ? 0.9f : 0.95f - (Mathf.Repeat(s / 8f, 1f) < 0.16f ? 0.4f : 0f) + (lip > 5.4f ? 0.24f : 0f) + grain * 0.3f;
                }
                else if (s > 4f && lip < 8.6f) light -= 0.36f;

                Dot(p, at, Solid(Shade(c, light)));
            }

            // Le mufle se relève en volute de flammes, la crête royale des vieux dragons du pays.
            Rod(p, HeadAt(N(88, 25)), HeadAt(N(112, 44)), HeadAt(N(98, 62)), k => 7.4f - 2.6f * k, Scroll);
            Rod(p, HeadAt(N(98, 62)), HeadAt(N(86, 72)), HeadAt(N(80, 58)), k => 4.8f - 2.8f * k, Scroll);
            Flame(p, HeadAt(N(80, 24)), HeadAt(N(82, 40)), HeadAt(N(66, 48)), 4f, 1f);

            // Épines d'os derrière la joue.
            for (int i = 0; i < 4; i++)
            {
                Vector2 root = HeadAt(N(-30f + i * 5f, -8f - i * 4f));
                Rod(p, root, root + N(-12f, -1f), root + N(-24f + i * 3f, -7f - i * 3f), k => 4f * (1f - k) + 0.4f, (k, f) => Shade(Color.Lerp(C(44, 84, 66), Bone, k * 1.5f), 0.85f + 0.35f * f));
            }
        }

        private static Color Scroll(float k, float f) =>
            Shade(Color.Lerp(Color.Lerp(Jade, Light, 0.3f), Gold, Mathf.Clamp01(k * 0.7f + (Mathf.Abs(f) < 0.2f ? 0.3f : 0f))), 0.88f + 0.32f * f - (Mathf.Repeat(k * 6f + f * 0.3f, 1f) < 0.16f ? 0.28f : 0f));

        /// <summary>Distance à l'écaille ronde la plus proche, posées au hasard une par case.</summary>
        private static float Pebble(float u, float v, out float one)
        {
            int cu = Mathf.FloorToInt(u), cv = Mathf.FloorToInt(v);
            float best = 9f;
            one = 0f;
            for (int a = -1; a <= 1; a++)
            for (int b = -1; b <= 1; b++)
            {
                float x = cu + a + 0.2f + Hash(cu + a + 90, cv + b + 90, 1213) * 0.6f, y = cv + b + 0.2f + Hash(cu + a + 90, cv + b + 90, 1215) * 0.6f;
                float d = Mathf.Sqrt((u - x) * (u - x) + (v - y) * (v - y));
                if (d >= best) continue;
                best = d;
                one = Hash(cu + a + 90, cv + b + 90, 1217);
            }

            return best;
        }

        private static void LowerJaw(Color[,] p)
        {
            // La barbe : des mèches d'or sombre, de plus en plus longues vers le menton.
            for (int i = 0; i < 16; i++)
            {
                float u = 12f + i * 5.6f, l = 18f + 26f * Hash(i, 9, 1219);
                Strand(p, JawAt(N(u, JawLow(u) + 5f)), N(-8f - 5f * Hash(i, 2, 1219), -l * 0.55f), N(-26f + i, -l), 2.7f, i);
            }

            for (float u = -14f; u <= 106f; u += 0.5f)
            for (float w = JawLow(u); w <= JawTop(u); w += 0.5f)
            {
                Vector2 at = JawAt(N(u, w));
                float v = (w - JawLow(u)) / Mathf.Max(1f, JawTop(u) - JawLow(u)), lip = JawTop(u) - w, grain = Noise(at.x * 0.34f, at.y * 0.34f), cloud = Noise(at.x * 0.05f, at.y * 0.05f);
                float light = 0.5f + 0.5f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI * 0.66f) + grain * 0.2f, near = Pebble(u / 7f + 30f, w / 7f + 30f, out float one);
                Color c = Color.Lerp(Jade, Light, Mathf.Clamp01(0.2f + cloud + (one - 0.5f) * 0.3f));
                light += near > 0.55f ? -0.32f : near < 0.2f ? 0.18f : 0f;
                // Le dessous du menton reprend les plaques de bronze du ventre.
                if (v < 0.34f)
                {
                    c = Color.Lerp(Bronze, Gold, 0.2f + cloud);
                    light = 0.62f + v + (Mathf.Repeat((u + w * 0.4f) / 8.5f, 1f) < 0.18f ? -0.36f : 0.08f);
                }

                if (u > 4f && lip < 2.4f) { c = C(140, 40, 50); light = 0.9f; }
                else if (u > 4f && lip < 6.4f) { c = Bronze; light = 0.95f - (Mathf.Repeat(u / 8f, 1f) < 0.16f ? 0.4f : 0f); }
                Dot(p, at, Solid(Shade(c, light)));
            }
        }

        /// <summary>La joue tendue : la moitié du haut (le palais) reste au crâne, celle du bas suit la mâchoire.</summary>
        private static void Throat(Color[,] p, bool palate)
        {
            const float seam = Open * 0.5f;
            for (float u = 0f; u <= 104f; u += 0.5f)
            for (float a = palate ? seam - 4f : 0f; a <= (palate ? Open : seam); a += 0.3f)
            {
                float middle = Mathf.Abs(a / Open - 0.5f) * 2f, reach = Mathf.Lerp(40f, 104f, Mathf.Pow(middle, 2.4f));
                if (u > reach) continue;
                float fold = Mathf.PerlinNoise(a * 0.3f, u * 0.05f), depth = u / Mathf.Max(1f, reach);
                Dot(p, Hinge + JawWay(a) * u, Solid(Shade(Color.Lerp(C(20, 4, 10), C(150, 30, 40), depth * depth * 0.9f), 0.5f + 0.6f * depth + (fold - 0.5f) * 0.6f)));
            }
        }

        /// <summary>Une longue langue fourchue qui ondule entre les crocs.</summary>
        private static void Tongue(Color[,] p)
        {
            Color Wet(float k, float f) => Shade(Color.Lerp(C(112, 22, 42), C(206, 62, 72), k), 0.85f + 0.35f * f - (Mathf.Abs(f) < 0.14f ? 0.22f : 0f));
            Vector2 a = JawAt(N(26, 12)), b = JawAt(N(64, 26)), tip = JawAt(N(92, 22));
            Rod(p, a, JawAt(N(44, 10)), b, k => 5.4f - 1.6f * k, Wet);
            Rod(p, b, JawAt(N(80, 38)), tip, k => 3.8f - 1.8f * k, (k, f) => Wet(1f, f));
            Rod(p, tip, JawAt(N(98, 17)), JawAt(N(108, 22)), k => 1.8f * (1f - k) + 0.4f, (k, f) => Wet(1f, f));
            Rod(p, tip, JawAt(N(96, 13)), JawAt(N(103, 8)), k => 1.8f * (1f - k) + 0.4f, (k, f) => Wet(1f, f));
        }

        private static void Needle(Color[,] p, Vector2 root, Vector2 way, float length, float wide, float dim)
        {
            way = way.normalized;
            var side = new Vector2(-way.y, way.x);
            for (float k = -0.12f; k <= 1f; k += 0.02f)
            {
                float r = wide * Mathf.Pow(1f - Mathf.Max(0f, k), 0.7f);
                // Les longs crocs se courbent vers la gorge.
                Vector2 lean = N(-k * k * length * 0.16f, 0f);
                for (float s = -r; s <= r; s += 0.4f)
                    Dot(p, root + way * (k * length) + lean + side * s, Solid(Shade(Color.Lerp(C(150, 104, 62), C(244, 236, 208), Mathf.Clamp01(k * 2.2f)), dim * (s * Mathf.Sign(side.x) < 0f ? 1.06f : 0.7f))));
            }
        }

        private static void Eye(Color[,] p)
        {
            Vector2 e = HeadAt(N(30f, 28f));
            e = N(Mathf.Round(e.x), Mathf.Round(e.y));
            for (int x = -13; x <= 13; x++)
            for (int y = -13; y <= 13; y++)
            {
                float r = Mathf.Sqrt(x * x + y * y);
                if (r > 11.4f) continue;
                Color c = Ink;
                if (r < 9.8f)
                {
                    float ray = Noise(Mathf.Atan2(y, x) * 5f, r * 0.1f);
                    c = Color.Lerp(C(255, 246, 170), C(246, 168, 34), Mathf.InverseLerp(2f, 6f, r + ray * 4f));
                    c = Color.Lerp(c, C(128, 44, 8), Mathf.InverseLerp(6.4f, 9.8f, r));
                }

                Dot(p, e + N(x, y), Solid(c));
            }

            Still(p, "Oeil");
            for (float y = -7.5f; y <= 7.5f; y += 0.5f)
            {
                float half = 1.9f * (1f - y * y / 58f);
                for (float x = -half; x <= half; x += 0.5f) Dot(p, e + N(x, y), Ink);
            }

            Disc(p, e.x - 3.6f, e.y + 3.6f, 1.3f, Color.white);
            EyeMoves(p, e, 10.6f, 10.6f, Shade(Jade, 0.7f));

            // Le sourcil : un bourrelet d'os, et trois flammes balayées vers l'arrière.
            for (int i = 0; i < 4; i++)
            {
                Vector2 root = HeadAt(N(34f - i * 9f, 40f + i * 2f));
                Flame(p, root, root + N(-8f, 10f), root + N(-27f + i * 2f, 15f + i * 2f), 4.6f, 1.05f);
            }

            Rod(p, HeadAt(N(4, 43)), HeadAt(N(28, 45)), HeadAt(N(56, 22)), k => 6f * Mathf.Sin(Mathf.Lerp(0.5f, 2.9f, k)) + 0.5f, (k, f) =>
                Shade(Color.Lerp(Color.Lerp(Jade, Light, 0.35f), Bronze, 0.6f * k), 0.9f + 0.36f * f - (Mathf.Repeat(k * 7f, 1f) < 0.18f ? 0.34f : 0f)));
            Still(p, "Sourcil");
        }

        // =====================================================================
        // Bois, crinière, moustaches
        // =====================================================================

        /// <summary>Des bois de cerf rugueux, mangés de balanes.</summary>
        private static void Antler(Color[,] p, Vector2 root, float lean, float dim, float size)
        {
            Color Horny(float k, float f) => Shade(Color.Lerp(C(96, 74, 48), Bone, Mathf.Clamp01(0.15f + k)), dim * (0.85f + 0.34f * f + (Mathf.Repeat(f * 1.5f + k * 2f, 1f) < 0.2f ? -0.24f : 0f)));
            Vector2 At(float x, float y) => root + N(x * size + lean * y / 80f, Mathf.Min(y * size, Height - 5f - root.y));
            Rod(p, At(0, -4), At(-6, 24), At(-22, 40), k => size * (7f - 2f * k), (k, f) => Horny(k * 0.4f, f));
            Rod(p, At(-22, 40), At(-38, 56), At(-32, 82), k => size * (5f - 3.8f * k), (k, f) => Horny(0.35f + k * 0.6f, f));
            Rod(p, At(-8, 20), At(8, 34), At(6, 58), k => size * (4.2f * (1f - k) + 0.7f), (k, f) => Horny(0.2f + k * 0.8f, f));
            Rod(p, At(-27, 46), At(-46, 46), At(-56, 62), k => size * (4f * (1f - k) + 0.6f), (k, f) => Horny(0.3f + k * 0.7f, f));
            Rod(p, At(-33, 62), At(-18, 66), At(-14, 80), k => size * (3.2f * (1f - k) + 0.6f), (k, f) => Horny(0.4f + k * 0.6f, f));
            for (int i = 0; i < 6; i++)
            {
                Vector2 at = At(-3f - i * 3.4f + 3f * Hash(i, 1, 1221), 7f + i * 6f);
                float r = (1.4f + Hash(i, 2, 1221)) * size;
                Disc(p, at.x, at.y, r + 0.8f, Shade(C(58, 58, 48), dim));
                Disc(p, at.x - 0.4f, at.y + 0.4f, r, Shade(C(188, 184, 158), dim));
                Dot(p, at, Ink);
            }
        }

        /// <summary>Une mèche épaisse, striée, qui ondule.</summary>
        private static void Strand(Color[,] p, Vector2 root, Vector2 bend, Vector2 to, float wide, int seed)
        {
            float tone = Hash(seed, 11, 1223);
            Vector2 side = N(-to.y, to.x).normalized * (seed % 2 == 0 ? 5f : -5f), middle = root + Vector2.Lerp(bend, to, 0.4f);
            Color Hair(float k, float f) => Shade(Color.Lerp(Color.Lerp(Umber, Bronze, 0.3f + tone * 0.5f), Gold, Mathf.Clamp01(k * 0.9f - 0.25f + tone * 0.2f)), 0.8f + 0.34f * f + (Mathf.Repeat(f * 1.3f + k * 0.8f, 1f) < 0.26f ? -0.28f : 0.04f));
            Rod(p, root, root + bend * 0.6f + side, middle, k => wide * (0.8f + 0.2f * k), (k, f) => Hair(k * 0.45f, f));
            Rod(p, middle, middle + (to - bend) * 0.4f - side, root + to, k => wide * Mathf.Pow(1f - k, 0.8f) + 0.3f, (k, f) => Hair(0.45f + k * 0.55f, f));
        }

        /// <summary>La crinière, en trois paquets qui flottent chacun à leur rythme.</summary>
        private static void Mane(Color[,] p)
        {
            for (int pack = 0; pack < 3; pack++)
            {
                for (int i = 0; i < 11; i++)
                {
                    int seed = pack * 11 + i;
                    float k = (pack + i / 11f) / 3f, l = 50f + 46f * Hash(seed, 4, 1225) - 14f * k;
                    Vector2 root = Hinge + Vector2.Lerp(N(-10, 42), N(-22, -20), k);
                    float turn = Mathf.Lerp(158f, 206f, k) * Mathf.Deg2Rad;
                    Vector2 way = N(Mathf.Cos(turn), Mathf.Sin(turn));
                    Strand(p, root, way * l * 0.5f + N(0f, 10f), way * l + N(0f, -14f + 22f * Hash(seed, 8, 1225)), 3.3f, seed);
                }

                Swing(p, "Crinière " + (pack + 1), Hinge + Vector2.Lerp(N(-14, 36), N(-22, -12), pack * 0.5f), 15f, 80f, 0.8f, 1.6f, pack * 0.9f);
            }
        }

        private static void Whisker(Color[,] p, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Vector2 e)
        {
            Color Paint(float k, float f) => Shade(Color.Lerp(Color.Lerp(Jade, Light, 0.5f), Gold, k), 0.95f + 0.4f * f);
            Rod(p, a, b, c, k => 2.8f - 1.2f * k, (k, f) => Paint(k * 0.5f, f));
            Rod(p, c, d, e, k => 1.6f - 1.1f * k, (k, f) => Paint(0.5f + k * 0.5f, f));
        }
    }
}
