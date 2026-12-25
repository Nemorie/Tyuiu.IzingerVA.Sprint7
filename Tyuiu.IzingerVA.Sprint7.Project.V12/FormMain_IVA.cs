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
        private string computersFilePath = string.Empty;
        private string dealersFilePath = string.Empty;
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

            comboBoxSortComputerField_IVA.Items.AddRange(new object[]
            {
                "Фирма-изготовитель",
                "Тип процессора",
                "Тактовая частота (ГГц)",
                "ОЗУ (ГБ)",
                "Объем диска (ГБ)",
                "Дата выпуска",
                "Цена (руб.)",
                "Фирма-реализатор"
            });
            comboBoxSortComputerField_IVA.SelectedIndex = 0;

            comboBoxSortComputerDirection_IVA.Items.AddRange(new object[]
            {
                "По возрастанию",
                "По убыванию"
            });
            comboBoxSortComputerDirection_IVA.SelectedIndex = 0;

            comboBoxSortDealerField_IVA.Items.AddRange(new object[]
            {
                "Наименование",
                "Адрес",
                "Телефон"
            });
            comboBoxSortDealerField_IVA.SelectedIndex = 0;

            comboBoxSortDealerDirection_IVA.Items.AddRange(new object[]
            {
                "По возрастанию",
                "По убыванию"
            });
            comboBoxSortDealerDirection_IVA.SelectedIndex = 0;

            comboBoxChartMetric_IVA.Items.AddRange(new object[]
            {
                "Количество ЭВМ по производителям",
                "Количество ЭВМ по фирмам-реализаторам",
                "Средняя цена по производителям",
                "Средний объем ОЗУ по производителям",
                "Сравнение цен всех ЭВМ",
                "Сравнение ОЗУ всех ЭВМ"
            });
            comboBoxChartMetric_IVA.SelectedIndex = 0;

            isUpdatingControls = false;
            RefreshManufacturerFilter();
        }

        private void SetupToolTips()
        {
            toolTipMain_IVA.SetToolTip(textBoxSearchComputer_IVA, "Поиск по производителю, процессору, частоте, цене, ОЗУ или фирме-реализатору");
            toolTipMain_IVA.SetToolTip(comboBoxFilterManufacturer_IVA, "Фильтрация записей по фирме-изготовителю");
            toolTipMain_IVA.SetToolTip(comboBoxSortComputerField_IVA, "Выбор столбца для сортировки списка ЭВМ");
            toolTipMain_IVA.SetToolTip(comboBoxSortComputerDirection_IVA, "Направление сортировки списка ЭВМ");
            toolTipMain_IVA.SetToolTip(buttonResetComputerFilter_IVA, "Сбросить поиск и фильтр по производителю");
            toolTipMain_IVA.SetToolTip(buttonAddComputer_IVA, "Добавить новую запись о персональной ЭВМ");
            toolTipMain_IVA.SetToolTip(buttonEditComputer_IVA, "Редактировать выбранную запись об ЭВМ");
            toolTipMain_IVA.SetToolTip(buttonDeleteComputer_IVA, "Удалить выбранную запись об ЭВМ");
            toolTipMain_IVA.SetToolTip(dataGridViewComputers_IVA, "Дважды щёлкните по строке для редактирования записи");

            toolTipMain_IVA.SetToolTip(textBoxSearchDealer_IVA, "Поиск по названию, адресу, телефону или примечанию");
            toolTipMain_IVA.SetToolTip(comboBoxSortDealerField_IVA, "Выбор столбца для сортировки фирм");
            toolTipMain_IVA.SetToolTip(comboBoxSortDealerDirection_IVA, "Направление сортировки фирм");
            toolTipMain_IVA.SetToolTip(buttonResetDealerFilter_IVA, "Сбросить поиск фирм-реализаторов");
            toolTipMain_IVA.SetToolTip(buttonAddDealer_IVA, "Добавить новую фирму-реализатора");
            toolTipMain_IVA.SetToolTip(buttonEditDealer_IVA, "Редактировать выбранную фирму");
            toolTipMain_IVA.SetToolTip(buttonDeleteDealer_IVA, "Удалить выбранную фирму");
            toolTipMain_IVA.SetToolTip(dataGridViewDealers_IVA, "Дважды щёлкните по строке для редактирования фирмы");

            toolTipMain_IVA.SetToolTip(comboBoxChartMetric_IVA, "Выберите показатель для построения диаграммы");
            toolTipMain_IVA.SetToolTip(buttonBuildChart_IVA, "Построить или обновить диаграмму по отфильтрованным записям");
        }

        private void SubscribeEvents()
        {
            toolStripMenuItemOpenComputers_IVA.Click += (s, e) => OpenComputersFile();
            toolStripMenuItemOpenDealers_IVA.Click += (s, e) => OpenDealersFile();
            toolStripMenuItemSaveComputers_IVA.Click += (s, e) => SaveComputersFile();
            toolStripMenuItemSaveDealers_IVA.Click += (s, e) => SaveDealersFile();
            toolStripMenuItemSaveAll_IVA.Click += (s, e) => SaveAllFiles();
            toolStripMenuItemExit_IVA.Click += (s, e) => Close();

            toolStripMenuItemAddRecord_IVA.Click += (s, e) => AddActiveRecord();
            toolStripMenuItemEditRecord_IVA.Click += (s, e) => EditActiveRecord();
            toolStripMenuItemDeleteRecord_IVA.Click += (s, e) => DeleteActiveRecord();

            toolStripMenuItemRefreshStats_IVA.Click += (s, e) => UpdateStatistics();
            toolStripMenuItemBuildChart_IVA.Click += (s, e) =>
            {
                tabControlMain_IVA.SelectedTab = tabPageCharts_IVA;
                BuildChart();
            };
            toolStripMenuItemResetFilters_IVA.Click += (s, e) => ResetActiveFilters();

            toolStripMenuItemGuide_IVA.Click += (s, e) => OpenGuide();
            toolStripMenuItemAbout_IVA.Click += (s, e) => OpenAbout();

            toolStripButtonOpen_IVA.Click += (s, e) => OpenActiveFile();
            toolStripButtonSave_IVA.Click += (s, e) => SaveActiveFile();
            toolStripButtonAdd_IVA.Click += (s, e) => AddActiveRecord();
            toolStripButtonEdit_IVA.Click += (s, e) => EditActiveRecord();
            toolStripButtonDelete_IVA.Click += (s, e) => DeleteActiveRecord();
            toolStripButtonChart_IVA.Click += (s, e) =>
            {
                tabControlMain_IVA.SelectedTab = tabPageCharts_IVA;
                BuildChart();
            };
            toolStripButtonGuide_IVA.Click += (s, e) => OpenGuide();
            toolStripButtonAbout_IVA.Click += (s, e) => OpenAbout();

            textBoxSearchComputer_IVA.TextChanged += (s, e) => ApplyComputersView();
            comboBoxFilterManufacturer_IVA.SelectedIndexChanged += (s, e) => ApplyComputersView();
            comboBoxSortComputerField_IVA.SelectedIndexChanged += (s, e) => ApplyComputersView();
            comboBoxSortComputerDirection_IVA.SelectedIndexChanged += (s, e) => ApplyComputersView();
            buttonResetComputerFilter_IVA.Click += (s, e) => ResetComputersFilter();
            buttonAddComputer_IVA.Click += (s, e) => AddComputer();
            buttonEditComputer_IVA.Click += (s, e) => EditComputer();
            buttonDeleteComputer_IVA.Click += (s, e) => DeleteComputer();
            dataGridViewComputers_IVA.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    EditComputer();
                }
            };

            textBoxSearchDealer_IVA.TextChanged += (s, e) => ApplyDealersView();
            comboBoxSortDealerField_IVA.SelectedIndexChanged += (s, e) => ApplyDealersView();
            comboBoxSortDealerDirection_IVA.SelectedIndexChanged += (s, e) => ApplyDealersView();
            buttonResetDealerFilter_IVA.Click += (s, e) => ResetDealersFilter();
            buttonAddDealer_IVA.Click += (s, e) => AddDealer();
            buttonEditDealer_IVA.Click += (s, e) => EditDealer();
            buttonDeleteDealer_IVA.Click += (s, e) => DeleteDealer();
            dataGridViewDealers_IVA.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    EditDealer();
                }
            };

            comboBoxChartMetric_IVA.SelectedIndexChanged += (s, e) => BuildChart();
            buttonBuildChart_IVA.Click += (s, e) => BuildChart();
            tabControlMain_IVA.SelectedIndexChanged += (s, e) =>
            {
                UpdateStatusBar("Готово");
                if (tabControlMain_IVA.SelectedTab == tabPageCharts_IVA)
                {
                    BuildChart();
                }
            };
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
                MessageBox.Show($"Ошибка загрузки стартовых данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            RefreshManufacturerFilter();
            ApplyComputersView();
            ApplyDealersView();
            BuildChart();
            UpdateStatusBar("Стартовые данные загружены");
        }

        private void RefreshManufacturerFilter()
        {
            string selected = comboBoxFilterManufacturer_IVA.SelectedItem?.ToString() ?? "Все производители";
            isUpdatingControls = true;
            comboBoxFilterManufacturer_IVA.Items.Clear();
            comboBoxFilterManufacturer_IVA.Items.Add("Все производители");

            foreach (string manufacturer in allComputers
                .Select(c => c.Manufacturer)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(m => m, StringComparer.OrdinalIgnoreCase))
            {
                comboBoxFilterManufacturer_IVA.Items.Add(manufacturer);
            }

            int index = comboBoxFilterManufacturer_IVA.Items.IndexOf(selected);
            comboBoxFilterManufacturer_IVA.SelectedIndex = index >= 0 ? index : 0;
            isUpdatingControls = false;
        }

        private void ApplyComputersView()
        {
            if (isUpdatingControls)
            {
                return;
            }

            string search = textBoxSearchComputer_IVA.Text;
            string manufacturer = comboBoxFilterManufacturer_IVA.SelectedItem?.ToString() ?? "Все производители";
            string sortField = comboBoxSortComputerField_IVA.SelectedItem?.ToString() ?? "Фирма-изготовитель";
            bool ascending = comboBoxSortComputerDirection_IVA.SelectedIndex == 0;

            List<ComputerRecord> filtered = dataService.FilterComputers(allComputers, search, manufacturer);
            displayedComputers = dataService.SortComputers(filtered, sortField, ascending);

            dataGridViewComputers_IVA.Rows.Clear();
            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");

            foreach (ComputerRecord record in displayedComputers)
            {
                string frequencyDisplay = !string.IsNullOrWhiteSpace(record.ClockFrequencyDisplay)
                    ? record.ClockFrequencyDisplay
                    : record.ClockFrequencyGhz.ToString("0.##", ru);

                string priceDisplay = record.HasNumericPrice
                    ? record.Price.ToString("N2", ru)
                    : (string.IsNullOrWhiteSpace(record.PriceDisplay) ? "—" : record.PriceDisplay);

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
            string sortField = comboBoxSortDealerField_IVA.SelectedItem?.ToString() ?? "Наименование";
            bool ascending = comboBoxSortDealerDirection_IVA.SelectedIndex == 0;

            List<DealerRecord> filtered = dataService.FilterDealers(allDealers, search);
            displayedDealers = dataService.SortDealers(filtered, sortField, ascending);

            dataGridViewDealers_IVA.Rows.Clear();

            foreach (DealerRecord record in displayedDealers)
            {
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
            double[] prices = displayedComputers.Where(c => c.HasNumericPrice).Select(c => c.Price).ToArray();
            double[] rams = displayedComputers.Select(c => (double)c.RamGb).ToArray();

            DataStatistics priceStats = dataService.CalculateStatistics(prices);
            DataStatistics ramStats = dataService.CalculateStatistics(rams);
            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");

            labelStatCount_IVA.Text = priceStats.Count == displayedComputers.Count
                ? $"Количество: {displayedComputers.Count}"
                : $"Количество: {displayedComputers.Count} (с ценой: {priceStats.Count})";

            labelStatPriceSum_IVA.Text = $"Сумма цен: {priceStats.Sum.ToString("N0", ru)} руб.";
            labelStatPriceAvg_IVA.Text = $"Средняя цена: {priceStats.Average.ToString("N0", ru)} руб.";
            labelStatPriceMin_IVA.Text = $"Мин. цена: {priceStats.Min.ToString("N0", ru)} руб.";
            labelStatPriceMax_IVA.Text = $"Макс. цена: {priceStats.Max.ToString("N0", ru)} руб.";

            labelStatRamSum_IVA.Text = $"Сумма ОЗУ: {ramStats.Sum.ToString("0.##", ru)} ГБ";
            labelStatRamAvg_IVA.Text = $"Среднее ОЗУ: {ramStats.Average.ToString("0.##", ru)} ГБ";
            labelStatRamMin_IVA.Text = $"Мин. ОЗУ: {ramStats.Min.ToString("0.##", ru)} ГБ";
            labelStatRamMax_IVA.Text = $"Макс. ОЗУ: {ramStats.Max.ToString("0.##", ru)} ГБ";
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

            string metric = comboBoxChartMetric_IVA.SelectedItem?.ToString() ?? "Количество ЭВМ по производителям";
            Title title = new Title(metric)
            {
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            chartStatistics_IVA.Titles.Add(title);

            Color[] palette =
            {
                Color.FromArgb(52, 114, 196),
                Color.FromArgb(76, 169, 133),
                Color.FromArgb(230, 145, 56),
                Color.FromArgb(142, 108, 194),
                Color.FromArgb(217, 83, 79),
                Color.FromArgb(72, 166, 204),
                Color.FromArgb(166, 166, 80),
                Color.FromArgb(196, 98, 152)
            };

            Series series = new Series("Показатель")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                IsXValueIndexed = false,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                BorderWidth = 0
            };
            series["PointWidth"] = "0.6";
            series.SmartLabelStyle.Enabled = false;

            int skippedNonNumeric = displayedComputers.Count(c => !c.HasNumericPrice);
            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");
            int xPosition = 1;

            void AddBar(string label, double value, string tooltip)
            {
                int pointIndex = series.Points.AddXY(xPosition, value);
                DataPoint point = series.Points[pointIndex];
                point.Color = palette[(xPosition - 1) % palette.Length];
                point.ToolTip = tooltip;
                area.AxisX.CustomLabels.Add(xPosition - 0.5, xPosition + 0.5, label);
                xPosition++;
            }

            if (metric == "Количество ЭВМ по производителям")
            {
                area.AxisX.Title = "Производитель";
                area.AxisY.Title = "Количество (шт.)";
                area.AxisY.LabelStyle.Format = "0";
                area.AxisY.Interval = 1;
                Dictionary<string, int> counts = dataService.GetManufacturerCounts(displayedComputers);
                foreach (KeyValuePair<string, int> pair in counts)
                {
                    AddBar(pair.Key, pair.Value, $"{pair.Key}: {pair.Value} шт.");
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
                    AddBar(pair.Key, pair.Value, $"{pair.Key}: {pair.Value} шт.");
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
                    title.Text = $"{metric} (учтены только числовые цены)";
                }

                Dictionary<string, double> avgPrices = dataService.GetAveragePriceByManufacturer(displayedComputers);
                foreach (KeyValuePair<string, double> pair in avgPrices)
                {
                    AddBar(pair.Key, pair.Value, $"{pair.Key}: {pair.Value.ToString("N0", ru)} руб.");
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
                    AddBar(pair.Key, pair.Value, $"{pair.Key}: {pair.Value.ToString("0.##", ru)} ГБ");
                }
            }
            else if (metric == "Сравнение ОЗУ всех ЭВМ")
            {
                area.AxisX.Title = "Модель ЭВМ";
                area.AxisY.Title = "Объем ОЗУ (ГБ)";
                area.AxisY.LabelStyle.Format = "0";
                area.AxisY.Interval = double.NaN;
                series.LabelFormat = "0";
                foreach (ComputerRecord record in displayedComputers)
                {
                    string shortLabel = ShortenChartLabel(record.Manufacturer, record.ProcessorType);
                    AddBar(shortLabel, record.RamGb, $"{record.Manufacturer} {record.ProcessorType}: {record.RamGb} ГБ ОЗУ");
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
                    title.Text = $"{metric} (без нечисловых цен: {skippedNonNumeric})";
                }

                foreach (ComputerRecord record in displayedComputers.Where(r => r.HasNumericPrice))
                {
                    string shortLabel = ShortenChartLabel(record.Manufacturer, record.ProcessorType);
                    AddBar(shortLabel, record.Price, $"{record.Manufacturer} {record.ProcessorType}: {record.Price.ToString("N0", ru)} руб.");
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

            double maxValue = series.Points.Max(p => p.YValues[0]);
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

        private static string ShortenChartLabel(string manufacturer, string processor)
        {
            string cpu = processor
                .Replace("Intel Core ", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("AMD Ryzen ", "R", StringComparison.OrdinalIgnoreCase)
                .Trim();
            return $"{manufacturer} {cpu}";
        }

        private void UpdateStatusBar(string message)
        {
            if (tabControlMain_IVA.SelectedTab == tabPageDealers_IVA)
            {
                string fileName = string.IsNullOrEmpty(dealersFilePath) ? "не выбран" : Path.GetFileName(dealersFilePath);
                toolStripStatusLabelFile_IVA.Text = $"Фирмы: {fileName}";
                toolStripStatusLabelCount_IVA.Text = $"Записей: {displayedDealers.Count} из {allDealers.Count}";
            }
            else
            {
                string fileName = string.IsNullOrEmpty(computersFilePath) ? "не выбран" : Path.GetFileName(computersFilePath);
                toolStripStatusLabelFile_IVA.Text = $"ЭВМ: {fileName}";
                toolStripStatusLabelCount_IVA.Text = $"Записей: {displayedComputers.Count} из {allComputers.Count}";
            }

            toolStripStatusLabelMessage_IVA.Text = message;
        }

        private void OpenActiveFile()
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

        private void SaveActiveFile()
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
                UpdateStatusBar("Файл ЭВМ успешно загружен");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть файл ЭВМ: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                UpdateStatusBar("Файл фирм успешно загружен");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть файл фирм: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveComputersFile()
        {
            saveFileDialogCsv_IVA.FileName = string.IsNullOrEmpty(computersFilePath) ? "computers.csv" : Path.GetFileName(computersFilePath);
            if (saveFileDialogCsv_IVA.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                dataService.SaveComputers(saveFileDialogCsv_IVA.FileName, allComputers);
                computersFilePath = saveFileDialogCsv_IVA.FileName;
                UpdateStatusBar("Файл ЭВМ сохранён");
                MessageBox.Show("Данные ЭВМ успешно сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения файла ЭВМ: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveDealersFile()
        {
            saveFileDialogCsv_IVA.FileName = string.IsNullOrEmpty(dealersFilePath) ? "dealers.csv" : Path.GetFileName(dealersFilePath);
            if (saveFileDialogCsv_IVA.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                dataService.SaveDealers(saveFileDialogCsv_IVA.FileName, allDealers);
                dealersFilePath = saveFileDialogCsv_IVA.FileName;
                UpdateStatusBar("Файл фирм сохранён");
                MessageBox.Show("Данные фирм-реализаторов успешно сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения файла фирм: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Файлы ЭВМ и фирм-реализаторов успешно сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddActiveRecord()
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

        private void EditActiveRecord()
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

        private void DeleteActiveRecord()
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

        private void AddComputer()
        {
            IEnumerable<string> dealerNames = allDealers.Select(d => d.Name)
                .Concat(allComputers.Select(c => c.DealerName));
            using FormEditComputer_IVA dialog = new FormEditComputer_IVA(dealerNames);
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                allComputers.Add(dialog.ResultRecord);
                RefreshManufacturerFilter();
                ApplyComputersView();
                UpdateStatusBar("Добавлена новая запись ЭВМ");
            }
        }

        private void EditComputer()
        {
            if (dataGridViewComputers_IVA.CurrentRow?.Tag is not ComputerRecord selected)
            {
                MessageBox.Show("Выберите строку для редактирования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            IEnumerable<string> dealerNames = allDealers.Select(d => d.Name)
                .Concat(allComputers.Select(c => c.DealerName));
            using FormEditComputer_IVA dialog = new FormEditComputer_IVA(dealerNames, selected);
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
            if (dataGridViewComputers_IVA.CurrentRow?.Tag is not ComputerRecord selected)
            {
                MessageBox.Show("Выберите строку для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Удалить запись «{selected.Manufacturer} {selected.ProcessorType}»?",
                "Подтверждение удаления",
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
            using FormEditDealer_IVA dialog = new FormEditDealer_IVA();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                allDealers.Add(dialog.ResultRecord);
                ApplyDealersView();
                UpdateStatusBar("Добавлена новая фирма-реализатор");
            }
        }

        private void EditDealer()
        {
            if (dataGridViewDealers_IVA.CurrentRow?.Tag is not DealerRecord selected)
            {
                MessageBox.Show("Выберите строку для редактирования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using FormEditDealer_IVA dialog = new FormEditDealer_IVA(selected);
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
            if (dataGridViewDealers_IVA.CurrentRow?.Tag is not DealerRecord selected)
            {
                MessageBox.Show("Выберите строку для удаления.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Удалить фирму «{selected.Name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                allDealers.Remove(selected);
                ApplyDealersView();
                UpdateStatusBar("Фирма-реализатор удалена");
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
            textBoxSearchComputer_IVA.Text = string.Empty;
            comboBoxFilterManufacturer_IVA.SelectedIndex = 0;
            comboBoxSortComputerField_IVA.SelectedIndex = 0;
            comboBoxSortComputerDirection_IVA.SelectedIndex = 0;
            isUpdatingControls = false;
            ApplyComputersView();
            UpdateStatusBar("Фильтры ЭВМ сброшены");
        }

        private void ResetDealersFilter()
        {
            isUpdatingControls = true;
            textBoxSearchDealer_IVA.Text = string.Empty;
            comboBoxSortDealerField_IVA.SelectedIndex = 0;
            comboBoxSortDealerDirection_IVA.SelectedIndex = 0;
            isUpdatingControls = false;
            ApplyDealersView();
            UpdateStatusBar("Фильтры фирм сброшены");
        }

        private void OpenGuide()
        {
            using FormGuide_IVA guide = new FormGuide_IVA();
            guide.ShowDialog(this);
        }

        private void OpenAbout()
        {
            using FormAbout_IVA about = new FormAbout_IVA();
            about.ShowDialog(this);
        }
    }
}
