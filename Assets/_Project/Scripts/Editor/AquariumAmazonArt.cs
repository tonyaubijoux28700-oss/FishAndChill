using UnityEngine;

namespace FishAndChill.Editor
{
    /// <summary>Retouche commune aux salles de l'aquarium à 16 px : le passage voûté de gauche, muré depuis l'ascenseur.</summary>
    public static class AquariumAmazonArt
    {
        private const int Room = 32;
        private const int PassageBottom = 51;
        private const int PassageTop = 96;

        /// <summary>
        /// Referme le passage voûté à gauche d'une salle (même découpage pour toutes) : les salles sont devenues des étages
        /// reliés par l'ascenseur. On recopie, colonne par colonne, ce qu'il y a juste sous le passage (mur, sol).
        /// </summary>
        public static void CloseLeftPassage(Color[,] p)
        {
            int h = p.GetLength(1);
            for (int x = 0; x <= Room + 10 && x < p.GetLength(0); x++)
            {
                Color under = p[x, PassageBottom - 3];
                for (int y = PassageBottom - 1; y <= PassageTop + 6 && y < h; y++)
                {
                    p[x, y] = under;
                }
            }
        }
    }
}
