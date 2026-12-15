using System;
using System.Collections.Generic;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Découpe une bête en pièces pendant qu'elle se dessine : après chaque étape, ce qui vient de changer devient une pièce avec
    /// sa façon de bouger. Comme le dessin se fait de l'arrière vers l'avant, ce qui est caché dessous reste entier et peut se
    /// découvrir quand la pièce bouge. Coordonnées y depuis le bas.
    /// </summary>
    public sealed class BeastCutter
    {
        /// <summary>La découpe en cours, ou rien quand on dessine normalement.</summary>
        public static BeastCutter Active;

        public readonly List<BeastPart> Parts = new List<BeastPart>();
        public BodyWave Wave;
        public Color Ink = Color.black;
        public float InkForce = 0.45f;
        public int Width;
        public int Height;
        private Color[,] _last;
        private int _behind;

        /// <summary>Dessine avec <paramref name="draw"/> et rend les pièces.</summary>
        public static BeastCutter Run(Action draw)
        {
            Active = new BeastCutter();
            try
            {
                draw();
                return Active;
            }
            finally
            {
                Active = null;
            }
        }

        /// <summary>Les prochaines pièces sont portées par l'échine à ce point, sans se courber (corps de serpent).</summary>
        public void Hold(Vector2 anchor, float turn)
        {
            _held = true;
            _anchor = anchor;
            _turn = turn;
        }

        /// <summary>Les prochaines pièces se courbent de nouveau avec le corps.</summary>
        public void Release() => _held = false;

        private bool _held;
        private Vector2 _anchor;
        private float _turn;

        private void Add(BeastPart part)
        {
            part.Held = _held;
            part.Anchor = _anchor;
            part.Turn = _turn;
            Parts.Add(part);
        }

        public BeastPainter Painter() => new BeastPainter(Parts.ToArray(), Width, Height, Wave, Ink, InkForce);

        /// <summary>Tout ce qui a changé depuis la dernière découpe devient une pièce (ou seulement ce que retient <paramref name="where"/>).</summary>
        public void Cut(Color[,] p, BeastPart part, Func<int, int, bool> where = null)
        {
            Width = p.GetLength(0);
            Height = p.GetLength(1);
            if (_last == null) _last = new Color[Width, Height];
            var mine = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                if (p[x, y] == _last[x, y] || (where != null && !where(x, y))) continue;
                mine[x, y] = p[x, y];
                _last[x, y] = p[x, y];
            }

            Fill(part, mine);
            if (part.Pixels.Length > 0) Add(part);
        }

        /// <summary>Une pièce dessinée à part, entière, et glissée derrière toutes les autres (nageoire dont l'attache est cachée par le corps).</summary>
        public void Behind(int width, int height, Action<Color[,]> draw, BeastPart part)
        {
            var p = new Color[width, height];
            draw(p);
            Fill(part, p);
            Parts.Insert(_behind++, part);
        }

        /// <summary>Vrai si ce pixel a changé depuis la dernière découpe.</summary>
        public bool Fresh(Color[,] p, int x, int y) => _last == null || p[x, y] != _last[x, y];

        /// <summary>Une paupière ronde, de la couleur de la peau voisine.</summary>
        public void Lid(Vector2 at, float rx, float ry, Color skin)
        {
            var p = new Color[Width, Height];
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                float u = (x - at.x) / rx, v = (y - at.y) / ry;
                if (u * u + v * v > 1f) continue;
                p[x, y] = PixelArtShade(skin, v < -0.55f ? 0.62f : 0.9f + 0.2f * v);
            }

            var part = new BeastPart { Name = "Paupière", Move = BeastMove.Lid, Pivot = at };
            Fill(part, p);
            Add(part);
        }

        private static Color PixelArtShade(Color c, float light) => Player.PixelShading.Shade(c, light);

        private static void Fill(BeastPart part, Color[,] p)
        {
            int w = p.GetLength(0), h = p.GetLength(1), x0 = w, x1 = -1, y0 = h, y1 = -1;
            for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (p[x, y].a < 0.5f) continue;
                x0 = Mathf.Min(x0, x);
                x1 = Mathf.Max(x1, x);
                y0 = Mathf.Min(y0, y);
                y1 = Mathf.Max(y1, y);
            }

            part.Area = x1 < 0 ? new RectInt() : new RectInt(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
            part.Pixels = new Color32[part.Area.width * part.Area.height];
            for (int x = 0; x < part.Area.width; x++)
            for (int y = 0; y < part.Area.height; y++) part.Pixels[y * part.Area.width + x] = p[x0 + x, y0 + y];
        }
    }
}
