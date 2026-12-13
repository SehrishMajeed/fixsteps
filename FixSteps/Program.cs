using System;
using System.Windows.Forms;

namespace FixSteps
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form { Text = "FixSteps — Shared foundation", Width = 1100, Height = 720 });
        }
    }
}
