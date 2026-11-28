using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Poissons ajoutés ensuite dont la silhouette sort de l'ordinaire (rostre, scie, queue en fouet, épines, bosse,
    /// crête), dessinés à la main en volume, de profil tête à droite, d'après les vraies espèces. Dessins originaux.
    /// </summary>
    public static class NewFishArt
    {
        private static Color C(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);

        private static float Hash(int x, int y, int seed = 0)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2246822519);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xffff) / 65535f;
        }

        private static Func<float, float, bool> Taper(Vector2 a, Vector2 b, float r0, float r1)
        {
            Vector2 ab = b - a;
            float len2 = Mathf.Max(0.0001f, ab.sqrMagnitude);
            return (x, y) =>
            {
                var p = new Vector2(x, y);
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
                return (p - (a + ab * t)).magnitude <= Mathf.Lerp(r0, r1, t);
            };
        }

        private static Func<float, float, bool> Path(Vector2[] points, float r0, float r1)
        {
            var parts = new Func<float, float, bool>[points.Length - 1];
            for (int i = 0; i < parts.Length; i++)
            {
                float t0 = i / (float)parts.Length, t1 = (i + 1) / (float)parts.Length;
                parts[i] = Taper(points[i], points[i + 1], Mathf.Lerp(r0, r1, t0), Mathf.Lerp(r0, r1, t1));
            }

            return Union(parts);
        }

        /// <summary>Corps de poisson de profil : de <paramref name="x0"/> (queue) à <paramref name="x1"/> (tête), demi-hauteur maximale à <paramref name="peak"/> (0..1).</summary>
        private static Func<float, float, bool> Body(float x0, float x1, float cy, float half, float peak, float tail = 0.18f, float nose = 0.25f)
        {
            return (x, y) =>
            {
                if (x < x0 || x > x1) return false;
                float t = (x - x0) / (x1 - x0);
                float s = t < peak ? Mathf.Lerp(tail, 1f, Mathf.Sin(t / peak * Mathf.PI * 0.5f)) : Mathf.Lerp(nose, 1f, Mathf.Cos((t - peak) / (1f - peak) * Mathf.PI * 0.5f));
                return Mathf.Abs(y - cy) < half * s;
            };
        }

        /// <summary>Dos sombre, ventre clair : dégradé selon la hauteur dans le corps.</summary>
        private static Color Countershade(float y, float top, float bottom, Color back, Color belly)
            => Color.Lerp(back, belly, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(top, bottom, y)));

        /// <summary>
        /// Canevas en volume dessiné dans un repère de <c>width</c>×<c>height</c> mais rendu à l'échelle <c>scale</c> : les
        /// grands poissons gardent la même grosseur de pixel que les autres (80 à 130 px de large). Le volume, les ombres
        /// et le contour sont calculés à la taille finale (pas de réduction d'image).
        /// </summary>
        private sealed class ScaledCanvas
        {
            private readonly VolumeCanvas _inner;
            private readonly float _scale;

            public ScaledCanvas(int width, int height, float scale)
            {
                _scale = scale;
                _inner = new VolumeCanvas(Mathf.Max(1, Mathf.RoundToInt(width * scale)), Mathf.Max(1, Mathf.RoundToInt(height * scale)));
            }

            public void Piece(Func<float, float, bool> inside, Color baseColor, float bulge, Func<int, int, Color, Color> texture = null,
                float castShadow = 0.8f, float minLight = 0.42f)
            {
                float s = _scale;
                Func<int, int, Color, Color> scaled = texture == null ? null : (x, y, c) => texture(Mathf.RoundToInt(x / s), Mathf.RoundToInt(y / s), c);
                _inner.Piece((x, y) => inside((x + 0.5f) / s - 0.5f, (y + 0.5f) / s - 0.5f), baseColor, Mathf.Max(1f, bulge * s), scaled, castShadow, minLight);
            }

            public void Dot(int x, int y, Color color) => _inner.Dot(Mathf.RoundToInt(x * _scale), Mathf.RoundToInt(y * _scale), color);

            public Color[,] Finish(Color outline, float ink = 0.55f) => _inner.Finish(outline, ink);
        }

        public static bool TryGet(string id, out Color[,] pixels)
        {
            pixels = Draw(id);
            return pixels != null;
        }

        private static Color[,] Draw(string id)
        {
            switch (id)
            {
                case "makaira-nigricans": return Marlin();
                case "fistularia-commersonii": return Cornetfish();
                case "eucrossorhinus-dasypogon": return Wobbegong();
                case "pristis-zijsron": return Sawfish();
                case "psychrolutes-marcidus": return Blobfish();
                case "glaucostegus-typus": return GuitarRay();
                case "alopias-pelagicus": return Thresher();
                case "diodon-holocanthus": return Porcupine();
                case "carassius-auratus-ranchu": return Ranchu();
                case "regalecus-glesne": return Oarfish();
                case "poecilia-reticulata": return Guppy();
                case "cyprinus-rubrofuscus": return Koi();
                default: return null;
            }
        }

        /// <summary>Marlin bleu : torpille bleu nuit au ventre argenté, haute dorsale pointue, long rostre en épée, queue en croissant, bandes bleu pâle.</summary>
        private static Color[,] Marlin()
        {
            var v = new ScaledCanvas(176, 72, 0.68f);
            Color back = C(30, 58, 120), belly = C(214, 222, 230), fin = C(34, 50, 96);
            v.Piece(Union(Taper(new Vector2(30f, 38f), new Vector2(10f, 14f), 3f, 1.5f), Taper(new Vector2(30f, 38f), new Vector2(12f, 64f), 3f, 1.5f)), fin, 3f);   // queue en croissant
            v.Piece((x, y) => x > 70 && x < 112 && y > 8 && y < 30 && y > 30f - (x < 84 ? (x - 70) * 1.6f : 22f - (x - 84) * 0.75f), fin, 3f,
                (x, y, c) => x % 4 == 0 ? Darker(c, 0.8f) : c);   // dorsale
            v.Piece(Body(28f, 146f, 38f, 15f, 0.55f, 0.12f, 0.45f), back, 11f, (x, y, c) =>
            {
                Color s = Countershade(y, 26f, 50f, back, belly);
                return x % 9 == 0 && y < 42 ? Color.Lerp(s, C(120, 180, 230), 0.6f) : s;   // bandes bleu pâle
            });
            v.Piece(Taper(new Vector2(144f, 37f), new Vector2(174f, 36f), 2.6f, 0.8f), C(40, 60, 100), 2f);   // le rostre
            v.Piece(Taper(new Vector2(118f, 44f), new Vector2(104f, 56f), 2.5f, 1f), fin, 2f);
            v.Piece(Ellipse(136f, 35f, 2.4f, 2.4f), C(16, 16, 20), 1f);
            return v.Finish(C(10, 20, 44), 0.5f);
        }

        /// <summary>Poisson-flûte : corps très long et fin vert olive taché de bleu, museau en tube, deux nageoires à l'arrière et un long filament de queue.</summary>
        private static Color[,] Cornetfish()
        {
            var v = new ScaledCanvas(176, 36, 0.68f);
            Color body = C(122, 150, 130), spot = C(90, 150, 210);
            v.Piece(Path(new[] { new Vector2(2f, 18f), new Vector2(16f, 18f), new Vector2(26f, 18f) }, 0.6f, 0.9f), C(150, 160, 140), 1f);   // le filament
            v.Piece(Union(Taper(new Vector2(30f, 18f), new Vector2(22f, 12f), 2.5f, 1f), Taper(new Vector2(30f, 18f), new Vector2(22f, 24f), 2.5f, 1f)), C(150, 140, 110), 2f);
            v.Piece(Body(28f, 128f, 18f, 5f, 0.6f, 0.4f, 0.55f), body, 4f, (x, y, c) =>
                Hash(x / 3, y / 2, 4) > 0.82f && y < 19 ? spot : Countershade(y, 13f, 23f, body, C(220, 220, 200)));
            v.Piece(Taper(new Vector2(126f, 18f), new Vector2(172f, 17f), 3f, 2f), body, 3f, (x, y, c) => Countershade(y, 15f, 21f, body, C(220, 220, 200)));
            v.Piece(Ellipse(132f, 16f, 2f, 2f), C(20, 20, 20), 1f);
            return v.Finish(C(30, 44, 36), 0.5f);
        }

        /// <summary>Requin-tapis barbu : bas et large, marbré de brun et d'ocre en réseau, frange de barbillons sous la tête, dorsales en arrière.</summary>
        private static Color[,] Wobbegong()
        {
            var v = new ScaledCanvas(156, 60, 0.7f);
            Color brown = C(122, 100, 62), light = C(206, 184, 120), dark = C(74, 58, 36);
            // Corps aplati : tête large et ronde à droite qui s'amincit en longue queue basse, dorsales loin en arrière.
            Func<float, float> top = x => 30f - (x > 70f ? Mathf.Sin(Mathf.Clamp01((x - 70f) / 60f) * Mathf.PI * 0.5f) * 8f : (x - 10f) / 60f * 4f);
            Func<float, float> bottom = x => 38f + (x > 60f ? Mathf.Sin(Mathf.Clamp01((x - 60f) / 70f) * Mathf.PI * 0.5f) * 6f : 0f);
            foreach (float fx in new[] { 40f, 58f })
            {
                v.Piece((x, y) => x > fx - 7 && x < fx + 7 && y > 18 && y < 30 && y > 30f - (x - (fx - 7)) * 1.3f, brown, 3f);
            }

            v.Piece((x, y) =>
            {
                if (x < 6f || x > 150f) return false;
                float nose = x > 136f ? Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((x - 136f) / 14f, 2f))) : 1f;   // museau arrondi
                float taper = x < 34f ? Mathf.Lerp(0.18f, 1f, Mathf.Sqrt((x - 6f) / 28f)) : 1f;   // la queue s'affine en pointe
                float c = (top(x) + bottom(x)) * 0.5f, h = (bottom(x) - top(x)) * 0.5f * nose * taper;
                return Mathf.Abs(y - c) < h;
            }, brown, 7f, (x, y, c) =>
            {
                // Marbrures en taches rondes claires cerclées de sombre, comme un tapis.
                float n = Mathf.PerlinNoise(x * 0.11f, y * 0.16f);
                return n > 0.62f ? light : n > 0.56f ? dark : Hash(x / 2, y / 2, 11) > 0.93f ? light : c;
            });
            v.Piece(Taper(new Vector2(104f, 44f), new Vector2(92f, 54f), 5f, 2f), brown, 3f);   // pectorale
            // La frange de barbillons ramifiés tout autour de la bouche.
            for (int i = 0; i < 12; i++)
            {
                float a = -0.3f + i * 0.2f;
                var root = new Vector2(140f + Mathf.Cos(a) * 9f, 40f + Mathf.Sin(a) * 6f);
                var tip = root + new Vector2(Mathf.Cos(a) * 5f, 3f + Hash(i, 3, 5) * 5f);
                v.Piece(Path(new[] { root, Vector2.Lerp(root, tip, 0.5f) + new Vector2(1f, 0f), tip }, 1.5f, 0.6f), C(160, 134, 86), 1.5f);
            }

            v.Piece(Ellipse(134f, 31f, 2f, 1.6f), C(20, 18, 14), 1f);
            return v.Finish(C(40, 30, 18), 0.5f);
        }

        /// <summary>Guppy mâle : petit corps gris vert, grande queue en éventail orange et bleue, dorsale colorée.</summary>
        private static Color[,] Guppy()
        {
            var v = new ScaledCanvas(80, 52, 1f);
            Color body = C(150, 160, 130), orange = C(240, 120, 40), blue = C(60, 130, 220);
            v.Piece((x, y) =>
            {
                float dx = 36f - x, dy = y - 26f;
                if (dx < 0f) return false;
                return dx * dx + dy * dy < 30f * 30f && Mathf.Abs(Mathf.Atan2(dy, dx)) < 0.62f + 0.05f * Mathf.Sin(dy * 0.8f);   // l'éventail arrondi, bord ondulé
            }, orange, 4f, (x, y, c) =>
            {
                float a = Mathf.Atan2(y - 26f, 34f - x);
                if (Mathf.Abs(Mathf.Sin(a * 9f)) < 0.12f) return Darker(c, 0.82f);   // les rayons
                return Mathf.PerlinNoise(x * 0.15f, y * 0.15f) > 0.58f ? blue : x < 10 ? C(250, 170, 60) : c;
            }, 0.6f);
            v.Piece((x, y) => x > 44 && x < 58 && y > 12 && y < 22 && y > 22f - (x - 44) * 0.9f, blue, 2f);   // dorsale
            v.Piece(Body(32f, 72f, 26f, 7f, 0.4f, 0.55f, 0.5f), body, 5f, (x, y, c) =>
                y > 28 ? Color.Lerp(c, C(232, 228, 210), 0.6f) : Mathf.PerlinNoise(x * 0.3f, y * 0.3f) > 0.66f ? orange : c);
            v.Piece(Ellipse(66f, 24f, 1.8f, 1.8f), C(20, 20, 20), 1f);
            return v.Finish(C(50, 56, 40), 0.5f);
        }

        /// <summary>Carpe koï : corps de carpe haut et arrondi, blanc nacré aux grandes taches rouges irrégulières, barbillons, nageoires blanches.</summary>
        private static Color[,] Koi()
        {
            var v = new ScaledCanvas(150, 64, 0.66f);
            Color white = C(244, 240, 232), red = C(222, 58, 34);
            v.Piece(Union(Taper(new Vector2(34f, 31f), new Vector2(12f, 16f), 4f, 7f), Taper(new Vector2(34f, 37f), new Vector2(12f, 52f), 4f, 7f), Taper(new Vector2(34f, 34f), new Vector2(22f, 34f), 6f, 4f)), C(240, 232, 222), 4f,
                (x, y, c) => (x + y) % 5 == 0 ? Darker(c, 0.9f) : c);
            v.Piece((x, y) => x > 62 && x < 104 && y > 10 && y < 20 && y > 20f - Mathf.Sin((x - 62f) / 42f * Mathf.PI) * 10f, white, 3f);   // longue dorsale
            v.Piece(Body(26f, 140f, 34f, 17f, 0.45f, 0.35f, 0.5f), white, 12f, (x, y, c) =>
            {
                // Grandes taches rouges aux bords irréguliers (kohaku), écailles marquées.
                float n = Mathf.PerlinNoise(x * 0.06f + 3f, y * 0.09f + 1f) + (y < 32 ? 0.12f : -0.1f);
                Color s = n > 0.62f ? red : c;
                return ((x / 4) + (y / 3)) % 2 == 0 && Hash(x, y, 7) > 0.6f ? Darker(s, 0.94f) : s;
            });
            v.Piece(Taper(new Vector2(110f, 46f), new Vector2(98f, 58f), 4f, 2f), white, 3f);
            v.Piece(Path(new[] { new Vector2(138f, 40f), new Vector2(142f, 46f), new Vector2(140f, 52f) }, 1.2f, 0.6f), C(220, 200, 180), 1f);   // barbillons
            v.Piece(Ellipse(128f, 30f, 2.2f, 2.2f), C(20, 18, 16), 1f);
            return v.Finish(C(110, 90, 80), 0.5f);
        }

        /// <summary>Poisson-scie : grand corps de requin plat gris olive au ventre blanc, et long rostre plat bordé de dents des deux côtés.</summary>
        private static Color[,] Sawfish()
        {
            var v = new ScaledCanvas(184, 60, 0.66f);
            Color back = C(130, 124, 96), belly = C(222, 218, 200);
            v.Piece(Union(Taper(new Vector2(24f, 30f), new Vector2(6f, 12f), 4f, 1.5f), Taper(new Vector2(24f, 30f), new Vector2(8f, 40f), 3f, 1.5f)), back, 3f);
            foreach (float fx in new[] { 52f, 84f })
            {
                v.Piece((x, y) => x > fx - 9 && x < fx + 9 && y > 8 && y < 22 && y > 22f - (x - (fx - 9)) * 1.4f, back, 3f);
            }

            v.Piece(Body(22f, 120f, 30f, 10f, 0.62f, 0.35f, 0.55f), back, 8f, (x, y, c) => Countershade(y, 21f, 39f, back, belly));
            v.Piece(Taper(new Vector2(102f, 40f), new Vector2(118f, 50f), 4f, 1.5f), back, 3f);   // la grande pectorale
            v.Piece(Box(118f, 26f, 178f, 31f), C(150, 144, 116), 2f);   // la scie
            for (int i = 0; i < 12; i++)
            {
                float tx = 122f + i * 4.8f;
                v.Piece(Taper(new Vector2(tx, 26f), new Vector2(tx + 1f, 22f), 1.2f, 0.5f), C(236, 230, 210), 1f);
                v.Piece(Taper(new Vector2(tx, 31f), new Vector2(tx + 1f, 35f), 1.2f, 0.5f), C(236, 230, 210), 1f);
            }

            v.Piece(Ellipse(110f, 27f, 2f, 2f), C(20, 18, 14), 1f);
            return v.Finish(C(44, 40, 28), 0.5f);
        }

        /// <summary>Blobfish remonté à l'air : boule rose et molle, gros nez tombant, bouche triste, petits yeux, corps qui s'affaisse vers une petite queue.</summary>
        private static Color[,] Blobfish()
        {
            var v = new ScaledCanvas(84, 64, 1f);
            Color pink = C(232, 160, 160), pale = C(246, 200, 196);
            v.Piece(Taper(new Vector2(30f, 40f), new Vector2(6f, 44f), 10f, 3f), pink, 6f);   // le corps affaissé
            v.Piece(Ellipse(48f, 34f, 24f, 22f), pink, 14f, (x, y, c) => Mathf.PerlinNoise(x * 0.12f, y * 0.12f) > 0.6f ? pale : c, 0.5f, 0.6f);
            v.Piece(Union(Ellipse(66f, 36f, 9f, 8f), Ellipse(66f, 43f, 7f, 6f)), C(226, 150, 150), 8f);   // le nez qui tombe
            v.Piece((x, y) => Mathf.Abs(y - (52f + Mathf.Pow((x - 54f) / 10f, 2f) * -3f)) < 1.2f && x > 44 && x < 64, C(150, 80, 84), 1f);   // la bouche triste
            foreach (float ex in new[] { 54f, 70f }) v.Piece(Ellipse(ex, 26f, 2f, 2f), C(40, 30, 30), 1f);
            return v.Finish(C(130, 80, 80), 0.45f);
        }

        /// <summary>Raie-guitare géante, vue de dessus tête à droite : museau plat en pointe, larges pectorales, queue de requin avec deux dorsales, sable piqueté de blanc.</summary>
        private static Color[,] GuitarRay()
        {
            var v = new ScaledCanvas(170, 80, 0.7f);
            Color sand = C(180, 154, 106);
            v.Piece(Taper(new Vector2(70f, 40f), new Vector2(4f, 40f), 9f, 2f), sand, 5f);   // la queue
            v.Piece(Union(Taper(new Vector2(14f, 40f), new Vector2(4f, 30f), 2f, 1f), Taper(new Vector2(14f, 40f), new Vector2(4f, 48f), 2f, 1f)), sand, 2f);
            v.Piece((x, y) =>
            {
                if (x < 70f || x > 166f) return false;
                float t = (x - 70f) / 96f;
                float half = t < 0.45f ? 30f * Mathf.Sin((t / 0.45f) * Mathf.PI * 0.5f) : 30f * (1f - (t - 0.45f) / 0.55f);
                return Mathf.Abs(y - 40f) < Mathf.Max(half, 9f * (1f - t));
            }, sand, 9f, (x, y, c) => Hash(x / 2, y / 2, 6) > 0.9f ? C(240, 236, 220) : c);
            foreach (float dx in new[] { 40f, 58f }) v.Piece(Ellipse(dx, 40f, 6f, 3f), C(150, 126, 84), 2f);   // les dorsales vues d'en haut
            foreach (float ey in new[] { 36f, 44f }) v.Piece(Ellipse(140f, ey, 2f, 1.6f), C(30, 26, 20), 1f);
            return v.Finish(C(70, 56, 34), 0.5f);
        }

        /// <summary>Requin-renard pélagique : torpille bleu gris au ventre blanc, très grand œil, et lobe de queue aussi long que le corps, courbé en fouet.</summary>
        private static Color[,] Thresher()
        {
            var v = new ScaledCanvas(200, 72, 0.64f);
            Color back = C(86, 108, 140), belly = C(226, 232, 238);
            v.Piece(Path(new[] { new Vector2(98f, 40f), new Vector2(70f, 36f), new Vector2(44f, 28f), new Vector2(20f, 16f), new Vector2(4f, 6f) }, 4f, 1.2f), back, 4f);   // le fouet
            v.Piece(Taper(new Vector2(98f, 42f), new Vector2(86f, 52f), 3f, 1f), back, 2f);
            v.Piece((x, y) => x > 134 && x < 152 && y > 12 && y < 30 && y > 30f - (x - 134) * 1.4f, back, 3f);
            v.Piece(Body(96f, 196f, 38f, 13f, 0.45f, 0.3f, 0.4f), back, 10f, (x, y, c) => Countershade(y, 28f, 48f, back, belly));
            v.Piece(Taper(new Vector2(160f, 46f), new Vector2(146f, 62f), 4f, 1.5f), back, 3f);
            v.Piece(Ellipse(184f, 35f, 3.4f, 3.4f), C(14, 16, 22), 1.5f);
            return v.Finish(C(30, 40, 56), 0.5f);
        }

        /// <summary>Poisson porc-épic gonflé : boule beige tachée de brun hérissée de longues épines, gros yeux, bouche en bec, petite queue.</summary>
        private static Color[,] Porcupine()
        {
            var v = new ScaledCanvas(96, 88, 1f);
            Color skin = C(214, 196, 150), spot = C(110, 86, 56);
            for (int i = 0; i < 26; i++)
            {
                float a = i / 26f * Mathf.PI * 2f + 0.1f;
                var root = new Vector2(48f + Mathf.Cos(a) * 26f, 44f + Mathf.Sin(a) * 26f);
                v.Piece(Taper(root, root + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 12f, 2.2f, 0.6f), C(236, 222, 186), 2f);
            }

            v.Piece(Union(Taper(new Vector2(22f, 44f), new Vector2(6f, 38f), 4f, 1.5f), Taper(new Vector2(22f, 44f), new Vector2(6f, 50f), 4f, 1.5f)), skin, 3f);
            v.Piece(Ellipse(48f, 44f, 28f, 28f), skin, 18f, (x, y, c) =>
                Hash(x / 4, y / 4, 8) > 0.8f ? spot : y > 52 ? Color.Lerp(c, Color.white, 0.4f) : c);
            v.Piece(Ellipse(64f, 34f, 6f, 6f), C(240, 236, 220), 3f);
            v.Piece(Ellipse(65f, 34f, 3.4f, 3.4f), C(20, 24, 30), 2f);
            v.Piece(Ellipse(76f, 48f, 3.4f, 2.6f), C(160, 140, 100), 2f);   // la bouche en bec
            return v.Finish(C(80, 62, 40), 0.5f);
        }

        /// <summary>Ranchu : poisson rouge rond comme un œuf, dos lisse sans dorsale, tête coiffée d'une bosse en framboise, courte queue double.</summary>
        private static Color[,] Ranchu()
        {
            var v = new ScaledCanvas(88, 64, 1f);
            Color red = C(232, 96, 42), orange = C(246, 154, 70);
            v.Piece(Union(Taper(new Vector2(22f, 34f), new Vector2(6f, 22f), 4f, 6f), Taper(new Vector2(22f, 36f), new Vector2(6f, 48f), 4f, 6f)), C(246, 160, 90), 3f,
                (x, y, c) => (x + y) % 4 == 0 ? Darker(c, 0.88f) : c);   // la queue double
            v.Piece(Ellipse(44f, 36f, 26f, 20f), red, 14f, (x, y, c) => y > 44 ? Color.Lerp(c, orange, 0.6f) : Hash(x, y, 9) > 0.9f ? Darker(c, 0.9f) : c);
            // La bosse en framboise sur la tête : de petites boules serrées.
            for (int i = 0; i < 14; i++)
            {
                float a = -2.2f + i * 0.17f;
                var p = new Vector2(62f + Mathf.Cos(a) * 9f, 30f + Mathf.Sin(a) * 9f);
                v.Piece(Ellipse(p.x, p.y, 3.4f, 3.4f), C(240, 110, 60), 3f);
            }

            v.Piece(Ellipse(64f, 34f, 3f, 3f), C(20, 16, 14), 1.5f);
            v.Piece(Taper(new Vector2(50f, 50f), new Vector2(44f, 58f), 3f, 1.5f), orange, 2f);
            return v.Finish(C(110, 40, 20), 0.5f);
        }

        /// <summary>Poisson-ruban (régalec) : très long ruban argenté aux stries sombres ondulées, crête rouge tout le long du dos, plumet rouge sur la tête.</summary>
        private static Color[,] Oarfish()
        {
            var v = new ScaledCanvas(232, 56, 0.6f);
            Color silver = C(206, 214, 222), red = C(214, 52, 56);
            Func<float, float> mid = x => 32f + Mathf.Sin(x * 0.045f) * 6f * (1f - x / 232f);
            v.Piece((x, y) => x > 8 && x < 214 && y < mid(x) - 6f + 0.5f && y > mid(x) - 11f - (x > 200 ? 0f : 0f), red, 2f,
                (x, y, c) => x % 3 == 0 ? Darker(c, 0.8f) : c);   // la crête du dos
            v.Piece((x, y) =>
            {
                if (x < 6 || x > 218) return false;
                float half = Mathf.Lerp(1.5f, 7f, Mathf.Clamp01((x - 6f) / 60f)) * (x > 206 ? Mathf.Lerp(1f, 0.6f, (x - 206f) / 12f) : 1f);
                return Mathf.Abs(y - mid(x)) < half;
            }, silver, 5f, (x, y, c) =>
            {
                // Stries sombres ondulées et irrégulières sur le flanc argenté.
                float n = Mathf.PerlinNoise(x * 0.09f, y * 0.35f);
                return Mathf.Abs(n - 0.5f) < 0.035f ? C(90, 100, 120) : y > mid(x) + 2 ? Color.Lerp(c, Color.white, 0.4f) : c;
            });
            for (int i = 0; i < 6; i++)
            {
                float a = -1.9f + i * 0.14f;
                var root = new Vector2(212f, mid(212f) - 6f);
                v.Piece(Taper(root, root + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (14f + i * 2f), 1.6f, 0.8f), red, 1.5f);   // le plumet
            }

            v.Piece(Ellipse(214f, mid(214f) - 1f, 1.8f, 1.8f), C(20, 20, 24), 1f);
            return v.Finish(C(60, 66, 80), 0.45f);
        }
    }
}
