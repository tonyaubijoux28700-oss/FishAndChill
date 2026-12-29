using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>
    /// Les petits dessins du défi de la vendeuse de cartes (<see cref="Story.CardDuel"/>) : la carte volée par la poule, vue de
    /// loin (32 px par case), et les étoiles de la série, allumée ou éteinte. Posés par <see cref="CardDuelSetup"/>.
    /// </summary>
    public static class CardDuelArt
    {
        private static readonly Color Ink = new Color(0.13f, 0.09f, 0.10f);

        /// <summary>Cadre bleu de carte rare, fenêtre de mer, un baliste noir à pois blancs, bandeau crème.</summary>
        public static Color[,] MiniCard()
        {
            var cv = new VolumeCanvas(16, 21);
            Color cream = new Color(0.96f, 0.92f, 0.80f), sea = new Color(0.30f, 0.62f, 0.86f), black = new Color(0.12f, 0.13f, 0.22f);
            cv.Piece(VolumeCanvas.Box(1.5f, 1.5f, 14.5f, 19.5f), new Color(0.27f, 0.50f, 0.90f), 2f, (x, y, c) =>
            {
                if (x < 4 || x > 11) return c;
                if (y >= 5 && y <= 11) return x >= 5 && x <= 9 && y >= 7 && y <= 9 || x == 10 && y == 8 ? ((x + y) % 3 == 0 && y > 7 ? Color.white : black) : sea;
                return y >= 13 && y <= 16 || y == 3 ? cream : c;
            });
            return cv.Finish(Ink);
        }

        public static Color[,] Star(bool lit)
        {
            var cv = new VolumeCanvas(24, 24);
            cv.Piece(InStar, lit ? new Color(0.97f, 0.76f, 0.22f) : new Color(0.22f, 0.30f, 0.42f), 3f);
            return cv.Finish(lit ? new Color(0.45f, 0.26f, 0.05f) : new Color(0.08f, 0.12f, 0.20f), 0.8f);
        }

        /// <summary>Étoile à cinq branches arrondies, pointe en haut.</summary>
        private static bool InStar(float x, float y)
        {
            float dx = x - 12f, dy = 12.8f - y;   // la toile a son origine en haut
            float turn = Mathf.PI * 2f / 5f;
            float angle = Mathf.Repeat(Mathf.Atan2(dx, dy) + turn * 0.5f, turn) - turn * 0.5f;   // 0 : dans l'axe d'une branche
            const float outer = 10.2f, inner = 5.2f;
            // Le bord va en ligne droite de la pointe (rayon outer) au creux (rayon inner, un demi-tour de branche plus loin).
            float r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Abs(angle), half = turn * 0.5f;
            float edge = outer * inner * Mathf.Sin(half) / (outer * Mathf.Sin(a) + inner * Mathf.Sin(half - a));
            return r < edge;
        }
    }
}
