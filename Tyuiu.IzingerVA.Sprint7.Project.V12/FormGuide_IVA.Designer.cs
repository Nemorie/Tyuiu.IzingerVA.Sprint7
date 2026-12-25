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
                "Руководство пользователя\r\n" +
                "Программа: Учёт персональных ЭВМ (Вариант 12)\r\n\r\n" +
                "1. Открытие и сохранение CSV-файлов\r\n" +
                "При запуске программа сама загружает Data\\computers.csv и Data\\dealers.csv.\r\n" +
                "Другие файлы можно открыть через меню Файл или кнопку Открыть.\r\n" +
                "Сохранение делается через меню Файл -> Сохранить всё или кнопку Сохранить.\r\n\r\n" +
                "2. Вкладка Персональные ЭВМ\r\n" +
                "Можно добавлять, изменять (кнопкой или двойным кликом по строке) и удалять записи.\r\n" +
                "Сверху есть поиск, фильтр по производителю и сортировка по любому столбцу.\r\n" +
                "Снизу считается статистика: количество, сумма, среднее, минимум и максимум.\r\n\r\n" +
                "3. Вкладка Фирмы-реализаторы\r\n" +
                "Здесь хранятся названия, адреса, телефоны и примечания фирм.\r\n" +
                "Доступны добавление, редактирование, удаление, поиск и сортировка.\r\n\r\n" +
                "4. Вкладка График\r\n" +
                "Выберите нужный показатель в списке и нажмите Построить график.\r\n" +
                "График обновляется по тем записям, которые сейчас видны в таблице.\r\n\r\n" +
                "5. Подсказки\r\n" +
                "При наведении курсора на кнопки и поля появляются подсказки.";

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
