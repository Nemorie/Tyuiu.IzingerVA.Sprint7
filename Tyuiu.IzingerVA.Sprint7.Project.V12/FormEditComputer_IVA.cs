using System.Globalization;
using Tyuiu.IzingerVA.Sprint7.Project.V12.Lib;

namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    public partial class FormEditComputer_IVA : Form
    {
        public ComputerRecord ResultRecord { get; private set; }

        public FormEditComputer_IVA(List<string> dealerNames, ComputerRecord? existing = null)
        {
            InitializeComponent();

            comboBoxDealerName_IVA.Items.Clear();
            List<string> uniqueDealers = new List<string>();
            for (int i = 0; i < dealerNames.Count; i++)
            {
                string name = dealerNames[i];
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                bool alreadyExists = false;
                for (int j = 0; j < uniqueDealers.Count; j++)
                {
                    if (uniqueDealers[j].Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        alreadyExists = true;
                        break;
                    }
                }

                if (!alreadyExists)
                {
                    uniqueDealers.Add(name);
                }
            }

            uniqueDealers.Sort(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < uniqueDealers.Count; i++)
            {
                comboBoxDealerName_IVA.Items.Add(uniqueDealers[i]);
            }

            if (existing != null)
            {
                Text = "Редактировать ЭВМ";
                textBoxManufacturer_IVA.Text = existing.Manufacturer;
                textBoxProcessorType_IVA.Text = existing.ProcessorType;

                if (!string.IsNullOrWhiteSpace(existing.ClockFrequencyDisplay))
                {
                    textBoxFrequency_IVA.Text = existing.ClockFrequencyDisplay;
                }
                else
                {
                    textBoxFrequency_IVA.Text = existing.ClockFrequencyGhz.ToString("0.##", CultureInfo.InvariantCulture);
                }

                decimal ramValue = existing.RamGb;
                if (ramValue < numericUpDownRam_IVA.Minimum) ramValue = numericUpDownRam_IVA.Minimum;
                if (ramValue > numericUpDownRam_IVA.Maximum) ramValue = numericUpDownRam_IVA.Maximum;
                numericUpDownRam_IVA.Value = ramValue;

                decimal diskValue = existing.DiskGb;
                if (diskValue < numericUpDownDisk_IVA.Minimum) diskValue = numericUpDownDisk_IVA.Minimum;
                if (diskValue > numericUpDownDisk_IVA.Maximum) diskValue = numericUpDownDisk_IVA.Maximum;
                numericUpDownDisk_IVA.Value = diskValue;

                if (existing.ReleaseDate >= dateTimePickerReleaseDate_IVA.MinDate &&
                    existing.ReleaseDate <= dateTimePickerReleaseDate_IVA.MaxDate)
                {
                    dateTimePickerReleaseDate_IVA.Value = existing.ReleaseDate;
                }
                else
                {
                    dateTimePickerReleaseDate_IVA.Value = DateTime.Today;
                }

                if (!existing.HasNumericPrice && !string.IsNullOrWhiteSpace(existing.PriceDisplay))
                {
                    textBoxPrice_IVA.Text = existing.PriceDisplay;
                }
                else
                {
                    textBoxPrice_IVA.Text = existing.Price.ToString("0.##", CultureInfo.InvariantCulture);
                }

                comboBoxDealerName_IVA.Text = existing.DealerName;

                ResultRecord = new ComputerRecord();
                ResultRecord.Manufacturer = existing.Manufacturer;
                ResultRecord.ProcessorType = existing.ProcessorType;
                ResultRecord.ClockFrequencyGhz = existing.ClockFrequencyGhz;
                ResultRecord.ClockFrequencyDisplay = existing.ClockFrequencyDisplay;
                ResultRecord.RamGb = existing.RamGb;
                ResultRecord.DiskGb = existing.DiskGb;
                ResultRecord.ReleaseDate = existing.ReleaseDate;
                ResultRecord.Price = existing.Price;
                ResultRecord.PriceDisplay = existing.PriceDisplay;
                ResultRecord.HasNumericPrice = existing.HasNumericPrice;
                ResultRecord.DealerName = existing.DealerName;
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
                MessageBox.Show("Укажите фирму-изготовитель.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxManufacturer_IVA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxProcessorType_IVA.Text))
            {
                MessageBox.Show("Укажите тип процессора.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxProcessorType_IVA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxFrequency_IVA.Text))
            {
                MessageBox.Show("Укажите тактовую частоту.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxFrequency_IVA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxPrice_IVA.Text))
            {
                MessageBox.Show("Укажите цену.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPrice_IVA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBoxDealerName_IVA.Text))
            {
                MessageBox.Show("Укажите фирму-реализатора.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxDealerName_IVA.Focus();
                return;
            }

            string rawFrequency = textBoxFrequency_IVA.Text.Trim();
            double frequency = DataService.ExtractLeadingDouble(rawFrequency, out _);

            string rawPrice = textBoxPrice_IVA.Text.Trim();
            double price;
            bool hasNumericPrice = DataService.TryParseDouble(rawPrice, out price);
            if (!hasNumericPrice)
            {
                price = 0;
            }

            ComputerRecord record = new ComputerRecord();
            record.Manufacturer = textBoxManufacturer_IVA.Text.Trim();
            record.ProcessorType = textBoxProcessorType_IVA.Text.Trim();
            record.ClockFrequencyGhz = frequency;
            record.ClockFrequencyDisplay = rawFrequency;
            record.RamGb = (int)numericUpDownRam_IVA.Value;
            record.DiskGb = (int)numericUpDownDisk_IVA.Value;
            record.ReleaseDate = dateTimePickerReleaseDate_IVA.Value.Date;
            record.Price = price;
            record.PriceDisplay = rawPrice;
            record.HasNumericPrice = hasNumericPrice;
            record.DealerName = comboBoxDealerName_IVA.Text.Trim();
            ResultRecord = record;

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
