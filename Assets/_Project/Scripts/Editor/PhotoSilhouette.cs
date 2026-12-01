using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Relève la silhouette d'un poisson sur une photo (fond uni) pour en tirer le profil du dessin : le haut et le bas du
    /// corps colonne par colonne, à la taille du sprite. Sert à recopier fidèlement une forme ; le dessin, lui, reste fait
    /// dans le style du jeu (<see cref="DetailedFish"/>). Les nageoires fines sont retirées par une ouverture morphologique.
    /// </summary>
    public static class PhotoSilhouette
    {
        /// <summary>Profil relevé : pour chaque colonne du sprite (0 = bout de la queue), haut et bas du corps en pixels (y vers le haut).</summary>
        public sealed class Profile
        {
            public int Length;
            public float[] Top;
            public float[] Bottom;
            /// <summary>Silhouette complète (nageoires comprises) à la taille du sprite, pour vérifier.</summary>
            public bool[,] Full;
        }

        /// <summary>
        /// Mesure la photo. <paramref name="length"/> : longueur voulue du poisson en pixels de sprite (queue comprise) ;
        /// <paramref name="headLeft"/> : la tête est à gauche sur la photo (le dessin du jeu a la tête à droite) ;
        /// <paramref name="finRadius"/> : épaisseur (pixels photo) en dessous de laquelle une partie compte comme nageoire.
        /// </summary>
        public static Profile Measure(string path, int length, bool headLeft, int finRadius, float threshold = 0.16f)
        {
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            int w = texture.width, h = texture.height;
            Color[] px = texture.GetPixels();

            // Couleur du fond : moyenne du pourtour de la photo.
            Color bg = Color.clear;
            int n = 0;
            for (int x = 0; x < w; x++) { bg += px[x] + px[(h - 1) * w + x]; n += 2; }
            for (int y = 0; y < h; y++) { bg += px[y * w] + px[y * w + w - 1]; n += 2; }
            bg /= n;

            var mask = new bool[w, h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = px[y * w + x];
                    float d = Mathf.Abs(c.r - bg.r) + Mathf.Abs(c.g - bg.g) + Mathf.Abs(c.b - bg.b);
                    mask[headLeft ? w - 1 - x : x, y] = d > threshold;
                }
            }

            mask = Largest(mask, w, h);
            bool[,] body = Dilate(Erode(mask, w, h, finRadius), w, h, finRadius);

            int minX = w, maxX = -1, minY = h, maxY = -1;
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (!mask[x, y]) continue;
                    minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x);
                    minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                }
            }

            float scale = (maxX - minX + 1f) / length;
            int outH = Mathf.CeilToInt((maxY - minY + 1f) / scale) + 1;
            var profile = new Profile { Length = length, Top = new float[length], Bottom = new float[length], Full = new bool[length, outH] };
            for (int ox = 0; ox < length; ox++)
            {
                int x0 = minX + Mathf.FloorToInt(ox * scale), x1 = Mathf.Min(maxX, minX + Mathf.FloorToInt((ox + 1) * scale) - 1);
                float top = -1f, bottom = float.MaxValue;
                for (int x = x0; x <= Mathf.Max(x0, x1); x++)
                {
                    for (int y = minY; y <= maxY; y++)
                    {
                        if (body[x, y])
                        {
                            top = Mathf.Max(top, y);
                            bottom = Mathf.Min(bottom, y);
                        }

                        if (mask[x, y]) profile.Full[ox, Mathf.Clamp(Mathf.FloorToInt((y - minY) / scale), 0, outH - 1)] = true;
                    }
                }

                profile.Top[ox] = top < 0f ? -1f : (top - minY + 1f) / scale;
                profile.Bottom[ox] = top < 0f ? -1f : (bottom - minY) / scale;
            }

            Object.DestroyImmediate(texture);
            return profile;
        }

        private static bool[,] Largest(bool[,] mask, int w, int h)
        {
            var label = new int[w, h];
            int best = 0, bestSize = 0, current = 0;
            var stack = new Stack<Vector2Int>();
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    if (!mask[x, y] || label[x, y] != 0) continue;
                    current++;
                    int size = 0;
                    stack.Push(new Vector2Int(x, y));
                    label[x, y] = current;
                    while (stack.Count > 0)
                    {
                        Vector2Int p = stack.Pop();
                        size++;
                        foreach (Vector2Int d in new[] { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down })
                        {
                            Vector2Int q = p + d;
                            if (q.x < 0 || q.y < 0 || q.x >= w || q.y >= h || !mask[q.x, q.y] || label[q.x, q.y] != 0) continue;
                            label[q.x, q.y] = current;
                            stack.Push(q);
                        }
                    }

                    if (size > bestSize) { bestSize = size; best = current; }
                }
            }

            var result = new bool[w, h];
            for (int x = 0; x < w; x++) for (int y = 0; y < h; y++) result[x, y] = label[x, y] == best;
            return result;
        }

        private static bool[,] Erode(bool[,] m, int w, int h, int r) => Pass(Pass(m, w, h, r, true, true), w, h, r, true, false);

        private static bool[,] Dilate(bool[,] m, int w, int h, int r) => Pass(Pass(m, w, h, r, false, true), w, h, r, false, false);

        /// <summary>Un passage séparable (ligne ou colonne) d'érosion (tous vrais) ou de dilatation (au moins un vrai).</summary>
        private static bool[,] Pass(bool[,] m, int w, int h, int r, bool erode, bool horizontal)
        {
            var result = new bool[w, h];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    bool value = erode;
                    for (int k = -r; k <= r; k++)
                    {
                        int xx = horizontal ? x + k : x, yy = horizontal ? y : y + k;
                        bool inside = xx >= 0 && yy >= 0 && xx < w && yy < h && m[xx, yy];
                        if (erode && !inside) { value = false; break; }
                        if (!erode && inside) { value = true; break; }
                    }

                    result[x, y] = value;
                }
            }

            return result;
        }
    }
}
