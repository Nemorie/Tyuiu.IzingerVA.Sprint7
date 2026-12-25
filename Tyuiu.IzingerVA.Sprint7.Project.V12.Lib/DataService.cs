using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Tyuiu.IzingerVA.Sprint7.Project.V12.Lib
{
    public class DataService
    {
        private const string ComputerHeader = "Фирма-изготовитель;Тип процессора;Тактовая частота (ГГц);ОЗУ (ГБ);Объем диска (ГБ);Дата выпуска;Цена (руб.);Фирма-реализатор";
        private const string DealerHeader = "Наименование;Адрес;Телефон;Примечание";

        public List<ComputerRecord> LoadComputers(string path)
        {
            List<ComputerRecord> records = new List<ComputerRecord>();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] parts = line.Split(';');
                if (parts.Length < 8)
                {
                    continue;
                }

                if (i == 0 && parts[0].Trim().Equals("Фирма-изготовитель", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string rawFrequency = parts[2].Trim();
                double frequency = ExtractLeadingDouble(rawFrequency, out _);

                if (!int.TryParse(parts[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int ram))
                {
                    ram = 0;
                }

                if (!int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int disk))
                {
                    disk = 0;
                }

                if (!TryParseDate(parts[5], out DateTime releaseDate))
                {
                    releaseDate = DateTime.Today;
                }

                string rawPrice = parts[6].Trim();
                bool hasNumericPrice = TryParseDouble(rawPrice, out double price);

                records.Add(new ComputerRecord
                {
                    Manufacturer = parts[0].Trim(),
                    ProcessorType = parts[1].Trim(),
                    ClockFrequencyGhz = frequency,
                    ClockFrequencyDisplay = rawFrequency,
                    RamGb = ram,
                    DiskGb = disk,
                    ReleaseDate = releaseDate,
                    Price = hasNumericPrice ? price : 0,
                    PriceDisplay = rawPrice,
                    HasNumericPrice = hasNumericPrice,
                    DealerName = parts[7].Trim()
                });
            }

            return records;
        }

        public void SaveComputers(string path, List<ComputerRecord> records)
        {
            List<string> lines = new List<string>(records.Count + 1)
            {
                ComputerHeader
            };

            foreach (ComputerRecord item in records)
            {
                string frequencyText = !string.IsNullOrWhiteSpace(item.ClockFrequencyDisplay)
                    ? item.ClockFrequencyDisplay
                    : item.ClockFrequencyGhz.ToString("0.##", CultureInfo.InvariantCulture);

                string priceText = !item.HasNumericPrice && !string.IsNullOrWhiteSpace(item.PriceDisplay)
                    ? item.PriceDisplay
                    : item.Price.ToString("0.##", CultureInfo.InvariantCulture);

                string line = string.Join(";", new[]
                {
                    SanitizeField(item.Manufacturer),
                    SanitizeField(item.ProcessorType),
                    SanitizeField(frequencyText),
                    item.RamGb.ToString(CultureInfo.InvariantCulture),
                    item.DiskGb.ToString(CultureInfo.InvariantCulture),
                    item.ReleaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    SanitizeField(priceText),
                    SanitizeField(item.DealerName)
                });
                lines.Add(line);
            }

            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public List<DealerRecord> LoadDealers(string path)
        {
            List<DealerRecord> records = new List<DealerRecord>();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] parts = line.Split(';');
                if (parts.Length < 4)
                {
                    continue;
                }

                if (i == 0 && parts[0].Trim().Equals("Наименование", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                records.Add(new DealerRecord
                {
                    Name = parts[0].Trim(),
                    Address = parts[1].Trim(),
                    Phone = parts[2].Trim(),
                    Note = parts[3].Trim()
                });
            }

            return records;
        }

        public void SaveDealers(string path, List<DealerRecord> records)
        {
            List<string> lines = new List<string>(records.Count + 1)
            {
                DealerHeader
            };

            foreach (DealerRecord item in records)
            {
                string line = string.Join(";", new[]
                {
                    SanitizeField(item.Name),
                    SanitizeField(item.Address),
                    SanitizeField(item.Phone),
                    SanitizeField(item.Note)
                });
                lines.Add(line);
            }

            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public List<ComputerRecord> FilterComputers(List<ComputerRecord> records, string searchText, string manufacturerFilter)
        {
            IEnumerable<ComputerRecord> query = records;

            if (!string.IsNullOrWhiteSpace(manufacturerFilter) &&
                !manufacturerFilter.Equals("Все производители", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(r => r.Manufacturer.Equals(manufacturerFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string text = searchText.Trim();
                query = query.Where(r =>
                    r.Manufacturer.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.ProcessorType.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.DealerName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.ClockFrequencyDisplay.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.ClockFrequencyGhz.ToString(CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.RamGb.ToString(CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.DiskGb.ToString(CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.ReleaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.PriceDisplay.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    (r.HasNumericPrice && r.Price.ToString(CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase)));
            }

            return query.ToList();
        }

        public List<DealerRecord> FilterDealers(List<DealerRecord> records, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return records.ToList();
            }

            string text = searchText.Trim();
            return records.Where(r =>
                r.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                r.Address.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                r.Phone.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                r.Note.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<ComputerRecord> SortComputers(List<ComputerRecord> records, string sortField, bool ascending)
        {
            IEnumerable<ComputerRecord> sorted = sortField switch
            {
                "Фирма-изготовитель" => ascending
                    ? records.OrderBy(r => r.Manufacturer, StringComparer.OrdinalIgnoreCase)
                    : records.OrderByDescending(r => r.Manufacturer, StringComparer.OrdinalIgnoreCase),
                "Тип процессора" => ascending
                    ? records.OrderBy(r => r.ProcessorType, StringComparer.OrdinalIgnoreCase)
                    : records.OrderByDescending(r => r.ProcessorType, StringComparer.OrdinalIgnoreCase),
                "Тактовая частота (ГГц)" => ascending
                    ? records.OrderBy(r => r.ClockFrequencyGhz)
                    : records.OrderByDescending(r => r.ClockFrequencyGhz),
                "ОЗУ (ГБ)" => ascending
                    ? records.OrderBy(r => r.RamGb)
                    : records.OrderByDescending(r => r.RamGb),
                "Объем диска (ГБ)" => ascending
                    ? records.OrderBy(r => r.DiskGb)
                    : records.OrderByDescending(r => r.DiskGb),
                "Дата выпуска" => ascending
                    ? records.OrderBy(r => r.ReleaseDate)
                    : records.OrderByDescending(r => r.ReleaseDate),
                "Цена (руб.)" => ascending
                    ? records.OrderBy(r => !r.HasNumericPrice).ThenBy(r => r.Price)
                    : records.OrderByDescending(r => !r.HasNumericPrice).ThenByDescending(r => r.Price),
                "Фирма-реализатор" => ascending
                    ? records.OrderBy(r => r.DealerName, StringComparer.OrdinalIgnoreCase)
                    : records.OrderByDescending(r => r.DealerName, StringComparer.OrdinalIgnoreCase),
                _ => ascending
                    ? records.OrderBy(r => r.Manufacturer, StringComparer.OrdinalIgnoreCase)
                    : records.OrderByDescending(r => r.Manufacturer, StringComparer.OrdinalIgnoreCase)
            };

            return sorted.ToList();
        }

        public List<DealerRecord> SortDealers(List<DealerRecord> records, string sortField, bool ascending)
        {
            IEnumerable<DealerRecord> sorted = sortField switch
            {
                "Адрес" => ascending
                    ? records.OrderBy(r => r.Address, StringComparer.OrdinalIgnoreCase)
                    : records.OrderByDescending(r => r.Address, StringComparer.OrdinalIgnoreCase),
                "Телефон" => ascending
                    ? records.OrderBy(r => r.Phone, StringComparer.OrdinalIgnoreCase)
                    : records.OrderByDescending(r => r.Phone, StringComparer.OrdinalIgnoreCase),
                _ => ascending
                    ? records.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                    : records.OrderByDescending(r => r.Name, StringComparer.OrdinalIgnoreCase)
            };

            return sorted.ToList();
        }

        public int FindCount(double[] values)
        {
            return values.Length;
        }

        public double FindSumValue(double[] values)
        {
            double sum = 0;
            for (int i = 0; i < values.Length; i++)
            {
                sum += values[i];
            }
            return Math.Round(sum, 2);
        }

        public double FindAverageValue(double[] values)
        {
            if (values.Length == 0)
            {
                return 0;
            }
            return Math.Round(FindSumValue(values) / values.Length, 2);
        }

        public double FindMinValue(double[] values)
        {
            if (values.Length == 0)
            {
                return 0;
            }

            double min = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] < min)
                {
                    min = values[i];
                }
            }
            return Math.Round(min, 2);
        }

        public double FindMaxValue(double[] values)
        {
            if (values.Length == 0)
            {
                return 0;
            }

            double max = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                }
            }
            return Math.Round(max, 2);
        }

        public DataStatistics CalculateStatistics(double[] values)
        {
            return new DataStatistics
            {
                Count = FindCount(values),
                Sum = FindSumValue(values),
                Average = FindAverageValue(values),
                Min = FindMinValue(values),
                Max = FindMaxValue(values)
            };
        }

        public Dictionary<string, int> GetManufacturerCounts(List<ComputerRecord> records)
        {
            return records
                .GroupBy(r => r.Manufacturer, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> GetDealerCounts(List<ComputerRecord> records)
        {
            return records
                .Where(r => !string.IsNullOrWhiteSpace(r.DealerName))
                .GroupBy(r => r.DealerName, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, double> GetAveragePriceByManufacturer(List<ComputerRecord> records)
        {
            return records
                .Where(r => r.HasNumericPrice)
                .GroupBy(r => r.Manufacturer, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => Math.Round(g.Average(x => x.Price), 2));
        }

        public Dictionary<string, double> GetAverageRamByManufacturer(List<ComputerRecord> records)
        {
            return records
                .GroupBy(r => r.Manufacturer, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => Math.Round(g.Average(x => x.RamGb), 2));
        }

        public static double ExtractLeadingDouble(string raw, out bool success)
        {
            if (TryParseDouble(raw, out double directValue))
            {
                success = true;
                return directValue;
            }

            Match match = Regex.Match(raw.Trim(), @"^-?\d+([.,]\d+)?");
            if (match.Success && TryParseDouble(match.Value, out double extractedValue))
            {
                success = true;
                return extractedValue;
            }

            success = false;
            return 0;
        }

        public static bool TryParseDouble(string raw, out double result)
        {
            string normalized = raw.Trim().Replace(" ", string.Empty).Replace(',', '.');
            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        private static string SanitizeField(string value)
        {
            return value.Replace(";", ",").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        private static bool TryParseDate(string raw, out DateTime result)
        {
            string trimmed = raw.Trim();
            string[] formats = { "yyyy-MM-dd", "dd.MM.yyyy", "d.M.yyyy", "yyyy/MM/dd" };
            return DateTime.TryParseExact(trimmed, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result) ||
                   DateTime.TryParse(trimmed, CultureInfo.GetCultureInfo("ru-RU"), DateTimeStyles.None, out result);
        }
    }
}
