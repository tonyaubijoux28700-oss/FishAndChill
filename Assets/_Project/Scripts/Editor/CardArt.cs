using FishAndChill.Collection;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les cartes à collectionner (72×100 px, y depuis le haut) : un cadre par rareté (<see cref="CardRarity"/>) avec
    /// sa fenêtre déjà peinte (eau claire, eau profonde, abysses pour les légendes), le dos des cartes, le reflet des
    /// cartes brillantes et le booster. Le dessin de l'espèce, son nom et ses lignes sont posés par-dessus en jeu
    /// (<see cref="CardLayout"/> donne les emplacements).
    /// </summary>
    public static class CardArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Paper = C(0.97f, 0.94f, 0.84f);
        private static readonly Color Ink = C(0.10f, 0.08f, 0.12f);
        private static readonly Color Gold = C(0.94f, 0.76f, 0.30f);

        public const int Width = CardLayout.Width;
        public const int Height = CardLayout.Height;

        private static Color FrameColor(CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Common: return C(0.74f, 0.76f, 0.80f);
                case CardRarity.Uncommon: return C(0.38f, 0.74f, 0.44f);
                case CardRarity.Rare: return C(0.34f, 0.58f, 0.94f);
                case CardRarity.Epic: return C(0.62f, 0.38f, 0.88f);
                case CardRarity.Legendary: return C(0.96f, 0.76f, 0.26f);
                default: return C(0.16f, 0.10f, 0.12f);
            }
        }

        private static bool Rounded(float x, float y, float x0, float y0, float x1, float y1, float r)
        {
            if (x <= x0 || x >= x1 || y <= y0 || y >= y1) return false;
            float cx = Mathf.Clamp(x, x0 + r, x1 - r), cy = Mathf.Clamp(y, y0 + r, y1 - r);
            return (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r;
        }

        /// <summary>Le cadre d'une rareté, fenêtre comprise (sans l'espèce ni les textes).</summary>
        public static Color[,] Frame(CardRarity rarity)
        {
            var cv = new VolumeCanvas(Width, Height);
            Color frame = FrameColor(rarity);
            bool legend = rarity == CardRarity.Legend;
            RectInt art = CardLayout.Art, name = CardLayout.Name, info = CardLayout.Info;

            // Bord de couleur arrondi, filet clair à l'intérieur.
            cv.Piece((x, y) => Rounded(x, y, 0, 0, Width, Height, 5f), frame, 2.5f,
                (x, y, c) =>
                {
                    if (legend) return (x * 7 + y * 3) % 11 == 0 ? C(0.40f, 0.08f, 0.10f) : c;
                    return (x + y) % 9 == 0 ? Color.Lerp(c, Color.white, 0.18f) : c;
                });
            Color inner = legend ? C(0.22f, 0.14f, 0.16f) : Color.Lerp(frame, Paper, 0.72f);
            cv.Piece((x, y) => Rounded(x, y, 3, 3, Width - 3, Height - 3, 3f), inner, 1.2f);

            // Plaque du nom.
            Color plate = legend ? C(0.12f, 0.06f, 0.08f) : Paper;
            cv.Piece(Box(name.xMin, name.yMin, name.xMax, name.yMax), plate, 1.5f);

            // Fenêtre : eau claire (communes), plus profonde avec la rareté, abysses rougeoyants pour les légendes.
            Color top = legend ? C(0.30f, 0.06f, 0.08f) : Color.Lerp(C(0.62f, 0.86f, 0.96f), C(0.26f, 0.40f, 0.78f), (int)rarity / 5f);
            Color bottom = legend ? C(0.04f, 0.02f, 0.06f) : Color.Lerp(C(0.30f, 0.58f, 0.86f), C(0.10f, 0.14f, 0.40f), (int)rarity / 5f);
            cv.Piece(Box(art.xMin - 1, art.yMin - 1, art.xMax + 1, art.yMax + 1), legend ? Gold : Darker(frame, 0.7f), 1f);
            cv.Piece(Box(art.xMin, art.yMin, art.xMax, art.yMax), top, 0.6f,
                (x, y, c) =>
                {
                    float t = (y - art.yMin) / (float)art.height;
                    Color w = Color.Lerp(top, bottom, t);
                    if (legend)
                    {
                        // Lueur rouge au centre des abysses, pour que la bête sombre s'en détache.
                        float u = (x - art.center.x) / (art.width * 0.5f), v = (y - art.center.y) / (art.height * 0.5f);
                        w = Color.Lerp(C(0.78f, 0.30f, 0.22f), C(0.06f, 0.02f, 0.05f), Mathf.Clamp01(Mathf.Sqrt(u * u + v * v) * 0.95f));
                    }
                    if (!legend && ((x * 3 + y * 7) % 29 == 0) && t < 0.6f) w = Color.Lerp(w, Color.white, 0.35f);   // reflets
                    if (legend && (x * 5 + y * 11) % 37 == 0) w = Color.Lerp(w, C(0.90f, 0.30f, 0.20f), 0.5f);       // braises
                    if (y > art.yMax - 4 && ((x / 3 + y) % 4 == 0)) w = legend ? C(0.20f, 0.14f, 0.16f) : C(0.84f, 0.76f, 0.56f);   // fond de sable / de roche
                    return w;
                }, 0f, 0.9f);

            // Plaque des informations (zone, taille), lignes gravées.
            cv.Piece(Box(info.xMin, info.yMin, info.xMax, info.yMax), plate, 1.2f,
                (x, y, c) => y == info.yMin + info.height / 2 && x > info.xMin + 3 && x < info.xMax - 3 ? Darker(c, 0.88f) : c);

            // Pierres de rareté en bas : une par rang (6 rubis pour une légende).
            int gems = (int)rarity + 1;
            float spacing = 7f, start = Width * 0.5f - (gems - 1) * spacing * 0.5f;
            for (int i = 0; i < gems; i++)
            {
                float gx = start + i * spacing, gy = CardLayout.GemsY;
                cv.Piece((x, y) => Mathf.Abs(x - gx) + Mathf.Abs(y - gy) < 3.2f, legend ? C(0.86f, 0.16f, 0.18f) : Color.Lerp(frame, Color.white, 0.3f), 2f);
            }

            // Légende : griffes dorées aux quatre coins.
            if (legend)
            {
                foreach ((float cx, float cy, float sx, float sy) in new[] { (5f, 5f, 1f, 1f), (Width - 5f, 5f, -1f, 1f), (5f, Height - 5f, 1f, -1f), (Width - 5f, Height - 5f, -1f, -1f) })
                {
                    cv.Piece(Union(Capsule(cx, cy, cx + sx * 9f, cy + sy * 2f, 1.3f), Capsule(cx, cy, cx + sx * 2f, cy + sy * 9f, 1.3f), Ellipse(cx, cy, 2.6f, 2.6f)), Gold, 2f);
                }
            }

            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Dos des cartes : bleu nuit, losanges dorés, poisson au centre dans un médaillon.</summary>
        public static Color[,] Back()
        {
            var cv = new VolumeCanvas(Width, Height);
            Color night = C(0.16f, 0.20f, 0.40f);
            cv.Piece((x, y) => Rounded(x, y, 0, 0, Width, Height, 5f), Gold, 2.5f);
            cv.Piece((x, y) => Rounded(x, y, 3, 3, Width - 3, Height - 3, 3f), night, 1.5f,
                (x, y, c) => ((x + y) % 10 == 0 || (x - y + 200) % 10 == 0) ? Darker(Gold, 0.7f) : c);
            cv.Piece(Ellipse(Width * 0.5f, Height * 0.5f, 20f, 20f), Gold, 3f);
            cv.Piece(Ellipse(Width * 0.5f, Height * 0.5f, 17f, 17f), C(0.24f, 0.30f, 0.56f), 2f);
            float fx = Width * 0.5f - 3f, fy = Height * 0.5f;
            cv.Piece(Union(Ellipse(fx, fy, 9f, 5f), (x, y) => x > fx + 7f && x < fx + 14f && Mathf.Abs(y - fy) < (x - fx - 7f) * 0.8f), Paper, 2.5f);
            cv.Dot((int)(fx - 5f), (int)fy - 1, Ink);
            return cv.Finish(Ink, 0.5f);
        }

        /// <summary>Reflet des cartes brillantes : bande arc-en-ciel en diagonale et étincelles (glissé sur la carte en jeu).</summary>
        public static Color[,] Shine()
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    float d = (x + (Height - 1 - y) * 0.6f) / (Width + Height * 0.6f);   // 0 en haut à gauche, 1 en bas à droite
                    float band = Mathf.Clamp01(1f - Mathf.Abs(d - 0.5f) / 0.16f);
                    Color hue = Color.HSVToRGB(Mathf.Repeat(d * 2.2f, 1f), 0.55f, 1f);
                    p[x, y] = new Color(hue.r, hue.g, hue.b, band * 0.55f);
                }
            }

            foreach ((int sx, int sy) in new[] { (14, 80), (52, 30), (60, 70), (24, 20), (40, 58) })
            {
                for (int i = -2; i <= 2; i++)
                {
                    Set(p, sx + i, sy, Color.white, 1f - Mathf.Abs(i) * 0.3f);
                    Set(p, sx, sy + i, Color.white, 1f - Mathf.Abs(i) * 0.3f);
                }
            }

            return p;
        }

        public const int GlowWidth = 48;
        public const int GlowHeight = 64;

        /// <summary>Halo blanc très doux (rectangle aux bords fondus), teinté en jeu de la couleur de la rareté.</summary>
        public static Color[,] Glow()
        {
            var p = new Color[GlowWidth, GlowHeight];
            for (int x = 0; x < GlowWidth; x++)
            {
                for (int y = 0; y < GlowHeight; y++)
                {
                    float dx = Mathf.Max(0f, Mathf.Abs(x + 0.5f - GlowWidth * 0.5f) - GlowWidth * 0.30f) / (GlowWidth * 0.20f);
                    float dy = Mathf.Max(0f, Mathf.Abs(y + 0.5f - GlowHeight * 0.5f) - GlowHeight * 0.32f) / (GlowHeight * 0.18f);
                    float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    p[x, y] = new Color(1f, 1f, 1f, a * a);
                }
            }

            return p;
        }

        private static void Set(Color[,] p, int x, int y, Color c, float a)
        {
            if (x < 0 || y < 0 || x >= p.GetLength(0) || y >= p.GetLength(1)) return;
            p[x, y] = new Color(c.r, c.g, c.b, Mathf.Max(p[x, y].a, a));
        }

        public const int BoosterWidth = 56;
        public const int BoosterHeight = 80;

        /// <summary>Un booster de 3 cartes (une des trois sortes) : sachet métallisé, bords sertis, grand poisson et trois cartes en éventail.</summary>
        public static Color[,] Booster(int kind = 0)
        {
            // 0 : lagon (bleu, poisson doré) ; 1 : profondeurs (violet, poisson d'argent, étoiles) ;
            // 2 : abysses (noir et rouge, bords dorés, poisson doré à l'oeil rouge, lueurs de braise).
            kind = Mathf.Clamp(kind, 0, 2);
            Color foil = new[] { C(0.22f, 0.36f, 0.72f), C(0.44f, 0.26f, 0.66f), C(0.16f, 0.08f, 0.10f) }[kind];
            Color top = new[] { C(0.36f, 0.62f, 0.94f), C(0.66f, 0.46f, 0.90f), C(0.46f, 0.10f, 0.10f) }[kind];
            Color bottom = new[] { C(0.12f, 0.14f, 0.38f), C(0.14f, 0.08f, 0.30f), C(0.04f, 0.02f, 0.04f) }[kind];
            Color wave = new[] { C(0.60f, 0.86f, 0.98f), C(0.84f, 0.70f, 1.00f), C(0.90f, 0.36f, 0.22f) }[kind];
            Color crimpTint = kind == 2 ? Gold : Color.white;
            Color fish = kind == 1 ? C(0.86f, 0.90f, 0.98f) : Gold;
            Color badge = new[] { C(0.88f, 0.30f, 0.30f), Gold, C(0.80f, 0.12f, 0.12f) }[kind];

            var cv = new VolumeCanvas(BoosterWidth, BoosterHeight);
            cv.Piece(Box(2, 2, BoosterWidth - 2, BoosterHeight - 2), foil, 3f,
                (x, y, c) =>
                {
                    bool crimp = y < 9 || y > BoosterHeight - 10;
                    if (crimp) return x % 3 == 0 ? Darker(Color.Lerp(c, crimpTint, 0.4f), 0.7f) : Color.Lerp(c, crimpTint, 0.45f);
                    Color body = Color.Lerp(top, bottom, (y - 9f) / (BoosterHeight - 19f));
                    if (Mathf.Abs((x - y * 0.5f) % 18f) < 1.5f) body = Color.Lerp(body, Color.white, kind == 2 ? 0.12f : 0.25f);   // reflet métallisé
                    if (y > 54 && y < 58 + Mathf.Sin(x * 0.4f) * 1.5f) body = Color.Lerp(body, wave, 0.5f);                             // vague
                    if (kind == 1 && (x * 7 + y * 13) % 53 == 0) body = C(1f, 0.96f, 0.80f);                                         // étoiles
                    if (kind == 2 && (x * 5 + y * 11) % 41 == 0 && y > 36) body = C(1f, 0.50f, 0.22f);                              // braises
                    return body;
                });

            // Trois cartes en éventail (pour les abysses : épique, légende, légendaire).
            Color[][] fans =
            {
                new[] { C(0.38f, 0.74f, 0.44f), C(0.88f, 0.30f, 0.30f), C(0.34f, 0.58f, 0.94f) },
                new[] { C(0.34f, 0.58f, 0.94f), C(0.62f, 0.38f, 0.88f), Gold },
                new[] { C(0.62f, 0.38f, 0.88f), C(0.16f, 0.10f, 0.12f), Gold },
            };
            for (int i = 0; i < 3; i++)
            {
                float cx = 18f + i * 10f;
                cv.Piece(Box(cx - 6, 14 + Mathf.Abs(i - 1) * 3, cx + 6, 34), Paper, 2f);
                cv.Piece(Box(cx - 4, 16 + Mathf.Abs(i - 1) * 3, cx + 4, 26), fans[kind][i], 1.5f,
                    (x, y, c) => kind == 2 && i == 1 && Mathf.Abs(x - cx) + Mathf.Abs(y - 21f) < 2.5f ? C(0.86f, 0.16f, 0.18f) : c);
            }

            // Grand poisson (doré, d'argent pour les profondeurs).
            cv.Piece(Union(Ellipse(26f, 44f, 13f, 7f), (x, y) => x > 37f && x < 47f && Mathf.Abs(y - 44f) < (x - 37f) * 0.8f), fish, 3f,
                (x, y, c) => x < 22 && x > 18 ? Darker(c, 0.85f) : c);
            cv.Dot(18, 42, kind == 2 ? C(0.95f, 0.15f, 0.12f) : Ink);

            // Le « 3 » en bas, dans une pastille (cerclée d'or pour les abysses).
            if (kind == 2) cv.Piece(Ellipse(28f, 64f, 8.5f, 8.5f), Gold, 2.5f);
            cv.Piece(Ellipse(28f, 64f, 7f, 7f), badge, 2.5f,
                (x, y, c) => ((y == 61 || y == 64 || y == 67) && x > 25 && x < 31) || (x == 30 && y > 60 && y < 68) ? (kind == 1 ? Ink : Paper) : c);

            return cv.Finish(Ink, 0.5f);
        }
    }
}
