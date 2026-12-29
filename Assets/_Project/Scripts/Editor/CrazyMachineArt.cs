using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les objets de la machine à capsules devenue folle (32 px par case) : la casserole retournée de la couturière, le panier, la
    /// chaussette, le bouton, l'ombre de ce qui tombe et la fumée. Posés par <see cref="CrazyMachineSetup"/>.
    /// </summary>
    public static class CrazyMachineArt
    {
        private static readonly Color Ink = new Color(0.13f, 0.09f, 0.10f);

        public static Color[,] Pan()
        {
            var canvas = new VolumeCanvas(34, 18);
            var tin = new Color(0.62f, 0.66f, 0.74f);
            canvas.Piece(VolumeCanvas.Capsule(24f, 12.5f, 31.5f, 12.5f, 1.6f), new Color(0.35f, 0.22f, 0.16f), 2f);
            canvas.Piece((x, y) => x > 3.5f && x < 23.5f && y > 3f + 0.03f * (x - 13.5f) * (x - 13.5f) && y < 14f, tin, 5f);
            canvas.Piece(VolumeCanvas.Capsule(3.5f, 14f, 23.5f, 14f, 1.5f), tin, 1.5f);
            return canvas.Finish(Ink);
        }

        public static Color[,] Basket()
        {
            var canvas = new VolumeCanvas(44, 30);
            var wicker = new Color(0.80f, 0.56f, 0.28f);
            canvas.Piece((x, y) => y > 9f && y < 27f && x > 4f + (y - 9f) * 0.28f && x < 40f - (y - 9f) * 0.28f, wicker, 5f,
                (x, y, color) => (x / 4 + y / 3) % 2 == 0 ? VolumeCanvas.Darker(color, 0.80f) : color);
            canvas.Piece(VolumeCanvas.Ellipse(22f, 9f, 19f, 4.5f), wicker, 3f);
            canvas.Piece(VolumeCanvas.Ellipse(22f, 9f, 15.5f, 2.6f), new Color(0.30f, 0.18f, 0.10f), 1f, null, 1f);
            return canvas.Finish(Ink);
        }

        public static Color[,] Sock()
        {
            var canvas = new VolumeCanvas(22, 24);
            var cream = new Color(0.96f, 0.92f, 0.84f);
            canvas.Piece(VolumeCanvas.Union(VolumeCanvas.Box(10f, 2f, 18f, 16f), VolumeCanvas.Capsule(6.5f, 17.5f, 14f, 17f, 4.2f)), new Color(0.90f, 0.36f, 0.34f), 3f,
                (x, y, color) => y < 5 || y / 3 % 2 == 0 ? cream : color);
            return canvas.Finish(Ink);
        }

        public static Color[,] Button()
        {
            var canvas = new VolumeCanvas(20, 20);
            canvas.Piece((x, y) => (x - 10f) * (x - 10f) + (y - 10f) * (y - 10f) < 70f, new Color(0.36f, 0.66f, 0.80f), 3f,
                (x, y, color) => x is 7 or 8 or 11 or 12 && y is 7 or 8 or 11 or 12 ? Ink : color);
            return canvas.Finish(Ink);
        }

        /// <summary>L'ombre au sol : une ellipse sombre, plus claire au bord.</summary>
        public static Color[,] Shadow()
        {
            const int width = 34, height = 14;
            var pixels = new Color[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float dx = (x + 0.5f - width * 0.5f) / (width * 0.5f), dy = (y + 0.5f - height * 0.5f) / (height * 0.5f);
                    float far = dx * dx + dy * dy;
                    pixels[x, y] = new Color(0.10f, 0.04f, 0.10f, far > 1f ? 0f : far > 0.68f ? 0.28f : 0.5f);
                }
            }

            return pixels;
        }

        public static Color[,] Smoke()
        {
            var canvas = new VolumeCanvas(30, 26);
            var grey = new Color(0.80f, 0.77f, 0.82f);
            canvas.Piece(VolumeCanvas.Union(VolumeCanvas.Ellipse(10f, 15f, 7.5f, 7f), VolumeCanvas.Union(VolumeCanvas.Ellipse(19.5f, 15f, 7.5f, 7f), VolumeCanvas.Ellipse(15f, 9.5f, 7f, 6.5f))), grey, 6f);
            return canvas.Finish(new Color(0.48f, 0.44f, 0.54f));
        }
    }
}
