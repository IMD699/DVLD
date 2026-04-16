using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using DVLD;
using DVLD.Users;

namespace DVLD 
{
    static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

           
            if (Environment.OSVersion.Version.Major >= 6)
            {
                SetProcessDPIAware();
            }

            Application.Run(new LoginScreen());
        }
    }
}
