using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13
{
    public class FormHelp_KEA : Form
    {
        private ToolTip toolTipHelp_KEA = null!;
        private TextBox textBoxHelpContent_KEA = null!;
        private FlowLayoutPanel panelHelpFooter_KEA = null!;
        private Button buttonCloseHelp_KEA = null!;

        public FormHelp_KEA()
        {
            Name = "FormHelp_KEA";
            Text = "Руководство пользователя — Справочник стран мира";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(560, 400);
            MinimumSize = new Size(460, 320);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            toolTipHelp_KEA = new ToolTip { ShowAlways = true };

            textBoxHelpContent_KEA = new TextBox
            {
                Name = "textBoxHelpContent_KEA",
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Text =
                    "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ" + Environment.NewLine +
                    "==================================" + Environment.NewLine + Environment.NewLine +
                    "1. Загрузка и сохранение данных:" + Environment.NewLine +
                    "   • При запуске приложение автоматически ищет файл Countries.csv в папке проекта." + Environment.NewLine +
                    "   • Для выбора другого файла используйте «Файл → Открыть CSV» или кнопку «Открыть CSV» (Ctrl+O)." + Environment.NewLine +
                    "   • Для сохранения изменений нажмите «Сохранить CSV» (Ctrl+S). Формат файла: UTF-8, разделитель «;»." + Environment.NewLine + Environment.NewLine +
                    "2. Редактирование справочника:" + Environment.NewLine +
                    "   • «Добавить» (Ctrl+N) — открывает форму ввода новой страны." + Environment.NewLine +
                    "   • «Редактировать» (F2 или двойной клик по строке) — изменение выбранной записи." + Environment.NewLine +
                    "   • «Удалить» — удаление выбранной страны с подтверждением." + Environment.NewLine + Environment.NewLine +
                    "3. Поиск, фильтрация и сортировка:" + Environment.NewLine +
                    "   • Поле «Поиск» ищет совпадения по стране, столице, части света, национальности и примечанию." + Environment.NewLine +
                    "   • Фильтры «Часть света» и «Развитая» позволяют выделить нужную выборку." + Environment.NewLine +
                    "   • Кнопка «Сброс» возвращает исходный список без фильтров и сортировки." + Environment.NewLine + Environment.NewLine +
                    "4. Статистика и диаграмма:" + Environment.NewLine +
                    "   • Нижняя панель автоматически пересчитывает количество, сумму, среднее, минимум и максимум." + Environment.NewLine +
                    "   • На вкладке «Диаграмма населения» строится гистограмма по частям света для текущей выборки."
            };

            panelHelpFooter_KEA = new FlowLayoutPanel
            {
                Name = "panelHelpFooter_KEA",
                Dock = DockStyle.Bottom,
                Height = 46,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10, 8, 10, 8)
            };

            buttonCloseHelp_KEA = new Button
            {
                Name = "buttonCloseHelp_KEA",
                Text = "Закрыть",
                Width = 96,
                Height = 30,
                DialogResult = DialogResult.OK
            };
            toolTipHelp_KEA.SetToolTip(buttonCloseHelp_KEA, "Закрыть руководство пользователя");

            panelHelpFooter_KEA.Controls.Add(buttonCloseHelp_KEA);

            Controls.Add(textBoxHelpContent_KEA);
            Controls.Add(panelHelpFooter_KEA);
            AcceptButton = buttonCloseHelp_KEA;
            CancelButton = buttonCloseHelp_KEA;
        }
    }
}
