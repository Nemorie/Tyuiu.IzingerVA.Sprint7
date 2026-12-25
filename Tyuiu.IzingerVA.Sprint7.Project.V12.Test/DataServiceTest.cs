using Tyuiu.IzingerVA.Sprint7.Project.V12.Lib;

[assembly: DoNotParallelize]

namespace Tyuiu.IzingerVA.Sprint7.Project.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private readonly DataService ds = new DataService();

        [TestMethod]
        public void ValidStatisticsValues()
        {
            double[] values = { 50000, 75000, 120000, 95000 };

            Assert.AreEqual(4, ds.FindCount(values));
            Assert.AreEqual(340000, ds.FindSumValue(values));
            Assert.AreEqual(85000, ds.FindAverageValue(values));
            Assert.AreEqual(50000, ds.FindMinValue(values));
            Assert.AreEqual(120000, ds.FindMaxValue(values));

            DataStatistics stats = ds.CalculateStatistics(values);
            Assert.AreEqual(4, stats.Count);
            Assert.AreEqual(340000, stats.Sum);
            Assert.AreEqual(85000, stats.Average);
            Assert.AreEqual(50000, stats.Min);
            Assert.AreEqual(120000, stats.Max);
        }

        [TestMethod]
        public void ValidEmptyStatistics()
        {
            double[] empty = Array.Empty<double>();
            DataStatistics stats = ds.CalculateStatistics(empty);

            Assert.AreEqual(0, stats.Count);
            Assert.AreEqual(0, stats.Sum);
            Assert.AreEqual(0, stats.Average);
            Assert.AreEqual(0, stats.Min);
            Assert.AreEqual(0, stats.Max);
        }

        [TestMethod]
        public void ValidSaveAndLoadComputersWithTextFields()
        {
            string path = Path.Combine(Path.GetTempPath(), $"computers_test_{Guid.NewGuid():N}.csv");
            try
            {
                List<ComputerRecord> expected = new List<ComputerRecord>
                {
                    new ComputerRecord
                    {
                        Manufacturer = "ASUS",
                        ProcessorType = "AMD Ryzen 7 2700",
                        ClockFrequencyGhz = 3.2,
                        ClockFrequencyDisplay = "3.2(6 при разгоне)",
                        RamGb = 512,
                        DiskGb = 1024,
                        ReleaseDate = new DateTime(2024, 1, 18),
                        Price = 999000,
                        PriceDisplay = "999000",
                        HasNumericPrice = true,
                        DealerName = "МобиПК"
                    },
                    new ComputerRecord
                    {
                        Manufacturer = "ASUS",
                        ProcessorType = "Intel Core i3-9100f",
                        ClockFrequencyGhz = 3.6,
                        ClockFrequencyDisplay = "3.6(При разгоне безгранично)",
                        RamGb = 128,
                        DiskGb = 1024,
                        ReleaseDate = new DateTime(2023, 6, 27),
                        Price = 0,
                        PriceDisplay = "Бесценно",
                        HasNumericPrice = false,
                        DealerName = "АрасакаПК"
                    }
                };

                ds.SaveComputers(path, expected);
                List<ComputerRecord> actual = ds.LoadComputers(path);

                Assert.HasCount(2, actual);
                Assert.AreEqual("3.2(6 при разгоне)", actual[0].ClockFrequencyDisplay);
                Assert.AreEqual(3.2, actual[0].ClockFrequencyGhz);
                Assert.IsTrue(actual[0].HasNumericPrice);
                Assert.AreEqual(999000, actual[0].Price);

                Assert.AreEqual("3.6(При разгоне безгранично)", actual[1].ClockFrequencyDisplay);
                Assert.AreEqual(3.6, actual[1].ClockFrequencyGhz);
                Assert.IsFalse(actual[1].HasNumericPrice);
                Assert.AreEqual("Бесценно", actual[1].PriceDisplay);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [TestMethod]
        public void ValidSaveAndLoadDealers()
        {
            string path = Path.Combine(Path.GetTempPath(), $"dealers_test_{Guid.NewGuid():N}.csv");
            try
            {
                List<DealerRecord> expected = new List<DealerRecord>
                {
                    new DealerRecord
                    {
                        Name = "МобиПК",
                        Address = "ул. Володарского, 5",
                        Phone = "+7 (9999) 99-99-99",
                        Note = "Официальный партнёр"
                    }
                };

                ds.SaveDealers(path, expected);
                List<DealerRecord> actual = ds.LoadDealers(path);

                Assert.HasCount(1, actual);
                Assert.AreEqual("МобиПК", actual[0].Name);
                Assert.AreEqual("ул. Володарского, 5", actual[0].Address);
                Assert.AreEqual("+7 (9999) 99-99-99", actual[0].Phone);
                Assert.AreEqual("Официальный партнёр", actual[0].Note);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [TestMethod]
        public void ValidFilterSortAndGroupingWithNonNumericPrices()
        {
            List<ComputerRecord> records = new List<ComputerRecord>
            {
                new ComputerRecord { Manufacturer = "HP", ProcessorType = "Core i3", ClockFrequencyGhz = 3.1, ClockFrequencyDisplay = "3.1", RamGb = 8, DiskGb = 256, ReleaseDate = new DateTime(2022, 3, 1), Price = 42000, PriceDisplay = "42000", HasNumericPrice = true, DealerName = "АрасакаПК" },
                new ComputerRecord { Manufacturer = "ASUS", ProcessorType = "Ryzen 7", ClockFrequencyGhz = 3.2, ClockFrequencyDisplay = "3.2(6 при разгоне)", RamGb = 512, DiskGb = 1024, ReleaseDate = new DateTime(2024, 1, 18), Price = 999000, PriceDisplay = "999000", HasNumericPrice = true, DealerName = "МобиПК" },
                new ComputerRecord { Manufacturer = "ASUS", ProcessorType = "Core i3-9100f", ClockFrequencyGhz = 3.6, ClockFrequencyDisplay = "3.6(При разгоне безгранично)", RamGb = 128, DiskGb = 1024, ReleaseDate = new DateTime(2023, 6, 27), Price = 0, PriceDisplay = "Бесценно", HasNumericPrice = false, DealerName = "АрасакаПК" }
            };

            List<ComputerRecord> byText = ds.FilterComputers(records, "Бесценно", "Все производители");
            Assert.HasCount(1, byText);
            Assert.AreEqual("Core i3-9100f", byText[0].ProcessorType);

            List<ComputerRecord> sortedAsc = ds.SortComputers(records, "Цена (руб.)", true);
            Assert.AreEqual(42000, sortedAsc[0].Price);
            Assert.AreEqual("Бесценно", sortedAsc[2].PriceDisplay);

            List<ComputerRecord> sortedDesc = ds.SortComputers(records, "Цена (руб.)", false);
            Assert.AreEqual("Бесценно", sortedDesc[0].PriceDisplay);
            Assert.AreEqual(999000, sortedDesc[1].Price);

            Dictionary<string, double> avgPrices = ds.GetAveragePriceByManufacturer(records);
            Assert.AreEqual(999000, avgPrices["ASUS"]);
            Assert.AreEqual(42000, avgPrices["HP"]);

            Dictionary<string, int> dealerCounts = ds.GetDealerCounts(records);
            Assert.AreEqual(2, dealerCounts["АрасакаПК"]);
            Assert.AreEqual(1, dealerCounts["МобиПК"]);
        }

        [TestMethod]
        public void ValidFilterDealers()
        {
            List<DealerRecord> dealers = new List<DealerRecord>
            {
                new DealerRecord { Name = "БайтЦентр", Address = "ул. Ленина, 28", Phone = "+7 (7777) 77-77-77", Note = "Байт в подарок" },
                new DealerRecord { Name = "АрасакаПК", Address = "ул. Широтная, 88", Phone = "+7 (5555) 55-55-55", Note = "Прямо из Японии" }
            };

            List<DealerRecord> result = ds.FilterDealers(dealers, "Японии");
            Assert.HasCount(1, result);
            Assert.AreEqual("АрасакаПК", result[0].Name);
        }
    }
}
