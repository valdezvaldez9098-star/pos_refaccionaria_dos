using System;
using System.Windows.Forms;
using POS_Refaccionaria.Forms;

namespace POS_Refaccionaria
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}