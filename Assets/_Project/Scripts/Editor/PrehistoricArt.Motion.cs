using System;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les articulations des bêtes préhistoriques : les dessins appellent ces raccourcis après chaque pièce. Sans découpe en cours
    /// (<see cref="BeastCutter.Active"/>), ils ne font rien et le dessin reste le même.
    /// </summary>
    public static partial class PrehistoricArt
    {
        internal static bool Cutting => BeastCutter.Active != null;

        /// <summary>La bête en pièces animées.</summary>
        public static BeastCutter Animated(string id) => BeastCutter.Run(() => Revived(id));

        /// <summary>Ce qui vient d'être dessiné suit le corps.</summary>
        internal static void Still(Color[,] p, string name, Func<int, int, bool> where = null) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = name }, where);

        private static BeastPart Limb(string name, Vector2 pivot, float degrees, float length, float flex = 0.7f, float lag = 0.8f, float phase = 0f, float rate = 1f) =>
            new BeastPart { Name = name, Move = BeastMove.Swing, Pivot = pivot, Amount = degrees, Length = Mathf.Max(1f, length), Flex = flex, Lag = lag, Phase = phase, Rate = rate };

        /// <summary>Ce qui vient d'être dessiné bat autour de <paramref name="pivot"/>.</summary>
        internal static void Swing(Color[,] p, string name, Vector2 pivot, float degrees, float length, float flex = 0.7f, float lag = 0.8f, float phase = 0f, float rate = 1f) =>
            BeastCutter.Active?.Cut(p, Limb(name, pivot, degrees, length, flex, lag, phase, rate));

        /// <summary>Ce qui vient d'être dessiné est la mâchoire du bas. <paramref name="rest"/> : angle qui la ferme ;
        /// <paramref name="throat"/> : part de sa longueur où l'on voit le fond de la gueule quand elle s'ouvre.</summary>
        private static void Jaw(Color[,] p, Vector2 hinge, float rest, float open, float soft, Func<int, int, bool> where = null, float throat = 1f) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = "Mâchoire", Move = BeastMove.Jaw, Pivot = hinge, Rest = rest, Amount = open, Soft = soft, Flex = throat }, where);

        private static void Gaze(Color[,] p, Vector2 eye, float reach) =>
            BeastCutter.Active?.Cut(p, new BeastPart { Name = "Pupille", Move = BeastMove.Gaze, Pivot = eye, Amount = reach });

        private static BeastPart Tail(Vector2 pivot, float amount) => new BeastPart { Name = "Queue", Move = BeastMove.Fold, Pivot = pivot, Amount = amount };

        /// <summary>Pupille et reflets (tout juste dessinés) qui suivent le regard, et paupière de la couleur de la peau.</summary>
        internal static void EyeMoves(Color[,] p, Vector2 eye, float rx, float ry, Color skin)
        {
            Gaze(p, eye, 1f);
            BeastCutter.Active?.Lid(eye, rx, ry, skin);
        }

        private static float _teeth;

        /// <summary>Vrai quand on ne dessine que l'autre mâchoire (<paramref name="way"/> : -1 dents du haut, 1 dents du bas).</summary>
        private static bool NotThisJaw(float way) => _teeth != 0f && _teeth != way;

        /// <summary>
        /// Une gueule dessinée ouverte : sépare le crâne, la mâchoire du bas (<paramref name="jaw"/>) avec ses dents, puis les dents
        /// du haut par-dessus. Au repos elle est presque fermée.
        /// </summary>
        private static void Mouth(Color[,] p, Action teeth, Func<int, int, bool> jaw, Vector2 hinge, float gape)
        {
            if (!Cutting)
            {
                teeth();
                return;
            }

            Still(p, "Tête", (x, y) => !jaw(x, y));
            _teeth = 1f;
            teeth();
            Jaw(p, hinge, -gape * 0.72f, gape * 0.86f, 16f);
            _teeth = -1f;
            teeth();
            _teeth = 0f;
            Still(p, "Crocs");
        }

        /// <summary>Un poisson (<see cref="DetailedFish"/>) : son oeil, l'ondulation de son corps et son contour.</summary>
        private static void Swims(DetailedFish fish, float center, float tail, float head, float lag, float squeeze, Color lid)
        {
            fish.IrisDrawn = (f, p) => Still(p, "Corps");
            fish.Finished = (f, p) =>
            {
                var eye = new Vector2(f.EyeX, Mathf.Round(f.CenterY + f.EyeYOffset));
                Gaze(p, eye, 1f);
                Body(p, center, tail, head, lag, squeeze, f.OutlineColor, 0.45f);
                BeastCutter.Active?.Lid(eye, f.EyeRadius + 1.2f, f.EyeRadius + 1.2f, lid);
            };
        }

        /// <summary>Le reste du dessin, puis l'ondulation du corps et l'encre du contour.</summary>
        internal static void Body(Color[,] p, float center, float tail, float head, float lag, float squeeze, Color ink, float force)
        {
            if (!Cutting) return;
            Still(p, "Reste");
            BeastCutter cut = BeastCutter.Active;
            cut.Wave = new BodyWave { Center = center, Tail = tail, Head = head, Lag = lag, Squeeze = squeeze };
            cut.Ink = ink;
            cut.InkForce = force;
        }
    }
}
