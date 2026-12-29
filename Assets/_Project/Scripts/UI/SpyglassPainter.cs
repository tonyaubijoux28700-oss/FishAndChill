using System;
using System.Collections.Generic;
using FishAndChill.World;
using UnityEngine;

namespace FishAndChill.UI
{
    /// <summary>
    /// Ce qui vit sur l'eau dans la longue-vue du phare : baleines à bosse, attaque de Tuna (<see cref="TunaStrike"/>), gerbes,
    /// écume, gouttes et reflets, pixel par pixel. Calcul pur, sans objet Unity : <see cref="LighthouseLookout"/> le lance en
    /// arrière-plan puis envoie <see cref="Pixels"/> à l'écran. Coordonnées de la vue 960×540, y vers le bas ; en largeur, tout est
    /// rangé dans le paysage entier et <see cref="View.Camera"/> dit où l'on regarde.
    /// </summary>
    public sealed class SpyglassPainter
    {
        /// <summary>La partie peinte de la vue : le verre de la longue-vue.</summary>
        public const int Size = 500, Left = 230, Top = 20;
        public const float WhaleScaleFar = 0.55f, WhaleScaleNear = 1.5f;

        /// <summary>Un dessin source, première ligne en haut.</summary>
        public sealed class Art
        {
            public readonly int Width, Height;
            public readonly Color32[] Pixels;
            private float[] _points;

            /// <param name="bottomUp">Pixels rangés comme une texture Unity (première ligne en bas).</param>
            public Art(int width, int height, Color32[] bottomUp)
            {
                Width = width;
                Height = height;
                Pixels = new Color32[bottomUp.Length];
                for (int y = 0; y < height; y++) Array.Copy(bottomUp, (height - 1 - y) * width, Pixels, y * width, width);
            }

            /// <summary>Points pleins (x, y), serrés pour qu'un corps courbé n'ait pas de trous.</summary>
            public float[] Points()
            {
                if (_points != null) return _points;
                var list = new List<float>();
                for (float y = 0f; y < Height; y += 0.7f)
                for (float x = 0f; x < Width; x += 0.52f)
                    if (Pixels[(int)y * Width + (int)x].a >= 40) { list.Add(x); list.Add(y); }
                return _points = list.ToArray();
            }
        }

        /// <summary>Ce qu'il faut peindre cette fois.</summary>
        public struct View
        {
            public float Delta;
            public int Light;       // 0 jour, 1 soir, 2 nuit
            public float Camera;    // décalage du regard dans le paysage
            public float DiscX;     // lune ou soleil, dans la vue
            public float Strike;    // secondes de l'attaque, NaN sans
            public float StrikeX;   // place de l'attaque dans le paysage
        }

        private struct Drop { public float X, Y, Vx, Vy, R, Age, Life, Cut; }
        private struct Ring { public float X, Y, R, V, Age, Life; }
        private struct Sheet { public float X, Y, W, H, Age, Life, Seed, Lean; }

        // Les baleines du calme, avant et après : instant, place, ligne d'eau, taille.
        private static readonly Vector4[] Calm =
        {
            new Vector4(0.3f, 430f, 330f, 0.95f), new Vector4(1.6f, 640f, 300f, 0.7f), new Vector4(3f, 470f, 392f, 1.35f), new Vector4(5.8f, 660f, 318f, 0.85f),
            new Vector4(7f, 440f, 410f, 1.5f), new Vector4(8.8f, 560f, 322f, 0.9f), new Vector4(18.7f, 640f, 262f, 0.4f),
        };

        private static readonly Color32[][] Foams =
        {
            new[] { Rgb(250, 253, 255), Rgb(206, 226, 240), Rgb(140, 182, 212), Rgb(70, 140, 180) },
            new[] { Rgb(255, 240, 226), Rgb(240, 190, 170), Rgb(170, 120, 140), Rgb(120, 80, 110) },
            new[] { Rgb(216, 228, 246), Rgb(142, 166, 204), Rgb(70, 94, 142), Rgb(36, 56, 100) },
        };

        private static readonly Vector3[] Sun = { new Vector3(1f, 1f, 1f), new Vector3(1f, 0.78f, 0.72f), new Vector3(0.56f, 0.66f, 0.90f) };
        private static readonly Vector4[] Rim = { new Vector4(255, 255, 255, 0.12f), new Vector4(255, 190, 120, 0.6f), new Vector4(170, 196, 236, 0.72f) };
        private const float Hinge = 82f, HingeOff = -14f;

        private readonly Art _whale, _fluke, _throat, _jaw, _body, _sparks;
        private readonly Color32[] _pixels = new Color32[Size * Size], _under = new Color32[Size * Size], _lit = new Color32[Size * Size];
        private readonly bool[] _glow = new bool[Size * Size];
        private readonly List<Drop> _drops = new List<Drop>();
        private readonly List<Ring> _rings = new List<Ring>();
        private readonly List<Sheet> _sheets = new List<Sheet>();
        private readonly HashSet<int> _done = new HashSet<int>();
        private readonly Dictionary<int, WhaleKind> _doing = new Dictionary<int, WhaleKind>();
        private readonly System.Random _random = new System.Random(7);
        private float _clock, _camera;
        private int _light;
        private Color32[] _foam = Foams[0];

        public SpyglassPainter(Art whale, Art fluke, Art throat, Art jaw, Art body, Art sparks)
        {
            _whale = whale;
            _fluke = fluke;
            _throat = throat;
            _jaw = jaw;
            _body = body;
            _sparks = sparks;
        }

        /// <summary>L'image peinte (<see cref="Size"/>×<see cref="Size"/>, première ligne en haut).</summary>
        public Color32[] Pixels => _pixels;

        /// <summary>Oublie gerbes et gouttes : on vient de se remettre à la longue-vue.</summary>
        public void Reset()
        {
            _drops.Clear();
            _rings.Clear();
            _sheets.Clear();
            _done.Clear();
            _doing.Clear();
        }

        /// <summary>Peint l'instant suivant. <paramref name="whales"/> : le troupeau, places dans le paysage de la longue-vue.</summary>
        public void Paint(View view, List<WhalePose> whales)
        {
            _clock += view.Delta;
            _camera = view.Camera;
            _light = Mathf.Clamp(view.Light, 0, 2);
            _foam = Foams[_light];
            Array.Clear(_pixels, 0, _pixels.Length);
            Array.Clear(_under, 0, _under.Length);
            Array.Clear(_glow, 0, _glow.Length);
            DrawRings();
            Age(view.Delta);

            for (int i = 0; i < whales.Count; i++) DrawPose(whales[i]);
            bool strike = !float.IsNaN(view.Strike);
            if (strike) DrawStrike(view.Strike, view.StrikeX);

            Shine(view.DiscX);
            if (strike && view.Strike > TunaStrike.Leap && view.Strike < 18f) Reflect();
            for (int i = 0; i < _pixels.Length; i++) if (_pixels[i].a == 0) _pixels[i] = _under[i];
            DrawSheets();
            DrawDrops();
        }

        // ---------- Le troupeau ----------

        /// <summary>Taille d'une baleine selon sa ligne d'eau : plus basse dans l'image, plus près.</summary>
        public static float ScaleAt(float waterline) => Mathf.Lerp(WhaleScaleFar, WhaleScaleNear, Mathf.InverseLerp(260f, 420f, waterline));

        private void DrawPose(WhalePose pose)
        {
            float s = ScaleAt(pose.Y);
            bool begins = !_doing.TryGetValue(pose.Id, out WhaleKind before) || before != pose.Kind;
            _doing[pose.Id] = pose.Kind;
            switch (pose.Kind)
            {
                case WhaleKind.Back: Roll(pose.Progress, pose.X, pose.Y, s, pose.FacingRight); break;
                case WhaleKind.Tail: Dive(pose.Progress, pose.X, pose.Y, s, pose.FacingRight); break;
                case WhaleKind.Breach:
                    Breach(pose.Progress * 0.88f, pose.X, pose.Y, s, pose.FacingRight);
                    if (begins) LeapOut(pose.X, pose.Y, s);
                    break;
                case WhaleKind.Splash:
                    if (begins) FallBack(pose.X + (pose.FacingRight ? 45f : -45f) * s, pose.Y, s);
                    break;
            }
        }

        /// <summary>Le dos roule : la tête affleure, le souffle monte, puis la dorsale s'enfonce.</summary>
        private void Roll(float k, float x, float water, float s, bool right)
        {
            float a = Mathf.Lerp(0.34f, -0.42f, TunaStrike.Ease(0f, 1f, k)), high = Mathf.Sin(k * Mathf.PI), way = right ? -1f : 1f;
            float noseX = x + way * (-70f - Mathf.Lerp(-6f, 16f, k)) * s, noseY = water + Mathf.Lerp(-2f, 30f, k) * s + (1f - high) * 20f * s - 9f * s;
            DrawWhale(noseX, noseY, Mathf.PI + a, s, water, true, right, 128f);
            Collar(x - way * Mathf.Lerp(28f, -22f, k) * s, 50f * s * high + 4f, water, 0.6f * s);
            if (k <= 0.18f || k >= 0.38f) return;
            float root = Mathf.Sqrt(s);
            for (int i = 0; i < 9; i++)
                Spray(x - way * 38f * s + (Roll01() - 0.5f) * 3f, water - 16f * s, way * (Roll01() - 0.35f) * 22f * s, -(110f + Roll01() * 90f) * root, (1f + Roll01() * 1.3f) * root, 0.5f + Roll01() * 0.7f, water);
        }

        /// <summary>La queue se dresse puis glisse sous l'eau.</summary>
        private void Dive(float k, float x, float water, float s, bool right)
        {
            float at = x + (right ? -34f : 34f) * s, rise = Mathf.Sin(Mathf.Clamp01(k * 1.05f) * Mathf.PI) * 46f * s - 6f * s, size = s * 0.95f, step = 0.6f / size;
            for (float yy = 0f; yy < _fluke.Height; yy += step)
            for (float xx = 0f; xx < _fluke.Width; xx += step)
            {
                Color32 c = _fluke.Pixels[(int)yy * _fluke.Width + (int)xx];
                float y = water - rise + yy * size;
                if (c.a >= 40 && y <= water) Put(at + (xx - 40f) * size, y, c);
            }

            Collar(at, 14f * s, water, 0.7f);
        }

        private void Breach(float k, float x, float water, float s, bool right)
        {
            float q = s / 0.8f, way = right ? -1f : 1f, a = Mathf.Lerp(1.45f, -0.75f, TunaStrike.Ease(0.1f, 1f, k));
            DrawWhale(x - way * k * 62f * q, water + (28f - Mathf.Sin(k * Mathf.PI) * 150f) * q, Mathf.PI - a, s, water, true, right, 999f);
            Collar(x - way * k * 40f * q, 22f * q, water, 1f);
        }

        private void LeapOut(float x, float y, float s)
        {
            Burst(x, y, 60, 0f, 120f, 40f, 3.2f, 14f);
            Gush(x, y, 24f * s / 0.8f, 42f * s / 0.8f, 0.9f);
        }

        private void FallBack(float x, float y, float s)
        {
            float q = s / 0.8f;
            Burst(x, y, 170, 0f, 190f, 75f * q, 3.4f, 34f * q);
            Gush(x + 2f, y, 58f * q, 78f * q, 1.5f);
            Gush(x - 4f, y + 2f, 40f * q, 52f * q, 1.9f);
            Circle(x, y, 18f * q, 34f, 4f);
        }

        /// <summary>Une baleine entière : bout du museau, angle, taille ; rien sous la ligne d'eau. <paramref name="until"/> : coupée à cette distance du museau.</summary>
        private void DrawWhale(float x, float y, float angle, float scale, float water, bool belly, bool right, float until)
        {
            float step = 0.62f / Mathf.Max(0.6f, scale), side = belly ? -1f : 1f, bright = _light == 2 ? 1.4f : 1.1f, ca = Mathf.Cos(angle), sa = Mathf.Sin(angle);
            for (float yy = 0f; yy < _whale.Height; yy += step)
            for (float xx = 0f; xx < _whale.Width; xx += step)
            {
                Color32 c = _whale.Pixels[(int)yy * _whale.Width + (int)xx];
                if (c.a < 40 || 190f - xx > until) continue;
                float s = (190f - xx) * scale, d = (49f - yy) * scale * side, dx = -s * ca - sa * d, py = y + s * sa - ca * d;
                if (py > water + Mathf.Sin((x + dx) * 0.2f + _clock * 4f) * 1.2f) continue;
                Put(right ? x - dx : x + dx, py, Mul(c, bright));
            }
        }

        // ---------- L'attaque ----------

        private bool Once(int id) => _done.Add(id);

        private void DrawStrike(float t, float at)
        {
            const float water = TunaStrike.Waterline;
            for (int i = 0; i < Calm.Length; i++)
            {
                float u = t - Calm[i].x, s = Calm[i].w, x = at + Calm[i].y - u * 7f * s;
                if (u > 0f && u < 3f) Roll(u / 3f, x, Calm[i].z, s, false);
                else if (u >= 3f && u < 4.6f) Dive((u - 3f) / 1.6f, x, Calm[i].z, s, false);
            }

            // Un saut paisible, pour qu'on ne se méfie pas.
            float play = t - TunaStrike.PlayfulLeap;
            if (play > 0f && play < TunaStrike.PlayfulTime)
            {
                Breach(play / TunaStrike.PlayfulTime, at + 535f, 350f, 0.8f, false);
                if (Once(1)) LeapOut(at + 537f, 350f, 0.8f);
            }

            if (play > 1.62f && play < 3f && Once(2)) FallBack(at + 490f, 350f, 0.8f);

            // La mer s'est vidée ; des bulles montent, puis la proie bondit.
            float rise = at + TunaStrike.RiseX, dive = at + TunaStrike.DiveX;
            if (t > TunaStrike.Rise - 1.6f && t < TunaStrike.Rise + 0.2f && Roll01() < 0.6f)
                Spray(rise + (Roll01() - 0.5f) * 90f, water + (Roll01() - 0.5f) * 12f, 0f, -22f - Roll01() * 20f, 1.5f + Roll01() * 1.6f, 0.5f, water + 9f);
            if (t > 18f && t < 21f && Roll01() < 0.35f)
                Spray(dive + (Roll01() - 0.5f) * 60f, water + (Roll01() - 0.5f) * 12f, 0f, -16f - Roll01() * 14f, 1.2f + Roll01() * 1.4f, 0.6f, water + 9f);
            if (t > TunaStrike.Leap && t < TunaStrike.Bite)
            {
                float u = t - TunaStrike.Leap, k = u / (TunaStrike.Bite - TunaStrike.Leap);
                DrawWhale(rise - 3f, water + 70f - Mathf.Sin(k * 1.5f) * 262f, Mathf.PI * 0.5f + Mathf.Sin(u * 3f) * 0.05f, 1f, water, false, false, 999f);
                Collar(rise, 30f, water, 1f);
                if (Once(3))
                {
                    Burst(rise, water, 120, 0f, 210f, 46f, 3f, 20f);
                    Gush(rise, water, 44f, 90f, 1.1f);
                    Circle(rise, water, 20f, 40f, 4f);
                }
            }

            if (t > TunaStrike.Rise - 0.1f && t < 20f) DrawTuna(t, at, rise, dive);
        }

        private void DrawTuna(float t, float at, float rise, float dive)
        {
            const float water = TunaStrike.Waterline, length = TunaStrike.BodyLength, up = TunaStrike.SurfaceAt, down = TunaStrike.DiveAt;
            float head = TunaStrike.HeadAt(t), open = TunaStrike.JawAt(t);
            if (head - length > down + 40f) return;
            Strip(_throat, head, at, open * -0.09f, 0, false);
            if (t >= TunaStrike.Bite) Swallow(t, head, at);
            Strip(_jaw, head, at, open * 0.62f, 1, false);
            Strip(_body, head, at, open * -0.45f, 0, false);
            if (TunaStrike.Sparks(t)) Strip(_sparks, head, at, open * -0.45f, 0, true);

            // L'eau bouillonne là où il sort et là où il plonge.
            if (head > up && head - length < up)
            {
                float g = Girth(head - up);
                Collar(rise, g + 8f, water, 1.8f);
                if (Roll01() < 0.9f) Burst(rise, water, 5, 0f, 90f, 55f, 2.2f, g);
            }

            if (head > down && head - length < down)
            {
                float g = Girth(head - down);
                Collar(dive, g + 10f, water, 2.4f);
                if (Roll01() < 0.95f) Burst(dive, water, 9, -6f, 150f * (g / 50f) + 40f, 70f, 2.6f, g);
            }

            for (int i = 0; i < 5; i++)
            {
                Vector2 p = TunaStrike.Path(head - Roll01() * 430f, out _);
                if (p.y < water - 15f) Spray(at + p.x + (Roll01() - 0.5f) * 50f, p.y + (Roll01() - 0.5f) * 40f, (Roll01() - 0.5f) * 14f, Roll01() * 30f, 1f + Roll01() * 0.9f, 1.3f, water);
            }

            if (head > up - 8f && Once(4))
            {
                Burst(rise, water, 380, 0f, 350f, 105f, 3.8f, 46f);
                Gush(rise - 46f, water, 54f, 150f, 1.6f, -0.5f);
                Gush(rise + 48f, water, 54f, 165f, 1.7f, 0.5f);
                Gush(rise, water + 4f, 92f, 84f, 2.1f);
                Circle(rise, water, 40f, 74f, 5f);
                Circle(rise, water, 22f, 46f, 5f);
            }

            if (head > down - 20f && Once(5))
            {
                Burst(dive, water, 460, 0f, 370f, 130f, 4f, 50f);
                Gush(dive - 50f, water, 62f, 190f, 1.9f, -0.5f);
                Gush(dive + 50f, water, 62f, 175f, 1.8f, 0.5f);
                Gush(dive, water + 4f, 110f, 110f, 2.5f);
                Circle(dive, water, 40f, 84f, 6f);
                Circle(dive, water, 24f, 52f, 6f);
                Circle(dive, water, 10f, 30f, 6f);
            }

            if (head - 440f > down && Once(6))
            {
                Burst(dive, water, 120, 0f, 190f, 40f, 3f, 14f);
                Gush(dive, water, 34f, 80f, 1.4f);
            }
        }

        private static float Girth(float along) => along < 130f ? 52f : Mathf.Lerp(48f, 8f, Mathf.Clamp01((along - 130f) / 320f));

        /// <summary>Une couche de Tuna, couchée le long du chemin. <paramref name="part"/> 0 : le crâne se lève, 1 : la mâchoire du bas s'ouvre.</summary>
        private void Strip(Art art, float head, float at, float open, int part, bool glow)
        {
            float[] points = art.Points();
            for (int i = 0; i < points.Length; i += 2)
            {
                float s = TunaStrike.BodyLength - points[i], d = 103.5f - points[i + 1];
                Color32 c = art.Pixels[(int)points[i + 1] * art.Width + (int)points[i]];
                if (s > 330f) d *= 1f - 0.93f * Mathf.Pow((s - 330f) / 118f, 1.5f);   // la queue finit en pointe
                float turn = part == 0 ? (s < 112f ? open * TunaStrike.Ease(112f, 60f, s) : 0f) : s < Hinge + 14f ? open * TunaStrike.Ease(Hinge + 14f, Hinge - 6f, s) : 0f;
                if (turn != 0f)
                {
                    float cos = Mathf.Cos(turn), sin = Mathf.Sin(turn), ds = s - Hinge, dd = d - HingeOff;
                    s = Hinge + ds * cos - dd * sin;
                    d = HingeOff + ds * sin + dd * cos;
                }

                Bend(head, s, d, at, c, glow);
            }
        }

        /// <summary>La baleine en travers de la gueule, tête dehors, qui glisse peu à peu dans la gorge.</summary>
        private void Swallow(float t, float head, float at)
        {
            float slide = Mathf.Lerp(-92f, 150f, TunaStrike.Ease(TunaStrike.Bite + 0.55f, TunaStrike.Bite + 3f, t));
            float struggle = t < TunaStrike.Bite + 1.8f ? Mathf.Sin(t * 17f) * 0.05f : 0f;
            float[] points = _whale.Points();
            for (int i = 0; i < points.Length; i += 2)
            {
                float s = 190f - points[i], d = 49f - points[i + 1], q = slide + s;
                Color32 c = _whale.Pixels[(int)points[i + 1] * _whale.Width + (int)points[i]];
                d = d * -0.92f * Mathf.Lerp(1f, 0.62f, TunaStrike.Ease(40f, 130f, q)) - 19f + (s < 70f ? (s - 88f) * struggle : 0f) + Mathf.Lerp(0f, 10f, TunaStrike.Ease(60f, 140f, q));
                Bend(head, q, d, at, Mul(c, 0.96f), false);
            }
        }

        private void Bend(float head, float s, float d, float at, Color32 c, bool glow)
        {
            Vector2 p = TunaStrike.Path(head - s, out Vector2 way);
            float x = at + p.x - way.y * d, y = p.y + way.x * d;
            if (y > TunaStrike.Waterline + Mathf.Sin(x * 0.18f + _clock * 5f) * 1.5f) return;
            int i = Put(x, y, c);
            if (i >= 0) _glow[i] = glow;
        }

        // ---------- L'eau ----------

        private float Roll01() => (float)_random.NextDouble();

        private void Spray(float x, float y, float vx, float vy, float r, float life, float cut) =>
            _drops.Add(new Drop { X = x, Y = y, Vx = vx, Vy = vy, R = r, Life = life, Cut = cut });

        private void Burst(float x, float y, int count, float vx, float vy, float spread, float size, float width)
        {
            for (int i = 0; i < count; i++)
            {
                float a = (Roll01() - 0.5f) * 2f, k = Roll01();
                Spray(x + a * width, y - Roll01() * 4f, vx + a * spread, -vy * (0.25f + k * 0.85f) * (1f - Mathf.Abs(a) * 0.45f), size * (0.35f + Roll01() * 0.9f) * (1f - k * 0.45f), 1.1f + Roll01() * 1.5f, y);
            }
        }

        private void Circle(float x, float y, float r, float v, float life) => _rings.Add(new Ring { X = x, Y = y, R = r, V = v, Life = life });

        private void Gush(float x, float y, float w, float h, float life, float lean = 0f) => _sheets.Add(new Sheet { X = x, Y = y, W = w, H = h, Life = life, Seed = Roll01() * 99f, Lean = lean });

        private void Age(float dt)
        {
            for (int i = _sheets.Count - 1; i >= 0; i--)
            {
                Sheet s = _sheets[i];
                s.Age += dt;
                if (s.Age < s.Life) _sheets[i] = s;
                else _sheets.RemoveAt(i);
            }

            int kept = 0;
            for (int i = 0; i < _drops.Count; i++)
            {
                Drop d = _drops[i];
                d.Age += dt;
                d.Vy += 330f * dt;
                d.X += d.Vx * dt;
                d.Y += d.Vy * dt;
                d.Vx *= 1f - 0.5f * dt;
                if (d.Age < d.Life && (d.Y <= d.Cut + 3f || d.Vy <= 0f)) _drops[kept++] = d;
            }

            _drops.RemoveRange(kept, _drops.Count - kept);
            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                Ring r = _rings[i];
                r.Age += dt;
                r.R += r.V * dt;
                r.V *= 1f - 0.6f * dt;
                if (r.Age < r.Life) _rings[i] = r;
                else _rings.RemoveAt(i);
            }
        }

        private static float Hash(float n)
        {
            float v = Mathf.Sin(n * 127.1f) * 437.585f;
            return v - Mathf.Floor(v);
        }

        private static float Noise(float x)
        {
            float i = Mathf.Floor(x), f = x - i, u = f * f * (3f - 2f * f);
            return Hash(i) * (1f - u) + Hash(i + 1f) * u;
        }

        /// <summary>Nappes d'eau projetées : jets dentelés qui montent, se trouent et retombent.</summary>
        private void DrawSheets()
        {
            foreach (Sheet g in _sheets)
            {
                float k = g.Age / g.Life, up = k < 0.32f ? Mathf.Sin(k / 0.32f * Mathf.PI * 0.5f) : 1f - Mathf.Pow((k - 0.32f) / 0.68f, 1.7f), w = g.W * (0.7f + 0.75f * k);
                for (float i = -w; i <= w; i++)
                {
                    float edge = 1f - Mathf.Pow(Mathf.Abs(i) / w, 2.2f);
                    float h = g.H * up * Mathf.Max(0f, edge) * (0.30f + 0.62f * Mathf.Pow(Noise(i * 0.085f + g.Seed), 1.5f) + 0.22f * Noise(i * 0.33f + g.Seed * 3f));
                    if (h < 1f) continue;
                    float foot = g.Y + 2f + Mathf.Round((1f - i * i / (w * w)) * (4f + Noise(i * 0.12f + g.Seed) * 7f) - Noise(i * 0.3f) * 3f), column = Noise(i * 0.42f + g.Seed) * 0.5f;
                    for (float y = 0f; y < h; y++)
                    {
                        float v = y / h, n = column + Noise(y * 0.09f + i * 0.21f + g.Age * 7f) * 0.5f;
                        if (n < k * 1.05f + v * 0.42f - 0.52f) continue;
                        int tone = v > 0.86f || n > 0.60f - v * 0.22f ? 0 : n > 0.42f ? 1 : n > 0.27f ? 2 : 3;
                        Put(g.X + i * (1f + v * 0.35f) + g.Lean * v * v * g.H * 0.3f, foot - y, _foam[tone]);
                    }
                }
            }
        }

        private void DrawDrops()
        {
            foreach (Drop p in _drops)
            {
                float r = p.R * (1f - p.Age / p.Life), way = Mathf.Sign(p.Vy);
                int n = 1 + Mathf.Min(4, (int)(Mathf.Abs(p.Vy) / 90f));
                for (int j = 0; j < n; j++)
                {
                    Put(p.X, p.Y - j * way, _foam[j > 0 ? 1 : 0]);
                    if (r > 1.2f) Put(p.X + 1f, p.Y - j * way, _foam[1]);
                }

                if (r <= 2.6f) continue;
                Put(p.X - 1f, p.Y, _foam[0]);
                Put(p.X, p.Y + 1f, _foam[2]);
                Put(p.X + 1f, p.Y + 1f, _foam[2]);
            }
        }

        /// <summary>Ronds d'écume qui s'élargissent, sous les bêtes.</summary>
        private void DrawRings()
        {
            foreach (Ring f in _rings)
            {
                float k = 1f - f.Age / f.Life, n = Mathf.Max(40f, f.R * 7f);
                for (float i = 0f; i < n; i++)
                {
                    float a = i / n * Mathf.PI * 2f, sin = Mathf.Sin(a);
                    if (Mathf.Sin(a * 7f + f.X) + Mathf.Sin(a * 13f + f.R * 0.05f) + Mathf.Sin(a * 23f + f.Y) < 1.1f - k * 2.2f) continue;
                    int thick = 1 + (int)(k * 2.6f * (1f + sin * 0.6f));
                    for (int j = 0; j < thick; j++)
                    {
                        Color32 c = _foam[j > 0 ? 1 : 0];
                        c.a = (byte)Mathf.Min(249f, 235f * k + 10f);
                        int at = Index(f.X + Mathf.Cos(a) * (f.R - j * 2f), f.Y + sin * (f.R - j * 2f) * 0.24f);
                        if (at >= 0) _under[at] = c;
                    }
                }
            }
        }

        /// <summary>L'écume au pied de ce qui sort de l'eau.</summary>
        private void Collar(float x, float width, float y, float force)
        {
            for (float i = -width; i <= width; i++)
            {
                if (Noise(i * 0.3f + x * 0.1f + _clock * 2f) < 0.34f) continue;
                float h = 1f + (1f - Mathf.Abs(i) / width) * 4f * force * (0.5f + 0.5f * Mathf.Sin(i * 1.3f + _clock * 9f) + 0.4f * Mathf.Sin(i * 0.5f - _clock * 6f));
                float foot = y + 1f + Mathf.Round((Noise(i * 0.17f + _clock) - 0.5f) * 3f);
                for (float j = 0f; j < h; j++) Put(x + i, foot - j, _foam[j > h - 2f ? 0 : 1]);
            }
        }

        // ---------- Pixels ----------

        private int Index(float x, float y)
        {
            int px = Mathf.RoundToInt(x - _camera) - Left, py = Mathf.RoundToInt(y) - Top;
            return px < 0 || py < 0 || px >= Size || py >= Size ? -1 : py * Size + px;
        }

        private int Put(float x, float y, Color32 c)
        {
            int i = Index(x, y);
            if (i < 0) return -1;
            c.a = 255;
            _pixels[i] = c;
            return i;
        }

        /// <summary>La lumière de l'heure sur les bêtes, et un liseré clair du côté de la lune ou du soleil.</summary>
        private void Shine(float discX)
        {
            Vector3 sun = Sun[_light];
            Vector4 rim = Rim[_light];
            Array.Clear(_lit, 0, _lit.Length);
            for (int y = 1; y < Size - 1; y++)
            for (int x = 1; x < Size - 1; x++)
            {
                int i = y * Size + x;
                Color32 c = _pixels[i];
                if (c.a == 0 || _glow[i]) continue;
                float r = c.r * sun.x, g = c.g * sun.y, b = c.b * sun.z;
                if (_pixels[i - Size].a == 0 || _pixels[i + (discX > x + Left ? 1 : -1)].a == 0) Toward(ref r, ref g, ref b, rim, rim.w);
                for (int k = 2; k < 5 && y >= k; k++)
                {
                    if (_pixels[i - Size * k].a != 0) continue;
                    Toward(ref r, ref g, ref b, rim, rim.w * (0.75f - k * 0.13f));
                    break;
                }

                _lit[i] = new Color32((byte)Mathf.Min(255f, r), (byte)Mathf.Min(255f, g), (byte)Mathf.Min(255f, b), 255);
            }

            for (int i = 0; i < _lit.Length; i++) if (_lit[i].a != 0) _pixels[i] = _lit[i];
        }

        private static void Toward(ref float r, ref float g, ref float b, Vector4 to, float t)
        {
            r += (to.x - r) * t;
            g += (to.y - g) * t;
            b += (to.z - b) * t;
        }

        /// <summary>Le reflet sombre de l'attaque sur l'eau, cassé par la houle.</summary>
        private void Reflect()
        {
            const int line = (int)TunaStrike.Waterline - Top;
            for (int y = line + 2; y < Size; y++)
            {
                int from = line - (int)((y - line) * 1.5f);
                if (from < 1) break;
                if ((y + (int)(_clock * 6f)) % 5 == 0) continue;
                int wave = Mathf.RoundToInt(Mathf.Sin(y * 0.5f + _clock * 4f) * (2f + (y - line) * 0.05f));
                for (int x = 12; x < Size - 12; x++)
                {
                    Color32 c = _pixels[from * Size + x + Mathf.Clamp(wave, -12, 11)];
                    int i = y * Size + x;
                    if (c.a >= 250 && _pixels[i].a == 0) _pixels[i] = new Color32((byte)(c.r * 0.35f), (byte)(c.g * 0.42f), (byte)(c.b * 0.6f), 120);
                }
            }
        }

        private static Color32 Rgb(byte r, byte g, byte b) => new Color32(r, g, b, 255);

        private static Color32 Mul(Color32 c, float k) => new Color32((byte)Mathf.Min(255f, c.r * k), (byte)Mathf.Min(255f, c.g * k), (byte)Mathf.Min(255f, c.b * k), 255);
    }
}
