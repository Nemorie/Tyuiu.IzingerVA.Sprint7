using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.IzingerVA.Sprint7.Project.V12.Lib;

namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    public partial class FormMain_IVA : Form
    {
        private readonly DataService dataService = new DataService();
        private List<ComputerRecord> allComputers = new List<ComputerRecord>();
        private List<ComputerRecord> displayedComputers = new List<ComputerRecord>();
        private List<DealerRecord> allDealers = new List<DealerRecord>();
        private List<DealerRecord> displayedDealers = new List<DealerRecord>();
        private string computersFilePath = "";
        private string dealersFilePath = "";
        private bool isUpdatingControls;

        public FormMain_IVA()
        {
            InitializeComponent();
            SetupControls();
            SetupToolTips();
            SubscribeEvents();
            LoadDefaultData();
        }

        private void SetupControls()
        {
            isUpdatingControls = true;

            comboBoxSortComputerField_IVA.Items.Add("Фирма-изготовитель");
            comboBoxSortComputerField_IVA.Items.Add("Тип процессора");
            comboBoxSortComputerField_IVA.Items.Add("Тактовая частота (ГГц)");
            comboBoxSortComputerField_IVA.Items.Add("ОЗУ (ГБ)");
            comboBoxSortComputerField_IVA.Items.Add("Объем диска (ГБ)");
            comboBoxSortComputerField_IVA.Items.Add("Дата выпуска");
            comboBoxSortComputerField_IVA.Items.Add("Цена (руб.)");
            comboBoxSortComputerField_IVA.Items.Add("Фирма-реализатор");
            comboBoxSortComputerField_IVA.SelectedIndex = 0;

            comboBoxSortComputerDirection_IVA.Items.Add("По возрастанию");
            comboBoxSortComputerDirection_IVA.Items.Add("По убыванию");
            comboBoxSortComputerDirection_IVA.SelectedIndex = 0;

            comboBoxSortDealerField_IVA.Items.Add("Наименование");
            comboBoxSortDealerField_IVA.Items.Add("Адрес");
            comboBoxSortDealerField_IVA.Items.Add("Телефон");
            comboBoxSortDealerField_IVA.SelectedIndex = 0;

            comboBoxSortDealerDirection_IVA.Items.Add("По возрастанию");
            comboBoxSortDealerDirection_IVA.Items.Add("По убыванию");
            comboBoxSortDealerDirection_IVA.SelectedIndex = 0;

            comboBoxChartMetric_IVA.Items.Add("Количество ЭВМ по производителям");
            comboBoxChartMetric_IVA.Items.Add("Количество ЭВМ по фирмам-реализаторам");
            comboBoxChartMetric_IVA.Items.Add("Средняя цена по производителям");
            comboBoxChartMetric_IVA.Items.Add("Средний объем ОЗУ по производителям");
            comboBoxChartMetric_IVA.Items.Add("Сравнение цен всех ЭВМ");
            comboBoxChartMetric_IVA.Items.Add("Сравнение ОЗУ всех ЭВМ");
            comboBoxChartMetric_IVA.SelectedIndex = 0;

            isUpdatingControls = false;
            RefreshManufacturerFilter();
        }

        private void SetupToolTips()
        {
            toolTipMain_IVA.SetToolTip(textBoxSearchComputer_IVA, "Поиск по всем полям таблицы ЭВМ");
            toolTipMain_IVA.SetToolTip(comboBoxFilterManufacturer_IVA, "Фильтр по производителю");
            toolTipMain_IVA.SetToolTip(comboBoxSortComputerField_IVA, "Поле сортировки");
            toolTipMain_IVA.SetToolTip(comboBoxSortComputerDirection_IVA, "Направление сортировки");
            toolTipMain_IVA.SetToolTip(buttonResetComputerFilter_IVA, "Сбросить поиск и фильтры");
            toolTipMain_IVA.SetToolTip(buttonAddComputer_IVA, "Добавить запись ЭВМ");
            toolTipMain_IVA.SetToolTip(buttonEditComputer_IVA, "Изменить выбранную запись");
            toolTipMain_IVA.SetToolTip(buttonDeleteComputer_IVA, "Удалить выбранную запись");
            toolTipMain_IVA.SetToolTip(dataGridViewComputers_IVA, "Двойной клик — редактировать строку");

            toolTipMain_IVA.SetToolTip(textBoxSearchDealer_IVA, "Поиск по фирмам-реализаторам");
            toolTipMain_IVA.SetToolTip(comboBoxSortDealerField_IVA, "Поле сортировки фирм");
            toolTipMain_IVA.SetToolTip(comboBoxSortDealerDirection_IVA, "Направление сортировки фирм");
            toolTipMain_IVA.SetToolTip(buttonResetDealerFilter_IVA, "Сбросить поиск фирм");
            toolTipMain_IVA.SetToolTip(buttonAddDealer_IVA, "Добавить фирму");
            toolTipMain_IVA.SetToolTip(buttonEditDealer_IVA, "Изменить фирму");
            toolTipMain_IVA.SetToolTip(buttonDeleteDealer_IVA, "Удалить фирму");
            toolTipMain_IVA.SetToolTip(dataGridViewDealers_IVA, "Двойной клик — редактировать фирму");

            toolTipMain_IVA.SetToolTip(comboBoxChartMetric_IVA, "Выберите показатель для графика");
            toolTipMain_IVA.SetToolTip(buttonBuildChart_IVA, "Построить график");
        }

        private void SubscribeEvents()
        {
            toolStripMenuItemOpenComputers_IVA.Click += toolStripMenuItemOpenComputers_IVA_Click;
            toolStripMenuItemOpenDealers_IVA.Click += toolStripMenuItemOpenDealers_IVA_Click;
            toolStripMenuItemSaveComputers_IVA.Click += toolStripMenuItemSaveComputers_IVA_Click;
            toolStripMenuItemSaveDealers_IVA.Click += toolStripMenuItemSaveDealers_IVA_Click;
            toolStripMenuItemSaveAll_IVA.Click += toolStripMenuItemSaveAll_IVA_Click;
            toolStripMenuItemExit_IVA.Click += toolStripMenuItemExit_IVA_Click;

            toolStripMenuItemAddRecord_IVA.Click += buttonAddActive_IVA_Click;
            toolStripMenuItemEditRecord_IVA.Click += buttonEditActive_IVA_Click;
            toolStripMenuItemDeleteRecord_IVA.Click += buttonDeleteActive_IVA_Click;

            toolStripMenuItemRefreshStats_IVA.Click += toolStripMenuItemRefreshStats_IVA_Click;
            toolStripMenuItemBuildChart_IVA.Click += buttonOpenChart_IVA_Click;
            toolStripMenuItemResetFilters_IVA.Click += toolStripMenuItemResetFilters_IVA_Click;

            toolStripMenuItemGuide_IVA.Click += buttonOpenGuide_IVA_Click;
            toolStripMenuItemAbout_IVA.Click += buttonOpenAbout_IVA_Click;

            toolStripButtonOpen_IVA.Click += toolStripButtonOpen_IVA_Click;
            toolStripButtonSave_IVA.Click += toolStripButtonSave_IVA_Click;
            toolStripButtonAdd_IVA.Click += buttonAddActive_IVA_Click;
            toolStripButtonEdit_IVA.Click += buttonEditActive_IVA_Click;
            toolStripButtonDelete_IVA.Click += buttonDeleteActive_IVA_Click;
            toolStripButtonChart_IVA.Click += buttonOpenChart_IVA_Click;
            toolStripButtonGuide_IVA.Click += buttonOpenGuide_IVA_Click;
            toolStripButtonAbout_IVA.Click += buttonOpenAbout_IVA_Click;

            textBoxSearchComputer_IVA.TextChanged += ComputersFilterChanged;
            comboBoxFilterManufacturer_IVA.SelectedIndexChanged += ComputersFilterChanged;
            comboBoxSortComputerField_IVA.SelectedIndexChanged += ComputersFilterChanged;
            comboBoxSortComputerDirection_IVA.SelectedIndexChanged += ComputersFilterChanged;
            buttonResetComputerFilter_IVA.Click += buttonResetComputerFilter_IVA_Click;
            buttonAddComputer_IVA.Click += buttonAddComputer_IVA_Click;
            buttonEditComputer_IVA.Click += buttonEditComputer_IVA_Click;
            buttonDeleteComputer_IVA.Click += buttonDeleteComputer_IVA_Click;
            dataGridViewComputers_IVA.CellDoubleClick += dataGridViewComputers_IVA_CellDoubleClick;

            textBoxSearchDealer_IVA.TextChanged += DealersFilterChanged;
            comboBoxSortDealerField_IVA.SelectedIndexChanged += DealersFilterChanged;
            comboBoxSortDealerDirection_IVA.SelectedIndexChanged += DealersFilterChanged;
            buttonResetDealerFilter_IVA.Click += buttonResetDealerFilter_IVA_Click;
            buttonAddDealer_IVA.Click += buttonAddDealer_IVA_Click;
            buttonEditDealer_IVA.Click += buttonEditDealer_IVA_Click;
            buttonDeleteDealer_IVA.Click += buttonDeleteDealer_IVA_Click;
            dataGridViewDealers_IVA.CellDoubleClick += dataGridViewDealers_IVA_CellDoubleClick;

            comboBoxChartMetric_IVA.SelectedIndexChanged += buttonBuildChart_IVA_Click;
            buttonBuildChart_IVA.Click += buttonBuildChart_IVA_Click;
            tabControlMain_IVA.SelectedIndexChanged += tabControlMain_IVA_SelectedIndexChanged;
        }

        private void toolStripMenuItemOpenComputers_IVA_Click(object? sender, EventArgs e)
        {
            OpenComputersFile();
        }

        private void toolStripMenuItemOpenDealers_IVA_Click(object? sender, EventArgs e)
        {
            OpenDealersFile();
        }

        private void toolStripMenuItemSaveComputers_IVA_Click(object? sender, EventArgs e)
        {
            SaveComputersFile();
        }

        private void toolStripMenuItemSaveDealers_IVA_Click(object? sender, EventArgs e)
        {
            SaveDealersFile();
        }

        private void toolStripMenuItemSaveAll_IVA_Click(object? sender, EventArgs e)
        {
            SaveAllFiles();
        }

        private void toolStripMenuItemExit_IVA_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void toolStripMenuItemRefreshStats_IVA_Click(object? sender, EventArgs e)
        {
            UpdateStatistics();
        }

        private void toolStripMenuItemResetFilters_IVA_Click(object? sender, EventArgs e)
        {
            ResetActiveFilters();
        }

        private void toolStripButtonOpen_IVA_Click(object? sender, EventArgs e)
        {
            if (tabControlMain_IVA.SelectedTab == tabPageDealers_IVA)
            {
                OpenDealersFile();
            }
            else
            {
                OpenComputersFile();
            }
        }

        private void toolStripButtonSave_IVA_Click(object? sender, EventArgs e)
        {
            if (tabControlMain_IVA.SelectedTab == tabPageDealers_IVA)
            {
                SaveDealersFile();
            }
            else
            {
                SaveComputersFile();
            }
        }

        private void buttonAddActive_IVA_Click(object? sender, EventArgs e)
        {
            if (tabControlMain_IVA.SelectedTab == tabPageDealers_IVA)
            {
                AddDealer();
            }
            else
            {
                AddComputer();
            }
        }

        private void buttonEditActive_IVA_Click(object? sender, EventArgs e)
        {
            if (tabControlMain_IVA.SelectedTab == tabPageDealers_IVA)
            {
                EditDealer();
            }
            else
            {
                EditComputer();
            }
        }

        private void buttonDeleteActive_IVA_Click(object? sender, EventArgs e)
        {
            if (tabControlMain_IVA.SelectedTab == tabPageDealers_IVA)
            {
                DeleteDealer();
            }
            else
            {
                DeleteComputer();
            }
        }

        private void buttonOpenChart_IVA_Click(object? sender, EventArgs e)
        {
            tabControlMain_IVA.SelectedTab = tabPageCharts_IVA;
            BuildChart();
        }

        private void buttonOpenGuide_IVA_Click(object? sender, EventArgs e)
        {
            FormGuide_IVA guide = new FormGuide_IVA();
            guide.ShowDialog(this);
        }

        private void buttonOpenAbout_IVA_Click(object? sender, EventArgs e)
        {
            FormAbout_IVA about = new FormAbout_IVA();
            about.ShowDialog(this);
        }

        private void ComputersFilterChanged(object? sender, EventArgs e)
        {
            ApplyComputersView();
        }

        private void buttonResetComputerFilter_IVA_Click(object? sender, EventArgs e)
        {
            ResetComputersFilter();
        }

        private void buttonAddComputer_IVA_Click(object? sender, EventArgs e)
        {
            AddComputer();
        }

        private void buttonEditComputer_IVA_Click(object? sender, EventArgs e)
        {
            EditComputer();
        }

        private void buttonDeleteComputer_IVA_Click(object? sender, EventArgs e)
        {
            DeleteComputer();
        }

        private void dataGridViewComputers_IVA_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditComputer();
            }
        }

        private void DealersFilterChanged(object? sender, EventArgs e)
        {
            ApplyDealersView();
        }

        private void buttonResetDealerFilter_IVA_Click(object? sender, EventArgs e)
        {
            ResetDealersFilter();
        }

        private void buttonAddDealer_IVA_Click(object? sender, EventArgs e)
        {
            AddDealer();
        }

        private void buttonEditDealer_IVA_Click(object? sender, EventArgs e)
        {
            EditDealer();
        }

        private void buttonDeleteDealer_IVA_Click(object? sender, EventArgs e)
        {
            DeleteDealer();
        }

        private void dataGridViewDealers_IVA_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditDealer();
            }
        }

        private void buttonBuildChart_IVA_Click(object? sender, EventArgs e)
        {
            BuildChart();
        }

        private void tabControlMain_IVA_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateStatusBar("Готово");
            if (tabControlMain_IVA.SelectedTab == tabPageCharts_IVA)
            {
                BuildChart();
            }
        }

        private void LoadDefaultData()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string defaultComputers = Path.Combine(baseDir, "Data", "computers.csv");
            string defaultDealers = Path.Combine(baseDir, "Data", "dealers.csv");

            try
            {
                if (File.Exists(defaultDealers))
                {
                    dealersFilePath = defaultDealers;
                    allDealers = dataService.LoadDealers(dealersFilePath);
                }

                if (File.Exists(defaultComputers))
                {
                    computersFilePath = defaultComputers;
                    allComputers = dataService.LoadComputers(computersFilePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            RefreshManufacturerFilter();
            ApplyComputersView();
            ApplyDealersView();
            BuildChart();
            UpdateStatusBar("Данные загружены");
        }

        private void RefreshManufacturerFilter()
        {
            string selected = "Все производители";
            if (comboBoxFilterManufacturer_IVA.SelectedItem != null)
            {
                selected = comboBoxFilterManufacturer_IVA.SelectedItem.ToString() ?? "Все производители";
            }

            isUpdatingControls = true;
            comboBoxFilterManufacturer_IVA.Items.Clear();
            comboBoxFilterManufacturer_IVA.Items.Add("Все производители");

            List<string> manufacturers = new List<string>();
            for (int i = 0; i < allComputers.Count; i++)
            {
                string m = allComputers[i].Manufacturer;
                if (string.IsNullOrWhiteSpace(m))
                {
                    continue;
                }

                bool exists = false;
                for (int j = 0; j < manufacturers.Count; j++)
                {
                    if (manufacturers[j].Equals(m, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    manufacturers.Add(m);
                }
            }

            manufacturers.Sort(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < manufacturers.Count; i++)
            {
                comboBoxFilterManufacturer_IVA.Items.Add(manufacturers[i]);
            }

            int index = comboBoxFilterManufacturer_IVA.Items.IndexOf(selected);
            if (index >= 0)
            {
                comboBoxFilterManufacturer_IVA.SelectedIndex = index;
            }
            else
            {
                comboBoxFilterManufacturer_IVA.SelectedIndex = 0;
            }

            isUpdatingControls = false;
        }

        private void ApplyComputersView()
        {
            if (isUpdatingControls)
            {
                return;
            }

            string search = textBoxSearchComputer_IVA.Text;
            string manufacturer = "Все производители";
            if (comboBoxFilterManufacturer_IVA.SelectedItem != null)
            {
                manufacturer = comboBoxFilterManufacturer_IVA.SelectedItem.ToString() ?? "Все производители";
            }

            string sortField = "Фирма-изготовитель";
            if (comboBoxSortComputerField_IVA.SelectedItem != null)
            {
                sortField = comboBoxSortComputerField_IVA.SelectedItem.ToString() ?? "Фирма-изготовитель";
            }

            bool ascending = comboBoxSortComputerDirection_IVA.SelectedIndex == 0;

            List<ComputerRecord> filtered = dataService.FilterComputers(allComputers, search, manufacturer);
            displayedComputers = dataService.SortComputers(filtered, sortField, ascending);

            dataGridViewComputers_IVA.Rows.Clear();
            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");

            for (int i = 0; i < displayedComputers.Count; i++)
            {
                ComputerRecord record = displayedComputers[i];

                string frequencyDisplay = record.ClockFrequencyDisplay;
                if (string.IsNullOrWhiteSpace(frequencyDisplay))
                {
                    frequencyDisplay = record.ClockFrequencyGhz.ToString("0.##", ru);
                }

                string priceDisplay;
                if (record.HasNumericPrice)
                {
                    priceDisplay = record.Price.ToString("N2", ru);
                }
                else if (!string.IsNullOrWhiteSpace(record.PriceDisplay))
                {
                    priceDisplay = record.PriceDisplay;
                }
                else
                {
                    priceDisplay = "-";
                }

                int rowIndex = dataGridViewComputers_IVA.Rows.Add(
                    record.Manufacturer,
                    record.ProcessorType,
                    frequencyDisplay,
                    record.RamGb,
                    record.DiskGb,
                    record.ReleaseDate.ToString("dd.MM.yyyy", ru),
                    priceDisplay,
                    record.DealerName);
                dataGridViewComputers_IVA.Rows[rowIndex].Tag = record;
            }

            UpdateStatistics();
            BuildChart();
            UpdateStatusBar("Список ЭВМ обновлён");
        }

        private void ApplyDealersView()
        {
            if (isUpdatingControls)
            {
                return;
            }

            string search = textBoxSearchDealer_IVA.Text;
            string sortField = "Наименование";
            if (comboBoxSortDealerField_IVA.SelectedItem != null)
            {
                sortField = comboBoxSortDealerField_IVA.SelectedItem.ToString() ?? "Наименование";
            }

            bool ascending = comboBoxSortDealerDirection_IVA.SelectedIndex == 0;

            List<DealerRecord> filtered = dataService.FilterDealers(allDealers, search);
            displayedDealers = dataService.SortDealers(filtered, sortField, ascending);

            dataGridViewDealers_IVA.Rows.Clear();

            for (int i = 0; i < displayedDealers.Count; i++)
            {
                DealerRecord record = displayedDealers[i];
                int rowIndex = dataGridViewDealers_IVA.Rows.Add(
                    record.Name,
                    record.Address,
                    record.Phone,
                    record.Note);
                dataGridViewDealers_IVA.Rows[rowIndex].Tag = record;
            }

            UpdateStatusBar("Список фирм обновлён");
        }

        private void UpdateStatistics()
        {
            List<double> priceList = new List<double>();
            double[] rams = new double[displayedComputers.Count];

            for (int i = 0; i < displayedComputers.Count; i++)
            {
                if (displayedComputers[i].HasNumericPrice)
                {
                    priceList.Add(displayedComputers[i].Price);
                }
                rams[i] = displayedComputers[i].RamGb;
            }

            DataStatistics priceStats = dataService.CalculateStatistics(priceList.ToArray());
            DataStatistics ramStats = dataService.CalculateStatistics(rams);
            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");

            if (priceStats.Count == displayedComputers.Count)
            {
                labelStatCount_IVA.Text = "Количество: " + displayedComputers.Count;
            }
            else
            {
                labelStatCount_IVA.Text = "Количество: " + displayedComputers.Count + " (с ценой: " + priceStats.Count + ")";
            }

            labelStatPriceSum_IVA.Text = "Сумма цен: " + priceStats.Sum.ToString("N0", ru) + " руб.";
            labelStatPriceAvg_IVA.Text = "Средняя цена: " + priceStats.Average.ToString("N0", ru) + " руб.";
            labelStatPriceMin_IVA.Text = "Мин. цена: " + priceStats.Min.ToString("N0", ru) + " руб.";
            labelStatPriceMax_IVA.Text = "Макс. цена: " + priceStats.Max.ToString("N0", ru) + " руб.";

            labelStatRamSum_IVA.Text = "Сумма ОЗУ: " + ramStats.Sum.ToString("0.##", ru) + " ГБ";
            labelStatRamAvg_IVA.Text = "Среднее ОЗУ: " + ramStats.Average.ToString("0.##", ru) + " ГБ";
            labelStatRamMin_IVA.Text = "Мин. ОЗУ: " + ramStats.Min.ToString("0.##", ru) + " ГБ";
            labelStatRamMax_IVA.Text = "Макс. ОЗУ: " + ramStats.Max.ToString("0.##", ru) + " ГБ";
        }

        private void AddChartBar(Series series, ChartArea area, int xPosition, string label, double value, string tooltip, Color color)
        {
            int pointIndex = series.Points.AddXY(xPosition, value);
            DataPoint point = series.Points[pointIndex];
            point.Color = color;
            point.ToolTip = tooltip;
            area.AxisX.CustomLabels.Add(xPosition - 0.5, xPosition + 0.5, label);
        }

        private void BuildChart()
        {
            chartStatistics_IVA.Series.Clear();
            chartStatistics_IVA.Titles.Clear();
            chartStatistics_IVA.Legends[0].Enabled = false;

            ChartArea area = chartStatistics_IVA.ChartAreas[0];
            area.AxisX.CustomLabels.Clear();
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.IsLabelAutoFit = true;
            area.AxisX.LabelStyle.Angle = -25;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            area.AxisX.TitleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.IsStartedFromZero = true;
            area.AxisY.TitleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            area.AxisY.LabelStyle.Format = "0.##";

            string metric = "Количество ЭВМ по производителям";
            if (comboBoxChartMetric_IVA.SelectedItem != null)
            {
                metric = comboBoxChartMetric_IVA.SelectedItem.ToString() ?? metric;
            }

            Title title = new Title(metric);
            title.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            chartStatistics_IVA.Titles.Add(title);

            Color[] colors =
            {
                Color.SteelBlue,
                Color.MediumSeaGreen,
                Color.SandyBrown,
                Color.MediumPurple,
                Color.IndianRed,
                Color.CadetBlue,
                Color.Goldenrod,
                Color.PaleVioletRed
            };

            Series series = new Series("Показатель");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.IsXValueIndexed = false;
            series.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            series.BorderWidth = 0;
            series["PointWidth"] = "0.6";
            series.SmartLabelStyle.Enabled = false;

            int skippedNonNumeric = 0;
            for (int i = 0; i < displayedComputers.Count; i++)
            {
                if (!displayedComputers[i].HasNumericPrice)
                {
                    skippedNonNumeric++;
                }
            }

            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");
            int xPosition = 1;

            if (metric == "Количество ЭВМ по производителям")
            {
                area.AxisX.Title = "Производитель";
                area.AxisY.Title = "Количество (шт.)";
                area.AxisY.LabelStyle.Format = "0";
                area.AxisY.Interval = 1;
                Dictionary<string, int> counts = dataService.GetManufacturerCounts(displayedComputers);
                foreach (KeyValuePair<string, int> pair in counts)
                {
                    Color color = colors[(xPosition - 1) % colors.Length];
                    AddChartBar(series, area, xPosition, pair.Key, pair.Value, pair.Key + ": " + pair.Value + " шт.", color);
                    xPosition++;
                }
            }
            else if (metric == "Количество ЭВМ по фирмам-реализаторам")
            {
                area.AxisX.Title = "Фирма-реализатор";
                area.AxisY.Title = "Количество (шт.)";
                area.AxisY.LabelStyle.Format = "0";
                area.AxisY.Interval = 1;
                Dictionary<string, int> counts = dataService.GetDealerCounts(displayedComputers);
                foreach (KeyValuePair<string, int> pair in counts)
                {
                    Color color = colors[(xPosition - 1) % colors.Length];
                    AddChartBar(series, area, xPosition, pair.Key, pair.Value, pair.Key + ": " + pair.Value + " шт.", color);
                    xPosition++;
                }
            }
            else if (metric == "Средняя цена по производителям")
            {
                area.AxisX.Title = "Производитель";
                area.AxisY.Title = "Средняя цена (руб.)";
                area.AxisY.LabelStyle.Format = "N0";
                area.AxisY.Interval = double.NaN;
                series.LabelFormat = "N0";
                if (skippedNonNumeric > 0)
                {
                    title.Text = metric + " (учтены только числовые цены)";
                }

                Dictionary<string, double> avgPrices = dataService.GetAveragePriceByManufacturer(displayedComputers);
                foreach (KeyValuePair<string, double> pair in avgPrices)
                {
                    Color color = colors[(xPosition - 1) % colors.Length];
                    AddChartBar(series, area, xPosition, pair.Key, pair.Value, pair.Key + ": " + pair.Value.ToString("N0", ru) + " руб.", color);
                    xPosition++;
                }
            }
            else if (metric == "Средний объем ОЗУ по производителям")
            {
                area.AxisX.Title = "Производитель";
                area.AxisY.Title = "Средний объем ОЗУ (ГБ)";
                area.AxisY.LabelStyle.Format = "0.##";
                area.AxisY.Interval = double.NaN;
                series.LabelFormat = "0.##";
                Dictionary<string, double> avgRam = dataService.GetAverageRamByManufacturer(displayedComputers);
                foreach (KeyValuePair<string, double> pair in avgRam)
                {
                    Color color = colors[(xPosition - 1) % colors.Length];
                    AddChartBar(series, area, xPosition, pair.Key, pair.Value, pair.Key + ": " + pair.Value.ToString("0.##", ru) + " ГБ", color);
                    xPosition++;
                }
            }
            else if (metric == "Сравнение ОЗУ всех ЭВМ")
            {
                area.AxisX.Title = "Модель ЭВМ";
                area.AxisY.Title = "Объем ОЗУ (ГБ)";
                area.AxisY.LabelStyle.Format = "0";
                area.AxisY.Interval = double.NaN;
                series.LabelFormat = "0";
                for (int i = 0; i < displayedComputers.Count; i++)
                {
                    ComputerRecord record = displayedComputers[i];
                    string shortLabel = ShortenChartLabel(record.Manufacturer, record.ProcessorType);
                    Color color = colors[(xPosition - 1) % colors.Length];
                    AddChartBar(series, area, xPosition, shortLabel, record.RamGb, record.Manufacturer + " " + record.ProcessorType + ": " + record.RamGb + " ГБ", color);
                    xPosition++;
                }
            }
            else
            {
                area.AxisX.Title = "Модель ЭВМ";
                area.AxisY.Title = "Цена (руб.)";
                area.AxisY.LabelStyle.Format = "N0";
                area.AxisY.Interval = double.NaN;
                series.LabelFormat = "N0";
                if (skippedNonNumeric > 0)
                {
                    title.Text = metric + " (без нечисловых цен: " + skippedNonNumeric + ")";
                }

                for (int i = 0; i < displayedComputers.Count; i++)
                {
                    ComputerRecord record = displayedComputers[i];
                    if (!record.HasNumericPrice)
                    {
                        continue;
                    }

                    string shortLabel = ShortenChartLabel(record.Manufacturer, record.ProcessorType);
                    Color color = colors[(xPosition - 1) % colors.Length];
                    AddChartBar(series, area, xPosition, shortLabel, record.Price, record.Manufacturer + " " + record.ProcessorType + ": " + record.Price.ToString("N0", ru) + " руб.", color);
                    xPosition++;
                }
            }

            chartStatistics_IVA.Series.Add(series);

            if (series.Points.Count == 0)
            {
                title.Text = "Нет числовых данных для построения диаграммы";
                area.AxisX.Minimum = 0;
                area.AxisX.Maximum = 1;
                area.AxisY.Maximum = double.NaN;
                return;
            }

            area.AxisX.Minimum = 0.4;
            area.AxisX.Maximum = series.Points.Count + 0.6;
            area.AxisX.Interval = 1;

            double maxValue = series.Points[0].YValues[0];
            for (int i = 1; i < series.Points.Count; i++)
            {
                if (series.Points[i].YValues[0] > maxValue)
                {
                    maxValue = series.Points[i].YValues[0];
                }
            }

            if (maxValue > 0)
            {
                area.AxisY.Maximum = Math.Ceiling(maxValue * 1.15);
            }
            else
            {
                area.AxisY.Maximum = double.NaN;
            }

            chartStatistics_IVA.Invalidate();
        }

        private string ShortenChartLabel(string manufacturer, string processor)
        {
            string cpu = processor
                .Replace("Intel Core ", "", StringComparison.OrdinalIgnoreCase)
                .Replace("AMD Ryzen ", "R", StringComparison.OrdinalIgnoreCase)
                .Trim();
            return manufacturer + " " + cpu;
        }

        private void UpdateStatusBar(string message)
        {
            if (tabControlMain_IVA.SelectedTab == tabPageDealers_IVA)
            {
                string fileName = "не выбран";
                if (!string.IsNullOrEmpty(dealersFilePath))
                {
                    fileName = Path.GetFileName(dealersFilePath);
                }
                toolStripStatusLabelFile_IVA.Text = "Фирмы: " + fileName;
                toolStripStatusLabelCount_IVA.Text = "Записей: " + displayedDealers.Count + " из " + allDealers.Count;
            }
            else
            {
                string fileName = "не выбран";
                if (!string.IsNullOrEmpty(computersFilePath))
                {
                    fileName = Path.GetFileName(computersFilePath);
                }
                toolStripStatusLabelFile_IVA.Text = "ЭВМ: " + fileName;
                toolStripStatusLabelCount_IVA.Text = "Записей: " + displayedComputers.Count + " из " + allComputers.Count;
            }

            toolStripStatusLabelMessage_IVA.Text = message;
        }

        private List<string> CollectDealerNames()
        {
            List<string> names = new List<string>();
            for (int i = 0; i < allDealers.Count; i++)
            {
                names.Add(allDealers[i].Name);
            }
            for (int i = 0; i < allComputers.Count; i++)
            {
                names.Add(allComputers[i].DealerName);
            }
            return names;
        }

        private void OpenComputersFile()
        {
            openFileDialogCsv_IVA.FileName = "computers.csv";
            if (openFileDialogCsv_IVA.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                allComputers = dataService.LoadComputers(openFileDialogCsv_IVA.FileName);
                computersFilePath = openFileDialogCsv_IVA.FileName;
                RefreshManufacturerFilter();
                ApplyComputersView();
                tabControlMain_IVA.SelectedTab = tabPageComputers_IVA;
                UpdateStatusBar("Файл ЭВМ загружен");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть файл ЭВМ: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenDealersFile()
        {
            openFileDialogCsv_IVA.FileName = "dealers.csv";
            if (openFileDialogCsv_IVA.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                allDealers = dataService.LoadDealers(openFileDialogCsv_IVA.FileName);
                dealersFilePath = openFileDialogCsv_IVA.FileName;
                ApplyDealersView();
                tabControlMain_IVA.SelectedTab = tabPageDealers_IVA;
                UpdateStatusBar("Файл фирм загружен");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть файл фирм: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveComputersFile()
        {
            if (string.IsNullOrEmpty(computersFilePath))
            {
                saveFileDialogCsv_IVA.FileName = "computers.csv";
            }
            else
            {
                saveFileDialogCsv_IVA.FileName = Path.GetFileName(computersFilePath);
            }

            if (saveFileDialogCsv_IVA.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                dataService.SaveComputers(saveFileDialogCsv_IVA.FileName, allComputers);
                computersFilePath = saveFileDialogCsv_IVA.FileName;
                UpdateStatusBar("Файл ЭВМ сохранён");
                MessageBox.Show("Данные ЭВМ сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения файла ЭВМ: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveDealersFile()
        {
            if (string.IsNullOrEmpty(dealersFilePath))
            {
                saveFileDialogCsv_IVA.FileName = "dealers.csv";
            }
            else
            {
                saveFileDialogCsv_IVA.FileName = Path.GetFileName(dealersFilePath);
            }

            if (saveFileDialogCsv_IVA.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                dataService.SaveDealers(saveFileDialogCsv_IVA.FileName, allDealers);
                dealersFilePath = saveFileDialogCsv_IVA.FileName;
                UpdateStatusBar("Файл фирм сохранён");
                MessageBox.Show("Данные фирм сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения файла фирм: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveAllFiles()
        {
            if (string.IsNullOrEmpty(computersFilePath))
            {
                computersFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "computers.csv");
            }

            if (string.IsNullOrEmpty(dealersFilePath))
            {
                dealersFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "dealers.csv");
            }

            try
            {
                dataService.SaveComputers(computersFilePath, allComputers);
                dataService.SaveDealers(dealersFilePath, allDealers);
                UpdateStatusBar("Все данные сохранены");
                MessageBox.Show("Файлы сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddComputer()
        {
            FormEditComputer_IVA dialog = new FormEditComputer_IVA(CollectDealerNames());
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                allComputers.Add(dialog.ResultRecord);
                RefreshManufacturerFilter();
                ApplyComputersView();
                UpdateStatusBar("Запись ЭВМ добавлена");
            }
        }

        private void EditComputer()
        {
            if (dataGridViewComputers_IVA.CurrentRow == null || dataGridViewComputers_IVA.CurrentRow.Tag == null)
            {
                MessageBox.Show("Выберите строку для редактирования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ComputerRecord selected = (ComputerRecord)dataGridViewComputers_IVA.CurrentRow.Tag;
            FormEditComputer_IVA dialog = new FormEditComputer_IVA(CollectDealerNames(), selected);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                int index = allComputers.IndexOf(selected);
                if (index >= 0)
                {
                    allComputers[index] = dialog.ResultRecord;
                    RefreshManufacturerFilter();
                    ApplyComputersView();
                    UpdateStatusBar("Запись ЭВМ обновлена");
                }
            }
        }

        private void DeleteComputer()
        {
            if (dataGridViewComputers_IVA.CurrentRow == null || dataGridViewComputers_IVA.CurrentRow.Tag == null)
            {
                MessageBox.Show("Выберите строку для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ComputerRecord selected = (ComputerRecord)dataGridViewComputers_IVA.CurrentRow.Tag;
            DialogResult confirm = MessageBox.Show(
                "Удалить запись " + selected.Manufacturer + " " + selected.ProcessorType + "?",
                "Удаление",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                allComputers.Remove(selected);
                RefreshManufacturerFilter();
                ApplyComputersView();
                UpdateStatusBar("Запись ЭВМ удалена");
            }
        }

        private void AddDealer()
        {
            FormEditDealer_IVA dialog = new FormEditDealer_IVA();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                allDealers.Add(dialog.ResultRecord);
                ApplyDealersView();
                UpdateStatusBar("Фирма добавлена");
            }
        }

        private void EditDealer()
        {
            if (dataGridViewDealers_IVA.CurrentRow == null || dataGridViewDealers_IVA.CurrentRow.Tag == null)
            {
                MessageBox.Show("Выберите строку для редактирования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DealerRecord selected = (DealerRecord)dataGridViewDealers_IVA.CurrentRow.Tag;
            FormEditDealer_IVA dialog = new FormEditDealer_IVA(selected);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                int index = allDealers.IndexOf(selected);
                if (index >= 0)
                {
                    allDealers[index] = dialog.ResultRecord;
                    ApplyDealersView();
                    UpdateStatusBar("Данные фирмы обновлены");
                }
            }
        }

        private void DeleteDealer()
        {
            if (dataGridViewDealers_IVA.CurrentRow == null || dataGridViewDealers_IVA.CurrentRow.Tag == null)
            {
                MessageBox.Show("Выберите строку для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DealerRecord selected = (DealerRecord)dataGridViewDealers_IVA.CurrentRow.Tag;
            DialogResult confirm = MessageBox.Show(
                "Удалить фирму " + selected.Name + "?",
                "Удаление",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                allDealers.Remove(selected);
                ApplyDealersView();
                UpdateStatusBar("Фирма удалена");
            }
        }

        private void ResetActiveFilters()
        {
            if (tabControlMain_IVA.SelectedTab == tabPageDealers_IVA)
            {
                ResetDealersFilter();
            }
            else
            {
                ResetComputersFilter();
            }
        }

        private void ResetComputersFilter()
        {
            isUpdatingControls = true;
            textBoxSearchComputer_IVA.Text = "";
            comboBoxFilterManufacturer_IVA.SelectedIndex = 0;
            comboBoxSortComputerField_IVA.SelectedIndex = 0;
            comboBoxSortComputerDirection_IVA.SelectedIndex = 0;
            isUpdatingControls = false;
            ApplyComputersView();
            UpdateStatusBar("Фильтры сброшены");
        }

        private void ResetDealersFilter()
        {
            isUpdatingControls = true;
            textBoxSearchDealer_IVA.Text = "";
            comboBoxSortDealerField_IVA.SelectedIndex = 0;
            comboBoxSortDealerDirection_IVA.SelectedIndex = 0;
            isUpdatingControls = false;
            ApplyDealersView();
            UpdateStatusBar("Фильтры сброшены");
        }
    }
}
