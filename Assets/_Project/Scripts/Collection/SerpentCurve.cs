using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// La ligne du dos d'un serpent qui nage : une vague qui part de la tête et descend vers la queue. La longueur du corps reste
    /// la même dans toutes les poses. Passe d'un point de l'image à sa place sur le corps (distance depuis le museau, écart à
    /// l'échine), et l'inverse. Calcul pur, sans allocation d'une pose à l'autre.
    /// </summary>
    public sealed class SerpentCurve
    {
        /// <summary>Au-delà de cette distance du museau, la gueule ouverte ne compte plus : il n'y a que le corps.</summary>
        public const float Neck = 76f;
        private const int Ahead = 40;
        private const int Behind = 70;
        private const int Newton = 5;
        private readonly BodyWave _wave;
        private readonly float _first;
        private readonly float[] _y, _slope, _arc, _column;

        /// <summary>Du museau au bord gauche du dessin, au repos.</summary>
        public SerpentCurve(BodyWave wave)
        {
            _wave = wave;
            _first = Mathf.Round(wave.Center) + Ahead;
            int count = Mathf.CeilToInt(_first) + Behind;
            _y = new float[count];
            _slope = new float[count];
            _arc = new float[count];
            _column = new float[count * 2];
            Set(0f, 1f);
        }

        /// <summary>Courbe le corps ; la pose de repos, celle du dessin, est <c>Set(0, 1)</c>.</summary>
        public void Set(float swim, float effort)
        {
            float height = _wave.Coil * Mathf.Lerp(0.8f, 1f, effort), turn = Mathf.PI * 2f / _wave.Period;
            for (int i = 0; i < _y.Length; i++)
            {
                // La tête reste calme, la vague grandit vers la queue.
                float back = i - Ahead, grown = _wave.Neck > 0f ? Mathf.SmoothStep(0.05f, 1f, (back - _wave.Neck) / 110f) : Mathf.SmoothStep(0.26f, 1f, (back - 20f) / 170f);
                _y[i] = _wave.Axis + height * grown * Mathf.Sin(_wave.Phase - back * turn + swim);
            }

            for (int i = 0; i < _y.Length; i++)
            {
                int a = Mathf.Max(0, i - 1), b = Mathf.Min(_y.Length - 1, i + 1);
                _slope[i] = (_y[a] - _y[b]) / (b - a);
            }

            _arc[Ahead] = 0f;
            for (int i = Ahead + 1; i < _y.Length; i++) _arc[i] = _arc[i - 1] + Step(i - 1);
            for (int i = Ahead - 1; i >= 0; i--) _arc[i] = _arc[i + 1] - Step(i);

            // Pour retrouver vite la colonne d'une distance donnée, tous les pixels.
            int at = 0;
            for (int s = 0; s < _column.Length; s++)
            {
                float want = s - Ahead;
                while (at < _arc.Length - 2 && _arc[at + 1] < want) at++;
                _column[s] = at + Mathf.Clamp01((want - _arc[at]) / (_arc[at + 1] - _arc[at]));
            }
        }

        private float Step(int i) => Mathf.Sqrt(1f + (_y[i] - _y[i + 1]) * (_y[i] - _y[i + 1]));

        private static float Read(float[] table, float at)
        {
            at = Mathf.Clamp(at, 0f, table.Length - 1.001f);
            int i = (int)at;
            return table[i] + (table[i + 1] - table[i]) * (at - i);
        }

        /// <summary>La hauteur de l'échine et sa pente dans une colonne de l'image.</summary>
        public float Height(float x, out float slope)
        {
            slope = Read(_slope, _first - x);
            return Read(_y, _first - x);
        }

        /// <summary>La place d'un point sur le corps : <paramref name="along"/> depuis le museau, <paramref name="off"/> vers le dos (positif) ou le ventre.</summary>
        public void ToBody(float px, float py, out float along, out float off)
        {
            float x = px;
            ToBody(px, py, ref x, Newton, out along, out off);
        }

        /// <summary>Pareil, en partant de la colonne <paramref name="x"/> déjà trouvée pour le point voisin : quelques pas suffisent.</summary>
        public void ToBody(float px, float py, ref float x, int steps, out float along, out float off)
        {
            float y, m;
            for (int k = 0; k < steps; k++)
            {
                y = Height(x, out m);
                x += (px - x + (py - y) * m) / (1f + m * m) * 0.9f;
            }

            y = Height(x, out m);
            along = Read(_arc, _first - x);
            off = (py - y - m * (px - x)) / Mathf.Sqrt(1f + m * m);
        }

        /// <summary>Le point de l'image à cette place du corps.</summary>
        public Vector2 ToImage(float along, float off)
        {
            float x = _first - Read(_column, along + Ahead), y = Height(x, out float m), n = off / Mathf.Sqrt(1f + m * m);
            return new Vector2(x - m * n, y + n);
        }
    }
}
