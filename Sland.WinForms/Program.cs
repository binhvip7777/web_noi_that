using System;
using System.Windows.Forms;
using Sland.WinForms.DataAccess;
using Sland.WinForms.Forms;

namespace Sland.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            DatabaseSeeder.EnsureSeedData();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
