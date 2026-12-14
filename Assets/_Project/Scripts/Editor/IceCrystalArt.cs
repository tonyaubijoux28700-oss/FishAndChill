using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Artefact de Skalugsuak : le Cristal du dégel, une gerbe de cristaux de glace bleutés où dort une dent de
    /// requin, avec un cœur qui luit (48×64, comme les autres artefacts), en 4 fragments taillés en pointe.
    /// </summary>
    public static class IceCrystalArt
    {
        public const int Width = LegendArt.IdolWidth;
        public const int Height = LegendArt.IdolHeight;
        public const int Fragments = 4;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly (Vector2 Base, Vector2 Tip, float Width)[] Shards =
        {
            (new Vector2(24f, 58f), new Vector2(24f, 6f), 9f),
            (new Vector2(20f, 58f), new Vector2(8f, 22f), 6f),
            (new Vector2(28f, 58f), new Vector2(41f, 18f), 6.5f),
            (new Vector2(24f, 60f), new Vector2(32f, 34f), 5f),
        };

        public static Color[,] Crystal()
        {
            var cv = new VolumeCanvas(Width, Height);
            cv.Piece(Ellipse(24f, 60f, 16f, 4f), C(0.30f, 0.40f, 0.52f), 2f);   // socle de glace
            for (int i = Shards.Length - 1; i >= 0; i--)
            {
                (Vector2 b, Vector2 t, float w) = Shards[i];
                Vector2 axis = (t - b).normalized, n = new Vector2(-axis.y, axis.x);
                float len = Vector2.Distance(b, t);
                cv.Piece((x, y) =>
                {
                    var q = new Vector2(x, y) - b;
                    float along = Vector2.Dot(q, axis) / len, side = Vector2.Dot(q, n);
                    if (along < 0f || along > 1f) return false;
                    float half = along < 0.75f ? w : w * (1f - (along - 0.75f) / 0.25f);   // pointe taillée
                    return Mathf.Abs(side) < half;
                }, i == 0 ? C(0.60f, 0.82f, 0.96f) : C(0.54f, 0.76f, 0.92f), 5f, (x, y, c) =>
                {
                    var q = new Vector2(x, y) - b;
                    float side = Vector2.Dot(q, n);
                    Color col = side > 0f ? Color.Lerp(c, C(0.88f, 0.96f, 1f), 0.35f) : c;   // facette éclairée
                    if (Mathf.Abs(side) < 0.6f) col = C(0.92f, 0.98f, 1f);                  // arête
                    return col;
                });
            }

            // La dent de requin prise dans le grand cristal, et le cœur qui luit.
            cv.Piece((x, y) =>
            {
                float down = (y - 30f) / 17f;   // racine en haut, pointe en bas
                if (down < 0f || down > 1f) return false;
                return Mathf.Abs(x - 24f - 1.2f * down) < (down < 0.22f ? 6.4f - Mathf.Max(0f, 1.6f - Mathf.Abs(x - 24f)) * (1f - down * 4f) : 5.6f * (1f - (down - 0.22f) / 0.78f) + 0.4f);
            }, C(0.22f, 0.24f, 0.30f), 2f, (x, y, c) => y < 34f ? Darker(c, 0.7f) : Mathf.Abs(x - 24f) < 1f ? Color.Lerp(c, C(0.7f, 0.85f, 0.95f), 0.35f) : c);
            Color[,] p = cv.Finish(C(0.10f, 0.20f, 0.32f), 0.6f);
            int cy = Height - 1 - 24;
            for (int x = 14; x <= 34; x++)
            {
                for (int y = cy - 10; y <= cy + 10; y++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(24f, cy));
                    if (d < 3f && p[x, y].a > 0f) p[x, y] = C(0.80f, 1f, 1f);
                    else if (d < 10f && p[x, y].a == 0f) p[x, y] = C(0.46f, 0.88f, 1f, Mathf.Round((1f - d / 10f) * 3f) / 3f * 0.4f);
                }
            }

            return p;
        }

        /// <summary>Numéro du fragment d'un pixel (y depuis le bas) : chaque cristal est un fragment (le plus proche de son axe).</summary>
        public static int PieceOf(int x, int y)
        {
            var p = new Vector2(x + 0.5f, Height - 1 - y + 0.5f);
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < Shards.Length; i++)
            {
                (Vector2 b, Vector2 t, _) = Shards[i];
                Vector2 ab = t - b;
                float k = Mathf.Clamp01(Vector2.Dot(p - b, ab) / ab.sqrMagnitude);
                float d = (b + ab * k - p).sqrMagnitude;
                if (d < bestDistance) { bestDistance = d; best = i; }
            }

            return best;
        }

        public static Color[,] Piece(int piece) => LegendArt.Cut(Crystal(), PieceOf, piece);

        public static Vector2 PieceCenter(int piece) => LegendArt.Center(Piece(piece));

        public static Color[,] Silhouette() => LegendArt.Silhouette(Crystal());
    }
}
