using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Othello1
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

            MenuForm menuform = new MenuForm();//forma de meniu
            if (menuform.ShowDialog() == DialogResult.OK)
            {
                bool este_host = menuform.ReturnHost();
                string nume = menuform.ReturnName();
                string ip = menuform.ReturnIP();
                Application.Run(new GameForm(nume, este_host, ip ));//forma principala de joc
            }
            
        }
    }
}
