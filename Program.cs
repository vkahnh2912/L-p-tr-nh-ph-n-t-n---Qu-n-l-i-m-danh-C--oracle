// ============================================================
// Program.cs - Entry Point
// ============================================================
using System;
using System.Windows.Forms;

namespace QuanLyDiemDanh
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Show splash/loading
            Application.Run(new FormMenu());
        }
    }
}
