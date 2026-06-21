using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BobPartsStock.Views;

namespace BobPartsStock
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationStartup.Initialize();
            LoginForm login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                BobPartsStock.Utilities.SessionHelper.UsuarioActual = login.UsuarioAutenticado;
                Application.Run(new MainForm(login.UsuarioAutenticado));
            }
        }
    }
}
