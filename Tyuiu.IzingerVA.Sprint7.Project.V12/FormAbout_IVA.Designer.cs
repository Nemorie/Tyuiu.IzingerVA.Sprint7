namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    partial class FormAbout_IVA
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
            labelAppTitle_IVA = new Label();
            labelVariantInfo_IVA = new Label();
            labelDeveloperName_IVA = new Label();
            labelGroupName_IVA = new Label();
            labelUniversityName_IVA = new Label();
            labelInstituteName_IVA = new Label(); 
            labelProjectDescription_IVA = new Label();
            labelInternalName_IVA = new Label();
            buttonCloseAbout_IVA = new Button();
            SuspendLayout();

            labelAppTitle_IVA.AutoSize = true;
            labelAppTitle_IVA.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelAppTitle_IVA.Location = new Point(18, 16);
            labelAppTitle_IVA.Name = "labelAppTitle_IVA";
            labelAppTitle_IVA.Size = new Size(340, 28);
            labelAppTitle_IVA.TabIndex = 0;
            labelAppTitle_IVA.Text = "Учёт персональных ЭВМ";

            labelVariantInfo_IVA.AutoSize = true;
            labelVariantInfo_IVA.Location = new Point(18, 50);
            labelVariantInfo_IVA.Name = "labelVariantInfo_IVA";
            labelVariantInfo_IVA.Size = new Size(320, 20);
            labelVariantInfo_IVA.TabIndex = 1;
            labelVariantInfo_IVA.Text = "Спринт 7 | Итоговый проект | Вариант 12";

            labelDeveloperName_IVA.AutoSize = true;
            labelDeveloperName_IVA.Location = new Point(18, 86);
            labelDeveloperName_IVA.Name = "labelDeveloperName_IVA";
            labelDeveloperName_IVA.Size = new Size(360, 20);
            labelDeveloperName_IVA.TabIndex = 2;
            labelDeveloperName_IVA.Text = "Разработчик: Изингер Владислав Александрович";

            labelGroupName_IVA.AutoSize = true;
            labelGroupName_IVA.Location = new Point(18, 112);
            labelGroupName_IVA.Name = "labelGroupName_IVA";
            labelGroupName_IVA.Size = new Size(160, 20);
            labelGroupName_IVA.TabIndex = 3;
            labelGroupName_IVA.Text = "Группа: РППб-26-1";

            labelProjectDescription_IVA.Location = new Point(18, 146);
            labelProjectDescription_IVA.Name = "labelProjectDescription_IVA";
            labelProjectDescription_IVA.Size = new Size(424, 46);
            labelProjectDescription_IVA.TabIndex = 4;
            labelProjectDescription_IVA.Text = "Приложение предназначено для ведения базы данных персональных ЭВМ и фирм-реализаторов с хранением в CSV, статистикой и визуализацией графиков.";

            labelUniversityName_IVA.AutoSize = true;
            labelUniversityName_IVA.Location = new Point(18, 206);
            labelUniversityName_IVA.Name = "labelUniversityName_IVA";
            labelUniversityName_IVA.Size = new Size(360, 20);
            labelUniversityName_IVA.TabIndex = 5;
            labelUniversityName_IVA.Text = "Тюменский индустриальный университет (с) 2026";

            labelInstituteName_IVA.AutoSize = true;
            labelInstituteName_IVA.Location = new Point(18, 232);
            labelInstituteName_IVA.Name = "labelInstituteName_IVA";
            labelInstituteName_IVA.Size = new Size(380, 20);
            labelInstituteName_IVA.TabIndex = 6;
            labelInstituteName_IVA.Text = "Институт математики и цифровых технологий";

            labelInternalName_IVA.AutoSize = true;
            labelInternalName_IVA.ForeColor = SystemColors.GrayText;
            labelInternalName_IVA.Location = new Point(18, 266);
            labelInternalName_IVA.Name = "labelInternalName_IVA";
            labelInternalName_IVA.Size = new Size(360, 20);
            labelInternalName_IVA.TabIndex = 7;
            labelInternalName_IVA.Text = "Внутреннее имя: Tyuiu.IzingerVA.Sprint7.Project.V12";

            buttonCloseAbout_IVA.Location = new Point(342, 300);
            buttonCloseAbout_IVA.Name = "buttonCloseAbout_IVA";
            buttonCloseAbout_IVA.Size = new Size(100, 32);
            buttonCloseAbout_IVA.TabIndex = 8;
            buttonCloseAbout_IVA.Text = "Закрыть";
            buttonCloseAbout_IVA.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 348);
            Controls.Add(buttonCloseAbout_IVA);
            Controls.Add(labelInternalName_IVA);
            Controls.Add(labelInstituteName_IVA);
            Controls.Add(labelUniversityName_IVA);
            Controls.Add(labelProjectDescription_IVA);
            Controls.Add(labelGroupName_IVA);
            Controls.Add(labelDeveloperName_IVA);
            Controls.Add(labelVariantInfo_IVA);
            Controls.Add(labelAppTitle_IVA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_IVA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelAppTitle_IVA;
        private Label labelVariantInfo_IVA;
        private Label labelDeveloperName_IVA;
        private Label labelGroupName_IVA;
        private Label labelUniversityName_IVA;
        private Label labelInstituteName_IVA;
        private Label labelProjectDescription_IVA;
        private Label labelInternalName_IVA;
        private Button buttonCloseAbout_IVA;
    }
}
