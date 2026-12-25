using Tyuiu.IzingerVA.Sprint7.Project.V12.Lib;

namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    public partial class FormEditDealer_IVA : Form
    {
        public DealerRecord ResultRecord { get; private set; }

        public FormEditDealer_IVA(DealerRecord? existing = null)
        {
            InitializeComponent();

            if (existing != null)
            {
                Text = "Редактировать фирму";
                textBoxDealerName_IVA.Text = existing.Name;
                textBoxDealerAddress_IVA.Text = existing.Address;
                textBoxDealerPhone_IVA.Text = existing.Phone;
                textBoxDealerNote_IVA.Text = existing.Note;
                ResultRecord = new DealerRecord
                {
                    Name = existing.Name,
                    Address = existing.Address,
                    Phone = existing.Phone,
                    Note = existing.Note
                };
            }
            else
            {
                Text = "Добавить фирму";
                ResultRecord = new DealerRecord();
            }

            buttonSaveDealer_IVA.Click += buttonSaveDealer_IVA_Click;
            buttonCancelDealer_IVA.Click += buttonCancelDealer_IVA_Click;
        }

        private void buttonSaveDealer_IVA_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxDealerName_IVA.Text))
            {
                MessageBox.Show("Укажите наименование фирмы-реализатора.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDealerName_IVA.Focus();
                return;
            }

            ResultRecord = new DealerRecord
            {
                Name = textBoxDealerName_IVA.Text.Trim(),
                Address = textBoxDealerAddress_IVA.Text.Trim(),
                Phone = textBoxDealerPhone_IVA.Text.Trim(),
                Note = textBoxDealerNote_IVA.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancelDealer_IVA_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
