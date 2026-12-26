using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Tyuiu.KuzminEA.Sprint7.Project.V13.Lib;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13
{
    public class FormEditCountry_KEA : Form
    {
        private readonly CultureInfo ruCulture = new CultureInfo("ru-RU");

        private ToolTip toolTipEdit_KEA = null!;
        private TableLayoutPanel tableLayoutPanelEdit_KEA = null!;
        private Label labelCountryName_KEA = null!;
        private TextBox textBoxCountryName_KEA = null!;
        private Label labelCountryCapital_KEA = null!;
        private TextBox textBoxCountryCapital_KEA = null!;
        private Label labelCountryContinent_KEA = null!;
        private ComboBox comboBoxCountryContinent_KEA = null!;
        private Label labelCountryArea_KEA = null!;
        private TextBox textBoxCountryArea_KEA = null!;
        private Label labelCountryDeveloped_KEA = null!;
        private CheckBox checkBoxCountryDeveloped_KEA = null!;
        private Label labelCountryPopulation_KEA = null!;
        private TextBox textBoxCountryPopulation_KEA = null!;
        private Label labelCountryNationality_KEA = null!;
        private TextBox textBoxCountryNationality_KEA = null!;
        private Label labelCountryNote_KEA = null!;
        private TextBox textBoxCountryNote_KEA = null!;
        private FlowLayoutPanel panelEditButtons_KEA = null!;
        private Button buttonSaveCountry_KEA = null!;
        private Button buttonCancelEdit_KEA = null!;

        public Country ResultCountry { get; private set; } = new Country();

        public FormEditCountry_KEA(Country? existingCountry, IEnumerable<string> continents)
        {
            InitializeInterface_KEA(existingCountry != null);
            PopulateFields_KEA(existingCountry, continents);
        }

        private void InitializeInterface_KEA(bool isEditMode)
        {
            Name = "FormEditCountry_KEA";
            Text = isEditMode ? "Редактирование страны — Кузьмин Е.А." : "Добавление страны — Кузьмин Е.А.";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(490, 430);
            MinimumSize = new Size(450, 410);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            toolTipEdit_KEA = new ToolTip { ShowAlways = true };

            tableLayoutPanelEdit_KEA = new TableLayoutPanel
            {
                Name = "tableLayoutPanelEdit_KEA",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 9,
                Padding = new Padding(14)
            };
            tableLayoutPanelEdit_KEA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            tableLayoutPanelEdit_KEA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            for (int i = 0; i < 7; i++)
                tableLayoutPanelEdit_KEA.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutPanelEdit_KEA.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelEdit_KEA.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            labelCountryName_KEA = CreateFieldLabel_KEA("labelCountryName_KEA", "Название страны:");
            textBoxCountryName_KEA = new TextBox { Name = "textBoxCountryName_KEA", Dock = DockStyle.Fill };

            labelCountryCapital_KEA = CreateFieldLabel_KEA("labelCountryCapital_KEA", "Столица:");
            textBoxCountryCapital_KEA = new TextBox { Name = "textBoxCountryCapital_KEA", Dock = DockStyle.Fill };

            labelCountryContinent_KEA = CreateFieldLabel_KEA("labelCountryContinent_KEA", "Часть света:");
            comboBoxCountryContinent_KEA = new ComboBox
            {
                Name = "comboBoxCountryContinent_KEA",
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDown
            };

            labelCountryArea_KEA = CreateFieldLabel_KEA("labelCountryArea_KEA", "Площадь (кв. км):");
            textBoxCountryArea_KEA = new TextBox { Name = "textBoxCountryArea_KEA", Dock = DockStyle.Fill };

            labelCountryDeveloped_KEA = CreateFieldLabel_KEA("labelCountryDeveloped_KEA", "Экон. развитая:");
            checkBoxCountryDeveloped_KEA = new CheckBox
            {
                Name = "checkBoxCountryDeveloped_KEA",
                Text = "Да",
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };

            labelCountryPopulation_KEA = CreateFieldLabel_KEA("labelCountryPopulation_KEA", "Население (чел.):");
            textBoxCountryPopulation_KEA = new TextBox { Name = "textBoxCountryPopulation_KEA", Dock = DockStyle.Fill };

            labelCountryNationality_KEA = CreateFieldLabel_KEA("labelCountryNationality_KEA", "Национальность:");
            textBoxCountryNationality_KEA = new TextBox { Name = "textBoxCountryNationality_KEA", Dock = DockStyle.Fill };

            labelCountryNote_KEA = CreateFieldLabel_KEA("labelCountryNote_KEA", "Примечание:");
            textBoxCountryNote_KEA = new TextBox
            {
                Name = "textBoxCountryNote_KEA",
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            panelEditButtons_KEA = new FlowLayoutPanel
            {
                Name = "panelEditButtons_KEA",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 6, 0, 0)
            };

            buttonCancelEdit_KEA = new Button
            {
                Name = "buttonCancelEdit_KEA",
                Text = "Отмена",
                Width = 95,
                Height = 30,
                DialogResult = DialogResult.Cancel
            };

            buttonSaveCountry_KEA = new Button
            {
                Name = "buttonSaveCountry_KEA",
                Text = "Сохранить",
                Width = 105,
                Height = 30
            };
            buttonSaveCountry_KEA.Click += ButtonSaveCountry_KEA_Click;

            panelEditButtons_KEA.Controls.Add(buttonCancelEdit_KEA);
            panelEditButtons_KEA.Controls.Add(buttonSaveCountry_KEA);

            tableLayoutPanelEdit_KEA.Controls.Add(labelCountryName_KEA, 0, 0);
            tableLayoutPanelEdit_KEA.Controls.Add(textBoxCountryName_KEA, 1, 0);
            tableLayoutPanelEdit_KEA.Controls.Add(labelCountryCapital_KEA, 0, 1);
            tableLayoutPanelEdit_KEA.Controls.Add(textBoxCountryCapital_KEA, 1, 1);
            tableLayoutPanelEdit_KEA.Controls.Add(labelCountryContinent_KEA, 0, 2);
            tableLayoutPanelEdit_KEA.Controls.Add(comboBoxCountryContinent_KEA, 1, 2);
            tableLayoutPanelEdit_KEA.Controls.Add(labelCountryArea_KEA, 0, 3);
            tableLayoutPanelEdit_KEA.Controls.Add(textBoxCountryArea_KEA, 1, 3);
            tableLayoutPanelEdit_KEA.Controls.Add(labelCountryDeveloped_KEA, 0, 4);
            tableLayoutPanelEdit_KEA.Controls.Add(checkBoxCountryDeveloped_KEA, 1, 4);
            tableLayoutPanelEdit_KEA.Controls.Add(labelCountryPopulation_KEA, 0, 5);
            tableLayoutPanelEdit_KEA.Controls.Add(textBoxCountryPopulation_KEA, 1, 5);
            tableLayoutPanelEdit_KEA.Controls.Add(labelCountryNationality_KEA, 0, 6);
            tableLayoutPanelEdit_KEA.Controls.Add(textBoxCountryNationality_KEA, 1, 6);
            tableLayoutPanelEdit_KEA.Controls.Add(labelCountryNote_KEA, 0, 7);
            tableLayoutPanelEdit_KEA.Controls.Add(textBoxCountryNote_KEA, 1, 7);
            tableLayoutPanelEdit_KEA.Controls.Add(panelEditButtons_KEA, 1, 8);

            Controls.Add(tableLayoutPanelEdit_KEA);
            AcceptButton = buttonSaveCountry_KEA;
            CancelButton = buttonCancelEdit_KEA;

            toolTipEdit_KEA.SetToolTip(textBoxCountryName_KEA, "Введите название страны");
            toolTipEdit_KEA.SetToolTip(textBoxCountryCapital_KEA, "Введите название столицы");
            toolTipEdit_KEA.SetToolTip(comboBoxCountryContinent_KEA, "Выберите или введите часть света");
            toolTipEdit_KEA.SetToolTip(textBoxCountryArea_KEA, "Площадь территории в квадратных километрах (например: 357022.0)");
            toolTipEdit_KEA.SetToolTip(checkBoxCountryDeveloped_KEA, "Отметьте, если страна относится к экономически развитым");
            toolTipEdit_KEA.SetToolTip(textBoxCountryPopulation_KEA, "Численность населения (целое неотрицательное число)");
            toolTipEdit_KEA.SetToolTip(textBoxCountryNationality_KEA, "Преобладающая национальность");
            toolTipEdit_KEA.SetToolTip(textBoxCountryNote_KEA, "Краткое примечание о стране");
            toolTipEdit_KEA.SetToolTip(buttonSaveCountry_KEA, "Проверить данные и сохранить запись");
            toolTipEdit_KEA.SetToolTip(buttonCancelEdit_KEA, "Закрыть окно без сохранения изменений");
        }

        private Label CreateFieldLabel_KEA(string name, string text)
        {
            return new Label
            {
                Name = name,
                Text = text,
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };
        }

        private void PopulateFields_KEA(Country? existingCountry, IEnumerable<string> continents)
        {
            foreach (string continent in continents)
                comboBoxCountryContinent_KEA.Items.Add(continent);

            if (existingCountry == null)
            {
                if (comboBoxCountryContinent_KEA.Items.Count > 0)
                    comboBoxCountryContinent_KEA.SelectedIndex = 0;
                return;
            }

            textBoxCountryName_KEA.Text = existingCountry.Name;
            textBoxCountryCapital_KEA.Text = existingCountry.Capital;
            comboBoxCountryContinent_KEA.Text = existingCountry.Continent;
            textBoxCountryArea_KEA.Text = existingCountry.Area.ToString("0.#", ruCulture);
            checkBoxCountryDeveloped_KEA.Checked = existingCountry.IsDeveloped;
            textBoxCountryPopulation_KEA.Text = existingCountry.Population.ToString(CultureInfo.InvariantCulture);
            textBoxCountryNationality_KEA.Text = existingCountry.Nationality;
            textBoxCountryNote_KEA.Text = existingCountry.Note;
        }

        private void ButtonSaveCountry_KEA_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxCountryName_KEA.Text))
            {
                ShowValidationError_KEA("Укажите название страны.");
                textBoxCountryName_KEA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxCountryCapital_KEA.Text))
            {
                ShowValidationError_KEA("Укажите столицу.");
                textBoxCountryCapital_KEA.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBoxCountryContinent_KEA.Text))
            {
                ShowValidationError_KEA("Укажите часть света.");
                comboBoxCountryContinent_KEA.Focus();
                return;
            }

            string areaRaw = textBoxCountryArea_KEA.Text.Trim().Replace(" ", string.Empty).Replace(',', '.');
            if (!double.TryParse(areaRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out double area) || area < 0)
            {
                ShowValidationError_KEA("Площадь должна быть неотрицательным числом.");
                textBoxCountryArea_KEA.Focus();
                return;
            }

            string popRaw = textBoxCountryPopulation_KEA.Text.Trim().Replace(" ", string.Empty);
            if (!long.TryParse(popRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out long population) || population < 0)
            {
                ShowValidationError_KEA("Население должно быть целым неотрицательным числом.");
                textBoxCountryPopulation_KEA.Focus();
                return;
            }

            ResultCountry = new Country
            {
                Name = textBoxCountryName_KEA.Text.Trim(),
                Capital = textBoxCountryCapital_KEA.Text.Trim(),
                Continent = comboBoxCountryContinent_KEA.Text.Trim(),
                Area = area,
                IsDeveloped = checkBoxCountryDeveloped_KEA.Checked,
                Population = population,
                Nationality = textBoxCountryNationality_KEA.Text.Trim(),
                Note = textBoxCountryNote_KEA.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowValidationError_KEA(string message)
        {
            MessageBox.Show(this, message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
