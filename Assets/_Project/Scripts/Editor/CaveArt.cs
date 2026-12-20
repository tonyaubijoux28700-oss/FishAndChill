using System;
using System.Collections.Generic;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La grotte de Chiyo, sous la montagne de la baie d'Ha Long : la salle (416×288 px, 13×9 cases, y depuis le haut),
    /// grotte de calcaire où un rayon de soleil tombe d'une fente du plafond sur la grande flaque ; et la flaque vue de près
    /// pour l'épuisette (320×192, comme les autres flaques). La salle est animée (<see cref="InteriorFrame"/>) : l'eau
    /// ondule, des gouttes tombent des stalactites, de la poussière dérive dans le rayon.
    /// </summary>
    public static class CaveArt
    {
        public const int Width = 416;
        public const int Height = 288;

        /// <summary>Nombre d'images de l'animation de la salle, et durée de chacune.</summary>
        public const int FrameCount = 16;
        public const float FrameTime = 0.11f;

        /// <summary>La flaque, en cases depuis le coin bas-gauche de la salle : centre et demi-axes.</summary>
        public static readonly Vector2 PoolCenter = new Vector2(6.5f, 3.75f);
        public static readonly Vector2 PoolRadii = new Vector2(3.4f, 1.8f);

        private static Color C(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);

        private static float Hash(int x, int y, int seed = 0)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        private static readonly Color Rock = C(122, 110, 96);
        private static readonly Color RockLight = C(176, 162, 140);
        private static readonly Color RockDark = C(58, 50, 48);
        private static readonly Color Water = C(30, 96, 126);
        private static readonly Color Glow = C(130, 230, 236);
        private static readonly Color Leaf = C(80, 150, 70);
        private static readonly Color SunLight = C(255, 246, 210);

        private static float PoolX => PoolCenter.x * 32f;
        private static float PoolY => Height - PoolCenter.y * 32f;
        private static float PoolRx => PoolRadii.x * 32f;
        private static float PoolRy => PoolRadii.y * 32f;

        /// <summary>Pieds des obstacles (en cases depuis le coin bas-gauche) : la flaque, les stalagmites et la colonne.</summary>
        public static Rect[] Obstacles() => new[]
        {
            new Rect(PoolCenter.x - PoolRadii.x + 0.3f, PoolCenter.y - PoolRadii.y + 0.25f, PoolRadii.x * 2f - 0.6f, PoolRadii.y * 2f - 0.5f),
            new Rect(0.6f, 4.6f, 1.3f, 0.7f), new Rect(11.2f, 5.0f, 1.0f, 0.7f), new Rect(11.6f, 1.6f, 0.8f, 0.6f),
            new Rect(2.75f, 5.2f, 0.95f, 0.5f),
        };

        /// <summary>La salle, telle qu'à la première image de son animation (le sol posé sous le calque animé).</summary>
        public static Color[,] Interior() => InteriorFrame(0);

        /// <summary>L'image <paramref name="frame"/> de la salle animée (sur <see cref="FrameCount"/>, en boucle).</summary>
        public static Color[,] InteriorFrame(int frame)
        {
            List<Vector2> drips;
            Color[,] img = (Color[,])Room(out drips).Clone();
            float t = frame / (float)FrameCount, ang = t * Mathf.PI * 2f;
            DrawWater(img, ang);
            DrawDrips(img, t, drips);
            DrawLight(img, ang);
            DrawDust(img, t, ang);
            return img;
        }

        // --- La salle fixe -------------------------------------------------------------------------------------------

        private static Color[,] _room;
        private static List<Vector2> _drips;

        /// <summary>La salle sans animation, dessinée une fois (les images de l'animation la recopient).</summary>
        private static Color[,] Room(out List<Vector2> drips)
        {
            if (_room != null)
            {
                drips = _drips;
                return _room;
            }

            var v = new VolumeCanvas(Width, Height);
            float px = PoolX, py = PoolY, prx = PoolRx, pry = PoolRy;

            // Le sol de calcaire mouillé : nappes douces, petits bourrelets de gours, flaques qui reflètent.
            v.Piece(Box(-1, -1, Width + 1, Height + 1), Rock, 1f, (x, y, c) =>
            {
                float n = Mathf.PerlinNoise(x * 0.03f, y * 0.04f) * 0.7f + Mathf.PerlinNoise(x * 0.1f + 7f, y * 0.1f) * 0.3f;
                Color s = n < 0.45f ? Color.Lerp(RockDark, Rock, n / 0.45f) : Color.Lerp(Rock, RockLight, Mathf.Clamp01((n - 0.45f) / 0.4f) * 0.6f);
                float g = Mathf.Repeat(Mathf.PerlinNoise(x * 0.022f + 3f, y * 0.03f + 5f) * 7f, 1f);
                if (g < 0.07f) s = Color.Lerp(s, RockLight, 0.45f);
                else if (g < 0.13f) s = Color.Lerp(s, RockDark, 0.2f);
                if (Mathf.PerlinNoise(x * 0.04f + 20f, y * 0.05f) > 0.76f) s = Caustic(x, y, Color.Lerp(Water, s, 0.45f));
                float pd = PoolDistance(x, y, px, py, prx, pry);
                return Color.Lerp(s, Color.Lerp(Water, Glow, 0.3f), Mathf.Clamp01((1.8f - pd) * 0.28f));
            }, 1f, 0.9f);

            // La paroi du fond : gros blocs de calcaire en volume.
            for (int i = 0; i < 14; i++)
            {
                float x = -14f + i * 34f + Hash(i, 1) * 10f, h = 70f + Hash(i, 2) * 36f;
                v.Piece(Ellipse(x, h * 0.3f, 26f + Hash(i, 3) * 12f, h * 0.72f), Color.Lerp(RockDark, Rock, 0.55f + Hash(i, 4) * 0.2f), 20f,
                    (xx, yy, c) => Mathf.PerlinNoise(xx * 0.08f, yy * 0.05f) > 0.62f ? Color.Lerp(c, RockLight, 0.3f) : c, 0.7f, 0.45f);
            }

            // Draperies de calcite qui coulent sur la paroi.
            foreach (float x0 in new[] { 70f, 150f, 268f, 338f })
            {
                float w = 10f + Hash((int)x0, 5) * 8f, foot = Hash((int)x0, 6) * 8f;
                v.Piece((x, y) => Mathf.Abs(x - x0 + Mathf.Sin(y * 0.15f) * 2f) < w * (0.35f + 0.65f * y / 64f) && y > 2f
                        && y < 58f + Mathf.Abs(Mathf.Sin((x - x0) * 0.45f)) * 7f + foot,
                    Color.Lerp(RockLight, Rock, 0.2f), 5f, (x, y, c) => Mathf.Repeat(x * 0.28f, 1f) < 0.3f ? Color.Lerp(c, RockDark, 0.22f) : c, 0.8f);
            }

            // Le bas de la paroi, plus proche : un rebord de roche bosselé.
            for (int i = 0; i < 12; i++)
            {
                float x = 8f + i * 37f + Hash(i, 7) * 8f;
                v.Piece(Ellipse(x, 66f + Hash(i, 8) * 8f, 24f + Hash(i, 9) * 8f, 14f + Hash(i, 10) * 5f), Color.Lerp(Rock, RockLight, 0.25f), 9f,
                    (xx, yy, c) => Mathf.PerlinNoise(xx * 0.15f, yy * 0.15f) > 0.64f ? Color.Lerp(c, RockDark, 0.3f) : c, 0.7f);
            }

            // Les parois des côtés.
            for (int s = 0; s < 2; s++)
            {
                for (int j = 0; j < 7; j++)
                {
                    float y = 70f + j * 36f, x = s == 0 ? -6f + Hash(j, 11) * 6f : Width + 6f - Hash(j, 12) * 6f;
                    v.Piece(Ellipse(x, y, 18f + Hash(j, 13 + s) * 6f, 24f), Color.Lerp(RockDark, Rock, 0.6f), 12f, null, 0.7f, 0.45f);
                }
            }

            // Stalactites en grappes (les grandes laissent tomber des gouttes), et une colonne où stalactite et stalagmite se
            // rejoignent.
            drips = new List<Vector2>();
            float sx = 14f;
            for (int i = 0; sx < Width - 10f; i++)
            {
                bool big = Hash(i, 20) > 0.75f;
                float len = big ? 30f + Hash(i, 21) * 30f : 8f + Hash(i, 22) * 22f, top = 56f + Hash(i, 23) * 10f, lean = (Hash(i, 25) - 0.5f) * 6f;
                if (big) drips.Add(new Vector2(sx + lean, top + len));
                Stalactite(v, sx, top, len, big ? 6f : 2.5f + Hash(i, 24) * 3f, lean, Color.Lerp(RockLight, Rock, Hash(i, 26) * 0.5f));
                sx += big ? 20f : 6f + Hash(i, 27) * 14f;
            }

            v.Piece(Union(Taper(new Vector2(100, 40), new Vector2(102, 96), 9f, 5f), Taper(new Vector2(102, 118), new Vector2(101, 90), 13f, 5f), Ellipse(102, 117, 16, 6)),
                RockLight, 9f, (x, y, c) => Mathf.Repeat(y * 0.2f, 1f) < 0.15f ? Color.Lerp(c, RockDark, 0.2f) : c, 0.75f);

            // La margelle de la flaque, en gours clairs (l'eau elle-même est peinte à chaque image).
            v.Piece((x, y) => PoolDistance(x, y, px, py, prx + 10f, pry + 8f) < 1f, RockLight, 6f,
                (x, y, c) => Mathf.Repeat(PoolDistance(x, y, px, py, prx + 10f, pry + 8f) * 5f, 1f) < 0.3f ? Color.Lerp(c, RockDark, 0.15f) : c, 0.8f);
            v.Piece((x, y) => PoolDistance(x, y, px, py, prx, pry) < 1f, Water, 2f, null, 0.4f, 0.8f);

            // Les stalagmites (leurs pieds sont des obstacles).
            Stalagmite(v, 36, 128, 44, 9);
            Stalagmite(v, 48, 132, 26, 6);
            Stalagmite(v, 374, 116, 50, 10);
            Stalagmite(v, 362, 120, 24, 6);
            Stalagmite(v, 382, 238, 34, 8);

            // La fente du plafond, ses lianes, et les fougères qui poussent là où tombe la lumière.
            v.Piece(Ellipse(176, 10, 26, 10), C(210, 236, 240), 2f, null, 1f);
            for (int i = 0; i < 9; i++)
            {
                float x = 154f + i * 5.5f;
                v.Piece(Taper(new Vector2(x, 8), new Vector2(x + Mathf.Sin(i) * 4f, 26f + Hash(i, 30) * 44f), 1.6f, 1f), C(70, 130, 60), 1.5f, null, 0.9f);
            }

            foreach (Vector2 m in new[] { new Vector2(92, 112), new Vector2(84, 220), new Vector2(330, 108), new Vector2(332, 214), new Vector2(170, 104) })
            {
                for (int i = 0; i < 6; i++)
                {
                    float a = (-150f + i * 24f) * Mathf.Deg2Rad;
                    v.Piece(Taper(m, m + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 12f, 2.4f, 0.8f), Leaf, 2f, null, 0.85f);
                }
            }

            // L'entrée en bas : la lumière du jour.
            v.Piece(Ellipse(208f, Height + 6f, 34f, 22f), C(150, 170, 150), 3f, (x, y, c) => Color.Lerp(c, Rock, Mathf.Clamp01((Height - y) / 22f)));
            _room = v.Finish(C(14, 12, 12), 0.4f);
            _drips = drips;
            return _room;
        }

        private static void Stalagmite(VolumeCanvas v, float x, float y, float h, float r)
        {
            v.Piece(Union(Taper(new Vector2(x, y), new Vector2(x + r * 0.15f, y - h), r, r * 0.18f), Ellipse(x, y - 1, r * 1.35f, r * 0.55f)), RockLight, r * 0.9f,
                (xx, yy, c) => Mathf.Repeat((yy + Mathf.PerlinNoise(xx * 0.2f, 0f) * 4f) * 0.22f, 1f) < 0.18f ? Color.Lerp(c, RockDark, 0.25f) : c, 0.75f);
        }

        private static void Stalactite(VolumeCanvas v, float x, float y, float len, float r, float lean, Color c)
        {
            var tip = new Vector2(x + lean, y + len);
            v.Piece(Taper(new Vector2(x, y), tip, r, 0.6f), c, r, (xx, yy, cc) => Vector2.Distance(new Vector2(xx, yy), tip) < 1.6f ? Color.Lerp(cc, Glow, 0.55f) : cc, 0.8f);
        }

        // --- L'animation -----------------------------------------------------------------------------------------------

        // Les images rendues par VolumeCanvas sont rangées le bas en premier : (x, y depuis le haut) -> [x, Height - 1 - y].
        private static void Put(Color[,] img, int x, int y, Color c)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height) img[x, Height - 1 - y] = c;
        }

        private static Color Get(Color[,] img, int x, int y) => img[Mathf.Clamp(x, 0, Width - 1), Height - 1 - Mathf.Clamp(y, 0, Height - 1)];

        /// <summary>
        /// L'eau de la flaque : turquoise au bord, où l'on voit les galets du fond, bleu nuit au milieu ; reflets doux au
        /// fond, rides allongées qui brillent et avancent à la surface, reflet de la voûte, ombre sous la margelle.
        /// </summary>
        private static void DrawWater(Color[,] img, float ang)
        {
            float px = PoolX, py = PoolY, prx = PoolRx, pry = PoolRy;
            float ox = Mathf.Cos(ang) * 1.3f, oy = Mathf.Sin(ang) * 1.3f;
            Color deep = Color.Lerp(Water, C(8, 30, 62), 0.55f), mid = Color.Lerp(Water, Glow, 0.12f), shallow = Color.Lerp(Water, Glow, 0.5f);
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    float dd = PoolDistance(x, y, px, py, prx, pry);
                    if (dd >= 0.985f) continue;
                    float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((dd - 0.35f) / 0.6f));
                    Color o = s < 0.5f ? Color.Lerp(deep, mid, s * 2f) : Color.Lerp(mid, shallow, (s - 0.5f) * 2f);
                    if (s > 0.45f)
                    {
                        float stone = Mathf.PerlinNoise(x * 0.16f + 40f, y * 0.2f);
                        if (stone > 0.62f) o = Color.Lerp(o, C(150, 170, 150), (s - 0.45f) * 0.5f);
                        else if (stone < 0.3f) o = Color.Lerp(o, C(20, 60, 80), (s - 0.45f) * 0.4f);
                    }

                    float web = Mathf.Abs(Mathf.PerlinNoise(x * 0.05f + ox, y * 0.07f + oy) - Mathf.PerlinNoise(x * 0.07f + 9f - oy, y * 0.05f + 9f + ox));
                    if (web < 0.03f) o = Color.Lerp(o, Glow, 0.14f * (0.4f + s));
                    float ripple = Mathf.PerlinNoise(x * 0.025f + Mathf.Cos(ang) * 0.9f, y * 0.32f + Mathf.Sin(ang) * 0.9f);
                    if (ripple > 0.74f) o = Color.Lerp(o, C(200, 240, 245), Mathf.Clamp01((ripple - 0.74f) * 9f) * 0.75f);
                    else if (ripple < 0.22f) o = Color.Lerp(o, deep, 0.25f);
                    float rx2 = (x - px) / (prx * 0.55f), ry2 = (y - (py - pry * 0.35f)) / (pry * 0.3f), rr = rx2 * rx2 + ry2 * ry2;
                    if (rr < 1f) o = Color.Lerp(o, Color.white, 0.08f * (1f - rr));
                    if (dd > 0.9f) o = Color.Lerp(o, C(10, 30, 50), (dd - 0.9f) * 4f);
                    if (Hash(x, y, 8) > 0.996f && ripple > 0.6f) o = Color.white;
                    Put(img, x, y, o);
                }
            }
        }

        /// <summary>Les gouttes : chacune tombe à son tour d'une grande stalactite, puis fait un rond qui s'élargit.</summary>
        private static void DrawDrips(Color[,] img, float t, List<Vector2> drips)
        {
            for (int i = 0; i < drips.Count; i++)
            {
                Vector2 tip = drips[i];
                float phase = Mathf.Repeat(t + i / (float)drips.Count, 1f), land = tip.y + 34f + Hash(i, 50) * 30f;
                if (phase < 0.4f)
                {
                    float y = tip.y + (land - tip.y) * (phase / 0.4f) * (phase / 0.4f);
                    for (int k = 0; k < 3; k++) Put(img, Mathf.RoundToInt(tip.x), Mathf.RoundToInt(y) - k, Color.Lerp(Glow, Color.white, 0.5f));
                }
                else if (phase < 0.85f)
                {
                    float grow = (phase - 0.4f) / 0.45f, r = grow * 9f + 1f;
                    for (int k = 0; k < 40; k++)
                    {
                        float an = k / 40f * Mathf.PI * 2f;
                        int x = Mathf.RoundToInt(tip.x + Mathf.Cos(an) * r), y = Mathf.RoundToInt(land + Mathf.Sin(an) * r * 0.45f);
                        Put(img, x, y, Color.Lerp(Get(img, x, y), Color.white, 0.6f * (1f - grow)));
                    }
                }
            }
        }

        /// <summary>Le rayon de soleil qui tombe de la fente en s'élargissant (il vibre un peu), et la lueur de la flaque.</summary>
        private static void DrawLight(Color[,] img, float ang)
        {
            float px = PoolX, py = PoolY, prx = PoolRx, pry = PoolRy;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    float yy = y / (float)Height, cx = 176f + yy * 40f, half = 22f + yy * 60f, u = Mathf.Abs(x - cx) / half;
                    float beam = u < 1f ? (1f - u * u) * 0.45f * (1f - yy * 0.45f) * (0.92f + 0.08f * Mathf.Sin(ang + y * 0.02f)) : 0f;
                    float glow = Mathf.Clamp01(1.6f - PoolDistance(x, y, px, py, prx, pry)) * (0.07f + 0.02f * Mathf.Sin(ang));
                    if (beam <= 0f && glow <= 0f) continue;
                    Color c = Get(img, x, y);
                    if (glow > 0f) c = Color.Lerp(c, Glow, glow);
                    if (beam > 0f) c = Color.Lerp(c, SunLight, Mathf.Clamp01(beam));
                    Put(img, x, y, c);
                }
            }
        }

        /// <summary>Des grains de poussière qui dérivent lentement dans le rayon.</summary>
        private static void DrawDust(Color[,] img, float t, float ang)
        {
            for (int k = 0; k < 40; k++)
            {
                float y = Mathf.Repeat(Hash(k, 60) * Height + t * 24f * (0.5f + Hash(k, 61)), Height);
                float cx = 176f + y / Height * 40f, half = 22f + y / Height * 60f;
                float x = cx + (Hash(k, 62) * 2f - 1f) * half * 0.8f + Mathf.Sin(ang + k) * 3f;
                Put(img, Mathf.RoundToInt(x), Mathf.RoundToInt(y), C(255, 250, 225));
            }
        }

        // --- Outils ----------------------------------------------------------------------------------------------------

        /// <summary>Distance « normalisée » au bord de la flaque (1 = le bord), bord ondulé par un bruit selon l'angle.</summary>
        private static float PoolDistance(float x, float y, float cx, float cy, float rx, float ry)
        {
            float dx = (x - cx) / rx, dy = (y - cy) / ry;
            float a = Mathf.Atan2(dy, dx);
            float wobble = 1f + (Mathf.PerlinNoise(Mathf.Cos(a) * 1.4f + 3f, Mathf.Sin(a) * 1.4f + 3f) - 0.5f) * 0.26f;
            return Mathf.Sqrt(dx * dx + dy * dy) / wobble;
        }

        /// <summary>Reflets de lumière au fond de l'eau : un réseau de fils clairs (deux bruits qui se croisent) et quelques lueurs.</summary>
        private static Color Caustic(int x, int y, Color water)
        {
            float web = Mathf.Abs(Mathf.PerlinNoise(x * 0.045f, y * 0.06f) - Mathf.PerlinNoise(x * 0.06f + 9f, y * 0.045f + 9f));
            Color w = web < 0.025f ? Color.Lerp(water, Glow, 0.45f) : web < 0.05f ? Color.Lerp(water, Glow, 0.18f) : water;
            return Hash(x, y, 8) > 0.995f ? Color.white : Hash(x, y, 9) > 0.99f ? Color.Lerp(w, Glow, 0.8f) : w;
        }

        private static Func<float, float, bool> Taper(Vector2 a, Vector2 b, float r0, float r1)
        {
            Vector2 ab = b - a;
            float len2 = Mathf.Max(0.0001f, ab.sqrMagnitude);
            return (x, y) =>
            {
                var p = new Vector2(x, y);
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
                return (p - (a + ab * t)).magnitude <= Mathf.Lerp(r0, r1, t);
            };
        }

        /// <summary>La flaque de la grotte vue de près (320×192) : eau bleue lumineuse en réseau de reflets, rochers sombres où se cacher.</summary>
        public static Color[,] Pool()
        {
            const int w = 320, h = 192;
            var v = new VolumeCanvas(w, h);
            v.Piece(Box(-1, -1, w + 1, h + 1), C(16, 40, 64), 1f, (x, y, c) =>
                Caustic(x, y, Color.Lerp(c, C(34, 96, 120), Mathf.PerlinNoise(x * 0.03f, y * 0.04f))), 1f, 0.9f);
            foreach ((float x0, float y0, float r) in new[] { (46f, 46f, 22f), (206f, 62f, 18f), (124f, 150f, 20f), (276f, 160f, 24f) })
            {
                v.Piece((x, y) => PoolDistance(x, y, x0, y0, r, r * 0.8f) < 1f, C(56, 52, 54), r * 0.9f,
                    (x, y, c) => Mathf.PerlinNoise(x * 0.18f, y * 0.18f) > 0.6f ? Darker(c, 0.82f) : Hash(x, y, 5) > 0.96f ? Color.Lerp(c, Glow, 0.4f) : c, 0.6f);
            }

            return v.Finish(C(8, 14, 20), 0.35f);
        }
    }
}
