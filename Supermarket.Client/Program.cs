using System;
using System.Windows.Forms;

namespace Supermarket.Client
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var loginForm = new LoginForm("http://localhost:5161/api/");
            if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
            {
                Application.Run(new MainForm(loginForm.UserRole, "http://localhost:5161/api/"));
            }
        }
    }
}