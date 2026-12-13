using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>La lanterne à lucioles : un bocal cerclé de laiton, une anse, et les lucioles qui brillent dedans.</summary>
    public static class FireflyLanternArt
    {
        public const int Width = 32;
        public const int Height = 44;

        private static readonly Color Brass = C(0.84f, 0.62f, 0.26f);
        private static readonly Color Light = C(0.92f, 1f, 0.50f);
        private static readonly Color Ink = C(0.08f, 0.08f, 0.10f);

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        /// <summary>La lanterne (vitrine du marchand, quête), avec ou sans ses lucioles.</summary>
        public static Color[,] Lantern(bool fireflies = true)
        {
            var cv = new VolumeCanvas(Width, Height);
            Draw(cv, 0f, 0f, 1f, fireflies);
            return cv.Finish(Ink, 0.55f);
        }

        /// <summary>Pendue au mur à outils par une chaînette.</summary>
        public static Color[,] Hanging()
        {
            var cv = new VolumeCanvas(ToolRackArt.ToolWidth, ToolRackArt.ToolHeight);
            for (int y = 6; y < 46; y += 5)
            {
                cv.Piece(CreatureShapes.Ring(32f, y + 2f, 1.8f, 3f, 0.8f), Darker(Brass, y / 5 % 2 == 0 ? 0.75f : 0.95f), 0.8f);
            }

            Draw(cv, 32f - 16f * 1.35f, 46f, 1.35f, true);
            return cv.Finish(Ink, 0.5f);
        }

        private static void Draw(VolumeCanvas cv, float ox, float oy, float k, bool fireflies)
        {
            float X(float x) => ox + x * k;
            float Y(float y) => oy + y * k;
            Func<float, float, bool> B(float x0, float y0, float x1, float y1) => Box(X(x0), Y(y0), X(x1), Y(y1));
            Func<float, float, bool> E(float x, float y, float rx, float ry) => Ellipse(X(x), Y(y), rx * k, ry * k);

            cv.Piece(CreatureShapes.Ring(X(16f), Y(10f), 8.5f * k, 8f * k, 1.1f * k), Darker(Brass, 0.8f), 1f);   // anse
            Color deep = fireflies ? C(0.20f, 0.34f, 0.30f) : C(0.30f, 0.40f, 0.44f);
            Color heart = fireflies ? C(0.62f, 0.78f, 0.34f) : C(0.46f, 0.56f, 0.60f);
            cv.Piece(Union(B(6, 17, 26, 37), E(16f, 17f, 10f, 3.5f), E(16f, 37f, 10f, 3f)), deep, 4f, (x, y, c) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(X(16f), Y(27f))) / (13f * k);
                return Color.Lerp(heart, c, Mathf.Clamp01(d));
            });
            // Brins d'herbe au fond, puis les lucioles.
            for (int i = 0; i < 6; i++)
            {
                cv.Piece(Capsule(X(9f + i * 2.8f), Y(37f), X(8f + i * 3.2f), Y(31f + i % 3 * 1.5f), 0.6f * k), C(0.28f, 0.54f, 0.24f), 0.6f, null, 1f);
            }

            if (fireflies)
            {
                foreach (Vector2 at in new[] { new Vector2(11, 23), new Vector2(20, 21), new Vector2(16, 28), new Vector2(22, 30), new Vector2(10, 31) })
                {
                    for (int x = -2; x <= 2; x++)
                    {
                        for (int y = -2; y <= 2; y++)
                        {
                            int m = Mathf.Abs(x) + Mathf.Abs(y);
                            if (m <= 2) cv.Dot(Mathf.RoundToInt(X(at.x)) + x, Mathf.RoundToInt(Y(at.y)) + y, m == 0 ? C(1f, 1f, 0.86f) : m == 1 ? Light : C(0.74f, 0.90f, 0.40f));
                        }
                    }
                }
            }

            // Couvercle percé, cercle du bas et montants.
            cv.Piece(B(9, 10, 23, 14), Brass, 1.8f);
            cv.Piece(B(6, 13, 26, 17), Brass, 1.8f, (x, y, c) => y == Mathf.RoundToInt(Y(15f)) && x % 4 == 1 ? Darker(c, 0.45f) : c);
            cv.Piece(Union(B(5, 37, 27, 41), E(16f, 41f, 10f, 1.4f)), Brass, 1.8f);
            cv.Piece(B(6, 17, 7.6f, 37), Brass, 0.8f);
            cv.Piece(B(24.4f, 17, 26, 37), Brass, 0.8f);
            for (int y = Mathf.RoundToInt(Y(19f)); y < Y(30f); y++) cv.Dot(Mathf.RoundToInt(X(9f)), y, C(0.90f, 1f, 0.92f));   // reflet du verre
        }

        /// <summary>Toute petite, dans la main du pêcheur.</summary>
        public static Color[,] Small()
        {
            var cv = new VolumeCanvas(9, 12);
            cv.Piece(CreatureShapes.Ring(4.5f, 2.6f, 2.2f, 2f, 0.6f), Darker(Brass, 0.8f), 0.6f);
            cv.Piece(Box(1.5f, 4, 7.5f, 11), Light, 1.2f);
            cv.Piece(Box(1.5f, 3.5f, 7.5f, 5), Brass, 0.8f);
            cv.Piece(Box(1.5f, 9.6f, 7.5f, 11), Brass, 0.8f);
            cv.Dot(4, 7, Color.white);
            return cv.Finish(Ink, 0.5f);
        }
    }
}
