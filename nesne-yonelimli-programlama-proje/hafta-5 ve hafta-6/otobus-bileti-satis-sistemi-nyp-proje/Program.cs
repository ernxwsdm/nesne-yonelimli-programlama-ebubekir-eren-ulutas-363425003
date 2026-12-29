using System;
using System.Threading;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;

namespace otobus_bileti_satis_sistemi_nyp_proje
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Yakalanmamış arayüz ve sistem hatalarını merkezi olarak yakala
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            Application.Run(new Form1());
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HataYoneticisi.HataGoster(e.Exception, "Genel uygulama işlemi");
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception ?? new Exception("Bilinmeyen kritik sistem hatası.");
            HataYoneticisi.HataGoster(ex, "Kritik sistem işlemi");
        }
    }
}
