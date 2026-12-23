using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Ce qui entoure les habitants des Maldives, en volume (32 px par case) : le jardin de corail d'Aïcha, des boutures accrochées à
    /// des cadres de métal au fond du lagon, qui grandissent commande après commande (<see cref="Garden"/>), la raie manta qui vient
    /// y tourner une fois fini, le tambour de Yassir et le bernard-l'ermite à la noix de coco. Y depuis le haut.
    /// </summary>
    public static class MaldivesVillageArt
    {
        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.05f, 0.16f, 0.20f);
        private static readonly Color Water = C(0.16f, 0.78f, 0.72f);
        private static readonly Color Metal = C(0.62f, 0.60f, 0.54f);
        private static readonly Color Pale = C(0.90f, 0.84f, 0.72f);

        /// <summary>Étapes du jardin : 0 = cadres nus, 4 = récif plein de vie.</summary>
        public const int Stages = 5;
        public const int Frames = 4;
        public const int GardenWidth = 208;
        public const int GardenHeight = 128;

        private static readonly (float X, float Y)[] Domes = { (44f, 50f), (104f, 40f), (164f, 52f), (72f, 92f), (136f, 94f) };
        private static readonly Color[] Tints =
        {
            C(0.96f, 0.46f, 0.56f), C(0.62f, 0.46f, 0.90f), C(1f, 0.70f, 0.24f), C(0.36f, 0.62f, 0.96f), C(0.98f, 0.40f, 0.34f), C(0.66f, 0.86f, 0.34f),
        };

        /// <summary>Le jardin vu à travers l'eau, à l'étape <paramref name="stage"/> ; <paramref name="frame"/> (0 à 3) : la houle.</summary>
        public static Color[,] Garden(int stage, int frame)
        {
            var cv = new VolumeCanvas(GardenWidth, GardenHeight);
            float sway = Mathf.Sin(frame * Mathf.PI * 0.5f);
            for (int d = 0; d < Domes.Length; d++)
            {
                (float x, float y) = Domes[d];
                // Le sable clair autour, puis le cadre : une araignée de fers soudés.
                cv.Piece(Ellipse(x, y + 8f, 30f, 13f), C(0.86f, 0.90f, 0.76f), 0.6f, (px, py, c) => (px * 5 + py * 3) % 23 == 0 ? Darker(c, 0.9f) : c, 0f);
                for (int k = 0; k < 8; k++)
                {
                    float a = k * Mathf.PI / 4f + 0.2f, ex = x + Mathf.Cos(a) * 23f, ey = y + 8f + Mathf.Sin(a) * 9f;
                    cv.Piece(Capsule(x + Mathf.Cos(a) * 9f, y - 6f + Mathf.Sin(a) * 3f, ex, ey, 1f), Metal, 1f, null, 0.2f);
                }

                foreach ((float ry, float rx) in new[] { (-6f, 9f), (1f, 16f) })
                {
                    for (int k = 0; k < 12; k++)
                    {
                        float a = k * Mathf.PI / 6f, b = (k + 1) * Mathf.PI / 6f;
                        cv.Piece(Capsule(x + Mathf.Cos(a) * rx, y + ry + Mathf.Sin(a) * rx * 0.36f, x + Mathf.Cos(b) * rx, y + ry + Mathf.Sin(b) * rx * 0.36f, 0.9f), Metal, 0.9f, null, 0f);
                    }
                }

                if (stage > 0) Corals(cv, x, y, d, stage, sway);
            }

            if (stage >= 3)
            {
                // Entre les cadres, le récif s'étend tout seul : corail cerveau, bénitier aux lèvres bleues, éponges.
                cv.Piece(Ellipse(104f, 72f, 11f, 8f), C(0.80f, 0.72f, 0.34f), 5f, (x, y, c) => Mathf.Sin(x * 0.9f + Mathf.Sin(y * 0.8f) * 2f) > 0.5f ? Darker(c, 0.74f) : c);
                cv.Piece(Ellipse(18f, 82f, 10f, 6f), C(0.70f, 0.64f, 0.54f), 3f);
                cv.Piece(Ellipse(18f, 80f, 8f, 2.6f + sway * 0.4f), C(0.18f, 0.36f, 0.92f), 1.4f, (x, y, c) => (x + y) % 3 == 0 ? C(0.30f, 0.90f, 0.86f) : c);
                foreach (float t in new[] { 184f, 190f, 197f }) cv.Piece(Capsule(t, 96f, t + sway * 0.4f, 82f + (t % 5f), 2.6f), C(0.96f, 0.76f, 0.20f), 2f, (x, y, c) => y < 84f + t % 5f ? Darker(c, 0.6f) : c);
            }

            Color[,] p = Submerge(cv.Finish(Ink, 0.45f), stage >= 2 ? 0.14f : 0.22f, 0.94f);
            var top = new VolumeCanvas(GardenWidth, GardenHeight);
            Fishes(top, stage, frame);
            Paste(p, Submerge(top.Finish(Ink, 0.4f), 0.08f, 0.96f));

            return p;
        }

        /// <summary>À la surface, devant le jardin : la ligne de bouées orange et blanches qui montent et descendent (même taille que <see cref="Garden"/>).</summary>
        public static Color[,] Buoys(int frame)
        {
            var buoys = new VolumeCanvas(GardenWidth, GardenHeight);
            for (int k = 0; k < 15; k++)
            {
                float x = 6f + k * 14f, y = 118f + Mathf.Sin(k * 0.8f + frame * Mathf.PI * 0.5f) * 1.4f;
                if (k < 14) buoys.Piece(Capsule(x, y, x + 14f, 118f + Mathf.Sin((k + 1) * 0.8f + frame * Mathf.PI * 0.5f) * 1.4f, 0.5f), Cream, 0.4f, null, 0f);
                buoys.Piece(Ellipse(x, y, 3.2f, 2.8f), k % 2 == 0 ? C(1f, 0.48f, 0.14f) : Cream, 2.6f);
            }

            return buoys.Finish(Ink, 0.5f);
        }

        private static readonly Color Cream = C(0.98f, 0.96f, 0.90f);

        /// <summary>Les boutures d'un cadre : petites et pâles d'abord, puis hautes et colorées, enfin un bouquet qui cache le métal.</summary>
        private static void Corals(VolumeCanvas cv, float x, float y, int dome, int stage, float sway)
        {
            float grow = stage == 1 ? 0.34f : stage == 2 ? 0.66f : stage == 3 ? 0.88f : 1f;
            float colour = stage == 1 ? 0.3f : stage == 2 ? 0.8f : 1f;
            (float dx, float dy)[] spots =
            {
                (0f, -8f), (-8f, -5f), (8f, -5f), (-15f, 1f), (0f, -1f), (15f, 1f), (-20f, 8f), (-8f, 6f), (8f, 6f), (20f, 8f), (0f, 10f), (-13f, 13f), (13f, 13f),
            };
            for (int i = 0; i < spots.Length; i++)
            {
                if (stage == 1 && i % 2 == 1) continue;
                float cx = x + spots[i].dx, cy = y + spots[i].dy;
                Color tint = Color.Lerp(Pale, Tints[(dome * 2 + i) % Tints.Length], colour);
                Color tip = Color.Lerp(tint, Color.white, 0.55f);
                int kind = (i + dome) % 4;
                if (kind == 3 && stage >= 3)
                {
                    // Anémone : tentacules qui suivent la houle.
                    for (int k = 0; k < 9; k++)
                    {
                        float a = Mathf.PI * (k / 8f), len = 6f * grow;
                        cv.Piece(Capsule(cx, cy, cx - Mathf.Cos(a) * len + sway * 1.4f, cy - 1f - Mathf.Sin(a) * len, 1f), k % 2 == 0 ? tint : tip, 1f);
                    }
                }
                else if (kind == 2 && stage >= 2)
                {
                    // Corail table : un plateau sur un pied.
                    float w = 9f * grow;
                    cv.Piece(Capsule(cx, cy + 1f, cx, cy - 4f * grow, 1.4f), Darker(tint, 0.6f), 1f);
                    cv.Piece(Ellipse(cx, cy - 5f * grow, w, 3.2f * grow), tint, 2f, (px, py, c) => (px * 3 + py * 5) % 7 == 0 ? tip : c);
                }
                else
                {
                    // Corne de cerf : des doigts en éventail, la pointe claire.
                    int fingers = stage == 1 ? 2 : 5;
                    for (int k = 0; k < fingers; k++)
                    {
                        float a = Mathf.PI * (0.22f + 0.56f * (fingers == 1 ? 0.5f : k / (float)(fingers - 1))), len = (9f + (k * 7 + i) % 4) * grow;
                        float ex = cx - Mathf.Cos(a) * len * 0.9f, ey = cy - Mathf.Sin(a) * len;
                        cv.Piece(Capsule(cx, cy, ex, ey, 0.8f + 0.7f * grow), tint, 1.2f);
                        cv.Piece(Ellipse(ex, ey, 0.9f + 0.5f * grow, 0.9f + 0.5f * grow), tip, 0.8f, null, 0f);
                    }
                }
            }
        }

        /// <summary>Les poissons qui reviennent : quelques-uns à la deuxième étape, tout un banc à la fin.</summary>
        private static void Fishes(VolumeCanvas cv, int stage, int frame)
        {
            int count = stage < 2 ? 0 : stage == 2 ? 3 : stage == 3 ? 7 : 13;
            for (int i = 0; i < count; i++)
            {
                float a = i * 2.4f + frame * Mathf.PI * 0.5f, d = i % 2 == 0 ? 1f : -1f;
                float x = 22f + (i * 47) % 168 + Mathf.Cos(a) * 3f, y = 22f + (i * 29) % 78 + Mathf.Sin(a) * 1.5f;
                Color body = i % 3 == 0 ? C(1f, 0.82f, 0.16f) : i % 3 == 1 ? C(1f, 0.46f, 0.12f) : C(0.18f, 0.42f, 0.96f);
                cv.Piece(Union(Ellipse(x, y, 3.6f, 2.2f), Capsule(x - d * 3.4f, y, x - d * 5.4f, y - 1.6f, 0.8f), Capsule(x - d * 3.4f, y, x - d * 5.4f, y + 1.6f, 0.8f)), body, 1.8f,
                    (px, py, c) => i % 3 == 1 && px == (int)x ? Color.white : c);
                cv.Dot((int)(x + d * 2f), (int)(y - 1f), C(0.05f, 0.05f, 0.08f));
            }
        }

        private static Color[,] Submerge(Color[,] p, float tint, float alpha)
        {
            for (int x = 0; x < p.GetLength(0); x++)
            {
                for (int y = 0; y < p.GetLength(1); y++)
                {
                    if (p[x, y].a < 0.01f) continue;
                    Color c = Color.Lerp(p[x, y], Water, tint);
                    c.a = p[x, y].a * alpha;
                    p[x, y] = c;
                }
            }

            return p;
        }

        private static void Paste(Color[,] under, Color[,] over)
        {
            for (int x = 0; x < under.GetLength(0); x++)
            {
                for (int y = 0; y < under.GetLength(1); y++)
                {
                    if (over[x, y].a > 0.01f) under[x, y] = over[x, y];
                }
            }
        }

        public const int MantaWidth = 112;
        public const int MantaHeight = 96;

        /// <summary>Raie manta vue de dessus à travers l'eau, tête vers la droite : grandes ailes en faux qui battent (4 images).</summary>
        public static Color[,] Manta(int frame)
        {
            var cv = new VolumeCanvas(MantaWidth, MantaHeight);
            float beat = Mathf.Sin(frame * Mathf.PI * 0.5f), span = 41f + beat * 4f;
            Color back = C(0.12f, 0.18f, 0.28f), mark = C(0.84f, 0.90f, 0.94f);
            cv.Piece(Capsule(36f, 48f, 6f, 48f + beat * 2f, 0.9f), back, 0.8f);   // la queue, fine
            foreach (float s in new[] { -1f, 1f }) cv.Piece(Capsule(78f, 48f + s * 7f, 90f, 48f + s * 5f, 2f), back, 1.6f);   // les cornes
            cv.Piece((x, y) =>
            {
                float v = Mathf.Abs(y - 48f) / span;
                if (v > 1f) return false;
                float front = Mathf.Lerp(82f, 44f - beat * 3f, Mathf.Pow(v, 1.5f)), rear = Mathf.Lerp(34f, 43f - beat * 3f, Mathf.Sqrt(v));
                return x > rear && x < front;
            }, back, 7f, (x, y, c) =>
            {
                // Deux taches claires d'épaule, en croissant, et des ailes plus claires au bout.
                float v = Mathf.Abs(y + 0.5f - 48f);
                if (v > 9f && v < 23f && Mathf.Abs(x - (69f - v * 0.5f)) < 3.2f - (v - 9f) * 0.1f) return mark;
                return v > 34f ? Darker(c, 1.3f) : c;
            });
            return Submerge(cv.Finish(Ink, 0.4f), 0.24f, 0.82f);
        }

        public const int DrumWidth = 40;
        public const int DrumHeight = 40;

        /// <summary>
        /// Le tambour « bodu beru » de Yassir, en bois de cocotier, peau claire et cordes : les mains frappent tour à tour
        /// (<paramref name="frame"/> 0 à 3), à poser devant lui ; -1 : le tambour seul.
        /// </summary>
        public static Color[,] Drum(int frame, Color skin)
        {
            var cv = new VolumeCanvas(DrumWidth, DrumHeight);
            cv.Piece((x, y) => y > 12f && y < 36f && Mathf.Abs(x - 20f) < 11f + Mathf.Sin((y - 12f) / 24f * Mathf.PI) * 2.6f, C(0.60f, 0.34f, 0.18f), 5f, (x, y, c) =>
            {
                if (y >= 23 && y <= 26) return (x + y) % 4 < 2 ? C(0.96f, 0.86f, 0.40f) : C(0.86f, 0.22f, 0.20f);   // la bande peinte
                return (x + (y < 24 ? y : -y) + 80) % 8 == 0 ? Cream : c;   // les cordes tendues en zigzag
            });
            cv.Piece(Ellipse(20f, 12.5f, 12f, 4.6f), C(0.46f, 0.26f, 0.14f), 1.5f);
            cv.Piece(Ellipse(20f, 11.8f, 10.4f, 3.6f), C(0.95f, 0.88f, 0.72f), 1f, (x, y, c) => Ellipse(20f, 11.8f, 4f, 1.4f)(x, y) ? Darker(c, 0.86f) : c);
            if (frame >= 0)
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    bool hit = frame == (s < 0 ? 0 : 2);
                    cv.Piece(Ellipse(20f + s * 5.5f, hit ? 11f : 5.5f, 2.6f, 2f), skin, 1.6f);
                }
            }

            return cv.Finish(C(0.16f, 0.09f, 0.06f), 0.5f);
        }

        public const int CrabWidth = 36;
        public const int CrabHeight = 28;

        /// <summary>Le bernard-l'ermite qui a choisi une demi-noix de coco pour maison (4 images de marche, vers la droite ; -1 : rentré sous sa noix).</summary>
        public static Color[,] CoconutCrab(int frame)
        {
            var cv = new VolumeCanvas(CrabWidth, CrabHeight);
            Color red = C(0.92f, 0.38f, 0.26f);
            float step = Mathf.Sin(frame * Mathf.PI * 0.5f), bob = frame < 0 ? 4f : frame % 2 == 0 ? 0f : -1f;
            if (frame >= 0)
            {
                for (int k = 0; k < 4; k++)
                {
                    float x = 13f + k * 4.4f, lift = (k % 2 == 0 ? step : -step) * 1.6f;
                    cv.Piece(Capsule(x, 20f + bob, x + 1.5f + lift, 25f, 1.1f), Darker(red, k % 2 == 0 ? 1f : 0.8f), 1f);
                }

                cv.Piece(Ellipse(25f, 18.5f + bob, 5f, 4f), red, 3f);
                cv.Piece(Union(Capsule(28f, 19f + bob, 31f, 21f + bob, 1.4f), Ellipse(32f, 20.5f + bob, 2.6f, 2.2f)), red, 2f);
                foreach (float e in new[] { 26f, 29f })
                {
                    cv.Piece(Capsule(e, 16f + bob, e + 0.6f, 11.5f + bob, 0.6f), red, 0.5f);
                    cv.Piece(Ellipse(e + 0.6f, 11f + bob, 1.5f, 1.5f), C(0.06f, 0.06f, 0.08f), 0.6f, (x, y, c) => x == (int)e && y == (int)(10f + bob) ? Color.white : c);
                }
            }

            // La noix : dôme brun fibreux, bord de chair blanche.
            cv.Piece((x, y) => Ellipse(14f, 18f + bob, 11.5f, 13f)(x, y) && y < 19f + bob, C(0.46f, 0.29f, 0.16f), 5f, (x, y, c) => (x * 5 + y * 3) % 9 == 0 ? Darker(c, 0.7f) : (x * 3 + y * 7) % 13 == 0 ? Darker(c, 1.3f) : c);
            cv.Piece(Box(3f, 18f + bob, 25f, 20.5f + bob), Cream, 1f);
            return cv.Finish(C(0.14f, 0.08f, 0.06f), 0.5f);
        }
    }
}
