using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taskool_Projeto
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Application.Run(new Form2());
            }
            catch (Exception ex)
            {
                // Mostrar detalhes da exceção para diagnóstico
                MessageBox.Show(ex.ToString(), "Unhandled exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
    }
}
