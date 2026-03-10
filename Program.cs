using System;
using System.Windows.Forms;
using Aion2DpsMeter.Forms;

namespace Aion2DpsMeter
{
    static class Program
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
