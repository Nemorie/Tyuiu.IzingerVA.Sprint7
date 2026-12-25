namespace Tyuiu.IzingerVA.Sprint7.Project.V12.Lib
{
    public class ComputerRecord
    {
        public string Manufacturer { get; set; } = string.Empty;
        public string ProcessorType { get; set; } = string.Empty;
        public double ClockFrequencyGhz { get; set; }
        public string ClockFrequencyDisplay { get; set; } = string.Empty;
        public int RamGb { get; set; }
        public int DiskGb { get; set; }
        public DateTime ReleaseDate { get; set; } = DateTime.Today;
        public double Price { get; set; }
        public string PriceDisplay { get; set; } = string.Empty;
        public bool HasNumericPrice { get; set; } = true;
        public string DealerName { get; set; } = string.Empty;
    }
}
