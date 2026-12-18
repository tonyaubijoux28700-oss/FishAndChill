using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage Côte des Squelettes en grande vitre : on part de la plage, on traverse la forêt de kelp froide, on longe un
    /// vieux cargo échoué dont la proue sort de l'eau dans la brume, puis on arrive au large, où un squelette de baleine
    /// repose sur le fond. La surface est visible : brume et dunes au-dessus. 32 px par case, y depuis le haut.
    /// </summary>
    public static class AquariumPanoramaSkeletonArt
    {
        private const float Surface = 72f;

        /// <summary>Hauteur de la surface, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        // ---------- Relief ----------

        /// <summary>Rochers de la forêt de kelp (hauteur au-dessus du sable).</summary>
        private static float Rocks(float x)
        {
            float r = 34f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(x * 0.019f + 0.6f)), 1.4f) + 14f * Mathf.Max(0f, Mathf.Sin(x * 0.052f + 1f));
            return r * Smooth(110f, 170f, x) * Smooth(640f, 560f, x);
        }

        private static float Ground(float x)
        {
            float sand = 260f + Mathf.Sin(x * 0.03f) * 2f + 14f * Smooth(1300f, 1620f, x);
            float beach = 150f * Smooth(150f, 0f, x);   // la plage descend dans l'eau
            return sand - beach - Rocks(x);
        }

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells) => Mathf.Max(0f, (WaterBottom - Ground(cells * PixelsPerUnit)) / PixelsPerUnit);

        // ---------- L'épave ----------

        private const float Stern = 696f, Bow = 1200f;

        /// <summary>Le trou dans la coque (la lingue y vit) : centre et rayons.</summary>
        private static readonly Vector2 HoleCenter = new Vector2(812f, 226f), HoleRadius = new Vector2(17f, 19f);

        /// <summary>Bord droit du trou, en cases depuis le coin bas gauche de l'eau (pour la lingue).</summary>
        public static Vector2 HoleSpot => new Vector2((HoleCenter.x + HoleRadius.x * 0.4f) / PixelsPerUnit, (WaterBottom - HoleCenter.y) / PixelsPerUnit);

        private static float KeelY(float x) => 266f - (x - Stern) * 0.028f;
        private static float DeckY(float x) => KeelY(x) - 74f - Mathf.Max(0f, x - 1080f) * 0.12f;   // la proue se relève

        /// <summary>Le vieux cargo posé sur le fond, cassé à l'arrière : coque, passerelle, cheminée, mât qui sort de l'eau.</summary>
        private static bool Hull(float x, float y, out Color color)
        {
            color = default;
            bool wet = y > Surface;
            Color c;
            float keel = KeelY(x), deck = DeckY(x);
            float jag = Stern + Mathf.Abs(Mathf.Sin(y * 0.23f)) * 8f + Hash(0, (int)(y / 4f), 41) * 12f;   // l'arrière arraché
            float stem = Bow + (keel - y) / (keel - deck) * 48f - Mathf.Pow(Mathf.Clamp01((y - deck) / (keel - deck)), 3f) * 40f;   // étrave inclinée, pied arrondi
            bool inHull = x > jag && x < stem && y > deck && y < keel + 12f;

            // Superstructures : passerelle, cheminée, mât et haubans.
            bool bridge = x > 996f && x < 1088f && y > deck - 44f && y <= deck;
            bool funnel = x > 1030f + (deck - y) * 0.08f && x < 1058f + (deck - y) * 0.08f && y > deck - 74f && y <= deck - 44f;
            bool mast = Mathf.Abs(x - 862f - (DeckY(862f) - y) * 0.05f) < 2.6f && y > 26f && y <= DeckY(862f);
            bool yard = Mathf.Abs(y - 50f) < 1.6f && Mathf.Abs(x - 864f) < 24f;
            bool rail = y > deck - 7f && y <= deck && x > jag + 6f && x < stem - 4f && (Mathf.Repeat(x, 11f) < 1.6f || Mathf.Abs(y - (deck - 6f)) < 0.8f);
            float stay = Mathf.Abs((y - 30f) - (x - 862f) * ((DeckY(1210f) - 30f) / (1210f - 862f)));
            bool wire = x > 864f && x < 1210f && stay < 0.6f;
            if (!inHull && !bridge && !funnel && !mast && !yard && !rail && !wire) return false;

            if (inHull)
            {
                float ex = (x - HoleCenter.x) / HoleRadius.x, ey = (y - HoleCenter.y) / HoleRadius.y;
                if (ex * ex + ey * ey + (Mathf.PerlinNoise(x * 0.15f, y * 0.15f) - 0.5f) * 0.6f < 1f)
                {
                    color = Mathf.Repeat(x, 12f) < 2f ? C(0.12f, 0.13f, 0.14f) : C(0.03f, 0.04f, 0.05f);   // dedans, des membrures
                    return true;
                }

                if (x < jag + 7f)
                {
                    color = Mathf.Repeat(y, 9f) < 3f ? C(0.22f, 0.13f, 0.10f) : C(0.08f, 0.07f, 0.07f);   // la cassure
                    return true;
                }

                // Coque noire, carène rouge, rouille ; tôles rivetées ; volume arrondi vers la quille.
                float v = (y - deck) / (keel - deck);
                Color paint = v > 0.62f ? C(0.44f, 0.16f, 0.13f) : C(0.21f, 0.20f, 0.20f);
                float rust = Mathf.PerlinNoise(x * 0.03f, y * 0.04f + 7f) + Mathf.PerlinNoise(x * 0.12f, y * 0.12f) * 0.4f;
                c = rust > 0.80f ? C(0.62f, 0.33f, 0.18f) : rust > 0.64f ? C(0.48f, 0.26f, 0.17f) : paint;
                if (Mathf.PerlinNoise(x * 0.45f, y * 0.015f) > 0.72f && rust > 0.45f) c = Color.Lerp(c, C(0.76f, 0.42f, 0.20f), 0.5f);   // coulures
                float seamX = Mathf.Repeat(x - Stern, 36f), seamY = Mathf.Repeat(y - deck, 24f);
                if (seamX < 1.1f || seamY < 1.1f) c = Darker(c, 0.7f);
                else if ((seamX < 3f || seamY < 3f) && ((int)x + (int)y) % 5 == 0) c = Darker(c, 1.3f);
                if (v < 0.07f) c = C(0.66f, 0.60f, 0.50f);            // plat-bord
                else if (v < 0.11f) c = C(0.30f, 0.24f, 0.20f);
                c = Darker(c, 1.1f - Mathf.Pow(v, 2f) * 0.42f);
                if (Mathf.Abs(y - (deck + 22f)) < 6f)
                {
                    float r = Mathf.Abs(Mathf.Repeat(x - Stern - 20f, 34f) - 17f);
                    float d = Mathf.Sqrt(r * r + (y - deck - 22f) * (y - deck - 22f));
                    if (d < 6f && x < stem - 30f) c = d < 3.6f ? C(0.08f, 0.16f, 0.17f) : d < 4.8f ? C(0.70f, 0.52f, 0.30f) : C(0.36f, 0.26f, 0.16f);   // hublots
                }

                if (x > 1112f && x < 1170f && y > deck + 9f && y < deck + 17f && Mathf.Repeat(x - 1112f, 10f) < 6f && Hash((int)(x / 10f), 3, 44) > 0.25f)
                    c = Color.Lerp(c, C(0.84f, 0.80f, 0.70f), 0.5f);   // le nom, à moitié effacé
            }
            else if (bridge)
            {
                c = Mathf.PerlinNoise(x * 0.06f, y * 0.06f) > 0.6f ? C(0.56f, 0.34f, 0.20f) : C(0.70f, 0.66f, 0.58f);   // peinture blanche rouillée
                if (y < deck - 40f) c = C(0.34f, 0.30f, 0.26f);
                else if (Mathf.Abs(y - (deck - 30f)) < 5f && Mathf.Repeat(x - 1000f, 14f) < 9f) c = C(0.07f, 0.10f, 0.11f);   // fenêtres vides
                if (x > 1082f) c = Darker(c, 0.7f);
            }
            else if (funnel) c = y < deck - 66f ? C(0.14f, 0.12f, 0.12f) : Mathf.Abs(y - (deck - 58f)) < 3f ? C(0.70f, 0.56f, 0.24f) : C(0.40f, 0.20f, 0.14f);
            else if (wire) c = C(0.22f, 0.20f, 0.18f);
            else c = mast && x < 862f + (DeckY(862f) - y) * 0.05f ? C(0.56f, 0.38f, 0.24f) : C(0.32f, 0.22f, 0.15f);

            if (wet)
            {
                float hh = Hash((int)x, (int)y, 45);
                if (hh > 0.985f) c = C(0.86f, 0.86f, 0.80f);                                                 // bernacles
                else if (hh > 0.95f && Hash((int)x / 3, (int)y / 3, 46) > 0.5f) c = C(0.34f, 0.46f, 0.26f);  // algues
                c = Color.Lerp(c, WaterAt(x, y), 0.20f + (y - Surface) / (WaterBottom - Surface) * 0.30f);
            }
            else c = Color.Lerp(c, Fog(y), 0.35f);

            color = c;
            return true;
        }

        // ---------- Squelette de baleine ----------

        private const float SkullX = 1440f, SpineEnd = 1760f;

        /// <summary>Crâne (rostre en coin, boîte crânienne arrondie), mâchoires, vertèbres posées sur le sable.</summary>
        private static bool Bone(float x, float y, out Color color)
        {
            color = default;
            float g = Ground(x);
            float shade = -1f;
            float t = (SkullX - x) / 104f;
            if (t > 0f && t < 1f)
            {
                float mid = g - 14f - t * 2f, half = Mathf.Lerp(14f, 3f, t);
                if (Mathf.Abs(y - mid) < half) shade = Mathf.Abs(y - mid) > half - 1.4f ? 0.55f : 1.12f - (y - mid + half) / (half * 2f) * 0.4f;       // rostre
                float jaw = g - 4f - Mathf.Sin(t * Mathf.PI) * 5f;
                if (Mathf.Abs(y - jaw) < 2.2f) shade = 0.92f;                                               // mâchoire
            }

            float cx = (x - SkullX - 8f) / 26f, cy = (y - (g - 20f)) / 20f;
            float r2 = cx * cx + cy * cy;
            if (r2 < 1f) shade = r2 > 0.86f ? 0.55f : 1.15f - cy * 0.3f - cx * 0.1f;                              // boîte crânienne
            if (cx * cx + cy * cy < 0.08f && cx < 0f) shade = 0.45f;                                        // orbite
            if (x > SkullX + 34f && x < SpineEnd)
            {
                float k = Mathf.Repeat(x - SkullX - 34f, 15f), s = Mathf.Lerp(10f, 5f, (x - SkullX) / (SpineEnd - SkullX));
                if (k > 1.5f && k < 14f && y > g - s * 2f && y < g) shade = k < 3f || k > 12.5f || y < g - s * 2f + 1.5f ? 0.55f : 1.12f - (y - g + s * 2f) / (s * 2f) * 0.4f;   // vertèbres
            }

            if (shade < 0f || y > g + 2f) return false;
            Color white = Hash((int)x / 3, (int)y / 3, 47) > 0.93f ? C(0.70f, 0.70f, 0.62f) : C(0.88f, 0.86f, 0.78f);
            color = Color.Lerp(Darker(white, shade), WaterAt(x, y), 0.32f);
            return true;
        }

        /// <summary>Les côtes : des arcs qui se dressent depuis la colonne et se recourbent vers la queue.</summary>
        private static void Ribs(Color[,] p)
        {
            for (int i = 0; i < 9; i++)
            {
                float rx = SkullX + 44f + i * 25f, g = Ground(rx), h = 84f * (1f - i * 0.075f);
                for (float t = 0f; t <= 1f; t += 0.004f)
                {
                    float x = rx + 36f * t * t - 6f * t, y = g - 8f - Mathf.Sin(t * 1.9f) / Mathf.Sin(1.9f) * h;
                    float w = Mathf.Lerp(2.6f, 1f, t);
                    for (float k = -w; k <= w; k += 0.5f)
                    {
                        Color bone = k < -w * 0.3f ? C(0.92f, 0.90f, 0.82f) : k < w * 0.4f ? C(0.80f, 0.78f, 0.70f) : C(0.60f, 0.60f, 0.54f);
                        Set(p, x + k, y, Color.Lerp(bone, WaterAt(x, y), 0.42f));
                    }
                }
            }
        }

        // ---------- Au-dessus de l'eau ----------

        private static Color Fog(float y) => Color.Lerp(C(0.86f, 0.86f, 0.82f), C(0.72f, 0.76f, 0.74f), Mathf.Clamp01((y - WaterTop) / (Surface - WaterTop)));

        private static Color Air(int x, int y)
        {
            float t = (y - WaterTop) / (Surface - WaterTop);
            Color c = Color.Lerp(Fog(y), C(0.90f, 0.88f, 0.82f), (Mathf.PerlinNoise(x * 0.012f, y * 0.08f) - 0.4f) * Step(1f - t, 4, x, y));

            // Les dunes du désert, roses et ocre, noyées de brume ; elles s'arrêtent avant le large.
            float fade = Smooth(1360f, 1180f, x);
            float dune = Surface - 8f - (26f * Mathf.Abs(Mathf.Sin(x * 0.0072f + 0.4f)) + 9f * Mathf.Sin(x * 0.023f)) * fade;
            if (y > dune && fade > 0.02f)
            {
                float slope = Mathf.Cos(x * 0.0072f + 0.4f) * Mathf.Sign(Mathf.Sin(x * 0.0072f + 0.4f));
                Color sand = Color.Lerp(C(0.72f, 0.54f, 0.46f), C(0.92f, 0.74f, 0.56f), 0.5f + slope * 0.5f);
                if (y < dune + 1.5f) sand = C(0.96f, 0.84f, 0.68f);
                c = Color.Lerp(c, sand, 0.6f * fade);
            }

            // La plage, toute proche, à gauche.
            float beach = Surface - 2f - 40f * Smooth(150f, 10f, x);
            if (y > beach) c = y < beach + 2f ? C(0.96f, 0.88f, 0.70f) : C(0.86f, 0.74f, 0.56f);

            // Une barre d'écume au loin, au large.
            if (x > 1300 && y > Surface - 4f && Mathf.Sin(x * 0.05f) > 0.2f) c = Color.Lerp(c, C(0.94f, 0.95f, 0.92f), 0.5f);

            // Des mouettes.
            foreach ((float gx, float gy) in new[] { (420f, 34f), (452f, 42f), (1410f, 28f), (1660f, 40f) })
            {
                float u = x - gx;
                if (Mathf.Abs(u) < 5f && Mathf.Abs(y - (gy + Mathf.Abs(u) * -0.6f + Mathf.Abs(u) * Mathf.Abs(u) * 0.12f)) < 0.8f) c = C(0.34f, 0.36f, 0.38f);
            }

            return c;
        }

        // ---------- Eau ----------

        private static readonly Color KelpTop = C(0.50f, 0.70f, 0.60f), KelpLow = C(0.15f, 0.32f, 0.29f);
        private static readonly Color WreckTop = C(0.44f, 0.62f, 0.62f), WreckLow = C(0.11f, 0.23f, 0.27f);
        private static readonly Color OpenTop = C(0.36f, 0.53f, 0.62f), OpenLow = C(0.05f, 0.10f, 0.18f);

        /// <summary>Couleur de l'eau, vers laquelle tirent les poissons éloignés.</summary>
        public static Color WaterTint(float x) => Color.Lerp(Color.Lerp(C(0.26f, 0.44f, 0.40f), C(0.22f, 0.38f, 0.42f), Smooth(560f, 760f, x)), C(0.14f, 0.26f, 0.36f), Smooth(1240f, 1400f, x));

        /// <summary>Lumière que le bassin jette sur le parquet.</summary>
        public static Color Light(float x) => Color.Lerp(Color.Lerp(C(0.50f, 0.78f, 0.62f), C(0.46f, 0.70f, 0.70f), Smooth(560f, 760f, x)), C(0.30f, 0.52f, 0.72f), Smooth(1240f, 1400f, x));

        private static Color WaterAt(float x, float y)
        {
            float t = Mathf.Clamp01((y - Surface) / (WaterBottom - Surface));
            Color kelp = Color.Lerp(KelpTop, KelpLow, t), wreck = Color.Lerp(WreckTop, WreckLow, t), open = Color.Lerp(OpenTop, OpenLow, Mathf.Pow(t, 0.8f));
            return Color.Lerp(Color.Lerp(kelp, wreck, Smooth(560f, 760f, x)), open, Smooth(1240f, 1400f, x));
        }

        private static Color Water(int x, int y)
        {
            float t = (y - Surface) / (WaterBottom - Surface);
            Color water = Color.Lerp(WaterAt(x, Surface), WaterAt(x, WaterBottom), Step(t, 16, x, y));

            // Au loin : kelp en ombres derrière la forêt, et la masse d'eau plus sombre du large.
            if (x < 760)
            {
                float lane = Mathf.Repeat(x + Mathf.Sin(y * 0.035f + x / 53) * 6f, 53f);
                if (lane < 4f && y > Surface + 6f) water = Color.Lerp(water, Darker(water, 0.7f), 0.45f);
            }

            // Plancton en suspension, l'eau froide n'est jamais claire.
            float h = Hash(x, y, 48);
            if (h > 0.992f) water = Color.Lerp(water, C(0.86f, 0.92f, 0.86f), 0.35f);

            // Rayons pâles, voilés par la brume.
            float band = Mathf.Repeat(x + y * 0.5f, 170f);
            if (band < 30f)
            {
                float strength = Mathf.Clamp01(Mathf.Min(band, 30f - band) / 8f) * (1f - t * 1.2f) * 0.16f;
                if (strength > Dither(x, y) * 0.2f) water = Color.Lerp(water, C(0.88f, 0.96f, 0.90f), strength);
            }

            return water;
        }

        private static Color Bed(int x, int y, float depth)
        {
            float rocks = Rocks(x), sandTop = Ground(x) + rocks;
            Color c;
            if (rocks > 1.5f && y < sandTop + 2f)
            {
                // Rochers gris aux algues roses, moules noires serrées.
                c = Color.Lerp(C(0.46f, 0.44f, 0.42f), C(0.26f, 0.26f, 0.27f), Step(depth / 30f, 6, x, y));
                if (Mathf.PerlinNoise(x * 0.09f, y * 0.09f) > 0.62f) c = Darker(c, 0.82f);
                if (depth < 3f) c = C(0.76f, 0.50f, 0.54f);
                else if (depth < 14f && Hash(x / 4, y / 3, 49) > 0.72f) c = Hash(x, y, 50) > 0.7f ? C(0.30f, 0.34f, 0.44f) : C(0.11f, 0.12f, 0.17f);
            }
            else
            {
                c = Color.Lerp(C(0.78f, 0.74f, 0.62f), C(0.52f, 0.50f, 0.44f), Step(depth / 26f, 6, x, y));
                if (Mathf.Sin(x * 0.09f + Mathf.Sin(y * 0.3f) * 2f) > 0.9f && depth < 10f) c = Darker(c, 0.9f);   // rides
                if (depth < 1.6f) c = Color.Lerp(c, Color.white, 0.25f);
            }

            float h = Hash(x, y, 51);
            c = h > 0.97f ? Darker(c, 0.8f) : h < 0.015f ? Darker(c, 1.2f) : c;
            if (y > Surface) c = Color.Lerp(c, WaterAt(x, y), 0.12f + Smooth(1240f, 1500f, x) * 0.25f);
            return c;
        }

        // ---------- Le tableau ----------

        public static Color[,] Skeleton()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                float wave = Surface + Mathf.Sin(x * 0.06f) * 1.2f + Mathf.Sin(x * 0.023f) * 1.4f;
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    bool wet = y > wave;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y, Light(x));
                    else if (y > Ground(x)) c = Bed(x, y, y - Ground(x));
                    else if (Hull(x, y, out Color hull)) c = hull;
                    else if (Bone(x, y, out Color bone)) c = bone;
                    else c = wet ? Water(x, y) : Air(x, y);

                    // La ligne d'eau, collée à la vitre, et l'écume contre la coque.
                    if (y >= WaterTop && y < WaterBottom && y <= Ground(x) + 1f)
                    {
                        float d = y - wave;
                        if (d > -1f && d <= 1.2f) c = Color.Lerp(c, C(0.96f, 0.98f, 0.96f), 0.80f);
                        else if (d > 1.2f && d < 4.5f) c = Color.Lerp(c, C(0.90f, 0.96f, 0.94f), 0.24f);
                        else if (d > -4f && d <= -1f && Hull(x, y, out _)) c = Color.Lerp(c, Color.white, 0.5f);
                    }

                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Plants(p);
            return Frame(p, Light);
        }

        private static void Set(Color[,] p, float x, float y, Color c)
        {
            int px = Mathf.RoundToInt(x), top = Mathf.RoundToInt(y);
            if (px >= 0 && px < Width && top >= WaterTop && top < WaterBottom) p[px, Height - 1 - top] = Opaque(c);
        }

        /// <summary>Kelp du Cap : une longue tige creuse jusqu'à la surface, une poire de flottaison, des lanières étalées.</summary>
        private static void Kelp(Color[,] p, float x, float lean, float haze)
        {
            float foot = Ground(x) + 2f, top = Surface + 4f;
            Color stem = C(0.52f, 0.42f, 0.18f), dark = C(0.32f, 0.26f, 0.12f), blade = C(0.58f, 0.50f, 0.20f);
            float At(float y) => x + lean * (1f - (y - top) / (foot - top)) * 0f + lean * (foot - y) / (foot - top) + Mathf.Sin(y * 0.045f + x) * 3f;
            for (float y = top; y < foot; y += 0.5f)
            {
                float w = Mathf.Lerp(1.5f, 2.6f, (y - top) / (foot - top));
                for (float k = -w; k <= w; k++) Set(p, At(y) + k, y, Color.Lerp(k < 0f ? stem : dark, WaterAt(x, y), haze));
            }

            // Crampon sur le rocher, poire en haut, lanières le long de la surface.
            for (int k = -5; k <= 5; k++) for (int j = 0; j < 4; j++) if (Mathf.Abs(k) < 6 - j) Set(p, x + k + lean, foot - j, Color.Lerp(dark, WaterAt(x, foot), haze));
            float bx = At(top);
            for (int k = -4; k <= 4; k++) for (int j = -3; j <= 3; j++) if (k * k / 16f + j * j / 9f < 1f) Set(p, bx + k, top + j, Color.Lerp(k + j < 0 ? C(0.70f, 0.60f, 0.28f) : stem, WaterAt(x, top), haze));
            for (int s = -3; s <= 3; s++)
            {
                if (s == 0) continue;
                float len = 30f + Hash((int)x, s, 52) * 26f;
                for (float u = 0f; u < len; u += 0.5f)
                {
                    float fx = bx + Mathf.Sign(s) * (4f + u), fy = top + 2f + Mathf.Abs(s) * 2.2f + Mathf.Sin(u * 0.2f + s + x) * 2f + u * 0.06f * Mathf.Abs(s);
                    float w = 2.2f * Mathf.Sin(Mathf.Min(1f, u / len + 0.1f) * Mathf.PI);
                    for (float k = -w; k <= w; k++) Set(p, fx, fy + k, Color.Lerp(k < 0f ? blade : C(0.42f, 0.36f, 0.14f), WaterAt(fx, fy), haze));
                }
            }
        }

        private static void Urchin(Color[,] p, float x)
        {
            float cy = Ground(x) - 3f;
            for (int a = 0; a < 16; a++)
            {
                float ang = a / 16f * Mathf.PI;
                for (float r = 0f; r < 7f; r += 0.5f) Set(p, x + Mathf.Cos(ang) * r, cy - Mathf.Sin(ang) * r, r < 3.5f ? C(0.46f, 0.26f, 0.44f) : C(0.66f, 0.40f, 0.62f));
            }
        }

        private static void Anemone(Color[,] p, float x, Color col)
        {
            float foot = Ground(x) + 1f;
            for (int k = -4; k <= 4; k++) for (int j = 0; j < 5; j++) Set(p, x + k, foot - j, Darker(col, 0.8f));
            for (int a = -4; a <= 4; a++) for (float r = 0f; r < 6f; r++) Set(p, x + a * 1.3f + Mathf.Sin(r + a) * 0.6f, foot - 5f - r * (1f - Mathf.Abs(a) * 0.08f), r > 4f ? Darker(col, 1.3f) : col);
        }

        private static void Plants(Color[,] p)
        {
            // Au loin, quelques kelps voilés ; devant, la forêt.
            foreach ((float x, float lean) in new[] { (236f, -8f), (402f, 10f), (560f, -6f), (700f, 6f) }) Kelp(p, x, lean, 0.45f);
            foreach ((float x, float lean) in new[] { (176f, 14f), (300f, -10f), (352f, 8f), (470f, 16f), (516f, -12f), (624f, 8f) }) Kelp(p, x, lean, 0.12f);
            foreach (float x in new[] { 190f, 214f, 318f, 444f, 461f, 590f }) Urchin(p, x);
            foreach ((float x, Color c) in new[] { (262f, C(0.86f, 0.36f, 0.40f)), (380f, C(0.94f, 0.66f, 0.36f)), (540f, C(0.86f, 0.36f, 0.40f)), (1262f, C(0.90f, 0.86f, 0.78f)) }) Anemone(p, x, c);
            Ribs(p);
        }
    }
}
