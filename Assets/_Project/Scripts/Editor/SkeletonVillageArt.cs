using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure Naar, sur la Côte des Squelettes, en volume (32 px par case) : le fanal que la silhouette voilée remonte
    /// sur le cargo échoué, commande après commande (<see cref="Beacon"/>), et sa lumière la nuit (<see cref="Shine"/>) : deux images à
    /// poser sur le cargo, même taille et même pivot. Y depuis le haut.
    /// </summary>
    public static class SkeletonVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.07f, 0.05f, 0.05f);
        private static readonly Color Brass = C(0.86f, 0.62f, 0.24f);
        private static readonly Color Cable = C(0.12f, 0.12f, 0.14f);
        private static readonly Color Lit = C(1f, 0.88f, 0.50f);

        /// <summary>Images du chantier : 0 = panneau solaire et batteries, 1 = guirlande, 2 = lanterne sur le mât (éteinte).</summary>
        public const int Stages = 3;

        /// <summary>Le centre de la lanterne sur l'image du cargo.</summary>
        public static readonly Vector2 Lamp = new Vector2(104f, 15f);

        public static Color[,] Beacon(int stage)
        {
            var cv = new VolumeCanvas(SkeletonLandmarkArt.WreckWidth, SkeletonLandmarkArt.WreckHeight);

            // Panneau solaire incliné sur ses pieds, deux batteries à côté.
            cv.Piece(Union(Capsule(164f, 92f, 168f, 78f, 1.1f), Capsule(196f, 92f, 192f, 72f, 1.1f)), C(0.44f, 0.46f, 0.48f), 1.1f);
            cv.Piece((x, y) => x > 156f + (88f - y) * 0.35f && x < 196f + (88f - y) * 0.35f && y > 66f && y < 88f, C(0.16f, 0.28f, 0.52f), 1.6f,
                (x, y, c) =>
                {
                    float u = x - (88f - y) * 0.35f - 156f;
                    if (u < 2f || u > 37f || y < 68 || y > 85) return C(0.72f, 0.74f, 0.76f);
                    if ((int)u % 9 == 1 || (y - 68) % 6 == 5) return C(0.46f, 0.58f, 0.76f);
                    return u > 6f && u < 16f && y < 78 ? Darker(c, 1.45f) : c;
                });
            foreach (float bx in new[] { 134f, 146f })
            {
                cv.Piece(Box(bx, 82f, bx + 10f, 93f), C(0.24f, 0.36f, 0.30f), 1.6f, (x, y, c) => y == 86 ? C(0.90f, 0.80f, 0.34f) : c);
                cv.Piece(Box(bx + 2f, 80f, bx + 4f, 82f), C(0.78f, 0.22f, 0.18f), 0.5f);
                cv.Piece(Box(bx + 6f, 80f, bx + 8f, 82f), Cable, 0.5f);
            }

            if (stage >= 1)
            {
                // Guirlande de petites ampoules, du mât au château : elle pend au milieu. Un câble descend du mât aux batteries.
                cv.Piece((x, y) => x > 107f && x < 232f && Mathf.Abs(y - GarlandAt(x)) < 0.8f, Cable, 0.4f, null, 0f);
                for (int k = 0; k < BulbCount; k++) Bulb(cv, k, lit: false);
                cv.Piece(Union(Capsule(106f, 36f, 112f, 78f, 0.6f), Capsule(112f, 78f, 136f, 90f, 0.6f)), Cable, 0.5f, null, 0f);
            }

            if (stage >= 2) Lantern(cv, lit: false, 0);
            return cv.Finish(Ink, 0.4f);
        }

        public const int ShineFrames = 4;

        /// <summary>Seulement ce qui brille dans le noir, une fois le fanal fini : la lanterne, et les ampoules qui clignotent à tour de rôle.</summary>
        public static Color[,] Shine(int frame)
        {
            var cv = new VolumeCanvas(SkeletonLandmarkArt.WreckWidth, SkeletonLandmarkArt.WreckHeight);
            for (int k = 0; k < BulbCount; k++)
            {
                if ((k + frame) % ShineFrames != 0) Bulb(cv, k, lit: true);
            }

            Lantern(cv, lit: true, frame);
            return cv.Finish(Ink, 0.4f);
        }

        private const int BulbCount = 9;
        private static readonly Color[] Bulbs = { C(0.96f, 0.44f, 0.30f), C(1f, 0.82f, 0.36f), C(0.42f, 0.78f, 0.62f), C(0.46f, 0.66f, 0.94f) };

        private static void Bulb(VolumeCanvas cv, int index, bool lit)
        {
            float x = 116f + index * 13f;
            Color color = Bulbs[index % Bulbs.Length];
            cv.Piece(Ellipse(x, GarlandAt(x) + 3.6f, 2f, 2.6f), lit ? Color.Lerp(color, Color.white, 0.35f) : Darker(color, 0.62f), 1.4f);
        }

        /// <summary>La lanterne de laiton au sommet du mât : socle, verre, barreaux, toit et anneau.</summary>
        private static void Lantern(VolumeCanvas cv, bool lit, int frame)
        {
            cv.Piece(Box(95f, 24f, 113f, 28f), Brass, 1.6f);
            cv.Piece(Box(97f, 8f, 111f, 25f), lit ? Lit : C(0.44f, 0.56f, 0.60f), 3f, (x, y, c) =>
            {
                if (lit) return Vector2.Distance(new Vector2(x, y), new Vector2(104f, 16f)) < 4.5f + frame % 2 * 0.7f ? C(1f, 0.99f, 0.90f) : c;
                return x - y > 86 && x - y < 90 ? C(0.80f, 0.90f, 0.92f) : c;
            });
            foreach (float bx in new[] { 97f, 103f, 109f }) cv.Piece(Box(bx, 8f, bx + 2f, 25f), Darker(Brass, 0.78f), 0.7f);
            cv.Piece((x, y) => y > 2f && y < 9f && Mathf.Abs(x - 104f) < 3f + (y - 2f) * 1.1f, Brass, 2f);
            cv.Piece(Ellipse(104f, 2f, 2.4f, 2f), Darker(Brass, 0.9f), 1f);
        }

        private static float GarlandAt(float x)
        {
            float t = (x - 107f) / 125f;
            return Mathf.Lerp(34f, 30f, t) + Mathf.Sin(t * Mathf.PI) * 20f;
        }
    }
}
