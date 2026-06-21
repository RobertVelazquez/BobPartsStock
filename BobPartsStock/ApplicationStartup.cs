using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace BobPartsStock
{
    public static class ApplicationStartup
    {
        public static void Initialize()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Configurar cultura: Guaraní paraguayo (₲) sin decimales
            CultureInfo culturaGuarani = BobPartsStock.Utilities.UIHelper.CulturaGuarani;
            Thread.CurrentThread.CurrentCulture = culturaGuarani;
            Thread.CurrentThread.CurrentUICulture = culturaGuarani;
            Application.CurrentCulture = culturaGuarani;

            // Configurar manejo de excepciones no capturadas
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // Inicializar base de datos
            BobPartsStock.Utilities.DatabaseHelper.Inicializar();

            // Ejecutar backup automático si corresponde
            BobPartsStock.Utilities.DatabaseHelper.EjecutarBackupAutomaticoSiCorresponde();
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show(
                $"Se ha producido un error en la aplicación:\n\n{e.Exception.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            if (ex != null)
            {
                MessageBox.Show(
                    $"Se ha producido un error crítico:\n\n{ex.Message}",
                    "Error Crítico",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
