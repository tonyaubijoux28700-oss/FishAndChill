using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les petits des bêtes préhistoriques, tirés du dessin de l'adulte : tête plus grosse, museau et cou raccourcis, queue
    /// menue, gros yeux ronds. Les réglages de chaque bête (place des yeux dans le dessin de l'adulte rogné, y depuis le
    /// haut) sont dans la table ci-dessous.
    /// </summary>
    public static class BabyArt
    {
        private static Color C(float r, float g, float b) => new Color(r, g, b);

        private sealed class Shape
        {
            public Vector2[] Eyes;
            public Color Iris;
            public float EyeSize = 1f;         // 1 : rayon de 5 pixels pour un petit de 200 pixels
            public bool HeadUp;                // dessin vu de dessus, tête en haut
            public float Warp = 1f;            // force de la déformation
            public float Snout = 1f;           // part de la longueur où commence le museau, qui raccourcit
            public Vector2 Neck = Vector2.zero;   // part de la longueur occupée par un long cou, qui raccourcit aussi
        }

        private static readonly Color Black = C(0.14f, 0.13f, 0.20f);

        private static readonly Dictionary<string, Shape> Shapes = new Dictionary<string, Shape>
        {
            ["anomalocaris-canadensis"] = new Shape { Eyes = new[] { new Vector2(191, 75), new Vector2(157, 146) }, Iris = Black, EyeSize = 2.6f, Warp = 0.7f },
            ["aquilolamna-milarcae"] = new Shape { Eyes = new[] { new Vector2(313, 121) }, Iris = C(0.86f, 0.70f, 0.34f), EyeSize = 1.2f },
            ["basilosaurus-isis"] = new Shape { Eyes = new[] { new Vector2(314, 43) }, Iris = C(0.62f, 0.38f, 0.20f), Snout = 0.87f, EyeSize = 0.9f },
            ["cephalaspis-lyelli"] = new Shape { Eyes = new[] { new Vector2(234, 85), new Vector2(223, 100) }, Iris = C(0.42f, 0.48f, 0.68f), EyeSize = 1.1f, Warp = 0.7f },
            ["dactylioceras-commune"] = new Shape { Eyes = new[] { new Vector2(84, 100) }, Iris = C(0.94f, 0.68f, 0.20f), EyeSize = 2f, Warp = 0f, Snout = 0.48f },
            ["dunkleosteus-terrelli"] = new Shape { Eyes = new[] { new Vector2(295, 58) }, Iris = C(0.66f, 0.60f, 0.40f), EyeSize = 1.2f },
            ["endoceras-proteiforme"] = new Shape { Eyes = new[] { new Vector2(225, 98) }, Iris = C(0.92f, 0.68f, 0.28f), EyeSize = 1.5f, Warp = 0.8f, Snout = 0.8f },
            ["futabasaurus-suzukii"] = new Shape { Eyes = new[] { new Vector2(340, 18) }, Iris = C(0.40f, 0.86f, 0.84f), Neck = new Vector2(0.44f, 0.80f), EyeSize = 0.9f },
            ["hallucigenia-sparsa"] = new Shape { Eyes = new[] { new Vector2(289, 142) }, Iris = C(0.60f, 0.34f, 0.24f), EyeSize = 1f },
            ["helicoprion-bessonowi"] = new Shape { Eyes = new[] { new Vector2(220, 53) }, Iris = C(0.40f, 0.62f, 0.66f), Snout = 0.88f },
            ["kronosaurus-queenslandicus"] = new Shape { Eyes = new[] { new Vector2(268, 75) }, Iris = C(0.96f, 0.80f, 0.24f), Snout = 0.84f },
            ["leedsichthys-problematicus"] = new Shape { Eyes = new[] { new Vector2(229, 47) }, Iris = C(0.72f, 0.58f, 0.34f) },
            ["livyatan-melvillei"] = new Shape { Eyes = new[] { new Vector2(244, 59) }, Iris = C(0.66f, 0.46f, 0.26f), EyeSize = 1.2f },
            ["mawsonia-gigas"] = new Shape { Eyes = new[] { new Vector2(266, 78) }, Iris = C(0.74f, 0.76f, 0.34f), EyeSize = 1.1f },
            ["mesosaurus-tenuidens"] = new Shape { Eyes = new[] { new Vector2(259, 91) }, Iris = C(0.98f, 0.76f, 0.26f), Snout = 0.85f },
            ["nipponites-mirabilis"] = new Shape { Eyes = new[] { new Vector2(199, 157) }, Iris = C(0.92f, 0.66f, 0.26f), EyeSize = 1.6f, Warp = 0f, Snout = 0.72f },
            ["onchopristis-numida"] = new Shape { Eyes = new[] { new Vector2(236, 76) }, Iris = C(0.90f, 0.72f, 0.30f), EyeSize = 1.2f, Snout = 0.7f },
            ["otodus-megalodon"] = new Shape { Eyes = new[] { new Vector2(272, 41) }, Iris = C(0.34f, 0.40f, 0.48f) },
            ["palaeophis-colossaeus"] = new Shape { Eyes = new[] { new Vector2(344, 37) }, Iris = C(0.94f, 0.74f, 0.26f), EyeSize = 1.1f },
            ["proteroctopus-ribeti"] = new Shape { Eyes = new[] { new Vector2(157, 78) }, Iris = C(0.56f, 0.72f, 0.28f), EyeSize = 2f, Warp = 0.5f, Snout = 0.64f },
            ["pterygotus-anglicus"] = new Shape { Eyes = new[] { new Vector2(60, 37), new Vector2(94, 37) }, Iris = C(0.66f, 0.30f, 0.16f), HeadUp = true, EyeSize = 1.8f },
            ["purussaurus-brasiliensis"] = new Shape { Eyes = new[] { new Vector2(275, 8) }, Iris = C(0.98f, 0.80f, 0.26f), Snout = 0.86f, EyeSize = 0.9f },
            ["redlichia-chinensis"] = new Shape { Eyes = new[] { new Vector2(46, 44), new Vector2(86, 44) }, Iris = C(0.50f, 0.56f, 0.70f), HeadUp = true, EyeSize = 2f, Warp = 0.8f },
            ["rolfosteus-canningensis"] = new Shape { Eyes = new[] { new Vector2(260, 55) }, Iris = C(0.90f, 0.66f, 0.26f), EyeSize = 1.3f, Snout = 0.82f },
            ["stenopterygius-quadriscissus"] = new Shape { Eyes = new[] { new Vector2(249, 46) }, Iris = C(0.66f, 0.42f, 0.22f), Snout = 0.82f, EyeSize = 1.1f },
            ["stethacanthus-altonensis"] = new Shape { Eyes = new[] { new Vector2(292, 69) }, Iris = C(0.72f, 0.84f, 0.60f) },
            ["stupendemys-geographica"] = new Shape { Eyes = new[] { new Vector2(238, 84) }, Iris = C(0.80f, 0.62f, 0.28f), Warp = 0.9f, EyeSize = 0.9f },
            ["taniwhasaurus-oweni"] = new Shape { Eyes = new[] { new Vector2(263, 15) }, Iris = C(0.93f, 0.62f, 0.20f), Snout = 0.87f },
            ["tiktaalik-roseae"] = new Shape { Eyes = new[] { new Vector2(252, 9) }, Iris = C(0.92f, 0.72f, 0.28f), Snout = 0.88f, EyeSize = 0.9f },
            ["xiphactinus-audax"] = new Shape { Eyes = new[] { new Vector2(254, 46) }, Iris = C(0.96f, 0.60f, 0.22f) },
        };

        /// <summary>
        /// Dessine la bête à l'âge voulu dans la place donnée : <paramref name="youth"/> = 1 pour le bébé, 0,5 pour le jeune,
        /// 0 pour l'adulte (tel quel, seulement réduit).
        /// </summary>
        public static Color[,] Draw(string id, Color[,] adult, float youth, int maxWidth, int maxHeight) => Draw(id, adult, youth, maxWidth, maxHeight, out _);

        /// <summary>Le même, avec la déformation à rejouer en jeu pour animer le petit (<paramref name="motion"/>).</summary>
        public static Color[,] Draw(string id, Color[,] adult, float youth, int maxWidth, int maxHeight, out YoungShape motion)
        {
            motion = null;
            if (youth <= 0f) return NurseryArt.Shrink(adult, maxWidth, maxHeight);

            // Sans réglage, le petit ne pourrait pas être animé dans son bassin.
            if (!Shapes.TryGetValue(id, out Shape shape)) throw new System.ArgumentException($"Pas de réglage de bébé pour « {id} » : à ajouter dans BabyArt.Shapes.");

            Color[,] src = NurseryArt.Trim(adult);
            if (shape.HeadUp) src = TurnHeadRight(src);
            int w = src.GetLength(0), h = src.GetLength(1);

            // Place de chaque colonne de l'adulte dans le petit, et hauteur de la bête à cet endroit.
            var at = new float[w + 1];
            var tall = new float[w];
            for (int x = 0; x < w; x++)
            {
                float s = (x + 0.5f) / w, head = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 0.85f, s));
                float wide = Mathf.Lerp(1f, Mathf.Lerp(0.56f, 1.14f, head), youth * shape.Warp);
                if (s > shape.Snout) wide *= Mathf.Lerp(1f, 0.62f, youth * Mathf.Clamp01((s - shape.Snout) / 0.03f));
                if (s > shape.Neck.x && s < shape.Neck.y) wide *= Mathf.Lerp(1f, 0.5f, youth);
                at[x + 1] = at[x] + wide;
                tall[x] = Mathf.Lerp(1f, Mathf.Lerp(0.82f, 1.24f, head), youth * shape.Warp);
            }

            int nw = Mathf.CeilToInt(at[w]), nh = Mathf.CeilToInt(h * 1.26f);
            var warped = new Color[nw, nh];
            int column = 0;
            for (int x = 0; x < nw; x++)
            {
                while (column < w - 1 && at[column + 1] < x + 0.5f) column++;
                for (int y = 0; y < nh; y++)
                {
                    int sy = Mathf.FloorToInt((y + 0.5f - nh * 0.5f) / tall[column] + h * 0.5f);
                    if (sy >= 0 && sy < h) warped[x, y] = src[column, sy];
                }
            }

            // Les yeux suivent la déformation, puis le rognage et la réduction.
            Vector2Int corner = Corner(warped);
            Color[,] trimmed = NurseryArt.Trim(warped);
            int limitW = shape.HeadUp ? maxHeight : maxWidth, limitH = shape.HeadUp ? maxWidth : maxHeight;
            Color[,] small = NurseryArt.Shrink(trimmed, limitW, limitH);
            float k = small.GetLength(0) / (float)trimmed.GetLength(0);
            float size = Mathf.Max(small.GetLength(0), small.GetLength(1));
            Vector2Int EyeAt(Vector2 eye)
            {
                float ex = shape.HeadUp ? w - 1 - eye.y : eye.x;
                float ey = shape.HeadUp ? h - 1 - eye.x : h - 1 - eye.y;
                int c = Mathf.Clamp((int)ex, 0, w - 1);
                float px = (at[c] + at[c + 1]) * 0.5f - corner.x, py = (ey + 0.5f - h * 0.5f) * tall[c] + nh * 0.5f - corner.y;
                return new Vector2Int(Mathf.FloorToInt(px * k), Mathf.FloorToInt(py * k));
            }

            int radius = Mathf.Max(1, Mathf.RoundToInt(size * 0.025f * shape.EyeSize * youth));
            RectInt frame = NurseryArt.Bounds(adult);
            Vector2Int eyeAt = EyeAt(shape.Eyes[0]);
            motion = new YoungShape
            {
                Size = new Vector2Int(small.GetLength(0), small.GetLength(1)),
                RowStart = corner.y,
                RowStep = trimmed.GetLength(1) / (float)small.GetLength(1),
                WarpedMiddle = nh * 0.5f,
                AdultMiddle = h * 0.5f,
                HeadUp = shape.HeadUp,
                EyeRadius = radius,
                Iris = shape.Iris,
                Lid = LidColor(small, new Vector2(eyeAt.x, eyeAt.y), radius),
                Eyes = System.Array.ConvertAll(shape.Eyes, eye => new Vector2(frame.x + eye.x + 0.5f, frame.yMax - eye.y - 0.5f)),
                Columns = new float[(small.GetLength(0) + YoungShape.Margin * 2) * YoungShape.Fine],
                Stretch = new float[(small.GetLength(0) + YoungShape.Margin * 2) * YoungShape.Fine],
            };
            for (int i = 0; i < motion.Columns.Length; i++)
            {
                float x = corner.x + ((i + 0.5f) / YoungShape.Fine - YoungShape.Margin) * trimmed.GetLength(0) / small.GetLength(0);
                int c = 0;
                while (c < w - 1 && at[c + 1] < x) c++;
                motion.Columns[i] = c + (x - at[c]) / (at[c + 1] - at[c]);
                motion.Stretch[i] = tall[c];
            }

            foreach (Vector2 eye in shape.Eyes)
            {
                Vector2Int on = EyeAt(eye);
                NurseryArt.BabyEye(small, on.x, on.y, radius, shape.Iris, !shape.HeadUp);
            }

            return shape.HeadUp ? TurnHeadUp(small) : small;
        }

        /// <summary>La couleur moyenne (la médiane) de la peau qui entoure un oeil, sans les pixels trop sombres.</summary>
        private static Color LidColor(Color[,] art, Vector2 eye, int radius)
        {
            var skin = new List<Color>();
            for (int x = 0; x < art.GetLength(0); x++)
            for (int y = 0; y < art.GetLength(1); y++)
            {
                float d = Vector2.Distance(new Vector2(x, y), eye);
                if (d > radius + 0.5f && d < radius + 5f && art[x, y].a > 0.5f && art[x, y].maxColorComponent > 0.28f) skin.Add(art[x, y]);
            }

            if (skin.Count == 0) return Color.gray;
            skin.Sort((a, b) => a.grayscale.CompareTo(b.grayscale));
            return skin[skin.Count / 2];
        }

        private static Vector2Int Corner(Color[,] a)
        {
            int x0 = a.GetLength(0), y0 = a.GetLength(1);
            for (int x = 0; x < a.GetLength(0); x++)
            {
                for (int y = 0; y < a.GetLength(1); y++)
                {
                    if (a[x, y].a < 0.05f) continue;
                    x0 = Mathf.Min(x0, x);
                    y0 = Mathf.Min(y0, y);
                }
            }

            return new Vector2Int(x0, y0);
        }

        /// <summary>Tête en haut (grand y) vers tête à droite (grand x) ; la gauche du dessin passe en haut.</summary>
        private static Color[,] TurnHeadRight(Color[,] a)
        {
            int w = a.GetLength(0), h = a.GetLength(1);
            var r = new Color[h, w];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++) r[y, w - 1 - x] = a[x, y];
            }

            return r;
        }

        private static Color[,] TurnHeadUp(Color[,] a)
        {
            int w = a.GetLength(0), h = a.GetLength(1);
            var r = new Color[h, w];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++) r[h - 1 - y, x] = a[x, y];
            }

            return r;
        }
    }
}
