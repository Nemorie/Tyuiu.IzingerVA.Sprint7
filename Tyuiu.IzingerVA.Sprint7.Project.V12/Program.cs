namespace Tyuiu.IzingerVA.Sprint7.Project.V12
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain_IVA());
        }
    }
}
