namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    partial class FormGuide_IVA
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
            textBoxGuideContent_IVA = new TextBox();
            panelGuideFooter_IVA = new Panel();
            buttonCloseGuide_IVA = new Button();
            panelGuideFooter_IVA.SuspendLayout();
            SuspendLayout();

            textBoxGuideContent_IVA.BackColor = SystemColors.Window;
            textBoxGuideContent_IVA.Dock = DockStyle.Fill;
            textBoxGuideContent_IVA.Font = new Font("Segoe UI", 10F);
            textBoxGuideContent_IVA.Location = new Point(0, 0);
            textBoxGuideContent_IVA.Multiline = true;
            textBoxGuideContent_IVA.Name = "textBoxGuideContent_IVA";
            textBoxGuideContent_IVA.ReadOnly = true;
            textBoxGuideContent_IVA.ScrollBars = ScrollBars.Vertical;
            textBoxGuideContent_IVA.Size = new Size(640, 388);
            textBoxGuideContent_IVA.TabIndex = 0;
            textBoxGuideContent_IVA.TabStop = false;
            textBoxGuideContent_IVA.Text =
                "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\r\n" +
                "Приложение: Учёт персональных ЭВМ (Вариант 12)\r\n\r\n" +
                "1. ЗАГРУЗКА И СОХРАНЕНИЕ ДАННЫХ\r\n" +
                "• При запуске автоматически загружаются файлы Data\\computers.csv и Data\\dealers.csv (если они найдены).\r\n" +
                "• Для открытия других файлов используйте меню «Файл» или кнопку «Открыть» на панели инструментов.\r\n" +
                "• Для сохранения изменений используйте «Файл → Сохранить всё» или кнопку «Сохранить».\r\n\r\n" +
                "2. РАБОТА С ВКЛАДКОЙ «ПЕРСОНАЛЬНЫЕ ЭВМ»\r\n" +
                "• Добавление: нажмите «Добавить» (или меню «Записи → Добавить запись»).\r\n" +
                "• Редактирование: выделите строку и нажмите «Изменить» (или дважды щёлкните по строке).\r\n" +
                "• Удаление: выделите строку и нажмите «Удалить».\r\n" +
                "• Поиск и фильтрация: введите текст в поле поиска и выберите производителя в выпадающем списке.\r\n" +
                "• Сортировка: выберите поле сортировки и направление (По возрастанию / По убыванию).\r\n" +
                "• Статистика: в нижней части автоматически пересчитываются количество, сумма, среднее, минимум и максимум по ценам и объёму ОЗУ отфильтрованных записей.\r\n\r\n" +
                "3. РАБОТА С ВКЛАДКОЙ «ФИРМЫ-РЕАЛИЗАТОРЫ»\r\n" +
                "• Поддерживается добавление, редактирование, удаление, поиск и сортировка фирм-реализаторов.\r\n" +
                "• Названия фирм автоматически подставляются в список выбора при добавлении новой ЭВМ.\r\n\r\n" +
                "4. РАБОТА С ВКЛАДКОЙ «ГРАФИК»\r\n" +
                "• Выберите тип диаграммы в списке и нажмите «Построить» (также график обновляется автоматически).\r\n" +
                "• Доступны диаграммы по количеству ЭВМ, средней цене, среднему объёму ОЗУ и сравнению цен всех записей.\r\n\r\n" +
                "5. ПОДСКАЗКИ\r\n" +
                "• Наведите курсор на любую кнопку или поле управления, чтобы увидеть всплывающую подсказку.";

            panelGuideFooter_IVA.Controls.Add(buttonCloseGuide_IVA);
            panelGuideFooter_IVA.Dock = DockStyle.Bottom;
            panelGuideFooter_IVA.Location = new Point(0, 388);
            panelGuideFooter_IVA.Name = "panelGuideFooter_IVA";
            panelGuideFooter_IVA.Size = new Size(640, 52);
            panelGuideFooter_IVA.TabIndex = 1;

            buttonCloseGuide_IVA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCloseGuide_IVA.Location = new Point(526, 10);
            buttonCloseGuide_IVA.Name = "buttonCloseGuide_IVA";
            buttonCloseGuide_IVA.Size = new Size(100, 32);
            buttonCloseGuide_IVA.TabIndex = 0;
            buttonCloseGuide_IVA.Text = "Закрыть";
            buttonCloseGuide_IVA.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 440);
            Controls.Add(textBoxGuideContent_IVA);
            Controls.Add(panelGuideFooter_IVA);
            MinimumSize = new Size(500, 340);
            Name = "FormGuide_IVA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя";
            panelGuideFooter_IVA.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxGuideContent_IVA;
        private Panel panelGuideFooter_IVA;
        private Button buttonCloseGuide_IVA;
    }
}
