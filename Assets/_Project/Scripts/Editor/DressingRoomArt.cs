using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Le dressing, derrière le rideau de la boutique de vêtements (15×9 cases, 32 px par case, y depuis le haut) : un socle par tenue,
    /// à la couleur de sa rareté (douze contre le mur, dix sur l'estrade du milieu), et le grand miroir où l'on remet ses habits.
    /// Aussi le décor du tirage en plein écran (<see cref="Stage"/>).
    /// </summary>
    public static class DressingRoomArt
    {
        public const int Width = 480;
        public const int Height = 288;
        private const int WallBottom = 100;
        public const int Slots = World.ClothesShopBuilding.DressingSlots;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Rose = C(0.94f, 0.46f, 0.60f);
        private static readonly Color Plum = C(0.44f, 0.26f, 0.50f);
        private static readonly Color White = C(0.98f, 0.96f, 0.93f);
        private static readonly Color Wood = C(0.66f, 0.45f, 0.27f);
        private static readonly Color Brass = C(0.92f, 0.74f, 0.34f);
        private static readonly Color Ink = C(0.18f, 0.12f, 0.20f);

        /// <summary>Pieds du mannequin de la place <paramref name="slot"/>, en pixels depuis le haut.</summary>
        public static Vector2 Slot(int slot)
        {
            Vector2 at = World.ClothesShopBuilding.DressingSlot(slot) * VolumeCanvas.PixelsPerUnit;
            return new Vector2(at.x, Height - at.y);
        }

        public static Color[,] Interior(Rarity[] rarities)
        {
            var cv = new VolumeCanvas(Width, Height);
            RoomKit.BackWall(cv, Width, WallBottom, C(0.60f, 0.36f, 0.56f), (x, y, c) =>
            {
                float fold = Mathf.Sin(x * 0.42f);
                return y < 8 ? Darker(c, 0.8f) : fold > 0.6f ? Darker(c, 1.10f) : fold < -0.6f ? Darker(c, 0.86f) : c;   // tenture plissée
            }, Plum);
            RoomKit.Floor(cv, Width, Height, WallBottom, C(0.60f, 0.42f, 0.32f), RoomKit.Planks(WallBottom, C(0.72f, 0.52f, 0.38f)), 0f, 0f,
                new RoomKit.Light(240f, 150f, 80f, C(1f, 0.92f, 0.72f), 0.34f),
                new RoomKit.Light(100f, 150f, 90f, C(1f, 0.86f, 0.66f), 0.20f),
                new RoomKit.Light(380f, 150f, 90f, C(1f, 0.86f, 0.66f), 0.20f),
                new RoomKit.Light(240f, 224f, 130f, C(1f, 0.86f, 0.66f), 0.16f));

            Color edge = C(0.30f, 0.20f, 0.32f);
            cv.Piece(Union(Box(-1, -1, 7, Height + 1), Box(Width - 7, -1, Width + 1, Height + 1), Box(-1, Height - 5, Width + 1, Height + 1)), edge, 2f);

            // Tapis rouge, de la sortie au miroir, sous l'estrade.
            cv.Piece(Box(216, 104, 264, Height - 5), C(0.70f, 0.18f, 0.28f), 2f, (x, y, c) => x < 220 || x > 259 ? Brass : c);

            // Guirlande d'ampoules tout le long du mur.
            for (int x = 14; x < Width - 8; x += 14)
            {
                float y = 13f + Mathf.Abs(Mathf.Sin(x * Mathf.PI / 84f)) * 5f;
                cv.Piece(Ellipse(x, y, 2.6f, 2.8f), x % 28 == 0 ? C(1f, 0.94f, 0.64f) : C(1f, 0.80f, 0.60f), 1.2f, null, 0f);
            }

            // Le grand miroir : cadre doré, verre (le reflet du pêcheur est ajouté par-dessus).
            cv.Piece(Union(Ellipse(240f, 44f, 25f, 24f), Box(215, 44, 265, 112)), Brass, 4f, (x, y, c) => (x + y) % 7 == 0 ? Darker(c, 0.86f) : c);
            cv.Piece(Union(Ellipse(240f, 45f, 20f, 19f), Box(220, 45, 260, 107)), C(0.66f, 0.82f, 0.92f), 1f, (x, y, c) =>
            {
                int d = x + y / 2;
                return d % 41 < 3 || d % 41 == 5 ? Color.Lerp(c, Color.white, 0.5f) : Color.Lerp(c, C(0.78f, 0.70f, 0.86f), (y - 30f) / 90f);
            });
            cv.Piece(Ellipse(240f, 22f, 5f, 5f), Rose, 2.5f);

            // L'estrade du milieu, à deux marches.
            cv.Piece(Box(64, 186, 416, 214), Wood, 3f, (x, y, c) => y > 206 ? Darker(c, 0.72f) : (x * 3 + y * 5) % 29 == 0 ? Darker(c, 0.9f) : c);
            cv.Piece(Box(64, 204, 416, 207), Brass, 1f);

            for (int i = 0; i < Slots; i++)
            {
                Vector2 at = Slot(i);
                Color color = rarities[i].DisplayColor();
                if (i < 12) cv.Piece((x, y) => y > 32f && y < at.y - 2f && Mathf.Abs(x - at.x) < 15f && (y > 44f || Ellipse(at.x, 45f, 15f, 13f)(x, y)), C(0.36f, 0.20f, 0.38f), 2f,
                    (x, y, c) => Color.Lerp(c, C(1f, 0.82f, 0.62f), Mathf.Max(0f, 0.42f - (y - 32f) / 130f)));   // niche éclairée
                cv.Piece(Ellipse(at.x, at.y + 1f, 14f, 5.5f), Darker(color, 0.62f), 2f);
                cv.Piece(Ellipse(at.x, at.y - 1.5f, 13f, 4.6f), color, 2f);
            }

            // Sortie : le rideau relevé, en bas au milieu.
            cv.Piece(Box(214, Height - 13, 266, Height - 3), Rose, 2.5f, (x, y, c) => x % 6 < 2 ? White : c);
            return cv.Finish(Ink, 0.4f);
        }

        /// <summary>Calque animé : une ampoule de la guirlande sur deux brille plus fort, à tour de rôle.</summary>
        public static Color[,] Bulbs(int frame)
        {
            var p = new Color[Width, Height];
            for (int i = 1; i * 14 < Width - 8; i++)
            {
                if (i % 2 != frame % 2) continue;
                float cx = i * 14f, cy = Height - 13f - Mathf.Abs(Mathf.Sin(cx * Mathf.PI / 84f)) * 5f;
                for (int x = (int)cx - 7; x <= cx + 7; x++)
                {
                    for (int y = (int)cy - 7; y <= cy + 7; y++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                        if (d < 7f) p[x, y] = C(1f, 0.94f, 0.66f, d < 2.6f ? 0.9f : d < 4.6f ? 0.32f : 0.14f);
                    }
                }
            }

            return p;
        }

        /// <summary>Forme du verre du miroir (le reflet n'en déborde pas), pivot en bas au milieu.</summary>
        public static Color[,] MirrorMask()
        {
            var p = new Color[40, 81];
            for (int x = 0; x < 40; x++)
            {
                for (int y = 0; y < 81; y++)
                {
                    float dx = (x - 19.5f) / 20f, dy = (y - 62f) / 19f;
                    if (y < 62 || dx * dx + dy * dy < 1f) p[x, y] = Color.white;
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
