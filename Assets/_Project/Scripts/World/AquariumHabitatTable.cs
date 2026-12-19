using System.Collections.Generic;
using System.Globalization;

namespace FishAndChill.World
{
    /// <summary>
    /// Lecture de la table des milieux de l'aquarium (<c>Data/Milieux_Aquarium.csv</c>, logique pure, testée) : une ligne
    /// par espèce, <c>zone;espece;milieu;comportement;banc;grandeur;bas;haut;plan;detail;allure</c>. « grandeur » vide : la
    /// miniature ; sinon l'échelle du grand dessin (1 = taille de la fiche, 2 = le double). « detail » : l'espèce suivie
    /// par une escorte, la position « x,y » d'un trou ou d'un perchoir, ou le coin « début,fin » où l'espèce reste (nage, fond).
    /// « allure » (facultative) : croisiere, picore, affut, flane ; vide : nage normale (<see cref="AquariumGait"/>).
    /// </summary>
    public static class AquariumHabitatTable
    {
        public sealed class Row
        {
            public string Zone, Species, Habitat, Detail;
            public TankBehaviour Behaviour;
            public SwimGait Gait;
            public int School, Plane;
            public float Size, Low, High;   // Size 0 : la miniature
        }

        private const int Columns = 10;

        public static List<Row> Parse(string text, List<string> errors)
        {
            var rows = new List<Row>();
            string[] lines = (text ?? string.Empty).Replace("\r", string.Empty).Split('\n');
            for (int i = 1; i < lines.Length; i++)   // la première ligne est l'en-tête
            {
                string line = lines[i].Trim('﻿', ' ');
                if (line.Length == 0 || line[0] == '#') continue;
                string[] cells = line.Split(';');
                if (cells.Length < Columns)
                {
                    errors.Add($"ligne {i + 1} : {cells.Length} colonnes au lieu de {Columns}");
                    continue;
                }

                for (int c = 0; c < cells.Length; c++) cells[c] = cells[c].Trim();
                var row = new Row { Zone = cells[0], Species = cells[1], Habitat = cells[2], Detail = cells[9] };
                bool ok = Behaviour(cells[3], out row.Behaviour);
                ok &= int.TryParse(cells[4], out row.School) && row.School >= 1;
                ok &= cells[5].Length == 0 || Number(cells[5], out row.Size);
                ok &= Number(cells[6], out row.Low) & Number(cells[7], out row.High) && row.Low <= row.High;
                ok &= int.TryParse(cells[8], out row.Plane) && row.Plane >= 0 && row.Plane <= 2;
                ok &= AquariumGait.Parse(cells.Length > Columns ? cells[Columns] : string.Empty, out row.Gait);
                if (ok) rows.Add(row);
                else errors.Add($"ligne {i + 1} ({row.Species}) : valeur inconnue ou nombre mal écrit");
            }

            return rows;
        }

        /// <summary>Deux nombres séparés par une virgule (position d'un trou, coin d'une espèce).</summary>
        public static bool Pair(string text, out float x, out float y)
        {
            x = y = 0f;
            string[] parts = (text ?? string.Empty).Split(',');
            return parts.Length == 2 && Number(parts[0], out x) && Number(parts[1], out y);
        }

        private static bool Number(string text, out float value) => float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        private static bool Behaviour(string text, out TankBehaviour behaviour)
        {
            behaviour = TankBehaviour.Swim;
            switch (text)
            {
                case "nage": return true;
                case "fond": behaviour = TankBehaviour.Bottom; return true;
                case "trou": behaviour = TankBehaviour.Hole; return true;
                case "escorte": behaviour = TankBehaviour.Escort; return true;
                case "surface": behaviour = TankBehaviour.Surface; return true;
                case "pose": behaviour = TankBehaviour.Perch; return true;
                default: return false;
            }
        }
    }
}
