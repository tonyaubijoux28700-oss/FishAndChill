using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Façade de l'animalerie en volume (160×144, 32 px par case, y depuis le haut), porte à x = 80.
    /// </summary>
    public static class PetShopFacadeArt
    {
        public const int Width = 160;
        public const int Height = 144;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Cream = C(0.97f, 0.91f, 0.76f);
        private static readonly Color Coral = C(0.90f, 0.46f, 0.36f);
        private static readonly Color Mint = C(0.46f, 0.78f, 0.68f);
        private static readonly Color MintDark = C(0.26f, 0.54f, 0.48f);
        private static readonly Color Wood = C(0.62f, 0.42f, 0.24f);
        private static readonly Color WoodDark = C(0.40f, 0.26f, 0.14f);
        private static readonly Color Glass = C(0.66f, 0.86f, 0.92f);
        private static readonly Color Brass = C(0.88f, 0.70f, 0.32f);
        private static readonly Color Puppy = C(0.80f, 0.58f, 0.34f);
        private static readonly Color PuppyDark = C(0.50f, 0.32f, 0.18f);
        private static readonly Color Ginger = C(0.98f, 0.62f, 0.26f);
        private static readonly Color Eye = C(0.08f, 0.06f, 0.08f);
        private static readonly Color White = C(0.98f, 0.97f, 0.94f);
        private static readonly Color Leaf = C(0.32f, 0.62f, 0.32f);

        /// <summary>Pied de la façade (la porte).</summary>
        public static readonly Vector2 Pivot = new Vector2(0.5f, 6f / Height);

        /// <summary>
        /// Boutique de quartier : bardage crème, toit de tuiles corail à deux pans et lucarne d'où regarde un chiot,
        /// enseigne en os suspendue (perruche posée dessus), long auvent rayé vert d'eau, vitrines (chiot ; chat roux,
        /// bocal et cage à canari), porte vert d'eau à hublot, bacs à fleurs, niche avec un chien qui dort, gamelle, os.
        /// </summary>
        public static Color[,] Exterior()
        {
            var cv = new VolumeCanvas(Width, Height);

            // Murs en bardage crème, soubassement vert d'eau, angles en bois.
            cv.Piece(Box(10, 62, 150, 134), Cream, 2.5f,
                (x, y, c) => y % 8 == 0 ? Darker(c, 0.82f) : y % 8 == 1 ? Darker(c, 1.06f) : (x * 7 + y * 3) % 31 == 0 ? Darker(c, 0.94f) : c);
            cv.Piece(Box(6, 126, 154, 138), MintDark, 2.5f, (x, y, c) => x % 12 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Union(Box(6, 62, 13, 136), Box(147, 62, 154, 136)), Wood, 2f);

            // Vitrines : chiot à gauche ; chat roux, bocal et cage à canari à droite.
            ShopWindow(cv, 18, 92, 60, 122);
            PuppyInWindow(cv, 38f);
            ShopWindow(cv, 100, 92, 142, 122);
            CatAndBowl(cv, 110f);
            BirdCage(cv, 134f, 94f);

            // Auvent continu, rayé, bombé, au bord festonné, coupé au-dessus de la porte.
            cv.Piece((x, y) => (x > 10 && x < 64 || x > 96 && x < 150) && y > 76 && y < 88 + (((int)x) % 8 < 4 ? 2 : 0), Mint, 5f,
                (x, y, c) => (x / 6) % 2 == 0 ? c : White);

            // Porte vert d'eau, imposte, hublot, poignées.
            cv.Piece(Box(62, 82, 98, 136), WoodDark, 2f);
            cv.Piece(Box(65, 85, 95, 136), Mint, 3f, (x, y, c) => x == 80 ? Darker(c, 0.75f) : y > 114 && (x == 70 || x == 90) ? Darker(c, 0.85f) : c);
            cv.Piece(Ellipse(80f, 100f, 8f, 8f), Brass, 3f);
            cv.Piece(Ellipse(80f, 100f, 6f, 6f), Glass, 3f, (x, y, c) => x + y < 175 ? C(0.92f, 0.98f, 1f) : c);
            cv.Piece(Union(Ellipse(76f, 120f, 1.8f, 1.8f), Ellipse(84f, 120f, 1.8f, 1.8f)), Brass, 1.5f);

            // Enseigne en os suspendue au-dessus de la porte, patte de laiton, perruche posée dessus.
            cv.Piece(Union(Capsule(80f, 62f, 70f, 70f, 0.5f), Capsule(80f, 62f, 90f, 70f, 0.5f)), C(0.30f, 0.30f, 0.32f), 0.5f);
            Bone(cv, 80f, 74f, 22f, 5f);
            Paw(cv, 80f, 74.5f, 0.75f, Brass);
            Parakeet(cv, 92f, 66f, C(0.40f, 0.80f, 0.36f));

            // Toit de tuiles corail à deux pans, plus haut.
            cv.Piece((x, y) => y > 16 && y < 66 && Mathf.Abs(x - 80f) < 46f + (y - 16f) * 34f / 50f, Coral, 7f, Scales);
            cv.Piece(Capsule(36f, 16f, 124f, 16f, 3.5f), Darker(Coral, 0.82f), 3f, (x, y, c) => x % 8 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Box(12, 61, 148, 66), WoodDark, 2f);

            // Lucarne : un chiot regarde par la fenêtre.
            cv.Piece(Box(64, 26, 96, 54), Cream, 2.5f, (x, y, c) => y % 6 == 0 ? Darker(c, 0.84f) : c);
            cv.Piece(Box(68, 31, 92, 51), WoodDark, 2f);
            cv.Piece(Box(70, 33, 90, 49), C(0.98f, 0.92f, 0.78f), 2f);
            cv.Piece(Ellipse(80f, 44f, 6.5f, 5.5f), C(0.94f, 0.94f, 0.92f), 3.5f, (x, y, c) => x > 81 && y < 44 ? C(0.36f, 0.30f, 0.28f) : c);
            cv.Piece(Union(Ellipse(73.5f, 43f, 2.2f, 4.5f), Ellipse(86.5f, 43f, 2.2f, 4.5f)), C(0.36f, 0.30f, 0.28f), 2f);
            cv.Dot(78, 43, Eye);
            cv.Dot(82, 43, Eye);
            cv.Piece(Ellipse(80f, 46f, 1.4f, 1f), Eye, 1f);
            cv.Piece(Box(68, 48, 92, 51), WoodDark, 1.5f);
            cv.Piece((x, y) => y > 12 && y < 30 && Mathf.Abs(x - 80f) < (y - 12f) * 1.15f + 2f, Coral, 4f, Scales);

            // Bacs à fleurs, niche à gauche avec un chien qui dort, gamelle et os.
            foreach (int bx in new[] { 39, 121 })
            {
                cv.Piece(Box(bx - 18, 122, bx + 18, 129), Wood, 2.5f);
                for (int i = 0; i < 5; i++)
                {
                    float fx = bx - 14 + i * 7f;
                    cv.Piece(Ellipse(fx, 121f, 3.2f, 2.5f), Leaf, 2f);
                    cv.Piece(Ellipse(fx + 1f, 119.5f, 1.5f, 1.5f), i % 2 == 0 ? C(0.98f, 0.56f, 0.66f) : C(1f, 0.86f, 0.36f), 1.2f);
                }
            }

            Kennel(cv, 13f, 138f);
            cv.Piece(Ellipse(108f, 136f, 6f, 2.5f), C(0.86f, 0.28f, 0.30f), 2.5f, (x, y, c) => y < 135 ? C(0.72f, 0.50f, 0.30f) : c);
            Bone(cv, 140f, 136f, 7f, 1.6f);

            return Finish(cv, C(0.16f, 0.11f, 0.08f));
        }

        // ======================================================================
        // Pièces communes
        // ======================================================================

        private static Color Scales(int x, int y, Color c)
        {
            int row = y / 6;
            int col = (x + (row % 2) * 5) % 10;
            if (y % 6 == 5) return Darker(c, 0.72f);
            return col == 0 ? Darker(c, 0.82f) : y % 6 < 2 ? Darker(c, 1.1f) : c;
        }

        private static void ShopWindow(VolumeCanvas cv, int x0, int y0, int x1, int y1)
        {
            cv.Piece(Box(x0 - 3, y0 - 3, x1 + 3, y1 + 3), WoodDark, 2f);
            cv.Piece(Box(x0, y0, x1, y1), Glass, 2f, (x, y, c) =>
            {
                int d = (x - x0) - (y - y0);
                return d > 4 && d < 8 ? C(0.92f, 0.98f, 1f) : Color.Lerp(C(0.98f, 0.92f, 0.78f), c, (y - y0) / (float)(y1 - y0) * 0.6f + 0.2f);
            });
        }

        private static void PuppyInWindow(VolumeCanvas cv, float cx)
        {
            cv.Piece(Ellipse(cx, 114f, 10f, 8f), Puppy, 4f);
            cv.Piece(Ellipse(cx, 103f, 8f, 7f), Puppy, 4f, (x, y, c) => y > 105 && Mathf.Abs(x - cx) < 4f ? C(0.96f, 0.88f, 0.74f) : c);
            cv.Piece(Union(Ellipse(cx - 8f, 103f, 3f, 6f), Ellipse(cx + 8f, 103f, 3f, 6f)), PuppyDark, 3f);
            cv.Piece(Ellipse(cx, 106.5f, 2f, 1.4f), Eye, 1f);
            cv.Piece(Ellipse(cx + 1f, 110f, 1.6f, 2f), C(0.96f, 0.46f, 0.52f), 1f);
            cv.Dot((int)cx - 3, 102, Eye);
            cv.Dot((int)cx + 3, 102, Eye);
            cv.Piece(Union(Ellipse(cx - 6f, 119f, 3f, 2f), Ellipse(cx + 6f, 119f, 3f, 2f)), C(0.96f, 0.88f, 0.74f), 2f);
        }

        private static void CatAndBowl(VolumeCanvas cv, float cx)
        {
            cv.Piece(Ellipse(cx, 113f, 7f, 8f), Ginger, 4f, (x, y, c) => (y + x / 3) % 5 == 0 ? Darker(c, 0.8f) : c);
            cv.Piece(Ellipse(cx, 101f, 6f, 5.5f), Ginger, 4f);
            cv.Piece(Union((x, y) => y > 92 && y < 98 && Mathf.Abs(x - (cx - 4f)) < (y - 92f) * 0.6f, (x, y) => y > 92 && y < 98 && Mathf.Abs(x - (cx + 4f)) < (y - 92f) * 0.6f), Ginger, 2f);
            cv.Dot((int)cx - 2, 101, C(0.30f, 0.60f, 0.30f));
            cv.Dot((int)cx + 2, 101, C(0.30f, 0.60f, 0.30f));
            cv.Dot((int)cx, 103, C(0.90f, 0.50f, 0.50f));
            cv.Piece(Capsule(cx + 6f, 119f, cx + 10f, 110f, 1.5f), Ginger, 1.5f);
            cv.Piece(Ellipse(cx + 14f, 114f, 6f, 6f), Color.Lerp(Glass, Color.white, 0.2f), 3f, (x, y, c) => y < 110 ? Color.Lerp(c, Color.white, 0.4f) : c);
            cv.Piece(Union(Ellipse(cx + 14f, 115f, 2.3f, 1.5f), (x, y) => x > cx + 15.5f && x < cx + 18.5f && Mathf.Abs(y - 115f) < (x - cx - 15.5f) * 0.7f), C(1f, 0.50f, 0.18f), 1.5f);
        }

        private static void BirdCage(VolumeCanvas cv, float cx, float top)
        {
            cv.Piece((x, y) => (Box(cx - 6, top + 6, cx + 6, top + 18)(x, y) || (y <= top + 6 && Ellipse(cx, top + 6, 6f, 5f)(x, y)))
                               && (((int)(x - cx + 12)) % 3 == 0 || y > top + 16 || y < top + 2), Brass, 0.8f, null, 0.4f);
            cv.Piece(Ellipse(cx, top + 12f, 2.6f, 2.2f), C(1f, 0.88f, 0.30f), 2f);
            cv.Dot((int)cx + 1, (int)top + 11, Eye);
        }

        private static void Bone(VolumeCanvas cv, float cx, float cy, float halfLength, float thickness)
        {
            float r = thickness * 0.75f;
            cv.Piece(Union(Capsule(cx - halfLength, cy, cx + halfLength, cy, thickness * 0.6f),
                    Ellipse(cx - halfLength, cy - r, r, r), Ellipse(cx - halfLength, cy + r, r, r),
                    Ellipse(cx + halfLength, cy - r, r, r), Ellipse(cx + halfLength, cy + r, r, r)),
                C(0.98f, 0.95f, 0.86f), Mathf.Max(1.5f, thickness * 0.6f));
        }

        private static void Paw(VolumeCanvas cv, float cx, float cy, float scale, Color color)
        {
            cv.Piece(Ellipse(cx, cy + 1.5f * scale, 4.5f * scale, 3.5f * scale), color, 2f);
            foreach ((float dx, float dy) in new[] { (-5f, -2.5f), (-2f, -5f), (2f, -5f), (5f, -2.5f) })
            {
                cv.Piece(Ellipse(cx + dx * scale, cy + dy * scale, 1.6f * scale, 1.9f * scale), color, 1.5f);
            }
        }

        private static void Parakeet(VolumeCanvas cv, float cx, float cy, Color body)
        {
            cv.Piece(Ellipse(cx, cy + 1f, 3f, 4f), body, 2.5f);
            cv.Piece(Ellipse(cx + 1f, cy - 3f, 2.4f, 2.2f), C(1f, 0.88f, 0.36f), 2f);
            cv.Piece(Capsule(cx - 1f, cy + 4f, cx - 4f, cy + 8f, 0.8f), Darker(body, 0.8f), 0.8f);
            cv.Dot((int)cx + 2, (int)cy - 4, Eye);
            cv.Dot((int)cx + 3, (int)cy - 3, C(1f, 0.60f, 0.30f));
        }

        private static void Kennel(VolumeCanvas cv, float cx, float ground)
        {
            cv.Piece(Box(cx - 13, ground - 22, cx + 13, ground), C(0.70f, 0.34f, 0.28f), 2.5f, (x, y, c) => y % 4 == 0 ? Darker(c, 0.78f) : c);
            cv.Piece((x, y) => y > ground - 34 && y < ground - 20 && Mathf.Abs(x - cx) < (y - (ground - 34)) * 1.1f + 1f, C(0.46f, 0.30f, 0.20f), 3f);
            cv.Piece(Union(Box(cx - 6, ground - 14, cx + 6, ground), Ellipse(cx, ground - 14, 6f, 5f)), C(0.12f, 0.08f, 0.06f), 1.5f);
            cv.Piece(Ellipse(cx, ground - 5f, 6f, 4.5f), C(0.94f, 0.94f, 0.92f), 3f, (x, y, c) => x < cx - 2 ? C(0.36f, 0.30f, 0.28f) : c);
            cv.Piece(Ellipse(cx + 5f, ground - 3f, 1.4f, 1f), Eye, 1f);
            cv.Piece(Capsule(cx - 2f, ground - 6f, cx + 1f, ground - 6f, 0.4f), Eye, 0.4f);   // il dort
        }

        private static Color[,] Finish(VolumeCanvas cv, Color outline)
        {
            Color[,] p = cv.Finish(outline);

            // Ombre au sol et paillasson à pattes sous la porte (y depuis le bas).
            for (int x = 2; x < Width - 2; x++)
            {
                for (int y = 0; y < 6; y++)
                {
                    if (p[x, y].a < 0.01f) p[x, y] = C(0.05f, 0.15f, 0.08f, 0.3f);
                }
            }

            for (int x = 64; x <= 96; x++)
            {
                for (int y = 0; y <= 4; y++)
                {
                    bool paw = (x == 74 || x == 86) && y == 2 || (x == 73 || x == 75 || x == 85 || x == 87) && y == 3;
                    p[x, y] = y == 0 || y == 4 ? MintDark : paw ? Cream : (x + y) % 3 == 0 ? Darker(Mint, 0.9f) : Mint;
                }
            }

            return p;
        }
    }
}
