using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le rocher que la première tempête dégage sur la plage de Mahana, dans le style en volume (32 px par case) : un gros
    /// bloc de calcaire gris d'où dépasse la spirale d'une ammonite ; puis le même, fendu, sans son morceau. y depuis le haut.
    /// </summary>
    public static class FossilArt
    {
        public const int RockWidth = 80;
        public const int RockHeight = 60;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static float Hash(int x, int y, int seed)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        public static Color[,] Rock(bool broken)
        {
            var cv = new VolumeCanvas(RockWidth, RockHeight);
            Color stone = C(0.60f, 0.57f, 0.53f), sand = C(0.90f, 0.80f, 0.58f);
            Color Grain(int x, int y, Color c)
            {
                float strata = Mathf.Sin((y + x * 0.22f) * 0.75f + Mathf.PerlinNoise(x * 0.07f, y * 0.07f) * 5f);
                Color k = strata > 0.82f ? Darker(c, 0.86f) : c;
                if (Mathf.PerlinNoise(x * 0.16f + 9f, y * 0.16f) > 0.66f) k = Darker(k, 0.9f);
                return Hash(x, y, 3) > 0.95f ? Darker(k, 0.78f) : k;
            }

            // Sable retourné par la mer, au pied, puis un petit bloc derrière.
            cv.Piece(Ellipse(40f, 52f, 37f, 7f), sand, 1.5f, (x, y, c) => Hash(x, y, 5) > 0.88f ? Darker(c, 0.88f) : c);
            cv.Piece(CreatureShapes.Poly(new Vector2(50, 30), new Vector2(62, 23), new Vector2(72, 32), new Vector2(75, 50), new Vector2(50, 52)), Darker(stone, 0.9f), 5f, Grain);
            if (!broken)
            {
                cv.Piece(CreatureShapes.Poly(new Vector2(8, 50), new Vector2(6, 34), new Vector2(15, 17), new Vector2(30, 7), new Vector2(47, 9),
                    new Vector2(58, 22), new Vector2(60, 40), new Vector2(56, 52), new Vector2(30, 55)), stone, 7f, Grain);
                // La spirale qui dépasse : côtes serrées, à moitié prise dans la pierre.
                Vector2 o = new Vector2(33f, 29f);
                cv.Piece((x, y) => Vector2.Distance(new Vector2(x, y), o) < 13.5f && y - x * 0.35f < 30f, C(0.74f, 0.50f, 0.26f), 4f, (x, y, c) =>
                {
                    Vector2 d = new Vector2(x + 0.5f, y + 0.5f) - o;
                    float a = Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f), r = d.magnitude;
                    if (Mathf.Repeat(r / 4.2f - a, 1f) < 0.24f) return Darker(c, 0.5f);
                    return Mathf.Repeat(a * 26f + r * 0.1f, 1f) < 0.35f ? Darker(c, 0.76f) : c;
                });
            }
            else
            {
                // Fendu : il reste le socle, la cassure claire et à vif, et des éclats dans le sable.
                cv.Piece(CreatureShapes.Poly(new Vector2(8, 50), new Vector2(6, 36), new Vector2(14, 30), new Vector2(24, 37), new Vector2(36, 34),
                    new Vector2(48, 24), new Vector2(57, 22), new Vector2(60, 40), new Vector2(56, 52), new Vector2(30, 55)), stone, 5f, Grain);
                cv.Piece(CreatureShapes.Poly(new Vector2(14, 31), new Vector2(24, 38), new Vector2(36, 35), new Vector2(48, 25), new Vector2(50, 32),
                    new Vector2(37, 43), new Vector2(23, 45), new Vector2(13, 38)), C(0.80f, 0.76f, 0.68f), 1.5f, (x, y, c) => Hash(x, y, 8) > 0.85f ? Darker(c, 0.85f) : c);
                foreach (Vector3 p in new[] { new Vector3(14, 54, 3.2f), new Vector3(24, 56, 2.2f), new Vector3(66, 54, 3f) })
                {
                    cv.Piece(Ellipse(p.x, p.y, p.z * 1.3f, p.z), stone, 2f, Grain);
                }
            }

            return cv.Finish(C(0.16f, 0.13f, 0.12f), 0.5f);
        }
    }
}
