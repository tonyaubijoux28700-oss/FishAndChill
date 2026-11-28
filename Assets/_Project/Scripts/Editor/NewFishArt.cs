using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// La raie-guitare géante, vue de dessus comme les autres raies (les autres poissons ajoutés ensuite sont dans
    /// <see cref="NewDetailedFishArt"/> et <see cref="SharkArt"/>). Dessin original.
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
                case "glaucostegus-typus": return GuitarRay();
                default: return null;
            }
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
    }
}
