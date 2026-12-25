using System.Globalization;
using System.Text;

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

                int ram = 0;
                int.TryParse(parts[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out ram);

                int disk = 0;
                int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out disk);

                DateTime releaseDate;
                if (!TryParseDate(parts[5], out releaseDate))
                {
                    releaseDate = DateTime.Today;
                }

                string rawPrice = parts[6].Trim();
                double price;
                bool hasNumericPrice = TryParseDouble(rawPrice, out price);
                if (!hasNumericPrice)
                {
                    price = 0;
                }

                ComputerRecord record = new ComputerRecord();
                record.Manufacturer = parts[0].Trim();
                record.ProcessorType = parts[1].Trim();
                record.ClockFrequencyGhz = frequency;
                record.ClockFrequencyDisplay = rawFrequency;
                record.RamGb = ram;
                record.DiskGb = disk;
                record.ReleaseDate = releaseDate;
                record.Price = price;
                record.PriceDisplay = rawPrice;
                record.HasNumericPrice = hasNumericPrice;
                record.DealerName = parts[7].Trim();
                records.Add(record);
            }

            return records;
        }

        public void SaveComputers(string path, List<ComputerRecord> records)
        {
            List<string> lines = new List<string>();
            lines.Add(ComputerHeader);

            for (int i = 0; i < records.Count; i++)
            {
                ComputerRecord item = records[i];
                string frequencyText = item.ClockFrequencyDisplay;
                if (string.IsNullOrWhiteSpace(frequencyText))
                {
                    frequencyText = item.ClockFrequencyGhz.ToString("0.##", CultureInfo.InvariantCulture);
                }

                string priceText = item.Price.ToString("0.##", CultureInfo.InvariantCulture);
                if (!item.HasNumericPrice && !string.IsNullOrWhiteSpace(item.PriceDisplay))
                {
                    priceText = item.PriceDisplay;
                }

                string[] fields = new string[8];
                fields[0] = SanitizeField(item.Manufacturer);
                fields[1] = SanitizeField(item.ProcessorType);
                fields[2] = SanitizeField(frequencyText);
                fields[3] = item.RamGb.ToString(CultureInfo.InvariantCulture);
                fields[4] = item.DiskGb.ToString(CultureInfo.InvariantCulture);
                fields[5] = item.ReleaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                fields[6] = SanitizeField(priceText);
                fields[7] = SanitizeField(item.DealerName);

                lines.Add(string.Join(";", fields));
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

                DealerRecord record = new DealerRecord();
                record.Name = parts[0].Trim();
                record.Address = parts[1].Trim();
                record.Phone = parts[2].Trim();
                record.Note = parts[3].Trim();
                records.Add(record);
            }

            return records;
        }

        public void SaveDealers(string path, List<DealerRecord> records)
        {
            List<string> lines = new List<string>();
            lines.Add(DealerHeader);

            for (int i = 0; i < records.Count; i++)
            {
                DealerRecord item = records[i];
                string[] fields = new string[4];
                fields[0] = SanitizeField(item.Name);
                fields[1] = SanitizeField(item.Address);
                fields[2] = SanitizeField(item.Phone);
                fields[3] = SanitizeField(item.Note);

                lines.Add(string.Join(";", fields));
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
            List<ComputerRecord> result = new List<ComputerRecord>();
            string text = "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                text = searchText.Trim();
            }

            bool filterByManufacturer = !string.IsNullOrWhiteSpace(manufacturerFilter) &&
                !manufacturerFilter.Equals("Все производители", StringComparison.OrdinalIgnoreCase);

            for (int i = 0; i < records.Count; i++)
            {
                ComputerRecord r = records[i];

                if (filterByManufacturer && !r.Manufacturer.Equals(manufacturerFilter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (text.Length > 0)
                {
                    bool found =
                        r.Manufacturer.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        r.ProcessorType.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        r.DealerName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        r.ClockFrequencyDisplay.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        r.ClockFrequencyGhz.ToString(CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        r.RamGb.ToString(CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        r.DiskGb.ToString(CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        r.ReleaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        r.PriceDisplay.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                        (r.HasNumericPrice && r.Price.ToString(CultureInfo.InvariantCulture).Contains(text, StringComparison.OrdinalIgnoreCase));

                    if (!found)
                    {
                        continue;
                    }
                }

                result.Add(r);
            }

            return result;
        }

        public List<DealerRecord> FilterDealers(List<DealerRecord> records, string searchText)
        {
            List<DealerRecord> result = new List<DealerRecord>();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                for (int i = 0; i < records.Count; i++)
                {
                    result.Add(records[i]);
                }
                return result;
            }

            string text = searchText.Trim();
            for (int i = 0; i < records.Count; i++)
            {
                DealerRecord r = records[i];
                if (r.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.Address.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.Phone.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    r.Note.Contains(text, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(r);
                }
            }

            return result;
        }

        public List<ComputerRecord> SortComputers(List<ComputerRecord> records, string sortField, bool ascending)
        {
            List<ComputerRecord> result = new List<ComputerRecord>();
            for (int i = 0; i < records.Count; i++)
            {
                result.Add(records[i]);
            }

            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = i + 1; j < result.Count; j++)
                {
                    int cmp = CompareComputers(result[i], result[j], sortField);
                    if ((ascending && cmp > 0) || (!ascending && cmp < 0))
                    {
                        ComputerRecord temp = result[i];
                        result[i] = result[j];
                        result[j] = temp;
                    }
                }
            }

            return result;
        }

        private int CompareComputers(ComputerRecord a, ComputerRecord b, string sortField)
        {
            switch (sortField)
            {
                case "Тип процессора":
                    return string.Compare(a.ProcessorType, b.ProcessorType, StringComparison.OrdinalIgnoreCase);
                case "Тактовая частота (ГГц)":
                    return a.ClockFrequencyGhz.CompareTo(b.ClockFrequencyGhz);
                case "ОЗУ (ГБ)":
                    return a.RamGb.CompareTo(b.RamGb);
                case "Объем диска (ГБ)":
                    return a.DiskGb.CompareTo(b.DiskGb);
                case "Дата выпуска":
                    return a.ReleaseDate.CompareTo(b.ReleaseDate);
                case "Цена (руб.)":
                    if (a.HasNumericPrice && !b.HasNumericPrice)
                    {
                        return -1;
                    }
                    if (!a.HasNumericPrice && b.HasNumericPrice)
                    {
                        return 1;
                    }
                    return a.Price.CompareTo(b.Price);
                case "Фирма-реализатор":
                    return string.Compare(a.DealerName, b.DealerName, StringComparison.OrdinalIgnoreCase);
                default:
                    return string.Compare(a.Manufacturer, b.Manufacturer, StringComparison.OrdinalIgnoreCase);
            }
        }

        public List<DealerRecord> SortDealers(List<DealerRecord> records, string sortField, bool ascending)
        {
            List<DealerRecord> result = new List<DealerRecord>();
            for (int i = 0; i < records.Count; i++)
            {
                result.Add(records[i]);
            }

            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = i + 1; j < result.Count; j++)
                {
                    int cmp;
                    switch (sortField)
                    {
                        case "Адрес":
                            cmp = string.Compare(result[i].Address, result[j].Address, StringComparison.OrdinalIgnoreCase);
                            break;
                        case "Телефон":
                            cmp = string.Compare(result[i].Phone, result[j].Phone, StringComparison.OrdinalIgnoreCase);
                            break;
                        default:
                            cmp = string.Compare(result[i].Name, result[j].Name, StringComparison.OrdinalIgnoreCase);
                            break;
                    }

                    if ((ascending && cmp > 0) || (!ascending && cmp < 0))
                    {
                        DealerRecord temp = result[i];
                        result[i] = result[j];
                        result[j] = temp;
                    }
                }
            }

            return result;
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
            double sum = FindSumValue(values);
            return Math.Round(sum / values.Length, 2);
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
            DataStatistics stats = new DataStatistics();
            stats.Count = FindCount(values);
            stats.Sum = FindSumValue(values);
            stats.Average = FindAverageValue(values);
            stats.Min = FindMinValue(values);
            stats.Max = FindMaxValue(values);
            return stats;
        }

        public Dictionary<string, int> GetManufacturerCounts(List<ComputerRecord> records)
        {
            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < records.Count; i++)
            {
                string key = records[i].Manufacturer;
                if (counts.ContainsKey(key))
                {
                    counts[key]++;
                }
                else
                {
                    counts.Add(key, 1);
                }
            }
            return counts;
        }

        public Dictionary<string, int> GetDealerCounts(List<ComputerRecord> records)
        {
            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < records.Count; i++)
            {
                string key = records[i].DealerName;
                if (string.IsNullOrWhiteSpace(key))
                {
                    continue;
                }

                if (counts.ContainsKey(key))
                {
                    counts[key]++;
                }
                else
                {
                    counts.Add(key, 1);
                }
            }
            return counts;
        }

        public Dictionary<string, double> GetAveragePriceByManufacturer(List<ComputerRecord> records)
        {
            Dictionary<string, double> sums = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < records.Count; i++)
            {
                ComputerRecord r = records[i];
                if (!r.HasNumericPrice)
                {
                    continue;
                }

                if (sums.ContainsKey(r.Manufacturer))
                {
                    sums[r.Manufacturer] += r.Price;
                    counts[r.Manufacturer]++;
                }
                else
                {
                    sums.Add(r.Manufacturer, r.Price);
                    counts.Add(r.Manufacturer, 1);
                }
            }

            Dictionary<string, double> result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, double> pair in sums)
            {
                result.Add(pair.Key, Math.Round(pair.Value / counts[pair.Key], 2));
            }
            return result;
        }

        public Dictionary<string, double> GetAverageRamByManufacturer(List<ComputerRecord> records)
        {
            Dictionary<string, double> sums = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < records.Count; i++)
            {
                ComputerRecord r = records[i];
                if (sums.ContainsKey(r.Manufacturer))
                {
                    sums[r.Manufacturer] += r.RamGb;
                    counts[r.Manufacturer]++;
                }
                else
                {
                    sums.Add(r.Manufacturer, r.RamGb);
                    counts.Add(r.Manufacturer, 1);
                }
            }

            Dictionary<string, double> result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, double> pair in sums)
            {
                result.Add(pair.Key, Math.Round(pair.Value / counts[pair.Key], 2));
            }
            return result;
        }

        public static double ExtractLeadingDouble(string raw, out bool success)
        {
            double directValue;
            if (TryParseDouble(raw, out directValue))
            {
                success = true;
                return directValue;
            }

            string trimmed = raw.Trim();
            string numberText = "";
            bool hasSeparator = false;

            for (int i = 0; i < trimmed.Length; i++)
            {
                char ch = trimmed[i];
                if (char.IsDigit(ch))
                {
                    numberText += ch;
                }
                else if ((ch == '.' || ch == ',') && !hasSeparator && numberText.Length > 0)
                {
                    numberText += '.';
                    hasSeparator = true;
                }
                else if (ch == '-' && i == 0)
                {
                    numberText += ch;
                }
                else
                {
                    break;
                }
            }

            double extractedValue;
            if (numberText.Length > 0 && TryParseDouble(numberText, out extractedValue))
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
            if (DateTime.TryParseExact(trimmed, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return true;
            }
            return DateTime.TryParse(trimmed, CultureInfo.GetCultureInfo("ru-RU"), DateTimeStyles.None, out result);
        }
    }
}
