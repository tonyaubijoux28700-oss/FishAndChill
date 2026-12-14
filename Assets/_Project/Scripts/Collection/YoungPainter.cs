using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Anime un petit : chaque image de l'adulte (<see cref="BeastPainter"/>) passe par la déformation de son âge
    /// (<see cref="YoungShape"/>), puis ses gros yeux ronds sont posés par-dessus, là où ceux de l'adulte ont bougé.
    /// </summary>
    public sealed class YoungPainter : IBeastPainter
    {
        private const int Samples = YoungShape.Fine * YoungShape.Fine;
        private readonly BeastPainter _adult;
        private readonly YoungShape _shape;
        private readonly RectInt _frame;
        // Pour chaque pixel du petit, les points de l'adulte à moyenner (-1 : dehors).
        private readonly int[] _from;

        public int Width { get; }
        public int Height { get; }
        public Color32[] Result { get; }

        public YoungPainter(BeastPainter adult, YoungShape shape, RectInt frame)
        {
            _adult = adult;
            _shape = shape;
            _frame = frame;
            int across = shape.Size.x + YoungShape.Margin * 2, up = shape.Size.y + YoungShape.Margin * 2;
            Width = shape.HeadUp ? up : across;
            Height = shape.HeadUp ? across : up;
            Result = new Color32[Width * Height];
            _from = new int[Result.Length * Samples];
            for (int x = 0; x < across; x++)
            for (int y = 0; y < up; y++)
            {
                int slot = (shape.HeadUp ? x * Width + up - 1 - y : y * Width + x) * Samples;
                for (int i = 0; i < Samples; i++)
                {
                    int column = x * YoungShape.Fine + i % YoungShape.Fine;
                    float row = y - YoungShape.Margin + (i / YoungShape.Fine + 0.5f) / YoungShape.Fine;
                    float sx = shape.Columns[column];
                    float sy = (shape.RowStart + row * shape.RowStep - shape.WarpedMiddle) / shape.Stretch[column] + shape.AdultMiddle;
                    Vector2 at = shape.HeadUp ? new Vector2(frame.width - sy, sx) : new Vector2(sx, sy);
                    int ax = Mathf.FloorToInt(at.x) + frame.x + BeastPainter.Margin, ay = Mathf.FloorToInt(at.y) + frame.y + BeastPainter.Margin;
                    _from[slot + i] = ax < 0 || ay < 0 || ax >= adult.Width || ay >= adult.Height ? -1 : ay * adult.Width + ax;
                }
            }
        }

        public void Paint(BeastPose pose)
        {
            _adult.Paint(pose);
            Color32[] adult = _adult.Result;
            for (int i = 0; i < Result.Length; i++)
            {
                int r = 0, g = 0, b = 0, count = 0;
                for (int k = i * Samples; k < (i + 1) * Samples; k++)
                {
                    if (_from[k] < 0) continue;
                    Color32 c = adult[_from[k]];
                    if (c.a == 0) continue;
                    r += c.r;
                    g += c.g;
                    b += c.b;
                    count++;
                }

                Result[i] = count * 8 < Samples * 3 ? default : new Color32((byte)(r / count), (byte)(g / count), (byte)(b / count), 255);
            }

            foreach (Vector2 eye in _shape.Eyes) Eye(Place(_adult.Follow(eye, pose)), pose);
        }

        /// <summary>Un point du dessin entier de l'adulte, dans le petit.</summary>
        public Vector2 Place(Vector2 point)
        {
            Vector2 at = point - _frame.position;
            float sx = _shape.HeadUp ? at.y : at.x, sy = _shape.HeadUp ? _frame.width - at.x : at.y;
            int column = 0;
            while (column < _shape.Columns.Length - 1 && _shape.Columns[column] < sx) column++;
            float x = (column + 0.5f) / YoungShape.Fine;
            float y = ((sy - _shape.AdultMiddle) * _shape.Stretch[column] + _shape.WarpedMiddle - _shape.RowStart) / _shape.RowStep + YoungShape.Margin;
            return _shape.HeadUp ? new Vector2(Width - y, x) : new Vector2(x, y);
        }

        private void Eye(Vector2 at, BeastPose pose)
        {
            int cx = Mathf.FloorToInt(at.x), cy = Mathf.FloorToInt(at.y), radius = _shape.EyeRadius;
            float lid = radius + 0.5f - pose.Blink * (radius * 2f + 1f);
            Color iris = _shape.Iris, skin = _shape.Lid;
            Vector2 pupil = pose.Gaze * radius * 0.22f;
            for (int dx = -radius; dx <= radius; dx++)
            for (int dy = -radius; dy <= radius; dy++)
            {
                float d = Mathf.Sqrt(dx * dx + dy * dy) / (radius + 0.3f);
                int x = cx + dx, y = cy + dy;
                if (d > 1f || x < 0 || y < 0 || x >= Width || y >= Height) continue;
                Color c;
                if (dy > lid) c = dy - 1 <= lid || dy == -radius ? new Color(0.14f, 0.11f, 0.11f) : Color.Lerp(skin, Color.black, d > 0.82f ? 0.35f : 0.08f);
                else
                {
                    bool shine = dx <= 0 && dx >= -radius * 0.6f && dy >= radius * 0.2f && dy <= radius * 0.7f && dx < -radius * 0.15f;
                    float inside = Mathf.Sqrt((dx - pupil.x) * (dx - pupil.x) + (dy - pupil.y) * (dy - pupil.y)) / (radius + 0.3f);
                    c = shine ? Color.white : d > 0.82f ? new Color(0.12f, 0.10f, 0.10f) : inside > 0.55f ? iris : new Color(0.07f, 0.06f, 0.09f);
                }

                c.a = 1f;
                Result[y * Width + x] = c;
            }
        }
    }
}
