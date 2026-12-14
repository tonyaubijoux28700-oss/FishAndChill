using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les cartes des bêtes préhistoriques : cadre en pierre à strates, ébréché, avec des coquillages pris dans les coins,
    /// une fenêtre sur une mer ancienne et, en bas, une ammonite entre deux gouttes d'ambre à la place des pierres de
    /// rareté. Mêmes emplacements que <see cref="CardArt"/>.
    /// </summary>
    public static class FossilCardArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.14f, 0.09f, 0.07f);
        private static readonly Color Stone = C(0.70f, 0.55f, 0.37f);
        private static readonly Color Bone = C(0.95f, 0.89f, 0.74f);
        private static readonly Color Shell = C(0.88f, 0.74f, 0.50f);
        private static readonly Color Amber = C(0.98f, 0.58f, 0.14f);
        private static readonly Color AmberLight = C(1.00f, 0.84f, 0.42f);

        /// <summary>Teinte de la roche : couches ondulées et grain.</summary>
        private static Color Strata(Color stone, int x, int y)
        {
            float wave = y + Mathf.Sin(x * 0.16f) * 1.8f + Mathf.PerlinNoise(x * 0.12f, 3f) * 3f;
            int layer = Mathf.FloorToInt(wave / 4f);
            Color c = Darker(stone, 0.86f + 0.26f * Mathf.PerlinNoise(layer * 0.73f, 9.1f));
            float grain = Mathf.PerlinNoise(x * 0.61f + 20f, y * 0.61f);
            if (grain > 0.74f) c = Color.Lerp(c, Bone, 0.35f);
            else if (grain < 0.22f) c = Darker(c, 0.82f);
            return c;
        }

        /// <summary>Rectangle aux bords irréguliers, comme une plaque de roche cassée.</summary>
        private static bool Chipped(float x, float y, float width, float height)
        {
            float left = Mathf.PerlinNoise(y * 0.22f, 1.5f) * 2.2f, right = Mathf.PerlinNoise(y * 0.22f, 7.5f) * 2.2f;
            float top = Mathf.PerlinNoise(x * 0.22f, 13.5f) * 2.2f, bottom = Mathf.PerlinNoise(x * 0.22f, 19.5f) * 2.2f;
            if (x < left || x > width - right || y < top || y > height - bottom) return false;
            float cx = Mathf.Min(x, width - x), cy = Mathf.Min(y, height - y);
            return cx + cy > 4.5f;   // coins cassés
        }

        private static void Ammonite(VolumeCanvas cv, float cx, float cy, float r, Color shell)
        {
            cv.Piece(Ellipse(cx, cy, r, r), shell, r > 6f ? 3.5f : 1.2f,
                (x, y, c) =>
                {
                    float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / r, angle = Mathf.Atan2(dy, dx) / (2f * Mathf.PI);
                    float turn = Mathf.Repeat(d * (r > 6f ? 2.4f : 1.5f) - angle, 1f);
                    if (turn < (r > 6f ? 0.2f : 0.34f) && d < 0.93f) return Darker(c, 0.45f);
                    return r > 6f && d > 0.45f && Mathf.Repeat(angle * 18f + d * 1.5f, 1f) < 0.3f ? Darker(c, 0.78f) : c;
                });
        }

        /// <summary>Le cadre préhistorique, fenêtre comprise (sans la bête ni les textes).</summary>
        public static Color[,] Frame()
        {
            int w = CardLayout.Width, h = CardLayout.Height;
            RectInt art = CardLayout.Art, name = CardLayout.Name, info = CardLayout.Info;
            var cv = new VolumeCanvas(w, h);
            cv.Piece((x, y) => Chipped(x, y, w, h), Stone, 2.5f, (x, y, c) => Strata(c, x, y));

            // Plaques d'os poli : le nom, puis les informations.
            Color Grain(int x, int y, Color c) => Mathf.PerlinNoise(x * 0.09f, y * 0.5f) > 0.62f ? Darker(c, 0.95f) : c;
            cv.Piece(Box(name.xMin, name.yMin, name.xMax, name.yMax), Bone, 1.5f, Grain);
            cv.Piece(Box(info.xMin, info.yMin, info.xMax, info.yMax), Bone, 1.2f,
                (x, y, c) => y == info.yMin + info.height / 2 && x > info.xMin + 3 && x < info.xMax - 3 ? Darker(c, 0.82f) : Grain(x, y, c));

            // Fenêtre bordée d'ambre : une mer ancienne, verte et voilée, avec des rais de lumière.
            cv.Piece(Box(art.xMin - 1, art.yMin - 1, art.xMax + 1, art.yMax + 1), Amber, 1f);
            Color top = C(0.50f, 0.80f, 0.72f), bottom = C(0.06f, 0.22f, 0.28f);
            cv.Piece(Box(art.xMin, art.yMin, art.xMax, art.yMax), top, 0.6f,
                (x, y, c) =>
                {
                    float t = (y - art.yMin) / (float)art.height;
                    Color water = Color.Lerp(top, bottom, Mathf.Floor(t * 12f) / 12f);
                    float ray = Mathf.Repeat((x + (y - art.yMin) * 0.45f) / 17f, 1f);
                    if (ray < 0.28f) water = Color.Lerp(water, C(0.86f, 0.96f, 0.80f), 0.26f * (1f - t));
                    float floor = art.yMax - 4f - Mathf.PerlinNoise(x * 0.11f, 4f) * 5f;
                    if (y > floor) water = Strata(C(0.42f, 0.33f, 0.24f), x, y * 2);
                    return water;
                }, 0f, 0.9f);

            // Coquillages pris dans la roche, aux coins du bas, et l'ammonite entre deux gouttes d'ambre.
            float gy = CardLayout.GemsY;
            foreach (float gx in new[] { w * 0.5f - 11f, w * 0.5f + 11f })
            {
                cv.Piece(Ellipse(gx, gy + 0.5f, 3.2f, 3.2f), Amber, 1f, (x, y, c) => x + y < gx + gy - 1f ? AmberLight : c, 0.8f, 0.75f);
            }

            Ammonite(cv, w * 0.5f, gy, 5f, Shell);
            foreach ((float sx, float side) in new[] { (9f, 1f), (w - 9f, -1f) })
            {
                cv.Piece((x, y) =>
                    {
                        float dx = x - sx, dy = gy + 2.5f - y;
                        return dy > 0f && dy * dy + dx * dx < 24f && Mathf.Abs(dx) < dy * 1.3f + 0.8f;
                    }, Shell, 1.6f, (x, y, c) => Mathf.Repeat(Mathf.Atan2(x + 0.5f - sx, gy + 3f - y) * 3.2f, 1f) < 0.3f ? Darker(c, 0.68f) : c);
            }

            return cv.Finish(Ink, 0.5f);
        }
    }
}
