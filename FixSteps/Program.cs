using System;
using System.Windows.Forms;
using FixSteps.Forms.Shared;

namespace FixSteps
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while(true)
            {
                using(var login=new LoginForm())
                {
                    if(login.ShowDialog()!=DialogResult.OK) return;
                    using(var shell=new MainMDIForm(login.Session)) Application.Run(shell);
                }
            }
        }
    }
}
