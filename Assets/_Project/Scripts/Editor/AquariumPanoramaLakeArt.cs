using UnityEngine;
using static FishAndChill.Editor.AquariumPanoramaArt;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Étage du lac d'Annecy en grande vitre : on part du torrent qui se jette dans le lac (galets ronds, eau très claire),
    /// on traverse la roselière (tiges de roseaux et de nénuphars, souche, moules d'eau douce, pieux d'un village sur
    /// pilotis), on passe le tombant d'eau bleue où pousse un pré de characées, et on finit au Boubioz, le gouffre
    /// sous-marin du lac, avec une vieille barque coulée sur son bord. On ne voit que l'eau. 32 px par case.
    /// </summary>
    public static class AquariumPanoramaLakeArt
    {
        private const float Surface = 76f;

        /// <summary>Hauteur de nage la plus haute, en cases au-dessus du bas de l'eau.</summary>
        public const float SurfaceHeight = (WaterBottom - Surface) / PixelsPerUnit;

        private const float TorrentEnd = 400f, ReedEnd = 1000f, SlopeEnd = 1440f, HoleX = 1700f;

        // ---------- Relief ----------

        private static float Ground(float x)
        {
            if (x < TorrentEnd) return 254f + Mathf.Sin(x * 0.05f) * 3f + 12f * Smooth(250f, 400f, x);
            if (x < ReedEnd) return 266f + Mathf.Sin(x * 0.03f) * 2f;
            if (x < SlopeEnd) return Mathf.Lerp(266f, 280f, Smooth(ReedEnd, SlopeEnd, x)) + Mathf.Sin(x * 0.07f) * 2f;
            float d = Mathf.Abs(x - HoleX) / 190f;                                        // le Boubioz : un entonnoir entre deux bourrelets de vase
            float rim = Mathf.Lerp(280f, 244f, Smooth(SlopeEnd, 1520f, x)) + Mathf.Sin(x * 0.05f) * 2f;
            return d < 1f ? Mathf.Lerp(rim, 320f, Mathf.Pow(1f - d, 0.9f)) : rim;
        }

        /// <summary>Hauteur du fond à cette distance du bord gauche, en cases au-dessus du bas de l'eau.</summary>
        public static float GroundHeight(float cells)
        {
            float x = cells * PixelsPerUnit;
            return Mathf.Max(0.7f, (WaterBottom - Mathf.Min(Ground(x), Boat(x))) / PixelsPerUnit);   // au-dessus de la bouche du gouffre, pas dedans
        }

        // ---------- Eau ----------

        public static Color WaterTint(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.30f, 0.62f, 0.62f), C(0.30f, 0.50f, 0.36f), Smooth(340f, 480f, x)),
            C(0.16f, 0.50f, 0.62f), Smooth(940f, 1080f, x)), C(0.06f, 0.18f, 0.30f), Smooth(1400f, 1560f, x));

        public static Color Light(float x) => Color.Lerp(Color.Lerp(Color.Lerp(C(0.56f, 0.90f, 0.88f), C(0.60f, 0.80f, 0.52f), Smooth(340f, 480f, x)),
            C(0.40f, 0.78f, 0.90f), Smooth(940f, 1080f, x)), C(0.28f, 0.42f, 0.66f), Smooth(1400f, 1560f, x));

        private static Color WaterAt(float x, float y)
        {
            float t = Mathf.Clamp01((y - Surface) / (WaterBottom - Surface));
            Color torrent = Color.Lerp(C(0.66f, 0.94f, 0.90f), C(0.30f, 0.62f, 0.62f), t);
            Color reeds = Color.Lerp(C(0.62f, 0.80f, 0.56f), C(0.24f, 0.40f, 0.28f), t);
            Color slope = Color.Lerp(C(0.46f, 0.82f, 0.90f), C(0.10f, 0.40f, 0.54f), t);
            Color hole = Color.Lerp(C(0.16f, 0.40f, 0.56f), C(0.02f, 0.06f, 0.14f), Mathf.Pow(t, 0.8f));
            Color c = Color.Lerp(torrent, reeds, Smooth(340f, 480f, x));
            c = Color.Lerp(c, slope, Smooth(940f, 1080f, x));
            return Color.Lerp(c, hole, Smooth(1400f, 1560f, x));
        }

        private static Color Water(int x, int y)
        {
            float t = (y - Surface) / (WaterBottom - Surface);
            Color c = Color.Lerp(WaterAt(x, Surface), WaterAt(x, WaterBottom), Step(t, 16, x, y));
            if (y < Surface + 3f) c = Color.Lerp(c, C(0.92f, 1f, 0.96f), (Surface + 3f - y) / 4f);
            if (x < TorrentEnd && Mathf.Sin(x * 0.09f - y * 0.02f + Mathf.Sin(y * 0.05f) * 2f) > 0.995f && Hash(x / 6, y / 6, 80) > 0.4f) c = Color.Lerp(c, Color.white, 0.08f);   // courant
            float mouth = Mathf.Abs(x - HoleX);
            if (mouth < 90f && y > 250f) c = Color.Lerp(c, C(0.01f, 0.02f, 0.05f), Mathf.Clamp01((y - 250f) / 34f) * (1f - mouth / 90f) * 1.4f);   // la bouche du gouffre
            if (x < TorrentEnd) { }
            else if (Hash(x, y, 81) > 0.993f) c = Color.Lerp(c, Color.white, 0.3f);
            return c;
        }

        // ---------- Fonds ----------

        private static Color Pebbles(int x, int y, float depth)
        {
            // Galets ronds : cellules de Voronoï grossières.
            float best = 99f; int id = 0;
            int cx = Mathf.FloorToInt(x / 9f), cy = Mathf.FloorToInt(y / 7f);
            for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                float px = (cx + i + Hash(cx + i, cy + j, 82)) * 9f, py = (cy + j + Hash(cx + i, cy + j, 83)) * 7f;
                float d = new Vector2((x - px) / 1.2f, y - py).magnitude;
                if (d < best) { best = d; id = (cx + i) * 31 + (cy + j); }
            }

            float k = Hash(id, 0, 84);
            Color c = k < 0.3f ? C(0.80f, 0.76f, 0.66f) : k < 0.6f ? C(0.62f, 0.60f, 0.58f) : k < 0.85f ? C(0.70f, 0.58f, 0.46f) : C(0.46f, 0.48f, 0.50f);
            c = Darker(c, best > 4.2f ? 0.6f : Mathf.Lerp(1.12f, 0.88f, best / 4.2f));
            return Color.Lerp(c, WaterAt(x, y), 0.14f + depth / 120f);
        }

        private static Color Silt(int x, int y, float depth)
        {
            Color c = Color.Lerp(C(0.62f, 0.56f, 0.40f), C(0.36f, 0.32f, 0.24f), Step(depth / 20f, 6, x, y));
            if (Hash(x / 2, y / 2, 85) > 0.92f) c = Darker(c, 0.85f);
            if (depth < 3f && x > 1050f && x < 1400f && Hash(x / 3, 0, 86) > 0.55f) c = C(0.40f, 0.62f, 0.36f);   // pré de characées
            return Color.Lerp(c, WaterAt(x, y), 0.15f + Smooth(1420f, 1600f, x) * 0.5f);
        }

        // ---------- La barque coulée ----------

        private const float BoatLeft = 1468f, BoatRight = 1592f;

        private static float Boat(float x)
        {
            if (x < BoatLeft || x > BoatRight) return 999f;
            float t = (x - BoatLeft) / (BoatRight - BoatLeft);
            return Ground(x) - 8f - (1f - t) * 10f - 14f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(t * 2f - 1f, 2f)));
        }

        private static bool BoatAt(int x, int y, out Color c)
        {
            c = default;
            if (x < BoatLeft || x > BoatRight) return false;
            float t = (x - BoatLeft) / (BoatRight - BoatLeft);
            float gunwale = Boat(x), keel = Ground(x) + 2f - (1f - t) * 4f;
            if (y < gunwale || y > keel) return false;
            float inner = gunwale + 4f;
            bool hull = y > keel - 3f - 9f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(t * 2f - 1f, 2f))) || y < inner || t < 0.05f || t > 0.95f;
            bool thwart = Mathf.Abs(t - 0.5f) < 0.03f && y < inner + 8f;
            Color wood = (y - (int)gunwale) % 5 == 0 ? C(0.40f, 0.26f, 0.14f) : C(0.66f, 0.46f, 0.26f);
            if (!hull && !thwart) wood = C(0.20f, 0.16f, 0.12f);                         // l'intérieur, plein de vase
            if (Mathf.PerlinNoise(x * 0.1f, y * 0.1f) > 0.64f) wood = Color.Lerp(wood, C(0.36f, 0.50f, 0.30f), 0.6f);   // algues
            c = Color.Lerp(wood, WaterAt(x, y), 0.18f);
            return true;
        }

        // ---------- Le tableau ----------

        public static Color[,] Lake()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                float ground = Ground(x);
                for (int y = 0; y < Height; y++)
                {
                    Color c;
                    if (y < WaterTop || y >= WaterBottom) c = Room(x, y, Light(x));
                    else if (y < Surface - 1f) c = Water(x, (int)Surface);
                    else if (BoatAt(x, y, out Color boat)) c = boat;
                    else if (y > ground) c = x < TorrentEnd - 20f + Hash(x / 3, y / 3, 87) * 40f ? Pebbles(x, y, y - ground) : Silt(x, y, y - ground);
                    else c = Water(x, y);
                    p[x, Height - 1 - y] = Opaque(c);
                }
            }

            Reeds(p);
            Piles(p);
            Torrent(p);
            Chara(p);
            Deep(p);
            return Frame(p, Light);
        }

        private static void Set(Color[,] p, float x, float y, Color c)
        {
            int px = Mathf.RoundToInt(x), top = Mathf.RoundToInt(y);
            if (px >= 0 && px < Width && top >= Surface - 1 && top < WaterBottom) p[px, Height - 1 - top] = Opaque(c);
        }

        private static void Stem(Color[,] p, float x, float top, float foot, float w, Color c, float sway, int seed)
        {
            for (float y = top; y <= foot; y += 0.5f)
            {
                float u = (foot - y) / Mathf.Max(1f, foot - top), dx = Mathf.Sin(u * 2.4f + seed) * sway * u;
                for (float k = 0f; k < w; k += 0.5f)
                    Set(p, x + dx + k, y, Color.Lerp(k < w * 0.4f ? Darker(c, 1.15f) : Darker(c, 0.85f), WaterAt(x, y), 0.12f + (y - Surface) / 900f));
            }
        }

        /// <summary>Roselière : tiges de roseaux jusqu'à la surface, tiges de nénuphars et leurs feuilles vues de dessous,
        /// une souche couchée, des anodontes à demi enfouies.</summary>
        private static void Reeds(Color[,] p)
        {
            for (int i = 0; i < 34; i++)
            {
                float x = 420f + i * 11f + Hash(i, 0, 88) * 9f;
                if (x > 760f) x += 40f;                                                 // une trouée au milieu
                if (x > 900f) break;
                Stem(p, x, Surface - 1f, Ground(x) + 2f, 2.5f, Hash(i, 1, 88) > 0.5f ? C(0.50f, 0.56f, 0.30f) : C(0.40f, 0.46f, 0.26f), 2f, i);
            }

            foreach (float x in new[] { 560f, 640f, 700f })
            {
                Stem(p, x, Surface + 4f, Ground(x) + 2f, 1.5f, C(0.46f, 0.62f, 0.34f), 16f, (int)x);
                for (float dx = -18f; dx <= 18f; dx++)                                    // la feuille vue de dessous
                for (float dy = 0f; dy < 4f; dy++)
                    if (dx * dx / 324f + dy * dy / 16f < 1f) Set(p, x + dx, Surface + dy, dy < 1.5f ? C(0.36f, 0.50f, 0.22f) : C(0.26f, 0.38f, 0.18f));
            }

            // Souche couchée, racines en l'air, cachette du brochet.
            for (float x = 600f; x < 720f; x++)
            {
                float top = Ground(x) - 16f + (x - 600f) * 0.05f;
                for (float y = top; y < Ground(x) + 2f; y++)
                {
                    float v = (y - top) / 18f;
                    Color bark = Color.Lerp(C(0.46f, 0.36f, 0.24f), C(0.20f, 0.14f, 0.10f), v);
                    if (Mathf.Sin(x * 0.5f + y * 0.1f) > 0.8f) bark = Darker(bark, 0.75f);
                    Set(p, x, y, Color.Lerp(bark, WaterAt(x, y), 0.15f));
                }
            }

            for (int r = 0; r < 5; r++)
            {
                float a = -0.4f - r * 0.5f;
                for (float u = 0f; u < 30f; u++)
                    for (float k = 0f; k < 3f - u / 15f; k += 0.5f)
                        Set(p, 600f + Mathf.Cos(a) * u * 0.9f + k, Ground(600f) - 8f + Mathf.Sin(a) * u, Color.Lerp(C(0.34f, 0.26f, 0.18f), WaterAt(600f, 220f), 0.2f));
            }

            foreach (float x in new[] { 470f, 760f, 790f, 870f })                      // anodontes
            {
                for (float dx = -6f; dx <= 6f; dx++)
                for (float dy = -4f; dy <= 0f; dy++)
                    if (dx * dx / 36f + dy * dy / 16f < 1f)
                        Set(p, x + dx, Ground(x) + 1f + dy, dy < -2.5f ? C(0.50f, 0.44f, 0.28f) : (int)(dx + 6f) % 3 == 0 ? C(0.24f, 0.22f, 0.14f) : C(0.36f, 0.34f, 0.22f));
            }
        }

        /// <summary>Pieux du village sur pilotis, rongés et couverts de moules zébrées, qui sortent de la vase.</summary>
        private static void Piles(Color[,] p)
        {
            for (int i = 0; i < 6; i++)
            {
                float x = 920f + i * 26f + Hash(i, 0, 89) * 10f, top = 150f + Hash(i, 1, 89) * 70f, foot = Ground(x) + 2f;
                for (float y = top; y < foot; y++)
                for (float k = 0f; k < 7f; k++)
                {
                    float edge = y < top + 4f ? Mathf.Abs(k - 3.5f) - (y - top) : 0f;   // tête rongée en pointe
                    if (edge > 0f) continue;
                    Color wood = k < 2f ? C(0.48f, 0.38f, 0.26f) : k > 5f ? C(0.20f, 0.16f, 0.12f) : C(0.34f, 0.26f, 0.18f);
                    if (Hash((int)(x + k) / 2, (int)y / 2, 90) > 0.8f && y > top + 20f) wood = Hash((int)(x + k), (int)y, 91) > 0.5f ? C(0.70f, 0.64f, 0.50f) : C(0.18f, 0.16f, 0.12f);
                    Set(p, x + k, y, Color.Lerp(wood, WaterAt(x, y), 0.18f + (y - Surface) / 800f));
                }
            }
        }

        /// <summary>Le torrent : gros blocs arrondis et fontinales qui flottent dans le courant.</summary>
        private static void Torrent(Color[,] p)
        {
            foreach ((float bx, float r) in new[] { (60f, 30f), (190f, 22f), (300f, 34f) })
            {
                float foot = Ground(bx) + 4f;
                for (float dx = -r * 1.3f; dx <= r * 1.3f; dx++)
                for (float dy = -r; dy <= 0f; dy++)
                {
                    float q = dx * dx / (r * r * 1.69f) + dy * dy / (r * r);
                    if (q >= 1f) continue;
                    float shade = 0.55f + (-dy / r) * 0.35f - dx / r * 0.2f - Mathf.Sqrt(q) * 0.3f;
                    Color c = Color.Lerp(C(0.30f, 0.32f, 0.34f), C(0.72f, 0.72f, 0.68f), Step(shade, 5, (int)dx, (int)dy));
                    if (dy < -r * 0.55f && Mathf.PerlinNoise((bx + dx) * 0.2f, dy * 0.2f) > 0.5f) c = C(0.36f, 0.54f, 0.26f);   // mousse
                    Set(p, bx + dx, foot + dy, Color.Lerp(c, WaterAt(bx, foot + dy), 0.12f));
                }
            }

            for (int i = 0; i < 7; i++)                                               // fontinales couchées par le courant
            {
                float x = 30f + i * 50f + Hash(i, 0, 92) * 20f, foot = Ground(x) - 2f;
                for (float u = 0f; u < 26f; u++)
                    Set(p, x + u * 0.9f, foot - u * 0.35f - Mathf.Sin(u * 0.4f + i) * 2f, Color.Lerp(C(0.22f, 0.42f, 0.24f), WaterAt(x, foot), 0.15f));
            }
        }

        /// <summary>Pré de characées sur le tombant : petites touffes aux verticilles réguliers.</summary>
        private static void Chara(Color[,] p)
        {
            for (int i = 0; i < 30; i++)
            {
                float x = 1030f + i * 13f + Hash(i, 0, 94) * 8f, h = 10f + Hash(i, 1, 94) * 14f, foot = Ground(x) + 1f;
                Color c = Hash(i, 2, 94) > 0.5f ? C(0.42f, 0.64f, 0.36f) : C(0.32f, 0.52f, 0.30f);
                for (float u = 0f; u < h; u++)
                {
                    Set(p, x, foot - u, Color.Lerp(c, WaterAt(x, foot), 0.15f));
                    if ((int)u % 4 == 3) for (int k = 1; k <= 3; k++) { Set(p, x - k, foot - u + k * 0.4f, Color.Lerp(Darker(c, 0.85f), WaterAt(x, foot), 0.15f)); Set(p, x + k, foot - u + k * 0.4f, Color.Lerp(Darker(c, 1.1f), WaterAt(x, foot), 0.15f)); }
                }
            }
        }

        /// <summary>Le Boubioz : bord de vase, quelques blocs, et la bouche noire du gouffre qui souffle des grains de sable.</summary>
        private static void Deep(Color[,] p)
        {
            for (int i = 0; i < 40; i++)
            {
                float x = HoleX + (Hash(i, 0, 93) - 0.5f) * 120f, y = 200f + Hash(i, 1, 93) * 86f;
                Set(p, x, y, Color.Lerp(C(0.70f, 0.70f, 0.60f), WaterAt(x, y), 0.5f));
            }

            foreach ((float bx, float r) in new[] { (1860f, 20f), (1900f, 12f), (1620f, 10f) })
            {
                float foot = Ground(bx) + 3f;
                for (float dx = -r; dx <= r; dx++)
                for (float dy = -r * 0.8f; dy <= 0f; dy++)
                    if (dx * dx / (r * r) + dy * dy / (r * r * 0.64f) < 1f)
                        Set(p, bx + dx, foot + dy, Color.Lerp(dy < -r * 0.5f ? C(0.36f, 0.38f, 0.42f) : C(0.20f, 0.22f, 0.26f), WaterAt(bx, foot), 0.45f));
            }
        }
    }
}
