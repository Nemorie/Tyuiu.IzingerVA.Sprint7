namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    partial class FormEditComputer_IVA
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tableLayoutEditComputer_IVA = new TableLayoutPanel();
            labelManufacturer_IVA = new Label();
            textBoxManufacturer_IVA = new TextBox();
            labelProcessorType_IVA = new Label();
            textBoxProcessorType_IVA = new TextBox();
            labelFrequency_IVA = new Label();
            textBoxFrequency_IVA = new TextBox();
            labelRam_IVA = new Label();
            numericUpDownRam_IVA = new NumericUpDown();
            labelDisk_IVA = new Label();
            numericUpDownDisk_IVA = new NumericUpDown();
            labelReleaseDate_IVA = new Label();
            dateTimePickerReleaseDate_IVA = new DateTimePicker();
            labelPrice_IVA = new Label();
            textBoxPrice_IVA = new TextBox();
            labelDealerName_IVA = new Label();
            comboBoxDealerName_IVA = new ComboBox();
            panelButtonsComputer_IVA = new Panel();
            buttonSaveComputer_IVA = new Button();
            buttonCancelComputer_IVA = new Button();
            tableLayoutEditComputer_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRam_IVA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDisk_IVA).BeginInit();
            panelButtonsComputer_IVA.SuspendLayout();
            SuspendLayout();

            tableLayoutEditComputer_IVA.ColumnCount = 2;
            tableLayoutEditComputer_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
            tableLayoutEditComputer_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutEditComputer_IVA.Controls.Add(labelManufacturer_IVA, 0, 0);
            tableLayoutEditComputer_IVA.Controls.Add(textBoxManufacturer_IVA, 1, 0);
            tableLayoutEditComputer_IVA.Controls.Add(labelProcessorType_IVA, 0, 1);
            tableLayoutEditComputer_IVA.Controls.Add(textBoxProcessorType_IVA, 1, 1);
            tableLayoutEditComputer_IVA.Controls.Add(labelFrequency_IVA, 0, 2);
            tableLayoutEditComputer_IVA.Controls.Add(textBoxFrequency_IVA, 1, 2);
            tableLayoutEditComputer_IVA.Controls.Add(labelRam_IVA, 0, 3);
            tableLayoutEditComputer_IVA.Controls.Add(numericUpDownRam_IVA, 1, 3);
            tableLayoutEditComputer_IVA.Controls.Add(labelDisk_IVA, 0, 4);
            tableLayoutEditComputer_IVA.Controls.Add(numericUpDownDisk_IVA, 1, 4);
            tableLayoutEditComputer_IVA.Controls.Add(labelReleaseDate_IVA, 0, 5);
            tableLayoutEditComputer_IVA.Controls.Add(dateTimePickerReleaseDate_IVA, 1, 5);
            tableLayoutEditComputer_IVA.Controls.Add(labelPrice_IVA, 0, 6);
            tableLayoutEditComputer_IVA.Controls.Add(textBoxPrice_IVA, 1, 6);
            tableLayoutEditComputer_IVA.Controls.Add(labelDealerName_IVA, 0, 7);
            tableLayoutEditComputer_IVA.Controls.Add(comboBoxDealerName_IVA, 1, 7);
            tableLayoutEditComputer_IVA.Dock = DockStyle.Fill;
            tableLayoutEditComputer_IVA.Location = new Point(0, 0);
            tableLayoutEditComputer_IVA.Name = "tableLayoutEditComputer_IVA";
            tableLayoutEditComputer_IVA.Padding = new Padding(14, 12, 14, 6);
            tableLayoutEditComputer_IVA.RowCount = 8;
            tableLayoutEditComputer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutEditComputer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutEditComputer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutEditComputer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutEditComputer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutEditComputer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutEditComputer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutEditComputer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutEditComputer_IVA.Size = new Size(476, 326);
            tableLayoutEditComputer_IVA.TabIndex = 0;

            labelManufacturer_IVA.Anchor = AnchorStyles.Left;
            labelManufacturer_IVA.AutoSize = true;
            labelManufacturer_IVA.Name = "labelManufacturer_IVA";
            labelManufacturer_IVA.Text = "Фирма-изготовитель:";

            textBoxManufacturer_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxManufacturer_IVA.Name = "textBoxManufacturer_IVA";
            textBoxManufacturer_IVA.TabIndex = 0;

            labelProcessorType_IVA.Anchor = AnchorStyles.Left;
            labelProcessorType_IVA.AutoSize = true;
            labelProcessorType_IVA.Name = "labelProcessorType_IVA";
            labelProcessorType_IVA.Text = "Тип процессора:";

            textBoxProcessorType_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxProcessorType_IVA.Name = "textBoxProcessorType_IVA";
            textBoxProcessorType_IVA.TabIndex = 1;

            labelFrequency_IVA.Anchor = AnchorStyles.Left;
            labelFrequency_IVA.AutoSize = true;
            labelFrequency_IVA.Name = "labelFrequency_IVA";
            labelFrequency_IVA.Text = "Тактовая частота (ГГц):";

            textBoxFrequency_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxFrequency_IVA.Name = "textBoxFrequency_IVA";
            textBoxFrequency_IVA.TabIndex = 2;

            labelRam_IVA.Anchor = AnchorStyles.Left;
            labelRam_IVA.AutoSize = true;
            labelRam_IVA.Name = "labelRam_IVA";
            labelRam_IVA.Text = "Объем ОЗУ (ГБ):";

            numericUpDownRam_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numericUpDownRam_IVA.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numericUpDownRam_IVA.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownRam_IVA.Name = "numericUpDownRam_IVA";
            numericUpDownRam_IVA.TabIndex = 3;
            numericUpDownRam_IVA.Value = new decimal(new int[] { 16, 0, 0, 0 });

            labelDisk_IVA.Anchor = AnchorStyles.Left;
            labelDisk_IVA.AutoSize = true;
            labelDisk_IVA.Name = "labelDisk_IVA";
            labelDisk_IVA.Text = "Объем диска (ГБ):";

            numericUpDownDisk_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numericUpDownDisk_IVA.Increment = new decimal(new int[] { 128, 0, 0, 0 });
            numericUpDownDisk_IVA.Maximum = new decimal(new int[] { 32768, 0, 0, 0 });
            numericUpDownDisk_IVA.Minimum = new decimal(new int[] { 64, 0, 0, 0 });
            numericUpDownDisk_IVA.Name = "numericUpDownDisk_IVA";
            numericUpDownDisk_IVA.TabIndex = 4;
            numericUpDownDisk_IVA.Value = new decimal(new int[] { 512, 0, 0, 0 });

            labelReleaseDate_IVA.Anchor = AnchorStyles.Left;
            labelReleaseDate_IVA.AutoSize = true;
            labelReleaseDate_IVA.Name = "labelReleaseDate_IVA";
            labelReleaseDate_IVA.Text = "Дата выпуска:";

            dateTimePickerReleaseDate_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dateTimePickerReleaseDate_IVA.Format = DateTimePickerFormat.Short;
            dateTimePickerReleaseDate_IVA.Name = "dateTimePickerReleaseDate_IVA";
            dateTimePickerReleaseDate_IVA.TabIndex = 5;

            labelPrice_IVA.Anchor = AnchorStyles.Left;
            labelPrice_IVA.AutoSize = true;
            labelPrice_IVA.Name = "labelPrice_IVA";
            labelPrice_IVA.Text = "Цена (руб.):";

            textBoxPrice_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxPrice_IVA.Name = "textBoxPrice_IVA";
            textBoxPrice_IVA.TabIndex = 6;

            labelDealerName_IVA.Anchor = AnchorStyles.Left;
            labelDealerName_IVA.AutoSize = true;
            labelDealerName_IVA.Name = "labelDealerName_IVA";
            labelDealerName_IVA.Text = "Фирма-реализатор:";

            comboBoxDealerName_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxDealerName_IVA.FormattingEnabled = true;
            comboBoxDealerName_IVA.Name = "comboBoxDealerName_IVA";
            comboBoxDealerName_IVA.TabIndex = 7;

            panelButtonsComputer_IVA.Controls.Add(buttonSaveComputer_IVA);
            panelButtonsComputer_IVA.Controls.Add(buttonCancelComputer_IVA);
            panelButtonsComputer_IVA.Dock = DockStyle.Bottom;
            panelButtonsComputer_IVA.Location = new Point(0, 326);
            panelButtonsComputer_IVA.Name = "panelButtonsComputer_IVA";
            panelButtonsComputer_IVA.Size = new Size(476, 54);
            panelButtonsComputer_IVA.TabIndex = 1;

            buttonSaveComputer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSaveComputer_IVA.Location = new Point(252, 11);
            buttonSaveComputer_IVA.Name = "buttonSaveComputer_IVA";
            buttonSaveComputer_IVA.Size = new Size(102, 32);
            buttonSaveComputer_IVA.TabIndex = 0;
            buttonSaveComputer_IVA.Text = "Сохранить";
            buttonSaveComputer_IVA.UseVisualStyleBackColor = true;

            buttonCancelComputer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCancelComputer_IVA.DialogResult = DialogResult.Cancel;
            buttonCancelComputer_IVA.Location = new Point(362, 11);
            buttonCancelComputer_IVA.Name = "buttonCancelComputer_IVA";
            buttonCancelComputer_IVA.Size = new Size(100, 32);
            buttonCancelComputer_IVA.TabIndex = 1;
            buttonCancelComputer_IVA.Text = "Отмена";
            buttonCancelComputer_IVA.UseVisualStyleBackColor = true;

            AcceptButton = buttonSaveComputer_IVA;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancelComputer_IVA;
            ClientSize = new Size(476, 380);
            Controls.Add(tableLayoutEditComputer_IVA);
            Controls.Add(panelButtonsComputer_IVA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEditComputer_IVA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Запись ЭВМ";
            tableLayoutEditComputer_IVA.ResumeLayout(false);
            tableLayoutEditComputer_IVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRam_IVA).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDisk_IVA).EndInit();
            panelButtonsComputer_IVA.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel tableLayoutEditComputer_IVA;
        private Label labelManufacturer_IVA;
        private TextBox textBoxManufacturer_IVA;
        private Label labelProcessorType_IVA;
        private TextBox textBoxProcessorType_IVA;
        private Label labelFrequency_IVA;
        private TextBox textBoxFrequency_IVA;
        private Label labelRam_IVA;
        private NumericUpDown numericUpDownRam_IVA;
        private Label labelDisk_IVA;
        private NumericUpDown numericUpDownDisk_IVA;
        private Label labelReleaseDate_IVA;
        private DateTimePicker dateTimePickerReleaseDate_IVA;
        private Label labelPrice_IVA;
        private TextBox textBoxPrice_IVA;
        private Label labelDealerName_IVA;
        private ComboBox comboBoxDealerName_IVA;
        private Panel panelButtonsComputer_IVA;
        private Button buttonSaveComputer_IVA;
        private Button buttonCancelComputer_IVA;
    }
}
