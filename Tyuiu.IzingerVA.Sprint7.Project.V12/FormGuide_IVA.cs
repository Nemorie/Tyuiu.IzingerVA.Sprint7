namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    public partial class FormGuide_IVA : Form
    {
        public FormGuide_IVA()
        {
            InitializeComponent();
            buttonCloseGuide_IVA.Click += buttonCloseGuide_IVA_Click;
        }

        private void buttonCloseGuide_IVA_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
