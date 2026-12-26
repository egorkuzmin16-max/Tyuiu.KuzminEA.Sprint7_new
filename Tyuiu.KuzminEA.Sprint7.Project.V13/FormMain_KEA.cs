using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.KuzminEA.Sprint7.Project.V13.Lib;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13
{
    public class PanelChart_KEA : Panel
    {
        public PanelChart_KEA()
        {
            Name = "panelChartPopulation_KEA";
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }
    }

    public class FormMain_KEA : Form
    {
        private readonly DataService dataService = new DataService();
        private readonly CultureInfo ruCulture = new CultureInfo("ru-RU");

        private List<Country> allCountries = new List<Country>();
        private List<Country> displayedCountries = new List<Country>();
        private string? currentFilePath;
        private bool isUpdatingFilters;

        private ToolTip toolTipMain_KEA = null!;
        private MenuStrip menuStripMain_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemFile_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemOpenFile_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemSaveFile_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemExitApp_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemData_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemAddCountry_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemEditCountry_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemDeleteCountry_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemResetFilters_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemHelp_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemUserGuide_KEA = null!;
        private ToolStripMenuItem toolStripMenuItemAboutProgram_KEA = null!;

        private TableLayoutPanel tableLayoutPanelMain_KEA = null!;
        private FlowLayoutPanel panelToolbar_KEA = null!;
        private Button buttonOpenFile_KEA = null!;
        private Button buttonSaveFile_KEA = null!;
        private Button buttonAddCountry_KEA = null!;
        private Button buttonEditCountry_KEA = null!;
        private Button buttonDeleteCountry_KEA = null!;
        private Button buttonShowHelp_KEA = null!;
        private Button buttonShowAbout_KEA = null!;

        private FlowLayoutPanel panelFilters_KEA = null!;
        private Label labelSearchCountry_KEA = null!;
        private TextBox textBoxSearchCountry_KEA = null!;
        private Label labelFilterContinent_KEA = null!;
        private ComboBox comboBoxFilterContinent_KEA = null!;
        private Label labelFilterDeveloped_KEA = null!;
        private ComboBox comboBoxFilterDeveloped_KEA = null!;
        private Label labelSortField_KEA = null!;
        private ComboBox comboBoxSortField_KEA = null!;
        private CheckBox checkBoxSortAscending_KEA = null!;
        private Button buttonResetFilters_KEA = null!;

        private TabControl tabControlWorkspace_KEA = null!;
        private TabPage tabPageTable_KEA = null!;
        private DataGridView dataGridViewCountries_KEA = null!;
        private TabPage tabPageChart_KEA = null!;
        private PanelChart_KEA panelChartPopulation_KEA = null!;

        private GroupBox groupBoxStatistics_KEA = null!;
        private TableLayoutPanel tableLayoutPanelStats_KEA = null!;
        private Label labelStatCount_KEA = null!;
        private Label labelStatDeveloped_KEA = null!;
        private Label labelStatPopulationSum_KEA = null!;
        private Label labelStatPopulationAvg_KEA = null!;
        private Label labelStatPopulationMinMax_KEA = null!;
        private Label labelStatAreaSum_KEA = null!;
        private Label labelStatAreaAvg_KEA = null!;
        private Label labelStatAreaMinMax_KEA = null!;

        private StatusStrip statusStripMain_KEA = null!;
        private ToolStripStatusLabel toolStripStatusLabelInfo_KEA = null!;

        public FormMain_KEA()
        {
            InitializeInterface_KEA();
            ConfigureToolTips_KEA();
            Load += FormMain_KEA_Load;
        }

        private void InitializeInterface_KEA()
        {
            Name = "FormMain_KEA";
            Text = "Справочник стран мира — Sprint 7 (V13) | Кузьмин Е.А.";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1180, 740);
            MinimumSize = new Size(980, 620);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            BackColor = Color.FromArgb(245, 247, 250);
            AutoScaleMode = AutoScaleMode.Font;

            toolTipMain_KEA = new ToolTip
            {
                AutoPopDelay = 7000,
                InitialDelay = 300,
                ReshowDelay = 150,
                ShowAlways = true
            };

            BuildMenuStrip_KEA();
            BuildToolbarPanel_KEA();
            BuildFiltersPanel_KEA();
            BuildWorkspaceTabs_KEA();
            BuildStatisticsPanel_KEA();
            BuildStatusStrip_KEA();

            tableLayoutPanelMain_KEA = new TableLayoutPanel
            {
                Name = "tableLayoutPanelMain_KEA",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(10, 6, 10, 6)
            };
            tableLayoutPanelMain_KEA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain_KEA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelMain_KEA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelMain_KEA.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain_KEA.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            tableLayoutPanelMain_KEA.Controls.Add(panelToolbar_KEA, 0, 0);
            tableLayoutPanelMain_KEA.Controls.Add(panelFilters_KEA, 0, 1);
            tableLayoutPanelMain_KEA.Controls.Add(tabControlWorkspace_KEA, 0, 2);
            tableLayoutPanelMain_KEA.Controls.Add(groupBoxStatistics_KEA, 0, 3);

            Controls.Add(tableLayoutPanelMain_KEA);
            Controls.Add(statusStripMain_KEA);
            Controls.Add(menuStripMain_KEA);
            MainMenuStrip = menuStripMain_KEA;
        }

        private void BuildMenuStrip_KEA()
        {
            menuStripMain_KEA = new MenuStrip
            {
                Name = "menuStripMain_KEA",
                Dock = DockStyle.Top,
                BackColor = Color.White
            };

            toolStripMenuItemFile_KEA = new ToolStripMenuItem("Файл") { Name = "toolStripMenuItemFile_KEA" };
            toolStripMenuItemOpenFile_KEA = new ToolStripMenuItem("Открыть CSV...", null, ButtonOpenFile_KEA_Click)
            {
                Name = "toolStripMenuItemOpenFile_KEA",
                ShortcutKeys = Keys.Control | Keys.O,
                ToolTipText = "Загрузить таблицу стран из файла CSV (UTF-8)"
            };
            toolStripMenuItemSaveFile_KEA = new ToolStripMenuItem("Сохранить CSV...", null, ButtonSaveFile_KEA_Click)
            {
                Name = "toolStripMenuItemSaveFile_KEA",
                ShortcutKeys = Keys.Control | Keys.S,
                ToolTipText = "Сохранить текущий список стран в файл CSV"
            };
            toolStripMenuItemExitApp_KEA = new ToolStripMenuItem("Выход", null, (_, _) => Close())
            {
                Name = "toolStripMenuItemExitApp_KEA",
                ShortcutKeys = Keys.Alt | Keys.F4,
                ToolTipText = "Закрыть приложение"
            };
            toolStripMenuItemFile_KEA.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemOpenFile_KEA,
                toolStripMenuItemSaveFile_KEA,
                new ToolStripSeparator { Name = "toolStripSeparatorFile_KEA" },
                toolStripMenuItemExitApp_KEA
            });

            toolStripMenuItemData_KEA = new ToolStripMenuItem("Данные") { Name = "toolStripMenuItemData_KEA" };
            toolStripMenuItemAddCountry_KEA = new ToolStripMenuItem("Добавить страну...", null, ButtonAddCountry_KEA_Click)
            {
                Name = "toolStripMenuItemAddCountry_KEA",
                ShortcutKeys = Keys.Control | Keys.N,
                ToolTipText = "Добавить новую запись о стране"
            };
            toolStripMenuItemEditCountry_KEA = new ToolStripMenuItem("Редактировать выбранную...", null, ButtonEditCountry_KEA_Click)
            {
                Name = "toolStripMenuItemEditCountry_KEA",
                ShortcutKeys = Keys.F2,
                ToolTipText = "Изменить параметры выбранной страны"
            };
            toolStripMenuItemDeleteCountry_KEA = new ToolStripMenuItem("Удалить выбранную", null, ButtonDeleteCountry_KEA_Click)
            {
                Name = "toolStripMenuItemDeleteCountry_KEA",
                ToolTipText = "Удалить выбранную страну из списка"
            };
            toolStripMenuItemResetFilters_KEA = new ToolStripMenuItem("Сбросить фильтры", null, ButtonResetFilters_KEA_Click)
            {
                Name = "toolStripMenuItemResetFilters_KEA",
                ToolTipText = "Очистить поиск, фильтры и сортировку"
            };
            toolStripMenuItemData_KEA.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemAddCountry_KEA,
                toolStripMenuItemEditCountry_KEA,
                toolStripMenuItemDeleteCountry_KEA,
                new ToolStripSeparator { Name = "toolStripSeparatorData_KEA" },
                toolStripMenuItemResetFilters_KEA
            });

            toolStripMenuItemHelp_KEA = new ToolStripMenuItem("Справка") { Name = "toolStripMenuItemHelp_KEA" };
            toolStripMenuItemUserGuide_KEA = new ToolStripMenuItem("Руководство пользователя", null, ButtonShowHelp_KEA_Click)
            {
                Name = "toolStripMenuItemUserGuide_KEA",
                ShortcutKeys = Keys.F1,
                ToolTipText = "Открыть краткое руководство пользователя"
            };
            toolStripMenuItemAboutProgram_KEA = new ToolStripMenuItem("О программе", null, ButtonShowAbout_KEA_Click)
            {
                Name = "toolStripMenuItemAboutProgram_KEA",
                ToolTipText = "Открыть сведения о приложении и авторе"
            };
            toolStripMenuItemHelp_KEA.DropDownItems.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemUserGuide_KEA,
                toolStripMenuItemAboutProgram_KEA
            });

            menuStripMain_KEA.Items.AddRange(new ToolStripItem[]
            {
                toolStripMenuItemFile_KEA,
                toolStripMenuItemData_KEA,
                toolStripMenuItemHelp_KEA
            });
        }

        private void BuildToolbarPanel_KEA()
        {
            panelToolbar_KEA = new FlowLayoutPanel
            {
                Name = "panelToolbar_KEA",
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(0, 2, 0, 4)
            };

            buttonOpenFile_KEA = CreateActionButton_KEA("buttonOpenFile_KEA", "Открыть CSV", 118, ButtonOpenFile_KEA_Click);
            buttonSaveFile_KEA = CreateActionButton_KEA("buttonSaveFile_KEA", "Сохранить CSV", 125, ButtonSaveFile_KEA_Click);
            buttonAddCountry_KEA = CreateActionButton_KEA("buttonAddCountry_KEA", "Добавить", 100, ButtonAddCountry_KEA_Click);
            buttonEditCountry_KEA = CreateActionButton_KEA("buttonEditCountry_KEA", "Редактировать", 125, ButtonEditCountry_KEA_Click);
            buttonDeleteCountry_KEA = CreateActionButton_KEA("buttonDeleteCountry_KEA", "Удалить", 96, ButtonDeleteCountry_KEA_Click);
            buttonShowHelp_KEA = CreateActionButton_KEA("buttonShowHelp_KEA", "Руководство", 115, ButtonShowHelp_KEA_Click);
            buttonShowAbout_KEA = CreateActionButton_KEA("buttonShowAbout_KEA", "О программе", 115, ButtonShowAbout_KEA_Click);

            panelToolbar_KEA.Controls.AddRange(new Control[]
            {
                buttonOpenFile_KEA,
                buttonSaveFile_KEA,
                buttonAddCountry_KEA,
                buttonEditCountry_KEA,
                buttonDeleteCountry_KEA,
                buttonShowHelp_KEA,
                buttonShowAbout_KEA
            });
        }

        private void BuildFiltersPanel_KEA()
        {
            panelFilters_KEA = new FlowLayoutPanel
            {
                Name = "panelFilters_KEA",
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(0, 2, 0, 6)
            };

            labelSearchCountry_KEA = new Label
            {
                Name = "labelSearchCountry_KEA",
                Text = "Поиск:",
                AutoSize = true,
                Margin = new Padding(3, 8, 4, 3)
            };

            textBoxSearchCountry_KEA = new TextBox
            {
                Name = "textBoxSearchCountry_KEA",
                Width = 190,
                Margin = new Padding(0, 4, 14, 4)
            };
            textBoxSearchCountry_KEA.TextChanged += (_, _) => ApplyFilterAndRefresh_KEA();

            labelFilterContinent_KEA = new Label
            {
                Name = "labelFilterContinent_KEA",
                Text = "Часть света:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 3)
            };

            comboBoxFilterContinent_KEA = new ComboBox
            {
                Name = "comboBoxFilterContinent_KEA",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 155,
                Margin = new Padding(0, 4, 14, 4)
            };
            comboBoxFilterContinent_KEA.Items.Add("Все");
            comboBoxFilterContinent_KEA.SelectedIndex = 0;
            comboBoxFilterContinent_KEA.SelectedIndexChanged += (_, _) => ApplyFilterAndRefresh_KEA();

            labelFilterDeveloped_KEA = new Label
            {
                Name = "labelFilterDeveloped_KEA",
                Text = "Развитая:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 3)
            };

            comboBoxFilterDeveloped_KEA = new ComboBox
            {
                Name = "comboBoxFilterDeveloped_KEA",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 85,
                Margin = new Padding(0, 4, 14, 4)
            };
            comboBoxFilterDeveloped_KEA.Items.AddRange(new object[] { "Все", "Да", "Нет" });
            comboBoxFilterDeveloped_KEA.SelectedIndex = 0;
            comboBoxFilterDeveloped_KEA.SelectedIndexChanged += (_, _) => ApplyFilterAndRefresh_KEA();

            labelSortField_KEA = new Label
            {
                Name = "labelSortField_KEA",
                Text = "Сортировка:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 3)
            };

            comboBoxSortField_KEA = new ComboBox
            {
                Name = "comboBoxSortField_KEA",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 135,
                Margin = new Padding(0, 4, 10, 4)
            };
            comboBoxSortField_KEA.Items.AddRange(new object[]
            {
                "Без сортировки",
                "Страна",
                "Столица",
                "Часть света",
                "Площадь",
                "Население"
            });
            comboBoxSortField_KEA.SelectedIndex = 0;
            comboBoxSortField_KEA.SelectedIndexChanged += (_, _) => ApplyFilterAndRefresh_KEA();

            checkBoxSortAscending_KEA = new CheckBox
            {
                Name = "checkBoxSortAscending_KEA",
                Text = "По возрастанию",
                Checked = true,
                AutoSize = true,
                Margin = new Padding(2, 7, 12, 3)
            };
            checkBoxSortAscending_KEA.CheckedChanged += (_, _) => ApplyFilterAndRefresh_KEA();

            buttonResetFilters_KEA = CreateActionButton_KEA("buttonResetFilters_KEA", "Сброс", 82, ButtonResetFilters_KEA_Click);
            buttonResetFilters_KEA.Height = 28;
            buttonResetFilters_KEA.Margin = new Padding(0, 3, 0, 3);

            panelFilters_KEA.Controls.AddRange(new Control[]
            {
                labelSearchCountry_KEA,
                textBoxSearchCountry_KEA,
                labelFilterContinent_KEA,
                comboBoxFilterContinent_KEA,
                labelFilterDeveloped_KEA,
                comboBoxFilterDeveloped_KEA,
                labelSortField_KEA,
                comboBoxSortField_KEA,
                checkBoxSortAscending_KEA,
                buttonResetFilters_KEA
            });
        }

        private void BuildWorkspaceTabs_KEA()
        {
            tabControlWorkspace_KEA = new TabControl
            {
                Name = "tabControlWorkspace_KEA",
                Dock = DockStyle.Fill
            };

            tabPageTable_KEA = new TabPage("Таблица стран")
            {
                Name = "tabPageTable_KEA",
                Padding = new Padding(4),
                BackColor = Color.White
            };

            dataGridViewCountries_KEA = new DataGridView
            {
                Name = "dataGridViewCountries_KEA",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 255) },
                ShowCellToolTips = true
            };
            dataGridViewCountries_KEA.CellDoubleClick += DataGridViewCountries_KEA_CellDoubleClick;
            tabPageTable_KEA.Controls.Add(dataGridViewCountries_KEA);

            tabPageChart_KEA = new TabPage("Диаграмма населения")
            {
                Name = "tabPageChart_KEA",
                Padding = new Padding(4),
                BackColor = Color.White
            };

            panelChartPopulation_KEA = new PanelChart_KEA
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelChartPopulation_KEA.Paint += PanelChartPopulation_KEA_Paint;
            tabPageChart_KEA.Controls.Add(panelChartPopulation_KEA);

            tabControlWorkspace_KEA.TabPages.Add(tabPageTable_KEA);
            tabControlWorkspace_KEA.TabPages.Add(tabPageChart_KEA);
        }

        private void BuildStatisticsPanel_KEA()
        {
            groupBoxStatistics_KEA = new GroupBox
            {
                Name = "groupBoxStatistics_KEA",
                Text = "Статистика по отображаемым странам",
                Dock = DockStyle.Fill,
                AutoSize = true,
                Padding = new Padding(10, 6, 10, 8),
                Margin = new Padding(0, 6, 0, 2)
            };

            tableLayoutPanelStats_KEA = new TableLayoutPanel
            {
                Name = "tableLayoutPanelStats_KEA",
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 4,
                RowCount = 2
            };
            for (int i = 0; i < 4; i++)
                tableLayoutPanelStats_KEA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanelStats_KEA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelStats_KEA.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            labelStatCount_KEA = CreateStatLabel_KEA("labelStatCount_KEA", "Стран: 0 (всего: 0)");
            labelStatDeveloped_KEA = CreateStatLabel_KEA("labelStatDeveloped_KEA", "Экон. развитых: 0");
            labelStatPopulationSum_KEA = CreateStatLabel_KEA("labelStatPopulationSum_KEA", "Сумм. население: 0");
            labelStatPopulationAvg_KEA = CreateStatLabel_KEA("labelStatPopulationAvg_KEA", "Сред. население: 0");
            labelStatPopulationMinMax_KEA = CreateStatLabel_KEA("labelStatPopulationMinMax_KEA", "Население мин/макс: 0 / 0");
            labelStatAreaSum_KEA = CreateStatLabel_KEA("labelStatAreaSum_KEA", "Сумм. площадь: 0,0");
            labelStatAreaAvg_KEA = CreateStatLabel_KEA("labelStatAreaAvg_KEA", "Сред. площадь: 0,0");
            labelStatAreaMinMax_KEA = CreateStatLabel_KEA("labelStatAreaMinMax_KEA", "Площадь мин/макс: 0,0 / 0,0");

            tableLayoutPanelStats_KEA.Controls.Add(labelStatCount_KEA, 0, 0);
            tableLayoutPanelStats_KEA.Controls.Add(labelStatDeveloped_KEA, 1, 0);
            tableLayoutPanelStats_KEA.Controls.Add(labelStatPopulationSum_KEA, 2, 0);
            tableLayoutPanelStats_KEA.Controls.Add(labelStatPopulationAvg_KEA, 3, 0);
            tableLayoutPanelStats_KEA.Controls.Add(labelStatPopulationMinMax_KEA, 0, 1);
            tableLayoutPanelStats_KEA.Controls.Add(labelStatAreaSum_KEA, 1, 1);
            tableLayoutPanelStats_KEA.Controls.Add(labelStatAreaAvg_KEA, 2, 1);
            tableLayoutPanelStats_KEA.Controls.Add(labelStatAreaMinMax_KEA, 3, 1);

            groupBoxStatistics_KEA.Controls.Add(tableLayoutPanelStats_KEA);
        }

        private void BuildStatusStrip_KEA()
        {
            statusStripMain_KEA = new StatusStrip
            {
                Name = "statusStripMain_KEA",
                Dock = DockStyle.Bottom
            };

            toolStripStatusLabelInfo_KEA = new ToolStripStatusLabel
            {
                Name = "toolStripStatusLabelInfo_KEA",
                Text = "Загрузите CSV-файл или добавьте страну вручную."
            };
            statusStripMain_KEA.Items.Add(toolStripStatusLabelInfo_KEA);
        }

        private void ConfigureToolTips_KEA()
        {
            toolTipMain_KEA.SetToolTip(buttonOpenFile_KEA, "Открыть CSV-файл со списком стран (Ctrl+O)");
            toolTipMain_KEA.SetToolTip(buttonSaveFile_KEA, "Сохранить текущий список стран в CSV-файл (Ctrl+S)");
            toolTipMain_KEA.SetToolTip(buttonAddCountry_KEA, "Добавить новую страну в справочник (Ctrl+N)");
            toolTipMain_KEA.SetToolTip(buttonEditCountry_KEA, "Редактировать выделенную строку (F2 или двойной клик)");
            toolTipMain_KEA.SetToolTip(buttonDeleteCountry_KEA, "Удалить выделенную страну из справочника");
            toolTipMain_KEA.SetToolTip(buttonShowHelp_KEA, "Открыть краткое руководство пользователя (F1)");
            toolTipMain_KEA.SetToolTip(buttonShowAbout_KEA, "Открыть информацию о программе и авторе");
            toolTipMain_KEA.SetToolTip(textBoxSearchCountry_KEA, "Поиск по стране, столице, части света, национальности и примечанию");
            toolTipMain_KEA.SetToolTip(comboBoxFilterContinent_KEA, "Отфильтровать список по выбранной части света");
            toolTipMain_KEA.SetToolTip(comboBoxFilterDeveloped_KEA, "Показать все страны, только экономически развитые или неразвитые");
            toolTipMain_KEA.SetToolTip(comboBoxSortField_KEA, "Выбрать столбец для сортировки записей");
            toolTipMain_KEA.SetToolTip(checkBoxSortAscending_KEA, "Переключить направление сортировки (по возрастанию / по убыванию)");
            toolTipMain_KEA.SetToolTip(buttonResetFilters_KEA, "Сбросить поисковый запрос, фильтры и сортировку");
            toolTipMain_KEA.SetToolTip(dataGridViewCountries_KEA, "Таблица стран. Двойной клик по строке открывает редактирование");
            toolTipMain_KEA.SetToolTip(panelChartPopulation_KEA, "Гистограмма суммарного населения по частям света для отображаемых стран");
        }

        private Button CreateActionButton_KEA(string name, string text, int width, EventHandler onClick)
        {
            var btn = new Button
            {
                Name = name,
                Text = text,
                Width = width,
                Height = 32,
                BackColor = Color.White,
                FlatStyle = FlatStyle.System,
                Margin = new Padding(0, 2, 8, 2)
            };
            btn.Click += onClick;
            return btn;
        }

        private Label CreateStatLabel_KEA(string name, string text)
        {
            return new Label
            {
                Name = name,
                Text = text,
                AutoSize = true,
                Margin = new Padding(4, 3, 8, 3)
            };
        }

        private void FormMain_KEA_Load(object? sender, EventArgs e)
        {
            string? defaultCsv = FindDefaultCsvPath_KEA();
            if (defaultCsv != null)
            {
                LoadCsvByPath_KEA(defaultCsv);
            }
            else
            {
                ApplyFilterAndRefresh_KEA();
            }
        }

        private string? FindDefaultCsvPath_KEA()
        {
            string? dir = AppContext.BaseDirectory;
            for (int depth = 0; depth < 6 && !string.IsNullOrEmpty(dir); depth++)
            {
                string directPath = Path.Combine(dir, "Countries.csv");
                if (File.Exists(directPath))
                    return directPath;

                string projectPath = Path.Combine(dir, "Tyuiu.KuzminEA.Sprint7.Project.V13", "Countries.csv");
                if (File.Exists(projectPath))
                    return projectPath;

                dir = Directory.GetParent(dir)?.FullName;
            }

            return null;
        }

        private void LoadCsvByPath_KEA(string filePath)
        {
            try
            {
                allCountries = dataService.LoadFromCsv(filePath);
                currentFilePath = filePath;
                RefreshContinentFilterItems_KEA();
                ApplyFilterAndRefresh_KEA();
                toolStripStatusLabelInfo_KEA.Text = $"Загружен файл: {filePath} (записей: {allCountries.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить файл:\n{ex.Message}",
                    "Ошибка чтения CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshContinentFilterItems_KEA()
        {
            isUpdatingFilters = true;
            string selected = comboBoxFilterContinent_KEA.SelectedItem?.ToString() ?? "Все";

            List<string> continents = allCountries
                .Select(c => c.Continent)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();

            comboBoxFilterContinent_KEA.Items.Clear();
            comboBoxFilterContinent_KEA.Items.Add("Все");
            foreach (string continent in continents)
                comboBoxFilterContinent_KEA.Items.Add(continent);

            int idx = comboBoxFilterContinent_KEA.Items.IndexOf(selected);
            comboBoxFilterContinent_KEA.SelectedIndex = idx >= 0 ? idx : 0;
            isUpdatingFilters = false;
        }

        private void ApplyFilterAndRefresh_KEA()
        {
            if (isUpdatingFilters)
                return;

            displayedCountries = dataService.FilterAndSort(
                allCountries,
                textBoxSearchCountry_KEA.Text,
                comboBoxFilterContinent_KEA.SelectedItem?.ToString(),
                comboBoxFilterDeveloped_KEA.SelectedItem?.ToString(),
                comboBoxSortField_KEA.SelectedItem?.ToString(),
                checkBoxSortAscending_KEA.Checked);

            dataGridViewCountries_KEA.DataSource = null;
            dataGridViewCountries_KEA.DataSource = displayedCountries;
            FormatGridColumns_KEA();
            UpdateStatisticsLabels_KEA();
            panelChartPopulation_KEA.Invalidate();
        }

        private void FormatGridColumns_KEA()
        {
            if (dataGridViewCountries_KEA.Columns.Count == 0)
                return;

            SetColumnFillWeight_KEA(nameof(Country.Name), 110);
            SetColumnFillWeight_KEA(nameof(Country.Capital), 105);
            SetColumnFillWeight_KEA(nameof(Country.Continent), 120);
            SetColumnFillWeight_KEA(nameof(Country.Area), 105);
            SetColumnFillWeight_KEA(nameof(Country.IsDeveloped), 85);
            SetColumnFillWeight_KEA(nameof(Country.Population), 115);
            SetColumnFillWeight_KEA(nameof(Country.Nationality), 110);
            SetColumnFillWeight_KEA(nameof(Country.Note), 175);

            if (dataGridViewCountries_KEA.Columns[nameof(Country.Area)] is DataGridViewColumn areaCol)
            {
                areaCol.DefaultCellStyle.Format = "N1";
                areaCol.DefaultCellStyle.FormatProvider = ruCulture;
                areaCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dataGridViewCountries_KEA.Columns[nameof(Country.Population)] is DataGridViewColumn popCol)
            {
                popCol.DefaultCellStyle.Format = "N0";
                popCol.DefaultCellStyle.FormatProvider = ruCulture;
                popCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void SetColumnFillWeight_KEA(string columnName, float weight)
        {
            if (dataGridViewCountries_KEA.Columns[columnName] is DataGridViewColumn col)
                col.FillWeight = weight;
        }

        private void UpdateStatisticsLabels_KEA()
        {
            CountryStatistics stats = dataService.CalculateStatistics(displayedCountries);

            labelStatCount_KEA.Text = $"Стран: {stats.Count} (всего: {allCountries.Count})";
            labelStatDeveloped_KEA.Text = $"Экон. развитых: {stats.DevelopedCount}";
            labelStatPopulationSum_KEA.Text = $"Сумм. население: {stats.TotalPopulation.ToString("N0", ruCulture)}";
            labelStatPopulationAvg_KEA.Text = $"Сред. население: {Math.Round(stats.AveragePopulation).ToString("N0", ruCulture)}";
            labelStatPopulationMinMax_KEA.Text =
                $"Население мин/макс: {stats.MinPopulation.ToString("N0", ruCulture)} / {stats.MaxPopulation.ToString("N0", ruCulture)}";
            labelStatAreaSum_KEA.Text = $"Сумм. площадь: {stats.TotalArea.ToString("N1", ruCulture)}";
            labelStatAreaAvg_KEA.Text = $"Сред. площадь: {stats.AverageArea.ToString("N1", ruCulture)}";
            labelStatAreaMinMax_KEA.Text =
                $"Площадь мин/макс: {stats.MinArea.ToString("N1", ruCulture)} / {stats.MaxArea.ToString("N1", ruCulture)}";
        }

        private void ButtonOpenFile_KEA_Click(object? sender, EventArgs e)
        {
            using var openFileDialogCountries_KEA = new OpenFileDialog
            {
                Title = "Открыть CSV-файл со странами",
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                InitialDirectory = currentFilePath != null
                    ? Path.GetDirectoryName(currentFilePath) ?? AppContext.BaseDirectory
                    : AppContext.BaseDirectory
            };

            if (openFileDialogCountries_KEA.ShowDialog(this) == DialogResult.OK)
                LoadCsvByPath_KEA(openFileDialogCountries_KEA.FileName);
        }

        private void ButtonSaveFile_KEA_Click(object? sender, EventArgs e)
        {
            using var saveFileDialogCountries_KEA = new SaveFileDialog
            {
                Title = "Сохранить данные о странах в CSV",
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                FileName = currentFilePath != null ? Path.GetFileName(currentFilePath) : "Countries.csv"
            };

            if (saveFileDialogCountries_KEA.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    dataService.SaveToCsv(saveFileDialogCountries_KEA.FileName, allCountries);
                    currentFilePath = saveFileDialogCountries_KEA.FileName;
                    toolStripStatusLabelInfo_KEA.Text = $"Файл сохранён: {saveFileDialogCountries_KEA.FileName} (записей: {allCountries.Count})";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Не удалось сохранить файл:\n{ex.Message}",
                        "Ошибка сохранения",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void ButtonAddCountry_KEA_Click(object? sender, EventArgs e)
        {
            List<string> continents = GetKnownContinents_KEA();
            using var editForm = new FormEditCountry_KEA(null, continents);
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                allCountries.Add(editForm.ResultCountry);
                RefreshContinentFilterItems_KEA();
                ApplyFilterAndRefresh_KEA();
                toolStripStatusLabelInfo_KEA.Text = $"Добавлена страна: {editForm.ResultCountry.Name}";
            }
        }

        private void ButtonEditCountry_KEA_Click(object? sender, EventArgs e)
        {
            EditSelectedCountry_KEA();
        }

        private void DataGridViewCountries_KEA_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                EditSelectedCountry_KEA();
        }

        private void EditSelectedCountry_KEA()
        {
            if (dataGridViewCountries_KEA.CurrentRow?.DataBoundItem is not Country selected)
            {
                MessageBox.Show(
                    "Выберите страну в таблице для редактирования.",
                    "Нет выбранной записи",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            List<string> continents = GetKnownContinents_KEA();
            using var editForm = new FormEditCountry_KEA(selected, continents);
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                Country updated = editForm.ResultCountry;
                selected.Name = updated.Name;
                selected.Capital = updated.Capital;
                selected.Continent = updated.Continent;
                selected.Area = updated.Area;
                selected.IsDeveloped = updated.IsDeveloped;
                selected.Population = updated.Population;
                selected.Nationality = updated.Nationality;
                selected.Note = updated.Note;

                RefreshContinentFilterItems_KEA();
                ApplyFilterAndRefresh_KEA();
                toolStripStatusLabelInfo_KEA.Text = $"Обновлена страна: {selected.Name}";
            }
        }

        private void ButtonDeleteCountry_KEA_Click(object? sender, EventArgs e)
        {
            if (dataGridViewCountries_KEA.CurrentRow?.DataBoundItem is not Country selected)
            {
                MessageBox.Show(
                    "Выберите страну в таблице для удаления.",
                    "Нет выбранной записи",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Удалить запись «{selected.Name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                allCountries.Remove(selected);
                RefreshContinentFilterItems_KEA();
                ApplyFilterAndRefresh_KEA();
                toolStripStatusLabelInfo_KEA.Text = $"Удалена страна: {selected.Name}";
            }
        }

        private void ButtonResetFilters_KEA_Click(object? sender, EventArgs e)
        {
            isUpdatingFilters = true;
            textBoxSearchCountry_KEA.Clear();
            comboBoxFilterContinent_KEA.SelectedIndex = 0;
            comboBoxFilterDeveloped_KEA.SelectedIndex = 0;
            comboBoxSortField_KEA.SelectedIndex = 0;
            checkBoxSortAscending_KEA.Checked = true;
            isUpdatingFilters = false;

            ApplyFilterAndRefresh_KEA();
            toolStripStatusLabelInfo_KEA.Text = "Фильтры и сортировка сброшены.";
        }

        private void ButtonShowHelp_KEA_Click(object? sender, EventArgs e)
        {
            using var helpForm = new FormHelp_KEA();
            helpForm.ShowDialog(this);
        }

        private void ButtonShowAbout_KEA_Click(object? sender, EventArgs e)
        {
            using var aboutForm = new FormAbout_KEA();
            aboutForm.ShowDialog(this);
        }

        private List<string> GetKnownContinents_KEA()
        {
            string[] defaults =
            {
                "Евразия",
                "Северная Америка",
                "Южная Америка",
                "Африка",
                "Австралия и Океания"
            };

            return defaults
                .Concat(allCountries.Select(c => c.Continent))
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();
        }

        private void PanelChartPopulation_KEA_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Dictionary<string, long> chartData = dataService.GetPopulationByContinent(displayedCountries);

            using var titleFont = new Font("Segoe UI", 12F, FontStyle.Bold);
            using var labelFont = new Font("Segoe UI", 9F, FontStyle.Regular);
            using var valueFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var darkBrush = new SolidBrush(Color.FromArgb(40, 45, 55));
            using var gridPen = new Pen(Color.FromArgb(225, 230, 238), 1F);
            using var axisPen = new Pen(Color.FromArgb(140, 150, 165), 1.5F);
            using var tickFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            using var centerFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };

            string title = "Суммарное население по частям света (для отображаемых стран)";
            g.DrawString(title, titleFont, darkBrush, new PointF(20, 14));

            if (chartData.Count == 0)
            {
                g.DrawString("Нет данных для построения диаграммы.", labelFont, Brushes.Gray, new PointF(20, 56));
                return;
            }

            List<KeyValuePair<string, long>> items = chartData.ToList();
            long maxValue = items.Max(kv => kv.Value);
            if (maxValue <= 0)
                maxValue = 1;

            int left = 80;
            int right = panelChartPopulation_KEA.ClientSize.Width - 30;
            int top = 60;
            int bottom = panelChartPopulation_KEA.ClientSize.Height - 70;
            int plotWidth = Math.Max(100, right - left);
            int plotHeight = Math.Max(100, bottom - top);

            bool useMillions = maxValue >= 1_000_000;
            int gridSteps = 5;
            for (int i = 0; i <= gridSteps; i++)
            {
                float ratio = (float)i / gridSteps;
                float y = bottom - ratio * plotHeight;
                g.DrawLine(gridPen, left, y, right, y);

                double tickVal = maxValue * ratio;
                string tickText = useMillions
                    ? $"{(tickVal / 1_000_000.0).ToString("0.#", ruCulture)} млн"
                    : Math.Round(tickVal).ToString("N0", ruCulture);

                g.DrawString(tickText, labelFont, Brushes.DimGray, new RectangleF(4, y - 10, left - 10, 20), tickFormat);
            }

            g.DrawLine(axisPen, left, top, left, bottom);
            g.DrawLine(axisPen, left, bottom, right, bottom);

            Color[] palette =
            {
                Color.FromArgb(52, 120, 246),
                Color.FromArgb(36, 179, 120),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(139, 92, 246),
                Color.FromArgb(239, 68, 68),
                Color.FromArgb(20, 184, 166)
            };

            float slotWidth = (float)plotWidth / items.Count;
            float barWidth = Math.Min(90F, slotWidth * 0.58F);

            for (int i = 0; i < items.Count; i++)
            {
                float barHeight = (float)((double)items[i].Value / maxValue * plotHeight);
                float x = left + i * slotWidth + (slotWidth - barWidth) / 2F;
                float y = bottom - barHeight;

                using var barBrush = new SolidBrush(palette[i % palette.Length]);
                g.FillRectangle(barBrush, x, y, barWidth, barHeight);

                string valText = useMillions
                    ? $"{(items[i].Value / 1_000_000.0).ToString("0.#", ruCulture)} млн"
                    : items[i].Value.ToString("N0", ruCulture);

                g.DrawString(
                    valText,
                    valueFont,
                    darkBrush,
                    new RectangleF(left + i * slotWidth, Math.Max(top - 22, y - 20), slotWidth, 20),
                    centerFormat);

                g.DrawString(
                    items[i].Key,
                    labelFont,
                    darkBrush,
                    new RectangleF(left + i * slotWidth + 2, bottom + 6, slotWidth - 4, 52),
                    centerFormat);
            }
        }
    }
}
