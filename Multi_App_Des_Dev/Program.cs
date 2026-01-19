using Multi_App_Des_Dev.Pages;
using System;
using System.Windows.Forms;

namespace Multi_App_Des_Dev
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ProgressSplash());
        }

    }
}
