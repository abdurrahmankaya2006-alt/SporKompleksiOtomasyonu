using System;
using System.Windows.Forms;

namespace otomasyon
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Beklenmeyen bir hata olursa program kapanmasın, uyarı versin (canlı sunum güvenliği)
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
                MessageBox.Show(
                    "Beklenmeyen bir hata oluştu:" + Environment.NewLine + e.Exception.Message,
                    "TORA GYM", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            // Açılış ekranı veritabanını da hazırlar
            using (var acilis = new FrmSplash())
            {
                acilis.ShowDialog();
            }
            if (!FrmSplash.Basarili) return; // veritabanı açılamadıysa program kapanır

            Application.Run(new FrmGiris());
        }
    }
}
