using System;
using System.Windows.Forms;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain_KEA());
        }
    }
}
