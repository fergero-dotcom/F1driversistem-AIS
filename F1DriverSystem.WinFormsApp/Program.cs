using System;
using System.Windows.Forms;
using F1DriverSystem.Presenter;

namespace F1DriverSystem.WinFormsApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            MainForm mainForm = new MainForm();
            using (PresenterBootstrapper.Start(mainForm))
            {
                Application.Run(mainForm);
            }
        }
    }
}
