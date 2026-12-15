using System;
using UnityEngine;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Redessine une bête dans une pose : chaque pièce tourne autour de son attache, le corps ondule, puis le contour est tracé
    /// sur le résultat. Calcul pur, au plus proche pixel (rendu pixel art), sans allocation d'une image à l'autre.
    /// </summary>
    public sealed class BeastPainter : IBeastPainter
    {
        /// <summary>Vide ajouté tout autour du dessin, pour les membres qui en sortent.</summary>
        public const int Margin = 34;
        private readonly BeastPart[] _parts;
        private readonly BodyWave _wave;
        private readonly Color _ink;
        private readonly float _inkForce;
        private readonly Color32[] _work;
        // Seulement pour un corps de serpent : sa courbe dans le dessin, celle de la pose, et l'image avant de la courber.
        private readonly SerpentCurve _rest;
        private readonly SerpentCurve _bent;
        private readonly Color32[] _straight;   // aussi pour une méduse : l'image avant de serrer la cloche
        private readonly int[] _dy;
        private readonly int[] _dx;
        // Les pièces portées par l'échine : leur place le long du corps, la pente au repos, et où elle les emmène dans la pose.
        private readonly Vector2[] _spot;
        private readonly float[] _lean;
        private readonly Vector2[] _moved;
        private readonly float[] _turned;
        private int _high;
        private int _far;
        private readonly float[] _cos = new float[700];
        private readonly float[] _sin = new float[700];
        // Rectangle touché par les pièces dans la pose en cours.
        private int _left, _right, _low, _top;

        /// <summary>Taille de l'image rendue : le dessin, plus une marge pour les membres qui en sortent.</summary>
        public int Width { get; }
        public int Height { get; }
        public Color32[] Result { get; }

        public BeastPainter(BeastPart[] parts, int width, int height, BodyWave wave, Color ink, float inkForce)
        {
            _parts = parts;
            _wave = wave;
            _ink = ink;
            _inkForce = inkForce;
            Width = width + Margin * 2;
            Height = height + Margin * 2;
            Result = new Color32[Width * Height];
            _work = new Color32[Width * Height];
            _dx = new int[Width];
            _dy = new int[Width];
            if (wave.Pulse > 0f) _straight = new Color32[_work.Length];
            if (wave.Coil <= 0f) return;
            _rest = new SerpentCurve(wave);
            _bent = new SerpentCurve(wave);
            _straight = new Color32[_work.Length];
            if (!Array.Exists(parts, part => part.Held)) return;
            _spot = new Vector2[parts.Length];
            _lean = new float[parts.Length];
            _moved = new Vector2[parts.Length];
            _turned = new float[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                _rest.ToBody(parts[i].Anchor.x, parts[i].Anchor.y, out float along, out float off);
                _spot[i] = new Vector2(along, off);
                _lean[i] = Slope(_rest, along);
            }
        }

        /// <summary>L'angle de l'échine à cette distance du museau (degrés).</summary>
        private static float Slope(SerpentCurve curve, float along)
        {
            curve.Height(curve.ToImage(along, 0f).x, out float slope);
            return Mathf.Atan(slope) * Mathf.Rad2Deg;
        }

        public void Paint(BeastPose pose)
        {
            Array.Clear(_work, 0, _work.Length);
            _high = _far = 0;
            _left = _low = int.MaxValue;
            _right = _top = 0;
            float span = Mathf.Max(1f, Width - Margin * 2);
            for (int x = 0; x < Width; x++)
            {
                float from = (x - Margin - _wave.Center) / span;
                float weight = from < 0f ? _wave.Tail * from * from * 4f : _wave.Head * from * from * 4f;
                _dy[x] = Mathf.RoundToInt(weight * pose.Effort * Mathf.Sin(pose.Swim + from * _wave.Lag));
                _dx[x] = from >= 0f ? 0 : Mathf.RoundToInt(_wave.Squeeze * pose.Effort * from * from * 4f * (0.5f - 0.5f * Mathf.Cos(pose.Swim * 2f)));
                _high = Mathf.Max(_high, Mathf.Abs(_dy[x]));
                _far = Mathf.Max(_far, _dx[x]);
            }

            if (_spot != null)
            {
                PaintHeld(pose);
                return;
            }

            foreach (BeastPart part in _parts) Put(part, pose);
            if (_rest != null) Bend(pose);
            else if (_wave.Pulse > 0f) Pulse(pose);
            Outline();
        }

        /// <summary>Un serpent à pattes : les pièces portées par l'échine qui sont derrière le corps, le corps courbé, puis celles de devant.</summary>
        private void PaintHeld(BeastPose pose)
        {
            _bent.Set(pose.Swim, pose.Effort);
            int body = _parts.Length;
            for (int i = 0; i < _parts.Length; i++)
            {
                if (!_parts[i].Held)
                {
                    body = Mathf.Min(body, i);
                    continue;
                }

                _turned[i] = (Slope(_bent, _spot[i].x) - _lean[i]) * _parts[i].Turn;
                _moved[i] = _bent.ToImage(_spot[i].x, _spot[i].y);
            }

            foreach (BeastPart part in _parts)
                if (!part.Held) Put(part, pose);
            Array.Copy(_work, _straight, _work.Length);
            Array.Clear(_work, 0, _work.Length);
            _left = _low = int.MaxValue;
            _right = _top = 0;
            for (int i = 0; i < body; i++) Put(_parts[i], pose, i);
            int low = _low, top = _top;
            BendOver(pose);
            _low = Mathf.Min(_low, low);
            _top = Mathf.Max(_top + 1, top);
            for (int i = body; i < _parts.Length; i++)
                if (_parts[i].Held) Put(_parts[i], pose, i);
            Outline();
        }

        /// <summary>Le déplacement d'un point d'une pièce portée par l'échine.</summary>
        private Vector2 Carried(int held, Vector2 point)
        {
            float a = _turned[held] * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
            Vector2 arm = point - _parts[held].Anchor;
            return _moved[held] + new Vector2(arm.x * c - arm.y * s, arm.x * s + arm.y * c);
        }

        private void Put(BeastPart part, BeastPose pose, int held = -1)
        {
            if (part.Move == BeastMove.Jaw)
            {
                // Le fond de la gueule : la place balayée par la mâchoire, en sombre.
                float open = JawAngle(part, pose);
                if (part.Rest == 0f && Mathf.Abs(open) > 2f)
                    for (int k = 0; k < 3; k++) Draw(part, pose, open * (0.2f + k * 0.28f), true, held);
                Draw(part, pose, open, false, held);
            }
            else Draw(part, pose, 0f, false, held);
        }

        /// <summary>Repose le corps dessiné sur la vague de cette pose : chaque point garde sa place le long du serpent.</summary>
        private void Bend(BeastPose pose)
        {
            _bent.Set(pose.Swim, pose.Effort);
            Array.Copy(_work, _straight, _work.Length);
            Array.Clear(_work, 0, _work.Length);
            BendOver(pose);
        }

        private void BendOver(BeastPose pose)
        {
            _left = 1;
            _right = Width - 2;
            _low = Height;
            _top = 0;
            // Une tête qui ne se courbe pas n'a rien à faire ici.
            int last = Mathf.Min(Width - 1, Mathf.CeilToInt(_wave.Center - Mathf.Max(0f, _wave.Neck - 36f)) + Margin + 16);
            for (int x = 1; x < last; x++)
            {
                float girth = _wave.Center - (x - Margin) > SerpentCurve.Neck ? _wave.Girth * 0.45f : _wave.Girth, foot = x - Margin;
                float spine = _bent.Height(x - Margin, out float slope) + Margin, reach = girth * Mathf.Sqrt(1f + slope * slope);
                int y0 = Mathf.Max(1, Mathf.FloorToInt(spine - reach)), y1 = Mathf.Min(Height - 1, Mathf.CeilToInt(spine + reach));
                for (int y = y0; y < y1; y++)
                {
                    _bent.ToBody(x - Margin, y - Margin, ref foot, y == y0 ? 6 : 1, out float along, out float off);
                    Vector2 from = _rest.ToImage(along, off);
                    int sx = Round(from.x) + Margin, sy = Round(from.y) + Margin;
                    if (sx < 0 || sy < 0 || sx >= Width || sy >= Height) continue;
                    Color32 pixel = _straight[sy * Width + sx];
                    if (pixel.a == 0) continue;
                    _work[y * Width + x] = pixel;
                    _low = Mathf.Min(_low, y);
                    _top = Mathf.Max(_top, y);
                }
            }
        }

        /// <summary>La poussée d'une méduse dans un battement : 0 cloche ouverte, 1 serrée. Elle se serre vite et se rouvre lentement.</summary>
        public static float Beat(float swim)
        {
            float t = Mathf.Repeat(swim / (Mathf.PI * 2f), 1f);
            return t < 0.3f ? Mathf.SmoothStep(0f, 1f, t / 0.3f) : Mathf.SmoothStep(1f, 0f, (t - 0.3f) / 0.7f);
        }

        /// <summary>Combien la cloche (ou les tentacules, en retard sur elle) est serrée à cette colonne du dessin.</summary>
        private float Narrowing(float x, BeastPose pose)
        {
            float behind = Mathf.Max(0f, _wave.Mouth - x) / Mathf.Max(1f, _wave.Mouth);
            return 1f - _wave.Pulse * Mathf.Clamp01(pose.Effort) * Beat(pose.Swim - behind * 2.4f) * (1f - behind * 0.4f);
        }

        /// <summary>De combien la cloche s'allonge vers l'avant quand elle se serre.</summary>
        private float Stretch(BeastPose pose) => 1f + _wave.Pulse * 0.5f * Mathf.Clamp01(pose.Effort) * Beat(pose.Swim);

        /// <summary>Serre le dessin autour de l'axe de la méduse et allonge sa cloche.</summary>
        private void Pulse(BeastPose pose)
        {
            Array.Copy(_work, _straight, _work.Length);
            Array.Clear(_work, 0, _work.Length);
            float stretch = Stretch(pose);
            _right = Mathf.Min(Width - 1, Mathf.CeilToInt(Margin + _wave.Mouth + (_right - Margin - _wave.Mouth) * stretch) + 1);
            for (int x = Mathf.Max(1, _left); x < _right; x++)
            {
                float at = x - Margin;
                if (at > _wave.Mouth) at = _wave.Mouth + (at - _wave.Mouth) / stretch;
                int from = Round(at) + Margin;
                if (from < 1 || from >= Width - 1) continue;
                float narrow = Narrowing(at, pose);
                for (int y = Mathf.Max(1, _low); y < Mathf.Min(Height - 1, _top); y++)
                {
                    int source = Round(_wave.Axis + (y - Margin - _wave.Axis) / narrow) + Margin;
                    if (source > 0 && source < Height - 1) _work[y * Width + x] = _straight[source * Width + from];
                }
            }
        }

        /// <summary>L'angle d'un membre à une distance de son attache (radians).</summary>
        private static float SwingAngle(BeastPart part, BeastPose pose, float distance)
        {
            float k = distance / part.Length;
            return part.Amount * pose.Effort * Mathf.Pow(Mathf.Min(k, 1.2f), part.Flex) * Mathf.Sin(pose.Swim * part.Rate + part.Phase - part.Lag * k) * Mathf.Deg2Rad;
        }

        /// <summary>Où se trouve, dans la pose qui vient d'être dessinée, un point du dessin immobile (la pièce la plus proche de nous l'emporte).</summary>
        public Vector2 Follow(Vector2 point, BeastPose pose)
        {
            int px = Mathf.FloorToInt(point.x), py = Mathf.FloorToInt(point.y);
            for (int i = _parts.Length - 1; i >= 0; i--)
            {
                BeastPart part = _parts[i];
                if (part.Move != BeastMove.Still && part.Move != BeastMove.Swing) continue;
                RectInt area = part.Area;
                if (!area.Contains(new Vector2Int(px, py)) || part.Pixels[(py - area.yMin) * area.width + px - area.xMin].a < 128) continue;
                if (part.Move == BeastMove.Swing)
                {
                    Vector2 arm = point - part.Pivot;
                    float a = SwingAngle(part, pose, arm.magnitude), c = Mathf.Cos(a), s = Mathf.Sin(a);
                    point = part.Pivot + new Vector2(arm.x * c - arm.y * s, arm.x * s + arm.y * c);
                }

                if (_spot != null && part.Held) return Carried(i, point);
                break;
            }

            if (_rest != null)
            {
                _rest.ToBody(point.x, point.y, out float along, out float off);
                return _bent.ToImage(along, off);
            }

            int column = Mathf.Clamp(Mathf.FloorToInt(point.x) + Margin, 0, Width - 1);
            point += new Vector2(_dx[column], _dy[column]);
            if (_wave.Pulse <= 0f) return point;
            float narrow = Narrowing(point.x, pose);
            if (point.x > _wave.Mouth) point.x = _wave.Mouth + (point.x - _wave.Mouth) * Stretch(pose);
            return new Vector2(point.x, _wave.Axis + (point.y - _wave.Axis) * narrow);

        }

        /// <summary>L'éclair se voit-il dans cette pose ? Il s'éteint un instant au milieu, pour crépiter.</summary>
        private static bool Sparking(BeastPart part, BeastPose pose)
        {
            float at = Mathf.Repeat((pose.Swim * part.Rate - part.Phase) / (Mathf.PI * 2f), 1f) / Mathf.Max(0.01f, part.Flex);
            return at < 0.5f || (at > 0.66f && at < 1f);
        }

        private static float JawAngle(BeastPart part, BeastPose pose) => part.Rest + part.Amount * pose.Jaw;

        /// <summary>Arrondi rapide (les coordonnées restent loin au-dessus de -1000).</summary>
        private static int Round(float v) => (int)(v + 1000.5f) - 1000;

        /// <summary>La distance du point le plus éloigné de l'attache.</summary>
        private static float Farthest(BeastPart part)
        {
            float x = Mathf.Max(Mathf.Abs(part.Area.xMin - part.Pivot.x), Mathf.Abs(part.Area.xMax - part.Pivot.x));
            float y = Mathf.Max(Mathf.Abs(part.Area.yMin - part.Pivot.y), Mathf.Abs(part.Area.yMax - part.Pivot.y));
            return Mathf.Sqrt(x * x + y * y);
        }

        private void Draw(BeastPart part, BeastPose pose, float jaw, bool throat, int held)
        {
            if (part.Pixels == null || part.Pixels.Length == 0 || (part.Move == BeastMove.Lid && pose.Blink <= 0.02f)) return;
            if (part.Move == BeastMove.Spark && !Sparking(part, pose)) return;
            RectInt area = part.Area;
            float px = part.Pivot.x, py = part.Pivot.y, fold = 1f, slideX = 0f, slideY = 0f, moveX = 0f, moveY = 0f;
            int lidFloor = int.MinValue, reach = 1;
            float lean = held < 0 ? 0f : _turned[held];
            if (held >= 0)
            {
                Vector2 go = Carried(held, part.Pivot) - part.Pivot;
                moveX = slideX = go.x;
                moveY = slideY = go.y;
            }

            switch (part.Move)
            {
                case BeastMove.Swing:
                {
                    float far = Farthest(part), widest = 0f;
                    int last = Mathf.Min(_cos.Length - 1, Mathf.CeilToInt(far) + 40);
                    for (int d = 0; d < _cos.Length; d++)
                    {
                        if (d > last)
                        {
                            _cos[d] = _cos[last];
                            _sin[d] = _sin[last];
                            continue;
                        }

                        float angle = SwingAngle(part, pose, d) + lean * Mathf.Deg2Rad;
                        _cos[d] = Mathf.Cos(angle);
                        _sin[d] = Mathf.Sin(angle);
                        widest = Mathf.Max(widest, Mathf.Abs(angle));
                    }

                    reach = 2 + Mathf.CeilToInt(2f * Mathf.Sin(Mathf.Min(widest, Mathf.PI) * 0.5f) * far);
                    break;
                }
                case BeastMove.Jaw:
                {
                    // Portée par un membre, elle tourne avec lui et sa charnière se déplace.
                    float turn = part.Carry * pose.Effort * Mathf.Sin(pose.Swim * part.Rate + part.Phase), a = turn * Mathf.Deg2Rad;
                    Vector2 arm = part.Pivot - part.Carrier;
                    moveX += arm.x * Mathf.Cos(a) - arm.y * Mathf.Sin(a) - arm.x;
                    moveY += arm.x * Mathf.Sin(a) + arm.y * Mathf.Cos(a) - arm.y;
                    jaw += turn + lean;
                    reach = 2 + Mathf.CeilToInt(2f * Mathf.Sin(Mathf.Abs(jaw) * Mathf.Deg2Rad * 0.5f) * Farthest(part) + (held < 0 ? Mathf.Abs(moveX) + Mathf.Abs(moveY) : 0f));
                    break;
                }
                case BeastMove.Fold:
                    fold = 1f - part.Amount * Mathf.Clamp01(pose.Effort) * (0.5f - 0.5f * Mathf.Cos(pose.Swim * 2f * part.Rate + part.Phase));
                    break;
                case BeastMove.Gaze:
                    slideX += Mathf.Round(pose.Gaze.x * part.Amount);
                    slideY += Mathf.Round(pose.Gaze.y * part.Amount);
                    reach = Mathf.CeilToInt(part.Amount) + 1;
                    break;
                case BeastMove.Lid:
                    lidFloor = Mathf.CeilToInt(area.yMax - pose.Blink * area.height);
                    break;
            }

            int goX = held < 0 ? 0 : Round(moveX), goY = held < 0 ? 0 : Round(moveY);
            if (held >= 0) reach++;
            // Une ligne de vide reste toujours autour, pour le contour.
            int x0 = Mathf.Max(1, area.xMin - reach + goX + Margin), x1 = Mathf.Min(Width - 1, area.xMax + reach + goX + _far + Margin);
            int y0 = Mathf.Max(1, area.yMin - reach - _high + goY + Margin), y1 = Mathf.Min(Height - 1, area.yMax + reach + _high + goY + Margin);
            if (x0 >= x1 || y0 >= y1) return;
            _left = Mathf.Min(_left, x0);
            _right = Mathf.Max(_right, x1);
            _low = Mathf.Min(_low, y0);
            _top = Mathf.Max(_top, y1);

            Color32[] pixels = part.Pixels, work = _work;
            var dark = new Color32(74, 20, 34, 255);
            int w = area.width, h = area.height, ox = area.xMin, oy = area.yMin, stride = Width;
            float throatEnd = throat ? px + Mathf.Max(1f, area.xMax - px) * part.Flex : float.MaxValue;
            for (int x = x0; x < x1; x++)
            {
                float qx = x - Margin - _dx[x];
                if (qx > throatEnd) continue;
                int down = Margin + _dy[x];
                if (part.Move == BeastMove.Swing || part.Move == BeastMove.Jaw)
                {
                    float ax = qx - px - moveX;
                    bool swing = part.Move == BeastMove.Swing;
                    float c = 1f, s = 0f;
                    if (!swing)
                    {
                        float a = jaw * (part.Soft <= 0f ? 1f : Mathf.SmoothStep(0f, 1f, (ax + part.Soft * 0.5f) / part.Soft)) * Mathf.Deg2Rad;
                        c = Mathf.Cos(a);
                        s = Mathf.Sin(a);
                    }

                    for (int y = y0; y < y1; y++)
                    {
                        float ay = y - down - py - moveY;
                        if (swing)
                        {
                            int d = (int)((float)Math.Sqrt(ax * ax + ay * ay) + 0.5f);
                            if (d >= _cos.Length) d = _cos.Length - 1;
                            c = _cos[d];
                            s = _sin[d];
                        }

                        int ix = Round(px + ax * c + ay * s) - ox;
                        if (ix < 0 || ix >= w) continue;
                        int iy = Round(py - ax * s + ay * c) - oy;
                        if (iy < 0 || iy >= h) continue;
                        Color32 pixel = pixels[iy * w + ix];
                        if (pixel.a < 128) continue;
                        pixel.a = 255;
                        work[y * stride + x] = throat ? dark : pixel;
                    }

                    continue;
                }

                // Les autres pièces glissent par colonnes entières.
                if (part.Move == BeastMove.Fold) qx = px + (qx - px) / fold;
                int column = Round(qx - slideX) - ox;
                if (column < 0 || column >= w) continue;
                int shift = down + Round(slideY) + oy;
                int from = Mathf.Max(0, lidFloor == int.MinValue ? 0 : lidFloor - oy);
                for (int iy = from; iy < h; iy++)
                {
                    int y = iy + shift;
                    if (y < 1 || y >= Height - 1) continue;
                    Color32 pixel = pixels[iy * w + column];
                    if (pixel.a < 128) continue;
                    pixel.a = 255;
                    work[y * stride + x] = pixel;
                }
            }
        }

        /// <summary>Le même contour sélectif que <c>PixelShading.SelectiveOutline</c>, sans allocation.</summary>
        private void Outline()
        {
            Array.Copy(_work, Result, _work.Length);
            int stride = Width;
            Color32[] work = _work;
            for (int y = Mathf.Max(1, _low - 1); y < Mathf.Min(Height - 1, _top + 1); y++)
            {
                int end = y * stride + Mathf.Min(Width - 1, _right + 1);
                for (int i = y * stride + Mathf.Max(1, _left - 1); i < end; i++)
                {
                    if (work[i].a != 0) continue;
                    Color32 right = work[i + 1], left = work[i - 1], above = work[i + stride], below = work[i - stride];
                    if ((right.a | left.a | above.a | below.a) == 0) continue;
                    // Un pixel vide vaut zéro partout : la somme ne compte que ses voisins pleins.
                    float count = 255f * ((right.a + left.a + above.a + below.a) / 255);
                    float r = (right.r + left.r + above.r + below.r) / count;
                    float g = (right.g + left.g + above.g + below.g) / count;
                    float b = (right.b + left.b + above.b + below.b) / count;
                    bool lit = below.a != 0 && above.a == 0;
                    float force = lit ? _inkForce * 0.45f : _inkForce, keep = 1f - force;
                    r = r * (lit ? 0.50f : 0.28f) * keep + _ink.r * force;
                    g = g * (lit ? 0.52f : 0.30f) * keep + _ink.g * force;
                    b = b * (lit ? 0.60f : 0.40f) * keep + _ink.b * force;
                    Result[i] = new Color32((byte)(r * 255f + 0.5f), (byte)(g * 255f + 0.5f), (byte)(b * 255f + 0.5f), 255);
                }
            }
        }
    }
}
