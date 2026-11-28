using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Dessins des raies, vues de dessus (ailes déployées, tête vers la droite), dans le style des poissons : volume
    /// éclairé par paliers (<see cref="DetailedFish.Shade"/>) et contour sélectif. Dessins originaux d'après l'anatomie
    /// réelle (raie manta de récif : dos noir, taches blanches aux épaules, lobes céphaliques devant la bouche).
    /// </summary>
    public static class RayArt
    {
        private static Color C(float r, float g, float b) => new Color(r, g, b);

        private static readonly Vector3 LightDirection = new Vector3(-0.35f, 0.75f, 0.55f).normalized;

        private const int Width = 112;
        private const int Height = 84;

        private static float Step(float light) => Mathf.Round(light * 6f) / 6f;

        /// <summary>
        /// Raie-guitare géante (Glaucostegus typus), vue de dessus tête à droite : museau triangulaire pointu, disque aux
        /// pectorales anguleuses, petites pelviennes anguleuses, longue queue de requin avec deux dorsales et une petite
        /// caudale ; gris brun sombre, crête plus claire au milieu, bords des nageoires piquetés de points blancs, yeux et
        /// évents sur la tête.
        /// </summary>
        public static Color[,] GiantGuitarfish()
        {
            const int w = 124, h = 60;
            var p = new Color[w, h];
            const float cy = h / 2f;
            Color back = C(0.33f, 0.29f, 0.25f), ridge = C(0.44f, 0.39f, 0.33f), dot = C(0.92f, 0.91f, 0.86f);

            // Demi-largeur du contour à l'abscisse x : le plus large du disque, des pelviennes et de la queue.
            float Half(float x)
            {
                float best = 0f;
                if (x >= 84f && x <= 120f) best = Mathf.Max(best, 24f * Mathf.Pow((120f - x) / 36f, 1.12f));   // bord d'attaque jusqu'au museau pointu
                if (x >= 66f && x < 84f) best = Mathf.Max(best, 6f + (x - 66f));                 // bord de fuite vers la queue
                if (x >= 58f && x <= 66f) best = Mathf.Max(best, 15f - (x - 58f));                // pelvienne : bord d'attaque
                if (x >= 51f && x < 58f) best = Mathf.Max(best, 5f + (x - 51f) * 10f / 7f);       // pelvienne : bord de fuite
                if (x >= 6f && x <= 70f) best = Mathf.Max(best, Mathf.Lerp(1.4f, 5.5f, Mathf.Pow((x - 6f) / 64f, 1.4f)));   // corps et queue
                return best;
            }

            // Relief : bombé au milieu (corps et queue), aminci vers les bords des nageoires.
            float Height(float x, float y)
            {
                float half = Half(x);
                float d = Mathf.Abs(y - cy);
                if (half <= 0f || d >= half) return 0f;
                float edge = Mathf.Min(1f, (half - d) / 6f);
                float body = Mathf.Exp(-d * d / 26f) * Mathf.Clamp01((x - 6f) / 10f) * Mathf.Clamp01((118f - x) / 14f);
                return edge * 0.35f + body * 0.75f;
            }

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float hx = x + 0.5f, hy = y + 0.5f;
                    float height = Height(hx, hy);
                    if (height <= 0f) continue;
                    float dx = Height(hx + 1f, hy) - Height(hx - 1f, hy);
                    float dy = Height(hx, hy + 1f) - Height(hx, hy - 1f);
                    var normal = new Vector3(-dx * 1.3f, -dy * 1.3f, 0.32f).normalized;
                    float light =  0.72f + 0.42f * Mathf.Max(0f, Vector3.Dot(normal, LightDirection));
                    float d = Mathf.Abs(hy - cy);
                    Color color = Color.Lerp(back, ridge, Mathf.Exp(-d * d / 6f) * Mathf.Clamp01((x - 8f) / 20f));
                    // Points blancs serrés le long des bords des pectorales et des pelviennes.
                    float toEdge = Half(hx) - d;
                    bool fin = Half(hx) > Mathf.Lerp(1.4f, 5.5f, Mathf.Pow(Mathf.Clamp01((hx - 6f) / 64f), 1.4f)) + 1.5f;
                    if (fin && toEdge < 3.2f && ((x + y * 2) % 3 == 0) && Hash(x, y) > 0.35f) color = dot;
                    p[x, y] = DetailedFish.Shade(color, Step(light));
                }
            }

            // Les deux dorsales sur la queue, vues d'en haut : lames sombres au liseré clair.
            foreach ((int x0, int x1) in new[] { (40, 50), (22, 30) })
            {
                for (int x = x0; x <= x1; x++)
                {
                    float k = (x - x0) / (float)(x1 - x0);
                    int half = k > 0.25f ? 1 : 0;
                    for (int y = Mathf.RoundToInt(cy) - half; y <= Mathf.RoundToInt(cy) + half; y++) p[x, y] = DetailedFish.Shade(C(0.24f, 0.21f, 0.18f), 0.9f);
                    if (k > 0.3f) p[x, Mathf.RoundToInt(cy) + half + 1] = DetailedFish.Shade(C(0.56f, 0.50f, 0.42f), 1.05f);
                }
            }

            // Petite caudale au bout de la queue, le lobe du haut plus long.
            for (int x = 1; x <= 9; x++)
            {
                int top = Mathf.RoundToInt(cy + (9 - x) * 0.9f), bottom = Mathf.RoundToInt(cy - (9 - x) * 0.45f);
                for (int y = bottom; y <= top; y++) if (!PixelArt.IsFilled(p, x, y)) p[x, y] = DetailedFish.Shade(back, y > cy ? 1f : 0.82f);
            }

            // Yeux et évents sur le dessus de la tête.
            foreach (float side in new[] { -1f, 1f })
            {
                int ey = Mathf.RoundToInt(cy + side * 4.5f);
                p[101, ey] = C(0.06f, 0.05f, 0.05f);
                p[102, ey] = C(0.06f, 0.05f, 0.05f);
                p[101, ey + (side > 0 ? 1 : -1)] = C(0.62f, 0.58f, 0.50f);
                p[96, Mathf.RoundToInt(cy + side * 5.5f)] = C(0.14f, 0.12f, 0.10f);
                p[95, Mathf.RoundToInt(cy + side * 5.5f)] = C(0.14f, 0.12f, 0.10f);
            }

            PixelArt.SelectiveOutline(p, C(0.10f, 0.08f, 0.07f));
            return p;
        }

        /// <summary>
        /// Requin-tapis barbu (Eucrossorhinus dasypogon), vu de dessus comme on le voit posé sur le récif : tête large et
        /// plate frangée de barbillons ramifiés, grandes pectorales et pelviennes arrondies, deux dorsales rondes sur la
        /// queue, longue queue fine ; tout le corps couvert d'un réseau de rosaces brunes sur fond sable.
        /// </summary>
        public static Color[,] TasselledWobbegong()
        {
            const int w = 132, h = 70;
            var p = new Color[w, h];
            const float cy = h / 2f;
            Color sand = C(0.80f, 0.66f, 0.48f), web = C(0.38f, 0.24f, 0.15f), spot = C(0.30f, 0.20f, 0.14f);

            // Ligne médiane un peu ondulée vers la queue (le requin nage en serpentant).
            float Mid(float x) => cy + (x < 70f ? Mathf.Sin((70f - x) / 18f) * 3.5f * Mathf.Clamp01((70f - x) / 30f) : 0f);

            float Ellipse(float x, float y, float ex, float ey, float rx, float ry, float tilt = 0f)
            {
                float c = Mathf.Cos(tilt), s = Mathf.Sin(tilt);
                float u = (x - ex) * c + (y - ey) * s, v = -(x - ex) * s + (y - ey) * c;
                return 1f - (u * u / (rx * rx) + v * v / (ry * ry));
            }

            // Champ de forme : positif dedans, de plus en plus grand vers le cœur des formes.
            float Field(float x, float y)
            {
                float m = Mid(x);
                float best = -1f;
                if (x >= 3f && x <= 112f)
                {
                    float half = Mathf.Lerp(1.4f, 12f, Mathf.Pow(Mathf.Clamp01((x - 3f) / 95f), 1.3f));
                    best = Mathf.Max(best, 1f - Mathf.Pow((y - m) / half, 2f));
                }

                best = Mathf.Max(best, Ellipse(x, y, 111f, cy, 14f, 16f));
                foreach (float s in new[] { -1f, 1f })
                {
                    best = Mathf.Max(best, Ellipse(x, y, 86f, cy + s * 15f, 8.5f, 14f, s * 0.45f));
                    best = Mathf.Max(best, Ellipse(x, y, 60f, Mid(60f) + s * 10f, 5.5f, 8.5f, s * 0.5f));
                }

                best = Mathf.Max(best, Ellipse(x, y, 10f, Mid(10f) + 1.5f, 8f, 2.6f));
                return best;
            }

            // Réseau de rosaces : cellules irrégulières, bord brun, centre parfois piqué d'un point sombre.
            Color Pattern(int x, int y)
            {
                const float cell = 5.2f;
                int gx = Mathf.FloorToInt(x / cell), gy = Mathf.FloorToInt(y / cell);
                float d1 = 99f, d2 = 99f, hash = 0f;
                for (int a = -1; a <= 1; a++)
                {
                    for (int b = -1; b <= 1; b++)
                    {
                        float px = (gx + a + 0.05f + 0.9f * Hash(gx + a, gy + b)) * cell;
                        float py = (gy + b + 0.05f + 0.9f * Hash(gy + b + 71, gx + a + 13)) * cell;
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(px, py));
                        if (d < d1)
                        {
                            d2 = d1;
                            d1 = d;
                            hash = Hash(gx + a + 5, gy + b + 9);
                        }
                        else if (d < d2)
                        {
                            d2 = d;
                        }
                    }
                }

                if (d1 < 1f && hash > 0.55f) return spot;
                if (d2 - d1 < 0.9f) return web;
                if (d1 > 1.6f && d1 < 2.3f && hash > 0.3f) return Color.Lerp(web, sand, 0.45f);
                Color inside = d1 < 1.4f ? C(0.90f, 0.80f, 0.62f) : Color.Lerp(sand, C(0.66f, 0.50f, 0.34f), Mathf.Clamp01(d1 / cell));
                // Grandes marbrures plus sombres qui cassent le réseau, comme sur le vrai requin.
                float blotch = Mathf.PerlinNoise(x * 0.09f + 4f, y * 0.09f + 9f);
                return blotch > 0.6f ? Color.Lerp(inside, spot, 0.45f) : inside;
            }

            float Height(float x, float y)
            {
                float f = Field(x, y);
                if (f <= 0f) return 0f;
                float d = Mathf.Abs(y - Mid(x));
                float body = Mathf.Exp(-d * d / 40f) * Mathf.Clamp01((x - 6f) / 30f) * Mathf.Clamp01((126f - x) / 16f);
                return Mathf.Min(1f, f * 3f) * 0.3f + body * 0.8f;
            }

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    float hx = x + 0.5f, hy = y + 0.5f;
                    float height = Height(hx, hy);
                    if (height <= 0f) continue;
                    float dx = Height(hx + 1f, hy) - Height(hx - 1f, hy);
                    float dy = Height(hx, hy + 1f) - Height(hx, hy - 1f);
                    var normal = new Vector3(-dx * 1.3f, -dy * 1.3f, 0.32f).normalized;
                    float light = 0.70f + 0.45f * Mathf.Max(0f, Vector3.Dot(normal, LightDirection));
                    p[x, y] = DetailedFish.Shade(Pattern(x, y), Step(light));
                }
            }

            // Les deux dorsales rondes, couchées sur le côté comme sur le requin posé.
            foreach ((float ex, float rx, float ry) in new[] { (47f, 5.5f, 4.5f), (32f, 4.8f, 3.8f) })
            {
                float ey = Mid(ex) + 3.5f;
                for (int x = Mathf.FloorToInt(ex - rx - 1); x <= Mathf.CeilToInt(ex + rx + 1); x++)
                {
                    for (int y = Mathf.FloorToInt(ey - ry - 1); y <= Mathf.CeilToInt(ey + ry + 1); y++)
                    {
                        float e = Ellipse(x + 0.5f, y + 0.5f, ex, ey, rx, ry);
                        if (e <= 0f || x < 0 || y < 0 || x >= w || y >= h) continue;
                        Color c = e < 0.25f ? C(0.36f, 0.24f, 0.16f) : Pattern(x + 40, y + 17);
                        p[x, y] = DetailedFish.Shade(c, e < 0.25f ? 0.9f : (y > ey ? 1.12f : 0.96f));
                    }
                }
            }

            // Barbillons ramifiés tout autour du museau : petites houppes qui débordent de la tête.
            Color tassel = C(0.66f, 0.52f, 0.36f), tasselDark = C(0.46f, 0.34f, 0.24f);
            for (float angle = -95f; angle <= 95f; angle += 9f)
            {
                float rad = angle * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                var root = new Vector2(111f + 14f * dir.x, cy + 16f * dir.y);
                int len = 3 + Mathf.RoundToInt(Hash(Mathf.RoundToInt(angle) + 200, 3) * 2f);
                for (int k = 0; k <= len; k++)
                {
                    Vector2 q = root + dir * k;
                    PixelArt.Set(p, Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), k == len ? tasselDark : tassel);
                }

                // Une petite fourche au bout de chaque houppe.
                Vector2 tip = root + dir * len;
                var side = new Vector2(-dir.y, dir.x);
                PixelArt.Set(p, Mathf.RoundToInt(tip.x + side.x + dir.x), Mathf.RoundToInt(tip.y + side.y + dir.y), tasselDark);
                PixelArt.Set(p, Mathf.RoundToInt(tip.x - side.x + dir.x), Mathf.RoundToInt(tip.y - side.y + dir.y), tasselDark);
            }

            // Petits yeux sur le dessus de la tête, cerclés de clair.
            foreach (float s in new[] { -1f, 1f })
            {
                int ey = Mathf.RoundToInt(cy + s * 7f);
                p[110, ey] = C(0.06f, 0.05f, 0.05f);
                p[111, ey] = C(0.06f, 0.05f, 0.05f);
                p[110, ey + (s > 0 ? 1 : -1)] = C(0.86f, 0.80f, 0.64f);
                p[111, ey + (s > 0 ? 1 : -1)] = C(0.86f, 0.80f, 0.64f);
            }

            PixelArt.SelectiveOutline(p, C(0.16f, 0.10f, 0.07f));
            return p;
        }

        private static float Hash(int x, int y)
        {
            unchecked
            {
                int n = x * 374761393 + y * 668265263;
                n = (n ^ (n >> 13)) * 1274126177;
                return ((n ^ (n >> 16)) & 0xffff) / 65535f;
            }
        }

        /// <summary>Raie manta de récif (Mobula alfredi).</summary>
        public static Color[,] ReefManta()
        {
            var p = new Color[Width, Height];
            Color back = C(0.20f, 0.23f, 0.29f);
            Color patch = C(0.80f, 0.83f, 0.86f);
            Color tail = C(0.10f, 0.11f, 0.14f);

            const float cy = Height / 2f;
            const float headX = 88f;   // bord avant de la tête
            const float tipX = 54f;    // pointe des ailes, un peu en arrière de la tête
            const float baseX = 36f;   // départ de la queue
            const float halfSpan = 39f;

            // Queue fine et petite nageoire dorsale, sous le corps.
            CreatureArt.Limb(p, baseX + 2f, cy, 12f, cy + 1f, 1.1f, tail);
            CreatureArt.Blob(p, baseX + 1f, cy, 3.5f, 2.2f, tail);

            // Hauteur du corps : épaisse au milieu, très fine au bout des ailes.
            float HeightAt(float x, float y)
            {
                float t = Mathf.Abs(y + 0.5f - cy) / halfSpan;
                if (t >= 1f)
                {
                    return 0f;
                }

                // Bord d'attaque arrondi, bord de fuite creusé en croissant.
                float front = tipX + (headX - tipX) * Mathf.Pow(1f - t * t, 0.75f);
                float rear = tipX - (tipX - baseX) * Mathf.Pow(1f - t, 1.7f);
                float px = x + 0.5f;
                if (px < rear || px > front)
                {
                    return 0f;
                }

                // Tête plus étroite que les ailes : une encoche de chaque côté, en avant.
                float edge = Mathf.Min(px - rear, front - px);
                float body = 1f - t * t;
                // Corps central bombé, de la tête à la queue.
                float ridge = Mathf.Exp(-t * t * 18f) * Mathf.Clamp01((px - baseX) / 10f) * Mathf.Clamp01((headX - px) / 6f);
                return Mathf.Min(1f, edge / 9f) * (0.25f + 0.45f * body * body) + 0.6f * ridge;
            }

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    float h = HeightAt(x, y);
                    if (h <= 0f)
                    {
                        continue;
                    }

                    float dx = HeightAt(x + 1, y) - HeightAt(x - 1, y);
                    float dy = HeightAt(x, y + 1) - HeightAt(x, y - 1);
                    var normal = new Vector3(-dx * 2.2f, -dy * 2.2f, 0.3f).normalized;
                    float light = 0.55f + 0.7f * Mathf.Max(0f, Vector3.Dot(normal, LightDirection));

                    // Taches blanches des épaules : deux triangles clairs de part et d'autre de la tête.
                    float t = (y + 0.5f - cy) / halfSpan;
                    float at = Mathf.Abs(t);
                    float u = (x + 0.5f - tipX) / (headX - tipX);
                    bool shoulder = at > 0.16f && at < 0.62f && u > 0.35f && u < 0.92f
                        && u > 0.35f + at * 0.55f && u < 1.02f - at * 0.55f;
                    Color color = shoulder ? Color.Lerp(patch, back, Mathf.InverseLerp(0.45f, 0.62f, at)) : back;

                    // Fines rides sur le dos, le long des ailes.
                    if (!shoulder && (int)(at * 40f) % 7 == 0 && u > 0.2f && at > 0.1f)
                    {
                        light -= 0.08f;
                    }

                    p[x, y] = DetailedFish.Shade(color, Step(light));
                }
            }

            // Arête du dos, légèrement plus claire, de la tête à la queue.
            for (int x = (int)baseX + 3; x < (int)headX - 6; x++)
            {
                int y = Mathf.RoundToInt(cy);
                if (PixelArt.IsFilled(p, x, y))
                {
                    p[x, y] = Color.Lerp(p[x, y], C(0.32f, 0.36f, 0.42f), 0.5f);
                }
            }

            // Lobes céphaliques (enroulés devant la bouche) et bouche large entre eux.
            Color lobe = C(0.16f, 0.18f, 0.22f);
            CreatureArt.Limb(p, headX - 2f, cy + 6f, headX + 5f, cy + 7.5f, 3f, lobe);
            CreatureArt.Limb(p, headX - 2f, cy - 6f, headX + 5f, cy - 7.5f, 3f, lobe);
            CreatureArt.Limb(p, headX + 5f, cy + 7.5f, headX + 6f, cy + 4.5f, 2f, lobe);
            CreatureArt.Limb(p, headX + 5f, cy - 7.5f, headX + 6f, cy - 4.5f, 2f, lobe);
            for (int y = Mathf.RoundToInt(cy - 4f); y <= Mathf.RoundToInt(cy + 4f); y++)
            {
                PixelArt.Set(p, (int)headX, y, C(0.05f, 0.05f, 0.07f));
                PixelArt.Set(p, (int)headX - 1, y, C(0.22f, 0.24f, 0.28f));
            }

            // Yeux sur les côtés de la tête.
            foreach (float side in new[] { -1f, 1f })
            {
                int ex = (int)headX - 5;
                int ey = Mathf.RoundToInt(cy + side * 10f);
                PixelArt.Set(p, ex, ey, C(0.02f, 0.02f, 0.03f));
                PixelArt.Set(p, ex + 1, ey, C(0.02f, 0.02f, 0.03f));
                PixelArt.Set(p, ex + 1, ey + (side > 0 ? 1 : -1), C(0.85f, 0.88f, 0.92f));
            }

            return CreatureArt.Finish(p, C(0.03f, 0.04f, 0.07f));
        }
    }
}
