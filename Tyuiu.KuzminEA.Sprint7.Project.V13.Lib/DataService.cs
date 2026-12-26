using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13.Lib
{
    public class CountryStatistics
    {
        public int Count { get; set; }
        public int DevelopedCount { get; set; }
        public long TotalPopulation { get; set; }
        public double AveragePopulation { get; set; }
        public long MinPopulation { get; set; }
        public long MaxPopulation { get; set; }
        public double TotalArea { get; set; }
        public double AverageArea { get; set; }
        public double MinArea { get; set; }
        public double MaxArea { get; set; }
    }

    public class DataService
    {
        private const string CsvHeader =
            "Страна;Столица;Часть света;Площадь (кв. км);Экон. развитая;Население (чел.);Национальность;Примечание";

        public List<Country> LoadFromCsv(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к файлу не задан.", nameof(path));

            if (!File.Exists(path))
                throw new FileNotFoundException("CSV-файл не найден.", path);

            var result = new List<Country>();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                    continue;

                if (i == 0 && line.StartsWith("Страна;", StringComparison.OrdinalIgnoreCase))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length < 8)
                    continue;

                string areaRaw = parts[3].Trim().Replace(" ", string.Empty).Replace(',', '.');
                string popRaw = parts[5].Trim().Replace(" ", string.Empty);

                if (!double.TryParse(areaRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out double area))
                    area = 0;

                if (!long.TryParse(popRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out long population))
                    population = 0;

                result.Add(new Country
                {
                    Name = parts[0].Trim(),
                    Capital = parts[1].Trim(),
                    Continent = parts[2].Trim(),
                    Area = area,
                    IsDeveloped = ParseBool(parts[4]),
                    Population = population,
                    Nationality = parts[6].Trim(),
                    Note = string.Join(";", parts.Skip(7)).Trim()
                });
            }

            return result;
        }

        public void SaveToCsv(string path, IEnumerable<Country> countries)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к файлу не задан.", nameof(path));

            var lines = new List<string> { CsvHeader };

            foreach (Country c in countries)
            {
                string areaText = c.Area.ToString("0.0", CultureInfo.InvariantCulture);
                string developedText = c.IsDeveloped ? "Да" : "Нет";
                string popText = c.Population.ToString(CultureInfo.InvariantCulture);

                lines.Add(string.Join(";",
                    Sanitize(c.Name),
                    Sanitize(c.Capital),
                    Sanitize(c.Continent),
                    areaText,
                    developedText,
                    popText,
                    Sanitize(c.Nationality),
                    Sanitize(c.Note)));
            }

            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }

        public List<Country> FilterAndSort(
            IEnumerable<Country> source,
            string? searchText,
            string? continentFilter,
            string? developedFilter,
            string? sortBy,
            bool ascending)
        {
            IEnumerable<Country> query = source;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string term = searchText.Trim();
                query = query.Where(c =>
                    c.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.Capital.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.Continent.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.Nationality.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.Note.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(continentFilter) &&
                !string.Equals(continentFilter, "Все", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(c =>
                    string.Equals(c.Continent, continentFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (string.Equals(developedFilter, "Да", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(c => c.IsDeveloped);
            }
            else if (string.Equals(developedFilter, "Нет", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(c => !c.IsDeveloped);
            }

            query = sortBy switch
            {
                "Страна" => ascending ? query.OrderBy(c => c.Name) : query.OrderByDescending(c => c.Name),
                "Столица" => ascending ? query.OrderBy(c => c.Capital) : query.OrderByDescending(c => c.Capital),
                "Часть света" => ascending ? query.OrderBy(c => c.Continent) : query.OrderByDescending(c => c.Continent),
                "Площадь" => ascending ? query.OrderBy(c => c.Area) : query.OrderByDescending(c => c.Area),
                "Население" => ascending ? query.OrderBy(c => c.Population) : query.OrderByDescending(c => c.Population),
                _ => query
            };

            return query.ToList();
        }

        public CountryStatistics CalculateStatistics(IEnumerable<Country> countries)
        {
            List<Country> list = countries.ToList();
            if (list.Count == 0)
                return new CountryStatistics();

            long totalPop = list.Sum(c => c.Population);
            double totalArea = list.Sum(c => c.Area);

            return new CountryStatistics
            {
                Count = list.Count,
                DevelopedCount = list.Count(c => c.IsDeveloped),
                TotalPopulation = totalPop,
                AveragePopulation = (double)totalPop / list.Count,
                MinPopulation = list.Min(c => c.Population),
                MaxPopulation = list.Max(c => c.Population),
                TotalArea = totalArea,
                AverageArea = totalArea / list.Count,
                MinArea = list.Min(c => c.Area),
                MaxArea = list.Max(c => c.Area)
            };
        }

        public Dictionary<string, long> GetPopulationByContinent(IEnumerable<Country> countries)
        {
            return countries
                .GroupBy(c => string.IsNullOrWhiteSpace(c.Continent) ? "Не указана" : c.Continent)
                .ToDictionary(g => g.Key, g => g.Sum(c => c.Population))
                .OrderByDescending(kv => kv.Value)
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }

        private static bool ParseBool(string raw)
        {
            string value = raw.Trim();
            return value.Equals("Да", StringComparison.OrdinalIgnoreCase)
                || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                || value == "1";
        }

        private static string Sanitize(string? value)
        {
            return (value ?? string.Empty).Replace(';', ',').Replace('\r', ' ').Replace('\n', ' ').Trim();
        }
    }
}
