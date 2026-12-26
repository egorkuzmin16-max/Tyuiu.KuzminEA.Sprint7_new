using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13
{
    public class FormAbout_KEA : Form
    {
        private ToolTip toolTipAbout_KEA = null!;
        private Label labelAboutTitle_KEA = null!;
        private TextBox textBoxAboutDetails_KEA = null!;
        private FlowLayoutPanel panelAboutFooter_KEA = null!;
        private Button buttonCloseAbout_KEA = null!;

        public FormAbout_KEA()
        {
            Name = "FormAbout_KEA";
            Text = "О программе — Справочник стран мира";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(470, 310);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            toolTipAbout_KEA = new ToolTip { ShowAlways = true };

            labelAboutTitle_KEA = new Label
            {
                Name = "labelAboutTitle_KEA",
                Text = "Справочник стран мира (Вариант 13)",
                Dock = DockStyle.Top,
                Height = 38,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Padding = new Padding(12, 10, 12, 0)
            };

            textBoxAboutDetails_KEA = new TextBox
            {
                Name = "textBoxAboutDetails_KEA",
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = SystemColors.Control,
                Padding = new Padding(12),
                Text =
                    "  Дисциплина: Программирование (Sprint 7)" + Environment.NewLine +
                    "  Предметная область: География" + Environment.NewLine +
                    "  Выполнил: Кузьмин Егор Александрович" + Environment.NewLine +
                    "  Учебное заведение: ТИУ, Программная инженерия" + Environment.NewLine + Environment.NewLine +
                    "  Реализованный функционал:" + Environment.NewLine +
                    "  • Чтение и сохранение CSV-файлов (UTF-8)" + Environment.NewLine +
                    "  • Добавление, редактирование и удаление записей" + Environment.NewLine +
                    "  • Поиск, фильтрация, сортировка и статистика" + Environment.NewLine +
                    "  • Визуализация населения в виде диаграммы" + Environment.NewLine +
                    "  • Библиотека классов (.Lib) и модульные тесты (.Test)"
            };

            panelAboutFooter_KEA = new FlowLayoutPanel
            {
                Name = "panelAboutFooter_KEA",
                Dock = DockStyle.Bottom,
                Height = 46,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10, 8, 10, 8)
            };

            buttonCloseAbout_KEA = new Button
            {
                Name = "buttonCloseAbout_KEA",
                Text = "ОК",
                Width = 90,
                Height = 30,
                DialogResult = DialogResult.OK
            };
            toolTipAbout_KEA.SetToolTip(buttonCloseAbout_KEA, "Закрыть окно «О программе»");

            panelAboutFooter_KEA.Controls.Add(buttonCloseAbout_KEA);

            Controls.Add(textBoxAboutDetails_KEA);
            Controls.Add(labelAboutTitle_KEA);
            Controls.Add(panelAboutFooter_KEA);
            AcceptButton = buttonCloseAbout_KEA;
            CancelButton = buttonCloseAbout_KEA;
        }
    }
}
