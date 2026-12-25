namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    public partial class FormAbout_IVA : Form
    {
        public FormAbout_IVA()
        {
            InitializeComponent();
            buttonCloseAbout_IVA.Click += buttonCloseAbout_IVA_Click;
        }

        private void buttonCloseAbout_IVA_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
