using System;
using System.Windows.Forms;

namespace GameOptimizer
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Pastikan memanggil MainForm, bukan Form1
            Application.Run(new MainForm());
        }
    }
}