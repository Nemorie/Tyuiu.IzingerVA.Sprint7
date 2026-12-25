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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartAreaTop_IVA = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series seriesTop_IVA = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartAreaBottom_IVA = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series seriesBottom_IVA = new System.Windows.Forms.DataVisualization.Charting.Series();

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
            toolStripButtonRefreshCharts_IVA = new ToolStripButton();
            toolStripButtonAbout_IVA = new ToolStripButton();
            toolStripButtonGuide_IVA = new ToolStripButton();

            splitContainerMain_IVA = new SplitContainer();
            splitContainerLeft_IVA = new SplitContainer();
            tabControlTables_IVA = new TabControl();

            tabPageComputers_IVA = new TabPage();
            panelComputersControls_IVA = new Panel();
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
            dataGridViewComputers_IVA = new DataGridView();
            columnManufacturer_IVA = new DataGridViewTextBoxColumn();
            columnProcessor_IVA = new DataGridViewTextBoxColumn();
            columnFrequency_IVA = new DataGridViewTextBoxColumn();
            columnRam_IVA = new DataGridViewTextBoxColumn();
            columnDisk_IVA = new DataGridViewTextBoxColumn();
            columnReleaseDate_IVA = new DataGridViewTextBoxColumn();
            columnPrice_IVA = new DataGridViewTextBoxColumn();
            columnDealer_IVA = new DataGridViewTextBoxColumn();

            tabPageDealers_IVA = new TabPage();
            panelDealersControls_IVA = new Panel();
            labelSearchDealer_IVA = new Label();
            textBoxSearchDealer_IVA = new TextBox();
            labelSortDealerField_IVA = new Label();
            comboBoxSortDealerField_IVA = new ComboBox();
            comboBoxSortDealerDirection_IVA = new ComboBox();
            buttonResetDealerFilter_IVA = new Button();
            buttonAddDealer_IVA = new Button();
            buttonEditDealer_IVA = new Button();
            buttonDeleteDealer_IVA = new Button();
            dataGridViewDealers_IVA = new DataGridView();
            columnDealerName_IVA = new DataGridViewTextBoxColumn();
            columnDealerAddress_IVA = new DataGridViewTextBoxColumn();
            columnDealerPhone_IVA = new DataGridViewTextBoxColumn();
            columnDealerNote_IVA = new DataGridViewTextBoxColumn();

            panelStats_IVA = new Panel();
            labelStatsHeader_IVA = new Label();
            labelStatCount_IVA = new Label();
            labelStatPriceMin_IVA = new Label();
            labelStatPriceMax_IVA = new Label();
            labelStatPriceAvg_IVA = new Label();
            labelStatPriceSum_IVA = new Label();
            labelStatRamMin_IVA = new Label();
            labelStatRamMax_IVA = new Label();
            labelStatRamAvg_IVA = new Label();
            labelStatRamSum_IVA = new Label();

            labelChartsHeader_IVA = new Label();
            splitContainerCharts_IVA = new SplitContainer();
            panelChartTopHeader_IVA = new Panel();
            comboBoxChartTopMetric_IVA = new ComboBox();
            chartTop_IVA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelChartBottomHeader_IVA = new Panel();
            comboBoxChartBottomMetric_IVA = new ComboBox();
            chartBottom_IVA = new System.Windows.Forms.DataVisualization.Charting.Chart();

            toolTipMain_IVA = new ToolTip(components);
            openFileDialogCsv_IVA = new OpenFileDialog();
            saveFileDialogCsv_IVA = new SaveFileDialog();

            menuStripMain_IVA.SuspendLayout();
            toolStripMain_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_IVA).BeginInit();
            splitContainerMain_IVA.Panel1.SuspendLayout();
            splitContainerMain_IVA.Panel2.SuspendLayout();
            splitContainerMain_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerLeft_IVA).BeginInit();
            splitContainerLeft_IVA.Panel1.SuspendLayout();
            splitContainerLeft_IVA.Panel2.SuspendLayout();
            splitContainerLeft_IVA.SuspendLayout();
            tabControlTables_IVA.SuspendLayout();
            tabPageComputers_IVA.SuspendLayout();
            panelComputersControls_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_IVA).BeginInit();
            tabPageDealers_IVA.SuspendLayout();
            panelDealersControls_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDealers_IVA).BeginInit();
            panelStats_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerCharts_IVA).BeginInit();
            splitContainerCharts_IVA.Panel1.SuspendLayout();
            splitContainerCharts_IVA.Panel2.SuspendLayout();
            splitContainerCharts_IVA.SuspendLayout();
            panelChartTopHeader_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTop_IVA).BeginInit();
            panelChartBottomHeader_IVA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartBottom_IVA).BeginInit();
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
            menuStripMain_IVA.Size = new Size(1240, 28);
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
            toolStripMenuItemEditRecord_IVA.Text = "Изменить запись";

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
            toolStripMenuItemBuildChart_IVA.Text = "Обновить графики";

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
            toolStripMain_IVA.Items.AddRange(new ToolStripItem[]
            {
                toolStripButtonOpen_IVA,
                toolStripButtonSave_IVA,
                toolStripSeparatorBarFirst_IVA,
                toolStripButtonAdd_IVA,
                toolStripButtonEdit_IVA,
                toolStripButtonDelete_IVA,
                toolStripSeparatorBarSecond_IVA,
                toolStripButtonRefreshCharts_IVA,
                toolStripButtonAbout_IVA,
                toolStripButtonGuide_IVA
            });
            toolStripMain_IVA.Location = new Point(0, 28);
            toolStripMain_IVA.Name = "toolStripMain_IVA";
            toolStripMain_IVA.Padding = new Padding(6, 4, 6, 4);
            toolStripMain_IVA.Size = new Size(1240, 38);
            toolStripMain_IVA.TabIndex = 1;

            toolStripButtonOpen_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpen_IVA.Name = "toolStripButtonOpen_IVA";
            toolStripButtonOpen_IVA.Size = new Size(110, 28);
            toolStripButtonOpen_IVA.Text = "Открыть файл";
            toolStripButtonOpen_IVA.ToolTipText = "Открыть CSV-файл";

            toolStripButtonSave_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave_IVA.Name = "toolStripButtonSave_IVA";
            toolStripButtonSave_IVA.Size = new Size(88, 28);
            toolStripButtonSave_IVA.Text = "Сохранить";
            toolStripButtonSave_IVA.ToolTipText = "Сохранить CSV-файл";

            toolStripSeparatorBarFirst_IVA.Name = "toolStripSeparatorBarFirst_IVA";

            toolStripButtonAdd_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAdd_IVA.Name = "toolStripButtonAdd_IVA";
            toolStripButtonAdd_IVA.Size = new Size(80, 28);
            toolStripButtonAdd_IVA.Text = "Добавить";
            toolStripButtonAdd_IVA.ToolTipText = "Добавить запись";

            toolStripButtonEdit_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEdit_IVA.Name = "toolStripButtonEdit_IVA";
            toolStripButtonEdit_IVA.Size = new Size(80, 28);
            toolStripButtonEdit_IVA.Text = "Изменить";
            toolStripButtonEdit_IVA.ToolTipText = "Изменить запись";

            toolStripButtonDelete_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDelete_IVA.Name = "toolStripButtonDelete_IVA";
            toolStripButtonDelete_IVA.Size = new Size(74, 28);
            toolStripButtonDelete_IVA.Text = "Удалить";
            toolStripButtonDelete_IVA.ToolTipText = "Удалить запись";

            toolStripSeparatorBarSecond_IVA.Name = "toolStripSeparatorBarSecond_IVA";

            toolStripButtonRefreshCharts_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonRefreshCharts_IVA.Name = "toolStripButtonRefreshCharts_IVA";
            toolStripButtonRefreshCharts_IVA.Size = new Size(140, 28);
            toolStripButtonRefreshCharts_IVA.Text = "Обновить графики";
            toolStripButtonRefreshCharts_IVA.ToolTipText = "Перестроить обе гистограммы";

            toolStripButtonAbout_IVA.Alignment = ToolStripItemAlignment.Right;
            toolStripButtonAbout_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAbout_IVA.Name = "toolStripButtonAbout_IVA";
            toolStripButtonAbout_IVA.Size = new Size(105, 28);
            toolStripButtonAbout_IVA.Text = "О программе";
            toolStripButtonAbout_IVA.ToolTipText = "Информация о программе";

            toolStripButtonGuide_IVA.Alignment = ToolStripItemAlignment.Right;
            toolStripButtonGuide_IVA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonGuide_IVA.Name = "toolStripButtonGuide_IVA";
            toolStripButtonGuide_IVA.Size = new Size(105, 28);
            toolStripButtonGuide_IVA.Text = "Руководство";
            toolStripButtonGuide_IVA.ToolTipText = "Краткое руководство пользователя";

            splitContainerMain_IVA.BackColor = SystemColors.ControlDark;
            splitContainerMain_IVA.Dock = DockStyle.Fill;
            splitContainerMain_IVA.Location = new Point(0, 66);
            splitContainerMain_IVA.Name = "splitContainerMain_IVA";
            splitContainerMain_IVA.Panel1.BackColor = SystemColors.Control;
            splitContainerMain_IVA.Panel1.Controls.Add(splitContainerLeft_IVA);
            splitContainerMain_IVA.Panel1MinSize = 480;
            splitContainerMain_IVA.Panel2.BackColor = SystemColors.Control;
            splitContainerMain_IVA.Panel2.Controls.Add(splitContainerCharts_IVA);
            splitContainerMain_IVA.Panel2.Controls.Add(labelChartsHeader_IVA);
            splitContainerMain_IVA.Panel2.Padding = new Padding(6);
            splitContainerMain_IVA.Panel2MinSize = 260;
            splitContainerMain_IVA.Size = new Size(1240, 634);
            splitContainerMain_IVA.SplitterDistance = 790;
            splitContainerMain_IVA.SplitterWidth = 6;
            splitContainerMain_IVA.TabIndex = 2;

            splitContainerLeft_IVA.BackColor = SystemColors.ControlDark;
            splitContainerLeft_IVA.Dock = DockStyle.Fill;
            splitContainerLeft_IVA.FixedPanel = FixedPanel.Panel2;
            splitContainerLeft_IVA.Location = new Point(0, 0);
            splitContainerLeft_IVA.Name = "splitContainerLeft_IVA";
            splitContainerLeft_IVA.Orientation = Orientation.Horizontal;
            splitContainerLeft_IVA.Panel1.BackColor = SystemColors.Control;
            splitContainerLeft_IVA.Panel1.Controls.Add(tabControlTables_IVA);
            splitContainerLeft_IVA.Panel1.Padding = new Padding(6, 6, 4, 2);
            splitContainerLeft_IVA.Panel1MinSize = 240;
            splitContainerLeft_IVA.Panel2.BackColor = SystemColors.Control;
            splitContainerLeft_IVA.Panel2.Controls.Add(panelStats_IVA);
            splitContainerLeft_IVA.Panel2.Padding = new Padding(6, 4, 4, 6);
            splitContainerLeft_IVA.Panel2MinSize = 115;
            splitContainerLeft_IVA.Size = new Size(790, 634);
            splitContainerLeft_IVA.SplitterDistance = 476;
            splitContainerLeft_IVA.SplitterWidth = 6;
            splitContainerLeft_IVA.TabIndex = 0;

            tabControlTables_IVA.Controls.Add(tabPageComputers_IVA);
            tabControlTables_IVA.Controls.Add(tabPageDealers_IVA);
            tabControlTables_IVA.Dock = DockStyle.Fill;
            tabControlTables_IVA.Location = new Point(6, 6);
            tabControlTables_IVA.Name = "tabControlTables_IVA";
            tabControlTables_IVA.SelectedIndex = 0;
            tabControlTables_IVA.Size = new Size(780, 468);
            tabControlTables_IVA.TabIndex = 0;

            tabPageComputers_IVA.Controls.Add(dataGridViewComputers_IVA);
            tabPageComputers_IVA.Controls.Add(panelComputersControls_IVA);
            tabPageComputers_IVA.Location = new Point(4, 29);
            tabPageComputers_IVA.Name = "tabPageComputers_IVA";
            tabPageComputers_IVA.Padding = new Padding(4);
            tabPageComputers_IVA.Size = new Size(772, 435);
            tabPageComputers_IVA.TabIndex = 0;
            tabPageComputers_IVA.Text = "Персональные ЭВМ";
            tabPageComputers_IVA.UseVisualStyleBackColor = true;

            panelComputersControls_IVA.Controls.Add(labelSearchComputer_IVA);
            panelComputersControls_IVA.Controls.Add(textBoxSearchComputer_IVA);
            panelComputersControls_IVA.Controls.Add(labelFilterManufacturer_IVA);
            panelComputersControls_IVA.Controls.Add(comboBoxFilterManufacturer_IVA);
            panelComputersControls_IVA.Controls.Add(buttonResetComputerFilter_IVA);
            panelComputersControls_IVA.Controls.Add(labelSortComputerField_IVA);
            panelComputersControls_IVA.Controls.Add(comboBoxSortComputerField_IVA);
            panelComputersControls_IVA.Controls.Add(comboBoxSortComputerDirection_IVA);
            panelComputersControls_IVA.Controls.Add(buttonAddComputer_IVA);
            panelComputersControls_IVA.Controls.Add(buttonEditComputer_IVA);
            panelComputersControls_IVA.Controls.Add(buttonDeleteComputer_IVA);
            panelComputersControls_IVA.Dock = DockStyle.Top;
            panelComputersControls_IVA.Location = new Point(4, 4);
            panelComputersControls_IVA.Name = "panelComputersControls_IVA";
            panelComputersControls_IVA.Size = new Size(764, 72);
            panelComputersControls_IVA.TabIndex = 0;

            labelSearchComputer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelSearchComputer_IVA.AutoSize = true;
            labelSearchComputer_IVA.Location = new Point(4, 10);
            labelSearchComputer_IVA.Name = "labelSearchComputer_IVA";
            labelSearchComputer_IVA.Text = "Поиск:";

            textBoxSearchComputer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearchComputer_IVA.Location = new Point(62, 6);
            textBoxSearchComputer_IVA.Name = "textBoxSearchComputer_IVA";
            textBoxSearchComputer_IVA.Size = new Size(340, 27);
            textBoxSearchComputer_IVA.TabIndex = 0;

            labelFilterManufacturer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelFilterManufacturer_IVA.AutoSize = true;
            labelFilterManufacturer_IVA.Location = new Point(414, 10);
            labelFilterManufacturer_IVA.Name = "labelFilterManufacturer_IVA";
            labelFilterManufacturer_IVA.Text = "Фильтр:";

            comboBoxFilterManufacturer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBoxFilterManufacturer_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterManufacturer_IVA.FormattingEnabled = true;
            comboBoxFilterManufacturer_IVA.Location = new Point(478, 6);
            comboBoxFilterManufacturer_IVA.Name = "comboBoxFilterManufacturer_IVA";
            comboBoxFilterManufacturer_IVA.Size = new Size(190, 28);
            comboBoxFilterManufacturer_IVA.TabIndex = 1;

            buttonResetComputerFilter_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonResetComputerFilter_IVA.Location = new Point(676, 5);
            buttonResetComputerFilter_IVA.Name = "buttonResetComputerFilter_IVA";
            buttonResetComputerFilter_IVA.Size = new Size(82, 29);
            buttonResetComputerFilter_IVA.TabIndex = 2;
            buttonResetComputerFilter_IVA.Text = "Сброс";
            buttonResetComputerFilter_IVA.UseVisualStyleBackColor = true;

            labelSortComputerField_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelSortComputerField_IVA.AutoSize = true;
            labelSortComputerField_IVA.Location = new Point(4, 43);
            labelSortComputerField_IVA.Name = "labelSortComputerField_IVA";
            labelSortComputerField_IVA.Text = "Сорт.:";

            comboBoxSortComputerField_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            comboBoxSortComputerField_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortComputerField_IVA.FormattingEnabled = true;
            comboBoxSortComputerField_IVA.Location = new Point(62, 39);
            comboBoxSortComputerField_IVA.Name = "comboBoxSortComputerField_IVA";
            comboBoxSortComputerField_IVA.Size = new Size(175, 28);
            comboBoxSortComputerField_IVA.TabIndex = 3;

            comboBoxSortComputerDirection_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            comboBoxSortComputerDirection_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortComputerDirection_IVA.FormattingEnabled = true;
            comboBoxSortComputerDirection_IVA.Location = new Point(243, 39);
            comboBoxSortComputerDirection_IVA.Name = "comboBoxSortComputerDirection_IVA";
            comboBoxSortComputerDirection_IVA.Size = new Size(145, 28);
            comboBoxSortComputerDirection_IVA.TabIndex = 4;

            buttonAddComputer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAddComputer_IVA.Location = new Point(494, 38);
            buttonAddComputer_IVA.Name = "buttonAddComputer_IVA";
            buttonAddComputer_IVA.Size = new Size(86, 29);
            buttonAddComputer_IVA.TabIndex = 5;
            buttonAddComputer_IVA.Text = "Добавить";
            buttonAddComputer_IVA.UseVisualStyleBackColor = true;

            buttonEditComputer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonEditComputer_IVA.Location = new Point(586, 38);
            buttonEditComputer_IVA.Name = "buttonEditComputer_IVA";
            buttonEditComputer_IVA.Size = new Size(86, 29);
            buttonEditComputer_IVA.TabIndex = 6;
            buttonEditComputer_IVA.Text = "Изменить";
            buttonEditComputer_IVA.UseVisualStyleBackColor = true;

            buttonDeleteComputer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDeleteComputer_IVA.Location = new Point(678, 38);
            buttonDeleteComputer_IVA.Name = "buttonDeleteComputer_IVA";
            buttonDeleteComputer_IVA.Size = new Size(80, 29);
            buttonDeleteComputer_IVA.TabIndex = 7;
            buttonDeleteComputer_IVA.Text = "Удалить";
            buttonDeleteComputer_IVA.UseVisualStyleBackColor = true;

            dataGridViewComputers_IVA.AllowUserToAddRows = false;
            dataGridViewComputers_IVA.AllowUserToDeleteRows = false;
            dataGridViewComputers_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewComputers_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewComputers_IVA.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewComputers_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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
            dataGridViewComputers_IVA.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewComputers_IVA.Location = new Point(4, 78);
            dataGridViewComputers_IVA.MultiSelect = false;
            dataGridViewComputers_IVA.Name = "dataGridViewComputers_IVA";
            dataGridViewComputers_IVA.ReadOnly = true;
            dataGridViewComputers_IVA.RowHeadersVisible = false;
            dataGridViewComputers_IVA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewComputers_IVA.Size = new Size(764, 353);
            dataGridViewComputers_IVA.TabIndex = 1;

            columnManufacturer_IVA.FillWeight = 85F;
            columnManufacturer_IVA.HeaderText = "Фирма";
            columnManufacturer_IVA.Name = "columnManufacturer_IVA";

            columnProcessor_IVA.FillWeight = 125F;
            columnProcessor_IVA.HeaderText = "Процессор";
            columnProcessor_IVA.Name = "columnProcessor_IVA";

            columnFrequency_IVA.FillWeight = 115F;
            columnFrequency_IVA.HeaderText = "Частота (ГГц)";
            columnFrequency_IVA.Name = "columnFrequency_IVA";

            columnRam_IVA.FillWeight = 65F;
            columnRam_IVA.HeaderText = "ОЗУ";
            columnRam_IVA.Name = "columnRam_IVA";

            columnDisk_IVA.FillWeight = 70F;
            columnDisk_IVA.HeaderText = "Диск";
            columnDisk_IVA.Name = "columnDisk_IVA";

            columnReleaseDate_IVA.FillWeight = 85F;
            columnReleaseDate_IVA.HeaderText = "Дата";
            columnReleaseDate_IVA.Name = "columnReleaseDate_IVA";

            columnPrice_IVA.FillWeight = 90F;
            columnPrice_IVA.HeaderText = "Цена (руб.)";
            columnPrice_IVA.Name = "columnPrice_IVA";

            columnDealer_IVA.FillWeight = 95F;
            columnDealer_IVA.HeaderText = "Реализатор";
            columnDealer_IVA.Name = "columnDealer_IVA";

            tabPageDealers_IVA.Controls.Add(dataGridViewDealers_IVA);
            tabPageDealers_IVA.Controls.Add(panelDealersControls_IVA);
            tabPageDealers_IVA.Location = new Point(4, 29);
            tabPageDealers_IVA.Name = "tabPageDealers_IVA";
            tabPageDealers_IVA.Padding = new Padding(4);
            tabPageDealers_IVA.Size = new Size(772, 435);
            tabPageDealers_IVA.TabIndex = 1;
            tabPageDealers_IVA.Text = "Фирмы-реализаторы";
            tabPageDealers_IVA.UseVisualStyleBackColor = true;

            panelDealersControls_IVA.Controls.Add(labelSearchDealer_IVA);
            panelDealersControls_IVA.Controls.Add(textBoxSearchDealer_IVA);
            panelDealersControls_IVA.Controls.Add(buttonResetDealerFilter_IVA);
            panelDealersControls_IVA.Controls.Add(labelSortDealerField_IVA);
            panelDealersControls_IVA.Controls.Add(comboBoxSortDealerField_IVA);
            panelDealersControls_IVA.Controls.Add(comboBoxSortDealerDirection_IVA);
            panelDealersControls_IVA.Controls.Add(buttonAddDealer_IVA);
            panelDealersControls_IVA.Controls.Add(buttonEditDealer_IVA);
            panelDealersControls_IVA.Controls.Add(buttonDeleteDealer_IVA);
            panelDealersControls_IVA.Dock = DockStyle.Top;
            panelDealersControls_IVA.Location = new Point(4, 4);
            panelDealersControls_IVA.Name = "panelDealersControls_IVA";
            panelDealersControls_IVA.Size = new Size(764, 72);
            panelDealersControls_IVA.TabIndex = 0;

            labelSearchDealer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelSearchDealer_IVA.AutoSize = true;
            labelSearchDealer_IVA.Location = new Point(4, 10);
            labelSearchDealer_IVA.Name = "labelSearchDealer_IVA";
            labelSearchDealer_IVA.Text = "Поиск:";

            textBoxSearchDealer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearchDealer_IVA.Location = new Point(62, 6);
            textBoxSearchDealer_IVA.Name = "textBoxSearchDealer_IVA";
            textBoxSearchDealer_IVA.Size = new Size(606, 27);
            textBoxSearchDealer_IVA.TabIndex = 0;

            buttonResetDealerFilter_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonResetDealerFilter_IVA.Location = new Point(676, 5);
            buttonResetDealerFilter_IVA.Name = "buttonResetDealerFilter_IVA";
            buttonResetDealerFilter_IVA.Size = new Size(82, 29);
            buttonResetDealerFilter_IVA.TabIndex = 1;
            buttonResetDealerFilter_IVA.Text = "Сброс";
            buttonResetDealerFilter_IVA.UseVisualStyleBackColor = true;

            labelSortDealerField_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelSortDealerField_IVA.AutoSize = true;
            labelSortDealerField_IVA.Location = new Point(4, 43);
            labelSortDealerField_IVA.Name = "labelSortDealerField_IVA";
            labelSortDealerField_IVA.Text = "Сорт.:";

            comboBoxSortDealerField_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            comboBoxSortDealerField_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortDealerField_IVA.FormattingEnabled = true;
            comboBoxSortDealerField_IVA.Location = new Point(62, 39);
            comboBoxSortDealerField_IVA.Name = "comboBoxSortDealerField_IVA";
            comboBoxSortDealerField_IVA.Size = new Size(165, 28);
            comboBoxSortDealerField_IVA.TabIndex = 2;

            comboBoxSortDealerDirection_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            comboBoxSortDealerDirection_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortDealerDirection_IVA.FormattingEnabled = true;
            comboBoxSortDealerDirection_IVA.Location = new Point(233, 39);
            comboBoxSortDealerDirection_IVA.Name = "comboBoxSortDealerDirection_IVA";
            comboBoxSortDealerDirection_IVA.Size = new Size(145, 28);
            comboBoxSortDealerDirection_IVA.TabIndex = 3;

            buttonAddDealer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAddDealer_IVA.Location = new Point(494, 38);
            buttonAddDealer_IVA.Name = "buttonAddDealer_IVA";
            buttonAddDealer_IVA.Size = new Size(86, 29);
            buttonAddDealer_IVA.TabIndex = 4;
            buttonAddDealer_IVA.Text = "Добавить";
            buttonAddDealer_IVA.UseVisualStyleBackColor = true;

            buttonEditDealer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonEditDealer_IVA.Location = new Point(586, 38);
            buttonEditDealer_IVA.Name = "buttonEditDealer_IVA";
            buttonEditDealer_IVA.Size = new Size(86, 29);
            buttonEditDealer_IVA.TabIndex = 5;
            buttonEditDealer_IVA.Text = "Изменить";
            buttonEditDealer_IVA.UseVisualStyleBackColor = true;

            buttonDeleteDealer_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDeleteDealer_IVA.Location = new Point(678, 38);
            buttonDeleteDealer_IVA.Name = "buttonDeleteDealer_IVA";
            buttonDeleteDealer_IVA.Size = new Size(80, 29);
            buttonDeleteDealer_IVA.TabIndex = 6;
            buttonDeleteDealer_IVA.Text = "Удалить";
            buttonDeleteDealer_IVA.UseVisualStyleBackColor = true;

            dataGridViewDealers_IVA.AllowUserToAddRows = false;
            dataGridViewDealers_IVA.AllowUserToDeleteRows = false;
            dataGridViewDealers_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewDealers_IVA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDealers_IVA.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewDealers_IVA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDealers_IVA.Columns.AddRange(new DataGridViewColumn[]
            {
                columnDealerName_IVA,
                columnDealerAddress_IVA,
                columnDealerPhone_IVA,
                columnDealerNote_IVA
            });
            dataGridViewDealers_IVA.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridViewDealers_IVA.Location = new Point(4, 78);
            dataGridViewDealers_IVA.MultiSelect = false;
            dataGridViewDealers_IVA.Name = "dataGridViewDealers_IVA";
            dataGridViewDealers_IVA.ReadOnly = true;
            dataGridViewDealers_IVA.RowHeadersVisible = false;
            dataGridViewDealers_IVA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDealers_IVA.Size = new Size(764, 353);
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

            panelStats_IVA.BackColor = Color.White;
            panelStats_IVA.BorderStyle = BorderStyle.FixedSingle;
            panelStats_IVA.Controls.Add(labelStatsHeader_IVA);
            panelStats_IVA.Controls.Add(labelStatCount_IVA);
            panelStats_IVA.Controls.Add(labelStatPriceMin_IVA);
            panelStats_IVA.Controls.Add(labelStatPriceMax_IVA);
            panelStats_IVA.Controls.Add(labelStatPriceAvg_IVA);
            panelStats_IVA.Controls.Add(labelStatPriceSum_IVA);
            panelStats_IVA.Controls.Add(labelStatRamMin_IVA);
            panelStats_IVA.Controls.Add(labelStatRamMax_IVA);
            panelStats_IVA.Controls.Add(labelStatRamAvg_IVA);
            panelStats_IVA.Controls.Add(labelStatRamSum_IVA);
            panelStats_IVA.Dock = DockStyle.Fill;
            panelStats_IVA.Location = new Point(6, 4);
            panelStats_IVA.Name = "panelStats_IVA";
            panelStats_IVA.Size = new Size(780, 142);
            panelStats_IVA.TabIndex = 0;

            labelStatsHeader_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatsHeader_IVA.AutoSize = true;
            labelStatsHeader_IVA.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold | FontStyle.Italic);
            labelStatsHeader_IVA.Location = new Point(10, 6);
            labelStatsHeader_IVA.Name = "labelStatsHeader_IVA";
            labelStatsHeader_IVA.Text = "Статистика";

            labelStatCount_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatCount_IVA.AutoSize = true;
            labelStatCount_IVA.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelStatCount_IVA.Location = new Point(10, 32);
            labelStatCount_IVA.Name = "labelStatCount_IVA";
            labelStatCount_IVA.Text = "Количество ЭВМ: 0";

            labelStatPriceMin_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatPriceMin_IVA.AutoSize = true;
            labelStatPriceMin_IVA.Font = new Font("Segoe UI", 9.5F);
            labelStatPriceMin_IVA.Location = new Point(10, 58);
            labelStatPriceMin_IVA.Name = "labelStatPriceMin_IVA";
            labelStatPriceMin_IVA.Text = "Минимальная цена: 0 руб.";

            labelStatPriceMax_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatPriceMax_IVA.AutoSize = true;
            labelStatPriceMax_IVA.Font = new Font("Segoe UI", 9.5F);
            labelStatPriceMax_IVA.Location = new Point(10, 80);
            labelStatPriceMax_IVA.Name = "labelStatPriceMax_IVA";
            labelStatPriceMax_IVA.Text = "Максимальная цена: 0 руб.";

            labelStatPriceAvg_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatPriceAvg_IVA.AutoSize = true;
            labelStatPriceAvg_IVA.Font = new Font("Segoe UI", 9.5F);
            labelStatPriceAvg_IVA.Location = new Point(10, 102);
            labelStatPriceAvg_IVA.Name = "labelStatPriceAvg_IVA";
            labelStatPriceAvg_IVA.Text = "Средняя цена: 0 руб.";

            labelStatPriceSum_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatPriceSum_IVA.AutoSize = true;
            labelStatPriceSum_IVA.Font = new Font("Segoe UI", 9.5F);
            labelStatPriceSum_IVA.Location = new Point(10, 124);
            labelStatPriceSum_IVA.Name = "labelStatPriceSum_IVA";
            labelStatPriceSum_IVA.Text = "Сумма цен: 0 руб.";

            labelStatRamMin_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatRamMin_IVA.AutoSize = true;
            labelStatRamMin_IVA.Font = new Font("Segoe UI", 9.5F);
            labelStatRamMin_IVA.Location = new Point(320, 58);
            labelStatRamMin_IVA.Name = "labelStatRamMin_IVA";
            labelStatRamMin_IVA.Text = "Мин. ОЗУ: 0 ГБ";

            labelStatRamMax_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatRamMax_IVA.AutoSize = true;
            labelStatRamMax_IVA.Font = new Font("Segoe UI", 9.5F);
            labelStatRamMax_IVA.Location = new Point(320, 80);
            labelStatRamMax_IVA.Name = "labelStatRamMax_IVA";
            labelStatRamMax_IVA.Text = "Макс. ОЗУ: 0 ГБ";

            labelStatRamAvg_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatRamAvg_IVA.AutoSize = true;
            labelStatRamAvg_IVA.Font = new Font("Segoe UI", 9.5F);
            labelStatRamAvg_IVA.Location = new Point(320, 102);
            labelStatRamAvg_IVA.Name = "labelStatRamAvg_IVA";
            labelStatRamAvg_IVA.Text = "Среднее ОЗУ: 0 ГБ";

            labelStatRamSum_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            labelStatRamSum_IVA.AutoSize = true;
            labelStatRamSum_IVA.Font = new Font("Segoe UI", 9.5F);
            labelStatRamSum_IVA.Location = new Point(320, 124);
            labelStatRamSum_IVA.Name = "labelStatRamSum_IVA";
            labelStatRamSum_IVA.Text = "Сумма ОЗУ: 0 ГБ";

            labelChartsHeader_IVA.Dock = DockStyle.Top;
            labelChartsHeader_IVA.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold | FontStyle.Italic);
            labelChartsHeader_IVA.Location = new Point(6, 6);
            labelChartsHeader_IVA.Name = "labelChartsHeader_IVA";
            labelChartsHeader_IVA.Size = new Size(432, 26);
            labelChartsHeader_IVA.TabIndex = 0;
            labelChartsHeader_IVA.Text = "Гистограммы";

            splitContainerCharts_IVA.BackColor = SystemColors.ControlDark;
            splitContainerCharts_IVA.Dock = DockStyle.Fill;
            splitContainerCharts_IVA.Location = new Point(6, 32);
            splitContainerCharts_IVA.Name = "splitContainerCharts_IVA";
            splitContainerCharts_IVA.Orientation = Orientation.Horizontal;
            splitContainerCharts_IVA.Panel1.BackColor = SystemColors.Control;
            splitContainerCharts_IVA.Panel1.Controls.Add(chartTop_IVA);
            splitContainerCharts_IVA.Panel1.Controls.Add(panelChartTopHeader_IVA);
            splitContainerCharts_IVA.Panel1MinSize = 140;
            splitContainerCharts_IVA.Panel2.BackColor = SystemColors.Control;
            splitContainerCharts_IVA.Panel2.Controls.Add(chartBottom_IVA);
            splitContainerCharts_IVA.Panel2.Controls.Add(panelChartBottomHeader_IVA);
            splitContainerCharts_IVA.Panel2MinSize = 140;
            splitContainerCharts_IVA.Size = new Size(432, 596);
            splitContainerCharts_IVA.SplitterDistance = 295;
            splitContainerCharts_IVA.SplitterWidth = 6;
            splitContainerCharts_IVA.TabIndex = 1;

            panelChartTopHeader_IVA.Controls.Add(comboBoxChartTopMetric_IVA);
            panelChartTopHeader_IVA.Dock = DockStyle.Top;
            panelChartTopHeader_IVA.Location = new Point(0, 0);
            panelChartTopHeader_IVA.Name = "panelChartTopHeader_IVA";
            panelChartTopHeader_IVA.Size = new Size(432, 32);
            panelChartTopHeader_IVA.TabIndex = 0;

            comboBoxChartTopMetric_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxChartTopMetric_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxChartTopMetric_IVA.FormattingEnabled = true;
            comboBoxChartTopMetric_IVA.Location = new Point(0, 2);
            comboBoxChartTopMetric_IVA.Name = "comboBoxChartTopMetric_IVA";
            comboBoxChartTopMetric_IVA.Size = new Size(432, 28);
            comboBoxChartTopMetric_IVA.TabIndex = 0;

            chartAreaTop_IVA.Name = "ChartAreaTop_IVA";
            chartTop_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartTop_IVA.ChartAreas.Add(chartAreaTop_IVA);
            chartTop_IVA.Location = new Point(0, 34);
            chartTop_IVA.Name = "chartTop_IVA";
            seriesTop_IVA.ChartArea = "ChartAreaTop_IVA";
            seriesTop_IVA.Name = "SeriesTop_IVA";
            chartTop_IVA.Series.Add(seriesTop_IVA);
            chartTop_IVA.Size = new Size(432, 261);
            chartTop_IVA.TabIndex = 1;

            panelChartBottomHeader_IVA.Controls.Add(comboBoxChartBottomMetric_IVA);
            panelChartBottomHeader_IVA.Dock = DockStyle.Top;
            panelChartBottomHeader_IVA.Location = new Point(0, 0);
            panelChartBottomHeader_IVA.Name = "panelChartBottomHeader_IVA";
            panelChartBottomHeader_IVA.Size = new Size(432, 32);
            panelChartBottomHeader_IVA.TabIndex = 0;

            comboBoxChartBottomMetric_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxChartBottomMetric_IVA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxChartBottomMetric_IVA.FormattingEnabled = true;
            comboBoxChartBottomMetric_IVA.Location = new Point(0, 2);
            comboBoxChartBottomMetric_IVA.Name = "comboBoxChartBottomMetric_IVA";
            comboBoxChartBottomMetric_IVA.Size = new Size(432, 28);
            comboBoxChartBottomMetric_IVA.TabIndex = 0;

            chartAreaBottom_IVA.Name = "ChartAreaBottom_IVA";
            chartBottom_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartBottom_IVA.ChartAreas.Add(chartAreaBottom_IVA);
            chartBottom_IVA.Location = new Point(0, 34);
            chartBottom_IVA.Name = "chartBottom_IVA";
            seriesBottom_IVA.ChartArea = "ChartAreaBottom_IVA";
            seriesBottom_IVA.Name = "SeriesBottom_IVA";
            chartBottom_IVA.Series.Add(seriesBottom_IVA);
            chartBottom_IVA.Size = new Size(432, 261);
            chartBottom_IVA.TabIndex = 1;

            openFileDialogCsv_IVA.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogCsv_IVA.Title = "Открыть CSV-файл";

            saveFileDialogCsv_IVA.DefaultExt = "csv";
            saveFileDialogCsv_IVA.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogCsv_IVA.OverwritePrompt = true;
            saveFileDialogCsv_IVA.Title = "Сохранить CSV-файл";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 700);
            Controls.Add(splitContainerMain_IVA);
            Controls.Add(toolStripMain_IVA);
            Controls.Add(menuStripMain_IVA);
            MainMenuStrip = menuStripMain_IVA;
            MinimumSize = new Size(960, 580);
            Name = "FormMain_IVA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учёт персональных ЭВМ | Вариант 12 | Изингер В. А. | РППб-26-1";
            menuStripMain_IVA.ResumeLayout(false);
            menuStripMain_IVA.PerformLayout();
            toolStripMain_IVA.ResumeLayout(false);
            toolStripMain_IVA.PerformLayout();
            splitContainerMain_IVA.Panel1.ResumeLayout(false);
            splitContainerMain_IVA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_IVA).EndInit();
            splitContainerMain_IVA.ResumeLayout(false);
            splitContainerLeft_IVA.Panel1.ResumeLayout(false);
            splitContainerLeft_IVA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerLeft_IVA).EndInit();
            splitContainerLeft_IVA.ResumeLayout(false);
            tabControlTables_IVA.ResumeLayout(false);
            tabPageComputers_IVA.ResumeLayout(false);
            panelComputersControls_IVA.ResumeLayout(false);
            panelComputersControls_IVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewComputers_IVA).EndInit();
            tabPageDealers_IVA.ResumeLayout(false);
            panelDealersControls_IVA.ResumeLayout(false);
            panelDealersControls_IVA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDealers_IVA).EndInit();
            panelStats_IVA.ResumeLayout(false);
            panelStats_IVA.PerformLayout();
            splitContainerCharts_IVA.Panel1.ResumeLayout(false);
            splitContainerCharts_IVA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerCharts_IVA).EndInit();
            splitContainerCharts_IVA.ResumeLayout(false);
            panelChartTopHeader_IVA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartTop_IVA).EndInit();
            panelChartBottomHeader_IVA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartBottom_IVA).EndInit();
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
        private ToolStripButton toolStripButtonRefreshCharts_IVA;
        private ToolStripButton toolStripButtonAbout_IVA;
        private ToolStripButton toolStripButtonGuide_IVA;

        private SplitContainer splitContainerMain_IVA;
        private SplitContainer splitContainerLeft_IVA;
        private TabControl tabControlTables_IVA;

        private TabPage tabPageComputers_IVA;
        private Panel panelComputersControls_IVA;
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
        private DataGridView dataGridViewComputers_IVA;
        private DataGridViewTextBoxColumn columnManufacturer_IVA;
        private DataGridViewTextBoxColumn columnProcessor_IVA;
        private DataGridViewTextBoxColumn columnFrequency_IVA;
        private DataGridViewTextBoxColumn columnRam_IVA;
        private DataGridViewTextBoxColumn columnDisk_IVA;
        private DataGridViewTextBoxColumn columnReleaseDate_IVA;
        private DataGridViewTextBoxColumn columnPrice_IVA;
        private DataGridViewTextBoxColumn columnDealer_IVA;

        private TabPage tabPageDealers_IVA;
        private Panel panelDealersControls_IVA;
        private Label labelSearchDealer_IVA;
        private TextBox textBoxSearchDealer_IVA;
        private Label labelSortDealerField_IVA;
        private ComboBox comboBoxSortDealerField_IVA;
        private ComboBox comboBoxSortDealerDirection_IVA;
        private Button buttonResetDealerFilter_IVA;
        private Button buttonAddDealer_IVA;
        private Button buttonEditDealer_IVA;
        private Button buttonDeleteDealer_IVA;
        private DataGridView dataGridViewDealers_IVA;
        private DataGridViewTextBoxColumn columnDealerName_IVA;
        private DataGridViewTextBoxColumn columnDealerAddress_IVA;
        private DataGridViewTextBoxColumn columnDealerPhone_IVA;
        private DataGridViewTextBoxColumn columnDealerNote_IVA;

        private Panel panelStats_IVA;
        private Label labelStatsHeader_IVA;
        private Label labelStatCount_IVA;
        private Label labelStatPriceMin_IVA;
        private Label labelStatPriceMax_IVA;
        private Label labelStatPriceAvg_IVA;
        private Label labelStatPriceSum_IVA;
        private Label labelStatRamMin_IVA;
        private Label labelStatRamMax_IVA;
        private Label labelStatRamAvg_IVA;
        private Label labelStatRamSum_IVA;

        private Label labelChartsHeader_IVA;
        private SplitContainer splitContainerCharts_IVA;
        private Panel panelChartTopHeader_IVA;
        private ComboBox comboBoxChartTopMetric_IVA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTop_IVA;
        private Panel panelChartBottomHeader_IVA;
        private ComboBox comboBoxChartBottomMetric_IVA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBottom_IVA;

        private ToolTip toolTipMain_IVA;
        private OpenFileDialog openFileDialogCsv_IVA;
        private SaveFileDialog saveFileDialogCsv_IVA;
    }
}
