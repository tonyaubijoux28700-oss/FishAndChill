using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui reste à part dans le grand hall de l'aquarium (en grande vitre, <see cref="AquariumPanoramaMahanaArt"/>),
    /// dans le style en volume (32 px par case) : les bancs en fer forgé et le paillasson de sortie. y compté depuis le haut.
    /// </summary>
    public static class VolumeAquariumHallArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        // ======================================================================
        // Paillasson
        // ======================================================================

        public const int DoormatWidth = 96;
        public const int DoormatHeight = 20;

        /// <summary>Paillasson de sortie 96×20 (3 cases), pivot en bas au milieu : damier turquoise, bord foncé, seuil de laiton.</summary>
        public static Color[,] Doormat()
        {
            var cv = new VolumeCanvas(DoormatWidth, DoormatHeight);
            Color teal = C(0.18f, 0.56f, 0.62f), light = C(0.40f, 0.78f, 0.80f);
            cv.Piece(Box(0, 2, DoormatWidth, DoormatHeight - 2), teal, 3f,
                (x, y, c) => x < 5 || x > DoormatWidth - 6 || y < 6 || y > DoormatHeight - 7 ? Darker(c, 0.75f) : (x / 4 + y / 4) % 2 == 0 ? light : c);
            cv.Piece(Box(0, DoormatHeight - 3, DoormatWidth, DoormatHeight), C(0.88f, 0.70f, 0.32f), 1f);
            return cv.Finish(C(0.04f, 0.07f, 0.10f), 0.4f);
        }

        // ======================================================================
        // Banc
        // ======================================================================

        public const int BenchWidth = 128;
        public const int BenchHeight = 60;

        /// <summary>Banc face au bassin 128×60, pivot au pied : pieds en fer forgé à volutes, lattes de bois verni, accoudoirs.</summary>
        public static Color[,] Bench()
        {
            var cv = new VolumeCanvas(BenchWidth, BenchHeight);
            Color wood = C(0.62f, 0.42f, 0.24f);
            Color iron = C(0.16f, 0.20f, 0.24f);
            foreach (float lx in new[] { 14f, 114f })
            {
                cv.Piece(Union(Capsule(lx, 58f, lx, 18f, 2.4f), Capsule(lx - 4f, 58f, lx + 4f, 58f, 1.6f)), iron, 2f);
                cv.Piece((x, y) => Mathf.Abs(Vector2.Distance(new Vector2(x, y), new Vector2(lx + (lx < 64f ? -4f : 4f), 30f)) - 5f) < 1.3f, iron, 1f);   // volute
            }

            for (int k = 0; k < 3; k++)
            {
                float y0 = 4f + k * 7f;
                cv.Piece(Box(8, y0, 120, y0 + 5f), wood, 2.5f, (x, y, c) => (x * 3 + (int)y0) % 19 == 0 ? Darker(c, 0.85f) : c);   // dossier
            }

            cv.Piece(Box(4, 30, 124, 44), wood, 3f, (x, y, c) => y == 34 || y == 39 ? Darker(c, 0.75f) : (x * 5 + y) % 23 == 0 ? Darker(c, 0.88f) : c);   // assise
            cv.Piece(Union(Capsule(6f, 28f, 6f, 6f, 2f), Capsule(122f, 28f, 122f, 6f, 2f)), iron, 2f);
            cv.Piece(Union(Capsule(2f, 28f, 14f, 28f, 2f), Capsule(114f, 28f, 126f, 28f, 2f)), iron, 2f);   // accoudoirs
            return cv.Finish(C(0.05f, 0.06f, 0.08f), 0.5f);
        }
    }
}
