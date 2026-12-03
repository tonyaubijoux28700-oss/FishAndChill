using System;
using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les dix trésors enterrés (un par zone), le coffre, la pelle du cartographe et le leurre de légende : objets
    /// anciens ou mythiques dessinés en volume, 40 × 40 px (y depuis le haut pendant le dessin). Dessins originaux.
    /// </summary>
    public static class TreasureArt
    {
        public const int Size = 40;

        private static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static readonly Color Ink = C(0.10f, 0.07f, 0.05f);
        private static readonly Color Gold = C(0.93f, 0.72f, 0.24f);
        private static readonly Color Silver = C(0.78f, 0.80f, 0.84f);
        private static readonly Color Wood = C(0.52f, 0.32f, 0.16f);

        private static Func<float, float, bool> Ring(float cx, float cy, float r0, float r1)
            => (x, y) => { float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)); return d >= r0 && d <= r1; };

        private static float Hash(int x, int y, int s) => Mathf.Repeat(Mathf.Sin(x * 12.9898f + y * 78.233f + s * 37.719f) * 43758.547f, 1f);

        private static Color Hammered(int x, int y, Color c) => Mathf.PerlinNoise(x * 0.4f, y * 0.4f) > 0.62f ? C(1f, 0.88f, 0.46f) : c;

        /// <summary>Le dessin d'un trésor selon sa place dans la collection (ordre de <c>TreasureLore</c>).</summary>
        public static Color[,] Treasure(int index)
        {
            switch (index)
            {
                case 0: return TikiPendant();
                case 1: return SilverCoin();
                case 2: return YaraScale();
                case 3: return JorogumoEgg();
                case 4: return PrehistoricCoral();
                case 5: return GoldDust();
                case 6: return MonsterSkull();
                case 7: return HardangerFiddle();
                case 8: return DragonTail();
                default: return FrozenFossil();
            }
        }

        /// <summary>Pendentif tiki en or : petit dieu trapu à grosse tête, yeux immenses, mains sur le ventre, pendu à un cordon.</summary>
        public static Color[,] TikiPendant()
        {
            var cv = new VolumeCanvas(Size, Size);
            cv.Piece(Capsule(9f, 0f, 17f, 5f, 0.8f), C(0.40f, 0.24f, 0.12f), 1f);
            cv.Piece(Capsule(31f, 0f, 23f, 5f, 0.8f), C(0.40f, 0.24f, 0.12f), 1f);
            cv.Piece(Ring(20f, 5f, 1.4f, 3f), Gold, 1.5f);
            // Corps trapu, jambes fléchies, puis la grosse tête par-dessus.
            cv.Piece(Union(Ellipse(20f, 28f, 8f, 6.5f), Capsule(15f, 31f, 14f, 37f, 2.4f), Capsule(25f, 31f, 26f, 37f, 2.4f)), Gold, 4f, Hammered);
            cv.Piece(Ellipse(20f, 16f, 10f, 9f), Gold, 5f, (x, y, c) => y < 9.5f && Mathf.Repeat(x * 0.5f, 1f) < 0.3f ? C(0.70f, 0.48f, 0.12f) : Hammered(x, y, c));
            // Les yeux immenses, cerclés, et la bouche large.
            foreach (float ex in new[] { 15.5f, 24.5f })
            {
                cv.Piece(Ellipse(ex, 15f, 3.6f, 3.2f), C(0.62f, 0.40f, 0.08f), 1.5f);
                cv.Piece(Ellipse(ex, 15f, 1.6f, 1.6f), C(0.20f, 0.10f, 0.02f), 1f);
            }

            cv.Piece(Ellipse(20f, 21.5f, 5.5f, 1.6f), C(0.30f, 0.16f, 0.04f), 1f, (x, y, c) => Mathf.Repeat(x, 2f) < 0.7f && y < 21.5f ? C(0.96f, 0.86f, 0.50f) : c);
            // Les mains posées sur le ventre.
            cv.Piece(Capsule(13.5f, 27f, 19f, 28.5f, 1.5f), Gold, 1.5f, Hammered);
            cv.Piece(Capsule(26.5f, 27f, 21f, 28.5f, 1.5f), Gold, 1.5f, Hammered);
            return cv.Finish(C(0.28f, 0.16f, 0.04f));
        }

        /// <summary>Écu français en argent : coq en relief, grènetis sur le bord, métal usé.</summary>
        public static Color[,] SilverCoin()
        {
            var cv = new VolumeCanvas(Size, Size);
            cv.Piece(Ellipse(20f, 20f, 16f, 16f), Silver, 4f, (x, y, c) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(20f, 20f));
                float ang = Mathf.Atan2(y - 20f, x - 20f) * 30f / Mathf.PI;
                if (d > 13f && d < 14.6f && Mathf.Repeat(ang, 1f) < 0.5f) return C(0.56f, 0.58f, 0.62f);   // grènetis
                return Hash(x, y, 5) > 0.93f ? VolumeCanvas.Darker(c, 0.85f) : c;                             // usure
            });
            Color relief = C(0.90f, 0.92f, 0.95f);
            // Le coq : queue en panache, corps, cou dressé, crête, pattes.
            for (int i = 0; i < 3; i++) cv.Piece(Capsule(15f, 21f, 8.5f + i * 1.5f, 11f + i * 2.5f, 1.4f), relief, 1.2f);
            cv.Piece(Ellipse(19f, 22f, 6f, 4.2f), relief, 2f);
            cv.Piece(Capsule(23f, 20f, 24.5f, 13f, 2f), relief, 1.5f);
            cv.Piece(Ellipse(25f, 12.5f, 2.4f, 2f), relief, 1.5f);
            cv.Piece(Capsule(24f, 10f, 26f, 9.5f, 1f), relief, 1f);
            cv.Piece((x, y) => x > 27f && x < 29.5f && Mathf.Abs(y - 12.5f) < (29.5f - x) * 0.4f, relief, 1f);
            cv.Piece(Capsule(18f, 26f, 17f, 30f, 0.7f), relief, 1f);
            cv.Piece(Capsule(21f, 26f, 22f, 30f, 0.7f), relief, 1f);
            cv.Dot(25, 12, C(0.30f, 0.32f, 0.36f));
            return cv.Finish(C(0.20f, 0.22f, 0.26f));
        }

        /// <summary>Écaille de Yara, la sirène d'Amazonie : grande écaille en goutte, stries de croissance, reflets qui changent de couleur.</summary>
        public static Color[,] YaraScale()
        {
            var cv = new VolumeCanvas(Size, Size);
            cv.Piece((x, y) => Ellipse(20f, 16f, 14f, 13f)(x, y) || (y >= 16f && y < 37f && Mathf.Abs(x - 20f) < (37f - y) * 0.68f), C(0.30f, 0.72f, 0.66f), 5f, (x, y, c) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(20f, 37f));
                float ang = Mathf.Atan2(y - 37f, x - 20f);
                float hue = Mathf.Repeat(0.42f + ang * 0.12f + y * 0.006f, 1f);
                Color col = Color.Lerp(c, Color.HSVToRGB(hue, 0.55f, 0.95f), 0.55f);
                if (Mathf.Repeat(d * 0.4f, 1f) < 0.16f) col = VolumeCanvas.Darker(col, 0.8f);                     // stries de croissance
                if (y < 12f && Mathf.PerlinNoise(x * 0.3f, y * 0.3f) > 0.55f) col = Color.Lerp(col, C(1f, 0.86f, 0.92f), 0.5f);   // reflet rose
                return col;
            });
            cv.Dot(14, 9, Color.white);
            cv.Dot(15, 8, Color.white);
            return cv.Finish(C(0.06f, 0.20f, 0.20f));
        }

        /// <summary>Oeuf de la Jorogumo : cocon de soie dorée suspendu à son fil, fils de toile autour, une ombre d'araignée qui luit dedans.</summary>
        public static Color[,] JorogumoEgg()
        {
            var cv = new VolumeCanvas(Size, Size);
            Color silk = C(0.96f, 0.90f, 0.72f);
            // Fils de toile tendus autour du cocon.
            cv.Piece(Capsule(20f, 0f, 20f, 9f, 0.5f), C(0.92f, 0.90f, 0.84f), 0.5f);
            cv.Piece(Capsule(6f, 6f, 13f, 14f, 0.4f), C(0.86f, 0.84f, 0.80f), 0.5f);
            cv.Piece(Capsule(35f, 9f, 28f, 15f, 0.4f), C(0.86f, 0.84f, 0.80f), 0.5f);
            cv.Piece(Capsule(5f, 33f, 11f, 29f, 0.4f), C(0.86f, 0.84f, 0.80f), 0.5f);
            cv.Piece(Ellipse(20f, 22f, 11f, 13.5f), silk, 6f, (x, y, c) =>
            {
                float dx = x - 20f, dy = y - 23f;
                // L'araignée dans le cocon : corps et huit pattes, à peine visibles.
                bool body = Ellipse(20f, 21f, 2.2f, 2.8f)(x, y) || Ellipse(20f, 25.5f, 3f, 3.4f)(x, y);
                bool legs = false;
                for (int i = 0; i < 4 && !legs; i++)
                {
                    float ly = 19.5f + i * 1.6f, reach = 7f - Mathf.Abs(i - 1.5f);
                    legs = Mathf.Abs(dy + 23f - ly - Mathf.Abs(dx) * (i < 2 ? -0.35f : 0.35f)) < 0.5f && Mathf.Abs(dx) > 2f && Mathf.Abs(dx) < reach;
                }

                Color col = Color.Lerp(c, C(1f, 0.80f, 0.36f), Mathf.Clamp01(1f - (dx * dx + dy * dy) / 70f) * 0.6f);   // lueur au cœur
                if (body || legs) col = Color.Lerp(col, C(0.30f, 0.18f, 0.08f), 0.45f);
                if (Mathf.Abs(Mathf.Repeat(x * 0.6f - y * 0.35f, 2.2f) - 1.1f) < 0.18f) col = Color.Lerp(col, Color.white, 0.5f);   // fibres de soie
                return col;
            });
            return cv.Finish(C(0.42f, 0.32f, 0.16f));
        }

        /// <summary>Corail préhistorique : une branche de corail changée en pierre rose et beige, criblée de pores, sur son socle de roche.</summary>
        public static Color[,] PrehistoricCoral()
        {
            var cv = new VolumeCanvas(Size, Size);
            cv.Piece(Ellipse(20f, 34f, 14f, 4.5f), C(0.46f, 0.42f, 0.38f), 3f, (x, y, c) => Hash(x, y, 9) > 0.8f ? VolumeCanvas.Darker(c, 0.8f) : c);
            Color stone = C(0.86f, 0.70f, 0.62f);
            Color Pores(int x, int y, Color c) => Hash(x, y, 4) > 0.86f ? C(0.50f, 0.36f, 0.32f) : Mathf.Repeat(y * 0.5f, 1f) < 0.15f ? VolumeCanvas.Darker(c, 0.88f) : c;
            float[,] branches =
            {
                { 20f, 33f, 20f, 22f, 3.4f }, { 20f, 25f, 12f, 15f, 2.6f }, { 12f, 15f, 9f, 6f, 2f }, { 12.5f, 17f, 16.5f, 8f, 1.8f },
                { 20f, 22f, 28f, 13f, 2.6f }, { 28f, 13f, 31f, 4.5f, 2f }, { 26f, 16f, 23f, 7f, 1.7f }, { 20f, 22f, 20.5f, 11f, 2f },
            };
            for (int i = 0; i < branches.GetLength(0); i++)
            {
                cv.Piece(Capsule(branches[i, 0], branches[i, 1], branches[i, 2], branches[i, 3], branches[i, 4]), stone, 2.5f, Pores);
            }

            return cv.Finish(C(0.30f, 0.20f, 0.18f));
        }

        /// <summary>Poudre d'or : une fiole de verre bouchée de cire rouge, à moitié pleine d'or fin qui scintille, cordelette au col.</summary>
        public static Color[,] GoldDust()
        {
            var cv = new VolumeCanvas(Size, Size);
            Color glass = C(0.78f, 0.88f, 0.92f);
            cv.Piece(Union(Ellipse(20f, 27f, 10.5f, 9.5f), Box(16.5f, 10f, 23.5f, 20f)), glass, 3f, (x, y, c) =>
            {
                if (y > 25f + Mathf.Sin(x * 0.7f) * 0.6f)
                {
                    Color gold = Hash(x, y, 1) > 0.82f ? C(1f, 0.94f, 0.62f) : Hash(x, y, 2) > 0.6f ? C(0.82f, 0.58f, 0.16f) : Gold;
                    return Color.Lerp(gold, c, 0.15f);
                }

                return x > 13f && x < 15f && y > 20f ? Color.white : c;   // reflet sur le verre
            });
            cv.Piece(Box(15.5f, 5f, 24.5f, 11f), C(0.70f, 0.14f, 0.12f), 2f);   // cachet de cire
            cv.Piece(Capsule(15.5f, 14f, 24.5f, 14f, 0.9f), C(0.56f, 0.38f, 0.18f), 1f);
            cv.Piece(Capsule(24f, 14f, 27f, 19f, 0.7f), C(0.56f, 0.38f, 0.18f), 1f);
            cv.Dot(8, 37, Gold);
            cv.Dot(31, 37, Gold);
            cv.Dot(33, 36, C(1f, 0.94f, 0.62f));
            return cv.Finish(C(0.22f, 0.26f, 0.30f));
        }

        /// <summary>Crâne de monstre, vu de profil : crâne bas à crête d'épines, long museau, orbite noire, crocs qui dépassent.</summary>
        public static Color[,] MonsterSkull()
        {
            var cv = new VolumeCanvas(Size, Size);
            Color bone = C(0.86f, 0.80f, 0.66f);
            Color Cracked(int x, int y, Color c)
            {
                if (Mathf.Abs(Mathf.PerlinNoise(x * 0.25f, y * 0.25f) - 0.5f) < 0.02f) return C(0.40f, 0.32f, 0.22f);
                return Hash(x, y, 8) > 0.9f ? VolumeCanvas.Darker(c, 0.85f) : c;
            }

            // Épines de la crête, puis la mâchoire du bas, le crâne et le museau.
            cv.Piece(Union(Capsule(9f, 12f, 3f, 4f, 1.6f), Capsule(14f, 9f, 13f, 1.5f, 1.6f), Capsule(19f, 9f, 22f, 3f, 1.3f)), bone, 2f, Cracked);
            cv.Piece(Capsule(12f, 29f, 33f, 30f, 2.6f), C(0.80f, 0.74f, 0.60f), 2.5f, Cracked);
            cv.Piece(Union(Ellipse(14f, 17f, 10.5f, 9f), Capsule(18f, 21f, 36f, 23f, 4.6f)), bone, 5f, Cracked);
            cv.Piece(Ellipse(17f, 15.5f, 4f, 3.6f), C(0.08f, 0.05f, 0.04f), 2f);
            cv.Piece(Ellipse(17.5f, 15.5f, 1.2f, 1.2f), C(0.60f, 0.20f, 0.10f), 1f);   // une braise au fond de l'orbite
            cv.Piece(Ellipse(34f, 20.5f, 1.2f, 0.9f), C(0.10f, 0.06f, 0.04f), 1f);
            // Crocs du haut, vers le bas, et du bas, vers le haut.
            foreach (float fx in new[] { 22f, 27f, 32f })
            {
                cv.Piece((x, y) => y > 26f && y < 32f && Mathf.Abs(x - fx) < (32f - y) * 0.28f, C(0.96f, 0.94f, 0.86f), 1f);
            }

            foreach (float fx in new[] { 19.5f, 24.5f, 29.5f })
            {
                cv.Piece((x, y) => y > 22f && y < 28f && Mathf.Abs(x - fx) < (y - 22f) * 0.24f, C(0.96f, 0.94f, 0.86f), 1f);
            }

            return cv.Finish(C(0.22f, 0.16f, 0.10f));
        }

        /// <summary>
        /// Violon Hardanger du Fossegrim, posé en biais : bois peint d'arabesques noires, touche incrustée de nacre,
        /// volute en tête de dragon, cordes doubles (celles du dessous vibrent toutes seules).
        /// </summary>
        public static Color[,] HardangerFiddle()
        {
            var cv = new VolumeCanvas(Size, Size);
            float a = -42f * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
            Vector2 Local(float x, float y) { float dx = x - 20f, dy = y - 21f; return new Vector2(dx * ca - dy * sa, dx * sa + dy * ca); }
            Func<float, float, bool> L(Func<float, float, bool> shape) => (x, y) => { Vector2 l = Local(x, y); return shape(l.x, l.y); };

            Color wood = C(0.78f, 0.44f, 0.16f);
            // Volute en tête de dragon et chevillier, manche, puis la caisse.
            cv.Piece(L(Ellipse(-19f, 0f, 2.8f, 2.4f)), C(0.40f, 0.20f, 0.08f), 2f);
            cv.Piece(L(Box(-17f, -1.3f, -9f, 1.3f)), C(0.46f, 0.24f, 0.10f), 1.5f);
            cv.Piece(L(Union(Ellipse(7f, 0f, 7.5f, 8.5f), Ellipse(-3f, 0f, 5.5f, 6.8f), Box(-3f, -5.6f, 7f, 5.6f))), wood, 3f, (x, y, c) =>
            {
                Vector2 l = Local(x, y);
                float edge = Mathf.Min(Ellipse(7f, 0f, 7.5f, 8.5f)(l.x, l.y) ? 1f : 0f, 1f);
                // Arabesques peintes (« rosing ») près du bord.
                float ring = Mathf.Abs(Mathf.Sqrt((l.x - 7f) * (l.x - 7f) / 56f + l.y * l.y / 72f) - 0.82f);
                if (edge > 0f && ring < 0.04f && Mathf.Sin(Mathf.Atan2(l.y, l.x - 7f) * 9f) > -0.2f) return C(0.12f, 0.06f, 0.02f);
                if (Mathf.Abs(Mathf.Abs(l.y) - 3.6f) < 0.6f && l.x > 1.5f && l.x < 5.5f) return C(0.10f, 0.05f, 0.02f);   // ouïes
                return Mathf.PerlinNoise(l.x * 0.6f, l.y * 2f) > 0.6f ? VolumeCanvas.Darker(c, 0.88f) : c;
            });
            // Touche d'ébène incrustée de nacre, cordier, chevalet, cordes.
            cv.Piece(L(Box(-15f, -1.2f, 3f, 1.2f)), C(0.10f, 0.08f, 0.08f), 1f, (x, y, c) =>
            {
                Vector2 l = Local(x, y);
                return Mathf.Repeat(l.x, 4f) < 0.9f && Mathf.Abs(l.y) < 0.6f ? C(0.92f, 0.94f, 0.96f) : c;
            });
            cv.Piece(L(Box(10f, -1.6f, 13.5f, 1.6f)), C(0.12f, 0.08f, 0.06f), 1f);
            cv.Piece(L(Box(6.5f, -2.4f, 7.5f, 2.4f)), C(0.94f, 0.86f, 0.66f), 1f);
            cv.Piece(L((u, v) => u > -15f && u < 10.5f && (Mathf.Abs(v - 0.6f) < 0.25f || Mathf.Abs(v + 0.6f) < 0.25f)), C(0.90f, 0.88f, 0.80f), 0.5f);
            Vector2 eye = new Vector2(20f, 21f) + new Vector2(-19f * ca + 0.8f * sa, 19f * sa + 0.8f * ca);
            cv.Dot(Mathf.RoundToInt(eye.x), Mathf.RoundToInt(eye.y), C(0.90f, 0.20f, 0.10f));
            return cv.Finish(C(0.16f, 0.08f, 0.02f));
        }

        /// <summary>Queue du dragon d'Ha Long : bout de queue en S couvert d'écailles de jade, épines dorsales, plumet de nageoire au bout.</summary>
        public static Color[,] DragonTail()
        {
            var cv = new VolumeCanvas(Size, Size);
            Vector2[] path = { new Vector2(4f, 31f), new Vector2(10f, 27f), new Vector2(16f, 28f), new Vector2(22f, 31f), new Vector2(28f, 29f), new Vector2(32f, 23f), new Vector2(32f, 16f), new Vector2(29f, 11f) };
            // Le plumet du bout : flammes de nageoire turquoise et or.
            for (int i = 0; i < 5; i++)
            {
                float ang = (-150f + i * 28f) * Mathf.Deg2Rad;
                cv.Piece(Capsule(29f, 11f, 29f + Mathf.Cos(ang) * 9f, 11f + Mathf.Sin(ang) * 9f, 1.6f - i * 0.15f), i % 2 == 0 ? C(0.30f, 0.78f, 0.74f) : C(0.96f, 0.76f, 0.30f), 1.5f);
            }

            Color jade = C(0.26f, 0.60f, 0.42f);
            for (int i = 0; i < path.Length - 1; i++)
            {
                float r = Mathf.Lerp(5.5f, 1.8f, i / (float)(path.Length - 2));
                cv.Piece(Capsule(path[i].x, path[i].y, path[i + 1].x, path[i + 1].y, r), jade, r, (x, y, c) =>
                {
                    float sc = Mathf.Repeat(x * 0.45f, 1f), row = Mathf.Repeat(y * 0.45f + (Mathf.Floor(x * 0.45f) % 2) * 0.5f, 1f);
                    if (row < 0.18f || (sc < 0.12f && row < 0.6f)) return VolumeCanvas.Darker(c, 0.72f);   // écailles
                    return Hash(x, y, 6) > 0.9f ? C(0.56f, 0.86f, 0.66f) : c;
                });
            }

            // Épines du dos, sur le haut de la courbe.
            for (int i = 1; i < path.Length - 2; i++)
            {
                Vector2 dir = (path[i + 1] - path[i - 1]).normalized;
                Vector2 up = new Vector2(dir.y, -dir.x);
                if (up.y > 0f) up = -up;
                float r = Mathf.Lerp(5.5f, 1.8f, i / (float)(path.Length - 2));
                Vector2 root = path[i] + up * r * 0.8f;
                cv.Piece(Capsule(root.x, root.y, root.x + up.x * 3.5f, root.y + up.y * 3.5f, 0.9f), C(0.88f, 0.70f, 0.26f), 1f);
            }

            return cv.Finish(C(0.06f, 0.18f, 0.12f));
        }

        /// <summary>Fossile gelé : une ammonite de pierre brune prise dans un bloc de glace bleutée, fêlé et givré.</summary>
        public static Color[,] FrozenFossil()
        {
            var cv = new VolumeCanvas(Size, Size);
            Color ice = C(0.70f, 0.86f, 0.96f);
            cv.Piece((x, y) => Box(5f, 6f, 35f, 36f)(x, y) && x + y > 13f && x - y < 27f, ice, 4f, (x, y, c) =>
            {
                if (Mathf.Abs(Mathf.PerlinNoise(x * 0.18f, y * 0.18f) - 0.5f) < 0.018f) return Color.white;   // fêlures
                return y < 10f ? Color.Lerp(c, Color.white, 0.4f) : c;                                         // givre du dessus
            });
            // L'ammonite, vue dans la glace (teintée de bleu).
            cv.Piece(Ellipse(20f, 22f, 10f, 10f), C(0.56f, 0.42f, 0.28f), 3f, (x, y, c) =>
            {
                float dx = x - 20f, dy = y - 22f;
                float r = Mathf.Sqrt(dx * dx + dy * dy) + 0.01f;
                float theta = Mathf.Atan2(dy, dx) / (Mathf.PI * 2f);
                // La spirale : chaque tour est un anneau un peu plus large, séparé par un sillon sombre.
                float turn = Mathf.Repeat(r / 3.2f - theta, 1f);
                Color col = turn < 0.22f ? C(0.24f, 0.15f, 0.08f) : Color.Lerp(c, C(0.72f, 0.58f, 0.40f), turn);
                if (Mathf.Repeat(theta * 18f, 1f) < 0.2f && turn > 0.3f) col = VolumeCanvas.Darker(col, 0.86f);   // côtes
                return Color.Lerp(col, ice, 0.22f);
            });
            cv.Piece(Capsule(9f, 12f, 12f, 9f, 0.7f), Color.white, 0.5f);
            return cv.Finish(C(0.16f, 0.30f, 0.44f));
        }

        /// <summary>Coffre au trésor : bois cerclé de fer, serrure dorée ; ouvert, il déborde de pièces et d'éclat.</summary>
        public static Color[,] Chest(bool open)
        {
            var cv = new VolumeCanvas(48, 44);
            Color iron = C(0.30f, 0.30f, 0.32f);
            Color Planks(int x, int y, Color c)
            {
                if (Mathf.Abs(x - 10f) < 1.6f || Mathf.Abs(x - 38f) < 1.6f) return iron;
                return Mathf.Repeat(y, 5f) < 0.9f ? VolumeCanvas.Darker(c, 0.78f) : c;
            }

            if (open)
            {
                cv.Piece(Box(5f, 4f, 43f, 20f), C(0.44f, 0.26f, 0.12f), 2f, Planks);       // couvercle relevé
                cv.Piece(Ellipse(24f, 22f, 17f, 6f), Gold, 3f, (x, y, c) => Hash(x, y, 7) > 0.8f ? C(1f, 0.92f, 0.56f) : Mathf.Repeat(x * 0.4f + y * 0.7f, 1f) < 0.2f ? C(0.76f, 0.52f, 0.14f) : c);
            }

            cv.Piece(Box(4f, 22f, 44f, 41f), Wood, 3f, Planks);
            if (!open) cv.Piece((x, y) => Ellipse(24f, 22f, 20f, 9f)(x, y) && y < 23f, C(0.48f, 0.28f, 0.14f), 3f, Planks);
            cv.Piece(Box(21f, 24f, 27f, 31f), Gold, 1.5f, (x, y, c) => Ellipse(24f, 27.5f, 1f, 1.6f)(x, y) ? Ink : c);
            return cv.Finish(Ink);
        }

        /// <summary>Trou de pelle : un creux de terre sombre, la terre retournée en tas sur le bord.</summary>
        public static Color[,] DugHole()
        {
            var cv = new VolumeCanvas(28, 18);
            cv.Piece(Ellipse(19f, 7f, 7f, 4f), C(0.48f, 0.34f, 0.20f), 3f, (x, y, c) => Hash(x, y, 3) > 0.75f ? VolumeCanvas.Darker(c, 0.8f) : c);   // le tas
            cv.Piece(Ellipse(12f, 11f, 9f, 5f), C(0.36f, 0.24f, 0.14f), 1.5f);
            cv.Piece(Ellipse(12f, 11.5f, 6.5f, 3.4f), C(0.16f, 0.10f, 0.06f), 1f);
            return cv.Finish(C(0.12f, 0.08f, 0.04f), 0.4f);
        }

        /// <summary>
        /// La marque du trésor, visible au sol seulement avec la carte de la zone : une grande croix rouge peinte par terre,
        /// comme sur les cartes de pirates.
        /// </summary>
        public static Color[,] TreasureMark()
        {
            // Deux grands coups de peinture rouge en croix, vus un peu à plat, aux bords irréguliers comme un pinceau.
            var cv = new VolumeCanvas(32, 22);
            Color red = C(0.80f, 0.12f, 0.10f);
            Func<float, float, bool> Stroke(float x0, float y0, float x1, float y1) => (x, y) =>
            {
                Vector2 a = new Vector2(x0, y0), b = new Vector2(x1, y1), q = new Vector2(x, y);
                float t = Mathf.Clamp01(Vector2.Dot(q - a, b - a) / (b - a).sqrMagnitude);
                float width = 2.4f - Mathf.Abs(t - 0.5f) * 1.6f + (Hash(Mathf.RoundToInt(x), Mathf.RoundToInt(y), 3) - 0.5f) * 0.9f;
                return Vector2.Distance(q, Vector2.Lerp(a, b, t)) < width;
            };
            Color Brush(int x, int y, Color c) => Hash(x, y, 5) > 0.82f ? VolumeCanvas.Darker(c, 0.82f) : Hash(x, y, 8) > 0.9f ? C(0.92f, 0.26f, 0.20f) : c;
            cv.Piece(Stroke(4f, 4f, 28f, 18f), red, 1.2f, Brush, castShadow: 0f);
            cv.Piece(Stroke(28f, 4f, 4f, 18f), red, 1.2f, Brush, castShadow: 0f);
            return cv.Finish(C(0.40f, 0.06f, 0.05f), 0.4f);   // liseré rouge sombre : de la peinture, pas un objet
        }

        /// <summary>La pelle du cartographe : manche de bois en poignée en T, lame de fer usée.</summary>
        public static Color[,] Shovel()
        {
            var cv = new VolumeCanvas(Size, Size);
            cv.Piece(Capsule(9f, 6f, 17f, 6f, 1.6f), Wood, 1.5f);
            cv.Piece(Capsule(13f, 6f, 23f, 25f, 1.6f), Wood, 1.5f, (x, y, c) => Mathf.Repeat(x + y, 3f) < 0.6f ? VolumeCanvas.Darker(c, 0.85f) : c);
            cv.Piece((x, y) =>
            {
                Vector2 p = new Vector2(x - 26f, y - 30f);
                Vector2 u = new Vector2(Mathf.Cos(1.08f), Mathf.Sin(1.08f));
                Vector2 v = new Vector2(-u.y, u.x);
                float a = Vector2.Dot(p, u), b = Vector2.Dot(p, v);
                return a > -6f && a < 6f && Mathf.Abs(b) < 5.5f - Mathf.Max(0f, a - 2f) * 1.1f;
            }, C(0.56f, 0.58f, 0.60f), 2.5f, (x, y, c) => Hash(x, y, 2) > 0.88f ? C(0.56f, 0.36f, 0.22f) : c);   // rouille
            return cv.Finish(Ink);
        }

        /// <summary>
        /// Le leurre de légende : un poisson nageur d'or et de nacre aux reflets d'arc-en-ciel, grand œil de rubis, bavette
        /// de cristal et deux hameçons triples ; il luit faiblement.
        /// </summary>
        public static Color[,] LegendLure()
        {
            var cv = new VolumeCanvas(Size, Size);
            // Bavette de cristal à l'avant.
            cv.Piece((x, y) => x > 30f && x < 38f && y > 18f && y < 24f - (x - 30f) * 0.4f, C(0.80f, 0.94f, 1f), 1f);
            cv.Piece(Union(Ellipse(18f, 20f, 13f, 6.5f), (x, y) => x < 7f && x > 1f && Mathf.Abs(y - 20f) < (7f - x) * 0.9f + 1f), Gold, 4f, (x, y, c) =>
            {
                float t = (y - 13.5f) / 13f;
                if (t > 0.55f) return C(0.98f, 0.96f, 0.90f);                         // ventre de nacre
                float h = Mathf.Repeat(x * 0.05f + y * 0.02f, 1f);
                Color rainbow = Color.HSVToRGB(h, 0.45f, 1f);
                Color col = Color.Lerp(c, rainbow, 0.35f);
                return Mathf.Repeat(x * 0.33f + y * 0.33f, 1f) < 0.22f ? VolumeCanvas.Darker(col, 0.85f) : col;   // écailles
            });
            cv.Piece(Ellipse(26f, 18f, 2.4f, 2.4f), C(0.80f, 0.06f, 0.16f), 1.5f);
            cv.Dot(27, 17, Color.white);
            // Hameçons triples sous le ventre.
            // Accrochés par un anneau sous le ventre : trois crochets en éventail.
            // Hameçons en J, tirés vers l'arrière par l'eau : un sous le ventre, un à la queue.
            foreach (Vector2 eyelet in new[] { new Vector2(16f, 26.5f), new Vector2(3f, 21f) })
            {
                Vector2 bend = eyelet + new Vector2(-5f, 4f);
                cv.Piece(Ring(eyelet.x, eyelet.y, 0.5f, 1.4f), Silver, 1f);
                cv.Piece(Capsule(eyelet.x - 0.8f, eyelet.y + 0.8f, bend.x + 1.2f, bend.y, 0.5f), Silver, 1f);
                cv.Piece((x, y) => Ring(bend.x + 1.5f, bend.y - 1.5f, 1.1f, 2f)(x, y) && y > bend.y - 1.5f && x < bend.x + 2.5f, Silver, 1f);
                cv.Piece(Capsule(bend.x, bend.y - 1.6f, bend.x + 0.8f, bend.y - 3f, 0.45f), Silver, 1f);
            }

            Color[,] p = cv.Finish(C(0.30f, 0.18f, 0.04f));
            // Lueur douce autour.
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    if (p[x, y].a > 0f) continue;
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(18f, Size - 20f));
                    if (d < 18f) p[x, y] = C(1f, 0.90f, 0.50f, Mathf.Round((1f - d / 18f) * 3f) / 3f * 0.25f);
                }
            }

            return p;
        }
    }
}
