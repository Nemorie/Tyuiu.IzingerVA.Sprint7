namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    partial class FormEditDealer_IVA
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
            tableLayoutEditDealer_IVA = new TableLayoutPanel();
            labelDealerNameTitle_IVA = new Label();
            textBoxDealerName_IVA = new TextBox();
            labelDealerAddressTitle_IVA = new Label();
            textBoxDealerAddress_IVA = new TextBox();
            labelDealerPhoneTitle_IVA = new Label();
            textBoxDealerPhone_IVA = new TextBox();
            labelDealerNoteTitle_IVA = new Label();
            textBoxDealerNote_IVA = new TextBox();
            panelButtonsDealer_IVA = new Panel();
            buttonSaveDealer_IVA = new Button();
            buttonCancelDealer_IVA = new Button();
            tableLayoutEditDealer_IVA.SuspendLayout();
            panelButtonsDealer_IVA.SuspendLayout();
            SuspendLayout();

            tableLayoutEditDealer_IVA.ColumnCount = 2;
            tableLayoutEditDealer_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tableLayoutEditDealer_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutEditDealer_IVA.Controls.Add(labelDealerNameTitle_IVA, 0, 0);
            tableLayoutEditDealer_IVA.Controls.Add(textBoxDealerName_IVA, 1, 0);
            tableLayoutEditDealer_IVA.Controls.Add(labelDealerAddressTitle_IVA, 0, 1);
            tableLayoutEditDealer_IVA.Controls.Add(textBoxDealerAddress_IVA, 1, 1);
            tableLayoutEditDealer_IVA.Controls.Add(labelDealerPhoneTitle_IVA, 0, 2);
            tableLayoutEditDealer_IVA.Controls.Add(textBoxDealerPhone_IVA, 1, 2);
            tableLayoutEditDealer_IVA.Controls.Add(labelDealerNoteTitle_IVA, 0, 3);
            tableLayoutEditDealer_IVA.Controls.Add(textBoxDealerNote_IVA, 1, 3);
            tableLayoutEditDealer_IVA.Dock = DockStyle.Fill;
            tableLayoutEditDealer_IVA.Location = new Point(0, 0);
            tableLayoutEditDealer_IVA.Name = "tableLayoutEditDealer_IVA";
            tableLayoutEditDealer_IVA.Padding = new Padding(14, 12, 14, 6);
            tableLayoutEditDealer_IVA.RowCount = 4;
            tableLayoutEditDealer_IVA.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutEditDealer_IVA.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutEditDealer_IVA.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutEditDealer_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutEditDealer_IVA.Size = new Size(460, 224);
            tableLayoutEditDealer_IVA.TabIndex = 0;

            labelDealerNameTitle_IVA.Anchor = AnchorStyles.Left;
            labelDealerNameTitle_IVA.AutoSize = true;
            labelDealerNameTitle_IVA.Name = "labelDealerNameTitle_IVA";
            labelDealerNameTitle_IVA.Text = "Наименование:";

            textBoxDealerName_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxDealerName_IVA.Name = "textBoxDealerName_IVA";
            textBoxDealerName_IVA.TabIndex = 0;

            labelDealerAddressTitle_IVA.Anchor = AnchorStyles.Left;
            labelDealerAddressTitle_IVA.AutoSize = true;
            labelDealerAddressTitle_IVA.Name = "labelDealerAddressTitle_IVA";
            labelDealerAddressTitle_IVA.Text = "Адрес:";

            textBoxDealerAddress_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxDealerAddress_IVA.Name = "textBoxDealerAddress_IVA";
            textBoxDealerAddress_IVA.TabIndex = 1;

            labelDealerPhoneTitle_IVA.Anchor = AnchorStyles.Left;
            labelDealerPhoneTitle_IVA.AutoSize = true;
            labelDealerPhoneTitle_IVA.Name = "labelDealerPhoneTitle_IVA";
            labelDealerPhoneTitle_IVA.Text = "Телефон:";

            textBoxDealerPhone_IVA.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxDealerPhone_IVA.Name = "textBoxDealerPhone_IVA";
            textBoxDealerPhone_IVA.TabIndex = 2;

            labelDealerNoteTitle_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelDealerNoteTitle_IVA.AutoSize = true;
            labelDealerNoteTitle_IVA.Margin = new Padding(3, 8, 3, 0);
            labelDealerNoteTitle_IVA.Name = "labelDealerNoteTitle_IVA";
            labelDealerNoteTitle_IVA.Text = "Примечание:";

            textBoxDealerNote_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxDealerNote_IVA.Multiline = true;
            textBoxDealerNote_IVA.Name = "textBoxDealerNote_IVA";
            textBoxDealerNote_IVA.ScrollBars = ScrollBars.Vertical;
            textBoxDealerNote_IVA.TabIndex = 3;

            panelButtonsDealer_IVA.Controls.Add(buttonSaveDealer_IVA);
            panelButtonsDealer_IVA.Controls.Add(buttonCancelDealer_IVA);
            panelButtonsDealer_IVA.Dock = DockStyle.Bottom;
            panelButtonsDealer_IVA.Location = new Point(0, 224);
            panelButtonsDealer_IVA.Name = "panelButtonsDealer_IVA";
            panelButtonsDealer_IVA.Size = new Size(460, 54);
            panelButtonsDealer_IVA.TabIndex = 1;

            buttonSaveDealer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSaveDealer_IVA.Location = new Point(236, 11);
            buttonSaveDealer_IVA.Name = "buttonSaveDealer_IVA";
            buttonSaveDealer_IVA.Size = new Size(102, 32);
            buttonSaveDealer_IVA.TabIndex = 0;
            buttonSaveDealer_IVA.Text = "Сохранить";
            buttonSaveDealer_IVA.UseVisualStyleBackColor = true;

            buttonCancelDealer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCancelDealer_IVA.DialogResult = DialogResult.Cancel;
            buttonCancelDealer_IVA.Location = new Point(346, 11);
            buttonCancelDealer_IVA.Name = "buttonCancelDealer_IVA";
            buttonCancelDealer_IVA.Size = new Size(100, 32);
            buttonCancelDealer_IVA.TabIndex = 1;
            buttonCancelDealer_IVA.Text = "Отмена";
            buttonCancelDealer_IVA.UseVisualStyleBackColor = true;

            AcceptButton = buttonSaveDealer_IVA;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancelDealer_IVA;
            ClientSize = new Size(460, 278);
            Controls.Add(tableLayoutEditDealer_IVA);
            Controls.Add(panelButtonsDealer_IVA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEditDealer_IVA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Фирма-реализатор";
            tableLayoutEditDealer_IVA.ResumeLayout(false);
            tableLayoutEditDealer_IVA.PerformLayout();
            panelButtonsDealer_IVA.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel tableLayoutEditDealer_IVA;
        private Label labelDealerNameTitle_IVA;
        private TextBox textBoxDealerName_IVA;
        private Label labelDealerAddressTitle_IVA;
        private TextBox textBoxDealerAddress_IVA;
        private Label labelDealerPhoneTitle_IVA;
        private TextBox textBoxDealerPhone_IVA;
        private Label labelDealerNoteTitle_IVA;
        private TextBox textBoxDealerNote_IVA;
        private Panel panelButtonsDealer_IVA;
        private Button buttonSaveDealer_IVA;
        private Button buttonCancelDealer_IVA;
    }
}
