namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    partial class FormMain_IVA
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
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartAreaMain_IVA = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legendMain_IVA = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series seriesMain_IVA = new System.Windows.Forms.DataVisualization.Charting.Series();

            menuStripMain_IVA = new MenuStrip();
            toolStripMenuItemFile_IVA = new ToolStripMenuItem();
            toolStripMenuItemOpenComputers_IVA = new ToolStripMenuItem();
            toolStripMenuItemOpenDealers_IVA = new ToolStripMenuItem();
            toolStripSeparatorFileFirst_IVA = new ToolStripSeparator();
            toolStripMenuItemSaveComputers_IVA = new ToolStripMenuItem();
            toolStripMenuItemSaveDealers_IVA = new ToolStripMenuItem();
            toolStripMenuItemSaveAll_IVA = new ToolStripMenuItem();
            toolStripSeparatorFileSecond_IVA = new ToolStripSeparator();
            toolStripMenuItemExit_IVA = new ToolStripMenuItem();
            toolStripMenuItemRecords_IVA = new ToolStripMenuItem();
            toolStripMenuItemAddRecord_IVA = new ToolStripMenuItem();
            toolStripMenuItemEditRecord_IVA = new ToolStripMenuItem();
            toolStripMenuItemDeleteRecord_IVA = new ToolStripMenuItem();
            toolStripMenuItemData_IVA = new ToolStripMenuItem();
            toolStripMenuItemRefreshStats_IVA = new ToolStripMenuItem();
            toolStripMenuItemBuildChart_IVA = new ToolStripMenuItem();
            toolStripMenuItemResetFilters_IVA = new ToolStripMenuItem();
            toolStripMenuItemHelp_IVA = new ToolStripMenuItem();
            toolStripMenuItemGuide_IVA = new ToolStripMenuItem();
            toolStripMenuItemAbout_IVA = new ToolStripMenuItem();

            toolStripMain_IVA = new ToolStrip();
            toolStripButtonOpen_IVA = new ToolStripButton();
            toolStripButtonSave_IVA = new ToolStripButton();
            toolStripSeparatorBarFirst_IVA = new ToolStripSeparator();
            toolStripButtonAdd_IVA = new ToolStripButton();
            toolStripButtonEdit_IVA = new ToolStripButton();
            toolStripButtonDelete_IVA = new ToolStripButton();
            toolStripSeparatorBarSecond_IVA = new ToolStripSeparator();
            toolStripButtonChart_IVA = new ToolStripButton();
            toolStripSeparatorBarThird_IVA = new ToolStripSeparator();
            toolStripButtonGuide_IVA = new ToolStripButton();
            toolStripButtonAbout_IVA = new ToolStripButton();

            statusStripMain_IVA = new StatusStrip();
            toolStripStatusLabelFile_IVA = new ToolStripStatusLabel();
            toolStripStatusLabelCount_IVA = new ToolStripStatusLabel();
            toolStripStatusLabelMessage_IVA = new ToolStripStatusLabel();

            tabControlMain_IVA = new TabControl();
            tabPageComputers_IVA = new TabPage();
            dataGridViewComputers_IVA = new DataGridView();
            columnManufacturer_IVA = new DataGridViewTextBoxColumn();
            columnProcessor_IVA = new DataGridViewTextBoxColumn();
            columnFrequency_IVA = new DataGridViewTextBoxColumn();
            columnRam_IVA = new DataGridViewTextBoxColumn();
            columnDisk_IVA = new DataGridViewTextBoxColumn();
            columnReleaseDate_IVA = new DataGridViewTextBoxColumn();
            columnPrice_IVA = new DataGridViewTextBoxColumn();
            columnDealer_IVA = new DataGridViewTextBoxColumn();

            flowLayoutComputersTop_IVA = new FlowLayoutPanel();
            labelSearchComputer_IVA = new Label();
            textBoxSearchComputer_IVA = new TextBox();
            labelFilterManufacturer_IVA = new Label();
            comboBoxFilterManufacturer_IVA = new ComboBox();
            labelSortComputerField_IVA = new Label();
            comboBoxSortComputerField_IVA = new ComboBox();
            comboBoxSortComputerDirection_IVA = new ComboBox();
            buttonResetComputerFilter_IVA = new Button();
            buttonAddComputer_IVA = new Button();
            buttonEditComputer_IVA = new Button();
            buttonDeleteComputer_IVA = new Button();

            groupBoxStatistics_IVA = new GroupBox();
            tableLayoutStatistics_IVA = new TableLayoutPanel();
            labelStatCount_IVA = new Label();
            labelStatPriceSum_IVA = new Label();
            labelStatPriceAvg_IVA = new Label();
            labelStatPriceMin_IVA = new Label();
            labelStatPriceMax_IVA = new Label();
            labelStatRamTitle_IVA = new Label();
            labelStatRamSum_IVA = new Label();
            labelStatRamAvg_IVA = new Label();
            labelStatRamMin_IVA = new Label();
            labelStatRamMax_IVA = new Label();

            tabPageDealers_IVA = new TabPage();
            dataGridViewDealers_IVA = new DataGridView();
            columnDealerName_IVA = new DataGridViewTextBoxColumn();
            columnDealerAddress_IVA = new DataGridViewTextBoxColumn();
            columnDealerPhone_IVA = new DataGridViewTextBoxColumn();
            columnDealerNote_IVA = new DataGridViewTextBoxColumn();

            flowLayoutDealersTop_IVA = new FlowLayoutPanel();
            labelSearchDealer_IVA = new Label();
            textBoxSearchDealer_IVA = new TextBox();
            labelSortDealerField_IVA = new Label();
            comboBoxSortDealerField_IVA = new ComboBox();
            comboBoxSortDealerDirection_IVA = new ComboBox();
            buttonResetDealerFilter_IVA = new Button();
            buttonAddDealer_IVA = new Button();
            buttonEditDealer_IVA = new Button();
            buttonDeleteDealer_IVA = new Button();

            tabPageCharts_IVA = new TabPage();
            chartStatistics_IVA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            flowLayoutChartsTop_IVA = new FlowLayoutPanel();
            labelChartMetric_IVA = new Label();
            comboBoxChartMetric_IVA = new ComboBox();
            buttonBuildChart_IVA = new Button();

            toolTipMain_IVA = new ToolTip(components);
            openFileDialogCsv_IVA = new OpenFileDialog();
            saveFileDialogCsv_IVA = new SaveFileDialog();

            menuStripMain_IVA.SuspendLayout();
            toolStripMain_IVA.SuspendLayout();
            statusStripMain_IVA.SuspendLayout();
            tabControlMain_IVA.SuspendLayout();
            tabPageComputers_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_IVA).BeginInit();
            flowLayoutComputersTop_IVA.SuspendLayout();
            groupBoxStatistics_IVA.SuspendLayout();
            tableLayoutStatistics_IVA.SuspendLayout();
            tabPageDealers_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDealers_IVA).BeginInit();
            flowLayoutDealersTop_IVA.SuspendLayout();
            tabPageCharts_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartStatistics_IVA).BeginInit();
            flowLayoutChartsTop_IVA.SuspendLayout();
            SuspendLayout();

            menuStripMain_IVA.ImageScalingSize = new Size(20, 20);
            menuStripMain_IVA.Items.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemFile_IVA,
                toolStripMenuItemRecords_IVA,
                toolStripMenuItemData_IVA,
                toolStripMenuItemHelp_IVA
            });
            menuStripMain_IVA.Location = new Point(0, 0);
            menuStripMain_IVA.Name = "menuStripMain_IVA";
            menuStripMain_IVA.Size = new Size(1180, 28);
            menuStripMain_IVA.TabIndex = 0;

            toolStripMenuItemFile_IVA.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemOpenComputers_IVA,
                toolStripMenuItemOpenDealers_IVA,
                toolStripSeparatorFileFirst_IVA,
                toolStripMenuItemSaveComputers_IVA,
                toolStripMenuItemSaveDealers_IVA,
                toolStripMenuItemSaveAll_IVA,
                toolStripSeparatorFileSecond_IVA,
                toolStripMenuItemExit_IVA
            });
            toolStripMenuItemFile_IVA.Name = "toolStripMenuItemFile_IVA";
            toolStripMenuItemFile_IVA.Text = "Файл";

            toolStripMenuItemOpenComputers_IVA.Name = "toolStripMenuItemOpenComputers_IVA";
            toolStripMenuItemOpenComputers_IVA.Text = "Открыть ЭВМ (CSV)...";

            toolStripMenuItemOpenDealers_IVA.Name = "toolStripMenuItemOpenDealers_IVA";
            toolStripMenuItemOpenDealers_IVA.Text = "Открыть фирмы (CSV)...";

            toolStripSeparatorFileFirst_IVA.Name = "toolStripSeparatorFileFirst_IVA";

            toolStripMenuItemSaveComputers_IVA.Name = "toolStripMenuItemSaveComputers_IVA";
            toolStripMenuItemSaveComputers_IVA.Text = "Сохранить ЭВМ (CSV)...";

            toolStripMenuItemSaveDealers_IVA.Name = "toolStripMenuItemSaveDealers_IVA";
            toolStripMenuItemSaveDealers_IVA.Text = "Сохранить фирмы (CSV)...";

            toolStripMenuItemSaveAll_IVA.Name = "toolStripMenuItemSaveAll_IVA";
            toolStripMenuItemSaveAll_IVA.Text = "Сохранить всё";

            toolStripSeparatorFileSecond_IVA.Name = "toolStripSeparatorFileSecond_IVA";

            toolStripMenuItemExit_IVA.Name = "toolStripMenuItemExit_IVA";
            toolStripMenuItemExit_IVA.Text = "Выход";

            toolStripMenuItemRecords_IVA.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemAddRecord_IVA,
                toolStripMenuItemEditRecord_IVA,
                toolStripMenuItemDeleteRecord_IVA
            });
            toolStripMenuItemRecords_IVA.Name = "toolStripMenuItemRecords_IVA";
            toolStripMenuItemRecords_IVA.Text = "Записи";

            toolStripMenuItemAddRecord_IVA.Name = "toolStripMenuItemAddRecord_IVA";
            toolStripMenuItemAddRecord_IVA.Text = "Добавить запись";

            toolStripMenuItemEditRecord_IVA.Name = "toolStripMenuItemEditRecord_IVA";
            toolStripMenuItemEditRecord_IVA.Text = "Редактировать запись";

            toolStripMenuItemDeleteRecord_IVA.Name = "toolStripMenuItemDeleteRecord_IVA";
            toolStripMenuItemDeleteRecord_IVA.Text = "Удалить запись";

            toolStripMenuItemData_IVA.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemRefreshStats_IVA,
                toolStripMenuItemBuildChart_IVA,
                toolStripMenuItemResetFilters_IVA
            });
            toolStripMenuItemData_IVA.Name = "toolStripMenuItemData_IVA";
            toolStripMenuItemData_IVA.Text = "Данные";

            toolStripMenuItemRefreshStats_IVA.Name = "toolStripMenuItemRefreshStats_IVA";
            toolStripMenuItemRefreshStats_IVA.Text = "Обновить статистику";

            toolStripMenuItemBuildChart_IVA.Name = "toolStripMenuItemBuildChart_IVA";
            toolStripMenuItemBuildChart_IVA.Text = "Построить график";

            toolStripMenuItemResetFilters_IVA.Name = "toolStripMenuItemResetFilters_IVA";
            toolStripMenuItemResetFilters_IVA.Text = "Сбросить фильтры";

            toolStripMenuItemHelp_IVA.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemGuide_IVA,
                toolStripMenuItemAbout_IVA
            });
            toolStripMenuItemHelp_IVA.Name = "toolStripMenuItemHelp_IVA";
            toolStripMenuItemHelp_IVA.Text = "Справка";

            toolStripMenuItemGuide_IVA.Name = "toolStripMenuItemGuide_IVA";
            toolStripMenuItemGuide_IVA.Text = "Руководство пользователя";

            toolStripMenuItemAbout_IVA.Name = "toolStripMenuItemAbout_IVA";
            toolStripMenuItemAbout_IVA.Text = "О программе";

            toolStripMain_IVA.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_IVA.ImageScalingSize = new Size(20, 20);
            toolStripMain_IVA.Items.AddRange(new ToolStripItem[]
            {
                toolStripButtonOpen_IVA,
                toolStripButtonSave_IVA,
                toolStripSeparatorBarFirst_IVA,
                toolStripButtonAdd_IVA,
                toolStripButtonEdit_IVA,
                toolStripButtonDelete_IVA,
                toolStripSeparatorBarSecond_IVA,
                toolStripButtonChart_IVA,
                toolStripSeparatorBarThird_IVA,
                toolStripButtonGuide_IVA,
                toolStripButtonAbout_IVA
            });
            toolStripMain_IVA.Location = new Point(0, 28);
            toolStripMain_IVA.Name = "toolStripMain_IVA";
            toolStripMain_IVA.Padding = new Padding(4, 2, 4, 2);
            toolStripMain_IVA.Size = new Size(1180, 32);
            toolStripMain_IVA.TabIndex = 1;

            toolStripButtonOpen_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpen_IVA.Name = "toolStripButtonOpen_IVA";
            toolStripButtonOpen_IVA.Text = "Открыть";
            toolStripButtonOpen_IVA.ToolTipText = "Открыть CSV-файл для текущей вкладки";

            toolStripButtonSave_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave_IVA.Name = "toolStripButtonSave_IVA";
            toolStripButtonSave_IVA.Text = "Сохранить";
            toolStripButtonSave_IVA.ToolTipText = "Сохранить данные текущей вкладки в CSV-файл";

            toolStripSeparatorBarFirst_IVA.Name = "toolStripSeparatorBarFirst_IVA";

            toolStripButtonAdd_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAdd_IVA.Name = "toolStripButtonAdd_IVA";
            toolStripButtonAdd_IVA.Text = "Добавить";
            toolStripButtonAdd_IVA.ToolTipText = "Добавить новую запись";

            toolStripButtonEdit_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEdit_IVA.Name = "toolStripButtonEdit_IVA";
            toolStripButtonEdit_IVA.Text = "Изменить";
            toolStripButtonEdit_IVA.ToolTipText = "Редактировать выбранную запись";

            toolStripButtonDelete_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDelete_IVA.Name = "toolStripButtonDelete_IVA";
            toolStripButtonDelete_IVA.Text = "Удалить";
            toolStripButtonDelete_IVA.ToolTipText = "Удалить выбранную запись";

            toolStripSeparatorBarSecond_IVA.Name = "toolStripSeparatorBarSecond_IVA";

            toolStripButtonChart_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonChart_IVA.Name = "toolStripButtonChart_IVA";
            toolStripButtonChart_IVA.Text = "График";
            toolStripButtonChart_IVA.ToolTipText = "Перейти к графику и обновить диаграмму";

            toolStripSeparatorBarThird_IVA.Name = "toolStripSeparatorBarThird_IVA";

            toolStripButtonGuide_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonGuide_IVA.Name = "toolStripButtonGuide_IVA";
            toolStripButtonGuide_IVA.Text = "Руководство";
            toolStripButtonGuide_IVA.ToolTipText = "Открыть краткое руководство пользователя";

            toolStripButtonAbout_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAbout_IVA.Name = "toolStripButtonAbout_IVA";
            toolStripButtonAbout_IVA.Text = "О программе";
            toolStripButtonAbout_IVA.ToolTipText = "Показать сведения о программе и разработчике";

            statusStripMain_IVA.Items.AddRange(new ToolStripItem[]
            {
                toolStripStatusLabelFile_IVA,
                toolStripStatusLabelCount_IVA,
                toolStripStatusLabelMessage_IVA
            });
            statusStripMain_IVA.Location = new Point(0, 694);
            statusStripMain_IVA.Name = "statusStripMain_IVA";
            statusStripMain_IVA.Size = new Size(1180, 26);
            statusStripMain_IVA.TabIndex = 2;

            toolStripStatusLabelFile_IVA.BorderSides = ToolStripStatusLabelBorderSides.Right;
            toolStripStatusLabelFile_IVA.Name = "toolStripStatusLabelFile_IVA";
            toolStripStatusLabelFile_IVA.Text = "Файл: не выбран";

            toolStripStatusLabelCount_IVA.BorderSides = ToolStripStatusLabelBorderSides.Right;
            toolStripStatusLabelCount_IVA.Name = "toolStripStatusLabelCount_IVA";
            toolStripStatusLabelCount_IVA.Text = "Записей: 0";

            toolStripStatusLabelMessage_IVA.Name = "toolStripStatusLabelMessage_IVA";
            toolStripStatusLabelMessage_IVA.Spring = true;
            toolStripStatusLabelMessage_IVA.Text = "Готово";
            toolStripStatusLabelMessage_IVA.TextAlign = ContentAlignment.MiddleLeft;

            tabControlMain_IVA.Controls.Add(tabPageComputers_IVA);
            tabControlMain_IVA.Controls.Add(tabPageDealers_IVA);
            tabControlMain_IVA.Controls.Add(tabPageCharts_IVA);
            tabControlMain_IVA.Dock = DockStyle.Fill;
            tabControlMain_IVA.Location = new Point(0, 60);
            tabControlMain_IVA.Name = "tabControlMain_IVA";
            tabControlMain_IVA.Padding = new Point(12, 4);
            tabControlMain_IVA.SelectedIndex = 0;
            tabControlMain_IVA.Size = new Size(1180, 634);
            tabControlMain_IVA.TabIndex = 3;

            tabPageComputers_IVA.Controls.Add(dataGridViewComputers_IVA);
            tabPageComputers_IVA.Controls.Add(groupBoxStatistics_IVA);
            tabPageComputers_IVA.Controls.Add(flowLayoutComputersTop_IVA);
            tabPageComputers_IVA.Location = new Point(4, 29);
            tabPageComputers_IVA.Name = "tabPageComputers_IVA";
            tabPageComputers_IVA.Padding = new Padding(6);
            tabPageComputers_IVA.Size = new Size(1172, 601);
            tabPageComputers_IVA.TabIndex = 0;
            tabPageComputers_IVA.Text = "Персональные ЭВМ";
            tabPageComputers_IVA.UseVisualStyleBackColor = true;

            flowLayoutComputersTop_IVA.AutoSize = true;
            flowLayoutComputersTop_IVA.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutComputersTop_IVA.Controls.Add(labelSearchComputer_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(textBoxSearchComputer_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(labelFilterManufacturer_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(comboBoxFilterManufacturer_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(labelSortComputerField_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(comboBoxSortComputerField_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(comboBoxSortComputerDirection_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(buttonResetComputerFilter_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(buttonAddComputer_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(buttonEditComputer_IVA);
            flowLayoutComputersTop_IVA.Controls.Add(buttonDeleteComputer_IVA);
            flowLayoutComputersTop_IVA.Dock = DockStyle.Top;
            flowLayoutComputersTop_IVA.Location = new Point(6, 6);
            flowLayoutComputersTop_IVA.Name = "flowLayoutComputersTop_IVA";
            flowLayoutComputersTop_IVA.Padding = new Padding(2, 4, 2, 6);
            flowLayoutComputersTop_IVA.Size = new Size(1160, 44);
            flowLayoutComputersTop_IVA.TabIndex = 0;

            labelSearchComputer_IVA.AutoSize = true;
            labelSearchComputer_IVA.Margin = new Padding(3, 8, 2, 3);
            labelSearchComputer_IVA.Name = "labelSearchComputer_IVA";
            labelSearchComputer_IVA.Text = "Поиск:";

            textBoxSearchComputer_IVA.Margin = new Padding(2, 4, 6, 3);
            textBoxSearchComputer_IVA.Name = "textBoxSearchComputer_IVA";
            textBoxSearchComputer_IVA.Size = new Size(115, 27);
            textBoxSearchComputer_IVA.TabIndex = 0;

            labelFilterManufacturer_IVA.AutoSize = true;
            labelFilterManufacturer_IVA.Margin = new Padding(2, 8, 2, 3);
            labelFilterManufacturer_IVA.Name = "labelFilterManufacturer_IVA";
            labelFilterManufacturer_IVA.Text = "Фильтр:";

            comboBoxFilterManufacturer_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterManufacturer_IVA.FormattingEnabled = true;
            comboBoxFilterManufacturer_IVA.Margin = new Padding(2, 4, 6, 3);
            comboBoxFilterManufacturer_IVA.Name = "comboBoxFilterManufacturer_IVA";
            comboBoxFilterManufacturer_IVA.Size = new Size(165, 28);
            comboBoxFilterManufacturer_IVA.TabIndex = 1;

            labelSortComputerField_IVA.AutoSize = true;
            labelSortComputerField_IVA.Margin = new Padding(2, 8, 2, 3);
            labelSortComputerField_IVA.Name = "labelSortComputerField_IVA";
            labelSortComputerField_IVA.Text = "Сорт.:";

            comboBoxSortComputerField_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortComputerField_IVA.FormattingEnabled = true;
            comboBoxSortComputerField_IVA.Margin = new Padding(2, 4, 3, 3);
            comboBoxSortComputerField_IVA.Name = "comboBoxSortComputerField_IVA";
            comboBoxSortComputerField_IVA.Size = new Size(155, 28);
            comboBoxSortComputerField_IVA.TabIndex = 2;

            comboBoxSortComputerDirection_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortComputerDirection_IVA.FormattingEnabled = true;
            comboBoxSortComputerDirection_IVA.Margin = new Padding(2, 4, 6, 3);
            comboBoxSortComputerDirection_IVA.Name = "comboBoxSortComputerDirection_IVA";
            comboBoxSortComputerDirection_IVA.Size = new Size(130, 28);
            comboBoxSortComputerDirection_IVA.TabIndex = 3;

            buttonResetComputerFilter_IVA.Margin = new Padding(2, 3, 6, 3);
            buttonResetComputerFilter_IVA.Name = "buttonResetComputerFilter_IVA";
            buttonResetComputerFilter_IVA.Size = new Size(78, 29);
            buttonResetComputerFilter_IVA.TabIndex = 4;
            buttonResetComputerFilter_IVA.Text = "Сбросить";
            buttonResetComputerFilter_IVA.UseVisualStyleBackColor = true;

            buttonAddComputer_IVA.Margin = new Padding(2, 3, 3, 3);
            buttonAddComputer_IVA.Name = "buttonAddComputer_IVA";
            buttonAddComputer_IVA.Size = new Size(80, 29);
            buttonAddComputer_IVA.TabIndex = 5;
            buttonAddComputer_IVA.Text = "Добавить";
            buttonAddComputer_IVA.UseVisualStyleBackColor = true;

            buttonEditComputer_IVA.Margin = new Padding(2, 3, 3, 3);
            buttonEditComputer_IVA.Name = "buttonEditComputer_IVA";
            buttonEditComputer_IVA.Size = new Size(80, 29);
            buttonEditComputer_IVA.TabIndex = 6;
            buttonEditComputer_IVA.Text = "Изменить";
            buttonEditComputer_IVA.UseVisualStyleBackColor = true;

            buttonDeleteComputer_IVA.Margin = new Padding(2, 3, 2, 3);
            buttonDeleteComputer_IVA.Name = "buttonDeleteComputer_IVA";
            buttonDeleteComputer_IVA.Size = new Size(74, 29);
            buttonDeleteComputer_IVA.TabIndex = 7;
            buttonDeleteComputer_IVA.Text = "Удалить";
            buttonDeleteComputer_IVA.UseVisualStyleBackColor = true;

            dataGridViewComputers_IVA.AllowUserToAddRows = false;
            dataGridViewComputers_IVA.AllowUserToDeleteRows = false;
            dataGridViewComputers_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewComputers_IVA.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewComputers_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewComputers_IVA.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewComputers_IVA.Columns.AddRange(new DataGridViewColumn[]
            {
                columnManufacturer_IVA,
                columnProcessor_IVA,
                columnFrequency_IVA,
                columnRam_IVA,
                columnDisk_IVA,
                columnReleaseDate_IVA,
                columnPrice_IVA,
                columnDealer_IVA
            });
            dataGridViewComputers_IVA.Dock = DockStyle.Fill;
            dataGridViewComputers_IVA.Location = new Point(6, 50);
            dataGridViewComputers_IVA.MultiSelect = false;
            dataGridViewComputers_IVA.Name = "dataGridViewComputers_IVA";
            dataGridViewComputers_IVA.ReadOnly = true;
            dataGridViewComputers_IVA.RowHeadersVisible = false;
            dataGridViewComputers_IVA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewComputers_IVA.Size = new Size(1160, 457);
            dataGridViewComputers_IVA.TabIndex = 1;

            columnManufacturer_IVA.HeaderText = "Фирма-изготовитель";
            columnManufacturer_IVA.Name = "columnManufacturer_IVA";

            columnProcessor_IVA.FillWeight = 130F;
            columnProcessor_IVA.HeaderText = "Тип процессора";
            columnProcessor_IVA.Name = "columnProcessor_IVA";

            columnFrequency_IVA.FillWeight = 115F;
            columnFrequency_IVA.HeaderText = "Частота (ГГц)";
            columnFrequency_IVA.Name = "columnFrequency_IVA";

            columnRam_IVA.FillWeight = 70F;
            columnRam_IVA.HeaderText = "ОЗУ (ГБ)";
            columnRam_IVA.Name = "columnRam_IVA";

            columnDisk_IVA.FillWeight = 80F;
            columnDisk_IVA.HeaderText = "Диск (ГБ)";
            columnDisk_IVA.Name = "columnDisk_IVA";

            columnReleaseDate_IVA.FillWeight = 90F;
            columnReleaseDate_IVA.HeaderText = "Дата выпуска";
            columnReleaseDate_IVA.Name = "columnReleaseDate_IVA";

            columnPrice_IVA.FillWeight = 95F;
            columnPrice_IVA.HeaderText = "Цена (руб.)";
            columnPrice_IVA.Name = "columnPrice_IVA";

            columnDealer_IVA.HeaderText = "Фирма-реализатор";
            columnDealer_IVA.Name = "columnDealer_IVA";

            groupBoxStatistics_IVA.Controls.Add(tableLayoutStatistics_IVA);
            groupBoxStatistics_IVA.Dock = DockStyle.Bottom;
            groupBoxStatistics_IVA.Location = new Point(6, 507);
            groupBoxStatistics_IVA.Name = "groupBoxStatistics_IVA";
            groupBoxStatistics_IVA.Padding = new Padding(8, 4, 8, 6);
            groupBoxStatistics_IVA.Size = new Size(1160, 88);
            groupBoxStatistics_IVA.TabIndex = 2;
            groupBoxStatistics_IVA.TabStop = false;
            groupBoxStatistics_IVA.Text = "Статистика по отображаемым записям";

            tableLayoutStatistics_IVA.ColumnCount = 5;
            tableLayoutStatistics_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutStatistics_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutStatistics_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutStatistics_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutStatistics_IVA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutStatistics_IVA.Controls.Add(labelStatCount_IVA, 0, 0);
            tableLayoutStatistics_IVA.Controls.Add(labelStatPriceSum_IVA, 1, 0);
            tableLayoutStatistics_IVA.Controls.Add(labelStatPriceAvg_IVA, 2, 0);
            tableLayoutStatistics_IVA.Controls.Add(labelStatPriceMin_IVA, 3, 0);
            tableLayoutStatistics_IVA.Controls.Add(labelStatPriceMax_IVA, 4, 0);
            tableLayoutStatistics_IVA.Controls.Add(labelStatRamTitle_IVA, 0, 1);
            tableLayoutStatistics_IVA.Controls.Add(labelStatRamSum_IVA, 1, 1);
            tableLayoutStatistics_IVA.Controls.Add(labelStatRamAvg_IVA, 2, 1);
            tableLayoutStatistics_IVA.Controls.Add(labelStatRamMin_IVA, 3, 1);
            tableLayoutStatistics_IVA.Controls.Add(labelStatRamMax_IVA, 4, 1);
            tableLayoutStatistics_IVA.Dock = DockStyle.Fill;
            tableLayoutStatistics_IVA.Location = new Point(8, 24);
            tableLayoutStatistics_IVA.Name = "tableLayoutStatistics_IVA";
            tableLayoutStatistics_IVA.RowCount = 2;
            tableLayoutStatistics_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutStatistics_IVA.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutStatistics_IVA.Size = new Size(1144, 58);
            tableLayoutStatistics_IVA.TabIndex = 0;

            labelStatCount_IVA.Anchor = AnchorStyles.Left;
            labelStatCount_IVA.AutoSize = true;
            labelStatCount_IVA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelStatCount_IVA.Name = "labelStatCount_IVA";
            labelStatCount_IVA.Text = "Количество: 0";

            labelStatPriceSum_IVA.Anchor = AnchorStyles.Left;
            labelStatPriceSum_IVA.AutoSize = true;
            labelStatPriceSum_IVA.Name = "labelStatPriceSum_IVA";
            labelStatPriceSum_IVA.Text = "Сумма цен: 0 руб.";

            labelStatPriceAvg_IVA.Anchor = AnchorStyles.Left;
            labelStatPriceAvg_IVA.AutoSize = true;
            labelStatPriceAvg_IVA.Name = "labelStatPriceAvg_IVA";
            labelStatPriceAvg_IVA.Text = "Средняя цена: 0 руб.";

            labelStatPriceMin_IVA.Anchor = AnchorStyles.Left;
            labelStatPriceMin_IVA.AutoSize = true;
            labelStatPriceMin_IVA.Name = "labelStatPriceMin_IVA";
            labelStatPriceMin_IVA.Text = "Мин. цена: 0 руб.";

            labelStatPriceMax_IVA.Anchor = AnchorStyles.Left;
            labelStatPriceMax_IVA.AutoSize = true;
            labelStatPriceMax_IVA.Name = "labelStatPriceMax_IVA";
            labelStatPriceMax_IVA.Text = "Макс. цена: 0 руб.";

            labelStatRamTitle_IVA.Anchor = AnchorStyles.Left;
            labelStatRamTitle_IVA.AutoSize = true;
            labelStatRamTitle_IVA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelStatRamTitle_IVA.Name = "labelStatRamTitle_IVA";
            labelStatRamTitle_IVA.Text = "Показатели ОЗУ:";

            labelStatRamSum_IVA.Anchor = AnchorStyles.Left;
            labelStatRamSum_IVA.AutoSize = true;
            labelStatRamSum_IVA.Name = "labelStatRamSum_IVA";
            labelStatRamSum_IVA.Text = "Сумма ОЗУ: 0 ГБ";

            labelStatRamAvg_IVA.Anchor = AnchorStyles.Left;
            labelStatRamAvg_IVA.AutoSize = true;
            labelStatRamAvg_IVA.Name = "labelStatRamAvg_IVA";
            labelStatRamAvg_IVA.Text = "Среднее ОЗУ: 0 ГБ";

            labelStatRamMin_IVA.Anchor = AnchorStyles.Left;
            labelStatRamMin_IVA.AutoSize = true;
            labelStatRamMin_IVA.Name = "labelStatRamMin_IVA";
            labelStatRamMin_IVA.Text = "Мин. ОЗУ: 0 ГБ";

            labelStatRamMax_IVA.Anchor = AnchorStyles.Left;
            labelStatRamMax_IVA.AutoSize = true;
            labelStatRamMax_IVA.Name = "labelStatRamMax_IVA";
            labelStatRamMax_IVA.Text = "Макс. ОЗУ: 0 ГБ";

            tabPageDealers_IVA.Controls.Add(dataGridViewDealers_IVA);
            tabPageDealers_IVA.Controls.Add(flowLayoutDealersTop_IVA);
            tabPageDealers_IVA.Location = new Point(4, 29);
            tabPageDealers_IVA.Name = "tabPageDealers_IVA";
            tabPageDealers_IVA.Padding = new Padding(6);
            tabPageDealers_IVA.Size = new Size(1172, 601);
            tabPageDealers_IVA.TabIndex = 1;
            tabPageDealers_IVA.Text = "Фирмы-реализаторы";
            tabPageDealers_IVA.UseVisualStyleBackColor = true;

            flowLayoutDealersTop_IVA.AutoSize = true;
            flowLayoutDealersTop_IVA.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutDealersTop_IVA.Controls.Add(labelSearchDealer_IVA);
            flowLayoutDealersTop_IVA.Controls.Add(textBoxSearchDealer_IVA);
            flowLayoutDealersTop_IVA.Controls.Add(labelSortDealerField_IVA);
            flowLayoutDealersTop_IVA.Controls.Add(comboBoxSortDealerField_IVA);
            flowLayoutDealersTop_IVA.Controls.Add(comboBoxSortDealerDirection_IVA);
            flowLayoutDealersTop_IVA.Controls.Add(buttonResetDealerFilter_IVA);
            flowLayoutDealersTop_IVA.Controls.Add(buttonAddDealer_IVA);
            flowLayoutDealersTop_IVA.Controls.Add(buttonEditDealer_IVA);
            flowLayoutDealersTop_IVA.Controls.Add(buttonDeleteDealer_IVA);
            flowLayoutDealersTop_IVA.Dock = DockStyle.Top;
            flowLayoutDealersTop_IVA.Location = new Point(6, 6);
            flowLayoutDealersTop_IVA.Name = "flowLayoutDealersTop_IVA";
            flowLayoutDealersTop_IVA.Padding = new Padding(2, 4, 2, 6);
            flowLayoutDealersTop_IVA.Size = new Size(1160, 44);
            flowLayoutDealersTop_IVA.TabIndex = 0;

            labelSearchDealer_IVA.AutoSize = true;
            labelSearchDealer_IVA.Margin = new Padding(3, 8, 2, 3);
            labelSearchDealer_IVA.Name = "labelSearchDealer_IVA";
            labelSearchDealer_IVA.Text = "Поиск:";

            textBoxSearchDealer_IVA.Margin = new Padding(2, 4, 8, 3);
            textBoxSearchDealer_IVA.Name = "textBoxSearchDealer_IVA";
            textBoxSearchDealer_IVA.Size = new Size(190, 27);
            textBoxSearchDealer_IVA.TabIndex = 0;

            labelSortDealerField_IVA.AutoSize = true;
            labelSortDealerField_IVA.Margin = new Padding(3, 8, 2, 3);
            labelSortDealerField_IVA.Name = "labelSortDealerField_IVA";
            labelSortDealerField_IVA.Text = "Сортировка:";

            comboBoxSortDealerField_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortDealerField_IVA.FormattingEnabled = true;
            comboBoxSortDealerField_IVA.Margin = new Padding(2, 4, 4, 3);
            comboBoxSortDealerField_IVA.Name = "comboBoxSortDealerField_IVA";
            comboBoxSortDealerField_IVA.Size = new Size(150, 28);
            comboBoxSortDealerField_IVA.TabIndex = 1;

            comboBoxSortDealerDirection_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortDealerDirection_IVA.FormattingEnabled = true;
            comboBoxSortDealerDirection_IVA.Margin = new Padding(2, 4, 8, 3);
            comboBoxSortDealerDirection_IVA.Name = "comboBoxSortDealerDirection_IVA";
            comboBoxSortDealerDirection_IVA.Size = new Size(135, 28);
            comboBoxSortDealerDirection_IVA.TabIndex = 2;

            buttonResetDealerFilter_IVA.Margin = new Padding(2, 3, 10, 3);
            buttonResetDealerFilter_IVA.Name = "buttonResetDealerFilter_IVA";
            buttonResetDealerFilter_IVA.Size = new Size(88, 29);
            buttonResetDealerFilter_IVA.TabIndex = 3;
            buttonResetDealerFilter_IVA.Text = "Сбросить";
            buttonResetDealerFilter_IVA.UseVisualStyleBackColor = true;

            buttonAddDealer_IVA.Margin = new Padding(2, 3, 4, 3);
            buttonAddDealer_IVA.Name = "buttonAddDealer_IVA";
            buttonAddDealer_IVA.Size = new Size(88, 29);
            buttonAddDealer_IVA.TabIndex = 4;
            buttonAddDealer_IVA.Text = "Добавить";
            buttonAddDealer_IVA.UseVisualStyleBackColor = true;

            buttonEditDealer_IVA.Margin = new Padding(2, 3, 4, 3);
            buttonEditDealer_IVA.Name = "buttonEditDealer_IVA";
            buttonEditDealer_IVA.Size = new Size(88, 29);
            buttonEditDealer_IVA.TabIndex = 5;
            buttonEditDealer_IVA.Text = "Изменить";
            buttonEditDealer_IVA.UseVisualStyleBackColor = true;

            buttonDeleteDealer_IVA.Margin = new Padding(2, 3, 2, 3);
            buttonDeleteDealer_IVA.Name = "buttonDeleteDealer_IVA";
            buttonDeleteDealer_IVA.Size = new Size(84, 29);
            buttonDeleteDealer_IVA.TabIndex = 6;
            buttonDeleteDealer_IVA.Text = "Удалить";
            buttonDeleteDealer_IVA.UseVisualStyleBackColor = true;

            dataGridViewDealers_IVA.AllowUserToAddRows = false;
            dataGridViewDealers_IVA.AllowUserToDeleteRows = false;
            dataGridViewDealers_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDealers_IVA.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewDealers_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDealers_IVA.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewDealers_IVA.Columns.AddRange(new DataGridViewColumn[]
            {
                columnDealerName_IVA,
                columnDealerAddress_IVA,
                columnDealerPhone_IVA,
                columnDealerNote_IVA
            });
            dataGridViewDealers_IVA.Dock = DockStyle.Fill;
            dataGridViewDealers_IVA.Location = new Point(6, 50);
            dataGridViewDealers_IVA.MultiSelect = false;
            dataGridViewDealers_IVA.Name = "dataGridViewDealers_IVA";
            dataGridViewDealers_IVA.ReadOnly = true;
            dataGridViewDealers_IVA.RowHeadersVisible = false;
            dataGridViewDealers_IVA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDealers_IVA.Size = new Size(1160, 545);
            dataGridViewDealers_IVA.TabIndex = 1;

            columnDealerName_IVA.FillWeight = 85F;
            columnDealerName_IVA.HeaderText = "Наименование";
            columnDealerName_IVA.Name = "columnDealerName_IVA";

            columnDealerAddress_IVA.FillWeight = 120F;
            columnDealerAddress_IVA.HeaderText = "Адрес";
            columnDealerAddress_IVA.Name = "columnDealerAddress_IVA";

            columnDealerPhone_IVA.FillWeight = 80F;
            columnDealerPhone_IVA.HeaderText = "Телефон";
            columnDealerPhone_IVA.Name = "columnDealerPhone_IVA";

            columnDealerNote_IVA.FillWeight = 135F;
            columnDealerNote_IVA.HeaderText = "Примечание";
            columnDealerNote_IVA.Name = "columnDealerNote_IVA";

            tabPageCharts_IVA.Controls.Add(chartStatistics_IVA);
            tabPageCharts_IVA.Controls.Add(flowLayoutChartsTop_IVA);
            tabPageCharts_IVA.Location = new Point(4, 29);
            tabPageCharts_IVA.Name = "tabPageCharts_IVA";
            tabPageCharts_IVA.Padding = new Padding(6);
            tabPageCharts_IVA.Size = new Size(1172, 601);
            tabPageCharts_IVA.TabIndex = 2;
            tabPageCharts_IVA.Text = "График";
            tabPageCharts_IVA.UseVisualStyleBackColor = true;

            flowLayoutChartsTop_IVA.AutoSize = true;
            flowLayoutChartsTop_IVA.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutChartsTop_IVA.Controls.Add(labelChartMetric_IVA);
            flowLayoutChartsTop_IVA.Controls.Add(comboBoxChartMetric_IVA);
            flowLayoutChartsTop_IVA.Controls.Add(buttonBuildChart_IVA);
            flowLayoutChartsTop_IVA.Dock = DockStyle.Top;
            flowLayoutChartsTop_IVA.Location = new Point(6, 6);
            flowLayoutChartsTop_IVA.Name = "flowLayoutChartsTop_IVA";
            flowLayoutChartsTop_IVA.Padding = new Padding(2, 4, 2, 6);
            flowLayoutChartsTop_IVA.Size = new Size(1160, 44);
            flowLayoutChartsTop_IVA.TabIndex = 0;

            labelChartMetric_IVA.AutoSize = true;
            labelChartMetric_IVA.Margin = new Padding(3, 8, 4, 3);
            labelChartMetric_IVA.Name = "labelChartMetric_IVA";
            labelChartMetric_IVA.Text = "Показатель диаграммы:";

            comboBoxChartMetric_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxChartMetric_IVA.FormattingEnabled = true;
            comboBoxChartMetric_IVA.Margin = new Padding(2, 4, 8, 3);
            comboBoxChartMetric_IVA.Name = "comboBoxChartMetric_IVA";
            comboBoxChartMetric_IVA.Size = new Size(310, 28);
            comboBoxChartMetric_IVA.TabIndex = 0;

            buttonBuildChart_IVA.Margin = new Padding(2, 3, 2, 3);
            buttonBuildChart_IVA.Name = "buttonBuildChart_IVA";
            buttonBuildChart_IVA.Size = new Size(145, 29);
            buttonBuildChart_IVA.TabIndex = 1;
            buttonBuildChart_IVA.Text = "Построить график";
            buttonBuildChart_IVA.UseVisualStyleBackColor = true;

            chartAreaMain_IVA.Name = "ChartAreaMain_IVA";
            chartStatistics_IVA.ChartAreas.Add(chartAreaMain_IVA);
            chartStatistics_IVA.Dock = DockStyle.Fill;
            legendMain_IVA.Name = "LegendMain_IVA";
            chartStatistics_IVA.Legends.Add(legendMain_IVA);
            chartStatistics_IVA.Location = new Point(6, 50);
            chartStatistics_IVA.Name = "chartStatistics_IVA";
            seriesMain_IVA.ChartArea = "ChartAreaMain_IVA";
            seriesMain_IVA.Legend = "LegendMain_IVA";
            seriesMain_IVA.Name = "SeriesMain_IVA";
            chartStatistics_IVA.Series.Add(seriesMain_IVA);
            chartStatistics_IVA.Size = new Size(1160, 545);
            chartStatistics_IVA.TabIndex = 1;

            openFileDialogCsv_IVA.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogCsv_IVA.Title = "Открыть CSV-файл";

            saveFileDialogCsv_IVA.DefaultExt = "csv";
            saveFileDialogCsv_IVA.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogCsv_IVA.OverwritePrompt = true;
            saveFileDialogCsv_IVA.Title = "Сохранить CSV-файл";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 720);
            Controls.Add(tabControlMain_IVA);
            Controls.Add(statusStripMain_IVA);
            Controls.Add(toolStripMain_IVA);
            Controls.Add(menuStripMain_IVA);
            MainMenuStrip = menuStripMain_IVA;
            MinimumSize = new Size(980, 620);
            Name = "FormMain_IVA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учёт персональных ЭВМ | Вариант 12 | Изингер В. А. | РППб-26-1";
            menuStripMain_IVA.ResumeLayout(false);
            menuStripMain_IVA.PerformLayout();
            toolStripMain_IVA.ResumeLayout(false);
            toolStripMain_IVA.PerformLayout();
            statusStripMain_IVA.ResumeLayout(false);
            statusStripMain_IVA.PerformLayout();
            tabControlMain_IVA.ResumeLayout(false);
            tabPageComputers_IVA.ResumeLayout(false);
            tabPageComputers_IVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_IVA).EndInit();
            flowLayoutComputersTop_IVA.ResumeLayout(false);
            flowLayoutComputersTop_IVA.PerformLayout();
            groupBoxStatistics_IVA.ResumeLayout(false);
            tableLayoutStatistics_IVA.ResumeLayout(false);
            tableLayoutStatistics_IVA.PerformLayout();
            tabPageDealers_IVA.ResumeLayout(false);
            tabPageDealers_IVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDealers_IVA).EndInit();
            flowLayoutDealersTop_IVA.ResumeLayout(false);
            flowLayoutDealersTop_IVA.PerformLayout();
            tabPageCharts_IVA.ResumeLayout(false);
            tabPageCharts_IVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartStatistics_IVA).EndInit();
            flowLayoutChartsTop_IVA.ResumeLayout(false);
            flowLayoutChartsTop_IVA.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStripMain_IVA;
        private ToolStripMenuItem toolStripMenuItemFile_IVA;
        private ToolStripMenuItem toolStripMenuItemOpenComputers_IVA;
        private ToolStripMenuItem toolStripMenuItemOpenDealers_IVA;
        private ToolStripSeparator toolStripSeparatorFileFirst_IVA;
        private ToolStripMenuItem toolStripMenuItemSaveComputers_IVA;
        private ToolStripMenuItem toolStripMenuItemSaveDealers_IVA;
        private ToolStripMenuItem toolStripMenuItemSaveAll_IVA;
        private ToolStripSeparator toolStripSeparatorFileSecond_IVA;
        private ToolStripMenuItem toolStripMenuItemExit_IVA;
        private ToolStripMenuItem toolStripMenuItemRecords_IVA;
        private ToolStripMenuItem toolStripMenuItemAddRecord_IVA;
        private ToolStripMenuItem toolStripMenuItemEditRecord_IVA;
        private ToolStripMenuItem toolStripMenuItemDeleteRecord_IVA;
        private ToolStripMenuItem toolStripMenuItemData_IVA;
        private ToolStripMenuItem toolStripMenuItemRefreshStats_IVA;
        private ToolStripMenuItem toolStripMenuItemBuildChart_IVA;
        private ToolStripMenuItem toolStripMenuItemResetFilters_IVA;
        private ToolStripMenuItem toolStripMenuItemHelp_IVA;
        private ToolStripMenuItem toolStripMenuItemGuide_IVA;
        private ToolStripMenuItem toolStripMenuItemAbout_IVA;

        private ToolStrip toolStripMain_IVA;
        private ToolStripButton toolStripButtonOpen_IVA;
        private ToolStripButton toolStripButtonSave_IVA;
        private ToolStripSeparator toolStripSeparatorBarFirst_IVA;
        private ToolStripButton toolStripButtonAdd_IVA;
        private ToolStripButton toolStripButtonEdit_IVA;
        private ToolStripButton toolStripButtonDelete_IVA;
        private ToolStripSeparator toolStripSeparatorBarSecond_IVA;
        private ToolStripButton toolStripButtonChart_IVA;
        private ToolStripSeparator toolStripSeparatorBarThird_IVA;
        private ToolStripButton toolStripButtonGuide_IVA;
        private ToolStripButton toolStripButtonAbout_IVA;

        private StatusStrip statusStripMain_IVA;
        private ToolStripStatusLabel toolStripStatusLabelFile_IVA;
        private ToolStripStatusLabel toolStripStatusLabelCount_IVA;
        private ToolStripStatusLabel toolStripStatusLabelMessage_IVA;

        private TabControl tabControlMain_IVA;
        private TabPage tabPageComputers_IVA;
        private DataGridView dataGridViewComputers_IVA;
        private DataGridViewTextBoxColumn columnManufacturer_IVA;
        private DataGridViewTextBoxColumn columnProcessor_IVA;
        private DataGridViewTextBoxColumn columnFrequency_IVA;
        private DataGridViewTextBoxColumn columnRam_IVA;
        private DataGridViewTextBoxColumn columnDisk_IVA;
        private DataGridViewTextBoxColumn columnReleaseDate_IVA;
        private DataGridViewTextBoxColumn columnPrice_IVA;
        private DataGridViewTextBoxColumn columnDealer_IVA;

        private FlowLayoutPanel flowLayoutComputersTop_IVA;
        private Label labelSearchComputer_IVA;
        private TextBox textBoxSearchComputer_IVA;
        private Label labelFilterManufacturer_IVA;
        private ComboBox comboBoxFilterManufacturer_IVA;
        private Label labelSortComputerField_IVA;
        private ComboBox comboBoxSortComputerField_IVA;
        private ComboBox comboBoxSortComputerDirection_IVA;
        private Button buttonResetComputerFilter_IVA;
        private Button buttonAddComputer_IVA;
        private Button buttonEditComputer_IVA;
        private Button buttonDeleteComputer_IVA;

        private GroupBox groupBoxStatistics_IVA;
        private TableLayoutPanel tableLayoutStatistics_IVA;
        private Label labelStatCount_IVA;
        private Label labelStatPriceSum_IVA;
        private Label labelStatPriceAvg_IVA;
        private Label labelStatPriceMin_IVA;
        private Label labelStatPriceMax_IVA;
        private Label labelStatRamTitle_IVA;
        private Label labelStatRamSum_IVA;
        private Label labelStatRamAvg_IVA;
        private Label labelStatRamMin_IVA;
        private Label labelStatRamMax_IVA;

        private TabPage tabPageDealers_IVA;
        private DataGridView dataGridViewDealers_IVA;
        private DataGridViewTextBoxColumn columnDealerName_IVA;
        private DataGridViewTextBoxColumn columnDealerAddress_IVA;
        private DataGridViewTextBoxColumn columnDealerPhone_IVA;
        private DataGridViewTextBoxColumn columnDealerNote_IVA;

        private FlowLayoutPanel flowLayoutDealersTop_IVA;
        private Label labelSearchDealer_IVA;
        private TextBox textBoxSearchDealer_IVA;
        private Label labelSortDealerField_IVA;
        private ComboBox comboBoxSortDealerField_IVA;
        private ComboBox comboBoxSortDealerDirection_IVA;
        private Button buttonResetDealerFilter_IVA;
        private Button buttonAddDealer_IVA;
        private Button buttonEditDealer_IVA;
        private Button buttonDeleteDealer_IVA;

        private TabPage tabPageCharts_IVA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatistics_IVA;
        private FlowLayoutPanel flowLayoutChartsTop_IVA;
        private Label labelChartMetric_IVA;
        private ComboBox comboBoxChartMetric_IVA;
        private Button buttonBuildChart_IVA;

        private ToolTip toolTipMain_IVA;
        private OpenFileDialog openFileDialogCsv_IVA;
        private SaveFileDialog saveFileDialogCsv_IVA;
    }
}
