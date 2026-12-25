using System.Globalization;
using Tyuiu.IzingerVA.Sprint7.Project.V12.Lib;

namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    public partial class FormEditComputer_IVA : Form
    {
        public ComputerRecord ResultRecord { get; private set; }

        public FormEditComputer_IVA(IEnumerable<string> dealerNames, ComputerRecord? existing = null)
        {
            InitializeComponent();

            comboBoxDealerName_IVA.Items.Clear();
            foreach (string name in dealerNames.Where(n => !string.IsNullOrWhiteSpace(n)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(n => n))
            {
                comboBoxDealerName_IVA.Items.Add(name);
            }

            if (existing != null)
            {
                Text = "Редактировать ЭВМ";
                textBoxManufacturer_IVA.Text = existing.Manufacturer;
                textBoxProcessorType_IVA.Text = existing.ProcessorType;
                textBoxFrequency_IVA.Text = !string.IsNullOrWhiteSpace(existing.ClockFrequencyDisplay)
                    ? existing.ClockFrequencyDisplay
                    : existing.ClockFrequencyGhz.ToString("0.##", CultureInfo.InvariantCulture);
                numericUpDownRam_IVA.Value = Math.Clamp(existing.RamGb, (int)numericUpDownRam_IVA.Minimum, (int)numericUpDownRam_IVA.Maximum);
                numericUpDownDisk_IVA.Value = Math.Clamp(existing.DiskGb, (int)numericUpDownDisk_IVA.Minimum, (int)numericUpDownDisk_IVA.Maximum);
                dateTimePickerReleaseDate_IVA.Value = existing.ReleaseDate >= dateTimePickerReleaseDate_IVA.MinDate && existing.ReleaseDate <= dateTimePickerReleaseDate_IVA.MaxDate
                    ? existing.ReleaseDate
                    : DateTime.Today;
                textBoxPrice_IVA.Text = !existing.HasNumericPrice && !string.IsNullOrWhiteSpace(existing.PriceDisplay)
                    ? existing.PriceDisplay
                    : existing.Price.ToString("0.##", CultureInfo.InvariantCulture);
                comboBoxDealerName_IVA.Text = existing.DealerName;
                ResultRecord = new ComputerRecord
                {
                    Manufacturer = existing.Manufacturer,
                    ProcessorType = existing.ProcessorType,
                    ClockFrequencyGhz = existing.ClockFrequencyGhz,
                    ClockFrequencyDisplay = existing.ClockFrequencyDisplay,
                    RamGb = existing.RamGb,
                    DiskGb = existing.DiskGb,
                    ReleaseDate = existing.ReleaseDate,
                    Price = existing.Price,
                    PriceDisplay = existing.PriceDisplay,
                    HasNumericPrice = existing.HasNumericPrice,
                    DealerName = existing.DealerName
                };
            }
            else
            {
                Text = "Добавить ЭВМ";
                textBoxFrequency_IVA.Text = "3.0";
                textBoxPrice_IVA.Text = "65000";
                ResultRecord = new ComputerRecord();
                if (comboBoxDealerName_IVA.Items.Count > 0)
                {
                    comboBoxDealerName_IVA.SelectedIndex = 0;
                }
            }

            buttonSaveComputer_IVA.Click += buttonSaveComputer_IVA_Click;
            buttonCancelComputer_IVA.Click += buttonCancelComputer_IVA_Click;
        }

        private void buttonSaveComputer_IVA_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxManufacturer_IVA.Text))
            {
                MessageBox.Show("Укажите фирму-изготовитель.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxManufacturer_IVA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxProcessorType_IVA.Text))
            {
                MessageBox.Show("Укажите тип процессора.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxProcessorType_IVA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxFrequency_IVA.Text))
            {
                MessageBox.Show("Укажите тактовую частоту.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxFrequency_IVA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxPrice_IVA.Text))
            {
                MessageBox.Show("Укажите цену.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPrice_IVA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBoxDealerName_IVA.Text))
            {
                MessageBox.Show("Укажите фирму-реализатора.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxDealerName_IVA.Focus();
                return;
            }

            string rawFrequency = textBoxFrequency_IVA.Text.Trim();
            double frequency = DataService.ExtractLeadingDouble(rawFrequency, out _);

            string rawPrice = textBoxPrice_IVA.Text.Trim();
            bool hasNumericPrice = DataService.TryParseDouble(rawPrice, out double price);

            ResultRecord = new ComputerRecord
            {
                Manufacturer = textBoxManufacturer_IVA.Text.Trim(),
                ProcessorType = textBoxProcessorType_IVA.Text.Trim(),
                ClockFrequencyGhz = frequency,
                ClockFrequencyDisplay = rawFrequency,
                RamGb = (int)numericUpDownRam_IVA.Value,
                DiskGb = (int)numericUpDownDisk_IVA.Value,
                ReleaseDate = dateTimePickerReleaseDate_IVA.Value.Date,
                Price = hasNumericPrice ? price : 0,
                PriceDisplay = rawPrice,
                HasNumericPrice = hasNumericPrice,
                DealerName = comboBoxDealerName_IVA.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancelComputer_IVA_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
