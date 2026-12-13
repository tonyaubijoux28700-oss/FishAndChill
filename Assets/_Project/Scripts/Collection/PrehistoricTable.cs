using System;
using System.Collections.Generic;
using System.Globalization;

namespace FishAndChill.Collection
{
    /// <summary>
    /// Lit la table des espèces préhistoriques (<c>Data/Prehistoire.csv</c>), au même format que <see cref="SpeciesTable"/> :
    /// une espèce par ligne, séparateur ;, lignes vides ou commençant par # ignorées. Logique pure, testée.
    /// </summary>
    public static class PrehistoricTable
    {
        public sealed class Result
        {
            public readonly List<PrehistoricRow> Rows = new List<PrehistoricRow>();
            public readonly List<string> Errors = new List<string>();
        }

        public static Result Parse(string text)
        {
            var result = new Result();
            if (string.IsNullOrEmpty(text)) return result;
            Dictionary<string, int> header = null;
            int line = 0;
            foreach (List<string> cells in SpeciesTable.SplitLines(text.TrimStart('﻿')))
            {
                line++;
                if (cells[0].TrimStart().StartsWith("#") || (cells.Count == 1 && cells[0].Trim().Length == 0)) continue;
                if (header == null)
                {
                    header = new Dictionary<string, int>();
                    for (int i = 0; i < cells.Count; i++) header[SpeciesTable.Normalize(cells[i])] = i;
                    continue;
                }

                try
                {
                    result.Rows.Add(ReadRow(cells, header));
                }
                catch (FormatException error)
                {
                    result.Errors.Add($"ligne {line} : {error.Message}");
                }
            }

            return result;
        }

        private static PrehistoricRow ReadRow(List<string> cells, Dictionary<string, int> header)
        {
            string Cell(string column) => header.TryGetValue(SpeciesTable.Normalize(column), out int i) && i < cells.Count ? cells[i].Trim() : string.Empty;

            string id = Cell("Id");
            if (id.Length == 0) throw new FormatException("identifiant vide");
            float Number(string column)
            {
                string value = Cell(column);
                if (float.TryParse(value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out float f) && f > 0f) return f;
                throw new FormatException($"{id} : « {value} » n'est pas un nombre (colonne {column})");
            }

            var row = new PrehistoricRow
            {
                Id = id,
                Name = Cell("Nom"),
                ScientificName = Cell("Scientifique"),
                Zone = Cell("Zone"),
                Period = Cell("Periode"),
                AgeMillionYears = (int)Number("Age"),
                MinSizeCm = Number("TailleMin"),
                MaxSizeCm = Number("TailleMax"),
                Pieces = (int)Number("Morceaux"),
                Feminine = SpeciesTable.Normalize(Cell("Genre")).StartsWith("f"),
                Taste = DietRules.Parse(Cell("Gout")),
                Habitat = Cell("Milieu"),
                BottomDweller = Bottom(Cell("Allure"), id),
                Description = Cell("Description"),
            };
            if (GeologicTime.IndexOf(row.Period) < 0) throw new FormatException($"{id} : époque « {row.Period} » inconnue");
            if (row.Habitat.Length == 0) throw new FormatException($"{id} : pas de milieu naturel");
            if (row.MaxSizeCm < row.MinSizeCm) throw new FormatException($"{id} : TailleMax plus petite que TailleMin");
            return row;
        }

        /// <summary>Colonne « Allure » : vrai pour « fond », faux pour « nage ».</summary>
        private static bool Bottom(string text, string id)
        {
            string value = SpeciesTable.Normalize(text);
            if (value != "fond" && value != "nage") throw new FormatException($"{id} : allure « {text} » inconnue (nage, fond)");
            return value == "fond";
        }

        /// <summary>« 5 à 8 m », « 1,3 à 2,7 m », ou en centimètres si les plus grands font moins d'un mètre.</summary>
        public static string SizeText(float minCm, float maxCm)
        {
            CultureInfo french = CultureInfo.GetCultureInfo("fr-FR");
            if (maxCm < 100f) return $"{minCm.ToString("0", french)} à {maxCm.ToString("0", french)} cm";
            string Meters(float cm) => (Math.Round(cm / 10f, MidpointRounding.AwayFromZero) / 10.0).ToString("0.#", french);
            return $"{Meters(minCm)} à {Meters(maxCm)} m";
        }
    }
}
