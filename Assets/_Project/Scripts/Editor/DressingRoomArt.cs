using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le dressing aéré (13×8 cases, 32 px par case, y depuis le haut) : grand miroir et estrade ronde où l'on se change au milieu,
    /// armoire ouverte à gauche, étagères à chapeaux et chaussures à droite, quatre socles pour les dernières tenues gagnées.
    /// Aussi le décor du tirage en plein écran (<see cref="Stage"/>).
    /// </summary>
    public static class DressingRoomArt
    {
        public const int Width = 416;
        public const int Height = 256;
        private const int WallBottom = 98;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Rose = C(0.94f, 0.46f, 0.60f), Plum = C(0.44f, 0.26f, 0.50f), White = C(0.98f, 0.96f, 0.93f), Wood = C(0.62f, 0.40f, 0.25f),
            WoodDark = C(0.36f, 0.22f, 0.17f), Brass = C(0.92f, 0.74f, 0.34f), Ink = C(0.18f, 0.12f, 0.20f), Teal = C(0.30f, 0.72f, 0.70f), Honey = C(1f, 0.80f, 0.32f);

        public static Color[,] Interior()
        {
            var cv = new VolumeCanvas(Width, Height);
            RoomKit.BackWall(cv, Width, WallBottom, C(0.62f, 0.38f, 0.56f), (x, y, c) =>
            {
                if (y > 74) return y == 75 ? Brass : x % 26 == 0 ? C(0.36f, 0.22f, 0.38f) : C(0.48f, 0.28f, 0.46f);
                int cx = x % 24 - 12, cy = (y + x / 24 % 2 * 12) % 24 - 12;
                return Mathf.Abs(cx) + Mathf.Abs(cy) < 3 ? C(0.86f, 0.62f, 0.60f) : x / 12 % 2 == 0 ? c : Darker(c, 0.94f);
            }, Plum);
            RoomKit.Floor(cv, Width, Height, WallBottom, C(0.60f, 0.42f, 0.32f), RoomKit.Planks(WallBottom, C(0.74f, 0.54f, 0.38f)), 0f, 0f,
                new RoomKit.Light(208f, 146f, 100f, C(1f, 0.92f, 0.72f), 0.36f), new RoomKit.Light(80f, 196f, 70f, C(1f, 0.86f, 0.66f), 0.2f), new RoomKit.Light(336f, 196f, 70f, C(1f, 0.86f, 0.66f), 0.2f));
            Color edge = C(0.30f, 0.20f, 0.32f);
            cv.Piece(Union(Box(-1, -1, 7, Height + 1), Box(Width - 7, -1, Width + 1, Height + 1), Box(-1, Height - 5, Width + 1, Height + 1)), edge, 2f);

            Wardrobe(cv);
            Shelves(cv);

            // Le grand miroir à ampoules, entre deux rideaux.
            foreach (int side in new[] { -1, 1 })
            {
                cv.Piece((x, y) => y > 8 && y < 104 && (x - 208f) * side > 46f && (x - 208f) * side < 64f + Mathf.Sin(y * 0.05f) * 3f, Rose, 5f,
                    (x, y, c) => y > 66 && y < 71 ? Brass : Mathf.Sin(x * 0.9f) < -0.4f ? Darker(c, 0.8f) : c);
            }

            cv.Piece(Capsule(140f, 8f, 276f, 8f, 2f), Brass, 2f);
            cv.Piece(Union(Ellipse(208f, 46f, 44f, 36f), Box(164, 46, 252, 112)), Brass, 5f, (x, y, c) => (x + y) % 9 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece(Union(Ellipse(208f, 47f, 37f, 30f), Box(171, 47, 245, 107)), C(0.66f, 0.82f, 0.92f), 1f, (x, y, c) =>
            {
                int d = (x + y / 2) % 53;
                return d < 4 || d == 7 ? Color.Lerp(c, Color.white, 0.45f) : Color.Lerp(c, C(0.78f, 0.70f, 0.86f), (y - 20f) / 100f);
            });
            for (int i = 0; i < 6; i++)
            {
                foreach (int side in new[] { -1, 1 }) cv.Piece(Ellipse(208f + side * 40.5f, 48f + i * 11f, 2.4f, 2.4f), C(1f, 0.95f, 0.68f), 1.2f, null, 0f);
            }

            cv.Piece(Ellipse(208f, 13f, 6f, 5f), Rose, 2.5f);

            // Estrade ronde à deux marches, puis tapis jusqu'à la sortie.
            cv.Piece(Box(190, 168, 226, Height - 5), C(0.70f, 0.18f, 0.28f), 2f, (x, y, c) => x < 193 || x > 222 ? Brass : c);
            cv.Piece(Ellipse(208f, 154f, 56f, 18f), WoodDark, 3f);
            cv.Piece(Ellipse(208f, 150f, 55f, 17f), Wood, 3f, (x, y, c) => (x * 3 + y * 5) % 31 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece(Ellipse(208f, 148f, 43f, 12.5f), Darker(Wood, 0.72f), 2f);
            cv.Piece(Ellipse(208f, 145f, 42f, 12f), Rose, 2f, (x, y, c) => { float dx = (x - 208f) / 42f, dy = (y - 145f) / 12f, r = dx * dx + dy * dy; return r > 0.78f ? Brass : r > 0.62f ? White : c; });

            foreach (Vector2 stand in World.ClothesShopBuilding.Stands)
            {
                var at = new Vector2(stand.x * PixelsPerUnit, Height - stand.y * PixelsPerUnit);
                cv.Piece(Ellipse(at.x, at.y + 2f, 18f, 6.5f), WoodDark, 2f);
                cv.Piece(Ellipse(at.x, at.y - 1.5f, 17f, 5.6f), Plum, 2f, (x, y, c) => { float dx = (x - at.x) / 17f, dy = (y - at.y + 1.5f) / 5.6f; return dx * dx + dy * dy > 0.7f ? Brass : c; });
            }

            RoomKit.PottedPlant(cv, 28f, 244f, 15f, Teal, 3);
            RoomKit.PottedPlant(cv, 388f, 244f, 15f, Honey, 5);
            cv.Piece(Box(182, Height - 13, 234, Height - 3), Rose, 2.5f, (x, y, c) => x % 6 < 2 ? White : c);
            return cv.Finish(Ink, 0.4f);
        }

        /// <summary>Grande armoire ouverte, pleine de vêtements sur cintres.</summary>
        private static void Wardrobe(VolumeCanvas cv)
        {
            cv.Piece(Box(22, 16, 126, 122), Wood, 3f, (x, y, c) => (x * 3 + y) % 23 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece(Box(17, 11, 131, 19), Darker(Wood, 1.15f), 2.5f);
            cv.Piece(Box(28, 24, 120, 114), C(0.26f, 0.16f, 0.20f), 1.5f);
            cv.Piece(Capsule(29f, 31f, 119f, 31f, 1.4f), Brass, 1.5f);
            Color[] cloths = { C(0.22f, 0.42f, 0.28f), C(0.80f, 0.20f, 0.20f), Honey, C(0.22f, 0.30f, 0.62f), White, C(0.62f, 0.34f, 0.78f), Teal, C(1f, 0.52f, 0.12f) };
            for (int i = 0; i < cloths.Length; i++)
            {
                float cx = 35f + i * 11f;
                int kind = i;
                float bottom = 84f + i * 7 % 11;
                cv.Piece(Capsule(cx, 30f, cx, 36f, 0.7f), Brass, 0.8f);
                cv.Piece((x, y) => y > 36 && y < bottom && Mathf.Abs(x - cx) < Mathf.Min(5.6f, 2.5f + (y - 36f) * 0.7f), cloths[i], 3.5f,
                    (x, y, c) => kind % 3 == 0 && y % 9 < 2 ? Darker(c, 1.25f) : kind % 3 == 1 && Mathf.Abs(x - cx) < 0.8f ? Darker(c, 0.7f) : kind % 3 == 2 && (x + y * 2) % 9 == 0 ? White : c);
            }

            foreach ((float bx, Color color) in new[] { (38f, Rose), (62f, Teal), (88f, Honey), (110f, White) }) cv.Piece(Box(bx - 8f, 101f, bx + 8f, 113f), color, 2.5f, (x, y, c) => y == 104 ? Darker(c, 0.75f) : c);
        }

        /// <summary>Étagères : chapeaux en haut, bottes et boîtes en bas.</summary>
        private static void Shelves(VolumeCanvas cv)
        {
            cv.Piece(Box(290, 16, 394, 122), Wood, 3f, (x, y, c) => (x * 3 + y) % 23 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece(Box(285, 11, 399, 19), Darker(Wood, 1.15f), 2.5f);
            foreach (int top in new[] { 23, 53, 84 }) cv.Piece(Box(296, top, 388, top + 27), C(0.26f, 0.16f, 0.20f), 1.5f);

            // Chapeaux : paille, haut-de-forme, toque, conique.
            Color straw = C(0.94f, 0.80f, 0.48f);
            cv.Piece(Ellipse(310f, 47f, 11f, 2.8f), straw, 1.5f); cv.Piece(Ellipse(310f, 42f, 6.5f, 6f), straw, 3f, (x, y, c) => y > 43 && y < 46 ? C(0.86f, 0.28f, 0.26f) : c);
            cv.Piece(Box(329, 30, 341, 47), Ink, 3f, (x, y, c) => y > 41 && y < 45 ? Rose : c); cv.Piece(Ellipse(335f, 47f, 9.5f, 2.4f), Ink, 1.5f);
            cv.Piece(Union(Ellipse(354f, 35f, 5f, 5f), Ellipse(362f, 35f, 5f, 5f), Box(352, 36, 364, 48)), White, 3f);
            cv.Piece((x, y) => y > 32 && y < 49 && Mathf.Abs(x - 378f) < (y - 32f) * 0.62f, C(0.78f, 0.62f, 0.38f), 3f, (x, y, c) => y % 4 == 0 ? Darker(c, 0.8f) : c);

            // Bottes et chaussures.
            Color[] boots = { C(0.16f, 0.42f, 0.36f), C(0.52f, 0.32f, 0.18f), Ink, C(0.86f, 0.28f, 0.26f) };
            for (int i = 0; i < boots.Length; i++)
            {
                float bx = 304f + i * 22f;
                foreach (float shift in new[] { 0f, 8f }) cv.Piece(Union(Box(bx + shift, 61f, bx + shift + 6f, 78f), Box(bx + shift, 73f, bx + shift + 8f, 79f)), boots[i], 2.5f, (x, y, c) => y == 63 ? White : c);
            }

            foreach ((float bx, float half, Color color) in new[] { (312f, 13f, Rose), (342f, 12f, Teal), (372f, 13f, Honey) })
            {
                cv.Piece(Box(bx - half, 93f, bx + half, 110f), color, 3f, (x, y, c) => Mathf.Abs(x - bx) < 2f ? White : x % 8 == 0 ? Darker(c, 0.86f) : c);
                cv.Piece(Box(bx - half - 1f, 89f, bx + half + 1f, 95f), Darker(color, 0.86f), 2f, (x, y, c) => Mathf.Abs(x - bx) < 2f ? White : c);
            }
        }

        /// <summary>Calque animé : une ampoule du miroir sur deux brille plus fort, à tour de rôle.</summary>
        public static Color[,] Bulbs(int frame)
        {
            var p = new Color[Width, Height];
            for (int i = 0; i < 12; i++)
            {
                bool bright = (i / 2 + frame) % 2 == 0;
                float cx = 208f + (i % 2 == 0 ? -40.5f : 40.5f), cy = Height - 48f - i / 2 * 11f, halo = bright ? 6.5f : 4.5f;
                for (int x = (int)cx - 7; x <= cx + 7; x++)
                {
                    for (int y = (int)cy - 7; y <= cy + 7; y++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                        if (d < 2.6f) p[x, y] = bright ? C(1f, 0.99f, 0.88f) : C(0.96f, 0.82f, 0.46f);
                        else if (d < halo) p[x, y] = C(1f, 0.95f, 0.69f, bright ? 0.28f : 0.1f);
                    }
                }
            }

            return p;
        }

        /// <summary>Forme du verre du miroir (le reflet n'en déborde pas), pivot en bas au milieu.</summary>
        public static Color[,] MirrorMask()
        {
            var p = new Color[74, 90];
            for (int x = 0; x < 74; x++)
            {
                for (int y = 0; y < 90; y++)
                {
                    float dx = (x - 36.5f) / 37f, dy = (y - 60f) / 30f;
                    if (y < 60 || dx * dx + dy * dy < 1f) p[x, y] = Color.white;
                }
            }

            return p;
        }

        /// <summary>Une moitié du rideau qui se ferme entre deux pièces (bord à droite).</summary>
        public static Color[,] Curtain()
        {
            var cv = new VolumeCanvas(StageWidth / 2, StageHeight);
            cv.Piece(Box(-4, -4, StageWidth / 2 - 1, StageHeight + 4), C(0.74f, 0.20f, 0.34f), 5f, (x, y, c) =>
            {
                float fold = Mathf.Sin(x * 0.4f + Mathf.Sin(y * 0.02f));
                return y > StageHeight - 14 && y < StageHeight - 8 || x > StageWidth / 2 - 7 ? Brass : fold > 0.5f ? Darker(c, 1.16f) : fold < -0.5f ? Darker(c, 0.72f) : c;
            });
            return cv.Finish(Ink, 0.2f);
        }

        public const int StageWidth = 480;
        public const int StageHeight = 270;

        /// <summary>Hauteur du sol sous les pieds, dans le décor du tirage.</summary>
        public const int StageGround = 240;

        /// <summary>Décor du tirage : le coin de la boutique vu de près, encadré de deux rideaux de théâtre.</summary>
        public static Color[,] Stage()
        {
            var cv = new VolumeCanvas(StageWidth, StageHeight);
            RoomKit.BackWall(cv, StageWidth, 196, C(0.78f, 0.68f, 0.90f), (x, y, c) =>
            {
                if (y > 140) return x % 28 == 0 ? C(0.74f, 0.70f, 0.78f) : x % 28 < 3 ? Color.white : C(0.93f, 0.91f, 0.94f);
                if (y > 131) return y < 134 ? White : C(0.62f, 0.44f, 0.68f);
                int cx = x % 56 - 28, cy = (y + x / 56 % 2 * 28) % 56 - 28, d = cx * cx + cy * cy;
                if (d <= 40) return Mathf.Abs(Mathf.Abs(cx) - 2) < 1 && Mathf.Abs(Mathf.Abs(cy) - 2) < 1 ? Plum : C(0.94f, 0.62f, 0.74f);
                return x / 28 % 2 == 0 ? c : Darker(c, 0.96f);
            }, Plum);
            RoomKit.Floor(cv, StageWidth, StageHeight, 196, C(0.80f, 0.60f, 0.42f), RoomKit.Planks(196, C(0.92f, 0.74f, 0.52f), 20), 0f, 0f,
                new RoomKit.Light(240f, 238f, 150f, C(1f, 0.92f, 0.70f), 0.35f));
            cv.Piece(Ellipse(240f, 243f, 120f, 17f), Rose, 3f, (x, y, c) =>
            {
                float dx = (x - 240f) / 120f, dy = (y - 243f) / 17f, r = Mathf.Sqrt(dx * dx + dy * dy);
                return (int)(r * 6f) % 2 == 0 ? c : White;
            }, 0.9f);

            // Portant garni, à gauche ; paravent de tissus, à droite.
            cv.Piece(Union(Capsule(66f, 78f, 150f, 78f, 2f), Capsule(148f, 78f, 148f, 206f, 2f)), Brass, 2f);
            Color[] cloths = { C(1f, 0.82f, 0.32f), C(0.86f, 0.28f, 0.26f), C(0.22f, 0.30f, 0.62f), C(0.30f, 0.72f, 0.70f) };
            for (int i = 0; i < cloths.Length; i++)
            {
                float cx = 72f + i * 20f;
                int kind = i;
                cv.Piece((x, y) => y > 86 && y < 168 - kind * 6 && Mathf.Abs(x - cx) < (y < 94 ? 4f + (y - 86f) * 0.7f : 9.5f), cloths[i], 6f,
                    (x, y, c) => kind == 1 && y > 104 && y < 112 && (x + y) % 4 < 2 ? White : kind == 2 && (x + y * 2) % 13 == 0 ? White : Mathf.Abs(x - cx) < 1f ? Darker(c, 0.8f) : c);
            }

            for (int i = 0; i < 6; i++)
            {
                Color color = cloths[(i * 3 + 1) % 4];
                cv.Piece(Box(330 + i % 2 * 4, 186 - i * 14, 404 - i % 3 * 5, 200 - i * 14), color, 4f, (x, y, c) => x % 12 == 0 ? Darker(c, 0.84f) : c);
            }

            // Rideaux de théâtre et lambrequin.
            foreach (int side in new[] { 0, 1 })
            {
                System.Func<float, float> from = x => side == 0 ? x : StageWidth - 1 - x;
                cv.Piece((x, y) => from(x) < 46f - Mathf.Sin(Mathf.Clamp01(y / 190f) * Mathf.PI) * 6f + (y > 190f ? (y - 190f) * 0.12f : 0f), C(0.74f, 0.20f, 0.34f), 6f, (x, y, c) =>
                {
                    float fold = Mathf.Sin(x * 0.55f + Mathf.Sin(y * 0.02f));
                    return fold > 0.5f ? Darker(c, 1.16f) : fold < -0.5f ? Darker(c, 0.72f) : c;
                });
                cv.Piece((x, y) => from(x) < 48f && y > 184f && y < 193f, Brass, 3f);
            }

            cv.Piece((x, y) => y < 22f + Mathf.Abs(Mathf.Sin(x * Mathf.PI / 60f)) * 14f, C(0.80f, 0.24f, 0.38f), 5f,
                (x, y, c) => y > 16f + Mathf.Abs(Mathf.Sin(x * Mathf.PI / 60f)) * 14f ? Brass : Mathf.Sin(x * 0.4f) < -0.5f ? Darker(c, 0.8f) : c);
            return cv.Finish(Ink, 0.35f);
        }
    }
}
