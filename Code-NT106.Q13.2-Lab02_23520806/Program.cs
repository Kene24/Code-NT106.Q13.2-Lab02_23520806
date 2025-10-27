using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;   // thư viện SQLite
using SQLitePCL;               // để gọi Batteries.Init()

namespace Code_NT106.Q13._2_Lab02_23520806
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
            Application.Run(new Home());
        }
    }
}
