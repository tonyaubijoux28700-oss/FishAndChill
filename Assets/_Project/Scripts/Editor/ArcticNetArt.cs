using UnityEngine;
using static FishAndChill.Editor.VolumeCanvas;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les bêtes de l'épuisette de la banquise, en volume, d'après les vraies espèces : crevette nordique de profil,
    /// ophiure pâquerette, étoile de mer polaire et crabe des neiges vus de dessus, concombre de mer orange de profil,
    /// ange de mer (clione) transparent qui bat des ailes. Dessins originaux.
    /// </summary>
    public static class ArcticNetArt
    {
        private static Color C(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);

        public static bool TryGet(string id, out Color[,] pixels)
        {
            pixels = id switch
            {
                "pandalus-borealis" => Shrimp(),
                "ophiopholis-aculeata" => BrittleStar(),
                "leptasterias-polaris" => PolarStar(),
                "cucumaria-frondosa" => SeaCucumber(),
                "chionoecetes-opilio" => SnowCrab(),
                "clione-limacina" => SeaAngel(),
                _ => null,
            };
            return pixels != null;
        }

        /// <summary>Crevette nordique de profil, tête à droite : dos arqué en segments roses, long rostre, antennes, queue en éventail.</summary>
        private static Color[,] Shrimp()
        {
            var v = new VolumeCanvas(104, 64);
            Color pink = C(232, 112, 96), pale = C(250, 186, 170);
            // Antennes, derrière.
            for (int k = 0; k < 2; k++)
            {
                for (float t = 0f; t <= 1f; t += 0.01f)
                {
                    float x = 86f - t * 80f, y = 26f - Mathf.Sin(t * 2.6f) * (10f + k * 5f);
                    v.Dot(Mathf.RoundToInt(x), Mathf.RoundToInt(y), C(200, 90, 80));
                }
            }

            // Pattes fines sous le corps.
            for (int i = 0; i < 5; i++) v.Piece(Capsule(56 + i * 6, 40, 52 + i * 6, 54, 1f), C(220, 120, 104), 0.5f);
            // Abdomen arqué en segments, de la queue (gauche) vers la carapace.
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f;
                float cx = 18f + t * 40f, cy = 40f - Mathf.Sin(t * Mathf.PI) * 14f;
                v.Piece(Ellipse(cx, cy, 8f, 9f - t * 1.5f), i % 2 == 0 ? pink : Color.Lerp(pink, pale, 0.25f), 4f);
            }

            v.Piece(Union(Ellipse(8, 46, 7, 4), Ellipse(10, 52, 6, 3)), pale, 2f);   // éventail de la queue
            v.Piece(Ellipse(72, 34, 18, 11), pink, 6f, (x, y, c) => y < 30 ? Color.Lerp(c, pale, 0.35f) : c);   // carapace
            v.Piece(Capsule(84, 30, 102, 22, 1.6f), C(214, 100, 86), 1f);   // rostre
            v.Piece(Ellipse(86, 31, 3.5f, 3.5f), C(30, 20, 24), 2f);   // œil
            v.Dot(85, 30, C(240, 240, 240));
            return v.Finish(C(110, 40, 36), 0.5f);
        }

        /// <summary>Ophiure pâquerette vue de dessus : petit disque en fleur, cinq bras fins et ondulés rayés de rouge et de blanc.</summary>
        private static Color[,] BrittleStar()
        {
            var v = new VolumeCanvas(96, 96);
            Color red = C(204, 70, 92), cream = C(244, 220, 214);
            for (int a = 0; a < 5; a++)
            {
                float ang = a * Mathf.PI * 2f / 5f + 0.3f;
                for (float t = 0.08f; t <= 1f; t += 0.025f)
                {
                    float wob = Mathf.Sin(t * 9f + a) * 5f * t;
                    var dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                    var n = new Vector2(-dir.y, dir.x);
                    Vector2 q = new Vector2(48f, 48f) + dir * t * 44f + n * wob;
                    float r = Mathf.Lerp(3.2f, 1.2f, t);
                    v.Piece(Ellipse(q.x, q.y, r, r), Mathf.Repeat(t * 14f, 2f) < 1f ? red : cream, 1.2f);
                }
            }

            v.Piece(Ellipse(48, 48, 11, 11), red, 5f, (x, y, c) =>
            {
                float ang = Mathf.Atan2(y - 48, x - 48) * 5f;
                return Mathf.Sin(ang) > 0.4f ? Color.Lerp(c, cream, 0.6f) : c;   // dessin en pétales
            });
            return v.Finish(C(90, 24, 40), 0.5f);
        }

        /// <summary>Étoile de mer polaire à six bras, orange, piquetée de petites épines pâles.</summary>
        private static Color[,] PolarStar()
        {
            var v = new VolumeCanvas(100, 100);
            Color orange = C(222, 128, 64);
            v.Piece((x, y) =>
            {
                float dx = x - 50f, dy = y - 50f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float ang = Mathf.Atan2(dy, dx);
                float arm = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 3f)), 3f);
                return r < 12f + arm * 34f;
            }, orange, 9f, (x, y, c) =>
            {
                float h = Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.5453f;
                h -= Mathf.Floor(h);
                return h > 0.86f ? C(250, 214, 170) : h < 0.08f ? C(150, 70, 40) : c;
            });
            return v.Finish(C(110, 50, 24), 0.5f);
        }

        /// <summary>Concombre de mer orange de profil : corps brun en tube couvert de petits pieds, bouquet de tentacules orange ramifiés.</summary>
        private static Color[,] SeaCucumber()
        {
            var v = new VolumeCanvas(112, 64);
            Color brown = C(122, 80, 52), orange = C(240, 128, 52);
            for (int i = 0; i < 8; i++)
            {
                float ang = -1.2f + i * 0.34f;
                var root = new Vector2(84f, 32f);
                Vector2 tip = root + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 22f;
                v.Piece(Capsule(root.x, root.y, tip.x, tip.y, 1.6f), orange, 1f);
                v.Piece(Ellipse(tip.x, tip.y, 4f, 4f), C(250, 160, 80), 2f, (x, y, c) => (x + y) % 3 == 0 ? Darker(c, 0.8f) : c);   // touffe ramifiée
            }

            v.Piece(Capsule(14, 38, 80, 34, 13f), brown, 10f, (x, y, c) =>
            {
                if ((x * 5 + y * 3) % 17 == 0) return C(196, 150, 110);   // petits pieds
                return (x / 6) % 2 == 0 ? c : Darker(c, 0.92f);
            });
            return v.Finish(C(60, 36, 24), 0.5f);
        }

        /// <summary>Crabe des neiges vu de dessus : petite carapace ronde orange brun, très longues pattes plates écartées, pinces fines.</summary>
        private static Color[,] SnowCrab()
        {
            var v = new VolumeCanvas(120, 92);
            Color shell = C(206, 116, 64), leg = C(222, 134, 80);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 4; i++)
                {
                    float ang = (-0.5f + i * 0.38f);
                    var root = new Vector2(60f + side * 14f, 50f + (i - 1.5f) * 6f);
                    var knee = root + new Vector2(side * Mathf.Cos(ang) * 26f, Mathf.Sin(ang) * 18f - 6f);
                    var foot = knee + new Vector2(side * 18f, 14f + i * 3f);
                    v.Piece(Capsule(root.x, root.y, knee.x, knee.y, 2.6f), leg, 2f, (x, y, c) => (x + y) % 9 == 0 ? Darker(c, 0.8f) : c);
                    v.Piece(Capsule(knee.x, knee.y, foot.x, foot.y, 2f), leg, 2f);
                }

                // Pince fine vers l'avant.
                var arm = new Vector2(60f + side * 12f, 34f);
                v.Piece(Capsule(arm.x, arm.y, arm.x + side * 10f, arm.y - 14f, 2.6f), leg, 2f);
                v.Piece(Ellipse(arm.x + side * 11f, arm.y - 17f, 3.5f, 5f), C(236, 160, 110), 2f);
            }

            v.Piece(Ellipse(60, 46, 18, 16), shell, 10f, (x, y, c) =>
            {
                float h = Mathf.Sin(x * 3.1f + y * 7.7f) * 1000f;
                h -= Mathf.Floor(h);
                return h > 0.9f ? C(244, 190, 150) : c;   // petits tubercules
            });
            v.Piece(Ellipse(55, 30, 2, 2), C(30, 20, 20), 1f);
            v.Piece(Ellipse(65, 30, 2, 2), C(30, 20, 20), 1f);
            return v.Finish(C(110, 50, 28), 0.5f);
        }

        /// <summary>Ange de mer (clione) : corps de verre bleuté, deux petites ailes ouvertes, cœur et ventre orange visibles par transparence.</summary>
        private static Color[,] SeaAngel()
        {
            var v = new VolumeCanvas(80, 100);
            Color glass = C(214, 232, 246), wing = C(196, 222, 244);
            v.Piece(Ellipse(22, 40, 16, 8), wing, 3f, (x, y, c) => x < 12 ? C(232, 244, 252) : c);
            v.Piece(Ellipse(58, 40, 16, 8), wing, 3f, (x, y, c) => x > 68 ? C(232, 244, 252) : c);
            v.Piece(Union(Ellipse(40, 50, 11, 30), Ellipse(40, 82, 6, 10)), glass, 8f);
            v.Piece(Ellipse(40, 24, 9, 9), glass, 6f);
            v.Piece(Ellipse(40, 58, 5, 11), C(246, 136, 52), 4f);   // ventre orange
            v.Piece(Ellipse(40, 46, 3, 3), C(236, 90, 60), 2f);    // cœur
            v.Piece(Ellipse(40, 17, 4, 3), C(244, 150, 90), 2f);   // tête rosée
            return v.Finish(C(120, 150, 180), 0.35f);
        }
    }
}
