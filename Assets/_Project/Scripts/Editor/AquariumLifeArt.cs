using System.IO;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Vie de l'aquarium (pixel art provisoire) : plantes animées (3 images), bulle, rayon de lumière, petits poissons des bancs, reflets
    /// d'eau au sol, méduse qui pulse, et visiteurs (le pêcheur recoloré).
    /// </summary>
    public static class AquariumLifeArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static float Noise(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 73856093 ^ y * 19349663 ^ seed * 83492791;
                h = (h << 13) ^ h;
                return ((h * (h * h * 15731 + 789221) + 1376312589) & 0x7fffffff) / 2147483647f;
            }
        }

        // ======================================================================
        // Vie des bassins
        // ======================================================================

        /// <summary>
        /// Plante qui ondule (3 images : penchée à gauche, droite, penchée à droite). Tiges qui partent du bas ;
        /// <paramref name="leaves"/> : feuilles en pointe le long des tiges.
        /// </summary>
        public static Color[,] Plant(int frame, int width, int height, int stems, Color main, Color dark, Color tip, bool broad, int seed)
        {
            var p = new Color[width, height];
            float bend = frame - 1f;
            for (int s = 0; s < stems; s++)
            {
                float baseX = width * 0.5f + (s - (stems - 1) * 0.5f) * Mathf.Max(1.5f, (width - 4f) / Mathf.Max(1, stems));
                int length = Mathf.RoundToInt(height * (0.6f + 0.4f * Noise(s, seed, 1)));
                for (int k = 0; k < length; k++)
                {
                    float t = k / (float)height;
                    float x = baseX + Mathf.Sin(k * 0.22f + s * 1.7f + seed) * 1.2f + bend * t * t * 4f;
                    Color c = k > length - 3 ? tip : (k + s) % 5 == 0 ? dark : main;
                    int ix = Mathf.RoundToInt(x);
                    PixelArt.Set(p, ix, k, c);
                    if (broad && k < length - 4) PixelArt.Set(p, ix + 1, k, (k + s) % 5 == 0 ? dark : DetailedFish.Shade(main, 0.88f));
                    if (k % 6 == 3 && k < length - 3)
                    {
                        int side = (k / 6 + s) % 2 == 0 ? 1 : -1;
                        PixelArt.Set(p, ix + side * (broad ? 2 : 1), k + 1, main);
                        PixelArt.Set(p, ix + side * (broad ? 3 : 2), k + 2, tip);
                    }
                }
            }

            return p;
        }

        /// <summary>Bulle 5×5 : anneau clair et reflet, centre presque transparent.</summary>
        public static Color[,] Bubble()
        {
            // Petit anneau clair de 4×4 et un reflet : se lit tout de suite comme une bulle.
            var p = new Color[4, 4];
            Color ring = C(0.86f, 0.97f, 1f, 0.9f);
            foreach (Vector2Int k in new[] { new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(0, 1), new Vector2Int(3, 1), new Vector2Int(0, 2), new Vector2Int(3, 2), new Vector2Int(1, 3), new Vector2Int(2, 3) })
            {
                p[k.x, k.y] = ring;
            }

            p[1, 2] = C(1f, 1f, 1f, 1f);
            return p;
        }

        /// <summary>Rayon de lumière 28×76 : bande oblique très transparente, plus forte en haut.</summary>
        public static Color[,] LightRay()
        {
            var p = new Color[28, 76];
            for (int y = 0; y < 76; y++)
            {
                float center = 6f + y * 0.2f;
                float alpha = Mathf.Lerp(0.02f, 0.2f, y / 75f);
                for (int x = 0; x < 28; x++)
                {
                    float d = Mathf.Abs(x - center);
                    if (d < 5f) p[x, y] = C(0.86f, 0.98f, 1f, d < 3f ? alpha : alpha * 0.5f);
                }
            }

            return p;
        }

        /// <summary>Petit poisson d'un banc 8×5, 2 images (queue d'un côté puis de l'autre).</summary>
        public static Color[,] TinyFish(int frame, Color body, Color belly, Color fin)
        {
            var p = new Color[8, 5];
            for (int x = 2; x <= 6; x++) PixelArt.Set(p, x, 2, body);
            for (int x = 3; x <= 5; x++) PixelArt.Set(p, x, 3, body);
            for (int x = 3; x <= 5; x++) PixelArt.Set(p, x, 1, belly);
            PixelArt.Set(p, 6, 3, C(0.05f, 0.05f, 0.05f)); // œil
            PixelArt.Set(p, 0, frame == 0 ? 3 : 1, fin);
            PixelArt.Set(p, 1, 2, fin);
            PixelArt.Set(p, 0, frame == 0 ? 2 : 2, fin);
            return p;
        }

        /// <summary>Reflets d'eau au sol 64×24 (3 images) : réseau de lignes claires qui ondulent, très transparent.</summary>
        public static Color[,] Caustics(int frame, Color tint)
        {
            var p = new Color[64, 24];
            float shift = frame * 2.1f;
            for (int x = 0; x < 64; x++)
            {
                for (int y = 0; y < 24; y++)
                {
                    float v = Mathf.Sin(x * 0.3f + shift + Mathf.Sin(y * 0.55f + shift) * 1.5f)
                        + Mathf.Sin(y * 0.5f - shift * 0.7f + Mathf.Sin(x * 0.25f) * 1.5f);
                    if (v > 1.35f)
                    {
                        float fade = 1f - Mathf.Abs(y - 11.5f) / 12f;
                        p[x, y] = new Color(tint.r, tint.g, tint.b, 0.28f * fade);
                    }
                }
            }

            return p;
        }

        /// <summary>Méduse 14×18, 2 images : ombrelle ouverte puis contractée, tentacules qui suivent.</summary>
        public static Color[,] Jelly(int frame, Color color)
        {
            var p = new Color[14, 18];
            float rx = frame == 0 ? 5.5f : 4.2f;
            float ry = frame == 0 ? 4f : 5f;
            const float cx = 6.5f;
            const float cy = 12f;
            for (int x = 0; x < 14; x++)
            {
                for (int y = 0; y < 18; y++)
                {
                    float u = (x - cx) / rx;
                    float v = (y - cy) / ry;
                    if (v >= -0.2f && u * u + v * v <= 1f)
                    {
                        p[x, y] = v > 0.5f ? new Color(Mathf.Min(1f, color.r + 0.2f), Mathf.Min(1f, color.g + 0.2f), Mathf.Min(1f, color.b + 0.2f), 0.85f) : new Color(color.r, color.g, color.b, 0.75f);
                    }
                }
            }

            for (int t = -2; t <= 2; t++)
            {
                for (int k = 1; k <= (frame == 0 ? 8 : 6); k++)
                {
                    int x = Mathf.RoundToInt(cx + t * (frame == 0 ? 2f : 1.4f) + Mathf.Sin(k * 0.9f + t) * 0.8f);
                    PixelArt.Set(p, x, Mathf.RoundToInt(cy - 1 - k), new Color(color.r, color.g, color.b, 0.55f));
                }
            }

            return p;
        }

        /// <summary>
        /// Méduse détaillée 20×26, 3 images (ouverte, à mi-course, contractée), 3 sortes : 0 = aurélie (ombrelle laiteuse
        /// aux quatre anneaux orangés, frange courte), 1 = pélagie (rose tachetée, longs tentacules et bras frisés),
        /// 2 = mauve (bord lumineux, bras en rubans). Translucide, bord de l'ombrelle plus clair.
        /// </summary>
        public static Color[,] JellyDetailed(int frame, int kind)
        {
            var p = new Color[20, 26];
            Color bell = kind == 0 ? C(0.86f, 0.92f, 1f) : kind == 1 ? C(0.98f, 0.52f, 0.70f) : C(0.74f, 0.56f, 0.98f);
            Color rim = kind == 2 ? C(0.96f, 0.86f, 1f) : Color.Lerp(bell, Color.white, 0.5f);
            Color arm = kind == 0 ? C(0.96f, 0.70f, 0.56f) : Color.Lerp(bell, Color.white, 0.25f);
            float rx = frame == 0 ? 8f : frame == 1 ? 7f : 5.6f;
            float ry = frame == 0 ? 5f : frame == 1 ? 5.6f : 6.6f;
            const float cx = 9.5f;
            const float cy = 17f;

            // Ombrelle : dôme translucide, plus dense au sommet, bord clair en bas.
            for (int x = 0; x < 20; x++)
            {
                for (int y = 0; y < 26; y++)
                {
                    float u = (x + 0.5f - cx) / rx;
                    float v = (y + 0.5f - cy) / ry;
                    if (v < -0.25f || u * u + v * v > 1f)
                    {
                        continue;
                    }

                    float d = u * u + v * v;
                    Color c = d > 0.72f || v < -0.05f ? rim : Color.Lerp(bell, Color.white, Mathf.Round(v * 3f) / 3f * 0.35f);
                    p[x, y] = new Color(c.r, c.g, c.b, d > 0.72f ? 0.92f : 0.62f + v * 0.2f);
                }
            }

            int top = Mathf.RoundToInt(cy);
            if (kind == 0)
            {
                // Les quatre anneaux de l'aurélie, en trèfle.
                foreach (Vector2 o in new[] { new Vector2(-2.2f, 1.5f), new Vector2(2.2f, 1.5f), new Vector2(-1f, 3.5f), new Vector2(1f, 3.5f) })
                {
                    for (int a = 0; a < 8; a++)
                    {
                        float ang = a * Mathf.PI / 4f;
                        PixelArt.Set(p, Mathf.RoundToInt(cx - 0.5f + o.x + Mathf.Cos(ang) * 1.2f), Mathf.RoundToInt(top + o.y + Mathf.Sin(ang) * 1.2f), C(0.98f, 0.62f, 0.46f, 0.9f));
                    }
                }
            }
            else if (kind == 1)
            {
                foreach (Vector2Int s in new[] { new Vector2Int(7, 19), new Vector2Int(11, 20), new Vector2Int(9, 18), new Vector2Int(12, 18), new Vector2Int(6, 18) })
                {
                    PixelArt.Set(p, s.x, s.y, C(0.80f, 0.20f, 0.40f, 0.9f)); // taches
                }
            }

            // Tentacules fins tout autour du bord, et bras plus épais au centre ; plus longs quand elle s'ouvre.
            int tentacleLength = kind == 1 ? (frame == 2 ? 11 : 15) : kind == 0 ? 5 : 9;
            for (int t = -3; t <= 3; t++)
            {
                for (int k = 1; k <= tentacleLength; k++)
                {
                    float x = cx - 0.5f + t * rx / 3.4f + Mathf.Sin(k * 0.7f + t + frame) * 0.9f;
                    PixelArt.Set(p, Mathf.RoundToInt(x), top - 1 - k, new Color(rim.r, rim.g, rim.b, 0.55f - k * 0.02f));
                }
            }

            int armLength = kind == 0 ? 6 : 12 - frame * 2;
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 1; k <= armLength; k++)
                {
                    float x = cx - 0.5f + side * 1.2f + Mathf.Sin(k * 0.55f + side + frame * 0.8f) * 1.3f;
                    PixelArt.Set(p, Mathf.RoundToInt(x), top - 1 - k, new Color(arm.r, arm.g, arm.b, 0.85f));
                    if (kind != 0 && k % 2 == 0)
                    {
                        PixelArt.Set(p, Mathf.RoundToInt(x) + side, top - 1 - k, new Color(arm.r, arm.g, arm.b, 0.6f)); // frisures
                    }
                }
            }

            return p;
        }

        // ======================================================================
        // Visiteurs
        // ======================================================================

        /// <summary>
        /// Une image du pêcheur, recolorée en visiteur : la chemise et le short changent de teinte (le chapeau et la peau
        /// restent). Lit le PNG déjà généré du pêcheur.
        /// </summary>
        public static Color[,] Visitor(string fisherPng, float shirtHue, float shortsHue, float shortsSat, float shortsValue)
        {
            string full = Path.Combine(Directory.GetParent(Application.dataPath).FullName, fisherPng);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(File.ReadAllBytes(full));
            var p = new Color[texture.width, texture.height];
            for (int x = 0; x < texture.width; x++)
            {
                for (int y = 0; y < texture.height; y++)
                {
                    Color c = texture.GetPixel(x, y);
                    Color.RGBToHSV(c, out float h, out float s, out float v);
                    if (c.a > 0.5f && s > 0.35f && h > 0.44f && h < 0.6f)
                    {
                        c = Color.HSVToRGB(shirtHue, s, v); // chemise
                    }
                    else if (c.a > 0.5f && s > 0.6f && v > 0.45f && h > 0.03f && h < 0.1f)
                    {
                        c = Color.HSVToRGB(shortsHue, s * shortsSat, v * shortsValue); // short
                    }

                    c.a = texture.GetPixel(x, y).a;
                    p[x, y] = c;
                }
            }

            Object.DestroyImmediate(texture);
            return p;
        }
    }
}
